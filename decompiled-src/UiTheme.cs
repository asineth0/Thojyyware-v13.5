using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class UiTheme
{
	public struct T0054
	{
		public string Name;

		public Color32 WinBg;

		public Color32 SideBg;

		public Color32 CardBg;

		public Color32 WellBg;

		public Color32 BtnBg;

		public Color32 BtnHover;

		public Color32 BtnActive;

		public Color32 SegThumb;

		public Color32 NavActive;

		public Color32 NavHover;

		public Color32 SwitchOff;

		public Color32 TitleText;

		public Color32 PrimaryText;

		public Color32 MutedText;

		public Color32 SubtleText;
	}

	public static readonly T0054[] F0321 = new T0054[4]
	{
		new T0054
		{
			Name = "Classic Purple",
			WinBg = new Color32((byte)12, (byte)11, (byte)17, (byte)252),
			SideBg = new Color32((byte)8, (byte)7, (byte)12, byte.MaxValue),
			CardBg = new Color32((byte)20, (byte)18, (byte)29, byte.MaxValue),
			WellBg = new Color32((byte)14, (byte)12, (byte)21, byte.MaxValue),
			BtnBg = new Color32((byte)29, (byte)26, (byte)43, byte.MaxValue),
			BtnHover = new Color32((byte)39, (byte)35, (byte)58, byte.MaxValue),
			BtnActive = new Color32((byte)50, (byte)45, (byte)74, byte.MaxValue),
			SegThumb = new Color32((byte)41, (byte)36, (byte)61, byte.MaxValue),
			NavActive = new Color32((byte)33, (byte)28, (byte)50, byte.MaxValue),
			NavHover = new Color32((byte)23, (byte)20, (byte)35, byte.MaxValue),
			SwitchOff = new Color32((byte)43, (byte)38, (byte)61, byte.MaxValue),
			TitleText = new Color32((byte)245, (byte)245, (byte)247, byte.MaxValue),
			PrimaryText = new Color32((byte)226, (byte)224, (byte)236, byte.MaxValue),
			MutedText = new Color32((byte)148, (byte)144, (byte)166, byte.MaxValue),
			SubtleText = new Color32((byte)102, (byte)97, (byte)120, byte.MaxValue)
		},
		new T0054
		{
			Name = "Pure Pitch Noir",
			WinBg = new Color32((byte)8, (byte)8, (byte)11, (byte)254),
			SideBg = new Color32((byte)5, (byte)5, (byte)7, byte.MaxValue),
			CardBg = new Color32((byte)15, (byte)15, (byte)20, byte.MaxValue),
			WellBg = new Color32((byte)10, (byte)10, (byte)14, byte.MaxValue),
			BtnBg = new Color32((byte)23, (byte)23, (byte)30, byte.MaxValue),
			BtnHover = new Color32((byte)33, (byte)33, (byte)42, byte.MaxValue),
			BtnActive = new Color32((byte)44, (byte)44, (byte)56, byte.MaxValue),
			SegThumb = new Color32((byte)35, (byte)35, (byte)45, byte.MaxValue),
			NavActive = new Color32((byte)26, (byte)26, (byte)35, byte.MaxValue),
			NavHover = new Color32((byte)18, (byte)18, (byte)24, byte.MaxValue),
			SwitchOff = new Color32((byte)38, (byte)38, (byte)48, byte.MaxValue),
			TitleText = new Color32((byte)248, (byte)248, (byte)252, byte.MaxValue),
			PrimaryText = new Color32((byte)224, (byte)225, (byte)234, byte.MaxValue),
			MutedText = new Color32((byte)146, (byte)148, (byte)162, byte.MaxValue),
			SubtleText = new Color32((byte)96, (byte)98, (byte)112, byte.MaxValue)
		},
		new T0054
		{
			Name = "Midnight Obsidian",
			WinBg = new Color32((byte)12, (byte)13, (byte)20, (byte)253),
			SideBg = new Color32((byte)9, (byte)10, (byte)16, byte.MaxValue),
			CardBg = new Color32((byte)18, (byte)20, (byte)30, byte.MaxValue),
			WellBg = new Color32((byte)13, (byte)14, (byte)22, byte.MaxValue),
			BtnBg = new Color32((byte)26, (byte)29, (byte)42, byte.MaxValue),
			BtnHover = new Color32((byte)35, (byte)39, (byte)56, byte.MaxValue),
			BtnActive = new Color32((byte)46, (byte)51, (byte)72, byte.MaxValue),
			SegThumb = new Color32((byte)36, (byte)40, (byte)58, byte.MaxValue),
			NavActive = new Color32((byte)28, (byte)32, (byte)48, byte.MaxValue),
			NavHover = new Color32((byte)20, (byte)23, (byte)35, byte.MaxValue),
			SwitchOff = new Color32((byte)38, (byte)42, (byte)58, byte.MaxValue),
			TitleText = new Color32((byte)242, (byte)244, (byte)252, byte.MaxValue),
			PrimaryText = new Color32((byte)212, (byte)217, (byte)232, byte.MaxValue),
			MutedText = new Color32((byte)138, (byte)145, (byte)168, byte.MaxValue),
			SubtleText = new Color32((byte)92, (byte)98, (byte)120, byte.MaxValue)
		},
		new T0054
		{
			Name = "Frosted Slate",
			WinBg = new Color32((byte)22, (byte)23, (byte)30, (byte)248),
			SideBg = new Color32((byte)17, (byte)18, (byte)24, byte.MaxValue),
			CardBg = new Color32((byte)29, (byte)31, (byte)40, byte.MaxValue),
			WellBg = new Color32((byte)20, (byte)21, (byte)28, byte.MaxValue),
			BtnBg = new Color32((byte)39, (byte)42, (byte)53, byte.MaxValue),
			BtnHover = new Color32((byte)50, (byte)54, (byte)68, byte.MaxValue),
			BtnActive = new Color32((byte)62, (byte)67, (byte)84, byte.MaxValue),
			SegThumb = new Color32((byte)48, (byte)52, (byte)66, byte.MaxValue),
			NavActive = new Color32((byte)37, (byte)40, (byte)52, byte.MaxValue),
			NavHover = new Color32((byte)28, (byte)30, (byte)40, byte.MaxValue),
			SwitchOff = new Color32((byte)48, (byte)52, (byte)66, byte.MaxValue),
			TitleText = new Color32((byte)244, (byte)246, (byte)252, byte.MaxValue),
			PrimaryText = new Color32((byte)218, (byte)222, (byte)234, byte.MaxValue),
			MutedText = new Color32((byte)148, (byte)154, (byte)172, byte.MaxValue),
			SubtleText = new Color32((byte)102, (byte)108, (byte)126, byte.MaxValue)
		}
	};

	public static readonly (string Name, Color32 Color)[] F0322 = new (string, Color32)[6]
	{
		("Classic Purple", new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)),
		("Royal Violet", new Color32((byte)168, (byte)85, (byte)247, byte.MaxValue)),
		("Crisp White", new Color32((byte)236, (byte)233, (byte)252, byte.MaxValue)),
		("Arctic Cyan", new Color32((byte)46, (byte)176, (byte)218, byte.MaxValue)),
		("Emerald", new Color32((byte)52, (byte)172, (byte)110, byte.MaxValue)),
		("Rose", new Color32((byte)228, (byte)86, (byte)118, byte.MaxValue))
	};

	public static readonly (string Name, Color32 Color)[] F0323 = new (string, Color32)[13]
	{
		("Pure White", new Color32((byte)242, (byte)245, (byte)250, byte.MaxValue)),
		("Ice Blue", new Color32((byte)96, (byte)165, (byte)250, byte.MaxValue)),
		("Cyber Cyan", new Color32((byte)34, (byte)211, (byte)238, byte.MaxValue)),
		("Electric", new Color32((byte)99, (byte)102, (byte)241, byte.MaxValue)),
		("Emerald", new Color32((byte)52, (byte)211, (byte)153, byte.MaxValue)),
		("Acid Lime", new Color32((byte)163, (byte)230, (byte)53, byte.MaxValue)),
		("Solar Gold", new Color32((byte)251, (byte)191, (byte)36, byte.MaxValue)),
		("Amethyst", new Color32((byte)192, (byte)132, (byte)252, byte.MaxValue)),
		("Hot Magenta", new Color32((byte)244, (byte)114, (byte)182, byte.MaxValue)),
		("Crimson", new Color32((byte)248, (byte)81, (byte)73, byte.MaxValue)),
		("Sunset Coral", new Color32((byte)251, (byte)133, (byte)82, byte.MaxValue)),
		("Deep Shadow", new Color32((byte)38, (byte)42, (byte)52, byte.MaxValue)),
		("Custom Hex", new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue))
	};

	public static Color F0324 = Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue));

	public static Color F0325 = Color32.op_Implicit(new Color32((byte)250, (byte)248, byte.MaxValue, byte.MaxValue));

	[CompilerGenerated]
	private static bool F0326;

	public static bool F0327 = false;

	[CompilerGenerated]
	private static float F0328 = 0.86f;

	public static bool F0329 = true;

	public static float F0330 = 0.9f;

	private static int F0331 = -1;

	private static int F0332 = -1;

	private static float F0333 = -1f;

	private static bool F0334 = false;

	private static string F0335 = "";

	private static string F0336 = "";

	public static Color F0337 = Color32.op_Implicit(new Color32((byte)245, (byte)245, (byte)247, byte.MaxValue));

	public static Color F0338 = Color32.op_Implicit(new Color32((byte)226, (byte)224, (byte)236, byte.MaxValue));

	public static Color F0339 = Color32.op_Implicit(new Color32((byte)148, (byte)144, (byte)166, byte.MaxValue));

	public static Color F0340 = Color32.op_Implicit(new Color32((byte)102, (byte)97, (byte)120, byte.MaxValue));

	public static Color F0341 = Color32.op_Implicit(new Color32((byte)20, (byte)18, (byte)29, byte.MaxValue));

	public static readonly Color F0342 = new Color(1f, 1f, 1f, 0.052f);

	public static readonly Color F0343 = Color32.op_Implicit(new Color32((byte)46, (byte)174, (byte)98, byte.MaxValue));

	public static readonly Color F0344 = Color32.op_Implicit(new Color32((byte)229, (byte)83, (byte)75, byte.MaxValue));

	public static readonly Color F0345 = Color32.op_Implicit(new Color32((byte)226, (byte)178, (byte)54, byte.MaxValue));

	public static readonly Color F0346 = Color32.op_Implicit(new Color32((byte)236, (byte)98, (byte)90, byte.MaxValue));

	public static GUIStyle F0347;

	public static GUIStyle F0348;

	public static GUIStyle F0349;

	public static GUIStyle F0350;

	public static GUIStyle F0351;

	public static GUIStyle F0352;

	public static GUIStyle F0353;

	public static GUIStyle F0354;

	public static GUIStyle F0355;

	public static GUIStyle F0356;

	public static GUIStyle F0357;

	public static GUIStyle F0358;

	public static GUIStyle F0359;

	public static GUIStyle F0360;

	public static GUIStyle F0361;

	public static GUIStyle F0362;

	public static GUIStyle F0363;

	public static GUIStyle F0364;

	public static GUIStyle F0365;

	public static GUIStyle F0366;

	public static GUIStyle F0367;

	public static GUIStyle F0368;

	public static GUIStyle F0369;

	public static GUIStyle F0370;

	public static GUIStyle F0371;

	public static GUIStyle F0372;

	public static GUIStyle F0373;

	public static GUIStyle F0374;

	public static GUIStyle F0375;

	public static GUIStyle F0376;

	public static GUIStyle F0377;

	public static GUIStyle F0378;

	public static GUIStyle F0379;

	public static GUIStyle F0380;

	public static GUIStyle F0381;

	public static GUIStyle F0382;

	public static GUIStyle F0383;

	public static GUIStyle F0384;

	public static GUIStyle F0385;

	public static GUIStyle F0386;

	public static GUIStyle F0387;

	public static GUIStyle F0388;

	public static GUIStyle F0389;

	public static GUIStyle F0390;

	public static GUIStyle F0391;

	private static GUIStyle F0392;

	private static GUIStyle F0393;

	private static GUIStyle F0394;

	public static Texture2D F0395;

	public static Texture2D F0396;

	public static bool F0397 = true;

	internal static float F0398;

	private static Font F0399;

	private static Font F0400;

	private static Font F0401;

	private static Font F0402;

	private static Font F0403;

	private static bool F0404;

	public static readonly HashSet<KeyCode> F0405 = new HashSet<KeyCode>();

	public static bool F0406;

	public const float F0407 = 34f;

	public const float F0408 = 19f;

	public static readonly Dictionary<string, float> F0409 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0410 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0411 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0412 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0413 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0414 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0415 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0416 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0417 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0418 = new Dictionary<string, float>();

	public static readonly Dictionary<string, float> F0419 = new Dictionary<string, float>();

	public static readonly Dictionary<string, bool> F0420 = new Dictionary<string, bool>();

	public static string F0421;

	private static readonly GUIContent F0422 = new GUIContent("thojyy.cc");

	private static readonly GUIContent F0423 = new GUIContent();

	public static bool IsLightAccent
	{
		[CompilerGenerated]
		get
		{
			return F0326;
		}
		[CompilerGenerated]
		private set
		{
			F0326 = f;
		}
	}

	public static float MenuOpacity
	{
		[CompilerGenerated]
		get
		{
			return F0328;
		}
		[CompilerGenerated]
		private set
		{
			F0328 = f;
		}
	}

	public static Font UiFont => F0399;

	public static Color M0468(int P_0)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return Color32.op_Implicit(F0323[Mathf.Clamp(P_0, 0, F0323.Length - 1)].Color);
	}

	public static bool M0469(string P_0, out Color32 P_1)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		P_1 = new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue);
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		string text = P_0.Trim();
		if (text.StartsWith("#"))
		{
			text = text.Substring(1);
		}
		if (text.Length != 6)
		{
			return false;
		}
		try
		{
			byte b = Convert.ToByte(text.Substring(0, 2), 16);
			byte b2 = Convert.ToByte(text.Substring(2, 2), 16);
			byte b3 = Convert.ToByte(text.Substring(4, 2), 16);
			P_1 = new Color32(b, b2, b3, byte.MaxValue);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool M0470(string P_0, out Color P_1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		bool result = M0469(P_0, out var val);
		P_1 = Color32.op_Implicit(val);
		return result;
	}

	public static string M0471(Color32 P_0)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return $"#{P_0.r:X2}{P_0.g:X2}{P_0.b:X2}";
	}

	public static void EnsureStyles()
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected Obj, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02ad: Expected Obj, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected Obj, but got Unknown
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected Obj, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected Obj, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected Obj, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected Obj, but got Unknown
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Expected Obj, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected Obj, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected Obj, but got Unknown
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Expected Obj, but got Unknown
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected Obj, but got Unknown
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Expected Obj, but got Unknown
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected Obj, but got Unknown
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Expected Obj, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected Obj, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected Obj, but got Unknown
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Expected Obj, but got Unknown
		if (F0404)
		{
			return;
		}
		F0404 = true;
		UiTextureLibrary.BuildIcons();
		try
		{
			F0399 = Font.CreateDynamicFontFromOSFont("Segoe UI", 14);
			if ((Object)(object)F0399 != (Object)null)
			{
				((Object)F0399).hideFlags = (HideFlags)61;
			}
		}
		catch
		{
			F0399 = null;
		}
		try
		{
			F0400 = Font.CreateDynamicFontFromOSFont(new string[2] { "Segoe UI Semibold", "Segoe UI" }, 14);
			if ((Object)(object)F0400 != (Object)null)
			{
				((Object)F0400).hideFlags = (HideFlags)61;
			}
		}
		catch
		{
			F0400 = F0399;
		}
		if ((Object)(object)F0400 == (Object)null)
		{
			F0400 = F0399;
		}
		try
		{
			F0401 = Font.CreateDynamicFontFromOSFont("Segoe UI", 78);
			if ((Object)(object)F0401 != (Object)null)
			{
				((Object)F0401).hideFlags = (HideFlags)61;
			}
		}
		catch
		{
			F0401 = null;
		}
		try
		{
			F0402 = Font.CreateDynamicFontFromOSFont("Segoe UI", 60);
			if ((Object)(object)F0402 != (Object)null)
			{
				((Object)F0402).hideFlags = (HideFlags)61;
			}
		}
		catch
		{
			F0402 = null;
		}
		try
		{
			F0403 = Font.CreateDynamicFontFromOSFont("Segoe UI", 12);
			if ((Object)(object)F0403 != (Object)null)
			{
				((Object)F0403).hideFlags = (HideFlags)61;
			}
		}
		catch
		{
			F0403 = null;
		}
		F0395 = M0482(32);
		F0396 = M0483(80, 20f);
		F0363 = M0480(18, 13, 6.5f, 6, Color.white, Color.clear);
		F0364 = M0480(38, 22, 9.5f, 9, Color.white, Color.clear);
		F0365 = M0480(18, 11, 5f, 4, Color.white, Color.clear);
		GUIStyle val = new GUIStyle
		{
			font = F0399,
			fontSize = 14,
			fontStyle = (FontStyle)0,
			fixedHeight = 0f,
			fixedWidth = 0f,
			stretchWidth = false,
			stretchHeight = false,
			contentOffset = Vector2.zero
		};
		val.normal.textColor = F0338;
		val.hover.textColor = F0338;
		val.active.textColor = F0338;
		val.focused.textColor = F0338;
		val.wordWrap = false;
		val.clipping = (TextClipping)1;
		val.alignment = (TextAnchor)3;
		val.padding = new RectOffset(0, 0, 0, 0);
		val.margin = new RectOffset(0, 0, 0, 0);
		val.border = new RectOffset(0, 0, 0, 0);
		val.overflow = new RectOffset(0, 0, 0, 0);
		F0379 = val;
		Font font = (((Object)(object)F0400 != (Object)null) ? F0400 : F0399);
		F0380 = new GUIStyle(F0379)
		{
			font = font,
			fontStyle = (FontStyle)1
		};
		F0381 = new GUIStyle(F0379)
		{
			alignment = (TextAnchor)4
		};
		F0382 = new GUIStyle(F0379)
		{
			font = font,
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1
		};
		F0383 = new GUIStyle(F0379)
		{
			fontSize = 12,
			alignment = (TextAnchor)4
		};
		F0384 = new GUIStyle(F0379)
		{
			font = font,
			fontSize = 12,
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1
		};
		GUIStyle val2 = new GUIStyle(F0379)
		{
			font = font,
			fontSize = 19,
			fontStyle = (FontStyle)1
		};
		val2.normal.textColor = F0337;
		F0375 = val2;
		GUIStyle val3 = new GUIStyle(F0379)
		{
			font = font,
			fontSize = 16,
			fontStyle = (FontStyle)1
		};
		val3.normal.textColor = F0337;
		F0376 = val3;
		GUIStyle val4 = new GUIStyle(F0379)
		{
			font = font,
			fontSize = 13,
			fontStyle = (FontStyle)1
		};
		val4.normal.textColor = Color.Lerp(F0338, F0337, 0.35f);
		F0377 = val4;
		GUIStyle val5 = new GUIStyle(F0379)
		{
			fontSize = 12,
			fontStyle = (FontStyle)0,
			alignment = (TextAnchor)5
		};
		val5.normal.textColor = F0339;
		F0378 = val5;
		GUIStyle val6 = new GUIStyle(F0379)
		{
			fontSize = 12
		};
		val6.normal.textColor = F0339;
		F0385 = val6;
		F0386 = new GUIStyle(F0385)
		{
			alignment = (TextAnchor)5
		};
		GUIStyle val7 = new GUIStyle(F0385)
		{
			fontSize = 12,
			wordWrap = true,
			clipping = (TextClipping)0,
			alignment = (TextAnchor)0
		};
		val7.normal.textColor = F0339;
		F0387 = val7;
		GUIStyle val8 = new GUIStyle(F0379)
		{
			font = font,
			fontSize = 13,
			fontStyle = (FontStyle)1,
			alignment = (TextAnchor)5
		};
		val8.normal.textColor = F0337;
		F0388 = val8;
		GUIStyle val9 = new GUIStyle(F0381)
		{
			fontSize = 11
		};
		val9.normal.textColor = F0340;
		F0389 = val9;
		GUIStyle val10 = new GUIStyle(F0382)
		{
			font = font,
			fontSize = 11
		};
		val10.normal.textColor = F0338;
		F0390 = val10;
		GUIStyle val11 = new GUIStyle(F0379)
		{
			fontSize = 13,
			contentOffset = new Vector2(0f, -1.5f)
		};
		val11.normal.textColor = F0337;
		val11.hover.textColor = F0337;
		val11.focused.textColor = F0337;
		val11.active.textColor = F0337;
		F0391 = val11;
		F0392 = new GUIStyle(F0382)
		{
			font = (((Object)(object)F0401 != (Object)null) ? F0401 : F0399),
			fontSize = 78,
			fontStyle = (FontStyle)1,
			clipping = (TextClipping)0
		};
		F0393 = new GUIStyle(F0382)
		{
			font = (((Object)(object)F0402 != (Object)null) ? F0402 : F0399),
			fontSize = 60,
			fontStyle = (FontStyle)1,
			clipping = (TextClipping)0
		};
		F0394 = new GUIStyle(F0382)
		{
			font = (((Object)(object)F0403 != (Object)null) ? F0403 : F0399),
			fontSize = 12,
			fontStyle = (FontStyle)1,
			alignment = (TextAnchor)4,
			clipping = (TextClipping)1
		};
		M0475(0);
		M0476(0);
	}

	private static Color M0473(Color32 P_0, float P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		return new Color((float)(int)P_0.r / 255f, (float)(int)P_0.g / 255f, (float)(int)P_0.b / 255f, Mathf.Clamp01((float)(int)P_0.a / 255f * P_1));
	}

	public static void ApplyTheme(CheatConfig P_0)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return;
		}
		F0327 = P_0.UseGreenSwitches;
		F0329 = P_0.ShowBrandBackdrop;
		F0330 = Mathf.Clamp(P_0.BrandBackdropOpacity, 0.15f, 1.5f);
		int num = Mathf.Clamp(P_0.ThemePreset, 0, F0321.Length - 1);
		int num2 = Mathf.Clamp(P_0.AccentIndex, 0, F0322.Length - 1);
		float num3 = Mathf.Clamp(P_0.MenuOpacity, 0.65f, 0.98f);
		string text = P_0.CustomSwatchHex ?? "#8B5CF6";
		if (!string.Equals(text, F0336, StringComparison.OrdinalIgnoreCase))
		{
			F0336 = text;
			if (M0469(text, out var item))
			{
				F0323[F0323.Length - 1] = (Name: "Custom Hex", Color: item);
			}
		}
		bool useCustomAccent = P_0.UseCustomAccent;
		string text2 = P_0.CustomAccentHex ?? "#8B5CF6";
		bool num4 = num != F0332 || Mathf.Abs(num3 - F0333) > 0.015f;
		bool flag = num2 != F0331 || useCustomAccent != F0334 || (useCustomAccent && !string.Equals(text2, F0335, StringComparison.OrdinalIgnoreCase));
		if (num4)
		{
			M0475(num, num3);
		}
		if (num4 | flag)
		{
			F0331 = num2;
			F0334 = useCustomAccent;
			F0335 = text2;
			Color32 accentColor = F0322[num2].Color;
			if (useCustomAccent && M0469(text2, out var val))
			{
				accentColor = val;
			}
			SetAccentColor(accentColor);
		}
	}

	private static void M0475(int P_0, float P_1 = 0.86f)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Expected Obj, but got Unknown
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Expected Obj, but got Unknown
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Expected Obj, but got Unknown
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_095c: Expected Obj, but got Unknown
		F0332 = P_0;
		F0333 = P_1;
		MenuOpacity = P_1;
		T0054 t = F0321[P_0];
		F0337 = Color32.op_Implicit(t.TitleText);
		F0338 = Color32.op_Implicit(t.PrimaryText);
		F0339 = Color32.op_Implicit(t.MutedText);
		F0340 = Color32.op_Implicit(t.SubtleText);
		F0341 = Color32.op_Implicit(t.CardBg);
		if (F0375 != null)
		{
			F0375.normal.textColor = F0337;
		}
		if (F0376 != null)
		{
			F0376.normal.textColor = F0337;
		}
		if (F0377 != null)
		{
			F0377.normal.textColor = Color.Lerp(F0338, F0337, 0.35f);
		}
		if (F0378 != null)
		{
			F0378.normal.textColor = F0339;
		}
		if (F0385 != null)
		{
			F0385.normal.textColor = F0339;
		}
		if (F0387 != null)
		{
			F0387.normal.textColor = F0339;
		}
		if (F0388 != null)
		{
			F0388.normal.textColor = F0337;
		}
		if (F0389 != null)
		{
			F0389.normal.textColor = F0340;
		}
		if (F0390 != null)
		{
			F0390.normal.textColor = F0338;
		}
		if (F0391 != null)
		{
			F0391.normal.textColor = F0337;
			F0391.hover.textColor = F0337;
			F0391.focused.textColor = F0337;
			F0391.active.textColor = F0337;
		}
		M0478(ref F0347);
		M0478(ref F0348);
		M0478(ref F0349);
		M0478(ref F0350);
		M0478(ref F0351);
		M0478(ref F0352);
		M0478(ref F0353);
		M0478(ref F0354);
		M0478(ref F0355);
		M0478(ref F0356);
		M0478(ref F0357);
		M0478(ref F0358);
		M0478(ref F0359);
		M0478(ref F0360);
		M0478(ref F0361);
		M0478(ref F0369);
		M0478(ref F0371);
		M0478(ref F0372);
		M0478(ref F0373);
		if (F0374 != null)
		{
			if ((Object)(object)F0374.normal.background != (Object)null)
			{
				Object.Destroy((Object)(object)F0374.normal.background);
			}
			if ((Object)(object)F0374.focused.background != (Object)null)
			{
				Object.Destroy((Object)(object)F0374.focused.background);
			}
		}
		F0347 = M0480(64, 64, 14f, 16, M0473(t.WinBg, P_1), new Color(1f, 1f, 1f, 0.13f), 0.095f);
		F0348 = M0480(48, 48, 10f, 12, M0473(t.SideBg, Mathf.Clamp01(P_1 * 0.94f)), new Color(1f, 1f, 1f, 0.068f), 0.042f);
		F0349 = M0480(48, 48, 10f, 12, M0473(t.CardBg, Mathf.Clamp01(P_1 * 0.96f)), new Color(1f, 1f, 1f, 0.082f), 0.048f);
		F0350 = M0480(32, 32, 7f, 9, M0473(t.WellBg, Mathf.Clamp01(P_1 * 0.92f)), new Color(1f, 1f, 1f, 0.064f));
		F0351 = M0480(32, 32, 6f, 8, M0473(t.BtnBg, Mathf.Clamp01(P_1 * 0.97f)), new Color(1f, 1f, 1f, 0.082f), 0.022f);
		F0352 = M0480(32, 32, 6f, 8, Color32.op_Implicit(t.BtnHover), new Color(1f, 1f, 1f, 0.145f), 0.032f);
		F0353 = M0480(32, 32, 6f, 8, Color32.op_Implicit(t.BtnActive), new Color(1f, 1f, 1f, 0.18f));
		F0354 = M0480(32, 32, 6f, 8, Color32.op_Implicit(new Color32((byte)46, (byte)18, (byte)26, byte.MaxValue)), new Color(0.95f, 0.35f, 0.42f, 0.3f));
		F0355 = M0480(32, 32, 6f, 8, Color32.op_Implicit(new Color32((byte)68, (byte)24, (byte)34, byte.MaxValue)), new Color(0.95f, 0.4f, 0.48f, 0.48f));
		F0356 = M0480(32, 32, 6f, 8, Color32.op_Implicit(t.SegThumb), new Color(1f, 1f, 1f, 0.125f), 0.034f);
		F0357 = M0480(32, 32, 7f, 9, Color32.op_Implicit(t.NavActive), new Color(1f, 1f, 1f, 0.105f), 0.024f);
		F0358 = M0480(32, 32, 7f, 9, Color32.op_Implicit(t.NavHover), new Color(1f, 1f, 1f, 0.045f));
		F0359 = M0480(32, 32, 6f, 8, new Color(1f, 1f, 1f, 0.042f), Color.clear);
		F0360 = M0480(36, 20, 9.5f, 10, Color32.op_Implicit(t.SwitchOff), new Color(1f, 1f, 1f, 0.088f));
		F0361 = M0480(36, 20, 9.5f, 10, F0343, new Color(1f, 1f, 1f, 0.145f));
		F0369 = M0480(18, 8, 3f, 3, Color32.op_Implicit(t.SwitchOff), Color.clear);
		F0371 = M0480(8, 20, 3.5f, 4, new Color(1f, 1f, 1f, 0.24f), Color.clear);
		F0372 = M0480(36, 28, 7f, 9, Color32.op_Implicit(new Color32(t.WinBg.r, t.WinBg.g, t.WinBg.b, (byte)240)), new Color(1f, 1f, 1f, 0.115f), 0.045f);
		F0373 = M0480(36, 28, 7f, 9, Color32.op_Implicit(new Color32(t.WinBg.r, t.WinBg.g, t.WinBg.b, (byte)196)), new Color(1f, 1f, 1f, 0.145f), 0.05f);
		Texture2D background = M0481(32, 32, 6f, Color32.op_Implicit(t.WellBg), new Color(1f, 1f, 1f, 0.085f), 0f);
		Texture2D background2 = M0481(32, 32, 6f, Color32.op_Implicit(t.NavHover), new Color(1f, 1f, 1f, 0.24f), 0.02f);
		GUIStyle val = new GUIStyle(GUI.skin.textField)
		{
			font = F0399,
			fontSize = 13,
			fixedHeight = 0f,
			fixedWidth = 0f,
			stretchWidth = false,
			stretchHeight = false,
			contentOffset = new Vector2(0f, -1.5f)
		};
		val.normal.background = background;
		val.normal.textColor = F0338;
		val.hover.background = background;
		val.hover.textColor = F0338;
		val.focused.background = background2;
		val.focused.textColor = F0337;
		val.active.background = background2;
		val.active.textColor = F0337;
		val.border = new RectOffset(8, 8, 8, 8);
		val.padding = new RectOffset(8, 8, 0, 0);
		val.margin = new RectOffset(0, 0, 0, 0);
		val.alignment = (TextAnchor)3;
		val.wordWrap = false;
		val.clipping = (TextClipping)1;
		F0374 = val;
	}

	private static void M0476(int P_0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		F0331 = P_0;
		SetAccentColor(F0322[Mathf.Clamp(P_0, 0, F0322.Length - 1)].Color);
	}

	public static void SetAccentColor(Color32 P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		F0324 = Color32.op_Implicit(P_0);
		IsLightAccent = (0.2126f * (float)(int)P_0.r + 0.7152f * (float)(int)P_0.g + 0.0722f * (float)(int)P_0.b) / 255f > 0.68f;
		F0325 = Color32.op_Implicit(IsLightAccent ? new Color32((byte)18, (byte)15, (byte)28, byte.MaxValue) : new Color32((byte)250, (byte)248, byte.MaxValue, byte.MaxValue));
		Color val = (IsLightAccent ? Color.Lerp(Color32.op_Implicit(P_0), Color32.op_Implicit(new Color32((byte)205, (byte)198, (byte)242, byte.MaxValue)), 0.25f) : Color.Lerp(Color32.op_Implicit(P_0), Color.white, 0.14f));
		Color val2 = Color.Lerp(F0341, Color32.op_Implicit(P_0), 0.22f);
		M0478(ref F0366);
		M0478(ref F0367);
		M0478(ref F0368);
		M0478(ref F0362);
		M0478(ref F0370);
		F0366 = M0480(32, 32, 6f, 8, Color32.op_Implicit(P_0), new Color(1f, 1f, 1f, IsLightAccent ? 0.28f : 0.16f), 0.04f);
		F0367 = M0480(32, 32, 6f, 8, val, new Color(1f, 1f, 1f, IsLightAccent ? 0.38f : 0.22f), 0.05f);
		F0368 = M0480(32, 32, 6f, 8, val2, new Color((float)(int)P_0.r / 255f, (float)(int)P_0.g / 255f, (float)(int)P_0.b / 255f, 0.42f));
		F0362 = M0480(36, 20, 9.5f, 10, Color32.op_Implicit(P_0), new Color(1f, 1f, 1f, IsLightAccent ? 0.22f : 0.14f));
		F0370 = M0480(18, 8, 3f, 3, Color32.op_Implicit(P_0), Color.clear);
	}

	private static void M0478(ref GUIStyle P_0)
	{
		GUIStyle obj = P_0;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			GUIStyleState normal = obj.normal;
			obj2 = ((normal != null) ? normal.background : null);
		}
		if ((Object)obj2 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.normal.background);
		}
		P_0 = null;
	}

	public static void M0479()
	{
		M0478(ref F0347);
		M0478(ref F0348);
		M0478(ref F0349);
		M0478(ref F0350);
		M0478(ref F0351);
		M0478(ref F0352);
		M0478(ref F0353);
		M0478(ref F0354);
		M0478(ref F0355);
		M0478(ref F0356);
		M0478(ref F0357);
		M0478(ref F0358);
		M0478(ref F0359);
		M0478(ref F0360);
		M0478(ref F0361);
		M0478(ref F0362);
		M0478(ref F0363);
		M0478(ref F0364);
		M0478(ref F0365);
		M0478(ref F0366);
		M0478(ref F0367);
		M0478(ref F0368);
		M0478(ref F0369);
		M0478(ref F0370);
		M0478(ref F0371);
		M0478(ref F0372);
		M0478(ref F0373);
		if (F0374 != null)
		{
			if ((Object)(object)F0374.normal.background != (Object)null)
			{
				Object.Destroy((Object)(object)F0374.normal.background);
			}
			if ((Object)(object)F0374.focused.background != (Object)null)
			{
				Object.Destroy((Object)(object)F0374.focused.background);
			}
			F0374 = null;
		}
		if ((Object)(object)F0395 != (Object)null)
		{
			Object.Destroy((Object)(object)F0395);
			F0395 = null;
		}
		if ((Object)(object)F0396 != (Object)null)
		{
			Object.Destroy((Object)(object)F0396);
			F0396 = null;
		}
		if ((Object)(object)F0400 != (Object)null && (Object)(object)F0400 != (Object)(object)F0399)
		{
			Object.Destroy((Object)(object)F0400);
		}
		F0400 = null;
		if ((Object)(object)F0399 != (Object)null)
		{
			Object.Destroy((Object)(object)F0399);
			F0399 = null;
		}
		if ((Object)(object)F0401 != (Object)null)
		{
			Object.Destroy((Object)(object)F0401);
			F0401 = null;
		}
		if ((Object)(object)F0402 != (Object)null)
		{
			Object.Destroy((Object)(object)F0402);
			F0402 = null;
		}
		if ((Object)(object)F0403 != (Object)null)
		{
			Object.Destroy((Object)(object)F0403);
			F0403 = null;
		}
		UiLayout.Cleanup();
		UiTextureLibrary.DestroyIcons();
		F0409.Clear();
		F0410.Clear();
		F0411.Clear();
		F0412.Clear();
		F0413.Clear();
		F0414.Clear();
		F0415.Clear();
		F0416.Clear();
		F0417.Clear();
		F0418.Clear();
		F0419.Clear();
		F0420.Clear();
		F0398 = 0f;
		F0331 = -1;
		F0332 = -1;
		F0333 = -1f;
		F0334 = false;
		F0335 = "";
		F0336 = "";
		F0404 = false;
	}

	private static GUIStyle M0480(int P_0, int P_1, float P_2, int P_3, Color P_4, Color P_5, float P_6 = 0f)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0030: Expected Obj, but got Unknown
		Texture2D background = M0481(P_0, P_1, P_2, P_4, P_5, P_6);
		GUIStyle val = new GUIStyle();
		val.normal.background = background;
		val.border = new RectOffset(P_3, P_3, P_3, P_3);
		return val;
	}

	public static Texture2D M0481(int P_0, int P_1, float P_2, Color P_3, Color P_4, float P_5)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(P_0, P_1, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		float num = (float)P_0 * 0.5f;
		float num2 = (float)P_1 * 0.5f;
		bool flag = P_4.a > 0.002f;
		Color val2 = (flag ? Color.Lerp(P_3, new Color(P_4.r, P_4.g, P_4.b, P_3.a), P_4.a) : P_3);
		for (int i = 0; i < P_1; i++)
		{
			bool num3 = P_5 > 0f && i >= P_1 - 2;
			bool flag2 = P_5 > 0f && i <= 1;
			Color val3;
			if (num3)
			{
				val3 = Color.Lerp(val2, new Color(1f, 1f, 1f, P_3.a), P_5 * ((i == P_1 - 1) ? 1.15f : 0.42f));
			}
			else
			{
				val3 = (flag2 ? Color.Lerp(val2, new Color(0f, 0f, 0f, P_3.a), Mathf.Clamp01(P_5 * 2.4f) * ((i == 0) ? 1f : 0.4f)) : val2);
			}
			for (int j = 0; j < P_0; j++)
			{
				float num4 = (float)j + 0.5f - num;
				float num5 = (float)i + 0.5f - num2;
				float num6 = Mathf.Abs(num4) - (num - P_2);
				float num7 = Mathf.Abs(num5) - (num2 - P_2);
				float num8 = Mathf.Sqrt(Mathf.Max(num6, 0f) * Mathf.Max(num6, 0f) + Mathf.Max(num7, 0f) * Mathf.Max(num7, 0f)) + Mathf.Min(Mathf.Max(num6, num7), 0f) - P_2;
				float num9 = Mathf.Clamp01(0.5f - num8);
				if (num9 <= 0f)
				{
					val.SetPixel(j, i, Color.clear);
					continue;
				}
				Color val4 = (flag ? Color.Lerp(val3, P_3, Mathf.Clamp01(-0.55f - num8)) : P_3);
				val4.a *= num9;
				val.SetPixel(j, i, val4);
			}
		}
		val.Apply();
		return val;
	}

	private static Texture2D M0482(int P_0)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(P_0, P_0, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		float num = (float)P_0 * 0.5f;
		float num2 = num - 0.6f;
		for (int i = 0; i < P_0; i++)
		{
			for (int j = 0; j < P_0; j++)
			{
				float num3 = (float)j + 0.5f - num;
				float num4 = (float)i + 0.5f - num;
				float num5 = Mathf.Sqrt(num3 * num3 + num4 * num4) - num2;
				val.SetPixel(j, i, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - num5)));
			}
		}
		val.Apply();
		return val;
	}

	private static Texture2D M0483(int P_0, float P_1)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(P_0, P_0, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		float num = (float)P_0 * 0.5f;
		for (int i = 0; i < P_0; i++)
		{
			for (int j = 0; j < P_0; j++)
			{
				float num2 = Mathf.Abs((float)j + 0.5f - num) - (num - P_1);
				float num3 = Mathf.Abs((float)i + 0.5f - num) - (num - P_1);
				float num4 = Mathf.Sqrt(Mathf.Max(num2, 0f) * Mathf.Max(num2, 0f) + Mathf.Max(num3, 0f) * Mathf.Max(num3, 0f)) + Mathf.Min(Mathf.Max(num2, num3), 0f) - P_1;
				float num5 = Mathf.Clamp01(1f - (num4 + P_1) / P_1);
				num5 = num5 * num5 * 0.44f;
				val.SetPixel(j, i, new Color(0f, 0f, 0f, num5));
			}
		}
		val.Apply();
		return val;
	}

	public static Rect PixelRect(float P_0, float P_1, float P_2, float P_3)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(Mathf.Round(P_0), Mathf.Round(P_1), Mathf.Round(P_2), Mathf.Round(P_3));
	}

	public static void DrawStyleRect(Rect P_0, GUIStyle P_1, float P_2 = 1f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && P_1 != null)
		{
			if (P_2 >= 0.999f)
			{
				P_1.Draw(P_0, false, false, false, false);
				return;
			}
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, color.a * P_2);
			P_1.Draw(P_0, false, false, false, false);
			GUI.color = color;
		}
	}

	public static void DrawStyleRectColored(Rect P_0, GUIStyle P_1, Color P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && P_1 != null && !(P_2.a <= 0.002f))
		{
			Color color = GUI.color;
			GUI.color = new Color(P_2.r, P_2.g, P_2.b, P_2.a * color.a);
			P_1.Draw(P_0, false, false, false, false);
			GUI.color = color;
		}
	}

	public static void DrawDot(Rect P_0, Color P_1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && !((Object)(object)F0395 == (Object)null))
		{
			Color color = GUI.color;
			GUI.color = new Color(P_1.r, P_1.g, P_1.b, P_1.a * color.a);
			GUI.DrawTexture(P_0, (Texture)(object)F0395);
			GUI.color = color;
		}
	}

	public static void DrawIcon(Rect P_0, Texture2D P_1, Color P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && !((Object)(object)P_1 == (Object)null))
		{
			Color color = GUI.color;
			GUI.color = new Color(P_2.r, P_2.g, P_2.b, P_2.a * color.a);
			GUI.DrawTexture(P_0, (Texture)(object)P_1);
			GUI.color = color;
		}
	}

	public static void M0489(float P_0, Vector2 P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = Matrix4x4.identity;
		GUIUtility.RotateAroundPivot(P_0, P_1);
		GUI.matrix = matrix * GUI.matrix;
	}

	public static void DrawText(Rect P_0, string P_1, GUIStyle P_2, Color P_3)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && !string.IsNullOrEmpty(P_1) && P_2 != null)
		{
			Color textColor = P_2.normal.textColor;
			P_2.normal.textColor = P_3;
			F0423.text = P_1;
			TextAnchor alignment = P_2.alignment;
			if ((int)alignment == 3 || (int)alignment == 4 || (int)alignment == 5)
			{
				float num = (((Object)(object)P_2.font == (Object)null) ? 0.5f : Mathf.Clamp((float)P_2.fontSize * 0.19f, 2f, 3.8f));
				P_2.Draw(new Rect(P_0.x, P_0.y - 5f - num, P_0.width, P_0.height + 10f), F0423, false, false, false, false);
			}
			else
			{
				P_2.Draw(P_0, F0423, false, false, false, false);
			}
			P_2.normal.textColor = textColor;
		}
	}

	public static void DrawBrandBackdrop(Rect P_0, float P_1)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!F0329 || (int)Event.current.type != 7 || P_1 <= 0.005f)
		{
			return;
		}
		P_1 *= Mathf.Clamp(F0330, 0.15f, 1.5f);
		if (!(P_1 <= 0.005f))
		{
			if (!F0404)
			{
				EnsureStyles();
			}
			if (F0364 != null)
			{
				Color val = Color.Lerp(new Color(0.545f, 0.361f, 0.965f, 1f), F0324, 0.35f);
				Color val2 = new Color(val.r, val.g, val.b, Mathf.Clamp01(0.055f * P_1));
				DrawStyleRectColored(new Rect(P_0.x - 4f, P_0.y - 4f, P_0.width + 8f, P_0.height + 8f), F0364, val2);
			}
		}
	}

	public static void DrawBrandWatermark(Rect P_0, float P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		M0493(P_0, P_1, 0.046f);
	}

	public static void M0493(Rect P_0, float P_1, float P_2 = 0.05f)
	{
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		if (!F0329 || (int)Event.current.type != 7 || P_1 <= 0.005f)
		{
			return;
		}
		float num = Mathf.Clamp(F0330, 0.15f, 1.5f);
		float num2 = P_1 * num;
		if (num2 <= 0.005f)
		{
			return;
		}
		if (!F0404)
		{
			EnsureStyles();
		}
		GUIStyle val = F0394 ?? F0384 ?? F0382;
		if (val == null || P_0.width < 24f || P_0.height < 24f)
		{
			return;
		}
		float num3 = Mathf.Cos((float)Math.PI * 43f / 360f);
		float num4 = Mathf.Sin((float)Math.PI * 43f / 360f);
		float width = P_0.width;
		float height = P_0.height;
		float num5 = width * 0.5f;
		float num6 = height * 0.5f;
		float num7 = Mathf.Sqrt(num5 * num5 + num6 * num6) + 84f;
		int num8 = Mathf.CeilToInt(num7 / 108f) + 1;
		int num9 = Mathf.CeilToInt(num7 / 38f) + 1;
		Color val2 = Color.Lerp(new Color(0.545f, 0.361f, 0.965f, 1f), F0324, 0.3f);
		Color val3 = new Color(val2.r, val2.g, val2.b, Mathf.Clamp01(P_2 * num2));
		Color val4 = new Color(0.95f, 0.94f, 0.98f, Mathf.Clamp01(P_2 * 0.58f * num2));
		Color textColor = val.normal.textColor;
		Color color = GUI.color;
		Vector2 val5 = val.CalcSize(F0422);
		float num10 = Mathf.Max(val5.x, 58f) * 0.5f + 4f;
		float num11 = Mathf.Max(val5.y, 16f) * 0.5f + 3f;
		float num12 = ((width < 1500f && height < 1100f) ? 8f : 2f);
		float num13 = num10 * Mathf.Abs(num3) + num11 * Mathf.Abs(num4) + num12;
		float num14 = num10 * Mathf.Abs(num4) + num11 * Mathf.Abs(num3) + num12;
		GUI.BeginClip(P_0);
		Matrix4x4 matrix = GUI.matrix;
		try
		{
			GUI.color = Color.white;
			M0489(21.5f, new Vector2(num5, num6));
			for (int i = -num9; i <= num9; i++)
			{
				float num15 = (float)i * 38f;
				float num16 = (((i & 1) != 0) ? 54f : 0f);
				for (int j = -num8; j <= num8; j++)
				{
					float num17 = (float)j * 108f + num16 - 54f;
					float num18 = num5 + num17 * num3 - num15 * num4;
					if (!(num18 < num13) && !(num18 > width - num13))
					{
						float num19 = num6 + num17 * num4 + num15 * num3;
						if (!(num19 < num14) && !(num19 > height - num14))
						{
							Rect val6 = new Rect(num5 + num17 - 44f, num6 + num15 - 10f, 88f, 20f);
							bool flag = ((i * 3 + j) & 3) == 0;
							val.normal.textColor = (flag ? val4 : val3);
							val.Draw(val6, F0422, false, false, false, false);
						}
					}
				}
			}
		}
		finally
		{
			GUI.matrix = matrix;
			GUI.EndClip();
			val.normal.textColor = textColor;
			GUI.color = color;
		}
	}

	public static void DrawMenuParticles(Rect P_0, float P_1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && !(P_1 <= 0.01f) && !((Object)(object)F0395 == (Object)null))
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int i = 0; i < 20; i++)
			{
				float num = Mathf.Sin((float)i * 12.9898f) * 43758.547f;
				float num2 = num - Mathf.Floor(num);
				float num3 = Mathf.Sin((float)i * 78.233f + 1.3f) * 23421.63f;
				float num4 = num3 - Mathf.Floor(num3);
				float num5 = 0.016f + (float)(i % 5) * 0.0045f;
				float num6 = Mathf.Repeat(num2 + Mathf.Sin(realtimeSinceStartup * (0.28f + (float)(i % 4) * 0.07f) + (float)i) * 0.025f, 1f);
				float num7 = Mathf.Repeat(num4 - realtimeSinceStartup * num5, 1f);
				float num8 = P_0.x + 12f + num6 * Mathf.Max(20f, P_0.width - 24f);
				float num9 = P_0.y + 12f + num7 * Mathf.Max(20f, P_0.height - 24f);
				float num10 = 1.6f + (float)(i % 3) * 0.85f;
				float num11 = 0.45f + 0.55f * Mathf.Sin(realtimeSinceStartup * (1.8f + (float)(i % 5) * 0.4f) + (float)i * 1.7f);
				Color val = ((i % 3 == 0) ? new Color(0.96f, 0.94f, 1f, 0.16f * num11 * P_1) : new Color(F0324.r, F0324.g, F0324.b, 0.22f * num11 * P_1));
				DrawDot(new Rect(num8 - num10, num9 - num10, num10 * 2f, num10 * 2f), val);
			}
		}
	}

	public static bool ToggleSwitch(string P_0, Rect P_1, bool P_2)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		if (!F0409.TryGetValue(P_0, out var value))
		{
			value = (P_2 ? 1f : 0f);
		}
		Event current = Event.current;
		if ((int)current.type == 7)
		{
			if (F0409.Count > 512)
			{
				F0409.Clear();
				F0410.Clear();
			}
			float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			float num2 = (P_2 ? 1f : 0f);
			value = Mathf.Lerp(value, num2, 1f - Mathf.Exp((0f - num) * 26f));
			if (Mathf.Abs(value - num2) < 0.001f)
			{
				value = num2;
			}
			F0409[P_0] = value;
		}
		if ((int)current.type == 0 && current.button == 0 && F0397 && P_1.Contains(current.mousePosition))
		{
			P_2 = !P_2;
			current.Use();
		}
		if ((int)current.type == 7)
		{
			GUIStyle val = (F0327 ? F0361 : F0362);
			if (value < 0.99f)
			{
				DrawStyleRect(P_1, F0360);
			}
			if (value > 0.01f)
			{
				DrawStyleRect(P_1, val, value);
			}
			float num3 = P_1.height - 4f;
			float num4 = 3.2f * value * (1f - value);
			float num5 = num3 + num4;
			float num6 = Mathf.Max(0f, P_1.width - num5 - 4f);
			float num7 = P_1.x + 2f + value * num6;
			float num8 = P_1.y + 2f;
			Color val2 = Color.Lerp(new Color(0.92f, 0.92f, 0.95f, 1f), Color.white, value);
			if (num4 > 0.25f)
			{
				DrawDot(new Rect(num7, num8 + 0.6f, num3, num3), new Color(0f, 0f, 0f, 0.24f));
				DrawDot(new Rect(num7 + num5 - num3, num8 + 0.6f, num3, num3), new Color(0f, 0f, 0f, 0.24f));
				DrawDot(new Rect(num7, num8, num3, num3), val2);
				DrawDot(new Rect(num7 + num5 - num3, num8, num3, num3), val2);
				GraphicsDraw.FillRect(num7 + num3 * 0.5f, num8, Mathf.Max(0f, num5 - num3), num3, new Color(val2.r, val2.g, val2.b, val2.a * GUI.color.a));
			}
			else
			{
				DrawDot(new Rect(num7, num8 + 0.6f, num3, num3), new Color(0f, 0f, 0f, 0.28f));
				DrawDot(new Rect(num7, num8, num3, num3), val2);
			}
		}
		return P_2;
	}

	public static float MeasureKeyLabel(string P_0, KeyCode P_1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (F0421 == P_0)
		{
			return 66f;
		}
		if ((int)P_1 == 0)
		{
			return 40f;
		}
		bool flag = F0405.Contains(P_1);
		return Mathf.Max(40f, (float)(GetKeyName(P_1).Length + (flag ? 2 : 0)) * 7.2f + 14f);
	}

	public static void DrawKeyField(string P_0, Rect P_1, ref KeyCode P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		P_1 = PixelRect(P_1.x, P_1.y, P_1.width, P_1.height);
		bool flag = F0421 == P_0;
		bool flag2 = (int)P_2 != 0;
		bool flag3 = flag2 && !flag && F0405.Contains(P_2);
		string text;
		if (flag)
		{
			text = "Key...";
		}
		else
		{
			text = (flag3 ? ("! " + GetKeyName(P_2)) : GetKeyName(P_2));
		}
		Event current = Event.current;
		bool flag4 = F0397 && P_1.Contains(current.mousePosition);
		if (((int)current.type == 0) & flag4)
		{
			if (current.button == 1)
			{
				if (P_0 != "MenuKey" && (int)P_2 != 0)
				{
					P_2 = (KeyCode)0;
					F0406 = true;
				}
				if (flag)
				{
					F0421 = null;
				}
				current.Use();
				return;
			}
			if (current.button == 0)
			{
				F0421 = (flag ? null : P_0);
				current.Use();
				return;
			}
		}
		if ((int)current.type == 7)
		{
			GUIStyle val;
			if (flag)
			{
				val = F0368;
			}
			else if (flag4)
			{
				val = F0352;
			}
			else
			{
				val = (flag2 ? F0351 : F0350);
			}
			DrawStyleRect(P_1, val);
			if (flag3)
			{
				GraphicsDraw.DrawRectOutline(P_1.x, P_1.y, P_1.width, P_1.height, new Color(F0345.r, F0345.g, F0345.b, 0.65f));
			}
			Color val2;
			if (flag)
			{
				val2 = F0324;
			}
			else if (flag3)
			{
				val2 = F0345;
			}
			else
			{
				val2 = (flag2 ? F0338 : F0340);
			}
			DrawText(P_1, text, (flag2 | flag) ? F0390 : F0389, val2);
		}
	}

	public static bool Button(Rect P_0, string P_1, int P_2 = 0)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		P_0 = PixelRect(P_0.x, P_0.y, P_0.width, P_0.height);
		Event current = Event.current;
		bool flag = F0397 && P_0.Contains(current.mousePosition);
		bool flag2 = flag && Input.GetMouseButton(0);
		if ((int)current.type == 7)
		{
			if (F0412.Count > 512)
			{
				F0412.Clear();
				F0413.Clear();
			}
			string key = $"{P_2}_{Mathf.RoundToInt(P_0.x)}_{Mathf.RoundToInt(P_0.y + F0398)}_{P_1}";
			if (!F0412.TryGetValue(key, out var value))
			{
				value = (flag ? 1f : 0f);
			}
			if (!F0413.TryGetValue(key, out var value2))
			{
				value2 = (flag2 ? 1f : 0f);
			}
			float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			value = Mathf.Lerp(value, flag ? 1f : 0f, 1f - Mathf.Exp((0f - num) * 24f));
			value2 = Mathf.Lerp(value2, flag2 ? 1f : 0f, 1f - Mathf.Exp((0f - num) * 34f));
			F0412[key] = value;
			F0413[key] = value2;
			GUIStyle val;
			GUIStyle val2;
			Color val3;
			switch (P_2)
			{
			case 1:
				val = F0366;
				val2 = F0367;
				val3 = F0325;
				break;
			case 2:
				val = F0354;
				val2 = F0355;
				val3 = Color.Lerp(Color32.op_Implicit(new Color32((byte)246, (byte)134, (byte)146, byte.MaxValue)), F0337, value);
				break;
			default:
				val = F0351;
				val2 = F0352;
				val3 = Color.Lerp(F0338, F0337, value);
				break;
			}
			float num2 = 0.85f * value2;
			Rect val4 = (Rect)((num2 > 0.05f) ? new Rect(P_0.x + num2, P_0.y + num2, P_0.width - num2 * 2f, P_0.height - num2 * 2f) : P_0);
			DrawStyleRect(val4, val);
			if (value > 0.01f)
			{
				DrawStyleRect(val4, val2, value * (1f - 0.45f * value2));
			}
			if (P_2 == 0 && value2 > 0.02f)
			{
				DrawStyleRect(val4, F0353, value2 * 0.85f);
			}
			DrawText(val4, P_1, (P_2 == 1) ? F0382 : F0381, val3);
		}
		if (((int)current.type == 0 && current.button == 0) & flag)
		{
			current.Use();
			return true;
		}
		return false;
	}

	public static string GetKeyName(KeyCode P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected I4, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if ((int)P_0 == 0)
		{
			return "None";
		}
		if ((int)P_0 <= 127)
		{
			if ((int)P_0 == 32)
			{
				return "SPACE";
			}
			if ((int)P_0 == 96)
			{
				return "TILDE";
			}
			if ((int)P_0 == 127)
			{
				return "DEL";
			}
		}
		else
		{
			if ((int)P_0 == 277)
			{
				return "INS";
			}
			switch (P_0 - 301)
			{
			default:
				switch (P_0 - 325)
				{
				case 0:
					return "M3";
				case 1:
					return "M4";
				case 2:
					return "M5";
				case 3:
					return "M6";
				case 4:
					return "M7";
				}
				break;
			case 3:
				return "L-SHF";
			case 2:
				return "R-SHF";
			case 5:
				return "L-CTL";
			case 4:
				return "R-CTL";
			case 7:
				return "L-ALT";
			case 6:
				return "R-ALT";
			case 0:
				return "CAPS";
			case 1:
				break;
			}
		}
		string text = ((object)P_0/*cast due to constrained. prefix*/).ToString();
		if (text.StartsWith("Alpha"))
		{
			return text.Substring(5);
		}
		if (text.StartsWith("Keypad"))
		{
			return "KP" + text.Substring(6);
		}
		return text.ToUpperInvariant();
	}

	static UiTheme()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Expected Obj, but got Unknown
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Expected Obj, but got Unknown
	}
}
