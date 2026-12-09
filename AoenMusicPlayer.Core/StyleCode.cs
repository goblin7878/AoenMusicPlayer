using System;
using System.Collections.Generic;
using System.Text;

namespace AoenMusicPlayer.Core;

public static class StyleCode
{
	public const string Prefix = "IMStyle:";

	public const int MaxName = 24;

	public const int MaxLength = 4000;

	private static readonly StyleProfile Defaults = new StyleProfile();

	public const int Version = 2;

	public static string Body(StyleProfile p)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StyleField[] all = StyleFields.All;
		foreach (StyleField styleField in all)
		{
			string text = styleField.Text(p);
			if (!(text == styleField.Text(Defaults)))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(styleField.Key).Append('=').Append(text);
			}
		}
		return stringBuilder.ToString();
	}

	public static string Write(StyleProfile p)
	{
		string text = Body(p);
		return "IMStyle:" + CleanName(p.Name) + "|v=" + 2 + ((text.Length > 0) ? (";" + text) : "");
	}

	public static bool TryParse(string text, out StyleProfile profile, out string error)
	{
		List<string> unknown;
		List<string> bad;
		int version;
		return TryParse(text, out profile, out error, out unknown, out bad, out version);
	}

	public static bool TryParse(string text, out StyleProfile profile, out string error, out List<string> unknown, out List<string> bad, out int version)
	{
		profile = null;
		error = "";
		unknown = new List<string>();
		bad = new List<string>();
		version = 1;
		if (string.IsNullOrEmpty(text))
		{
			error = "empty";
			return false;
		}
		if (text.Length > 16000)
		{
			text = text.Substring(0, 16000);
		}
		int num = text.IndexOf("IMStyle:", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			error = "no code";
			return false;
		}
		string text2 = text.Substring(num + "IMStyle:".Length);
		int num2 = text2.IndexOfAny(new char[2] { '\r', '\n' });
		if (num2 >= 0)
		{
			text2 = text2.Substring(0, num2);
		}
		if (text2.Length > 4000)
		{
			text2 = text2.Substring(0, 4000);
		}
		int num3 = text2.IndexOf('|');
		string s;
		if (num3 >= 0)
		{
			s = text2.Substring(0, num3);
		}
		else
		{
			s = ((text2.IndexOf('=') < 0) ? text2 : "");
		}
		string text3;
		if (num3 >= 0)
		{
			text3 = text2.Substring(num3 + 1);
		}
		else
		{
			text3 = ((text2.IndexOf('=') >= 0) ? text2 : "");
		}
		StyleProfile styleProfile = new StyleProfile
		{
			Name = CleanName(s)
		};
		string[] array = text3.Split(';', StringSplitOptions.None);
		foreach (string text4 in array)
		{
			int num4 = text4.IndexOf('=');
			if (num4 <= 0)
			{
				continue;
			}
			string text5 = text4.Substring(0, num4).Trim();
			if (text5.Equals("v", StringComparison.OrdinalIgnoreCase))
			{
				int.TryParse(text4.Substring(num4 + 1).Trim(), out version);
				continue;
			}
			StyleField styleField = StyleFields.Find(text5);
			object v;
			if (styleField == null)
			{
				unknown.Add(text5);
			}
			else if (styleField.TryParse(text4.Substring(num4 + 1), out v))
			{
				styleField.Set(styleProfile, v);
			}
			else
			{
				bad.Add(styleField.NameZh + "=" + text4.Substring(num4 + 1).Trim());
			}
		}
		profile = styleProfile;
		return true;
	}

	public static string CleanName(string s)
	{
		string text = CleanText(s, 24).TrimStart('@').Trim();
		if (text.Length != 0)
		{
			return text;
		}
		return "未命名";
	}

	public static string CleanText(string s, int max)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = s ?? "";
		foreach (char c in text)
		{
			if (c != '|' && c != ';' && c != '=' && !char.IsControl(c))
			{
				stringBuilder.Append(c);
			}
		}
		string text2 = stringBuilder.ToString().Trim();
		if (text2.Length > max)
		{
			text2 = text2.Substring(0, char.IsHighSurrogate(text2[max - 1]) ? (max - 1) : max).Trim();
		}
		return text2;
	}

	public static string CleanHex(string s)
	{
		string text = (s ?? "").Trim().TrimStart('#').ToUpperInvariant();
		if (text.Length == 3)
		{
			text = text[0].ToString() + text[0] + text[1] + text[1] + text[2] + text[2];
		}
		if (text.Length != 6)
		{
			return null;
		}
		string text2 = text;
		foreach (char c in text2)
		{
			if ((c < '0' || c > '9') && (c < 'A' || c > 'F'))
			{
				return null;
			}
		}
		return text;
	}
}
