using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using AoenMusicPlayer.Peak;
using System.Text.RegularExpressions;

namespace AoenMusicPlayer.Core;

public sealed class QqClient
{
	private const string Referer = "https://y.qq.com/";

	private const string AppId = "716027609";

	private const string ThirdAid = "100497308";

	private const string Daid = "383";

	private readonly string file;

	private readonly object gate = new object();

	private string uin = "";

	private string key = "";

	private string nick = "";

	private string guid;

	private string refreshKey = "";

	private string refreshToken = "";

	private string openId = "";

	private string unionId = "";

	private long keyExpiresAt;

	private long keyIssuedAt;

	public Action<string> Log = (string s) =>
	{
	};

	private long nextRenewTry;

	private string encUin = "";

	private static readonly Regex CbArg = new Regex("'([^']*)'", RegexOptions.Compiled);

	public bool LoggedIn
	{
		get
		{
			lock (gate)
			{
				return key.Length > 0 && uin.Length > 0;
			}
		}
	}

	public string Uin
	{
		get
		{
			lock (gate)
			{
				return uin;
			}
		}
	}

	public string Nickname
	{
		get
		{
			lock (gate)
			{
				return (nick.Length > 0) ? nick : uin;
			}
		}
	}

	public bool Expired { get; private set; }

