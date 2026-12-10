using System;
using System.Collections.Generic;
using AoenMusicPlayer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace AoenMusicPlayer.UnityLayer;

public class LyricText : MonoBehaviour
{
	public struct Capsule
	{
		public Vector3 A;

		public Vector3 B;

		public float R;
	}

	private sealed class Block
	{
		public TextMeshPro Tmp;

		public TMP_MeshInfo[] Cache;

		public int N;

		public bool[] Vis;

		public int[] Mat;

		public int[] Vi;

		public int[] Src;

		public Vector3[] Centre;

		public float[] A;

		public float[] S;

		public float[] Cos;

		public float[] Sin;

		public Vector3[] Off;

		public float[] WRot;

		public float[] WX;

		public float[] WY;

		public float[] WS;

		public long WFrame = long.MinValue;

		public int WVersion = -1;

		public float[] SmokeD;

		public Vector3[] SmokeDir;

		public int Salt;
	}

	private sealed class Layer
	{
		public GameObject Root;

		public Mesh[] Mesh;

		public MeshRenderer[] R;

		public Vector3[][] V;

		public Color32[][] C;

		public Vector4[][] U;

		public int[] Vc;

		public int Copies;

		public bool Shown = true;

		public void Show(bool on)
		{
			if (Shown == on)
			{
				return;
			}
			Shown = on;
			for (int i = 0; i < R.Length; i++)
			{
				if ((Object)(object)R[i] != (Object)null)
				{
					((Renderer)R[i]).enabled = on;
				}
			}
		}

		public void Push(bool uv)
		{
			for (int i = 0; i < Mesh.Length; i++)
			{
				if (!((Object)(object)Mesh[i] == (Object)null))
				{
					Mesh[i].vertices = V[i];
					Mesh[i].colors32 = C[i];
					if (uv)
					{
						Mesh[i].SetUVs(0, U[i]);
					}
					Mesh[i].RecalculateBounds();
				}
			}
		}
	}

	private sealed class Variant
	{
		public Material Base;

		public Material Font;

		public Material Mat;
	}

	private sealed class Flat
	{
		public GameObject Go;

		public Mesh Mesh;

		public MeshRenderer R;

		public Vector3[] V;

		public Color32[] C;

		public bool Shown = true;

		public void Show(bool on)
		{
			if (Shown != on)
			{
				Shown = on;
				if ((Object)(object)R != (Object)null)
				{
					((Renderer)R).enabled = on;
				}
			}
		}

		public void Push()
		{
			Mesh.vertices = V;
			Mesh.colors32 = C;
			Mesh.RecalculateBounds();
		}
	}

	public static TMP_FontAsset Font;

	private static Material mainMat;

	private static Material ghostMat;

	private static Material overlayMat;

	private static Material sideMat;

	private static Material fillMat;

	private static Material trMat;

	private static Material softMat;

	private static Material haloMat;

	private static Material rimMat;

	private static Material plainMat;

	private static Color faceWas = Color.white;

	private static float dilateWas;

	private static float[] ratioWas = new float[3] { 1f, 1f, 1f };

	public static float Beat;

	public static Shader OverlayShader;

	public static bool UseOverlayGhost = true;

	public static bool MaterialDepthWorks;

	public static Func<string, string> Convert = (string s) => s;

	private static bool overlay;

	private static Material sourceOf;

	public LyricLine Line;

	public static readonly List<Capsule> Bodies = new List<Capsule>();

	private const float SmokeTouch = 0.3f;

	private const float SmokeOut = 0.18f;

	private const float SmokeBack = 1.8f;

	public float LocalLineHeight = 1f;

	public Vector2 LocalSize;

	public float FadeAlpha = 1f;

	public float YieldAlpha = 1f;

	public float IntroT = 10f;

	public float OutroT = -1f;

	public const float IntroSpread = 0.16f;

	public const float IntroDur = 0.3f;

	public const float OutroSpread = 0.14f;

	public const float OutroDur = 0.36f;

	public const float OutroTotal = 0.5f;

	public bool ShowGhost;

	public float Focus = 1f;

	public bool Solid;

	public const string DotsText = "●●●";

	public static int Skipped;

	public static int Updated;

	private Block main;

	private Block tr;

	private Layer fill;

	private Layer sides;

	private Layer ghost;

	private Layer trGhost;

	private Layer rim;

	private Layer under;

	private Layer softL;

	private Layer trSoft;

	private Layer shine;

	private Flat bar;

	private Flat scrim;

	private float[] appearMs;

	private float[] durMs;

	private float[] wipeAt;

	private float[] wipeDur;

	private float[] cP;

	private float[] cGlow;

	private float[] cSing;

	private float[] cSung;

	private float[] cTravel;

	private float[] cFlick;

	private float[] cS0;

	private float[] cS1;

	private float[] cOx;

	private float[] cQx0;

	private float[] cQx1;

	private float sEnd;

	private float wipeEndMs;

	private float sweep = float.NegativeInfinity;

	private float feather = 1f;

	private float em = 10f;

	private bool softEdge;

	private float doneFocus = -1f;

	private bool wordTimed;

	private LyricStyle style;

	private int seed;

	private float ghostLevel;

	private float gradMinX;

	private float gradSpanX = 1f;

	private float lineDurMs;

	private float singEndMs;

	private float firstAtMs;

	private bool isDots;

	private static LyricStyle lookOf;

	private static int lookVersion = -1;

	private static readonly List<Variant> variants = new List<Variant>();

	private static readonly int[] FontFloats = new int[5]
	{
		ShaderUtilities.ID_GradientScale,
		ShaderUtilities.ID_TextureWidth,
		ShaderUtilities.ID_TextureHeight,
		ShaderUtilities.ID_WeightNormal,
		ShaderUtilities.ID_WeightBold
	};

	private static TMP_FontAsset solidFor;

	private static Material solidFont;

	private static Vector4 solidUv;

	private static Vector4 solidUv1;

	private static bool solidOk;

	private long doneFrame = long.MinValue;

	private float doneOverall = -1f;

	private float doneRel;

	private int doneStyle = -1;

	private const float FocusIn = 0.5f;

	private float barY;

	private float now;

	private float dt;

	private float scatterSum;

	private int scatterN;

	private bool smokeLive;

	private const float SweepLead = 0.25f;

	private const int UnderCopies = 5;

	private static readonly float[] ShadeReach = new float[2] { 0.5f, 1f };

	private static readonly float[] ShadeShare = new float[2] { 0.55f, 0.45f };

	private static readonly float[] LightReach = new float[3] { 0.35f, 0.7f, 1f };

	private static readonly float[] LightShare = new float[3] { 0.5f, 0.3f, 0.2f };

	private const int ScrimSpokes = 24;

	public static bool GhostAvailable
	{
		get
		{
			if (!MaterialDepthWorks)
			{
				if (UseOverlayGhost)
				{
					return (Object)(object)OverlayShader != (Object)null;
				}
				return false;
			}
			return true;
		}
	}

	public float Scatter { get; private set; }

	public bool Pulled;

	public float LineScale { get; private set; } = 1f;

	public static string ShaderName
	{
		get
		{
			if (!((Object)(object)Font != (Object)null) || !((Object)(object)((TMP_Asset)Font).material != (Object)null))
			{
				return "?";
			}
			return ((Object)((TMP_Asset)Font).material.shader).name;
		}
	}

	public float Revealed { get; private set; }

	private float IntroTotal
	{
		get
		{
			if (style.Intro != LyricIntro.Focus)
			{
				return ((style.Intro == LyricIntro.Type) ? 0.39999998f : 0.16f) + 0.3f;
			}
			return 0.55f;
		}
	}

