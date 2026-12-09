using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;

namespace AoenMusicPlayer.Core;

public static class LyricsSearch
{
	public const float MinScore = 60f;

	public const string LrcLib = "lrclib";

	private static readonly Regex Suffix = new Regex("\\s+-\\s+(.*(remaster|version|live|edit|mix|single|ep|from|feat|版).*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex Brackets = new Regex("[\\(\\[（【][^\\)\\]）】]*[\\)\\]）】]", RegexOptions.Compiled);

	private static readonly Regex Punct = new Regex("[\\(\\)\\[\\]（）【】]", RegexOptions.Compiled);

	private static readonly Regex FeatPart = new Regex("\\b(feat|ft|featuring)\\b\\.?.*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static string SourceName(string id, bool chinese = true)
	{
		if (!(id == "lrclib"))
		{
			return Sources.Name(id, chinese);
		}
		return "LRCLIB";
	}

	public static string Query(string title, string artists)
	{
		string text = Suffix.Replace(title ?? "", "");
		string text2 = Brackets.Replace(text, " ").Trim();
		if (text2.Length > 0)
		{
			text = text2;
		}
		string[] array = LyricsMatcher.SplitArtists(artists);
		return (text + " " + ((array.Length != 0) ? array[0] : "")).Trim();
	}

	public static List<string> Queries(string title, string artists)
	{
		List<string> list = new List<string>();
		string[] array = LyricsMatcher.SplitArtists(artists);
		string text = ((array.Length != 0) ? array[0] : "");
		string q = Query(title, artists);
		if (LyricsMatcher.VersionOf(title).Length > 0)
		{
			string text2 = Regex.Replace(Punct.Replace(FeatPart.Replace(title ?? "", ""), " "), "\\s+", " ").Trim();
			Add(list, (text2 + " " + text).Trim());
		}
		Add(list, q);
		string q2 = Query(title, "");
		if (text.Length > 0)
		{
			Add(list, q2);
		}
		return list;
	}

	private static void Add(List<string> list, string q)
	{
		if (q.Length > 0 && !list.Contains(q))
		{
			list.Add(q);
		}
	}

	public static LyricsHit Find(Sources src, string title, string artists, string album, long durationMs, Action<string> log, int waitMs = 9000)
	{
		List<LyricsHit> list = FindAll(src, title, artists, album, durationMs, log, waitMs);
		if (list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	public static List<LyricsHit> FindAll(Sources src, string title, string artists, string album, long durationMs, Action<string> log, int waitMs = 8000, Action<List<LyricsHit>> onLate = null)
	{
		List<string> queries = Queries(title, artists);
		int n = Sources.Ids.Length + 1;
		LyricsHit[] hits = new LyricsHit[n];
		bool[] done = new bool[n];
		object gate = new object();
		for (int i = 0; i < n; i++)
		{
			int k = i;
			string id = ((i < Sources.Ids.Length) ? Sources.Ids[i] : "lrclib");
			Thread thread = new Thread(() =>
			{
				LyricsHit lyricsHit = null;
				try
				{
					lyricsHit = ((id == "lrclib") ? FromLrcLib(title, artists, album, durationMs) : One(src, id, queries, title, artists, album, durationMs));
				}
				catch (Exception ex)
				{
					log?.Invoke("lyrics search on " + SourceName(id, chinese: false) + " failed: " + ex.Message);
				}
				lock (gate)
				{
					hits[k] = lyricsHit;
					done[k] = true;
					Monitor.PulseAll(gate);
				}
			});
			thread.IsBackground = true;
			thread.Name = "AoenMusicPlayer lyrics " + id;
			thread.Start();
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = DateTime.MaxValue;
		int num;
		lock (gate)
		{
			while (true)
			{
				num = 0;
				for (int num2 = 0; num2 < n; num2++)
				{
					if (!done[num2])
					{
						num++;
					}
					else if (hits[num2] != null && dateTime == DateTime.MaxValue)
					{
						dateTime = DateTime.UtcNow;
					}
				}
				if (num == 0)
				{
					break;
				}
				double totalMilliseconds = (DateTime.UtcNow - utcNow).TotalMilliseconds;
				double num3 = ((dateTime == DateTime.MaxValue) ? 0.0 : (DateTime.UtcNow - dateTime).TotalMilliseconds);
				if (totalMilliseconds >= (double)waitMs || num3 >= 1200.0)
				{
					break;
				}
				Monitor.Wait(gate, 100);
			}
		}
		List<LyricsHit> list = Collect(hits, gate, log, queries[0]);
		if (num > 0 && onLate != null)
		{
			int had = list.Count;
			LyricsHit first = ((had > 0) ? list[0] : null);
			Thread thread2 = new Thread(() =>
			{
				DateTime dateTime2 = DateTime.UtcNow.AddSeconds(45.0);
				lock (gate)
				{
					while (DateTime.UtcNow < dateTime2)
					{
						bool flag = false;
						for (int j = 0; j < n; j++)
						{
							if (!done[j])
							{
								flag = true;
							}
						}
						if (!flag)
						{
							break;
						}
						Monitor.Wait(gate, 250);
					}
				}
				List<LyricsHit> list2 = Collect(hits, gate, null, queries[0]);
				if (list2.Count > had)
				{
					log?.Invoke("lyrics search: " + (list2.Count - had) + " slow source(s) answered" + ((list2[0] != first) ? (", better: " + SourceName(list2[0].Source, chinese: false) + " (score " + list2[0].Score.ToString("0") + ")") : ""));
					try
					{
						onLate(list2);
					}
					catch
					{
					}
				}
			});
			thread2.IsBackground = true;
			thread2.Name = "AoenMusicPlayer lyrics (late)";
			thread2.Start();
		}
		return list;
	}

	private static List<LyricsHit> Collect(LyricsHit[] hits, object gate, Action<string> log, string query)
	{
		List<LyricsHit> list = new List<LyricsHit>();
		lock (gate)
		{
			foreach (LyricsHit lyricsHit in hits)
			{
				if (lyricsHit != null)
				{
					list.Add(lyricsHit);
				}
			}
		}
		list.Sort((LyricsHit x, LyricsHit y) => y.Rank.CompareTo(x.Rank));
		if (list.Count == 0)
		{
			log?.Invoke("lyrics search \"" + query + "\": nothing on any source");
			return list;
		}
		for (int num = 0; num < list.Count; num++)
		{
			LyricsHit lyricsHit2 = list[num];
			log?.Invoke("  " + SourceName(lyricsHit2.Source, chinese: false) + ": " + lyricsHit2.Track?.ToString() + " (score " + lyricsHit2.Score.ToString("0") + ", " + (lyricsHit2.Lyrics.WordTimed ? "word" : "line") + " timing" + (HasTranslation(lyricsHit2.Lyrics) ? ", translated" : "") + ")" + ((num == 0) ? "  <- used" : ""));
		}
		foreach (LyricsHit item in list)
		{
			if (HasTranslation(item.Lyrics))
			{
				continue;
			}
			foreach (LyricsHit item2 in list)
			{
				if (item2 != item && HasTranslation(item2.Lyrics))
				{
					BorrowTranslation(item.Lyrics, item2.Lyrics);
					if (item == list[0])
					{
						log?.Invoke("  translation borrowed from " + SourceName(item2.Source, chinese: false));
					}
					break;
				}
			}
		}
		return list;
	}

	private static LyricsHit FromLrcLib(string title, string artists, string album, long durationMs)
	{
		string[] array = LyricsMatcher.SplitArtists(artists);
		if (!(Json.Parse(Http.Get("https://lrclib.net/api/search?track_name=" + Uri.EscapeDataString(Query(title, "")) + ((array.Length != 0) ? ("&artist_name=" + Uri.EscapeDataString(array[0])) : ""))) is List<object> list))
		{
			return null;
		}
		LyricsHit lyricsHit = null;
		foreach (object item in list)
		{
			string text = Json.Str(item, "syncedLyrics");
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			double result = 0.0;
			double.TryParse(Json.Str(item, "duration") ?? "", NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			Track track = new Track
			{
				Source = "lrclib",
				Key = (Json.Str(item, "id") ?? ""),
				Name = (Json.Str(item, "trackName") ?? ""),
				Artists = (Json.Str(item, "artistName") ?? ""),
				Album = (Json.Str(item, "albumName") ?? ""),
				DurationMs = (long)(result * 1000.0)
			};
			float num = LyricsMatcher.Score(title, artists, album, durationMs, track);
			if (!(num < 60f) && (lyricsHit == null || !(num <= lyricsHit.Score)))
			{
				Lyrics lyrics = Lyrics.Build(text, null, null, track.Name);
				if (lyrics.Lines.Count != 0)
				{
					lyricsHit = new LyricsHit
					{
						Lyrics = lyrics,
						Track = track,
						Source = "lrclib",
						Score = num
					};
				}
			}
		}
		return lyricsHit;
	}

	public static LyricsHit Pick(List<LyricsHit> all)
	{
		LyricsHit lyricsHit = null;
		foreach (LyricsHit item in all)
		{
			if (lyricsHit == null || item.Rank > lyricsHit.Rank)
			{
				lyricsHit = item;
			}
		}
		return lyricsHit;
	}

	private static LyricsHit One(Sources src, string id, List<string> queries, string title, string artists, string album, long durationMs)
	{
		List<KeyValuePair<float, Track>> list = new List<KeyValuePair<float, Track>>();
		HashSet<string> hashSet = new HashSet<string>();
		Exception ex = null;
		foreach (string query in queries)
		{
			List<Track> list2;
			try
			{
				list2 = src.Search(id, query, 12);
			}
			catch (Exception ex2)
			{
				ex = ex2;
				continue;
			}
			foreach (Track item in list2)
			{
				if (hashSet.Add(item.Uid))
				{
					float num = LyricsMatcher.Score(title, artists, album, durationMs, item);
					if (num >= 60f)
					{
						list.Add(new KeyValuePair<float, Track>(num, item));
					}
				}
			}
			if (list.Count > 0)
			{
				break;
			}
		}
		if (list.Count == 0 && ex != null)
		{
			throw ex;
		}
		list.Sort((KeyValuePair<float, Track> a, KeyValuePair<float, Track> b) => b.Key.CompareTo(a.Key));
		LyricsHit lyricsHit = null;
		for (int num2 = 0; num2 < list.Count && num2 < 3 && (lyricsHit == null || !(list[num2].Key < lyricsHit.Score - 8f)); num2++)
		{
			Lyrics lyrics;
			try
			{
				lyrics = src.GetLyrics(list[num2].Value);
			}
			catch
			{
				continue;
			}
			if (lyrics != null && lyrics.Lines.Count != 0)
			{
				LyricsHit lyricsHit2 = new LyricsHit
				{
					Lyrics = lyrics,
					Track = list[num2].Value,
					Source = id,
					Score = list[num2].Key
				};
				if (lyrics.WordTimed)
				{
					return lyricsHit2;
				}
				if (lyricsHit == null)
				{
					lyricsHit = lyricsHit2;
				}
			}
		}
		return lyricsHit;
	}

	public static bool HasTranslation(Lyrics ly)
	{
		if (ly == null)
		{
			return false;
		}
		int num = 0;
		foreach (LyricLine line in ly.Lines)
		{
			if (!string.IsNullOrEmpty(line.Translation))
			{
				num++;
			}
		}
		return num >= Math.Max(2, ly.Lines.Count / 4);
	}

	private static void BorrowTranslation(Lyrics to, Lyrics from)
	{
		foreach (LyricLine line in to.Lines)
		{
			if (!string.IsNullOrEmpty(line.Translation))
			{
				continue;
			}
			LyricLine lyricLine = null;
			long num = 800L;
			foreach (LyricLine line2 in from.Lines)
			{
				long num2 = Math.Abs(line2.TimeMs - line.TimeMs);
				if (num2 < num && !string.IsNullOrEmpty(line2.Translation))
				{
					num = num2;
					lyricLine = line2;
				}
			}
			if (lyricLine != null)
			{
				line.Translation = lyricLine.Translation;
			}
		}
	}
}
