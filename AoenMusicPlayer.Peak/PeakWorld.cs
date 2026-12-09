using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using AoenMusicPlayer.UnityLayer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AoenMusicPlayer.Peak;

internal class PeakWorld : ILyricWorld
{
	private static readonly FieldInfo TerrainMapMask = AccessTools.Field(typeof(HelperFunctions), "terrainMapMask");

	private static readonly FieldInfo DefaultMask = AccessTools.Field(typeof(HelperFunctions), "DefaultMask");

	private int mask;

	internal bool? ClimbingOverride;

	internal static RectTransform NowPlayingCard;

	private float nextScan;

	private readonly List<Rect> screenUi = new List<Rect>();

	internal static Canvas OwnPanelCanvas;

	private Graphic[] pending;

	private int pendingAt;

	private bool scannedOnce;

	private readonly List<Rect> scanning = new List<Rect>();

	internal double ScanMs;

	internal int Scans;

	private readonly Stopwatch scanWatch = new Stopwatch();

	internal static readonly List<LyricText.Capsule> TestBodies = new List<LyricText.Capsule>();

	private static readonly Vector3[] corners = new Vector3[4];

	public Camera Camera
	{
		get
		{
			MainCamera instance = MainCamera.instance;
			if (!((Object)(object)instance != (Object)null))
			{
				return null;
			}
			return ((Component)instance).GetComponent<Camera>();
		}
	}

