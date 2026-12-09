using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using AoenMusicPlayer.Peak;

namespace AoenMusicPlayer.Core;

public sealed class NeteaseClient
{
	private const string Ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";

	private static readonly string[] KeptCookies;

	private readonly string cookieFile;

	private readonly Dictionary<string, string> cookies = new Dictionary<string, string>();

	private readonly object gate = new object();

	public Action<string> Log = (string s) =>
	{
	};

	public bool LoggedIn
	{
		get
		{
			lock (gate)
			{
				return cookies.ContainsKey("MUSIC_U");
			}
		}
	}

	public bool Expired { get; private set; }

	public NeteaseClient(string cookieFile)
	{
		this.cookieFile = cookieFile;
		try
		{
			if (cookieFile != null && File.Exists(cookieFile))
			{
				string[] array = File.ReadAllText(cookieFile).Split(';', StringSplitOptions.None);
				foreach (string part in array)
				{
					AddCookie(part);
				}
			}
		}
		catch (Exception ex)
		{
			Log("cookie load failed: " + ex.Message);
		}
	}

	static NeteaseClient()
	{
		KeptCookies = new string[5] { "MUSIC_U", "__csrf", "MUSIC_A_T", "MUSIC_R_T", "NMTID" };
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
	}

	private void AddCookie(string part)
	{
		int num = part.IndexOf('=');
		if (num <= 0)
		{
			return;
		}
		string text = part.Substring(0, num).Trim();
		string text2 = part.Substring(num + 1).Trim();
		if (Array.IndexOf(KeptCookies, text) < 0 || text2.Length == 0)
		{
			return;
		}
		lock (gate)
		{
			cookies[text] = text2;
		}
	}

	private string CookieHeader()
	{
		StringBuilder stringBuilder = new StringBuilder("os=pc; appver=2.10.13");
		lock (gate)
		{
			foreach (KeyValuePair<string, string> cookie in cookies)
			{
				stringBuilder.Append("; ").Append(cookie.Key).Append('=')
					.Append(cookie.Value);
			}
		}
		return stringBuilder.ToString();
	}

