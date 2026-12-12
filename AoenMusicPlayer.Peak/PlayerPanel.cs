using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using BepInEx.Configuration;
using HarmonyLib;
using AoenMusicPlayer.Core;
using AoenMusicPlayer.UnityLayer;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AoenMusicPlayer.Peak;

internal class PlayerPanel : MonoBehaviour
{
	private class RowRef
	{
		public string Id = "";

		public Button B;

		public TextMeshProUGUI Idx;

		public string IdxText;

		public CanvasGroup Acts;
	}

	private class Setting
	{
		public string Name;

		public string Hint;

		public string Group;

		public int Kind;

		public Func<string> State;

		public Action Click;

		public Action Right;

		public string[] Labels;

		public Func<int> GetI;

		public Action<int> SetI;

		public Func<float> GetF;

		public Action<float> SetF;

		public float Min;

		public float Max;

		public float Step;

		public Func<float, string> Show;

		public string ButtonText;

		public ConfigEntry<KeyCode> Key;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<float, float, Color> _003C_003E9__55_2;

		public static Func<float, float, Color> _003C_003E9__55_3;

		public static Func<float, float, Color> _003C_003E9__55_5;

		public static Func<float, float, Color> _003C_003E9__55_6;

		public static Func<string> _003C_003E9__198_0;

		public static Func<string> _003C_003E9__198_3;

		public static Func<string> _003C_003E9__198_5;

		public static Func<string> _003C_003E9__198_8;

		public static Func<string> _003C_003E9__198_9;

		public static UnityAction _003C_003E9__209_3;

		public static Action<float> _003C_003E9__209_4;

		public static Action _003C_003E9__236_0;

		public static Action _003C_003E9__257_4;

		public static Func<float, string> _003C_003E9__344_4;

		public static Func<float, string> _003C_003E9__344_5;

		public static UnityAction _003C_003E9__373_0;

		public static Action _003C_003E9__374_1;

		public static Action<long> _003C_003E9__375_2;

		public static Func<int> _003C_003E9__431_2;

		public static Action<int> _003C_003E9__431_3;

		public static Func<int> _003C_003E9__431_4;

		public static Action<int> _003C_003E9__431_5;

		public static Func<float> _003C_003E9__431_6;

		public static Action<float> _003C_003E9__431_7;

		public static Func<float, string> _003C_003E9__431_8;

		public static Func<float, string> _003C_003E9__431_11;

		internal Color _003CMakeShapes_003Eb__55_2(float x, float y)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Sqrt(x * x + y * y);
			float num2 = Mathf.Atan2(y, x);
			Color val = Color.HSVToRGB(Mathf.Repeat(num2 / ((float)Math.PI * 2f) * 2f + num * 0.3f, 1f), 0.22f, 1f);
			float num3 = 0.5f + 0.5f * Mathf.Cos(num2 * 2f + 0.6f);
			Color val2 = Color.Lerp(new Color(0.78f, 0.8f, 0.84f), val, 0.35f + 0.4f * num3);
			val2 *= 0.93f + 0.07f * Mathf.Sin(num * 380f);
			if (num < 0.36f)
			{
				val2 = Color.Lerp(val2, new Color(0.9f, 0.92f, 0.95f), 0.5f);
			}
			val2.a = Edge(num, 1f, 1f / 256f) * ((num < 0.2f) ? 0.55f : 1f);
			return val2;
		}

