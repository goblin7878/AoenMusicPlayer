using AoenMusicPlayer.Core;
using UnityEngine;

namespace AoenMusicPlayer.UnityLayer;

public class LyricStyle
{
	public LyricEffect Effect;

	public LyricIntro Intro;

	public LyricOutro Outro;

	public LongNote LongNote = LongNote.Swell;

	public bool Float = true;

	public float FloatAmount = 0.1f;

	public SungFill Fill;

	public bool Smoke = true;

	public float UnplayedAlpha = 0.42f;

	public Color Color = new Color(1f, 0.96f, 0.9f);

	public Color Highlight = new Color(1f, 1f, 1f);

	public Color[] Gradient;

	public Color TranslationColor = new Color(0.86f, 0.84f, 0.78f);

	public Color GlowColor = new Color(1f, 0.78f, 0.45f, 0.55f);

	public bool Glow = true;

	public bool Wiggle = true;

	public float WiggleAmount = 1f;

	public int WiggleFps = 8;

	public bool Translation = true;

	public float TranslationScale = 0.66f;

	public float GhostAlpha = 0.32f;

	public int DepthLayers = 5;

	public Color DepthColor = new Color(0.36f, 0.22f, 0.1f);

	public float Outline;

	public float Shadow = 0.7f;

	public float Spacing;

	public bool Bold;

	public bool Italic;

	public float Hop = 1f;

	public LyricSkin Skin;

	public float Feather;

	public bool Shine;

	public bool Flicker;

	public bool Underline;

	public float Halo;

	public float HaloTravel;

	public float HaloSize = 0.22f;

	public Color[] HaloGradient;

	public Color OutlineColor = new Color(0.05f, 0.04f, 0.035f);

	public float ShadowSize;

	public float Scrim;

	public float Dof;

	public float Spring;

	public float LongAmount = 1f;

	public float Weight;

	public float TranslationAlpha = 0.92f;

	public int Version;

	public LyricStyle()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
	}
}
