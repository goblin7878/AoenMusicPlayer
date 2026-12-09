namespace AoenMusicPlayer.Core;

public sealed class StyleProfile
{
	public string Name = "";

	public LyricFont Font;

	public string FontFile = "";

	public bool Bold;

	public bool Italic;

	public float Weight;

	public float Spacing;

	public float Size = 1f;

	public LyricSkin Skin;

	public float Outline;

	public EdgeColor OutlineColor;

	public string OutlineCustom = "0D0A09";

	public int Depth = 6;

	public ColorTheme Theme;

	public float Tint = 1f;

	public bool TrueColour;

	public SungFill Fill;

	public float Unsung = 0.42f;

	public float Feather;

	public bool Shine;

	public bool Glow = true;

	public float Halo;

	public float HaloTravel;

	public float HaloSize = 0.22f;

	public HaloColor HaloColor;

	public string HaloCustom = "FFD27A";

	public bool Flicker;

	public LyricEffect Effect;

	public LyricIntro Intro;

	public LyricOutro Outro;

	public float Float = 0.1f;

	public float Spring;

	public float Hop = 1f;

	public LongNote LongNote = LongNote.Swell;

	public float LongAmount = 1f;

	public float Wiggle = 0.55f;

	public float Dof;

	public float Shadow = 0.7f;

	public float ShadowSize;

	public float Scrim;

	public float Ghost = 0.32f;

	public bool Underline;

	public float TrScale = 0.66f;

	public float TrAlpha = 0.92f;

	public StyleProfile Clone()
	{
		return (StyleProfile)MemberwiseClone();
	}

	public string ToCode()
	{
		return StyleCode.Write(this);
	}

	public bool SameLook(StyleProfile other)
	{
		if (other != null)
		{
			return StyleCode.Body(this) == StyleCode.Body(other);
		}
		return false;
	}
}
