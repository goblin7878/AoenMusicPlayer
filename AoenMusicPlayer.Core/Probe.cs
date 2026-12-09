using System;
using System.Collections.Generic;

namespace AoenMusicPlayer.Core;

public static class Probe
{
	public static Action<string, Dictionary<string, object>> Sink;

	public static Func<Dictionary<string, object>> Status;

	public static volatile string Notice;

	public static volatile string NoticeUrl;

	public static Dictionary<string, object> StatusNow()
	{
		try
		{
			Func<Dictionary<string, object>> status = Status;
			return (status != null) ? status() : new Dictionary<string, object>();
		}
		catch
		{
			return new Dictionary<string, object>();
		}
	}

	public static void Event(string name, params object[] keyValues)
	{
		Action<string, Dictionary<string, object>> sink = Sink;
		if (sink == null)
		{
			return;
		}
		try
		{
			Dictionary<string, object> dictionary = null;
			if (keyValues != null && keyValues.Length > 1)
			{
				dictionary = new Dictionary<string, object>();
				for (int i = 0; i + 1 < keyValues.Length; i += 2)
				{
					dictionary[Convert.ToString(keyValues[i])] = keyValues[i + 1];
				}
			}
			sink(name, dictionary);
		}
		catch
		{
		}
	}
}
