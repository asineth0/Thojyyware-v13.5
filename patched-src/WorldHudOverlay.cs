using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

public class WorldHudOverlay
{
	private struct T0142
	{
		public float DistSqr;

		public Vector2 Dir;

		public Color Color;

		public bool Priority;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0143
	{
		public static readonly T0143 _003C_003E9 = new T0143();

		public static Comparison<T0142> _003C_003E9__77_0;

		internal int M1582(T0142 P_0, T0142 P_1)
		{
			if (P_0.Priority != P_1.Priority)
			{
				if (!P_0.Priority)
				{
					return 1;
				}
				return -1;
			}
			return P_0.DistSqr.CompareTo(P_1.DistSqr);
		}
	}

	private readonly CheatConfig F1337;

	private float F1338 = 60f;

	private float F1339;

	private int F1340;

	private readonly List<string> F1341 = new List<string>(12);

	private readonly List<string> F1342 = new List<string>(4);

	private readonly List<T0142> F1343 = new List<T0142>(32);

	private static readonly GUIContent F1344 = new GUIContent();

	private static readonly Dictionary<int, float> F1345 = new Dictionary<int, float>(128);

	private Rect F1346;

	private readonly float[] F1347 = new float[16];

	private float F1348;

	private bool F1349;

	private float F1350;

	private float F1351;

	private float F1352;

	private float F1353;

	private Vector3 F1354;

	private float F1355;

	private string F1356 = "";

	private int F1357;

	private bool F1358;

	private float F1359;

	private float F1360;

	private float F1361;

	private float F1362;

	private float F1363;

	private int F1364;

	private float F1365;

	private string F1366 = "";

	private string F1367 = "";

	private string F1368 = "";

	private int F1369;

	private float F1370 = 1f;

	private float F1371 = 1f;

	private float F1372 = 1f;

	private bool F1373;

	private Color F1374 = Color.white;

	private float F1375;

	private bool F1376;

	private int F1377;

	private string F1378 = "";

	private string F1379 = "";

	private float F1380;

	private float F1381 = 1f;

	private int F1382;

	private Color F1383 = Color.white;

	private float F1384;

	private float F1385;

	private float F1386 = 4f;

	private float F1387;

	private float F1388;

	private float F1389;

	private float F1390 = 0.02f;

	private UseableGun F1391;

	private bool F1392;

	private static readonly MethodInfo F1393 = typeof(UseableGun).GetMethod("CalculateSpreadAngleRadians", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);

	private static readonly MethodInfo F1394 = typeof(UseableGun).GetMethod("CalculateBulletGravity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1395 = typeof(UseableGun).GetField("lastShot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	public Action F1396;

	public float Fps => F1338;

	public WorldHudOverlay(CheatConfig P_0)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		F1337 = P_0;
	}

	public void TickWatermarkClick()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (F1337.Watermark && !(F1346.width <= 1f))
		{
			Event current = Event.current;
			bool flag = (PlayerUI.window != null && PlayerUI.window.showCursor) || (int)Cursor.lockState != 1;
			if ((((int)current.type == 0 && current.button == 0) & flag) && F1346.Contains(current.mousePosition))
			{
				F1396?.Invoke();
				current.Use();
			}
		}
	}

