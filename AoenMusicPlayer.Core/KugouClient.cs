using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using AoenMusicPlayer.Peak;
using System.Text.RegularExpressions;

namespace AoenMusicPlayer.Core;

public sealed class KugouClient
{
	private const string Referer = "https://www.kugou.com/";

	private const string WebKey = "NVPh5oo715z5DIWAeQlhMDsWXXQV4hwt";

	private const string LoginModulus = "B1B1EC76A1BBDBF0D18E8CD9A87E53FA3881E2F004C67C9DDA2CA677DBEFA3D61DF8463FE12D84FF4B4699E02C9D41CAB917F5A8FB9E35580C4BDF97763A0420A476295D763EE10174E6F9EBF7DF8A77BA5B20CDA4EE705DEF5BBA3C88567B9656E52C9CD5CD95CA735FF2D25F762B133273EEEB7B4F3EA8B6DA29040F3B67CD";

	private static readonly byte[] KrcMask = new byte[16]
	{
		64, 71, 97, 119, 94, 50, 116, 71, 81, 54,
		49, 45, 206, 210, 110, 105
	};

	private readonly string file;

	private readonly object gate = new object();

	private string userId = "";

	private string token = "";

	private string nick = "";

	private string device;

	private string cookies = "";

	public Action<string> Log = (string s) =>
	{
	};

	private static readonly Regex KrcLine = new Regex("^\\[(\\d+),(\\d+)\\](.*)$", RegexOptions.Compiled);

	private static readonly Regex KrcWord = new Regex("<(\\d+),(\\d+),\\d+>([^<]*)", RegexOptions.Compiled);

	private static readonly Regex KrcLanguage = new Regex("^\\[language:([A-Za-z0-9+/=]+)\\]", RegexOptions.Multiline | RegexOptions.Compiled);

	private const string AppSalt = "OIlwieks28dk2k092lksi2UIkp";

	private static readonly Dictionary<string, string> GatewayHeaders = new Dictionary<string, string>
	{
		["kg-rc"] = "1",
		["kg-rec"] = "1",
		["kg-thash"] = "5d816a0",
		["kg-rf"] = "B9EDA08A64250DEFFBCADDEE00F8F25F"
	};

	private const string Mobile = "https://m.kugou.com/";

	private static readonly string[] NotMp3 = new string[12]
	{
		".flac", ".ape", ".wav", ".m4a", ".aac", ".mp4", ".ogg", ".opus", ".kgm", ".kgma",
		".vpr", ".mflac"
	};

	public bool LoggedIn
	{
		get
		{
			lock (gate)
			{
				return token.Length > 0 && userId.Length > 0;
			}
		}
	}

	public string Nickname
	{
		get
		{
			lock (gate)
			{
				return (nick.Length > 0) ? nick : userId;
			}
		}
	}

	public bool Expired { get; private set; }

	public KugouClient(string sessionFile)
	{
		file = sessionFile;
		device = Guid.NewGuid().ToString("N");
		try
		{
			if (file != null && File.Exists(file))
			{
				string[] array = File.ReadAllLines(file);
				if (array.Length >= 1 && array[0].Trim().Length == 32)
				{
					device = array[0].Trim();
				}
				if (array.Length >= 5)
				{
					userId = array[1].Trim();
					token = array[2].Trim();
					nick = array[3].Trim();
					cookies = array[4].Trim();
				}
			}
		}
		catch
		{
		}
	}