	public QqClient(string sessionFile)
	{
		file = sessionFile;
		guid = Guid.NewGuid().ToString("N").ToUpperInvariant();
		try
		{
			if (file != null && File.Exists(file))
			{
				string[] array = File.ReadAllLines(file);
				if (array.Length >= 3)
				{
					uin = array[0].Trim();
					key = array[1].Trim();
					nick = array[2].Trim();
				}
				if (array.Length >= 4 && array[3].Trim().Length == 32)
				{
					guid = array[3].Trim();
				}
				if (array.Length >= 10)
				{
					refreshKey = array[4].Trim();
					refreshToken = array[5].Trim();
					openId = array[6].Trim();
					unionId = array[7].Trim();
					long.TryParse(array[8].Trim(), out keyExpiresAt);
					long.TryParse(array[9].Trim(), out keyIssuedAt);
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
			File.WriteAllLines(file, new string[10]
			{
				uin,
				key,
				nick,
				guid,
				refreshKey,
				refreshToken,
				openId,
				unionId,
				keyExpiresAt.ToString(),
				keyIssuedAt.ToString()
			});
		}
		catch (Exception ex)
		{
			Log("qq session save failed: " + ex.Message);
		}
	}

	public void Logout()
	{
		lock (gate)
		{
			uin = (key = (nick = (refreshKey = (refreshToken = (openId = (unionId = ""))))));
			keyExpiresAt = (keyIssuedAt = 0L);
		}
		Expired = false;
		try
		{
			if (file != null && File.Exists(file))
			{
				File.Delete(file);
			}
		}
		catch
		{
		}
	}

	private string Cookie()
	{
		lock (gate)
		{
			return (key.Length == 0) ? "" : ("uin=" + uin + "; qqmusic_uin=" + uin + "; qm_keyst=" + key + "; qqmusic_key=" + key);
		}
	}

	public List<Track> Search(string q, int limit = 40)
	{
		string text = Http.Get("https://c.y.qq.com/soso/fcgi-bin/client_search_cp?format=json&p=1&n=" + limit + "&w=" + Uri.EscapeDataString(q), "https://y.qq.com/");
		List<Track> list = new List<Track>();
		if (!(Json.Path(Json.Parse(text), "data.song.list") is List<object> list2))
		{
			return list;
		}
		foreach (object item in list2)
		{
			string text2 = Json.Str(item, "songmid");
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			List<string> list3 = new List<string>();
			List<object> list4 = Json.Arr(item, "singer");
			if (list4 != null)
			{
				foreach (object item2 in list4)
				{
					string text3 = Json.Str(item2, "name");
					if (!string.IsNullOrEmpty(text3))
					{
						list3.Add(Clean(text3));
					}
				}
			}
			string text4 = Json.Str(item, "albummid") ?? "";
			string text5 = Json.Str(item, "strMediaMid");
			if (string.IsNullOrEmpty(text5))
			{
				text5 = Json.Str(item, "media_mid");
			}
			list.Add(new Track
			{
				Source = "qq",
				Key = text2,
				Key2 = (string.IsNullOrEmpty(text5) ? text2 : text5),
				Id = Json.Long(item, "songid", 0L),
				Name = Clean(Json.Str(item, "songname") ?? ""),
				Artists = string.Join(" / ", list3),
				Album = Clean(Json.Str(item, "albumname") ?? ""),
				CoverUrl = ((text4.Length > 0) ? ("https://y.gtimg.cn/music/photo_new/T002R300x300M000" + text4 + ".jpg") : ""),
				DurationMs = Json.Long(item, "interval", 0L) * 1000,
				Fee = ((Json.Long(Json.Get(item, "pay"), "payplay", 0L) == 1) ? 1 : 0)
			});
		}
		return list;
	}

	private static string Clean(string s)
	{
		return WebUtility.HtmlDecode(s ?? "").Trim();
	}

	public Lyrics GetLyrics(Track t)
	{
		object o = Json.Parse(Http.Get("https://c.y.qq.com/lyric/fcgi-bin/fcg_query_lyric_new.fcg?format=json&nobase64=0&g_tk=5381&songmid=" + Uri.EscapeDataString(t.Key), "https://y.qq.com/"));
		string text = Decode(Json.Str(o, "lyric"));
		string translation = Decode(Json.Str(o, "trans"));
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return Lyrics.Build(text, null, translation, t.Name);
	}

	private static string Decode(string b64)
	{
		if (string.IsNullOrEmpty(b64))
		{
			return "";
		}
		try
		{
			return WebUtility.HtmlDecode(Encoding.UTF8.GetString(Convert.FromBase64String(b64)));
		}
		catch
		{
			return "";
		}
	}

	private object Musicu(string module, string method, Dictionary<string, object> param, bool desktop = false, bool withAccount = true)
	{
		string value;
		string text;
		lock (gate)
		{
			value = uin;
			text = key;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["ct"] = (desktop ? 19 : 24),
			["cv"] = (desktop ? 2201 : 0),
			["format"] = "json"
		};
		if (withAccount && text.Length > 0)
		{
			dictionary["uin"] = value;
			dictionary["authst"] = text;
			dictionary["g_tk"] = Hash(text, 5381);
			dictionary["tmeLoginType"] = 2;
		}
		Dictionary<string, object> v = new Dictionary<string, object>
		{
			["comm"] = dictionary,
			["req_0"] = new Dictionary<string, object>
			{
				["module"] = module,
				["method"] = method,
				["param"] = param
			}
		};
		return Json.Parse(Http.Send("https://u.y.qq.com/cgi-bin/musicu.fcg", Encoding.UTF8.GetBytes(Json.Write(v)), "application/json", "https://y.qq.com/", withAccount ? Cookie() : null).Text);
	}

	private static long ReqCode(object o)
	{
		long num = Json.Long(o, "code", -1L);
		if (num == 0L)
		{
			return Json.Long(Json.Get(o, "req_0"), "code", -1L);
		}
		return num;
	}

	public SongUrl GetSongUrl(Track t)
	{
		RenewIfDue();
		string value;
		lock (gate)
		{
			value = ((uin.Length > 0) ? uin : "0");
		}
		string text = t.Key2;
		if (string.IsNullOrEmpty(text) || text == t.Key)
		{
			text = MediaMid(t) ?? t.Key;
		}
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				["guid"] = guid,
				["uin"] = value,
				["ctx"] = 0,
				["songmid"] = new List<object> { t.Key, t.Key },
				["songtype"] = new List<object> { 0, 0 },
				["filename"] = new List<object>
				{
					"M500" + text + ".mp3",
					"M800" + text + ".mp3"
				}
			};
			if (!flag)
			{
				dictionary["loginflag"] = 1;
				dictionary["platform"] = "20";
			}
			object o;
			try
			{
				o = Musicu(flag ? "music.vkey.GetVkey" : "vkey.GetVkeyServer", flag ? "UrlGetVkey" : "CgiGetVkey", dictionary, flag);
			}
			catch (Exception ex)
			{
				Log("qq song url (" + (flag ? "desktop" : "web") + ") failed: " + ex.Message);
				continue;
			}
			long num = ReqCode(o);
			object data = Json.Path(o, "req_0.data");
			SongUrl songUrl = ((num == 0L) ? ReadVkey(data) : null);
			Log("qq song url " + t.Key + " " + (flag ? "desktop" : "web") + ": code " + num + ", " + ((songUrl != null) ? "ok" : "none"));
			if (songUrl != null)
			{
				Expired = false;
				return songUrl;
			}
		}
		if (LoggedIn)
		{
			try
			{
				long num2 = ReqCode(Musicu("music.UserInfo.userInfoServer", "GetLoginUserInfo", new Dictionary<string, object>(), desktop: true));
				if (num2 == 1000 || num2 == 104400 || num2 == 104401)
				{
					Expired = true;
				}
				Log("qq login check: code " + num2 + (Expired ? " (expired)" : ""));
			}
			catch
			{
			}
		}
		return null;
	}

