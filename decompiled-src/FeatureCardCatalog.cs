using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class FeatureCardCatalog
{
	public struct T0085
	{
		public Action OnCloseMenu;

		public Action OnOpenThemeTab;

		public Action OnRestoreAllWorld;

		public Action OnResetAllColors;

		public Action<int> OnAutoPresetWorldPalette;

		public Action OnDisableAllMods;

		public Action OnTestAntiSpy;

		public Action OnCaptureAntiSpyCache;
	}

	private sealed class T0086
	{
		public string F0784;

		public string F0785;

		public Color F0786;

		public Rect F0787;

		public bool F0788 = true;

		public float F0789 = 1f;

		public float F0790;

		public float F0791;

		public float F0792;

		public int F0793;

		public readonly List<T0087> F0794 = new List<T0087>(20);
	}

	private sealed class T0087
	{
		public string F0795;

		public string F0796;

		public Func<CheatConfig, bool> F0797;

		public Action<CheatConfig, bool> F0798;

		public Action<CheatConfig, T0085> F0799;

		public bool F0800;

		public float F0801;

		public bool F0802;

		public float F0803;

		public readonly List<T0089> F0804 = new List<T0089>(8);
	}

	private enum T0088
	{
		F0805,
		F0806,
		F0807,
		F0808
	}

	private sealed class T0089
	{
		public string F0809;

		public string F0810;

		public T0088 F0811;

		public Func<CheatConfig, bool> F0812;

		public Action<CheatConfig, bool> F0813;

		public Func<CheatConfig, float> F0814;

		public Action<CheatConfig, float> F0815;

		public float F0816;

		public float F0817;

		public string F0818;

		public Func<CheatConfig, string> F0819;

		public Action<CheatConfig, int> F0820;

		public Action<CheatConfig, T0085> F0821;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0090
	{
		public static readonly T0090 _003C_003E9 = new T0090();

		public static Func<CheatConfig, bool> _003C_003E9__29_0;

		public static Action<CheatConfig, bool> _003C_003E9__29_1;

		public static Func<CheatConfig, bool> _003C_003E9__29_2;

		public static Action<CheatConfig, bool> _003C_003E9__29_3;

		public static Func<CheatConfig, bool> _003C_003E9__29_4;

		public static Action<CheatConfig, bool> _003C_003E9__29_5;

		public static Func<CheatConfig, bool> _003C_003E9__29_6;

		public static Action<CheatConfig, bool> _003C_003E9__29_7;

		public static Func<CheatConfig, bool> _003C_003E9__29_8;

		public static Action<CheatConfig, bool> _003C_003E9__29_9;

		public static Func<CheatConfig, bool> _003C_003E9__29_10;

		public static Action<CheatConfig, bool> _003C_003E9__29_11;

		public static Func<CheatConfig, bool> _003C_003E9__29_12;

		public static Action<CheatConfig, bool> _003C_003E9__29_13;

		public static Func<CheatConfig, float> _003C_003E9__29_14;

		public static Action<CheatConfig, float> _003C_003E9__29_15;

		public static Func<CheatConfig, float> _003C_003E9__29_16;

		public static Action<CheatConfig, float> _003C_003E9__29_17;

		public static Func<CheatConfig, bool> _003C_003E9__29_18;

		public static Action<CheatConfig, bool> _003C_003E9__29_19;

		public static Func<CheatConfig, float> _003C_003E9__29_20;

		public static Action<CheatConfig, float> _003C_003E9__29_21;

		public static Func<CheatConfig, float> _003C_003E9__29_22;

		public static Action<CheatConfig, float> _003C_003E9__29_23;

		public static Func<CheatConfig, bool> _003C_003E9__29_24;

		public static Action<CheatConfig, bool> _003C_003E9__29_25;

		public static Func<CheatConfig, bool> _003C_003E9__29_26;

		public static Action<CheatConfig, bool> _003C_003E9__29_27;

		public static Func<CheatConfig, float> _003C_003E9__29_28;

		public static Action<CheatConfig, float> _003C_003E9__29_29;

		public static Func<CheatConfig, bool> _003C_003E9__29_30;

		public static Action<CheatConfig, bool> _003C_003E9__29_31;

		public static Func<CheatConfig, float> _003C_003E9__29_32;

		public static Action<CheatConfig, float> _003C_003E9__29_33;

		public static Func<CheatConfig, bool> _003C_003E9__29_34;

		public static Action<CheatConfig, bool> _003C_003E9__29_35;

		public static Func<CheatConfig, float> _003C_003E9__29_36;

		public static Action<CheatConfig, float> _003C_003E9__29_37;

		public static Func<CheatConfig, bool> _003C_003E9__29_38;

		public static Action<CheatConfig, bool> _003C_003E9__29_39;

		public static Func<CheatConfig, bool> _003C_003E9__29_40;

		public static Action<CheatConfig, bool> _003C_003E9__29_41;

		public static Func<CheatConfig, bool> _003C_003E9__29_42;

		public static Action<CheatConfig, bool> _003C_003E9__29_43;

		public static Func<CheatConfig, bool> _003C_003E9__29_44;

		public static Action<CheatConfig, bool> _003C_003E9__29_45;

		public static Func<CheatConfig, bool> _003C_003E9__29_46;

		public static Action<CheatConfig, bool> _003C_003E9__29_47;

		public static Func<CheatConfig, float> _003C_003E9__29_48;

		public static Action<CheatConfig, float> _003C_003E9__29_49;

		public static Func<CheatConfig, bool> _003C_003E9__29_50;

		public static Action<CheatConfig, bool> _003C_003E9__29_51;

		public static Func<CheatConfig, bool> _003C_003E9__29_52;

		public static Action<CheatConfig, bool> _003C_003E9__29_53;

		public static Func<CheatConfig, bool> _003C_003E9__29_54;

		public static Action<CheatConfig, bool> _003C_003E9__29_55;

		public static Func<CheatConfig, bool> _003C_003E9__29_56;

		public static Action<CheatConfig, bool> _003C_003E9__29_57;

		public static Func<CheatConfig, float> _003C_003E9__29_58;

		public static Action<CheatConfig, float> _003C_003E9__29_59;

		public static Func<CheatConfig, bool> _003C_003E9__29_60;

		public static Action<CheatConfig, bool> _003C_003E9__29_61;

		public static Func<CheatConfig, bool> _003C_003E9__29_62;

		public static Action<CheatConfig, bool> _003C_003E9__29_63;

		public static Func<CheatConfig, bool> _003C_003E9__29_64;

		public static Action<CheatConfig, bool> _003C_003E9__29_65;

		public static Func<CheatConfig, bool> _003C_003E9__29_66;

		public static Action<CheatConfig, bool> _003C_003E9__29_67;

		public static Func<CheatConfig, float> _003C_003E9__29_68;

		public static Action<CheatConfig, float> _003C_003E9__29_69;

		public static Func<CheatConfig, bool> _003C_003E9__29_70;

		public static Action<CheatConfig, bool> _003C_003E9__29_71;

		public static Func<CheatConfig, bool> _003C_003E9__29_72;

		public static Action<CheatConfig, bool> _003C_003E9__29_73;

		public static Func<CheatConfig, bool> _003C_003E9__29_74;

		public static Action<CheatConfig, bool> _003C_003E9__29_75;

		public static Func<CheatConfig, bool> _003C_003E9__29_76;

		public static Action<CheatConfig, bool> _003C_003E9__29_77;

		public static Func<CheatConfig, bool> _003C_003E9__29_78;

		public static Action<CheatConfig, bool> _003C_003E9__29_79;

		public static Func<CheatConfig, bool> _003C_003E9__29_80;

		public static Action<CheatConfig, bool> _003C_003E9__29_81;

		public static Func<CheatConfig, bool> _003C_003E9__29_82;

		public static Action<CheatConfig, bool> _003C_003E9__29_83;

		public static Func<CheatConfig, bool> _003C_003E9__29_84;

		public static Action<CheatConfig, bool> _003C_003E9__29_85;

		public static Func<CheatConfig, string> _003C_003E9__29_86;

		public static Action<CheatConfig, int> _003C_003E9__29_87;

		public static Func<CheatConfig, string> _003C_003E9__29_88;

		public static Action<CheatConfig, int> _003C_003E9__29_89;

		public static Func<CheatConfig, bool> _003C_003E9__29_90;

		public static Action<CheatConfig, bool> _003C_003E9__29_91;

		public static Func<CheatConfig, bool> _003C_003E9__29_92;

		public static Action<CheatConfig, bool> _003C_003E9__29_93;

		public static Func<CheatConfig, bool> _003C_003E9__29_94;

		public static Action<CheatConfig, bool> _003C_003E9__29_95;

		public static Func<CheatConfig, float> _003C_003E9__29_96;

		public static Action<CheatConfig, float> _003C_003E9__29_97;

		public static Func<CheatConfig, bool> _003C_003E9__29_98;

		public static Action<CheatConfig, bool> _003C_003E9__29_99;

		public static Func<CheatConfig, bool> _003C_003E9__29_100;

		public static Action<CheatConfig, bool> _003C_003E9__29_101;

		public static Func<CheatConfig, bool> _003C_003E9__29_102;

		public static Action<CheatConfig, bool> _003C_003E9__29_103;

		public static Func<CheatConfig, bool> _003C_003E9__29_104;

		public static Action<CheatConfig, bool> _003C_003E9__29_105;

		public static Func<CheatConfig, float> _003C_003E9__29_106;

		public static Action<CheatConfig, float> _003C_003E9__29_107;

		public static Func<CheatConfig, bool> _003C_003E9__29_108;

		public static Action<CheatConfig, bool> _003C_003E9__29_109;

		public static Func<CheatConfig, bool> _003C_003E9__29_110;

		public static Action<CheatConfig, bool> _003C_003E9__29_111;

		public static Func<CheatConfig, bool> _003C_003E9__29_112;

		public static Action<CheatConfig, bool> _003C_003E9__29_113;

		public static Func<CheatConfig, bool> _003C_003E9__29_114;

		public static Action<CheatConfig, bool> _003C_003E9__29_115;

		public static Func<CheatConfig, float> _003C_003E9__29_116;

		public static Action<CheatConfig, float> _003C_003E9__29_117;

		public static Func<CheatConfig, bool> _003C_003E9__29_118;

		public static Action<CheatConfig, bool> _003C_003E9__29_119;

		public static Func<CheatConfig, bool> _003C_003E9__29_120;

		public static Action<CheatConfig, bool> _003C_003E9__29_121;

		public static Func<CheatConfig, bool> _003C_003E9__29_122;

		public static Action<CheatConfig, bool> _003C_003E9__29_123;

		public static Func<CheatConfig, bool> _003C_003E9__29_124;

		public static Action<CheatConfig, bool> _003C_003E9__29_125;

		public static Func<CheatConfig, bool> _003C_003E9__29_126;

		public static Action<CheatConfig, bool> _003C_003E9__29_127;

		public static Func<CheatConfig, bool> _003C_003E9__29_128;

		public static Action<CheatConfig, bool> _003C_003E9__29_129;

		public static Func<CheatConfig, bool> _003C_003E9__29_130;

		public static Action<CheatConfig, bool> _003C_003E9__29_131;

		public static Func<CheatConfig, bool> _003C_003E9__29_132;

		public static Action<CheatConfig, bool> _003C_003E9__29_133;

		public static Func<CheatConfig, bool> _003C_003E9__29_134;

		public static Action<CheatConfig, bool> _003C_003E9__29_135;

		public static Func<CheatConfig, float> _003C_003E9__29_136;

		public static Action<CheatConfig, float> _003C_003E9__29_137;

		public static Func<CheatConfig, bool> _003C_003E9__29_138;

		public static Action<CheatConfig, bool> _003C_003E9__29_139;

		public static Func<CheatConfig, bool> _003C_003E9__29_140;

		public static Action<CheatConfig, bool> _003C_003E9__29_141;

		public static Func<CheatConfig, bool> _003C_003E9__29_142;

		public static Action<CheatConfig, bool> _003C_003E9__29_143;

		public static Func<CheatConfig, bool> _003C_003E9__29_144;

		public static Action<CheatConfig, bool> _003C_003E9__29_145;

		public static Func<CheatConfig, bool> _003C_003E9__29_146;

		public static Action<CheatConfig, bool> _003C_003E9__29_147;

		public static Func<CheatConfig, bool> _003C_003E9__29_148;

		public static Action<CheatConfig, bool> _003C_003E9__29_149;

		public static Func<CheatConfig, bool> _003C_003E9__29_150;

		public static Action<CheatConfig, bool> _003C_003E9__29_151;

		public static Func<CheatConfig, bool> _003C_003E9__29_152;

		public static Action<CheatConfig, bool> _003C_003E9__29_153;

		public static Func<CheatConfig, bool> _003C_003E9__29_154;

		public static Action<CheatConfig, bool> _003C_003E9__29_155;

		public static Func<CheatConfig, float> _003C_003E9__29_156;

		public static Action<CheatConfig, float> _003C_003E9__29_157;

		public static Func<CheatConfig, bool> _003C_003E9__29_158;

		public static Action<CheatConfig, bool> _003C_003E9__29_159;

		public static Func<CheatConfig, bool> _003C_003E9__29_160;

		public static Action<CheatConfig, bool> _003C_003E9__29_161;

		public static Func<CheatConfig, bool> _003C_003E9__29_162;

		public static Action<CheatConfig, bool> _003C_003E9__29_163;

		public static Func<CheatConfig, bool> _003C_003E9__29_164;

		public static Action<CheatConfig, bool> _003C_003E9__29_165;

		public static Func<CheatConfig, bool> _003C_003E9__29_166;

		public static Action<CheatConfig, bool> _003C_003E9__29_167;

		public static Func<CheatConfig, bool> _003C_003E9__29_168;

		public static Action<CheatConfig, bool> _003C_003E9__29_169;

		public static Func<CheatConfig, bool> _003C_003E9__29_170;

		public static Action<CheatConfig, bool> _003C_003E9__29_171;

		public static Func<CheatConfig, bool> _003C_003E9__29_172;

		public static Action<CheatConfig, bool> _003C_003E9__29_173;

		public static Func<CheatConfig, bool> _003C_003E9__29_174;

		public static Action<CheatConfig, bool> _003C_003E9__29_175;

		public static Func<CheatConfig, bool> _003C_003E9__29_178;

		public static Action<CheatConfig, bool> _003C_003E9__29_179;

		public static Func<CheatConfig, bool> _003C_003E9__29_180;

		public static Action<CheatConfig, bool> _003C_003E9__29_181;

		public static Func<CheatConfig, float> _003C_003E9__29_182;

		public static Action<CheatConfig, float> _003C_003E9__29_183;

		public static Func<CheatConfig, string> _003C_003E9__29_184;

		public static Action<CheatConfig, int> _003C_003E9__29_185;

		public static Func<CheatConfig, float> _003C_003E9__29_186;

		public static Action<CheatConfig, float> _003C_003E9__29_187;

		public static Func<CheatConfig, bool> _003C_003E9__29_188;

		public static Action<CheatConfig, bool> _003C_003E9__29_189;

		public static Func<CheatConfig, bool> _003C_003E9__29_192;

		public static Action<CheatConfig, bool> _003C_003E9__29_193;

		public static Func<CheatConfig, bool> _003C_003E9__29_194;

		public static Action<CheatConfig, bool> _003C_003E9__29_195;

		public static Func<CheatConfig, string> _003C_003E9__29_198;

		public static Action<CheatConfig, int> _003C_003E9__29_199;

		public static Func<CheatConfig, bool> _003C_003E9__29_200;

		public static Action<CheatConfig, bool> _003C_003E9__29_201;

		public static Func<CheatConfig, string> _003C_003E9__29_204;

		public static Action<CheatConfig, int> _003C_003E9__29_205;

		public static Func<CheatConfig, bool> _003C_003E9__29_206;

		public static Action<CheatConfig, bool> _003C_003E9__29_207;

		public static Func<CheatConfig, string> _003C_003E9__29_210;

		public static Action<CheatConfig, int> _003C_003E9__29_211;

		public static Func<CheatConfig, bool> _003C_003E9__29_212;

		public static Action<CheatConfig, bool> _003C_003E9__29_213;

		public static Func<CheatConfig, bool> _003C_003E9__29_214;

		public static Action<CheatConfig, bool> _003C_003E9__29_215;

		public static Func<CheatConfig, bool> _003C_003E9__29_216;

		public static Action<CheatConfig, bool> _003C_003E9__29_217;

		public static Func<CheatConfig, bool> _003C_003E9__29_218;

		public static Action<CheatConfig, bool> _003C_003E9__29_219;

		public static Func<CheatConfig, bool> _003C_003E9__29_220;

		public static Action<CheatConfig, bool> _003C_003E9__29_221;

		public static Func<CheatConfig, bool> _003C_003E9__29_222;

		public static Action<CheatConfig, bool> _003C_003E9__29_223;

		public static Func<CheatConfig, float> _003C_003E9__29_224;

		public static Action<CheatConfig, float> _003C_003E9__29_225;

		public static Func<CheatConfig, bool> _003C_003E9__29_226;

		public static Action<CheatConfig, bool> _003C_003E9__29_227;

		public static Func<CheatConfig, bool> _003C_003E9__29_228;

		public static Action<CheatConfig, bool> _003C_003E9__29_229;

		public static Func<CheatConfig, bool> _003C_003E9__29_230;

		public static Action<CheatConfig, bool> _003C_003E9__29_231;

		public static Action<CheatConfig, T0085> _003C_003E9__29_232;

		public static Action<CheatConfig, T0085> _003C_003E9__29_233;

		public static Action<CheatConfig, T0085> _003C_003E9__29_234;

		public static Func<CheatConfig, bool> _003C_003E9__29_235;

		public static Action<CheatConfig, bool> _003C_003E9__29_236;

		public static Func<CheatConfig, bool> _003C_003E9__29_237;

		public static Action<CheatConfig, bool> _003C_003E9__29_238;

		public static Func<CheatConfig, bool> _003C_003E9__29_239;

		public static Action<CheatConfig, bool> _003C_003E9__29_240;

		public static Func<CheatConfig, string> _003C_003E9__29_241;

		public static Action<CheatConfig, int> _003C_003E9__29_242;

		public static Func<CheatConfig, bool> _003C_003E9__29_243;

		public static Action<CheatConfig, bool> _003C_003E9__29_244;

		public static Func<CheatConfig, bool> _003C_003E9__29_245;

		public static Action<CheatConfig, bool> _003C_003E9__29_246;

		public static Func<CheatConfig, bool> _003C_003E9__29_247;

		public static Action<CheatConfig, bool> _003C_003E9__29_248;

		public static Func<CheatConfig, bool> _003C_003E9__29_249;

		public static Action<CheatConfig, bool> _003C_003E9__29_250;

		public static Func<CheatConfig, bool> _003C_003E9__29_251;

		public static Action<CheatConfig, bool> _003C_003E9__29_252;

		public static Func<CheatConfig, bool> _003C_003E9__29_253;

		public static Action<CheatConfig, bool> _003C_003E9__29_254;

		public static Func<CheatConfig, bool> _003C_003E9__29_255;

		public static Action<CheatConfig, bool> _003C_003E9__29_256;

		public static Func<CheatConfig, bool> _003C_003E9__29_257;

		public static Action<CheatConfig, bool> _003C_003E9__29_258;

		public static Func<CheatConfig, bool> _003C_003E9__29_259;

		public static Action<CheatConfig, bool> _003C_003E9__29_260;

		public static Func<CheatConfig, bool> _003C_003E9__29_261;

		public static Action<CheatConfig, bool> _003C_003E9__29_262;

		public static Func<CheatConfig, bool> _003C_003E9__29_263;

		public static Action<CheatConfig, bool> _003C_003E9__29_264;

		public static Func<CheatConfig, bool> _003C_003E9__29_265;

		public static Action<CheatConfig, bool> _003C_003E9__29_266;

		public static Func<CheatConfig, bool> _003C_003E9__29_267;

		public static Action<CheatConfig, bool> _003C_003E9__29_268;

		public static Func<CheatConfig, bool> _003C_003E9__29_269;

		public static Action<CheatConfig, bool> _003C_003E9__29_270;

		public static Func<CheatConfig, bool> _003C_003E9__29_271;

		public static Action<CheatConfig, bool> _003C_003E9__29_272;

		public static Func<CheatConfig, bool> _003C_003E9__29_273;

		public static Action<CheatConfig, bool> _003C_003E9__29_274;

		public static Func<CheatConfig, bool> _003C_003E9__29_275;

		public static Action<CheatConfig, bool> _003C_003E9__29_276;

		public static Func<CheatConfig, bool> _003C_003E9__29_277;

		public static Action<CheatConfig, bool> _003C_003E9__29_278;

		public static Func<CheatConfig, float> _003C_003E9__29_279;

		public static Action<CheatConfig, float> _003C_003E9__29_280;

		public static Func<CheatConfig, float> _003C_003E9__29_281;

		public static Action<CheatConfig, float> _003C_003E9__29_282;

		public static Action<CheatConfig, T0085> _003C_003E9__29_283;

		public static Func<CheatConfig, bool> _003C_003E9__29_284;

		public static Action<CheatConfig, bool> _003C_003E9__29_285;

		public static Func<CheatConfig, bool> _003C_003E9__29_286;

		public static Action<CheatConfig, bool> _003C_003E9__29_287;

		public static Func<CheatConfig, bool> _003C_003E9__29_288;

		public static Action<CheatConfig, bool> _003C_003E9__29_289;

		public static Func<CheatConfig, bool> _003C_003E9__29_290;

		public static Action<CheatConfig, bool> _003C_003E9__29_291;

		public static Func<CheatConfig, float> _003C_003E9__29_292;

		public static Action<CheatConfig, float> _003C_003E9__29_293;

		public static Func<CheatConfig, bool> _003C_003E9__29_294;

		public static Action<CheatConfig, bool> _003C_003E9__29_295;

		public static Func<CheatConfig, bool> _003C_003E9__29_296;

		public static Action<CheatConfig, bool> _003C_003E9__29_297;

		public static Func<CheatConfig, float> _003C_003E9__29_298;

		public static Action<CheatConfig, float> _003C_003E9__29_299;

		public static Func<CheatConfig, bool> _003C_003E9__29_300;

		public static Action<CheatConfig, bool> _003C_003E9__29_301;

		public static Func<CheatConfig, bool> _003C_003E9__29_302;

		public static Action<CheatConfig, bool> _003C_003E9__29_303;

		public static Func<CheatConfig, bool> _003C_003E9__29_304;

		public static Action<CheatConfig, bool> _003C_003E9__29_305;

		public static Func<CheatConfig, bool> _003C_003E9__29_306;

		public static Action<CheatConfig, bool> _003C_003E9__29_307;

		public static Func<CheatConfig, bool> _003C_003E9__29_308;

		public static Action<CheatConfig, bool> _003C_003E9__29_309;

		public static Func<CheatConfig, bool> _003C_003E9__29_310;

		public static Action<CheatConfig, bool> _003C_003E9__29_311;

		public static Func<CheatConfig, string> _003C_003E9__29_312;

		public static Action<CheatConfig, int> _003C_003E9__29_313;

		public static Func<CheatConfig, float> _003C_003E9__29_314;

		public static Action<CheatConfig, float> _003C_003E9__29_315;

		public static Func<CheatConfig, bool> _003C_003E9__29_316;

		public static Action<CheatConfig, bool> _003C_003E9__29_317;

		public static Func<CheatConfig, bool> _003C_003E9__29_318;

		public static Action<CheatConfig, bool> _003C_003E9__29_319;

		public static Func<CheatConfig, bool> _003C_003E9__29_320;

		public static Action<CheatConfig, bool> _003C_003E9__29_321;

		public static Func<CheatConfig, float> _003C_003E9__29_322;

		public static Action<CheatConfig, float> _003C_003E9__29_323;

		public static Func<CheatConfig, bool> _003C_003E9__29_324;

		public static Action<CheatConfig, bool> _003C_003E9__29_325;

		public static Func<CheatConfig, bool> _003C_003E9__29_326;

		public static Action<CheatConfig, bool> _003C_003E9__29_327;

		public static Func<CheatConfig, bool> _003C_003E9__29_328;

		public static Action<CheatConfig, bool> _003C_003E9__29_329;

		public static Func<CheatConfig, string> _003C_003E9__29_330;

		public static Action<CheatConfig, int> _003C_003E9__29_331;

		public static Func<CheatConfig, float> _003C_003E9__29_332;

		public static Action<CheatConfig, float> _003C_003E9__29_333;

		public static Func<CheatConfig, float> _003C_003E9__29_334;

		public static Action<CheatConfig, float> _003C_003E9__29_335;

		public static Func<CheatConfig, bool> _003C_003E9__29_336;

		public static Action<CheatConfig, bool> _003C_003E9__29_337;

		public static Func<CheatConfig, bool> _003C_003E9__29_338;

		public static Action<CheatConfig, bool> _003C_003E9__29_339;

		public static Func<CheatConfig, bool> _003C_003E9__29_340;

		public static Action<CheatConfig, bool> _003C_003E9__29_341;

		public static Func<CheatConfig, bool> _003C_003E9__29_342;

		public static Action<CheatConfig, bool> _003C_003E9__29_343;

		public static Func<CheatConfig, string> _003C_003E9__29_344;

		public static Action<CheatConfig, int> _003C_003E9__29_345;

		public static Func<CheatConfig, float> _003C_003E9__29_346;

		public static Action<CheatConfig, float> _003C_003E9__29_347;

		public static Func<CheatConfig, bool> _003C_003E9__29_348;

		public static Action<CheatConfig, bool> _003C_003E9__29_349;

		public static Func<CheatConfig, float> _003C_003E9__29_350;

		public static Action<CheatConfig, float> _003C_003E9__29_351;

		public static Func<CheatConfig, bool> _003C_003E9__29_352;

		public static Action<CheatConfig, bool> _003C_003E9__29_353;

		public static Func<CheatConfig, float> _003C_003E9__29_354;

		public static Action<CheatConfig, float> _003C_003E9__29_355;

		public static Func<CheatConfig, float> _003C_003E9__29_356;

		public static Action<CheatConfig, float> _003C_003E9__29_357;

		public static Func<CheatConfig, bool> _003C_003E9__29_358;

		public static Action<CheatConfig, bool> _003C_003E9__29_359;

		public static Func<CheatConfig, bool> _003C_003E9__29_360;

		public static Action<CheatConfig, bool> _003C_003E9__29_361;

		public static Func<CheatConfig, string> _003C_003E9__29_362;

		public static Action<CheatConfig, int> _003C_003E9__29_363;

		public static Func<CheatConfig, string> _003C_003E9__29_364;

		public static Action<CheatConfig, int> _003C_003E9__29_365;

		public static Func<CheatConfig, bool> _003C_003E9__29_366;

		public static Action<CheatConfig, bool> _003C_003E9__29_367;

		public static Func<CheatConfig, bool> _003C_003E9__29_368;

		public static Action<CheatConfig, bool> _003C_003E9__29_369;

		public static Func<CheatConfig, bool> _003C_003E9__29_370;

		public static Action<CheatConfig, bool> _003C_003E9__29_371;

		public static Func<CheatConfig, bool> _003C_003E9__29_372;

		public static Action<CheatConfig, bool> _003C_003E9__29_373;

		public static Func<CheatConfig, string> _003C_003E9__29_374;

		public static Action<CheatConfig, int> _003C_003E9__29_375;

		public static Func<CheatConfig, bool> _003C_003E9__29_376;

		public static Action<CheatConfig, bool> _003C_003E9__29_377;

		public static Func<CheatConfig, bool> _003C_003E9__29_378;

		public static Action<CheatConfig, bool> _003C_003E9__29_379;

		public static Func<CheatConfig, bool> _003C_003E9__29_380;

		public static Action<CheatConfig, bool> _003C_003E9__29_381;

		public static Func<CheatConfig, bool> _003C_003E9__29_382;

		public static Action<CheatConfig, bool> _003C_003E9__29_383;

		public static Func<CheatConfig, bool> _003C_003E9__29_384;

		public static Action<CheatConfig, bool> _003C_003E9__29_385;

		public static Func<CheatConfig, bool> _003C_003E9__29_386;

		public static Action<CheatConfig, bool> _003C_003E9__29_387;

		public static Func<CheatConfig, bool> _003C_003E9__29_388;

		public static Action<CheatConfig, bool> _003C_003E9__29_389;

		public static Func<CheatConfig, bool> _003C_003E9__29_390;

		public static Action<CheatConfig, bool> _003C_003E9__29_391;

		public static Func<CheatConfig, bool> _003C_003E9__29_392;

		public static Action<CheatConfig, bool> _003C_003E9__29_393;

		public static Func<CheatConfig, bool> _003C_003E9__29_394;

		public static Action<CheatConfig, bool> _003C_003E9__29_395;

		public static Func<CheatConfig, bool> _003C_003E9__29_396;

		public static Action<CheatConfig, bool> _003C_003E9__29_397;

		public static Func<CheatConfig, bool> _003C_003E9__29_398;

		public static Action<CheatConfig, bool> _003C_003E9__29_399;

		public static Func<CheatConfig, bool> _003C_003E9__29_400;

		public static Action<CheatConfig, bool> _003C_003E9__29_401;

		public static Func<CheatConfig, bool> _003C_003E9__29_402;

		public static Action<CheatConfig, bool> _003C_003E9__29_403;

		public static Func<CheatConfig, bool> _003C_003E9__29_404;

		public static Action<CheatConfig, bool> _003C_003E9__29_405;

		public static Action<CheatConfig, T0085> _003C_003E9__29_406;

		public static Func<CheatConfig, string> _003C_003E9__29_407;

		public static Action<CheatConfig, int> _003C_003E9__29_408;

		public static Func<CheatConfig, string> _003C_003E9__29_409;

		public static Action<CheatConfig, int> _003C_003E9__29_410;

		public static Func<CheatConfig, bool> _003C_003E9__29_411;

		public static Action<CheatConfig, bool> _003C_003E9__29_412;

		public static Func<CheatConfig, float> _003C_003E9__29_413;

		public static Action<CheatConfig, float> _003C_003E9__29_414;

		public static Func<CheatConfig, bool> _003C_003E9__29_415;

		public static Action<CheatConfig, bool> _003C_003E9__29_416;

		public static Action<CheatConfig, T0085> _003C_003E9__29_417;

		public static Func<CheatConfig, bool> _003C_003E9__29_418;

		public static Action<CheatConfig, bool> _003C_003E9__29_419;

		public static Func<CheatConfig, bool> _003C_003E9__29_420;

		public static Action<CheatConfig, bool> _003C_003E9__29_421;

		public static Func<CheatConfig, bool> _003C_003E9__29_422;

		public static Action<CheatConfig, bool> _003C_003E9__29_423;

		public static Func<CheatConfig, string> _003C_003E9__29_424;

		public static Action<CheatConfig, int> _003C_003E9__29_425;

		public static Func<CheatConfig, bool> _003C_003E9__29_426;

		public static Action<CheatConfig, bool> _003C_003E9__29_427;

		public static Func<CheatConfig, bool> _003C_003E9__29_428;

		public static Action<CheatConfig, bool> _003C_003E9__29_429;

		public static Func<CheatConfig, bool> _003C_003E9__29_430;

		public static Action<CheatConfig, bool> _003C_003E9__29_431;

		public static Func<CheatConfig, string> _003C_003E9__29_432;

		public static Action<CheatConfig, int> _003C_003E9__29_433;

		public static Func<CheatConfig, bool> _003C_003E9__29_434;

		public static Action<CheatConfig, bool> _003C_003E9__29_435;

		public static Func<CheatConfig, bool> _003C_003E9__29_436;

		public static Action<CheatConfig, bool> _003C_003E9__29_437;

		public static Func<CheatConfig, bool> _003C_003E9__29_438;

		public static Action<CheatConfig, bool> _003C_003E9__29_439;

		public static Func<CheatConfig, bool> _003C_003E9__29_440;

		public static Action<CheatConfig, bool> _003C_003E9__29_441;

		public static Action<CheatConfig, T0085> _003C_003E9__29_442;

		public static Action<CheatConfig, T0085> _003C_003E9__29_443;

		public static Func<CheatConfig, bool> _003C_003E9__29_444;

		public static Action<CheatConfig, bool> _003C_003E9__29_445;

		public static Action<CheatConfig, T0085> _003C_003E9__29_446;

		public static Comparison<T0086> _003C_003E9__31_0;

		internal bool M0760(CheatConfig P_0)
		{
			return P_0.SilentAim;
		}

		internal void M0761(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAim = P_1;
		}

		internal bool M0762(CheatConfig P_0)
		{
			return P_0.SilentAimPlayers;
		}

		internal void M0763(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimPlayers = P_1;
		}

		internal bool M0764(CheatConfig P_0)
		{
			return P_0.SilentAimZombies;
		}

		internal void M0765(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimZombies = P_1;
		}

		internal bool M0766(CheatConfig P_0)
		{
			return P_0.SilentAimPrioritizeMega;
		}

		internal void M0767(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimPrioritizeMega = P_1;
		}

		internal bool M0768(CheatConfig P_0)
		{
			return P_0.SilentAimAnimals;
		}

		internal void M0769(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimAnimals = P_1;
		}

		internal bool M0770(CheatConfig P_0)
		{
			return P_0.SilentAimVisibleOnly;
		}

		internal void M0771(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimVisibleOnly = P_1;
		}

		internal bool M0772(CheatConfig P_0)
		{
			return P_0.SilentAimAutoShoot;
		}

		internal void M0773(CheatConfig P_0, bool P_1)
		{
			P_0.SilentAimAutoShoot = P_1;
		}

		internal float M0774(CheatConfig P_0)
		{
			return P_0.SilentAimFov;
		}

		internal void M0775(CheatConfig P_0, float P_1)
		{
			P_0.SilentAimFov = P_1;
		}

		internal float M0776(CheatConfig P_0)
		{
			return P_0.SilentAimHeadshotRate;
		}

		internal void M0777(CheatConfig P_0, float P_1)
		{
			P_0.SilentAimHeadshotRate = P_1;
		}

		internal bool M0778(CheatConfig P_0)
		{
			return P_0.AimAssist;
		}

		internal void M0779(CheatConfig P_0, bool P_1)
		{
			P_0.AimAssist = P_1;
		}

		internal float M0780(CheatConfig P_0)
		{
			return P_0.AimAssistFov;
		}

		internal void M0781(CheatConfig P_0, float P_1)
		{
			P_0.AimAssistFov = P_1;
		}

		internal float M0782(CheatConfig P_0)
		{
			return P_0.AimAssistSmoothing;
		}

		internal void M0783(CheatConfig P_0, float P_1)
		{
			P_0.AimAssistSmoothing = P_1;
		}

		internal bool M0784(CheatConfig P_0)
		{
			return P_0.Triggerbot;
		}

		internal void M0785(CheatConfig P_0, bool P_1)
		{
			P_0.Triggerbot = P_1;
		}

		internal bool M0786(CheatConfig P_0)
		{
			return P_0.TriggerbotHeadOnly;
		}

		internal void M0787(CheatConfig P_0, bool P_1)
		{
			P_0.TriggerbotHeadOnly = P_1;
		}

		internal float M0788(CheatConfig P_0)
		{
			return P_0.TriggerbotDelayMs;
		}

		internal void M0789(CheatConfig P_0, float P_1)
		{
			P_0.TriggerbotDelayMs = P_1;
		}

		internal bool M0790(CheatConfig P_0)
		{
			return P_0.HitboxExpander;
		}

		internal void M0791(CheatConfig P_0, bool P_1)
		{
			P_0.HitboxExpander = P_1;
		}

		internal float M0792(CheatConfig P_0)
		{
			return P_0.HitboxScale;
		}

		internal void M0793(CheatConfig P_0, float P_1)
		{
			P_0.HitboxScale = P_1;
		}

		internal bool M0794(CheatConfig P_0)
		{
			return P_0.CharacterScaleEnabled;
		}

		internal void M0795(CheatConfig P_0, bool P_1)
		{
			P_0.CharacterScaleEnabled = P_1;
		}

		internal float M0796(CheatConfig P_0)
		{
			return P_0.CharacterScale;
		}

		internal void M0797(CheatConfig P_0, float P_1)
		{
			P_0.CharacterScale = P_1;
		}

		internal bool M0798(CheatConfig P_0)
		{
			return P_0.CharacterScalePlayers;
		}

		internal void M0799(CheatConfig P_0, bool P_1)
		{
			P_0.CharacterScalePlayers = P_1;
		}

		internal bool M0800(CheatConfig P_0)
		{
			return P_0.CharacterScaleZombies;
		}

		internal void M0801(CheatConfig P_0, bool P_1)
		{
			P_0.CharacterScaleZombies = P_1;
		}

		internal bool M0802(CheatConfig P_0)
		{
			return P_0.CharacterScaleAnimals;
		}

		internal void M0803(CheatConfig P_0, bool P_1)
		{
			P_0.CharacterScaleAnimals = P_1;
		}

		internal bool M0804(CheatConfig P_0)
		{
			return P_0.InfiniteAmmo;
		}

		internal void M0805(CheatConfig P_0, bool P_1)
		{
			P_0.InfiniteAmmo = P_1;
		}

		internal bool M0806(CheatConfig P_0)
		{
			return P_0.NoRecoil;
		}

		internal void M0807(CheatConfig P_0, bool P_1)
		{
			P_0.NoRecoil = P_1;
		}

		internal float M0808(CheatConfig P_0)
		{
			return P_0.RecoilControlPercent;
		}

		internal void M0809(CheatConfig P_0, float P_1)
		{
			P_0.RecoilControlPercent = P_1;
		}

		internal bool M0810(CheatConfig P_0)
		{
			return P_0.NoSpread;
		}

		internal void M0811(CheatConfig P_0, bool P_1)
		{
			P_0.NoSpread = P_1;
		}

		internal bool M0812(CheatConfig P_0)
		{
			return P_0.NoSway;
		}

		internal void M0813(CheatConfig P_0, bool P_1)
		{
			P_0.NoSway = P_1;
		}

		internal bool M0814(CheatConfig P_0)
		{
			return P_0.NoFlinch;
		}

		internal void M0815(CheatConfig P_0, bool P_1)
		{
			P_0.NoFlinch = P_1;
		}

		internal bool M0816(CheatConfig P_0)
		{
			return P_0.RapidFire;
		}

		internal void M0817(CheatConfig P_0, bool P_1)
		{
			P_0.RapidFire = P_1;
		}

		internal float M0818(CheatConfig P_0)
		{
			return P_0.FireRateMultiplier;
		}

		internal void M0819(CheatConfig P_0, float P_1)
		{
			P_0.FireRateMultiplier = P_1;
		}

		internal bool M0820(CheatConfig P_0)
		{
			return P_0.InstantReload;
		}

		internal void M0821(CheatConfig P_0, bool P_1)
		{
			P_0.InstantReload = P_1;
		}

		internal bool M0822(CheatConfig P_0)
		{
			return P_0.InstantEquip;
		}

		internal void M0823(CheatConfig P_0, bool P_1)
		{
			P_0.InstantEquip = P_1;
		}

		internal bool M0824(CheatConfig P_0)
		{
			return P_0.Wallbang;
		}

		internal void M0825(CheatConfig P_0, bool P_1)
		{
			P_0.Wallbang = P_1;
		}

		internal bool M0826(CheatConfig P_0)
		{
			return P_0.MeleeReach;
		}

		internal void M0827(CheatConfig P_0, bool P_1)
		{
			P_0.MeleeReach = P_1;
		}

		internal float M0828(CheatConfig P_0)
		{
			return P_0.MeleeReachMeters;
		}

		internal void M0829(CheatConfig P_0, float P_1)
		{
			P_0.MeleeReachMeters = P_1;
		}

		internal bool M0830(CheatConfig P_0)
		{
			return P_0.FastMelee;
		}

		internal void M0831(CheatConfig P_0, bool P_1)
		{
			P_0.FastMelee = P_1;
		}

		internal bool M0832(CheatConfig P_0)
		{
			return P_0.MeleeAura;
		}

		internal void M0833(CheatConfig P_0, bool P_1)
		{
			P_0.MeleeAura = P_1;
		}

		internal bool M0834(CheatConfig P_0)
		{
			return P_0.BulletTracers;
		}

		internal void M0835(CheatConfig P_0, bool P_1)
		{
			P_0.BulletTracers = P_1;
		}

		internal bool M0836(CheatConfig P_0)
		{
			return P_0.ExplosiveBullets;
		}

		internal void M0837(CheatConfig P_0, bool P_1)
		{
			P_0.ExplosiveBullets = P_1;
		}

		internal bool M0838(CheatConfig P_0)
		{
			return P_0.OneHitKillPvE;
		}

		internal void M0839(CheatConfig P_0, bool P_1)
		{
			P_0.OneHitKillPvE = P_1;
		}

		internal bool M0840(CheatConfig P_0)
		{
			return P_0.WeaponCharm;
		}

		internal void M0841(CheatConfig P_0, bool P_1)
		{
			P_0.WeaponCharm = P_1;
		}

		internal bool M0842(CheatConfig P_0)
		{
			return P_0.StatTrakEnabled;
		}

		internal void M0843(CheatConfig P_0, bool P_1)
		{
			P_0.StatTrakEnabled = P_1;
		}

		internal bool M0844(CheatConfig P_0)
		{
			return P_0.PlayerEsp;
		}

		internal void M0845(CheatConfig P_0, bool P_1)
		{
			P_0.PlayerEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal string M0846(CheatConfig P_0)
		{
			return EspStyleNames[Mathf.Clamp(P_0.EspStyle, 0, EspStyleNames.Length - 1)];
		}

		internal void M0847(CheatConfig P_0, int P_1)
		{
			P_0.EspStyle = (P_0.EspStyle + P_1 + EspStyleNames.Length) % EspStyleNames.Length;
		}

		internal string M0848(CheatConfig P_0)
		{
			return BoxStyleNames[Mathf.Clamp(P_0.BoxStyle, 0, BoxStyleNames.Length - 1)];
		}

		internal void M0849(CheatConfig P_0, int P_1)
		{
			P_0.BoxStyle = (P_0.BoxStyle + P_1 + BoxStyleNames.Length) % BoxStyleNames.Length;
		}

		internal bool M0850(CheatConfig P_0)
		{
			return P_0.PlayerBox;
		}

		internal void M0851(CheatConfig P_0, bool P_1)
		{
			P_0.PlayerBox = P_1;
		}

		internal bool M0852(CheatConfig P_0)
		{
			return P_0.PlayerSkeleton;
		}

		internal void M0853(CheatConfig P_0, bool P_1)
		{
			P_0.PlayerSkeleton = P_1;
		}

		internal bool M0854(CheatConfig P_0)
		{
			return P_0.PlayerSnapline;
		}

		internal void M0855(CheatConfig P_0, bool P_1)
		{
			P_0.PlayerSnapline = P_1;
		}

		internal float M0856(CheatConfig P_0)
		{
			return P_0.PlayerMaxDistance;
		}

		internal void M0857(CheatConfig P_0, float P_1)
		{
			P_0.PlayerMaxDistance = P_1;
		}

		internal bool M0858(CheatConfig P_0)
		{
			return P_0.NpcEsp;
		}

		internal void M0859(CheatConfig P_0, bool P_1)
		{
			P_0.NpcEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0860(CheatConfig P_0)
		{
			return P_0.NpcBox;
		}

		internal void M0861(CheatConfig P_0, bool P_1)
		{
			P_0.NpcBox = P_1;
		}

		internal bool M0862(CheatConfig P_0)
		{
			return P_0.NpcSkeleton;
		}

		internal void M0863(CheatConfig P_0, bool P_1)
		{
			P_0.NpcSkeleton = P_1;
		}

		internal bool M0864(CheatConfig P_0)
		{
			return P_0.NpcSnapline;
		}

		internal void M0865(CheatConfig P_0, bool P_1)
		{
			P_0.NpcSnapline = P_1;
		}

		internal float M0866(CheatConfig P_0)
		{
			return P_0.NpcMaxDistance;
		}

		internal void M0867(CheatConfig P_0, float P_1)
		{
			P_0.NpcMaxDistance = P_1;
		}

		internal bool M0868(CheatConfig P_0)
		{
			return P_0.ZombieEsp;
		}

		internal void M0869(CheatConfig P_0, bool P_1)
		{
			P_0.ZombieEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0870(CheatConfig P_0)
		{
			return P_0.ZombieBox;
		}

		internal void M0871(CheatConfig P_0, bool P_1)
		{
			P_0.ZombieBox = P_1;
		}

		internal bool M0872(CheatConfig P_0)
		{
			return P_0.ZombieSkeleton;
		}

		internal void M0873(CheatConfig P_0, bool P_1)
		{
			P_0.ZombieSkeleton = P_1;
		}

		internal bool M0874(CheatConfig P_0)
		{
			return P_0.ZombieOnlySpecial;
		}

		internal void M0875(CheatConfig P_0, bool P_1)
		{
			P_0.ZombieOnlySpecial = P_1;
		}

		internal float M0876(CheatConfig P_0)
		{
			return P_0.ZombieMaxDistance;
		}

		internal void M0877(CheatConfig P_0, float P_1)
		{
			P_0.ZombieMaxDistance = P_1;
		}

		internal bool M0878(CheatConfig P_0)
		{
			return P_0.BedEsp;
		}

		internal void M0879(CheatConfig P_0, bool P_1)
		{
			P_0.BedEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0880(CheatConfig P_0)
		{
			return P_0.FlagEsp;
		}

		internal void M0881(CheatConfig P_0, bool P_1)
		{
			P_0.FlagEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0882(CheatConfig P_0)
		{
			return P_0.StorageEsp;
		}

		internal void M0883(CheatConfig P_0, bool P_1)
		{
			P_0.StorageEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0884(CheatConfig P_0)
		{
			return P_0.SentryEsp;
		}

		internal void M0885(CheatConfig P_0, bool P_1)
		{
			P_0.SentryEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0886(CheatConfig P_0)
		{
			return P_0.VehicleEsp;
		}

		internal void M0887(CheatConfig P_0, bool P_1)
		{
			P_0.VehicleEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0888(CheatConfig P_0)
		{
			return P_0.ItemEsp;
		}

		internal void M0889(CheatConfig P_0, bool P_1)
		{
			P_0.ItemEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0890(CheatConfig P_0)
		{
			return P_0.ThroughWallLoot;
		}

		internal void M0891(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallLoot = P_1;
		}

		internal bool M0892(CheatConfig P_0)
		{
			return P_0.ThroughWallLootAutoMagnet;
		}

		internal void M0893(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallLootAutoMagnet = P_1;
		}

		internal bool M0894(CheatConfig P_0)
		{
			return P_0.ThroughWallLootHighlight;
		}

		internal void M0895(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallLootHighlight = P_1;
		}

		internal float M0896(CheatConfig P_0)
		{
			return P_0.ThroughWallLootRange;
		}

		internal void M0897(CheatConfig P_0, float P_1)
		{
			P_0.ThroughWallLootRange = P_1;
		}

		internal bool M0898(CheatConfig P_0)
		{
			return P_0.ThroughWallBedClaim;
		}

		internal void M0899(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallBedClaim = P_1;
		}

		internal bool M0900(CheatConfig P_0)
		{
			return P_0.ThroughWallInteractAcSafe;
		}

		internal void M0901(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallInteractAcSafe = P_1;
		}

		internal bool M0902(CheatConfig P_0)
		{
			return P_0.ThroughWallBedAllowUnclaimOwn;
		}

		internal void M0903(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallBedAllowUnclaimOwn = P_1;
		}

		internal bool M0904(CheatConfig P_0)
		{
			return P_0.ThroughWallBedAutoClaim;
		}

		internal void M0905(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallBedAutoClaim = P_1;
		}

		internal bool M0906(CheatConfig P_0)
		{
			return P_0.ThroughWallStorageOpen;
		}

		internal void M0907(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallStorageOpen = P_1;
		}

		internal bool M0908(CheatConfig P_0)
		{
			return P_0.ThroughWallStorageAllowStructAttempt;
		}

		internal void M0909(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallStorageAllowStructAttempt = P_1;
		}

		internal bool M0910(CheatConfig P_0)
		{
			return P_0.ThroughWallStorageHoldAutoPeek;
		}

		internal void M0911(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallStorageHoldAutoPeek = P_1;
		}

		internal bool M0912(CheatConfig P_0)
		{
			return P_0.ThroughWallInteractLegitReachCap;
		}

		internal void M0913(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallInteractLegitReachCap = P_1;
		}

		internal bool M0914(CheatConfig P_0)
		{
			return P_0.ThroughWallInteractHighlight;
		}

		internal void M0915(CheatConfig P_0, bool P_1)
		{
			P_0.ThroughWallInteractHighlight = P_1;
		}

		internal float M0916(CheatConfig P_0)
		{
			return P_0.ThroughWallInteractRange;
		}

		internal void M0917(CheatConfig P_0, float P_1)
		{
			P_0.ThroughWallInteractRange = P_1;
		}

		internal bool M0918(CheatConfig P_0)
		{
			return P_0.AnimalEsp;
		}

		internal void M0919(CheatConfig P_0, bool P_1)
		{
			P_0.AnimalEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0920(CheatConfig P_0)
		{
			return P_0.SoundEsp;
		}

		internal void M0921(CheatConfig P_0, bool P_1)
		{
			P_0.SoundEsp = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0922(CheatConfig P_0)
		{
			return P_0.SoundEspOnRadar;
		}

		internal void M0923(CheatConfig P_0, bool P_1)
		{
			P_0.SoundEspOnRadar = P_1;
		}

		internal bool M0924(CheatConfig P_0)
		{
			return P_0.SoundEspShowGunshots;
		}

		internal void M0925(CheatConfig P_0, bool P_1)
		{
			P_0.SoundEspShowGunshots = P_1;
		}

		internal bool M0926(CheatConfig P_0)
		{
			return P_0.SoundEspDirectionArrows;
		}

		internal void M0927(CheatConfig P_0, bool P_1)
		{
			P_0.SoundEspDirectionArrows = P_1;
		}

		internal bool M0928(CheatConfig P_0)
		{
			if (!P_0.ZombieVisionCone)
			{
				return P_0.PlayerVisionCone;
			}
			return true;
		}

		internal void M0929(CheatConfig P_0, bool P_1)
		{
			P_0.ZombieVisionCone = P_1;
			P_0.PlayerVisionCone = P_1;
			P_0.SyncEspMaster();
		}

		internal bool M0930(CheatConfig P_0)
		{
			return P_0.OutOfFovArrows;
		}

		internal void M0931(CheatConfig P_0, bool P_1)
		{
			P_0.OutOfFovArrows = P_1;
		}

		internal bool M0932(CheatConfig P_0)
		{
			return P_0.SniperPipScope;
		}

		internal void M0933(CheatConfig P_0, bool P_1)
		{
			P_0.SniperPipScope = P_1;
		}

		internal bool M0934(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[2];
		}

		internal void M0935(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[2] = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0936(CheatConfig P_0)
		{
			return P_0.GunChamsSkipOptics;
		}

		internal void M0937(CheatConfig P_0, bool P_1)
		{
			P_0.GunChamsSkipOptics = P_1;
		}

		internal bool M0938(CheatConfig P_0)
		{
			return P_0.ChamsSkinSheen;
		}

		internal void M0939(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsSkinSheen = P_1;
		}

		internal float M0940(CheatConfig P_0)
		{
			return P_0.ChamsBrightness[2];
		}

		internal void M0941(CheatConfig P_0, float P_1)
		{
			P_0.ChamsBrightness[2] = P_1;
		}

		internal string M0942(CheatConfig P_0)
		{
			return ChamsRenderer.F0681[ChamsRenderer.M0638(P_0.ChamsUvAngle)];
		}

		internal void M0943(CheatConfig P_0, int P_1)
		{
			P_0.ChamsUvAngle = Mathf.Repeat(Mathf.Round(P_0.ChamsUvAngle / 90f) * 90f + (float)P_1 * 90f, 360f);
		}

		internal float M0944(CheatConfig P_0)
		{
			return P_0.ChamsUvAngle;
		}

		internal void M0945(CheatConfig P_0, float P_1)
		{
			P_0.ChamsUvAngle = P_1;
		}

		internal bool M0946(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[1];
		}

		internal void M0947(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[1] = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0948(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[7];
		}

		internal void M0949(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[7] = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0950(CheatConfig P_0)
		{
			return P_0.PlayerChamsAlwaysOnTop;
		}

		internal void M0951(CheatConfig P_0, bool P_1)
		{
			P_0.PlayerChamsAlwaysOnTop = P_1;
		}

		internal string M0952(CheatConfig P_0)
		{
			return ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)];
		}

		internal void M0953(CheatConfig P_0, int P_1)
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		}

		internal bool M0954(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[0];
		}

		internal void M0955(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[0] = P_1;
			P_0.SyncChamsMaster();
		}

		internal string M0956(CheatConfig P_0)
		{
			return ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)];
		}

		internal void M0957(CheatConfig P_0, int P_1)
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		}

		internal bool M0958(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[3];
		}

		internal void M0959(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[3] = P_1;
			P_0.SyncChamsMaster();
		}

		internal string M0960(CheatConfig P_0)
		{
			return ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)];
		}

		internal void M0961(CheatConfig P_0, int P_1)
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		}

		internal bool M0962(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[5];
		}

		internal void M0963(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[5] = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0964(CheatConfig P_0)
		{
			return P_0.ChamsEnabled[6];
		}

		internal void M0965(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsEnabled[6] = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0966(CheatConfig P_0)
		{
			return P_0.ChamsReactiveKillGlow;
		}

		internal void M0967(CheatConfig P_0, bool P_1)
		{
			P_0.ChamsReactiveKillGlow = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0968(CheatConfig P_0)
		{
			return P_0.CelToonGlobalOutline;
		}

		internal void M0969(CheatConfig P_0, bool P_1)
		{
			P_0.CelToonGlobalOutline = P_1;
			P_0.SyncChamsMaster();
		}

		internal bool M0970(CheatConfig P_0)
		{
			return P_0.CustomSkybox;
		}

		internal void M0971(CheatConfig P_0, bool P_1)
		{
			P_0.CustomSkybox = P_1;
			if (P_1)
			{
				P_0.PanoramaSkybox = false;
			}
			else
			{
				P_0.CustomGradSky = false;
			}
		}

		internal bool M0972(CheatConfig P_0)
		{
			return P_0.SkyboxSyncAtmosphere;
		}

		internal void M0973(CheatConfig P_0, bool P_1)
		{
			P_0.SkyboxSyncAtmosphere = P_1;
		}

		internal float M0974(CheatConfig P_0)
		{
			return P_0.SkyboxExposure;
		}

		internal void M0975(CheatConfig P_0, float P_1)
		{
			P_0.SkyboxExposure = P_1;
		}

		internal bool M0976(CheatConfig P_0)
		{
			return P_0.PanoramaSkybox;
		}

		internal void M0977(CheatConfig P_0, bool P_1)
		{
			P_0.PanoramaSkybox = P_1;
			if (P_1)
			{
				P_0.CustomSkybox = false;
				P_0.CustomGradSky = false;
			}
		}

		internal bool M0978(CheatConfig P_0)
		{
			return P_0.CustomGradSky;
		}

		internal void M0979(CheatConfig P_0, bool P_1)
		{
			P_0.CustomGradSky = P_1;
			if (P_1)
			{
				P_0.CustomSkybox = true;
				P_0.PanoramaSkybox = false;
			}
		}

		internal bool M0980(CheatConfig P_0)
		{
			return P_0.WorldColorizerEnabled;
		}

		internal void M0981(CheatConfig P_0, bool P_1)
		{
			P_0.WorldColorizerEnabled = P_1;
			if (P_1 && !P_0.AnyWorldColorEnabled() && P_0.WorldColEnabled != null)
			{
				for (int i = 0; i < P_0.WorldColEnabled.Length; i++)
				{
					P_0.WorldColEnabled[i] = true;
				}
			}
			else if (!P_1 && P_0.WorldColEnabled != null)
			{
				for (int j = 0; j < P_0.WorldColEnabled.Length; j++)
				{
					P_0.WorldColEnabled[j] = false;
				}
			}
		}

		internal void M0982(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnAutoPresetWorldPalette?.Invoke(0);
		}

		internal void M0983(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnAutoPresetWorldPalette?.Invoke(4);
		}

		internal void M0984(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnResetAllColors?.Invoke();
		}

		internal bool M0985(CheatConfig P_0)
		{
			return P_0.WaterColorOverride;
		}

		internal void M0986(CheatConfig P_0, bool P_1)
		{
			P_0.WaterColorOverride = P_1;
		}

		internal bool M0987(CheatConfig P_0)
		{
			return P_0.Fullbright;
		}

		internal void M0988(CheatConfig P_0, bool P_1)
		{
			P_0.Fullbright = P_1;
		}

		internal bool M0989(CheatConfig P_0)
		{
			return P_0.TreeFxEnabled;
		}

		internal void M0990(CheatConfig P_0, bool P_1)
		{
			P_0.TreeFxEnabled = P_1;
		}

		internal string M0991(CheatConfig P_0)
		{
			return EspEffectNames[Mathf.Clamp(P_0.TreeFxMode, 0, 6)];
		}

		internal void M0992(CheatConfig P_0, int P_1)
		{
			P_0.TreeFxMode = (P_0.TreeFxMode + P_1 + 7) % 7;
		}

		internal bool M0993(CheatConfig P_0)
		{
			return P_0.TreeFxLeafTint;
		}

		internal void M0994(CheatConfig P_0, bool P_1)
		{
			P_0.TreeFxLeafTint = P_1;
		}

		internal bool M0995(CheatConfig P_0)
		{
			return P_0.TreeFxBranchArcs;
		}

		internal void M0996(CheatConfig P_0, bool P_1)
		{
			P_0.TreeFxBranchArcs = P_1;
		}

		internal bool M0997(CheatConfig P_0)
		{
			return P_0.CustomPrecipitation;
		}

		internal void M0998(CheatConfig P_0, bool P_1)
		{
			P_0.CustomPrecipitation = P_1;
		}

		internal bool M0999(CheatConfig P_0)
		{
			return P_0.MeteorShowerAuto;
		}

		internal void M1000(CheatConfig P_0, bool P_1)
		{
			P_0.MeteorShowerAuto = P_1;
		}

		internal bool M1001(CheatConfig P_0)
		{
			return P_0.ColorGradingEnabled;
		}

		internal void M1002(CheatConfig P_0, bool P_1)
		{
			P_0.ColorGradingEnabled = P_1;
		}

		internal bool M1003(CheatConfig P_0)
		{
			return P_0.RemGrass;
		}

		internal void M1004(CheatConfig P_0, bool P_1)
		{
			P_0.RemGrass = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1005(CheatConfig P_0)
		{
			return P_0.RemTrees;
		}

		internal void M1006(CheatConfig P_0, bool P_1)
		{
			P_0.RemTrees = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1007(CheatConfig P_0)
		{
			return P_0.RemTreeLeavesOnly;
		}

		internal void M1008(CheatConfig P_0, bool P_1)
		{
			P_0.RemTreeLeavesOnly = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1009(CheatConfig P_0)
		{
			return P_0.RemRocks;
		}

		internal void M1010(CheatConfig P_0, bool P_1)
		{
			P_0.RemRocks = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1011(CheatConfig P_0)
		{
			return P_0.RemBuildingsLarge;
		}

		internal void M1012(CheatConfig P_0, bool P_1)
		{
			P_0.RemBuildingsLarge = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1013(CheatConfig P_0)
		{
			return P_0.RemObjectsMedium;
		}

		internal void M1014(CheatConfig P_0, bool P_1)
		{
			P_0.RemObjectsMedium = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1015(CheatConfig P_0)
		{
			return P_0.RemPropsSmall;
		}

		internal void M1016(CheatConfig P_0, bool P_1)
		{
			P_0.RemPropsSmall = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1017(CheatConfig P_0)
		{
			return P_0.RemDecals;
		}

		internal void M1018(CheatConfig P_0, bool P_1)
		{
			P_0.RemDecals = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1019(CheatConfig P_0)
		{
			return P_0.RemRubble;
		}

		internal void M1020(CheatConfig P_0, bool P_1)
		{
			P_0.RemRubble = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1021(CheatConfig P_0)
		{
			return P_0.RemBarricades;
		}

		internal void M1022(CheatConfig P_0, bool P_1)
		{
			P_0.RemBarricades = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1023(CheatConfig P_0)
		{
			return P_0.RemWater;
		}

		internal void M1024(CheatConfig P_0, bool P_1)
		{
			P_0.RemWater = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1025(CheatConfig P_0)
		{
			return P_0.RemCloudsAndLights;
		}

		internal void M1026(CheatConfig P_0, bool P_1)
		{
			P_0.RemCloudsAndLights = P_1;
			P_0.SyncRemoverMaster();
		}

		internal bool M1027(CheatConfig P_0)
		{
			return P_0.RemCustomDistance;
		}

		internal void M1028(CheatConfig P_0, bool P_1)
		{
			P_0.RemCustomDistance = P_1;
			P_0.SyncRemoverMaster();
		}

		internal float M1029(CheatConfig P_0)
		{
			return P_0.RemObjectDrawDist;
		}

		internal void M1030(CheatConfig P_0, float P_1)
		{
			P_0.RemObjectDrawDist = P_1;
		}

		internal float M1031(CheatConfig P_0)
		{
			return P_0.RemTreeDrawDist;
		}

		internal void M1032(CheatConfig P_0, float P_1)
		{
			P_0.RemTreeDrawDist = P_1;
		}

		internal void M1033(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnRestoreAllWorld?.Invoke();
		}

		internal bool M1034(CheatConfig P_0)
		{
			return P_0.GodMode;
		}

		internal void M1035(CheatConfig P_0, bool P_1)
		{
			P_0.GodMode = P_1;
		}

		internal bool M1036(CheatConfig P_0)
		{
			return P_0.InfiniteStamina;
		}

		internal void M1037(CheatConfig P_0, bool P_1)
		{
			P_0.InfiniteStamina = P_1;
		}

		internal bool M1038(CheatConfig P_0)
		{
			if (P_0.NoHunger)
			{
				return P_0.NoThirst;
			}
			return false;
		}

		internal void M1039(CheatConfig P_0, bool P_1)
		{
			P_0.NoHunger = P_1;
			P_0.NoThirst = P_1;
			P_0.NoBleeding = P_1;
			P_0.NoBrokenLegs = P_1;
		}

		internal bool M1040(CheatConfig P_0)
		{
			return P_0.Fly;
		}

		internal void M1041(CheatConfig P_0, bool P_1)
		{
			P_0.Fly = P_1;
		}

		internal float M1042(CheatConfig P_0)
		{
			return P_0.FlySpeed;
		}

		internal void M1043(CheatConfig P_0, float P_1)
		{
			P_0.FlySpeed = P_1;
		}

		internal bool M1044(CheatConfig P_0)
		{
			return P_0.VehicleFly;
		}

		internal void M1045(CheatConfig P_0, bool P_1)
		{
			P_0.VehicleFly = P_1;
		}

		internal bool M1046(CheatConfig P_0)
		{
			return P_0.VehicleFlyNoclip;
		}

		internal void M1047(CheatConfig P_0, bool P_1)
		{
			P_0.VehicleFlyNoclip = P_1;
		}

		internal float M1048(CheatConfig P_0)
		{
			return P_0.VehicleFlySpeed;
		}

		internal void M1049(CheatConfig P_0, float P_1)
		{
			P_0.VehicleFlySpeed = P_1;
		}

		internal bool M1050(CheatConfig P_0)
		{
			return P_0.GrapplingHook;
		}

		internal void M1051(CheatConfig P_0, bool P_1)
		{
			P_0.GrapplingHook = P_1;
		}

		internal bool M1052(CheatConfig P_0)
		{
			return P_0.WallClimb;
		}

		internal void M1053(CheatConfig P_0, bool P_1)
		{
			P_0.WallClimb = P_1;
		}

		internal bool M1054(CheatConfig P_0)
		{
			return P_0.JesusMode;
		}

		internal void M1055(CheatConfig P_0, bool P_1)
		{
			P_0.JesusMode = P_1;
		}

		internal bool M1056(CheatConfig P_0)
		{
			return P_0.AirJump;
		}

		internal void M1057(CheatConfig P_0, bool P_1)
		{
			P_0.AirJump = P_1;
		}

		internal bool M1058(CheatConfig P_0)
		{
			return P_0.Nightvision;
		}

		internal void M1059(CheatConfig P_0, bool P_1)
		{
			P_0.Nightvision = P_1;
		}

		internal bool M1060(CheatConfig P_0)
		{
			return P_0.MotionBlurEnabled;
		}

		internal void M1061(CheatConfig P_0, bool P_1)
		{
			P_0.MotionBlurEnabled = P_1;
		}

		internal string M1062(CheatConfig P_0)
		{
			return PhotoStudio.F1455[Mathf.Clamp(P_0.MotionBlurMode, 0, 2)];
		}

		internal void M1063(CheatConfig P_0, int P_1)
		{
			P_0.MotionBlurMode = (P_0.MotionBlurMode + P_1 + 3) % 3;
		}

		internal float M1064(CheatConfig P_0)
		{
			return P_0.MotionBlurStrength;
		}

		internal void M1065(CheatConfig P_0, float P_1)
		{
			P_0.MotionBlurStrength = P_1;
		}

		internal bool M1066(CheatConfig P_0)
		{
			return P_0.MotionBlurAdsReduce;
		}

		internal void M1067(CheatConfig P_0, bool P_1)
		{
			P_0.MotionBlurAdsReduce = P_1;
		}

		internal bool M1068(CheatConfig P_0)
		{
			return P_0.MotionBlurKeepGunCrisp;
		}

		internal void M1069(CheatConfig P_0, bool P_1)
		{
			P_0.MotionBlurKeepGunCrisp = P_1;
		}

		internal bool M1070(CheatConfig P_0)
		{
			return P_0.PostFxBloom;
		}

		internal void M1071(CheatConfig P_0, bool P_1)
		{
			P_0.PostFxBloom = P_1;
		}

		internal float M1072(CheatConfig P_0)
		{
			return P_0.PostFxBloomIntensity;
		}

		internal void M1073(CheatConfig P_0, float P_1)
		{
			P_0.PostFxBloomIntensity = P_1;
		}

		internal bool M1074(CheatConfig P_0)
		{
			return P_0.PostFxAmbientOcclusion;
		}

		internal void M1075(CheatConfig P_0, bool P_1)
		{
			P_0.PostFxAmbientOcclusion = P_1;
		}

		internal bool M1076(CheatConfig P_0)
		{
			return P_0.PostFxChromatic;
		}

		internal void M1077(CheatConfig P_0, bool P_1)
		{
			P_0.PostFxChromatic = P_1;
		}

		internal bool M1078(CheatConfig P_0)
		{
			return P_0.FreecamEnabled;
		}

		internal void M1079(CheatConfig P_0, bool P_1)
		{
			P_0.FreecamEnabled = P_1;
		}

		internal string M1080(CheatConfig P_0)
		{
			if (P_0.FreecamMode != 1)
			{
				if (P_0.FreecamMode != 2)
				{
					return "Free";
				}
				return "Focus";
			}
			return "Follow";
		}

		internal void M1081(CheatConfig P_0, int P_1)
		{
			P_0.FreecamMode = (P_0.FreecamMode + P_1 + 3) % 3;
		}

		internal float M1082(CheatConfig P_0)
		{
			return P_0.FreecamSpeed;
		}

		internal void M1083(CheatConfig P_0, float P_1)
		{
			P_0.FreecamSpeed = P_1;
		}

		internal float M1084(CheatConfig P_0)
		{
			return P_0.FreecamFov;
		}

		internal void M1085(CheatConfig P_0, float P_1)
		{
			P_0.FreecamFov = P_1;
		}

		internal bool M1086(CheatConfig P_0)
		{
			return P_0.FreecamFreezeMovement;
		}

		internal void M1087(CheatConfig P_0, bool P_1)
		{
			P_0.FreecamFreezeMovement = P_1;
		}

		internal bool M1088(CheatConfig P_0)
		{
			return P_0.FreecamShowThirdPersonBody;
		}

		internal void M1089(CheatConfig P_0, bool P_1)
		{
			P_0.FreecamShowThirdPersonBody = P_1;
		}

		internal bool M1090(CheatConfig P_0)
		{
			return P_0.ViewmodelOverride;
		}

		internal void M1091(CheatConfig P_0, bool P_1)
		{
			P_0.ViewmodelOverride = P_1;
		}

		internal bool M1092(CheatConfig P_0)
		{
			return P_0.AspectRatioEnabled;
		}

		internal void M1093(CheatConfig P_0, bool P_1)
		{
			P_0.AspectRatioEnabled = P_1;
		}

		internal string M1094(CheatConfig P_0)
		{
			return AspectRatioNames[Mathf.Clamp(P_0.AspectRatioMode, 0, 6)];
		}

		internal void M1095(CheatConfig P_0, int P_1)
		{
			P_0.AspectRatioMode = (P_0.AspectRatioMode + P_1 + 7) % 7;
		}

		internal float M1096(CheatConfig P_0)
		{
			return P_0.AspectRatioValue;
		}

		internal void M1097(CheatConfig P_0, float P_1)
		{
			P_0.AspectRatioMode = 6;
			P_0.AspectRatioValue = P_1;
		}

		internal bool M1098(CheatConfig P_0)
		{
			return P_0.AdsSensitivityEnabled;
		}

		internal void M1099(CheatConfig P_0, bool P_1)
		{
			P_0.AdsSensitivityEnabled = P_1;
		}

		internal float M1100(CheatConfig P_0)
		{
			return P_0.AdsSensitivityMultiplier;
		}

		internal void M1101(CheatConfig P_0, float P_1)
		{
			P_0.AdsSensitivityMultiplier = P_1;
		}

		internal bool M1102(CheatConfig P_0)
		{
			return P_0.SpeedMultiplier > 1.05f;
		}

		internal void M1103(CheatConfig P_0, bool P_1)
		{
			P_0.SpeedMultiplier = (P_1 ? 1.55f : 1f);
		}

		internal float M1104(CheatConfig P_0)
		{
			return P_0.SpeedMultiplier;
		}

		internal void M1105(CheatConfig P_0, float P_1)
		{
			P_0.SpeedMultiplier = P_1;
		}

		internal float M1106(CheatConfig P_0)
		{
			return P_0.JumpMultiplier;
		}

		internal void M1107(CheatConfig P_0, float P_1)
		{
			P_0.JumpMultiplier = P_1;
		}

		internal bool M1108(CheatConfig P_0)
		{
			return P_0.Watermark;
		}

		internal void M1109(CheatConfig P_0, bool P_1)
		{
			P_0.Watermark = P_1;
		}

		internal bool M1110(CheatConfig P_0)
		{
			return P_0.HudArrayList;
		}

		internal void M1111(CheatConfig P_0, bool P_1)
		{
			P_0.HudArrayList = P_1;
		}

		internal string M1112(CheatConfig P_0)
		{
			if (P_0.HudArrayListCorner != 1)
			{
				return "Top-Left";
			}
			return "Top-Right";
		}

		internal void M1113(CheatConfig P_0, int P_1)
		{
			P_0.HudArrayListCorner = 1 - P_0.HudArrayListCorner;
		}

		internal string M1114(CheatConfig P_0)
		{
			if (P_0.HudArrayListColorMode != 0)
			{
				if (P_0.HudArrayListColorMode != 1)
				{
					return "Category";
				}
				return "Rainbow";
			}
			return "Accent";
		}

		internal void M1115(CheatConfig P_0, int P_1)
		{
			P_0.HudArrayListColorMode = (P_0.HudArrayListColorMode + P_1 + 3) % 3;
		}

		internal bool M1116(CheatConfig P_0)
		{
			return P_0.HudInfoBar;
		}

		internal void M1117(CheatConfig P_0, bool P_1)
		{
			P_0.HudInfoBar = P_1;
		}

		internal bool M1118(CheatConfig P_0)
		{
			return P_0.HudKeystrokes;
		}

		internal void M1119(CheatConfig P_0, bool P_1)
		{
			P_0.HudKeystrokes = P_1;
		}

		internal bool M1120(CheatConfig P_0)
		{
			return P_0.HudVitalsBar;
		}

		internal void M1121(CheatConfig P_0, bool P_1)
		{
			P_0.HudVitalsBar = P_1;
		}

		internal bool M1122(CheatConfig P_0)
		{
			return P_0.HudSpotify;
		}

		internal void M1123(CheatConfig P_0, bool P_1)
		{
			P_0.HudSpotify = P_1;
		}

		internal string M1124(CheatConfig P_0)
		{
			return CornerNames[Mathf.Clamp(P_0.HudSpotifyCorner, 0, 3)];
		}

		internal void M1125(CheatConfig P_0, int P_1)
		{
			P_0.HudSpotifyCorner = (P_0.HudSpotifyCorner + P_1 + 4) % 4;
		}

		internal bool M1126(CheatConfig P_0)
		{
			return P_0.Crosshair;
		}

		internal void M1127(CheatConfig P_0, bool P_1)
		{
			P_0.Crosshair = P_1;
		}

		internal bool M1128(CheatConfig P_0)
		{
			return P_0.CrosshairDynamicSpread;
		}

		internal void M1129(CheatConfig P_0, bool P_1)
		{
			P_0.CrosshairDynamicSpread = P_1;
		}

		internal bool M1130(CheatConfig P_0)
		{
			return P_0.CrosshairHitConfirm;
		}

		internal void M1131(CheatConfig P_0, bool P_1)
		{
			P_0.CrosshairHitConfirm = P_1;
		}

		internal bool M1132(CheatConfig P_0)
		{
			return P_0.BallisticScopeHud;
		}

		internal void M1133(CheatConfig P_0, bool P_1)
		{
			P_0.BallisticScopeHud = P_1;
		}

		internal bool M1134(CheatConfig P_0)
		{
			return P_0.BallisticShowHoldoverTick;
		}

		internal void M1135(CheatConfig P_0, bool P_1)
		{
			P_0.BallisticShowHoldoverTick = P_1;
		}

		internal bool M1136(CheatConfig P_0)
		{
			return P_0.TargetHud;
		}

		internal void M1137(CheatConfig P_0, bool P_1)
		{
			P_0.TargetHud = P_1;
		}

		internal bool M1138(CheatConfig P_0)
		{
			return P_0.Radar;
		}

		internal void M1139(CheatConfig P_0, bool P_1)
		{
			P_0.Radar = P_1;
		}

		internal bool M1140(CheatConfig P_0)
		{
			return P_0.MenuNotifications;
		}

		internal void M1141(CheatConfig P_0, bool P_1)
		{
			P_0.MenuNotifications = P_1;
		}

		internal bool M1142(CheatConfig P_0)
		{
			return P_0.SkinChangerEnabled;
		}

		internal void M1143(CheatConfig P_0, bool P_1)
		{
			P_0.SkinChangerEnabled = P_1;
		}

		internal bool M1144(CheatConfig P_0)
		{
			return P_0.SkinForceStatTrak;
		}

		internal void M1145(CheatConfig P_0, bool P_1)
		{
			P_0.SkinForceStatTrak = P_1;
		}

		internal bool M1146(CheatConfig P_0)
		{
			return P_0.CompanionPet;
		}

		internal void M1147(CheatConfig P_0, bool P_1)
		{
			P_0.CompanionPet = P_1;
		}

		internal bool M1148(CheatConfig P_0)
		{
			return P_0.ParticleAura;
		}

		internal void M1149(CheatConfig P_0, bool P_1)
		{
			P_0.ParticleAura = P_1;
		}

		internal bool M1150(CheatConfig P_0)
		{
			return P_0.HitSoundEnabled;
		}

		internal void M1151(CheatConfig P_0, bool P_1)
		{
			P_0.HitSoundEnabled = P_1;
		}

		internal bool M1152(CheatConfig P_0)
		{
			return P_0.KillSoundEnabled;
		}

		internal void M1153(CheatConfig P_0, bool P_1)
		{
			P_0.KillSoundEnabled = P_1;
		}

		internal bool M1154(CheatConfig P_0)
		{
			return P_0.DissolveDeathEffect;
		}

		internal void M1155(CheatConfig P_0, bool P_1)
		{
			P_0.DissolveDeathEffect = P_1;
		}

		internal void M1156(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnOpenThemeTab?.Invoke();
		}

		internal string M1157(CheatConfig P_0)
		{
			return UiTheme.F0321[Mathf.Clamp(P_0.ThemePreset, 0, UiTheme.F0321.Length - 1)].Name;
		}

		internal void M1158(CheatConfig P_0, int P_1)
		{
			P_0.ThemePreset = (P_0.ThemePreset + P_1 + UiTheme.F0321.Length) % UiTheme.F0321.Length;
			UiTheme.ApplyTheme(P_0);
		}

		internal string M1159(CheatConfig P_0)
		{
			return UiTheme.F0322[Mathf.Clamp(P_0.AccentIndex, 0, UiTheme.F0322.Length - 1)].Name;
		}

		internal void M1160(CheatConfig P_0, int P_1)
		{
			P_0.UseCustomAccent = false;
			P_0.AccentIndex = (P_0.AccentIndex + P_1 + UiTheme.F0322.Length) % UiTheme.F0322.Length;
			UiTheme.ApplyTheme(P_0);
		}

		internal bool M1161(CheatConfig P_0)
		{
			return P_0.MenuBlur;
		}

		internal void M1162(CheatConfig P_0, bool P_1)
		{
			P_0.MenuBlur = P_1;
		}

		internal float M1163(CheatConfig P_0)
		{
			return P_0.MenuOpacity;
		}

		internal void M1164(CheatConfig P_0, float P_1)
		{
			P_0.MenuOpacity = P_1;
			UiTheme.ApplyTheme(P_0);
		}

		internal bool M1165(CheatConfig P_0)
		{
			return P_0.ShowBrandBackdrop;
		}

		internal void M1166(CheatConfig P_0, bool P_1)
		{
			P_0.ShowBrandBackdrop = P_1;
		}

		internal void M1167(CheatConfig P_0, T0085 P_1)
		{
			P_0.MenuStyle = 0;
			P_1.OnOpenThemeTab?.Invoke();
		}

		internal bool M1168(CheatConfig P_0)
		{
			return P_0.AlwaysStartFeaturesOff;
		}

		internal void M1169(CheatConfig P_0, bool P_1)
		{
			P_0.AlwaysStartFeaturesOff = P_1;
		}

		internal bool M1170(CheatConfig P_0)
		{
			return P_0.AutoProfileSwitch;
		}

		internal void M1171(CheatConfig P_0, bool P_1)
		{
			P_0.AutoProfileSwitch = P_1;
		}

		internal bool M1172(CheatConfig P_0)
		{
			return P_0.StreamSafeMode;
		}

		internal void M1173(CheatConfig P_0, bool P_1)
		{
			P_0.StreamSafeMode = P_1;
		}

		internal string M1174(CheatConfig P_0)
		{
			if (P_0.StreamProofMode != 0)
			{
				return "Local Hide";
			}
			return "WDA Overlay";
		}

		internal void M1175(CheatConfig P_0, int P_1)
		{
			P_0.StreamProofMode = 1 - P_0.StreamProofMode;
		}

		internal bool M1176(CheatConfig P_0)
		{
			return P_0.StreamHide3dFx;
		}

		internal void M1177(CheatConfig P_0, bool P_1)
		{
			P_0.StreamHide3dFx = P_1;
		}

		internal bool M1178(CheatConfig P_0)
		{
			return P_0.StreamScreenshotGuard;
		}

		internal void M1179(CheatConfig P_0, bool P_1)
		{
			P_0.StreamScreenshotGuard = P_1;
		}

		internal bool M1180(CheatConfig P_0)
		{
			return P_0.AntiSpyEnabled;
		}

		internal void M1181(CheatConfig P_0, bool P_1)
		{
			P_0.AntiSpyEnabled = P_1;
		}

		internal string M1182(CheatConfig P_0)
		{
			return AntiSpySystem.SpyModes[Mathf.Clamp(P_0.AntiSpyMode, 0, 3)];
		}

		internal void M1183(CheatConfig P_0, int P_1)
		{
			P_0.AntiSpyMode = (P_0.AntiSpyMode + P_1 + 4) % 4;
		}

		internal bool M1184(CheatConfig P_0)
		{
			return P_0.AntiSpyHideVisualMods;
		}

		internal void M1185(CheatConfig P_0, bool P_1)
		{
			P_0.AntiSpyHideVisualMods = P_1;
		}

		internal bool M1186(CheatConfig P_0)
		{
			return P_0.AntiSpyBlockBrowserRequests;
		}

		internal void M1187(CheatConfig P_0, bool P_1)
		{
			P_0.AntiSpyBlockBrowserRequests = P_1;
		}

		internal bool M1188(CheatConfig P_0)
		{
			return P_0.AntiSpyAdminWatcher;
		}

		internal void M1189(CheatConfig P_0, bool P_1)
		{
			P_0.AntiSpyAdminWatcher = P_1;
		}

		internal bool M1190(CheatConfig P_0)
		{
			return P_0.AntiSpyHudBadge;
		}

		internal void M1191(CheatConfig P_0, bool P_1)
		{
			P_0.AntiSpyHudBadge = P_1;
		}

		internal void M1192(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnTestAntiSpy?.Invoke();
		}

		internal void M1193(CheatConfig P_0, T0085 P_1)
		{
			P_1.OnCaptureAntiSpyCache?.Invoke();
		}

		internal bool M1194(CheatConfig P_0)
		{
			return P_0.CleanScreenMode;
		}

		internal void M1195(CheatConfig P_0, bool P_1)
		{
			P_0.CleanScreenMode = P_1;
		}

		internal void M1196(CheatConfig P_0, T0085 P_1)
		{
			if (P_1.OnDisableAllMods != null)
			{
				P_1.OnDisableAllMods();
			}
			else
			{
				P_0.DisableAllFeatures();
			}
		}

		internal int M1197(T0086 P_0, T0086 P_1)
		{
			return P_0.F0793.CompareTo(P_1.F0793);
		}
	}

	[CompilerGenerated]
	private sealed class T0091
	{
		public int F0822;

		public FeatureCardCatalog F0823;

		internal string M1198(CheatConfig P_0)
		{
			return ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[2], 0, F0822 - 1)];
		}

		internal void M1199(CheatConfig P_0, int P_1)
		{
			P_0.ChamsMode[2] = (P_0.ChamsMode[2] + P_1 + F0822) % F0822;
		}

		internal string M1200(CheatConfig P_0)
		{
			return ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[1], 0, F0822 - 1)];
		}

		internal void M1201(CheatConfig P_0, int P_1)
		{
			P_0.ChamsMode[1] = (P_0.ChamsMode[1] + P_1 + F0822) % F0822;
		}

		internal string M1202(CheatConfig P_0)
		{
			return ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[7], 0, F0822 - 1)];
		}

		internal void M1203(CheatConfig P_0, int P_1)
		{
			P_0.ChamsMode[7] = (P_0.ChamsMode[7] + P_1 + F0822) % F0822;
		}

		internal string M1204(CheatConfig P_0)
		{
			return ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[0], 0, F0822 - 1)];
		}

		internal void M1205(CheatConfig P_0, int P_1)
		{
			P_0.ChamsMode[0] = (P_0.ChamsMode[0] + P_1 + F0822) % F0822;
		}

		internal string M1206(CheatConfig P_0)
		{
			return ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[3], 0, F0822 - 1)];
		}

		internal void M1207(CheatConfig P_0, int P_1)
		{
			P_0.ChamsMode[3] = (P_0.ChamsMode[3] + P_1 + F0822) % F0822;
		}

		internal void M1208(CheatConfig P_0, T0085 P_1)
		{
			F0823.RebuildLayout((F0823.layoutWidth > 0) ? F0823.layoutWidth : Screen.width, (F0823.layoutHeight > 0) ? F0823.layoutHeight : Screen.height);
		}
	}

	private static readonly string[] CategoryNames = new string[8] { "Combat", "Visuals", "Chams", "World", "Remover", "Player", "HUD", "Settings" };

	private static readonly string[] ChamsModeNames = new string[30]
	{
		"XQZ", "Metal", "Matte", "Glass", "Neon", "Chroma", "Skin", "Skin+XQZ", "Ghost", "Skin+FX",
		"FLIR", "Holo", "Lava", "Matrix", "Pearl", "Glitch", "Ice", "Galaxy", "Toon", "Damascus",
		"DarkMtr", "Carbon", "Void", "BloodMoon", "Jade", "CyberHex", "Bismuth", "Lightning", "Sakura", "Solar"
	};

	private static readonly string[] ChamsTintNames = new string[3] { "Smart Tint", "Full Chams", "Original" };

	private static readonly string[] EspStyleNames = new string[4] { "Card", "Minimal", "Tactical", "Compact" };

	private static readonly string[] BoxStyleNames = new string[6] { "Full", "Corners", "Brackets", "HUD", "3D Wire", "Rounded" };

	private static readonly string[] EspEffectNames = new string[7] { "Sakura", "Lightning", "Cyber", "Ember", "Frost", "Void", "Chroma" };

	private static readonly string[] AspectRatioNames = new string[7] { "Native", "4:3", "5:4", "16:10", "16:9", "21:9", "Custom" };

	private static readonly string[] CornerNames = new string[4] { "Top-Left", "Top-Right", "Bot-Left", "Bot-Right" };

	private readonly List<T0086> cards = new List<T0086>(8);

	private bool F0777;

	private int layoutWidth;

	private int layoutHeight;

	private int F0780 = -1;

	private Vector2 F0781;

	private string F0782;

	private string search = "";

	private T0086 AddCard(string P_0, string P_1, Color P_2)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		T0086 t = new T0086
		{
			F0784 = P_0,
			F0785 = P_1,
			F0786 = P_2,
			F0793 = cards.Count
		};
		cards.Add(t);
		return t;
	}

	private static T0087 AddToggleFeature(T0086 P_0, string P_1, string P_2, Func<CheatConfig, bool> P_3, Action<CheatConfig, bool> P_4)
	{
		T0087 t = new T0087
		{
			F0795 = P_1,
			F0796 = P_2,
			F0797 = P_3,
			F0798 = P_4
		};
		P_0.F0794.Add(t);
		return t;
	}

	private static T0087 AddSingleplayerToggle(T0086 P_0, string P_1, string P_2, Func<CheatConfig, bool> P_3, Action<CheatConfig, bool> P_4)
	{
		T0087 t = new T0087
		{
			F0795 = P_1,
			F0796 = P_2,
			F0797 = P_3,
			F0798 = P_4,
			F0800 = true
		};
		P_0.F0794.Add(t);
		return t;
	}

	private static T0087 AddButtonFeature(T0086 P_0, string P_1, string P_2, Action<CheatConfig, T0085> P_3)
	{
		T0087 t = new T0087
		{
			F0795 = P_1,
			F0796 = P_2,
			F0799 = P_3
		};
		P_0.F0794.Add(t);
		return t;
	}

	private static void AddSubToggle(T0087 P_0, string P_1, string P_2, Func<CheatConfig, bool> P_3, Action<CheatConfig, bool> P_4)
	{
		P_0.F0804.Add(new T0089
		{
			F0809 = P_1,
			F0810 = P_2,
			F0811 = T0088.F0805,
			F0812 = P_3,
			F0813 = P_4
		});
	}

	private static void AddSlider(T0087 P_0, string P_1, string P_2, float P_3, float P_4, string P_5, Func<CheatConfig, float> P_6, Action<CheatConfig, float> P_7)
	{
		P_0.F0804.Add(new T0089
		{
			F0809 = P_1,
			F0810 = P_2,
			F0811 = T0088.F0806,
			F0816 = P_3,
			F0817 = P_4,
			F0818 = P_5,
			F0814 = P_6,
			F0815 = P_7
		});
	}

	private static void AddDropdown(T0087 P_0, string P_1, string P_2, Func<CheatConfig, string> P_3, Action<CheatConfig, int> P_4)
	{
		P_0.F0804.Add(new T0089
		{
			F0809 = P_1,
			F0810 = P_2,
			F0811 = T0088.F0807,
			F0819 = P_3,
			F0820 = P_4
		});
	}

	private static void AddAction(T0087 P_0, string P_1, string P_2, Action<CheatConfig, T0085> P_3)
	{
		P_0.F0804.Add(new T0089
		{
			F0809 = P_1,
			F0810 = P_2,
			F0811 = T0088.F0808,
			F0821 = P_3
		});
	}

	private void BuildCatalog()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2297: Unknown result type (might be due to invalid IL or missing references)
		//IL_229c: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_3917: Unknown result type (might be due to invalid IL or missing references)
		//IL_391c: Unknown result type (might be due to invalid IL or missing references)
		//IL_409a: Unknown result type (might be due to invalid IL or missing references)
		//IL_409f: Unknown result type (might be due to invalid IL or missing references)
		if (cards.Count > 0)
		{
			return;
		}
		T0086 t = AddCard(CategoryNames[0], "aim", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		T0087 t2 = AddToggleFeature(t, "cg_silent", "Silent Aim", (CheatConfig P_0) => P_0.SilentAim, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAim = P_1;
		});
		AddSubToggle(t2, "cg_sp", "Players", (CheatConfig P_0) => P_0.SilentAimPlayers, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimPlayers = P_1;
		});
		AddSubToggle(t2, "cg_sz", "Zombies", (CheatConfig P_0) => P_0.SilentAimZombies, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimZombies = P_1;
		});
		AddSubToggle(t2, "cg_sm", "Prioritize Mega", (CheatConfig P_0) => P_0.SilentAimPrioritizeMega, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimPrioritizeMega = P_1;
		});
		AddSubToggle(t2, "cg_sa", "Animals", (CheatConfig P_0) => P_0.SilentAimAnimals, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimAnimals = P_1;
		});
		AddSubToggle(t2, "cg_slos", "Visible Only", (CheatConfig P_0) => P_0.SilentAimVisibleOnly, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimVisibleOnly = P_1;
		});
		AddSubToggle(t2, "cg_sauto", "Auto Fire", (CheatConfig P_0) => P_0.SilentAimAutoShoot, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SilentAimAutoShoot = P_1;
		});
		AddSlider(t2, "cg_sfov", "FOV", 25f, 450f, "0 px", (CheatConfig P_0) => P_0.SilentAimFov, (CheatConfig P_0, float P_1) =>
		{
			P_0.SilentAimFov = P_1;
		});
		AddSlider(t2, "cg_shs", "Headshot", 0f, 100f, "0'%'", (CheatConfig P_0) => P_0.SilentAimHeadshotRate, (CheatConfig P_0, float P_1) =>
		{
			P_0.SilentAimHeadshotRate = P_1;
		});
		T0087 t3 = AddToggleFeature(t, "cg_aassist", "Aim Assist", (CheatConfig P_0) => P_0.AimAssist, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AimAssist = P_1;
		});
		AddSlider(t3, "cg_aafov", "FOV", 20f, 300f, "0 px", (CheatConfig P_0) => P_0.AimAssistFov, (CheatConfig P_0, float P_1) =>
		{
			P_0.AimAssistFov = P_1;
		});
		AddSlider(t3, "cg_aasm", "Smooth", 1.5f, 18f, "0.0", (CheatConfig P_0) => P_0.AimAssistSmoothing, (CheatConfig P_0, float P_1) =>
		{
			P_0.AimAssistSmoothing = P_1;
		});
		T0087 t4 = AddToggleFeature(t, "cg_trig", "Triggerbot", (CheatConfig P_0) => P_0.Triggerbot, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Triggerbot = P_1;
		});
		AddSubToggle(t4, "cg_trighs", "Head Only", (CheatConfig P_0) => P_0.TriggerbotHeadOnly, (CheatConfig P_0, bool P_1) =>
		{
			P_0.TriggerbotHeadOnly = P_1;
		});
		AddSlider(t4, "cg_trigd", "Delay", 0f, 250f, "0 ms", (CheatConfig P_0) => P_0.TriggerbotDelayMs, (CheatConfig P_0, float P_1) =>
		{
			P_0.TriggerbotDelayMs = P_1;
		});
		AddSlider(AddToggleFeature(t, "cg_hitbox", "Hitbox Expander", (CheatConfig P_0) => P_0.HitboxExpander, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HitboxExpander = P_1;
		}), "cg_hbscl", "Head Scale", 1f, 4f, "0.00x", (CheatConfig P_0) => P_0.HitboxScale, (CheatConfig P_0, float P_1) =>
		{
			P_0.HitboxScale = P_1;
		});
		T0087 t5 = AddToggleFeature(t, "cg_cscale", "Character Size", (CheatConfig P_0) => P_0.CharacterScaleEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CharacterScaleEnabled = P_1;
		});
		AddSlider(t5, "cg_cscl", "Body Scale", 0.5f, 2.5f, "0.00x", (CheatConfig P_0) => P_0.CharacterScale, (CheatConfig P_0, float P_1) =>
		{
			P_0.CharacterScale = P_1;
		});
		AddSubToggle(t5, "cg_csp", "Players", (CheatConfig P_0) => P_0.CharacterScalePlayers, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CharacterScalePlayers = P_1;
		});
		AddSubToggle(t5, "cg_csz", "Zombies", (CheatConfig P_0) => P_0.CharacterScaleZombies, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CharacterScaleZombies = P_1;
		});
		AddSubToggle(t5, "cg_csa", "Animals", (CheatConfig P_0) => P_0.CharacterScaleAnimals, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CharacterScaleAnimals = P_1;
		});
		AddSingleplayerToggle(t, "cg_ammo", "Infinite Ammo", (CheatConfig P_0) => P_0.InfiniteAmmo, (CheatConfig P_0, bool P_1) =>
		{
			P_0.InfiniteAmmo = P_1;
		});
		AddSlider(AddToggleFeature(t, "cg_recoil", "Recoil Control", (CheatConfig P_0) => P_0.NoRecoil, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NoRecoil = P_1;
		}), "cg_rcspct", "RCS %", 0f, 100f, "0'%'", (CheatConfig P_0) => P_0.RecoilControlPercent, (CheatConfig P_0, float P_1) =>
		{
			P_0.RecoilControlPercent = P_1;
		});
		AddToggleFeature(t, "cg_spread", "No Spread", (CheatConfig P_0) => P_0.NoSpread, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NoSpread = P_1;
		});
		AddToggleFeature(t, "cg_sway", "No Sway", (CheatConfig P_0) => P_0.NoSway, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NoSway = P_1;
		});
		AddToggleFeature(t, "cg_flinch", "No Flinch", (CheatConfig P_0) => P_0.NoFlinch, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NoFlinch = P_1;
		});
		AddSlider(AddSingleplayerToggle(t, "cg_rapid", "Rapid Fire", (CheatConfig P_0) => P_0.RapidFire, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RapidFire = P_1;
		}), "cg_rof", "Rate", 1.2f, 6f, "0.0x", (CheatConfig P_0) => P_0.FireRateMultiplier, (CheatConfig P_0, float P_1) =>
		{
			P_0.FireRateMultiplier = P_1;
		});
		AddSingleplayerToggle(t, "cg_reload", "Instant Reload", (CheatConfig P_0) => P_0.InstantReload, (CheatConfig P_0, bool P_1) =>
		{
			P_0.InstantReload = P_1;
		});
		AddSingleplayerToggle(t, "cg_qswitch", "Quick Switch", (CheatConfig P_0) => P_0.InstantEquip, (CheatConfig P_0, bool P_1) =>
		{
			P_0.InstantEquip = P_1;
		});
		AddSingleplayerToggle(t, "cg_wbang", "Wallbang", (CheatConfig P_0) => P_0.Wallbang, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Wallbang = P_1;
		});
		T0087 t6 = AddSingleplayerToggle(t, "cg_mrch", "Melee Reach", (CheatConfig P_0) => P_0.MeleeReach, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MeleeReach = P_1;
		});
		AddSlider(t6, "cg_mrchm", "Reach", 2.5f, 14f, "0.0m", (CheatConfig P_0) => P_0.MeleeReachMeters, (CheatConfig P_0, float P_1) =>
		{
			P_0.MeleeReachMeters = P_1;
		});
		AddSubToggle(t6, "cg_mfst", "Fast Swing", (CheatConfig P_0) => P_0.FastMelee, (CheatConfig P_0, bool P_1) =>
		{
			P_0.FastMelee = P_1;
		});
		AddSingleplayerToggle(t, "cg_maura", "Melee Aura", (CheatConfig P_0) => P_0.MeleeAura, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MeleeAura = P_1;
		});
		AddToggleFeature(t, "cg_tracers", "Bullet Tracers", (CheatConfig P_0) => P_0.BulletTracers, (CheatConfig P_0, bool P_1) =>
		{
			P_0.BulletTracers = P_1;
		});
		AddSingleplayerToggle(t, "cg_exp", "Explosive Rounds", (CheatConfig P_0) => P_0.ExplosiveBullets, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ExplosiveBullets = P_1;
		});
		AddSingleplayerToggle(t, "cg_1hit", "One-Hit PvE", (CheatConfig P_0) => P_0.OneHitKillPvE, (CheatConfig P_0, bool P_1) =>
		{
			P_0.OneHitKillPvE = P_1;
		});
		AddToggleFeature(t, "cg_charm", "Weapon Charm", (CheatConfig P_0) => P_0.WeaponCharm, (CheatConfig P_0, bool P_1) =>
		{
			P_0.WeaponCharm = P_1;
		});
		AddToggleFeature(t, "cg_stat", "StatTrak", (CheatConfig P_0) => P_0.StatTrakEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.StatTrakEnabled = P_1;
		});
		T0086 t7 = AddCard(CategoryNames[1], "eye", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		T0087 t8 = AddToggleFeature(t7, "cg_pesp", "Player ESP", (CheatConfig P_0) => P_0.PlayerEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PlayerEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddDropdown(t8, "cg_pstyle", "ESP Style", (CheatConfig P_0) => EspStyleNames[Mathf.Clamp(P_0.EspStyle, 0, EspStyleNames.Length - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.EspStyle = (P_0.EspStyle + P_1 + EspStyleNames.Length) % EspStyleNames.Length;
		});
		AddDropdown(t8, "cg_pbstyle", "Box Style", (CheatConfig P_0) => BoxStyleNames[Mathf.Clamp(P_0.BoxStyle, 0, BoxStyleNames.Length - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.BoxStyle = (P_0.BoxStyle + P_1 + BoxStyleNames.Length) % BoxStyleNames.Length;
		});
		AddSubToggle(t8, "cg_pbox", "Box", (CheatConfig P_0) => P_0.PlayerBox, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PlayerBox = P_1;
		});
		AddSubToggle(t8, "cg_pskel", "Skeleton", (CheatConfig P_0) => P_0.PlayerSkeleton, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PlayerSkeleton = P_1;
		});
		AddSubToggle(t8, "cg_psnap", "Snaplines", (CheatConfig P_0) => P_0.PlayerSnapline, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PlayerSnapline = P_1;
		});
		AddSlider(t8, "cg_pdist", "Distance", 20f, 1000f, "0m", (CheatConfig P_0) => P_0.PlayerMaxDistance, (CheatConfig P_0, float P_1) =>
		{
			P_0.PlayerMaxDistance = P_1;
		});
		T0087 t9 = AddToggleFeature(t7, "cg_nesp", "NPC ESP", (CheatConfig P_0) => P_0.NpcEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NpcEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddSubToggle(t9, "cg_nbox", "Box", (CheatConfig P_0) => P_0.NpcBox, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NpcBox = P_1;
		});
		AddSubToggle(t9, "cg_nskel", "Skeleton", (CheatConfig P_0) => P_0.NpcSkeleton, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NpcSkeleton = P_1;
		});
		AddSubToggle(t9, "cg_nsnap", "Snaplines", (CheatConfig P_0) => P_0.NpcSnapline, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NpcSnapline = P_1;
		});
		AddSlider(t9, "cg_ndist", "Distance", 20f, 1000f, "0m", (CheatConfig P_0) => P_0.NpcMaxDistance, (CheatConfig P_0, float P_1) =>
		{
			P_0.NpcMaxDistance = P_1;
		});
		T0087 t10 = AddToggleFeature(t7, "cg_zesp", "Zombie ESP", (CheatConfig P_0) => P_0.ZombieEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ZombieEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddSubToggle(t10, "cg_zbox", "Box", (CheatConfig P_0) => P_0.ZombieBox, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ZombieBox = P_1;
		});
		AddSubToggle(t10, "cg_zskel", "Skeleton", (CheatConfig P_0) => P_0.ZombieSkeleton, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ZombieSkeleton = P_1;
		});
		AddSubToggle(t10, "cg_zspec", "Special Only", (CheatConfig P_0) => P_0.ZombieOnlySpecial, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ZombieOnlySpecial = P_1;
		});
		AddSlider(t10, "cg_zdist", "Distance", 20f, 600f, "0m", (CheatConfig P_0) => P_0.ZombieMaxDistance, (CheatConfig P_0, float P_1) =>
		{
			P_0.ZombieMaxDistance = P_1;
		});
		AddToggleFeature(t7, "cg_bed", "Bed ESP", (CheatConfig P_0) => P_0.BedEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.BedEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_flag", "Claim Flag ESP", (CheatConfig P_0) => P_0.FlagEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.FlagEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_stor", "Storage ESP", (CheatConfig P_0) => P_0.StorageEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.StorageEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_sent", "Sentry ESP", (CheatConfig P_0) => P_0.SentryEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SentryEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_veh", "Vehicle ESP", (CheatConfig P_0) => P_0.VehicleEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.VehicleEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_item", "Item ESP", (CheatConfig P_0) => P_0.ItemEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ItemEsp = P_1;
			P_0.SyncEspMaster();
		});
		T0087 t11 = AddToggleFeature(t7, "cg_wloot", "Wall-Grab Loot", (CheatConfig P_0) => P_0.ThroughWallLoot, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallLoot = P_1;
		});
		AddSubToggle(t11, "cg_wlmag", "Auto Magnet", (CheatConfig P_0) => P_0.ThroughWallLootAutoMagnet, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallLootAutoMagnet = P_1;
		});
		AddSubToggle(t11, "cg_wlhl", "Highlight", (CheatConfig P_0) => P_0.ThroughWallLootHighlight, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallLootHighlight = P_1;
		});
		AddSlider(t11, "cg_wlrng", "Reach", 3f, 20f, "0.0m", (CheatConfig P_0) => P_0.ThroughWallLootRange, (CheatConfig P_0, float P_1) =>
		{
			P_0.ThroughWallLootRange = P_1;
		});
		T0087 t12 = AddToggleFeature(t7, "cg_wbed", "Wall Bed Claim", (CheatConfig P_0) => P_0.ThroughWallBedClaim, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallBedClaim = P_1;
		});
		AddSubToggle(t12, "cg_wbi_ac", "AC Shield", (CheatConfig P_0) => P_0.ThroughWallInteractAcSafe, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallInteractAcSafe = P_1;
		});
		AddSubToggle(t12, "cg_wbi_uncl", "Unclaim Own", (CheatConfig P_0) => P_0.ThroughWallBedAllowUnclaimOwn, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallBedAllowUnclaimOwn = P_1;
		});
		AddSubToggle(t12, "cg_wbi_auto", "Auto Claim", (CheatConfig P_0) => P_0.ThroughWallBedAutoClaim, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallBedAutoClaim = P_1;
		});
		T0087 t13 = AddToggleFeature(t7, "cg_wstor", "Wall Storage Open", (CheatConfig P_0) => P_0.ThroughWallStorageOpen, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallStorageOpen = P_1;
		});
		AddSubToggle(t13, "cg_wsi_satt", "Try Struct Walls", (CheatConfig P_0) => P_0.ThroughWallStorageAllowStructAttempt, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallStorageAllowStructAttempt = P_1;
		});
		AddSubToggle(t13, "cg_wsi_peek", "Hold Auto-Peek", (CheatConfig P_0) => P_0.ThroughWallStorageHoldAutoPeek, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallStorageHoldAutoPeek = P_1;
		});
		AddSubToggle(t13, "cg_wsi_lcap", "Strict <=5.5m", (CheatConfig P_0) => P_0.ThroughWallInteractLegitReachCap, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallInteractLegitReachCap = P_1;
		});
		AddSubToggle(t13, "cg_wsi_hl", "Peek HUD", (CheatConfig P_0) => P_0.ThroughWallInteractHighlight, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ThroughWallInteractHighlight = P_1;
		});
		AddSlider(t13, "cg_wsi_rng", "Reach", 3f, 20f, "0.0m", (CheatConfig P_0) => P_0.ThroughWallInteractRange, (CheatConfig P_0, float P_1) =>
		{
			P_0.ThroughWallInteractRange = P_1;
		});
		AddToggleFeature(t7, "cg_anim", "Animal ESP", (CheatConfig P_0) => P_0.AnimalEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AnimalEsp = P_1;
			P_0.SyncEspMaster();
		});
		T0087 t14 = AddToggleFeature(t7, "cg_snd", "Sound Rings", (CheatConfig P_0) => P_0.SoundEsp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SoundEsp = P_1;
			P_0.SyncEspMaster();
		});
		AddSubToggle(t14, "cg_sndrad", "On Radar", (CheatConfig P_0) => P_0.SoundEspOnRadar, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SoundEspOnRadar = P_1;
		});
		AddSubToggle(t14, "cg_sndg", "Gunshots", (CheatConfig P_0) => P_0.SoundEspShowGunshots, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SoundEspShowGunshots = P_1;
		});
		AddSubToggle(t14, "cg_sndarr", "Dir Arrows", (CheatConfig P_0) => P_0.SoundEspDirectionArrows, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SoundEspDirectionArrows = P_1;
		});
		AddToggleFeature(t7, "cg_zcone", "Vision Cones", (CheatConfig P_0) => P_0.ZombieVisionCone || P_0.PlayerVisionCone, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ZombieVisionCone = P_1;
			P_0.PlayerVisionCone = P_1;
			P_0.SyncEspMaster();
		});
		AddToggleFeature(t7, "cg_fov", "Threat Arrows", (CheatConfig P_0) => P_0.OutOfFovArrows, (CheatConfig P_0, bool P_1) =>
		{
			P_0.OutOfFovArrows = P_1;
		});
		AddToggleFeature(t7, "cg_pip", "PiP Scope", (CheatConfig P_0) => P_0.SniperPipScope, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SniperPipScope = P_1;
		});
		int F0822 = ChamsModeNames.Length;
		T0086 t15 = AddCard(CategoryNames[2], "layers", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		T0087 t16 = AddToggleFeature(t15, "cg_cgun", "Weapon Chams", (CheatConfig P_0) => P_0.ChamsEnabled[2], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[2] = P_1;
			P_0.SyncChamsMaster();
		});
		AddDropdown(t16, "cg_cgm", "Mode", (CheatConfig P_0) => ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[2], 0, F0822 - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsMode[2] = (P_0.ChamsMode[2] + P_1 + F0822) % F0822;
		});
		AddSubToggle(t16, "cg_cgopt", "Skip Optics", (CheatConfig P_0) => P_0.GunChamsSkipOptics, (CheatConfig P_0, bool P_1) =>
		{
			P_0.GunChamsSkipOptics = P_1;
		});
		AddSubToggle(t16, "cg_cgshn", "Satin Sheen", (CheatConfig P_0) => P_0.ChamsSkinSheen, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsSkinSheen = P_1;
		});
		AddSlider(t16, "cg_cgbr", "Brightness", 0.4f, 1.8f, "0.00", (CheatConfig P_0) => P_0.ChamsBrightness[2], (CheatConfig P_0, float P_1) =>
		{
			P_0.ChamsBrightness[2] = P_1;
		});
		AddDropdown(t16, "cg_cgdir", "Flow Dir", (CheatConfig P_0) => ChamsRenderer.F0681[ChamsRenderer.M0638(P_0.ChamsUvAngle)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsUvAngle = Mathf.Repeat(Mathf.Round(P_0.ChamsUvAngle / 90f) * 90f + (float)P_1 * 90f, 360f);
		});
		AddSlider(t16, "cg_cgang", "UV Angle", 0f, 360f, "0 deg", (CheatConfig P_0) => P_0.ChamsUvAngle, (CheatConfig P_0, float P_1) =>
		{
			P_0.ChamsUvAngle = P_1;
		});
		AddDropdown(AddToggleFeature(t15, "cg_chnd", "Hand Chams", (CheatConfig P_0) => P_0.ChamsEnabled[1], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[1] = P_1;
			P_0.SyncChamsMaster();
		}), "cg_chm", "Mode", (CheatConfig P_0) => ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[1], 0, F0822 - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsMode[1] = (P_0.ChamsMode[1] + P_1 + F0822) % F0822;
		});
		T0087 t17 = AddToggleFeature(t15, "cg_cp", "Player Chams", (CheatConfig P_0) => P_0.ChamsEnabled[7], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[7] = P_1;
			P_0.SyncChamsMaster();
		});
		AddSubToggle(t17, "cg_cptop", "Always On Top", (CheatConfig P_0) => P_0.PlayerChamsAlwaysOnTop, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PlayerChamsAlwaysOnTop = P_1;
		});
		AddDropdown(t17, "cg_cpm", "Mode", (CheatConfig P_0) => ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[7], 0, F0822 - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsMode[7] = (P_0.ChamsMode[7] + P_1 + F0822) % F0822;
		});
		AddDropdown(t17, "cg_cph", "Hair", (CheatConfig P_0) => ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		});
		T0087 t18 = AddToggleFeature(t15, "cg_cz", "Zombie Chams", (CheatConfig P_0) => P_0.ChamsEnabled[0], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[0] = P_1;
			P_0.SyncChamsMaster();
		});
		AddDropdown(t18, "cg_czm", "Mode", (CheatConfig P_0) => ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[0], 0, F0822 - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsMode[0] = (P_0.ChamsMode[0] + P_1 + F0822) % F0822;
		});
		AddDropdown(t18, "cg_czh", "Hair", (CheatConfig P_0) => ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		});
		T0087 t19 = AddToggleFeature(t15, "cg_cchr", "Character Chams", (CheatConfig P_0) => P_0.ChamsEnabled[3], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[3] = P_1;
			P_0.SyncChamsMaster();
		});
		AddDropdown(t19, "cg_cchrm", "Mode", (CheatConfig P_0) => ChamsModeNames[Mathf.Clamp(P_0.ChamsMode[3], 0, F0822 - 1)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsMode[3] = (P_0.ChamsMode[3] + P_1 + F0822) % F0822;
		});
		AddDropdown(t19, "cg_cchrh", "Hair", (CheatConfig P_0) => ChamsTintNames[Mathf.Clamp(P_0.ChamsHairMode, 0, 2)], (CheatConfig P_0, int P_1) =>
		{
			P_0.ChamsHairMode = (P_0.ChamsHairMode + P_1 + 3) % 3;
		});
		AddToggleFeature(t15, "cg_cveh", "Vehicle Chams", (CheatConfig P_0) => P_0.ChamsEnabled[5], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[5] = P_1;
			P_0.SyncChamsMaster();
		});
		AddToggleFeature(t15, "cg_cloot", "Item Chams", (CheatConfig P_0) => P_0.ChamsEnabled[6], (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsEnabled[6] = P_1;
			P_0.SyncChamsMaster();
		});
		AddToggleFeature(t15, "cg_ckglow", "Kill Glow", (CheatConfig P_0) => P_0.ChamsReactiveKillGlow, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ChamsReactiveKillGlow = P_1;
			P_0.SyncChamsMaster();
		});
		AddToggleFeature(t15, "cg_ctoon", "Toon Outline", (CheatConfig P_0) => P_0.CelToonGlobalOutline, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CelToonGlobalOutline = P_1;
			P_0.SyncChamsMaster();
		});
		T0086 t20 = AddCard(CategoryNames[3], "globe", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		T0087 t21 = AddToggleFeature(t20, "cg_sky", "Custom Skybox", (CheatConfig P_0) => P_0.CustomSkybox, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CustomSkybox = P_1;
			if (P_1)
			{
				P_0.PanoramaSkybox = false;
			}
			else
			{
				P_0.CustomGradSky = false;
			}
		});
		AddSubToggle(t21, "cg_skysync", "Sync Fog", (CheatConfig P_0) => P_0.SkyboxSyncAtmosphere, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SkyboxSyncAtmosphere = P_1;
		});
		AddSlider(t21, "cg_skyexp", "Exposure", 0.25f, 2.8f, "0.00x", (CheatConfig P_0) => P_0.SkyboxExposure, (CheatConfig P_0, float P_1) =>
		{
			P_0.SkyboxExposure = P_1;
		});
		AddToggleFeature(t20, "cg_pano", "Panorama Sky", (CheatConfig P_0) => P_0.PanoramaSkybox, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PanoramaSkybox = P_1;
			if (P_1)
			{
				P_0.CustomSkybox = false;
				P_0.CustomGradSky = false;
			}
		});
		AddToggleFeature(t20, "cg_gradsky", "Gradient Sky", (CheatConfig P_0) => P_0.CustomGradSky, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CustomGradSky = P_1;
			if (P_1)
			{
				P_0.CustomSkybox = true;
				P_0.PanoramaSkybox = false;
			}
		});
		T0087 t22 = AddToggleFeature(t20, "cg_wcol", "World Colors", (CheatConfig P_0) => P_0.WorldColorizerEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.WorldColorizerEnabled = P_1;
			if (P_1 && !P_0.AnyWorldColorEnabled() && P_0.WorldColEnabled != null)
			{
				for (int i = 0; i < P_0.WorldColEnabled.Length; i++)
				{
					P_0.WorldColEnabled[i] = true;
				}
			}
			else if (!P_1 && P_0.WorldColEnabled != null)
			{
				for (int j = 0; j < P_0.WorldColEnabled.Length; j++)
				{
					P_0.WorldColEnabled[j] = false;
				}
			}
		});
		AddAction(t22, "cg_wcol_sak", "Sakura", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnAutoPresetWorldPalette?.Invoke(0);
		});
		AddAction(t22, "cg_wcol_aut", "Autumn", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnAutoPresetWorldPalette?.Invoke(4);
		});
		AddAction(t22, "cg_wcol_rst", "Reset Colors", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnResetAllColors?.Invoke();
		});
		AddToggleFeature(t20, "cg_waterc", "Water Tint", (CheatConfig P_0) => P_0.WaterColorOverride, (CheatConfig P_0, bool P_1) =>
		{
			P_0.WaterColorOverride = P_1;
		});
		AddToggleFeature(t20, "cg_fb", "Fullbright", (CheatConfig P_0) => P_0.Fullbright, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Fullbright = P_1;
		});
		T0087 t23 = AddToggleFeature(t20, "cg_tfx", "Tree & Leaf FX", (CheatConfig P_0) => P_0.TreeFxEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.TreeFxEnabled = P_1;
		});
		AddDropdown(t23, "cg_tfxm", "Style", (CheatConfig P_0) => EspEffectNames[Mathf.Clamp(P_0.TreeFxMode, 0, 6)], (CheatConfig P_0, int P_1) =>
		{
			P_0.TreeFxMode = (P_0.TreeFxMode + P_1 + 7) % 7;
		});
		AddSubToggle(t23, "cg_tfxt", "Leaf Tint", (CheatConfig P_0) => P_0.TreeFxLeafTint, (CheatConfig P_0, bool P_1) =>
		{
			P_0.TreeFxLeafTint = P_1;
		});
		AddSubToggle(t23, "cg_tfxa", "Energy Veins", (CheatConfig P_0) => P_0.TreeFxBranchArcs, (CheatConfig P_0, bool P_1) =>
		{
			P_0.TreeFxBranchArcs = P_1;
		});
		AddToggleFeature(t20, "cg_weath", "Weather FX", (CheatConfig P_0) => P_0.CustomPrecipitation, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CustomPrecipitation = P_1;
		});
		AddToggleFeature(t20, "cg_meteor", "Meteor Shower", (CheatConfig P_0) => P_0.MeteorShowerAuto, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MeteorShowerAuto = P_1;
		});
		AddToggleFeature(t20, "cg_grad", "Color Grading", (CheatConfig P_0) => P_0.ColorGradingEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ColorGradingEnabled = P_1;
		});
		T0086 t24 = AddCard(CategoryNames[4], "sliders", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		AddToggleFeature(t24, "cg_remg", "Hide Grass", (CheatConfig P_0) => P_0.RemGrass, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemGrass = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remt", "Hide Trees", (CheatConfig P_0) => P_0.RemTrees, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemTrees = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_reml", "Hide Leaves", (CheatConfig P_0) => P_0.RemTreeLeavesOnly, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemTreeLeavesOnly = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remr", "Hide Rocks", (CheatConfig P_0) => P_0.RemRocks, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemRocks = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remb", "Hide Buildings", (CheatConfig P_0) => P_0.RemBuildingsLarge, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemBuildingsLarge = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remmo", "Hide Medium", (CheatConfig P_0) => P_0.RemObjectsMedium, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemObjectsMedium = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remp", "Hide Props", (CheatConfig P_0) => P_0.RemPropsSmall, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemPropsSmall = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remd", "Hide Decals", (CheatConfig P_0) => P_0.RemDecals, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemDecals = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remrb", "Hide Rubble", (CheatConfig P_0) => P_0.RemRubble, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemRubble = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remba", "Hide Barricades", (CheatConfig P_0) => P_0.RemBarricades, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemBarricades = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remw", "Hide Water", (CheatConfig P_0) => P_0.RemWater, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemWater = P_1;
			P_0.SyncRemoverMaster();
		});
		AddToggleFeature(t24, "cg_remlt", "Hide Lights", (CheatConfig P_0) => P_0.RemCloudsAndLights, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemCloudsAndLights = P_1;
			P_0.SyncRemoverMaster();
		});
		T0087 t25 = AddToggleFeature(t24, "cg_remdst", "Draw Distance", (CheatConfig P_0) => P_0.RemCustomDistance, (CheatConfig P_0, bool P_1) =>
		{
			P_0.RemCustomDistance = P_1;
			P_0.SyncRemoverMaster();
		});
		AddSlider(t25, "cg_remdo", "Objects", 0.1f, 1.5f, "0.00x", (CheatConfig P_0) => P_0.RemObjectDrawDist, (CheatConfig P_0, float P_1) =>
		{
			P_0.RemObjectDrawDist = P_1;
		});
		AddSlider(t25, "cg_remdt", "Trees", 0.1f, 1.5f, "0.00x", (CheatConfig P_0) => P_0.RemTreeDrawDist, (CheatConfig P_0, float P_1) =>
		{
			P_0.RemTreeDrawDist = P_1;
		});
		AddButtonFeature(t24, "cg_remrst", "Restore World", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnRestoreAllWorld?.Invoke();
		});
		T0086 t26 = AddCard(CategoryNames[5], "shield", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		AddSingleplayerToggle(t26, "cg_god", "God Mode", (CheatConfig P_0) => P_0.GodMode, (CheatConfig P_0, bool P_1) =>
		{
			P_0.GodMode = P_1;
		});
		AddSingleplayerToggle(t26, "cg_stam", "Infinite Stamina", (CheatConfig P_0) => P_0.InfiniteStamina, (CheatConfig P_0, bool P_1) =>
		{
			P_0.InfiniteStamina = P_1;
		});
		AddSingleplayerToggle(t26, "cg_vit", "Full Vitals", (CheatConfig P_0) => P_0.NoHunger && P_0.NoThirst, (CheatConfig P_0, bool P_1) =>
		{
			P_0.NoHunger = P_1;
			P_0.NoThirst = P_1;
			P_0.NoBleeding = P_1;
			P_0.NoBrokenLegs = P_1;
		});
		AddSlider(AddSingleplayerToggle(t26, "cg_fly", "Flight", (CheatConfig P_0) => P_0.Fly, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Fly = P_1;
		}), "cg_flysp", "Speed", 4f, 90f, "0 m/s", (CheatConfig P_0) => P_0.FlySpeed, (CheatConfig P_0, float P_1) =>
		{
			P_0.FlySpeed = P_1;
		});
		T0087 t27 = AddToggleFeature(t26, "cg_carfly", "CarFly", (CheatConfig P_0) => P_0.VehicleFly, (CheatConfig P_0, bool P_1) =>
		{
			P_0.VehicleFly = P_1;
		});
		AddSubToggle(t27, "cg_cf_nc", "Noclip", (CheatConfig P_0) => P_0.VehicleFlyNoclip, (CheatConfig P_0, bool P_1) =>
		{
			P_0.VehicleFlyNoclip = P_1;
		});
		AddSlider(t27, "cg_cf_spd", "Speed", 5f, 120f, "0 m/s", (CheatConfig P_0) => P_0.VehicleFlySpeed, (CheatConfig P_0, float P_1) =>
		{
			P_0.VehicleFlySpeed = P_1;
		});
		AddSingleplayerToggle(t26, "cg_grap", "Grappling Hook", (CheatConfig P_0) => P_0.GrapplingHook, (CheatConfig P_0, bool P_1) =>
		{
			P_0.GrapplingHook = P_1;
		});
		AddSingleplayerToggle(t26, "cg_climb", "Wall Climb", (CheatConfig P_0) => P_0.WallClimb, (CheatConfig P_0, bool P_1) =>
		{
			P_0.WallClimb = P_1;
		});
		AddSingleplayerToggle(t26, "cg_jesus", "Walk on Water", (CheatConfig P_0) => P_0.JesusMode, (CheatConfig P_0, bool P_1) =>
		{
			P_0.JesusMode = P_1;
		});
		AddSingleplayerToggle(t26, "cg_air", "Air Jump", (CheatConfig P_0) => P_0.AirJump, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AirJump = P_1;
		});
		AddToggleFeature(t26, "cg_nvg", "Nightvision", (CheatConfig P_0) => P_0.Nightvision, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Nightvision = P_1;
		});
		T0087 t28 = AddToggleFeature(t26, "cg_mblur_fx", "Motion Blur", (CheatConfig P_0) => P_0.MotionBlurEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MotionBlurEnabled = P_1;
		});
		AddDropdown(t28, "cg_mb_md", "Engine", (CheatConfig P_0) => PhotoStudio.F1455[Mathf.Clamp(P_0.MotionBlurMode, 0, 2)], (CheatConfig P_0, int P_1) =>
		{
			P_0.MotionBlurMode = (P_0.MotionBlurMode + P_1 + 3) % 3;
		});
		AddSlider(t28, "cg_mb_str", "Strength", 0.1f, 1.5f, "0.00x", (CheatConfig P_0) => P_0.MotionBlurStrength, (CheatConfig P_0, float P_1) =>
		{
			P_0.MotionBlurStrength = P_1;
		});
		AddSubToggle(t28, "cg_mb_ads", "ADS Clarity", (CheatConfig P_0) => P_0.MotionBlurAdsReduce, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MotionBlurAdsReduce = P_1;
		});
		AddSubToggle(t28, "cg_mb_gun", "Crisp Gun", (CheatConfig P_0) => P_0.MotionBlurKeepGunCrisp, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MotionBlurKeepGunCrisp = P_1;
		});
		AddSlider(AddToggleFeature(t26, "cg_pfx_blm", "HDR Bloom", (CheatConfig P_0) => P_0.PostFxBloom, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PostFxBloom = P_1;
		}), "cg_pfx_blmi", "Intensity", 0.1f, 2.5f, "0.00x", (CheatConfig P_0) => P_0.PostFxBloomIntensity, (CheatConfig P_0, float P_1) =>
		{
			P_0.PostFxBloomIntensity = P_1;
		});
		AddToggleFeature(t26, "cg_pfx_ao", "Ambient Occlusion", (CheatConfig P_0) => P_0.PostFxAmbientOcclusion, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PostFxAmbientOcclusion = P_1;
		});
		AddToggleFeature(t26, "cg_pfx_chr", "Chromatic FX", (CheatConfig P_0) => P_0.PostFxChromatic, (CheatConfig P_0, bool P_1) =>
		{
			P_0.PostFxChromatic = P_1;
		});
		T0087 t29 = AddToggleFeature(t26, "cg_fcam", "Admin Freecam", (CheatConfig P_0) => P_0.FreecamEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.FreecamEnabled = P_1;
		});
		AddDropdown(t29, "cg_fcm", "Mode", (CheatConfig P_0) =>
		{
			string result = ((P_0.FreecamMode != 1) ? ((P_0.FreecamMode != 2) ? "Free" : "Focus") : "Follow");
			return result;
		}, (CheatConfig P_0, int P_1) =>
		{
			P_0.FreecamMode = (P_0.FreecamMode + P_1 + 3) % 3;
		});
		AddSlider(t29, "cg_fcspd", "Speed", 2f, 90f, "0m/s", (CheatConfig P_0) => P_0.FreecamSpeed, (CheatConfig P_0, float P_1) =>
		{
			P_0.FreecamSpeed = P_1;
		});
		AddSlider(t29, "cg_fcfov", "FOV", 25f, 125f, "0 deg", (CheatConfig P_0) => P_0.FreecamFov, (CheatConfig P_0, float P_1) =>
		{
			P_0.FreecamFov = P_1;
		});
		AddSubToggle(t29, "cg_fcfrz", "Freeze Body", (CheatConfig P_0) => P_0.FreecamFreezeMovement, (CheatConfig P_0, bool P_1) =>
		{
			P_0.FreecamFreezeMovement = P_1;
		});
		AddSubToggle(t29, "cg_fc3p", "Show 3P Body", (CheatConfig P_0) => P_0.FreecamShowThirdPersonBody, (CheatConfig P_0, bool P_1) =>
		{
			P_0.FreecamShowThirdPersonBody = P_1;
		});
		AddToggleFeature(t26, "cg_vm", "Viewmodel Offset", (CheatConfig P_0) => P_0.ViewmodelOverride, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ViewmodelOverride = P_1;
		});
		T0087 t30 = AddToggleFeature(t26, "cg_ar", "Aspect Ratio", (CheatConfig P_0) => P_0.AspectRatioEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AspectRatioEnabled = P_1;
		});
		AddDropdown(t30, "cg_arm", "Preset", (CheatConfig P_0) => AspectRatioNames[Mathf.Clamp(P_0.AspectRatioMode, 0, 6)], (CheatConfig P_0, int P_1) =>
		{
			P_0.AspectRatioMode = (P_0.AspectRatioMode + P_1 + 7) % 7;
		});
		AddSlider(t30, "cg_arv", "Custom", 0.8f, 3.5f, "0.00", (CheatConfig P_0) => P_0.AspectRatioValue, (CheatConfig P_0, float P_1) =>
		{
			P_0.AspectRatioMode = 6;
			P_0.AspectRatioValue = P_1;
		});
		AddSlider(AddToggleFeature(t26, "cg_adss", "ADS Sensitivity", (CheatConfig P_0) => P_0.AdsSensitivityEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AdsSensitivityEnabled = P_1;
		}), "cg_adssm", "Mult", 0.2f, 2.5f, "0.00x", (CheatConfig P_0) => P_0.AdsSensitivityMultiplier, (CheatConfig P_0, float P_1) =>
		{
			P_0.AdsSensitivityMultiplier = P_1;
		});
		T0087 t31 = AddSingleplayerToggle(t26, "cg_spd", "Speed Boost", (CheatConfig P_0) => P_0.SpeedMultiplier > 1.05f, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SpeedMultiplier = (P_1 ? 1.55f : 1f);
		});
		AddSlider(t31, "cg_spds", "Speed", 0.5f, 8f, "0.0x", (CheatConfig P_0) => P_0.SpeedMultiplier, (CheatConfig P_0, float P_1) =>
		{
			P_0.SpeedMultiplier = P_1;
		});
		AddSlider(t31, "cg_jmps", "Jump", 0.5f, 6f, "0.0x", (CheatConfig P_0) => P_0.JumpMultiplier, (CheatConfig P_0, float P_1) =>
		{
			P_0.JumpMultiplier = P_1;
		});
		T0086 t32 = AddCard(CategoryNames[6], "spark", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		AddToggleFeature(t32, "cg_wm", "Watermark", (CheatConfig P_0) => P_0.Watermark, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Watermark = P_1;
		});
		T0087 t33 = AddToggleFeature(t32, "cg_arr", "Active Modules", (CheatConfig P_0) => P_0.HudArrayList, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HudArrayList = P_1;
		});
		AddDropdown(t33, "cg_arrc", "Corner", (CheatConfig P_0) => (P_0.HudArrayListCorner != 1) ? "Top-Left" : "Top-Right", (CheatConfig P_0, int P_1) =>
		{
			P_0.HudArrayListCorner = 1 - P_0.HudArrayListCorner;
		});
		AddDropdown(t33, "cg_arrm", "Color", (CheatConfig P_0) =>
		{
			string result = ((P_0.HudArrayListColorMode != 0) ? ((P_0.HudArrayListColorMode != 1) ? "Category" : "Rainbow") : "Accent");
			return result;
		}, (CheatConfig P_0, int P_1) =>
		{
			P_0.HudArrayListColorMode = (P_0.HudArrayListColorMode + P_1 + 3) % 3;
		});
		AddToggleFeature(t32, "cg_info", "Info Bar", (CheatConfig P_0) => P_0.HudInfoBar, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HudInfoBar = P_1;
		});
		AddToggleFeature(t32, "cg_keys", "Keystrokes", (CheatConfig P_0) => P_0.HudKeystrokes, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HudKeystrokes = P_1;
		});
		AddToggleFeature(t32, "cg_vbar", "Vitals Bar", (CheatConfig P_0) => P_0.HudVitalsBar, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HudVitalsBar = P_1;
		});
		AddDropdown(AddToggleFeature(t32, "cg_spot", "Spotify Now Playing", (CheatConfig P_0) => P_0.HudSpotify, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HudSpotify = P_1;
		}), "cg_spotc", "Corner", (CheatConfig P_0) => CornerNames[Mathf.Clamp(P_0.HudSpotifyCorner, 0, 3)], (CheatConfig P_0, int P_1) =>
		{
			P_0.HudSpotifyCorner = (P_0.HudSpotifyCorner + P_1 + 4) % 4;
		});
		T0087 t34 = AddToggleFeature(t32, "cg_xh", "Crosshair", (CheatConfig P_0) => P_0.Crosshair, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Crosshair = P_1;
		});
		AddSubToggle(t34, "cg_xhdyn", "Dynamic Spread", (CheatConfig P_0) => P_0.CrosshairDynamicSpread, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CrosshairDynamicSpread = P_1;
		});
		AddSubToggle(t34, "cg_xhhit", "Hit Confirm", (CheatConfig P_0) => P_0.CrosshairHitConfirm, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CrosshairHitConfirm = P_1;
		});
		AddSubToggle(AddToggleFeature(t32, "cg_zero", "Zeroing HUD", (CheatConfig P_0) => P_0.BallisticScopeHud, (CheatConfig P_0, bool P_1) =>
		{
			P_0.BallisticScopeHud = P_1;
		}), "cg_zerot", "Holdover Tick", (CheatConfig P_0) => P_0.BallisticShowHoldoverTick, (CheatConfig P_0, bool P_1) =>
		{
			P_0.BallisticShowHoldoverTick = P_1;
		});
		AddToggleFeature(t32, "cg_thud", "Target HUD", (CheatConfig P_0) => P_0.TargetHud, (CheatConfig P_0, bool P_1) =>
		{
			P_0.TargetHud = P_1;
		});
		AddToggleFeature(t32, "cg_radar", "Minimap", (CheatConfig P_0) => P_0.Radar, (CheatConfig P_0, bool P_1) =>
		{
			P_0.Radar = P_1;
		});
		AddToggleFeature(t32, "cg_notif", "Notifications", (CheatConfig P_0) => P_0.MenuNotifications, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MenuNotifications = P_1;
		});
		AddSubToggle(AddToggleFeature(t32, "cg_skins", "Skin Changer", (CheatConfig P_0) => P_0.SkinChangerEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SkinChangerEnabled = P_1;
		}), "cg_skinst", "StatTrak", (CheatConfig P_0) => P_0.SkinForceStatTrak, (CheatConfig P_0, bool P_1) =>
		{
			P_0.SkinForceStatTrak = P_1;
		});
		AddToggleFeature(t32, "cg_pet", "Companion Pet", (CheatConfig P_0) => P_0.CompanionPet, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CompanionPet = P_1;
		});
		AddToggleFeature(t32, "cg_aura", "Particle Aura", (CheatConfig P_0) => P_0.ParticleAura, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ParticleAura = P_1;
		});
		AddToggleFeature(t32, "cg_hsnd", "Hit Sound", (CheatConfig P_0) => P_0.HitSoundEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.HitSoundEnabled = P_1;
		});
		AddToggleFeature(t32, "cg_ksnd", "Kill Sound", (CheatConfig P_0) => P_0.KillSoundEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.KillSoundEnabled = P_1;
		});
		AddToggleFeature(t32, "cg_diss", "Dissolve Death", (CheatConfig P_0) => P_0.DissolveDeathEffect, (CheatConfig P_0, bool P_1) =>
		{
			P_0.DissolveDeathEffect = P_1;
		});
		T0086 t35 = AddCard(CategoryNames[7], "sliders", Color32.op_Implicit(new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue)));
		T0087 t36 = AddButtonFeature(t35, "cg_theme", "Appearance", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnOpenThemeTab?.Invoke();
		});
		t36.F0802 = true;
		t36.F0803 = 1f;
		AddDropdown(t36, "cg_thp", "Theme", (CheatConfig P_0) => UiTheme.F0321[Mathf.Clamp(P_0.ThemePreset, 0, UiTheme.F0321.Length - 1)].Name, (CheatConfig P_0, int P_1) =>
		{
			P_0.ThemePreset = (P_0.ThemePreset + P_1 + UiTheme.F0321.Length) % UiTheme.F0321.Length;
			UiTheme.ApplyTheme(P_0);
		});
		AddDropdown(t36, "cg_acc", "Accent", (CheatConfig P_0) => UiTheme.F0322[Mathf.Clamp(P_0.AccentIndex, 0, UiTheme.F0322.Length - 1)].Name, (CheatConfig P_0, int P_1) =>
		{
			P_0.UseCustomAccent = false;
			P_0.AccentIndex = (P_0.AccentIndex + P_1 + UiTheme.F0322.Length) % UiTheme.F0322.Length;
			UiTheme.ApplyTheme(P_0);
		});
		AddSubToggle(t36, "cg_mblur", "Blur", (CheatConfig P_0) => P_0.MenuBlur, (CheatConfig P_0, bool P_1) =>
		{
			P_0.MenuBlur = P_1;
		});
		AddSlider(t36, "cg_opa", "Opacity", 0.68f, 0.98f, "0.00", (CheatConfig P_0) => P_0.MenuOpacity, (CheatConfig P_0, float P_1) =>
		{
			P_0.MenuOpacity = P_1;
			UiTheme.ApplyTheme(P_0);
		});
		AddSubToggle(t36, "cg_bdr", "Pattern", (CheatConfig P_0) => P_0.ShowBrandBackdrop, (CheatConfig P_0, bool P_1) =>
		{
			P_0.ShowBrandBackdrop = P_1;
		});
		AddAction(t36, "cg_openthm", "Sidebar View", (CheatConfig P_0, T0085 P_1) =>
		{
			P_0.MenuStyle = 0;
			P_1.OnOpenThemeTab?.Invoke();
		});
		AddToggleFeature(t35, "cg_startoff", "Start Clean", (CheatConfig P_0) => P_0.AlwaysStartFeaturesOff, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AlwaysStartFeaturesOff = P_1;
		});
		AddToggleFeature(t35, "cg_autoprof", "Auto SP/MP Profile", (CheatConfig P_0) => P_0.AutoProfileSwitch, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AutoProfileSwitch = P_1;
		});
		T0087 t37 = AddToggleFeature(t35, "cg_stream", "Stream Proof", (CheatConfig P_0) => P_0.StreamSafeMode, (CheatConfig P_0, bool P_1) =>
		{
			P_0.StreamSafeMode = P_1;
		});
		AddDropdown(t37, "cg_strm_mode", "Mode", (CheatConfig P_0) => (P_0.StreamProofMode != 0) ? "Local Hide" : "WDA Overlay", (CheatConfig P_0, int P_1) =>
		{
			P_0.StreamProofMode = 1 - P_0.StreamProofMode;
		});
		AddSubToggle(t37, "cg_strm_3", "Hide 3D Chams/FX", (CheatConfig P_0) => P_0.StreamHide3dFx, (CheatConfig P_0, bool P_1) =>
		{
			P_0.StreamHide3dFx = P_1;
		});
		AddSubToggle(t37, "cg_strm_ss", "F12 Guard", (CheatConfig P_0) => P_0.StreamScreenshotGuard, (CheatConfig P_0, bool P_1) =>
		{
			P_0.StreamScreenshotGuard = P_1;
		});
		T0087 t38 = AddToggleFeature(t35, "cg_antispy", "Anti-Spy", (CheatConfig P_0) => P_0.AntiSpyEnabled, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AntiSpyEnabled = P_1;
		});
		AddDropdown(t38, "cg_spy_m", "Mode", (CheatConfig P_0) => AntiSpySystem.SpyModes[Mathf.Clamp(P_0.AntiSpyMode, 0, 3)], (CheatConfig P_0, int P_1) =>
		{
			P_0.AntiSpyMode = (P_0.AntiSpyMode + P_1 + 4) % 4;
		});
		AddSubToggle(t38, "cg_spy_3d", "Hide 3D/FX", (CheatConfig P_0) => P_0.AntiSpyHideVisualMods, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AntiSpyHideVisualMods = P_1;
		});
		AddSubToggle(t38, "cg_spy_url", "Block URL", (CheatConfig P_0) => P_0.AntiSpyBlockBrowserRequests, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AntiSpyBlockBrowserRequests = P_1;
		});
		AddSubToggle(t38, "cg_spy_adm", "Admin Watch", (CheatConfig P_0) => P_0.AntiSpyAdminWatcher, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AntiSpyAdminWatcher = P_1;
		});
		AddSubToggle(t38, "cg_spy_hud", "HUD Badge", (CheatConfig P_0) => P_0.AntiSpyHudBadge, (CheatConfig P_0, bool P_1) =>
		{
			P_0.AntiSpyHudBadge = P_1;
		});
		AddAction(t38, "cg_spy_test", "Test /spy", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnTestAntiSpy?.Invoke();
		});
		AddAction(t38, "cg_spy_cache", "Save Cache", (CheatConfig P_0, T0085 P_1) =>
		{
			P_1.OnCaptureAntiSpyCache?.Invoke();
		});
		AddToggleFeature(t35, "cg_clean", "Clean Screen", (CheatConfig P_0) => P_0.CleanScreenMode, (CheatConfig P_0, bool P_1) =>
		{
			P_0.CleanScreenMode = P_1;
		});
		AddButtonFeature(t35, "cg_offall", "Disable All", (CheatConfig P_0, T0085 P_1) =>
		{
			if (P_1.OnDisableAllMods != null)
			{
				P_1.OnDisableAllMods();
			}
			else
			{
				P_0.DisableAllFeatures();
			}
		});
		AddButtonFeature(t35, "cg_rslay", "Reset Layout", delegate
		{
			RebuildLayout((layoutWidth > 0) ? layoutWidth : Screen.width, (layoutHeight > 0) ? layoutHeight : Screen.height);
		});
	}

	public void RebuildLayout(float P_0 = 0f, float P_1 = 0f)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		BuildCatalog();
		float num = ((P_0 > 100f) ? P_0 : Mathf.Max(800f, (float)Screen.width));
		float num2 = ((P_1 > 100f) ? P_1 : Mathf.Max(540f, (float)Screen.height));
		int num3 = ((num >= 1700f) ? 8 : 4);
		float num4 = ((num >= 1700f) ? 202f : 216f);
		float num5 = ((num3 == 8) ? 10f : 16f);
		float num6 = (float)num3 * num4 + (float)(num3 - 1) * num5;
		float num7 = Mathf.Max(14f, (num - num6) * 0.5f);
		for (int i = 0; i < cards.Count; i++)
		{
			int num8 = i / num3;
			int num9 = i % num3;
			float num10 = num7 + (float)num9 * (num4 + num5);
			float num11 = ((num8 == 0) ? 66f : Mathf.Max(396f, Mathf.Round(num2 * 0.52f)));
			cards[i].F0787 = new Rect(Mathf.Round(num10), Mathf.Round(num11), num4, 34f);
			cards[i].F0788 = true;
			cards[i].F0789 = 1f;
			cards[i].F0790 = 0f;
			cards[i].F0791 = 0f;
			cards[i].F0793 = i;
		}
		F0777 = true;
		layoutWidth = Mathf.RoundToInt(num);
		layoutHeight = Mathf.RoundToInt(num2);
	}

	public void Draw(CheatConfig P_0, BlurEffect P_1, float P_2, float P_3, float P_4, T0085 P_5)
	{
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Invalid comparison between Unknown and I4
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Invalid comparison between Unknown and I4
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Invalid comparison between Unknown and I4
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Invalid comparison between Unknown and I4
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_2 <= 0.005f)
		{
			return;
		}
		BuildCatalog();
		float num = Mathf.Max(0.5f, P_4);
		float num2 = Mathf.Max(640f, (float)Screen.width / num);
		float num3 = Mathf.Max(480f, (float)Screen.height / num);
		int num4 = Mathf.RoundToInt(num2);
		int num5 = Mathf.RoundToInt(num3);
		if (!F0777 || Math.Abs(layoutWidth - num4) > 30 || Math.Abs(layoutHeight - num5) > 30)
		{
			RebuildLayout(num2, num3);
		}
		Event current = Event.current;
		float num6 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		float num7 = ((P_2 > 0.99f) ? 1f : P_2);
		float num8 = FxTextureLibrary.EaseOutCubic(num7);
		Color color = GUI.color;
		try
		{
			if ((int)current.type == 7)
			{
				if (P_0.MenuBlur && P_1 != null)
				{
					P_1.M1633(num2, num3, num7, 0.45f);
				}
				else
				{
					GraphicsDraw.FillRect(0f, 0f, num2, num3, new Color(0.024f, 0.016f, 0.046f, 0.56f * num7));
				}
				if (P_0.ShowBrandBackdrop)
				{
					UiTheme.M0493(new Rect(0f, 0f, num2, num3), num7, 0.048f);
				}
				if (P_0.MenuParticles)
				{
					UiTheme.DrawMenuParticles(new Rect(0f, 0f, num2, num3), num7);
				}
			}
			GUI.color = new Color(1f, 1f, 1f, num7);
			if (((int)current.rawType == 1 || !Input.GetMouseButton(0)) && F0782 != null)
			{
				F0782 = null;
				P_0.Save();
			}
			Rect panelRect = GetPanelRect(P_0, P_3, num2, num3, P_5);
			List<T0086> list = new List<T0086>(cards);
			list.Sort((T0086 t2, T0086 t3) => t2.F0793.CompareTo(t3.F0793));
			if (F0780 >= 0 && F0780 < cards.Count)
			{
				T0086 t = cards[F0780];
				if ((int)current.type == 3 && current.button == 0)
				{
					t.F0787.x = Mathf.Clamp(Mathf.Round(current.mousePosition.x - F0781.x), 8f, num2 - t.F0787.width - 8f);
					t.F0787.y = Mathf.Clamp(Mathf.Round(current.mousePosition.y - F0781.y), 62f, num3 - 42f);
					current.Use();
				}
				else if ((int)current.rawType == 1 || !Input.GetMouseButton(0))
				{
					F0780 = -1;
					if ((int)current.type == 1)
					{
						current.Use();
					}
				}
			}
			string text = (search ?? "").Trim().ToLowerInvariant();
			bool flag = !string.IsNullOrEmpty(text);
			bool flag2 = (int)current.type == 7;
			Rect[] array = new Rect[list.Count];
			int[] array2 = new int[list.Count];
			float[] array3 = new float[list.Count];
			for (int num9 = 0; num9 < list.Count; num9++)
			{
				array[num9] = LayoutCard(list[num9], P_0, num6, num8, num2, num3, text, flag, flag2, out array2[num9], out array3[num9]);
			}
			for (int num10 = 0; num10 < list.Count; num10++)
			{
				bool flag3 = panelRect.Contains(current.mousePosition);
				if (!flag3)
				{
					for (int num11 = num10 + 1; num11 < list.Count; num11++)
					{
						if (array[num11].Contains(current.mousePosition))
						{
							flag3 = true;
							break;
						}
					}
				}
				DrawCard(list[num10], array[num10], array2[num10], array3[num10], flag3, text, flag, P_0, num6, P_5);
			}
		}
		finally
		{
			GUI.color = color;
		}
	}

	private Rect GetPanelRect(CheatConfig P_0, float P_1, float P_2, float P_3, T0085 P_4)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Invalid comparison between Unknown and I4
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Invalid comparison between Unknown and I4
		float num = Mathf.Min(760f, P_2 - 24f);
		Rect val = UiTheme.PixelRect((P_2 - num) * 0.5f, 12f, num, 44f);
		Event current = Event.current;
		if ((int)current.type == 7 && (Object)(object)UiTheme.F0396 != (Object)null)
		{
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, color.a * 0.55f);
			GUI.DrawTexture(new Rect(val.x - 10f, val.y - 6f, val.width + 20f, val.height + 16f), (Texture)(object)UiTheme.F0396);
			GUI.color = color;
		}
		UiTheme.DrawStyleRect(val, UiTheme.F0347, 0.96f);
		Texture2D val2 = EmbeddedAssetStore.LoadLogo(P_0.UiLogoIndex) ?? UiTextureLibrary.F0058;
		if ((int)current.type == 7 && (Object)(object)val2 != (Object)null)
		{
			GUI.DrawTexture(new Rect(val.x + 13f, val.y + 12f, 20f, 20f), (Texture)(object)val2, (ScaleMode)2);
		}
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 39f, val.y, 92f, 44f), "thojyy.cc", UiTheme.F0376, UiTheme.F0337);
		string[] array = new string[3] { "Sidebar", "ClickGUI", "Compact" };
		P_0.MenuStyle = UiLayout.DrawPopupList("cg_style_bar", UiTheme.PixelRect(val.x + 136f, val.y + 8f, 224f, 28f), P_0.MenuStyle, array, 3);
		float num2 = val.xMax - 10f;
		num2 -= 28f;
		if (UiTheme.Button(UiTheme.PixelRect(num2, val.y + 8f, 28f, 28f), "x"))
		{
			P_4.OnCloseMenu?.Invoke();
		}
		num2 -= 64f;
		if (UiTheme.Button(UiTheme.PixelRect(num2, val.y + 8f, 58f, 28f), "Reset"))
		{
			RebuildLayout(P_2, P_3);
		}
		num2 -= 44f;
		P_0.MenuEnabled = UiTheme.ToggleSwitch("cg_master", UiTheme.PixelRect(num2, val.y + 12.5f, 34f, 19f), P_0.MenuEnabled);
		float num3 = val.x + 368f;
		float num4 = Mathf.Max(104f, num2 - num3 - 10f);
		Rect val3 = UiTheme.PixelRect(num3, val.y + 8f, num4, 28f);
		UiTheme.DrawStyleRect(val3, UiTheme.F0350);
		bool flag = !string.IsNullOrEmpty(search);
		if (flag && UiTheme.Button(UiTheme.PixelRect(val3.xMax - 24f, val3.y + 4f, 20f, 20f), "x"))
		{
			search = "";
			flag = false;
			GUIUtility.keyboardControl = 0;
		}
		GUI.SetNextControlName("cg_search");
		string a = GUI.TextField(UiTheme.PixelRect(val3.x + 9f, val3.y, val3.width - (flag ? 34f : 16f), val3.height), search ?? "", 28, UiTheme.F0391);
		if (!string.Equals(a, search, StringComparison.Ordinal))
		{
			search = a;
		}
		if (string.IsNullOrEmpty(search) && GUI.GetNameOfFocusedControl() != "cg_search")
		{
			UiTheme.DrawText(UiTheme.PixelRect(val3.x + 9f, val3.y, val3.width - 16f, val3.height), "Search...", UiTheme.F0385, UiTheme.F0340);
		}
		if (((int)current.type == 0 || (int)current.type == 1 || (int)current.type == 6) && val.Contains(current.mousePosition))
		{
			current.Use();
		}
		return val;
	}

	private static Rect LayoutCard(T0086 P_0, CheatConfig P_1, float P_2, float P_3, float P_4, float P_5, string P_6, bool P_7, bool P_8, out int P_9, out float P_10)
	{
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		P_9 = 0;
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		for (int i = 0; i < P_0.F0794.Count; i++)
		{
			T0087 t = P_0.F0794[i];
			if (isExternalMultiplayer && t.F0800)
			{
				continue;
			}
			if (t.F0797 != null && t.F0797(P_1))
			{
				P_9++;
			}
			if (P_7 && t.F0796.ToLowerInvariant().IndexOf(P_6, StringComparison.Ordinal) < 0)
			{
				continue;
			}
			num += 30f;
			if (P_8)
			{
				t.F0803 = Mathf.Lerp(t.F0803, t.F0802 ? 1f : 0f, 1f - Mathf.Exp((0f - P_2) * 24f));
				if (t.F0803 < 0.01f)
				{
					t.F0803 = 0f;
				}
			}
			if (t.F0803 > 0.01f && t.F0804.Count > 0)
			{
				num += MeasureCard(t) * t.F0803;
			}
		}
		P_0.F0792 = Mathf.Max(2f, num + 6f);
		bool flag = P_7 || P_0.F0788;
		if (P_8)
		{
			P_0.F0789 = Mathf.Lerp(P_0.F0789, flag ? 1f : 0f, 1f - Mathf.Exp((0f - P_2) * 24f));
			if (P_0.F0789 < 0.005f)
			{
				P_0.F0789 = 0f;
			}
		}
		float y = P_0.F0787.y;
		float num2 = Mathf.Min((P_4 < 1700f) ? Mathf.Max(180f, P_5 * 0.4f) : 720f, Mathf.Max(80f, P_5 - y - 34f - 14f));
		float num3 = Mathf.Min(P_0.F0792, num2) * P_0.F0789;
		P_10 = Mathf.Max(0f, P_0.F0792 - num2);
		P_0.F0791 = Mathf.Clamp(P_0.F0791, 0f, P_10);
		if (P_8)
		{
			P_0.F0790 = Mathf.Lerp(P_0.F0790, P_0.F0791, 1f - Mathf.Exp((0f - P_2) * 22f));
		}
		P_0.F0790 = Mathf.Clamp(P_0.F0790, 0f, P_10);
		return UiTheme.PixelRect(P_0.F0787.x, y, P_0.F0787.width, 34f + num3);
	}

	private void DrawCard(T0086 P_0, Rect P_1, int P_2, float P_3, bool P_4, string P_5, bool P_6, CheatConfig P_7, float P_8, T0085 P_9)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Invalid comparison between Unknown and I4
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Invalid comparison between Unknown and I4
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Invalid comparison between Unknown and I4
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Invalid comparison between Unknown and I4
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Invalid comparison between Unknown and I4
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Invalid comparison between Unknown and I4
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Invalid comparison between Unknown and I4
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Invalid comparison between Unknown and I4
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Invalid comparison between Unknown and I4
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		float y = P_1.y;
		float num = Mathf.Max(0f, P_1.height - 34f);
		if ((int)current.type == 7 && (Object)(object)UiTheme.F0396 != (Object)null)
		{
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, color.a * 0.52f);
			GUI.DrawTexture(new Rect(P_1.x - 9f, P_1.y - 6f, P_1.width + 18f, P_1.height + 16f), (Texture)(object)UiTheme.F0396);
			GUI.color = color;
		}
		UiTheme.DrawStyleRect(P_1, UiTheme.F0349, 0.96f);
		Rect val = UiTheme.PixelRect(P_0.F0787.x, y, P_0.F0787.width, 34f);
		UiTheme.DrawStyleRect(val, UiTheme.F0348, 0.98f);
		if ((int)current.type == 7)
		{
			GraphicsDraw.FillRect(val.x + 1f, val.yMax - 1f, val.width - 2f, 1f, UiTheme.F0342);
		}
		Texture2D val2 = EmbeddedAssetStore.LoadIcon(P_0.F0785) ?? UiTextureLibrary.F0070;
		UiTheme.DrawIcon(new Rect(val.x + 10f, val.y + 9f, 16f, 16f), val2, (P_2 > 0) ? P_0.F0786 : UiTheme.F0339);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 32f, val.y, val.width - 80f, 34f), P_0.F0784, UiTheme.F0377, UiTheme.F0337);
		if (P_2 > 0)
		{
			Rect val3 = UiTheme.PixelRect(val.xMax - 48f, val.y + 8f, 24f, 18f);
			if ((int)current.type == 7)
			{
				UiTheme.DrawStyleRect(val3, UiTheme.F0368);
			}
			UiTheme.DrawText(val3, P_2.ToString(), UiTheme.F0384, UiTheme.F0337);
		}
		UiTheme.DrawText(UiTheme.PixelRect(val.xMax - 20f, val.y, 16f, 34f), P_0.F0788 ? "-" : "+", UiTheme.F0382, UiTheme.F0339);
		if (!P_4 && (int)current.type == 0 && val.Contains(current.mousePosition))
		{
			if (current.button == 0)
			{
				F0780 = cards.IndexOf(P_0);
				F0781 = current.mousePosition - P_0.F0787.position;
				BringToFront(P_0);
				current.Use();
			}
			else if (current.button == 1)
			{
				P_0.F0788 = !P_0.F0788;
				BringToFront(P_0);
				current.Use();
			}
		}
		if (num < 2f)
		{
			return;
		}
		Rect val4 = UiTheme.PixelRect(P_0.F0787.x + 2f, val.yMax, P_0.F0787.width - 4f, num - 2f);
		bool flag = !P_4 && val4.Contains(current.mousePosition);
		if (((int)current.type == 0) & flag)
		{
			BringToFront(P_0);
		}
		if ((((int)current.type == 6) & flag) && P_3 > 0.5f)
		{
			P_0.F0791 = Mathf.Clamp(P_0.F0791 + current.delta.y * 26f, 0f, P_3);
			current.Use();
		}
		bool f = UiTheme.F0397;
		UiTheme.F0397 = flag;
		GUI.BeginClip(val4);
		try
		{
			float num2 = 3f - P_0.F0790;
			float width = val4.width;
			bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
			for (int i = 0; i < P_0.F0794.Count; i++)
			{
				T0087 t = P_0.F0794[i];
				if ((isExternalMultiplayer && t.F0800) || (P_6 && t.F0796.ToLowerInvariant().IndexOf(P_5, StringComparison.Ordinal) < 0))
				{
					continue;
				}
				bool flag2 = t.F0797 != null && t.F0797(P_7);
				if ((int)current.type == 7)
				{
					t.F0801 = Mathf.Lerp(t.F0801, flag2 ? 1f : 0f, 1f - Mathf.Exp((0f - P_8) * 20f));
				}
				Rect val5 = UiTheme.PixelRect(2f, num2, width - 4f, 28f);
				bool flag3 = UiTheme.F0397 && val5.Contains(current.mousePosition);
				if ((int)current.type == 7)
				{
					if (t.F0801 > 0.01f)
					{
						Rect val6 = UiTheme.PixelRect(val5.x + 3f, val5.y + 1f, val5.width - 6f, val5.height - 2f);
						UiTheme.DrawStyleRectColored(val6, UiTheme.F0357, new Color(1f, 1f, 1f, 0.85f * t.F0801));
						GraphicsDraw.FillRect(val6.x + 1f, val6.y + 1f, val6.width - 2f, val6.height - 2f, new Color(P_0.F0786.r, P_0.F0786.g, P_0.F0786.b, 0.14f * t.F0801));
						GraphicsDraw.FillRect(val6.x + 1.5f, val6.y + 5f, 2.5f, val6.height - 10f, new Color(P_0.F0786.r, P_0.F0786.g, P_0.F0786.b, 0.95f * t.F0801));
					}
					if (flag3 && t.F0801 < 0.8f)
					{
						UiTheme.DrawStyleRect(UiTheme.PixelRect(val5.x + 3f, val5.y + 1f, val5.width - 6f, val5.height - 2f), UiTheme.F0359, 1f - t.F0801 * 0.6f);
					}
					Color val7 = Color.Lerp(flag3 ? UiTheme.F0337 : UiTheme.F0338, UiTheme.F0337, t.F0801);
					UiTheme.DrawText(UiTheme.PixelRect(val5.x + 12f, val5.y, val5.width - 34f, val5.height), t.F0796, flag2 ? UiTheme.F0380 : UiTheme.F0379, val7);
					if (t.F0804.Count > 0)
					{
						UiTheme.DrawText(UiTheme.PixelRect(val5.xMax - 22f, val5.y, 16f, val5.height), t.F0802 ? "v" : ">", UiTheme.F0384, t.F0802 ? P_0.F0786 : (flag3 ? UiTheme.F0338 : UiTheme.F0340));
					}
				}
				if (((int)current.type == 0) & flag3)
				{
					Rect val8 = new Rect(val5.xMax - 24f, val5.y, 24f, val5.height);
					if ((current.button == 1 || (current.button == 0 && t.F0804.Count > 0 && val8.Contains(current.mousePosition))) && t.F0804.Count > 0)
					{
						t.F0802 = !t.F0802;
						current.Use();
					}
					else if (current.button == 0)
					{
						if (t.F0798 != null && t.F0797 != null)
						{
							t.F0798(P_7, !t.F0797(P_7));
							P_7.Save();
						}
						else if (t.F0799 != null)
						{
							t.F0799(P_7, P_9);
						}
						current.Use();
					}
				}
				num2 += 30f;
				if (!(t.F0803 > 0.02f) || t.F0804.Count <= 0)
				{
					continue;
				}
				float num3 = MeasureCard(t) * t.F0803;
				Rect val9 = UiTheme.PixelRect(4f, num2, width - 8f, num3);
				if ((int)current.type == 7)
				{
					GraphicsDraw.FillRect(val9.x, val9.y, val9.width, val9.height, new Color(0.028f, 0.022f, 0.052f, 0.8f));
					GraphicsDraw.FillRect(val9.x, val9.y + 2f, 2f, Mathf.Max(0f, val9.height - 4f), new Color(P_0.F0786.r, P_0.F0786.g, P_0.F0786.b, 0.48f));
				}
				bool f2 = UiTheme.F0397;
				UiTheme.F0397 = f2 && val9.Contains(current.mousePosition);
				GUI.BeginClip(val9);
				try
				{
					float num4 = 4f;
					for (int j = 0; j < t.F0804.Count; j++)
					{
						num4 += DrawFeature(t.F0804[j], new Rect(7f, num4, val9.width - 12f, 25f), P_0.F0786, P_7, P_9);
					}
				}
				finally
				{
					GUI.EndClip();
					UiTheme.F0397 = f2;
				}
				num2 += num3;
			}
			if (P_3 > 1f && (int)current.type == 7)
			{
				float num5 = val4.height - 6f;
				float num6 = Mathf.Max(16f, num5 * (val4.height / Mathf.Max(1f, P_0.F0792)));
				float num7 = 3f + (num5 - num6) * (P_0.F0790 / P_3);
				GraphicsDraw.FillRect(val4.width - 3.5f, num7, 2f, num6, new Color(P_0.F0786.r, P_0.F0786.g, P_0.F0786.b, 0.55f));
			}
		}
		finally
		{
			GUI.EndClip();
			UiTheme.F0397 = f;
		}
		if (!P_4 && ((int)current.type == 0 || (int)current.type == 1) && P_1.Contains(current.mousePosition))
		{
			current.Use();
		}
	}

	private static float MeasureCard(T0087 P_0)
	{
		float num = 8f;
		for (int i = 0; i < P_0.F0804.Count; i++)
		{
			num += ((P_0.F0804[i].F0811 == T0088.F0806) ? 29f : 25f);
		}
		return num;
	}

	private float DrawFeature(T0089 P_0, Rect P_1, Color P_2, CheatConfig P_3, T0085 P_4)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Invalid comparison between Unknown and I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if (P_0.F0811 == T0088.F0805)
		{
			bool flag = P_0.F0812(P_3);
			bool flag2 = UiTheme.F0397 && P_1.Contains(current.mousePosition);
			UiTheme.DrawText(UiTheme.PixelRect(P_1.x + 2f, P_1.y, P_1.width - 38f, P_1.height), P_0.F0810, UiTheme.F0385, flag2 ? UiTheme.F0337 : UiTheme.F0338);
			bool flag3 = UiTheme.ToggleSwitch(P_0.F0809, UiTheme.PixelRect(P_1.xMax - 34f, P_1.y + (P_1.height - 19f) * 0.5f, 34f, 19f), flag);
			if (flag3 != flag)
			{
				P_0.F0813(P_3, flag3);
				P_3.Save();
			}
			return 25f;
		}
		if (P_0.F0811 == T0088.F0807)
		{
			bool flag4 = UiTheme.F0397 && P_1.Contains(current.mousePosition);
			UiTheme.DrawText(UiTheme.PixelRect(P_1.x + 2f, P_1.y, P_1.width * 0.44f, P_1.height), P_0.F0810, UiTheme.F0385, UiTheme.F0339);
			string text = P_0.F0819(P_3);
			Rect val = UiTheme.PixelRect(P_1.x + P_1.width * 0.45f, P_1.y + 2f, P_1.width * 0.55f, 21f);
			UiTheme.DrawStyleRect(val, flag4 ? UiTheme.F0352 : UiTheme.F0351);
			UiTheme.DrawText(val, text, UiTheme.F0384, P_2);
			if ((int)current.type == 0 && UiTheme.F0397 && val.Contains(current.mousePosition))
			{
				P_0.F0820(P_3, (current.button != 1) ? 1 : (-1));
				P_3.Save();
				current.Use();
			}
			return 25f;
		}
		if (P_0.F0811 == T0088.F0808)
		{
			if (UiTheme.Button(UiTheme.PixelRect(P_1.x, P_1.y + 1.5f, P_1.width, 22f), P_0.F0810))
			{
				P_0.F0821?.Invoke(P_3, P_4);
				P_3.Save();
			}
			return 25f;
		}
		float num = Mathf.Clamp(P_0.F0814(P_3), P_0.F0816, P_0.F0817);
		UiTheme.DrawText(UiTheme.PixelRect(P_1.x + 2f, P_1.y, P_1.width * 0.62f, 17f), P_0.F0810, UiTheme.F0385, UiTheme.F0339);
		UiTheme.DrawText(UiTheme.PixelRect(P_1.x + P_1.width * 0.62f, P_1.y, P_1.width * 0.38f - 4f, 17f), num.ToString(P_0.F0818), UiTheme.F0388, UiTheme.F0337);
		Rect val2 = UiTheme.PixelRect(P_1.x + 2f, P_1.y + 19f, P_1.width - 6f, 4f);
		float num2 = Mathf.InverseLerp(P_0.F0816, P_0.F0817, num);
		if ((int)current.type == 7)
		{
			GraphicsDraw.FillRect(val2.x, val2.y, val2.width, val2.height, new Color(1f, 1f, 1f, 0.12f));
			GraphicsDraw.FillRect(val2.x, val2.y, val2.width * num2, val2.height, P_2);
			UiTheme.DrawDot(new Rect(val2.x + val2.width * num2 - 5f, val2.y - 3f, 10f, 10f), Color.white);
		}
		Rect val3 = new Rect(val2.x - 2f, val2.y - 5f, val2.width + 4f, 15f);
		if ((int)current.type == 0 && current.button == 0 && UiTheme.F0397 && val3.Contains(current.mousePosition))
		{
			F0782 = P_0.F0809;
			float num3 = Mathf.Clamp01((current.mousePosition.x - val2.x) / Mathf.Max(1f, val2.width));
			P_0.F0815(P_3, Mathf.Lerp(P_0.F0816, P_0.F0817, num3));
			current.Use();
		}
		else if ((int)current.type == 3 && current.button == 0 && F0782 == P_0.F0809)
		{
			float num4 = Mathf.Clamp01((current.mousePosition.x - val2.x) / Mathf.Max(1f, val2.width));
			P_0.F0815(P_3, Mathf.Lerp(P_0.F0816, P_0.F0817, num4));
			current.Use();
		}
		return 29f;
	}

	private void BringToFront(T0086 P_0)
	{
		int num = 0;
		for (int i = 0; i < cards.Count; i++)
		{
			if (cards[i].F0793 > num)
			{
				num = cards[i].F0793;
			}
		}
		P_0.F0793 = num + 1;
	}
}
