using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.Peak;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public class LyricDirector : MonoBehaviour
{
	public class Live
	{
		public LyricText Text;

		public Placement P;

		public int Index;

		public float Born;

		public float FadeStart = -1f;

		public float LastCheck;

		public float OccludedSince = -1f;

		public float OffSince = -1f;

		public float LastMove = -10f;

		public Vector3 CamLocal;

		public Vector3 Pos;

		public float Phase;

		public float Drift;

		public Vector3 GlideFrom;

		public Vector3 GlideTo;

		public Quaternion RotFrom;

		public Quaternion RotTo;

		public float GlideStart = -1f;

		public float Scale;

		public Evaluation Eval;

		public float DotProgress;

		public float DotLeftMs = 9999f;

		public bool Placed;

		public float PulseW;

		public float SizeBoost = 1f;

		public Quaternion FaceRot;

		public bool WalkRow;

		public int WalkSide;

		public float WallNextProbe;

		public float WallTarget = -1f;

		public float WallDist = -1f;

		public float WallRatio = 1f;

		public Vector3 WallDrawn;

		public bool WallHasDrawn;

		public bool Fading => FadeStart >= 0f;

		public Vector2 HalfWorld
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				return Text.LocalSize * Scale * 0.5f;
			}
		}
	}

	public ILyricWorld World;

	public LyricPlacer Placer;

	public LyricStyle Style = new LyricStyle();

	public bool Show = true;

	public bool FacePlayer = true;

	public bool FollowView;

	public Action<string> Log = (string s) =>
	{
	};

	public float MaxFaceTurn = 180f;

	public bool WalkLayout = true;

	private Vector3 walkVel;

	private Vector3 lastCamPos;

	private bool haveCamPos;

	private int walkSide = 1;

	public Action BeforeSpawn = () =>
	{
	};

	public readonly List<Live> Lives = new List<Live>();

	public Live Active;

	public Live Upcoming;

	public bool Preview = true;

	public float PreviewLeadMs = 1500f;

	public float PulseAmount = 1f;

	public double SetupMs;

	public double SolveMs;

	public double TickMs;

	public double TickMaxMs;

	public int TickFrames;

	private readonly Stopwatch watch = new Stopwatch();

	private long lastPos;

	private int lastIndex = -1;

	private Track lastTrack;

	private Lyrics lastLyrics;

	private bool wasPaused;

	public int Spawned;

	public int Moves;

	public int CrossFades;

	public int GhostFrames;

	public Placement LastPlacement;

	private const float FadeOut = 0.5f;

	public float LastOpenness;

	public float RowOpenness = 0.6f;

	public float RowChance = 0.65f;

	private readonly Random styleRng = new Random();

	private bool rowStyle;

	private Live rowAnchor;

	private float rowSlant = 38f;

	private readonly StringBuilder rejects = new StringBuilder();

	public bool Walking
	{
		get
		{
			if (WalkLayout && World != null && !World.Climbing)
			{
				return walkVel.magnitude > 1.8f;
			}
			return false;
		}
	}

	private void LateUpdate()
	{
		MusicPlayer instance = MusicPlayer.Instance;
		Camera val = ((World != null) ? World.Camera : null);
		LyricText.Bodies.Clear();
		if (World != null && Style.Smoke)
		{
			World.CollectBodies(LyricText.Bodies);
		}
		TrackWalk(val);
		if (!Show || (Object)(object)instance == (Object)null || (Object)(object)val == (Object)null || instance.Current == null)
		{
			FadeAll();
			Tick(val);
			return;
		}
		if (instance.Current != lastTrack)
		{
			lastTrack = instance.Current;
			lastLyrics = null;
			FadeAll();
			lastIndex = -1;
		}
		Lyrics currentLyrics = instance.CurrentLyrics;
		if (currentLyrics == null || currentLyrics.Lines.Count == 0 || instance.State == PlayState.Loading)
		{
			Tick(val);
			return;
		}
		if (currentLyrics != lastLyrics)
		{
			if (lastLyrics != null)
			{
				FadeAll();
			}
			lastLyrics = currentLyrics;
		}
		long positionMs = instance.PositionMs;
		if (instance.State == PlayState.Paused || instance.State == PlayState.Error)
		{
			if (!wasPaused)
			{
				FadeAll();
				wasPaused = true;
			}
			Tick(val);
			return;
		}
		int num = currentLyrics.IndexAt(positionMs);
		int num2 = -1;
		long num3 = 0L;
		if (num < 0 && positionMs < currentLyrics.Lines[0].TimeMs)
		{
			num2 = 0;
			num3 = 0L;
		}
		else if (num >= 0 && num + 1 < currentLyrics.Lines.Count && positionMs > currentLyrics.Lines[num].EndMs + 300 && currentLyrics.Lines[num + 1].TimeMs - currentLyrics.Lines[num].EndMs >= 4500)
		{
			num2 = num + 1;
			num3 = currentLyrics.Lines[num].EndMs + 300;
		}
		else if (num < 0)
		{
			for (int i = 0; i < currentLyrics.Lines.Count; i++)
			{
				if (currentLyrics.Lines[i].TimeMs > positionMs)
				{
					num2 = i;
					num3 = ((i > 0) ? (currentLyrics.Lines[i - 1].EndMs + 300) : 0);
					break;
				}
			}
		}
		int num4 = ((num2 >= 0 && currentLyrics.Lines[num2].TimeMs - num3 >= 3000 && currentLyrics.Lines[num2].TimeMs - positionMs > 120) ? (-2 - num2) : num);
		if (num4 != lastIndex || wasPaused)
		{
			wasPaused = false;
			lastIndex = num4;
			if (Active != null)
			{
				StartFade(Active);
			}
			Active = null;
			if (num4 >= 0)
			{
				if (Upcoming != null && Upcoming.Index == num4 && !Upcoming.Fading && (Object)(object)Upcoming.Text != (Object)null)
				{
					Active = Upcoming;
				}
				else
				{
					Active = Spawn(currentLyrics.Lines[num4], num4, val);
				}
				if (Upcoming != null && Upcoming != Active)
				{
					StartFade(Upcoming);
				}
				Upcoming = null;
			}
			else if (num4 <= -2 && (Plugin.WaitingDots == null || Plugin.WaitingDots.Value))
			{
				LyricLine line = new LyricLine
				{
					TimeMs = num3,
					EndMs = currentLyrics.Lines[num2].TimeMs,
					Text = "●●●"
				};
				Active = Spawn(line, -2, val);
			}
		}
		if (Active != null && Active.Index == -2 && num2 >= 0)
		{
			LyricLine lyricLine = currentLyrics.Lines[num2];
			Active.DotProgress = Mathf.Clamp01((float)(positionMs - num3) / Mathf.Max(1f, (float)(lyricLine.TimeMs - num3)));
			Active.DotLeftMs = lyricLine.TimeMs - positionMs;
		}
		int num5 = ((num4 >= 0) ? (num4 + 1) : num2);
		if (Upcoming != null && (Upcoming.Index != num5 || !Preview))
		{
			StartFade(Upcoming);
			Upcoming = null;
		}
		if (Preview && Upcoming == null && num5 >= 0 && num5 < currentLyrics.Lines.Count)
		{
			long num6 = currentLyrics.Lines[num5].TimeMs - positionMs;
			if ((float)num6 <= PreviewLeadMs && num6 > 200)
			{
				Upcoming = Spawn(currentLyrics.Lines[num5], num5, val);
			}
		}
		lastPos = positionMs;
		Tick(val);
	}

	private float Openness(Camera cam)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)cam).transform.position;
		Vector3 forward = ((Component)cam).transform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude < 0.01f)
		{
			return 0f;
		}
		forward.Normalize();
		int num = 0;
		int num2 = 0;
		for (int i = -45; i <= 45; i += 15)
		{
			Vector3 val = Quaternion.AngleAxis((float)i, Vector3.up) * forward;
			Vector3 val2 = val + Vector3.up * 0.06f;
			val = val2.normalized;
			num2++;
			if (!Physics.Raycast(position, val, 35f, World.ObstacleMask, (QueryTriggerInteraction)1))
			{
				num++;
			}
		}
		return Mathf.Clamp01(((float)num / (float)num2 - 0.3f) / 0.6f);
	}

	private void TrackWalk(Camera cam)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)cam == (Object)null)
		{
			haveCamPos = false;
			return;
		}
		Vector3 position = ((Component)cam).transform.position;
		float num = Mathf.Max(0.0001f, Time.unscaledDeltaTime);
		if (haveCamPos)
		{
			Vector3 val = (position - lastCamPos) / num;
			val.y = 0f;
			if (val.magnitude < 15f)
			{
				walkVel = Vector3.Lerp(walkVel, val, 1f - Mathf.Exp((0f - num) * 3f));
			}
		}
		lastCamPos = position;
		haveCamPos = true;
	}

	private void FadeAll()
	{
		foreach (Live life in Lives)
		{
			if (!life.Fading)
			{
				StartFade(life);
			}
		}
		Active = null;
		Upcoming = null;
		lastIndex = -1;
	}

	private void StartFade(Live l)
	{
		if (!l.Fading)
		{
			l.FadeStart = Time.unscaledTime;
		}
	}

	private Live Spawn(LyricLine line, int index, Camera cam)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		BeforeSpawn();
		GameObject val = new GameObject("AoenMusicPlayer Lyric " + index);
		val.transform.SetParent(((Component)this).transform, false);
		LyricText lyricText = val.AddComponent<LyricText>();
		watch.Restart();
		lyricText.Setup(line, Style);
		SetupMs += watch.Elapsed.TotalMilliseconds;
		Live live = new Live
		{
			Text = lyricText,
			Index = index,
			Born = Time.unscaledTime
		};
		val.transform.localScale = Vector3.zero;
		Lives.Add(live);
		Spawned++;
		if (!Preview || index < 0 || (Upcoming == null && Active == null))
		{
			Place(live, cam);
		}
		return live;
	}

	private void Place(Live live, Camera cam)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		LyricText text = live.Text;
		GameObject gameObject = ((Component)text).gameObject;
		int index = live.Index;
		live.Placed = true;
		live.Born = Time.unscaledTime;
		Placer.Others.Clear();
		Live live2 = null;
		foreach (Live life in Lives)
		{
			if (life != live && life.Placed)
			{
				if (life.Eval.OnScreen > 0.2f)
				{
					Placer.Others.Add(life.Eval.Viewport);
				}
				if (live2 == null || life.Born > live2.Born)
				{
					live2 = life;
				}
			}
		}
		Placer.FlowTarget = null;
		if (live2 != null && live2.Eval.OnScreen > 0.3f)
		{
			Rect viewport = live2.Eval.Viewport;
			float num = 0.035f + viewport.height * 0.5f + text.LocalSize.y / Mathf.Max(0.0001f, text.LocalLineHeight) * Placer.LineFraction(cam) * 0.5f;
			Vector2 val = new Vector2(viewport.center.x, viewport.yMin - num);
			Vector2 val2 = new Vector2(viewport.center.x, viewport.yMax + num);
			float num2 = (World.Climbing ? 0.3f : 0.6f);
			Placer.FlowTarget = (Vector2)((val.y >= num2) ? val : ((val2.y <= 0.84f) ? val2 : new Vector2(viewport.center.x, 0.71f)));
		}
		watch.Restart();
		Placement placement = default;
		float num3 = (LastOpenness = (World.Climbing ? 0f : Openness(cam)));
		float lineAngle = Placer.S.LineAngle;
		float num4 = 1f;
		if (Walking && !(num3 >= RowOpenness))
		{
			Log("walk row: not open enough (" + num3.ToString("0.00") + ")");
		}
		if (Walking && num3 >= RowOpenness && UseRow(live, cam))
		{
			num4 = 1.2f + 0.15f * num3;
			Placer.S.LineAngle = lineAngle * num4;
			placement = WalkPlace(live, cam, num3);
			if (placement.Valid)
			{
				num4 = Placer.S.LineAngle / lineAngle;
			}
		}
		if (!placement.Valid)
		{
			live.WalkRow = false;
			float preferredDistance = Placer.S.PreferredDistance;
			float num5 = preferredDistance * (1f + 2.2f * num3) * (Walking ? 1.2f : 1f);
			Placer.S.PreferredDistance = Mathf.Min(22f, num5);
			num4 = 1f + 0.3f * num3;
			Placer.S.LineAngle = lineAngle * num4;
			placement = Placer.Solve(text.LocalSize, text.LocalLineHeight);
			Placer.S.PreferredDistance = preferredDistance;
		}
		Placer.S.LineAngle = lineAngle;
		live.SizeBoost = ((placement.Valid && !placement.Surface) ? num4 : 1f);
		SolveMs += watch.Elapsed.TotalMilliseconds;
		if (!placement.Valid)
		{
			Transform transform = ((Component)cam).transform;
			float num6 = Mathf.Max(1.2f, Placer.S.MinFloatDistance * 0.7f);
			Placement placement2 = new Placement
			{
				Valid = true
			};
			Vector3 position = transform.position;
			Vector3 val3 = transform.forward + transform.up * 0.32f;
			placement2.Position = position + val3.normalized * num6;
			placement2.Distance = num6;
			placement2.WorldLineHeight = Placer.LineHeightAt(num6);
			placement2.Why = "fallback";
			placement = placement2;
			placement.Rotation = Quaternion.LookRotation(placement.Position - transform.position, Vector3.up);
		}
		Apply(live, placement);
		live.Eval = Placer.Evaluate(gameObject.transform.position, gameObject.transform.rotation, live.HalfWorld);
		LastPlacement = placement;
		Action<string> log = Log;
		string[] array = new string[13]
		{
			"line ",
			index.ToString(),
			" -> ",
			placement.Why,
			" d=",
			placement.Distance.ToString("0.0"),
			" vp=",
			null,
			null,
			null,
			null,
			null,
			null
		};
		Vector2 center = placement.Viewport.center;
		array[7] = center.ToString("0.00");
		array[8] = " (";
		array[9] = Placer.LastCandidates.ToString();
		array[10] = " candidates, ";
		array[11] = Placer.LastRejected.ToString();
		array[12] = " rejected)";
		log(string.Concat(array));
	}

	private bool UseRow(Live live, Camera cam)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Live live2 = null;
		foreach (Live life in Lives)
		{
			if (life != live && life.Placed && !life.Fading && (live2 == null || life.Born > live2.Born))
			{
				live2 = life;
			}
		}
		if (live2 == null || live2 != rowAnchor || !(Vector3.Dot(live2.Pos - ((Component)cam).transform.position, ((Component)cam).transform.forward) > 4f))
		{
			rowStyle = styleRng.NextDouble() < (double)RowChance;
			rowSlant = 25f + (float)styleRng.NextDouble() * 12f;
		}
		rowAnchor = live;
		return rowStyle;
	}

	private Placement WalkPlace(Live live, Camera cam, float open)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)cam).transform.position;
		float magnitude = walkVel.magnitude;
		Vector3 forward = ((Component)cam).transform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude < 0.01f)
		{
			return default;
		}
		forward.Normalize();
		if (Vector3.Dot(forward, walkVel / Mathf.Max(0.01f, magnitude)) < 0.6f)
		{
			Log("walk row: looking away from the way you go");
			return default;
		}
		Vector3 val = Vector3.Cross(Vector3.up, forward);
		Vector3 normalized = val.normalized;
		float num = Mathf.Clamp(12f + magnitude * 2.5f + open * 8f, 16f, 30f);
		float num2 = Mathf.Clamp(magnitude * 1.6f, 6f, 10f);
		float num3 = num;
		int num4 = -walkSide;
		Live live2 = null;
		foreach (Live life in Lives)
		{
			if (life != live && life.Placed && !life.Fading && life.WalkRow && (live2 == null || life.Born > live2.Born))
			{
				live2 = life;
			}
		}
		if (live2 != null)
		{
			float num5 = Vector3.Dot(live2.Pos - position, forward);
			if (num5 > 4f && num5 + num2 < 40f)
			{
				num3 = num5 + num2;
			}
			num4 = -live2.WalkSide;
		}
		float num6 = Mathf.Max(0.0001f, live.Text.LocalLineHeight);
		float num7 = Mathf.Tan(Mathf.Max(1f, cam.fieldOfView) * 0.5f * ((float)Math.PI / 180f)) * Mathf.Max(0.1f, cam.aspect);
		float num8 = live.Text.LocalSize.x / num6 * Placer.LineFraction(cam) * 0.5f / Mathf.Max(0.1f, cam.aspect);
		float num9 = 0.22000003f;
		if (2f * num8 > num9)
		{
			float num10 = Mathf.Max(0.7f, num9 / (2f * num8));
			Placer.S.LineAngle *= num10;
			num8 *= num10;
		}
		float num11 = 0.099999994f + num8;
		rejects.Length = 0;
		int obstacleMask = World.ObstacleMask;
		RaycastHit val3 = default;
		for (int i = 0; i < 2; i++)
		{
			int num12 = ((i == 0) ? num4 : (-num4));
			float[] array = new float[3] { 1f, 0.85f, 1.15f };
			foreach (float num13 in array)
			{
				float[] array2 = new float[3] { 0f, 1.5f, 3f };
				foreach (float num14 in array2)
				{
					float num15 = num3 * num13;
					float num16 = num15 * 2f * num11 * num7;
					float num17 = Placer.LineHeightAt(num15);
					Vector3 val2 = position + forward * num15 + normalized * ((float)num12 * num16);
					val2.y = position.y + 0.35f + num17 * 0.5f;
					if (Physics.Raycast(val2 + Vector3.up * 6f, Vector3.down, out val3, 14f, obstacleMask, (QueryTriggerInteraction)1))
					{
						val2.y = Mathf.Max(val2.y, val3.point.y + 1.1f + num17 * 0.5f);
					}
					val2.y += num14;
					Vector3 val4 = val2 - position;
					val4.y = 0f;
					Quaternion rot = Quaternion.AngleAxis((float)num12 * rowSlant, Vector3.up) * Quaternion.LookRotation(val4, Vector3.up);
					Placement result = Placer.FloatAt(val2, rot, live.Text.LocalSize, live.Text.LocalLineHeight, walking: true);
					if (!result.Valid)
					{
						if (rejects.Length < 900)
						{
							rejects.Append(" | ").Append((num12 > 0) ? "R" : "L").Append(num15.ToString("0"))
								.Append(": ")
								.Append(result.Why);
						}
						continue;
					}
					live.WalkRow = true;
					live.WalkSide = num12;
					walkSide = num12;
					result.Why = "walk " + ((num12 > 0) ? "right" : "left") + " along " + num15.ToString("0.0") + " (" + magnitude.ToString("0.0") + " m/s, open " + open.ToString("0.0") + ")";
					return result;
				}
			}
		}
		Log("walk row: no spot for line " + live.Index + " (speed " + magnitude.ToString("0.0") + ", along " + num3.ToString("0") + ", halfW " + num8.ToString("0.00") + ", uOff " + num11.ToString("0.00") + ", open " + open.ToString("0.00") + ")" + rejects);
		return default;
	}

	private void Apply(Live live, Placement p)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		live.P = p;
		live.FaceRot = p.Rotation;
		live.Text.Solid = p.Surface;
		live.Scale = p.WorldLineHeight / Mathf.Max(0.0001f, live.Text.LocalLineHeight) * ((live.Index == -2) ? 1.6f : 1f);
		live.Pos = p.Position;
		Camera val = ((World != null) ? World.Camera : null);
		if ((Object)(object)val != (Object)null)
		{
			live.CamLocal = ((Component)val).transform.InverseTransformPoint(p.Position);
		}
		live.Phase = (float)Mathf.Abs(live.Index) * 1.7f % 6.2832f;
		Transform transform = ((Component)live.Text).transform;
		transform.position = p.Position;
		transform.rotation = p.Rotation;
		transform.localScale = Vector3.one * live.Scale;
	}

	private void Tick(Camera cam)
	{
		watch.Restart();
		TickLines(cam);
		double totalMilliseconds = watch.Elapsed.TotalMilliseconds;
		if (Lives.Count > 0)
		{
			TickMs += totalMilliseconds;
			TickFrames++;
			if (totalMilliseconds > TickMaxMs)
			{
				TickMaxMs = totalMilliseconds;
			}
		}
	}

	private void TickLines(Camera cam)
	{
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		float unscaledTime = Time.unscaledTime;
		long songMs = lastPos;
		MusicPlayer instance = MusicPlayer.Instance;
		float num = (((Object)(object)instance != (Object)null && PulseAmount > 0f) ? instance.Bass : 0f);
		LyricText.Beat = Mathf.Clamp01(num * PulseAmount);
		for (int num2 = Lives.Count - 1; num2 >= 0; num2--)
		{
			Live live = Lives[num2];
			if ((Object)(object)live.Text == (Object)null)
			{
				Lives.RemoveAt(num2);
				continue;
			}
			if (!live.Placed)
			{
				if ((Object)(object)cam == (Object)null || live.Fading)
				{
					Object.Destroy((Object)(object)((Component)live.Text).gameObject);
					Lives.RemoveAt(num2);
					continue;
				}
				Place(live, cam);
			}
			Transform transform = ((Component)live.Text).transform;
			if (live.Index == -2 && Plugin.WaitingDots != null && !Plugin.WaitingDots.Value && !live.Fading)
			{
				StartFade(live);
			}
			float num3 = 1f;
			if (live.Fading)
			{
				float num4 = (unscaledTime - live.FadeStart) / 0.5f;
				if (num4 >= 1f)
				{
					Object.Destroy((Object)(object)((Component)live.Text).gameObject);
					Lives.RemoveAt(num2);
					continue;
				}
				num3 = 1f - num4;
				if (live.Index == -2)
				{
					live.Drift = num4 * 0.5f;
				}
			}
			else
			{
				num3 = Mathf.Clamp01((unscaledTime - live.Born) / 0.15f);
			}
			live.Text.FadeAlpha = ((live.Index == -2) ? num3 : 1f);
			live.Text.IntroT = unscaledTime - live.Born;
			live.Text.OutroT = (live.Fading ? (unscaledTime - live.FadeStart) : (-1f));
			if ((Object)(object)cam != (Object)null)
			{
				if (live.GlideStart >= 0f)
				{
					float num5 = Mathf.Clamp01((unscaledTime - live.GlideStart) / 0.35f);
					float num6 = 1f - (1f - num5) * (1f - num5) * (1f - num5);
					live.Pos = Vector3.LerpUnclamped(live.GlideFrom, live.GlideTo, num6);
					transform.rotation = Quaternion.Slerp(live.RotFrom, live.RotTo, num6);
					if (num5 >= 1f)
					{
						live.GlideStart = -1f;
					}
				}
				else if (!live.P.Surface && FacePlayer)
				{
					transform.rotation = Quaternion.Slerp(transform.rotation, live.FaceRot, 1f - Mathf.Exp((0f - Time.unscaledDeltaTime) * 10f));
				}
				if (FollowView && !live.P.Surface && !live.Fading && live.GlideStart < 0f && live.P.Why != "fallback")
				{
					live.Pos = Vector3.Lerp(live.Pos, ((Component)cam).transform.TransformPoint(live.CamLocal), 1f - Mathf.Exp((0f - Time.unscaledDeltaTime) * 9f));
				}
				if (!live.P.Surface && live.GlideStart < 0f)
				{
					float d = Mathf.Max(0.8f, Vector3.Distance(((Component)cam).transform.position, live.Pos));
					float num7 = ((live.Index == -2) ? 1.6f : 1f) / Mathf.Max(0.0001f, live.Text.LocalLineHeight);
					float num8 = Placer.LineHeightAt(d) * num7 * live.SizeBoost;
					if (!FollowView && !live.WalkRow)
					{
						num8 = Mathf.Min(live.P.WorldLineHeight * num7, num8 * 1.6f);
					}
					live.Scale = Mathf.Lerp(live.Scale, num8, 1f - Mathf.Exp((0f - Time.unscaledDeltaTime) * 6f));
				}
				live.PulseW = Mathf.MoveTowards(live.PulseW, (live == Active && !live.Fading && live.Index >= 0) ? 1f : 0f, Time.unscaledDeltaTime / 0.35f);
				live.Text.Focus = live.PulseW;
				transform.localScale = Vector3.one * (live.Scale * (1f + 0.07f * PulseAmount * num * live.PulseW) * live.Text.LineScale);
				float num9 = (live.P.Surface ? 0f : (Mathf.Sin(unscaledTime * 0.9f + live.Phase) * 0.07f));
				transform.position = live.Pos + transform.up * ((num9 + live.Drift) * live.P.WorldLineHeight);
				if (Plugin.WallPull != null && Plugin.WallPull.Value && !live.P.Surface && live.GlideStart < 0f)
				{
					WallPull(live, cam, unscaledTime);
					live.Text.Pulled = live.WallRatio < 0.98f;
				}
				else
				{
					live.WallRatio = 1f;
					live.WallHasDrawn = false;
					live.Text.Pulled = false;
				}
				if (unscaledTime - live.LastCheck > 0.1f)
				{
					live.LastCheck = unscaledTime;
					Check(live, cam, unscaledTime);
				}
				float num10 = 1f - (World.Climbing ? 0.75f : 0.5f) * Mathf.Clamp01(live.Eval.Crosshair * 1.6f);
				live.Text.YieldAlpha = Mathf.MoveTowards(live.Text.YieldAlpha, num10, Time.unscaledDeltaTime * 3f);
				if (live.Text.ShowGhost)
				{
					GhostFrames++;
				}
			}
			if (live.Index == -2)
			{
				live.Text.AnimateDots(live.DotProgress, live.DotLeftMs);
			}
			else
			{
				live.Text.Animate(songMs);
			}
		}
	}

	private void Check(Live l, Camera cam, float now)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)l.Text).transform;
		l.Eval = Placer.Evaluate(transform.position, transform.rotation, l.HalfWorld);
		l.Text.ShowGhost = l.Eval.Occlusion > 0.05f || (!l.Eval.Behind && l.P.Why == "fallback");
		if (WallBetween(l, cam))
		{
			l.Text.ShowGhost = false;
		}
		if (!l.P.Surface && FacePlayer && l.GlideStart < 0f && !l.WalkRow)
		{
			l.FaceRot = FaceTurn(l, cam);
		}
		if (l.Fading || (l != Active && l != Upcoming) || l.GlideStart >= 0f || !FollowView)
		{
			return;
		}
		if (l.Eval.Occlusion >= 0.4f)
		{
			if (l.OccludedSince < 0f)
			{
				l.OccludedSince = now;
			}
		}
		else
		{
			l.OccludedSince = -1f;
		}
		if (l.Eval.OnScreen < 0.4f || l.Eval.Behind)
		{
			if (l.OffSince < 0f)
			{
				l.OffSince = now;
			}
		}
		else
		{
			l.OffSince = -1f;
		}
		float num = (l.P.Surface ? 0.5f : (Placer.S.MinFloatDistance * 0.75f));
		bool flag = !Style.Smoke && l.Eval.Distance < num;
		bool flag2 = l.OccludedSince >= 0f && now - l.OccludedSince > (LyricText.GhostAvailable ? 0.25f : 0.12f);
		bool flag3 = l.OffSince >= 0f && now - l.OffSince > 0.4f;
		if ((flag | flag2 | flag3) && !(now - l.LastMove < 0.8f))
		{
			MusicPlayer instance = MusicPlayer.Instance;
			if (flag || !((Object)(object)instance != (Object)null) || l.Index < 0 || l.Text.Line.EndMs - instance.PositionMs >= 1200)
			{
				LyricDirector lyricDirector = this;
				Live l2 = l;
				Camera cam2 = cam;
				string why;
				if (flag)
				{
					why = "too close";
				}
				else
				{
					why = (flag2 ? "hidden" : "off screen");
				}
				lyricDirector.Relocate(l2, cam2, why);
			}
		}
	}

	internal Quaternion FaceTurn(Live l, Camera cam)
	{
		Quaternion want = ((Component)cam).transform.rotation;
		Vector3 anchor = (l.WallHasDrawn ? l.WallDrawn : l.Pos);
		float ratio = (l.WallHasDrawn ? l.WallRatio : 1f);
		Vector2 halfWorld = l.HalfWorld;
		Vector3 val2 = new Vector3(halfWorld.x * 1.02f * ratio, halfWorld.y * 1.02f * ratio, 0.06f);
		int obstacleMask = World.ObstacleMask;
		if (!Physics.CheckBox(anchor, val2, want, obstacleMask, (QueryTriggerInteraction)1))
		{
			return want;
		}
		for (float num = 0.9f; num >= 0.79f; num -= 0.1f)
		{
			Quaternion val3 = Quaternion.Slerp(l.P.Rotation, want, num);
			if (!Physics.CheckBox(anchor, val2, val3, obstacleMask, (QueryTriggerInteraction)1))
			{
				return val3;
			}
		}
		return want;
	}

	private static readonly float[] WallOffsets = new float[5] { -1f, -0.5f, 0f, 0.5f, 1f };

	private bool WallBetween(Live l, Camera cam)
	{
		if (Plugin.WallPull == null || !Plugin.WallPull.Value || l == null || (Object)(object)cam == (Object)null)
		{
			return false;
		}
		Vector3 origin = ((Component)cam).transform.position;
		Vector3 centre = (l.WallHasDrawn ? l.WallDrawn : l.Pos);
		float half = l.HalfWorld.x * (l.WallHasDrawn ? l.WallRatio : 1f) * 0.95f;
		Vector3 right = ((Component)l.Text).transform.right;
		for (int i = 0; i < WallOffsets.Length; i++)
		{
			Vector3 delta = centre + right * (WallOffsets[i] * half) - origin;
			float full = delta.magnitude;
			if (full < 0.5f)
			{
				continue;
			}
			RaycastHit hit;
			if (Physics.SphereCast(origin, 0.16f, delta / full, out hit, full + 0.16f, World.ObstacleMask, (QueryTriggerInteraction)1) && hit.distance < full - 0.05f)
			{
				return true;
			}
		}
		return false;
	}

	private void WallPull(Live live, Camera cam, float now)
	{
		Transform tr = ((Component)live.Text).transform;
		Vector3 origin = ((Component)cam).transform.position;
		Vector3 delta = tr.position - origin;
		float full = delta.magnitude;
		if (full < 0.5f)
		{
			return;
		}
		Vector3 dir = delta / full;
		if (now >= live.WallNextProbe)
		{
			live.WallNextProbe = now + 0.1f;
			float target = full;
			RaycastHit hit;
			if (Physics.SphereCast(origin, 0.16f, dir, out hit, full + 0.16f, World.ObstacleMask, (QueryTriggerInteraction)1) && hit.distance < full - 0.05f)
			{
				target = hit.distance - 0.16f - 0.22f;
				if (target < 0.6f)
				{
					target = Mathf.Max(0.35f, hit.distance - 0.18f);
				}
				target = Mathf.Min(target, full);
			}
			if (Physics.CheckSphere(origin, 0.3f, World.ObstacleMask, (QueryTriggerInteraction)1))
			{
				target = Mathf.Min(target, 0.85f);
			}
			live.WallTarget = target;
		}
		float want = ((live.WallTarget > 0.01f) ? live.WallTarget : full);
		if (live.WallDist <= 0.01f)
		{
			live.WallDist = want;
		}
		else
		{
			float k = ((want < live.WallDist) ? 20f : 4f);
			live.WallDist = Mathf.Lerp(live.WallDist, want, 1f - Mathf.Exp(0f - k * Time.unscaledDeltaTime));
			if (Mathf.Abs(live.WallDist - want) < 0.01f)
			{
				live.WallDist = want;
			}
		}
		if (live.WallDist < full - 0.02f)
		{
			float ratio = live.WallDist / full;
			Vector3 bob = (tr.position - live.Pos) * ratio;
			tr.position = origin + dir * live.WallDist + bob;
			tr.localScale *= ratio;
			live.WallRatio = ratio;
		}
		else
		{
			live.WallRatio = 1f;
		}
		live.WallDrawn = tr.position;
		live.WallHasDrawn = true;
	}

	private void Relocate(Live l, Camera cam, string why)
	{
		if (WallBetween(l, cam))
		{
			return;
		}
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		Placer.Others.Clear();
		foreach (Live life in Lives)
		{
			if (life != l && !life.Fading && life.Eval.OnScreen > 0.2f)
			{
				Placer.Others.Add(life.Eval.Viewport);
			}
		}
		Placer.FlowTarget = null;
		Placement p = Placer.Solve(l.Text.LocalSize, l.Text.LocalLineHeight, l.P);
		l.LastMove = Time.unscaledTime;
		l.OccludedSince = (l.OffSince = -1f);
		if (!p.Valid)
		{
			return;
		}
		bool flag = !l.Eval.Behind && p.Surface == l.P.Surface && Vector2.Distance(p.Viewport.center, l.Eval.Viewport.center) < 0.18f;
		Log("move line " + l.Index + " (" + why + ") -> " + p.Why);
		if (flag)
		{
			Transform transform = ((Component)l.Text).transform;
			l.GlideFrom = l.Pos;
			l.RotFrom = transform.rotation;
			l.P = p;
			l.Scale = p.WorldLineHeight / Mathf.Max(0.0001f, l.Text.LocalLineHeight);
			transform.localScale = Vector3.one * l.Scale;
			l.GlideTo = p.Position;
			l.RotTo = p.Rotation;
			l.FaceRot = p.Rotation;
			l.Text.Solid = p.Surface;
			l.CamLocal = ((Component)cam).transform.InverseTransformPoint(p.Position);
			l.GlideStart = Time.unscaledTime;
			Moves++;
			return;
		}
		StartFade(l);
		GameObject val = new GameObject("AoenMusicPlayer Lyric " + l.Index);
		val.transform.SetParent(((Component)this).transform, false);
		LyricText lyricText = val.AddComponent<LyricText>();
		lyricText.Setup(l.Text.Line, Style);
		Live live = new Live
		{
			Text = lyricText,
			Index = l.Index,
			Placed = true,
			Born = Time.unscaledTime,
			LastMove = Time.unscaledTime,
			DotProgress = l.DotProgress,
			DotLeftMs = l.DotLeftMs
		};
		Apply(live, p);
		live.Eval = Placer.Evaluate(val.transform.position, val.transform.rotation, live.HalfWorld);
		Lives.Add(live);
		if (Active == l)
		{
			Active = live;
		}
		if (Upcoming == l)
		{
			Upcoming = live;
		}
		CrossFades++;
	}

	private void OnDisable()
	{
		foreach (Live life in Lives)
		{
			if ((Object)(object)life.Text != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)life.Text).gameObject);
			}
		}
		Lives.Clear();
		Active = null;
		Upcoming = null;
		lastIndex = -1;
	}
}
