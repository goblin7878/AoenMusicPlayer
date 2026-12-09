using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace AoenMusicPlayer.Peak;

internal sealed class SessionLog : ILogListener, IDisposable
{
	private const int KeepFiles = 500;

	private const long KeepBytes = 209715200L;

	private const long FileBytes = 20971520L;

	private const int RepeatsWritten = 20;

	private const string Prefix = "AoenMusicPlayer-";

	private readonly object gate = new object();

	private readonly string source;

	private readonly Dictionary<string, int> seen = new Dictionary<string, int>();

	private StreamWriter writer;

	private long written;

	private bool full;

	internal static string Folder => Path.Combine(Paths.BepInExRootPath, "AoenMusicPlayer-logs");

	internal static string CurrentFile { get; private set; }

	private SessionLog(string sourceName, StreamWriter w)
	{
		source = sourceName;
		writer = w;
	}

	internal static SessionLog Start(string sourceName, string header)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		try
		{
			Directory.CreateDirectory(Folder);
			Prune(499, 188743680L);
			string text = Path.Combine(Folder, "AoenMusicPlayer-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".log");
			FileStream stream = new FileStream(text, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			SessionLog sessionLog = new SessionLog(sourceName, new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
			{
				AutoFlush = true
			});
			CurrentFile = text;
			sessionLog.Write(header);
			Logger.Listeners.Add((ILogListener)(object)sessionLog);
			Application.logMessageReceivedThreaded += sessionLog.OnUnityMessage;
			return sessionLog;
		}
		catch
		{
			return null;
		}
	}

	private static void Prune(int maxFiles, long maxBytes)
	{
		List<FileInfo> list = new List<FileInfo>(new DirectoryInfo(Folder).GetFiles("AoenMusicPlayer-*.log"));
		list.Sort((FileInfo a, FileInfo b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
		long num = 0L;
		int num2 = 0;
		foreach (FileInfo item in list)
		{
			if (num2 < maxFiles && num + item.Length <= maxBytes)
			{
				num2++;
				num += item.Length;
				continue;
			}
			num2 = maxFiles;
			try
			{
				item.Delete();
			}
			catch
			{
			}
		}
	}

	private static bool NamesMod(string s)
	{
		if (s != null)
		{
			return s.IndexOf("AoenMusicPlayer", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	public void LogEvent(object sender, LogEventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string text = ((e.Source != null) ? e.Source.SourceName : "");
			if (!(text == "Unity Log"))
			{
				string text2 = ((e.Data != null) ? e.Data.ToString() : "");
				bool flag = text == source;
				bool flag2 = ((int)e.Level & 3) > 0;
				if (flag || flag2)
				{
					Add(((object)e.Level/*cast due to constrained. prefix*/).ToString() + (flag ? "" : (" [" + text + "]")), text2, null);
				}
			}
		}
		catch
		{
		}
	}

	private void OnUnityMessage(string text, string stack, LogType type)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		try
		{
			text = text ?? "";
			if (!text.StartsWith("[", StringComparison.Ordinal) || text.IndexOf(":" + source + "]", StringComparison.Ordinal) <= 0)
			{
				bool flag = (int)type == 0 || (int)type == 4 || (int)type == 1;
				if (!flag && text.StartsWith("[IM-TEST]", StringComparison.Ordinal))
				{
					Add("Test", text, null);
				}
				else if (flag || NamesMod(text))
				{
					Add(((object)type/*cast due to constrained. prefix*/).ToString() + " [Unity]", text, flag ? stack : null);
				}
			}
		}
		catch
		{
		}
	}

	private void Add(string kind, string text, string stack)
	{
		text = text ?? "";
		string key = kind + "|" + ((text.Length > 300) ? text.Substring(0, 300) : text);
		int value;
		lock (gate)
		{
			seen.TryGetValue(key, out value);
			value = (seen[key] = value + 1);
		}
		if (value > 20)
		{
			if (value == 100 || value == 1000 || value == 10000 || value == 100000)
			{
				Write(Now() + " " + kind + "  (the message below has now come " + value + " times; only the first " + 20 + " are written) " + Short(text));
			}
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(Now()).Append(' ').Append(kind).Append("  ")
			.Append(text);
		if (value == 20)
		{
			stringBuilder.Append("  (written " + 20 + " times; repeats are only counted from now on)");
		}
		if (!string.IsNullOrEmpty(stack))
		{
			string[] array = stack.Trim().Split('\n', StringSplitOptions.None);
			for (int i = 0; i < array.Length && i < 25; i++)
			{
				stringBuilder.Append("\n        ").Append(array[i].TrimEnd('\r'));
			}
			if (array.Length > 25)
			{
				stringBuilder.Append("\n        … ").Append(array.Length - 25).Append(" more");
			}
		}
		Write(stringBuilder.ToString());
	}

	private static string Now()
	{
		return DateTime.Now.ToString("HH:mm:ss.fff");
	}

	private static string Short(string s)
	{
		if (s.Length <= 120)
		{
			return s;
		}
		return s.Substring(0, 120) + "…";
	}

	private void Write(string line)
	{
		lock (gate)
		{
			if (writer != null && !full)
			{
				long num = Encoding.UTF8.GetByteCount(line) + 2;
				if (written + num > 20971520)
				{
					full = true;
					writer.WriteLine(Now() + " (this launch's log reached " + 20L + " MB; the rest is not kept)");
				}
				else
				{
					writer.WriteLine(line);
					written += num;
				}
			}
		}
	}

	public void Dispose()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		Application.logMessageReceivedThreaded -= OnUnityMessage;
		lock (gate)
		{
			try
			{
				writer?.Dispose();
			}
			catch
			{
			}
			writer = null;
		}
	}
}
