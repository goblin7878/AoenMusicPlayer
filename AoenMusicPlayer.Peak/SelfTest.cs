using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.UnityLayer;
using Photon.Pun;
using Photon.Voice.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AoenMusicPlayer.Peak;

internal class SelfTest : MonoBehaviour
{
	private struct Pose
	{
		public Vector3 Pos;

		public Quaternion Rot;

		public bool Wall;
	}

	private int fails;

	private int passes;

	private float menuSeen = -1f;

	private float aliveSince = -1f;

	private float startedAt;

	private bool started;

	private bool boarded;

	private bool running;

	private Track playing;

	private Color32[] none;

	private Color32[] normal;

	private Color32[] over;

	private Color32[] ghost;

	private bool depthWorks;

	private List<Track> testSongs;

	private static string Flag => Path.Combine(Path.GetTempPath(), "im_autotest");

	internal static string OutDir => Path.Combine(Path.GetTempPath(), "im_test");

	private static bool OnlyLook
	{
		get
		{
			try
			{
				return File.ReadAllText(Flag).Trim() == "look";
			}
			catch
			{
				return false;
			}
		}
	}

	private static bool OnlyPanel
	{
		get
		{
			try
			{
				return File.ReadAllText(Flag).Trim() == "panel";
			}
			catch
			{
				return false;
			}
		}
	}

	private static bool OnlyPlay
	{
		get
		{
			try
			{
				return File.ReadAllText(Flag).Trim() == "play";
			}
			catch
			{
				return false;
			}
		}
	}

	private static bool OnlyFollow
	{
		get
		{
			try
			{
				return File.ReadAllText(Flag).Trim() == "follow";
			}
			catch
			{
				return false;
			}
		}
	}

	private static bool OnlyLogs
	{
		get
		{
			try
			{
				return File.ReadAllText(Flag).Trim() == "logs";
			}
			catch
			{
				return false;
			}
		}
	}

	private Plugin P => Plugin.Instance;

	internal static void MaybeStart(Plugin p)
	{
		if (File.Exists(Flag))
		{
			p.Host.AddComponent<SelfTest>();
		}
	}

	private IEnumerator Throw()
	{
		yield return null;
		throw new InvalidOperationException("im-logtest uncaught exception");
	}

	private IEnumerator KeptLog()
	{
		string file = SessionLog.CurrentFile;
		Check(file != null && File.Exists(file), "this launch has a kept log: " + file);
		if (file == null)
		{
			yield break;
		}
		Jobs.Log("im-logtest mod line");
		Debug.LogError((object)"im-logtest unity error without the mod's name");
		Debug.LogWarning((object)"im-logtest unity warning without the mod's name");
		ManualLogSource val = Logger.CreateLogSource("OtherModForTest");
		val.LogError((object)"im-logtest other mod error");
		val.LogWarning((object)"im-logtest other mod warning");
		Logger.Sources.Remove((ILogSource)(object)val);
		((MonoBehaviour)P).StartCoroutine(Throw());
		for (int i = 0; i < 150; i++)
		{
			Debug.LogError((object)"im-logtest flood");
		}
		yield return (object)new WaitForSecondsRealtime(1.5f);
		string text;
		using (FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			using StreamReader streamReader = new StreamReader(stream);
			text = streamReader.ReadToEnd();
		}
		int Count(string s)
		{
			int num = 0;
			int startIndex = 0;
			while ((startIndex = text.IndexOf(s, startIndex, StringComparison.Ordinal)) >= 0)
			{
				num++;
				startIndex += s.Length;
			}
			return num;
		}
		Check(text.StartsWith("奥恩音乐播放器 1.0.1"), "header line first");
		Check(Count("im-logtest mod line") == 1, "the mod's own line is kept");
		Check(Count("im-logtest unity error without the mod's name") == 1, "a Unity error is kept even without the mod's name");
		Check(Count("im-logtest uncaught exception") >= 1 && text.IndexOf("SelfTest", text.IndexOf("im-logtest uncaught exception", StringComparison.Ordinal), StringComparison.Ordinal) > 0, "an uncaught exception is kept with where it came from");
		Check(Count("im-logtest other mod error") == 1, "another mod's error is kept");
		Check(Count("im-logtest other mod warning") == 0 && Count("im-logtest unity warning") == 0, "other warnings stay out");
		Check(Count("im-logtest flood") == 21, "a flood is written 20 times plus one note at 100 (" + Count("im-logtest flood") + ")");
		Check(Count("has now come 100 times") == 1, "the flood note says how many");
	}

	private static void Log(string s)
	{
		Plugin.TestLog(s);
	}

	private void Check(bool ok, string what)
	{
		if (ok)
		{
			passes++;
		}
		else
		{
			fails++;
		}
		Log((ok ? "PASS " : "FAIL ") + what);
	}

	private void Awake()
	{
		startedAt = Time.realtimeSinceStartup;
		if (Directory.Exists(OutDir))
		{
			Directory.Delete(OutDir, recursive: true);
		}
		Directory.CreateDirectory(OutDir);
		Log("auto test armed");
	}

