using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

public sealed class HudWidgets
{
	private struct T0134
	{
		public string Id;

		public string Title;

		public string Category;

		public float TextW;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0135
	{
		public static readonly T0135 _003C_003E9 = new T0135();

		public static Comparison<T0134> _003C_003E9__50_0;

		internal int M1523(T0134 P_0, T0134 P_1)
		{
			int num = P_1.TextW.CompareTo(P_0.TextW);
			if (num == 0)
			{
				return string.CompareOrdinal(P_0.Title, P_1.Title);
			}
			return num;
		}
	}

	private static readonly HashSet<string> hudSettingIds = new HashSet<string>(StringComparer.Ordinal)
	{
		"silent_players", "silent_zombies", "silent_mega", "silent_animals", "sa_ign_grp", "p_rel_tags", "p_ign_grp", "wl_only", "wl_ping", "ap_wish",
		"ap_wall", "vanish_hud", "menu_notifs", "clean_screen", "hud_arraylist", "hud_infobar", "hud_keystrokes", "hud_vitals", "hud_spotify", "watermark"
	};

	private static readonly string[] hpLabels = BuildPercentLabels("HP");

	private static readonly string[] stmLables = BuildPercentLabels("STM");

	private static readonly string[] foodLabels = BuildPercentLabels("Food");

	private static readonly string[] waterLabels = BuildPercentLabels("Water");

	private readonly List<float> F1258 = new List<float>(32);

	private readonly List<float> F1259 = new List<float>(32);

	private readonly List<T0134> arrayEntries = new List<T0134>(48);

	private readonly Dictionary<string, float> moduleFade = new Dictionary<string, float>(64);

	private readonly Dictionary<string, float> moduleFadeTarget = new Dictionary<string, float>(96, StringComparer.Ordinal);

	private readonly HashSet<string> F1263 = new HashSet<string>(StringComparer.Ordinal);

	private readonly List<string> activeModules = new List<string>(16);

	private readonly GUIContent F1265 = new GUIContent();

	private GUIStyle F1266;

	private Vector3 F1267;

	private bool F1268;

	private float F1269;

	private float F1270;

	private float F1271;

	private float F1272;

	private float F1273;

	private float F1274;

	private float F1275;

	private float F1276;

	private float F1277;

	private int F1278 = -1;

	private int F1279 = -1;

	private int F1280 = -1;

	private string F1281 = "LMB";

	private string F1282 = "RMB";

	private float F1283;

	private string F1284 = "";

	private float F1285 = 220f;

	private float F1286;

	private bool F1287;

	private bool F1288;

	private string F1289 = "";

	private string F1290 = "";

	private uint F1291;

	private uint F1292;

	private float F1293;

	private string F1294 = "";

	private int F1295 = -1;

	private int F1296 = -1;

	private float F1297;

	private string F1298 = "";

	private static string[] BuildPercentLabels(string P_0)
	{
		string[] array = new string[101];
		for (int i = 0; i <= 100; i++)
		{
			array[i] = P_0 + " " + i + "%";
		}
		return array;
	}

