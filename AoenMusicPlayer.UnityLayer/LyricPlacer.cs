using System;
using System.Collections.Generic;
using System.Text;
using AoenMusicPlayer.Peak;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public class LyricPlacer
{
	private static bool WallPullOn => Plugin.WallPull == null || Plugin.WallPull.Value;

	private readonly ILyricWorld world;

	public PlacerSettings S;

	private readonly Random rng = new Random();

	private readonly List<Rect> hud = new List<Rect>();

	private readonly List<Rect> people = new List<Rect>();

	public readonly List<Rect> Others = new List<Rect>();

	public Vector2? FlowTarget;

	public int LastCandidates;

	public int LastRejected;

	private static readonly float[] Us = new float[7] { 0.14f, 0.26f, 0.38f, 0.5f, 0.62f, 0.74f, 0.86f };

	private static readonly float[] Vs = new float[7] { 0.2f, 0.33f, 0.46f, 0.6f, 0.67f, 0.74f, 0.86f };

	public const float ReadingHeight = 0.71f;

	private const int MaxSpots = 64;

	private readonly int[] order = new int[64];

	private readonly float[] spotU = new float[64];

	private readonly float[] spotV = new float[64];

	private readonly float[] pre = new float[64];

	private readonly float[] preCentre = new float[64];

	private IComparer<int> cmp;

	public int LastSkipped;

	public const float WalkAim = 0.08f;

	private IComparer<int> byPre => cmp ?? (cmp = Comparer<int>.Create((int a, int b) => pre[a].CompareTo(pre[b])));

	public LyricPlacer(ILyricWorld world, PlacerSettings s)
	{
		this.world = world;
		S = s;
	}

	public float LineHeightAt(float d)
	{
		return 2f * d * Mathf.Tan(S.LineAngle * 0.5f * ((float)Math.PI / 180f));
	}

	public float LineFraction(Camera cam)
	{
		return Mathf.Tan(S.LineAngle * 0.5f * ((float)Math.PI / 180f)) / Mathf.Tan(Mathf.Max(1f, cam.fieldOfView) * 0.5f * ((float)Math.PI / 180f));
	}

	public Placement Solve(Vector2 localSize, float localLineHeight, Placement? current = null)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		Camera camera = world.Camera;
		Placement best = new Placement
		{
			Valid = false,
			Score = float.MaxValue
		};
		if ((Object)(object)camera == (Object)null)
		{
			return best;
		}
		hud.Clear();
		people.Clear();
		world.CollectAvoid(hud, people);
		LastCandidates = 0;
		LastRejected = 0;
		int obstacleMask = world.ObstacleMask;
		bool climbing = world.Climbing;
		float num = localSize.y / Mathf.Max(0.0001f, localLineHeight) * LineFraction(camera) * 0.5f;
		float num2 = localSize.x / Mathf.Max(0.0001f, localLineHeight) * LineFraction(camera) * 0.5f / Mathf.Max(0.1f, camera.aspect);
		int num3 = 0;
		float[] us = Us;
		foreach (float num4 in us)
		{
			float[] vs = Vs;
			foreach (float num5 in vs)
			{
				order[num3] = num3;
				spotU[num3] = num4;
				spotV[num3] = num5;
				pre[num3] = ScreenScore(new Rect(num4 - num2, num5 - num, num2 * 2f, num * 2f), climbing, surface: false, rectTerms: true);
				preCentre[num3] = ScreenScore(new Rect(num4 - 0.002f, num5 - 0.002f, 0.004f, 0.004f), climbing, surface: true, rectTerms: false);
				num3++;
			}
		}
		Array.Sort(order, 0, num3, byPre);
		LastSkipped = 0;
		RaycastHit val2 = default;
		RaycastHit hit = default;
		for (int k = 0; k < num3; k++)
		{
			int num6 = order[k];
			float num7 = spotU[num6];
			float num8 = spotV[num6];
			bool flag = pre[num6] - 0.75f < best.Score;
			bool flag2 = S.AllowSurface && preCentre[num6] - 0.5f + (climbing ? (-0.9f) : 0.1f) < best.Score;
			if (!flag && !flag2)
			{
				LastSkipped++;
				continue;
			}
			Ray val = camera.ViewportPointToRay(new Vector3(num7, num8, 0f));
			float num9 = Mathf.Min(0.35f, LineHeightAt(S.PreferredDistance) * 0.6f);
			float num10 = S.PreferredDistance;
			// 贴墙拉近开着时不再在放置阶段把歌词提前压到墙前，
			// 让「漂浮距离」真正决定放置距离，挡墙由每帧的拉近逻辑处理。
			if (!WallPullOn && Physics.SphereCast(val.origin + val.direction * 0.2f, num9, val.direction, out val2, S.PreferredDistance + 1f, obstacleMask, (QueryTriggerInteraction)1))
			{
				num10 = val2.distance + 0.2f - 0.6f;
			}
			if (flag)
			{
				if (num10 >= S.MinFloatDistance)
				{
					Consider(ref best, Float(camera, val, Mathf.Min(num10, S.PreferredDistance), localSize, localLineHeight, obstacleMask, climbing, current));
				}
				else
				{
					LastRejected++;
				}
			}
			if (flag2 && Physics.Raycast(val, out hit, S.MaxSurfaceDistance, obstacleMask, (QueryTriggerInteraction)1))
			{
				Consider(ref best, Surface(camera, val, hit, localSize, localLineHeight, obstacleMask, climbing, current));
			}
		}
		return best;
	}

	private float ScreenScore(Rect r, bool climbing, bool surface, bool rectTerms)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		float num = 5f * CrosshairPenalty(r, climbing);
		if (FlowTarget.HasValue)
		{
			num += 1.1f * Vector2.Distance(r.center, FlowTarget.Value);
		}
		if (!climbing)
		{
			num += (surface ? 0.8f : 1.8f) * Mathf.Max(0f, Mathf.Abs(r.center.y - 0.71f) - 0.04f);
		}
		float num2 = Mathf.Max(0f, Mathf.Abs(r.center.x - 0.5f) - 0.26f);
		float num3 = Mathf.Max(0f, Mathf.Max(0.24f - r.center.y, r.center.y - 0.8f));
		num += 6f * (num2 + num3);
		if (!rectTerms)
		{
			return num;
		}
		num += 12f * (1f - Fraction(r, new Rect(0.03f, 0.05f, 0.94f, 0.9f)));
		float num4 = 0f;
		foreach (Rect item in hud)
		{
			num4 += Fraction(r, item);
		}
		num += 6f * Mathf.Min(1f, num4);
		float num5 = 0f;
		foreach (Rect person in people)
		{
			num5 += Fraction(r, person);
		}
		num += 4f * Mathf.Min(1f, num5);
		float num6 = 0f;
		foreach (Rect other in Others)
		{
			num6 += Fraction(r, Inflate(other, 0.015f));
		}
		return num + 4f * Mathf.Min(1f, num6);
	}

	private void Consider(ref Placement best, Placement c)
	{
		if (!c.Valid)
		{
			LastRejected++;
			return;
		}
		LastCandidates++;
		if (c.Score < best.Score)
		{
			best = c;
		}
	}

	private Placement Float(Camera cam, Ray ray, float d, Vector2 size, float lh, int mask, bool climbing, Placement? cur)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		Placement result = new Placement
		{
			Surface = false,
			Distance = d
		};
		result.Position = ray.origin + ray.direction * d;
		result.WorldLineHeight = LineHeightAt(d);
		result.Rotation = ((Component)cam).transform.rotation;
		float num = result.WorldLineHeight / lh;
		Vector2 val = size * num * 0.5f;
		if (Physics.CheckBox(result.Position, new Vector3(val.x, val.y, 0.12f), result.Rotation, mask, (QueryTriggerInteraction)1))
		{
			return result;
		}
		if (!Rect(cam, result.Position, result.Rotation, val, out result.Viewport))
		{
			return result;
		}
		result.Occlusion = Occlusion(cam, result.Position, result.Rotation, val, mask, 0f);
		result.Valid = true;
		StringBuilder stringBuilder = new StringBuilder();
		float num2 = Common(result.Viewport, result.Occlusion, climbing, cur, surface: false, stringBuilder);
		float num3 = 0.6f * Mathf.Abs(d - S.PreferredDistance) / S.PreferredDistance;
		num2 += num3;
		stringBuilder.Append(" dist ").Append(num3.ToString("0.00"));
		if (!Physics.Raycast(result.Position, ray.direction, 80f, mask, (QueryTriggerInteraction)1))
		{
			num2 -= 0.2f;
			stringBuilder.Append(" sky -0.2");
		}
		result.Score = num2;
		result.Why = "float" + stringBuilder;
		return result;
	}

	private Placement Surface(Camera cam, Ray ray, RaycastHit hit, Vector2 size, float lh, int mask, bool climbing, Placement? cur)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		Placement result = new Placement
		{
			Surface = true,
			Distance = hit.distance,
			Normal = hit.normal
		};
		if (hit.distance < S.MinSurfaceDistance)
		{
			return result;
		}
		float num = Vector3.Dot(hit.normal, -ray.direction);
		if (num < 0.34f)
		{
			return result;
		}
		Vector3 normal = hit.normal;
		if (normal.y < -0.3f)
		{
			return result;
		}
		Vector3 val = Vector3.ProjectOnPlane(Vector3.up, normal);
		if (val.sqrMagnitude < 0.04f)
		{
			val = Vector3.ProjectOnPlane(((Component)cam).transform.up, normal);
		}
		val.Normalize();
		Quaternion val2 = Quaternion.LookRotation(-normal, val);
		result.WorldLineHeight = LineHeightAt(hit.distance);
		float num2 = result.WorldLineHeight / lh;
		Vector2 val3 = size * num2 * 0.5f;
		Vector3 val4 = val2 * Vector3.right;
		Vector3 position = ((Component)cam).transform.position;
		float num3 = 0f;
		int num4 = 0;
		int num5 = 0;
		RaycastHit val7 = default;
		for (int i = -2; i <= 2; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector3 val5 = hit.point + val4 * ((float)i * 0.5f * val3.x * 1.02f) + val * ((float)j * val3.y * 1.02f);
				Vector3 val6 = val5 - position;
				float magnitude = val6.magnitude;
				if (!Physics.Raycast(position, val6 / magnitude, out val7, magnitude + 1.2f, mask, (QueryTriggerInteraction)1))
				{
					num4++;
					continue;
				}
				float num6 = Vector3.Dot(val7.point - val5, normal);
				if (num6 > num3)
				{
					num3 = num6;
				}
				if (num6 < -0.8f)
				{
					num4++;
				}
				if (Vector3.Dot(val7.normal, normal) < 0.55f)
				{
					num5++;
				}
			}
		}
		if (num3 > 0.6f || num4 > 5)
		{
			return result;
		}
		result.Overhang = (float)num4 / 15f;
		result.Rotation = val2;
		float num7 = num3 + 0.05f + 0.008f * hit.distance;
		bool flag = false;
		int num8 = 0;
		while (num8 < 4 && !flag)
		{
			result.Position = hit.point + normal * num7;
			flag = !Physics.CheckBox(result.Position, new Vector3(val3.x * 1.02f, val3.y * 1.02f, 0.025f), val2, mask, (QueryTriggerInteraction)1);
			num8++;
			num7 += 0.06f;
		}
		if (!flag)
		{
			return result;
		}
		if (!Rect(cam, result.Position, result.Rotation, val3, out result.Viewport))
		{
			return result;
		}
		result.Occlusion = Occlusion(cam, result.Position, result.Rotation, val3, mask, 0.02f);
		result.Valid = true;
		StringBuilder stringBuilder = new StringBuilder();
		float num9 = Common(result.Viewport, result.Occlusion, climbing, cur, surface: true, stringBuilder);
		float num10 = 1.5f * (1f - num);
		float num11 = 2f * result.Overhang + 0.6f * (float)num5 / 15f;
		float num12 = (climbing ? 2.5f : 4f);
		float num13 = 0.4f * Mathf.Min(1.5f, Mathf.Abs(hit.distance - num12) / num12);
		float num14 = (climbing ? (-0.9f) : 0.1f) + ((normal.y > 0.7f) ? 0.6f : 0f);
		num9 += num10 + num11 + num13 + num14;
		stringBuilder.Append(" graze ").Append(num10.ToString("0.00")).Append(" hang ")
			.Append(num11.ToString("0.00"))
			.Append(" dist ")
			.Append(num13.ToString("0.00"))
			.Append(" bias ")
			.Append(num14.ToString("0.00"));
		result.Score = num9;
		result.Why = "surface" + stringBuilder;
		return result;
	}

	private float Common(Rect r, float occlusion, bool climbing, Placement? cur, bool surface, StringBuilder why)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		float num = 12f * (1f - Fraction(b: new Rect(0.03f, 0.05f, 0.94f, 0.9f), a: r));
		float num2 = 5f * CrosshairPenalty(r, climbing);
		float num3 = 0f;
		foreach (Rect item in hud)
		{
			num3 += Fraction(r, item);
		}
		float num4 = 6f * Mathf.Min(1f, num3);
		float num5 = 0f;
		foreach (Rect person in people)
		{
			num5 += Fraction(r, person);
		}
		float num6 = 4f * Mathf.Min(1f, num5);
		float num7 = 0f;
		foreach (Rect other in Others)
		{
			num7 += Fraction(r, Inflate(other, 0.015f));
		}
		float num8 = 4f * Mathf.Min(1f, num7);
		float num9 = 8f * occlusion;
		float num10 = (FlowTarget.HasValue ? (1.1f * Vector2.Distance(r.center, FlowTarget.Value)) : 0f);
		float num11 = (climbing ? 0f : ((surface ? 0.8f : 1.8f) * Mathf.Max(0f, Mathf.Abs(r.center.y - 0.71f) - 0.04f)));
		float num12 = Mathf.Max(0f, Mathf.Abs(r.center.x - 0.5f) - 0.26f);
		float num13 = Mathf.Max(0f, Mathf.Max(0.24f - r.center.y, r.center.y - 0.8f));
		float num14 = 6f * (num12 + num13);
		float num15 = 0f;
		if (cur.HasValue && cur.Value.Valid && cur.Value.Surface == surface)
		{
			Placement value = cur.Value;
			if (Vector2.Distance(value.Viewport.center, r.center) < 0.08f)
			{
				num15 = -0.5f;
			}
		}
		float num16 = (float)rng.NextDouble() * 0.12f;
		float result = num + num2 + num4 + num6 + num8 + num9 + num10 + num11 + num14 + num15 + num16;
		why.Append(": off ").Append(num.ToString("0.00")).Append(" cross ")
			.Append(num2.ToString("0.00"))
			.Append(" hud ")
			.Append(num4.ToString("0.00"))
			.Append(" people ")
			.Append(num6.ToString("0.00"))
			.Append(" lines ")
			.Append(num8.ToString("0.00"))
			.Append(" occ ")
			.Append(num9.ToString("0.00"))
			.Append(" flow ")
			.Append(num10.ToString("0.00"))
			.Append(" home ")
			.Append(num11.ToString("0.00"))
			.Append(" edge ")
			.Append(num14.ToString("0.00"));
		return result;
	}

	public Placement FloatAt(Vector3 pos, Quaternion rot, Vector2 size, float lh, bool walking = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		Placement result = new Placement
		{
			Surface = false,
			Position = pos,
			Rotation = rot
		};
		Camera camera = world.Camera;
		if ((Object)(object)camera == (Object)null)
		{
			return result;
		}
		result.Distance = Vector3.Distance(((Component)camera).transform.position, pos);
		result.WorldLineHeight = LineHeightAt(result.Distance);
		Vector2 val = size * (result.WorldLineHeight / Mathf.Max(0.0001f, lh)) * 0.5f;
		int obstacleMask = world.ObstacleMask;
		if (Physics.CheckBox(pos, new Vector3(val.x, val.y, 0.12f), rot, obstacleMask, (QueryTriggerInteraction)1))
		{
			result.Why = "in rock";
			return result;
		}
		if (!Rect(camera, pos, rot, val, out result.Viewport))
		{
			result.Why = "behind";
			return result;
		}
		if (Fraction(result.Viewport, new Rect(0.03f, 0.08f, 0.94f, 0.84f)) < 0.97f)
		{
			result.Why = "off screen " + ((object)result.Viewport/*cast due to constrained. prefix*/).ToString();
			return result;
		}
		if (walking ? WalkAimOverlap(result.Viewport) : (CrosshairPenalty(result.Viewport, climbing: false) >= 1f))
		{
			result.Why = "aim " + ((object)result.Viewport/*cast due to constrained. prefix*/).ToString();
			return result;
		}
		float num = AvoidOverlap(result.Viewport);
		if (num > 0.2f)
		{
			result.Why = "hud " + num.ToString("0.00") + " " + ((object)result.Viewport/*cast due to constrained. prefix*/).ToString();
			return result;
		}
		foreach (Rect other in Others)
		{
			if (Fraction(result.Viewport, Inflate(other, 0.01f)) > 0.15f)
			{
				result.Why = "other line " + ((object)other/*cast due to constrained. prefix*/).ToString();
				return result;
			}
		}
		result.Occlusion = Occlusion(camera, pos, rot, val, obstacleMask, 0f);
		if (result.Occlusion > 0.12f)
		{
			result.Why = "hidden " + result.Occlusion.ToString("0.00");
			return result;
		}
		result.Valid = true;
		return result;
	}

	public Evaluation Evaluate(Vector3 pos, Quaternion rot, Vector2 halfWorld)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Evaluation result = default;
		Camera camera = world.Camera;
		if ((Object)(object)camera == (Object)null)
		{
			return result;
		}
		result.Distance = Vector3.Distance(((Component)camera).transform.position, pos);
		if (!Rect(camera, pos, rot, halfWorld, out result.Viewport))
		{
			result.Behind = true;
			return result;
		}
		result.OnScreen = Fraction(result.Viewport, new Rect(0f, 0f, 1f, 1f));
		result.Crosshair = CrosshairOverlap(result.Viewport, world.Climbing);
		result.Occlusion = Occlusion(camera, pos, rot, halfWorld, world.ObstacleMask, 0f);
		return result;
	}

	public static bool Rect(Camera cam, Vector3 pos, Quaternion rot, Vector2 half, out Rect r)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		r = default;
		Vector3 val = rot * Vector3.right * half.x;
		Vector3 val2 = rot * Vector3.up * half.y;
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < 4; i++)
		{
			Vector3 val3 = pos + (((i & 1) == 0) ? (-val) : val) + (((i & 2) == 0) ? (-val2) : val2);
			Vector3 val4 = cam.WorldToViewportPoint(val3);
			if (val4.z <= cam.nearClipPlane)
			{
				return false;
			}
			num = Mathf.Min(num, val4.x);
			num3 = Mathf.Max(num3, val4.x);
			num2 = Mathf.Min(num2, val4.y);
			num4 = Mathf.Max(num4, val4.y);
		}
		r = new Rect(num, num2, num3 - num, num4 - num2);
		return true;
	}

	public static float Occlusion(Camera cam, Vector3 pos, Quaternion rot, Vector2 half, int mask, float towardCam)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)cam).transform.position;
		Vector3 val = rot * Vector3.right;
		Vector3 val2 = rot * Vector3.up;
		int num = 0;
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector3 val3 = pos + val * ((float)i * half.x * 0.9f) + val2 * ((float)j * half.y * 0.85f) - position;
				float magnitude = val3.magnitude;
				if (Physics.Raycast(position, val3 / magnitude, magnitude - 0.05f - towardCam, mask, (QueryTriggerInteraction)1))
				{
					num++;
				}
			}
		}
		return (float)num / 9f;
	}

	private Vector2 CrossCentre(bool climbing)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0.5f, climbing ? 0.57f : 0.5f);
	}

	private Vector2 CrossRadii(bool climbing)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0.13f, climbing ? 0.21f : 0.11f);
	}

	private float CrosshairPenalty(Rect r, bool climbing)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = CrossCentre(climbing);
		Vector2 val2 = CrossRadii(climbing);
		float num = Mathf.Clamp(val.x, r.xMin, r.xMax);
		float num2 = Mathf.Clamp(val.y, r.yMin, r.yMax);
		float num3 = Sq((num - val.x) / val2.x) + Sq((num2 - val.y) / val2.y);
		if (!(num3 < 1f))
		{
			return Mathf.Exp((0f - (num3 - 1f)) * 3f);
		}
		return 1f;
	}

	public float CrosshairOverlap(Rect r, bool climbing)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = CrossCentre(climbing);
		Vector2 val2 = CrossRadii(climbing);
		return Fraction(new Rect(val.x - val2.x * 0.7f, val.y - val2.y * 0.7f, val2.x * 1.4f, val2.y * 1.4f), r);
	}

	private static bool WalkAimOverlap(Rect r)
	{
		if (r.xMax > 0.42000002f && r.xMin < 0.58f && r.yMax > 0.42000002f)
		{
			return r.yMin < 0.58f;
		}
		return false;
	}

	public bool TouchesCrosshair(Rect r, bool climbing)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CrosshairPenalty(r, climbing) >= 1f;
	}

	public float AvoidOverlap(Rect r)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		hud.Clear();
		people.Clear();
		world.CollectAvoid(hud, people);
		float num = 0f;
		foreach (Rect item in hud)
		{
			num += Fraction(r, item);
		}
		foreach (Rect person in people)
		{
			num += Fraction(r, person);
		}
		return Mathf.Min(1f, num);
	}

	private static float Sq(float x)
	{
		return x * x;
	}

	private static Rect Inflate(Rect r, float m)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(r.x - m, r.y - m, r.width + 2f * m, r.height + 2f * m);
	}

	public static float Fraction(Rect a, Rect b)
	{
		float num = a.width * a.height;
		if (num <= 1E-06f)
		{
			return 0f;
		}
		float num2 = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin);
		float num3 = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
		if (!(num2 <= 0f) && !(num3 <= 0f))
		{
			return num2 * num3 / num;
		}
		return 0f;
	}

	public static void BaselineSpot(Camera cam, Random r, out Vector3 pos, out Quaternion rot)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)cam).transform;
		float num = ((float)r.NextDouble() * 2f - 1f) * 30f;
		float num2 = 3f + (float)r.NextDouble() * 10f;
		Vector3 val = Quaternion.AngleAxis(num, Vector3.up) * Quaternion.AngleAxis(0f - num2, transform.right) * transform.forward;
		pos = transform.position + val.normalized * 10f;
		rot = Quaternion.LookRotation(pos - transform.position, Vector3.up);
	}
}