	public int ObstacleMask
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (mask != 0)
			{
				return mask;
			}
			int num = 0;
			try
			{
				LayerMask val;
				if (TerrainMapMask != null)
				{
					int num2 = num;
					val = (LayerMask)TerrainMapMask.GetValue(null);
					num = num2 | val.value;
				}
				if (DefaultMask != null)
				{
					int num3 = num;
					val = (LayerMask)DefaultMask.GetValue(null);
					num = num3 | val.value;
				}
			}
			catch
			{
			}
			if (num == 0)
			{
				num = -5 & ~LayerMask.GetMask(new string[1] { "Character" });
			}
			mask = num;
			return mask;
		}
	}

	public bool Climbing
	{
		get
		{
			if (ClimbingOverride.HasValue)
			{
				return ClimbingOverride.Value;
			}
			Character localCharacter = Character.localCharacter;
			if ((Object)(object)localCharacter != (Object)null && (Object)(object)localCharacter.data != (Object)null)
			{
				if (!localCharacter.data.isClimbing && !localCharacter.data.isRopeClimbing)
				{
					return localCharacter.data.isVineClimbing;
				}
				return true;
			}
			return false;
		}
	}

	internal int ScreenUiCount => screenUi.Count;

	public void CollectAvoid(List<Rect> hud, List<Rect> people)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		GUIManager instance = GUIManager.instance;
		if ((Object)(object)instance != (Object)null)
		{
			if ((Object)(object)instance.bar != (Object)null)
			{
				Transform transform = ((Component)instance.bar).transform;
				AddUi(hud, (RectTransform)(object)((transform is RectTransform) ? transform : null));
			}
			if (instance.items != null)
			{
				InventoryItemUI[] items = instance.items;
				foreach (InventoryItemUI val in items)
				{
					if ((Object)(object)val != (Object)null)
					{
						Transform transform2 = ((Component)val).transform;
						AddUi(hud, (RectTransform)(object)((transform2 is RectTransform) ? transform2 : null));
					}
				}
			}
			if ((Object)(object)instance.backpack != (Object)null)
			{
				Transform transform3 = ((Component)instance.backpack).transform;
				AddUi(hud, (RectTransform)(object)((transform3 is RectTransform) ? transform3 : null));
			}
			if ((Object)(object)instance.temporaryItem != (Object)null)
			{
				Transform transform4 = ((Component)instance.temporaryItem).transform;
				AddUi(hud, (RectTransform)(object)((transform4 is RectTransform) ? transform4 : null));
			}
			if ((Object)(object)instance.interactName != (Object)null)
			{
				Transform transform5 = instance.interactName.transform;
				AddUi(hud, (RectTransform)(object)((transform5 is RectTransform) ? transform5 : null));
			}
		}
		if ((Object)(object)NowPlayingCard != (Object)null)
		{
			AddUi(hud, NowPlayingCard);
		}
		if (!scannedOnce)
		{
			ScanScreenUi();
			nextScan = Time.unscaledTime + 10f;
		}
		hud.AddRange(screenUi);
		if (Climbing)
		{
			hud.Add(new Rect(0f, 0f, 0.3f, 0.36f));
			hud.Add(new Rect(0.7f, 0f, 0.3f, 0.36f));
		}
		Camera camera = Camera;
		if ((Object)(object)camera == (Object)null)
		{
			return;
		}
		Character localCharacter = Character.localCharacter;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if ((Object)(object)allCharacter == (Object)null || (Object)(object)allCharacter == (Object)(object)localCharacter)
			{
				continue;
			}
			Vector3 head = allCharacter.Head;
			Vector3 val2 = allCharacter.Center - Vector3.up * 0.9f;
			Vector3 val3 = ((Component)camera).transform.right * 0.45f;
			Vector3 val4 = camera.WorldToViewportPoint(head + Vector3.up * 0.25f + val3);
			Vector3 val5 = camera.WorldToViewportPoint(val2 - val3);
			if (!(val4.z <= 0f) && !(val5.z <= 0f))
			{
				Rect item = Rect.MinMaxRect(Mathf.Min(val4.x, val5.x), Mathf.Min(val4.y, val5.y), Mathf.Max(val4.x, val5.x), Mathf.Max(val4.y, val5.y));
				if (!(item.xMax < 0f) && !(item.xMin > 1f) && !(item.yMax < 0f) && !(item.yMin > 1f))
				{
					people.Add(item);
				}
			}
		}
	}

	internal void Tick()
	{
		scanWatch.Restart();
		if (pending == null)
		{
			if (Time.unscaledTime < nextScan)
			{
				return;
			}
			nextScan = Time.unscaledTime + 10f;
			pending = Object.FindObjectsByType<Graphic>((FindObjectsSortMode)0);
			pendingAt = 0;
			scanning.Clear();
			Scans++;
		}
		else
		{
			ScanSlice(120);
		}
		ScanMs += scanWatch.Elapsed.TotalMilliseconds;
	}

	private void ScanScreenUi()
	{
		pending = Object.FindObjectsByType<Graphic>((FindObjectsSortMode)0);
		pendingAt = 0;
		scanning.Clear();
		ScanSlice(int.MaxValue);
	}

	private void ScanSlice(int count)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)Math.Min(pending.Length, (long)pendingAt + (long)count);
		while (pendingAt < num && scanning.Count <= 300)
		{
			Graphic val = pending[pendingAt];
			if (!((Object)(object)val == (Object)null) && ((Behaviour)val).isActiveAndEnabled && !(val.color.a < 0.1f))
			{
				Canvas canvas = val.canvas;
				if (!((Object)(object)canvas == (Object)null) && ((Behaviour)canvas).isActiveAndEnabled)
				{
					Canvas rootCanvas = canvas.rootCanvas;
					if ((int)rootCanvas.renderMode != 2 && (!((Object)(object)OwnPanelCanvas != (Object)null) || !((Object)(object)rootCanvas == (Object)(object)OwnPanelCanvas) || (!((Object)(object)NowPlayingCard == (Object)null) && ((Component)val).transform.IsChildOf((Transform)(object)NowPlayingCard))))
					{
						TMP_Text val2 = (TMP_Text)(object)((val is TMP_Text) ? val : null);
						if (val2 == null || !string.IsNullOrWhiteSpace(val2.text))
						{
							Image val3 = (Image)(object)((val is Image) ? val : null);
							if ((val3 == null || !((Object)(object)val3.sprite == (Object)null) || !(((Graphic)val3).color.a < 0.3f)) && ScreenRect(val.rectTransform, rootCanvas, out var result) && !(result.width * result.height > 0.2f))
							{
								CanvasGroup componentInParent = ((Component)val).GetComponentInParent<CanvasGroup>();
								if (!((Object)(object)componentInParent != (Object)null) || !(componentInParent.alpha < 0.1f))
								{
									scanning.Add(result);
								}
							}
						}
					}
				}
			}
			pendingAt++;
		}
		if (pendingAt >= pending.Length || scanning.Count > 300)
		{
			screenUi.Clear();
			screenUi.AddRange(scanning);
			pending = null;
			scannedOnce = true;
		}
	}

	public void CollectBodies(List<LyricText.Capsule> bodies)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!((Object)(object)allCharacter == (Object)null) && !((Object)(object)allCharacter.data == (Object)null) && !allCharacter.data.dead)
			{
				bodies.Add(new LyricText.Capsule
				{
					A = allCharacter.Center - Vector3.up * 0.75f,
					B = allCharacter.Head + Vector3.up * 0.15f,
					R = 0.4f
				});
			}
		}
		Camera camera = Camera;
		if ((Object)(object)camera != (Object)null)
		{
			bodies.Add(new LyricText.Capsule
			{
				A = ((Component)camera).transform.position,
				B = ((Component)camera).transform.position,
				R = 0.3f
			});
		}
		bodies.AddRange(TestBodies);
	}

	internal static void AddUi(List<Rect> list, RectTransform rt)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)rt == (Object)null || !((Component)rt).gameObject.activeInHierarchy)
		{
			return;
		}
		Canvas componentInParent = ((Component)rt).GetComponentInParent<Canvas>();
		if (!((Object)(object)componentInParent == (Object)null) && ((Behaviour)componentInParent).enabled)
		{
			componentInParent = componentInParent.rootCanvas;
			CanvasGroup componentInParent2 = ((Component)rt).GetComponentInParent<CanvasGroup>();
			if ((!((Object)(object)componentInParent2 != (Object)null) || !(componentInParent2.alpha < 0.05f)) && ScreenRect(rt, componentInParent, out var result))
			{
				list.Add(result);
			}
		}
	}

	private static bool ScreenRect(RectTransform rt, Canvas canvas, out Rect result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		result = default;
		Camera val = (((int)canvas.renderMode == 0) ? null : canvas.worldCamera);
		rt.GetWorldCorners(corners);
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		for (int i = 0; i < 4; i++)
		{
			Vector2 val2 = RectTransformUtility.WorldToScreenPoint(val, corners[i]);
			num = Mathf.Min(num, val2.x);
			num3 = Mathf.Max(num3, val2.x);
			num2 = Mathf.Min(num2, val2.y);
			num4 = Mathf.Max(num4, val2.y);
		}
		float num5 = Mathf.Max(1, Screen.width);
		float num6 = Mathf.Max(1, Screen.height);
		Rect val3 = Rect.MinMaxRect(num / num5, num2 / num6, num3 / num5, num4 / num6);
		if (val3.width <= 0f || val3.height <= 0f || val3.width > 0.95f)
		{
			return false;
		}
		result = Rect.MinMaxRect(val3.xMin - 0.01f, val3.yMin - 0.01f, val3.xMax + 0.01f, val3.yMax + 0.01f);
		return true;
	}
}