	private void SaveCookies()
	{
		if (cookieFile == null)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(cookieFile));
			StringBuilder stringBuilder = new StringBuilder();
			lock (gate)
			{
				foreach (KeyValuePair<string, string> cookie in cookies)
				{
					stringBuilder.Append(cookie.Key).Append('=').Append(cookie.Value)
						.Append(';');
				}
			}
			File.WriteAllText(cookieFile, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			Log("cookie save failed: " + ex.Message);
		}
	}

	public void Logout()
	{
		lock (gate)
		{
			cookies.Clear();
		}
		Expired = false;
		try
		{
			if (cookieFile != null && File.Exists(cookieFile))
			{
				File.Delete(cookieFile);
			}
		}
		catch
		{
		}
	}

	private string Send(string url, string form, List<string> setCookies = null)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = ((form == null) ? "GET" : "POST");
		httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";
		httpWebRequest.Referer = "https://music.163.com/";
		httpWebRequest.Timeout = 12000;
		httpWebRequest.ReadWriteTimeout = 15000;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		httpWebRequest.Headers["Cookie"] = CookieHeader();
		if (form != null)
		{
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			byte[] bytes = Encoding.UTF8.GetBytes(form);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		if (setCookies != null)
		{
			string[] values = httpWebResponse.Headers.GetValues("Set-Cookie");
			if (values != null)
			{
				string[] array = values;
				foreach (string item in array)
				{
					setCookies.Add(item);
				}
			}
		}
		using Stream stream2 = httpWebResponse.GetResponseStream();
		using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private object GetJson(string url)
	{
		return Json.Parse(Send(url, null));
	}

	private object Weapi(string url, Dictionary<string, object> body, List<string> setCookies = null)
	{
		string value;
		lock (gate)
		{
			cookies.TryGetValue("__csrf", out value);
		}
		body["csrf_token"] = value ?? "";
		return Json.Parse(Send(url, NeteaseCrypto.WeapiForm(Json.Write(body)), setCookies));
	}

	private object Eapi(string path, Dictionary<string, object> body)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["os"] = "pc",
			["appver"] = "2.10.13",
			["requestId"] = DateTime.UtcNow.Ticks / 10000 + "_" + new Random().Next(1000).ToString("0000")
		};
		lock (gate)
		{
			string[] array = new string[3] { "MUSIC_U", "MUSIC_A", "__csrf" };
			foreach (string key in array)
			{
				if (cookies.TryGetValue(key, out var value))
				{
					dictionary[key] = value;
				}
			}
		}
		body["header"] = dictionary;
		string json = Json.Write(body);
		string url = "https://interface.music.163.com/eapi" + (path.StartsWith("/api") ? path.Substring(4) : path);
		return Json.Parse(Send(url, "params=" + NeteaseCrypto.EapiParams(path, json)));
	}

	private static long Code(object o)
	{
		return Json.Long(o, "code", -1L);
	}

	private static string Enc(string s)
	{
		return Uri.EscapeDataString(s);
	}

	public string QrUnikey()
	{
		object o = Weapi("https://music.163.com/weapi/login/qrcode/unikey", new Dictionary<string, object> { ["type"] = 1 });
		string text = Json.Str(o, "unikey");
		if (Code(o) != 200 || string.IsNullOrEmpty(text))
		{
			throw new Exception("unikey failed, code " + Code(o));
		}
		return text;
	}

	public static string QrUrl(string unikey)
	{
		return "https://music.163.com/login?codekey=" + unikey;
	}

	public QrState QrCheck(string unikey)
	{
		List<string> list = new List<string>();
		long num = Code(Weapi("https://music.163.com/weapi/login/qrcode/client/login", new Dictionary<string, object>
		{
			["key"] = unikey,
			["type"] = 1
		}, list));
		long num2 = num - 800;
		if ((ulong)num2 <= 3uL)
		{
			switch ((int)num2)
			{
			case 1:
				return QrState.Waiting;
			case 2:
				return QrState.Scanned;
			case 0:
				return QrState.Expired;
			case 3:
				foreach (string item in list)
				{
					AddCookie(item.Split(';', StringSplitOptions.None)[0]);
				}
				if (!LoggedIn)
				{
					return QrState.Failed;
				}
				Expired = false;
				SaveCookies();
				return QrState.Success;
			}
		}
		return QrState.Failed;
	}

	public Account GetAccount()
	{
		if (!LoggedIn)
		{
			return null;
		}
		object json = GetJson("https://music.163.com/api/nuser/account/get");
		object obj = Json.Get(json, "profile");
		Expired = obj == null;
		if (obj == null)
		{
			return null;
		}
		return new Account
		{
			UserId = Json.Long(obj, "userId", 0L),
			Nickname = (Json.Str(obj, "nickname") ?? ""),
			VipType = (int)Json.Long(Json.Get(json, "account"), "vipType", 0L)
		};
	}

	private static Track ParseTrack(object s)
	{
		if (s == null)
		{
			return null;
		}
		Track track = new Track
		{
			Id = Json.Long(s, "id", 0L),
			Name = (Json.Str(s, "name") ?? "")
		};
		List<object> list = Json.Arr(s, "ar") ?? Json.Arr(s, "artists");
		if (list != null)
		{
			List<string> list2 = new List<string>();
			foreach (object item in list)
			{
				string text = Json.Str(item, "name");
				if (!string.IsNullOrEmpty(text))
				{
					list2.Add(text);
				}
			}
			track.Artists = string.Join(" / ", list2);
		}
		object o = Json.Get(s, "al") ?? Json.Get(s, "album");
		track.Album = Json.Str(o, "name") ?? "";
		track.CoverUrl = Json.Str(o, "picUrl") ?? "";
		track.DurationMs = Json.Long(s, "dt", Json.Long(s, "duration", 0L));
		track.Fee = (int)Json.Long(s, "fee", 0L);
		if (track.Id <= 0)
		{
			return null;
		}
		return track;
	}

	private static List<Track> Tracks(List<object> arr)
	{
		List<Track> list = new List<Track>();
		if (arr != null)
		{
			foreach (object item in arr)
			{
				Track track = ParseTrack(item);
				if (track != null)
				{
					list.Add(track);
				}
			}
		}
		return list;
	}

	public List<Track> Search(string q, int limit = 30)
	{
		List<Track> list = Tracks(Json.Arr(Json.Get(GetJson("https://music.163.com/api/cloudsearch/pc?s=" + Enc(q) + "&type=1&offset=0&limit=" + limit), "result"), "songs"));
		if (list.Count > 0)
		{
			return list;
		}
		return Tracks(Json.Arr(Json.Get(Weapi("https://music.163.com/weapi/cloudsearch/get/web", new Dictionary<string, object>
		{
			["s"] = q,
			["type"] = 1,
			["limit"] = limit,
			["offset"] = 0
		}), "result"), "songs"));
	}

	public List<Playlist> UserPlaylists(long uid)
	{
		object json = GetJson("https://music.163.com/api/user/playlist/?uid=" + uid + "&limit=200&offset=0");
		List<Playlist> list = new List<Playlist>();
		List<object> list2 = Json.Arr(json, "playlist");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				list.Add(new Playlist
				{
					Id = Json.Long(item, "id", 0L),
					Name = (Json.Str(item, "name") ?? ""),
					CoverUrl = (Json.Str(item, "coverImgUrl") ?? ""),
					Count = (int)Json.Long(item, "trackCount", 0L),
					Mine = (Json.Long(Json.Get(item, "creator"), "userId", 0L) == uid)
				});
			}
		}
		return list;
	}

	public List<Track> PlaylistTracks(long id)
	{
		object o = Json.Get(GetJson("https://music.163.com/api/v6/playlist/detail?id=" + id + "&n=1000&s=0"), "playlist");
		List<long> list = new List<long>();
		List<object> list2 = Json.Arr(o, "trackIds");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				list.Add(Json.Long(item, "id", 0L));
			}
		}
		if (list.Count == 0)
		{
			return Tracks(Json.Arr(o, "tracks"));
		}
		return SongDetails(list);
	}

	public List<Track> SongDetails(List<long> ids)
	{
		List<Track> list = new List<Track>();
		for (int i = 0; i < ids.Count; i += 400)
		{
			List<object> list2 = new List<object>();
			for (int j = i; j < Math.Min(ids.Count, i + 400); j++)
			{
				list2.Add(new Dictionary<string, object> { ["id"] = ids[j] });
			}
			object o = Weapi("https://music.163.com/weapi/v3/song/detail", new Dictionary<string, object> { ["c"] = Json.Write(list2) });
			list.AddRange(Tracks(Json.Arr(o, "songs")));
		}
		return list;
	}

	public List<Track> DailyRecommend()
	{
		if (!LoggedIn)
		{
			return new List<Track>();
		}
		return Tracks(Json.Arr(Json.Get(Weapi("https://music.163.com/weapi/v3/discovery/recommend/songs", new Dictionary<string, object>()), "data"), "dailySongs"));
	}

	public SongUrl GetSongUrl(long id)
	{
		SongUrl songUrl = null;
		string[] array = Plugin.NeteaseLevels;
		foreach (string text in array)
		{
			SongUrl songUrl2 = null;
			try
			{
				object o = ((text == "legacy") ? GetJson("https://music.163.com/api/song/enhance/player/url?ids=" + Enc("[" + id + "]") + "&br=192000") : Eapi("/api/song/enhance/player/url/v1", new Dictionary<string, object>
				{
					["ids"] = "[" + id + "]",
					["level"] = text,
					["encodeType"] = "mp3"
				}));
				long num = Code(o);
				if (num == 301 && LoggedIn)
				{
					Expired = true;
				}
				object obj = Json.Path(o, "data.0");
				Log("netease song url " + id + " " + text + ": code " + num + "/" + Json.Long(obj, "code", -1L) + ((obj != null && Json.Str(obj, "url") != null) ? (", " + ((Json.Get(obj, "freeTrialInfo") != null) ? "preview" : "full")) : ", none"));
				songUrl2 = ReadUrl(obj);
			}
			catch (Exception ex)
			{
				Log("netease song url (" + text + ") failed: " + ex.Message);
			}
			if (songUrl2 != null)
			{
				if (!songUrl2.Trial)
				{
					return songUrl2;
				}
				if (songUrl == null)
				{
					songUrl = songUrl2;
				}
			}
		}
		return songUrl;
	}

	private static Playlist ReadList(object p, string countKey)
	{
		return new Playlist
		{
			Id = Json.Long(p, "id", 0L),
			Name = (Json.Str(p, "name") ?? ""),
			Source = "",
			CoverUrl = (Json.Str(p, "picUrl") ?? Json.Str(p, "coverImgUrl") ?? ""),
			Count = (int)Json.Long(p, countKey, 0L),
			Note = (Json.Str(Json.Get(p, "creator"), "nickname") ?? Json.Str(p, "copywriter") ?? "")
		};
	}

	public List<Playlist> RecommendPlaylists()
	{
		List<Playlist> list = new List<Playlist>();
		if (LoggedIn)
		{
			try
			{
				List<object> list2 = Json.Arr(Weapi("https://music.163.com/weapi/v1/discovery/recommend/resource", new Dictionary<string, object>()), "recommend");
				if (list2 != null)
				{
					foreach (object item in list2)
					{
						Playlist playlist = ReadList(item, "trackcount");
						if (playlist.Id > 0)
						{
							list.Add(playlist);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log("netease recommended playlists failed: " + ex.Message);
			}
			if (list.Count > 0)
			{
				return list;
			}
		}
		List<object> list3 = Json.Arr(Weapi("https://music.163.com/weapi/personalized/playlist", new Dictionary<string, object>
		{
			["limit"] = 30,
			["total"] = true,
			["n"] = 1000
		}), "result");
		if (list3 != null)
		{
			foreach (object item2 in list3)
			{
				Playlist playlist2 = ReadList(item2, "trackCount");
				if (playlist2.Id > 0)
				{
					list.Add(playlist2);
				}
			}
		}
		return list;
	}

	public List<Track> NewSongs()
	{
		object o = Weapi("https://music.163.com/weapi/personalized/newsong", new Dictionary<string, object>
		{
			["type"] = "recommend",
			["limit"] = 30,
			["areaId"] = 0
		});
		List<Track> list = new List<Track>();
		List<object> list2 = Json.Arr(o, "result");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				Track track = ParseTrack(Json.Get(item, "song") ?? item);
				if (track != null)
				{
					list.Add(track);
				}
			}
		}
		return list;
	}

	public List<Playlist> Toplists()
	{
		List<Playlist> list = new List<Playlist>();
		List<object> list2 = Json.Arr(GetJson("https://music.163.com/api/toplist"), "list");
		if (list2 != null)
		{
			foreach (object item in list2)
			{
				Playlist playlist = ReadList(item, "trackCount");
				playlist.Kind = "top";
				playlist.Note = Json.Str(item, "updateFrequency") ?? "";
				if (playlist.Id > 0)
				{
					list.Add(playlist);
				}
			}
		}
		return list;
	}

	private static SongUrl ReadUrl(object d)
	{
		string text = Json.Str(d, "url");
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string text2 = (Json.Str(d, "type") ?? "mp3").ToLowerInvariant();
		if (text2 != "mp3" && text2 != "")
		{
			return null;
		}
		object obj = Json.Get(d, "freeTrialInfo");
		return new SongUrl
		{
			Url = text.Replace("http://", "https://"),
			Type = "mp3",
			Bitrate = (int)Json.Long(d, "br", 0L),
			Trial = (obj != null),
			TrialStartMs = Json.Long(obj, "start", 0L),
			TrialEndMs = Json.Long(obj, "end", 0L)
		};
	}

	public Lyrics GetLyrics(long id, string title = null)
	{
		object json = GetJson("https://music.163.com/api/song/lyric/v1?id=" + id + "&cp=false&tv=0&lv=0&rv=0&kv=0&yv=0&ytv=0&yrv=0");
		string text = Json.Str(Json.Get(json, "lrc"), "lyric");
		string text2 = Json.Str(Json.Get(json, "yrc"), "lyric");
		string text3 = Json.Str(Json.Get(json, "ytlrc"), "lyric");
		if (string.IsNullOrWhiteSpace(text3) || string.IsNullOrWhiteSpace(text2))
		{
			text3 = Json.Str(Json.Get(json, "tlyric"), "lyric");
		}
		if (string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(text2))
		{
			return null;
		}
		return Lyrics.Build(text, text2, text3, title);
	}

	public byte[] Download(string url, int maxBytes = 2097152)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36";
		httpWebRequest.Timeout = 10000;
		using WebResponse webResponse = httpWebRequest.GetResponse();
		using Stream stream = webResponse.GetResponseStream();
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[16384];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) > 0)
		{
			memoryStream.Write(array, 0, count);
			if (memoryStream.Length > maxBytes)
			{
				break;
			}
		}
		return memoryStream.ToArray();
	}
}
