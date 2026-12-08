using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class NotificationFeed
{
	private sealed class T0140
	{
		public string F1328;

		public string F1329;

		public string F1330;

		public int F1331;

		public float F1332;

		public float F1333;

		public float F1334;

		public float F1335;

		public bool F1336;
	}

	private const int F1323 = 6;

	private readonly List<T0140> F1324 = new List<T0140>(8);

	private readonly Dictionary<string, bool> F1325 = new Dictionary<string, bool>(128);

	private readonly GUIContent F1326 = new GUIContent();

	private bool F1327;

	public void PrimeEnabledState(CheatConfig P_0, SettingsSearchIndex P_1)
	{
		F1325.Clear();
		if (P_0 != null && P_1 != null)
		{
			IReadOnlyList<SettingsSearchIndex.T0154> entries = P_1.Entries;
			for (int i = 0; i < entries.Count; i++)
			{
				SettingsSearchIndex.T0154 t = entries[i];
				F1325[t.F1531] = t.F1537(P_0);
			}
		}
		F1327 = true;
	}

	public void Push(string P_0, string P_1 = null, int P_2 = 0, string P_3 = "Studio", float P_4 = -1f)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return;
		}
		float num = ((P_4 > 0.2f) ? P_4 : 2.6f);
		if (F1324.Count > 0)
		{
			T0140 t = F1324[F1324.Count - 1];
			if (string.Equals(t.F1328, P_0, StringComparison.Ordinal))
			{
				t.F1329 = (string.IsNullOrEmpty(P_1) ? t.F1329 : P_1);
				t.F1331 = P_2;
				t.F1332 = num;
				t.F1333 = num;
				return;
			}
		}
		if (F1324.Count >= 6)
		{
			F1324.RemoveAt(0);
		}
		F1324.Add(new T0140
		{
			F1328 = P_0,
			F1329 = (P_1 ?? ""),
			F1330 = (P_3 ?? "System"),
			F1331 = P_2,
			F1332 = num,
			F1333 = num,
			F1334 = 0f,
			F1336 = false
		});
	}

	public void Tick(CheatConfig P_0, SettingsSearchIndex P_1, float P_2)
	{
		if (P_0 == null)
		{
			return;
		}
		if (!F1327 && P_1 != null)
		{
			PrimeEnabledState(P_0, P_1);
		}
		if (P_1 != null && F1327)
		{
			IReadOnlyList<SettingsSearchIndex.T0154> entries = P_1.Entries;
			for (int i = 0; i < entries.Count; i++)
			{
				SettingsSearchIndex.T0154 t = entries[i];
				bool flag = t.F1537(P_0);
				if (!F1325.TryGetValue(t.F1531, out var value))
				{
					F1325[t.F1531] = flag;
				}
				else if (flag != value)
				{
					F1325[t.F1531] = flag;
					if (P_0.MenuNotifications && P_0.IsHudAllowed)
					{
						Push(t.F1532, flag ? "Enabled" : "Disabled", flag ? 1 : 2, t.F1533, P_0.NotificationDuration);
					}
				}
			}
		}
		float num = 1f - Mathf.Exp((0f - P_2) * 16f);
		for (int num2 = F1324.Count - 1; num2 >= 0; num2--)
		{
			T0140 t2 = F1324[num2];
			t2.F1333 -= P_2;
			bool flag2 = t2.F1333 <= 0.28f;
			t2.F1334 = Mathf.Lerp(t2.F1334, flag2 ? 0f : 1f, num);
			if (t2.F1333 <= 0f)
			{
				F1324.RemoveAt(num2);
			}
		}
	}

	public void Draw(CheatConfig P_0)
	{
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || !P_0.MenuNotifications || !P_0.IsHudAllowed || F1324.Count == 0 || (int)Event.current.type != 7)
		{
			return;
		}
		UiTheme.EnsureStyles();
		UiTheme.ApplyTheme(P_0);
		bool flag = P_0.NotificationCorner == 1 || P_0.NotificationCorner == 3;
		bool flag2 = P_0.NotificationCorner == 2 || P_0.NotificationCorner == 3;
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		float num2 = 1f - Mathf.Exp((0f - num) * 20f);
		Color color = GUI.color;
		int depth = GUI.depth;
		GUI.depth = -32500;
		try
		{
			for (int i = 0; i < F1324.Count; i++)
			{
				T0140 t = F1324[i];
				int num3 = F1324.Count - 1 - i;
				F1326.text = t.F1328;
				float num4 = Mathf.Clamp(((UiTheme.F0380 != null) ? UiTheme.F0380.CalcSize(F1326).x : 140f) + 110f, 224f, 320f);
				float num5 = (flag2 ? ((float)Screen.height - 16f - 44f - (float)num3 * 51f) : (16f + (float)num3 * 51f));
				if (!t.F1336)
				{
					t.F1335 = num5 + (flag2 ? 16f : (-16f));
					t.F1336 = true;
				}
				else
				{
					t.F1335 = Mathf.Lerp(t.F1335, num5, num2);
				}
				float num6 = FxTextureLibrary.EaseOutCubic(Mathf.Clamp01(t.F1334));
				float num7 = (1f - num6) * (num4 + 24f);
				Rect val = UiTheme.PixelRect(flag ? ((float)Screen.width - 16f - num4 + num7) : (16f - num7), t.F1335, num4, 44f);
				float num8 = Mathf.Clamp01(num6 * 1.15f);
				if (!(num8 <= 0.01f))
				{
					GUI.color = new Color(1f, 1f, 1f, num8);
					UiTheme.DrawStyleRect(val, UiTheme.F0372, 0.96f);
					Color val2 = UiTheme.F0324;
					string text = "Info";
					if (t.F1331 == 1)
					{
						val2 = UiTheme.F0343;
						text = "On";
					}
					else if (t.F1331 == 2)
					{
						val2 = UiTheme.F0346;
						text = "Off";
					}
					else if (t.F1331 == 3)
					{
						val2 = UiTheme.F0345;
						text = "Warn";
					}
					GraphicsDraw.FillRect(val.x + 8f, val.y, Mathf.Max(4f, val.width - 16f), 1f, new Color(1f, 1f, 1f, 0.08f * num8));
					Texture2D val3 = M1554(t.F1330, t.F1331);
					UiTheme.DrawIcon(new Rect(val.x + 12f, val.y + (val.height - 14f) * 0.5f, 14f, 14f), val3, new Color(val2.r, val2.g, val2.b, 0.92f * num8));
					float num9 = val.x + 34f;
					float num10 = 36f;
					float num11 = val.width - 46f - num10;
					UiTheme.DrawText(UiTheme.PixelRect(num9, val.y + 6f, num11, 17f), t.F1328, UiTheme.F0380, new Color(UiTheme.F0337.r, UiTheme.F0337.g, UiTheme.F0337.b, num8));
					string text2 = (string.IsNullOrEmpty(t.F1329) ? t.F1330 : (t.F1330 + " · " + t.F1329));
					UiTheme.DrawText(UiTheme.PixelRect(num9, val.y + 22f, num11, 15f), text2, UiTheme.F0385, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, num8));
					UiTheme.DrawDot(new Rect(val.xMax - 16f, val.y + 13f, 5f, 5f), new Color(val2.r, val2.g, val2.b, num8));
					UiTheme.DrawText(UiTheme.PixelRect(val.xMax - num10 - 20f, val.y + 7f, num10, 16f), text, UiTheme.F0386, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, num8));
					float num12 = Mathf.Clamp01(t.F1333 / Mathf.Max(0.1f, t.F1332));
					float num13 = (val.width - 16f) * num12;
					GraphicsDraw.FillRect(val.x + 8f, val.yMax - 1.5f, num13, 1f, new Color(val2.r, val2.g, val2.b, 0.65f * num8));
				}
			}
		}
		finally
		{
			GUI.color = color;
			GUI.depth = depth;
		}
	}

	private static Texture2D M1554(string P_0, int P_1)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			string text = P_0.ToLowerInvariant();
			if (text.Contains("combat"))
			{
				return EmbeddedAssetStore.LoadIcon("aim") ?? UiTextureLibrary.F0062;
			}
			if (text.Contains("visual") || text.Contains("hud"))
			{
				return EmbeddedAssetStore.LoadIcon("eye") ?? UiTextureLibrary.F0059;
			}
			if (text.Contains("chams"))
			{
				return EmbeddedAssetStore.LoadIcon("layers") ?? UiTextureLibrary.F0060;
			}
			if (text.Contains("world"))
			{
				return EmbeddedAssetStore.LoadIcon("globe") ?? UiTextureLibrary.F0065;
			}
			if (text.Contains("remover"))
			{
				return EmbeddedAssetStore.LoadIcon("sliders") ?? UiTextureLibrary.F0070;
			}
			if (text.Contains("pet") || text.Contains("effect"))
			{
				return EmbeddedAssetStore.LoadIcon("spark") ?? UiTextureLibrary.F0074;
			}
			if (text.Contains("player") || text.Contains("vehicle"))
			{
				return EmbeddedAssetStore.LoadIcon("shield") ?? UiTextureLibrary.F0063;
			}
		}
		return P_1 switch
		{
			1 => UiTextureLibrary.F0074 ?? UiTextureLibrary.F0058, 
			2 => UiTextureLibrary.F0070 ?? UiTextureLibrary.F0058, 
			_ => EmbeddedAssetStore.LoadLogo(0) ?? UiTextureLibrary.F0058, 
		};
	}

	public NotificationFeed()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
	}
}