	private static SongUrl ReadVkey(object data)
	{
		List<string> list = new List<string>();
		List<object> list2 = Json.Arr(data, "sip");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				string text = item as string;
				if (!string.IsNullOrEmpty(text) && text.StartsWith("http"))
				{
					list.Add(text.Replace("http://", "https://"));
				}
			}
		}
		list.Add("https://isure.stream.qqmusic.qq.com/");
		List<object> list3 = Json.Arr(data, "midurlinfo");
		if (list3 == null)
		{
			return null;
		}
		SongUrl low = null;
		SongUrl high = null;
		for (int i = 0; i < list3.Count; i++)
		{
			if (Json.Get(list3[i], "result") != null && Json.Long(list3[i], "result", 0L) != 0L)
			{
				continue;
			}
			string text2 = Json.Str(list3[i], "purl");
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			string text3 = (text2.StartsWith("http") ? text2 : (list[0].TrimEnd('/') + "/" + text2.TrimStart('/')));
			string path = text3.Split('?', StringSplitOptions.None)[0];
			if (!path.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string fileName = path.Substring(path.LastIndexOf('/') + 1);
			int bitrate;
			if (fileName.StartsWith("M800") || fileName.StartsWith("F000"))
			{
				bitrate = 320000;
			}
			else if (fileName.StartsWith("M500"))
			{
				bitrate = 128000;
			}
			else
			{
				bitrate = ((i == 0) ? 128000 : 320000);
			}
			SongUrl songUrl = new SongUrl
			{
				Url = text3.Replace("http://", "https://"),
				Type = "mp3",
				Bitrate = bitrate
			};
			if (bitrate >= 320000)
			{
				if (high == null)
				{
					high = songUrl;
				}
			}
			else if (low == null)
			{
				low = songUrl;
			}
		}
		return Plugin.PreferHighQuality ? (high ?? low) : (low ?? high);
	}

	private string MediaMid(Track t)
	{
		try
		{
			string text = Json.Str(Json.Path(Musicu("music.pf_song_detail_svr", "get_song_detail_yqq", new Dictionary<string, object> { ["song_mid"] = t.Key }), "req_0.data.track_info.file"), "media_mid");
			return string.IsNullOrEmpty(text) ? null : text;
		}
		catch
		{
			return null;
		}
	}

	public void RenewIfDue()
	{
		string text;
		string text2;
		long num;
		long num2;
		lock (gate)
		{
			text = refreshKey;
			text2 = key;
			num = keyExpiresAt;
			num2 = keyIssuedAt;
		}
		if (text.Length == 0 || text2.Length == 0)
		{
			return;
		}
		long num3 = NowMs();
		if (!((num > 0) ? (num3 > num - 129600000) : (num3 > num2 + 86400000)) || num3 < nextRenewTry)
		{
			return;
		}
		nextRenewTry = num3 + 600000;
		try
		{
			Dictionary<string, object> param;
			lock (gate)
			{
				param = new Dictionary<string, object>
				{
					["openid"] = openId,
					["refresh_token"] = refreshToken,
					["str_musicid"] = uin,
					["musickey"] = key,
					["unionid"] = unionId,
					["refresh_key"] = refreshKey,
					["loginMode"] = 2
				};
			}
			object o = Musicu("music.login.LoginServer", "Login", param);
			object obj = Json.Path(o, "req_0.data");
			string value = Json.Str(obj, "musickey");
			Log("qq login renewal: code " + ReqCode(o) + ", key " + (string.IsNullOrEmpty(value) ? "missing" : "renewed"));
			if (!string.IsNullOrEmpty(value))
			{
				lock (gate)
				{
					key = value;
				}
				KeepRenewal(obj);
				Expired = false;
				Save();
			}
		}
		catch (Exception ex)
		{
			Log("qq login renewal failed: " + ex.Message);
		}
	}

	private void KeepRenewal(object data)
	{
		string value = Json.Str(data, "refresh_key");
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		long num = NowMs();
		long num2 = Json.Long(data, "musickeyCreateTime", 0L);
		long num3 = Json.Long(data, "keyExpiresIn", 0L);
		long num4 = ((num2 > 0 && num3 > 0) ? ((num2 + num3) * 1000) : 0);
		if (num4 < num || num4 > num + 604800000)
		{
			num4 = 0L;
		}
		lock (gate)
		{
			refreshKey = value;
			refreshToken = Json.Str(data, "refresh_token") ?? refreshToken;
			openId = Json.Str(data, "openid") ?? openId;
			unionId = Json.Str(data, "unionid") ?? unionId;
			keyExpiresAt = num4;
			keyIssuedAt = num;
		}
	}

	private static Track ParseSong(object s)
	{
		string text = Json.Str(s, "mid") ?? Json.Str(s, "songmid");
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		List<string> list = new List<string>();
		List<object> list2 = Json.Arr(s, "singer");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				string text2 = Json.Str(item, "name");
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add(Clean(text2));
				}
			}
		}
		object o = Json.Get(s, "album");
		string text3 = Json.Str(o, "mid") ?? Json.Str(s, "albummid") ?? "";
		string text4 = Json.Str(Json.Get(s, "file"), "media_mid");
		object o2 = Json.Get(s, "pay");
		return new Track
		{
			Source = "qq",
			Key = text,
			Key2 = (string.IsNullOrEmpty(text4) ? text : text4),
			Id = Json.Long(s, "id", 0L),
			Name = Clean(Json.Str(s, "name") ?? Json.Str(s, "title") ?? ""),
			Artists = string.Join(" / ", list),
			Album = Clean(Json.Str(o, "name") ?? ""),
			CoverUrl = ((text3.Length > 0) ? ("https://y.gtimg.cn/music/photo_new/T002R300x300M000" + text3 + ".jpg") : ""),
			DurationMs = Json.Long(s, "interval", 0L) * 1000,
			Fee = ((Json.Long(o2, "pay_play", 0L) == 1) ? 1 : 0)
		};
	}

	private static List<Track> Songs(List<object> arr)
	{
		List<Track> list = new List<Track>();
		if (arr != null)
		{
			foreach (object item in arr)
			{
				Track track = ParseSong(item);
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
		return Songs(Json.Arr(Json.Path(Musicu("newsong.NewSongServer", "get_new_song_info", new Dictionary<string, object> { ["type"] = 5 }, desktop: false, withAccount: false), "req_0.data"), "songlist"));
	}

	public List<Playlist> RecommendPlaylists()
	{
		List<Playlist> list = new List<Playlist>();
		if (LoggedIn)
		{
			try
			{
				List<object> list2 = Json.Arr(Json.Path(Musicu("music.playlist.PlaylistSquare", "GetRecommendFeed", new Dictionary<string, object>
				{
					["From"] = 0,
					["Size"] = 30
				}), "req_0.data"), "List");
				if (list2 != null)
				{
					foreach (object item in list2)
					{
						object o = Json.Path(item, "Playlist.basic");
						long num = Json.Long(o, "tid", 0L);
						if (num > 0)
						{
							list.Add(new Playlist
							{
								Id = num,
								Source = "qq",
								Name = Clean(Json.Str(o, "title")),
								Count = (int)Json.Long(o, "song_cnt", 0L),
								CoverUrl = (Json.Str(Json.Get(o, "cover"), "default_url") ?? ""),
								Note = Clean(Json.Str(Json.Get(o, "creator"), "nick"))
							});
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log("qq recommended playlists failed: " + ex.Message);
			}
			if (list.Count > 0)
			{
				return list;
			}
		}
		List<object> list3 = Json.Arr(Json.Path(Musicu("playlist.HotRecommendServer", "get_hot_recommend", new Dictionary<string, object>
		{
			["async"] = 1,
			["cmd"] = 2
		}, desktop: false, withAccount: false), "req_0.data"), "v_hot");
		if (list3 != null)
		{
			foreach (object item2 in list3)
			{
				long num2 = Json.Long(item2, "content_id", 0L);
				if (num2 > 0)
				{
					list.Add(new Playlist
					{
						Id = num2,
						Source = "qq",
						Name = Clean(Json.Str(item2, "title")),
						CoverUrl = (Json.Str(item2, "cover") ?? "").Replace("http://", "https://"),
						Note = Clean(Json.Str(item2, "username"))
					});
				}
			}
		}
		return list;
	}

	public List<Playlist> Toplists()
	{
		object o = Musicu("music.musicToplist.Toplist", "GetAll", new Dictionary<string, object>(), desktop: false, withAccount: false);
		List<Playlist> list = new List<Playlist>();
		List<object> list2 = Json.Arr(Json.Path(o, "req_0.data"), "group");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				List<object> list3 = Json.Arr(item, "toplist");
				if (list3 == null)
				{
					continue;
				}
				foreach (object item2 in list3)
				{
					long id = Json.Long(item2, "topId", 0L);
					string text = Json.Str(item2, "title") ?? "";
					if (id > 0 && !list.Exists((Playlist p) => p.Id == id) && text.IndexOf("MV", StringComparison.OrdinalIgnoreCase) < 0)
					{
						list.Add(new Playlist
						{
							Id = id,
							Source = "qq",
							Kind = "top",
							Name = Clean(Json.Str(item2, "title")),
							Count = (int)Json.Long(item2, "totalNum", 0L),
							CoverUrl = (Json.Str(item2, "frontPicUrl") ?? ""),
							Note = Clean(Json.Str(item2, "titleDetail") ?? Json.Str(item2, "period"))
						});
					}
				}
			}
		}
		return list;
	}

	public List<Playlist> UserPlaylists()
	{
		RenewIfDue();
		string text = Uin;
		List<Playlist> list = new List<Playlist>();
		if (text.Length == 0)
		{
			return list;
		}
		object o = Json.Get(Json.Parse(Http.Get("https://c.y.qq.com/rsc/fcgi-bin/fcg_user_created_diss?hostuin=" + text + "&sin=0&size=200&g_tk=5381&loginUin=" + text + "&hostUin=0&format=json&inCharset=utf8&outCharset=utf-8&notice=0&platform=yqq.json&needNewCode=0", "https://y.qq.com/", Cookie())), "data");
		encUin = Json.Str(o, "encrypt_uin") ?? encUin;
		list.Add(new Playlist
		{
			Id = 0L,
			Source = "qq",
			Kind = "liked",
			Name = "我喜欢",
			Mine = true
		});
		List<object> list2 = Json.Arr(o, "disslist");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				long num = Json.Long(item, "tid", 0L);
				if (Json.Long(item, "dirid", 0L) == 201)
				{
					list[0].Id = num;
					list[0].Count = (int)Json.Long(item, "song_cnt", 0L);
				}
				else if (num > 0)
				{
					list.Add(new Playlist
					{
						Id = num,
						Source = "qq",
						Name = Clean(Json.Str(item, "diss_name")),
						Count = (int)Json.Long(item, "song_cnt", 0L),
						CoverUrl = (Json.Str(item, "diss_cover") ?? ""),
						Mine = true
					});
				}
			}
		}
		return list;
	}

	public List<Track> PlaylistTracks(Playlist p)
	{
		List<Track> list = new List<Track>();
		int num = 0;
		while (num < 1000)
		{
			object o;
			List<object> list2;
			long num2;
			if (p.Kind == "top")
			{
				o = Musicu("music.musicToplist.Toplist", "GetDetail", new Dictionary<string, object>
				{
					["topId"] = p.Id,
					["offset"] = num,
					["num"] = 100,
					["period"] = ""
				}, desktop: false, withAccount: false);
				object o2 = Json.Path(o, "req_0.data");
				list2 = Json.Arr(o2, "songInfoList");
				num2 = Json.Long(Json.Get(o2, "data"), "totalNum", 0L);
			}
			else
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					["disstid"] = ((p.Kind == "liked") ? Math.Max(0L, p.Id) : p.Id),
					["dirid"] = ((p.Kind == "liked" && p.Id <= 0) ? 201 : 0),
					["song_begin"] = num,
					["song_num"] = 100,
					["userinfo"] = true,
					["tag"] = true,
					["orderlist"] = true
				};
				if (p.Kind == "liked" && encUin.Length > 0)
				{
					dictionary["enc_host_uin"] = encUin;
				}
				o = Musicu("music.srfDissInfo.DissInfo", "CgiGetDiss", dictionary);
				object o3 = Json.Path(o, "req_0.data");
				list2 = Json.Arr(o3, "songlist");
				num2 = Json.Long(o3, "total_song_num", 0L);
			}
			List<Track> list3 = Songs(list2);
			if (list3.Count == 0)
			{
				if (list.Count == 0)
				{
					Log("qq playlist " + p.Id + " (" + p.Kind + "): code " + ReqCode(o) + ", no songs");
				}
				break;
			}
			list.AddRange(list3);
			num += list2.Count;
			if ((num2 > 0 && num >= num2) || list2.Count < 100)
			{
				break;
			}
		}
		return list;
	}

	public static int Hash(string s, int seed)
	{
		int num = seed;
		foreach (char c in s)
		{
			num = num + (num << 5) + c;
		}
		return num & 0x7FFFFFFF;
	}

	public QrTicket QrStart()
	{
		HttpResult httpResult = Http.Send("https://ssl.ptlogin2.qq.com/ptqrshow?appid=716027609&e=2&l=M&s=3&d=72&v=4&t=0." + DateTime.UtcNow.Ticks % 100000000 + "&daid=383&pt_3rd_aid=100497308", null, null, "https://xui.ptlogin2.qq.com/");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Http.Collect(dictionary, httpResult.SetCookies);
		if (!dictionary.ContainsKey("qrsig") || httpResult.Body.Length < 100)
		{
			throw new Exception("QQ gave no QR code");
		}
		return new QrTicket
		{
			Png = httpResult.Body,
			Jar = dictionary
		};
	}

	public QrState QrPoll(QrTicket t)
	{
		HttpResult httpResult = Http.Send("https://ssl.ptlogin2.qq.com/ptqrlogin?u1=" + Uri.EscapeDataString("https://graph.qq.com/oauth2.0/login_jump") + "&ptqrtoken=" + Hash(t.Jar["qrsig"], 0) + "&ptredirect=0&h=1&t=1&g=1&from_ui=1&ptlang=2052&action=0-0-" + NowMs() + "&js_ver=20102616&js_type=1&pt_uistyle=40&aid=716027609&daid=383&pt_3rd_aid=100497308&has_onekey=1", null, null, "https://xui.ptlogin2.qq.com/", Http.CookieHeader(t.Jar));
		MatchCollection matchCollection = CbArg.Matches(httpResult.Text);
		string text = ((matchCollection.Count > 0) ? matchCollection[0].Groups[1].Value : "");
		switch (text)
		{
		case "66":
			return QrState.Waiting;
		case "67":
			return QrState.Scanned;
		case "65":
			return QrState.Expired;
		default:
			Log("qq qr poll: " + text + " " + ((matchCollection.Count > 4) ? matchCollection[4].Groups[1].Value : ""));
			return QrState.Failed;
		case "0":
		{
			Http.Collect(t.Jar, httpResult.SetCookies);
			string checkSig = ((matchCollection.Count > 2) ? matchCollection[2].Groups[1].Value : "");
			string name = ((matchCollection.Count > 5) ? matchCollection[5].Groups[1].Value : "");
			try
			{
				return Finish(t, checkSig, name) ? QrState.Success : QrState.Failed;
			}
			catch (Exception ex)
			{
				Log("qq login failed: " + ex.Message);
				return QrState.Failed;
			}
		}
		}
	}

	private static long NowMs()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
	}

	private bool Finish(QrTicket t, string checkSig, string name)
	{
		if (!checkSig.StartsWith("https://"))
		{
			Log("qq login: no check_sig address");
			return false;
		}
		HttpResult httpResult = Http.Send(checkSig, null, null, "https://xui.ptlogin2.qq.com/", Http.CookieHeader(t.Jar), follow: false);
		Http.Collect(t.Jar, httpResult.SetCookies);
		string location = httpResult.Location;
		for (int i = 0; i < 3; i++)
		{
			if (t.Jar.ContainsKey("p_skey"))
			{
				break;
			}
			if (!location.StartsWith("http"))
			{
				break;
			}
			HttpResult httpResult2 = Http.Send(location, null, null, "https://xui.ptlogin2.qq.com/", Http.CookieHeader(t.Jar), follow: false);
			Http.Collect(t.Jar, httpResult2.SetCookies);
			location = httpResult2.Location;
		}
		if (!t.Jar.TryGetValue("p_skey", out var value))
		{
			List<string> list = new List<string>();
			foreach (string setCookie in httpResult.SetCookies)
			{
				list.Add(setCookie.Split(';', StringSplitOptions.None)[0].Split('=', StringSplitOptions.None)[0].Trim() + (setCookie.Split(';', StringSplitOptions.None)[0].Trim().EndsWith("=") ? "(empty)" : ""));
			}
			Log("qq login: no p_skey (status " + httpResult.Status + ", cookies: " + string.Join(",", list.ToArray()) + ")");
			return false;
		}
		List<KeyValuePair<string, string>> values = new List<KeyValuePair<string, string>>
		{
			P("response_type", "code"),
			P("client_id", "100497308"),
			P("redirect_uri", "https://y.qq.com/portal/wx_redirect.html?login_type=1&surl=https://y.qq.com/"),
			P("scope", "get_user_info,get_app_friends"),
			P("state", "state"),
			P("switch", ""),
			P("from_ptlogin", "1"),
			P("src", "1"),
			P("update_auth", "1"),
			P("openapi", "1010_1030"),
			P("g_tk", Hash(value, 5381).ToString()),
			P("auth_time", NowMs().ToString()),
			P("ui", Guid.NewGuid().ToString().ToUpperInvariant())
		};
		httpResult = Http.Send("https://graph.qq.com/oauth2.0/authorize", Encoding.UTF8.GetBytes(Http.Form(values)), null, "https://graph.qq.com/", Http.CookieHeader(t.Jar), follow: false);
		Match match = Regex.Match(httpResult.Location, "[?&]code=([^&]+)");
		if (!match.Success)
		{
			Log("qq login: no authorisation code (status " + httpResult.Status + ")");
			return false;
		}
		string value2 = match.Groups[1].Value;
		string[] array = new string[2] { "QQConnectLogin.LoginServer", "music.login.LoginServer" };
		foreach (string text in array)
		{
			Dictionary<string, object> v = new Dictionary<string, object>
			{
				["comm"] = new Dictionary<string, object>
				{
					["g_tk"] = 5381,
					["platform"] = "yqq",
					["ct"] = 24,
					["cv"] = 0,
					["tmeLoginType"] = 2,
					["format"] = "json"
				},
				["req"] = new Dictionary<string, object>
				{
					["module"] = text,
					["method"] = (text.StartsWith("QQ") ? "QQLogin" : "Login"),
					["param"] = new Dictionary<string, object> { ["code"] = value2 }
				}
			};
			httpResult = Http.Send("https://u.y.qq.com/cgi-bin/musicu.fcg", Encoding.UTF8.GetBytes(Json.Write(v)), "application/json", "https://y.qq.com/");
			object o = Json.Parse(httpResult.Text);
			object obj = Json.Path(o, "req.data");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Http.Collect(dictionary, httpResult.SetCookies);
			string value3 = Json.Str(obj, "musickey");
			if (string.IsNullOrEmpty(value3))
			{
				dictionary.TryGetValue("qqmusic_key", out value3);
				if (string.IsNullOrEmpty(value3))
				{
					dictionary.TryGetValue("qm_keyst", out value3);
				}
			}
			string value4 = Json.Str(obj, "str_musicid");
			if (string.IsNullOrEmpty(value4) || value4 == "0")
			{
				value4 = Json.Str(obj, "musicid");
			}
			if (string.IsNullOrEmpty(value4) || value4 == "0")
			{
				dictionary.TryGetValue("uin", out value4);
			}
			Log("qq login via " + text + ": code " + Json.Long(o, "code", -1L) + "/" + Json.Long(Json.Get(o, "req"), "code", -1L) + ", key " + (string.IsNullOrEmpty(value3) ? "missing" : "ok"));
			if (!string.IsNullOrEmpty(value3) && !string.IsNullOrEmpty(value4))
			{
				lock (gate)
				{
					key = value3;
					uin = value4.TrimStart('o');
					nick = name ?? "";
				}
				KeepRenewal(obj);
				Expired = false;
				Save();
				return true;
			}
		}
		return false;
	}

	private static KeyValuePair<string, string> P(string k, string v)
	{
		return new KeyValuePair<string, string>(k, v);
	}
}
