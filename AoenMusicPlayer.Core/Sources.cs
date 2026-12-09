using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AoenMusicPlayer.Core;

public sealed class Sources
{
	public static readonly string[] Ids = new string[3] { "", "qq", "kg" };

	public NeteaseClient Netease;

	public QqClient Qq;

	public KugouClient Kugou;

	public Action<string> Log = (string s) =>
	{
	};

	public static string Name(string source, bool chinese = true)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				if (!chinese)
				{
					return "KuGou";
				}
				return "酷狗";
			}
			if (!chinese)
			{
				return "NetEase";
			}
			return "网易云";
		}
		if (!chinese)
		{
			return "QQ Music";
		}
		return "QQ音乐";
	}

	public List<Track> SearchAll(string q, int limit)
	{
		Task<List<Track>>[] array = new Task<List<Track>>[Ids.Length];
		for (int i = 0; i < Ids.Length; i++)
		{
			string id = Ids[i];
			array[i] = Task.Run(() =>
			{
				try
				{
					return Search(id, q, limit);
				}
				catch
				{
					return new List<Track>();
				}
			});
		}
		List<List<Track>> list = new List<List<Track>>();
		Task<List<Track>>[] array2 = array;
		foreach (Task<List<Track>> task in array2)
		{
			list.Add(task.Result ?? new List<Track>());
		}
		return Merge(list);
	}

	public static List<Track> Merge(List<List<Track>> lists)
	{
		List<Track> list = new List<Track>();
		Dictionary<string, List<Track>> dictionary = new Dictionary<string, List<Track>>();
		int num = 0;
		foreach (List<Track> list3 in lists)
		{
			num = Math.Max(num, list3.Count);
		}
		for (int i = 0; i < num; i++)
		{
			foreach (List<Track> list4 in lists)
			{
				if (i >= list4.Count)
				{
					continue;
				}
				Track t = list4[i];
				string key = SongKey(t);
				Track track = null;
				if (dictionary.TryGetValue(key, out var value))
				{
					foreach (Track item in value)
					{
						if (item.Source != t.Source && (item.DurationMs == 0L || t.DurationMs == 0L || Math.Abs(item.DurationMs - t.DurationMs) < 4000) && (item.Alts == null || !item.Alts.Exists((Track a) => a.Source == t.Source)))
						{
							track = item;
							break;
						}
					}
				}
				if (track != null)
				{
					(track.Alts ?? (track.Alts = new List<Track>())).Add(t);
					continue;
				}
				if (value == null)
				{
					value = (dictionary[key] = new List<Track>());
				}
				value.Add(t);
				list.Add(t);
			}
		}
		return list;
	}

	private static string SongKey(Track t)
	{
		string s = (((t.Artists ?? "").Split(new char[5] { '/', '、', ',', '&', '·' }, StringSplitOptions.RemoveEmptyEntries).Length != 0) ? t.Artists.Split(new char[5] { '/', '、', ',', '&', '·' }, StringSplitOptions.RemoveEmptyEntries)[0] : "");
		return Norm(t.Name) + "|" + Norm(s);
	}

	private static string Norm(string s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = (s ?? "").ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public List<Track> Search(string source, string q, int limit)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.Search(q, Math.Min(limit, 50));
			}
			return Netease.Search(q, limit);
		}
		return Qq.Search(q, Math.Min(limit, 50));
	}

	public List<Playlist> Home(string source)
	{
		List<Playlist> list = new List<Playlist>();
		if (source != "qq" && source != "kg" && Netease.LoggedIn)
		{
			list.Add(new Playlist
			{
				Source = source,
				Kind = "daily",
				Name = "每日推荐"
			});
		}
		list.Add(new Playlist
		{
			Source = source,
			Kind = "new",
			Name = "新歌速递"
		});
		Add(list, () =>
		{
			List<Playlist> result = ((!(source == "qq")) ? ((!(source == "kg")) ? Netease.Toplists() : Kugou.Toplists()) : Qq.Toplists());
			return result;
		}, 6, "charts");
		Add(list, () =>
		{
			List<Playlist> result = ((!(source == "qq")) ? ((!(source == "kg")) ? Netease.RecommendPlaylists() : Kugou.RecommendPlaylists()) : Qq.RecommendPlaylists());
			return result;
		}, 40, "playlists");
		return list;
	}

	private void Add(List<Playlist> to, Func<List<Playlist>> part, int max, string what)
	{
		try
		{
			List<Playlist> list = part();
			for (int i = 0; i < list.Count && i < max; i++)
			{
				to.Add(list[i]);
			}
		}
		catch (Exception ex)
		{
			Log("home " + what + " failed: " + ex.Message);
		}
	}

	public List<Playlist> Mine(string source, long neteaseUid)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				if (!Kugou.LoggedIn)
				{
					return new List<Playlist>();
				}
				return Kugou.UserPlaylists();
			}
			List<Playlist> list = ((neteaseUid > 0) ? Netease.UserPlaylists(neteaseUid) : new List<Playlist>());
			{
				foreach (Playlist item in list)
				{
					item.Source = "";
				}
				return list;
			}
		}
		if (!Qq.LoggedIn)
		{
			return new List<Playlist>();
		}
		return Qq.UserPlaylists();
	}

	public List<Track> Tracks(Playlist p)
	{
		string source = p.Source;
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				if (!(p.Kind == "new"))
				{
					return Kugou.PlaylistTracks(p);
				}
				return Kugou.NewSongs();
			}
			if (p.Kind == "daily")
			{
				return Netease.DailyRecommend();
			}
			if (p.Kind == "new")
			{
				return Netease.NewSongs();
			}
			return Netease.PlaylistTracks(p.Id);
		}
		if (!(p.Kind == "new"))
		{
			return Qq.PlaylistTracks(p);
		}
		return Qq.NewSongs();
	}

	public Lyrics GetLyrics(Track t)
	{
		string source = t.Source;
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.GetLyrics(t);
			}
			return Netease.GetLyrics(t.Id, t.Name);
		}
		return Qq.GetLyrics(t);
	}

	public SongUrl GetSongUrl(Track t)
	{
		string source = t.Source;
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.GetSongUrl(t);
			}
			return Netease.GetSongUrl(t.Id);
		}
		return Qq.GetSongUrl(t);
	}

	public bool LoggedIn(string source)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.LoggedIn;
			}
			return Netease.LoggedIn;
		}
		return Qq.LoggedIn;
	}

	public bool Expired(string source)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				if (Kugou.LoggedIn)
				{
					return Kugou.Expired;
				}
				return false;
			}
			if (Netease.LoggedIn)
			{
				return Netease.Expired;
			}
			return false;
		}
		if (Qq.LoggedIn)
		{
			return Qq.Expired;
		}
		return false;
	}

	public void Logout(string source)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				Kugou.Logout();
			}
			else
			{
				Netease.Logout();
			}
		}
		else
		{
			Qq.Logout();
		}
	}

	public QrTicket QrStart(string source)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.QrStart();
			}
			string text = Netease.QrUnikey();
			return new QrTicket
			{
				Key = text,
				Url = NeteaseClient.QrUrl(text)
			};
		}
		return Qq.QrStart();
	}

	public QrState QrPoll(string source, QrTicket t)
	{
		if (!(source == "qq"))
		{
			if (source == "kg")
			{
				return Kugou.QrPoll(t);
			}
			return Netease.QrCheck(t.Key);
		}
		return Qq.QrPoll(t);
	}
}