	public void DrawWorldOverlay(Camera P_0, PlayerInfoEsp P_1, PlayerCheats P_2, AimTargeting P_3, HitFeedback P_4 = null, TacticalSensors P_5 = null, bool P_6 = false, bool P_7 = false, AntiSpySystem P_8 = null, FreecamController P_9 = null, VehicleTools P_10 = null, AdminWatcher P_11 = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7)
		{
			return;
		}
		M1565();
		bool flag = !P_6 && F1337.IsHudAllowed;
		bool flag2 = !P_7 && F1337.IsEspAllowed;
		if (flag && F1337.Watermark)
		{
			M1572();
		}
		else
		{
			F1346 = Rect.zero;
			if (!flag)
			{
				F1358 = false;
			}
		}
		if (flag && F1337.AntiSpyHudBadge && P_8 != null)
		{
			M1558(P_8);
		}
		if (flag && F1337.VanishDetector && F1337.VanishHudAlert && P_11 != null && (P_11.VanishedCount > 0 || P_11.AdminCount > 0))
		{
			M1559(P_11);
		}
		if (flag && P_11 != null && P_11.IsSpectating)
		{
			M1560(P_11, P_9?.IsFreecamActive ?? false);
		}
		if (flag && P_9 != null && P_9.IsFreecamActive)
		{
			M1561(P_9);
		}
		if (flag && F1337.IsActive && F1337.VehicleFly && F1337.VehicleFlyHudBadge && P_10 != null)
		{
			M1562(P_10, P_9?.IsFreecamActive ?? false);
		}
		if (!F1337.IsActive)
		{
			return;
		}
		if ((Object)(object)P_0 != (Object)null)
		{
			GraphicsDraw.SetCamera(P_0);
			try
			{
				if (flag2)
				{
					if (P_2 != null && P_2.IsGrappling)
					{
						try
						{
							M1566(P_0, P_2.GrappleAnchor);
						}
						catch
						{
						}
					}
					if (F1337.OutOfFovArrows || (F1337.SoundEsp && F1337.SoundEspDirectionArrows))
					{
						try
						{
							M1568(P_0, P_1, P_5);
						}
						catch
						{
						}
					}
					if (F1337.TargetHud)
					{
						try
						{
							M1569(P_0, P_3);
						}
						catch
						{
						}
					}
					else
					{
						F1362 = 0f;
						F1363 = 0f;
						F1376 = false;
					}
					if (F1337.SilentAim && P_3 != null)
					{
						try
						{
							M1564(P_0, P_3);
						}
						catch
						{
						}
					}
					if (F1337.AimAssist && F1337.AimAssistShowFov && (!F1337.SilentAim || !F1337.SilentAimShowFov || Mathf.Abs(F1337.AimAssistFov - F1337.SilentAimFov) > 3f))
					{
						M1563();
					}
				}
				if (flag && F1337.Radar)
				{
					try
					{
						M1578(P_0, P_1, P_5, flag2);
					}
					catch
					{
					}
				}
			}
			finally
			{
				GraphicsDraw.ResetCamera();
			}
		}
		if (flag)
		{
			P_5?.M2199(P_6);
			if (F1337.KillfeedHud && P_4 != null)
			{
				M1573(P_4);
			}
			P_4?.M1259(P_6);
			if (F1337.Crosshair)
			{
				M1576(P_0, P_4);
			}
			if (F1337.BallisticScopeHud && (Object)(object)P_0 != (Object)null)
			{
				M1577(P_0);
			}
			if (F1337.ZombieAlert)
			{
				M1581();
			}
		}
	}

	public void DrawMenuPreview(bool P_0, AntiSpySystem P_1 = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7)
		{
			return;
		}
		M1565();
		if (P_0 || !F1337.IsHudAllowed)
		{
			F1346 = Rect.zero;
			return;
		}
		if (F1337.Watermark)
		{
			M1572();
		}
		else
		{
			F1346 = Rect.zero;
			F1358 = false;
		}
		if (F1337.AntiSpyHudBadge && P_1 != null)
		{
			M1558(P_1);
		}
		if (F1337.IsActive && F1337.Crosshair)
		{
			M1576(null, null);
		}
	}

	private void M1558(AntiSpySystem P_0)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.OnlineAdmins.Count;
		int totalSpiesBlocked = P_0.TotalSpiesBlocked;
		float num = Time.realtimeSinceStartup - P_0.LastSpyRealTime;
		bool flag = num >= 0f && num < 8f;
		string arg;
		if (F1337.AntiSpyEnabled)
		{
			arg = (P_0.HookInstalled ? "Anti-Spy" : "Anti-Spy (pending)");
		}
		else
		{
			arg = "Anti-Spy off";
		}
		string text = $"{arg} · {count} adm · {totalSpiesBlocked} blocked";
		if (flag)
		{
			text = text + " · " + P_0.LastModeUsed;
		}
		float num2 = M1571(UiTheme.F0385, text) + 24f;
		float num3 = ((F1337.Watermark && F1337.WatermarkCorner == 0) ? 42f : 12f);
		Rect val = UiTheme.PixelRect(12f, num3, num2, 21f);
		UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.9f);
		Color val2;
		if (F1337.AntiSpyEnabled)
		{
			val2 = ((flag || count > 0) ? UiTheme.F0344 : UiTheme.F0343);
		}
		else
		{
			val2 = UiTheme.F0345;
		}
		UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 8f, 5f, 5f), val2);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 17f, val.y, num2 - 22f, 21f), text, UiTheme.F0385, UiTheme.F0338);
	}

	private void M1559(AdminWatcher P_0)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		string text = ((P_0.VanishedCount > 0) ? $"VANISH ALERT · {P_0.VanishedCount} hidden · {P_0.AdminCount} adm" : $"ADMIN ONLINE · {P_0.AdminCount} detected");
		float num = M1571(UiTheme.F0385, text) + 26f;
		float num2 = ((F1337.Watermark && F1337.WatermarkCorner == 0) ? 42f : 12f);
		if (F1337.AntiSpyHudBadge)
		{
			num2 += 25f;
		}
		Rect val = UiTheme.PixelRect(12f, num2, num, 21f);
		UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.92f);
		Color val2 = ((P_0.VanishedCount > 0) ? UiTheme.F0344 : UiTheme.F0345);
		UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 8f, 5f, 5f), val2);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 17f, val.y, num - 22f, 21f), text, UiTheme.F0385, UiTheme.F0338);
	}

	private void M1560(AdminWatcher P_0, bool P_1)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		string text = "Spectating · " + P_0.SpectateTargetName + " · Scroll Zoom · END / ESC Stop";
		float num = M1571(UiTheme.F0385, text) + 26f;
		float num2 = (P_1 ? 38f : 12f);
		Rect val = UiTheme.PixelRect(((float)Screen.width - num) * 0.5f, num2, num, 21f);
		UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.92f);
		UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 8f, 5f, 5f), UiTheme.F0324);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 17f, val.y, num - 22f, 21f), text, UiTheme.F0385, UiTheme.F0338);
	}

	private void M1561(FreecamController P_0)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (F1337.FreecamMode == 1)
		{
			text = "Follow";
		}
		else
		{
			text = ((F1337.FreecamMode == 2) ? "Focus" : "Free");
		}
		string text2 = $"Freecam · {text} · {F1337.FreecamSpeed:0.#}x · FOV {F1337.FreecamFov:0} · {P_0.FreecamDistance:0.#}m";
		float num = M1571(UiTheme.F0385, text2) + 26f;
		Rect val = UiTheme.PixelRect(((float)Screen.width - num) * 0.5f, 12f, num, 21f);
		UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.9f);
		UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 8f, 5f, 5f), UiTheme.F0324);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 17f, val.y, num - 22f, 21f), text2, UiTheme.F0385, UiTheme.F0338);
	}

	private void M1562(VehicleTools P_0, bool P_1)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0.CarFlyActive && !P_0.CarFlyNotDriver)
		{
			return;
		}
		string text;
		Color val;
		if (P_0.CarFlyNotDriver)
		{
			text = "CarFly · Driver seat required";
			val = UiTheme.F0345;
		}
		else
		{
			string arg = (F1337.VehicleFlyNoclip ? "Noclip" : "Solid");
			string arg2;
			if (P_0.CarFlyLowFuelCap)
			{
				arg2 = $"No fuel cap ({P_0.CarFlyHorizCap:0.#} m/s)";
				val = UiTheme.F0345;
			}
			else if (P_0.CarFlyRecovSyncing)
			{
				arg2 = "Server sync";
				val = UiTheme.F0345;
			}
			else if (!P_0.CarFlyExitSafe)
			{
				arg2 = "Exit blocked · center in room";
				val = UiTheme.F0344;
			}
			else
			{
				arg2 = (P_0.CarFlyMpCapped ? "MP safe · Exit clear" : "Exit clear");
				val = UiTheme.F0343;
			}
			text = $"CarFly · {arg} · {P_0.CarFlyCurrentSpeed:0} m/s · {arg2}";
		}
		float num = M1571(UiTheme.F0385, text) + 26f;
		float num2 = (P_1 ? 38f : 12f);
		Rect val2 = UiTheme.PixelRect(((float)Screen.width - num) * 0.5f, num2, num, 21f);
		UiTheme.DrawStyleRect(val2, UiTheme.F0372, 0.9f);
		UiTheme.DrawDot(new Rect(val2.x + 8f, val2.y + 8f, 5f, 5f), val);
		UiTheme.DrawText(UiTheme.PixelRect(val2.x + 17f, val2.y, num - 22f, 21f), text, UiTheme.F0385, UiTheme.F0338);
	}

	private void M1563()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num = Mathf.Clamp(F1337.AimAssistFov, 15f, 350f);
		if (!GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			Color val2 = new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.16f);
			Color val3 = new Color(0.96f, 0.96f, 1f, 0.36f);
			GraphicsDraw.DrawCircleOutline(val, num, val2, 2.6f, 56);
			GraphicsDraw.DrawCircleOutline(val, num, val3, 1f, 56);
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1564(Camera P_0, AimTargeting P_1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		Vector2 val = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		bool flag = P_1.CanSilentAim();
		Vector2 val2 = P_1.LockedScreenPoint;
		Vector2 zero = Vector2.zero;
		bool flag2 = flag && P_1.HasTarget && GraphicsDraw.WorldToScreen(P_0, P_1.LockedWorldPoint, out zero);
		if (flag2)
		{
			val2 = zero;
		}
		bool flag3 = (((F1337.SilentAimShowTarget & flag) && P_1.HasTarget) & flag2) && GraphicsDraw.IsPointOnScreen(val2);
		F1384 = Mathf.Lerp(F1384, flag3 ? 1f : 0f, 1f - Mathf.Exp((0f - num) * (flag3 ? 20f : 14f)));
		F1385 = Mathf.Lerp(F1385, flag ? 1f : 0f, 1f - Mathf.Exp((0f - num) * 14f));
		float num2 = (flag3 ? Mathf.Clamp01(0.25f + F1384 * 0.75f) : 0f);
		Color val3 = ((flag3 && P_1.LockedIsPinned) ? UiTheme.F0345 : UiTheme.F0324);
		Color val4 = new Color(0.97f, 0.97f, 0.99f, 1f);
		if (!(F1337.SilentAimShowFov | flag3) || !GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			if (F1337.SilentAimShowFov)
			{
				float num3 = Mathf.Clamp(F1337.SilentAimFov, 15f, 650f);
				Color val5 = Color.Lerp(new Color(1f, 1f, 1f, 0.09f + 0.05f * F1385), new Color(val3.r, val3.g, val3.b, 0.28f), F1384);
				GraphicsDraw.DrawCircleOutline(val, num3, val5, 1f, 64);
			}
			if (!flag3)
			{
				return;
			}
			Vector2 val6 = val2 - val;
			float magnitude = val6.magnitude;
			if (magnitude > 24f)
			{
				Vector2 val7 = val6 / magnitude;
				Vector2 val8 = val + val7 * 12f;
				Vector2 val9 = val2 - val7 * 9f;
				Vector2 val10 = val9 - val8;
				if (val10.sqrMagnitude > 4f)
				{
					Color val11 = Color.Lerp(val4, val3, 0.25f);
					val11.a = 0.2f * num2;
					GraphicsDraw.DrawLineGl(val8, val9, val11, 1f);
				}
			}
			float num4 = Mathf.Lerp(8.5f, 6f, F1384);
			GraphicsDraw.DrawCircleOutline(val2, num4, new Color(val3.r, val3.g, val3.b, 0.62f * num2), 1f, 24);
			GraphicsDraw.FillCircleGl(val2, 1.8f, new Color(val4.r, val4.g, val4.b, 0.9f * num2));
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1565()
	{
		F1340++;
		F1339 += Time.unscaledDeltaTime;
		if (F1339 >= 0.4f)
		{
			F1338 = (float)F1340 / F1339;
			F1340 = 0;
			F1339 = 0f;
		}
	}

	private static void M1566(Camera P_0, Vector3 P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (GraphicsDraw.WorldToScreen(P_0, P_1, out var val))
		{
			Vector2 val2 = new Vector2((float)Screen.width * 0.62f, (float)Screen.height * 0.96f);
			GraphicsDraw.DrawLine(val2, val, new Color(0f, 0f, 0f, 0.45f), 3f);
			GraphicsDraw.DrawLine(val2, val, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.88f), 1.6f);
			Vector2 val3 = val + new Vector2(0f, -6f);
			Vector2 val4 = val + new Vector2(6f, 0f);
			Vector2 val5 = val + new Vector2(0f, 6f);
			Vector2 val6 = val + new Vector2(-6f, 0f);
			GraphicsDraw.DrawLine(val3, val4, UiTheme.F0337, 1.5f);
			GraphicsDraw.DrawLine(val4, val5, UiTheme.F0337, 1.5f);
			GraphicsDraw.DrawLine(val5, val6, UiTheme.F0337, 1.5f);
			GraphicsDraw.DrawLine(val6, val3, UiTheme.F0337, 1.5f);
		}
	}

	private static bool M1567(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, float P_4, float P_5, float P_6)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Dot(P_0, P_1);
		if (num <= 0.1f)
		{
			return false;
		}
		float num2 = 1f / num;
		float num3 = Vector3.Dot(P_0, P_2) * num2 / Mathf.Max(0.05f, P_5);
		float num4 = Vector3.Dot(P_0, P_3) * num2 / Mathf.Max(0.05f, P_4);
		float num5 = 1f - P_6 * 2f;
		if (Mathf.Abs(num3) <= num5)
		{
			return Mathf.Abs(num4) <= num5;
		}
		return false;
	}

	private void M1568(Camera P_0, PlayerInfoEsp P_1, TacticalSensors P_2 = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Player.LocalPlayer == (Object)null)
		{
			return;
		}
		F1343.Clear();
		Vector3 position = ((Component)P_0).transform.position;
		Vector3 forward = ((Component)P_0).transform.forward;
		Vector3 right = ((Component)P_0).transform.right;
		Vector3 up = ((Component)P_0).transform.up;
		float num = Mathf.Tan(Mathf.Clamp(P_0.fieldOfView, 15f, 140f) * 0.5f * ((float)Math.PI / 180f));
		float num2 = num * Mathf.Max(0.5f, P_0.aspect);
		float num3 = Mathf.Clamp(F1337.OutOfFovRange, 15f, 250f);
		float num4 = num3 * num3;
		float num5 = ((Component)P_0).transform.eulerAngles.y * ((float)Math.PI / 180f);
		float num6 = Mathf.Cos(num5);
		float num7 = Mathf.Sin(num5);
		if (F1337.OutOfFovArrows && ZombieManager.regions != null)
		{
			for (int i = 0; i < ZombieManager.regions.Length; i++)
			{
				ZombieRegion val = ZombieManager.regions[i];
				if (((val != null) ? val.zombies : null) == null)
				{
					continue;
				}
				for (int j = 0; j < val.zombies.Count; j++)
				{
					Zombie val2 = val.zombies[j];
					if ((Object)(object)val2 == (Object)null || val2.isDead || (Object)(object)((Component)val2).transform == (Object)null)
					{
						continue;
					}
					bool flag = val2.isBoss || val2.isMega || val2.isHunting || (int)val2.speciality != 1;
					if (F1337.OutOfFovSpecialOnly && !flag)
					{
						continue;
					}
					Vector3 val3 = ((Component)val2).transform.position + Vector3.up * 1f - position;
					float sqrMagnitude = val3.sqrMagnitude;
					if (!(sqrMagnitude > num4) && !(sqrMagnitude < 1.5f) && !M1567(val3, forward, right, up, num, num2, 0.06f))
					{
						Vector2 dir = new Vector2(val3.x * num6 - val3.z * num7, 0f - (val3.x * num7 + val3.z * num6));
						if (!(dir.sqrMagnitude < 0.0001f))
						{
							dir.Normalize();
							F1343.Add(new T0142
							{
								DistSqr = sqrMagnitude,
								Dir = dir,
								Color = PlayerInfoEsp.GetZombieColor(val2),
								Priority = flag
							});
						}
					}
				}
			}
		}
		if (F1337.OutOfFovArrows && F1337.PlayerEsp)
		{
			Color val4 = UiTheme.M0468(F1337.PlayerColorIdx);
			if (Provider.clients != null)
			{
				for (int k = 0; k < Provider.clients.Count; k++)
				{
					SteamPlayer val5 = Provider.clients[k];
					if ((Object)(object)((val5 != null) ? val5.player : null) == (Object)null || (Object)(object)val5.player == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val5.player).transform == (Object)null || ((Object)(object)val5.player.life != (Object)null && val5.player.life.isDead))
					{
						continue;
					}
					bool flag2 = AdminWatcher.M1611(Player.LocalPlayer, val5.player);
					if (F1337.PlayerEspIgnoreGroup & flag2)
					{
						continue;
					}
					Vector3 position2 = ((Component)val5.player).transform.position;
					Vector3 val6 = position2 - PlayerManager.CulledPosition;
					if (val6.sqrMagnitude < 4f)
					{
						continue;
					}
					Vector3 val7 = position2 + Vector3.up * 1.1f - position;
					float sqrMagnitude2 = val7.sqrMagnitude;
					if (sqrMagnitude2 > num4 || sqrMagnitude2 < 1.5f || M1567(val7, forward, right, up, num, num2, 0.06f))
					{
						continue;
					}
					Vector2 dir2 = new Vector2(val7.x * num6 - val7.z * num7, 0f - (val7.x * num7 + val7.z * num6));
					if (dir2.sqrMagnitude < 0.0001f)
					{
						continue;
					}
					dir2.Normalize();
					Color color = val4;
					if (F1337.PlayerEspShowRelations)
					{
						int relationKind = F1337.GetRelationKind(AdminWatcher.M1612(val5, val5.player));
						if (relationKind == 1)
						{
							color = new Color(0.2f, 0.92f, 0.56f);
						}
						else if (flag2)
						{
							color = new Color(0.24f, 0.78f, 0.98f);
						}
						else if (relationKind == 2)
						{
							color = new Color(0.98f, 0.22f, 0.34f);
						}
					}
					F1343.Add(new T0142
					{
						DistSqr = sqrMagnitude2,
						Dir = dir2,
						Color = color,
						Priority = true
					});
				}
			}
		}
		if (F1337.OutOfFovArrows && F1337.NpcEsp && P_1 != null)
		{
			P_1.RefreshNpcs();
			Color color2 = UiTheme.M0468(F1337.NpcColorIdx);
			IReadOnlyList<InteractableObjectNPC> activeNpcs = P_1.ActiveNpcs;
			for (int l = 0; l < activeNpcs.Count; l++)
			{
				InteractableObjectNPC val8 = activeNpcs[l];
				if ((Object)(object)val8 == (Object)null || (Object)(object)((Component)val8).transform == (Object)null || !((Component)val8).gameObject.activeInHierarchy)
				{
					continue;
				}
				Vector3 val9 = ((Component)val8).transform.position + Vector3.up * 1.1f - position;
				float sqrMagnitude3 = val9.sqrMagnitude;
				if (!(sqrMagnitude3 > num4) && !(sqrMagnitude3 < 1.5f) && !M1567(val9, forward, right, up, num, num2, 0.06f))
				{
					Vector2 dir3 = new Vector2(val9.x * num6 - val9.z * num7, 0f - (val9.x * num7 + val9.z * num6));
					if (!(dir3.sqrMagnitude < 0.0001f))
					{
						dir3.Normalize();
						F1343.Add(new T0142
						{
							DistSqr = sqrMagnitude3,
							Dir = dir3,
							Color = color2,
							Priority = false
						});
					}
				}
			}
		}
		if (F1337.SoundEsp && F1337.SoundEspDirectionArrows && P_2 != null)
		{
			IReadOnlyList<TacticalSensors.T0187> activeSoundPings = P_2.ActiveSoundPings;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Vector3 position3 = ((Component)Player.LocalPlayer).transform.position;
			float num8 = Mathf.Max(F1337.SoundEspRange, 180f);
			for (int m = 0; m < activeSoundPings.Count; m++)
			{
				TacticalSensors.T0187 t = activeSoundPings[m];
				if (TacticalSensors.M2197(position3, in t, realtimeSinceStartup, F1337.SoundEspRange) < 0.08f)
				{
					continue;
				}
				Vector3 val10 = t.Pos + Vector3.up * 0.7f - position;
				float sqrMagnitude4 = val10.sqrMagnitude;
				if (!(sqrMagnitude4 < 2f) && !(sqrMagnitude4 > num8 * num8) && !M1567(val10, forward, right, up, num, num2, 0.06f))
				{
					Vector2 dir4 = new Vector2(val10.x * num6 - val10.z * num7, 0f - (val10.x * num7 + val10.z * num6));
					if (!(dir4.sqrMagnitude < 0.0001f))
					{
						dir4.Normalize();
						F1343.Add(new T0142
						{
							DistSqr = sqrMagnitude4,
							Dir = dir4,
							Color = t.Color,
							Priority = (t.Category == TacticalSensors.T0186.F1901)
						});
					}
				}
			}
		}
		if (F1343.Count == 0)
		{
			return;
		}
		F1343.Sort((T0142 t3, T0142 t4) => (t3.Priority != t4.Priority) ? ((!t3.Priority) ? 1 : (-1)) : t3.DistSqr.CompareTo(t4.DistSqr));
		Vector2 val11 = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num9 = Mathf.Clamp(F1337.OutOfFovRadius, 65f, (float)Mathf.Min(Screen.width, Screen.height) * 0.42f);
		int num10 = Mathf.Min(F1343.Count, 10);
		if (!GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			for (int num11 = 0; num11 < num10; num11++)
			{
				T0142 t2 = F1343[num11];
				float num12 = Mathf.Sqrt(t2.DistSqr);
				float num13 = 1f - Mathf.Clamp01(num12 / num3);
				float num14 = Mathf.Lerp(0.28f, t2.Priority ? 0.92f : 0.72f, num13);
				Vector2 dir5 = t2.Dir;
				Vector2 val12 = new Vector2(0f - dir5.y, dir5.x);
				float num15 = (t2.Priority ? 9.5f : 7.5f);
				float num16 = (t2.Priority ? 6f : 4.8f);
				Vector2 val13 = val11 + dir5 * num9;
				Vector2 val14 = val13 - dir5 * num15 + val12 * num16;
				Vector2 val15 = val13 - dir5 * num15 - val12 * num16;
				Color val16 = new Color(0f, 0f, 0f, num14 * 0.38f);
				Color val17 = new Color(t2.Color.r, t2.Color.g, t2.Color.b, num14);
				GraphicsDraw.DrawLineGl(val13 + Vector2.one, val14 + Vector2.one, val16, 1.6f);
				GraphicsDraw.DrawLineGl(val13 + Vector2.one, val15 + Vector2.one, val16, 1.6f);
				GraphicsDraw.DrawLineGl(val13, val14, val17, 1.5f);
				GraphicsDraw.DrawLineGl(val13, val15, val17, 1.5f);
			}
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1569(Camera P_0, AimTargeting P_1 = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		int num2 = 0;
		string f = "";
		string f2 = "";
		float num3 = 0f;
		float num4 = 1f;
		int f3 = 0;
		Color f4 = UiTheme.F0324;
		bool flag3;
		if (F1337.SilentAim && P_1 != null && P_1.CanSilentAim() && P_1.GetLockInfo(out num2, out f, out num3, out num4, out f3, out var flag, out var flag2))
		{
			flag3 = true;
			if (flag)
			{
				f4 = UiTheme.F0345;
			}
			else
			{
				f4 = (flag2 ? UiTheme.F0344 : UiTheme.F0324);
			}
		}
		else
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if ((Object)(object)P_0 != (Object)null && realtimeSinceStartup >= F1375)
			{
				F1375 = realtimeSinceStartup + 0.04f;
				F1376 = M1570(P_0, out F1377, out F1378, out F1379, out F1380, out F1381, out F1382, out F1383);
			}
			flag3 = (Object)(object)P_0 != (Object)null && F1376;
			if (flag3)
			{
				num2 = F1377;
				f = F1378;
				f2 = F1379;
				num3 = F1380;
				num4 = F1381;
				f3 = F1382;
				f4 = F1383;
			}
		}
		if (flag3)
		{
			F1363 = Time.realtimeSinceStartup + 0.26f;
			F1366 = f;
			F1367 = f2;
			F1369 = f3;
			F1374 = f4;
			if (num3 < -1.5f)
			{
				F1373 = true;
				F1370 = 1f;
				F1368 = "N/A";
			}
			else if (num3 < 0f)
			{
				F1373 = false;
				float num5 = Mathf.Clamp(0f - num3, 1f, 100f);
				F1370 = Mathf.Clamp01(num5 / Mathf.Max(1f, num4));
				F1368 = $"~{Mathf.RoundToInt(F1370 * 100f)}%";
			}
			else
			{
				F1373 = false;
				F1370 = ((num4 > 0.01f) ? Mathf.Clamp01(num3 / num4) : 0f);
				F1368 = $"{Mathf.RoundToInt(F1370 * 100f)}%";
			}
			if (num2 != F1364)
			{
				F1364 = num2;
				F1365 = 1f;
				F1371 = F1370;
				F1372 = F1370;
			}
		}
		bool flag4 = flag3 || Time.realtimeSinceStartup < F1363;
		F1362 = Mathf.Lerp(F1362, flag4 ? 1f : 0f, 1f - Mathf.Exp((0f - num) * (flag4 ? 18f : 13f)));
		F1365 = Mathf.Lerp(F1365, 0f, 1f - Mathf.Exp((0f - num) * 16f));
		if (F1362 < 0.015f)
		{
			F1362 = 0f;
			return;
		}
		F1371 = Mathf.Lerp(F1371, F1370, 1f - Mathf.Exp((0f - num) * 16f));
		if (F1372 > F1371)
		{
			F1372 = Mathf.Lerp(F1372, F1371, 1f - Mathf.Exp((0f - num) * 5.2f));
		}
		else
		{
			F1372 = F1371;
		}
		float num6 = F1362 * F1362 * (3f - 2f * F1362);
		float num7 = (1f - num6) * 6f - F1365 * 1.5f;
		float num8;
		float num9;
		if (F1337.TargetHudPosition == 1)
		{
			num8 = (float)Screen.width * 0.5f - 96f;
			num9 = 48f - num7;
		}
		else if (F1337.TargetHudPosition == 2)
		{
			num8 = (float)Screen.width * 0.5f + 40f + num7;
			num9 = (float)Screen.height * 0.5f - 19f;
		}
		else
		{
			num8 = (float)Screen.width * 0.5f - 96f;
			num9 = (float)Screen.height * 0.575f + num7;
		}
		Rect val = UiTheme.PixelRect(num8, num9, 192f, 38f);
		Color color = GUI.color;
		GUI.color = new Color(1f, 1f, 1f, F1362);
		UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.92f);
		GUI.color = color;
		Color val2 = new Color(F1374.r, F1374.g, F1374.b, F1362);
		UiTheme.DrawDot(new Rect(val.x + 10f, val.y + 10f, 5.5f, 5.5f), val2);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 20f, val.y + 5f, 128f, 16f), F1366, UiTheme.F0380, new Color(UiTheme.F0337.r, UiTheme.F0337.g, UiTheme.F0337.b, F1362));
		UiTheme.DrawText(UiTheme.PixelRect(val.xMax - 44f, val.y + 5f, 34f, 16f), F1369 + "m", UiTheme.F0386, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, F1362));
		float num10 = val.x + 10f;
		float num11 = val.y + 26f;
		float num12 = val.width - 52f;
		GraphicsDraw.FillRect(num10, num11, num12, 3f, new Color(1f, 1f, 1f, 0.09f * F1362));
		if (F1372 > F1371 + 0.005f)
		{
			GraphicsDraw.FillRect(num10, num11, num12 * F1372, 3f, new Color(0.95f, 0.42f, 0.38f, 0.55f * F1362));
		}
		Color val3 = (Color)(F1373 ? new Color(0.56f, 0.64f, 0.78f, 0.62f * F1362) : Color.Lerp(UiTheme.F0344, UiTheme.F0343, F1371));
		val3.a = (F1373 ? 0.62f : 0.92f) * F1362;
		if (F1371 > 0.005f)
		{
			GraphicsDraw.FillRect(num10, num11, Mathf.Max(2f, num12 * F1371), 3f, val3);
		}
		UiTheme.DrawText(UiTheme.PixelRect(val.xMax - 38f, val.y + 20f, 28f, 14f), F1368, UiTheme.F0386, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, F1362));
	}

	private bool M1570(Camera P_0, out int P_1, out string P_2, out string P_3, out float P_4, out float P_5, out int P_6, out Color P_7)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		P_1 = 0;
		P_2 = "";
		P_3 = "";
		P_4 = 0f;
		P_5 = 1f;
		P_6 = 0;
		P_7 = UiTheme.F0324;
		Vector3 position = ((Component)P_0).transform.position;
		Vector3 forward = ((Component)P_0).transform.forward;
		float num = Mathf.Clamp(F1337.TargetHudRange, 20f, 450f);
		float num2 = num * num;
		float num3 = float.MaxValue;
		Player val = null;
		Zombie val2 = null;
		if (Provider.clients != null && (Object)(object)Player.LocalPlayer != (Object)null)
		{
			float num4 = Mathf.Max(num, F1337.PlayerMaxDistance);
			float num5 = num4 * num4;
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val3 = Provider.clients[i];
				if ((Object)(object)((val3 != null) ? val3.player : null) == (Object)null || (Object)(object)val3.player == (Object)(object)Player.LocalPlayer || (Object)(object)val3.player.life == (Object)null || val3.player.life.isDead)
				{
					continue;
				}
				Vector3 val4 = ((Component)val3.player).transform.position - PlayerManager.CulledPosition;
				if (val4.sqrMagnitude < 4f)
				{
					continue;
				}
				Vector3 val5 = ((Component)val3.player).transform.position + Vector3.up * 1.15f - position;
				float sqrMagnitude = val5.sqrMagnitude;
				if (sqrMagnitude > num5 || sqrMagnitude < 0.2f)
				{
					continue;
				}
				float num6 = Mathf.Sqrt(sqrMagnitude);
				float num7 = Vector3.Dot(forward, val5 / num6);
				if (!(num7 < 0.9968f))
				{
					float num8 = (1f - num7) * 1200f + num6 * 0.015f;
					if (num8 < num3)
					{
						num3 = num8;
						val = val3.player;
						val2 = null;
					}
				}
			}
		}
		int j;
		if ((F1337.ZombieEsp || F1337.SilentAimZombies) && ZombieManager.regions != null)
		{
			ZombieRegion[] regions = ZombieManager.regions;
			for (j = 0; j < regions.Length; j++)
			{
				ZombieRegion val6 = regions[j];
				if (((val6 != null) ? val6.zombies : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val6.zombies.Count; k++)
				{
					Zombie val7 = val6.zombies[k];
					if ((Object)(object)val7 == (Object)null || val7.isDead || (Object)(object)((Component)val7).transform == (Object)null || !((Component)val7).gameObject.activeInHierarchy)
					{
						continue;
					}
					Vector3 val8 = ((Component)val7).transform.position + Vector3.up * (PlayerInfoEsp.GetZombieBoxHeight(val7) * 0.58f) - position;
					float sqrMagnitude2 = val8.sqrMagnitude;
					if (sqrMagnitude2 > num2 || sqrMagnitude2 < 0.2f)
					{
						continue;
					}
					float num9 = Mathf.Sqrt(sqrMagnitude2);
					float num10 = Vector3.Dot(forward, val8 / num9);
					if (!(num10 < 0.9968f))
					{
						float num11 = (1f - num10) * 1200f + num9 * 0.015f;
						if (num11 < num3)
						{
							num3 = num11;
							val = null;
							val2 = val7;
						}
					}
				}
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			P_1 = ((Object)val).GetInstanceID();
			SteamPlayerID val9 = (((Object)(object)val.channel != (Object)null && val.channel.owner != null) ? val.channel.owner.playerID : null);
			string text = ((val9 != null) ? val9.characterName : "Player");
			P_2 = (string.IsNullOrEmpty(text) ? "Player" : text);
			int relationKind = F1337.GetRelationKind(AdminWatcher.M1612(val.channel?.owner, val));
			bool flag = AdminWatcher.M1611(Player.LocalPlayer, val);
			string text2;
			if (relationKind == 1)
			{
				text2 = "[FRIEND]";
			}
			else if (flag)
			{
				text2 = "[GROUP]";
			}
			else
			{
				text2 = ((relationKind == 2) ? "[KOS]" : null);
			}
			string text3 = text2;
			if (text3 == null)
			{
				PlayerEquipment equipment = val.equipment;
				text3 = ((((equipment != null) ? equipment.asset : null) != null) ? val.equipment.asset.itemName : "Player");
			}
			P_3 = text3;
			float num12;
			if ((Object)(object)val.life != (Object)null && ((Object)(object)val == (Object)(object)Player.LocalPlayer || WorldState.InSingleplayerWorld || Provider.isServer || val.life.health > 0))
			{
				P_4 = (int)val.life.health;
			}
			else if ((Object)(object)val.life == (Object)null)
			{
				P_4 = 100f;
			}
			else if (HitFeedback.M1209(val, out num12, out j))
			{
				P_4 = 0f - Mathf.Clamp(num12, 1f, 100f);
			}
			else
			{
				P_4 = -2f;
			}
			P_5 = 100f;
			P_6 = Mathf.RoundToInt(Vector3.Distance(position, ((Component)val).transform.position));
			P_7 = (Color)((relationKind == 1) ? new Color(0.2f, 0.92f, 0.56f) : (flag ? new Color(0.24f, 0.78f, 0.98f) : ((relationKind == 2) ? new Color(0.98f, 0.22f, 0.34f) : UiTheme.M0468(F1337.PlayerColorIdx))));
			return true;
		}
		if ((Object)(object)val2 != (Object)null)
		{
			P_1 = ((Object)val2).GetInstanceID();
			P_2 = PlayerInfoEsp.GetZombieName(val2).Replace(" !", "").Replace(" [RAD]", "");
			if (val2.isBoss)
			{
				P_3 = "Boss Threat";
			}
			else if (val2.isMega)
			{
				P_3 = "Mega Threat";
			}
			else if (val2.isRadioactive)
			{
				P_3 = "Radioactive";
			}
			else
			{
				P_3 = (val2.isHunting ? "Pursuing" : "Idle");
			}
			P_4 = val2.GetHealth();
			P_5 = Mathf.Max(1f, val2.GetMaxHealth());
			P_6 = Mathf.RoundToInt(Vector3.Distance(position, ((Component)val2).transform.position));
			P_7 = PlayerInfoEsp.GetZombieColor(val2);
			return true;
		}
		return false;
	}

	private static float M1571(GUIStyle P_0, string P_1)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_1))
		{
			return 0f;
		}
		int key = ((((object)P_0)?.GetHashCode() ?? 0) * 397) ^ StringComparer.Ordinal.GetHashCode(P_1);
		if (F1345.TryGetValue(key, out var value))
		{
			return value;
		}
		if (F1345.Count >= 512)
		{
			F1345.Clear();
		}
		F1344.text = P_1;
		float num = Mathf.Ceil(P_0.CalcSize(F1344).x);
		F1345[key] = num;
		return num;
	}

	private void M1572()
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		F1341.Clear();
		F1342.Clear();
		string text = (string.IsNullOrWhiteSpace(F1337.WatermarkUser) ? "" : F1337.WatermarkUser.Trim());
		if (!string.IsNullOrEmpty(text))
		{
			F1342.Add(text);
		}
		string text2;
		if (F1337.MenuEnabled)
		{
			text2 = (string.IsNullOrWhiteSpace(F1337.WatermarkStatus) ? "" : F1337.WatermarkStatus.Trim());
		}
		else
		{
			text2 = "PAUSED";
		}
		if (!string.IsNullOrEmpty(text2) && F1337.WatermarkStyle != 2)
		{
			F1342.Add(text2);
		}
		if (F1337.MenuEnabled && F1337.WatermarkStyle != 2)
		{
			if (F1337.WatermarkShowFps)
			{
				F1342.Add($"{Mathf.RoundToInt(F1338)} FPS");
			}
			if (F1337.WatermarkShowCoords && (Object)(object)Player.LocalPlayer != (Object)null)
			{
				Vector3 position = ((Component)Player.LocalPlayer).transform.position;
				F1342.Add($"{position.x:0}, {position.z:0}");
			}
			if (F1337.WatermarkShowMods)
			{
				bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
				if (inSingleplayerWorld && F1337.GodMode)
				{
					F1341.Add("God");
				}
				if (inSingleplayerWorld && F1337.Fly)
				{
					F1341.Add("Fly");
				}
				if (F1337.SilentAim)
				{
					F1341.Add("Silent");
				}
				if (inSingleplayerWorld && F1337.GrapplingHook)
				{
					F1341.Add("Grapple");
				}
				if (inSingleplayerWorld && F1337.JesusMode)
				{
					F1341.Add("WaterWalk");
				}
				if (inSingleplayerWorld && F1337.BuildAnywhere)
				{
					F1341.Add("FreeBuild");
				}
				if (F1337.PanoramaSkybox)
				{
					F1341.Add(F1337.PanoramaName);
				}
				else if (F1337.CustomGradSky)
				{
					F1341.Add("Gradient Sky");
				}
				else if (F1337.CustomSkybox)
				{
					F1341.Add(F1337.SkyboxName);
				}
				if (F1337.NoRecoil)
				{
					F1341.Add("NoRecoil");
				}
				if (inSingleplayerWorld && F1337.RapidFire)
				{
					F1341.Add("Rapid");
				}
				if (inSingleplayerWorld && F1337.InfiniteAmmo)
				{
					F1341.Add("Ammo");
				}
				if (inSingleplayerWorld && F1337.OneHitKillPvE)
				{
					F1341.Add("1-Hit");
				}
				if (inSingleplayerWorld && !Mathf.Approximately(F1337.TimeScale, 1f))
				{
					F1341.Add($"{F1337.TimeScale:0.0}x");
				}
				if (F1341.Count > 4)
				{
					int num2 = F1341.Count - 3;
					F1341.RemoveRange(3, F1341.Count - 3);
					F1341.Add("+" + num2);
				}
				if (F1341.Count > 0)
				{
					F1342.Add(string.Join(", ", F1341));
				}
			}
		}
		float num3 = M1571(UiTheme.F0380, "thojyy.cc");
		float num4 = 32f + num3 + 10f;
		int num5 = Mathf.Min(F1342.Count, F1347.Length);
		for (int i = 0; i < num5; i++)
		{
			F1347[i] = M1571(UiTheme.F0385, F1342[i]);
			num4 += 15f + F1347[i];
		}
		float num6 = ((F1337.WatermarkCorner == 2 || F1337.WatermarkCorner == 3) ? ((float)Screen.height - 25f - 12f) : 12f);
		if (F1337.WatermarkCorner == 1 && F1337.IsActive && F1337.Radar)
		{
			num6 += F1337.RadarSize + 8f;
		}
		if (!F1358)
		{
			F1358 = true;
			F1361 = num4;
			F1360 = num6;
			F1359 = ((F1337.WatermarkCorner == 1 || F1337.WatermarkCorner == 3) ? ((float)Screen.width - num4 - 12f) : 12f);
		}
		else
		{
			float num7 = 1f - Mathf.Exp((0f - num) * 18f);
			F1361 = Mathf.Lerp(F1361, num4, num7);
			F1360 = Mathf.Lerp(F1360, num6, num7);
			float num8 = ((F1337.WatermarkCorner == 1 || F1337.WatermarkCorner == 3) ? ((float)Screen.width - F1361 - 12f) : 12f);
			F1359 = Mathf.Lerp(F1359, num8, num7);
			if (Mathf.Abs(F1361 - num4) < 0.4f)
			{
				F1361 = num4;
			}
			if (Mathf.Abs(F1360 - num6) < 0.4f)
			{
				F1360 = num6;
			}
			if (Mathf.Abs(F1359 - num8) < 0.4f)
			{
				F1359 = num8;
			}
		}
		Rect val = (F1346 = UiTheme.PixelRect(F1359, F1360, F1361, 25f));
		GUIStyle val2 = ((F1337.WatermarkStyle == 1) ? UiTheme.F0373 : UiTheme.F0372);
		UiTheme.DrawStyleRect(val, val2);
		GraphicsDraw.FillRect(val.x + 8f, val.y, Mathf.Max(6f, val.width - 16f), 1f, new Color(1f, 1f, 1f, 0.08f));
		GUI.BeginClip(val);
		try
		{
			Color val3 = (F1337.MenuEnabled ? UiTheme.F0324 : UiTheme.F0345);
			float num9 = 10f;
			Texture2D val4 = EmbeddedAssetStore.LoadLogo(F1337.UiLogoIndex);
			if ((Object)(object)val4 != (Object)null)
			{
				Color color = GUI.color;
				GUI.color = ((F1337.UiLogoTintMode == 1) ? val3 : ((F1337.UiLogoTintMode == 2) ? UiTheme.F0337 : Color.white));
				GUI.DrawTexture(new Rect(num9, 4.5f, 15f, 15f), (Texture)(object)val4, (ScaleMode)2);
				GUI.color = color;
			}
			else
			{
				UiTheme.DrawIcon(new Rect(num9, 6f, 13f, 13f), UiTextureLibrary.F0058, val3);
			}
			num9 += 20f;
			UiTheme.DrawText(UiTheme.PixelRect(num9, 0f, num3 + 4f, 25f), "thojyy.cc", UiTheme.F0380, UiTheme.F0337);
			num9 += num3 + 8f;
			Color val5 = new Color(1f, 1f, 1f, 0.08f);
			for (int j = 0; j < num5; j++)
			{
				GraphicsDraw.FillRect(Mathf.Round(num9), 6.5f, 1f, 12f, val5);
				num9 += 7f;
				Color val6;
				if (!F1337.MenuEnabled && F1342[j] == "PAUSED")
				{
					val6 = UiTheme.F0345;
				}
				else
				{
					val6 = ((j != 0 || string.IsNullOrEmpty(text)) ? UiTheme.F0339 : UiTheme.F0338);
				}
				UiTheme.DrawText(UiTheme.PixelRect(num9, 0f, F1347[j] + 4f, 25f), F1342[j], UiTheme.F0385, val6);
				num9 += F1347[j] + 8f;
			}
		}
		finally
		{
			GUI.EndClip();
		}
	}

	private void M1573(HitFeedback P_0)
	{
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HitFeedback.T0094> recentKills = P_0.RecentKills;
		if (recentKills == null || recentKills.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = 12f;
		if (F1337.Radar)
		{
			num += F1337.RadarSize + 10f;
		}
		if (F1337.Watermark && F1337.WatermarkCorner == 1)
		{
			num += 34f;
		}
		int num2 = 0;
		int num3 = recentKills.Count - 1;
		while (num3 >= 0 && num2 < 5)
		{
			HitFeedback.T0094 t = recentKills[num3];
			float num4 = realtimeSinceStartup - t.SpawnTime;
			if (!(num4 < 0f) && !(num4 > 4.6f))
			{
				float num5 = Mathf.Clamp01(num4 / 0.18f);
				float num6 = 1f - Mathf.Pow(1f - num5, 3f);
				float num7 = ((num4 > 3.85f) ? Mathf.Clamp01(1f - (num4 - 3.85f) / 0.75f) : 1f);
				float num8 = num7 * num7 * (3f - 2f * num7);
				float num9 = Mathf.Clamp01(num4 / 0.14f) * num8;
				if (!(num9 <= 0.02f))
				{
					string text = (string.IsNullOrEmpty(t.Weapon) ? "Weapon" : t.Weapon);
					string text2 = (string.IsNullOrEmpty(t.Victim) ? "Player" : t.Victim);
					string text3 = (t.Headshot ? "HS" : "");
					string text4 = $"{t.Distance}m";
					float num10 = M1571(UiTheme.F0385, text);
					float num11 = 14f;
					float num12 = M1571(UiTheme.F0380, text2);
					float num13 = (t.Headshot ? (M1571(UiTheme.F0385, text3) + 6f) : 0f);
					float num14 = M1571(UiTheme.F0385, text4);
					float num15 = Mathf.Clamp(16f + num10 + num11 + num12 + num13 + 10f + num14 + 10f, 170f, 360f);
					float num16 = (1f - num6) * 24f + (1f - num8) * 12f;
					Rect val = UiTheme.PixelRect((float)Screen.width - 12f - num15 + num16, num, num15, 24f);
					Color color = GUI.color;
					GUI.color = new Color(1f, 1f, 1f, num9);
					UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.92f);
					Color val2 = (t.Headshot ? UiTheme.F0344 : UiTheme.F0324);
					UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 9.5f, 5f, 5f), new Color(val2.r, val2.g, val2.b, num9));
					float num17 = val.x + 17f;
					UiTheme.DrawText(UiTheme.PixelRect(num17, val.y + 1f, num10 + 2f, 22f), text, UiTheme.F0385, UiTheme.F0339);
					num17 += num10 + 4f;
					UiTheme.DrawText(UiTheme.PixelRect(num17, val.y + 1f, 10f, 22f), "→", UiTheme.F0385, UiTheme.F0339);
					num17 += 11f;
					UiTheme.DrawText(UiTheme.PixelRect(num17, val.y + 1f, num12 + 4f, 22f), text2, UiTheme.F0380, UiTheme.F0337);
					num17 += num12 + 5f;
					if (t.Headshot)
					{
						UiTheme.DrawText(UiTheme.PixelRect(num17, val.y + 1f, num13, 22f), text3, UiTheme.F0384, UiTheme.F0344);
					}
					UiTheme.DrawText(UiTheme.PixelRect(val.xMax - num14 - 9f, val.y + 1f, num14 + 4f, 22f), text4, UiTheme.F0386, UiTheme.F0339);
					GUI.color = color;
					num += 28f * num8;
					num2++;
				}
			}
			num3--;
		}
	}

	internal static float M1574(float P_0, float P_1, float P_2)
	{
		if (P_0 <= 1f || P_1 <= 1f || P_2 <= 0.001f)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = P_1 * 0.02f;
		int num5 = 160;
		for (int i = 0; i < num5; i++)
		{
			if (!(num3 < P_0))
			{
				break;
			}
			float num6 = P_0 - num3;
			if (num6 < num4)
			{
				float num7 = 0.02f * (num6 / num4);
				num2 += (0f - num) * num7 + 0.5f * P_2 * num7 * num7;
				break;
			}
			num2 += (0f - num) * 0.02f;
			num -= P_2 * 0.02f;
			num3 += num4;
		}
		return Mathf.Max(0f, num2);
	}

	private float M1575(Camera P_0)
	{
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		F1387 = Mathf.Lerp(F1387, 0f, 1f - Mathf.Exp((0f - num) * 12f));
		float num2 = 4f;
		if (F1337.CrosshairDynamicSpread)
		{
			Player localPlayer = Player.LocalPlayer;
			object obj;
			if (localPlayer == null)
			{
				obj = null;
			}
			else
			{
				PlayerEquipment equipment = localPlayer.equipment;
				obj = ((equipment != null) ? equipment.useable : null);
			}
			UseableGun val = (UseableGun)((obj is UseableGun) ? obj : null);
			if (val != null && val.equippedGunAsset != null)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (val != F1391 || F1337.NoSpread != F1392 || realtimeSinceStartup >= F1389)
				{
					F1391 = val;
					F1392 = F1337.NoSpread;
					F1389 = realtimeSinceStartup + 0.04f;
					if (F1395 != null)
					{
						float num3 = (float)F1395.GetValue(val);
						if (num3 > F1388 + 0.005f)
						{
							F1388 = num3;
							F1387 = Mathf.Clamp(F1387 + 5.5f * WeaponTools.M2422(F1337), 0f, 16f);
						}
					}
					ref float f = ref F1390;
					float num4;
					if (F1337.NoSpread)
					{
						num4 = 0f;
					}
					else
					{
						num4 = ((F1393?.Invoke(val, null) is float num5) ? Mathf.Clamp(num5, 0f, 0.45f) : 0.02f);
					}
					f = num4;
				}
				float num6 = (F1337.NoSpread ? 0f : F1390);
				float num7 = (((Object)(object)P_0 != (Object)null) ? Mathf.Clamp(P_0.fieldOfView, 5f, 130f) : 90f);
				float num8 = Mathf.Max(0.02f, Mathf.Tan(num7 * 0.5f * ((float)Math.PI / 180f)));
				float num9 = Mathf.Tan(num6) / num8 * ((float)Screen.height * 0.5f);
				num2 = Mathf.Clamp(3f + num9 + F1387, 2.5f, 44f);
			}
		}
		F1386 = Mathf.Lerp(F1386, num2, 1f - Mathf.Exp((0f - num) * 20f));
		if (!F1337.CrosshairDynamicSpread)
		{
			return 4f;
		}
		return F1386;
	}

	private void M1576(Camera P_0, HitFeedback P_1)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Screen.width * 0.5f;
		float num2 = (float)Screen.height * 0.5f;
		float crosshairSize = F1337.CrosshairSize;
		float num3 = M1575(P_0);
		bool flag = false;
		float num4 = 0f;
		float num5 = 0f;
		Color val = UiTheme.F0324;
		if (F1337.CrosshairHitConfirm && P_1 != null)
		{
			float num6 = Time.realtimeSinceStartup - P_1.LastHitConfirmTime;
			if (num6 >= 0f && num6 < 0.24f)
			{
				flag = true;
				float num7 = num6 / 0.24f;
				num4 = 1f - num7;
				num5 = Mathf.Lerp(10f, 3f, num7);
				if (P_1.LastHitConfirmKill)
				{
					val = new Color(1f, 0.24f, 0.36f, 1f);
				}
				else
				{
					val = (P_1.LastHitConfirmHeadshot ? new Color(1f, 0.85f, 0.2f, 1f) : new Color(0.28f, 0.95f, 0.58f, 1f));
				}
			}
		}
		Color val2 = (flag ? Color.Lerp(UiTheme.F0337, val, num4) : UiTheme.F0337);
		Color val3 = new Color(0f, 0f, 0f, 0.45f);
		if (F1337.CrosshairStyle == 1)
		{
			GraphicsDraw.DrawDot(new Vector2(num, num2), Mathf.Max(2.6f, crosshairSize * 0.65f), flag ? Color.Lerp(UiTheme.F0324, val, num4) : UiTheme.F0324);
			if (F1337.CrosshairDynamicSpread && num3 > 5.5f)
			{
				float num8 = Mathf.Max(3f, crosshairSize * 0.8f);
				GraphicsDraw.FillRect(num - num3 - num8 + 1f, num2 + 1f, num8, 1f, val3);
				GraphicsDraw.FillRect(num + num3 + 1f, num2 + 1f, num8, 1f, val3);
				GraphicsDraw.FillRect(num + 1f, num2 - num3 - num8 + 1f, 1f, num8, val3);
				GraphicsDraw.FillRect(num + 1f, num2 + num3 + 1f, 1f, num8, val3);
				GraphicsDraw.FillRect(num - num3 - num8, num2, num8, 1f, val2);
				GraphicsDraw.FillRect(num + num3, num2, num8, 1f, val2);
				GraphicsDraw.FillRect(num, num2 - num3 - num8, 1f, num8, val2);
				GraphicsDraw.FillRect(num, num2 + num3, 1f, num8, val2);
			}
		}
		else if (F1337.CrosshairStyle == 2)
		{
			GraphicsDraw.FillRect(num - num3 - crosshairSize + 1f, num2 + 1f, crosshairSize, 1f, val3);
			GraphicsDraw.FillRect(num + num3 + 1f, num2 + 1f, crosshairSize, 1f, val3);
			GraphicsDraw.FillRect(num + 1f, num2 - num3 - crosshairSize + 1f, 1f, crosshairSize, val3);
			GraphicsDraw.FillRect(num + 1f, num2 + num3 + 1f, 1f, crosshairSize, val3);
			GraphicsDraw.FillRect(num - num3 - crosshairSize, num2, crosshairSize, 1f, val2);
			GraphicsDraw.FillRect(num + num3, num2, crosshairSize, 1f, val2);
			GraphicsDraw.FillRect(num, num2 - num3 - crosshairSize, 1f, crosshairSize, val2);
			GraphicsDraw.FillRect(num, num2 + num3, 1f, crosshairSize, val2);
		}
		else
		{
			float num9 = (F1337.CrosshairDynamicSpread ? (crosshairSize + Mathf.Max(0f, num3 - 4f) * 0.45f) : crosshairSize);
			GraphicsDraw.FillRect(num - num9 + 1f, num2 + 1f, num9 * 2f, 1f, val3);
			GraphicsDraw.FillRect(num + 1f, num2 - num9 + 1f, 1f, num9 * 2f, val3);
			GraphicsDraw.FillRect(num - num9, num2, num9 * 2f, 1f, val2);
			GraphicsDraw.FillRect(num, num2 - num9, 1f, num9 * 2f, val2);
		}
		if (!flag || !GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			float num10 = 4f + num5 * 0.35f;
			float num11 = 9f + num5;
			Color val4 = new Color(val.r, val.g, val.b, num4 * 0.95f);
			Color val5 = new Color(0f, 0f, 0f, num4 * 0.65f);
			for (int i = -1; i <= 1; i += 2)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					Vector2 val6 = new Vector2(num + (float)i * num10, num2 + (float)j * num10);
					Vector2 val7 = new Vector2(num + (float)i * num11, num2 + (float)j * num11);
					GraphicsDraw.DrawLineGl(val6, val7, val5, 3f);
					GraphicsDraw.DrawLineGl(val6, val7, val4, 1.7f);
				}
			}
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1577(Camera P_0)
	{
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead)
		{
			return;
		}
		PlayerEquipment equipment = localPlayer.equipment;
		Useable obj = ((equipment != null) ? equipment.useable : null);
		UseableGun val = (UseableGun)(object)((obj is UseableGun) ? obj : null);
		if (val == null || val.equippedGunAsset == null || (!val.isAiming && (!((Object)(object)localPlayer.look != (Object)null) || !localPlayer.look.isScopeActive) && !Input.GetMouseButton(1)) || (PlayerUI.window != null && PlayerUI.window.showCursor))
		{
			return;
		}
		ItemGunAsset equippedGunAsset = val.equippedGunAsset;
		bool flag = Provider.modeConfigData?.Gameplay?.Ballistics ?? true;
		bool flag2 = WorldState.InSingleplayerWorld && F1337.NoBulletDrop;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F1348)
		{
			F1348 = realtimeSinceStartup + 0.05f;
			PlayerLook look = localPlayer.look;
			Transform val2 = (((Object)(object)((look != null) ? look.aim : null) != (Object)null) ? localPlayer.look.aim : ((Component)P_0).transform);
			float num = Mathf.Clamp(((ItemWeaponAsset)equippedGunAsset).range, 60f, 1200f);
			RaycastHit val3 = default;
			F1349 = Physics.Raycast(new Ray(val2.position, val2.forward), out val3, num, RayMasks.DAMAGE_CLIENT);
			F1350 = (F1349 ? val3.distance : 0f);
			F1354 = (F1349 ? val3.point : Vector3.zero);
			F1351 = Mathf.Max(1f, equippedGunAsset.muzzleVelocity);
			float num2 = ((!flag | flag2) ? 0f : Mathf.Abs((F1394?.Invoke(val, null) is float num3) ? num3 : (Physics.gravity.y * equippedGunAsset.bulletGravityMultiplier)));
			F1352 = (F1349 ? M1574(F1350, F1351, num2) : 0f);
			F1353 = ((F1349 && F1350 > 1f) ? (F1352 / F1350 * 1000f) : 0f);
		}
		bool f = F1349;
		float f2 = F1350;
		float f3 = F1351;
		float f4 = F1352;
		float f5 = F1353;
		string text = (f ? $"{Mathf.RoundToInt(f2)}m · {Mathf.RoundToInt(f3)} m/s" : $"--m · {Mathf.RoundToInt(f3)} m/s");
		string text2;
		if (!flag | flag2)
		{
			text2 = "Zero drop";
		}
		else
		{
			text2 = (f ? $"+{f4:0.00}m · {f5:0.1} mil" : "Ready");
		}
		float num4 = (float)Screen.width * 0.5f;
		float num5 = (float)Screen.height * 0.5f;
		float num6 = Mathf.Max(152f, Mathf.Max(M1571(UiTheme.F0382, text), M1571(UiTheme.F0381, text2)) + 24f);
		Rect val4 = UiTheme.PixelRect(num4 - num6 * 0.5f, num5 + 52f, num6, 34f);
		UiTheme.DrawStyleRect(val4, UiTheme.F0372, 0.86f);
		UiTheme.DrawText(UiTheme.PixelRect(val4.x + 6f, val4.y + 3f, val4.width - 12f, 14f), text, UiTheme.F0382, UiTheme.F0337);
		UiTheme.DrawText(UiTheme.PixelRect(val4.x + 6f, val4.y + 17f, val4.width - 12f, 13f), text2, UiTheme.F0381, (f4 > 0.04f) ? UiTheme.F0345 : UiTheme.F0339);
		if (!(F1337.BallisticShowHoldoverTick & f) || !(f4 > 0.03f) || !(f2 > 5f))
		{
			return;
		}
		Vector3 val5 = F1354 + Vector3.up * f4;
		if (!GraphicsDraw.WorldToScreen(P_0, val5, out var val6) || !(val6.y > 16f) || !(val6.y < (float)Screen.height - 16f))
		{
			return;
		}
		float num7 = num5 - val6.y;
		if (!(Mathf.Abs(num7) > 4f) || !(Mathf.Abs(num7) < (float)Screen.height * 0.42f))
		{
			return;
		}
		float num8 = num5 + num7;
		if (!GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			Color val7 = new Color(1f, 0.82f, 0.28f, 0.9f);
			GraphicsDraw.DrawLineGl(new Vector2(num4 - 6f, num8 + 1f), new Vector2(num4 + 6f, num8 + 1f), new Color(0f, 0f, 0f, 0.42f), 1.3f);
			GraphicsDraw.DrawLineGl(new Vector2(num4 - 6f, num8), new Vector2(num4 + 6f, num8), val7, 1.3f);
			GraphicsDraw.DrawCircleOutline(new Vector2(num4, num8), 2f, val7, 1.2f, 12);
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1578(Camera P_0, PlayerInfoEsp P_1, TacticalSensors P_2, bool P_3)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)((Component)localPlayer).transform == (Object)null || (Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return;
		}
		float num = Mathf.Max(64f, F1337.RadarSize);
		float num2 = Mathf.Max(5f, F1337.RadarRange);
		float num3 = (float)Screen.width - num - 12f;
		float num4 = 12f;
		Rect val = UiTheme.PixelRect(num3, num4, num, num);
		Vector2 center = val.center;
		UiTheme.DrawStyleRect(val, UiTheme.F0347);
		GraphicsDraw.FillRect(Mathf.Round(center.x), val.y + 8f, 1f, num - 16f, UiTheme.F0342);
		GraphicsDraw.FillRect(val.x + 8f, Mathf.Round(center.y), num - 16f, 1f, UiTheme.F0342);
		UiTheme.DrawText(UiTheme.PixelRect(val.x + 8f, val.y + 5f, 64f, 14f), $"{Mathf.RoundToInt(num2)}m", UiTheme.F0385, UiTheme.F0339);
		Vector3 position = ((Component)localPlayer).transform.position;
		float num5 = ((Component)P_0).transform.eulerAngles.y * ((float)Math.PI / 180f);
		float num6 = Mathf.Cos(num5);
		float num7 = Mathf.Sin(num5);
		float num8 = (num * 0.5f - 8f) / num2;
		float num9 = num2 * 1.42f;
		float num10 = num * 0.5f - 6f;
		if (!GraphicsDraw.BeginGl2D())
		{
			return;
		}
		try
		{
			if (P_3)
			{
				if (P_1 != null)
				{
					P_1.RefreshCarepackages();
					IReadOnlyList<Carepackage> activePackages = P_1.ActivePackages;
					for (int i = 0; i < activePackages.Count; i++)
					{
						Carepackage val2 = activePackages[i];
						if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).transform == (Object)null))
						{
							M1580(center, position, ((Component)val2).transform.position, num6, num7, num8, num9, num10, new Color(0.25f, 1f, 0.95f), 5f);
						}
					}
				}
				if (VehicleManager.vehicles != null)
				{
					List<InteractableVehicle> vehicles = VehicleManager.vehicles;
					for (int j = 0; j < vehicles.Count; j++)
					{
						InteractableVehicle val3 = vehicles[j];
						if (!((Object)(object)val3 == (Object)null) && !val3.isExploded && !((Object)(object)((Component)val3).transform == (Object)null))
						{
							M1580(center, position, ((Component)val3).transform.position, num6, num7, num8, num9, num10, UiTheme.F0345, 4f);
						}
					}
				}
				if (AnimalManager.animals != null)
				{
					List<Animal> animals = AnimalManager.animals;
					for (int k = 0; k < animals.Count; k++)
					{
						Animal val4 = animals[k];
						if (!((Object)(object)val4 == (Object)null) && !val4.isDead && !((Object)(object)((Component)val4).transform == (Object)null))
						{
							M1580(center, position, ((Component)val4).transform.position, num6, num7, num8, num9, num10, new Color(0.35f, 0.85f, 1f), 3f);
						}
					}
				}
				if (ZombieManager.regions != null)
				{
					for (int l = 0; l < ZombieManager.regions.Length; l++)
					{
						ZombieRegion val5 = ZombieManager.regions[l];
						if (((val5 != null) ? val5.zombies : null) == null)
						{
							continue;
						}
						for (int m = 0; m < val5.zombies.Count; m++)
						{
							Zombie val6 = val5.zombies[m];
							if (!((Object)(object)val6 == (Object)null) && !val6.isDead && !((Object)(object)((Component)val6).transform == (Object)null))
							{
								M1580(center, position, ((Component)val6).transform.position, num6, num7, num8, num9, num10, PlayerInfoEsp.GetZombieColor(val6), (val6.isMega || val6.isBoss) ? 5f : 3f);
							}
						}
					}
				}
			}
			if (P_3 && F1337.SoundEsp && F1337.SoundEspOnRadar && P_2 != null)
			{
				IReadOnlyList<TacticalSensors.T0187> activeSoundPings = P_2.ActiveSoundPings;
				if (activeSoundPings.Count > 0)
				{
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					float num11 = Mathf.Max(num2, F1337.SoundEspRange);
					for (int n = 0; n < activeSoundPings.Count; n++)
					{
						TacticalSensors.T0187 t = activeSoundPings[n];
						if (M1579(center, position, t.Pos, num6, num7, num8, num9, num10, out var val7))
						{
							float num12 = Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(0.2f, t.Duration));
							float num13 = TacticalSensors.M2197(position, in t, realtimeSinceStartup, num11);
							if (!(num13 < 0.05f))
							{
								Color val8 = new Color(t.Color.r, t.Color.g, t.Color.b, num13 * 0.92f);
								float num14 = Mathf.Lerp(3f, (t.Category == TacticalSensors.T0186.F1901) ? 12f : 8.5f, num12);
								GraphicsDraw.DrawCircleOutline(val7, num14, new Color(val8.r, val8.g, val8.b, num13 * 0.72f), 1.3f, 16);
								TacticalSensors.M2202(val7, t.Category, val8);
							}
						}
					}
				}
			}
			if (P_3 && F1337.PlayerEsp)
			{
				Color val9 = UiTheme.M0468(F1337.PlayerColorIdx);
				if (Provider.clients != null)
				{
					for (int num15 = 0; num15 < Provider.clients.Count; num15++)
					{
						SteamPlayer val10 = Provider.clients[num15];
						if ((Object)(object)((val10 != null) ? val10.player : null) == (Object)null || (Object)(object)val10.player == (Object)(object)localPlayer || (Object)(object)((Component)val10.player).transform == (Object)null || ((Object)(object)val10.player.life != (Object)null && val10.player.life.isDead))
						{
							continue;
						}
						bool flag = AdminWatcher.M1611(localPlayer, val10.player);
						if (F1337.PlayerEspIgnoreGroup & flag)
						{
							continue;
						}
						Vector3 position2 = ((Component)val10.player).transform.position;
						Vector3 val11 = position2 - PlayerManager.CulledPosition;
						if (val11.sqrMagnitude < 4f)
						{
							continue;
						}
						Color val12 = val9;
						if (F1337.PlayerEspShowRelations)
						{
							int relationKind = F1337.GetRelationKind(AdminWatcher.M1612(val10, val10.player));
							if (relationKind == 1)
							{
								val12 = new Color(0.2f, 0.92f, 0.56f);
							}
							else if (flag)
							{
								val12 = new Color(0.24f, 0.78f, 0.98f);
							}
							else if (relationKind == 2)
							{
								val12 = new Color(0.98f, 0.22f, 0.34f);
							}
							else if (AdminWatcher.M1615(val10) || (int)val10.player.AdminUsageFlags != 0)
							{
								val12 = new Color(0.98f, 0.74f, 0.16f);
							}
						}
						M1580(center, position, position2, num6, num7, num8, num9, num10, val12, 4.8f);
					}
				}
			}
			if (P_3 && F1337.NpcEsp && P_1 != null)
			{
				P_1.RefreshNpcs();
				Color val13 = UiTheme.M0468(F1337.NpcColorIdx);
				IReadOnlyList<InteractableObjectNPC> activeNpcs = P_1.ActiveNpcs;
				for (int num16 = 0; num16 < activeNpcs.Count; num16++)
				{
					InteractableObjectNPC val14 = activeNpcs[num16];
					if (!((Object)(object)val14 == (Object)null) && !((Object)(object)((Component)val14).transform == (Object)null) && ((Component)val14).gameObject.activeInHierarchy)
					{
						M1580(center, position, ((Component)val14).transform.position, num6, num7, num8, num9, num10, val13, 4.2f);
					}
				}
			}
			GraphicsDraw.DrawLineGl(center, center + new Vector2(0f, -10f), UiTheme.F0324, 2f);
			GraphicsDraw.FillRectGl(center.x - 3f, center.y - 3f, 6f, 6f, Color.black);
			GraphicsDraw.FillRectGl(center.x - 2f, center.y - 2f, 4f, 4f, UiTheme.F0337);
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private static bool M1579(Vector2 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, float P_5, float P_6, float P_7, out Vector2 P_8)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		P_8 = Vector2.zero;
		float num = P_2.x - P_1.x;
		float num2 = P_2.z - P_1.z;
		if (Mathf.Abs(num) > P_6 || Mathf.Abs(num2) > P_6)
		{
			return false;
		}
		float num3 = num * P_3 - num2 * P_4;
		float num4 = num * P_4 + num2 * P_3;
		P_8 = new Vector2(P_0.x + num3 * P_5, P_0.y - num4 * P_5);
		if (Mathf.Abs(P_8.x - P_0.x) <= P_7)
		{
			return Mathf.Abs(P_8.y - P_0.y) <= P_7;
		}
		return false;
	}

	private static void M1580(Vector2 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, float P_5, float P_6, float P_7, Color P_8, float P_9)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (M1579(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, out var val))
		{
			float num = P_9 * 0.5f;
			GraphicsDraw.FillRectGl(val.x - num - 1f, val.y - num - 1f, P_9 + 2f, P_9 + 2f, Color.black);
			GraphicsDraw.FillRectGl(val.x - num, val.y - num, P_9, P_9, P_8);
		}
	}

	private void M1581()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Player.LocalPlayer == (Object)null || ZombieManager.regions == null)
		{
			F1356 = "";
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F1355)
		{
			F1355 = realtimeSinceStartup + 0.12f;
			Vector3 position = ((Component)Player.LocalPlayer).transform.position;
			float num = F1337.ZombieAlertDistance * F1337.ZombieAlertDistance;
			float num2 = num;
			Zombie val = null;
			int num3 = 0;
			for (int i = 0; i < ZombieManager.regions.Length; i++)
			{
				ZombieRegion val2 = ZombieManager.regions[i];
				if (((val2 != null) ? val2.zombies : null) == null)
				{
					continue;
				}
				for (int j = 0; j < val2.zombies.Count; j++)
				{
					Zombie val3 = val2.zombies[j];
					if ((Object)(object)val3 == (Object)null || val3.isDead || (Object)(object)((Component)val3).transform == (Object)null)
					{
						continue;
					}
					Vector3 val4 = ((Component)val3).transform.position - position;
					float sqrMagnitude = val4.sqrMagnitude;
					if (!(sqrMagnitude > num))
					{
						if (val3.isHunting)
						{
							num3++;
						}
						if (sqrMagnitude < num2)
						{
							num2 = sqrMagnitude;
							val = val3;
						}
					}
				}
			}
			F1357 = num3;
			if ((Object)(object)val == (Object)null)
			{
				F1356 = "";
			}
			else
			{
				string text = $"{PlayerInfoEsp.GetZombieName(val)} · {Mathf.RoundToInt(Mathf.Sqrt(num2))}m";
				F1356 = ((num3 > 0) ? $"{text} · {num3} aggro" : text);
			}
		}
		if (!string.IsNullOrEmpty(F1356))
		{
			float num4 = M1571(UiTheme.F0385, F1356) + 26f;
			float num5 = (F1337.KillstreakAnnouncer ? 70f : ((float)Screen.height * 0.12f));
			Rect val5 = UiTheme.PixelRect(((float)Screen.width - num4) * 0.5f, num5, num4, 21f);
			UiTheme.DrawStyleRect(val5, UiTheme.F0372, 0.88f);
			UiTheme.DrawDot(new Rect(val5.x + 8f, val5.y + 8f, 5f, 5f), (F1357 > 0) ? UiTheme.F0344 : UiTheme.F0345);
			UiTheme.DrawText(UiTheme.PixelRect(val5.x + 17f, val5.y, val5.width - 22f, val5.height), F1356, UiTheme.F0385, UiTheme.F0337);
		}
	}

	static WorldHudOverlay()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
