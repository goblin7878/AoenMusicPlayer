using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AoenMusicPlayer.Core;

public static class LyricsMatcher
{
	private static readonly Regex Brackets = new Regex("[\\(\\[（【<《〈「『][^\\)\\]）】>》〉」』]*[\\)\\]）】>》〉」』]", RegexOptions.Compiled);

	private static readonly Regex DashSuffix = new Regex("\\s+[-–—]\\s+.*$", RegexOptions.Compiled);

	private static readonly Regex FeatSuffix = new Regex("\\s+(feat|ft|featuring|with)\\b\\.?\\s.*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly KeyValuePair<string, Regex>[] Kinds = MakeKinds("live", "live|现场|演唱会|concert", "inst", "伴奏|instrumental|inst|纯音乐|karaoke|off vocal|消音", "remix", "remix|混音|rmx", "dj", "dj", "cover", "cover|翻唱|翻自|原唱", "acoustic", "acoustic|不插电|unplugged", "piano", "piano|钢琴", "guitar", "guitar|吉他", "demo", "demo|小样", "speed", "加速|sped up|speed up|nightcore|降速|slowed|慢速|0\\.8x|0\\.9x|1\\.1x|1\\.2x|1\\.25x|1\\.5x", "pitch", "降调|升调", "female", "女版|女声|女生版", "male", "男版|男声|男生版", "duet", "对唱|合唱版", "child", "童声|童版", "cantonese", "粤语", "mandarin", "国语", "japanese", "日语|日文版", "english", "英文版|english ver", "korean", "韩语|韩文版", "clip", "片段|铃声|剪辑版");

	private static readonly Regex NamedVersion = new Regex("([一-鿿a-z0-9]{1,10})版", RegexOptions.Compiled);

	private static readonly string[] NeutralVersions = new string[20]
	{
		"完整", "正式", "原", "新", "录音室", "专辑", "单曲", "标准", "高清", "无损",
		"重制", "重录", "纪念", "豪华", "电影", "电视", "动画", "剧场", "游戏", "音乐"
	};

	private static readonly Regex ArtistSep = new Regex("\\s*(?:/|,|，|&|、|;|；|\\bfeat\\.?|\\bft\\.|\\bwith\\b|\\bx\\b| - | — )\\s*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public const float MinScore = 60f;

	public static string Norm(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		return Squash(Brackets.Replace(s, ""));
	}

	private static string Squash(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		s = Chinese.ToSimplified(s).ToLowerInvariant();
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		string text = s;
		foreach (char c in text)
		{
			char c2 = ((c >= '！' && c <= '～') ? ((char)(c - 65248)) : c);
			if (char.IsLetterOrDigit(c2))
			{
				stringBuilder.Append(char.ToLowerInvariant(c2));
			}
		}
		return stringBuilder.ToString();
	}

	private static KeyValuePair<string, Regex>[] MakeKinds(params string[] p)
	{
		KeyValuePair<string, Regex>[] array = new KeyValuePair<string, Regex>[p.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			List<string> list = new List<string>();
			string[] array2 = p[i * 2 + 1].Split('|', StringSplitOptions.None);
			foreach (string text in array2)
			{
				list.Add((text[0] < '\u0080') ? ("(?<![a-z0-9])" + text + "(?![a-z])") : text);
			}
			array[i] = new KeyValuePair<string, Regex>(p[i * 2], new Regex(string.Join("|", list.ToArray()), RegexOptions.Compiled));
		}
		return array;
	}

	public static string VersionOf(string title)
	{
		string input = Chinese.ToSimplified(title ?? "").ToLowerInvariant();
		List<string> list = new List<string>();
		KeyValuePair<string, Regex>[] kinds = Kinds;
		for (int i = 0; i < kinds.Length; i++)
		{
			KeyValuePair<string, Regex> keyValuePair = kinds[i];
			if (keyValuePair.Value.IsMatch(input))
			{
				list.Add(keyValuePair.Key);
			}
		}
		if (list.Count == 0)
		{
			foreach (Match item in Brackets.Matches(input))
			{
				foreach (Match item2 in NamedVersion.Matches(item.Value))
				{
					string value = item2.Groups[1].Value;
					bool flag = false;
					string[] neutralVersions = NeutralVersions;
					foreach (string value2 in neutralVersions)
					{
						if (value.EndsWith(value2))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add("v:" + value);
					}
				}
			}
		}
		list.Sort(string.CompareOrdinal);
		return string.Join("+", list.ToArray());
	}

	public static string BaseTitle(string title)
	{
		string input = Brackets.Replace(Chinese.ToSimplified(title ?? "").ToLowerInvariant(), " ");
		input = FeatSuffix.Replace(DashSuffix.Replace(input, ""), "");
		string text = input;
		KeyValuePair<string, Regex>[] kinds = Kinds;
		foreach (KeyValuePair<string, Regex> keyValuePair in kinds)
		{
			text = keyValuePair.Value.Replace(text, " ");
		}
		if (text != input)
		{
			text = text.Replace("版", " ");
		}
		string text2 = Squash(text);
		if (text2.Length == 0)
		{
			text2 = Squash(input);
		}
		if (text2.Length <= 0)
		{
			return Squash(title);
		}
		return text2;
	}

	public static string[] SplitArtists(string artists)
	{
		List<string> list = new List<string>();
		string[] array = ArtistSep.Split(artists ?? "");
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0)
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	public static float JaroWinkler(string a, string b)
	{
		if (a == b)
		{
			return 1f;
		}
		int length = a.Length;
		int length2 = b.Length;
		if (length == 0 || length2 == 0)
		{
			return 0f;
		}
		int num = Math.Max(0, Math.Max(length, length2) / 2 - 1);
		bool[] array = new bool[length];
		bool[] array2 = new bool[length2];
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			int num3 = Math.Max(0, i - num);
			int num4 = Math.Min(length2 - 1, i + num);
			for (int j = num3; j <= num4; j++)
			{
				if (!array2[j] && a[i] == b[j])
				{
					array[i] = (array2[j] = true);
					num2++;
					break;
				}
			}
		}
		if (num2 == 0)
		{
			return 0f;
		}
		int num5 = 0;
		int k = 0;
		for (int l = 0; l < length; l++)
		{
			if (array[l])
			{
				for (; !array2[k]; k++)
				{
				}
				if (a[l] != b[k])
				{
					num5++;
				}
				k++;
			}
		}
		float num6 = ((float)num2 / (float)length + (float)num2 / (float)length2 + ((float)num2 - (float)num5 / 2f) / (float)num2) / 3f;
		int m;
		for (m = 0; m < 4 && m < length && m < length2 && a[m] == b[m]; m++)
		{
		}
		return num6 + (float)m * 0.1f * (1f - num6);
	}

	private static float TitleSimilarity(string a, string b)
	{
		if (a == b)
		{
			return 1f;
		}
		string text = ((a.Length <= b.Length) ? a : b);
		string text2 = ((a.Length <= b.Length) ? b : a);
		float num = (float)text.Length / (float)text2.Length;
		if (text2.Contains(text) && num >= 0.6f)
		{
			return 0.6f + 0.4f * num;
		}
		if (text.Length >= 5)
		{
			float num2 = JaroWinkler(a, b);
			if (num2 >= 0.92f)
			{
				return num2 * 0.9f;
			}
		}
		return 0f;
	}

	private static float ArtistSimilarity(string ours, string theirs)
	{
		string[] array = SplitArtists(ours);
		string[] array2 = SplitArtists(theirs);
		if (array.Length == 0)
		{
			return 0.5f;
		}
		if (array2.Length == 0)
		{
			return 0f;
		}
		string[] array3 = new string[array2.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array3[i] = Norm(array2[i]);
		}
		string text = Norm(theirs);
		int num = 0;
		float num2 = 0f;
		string[] array4 = array;
		for (int j = 0; j < array4.Length; j++)
		{
			string text2 = Norm(array4[j]);
			if (text2.Length == 0)
			{
				continue;
			}
			bool flag = text.Contains(text2);
			string[] array5 = array3;
			foreach (string text3 in array5)
			{
				if (text3.Length != 0)
				{
					if (text3 == text2 || (text3.Length >= 2 && text2.Contains(text3)))
					{
						flag = true;
						break;
					}
					num2 = Math.Max(num2, JaroWinkler(text2, text3));
				}
			}
			if (flag)
			{
				num++;
			}
		}
		if (num > 0)
		{
			return 0.7f + 0.3f * (float)num / (float)array.Length;
		}
		if (!(num2 >= 0.85f))
		{
			return 0f;
		}
		return num2 * 0.8f;
	}

	private static float AlbumSimilarity(string ours, string theirs)
	{
		string text = Norm(ours);
		string text2 = Norm(theirs);
		if (text.Length == 0 || text2.Length == 0)
		{
			return 0.4f;
		}
		if (text == text2 || text.Contains(text2) || text2.Contains(text))
		{
			return 1f;
		}
		if (!(JaroWinkler(text, text2) >= 0.9f))
		{
			return 0f;
		}
		return 0.8f;
	}

	public static float Score(string title, string artists, long durationMs, Track cand)
	{
		return Score(title, artists, "", durationMs, cand);
	}

	public static float Score(string title, string artists, string album, long durationMs, Track cand)
	{
		string text = BaseTitle(title);
		string text2 = BaseTitle(cand.Name);
		if (text.Length == 0 || text2.Length == 0)
		{
			return 0f;
		}
		float num = TitleSimilarity(text, text2);
		if (num <= 0f)
		{
			return 0f;
		}
		if (VersionOf(title) != VersionOf(cand.Name))
		{
			return 0f;
		}
		float num2 = 0.5f;
		float num3 = 0f;
		if (durationMs > 0 && cand.DurationMs > 0)
		{
			long num4 = Math.Abs(durationMs - cand.DurationMs);
			if (num4 > 30000)
			{
				return 0f;
			}
			if (num4 <= 1500)
			{
				num2 = 1f;
			}
			else
			{
				num2 = ((num4 >= 10000) ? 0f : (1f - (float)(num4 - 1500) / 8500f));
			}
			if (num4 >= 10000)
			{
				num3 = 15f;
			}
		}
		return 100f * (0.35f * num + 0.25f * ArtistSimilarity(artists, cand.Artists) + 0.1f * AlbumSimilarity(album, cand.Album) + 0.3f * num2) - num3;
	}

	public static Lyrics FindWordTimed(NeteaseClient c, string title, string artists, long durationMs, long excludeId, Lyrics reference, Action<string> log)
	{
		List<Track> list = c.Search(LyricsSearch.Query(title, artists), 15);
		List<KeyValuePair<float, Track>> list2 = new List<KeyValuePair<float, Track>>();
		float num = ((reference != null && reference.Lines.Count >= 6) ? 45f : 60f);
		foreach (Track item in list)
		{
			if (item.Id != excludeId)
			{
				float num2 = Score(title, artists, durationMs, item);
				if (num2 >= num)
				{
					list2.Add(new KeyValuePair<float, Track>(num2, item));
				}
			}
		}
		list2.Sort((KeyValuePair<float, Track> x, KeyValuePair<float, Track> y) => y.Key.CompareTo(x.Key));
		if (list2.Count == 0)
		{
			log?.Invoke("match: none of " + list.Count + " results for \"" + LyricsSearch.Query(title, artists) + "\" fits");
		}
		int num3 = 0;
		foreach (KeyValuePair<float, Track> item2 in list2)
		{
			if (num3++ >= 5)
			{
				break;
			}
			Lyrics lyrics;
			try
			{
				lyrics = c.GetLyrics(item2.Value.Id, item2.Value.Name);
			}
			catch
			{
				continue;
			}
			if (lyrics == null || !lyrics.WordTimed)
			{
				log?.Invoke("match " + item2.Value?.ToString() + " (score " + item2.Key.ToString("0") + "): no word timing");
				continue;
			}
			long offset = 0L;
			if (reference != null && reference.Lines.Count > 0)
			{
				if (!Offset(reference, lyrics, out offset))
				{
					log?.Invoke("match " + item2.Value?.ToString() + ": lines don't line up, skipped");
					continue;
				}
				if (Math.Abs(offset) > 4000)
				{
					log?.Invoke("match " + item2.Value?.ToString() + ": offset " + offset + " ms too big, skipped");
					continue;
				}
			}
			Lyrics result = Shift(lyrics, offset, reference);
			log?.Invoke("word timing borrowed from " + item2.Value?.ToString() + " (id " + item2.Value.Id + ", score " + item2.Key.ToString("0") + ", offset " + offset + " ms)");
			return result;
		}
		return null;
	}

	private static bool Offset(Lyrics reference, Lyrics cand, out long offset)
	{
		List<long> list = new List<long>();
		HashSet<int> hashSet = new HashSet<int>();
		string[] array = new string[cand.Lines.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Norm(cand.Lines[i].Text);
		}
		foreach (LyricLine line in reference.Lines)
		{
			string text = Norm(line.Text);
			if (text.Length < 2)
			{
				continue;
			}
			for (int j = 0; j < cand.Lines.Count; j++)
			{
				if (!hashSet.Contains(j) && !(array[j] != text))
				{
					long num = cand.Lines[j].TimeMs - line.TimeMs;
					if (Math.Abs(num) <= 15000)
					{
						list.Add(num);
						hashSet.Add(j);
						break;
					}
				}
			}
		}
		offset = 0L;
		int num2 = Math.Max(3, Math.Min(reference.Lines.Count, cand.Lines.Count) / 3);
		if (list.Count < num2)
		{
			return false;
		}
		list.Sort();
		offset = list[list.Count / 2];
		return true;
	}

	private static Lyrics Shift(Lyrics src, long offset, Lyrics reference)
	{
		List<LyricLine> list = new List<LyricLine>();
		foreach (LyricLine line in src.Lines)
		{
			LyricLine lyricLine = new LyricLine
			{
				TimeMs = line.TimeMs - offset,
				EndMs = line.EndMs - offset,
				Text = line.Text,
				Translation = line.Translation
			};
			if (line.Words != null)
			{
				lyricLine.Words = new List<LyricWord>();
				foreach (LyricWord word in line.Words)
				{
					lyricLine.Words.Add(new LyricWord(word.StartMs - offset, word.DurMs, word.Text));
				}
			}
			if (lyricLine.Translation == null && reference != null)
			{
				foreach (LyricLine line2 in reference.Lines)
				{
					if (line2.Translation != null && Math.Abs(line2.TimeMs - lyricLine.TimeMs) <= 700)
					{
						lyricLine.Translation = line2.Translation;
						break;
					}
				}
			}
			list.Add(lyricLine);
		}
		return new Lyrics(list, wordTimed: true);
	}
}