		internal Color _003CMakeShapes_003Eb__55_3(float x, float y)
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Sqrt(x * x + y * y);
			float num2 = Mathf.Atan2(y, x);
			float num3 = 0.07f + 0.035f * (0.5f + 0.5f * Mathf.Sin(num * 300f));
			float num4 = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(num2 * 2f - 0.8f)), 12f) * 0.18f * Mathf.Clamp01((num - 0.38f) * 4f);
			float num5 = num3 + num4;
			return new Color(num5, num5, num5, Edge(num, 1f, 1f / 256f));
		}

		internal Color _003CMakeShapes_003Eb__55_5(float x, float y)
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Abs(x) * 64f / 2f;
			float num2 = Mathf.Abs(y) * 64f / 2f;
			float num3 = 24f;
			float num4 = 32f - num3;
			float num5 = Mathf.Max(0f, num - num4);
			float num6 = Mathf.Max(0f, num2 - num4);
			return new Color(1f, 1f, 1f, Edge(Mathf.Sqrt(num5 * num5 + num6 * num6), num3 - 0.5f, 1f));
		}

		internal Color _003CMakeShapes_003Eb__55_6(float x, float y)
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			float num = (y + 1f) / 2f;
			Color result = ((num > 0.45f) ? Color.Lerp(new Color(0.91f, 0.44f, 0.32f), new Color(0.96f, 0.64f, 0.35f), (num - 0.45f) / 0.55f) : Color.Lerp(new Color(0.24f, 0.25f, 0.36f), new Color(0.91f, 0.44f, 0.32f), num / 0.45f));
			float num2 = x - 0.3f;
			float num3 = y - 0.3f;
			if (num2 * num2 + num3 * num3 < 0.09f)
			{
				result = new Color(1f, 0.91f, 0.64f);
			}
			if (y < -0.45f + 0.25f * Mathf.Sin(x * 2.2f + 0.8f))
			{
				result = new Color(0.17f, 0.18f, 0.26f);
			}
			return result;
		}

		internal string _003CAddStyleRows_003Eb__198_0()
		{
			return Yel(Plugin.StyleName(Plugin.Instance.CurrentStyleId()));
		}

		internal string _003CAddStyleRows_003Eb__198_3()
		{
			return Yel(T("复制", "copy"));
		}

		internal string _003CAddStyleRows_003Eb__198_5()
		{
			return Yel(T("改名", "rename"));
		}

		internal string _003CAddStyleRows_003Eb__198_8()
		{
			return Yel(T("复制", "copy"));
		}

		internal string _003CAddStyleRows_003Eb__198_9()
		{
			return Yel(T("粘贴", "paste"));
		}

		internal void _003CBuildFooter_003Eb__209_3()
		{
			SetVolume((Plugin.Volume.Value > 0f) ? 0f : 0.7f);
		}

		internal void _003CBuildFooter_003Eb__209_4(float v)
		{
			SetVolume(v);
		}

		internal void _003CTestMenu_003Eb__236_0()
		{
		}

		internal void _003CShowListen_003Eb__257_4()
		{
			Plugin.PreferredApp.Value = "";
		}

		internal string _003CBuildCardLook_003Eb__344_4(float v)
		{
			if (!(v <= 0.01f))
			{
				return v.ToString("0.0") + "×";
			}
			return T("不转", "still");
		}

		internal string _003CBuildCardLook_003Eb__344_5(float v)
		{
			if (!(v <= 0.01f))
			{
				return Pct(v);
			}
			return T("无", "none");
		}

		internal void _003CAppMenu_003Eb__373_0()
		{
			Plugin.PreferredApp.Value = "";
		}

		internal void _003CAppList_003Eb__374_1()
		{
			Plugin.PreferredApp.Value = "";
		}

		internal void _003CNowTool_003Eb__375_2(long ms)
		{
			Plugin.FollowOffset.Value = (float)ms / 1000f;
		}

		internal int _003CBuildSettings_003Eb__431_2()
		{
			if (!(Plugin.MusicPulse.Value <= 0f))
			{
				if (!(Plugin.MusicPulse.Value > 1.4f))
				{
					return 1;
				}
				return 2;
			}
			return 0;
		}

		internal void _003CBuildSettings_003Eb__431_3(int i)
		{
			Plugin.MusicPulse.Value = i switch
			{
				1 => 1f, 
				0 => 0f, 
				_ => 2f, 
			};
		}

		internal int _003CBuildSettings_003Eb__431_4()
		{
			return (int)Plugin.Repeat.Value;
		}

		internal void _003CBuildSettings_003Eb__431_5(int i)
		{
			Plugin.Repeat.Value = (RepeatMode)i;
		}

		internal float _003CBuildSettings_003Eb__431_6()
		{
			return Plugin.FollowOffset.Value;
		}

		internal void _003CBuildSettings_003Eb__431_7(float v)
		{
			Plugin.FollowOffset.Value = v;
		}

		internal string _003CBuildSettings_003Eb__431_8(float v)
		{
			return Shift((long)Mathf.Round(v * 1000f));
		}

		internal string _003CBuildSettings_003Eb__431_11(float v)
		{
			return Shift((long)Mathf.Round(v * 1000f));
		}
	}

	internal Track CardDemo;

	internal long CardDemoPos = 97000L;

	internal long CardDemoDur = 269000L;

	private float cardK = 1f;

	private float cardEventAt;

	private float cardTextAt;

	private float cardSpinDeg;

	private float cardScrollT;

	private long cardSong;

	private PlayState cardState;

	private string cardTitleWas = "";

	private float cardTitleW;

	private RectTransform cPlate;

	private RectTransform cDisc;

	private RectTransform cSpin;

	private RectTransform cLabel;

	private RectTransform cHole;

	private RectTransform cRingBg;

	private RectTransform cRing;

	private RectTransform cArm;

	private RectTransform cSquare;

	private RectTransform cDot;

	private RectTransform cTextBox;

	private RectTransform cTitleView;

	private RectTransform cBar;

	private RectTransform cBarFill;

	private RectTransform cEq;

	private RectTransform cNote;

	private RectTransform cPillFill;

	private Image cPlateImg;

	private Image cDiscImg;

	private Image cRingImg;

	private Image cRingBgImg;

	private Image cBarImg;

	private Image cBarFillImg;

	private Image cPillFillImg;

	private Image cHoleImg;

	private RawImage cLabelArt;

	private RawImage cSquareArt;

	private RawImage cDotArt;

	private TextMeshProUGUI cTitle;

	private TextMeshProUGUI cArtist;

	private TextMeshProUGUI cTime;

	private Image cNoteImg;

	private readonly Image[] cEqBars = new Image[4];

	private static Sprite sCircle;

	private static Sprite sRing;

	private static Sprite sCd;

	private static Sprite sVinyl;

	private static Sprite sRound;

	private static Sprite sSheen;

	private static Texture2D sArt;

	private Texture roundOf;

	private Texture2D roundTex;

	private static readonly Color Cream = Hex("DFDAC2");

	private static readonly Color White = Hex("FDF8F2");

	private static readonly Color Faded = Hex("9E9A88");

	private static readonly Color Gold = Hex("F1C100");

	private static readonly Color OrangeP = Hex("A8470F");

	private static readonly Color OrangeB = Hex("E06F00");

	private static readonly Color GreenP = Hex("244B1E");

	private static readonly Color GreenB = Hex("0D6F1D");

	private static readonly Color BlueP = Hex("2F649F");

	private static readonly Color BlueB = Hex("008F98");

	private static readonly Color GreyP = Hex("3A3832");

	private static readonly Color GreyB = Hex("6B675B");

	private static readonly FieldInfo PauseMenuField = AccessTools.Field(typeof(GUIManager), "pauseMenu");

	private RectTransform root;

	private RectTransform panel;

	private RectTransform card;

	private CanvasGroup group;

	private CanvasGroup cardGroup;

	private float vis;

	private float cardVis;

	private TMP_FontAsset font;

	private GameObject buttonTemplate;

	private Sprite bannerSprite;

	private bool built;

	private int tab;

	private const int Tabs = 6;

	private RectTransform listView;

	private RectTransform listContent;

	private ScrollRect listScroll;

	private TextMeshProUGUI status;

	private TextMeshProUGUI account;

	private TextMeshProUGUI heading;

	private TMP_InputField input;

	private Button backButton;

	private RectTransform chipRow;

	private RectTransform headRight;

	private readonly Button[] chipBtn = new Button[4];

	private static readonly string[] ChipIds = new string[4] { "all", "", "qq", "kg" };

	private List<Track> shown = new List<Track>();

	private List<Track> shownSearch;

	private readonly Dictionary<string, List<Playlist>> homeCache = new Dictionary<string, List<Playlist>>();

	private readonly Dictionary<string, List<Playlist>> mineCache = new Dictionary<string, List<Playlist>>();

	internal const int TabSearch = 0;

	internal const int TabMine = 1;

	internal const int TabHome = 2;

	internal const int TabQueue = 3;

	internal const int TabSettings = 4;

	internal const int TabNow = 5;

	private static readonly int[] TabOrder = new int[6] { 5, 2, 0, 1, 3, 4 };

	private Playlist openList;

	private int listVersion;

	private int focusFrame;

	private bool dropSelection;

	private readonly List<RowRef> rows = new List<RowRef>();

	private string lastCurrentId;

	private int lastQueueCount;

	private TextMeshProUGUI npTitle;

	private TextMeshProUGUI npArtist;

	private TextMeshProUGUI npTime;

	private TextMeshProUGUI npDur;

	private TextMeshProUGUI npMsg;

	private TextMeshProUGUI volLabel;

	private Image npFill;

	private Image volFill;

	private RectTransform npKnob;

	private RectTransform volKnob;

	private DragBar seekBar;

	private DragBar volBar;

	private RawImage npCover;

	private Button playBtn;

	private Button listenBtn;

	private Button repeatBtn;

	private Button prevBtn;

	private Button nextBtn;

	private Button volBtn;

	private RectTransform loginBox;

	private RawImage qrImage;

	private TextMeshProUGUI loginStatus;

	private QrTicket ticket;

	private readonly HashSet<string> expiredTold = new HashSet<string>();

	private string loginSource = "";

	private TextMeshProUGUI loginTitle;

	private TextMeshProUGUI loginGain;

	private string source = "";

	internal const string ListenId = "listen";

	private bool follow;

	private readonly Button[] loginTabs = new Button[3];

	private float nextPoll;

	private bool polling;

	private readonly Dictionary<Button, string> labels = new Dictionary<Button, string>();

	private readonly Dictionary<Button, TextMeshProUGUI> labelTexts = new Dictionary<Button, TextMeshProUGUI>();

	private const float W = 1280f;

	private const float H = 800f;

	private const float ListTop = 176f;

	private const float ListBottom = 172f;

	private const float RowH = 50f;

	private string deleteArmed;

	private float deleteArmedUntil;

	private Action<string> asking;

	private string searchWas = "";

	private string placeholderWas = "";

	private static readonly string[] ModeIcons = new string[4] { "repeat", "repeat1", "shuffle", "order" };

	private bool listenShown;

	private string listenSeen = "";

	private static readonly Color RowIdle = A(Cream, 0.05f);

	private static readonly Color RowHover = A(Cream, 0.17f);

	private static readonly Color RowPress = A(Gold, 0.34f);

	private static readonly Color RowNow = A(Gold, 0.15f);

	private static readonly Color RowNowHover = A(Gold, 0.26f);

	private float headerAt;

	private string noticeFor;

	private int noticeTimes;

	private bool noticeThisOpen;

	private bool noticeDone;

	private int lookMode;

	private string lookGroup;

	private RectTransform lookRoot;

	private RectTransform lookBar;

	private readonly Button[] lookModeBtn = new Button[3];

	private bool lookDirty;

	private static readonly Vector3 StageAt = new Vector3(0f, -20000f, 0f);

	private static readonly Color StageSky = new Color(0.19f, 0.21f, 0.24f);

	private const float LiveH = 124f;

	private const float ThumbH = 64f;

	private Camera liveCam;

	private Camera thumbCam;

	private RenderTexture liveRT;

	private LyricText live;

	private LyricText thumbText;

	private int liveVersion = -1;

	private int thumbAge;

	private TMP_FontAsset liveFont;

	private float liveT0;

	private RectTransform liveBox;

	private CanvasGroup liveGroup;

	private string thumbId;

	private bool thumbRestore;

	private readonly Dictionary<string, RenderTexture> thumbs = new Dictionary<string, RenderTexture>();

	private readonly Dictionary<string, string> thumbSig = new Dictionary<string, string>();

	private readonly Dictionary<string, RawImage> chipThumb = new Dictionary<string, RawImage>();

	private static readonly LyricLine ThumbLyric = new LyricLine
	{
		TimeMs = 0L,
		EndMs = 2000L,
		Text = "山顶的星光",
		Translation = "starlight"
	};

	private static readonly Track LookDemoTrack = new Track
	{
		Name = "晴天",
		Artists = "周杰伦 · 叶惠美"
	};

	private static readonly LyricLine DemoLyric = new LyricLine
	{
		TimeMs = 0L,
		EndMs = 3200L,
		Text = "我抬头仰望 山顶的星光",
		Translation = "I look up to the starlight on the summit"
	};

	private float RowStep = 70f;

	private static readonly Color Chip = new Color(0.17f, 0.16f, 0.14f, 1f);

	private static readonly Color ChipOn = new Color(0.36f, 0.3f, 0.08f, 1f);

	private static readonly Color Track_ = new Color(1f, 1f, 1f, 0.16f);

	private const float LiveBoxH = 190f;

	private const float CoverS = 300f;

	private const float LyrX = 334f;

	private const float LineH = 56f;

	private RectTransform nowRoot;

	private RectTransform nowLyrView;

	private RectTransform nowLyrContent;

	private RawImage nowCover;

	private readonly List<TextMeshProUGUI> nowLines = new List<TextMeshProUGUI>();

	private Lyrics nowLyrics;

	private int nowLine = -1;

	private string nowStamp = "";

	private float nowScroll;

	private const float ActW = 124f;

	private int selRow = -1;

	private RectTransform dropLine;

	private const int KLegacy = 0;

	private const int KToggle = 1;

	private const int KChoice = 2;

	private const int KNum = 3;

	private const int KButton = 4;

	private const int KKey = 5;

	private const int KInfo = 6;

	private List<Setting> settings;

	private string setGroup;

	private string setQuery = "";

	private string songQuery = "";

	private ConfigEntry<KeyCode> keyWait;

	private RectTransform setNav;

	private const float SetNavW = 176f;

	private const float SetRowH = 66f;

	private string curGroup = "";

	private const float SideW = 232f;

	private const float HeadH = 84f;

	private const float FootH = 112f;

	private const float Pad = 24f;

	private const float MainW = 1048f;

	private const float ListW = 1000f;

	private static readonly Color NavOn = Hex("D9622A");

	private static readonly Color Line = new Color(0.875f, 0.855f, 0.76f, 0.12f);

	private static readonly Color Plate = new Color(0.875f, 0.855f, 0.76f, 0.06f);

	private RectTransform side;

	private RectTransform acctBox;

	private RectTransform popRoot;

	private RectTransform popBlock;

	private RectTransform toastRoot;

	private readonly Image[] navBg = new Image[6];

	private readonly Image[] navIcon = new Image[6];

	private readonly TextMeshProUGUI[] navText = new TextMeshProUGUI[6];

	private readonly TextMeshProUGUI[] acctName = new TextMeshProUGUI[3];

	private readonly TextMeshProUGUI[] acctState = new TextMeshProUGUI[3];

	private readonly Image[] acctDot = new Image[3];

	private TextMeshProUGUI toastText;

	private TextMeshProUGUI toastBtnText;

	private Button toastBtn;

	private Image toastBg;

	private Action toastAction;

	private float toastHideAt;

	private string logoutArmed;

	private static readonly string[] NavIcons = new string[6] { "search", "library", "compass", "queue", "sliders", "disc" };

	internal const string AllId = "all";

	private string searchSrc = "all";

	private List<Track> pendingList;

	private int pendingIndex;

	private string trialTold = "";

	private static readonly Dictionary<string, string[]> Gains = new Dictionary<string, string[]>
	{
		{
			"",
			new string[3] { "+每日推荐、你的歌单和「我喜欢」", "+会员歌听完整版（有会员时）", "-不登录：免费歌能听，会员歌只有试听" }
		},
		{
			"qq",
			new string[3] { "+能播放 QQ音乐 的歌（不登录只能搜和看歌词）", "+你的歌单", "+QQ音乐 独家的歌" }
		},
		{
			"kg",
			new string[3] { "+会员歌听完整版（有会员时）", "+你的歌单", "-不登录：免费歌直接能听，自带逐字歌词" }
		}
	};

	private const float WheelR = 230f;

	private const float WheelHole = 86f;

	private RectTransform wheelRoot;

	private RectTransform flashRoot;

	private readonly Image[] wheelSeg = new Image[6];

	private TextMeshProUGUI wheelSong;

	private TextMeshProUGUI wheelPick;

	private TextMeshProUGUI flashText;

	private CanvasGroup flashGroup;

	private float flashUntil;

	private int wheelPickIdx = -1;

	private static readonly string[] WheelIcons = new string[6] { "pause", "next", "lyrics", "panel", "mute", "prev" };

	private float wheelVolume;

	internal bool Open { get; private set; }

	internal bool Typing
	{
		get
		{
			if (Open && (Object)(object)input != (Object)null)
			{
				return input.isFocused;
			}
			return false;
		}
	}

	private bool Listening => follow;

	private string SourceName => Sources.Name(source, Chinese);

	private static bool BridgeMissing => Plugin.Instance.System.Problem.StartsWith("missing ", StringComparison.Ordinal);

	internal int Tab => tab;

	internal int RowCount => rows.Count;

	internal string StatusText
	{
		get
		{
			if (!((Object)(object)status != (Object)null))
			{
				return "";
			}
			return ((TMP_Text)status).text;
		}
	}

	internal string Source
	{
		get
		{
			if (!follow)
			{
				return source;
			}
			return "listen";
		}
	}

	internal string LoginSource => loginSource;

	internal bool LoginShowing
	{
		get
		{
			if ((Object)(object)loginBox != (Object)null)
			{
				return ((Component)loginBox).gameObject.activeSelf;
			}
			return false;
		}
	}

	internal Texture QrShown
	{
		get
		{
			if (!((Object)(object)qrImage != (Object)null))
			{
				return null;
			}
			return qrImage.texture;
		}
	}

	internal int ThumbCount => thumbs.Count;

	internal bool LookPreview
	{
		get
		{
			if (Open && tab == 4)
			{
				return lookMode != 0;
			}
			return false;
		}
	}

	internal bool CardPreview
	{
		get
		{
			if (Open && tab == 4)
			{
				return lookMode == 2;
			}
			return false;
		}
	}

	private float NowH
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return nowRoot.sizeDelta.y;
		}
	}

	private static bool Chinese => T("1", "0") == "1";

	private bool PopShowing => (Object)(object)popRoot != (Object)null;

	internal bool WheelOpen { get; private set; }

	private string[] WheelNames => new string[6]
	{
		T("暂停 / 播放", "Pause / play"),
		T("下一首", "Next"),
		T("歌词开关", "Lyrics"),
		T("打开面板", "Open panel"),
		T("静音", "Mute"),
		T("上一首", "Previous")
	};

	private static Texture2D Tex(int n, Func<float, float, Color> px, bool keepReadable = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(n, n, (TextureFormat)4, true)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)2
		};
		Color[] array = new Color[n * n];
		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				array[i * n + j] = px(((float)j + 0.5f) / (float)n * 2f - 1f, ((float)i + 0.5f) / (float)n * 2f - 1f);
			}
		}
		val.SetPixels(array);
		val.Apply(true, !keepReadable);
		return val;
	}

	private static Sprite Spr(Texture2D t, float border = 0f)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		return Sprite.Create(t, new Rect(0f, 0f, (float)((Texture)t).width, (float)((Texture)t).height), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, new Vector4(border, border, border, border));
	}

	private static float Edge(float d, float r, float px)
	{
		return Mathf.Clamp01((r - d) / px + 0.5f);
	}

	private static void MakeShapes()
	{
		if ((Object)(object)sCircle != (Object)null)
		{
			return;
		}
		float px = 1f / 128f;
		sCircle = Spr(Tex(256, (float x, float y) =>
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			return new Color(1f, 1f, 1f, Edge(Mathf.Sqrt(x * x + y * y), 1f - px, px));
		}));
		sRing = Spr(Tex(256, (float x, float y) =>
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			float d = Mathf.Sqrt(x * x + y * y);
			return new Color(1f, 1f, 1f, Edge(d, 1f - px, px) * (1f - Edge(d, 0.86f, px)));
		}));
		sCd = Spr(Tex(512, (float x, float y) =>
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Sqrt(x * x + y * y);
			float num2 = Mathf.Atan2(y, x);
			Color val = Color.HSVToRGB(Mathf.Repeat(num2 / ((float)Math.PI * 2f) * 2f + num * 0.3f, 1f), 0.22f, 1f);
			float num3 = 0.5f + 0.5f * Mathf.Cos(num2 * 2f + 0.6f);
			Color val2 = Color.Lerp(new Color(0.78f, 0.8f, 0.84f), val, 0.35f + 0.4f * num3);
			val2 *= 0.93f + 0.07f * Mathf.Sin(num * 380f);
			if (num < 0.36f)
			{
				val2 = Color.Lerp(val2, new Color(0.9f, 0.92f, 0.95f), 0.5f);
			}
			val2.a = Edge(num, 1f, 1f / 256f) * ((num < 0.2f) ? 0.55f : 1f);
			return val2;
		}));
		sVinyl = Spr(Tex(512, (float x, float y) =>
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Sqrt(x * x + y * y);
			float num2 = Mathf.Atan2(y, x);
			float num3 = 0.07f + 0.035f * (0.5f + 0.5f * Mathf.Sin(num * 300f));
			float num4 = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(num2 * 2f - 0.8f)), 12f) * 0.18f * Mathf.Clamp01((num - 0.38f) * 4f);
			float num5 = num3 + num4;
			return new Color(num5, num5, num5, Edge(num, 1f, 1f / 256f));
		}));
		sSheen = Spr(Tex(256, (float x, float y) =>
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			float d = Mathf.Sqrt(x * x + y * y);
			float num = Mathf.Clamp01(0.5f - 0.6f * (x * 0.6f - y * 0.8f)) * 0.35f;
			return new Color(1f, 1f, 1f, num * Edge(d, 1f - px, px));
		}));
		sRound = Spr(Tex(64, (float x, float y) =>
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Abs(x) * 64f / 2f;
			float num2 = Mathf.Abs(y) * 64f / 2f;
			float num3 = 24f;
			float num4 = 32f - num3;
			float num5 = Mathf.Max(0f, num - num4);
			float num6 = Mathf.Max(0f, num2 - num4);
			return new Color(1f, 1f, 1f, Edge(Mathf.Sqrt(num5 * num5 + num6 * num6), num3 - 0.5f, 1f));
		}), 31f);
		sArt = Tex(128, (float x, float y) =>
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			float num = (y + 1f) / 2f;
			Color result = ((num > 0.45f) ? Color.Lerp(new Color(0.91f, 0.44f, 0.32f), new Color(0.96f, 0.64f, 0.35f), (num - 0.45f) / 0.55f) : Color.Lerp(new Color(0.24f, 0.25f, 0.36f), new Color(0.91f, 0.44f, 0.32f), num / 0.45f));
			float num2 = x - 0.3f;
			float num3 = y - 0.3f;
			if (num2 * num2 + num3 * num3 < 0.09f)
			{
				result = new Color(1f, 0.91f, 0.64f);
			}
			if (y < -0.45f + 0.25f * Mathf.Sin(x * 2.2f + 0.8f))
			{
				result = new Color(0.17f, 0.18f, 0.26f);
			}
			return result;
		}, keepReadable: true);
	}

	private Image Img(Transform parent, string name, Sprite sp, Color c)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, name);
		Vector2 anchorMin = (val.anchorMax = new Vector2(0.5f, 0.5f));
		val.anchorMin = anchorMin;
		Image val3 = ((Component)val).gameObject.AddComponent<Image>();
		val3.sprite = sp;
		((Graphic)val3).color = c;
		((Graphic)val3).raycastTarget = false;
		if ((Object)(object)sp == (Object)(object)sRound)
		{
			val3.type = (Image.Type)1;
		}
		return val3;
	}

	private RawImage MaskedArt(Transform parent, string name, Sprite shape, out RectTransform holder)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Image val = Img(parent, name, shape, Color.white);
		if ((Object)(object)shape != (Object)(object)sCircle)
		{
			((Component)val).gameObject.AddComponent<Mask>().showMaskGraphic = false;
		}
		else
		{
			((Graphic)val).color = new Color(1f, 1f, 1f, 0f);
		}
		holder = ((Graphic)val).rectTransform;
		RectTransform val2 = Node((Transform)(object)holder, "Art");
		Stretch(val2);
		RawImage val3 = ((Component)val2).gameObject.AddComponent<RawImage>();
		((Graphic)val3).raycastTarget = false;
		return val3;
	}

	private Texture Round(Texture src)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)src == (Object)(object)roundOf && (Object)(object)roundTex != (Object)null)
		{
			return (Texture)(object)roundTex;
		}
		Texture2D val = (Texture2D)(object)((src is Texture2D) ? src : null);
		if ((Object)(object)val == (Object)null || !((Texture)val).isReadable)
		{
			return src;
		}
		roundOf = src;
		if ((Object)(object)roundTex == (Object)null)
		{
			roundTex = new Texture2D(256, 256, (TextureFormat)4, true)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)2,
				name = "IM round cover"
			};
		}
		int num = Mathf.Min(((Texture)val).width, ((Texture)val).height);
		float num2 = (float)num / (float)((Texture)val).width;
		float num3 = (float)num / (float)((Texture)val).height;
		float num4 = (1f - num2) * 0.5f;
		float num5 = (1f - num3) * 0.5f;
		float num6 = 1f / 128f;
		Color[] array = new Color[65536];
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				float num7 = ((float)j + 0.5f) / 256f;
				float num8 = ((float)i + 0.5f) / 256f;
				float num9 = num7 * 2f - 1f;
				float num10 = num8 * 2f - 1f;
				Color pixelBilinear = val.GetPixelBilinear(num4 + num7 * num2, num5 + num8 * num3);
				pixelBilinear.a *= Edge(Mathf.Sqrt(num9 * num9 + num10 * num10), 1f - num6, num6);
				array[i * 256 + j] = pixelBilinear;
			}
		}
		roundTex.SetPixels(array);
		roundTex.Apply(true, false);
		return (Texture)(object)roundTex;
	}

	private static void TopLeft(RectTransform rt)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 anchorMin = (rt.anchorMax = new Vector2(0f, 1f));
		rt.anchorMin = anchorMin;
		rt.pivot = new Vector2(0.5f, 0.5f);
	}

	private static void At(RectTransform rt, float left, float top, float w, float h)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		rt.anchoredPosition = new Vector2(left + w * 0.5f, 0f - (top + h * 0.5f));
		rt.sizeDelta = new Vector2(w, h);
	}

	private void BuildCard()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		MakeShapes();
		card = Node((Transform)(object)root, "NowPlayingCard");
		RectTransform val = card;
		Vector2 anchorMin = (card.anchorMax = new Vector2(0f, 1f));
		val.anchorMin = anchorMin;
		card.pivot = new Vector2(0f, 1f);
		card.anchoredPosition = new Vector2(28f, -28f);
		card.sizeDelta = new Vector2(400f, 92f);
		cardGroup = ((Component)card).gameObject.AddComponent<CanvasGroup>();
		cardGroup.alpha = 0f;
		cardGroup.blocksRaycasts = false;
		cardGroup.interactable = false;
		cPlateImg = Img((Transform)(object)card, "Plate", sRound, new Color(0.06f, 0.055f, 0.05f, 0.5f));
		cPlate = ((Graphic)cPlateImg).rectTransform;
		TopLeft(cPlate);
		cPillFillImg = Img((Transform)(object)card, "Progress", sRound, Color.white);
		cPillFill = ((Graphic)cPillFillImg).rectTransform;
		TopLeft(cPillFill);
		cDisc = Node((Transform)(object)card, "Disc");
		TopLeft(cDisc);
		cRingBgImg = Img((Transform)(object)cDisc, "RingBack", sRing, new Color(1f, 1f, 1f, 0.2f));
		cRingBg = ((Graphic)cRingBgImg).rectTransform;
		cRingImg = Img((Transform)(object)cDisc, "Ring", sRing, Color.white);
		cRing = ((Graphic)cRingImg).rectTransform;
		cRingImg.type = (Image.Type)3;
		cRingImg.fillMethod = (Image.FillMethod)4;
		cRingImg.fillOrigin = 2;
		cRingImg.fillClockwise = true;
		cSpin = Node((Transform)(object)cDisc, "Spin");
		RectTransform val3 = cSpin;
		anchorMin = (cSpin.anchorMax = new Vector2(0.5f, 0.5f));
		val3.anchorMin = anchorMin;
		cDiscImg = Img((Transform)(object)cSpin, "Disc", sCd, Color.white);
		cLabelArt = MaskedArt((Transform)(object)cSpin, "Label", sCircle, out cLabel);
		cHoleImg = Img((Transform)(object)cSpin, "Hole", sCircle, new Color(0.9f, 0.88f, 0.84f, 1f));
		cHole = ((Graphic)cHoleImg).rectTransform;
		((Graphic)Img((Transform)(object)cDisc, "Sheen", sSheen, Color.white)).rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		cArm = Node((Transform)(object)cDisc, "Arm");
		RectTransform val5 = cArm;
		anchorMin = (cArm.anchorMax = new Vector2(0.5f, 0.5f));
		val5.anchorMin = anchorMin;
		cArm.pivot = new Vector2(0.5f, 1f);
		Image val7 = Img((Transform)(object)cArm, "Stick", null, new Color(0.85f, 0.82f, 0.76f));
		((Graphic)val7).rectTransform.anchorMin = new Vector2(0.5f, 0f);
		((Graphic)val7).rectTransform.anchorMax = new Vector2(0.5f, 1f);
		((Graphic)val7).rectTransform.sizeDelta = new Vector2(4f, 0f);
		Image val8 = Img((Transform)(object)cArm, "Pivot", sCircle, new Color(0.78f, 0.75f, 0.7f));
		RectTransform rectTransform = ((Graphic)val8).rectTransform;
		anchorMin = (((Graphic)val8).rectTransform.anchorMax = new Vector2(0.5f, 1f));
		rectTransform.anchorMin = anchorMin;
		((Graphic)val8).rectTransform.sizeDelta = new Vector2(14f, 14f);
		Image val10 = Img((Transform)(object)cArm, "Head", null, new Color(0.3f, 0.29f, 0.27f));
		RectTransform rectTransform2 = ((Graphic)val10).rectTransform;
		anchorMin = (((Graphic)val10).rectTransform.anchorMax = new Vector2(0.5f, 0f));
		rectTransform2.anchorMin = anchorMin;
		((Graphic)val10).rectTransform.sizeDelta = new Vector2(10f, 16f);
		cSquareArt = MaskedArt((Transform)(object)card, "Cover", sRound, out cSquare);
		TopLeft(cSquare);
		cDotArt = MaskedArt((Transform)(object)card, "Dot", sCircle, out cDot);
		TopLeft(cDot);
		cNoteImg = Img((Transform)(object)card, "Stroke", null, Gold);
		cNote = ((Graphic)cNoteImg).rectTransform;
		TopLeft(cNote);
		cTextBox = Node((Transform)(object)card, "Words");
		TopLeft(cTextBox);
		cTitleView = Node((Transform)(object)cTextBox, "TitleView");
		RectTransform val12 = cTitleView;
		anchorMin = (cTitleView.anchorMax = new Vector2(0f, 1f));
		val12.anchorMin = anchorMin;
		cTitleView.pivot = new Vector2(0f, 1f);
		((Component)cTitleView).gameObject.AddComponent<RectMask2D>();
		cTitle = Text((Transform)(object)cTitleView, "", 23f, White, (TextAlignmentOptions)4097, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(300f, 40f));
		((TMP_Text)cTitle).rectTransform.pivot = new Vector2(0f, 0.5f);
		((TMP_Text)cTitle).fontStyle = (FontStyles)1;
		cArtist = Text((Transform)(object)cTextBox, "", 17f, Cream, (TextAlignmentOptions)4097, new Vector2(0f, 1f), Vector2.zero, new Vector2(300f, 30f));
		((TMP_Text)cArtist).rectTransform.pivot = new Vector2(0f, 0.5f);
		cTime = Text((Transform)(object)cTextBox, "", 15f, Faded, (TextAlignmentOptions)4097, new Vector2(0f, 1f), Vector2.zero, new Vector2(200f, 26f));
		((TMP_Text)cTime).rectTransform.pivot = new Vector2(0f, 0.5f);
		cBarImg = Img((Transform)(object)cTextBox, "Bar", null, new Color(1f, 1f, 1f, 0.22f));
		cBar = ((Graphic)cBarImg).rectTransform;
		RectTransform val14 = cBar;
		anchorMin = (cBar.anchorMax = new Vector2(0f, 1f));
		val14.anchorMin = anchorMin;
		cBar.pivot = new Vector2(0f, 0.5f);
		cBarFillImg = Img((Transform)(object)cBar, "Fill", null, Color.white);
		cBarFill = ((Graphic)cBarFillImg).rectTransform;
		cBarFill.anchorMin = Vector2.zero;
		cBarFill.anchorMax = new Vector2(0f, 1f);
		RectTransform val16 = cBarFill;
		anchorMin = (cBarFill.offsetMax = Vector2.zero);
		val16.offsetMin = anchorMin;
		cEq = Node((Transform)(object)card, "Bars");
		TopLeft(cEq);
		for (int i = 0; i < 4; i++)
		{
			cEqBars[i] = Img((Transform)(object)cEq, "Bar" + i, null, Color.white);
			RectTransform rectTransform3 = ((Graphic)cEqBars[i]).rectTransform;
			anchorMin = (rectTransform3.anchorMax = new Vector2(0f, 0f));
			rectTransform3.anchorMin = anchorMin;
			rectTransform3.pivot = new Vector2(0f, 0f);
		}
		Graphic[] componentsInChildren = ((Component)card).GetComponentsInChildren<Graphic>(true);
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].raycastTarget = false;
		}
	}

	private static string Clock(long ms)
	{
		long num = Math.Max(0L, ms / 1000);
		return num / 60 + ":" + (num % 60).ToString("00");
	}

	private void UpdateCard(float dt)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1147: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		Plugin instance = Plugin.Instance;
		MusicPlayer player = instance.Player;
		bool cardPreview = CardPreview;
		Track track = CardDemo ?? player.Current ?? (cardPreview ? LookDemoTrack : null);
		bool flag = Plugin.NowPlayingCard.Value && (!Open | cardPreview) && track != null && (((CardDemo != null) | cardPreview) || (player.IsActive && (Object)(object)Character.localCharacter != (Object)null));
		if ((Object)(object)card == (Object)null)
		{
			if (!flag || !Resolve())
			{
				return;
			}
			BuildCard();
		}
		cardVis = Mathf.MoveTowards(cardVis, flag ? 1f : 0f, dt / 0.25f);
		float num = 1f - (1f - cardVis) * (1f - cardVis);
		bool flag2 = cardVis > 0f;
		if (((Component)card).gameObject.activeSelf != flag2)
		{
			((Component)card).gameObject.SetActive(flag2);
		}
		PeakWorld.NowPlayingCard = (flag ? card : null);
		if (!flag2 || track == null)
		{
			return;
		}
		cardGroup.alpha = num * Plugin.CardOpacity.Value;
		card.anchoredPosition = new Vector2(28f - 40f * (1f - num), -28f);
		bool flag3 = CardDemo != null || player.Current == null;
		PlayState playState = (flag3 ? PlayState.Playing : player.State);
		bool flag4 = playState == PlayState.Loading;
		bool flag5 = playState == PlayState.Paused;
		long num2 = RuntimeHelpers.GetHashCode(track);
		float unscaledTime = UnityEngine.Time.unscaledTime;
		if (num2 != cardSong || playState != cardState)
		{
			cardSong = num2;
			cardState = playState;
			cardEventAt = unscaledTime;
			cardTextAt = 0f;
			cardScrollT = 0f;
		}
		bool flag6 = (flag3 | flag4 | flag5) || unscaledTime - cardEventAt < 7f;
		cardK = Mathf.MoveTowards(cardK, flag6 ? 1f : 0f, dt / 0.35f);
		float num3 = cardK * cardK * (3f - 2f * cardK);
		float value = Plugin.CardSize.Value;
		float num4 = value * Mathf.Lerp(0.66f, 1f, num3);
		CardLook value2 = Plugin.CardStyle.Value;
		CardProgress value3 = Plugin.CardBar.Value;
		long num5 = (flag3 ? CardDemoDur : player.DurationMs);
		long num6 = (flag3 ? CardDemoPos : player.PositionMs);
		float num7;
		if (flag4)
		{
			num7 = player.LoadProgress;
		}
		else
		{
			num7 = ((num5 > 0) ? Mathf.Clamp01((float)num6 / (float)num5) : 0f);
		}
		Color val;
		if (Plugin.CardColour.Value == CardAccent.White)
		{
			val = White;
		}
		else
		{
			val = (Color)((Plugin.CardColour.Value == CardAccent.Gold) ? new Color(0.91f, 0.76f, 0.45f) : Plugin.ToColor(instance.Colors.Accent));
		}
		Texture val2 = (Texture)(object)(((Object)(object)instance.Cover != (Object)null && instance.CoverKey == track.CoverUrl) ? instance.Cover : sArt);
		bool flag7 = value2 == CardLook.Cd || value2 == CardLook.Vinyl;
		bool flag8 = Plugin.CardArtist.Value && num3 > 0.5f;
		bool flag9 = (Plugin.CardTime.Value && num3 > 0.5f) || value3 == CardProgress.Time;
		bool flag10 = value3 == CardProgress.Bar || (!flag7 && value2 != CardLook.Pill && (value3 == CardProgress.Ring || value3 == CardProgress.Arm));
		if (value2 == CardLook.Pill || value3 == CardProgress.None || value3 == CardProgress.Time)
		{
			flag10 = false;
		}
		float num8 = 0f;
		((Component)cDisc).gameObject.SetActive(flag7);
		((Component)cSquare).gameObject.SetActive(value2 == CardLook.Cover);
		((Component)cDot).gameObject.SetActive(value2 == CardLook.Pill);
		((Component)cNote).gameObject.SetActive(value2 == CardLook.Text);
		((Component)cEq).gameObject.SetActive(value2 == CardLook.Pill);
		float num9 = ((value2 == CardLook.Pill) ? 19f : 23f) * num4;
		float num10 = ((value2 == CardLook.Pill) ? 14f : 17f) * num4;
		float num11 = 15f * num4;
		float num12 = num9 * 1.25f + (flag8 ? (num10 * 1.3f) : 0f) + (flag9 ? (num11 * 1.3f) : 0f) + (flag10 ? (10f * num4) : 0f);
		float num13 = value2 switch
		{
			CardLook.Pill => 6f * num4, 
			CardLook.Cover => 10f * num4, 
			_ => 0f, 
		};
		float num16;
		if (flag7)
		{
			float num14 = 92f * num4;
			float num15 = ((value3 == CardProgress.Ring) ? (8f * num4) : 0f);
			num16 = num14 + 2f * num15;
			At(cDisc, num15, num15, num14, num14);
			float num17 = num14 + 2f * num15;
			((Component)cRing).gameObject.SetActive(num15 > 0f);
			((Component)cRingBg).gameObject.SetActive(num15 > 0f);
			RectTransform val3 = cRing;
			Vector2 sizeDelta = (cRingBg.sizeDelta = new Vector2(num14 + 2f * num15, num14 + 2f * num15));
			val3.sizeDelta = sizeDelta;
			cRingImg.fillAmount = num7;
			((Graphic)cRingImg).color = A(val, flag4 ? 0.5f : 1f);
			cSpin.sizeDelta = new Vector2(num14, num14);
			((RectTransform)((Component)cDiscImg).transform).sizeDelta = new Vector2(num14, num14);
			cDiscImg.sprite = ((value2 == CardLook.Cd) ? sCd : sVinyl);
			float num18 = Mathf.Clamp(Plugin.CardCover.Value, 0.2f, 1f);
			cLabel.sizeDelta = new Vector2(num14 * num18, num14 * num18);
			cLabelArt.texture = Round(val2);
			float num19 = num14 * ((value2 == CardLook.Cd) ? 0.1f : 0.06f);
			cHole.sizeDelta = new Vector2(num19, num19);
			((Graphic)cHoleImg).color = ((value2 == CardLook.Cd) ? new Color(0.92f, 0.9f, 0.86f, (num18 > 0.95f) ? 0.85f : 1f) : new Color(0.05f, 0.05f, 0.05f, 1f));
			((Component)((Transform)cDisc).Find("Sheen")).GetComponent<RectTransform>().sizeDelta = new Vector2(num14, num14);
			((Component)((Transform)cDisc).Find("Sheen")).gameObject.SetActive(value2 == CardLook.Cd);
			if (!flag5 && !flag4)
			{
				cardSpinDeg -= dt * 60f * Plugin.CardSpin.Value;
			}
			((Transform)cSpin).localEulerAngles = new Vector3(0f, 0f, cardSpinDeg);
			bool flag11 = (value2 == CardLook.Vinyl && value3 != CardProgress.Ring) || value3 == CardProgress.Arm;
			((Component)cArm).gameObject.SetActive(flag11);
			if (flag11)
			{
				cArm.anchoredPosition = new Vector2(num14 * 0.46f, num14 * 0.52f);
				cArm.sizeDelta = new Vector2(16f * num4, num14 * 0.62f);
				float num20 = ((flag5 | flag4) ? 25f : (-20f * num7));
				((Transform)cArm).localEulerAngles = new Vector3(0f, 0f, Mathf.LerpAngle(((Transform)cArm).localEulerAngles.z, num20, Mathf.Clamp01(dt * 4f)));
			}
			num8 = num17 + 16f * num4;
		}
		else
		{
			switch (value2)
			{
			case CardLook.Cover:
			{
				float num22 = 76f * num4;
				num16 = num22 + 2f * num13;
				At(cSquare, num13, num13, num22, num22);
				cSquareArt.texture = val2;
				((Component)cSquare).GetComponent<Image>().pixelsPerUnitMultiplier = 24f / (9f * num4);
				num8 = num13 + num22 + 14f * num4;
				break;
			}
			case CardLook.Pill:
			{
				float num21 = 44f * num4;
				num16 = num21 + 2f * num13;
				At(cDot, num13, num13, num21, num21);
				cDotArt.texture = Round(val2);
				if (!flag5 && !flag4)
				{
					cardSpinDeg -= dt * 60f * Plugin.CardSpin.Value;
				}
				((Transform)cDot).localEulerAngles = new Vector3(0f, 0f, cardSpinDeg);
				num8 = num13 + num21 + 12f * num4;
				break;
			}
			default:
				num16 = num12;
				((Graphic)cNoteImg).color = val;
				At(cNote, 0f, 0f, Mathf.Max(2f, 3f * num4), num16);
				num8 = 14f * num4;
				break;
			}
		}
		float num23 = num12 + 2f * num13;
		if (num23 > num16)
		{
			float num24 = (num23 - num16) * 0.5f;
			RectTransform[] array = new RectTransform[3] { cDisc, cSquare, cDot };
			foreach (RectTransform val5 in array)
			{
				if (((Component)val5).gameObject.activeSelf)
				{
					val5.anchoredPosition -= new Vector2(0f, num24);
				}
			}
			num16 = num23;
		}
		float num25 = value2 switch
		{
			CardLook.Text => 360f, 
			CardLook.Pill => 240f, 
			_ => 300f, 
		} * value * Mathf.Lerp(0.78f, 1f, num3);
		if (unscaledTime >= cardTextAt)
		{
			cardTextAt = unscaledTime + 0.2f;
			string text = (flag5 ? T("（暂停）", "(paused) ") : "") + track.Name;
			if (text != cardTitleWas)
			{
				cardTitleWas = text;
				((TMP_Text)cTitle).text = text;
				cardTitleW = ((TMP_Text)cTitle).GetPreferredValues(text, 9999f, 100f).x;
				cardScrollT = 0f;
			}
			((TMP_Text)cArtist).text = (flag4 ? (T("加载中… ", "Loading… ") + Mathf.RoundToInt(player.LoadProgress * 100f) + "%") : (track.Artists + ((!flag3 && player.Following) ? ("  · " + SystemPlayer.AppName(player.FollowApp)) : ((!flag3 && player.CurrentUrl != null && player.CurrentUrl.Trial) ? T("  · 试听", "  · preview") : ""))));
			((TMP_Text)cTime).text = ((num5 > 0) ? (Clock(num6) + " / " + Clock(num5)) : "");
		}
		float num26 = (num16 - num12) * 0.5f;
		At(cTextBox, num8, 0f, num25, num16);
		cTitleView.anchoredPosition = new Vector2(0f, 0f - num26);
		cTitleView.sizeDelta = new Vector2(num25, num9 * 1.25f);
		((TMP_Text)cTitle).fontSize = num9;
		bool flag12 = Plugin.CardScroll.Value && cardTitleW > num25 + 2f;
		((TMP_Text)cTitle).overflowMode = flag12 ? TextOverflowModes.Overflow : TextOverflowModes.Ellipsis;
		float num27 = 0f;
		if (flag12)
		{
			cardScrollT += dt;
			float num28 = cardTitleW - num25 + 30f;
			float num29 = 2.5f;
			float num30 = num28 / 40f;
			float num31 = Mathf.Repeat(cardScrollT, num29 + num30 + num29);
			if (num31 < num29)
			{
				num27 = 0f;
			}
			else
			{
				num27 = ((num31 < num29 + num30) ? ((num31 - num29) * 40f) : num28);
			}
		}
		((TMP_Text)cTitle).rectTransform.sizeDelta = new Vector2(flag12 ? (cardTitleW + 4f) : num25, num9 * 1.7f);
		((TMP_Text)cTitle).rectTransform.anchoredPosition = new Vector2(0f - num27, 0f);
		num26 += num9 * 1.25f;
		((Component)cArtist).gameObject.SetActive(flag8);
		if (flag8)
		{
			((TMP_Text)cArtist).fontSize = num10;
			((TMP_Text)cArtist).rectTransform.anchoredPosition = new Vector2(0f, 0f - (num26 + num10 * 0.65f));
			((TMP_Text)cArtist).rectTransform.sizeDelta = new Vector2(num25, num10 * 1.7f);
			num26 += num10 * 1.3f;
		}
		((Component)cBar).gameObject.SetActive(flag10);
		if (flag10)
		{
			cBar.anchoredPosition = new Vector2(0f, 0f - (num26 + 5f * num4));
			cBar.sizeDelta = new Vector2(num25, Mathf.Max(2f, 4f * num4));
			cBarFill.anchorMax = new Vector2(num7, 1f);
			((Graphic)cBarFillImg).color = A(val, flag4 ? 0.5f : 1f);
			num26 += 10f * num4;
		}
		((Component)cTime).gameObject.SetActive(flag9);
		if (flag9)
		{
			((TMP_Text)cTime).fontSize = num11;
			((TMP_Text)cTime).rectTransform.anchoredPosition = new Vector2(0f, 0f - (num26 + num11 * 0.65f));
			((TMP_Text)cTime).rectTransform.sizeDelta = new Vector2(num25, num11 * 1.7f);
		}
		float num32 = num8 + num25;
		if (value2 == CardLook.Pill)
		{
			float num33 = 3f * num4;
			float num34 = 3f * num4;
			float num35 = 18f * num4;
			At(cEq, num32 + 10f * num4, (num16 - num35) * 0.5f, 4f * num33 + 3f * num34, num35);
			for (int j = 0; j < 4; j++)
			{
				float num36 = ((flag5 | flag4) ? 0.25f : (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(unscaledTime * (5f + (float)j * 1.3f) + (float)j * 1.7f)) * (0.6f + 0.4f * LyricText.Beat)));
				RectTransform rectTransform = ((Graphic)cEqBars[j]).rectTransform;
				rectTransform.anchoredPosition = new Vector2((float)j * (num33 + num34), 0f);
				rectTransform.sizeDelta = new Vector2(num33, num35 * num36);
				((Graphic)cEqBars[j]).color = val;
			}
			num32 += 10f * num4 + 4f * num33 + 3f * num34;
		}
		float num37 = num32 + ((value2 == CardLook.Cover || value2 == CardLook.Pill) ? (18f * num4) : 0f);
		float num38 = value2 switch
		{
			CardLook.Pill => Mathf.Max(0.55f, Plugin.CardPlate.Value), 
			CardLook.Cover => Mathf.Max(0.42f, Plugin.CardPlate.Value), 
			_ => Plugin.CardPlate.Value, 
		};
		((Component)cPlate).gameObject.SetActive(num38 > 0.01f);
		float pixelsPerUnitMultiplier = ((value2 == CardLook.Pill) ? (24f / Mathf.Max(1f, num16 * 0.5f)) : (24f / (14f * num4)));
		if (num38 > 0.01f)
		{
			float num39 = ((flag7 || value2 == CardLook.Text) ? (-10f * num4) : 0f);
			At(cPlate, num39, num39, num37 - 2f * num39, num16 - 2f * num39);
			((Graphic)cPlateImg).color = new Color(0.06f, 0.055f, 0.05f, num38);
			cPlateImg.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
		}
		bool flag13 = value2 == CardLook.Pill && value3 != CardProgress.None && value3 != CardProgress.Time;
		((Component)cPillFill).gameObject.SetActive(flag13);
		if (flag13)
		{
			At(cPillFill, 0f, 0f, Mathf.Max(num16, num37 * num7), num16);
			((Graphic)cPillFillImg).color = A(val, 0.28f * Mathf.Clamp01(num37 * num7 / num16));
			cPillFillImg.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
		}
		card.sizeDelta = new Vector2(num37, num16);
	}

	private static Color Hex(string h)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Color result = default;
		ColorUtility.TryParseHtmlString("#" + h, out result);
		return result;
	}

	private static Color A(Color c, float a)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		c.a = a;
		return c;
	}

	private static string T(string zh, string en)
	{
		return Plugin.T(zh, en);
	}

	private void Awake()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		GameObject val = new GameObject("AoenMusicPlayer UI", new Type[1] { typeof(RectTransform) });
		val.transform.SetParent(((Component)this).transform, false);
		Canvas val2 = val.AddComponent<Canvas>();
		val2.renderMode = (RenderMode)0;
		val2.sortingOrder = 191;
		CanvasScaler val3 = val.AddComponent<CanvasScaler>();
		val3.uiScaleMode = (CanvasScaler.ScaleMode)1;
		val3.referenceResolution = new Vector2(1920f, 1080f);
		val3.screenMatchMode = (CanvasScaler.ScreenMatchMode)0;
		val3.matchWidthOrHeight = 1f;
		val.AddComponent<GraphicRaycaster>();
		root = (RectTransform)val.transform;
		PeakWorld.OwnPanelCanvas = val2;
	}

	private bool Resolve()
	{
		if ((Object)(object)font == (Object)null)
		{
			TMP_FontAsset[] array = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
			foreach (TMP_FontAsset val in array)
			{
				if (((Object)val).name == "DarumaDropOne-Regular SDF")
				{
					font = val;
					break;
				}
			}
		}
		if ((Object)(object)font == (Object)null)
		{
			font = TMP_Settings.defaultFontAsset;
		}
		if ((Object)(object)buttonTemplate == (Object)null && (Object)(object)GUIManager.instance != (Object)null)
		{
			object obj;
			if (!(PauseMenuField != null))
			{
				obj = null;
			}
			else
			{
				object value = PauseMenuField.GetValue(GUIManager.instance);
				obj = ((value is GameObject) ? value : null);
			}
			GameObject val2 = (GameObject)obj;
			Transform val3 = (((Object)(object)val2 != (Object)null) ? FindDeep(val2.transform, "UI_MainMenuButton_Resume") : null);
			if ((Object)(object)val3 != (Object)null)
			{
				buttonTemplate = ((Component)val3).gameObject;
			}
		}
		if ((Object)(object)buttonTemplate == (Object)null && (Object)(object)bannerSprite == (Object)null)
		{
			Sprite[] array2 = Resources.FindObjectsOfTypeAll<Sprite>();
			foreach (Sprite val4 in array2)
			{
				if (((Object)val4).name == "UI_Banner")
				{
					bannerSprite = val4;
					break;
				}
			}
		}
		return (Object)(object)font != (Object)null;
	}

	private static Transform FindDeep(Transform t, string name)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (((Object)t).name == name)
		{
			return t;
		}
		foreach (Transform item in t)
		{
			Transform val = FindDeep(item, name);
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
		}
		return null;
	}

	private static RectTransform Node(Transform parent, string name)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		GameObject val = new GameObject(name, new Type[1] { typeof(RectTransform) });
		val.transform.SetParent(parent, false);
		return (RectTransform)val.transform;
	}

	private static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 anchorMin = (rt.anchorMax = anchor);
		rt.anchorMin = anchorMin;
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = pos;
		rt.sizeDelta = size;
	}

	private static void Stretch(RectTransform rt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		Vector2 offsetMin = (rt.offsetMax = Vector2.zero);
		rt.offsetMin = offsetMin;
	}

	private TextMeshProUGUI Text(Transform parent, string text, float size, Color color, TextAlignmentOptions align, Vector2 anchor, Vector2 pos, Vector2 box)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, "Text");
		TextMeshProUGUI val2 = ((Component)val).gameObject.AddComponent<TextMeshProUGUI>();
		((TMP_Text)val2).font = font;
		((TMP_Text)val2).fontSize = size;
		((Graphic)val2).color = color;
		((TMP_Text)val2).alignment = align;
		((TMP_Text)val2).richText = true;
		((TMP_Text)val2).textWrappingMode = (TextWrappingModes)0;
		((TMP_Text)val2).overflowMode = (TextOverflowModes)1;
		((Graphic)val2).raycastTarget = false;
		((TMP_Text)val2).text = text;
		box.y = Mathf.Max(box.y, size * 1.7f);
		Place(val, anchor, pos, box);
		return val2;
	}

	private static TextMeshProUGUI Fit(TextMeshProUGUI t, float min)
	{
		((TMP_Text)t).enableAutoSizing = true;
		((TMP_Text)t).fontSizeMax = ((TMP_Text)t).fontSize;
		((TMP_Text)t).fontSizeMin = min;
		return t;
	}

	private Image Box(Transform parent, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, "Box");
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		((Graphic)val2).color = color;
		((Graphic)val2).raycastTarget = false;
		Place(val, anchor, pos, size);
		return val2;
	}

	private Button Banner(Transform parent, string text, Color fill, Color border, Vector2 anchor, Vector2 pos, Vector2 size, float fontSize, UnityAction onClick)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		GameObject val;
		TextMeshProUGUI val4;
		if ((Object)(object)buttonTemplate != (Object)null)
		{
			val = Object.Instantiate<GameObject>(buttonTemplate, parent, false);
			((Object)val).name = "Banner";
			val.SetActive(true);
			Component[] componentsInChildren = val.GetComponentsInChildren<Component>(true);
			foreach (Component val2 in componentsInChildren)
			{
				if ((Object)(object)val2 != (Object)null && ((object)val2).GetType().Name == "LocalizedText")
				{
					Object.DestroyImmediate((Object)(object)val2);
				}
			}
			StretchChildren((RectTransform)val.transform);
			Image[] componentsInChildren2 = val.GetComponentsInChildren<Image>(true);
			foreach (Image val3 in componentsInChildren2)
			{
				if (((Object)val3).name == "Panel")
				{
					((Graphic)val3).color = fill;
				}
				else if (((Object)val3).name == "Border")
				{
					((Graphic)val3).color = border;
				}
				else if (((Object)val3).name == "Glow")
				{
					Color color = ((Graphic)val3).color;
					color.a = 0f;
					((Graphic)val3).color = color;
				}
			}
			val4 = val.GetComponentInChildren<TextMeshProUGUI>(true);
		}
		else
		{
			val = ((Component)Node(parent, "Banner")).gameObject;
			Image val5 = val.AddComponent<Image>();
			val5.sprite = bannerSprite;
			val5.type = (Image.Type)1;
			((Graphic)val5).color = fill;
			((Selectable)val.AddComponent<Button>()).targetGraphic = (Graphic)(object)val5;
			val4 = Text(val.transform, "", fontSize, White, (TextAlignmentOptions)4098, new Vector2(0.5f, 0.5f), Vector2.zero, size);
			Stretch((RectTransform)((TMP_Text)val4).transform);
		}
		Place((RectTransform)val.transform, anchor, pos, size);
		((TMP_Text)val4).text = text;
		((TMP_Text)val4).font = font;
		((TMP_Text)val4).fontSize = fontSize;
		((TMP_Text)val4).enableAutoSizing = false;
		((Graphic)val4).color = White;
		((TMP_Text)val4).textWrappingMode = (TextWrappingModes)0;
		((TMP_Text)val4).overflowMode = (TextOverflowModes)0;
		Button component = val.GetComponent<Button>();
		component.onClick = new Button.ButtonClickedEvent();
		((UnityEvent)component.onClick).AddListener(onClick);
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)component).navigation = navigation;
		labels[component] = text;
		labelTexts[component] = val4;
		return component;
	}

	private void KeepLabels()
	{
		foreach (KeyValuePair<Button, string> label in labels)
		{
			if (!((Object)(object)label.Key == (Object)null) && ((Component)label.Key).gameObject.activeInHierarchy && labelTexts.TryGetValue(label.Key, out var value) && !((Object)(object)value == (Object)null) && ((TMP_Text)value).text != label.Value)
			{
				((TMP_Text)value).text = label.Value;
				if ((Object)(object)font != (Object)null)
				{
					((TMP_Text)value).font = font;
				}
			}
		}
	}

	private static void StretchChildren(RectTransform parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = parent.rect;
		if (rect.width <= 0f || rect.height <= 0f)
		{
			return;
		}
		foreach (Transform item in (Transform)parent)
		{
			RectTransform val2 = (RectTransform)((item is RectTransform) ? item : null);
			if (!((Object)(object)val2 == (Object)null))
			{
				Vector3[] array = new Vector3[4];
				val2.GetLocalCorners(array);
				Vector2 val3 = (Vector2)(((Transform)val2).localPosition) + (Vector2)(array[0]);
				Vector2 val4 = (Vector2)(((Transform)val2).localPosition) + (Vector2)(array[2]);
				Vector2 val5 = new Vector2((val3.x - rect.xMin) / rect.width, (val3.y - rect.yMin) / rect.height);
				Vector2 val6 = new Vector2((val4.x - rect.xMin) / rect.width, (val4.y - rect.yMin) / rect.height);
				if (((Object)val2).name == "Border")
				{
					float num = val4.y - val3.y;
					float num2 = (val5.y + val6.y) / 2f;
					val2.anchorMin = new Vector2(val5.x, num2);
					val2.anchorMax = new Vector2(val6.x, num2);
					val2.offsetMin = new Vector2(0f, (0f - num) / 2f);
					val2.offsetMax = new Vector2(0f, num / 2f);
				}
				else
				{
					val2.anchorMin = val5;
					val2.anchorMax = val6;
					Vector2 offsetMin = (val2.offsetMax = Vector2.zero);
					val2.offsetMin = offsetMin;
				}
			}
		}
	}

	private void SetBannerText(Button b, string text)
	{
		labels[b] = text;
		if (labelTexts.TryGetValue(b, out var value) && (Object)(object)value != (Object)null && ((TMP_Text)value).text != text)
		{
			((TMP_Text)value).text = text;
		}
	}

	private static void SetBannerColor(Button b, Color fill, Color border)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Image component = ((Component)b).GetComponent<Image>();
		if ((Object)(object)component != (Object)null && (Object)(object)((Component)b).transform.Find("Panel") == (Object)null)
		{
			((Graphic)component).color = fill;
			return;
		}
		Image[] componentsInChildren = ((Component)b).GetComponentsInChildren<Image>(true);
		foreach (Image val in componentsInChildren)
		{
			if (((Object)val).name == "Panel")
			{
				((Graphic)val).color = fill;
			}
			else if (((Object)val).name == "Border")
			{
				((Graphic)val).color = border;
			}
		}
	}

	private static void Clear(Transform t)
	{
		for (int num = t.childCount - 1; num >= 0; num--)
		{
			Object.Destroy((Object)(object)((Component)t.GetChild(num)).gameObject);
		}
	}

	private DragBar Bar(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, float thickness, out Image fill, out RectTransform knob)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, "Bar");
		Place(val, anchor, pos, size);
		((Graphic)((Component)val).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.004f);
		RectTransform val2 = Node((Transform)(object)val, "Track");
		val2.anchorMin = new Vector2(0f, 0.5f);
		val2.anchorMax = new Vector2(1f, 0.5f);
		val2.anchoredPosition = Vector2.zero;
		val2.sizeDelta = new Vector2(0f, thickness);
		Image val3 = ((Component)val2).gameObject.AddComponent<Image>();
		((Graphic)val3).color = A(Cream, 0.2f);
		((Graphic)val3).raycastTarget = false;
		RectTransform val4 = Node((Transform)(object)val2, "Fill");
		val4.anchorMin = Vector2.zero;
		val4.anchorMax = new Vector2(0f, 1f);
		Vector2 offsetMin = (val4.offsetMax = Vector2.zero);
		val4.offsetMin = offsetMin;
		fill = ((Component)val4).gameObject.AddComponent<Image>();
		((Graphic)fill).color = Gold;
		((Graphic)fill).raycastTarget = false;
		knob = Node((Transform)(object)val, "Knob");
		RectTransform obj = knob;
		offsetMin = (knob.anchorMax = new Vector2(0f, 0.5f));
		obj.anchorMin = offsetMin;
		knob.sizeDelta = new Vector2(6f, thickness + 12f);
		Image val6 = ((Component)knob).gameObject.AddComponent<Image>();
		((Graphic)val6).color = White;
		((Graphic)val6).raycastTarget = false;
		return ((Component)val).gameObject.AddComponent<DragBar>();
	}

	private static void SetBar(Image fill, RectTransform knob, float v)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		v = Mathf.Clamp01(v);
		((Graphic)fill).rectTransform.anchorMax = new Vector2(v, 1f);
		Vector2 anchorMin = (knob.anchorMax = new Vector2(v, 0.5f));
		knob.anchorMin = anchorMin;
		knob.anchoredPosition = Vector2.zero;
	}

	private void Build()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected Obj, but got Unknown
		panel = Node((Transform)(object)root, "Panel");
		Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1280f, 800f));
		group = ((Component)panel).gameObject.AddComponent<CanvasGroup>();
		group.alpha = 0f;
		Image val = ((Component)panel).gameObject.AddComponent<Image>();
		((Graphic)val).color = new Color(0.075f, 0.069f, 0.058f, 0.975f);
		MakeShapes();
		val.sprite = sRound;
		val.type = (Image.Type)1;
		val.pixelsPerUnitMultiplier = 3f;
		BuildSide();
		Box((Transform)(object)panel, Line, new Vector2(0f, 1f), new Vector2(756f, -84f), new Vector2(1048f, 1f));
		heading = Text((Transform)(object)panel, "", 30f, Cream, (TextAlignmentOptions)4097, new Vector2(0f, 1f), new Vector2(622f, -42f), new Vector2(720f, 50f));
		backButton = Pill((Transform)(object)panel, "‹ " + T("返回", "Back"), 256f, 22f, 92f, 40f, on: false, () =>
		{
			SetTab(tab);
		}, 16f);
		input = MakeInput((Transform)(object)panel, new Vector2(0f, 1f), new Vector2(546f, -42f), new Vector2(580f, 52f));
		((UnityEvent<string>)(object)input.onSubmit).AddListener((UnityAction<string>)((string _) =>
		{
			if (asking != null)
			{
				Answer();
			}
			else if (tab == 0)
			{
				DoSearch();
			}
			dropSelection = true;
		}));
		((UnityEvent<string>)(object)input.onValueChanged).AddListener((UnityAction<string>)OnInputChanged);
		headRight = Cell((Transform)(object)panel, "HeadRight", 232f, 0f, 1024f, 84f);
		chipRow = Cell((Transform)(object)panel, "Chips", 824f, 22f, 432f, 40f);
		for (int num = 0; num < 4; num++)
		{
			string id = ChipIds[num];
			chipBtn[num] = Pill((Transform)(object)chipRow, (num == 0) ? T("全部", "All") : Sources.Name(id, Chinese), (float)num * 108f, 0f, 100f, 40f, on: false, () =>
			{
				SetMusicSource(id);
			}, 16f);
		}
		listView = Node((Transform)(object)panel, "List");
		RectTransform val2 = listView;
		Vector2 anchorMin = (listView.anchorMax = new Vector2(0f, 1f));
		val2.anchorMin = anchorMin;
		listView.pivot = new Vector2(0f, 1f);
		listView.anchoredPosition = new Vector2(256f, -98f);
		listView.sizeDelta = new Vector2(1000f, 580f);
		((Graphic)((Component)listView).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.001f);
		((Component)listView).gameObject.AddComponent<RectMask2D>();
		listContent = Node((Transform)(object)listView, "Content");
		listContent.anchorMin = new Vector2(0f, 1f);
		listContent.anchorMax = new Vector2(1f, 1f);
		listContent.pivot = new Vector2(0.5f, 1f);
		listContent.anchoredPosition = Vector2.zero;
		listContent.sizeDelta = new Vector2(0f, 0f);
		listScroll = ((Component)listView).gameObject.AddComponent<ScrollRect>();
		listScroll.horizontal = false;
		listScroll.vertical = true;
		listScroll.movementType = (ScrollRect.MovementType)2;
		listScroll.scrollSensitivity = 50f;
		listScroll.viewport = listView;
		listScroll.content = listContent;
		status = Text((Transform)(object)panel, "", 22f, Faded, (TextAlignmentOptions)514, new Vector2(0f, 1f), new Vector2(756f, -386f), new Vector2(928f, 60f));
		BuildNow();
		BuildFooter();
		BuildLogin();
		BuildToast();
		built = true;
		SetTab(5);
		RefreshHeader();
	}

	private TMP_InputField MakeInput(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, "Input");
		Place(val, anchor, pos, size);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		((Graphic)val2).color = A(Cream, 0.12f);
		RectTransform val3 = Node((Transform)(object)val, "Text Area");
		Stretch(val3);
		val3.offsetMin = new Vector2(16f, 4f);
		val3.offsetMax = new Vector2(-16f, -4f);
		((Component)val3).gameObject.AddComponent<RectMask2D>();
		TextMeshProUGUI val4 = Text((Transform)(object)val3, T("歌名 / 歌手…  回车搜索", "Song or artist…  Enter to search"), 24f, Faded, (TextAlignmentOptions)4097, new Vector2(0.5f, 0.5f), Vector2.zero, size);
		Stretch((RectTransform)((TMP_Text)val4).transform);
		((TMP_Text)val4).fontStyle = (FontStyles)2;
		TextMeshProUGUI val5 = Text((Transform)(object)val3, "", 24f, White, (TextAlignmentOptions)4097, new Vector2(0.5f, 0.5f), Vector2.zero, size);
		Stretch((RectTransform)((TMP_Text)val5).transform);
		((TMP_Text)val5).overflowMode = (TextOverflowModes)0;
		((Graphic)val5).raycastTarget = true;
		TMP_InputField val6 = ((Component)val).gameObject.AddComponent<TMP_InputField>();
		val6.textViewport = val3;
		val6.textComponent = (TMP_Text)(object)val5;
		val6.placeholder = (Graphic)(object)val4;
		val6.fontAsset = font;
		val6.pointSize = 24f;
		val6.caretColor = Gold;
		val6.customCaretColor = true;
		val6.selectionColor = new Color(0.95f, 0.75f, 0f, 0.35f);
		val6.lineType = (TMP_InputField.LineType)0;
		((Selectable)val6).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val6).navigation = navigation;
		return val6;
	}

	private void EditStyle(Action<StyleProfile> change)
	{
		StyleProfile obj = Plugin.Instance.EditableStyle(out var copiedAs);
		change(obj);
		Plugin.Instance.StyleChanged();
		if (copiedAs != null)
		{
			Toast(T("内置风格不能改，已另存为「", "Built-in styles stay as they are: saved as \"") + copiedAs + T("」", "\""));
		}
	}

	internal void CopyShareCode()
	{
		GUIUtility.systemCopyBuffer = Plugin.Instance.CurrentStyle().ToCode();
		Toast(T("分享码已复制", "Share code copied"));
	}

	internal StyleProfile PasteStyle()
	{
		if (!StyleCode.TryParse(GUIUtility.systemCopyBuffer, out var profile, out var _, out var unknown, out var bad, out var version))
		{
			Toast(T("剪贴板里没有风格分享码（要有 IMStyle: 开头的那一段）", "No style share code on the clipboard"));
			return null;
		}
		Plugin.Instance.Styles.Add(profile);
		Plugin.Instance.SelectStyle(profile.Name);
		string text = "";
		if (unknown.Count > 0 || version > 2)
		{
			text = text + T("；来自更新的版本，有 ", "; from a newer version: ") + unknown.Count + T(" 项你的版本还不认识，已跳过（更新 mod 后再导入就完整了）", " settings skipped (update the mod for all of it)");
		}
		if (bad.Count > 0)
		{
			text = text + T("；有 ", "; ") + bad.Count + T(" 项的取值读不懂，用了默认值", " values unreadable, defaults used");
		}
		Toast(T("已导入：", "Imported: ") + profile.Name + text);
		return profile;
	}

	private void StepStyle(int dir)
	{
		List<string> list = Plugin.Instance.StyleIds();
		int num = list.IndexOf(Plugin.Instance.CurrentStyleId());
		Plugin.Instance.SelectStyle(list[((num + dir) % list.Count + list.Count) % list.Count]);
	}

	private void AddStyleRows()
	{
		Plugin instance = Plugin.Instance;
		string id = instance.CurrentStyleId();
		StylePreset stylePreset = StylePresets.Find(id);
		StyleProfile cur = instance.CurrentStyle();
		AddHeader(T("歌词风格", "Lyric style"));
		settings.Add(new Setting
		{
			Name = T("当前风格", "Style"),
			Hint = ((stylePreset != null) ? (T(stylePreset.HintZh, stylePreset.HintEn) + T("（左键下一个，右键上一个）", " (click: next, right-click: back)")) : T("你自己的风格，改动立即保存（左键下一个，右键上一个）", "Your own style; changes are kept at once (click: next, right-click: back)")),
			State = () => Yel(Plugin.StyleName(Plugin.Instance.CurrentStyleId())),
			Click = () =>
			{
				StepStyle(1);
			},
			Right = () =>
			{
				StepStyle(-1);
			}
		});
		settings.Add(new Setting
		{
			Name = T("另存为我的风格", "Save as my style"),
			Hint = T("复制一份当前风格并切过去，之后随意改", "Copy this style and switch to the copy"),
			State = () => Yel(T("复制", "copy")),
			Click = () =>
			{
				StyleProfile styleProfile = Plugin.Instance.CopyStyle(Plugin.StyleName(Plugin.Instance.CurrentStyleId()));
				Toast(T("已另存为「", "Saved as \"") + styleProfile.Name + T("」", "\""));
			}
		});
		if (stylePreset == null)
		{
			settings.Add(new Setting
			{
				Name = T("改名", "Rename"),
				Hint = T("输入新名字，回车确认，Esc 取消", "Type a new name, Enter to keep it, Esc to cancel"),
				State = () => Yel(T("改名", "rename")),
				Click = () =>
				{
					Ask(T("这个风格的新名字", "A new name for this style"), cur.Name, (string text3) =>
					{
						if (StyleCode.CleanText(text3, 24).Length != 0)
						{
							Plugin.Instance.Styles.Rename(cur, text3);
							Plugin.Instance.SelectStyle(cur.Name);
						}
					});
				}
			});
		}
		settings.Add(new Setting
		{
			Name = T("复制分享码", "Copy share code"),
			Hint = T("一行文字，发给别人；对方点「粘贴导入」就得到同样的风格", "One line of text: whoever pastes it gets the same style"),
			State = () => Yel(T("复制", "copy")),
			Click = CopyShareCode
		});
		settings.Add(new Setting
		{
			Name = T("粘贴导入", "Paste a style"),
			Hint = T("读剪贴板里的分享码（连同聊天内容一起复制也行），存成你的风格并切过去", "Reads a share code from the clipboard (chat text around it is fine) and switches to it"),
			State = () => Yel(T("粘贴", "paste")),
			Click = () =>
			{
				PasteStyle();
			}
		});
		if (stylePreset == null)
		{
			settings.Add(new Setting
			{
				Name = T("删除这个风格", "Delete this style"),
				Hint = T("点两次确认，删后回到默认风格", "Click twice; the default style is used after"),
				State = () => (!(deleteArmed == id) || !(UnityEngine.Time.unscaledTime < deleteArmedUntil)) ? Yel(T("删除", "delete")) : ("<color=#FF7A5C>" + T("再点一次删除", "click again") + "</color>"),
				Click = () =>
				{
					if (deleteArmed != id || UnityEngine.Time.unscaledTime >= deleteArmedUntil)
					{
						deleteArmed = id;
						deleteArmedUntil = UnityEngine.Time.unscaledTime + 4f;
					}
					else
					{
						deleteArmed = null;
						Plugin.Instance.Styles.Remove(cur);
						Plugin.Instance.SelectStyle("@default");
						Toast(T("已删除：", "Deleted: ") + cur.Name);
					}
				}
			});
		}
		string text = null;
		StyleField[] all = StyleFields.All;
		foreach (StyleField styleField in all)
		{
			if (!styleField.Shown(cur))
			{
				continue;
			}
			string text2 = (Chinese ? styleField.GroupZh : styleField.GroupEn);
			if (text2 != text)
			{
				text = text2;
				AddHeader(T("风格 · ", "Style · ") + text2);
			}
			StyleField f = styleField;
			Setting setting = new Setting
			{
				Name = (Chinese ? f.NameZh : f.NameEn),
				Hint = (Chinese ? f.HintZh : f.HintEn),
				State = () => Yel(f.Show(Plugin.Instance.CurrentStyle(), Chinese))
			};
			if (f.Hex)
			{
				setting.Click = () =>
				{
					Ask(Chinese ? (f.NameZh + "：六位色号") : (f.NameEn + ": six hex digits"), (string)f.Get(cur), (string s) =>
					{
						string hex = StyleCode.CleanHex(s);
						if (hex == null)
						{
							Toast(T("色号要六位十六进制，例如 FFD27A", "Six hex digits, e.g. FFD27A"));
						}
						else
						{
							EditStyle((StyleProfile p) =>
							{
								f.Set(p, hex);
							});
						}
					});
				};
			}
			else if (f.File)
			{
				Action<int> pick = (int dir) =>
				{
					List<string> list = Plugin.OwnFontFiles();
					if (list.Count == 0)
					{
						Toast(T("fonts 文件夹里还没有字体：", "No fonts in ") + Plugin.FontsDir);
					}
					else
					{
						int num2 = list.IndexOf((string)f.Get(cur));
						string next = list[(num2 >= 0) ? (((num2 + dir) % list.Count + list.Count) % list.Count) : ((dir <= 0) ? (list.Count - 1) : 0)];
						EditStyle((StyleProfile p) =>
						{
							f.Set(p, next);
						});
					}
				};
				setting.Click = () =>
				{
					pick(1);
				};
				setting.Right = () =>
				{
					pick(-1);
				};
			}
			else
			{
				setting.Click = () =>
				{
					EditStyle((StyleProfile p) =>
					{
						f.Nudge(p, 1);
					});
				};
				setting.Right = () =>
				{
					EditStyle((StyleProfile p) =>
					{
						f.Nudge(p, -1);
					});
				};
			}
			settings.Add(setting);
		}
	}

	private void Ask(string prompt, string initial, Action<string> done)
	{
		if (asking == null)
		{
			searchWas = input.text;
			Graphic placeholder = input.placeholder;
			TMP_Text val = (TMP_Text)(object)((placeholder is TMP_Text) ? placeholder : null);
			placeholderWas = ((val != null) ? val.text : "");
		}
		asking = done;
		Graphic placeholder2 = input.placeholder;
		TMP_Text val2 = (TMP_Text)(object)((placeholder2 is TMP_Text) ? placeholder2 : null);
		if (val2 != null)
		{
			val2.text = prompt;
		}
		input.text = initial ?? "";
		((Component)input).gameObject.SetActive(true);
		((Component)heading).gameObject.SetActive(false);
		if ((Object)(object)lookBar != (Object)null)
		{
			((Component)lookBar).gameObject.SetActive(false);
		}
		input.ActivateInputField();
	}

	private void EndAsk()
	{
		if (asking != null)
		{
			asking = null;
			input.text = searchWas;
			Graphic placeholder = input.placeholder;
			TMP_Text val = (TMP_Text)(object)((placeholder is TMP_Text) ? placeholder : null);
			if (val != null)
			{
				val.text = placeholderWas;
			}
			if (input.isFocused)
			{
				input.DeactivateInputField(false);
			}
			((Component)input).gameObject.SetActive(tab == 0 && !Listening);
			((Component)heading).gameObject.SetActive((tab != 0 || Listening) && tab != 4);
			if ((Object)(object)lookBar != (Object)null)
			{
				((Component)lookBar).gameObject.SetActive(tab == 4);
			}
		}
	}

	private void Answer()
	{
		Action<string> action = asking;
		string text = input.text;
		EndAsk();
		action(text);
		if (tab == 4)
		{
			ShowSettings(keepScroll: true);
		}
		else if (Listening && listenShown)
		{
			ShowListen(keepScroll: true);
		}
	}

	private static string Secs(long ms)
	{
		return ((ms >= 0) ? "+" : "") + ((float)ms / 1000f).ToString("0.0#") + T(" 秒", " s");
	}

	internal static bool ParseSecs(string text, out long ms)
	{
		ms = 0L;
		if (!float.TryParse((text ?? "").Trim().Replace("＋", "+").Replace("－", "-")
			.Replace("—", "-")
			.Replace("。", ".")
			.Replace("，", ".")
			.Replace(",", ".")
			.Replace("秒", "")
			.Replace("s", "")
			.Replace("S", "")
			.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result))
		{
			return false;
		}
		ms = (long)Mathf.Round(Mathf.Clamp(result, -5f, 5f) * 1000f);
		return true;
	}

	private void AskAllOffset()
	{
		Ask(T("所有播放器的歌词提前多少秒（负数=延后，例如 0.5 或 -0.3），回车确定", "Seconds earlier for every app (negative = later, e.g. 0.5 or -0.3), Enter to set"), Plugin.FollowOffset.Value.ToString("0.0#", CultureInfo.InvariantCulture), (string text) =>
		{
			if (!ParseSecs(text, out var ms))
			{
				Toast(T("没看懂，填一个秒数，例如 0.5 或 -0.3", "Type seconds, e.g. 0.5 or -0.3"));
			}
			else
			{
				Plugin.FollowOffset.Value = (float)ms / 1000f;
				Toast(T("所有播放器：歌词", "All apps: lyrics ") + Secs(ms));
			}
		});
	}

	private void AskAppOffset(string app)
	{
		long num = Plugin.AppOffsetOf(app);
		Ask(app + T(" 的歌词提前多少秒（负数=延后，默认 ", ": seconds earlier (negative = later, default ") + Secs(Plugin.DefaultAppOffset(app)) + T("），回车确定", "), Enter to set"), ((float)num / 1000f).ToString("0.0#", CultureInfo.InvariantCulture), (string text) =>
		{
			if (!ParseSecs(text, out var ms))
			{
				Toast(T("没看懂，填一个秒数，例如 1 或 -0.3", "Type seconds, e.g. 1 or -0.3"));
			}
			else
			{
				Plugin.SetAppOffset(app, ms);
				Toast(app + T("：歌词", ": lyrics ") + Secs(ms));
			}
		});
	}

	private void BuildFooter()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected Obj, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Cell((Transform)(object)panel, "Footer", 232f, 688f, 1048f, 112f);
		((Graphic)((Component)val).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.22f);
		Box((Transform)(object)val, Line, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1048f, 1f));
		RectTransform val2 = Cell((Transform)(object)val, "Cover", 26f, 18f, 76f, 76f);
		npCover = ((Component)val2).gameObject.AddComponent<RawImage>();
		((Graphic)npCover).color = new Color(1f, 1f, 1f, 0.12f);
		((Graphic)npCover).raycastTarget = false;
		npTitle = Label((Transform)(object)val, "", 118f, 18f, 280f, 22f, White, (TextAlignmentOptions)4097);
		npArtist = Label((Transform)(object)val, "", 118f, 48f, 280f, 14f, Faded, (TextAlignmentOptions)4097);
		npMsg = Label((Transform)(object)val, "", 118f, 70f, 280f, 13f, Gold, (TextAlignmentOptions)4097);
		MusicPlayer mp = Plugin.Instance.Player;
		float num = 640f;
		repeatBtn = IconBtn((Transform)(object)val, "repeat", num - 124f, 12f, 42f, Cream, ModeMenu);
		prevBtn = IconBtn((Transform)(object)val, "prev", num - 74f, 12f, 42f, Cream, () =>
		{
			mp.Previous();
		});
		playBtn = IconBtn((Transform)(object)val, "play", num - 27f, 6f, 54f, Hex("2A261F"), PlayOrStart, Hex("F4E9D0"), 0.42f);
		nextBtn = IconBtn((Transform)(object)val, "next", num + 32f, 12f, 42f, Cream, () =>
		{
			mp.Next();
		});
		listenBtn = Pill((Transform)(object)val, T("听队友歌", "Teammate"), num + 78f, 20f, 108f, 30f, on: false, () =>
		{
			if (mp.Following && Plugin.IsTeammateApp(mp.FollowApp))
			{
				Plugin.Instance.Party.ExitTeammateListen(mp);
			}
			else
			{
				List<PartyMusic.TeammateOption> options = Plugin.Instance.Party.Options();
				if (options.Count == 0)
				{
					Toast(T("没有可以听的队友", "No teammates to listen to"), null, null);
				}
				else if (options.Count == 1)
				{
					if (options[0].HasSong)
					{
						Plugin.Instance.Party.ListenToActor(mp, options[0].Actor);
					}
					else
					{
						Toast(T("这个队友没有在放歌", "That teammate is not playing anything"), null, null);
					}
				}
				else
				{
					TeammateMenu(options);
				}
			}
			RefreshHeader();
			if (tab == 5)
			{
				ShowNow();
			}
		}, 13f);
		npTime = Label((Transform)(object)val, "0:00", num - 290f, 70f, 54f, 13f, Faded, (TextAlignmentOptions)4100);
		seekBar = Bar((Transform)(object)val, new Vector2(0f, 1f), new Vector2(num, -82f), new Vector2(460f, 24f), 4f, out npFill, out npKnob);
		seekBar.Released = (float v) =>
		{
			if (mp.DurationMs > 0)
			{
				mp.Seek((long)(v * (float)mp.DurationMs));
			}
		};
		npDur = Label((Transform)(object)val, "0:00", num + 236f, 70f, 54f, 13f, Faded, (TextAlignmentOptions)4097);
		Color cream = Cream;
		UnityAction val3 = _003C_003Ec._003C_003E9__209_3;
		if (val3 == null)
		{
			UnityAction val4 = () =>
			{
				SetVolume((Plugin.Volume.Value > 0f) ? 0f : 0.7f);
			};
			_003C_003Ec._003C_003E9__209_3 = val4;
			val3 = val4;
		}
		volBtn = IconBtn((Transform)(object)val, "vol", 826f, 34f, 40f, cream, val3);
		volBar = Bar((Transform)(object)val, new Vector2(0f, 1f), new Vector2(928f, -54f), new Vector2(110f, 24f), 4f, out volFill, out volKnob);
		volBar.Changed = (float v) =>
		{
			SetVolume(v);
		};
		volLabel = Label((Transform)(object)val, "", 988f, 42f, 50f, 13f, Faded, (TextAlignmentOptions)4097);
	}

	private void ModeMenu()
	{
		string[] names = new string[4]
		{
			T("列表循环", "Repeat all"),
			T("单曲循环", "Repeat one"),
			T("随机播放", "Shuffle"),
			T("顺序播放", "In order")
		};
		ShowPop(748f, 682f, 220f, up: true, (RectTransform r) =>
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			float num = 6f;
			for (int i = 0; i < 4; i++)
			{
				int k = i;
				num = PopItem(r, num, ModeIcons[i], names[i], (Plugin.Repeat.Value == (RepeatMode)i) ? "✓" : "", Plugin.Repeat.Value == (RepeatMode)i, () =>
				{
					Plugin.Repeat.Value = (RepeatMode)k;
					Toast(names[k]);
				});
			}
			return num + 6f;
		});
	}

	private void PlayOrStart()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (player.State == PlayState.Playing || player.State == PlayState.Paused)
		{
			player.TogglePause();
		}
		else if (player.Queue.Count > 0)
		{
			player.PlayIndex(Mathf.Max(0, player.Index));
		}
		else if (shown.Count > 0)
		{
			player.PlayList(new List<Track>(shown), 0);
		}
	}

	private static void SetVolume(float v)
	{
		v = Mathf.Round(Mathf.Clamp01(v) * 20f) / 20f;
		if (!Mathf.Approximately(v, Plugin.Volume.Value))
		{
			Plugin.Volume.Value = v;
		}
	}

	private void BuildLogin()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected Obj, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		loginBox = Node((Transform)(object)panel, "Login");
		Stretch(loginBox);
		((Graphic)((Component)loginBox).gameObject.AddComponent<Image>()).color = new Color(0.07f, 0.065f, 0.055f, 1f);
		loginTitle = Text((Transform)(object)loginBox, T("用网易云音乐 App 扫码登录", "Scan with the NetEase Cloud Music app"), 32f, Cream, (TextAlignmentOptions)514, new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(900f, 56f));
		RectTransform val = Node((Transform)(object)loginBox, "QR");
		Place(val, new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(380f, 380f));
		qrImage = ((Component)val).gameObject.AddComponent<RawImage>();
		for (int i = 0; i < 3; i++)
		{
			string id = Sources.Ids[i];
			loginTabs[i] = Banner((Transform)(object)loginBox, Sources.Name(id, Chinese), GreyP, GreyB, new Vector2(0.5f, 1f), new Vector2((float)(i - 1) * 140f, -150f), new Vector2(130f, 46f), 20f, () =>
			{
				StartLogin(id);
			});
		}
		loginGain = Text((Transform)(object)loginBox, "", 18f, Cream, (TextAlignmentOptions)257, new Vector2(0.5f, 0.5f), new Vector2(390f, 10f), new Vector2(320f, 260f));
		((TMP_Text)loginGain).textWrappingMode = (TextWrappingModes)1;
		((TMP_Text)loginGain).lineSpacing = 18f;
		loginStatus = Text((Transform)(object)loginBox, "", 24f, Faded, (TextAlignmentOptions)514, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(900f, 42f));
		Banner((Transform)(object)loginBox, T("换一个码", "New code"), BlueP, BlueB, new Vector2(0.5f, 0f), new Vector2(-110f, 80f), new Vector2(190f, 52f), 22f, () =>
		{
			StartLogin(loginSource);
		});
		Banner((Transform)(object)loginBox, T("关闭", "Close"), GreyP, GreyB, new Vector2(0.5f, 0f), new Vector2(110f, 80f), new Vector2(190f, 52f), 22f, CloseLogin);
		((Component)loginBox).gameObject.SetActive(false);
	}

	private void CloseLogin()
	{
		polling = false;
		((Component)loginBox).gameObject.SetActive(false);
	}

	internal void Toggle()
	{
		Show(!Open);
	}

	internal bool Show(bool open)
	{
		if (open && !built)
		{
			if (!Resolve())
			{
				return false;
			}
			Build();
		}
		bool open2 = Open;
		Open = open && built;
		if (Open && !open2)
		{
			Probe.Event("panel");
		}
		if (built)
		{
			if (Open)
			{
				((Component)panel).gameObject.SetActive(true);
			}
			group.blocksRaycasts = Open;
			if (Open && !open2)
			{
				lastCurrentId = null;
				if (tab == 3)
				{
					SetTab(3);
				}
				if (tab == 0 && shownSearch == null && Plugin.Instance.Player.Current == null)
				{
					focusFrame = UnityEngine.Time.frameCount + 2;
				}
			}
			if (!Open)
			{
				EndAsk();
				focusFrame = 0;
				if (input.isFocused)
				{
					input.DeactivateInputField(false);
				}
			}
		}
		PanelInputPatch.Apply();
		return Open;
	}

	internal void SetTab(int t)
	{
		EndAsk();
		HideLook();
		ClosePop();
		tab = t;
		openList = null;
		listVersion++;
		MarkNav();
		bool active = t == 0 || t == 1 || t == 2;
		((Component)input).gameObject.SetActive(t == 0);
		PlaceInput(settingsPage: false);
		HideSetNav();
		keyWait = null;
		((Component)chipRow).gameObject.SetActive(active);
		MarkSource();
		((Component)heading).gameObject.SetActive(t != 0);
		PlaceHeading(back: false);
		((Component)backButton).gameObject.SetActive(false);
		Clear((Transform)(object)headRight);
		bool flag = t == 5;
		((Component)nowRoot).gameObject.SetActive(flag);
		((Component)listView).gameObject.SetActive(!flag);
		Fill(new List<Track>(), "");
		listenShown = false;
		switch (t)
		{
		case 5:
			((TMP_Text)heading).text = T("正在播放", "Now playing");
			ShowNow();
			break;
		case 0:
			if (shownSearch != null)
			{
				Fill(shownSearch, T("没有找到", "Nothing found"));
			}
			else
			{
				((TMP_Text)status).text = T("搜一首歌开始吧", "Search for a song to start");
			}
			break;
		case 1:
			ShowMine();
			break;
		case 2:
			ShowHome();
			break;
		case 3:
			ShowQueue(keepScroll: false);
			break;
		case 4:
			ShowSettings(keepScroll: false);
			break;
		}
	}

	private void PlaceHeading(bool back)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = (RectTransform)((TMP_Text)heading).transform;
		float num = 232f + (back ? 128f : 30f);
		val.sizeDelta = new Vector2((tab == 2 || tab == 1) ? 440f : 640f, 50f);
		val.anchoredPosition = new Vector2(num + val.sizeDelta.x / 2f, -42f);
	}

	internal void SetMusicSource(string id)
	{
		if (id == "listen")
		{
			SetFollow(on: true);
		}
		else if (tab == 0)
		{
			if (!(searchSrc == id))
			{
				searchSrc = id;
				MarkSource();
				if (input.text.Trim().Length > 0)
				{
					DoSearch();
				}
			}
		}
		else if (!(id == "all") && !(source == id))
		{
			source = id;
			MarkSource();
			RefreshHeader();
			if (tab == 2 || tab == 1)
			{
				SetTab(tab);
			}
		}
	}

	internal void SetFollow(bool on)
	{
		if (follow == on)
		{
			return;
		}
		follow = on;
		MusicPlayer player = Plugin.Instance.Player;
		if (on)
		{
			if (!Plugin.FollowSystem.Value)
			{
				Plugin.FollowSystem.Value = true;
			}
			if (player.OwnBusy)
			{
				player.Stop();
				Toast(T("已停下游戏内播放，改为跟随电脑上的播放器", "Stopped the in-game player; following this PC's player"), null, null);
			}
		}
		Plugin.Instance.System.Enabled = Plugin.Instance.ListeningWanted();
		if (!on && player.Following)
		{
			player.StopFollowing();
		}
		RefreshHeader();
		if (tab == 5)
		{
			ShowNow();
		}
	}

	internal List<Playlist> HomeLoaded(string id)
	{
		if (!homeCache.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	internal void OpenList(Playlist p)
	{
		OpenPlaylist(p);
	}

	internal void TestPick(int n)
	{
		selRow = -1;
		for (int i = 0; i < n; i++)
		{
			PickRow(1);
		}
	}

	internal void PlayShown(int i)
	{
		if (i >= 0 && i < shown.Count)
		{
			PlayFrom(new List<Track>(shown), i);
		}
	}

	internal void TestMenu(int which)
	{
		if (which < 0)
		{
			ClosePop();
			if (which == -2)
			{
				CloseLogin();
			}
			return;
		}
		switch (which)
		{
		case 0:
			AccountMenu();
			break;
		case 1:
			ModeMenu();
			break;
		case 2:
			Toast(T("已设为下一首：晴天", "Up next: Sunny"), T("撤销", "Undo"), () =>
			{
			});
			break;
		case 3:
			ShowPop(626f, 66f, 380f, up: false, (RectTransform r) => AppMenu(r));
			break;
		}
	}

	internal void AccountChanged()
	{
		RefreshHeader();
		if (built && source == "" && (tab == 1 || tab == 2) && openList == null)
		{
			homeCache.Remove("");
			SetTab(tab);
		}
	}

	private void ShowHome()
	{
		((TMP_Text)heading).text = SourceName + T(" · 首页", " · Home");
		string from = source;
		if (homeCache.TryGetValue(from, out var value))
		{
			ShowLists(value, T("这里暂时没有内容", "Nothing here right now"));
			return;
		}
		((TMP_Text)status).text = T("加载中…", "Loading…");
		int v = listVersion;
		Jobs.Run(() => Plugin.Instance.Sources.Home(from), (List<Playlist> lists) =>
		{
			if (lists.Count > 2)
			{
				homeCache[from] = lists;
			}
			if (v == listVersion && tab == 2 && source == from)
			{
				ShowLists(lists, T("这里暂时没有内容", "Nothing here right now"));
			}
		}, (Exception e) =>
		{
			if (v == listVersion)
			{
				Error(e);
			}
		});
	}

	private void ShowMine()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		((TMP_Text)heading).text = SourceName + T(" · 我的歌单", " · My playlists");
		string from = source;
		Sources all = Plugin.Instance.Sources;
		bool num;
		if (!(from == ""))
		{
			num = all.LoggedIn(from);
		}
		else
		{
			if (!all.Netease.LoggedIn)
			{
				goto IL_009a;
			}
			num = Plugin.Instance.Me != null;
		}
		if (num)
		{
			if (mineCache.TryGetValue(from, out var value))
			{
				ShowLists(value, T("没有歌单", "No playlists"));
				return;
			}
			((TMP_Text)status).text = T("加载中…", "Loading…");
			int v = listVersion;
			long uid = ((Plugin.Instance.Me != null) ? Plugin.Instance.Me.UserId : 0);
			Jobs.Run(() => all.Mine(from, uid), (List<Playlist> lists) =>
			{
				mineCache[from] = lists;
				if (v == listVersion && tab == 1 && source == from)
				{
					ShowLists(lists, T("没有歌单", "No playlists"));
				}
			}, (Exception e) =>
			{
				if (v == listVersion)
				{
					Error(e);
				}
			});
			return;
		}
		goto IL_009a;
		IL_009a:
		((TMP_Text)status).text = (all.Expired(from) ? T(SourceName + " 的登录过期了，重新扫一下就好", SourceName + " login expired — scan again") : T("登录 " + SourceName + " 后，这里显示你的歌单", "Log in to " + SourceName + " to see your playlists"));
		Pill((Transform)(object)listContent, all.Expired(from) ? T("重新扫码", "Scan again") : (T("扫码登录 ", "Log in to ") + SourceName), 390f, listView.sizeDelta.y / 2f + 40f, 220f, 44f, on: true, () =>
		{
			StartLogin(from);
		}, 17f);
	}

	private static string ListName(Playlist p)
	{
		return p.Kind switch
		{
			"daily" => T("每日推荐", "Daily picks"), 
			"new" => T("新歌速递", "New songs"), 
			"liked" => T("我喜欢", "Liked songs"), 
			_ => p.Name, 
		};
	}

	private static string ListNote(Playlist p)
	{
		switch (p.Kind)
		{
		case "daily":
			return T("按你的口味挑的，每天更新", "Picked for you, new every day");
		case "new":
			return T("刚发行的歌", "Just released");
		case "liked":
			return T("你点过喜欢的歌", "Songs you liked");
		case "top":
			return T("排行榜", "Chart") + ((p.Note.Length > 0) ? (" · " + p.Note) : "");
		default:
			if (p.Note.Length <= 0)
			{
				if (!p.Mine)
				{
					return T("收藏的歌单", "saved");
				}
				return "";
			}
			return p.Note;
		}
	}

	private void ShowLists(List<Playlist> lists, string empty)
	{
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		ClearRows();
		((TMP_Text)status).text = ((lists.Count == 0) ? empty : "");
		float num = 0f;
		StringBuilder stringBuilder = new StringBuilder("0123456789·");
		foreach (Playlist list in lists)
		{
			stringBuilder.Append(ListName(list)).Append(ListNote(list)).Append(T(" 首", " songs"));
		}
		if (tab == 2 && !Plugin.Instance.Sources.LoggedIn(source))
		{
			string from = source;
			bool flag = Plugin.Instance.Sources.Expired(from);
			Row(num, "", "<color=#F1C100>" + (flag ? (SourceName + T(" 的登录过期了，点这里重新扫码", " login expired — click to scan again")) : (T("登录 ", "Log in to ") + SourceName + T("，解锁每日推荐和你的歌单", " for daily picks and your playlists"))) + "</color>", T("扫码 10 秒", "takes 10 s"), "", () =>
			{
				StartLogin(from);
			}, null);
			num += 50f;
		}
		Plugin.PreloadGlyphs(font, stringBuilder.ToString());
		for (int num2 = 0; num2 < lists.Count; num2++)
		{
			Playlist pl = lists[num2];
			Row(num, (num2 + 1).ToString(), ListName(pl), ListNote(pl), (pl.Count > 0) ? (pl.Count + T(" 首", " songs")) : "", () =>
			{
				OpenPlaylist(pl);
			}, null);
			num += 50f;
		}
		listContent.sizeDelta = new Vector2(0f, num);
		listContent.anchoredPosition = Vector2.zero;
	}

	private void ShowQueue(bool keepScroll)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		MusicPlayer player = Plugin.Instance.Player;
		((TMP_Text)heading).text = T("播放队列", "Queue") + Count(player.Queue.Count) + ((player.Queue.Count > 1) ? ("  <size=60%><color=#9E9A88>" + T("按住左边的把手拖动排序", "drag the handle to reorder") + "</color></size>") : "");
		Clear((Transform)(object)headRight);
		if (player.Queue.Count > 1)
		{
			Pill((Transform)(object)headRight, T("清空", "Clear"), 928f, 22f, 96f, 40f, on: false, ClearQueue, 16f);
		}
		string empty = (player.Following ? (T("正在跟随 ", "Following ") + SystemPlayer.AppName(player.FollowApp) + T("：歌由它来放，这里显示歌词。在别的页点一首歌就切回游戏内播放", ": it plays the song, the game shows the lyrics. Click a song on another page to play in-game again")) : T("队列是空的：在别的页点一首歌，或右键「下一首播放」", "The queue is empty: click a song elsewhere, or right-click to play it next"));
		Fill(new List<Track>(player.Queue), empty, keepScroll);
		lastQueueCount = player.Queue.Count;
		if (!keepScroll && player.Index > 0)
		{
			ScrollTo(player.Index);
		}
	}

	private static string Count(int n)
	{
		if (n <= 0)
		{
			return "";
		}
		return "  <size=70%><color=#9E9A88>" + n + T(" 首", (n == 1) ? " song" : " songs") + "</color></size>";
	}

	private void ScrollTo(int row)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = listView.rect;
		float height = rect.height;
		float y = listContent.sizeDelta.y;
		float num = (float)row * 50f - (height - 50f) * 0.5f;
		listContent.anchoredPosition = new Vector2(0f, Mathf.Clamp(num, 0f, Mathf.Max(0f, y - height)));
	}

	internal void DoSearch()
	{
		string q = input.text.Trim();
		if (q.Length == 0)
		{
			return;
		}
		Fill(new List<Track>(), T("搜索中…", "Searching…"));
		int v = ++listVersion;
		string from = searchSrc;
		Jobs.Run(() => (!(from == "all")) ? Plugin.Instance.Sources.Search(from, q, 60) : Plugin.Instance.Sources.SearchAll(q, 40), (List<Track> list) =>
		{
			shownSearch = list;
			if (v == listVersion && tab == 0)
			{
				Fill(list, T("没有找到", "Nothing found"));
			}
		}, (Exception e) =>
		{
			if (v == listVersion)
			{
				Error(e);
			}
		});
	}

	internal void SetSource(string id)
	{
		if (id == "listen")
		{
			SetFollow(on: true);
			if (tab != 5)
			{
				SetTab(5);
			}
			return;
		}
		SetFollow(on: false);
		if (id == "all")
		{
			searchSrc = id;
			MarkSource();
			return;
		}
		searchSrc = id;
		if (source != id)
		{
			source = id;
			MarkSource();
			RefreshHeader();
			if (tab == 2 || tab == 1)
			{
				SetTab(tab);
			}
		}
		else
		{
			MarkSource();
		}
	}

	private void MarkSource()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = tab == 0;
		if ((Object)(object)chipBtn[0] != (Object)null)
		{
			((Component)chipBtn[0]).gameObject.SetActive(flag);
		}
		for (int i = 0; i < 4; i++)
		{
			if (!((Object)(object)chipBtn[i] == (Object)null))
			{
				bool flag2 = ChipIds[i] == (flag ? searchSrc : source);
				((Selectable)chipBtn[i]).targetGraphic.color = (flag2 ? ChipOn : Chip);
				TextMeshProUGUI componentInChildren = ((Component)chipBtn[i]).GetComponentInChildren<TextMeshProUGUI>();
				if ((Object)(object)componentInChildren != (Object)null)
				{
					((Graphic)componentInChildren).color = (flag2 ? Gold : Cream);
				}
			}
		}
	}

	internal void Search(string q)
	{
		if (built)
		{
			SetTab(0);
			input.text = q;
			DoSearch();
		}
	}

	private string ListenStamp()
	{
		Plugin instance = Plugin.Instance;
		MusicPlayer player = instance.Player;
		return instance.System.Version + "/" + player.Following + player.OwnBusy + player.FollowSearching + player.FollowPick + player.FollowHits.Count + player.LyricsSource + player.Message + Plugin.FollowSystem.Value + Plugin.FollowAnyApp.Value + Plugin.PreferredApp.Value + Plugin.AppOffsets.Value + Plugin.FollowOffset.Value + ((player.Current != null) ? player.Current.Name : "");
	}

	private static string Yel(string s)
	{
		return "<color=#F1C100>" + s + "</color>";
	}

	private static string Green(string s)
	{
		return "<color=#7BD86B>" + s + "</color>";
	}

	private void ShowListen(bool keepScroll)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		Plugin instance = Plugin.Instance;
		MusicPlayer mp = instance.Player;
		SystemPlayer system = instance.System;
		Vector2 anchoredPosition = listContent.anchoredPosition;
		ClearRows();
		shown = new List<Track>();
		((TMP_Text)status).text = "";
		listenShown = true;
		listenSeen = ListenStamp();
		((TMP_Text)heading).text = T("监听电脑上的播放器", "Listen to this PC's players") + "  <size=70%><color=#9E9A88>" + T("它放歌，游戏里出歌词", "it plays, the game shows the lyrics") + "</color></size>";
		StringBuilder stringBuilder = new StringBuilder("0123456789·—/+-.");
		foreach (SystemPlayer.AppInfo app2 in system.Apps)
		{
			stringBuilder.Append(app2.Title).Append(app2.Artist).Append(SystemPlayer.AppName(app2.Id));
		}
		if (mp.Current != null)
		{
			stringBuilder.Append(mp.Current.Name).Append(mp.Current.Artists);
		}
		foreach (LyricsHit followHit in mp.FollowHits)
		{
			stringBuilder.Append(followHit.Track.Name).Append(followHit.Track.Artists);
		}
		Plugin.PreloadGlyphs(font, stringBuilder.ToString());
		float y = 0f;
		Action<string, string, string, Action> action = (string name, string hint, string state, Action click) =>
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			Row(y, "", name, hint, state, () =>
			{
				if (click != null)
				{
					click();
					ShowListen(keepScroll: true);
				}
			}, null, 600f, 150f);
			y += 50f;
		};
		bool on = Plugin.FollowSystem.Value;
		action(T("监听模式", "Listening"), T("Apple Music、QQ音乐、网易云、酷狗、Spotify… 在放歌时，游戏里显示它的歌词", "Shows lyrics for what Apple Music, Spotify, QQ Music… are playing"), OnOff(on), () =>
		{
			Plugin.FollowSystem.Value = !on;
		});
		if (on)
		{
			string app = (mp.Following ? SystemPlayer.AppName(mp.FollowApp) : "");
			if (system.Problem.Length > 0 && !system.Running)
			{
				action(T("监听不可用", "Not available"), BridgeMissing ? T("这个版本没有附带监听程序", "Not included in this version") : system.Problem, "", null);
			}
			else if (mp.OwnBusy)
			{
				action(T("游戏内正在放歌", "The in-game player is playing"), T("点这里停掉游戏内播放，改为监听电脑上的播放器", "Click to stop it and listen to the PC's players instead"), Yel(T("切到监听", "switch")), () =>
				{
					mp.Stop();
				});
			}
			else if (mp.Following && mp.Current != null)
			{
				string s;
				if (mp.FollowSearching)
				{
					s = T("正在找歌词…", "finding lyrics…");
				}
				else if (mp.CurrentLyrics == null)
				{
					s = T("没找到歌词", "no lyrics");
				}
				else if (mp.LyricsSource == "matched-yrc")
				{
					s = T("逐字（已匹配）", "word timing (matched)");
				}
				else
				{
					s = (mp.LyricsSource.EndsWith("-yrc") ? T("逐字歌词", "word timing") : T("整行歌词", "line timing"));
				}
				action(T("正在监听 · ", "Listening · ") + app, mp.Current.Name + " — " + mp.Current.Artists, (mp.CurrentLyrics != null) ? Green(s) : Yel(s), null);
				if (mp.FollowHits.Count > 0)
				{
					LyricsHit lyricsHit = mp.FollowHits[mp.FollowPick];
					action(T("歌词版本", "Lyrics version"), LyricsSearch.SourceName(lyricsHit.Source, Chinese) + " · " + lyricsHit.Track.Name + " — " + lyricsHit.Track.Artists + T("\u3000不对就点这里换下一个", "  (click for the next one if it is wrong)"), Yel(mp.FollowPick + 1 + " / " + mp.FollowHits.Count), (mp.FollowHits.Count > 1) ? ((Action)(() =>
					{
						mp.NextFollowVersion();
					})) : null);
				}
				action(T("重新匹配歌词", "Match again"), T("重新去网易云、QQ音乐、酷狗、LRCLIB 找这首歌的歌词", "Look this song up again on NetEase, QQ Music, KuGou and LRCLIB"), "", () =>
				{
					mp.Rematch();
				});
				long off = Plugin.AppOffsetOf(app);
				long def = Plugin.DefaultAppOffset(app);
				string text = Yel(Secs(off));
				action(app + T(" 歌词提前", " lyrics earlier"), T("点击直接输入秒数（只对 ", "Click and type the seconds (") + app + T(" 生效，会记住）", " only, remembered)") + ((def != 0L) ? (T("；默认 ", "; default ") + Secs(def)) : ""), text + T("  输入", "  type"), () =>
				{
					AskAppOffset(app);
				});
				action(T("\u3000提前 0.1 秒", "  0.1 s earlier"), T("歌词比声音慢就点", "When the lyrics lag the sound"), text, () =>
				{
					Plugin.SetAppOffset(app, Math.Min(5000L, off + 100));
				});
				action(T("\u3000延后 0.1 秒", "  0.1 s later"), T("歌词比声音快就点", "When the lyrics run ahead of the sound"), text, () =>
				{
					Plugin.SetAppOffset(app, Math.Max(-5000L, off - 100));
				});
				if (off != def)
				{
					action(T("\u3000恢复默认", "  Back to default"), app + T(" 回到 ", " back to ") + Secs(def), "", () =>
					{
						Plugin.SetAppOffset(app, def);
					});
				}
				long num = (long)(Plugin.FollowOffset.Value * 1000f);
				action(T("所有播放器一起提前", "All apps earlier"), T("点击输入秒数；和上面的叠加，实际提前 ", "Click to type; adds to the above, in total ") + Secs(num + off), Yel(Secs(num)) + T("  输入", "  type"), AskAllOffset);
				if (!system.HasTimeline)
				{
					action(T("这个播放器不报告进度", "This player reports no position"), T("歌词从切歌那一刻开始计时：中途开始监听的那首可能对不上，下一首就准了", "The clock starts when the song changes: a song joined midway may be off, the next one is right"), "", null);
				}
			}
			else
			{
				action(T("等待播放器开始放歌…", "Waiting for a player to start…"), T("在电脑上的音乐软件里放一首歌就行，不用别的设置", "Just play a song in a music app on this PC"), "", null);
			}
			action(Yel(T("— 检测到的播放器 —", "— players found —")), T("点一个只听它；点「自动」谁在放听谁", "Click one to listen to it only; Auto follows whoever plays"), "", null);
			string text2 = Plugin.PreferredApp.Value ?? "";
			action(T("自动", "Auto"), T("谁在播放就听谁", "Whoever is playing"), (text2.Length == 0) ? Green("●") : "", () =>
			{
				Plugin.PreferredApp.Value = "";
			});
			foreach (SystemPlayer.AppInfo app3 in system.Apps)
			{
				string id = app3.Id;
				bool mine = string.Equals(text2, id, StringComparison.OrdinalIgnoreCase);
				action(SystemPlayer.AppName(id), app3.Title + ((app3.Artist.Length > 0) ? (" — " + app3.Artist) : ""), (app3.Playing ? T("播放中", "playing") : T("已暂停", "paused")) + (mine ? (" " + Green("●")) : ""), () =>
				{
					Plugin.PreferredApp.Value = (mine ? "" : id);
				});
			}
			if (system.Apps.Count == 0)
			{
				action(T("还没有发现播放器", "No player found yet"), T("支持系统媒体会话的播放器都能识别；老版本的网易云 / QQ音乐 / 酷狗 / 酷我会读窗口标题", "Any player with a system media session; older Chinese clients are read from their window title"), "", null);
			}
			bool any = Plugin.FollowAnyApp.Value;
			action(T("监听任何程序", "Any app"), T("浏览器、视频播放器等也算（默认只认音乐软件）", "Browsers and video players too (music apps only by default)"), OnOff(any), () =>
			{
				Plugin.FollowAnyApp.Value = !any;
			});
		}
		listContent.sizeDelta = new Vector2(0f, y);
		RectTransform val = listContent;
		Vector2 anchoredPosition2;
		if (!keepScroll)
		{
			anchoredPosition2 = Vector2.zero;
		}
		else
		{
			float y2 = anchoredPosition.y;
			float num2 = y;
			Rect rect = listView.rect;
			anchoredPosition2 = new Vector2(0f, Mathf.Clamp(y2, 0f, Mathf.Max(0f, num2 - rect.height)));
		}
		val.anchoredPosition = anchoredPosition2;
		listenSeen = ListenStamp();
	}

	private void OpenPlaylist(Playlist p)
	{
		openList = p;
		((TMP_Text)heading).text = ListName(p);
		((Component)backButton).gameObject.SetActive(true);
		PlaceHeading(back: true);
		ClearRows();
		((TMP_Text)status).text = T("加载中…", "Loading…");
		int v = ++listVersion;
		Jobs.Run(() => Plugin.Instance.Sources.Tracks(p), (List<Track> list) =>
		{
			if (v == listVersion)
			{
				((TMP_Text)heading).text = ListName(p) + Count(list.Count);
				Fill(list, (p.Kind == "daily") ? T("今天没有推荐", "No picks today") : T("这里没有歌", "No songs here"));
			}
		}, (Exception e) =>
		{
			if (v == listVersion)
			{
				Error(e);
			}
		});
	}

	private void Error(Exception e)
	{
		((TMP_Text)status).text = T("出错了：", "Error: ") + e.Message;
		Plugin.Instance.Logger_Info("panel: " + e);
	}

	private void ClearRows()
	{
		Clear((Transform)(object)listContent);
		rows.Clear();
		selRow = -1;
		dropLine = null;
		listScroll.StopMovement();
	}

	private void Fill(List<Track> list, string empty, bool keepScroll = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		if ((Object)(object)listContent == (Object)null)
		{
			return;
		}
		Vector2 anchoredPosition = listContent.anchoredPosition;
		ClearRows();
		shown = list;
		((TMP_Text)status).text = ((list.Count == 0) ? empty : "");
		float num = 0f;
		MusicPlayer mp = Plugin.Instance.Player;
		bool queue = tab == 3;
		int num2 = Mathf.Min(list.Count, 400);
		StringBuilder stringBuilder = new StringBuilder("0123456789:·VIP");
		for (int i = 0; i < num2; i++)
		{
			stringBuilder.Append(list[i].Name).Append(list[i].Artists).Append(list[i].Album);
		}
		Plugin.PreloadGlyphs(font, stringBuilder.ToString());
		for (int j = 0; j < num2; j++)
		{
			int k = j;
			Track t = list[j];
			string sub = t.Artists + ((t.Album.Length > 0) ? (" · " + t.Album) : "") + ((!queue && (t.Alts != null || (tab == 0 && searchSrc == "all"))) ? Badges(t) : "");
			string title = t.Name + (t.Vip ? " <size=65%><color=#F1C100>VIP</color></size>" : "");
			UnityAction onClick = (queue ? ((UnityAction)(() =>
			{
				if (follow)
				{
					SetFollow(on: false);
				}
				mp.PlayIndex(k);
			})) : ((UnityAction)(() =>
			{
				PlayFrom(new List<Track>(shown), k);
			})));
			RowRef rowRef = Row(num, (j + 1).ToString(), title, sub, (t.DurationMs > 0) ? Time(t.DurationMs) : "", onClick, () =>
			{
				TrackMenu(t, queue ? k : (-1));
			}, 330f, 64f, 124f);
			rowRef.Id = t.Uid;
			RowActions(rowRef, t, k, queue);
			if (queue)
			{
				QueueGrip(rowRef, k);
			}
			num += 50f;
		}
		listContent.sizeDelta = new Vector2(0f, num);
		RectTransform val = listContent;
		Vector2 anchoredPosition2;
		if (!keepScroll)
		{
			anchoredPosition2 = Vector2.zero;
		}
		else
		{
			float y = anchoredPosition.y;
			float num3 = num;
			Rect rect = listView.rect;
			anchoredPosition2 = new Vector2(0f, Mathf.Clamp(y, 0f, Mathf.Max(0f, num3 - rect.height)));
		}
		val.anchoredPosition = anchoredPosition2;
		lastCurrentId = null;
	}

	private void Toast(string s)
	{
		Toast(s, null, null);
	}

	private RowRef Row(float y, string idx, string title, string sub, string right, UnityAction onClick, Action onRightClick, float subWidth = 400f, float rightWidth = 84f, float actW = 0f)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node((Transform)(object)listContent, "Row");
		val.anchorMin = new Vector2(0f, 1f);
		val.anchorMax = new Vector2(1f, 1f);
		val.pivot = new Vector2(0.5f, 1f);
		val.anchoredPosition = new Vector2(0f, 0f - y);
		val.sizeDelta = new Vector2(0f, 46f);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		((Graphic)val2).color = Color.white;
		Button val3 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val3).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		((UnityEvent)val3.onClick).AddListener(onClick);
		if (onRightClick != null)
		{
			((Component)val).gameObject.AddComponent<RowClick>().Right = onRightClick;
		}
		RowRef rowRef = new RowRef
		{
			B = val3,
			IdxText = idx
		};
		rowRef.Idx = Text((Transform)(object)val, idx, 17f, Faded, (TextAlignmentOptions)4100, new Vector2(0f, 0.5f), new Vector2(26f, 0f), new Vector2(40f, 40f));
		float num = ((right.Length > 0) ? rightWidth : 0f);
		float num2 = ((sub.Length > 0) ? subWidth : 0f);
		float num3 = 922f - actW - num - ((num2 > 0f) ? (num2 + 20f) : 0f);
		Text((Transform)(object)val, title, 23f, White, (TextAlignmentOptions)4097, new Vector2(0f, 0.5f), new Vector2(62f + num3 / 2f, 0f), new Vector2(num3, 40f));
		if (num2 > 0f)
		{
			Text((Transform)(object)val, sub, 17f, Faded, (TextAlignmentOptions)4100, new Vector2(1f, 0.5f), new Vector2(-16f - actW - num - num2 / 2f, 0f), new Vector2(num2, 40f));
		}
		if (num > 0f)
		{
			Text((Transform)(object)val, right, 17f, Faded, (TextAlignmentOptions)4100, new Vector2(1f, 0.5f), new Vector2(-16f - actW - num / 2f, 0f), new Vector2(num, 40f));
		}
		Tint(rowRef, now: false);
		rows.Add(rowRef);
		return rowRef;
	}

	private static void Tint(RowRef r, bool now)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		ColorBlock colors = ((Selectable)r.B).colors;
		Color normalColor = (colors.selectedColor = (now ? RowNow : RowIdle));
		colors.normalColor = normalColor;
		colors.highlightedColor = (now ? RowNowHover : RowHover);
		colors.pressedColor = RowPress;
		colors.colorMultiplier = 1f;
		colors.fadeDuration = 0.07f;
		((Selectable)r.B).colors = colors;
		((TMP_Text)r.Idx).text = (now ? "<color=#F1C100>●</color>" : r.IdxText);
	}

	private void MarkPlaying()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (tab == 3 && player.Queue.Count != lastQueueCount)
		{
			ShowQueue(keepScroll: true);
		}
		string text = ((player.Current != null) ? player.Current.Uid : "");
		if (text == lastCurrentId)
		{
			return;
		}
		lastCurrentId = text;
		foreach (RowRef row in rows)
		{
			if ((Object)(object)row.B != (Object)null && row.Id.Length > 0)
			{
				Tint(row, row.Id == text);
			}
		}
	}

	private static string Time(long ms)
	{
		long num = Math.Max(0L, ms) / 1000;
		return num / 60 + ":" + (num % 60).ToString("00");
	}

	internal void StartLogin()
	{
		StartLogin((tab == 0 && searchSrc != "all") ? searchSrc : source);
	}

	internal void StartLogin(string from)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (!built)
		{
			return;
		}
		((Component)loginBox).gameObject.SetActive(true);
		((TMP_Text)loginStatus).text = T("正在获取二维码…", "Getting a code…");
		polling = false;
		loginSource = from;
		for (int i = 0; i < 3; i++)
		{
			bool flag = Sources.Ids[i] == from;
			SetBannerColor(loginTabs[i], flag ? OrangeP : GreyP, flag ? OrangeB : GreyB);
		}
		string app;
		if (from == "qq")
		{
			app = T("手机 QQ", "the QQ app");
		}
		else
		{
			app = ((from == "kg") ? T("酷狗音乐 App", "the KuGou app") : T("网易云音乐 App", "the NetEase Cloud Music app"));
		}
		((TMP_Text)loginTitle).text = T("用" + app + "扫码登录", "Scan with " + app);
		if ((Object)(object)loginGain != (Object)null)
		{
			((TMP_Text)loginGain).text = GainsText(from);
		}
		qrImage.texture = null;
		((Graphic)qrImage).color = new Color(1f, 1f, 1f, 0.06f);
		ticket = null;
		Jobs.Run(() => Plugin.Instance.Sources.QrStart(from), (QrTicket tk) =>
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			if (!(from != loginSource))
			{
				ticket = tk;
				Texture2D val = null;
				if (tk.Png != null && tk.Png.Length != 0)
				{
					val = new Texture2D(2, 2, (TextureFormat)4, false)
					{
						filterMode = (FilterMode)0,
						wrapMode = (TextureWrapMode)1
					};
					if (!ImageCompat.Load(val, tk.Png))
					{
						Object.Destroy((Object)(object)val);
						val = null;
					}
				}
				if ((Object)(object)val == (Object)null && tk.Url.Length > 0)
				{
					val = QrTexture(tk.Url);
				}
				qrImage.texture = (Texture)(object)val;
				((Graphic)qrImage).color = Color.white;
				((TMP_Text)loginStatus).text = T("打开" + app + " → 扫一扫", "Open " + app + " → Scan");
				polling = true;
				nextPoll = UnityEngine.Time.unscaledTime + 2f;
			}
		}, (Exception e) =>
		{
			((TMP_Text)loginStatus).text = T("获取二维码失败：", "Couldn't get a code: ") + e.Message;
		});
	}

	private static Texture2D QrTexture(string text)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		bool[,] array = QrCode.Encode(text);
		int length = array.GetLength(0);
		int num = 4;
		int num2 = length + num * 2;
		Texture2D val = new Texture2D(num2, num2, (TextureFormat)4, false)
		{
			filterMode = (FilterMode)0,
			wrapMode = (TextureWrapMode)1
		};
		Color32[] array2 = new Color32[num2 * num2];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				int num3 = j - num;
				int num4 = i - num;
				bool flag = num3 >= 0 && num4 >= 0 && num3 < length && num4 < length && array[num4, num3];
				array2[(num2 - 1 - i) * num2 + j] = (flag ? new Color32((byte)20, (byte)18, (byte)16, byte.MaxValue) : new Color32((byte)253, (byte)248, (byte)242, byte.MaxValue));
			}
		}
		val.SetPixels32(array2);
		val.Apply();
		return val;
	}

	private void PollLogin()
	{
		if (!polling || UnityEngine.Time.unscaledTime < nextPoll)
		{
			return;
		}
		nextPoll = UnityEngine.Time.unscaledTime + 2f;
		QrTicket key = ticket;
		string from = loginSource;
		if (key == null)
		{
			return;
		}
		polling = false;
		Jobs.Run(() => Plugin.Instance.Sources.QrPoll(from, key), (QrState st) =>
		{
			if (key == ticket && ((Component)loginBox).gameObject.activeSelf)
			{
				switch (st)
				{
				case QrState.Waiting:
					((TMP_Text)loginStatus).text = T("等待扫码…", "Waiting for a scan…");
					polling = true;
					break;
				case QrState.Scanned:
					((TMP_Text)loginStatus).text = T("已扫码，请在手机上确认", "Scanned — confirm on your phone");
					polling = true;
					break;
				case QrState.Expired:
					((TMP_Text)loginStatus).text = T("二维码过期了，点「换一个码」", "Code expired — get a new one");
					break;
				case QrState.Success:
					((TMP_Text)loginStatus).text = T("登录成功", "Logged in");
					((Component)loginBox).gameObject.SetActive(false);
					if (from == "")
					{
						Plugin.Instance.RefreshAccount();
					}
					mineCache.Remove(from);
					homeCache.Remove(from);
					if (source != from)
					{
						source = from;
						MarkSource();
					}
					((MonoBehaviour)this).Invoke("AfterLogin", 1.5f);
					break;
				default:
					((TMP_Text)loginStatus).text = T("登录失败，请重试", "Login failed, try again");
					break;
				}
			}
		}, (Exception e) =>
		{
			((TMP_Text)loginStatus).text = e.Message;
			polling = true;
		});
	}

	private void AfterLogin()
	{
		RefreshHeader();
		PlayPending();
		if (built && (tab == 1 || tab == 2))
		{
			SetTab(tab);
		}
	}

	private void RefreshHeader()
	{
		if (!built)
		{
			return;
		}
		RefreshAccounts();
		Sources sources = Plugin.Instance.Sources;
		string[] ids = Sources.Ids;
		foreach (string text in ids)
		{
			bool flag = sources.Expired(text);
			string sid = text;
			if (flag && !expiredTold.Contains(text))
			{
				expiredTold.Add(text);
				Toast(Sources.Name(text, Chinese) + T(" 的登录过期了，重新扫一下就好", " login expired — scan again"), T("重新登录", "Log in"), () =>
				{
					StartLogin(sid);
				});
			}
			else if (!flag)
			{
				expiredTold.Remove(text);
			}
		}
	}

	private void Update()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		float unscaledDeltaTime = UnityEngine.Time.unscaledDeltaTime;
		if (built)
		{
			vis = Mathf.MoveTowards(vis, Open ? 1f : 0f, unscaledDeltaTime / 0.12f);
			float num = 1f - (1f - vis) * (1f - vis);
			group.alpha = num;
			((Transform)panel).localScale = Vector3.one * (0.965f + 0.035f * num);
			if (!Open && vis <= 0f && ((Component)panel).gameObject.activeSelf)
			{
				((Component)panel).gameObject.SetActive(false);
			}
		}
		if (Open)
		{
			KeepLabels();
			Keys();
			UpdateFooter();
			MarkPlaying();
			if (listenShown && Listening && !LoginShowing && UnityEngine.Time.frameCount % 15 == 0 && ListenStamp() != listenSeen)
			{
				ShowListen(keepScroll: true);
			}
			PollLogin();
			UpdateToast();
			UpdateNow(unscaledDeltaTime);
			KeyCapture();
			CheckTrial();
			ShowNotice();
			if (UnityEngine.Time.unscaledTime > headerAt)
			{
				headerAt = UnityEngine.Time.unscaledTime + 1f;
				RefreshHeader();
			}
		}
		UpdateLook(unscaledDeltaTime);
		UpdateCard(unscaledDeltaTime);
		UpdateFlash(unscaledDeltaTime);
		if (!Open)
		{
			noticeThisOpen = false;
		}
	}

	private void ShowNotice()
	{
		string notice = Probe.Notice;
		if (string.IsNullOrEmpty(notice) || noticeThisOpen || vis < 0.9f || LoginShowing)
		{
			return;
		}
		if (notice != noticeFor)
		{
			noticeFor = notice;
			noticeTimes = 0;
			noticeDone = false;
		}
		noticeThisOpen = true;
		if (noticeDone || noticeTimes >= 3)
		{
			return;
		}
		noticeTimes++;
		string url = Probe.NoticeUrl;
		if (!string.IsNullOrEmpty(url))
		{
			Toast(notice, T("去下载", "Download"), () =>
			{
				noticeDone = true;
				Application.OpenURL(url);
			});
		}
		else
		{
			Toast(notice, T("知道了", "OK"), () =>
			{
				noticeDone = true;
			});
		}
		toastHideAt = UnityEngine.Time.unscaledTime + 12f;
	}

	private void Keys()
	{
		EventSystem current = EventSystem.current;
		if ((Object)(object)current != (Object)null)
		{
			GameObject currentSelectedGameObject = current.currentSelectedGameObject;
			if ((Object)(object)currentSelectedGameObject != (Object)null && ((Object)(object)currentSelectedGameObject != (Object)(object)((Component)input).gameObject || (dropSelection && !input.isFocused)))
			{
				current.SetSelectedGameObject((GameObject)null);
			}
		}
		dropSelection = false;
		if (focusFrame > 0 && UnityEngine.Time.frameCount >= focusFrame)
		{
			focusFrame = 0;
			if (tab == 0 && !LoginShowing)
			{
				input.ActivateInputField();
			}
		}
		if (Input.GetKeyDown((KeyCode)27))
		{
			if (keyWait == null)
			{
				if (PopShowing)
				{
					ClosePop();
				}
				else if (asking != null)
				{
					EndAsk();
				}
				else if (LoginShowing)
				{
					CloseLogin();
				}
				else if (tab == 4 && lookMode != 0)
				{
					SetLookMode(0);
				}
				else
				{
					Show(open: false);
				}
			}
		}
		else
		{
			if (Typing || LoginShowing || keyWait != null)
			{
				return;
			}
			if ((Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305)) && Input.GetKeyDown((KeyCode)118) && tab == 4 && lookMode == 1)
			{
				PasteStyle();
				ShowSettings(keepScroll: true);
				return;
			}
			for (int i = 0; i < 5; i++)
			{
				if (Input.GetKeyDown((KeyCode)(49 + i)) || Input.GetKeyDown((KeyCode)(257 + i)))
				{
					SetTab(TabOrder[i]);
					return;
				}
			}
			if (Input.GetKeyDown((KeyCode)47))
			{
				SetTab(0);
				focusFrame = UnityEngine.Time.frameCount + 1;
				return;
			}
			if (Input.GetKeyDown((KeyCode)93))
			{
				NudgeFollow(1);
			}
			if (Input.GetKeyDown((KeyCode)91))
			{
				NudgeFollow(-1);
			}
			if (Input.GetKeyDown((KeyCode)45) || Input.GetKeyDown((KeyCode)269))
			{
				SetVolume(Plugin.Volume.Value - 0.05f);
			}
			if (Input.GetKeyDown((KeyCode)61) || Input.GetKeyDown((KeyCode)270))
			{
				SetVolume(Plugin.Volume.Value + 0.05f);
			}
			MusicPlayer player = Plugin.Instance.Player;
			if (Input.GetKeyDown((KeyCode)32))
			{
				PlayOrStart();
			}
			if (player.DurationMs > 0 && player.State != PlayState.Loading)
			{
				if (Input.GetKeyDown((KeyCode)275))
				{
					player.Seek(Math.Min(player.DurationMs - 1000, player.PositionMs + 5000));
				}
				if (Input.GetKeyDown((KeyCode)276))
				{
					player.Seek(Math.Max(0L, player.PositionMs - 5000));
				}
			}
			if (tab != 5 && ((Component)listView).gameObject.activeSelf)
			{
				if (Input.GetKeyDown((KeyCode)274))
				{
					PickRow(1);
				}
				if (Input.GetKeyDown((KeyCode)273))
				{
					PickRow(-1);
				}
				if (Input.GetKeyDown((KeyCode)13) || Input.GetKeyDown((KeyCode)271))
				{
					PickedEnter(Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303));
				}
			}
		}
	}

	private void UpdateFooter()
	{
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		Plugin instance = Plugin.Instance;
		MusicPlayer player = instance.Player;
		if ((Object)(object)listenBtn != null)
		{
			string listenLabel = ((player.Following && Plugin.IsTeammateApp(player.FollowApp)) ? T("退出听队友歌", "Exit listen") : T("听队友歌", "Teammate"));
			TMP_Text listenText = ((Component)listenBtn).GetComponentInChildren<TMP_Text>(true);
			if ((Object)(object)listenText != null && listenText.text != listenLabel)
			{
				listenText.text = listenLabel;
			}
		}
		Track current = player.Current;
		((TMP_Text)npTitle).text = ((current != null) ? current.Name : T("还没有在放歌", "Nothing playing"));
		((TMP_Text)npArtist).text = ((current != null) ? (current.Artists + ((current.Album.Length > 0) ? (" · " + current.Album) : "")) : T("搜一首歌，或者打开歌单", "Search for a song or open a playlist"));
		string text;
		if (player.LyricsSource == "matched-yrc")
		{
			text = T("逐字歌词（已匹配）", "word timing (matched)");
		}
		else if (player.LyricsSource.EndsWith("-yrc"))
		{
			text = T("逐字歌词", "word timing");
		}
		else
		{
			text = (player.LyricsSource.EndsWith("-lrc") ? T("整行歌词", "line timing") : "");
		}
		string text2;
		if (player.Following)
		{
			text2 = T("跟随 ", "Following ") + SystemPlayer.AppName(player.FollowApp) + ((text.Length > 0) ? " · " : "");
		}
		else
		{
			text2 = ((current != null) ? (T("来自 ", "From ") + Sources.Name(current.Source, Chinese) + ((text.Length > 0) ? " · " : "")) : "");
		}
		TextMeshProUGUI val = npMsg;
		string text3;
		if (player.State == PlayState.Loading)
		{
			text3 = T("加载中… ", "Loading… ") + Mathf.RoundToInt(player.LoadProgress * 100f) + "%";
		}
		else
		{
			text3 = ((player.Message.Length > 0) ? (text2 + player.Message) : (text2 + text));
		}
		((TMP_Text)val).text = text3;
		bool flag = !player.Following;
		if (((Component)repeatBtn).gameObject.activeSelf != flag)
		{
			((Component)repeatBtn).gameObject.SetActive(flag);
		}
		if (((Component)volBar).gameObject.activeSelf != flag)
		{
			((Component)volBar).gameObject.SetActive(flag);
			((Component)volLabel).gameObject.SetActive(flag);
			((Component)volBtn).gameObject.SetActive(flag);
		}
		long num = player.PositionMs;
		long durationMs = player.DurationMs;
		float num2;
		if (seekBar.Dragging)
		{
			num2 = seekBar.Value;
		}
		else
		{
			num2 = ((durationMs > 0) ? Mathf.Clamp01((float)num / (float)durationMs) : 0f);
		}
		if (seekBar.Dragging)
		{
			num = (long)(num2 * (float)durationMs);
		}
		((TMP_Text)npTime).text = Time(num);
		((TMP_Text)npDur).text = Time(durationMs);
		((Graphic)npTime).color = (seekBar.Dragging ? White : Faded);
		SetBar(npFill, npKnob, num2);
		float value = Plugin.Volume.Value;
		((TMP_Text)volLabel).text = Mathf.RoundToInt(value * 100f) + "%";
		SetBar(volFill, volKnob, value);
		SetIcon(volBtn, (value <= 0f) ? "mute" : "vol");
		SetIcon(playBtn, (player.State == PlayState.Playing) ? "pause" : "play");
		SetIcon(repeatBtn, ModeIcons[Mathf.Clamp((int)player.Repeat, 0, 3)]);
		npCover.texture = (Texture)(object)(((Object)(object)instance.Cover != (Object)null && current != null && instance.CoverKey == current.CoverUrl) ? instance.Cover : null);
		((Graphic)npCover).color = (Color)(((Object)(object)npCover.texture != (Object)null) ? Color.white : new Color(1f, 1f, 1f, 0.12f));
	}

	private static RectTransform Cell(Transform parent, string name, float x, float y, float w, float h)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node(parent, name);
		Vector2 anchorMin = (val.anchorMax = new Vector2(0f, 1f));
		val.anchorMin = anchorMin;
		val.pivot = new Vector2(0f, 1f);
		val.anchoredPosition = new Vector2(x, 0f - y);
		val.sizeDelta = new Vector2(w, h);
		return val;
	}

	private TextMeshProUGUI Label(Transform parent, string text, float x, float y, float w, float size, Color c, TextAlignmentOptions align = (TextAlignmentOptions)4097)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		TextMeshProUGUI val = ((Component)Cell(parent, "Label", x, y, w, size * 1.7f)).gameObject.AddComponent<TextMeshProUGUI>();
		((TMP_Text)val).font = font;
		((TMP_Text)val).fontSize = size;
		((Graphic)val).color = c;
		((TMP_Text)val).alignment = align;
		((Graphic)val).raycastTarget = false;
		((TMP_Text)val).textWrappingMode = (TextWrappingModes)0;
		((TMP_Text)val).overflowMode = (TextOverflowModes)1;
		((TMP_Text)val).text = text;
		return val;
	}

	private Button Pill(Transform parent, string text, float x, float y, float w, float h, bool on, UnityAction click, float size = 18f)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Cell(parent, "Button", x, y, w, h);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		MakeShapes();
		val2.sprite = sRound;
		val2.type = (Image.Type)1;
		val2.pixelsPerUnitMultiplier = 24f / Mathf.Min(10f, h * 0.5f);
		((Graphic)val2).color = (on ? ChipOn : Chip);
		Button val3 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val3).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		ColorBlock colors = ((Selectable)val3).colors;
		colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f);
		colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
		((Selectable)val3).colors = colors;
		if (click != null)
		{
			((UnityEvent)val3.onClick).AddListener(click);
		}
		TextMeshProUGUI val4 = Label((Transform)(object)val, text, 0f, 0f, w, size, on ? Gold : Cream, (TextAlignmentOptions)514);
		((TMP_Text)val4).rectTransform.anchorMin = Vector2.zero;
		((TMP_Text)val4).rectTransform.anchorMax = Vector2.one;
		((TMP_Text)val4).rectTransform.offsetMin = new Vector2(6f, 0f);
		((TMP_Text)val4).rectTransform.offsetMax = new Vector2(-6f, 0f);
		((TMP_Text)val4).enableAutoSizing = true;
		((TMP_Text)val4).fontSizeMin = 11f;
		((TMP_Text)val4).fontSizeMax = size;
		return val3;
	}

	private Slider Bar(Transform parent, float x, float y, float w, float min, float max, float value, Action<float> changed)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Cell(parent, "Slider", x, y, w, 24f);
		Image val2 = Img((Transform)(object)val, "Track", sRound, Track_);
		val2.pixelsPerUnitMultiplier = 12f;
		RectTransform rectTransform = ((Graphic)val2).rectTransform;
		rectTransform.anchorMin = new Vector2(0f, 0.5f);
		rectTransform.anchorMax = new Vector2(1f, 0.5f);
		rectTransform.sizeDelta = new Vector2(0f, 5f);
		rectTransform.anchoredPosition = Vector2.zero;
		RectTransform val3 = Node((Transform)(object)val, "FillArea");
		val3.anchorMin = new Vector2(0f, 0.5f);
		val3.anchorMax = new Vector2(1f, 0.5f);
		val3.sizeDelta = new Vector2(0f, 5f);
		val3.anchoredPosition = Vector2.zero;
		Image val4 = Img((Transform)(object)val3, "Fill", sRound, Gold);
		val4.pixelsPerUnitMultiplier = 12f;
		((Graphic)val4).rectTransform.anchorMin = Vector2.zero;
		((Graphic)val4).rectTransform.anchorMax = new Vector2(0f, 1f);
		((Graphic)val4).rectTransform.sizeDelta = Vector2.zero;
		RectTransform val5 = Node((Transform)(object)val, "HandleArea");
		val5.anchorMin = Vector2.zero;
		val5.anchorMax = Vector2.one;
		val5.offsetMin = new Vector2(8f, 0f);
		val5.offsetMax = new Vector2(-8f, 0f);
		Image val6 = Img((Transform)(object)val5, "Handle", sCircle, new Color(1f, 0.93f, 0.7f));
		((Graphic)val6).rectTransform.sizeDelta = new Vector2(18f, 18f);
		((Graphic)val6).raycastTarget = true;
		Slider val7 = ((Component)val).gameObject.AddComponent<Slider>();
		val7.fillRect = ((Graphic)val4).rectTransform;
		val7.handleRect = ((Graphic)val6).rectTransform;
		((Selectable)val7).targetGraphic = (Graphic)(object)val6;
		val7.direction = (Slider.Direction)0;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val7).navigation = navigation;
		val7.minValue = min;
		val7.maxValue = max;
		val7.SetValueWithoutNotify(value);
		((Graphic)((Component)val).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.001f);
		((UnityEvent<float>)(object)val7.onValueChanged).AddListener((UnityAction<float>)((float v) =>
		{
			changed(v);
		}));
		return val7;
	}

	private void EnsureLookBar()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		if (!((Object)(object)lookBar != (Object)null))
		{
			lookBar = Cell((Transform)(object)panel, "LookBar", 256f, 22f, 520f, 44f);
			lookModeBtn[0] = Pill((Transform)(object)lookBar, "‹ " + T("设置", "Settings"), 0f, 0f, 100f, 40f, on: false, () =>
			{
				SetLookMode(0);
			}, 16f);
			lookModeBtn[1] = Pill((Transform)(object)lookBar, T("歌词外观", "Lyric look"), 116f, 0f, 140f, 40f, lookMode == 1, () =>
			{
				SetLookMode(1);
			}, 16f);
			lookModeBtn[2] = Pill((Transform)(object)lookBar, T("左上角卡片", "Corner card"), 260f, 0f, 140f, 40f, lookMode == 2, () =>
			{
				SetLookMode(2);
			}, 16f);
		}
	}

	internal void SetLookMode(int m)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		lookMode = m;
		for (int i = 1; i < 3; i++)
		{
			if (!((Object)(object)lookModeBtn[i] == (Object)null))
			{
				((Selectable)lookModeBtn[i]).targetGraphic.color = ((i == m) ? ChipOn : Chip);
				TextMeshProUGUI componentInChildren = ((Component)lookModeBtn[i]).GetComponentInChildren<TextMeshProUGUI>();
				if ((Object)(object)componentInChildren != (Object)null)
				{
					((Graphic)componentInChildren).color = ((i == m) ? Gold : Cream);
				}
			}
		}
		if (tab != 4)
		{
			SetTab(4);
		}
		else
		{
			ShowSettings(keepScroll: false);
		}
	}

	private bool ShowLook()
	{
		bool flag = lookMode != 0;
		if ((Object)(object)lookRoot != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)lookRoot).gameObject);
		}
		lookRoot = null;
		Transform val = ((Transform)panel).Find("Footer");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(!flag);
		}
		if (!flag)
		{
			if ((Object)(object)lookBar != (Object)null)
			{
				((Component)lookBar).gameObject.SetActive(false);
			}
			((Component)listView).gameObject.SetActive(true);
			return false;
		}
		EnsureLookBar();
		((Component)lookBar).gameObject.SetActive(true);
		((Component)heading).gameObject.SetActive(false);
		((Component)input).gameObject.SetActive(false);
		((Component)listView).gameObject.SetActive(false);
		float num = ((lookMode == 1) ? 300f : 100f);
		lookRoot = Cell((Transform)(object)panel, "Look", 256f, num, 1000f, 800f - num - 16f);
		if (lookMode == 1)
		{
			BuildLyricLook();
		}
		else
		{
			BuildCardLook();
		}
		lookDirty = false;
		return true;
	}

	private void HideLook()
	{
		if ((Object)(object)lookBar != (Object)null)
		{
			((Component)lookBar).gameObject.SetActive(false);
		}
		if ((Object)(object)lookRoot != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)lookRoot).gameObject);
			lookRoot = null;
		}
		if ((Object)(object)listView != (Object)null)
		{
			((Component)listView).gameObject.SetActive(true);
		}
		Transform val = (((Object)(object)panel != (Object)null) ? ((Transform)panel).Find("Footer") : null);
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.SetActive(true);
		}
	}

	private void BuildLyricLook()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected Obj, but got Unknown
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Expected Obj, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Expected Obj, but got Unknown
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Expected Obj, but got Unknown
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Expected Obj, but got Unknown
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Expected Obj, but got Unknown
		Plugin pl = Plugin.Instance;
		float num = 1000f;
		float y = lookRoot.sizeDelta.y;
		List<string> list = pl.StyleIds();
		string cur = pl.CurrentStyleId();
		chipThumb.Clear();
		RectTransform val = Cell((Transform)(object)lookRoot, "Styles", 0f, 0f, 278f, y - 48f - 10f);
		((Graphic)((Component)val).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.001f);
		((Component)val).gameObject.AddComponent<RectMask2D>();
		RectTransform val2 = Cell((Transform)(object)val, "Content", 0f, 0f, 278f, 10f);
		ScrollRect val3 = ((Component)val).gameObject.AddComponent<ScrollRect>();
		val3.horizontal = false;
		val3.vertical = true;
		val3.movementType = (ScrollRect.MovementType)2;
		val3.scrollSensitivity = 40f;
		val3.viewport = val;
		val3.content = val2;
		float num2 = 0f;
		float num3 = 0f;
		foreach (string item2 in list)
		{
			string sid = item2;
			bool flag = !item2.StartsWith("@");
			if (item2 == cur)
			{
				num3 = num2;
			}
			Button val4 = Pill((Transform)(object)val2, Plugin.StyleName(item2) + (flag ? ("\n<size=70%><color=#9E9A88>" + T("我的", "mine") + "</color></size>") : ""), 0f, num2, 264f, 58f, item2 == cur, () =>
			{
				pl.SelectStyle(sid);
				ShowSettings(keepScroll: true);
			}, 16f);
			TextMeshProUGUI componentInChildren = ((Component)val4).GetComponentInChildren<TextMeshProUGUI>();
			((TMP_Text)componentInChildren).alignment = (TextAlignmentOptions)4097;
			((TMP_Text)componentInChildren).textWrappingMode = (TextWrappingModes)1;
			RectTransform rectTransform = ((TMP_Text)componentInChildren).rectTransform;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = new Vector2(150f, 2f);
			rectTransform.offsetMax = new Vector2(-8f, -2f);
			RawImage val5 = new GameObject("Thumb", new Type[1] { typeof(RectTransform) }).AddComponent<RawImage>();
			RectTransform rectTransform2 = ((Graphic)val5).rectTransform;
			((Transform)rectTransform2).SetParent(((Component)val4).transform, false);
			Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.pivot = new Vector2(0f, 0.5f);
			rectTransform2.anchoredPosition = new Vector2(5f, 0f);
			rectTransform2.sizeDelta = new Vector2(136f, 48f);
			((Graphic)val5).raycastTarget = false;
			val5.texture = (Texture)(object)(thumbs.TryGetValue(item2, out var value) ? value : null);
			((Graphic)val5).color = (((Object)(object)val5.texture != (Object)null) ? Color.white : StageSky);
			chipThumb[item2] = val5;
			num2 += 64f;
		}
		val2.sizeDelta = new Vector2(278f, num2);
		val2.anchoredPosition = new Vector2(0f, Mathf.Clamp(num3 - 64f, 0f, Mathf.Max(0f, num2 - val.sizeDelta.y)));
		float num4 = 292f;
		float num5 = num - num4;
		StyleProfile p = pl.CurrentStyle();
		List<string> list2 = new List<string>();
		StyleField[] all = StyleFields.All;
		foreach (StyleField styleField in all)
		{
			string item = (Chinese ? styleField.GroupZh : styleField.GroupEn);
			if (!list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		if (lookGroup == null || !list2.Contains(lookGroup))
		{
			lookGroup = list2[0];
		}
		float num7 = Mathf.Min(104f, (num5 - (float)(list2.Count - 1) * 6f) / (float)list2.Count);
		for (int num8 = 0; num8 < list2.Count; num8++)
		{
			string g = list2[num8];
			Pill((Transform)(object)lookRoot, g, num4 + (float)num8 * (num7 + 6f), 0f, num7, 36f, g == lookGroup, () =>
			{
				lookGroup = g;
				ShowSettings(keepScroll: true);
			}, 16f);
		}
		float num9 = 50f;
		float num10 = (num5 - 28f) / 2f;
		int num11 = 0;
		all = StyleFields.All;
		foreach (StyleField styleField2 in all)
		{
			if ((Chinese ? styleField2.GroupZh : styleField2.GroupEn) == lookGroup && styleField2.Shown(p))
			{
				num11++;
			}
		}
		RowStep = Mathf.Clamp((y - 48f - 14f - num9) / (float)Mathf.Max(1, (num11 + 2 - 1) / 2), 54f, 70f);
		int num12 = 0;
		all = StyleFields.All;
		foreach (StyleField styleField3 in all)
		{
			if (!((Chinese ? styleField3.GroupZh : styleField3.GroupEn) != lookGroup) && styleField3.Shown(p))
			{
				FieldControl(styleField3, p, num4 + (float)(num12 % 2) * (num10 + 28f), num9 + (float)(num12 / 2) * RowStep, num10);
				num12++;
			}
		}
		float by = y - 48f + 6f;
		Rounded((Transform)(object)lookRoot, "Bar", 0f, by - 6f, num, 48f, Plate);
		Label((Transform)(object)lookRoot, T("改动立即在游戏里生效 · Ctrl+V 导入分享码", "Changes apply at once · Ctrl+V imports a code"), 14f, by + 4f, 360f, 13f, Faded, (TextAlignmentOptions)4097);
		float ax = num - 8f;
		Action<string, bool, UnityAction> action = (string name, bool primary, UnityAction a) =>
		{
			float num13 = 26f + (float)name.Length * 15f;
			ax -= num13 + 6f;
			Pill((Transform)(object)lookRoot, name, ax, by, num13, 36f, primary, a, 15f);
		};
		if (!pl.IsBuiltIn)
		{
			action((deleteArmed == cur && UnityEngine.Time.unscaledTime < deleteArmedUntil) ? T("再点一次删除", "Click again") : T("删除", "Delete"), arg2: false, () =>
			{
				if (deleteArmed != cur || UnityEngine.Time.unscaledTime >= deleteArmedUntil)
				{
					deleteArmed = cur;
					deleteArmedUntil = UnityEngine.Time.unscaledTime + 4f;
					ShowSettings(keepScroll: true);
				}
				else
				{
					deleteArmed = null;
					pl.Styles.Remove(p);
					pl.SelectStyle("@default");
					Toast(T("已删除：", "Deleted: ") + p.Name);
					ShowSettings(keepScroll: true);
				}
			});
		}
		if (!pl.IsBuiltIn)
		{
			action(T("改名", "Rename"), arg2: false, () =>
			{
				Ask(T("这个风格的新名字", "A new name for this style"), p.Name, (string text) =>
				{
					if (StyleCode.CleanText(text, 24).Length != 0)
					{
						pl.Styles.Rename(p, text);
						pl.SelectStyle(p.Name);
					}
				});
			});
		}
		action(T("导入分享码", "Import code"), arg2: false, () =>
		{
			PasteStyle();
			ShowSettings(keepScroll: true);
		});
		action(T("复制分享码", "Copy code"), arg2: false, CopyShareCode);
		action(T("另存为我的", "Save as mine"), arg2: true, () =>
		{
			StyleProfile styleProfile = pl.CopyStyle(Plugin.StyleName(pl.CurrentStyleId()));
			Toast(T("已另存为「", "Saved as \"") + styleProfile.Name + T("」", "\""));
			ShowSettings(keepScroll: true);
		});
	}

	private void FieldControl(StyleField f, StyleProfile p, float x, float y, float w)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected Obj, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected Obj, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected Obj, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected Obj, but got Unknown
		RectTransform parent = Cell((Transform)(object)lookRoot, f.Key, x, y, w, RowStep - 8f);
		Label((Transform)(object)parent, Chinese ? f.NameZh : f.NameEn, 0f, 0f, w * 0.62f, 17f, Cream, (TextAlignmentOptions)4097);
		TextMeshProUGUI val = Label((Transform)(object)parent, f.Show(p, Chinese), w * 0.4f, 0f, w * 0.6f, 16f, Gold, (TextAlignmentOptions)4100);
		float num = 30f;
		if (f.IsNumber)
		{
			float min = f.Min;
			float max = f.Max;
			float step = f.Step;
			Bar((Transform)(object)parent, 0f, num, w, min, max, Convert.ToSingle(f.Get(p)), (float v) =>
			{
				float snapped = Mathf.Round(v / step) * step;
				EditStyleQuiet((StyleProfile sp) =>
				{
					f.Set(sp, (f.Type == typeof(int)) ? ((object)(int)Mathf.Round(snapped)) : ((object)snapped));
				});
				((TMP_Text)val).text = f.Show(Plugin.Instance.CurrentStyle(), Chinese);
			});
		}
		else if (f.Type == typeof(bool))
		{
			bool flag = (bool)f.Get(p);
			Pill((Transform)(object)parent, flag ? T("开", "On") : T("关", "Off"), w - 76f, 0f, 76f, 28f, flag, () =>
			{
				EditStyle((StyleProfile sp) =>
				{
					f.Nudge(sp, 1);
				});
				ShowSettings(keepScroll: true);
			}, 16f);
			((Component)val).gameObject.SetActive(false);
		}
		else if (f.Type.IsEnum)
		{
			string[] array = (Chinese ? f.LabelsZh : f.LabelsEn);
			int num2 = Convert.ToInt32(f.Get(p));
			if (array != null && array.Length <= 5)
			{
				((Component)val).gameObject.SetActive(false);
				float num3 = (w - (float)(array.Length - 1) * 6f) / (float)array.Length;
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					int k = num4;
					Pill((Transform)(object)parent, array[num4], (float)num4 * (num3 + 6f), num, num3, 30f, num4 == num2, () =>
					{
						EditStyle((StyleProfile sp) =>
						{
							f.Set(sp, Enum.ToObject(f.Type, k));
						});
						ShowSettings(keepScroll: true);
					}, 16f);
				}
				return;
			}
			Pill((Transform)(object)parent, "◀", 0f, num, 40f, 30f, on: false, () =>
			{
				EditStyle((StyleProfile sp) =>
				{
					f.Nudge(sp, -1);
				});
				ShowSettings(keepScroll: true);
			}, 16f);
			Label((Transform)(object)parent, f.Show(p, Chinese), 48f, num - 6f, w - 96f, 16f, Gold, (TextAlignmentOptions)514);
			Pill((Transform)(object)parent, "▶", w - 40f, num, 40f, 30f, on: false, () =>
			{
				EditStyle((StyleProfile sp) =>
				{
					f.Nudge(sp, 1);
				});
				ShowSettings(keepScroll: true);
			}, 16f);
			((Component)val).gameObject.SetActive(false);
		}
		else if (f.Hex)
		{
			Pill((Transform)(object)parent, "#" + f.Get(p)?.ToString() + T("  点击输入", "  click to type"), 0f, num, w, 30f, on: false, () =>
			{
				Ask(T("六位色号", "Six hex digits"), (string)f.Get(p), (string text) =>
				{
					string hex = StyleCode.CleanHex(text);
					if (hex == null)
					{
						Toast(T("色号要六位十六进制，例如 FFD27A", "Six hex digits, e.g. FFD27A"));
					}
					else
					{
						EditStyle((StyleProfile sp) =>
						{
							f.Set(sp, hex);
						});
					}
				});
			}, 14f);
		}
		else
		{
			if (!f.File)
			{
				return;
			}
			Action<int> pick = (int dir) =>
			{
				List<string> list = Plugin.OwnFontFiles();
				if (list.Count == 0)
				{
					Toast(T("fonts 文件夹里还没有字体：", "No fonts in ") + Plugin.FontsDir);
				}
				else
				{
					int num5 = list.IndexOf((string)f.Get(Plugin.Instance.CurrentStyle()));
					string next = list[(num5 >= 0) ? (((num5 + dir) % list.Count + list.Count) % list.Count) : 0];
					EditStyle((StyleProfile sp) =>
					{
						f.Set(sp, next);
					});
					ShowSettings(keepScroll: true);
				}
			};
			Pill((Transform)(object)parent, "◀", 0f, num, 40f, 30f, on: false, () =>
			{
				pick(-1);
			}, 16f);
			Label((Transform)(object)parent, f.Show(p, Chinese), 48f, num - 6f, w - 96f, 15f, Gold, (TextAlignmentOptions)514);
			Pill((Transform)(object)parent, "▶", w - 40f, num, 40f, 30f, on: false, () =>
			{
				pick(1);
			}, 16f);
			((Component)val).gameObject.SetActive(false);
		}
	}

	private void EditStyleQuiet(Action<StyleProfile> change)
	{
		if (Plugin.Instance.IsBuiltIn)
		{
			EditStyle(change);
			lookDirty = true;
		}
		else
		{
			change(Plugin.Instance.CurrentStyle());
			Plugin.Instance.StyleChanged();
			lookDirty = true;
		}
	}

	private void BuildCardLook()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected Obj, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		float num = 1000f;
		float y = 0f;
		string[] array = new string[5]
		{
			T("CD 转盘", "CD"),
			T("黑胶唱机", "Record"),
			T("封面卡片", "Cover card"),
			T("胶囊", "Pill"),
			T("只有文字", "Text only")
		};
		float num2 = (num - 32f) / 5f;
		for (int i = 0; i < array.Length; i++)
		{
			CardLook l = (CardLook)i;
			Pill((Transform)(object)lookRoot, array[i], (float)i * (num2 + 8f), y, num2, 44f, Plugin.CardStyle.Value == l, () =>
			{
				Plugin.CardStyle.Value = l;
				if (l == CardLook.Cd && Plugin.CardBar.Value == CardProgress.Arm)
				{
					Plugin.CardBar.Value = CardProgress.Ring;
				}
				if (l == CardLook.Vinyl && Plugin.CardBar.Value == CardProgress.Ring)
				{
					Plugin.CardBar.Value = CardProgress.Arm;
				}
				if (l != CardLook.Cd && l != CardLook.Vinyl && (Plugin.CardBar.Value == CardProgress.Ring || Plugin.CardBar.Value == CardProgress.Arm))
				{
					Plugin.CardBar.Value = CardProgress.Bar;
				}
				ShowSettings(keepScroll: true);
			}, 20f);
		}
		y += 60f;
		RowStep = 68f;
		float colW = (num - 40f) / 2f;
		int n = 0;
		Func<float> nx = () => (float)(n % 2) * (colW + 40f);
		Func<float> ny = () => y + (float)(n / 2) * RowStep;
		bool flag = Plugin.CardStyle.Value == CardLook.Cd || Plugin.CardStyle.Value == CardLook.Vinyl;
		Action<string, ConfigEntry<float>, float, float, Func<float, string>> action = (string name, ConfigEntry<float> e, float min, float max, Func<float, string> show) =>
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			RectTransform parent3 = Cell((Transform)(object)lookRoot, name, nx(), ny(), colW, RowStep - 8f);
			Label((Transform)(object)parent3, name, 0f, 0f, colW * 0.6f, 17f, Cream, (TextAlignmentOptions)4097);
			TextMeshProUGUI val = Label((Transform)(object)parent3, show(e.Value), colW * 0.4f, 0f, colW * 0.6f, 16f, Gold, (TextAlignmentOptions)4100);
			Bar((Transform)(object)parent3, 0f, 30f, colW, min, max, e.Value, (float num7) =>
			{
				e.Value = num7;
				((TMP_Text)val).text = show(num7);
			});
			n++;
		};
		Action<string, ConfigEntry<bool>> action2 = (string name, ConfigEntry<bool> e) =>
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			RectTransform parent3 = Cell((Transform)(object)lookRoot, name, nx(), ny(), colW, RowStep - 8f);
			Label((Transform)(object)parent3, name, 0f, 0f, colW - 90f, 17f, Cream, (TextAlignmentOptions)4097);
			Pill((Transform)(object)parent3, e.Value ? T("开", "On") : T("关", "Off"), colW - 76f, 0f, 76f, 28f, e.Value, () =>
			{
				e.Value = !e.Value;
				ShowSettings(keepScroll: true);
			}, 16f);
			n++;
		};
		RectTransform parent = Cell((Transform)(object)lookRoot, "progress", 0f, y, num, 60f);
		Label((Transform)(object)parent, T("进度显示", "Progress"), 0f, 0f, 300f, 17f, Cream, (TextAlignmentOptions)4097);
		string[] array2 = new string[5]
		{
			T("外圈环", "Ring"),
			T("下方横线", "Line"),
			T("唱臂", "Tonearm"),
			T("只显示时间", "Time only"),
			T("不显示", "None")
		};
		float num3 = (num - 24f) / 5f;
		for (int num4 = 0; num4 < array2.Length; num4++)
		{
			CardProgress v = (CardProgress)num4;
			Pill((Transform)(object)parent, array2[num4], (float)num4 * (num3 + 6f), 30f, num3, 30f, Plugin.CardBar.Value == v, () =>
			{
				Plugin.CardBar.Value = v;
				ShowSettings(keepScroll: true);
			}, 16f);
		}
		y += RowStep;
		if (flag)
		{
			action(T("封面占比", "Cover share"), Plugin.CardCover, 0.2f, 1f, Pct);
		}
		action(T("大小", "Size"), Plugin.CardSize, 0.6f, 1.6f, Pct);
		action(T("透明度", "Opacity"), Plugin.CardOpacity, 0.3f, 1f, Pct);
		if (flag || Plugin.CardStyle.Value == CardLook.Pill)
		{
			action(T("转速", "Spin"), Plugin.CardSpin, 0f, 3f, (float num7) => (!(num7 <= 0.01f)) ? (num7.ToString("0.0") + "×") : T("不转", "still"));
		}
		action(T("底板", "Backing"), Plugin.CardPlate, 0f, 0.9f, (float num7) => (!(num7 <= 0.01f)) ? Pct(num7) : T("无", "none"));
		RectTransform parent2 = Cell((Transform)(object)lookRoot, "accent", nx(), ny(), colW, RowStep - 8f);
		Label((Transform)(object)parent2, T("强调色", "Accent"), 0f, 0f, 300f, 17f, Cream, (TextAlignmentOptions)4097);
		string[] array3 = new string[3]
		{
			T("封面取色", "Cover"),
			T("白", "White"),
			T("金", "Gold")
		};
		float num5 = (colW - 12f) / 3f;
		for (int num6 = 0; num6 < 3; num6++)
		{
			CardAccent v2 = (CardAccent)num6;
			Pill((Transform)(object)parent2, array3[num6], (float)num6 * (num5 + 6f), 30f, num5, 30f, Plugin.CardColour.Value == v2, () =>
			{
				Plugin.CardColour.Value = v2;
				ShowSettings(keepScroll: true);
			}, 16f);
		}
		n++;
		action2(T("显示卡片", "Show the card"), Plugin.NowPlayingCard);
		action2(T("显示歌手", "Artist"), Plugin.CardArtist);
		action2(T("显示时间", "Time"), Plugin.CardTime);
		action2(T("长歌名滚动", "Scroll long titles"), Plugin.CardScroll);
	}

	private void UpdateLook(float dt)
	{
		bool lookPreview = LookPreview;
		Plugin instance = Plugin.Instance;
		int num;
		if (lookPreview)
		{
			num = ((lookMode == 1) ? 1 : 0);
			if (num != 0)
			{
				FilmThumbs();
				goto IL_002d;
			}
		}
		else
		{
			num = 0;
		}
		StopThumbs();
		goto IL_002d;
		IL_002d:
		if ((Object)(object)instance.Director != (Object)null)
		{
			instance.Director.Show = Plugin.ShowLyrics.Value && !lookPreview;
		}
		if (lookDirty && (Object)(object)lookRoot != (Object)null && !Input.GetMouseButton(0))
		{
			ShowSettings(keepScroll: true);
		}
		if (num != 0)
		{
			LivePreview();
		}
		else
		{
			StopLive();
		}
	}

	private static Camera StageCamera(string name, Vector3 at)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		Object.DontDestroyOnLoad((Object)val);
		val.transform.SetPositionAndRotation(at, Quaternion.identity);
		Camera val2 = val.AddComponent<Camera>();
		val2.clearFlags = (CameraClearFlags)2;
		val2.backgroundColor = StageSky;
		val2.fieldOfView = 20f;
		val2.nearClipPlane = 0.5f;
		val2.farClipPlane = 8f;
		val2.allowHDR = false;
		val2.useOcclusionCulling = false;
		val2.depth = -50f;
		((Behaviour)val2).enabled = false;
		return val2;
	}

	private static RenderTexture StageTarget(int w, int h, string name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		RenderTexture val = new RenderTexture(w, h, 24, (RenderTextureFormat)0, (RenderTextureReadWrite)0)
		{
			antiAliasing = 4,
			name = name
		};
		val.Create();
		return val;
	}

	private static void Frame(LyricText t, Camera c, float fillW, float fillH)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		float num = 8f * Mathf.Tan(c.fieldOfView * 0.5f * ((float)Math.PI / 180f));
		float num2 = Mathf.Min(num * c.aspect * fillW / Mathf.Max(0.0001f, t.LocalSize.x), num * fillH / Mathf.Max(0.0001f, t.LocalSize.y));
		((Component)t).transform.SetPositionAndRotation(((Component)c).transform.position + ((Component)c).transform.forward * 4f, ((Component)c).transform.rotation);
		((Component)t).transform.localScale = Vector3.one * num2;
	}

	private static StyleProfile ProfileOf(string id)
	{
		if (!id.StartsWith("@"))
		{
			return Plugin.Instance.Styles.Find(id);
		}
		return StylePresets.Find(id)?.Profile;
	}

	private void FilmThumbs()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Plugin instance = Plugin.Instance;
		if ((Object)(object)thumbText != (Object)null)
		{
			if (++thumbAge < 2)
			{
				thumbText.Animate(ThumbLyric.EndMs * 55 / 100);
				return;
			}
			Object.Destroy((Object)(object)((Component)thumbText).gameObject);
			thumbText = null;
			if ((Object)(object)thumbCam != (Object)null)
			{
				((Behaviour)thumbCam).enabled = false;
			}
			if (chipThumb.TryGetValue(thumbId, out var value) && (Object)(object)value != (Object)null)
			{
				value.texture = (Texture)(object)thumbs[thumbId];
				((Graphic)value).color = Color.white;
			}
			thumbId = null;
		}
		if (!Input.GetMouseButton(0) && (Object)(object)instance.Director != (Object)null)
		{
			string text = instance.CurrentStyleId();
			foreach (string item in instance.StyleIds())
			{
				StyleProfile styleProfile = ProfileOf(item);
				if (styleProfile != null)
				{
					string text2 = styleProfile.ToCode();
					if (!thumbSig.TryGetValue(item, out var value2) || !(value2 == text2) || !thumbs.TryGetValue(item, out var value3) || !((Object)(object)value3 != (Object)null) || !value3.IsCreated())
					{
						thumbSig[item] = text2;
						Film(item, styleProfile, item != text);
						return;
					}
				}
			}
		}
		if (thumbRestore)
		{
			thumbRestore = false;
			instance.ApplySettings();
		}
	}

	private void Film(string id, StyleProfile sp, bool other)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		Plugin instance = Plugin.Instance;
		if (other)
		{
			instance.StyleOverride = sp;
			try
			{
				instance.ApplySettings();
			}
			finally
			{
				instance.StyleOverride = null;
			}
			thumbRestore = true;
		}
		else if (thumbRestore)
		{
			thumbRestore = false;
			instance.ApplySettings();
		}
		if ((Object)(object)thumbCam == (Object)null)
		{
			thumbCam = StageCamera("IM style thumbnails", StageAt + new Vector3(60f, 0f, 0f));
		}
		if (!thumbs.TryGetValue(id, out var value) || (Object)(object)value == (Object)null || !value.IsCreated())
		{
			value = StageTarget(352, 128, "IM thumb " + id);
			thumbs[id] = value;
		}
		thumbCam.targetTexture = value;
		GameObject val = new GameObject("IM style thumbnail");
		thumbText = val.AddComponent<LyricText>();
		thumbText.Setup(ThumbLyric, instance.Director.Style);
		thumbText.BuildAll();
		thumbText.FadeAlpha = 1f;
		Frame(thumbText, thumbCam, 0.86f, 0.8f);
		thumbText.Animate(ThumbLyric.EndMs * 55 / 100);
		thumbId = id;
		thumbAge = 0;
		((Behaviour)thumbCam).enabled = true;
	}

	private void StopThumbs()
	{
		if ((Object)(object)thumbText != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)thumbText).gameObject);
			thumbText = null;
			thumbSig.Remove(thumbId ?? "");
			thumbId = null;
		}
		if ((Object)(object)thumbCam != (Object)null)
		{
			((Behaviour)thumbCam).enabled = false;
		}
		if (thumbRestore)
		{
			thumbRestore = false;
			Plugin.Instance.ApplySettings();
		}
	}

	private void LivePreview()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected Obj, but got Unknown
		Plugin instance = Plugin.Instance;
		if ((Object)(object)instance.Director == (Object)null)
		{
			return;
		}
		if ((Object)(object)liveBox == (Object)null)
		{
			liveBox = Cell((Transform)(object)panel, "LivePreview", 256f, 96f, 1000f, 190f);
			liveGroup = ((Component)liveBox).gameObject.AddComponent<CanvasGroup>();
			liveGroup.blocksRaycasts = false;
			liveGroup.interactable = false;
			Image val = ((Component)liveBox).gameObject.AddComponent<Image>();
			MakeShapes();
			val.sprite = sRound;
			val.type = (Image.Type)1;
			val.pixelsPerUnitMultiplier = 2.4f;
			((Graphic)val).color = new Color(0.08f, 0.075f, 0.065f, 0.94f);
			((Graphic)val).raycastTarget = false;
			RawImage val2 = new GameObject("Picture", new Type[1] { typeof(RectTransform) }).AddComponent<RawImage>();
			RectTransform rectTransform = ((Graphic)val2).rectTransform;
			((Transform)rectTransform).SetParent((Transform)(object)liveBox, false);
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = new Vector2(5f, 5f);
			rectTransform.offsetMax = new Vector2(-5f, -5f);
			((Graphic)val2).raycastTarget = false;
			int w = Mathf.RoundToInt(1485f);
			int h = Mathf.RoundToInt(270f);
			liveRT = StageTarget(w, h, "IM live preview");
			val2.texture = (Texture)(object)liveRT;
			Label((Transform)(object)liveBox, T("实时预览 · 和游戏里同一套画法", "Live preview · drawn as in the game"), 16f, 10f, 360f, 13f, new Color(Cream.r, Cream.g, Cream.b, 0.6f), (TextAlignmentOptions)4097);
		}
		((Component)liveBox).gameObject.SetActive(true);
		liveGroup.alpha = (((Object)(object)group != (Object)null) ? group.alpha : 1f);
		if ((Object)(object)liveCam == (Object)null)
		{
			liveCam = StageCamera("IM style preview", StageAt);
		}
		liveCam.targetTexture = liveRT;
		((Behaviour)liveCam).enabled = true;
		if (thumbRestore)
		{
			if ((Object)(object)live != (Object)null)
			{
				((Component)live).gameObject.SetActive(false);
			}
			return;
		}
		LyricStyle style = instance.Director.Style;
		if ((Object)(object)live == (Object)null || liveVersion != style.Version || (Object)(object)liveFont != (Object)(object)LyricText.Font)
		{
			if ((Object)(object)live != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)live).gameObject);
			}
			GameObject val3 = new GameObject("IM live preview");
			live = val3.AddComponent<LyricText>();
			live.Setup(DemoLyric, style);
			live.BuildAll();
			live.FadeAlpha = 1f;
			liveVersion = style.Version;
			liveFont = LyricText.Font;
			if (liveT0 <= 0f)
			{
				liveT0 = UnityEngine.Time.unscaledTime;
			}
		}
		((Component)live).gameObject.SetActive(true);
		Frame(live, liveCam, 0.82f, 0.78f);
		float num = (float)DemoLyric.EndMs + 2200f;
		float num2 = Mathf.Repeat((UnityEngine.Time.unscaledTime - liveT0) * 1000f, num) - 500f;
		live.Animate((long)num2);
	}

	private void StopLive()
	{
		if ((Object)(object)liveBox != (Object)null && ((Component)liveBox).gameObject.activeSelf)
		{
			((Component)liveBox).gameObject.SetActive(false);
		}
		if ((Object)(object)liveCam != (Object)null)
		{
			((Behaviour)liveCam).enabled = false;
		}
		if ((Object)(object)live != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)live).gameObject);
			live = null;
		}
	}

	private void BuildNow()
	{
		nowRoot = Cell((Transform)(object)panel, "Now", 256f, 100f, 1000f, 576f);
		((Component)nowRoot).gameObject.SetActive(false);
	}

	private string NowStamp()
	{
		Plugin instance = Plugin.Instance;
		MusicPlayer player = instance.Player;
		SystemPlayer system = instance.System;
		return follow + "/" + player.Following + "/" + ((player.Current != null) ? (player.Current.Uid + player.Current.Name) : "") + "/" + ((player.CurrentLyrics != null) ? player.CurrentLyrics.GetHashCode() : 0) + "/" + player.FollowPick + "/" + player.FollowHits.Count + "/" + player.FollowSearching + "/" + player.FollowApp + "/" + system.Version + "/" + system.Problem + "/" + system.HasTimeline + "/" + Plugin.AppOffsets.Value + "/" + Plugin.FollowOffset.Value + "/" + Plugin.PreferredApp.Value + "/" + Plugin.FollowAnyApp.Value + "/" + player.Queue.Count + "/" + player.Index;
	}

	private void ShowNow()
	{
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected Obj, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Expected Obj, but got Unknown
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Expected Obj, but got Unknown
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Expected Obj, but got Unknown
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Expected Obj, but got Unknown
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)nowRoot == (Object)null)
		{
			return;
		}
		nowStamp = NowStamp();
		Clear((Transform)(object)nowRoot);
		nowLines.Clear();
		nowLyrics = null;
		nowLine = -1;
		nowLyrView = null;
		nowCover = null;
		((TMP_Text)status).text = "";
		Plugin instance = Plugin.Instance;
		MusicPlayer mp = instance.Player;
		SystemPlayer system = instance.System;
		NowHeader();
		if (follow && system.Problem.Length > 0 && !system.Running)
		{
			Center(nowRoot, "monitor", T("监听用不了", "Listening isn't available"), BridgeMissing ? T("这个版本没有附带监听需要的辅助程序，后续版本会补上", "This version ships without the helper that listening needs; a later version brings it back") : (system.Problem + "\n" + T("老版本的网易云 / QQ音乐 / 酷狗还能靠读窗口标题识别", "Older Chinese clients can still be read from their window title")));
			Pill((Transform)(object)nowRoot, T("回到游戏内播放", "Play in the game"), 410f, NowH / 2f + 70f, 180f, 42f, on: true, () =>
			{
				SetFollow(on: false);
			}, 16f);
			return;
		}
		if (follow && !mp.Following)
		{
			Center(nowRoot, "monitor", T("等电脑上的播放器开始放歌", "Waiting for a player on this PC"), T("在任何音乐软件里放一首就行，不用别的设置", "Just play a song in any music app"), -150f);
			AppList(nowRoot, 220f, NowH / 2f - 40f, 560f);
			return;
		}
		Track current = mp.Current;
		if (current == null && !AnyLoggedIn())
		{
			Welcome();
			return;
		}
		if (current == null)
		{
			Center(nowRoot, "disc", T("还没有在放歌", "Nothing playing"), T("去「发现」挑个歌单，或者搜一首", "Pick a playlist in Discover, or search for a song"));
			Pill((Transform)(object)nowRoot, T("去搜一首", "Search"), 430f, NowH / 2f + 60f, 140f, 42f, on: true, () =>
			{
				SetTab(0);
			}, 16f);
			return;
		}
		RectTransform val = Cell((Transform)(object)nowRoot, "Cover", 0f, 0f, 300f, 300f);
		nowCover = ((Component)val).gameObject.AddComponent<RawImage>();
		((Graphic)nowCover).raycastTarget = false;
		Fit(Label((Transform)(object)nowRoot, current.Name, 0f, 314f, 300f, 26f, White, (TextAlignmentOptions)4097), 18f);
		Label((Transform)(object)nowRoot, current.Artists + ((current.Album.Length > 0) ? (" · " + current.Album) : ""), 0f, 350f, 300f, 15f, Faded, (TextAlignmentOptions)4097);
		string text;
		if (mp.LyricsSource == "matched-yrc")
		{
			text = T("逐字歌词（已匹配）", "word timing (matched)");
		}
		else if (mp.LyricsSource.EndsWith("-yrc"))
		{
			text = T("逐字歌词", "word timing");
		}
		else
		{
			text = (mp.LyricsSource.EndsWith("-lrc") ? T("整行歌词", "line timing") : T("没有歌词", "no lyrics"));
		}
		string text2;
		if (mp.Following)
		{
			text2 = T("跟随 ", "Following ") + SystemPlayer.AppName(mp.FollowApp);
		}
		else
		{
			text2 = ((current.Source.Length > 0) ? (T("来自 ", "From ") + Sources.Name(current.Source, Chinese)) : "");
		}
		Label((Transform)(object)nowRoot, text2 + ((text2.Length > 0) ? " · " : "") + text, 0f, 376f, 300f, 13f, Gold, (TextAlignmentOptions)4097);
		string artist = current.Artists.Split(new char[4] { '/', '、', ',', '·' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
		float num = 0f;
		Button val2 = Pill((Transform)(object)nowRoot, artist, num, 406f, Mathf.Min(170f, 52f + (float)artist.Length * 16f), 36f, on: false, () =>
		{
			Search(artist);
		}, 15f);
		num += ((RectTransform)((Component)val2).transform).sizeDelta.x + 8f;
		Pill((Transform)(object)nowRoot, T("歌词样式", "Lyric style"), num, 406f, 116f, 36f, on: false, () =>
		{
			SetTab(4);
			SetLookMode(1);
		}, 15f);
		float num2 = NowTool(mp, system, build: false);
		float num3 = (mp.Following ? 30f : 50f);
		float num4 = NowH - num2 - num3 - 16f;
		nowLyrView = Cell((Transform)(object)nowRoot, "Lyrics", 334f, 0f, 666f, num4);
		((Component)nowLyrView).gameObject.AddComponent<RectMask2D>();
		nowLyrContent = Cell((Transform)(object)nowLyrView, "Lines", 0f, 0f, 666f, 10f);
		nowLyrics = mp.CurrentLyrics;
		if (nowLyrics != null && nowLyrics.Lines.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num5 = Mathf.Min(nowLyrics.Lines.Count, 300);
			for (int num6 = 0; num6 < num5; num6++)
			{
				stringBuilder.Append(nowLyrics.Lines[num6].Text);
			}
			Plugin.PreloadGlyphs(font, stringBuilder.ToString());
			for (int num7 = 0; num7 < num5; num7++)
			{
				LyricLine lyricLine = nowLyrics.Lines[num7];
				RectTransform val3 = Cell((Transform)(object)nowLyrContent, "Line", 0f, (float)num7 * 56f, 666f, 56f);
				Image val4 = ((Component)val3).gameObject.AddComponent<Image>();
				((Graphic)val4).color = new Color(0f, 0f, 0f, 0.001f);
				Button val5 = ((Component)val3).gameObject.AddComponent<Button>();
				((Selectable)val5).targetGraphic = (Graphic)(object)val4;
				Navigation navigation = default;
				navigation.mode = (Navigation.Mode)0;
				((Selectable)val5).navigation = navigation;
				long at = lyricLine.TimeMs;
				((UnityEvent)val5.onClick).AddListener((UnityAction)(() =>
				{
					if (mp.Following)
					{
						Toast(T("跟随时进度由 ", "While following, ") + SystemPlayer.AppName(mp.FollowApp) + T(" 控制，去那边拖", " controls the position"));
					}
					else
					{
						mp.Seek(Math.Max(0L, at));
					}
				}));
				TextMeshProUGUI item = Label((Transform)(object)val3, (lyricLine.Text.Length > 0) ? lyricLine.Text : "♪", 10f, 6f, 646f, 25f, A(Cream, 0.32f), (TextAlignmentOptions)4097);
				nowLines.Add(item);
			}
			nowLyrContent.sizeDelta = new Vector2(666f, (float)num5 * 56f);
		}
		else
		{
			Label((Transform)(object)nowLyrView, mp.FollowSearching ? T("正在找歌词…", "Finding lyrics…") : T("这首歌没有歌词", "No lyrics for this song"), 10f, num4 / 2f - 20f, 400f, 22f, Faded, (TextAlignmentOptions)4097);
		}
		NowTool(mp, system, build: true, num4 + 8f);
		float num8 = NowH - num3 + 6f;
		if (mp.Following)
		{
			Label((Transform)(object)nowRoot, T("下一首由 ", "The next song is up to ") + SystemPlayer.AppName(mp.FollowApp) + T(" 决定 · 在别的页点任何一首歌就回到游戏内播放", " · click any song elsewhere to play in the game"), 334f, num8, 666f, 13f, Faded, (TextAlignmentOptions)4097);
		}
		else
		{
			Label((Transform)(object)nowRoot, T("接下来", "Up next"), 334f, num8 + 6f, 60f, 13f, Faded, (TextAlignmentOptions)4097);
			float num9 = 398f;
			float num10 = 172f;
			for (int num11 = 1; num11 <= 3; num11++)
			{
				if (mp.Queue.Count <= 1)
				{
					break;
				}
				int qi = (mp.Index + num11) % mp.Queue.Count;
				if (qi == mp.Index)
				{
					break;
				}
				Track track = mp.Queue[qi];
				TextMeshProUGUI componentInChildren = ((Component)Pill((Transform)(object)nowRoot, "", num9, num8, num10, 40f, on: false, () =>
				{
					mp.PlayIndex(qi);
				}, 14f)).GetComponentInChildren<TextMeshProUGUI>();
				((TMP_Text)componentInChildren).alignment = (TextAlignmentOptions)4097;
				((TMP_Text)componentInChildren).text = track.Name + "  <size=75%><color=#9E9A88>" + track.Artists + "</color></size>";
				((TMP_Text)componentInChildren).rectTransform.offsetMin = new Vector2(14f, 0f);
				num9 += num10 + 8f;
			}
			Pill((Transform)(object)nowRoot, T("队列 ›", "Queue ›"), 930f, num8, 70f, 40f, on: false, () =>
			{
				SetTab(3);
			}, 14f);
		}
		nowScroll = -1f;
		UpdateNow(0f);
	}

	private void NowHeader()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		float num = 1024f;
		float x = num - 300f;
		Pill((Transform)(object)headRight, T("游戏内", "In game"), x, 22f, 120f, 40f, !follow, () =>
		{
			SetFollow(on: false);
		}, 16f);
		Pill((Transform)(object)headRight, T("电脑上的播放器", "PC player"), x + 124f, 22f, 176f, 40f, follow, () =>
		{
			SetFollow(on: true);
		}, 16f);
		Label((Transform)(object)headRight, T("谁来放歌", "Who plays"), x - 84f, 26f, 76f, 14f, Faded, (TextAlignmentOptions)4100);
		if (!follow)
		{
			return;
		}
		MusicPlayer player = Plugin.Instance.Player;
		string text = Plugin.PreferredApp.Value ?? "";
		string text2;
		if (player.Following)
		{
			text2 = SystemPlayer.AppName(player.FollowApp);
		}
		else
		{
			text2 = ((text.Length > 0) ? SystemPlayer.AppName(text) : T("等待播放器", "waiting"));
		}
		((UnityEvent)Pill((Transform)(object)headRight, text2 + ((text.Length == 0) ? T(" · 自动", " · auto") : "") + "  ›", x - 330f, 22f, 230f, 40f, on: false, null, 15f).onClick).AddListener((UnityAction)(() =>
		{
			ShowPop(232f + x - 330f, 66f, 380f, up: false, (RectTransform r) => AppMenu(r));
		}));
	}

	private float AppMenu(RectTransform r)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected Obj, but got Unknown
		SystemPlayer system = Plugin.Instance.System;
		string text = Plugin.PreferredApp.Value ?? "";
		float num = 6f;
		Label((Transform)(object)r, T("检测到的播放器", "Players found"), 16f, num, 300f, 13f, Faded, (TextAlignmentOptions)4097);
		num += 26f;
		float y = num;
		string text2 = T("自动", "Auto");
		string hint = T("谁在播放听谁", "whoever plays");
		bool flag = text.Length == 0;
		UnityAction val = _003C_003Ec._003C_003E9__373_0;
		if (val == null)
		{
			UnityAction val2 = () =>
			{
				Plugin.PreferredApp.Value = "";
			};
			_003C_003Ec._003C_003E9__373_0 = val2;
			val = val2;
		}
		num = PopItem(r, y, "refresh", text2, hint, flag, val);
		foreach (SystemPlayer.AppInfo app in system.Apps)
		{
			string id = app.Id;
			bool mine = string.Equals(text, id, StringComparison.OrdinalIgnoreCase);
			num = PopItem(r, num, "monitor", SystemPlayer.AppName(id), app.Playing ? T("播放中", "playing") : T("已暂停", "paused"), mine, () =>
			{
				Plugin.PreferredApp.Value = (mine ? "" : id);
			});
		}
		if (system.Apps.Count == 0)
		{
			Label((Transform)(object)r, T("还没有发现播放器", "No player found yet"), 16f, num + 6f, 340f, 14f, Faded, (TextAlignmentOptions)4097);
			num += 36f;
		}
		Box((Transform)(object)r, Line, new Vector2(0.5f, 1f), new Vector2(0f, 0f - num - 4f), new Vector2(r.sizeDelta.x - 20f, 1f));
		num += 8f;
		bool any = Plugin.FollowAnyApp.Value;
		num = PopItem(r, num, any ? "check" : "plus", T("监听任何程序", "Any program"), T("浏览器、视频也算", "browsers, video too"), any, () =>
		{
			Plugin.FollowAnyApp.Value = !any;
		});
		return num + 6f;
	}

	private void AppList(RectTransform parent, float x, float y, float w)
	{
		SystemPlayer system = Plugin.Instance.System;
		string text = Plugin.PreferredApp.Value ?? "";
		Action<string, string, string, bool, Action> action = (string name, string hint, string state, bool on, Action click) =>
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			Button val = Pill((Transform)(object)parent, "", x, y, w, 50f, on, () =>
			{
				click();
			}, 16f);
			TextMeshProUGUI componentInChildren = ((Component)val).GetComponentInChildren<TextMeshProUGUI>();
			((TMP_Text)componentInChildren).alignment = (TextAlignmentOptions)4097;
			((TMP_Text)componentInChildren).rectTransform.offsetMin = new Vector2(18f, 0f);
			((TMP_Text)componentInChildren).text = name + "   <size=75%><color=#9E9A88>" + hint + "</color></size>";
			Label((Transform)(RectTransform)((Component)val).transform, state, w - 130f, 12f, 112f, 13f, on ? Gold : Faded, (TextAlignmentOptions)4100);
			y += 56f;
		};
		action(T("自动", "Auto"), T("谁在播放就听谁", "whoever is playing"), (text.Length == 0) ? "✓" : "", text.Length == 0, () =>
		{
			Plugin.PreferredApp.Value = "";
		});
		foreach (SystemPlayer.AppInfo app in system.Apps)
		{
			string id = app.Id;
			bool mine = string.Equals(text, id, StringComparison.OrdinalIgnoreCase);
			action(SystemPlayer.AppName(id), app.Title + ((app.Artist.Length > 0) ? (" — " + app.Artist) : ""), (app.Playing ? T("播放中", "playing") : T("已暂停", "paused")) + (mine ? " ✓" : ""), mine, () =>
			{
				Plugin.PreferredApp.Value = (mine ? "" : id);
			});
		}
		bool any = Plugin.FollowAnyApp.Value;
		action(T("监听任何程序", "Any program"), T("浏览器、视频播放器也算", "browsers and video players too"), any ? T("开", "on") : T("关", "off"), any, () =>
		{
			Plugin.FollowAnyApp.Value = !any;
		});
	}

	private float NowTool(MusicPlayer mp, SystemPlayer sys, bool build, float y = 0f)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Expected Obj, but got Unknown
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Expected Obj, but got Unknown
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected Obj, but got Unknown
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		float num = 666f;
		if (!mp.Following)
		{
			if (!build)
			{
				return 48f;
			}
			Rounded((Transform)(object)nowRoot, "Tool", 334f, y, num, 48f, Plate, 12f);
			string text;
			if (mp.LyricsSource.EndsWith("-yrc"))
			{
				text = T("逐字歌词", "word timing");
			}
			else
			{
				text = (mp.LyricsSource.EndsWith("-lrc") ? T("整行歌词", "line timing") : T("没有歌词", "no lyrics"));
			}
			Label((Transform)(object)nowRoot, T("歌词  ", "Lyrics  ") + "<color=#FDF8F2>" + ((mp.Current != null && mp.Current.Source.Length > 0) ? (Sources.Name(mp.Current.Source, Chinese) + " · ") : "") + text + "</color>", 350f, y + 10f, 300f, 14f, Faded, (TextAlignmentOptions)4097);
			Label((Transform)(object)nowRoot, T("游戏内放歌，歌词和声音本来就对齐", "In-game songs are already in time"), 334f + num - 336f, y + 12f, 320f, 12f, A(Faded, 0.8f), (TextAlignmentOptions)4100);
			return 48f;
		}
		bool flag = !sys.HasTimeline;
		float num2 = 104f + (flag ? 30f : 0f);
		if (!build)
		{
			return num2;
		}
		Rounded((Transform)(object)nowRoot, "Tool", 334f, y, num, num2, Plate, 12f);
		string name = SystemPlayer.AppName(mp.FollowApp);
		float num3 = 350f;
		float num4 = y + 10f;
		Label((Transform)(object)nowRoot, T("歌词版本", "Version"), num3, num4 + 4f, 70f, 13f, Faded, (TextAlignmentOptions)4097);
		if (mp.FollowSearching)
		{
			Label((Transform)(object)nowRoot, T("正在网易云、QQ音乐、酷狗、LRCLIB 找…", "Looking on NetEase, QQ Music, KuGou, LRCLIB…"), num3 + 76f, num4 + 4f, 420f, 14f, Gold, (TextAlignmentOptions)4097);
		}
		else if (mp.FollowHits.Count > 0)
		{
			LyricsHit lyricsHit = mp.FollowHits[Mathf.Clamp(mp.FollowPick, 0, mp.FollowHits.Count - 1)];
			int n = mp.FollowHits.Count;
			IconBtn((Transform)(object)nowRoot, "left", num3 + 74f, num4, 34f, Cream, () =>
			{
				for (int i = 0; i < n - 1; i++)
				{
					mp.NextFollowVersion();
				}
			}, Chip, 0.45f);
			Label((Transform)(object)nowRoot, LyricsSearch.SourceName(lyricsHit.Source, Chinese) + " · " + lyricsHit.Track.Name + " — " + lyricsHit.Track.Artists + "  <color=#9E9A88>" + (mp.FollowPick + 1) + "/" + n + "</color>", num3 + 114f, num4 + 4f, num - 300f, 14f, Gold, (TextAlignmentOptions)4097);
			IconBtn((Transform)(object)nowRoot, "right", num3 + num - 220f, num4, 34f, Cream, () =>
			{
				mp.NextFollowVersion();
			}, Chip, 0.45f);
		}
		else
		{
			Label((Transform)(object)nowRoot, T("没找到歌词", "No lyrics found"), num3 + 76f, num4 + 4f, 300f, 14f, Faded, (TextAlignmentOptions)4097);
		}
		Pill((Transform)(object)nowRoot, T("重新匹配", "Match again"), 334f + num - 124f, num4, 108f, 34f, on: false, () =>
		{
			mp.Rematch();
		}, 14f);
		num4 += 48f;
		long num5 = Plugin.AppOffsetOf(mp.FollowApp);
		long num6 = (long)Mathf.Round(Plugin.FollowOffset.Value * 1000f);
		Label((Transform)(object)nowRoot, T("歌词比声音慢就点 +", "Lyrics late? press +"), num3, num4 + 6f, 140f, 12f, Faded, (TextAlignmentOptions)4097);
		float num7 = Stepper(nowRoot, num3 + 146f, num4, name, num5, (long ms) =>
		{
			Plugin.SetAppOffset(mp.FollowApp, ms);
		});
		num7 = Stepper(nowRoot, num7 + 14f, num4, T("所有播放器", "All apps"), num6, (long ms) =>
		{
			Plugin.FollowOffset.Value = (float)ms / 1000f;
		});
		if (num5 != 0L || num6 != 0L)
		{
			Pill((Transform)(object)nowRoot, T("归零", "Reset"), num7 + 10f, num4 + 2f, 64f, 32f, on: false, () =>
			{
				Plugin.SetAppOffset(mp.FollowApp, 0L);
				Plugin.FollowOffset.Value = 0f;
			}, 13f);
		}
		if (flag)
		{
			Label((Transform)(object)nowRoot, "<color=#F1C100>" + T("这个播放器不报告进度：歌词从切歌那一刻开始计时，中途开始监听的这首可能对不上，下一首就准了", "This player reports no position: lyrics time from the song change, so a song joined midway may be off") + "</color>", num3, num4 + 44f, num - 32f, 12f, Faded, (TextAlignmentOptions)4097);
		}
		return num2;
	}

	private static string Shift(long ms)
	{
		if (ms != 0L)
		{
			return ((ms > 0) ? T("提前 ", "") : T("推后 ", "")) + ((float)Math.Abs(ms) / 1000f).ToString("0.0") + T(" 秒", " s") + ((ms > 0) ? T("", " early") : T("", " late"));
		}
		return T("对齐", "in time");
	}

	private float Stepper(RectTransform parent, float x, float y, string name, long ms, Action<long> set)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		TextMeshProUGUI val = Label((Transform)(object)parent, name, x, y + 6f, 140f, 13f, Cream, (TextAlignmentOptions)4097);
		float num = Mathf.Min(140f, ((TMP_Text)val).GetPreferredValues(name).x + 6f);
		((TMP_Text)val).rectTransform.sizeDelta = new Vector2(num, ((TMP_Text)val).rectTransform.sizeDelta.y);
		x += num + 6f;
		Rounded((Transform)(object)parent, "Step", x, y, 160f, 36f, Chip);
		IconBtn((Transform)(object)parent, "minus", x + 2f, y + 2f, 32f, Cream, () =>
		{
			set(Math.Max(-5000L, ms - 100));
		});
		Label((Transform)(object)parent, Shift(ms), x + 34f, y + 6f, 92f, 13f, (ms == 0L) ? Faded : Gold, (TextAlignmentOptions)514);
		IconBtn((Transform)(object)parent, "plus", x + 126f, y + 2f, 32f, Cream, () =>
		{
			set(Math.Min(5000L, ms + 100));
		});
		return x + 160f;
	}

	private void Center(RectTransform parent, string icon, string title, string note, float dy = 0f)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		float num = NowH / 2f + dy;
		IconImg((Transform)(object)parent, icon, 478f, num - 110f, 44f, Faded);
		Label((Transform)(object)parent, title, 0f, num - 54f, 1000f, 24f, Cream, (TextAlignmentOptions)514);
		TextMeshProUGUI val = Label((Transform)(object)parent, note, 60f, num - 18f, 880f, 15f, Faded, (TextAlignmentOptions)514);
		((TMP_Text)val).textWrappingMode = (TextWrappingModes)1;
		((TMP_Text)val).rectTransform.sizeDelta = new Vector2(880f, 60f);
	}

	private void UpdateNow(float dt)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		if (!Open || tab != 5 || (Object)(object)nowRoot == (Object)null)
		{
			return;
		}
		if (UnityEngine.Time.frameCount % 10 == 0 && NowStamp() != nowStamp)
		{
			ShowNow();
			return;
		}
		Plugin instance = Plugin.Instance;
		MusicPlayer player = instance.Player;
		if ((Object)(object)nowCover != (Object)null)
		{
			Texture val = (Texture)(object)(((Object)(object)instance.Cover != (Object)null && player.Current != null && instance.CoverKey == player.Current.CoverUrl) ? instance.Cover : null);
			if ((Object)(object)nowCover.texture != (Object)(object)val)
			{
				nowCover.texture = val;
			}
			((Graphic)nowCover).color = (Color)(((Object)(object)val != (Object)null) ? Color.white : new Color(1f, 1f, 1f, 0.08f));
		}
		if (nowLyrics == null || nowLines.Count == 0 || (Object)(object)nowLyrView == (Object)null)
		{
			return;
		}
		long positionMs = player.PositionMs;
		int num = -1;
		for (int i = 0; i < nowLines.Count && nowLyrics.Lines[i].TimeMs <= positionMs; i++)
		{
			num = i;
		}
		if (num != nowLine)
		{
			if (nowLine >= 0 && nowLine < nowLines.Count)
			{
				((Graphic)nowLines[nowLine]).color = A(Cream, 0.32f);
				((TMP_Text)nowLines[nowLine]).fontSize = 25f;
			}
			if (num >= 0)
			{
				((Graphic)nowLines[num]).color = White;
				((TMP_Text)nowLines[num]).fontSize = 30f;
			}
			nowLine = num;
		}
		float num2 = Mathf.Max(0f, (float)Mathf.Max(0, num) * 56f + 28f - nowLyrView.sizeDelta.y / 2f);
		nowScroll = ((nowScroll < 0f) ? num2 : Mathf.Lerp(nowScroll, num2, 1f - Mathf.Exp((0f - dt) * 9f)));
		nowLyrContent.anchoredPosition = new Vector2(0f, nowScroll);
	}

	internal void NudgeFollow(int dir)
	{
		MusicPlayer mp = Plugin.Instance.Player;
		if (!mp.Following)
		{
			Toast(T("游戏内放歌，歌词和声音本来就对齐，不用调", "In-game songs are already in time"));
			return;
		}
		long ms = Math.Max(-5000L, Math.Min(5000L, Plugin.AppOffsetOf(mp.FollowApp) + dir * 100));
		Plugin.SetAppOffset(mp.FollowApp, ms);
		string text = SystemPlayer.AppName(mp.FollowApp);
		Toast(text + T(" 的歌词：", ": lyrics ") + Shift(ms), T("撤回", "Undo"), () =>
		{
			Plugin.SetAppOffset(mp.FollowApp, ms - dir * 100);
		});
	}

	private Vector2 MousePanel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = default;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, (Vector2)(Input.mousePosition), (Camera)null, out val);
		return new Vector2(val.x + 640f, 400f - val.y);
	}

	private void RowActions(RowRef r, Track t, int k, bool queue)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		RectTransform val = (RectTransform)((Component)r.B).transform;
		RectTransform val2 = Node((Transform)val, "Acts");
		Vector2 anchorMin = (val2.anchorMax = new Vector2(1f, 0.5f));
		val2.anchorMin = anchorMin;
		val2.pivot = new Vector2(1f, 0.5f);
		val2.anchoredPosition = new Vector2(-8f, 0f);
		val2.sizeDelta = new Vector2(116f, 36f);
		CanvasGroup val4 = ((Component)val2).gameObject.AddComponent<CanvasGroup>();
		val4.alpha = 0f;
		_ = Plugin.Instance.Player;
		IconBtn((Transform)(object)val2, "play", 0f, 0f, 36f, Cream, () =>
		{
			((UnityEvent)r.B.onClick).Invoke();
		}, Chip, 0.42f);
		IconBtn((Transform)(object)val2, "upnext", 40f, 0f, 36f, Cream, () =>
		{
			PlayNext(t);
		}, Chip, 0.48f);
		if (queue)
		{
			IconBtn((Transform)(object)val2, "x", 80f, 0f, 36f, Cream, () =>
			{
				RemoveQ(k);
			}, Chip, 0.46f);
		}
		else
		{
			IconBtn((Transform)(object)val2, "more", 80f, 0f, 36f, Cream, () =>
			{
				TrackMenu(t, -1);
			}, Chip);
		}
		RowHover rowHover = ((Component)val).gameObject.AddComponent<RowHover>();
		rowHover.Acts = val4;
		rowHover.Picked = () => selRow >= 0 && selRow < rows.Count && rows[selRow] == r;
		r.Acts = val4;
	}

	private void TrackMenu(Track t, int queueIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = MousePanel();
		string artist = t.Artists.Split(new char[3] { '/', '、', ',' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
		UnityAction val3 = default;
		UnityAction val6 = default;
		UnityAction val8 = default;
		UnityAction val10 = default;
		ShowPop(val.x, val.y, 280f, up: false, (RectTransform r) =>
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_00a8: Expected Obj, but got Unknown
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Expected Obj, but got Unknown
			//IL_00f4: Expected Obj, but got Unknown
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Expected Obj, but got Unknown
			//IL_015a: Expected Obj, but got Unknown
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Expected Obj, but got Unknown
			//IL_01af: Expected Obj, but got Unknown
			float y = 6f;
			int k = shown.IndexOf(t);
			y = PopItem(r, y, "play", T("播放", "Play"), "Enter", on: false, () =>
			{
				if (k >= 0 && k < rows.Count)
				{
					((UnityEvent)rows[k].B.onClick).Invoke();
				}
			});
			PlayerPanel playerPanel = this;
			float y2 = y;
			string text = T("下一首播放", "Play next");
			UnityAction val2 = val3;
			if (val2 == null)
			{
				val3 = () =>
				{
					PlayNext(t);
				};
				UnityAction val4 = val3;
				val3 = val3;
				val2 = val4;
			}
			y = playerPanel.PopItem(r, y2, "upnext", text, "Shift+Enter", on: false, val2);
			PlayerPanel playerPanel2 = this;
			float y3 = y;
			string text2 = T("加到队列末尾", "Add to the end");
			UnityAction val5 = val6;
			if (val5 == null)
			{
				val6 = () =>
				{
					AddEnd(t);
				};
				UnityAction val4 = val6;
				val6 = val6;
				val5 = val4;
			}
			y = playerPanel2.PopItem(r, y3, "plus", text2, "", on: false, val5);
			PlayerPanel playerPanel3 = this;
			float y4 = y;
			string text3 = T("搜索「", "Search \"") + artist + T("」", "\"");
			UnityAction val7 = val8;
			if (val7 == null)
			{
				val8 = () =>
				{
					Search(artist);
				};
				UnityAction val4 = val8;
				val8 = val8;
				val7 = val4;
			}
			y = playerPanel3.PopItem(r, y4, "search", text3, "", on: false, val7);
			if (queueIndex >= 0)
			{
				PlayerPanel playerPanel4 = this;
				float y5 = y;
				string text4 = T("从队列删除", "Remove from queue");
				UnityAction val9 = val10;
				if (val9 == null)
				{
					val10 = () =>
					{
						RemoveQ(queueIndex);
					};
					UnityAction val4 = val10;
					val10 = val10;
					val9 = val4;
				}
				y = playerPanel4.PopItem(r, y5, "x", text4, "", on: false, val9);
			}
			return y + 6f;
		});
	}

	private void PlayNext(Track t)
	{
		MusicPlayer player = Plugin.Instance.Player;
		bool flag = player.Queue.Count == 0 || player.Current == null || player.Following;
		List<Track> snap = new List<Track>(player.Queue);
		int idx = player.Index;
		if (follow & flag)
		{
			SetFollow(on: false);
		}
		player.PlayNext(t);
		if (!flag)
		{
			Toast(T("下一首播放：", "Up next: ") + t.Name, T("撤销", "Undo"), () =>
			{
				UndoQueue(snap, idx);
			});
		}
		if (tab == 3)
		{
			ShowQueue(keepScroll: true);
		}
	}

	private void AddEnd(Track t)
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (player.Queue.Count == 0 || player.Current == null)
		{
			PlayNext(t);
			return;
		}
		List<Track> snap = new List<Track>(player.Queue);
		int idx = player.Index;
		player.Queue.Add(t);
		Toast(T("已加到队列末尾：", "Added to the end: ") + t.Name, T("撤销", "Undo"), () =>
		{
			UndoQueue(snap, idx);
		});
		if (tab == 3)
		{
			ShowQueue(keepScroll: true);
		}
	}

	private void RemoveQ(int i)
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (i < 0 || i >= player.Queue.Count)
		{
			return;
		}
		List<Track> snap = new List<Track>(player.Queue);
		int idx = player.Index;
		string name = player.Queue[i].Name;
		if (!player.RemoveAt(i))
		{
			Toast(T("正在放的这首不能删，先切到别的歌", "The song playing can't be removed"));
			return;
		}
		Toast(T("已从队列删除：", "Removed: ") + name, T("撤销", "Undo"), () =>
		{
			UndoQueue(snap, idx);
		});
		ShowQueue(keepScroll: true);
	}

	private void ClearQueue()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (player.Queue.Count > 1)
		{
			List<Track> snap = new List<Track>(player.Queue);
			int idx = player.Index;
			player.KeepOnlyCurrent();
			Toast(T("已清空队列（正在放的留着）", "Queue cleared (the song playing stays)"), T("撤销", "Undo"), () =>
			{
				UndoQueue(snap, idx);
			});
			ShowQueue(keepScroll: true);
		}
	}

	private void UndoQueue(List<Track> snap, int idx)
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (player.Current != null && idx >= 0 && idx < snap.Count && snap[idx].Uid == player.Current.Uid)
		{
			player.RestoreQueue(snap, idx);
		}
		else
		{
			if (player.Current != null)
			{
				Toast(T("已经换歌了，撤销不了", "The song has changed; can't undo"));
				return;
			}
			player.RestoreQueue(snap, -1);
		}
		if (tab == 3)
		{
			ShowQueue(keepScroll: true);
		}
	}

	private void QueueGrip(RowRef r, int k)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Node((Transform)(RectTransform)((Component)r.B).transform, "Grip");
		val.anchorMin = new Vector2(0f, 0f);
		val.anchorMax = new Vector2(0f, 1f);
		val.pivot = new Vector2(0f, 0.5f);
		val.anchoredPosition = Vector2.zero;
		val.sizeDelta = new Vector2(22f, 0f);
		((Graphic)((Component)val).gameObject.AddComponent<Image>()).color = new Color(0f, 0f, 0f, 0.001f);
		IconImg((Transform)(object)val, "grip", 0f, 12f, 22f, Faded);
		RowDrag rowDrag = ((Component)val).gameObject.AddComponent<RowDrag>();
		rowDrag.From = k;
		rowDrag.Moved = (float y) =>
		{
			ShowDrop(DropIndex(y));
		};
		rowDrag.Dropped = (float y) =>
		{
			int num = DropIndex(y);
			HideDrop();
			if (num > k)
			{
				num--;
			}
			if (num != k)
			{
				Plugin.Instance.Player.Move(k, num);
				ShowQueue(keepScroll: true);
			}
		};
	}

	private int DropIndex(float screenY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = default;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(listContent, new Vector2(0f, screenY), (Camera)null, out val);
		return Mathf.Clamp(Mathf.RoundToInt((0f - val.y) / 50f), 0, rows.Count);
	}

	private void ShowDrop(int i)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)dropLine == (Object)null)
		{
			dropLine = Node((Transform)(object)listContent, "Drop");
			dropLine.anchorMin = new Vector2(0f, 1f);
			dropLine.anchorMax = new Vector2(1f, 1f);
			dropLine.pivot = new Vector2(0.5f, 0.5f);
			Image val = ((Component)dropLine).gameObject.AddComponent<Image>();
			((Graphic)val).color = Gold;
			((Graphic)val).raycastTarget = false;
		}
		((Component)dropLine).gameObject.SetActive(true);
		((Transform)dropLine).SetAsLastSibling();
		dropLine.anchoredPosition = new Vector2(0f, (float)(-i) * 50f + 1f);
		dropLine.sizeDelta = new Vector2(0f, 3f);
	}

	private void HideDrop()
	{
		if ((Object)(object)dropLine != (Object)null)
		{
			((Component)dropLine).gameObject.SetActive(false);
		}
	}

	private void PickRow(int dir)
	{
		if (rows.Count != 0)
		{
			int num = selRow;
			selRow = Mathf.Clamp((selRow >= 0) ? (selRow + dir) : ((dir <= 0) ? (rows.Count - 1) : 0), 0, rows.Count - 1);
			if (num >= 0 && num < rows.Count)
			{
				Pick(rows[num], on: false);
			}
			Pick(rows[selRow], on: true);
			ScrollTo(selRow);
		}
	}

	private void Pick(RowRef r, bool on)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (r != null && !((Object)(object)r.B == (Object)null))
		{
			Outline val = ((Component)r.B).GetComponent<Outline>();
			if ((Object)(object)val == (Object)null)
			{
				val = ((Component)r.B).gameObject.AddComponent<Outline>();
				((Shadow)val).effectColor = A(Gold, 0.7f);
				((Shadow)val).effectDistance = new Vector2(2f, -2f);
			}
			((Behaviour)val).enabled = on;
			if ((Object)(object)r.Acts != (Object)null)
			{
				r.Acts.alpha = (on ? 1f : 0f);
			}
		}
	}

	private void PickedEnter(bool next)
	{
		if (selRow >= 0 && selRow < rows.Count)
		{
			if (next && selRow < shown.Count && rows[selRow].Id.Length > 0)
			{
				PlayNext(shown[selRow]);
			}
			else
			{
				((UnityEvent)rows[selRow].B.onClick).Invoke();
			}
		}
	}

	private static string OnOff(bool on)
	{
		if (!on)
		{
			return "<color=#9E9A88>" + T("关", "off") + "</color>";
		}
		return "<color=#7BD86B>" + T("开", "on") + "</color>";
	}

	private static string Pct(float v)
	{
		return Mathf.RoundToInt(v * 100f) + "%";
	}

	private void Group(string name)
	{
		curGroup = name;
	}

	private void AddHeader(string name)
	{
		Group(name);
	}

	private void Add(Setting s)
	{
		s.Group = curGroup;
		settings.Add(s);
	}

	private void AddSetting(string name, string hint, ConfigEntry<bool> e)
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 1,
			GetI = () => e.Value ? 1 : 0,
			SetI = (int v) =>
			{
				e.Value = v != 0;
			}
		});
	}

	private void AddCycle<TEnum>(string name, string hint, ConfigEntry<TEnum> e, params string[] labels) where TEnum : struct
	{
		AddChoice<TEnum>(name, hint, e, null, labels);
	}

	private void AddChoice<TEnum>(string name, string hint, ConfigEntry<TEnum> e, Action after, params string[] labels) where TEnum : struct
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 2,
			Labels = labels,
			GetI = () => Convert.ToInt32(e.Value),
			SetI = (int i) =>
			{
				e.Value = (TEnum)Enum.ToObject(typeof(TEnum), i);
				after?.Invoke();
			}
		});
	}

	private void AddSteps(string name, string hint, ConfigEntry<float> e, float[] values, string[] labels)
	{
		Func<int> getI = () =>
		{
			int num = 0;
			for (int i = 1; i < values.Length; i++)
			{
				if (Mathf.Abs(values[i] - e.Value) < Mathf.Abs(values[num] - e.Value))
				{
					num = i;
				}
			}
			return num;
		};
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 2,
			Labels = labels,
			GetI = getI,
			SetI = (int i) =>
			{
				e.Value = values[i];
			}
		});
	}

	private void AddNum(string name, string hint, ConfigEntry<float> e, float min, float max, float step, Func<float, string> show)
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 3,
			GetF = () => e.Value,
			SetF = (float v) =>
			{
				e.Value = v;
			},
			Min = min,
			Max = max,
			Step = step,
			Show = show
		});
	}

	private void AddButton(string name, string hint, string button, Action click)
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 4,
			ButtonText = button,
			Click = click
		});
	}

	private void AddKey(string name, string hint, ConfigEntry<KeyCode> e)
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 5,
			Key = e
		});
	}

	private void AddInfo(string name, string hint)
	{
		Add(new Setting
		{
			Name = name,
			Hint = hint,
			Kind = 6
		});
	}

	private void BuildSettings()
	{
		settings = new List<Setting>();
		Group(T("歌词", "Lyrics"));
		AddSetting(T("显示歌词", "Show lyrics"), T("歌词漂浮在世界里", "Lyrics float in the world"), Plugin.ShowLyrics);
		AddSteps(T("字号", "Size"), T("一行字占视野多大（每个风格还有自己的字号倍率）", "How much of the view a line takes (each style scales it further)"), Plugin.LyricSize, new float[4] { 2.8f, 3.5f, 4.2f, 5f }, new string[4]
		{
			T("小", "small"),
			T("中", "medium"),
			T("标准", "normal"),
			T("大", "large")
		});
		AddSetting(T("翻译", "Translation"), T("有翻译时显示在原文下面", "Shown under the line when there is one"), Plugin.Translation);
		AddCycle<ChineseScript>(T("简繁转换", "Chinese script"), T("下一句歌词起生效", "From the next line on"), Plugin.Script, new string[3]
		{
			T("原样", "as is"),
			T("转简体", "Simplified"),
			T("转繁体", "Traditional")
		});
		Add(new Setting
		{
			Name = T("随音乐律动", "Pulse with music"),
			Hint = T("正在唱的那句随低音起伏（只对游戏内播放有效）", "The sung line swells with the bass (in-game playback only)"),
			Kind = 2,
			Labels = new string[3]
			{
				T("关", "off"),
				T("标准", "normal"),
				T("强", "strong")
			},
			GetI = () => (!(Plugin.MusicPulse.Value <= 0f)) ? ((!(Plugin.MusicPulse.Value > 1.4f)) ? 1 : 2) : 0,
			SetI = (int i) =>
			{
				Plugin.MusicPulse.Value = i switch
				{
					1 => 1f, 
					0 => 0f, 
					_ => 2f, 
				};
			}
		});
		AddSetting(T("间奏等待动画", "Waiting dots"), T("前奏和长间奏时显示三个渐满的圆点", "Three filling dots during intros and long breaks"), Plugin.WaitingDots);
		Group(T("外观", "Looks"));
		AddButton(T("歌词外观", "Lyric look"), T("内置风格和你自己的；字体、颜色、光、动作…都能调，还能用分享码", "Built-in styles and your own; fonts, colours, light, motion… and share codes"), T("打开编辑器", "Open"), () =>
		{
			SetLookMode(1);
		});
		AddButton(T("左上角卡片", "Corner card"), T("CD 转盘、黑胶唱机、封面卡片、胶囊、只有文字", "CD, record player, cover card, pill, text only"), T("打开编辑器", "Open"), () =>
		{
			SetLookMode(2);
		});
		Group(T("位置", "Placement"));
		AddSetting(T("跟唱", "Sing-along"), T("下一句提前淡淡出现，方便看词", "The next line shows up early so you can read ahead"), Plugin.SingAlong);
		AddSetting(T("跟随视角", "Follow view"), T("关：歌词固定在世界里；开：跟着视角走", "Off: lines stay in the world; on: they travel with your view"), Plugin.FollowView);
		AddSetting(T("始终面向你", "Face you"), T("空中的歌词一直转向你", "Floating lines keep turning toward you"), Plugin.FaceYou);
		AddSetting(T("走路时放远", "Ahead while walking"), T("平地走动时歌词放到前方侧边更远处，先唱的离你近", "Walking: lines stand farther ahead to the side, the first one nearest"), Plugin.WalkLayout);
		AddSetting(T("贴岩壁", "On rock"), T("面前有平整岩壁时像投影一样贴上去", "Lie on a flat rock face like a projection"), Plugin.SurfaceLyrics);
		AddSetting(T("贴墙自动拉近", "Pull in near walls"), T("挡在相机和歌词之间的岩壁会把歌词拉到眼前", "Walls between you and the lyrics bring them closer"), Plugin.WallPull);
		AddSetting(T("穿过时散开", "Smoke"), T("你或队友穿过歌词时，字像烟一样散开", "Letters scatter like smoke when someone walks through"), Plugin.Smoke);
		AddSteps(T("漂浮距离", "Distance"), T("空旷处歌词离你多远", "How far lines float in the open"), Plugin.LyricDistance, new float[4] { 4f, 6f, 9f, 12f }, new string[4]
		{
			T("近", "near"),
			T("标准", "normal"),
			T("远", "far"),
			T("很远", "very far")
		});
		Group(T("播放", "Playback"));
		Add(new Setting
		{
			Name = T("播放模式", "Play mode"),
			Hint = T("也可以在底栏点图标选", "Also from the icon in the footer"),
			Kind = 2,
			Labels = new string[4]
			{
				T("列表循环", "Repeat all"),
				T("单曲循环", "Repeat one"),
				T("随机播放", "Shuffle"),
				T("顺序播放", "In order")
			},
			GetI = () => (int)Plugin.Repeat.Value,
			SetI = (int i) =>
			{
				Plugin.Repeat.Value = (RepeatMode)i;
			}
		});
		AddSetting(T("匹配逐字歌词", "Match word timing"), T("只有整行歌词时，去找同一首歌带逐字时间的版本", "When a song has only line timing, borrow word timing from another version"), Plugin.MatchWordTimed);
		AddCycle<AudioQuality>(T("音质", "Audio quality"), T("标准 128k / 高 192k / 极高 320k；QQ 与酷狗没有 192k，高和极高都是 320k", "128k / 192k / 320k; QQ and KuGou have no 192k, both higher tiers are 320k"), Plugin.Quality, T("自动", "Auto"), "128k", T("高", "192k"), T("极高", "320k"));
		AddSetting(T("压低游戏音乐", "Duck game music"), T("放歌时把游戏自带的背景音乐压低", "Lower the game's own music while a song plays"), Plugin.DuckMusic);
		Group(T("联机", "Together"));
		AddSetting(T("让队友听到我的歌", "Share my music"), T("队友（也要装本 mod）从你的角色身上听到你放的歌，离远了变小", "Teammates with the mod hear your song from your character"), Plugin.ShareMusic);
		AddSetting(T("通过语音分享", "Share through voice"), T("把歌混进游戏语音：没装 mod 的队友也能听到（语音音质）。没说话时不会传出你的麦克风", "Mixes the song into voice chat: teammates without the mod hear it (voice quality). Your mic stays shut while you are not talking"), Plugin.VoiceShare);
		AddSteps(T("语音里的音乐音量", "Music volume in voice"), T("混进语音的音乐有多响", "How loud the song is in voice chat"), Plugin.VoiceShareVolume, new float[4] { 0.3f, 0.6f, 0.9f, 1.2f }, new string[4]
		{
			T("小", "low"),
			T("标准", "normal"),
			T("大", "high"),
			T("很大", "very high")
		});
		AddSetting(T("听队友的歌", "Hear teammates"), T("队友放歌时从他们身上传出；你自己放歌时队友的会压低", "Their songs come from their characters; quieter while you play your own"), Plugin.HearTeammates);
		AddCycle<TeammateRange>(T("队友歌声距离", "Teammate music range"), T("队友的歌最多多远还能听到；也决定你的歌能传多远。通过游戏语音分享时，距离由游戏语音决定", "How far teammate songs carry, in both directions. Voice-chat sharing uses the game's own voice range"), Plugin.PartyRange, "45m", "100m", "200m", "300m", T("全图", "All"));
		AddSetting(T("同步队友歌词", "Teammate lyrics"), T("自己没放歌时，显示队友正在放的歌的歌词", "Show lyrics for a teammate's song while you are not playing your own"), Plugin.TeammateLyrics);
		Group(T("电脑播放器", "PC players"));
		AddSetting(T("监听任何程序", "Any program"), T("浏览器、视频播放器也算（默认只认音乐软件）", "Browsers and video players too (music apps only by default)"), Plugin.FollowAnyApp);
		Add(new Setting
		{
			Name = T("所有播放器一起提前", "All apps earlier"),
			Hint = T("和下面每个播放器自己的叠加；只在跟随电脑上的播放器时有用", "Adds to each app's own; only used while following a PC player"),
			Kind = 3,
			GetF = () => Plugin.FollowOffset.Value,
			SetF = (float v) =>
			{
				Plugin.FollowOffset.Value = v;
			},
			Min = -5f,
			Max = 5f,
			Step = 0.1f,
			Show = (float v) => Shift((long)Mathf.Round(v * 1000f))
		});
		List<string> list = new List<string>();
		foreach (SystemPlayer.AppInfo app in Plugin.Instance.System.Apps)
		{
			if (!list.Contains(app.Id))
			{
				list.Add(app.Id);
			}
		}
		string[] array = (Plugin.AppOffsets.Value ?? "").Split('|', StringSplitOptions.None);
		foreach (string text in array)
		{
			int num2 = text.LastIndexOf(':');
			if (num2 > 0 && !list.Contains(text.Substring(0, num2)))
			{
				list.Add(text.Substring(0, num2));
			}
		}
		foreach (string item in list)
		{
			string id = item;
			Add(new Setting
			{
				Name = SystemPlayer.AppName(id),
				Hint = T("和「正在播放」页里调的是同一个", "The same as on the now-playing page"),
				Kind = 3,
				GetF = () => (float)Plugin.AppOffsetOf(id) / 1000f,
				SetF = (float v) =>
				{
					Plugin.SetAppOffset(id, (long)Mathf.Round(v * 1000f));
				},
				Min = -5f,
				Max = 5f,
				Step = 0.1f,
				Show = (float v) => Shift((long)Mathf.Round(v * 1000f))
			});
		}
		if (list.Count == 0)
		{
			AddInfo(T("每个播放器自己的微调", "Each app's own timing"), T("在电脑上放歌、切到「电脑上的播放器」后，这里会列出检测到的播放器", "Players show up here once one plays and you follow it"));
		}
		Group(T("按键", "Keys"));
		AddKey(T("打开播放器", "Open the player"), T("面板开关", "Opens and closes this panel"), Plugin.PanelKey);
		AddKey(T("播放 / 暂停", "Play / pause"), T("不开面板也能用", "Works without the panel"), Plugin.PlayPauseKey);
		AddKey(T("下一首", "Next"), "", Plugin.NextKey);
		AddKey(T("上一首", "Previous"), "", Plugin.PrevKey);
		AddKey(T("歌词开关", "Lyrics on / off"), "", Plugin.LyricsKey);
		AddKey(T("歌词提前 0.1 秒", "Lyrics 0.1 s earlier"), T("只在跟随电脑上的播放器时有用；面板里是 ] 键", "Only while following a PC player; ] in the panel"), Plugin.EarlierKey);
		AddKey(T("歌词推后 0.1 秒", "Lyrics 0.1 s later"), T("同上；面板里是 [ 键", "Same; [ in the panel"), Plugin.LaterKey);
		AddInfo(T("面板里的快捷键", "Keys in the panel"), T("空格 暂停 · ←/→ 快退快进 5 秒 · ↑/↓ 选歌 · Enter 播放 · Shift+Enter 下一首 · −/+ 音量 · 1–5 切页 · / 搜索 · Esc 关闭", "Space pause · Left/Right seek · Up/Down pick · Enter play · Shift+Enter next · −/+ volume · 1–5 pages · / search · Esc close"));
	}

	private void ShowSettings(bool keepScroll)
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		HideSetNav();
		if (ShowLook())
		{
			ClearRows();
			((TMP_Text)status).text = "";
			return;
		}
		BuildSettings();
		List<string> list = new List<string>();
		foreach (Setting setting in settings)
		{
			if (!list.Contains(setting.Group))
			{
				list.Add(setting.Group);
			}
		}
		if (setGroup == null || !list.Contains(setGroup))
		{
			setGroup = list[0];
		}
		((TMP_Text)heading).text = T("设置", "Settings");
		((Component)heading).gameObject.SetActive(true);
		((Component)input).gameObject.SetActive(true);
		PlaceInput(settingsPage: true);
		setNav = Cell((Transform)(object)panel, "SetNav", 256f, 98f, 176f, 574f);
		string text = setQuery.Trim();
		for (int i = 0; i < list.Count; i++)
		{
			string g = list[i];
			Pill((Transform)(object)setNav, g, 0f, (float)i * 50f, 164f, 44f, text.Length == 0 && g == setGroup, () =>
			{
				setGroup = g;
				setQuery = "";
				input.SetTextWithoutNotify("");
				ShowSettings(keepScroll: false);
			}, 17f);
		}
		listView.anchoredPosition = new Vector2(432f, -98f);
		listView.sizeDelta = new Vector2(824f, 580f);
		Vector2 anchoredPosition = listContent.anchoredPosition;
		ClearRows();
		shown = new List<Track>();
		((TMP_Text)status).text = "";
		float num = 0f;
		float w = 824f;
		string text2 = null;
		foreach (Setting setting2 in settings)
		{
			if ((text.Length == 0) ? (setting2.Group == setGroup) : ((setting2.Name + setting2.Hint).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				if (text.Length > 0 && setting2.Group != text2)
				{
					Label((Transform)(object)listContent, setting2.Group, 6f, num + 6f, 300f, 14f, Gold, (TextAlignmentOptions)4097);
					num += 34f;
					text2 = setting2.Group;
				}
				SettingRow(setting2, num, w);
				num += 72f;
			}
		}
		if (num == 0f)
		{
			((TMP_Text)status).text = T("没有找到这个设置", "No setting by that name");
		}
		listContent.sizeDelta = new Vector2(0f, num);
		RectTransform val = listContent;
		Vector2 anchoredPosition2;
		if (!keepScroll)
		{
			anchoredPosition2 = Vector2.zero;
		}
		else
		{
			float y = anchoredPosition.y;
			float num2 = num;
			Rect rect = listView.rect;
			anchoredPosition2 = new Vector2(0f, Mathf.Clamp(y, 0f, Mathf.Max(0f, num2 - rect.height)));
		}
		val.anchoredPosition = anchoredPosition2;
	}

	private void HideSetNav()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)setNav != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)setNav).gameObject);
			setNav = null;
		}
		listView.anchoredPosition = new Vector2(256f, -98f);
		listView.sizeDelta = new Vector2(1000f, 580f);
	}

	private void PlaceInput(bool settingsPage)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = (RectTransform)((Component)input).transform;
		if (settingsPage)
		{
			val.anchoredPosition = new Vector2(1086f, -42f);
			val.sizeDelta = new Vector2(340f, 46f);
		}
		else
		{
			val.anchoredPosition = new Vector2(546f, -42f);
			val.sizeDelta = new Vector2(580f, 52f);
		}
		Graphic placeholder = input.placeholder;
		TMP_Text val2 = (TMP_Text)(object)((placeholder is TMP_Text) ? placeholder : null);
		if (val2 != null)
		{
			val2.text = (settingsPage ? T("搜设置…", "Find a setting…") : T("歌名 / 歌手…  回车搜索", "Song or artist…  Enter to search"));
		}
		string text = (settingsPage ? setQuery : songQuery);
		if (asking == null && input.text != text)
		{
			input.SetTextWithoutNotify(text);
		}
	}

	private void OnInputChanged(string v)
	{
		if (asking == null)
		{
			if (tab == 4 && lookMode == 0)
			{
				setQuery = v;
				ShowSettings(keepScroll: false);
			}
			else if (tab == 0)
			{
				songQuery = v;
			}
		}
	}

	private void SettingRow(Setting st, float y, float w)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected Obj, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected Obj, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected Obj, but got Unknown
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Expected Obj, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected Obj, but got Unknown
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		Rounded((Transform)(object)listContent, "Row", 0f, y, w, 66f, Plate);
		bool flag = !string.IsNullOrEmpty(st.Hint);
		float w2 = w - 40f - ControlWidth(st);
		Label((Transform)(object)listContent, st.Name, 18f, y + (flag ? 8f : 18f), w2, 18f, Cream, (TextAlignmentOptions)4097);
		if (flag)
		{
			Fit(Label((Transform)(object)listContent, st.Hint, 18f, y + 36f, w2, 13f, Faded, (TextAlignmentOptions)4097), 10f);
		}
		float num = w - 16f;
		float num2 = y + 33f;
		switch (st.Kind)
		{
		case 1:
			Switch((Transform)(object)listContent, num - 56f, num2 - 15f, st.GetI() != 0, () =>
			{
				st.SetI((st.GetI() == 0) ? 1 : 0);
				ShowSettings(keepScroll: true);
			});
			break;
		case 2:
		{
			int num4 = st.GetI();
			float num5 = num;
			for (int num6 = st.Labels.Length - 1; num6 >= 0; num6--)
			{
				int k = num6;
				float num7 = Mathf.Max(56f, 26f + (float)st.Labels[num6].Length * 15f);
				num5 -= num7;
				Pill((Transform)(object)listContent, st.Labels[num6], num5, num2 - 18f, num7 - 4f, 36f, num6 == num4, () =>
				{
					st.SetI(k);
					ShowSettings(keepScroll: true);
				}, 15f);
			}
			break;
		}
		case 3:
		{
			float num3 = num - 184f;
			Rounded((Transform)(object)listContent, "Step", num3, num2 - 18f, 184f, 36f, Chip);
			IconBtn((Transform)(object)listContent, "minus", num3 + 2f, num2 - 16f, 32f, Cream, () =>
			{
				st.SetF(Mathf.Max(st.Min, Mathf.Round((st.GetF() - st.Step) / st.Step) * st.Step));
				ShowSettings(keepScroll: true);
			});
			Label((Transform)(object)listContent, st.Show(st.GetF()), num3 + 34f, num2 - 12f, 116f, 14f, Gold, (TextAlignmentOptions)514);
			IconBtn((Transform)(object)listContent, "plus", num3 + 150f, num2 - 16f, 32f, Cream, () =>
			{
				st.SetF(Mathf.Min(st.Max, Mathf.Round((st.GetF() + st.Step) / st.Step) * st.Step));
				ShowSettings(keepScroll: true);
			});
			break;
		}
		case 4:
			Pill((Transform)(object)listContent, st.ButtonText, num - 150f, num2 - 20f, 150f, 40f, on: true, () =>
			{
				st.Click();
			}, 15f);
			break;
		case 5:
		{
			bool flag2 = keyWait == st.Key;
			string text;
			if (flag2)
			{
				text = T("按下一个键…", "Press a key…");
			}
			else
			{
				text = (((int)st.Key.Value == 0) ? T("未设置", "not set") : ((object)st.Key.Value/*cast due to constrained. prefix*/).ToString());
			}
			Pill((Transform)(object)listContent, text, num - 160f, num2 - 18f, 160f, 36f, flag2, () =>
			{
				keyWait = st.Key;
				ShowSettings(keepScroll: true);
			}, 15f);
			break;
		}
		case 0:
			if (st.State != null)
			{
				Pill((Transform)(object)listContent, st.State(), num - 160f, num2 - 18f, 160f, 36f, on: false, () =>
				{
					st.Click?.Invoke();
					ShowSettings(keepScroll: true);
				}, 15f);
			}
			break;
		}
	}

	private static float ControlWidth(Setting st)
	{
		switch (st.Kind)
		{
		case 1:
			return 60f;
		case 2:
		{
			float num = 0f;
			string[] array = st.Labels;
			foreach (string text in array)
			{
				num += Mathf.Max(56f, 26f + (float)text.Length * 15f);
			}
			return num;
		}
		case 3:
			return 190f;
		case 0:
		case 4:
		case 5:
			return 165f;
		default:
			return 0f;
		}
	}

	private void Switch(Transform parent, float x, float y, bool on, Action toggle)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		MakeShapes();
		RectTransform val = Cell(parent, "Switch", x, y, 56f, 30f);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		val2.sprite = sRound;
		val2.type = (Image.Type)1;
		val2.pixelsPerUnitMultiplier = 1.6f;
		((Graphic)val2).color = (on ? Hex("4BA33A") : A(Cream, 0.18f));
		Button val3 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val3).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		((UnityEvent)val3.onClick).AddListener((UnityAction)(() =>
		{
			toggle();
		}));
		Image val4 = Img((Transform)(object)val, "Knob", sCircle, Hex("F4E9D0"));
		RectTransform rectTransform = ((Graphic)val4).rectTransform;
		Vector2 anchorMin = (((Graphic)val4).rectTransform.anchorMax = new Vector2(0f, 0.5f));
		rectTransform.anchorMin = anchorMin;
		((Graphic)val4).rectTransform.sizeDelta = new Vector2(22f, 22f);
		((Graphic)val4).rectTransform.anchoredPosition = new Vector2(on ? 41f : 15f, 0f);
		((Graphic)val4).raycastTarget = false;
	}

	private void KeyCapture()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (keyWait == null || !Input.anyKeyDown)
		{
			return;
		}
		ConfigEntry<KeyCode> val = keyWait;
		if (Input.GetKeyDown((KeyCode)27))
		{
			keyWait = null;
			ShowSettings(keepScroll: true);
			return;
		}
		if (Input.GetKeyDown((KeyCode)8) || Input.GetKeyDown((KeyCode)127))
		{
			val.Value = (KeyCode)((val == Plugin.PanelKey) ? 109 : 0);
			keyWait = null;
			ShowSettings(keepScroll: true);
			return;
		}
		KeyCode[] array = (KeyCode[])Enum.GetValues(typeof(KeyCode));
		for (int i = 0; i < array.Length; i++)
		{
			KeyCode val2 = array[i];
			if ((int)val2 != 0 && (int)val2 < 323 && Input.GetKeyDown(val2))
			{
				val.Value = val2;
				keyWait = null;
				ShowSettings(keepScroll: true);
				Toast(T("已设为 ", "Set to ") + ((object)val2/*cast due to constrained. prefix*/).ToString());
				break;
			}
		}
	}

	private Image IconImg(Transform parent, string icon, float x, float y, float size, Color c)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Image val = ((Component)Cell(parent, "Icon", x, y, size, size)).gameObject.AddComponent<Image>();
		val.sprite = Icons.Get(icon);
		((Graphic)val).color = c;
		((Graphic)val).raycastTarget = false;
		val.preserveAspect = true;
		return val;
	}

	private Button IconBtn(Transform parent, string icon, float x, float y, float size, Color fg, UnityAction click, Color? bg = null, float iconK = 0.5f)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		MakeShapes();
		RectTransform val = Cell(parent, "IconBtn", x, y, size, size);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		val2.sprite = sCircle;
		((Graphic)val2).color = bg ?? new Color(1f, 1f, 1f, 0f);
		Button val3 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val3).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		ColorBlock colors = ((Selectable)val3).colors;
		if (!bg.HasValue)
		{
			colors.normalColor = new Color(1f, 1f, 1f, 0f);
			colors.highlightedColor = new Color(1f, 1f, 1f, 0.12f);
			colors.pressedColor = new Color(1f, 1f, 1f, 0.2f);
			colors.selectedColor = colors.normalColor;
			((Graphic)val2).color = Color.white;
		}
		else
		{
			colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
			colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
		}
		colors.fadeDuration = 0.06f;
		((Selectable)val3).colors = colors;
		if (click != null)
		{
			((UnityEvent)val3.onClick).AddListener(click);
		}
		float num = size * iconK;
		((Object)IconImg((Transform)(object)val, icon, (size - num) / 2f, (size - num) / 2f, num, fg)).name = "Glyph";
		return val3;
	}

	private static void SetIcon(Button b, string icon, Color? c = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Transform val = ((Component)b).transform.Find("Glyph");
		if (!((Object)(object)val == (Object)null))
		{
			Image component = ((Component)val).GetComponent<Image>();
			Sprite val2 = Icons.Get(icon);
			if ((Object)(object)component.sprite != (Object)(object)val2)
			{
				component.sprite = val2;
			}
			if (c.HasValue)
			{
				((Graphic)component).color = c.Value;
			}
		}
	}

	private Image Rounded(Transform parent, string name, float x, float y, float w, float h, Color c, float radius = 10f)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		MakeShapes();
		Image val = ((Component)Cell(parent, name, x, y, w, h)).gameObject.AddComponent<Image>();
		val.sprite = sRound;
		val.type = (Image.Type)1;
		val.pixelsPerUnitMultiplier = 24f / Mathf.Max(1f, radius);
		((Graphic)val).color = c;
		((Graphic)val).raycastTarget = false;
		return val;
	}

	private void BuildSide()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		side = Cell((Transform)(object)panel, "Side", 0f, 0f, 232f, 800f);
		Box((Transform)(object)side, Line, new Vector2(1f, 0.5f), new Vector2(-0.5f, 0f), new Vector2(1f, 800f));
		Fit(Label((Transform)(object)side, T("奥恩音乐", "Aoen Music"), 26f, 22f, 192f, 30f, Cream, (TextAlignmentOptions)4097), 18f);
		string[] array = new string[6]
		{
			T("搜索", "Search"),
			T("我的歌单", "Playlists"),
			T("发现", "Discover"),
			T("播放队列", "Queue"),
			T("设置", "Settings"),
			T("正在播放", "Now playing")
		};
		Navigation navigation;
		for (int i = 0; i < TabOrder.Length; i++)
		{
			int t = TabOrder[i];
			float y = 92f + (float)i * 56f + ((t == 4) ? 14f : 0f);
			RectTransform val = Cell((Transform)(object)side, "Nav", 0f, y, 232f, 52f);
			Image val2 = ((Component)val).gameObject.AddComponent<Image>();
			((Graphic)val2).color = new Color(0f, 0f, 0f, 0f);
			Button val3 = ((Component)val).gameObject.AddComponent<Button>();
			((Selectable)val3).targetGraphic = (Graphic)(object)val2;
			navigation = default;
			navigation.mode = (Navigation.Mode)0;
			((Selectable)val3).navigation = navigation;
			ColorBlock colors = ((Selectable)val3).colors;
			colors.highlightedColor = new Color(1.4f, 1.4f, 1.4f);
			colors.fadeDuration = 0.06f;
			((Selectable)val3).colors = colors;
			((UnityEvent)val3.onClick).AddListener((UnityAction)(() =>
			{
				SetTab(t);
			}));
			navBg[t] = val2;
			navIcon[t] = IconImg((Transform)(object)val, NavIcons[t], 24f, 15f, 22f, Faded);
			navText[t] = Label((Transform)(object)val, array[t], 60f, 4f, 130f, 20f, Faded, (TextAlignmentOptions)4097);
			if (t != 4)
			{
				Label((Transform)(object)val, (i + 1).ToString(), 192f, 7f, 20f, 13f, A(Faded, 0.6f), (TextAlignmentOptions)4100);
			}
		}
		acctBox = Cell((Transform)(object)side, "Accounts", 16f, 648f, 200f, 100f);
		((Graphic)Rounded((Transform)(object)acctBox, "Plate", 0f, 0f, 200f, 100f, Plate)).raycastTarget = true;
		Button val4 = ((Component)acctBox).gameObject.AddComponent<Button>();
		((Selectable)val4).targetGraphic = (Graphic)(object)((Component)acctBox).GetComponentInChildren<Image>();
		navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val4).navigation = navigation;
		((UnityEvent)val4.onClick).AddListener((UnityAction)AccountMenu);
		for (int num = 0; num < 3; num++)
		{
			float num2 = 10f + (float)num * 28f;
			acctDot[num] = Rounded((Transform)(object)acctBox, "Dot", 12f, num2 + 10f, 8f, 8f, Faded, 4f);
			acctName[num] = Label((Transform)(object)acctBox, Sources.Name(Sources.Ids[num], Chinese), 28f, num2, 90f, 16f, Cream, (TextAlignmentOptions)4097);
			acctState[num] = Label((Transform)(object)acctBox, "", 92f, num2, 96f, 13f, Faded, (TextAlignmentOptions)4100);
		}
		Label((Transform)(object)side, T("Esc 关闭 · 1–5 切换页面", "Esc closes · 1–5 pages"), 16f, 756f, 200f, 13f, A(Faded, 0.7f), (TextAlignmentOptions)514);
	}

	private void MarkNav()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 6; i++)
		{
			if (!((Object)(object)navBg[i] == (Object)null))
			{
				bool flag = i == tab;
				((Graphic)navBg[i]).color = (Color)(flag ? NavOn : new Color(0f, 0f, 0f, 0f));
				((Graphic)navIcon[i]).color = (flag ? White : Faded);
				((Graphic)navText[i]).color = (flag ? White : Faded);
			}
		}
	}

	private void RefreshAccounts()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)acctBox == (Object)null))
		{
			Sources sources = Plugin.Instance.Sources;
			for (int i = 0; i < 3; i++)
			{
				string text = Sources.Ids[i];
				bool flag = sources.LoggedIn(text);
				bool flag2 = sources.Expired(text);
				((Graphic)acctDot[i]).color = (flag ? Hex("7BD86B") : (flag2 ? Hex("FF9A3C") : A(Faded, 0.6f)));
				string text2;
				if (flag)
				{
					if (text == "" && Plugin.Instance.Me != null)
					{
						text2 = Plugin.Instance.Me.Nickname;
					}
					else if (text == "qq")
					{
						text2 = sources.Qq.Nickname;
					}
					else
					{
						text2 = ((text == "kg") ? sources.Kugou.Nickname : T("已登录", "logged in"));
					}
				}
				else
				{
					text2 = "";
				}
				TextMeshProUGUI val = acctState[i];
				string text3;
				if (flag)
				{
					text3 = text2;
				}
				else
				{
					text3 = (flag2 ? ("<color=#FF9A3C>" + T("已过期 · 重新扫码", "expired") + "</color>") : ("<color=#F1C100>" + T("点此登录", "log in") + "</color>"));
				}
				((TMP_Text)val).text = text3;
			}
		}
	}

	private void AccountMenu()
	{
		ShowPop(16f, 640f, 340f, up: true, (RectTransform root) =>
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Expected Obj, but got Unknown
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Expected Obj, but got Unknown
			Sources sources = Plugin.Instance.Sources;
			float num = 8f;
			for (int i = 0; i < 3; i++)
			{
				string id = Sources.Ids[i];
				bool flag = sources.LoggedIn(id);
				bool flag2 = sources.Expired(id);
				Label((Transform)(object)root, Sources.Name(id, Chinese), 16f, num, 200f, 17f, Cream, (TextAlignmentOptions)4097);
				string text = ((!flag) ? (flag2 ? T("登录过期了", "login expired") : ((id == "qq") ? T("不登录：只能搜歌看歌词", "not logged in: search only") : T("不登录：只能听免费歌", "not logged in: free songs only"))) : ((id == "" && Plugin.Instance.Me != null) ? (Plugin.Instance.Me.Nickname + ((Plugin.Instance.Me.VipType > 0) ? " · VIP" : "")) : T("已登录", "logged in")));
				Label((Transform)(object)root, text, 16f, num + 24f, 200f, 13f, flag2 ? Hex("FF9A3C") : Faded, (TextAlignmentOptions)4097);
				if (flag)
				{
					bool flag3 = logoutArmed == id;
					Pill((Transform)(object)root, flag3 ? T("确认退出？", "Sure?") : T("退出", "Log out"), 230f, num + 6f, 94f, 36f, flag3, () =>
					{
						if (logoutArmed != id)
						{
							logoutArmed = id;
							AccountMenu();
						}
						else
						{
							logoutArmed = null;
							ClosePop();
							Logout(id);
						}
					}, 15f);
				}
				else
				{
					Pill((Transform)(object)root, flag2 ? T("重新扫码", "Scan again") : T("扫码登录", "Log in"), 230f, num + 6f, 94f, 36f, on: true, () =>
					{
						ClosePop();
						StartLogin(id);
					}, 15f);
				}
				num += 58f;
			}
			return num + 4f;
		});
	}

	private void Logout(string id)
	{
		Plugin.Instance.Sources.Logout(id);
		if (id == "")
		{
			Plugin.Instance.Me = null;
		}
		mineCache.Remove(id);
		homeCache.Remove(id);
		RefreshHeader();
		if (tab == 1 || tab == 2)
		{
			SetTab(tab);
		}
		Toast(T("已退出 ", "Logged out of ") + Sources.Name(id, Chinese));
	}

	private void TeammateMenu(List<PartyMusic.TeammateOption> options)
	{
		ShowPop(600f, 682f, 520f, up: true, (RectTransform r) =>
		{
			float y = 6f;
			foreach (PartyMusic.TeammateOption option in options)
			{
				PartyMusic.TeammateOption pick = option;
				string text = pick.Name + (pick.HasSong ? (" · " + pick.Song) : "");
				string hint = (pick.HasSong ? (pick.Paused ? T("已暂停", "Paused") : T("正在播放", "Playing")) : T("未播放", "Not playing"));
				y = PopItem(r, y, "users", text, hint, false, () =>
				{
					if (pick.HasSong)
					{
						Plugin.Instance.Party.ListenToActor(Plugin.Instance.Player, pick.Actor);
						RefreshHeader();
						if (tab == 5)
						{
							ShowNow();
						}
					}
					else
					{
						Toast(T("这个队友没有在放歌", "That teammate is not playing anything"), null, null);
					}
				});
			}
			return y + 6f;
		});
	}

	private void ShowPop(float x, float y, float w, bool up, Func<RectTransform, float> build)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		ClosePop();
		popBlock = Node((Transform)(object)panel, "PopBlock");
		Stretch(popBlock);
		Image val = ((Component)popBlock).gameObject.AddComponent<Image>();
		((Graphic)val).color = new Color(0f, 0f, 0f, 0.001f);
		Button val2 = ((Component)popBlock).gameObject.AddComponent<Button>();
		((Selectable)val2).targetGraphic = (Graphic)(object)val;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val2).navigation = navigation;
		((UnityEvent)val2.onClick).AddListener((UnityAction)ClosePop);
		popRoot = Cell((Transform)(object)panel, "Pop", x, y, w, 10f);
		Image val3 = Rounded((Transform)(object)popRoot, "Bg", 0f, 0f, w, 10f, new Color(0.165f, 0.153f, 0.13f, 0.98f), 12f);
		((Graphic)val3).raycastTarget = true;
		float num = build(popRoot);
		popRoot.sizeDelta = new Vector2(w, num);
		((Graphic)val3).rectTransform.sizeDelta = new Vector2(w, num);
		float num2 = (up ? (y - num) : y);
		num2 = Mathf.Clamp(num2, 8f, 800f - num - 8f);
		float num3 = Mathf.Clamp(x, 8f, 1280f - w - 8f);
		popRoot.anchoredPosition = new Vector2(num3, 0f - num2);
	}

	private void ClosePop()
	{
		if ((Object)(object)popRoot != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)popRoot).gameObject);
		}
		if ((Object)(object)popBlock != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)popBlock).gameObject);
		}
		popRoot = (popBlock = null);
	}

	private float PopItem(RectTransform root, float y, string icon, string text, string hint, bool on, UnityAction click, float w = 0f)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		if (w <= 0f)
		{
			w = root.sizeDelta.x;
		}
		RectTransform val = Cell((Transform)(object)root, "Item", 6f, y, w - 12f, 40f);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		((Graphic)val2).color = Color.white;
		Button val3 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val3).targetGraphic = (Graphic)(object)val2;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		ColorBlock colors = ((Selectable)val3).colors;
		colors.normalColor = new Color(1f, 1f, 1f, 0f);
		colors.highlightedColor = new Color(1f, 1f, 1f, 0.1f);
		colors.pressedColor = new Color(1f, 1f, 1f, 0.16f);
		colors.selectedColor = colors.normalColor;
		((Selectable)val3).colors = colors;
		((UnityEvent)val3.onClick).AddListener((UnityAction)(() =>
		{
			ClosePop();
			UnityAction val4 = click;
			if (val4 != null)
			{
				val4.Invoke();
			}
		}));
		Color c = (on ? Gold : Cream);
		if (icon != null)
		{
			IconImg((Transform)(object)val, icon, 10f, 11f, 18f, on ? Gold : Faded);
		}
		Label((Transform)(object)val, text, (icon != null) ? 38f : 12f, 3f, w - 150f, 16f, c, (TextAlignmentOptions)4097);
		if (!string.IsNullOrEmpty(hint))
		{
			Label((Transform)(object)val, hint, w - 160f, 4f, 136f, 12f, A(Faded, 0.8f), (TextAlignmentOptions)4100);
		}
		return y + 40f;
	}

	private void BuildToast()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		toastRoot = Cell((Transform)(object)panel, "Toast", 0f, 0f, 400f, 46f);
		toastBg = Rounded((Transform)(object)toastRoot, "Bg", 0f, 0f, 400f, 46f, Hex("F4E9D0"), 23f);
		toastText = Label((Transform)(object)toastRoot, "", 22f, 6f, 300f, 17f, Hex("2A261F"), (TextAlignmentOptions)4097);
		RectTransform val = Cell((Transform)(object)toastRoot, "Action", 0f, 6f, 80f, 34f);
		Image val2 = ((Component)val).gameObject.AddComponent<Image>();
		MakeShapes();
		val2.sprite = sRound;
		val2.type = (Image.Type)1;
		val2.pixelsPerUnitMultiplier = 1.4117647f;
		((Graphic)val2).color = Hex("2A261F");
		toastBtn = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)toastBtn).targetGraphic = (Graphic)(object)val2;
		Button val3 = toastBtn;
		Navigation navigation = default;
		navigation.mode = (Navigation.Mode)0;
		((Selectable)val3).navigation = navigation;
		((UnityEvent)toastBtn.onClick).AddListener((UnityAction)(() =>
		{
			Action action = toastAction;
			toastHideAt = 0f;
			action?.Invoke();
		}));
		toastBtnText = Label((Transform)(object)val, "", 0f, 0f, 80f, 15f, Gold, (TextAlignmentOptions)514);
		((Component)toastRoot).gameObject.SetActive(false);
	}

	private void Toast(string s, string actionLabel, Action action)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)toastRoot == (Object)null))
		{
			((TMP_Text)toastText).text = s;
			toastAction = action;
			bool flag = action != null && !string.IsNullOrEmpty(actionLabel);
			((Component)toastBtn).gameObject.SetActive(flag);
			float num = Mathf.Min(560f, ((TMP_Text)toastText).GetPreferredValues(s).x + 4f);
			float num2 = (flag ? Mathf.Max(64f, ((TMP_Text)toastBtnText).GetPreferredValues(actionLabel).x + 28f) : 0f);
			if (flag)
			{
				((TMP_Text)toastBtnText).text = actionLabel;
				((RectTransform)((Component)toastBtn).transform).sizeDelta = new Vector2(num2, 34f);
				((TMP_Text)toastBtnText).rectTransform.sizeDelta = new Vector2(num2, 34f);
			}
			float num3 = 22f + num + (flag ? (14f + num2 + 6f) : 22f);
			((TMP_Text)toastText).rectTransform.sizeDelta = new Vector2(num, ((TMP_Text)toastText).rectTransform.sizeDelta.y);
			if (flag)
			{
				((RectTransform)((Component)toastBtn).transform).anchoredPosition = new Vector2(22f + num + 14f, -6f);
			}
			toastRoot.sizeDelta = new Vector2(num3, 46f);
			((Graphic)toastBg).rectTransform.sizeDelta = new Vector2(num3, 46f);
			bool flag2 = tab == 4 && lookMode != 0;
			toastRoot.anchoredPosition = new Vector2(232f + (1048f - num3) / 2f, 0f - (800f - (flag2 ? 70f : 170f)));
			((Transform)toastRoot).SetAsLastSibling();
			((Component)toastRoot).gameObject.SetActive(true);
			toastHideAt = UnityEngine.Time.unscaledTime + (flag ? 4.5f : 2.8f);
		}
	}

	private void UpdateToast()
	{
		if ((Object)(object)toastRoot != (Object)null && ((Component)toastRoot).gameObject.activeSelf && UnityEngine.Time.unscaledTime > toastHideAt)
		{
			((Component)toastRoot).gameObject.SetActive(false);
		}
	}

	private static string Short(string id)
	{
		if (!(id == "qq"))
		{
			if (!(id == "kg"))
			{
				return T("网易", "NetEase");
			}
			return T("酷狗", "KuGou");
		}
		return "QQ";
	}

	private static int Playable(Track t)
	{
		bool flag = Plugin.Instance.Sources.LoggedIn(t.Source);
		if (t.Source == "qq" && !flag)
		{
			return 0;
		}
		if (!t.Vip || flag)
		{
			return 2;
		}
		return 1;
	}

	private static Track Best(Track t)
	{
		if (t.Alts == null || t.Alts.Count == 0)
		{
			return t;
		}
		Sources sources = Plugin.Instance.Sources;
		Track result = t;
		int num = -1;
		foreach (Track item in Candidates(t))
		{
			int num2 = Playable(item) * 10 + (sources.LoggedIn(item.Source) ? 1 : 0);
			if (num2 > num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private static IEnumerable<Track> Candidates(Track t)
	{
		yield return t;
		if (t.Alts == null)
		{
			yield break;
		}
		foreach (Track alt in t.Alts)
		{
			yield return alt;
		}
	}

	private static string Badges(Track t)
	{
		Track track = Best(t);
		StringBuilder stringBuilder = new StringBuilder("   ");
		foreach (Track item in Candidates(t))
		{
			int num = Playable(item);
			string value;
			if (item == track && num > 0)
			{
				value = "#F1C100";
			}
			else
			{
				value = ((num == 2) ? "#DFDAC2" : "#6D6A5F");
			}
			stringBuilder.Append("<color=").Append(value).Append('>')
				.Append(Short(item.Source))
				.Append(num switch
				{
					0 => "·" + T("需登录", "login"), 
					1 => "·" + T("试听", "preview"), 
					_ => "", 
				})
				.Append("</color>  ");
		}
		return stringBuilder.ToString().TrimEnd();
	}

	private void PlayFrom(List<Track> list, int k)
	{
		if (k < 0 || k >= list.Count)
		{
			return;
		}
		Track pick = Best(list[k]);
		if (Playable(pick) == 0)
		{
			pendingList = list;
			pendingIndex = k;
			Toast(T("这首只在 ", "This song is only on ") + Sources.Name(pick.Source, Chinese) + T("，登录后才能播放", "; log in to play it"), T("扫码登录", "Log in"), () =>
			{
				StartLogin(pick.Source);
			});
			return;
		}
		List<Track> list2 = new List<Track>(list.Count);
		foreach (Track item in list)
		{
			list2.Add(Best(item));
		}
		if (follow)
		{
			SetFollow(on: false);
		}
		Plugin.Instance.Player.PlayList(list2, k);
	}

	private void PlayPending()
	{
		if (pendingList != null)
		{
			List<Track> list = pendingList;
			pendingList = null;
			if (Playable(Best(list[pendingIndex])) > 0)
			{
				PlayFrom(list, pendingIndex);
				Toast(T("登录好了，接着放「", "Logged in; playing \"") + list[pendingIndex].Name + T("」", "\""));
			}
		}
	}

	private void CheckTrial()
	{
		MusicPlayer player = Plugin.Instance.Player;
		if (player.Current == null || player.CurrentUrl == null || !player.CurrentUrl.Trial || player.Following || trialTold == player.Current.Uid)
		{
			return;
		}
		trialTold = player.Current.Uid;
		string src = player.Current.Source;
		if (Plugin.Instance.Sources.LoggedIn(src))
		{
			Toast(T("这首要 ", "This song needs ") + Sources.Name(src, Chinese) + T(" 会员才能听完整版，现在放的是试听", " VIP for the full song; playing a preview"));
			return;
		}
		Toast(T("只能放试听片段：登录 ", "Preview only: log in to ") + Sources.Name(src, Chinese) + T(" 听完整版", " for the full song"), T("去登录", "Log in"), () =>
		{
			StartLogin(src);
		});
	}

	private static bool AnyLoggedIn()
	{
		Sources sources = Plugin.Instance.Sources;
		string[] ids = Sources.Ids;
		foreach (string text in ids)
		{
			if (sources.LoggedIn(text))
			{
				return true;
			}
		}
		return false;
	}

	private void Welcome()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		float num = 321.33334f;
		float num2 = 70f;
		Label((Transform)(object)nowRoot, T("先登录一个音乐平台？", "Log in to a music service first?"), 0f, num2 - 56f, 1000f, 30f, Cream, (TextAlignmentOptions)514);
		Label((Transform)(object)nowRoot, T("三家可以都登。搜歌时会自动挑能听完整版的那一家。登录只存在你这台电脑上。", "You can log in to all three; search picks the one that plays the full song. Logins stay on this PC."), 0f, num2 - 14f, 1000f, 15f, Faded, (TextAlignmentOptions)514);
		for (int i = 0; i < 3; i++)
		{
			string id = Sources.Ids[i];
			float num3 = (float)i * (num + 18f);
			float num4 = num2 + 30f;
			Rounded((Transform)(object)nowRoot, "Card", num3, num4, num, 250f, Plate, 14f);
			Label((Transform)(object)nowRoot, Sources.Name(id, Chinese), num3 + 20f, num4 + 16f, num - 40f, 21f, Cream, (TextAlignmentOptions)4097);
			float num5 = num4 + 58f;
			string[] array = Gains[id];
			foreach (string text in array)
			{
				bool flag = text[0] == '+';
				IconImg((Transform)(object)nowRoot, flag ? "check" : "x", num3 + 20f, num5 + 4f, 16f, flag ? Hex("7BD86B") : Faded);
				TextMeshProUGUI val = Label((Transform)(object)nowRoot, text.Substring(1), num3 + 44f, num5, num - 64f, 14f, flag ? Cream : Faded, (TextAlignmentOptions)4097);
				((TMP_Text)val).textWrappingMode = (TextWrappingModes)1;
				((TMP_Text)val).rectTransform.sizeDelta = new Vector2(num - 64f, 44f);
				((TMP_Text)val).alignment = (TextAlignmentOptions)257;
				num5 += 44f;
			}
			bool flag2 = Plugin.Instance.Sources.Expired(id);
			Pill((Transform)(object)nowRoot, flag2 ? T("登录过期了，重新扫码", "Expired — scan again") : T("扫码登录", "Log in"), num3 + 20f, num4 + 194f, num - 40f, 40f, on: true, () =>
			{
				StartLogin(id);
			}, 16f);
		}
		Pill((Transform)(object)nowRoot, T("先不登录，直接去搜歌（免费歌能听）  ›", "Skip — search now (free songs play)  ›"), 300f, num2 + 300f, 400f, 40f, on: false, () =>
		{
			SetTab(0);
		}, 15f);
	}

	private string GainsText(string id)
	{
		StringBuilder stringBuilder = new StringBuilder(T("登录 ", "With ") + Sources.Name(id, Chinese) + T(" 后：\n", ":\n"));
		string[] array = Gains[id];
		foreach (string text in array)
		{
			if (text[0] == '+')
			{
				stringBuilder.Append("<color=#7BD86B>✓</color> ").Append(text.Substring(1)).Append('\n');
			}
		}
		if (pendingList != null)
		{
			stringBuilder.Append("\n<color=#F1C100>").Append(T("扫完接着放「", "Then plays \"")).Append(pendingList[pendingIndex].Name)
				.Append(T("」", "\""))
				.Append("</color>");
		}
		return stringBuilder.ToString();
	}

	private void BuildWheel()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		MakeShapes();
		wheelRoot = Node((Transform)(object)root, "Wheel");
		Place(wheelRoot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 460f));
		string[] wheelNames = WheelNames;
		for (int i = 0; i < 6; i++)
		{
			RectTransform val = Node((Transform)(object)wheelRoot, "Seg");
			Stretch(val);
			Image val2 = ((Component)val).gameObject.AddComponent<Image>();
			val2.sprite = sCircle;
			val2.type = (Image.Type)3;
			val2.fillMethod = (Image.FillMethod)4;
			val2.fillOrigin = 2;
			val2.fillClockwise = true;
			val2.fillAmount = 0.16066667f;
			((Graphic)val2).color = new Color(0.09f, 0.083f, 0.07f, 0.88f);
			((Graphic)val2).raycastTarget = false;
			((Transform)val).localRotation = Quaternion.Euler(0f, 0f, 30f - (float)i * 60f);
			wheelSeg[i] = val2;
			float num = (float)i * 60f * ((float)Math.PI / 180f);
			float num2 = 166f;
			Vector2 val3 = new Vector2(Mathf.Sin(num) * num2, Mathf.Cos(num) * num2);
			RectTransform val4 = Node((Transform)(object)wheelRoot, "Icon");
			Place(val4, new Vector2(0.5f, 0.5f), val3 + new Vector2(0f, 14f), new Vector2(38f, 38f));
			Image val5 = ((Component)val4).gameObject.AddComponent<Image>();
			val5.sprite = Icons.Get(WheelIcons[i]);
			((Graphic)val5).color = Cream;
			((Graphic)val5).raycastTarget = false;
			Text((Transform)(object)wheelRoot, wheelNames[i], 17f, Cream, (TextAlignmentOptions)514, new Vector2(0.5f, 0.5f), val3 + new Vector2(0f, -22f), new Vector2(150f, 30f));
		}
		RectTransform val6 = Node((Transform)(object)wheelRoot, "Hole");
		Place(val6, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(164f, 164f));
		Image val7 = ((Component)val6).gameObject.AddComponent<Image>();
		val7.sprite = sCircle;
		((Graphic)val7).color = new Color(0.07f, 0.065f, 0.055f, 0.92f);
		((Graphic)val7).raycastTarget = false;
		wheelSong = Text((Transform)(object)wheelRoot, "", 17f, White, (TextAlignmentOptions)514, new Vector2(0.5f, 0.5f), new Vector2(0f, 14f), new Vector2(150f, 30f));
		Fit(wheelSong, 11f);
		wheelPick = Text((Transform)(object)wheelRoot, "", 14f, Gold, (TextAlignmentOptions)514, new Vector2(0.5f, 0.5f), new Vector2(0f, -16f), new Vector2(150f, 26f));
		((Component)wheelRoot).gameObject.SetActive(false);
		flashRoot = Node((Transform)(object)root, "Flash");
		Place(flashRoot, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(460f, 52f));
		Image val8 = ((Component)flashRoot).gameObject.AddComponent<Image>();
		val8.sprite = sRound;
		val8.type = (Image.Type)1;
		val8.pixelsPerUnitMultiplier = 0.9230769f;
		((Graphic)val8).color = new Color(0.07f, 0.065f, 0.055f, 0.85f);
		((Graphic)val8).raycastTarget = false;
		flashGroup = ((Component)flashRoot).gameObject.AddComponent<CanvasGroup>();
		flashGroup.blocksRaycasts = false;
		flashText = Text((Transform)(object)flashRoot, "", 20f, White, (TextAlignmentOptions)514, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(440f, 40f));
		flashGroup.alpha = 0f;
	}

	internal void ShowWheel()
	{
		if (!Open && !WheelOpen && Resolve())
		{
			if ((Object)(object)wheelRoot == (Object)null)
			{
				BuildWheel();
			}
			WheelOpen = true;
			wheelPickIdx = -1;
			Track current = Plugin.Instance.Player.Current;
			((TMP_Text)wheelSong).text = ((current != null) ? current.Name : T("没有在放歌", "Nothing playing"));
			((Component)wheelRoot).gameObject.SetActive(true);
			((Transform)wheelRoot).SetAsLastSibling();
			Cursor.visible = true;
			Cursor.lockState = (CursorLockMode)0;
			PanelInputPatch.Apply();
			UpdateWheel();
		}
	}

	private void UpdateWheel()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (WheelOpen)
		{
			Vector2 val = (Vector2)(Input.mousePosition) - new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			float num = (float)Screen.height / 1080f;
			if (val.magnitude < 70f * num)
			{
				wheelPickIdx = -1;
			}
			else
			{
				float num2 = Mathf.Atan2(val.x, val.y) * 57.29578f;
				wheelPickIdx = Mathf.FloorToInt(Mathf.Repeat(num2 + 30f, 360f) / 60f) % 6;
			}
			for (int i = 0; i < 6; i++)
			{
				((Graphic)wheelSeg[i]).color = ((i == wheelPickIdx) ? new Color(0.85f, 0.38f, 0.16f, 0.94f) : new Color(0.09f, 0.083f, 0.07f, 0.88f));
			}
			((TMP_Text)wheelPick).text = ((wheelPickIdx < 0) ? T("中间松开 = 取消", "Centre = cancel") : (T("松开：", "Release: ") + WheelNames[wheelPickIdx]));
		}
	}

	internal void WheelRelease()
	{
		if (!WheelOpen)
		{
			return;
		}
		UpdateWheel();
		WheelOpen = false;
		((Component)wheelRoot).gameObject.SetActive(false);
		int num = wheelPickIdx;
		if (!Open)
		{
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)1;
		}
		MusicPlayer player = Plugin.Instance.Player;
		switch (num)
		{
		case 0:
			player.TogglePause();
			Flash((player.State == PlayState.Paused) ? T("已暂停", "Paused") : T("继续播放", "Playing"));
			break;
		case 1:
			player.Next();
			Flash(T("下一首", "Next"));
			break;
		case 2:
			Plugin.ShowLyrics.Value = !Plugin.ShowLyrics.Value;
			Flash(Plugin.ShowLyrics.Value ? T("歌词已打开", "Lyrics on") : T("歌词已关闭", "Lyrics off"));
			break;
		case 3:
			Show(open: true);
			break;
		case 4:
			if (Plugin.Volume.Value > 0f)
			{
				wheelVolume = Plugin.Volume.Value;
				SetVolume(0f);
				Flash(T("已静音", "Muted"));
			}
			else
			{
				SetVolume((wheelVolume > 0f) ? wheelVolume : 0.7f);
				Flash(T("取消静音", "Unmuted"));
			}
			break;
		case 5:
			player.Previous();
			Flash(T("上一首", "Previous"));
			break;
		}
	}

	internal void TestWheelCancel()
	{
		WheelOpen = false;
		if ((Object)(object)wheelRoot != (Object)null)
		{
			((Component)wheelRoot).gameObject.SetActive(false);
		}
	}

	private void Flash(string s)
	{
		if (!((Object)(object)flashRoot == (Object)null))
		{
			((TMP_Text)flashText).text = s;
			((Transform)flashRoot).SetAsLastSibling();
			flashUntil = UnityEngine.Time.unscaledTime + 1.3f;
		}
	}

	private void UpdateFlash(float dt)
	{
		if (!((Object)(object)flashGroup == (Object)null))
		{
			flashGroup.alpha = Mathf.MoveTowards(flashGroup.alpha, (UnityEngine.Time.unscaledTime < flashUntil) ? 1f : 0f, dt / 0.2f);
			if (WheelOpen)
			{
				UpdateWheel();
			}
		}
	}

	static PlayerPanel()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
	}
}
