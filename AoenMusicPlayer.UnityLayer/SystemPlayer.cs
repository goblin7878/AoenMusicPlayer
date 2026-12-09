using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.Peak;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public class SystemPlayer : MonoBehaviour
{
	public sealed class AppInfo
	{
		public string Id = "";

		public string Title = "";

		public string Artist = "";

		public bool Playing;
	}

	public MusicPlayer Player;

	public string BridgePath = "";

	public bool Enabled = true;

	public bool AnyApp;

	public Action<string> Log = (string s) =>
	{
	};

	public readonly List<AppInfo> Apps = new List<AppInfo>();

	public string Preferred = "";

	public Func<string, long> AppOffset = (string a) => 0L;

	private Process proc;

	private bool procAny;

	private string sentPrefer;

	private readonly Queue<string> lines = new Queue<string>();

	private float retryAt;

	private int starts;

	private string artist = "";

	private string album = "";

	private string key = "";

	private string songId = "";

	private float holdUntil;

	private long durationMs;

	private bool playing;

	private bool hasTimeline;

	private bool fromWindow;

	private long rawPos = -1L;

	private bool lastPlaying;

	private string followedKey = "";

	private long followedDuration;

	private float songSince;

	private float localClockMs;

	private long pendingPos;

	public string Problem { get; private set; } = "";

	public bool Running
	{
		get
		{
			if (proc != null)
			{
				return !proc.HasExited;
			}
			return false;
		}
	}

	public string AppId { get; private set; } = "";

	public string Title { get; private set; } = "";

	public int Version { get; private set; }

	public bool HasTimeline => hasTimeline;

	public bool AppPlaying => playing;

	public static long SyncThreshold(string app)
	{
		return (app == "Apple Music") ? 1000 : 300;
	}

	private void Update()
	{
		if ((Object)(object)Player == (Object)null)
		{
			return;
		}
		if (!Enabled)
		{
			if (proc != null)
			{
				StopBridge();
			}
			if (Player.Following && !Plugin.IsTeammateApp(Player.FollowApp))
			{
				Player.StopFollowing();
			}
			if (Title.Length > 0 || Apps.Count > 0)
			{
				string appId = (Title = (key = ""));
				AppId = appId;
				Apps.Clear();
				Version++;
			}
			return;
		}
		if (proc != null && procAny != AnyApp)
		{
			StopBridge();
		}
		if (!Running && Time.unscaledTime >= retryAt)
		{
			StartBridge();
		}
		if (Running && sentPrefer != Preferred)
		{
			sentPrefer = Preferred;
			Send("prefer " + Preferred);
		}
		Drain();
		if (Player.Following && playing && !hasTimeline)
		{
			localClockMs += Time.unscaledDeltaTime * 1000f;
		}
		if (holdUntil > 0f && Time.unscaledTime >= holdUntil)
		{
			holdUntil = 0f;
			if (Player.Following && followedKey == key)
			{
				Player.FollowState(playing, Reported(), force: false);
			}
		}
		if (Player.OwnBusy)
		{
			followedKey = "";
		}
		else if (key.Length == 0)
		{
			if (Player.Following && !Plugin.IsTeammateApp(Player.FollowApp))
			{
				Player.StopFollowing();
				followedKey = "";
			}
		}
		else if (key != followedKey)
		{
			if ((playing || Player.Following) && (durationMs > 0 || fromWindow || !(Time.unscaledTime - songSince < 1.2f)))
			{
				followedKey = key;
				followedDuration = durationMs;
				localClockMs = 0f;
				Player.FollowAppOffsetMs = AppOffset(AppName(AppId));
				Player.FollowSyncMs = SyncThreshold(AppName(AppId));
				Player.FollowSongId = songId;
				holdUntil = 0f;
				Player.Follow(AppId, new Track
				{
					Name = Title,
					Artists = artist,
					Album = album,
					DurationMs = durationMs
				}, fromWindow);
				Player.FollowState(playing, Reported(), force: true);
			}
		}
		else if (followedDuration <= 0 && durationMs > 0 && Player.Following && Player.Current != null)
		{
			followedDuration = durationMs;
			Player.Current.DurationMs = durationMs;
			Log("system player: length now known (" + durationMs + " ms), matching again");
			Player.Rematch();
		}
	}

	public void RefreshOffset()
	{
		if ((Object)(object)Player != (Object)null && Player.Following)
		{
			Player.FollowAppOffsetMs = AppOffset(AppName(Player.FollowApp));
		}
	}

	private long Reported()
	{
		if (!hasTimeline)
		{
			return (long)localClockMs;
		}
		return pendingPos;
	}

	private static bool Placeholder(string title, string artist)
	{
		if (artist.Length > 0)
		{
			return false;
		}
		string text = title.Trim();
		switch (text)
		{
		default:
			return text == "再生停止中";
		case "未在播放":
		case "未播放":
		case "Not Playing":
		case "Apple Music":
			return true;
		}
	}

	private void Drain()
	{
		while (true)
		{
			string text;
			lock (lines)
			{
				if (lines.Count == 0)
				{
					break;
				}
				text = lines.Dequeue();
			}
			string[] array = text.Split('\t', StringSplitOptions.None);
			if (array[0] == "S" && array.Length >= 6)
			{
				string text2 = array[1];
				string text3 = array[2];
				string text4 = array[3];
				string text5 = array[4];
				long.TryParse(array[5], out var result);
				FixAppleMusic(text2, ref text4, ref text5);
				if (Placeholder(text3, text4))
				{
					text3 = "";
					text2 = "";
				}
				string text6 = ((text3.Length == 0) ? "" : (text2 + "\n" + text3 + "\n" + text4));
				if (text6 != key)
				{
					songSince = Time.unscaledTime;
					rawPos = -1L;
					holdUntil = 0f;
				}
				songId = ((array.Length > 7) ? array[7] : "");
				key = text6;
				AppId = text2;
				Title = text3;
				artist = text4;
				album = text5;
				durationMs = result;
				fromWindow = array.Length > 6 && array[6].IndexOf('w') >= 0;
				Version++;
				if (Title.Length > 0)
				{
					Probe.Event("follow", "app", AppName(AppId), "window", fromWindow);
				}
				Log("system player: " + ((Title.Length > 0) ? (AppName(AppId) + " — " + Title + " / " + artist + " (" + durationMs + " ms" + (fromWindow ? ", from its window title" : "") + ")") : "nothing playing"));
			}
			else if (array[0] == "P" && array.Length >= 5)
			{
				bool flag = array[1] == "1";
				long.TryParse(array[2], out var result2);
				long.TryParse(array[3], out var result3);
				hasTimeline = array[4] == "1";
				bool flag2 = result2 != rawPos || flag != lastPlaying;
				if (flag != lastPlaying)
				{
					Version++;
				}
				rawPos = result2;
				playing = flag;
				lastPlaying = flag;
				pendingPos = result2 + (flag ? Math.Min(result3, 600000L) : 0);
				if (flag2 && Player.Following && followedKey.Length > 0 && followedKey == key && pendingPos < 2000 && Player.FollowClockMs > 5000)
				{
					if (holdUntil <= 0f)
					{
						holdUntil = Time.unscaledTime + 1.2f;
					}
					flag2 = false;
				}
				if (flag2 && Player.Following && followedKey.Length > 0)
				{
					Player.FollowState(playing, Reported(), force: false);
				}
			}
			else if (array[0] == "L")
			{
				Apps.Clear();
				for (int i = 1; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('|', StringSplitOptions.None);
					if (array2.Length >= 4 && !Placeholder(array2[2], array2[3]))
					{
						string text7 = array2[3];
						string text8 = "";
						FixAppleMusic(array2[0], ref text7, ref text8);
						Apps.Add(new AppInfo
						{
							Id = array2[0],
							Playing = (array2[1] == "1"),
							Title = array2[2],
							Artist = text7
						});
					}
				}
				Version++;
			}
			else if (array[0] == "E")
			{
				Problem = ((array.Length > 1) ? array[1] : "bridge error");
				Log("bridge: " + Problem);
				Version++;
			}
			else if (array[0] == "R")
			{
				Problem = "";
				Version++;
			}
		}
	}

	private void StartBridge()
	{
		retryAt = Time.unscaledTime + 5f + 10f * (float)Math.Min(starts, 6);
		if (string.IsNullOrEmpty(BridgePath) || !File.Exists(BridgePath))
		{
			Problem = "missing " + Path.GetFileName(BridgePath ?? "bridge");
			return;
		}
		try
		{
			ProcessStartInfo startInfo = new ProcessStartInfo(BridgePath, Process.GetCurrentProcess().Id + (AnyApp ? " all" : ""))
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
			};
			proc = Process.Start(startInfo);
			procAny = AnyApp;
			sentPrefer = null;
			starts++;
			Process mine = proc;
			Thread thread = new Thread(() =>
			{
				try
				{
					string text;
					while ((text = mine.StandardOutput.ReadLine()) != null)
					{
						lock (lines)
						{
							lines.Enqueue(text);
						}
					}
					if (proc == mine && mine.WaitForExit(2000))
					{
						Log("bridge stopped by itself, exit code " + mine.ExitCode);
					}
				}
				catch
				{
				}
			});
			thread.IsBackground = true;
			thread.Name = "AoenMusicPlayer bridge";
			thread.Start();
			Thread thread2 = new Thread(() =>
			{
				try
				{
					int num = 0;
					string text;
					while ((text = mine.StandardError.ReadLine()) != null)
					{
						if (++num <= 200)
						{
							Log("bridge stderr: " + text);
						}
					}
					if (num > 200)
					{
						Log("bridge stderr: " + (num - 200) + " more lines not logged");
					}
				}
				catch
				{
				}
			});
			thread2.IsBackground = true;
			thread2.Name = "AoenMusicPlayer bridge errors";
			thread2.Start();
			Log("bridge started (pid " + proc.Id + ")");
		}
		catch (Exception ex)
		{
			Problem = ex.Message;
			proc = null;
			Log("bridge failed to start: " + ex.Message);
		}
	}

	private void StopBridge()
	{
		Process process = proc;
		proc = null;
		if (process == null)
		{
			return;
		}
		try
		{
			if (!process.HasExited)
			{
				process.StandardInput.WriteLine("quit");
				process.StandardInput.Flush();
				if (!process.WaitForExit(300))
				{
					process.Kill();
				}
			}
		}
		catch
		{
		}
		try
		{
			process.Dispose();
		}
		catch
		{
		}
	}

	public void Send(string command)
	{
		try
		{
			if (Running)
			{
				proc.StandardInput.WriteLine(command);
				proc.StandardInput.Flush();
			}
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		StopBridge();
	}

	private void OnApplicationQuit()
	{
		StopBridge();
	}

	public static void FixAppleMusic(string appId, ref string artist, ref string album)
	{
		string text = (appId ?? "").ToLowerInvariant();
		if (!text.Contains("applemusic") && !text.Contains("itunes"))
		{
			return;
		}
		int num = (artist ?? "").IndexOf(" — ", StringComparison.Ordinal);
		if (num >= 0)
		{
			string text2 = artist.Substring(0, num).Trim();
			string text3 = artist.Substring(num + 3).Trim();
			artist = text2;
			if (string.IsNullOrEmpty(album))
			{
				album = text3;
			}
			album = album.Replace(" - Single", "").Replace(" - EP", "").Trim();
		}
	}

	public static string AppName(string id)
	{
		string text = (id ?? "").ToLowerInvariant();
		if (text.Contains("qqmusic"))
		{
			return "QQ音乐";
		}
		if (text.Contains("kugou") || text.Contains("kgmusic"))
		{
			return "酷狗音乐";
		}
		if (text.Contains("kwmusic") || text.Contains("kuwo"))
		{
			return "酷我音乐";
		}
		if (text.Contains("applemusic") || text.Contains("itunes"))
		{
			return "Apple Music";
		}
		if (text.Contains("cloudmusic"))
		{
			return "网易云音乐";
		}
		if (text.Contains("spotify"))
		{
			return "Spotify";
		}
		if (text.Contains("lx-music"))
		{
			return "LX Music";
		}
		if (text.Contains("foobar"))
		{
			return "foobar2000";
		}
		if (text.Contains("qishui") || text.Contains("sodamusic"))
		{
			return "汽水音乐";
		}
		if (text.Contains("migu"))
		{
			return "咪咕音乐";
		}
		if (text.Contains("toside.music"))
		{
			return "LX Music";
		}
		if (text.Contains("musicbee"))
		{
			return "MusicBee";
		}
		if (text.Contains("aimp"))
		{
			return "AIMP";
		}
		if (text.Contains("zunemusic") || text.Contains("media.player") || text.Contains("wmplayer"))
		{
			return "Windows 媒体播放器";
		}
		if (text.Contains("youtube") || text.Contains("th-ch"))
		{
			return "YouTube Music";
		}
		if (text.Contains("ttplayer"))
		{
			return "千千音乐";
		}
		if (text.Contains("chrome"))
		{
			return "Chrome";
		}
		if (text.Contains("msedge"))
		{
			return "Edge";
		}
		if (text.Contains("firefox"))
		{
			return "Firefox";
		}
		string text2 = id ?? "";
		int num = text2.IndexOf('!');
		if (num > 0)
		{
			text2 = text2.Substring(0, num);
		}
		if (text2.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring(0, text2.Length - 4);
		}
		int num2 = text2.LastIndexOf('.');
		int num3 = text2.IndexOf('_');
		if (num3 > 0)
		{
			text2 = text2.Substring(0, num3);
		}
		if (num2 > 0 && num2 < text2.Length - 1 && text2.IndexOf('.') >= 0)
		{
			text2 = text2.Substring(text2.LastIndexOf('.') + 1);
		}
		if (text2.Length <= 0)
		{
			return "?";
		}
		return text2;
	}
}
