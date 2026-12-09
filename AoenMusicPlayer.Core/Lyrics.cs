using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AoenMusicPlayer.Core;

public sealed class Lyrics
{
	public readonly List<LyricLine> Lines;

	public readonly bool WordTimed;

	private static readonly Regex LrcTag = new Regex("\\[(\\d{1,3}):(\\d{1,2})(?:[.:](\\d{1,3}))?\\]", RegexOptions.Compiled);

	private static readonly Regex YrcLine = new Regex("^\\[(\\d+),(\\d+)\\](.*)$", RegexOptions.Compiled);

	private static readonly Regex YrcWord = new Regex("\\((\\d+),(\\d+),\\d+\\)([^(]*)", RegexOptions.Compiled);

	private static readonly Regex Credit = new Regex("^\\s*(作词|作曲|编曲|词|曲|合声编写|和声编写|合声|制作人|监制|混音|母带|和声|录音|吉他|贝斯|鼓|键盘|弦乐|出品|发行|OP|SP|Lyrics|Lyricist|Composer|Arranger|Producer|Mixed|Mastered)\\s*(by)?\\s*[:：]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex CreditLabel = new Regex("^\\s*[^：:]{0,14}(版权|制作|监制|出品|发行|录音|混音|母带|作词|作曲|编曲|和声|统筹|企划|策划|营销|推广|宣传|演唱|原唱|翻唱|配唱|伴奏|乐队|鸣谢|特别感谢)[^：:]{0,8}[：:]", RegexOptions.Compiled);

	public Lyrics(List<LyricLine> lines, bool wordTimed)
	{
		Lines = lines;
		WordTimed = wordTimed;
	}

	public int IndexAt(long pos)
	{
		int num = 0;
		int num2 = Lines.Count - 1;
		int num3 = -1;
		while (num <= num2)
		{
			int num4 = (num + num2) / 2;
			if (Lines[num4].TimeMs <= pos)
			{
				num3 = num4;
				num = num4 + 1;
			}
			else
			{
				num2 = num4 - 1;
			}
		}
		if (num3 < 0)
		{
			return -1;
		}
		LyricLine lyricLine = Lines[num3];
		if (lyricLine.EndMs > lyricLine.TimeMs && pos > lyricLine.EndMs + 1500 && num3 + 1 < Lines.Count && Lines[num3 + 1].TimeMs - lyricLine.EndMs > 4000)
		{
			return -1;
		}
		return num3;
	}

	public static bool IsCredit(string text)
	{
		if (!Credit.IsMatch(text ?? ""))
		{
			return CreditLabel.IsMatch(text ?? "");
		}
		return true;
	}

	public static List<LyricLine> ParseLrc(string text)
	{
		List<LyricLine> list = new List<LyricLine>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split('\n', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string input = array[i].TrimEnd('\r');
			MatchCollection matchCollection = LrcTag.Matches(input);
			if (matchCollection.Count == 0)
			{
				continue;
			}
			string text2 = LrcTag.Replace(input, "").Trim();
			foreach (Match item in matchCollection)
			{
				long num = long.Parse(item.Groups[1].Value);
				long num2 = long.Parse(item.Groups[2].Value);
				long num3 = 0L;
				if (item.Groups[3].Success)
				{
					string value = item.Groups[3].Value;
					num3 = long.Parse(value) * ((value.Length == 1) ? 100 : ((value.Length != 2) ? 1 : 10));
				}
				list.Add(new LyricLine
				{
					TimeMs = (num * 60 + num2) * 1000 + num3,
					Text = text2
				});
			}
		}
		list.Sort((LyricLine a, LyricLine b) => a.TimeMs.CompareTo(b.TimeMs));
		return list;
	}

	public static List<LyricLine> ParseYrc(string text)
	{
		List<LyricLine> list = new List<LyricLine>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		string[] array = text.Split('\n', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length == 0 || text2[0] == '{')
			{
				continue;
			}
			Match match = YrcLine.Match(text2);
			if (!match.Success)
			{
				continue;
			}
			LyricLine lyricLine = new LyricLine
			{
				TimeMs = long.Parse(match.Groups[1].Value),
				Words = new List<LyricWord>()
			};
			lyricLine.EndMs = lyricLine.TimeMs + long.Parse(match.Groups[2].Value);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Match item in YrcWord.Matches(match.Groups[3].Value))
			{
				string value = item.Groups[3].Value;
				if (value.Length != 0)
				{
					lyricLine.Words.Add(new LyricWord(long.Parse(item.Groups[1].Value), long.Parse(item.Groups[2].Value), value));
					stringBuilder.Append(value);
				}
			}
			lyricLine.Text = stringBuilder.ToString().Trim();
			if (lyricLine.Text.Length > 0)
			{
				list.Add(lyricLine);
			}
		}
		list.Sort((LyricLine a, LyricLine b) => a.TimeMs.CompareTo(b.TimeMs));
		return list;
	}

	public static Lyrics Build(string lrc, string yrc, string translation, string title = null)
	{
		List<LyricLine> list = ParseYrc(yrc);
		bool flag = list.Count > 0;
		if (!flag)
		{
			list = ParseLrc(lrc);
		}
		list.RemoveAll((LyricLine l) => string.IsNullOrWhiteSpace(l.Text) || IsCredit(l.Text) || IsPlaceholder(l.Text));
		if (list.Count > 0 && !string.IsNullOrEmpty(title))
		{
			string text = list[0].Text.Trim();
			if (text == title.Trim() || text.StartsWith(title.Trim() + " - ") || text.StartsWith(title.Trim() + " -"))
			{
				list.RemoveAt(0);
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			long num2 = ((num + 1 < list.Count) ? list[num + 1].TimeMs : (list[num].TimeMs + 6000));
			if (list[num].EndMs <= list[num].TimeMs || list[num].EndMs > num2)
			{
				list[num].EndMs = num2;
			}
		}
		List<LyricLine> list2 = ParseLrc(translation);
		if (list2.Count > 0)
		{
			foreach (LyricLine item in list)
			{
				LyricLine lyricLine = null;
				long num3 = long.MaxValue;
				foreach (LyricLine item2 in list2)
				{
					long num4 = Math.Abs(item2.TimeMs - item.TimeMs);
					if (num4 < num3)
					{
						num3 = num4;
						lyricLine = item2;
					}
				}
				if (lyricLine != null && num3 <= 600 && !string.IsNullOrWhiteSpace(lyricLine.Text) && lyricLine.Text != item.Text && !lyricLine.Text.StartsWith("//"))
				{
					item.Translation = lyricLine.Text;
				}
			}
		}
		return new Lyrics(list, flag);
	}

	private static bool IsPlaceholder(string t)
	{
		string text = t.Trim();
		if (!(text == "纯音乐，请欣赏") && !text.StartsWith("此歌曲为没有填词的纯音乐"))
		{
			return text == "...";
		}
		return true;
	}
}