	public void Update(float P_0, CheatConfig P_1 = null, SettingsSearchIndex P_2 = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (Input.GetMouseButtonDown(0))
		{
			F1258.Add(realtimeSinceStartup);
		}
		if (Input.GetMouseButtonDown(1))
		{
			F1259.Add(realtimeSinceStartup);
		}
		M1499(F1258, realtimeSinceStartup);
		M1499(F1259, realtimeSinceStartup);
		Player localPlayer = Player.LocalPlayer;
		if (WorldState.InWorld && (Object)(object)localPlayer != (Object)null)
		{
			Vector3 position = ((Component)localPlayer).transform.position;
			if (F1268 && P_0 > 0.0005f)
			{
				float num = Vector3.Distance(position, F1267) / P_0;
				F1269 = Mathf.Lerp(F1269, Mathf.Min(num, 250f), 1f - Mathf.Exp((0f - P_0) * 10f));
			}
			F1267 = position;
			F1268 = true;
		}
		else
		{
			F1268 = false;
			F1269 = 0f;
		}
		if (P_1 == null || !P_1.IsHudAllowed)
		{
			return;
		}
		if (P_1.HudKeystrokes)
		{
			float num2 = 1f - Mathf.Exp((0f - P_0) * 24f);
			F1270 = Mathf.Lerp(F1270, Input.GetKey((KeyCode)119) ? 1f : 0f, num2);
			F1271 = Mathf.Lerp(F1271, Input.GetKey((KeyCode)97) ? 1f : 0f, num2);
			F1272 = Mathf.Lerp(F1272, Input.GetKey((KeyCode)115) ? 1f : 0f, num2);
			F1273 = Mathf.Lerp(F1273, Input.GetKey((KeyCode)100) ? 1f : 0f, num2);
			F1274 = Mathf.Lerp(F1274, Input.GetKey((KeyCode)32) ? 1f : 0f, num2);
			F1275 = Mathf.Lerp(F1275, Input.GetMouseButton(0) ? 1f : 0f, num2);
			F1276 = Mathf.Lerp(F1276, Input.GetMouseButton(1) ? 1f : 0f, num2);
		}
		if (P_1.HudArrayList && P_2 != null && realtimeSinceStartup >= F1277)
		{
			F1277 = realtimeSinceStartup + 0.12f;
			RefreshActiveModules(P_1, P_2);
		}
		if (P_1.HudSpotify && realtimeSinceStartup >= F1286)
		{
			F1286 = realtimeSinceStartup + 0.25f;
			F1287 = NativeSecurity.GetSpotifyState(out var text, out var text2, out var f, out var f2, out var f3, out var num3);
			if (F1287)
			{
				F1289 = text ?? "";
				F1290 = text2 ?? "";
				F1288 = f;
				F1291 = f2;
				F1292 = f3;
				F1293 = realtimeSinceStartup - (float)num3 * 0.001f;
			}
			else
			{
				F1289 = "";
				F1290 = "";
				F1288 = false;
				F1291 = 0u;
				F1292 = 0u;
			}
		}
	}

	private static void M1499(List<float> P_0, float P_1)
	{
		for (int num = P_0.Count - 1; num >= 0; num--)
		{
			if (P_1 - P_0[num] > 1f)
			{
				P_0.RemoveAt(num);
			}
		}
	}

	private void RefreshActiveModules(CheatConfig P_0, SettingsSearchIndex P_1)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		arrayEntries.Clear();
		F1263.Clear();
		IReadOnlyList<SettingsSearchIndex.T0154> entries = P_1.Entries;
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		for (int i = 0; i < entries.Count; i++)
		{
			SettingsSearchIndex.T0154 t = entries[i];
			if (hudSettingIds.Contains(t.F1531) || (isExternalMultiplayer && t.F1539) || !t.F1537(P_0))
			{
				continue;
			}
			F1263.Add(t.F1531);
			float value = 80f;
			GUIStyle f = UiTheme.F0380;
			if (f != null)
			{
				if (F1266 != f)
				{
					moduleFadeTarget.Clear();
					F1266 = f;
				}
				if (!moduleFadeTarget.TryGetValue(t.F1532, out value))
				{
					F1265.text = t.F1532;
					value = Mathf.Ceil(f.CalcSize(F1265).x);
					moduleFadeTarget[t.F1532] = value;
				}
			}
			arrayEntries.Add(new T0134
			{
				Id = t.F1531,
				Title = t.F1532,
				Category = t.F1533,
				TextW = value
			});
		}
		if (moduleFade.Count > 0)
		{
			activeModules.Clear();
			foreach (string key in moduleFade.Keys)
			{
				if (!F1263.Contains(key))
				{
					activeModules.Add(key);
				}
			}
			for (int j = 0; j < activeModules.Count; j++)
			{
				moduleFade.Remove(activeModules[j]);
			}
		}
		if (arrayEntries.Count > 1)
		{
			arrayEntries.Sort((T0134 t3, T0134 t2) =>
			{
				int num = t2.TextW.CompareTo(t3.TextW);
				return (num == 0) ? string.CompareOrdinal(t3.Title, t2.Title) : num;
			});
		}
		F1278 = arrayEntries.Count;
	}