	private void Save()
	{
		if (file == null)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(file));
			File.WriteAllLines(file, new string[5] { device, userId, token, nick, cookies });
		}
		catch (Exception ex)
		{
			Log("kugou session save failed: " + ex.Message);
		}
	}

	public void Logout()
	{
		lock (gate)
		{
			userId = (token = (nick = (cookies = "")));
		}
		Expired = false;
		Save();
	}

	private string Signed(params string[] pairs)
	{
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>(StringComparer.Ordinal)
		{
			["appid"] = "1014",
			["srcappid"] = "2919",
			["clientver"] = "20000",
			["clienttime"] = NowMs().ToString(),
			["mid"] = device,
			["uuid"] = device,
			["dfid"] = "-"
		};
		for (int i = 0; i + 1 < pairs.Length; i += 2)
		{
			sortedDictionary[pairs[i]] = pairs[i + 1];
		}
		StringBuilder stringBuilder = new StringBuilder("NVPh5oo715z5DIWAeQlhMDsWXXQV4hwt");
		foreach (KeyValuePair<string, string> item in sortedDictionary)
		{
			stringBuilder.Append(item.Key).Append('=').Append(item.Value);
		}
		stringBuilder.Append("NVPh5oo715z5DIWAeQlhMDsWXXQV4hwt");
		sortedDictionary["signature"] = Http.Md5(stringBuilder.ToString()).ToUpperInvariant();
		return Http.Form(sortedDictionary);
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
	}

	private string Cookie()
	{
		lock (gate)
		{
			return "kg_mid=" + device + ((cookies.Length > 0) ? ("; " + cookies) : "");
		}
	}

	public List<Track> Search(string q, int limit = 40)
	{
		string text = Http.Get("https://msearchretry.kugou.com/api/v3/search/song?format=json&page=1&pagesize=" + limit + "&showtype=1&keyword=" + Uri.EscapeDataString(q), "https://www.kugou.com/");
		List<Track> list = new List<Track>();
		if (!(Json.Path(Json.Parse(text), "data.info") is List<object> list2))
		{
			return list;
		}
		foreach (object item in list2)
		{
			string text2 = (Json.Str(item, "hash") ?? "").ToLowerInvariant();
			if (text2.Length == 32)
			{
				object o = Json.Get(item, "trans_param");
				object o2 = Json.Get(o, "hash_offset");
				long num = Json.Long(item, "privilege", 0L);
				list.Add(new Track
				{
					Source = "kg",
					Key = text2,
					Key2 = (Json.Str(item, "album_id") ?? ""),
					Key3 = (Json.Str(item, "album_audio_id") ?? ""),
					Id = Json.Long(item, "album_audio_id", 0L),
					Name = Strip(Json.Str(item, "songname")),
					Artists = Strip(Json.Str(item, "singername")).Replace("、", " / "),
					Album = Strip(Json.Str(item, "album_name")),
					CoverUrl = (Json.Str(o, "union_cover") ?? "").Replace("{size}", "240").Replace("http://", "https://"),
					DurationMs = Json.Long(item, "duration", 0L) * 1000,
					Fee = ((num == 10) ? 1 : 0),
					ClipStartMs = Json.Long(o2, "start_ms", 0L),
					ClipEndMs = Json.Long(o2, "end_ms", 0L)
				});
			}
		}
		return list;
	}

	private static string Strip(string s)
	{
		return Regex.Replace(s ?? "", "</?em>", "").Trim();
	}

	public Lyrics GetLyrics(Track t)
	{
		List<object> list = Json.Arr(Json.Parse(Http.Get("https://lyrics.kugou.com/search?ver=1&man=yes&client=pc&keyword=" + Uri.EscapeDataString(t.Artists + " - " + t.Name) + "&duration=" + t.DurationMs + "&hash=" + t.Key, "https://www.kugou.com/")), "candidates");
		if (list == null || list.Count == 0)
		{
			return null;
		}
		string text = Json.Str(list[0], "id");
		string text2 = Json.Str(list[0], "accesskey");
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return null;
		}
		string text3 = "https://lyrics.kugou.com/download?ver=1&client=pc&charset=utf8&id=" + Uri.EscapeDataString(text) + "&accesskey=" + Uri.EscapeDataString(text2) + "&fmt=";
		try
		{
			Lyrics lyrics = FromKrc(DecodeKrc(Convert.FromBase64String(Json.Str(Json.Parse(Http.Get(text3 + "krc", "https://www.kugou.com/")), "content") ?? "")), t.Name);
			if (lyrics != null && lyrics.Lines.Count > 0)
			{
				return lyrics;
			}
		}
		catch (Exception ex)
		{
			Log("kugou krc failed: " + ex.Message);
		}
		string text4 = Json.Str(Json.Parse(Http.Get(text3 + "lrc", "https://www.kugou.com/")), "content");
		if (string.IsNullOrEmpty(text4))
		{
			return null;
		}
		return Lyrics.Build(Encoding.UTF8.GetString(Convert.FromBase64String(text4)), null, null, t.Name);
	}

	public static string DecodeKrc(byte[] data)
	{
		if (data == null || data.Length < 8)
		{
			return "";
		}
		byte[] array = new byte[data.Length - 4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)(data[i + 4] ^ KrcMask[i % KrcMask.Length]);
		}
		using MemoryStream stream = new MemoryStream(array, 2, array.Length - 2);
		using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		deflateStream.CopyTo(memoryStream);
		return Encoding.UTF8.GetString(memoryStream.ToArray()).TrimStart('\ufeff');
	}

	public static Lyrics FromKrc(string krc, string title = null)
	{
		if (string.IsNullOrWhiteSpace(krc))
		{
			return null;
		}
		List<object> list = null;
		Match match = KrcLanguage.Match(krc);
		if (match.Success)
		{
			try
			{
				List<object> list2 = Json.Arr(Json.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(match.Groups[1].Value))), "content");
				if (list2 != null)
				{
					foreach (object item in list2)
					{
						if (Json.Long(item, "type", -1L) == 1)
						{
							list = Json.Arr(item, "lyricContent");
						}
					}
				}
			}
			catch
			{
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = 0;
		string[] array = krc.Split('\n', StringSplitOptions.None);
		foreach (string text in array)
		{
			Match match2 = KrcLine.Match(text.Trim('\r', ' '));
			if (!match2.Success)
			{
				continue;
			}
			long num2 = long.Parse(match2.Groups[1].Value);
			stringBuilder.Append('[').Append(num2).Append(',')
				.Append(match2.Groups[2].Value)
				.Append(']');
			foreach (Match item2 in KrcWord.Matches(match2.Groups[3].Value))
			{
				stringBuilder.Append('(').Append(num2 + long.Parse(item2.Groups[1].Value)).Append(',')
					.Append(item2.Groups[2].Value)
					.Append(",0)")
					.Append(item2.Groups[3].Value.Replace('(', '（').Replace(')', '）'));
			}
			stringBuilder.Append('\n');
			if (list != null && num < list.Count)
			{
				string text2 = ((list[num] is List<object> { Count: >0 } list3) ? string.Concat(list3).Trim() : "");
				if (text2.Length > 0)
				{
					stringBuilder2.Append('[').Append((num2 / 60000).ToString("00")).Append(':')
						.Append(((double)(num2 % 60000) / 1000.0).ToString("00.000", CultureInfo.InvariantCulture))
						.Append(']')
						.Append(text2)
						.Append('\n');
				}
			}
			num++;
		}
		return Lyrics.Build(null, stringBuilder.ToString(), stringBuilder2.ToString(), title);
	}

	public SongUrl GetSongUrl(Track t)
	{
		SongUrl songUrl = null;
		if (LoggedIn)
		{
			try
			{
				songUrl = Read(WebSongInfo(t, withAlbum: true), t) ?? Read(WebSongInfo(t, withAlbum: false), t);
			}
			catch (Exception ex)
			{
				Log("kugou web song info failed: " + ex.Message);
			}
			if (songUrl != null && !songUrl.Trial)
			{
				return songUrl;
			}
		}
		SongUrl songUrl2 = null;
		try
		{
			songUrl2 = Read(Json.Parse(Http.Get("https://m.kugou.com/app/i/getSongInfo.php?cmd=playInfo&hash=" + t.Key, "https://m.kugou.com/", Cookie())), t);
		}
		catch (Exception ex2)
		{
			Log("kugou guest song info failed: " + ex2.Message);
		}
		if (songUrl2 != null && !songUrl2.Trial)
		{
			return songUrl2;
		}
		if (LoggedIn)
		{
			string[] array = (Plugin.PreferHighQuality ? new string[2] { "320", "128" } : new string[2] { "128", "320" });
			foreach (string quality in array)
			{
				bool[] array2 = new bool[2] { true, false };
				foreach (bool withAlbum in array2)
				{
					SongUrl songUrl3 = null;
					try
					{
						songUrl3 = Read(AppUrl(t, quality, withAlbum), t);
					}
					catch (Exception ex3)
					{
						Log("kugou app url failed: " + ex3.Message);
					}
					if (songUrl3 != null && !songUrl3.Trial)
					{
						return songUrl3;
					}
					if (songUrl3 != null && songUrl == null)
					{
						songUrl = songUrl3;
					}
				}
			}
		}
		return songUrl ?? songUrl2;
	}

	private static string Sign(SortedDictionary<string, string> p, string body, string salt)
	{
		StringBuilder stringBuilder = new StringBuilder(salt);
		foreach (KeyValuePair<string, string> item in p)
		{
			stringBuilder.Append(item.Key).Append('=').Append(item.Value);
		}
		stringBuilder.Append(body).Append(salt);
		return Http.Md5(stringBuilder.ToString());
	}

	private string AppMid()
	{
		return BigInteger.Parse("0" + Http.Md5(device), NumberStyles.HexNumber).ToString();
	}

	private object AppUrl(Track t, string quality, bool withAlbum)
	{
		string text;
		string value;
		lock (gate)
		{
			text = userId;
			value = token;
		}
		string text2 = t.Key.ToLowerInvariant();
		string text3 = AppMid();
		string value2 = (NowMs() / 1000).ToString();
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>(StringComparer.Ordinal)
		{
			["appid"] = "1005",
			["clientver"] = "11430",
			["clienttime"] = value2,
			["mid"] = text3,
			["uuid"] = device,
			["dfid"] = "-",
			["userid"] = text,
			["token"] = value,
			["hash"] = text2,
			["quality"] = quality,
			["album_id"] = ((withAlbum && t.Key2.Length > 0) ? t.Key2 : "0"),
			["album_audio_id"] = ((withAlbum && t.Key3.Length > 0) ? t.Key3 : "0"),
			["area_code"] = "1",
			["ssa_flag"] = "is_fromtrack",
			["version"] = "11430",
			["page_id"] = "151369488",
			["ppage_id"] = "463467626,350369493,788954147",
			["behavior"] = "play",
			["pid"] = "2",
			["cmd"] = "26",
			["pidversion"] = "3001",
			["IsFreePart"] = "0",
			["cdnBackup"] = "1",
			["module"] = ""
		};
		sortedDictionary["key"] = Http.Md5(text2 + "57ae12eb6890223e355ccfcb74edf70d1005" + text3 + text);
		sortedDictionary["signature"] = Sign(sortedDictionary, "", "OIlwieks28dk2k092lksi2UIkp");
		Dictionary<string, string> headers = new Dictionary<string, string>(GatewayHeaders)
		{
			["x-router"] = "trackercdn.kugou.com",
			["mid"] = text3,
			["dfid"] = "-",
			["clienttime"] = value2
		};
		object obj = Json.Parse(Http.Send("https://gateway.kugou.com/v5/url?" + Http.Form(sortedDictionary), null, null, null, Cookie(), follow: true, null, headers).Text);
		Log("kugou app url " + text2 + " " + quality + ": status " + Json.Long(obj, "status", 0L) + ", error " + Json.Long(obj, "error_code", 0L));
		return obj;
	}

	private object CloudList(string path, Dictionary<string, object> body)
	{
		string value;
		string value2;
		lock (gate)
		{
			value = userId;
			value2 = token;
		}
		string value3 = NowMs().ToString();
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>(StringComparer.Ordinal)
		{
			["appid"] = "1014",
			["clientver"] = "20000",
			["srcappid"] = "2919",
			["clienttime"] = value3,
			["uuid"] = value3,
			["mid"] = device,
			["dfid"] = "-",
			["userid"] = value,
			["token"] = value2,
			["plat"] = "1"
		};
		string text = Json.Write(body);
		sortedDictionary["signature"] = Sign(sortedDictionary, text, "NVPh5oo715z5DIWAeQlhMDsWXXQV4hwt");
		Dictionary<string, string> headers = new Dictionary<string, string>(GatewayHeaders)
		{
			["x-router"] = "cloudlist.service.kugou.com",
			["mid"] = device,
			["dfid"] = "-",
			["clienttime"] = value3
		};
		object o = Json.Parse(Http.Send("https://gateway.kugou.com" + path + "?" + Http.Form(sortedDictionary), Encoding.UTF8.GetBytes(text), "application/json", null, Cookie(), follow: true, "Mozilla/5.0", headers).Text);
		long num = Json.Long(o, "error_code", 0L);
		if (Json.Long(o, "status", 0L) != 1)
		{
			Log("kugou cloud list " + path + ": status " + Json.Long(o, "status", 0L) + ", error " + num);
			if (num == 20017)
			{
				Expired = true;
			}
			throw new Exception(num switch
			{
				30020L => "酷狗要求额外的安全验证，稍后再试", 
				20017L => "酷狗登录过期了，请重新扫码", 
				_ => "酷狗没有返回歌单（错误 " + num + "）", 
			});
		}
		return Json.Get(o, "data");
	}

	private static Track ParseAny(object s)
	{
		string text = "";
		string[] array = new string[5] { "hash", "Hash", "filehash", "FileHash", "audio_hash" };
		foreach (string key in array)
		{
			string text2 = Json.Str(s, key);
			if (!string.IsNullOrEmpty(text2) && text2.Length == 32)
			{
				text = text2.ToLowerInvariant();
				break;
			}
		}
		if (text.Length == 0)
		{
			string text3 = Json.Str(Json.Get(s, "audio_info"), "hash_128") ?? Json.Str(Json.Get(s, "audio_info"), "hash");
			if (text3 != null && text3.Length == 32)
			{
				text = text3.ToLowerInvariant();
			}
		}
		if (text.Length == 0)
		{
			return null;
		}
		string text4 = Strip(Json.Str(s, "filename") ?? Json.Str(s, "FileName") ?? Json.Str(s, "name") ?? "");
		string text5 = Strip(Json.Str(s, "songname") ?? Json.Str(s, "audio_name") ?? "");
		int num = text4.IndexOf(" - ", StringComparison.Ordinal);
		if (text5.Length == 0)
		{
			text5 = ((num > 0) ? text4.Substring(num + 3) : text4);
		}
		List<string> list = new List<string>();
		array = new string[2] { "singerinfo", "authors" };
		foreach (string key2 in array)
		{
			List<object> list2 = Json.Arr(s, key2);
			if (list2 == null)
			{
				continue;
			}
			foreach (object item in list2)
			{
				string text6 = Json.Str(item, "name") ?? Json.Str(item, "author_name");
				if (!string.IsNullOrEmpty(text6))
				{
					list.Add(Strip(text6));
				}
			}
			if (list.Count > 0)
			{
				break;
			}
		}
		string artists = ((list.Count > 0) ? string.Join(" / ", list) : Strip(Json.Str(s, "singername") ?? ((num > 0) ? text4.Substring(0, num) : "")).Replace("、", " / "));
		long num2 = Json.Long(s, "timelen", 0L);
		if (num2 <= 0)
		{
			num2 = Json.Long(s, "timeLen", 0L);
		}
		if (num2 <= 0)
		{
			num2 = Json.Long(s, "duration", 0L) * 1000;
		}
		object o = Json.Get(s, "trans_param");
		object o2 = Json.Get(o, "hash_offset");
		string text7 = Json.Str(s, "imgurl") ?? Json.Str(s, "album_sizable_cover") ?? Json.Str(o, "union_cover") ?? "";
		string text8 = Json.Str(s, "album_id") ?? Json.Str(s, "albumId") ?? Json.Str(Json.Get(s, "album_info"), "album_id") ?? "";
		string text9 = Json.Str(s, "album_audio_id") ?? Json.Str(s, "mixsongid") ?? Json.Str(Json.Get(s, "base"), "album_audio_id") ?? "";
		long num3 = Json.Long(s, "privilege", 0L);
		return new Track
		{
			Source = "kg",
			Key = text,
			Key2 = ((text8 == "0") ? "" : text8),
			Key3 = ((text9 == "0") ? "" : text9),
			Id = Json.Long(s, "album_audio_id", 0L),
			Name = text5,
			Artists = artists,
			Album = Strip(Json.Str(s, "album_name") ?? Json.Str(s, "remark") ?? ""),
			CoverUrl = text7.Replace("{size}", "240").Replace("http://", "https://"),
			DurationMs = num2,
			Fee = ((num3 == 10) ? 1 : 0),
			ClipStartMs = Json.Long(o2, "start_ms", 0L),
			ClipEndMs = Json.Long(o2, "end_ms", 0L)
		};
	}

	private static List<Track> Songs(List<object> arr)
	{
		List<Track> list = new List<Track>();
		if (arr != null)
		{
			foreach (object item in arr)
			{
				Track track = ParseAny(item);
				if (track != null)
				{
					list.Add(track);
				}
			}
		}
		return list;
	}

	public List<Track> NewSongs()
	{
		return Songs(Json.Arr(Json.Parse(Http.Get("https://m.kugou.com/?json=true", "https://m.kugou.com/")), "data"));
	}

	public List<Playlist> RecommendPlaylists()
	{
		List<Playlist> list = new List<Playlist>();
		if (Json.Path(Json.Parse(Http.Get("https://m.kugou.com/plist/index&json=true", "https://m.kugou.com/")), "plist.list.info") is List<object> list2)
		{
			foreach (object item in list2)
			{
				long num = Json.Long(item, "specialid", 0L);
				if (num > 0)
				{
					list.Add(new Playlist
					{
						Id = num,
						Source = "kg",
						Name = Strip(Json.Str(item, "specialname")),
						Count = (int)Json.Long(item, "songcount", 0L),
						CoverUrl = (Json.Str(item, "imgurl") ?? "").Replace("{size}", "240"),
						Note = Strip(Json.Str(item, "username"))
					});
				}
			}
		}
		return list;
	}

	public List<Playlist> Toplists()
	{
		List<Playlist> list = new List<Playlist>();
		if (Json.Path(Json.Parse(Http.Get("https://m.kugou.com/rank/list&json=true", "https://m.kugou.com/")), "rank.list") is List<object> list2)
		{
			foreach (object item in list2)
			{
				long num = Json.Long(item, "rankid", 0L);
				if (num > 0)
				{
					list.Add(new Playlist
					{
						Id = num,
						Source = "kg",
						Kind = "top",
						Name = Strip(Json.Str(item, "rankname")),
						CoverUrl = (Json.Str(item, "imgurl") ?? "").Replace("{size}", "240"),
						Note = Strip(Json.Str(item, "intro") ?? "")
					});
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(new Playlist
			{
				Id = 8888L,
				Source = "kg",
				Kind = "top",
				Name = "酷狗TOP500"
			});
		}
		return list;
	}

	public List<Playlist> UserPlaylists()
	{
		List<Playlist> list = new List<Playlist>();
		long result;
		string value;
		lock (gate)
		{
			long.TryParse(userId, out result);
			value = token;
		}
		if (result == 0L)
		{
			return list;
		}
		for (int i = 1; i <= 20; i++)
		{
			object o = CloudList("/v7/get_all_list", new Dictionary<string, object>
			{
				["userid"] = result,
				["token"] = value,
				["total_ver"] = 0,
				["type"] = 2,
				["page"] = i,
				["pagesize"] = 50
			});
			List<object> list2 = Json.Arr(o, "info");
			if (list2 == null || list2.Count == 0)
			{
				break;
			}
			foreach (object item2 in list2)
			{
				if (Json.Long(item2, "is_del", 0L) == 1)
				{
					continue;
				}
				long id = Json.Long(item2, "listid", 0L);
				if (id > 0 && !list.Exists((Playlist p) => p.Id == id))
				{
					bool flag = Json.Long(item2, "is_def", 0L) == 2;
					Playlist item = new Playlist
					{
						Id = id,
						Source = "kg",
						Kind = "mine",
						Name = Strip(Json.Str(item2, "name")),
						Count = (int)Json.Long(item2, "count", 0L),
						CoverUrl = (Json.Str(item2, "pic") ?? "").Replace("{size}", "240"),
						Mine = (Json.Long(item2, "type", 0L) == 0)
					};
					if (flag)
					{
						list.Insert(0, item);
					}
					else
					{
						list.Add(item);
					}
				}
			}
			long num = Json.Long(o, "list_count", 0L) + Json.Long(o, "collect_count", 0L);
			if (list2.Count < 50 || (num > 0 && list.Count >= num))
			{
				break;
			}
		}
		return list;
	}

	public List<Track> PlaylistTracks(Playlist p)
	{
		List<Track> list = new List<Track>();
		for (int i = 1; i <= 20; i++)
		{
			List<object> list2;
			if (p.Kind == "top")
			{
				list2 = Json.Path(Json.Parse(Http.Get("https://m.kugou.com/rank/info/?rankid=" + p.Id + "&page=" + i + "&json=true", "https://m.kugou.com/")), "songs.list") as List<object>;
			}
			else if (p.Kind == "mine")
			{
				long result;
				string value;
				lock (gate)
				{
					long.TryParse(userId, out result);
					value = token;
				}
				list2 = Json.Arr(CloudList("/v4/get_list_all_file", new Dictionary<string, object>
				{
					["userid"] = result,
					["token"] = value,
					["listid"] = p.Id,
					["area_code"] = 1,
					["show_relate_goods"] = 0,
					["allplatform"] = 1,
					["show_cover"] = 1,
					["type"] = 0,
					["page"] = i,
					["pagesize"] = 50
				}), "info");
			}
			else
			{
				list2 = Json.Path(Json.Parse(Http.Get("https://mobiles.kugou.com/api/v3/special/song?specialid=" + p.Id + "&page=" + i + "&pagesize=100&plat=0&version=9108", "https://m.kugou.com/")), "data.info") as List<object>;
			}
			List<Track> list3 = Songs(list2);
			int count = list.Count;
			foreach (Track t in list3)
			{
				if (!list.Exists((Track x) => x.Key == t.Key))
				{
					list.Add(t);
				}
			}
			if (list2 == null || list2.Count == 0 || list.Count == count || (p.Kind == "top" && i >= 5) || list2.Count < ((p.Kind == "mine") ? 50 : ((p.Kind == "top") ? 20 : 100)))
			{
				break;
			}
		}
		return list;
	}

	private object WebSongInfo(Track t, bool withAlbum)
	{
		string text;
		string text2;
		lock (gate)
		{
			text = userId;
			text2 = token;
		}
		string text3 = Signed("hash", t.Key, "album_id", withAlbum ? t.Key2 : "", "platid", "4", "userid", text, "token", text2);
		object obj = Json.Parse(Http.Get("https://wwwapi.kugou.com/play/songinfo?" + text3, "https://www.kugou.com/", Cookie()));
		long num = Json.Long(obj, "err_code", 0L);
		if (num != 0L)
		{
			Log("kugou web song info: err_code " + num);
		}
		switch (num)
		{
		case 20010L:
		case 20017L:
		case 20018L:
		case 51224L:
		case 51225L:
			Expired = true;
			return obj;
		case 0L:
			Expired = false;
			break;
		}
		return obj;
	}

	private static SongUrl Read(object root, Track t)
	{
		object o = (Json.Get(root, "data") as Dictionary<string, object>) ?? root;
		string text = (Json.Str(o, "extName") ?? Json.Str(o, "extname") ?? "").ToLowerInvariant();
		if (text.Length > 0 && text != "mp3")
		{
			return null;
		}
		string text2 = null;
		string[] array = new string[4] { "play_url", "url", "play_backup_url", "backup_url" };
		foreach (string key in array)
		{
			object obj = Json.Get(o, key);
			string text3 = obj as string;
			if (obj is List<object> { Count: >0 } list)
			{
				text3 = list[0] as string;
			}
			if (!string.IsNullOrEmpty(text3) && text3.StartsWith("http"))
			{
				text2 = text3;
				break;
			}
		}
		if (text2 == null)
		{
			return null;
		}
		string value = "";
		try
		{
			value = Path.GetExtension(new Uri(text2).AbsolutePath).ToLowerInvariant();
		}
		catch
		{
		}
		if (Array.IndexOf(NotMp3, value) >= 0)
		{
			return null;
		}
		long num = Json.Long(o, "timelength", 0L);
		if (num <= 0)
		{
			num = Json.Long(o, "timeLength", 0L) * 1000;
		}
		bool flag = num > 0 && t.DurationMs > 5000 && num < t.DurationMs - 5000;
		bool flag2 = Json.Long(o, "is_free_part", 0L) == 1;
		bool flag3 = flag | flag2;
		long num2;
		if (t.ClipEndMs > 0)
		{
			num2 = t.ClipEndMs;
		}
		else
		{
			num2 = (flag ? num : (t.ClipStartMs + 60000));
		}
		if (t.CoverUrl.Length == 0)
		{
			string text4 = Json.Str(o, "img") ?? Json.Str(o, "album_img") ?? Json.Str(o, "imgUrl") ?? "";
			if (text4.Length > 0)
			{
				t.CoverUrl = text4.Replace("{size}", "240").Replace("http://", "https://");
			}
		}
		return new SongUrl
		{
			Url = text2.Replace("http://", "https://"),
			Type = "mp3",
			Trial = flag3,
			TrialStartMs = (flag3 ? t.ClipStartMs : 0),
			TrialEndMs = (flag3 ? num2 : 0)
		};
	}

	public QrTicket QrStart()
	{
		object o = Json.Parse(Http.Get("https://login-user.kugou.com/v2/qrcode?" + Signed("clientver", "1000", "type", "1", "plat", "4", "qrcode_txt", "https://h5.kugou.com/apps/loginQRCode/html/index.html?appid=1014&"), "https://www.kugou.com/", Cookie()));
		object o2 = Json.Get(o, "data");
		string text = Json.Str(o2, "qrcode");
		string text2 = Json.Str(o2, "qrcode_img") ?? "";
		if (Json.Long(o, "status", 0L) != 1 || string.IsNullOrEmpty(text))
		{
			throw new Exception("KuGou gave no QR code (error " + Json.Long(o, "error_code", 0L) + ")");
		}
		QrTicket qrTicket = new QrTicket
		{
			Key = text,
			Url = "https://h5.kugou.com/apps/loginQRCode/html/index.html?qrcode=" + text
		};
		int num = text2.IndexOf(',');
		if (text2.StartsWith("data:image") && num > 0)
		{
			try
			{
				qrTicket.Png = Convert.FromBase64String(text2.Substring(num + 1));
			}
			catch
			{
			}
		}
		return qrTicket;
	}

	public QrState QrPoll(QrTicket t)
	{
		object o = Json.Parse(Http.Get("https://login-user.kugou.com/v2/get_userinfo_qrcode?" + Signed("clientver", "1000", "plat", "4", "qrcode", t.Key), "https://www.kugou.com/", Cookie()));
		object obj = Json.Get(o, "data");
		if (Json.Long(o, "status", 0L) != 1)
		{
			Log("kugou qr poll: error " + Json.Long(o, "error_code", 0L));
			return QrState.Failed;
		}
		long num = Json.Long(obj, "status", 0L);
		long num2 = num;
		if ((ulong)num2 <= 4uL)
		{
			switch ((int)num2)
			{
			case 1:
				return QrState.Waiting;
			case 2:
				return QrState.Scanned;
			case 0:
				return QrState.Expired;
			case 4:
			{
				object o2 = Json.Get(obj, "userinfo") ?? Json.Get(obj, "user_info") ?? obj;
				string text = Json.Str(o2, "userid") ?? Json.Str(obj, "userid");
				string text2 = Json.Str(o2, "token") ?? Json.Str(obj, "token");
				string name = Json.Str(o2, "nickname") ?? Json.Str(obj, "nickname") ?? "";
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					Log("kugou login: no token in the answer");
					return QrState.Failed;
				}
				try
				{
					return Exchange(text, text2, name) ? QrState.Success : QrState.Failed;
				}
				catch (Exception ex)
				{
					Log("kugou login failed: " + ex.Message);
					return QrState.Failed;
				}
			}
			}
		}
		return QrState.Failed;
	}

	private bool Exchange(string id, string qrToken, string name)
	{
		long num = NowMs();
		byte[] array = new byte[16];
		using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
		{
			randomNumberGenerator.GetBytes(array);
		}
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[b % "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length]);
		}
		string[] array3 = EncryptToken(qrToken, stringBuilder.ToString(), num);
		string text = Signed("clientver", "20000", "clienttime", (num / 1000).ToString(), "dev", "web", "userid", id, "plat", "4", "clienttime_ms", num.ToString(), "pk", array3[0], "params", array3[1]);
		HttpResult httpResult = Http.Send("https://loginservice.kugou.com/v1/login_by_token_get?" + text, new byte[0], null, "https://www.kugou.com/", "kg_mid=" + device);
		object o = Json.Parse(httpResult.Text);
		if (Json.Long(o, "status", 0L) != 1)
		{
			Log("kugou session exchange refused: error " + Json.Long(o, "error_code", 0L));
			return false;
		}
		Dictionary<string, string> jar = new Dictionary<string, string>();
		Http.Collect(jar, httpResult.SetCookies);
		object o2 = Json.Get(o, "data");
		string text2 = CookiePart(jar, "t");
		string text3 = CookiePart(jar, "KugooID");
		if (text2.Length == 0)
		{
			text2 = Json.Str(o2, "token") ?? "";
		}
		if (text3.Length == 0)
		{
			text3 = Json.Str(o2, "userid") ?? id;
		}
		if (text2.Length == 0)
		{
			Log("kugou session exchange: no token");
			return false;
		}
		string text4 = Json.Str(o2, "nickname");
		Expired = false;
		lock (gate)
		{
			userId = text3;
			token = text2;
			nick = (string.IsNullOrEmpty(text4) ? name : text4);
			cookies = Http.CookieHeader(jar);
		}
		Save();
		return true;
	}

	private static string CookiePart(Dictionary<string, string> jar, string name)
	{
		if (!jar.TryGetValue("KuGoo", out var value))
		{
			return "";
		}
		string[] array = value.Split('&', StringSplitOptions.None);
		foreach (string text in array)
		{
			if (text.StartsWith(name + "="))
			{
				try
				{
					return Uri.UnescapeDataString(text.Substring(name.Length + 1));
				}
				catch
				{
					return "";
				}
			}
		}
		return "";
	}

	public static string[] EncryptToken(string token, string key, long nowMs)
	{
		string text = Http.Md5(key);
		byte[] b;
		using (Aes aes = Aes.Create())
		{
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			aes.Key = Encoding.ASCII.GetBytes(text);
			aes.IV = Encoding.ASCII.GetBytes(text.Substring(16));
			byte[] bytes = Encoding.UTF8.GetBytes("{\"token\":\"" + token + "\"}");
			using ICryptoTransform cryptoTransform = aes.CreateEncryptor();
			b = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		}
		byte[] bytes2 = Encoding.ASCII.GetBytes("{\"clienttime_ms\":" + nowMs + ",\"key\":\"" + key + "\"}");
		byte[] array = new byte[129];
		for (int i = 0; i < bytes2.Length && i < 128; i++)
		{
			array[127 - i] = bytes2[i];
		}
		BigInteger modulus = BigInteger.Parse("0B1B1EC76A1BBDBF0D18E8CD9A87E53FA3881E2F004C67C9DDA2CA677DBEFA3D61DF8463FE12D84FF4B4699E02C9D41CAB917F5A8FB9E35580C4BDF97763A0420A476295D763EE10174E6F9EBF7DF8A77BA5B20CDA4EE705DEF5BBA3C88567B9656E52C9CD5CD95CA735FF2D25F762B133273EEEB7B4F3EA8B6DA29040F3B67CD", NumberStyles.HexNumber);
		string text2 = BigInteger.ModPow(new BigInteger(array), 65537, modulus).ToString("x").TrimStart('0');
		text2 = text2.PadLeft((text2.Length + 3) / 4 * 4, '0');
		return new string[2]
		{
			text2,
			Hex(b)
		};
	}

	private static string Hex(byte[] b)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b2 in b)
		{
			stringBuilder.Append(b2.ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
