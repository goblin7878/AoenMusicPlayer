using System;
using System.Collections.Generic;

namespace AoenMusicPlayer.Core;

public static class StyleFields
{
	public static readonly StyleField[] All = Build();

	private static readonly Dictionary<string, StyleField> byKey = Index();

	public static StyleField Find(string key)
	{
		if (key == null || !byKey.TryGetValue(key.Trim().ToLowerInvariant(), out var value))
		{
			return null;
		}
		return value;
	}

	private static Dictionary<string, StyleField> Index()
	{
		Dictionary<string, StyleField> dictionary = new Dictionary<string, StyleField>();
		StyleField[] all = All;
		foreach (StyleField styleField in all)
		{
			dictionary[styleField.Key] = styleField;
		}
		return dictionary;
	}

	private static string[] L(params string[] s)
	{
		return s;
	}

	private static StyleField[] Build()
	{
		List<StyleField> list = new List<StyleField>();
		string gz = "";
		string ge = "";
		Action<string, string> action = (string zh, string en) =>
		{
			gz = zh;
			ge = en;
		};
		Func<string, string, string, string, string, string, StyleField> func = (string key, string field, string nameZh, string nameEn, string hintZh, string hintEn) =>
		{
			StyleField styleField4 = new StyleField
			{
				Key = key,
				GroupZh = gz,
				GroupEn = ge,
				NameZh = nameZh,
				NameEn = nameEn,
				HintZh = hintZh,
				HintEn = hintEn,
				Info = typeof(StyleProfile).GetField(field)
			};
			if (styleField4.Info == null)
			{
				throw new InvalidOperationException("no style setting called " + field);
			}
			list.Add(styleField4);
			return styleField4;
		};
		Func<StyleField, float, float, float, FieldUnit, StyleField> func2 = (StyleField f, float min, float max, float step, FieldUnit unit) =>
		{
			f.Min = min;
			f.Max = max;
			f.Step = step;
			f.Unit = unit;
			return f;
		};
		Func<StyleField, string[], string[], StyleField> func3 = (StyleField f, string[] zh, string[] en) =>
		{
			f.LabelsZh = zh;
			f.LabelsEn = en;
			return f;
		};
		action("字", "Letters");
		func3(func("font", "Font", "字体", "Font", "游戏字体，或系统里的中文字体；粗宋体和毛笔在 mod 的 fonts 文件夹或系统里找（下一句歌词起生效）", "The game font or a system Chinese font; from the next line on"), L("游戏字体", "微软雅黑", "雅黑粗体", "黑体", "楷体", "宋体", "仿宋", "等线", "粗宋体", "毛笔", "自选文件"), L("Game", "YaHei", "YaHei Bold", "HeiTi", "KaiTi", "SongTi", "FangSong", "DengXian", "Bold serif", "Brush", "Own file"));
		StyleField styleField = func("fontfile", "FontFile", "自选字体文件", "Font file", "把 .ttf / .otf 放进 mod 目录的 fonts 文件夹，点这里轮流选", "Put a .ttf / .otf into the mod's fonts folder, then click to pick");
		styleField.File = true;
		styleField.When = (StyleProfile p) => p.Font == LyricFont.Custom;
		func("bold", "Bold", "粗体", "Bold", "", "");
		func("italic", "Italic", "斜体", "Italic", "", "");
		func2(func("weight", "Weight", "笔画粗细", "Stroke weight", "把笔画整体加粗或减细；0 是字体原样", "Thicker or thinner strokes; 0 leaves the font as it is"), -0.3f, 0.6f, 0.05f, FieldUnit.Plain);
		func2(func("spacing", "Spacing", "字间距", "Letter spacing", "", ""), -5f, 40f, 1f, FieldUnit.Spacing);
		func2(func("size", "Size", "字号倍率", "Size", "在「字号」的基础上再放大或缩小这个风格", "Scales this style on top of the global size"), 0.6f, 1.4f, 0.05f, FieldUnit.Percent);
		func3(func("skin", "Skin", "画法", "Drawing", "平字；镂空：没唱的字只有一圈细线；灯管：唱到的字是白芯彩边", "Plain; hollow: unsung letters are a thin outline; tube: sung letters get a white core and a coloured rim"), L("平字", "镂空", "灯管"), L("Plain", "Hollow", "Tube"));
		func2(func("outline", "Outline", "描边", "Outline", "字外面的一圈边，亮背景上更清楚", "An edge around the letters: clearer on bright backgrounds"), 0f, 0.4f, 0.02f, FieldUnit.Plain);
		func3(func("outlinecolor", "OutlineColor", "描边颜色", "Outline colour", "", ""), L("深色", "跟随配色", "自选"), L("Dark", "Theme", "Own")).When = (StyleProfile p) => p.Outline > 0f;
		StyleField styleField2 = func("outlinecustom", "OutlineCustom", "自选描边色", "Own outline colour", "点一下，输入六位色号，例如 3A2412", "Click and type six hex digits, e.g. 3A2412");
		styleField2.Hex = true;
		styleField2.When = (StyleProfile p) => p.Outline > 0f && p.OutlineColor == EdgeColor.Custom;
		func2(func("depth", "Depth", "立体厚度", "3D depth", "唱到的字长出厚度；0 是关", "Sung letters grow a side; 0 is off"), 0f, 12f, 1f, FieldUnit.Layers);
		action("颜色", "Colour");
		func3(func("theme", "Theme", "配色", "Colours", "封面取色，或固定配色", "From the album cover, or a fixed palette"), L("封面取色", "暖白", "霓虹", "冰蓝", "樱粉", "森林", "金色", "落日", "纯白"), L("Cover", "Warm white", "Neon", "Ice", "Sakura", "Forest", "Gold", "Sunset", "White"));
		func2(func("tint", "Tint", "上色程度", "Tint", "配色有多浓：0 是纯白，100% 是配色原样", "How strong the colours are: 0 is white, 100% is the palette as it is"), 0f, 1f, 0.05f, FieldUnit.Percent);
		func("truecolour", "TrueColour", "颜色还原", "True colours", "开：颜色和预览里一样浓；关：旧版本的画法，游戏的光照会把颜色洗淡", "On: colours as strong as in the preview; off: the old way, washed out by the game's lighting");
		func3(func("fill", "Fill", "已唱填充", "Sung fill", "", ""), L("横向渐变", "单色", "彩虹", "上下渐变"), L("Gradient", "Solid", "Rainbow", "Top to bottom"));
		func2(func("unsung", "Unsung", "未唱亮度", "Unsung brightness", "还没唱到的字有多淡", "How dim the letters are before they are sung"), 0.1f, 1f, 0.02f, FieldUnit.Percent);
		func2(func("feather", "Feather", "擦亮柔边", "Soft sweep", "擦亮的边缘有多宽；0 是一刀切", "How wide the edge of the sweep is; 0 is a hard cut"), 0f, 2f, 0.05f, FieldUnit.Em);
		func("shine", "Shine", "扫光", "Shine", "每隔几秒一道亮光划过唱过的字", "A band of light crosses the sung letters every few seconds");
		action("光", "Light");
		func("glow", "Glow", "贴身光边", "Edge glow", "唱过的字紧贴一圈光", "A tight glow hugging the sung letters");
		func2(func("halo", "Halo", "常亮光晕", "Steady halo", "唱过的字一直带着的柔光", "A soft light the sung letters keep"), 0f, 1.5f, 0.05f, FieldUnit.Percent);
		func2(func("halotravel", "HaloTravel", "跟着歌声的光", "Travelling light", "一小团光随当前的字移动，唱过就熄", "A small light that moves with the letter being sung"), 0f, 1.5f, 0.05f, FieldUnit.Percent);
		func2(func("halosize", "HaloSize", "光晕范围", "Halo size", "", ""), 0.08f, 0.8f, 0.02f, FieldUnit.Em);
		func3(func("halocolor", "HaloColor", "光的颜色", "Light colour", "", ""), L("跟随配色", "白", "自选"), L("Theme", "White", "Own"));
		StyleField styleField3 = func("halocustom", "HaloCustom", "自选光色", "Own light colour", "点一下，输入六位色号，例如 FFD27A", "Click and type six hex digits, e.g. FFD27A");
		styleField3.Hex = true;
		styleField3.When = (StyleProfile p) => p.HaloColor == HaloColor.Custom;
		func("flicker", "Flicker", "通电闪烁", "Flicker", "字被唱到的瞬间闪两下", "A letter stutters as it lights up");
		action("动作", "Motion");
		func3(func("effect", "Effect", "逐字效果", "Word effect", "卡拉OK：从左到右擦亮；弹出：逐字蹦出来；波浪：擦亮的同时整句起伏", "Karaoke: wiped in; Pop: word by word; Wave: wiped in while the line ripples"), L("卡拉OK", "弹出", "波浪"), L("Karaoke", "Pop", "Wave"));
		func3(func("intro", "Intro", "入场", "Entrance", "", ""), L("上浮", "淡入", "放大弹入", "落下", "打字机", "旋转", "对焦"), L("Rise", "Fade", "Zoom", "Drop", "Typewriter", "Spin", "Focus"));
		func3(func("outro", "Outro", "退场", "Exit", "", ""), L("上飘", "下坠", "淡出", "放大消散", "虚化散去"), L("Lift", "Fall", "Fade", "Burst", "Blur away"));
		func2(func("float", "Float", "下沉上浮", "Sink and rise", "没唱到的字沉下去多少，唱到时浮上来；0 是关", "How far unsung letters sink before they rise; 0 is off"), 0f, 0.2f, 0.01f, FieldUnit.Plain);
		func2(func("spring", "Spring", "浮起回弹", "Spring", "浮上来时冲过头再落回的幅度", "How much a rising letter overshoots before it settles"), 0f, 1.5f, 0.1f, FieldUnit.Percent);
		func2(func("hop", "Hop", "唱到时跳一下", "Hop", "", ""), 0f, 2f, 0.1f, FieldUnit.Percent);
		func3(func("longnote", "LongNote", "长音效果", "Held notes", "拖长的尾音：放大发光 · 被压下去再弹回 · 两者一起（需要逐字歌词）", "A long note swells and glows, presses down, or both (word-timed lyrics)"), L("关", "放大发光", "下沉", "放大并下沉"), L("Off", "Swell", "Press", "Both"));
		func2(func("longamount", "LongAmount", "长音幅度", "Held note strength", "", ""), 0f, 2f, 0.1f, FieldUnit.Percent).When = (StyleProfile p) => p.LongNote != LongNote.Off;
		func2(func("wiggle", "Wiggle", "手绘抖动", "Wiggle", "每个字低帧率轻微抖动；0 是关", "A low-fps wobble; 0 is off"), 0f, 1.5f, 0.05f, FieldUnit.Percent);
		func2(func("dof", "Dof", "下一句虚化", "Defocus", "没轮到的句子有多虚、多暗；0 是关", "How blurred and dim the lines are while it is not their turn; 0 is off"), 0f, 2f, 0.1f, FieldUnit.Percent);
		action("衬底", "Backing");
		func2(func("shadow", "Shadow", "影子深浅", "Shadow", "字底下的深色，亮背景上托住字", "The dark under the letters that carries them on bright backgrounds"), 0f, 1f, 0.05f, FieldUnit.Percent);
		func2(func("shadowsize", "ShadowSize", "影子范围", "Shadow size", "0 是紧贴字的阴影；调大变成又宽又淡的一片", "0 hugs the letters; larger makes a wide soft shade"), 0f, 0.6f, 0.02f, FieldUnit.Em);
		func2(func("scrim", "Scrim", "整句暗垫", "Scrim", "整句后面垫一片很淡的暗影", "A faint dark patch behind the whole line"), 0f, 0.6f, 0.02f, FieldUnit.Percent);
		func2(func("ghost", "Ghost", "被挡时的透视", "See-through", "歌词被岩石挡住时透出来的亮度", "How bright a line shows through rock"), 0f, 0.8f, 0.04f, FieldUnit.Percent);
		func("underline", "Underline", "进度细线", "Progress line", "字下面一条细线跟着进度走", "A thin line under the letters that follows the song");
		action("翻译", "Translation");
		func2(func("trscale", "TrScale", "翻译字号", "Translation size", "", ""), 0.4f, 0.9f, 0.02f, FieldUnit.Percent);
		func2(func("tralpha", "TrAlpha", "翻译亮度", "Translation brightness", "", ""), 0.2f, 1f, 0.02f, FieldUnit.Percent);
		return list.ToArray();
	}
}
