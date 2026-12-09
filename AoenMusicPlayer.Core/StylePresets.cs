using System;

namespace AoenMusicPlayer.Core;

public static class StylePresets
{
	public const string DefaultId = "@default";

	public static readonly StylePreset[] All = Build();

	public static StylePreset Find(string id)
	{
		StylePreset[] all = All;
		foreach (StylePreset stylePreset in all)
		{
			if (stylePreset.Id == id)
			{
				return stylePreset;
			}
		}
		return null;
	}

	private static StyleProfile Flow()
	{
		return new StyleProfile
		{
			Font = LyricFont.YaHeiBold,
			Spacing = 2f,
			Depth = 0,
			Theme = ColorTheme.Mono,
			Tint = 0f,
			TrueColour = true,
			Unsung = 0.46f,
			Feather = 0.5f,
			Glow = false,
			HaloTravel = 0.5f,
			HaloSize = 0.22f,
			HaloColor = HaloColor.White,
			Intro = LyricIntro.Focus,
			Outro = LyricOutro.Blur,
			Float = 0.035f,
			Spring = 1f,
			Hop = 0f,
			Wiggle = 0f,
			Dof = 1f,
			Shadow = 0.5f,
			ShadowSize = 0.3f,
			TrScale = 0.5f,
			TrAlpha = 0.66f
		};
	}

	private static StylePreset Make(string id, string zh, string en, string hintZh, string hintEn, StyleProfile p, Action<StyleProfile> change)
	{
		change?.Invoke(p);
		p.Name = zh;
		return new StylePreset
		{
			Id = id,
			NameZh = zh,
			NameEn = en,
			HintZh = hintZh,
			HintEn = hintEn,
			Profile = p
		};
	}

	private static StylePreset[] Build()
	{
		return new StylePreset[9]
		{
			Make("@default", "默认", "Default", "立体字，封面取色，手绘抖动", "3D letters in the cover's colours, with a hand-drawn wobble", new StyleProfile(), null),
			Make("@flow", "流光", "Flow", "白色粗体，唱到哪里亮到哪里，一团光跟着歌声走", "Bold white; the light follows the voice", Flow(), null),
			Make("@tint", "封面染色", "Cover tint", "流光，唱过的字染一层淡淡的封面色", "Flow, with sung letters tinted by the album cover", Flow(), (StyleProfile p) =>
			{
				p.Theme = ColorTheme.Cover;
				p.Tint = 0.7f;
				p.HaloColor = HaloColor.Theme;
				p.Halo = 0.28f;
				p.HaloTravel = 0.4f;
			}),
			Make("@neon", "霓虹", "Neon", "暗灯管通电：白芯、彩边、两层光", "Dark tubes light up: white core, coloured rim, two layers of glow", Flow(), (StyleProfile p) =>
			{
				p.Skin = LyricSkin.Neon;
				p.Font = LyricFont.Game;
				p.Spacing = 0f;
				p.Theme = ColorTheme.Neon;
				p.Tint = 1f;
				p.Unsung = 0.6f;
				p.Feather = 0.35f;
				p.HaloColor = HaloColor.Theme;
				p.Halo = 0.7f;
				p.HaloTravel = 0.35f;
				p.HaloSize = 0.32f;
				p.Flicker = true;
				p.Intro = LyricIntro.Fade;
				p.Outro = LyricOutro.Fade;
				p.Float = 0.02f;
				p.Shadow = 0.3f;
				p.Scrim = 0.34f;
				p.TrAlpha = 0.8f;
			}),
			Make("@cinema", "电影", "Cinema", "宋体，宽字距，小一号，只有淡入淡出", "Serif, wide spacing, a size smaller, fades only", Flow(), (StyleProfile p) =>
			{
				p.Font = LyricFont.Serif;
				p.Spacing = 16f;
				p.Size = 0.9f;
				p.Unsung = 0.62f;
				p.Feather = 1.2f;
				p.HaloTravel = 0.12f;
				p.LongAmount = 0.45f;
				p.Intro = LyricIntro.Fade;
				p.Outro = LyricOutro.Fade;
				p.Float = 0f;
				p.Dof = 0.5f;
				p.Shadow = 0.6f;
				p.ShadowSize = 0.22f;
				p.TrScale = 0.56f;
				p.TrAlpha = 0.74f;
			}),
			Make("@brush", "毛笔", "Brush", "毛笔字，没唱的字像纸上的底稿", "Brush lettering; unsung letters wait like a faint draft", Flow(), (StyleProfile p) =>
			{
				p.Font = LyricFont.Brush;
				p.Spacing = 0f;
				p.Size = 1.15f;
				p.Unsung = 0.36f;
				p.Feather = 0.4f;
				p.HaloTravel = 0.3f;
				p.Intro = LyricIntro.Fade;
				p.Float = 0.03f;
				p.Shadow = 0.55f;
			}),
			Make("@gold", "鎏金", "Gilded", "粗宋体，上浅下深的金色，隔几秒一道扫光", "Heavy serif in gold, light at the top, with a passing shine", Flow(), (StyleProfile p) =>
			{
				p.Font = LyricFont.Serif;
				p.Weight = 0.2f;
				p.Spacing = 5f;
				p.Theme = ColorTheme.Gold;
				p.Tint = 1f;
				p.Fill = SungFill.Vertical;
				p.Unsung = 0.52f;
				p.Shine = true;
				p.HaloColor = HaloColor.Theme;
				p.Halo = 0.4f;
				p.HaloTravel = 0.3f;
				p.HaloSize = 0.3f;
				p.Shadow = 0.72f;
				p.ShadowSize = 0.22f;
			}),
			Make("@hollow", "镂空", "Hollow", "没唱的字只有一圈细线，唱到时填成实心", "Unsung letters are a thin outline that fills in as it is sung", Flow(), (StyleProfile p) =>
			{
				p.Skin = LyricSkin.Hollow;
				p.Weight = 0.15f;
				p.Spacing = 5f;
				p.Unsung = 0.9f;
				p.Feather = 0.3f;
				p.HaloTravel = 0.4f;
				p.Float = 0.03f;
				p.Shadow = 0.42f;
			}),
			Make("@minimal", "极简", "Minimal", "小字，宽字距，字下一条细线跟着进度走", "Small, widely spaced, with a thin line that follows the song", Flow(), (StyleProfile p) =>
			{
				p.Font = LyricFont.YaHei;
				p.Spacing = 26f;
				p.Size = 0.8f;
				p.Unsung = 0.42f;
				p.Feather = 1.6f;
				p.HaloTravel = 0f;
				p.LongNote = LongNote.Off;
				p.Intro = LyricIntro.Fade;
				p.Outro = LyricOutro.Fade;
				p.Float = 0f;
				p.Dof = 0.6f;
				p.Shadow = 0.45f;
				p.Underline = true;
				p.TrScale = 0.56f;
				p.TrAlpha = 0.55f;
			})
		};
	}
}
