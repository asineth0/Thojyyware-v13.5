using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Framework.Water;
using SDG.Unturned;
using UnityEngine;

internal static class PerformanceStats
{
	private static readonly double TicksToMilliseconds = 1000.0 / (double)Stopwatch.Frequency;

	[CompilerGenerated]
	private static float F0024;

	[CompilerGenerated]
	private static float F0025;

	[CompilerGenerated]
	private static float F0026;

	[CompilerGenerated]
	private static float F0027;

	[CompilerGenerated]
	private static float F0028;

	[CompilerGenerated]
	private static float F0029;

	[CompilerGenerated]
	private static float F0030;

	private static double F0031;

	private static double F0032;

	private static double F0033;

	private static double F0034;

	private static double F0035;

	private static double F0036;

	private static int F0037 = -1;

	private static bool F0038;

	private static int F0039;

	private static bool F0040;

	private static bool F0041;

	private static EGraphicQuality F0042;

	private static bool F0043;

	private static int F0044;

	private static EGraphicQuality F0045;

	private static bool F0046;

	private static EGraphicQuality F0047;

	private static EGraphicQuality F0048;

	private static readonly GUIContent F0049 = new GUIContent();

	private static readonly MethodInfo F0050 = typeof(GraphicsSettings).GetMethod("ApplyVSyncAndTargetFrameRate", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo F0051 = typeof(GraphicsSettings).GetMethod("ApplyOutlineSettings", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo F0052 = typeof(GraphicsSettings).GetMethod("ApplySunShaftsSettings", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo F0053 = typeof(WaterVolumeManager).GetMethod("OnGraphicsSettingsApplied", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F0054 = typeof(WaterVolumeManager).GetMethod("Get", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);

	private static string F0055 = "";

	private static string F0056 = "";

	private static float F0057;

	public static float FrameMs
	{
		[CompilerGenerated]
		get
		{
			return F0024;
		}
		[CompilerGenerated]
		private set
		{
			F0024 = value;
		}
	}

	public static float EspMs
	{
		[CompilerGenerated]
		get
		{
			return F0025;
		}
		[CompilerGenerated]
		private set
		{
			F0025 = value;
		}
	}

	public static float ChamsMs
	{
		[CompilerGenerated]
		get
		{
			return F0026;
		}
		[CompilerGenerated]
		private set
		{
			F0026 = value;
		}
	}

	public static float WeaponMs
	{
		[CompilerGenerated]
		get
		{
			return F0027;
		}
		[CompilerGenerated]
		private set
		{
			F0027 = value;
		}
	}

	public static float VisualsMs
	{
		[CompilerGenerated]
		get
		{
			return F0028;
		}
		[CompilerGenerated]
		private set
		{
			F0028 = value;
		}
	}

	public static float WorldMs
	{
		[CompilerGenerated]
		get
		{
			return F0029;
		}
		[CompilerGenerated]
		private set
		{
			F0029 = value;
		}
	}

	public static float GuiMs
	{
		[CompilerGenerated]
		get
		{
			return F0030;
		}
		[CompilerGenerated]
		private set
		{
			F0030 = value;
		}
	}

	public static float CheatTotalMs => EspMs + ChamsMs + WeaponMs + VisualsMs + WorldMs + GuiMs;

	public static long Timestamp()
	{
		return Stopwatch.GetTimestamp();
	}

	public static void AddEspTime(long P_0)
	{
		F0031 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	public static void AddChamsTime(long P_0)
	{
		F0032 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	public static void AddWeaponTime(long P_0)
	{
		F0033 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	public static void AddVisualsTime(long P_0)
	{
		F0034 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	public static void AddWorldTime(long P_0)
	{
		F0035 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	public static void AddGuiTime(long P_0)
	{
		F0036 += (double)(Stopwatch.GetTimestamp() - P_0) * TicksToMilliseconds;
	}

	private static float M0042(float P_0, double P_1)
	{
		float num = (float)P_1;
		if (!(P_0 <= 0.0001f))
		{
			return P_0 * 0.9f + num * 0.1f;
		}
		return num;
	}

	public static void EndFrame(float P_0)
	{
		int frameCount = Time.frameCount;
		if (frameCount != F0037)
		{
			F0037 = frameCount;
			float num = Mathf.Clamp(P_0 * 1000f, 0.2f, 250f);
			FrameMs = ((FrameMs <= 0.01f) ? num : (FrameMs * 0.9f + num * 0.1f));
			EspMs = M0042(EspMs, F0031);
			ChamsMs = M0042(ChamsMs, F0032);
			WeaponMs = M0042(WeaponMs, F0033);
			VisualsMs = M0042(VisualsMs, F0034);
			WorldMs = M0042(WorldMs, F0035);
			GuiMs = M0042(GuiMs, F0036);
			F0031 = (F0032 = (F0033 = (F0034 = (F0035 = (F0036 = 0.0)))));
		}
	}

	public static void ApplyGraphicsOptimizations(CheatConfig P_0)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Invalid comparison between Unknown and I4
		if (P_0 == null)
		{
			return;
		}
		try
		{
			if (P_0.FpsForceNoVSync)
			{
				bool flag = false;
				if (!F0038)
				{
					F0039 = QualitySettings.vSyncCount;
					F0040 = GraphicsSettings.buffer;
					F0038 = true;
					flag = true;
				}
				if (QualitySettings.vSyncCount != 0)
				{
					QualitySettings.vSyncCount = 0;
				}
				if (GraphicsSettings.buffer)
				{
					GraphicsSettings.buffer = false;
					flag = true;
				}
				if (Application.targetFrameRate > 0 && Application.targetFrameRate < 300)
				{
					Application.targetFrameRate = -1;
				}
				if (flag)
				{
					F0050?.Invoke(null, null);
				}
			}
			else if (F0038)
			{
				QualitySettings.vSyncCount = F0039;
				GraphicsSettings.buffer = F0040;
				F0050?.Invoke(null, null);
				F0038 = false;
			}
			if (P_0.FpsDisablePlanarReflections)
			{
				bool flag2 = false;
				if (!F0041)
				{
					F0042 = GraphicsSettings.planarReflectionQuality;
					F0041 = true;
					flag2 = true;
				}
				if ((int)GraphicsSettings.planarReflectionQuality != 0)
				{
					GraphicsSettings.planarReflectionQuality = (EGraphicQuality)0;
					flag2 = true;
				}
				if (flag2 && F0054 != null && F0053 != null)
				{
					object obj = F0054.Invoke(null, null);
					if (obj != null)
					{
						F0053.Invoke(obj, null);
					}
				}
			}
			else if (F0041)
			{
				GraphicsSettings.planarReflectionQuality = F0042;
				if (F0054 != null && F0053 != null)
				{
					object obj2 = F0054.Invoke(null, null);
					if (obj2 != null)
					{
						F0053.Invoke(obj2, null);
					}
				}
				F0041 = false;
			}
			if (P_0.FpsOptimizeRenderPipeline)
			{
				bool flag3 = false;
				if (!F0043)
				{
					F0044 = QualitySettings.shadowCascades;
					F0045 = GraphicsSettings.reflectionQuality;
					F0046 = GraphicsSettings.isAmbientOcclusionEnabled;
					F0047 = GraphicsSettings.sunShaftsQuality;
					F0048 = GraphicsSettings.outlineQuality;
					F0043 = true;
					flag3 = true;
				}
				if (QualitySettings.shadowCascades > 2)
				{
					QualitySettings.shadowCascades = 2;
				}
				if ((int)GraphicsSettings.reflectionQuality != 0)
				{
					GraphicsSettings.reflectionQuality = (EGraphicQuality)0;
					flag3 = true;
				}
				if (GraphicsSettings.isAmbientOcclusionEnabled)
				{
					GraphicsSettings.isAmbientOcclusionEnabled = false;
					flag3 = true;
				}
				if ((int)GraphicsSettings.sunShaftsQuality != 0)
				{
					GraphicsSettings.sunShaftsQuality = (EGraphicQuality)0;
					flag3 = true;
				}
				if ((int)GraphicsSettings.outlineQuality > 1)
				{
					GraphicsSettings.outlineQuality = (EGraphicQuality)1;
					flag3 = true;
				}
				if (flag3)
				{
					F0052?.Invoke(null, null);
					F0051?.Invoke(null, null);
					UnturnedPostProcess instance = UnturnedPostProcess.instance;
					if (instance != null)
					{
						instance.applyUserSettings();
					}
				}
			}
			else if (F0043)
			{
				QualitySettings.shadowCascades = F0044;
				GraphicsSettings.reflectionQuality = F0045;
				GraphicsSettings.isAmbientOcclusionEnabled = F0046;
				GraphicsSettings.sunShaftsQuality = F0047;
				GraphicsSettings.outlineQuality = F0048;
				F0052?.Invoke(null, null);
				F0051?.Invoke(null, null);
				UnturnedPostProcess instance2 = UnturnedPostProcess.instance;
				if (instance2 != null)
				{
					instance2.applyUserSettings();
				}
				F0043 = false;
			}
		}
		catch
		{
		}
	}

	public static void RestoreGraphicsSettings()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (F0038)
			{
				QualitySettings.vSyncCount = F0039;
				GraphicsSettings.buffer = F0040;
				F0050?.Invoke(null, null);
				F0038 = false;
			}
			if (F0041)
			{
				GraphicsSettings.planarReflectionQuality = F0042;
				if (F0054 != null && F0053 != null)
				{
					object obj = F0054.Invoke(null, null);
					if (obj != null)
					{
						F0053.Invoke(obj, null);
					}
				}
				F0041 = false;
			}
			if (F0043)
			{
				QualitySettings.shadowCascades = F0044;
				GraphicsSettings.reflectionQuality = F0045;
				GraphicsSettings.isAmbientOcclusionEnabled = F0046;
				GraphicsSettings.sunShaftsQuality = F0047;
				GraphicsSettings.outlineQuality = F0048;
				F0052?.Invoke(null, null);
				F0051?.Invoke(null, null);
				UnturnedPostProcess instance = UnturnedPostProcess.instance;
				if (instance != null)
				{
					instance.applyUserSettings();
				}
				F0043 = false;
			}
		}
		catch
		{
		}
	}

	public static string GetPerformanceLine(CheatConfig P_0)
	{
		UpdatePerformanceStrings(P_0);
		return F0055;
	}

	private static void UpdatePerformanceStrings(CheatConfig P_0)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F0057 && !string.IsNullOrEmpty(F0056))
		{
			return;
		}
		F0057 = realtimeSinceStartup + 0.35f;
		float num = ((FrameMs > 0.25f) ? (1000f / FrameMs) : 0f);
		float cheatTotalMs = CheatTotalMs;
		F0056 = $"{num:0} FPS ({FrameMs:0.1}ms)  |  Cheat {cheatTotalMs:0.2}ms " + $"[ESP {EspMs:0.2} · Chams {ChamsMs:0.2} · Wpn {WeaponMs:0.2} · Vis {VisualsMs:0.2} · Wld {WorldMs:0.2} · GUI {GuiMs:0.2}]";
		string text = "";
		try
		{
			int num2 = ((Display.main != null) ? Display.main.systemWidth : Screen.width);
			int num3 = ((Display.main != null) ? Display.main.systemHeight : Screen.height);
			if (Screen.width > num2 + 32 || Screen.height > num3 + 32)
			{
				text = $"Res {Screen.width}x{Screen.height} > {num2}x{num3}!  ";
			}
		}
		catch
		{
		}
		string text2 = ((QualitySettings.vSyncCount > 0 || GraphicsSettings.buffer) ? "VSync ON  " : "");
		string text3 = (((int)GraphicsSettings.planarReflectionQuality != 0) ? $"Planar={GraphicsSettings.planarReflectionQuality}  " : "");
		string text4 = ((P_0 != null && P_0.MotionBlurEnabled && P_0.Is3dFxAllowed) ? "MotionBlur Depth+MV ON" : "");
		string text5 = (text + text2 + text3 + text4).Trim();
		F0055 = ((text5.Length > 0) ? $"Frame {FrameMs:0.1}ms | Cheat {cheatTotalMs:0.2}ms | Alerts: {text5}" : $"Frame {FrameMs:0.1}ms | Cheat {cheatTotalMs:0.2}ms | No engine alerts");
	}

	public static void DrawPerformanceOverlay(CheatConfig P_0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || !P_0.HudPerfMonitor || !P_0.IsHudAllowed || (int)Event.current.type != 7)
		{
			return;
		}
		UpdatePerformanceStrings(P_0);
		UiTheme.EnsureStyles();
		if (UiTheme.F0385 != null)
		{
			F0049.text = F0056;
			float num = Mathf.Clamp(UiTheme.F0385.CalcSize(F0049).x + 22f, 240f, (float)Screen.width - 24f);
			float num2 = (float)Screen.height - 32f;
			if (P_0.Watermark && P_0.WatermarkCorner == 2)
			{
				num2 -= 30f;
			}
			if (P_0.HudInfoBar)
			{
				num2 -= 28f;
			}
			Rect val = UiTheme.PixelRect(14f, num2, num, 22f);
			UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.9f);
			Color val2;
			if (FrameMs <= 8.5f)
			{
				val2 = UiTheme.F0343;
			}
			else
			{
				val2 = ((FrameMs <= 16.7f) ? UiTheme.F0345 : UiTheme.F0344);
			}
			UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 8.5f, 5f, 5f), val2);
			UiTheme.DrawText(UiTheme.PixelRect(val.x + 17f, val.y, val.width - 22f, val.height), F0056, UiTheme.F0385, UiTheme.F0337);
		}
	}

	static PerformanceStats()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
	}
}