	private static void DrawPanel(float P_0, float P_1, float P_2, float P_3, Color P_4, Color P_5, bool P_6 = true)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		GraphicsDraw.FillRectGl(P_0, P_1, P_2, P_3, P_4);
		GraphicsDraw.FillRoundedRect(P_0, P_1, P_2, P_3, P_5);
		if (P_6 && P_2 > 18f)
		{
			GraphicsDraw.FillRectGl(P_0 + 8f, P_1 + 1f, P_2 - 16f, 1f, new Color(1f, 1f, 1f, 0.06f));
		}
	}

	public void Draw(CheatConfig P_0, SettingsSearchIndex P_1, float P_2, bool P_3 = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || !P_0.IsHudAllowed || (int)Event.current.type != 7)
		{
			return;
		}
		UiTheme.EnsureStyles();
		UiTheme.ApplyTheme(P_0);
		if (P_0.HudArrayList && P_1 != null && F1278 < 0)
		{
			RefreshActiveModules(P_0, P_1);
		}
		else if (!P_0.HudArrayList && moduleFade.Count > 0)
		{
			moduleFade.Clear();
			arrayEntries.Clear();
			F1278 = -1;
		}
		bool flag = P_0.HudArrayList && P_1 != null && arrayEntries.Count > 0;
		bool hudKeystrokes = P_0.HudKeystrokes;
		bool hudInfoBar = P_0.HudInfoBar;
		Player localPlayer = Player.LocalPlayer;
		bool flag2 = P_0.HudVitalsBar && WorldState.InWorld && (Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.life != (Object)null;
		bool hudSpotify = P_0.HudSpotify;
		if (!flag && !hudKeystrokes && !hudInfoBar && !flag2 && !hudSpotify)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		Color val = new Color(0.055f, 0.058f, 0.082f, 0.86f);
		Color val2 = new Color(1f, 1f, 1f, 0.08f);
		if (hudInfoBar && (realtimeSinceStartup >= F1283 || string.IsNullOrEmpty(F1284)))
		{
			F1283 = realtimeSinceStartup + 0.22f;
			string text = ((Level.info != null) ? Level.info.name : "Main Menu");
			string text2 = "";
			string text3;
			if (WorldState.InWorld && (Object)(object)localPlayer != (Object)null)
			{
				Vector3 position = ((Component)localPlayer).transform.position;
				text3 = $"{position.x:0}, {position.y:0}, {position.z:0}  ·  {F1269:0.0} m/s";
				if ((Object)(object)localPlayer.equipment != (Object)null && localPlayer.equipment.asset != null)
				{
					text2 = "  ·  " + localPlayer.equipment.asset.itemName;
				}
			}
			else
			{
				text3 = "Menu";
			}
			string text4 = (P_0.Watermark ? "" : "thojyy.cc  ·  ");
			F1284 = $"{text4}{Mathf.RoundToInt(P_2)} fps  ·  {text}  ·  {text3}{text2}";
			F1265.text = F1284;
			float num2 = ((UiTheme.F0385 != null) ? (UiTheme.F0385.CalcSize(F1265).x + 28f) : 280f);
			F1285 = Mathf.Clamp(num2, 180f, (float)Screen.width - 28f);
		}
		if (hudKeystrokes)
		{
			if (F1258.Count != F1279)
			{
				F1279 = F1258.Count;
				F1281 = ((F1279 > 0) ? $"LMB · {F1279}" : "LMB");
			}
			if (F1259.Count != F1280)
			{
				F1280 = F1259.Count;
				F1282 = ((F1280 > 0) ? $"RMB · {F1280}" : "RMB");
			}
		}
		Rect val3 = default;
		if (hudSpotify)
		{
			float num3 = ((P_0.HudSpotifyCorner == 1 || P_0.HudSpotifyCorner == 3) ? ((float)Screen.width - 252f - 12f) : 12f);
			float num4 = ((P_0.HudSpotifyCorner == 2 || P_0.HudSpotifyCorner == 3) ? ((float)Screen.height - 46f - 12f) : 12f);
			if (P_0.HudSpotifyCorner == 0)
			{
				if (P_0.Watermark && P_0.WatermarkCorner == 0)
				{
					num4 += 32f;
				}
				if (P_3 && P_0.AntiSpyHudBadge)
				{
					num4 += 25f;
				}
			}
			else if (P_0.HudSpotifyCorner == 1)
			{
				if (P_0.IsEspAllowed && P_0.Radar && WorldState.InWorld)
				{
					num4 += P_0.RadarSize + 10f;
				}
				if (P_0.Watermark && P_0.WatermarkCorner == 1)
				{
					num4 += 32f;
				}
			}
			else if (P_0.HudSpotifyCorner == 2)
			{
				if (P_0.Watermark && P_0.WatermarkCorner == 2)
				{
					num4 -= 30f;
				}
				if (P_0.HudInfoBar)
				{
					num4 -= 29f;
				}
				if (P_0.HudKeystrokes)
				{
					num4 -= 116f;
				}
			}
			else if (P_0.HudSpotifyCorner == 3 && P_0.Watermark && P_0.WatermarkCorner == 3)
			{
				num4 -= 32f;
			}
			val3 = UiTheme.PixelRect(num3, num4, 252f, 46f);
		}
		if (GraphicsDraw.BeginGl2D())
		{
			try
			{
				if (flag)
				{
					DrawArrayList(P_0, P_1, P_3, hudSpotify && P_0.HudSpotifyCorner <= 1, P_0.HudSpotifyCorner, val3.height, num, realtimeSinceStartup, val, val2);
				}
				if (hudKeystrokes)
				{
					M1508(P_0, val, val2);
				}
				if (hudInfoBar)
				{
					DrawInfoBarPanel(P_0, val, val2);
				}
				if (flag2)
				{
					DrawVitalsPanel(localPlayer.life, val, val2);
				}
				if (hudSpotify)
				{
					DrawSpotifyPanel(val3, realtimeSinceStartup, val, val2);
				}
			}
			finally
			{
				GraphicsDraw.EndGl();
			}
		}
		if (flag)
		{
			DrawArrayListCompact(P_0, P_3, hudSpotify && P_0.HudSpotifyCorner <= 1, P_0.HudSpotifyCorner, val3.height, realtimeSinceStartup);
		}
		if (hudKeystrokes)
		{
			M1509(P_0);
		}
		if (hudInfoBar)
		{
			DrawInfoBarText(P_0);
		}
		if (flag2)
		{
			DrawVitalsBars(localPlayer.life);
		}
		if (hudSpotify)
		{
			DrawSpotifyText(val3, realtimeSinceStartup);
		}
	}

	private float MeasureArrayList(CheatConfig P_0, bool P_1, bool P_2, int P_3, float P_4)
	{
		bool flag = P_0.HudArrayListCorner == 1;
		float num = 12f;
		if (flag)
		{
			if (P_0.IsEspAllowed && P_0.Radar && WorldState.InWorld)
			{
				num += P_0.RadarSize + 10f;
			}
			if (P_0.Watermark && P_0.WatermarkCorner == 1)
			{
				num += 32f;
			}
			if (P_2 && P_3 == 1)
			{
				num += P_4 + 6f;
			}
		}
		else
		{
			if (P_0.Watermark && P_0.WatermarkCorner == 0)
			{
				num += 32f;
			}
			if (P_1 && P_0.AntiSpyHudBadge)
			{
				num += 25f;
			}
			if (P_2 && P_3 == 0)
			{
				num += P_4 + 6f;
			}
		}
		return num;
	}

	private void DrawArrayList(CheatConfig P_0, SettingsSearchIndex P_1, bool P_2, bool P_3, int P_4, float P_5, float P_6, float P_7, Color P_8, Color P_9)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f - Mathf.Exp((0f - P_6) * 18f);
		bool flag = P_0.HudArrayListCorner == 1;
		float num2 = MeasureArrayList(P_0, P_2, P_3, P_4, P_5);
		int num3 = Mathf.Min(arrayEntries.Count, 18);
		for (int i = 0; i < num3; i++)
		{
			T0134 t = arrayEntries[i];
			if (!moduleFade.TryGetValue(t.Id, out var value))
			{
				value = 0f;
			}
			value = Mathf.Lerp(value, 1f, num);
			moduleFade[t.Id] = value;
			float num4 = t.TextW + 16f;
			float num5 = num2 + (float)i * 22f;
			float num6 = (1f - value) * (num4 + 14f);
			Rect val = UiTheme.PixelRect(flag ? ((float)Screen.width - 12f - num4 + num6) : (12f - num6), num5, num4, 20f);
			Color moduleColor = GetModuleColor(P_0.HudArrayListColorMode, t.Category, i, P_7);
			GraphicsDraw.FillRectGl(val.x, val.y, val.width, val.height, P_8);
			GraphicsDraw.FillRoundedRect(val.x, val.y, val.width, val.height, P_9);
			if (flag)
			{
				GraphicsDraw.FillRectGl(val.xMax - 2f, val.y + 4f, 2f, val.height - 8f, new Color(moduleColor.r, moduleColor.g, moduleColor.b, 0.78f));
			}
			else
			{
				GraphicsDraw.FillRectGl(val.x, val.y + 4f, 2f, val.height - 8f, new Color(moduleColor.r, moduleColor.g, moduleColor.b, 0.78f));
			}
		}
	}

	private void DrawArrayListCompact(CheatConfig P_0, bool P_1, bool P_2, int P_3, float P_4, float P_5)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = P_0.HudArrayListCorner == 1;
		float num = MeasureArrayList(P_0, P_1, P_2, P_3, P_4);
		int num2 = Mathf.Min(arrayEntries.Count, 18);
		for (int i = 0; i < num2; i++)
		{
			T0134 t = arrayEntries[i];
			float num3 = (moduleFade.TryGetValue(t.Id, out var value) ? value : 1f);
			float num4 = t.TextW + 16f;
			float num5 = num + (float)i * 22f;
			float num6 = (1f - num3) * (num4 + 14f);
			Rect val = UiTheme.PixelRect(flag ? ((float)Screen.width - 12f - num4 + num6) : (12f - num6), num5, num4, 20f);
			Color moduleColor = GetModuleColor(P_0.HudArrayListColorMode, t.Category, i, P_5);
			Color val2 = Color.Lerp(UiTheme.F0337, moduleColor, (P_0.HudArrayListColorMode == 0) ? 0.06f : 0.14f);
			UiTheme.DrawText(UiTheme.PixelRect(val.x + 7f, val.y, val.width - (flag ? 13f : 12f), val.height), t.Title, UiTheme.F0379, val2);
		}
	}

	private static Color GetModuleColor(int P_0, string P_1, int P_2, float P_3)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		switch (P_0)
		{
		case 1:
		{
			float num = 0.5f + 0.5f * Mathf.Sin(P_3 * 1.4f - (float)P_2 * 0.45f);
			return Color.Lerp(UiTheme.F0339, UiTheme.F0324, 0.35f + num * 0.55f);
		}
		case 2:
			if (!string.IsNullOrEmpty(P_1))
			{
				if (string.Equals(P_1, "Combat", StringComparison.OrdinalIgnoreCase))
				{
					return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)232, (byte)108, (byte)102, byte.MaxValue)), 0.78f);
				}
				if (string.Equals(P_1, "Visuals", StringComparison.OrdinalIgnoreCase) || string.Equals(P_1, "HUD", StringComparison.OrdinalIgnoreCase))
				{
					return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)92, (byte)198, (byte)214, byte.MaxValue)), 0.78f);
				}
				if (string.Equals(P_1, "Chams", StringComparison.OrdinalIgnoreCase))
				{
					return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)174, (byte)146, (byte)224, byte.MaxValue)), 0.78f);
				}
				if (string.Equals(P_1, "World", StringComparison.OrdinalIgnoreCase))
				{
					return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)100, (byte)196, (byte)152, byte.MaxValue)), 0.78f);
				}
				if (string.Equals(P_1, "Remover", StringComparison.OrdinalIgnoreCase))
				{
					return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)224, (byte)184, (byte)96, byte.MaxValue)), 0.78f);
				}
				return Color.Lerp(UiTheme.F0338, Color32.op_Implicit(new Color32((byte)124, (byte)170, (byte)224, byte.MaxValue)), 0.78f);
			}
			break;
		}
		float num2 = (float)(P_2 % 5) / 5f;
		return Color.Lerp(UiTheme.F0324, UiTheme.F0339, 0.15f + num2 * 0.3f);
	}

	private void GetKeystrokeOrigin(CheatConfig P_0, out float P_1, out float P_2)
	{
		P_1 = 14f;
		P_2 = (float)Screen.height - (P_0.HudInfoBar ? 172f : 136f);
		if (P_0.Watermark && P_0.WatermarkCorner == 2)
		{
			P_2 -= 32f;
		}
	}

	private void M1508(CheatConfig P_0, Color P_1, Color P_2)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		float num = 98f;
		GetKeystrokeOrigin(P_0, out var num2, out var num3);
		DrawPanelWithGlow(new Rect(num2 + 30f + 4f, num3, 30f, 30f), F1270, P_1, P_2);
		DrawPanelWithGlow(new Rect(num2, num3 + 30f + 4f, 30f, 30f), F1271, P_1, P_2);
		DrawPanelWithGlow(new Rect(num2 + 30f + 4f, num3 + 30f + 4f, 30f, 30f), F1272, P_1, P_2);
		DrawPanelWithGlow(new Rect(num2 + 68f, num3 + 30f + 4f, 30f, 30f), F1273, P_1, P_2);
		float num4 = num3 + 68f;
		float num5 = (num - 4f) * 0.5f;
		DrawPanelWithGlow(new Rect(num2, num4, num5, 24f), F1275, P_1, P_2);
		DrawPanelWithGlow(new Rect(num2 + num5 + 4f, num4, num5, 24f), F1276, P_1, P_2);
		DrawPanelWithGlow(new Rect(num2, num4 + 24f + 4f, num, 20f), F1274, P_1, P_2);
	}

	private void M1509(CheatConfig P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		float num = 98f;
		GetKeystrokeOrigin(P_0, out var num2, out var num3);
		DrawPanelText(new Rect(num2 + 30f + 4f, num3, 30f, 30f), "W", F1270, false);
		DrawPanelText(new Rect(num2, num3 + 30f + 4f, 30f, 30f), "A", F1271, false);
		DrawPanelText(new Rect(num2 + 30f + 4f, num3 + 30f + 4f, 30f, 30f), "S", F1272, false);
		DrawPanelText(new Rect(num2 + 68f, num3 + 30f + 4f, 30f, 30f), "D", F1273, false);
		float num4 = num3 + 68f;
		float num5 = (num - 4f) * 0.5f;
		DrawPanelText(new Rect(num2, num4, num5, 24f), F1281, F1275, true);
		DrawPanelText(new Rect(num2 + num5 + 4f, num4, num5, 24f), F1282, F1276, true);
		DrawPanelText(new Rect(num2, num4 + 24f + 4f, num, 20f), "SPACE", F1274, true);
	}

	private static void DrawPanelWithGlow(Rect P_0, float P_1, Color P_2, Color P_3)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		DrawPanel(P_0.x, P_0.y, P_0.width, P_0.height, P_2, P_3, false);
		if (P_1 > 0.01f)
		{
			GraphicsDraw.FillRectGl(P_0.x + 1f, P_0.y + 1f, P_0.width - 2f, P_0.height - 2f, new Color(1f, 1f, 1f, P_1 * 0.14f));
			float num = Mathf.Max(6f, (P_0.width - 10f) * P_1);
			GraphicsDraw.FillRectGl(P_0.x + (P_0.width - num) * 0.5f, P_0.yMax - 2f, num, 1.5f, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.92f * P_1));
		}
	}

	private static void DrawPanelText(Rect P_0, string P_1, float P_2, bool P_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Color val = Color.Lerp(UiTheme.F0339, UiTheme.F0337, Mathf.Clamp01(0.42f + P_2 * 0.58f));
		GUIStyle val2 = (P_3 ? UiTheme.F0384 : UiTheme.F0382);
		UiTheme.DrawText(P_0, P_1, val2, val);
	}

	private Rect GetInfoBarRect(CheatConfig P_0)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Screen.height - 36f;
		if (P_0.Watermark && P_0.WatermarkCorner == 2)
		{
			num -= 30f;
		}
		return UiTheme.PixelRect(14f, num, F1285, 23f);
	}

	private void DrawInfoBarPanel(CheatConfig P_0, Color P_1, Color P_2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Rect infoBarRect = GetInfoBarRect(P_0);
		DrawPanel(infoBarRect.x, infoBarRect.y, infoBarRect.width, infoBarRect.height, P_1, P_2);
		GraphicsDraw.FillCircleGl(new Vector2(infoBarRect.x + 10.5f, infoBarRect.y + infoBarRect.height * 0.5f), 2.5f, UiTheme.F0324, 8);
	}

	private void DrawInfoBarText(CheatConfig P_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Rect infoBarRect = GetInfoBarRect(P_0);
		UiTheme.DrawText(UiTheme.PixelRect(infoBarRect.x + 17f, infoBarRect.y, infoBarRect.width - 22f, infoBarRect.height), F1284, UiTheme.F0385, UiTheme.F0338);
	}

	private static Rect GetVitalsRect()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return UiTheme.PixelRect(((float)Screen.width - 286f) * 0.5f, (float)Screen.height - 40f, 286f, 25f);
	}

	private static void DrawVitalsPanel(PlayerLife P_0, Color P_1, Color P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		Rect vitalsRect = GetVitalsRect();
		DrawPanel(vitalsRect.x, vitalsRect.y, vitalsRect.width, vitalsRect.height, P_1, P_2);
		float num = (vitalsRect.width - 18f) / 4f;
		DrawVitalBar(vitalsRect.x + 9f, vitalsRect.y + 4f, num - 5f, P_0.health, new Color(0.9f, 0.92f, 0.96f, 0.85f), true);
		DrawVitalBar(vitalsRect.x + 9f + num, vitalsRect.y + 4f, num - 5f, P_0.stamina, new Color(0.76f, 0.82f, 0.9f, 0.72f), false);
		DrawVitalBar(vitalsRect.x + 9f + num * 2f, vitalsRect.y + 4f, num - 5f, P_0.food, new Color(0.84f, 0.86f, 0.9f, 0.78f), true);
		DrawVitalBar(vitalsRect.x + 9f + num * 3f, vitalsRect.y + 4f, num - 5f, P_0.water, new Color(0.76f, 0.84f, 0.94f, 0.78f), true);
	}

	private static void DrawVitalsBars(PlayerLife P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		Rect vitalsRect = GetVitalsRect();
		float num = (vitalsRect.width - 18f) / 4f;
		DrawVitalLabel(vitalsRect.x + 9f, vitalsRect.y + 4f, num - 5f, hpLabels, P_0.health, true);
		DrawVitalLabel(vitalsRect.x + 9f + num, vitalsRect.y + 4f, num - 5f, stmLables, P_0.stamina, false);
		DrawVitalLabel(vitalsRect.x + 9f + num * 2f, vitalsRect.y + 4f, num - 5f, foodLabels, P_0.food, true);
		DrawVitalLabel(vitalsRect.x + 9f + num * 3f, vitalsRect.y + 4f, num - 5f, waterLabels, P_0.water, true);
	}

	private static void DrawVitalBar(float P_0, float P_1, float P_2, int P_3, Color P_4, bool P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Color val = P_4;
		if (P_5 && P_3 <= 20)
		{
			val = UiTheme.F0344;
		}
		else if (P_5 && P_3 <= 35)
		{
			val = UiTheme.F0345;
		}
		float num = P_1 + 14f;
		GraphicsDraw.FillRectGl(P_0, num, P_2, 2f, new Color(1f, 1f, 1f, 0.1f));
		GraphicsDraw.FillRectGl(P_0, num, P_2 * Mathf.Clamp01((float)P_3 * 0.01f), 2f, val);
	}

	private static void DrawVitalLabel(float P_0, float P_1, float P_2, string[] P_3, int P_4, bool P_5)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(P_4, 0, 100);
		Color val;
		if (P_5 && P_4 <= 20)
		{
			val = UiTheme.F0344;
		}
		else
		{
			val = ((P_5 && P_4 <= 35) ? UiTheme.F0345 : UiTheme.F0338);
		}
		UiTheme.DrawText(UiTheme.PixelRect(P_0, P_1, P_2, 12f), P_3[num], UiTheme.F0384, val);
	}

	private uint GetSpotifyPositionMs(float P_0)
	{
		if (!F1287)
		{
			return 0u;
		}
		if (!F1288)
		{
			return F1291;
		}
		float num = Mathf.Max(0f, (P_0 - F1293) * 1000f);
		ulong num2 = (ulong)(F1291 + Mathf.RoundToInt(num));
		if (F1292 != 0 && num2 > F1292)
		{
			num2 = F1292;
		}
		return (uint)num2;
	}

	private void DrawSpotifyPanel(Rect P_0, float P_1, Color P_2, Color P_3)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		DrawPanel(P_0.x, P_0.y, P_0.width, P_0.height, P_2, P_3);
		Color val = new Color(0.114f, 0.725f, 0.329f, 1f);
		Color val2 = ((F1287 && F1288) ? new Color(val.r, val.g, val.b, 0.18f) : new Color(1f, 1f, 1f, 0.06f));
		Color val3;
		if (F1287)
		{
			val3 = (F1288 ? val : UiTheme.F0339);
		}
		else
		{
			val3 = UiTheme.F0340;
		}
		float num = P_0.x + 8f;
		float num2 = P_0.y + 8f;
		GraphicsDraw.FillRectGl(num, num2, 26f, 26f, val2);
		GraphicsDraw.FillRoundedRect(num, num2, 26f, 26f, new Color(val3.r, val3.g, val3.b, 0.28f));
		for (int i = 0; i < 3; i++)
		{
			float num3;
			if (F1287 && F1288)
			{
				num3 = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(P_1 * (6.2f + (float)i * 1.4f) + (float)i * 1.8f));
			}
			else
			{
				num3 = (F1287 ? 0.28f : 0.16f);
			}
			float num4 = Mathf.Max(3f, 14f * num3);
			float num5 = num + 6f + (float)i * 5f;
			float num6 = num2 + 20f - num4;
			GraphicsDraw.FillRectGl(num5, num6, 3f, num4, val3);
		}
		float num7 = P_0.x + 8f;
		float num8 = P_0.yMax - 4.5f;
		float num9 = P_0.width - 16f;
		GraphicsDraw.FillRectGl(num7, num8, num9, 2f, new Color(1f, 1f, 1f, 0.08f));
		if (F1287 && F1292 != 0)
		{
			float num10 = Mathf.Clamp01((float)GetSpotifyPositionMs(P_1) / (float)F1292);
			GraphicsDraw.FillRectGl(num7, num8, Mathf.Max(2f, num9 * num10), 2f, F1288 ? val : UiTheme.F0339);
		}
		else if (F1287 && F1288)
		{
			float num11 = 0.5f + 0.5f * Mathf.Sin(P_1 * 2.4f);
			GraphicsDraw.FillRectGl(num7, num8, num9 * (0.32f + num11 * 0.36f), 2f, val);
		}
	}

	private void DrawSpotifyText(Rect P_0, float P_1)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (F1287)
		{
			text = (string.IsNullOrEmpty(F1289) ? "Spotify Idle" : F1289);
		}
		else
		{
			text = "Spotify";
		}
		string text2;
		if (F1287)
		{
			if (string.IsNullOrEmpty(F1290))
			{
				text2 = (F1288 ? "Playing" : "Paused");
			}
			else
			{
				text2 = F1290;
			}
		}
		else
		{
			text2 = "Open Spotify to show track";
		}
		string text3 = "";
		if (F1287 && F1292 != 0)
		{
			int num = (int)(GetSpotifyPositionMs(P_1) / 1000);
			int num2 = (int)(F1292 / 1000);
			if (num != F1295 || num2 != F1296)
			{
				F1295 = num;
				F1296 = num2;
				F1294 = $"{num / 60}:{num % 60:00}/{num2 / 60}:{num2 % 60:00}";
			}
			text3 = F1294;
		}
		else if (F1287)
		{
			text3 = (F1288 ? "LIVE" : "PAUSED");
		}
		float num3 = ((!string.IsNullOrEmpty(text3)) ? 62f : 0f);
		float num4 = P_0.x + 41f;
		float num5 = Mathf.Max(40f, P_0.width - 49f - num3);
		if (!string.Equals(text, F1298, StringComparison.Ordinal))
		{
			F1298 = text;
			F1265.text = text;
			F1297 = ((UiTheme.F0380 != null) ? Mathf.Ceil(UiTheme.F0380.CalcSize(F1265).x) : num5);
		}
		Rect val = UiTheme.PixelRect(num4, P_0.y + 6f, num5, 17f);
		if (F1297 > num5 + 4f)
		{
			float num6 = F1297 - num5 + 18f;
			float num7 = Mathf.Clamp(Mathf.Repeat(P_1 * 24f, num6 + 48f) - 24f, 0f, num6);
			GUI.BeginClip(val);
			UiTheme.DrawText(new Rect(0f - num7, 0f, F1297 + 8f, val.height), text, UiTheme.F0380, F1287 ? UiTheme.F0337 : UiTheme.F0339);
			GUI.EndClip();
		}
		else
		{
			UiTheme.DrawText(val, text, UiTheme.F0380, F1287 ? UiTheme.F0337 : UiTheme.F0339);
		}
		UiTheme.DrawText(UiTheme.PixelRect(num4, P_0.y + 22f, num5, 14f), text2, UiTheme.F0385, UiTheme.F0339);
		if (!string.IsNullOrEmpty(text3))
		{
			UiTheme.DrawText(UiTheme.PixelRect(P_0.xMax - num3 - 7f, P_0.y + 22f, num3, 14f), text3, UiTheme.F0386, F1288 ? UiTheme.F0343 : UiTheme.F0339);
		}
	}

	public HudWidgets()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
	}
}