	private void Update()
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (running)
		{
			return;
		}
		if (Time.realtimeSinceStartup - startedAt > 420f)
		{
			Log("FAIL timed out before the test could start");
			fails++;
			Quit();
			return;
		}
		if (!started)
		{
			Object val = Object.FindAnyObjectByType(AccessTools.TypeByName("MainMenu"));
			if (!(val == (Object)null))
			{
				if (menuSeen < 0f)
				{
					menuSeen = Time.realtimeSinceStartup;
				}
				if (!(Time.realtimeSinceStartup - menuSeen < 6f))
				{
					started = true;
					Log("starting a solo game");
					AccessTools.Method(((object)val).GetType(), "PlaySoloClicked", (Type[])null, (Type[])null).Invoke(val, null);
				}
			}
			return;
		}
		Character localCharacter = Character.localCharacter;
		if (!PhotonNetwork.InRoom || (Object)(object)localCharacter == (Object)null || (Object)(object)localCharacter.data == (Object)null || localCharacter.data.dead)
		{
			aliveSince = -1f;
			return;
		}
		if (aliveSince < 0f)
		{
			aliveSince = Time.realtimeSinceStartup;
		}
		if (Time.realtimeSinceStartup - aliveSince < 6f)
		{
			return;
		}
		Scene activeScene = SceneManager.GetActiveScene();
		if (activeScene.name == "Airport")
		{
			if (!boarded)
			{
				Object val2 = Object.FindAnyObjectByType(AccessTools.TypeByName("AirportCheckInKiosk"));
				if (!(val2 == (Object)null))
				{
					boarded = true;
					Log("boarding");
					AccessTools.Method(((object)val2).GetType(), "StartGame", (Type[])null, (Type[])null).Invoke(val2, new object[1] { 0 });
					aliveSince = -1f;
				}
			}
		}
		else if (!(Time.realtimeSinceStartup - aliveSince < 10f))
		{
			running = true;
			((MonoBehaviour)this).StartCoroutine(Run());
		}
	}

	private IEnumerator Section(string name, IEnumerator body)
	{
		Log("== " + name);
		while (true)
		{
			object current;
			try
			{
				if (!body.MoveNext())
				{
					break;
				}
				current = body.Current;
			}
			catch (Exception ex)
			{
				Check(ok: false, name + " threw " + ex.GetType().Name + ": " + ex.Message + "\n" + ex.StackTrace);
				break;
			}
			yield return current;
		}
	}

	private IEnumerator Run()
	{
		Scene activeScene = SceneManager.GetActiveScene();
		Log("scene " + activeScene.name);
		if (OnlyPlay)
		{
			try
			{
				File.Delete(Flag);
			}
			catch
			{
			}
			Log("in a game, handing over");
			Object.Destroy((Object)(object)this);
			yield break;
		}
		if (OnlyFollow)
		{
			yield return ((MonoBehaviour)this).StartCoroutine(Section("H following a music app", Following()));
			Log("DONE " + passes + " passed, " + fails + " failed");
			yield return (object)new WaitForSecondsRealtime(1f);
			Quit();
			yield break;
		}
		if (OnlyLogs)
		{
			yield return ((MonoBehaviour)this).StartCoroutine(Section("L the kept log", KeptLog()));
			Log("DONE " + passes + " passed, " + fails + " failed");
			yield return (object)new WaitForSecondsRealtime(1f);
			Quit();
			yield break;
		}
		if (OnlyPanel)
		{
			yield return ((MonoBehaviour)this).StartCoroutine(Section("P panel tour", PanelTour()));
			Log("DONE " + passes + " passed, " + fails + " failed");
			yield return (object)new WaitForSecondsRealtime(1f);
			Quit();
			yield break;
		}
		if (OnlyLook)
		{
			yield return ((MonoBehaviour)this).StartCoroutine(Section("G look: size, 3D letters, smoke, facing", Look()));
			yield return ((MonoBehaviour)this).StartCoroutine(Section("G2 corner card", CardLooks()));
			yield return ((MonoBehaviour)this).StartCoroutine(Section("G3 listen page", ListenPage()));
			Log("DONE " + passes + " passed, " + fails + " failed");
			yield return (object)new WaitForSecondsRealtime(1f);
			Quit();
			yield break;
		}
		yield return ((MonoBehaviour)this).StartCoroutine(Section("A environment", Environment()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("B panel", PanelTest()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("C playback", Playback()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("D0 depth modes", DepthModes()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("D placement benchmark", Benchmark()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("E live director on walls", LiveWalls()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("F relocation", Relocation()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("G look: size, 3D letters, smoke, facing", Look()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("G2 corner card", CardLooks()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("H following a music app", Following()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("I QQ Music and KuGou built in", OtherSources()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("J rock lines, facing limit, walking, play modes, teammates, login picker", NewFeatures()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("K home page and playlists per source", HomePages()));
		yield return ((MonoBehaviour)this).StartCoroutine(Section("L music through voice chat", VoiceShare()));
		CamHold.Release();
		P.World.ClimbingOverride = null;
		P.Player.Stop();
		LyricDirector director = P.Director;
		Log("PERF lines " + director.Spawned + ": build " + (director.SetupMs / (double)Mathf.Max(1, director.Spawned)).ToString("0.00") + " ms each, place " + (director.SolveMs / (double)Mathf.Max(1, director.Spawned)).ToString("0.00") + " ms each; per frame " + (director.TickMs / (double)Mathf.Max(1, director.TickFrames)).ToString("0.000") + " ms avg, " + director.TickMaxMs.ToString("0.00") + " ms worst over " + director.TickFrames + " frames; mesh updates " + LyricText.Updated + ", skipped " + LyricText.Skipped + "; last solve skipped " + director.Placer.LastSkipped + " of 49 rays; UI scan " + (P.World.ScanMs / (double)Mathf.Max(1, P.World.Scans)).ToString("0.00") + " ms per round x" + P.World.Scans + "; fps " + (1f / Time.smoothDeltaTime).ToString("0"));
		Log("DONE " + passes + " passed, " + fails + " failed");
		yield return (object)new WaitForSecondsRealtime(1f);
		Quit();
	}

	private void Quit()
	{
		try
		{
			File.Delete(Flag);
		}
		catch
		{
		}
		Application.Quit();
	}

	private IEnumerator Environment()
	{
		Plugin.EnsureFont();
		Log("font: " + Plugin.FontReport);
		Check((Object)(object)LyricText.Font != (Object)null, "lyric font " + (((Object)(object)LyricText.Font != (Object)null) ? ((Object)LyricText.Font).name : "missing"));
		uint[] array = default;
		bool ok = LyricText.Font.HasCharacters("你好世界逐字歌词", out array, true, true);
		Check(ok, "CJK glyphs reachable through the font's fallbacks");
		Check(LyricText.Font.HasCharacter('●', true, true), "dot glyph for the waiting animation");
		Log("font shader: " + LyricText.ShaderName + ", ztest tag " + ShaderUtilities.ShaderTag_ZTestMode);
		List<string> list = new List<string>();
		AudioMixerGroup[] array2 = Resources.FindObjectsOfTypeAll<AudioMixerGroup>();
		foreach (AudioMixerGroup val in array2)
		{
			list.Add(((Object)val).name);
		}
		Log("mixer groups: " + string.Join(", ", list.ToArray()));
		Check((Object)(object)Plugin.FindMusicGroup() != (Object)null, "music mixer group: " + (((Object)(object)Plugin.FindMusicGroup() != (Object)null) ? ((Object)Plugin.FindMusicGroup()).name : "none"));
		Check(P.World.ObstacleMask != 0, "obstacle mask 0x" + P.World.ObstacleMask.ToString("X"));
		Check((Object)(object)P.World.Camera != (Object)null, "main camera");
		List<Rect> list2 = new List<Rect>();
		List<Rect> people = new List<Rect>();
		P.World.CollectAvoid(list2, people);
		Log("screen UI rects to avoid: " + list2.Count);
		yield return Shot("hud_plain");
	}

	private IEnumerator PanelTest()
	{
		Check(P.Panel.Show(open: true), "panel opens");
		yield return null;
		yield return null;
		Check(PanelInputPatch.Blocking() && Cursor.visible, "panel open: cursor free, game input blocked");
		P.Panel.StartLogin();
		float t0 = Time.realtimeSinceStartup;
		while ((Object)(object)P.Panel.QrShown == (Object)null && Time.realtimeSinceStartup - t0 < 15f)
		{
			yield return null;
		}
		Check((Object)(object)P.Panel.QrShown != (Object)null, "QR login code shown");
		Texture qrShown = P.Panel.QrShown;
		Texture2D val = (Texture2D)(object)((qrShown is Texture2D) ? qrShown : null);
		if (val != null)
		{
			File.WriteAllBytes(Path.Combine(OutDir, "qr.png"), ImageConversion.EncodeToPNG(ScaleUp(val, 8)));
		}
		yield return (object)new WaitForSecondsRealtime(0.5f);
		yield return Shot("panel_login");
		P.Panel.Show(open: false);
		P.Panel.Show(open: true);
		AccessTools.Method(typeof(PlayerPanel), "BuildLogin", (Type[])null, (Type[])null);
		CloseLogin();
		P.Panel.Search("晴天 周杰伦");
		_ = Time.realtimeSinceStartup;
		yield return (object)new WaitForSecondsRealtime(4f);
		yield return Shot("panel_search");
		P.Panel.Show(open: false);
		yield return null;
		yield return null;
		Check(!P.Panel.Open, "panel closes");
	}

	private void CloseLogin()
	{
		FieldInfo fieldInfo = AccessTools.Field(typeof(PlayerPanel), "loginBox");
		object obj;
		if (!(fieldInfo != null))
		{
			obj = null;
		}
		else
		{
			object value = fieldInfo.GetValue(P.Panel);
			obj = ((value is RectTransform) ? value : null);
		}
		RectTransform val = (RectTransform)obj;
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(false);
		}
	}

	private static Texture2D ScaleUp(Texture2D src, int k)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(((Texture)src).width * k, ((Texture)src).height * k, (TextureFormat)4, false);
		Color32[] pixels = src.GetPixels32();
		Color32[] array = new Color32[((Texture)val).width * ((Texture)val).height];
		for (int i = 0; i < ((Texture)val).height; i++)
		{
			for (int j = 0; j < ((Texture)val).width; j++)
			{
				array[i * ((Texture)val).width + j] = pixels[i / k * ((Texture)src).width + j / k];
			}
		}
		val.SetPixels32(array);
		val.Apply();
		return val;
	}

	private IEnumerator Playback()
	{
		List<Track> found = null;
		bool done = false;
		Jobs.Run(() =>
		{
			List<Track> list2 = new List<Track>();
			string[] array = new string[3] { "孤勇者 安东尼亚诺小合唱团", "Shape of You", "夜曲" };
			foreach (string q in array)
			{
				list2.AddRange(P.Client.Search(q, 15));
			}
			return list2;
		}, (List<Track> l) =>
		{
			found = l;
			done = true;
		}, (Exception e) =>
		{
			Log("search failed: " + e.Message);
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		Check(found != null && found.Count > 0, "search for test songs: " + ((found != null) ? found.Count : 0));
		if (found == null || found.Count == 0)
		{
			yield break;
		}
		List<Track> list = found.FindAll((Track track) => !track.Vip);
		if (list.Count == 0)
		{
			list = found;
		}
		testSongs = list;
		P.Player.PlayList(list, 0);
		float t0 = Time.realtimeSinceStartup;
		while (P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - t0 < 60f)
		{
			yield return null;
		}
		Check(P.Player.State == PlayState.Playing, "playing " + P.Player.Current?.ToString() + " (" + P.Player.State.ToString() + " " + P.Player.Message + ")");
		if (P.Player.State != PlayState.Playing)
		{
			yield break;
		}
		playing = P.Player.Current;
		long a = P.Player.PositionMs;
		yield return (object)new WaitForSecondsRealtime(2f);
		long positionMs = P.Player.PositionMs;
		Check(positionMs - a > 1500 && positionMs - a < 2600, "clock advances with the audio (" + (positionMs - a) + " ms in 2 s)");
		AudioSource component = ((Component)P.Player).GetComponent<AudioSource>();
		Check((Object)(object)component.outputAudioMixerGroup != (Object)null, "routed into mixer group " + (((Object)(object)component.outputAudioMixerGroup != (Object)null) ? ((Object)component.outputAudioMixerGroup).name : "none"));
		t0 = Time.realtimeSinceStartup;
		while (P.Player.CurrentLyrics == null && Time.realtimeSinceStartup - t0 < 20f)
		{
			yield return null;
		}
		Lyrics ly = P.Player.CurrentLyrics;
		Check(ly != null && ly.Lines.Count > 3, "lyrics: " + ((ly == null) ? "none" : (ly.Lines.Count + " lines, source " + P.Player.LyricsSource)));
		Log("ducked game music sources: " + P.Host.GetComponent<Ducker>().Ducked);
		if (ly != null)
		{
			if (ly.Lines[0].TimeMs > 5000)
			{
				P.Player.Seek(500L);
				yield return (object)new WaitForSecondsRealtime(1.5f);
				Check(P.Director.Active != null && P.Director.Active.Index == -2, "waiting dots during the intro");
				yield return Shot("dots");
			}
			LyricLine lyricLine = ly.Lines[Mathf.Min(2, ly.Lines.Count - 1)];
			P.Player.Seek(lyricLine.TimeMs - 300);
			yield return (object)new WaitForSecondsRealtime(1.2f);
			Check(P.Director.Active != null && P.Director.Active.Index >= 0, "director shows the current line (" + P.Director.LastPlacement.Why + ")");
			yield return Shot("live_player_view");
			LyricLine next = ly.Lines[Mathf.Min(3, ly.Lines.Count - 1)];
			float t1 = Time.realtimeSinceStartup;
			while (P.Player.PositionMs < next.TimeMs + 160 && Time.realtimeSinceStartup - t1 < 15f)
			{
				yield return null;
			}
			yield return Shot("live_line_change");
			LyricLine mid = ly.Lines[Mathf.Min(4, ly.Lines.Count - 1)];
			t1 = Time.realtimeSinceStartup;
			while ((float)P.Player.PositionMs < (float)mid.TimeMs + (float)(mid.EndMs - mid.TimeMs) * 0.55f && Time.realtimeSinceStartup - t1 < 20f)
			{
				yield return null;
			}
			yield return Shot("live_wipe");
			LyricLine after = ly.Lines[Mathf.Min(5, ly.Lines.Count - 1)];
			t1 = Time.realtimeSinceStartup;
			while (P.Player.PositionMs < after.TimeMs - 500 && Time.realtimeSinceStartup - t1 < 20f)
			{
				yield return null;
			}
			Check(!Plugin.SingAlong.Value || (P.Director.Upcoming != null && P.Director.Upcoming.Index == Mathf.Min(5, ly.Lines.Count - 1)), "sing-along: the next line is shown ahead of time");
			yield return Shot("live_preview");
			P.Panel.Show(open: true);
			P.Panel.SetTab(3);
			yield return (object)new WaitForSecondsRealtime(0.6f);
			yield return Shot("panel_queue");
			P.Panel.Show(open: false);
			yield return (object)new WaitForSecondsRealtime(0.3f);
		}
	}

	private List<Pose> FindPoses()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		List<Pose> list = new List<Pose>();
		Character localCharacter = Character.localCharacter;
		Vector3 head = localCharacter.Head + Vector3.up * 0.3f;
		int obstacleMask = P.World.ObstacleMask;
		for (int i = 0; i < 6; i++)
		{
			list.Add(new Pose
			{
				Pos = head,
				Rot = Quaternion.Euler(-5f, (float)i * 60f, 0f),
				Wall = false
			});
		}
		List<Pose> list2 = new List<Pose>();
		int num = 0;
		try
		{
			LayerMask val = (LayerMask)AccessTools.Field(typeof(HelperFunctions), "terrainMapMask").GetValue(null);
			num = val.value;
		}
		catch
		{
		}
		if (num == 0)
		{
			num = obstacleMask & -2;
		}
		Log("wall search mask 0x" + num.ToString("X"));
		List<Vector3> list3 = new List<Vector3> { head };
		RaycastHit val3 = default;
		for (int j = 1; j <= 2; j++)
		{
			for (int k = 0; k < 8; k++)
			{
				Vector3 val2 = head + Quaternion.Euler(0f, (float)k * 45f, 0f) * Vector3.forward * ((float)j * 25f) + Vector3.up * 3f;
				if (Physics.Raycast(val2 + Vector3.up * 60f, Vector3.down, out val3, 120f, num, (QueryTriggerInteraction)1))
				{
					val2 = val3.point + Vector3.up * 1.7f;
				}
				list3.Add(val2);
			}
		}
		RaycastHit val5 = default;
		foreach (Vector3 item in list3)
		{
			for (int l = 0; l < 360; l += 20)
			{
				float[] array = new float[2] { 0f, 20f };
				for (int m = 0; m < array.Length; m++)
				{
					Vector3 val4 = Quaternion.Euler(0f - array[m], (float)l, 0f) * Vector3.forward;
					if (!Physics.Raycast(item, val4, out val5, 60f, num, (QueryTriggerInteraction)1) || Mathf.Abs(val5.normal.y) > 0.45f || val5.distance < 2f || Vector3.Distance(val5.point, head) < 20f)
					{
						continue;
					}
					Vector3 val6 = val5.point + val5.normal * 0.8f;
					if (Physics.CheckSphere(val6, 0.3f, obstacleMask, (QueryTriggerInteraction)1))
					{
						continue;
					}
					bool flag = false;
					foreach (Pose item2 in list2)
					{
						if (Vector3.Distance(item2.Pos, val6) < 5f)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						Vector3 val7 = Vector3.ProjectOnPlane(-val5.normal, Vector3.up);
						Vector3 val8 = val7.normalized;
						if (!(val8.sqrMagnitude < 0.01f))
						{
							val8 = Quaternion.AngleAxis(-20f, Vector3.Cross(Vector3.up, val8)) * val8;
							list2.Add(new Pose
							{
								Pos = val6,
								Rot = Quaternion.LookRotation(val8, Vector3.up),
								Wall = true
							});
						}
					}
				}
			}
		}
		list2.Sort((Pose x, Pose y) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.Distance(head, x.Pos).CompareTo(Vector3.Distance(head, y.Pos));
		});
		for (int num2 = 0; num2 < Mathf.Min(12, list2.Count); num2++)
		{
			list.Add(list2[num2]);
		}
		return list;
	}

	private LyricLine SampleLine()
	{
		Lyrics currentLyrics = P.Player.CurrentLyrics;
		if (currentLyrics != null && currentLyrics.Lines.Count > 3)
		{
			return currentLyrics.Lines[3];
		}
		return new LyricLine
		{
			TimeMs = 0L,
			EndMs = 3000L,
			Text = "我抬头仰望 山顶的星光",
			Translation = "I look up to the starlight on the summit"
		};
	}

	private IEnumerator Benchmark()
	{
		P.Director.Show = false;
		List<Pose> list = FindPoses();
		int count = list.FindAll((Pose x) => x.Wall).Count;
		Log("poses: " + (list.Count - count) + " open, " + count + " facing rock");
		Check(count >= 3, "found rock walls to test against (" + count + ")");
		LyricLine line = SampleLine();
		GameObject val = new GameObject("PM probe");
		LyricText lyricText = val.AddComponent<LyricText>();
		lyricText.Setup(line, P.Director.Style);
		lyricText.BuildAll();
		Vector2 size = lyricText.LocalSize;
		float lh = lyricText.LocalLineHeight;
		Object.Destroy((Object)val);
		Random rng = new Random(1234);
		LyricPlacer placer = P.Director.Placer;
		int[] oursHidden = new int[2];
		int[] oursRock = new int[2];
		int[] oursCross = new int[2];
		int[] oursN = new int[2];
		int[] oursSurface = new int[2];
		int[] oursInvalid = new int[2];
		int[] baseHidden = new int[2];
		int[] baseRock = new int[2];
		int[] baseCross = new int[2];
		int[] baseN = new int[2];
		int[] oursTouch = new int[2];
		int[] oursHud = new int[2];
		int[] baseTouch = new int[2];
		int[] baseHud = new int[2];
		int shotWall = 0;
		int shotOpen = 0;
		foreach (Pose pose in list)
		{
			int k = (pose.Wall ? 1 : 0);
			P.World.ClimbingOverride = pose.Wall;
			CamHold.Set(pose.Pos, pose.Rot, 70f);
			yield return null;
			yield return null;
			yield return null;
			Camera cam = P.World.Camera;
			for (int num = 0; num < 3; num++)
			{
				placer.Others.Clear();
				placer.FlowTarget = null;
				Placement placement = placer.Solve(size, lh);
				oursN[k]++;
				if (!placement.Valid)
				{
					oursInvalid[k]++;
					continue;
				}
				Vector2 val2 = size * (placement.WorldLineHeight / lh) * 0.5f;
				Evaluation evaluation = placer.Evaluate(placement.Position, placement.Rotation, val2);
				bool flag = Physics.CheckBox(placement.Position, new Vector3(val2.x, val2.y, 0.02f), placement.Rotation, P.World.ObstacleMask, (QueryTriggerInteraction)1);
				if (evaluation.Occlusion >= 0.34f)
				{
					oursHidden[k]++;
				}
				if (flag)
				{
					oursRock[k]++;
				}
				if (evaluation.Crosshair > 0.3f)
				{
					oursCross[k]++;
				}
				if (placement.Surface)
				{
					oursSurface[k]++;
				}
				if (placer.TouchesCrosshair(evaluation.Viewport, pose.Wall))
				{
					oursTouch[k]++;
				}
				if (placer.AvoidOverlap(evaluation.Viewport) > 0.15f)
				{
					oursHud[k]++;
				}
				if (num == 0)
				{
					Log((pose.Wall ? "wall " : "open ") + "pose: " + placement.Why + " | occ " + evaluation.Occlusion.ToString("0.00") + " cross " + evaluation.Crosshair.ToString("0.00") + " d " + placement.Distance.ToString("0.0"));
				}
			}
			for (int num2 = 0; num2 < 5; num2++)
			{
				LyricPlacer.BaselineSpot(cam, rng, out var pos, out var rot);
				float num3 = 0.5076923f / lh;
				Vector2 val3 = size * num3 * 0.5f;
				Evaluation evaluation2 = placer.Evaluate(pos, rot, val3);
				bool flag2 = Physics.CheckBox(pos, new Vector3(val3.x, val3.y, 0.02f), rot, P.World.ObstacleMask, (QueryTriggerInteraction)1);
				baseN[k]++;
				if (evaluation2.Occlusion >= 0.34f)
				{
					baseHidden[k]++;
				}
				if (flag2)
				{
					baseRock[k]++;
				}
				if (evaluation2.Crosshair > 0.3f)
				{
					baseCross[k]++;
				}
				if (!evaluation2.Behind && placer.TouchesCrosshair(evaluation2.Viewport, pose.Wall))
				{
					baseTouch[k]++;
				}
				if (!evaluation2.Behind && placer.AvoidOverlap(evaluation2.Viewport) > 0.15f)
				{
					baseHud[k]++;
				}
			}
			if ((pose.Wall && shotWall < 4) || (!pose.Wall && shotOpen < 2))
			{
				string name = (pose.Wall ? ("wall" + shotWall++) : ("open" + shotOpen++));
				placer.Others.Clear();
				placer.FlowTarget = null;
				Placement placement2 = placer.Solve(size, lh);
				if (placement2.Valid)
				{
					LyricText txt = Show(line, placement2.Position, placement2.Rotation, placement2.WorldLineHeight / lh, lh);
					yield return Shot(name + "_ours");
					Object.Destroy((Object)(object)((Component)txt).gameObject);
				}
				LyricPlacer.BaselineSpot(cam, new Random(7), out var pos2, out var _);
				GameObject ov = OverlayText(cam, line.Text, pos2, 0.5076923f);
				yield return Shot(name + "_reference");
				if ((Object)(object)ov != (Object)null)
				{
					Object.Destroy((Object)(object)ov);
				}
				yield return null;
			}
		}
		for (int num4 = 0; num4 < 2; num4++)
		{
			string text = ((num4 == 1) ? "facing rock" : "open ground");
			Log("RESULT " + text + ": ours hidden " + Pct(oursHidden[num4], oursN[num4]) + ", in rock " + Pct(oursRock[num4], oursN[num4]) + ", on crosshair " + Pct(oursCross[num4], oursN[num4]) + ", on surface " + Pct(oursSurface[num4], oursN[num4]) + ", no spot " + Pct(oursInvalid[num4], oursN[num4]) + ", touches aim zone " + Pct(oursTouch[num4], oursN[num4]) + ", on HUD " + Pct(oursHud[num4], oursN[num4]) + " | reference hidden " + Pct(baseHidden[num4], baseN[num4]) + ", in rock " + Pct(baseRock[num4], baseN[num4]) + ", on crosshair " + Pct(baseCross[num4], baseN[num4]) + ", touches aim zone " + Pct(baseTouch[num4], baseN[num4]) + ", on HUD " + Pct(baseHud[num4], baseN[num4]));
			if (oursN[num4] != 0)
			{
				Check(oursHidden[num4] <= oursN[num4] / 10, text + ": lines hidden by terrain ≤ 10% (" + Pct(oursHidden[num4], oursN[num4]) + ")");
				Check(oursRock[num4] == 0, text + ": no line inside rock (" + Pct(oursRock[num4], oursN[num4]) + ")");
				Check(oursCross[num4] <= oursN[num4] / 10, text + ": lines on the crosshair zone ≤ 10% (" + Pct(oursCross[num4], oursN[num4]) + ")");
				Check(oursTouch[num4] <= oursN[num4] / 10, text + ": lines touching the aim zone ≤ 10% (" + Pct(oursTouch[num4], oursN[num4]) + ")");
				Check(oursHud[num4] <= oursN[num4] / 10, text + ": lines over HUD ≤ 10% (" + Pct(oursHud[num4], oursN[num4]) + ")");
			}
		}
		P.World.ClimbingOverride = null;
		CamHold.Release();
		P.Director.Show = true;
	}

	private IEnumerator DepthModes()
	{
		List<Pose> list = FindPoses().FindAll((Pose x) => x.Wall);
		if (list.Count == 0)
		{
			Log("skip: no wall");
			yield break;
		}
		_ = P.World.Camera;
		RaycastHit val = default;
		Vector3 fwd = Vector3.forward;
		bool flag = false;
		foreach (Pose item in list)
		{
			Vector3 val2 = item.Pos - item.Rot * Vector3.forward * 5.2f;
			if (Physics.CheckSphere(val2, 0.4f, P.World.ObstacleMask))
			{
				continue;
			}
			fwd = item.Rot * Vector3.forward;
			if (!Physics.Raycast(val2, fwd, out val, 12f, P.World.ObstacleMask))
			{
				continue;
			}
			float num = P.Director.Placer.LineHeightAt(val.distance) * 5f;
			bool flag2 = true;
			Vector3 val3 = item.Rot * Vector3.right;
			Vector3 val4 = item.Rot * Vector3.up;
			Vector3[] array = new Vector3[8]
			{
				val3,
				-val3,
				val4,
				-val4,
				(val3 + val4) * 0.7f,
				(val3 - val4) * 0.7f,
				(-val3 + val4) * 0.7f,
				(-val3 - val4) * 0.7f
			};
			foreach (Vector3 val5 in array)
			{
				Vector3 val6 = val.point + fwd * 1.2f + val5 * num - val2;
				Vector3 normalized = val6.normalized;
				val6 = val.point - val2;
				if (!Physics.Raycast(val2, normalized, val6.magnitude + 1f, P.World.ObstacleMask))
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				P.World.ClimbingOverride = true;
				CamHold.Set(val2, item.Rot, 70f);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Log("skip: no rock face wide enough");
			yield break;
		}
		yield return null;
		yield return null;
		yield return null;
		Camera camera = P.World.Camera;
		if (!Physics.Raycast(((Component)camera).transform.position, fwd, out val, 12f, P.World.ObstacleMask))
		{
			Log("skip: no rock ahead");
			yield break;
		}
		LyricLine line = new LyricLine
		{
			TimeMs = 0L,
			EndMs = 1000L,
			Text = "深度"
		};
		Plugin.EnsureFont();
		LyricText.PrepareMaterials(P.Director.Style);
		Vector3 pos = ((Component)camera).transform.position + fwd * (val.distance * 0.5f);
		Vector3 behind = val.point + fwd * 1.2f;
		float visible = 0f;
		float hidden = 0f;
		float onTop = 0f;
		yield return ((MonoBehaviour)this).StartCoroutine(Measure(line, pos, ghostOn: false, (float v) =>
		{
			visible = v;
		}));
		yield return ((MonoBehaviour)this).StartCoroutine(Measure(line, behind, ghostOn: false, (float v) =>
		{
			hidden = v;
		}, "depth_behind_rock"));
		LyricText.SetOverlay(on: true);
		yield return ((MonoBehaviour)this).StartCoroutine(Measure(line, behind, ghostOn: false, (float v) =>
		{
			onTop = v;
		}));
		LyricText.SetOverlay(on: false);
		Log("depth: line in front diff " + visible.ToString("0.0000") + ", behind rock " + hidden.ToString("0.0000") + ", behind rock always-on-top " + onTop.ToString("0.0000") + ", overlay shader " + (((Object)(object)LyricText.OverlayShader != (Object)null) ? ((Object)LyricText.OverlayShader).name : "none"));
		Check(visible > 0.02f, "depth test measurement sees the line in front of the rock");
		float noise = 0f;
		yield return ((MonoBehaviour)this).StartCoroutine(Noise(behind, 1.5f, (float v) =>
		{
			noise = v;
		}));
		Log("depth: scene noise there " + noise.ToString("0.0000"));
		Check(hidden < Mathf.Max(visible * 0.15f, noise * 1.6f + 0.004f), "a line behind rock is hidden by it (no drawing through terrain): " + hidden.ToString("0.0000") + " vs noise " + noise.ToString("0.0000"));
		LyricText.MaterialDepthWorks = onTop > visible * 0.5f;
		Log("material depth setting " + (LyricText.MaterialDepthWorks ? "works" : "has no effect") + "; see-through ghost " + (LyricText.GhostAvailable ? "available" : "off (hidden lines move instead)"));
		P.World.ClimbingOverride = null;
		CamHold.Release();
	}

	private IEnumerator Measure(LyricLine line, Vector3 pos, bool ghostOn, Action<float> result, string save = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Camera cam = P.World.Camera;
		float d = Vector3.Distance(((Component)cam).transform.position, pos);
		float worldH = P.Director.Placer.LineHeightAt(d) * 1.5f;
		Color32[] before = null;
		Color32[] after = null;
		yield return ((MonoBehaviour)this).StartCoroutine(Grab((Color32[] r) =>
		{
			before = r;
		}));
		yield return ((MonoBehaviour)this).StartCoroutine(GrabWith(line, pos, ghostOn, (Color32[] r) =>
		{
			after = r;
		}));
		Vector3 val = cam.WorldToViewportPoint(pos);
		float num = worldH / (2f * d * Mathf.Tan(cam.fieldOfView * 0.5f * ((float)Math.PI / 180f)));
		result(DiffIn(vp: new Rect(val.x - num * 1.6f, val.y - num * 0.8f, num * 3.2f, num * 1.6f), a: before, b: after));
		if (save != null && after != null)
		{
			Texture2D val2 = new Texture2D(Screen.width, Screen.height, (TextureFormat)4, false);
			val2.SetPixels32(after);
			val2.Apply();
			File.WriteAllBytes(Path.Combine(OutDir, save + ".png"), ImageConversion.EncodeToPNG(val2));
			Object.Destroy((Object)(object)val2);
		}
	}

	private IEnumerator Noise(Vector3 pos, float lineHeights, Action<float> result)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Camera cam = P.World.Camera;
		float d = Vector3.Distance(((Component)cam).transform.position, pos);
		Color32[] a = null;
		Color32[] b = null;
		yield return ((MonoBehaviour)this).StartCoroutine(Grab((Color32[] r) =>
		{
			a = r;
		}));
		for (int i = 0; i < 11; i++)
		{
			yield return null;
		}
		yield return ((MonoBehaviour)this).StartCoroutine(Grab((Color32[] r) =>
		{
			b = r;
		}));
		Vector3 val = cam.WorldToViewportPoint(pos);
		float num = P.Director.Placer.LineHeightAt(d) * lineHeights / (2f * d * Mathf.Tan(cam.fieldOfView * 0.5f * ((float)Math.PI / 180f)));
		result(DiffIn(a, b, new Rect(val.x - num * 1.6f, val.y - num * 0.8f, num * 3.2f, num * 1.6f)));
	}

	private static float DiffIn(Color32[] a, Color32[] b, Rect vp)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return -1f;
		}
		int width = Screen.width;
		int height = Screen.height;
		int num = Mathf.Clamp((int)(vp.xMin * (float)width), 0, width - 1);
		int num2 = Mathf.Clamp((int)(vp.xMax * (float)width), 0, width - 1);
		int num3 = Mathf.Clamp((int)(vp.yMin * (float)height), 0, height - 1);
		int num4 = Mathf.Clamp((int)(vp.yMax * (float)height), 0, height - 1);
		long num5 = 0L;
		int num6 = 0;
		for (int i = num3; i <= num4; i++)
		{
			for (int j = num; j <= num2; j++)
			{
				int num7 = i * width + j;
				num5 += Math.Abs(a[num7].r - b[num7].r) + Math.Abs(a[num7].g - b[num7].g) + Math.Abs(a[num7].b - b[num7].b);
				num6++;
			}
		}
		if (num6 != 0)
		{
			return (float)num5 / ((float)num6 * 3f * 255f);
		}
		return 0f;
	}

	private IEnumerator GrabWith(LyricLine line, Vector3 pos, bool ghostOn, Action<Color32[]> into)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Camera camera = P.World.Camera;
		float d = Vector3.Distance(((Component)camera).transform.position, pos);
		GameObject go = new GameObject("PM depth probe");
		LyricText t = go.AddComponent<LyricText>();
		t.Setup(line, P.Director.Style);
		t.BuildAll();
		go.transform.SetPositionAndRotation(pos, ((Component)camera).transform.rotation);
		go.transform.localScale = Vector3.one * (P.Director.Placer.LineHeightAt(d) * 1.5f / t.LocalLineHeight);
		t.FadeAlpha = 1f;
		t.ShowGhost = ghostOn;
		for (int i = 0; i < 10; i++)
		{
			t.Animate(5000L);
			yield return null;
		}
		yield return ((MonoBehaviour)this).StartCoroutine(Grab(into));
		Object.Destroy((Object)(object)go);
	}

	private IEnumerator Grab(Action<Color32[]> into)
	{
		yield return (object)new WaitForEndOfFrame();
		Texture2D val = ScreenCapture.CaptureScreenshotAsTexture();
		into(val.GetPixels32());
		Object.Destroy((Object)(object)val);
	}

	private static float Diff(Color32[] a, Color32[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return -1f;
		}
		int width = Screen.width;
		int height = Screen.height;
		long num = 0L;
		int num2 = 0;
		for (int i = height / 3; i < height * 2 / 3; i += 2)
		{
			for (int j = width / 4; j < width * 3 / 4; j += 2)
			{
				int num3 = i * width + j;
				num += Math.Abs(a[num3].r - b[num3].r) + Math.Abs(a[num3].g - b[num3].g) + Math.Abs(a[num3].b - b[num3].b);
				num2++;
			}
		}
		if (num2 != 0)
		{
			return (float)num / ((float)num2 * 3f * 255f);
		}
		return 0f;
	}

	private GameObject OverlayText(Camera cam, string text, Vector3 world, float worldLineHeight)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = cam.WorldToScreenPoint(world);
		if (val.z <= 0f)
		{
			return null;
		}
		GameObject val2 = new GameObject("PM reference overlay", new Type[1] { typeof(RectTransform) });
		Canvas val3 = val2.AddComponent<Canvas>();
		val3.renderMode = (RenderMode)0;
		val3.sortingOrder = 50;
		GameObject val4 = new GameObject("Text", new Type[1] { typeof(RectTransform) });
		val4.transform.SetParent(val2.transform, false);
		TextMeshProUGUI val5 = val4.AddComponent<TextMeshProUGUI>();
		((TMP_Text)val5).font = LyricText.Font;
		((TMP_Text)val5).text = text;
		((TMP_Text)val5).alignment = (TextAlignmentOptions)514;
		((TMP_Text)val5).textWrappingMode = (TextWrappingModes)0;
		((Graphic)val5).color = P.Director.Style.Color;
		float num = (((TMP_Text)val5).fontSize = worldLineHeight / (2f * val.z * Mathf.Tan(cam.fieldOfView * 0.5f * ((float)Math.PI / 180f))) * (float)Screen.height);
		RectTransform val6 = (RectTransform)val4.transform;
		Vector2 anchorMin = (val6.anchorMax = Vector2.zero);
		val6.anchorMin = anchorMin;
		val6.pivot = new Vector2(0.5f, 0.5f);
		val6.sizeDelta = new Vector2(2000f, num * 2f);
		((Transform)val6).position = new Vector3(val.x, val.y, 0f);
		return val2;
	}

	private static string Pct(int a, int n)
	{
		if (n != 0)
		{
			return Mathf.RoundToInt(100f * (float)a / (float)n) + "% (" + a + "/" + n + ")";
		}
		return "-";
	}

	private LyricText Show(LyricLine line, Vector3 pos, Quaternion rot, float scale, float lh)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("PM shot");
		LyricText lyricText = val.AddComponent<LyricText>();
		lyricText.Setup(line, P.Director.Style);
		lyricText.BuildAll();
		val.transform.SetPositionAndRotation(pos, rot);
		val.transform.localScale = Vector3.one * scale;
		lyricText.FadeAlpha = 1f;
		lyricText.Animate(line.TimeMs + (line.EndMs - line.TimeMs) * 2 / 3);
		return lyricText;
	}

	private IEnumerator LiveWalls()
	{
		Lyrics ly = P.Player.CurrentLyrics;
		if (ly == null || P.Player.State != PlayState.Playing)
		{
			Log("skip: nothing playing");
			yield break;
		}
		List<Pose> list = FindPoses().FindAll((Pose x) => x.Wall);
		int n = 0;
		foreach (Pose item in list)
		{
			if (n >= 3)
			{
				break;
			}
			P.World.ClimbingOverride = true;
			CamHold.Set(item.Pos, item.Rot, 70f);
			LyricLine lyricLine = ly.Lines[Mathf.Min(4 + n * 2, ly.Lines.Count - 1)];
			P.Player.Seek(lyricLine.TimeMs - 200);
			yield return (object)new WaitForSecondsRealtime(1.6f);
			LyricDirector.Live active = P.Director.Active;
			Check(active != null && active.Index >= 0, "live wall " + n + ": line placed (" + P.Director.LastPlacement.Why + ")");
			if (active != null)
			{
				Check(active.Eval.Occlusion < 0.34f && active.Eval.Crosshair <= 0.3f, "live wall " + n + ": readable (occ " + active.Eval.Occlusion.ToString("0.00") + ", crosshair " + active.Eval.Crosshair.ToString("0.00") + ")");
			}
			yield return Shot("live_wall" + n);
			n++;
		}
		P.World.ClimbingOverride = null;
		CamHold.Release();
	}

	private IEnumerator Relocation()
	{
		Lyrics ly = P.Player.CurrentLyrics;
		if (ly == null || P.Player.State != PlayState.Playing)
		{
			Log("skip: nothing playing");
			yield break;
		}
		List<Pose> list = FindPoses();
		Pose open = list[0];
		Pose wall = list.Find((Pose x) => x.Wall);
		if (!wall.Wall)
		{
			Log("skip: no wall");
			yield break;
		}
		Plugin.FollowView.Value = true;
		int li = 0;
		for (int num = 0; num < ly.Lines.Count; num++)
		{
			if (ly.Lines[num].EndMs - ly.Lines[num].TimeMs > ly.Lines[li].EndMs - ly.Lines[li].TimeMs)
			{
				li = num;
			}
		}
		CamHold.Set(open.Pos, open.Rot, 70f);
		P.Player.Seek(ly.Lines[li].TimeMs - 100);
		yield return (object)new WaitForSecondsRealtime(0.8f);
		int before = P.Director.Moves + P.Director.CrossFades;
		P.World.ClimbingOverride = true;
		CamHold.Set(wall.Pos, wall.Rot, 70f);
		yield return (object)new WaitForSecondsRealtime(1.6f);
		int num2 = P.Director.Moves + P.Director.CrossFades;
		LyricDirector.Live active = P.Director.Active;
		Check(active != null && active.Eval.OnScreen > 0.6f && active.Eval.Occlusion < 0.4f, "follow view on: after a turn the line is in view and not hidden (" + (num2 - before) + " moves, on screen " + ((active != null) ? (active.Eval.OnScreen.ToString("0.00") + ", hidden " + active.Eval.Occlusion.ToString("0.00")) : "-") + ")");
		yield return Shot("relocated");
		Plugin.FollowView.Value = false;
		CamHold.Set(open.Pos, open.Rot, 70f);
		P.World.ClimbingOverride = false;
		P.Player.Seek(ly.Lines[li].TimeMs - 100);
		yield return (object)new WaitForSecondsRealtime(1f);
		LyricDirector.Live fixedLine = P.Director.Active;
		if (fixedLine != null && fixedLine.Index >= 0)
		{
			Vector3 was = fixedLine.Pos;
			int movesBefore = P.Director.Moves + P.Director.CrossFades;
			CamHold.Set(open.Pos + open.Rot * Vector3.forward * 3f, open.Rot * Quaternion.Euler(0f, 60f, 0f), 70f);
			yield return (object)new WaitForSecondsRealtime(1.2f);
			Check(P.Director.Active == fixedLine && Vector3.Distance(fixedLine.Pos, was) < 0.01f && P.Director.Moves + P.Director.CrossFades == movesBefore, "follow view off: a line stays where it appeared when you walk on and turn");
		}
		P.World.ClimbingOverride = null;
	}

	private IEnumerator Look()
	{
		Character localCharacter = Character.localCharacter;
		Vector3 eye = localCharacter.Head + Vector3.up * 0.3f;
		Quaternion look = Quaternion.Euler(-4f, 30f, 0f);
		CamHold.Set(eye, look, 70f);
		P.World.ClimbingOverride = false;
		yield return null;
		yield return null;
		Camera cam = P.World.Camera;
		Log("lyric line height on screen: " + Mathf.RoundToInt(P.Director.Placer.S.LineAngle / cam.fieldOfView * (float)Screen.height) + " px of " + Screen.height + " (" + P.Director.Placer.S.LineAngle + " deg, fov " + cam.fieldOfView + ")");
		LyricLine line = new LyricLine
		{
			TimeMs = 0L,
			EndMs = 3000L,
			Text = "我抬头仰望 山顶的星光",
			Translation = "I look up to the starlight on the summit"
		};
		Vector3 pos = eye + look * Vector3.forward * 4f + Vector3.up * 0.35f;
		P.Director.Show = false;
		Plugin.EnsureFont();
		LyricText.PrepareMaterials(P.Director.Style);
		GameObject go = new GameObject("IM look");
		LyricText t = go.AddComponent<LyricText>();
		t.Setup(line, P.Director.Style);
		t.BuildAll();
		go.transform.SetPositionAndRotation(pos, ((Component)cam).transform.rotation);
		go.transform.localScale = Vector3.one * (P.Director.Placer.LineHeightAt(4f) / t.LocalLineHeight);
		t.FadeAlpha = 1f;
		for (int i = 0; i < 10; i++)
		{
			t.Animate(2000L);
			yield return null;
		}
		yield return Shot("look_volume");
		for (int i = 0; i < 5; i++)
		{
			t.Animate(1100L);
			yield return null;
		}
		yield return Shot("look_karaoke");
		string activeWas = Plugin.ActiveStyle.Value;
		StylePreset[] all = StylePresets.All;
		foreach (StylePreset preset in all)
		{
			if (preset.Id == "@default")
			{
				continue;
			}
			P.SelectStyle(preset.Id);
			bool okLook = true;
			GameObject lgo = null;
			try
			{
				lgo = new GameObject("IM look " + preset.Id);
				LyricText lyricText = lgo.AddComponent<LyricText>();
				lyricText.Setup(line, P.Director.Style);
				lyricText.BuildAll();
				lgo.transform.SetPositionAndRotation(pos, ((Component)cam).transform.rotation);
				lgo.transform.localScale = Vector3.one * (P.Director.Placer.LineHeightAt(4f) / lyricText.LocalLineHeight);
				lyricText.FadeAlpha = 1f;
				go.SetActive(false);
			}
			catch (Exception ex)
			{
				okLook = false;
				Log("look " + preset.Id + ": " + ex);
			}
			LyricText cur = (((Object)(object)lgo != (Object)null) ? lgo.GetComponent<LyricText>() : null);
			for (int j = 0; (j < 24) & okLook; j++)
			{
				if (!((Object)(object)cur != (Object)null))
				{
					break;
				}
				try
				{
					cur.Animate(1100 + j * 10);
				}
				catch (Exception ex2)
				{
					okLook = false;
					Log("look " + preset.Id + " animate: " + ex2);
				}
				yield return null;
			}
			if ((Object)(object)cur != (Object)null)
			{
				Log("look " + preset.Id + ": " + cur.Describe());
			}
			Check(okLook && (Object)(object)cur != (Object)null && cur.Revealed >= 0f, "style " + preset.Id + ": a half-sung line is drawn (font " + (((Object)(object)LyricText.Font != (Object)null) ? ((Object)LyricText.Font).name : "none") + ")");
			yield return Shot("look_" + preset.Id.TrimStart('@'));
			if ((Object)(object)lgo != (Object)null)
			{
				Object.Destroy((Object)(object)lgo);
			}
			go.SetActive(true);
		}
		P.SelectStyle(activeWas);
		StylePreset stylePreset = StylePresets.Find("@gold");
		P.SelectStyle(stylePreset.Id);
		P.Panel.CopyShareCode();
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		GUIUtility.systemCopyBuffer = "来试试这个 " + systemCopyBuffer + "\n好看吗";
		int count = P.Styles.User.Count;
		StyleProfile styleProfile = P.Panel.PasteStyle();
		Check(styleProfile != null && styleProfile.SameLook(stylePreset.Profile) && P.Styles.User.Count == count + 1 && P.CurrentStyle() == styleProfile, "style: copy a share code, paste it back, get the same look (" + systemCopyBuffer.Length + " chars)");
		if (styleProfile != null)
		{
			P.Styles.Remove(styleProfile);
		}
		P.SelectStyle(activeWas);
		Check(P.CurrentStyleId() == activeWas || !activeWas.StartsWith("@"), "style: back to the style in use (" + P.CurrentStyleId() + ")");
		Vector3 right = ((Component)cam).transform.right;
		float s0 = Time.realtimeSinceStartup;
		float maxScatter = 0f;
		while (Time.realtimeSinceStartup - s0 < 1.2f)
		{
			float num = (Time.realtimeSinceStartup - s0) / 1.2f;
			Vector3 val = pos + right * Mathf.Lerp(-2.2f, 2.2f, num) + Vector3.down * 0.2f;
			PeakWorld.TestBodies.Clear();
			PeakWorld.TestBodies.Add(new LyricText.Capsule
			{
				A = val + Vector3.down * 0.9f,
				B = val + Vector3.up * 0.7f,
				R = 0.4f
			});
			t.Animate(2000L);
			maxScatter = Mathf.Max(maxScatter, t.Scatter);
			if (Mathf.Abs(num - 0.55f) < 0.02f)
			{
				yield return Shot("smoke_passing");
			}
			yield return null;
		}
		yield return Shot("smoke_after_pass");
		PeakWorld.TestBodies.Clear();
		Check(maxScatter > 0.35f, "walking through scatters the line (peak " + maxScatter.ToString("0.00") + ")");
		float s1 = Time.realtimeSinceStartup;
		bool midShot = false;
		while (Time.realtimeSinceStartup - s1 < 2.4f)
		{
			t.Animate(2000L);
			if (!midShot && Time.realtimeSinceStartup - s1 > 0.8f)
			{
				midShot = true;
				yield return Shot("smoke_regathering");
			}
			yield return null;
		}
		Check(t.Scatter < 0.03f, "the line gathers back after the body leaves (" + t.Scatter.ToString("0.00") + ")");
		yield return Shot("smoke_regathered");
		Object.Destroy((Object)(object)go);
		Lyrics ly = P.Player.CurrentLyrics;
		if (ly != null && P.Player.State == PlayState.Playing)
		{
			P.Director.Show = true;
			bool[] array = new bool[2] { true, false };
			foreach (bool okLook in array)
			{
				Plugin.FaceYou.Value = okLook;
				CamHold.Set(eye, look, 70f);
				LyricLine lyricLine = ly.Lines[Mathf.Min(6, ly.Lines.Count - 1)];
				P.Player.Seek(lyricLine.TimeMs - 100);
				yield return (object)new WaitForSecondsRealtime(0.8f);
				LyricDirector.Live a = P.Director.Active;
				if (a == null || a.P.Surface)
				{
					Log("skip facing check (" + ((a == null) ? "no line" : "surface line") + ")");
					continue;
				}
				Quaternion before = ((Component)a.Text).transform.rotation;
				CamHold.Set(eye, look * Quaternion.Euler(0f, 18f, 0f), 70f);
				yield return (object)new WaitForSecondsRealtime(0.3f);
				float num2 = Quaternion.Angle(before, ((Component)a.Text).transform.rotation);
				Check(okLook ? (num2 > 10f) : (num2 < 1f), "always face you " + (okLook ? "on" : "off") + ": line turned " + num2.ToString("0.0") + " deg when the view turned 18");
			}
			Plugin.FaceYou.Value = true;
		}
		CamHold.Release();
		P.World.ClimbingOverride = null;
	}

	private IEnumerator ListenPage()
	{
		((Behaviour)P.System).enabled = false;
		P.Panel.Show(open: true);
		P.Panel.SetTab(2);
		P.Panel.SetSource("");
		Check(!P.System.Enabled, "listen: not listening while a music source is picked");
		P.Panel.SetSource("listen");
		Check(P.System.Enabled == Plugin.FollowSystem.Value, "listen: listening once Listen is picked");
		bool flag = PlayerPanel.ParseSecs("+1.5", out var ms);
		bool flag2 = PlayerPanel.ParseSecs("－0.3秒", out var ms2);
		bool flag3 = PlayerPanel.ParseSecs("abc", out var _);
		Check(((flag && ms == 1500) & flag2) && ms2 == -300 && !flag3, "listen: typed offsets are read (" + ms + ", " + ms2 + ")");
		Check(Plugin.DefaultAppOffset("Apple Music") == 1000 && Plugin.DefaultAppOffset("QQ音乐") == 0, "listen: Apple Music starts 1 s early, others not");
		P.Player.Follow("AppleInc.AppleMusicWin_nzyj5cx40ttqa!App", new Track
		{
			Name = "晴天",
			Artists = "周杰伦",
			DurationMs = 269000L
		});
		P.Player.FollowState(playing: true, 30000L, force: true);
		float t0 = Time.realtimeSinceStartup;
		while (P.Player.FollowSearching && Time.realtimeSinceStartup - t0 < 15f)
		{
			yield return null;
		}
		P.Panel.SetTab(2);
		yield return (object)new WaitForSecondsRealtime(1f);
		yield return Shot("panel_listen_offsets");
		P.Player.StopFollowing();
		P.Panel.SetSource("");
		P.Panel.Show(open: false);
	}

	private IEnumerator Following()
	{
		((Behaviour)P.System).enabled = false;
		yield return null;
		P.Player.Stop();
		CamHold.Release();
		P.World.ClimbingOverride = null;
		P.Director.Show = true;
		Check(File.Exists(P.System.BridgePath), "bridge program installed next to the plugin");
		P.Player.Follow("AppleInc.AppleMusicWin_nzyj5cx40ttqa!App", new Track
		{
			Name = "晴天",
			Artists = "周杰伦",
			DurationMs = 269000L
		});
		P.System.RefreshOffset();
		P.Player.FollowState(playing: true, 30000L, force: true);
		Check(P.Player.Following && P.Player.State == PlayState.Playing && SystemPlayer.AppName(P.Player.FollowApp) == "Apple Music", "following: state taken from the app (" + SystemPlayer.AppName(P.Player.FollowApp) + ")");
		long a = P.Player.PositionMs;
		float ta = Time.unscaledTime;
		yield return (object)new WaitForSecondsRealtime(2f);
		long positionMs = P.Player.PositionMs;
		long num = (long)((Time.unscaledTime - ta) * 1000f);
		Check(Math.Abs(positionMs - a - num) < 300, "following: our clock runs between the app's reports (" + (positionMs - a) + " ms in " + num + " ms)");
		P.Player.FollowState(playing: true, positionMs - P.Player.FollowAppOffsetMs - P.Player.FollowOffsetMs + 300, force: false);
		Check(Math.Abs(P.Player.PositionMs - positionMs) < 200, "following: a small disagreement does not move the lyrics");
		float t0 = Time.realtimeSinceStartup;
		while (P.Player.CurrentLyrics == null && P.Player.Message.Length == 0 && Time.realtimeSinceStartup - t0 < 25f)
		{
			yield return null;
		}
		Lyrics currentLyrics = P.Player.CurrentLyrics;
		Check(currentLyrics != null && currentLyrics.Lines.Count > 5, "following: lyrics matched by title / artist / length (" + ((currentLyrics == null) ? ("none: " + P.Player.Message) : (currentLyrics.Lines.Count + " lines, " + P.Player.LyricsSource)) + ")");
		if (currentLyrics != null)
		{
			LyricLine lyricLine = currentLyrics.Lines[Mathf.Min(6, currentLyrics.Lines.Count - 1)];
			P.Player.FollowState(playing: true, lyricLine.TimeMs + 400, force: false);
			yield return (object)new WaitForSecondsRealtime(1.5f);
			Check(P.Director.Active != null && P.Director.Active.Index >= 0, "following: the line being sung is shown");
			yield return Shot("following_lyrics");
			string styleWas = Plugin.ActiveStyle.Value;
			StyleProfile testLook = new StyleProfile
			{
				Name = "IM self test",
				Theme = ColorTheme.Neon,
				Fill = SungFill.Rainbow,
				Font = LyricFont.KaiTi,
				Intro = LyricIntro.Zoom,
				Outline = 0.12f,
				LongNote = LongNote.Both
			};
			P.Styles.Add(testLook);
			P.SelectStyle(testLook.Name);
			Plugin.Script.Value = ChineseScript.Traditional;
			int was = ((P.Director.Active != null) ? P.Director.Active.Index : (-1));
			float w0 = Time.realtimeSinceStartup;
			while ((P.Director.Active == null || P.Director.Active.Index == was || P.Director.Active.Index < 0) && Time.realtimeSinceStartup - w0 < 15f)
			{
				yield return null;
			}
			was = ((P.Director.Active != null) ? P.Director.Active.Index : (-1));
			w0 = Time.realtimeSinceStartup;
			while ((P.Director.Active == null || P.Director.Active.Index == was || P.Director.Active.Index < 0) && Time.realtimeSinceStartup - w0 < 15f)
			{
				yield return null;
			}
			yield return (object)new WaitForSecondsRealtime(1.6f);
			Check((Object)(object)LyricText.Font != (Object)null && ((Object)LyricText.Font).name.Contains("KaiTi"), "style: system font in use (" + (((Object)(object)LyricText.Font != (Object)null) ? ((Object)LyricText.Font).name : "none") + "; " + Plugin.FontReport + ")");
			Check(P.Director.Active != null && (Object)(object)P.Director.Active.Text != (Object)null && P.Director.Active.Text.Revealed >= 0f, "style: a line is drawn in the new look");
			yield return Shot("look_neon_kaiti");
			P.Styles.Remove(testLook);
			P.SelectStyle(styleWas);
			Plugin.Script.Value = ChineseScript.Original;
			Check((Object)(object)LyricText.Font != (Object)null && !((Object)LyricText.Font).name.Contains("KaiTi"), "style: back to the game font");
			P.Player.FollowState(playing: false, P.Player.PositionMs, force: false);
			yield return (object)new WaitForSecondsRealtime(0.4f);
			long p1 = P.Player.PositionMs;
			yield return (object)new WaitForSecondsRealtime(0.6f);
			Check(P.Player.State == PlayState.Paused && P.Player.PositionMs == p1, "following: pausing the app pauses the lyrics");
			yield return (object)new WaitForSecondsRealtime(7.5f);
			P.Player.FollowState(playing: true, p1, force: false);
			yield return (object)new WaitForSecondsRealtime(8.5f);
			yield return Shot("card_slim");
		}
		P.Panel.Show(open: true);
		P.Panel.SetTab(4);
		yield return (object)new WaitForSecondsRealtime(0.6f);
		yield return Shot("panel_settings");
		P.Panel.SetTab(3);
		yield return (object)new WaitForSecondsRealtime(0.4f);
		yield return Shot("panel_following");
		P.Panel.SetTab(2);
		P.Panel.SetSource("listen");
		yield return (object)new WaitForSecondsRealtime(0.6f);
		Check(P.Panel.Tab == 5 && P.Panel.Source == "listen", "listen: following shows on the now-playing page");
		Check(P.Player.FollowHits.Count >= 1, "listen page: " + P.Player.FollowHits.Count + " lyric version(s) to choose from");
		yield return Shot("panel_listen");
		if (P.Player.FollowHits.Count > 1)
		{
			Lyrics currentLyrics2 = P.Player.CurrentLyrics;
			P.Player.NextFollowVersion();
			Check(P.Player.FollowPick == 1 && P.Player.CurrentLyrics != null && P.Player.CurrentLyrics != currentLyrics2, "listen page: the next lyric version is shown (" + P.Player.LyricsSource + ")");
		}
		P.Panel.SetSource("");
		P.Panel.Show(open: false);
		P.Player.StopFollowing();
		Check(!P.Player.Following && P.Player.Current == null, "following: stops cleanly");
	}

	private IEnumerator NewFeatures()
	{
		((Behaviour)P.System).enabled = false;
		CamHold.Release();
		P.World.ClimbingOverride = false;
		Character me = Character.localCharacter;
		Plugin.EnsureFont();
		LyricText.PrepareMaterials(P.Director.Style);
		P.Director.Show = false;
		Vector3 eye = me.Head + Vector3.up * 0.3f;
		CamHold.Set(eye, Quaternion.Euler(-4f, 30f, 0f), 70f);
		yield return null;
		yield return null;
		Camera cam = P.World.Camera;
		LyricLine rockLine = new LyricLine
		{
			TimeMs = 0L,
			EndMs = 3000L,
			Text = "贴在岩壁上的字"
		};
		Vector3 pos = ((Component)cam).transform.position + ((Component)cam).transform.forward * 3f;
		bool[] array = new bool[2] { false, true };
		GameObject go;
		LyricText t;
		float s0;
		foreach (bool solid in array)
		{
			go = new GameObject("IM solid");
			t = go.AddComponent<LyricText>();
			t.Setup(rockLine, P.Director.Style);
			t.BuildAll();
			t.Solid = solid;
			go.transform.SetPositionAndRotation(pos, ((Component)cam).transform.rotation);
			go.transform.localScale = Vector3.one * (P.Director.Placer.LineHeightAt(3f) / t.LocalLineHeight);
			t.FadeAlpha = 1f;
			float max = 0f;
			s0 = Time.realtimeSinceStartup;
			Vector3 right = ((Component)cam).transform.right;
			while (Time.realtimeSinceStartup - s0 < 1f)
			{
				Vector3 val = pos + right * Mathf.Lerp(-2f, 2f, Time.realtimeSinceStartup - s0);
				PeakWorld.TestBodies.Clear();
				PeakWorld.TestBodies.Add(new LyricText.Capsule
				{
					A = val + Vector3.down * 0.9f,
					B = val + Vector3.up * 0.7f,
					R = 0.4f
				});
				t.Animate(2000L);
				max = Mathf.Max(max, t.Scatter);
				yield return null;
			}
			PeakWorld.TestBodies.Clear();
			Check(solid ? (max < 0.01f) : (max > 0.3f), (solid ? "line on rock: does not scatter when you come close" : "floating line: still scatters") + " (peak " + max.ToString("0.00") + ")");
			Object.Destroy((Object)(object)go);
		}
		LyricLine line = new LyricLine
		{
			TimeMs = 0L,
			EndMs = 3000L,
			Text = "这是一句很长很长的歌词，转过来会不会卡进石头里"
		};
		go = new GameObject("IM face");
		t = go.AddComponent<LyricText>();
		t.Setup(line, P.Director.Style);
		t.BuildAll();
		s0 = 0.35f / t.LocalLineHeight;
		go.transform.localScale = Vector3.one * s0;
		Vector3 val2 = eye + Vector3.up * 9f;
		Quaternion placed = Quaternion.LookRotation(Vector3.forward);
		LyricDirector.Live live = new LyricDirector.Live
		{
			Text = t,
			Scale = s0,
			Pos = val2,
			P = new Placement
			{
				Valid = true,
				Position = val2,
				Rotation = placed
			}
		};
		Vector3 val3 = new Vector3(live.HalfWorld.x, live.HalfWorld.y, 0.2f);
		if (Physics.CheckBox(val2, val3, placed, P.World.ObstacleMask, (QueryTriggerInteraction)1))
		{
			Log("INFO skip open-air facing check: something above");
		}
		else
		{
			CamHold.Set(val2 - Vector3.right * 5f, Quaternion.LookRotation(Vector3.right), 70f);
			yield return null;
			yield return null;
			float num = Quaternion.Angle(placed, P.Director.FaceTurn(live, P.World.Camera));
			Check(num > 30f && num <= P.Director.MaxFaceTurn + 0.5f, "facing you turns at most " + P.Director.MaxFaceTurn + " deg (turned " + num.ToString("0.0") + " for a 90 deg view)");
		}
		bool flag = false;
		int i = P.World.ObstacleMask;
		RaycastHit val5 = default;
		Vector3 val6;
		for (int yaw = 0; yaw < 360; yaw += 15)
		{
			if (flag)
			{
				break;
			}
			Vector3 val4 = Quaternion.Euler(0f, (float)yaw, 0f) * Vector3.forward;
			if (!Physics.Raycast(me.Head, val4, out val5, 9f, i, (QueryTriggerInteraction)1) || val5.distance < 1.5f || Mathf.Abs(val5.normal.y) > 0.35f)
			{
				continue;
			}
			val6 = new Vector3(val5.normal.x, 0f, val5.normal.z);
			Vector3 normalized = val6.normalized;
			Quaternion flat = Quaternion.LookRotation(-normalized, Vector3.up);
			Vector3 right = val5.point + normalized * 0.5f;
			live = new LyricDirector.Live
			{
				Text = t,
				Scale = s0,
				Pos = right,
				P = new Placement
				{
					Valid = true,
					Position = right,
					Rotation = flat
				}
			};
			Vector3 box = new Vector3(live.HalfWorld.x * 1.02f, live.HalfWorld.y * 1.02f, 0.06f);
			if (!Physics.CheckBox(right, box, flat, i, (QueryTriggerInteraction)1))
			{
				val6 = Vector3.Cross(Vector3.up, normalized);
				Vector3 normalized2 = val6.normalized;
				Quaternion val7 = Quaternion.RotateTowards(flat, Quaternion.LookRotation(-normalized2, Vector3.up), P.Director.MaxFaceTurn);
				bool solid = Physics.CheckBox(right, box, val7, i, (QueryTriggerInteraction)1);
				CamHold.Set(right + normalized2 * 5f, Quaternion.LookRotation(-normalized2, Vector3.up), 70f);
				yield return null;
				yield return null;
				Quaternion val8 = P.Director.FaceTurn(live, P.World.Camera);
				bool flag2 = Physics.CheckBox(right, box, val8, i, (QueryTriggerInteraction)1);
				float faceOff = Quaternion.Angle(val8, ((Component)P.World.Camera).transform.rotation);
				Check(faceOff < 45f, "facing you next to a wall: stays close to facing you (off " + faceOff.ToString("0.0") + " deg)");
				go.transform.SetPositionAndRotation(right, val8);
				t.FadeAlpha = 1f;
				for (int j = 0; j < 6; j++)
				{
					t.Animate(2000L);
					yield return null;
				}
				yield return Shot("face_wall_limited");
				flag = true;
			}
		}
		if (!flag)
		{
			Log("INFO skip wall facing check: no flat wall within 9 m of the spawn");
		}
		Object.Destroy((Object)(object)go);
		P.Director.Show = true;
		Plugin.WalkLayout.Value = true;
		if (testSongs != null && testSongs.Count > 0 && P.Player.State != PlayState.Playing)
		{
			P.Player.PlayList(testSongs, 0);
			s0 = Time.realtimeSinceStartup;
			while (P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - s0 < 60f)
			{
				yield return null;
			}
		}
		Lyrics currentLyrics = P.Player.CurrentLyrics;
		Vector3 walkDir = Vector3.zero;
		int obstacles = P.World.ObstacleMask;
		RaycastHit val10 = default;
		for (int k = 0; k < 360; k += 20)
		{
			Vector3 val9 = Quaternion.Euler(0f, (float)k, 0f) * Vector3.forward;
			bool flag3 = true;
			if (Physics.Raycast(eye, val9, 32f, obstacles, (QueryTriggerInteraction)1))
			{
				flag3 = false;
			}
			for (int l = 1; (l <= 6) & flag3; l++)
			{
				if (!Physics.Raycast(eye + val9 * ((float)l * 5f) + Vector3.up * 2f, Vector3.down, out val10, 12f, obstacles, (QueryTriggerInteraction)1))
				{
					flag3 = false;
				}
			}
			if (flag3)
			{
				walkDir = val9;
				break;
			}
		}
		if (currentLyrics == null || P.Player.State != PlayState.Playing)
		{
			Log("INFO skip walking check: nothing playing");
		}
		else if (walkDir == Vector3.zero)
		{
			Log("INFO skip walking check: no open flat ground around the spawn");
		}
		else
		{
			int index = Mathf.Min(4, currentLyrics.Lines.Count - 2);
			s0 = P.Director.RowChance;
			float max = P.Director.RowOpenness;
			P.Director.RowChance = 1f;
			P.Director.RowOpenness = 0f;
			P.Player.Seek(currentLyrics.Lines[index].TimeMs - 2500);
			float s1 = Time.realtimeSinceStartup;
			bool solid = false;
			bool shot = false;
			i = 0;
			int yaw = 0;
			int j = 0;
			float farthest = 0f;
			string lastWhy = "";
			float nextProbe = 1f;
			int rowFrames = 0;
			int rowVisible = 0;
			int rowTooHigh = 0;
			float slantMax = 0f;
			Vector3 box = eye;
			RaycastHit val11 = default;
			while (Time.realtimeSinceStartup - s1 < 10f)
			{
				float tt = Time.realtimeSinceStartup - s1;
				Vector3 right = box + walkDir * (4.5f * Mathf.Min(tt, 7f));
				if (Physics.Raycast(right + Vector3.up * 3f, Vector3.down, out val11, 10f, obstacles, (QueryTriggerInteraction)1))
				{
					right.y = val11.point.y + 1.7f;
				}
				CamHold.Set(right, Quaternion.LookRotation(walkDir) * Quaternion.Euler(4f, 0f, 0f), 70f);
				if (P.Director.Walking)
				{
					solid = true;
				}
				string text = P.Director.LastPlacement.Why ?? "";
				if (text != lastWhy)
				{
					lastWhy = text;
					if (text.StartsWith("walk"))
					{
						i++;
						farthest = Mathf.Max(farthest, P.Director.LastPlacement.Distance);
					}
					Log("  walking: " + text + " d=" + P.Director.LastPlacement.Distance.ToString("0.0"));
				}
				if (tt >= nextProbe)
				{
					nextProbe++;
					foreach (LyricDirector.Live life in P.Director.Lives)
					{
						if (!((Object)(object)life.Text == (Object)null))
						{
							Transform transform = ((Component)life.Text).transform;
							Vector3 val12 = P.World.Camera.WorldToViewportPoint(transform.position);
							string[] array2 = new string[28]
							{
								"  walk probe t=",
								tt.ToString("0.0"),
								" line ",
								life.Index.ToString(),
								(life == P.Director.Active) ? " active" : ((life == P.Director.Upcoming) ? " upcoming" : ""),
								life.Fading ? " fading" : "",
								" placed ",
								life.Placed.ToString(),
								" row ",
								life.WalkRow.ToString(),
								" vp ",
								val12.ToString("0.00"),
								" dist ",
								Vector3.Distance(((Component)P.World.Camera).transform.position, transform.position).ToString("0.0"),
								" scale ",
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null,
								null
							};
							val6 = transform.localScale;
							array2[15] = val6.x.ToString("0.000");
							array2[16] = " alpha ";
							array2[17] = (life.Text.FadeAlpha * life.Text.YieldAlpha).ToString("0.00");
							array2[18] = " intro ";
							array2[19] = life.Text.IntroT.ToString("0.0");
							array2[20] = " occ ";
							array2[21] = life.Eval.Occlusion.ToString("0.00");
							array2[22] = " on ";
							array2[23] = life.Eval.OnScreen.ToString("0.00");
							array2[24] = " active ";
							array2[25] = ((Component)life.Text).gameObject.activeInHierarchy.ToString();
							array2[26] = " why ";
							array2[27] = life.P.Why;
							Log(string.Concat(array2));
						}
					}
					yield return Shot("walking_t" + Mathf.RoundToInt(tt));
				}
				LyricDirector.Live active = P.Director.Active;
				LyricDirector.Live upcoming = P.Director.Upcoming;
				if (active != null && active.WalkRow)
				{
					Vector3 val13 = ((Component)active.Text).transform.position - ((Component)P.World.Camera).transform.position;
					val13.y = 0f;
					Vector3 forward = ((Component)active.Text).transform.forward;
					forward.y = 0f;
					if (val13.sqrMagnitude > 0.01f && forward.sqrMagnitude > 0.01f)
					{
						slantMax = Mathf.Max(slantMax, Vector3.Angle(val13, forward));
					}
				}
				if (active != null && active.WalkRow && !active.Fading && active.Index >= 0 && tt < 7f)
				{
					rowFrames++;
					if (active.Eval.OnScreen > 0.85f)
					{
						rowVisible++;
					}
					if (active.Eval.Viewport.center.y > 0.85f)
					{
						rowTooHigh++;
					}
				}
				if (active != null && upcoming != null && active.WalkRow && upcoming.WalkRow && upcoming.Placed && !active.Fading)
				{
					float num2 = Vector3.Dot(active.Pos - right, walkDir);
					if (Vector3.Dot(upcoming.Pos - right, walkDir) > num2 + 0.5f)
					{
						yaw++;
					}
					else
					{
						j++;
					}
					if (!shot)
					{
						shot = true;
						yield return Shot("walking_row");
					}
				}
				yield return null;
			}
			if (!shot)
			{
				yield return Shot("walking_row");
			}
			P.Director.RowChance = s0;
			P.Director.RowOpenness = max;
			Log("  openness ahead at the end of the walk: " + P.Director.LastOpenness.ToString("0.00"));
			Check(slantMax >= 15f, "walking: the row's lines stand at an angle like roadside signs (" + slantMax.ToString("0") + " deg off facing you)");
			Check(solid, "walking at 4.5 m/s is noticed");
			Check(i > 0 && farthest >= 7.5f, "walking: lines placed far ahead to the side (" + i + " placed, farthest " + farthest.ToString("0.0") + " m)");
			Check(rowFrames > 0 && (float)rowVisible >= (float)rowFrames * 0.6f && rowTooHigh == 0, "walking: the line being sung stays on screen while you walk on (" + rowVisible + "/" + rowFrames + " frames fully on screen, " + rowTooHigh + " up at the top edge)");
			Check(j <= yaw / 5, "walking: the next line stands farther than the one being sung (" + yaw + " frames in order, " + j + " not)");
		}
		CamHold.Release();
		if (testSongs != null && testSongs.Count >= 2)
		{
			Plugin.Repeat.Value = RepeatMode.One;
			P.Player.PlayList(testSongs, 0);
			string uid = P.Player.Current.Uid;
			P.Player.Next(auto: true);
			Check(P.Player.Index == 0 && P.Player.Current.Uid == uid, "repeat one: the song starts again at its end");
			Plugin.Repeat.Value = RepeatMode.Order;
			P.Player.PlayIndex(testSongs.Count - 1);
			P.Player.Next(auto: true);
			Check(P.Player.State == PlayState.Stopped, "in order: playback stops after the last song (" + P.Player.State.ToString() + ")");
			Plugin.Repeat.Value = RepeatMode.List;
			P.Player.PlayIndex(testSongs.Count - 1);
			P.Player.Next(auto: true);
			Check(P.Player.Index == 0, "repeat all: the last song wraps to the first");
		}
		P.Player.PlayList(testSongs ?? new List<Track>(), 0);
		float p0 = Time.realtimeSinceStartup;
		while (P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - p0 < 60f)
		{
			yield return null;
		}
		if (P.Player.State != PlayState.Playing || (Object)(object)P.Party == (Object)null)
		{
			Log("INFO skip teammate check: nothing playing");
		}
		else
		{
			Plugin.HearTeammates.Value = true;
			P.Party.Handle(9999, PartyMusic.Payload(P.Player, PhotonNetwork.Time));
			float slantMax = Time.realtimeSinceStartup;
			AudioSource rs = null;
			while (Time.realtimeSinceStartup - slantMax < 30f)
			{
				rs = P.Party.RemoteSource(9999);
				if ((Object)(object)rs != (Object)null && rs.isPlaying)
				{
					break;
				}
				yield return null;
			}
			SelfTest selfTest = this;
			bool ok = (Object)(object)rs != (Object)null && rs.isPlaying;
			string text2;
			if ((Object)(object)rs == (Object)null)
			{
				text2 = "no speaker";
			}
			else
			{
				text2 = (((Object)(object)rs.clip == (Object)null) ? "not loaded" : ("loaded " + rs.clip.length.ToString("0") + " s"));
			}
			selfTest.Check(ok, "teammate's song plays from their character (" + text2 + ")");
			if ((Object)(object)rs != (Object)null && rs.isPlaying)
			{
				Check(rs.spatialBlend > 0.99f && (Object)(object)rs.outputAudioMixerGroup != (Object)null, "teammate's song is 3D and goes through the game's music volume");
				yield return (object)new WaitForSecondsRealtime(1f);
				float num3 = Mathf.Abs(rs.time * 1000f - (float)P.Party.RemoteNowMs(9999));
				Check(num3 < 600f, "teammate's song is in step with theirs (" + num3.ToString("0") + " ms apart)");
				object[] array3 = PartyMusic.Payload(P.Player, PhotonNetwork.Time);
				array3[14] = false;
				P.Party.Handle(9999, array3);
				yield return (object)new WaitForSecondsRealtime(0.5f);
				Check(!rs.isPlaying, "teammate pauses: their song pauses for us");
			}
			P.Party.Handle(9999, new object[2] { "IM1", 0 });
			yield return null;
			Check(!P.Party.HasRemote(9999), "teammate stops: their speaker goes away");
		}
		P.Player.Stop();
		P.Panel.Show(open: true);
		P.Panel.SetSource("qq");
		P.Panel.SetTab(1);
		P.Panel.StartLogin();
		Check(P.Panel.LoginSource == "qq", "login from the playlists page uses the source you picked (" + Sources.Name(P.Panel.LoginSource, chinese: false) + ")");
		P.Panel.StartLogin("kg");
		float q0 = Time.realtimeSinceStartup;
		while ((Object)(object)P.Panel.QrShown == (Object)null && Time.realtimeSinceStartup - q0 < 15f)
		{
			yield return null;
		}
		yield return (object)new WaitForSecondsRealtime(0.5f);
		Check(P.Panel.LoginSource == "kg" && (Object)(object)P.Panel.QrShown != (Object)null, "login box: switching to KuGou shows a KuGou code");
		yield return Shot("panel_login_picker");
		AccessTools.Method(typeof(PlayerPanel), "CloseLogin", (Type[])null, (Type[])null).Invoke(P.Panel, null);
		P.Panel.SetSource("");
		P.Panel.Show(open: false);
		string artist = "周杰伦 — 叶惠美 - Single";
		string album = "";
		SystemPlayer.FixAppleMusic("AppleInc.AppleMusicWin_nzyj5cx40ttqa!App", ref artist, ref album);
		Check(artist == "周杰伦" && album == "叶惠美", "Apple Music artist split: '" + artist + "' / '" + album + "'");
		P.World.ClimbingOverride = null;
	}

	private IEnumerator VoiceShare()
	{
		P.Panel.Show(open: false);
		Character localCharacter = Character.localCharacter;
		CharacterVoiceHandler val = (((Object)(object)localCharacter != (Object)null) ? ((Component)localCharacter).GetComponentInChildren<CharacterVoiceHandler>(true) : null);
		Recorder rec = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Recorder>() : null);
		Log("voice: handler " + ((Object)(object)val != (Object)null) + ", recorder " + ((Object)(object)rec != (Object)null) + (((Object)(object)rec != (Object)null) ? (" (" + ((object)rec.SourceType/*cast due to constrained. prefix*/).ToString() + ", " + (int)rec.SamplingRate + " Hz, " + rec.Bitrate + " bps, transmit " + rec.TransmitEnabled + ", recording " + rec.RecordingEnabled + ", detection " + rec.VoiceDetection + ")") : "") + ", in room " + PhotonNetwork.InRoom + ", offline " + PhotonNetwork.OfflineMode);
		if (testSongs == null || testSongs.Count == 0)
		{
			Log("voice: no test song to play, skipped");
			yield break;
		}
		P.Player.PlayList(testSongs, 0);
		float t0 = Time.realtimeSinceStartup;
		while (P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - t0 < 25f)
		{
			yield return null;
		}
		if (P.Player.State != PlayState.Playing)
		{
			Log("voice: the test song did not start, skipped");
			yield break;
		}
		bool keep = Plugin.VoiceShare.Value;
		Plugin.VoiceShare.Value = true;
		float peak = 0f;
		t0 = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - t0 < 6f)
		{
			peak = Mathf.Max(peak, VoiceMusic.OutPeak);
			yield return null;
		}
		Log("voice: sending " + P.Voice.Sending + ", problem '" + P.Voice.Problem + "', peak into the encoder " + peak.ToString("0.000") + (((Object)(object)rec != (Object)null) ? (", recorder now " + (int)rec.SamplingRate + " Hz / " + rec.Bitrate + " bps, transmit " + rec.TransmitEnabled) : ""));
		Check(!P.Party.Share, "voice share: the mod-to-mod sharing steps aside while it is on");
		if ((Object)(object)rec != (Object)null && P.Voice.Problem.Length == 0)
		{
			Check(P.Voice.Sending && rec.TransmitEnabled, "voice share: the recorder transmits while a song plays");
			Check(peak > 0.01f, "voice share: the song reaches the voice encoder (peak " + peak.ToString("0.000") + ")");
			P.Player.TogglePause();
			yield return (object)new WaitForSecondsRealtime(0.5f);
			Check(!P.Voice.Sending, "voice share: stops when the song is paused");
			P.Player.TogglePause();
		}
		else
		{
			Log("voice: no live voice chat in this test game (" + P.Voice.Problem + "): the mix itself could not be checked here");
		}
		Plugin.VoiceShare.Value = keep;
		yield return (object)new WaitForSecondsRealtime(0.3f);
		Check(!P.Voice.Sending, "voice share: off again");
		P.Player.Stop();
	}

	private IEnumerator HomePages()
	{
		P.Player.Stop();
		P.Panel.Show(open: false);
		yield return null;
		P.Panel.Show(open: true);
		P.Panel.SetTab(2);
		string[] ids = Sources.Ids;
		foreach (string id in ids)
		{
			string name = Sources.Name(id, chinese: false);
			P.Panel.SetSource(id);
			P.Panel.SetTab(2);
			float t0 = Time.realtimeSinceStartup;
			while (P.Panel.HomeLoaded(id) == null && Time.realtimeSinceStartup - t0 < 25f)
			{
				yield return null;
			}
			yield return (object)new WaitForSecondsRealtime(0.3f);
			List<Playlist> home = P.Panel.HomeLoaded(id);
			int num = home?.FindAll((Playlist x) => x.Kind == "top").Count ?? 0;
			int num2 = home?.FindAll((Playlist x) => x.Kind == "list").Count ?? 0;
			int num3 = ((!P.Sources.LoggedIn(id)) ? 1 : 0);
			Check(home != null && P.Panel.RowCount == home.Count + num3 && num > 0 && num2 > 3, name + " home page: " + P.Panel.RowCount + " rows, " + num + " charts, " + num2 + " playlists (" + (Time.realtimeSinceStartup - t0).ToString("0.0") + " s)");
			yield return Shot("panel_home_" + ((id.Length == 0) ? "netease" : id));
			if (home == null)
			{
				continue;
			}
			string[] array = new string[3] { "new", "top", "list" };
			foreach (string kind in array)
			{
				Playlist p = home.Find((Playlist x) => x.Kind == kind);
				if (p == null)
				{
					continue;
				}
				P.Panel.OpenList(p);
				float o0 = Time.realtimeSinceStartup;
				List<Track> shown = null;
				while (Time.realtimeSinceStartup - o0 < 20f)
				{
					shown = AccessTools.Field(typeof(PlayerPanel), "shown").GetValue(P.Panel) as List<Track>;
					if (shown != null && shown.Count > 0 && P.Panel.StatusText.Length == 0)
					{
						break;
					}
					yield return null;
				}
				Check(shown != null && shown.Count > 0 && shown[0].Source == id, name + " opens " + kind + " '" + p.Name + "': " + (shown?.Count ?? 0) + " songs");
				if (kind == "list")
				{
					yield return Shot("panel_playlist_" + ((id.Length == 0) ? "netease" : id));
				}
				P.Panel.SetTab(2);
				yield return null;
			}
			if (id == "kg")
			{
				List<Track> fresh = null;
				bool got = false;
				Playlist chart = home.Find((Playlist x) => x.Kind == "top");
				Jobs.Run(() => P.Sources.Tracks(chart), (List<Track> l) =>
				{
					fresh = l;
					got = true;
				}, (Exception e) =>
				{
					got = true;
				});
				float o0 = Time.realtimeSinceStartup;
				while (!got && Time.realtimeSinceStartup - o0 < 20f)
				{
					yield return null;
				}
				List<Track> list = ((fresh == null) ? new List<Track>() : fresh.FindAll((Track x) => !x.Vip));
				if (list.Count > 0)
				{
					P.Player.PlayList(list.GetRange(0, Mathf.Min(5, list.Count)), 0);
					o0 = Time.realtimeSinceStartup;
					while (P.Player.State != PlayState.Playing && P.Player.State != PlayState.Error && Time.realtimeSinceStartup - o0 < 40f)
					{
						yield return null;
					}
					Check(P.Player.State == PlayState.Playing, "KuGou chart song plays: " + P.Player.Current?.ToString() + " (" + P.Player.State.ToString() + " " + P.Player.Message + ")");
					P.Player.Stop();
				}
			}
			P.Panel.SetTab(1);
			yield return (object)new WaitForSecondsRealtime(0.3f);
			if (!P.Sources.LoggedIn(id))
			{
				Check(P.Panel.StatusText.Contains(Sources.Name(id)) || P.Panel.StatusText.Contains(Sources.Name(id, chinese: false)), name + " my playlists, not logged in: '" + P.Panel.StatusText + "'");
			}
			else
			{
				Log(name + " is logged in: my playlists shows " + P.Panel.RowCount + " rows");
			}
		}
		P.Panel.SetSource("");
		P.Panel.Show(open: false);
	}

	private IEnumerator OtherSources()
	{
		((Behaviour)P.System).enabled = false;
		P.Player.Stop();
		P.Panel.Show(open: true);
		P.Panel.SetTab(0);
		P.Panel.SetSource("qq");
		P.Panel.Search("晴天 周杰伦");
		List<Track> shown = null;
		float s0 = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - s0 < 15f)
		{
			shown = AccessTools.Field(typeof(PlayerPanel), "shown").GetValue(P.Panel) as List<Track>;
			if (shown != null && shown.Count > 0)
			{
				break;
			}
			yield return null;
		}
		Log("QQ search took " + (Time.realtimeSinceStartup - s0).ToString("0.0") + " s");
		Check(shown != null && shown.Count > 0 && shown[0].Source == "qq", "QQ Music search in the panel: " + (shown?.Count ?? 0) + " songs");
		yield return Shot("panel_qq_search");
		P.Panel.StartLogin();
		float t0 = Time.realtimeSinceStartup;
		while ((Object)(object)P.Panel.QrShown == (Object)null && Time.realtimeSinceStartup - t0 < 15f)
		{
			yield return null;
		}
		Check((Object)(object)P.Panel.QrShown != (Object)null && P.Panel.QrShown.width > 50, "QQ login code shown (" + (((Object)(object)P.Panel.QrShown == (Object)null) ? "none" : (P.Panel.QrShown.width + " px")) + ")");
		yield return (object)new WaitForSecondsRealtime(0.5f);
		yield return Shot("panel_qq_login");
		CloseLogin();
		P.Panel.SetSource("kg");
		P.Panel.StartLogin();
		t0 = Time.realtimeSinceStartup;
		while ((Object)(object)P.Panel.QrShown == (Object)null && Time.realtimeSinceStartup - t0 < 15f)
		{
			yield return null;
		}
		Check((Object)(object)P.Panel.QrShown != (Object)null && P.Panel.QrShown.width > 50, "KuGou login code shown");
		yield return (object)new WaitForSecondsRealtime(0.5f);
		yield return Shot("panel_kugou_login");
		CloseLogin();
		P.Panel.Search("纯音乐 钢琴");
		yield return (object)new WaitForSecondsRealtime(4f);
		shown = AccessTools.Field(typeof(PlayerPanel), "shown").GetValue(P.Panel) as List<Track>;
		Check(shown != null && shown.Count > 0 && shown[0].Source == "kg", "KuGou search in the panel: " + (shown?.Count ?? 0) + " songs");
		yield return Shot("panel_kugou_search");
		P.Panel.Show(open: false);
		List<Track> found = null;
		bool done = false;
		Jobs.Run(() => P.Sources.Search("kg", "稻香 钢琴", 30), (List<Track> l) =>
		{
			found = l;
			done = true;
		}, (Exception e) =>
		{
			Log("kugou search failed: " + e.Message);
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		List<Track> list = ((found != null) ? found.FindAll((Track track) => !track.Vip) : new List<Track>());
		Check(list.Count > 0, "KuGou: free songs found (" + list.Count + " of " + ((found != null) ? found.Count : 0) + ")");
		if (list.Count > 0)
		{
			P.Player.PlayList(list, 0);
			t0 = Time.realtimeSinceStartup;
			while (P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - t0 < 60f)
			{
				yield return null;
			}
			Check(P.Player.State == PlayState.Playing && P.Player.Current.Source == "kg", "KuGou: playing " + P.Player.Current?.ToString() + " (" + P.Player.State.ToString() + " " + P.Player.Message + ")");
			long a = P.Player.PositionMs;
			yield return (object)new WaitForSecondsRealtime(2f);
			Check(P.Player.PositionMs - a > 1500, "KuGou: audio advances (" + (P.Player.PositionMs - a) + " ms in 2 s)");
			Log("KuGou lyrics: " + ((P.Player.CurrentLyrics == null) ? "none" : (P.Player.CurrentLyrics.Lines.Count + " lines, " + P.Player.LyricsSource)));
			yield return (object)new WaitForSecondsRealtime(1f);
			yield return Shot("kugou_playing");
		}
		found = null;
		done = false;
		Jobs.Run(() => P.Sources.Search("qq", "晴天 周杰伦", 5), (List<Track> l) =>
		{
			found = l;
			done = true;
		}, (Exception e) =>
		{
			Log("qq search failed: " + e.Message);
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		if (found != null && found.Count > 0 && !P.Sources.LoggedIn("qq"))
		{
			P.Player.PlayList(new List<Track> { found[0] }, 0);
			t0 = Time.realtimeSinceStartup;
			while (P.Player.Message.Length == 0 && P.Player.State != PlayState.Playing && Time.realtimeSinceStartup - t0 < 20f)
			{
				yield return null;
			}
			Check(P.Player.State != PlayState.Playing && P.Player.Message.Contains("QQ"), "QQ as a guest: told to log in (" + P.Player.Message + ")");
			t0 = Time.realtimeSinceStartup;
			while (P.Player.CurrentLyrics == null && Time.realtimeSinceStartup - t0 < 15f)
			{
				yield return null;
			}
			Log("QQ lyrics: " + ((P.Player.CurrentLyrics == null) ? "none" : (P.Player.CurrentLyrics.Lines.Count + " lines, " + P.Player.LyricsSource)));
		}
		P.Player.Stop();
		P.Panel.SetSource("");
	}

	private IEnumerator CardLooks()
	{
		if (P.Panel.Open)
		{
			P.Panel.Show(open: false);
		}
		CardLook lookWas = Plugin.CardStyle.Value;
		CardProgress progWas = Plugin.CardBar.Value;
		float shareWas = Plugin.CardCover.Value;
		bool cardWas = Plugin.NowPlayingCard.Value;
		Plugin.NowPlayingCard.Value = true;
		P.Panel.CardDemo = new Track
		{
			Name = "晴天",
			Artists = "周杰伦 · 叶惠美"
		};
		CardLook[] looks = new CardLook[5]
		{
			CardLook.Cd,
			CardLook.Vinyl,
			CardLook.Cover,
			CardLook.Pill,
			CardLook.Text
		};
		CardProgress[] bars = new CardProgress[5]
		{
			CardProgress.Ring,
			CardProgress.Arm,
			CardProgress.Bar,
			CardProgress.Bar,
			CardProgress.Bar
		};
		for (int i = 0; i < looks.Length; i++)
		{
			Plugin.CardStyle.Value = looks[i];
			Plugin.CardBar.Value = bars[i];
			yield return (object)new WaitForSecondsRealtime(0.9f);
			RectTransform nowPlayingCard = PeakWorld.NowPlayingCard;
			SelfTest selfTest = this;
			Rect rect;
			int ok;
			if ((Object)(object)nowPlayingCard != (Object)null && ((Component)nowPlayingCard).gameObject.activeInHierarchy)
			{
				rect = nowPlayingCard.rect;
				ok = ((rect.width > 40f) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			string[] array = new string[5]
			{
				"card ",
				looks[i].ToString(),
				": shown (",
				null,
				null
			};
			string text;
			if (!((Object)(object)nowPlayingCard != (Object)null))
			{
				text = "none";
			}
			else
			{
				rect = nowPlayingCard.rect;
				Vector2 size = rect.size;
				text = size.ToString("F0");
			}
			array[3] = text;
			array[4] = ")";
			selfTest.Check((byte)ok != 0, string.Concat(array));
			yield return Shot("card_" + looks[i].ToString().ToLowerInvariant());
		}
		Plugin.CardStyle.Value = CardLook.Cd;
		Plugin.CardBar.Value = CardProgress.Ring;
		Plugin.CardCover.Value = 1f;
		P.Panel.CardDemo = new Track
		{
			Name = "我好想再淋一遍没有你的大雨 (Live 版)",
			Artists = "周杰伦"
		};
		yield return (object)new WaitForSecondsRealtime(4f);
		yield return Shot("card_cd_full_cover");
		P.Panel.CardDemo = null;
		P.Panel.Show(open: true);
		P.Panel.SetTab(4);
		P.Panel.SetLookMode(1);
		yield return (object)new WaitForSecondsRealtime(2.2f);
		Check(P.Panel.LookPreview, "look editor: the lyric page is open with its preview");
		Check(P.Panel.ThumbCount >= StylePresets.All.Length, "look editor: every preset has its picture (" + P.Panel.ThumbCount + " / " + StylePresets.All.Length + ")");
		yield return Shot("panel_look_lyric");
		P.Panel.SetLookMode(2);
		yield return (object)new WaitForSecondsRealtime(1.2f);
		yield return Shot("panel_look_card");
		P.Panel.SetLookMode(0);
		P.Panel.Show(open: false);
		Plugin.CardStyle.Value = lookWas;
		Plugin.CardBar.Value = progWas;
		Plugin.CardCover.Value = shareWas;
		Plugin.NowPlayingCard.Value = cardWas;
		yield return (object)new WaitForSecondsRealtime(0.4f);
	}

	private IEnumerator PanelTour()
	{
		P.Panel.Show(open: true);
		yield return (object)new WaitForSecondsRealtime(0.8f);
		Check(P.Panel.Open && P.Panel.Tab == 5, "panel opens on now playing");
		yield return Shot("v2_now_empty");
		P.Panel.SetTab(2);
		float t0 = Time.realtimeSinceStartup;
		while (P.Panel.RowCount == 0 && Time.realtimeSinceStartup - t0 < 10f)
		{
			yield return null;
		}
		yield return (object)new WaitForSecondsRealtime(0.5f);
		Check(P.Panel.RowCount > 0, "discover lists playlists (" + P.Panel.RowCount + ")");
		yield return Shot("v2_discover");
		P.Panel.Search("晴天 周杰伦");
		t0 = Time.realtimeSinceStartup;
		while (P.Panel.RowCount == 0 && Time.realtimeSinceStartup - t0 < 10f)
		{
			yield return null;
		}
		yield return (object)new WaitForSecondsRealtime(0.5f);
		Check(P.Panel.RowCount > 0, "search finds songs (" + P.Panel.RowCount + ")");
		yield return Shot("v2_search");
		P.Panel.TestPick(3);
		yield return (object)new WaitForSecondsRealtime(0.3f);
		yield return Shot("v2_search_pick");
		P.Panel.PlayShown(0);
		t0 = Time.realtimeSinceStartup;
		while ((P.Player.State != PlayState.Playing || P.Player.CurrentLyrics == null) && Time.realtimeSinceStartup - t0 < 15f)
		{
			yield return null;
		}
		yield return (object)new WaitForSecondsRealtime(6f);
		P.Panel.SetTab(5);
		yield return (object)new WaitForSecondsRealtime(1.5f);
		Check(P.Player.State == PlayState.Playing, "a song plays");
		yield return Shot("v2_now_playing");
		P.Panel.SetTab(3);
		yield return (object)new WaitForSecondsRealtime(0.6f);
		P.Panel.TestPick(2);
		yield return (object)new WaitForSecondsRealtime(0.3f);
		yield return Shot("v2_queue");
		P.Panel.SetTab(1);
		yield return (object)new WaitForSecondsRealtime(2f);
		yield return Shot("v2_mine");
		P.Panel.SetTab(4);
		yield return (object)new WaitForSecondsRealtime(0.6f);
		yield return Shot("v2_settings");
		P.Panel.SetLookMode(1);
		yield return (object)new WaitForSecondsRealtime(2.5f);
		yield return Shot("v2_look_lyric");
		P.Panel.SetLookMode(2);
		yield return (object)new WaitForSecondsRealtime(1.5f);
		yield return Shot("v2_look_card");
		P.Panel.SetLookMode(0);
		P.Panel.SetTab(5);
		yield return (object)new WaitForSecondsRealtime(0.5f);
		P.Panel.TestMenu(0);
		yield return (object)new WaitForSecondsRealtime(0.4f);
		yield return Shot("v2_accounts");
		P.Panel.TestMenu(1);
		yield return (object)new WaitForSecondsRealtime(0.4f);
		yield return Shot("v2_modes");
		P.Panel.TestMenu(2);
		yield return (object)new WaitForSecondsRealtime(0.4f);
		yield return Shot("v2_toast");
		P.Panel.TestMenu(-1);
		P.Panel.StartLogin("qq");
		yield return (object)new WaitForSecondsRealtime(2.5f);
		yield return Shot("v2_login");
		P.Panel.TestMenu(-2);
		P.Panel.SetSource("listen");
		yield return (object)new WaitForSecondsRealtime(3f);
		yield return Shot("v2_follow");
		P.Panel.TestMenu(3);
		yield return (object)new WaitForSecondsRealtime(0.4f);
		yield return Shot("v2_follow_apps");
		P.Panel.TestMenu(-1);
		P.Panel.SetSource("");
		P.Panel.Show(open: false);
		yield return (object)new WaitForSecondsRealtime(0.5f);
		P.Panel.ShowWheel();
		yield return (object)new WaitForSecondsRealtime(0.5f);
		Check(P.Panel.WheelOpen, "holding the key shows the quick wheel");
		yield return Shot("v2_wheel");
		P.Panel.TestWheelCancel();
		Check(!P.Panel.WheelOpen && !P.Panel.Open, "the wheel closes without doing anything");
		P.Player.Stop();
	}

	private IEnumerator Shot(string name)
	{
		yield return (object)new WaitForEndOfFrame();
		Texture2D val = ScreenCapture.CaptureScreenshotAsTexture();
		string text = Path.Combine(OutDir, name + ".png");
		File.WriteAllBytes(text, ImageConversion.EncodeToPNG(val));
		Object.Destroy((Object)(object)val);
		Log("screenshot " + text);
	}
}
