using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.UnityLayer;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.TextCore.LowLevel;

namespace AoenMusicPlayer.Peak;

public enum TeammateRange
{
	M45,
	M100,
	M200,
	M300,
	Global
}

public enum AudioQuality
{
	Auto,
	Standard,
	High,
	Max
}

[BepInPlugin("com.ncc.immersivemusic", "奥恩音乐播放器", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
	public const string Guid = "com.ncc.immersivemusic";

	public const string Name = "奥恩音乐播放器";

	public const string Version = "1.0.0";

	internal static Plugin Instance;

	internal static ConfigEntry<TeammateRange> PartyRange;

	internal static ConfigEntry<bool> WallPull;

	internal static ConfigEntry<bool> TeammateLyrics;

	internal static ConfigEntry<AudioQuality> Quality;

	internal static ConfigEntry<TextLanguage> Language;

	internal static ConfigEntry<KeyCode> PanelKey;

	internal static ConfigEntry<KeyCode> PlayPauseKey;

	internal static ConfigEntry<KeyCode> NextKey;

	internal static ConfigEntry<KeyCode> PrevKey;

	internal static ConfigEntry<KeyCode> LyricsKey;

	internal static ConfigEntry<KeyCode> EarlierKey;

	internal static ConfigEntry<KeyCode> LaterKey;

	internal static ConfigEntry<bool> FaceYou;

	internal static ConfigEntry<bool> Smoke;

	internal static ConfigEntry<bool> ShowLyrics;

	internal static ConfigEntry<bool> Translation;

	internal static ConfigEntry<bool> SurfaceLyrics;

	internal static ConfigEntry<bool> WaitingDots;

	internal static ConfigEntry<bool> MatchWordTimed;

	internal static ConfigEntry<bool> DuckMusic;

	internal static ConfigEntry<bool> NowPlayingCard;

	internal static ConfigEntry<bool> SingAlong;

	internal static ConfigEntry<bool> FollowView;

	internal static ConfigEntry<bool> FollowSystem;

	internal static ConfigEntry<bool> FollowAnyApp;

	internal static ConfigEntry<bool> ShareMusic;

	internal static ConfigEntry<bool> HearTeammates;

	internal static ConfigEntry<bool> WalkLayout;

	internal static ConfigEntry<RepeatMode> Repeat;

	internal static ConfigEntry<float> TeammateVolume;

	internal static ConfigEntry<int> OffsetFormat;

	internal static ConfigEntry<float> LyricSize;

	internal static ConfigEntry<float> LyricDistance;

	internal static ConfigEntry<float> Volume;

	internal static ConfigEntry<float> DuckAmount;

	internal static ConfigEntry<float> SingAlongLead;

	internal static ConfigEntry<float> MusicPulse;

	internal static ConfigEntry<float> FollowOffset;

	internal static ConfigEntry<string> ActiveStyle;

	internal static ConfigEntry<int> StyleSchema;

	internal StyleStore Styles;

	internal static ConfigEntry<ChineseScript> Script;

	internal static ConfigEntry<CardLook> CardStyle;

	internal static ConfigEntry<CardProgress> CardBar;

	internal static ConfigEntry<CardAccent> CardColour;

	internal static ConfigEntry<float> CardCover;

	internal static ConfigEntry<float> CardSize;

	internal static ConfigEntry<float> CardOpacity;

	internal static ConfigEntry<float> CardSpin;

	internal static ConfigEntry<float> CardPlate;

	internal static ConfigEntry<bool> CardArtist;

	internal static ConfigEntry<bool> CardTime;

	internal static ConfigEntry<bool> CardScroll;

	internal static ConfigEntry<string> PreferredApp;

	internal static ConfigEntry<string> AppOffsets;

	internal static ConfigEntry<bool> VoiceShare;

	internal static ConfigEntry<float> VoiceShareVolume;

	internal VoiceMusic Voice;

	internal NeteaseClient Client;

	internal Sources Sources;

	internal MusicPlayer Player;

	internal LyricDirector Director;

	internal PeakWorld World;

	internal PlayerPanel Panel;

	internal SystemPlayer System;

	internal PartyMusic Party;

	internal GameObject Host;

	internal CoverColors Colors = Palette.Default();

	internal Texture2D Cover;

	internal string CoverKey = "";

	internal Account Me;

	private SessionLog sessionLog;

	internal StyleProfile StyleOverride;

	private const string OldLook = "6. 歌词样式 / Lyric Style";

	private const string OldLyrics = "2. 歌词 / Lyrics";

	private static readonly string[][] OldKeys = new string[21][]
	{
		new string[3] { "2. 歌词 / Lyrics", "逐字效果 / Word Effect", "effect" },
		new string[3] { "2. 歌词 / Lyrics", "立体字 / 3D Letters", "" },
		new string[3] { "2. 歌词 / Lyrics", "发光 / Glow", "glow" },
		new string[3] { "2. 歌词 / Lyrics", "手绘抖动 / Wiggle", "" },
		new string[3] { "2. 歌词 / Lyrics", "按封面配色 / Colors From Cover", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "入场动画 / Entrance", "intro" },
		new string[3] { "6. 歌词样式 / Lyric Style", "退场动画 / Exit", "outro" },
		new string[3] { "6. 歌词样式 / Lyric Style", "下沉上浮 / Sink And Rise", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "长音效果 / Held Notes", "longnote" },
		new string[3] { "6. 歌词样式 / Lyric Style", "唱到时跳一下 / Hop When Sung", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "已唱颜色 / Sung Colour", "fill" },
		new string[3] { "6. 歌词样式 / Lyric Style", "配色主题 / Colour Theme", "theme" },
		new string[3] { "6. 歌词样式 / Lyric Style", "字体 / Font", "font" },
		new string[3] { "6. 歌词样式 / Lyric Style", "粗体 / Bold", "bold" },
		new string[3] { "6. 歌词样式 / Lyric Style", "斜体 / Italic", "italic" },
		new string[3] { "6. 歌词样式 / Lyric Style", "描边 / Outline", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "阴影 / Shadow", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "立体厚度 / 3D Depth", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "未唱部分亮度 / Unsung Brightness", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "翻译字号 / Translation Size", "" },
		new string[3] { "6. 歌词样式 / Lyric Style", "字间距 / Letter Spacing", "" }
	};

	private static TMP_FontAsset checkedFont;

	private static TMP_FontAsset gameFont;

	private static float nextFontSearch;

	internal static string FontReport = "";

	private static readonly Dictionary<string, TMP_FontAsset> systemFonts = new Dictionary<string, TMP_FontAsset>();

	private static AudioMixerGroup musicGroup;

	private float holdAt;

	private bool holding;

	internal bool IsBuiltIn => CurrentStyleId().StartsWith("@");

	internal static string FontsDir => Path.Combine(Path.GetDirectoryName(((Object)(object)Instance != (Object)null) ? ((BaseUnityPlugin)Instance).Info.Location : "") ?? "", "fonts");

	internal static string T(string zh, string en)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		switch ((Language != null) ? Language.Value : TextLanguage.Auto)
		{
		case TextLanguage.Chinese:
			return zh;
		case TextLanguage.English:
			return en;
		default:
			try
			{
				var cURRENT_LANGUAGE = LocalizedText.CURRENT_LANGUAGE;
				return ((int)cURRENT_LANGUAGE == 9 || (int)cURRENT_LANGUAGE == 10) ? zh : en;
			}
			catch
			{
				return zh;
			}
		}
	}

	internal static float RangeMeters
	{
		get
		{
			switch ((PartyRange != null) ? PartyRange.Value : TeammateRange.M45)
			{
			case TeammateRange.M100:
				return 100f;
			case TeammateRange.M200:
				return 200f;
			case TeammateRange.M300:
				return 300f;
			case TeammateRange.Global:
				return 20000f;
			default:
				return 45f;
			}
		}
	}

	internal static string[] NeteaseLevels
	{
		get
		{
			switch ((Quality != null) ? Quality.Value : AudioQuality.Auto)
			{
			case AudioQuality.Standard:
				return new string[2] { "standard", "legacy" };
			case AudioQuality.High:
				return new string[3] { "higher", "standard", "legacy" };
			default:
				return new string[3] { "exhigh", "standard", "legacy" };
			}
		}
	}

	internal static bool PreferHighQuality => Quality == null || Quality.Value != AudioQuality.Standard;

	internal static string KugouQuality => PreferHighQuality ? "320" : "128";

	internal static string TeammateApp(int actor)
	{
		return T("队友", "Teammate") + " " + actor;
	}

	internal static bool IsTeammateApp(string app)
	{
		return !string.IsNullOrEmpty(app) && (app.StartsWith("队友 ", StringComparison.Ordinal) || app.StartsWith("Teammate ", StringComparison.Ordinal));
	}

	private void Awake()
	{
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected Obj, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected Obj, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected Obj, but got Unknown
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Expected Obj, but got Unknown
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected Obj, but got Unknown
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected Obj, but got Unknown
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected Obj, but got Unknown
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Expected Obj, but got Unknown
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Expected Obj, but got Unknown
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Expected Obj, but got Unknown
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Expected Obj, but got Unknown
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Expected Obj, but got Unknown
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Expected Obj, but got Unknown
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected Obj, but got Unknown
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		sessionLog = SessionLog.Start(this.Logger.SourceName, "奥恩音乐播放器 1.0.0, PEAK " + Application.version + ", Unity " + Application.unityVersion + ", " + SystemInfo.operatingSystem + ", started " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		Language = this.Config.Bind<TextLanguage>("0. 通用 / General", "语言 / Language", TextLanguage.Auto, "Auto = 跟随游戏语言 / follow the game.");
		PanelKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "打开播放器 / Open Player", (KeyCode)109, "打开 / 关闭播放器面板。Open / close the player panel.");
		PlayPauseKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "播放暂停 / Play Pause", (KeyCode)0, "None = 不设。");
		NextKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "下一首 / Next", (KeyCode)0, "None = 不设。");
		PrevKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "上一首 / Previous", (KeyCode)0, "None = 不设。");
		LyricsKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "歌词开关 / Toggle Lyrics", (KeyCode)0, "None = 不设。");
		EarlierKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "歌词提前 / Lyrics Earlier", (KeyCode)0, "跟随电脑播放器时，这个播放器的歌词提前 0.1 秒。None = 不设。");
		LaterKey = this.Config.Bind<KeyCode>("1. 按键 / Keys", "歌词推后 / Lyrics Later", (KeyCode)0, "跟随电脑播放器时，这个播放器的歌词推后 0.1 秒。None = 不设。");
		ShowLyrics = this.Config.Bind<bool>("2. 歌词 / Lyrics", "显示 3D 歌词 / Show 3D Lyrics", true, "歌词漂浮在世界里 / lyrics float in the world.");
		Translation = this.Config.Bind<bool>("2. 歌词 / Lyrics", "显示翻译 / Translation", true, "有翻译时显示在原文下面。");
		FaceYou = this.Config.Bind<bool>("2. 歌词 / Lyrics", "始终面向你 / Always Face You", true, "开：空中的歌词一直正对你；关：歌词出现后固定朝向，像立在世界里的牌子（贴在岩壁上的歌词总是贴着岩壁）。");
		Smoke = this.Config.Bind<bool>("2. 歌词 / Lyrics", "穿过时烟雾散开 / Smoke When Walked Through", true, "你或队友穿过歌词时，字像烟雾一样散开；离开后慢慢聚拢复原。关掉则歌词会主动躲开你。");
		SurfaceLyrics = this.Config.Bind<bool>("2. 歌词 / Lyrics", "歌词贴岩壁 / Lyrics On Rock", true, "面前有平整的岩壁时，歌词像投影一样贴在上面（爬山时很常见）。");
		WallPull = this.Config.Bind<bool>("2. 歌词 / Lyrics", "贴墙自动拉近 / Pull In Near Walls", true, "挡在相机和歌词之间的岩壁会把歌词自动拉到眼前。");
		LyricSize = this.Config.Bind<float>("2. 歌词 / Lyrics", "字号（视角度数）/ Size (degrees)", 4.2f, new ConfigDescription("一行字占视野多少度，远近都一样大。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(1.5f, 5f), Array.Empty<object>()));
		LyricDistance = this.Config.Bind<float>("2. 歌词 / Lyrics", "漂浮距离（米）/ Float Distance (m)", 6f, new ConfigDescription("空旷处歌词离你多远。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(3f, 15f), Array.Empty<object>()));
		if (Mathf.Approximately(LyricSize.Value, 2.7f) || Mathf.Approximately(LyricSize.Value, 3.4f))
		{
			LyricSize.Value = 4.2f;
		}
		WaitingDots = this.Config.Bind<bool>("2. 歌词 / Lyrics", "间奏等待动画 / Waiting Dots", true, "前奏和长间奏时显示三个渐满的呼吸圆点。");
		MatchWordTimed = this.Config.Bind<bool>("2. 歌词 / Lyrics", "匹配逐字歌词 / Match Word Timing", true, "这首歌只有整行歌词时，去网易云找同一首歌带逐字时间轴的版本对齐使用。");
		FollowView = this.Config.Bind<bool>("2. 歌词 / Lyrics", "歌词跟随视角 / Lyrics Follow View", false, "关（默认）：一句歌词出现后就固定在世界里，你往前走或转身它都留在原地，下一句会出现在新的视野里。开：空中的歌词始终跟着视角走，被挡住或甩到屏幕外会自己挪回来。");
		SingAlong = this.Config.Bind<bool>("2. 歌词 / Lyrics", "跟唱：提前显示下一句 / Sing-along: Show Next Line Early", true, "下一句在开唱前就淡淡地出现在旁边，方便提前看词；轮到它时原地开始逐字亮起。");
		SingAlongLead = this.Config.Bind<float>("2. 歌词 / Lyrics", "跟唱提前秒数 / Sing-along Lead (s)", 1.5f, new ConfigDescription("下一句提前多久出现。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.5f, 4f), Array.Empty<object>()));
		MusicPulse = this.Config.Bind<float>("2. 歌词 / Lyrics", "随音乐律动 / Pulse With The Music", 1f, new ConfigDescription("正在唱的那句随低音鼓点轻微起伏。0 = 关。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 2f), Array.Empty<object>()));
		WalkLayout = this.Config.Bind<bool>("2. 歌词 / Lyrics", "走路时歌词放远 / Lyrics Ahead While Walking", true, "在平地上走动时，歌词放到前方更远处的侧边，排成一行：先唱的离你近，后面的更远，不会一下就走过去。");
		NowPlayingCard = this.Config.Bind<bool>("2. 歌词 / Lyrics", "正在播放卡片 / Now Playing Card", true, "左上角显示封面、歌名和进度。");
		ActiveStyle = this.Config.Bind<string>("6. 歌词样式 / Lyric Style", "当前风格 / Active Style", "@default", "以 @ 开头是内置风格（@default @flow @tint @neon @cinema @brush @gold @hollow @minimal），否则是你自己的风格名。在面板「设置」里切换和编辑；你的风格存在 AoenMusicPlayer/styles.txt，一行一个分享码。");
		StyleSchema = this.Config.Bind<int>("6. 歌词样式 / Lyric Style", "样式存档版本 / Style Schema", 0, "内部使用，不要改。");
		Script = this.Config.Bind<ChineseScript>("6. 歌词样式 / Lyric Style", "简繁转换 / Chinese Script", ChineseScript.Original, "Original = 歌词原样；Simplified = 统一转成简体；Traditional = 统一转成繁体（逐字转换）。");
		CardStyle = this.Config.Bind<CardLook>("7. 左上角卡片 / Corner Card", "样式 / Style", CardLook.Cd, "Cd = 转动的光盘；Vinyl = 黑胶唱机；Cover = 封面卡片；Pill = 胶囊；Text = 只有文字。");
		CardCover = this.Config.Bind<float>("7. 左上角卡片 / Corner Card", "封面占比 / Cover Share", 0.4f, new ConfigDescription("光盘 / 唱片中间的封面占直径多少，1 = 封面铺满整张盘。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.2f, 1f), Array.Empty<object>()));
		CardBar = this.Config.Bind<CardProgress>("7. 左上角卡片 / Corner Card", "进度显示 / Progress", CardProgress.Ring, "Ring = 盘外一圈环；Bar = 文字下一条线；Arm = 唱臂；Time = 只显示时间；None = 不显示。");
		CardSize = this.Config.Bind<float>("7. 左上角卡片 / Corner Card", "大小 / Size", 1f, new ConfigDescription("", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.6f, 1.6f), Array.Empty<object>()));
		CardOpacity = this.Config.Bind<float>("7. 左上角卡片 / Corner Card", "透明度 / Opacity", 1f, new ConfigDescription("", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.3f, 1f), Array.Empty<object>()));
		CardSpin = this.Config.Bind<float>("7. 左上角卡片 / Corner Card", "转速 / Spin", 1f, new ConfigDescription("光盘转多快，0 = 不转。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 3f), Array.Empty<object>()));
		CardPlate = this.Config.Bind<float>("7. 左上角卡片 / Corner Card", "底板 / Backing", 0f, new ConfigDescription("文字后面垫的深色底板，0 = 没有（封面卡片和胶囊自带底板）。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 0.9f), Array.Empty<object>()));
		CardColour = this.Config.Bind<CardAccent>("7. 左上角卡片 / Corner Card", "强调色 / Accent", CardAccent.Cover, "进度的颜色：Cover = 封面取色；White = 白；Gold = 金。");
		CardArtist = this.Config.Bind<bool>("7. 左上角卡片 / Corner Card", "显示歌手 / Artist", true, "");
		CardTime = this.Config.Bind<bool>("7. 左上角卡片 / Corner Card", "显示时间 / Time", true, "");
		CardScroll = this.Config.Bind<bool>("7. 左上角卡片 / Corner Card", "长歌名滚动 / Scroll Long Titles", true, "关 = 太长的歌名用省略号。");
		PreferredApp = this.Config.Bind<string>("4. 其他播放器 / Other Players", "指定播放器 / Preferred App", "", "只监听这个程序（留空 = 谁在播放听谁）。在面板的「监听」页里点选即可。");
		AppOffsets = this.Config.Bind<string>("4. 其他播放器 / Other Players", "各播放器歌词偏移 / Per App Offsets", "", "每个播放器单独的歌词偏移（毫秒），格式 名称:毫秒|名称:毫秒。在「监听」页里调。");
		FollowSystem = this.Config.Bind<bool>("4. 其他播放器 / Other Players", "跟随电脑上的播放器 / Follow Music Apps", true, "电脑上的 Apple Music、QQ音乐、酷狗、网易云客户端、Spotify 等在放歌时，在游戏里显示它的歌词（声音由那个软件自己放）。要在面板首页那一排选了「监听」才会开始；游戏内正在放歌时不跟随。");
		OffsetFormat = this.Config.Bind<int>("4. 其他播放器 / Other Players", "偏移格式 / Offset Format", 1, "内部用：2 表示各播放器偏移只存你自己调的部分。Internal.");
		FollowOffset = this.Config.Bind<float>("4. 其他播放器 / Other Players", "歌词偏移（秒）/ Lyric Offset (s)", 0f, new ConfigDescription("跟随别的播放器时，歌词比声音慢就调大，快就调小。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(-5f, 5f), Array.Empty<object>()));
		FollowAnyApp = this.Config.Bind<bool>("4. 其他播放器 / Other Players", "跟随任何程序 / Follow Any App", false, "开：浏览器、视频播放器等任何有媒体会话的程序也跟随。默认只认音乐软件。");
		Volume = this.Config.Bind<float>("3. 声音 / Audio", "音量 / Volume", 0.8f, new ConfigDescription("", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
		Quality = this.Config.Bind<AudioQuality>("3. 声音 / Audio", "音质 / Audio Quality", AudioQuality.Auto, "Auto = 自动；Standard = 128k；High = 192k（QQ/酷狗为 320k）；Max = 320k。");
		Repeat = this.Config.Bind<RepeatMode>("3. 声音 / Audio", "播放模式 / Play Mode", RepeatMode.List, "List = 列表循环，One = 单曲循环，Shuffle = 随机播放，Order = 顺序播放（放完列表就停）。");
		ShareMusic = this.Config.Bind<bool>("5. 联机 / Multiplayer", "让队友听到我放的歌 / Share My Music", true, "开：你在游戏里放的歌，装了本 mod 的队友也能听到，声音从你的角色身上传出，离远了变小。");
		HearTeammates = this.Config.Bind<bool>("5. 联机 / Multiplayer", "听队友放的歌 / Hear Teammates Music", true, "开：队友放歌时，从他们的角色身上听到。");
		PartyRange = this.Config.Bind<TeammateRange>("5. 联机 / Multiplayer", "队友歌声距离 / Teammate Music Range", TeammateRange.M45, "45 = 原版；100/200/300 米；Global = 全地图。也决定你的歌能传多远。");
		TeammateLyrics = this.Config.Bind<bool>("5. 联机 / Multiplayer", "同步队友歌词 / Teammate Lyrics", true, "自己没放歌时，显示队友正在放的歌的歌词。关掉「听队友的歌」后不再显示。");
		TeammateVolume = this.Config.Bind<float>("5. 联机 / Multiplayer", "队友音乐音量 / Teammates Volume", 0.7f, new ConfigDescription("你自己在放歌时会再自动压低。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
		VoiceShare = this.Config.Bind<bool>("5. 联机 / Multiplayer", "通过语音分享音乐 / Share Through Voice Chat", false, "开：你在游戏里放的歌混进游戏自带的语音，没装本 mod 的队友也能听到（语音音质、单声道）。开着时不再用上面的方式同步，避免装了 mod 的队友听到两遍。没在说话时你的麦克风不会被传出去。");
		VoiceShareVolume = this.Config.Bind<float>("5. 联机 / Multiplayer", "语音里的音乐音量 / Music Volume In Voice", 0.6f, new ConfigDescription("混进语音的音乐有多响。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.1f, 1.5f), Array.Empty<object>()));
		DuckMusic = this.Config.Bind<bool>("3. 声音 / Audio", "压低游戏音乐 / Duck Game Music", true, "放歌时把游戏自带的背景音乐压低。");
		DuckAmount = this.Config.Bind<float>("3. 声音 / Audio", "压低到 / Duck To", 0.15f, new ConfigDescription("游戏音乐压到原来的多少。", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
		Host = new GameObject("AoenMusicPlayer");
		Object.DontDestroyOnLoad((Object)(object)Host);
		Jobs.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		Jobs.Ensure(Host);
		string path = AccountDir();
		string cookieFile = Path.Combine(path, "account.txt");
		Client = new NeteaseClient(cookieFile)
		{
			Log = (string s) =>
			{
				this.Logger.LogInfo((object)s);
			}
		};
		MusicPlayer.T = T;
		Player = Host.AddComponent<MusicPlayer>();
		Player.Client = Client;
		Sources = new Sources
		{
			Netease = Client,
			Qq = new QqClient(Path.Combine(path, "account-qq.txt"))
			{
				Log = (string s) =>
				{
					this.Logger.LogInfo((object)s);
				}
			},
			Kugou = new KugouClient(Path.Combine(path, "account-kugou.txt"))
			{
				Log = (string s) =>
				{
					this.Logger.LogInfo((object)s);
				}
			}
		};
		Player.Catalog = Sources;
		Sources.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.SetMinThreads(Math.Max(workerThreads, 16), Math.Max(completionPortThreads, 16));
		Player.MixerGroup = FindMusicGroup;
		Player.Volume = Volume.Value;
		Player.TrackChanged += OnTrackChanged;
		System = Host.AddComponent<SystemPlayer>();
		System.Player = Player;
		System.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		System.BridgePath = Path.Combine(Path.GetDirectoryName(this.Info.Location) ?? "", "AoenMusicPlayer.Bridge.exe");
		Player.FollowCommand = (string c) =>
		{
			System.Send(c);
		};
		MigrateAppOffsets();
		System.AppOffset = (string app) => DefaultAppOffset(app) + AppOffsetOf(app);
		Party = Host.AddComponent<PartyMusic>();
		Party.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		Voice = Host.AddComponent<VoiceMusic>();
		Voice.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		World = new PeakWorld();
		Director = Host.AddComponent<LyricDirector>();
		Director.World = World;
		Director.Placer = new LyricPlacer(World, new PlacerSettings());
		Director.Log = (string s) =>
		{
			this.Logger.LogInfo((object)s);
		};
		Styles = new StyleStore(Path.Combine(Path.Combine(Paths.ConfigPath, "AoenMusicPlayer"), "styles.txt"))
		{
			Log = (string s) =>
			{
				this.Logger.LogInfo((object)s);
			}
		};
		CarryOldStyleOver();
		Director.BeforeSpawn = () =>
		{
			EnsureFont();
			LyricText.PrepareMaterials(Director.Style);
		};
		ApplySettings();
		this.Config.SettingChanged += (object s, SettingChangedEventArgs e) =>
		{
			ApplySettings();
		};
		Panel = Host.AddComponent<PlayerPanel>();
		Host.AddComponent<Ducker>();
		new Harmony("com.ncc.immersivemusic").PatchAll(Assembly.GetExecutingAssembly());
		if (Client.LoggedIn)
		{
			RefreshAccount();
		}
		Probe.Status = StatusForProbe;
		SelfTest.MaybeStart(this);
		this.Logger.LogInfo((object)("奥恩音乐播放器 1.0.0 loaded" + (Client.LoggedIn ? " (logged in)" : "")));
	}

	private string AccountDir()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AoenMusicPlayer");
		string path = Path.Combine(Paths.ConfigPath, "AoenMusicPlayer");
		try
		{
			Directory.CreateDirectory(text);
			string[] array = new string[3] { "account.txt", "account-qq.txt", "account-kugou.txt" };
			foreach (string path2 in array)
			{
				string text2 = Path.Combine(path, path2);
				string text3 = Path.Combine(text, path2);
				if (File.Exists(text2))
				{
					if (!File.Exists(text3))
					{
						File.Copy(text2, text3);
					}
					File.Delete(text2);
				}
			}
		}
		catch (Exception ex)
		{
			this.Logger.LogWarning((object)("account folder: " + ex.Message));
		}
		return text;
	}

	private Dictionary<string, object> StatusForProbe()
	{
		Track track = (((Object)(object)Player != (Object)null) ? Player.Current : null);
		return new Dictionary<string, object>
		{
			["playing"] = (Object)(object)Player != (Object)null && Player.State == PlayState.Playing,
			["src"] = ((track == null) ? "" : ((track.Source == "qq") ? "qq" : ((track.Source == "kg") ? "kugou" : "netease"))),
			["follow"] = (Object)(object)System != (Object)null && !string.IsNullOrEmpty(System.Title),
			["netease"] = Client != null && Client.LoggedIn,
			["qq"] = Sources != null && Sources.Qq != null && Sources.Qq.LoggedIn,
			["kugou"] = Sources != null && Sources.Kugou != null && Sources.Kugou.LoggedIn
		};
	}

	internal void RefreshAccount()
	{
		Jobs.Run(() => Client.GetAccount(), (Account a) =>
		{
			Me = a;
			if (a == null && Client.LoggedIn)
			{
				this.Logger.LogWarning((object)"NetEase login expired: the panel asks to scan again");
			}
			if ((Object)(object)Panel != (Object)null)
			{
				Panel.AccountChanged();
			}
		});
	}

	internal void ApplySettings()
	{
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		StyleProfile styleProfile = CurrentStyle();
		PlacerSettings s = Director.Placer.S;
		s.LineAngle = LyricSize.Value * styleProfile.Size;
		s.PreferredDistance = LyricDistance.Value;
		Jobs.Log("settings: float distance " + LyricDistance.Value.ToString("0.#") + " m");
		s.AllowSurface = SurfaceLyrics.Value;
		LyricStyle style = Director.Style;
		style.Smoke = Smoke.Value;
		Director.FacePlayer = FaceYou.Value;
		style.Translation = Translation.Value;
		style.Effect = styleProfile.Effect;
		style.Intro = styleProfile.Intro;
		style.Outro = styleProfile.Outro;
		style.LongNote = styleProfile.LongNote;
		style.Fill = styleProfile.Fill;
		style.Bold = styleProfile.Bold;
		style.Italic = styleProfile.Italic;
		style.Glow = styleProfile.Glow;
		style.Float = styleProfile.Float > 0f;
		style.FloatAmount = styleProfile.Float;
		style.Hop = styleProfile.Hop;
		float num = styleProfile.Wiggle * ((styleProfile.Effect == LyricEffect.Pop) ? 1.8181818f : 1f);
		style.Wiggle = num > 0f;
		style.WiggleAmount = num;
		style.Outline = styleProfile.Outline;
		style.Shadow = styleProfile.Shadow;
		style.Spacing = styleProfile.Spacing;
		style.UnplayedAlpha = styleProfile.Unsung;
		style.TranslationScale = styleProfile.TrScale;
		style.TranslationAlpha = styleProfile.TrAlpha;
		style.GhostAlpha = styleProfile.Ghost;
		style.DepthLayers = styleProfile.Depth;
		style.Skin = styleProfile.Skin;
		style.Feather = styleProfile.Feather;
		style.Shine = styleProfile.Shine;
		style.Flicker = styleProfile.Flicker;
		style.Underline = styleProfile.Underline;
		style.Halo = styleProfile.Halo;
		style.HaloTravel = styleProfile.HaloTravel;
		style.HaloSize = styleProfile.HaloSize;
		style.ShadowSize = styleProfile.ShadowSize;
		style.Scrim = styleProfile.Scrim;
		style.Dof = styleProfile.Dof;
		style.Spring = styleProfile.Spring;
		style.LongAmount = styleProfile.LongAmount;
		style.Weight = styleProfile.Weight;
		Func<string, string> convert;
		if (Script.Value == ChineseScript.Simplified)
		{
			convert = Chinese.ToSimplified;
		}
		else
		{
			convert = ((Script.Value == ChineseScript.Traditional) ? new Func<string, string>(Chinese.ToTraditional) : ((Func<string, string>)((string x) => x)));
		}
		LyricText.Convert = convert;
		CoverColors coverColors = ((styleProfile.Theme != ColorTheme.Cover) ? ThemeColors(styleProfile.Theme) : Colors);
		style.Color = Tinted(coverColors.Text, styleProfile.Tint);
		style.Highlight = Tinted(coverColors.Highlight, styleProfile.Tint);
		style.TranslationColor = Tinted(coverColors.Translation, styleProfile.Tint);
		Rgb[] array = coverColors.Gradient ?? Palette.Default().Gradient;
		if (style.Gradient == null || style.Gradient.Length != array.Length)
		{
			style.Gradient = new Color[array.Length];
		}
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			style.Gradient[num2] = Tinted(array[num2], styleProfile.Tint);
		}
		Color glowColor = ToColor(coverColors.Glow);
		glowColor.a = 0.55f;
		style.GlowColor = glowColor;
		Palette.ToHsv(coverColors.Accent.R, coverColors.Accent.G, coverColors.Accent.B, out var h, out var s2, out var _);
		style.DepthColor = ToColor(Palette.FromHsv(h, Mathf.Clamp(s2, 0.45f, 0.85f), 0.42f));
		switch (styleProfile.HaloColor)
		{
		case HaloColor.White:
			style.HaloGradient = null;
			break;
		case HaloColor.Custom:
			style.HaloGradient = new Color[1] { HexColor(styleProfile.HaloCustom, Color.white) };
			break;
		default:
		{
			style.HaloGradient = new Color[array.Length];
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				style.HaloGradient[num3] = Tinted(array[num3], Mathf.Min(1f, styleProfile.Tint + 0.25f));
			}
			break;
		}
		}
		Color val = new Color(0.05f, 0.04f, 0.035f);
		style.OutlineColor = ((styleProfile.OutlineColor == EdgeColor.Theme) ? ToColor(coverColors.Accent) : ((styleProfile.OutlineColor == EdgeColor.Custom) ? HexColor(styleProfile.OutlineCustom, val) : val));
		if (styleProfile.TrueColour)
		{
			style.Color = style.Color.linear;
			style.Highlight = style.Highlight.linear;
			style.TranslationColor = style.TranslationColor.linear;
			style.OutlineColor = style.OutlineColor.linear;
			for (int num4 = 0; num4 < style.Gradient.Length; num4++)
			{
				style.Gradient[num4] = style.Gradient[num4].linear;
			}
			if (style.HaloGradient != null)
			{
				for (int num5 = 0; num5 < style.HaloGradient.Length; num5++)
				{
					style.HaloGradient[num5] = style.HaloGradient[num5].linear;
				}
			}
		}
		style.Version++;
		Director.Show = ShowLyrics.Value;
		Director.Preview = SingAlong.Value;
		Director.FollowView = FollowView.Value;
		System.Enabled = ListeningWanted();
		Player.FollowOffsetMs = (long)(FollowOffset.Value * 1000f);
		System.AnyApp = FollowAnyApp.Value;
		System.Preferred = PreferredApp.Value ?? "";
		System.RefreshOffset();
		Director.PreviewLeadMs = SingAlongLead.Value * 1000f;
		Director.PulseAmount = MusicPulse.Value;
		Player.Analyse = MusicPulse.Value > 0f && ShowLyrics.Value;
		Player.MatchWordTimed = MatchWordTimed.Value;
		Player.Repeat = Repeat.Value;
		Director.WalkLayout = WalkLayout.Value;
		if ((Object)(object)Voice != (Object)null)
		{
			Voice.On = VoiceShare.Value;
			Voice.Volume = VoiceShareVolume.Value;
		}
		if ((Object)(object)Party != (Object)null)
		{
			Party.Share = ShareMusic.Value || VoiceShare.Value;
			Party.Listen = HearTeammates.Value;
			Party.ListenVolume = TeammateVolume.Value;
		}
		if ((Object)(object)Player != (Object)null)
		{
			Player.Volume = Volume.Value;
		}
		EnsureFont();
		LyricText.PrepareMaterials(style);
	}

	internal static Color ToColor(Rgb c)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return new Color(c.R, c.G, c.B, 1f);
	}

	internal static Color Tinted(Rgb c, float tint)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!(tint >= 1f))
		{
			return Color.Lerp(Color.white, ToColor(c), Mathf.Max(0f, tint));
		}
		return ToColor(c);
	}

	internal static Color HexColor(string hex, Color fallback)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		string text = StyleCode.CleanHex(hex);
		Color result = default;
		if (text == null || !ColorUtility.TryParseHtmlString("#" + text, out result))
		{
			return fallback;
		}
		return result;
	}

	internal string CurrentStyleId()
	{
		string text = ((ActiveStyle != null) ? (ActiveStyle.Value ?? "") : "");
		bool num;
		if (!text.StartsWith("@"))
		{
			if (Styles == null)
			{
				goto IL_0058;
			}
			num = Styles.Find(text) != null;
		}
		else
		{
			num = StylePresets.Find(text) != null;
		}
		if (num)
		{
			return text;
		}
		goto IL_0058;
		IL_0058:
		return "@default";
	}

	internal StyleProfile CurrentStyle()
	{
		if (StyleOverride != null)
		{
			return StyleOverride;
		}
		string text = CurrentStyleId();
		if (!text.StartsWith("@"))
		{
			return Styles.Find(text);
		}
		return StylePresets.Find(text).Profile;
	}

	internal static string StyleName(string id)
	{
		StylePreset stylePreset = StylePresets.Find(id);
		if (stylePreset == null)
		{
			return id;
		}
		return T(stylePreset.NameZh, stylePreset.NameEn);
	}

	internal List<string> StyleIds()
	{
		List<string> list = new List<string>();
		StylePreset[] all = StylePresets.All;
		foreach (StylePreset stylePreset in all)
		{
			list.Add(stylePreset.Id);
		}
		foreach (StyleProfile item in Styles.User)
		{
			list.Add(item.Name);
		}
		return list;
	}

	internal void SelectStyle(string id)
	{
		if (ActiveStyle.Value != id)
		{
			ActiveStyle.Value = id;
		}
		else
		{
			ApplySettings();
		}
	}

	internal StyleProfile CopyStyle(string name)
	{
		StyleProfile styleProfile = CurrentStyle().Clone();
		styleProfile.Name = name;
		Styles.Add(styleProfile);
		SelectStyle(styleProfile.Name);
		return styleProfile;
	}

	internal StyleProfile EditableStyle(out string copiedAs)
	{
		copiedAs = null;
		if (!IsBuiltIn)
		{
			return CurrentStyle();
		}
		StyleProfile styleProfile = CopyStyle(StyleName(CurrentStyleId()) + T(" 改", " edit"));
		copiedAs = styleProfile.Name;
		return styleProfile;
	}

	internal void StyleChanged()
	{
		Styles.Save();
		ApplySettings();
	}

	private Dictionary<ConfigDefinition, string> Orphans()
	{
		return typeof(ConfigFile).GetProperty("OrphanedEntries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(this.Config, null) as Dictionary<ConfigDefinition, string>;
	}

	private void CarryOldStyleOver()
	{
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		if (StyleSchema.Value >= 2)
		{
			return;
		}
		Dictionary<ConfigDefinition, string> orphans = Orphans();
		if (orphans == null)
		{
			this.Logger.LogWarning((object)"lyric style: cannot read the old settings");
			StyleSchema.Value = 2;
			return;
		}
		Func<string, string, string> old = (string sec, string key) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected Obj, but got Unknown
			string value;
			return (!orphans.TryGetValue(new ConfigDefinition(sec, key), out value)) ? null : (value ?? "").Trim();
		};
		Func<string, string, float, float, float, float> func = (string sec, string key, float low, float normal, float high) =>
		{
			string text2 = old(sec, key);
			float result = ((!(text2 == "Low")) ? ((!(text2 == "High")) ? normal : high) : low);
			return result;
		};
		Func<string, string, bool, bool> func2 = (string sec, string key, bool def) =>
		{
			string text2 = old(sec, key);
			return (text2 != null) ? string.Equals(text2, "true", StringComparison.OrdinalIgnoreCase) : def;
		};
		StyleProfile styleProfile = new StyleProfile();
		string[][] oldKeys = OldKeys;
		foreach (string[] array in oldKeys)
		{
			string text = old(array[0], array[1]);
			StyleField styleField = StyleFields.Find(array[2]);
			if (text != null && styleField != null && styleField.TryParse(text, out var v))
			{
				styleField.Set(styleProfile, v);
			}
		}
		styleProfile.Outline = func("6. 歌词样式 / Lyric Style", "描边 / Outline", 0f, 0.12f, 0.25f);
		if (old("6. 歌词样式 / Lyric Style", "描边 / Outline") == null)
		{
			styleProfile.Outline = 0f;
		}
		styleProfile.Shadow = func("6. 歌词样式 / Lyric Style", "阴影 / Shadow", 0f, 0.7f, 1f);
		styleProfile.Depth = (func2("2. 歌词 / Lyrics", "立体字 / 3D Letters", arg3: true) ? ((int)func("6. 歌词样式 / Lyric Style", "立体厚度 / 3D Depth", 3f, 6f, 9f)) : 0);
		styleProfile.Unsung = func("6. 歌词样式 / Lyric Style", "未唱部分亮度 / Unsung Brightness", 0.25f, 0.42f, 0.65f);
		styleProfile.TrScale = func("6. 歌词样式 / Lyric Style", "翻译字号 / Translation Size", 0.55f, 0.66f, 0.8f);
		styleProfile.Spacing = func("6. 歌词样式 / Lyric Style", "字间距 / Letter Spacing", -3f, 0f, 8f);
		styleProfile.Float = (func2("6. 歌词样式 / Lyric Style", "下沉上浮 / Sink And Rise", arg3: true) ? 0.1f : 0f);
		styleProfile.Hop = (func2("6. 歌词样式 / Lyric Style", "唱到时跳一下 / Hop When Sung", arg3: true) ? 1f : 0f);
		styleProfile.Wiggle = (func2("2. 歌词 / Lyrics", "手绘抖动 / Wiggle", arg3: true) ? 0.55f : 0f);
		if (styleProfile.Theme == ColorTheme.Cover && !func2("2. 歌词 / Lyrics", "按封面配色 / Colors From Cover", arg3: true))
		{
			styleProfile.Theme = ColorTheme.WarmWhite;
		}
		if (!styleProfile.SameLook(new StyleProfile()))
		{
			styleProfile.Name = T("我的旧设置", "My old look");
			Styles.Add(styleProfile);
			ActiveStyle.Value = styleProfile.Name;
			this.Logger.LogInfo((object)("lyric style: the old settings became " + styleProfile.ToCode()));
		}
		oldKeys = OldKeys;
		foreach (string[] array2 in oldKeys)
		{
			orphans.Remove(new ConfigDefinition(array2[0], array2[1]));
		}
		StyleSchema.Value = 2;
		this.Config.Save();
	}

	private static CoverColors Make(Rgb text, Rgb glow, Rgb accent, params Rgb[] gradient)
	{
		return new CoverColors
		{
			Text = text,
			Highlight = new Rgb(1f, 1f, 1f),
			Glow = glow,
			Accent = accent,
			Gradient = gradient,
			Translation = new Rgb(text.R * 0.86f, text.G * 0.87f, text.B * 0.87f),
			FromCover = false
		};
	}

	internal static CoverColors ThemeColors(ColorTheme t)
	{
		return t switch
		{
			ColorTheme.Neon => Make(new Rgb(0.86f, 0.95f, 1f), new Rgb(0.2f, 1f, 0.9f), new Rgb(1f, 0.2f, 0.8f), new Rgb(0.2f, 1f, 0.95f), new Rgb(0.55f, 0.5f, 1f), new Rgb(1f, 0.3f, 0.85f)), 
			ColorTheme.Ice => Make(new Rgb(0.88f, 0.95f, 1f), new Rgb(0.5f, 0.8f, 1f), new Rgb(0.3f, 0.6f, 1f), new Rgb(0.78f, 0.96f, 1f), new Rgb(0.5f, 0.8f, 1f), new Rgb(0.42f, 0.6f, 1f)), 
			ColorTheme.Sakura => Make(new Rgb(1f, 0.93f, 0.95f), new Rgb(1f, 0.6f, 0.75f), new Rgb(1f, 0.5f, 0.7f), new Rgb(1f, 0.86f, 0.9f), new Rgb(1f, 0.66f, 0.8f), new Rgb(1f, 0.5f, 0.7f)), 
			ColorTheme.Forest => Make(new Rgb(0.93f, 1f, 0.9f), new Rgb(0.5f, 1f, 0.5f), new Rgb(0.3f, 0.8f, 0.4f), new Rgb(0.86f, 1f, 0.6f), new Rgb(0.5f, 0.95f, 0.55f), new Rgb(0.3f, 0.86f, 0.62f)), 
			ColorTheme.Gold => Make(new Rgb(1f, 0.96f, 0.85f), new Rgb(1f, 0.8f, 0.3f), new Rgb(1f, 0.75f, 0.2f), new Rgb(1f, 0.95f, 0.6f), new Rgb(1f, 0.82f, 0.3f), new Rgb(1f, 0.66f, 0.16f)), 
			ColorTheme.Sunset => Make(new Rgb(1f, 0.94f, 0.88f), new Rgb(1f, 0.5f, 0.3f), new Rgb(1f, 0.4f, 0.3f), new Rgb(1f, 0.86f, 0.4f), new Rgb(1f, 0.5f, 0.36f), new Rgb(0.86f, 0.36f, 0.7f)), 
			ColorTheme.Mono => Make(new Rgb(0.92f, 0.92f, 0.92f), new Rgb(1f, 1f, 1f), new Rgb(0.6f, 0.6f, 0.6f), new Rgb(1f, 1f, 1f), new Rgb(1f, 1f, 1f)), 
			_ => Palette.Default(), 
		};
	}

	internal bool ListeningWanted()
	{
		if (FollowSystem.Value && (Object)(object)Panel != (Object)null)
		{
			return Panel.Source == "listen";
		}
		return false;
	}

	internal static long DefaultAppOffset(string app)
	{
		return (app == "Apple Music") ? 1000 : 0;
	}

	private static void MigrateAppOffsets()
	{
		if (OffsetFormat.Value >= 2)
		{
			return;
		}
		List<string> list = new List<string>();
		string[] array = (AppOffsets.Value ?? "").Split('|', StringSplitOptions.None);
		foreach (string text in array)
		{
			int num = text.LastIndexOf(':');
			if (num > 0 && long.TryParse(text.Substring(num + 1), out var result))
			{
				string text2 = text.Substring(0, num);
				long num2 = result - DefaultAppOffset(text2);
				if (num2 != 0L)
				{
					list.Add(text2 + ":" + num2);
				}
			}
		}
		AppOffsets.Value = string.Join("|", list.ToArray());
		OffsetFormat.Value = 2;
	}

	internal static long AppOffsetOf(string app)
	{
		string[] array = (AppOffsets.Value ?? "").Split('|', StringSplitOptions.None);
		foreach (string text in array)
		{
			int num = text.LastIndexOf(':');
			if (num > 0 && text.Substring(0, num) == app && long.TryParse(text.Substring(num + 1), out var result))
			{
				return result;
			}
		}
		return 0L;
	}

	internal static void SetAppOffset(string app, long ms)
	{
		if (string.IsNullOrEmpty(app))
		{
			return;
		}
		List<string> list = new List<string>();
		string[] array = (AppOffsets.Value ?? "").Split('|', StringSplitOptions.None);
		foreach (string text in array)
		{
			int num = text.LastIndexOf(':');
			if (num > 0 && text.Substring(0, num) != app)
			{
				list.Add(text);
			}
		}
		if (ms != 0L)
		{
			list.Add(app.Replace("|", "").Replace(":", "") + ":" + ms);
		}
		AppOffsets.Value = string.Join("|", list.ToArray());
	}

	private static string[] FontFiles(LyricFont f)
	{
		return f switch
		{
			LyricFont.YaHei => new string[1] { "msyh.ttc" }, 
			LyricFont.YaHeiBold => new string[1] { "msyhbd.ttc" }, 
			LyricFont.HeiTi => new string[1] { "simhei.ttf" }, 
			LyricFont.KaiTi => new string[1] { "simkai.ttf" }, 
			LyricFont.SongTi => new string[1] { "simsun.ttc" }, 
			LyricFont.FangSong => new string[1] { "simfang.ttf" }, 
			LyricFont.DengXian => new string[1] { "Deng.ttf" }, 
			LyricFont.Serif => new string[7] { "NotoSerifSC-Bold.otf", "NotoSerifSC-Bold.ttf", "NotoSerifSC-SemiBold.otf", "NotoSerifSC-SemiBold.ttf", "SourceHanSerifSC-Bold.otf", "STZHONGS.TTF", "simsun.ttc" }, 
			LyricFont.Brush => new string[4] { "MaShanZheng-Regular.ttf", "STXINGKA.TTF", "FZSTK.TTF", "simkai.ttf" }, 
			_ => new string[0], 
		};
	}

	internal static string FontPath(StyleProfile p)
	{
		if (p == null || p.Font == LyricFont.Game)
		{
			return null;
		}
		string[] array = ((p.Font != LyricFont.Custom) ? FontFiles(p.Font) : new string[1] { Path.GetFileName(p.FontFile ?? "") });
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			try
			{
				string text2 = Path.Combine(FontsDir, text);
				if (File.Exists(text2))
				{
					return text2;
				}
				if (p.Font != LyricFont.Custom)
				{
					string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), text);
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return null;
	}

	internal static TMP_FontAsset FontFor(StyleProfile p)
	{
		string text = (((Object)(object)gameFont != (Object)null) ? FontPath(p) : null);
		if (text == null)
		{
			return null;
		}
		return SystemFont(p.Font, text);
	}

	internal Color SungColourOf(StyleProfile p)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Rgb[] array = ((p.Theme != ColorTheme.Cover) ? ThemeColors(p.Theme) : Colors).Gradient ?? Palette.Default().Gradient;
		return Tinted(array[array.Length / 2], Mathf.Max(0.35f, p.Tint));
	}

	internal static List<string> OwnFontFiles()
	{
		List<string> list = new List<string>();
		try
		{
			if (Directory.Exists(FontsDir))
			{
				string[] files = Directory.GetFiles(FontsDir);
				foreach (string path in files)
				{
					switch (Path.GetExtension(path).ToLowerInvariant())
					{
					case ".ttf":
					case ".otf":
					case ".ttc":
						list.Add(Path.GetFileName(path));
						break;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	private static TMP_FontAsset SystemFont(LyricFont f, string path)
	{
		if (systemFonts.TryGetValue(path, out var value))
		{
			return value;
		}
		TMP_FontAsset val = null;
		try
		{
			if (File.Exists(path))
			{
				val = TMP_FontAsset.CreateFontAsset(path, 0, 90, 9, (GlyphRenderMode)4165, 2048, 2048);
				if ((Object)(object)val != (Object)null)
				{
					((Object)val).name = "AoenMusicPlayer " + f.ToString() + ((f == LyricFont.Custom) ? (" " + Path.GetFileName(path)) : "");
					val.fallbackFontAssetTable = new List<TMP_FontAsset>();
					if ((Object)(object)gameFont != (Object)null)
					{
						val.fallbackFontAssetTable.Add(gameFont);
					}
					if ((Object)(object)gameFont != (Object)null && (Object)(object)((TMP_Asset)gameFont).material != (Object)null && (Object)(object)((TMP_Asset)val).material != (Object)null && (Object)(object)((TMP_Asset)val).material.shader != (Object)(object)((TMP_Asset)gameFont).material.shader)
					{
						Texture texture = ((TMP_Asset)val).material.GetTexture(ShaderUtilities.ID_MainTex);
						float num = ((TMP_Asset)val).material.GetFloat(ShaderUtilities.ID_GradientScale);
						float num2 = ((TMP_Asset)val).material.GetFloat(ShaderUtilities.ID_TextureWidth);
						float num3 = ((TMP_Asset)val).material.GetFloat(ShaderUtilities.ID_TextureHeight);
						((TMP_Asset)val).material.shader = ((TMP_Asset)gameFont).material.shader;
						((TMP_Asset)val).material.SetTexture(ShaderUtilities.ID_MainTex, texture);
						((TMP_Asset)val).material.SetFloat(ShaderUtilities.ID_GradientScale, num);
						((TMP_Asset)val).material.SetFloat(ShaderUtilities.ID_TextureWidth, num2);
						((TMP_Asset)val).material.SetFloat(ShaderUtilities.ID_TextureHeight, num3);
					}
				}
			}
		}
		catch (Exception ex)
		{
			FontReport = FontReport + "; " + f.ToString() + " failed: " + ex.Message;
			val = null;
		}
		if ((Object)(object)val == (Object)null)
		{
			Instance?.Logger_Info("lyric font " + f.ToString() + " (" + path + ") could not be made: using the game font");
		}
		else
		{
			Instance?.Logger_Info("lyric font " + f.ToString() + ": " + path);
		}
		systemFonts[path] = val;
		return val;
	}

	internal static void EnsureFont()
	{
		if ((Object)(object)gameFont == (Object)null && Time.realtimeSinceStartup >= nextFontSearch)
		{
			nextFontSearch = Time.realtimeSinceStartup + 2f;
			TMP_FontAsset[] array = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
			foreach (TMP_FontAsset val in array)
			{
				if (((Object)val).name == "DarumaDropOne-Regular SDF")
				{
					gameFont = val;
					break;
				}
			}
		}
		TMP_FontAsset val2 = (((Object)(object)gameFont != (Object)null) ? gameFont : TMP_Settings.defaultFontAsset);
		TMP_FontAsset val3 = val2;
		StyleProfile styleProfile = (((Object)(object)Instance != (Object)null && Instance.Styles != null) ? Instance.CurrentStyle() : null);
		string text = (((Object)(object)gameFont != (Object)null) ? FontPath(styleProfile) : null);
		if (text != null)
		{
			val3 = SystemFont(styleProfile.Font, text) ?? val2;
		}
		if ((Object)(object)LyricText.Font != (Object)(object)val3)
		{
			LyricText.Font = val3;
		}
		if ((Object)(object)val2 == (Object)null || (Object)(object)checkedFont == (Object)(object)val2)
		{
			return;
		}
		checkedFont = val2;
		uint[] array2 = default;
		bool flag = val2.HasCharacters("的一是了我不人在他有这个上们来到时大地为子中你说生国年着就那和要她出也得里后自以会家可下而过天去能对小多然于心学么之都好看起发当没成只如事把还用第样道想作种开美总从无情己面最女但现前些所同日手又行意动方期它头经长儿回位分爱老因很给名法间斯知世什两次使身者被高已亲其进此话常与活正感见明问力理尔点文几定本公特做外孩相西果走将月十实向声车全信重三机工物气每并别真打太新比才便夫再书部水像眼等体却加电主界门利海受听表德少克代员许先口由死安写性马光白或住难望教命花结乐色更拉东神记处让母父应直字场平报友关放至张认接告入笑内英军候民岁往何度山觉路带万男边风解叫任金快原吃妈变通师立象数四失满战远格士音轻目条呢●", out array2, true, true);
		FontReport = ((Object)val2).name + " covers CJK probe: " + flag + ((array2 != null && array2.Length != 0) ? (" (missing " + array2.Length + ")") : "");
		if (flag)
		{
			return;
		}
		string[] array3 = new string[5] { "msyh.ttc", "msyhbd.ttc", "simhei.ttf", "Deng.ttf", "simsun.ttc" };
		foreach (string text2 in array3)
		{
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), text2);
			if (!File.Exists(text3))
			{
				continue;
			}
			try
			{
				TMP_FontAsset val4 = TMP_FontAsset.CreateFontAsset(text3, 0, 90, 9, (GlyphRenderMode)4165, 2048, 2048);
				if ((Object)(object)val4 == (Object)null)
				{
					continue;
				}
				((Object)val4).name = "AoenMusicPlayer CJK (" + text2 + ")";
				if (TMP_Settings.fallbackFontAssets == null)
				{
					TMP_Settings.fallbackFontAssets = new List<TMP_FontAsset>();
				}
				TMP_Settings.fallbackFontAssets.Add(val4);
				FontReport = FontReport + "; added fallback " + text2 + " -> covers: " + val2.HasCharacters("的一是了我不人在他有这个上们来到时大地为子中你说生国年着就那和要她出也得里后自以会家可下而过天去能对小多然于心学么之都好看起发当没成只如事把还用第样道想作种开美总从无情己面最女但现前些所同日手又行意动方期它头经长儿回位分爱老因很给名法间斯知世什两次使身者被高已亲其进此话常与活正感见明问力理尔点文几定本公特做外孩相西果走将月十实向声车全信重三机工物气每并别真打太新比才便夫再书部水像眼等体却加电主界门利海受听表德少克代员许先口由死安写性马光白或住难望教命花结乐色更拉东神记处让母父应直字场平报友关放至张认接告入笑内英军候民岁往何度山觉路带万男边风解叫任金快原吃妈变通师立象数四失满战远格士音轻目条呢●", out array2, true, true);
				break;
			}
			catch (Exception ex)
			{
				FontReport = FontReport + "; " + text2 + " failed: " + ex.Message;
			}
		}
	}

	internal static void PreloadGlyphs(TMP_FontAsset main, string text)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between Unknown and I4
		if ((Object)(object)main == (Object)null || string.IsNullOrEmpty(text))
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c >= ' ')
			{
				if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
				{
					hashSet.Add((uint)char.ConvertToUtf32(c, text[i + 1]));
					i++;
				}
				else
				{
					hashSet.Add(c);
				}
			}
		}
		List<TMP_FontAsset> list = new List<TMP_FontAsset> { main };
		if (main.fallbackFontAssetTable != null)
		{
			list.AddRange(main.fallbackFontAssetTable);
		}
		if (TMP_Settings.fallbackFontAssets != null)
		{
			list.AddRange(TMP_Settings.fallbackFontAssets);
		}
		HashSet<TMP_FontAsset> hashSet2 = new HashSet<TMP_FontAsset>();
		uint[] array2 = default;
		foreach (TMP_FontAsset item2 in list)
		{
			if (hashSet.Count == 0)
			{
				break;
			}
			if ((Object)(object)item2 == (Object)null || !hashSet2.Add(item2))
			{
				continue;
			}
			try
			{
				Dictionary<uint, TMP_Character> table = item2.characterLookupTable;
				if (table != null)
				{
					hashSet.RemoveWhere((uint u) => table.ContainsKey(u));
				}
				if (hashSet.Count == 0 || (int)item2.atlasPopulationMode != 1)
				{
					continue;
				}
				uint[] array = new uint[hashSet.Count];
				hashSet.CopyTo(array);
				item2.TryAddCharacters(array, out array2, false);
				hashSet.Clear();
				if (array2 != null)
				{
					uint[] array3 = array2;
					foreach (uint item in array3)
					{
						hashSet.Add(item);
					}
				}
			}
			catch (Exception ex)
			{
				Instance?.Logger_Info("glyph preload on " + ((Object)item2).name + ": " + ex.Message);
			}
		}
	}

	internal static AudioMixerGroup FindMusicGroup()
	{
		if ((Object)(object)musicGroup != (Object)null)
		{
			return musicGroup;
		}
		AudioMixerGroup[] array = Resources.FindObjectsOfTypeAll<AudioMixerGroup>();
		foreach (AudioMixerGroup val in array)
		{
			if (((Object)val).name.IndexOf("Music", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				musicGroup = val;
				break;
			}
		}
		return musicGroup;
	}

	private void OnTrackChanged(Track t)
	{
		if (t == null || string.IsNullOrEmpty(t.CoverUrl))
		{
			return;
		}
		string key = t.CoverUrl;
		Jobs.Run(() => Client.Download((t.Source == "" && t.CoverUrl.Contains("music.126.net")) ? (t.CoverUrl + "?param=160y160") : t.CoverUrl), (byte[] bytes) =>
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			if (Player.Current != null && !(Player.Current.CoverUrl != key) && bytes != null)
			{
				Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false);
				if (!ImageCompat.Load(val, bytes))
				{
					Object.Destroy((Object)(object)val);
				}
				else
				{
					if ((Object)(object)Cover != (Object)null)
					{
						Object.Destroy((Object)(object)Cover);
					}
					Cover = val;
					CoverKey = key;
					Color32[] pixels = val.GetPixels32();
					byte[] array = new byte[pixels.Length * 4];
					for (int i = 0; i < pixels.Length; i++)
					{
						array[i * 4] = pixels[i].r;
						array[i * 4 + 1] = pixels[i].g;
						array[i * 4 + 2] = pixels[i].b;
						array[i * 4 + 3] = pixels[i].a;
					}
					Colors = Palette.FromPixels(array);
					ManualLogSource logger = this.Logger;
					string[] array2 = new string[5] { "cover colours: accent ", null, null, null, null };
					Rgb accent = Colors.Accent;
					array2[1] = accent.ToString();
					array2[2] = " text ";
					accent = Colors.Text;
					array2[3] = accent.ToString();
					array2[4] = (Colors.FromCover ? "" : " (default)");
					logger.LogInfo((object)string.Concat(array2));
					ApplySettings();
				}
			}
		}, (Exception e) =>
		{
			this.Logger.LogInfo((object)("cover failed: " + e.Message));
		});
	}

	private void Update()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (Player.IsActive && ShowLyrics.Value)
		{
			World.Tick();
		}
		if ((Object)(object)Panel != (Object)null && Panel.Typing)
		{
			return;
		}
		if (Pressed(PanelKey))
		{
			if (Panel.Open)
			{
				Panel.Toggle();
			}
			else
			{
				holdAt = Time.unscaledTime;
				holding = true;
			}
		}
		if (holding)
		{
			if (Input.GetKey(PanelKey.Value))
			{
				if (!Panel.WheelOpen && Time.unscaledTime - holdAt > 0.22f)
				{
					Panel.ShowWheel();
				}
			}
			else
			{
				holding = false;
				if (Panel.WheelOpen)
				{
					Panel.WheelRelease();
				}
				else
				{
					Panel.Toggle();
				}
			}
		}
		if (Pressed(PlayPauseKey))
		{
			Player.TogglePause();
		}
		if (Pressed(NextKey))
		{
			Player.Next();
		}
		if (Pressed(PrevKey))
		{
			Player.Previous();
		}
		if (Pressed(LyricsKey))
		{
			ShowLyrics.Value = !ShowLyrics.Value;
		}
		if (Pressed(EarlierKey) && (Object)(object)Panel != (Object)null)
		{
			Panel.NudgeFollow(1);
		}
		if (Pressed(LaterKey) && (Object)(object)Panel != (Object)null)
		{
			Panel.NudgeFollow(-1);
		}
	}

	private static bool Pressed(ConfigEntry<KeyCode> k)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if ((int)k.Value != 0)
		{
			return Input.GetKeyDown(k.Value);
		}
		return false;
	}

	internal void Logger_Info(string s)
	{
		this.Logger.LogInfo((object)s);
	}

	internal static void TestLog(string s)
	{
		Debug.Log((object)("[IM-TEST] " + s));
	}
}