	public static void PrepareMaterials(LyricStyle style)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		if ((Object)(object)Font == (Object)null)
		{
			return;
		}
		if ((Object)(object)mainMat != (Object)null && (Object)(object)sourceOf == (Object)(object)((TMP_Asset)Font).material)
		{
			ApplyLook(style);
			return;
		}
		sourceOf = ((TMP_Asset)Font).material;
		variants.Clear();
		mainMat = new Material(((TMP_Asset)Font).material)
		{
			name = "AoenMusicPlayer Lyric"
		};
		SetZTest(mainMat, (CompareFunction)4);
		sideMat = new Material(((TMP_Asset)Font).material)
		{
			name = "AoenMusicPlayer Lyric Side"
		};
		fillMat = new Material(((TMP_Asset)Font).material)
		{
			name = "AoenMusicPlayer Lyric Sung"
		};
		SetZTest(fillMat, (CompareFunction)4);
		ghostMat = new Material(((TMP_Asset)Font).material)
		{
			name = "AoenMusicPlayer Lyric Ghost"
		};
		SetZTest(ghostMat, (CompareFunction)5);
		OverlayShader = Shader.Find(((Object)((TMP_Asset)Font).material.shader).name + " Overlay") ?? Shader.Find("TextMeshPro/Mobile/Distance Field Overlay") ?? Shader.Find("TextMeshPro/Distance Field Overlay");
		if (UseOverlayGhost && (Object)(object)OverlayShader != (Object)null)
		{
			ghostMat.shader = OverlayShader;
			ghostMat.CopyPropertiesFromMaterial(((TMP_Asset)Font).material);
		}
		overlayMat = null;
		faceWas = (((TMP_Asset)Font).material.HasProperty(ShaderUtilities.ID_FaceColor) ? ((TMP_Asset)Font).material.GetColor(ShaderUtilities.ID_FaceColor) : Color.white);
		dilateWas = (((TMP_Asset)Font).material.HasProperty(ShaderUtilities.ID_FaceDilate) ? ((TMP_Asset)Font).material.GetFloat(ShaderUtilities.ID_FaceDilate) : 0f);
		ratioWas = new float[3]
		{
			((TMP_Asset)Font).material.GetFloat(ShaderUtilities.ID_ScaleRatio_A),
			((TMP_Asset)Font).material.GetFloat(ShaderUtilities.ID_ScaleRatio_B),
			((TMP_Asset)Font).material.GetFloat(ShaderUtilities.ID_ScaleRatio_C)
		};
		trMat = new Material(((TMP_Asset)Font).material)
		{
			name = "AoenMusicPlayer Lyric Translation"
		};
		SetZTest(trMat, (CompareFunction)4);
		softMat = Plain("AoenMusicPlayer Lyric Soft", 0.62f);
		haloMat = Plain("AoenMusicPlayer Lyric Halo", 1f);
		rimMat = Plain("AoenMusicPlayer Lyric Rim", 0.12f);
		plainMat = Plain("AoenMusicPlayer Lyric Flat", 0f);
		solidFor = null;
		lookOf = null;
		ApplyLook(style);
	}

	private static Material Plain(string name, float softness)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		Material val = new Material(((TMP_Asset)Font).material)
		{
			name = name
		};
		SetZTest(val, (CompareFunction)4);
		val.DisableKeyword(ShaderUtilities.Keyword_Underlay);
		val.DisableKeyword(ShaderUtilities.Keyword_Glow);
		val.DisableKeyword(ShaderUtilities.Keyword_Outline);
		val.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
		val.SetFloat(ShaderUtilities.ID_OutlineSoftness, softness);
		return val;
	}

	private static void ApplyLook(LyricStyle style)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		if (lookOf == style && lookVersion == style.Version)
		{
			return;
		}
		lookOf = style;
		lookVersion = style.Version;
		bool flag = style.Skin == LyricSkin.Hollow;
		bool flag2 = style.ShadowSize > 0.001f;
		float num = Mathf.Clamp(style.Weight, -0.4f, 0.7f);
		Material[] array = new Material[2] { mainMat, trMat };
		foreach (Material val in array)
		{
			val.EnableKeyword(ShaderUtilities.Keyword_Underlay);
			val.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.03f, 0.025f, 0.02f, (((Object)(object)val == (Object)(object)mainMat) & flag2) ? 0f : Mathf.Clamp01(style.Shadow)));
			val.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
			val.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, 0f);
			val.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.38f);
			val.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.42f);
		}
		array = new Material[5] { mainMat, trMat, fillMat, ghostMat, overlayMat };
		foreach (Material val2 in array)
		{
			if (!((Object)(object)val2 == (Object)null))
			{
				float num2 = ((((Object)(object)val2 == (Object)(object)mainMat) & flag) ? Mathf.Clamp(0.22f + style.Outline, 0f, 0.6f) : Mathf.Clamp(style.Outline, 0f, 0.4f));
				Color val3 = ((((Object)(object)val2 == (Object)(object)mainMat) & flag) ? style.Color : style.OutlineColor);
				val3.a = 1f;
				if (num2 > 0.001f)
				{
					val2.EnableKeyword(ShaderUtilities.Keyword_Outline);
					val2.SetFloat(ShaderUtilities.ID_OutlineWidth, num2);
					val2.SetColor(ShaderUtilities.ID_OutlineColor, val3);
				}
				else
				{
					val2.DisableKeyword(ShaderUtilities.Keyword_Outline);
					val2.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
				}
			}
		}
		Color val4 = faceWas;
		if (flag)
		{
			val4.a = 0f;
		}
		mainMat.SetColor(ShaderUtilities.ID_FaceColor, val4);
		if ((Object)(object)overlayMat != (Object)null)
		{
			overlayMat.SetColor(ShaderUtilities.ID_FaceColor, val4);
		}
		array = new Material[6] { mainMat, fillMat, ghostMat, overlayMat, sideMat, softMat };
		foreach (Material val5 in array)
		{
			if ((Object)(object)val5 != (Object)null)
			{
				val5.SetFloat(ShaderUtilities.ID_FaceDilate, dilateWas + num);
			}
		}
		rimMat.SetFloat(ShaderUtilities.ID_FaceDilate, Mathf.Min(0.8f, dilateWas + num + 0.32f));
		if (flag || Mathf.Abs(num) > 0.001f)
		{
			Ratios(mainMat);
			if ((Object)(object)overlayMat != (Object)null)
			{
				Ratios(overlayMat);
			}
		}
		else
		{
			array = new Material[2] { mainMat, overlayMat };
			foreach (Material val6 in array)
			{
				if (!((Object)(object)val6 == (Object)null))
				{
					val6.SetFloat(ShaderUtilities.ID_ScaleRatio_A, ratioWas[0]);
					val6.SetFloat(ShaderUtilities.ID_ScaleRatio_B, ratioWas[1]);
					val6.SetFloat(ShaderUtilities.ID_ScaleRatio_C, ratioWas[2]);
				}
			}
		}
		mainMat.DisableKeyword(ShaderUtilities.Keyword_Glow);
		if (style.Glow)
		{
			fillMat.EnableKeyword(ShaderUtilities.Keyword_Glow);
			fillMat.SetColor(ShaderUtilities.ID_GlowColor, style.GlowColor);
			fillMat.SetFloat(ShaderUtilities.ID_GlowOuter, 0.45f);
			fillMat.SetFloat(ShaderUtilities.ID_GlowInner, 0.05f);
			fillMat.SetFloat(ShaderUtilities.ID_GlowPower, 0.75f);
			fillMat.SetFloat(ShaderUtilities.ID_GlowOffset, 0f);
		}
		else
		{
			fillMat.DisableKeyword(ShaderUtilities.Keyword_Glow);
		}
		array = new Material[7] { fillMat, sideMat, ghostMat, softMat, haloMat, rimMat, plainMat };
		for (int i = 0; i < array.Length; i++)
		{
			Ratios(array[i]);
		}
		foreach (Variant variant in variants)
		{
			Fill(variant);
		}
	}

	private static void Ratios(Material m)
	{
		try
		{
			ShaderUtilities.UpdateShaderRatios(m);
		}
		catch
		{
		}
	}

	private static void SetZTest(Material m, CompareFunction f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		m.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, (float)f);
		m.SetFloat("_ZTest", (float)f);
	}

	private static void Fill(Variant v)
	{
		if ((Object)(object)v.Mat == (Object)null || (Object)(object)v.Base == (Object)null || (Object)(object)v.Font == (Object)null)
		{
			return;
		}
		v.Mat.CopyPropertiesFromMaterial(v.Base);
		v.Mat.shaderKeywords = v.Base.shaderKeywords;
		v.Mat.SetTexture(ShaderUtilities.ID_MainTex, v.Font.GetTexture(ShaderUtilities.ID_MainTex));
		int[] fontFloats = FontFloats;
		foreach (int num in fontFloats)
		{
			if (v.Font.HasProperty(num))
			{
				v.Mat.SetFloat(num, v.Font.GetFloat(num));
			}
		}
		Ratios(v.Mat);
	}

	private static Material VariantFor(Material baseMat, Material fontMat)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		if ((Object)(object)fontMat == (Object)null || (Object)(object)baseMat == (Object)null)
		{
			return baseMat;
		}
		if ((Object)(object)fontMat.GetTexture(ShaderUtilities.ID_MainTex) == (Object)(object)baseMat.GetTexture(ShaderUtilities.ID_MainTex))
		{
			return baseMat;
		}
		for (int num = variants.Count - 1; num >= 0; num--)
		{
			Variant variant = variants[num];
			if ((Object)(object)variant.Mat == (Object)null || (Object)(object)variant.Font == (Object)null)
			{
				variants.RemoveAt(num);
			}
			else if ((Object)(object)variant.Base == (Object)(object)baseMat && (Object)(object)variant.Font == (Object)(object)fontMat)
			{
				return variant.Mat;
			}
		}
		Variant variant2 = new Variant
		{
			Base = baseMat,
			Font = fontMat,
			Mat = new Material(baseMat)
			{
				name = ((Object)baseMat).name + " (" + ((Object)fontMat).name + ")"
			}
		};
		if ((Object)(object)baseMat.shader != (Object)(object)variant2.Mat.shader)
		{
			variant2.Mat.shader = baseMat.shader;
		}
		Fill(variant2);
		variants.Add(variant2);
		return variant2.Mat;
	}

	public static void SetOverlay(bool on)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if ((Object)(object)mainMat == (Object)null)
		{
			return;
		}
		if ((Object)(object)overlayMat == (Object)null)
		{
			overlayMat = new Material(mainMat)
			{
				name = "AoenMusicPlayer Lyric Overlay"
			};
			SetZTest(overlayMat, (CompareFunction)8);
			if (UseOverlayGhost && (Object)(object)OverlayShader != (Object)null)
			{
				overlayMat.shader = OverlayShader;
				overlayMat.CopyPropertiesFromMaterial(mainMat);
			}
		}
		overlay = on;
	}

	public static void ResetMaterials()
	{
		mainMat = null;
		ghostMat = null;
		overlayMat = null;
		fillMat = null;
		sideMat = null;
		sourceOf = null;
		trMat = null;
		softMat = null;
		haloMat = null;
		rimMat = null;
		plainMat = null;
		solidFor = null;
		lookOf = null;
		variants.Clear();
	}

	private TextMeshPro MakeText(string name, Material mat)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(((Component)this).transform, false);
		TextMeshPro val2 = val.AddComponent<TextMeshPro>();
		((TMP_Text)val2).font = Font;
		((TMP_Text)val2).fontSharedMaterial = mat;
		((TMP_Text)val2).fontSize = 10f;
		((TMP_Text)val2).alignment = (TextAlignmentOptions)514;
		((TMP_Text)val2).textWrappingMode = (TextWrappingModes)0;
		((TMP_Text)val2).overflowMode = (TextOverflowModes)0;
		((TMP_Text)val2).richText = false;
		if (style.Bold || style.Italic)
		{
			((TMP_Text)val2).fontStyle = (FontStyles)((style.Bold ? 1 : 0) | (style.Italic ? 2 : 0));
		}
		if (style.Spacing != 0f)
		{
			((TMP_Text)val2).characterSpacing = style.Spacing;
		}
		((TMP_Text)val2).rectTransform.sizeDelta = new Vector2(200f, 20f);
		((TMP_Text)val2).rectTransform.pivot = new Vector2(0.5f, 0.5f);
		return val2;
	}

	private Block MakeBlock(TextMeshPro t, int salt)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		TMP_TextInfo textInfo = ((TMP_Text)t).textInfo;
		int characterCount = textInfo.characterCount;
		Block block = new Block
		{
			Tmp = t,
			Cache = textInfo.CopyMeshInfoVertexData(),
			N = characterCount,
			Salt = salt,
			Vis = new bool[characterCount],
			Mat = new int[characterCount],
			Vi = new int[characterCount],
			Src = new int[characterCount],
			Centre = new Vector3[characterCount],
			A = new float[characterCount],
			S = new float[characterCount],
			Cos = new float[characterCount],
			Sin = new float[characterCount],
			Off = new Vector3[characterCount],
			WRot = new float[characterCount],
			WX = new float[characterCount],
			WY = new float[characterCount],
			WS = new float[characterCount],
			SmokeD = new float[characterCount],
			SmokeDir = new Vector3[characterCount]
		};
		for (int i = 0; i < characterCount; i++)
		{
			TMP_CharacterInfo val = textInfo.characterInfo[i];
			int materialReferenceIndex = val.materialReferenceIndex;
			int vertexIndex = val.vertexIndex;
			Vector3[] array = ((materialReferenceIndex < block.Cache.Length) ? block.Cache[materialReferenceIndex].vertices : null);
			block.Vis[i] = val.isVisible && array != null && vertexIndex + 3 < array.Length;
			block.Mat[i] = materialReferenceIndex;
			block.Vi[i] = vertexIndex;
			block.Src[i] = val.index;
			block.S[i] = 1f;
			block.Cos[i] = 1f;
			block.WS[i] = 1f;
			if (block.Vis[i])
			{
				block.Centre[i] = (array[vertexIndex] + array[vertexIndex + 2]) * 0.5f;
			}
		}
		return block;
	}

	private Layer MakeLayer(string name, Block b, Material baseMat, int copies, int order, float z)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		TMP_TextInfo textInfo = ((TMP_Text)b.Tmp).textInfo;
		int num = Mathf.Min(textInfo.meshInfo.Length, b.Cache.Length);
		Layer layer = new Layer
		{
			Copies = copies,
			Mesh = new Mesh[num],
			R = new MeshRenderer[num],
			V = new Vector3[num][],
			C = new Color32[num][],
			U = new Vector4[num][],
			Vc = new int[num]
		};
		layer.Root = new GameObject(name);
		layer.Root.transform.SetParent(b.Tmp.transform, false);
		layer.Root.transform.localPosition = new Vector3(0f, 0f, z);
		layer.Root.layer = ((Component)b.Tmp).gameObject.layer;
		Material[] array = null;
		try
		{
			array = ((TMP_Text)b.Tmp).fontSharedMaterials;
		}
		catch
		{
		}
		List<Vector4> list = new List<Vector4>();
		for (int i = 0; i < num; i++)
		{
			int vertexCount = textInfo.meshInfo[i].vertexCount;
			Vector3[] vertices = b.Cache[i].vertices;
			Vector4[] uvs = b.Cache[i].uvs0;
			if (vertexCount <= 0 || vertices == null || uvs == null || vertices.Length < vertexCount || uvs.Length < vertexCount)
			{
				continue;
			}
			layer.Vc[i] = vertexCount;
			int num2 = vertexCount * copies;
			Vector3[] array2 = new Vector3[num2];
			Color32[] array3 = new Color32[num2];
			Vector4[] array4 = new Vector4[num2];
			Vector3[] array5 = new Vector3[num2];
			Vector4[] array6 = new Vector4[num2];
			list.Clear();
			Mesh mesh = textInfo.meshInfo[i].mesh;
			if ((Object)(object)mesh != (Object)null)
			{
				mesh.GetUVs(1, list);
			}
			int[] array7 = new int[num2 / 4 * 6];
			for (int j = 0; j < copies; j++)
			{
				for (int k = 0; k < vertexCount; k++)
				{
					int num3 = j * vertexCount + k;
					array2[num3] = vertices[k];
					array4[num3] = uvs[k];
					array5[num3] = new Vector3(0f, 0f, -1f);
					if (k < list.Count)
					{
						array6[num3] = list[k];
					}
				}
			}
			for (int l = 0; l < num2 / 4; l++)
			{
				int num4 = l * 6;
				int num5 = (array7[num4] = l * 4);
				array7[num4 + 1] = num5 + 1;
				array7[num4 + 2] = num5 + 2;
				array7[num4 + 3] = num5 + 2;
				array7[num4 + 4] = num5 + 3;
				array7[num4 + 5] = num5;
			}
			Mesh val = new Mesh
			{
				name = name
			};
			val.MarkDynamic();
			val.vertices = array2;
			val.SetUVs(0, array4);
			val.SetUVs(1, array6);
			val.normals = array5;
			val.colors32 = array3;
			val.triangles = array7;
			GameObject val2 = new GameObject(name + " " + i);
			val2.transform.SetParent(layer.Root.transform, false);
			val2.layer = layer.Root.layer;
			val2.AddComponent<MeshFilter>().sharedMesh = val;
			MeshRenderer val3 = val2.AddComponent<MeshRenderer>();
			Material fontMat = ((array != null && i < array.Length) ? array[i] : textInfo.meshInfo[i].material);
			((Renderer)val3).sharedMaterial = VariantFor(baseMat, fontMat);
			((Renderer)val3).sortingOrder = order;
			((Renderer)val3).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)val3).receiveShadows = false;
			((Renderer)val3).lightProbeUsage = (LightProbeUsage)0;
			((Renderer)val3).reflectionProbeUsage = (ReflectionProbeUsage)0;
			layer.Mesh[i] = val;
			layer.R[i] = val3;
			layer.V[i] = array2;
			layer.C[i] = array3;
			layer.U[i] = array4;
		}
		return layer;
	}

	private void OnDestroy()
	{
		Layer[] array = new Layer[9] { fill, sides, ghost, trGhost, rim, under, softL, trSoft, shine };
		foreach (Layer layer in array)
		{
			if (layer == null)
			{
				continue;
			}
			Mesh[] mesh = layer.Mesh;
			foreach (Mesh val in mesh)
			{
				if ((Object)(object)val != (Object)null)
				{
					Object.Destroy((Object)(object)val);
				}
			}
		}
		Flat[] array2 = new Flat[2] { bar, scrim };
		foreach (Flat flat in array2)
		{
			if (flat != null && (Object)(object)flat.Mesh != (Object)null)
			{
				Object.Destroy((Object)(object)flat.Mesh);
			}
		}
	}

	private Layer Ensure(Layer l, bool want, string name, Block b, Material mat, int copies, int order, float z)
	{
		if (!want || (Object)(object)mat == (Object)null || b == null)
		{
			return l;
		}
		if (l != null && l.Copies == copies)
		{
			return l;
		}
		if (l != null)
		{
			Mesh[] mesh = l.Mesh;
			foreach (Mesh val in mesh)
			{
				if ((Object)(object)val != (Object)null)
				{
					Object.Destroy((Object)(object)val);
				}
			}
			Object.Destroy((Object)(object)l.Root);
		}
		return MakeLayer(name, b, mat, copies, order, z);
	}

	private bool PrepareSolid()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)solidFor == (Object)(object)Font)
		{
			return solidOk;
		}
		solidFor = Font;
		solidOk = false;
		GameObject val = new GameObject("Solid probe");
		val.transform.SetParent(((Component)this).transform, false);
		try
		{
			TextMeshPro val2 = val.AddComponent<TextMeshPro>();
			((TMP_Text)val2).font = Font;
			((TMP_Text)val2).fontSharedMaterial = plainMat;
			((TMP_Text)val2).fontSize = 10f;
			((TMP_Text)val2).richText = false;
			((TMP_Text)val2).text = "●";
			((TMP_Text)val2).ForceMeshUpdate(true, true);
			TMP_TextInfo textInfo = ((TMP_Text)val2).textInfo;
			if (textInfo.characterCount > 0 && textInfo.characterInfo[0].isVisible)
			{
				int materialReferenceIndex = textInfo.characterInfo[0].materialReferenceIndex;
				int vertexIndex = textInfo.characterInfo[0].vertexIndex;
				Vector4[] uvs = textInfo.meshInfo[materialReferenceIndex].uvs0;
				if (uvs != null && vertexIndex + 3 < uvs.Length)
				{
					solidUv = (uvs[vertexIndex] + uvs[vertexIndex + 2]) * 0.5f;
					List<Vector4> list = new List<Vector4>();
					if ((Object)(object)textInfo.meshInfo[materialReferenceIndex].mesh != (Object)null)
					{
						textInfo.meshInfo[materialReferenceIndex].mesh.GetUVs(1, list);
					}
					solidUv1 = ((vertexIndex < list.Count) ? list[vertexIndex] : Vector4.zero);
					Material[] fontSharedMaterials = ((TMP_Text)val2).fontSharedMaterials;
					solidFont = ((fontSharedMaterials != null && materialReferenceIndex < fontSharedMaterials.Length) ? fontSharedMaterials[materialReferenceIndex] : textInfo.meshInfo[materialReferenceIndex].material);
					solidOk = (Object)(object)solidFont != (Object)null;
				}
			}
		}
		catch
		{
			solidOk = false;
		}
		Object.Destroy((Object)(object)val);
		return solidOk;
	}

	private Flat MakeFlat(string name, Transform parent, int verts, int[] tris, int order, float z)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		if ((Object)(object)plainMat == (Object)null || !PrepareSolid())
		{
			return null;
		}
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = new Vector3(0f, 0f, z);
		val.layer = ((Component)main.Tmp).gameObject.layer;
		Vector3[] array = new Vector3[verts];
		Color32[] array2 = new Color32[verts];
		Vector4[] array3 = new Vector4[verts];
		Vector4[] array4 = new Vector4[verts];
		Vector3[] array5 = new Vector3[verts];
		for (int i = 0; i < verts; i++)
		{
			array3[i] = solidUv;
			array4[i] = solidUv1;
			array5[i] = new Vector3(0f, 0f, -1f);
		}
		Mesh val2 = new Mesh
		{
			name = name
		};
		val2.MarkDynamic();
		val2.vertices = array;
		val2.SetUVs(0, array3);
		val2.SetUVs(1, array4);
		val2.normals = array5;
		val2.colors32 = array2;
		val2.triangles = tris;
		val.AddComponent<MeshFilter>().sharedMesh = val2;
		MeshRenderer val3 = val.AddComponent<MeshRenderer>();
		((Renderer)val3).sharedMaterial = VariantFor(plainMat, solidFont);
		((Renderer)val3).sortingOrder = order;
		((Renderer)val3).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val3).receiveShadows = false;
		((Renderer)val3).lightProbeUsage = (LightProbeUsage)0;
		((Renderer)val3).reflectionProbeUsage = (ReflectionProbeUsage)0;
		return new Flat
		{
			Go = val,
			Mesh = val2,
			R = val3,
			V = array,
			C = array2
		};
	}

	public void Setup(LyricLine line, LyricStyle style)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		Line = line;
		this.style = style;
		isDots = line.Text == "●●●";
		string text = (isDots ? line.Text : Same(line.Text, Convert(line.Text)));
		seed = line.Text.GetHashCode();
		TextMeshPro val = MakeText("Line", (overlay && (Object)(object)overlayMat != (Object)null) ? overlayMat : mainMat);
		if (isDots)
		{
			((TMP_Text)val).characterSpacing = 40f;
		}
		Layout(val, text);
		LocalLineHeight = ((((TMP_Text)val).textInfo.lineCount > 0) ? ((TMP_Text)val).textInfo.lineInfo[0].lineHeight : ((TMP_Text)val).fontSize);
		if (LocalLineHeight <= 0f)
		{
			LocalLineHeight = ((TMP_Text)val).fontSize;
		}
		Bounds textBounds = ((TMP_Text)val).textBounds;
		Vector2 val2 = (Vector2)(textBounds.size);
		float num = val2.x;
		float num2 = val2.y;
		if (style.Translation && !string.IsNullOrEmpty(line.Translation))
		{
			float num3 = Mathf.Clamp(style.TranslationScale, 0.4f, 1f);
			TextMeshPro val3 = MakeText("Translation", ((Object)(object)trMat != (Object)null) ? trMat : mainMat);
			Layout(val3, Convert(line.Translation), 15f * Mathf.Max(1f, 0.66f / num3) * (1f + 0.02f * Mathf.Max(0f, style.Spacing)));
			val3.transform.localScale = Vector3.one * num3;
			textBounds = ((TMP_Text)val3).textBounds;
			Vector2 val4 = (Vector2)(textBounds.size * num3);
			float num4 = LocalLineHeight * 0.15f;
			float num5 = 0f - (num2 / 2f + num4 + val4.y / 2f);
			float num6 = (num4 + val4.y) / 2f;
			val.transform.localPosition = new Vector3(0f, num6, 0f);
			val3.transform.localPosition = new Vector3(0f, num5 + num6, 0f);
			num = Mathf.Max(num, val4.x);
			num2 += num4 + val4.y;
			tr = MakeBlock(val3, 1000);
		}
		LocalSize = new Vector2(Mathf.Max(num, LocalLineHeight), Mathf.Max(num2, LocalLineHeight));
		main = MakeBlock(val, 0);
		int n = main.N;
		cP = new float[n];
		cGlow = new float[n];
		cSing = new float[n];
		cSung = new float[n];
		cTravel = new float[n];
		cFlick = new float[n];
		cS0 = new float[n];
		cS1 = new float[n];
		cOx = new float[n];
		cQx0 = new float[n];
		cQx1 = new float[n];
		em = ((TMP_Text)val).fontSize * (((TMP_Text)val).isOrthographic ? 1f : 0.1f);
		float num7 = 0f;
		for (int i = 0; i < n; i++)
		{
			TMP_CharacterInfo val5 = ((TMP_Text)val).textInfo.characterInfo[i];
			float num8 = Mathf.Max(0f, val5.xAdvance - val5.origin);
			cFlick[i] = 1f;
			cOx[i] = val5.origin;
			cS0[i] = num7;
			cS1[i] = num7 + Mathf.Max(0.001f, num8);
			if (main.Vis[i])
			{
				Vector3[] vertices = main.Cache[main.Mat[i]].vertices;
				cQx0[i] = vertices[main.Vi[i]].x;
				cQx1[i] = vertices[main.Vi[i] + 2].x;
			}
			num7 += num8;
		}
		sEnd = Mathf.Max(0.001f, num7);
		Bounds textBounds2 = ((TMP_Text)val).textBounds;
		gradMinX = textBounds2.min.x;
		gradSpanX = Mathf.Max(0.001f, textBounds2.size.x);
		barY = textBounds2.min.y - 0.1f * em;
		BuildTimes(line, text);
		SpreadWipe(text);
		lineDurMs = Mathf.Max(400f, (float)(line.EndMs - line.TimeMs));
		singEndMs = 0f;
		firstAtMs = float.MaxValue;
		for (int j = 0; j < appearMs.Length; j++)
		{
			singEndMs = Mathf.Max(singEndMs, appearMs[j] + Mathf.Max(durMs[j], 220f));
			firstAtMs = Mathf.Min(firstAtMs, appearMs[j]);
		}
		if (isDots)
		{
			AnimateDots(0f, 9999f);
		}
		else
		{
			Animate(line.TimeMs - 100000);
		}
	}

	private static string Same(string original, string converted)
	{
		if (converted == null || converted.Length != original.Length)
		{
			return original;
		}
		return converted;
	}

	public void DebugOnly(string keep)
	{
		Renderer[] componentsInChildren = ((Component)this).GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			val.forceRenderingOff = keep != null && !((Object)((Component)val).gameObject).name.StartsWith(keep) && (!((Object)(object)((Component)val).transform.parent != (Object)null) || !((Object)((Component)val).transform.parent).name.StartsWith(keep));
		}
	}

	public string Describe()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[18]
		{
			"em ",
			em.ToString(),
			" llh ",
			LocalLineHeight.ToString(),
			" barY ",
			barY.ToString(),
			" gradX ",
			gradMinX.ToString(),
			"+",
			gradSpanX.ToString(),
			" mainPos ",
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		string text;
		Vector3 val;
		if (main == null)
		{
			text = "-";
		}
		else
		{
			val = main.Tmp.transform.localPosition;
			text = val.ToString("F2");
		}
		array[11] = text;
		array[12] = " solidUv ";
		array[13] = solidUv.ToString("F4");
		array[14] = " uv1 ";
		array[15] = solidUv1.ToString("F4");
		array[16] = " solidMat ";
		array[17] = (((Object)(object)solidFont != (Object)null) ? ((Object)solidFont).name : "none");
		string text2 = string.Concat(array);
		if (bar != null)
		{
			text2 = text2 + " bar " + bar.V[0].ToString("F2") + " " + bar.V[2].ToString("F2") + " " + bar.V[6].ToString("F2") + " colours " + ((object)bar.C[0]/*cast due to constrained. prefix*/).ToString() + " " + ((object)bar.C[4]/*cast due to constrained. prefix*/).ToString() + " shown " + bar.Shown;
		}
		text2 = text2 + " soft " + softEdge + " sweep " + sweep.ToString("F2") + "/" + sEnd.ToString("F2") + " feather " + feather.ToString("F2") + " sung";
		for (int i = 0; i < cSung.Length; i++)
		{
			text2 = text2 + " " + cSung[i].ToString("F2") + ((i < cP.Length) ? ("|" + cP[i].ToString("F2")) : "");
		}
		if (fill != null)
		{
			text2 = text2 + " fill shown " + fill.Shown + " copies " + fill.Copies;
			for (int j = 0; j < fill.R.Length; j++)
			{
				MeshRenderer val2 = fill.R[j];
				if ((Object)(object)val2 == (Object)null)
				{
					text2 = text2 + " [r" + j + " null]";
					continue;
				}
				Material sharedMaterial = ((Renderer)val2).sharedMaterial;
				string[] array2 = new string[14]
				{
					text2,
					" [r",
					j.ToString(),
					" on ",
					((Renderer)val2).enabled.ToString(),
					"/",
					((Component)val2).gameObject.activeInHierarchy.ToString(),
					" order ",
					((Renderer)val2).sortingOrder.ToString(),
					" mat ",
					((Object)(object)sharedMaterial != (Object)null) ? (((Object)sharedMaterial).name + " q" + sharedMaterial.renderQueue + " face " + ((object)sharedMaterial.GetColor(ShaderUtilities.ID_FaceColor)/*cast due to constrained. prefix*/).ToString() + " kw " + string.Join(",", sharedMaterial.shaderKeywords) + " tex " + (((Object)(object)sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex) != (Object)null) ? ((Object)sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex)).name : "none")) : "none",
					" verts ",
					null,
					null
				};
				string text3;
				if (!((Object)(object)fill.Mesh[j] != (Object)null))
				{
					text3 = "-";
				}
				else
				{
					string text4 = fill.Mesh[j].vertexCount.ToString();
					Bounds bounds = fill.Mesh[j].bounds;
					val = bounds.size;
					text3 = text4 + " bounds " + val.ToString("F2");
				}
				array2[12] = text3;
				array2[13] = "]";
				text2 = string.Concat(array2);
			}
			MeshRenderer component = ((Component)main.Tmp).GetComponent<MeshRenderer>();
			if ((Object)(object)component != (Object)null)
			{
				text2 = text2 + " main order " + ((Renderer)component).sortingOrder + " q" + (((Object)(object)((Renderer)component).sharedMaterial != (Object)null) ? (((Renderer)component).sharedMaterial.renderQueue + " " + ((Object)((Renderer)component).sharedMaterial).name) : "-") + " tex " + (((Object)(object)((Renderer)component).sharedMaterial != (Object)null && (Object)(object)((Renderer)component).sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex) != (Object)null) ? ((Object)((Renderer)component).sharedMaterial.GetTexture(ShaderUtilities.ID_MainTex)).name : "none");
			}
			if (main.Vi.Length != 0 && main.Mat[0] < fill.V.Length && fill.V[main.Mat[0]] != null)
			{
				int num = main.Vi[0];
				text2 = text2 + " v0 " + fill.V[main.Mat[0]][num].ToString("F2") + " " + fill.V[main.Mat[0]][num + 2].ToString("F2") + " u0 " + fill.U[main.Mat[0]][num].ToString("F3") + " " + fill.U[main.Mat[0]][num + 2].ToString("F3");
			}
			if (main.Vi.Length != 0 && fill.C != null && main.Mat[0] < fill.C.Length && fill.C[main.Mat[0]] != null)
			{
				int num2 = main.Vi[0];
				Color32[] array3 = fill.C[main.Mat[0]];
				text2 = text2 + " c0 " + ((object)array3[num2]/*cast due to constrained. prefix*/).ToString() + " " + ((object)array3[num2 + 1]/*cast due to constrained. prefix*/).ToString();
			}
		}
		else
		{
			text2 += " fill none";
		}
		text2 = text2 + " colour " + ((object)style.Color/*cast due to constrained. prefix*/).ToString() + " grad0 " + ((style.Gradient != null && style.Gradient.Length != 0) ? ((object)style.Gradient[0]/*cast due to constrained. prefix*/).ToString() : "-");
		if (tr != null)
		{
			string[] array4 = new string[5] { text2, " trPos ", null, null, null };
			val = tr.Tmp.transform.localPosition;
			array4[2] = val.ToString("F2");
			array4[3] = " trLines ";
			array4[4] = ((TMP_Text)tr.Tmp).textInfo.lineCount.ToString();
			text2 = string.Concat(array4);
		}
		return text2;
	}

	public void BuildAll()
	{
		doneFrame = long.MinValue;
	}

	private void Layout(TextMeshPro t, string text, float widest = 15f)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)t).text = text;
		((TMP_Text)t).textWrappingMode = (TextWrappingModes)0;
		((TMP_Text)t).ForceMeshUpdate(true, true);
		float num = ((((TMP_Text)t).textInfo.lineCount > 0) ? ((TMP_Text)t).textInfo.lineInfo[0].lineHeight : ((TMP_Text)t).fontSize);
		float preferredWidth = ((TMP_Text)t).preferredWidth;
		float num2 = num * widest;
		if (preferredWidth > num2)
		{
			int num3 = Mathf.CeilToInt(preferredWidth / num2);
			((TMP_Text)t).rectTransform.sizeDelta = new Vector2(preferredWidth / (float)num3 + num * 1.2f, 20f);
			((TMP_Text)t).textWrappingMode = (TextWrappingModes)1;
			((TMP_Text)t).ForceMeshUpdate(true, true);
		}
	}

	private void BuildTimes(LyricLine line, string text)
	{
		appearMs = new float[Mathf.Max(1, text.Length)];
		durMs = new float[appearMs.Length];
		wordTimed = line.Words != null && line.Words.Count > 0;
		if (wordTimed)
		{
			List<int> list = new List<int>(text.Length + 4);
			int num = -1;
			int num2 = 0;
			for (int i = 0; i < line.Words.Count; i++)
			{
				string text2 = line.Words[i].Text;
				foreach (char c in text2)
				{
					if (num < 0 && !char.IsWhiteSpace(c))
					{
						num = num2;
					}
					list.Add(i);
					num2++;
				}
			}
			if (num < 0)
			{
				num = 0;
			}
			for (int k = 0; k < text.Length; k++)
			{
				if (list.Count <= 0)
				{
					break;
				}
				int index = Mathf.Clamp(k + num, 0, list.Count - 1);
				LyricWord lyricWord = line.Words[list[index]];
				appearMs[k] = Mathf.Max(0f, (float)(lyricWord.StartMs - line.TimeMs));
				durMs[k] = Mathf.Max(80f, (float)lyricWord.DurMs);
			}
			return;
		}
		List<KeyValuePair<int, int>> list2 = new List<KeyValuePair<int, int>>();
		int l = 0;
		while (l < text.Length)
		{
			if (char.IsWhiteSpace(text[l]))
			{
				l++;
				continue;
			}
			int num3 = l;
			if (text[l] >= '⺀')
			{
				l = Math.Min(text.Length, l + 2);
			}
			else
			{
				for (; l < text.Length && !char.IsWhiteSpace(text[l]) && text[l] < '⺀'; l++)
				{
				}
			}
			list2.Add(new KeyValuePair<int, int>(num3, l - num3));
		}
		float num4 = Mathf.Min(Mathf.Max(400f, (float)(line.EndMs - line.TimeMs)) * 0.7f, (float)list2.Count * 300f);
		for (int m = 0; m < list2.Count; m++)
		{
			float num5 = ((list2.Count > 1) ? (num4 * (float)m / (float)list2.Count) : 0f);
			for (int n = list2[m].Key; n < list2[m].Key + list2[m].Value; n++)
			{
				appearMs[n] = num5;
				durMs[n] = num4 / (float)Math.Max(1, list2.Count);
			}
		}
	}

	private void SpreadWipe(string text)
	{
		int num = appearMs.Length;
		wipeAt = new float[num];
		wipeDur = new float[num];
		wipeEndMs = 0f;
		int num2 = 0;
		while (num2 < num)
		{
			int i = num2;
			int num3 = 0;
			for (; i < num && appearMs[i] == appearMs[num2] && durMs[i] == durMs[num2]; i++)
			{
				if (i >= text.Length || !char.IsWhiteSpace(text[i]))
				{
					num3++;
				}
			}
			int num4 = 0;
			for (int j = num2; j < i; j++)
			{
				bool flag = j < text.Length && char.IsWhiteSpace(text[j]);
				wipeAt[j] = appearMs[num2] + ((num3 > 0) ? (durMs[num2] * (float)num4 / (float)num3) : 0f);
				wipeDur[j] = ((flag || num3 == 0) ? 0f : (durMs[num2] / (float)num3));
				if (!flag)
				{
					num4++;
					wipeEndMs = Mathf.Max(wipeEndMs, wipeAt[j] + wipeDur[j]);
				}
			}
			num2 = i;
		}
	}

	private static float OutBack(float x)
	{
		float num = Mathf.Clamp01(x) - 1f;
		return 1f + 2.25f * num * num * num + 1.25f * num * num;
	}

	private static float TravelCurve(float x)
	{
		if (!(x <= 0f))
		{
			if (!(x < 0.15f))
			{
				if (!(x < 0.6f))
				{
					if (!(x < 1.3f))
					{
						return 0f;
					}
					return 1f - (x - 0.6f) / 0.7f;
				}
				return 1f;
			}
			return x / 0.15f;
		}
		return 0f;
	}

	private static float Hash(int k, long frame, int salt, int seed)
	{
		long num = (long)((uint)k | ((ulong)(uint)seed << 32)) + (frame * -7046029254386353131L + salt * -3335678366873096957L);
		long num2 = (num ^ (num >>> 30)) * -4658895280553007687L;
		long num3 = (num2 ^ (num2 >>> 27)) * -7723592293110705685L;
		return (float)((ulong)(num3 ^ (num3 >>> 31)) >> 40) / 8388608f - 1f;
	}

	private static float Sine(float x)
	{
		if (!(x <= 0f))
		{
			if (!(x >= 1f))
			{
				return 0.5f - 0.5f * Mathf.Cos(x * (float)Math.PI);
			}
			return 1f;
		}
		return 0f;
	}

	private bool Settled(float rel, long frame, float overall)
	{
		if (IntroT < IntroTotal + 0.2f || OutroT >= 0f)
		{
			return false;
		}
		if (rel > -80f && rel < singEndMs + 700f)
		{
			return false;
		}
		if (frame != doneFrame || overall != doneOverall)
		{
			return false;
		}
		if (rel < 0f != doneRel < 0f)
		{
			return false;
		}
		if (doneStyle != style.Version)
		{
			return false;
		}
		if (Mathf.Abs(Focus - doneFocus) > 0.0005f)
		{
			return false;
		}
		if (style.Shine && rel >= 0f && Focus > 0.01f)
		{
			return false;
		}
		if (rel >= 0f && style.Fill == SungFill.Rainbow && style.Effect != LyricEffect.Pop)
		{
			return false;
		}
		if (Scatter > 0f || Mathf.Abs(ghostLevel - (ShowGhost ? 1f : 0f)) > 0.001f)
		{
			return false;
		}
		if (style.Smoke && !Solid && !Pulled && Bodies.Count > 0 && BodyNear(0.6f))
		{
			return false;
		}
		return true;
	}

	private bool BodyNear(float margin)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.position;
		float num = LocalSize.magnitude * 0.5f * ((Component)this).transform.lossyScale.x + margin;
		for (int i = 0; i < Bodies.Count; i++)
		{
			Capsule c = Bodies[i];
			Vector3 val = Closest(c, position) - position;
			if (val.sqrMagnitude < (num + c.R) * (num + c.R))
			{
				return true;
			}
		}
		return false;
	}

	private static Vector3 Closest(Capsule c, Vector3 p)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = c.B - c.A;
		float num = ((val.sqrMagnitude < 1E-06f) ? 0f : Mathf.Clamp01(Vector3.Dot(p - c.A, val) / val.sqrMagnitude));
		return c.A + val * num;
	}

	public void Animate(long songMs)
	{
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		if (main == null || isDots)
		{
			return;
		}
		float num = songMs - Line.TimeMs;
		now = Time.unscaledTime;
		dt = Time.unscaledDeltaTime;
		long frame = (style.Wiggle ? ((long)(now * (float)Mathf.Max(1, style.WiggleFps))) : 0);
		float num2 = Mathf.Clamp01(FadeAlpha) * Mathf.Clamp01(YieldAlpha);
		if (Settled(num, frame, num2))
		{
			Skipped++;
			return;
		}
		Updated++;
		doneFrame = frame;
		doneOverall = num2;
		doneRel = num;
		doneStyle = style.Version;
		doneFocus = Focus;
		scatterSum = 0f;
		scatterN = 0;
		smokeLive = Scatter > 0f || (style.Smoke && !Solid && !Pulled && Bodies.Count > 0 && BodyNear(1.2f));
		float num3 = 0f;
		float num4 = 1f;
		float localLineHeight = LocalLineHeight;
		if (style.Dof > 0f)
		{
			float num5 = Mathf.Min(1f, style.Dof);
			float num6 = 1f - Mathf.Clamp01(Focus);
			num3 = Mathf.Min(0.9f, 0.55f * style.Dof * num6);
			num2 *= 1f - 0.3f * num5 * num6;
			num4 *= 1f - 0.03f * num5 * num6;
		}
		if (style.Intro == LyricIntro.Focus && IntroT < 0.5f)
		{
			float num7 = Sine(IntroT / 0.5f);
			num2 *= num7;
			num3 = Mathf.Max(num3, 1f - num7);
			num4 *= Mathf.Lerp(0.95f, 1f, num7);
		}
		if (style.Outro == LyricOutro.Blur && OutroT >= 0f)
		{
			float num8 = Mathf.Clamp01(OutroT / 0.5f);
			num2 *= 1f - num8;
			num3 = Mathf.Max(num3, num8);
			num4 *= 1f + 0.04f * num8;
		}
		LineScale = num4;
		float num9 = ((num3 <= 0.001f) ? 0f : (num2 * Mathf.Pow(Mathf.Clamp01(num3), 0.7f)));
		float num10 = ((num3 <= 0.001f) ? num2 : (num2 * Mathf.Pow(1f - Mathf.Clamp01(num3), 1.5f)));
		bool flag = style.Effect != LyricEffect.Pop;
		softEdge = flag && style.Feather > 0.001f;
		Wiggles(main, frame);
		int shown = 0;
		int total = 0;
		bool anySung = false;
		ComputeMain(num, flag, ref shown, ref total, ref anySung);
		Revealed = ((total > 0) ? ((float)shown / (float)total) : 1f);
		ComputeSweep(num);
		WriteMain(num10, flag);
		bool flag2 = (flag & anySung) && num10 > 0.001f;
		int copies = ((!softEdge) ? 1 : 2);
		fill = Ensure(fill, flag2, "Sung", main, fillMat, copies, 2, -0.004f * localLineHeight);
		if (fill != null)
		{
			fill.Show(flag2);
			if (flag2)
			{
				WriteFill(fill, num10, rimLayer: false);
			}
		}
		bool flag3 = flag2 && style.Skin == LyricSkin.Neon;
		rim = Ensure(rim, flag3, "Rim", main, rimMat, copies, 1, -0.002f * localLineHeight);
		if (rim != null)
		{
			rim.Show(flag3);
			if (flag3)
			{
				WriteFill(rim, num10, rimLayer: true);
			}
		}
		bool flag4 = ((style.DepthLayers > 0) & anySung) && num10 > 0.001f && (Object)(object)sideMat != (Object)null;
		if (flag4 && (sides == null || sides.Copies != style.DepthLayers))
		{
			if (sides != null)
			{
				Mesh[] mesh = sides.Mesh;
				foreach (Mesh val in mesh)
				{
					if ((Object)(object)val != (Object)null)
					{
						Object.Destroy((Object)(object)val);
					}
				}
				Object.Destroy((Object)(object)sides.Root);
			}
			sides = MakeLayer("Side", main, sideMat, style.DepthLayers, -1, 0f);
		}
		if (sides != null)
		{
			sides.Show(flag4);
			if (flag4)
			{
				WriteSides(num10, flag);
			}
		}
		bool flag5 = style.Halo > 0.001f || style.HaloTravel > 0.001f;
		bool flag6 = style.ShadowSize > 0.001f && style.Shadow > 0.001f;
		bool flag7 = (flag5 | flag6) && num10 > 0.001f;
		under = Ensure(under, flag7, "Under", main, haloMat, 5, -3, 0.012f * localLineHeight);
		if (under != null)
		{
			under.Show(flag7);
			if (flag7)
			{
				WriteUnder(num10, flag5, flag6, num);
			}
		}
		bool flag8 = num9 > 0.001f;
		softL = Ensure(softL, flag8, "Soft", main, softMat, 1, 1, -0.001f * localLineHeight);
		if (softL != null)
		{
			softL.Show(flag8);
			if (flag8)
			{
				WriteSoft(softL, main, num9, num3, isMain: true, style.Color);
			}
		}
		bool flag9 = (style.Shine & flag & anySung) && num10 > 0.001f && num >= 0f && OutroT < 0f;
		shine = Ensure(shine, flag9, "Shine", main, plainMat, 2, 3, -0.006f * localLineHeight);
		if (shine != null)
		{
			shine.Show(flag9);
			if (flag9)
			{
				WriteShine(num10);
			}
		}
		Extras(num2, anySung);
		ghostLevel = Mathf.MoveTowards(ghostLevel, ShowGhost ? 1f : 0f, dt * 4f);
		bool flag10 = ghostLevel > 0.001f && GhostAvailable && (Object)(object)ghostMat != (Object)null && num2 > 0.001f;
		if (flag10 && ghost == null)
		{
			ghost = MakeLayer("Ghost", main, ghostMat, 1, 0, 0f);
		}
		if (ghost != null)
		{
			ghost.Show(flag10);
			if (flag10)
			{
				WriteGhost(num2 * style.GhostAlpha * ghostLevel, flag);
			}
		}
		if (tr != null)
		{
			Wiggles(tr, frame);
			ComputeFlat(tr, 0.1f);
			float translationAlpha = style.TranslationAlpha;
			WriteFlat(tr, translationAlpha * num10, style.TranslationColor);
			trSoft = Ensure(trSoft, flag8, "TranslationSoft", tr, softMat, 1, 1, -0.001f * localLineHeight);
			if (trSoft != null)
			{
				trSoft.Show(flag8);
				if (flag8)
				{
					WriteSoft(trSoft, tr, translationAlpha * num9, num3, isMain: false, style.TranslationColor);
				}
			}
			if (flag10 && trGhost == null)
			{
				trGhost = MakeLayer("TranslationGhost", tr, ghostMat, 1, 0, 0f);
			}
			if (trGhost != null)
			{
				trGhost.Show(flag10);
				if (flag10)
				{
					WriteFlatLayer(trGhost, tr, translationAlpha * num2 * style.GhostAlpha * ghostLevel, style.TranslationColor);
				}
			}
		}
		Scatter = ((scatterN > 0) ? (scatterSum / (float)scatterN) : 0f);
	}

	private void ComputeSweep(float rel)
	{
		Block block = main;
		if (!softEdge)
		{
			for (int i = 0; i < block.N; i++)
			{
				cSung[i] = cP[i];
			}
			sweep = float.NegativeInfinity;
			return;
		}
		float num = Mathf.Max(0.02f, style.Feather) * em;
		float num2 = float.NegativeInfinity;
		for (int j = 0; j < block.N; j++)
		{
			if (block.Vis[j])
			{
				int num3 = block.Src[j];
				if (num3 < 0)
				{
					num3 = 0;
				}
				else if (num3 >= wipeAt.Length)
				{
					num3 = wipeAt.Length - 1;
				}
				float num4 = wipeAt[num3];
				float num5 = Mathf.Max(1f, wipeDur[num3]);
				if (rel >= num4 + num5)
				{
					num2 = Mathf.Max(num2, cS1[j]);
				}
				else if (rel > num4)
				{
					num2 = Mathf.Max(num2, Mathf.Lerp(cS0[j], cS1[j], (rel - num4) / num5));
				}
			}
		}
		if (rel >= wipeEndMs)
		{
			num2 = sEnd + num * Mathf.Clamp01((rel - wipeEndMs) / 250f);
		}
		sweep = num2;
		feather = num;
		float num6 = num2 + 0.25f * num;
		for (int k = 0; k < block.N; k++)
		{
			cSung[k] = (float.IsNegativeInfinity(num2) ? 0f : Mathf.Clamp01((num6 - (cS0[k] + cS1[k]) * 0.5f) / num));
		}
	}

	private void Wiggles(Block b, long frame)
	{
		if (b.WFrame == frame && b.WVersion == style.Version)
		{
			return;
		}
		b.WFrame = frame;
		b.WVersion = style.Version;
		bool flag = style.Wiggle && style.WiggleAmount > 0.001f;
		float wiggleAmount = style.WiggleAmount;
		float localLineHeight = LocalLineHeight;
		for (int i = 0; i < b.N; i++)
		{
			if (!flag)
			{
				b.WRot[i] = 0f;
				b.WX[i] = 0f;
				b.WY[i] = 0f;
				b.WS[i] = 1f;
			}
			else
			{
				int k = i + b.Salt;
				b.WRot[i] = Hash(k, frame, 1, seed) * 4.5f * wiggleAmount;
				b.WX[i] = Hash(k, frame, 2, seed) * 0.025f * wiggleAmount * localLineHeight;
				b.WY[i] = Hash(k, frame, 3, seed) * 0.045f * wiggleAmount * localLineHeight;
				b.WS[i] = 1f + Hash(k, frame, 4, seed) * 0.05f * wiggleAmount;
			}
		}
	}

	private void Stagger(float u, int index, float delay, out float alpha, out float dy, out float scale, out float rot)
	{
		alpha = 1f;
		dy = 0f;
		scale = 1f;
		rot = 0f;
		float localLineHeight = LocalLineHeight;
		float num = ((style.Intro == LyricIntro.Type) ? 0.39999998f : 0.16f);
		float num2 = (IntroT - delay - u * num) / 0.3f;
		if (num2 < 1f)
		{
			float num3 = Mathf.Clamp01(num2);
			float num4 = num3 - 1f;
			float num5 = 1f + 2.70158f * num4 * num4 * num4 + 1.70158f * num4 * num4;
			switch (style.Intro)
			{
			case LyricIntro.Fade:
				alpha = num3 * num3 * (3f - 2f * num3);
				break;
			case LyricIntro.Zoom:
				alpha = Mathf.Clamp01(num3 * 1.8f);
				scale = 0.3f + 0.7f * num5;
				break;
			case LyricIntro.Drop:
			{
				float num6 = 1f - Mathf.Abs(Mathf.Cos(num3 * (float)Math.PI * 1.5f)) * (1f - num3) * (1f - num3);
				alpha = Mathf.Clamp01(num3 * 2.5f);
				dy = (1f - num6) * 0.7f * localLineHeight;
				break;
			}
			case LyricIntro.Type:
				alpha = ((num2 < 0f) ? 0f : 1f);
				scale = 1f + 0.25f * (1f - num3) * (1f - num3);
				break;
			case LyricIntro.Spin:
				alpha = Mathf.Clamp01(num3 * 1.8f);
				rot = (1f - num5) * -70f;
				scale = 0.6f + 0.4f * num5;
				break;
			default:
				alpha = Mathf.Clamp01(num3 * 1.8f);
				dy = (num5 - 1f) * 0.45f * localLineHeight;
				scale = 0.8f + 0.2f * num5;
				break;
			case LyricIntro.Focus:
				break;
			}
		}
		if (OutroT >= 0f)
		{
			float num7 = Mathf.Clamp01((OutroT - u * 0.14f) / 0.36f);
			switch (style.Outro)
			{
			case LyricOutro.Fall:
				alpha *= 1f - num7 * num7;
				dy -= num7 * num7 * 0.7f * localLineHeight;
				rot += num7 * 18f * (((index & 1) == 0) ? 1f : (-1f));
				break;
			case LyricOutro.Fade:
				alpha *= 1f - num7;
				break;
			case LyricOutro.Burst:
				alpha *= (1f - num7) * (1f - num7);
				scale *= 1f + 0.5f * num7;
				break;
			default:
				alpha *= 1f - num7;
				dy += num7 * num7 * 0.5f * localLineHeight;
				scale *= 1f - 0.12f * num7 * num7;
				break;
			case LyricOutro.Blur:
				break;
			}
		}
	}

	private void Smoke(Block b, int i, ref Vector3 off, ref float rot, ref float scale, ref float alpha)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = b.Tmp.transform;
		float num = b.SmokeD[i];
		float num2 = 0f;
		Vector3 val = Vector3.zero;
		Vector3 val2 = Vector3.zero;
		Vector3 val4;
		if (style.Smoke && !Solid && !Pulled && Bodies.Count > 0)
		{
			val = transform.TransformPoint(b.Centre[i]);
			for (int j = 0; j < Bodies.Count; j++)
			{
				Vector3 val3 = Closest(Bodies[j], val);
				val4 = val - val3;
				if (val4.magnitude - Bodies[j].R < 0.3f)
				{
					num2 = 1f;
					val2 = val3;
					break;
				}
			}
		}
		if (num2 > 0f && num < 0.05f)
		{
			int k = i + b.Salt;
			Vector3 val5 = val - val2;
			val5.y *= 0.4f;
			if (val5.sqrMagnitude < 0.0001f)
			{
				val5 = transform.forward;
			}
			Vector3 val6 = new Vector3(Hash(k, 1L, 11, seed), Hash(k, 1L, 12, seed), Hash(k, 1L, 13, seed));
			Vector3[] smokeDir = b.SmokeDir;
			val4 = val5.normalized + Vector3.up * 0.55f + val6 * 0.6f;
			smokeDir[i] = val4.normalized;
		}
		num = ((num2 > 0f) ? Mathf.Min(1f, num + dt / 0.18f) : Mathf.Max(0f, num - dt / 1.8f));
		b.SmokeD[i] = num;
		scatterSum += num;
		scatterN++;
		if (!(num <= 0.0001f))
		{
			float num3 = num * num * (3f - 2f * num);
			Vector3 val7 = new Vector3(Mathf.Sin(now * 1.6f + (float)i * 1.9f), Mathf.Cos(now * 1.25f + (float)i * 1.3f), Mathf.Sin(now * 1.1f + (float)i * 0.7f)) * (0.22f * num3);
			Vector3 val8 = (b.SmokeDir[i] * 1.45f + Vector3.up * 0.35f) * num3 + val7;
			off += transform.InverseTransformVector(val8);
			rot += Hash(i + b.Salt, 2L, 14, seed) * 260f * num3 + Mathf.Sin(now * 0.9f + (float)i) * 25f * num3;
			scale *= 1f + 1.35f * num3;
			alpha *= 1f - 0.95f * num3;
		}
	}

	private void Finish(Block b, int i, float alpha, float scale, float rot, Vector3 off)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (smokeLive)
		{
			Smoke(b, i, ref off, ref rot, ref scale, ref alpha);
		}
		rot += b.WRot[i];
		off.x += b.WX[i];
		off.y += b.WY[i];
		scale *= b.WS[i];
		b.A[i] = alpha;
		b.S[i] = scale;
		b.Off[i] = off;
		if (rot == 0f)
		{
			b.Cos[i] = 1f;
			b.Sin[i] = 0f;
		}
		else
		{
			float num = rot * ((float)Math.PI / 180f);
			b.Cos[i] = Mathf.Cos(num);
			b.Sin[i] = Mathf.Sin(num);
		}
	}

	private void ComputeMain(float rel, bool karaoke, ref int shown, ref int total, ref bool anySung)
	{
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		int n = block.N;
		float localLineHeight = LocalLineHeight;
		float num = ((style.Effect == LyricEffect.Wave) ? (Mathf.Clamp01(rel / 300f) * Mathf.Clamp01((singEndMs + 500f - rel) / 500f)) : 0f);
		float num2 = ((style.Float & karaoke) ? (Sine(rel / 650f) * style.FloatAmount * localLineHeight) : 0f);
		bool flag = wordTimed && style.LongNote != LongNote.Off;
		for (int i = 0; i < n; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			total++;
			Stagger((n > 1) ? ((float)i / (float)(n - 1)) : 0f, i, 0f, out var alpha, out var dy, out var scale, out var rot);
			int num3 = block.Src[i];
			if (num3 < 0)
			{
				num3 = 0;
			}
			else if (num3 >= appearMs.Length)
			{
				num3 = appearMs.Length - 1;
			}
			float num4 = appearMs[num3];
			float num5 = durMs[num3];
			float num6 = rel - num4;
			float num7 = scale;
			float num8 = dy;
			if (karaoke)
			{
				float num9 = Mathf.Clamp01(num6 / Mathf.Max(60f, num5));
				if (num9 > 0.5f)
				{
					shown++;
				}
				if (num9 > 0f)
				{
					anySung = true;
				}
				float num10 = num6 / 220f;
				float num11 = ((num10 > 0f && num10 < 1f) ? (Mathf.Sin(num10 * (float)Math.PI) * style.Hop) : 0f);
				if (num2 > 0f)
				{
					float x = num6 / Mathf.Min(450f, Mathf.Max(120f, lineDurMs - num4));
					float num12 = Sine(x);
					if (style.Spring > 0f)
					{
						num12 = Mathf.LerpUnclamped(num12, OutBack(x), Mathf.Min(1.5f, style.Spring));
					}
					num8 -= num2 * (1f - num12);
				}
				num8 += 0.05f * num11 * localLineHeight;
				num7 *= 1f + 0.07f * num11;
				float num13 = 0f;
				if (flag && num5 >= 700f && num6 > 0f)
				{
					bool flag2 = num4 + num5 >= lineDurMs - 40f;
					float num14 = (flag2 ? (num5 * 2f / 3f) : num5);
					float num15 = (flag2 ? (num5 / 3f) : 350f);
					float num16 = ((num6 < num14) ? Sine(num6 / num14) : (1f - Sine((num6 - num14) / num15))) * style.LongAmount;
					num13 = Mathf.Min(1f, num16);
					if (style.LongNote != LongNote.Press)
					{
						num7 *= 1f + 0.15f * num16;
					}
					if (style.LongNote != LongNote.Swell)
					{
						num8 -= 0.11f * num16 * localLineHeight;
						if (style.LongNote == LongNote.Press)
						{
							num7 *= 1f + 0.05f * num16;
						}
					}
				}
				if (num > 0f)
				{
					num8 += Mathf.Sin(now * 5.2f - (float)i * 0.62f) * 0.06f * num * localLineHeight;
				}
				cP[i] = num9;
				cGlow[i] = num13;
				cSing[i] = ((num6 >= 0f && num6 <= num5) ? 1f : 0f);
				cTravel[i] = TravelCurve(num6 / Mathf.Max(num5, 300f));
				ref float reference = ref cFlick[i];
				float num17;
				if (!style.Flicker || !(num6 >= 0f) || !(num6 < 230f))
				{
					num17 = 1f;
				}
				else
				{
					num17 = ((Hash(i, (long)(num6 / 38f), 31, seed) > -0.2f) ? 1f : 0.3f);
				}
				reference = num17;
				Finish(block, i, alpha, num7, rot, new Vector3(0f, num8, 0f));
			}
			else
			{
				float num18 = (num6 + 40f) / 170f;
				float num19 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(num18 * 1.6f));
				if (num19 > 0.5f)
				{
					shown++;
				}
				if (num19 > 0f)
				{
					anySung = true;
				}
				float num20 = ((num18 >= 0f && num18 < 1f) ? (1f + 0.42f * (1f - num18) * (1f - num18)) : 1f);
				cP[i] = num19;
				cGlow[i] = 0f;
				cSing[i] = ((num6 >= 0f && num6 <= num5) ? 1f : 0f);
				cTravel[i] = TravelCurve(num6 / Mathf.Max(num5, 300f));
				cFlick[i] = 1f;
				Finish(block, i, alpha * num19, num7 * num20, rot, new Vector3(0f, num8 + (1f - num19) * 0.28f * localLineHeight, 0f));
			}
		}
	}

	private void ComputeFlat(Block b, float delay)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		int n = b.N;
		for (int i = 0; i < n; i++)
		{
			if (b.Vis[i])
			{
				Stagger((n > 1) ? ((float)i / (float)(n - 1)) : 0f, i, delay, out var alpha, out var dy, out var scale, out var rot);
				Finish(b, i, alpha, scale, rot, new Vector3(0f, dy, 0f));
			}
		}
	}

	private static Color32 C32(Color c, float alpha)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		return new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), (byte)(Mathf.Clamp01(alpha) * 255f));
	}

	private static void Quad(Block b, int i, Vector3[] dst, int at, Vector3 extra, float crop)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] vertices = b.Cache[b.Mat[i]].vertices;
		int num = b.Vi[i];
		Vector3 val = b.Centre[i];
		Vector3 val2 = b.Off[i] + extra;
		float num2 = b.Cos[i] * b.S[i];
		float num3 = b.Sin[i] * b.S[i];
		float num4 = b.S[i];
		for (int j = 0; j < 4; j++)
		{
			Vector3 val3 = vertices[num + j];
			if (crop < 1f && j >= 2)
			{
				val3 = Vector3.LerpUnclamped(vertices[num + ((j == 2) ? 1 : 0)], val3, crop);
			}
			float num5 = val3.x - val.x;
			float num6 = val3.y - val.y;
			dst[at + j] = new Vector3(val.x + num5 * num2 - num6 * num3 + val2.x, val.y + num5 * num3 + num6 * num2 + val2.y, val.z + (val3.z - val.z) * num4 + val2.z);
		}
	}

	private static void QuadRange(Block b, int i, Vector3[] dst, int at, Vector3 extra, float uL, float uR, float grow)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] vertices = b.Cache[b.Mat[i]].vertices;
		int num = b.Vi[i];
		Vector3 val = b.Centre[i];
		Vector3 val2 = b.Off[i] + extra;
		float num2 = b.S[i] * grow;
		float num3 = b.Cos[i] * num2;
		float num4 = b.Sin[i] * num2;
		for (int j = 0; j < 4; j++)
		{
			bool flag = j == 1 || j == 2;
			Vector3 val3 = Vector3.LerpUnclamped(vertices[num + (flag ? 1 : 0)], vertices[num + (flag ? 2 : 3)], (j >= 2) ? uR : uL);
			float num5 = val3.x - val.x;
			float num6 = val3.y - val.y;
			dst[at + j] = new Vector3(val.x + num5 * num3 - num6 * num4 + val2.x, val.y + num5 * num4 + num6 * num3 + val2.y, val.z + (val3.z - val.z) * num2 + val2.z);
		}
	}

	private static void UvRange(Vector4[] src, Vector4[] dst, int vi, int at, float uL, float uR)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		dst[at] = Vector4.LerpUnclamped(src[vi], src[vi + 3], uL);
		dst[at + 1] = Vector4.LerpUnclamped(src[vi + 1], src[vi + 2], uL);
		dst[at + 2] = Vector4.LerpUnclamped(src[vi + 1], src[vi + 2], uR);
		dst[at + 3] = Vector4.LerpUnclamped(src[vi], src[vi + 3], uR);
	}

	private static void Hide(Color32[] col, int at)
	{
		col[at].a = 0;
		col[at + 1].a = 0;
		col[at + 2].a = 0;
		col[at + 3].a = 0;
	}

	private static void PushTmp(Block b)
	{
		TMP_TextInfo textInfo = ((TMP_Text)b.Tmp).textInfo;
		for (int i = 0; i < textInfo.meshInfo.Length; i++)
		{
			Mesh mesh = textInfo.meshInfo[i].mesh;
			if (!((Object)(object)mesh == (Object)null))
			{
				mesh.vertices = textInfo.meshInfo[i].vertices;
				mesh.colors32 = textInfo.meshInfo[i].colors32;
				mesh.RecalculateBounds();
			}
		}
	}

	private void WriteMain(float overall, bool karaoke)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		TMP_MeshInfo[] meshInfo = ((TMP_Text)block.Tmp).textInfo.meshInfo;
		if (meshInfo.Length != block.Cache.Length)
		{
			return;
		}
		float unplayedAlpha = style.UnplayedAlpha;
		for (int i = 0; i < block.N; i++)
		{
			if (block.Vis[i])
			{
				int num = block.Mat[i];
				int num2 = block.Vi[i];
				Vector3[] vertices = meshInfo[num].vertices;
				Color32[] colors = meshInfo[num].colors32;
				if (vertices != null && colors != null && num2 + 3 < vertices.Length && num2 + 3 < colors.Length)
				{
					Quad(block, i, vertices, num2, Vector3.zero, 1f);
					colors[num2 + 3] = (colors[num2 + 2] = (colors[num2 + 1] = (colors[num2] = (karaoke ? C32(WaitingColor(i), block.A[i] * overall * Mathf.Lerp(unplayedAlpha, 1f, softEdge ? cSung[i] : cP[i])) : C32(Color.Lerp(style.Color, style.Highlight, cSing[i] * 0.65f), block.A[i] * overall)))));
				}
			}
		}
		PushTmp(block);
	}

	private static Color At(Color[] g, float u, Color none)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (g == null || g.Length == 0)
		{
			return none;
		}
		if (g.Length == 1)
		{
			return g[0];
		}
		float num = Mathf.Clamp01(u) * (float)(g.Length - 1);
		int num2 = Mathf.Min((int)num, g.Length - 2);
		return Color.Lerp(g[num2], g[num2 + 1], num - (float)num2);
	}

	private float GradU(int i)
	{
		return (main.Centre[i].x - gradMinX) / gradSpanX;
	}

	private Color WaitingColor(int i)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (style.Skin != LyricSkin.Neon)
		{
			return style.Color;
		}
		return Color.Lerp(Color.Lerp(At(style.Gradient, GradU(i), style.Highlight), new Color(0.47f, 0.51f, 0.59f), 0.62f), Color.white, 0.25f);
	}

	private Color SungColor(float u, float glow)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Color val;
		if (style.Fill == SungFill.Solid)
		{
			val = style.Highlight;
		}
		else
		{
			val = ((style.Fill != SungFill.Rainbow) ? At(style.Gradient, u, style.Highlight) : Color.HSVToRGB(Mathf.Repeat(u * 0.85f - now * 0.12f, 1f), 0.55f, 1f));
		}
		if (style.Skin == LyricSkin.Neon)
		{
			return Color.Lerp(val, Color.white, 0.9f);
		}
		if (!(glow > 0f))
		{
			return val;
		}
		return Color.Lerp(val, Color.white, 0.4f * glow);
	}

	private void WriteFill(Layer l, float overall, bool rimLayer)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		bool flag = l.Copies > 1 && softEdge;
		float num = feather;
		float num2 = sweep + 0.25f * num;
		float num3 = num2 - num;
		bool flag2 = style.Fill == SungFill.Vertical && !rimLayer && style.Skin != LyricSkin.Neon;
		Color val = Color.white;
		Color val2 = Color.white;
		if (flag2)
		{
			Color[] gradient = style.Gradient;
			val = ((gradient != null && gradient.Length != 0) ? Color.Lerp(gradient[0], Color.white, 0.35f) : style.Highlight);
			val2 = ((gradient != null && gradient.Length != 0) ? gradient[gradient.Length - 1] : style.Highlight);
		}
		for (int i = 0; i < block.N; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			int num4 = block.Mat[i];
			int num5 = block.Vi[i];
			if (num4 >= l.V.Length || l.V[num4] == null || num5 + 3 >= l.Vc[num4])
			{
				continue;
			}
			int num6 = l.Vc[num4];
			Color32[] array = l.C[num4];
			float num7 = 1f;
			float num8 = 1f;
			float num11;
			float num12;
			if (flag)
			{
				float num9 = cS0[i] + (cQx0[i] - cOx[i]);
				float num10 = Mathf.Max(0.0001f, cQx1[i] - cQx0[i]);
				num11 = Mathf.Clamp01((num3 - num9) / num10);
				num12 = Mathf.Clamp01((num2 - num9) / num10);
				num7 = Mathf.Clamp01((num2 - (num9 + num11 * num10)) / num);
				num8 = Mathf.Clamp01((num2 - (num9 + num12 * num10)) / num);
			}
			else
			{
				num11 = (num12 = cP[i]);
			}
			if (num12 <= 0f)
			{
				Hide(array, num5);
				if (l.Copies > 1)
				{
					Hide(array, num6 + num5);
				}
				continue;
			}
			float num13 = block.A[i] * overall * cFlick[i];
			Vector3[] vertices = block.Cache[num4].vertices;
			float x = vertices[num5].x;
			float x2 = vertices[num5 + 2].x;
			for (int j = 0; j < ((!flag) ? 1 : 2); j++)
			{
				int num14 = j * num6 + num5;
				float num15 = ((j == 0) ? 0f : num11);
				float num16 = ((j == 0) ? num11 : num12);
				float num17 = ((j == 0) ? 1f : num7);
				float num18 = ((j == 0) ? 1f : num8);
				if (num16 <= num15)
				{
					Hide(array, num14);
					continue;
				}
				QuadRange(block, i, l.V[num4], num14, Vector3.zero, num15, num16, 1f);
				UvRange(block.Cache[num4].uvs0, l.U[num4], num5, num14, num15, num16);
				if (flag2)
				{
					Color c = ((cGlow[i] > 0f) ? Color.Lerp(val, Color.white, 0.4f * cGlow[i]) : val);
					Color c2 = ((cGlow[i] > 0f) ? Color.Lerp(val2, Color.white, 0.4f * cGlow[i]) : val2);
					array[num14] = C32(c2, num13 * num17);
					array[num14 + 1] = C32(c, num13 * num17);
					array[num14 + 2] = C32(c, num13 * num18);
					array[num14 + 3] = C32(c2, num13 * num18);
				}
				else
				{
					float u = (Mathf.Lerp(x, x2, num15) - gradMinX) / gradSpanX;
					float u2 = (Mathf.Lerp(x, x2, num16) - gradMinX) / gradSpanX;
					Color c3 = (rimLayer ? At(style.Gradient, u, style.Highlight) : SungColor(u, cGlow[i]));
					Color c4 = (rimLayer ? At(style.Gradient, u2, style.Highlight) : SungColor(u2, cGlow[i]));
					Color32 val3 = C32(c3, num13 * num17);
					Color32 val4 = C32(c4, num13 * num18);
					array[num14] = val3;
					array[num14 + 1] = val3;
					array[num14 + 2] = val4;
					array[num14 + 3] = val4;
				}
			}
			if (!flag && l.Copies > 1)
			{
				Hide(array, num6 + num5);
			}
		}
		l.Push(uv: true);
	}

	private static float Grow(float reach)
	{
		return 1f + 1.3f * reach;
	}

	private void WriteUnder(float overall, bool lit, bool shaded, float rel)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		Layer layer = under;
		float num = ((Beat > 0.001f) ? Mathf.Lerp(1f, 0.85f + 0.45f * Mathf.Clamp01(Beat), Mathf.Clamp01(Focus)) : 1f);
		bool flag = style.LongNote != LongNote.Off;
		Color c = new Color(0.035f, 0.055f, 0.08f);
		for (int i = 0; i < block.N; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			int num2 = block.Mat[i];
			int num3 = block.Vi[i];
			if (num2 >= layer.V.Length || layer.V[num2] == null || num3 + 3 >= layer.Vc[num2])
			{
				continue;
			}
			int num4 = layer.Vc[num2];
			Color32[] array = layer.C[num2];
			float num5 = block.A[i] * overall;
			for (int j = 0; j < 2; j++)
			{
				int num6 = j * num4 + num3;
				if (!shaded || num5 <= 0.002f)
				{
					Hide(array, num6);
					continue;
				}
				QuadRange(block, i, layer.V[num2], num6, new Vector3(0f, -0.04f * em, 0f), 0f, 1f, Grow(style.ShadowSize * ShadeReach[j]));
				array[num6 + 3] = (array[num6 + 2] = (array[num6 + 1] = (array[num6] = C32(c, num5 * style.Shadow * ShadeShare[j] * 2f))));
			}
			float num7 = ((!lit || rel < 0f) ? 0f : ((style.Halo * cSung[i] + style.HaloTravel * 0.6f * cTravel[i] + (flag ? (0.85f * cGlow[i]) : 0f)) * num * cFlick[i]));
			Color c2 = At(style.HaloGradient, GradU(i), Color.white);
			float num8 = style.HaloSize * (1f + 0.4f * cGlow[i]);
			for (int k = 0; k < 3; k++)
			{
				int num9 = (2 + k) * num4 + num3;
				if (num7 * num5 <= 0.002f)
				{
					Hide(array, num9);
					continue;
				}
				QuadRange(block, i, layer.V[num2], num9, Vector3.zero, 0f, 1f, Grow(num8 * LightReach[k]));
				array[num9 + 3] = (array[num9 + 2] = (array[num9 + 1] = (array[num9] = C32(c2, num5 * num7 * LightShare[k] * 2f))));
			}
		}
		layer.Push(uv: false);
	}

	private void WriteSoft(Layer l, Block b, float alpha, float blur, bool isMain, Color flat)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		float unplayedAlpha = style.UnplayedAlpha;
		float grow = 1f + 0.1f * Mathf.Clamp01(blur);
		for (int i = 0; i < b.N; i++)
		{
			if (!b.Vis[i])
			{
				continue;
			}
			int num = b.Mat[i];
			int num2 = b.Vi[i];
			if (num < l.V.Length && l.V[num] != null && num2 + 3 < l.Vc[num])
			{
				QuadRange(b, i, l.V[num], num2, Vector3.zero, 0f, 1f, grow);
				Color32 val;
				if (isMain)
				{
					float num3 = cSung[i];
					val = C32(Color.Lerp(WaitingColor(i), SungColor(GradU(i), cGlow[i]), num3), b.A[i] * alpha * Mathf.Lerp((style.Skin == LyricSkin.Hollow) ? (unplayedAlpha * 0.5f) : unplayedAlpha, 1f, num3));
				}
				else
				{
					val = C32(flat, b.A[i] * alpha);
				}
				Color32[] obj = l.C[num];
				obj[num2] = val;
				obj[num2 + 1] = val;
				obj[num2 + 2] = val;
				obj[num2 + 3] = val;
			}
		}
		l.Push(uv: false);
	}

	private void WriteShine(float overall)
	{
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		Layer layer = shine;
		float num = 0.45f * em;
		float num2 = 0f - num + Mathf.Repeat(now, 3.2f) / 3.2f * (sEnd + 2f * num) * 1.6f;
		for (int i = 0; i < block.N; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			int num3 = block.Mat[i];
			int num4 = block.Vi[i];
			if (num3 >= layer.V.Length || layer.V[num3] == null || num4 + 3 >= layer.Vc[num3])
			{
				continue;
			}
			int num5 = layer.Vc[num3];
			Color32[] array = layer.C[num3];
			float num6 = cS0[i] + (cQx0[i] - cOx[i]);
			float num7 = Mathf.Max(0.0001f, cQx1[i] - cQx0[i]);
			float num8 = 0.75f * block.A[i] * overall * cSung[i];
			float num9 = Mathf.Clamp01((num2 - num - num6) / num7);
			float num10 = Mathf.Clamp01((num2 - num6) / num7);
			float num11 = Mathf.Clamp01((num2 + num - num6) / num7);
			for (int j = 0; j < 2; j++)
			{
				int num12 = j * num5 + num4;
				float num13 = ((j == 0) ? num9 : num10);
				float num14 = ((j == 0) ? num10 : num11);
				if (num14 <= num13 || num8 <= 0.002f)
				{
					Hide(array, num12);
					continue;
				}
				float num15 = Mathf.Clamp01(1f - Mathf.Abs(num6 + num13 * num7 - num2) / num);
				float num16 = Mathf.Clamp01(1f - Mathf.Abs(num6 + num14 * num7 - num2) / num);
				QuadRange(block, i, layer.V[num3], num12, Vector3.zero, num13, num14, 1f);
				UvRange(block.Cache[num3].uvs0, layer.U[num3], num4, num12, num13, num14);
				Color32 val = C32(Color.white, num8 * num15);
				Color32 val2 = C32(Color.white, num8 * num16);
				array[num12] = val;
				array[num12 + 1] = val;
				array[num12 + 2] = val2;
				array[num12 + 3] = val2;
			}
		}
		layer.Push(uv: true);
	}

	private void Extras(float overall, bool anySung)
	{
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		bool flag = style.Underline && overall > 0.001f;
		if (flag && bar == null)
		{
			bar = MakeFlat("Bar", main.Tmp.transform, 8, new int[12]
			{
				0, 1, 2, 2, 3, 0, 4, 5, 6, 6,
				7, 4
			}, 1, -0.003f * LocalLineHeight);
		}
		if (bar != null)
		{
			bar.Show(flag);
			if (flag)
			{
				float num = (softEdge ? Mathf.Clamp01(sweep / sEnd) : Revealed);
				float num2 = Mathf.Max(0.03f * em, 0.012f * LocalLineHeight);
				if (!anySung || (float.IsNegativeInfinity(sweep) && softEdge))
				{
					num = 0f;
				}
				for (int i = 0; i < 2; i++)
				{
					float num3 = gradMinX;
					float num4 = gradMinX + gradSpanX * ((i == 0) ? 1f : num);
					int num5 = i * 4;
					bar.V[num5] = new Vector3(num3, barY - num2, 0f);
					bar.V[num5 + 1] = new Vector3(num3, barY, 0f);
					bar.V[num5 + 2] = new Vector3(num4, barY, 0f);
					bar.V[num5 + 3] = new Vector3(num4, barY - num2, 0f);
					Color32 val = C32(style.Color, overall * ((i == 0) ? 0.26f : 0.95f));
					bar.C[num5] = val;
					bar.C[num5 + 1] = val;
					bar.C[num5 + 2] = val;
					bar.C[num5 + 3] = val;
				}
				bar.Push();
			}
		}
		bool flag2 = style.Scrim > 0.001f && overall > 0.001f;
		if (flag2 && scrim == null)
		{
			int num6 = 24;
			int[] array = new int[num6 * 9];
			for (int j = 0; j < num6; j++)
			{
				int num7 = 1 + j;
				int num8 = 1 + (j + 1) % num6;
				int num9 = 1 + num6 + j;
				int num10 = 1 + num6 + (j + 1) % num6;
				int num11 = j * 9;
				array[num11] = 0;
				array[num11 + 1] = num8;
				array[num11 + 2] = num7;
				array[num11 + 3] = num7;
				array[num11 + 4] = num8;
				array[num11 + 5] = num10;
				array[num11 + 6] = num7;
				array[num11 + 7] = num10;
				array[num11 + 8] = num9;
			}
			scrim = MakeFlat("Scrim", ((Component)this).transform, 1 + 2 * num6, array, -4, 0.02f * LocalLineHeight);
			if (scrim != null)
			{
				float num12 = LocalSize.x * 0.5f + 2.4f * em;
				float num13 = LocalSize.y * 0.5f + 1.1f * em;
				scrim.V[0] = Vector3.zero;
				for (int k = 0; k < num6; k++)
				{
					float num14 = (float)k * (float)Math.PI * 2f / (float)num6;
					Vector3 val2 = new Vector3(Mathf.Cos(num14) * num12, Mathf.Sin(num14) * num13, 0f);
					scrim.V[1 + k] = val2 * 0.55f;
					scrim.V[1 + num6 + k] = val2;
				}
			}
		}
		if (scrim == null)
		{
			return;
		}
		scrim.Show(flag2);
		if (flag2)
		{
			Color c = new Color(0.035f, 0.055f, 0.08f);
			int num15 = 24;
			scrim.C[0] = C32(c, style.Scrim * overall);
			Color32 val3 = C32(c, style.Scrim * overall * 0.55f);
			Color32 val4 = C32(c, 0f);
			for (int l = 0; l < num15; l++)
			{
				scrim.C[1 + l] = val3;
				scrim.C[1 + num15 + l] = val4;
			}
			scrim.Push();
		}
	}

	private void WriteSides(float overall, bool karaoke)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		Layer layer = sides;
		int copies = layer.Copies;
		float localLineHeight = LocalLineHeight;
		for (int i = 0; i < block.N; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			int num = block.Mat[i];
			int num2 = block.Vi[i];
			if (num >= layer.V.Length || layer.V[num] == null || num2 + 3 >= layer.Vc[num])
			{
				continue;
			}
			int num3 = layer.Vc[num];
			Color32[] array = layer.C[num];
			float num4 = cP[i];
			if (num4 <= 0f)
			{
				for (int j = 0; j < copies; j++)
				{
					int num5 = j * num3 + num2;
					array[num5].a = 0;
					array[num5 + 1].a = 0;
					array[num5 + 2].a = 0;
					array[num5 + 3].a = 0;
				}
				continue;
			}
			float num6;
			float num7;
			float num8;
			Color val;
			if (karaoke)
			{
				num6 = 1f - (1f - num4) * (1f - num4) * (1f - num4);
				num7 = Mathf.Clamp01(num4 * 2f);
				num8 = Mathf.Clamp01(num4 * 2f - 1f);
				val = style.Color;
			}
			else
			{
				num6 = num4;
				num7 = (num8 = 1f);
				val = Color.Lerp(style.Color, style.Highlight, cSing[i] * 0.65f);
			}
			float num9 = block.A[i] * overall;
			for (int k = 0; k < copies; k++)
			{
				int num10 = copies - k;
				float num11 = (float)num10 * localLineHeight * num6;
				int num12 = k * num3 + num2;
				Quad(block, i, layer.V[num], num12, new Vector3(0.021f * num11, -0.03f * num11, 0.03f * num11), 1f);
				Color c = Color.Lerp(val, style.DepthColor, 0.6f + 0.4f * (float)num10 / (float)copies);
				Color32 val2 = C32(c, num9 * num7);
				Color32 val3 = C32(c, num9 * num8);
				array[num12] = val2;
				array[num12 + 1] = val2;
				array[num12 + 2] = val3;
				array[num12 + 3] = val3;
			}
		}
		layer.Push(uv: false);
	}

	private void WriteGhost(float alpha, bool karaoke)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		Block block = main;
		Layer layer = ghost;
		float unplayedAlpha = style.UnplayedAlpha;
		for (int i = 0; i < block.N; i++)
		{
			if (!block.Vis[i])
			{
				continue;
			}
			int num = block.Mat[i];
			int num2 = block.Vi[i];
			if (num < layer.V.Length && layer.V[num] != null && num2 + 3 < layer.Vc[num])
			{
				Quad(block, i, layer.V[num], num2, Vector3.zero, 1f);
				Color32[] obj = layer.C[num];
				float num3 = block.A[i] * alpha;
				float num4 = cP[i];
				Color32 val2;
				Color32 val3;
				if (karaoke)
				{
					Color val = Color.Lerp(style.Color, style.Highlight, 0.35f + 0.65f * cGlow[i]);
					float num5 = Mathf.Clamp01(num4 * 2f);
					float num6 = Mathf.Clamp01(num4 * 2f - 1f);
					val2 = C32(Color.Lerp(style.Color, val, num5), num3 * Mathf.Lerp(unplayedAlpha, 1f, num5));
					val3 = C32(Color.Lerp(style.Color, val, num6), num3 * Mathf.Lerp(unplayedAlpha, 1f, num6));
				}
				else
				{
					val2 = (val3 = C32(Color.Lerp(style.Color, style.Highlight, cSing[i] * 0.65f), num3));
				}
				obj[num2] = val2;
				obj[num2 + 1] = val2;
				obj[num2 + 2] = val3;
				obj[num2 + 3] = val3;
			}
		}
		layer.Push(uv: false);
	}

	private void WriteFlat(Block b, float alpha, Color color)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		TMP_MeshInfo[] meshInfo = ((TMP_Text)b.Tmp).textInfo.meshInfo;
		if (meshInfo.Length != b.Cache.Length)
		{
			return;
		}
		for (int i = 0; i < b.N; i++)
		{
			if (b.Vis[i])
			{
				int num = b.Mat[i];
				int num2 = b.Vi[i];
				Vector3[] vertices = meshInfo[num].vertices;
				Color32[] colors = meshInfo[num].colors32;
				if (vertices != null && colors != null && num2 + 3 < vertices.Length && num2 + 3 < colors.Length)
				{
					Quad(b, i, vertices, num2, Vector3.zero, 1f);
					colors[num2 + 3] = (colors[num2 + 2] = (colors[num2 + 1] = (colors[num2] = C32(color, b.A[i] * alpha))));
				}
			}
		}
		PushTmp(b);
	}

	private void WriteFlatLayer(Layer l, Block b, float alpha, Color color)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < b.N; i++)
		{
			if (b.Vis[i])
			{
				int num = b.Mat[i];
				int num2 = b.Vi[i];
				if (num < l.V.Length && l.V[num] != null && num2 + 3 < l.Vc[num])
				{
					Quad(b, i, l.V[num], num2, Vector3.zero, 1f);
					Color32 val = C32(color, b.A[i] * alpha);
					Color32[] obj = l.C[num];
					obj[num2] = val;
					obj[num2 + 1] = val;
					obj[num2 + 2] = val;
					obj[num2 + 3] = val;
				}
			}
		}
		l.Push(uv: false);
	}

	public void AnimateDots(float progress, float timeLeftMs)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		if (main == null)
		{
			return;
		}
		Block block = main;
		TMP_MeshInfo[] meshInfo = ((TMP_Text)block.Tmp).textInfo.meshInfo;
		if (meshInfo.Length != block.Cache.Length)
		{
			return;
		}
		float num = 1f + 0.07f * Mathf.Sin(Time.unscaledTime * (float)Math.PI * 2f / 1.7f);
		float num2 = ((timeLeftMs < 450f) ? Mathf.Clamp01(timeLeftMs / 450f) : 1f);
		float num3 = ((timeLeftMs < 450f) ? (1f + 0.35f * (1f - num2)) : 1f);
		float num4 = Mathf.Clamp01(FadeAlpha) * Mathf.Clamp01(YieldAlpha) * num2;
		int num5 = 0;
		for (int i = 0; i < block.N; i++)
		{
			if (block.Vis[i])
			{
				float num6 = Mathf.Clamp01(progress * 3f - (float)num5);
				block.S[i] = num * num3 * (1f + 0.18f * num6 * (1f - num6) * 2f);
				block.Cos[i] = 1f;
				block.Sin[i] = 0f;
				block.Off[i] = Vector3.zero;
				int num7 = block.Mat[i];
				int num8 = block.Vi[i];
				Vector3[] vertices = meshInfo[num7].vertices;
				Color32[] colors = meshInfo[num7].colors32;
				if (vertices != null && colors != null && num8 + 3 < vertices.Length && num8 + 3 < colors.Length)
				{
					Quad(block, i, vertices, num8, Vector3.zero, 1f);
					colors[num8 + 3] = (colors[num8 + 2] = (colors[num8 + 1] = (colors[num8] = C32(Color.Lerp(style.Color, style.Highlight, num6), Mathf.Lerp(style.UnplayedAlpha, 1f, num6) * num4))));
					num5++;
				}
			}
		}
		PushTmp(block);
		Revealed = 1f;
	}

	static LyricText()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
