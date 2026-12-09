using System;
using System.Runtime.InteropServices;

namespace AoenMusicPlayer.Core;

public static class Chinese
{
	private const uint LCMAP_SIMPLIFIED_CHINESE = 33554432u;

	private static bool unavailable;

	private const uint LCMAP_TRADITIONAL_CHINESE = 67108864u;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern int LCMapStringEx(string locale, uint flags, string src, int srcLen, [Out] char[] dest, int destLen, IntPtr version, IntPtr reserved, IntPtr sortHandle);

	public static string ToSimplified(string s)
	{
		return Map(s, 33554432u);
	}

	public static string ToTraditional(string s)
	{
		return Map(s, 67108864u);
	}

	private static string Map(string s, uint flag)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		if (unavailable)
		{
			return s;
		}
		bool flag2 = false;
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] >= '㐀' && s[i] <= '鿿')
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			return s;
		}
		try
		{
			char[] array = new char[s.Length];
			int num = LCMapStringEx("zh-CN", flag, s, s.Length, array, array.Length, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			return (num > 0) ? new string(array, 0, num) : s;
		}
		catch
		{
			unavailable = true;
			return s;
		}
	}
}
