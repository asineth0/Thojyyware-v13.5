using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public static class GraphicsDraw
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct T0047
	{
		public float F0317;

		public float F0318;
	}

	private static Texture2D whiteTexture;

	private static Material glMaterial;

	private static bool glActive;

	private static readonly GUIContent measureContent = new GUIContent();

	private static readonly Dictionary<string, Vector2>[] textSizeCache = new Dictionary<string, Vector2>[4]
	{
		new Dictionary<string, Vector2>(256, StringComparer.Ordinal),
		new Dictionary<string, Vector2>(256, StringComparer.Ordinal),
		new Dictionary<string, Vector2>(128, StringComparer.Ordinal),
		new Dictionary<string, Vector2>(128, StringComparer.Ordinal)
	};

	private static readonly Dictionary<int, Vector2> textSizeHashCache = new Dictionary<int, Vector2>(128);

	private static readonly Vector3[] batchWorldPoints = new Vector3[8];

	private static readonly Vector3[] batchWorldPointsTemp = new Vector3[8];

	private static readonly Vector2[] batchScreenPoints = new Vector2[8];

	private static readonly bool[] batchVisible = new bool[8];

	private static readonly Vector2[] F0299 = new Vector2[64];

	private static readonly Vector2[] F0300 = new Vector2[64];

	private static Camera cachedCamera;

	private static int cachedFrame = -1;

	private static bool F0303;

	private static Matrix4x4 viewProjectionMatrix;

	private static Matrix4x4 worldToCameraMatrix;

	private static Rect pixelRect;

	private static float screenHeight;

	private static float F0308;

	private static float F0309;

	private static float F0310;

	private static float F0311;

	private static GUIStyle F0312;

	private static GUIStyle F0313;

	private static GUIStyle F0314;

	private static GUIStyle F0315;

	private static readonly int[,] boxEdgeIndices = new int[12, 2]
	{
		{ 0, 1 },
		{ 1, 2 },
		{ 2, 3 },
		{ 3, 0 },
		{ 4, 5 },
		{ 5, 6 },
		{ 6, 7 },
		{ 7, 4 },
		{ 0, 4 },
		{ 1, 5 },
		{ 2, 6 },
		{ 3, 7 }
	};

	public static Texture2D White
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)whiteTexture == (Object)null)
			{
				whiteTexture = new Texture2D(1, 1);
				whiteTexture.SetPixel(0, 0, Color.white);
				whiteTexture.Apply();
				((Object)whiteTexture).hideFlags = (HideFlags)61;
			}
			return whiteTexture;
		}
	}

	public static GUIStyle Label
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			if (F0312 == null)
			{
				GUIStyle val = new GUIStyle(GUI.skin.label)
				{
					font = UiTheme.UiFont,
					fontSize = 11,
					alignment = (TextAnchor)1,
					richText = false,
					wordWrap = false,
					padding = new RectOffset(0, 0, 0, 0)
				};
				val.normal.textColor = Color.white;
				F0312 = val;
			}
			else if ((Object)(object)F0312.font == (Object)null && (Object)(object)UiTheme.UiFont != (Object)null)
			{
				F0312.font = UiTheme.UiFont;
			}
			return F0312;
		}
	}

	public static GUIStyle LabelSmall
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			if (F0313 == null)
			{
				F0313 = new GUIStyle(Label)
				{
					fontSize = 10
				};
			}
			else if ((Object)(object)F0313.font == (Object)null && (Object)(object)UiTheme.UiFont != (Object)null)
			{
				F0313.font = UiTheme.UiFont;
			}
			return F0313;
		}
	}

	public static GUIStyle LabelLeft
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (F0314 == null)
			{
				F0314 = new GUIStyle(Label)
				{
					alignment = (TextAnchor)0,
					fontSize = 12
				};
			}
			return F0314;
		}
	}

	public static GUIStyle LabelBig
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (F0315 == null)
			{
				F0315 = new GUIStyle(Label)
				{
					fontSize = 12,
					fontStyle = (FontStyle)1
				};
			}
			return F0315;
		}
	}

	public static float[] SharedProjBatchInput => NativeSecurity.SharedBatchInputXyz;

	public static void FillRect(float P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		GUI.color = P_4;
		GUI.DrawTexture(new Rect(P_0, P_1, P_2, P_3), (Texture)(object)White);
		GUI.color = color;
	}

	public static void DrawRectOutline(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		FillRect(P_0, P_1, P_2, P_5, P_4);
		FillRect(P_0, P_1 + P_3 - P_5, P_2, P_5, P_4);
		FillRect(P_0, P_1, P_5, P_3, P_4);
		FillRect(P_0 + P_2 - P_5, P_1, P_5, P_3, P_4);
	}

	public static Color HealthColor(float P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Clamp01(P_0);
		Color val = new Color(0.98f, 0.3f, 0.39f);
		Color val2 = new Color(0.98f, 0.76f, 0.16f);
		Color val3 = new Color(0.2f, 0.87f, 0.58f);
		if (!(P_0 > 0.5f))
		{
			return Color.Lerp(val, val2, P_0 * 2f);
		}
		return Color.Lerp(val2, val3, (P_0 - 0.5f) * 2f);
	}

	public static Vector2 DrawText(float P_0, float P_1, string P_2, Color P_3, bool P_4 = true, bool P_5 = false, bool P_6 = true)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return DrawTextInternal(P_0, P_1, P_2, P_3, P_5 ? LabelBig : (P_4 ? Label : LabelLeft), P_4, P_6);
	}

	public static Vector2 DrawSmallText(float P_0, float P_1, string P_2, Color P_3, bool P_4 = true, bool P_5 = true)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return DrawTextInternal(P_0, P_1, P_2, P_3, LabelSmall, P_4, P_5);
	}

	private static int GetStyleSlot(GUIStyle P_0)
	{
		if (P_0 == F0312)
		{
			return 0;
		}
		if (P_0 == F0313)
		{
			return 1;
		}
		if (P_0 == F0314)
		{
			return 2;
		}
		if (P_0 == F0315)
		{
			return 3;
		}
		return -1;
	}

	private static Vector2 MeasureText(GUIStyle P_0, string P_1)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_1))
		{
			return Vector2.zero;
		}
		int styleSlot = GetStyleSlot(P_0);
		if (styleSlot >= 0)
		{
			Dictionary<string, Vector2> dictionary = textSizeCache[styleSlot];
			if (dictionary.TryGetValue(P_1, out var value))
			{
				return value;
			}
			if (dictionary.Count >= 768)
			{
				dictionary.Clear();
			}
			measureContent.text = P_1;
			return dictionary[P_1] = P_0.CalcSize(measureContent);
		}
		int key = ((((object)P_0)?.GetHashCode() ?? 0) * 397) ^ StringComparer.Ordinal.GetHashCode(P_1);
		if (textSizeHashCache.TryGetValue(key, out var value2))
		{
			return value2;
		}
		if (textSizeHashCache.Count >= 512)
		{
			textSizeHashCache.Clear();
		}
		measureContent.text = P_1;
		Vector2 val2 = P_0.CalcSize(measureContent);
		textSizeHashCache[key] = val2;
		return val2;
	}

	public static Vector2 GetTextSize(string P_0, bool P_1 = false, int P_2 = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_0))
		{
			return Vector2.zero;
		}
		return MeasureText((P_2 == 3 && !P_1) ? LabelSmall : (P_1 ? LabelBig : Label), P_0);
	}

	public static void DrawBadgeBackground(float P_0, float P_1, Vector2 P_2, float P_3, Color P_4, float P_5 = 0.62f, int P_6 = 0)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		float num;
		switch (P_6)
		{
		case 1:
		case 3:
			return;
		default:
			num = 12f;
			break;
		case 2:
			num = 14f;
			break;
		}
		float num2 = num;
		float num3 = ((P_6 == 2) ? 5f : 3f);
		float num4 = Mathf.Round(P_2.x + num2);
		float num5 = Mathf.Round(P_2.y + num3);
		float num6 = Mathf.Round(P_0 - num4 * 0.5f);
		float num7 = Mathf.Round(P_1 - 1f);
		if (P_6 == 2)
		{
			FillRectGl(num6 - 1f, num7 - 1f, num4 + 2f, num5 + 2f, new Color(0.01f, 0.015f, 0.025f, 0.85f * P_3));
			FillRectGl(num6, num7, num4, num5, new Color(0.045f, 0.055f, 0.09f, Mathf.Clamp01(P_5 + 0.14f) * P_3));
			FillRectGl(num6, num7, num4, 2f, new Color(P_4.r, P_4.g, P_4.b, 0.96f * P_3));
			FillRectGl(num6, num7 + num5 - 1f, num4, 1f, new Color(1f, 1f, 1f, 0.1f * P_3));
			FillRectGl(num6, num7 + 2f, 1f, num5 - 3f, new Color(1f, 1f, 1f, 0.08f * P_3));
			FillRectGl(num6 + num4 - 1f, num7 + 2f, 1f, num5 - 3f, new Color(1f, 1f, 1f, 0.08f * P_3));
		}
		else
		{
			FillRectGl(num6, num7, num4, num5, new Color(0.032f, 0.04f, 0.068f, P_5 * P_3));
			FillRectGl(num6, num7, num4, 1f, new Color(1f, 1f, 1f, 0.11f * P_3));
			FillRectGl(num6, num7 + num5 - 1f, num4, 1f, new Color(0f, 0f, 0f, 0.45f * P_3));
			FillRectGl(num6, num7 + 1f, 2f, num5 - 2f, new Color(P_4.r, P_4.g, P_4.b, 0.96f * P_3));
		}
	}

	public static void DrawBadgeText(float P_0, float P_1, Vector2 P_2, string P_3, Color P_4, bool P_5 = false, int P_6 = 0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(P_3) && (int)Event.current.type == 7)
		{
			switch (P_6)
			{
			case 1:
				DrawTextInternal(P_0, P_1, P_3, P_4, P_5 ? LabelBig : Label, true);
				return;
			case 3:
				DrawTextInternal(P_0, P_1 + 2f, P_3, P_4, P_5 ? Label : LabelSmall, true);
				return;
			}
			GUIStyle val = (P_5 ? LabelBig : Label);
			float num = ((P_6 == 2) ? 14f : 12f);
			float num2 = Mathf.Round(P_2.x + num);
			float num3 = Mathf.Round(P_0 - num2 * 0.5f);
			float num4 = Mathf.Round(P_1 - 1f);
			float num5 = ((P_6 == 2) ? Mathf.Round(P_0 - P_2.x * 0.5f) : (num3 + 7f));
			float num6 = num4 + ((P_6 == 2) ? 2.5f : 1.5f);
			Rect val2 = new Rect(num5, num6, P_2.x + 4f, P_2.y);
			measureContent.text = P_3;
			Color color = GUI.color;
			TextAnchor alignment = val.alignment;
			val.alignment = (TextAnchor)0;
			GUI.color = new Color(0f, 0f, 0f, P_4.a * 0.72f);
			val.Draw(new Rect(val2.x + 0.75f, val2.y + 1f, val2.width, val2.height), measureContent, false, false, false, false);
			GUI.color = P_4;
			val.Draw(val2, measureContent, false, false, false, false);
			val.alignment = alignment;
			GUI.color = color;
		}
	}

	public static Vector2 DrawBadge(float P_0, float P_1, string P_2, Color P_3, Color P_4, bool P_5 = false, float P_6 = 0.62f, int P_7 = 0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_2))
		{
			return Vector2.zero;
		}
		Vector2 textSize = GetTextSize(P_2, P_5, P_7);
		if ((int)Event.current.type != 7)
		{
			return textSize;
		}
		switch (P_7)
		{
		case 1:
			DrawTextInternal(P_0, P_1, P_2, P_3, P_5 ? LabelBig : Label, true);
			return textSize;
		case 3:
			DrawTextInternal(P_0, P_1 + 2f, P_2, P_3, P_5 ? Label : LabelSmall, true);
			return textSize;
		default:
		{
			GUIStyle val = (P_5 ? LabelBig : Label);
			float num = ((P_7 == 2) ? 14f : 12f);
			float num2 = ((P_7 == 2) ? 5f : 3f);
			float num3 = Mathf.Round(textSize.x + num);
			float num4 = Mathf.Round(textSize.y + num2);
			float num5 = Mathf.Round(P_0 - num3 * 0.5f);
			float num6 = Mathf.Round(P_1 - 1f);
			if (P_7 == 2)
			{
				FillRect(num5 - 1f, num6 - 1f, num3 + 2f, num4 + 2f, new Color(0.01f, 0.015f, 0.025f, 0.85f * P_3.a));
				FillRect(num5, num6, num3, num4, new Color(0.045f, 0.055f, 0.09f, Mathf.Clamp01(P_6 + 0.14f) * P_3.a));
				FillRect(num5, num6, num3, 2f, new Color(P_4.r, P_4.g, P_4.b, 0.96f * P_3.a));
				FillRect(num5, num6 + num4 - 1f, num3, 1f, new Color(1f, 1f, 1f, 0.1f * P_3.a));
			}
			else
			{
				FillRect(num5, num6, num3, num4, new Color(0.032f, 0.04f, 0.068f, P_6 * P_3.a));
				FillRect(num5, num6, num3, 1f, new Color(1f, 1f, 1f, 0.11f * P_3.a));
				FillRect(num5, num6 + num4 - 1f, num3, 1f, new Color(0f, 0f, 0f, 0.45f * P_3.a));
				FillRect(num5, num6 + 1f, 2f, num4 - 2f, new Color(P_4.r, P_4.g, P_4.b, 0.96f * P_3.a));
			}
			float num7 = ((P_7 == 2) ? Mathf.Round(P_0 - textSize.x * 0.5f) : (num5 + 7f));
			float num8 = num6 + ((P_7 == 2) ? 2.5f : 1.5f);
			Rect val2 = new Rect(num7, num8, textSize.x + 4f, textSize.y);
			measureContent.text = P_2;
			Color color = GUI.color;
			TextAnchor alignment = val.alignment;
			val.alignment = (TextAnchor)0;
			GUI.color = new Color(0f, 0f, 0f, P_3.a * 0.72f);
			val.Draw(new Rect(val2.x + 0.75f, val2.y + 1f, val2.width, val2.height), measureContent, false, false, false, false);
			GUI.color = P_3;
			val.Draw(val2, measureContent, false, false, false, false);
			val.alignment = alignment;
			GUI.color = color;
			return textSize;
		}
		}
	}

	private static Vector2 DrawTextInternal(float P_0, float P_1, string P_2, Color P_3, GUIStyle P_4, bool P_5, bool P_6 = true)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_2))
		{
			return Vector2.zero;
		}
		Vector2 val = MeasureText(P_4, P_2);
		if ((int)Event.current.type != 7)
		{
			return val;
		}
		float num = Mathf.Round(P_5 ? (P_0 - val.x * 0.5f) : P_0);
		float num2 = Mathf.Round(P_1);
		Rect val2 = new Rect(num, num2, val.x + 4f, val.y);
		measureContent.text = P_2;
		Color color = GUI.color;
		if (P_6)
		{
			GUI.color = new Color(0f, 0f, 0f, P_3.a * 0.72f);
			P_4.Draw(new Rect(val2.x + 0.75f, val2.y + 1f, val2.width, val2.height), measureContent, false, false, false, false);
		}
		GUI.color = P_3;
		P_4.Draw(val2, measureContent, false, false, false, false);
		GUI.color = color;
		return val;
	}

	public static void DrawLine(Vector2 P_0, Vector2 P_1, Color P_2, float P_3 = 1f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = P_1 - P_0;
		if (!(val.sqrMagnitude < 0.5f))
		{
			Matrix4x4 matrix = GUI.matrix;
			float num = Mathf.Atan2(P_1.y - P_0.y, P_1.x - P_0.x) * 57.29578f;
			float num2 = Vector2.Distance(P_0, P_1);
			GUI.matrix = Matrix4x4.identity;
			GUIUtility.RotateAroundPivot(num, P_0);
			GUI.matrix = matrix * GUI.matrix;
			FillRect(P_0.x, P_0.y - P_3 / 2f, num2, P_3, P_2);
			GUI.matrix = matrix;
		}
	}

	public static void DrawDot(Vector2 P_0, float P_1, Color P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		FillRect(P_0.x - P_1 / 2f - 1f, P_0.y - P_1 / 2f - 1f, P_1 + 2f, P_1 + 2f, Color.black);
		FillRect(P_0.x - P_1 / 2f, P_0.y - P_1 / 2f, P_1, P_1, P_2);
	}

	public static void SetCamera(Camera P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			cachedCamera = null;
			F0303 = false;
		}
		else
		{
			UpdateCameraMatrices(P_0);
			cachedFrame = Time.frameCount;
			F0303 = true;
		}
	}

	public static void ResetCamera()
	{
		F0303 = false;
	}

	private static void UpdateCameraMatrices(Camera P_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		cachedCamera = P_0;
		worldToCameraMatrix = P_0.worldToCameraMatrix;
		Matrix4x4 projectionMatrix = P_0.projectionMatrix;
		Matrix4x4 val = P_0.nonJitteredProjectionMatrix;
		if (Mathf.Abs(val.m00) < 1E-05f || Mathf.Abs(val.m11) < 1E-05f || Mathf.Abs(val.m00 - projectionMatrix.m00) > 0.01f)
		{
			val = projectionMatrix;
		}
		viewProjectionMatrix = val * worldToCameraMatrix;
		pixelRect = P_0.pixelRect;
		screenHeight = Screen.height;
		F0308 = worldToCameraMatrix.m20;
		F0309 = worldToCameraMatrix.m21;
		F0310 = worldToCameraMatrix.m22;
		F0311 = worldToCameraMatrix.m23;
	}

	private static bool EnsureCamera(Camera P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		if (!F0303 || cachedCamera != P_0 || cachedFrame != Time.frameCount)
		{
			UpdateCameraMatrices(P_0);
		}
		return true;
	}

	public static float GetViewDepth(Camera P_0, Vector3 P_1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!EnsureCamera(P_0))
		{
			return -1f;
		}
		return 0f - (F0308 * P_1.x + F0309 * P_1.y + F0310 * P_1.z + F0311);
	}

	public static bool WorldToScreen(Camera P_0, Vector3 P_1, out Vector2 P_2)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!EnsureCamera(P_0))
		{
			P_2 = default;
			return false;
		}
		if (0f - (F0308 * P_1.x + F0309 * P_1.y + F0310 * P_1.z + F0311) <= 0.05f)
		{
			P_2 = default;
			return false;
		}
		return NativeSecurity.ProjectWorld(ref viewProjectionMatrix, pixelRect, screenHeight, P_1, out P_2);
	}

	public static int WorldToScreenBatch(Camera P_0, float[] P_1, int P_2, Vector2[] P_3, bool[] P_4, float[] P_5 = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!EnsureCamera(P_0))
		{
			if (P_4 != null)
			{
				int num = Mathf.Min(P_2, P_4.Length);
				for (int i = 0; i < num; i++)
				{
					P_4[i] = false;
				}
			}
			return 0;
		}
		return NativeSecurity.ProjectWorldBatch(ref viewProjectionMatrix, pixelRect, screenHeight, P_1, P_2, P_3, P_4, P_5);
	}

	public static bool WorldToScreenSegment(Camera P_0, Vector3 P_1, Vector3 P_2, out Vector2 P_3, out Vector2 P_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		P_3 = default;
		P_4 = default;
		if (!EnsureCamera(P_0))
		{
			return false;
		}
		float num = 0f - (F0308 * P_1.x + F0309 * P_1.y + F0310 * P_1.z + F0311);
		float num2 = 0f - (F0308 * P_2.x + F0309 * P_2.y + F0310 * P_2.z + F0311);
		if (num < 0.14f && num2 < 0.14f)
		{
			return false;
		}
		if (num < 0.14f)
		{
			float num3 = (0.14f - num) / (num2 - num);
			P_1 = Vector3.Lerp(P_1, P_2, num3);
		}
		else if (num2 < 0.14f)
		{
			float num4 = (0.14f - num2) / (num - num2);
			P_2 = Vector3.Lerp(P_2, P_1, num4);
		}
		if (WorldToScreen(P_0, P_1, out P_3))
		{
			return WorldToScreen(P_0, P_2, out P_4);
		}
		return false;
	}

	public static bool IsPointOnScreen(Vector2 P_0, float P_1 = 60f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.x > 0f - P_1 && P_0.x < (float)Screen.width + P_1 && P_0.y > 0f - P_1)
		{
			return P_0.y < (float)Screen.height + P_1;
		}
		return false;
	}

	public static bool ClipLineToScreen(ref Vector2 P_0, ref Vector2 P_1, float P_2 = 64f)
	{
		return ClipLineToRect(ref P_0, ref P_1, 0f - P_2, 0f - P_2, (float)Screen.width + P_2, (float)Screen.height + P_2);
	}

	public static bool ClipLineToRect(ref Vector2 P_0, ref Vector2 P_1, float P_2, float P_3, float P_4, float P_5)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (float.IsNaN(P_0.x) || float.IsNaN(P_0.y) || float.IsInfinity(P_0.x) || float.IsInfinity(P_0.y) || float.IsNaN(P_1.x) || float.IsNaN(P_1.y) || float.IsInfinity(P_1.x) || float.IsInfinity(P_1.y))
		{
			return false;
		}
		float num = P_1.x - P_0.x;
		float num2 = P_1.y - P_0.y;
		T0047 t = default;
		t.F0318 = 0f;
		t.F0317 = 1f;
		if (!ClipTest1D(0f - num, P_0.x - P_2, ref t))
		{
			return false;
		}
		if (!ClipTest1D(num, P_4 - P_0.x, ref t))
		{
			return false;
		}
		if (!ClipTest1D(0f - num2, P_0.y - P_3, ref t))
		{
			return false;
		}
		if (!ClipTest1D(num2, P_5 - P_0.y, ref t))
		{
			return false;
		}
		Vector2 val = new Vector2(P_0.x + t.F0318 * num, P_0.y + t.F0318 * num2);
		Vector2 val2 = new Vector2(P_0.x + t.F0317 * num, P_0.y + t.F0317 * num2);
		P_0 = val;
		P_1 = val2;
		return true;
	}

	private static bool EnsureGlMaterial()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if ((Object)(object)glMaterial != (Object)null)
		{
			return true;
		}
		Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		glMaterial = new Material(val)
		{
			hideFlags = (HideFlags)61
		};
		glMaterial.SetInt("_SrcBlend", 5);
		glMaterial.SetInt("_DstBlend", 10);
		glMaterial.SetInt("_Cull", 0);
		glMaterial.SetInt("_ZWrite", 0);
		glMaterial.SetInt("_ZTest", 8);
		return true;
	}

	public static void M0391()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (Event.current != null && (int)Event.current.type == 7)
		{
			Color color = GUI.color;
			GUI.color = new Color(0f, 0f, 0f, 0.004f);
			GUI.DrawTexture(new Rect(0f, 0f, 1f, 1f), (Texture)(object)White);
			GUI.color = color;
		}
	}

	public static bool BeginGl2D()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (glActive || Event.current == null || (int)Event.current.type != 7 || !EnsureGlMaterial())
		{
			return false;
		}
		glMaterial.SetInt("_ZTest", 8);
		glMaterial.SetInt("_ZWrite", 0);
		glMaterial.SetPass(0);
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, (float)Screen.width, (float)Screen.height, 0f);
		GL.Begin(7);
		glActive = true;
		return true;
	}

	public static bool BeginGlWorld()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (glActive || Event.current == null || (int)Event.current.type != 7 || !EnsureGlMaterial())
		{
			return false;
		}
		glMaterial.SetInt("_ZTest", 8);
		glMaterial.SetInt("_ZWrite", 0);
		glMaterial.SetPass(0);
		GL.PushMatrix();
		GL.Begin(7);
		glActive = true;
		return true;
	}

	public static void EndGl()
	{
		if (glActive)
		{
			GL.End();
			GL.PopMatrix();
			glActive = false;
		}
	}

	public static void Shutdown()
	{
		EndGl();
		cachedCamera = null;
		F0303 = false;
		for (int i = 0; i < textSizeCache.Length; i++)
		{
			textSizeCache[i].Clear();
		}
		textSizeHashCache.Clear();
		NativeSecurity.FreeBatchBuffers();
		if ((Object)(object)whiteTexture != (Object)null)
		{
			Object.Destroy((Object)(object)whiteTexture);
			whiteTexture = null;
		}
		if ((Object)(object)glMaterial != (Object)null)
		{
			Object.Destroy((Object)(object)glMaterial);
			glMaterial = null;
		}
	}

	public static void FillRectGl(float P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		GL.Color(P_4);
		GL.Vertex3(P_0, P_1, 0f);
		GL.Vertex3(P_0 + P_2, P_1, 0f);
		GL.Vertex3(P_0 + P_2, P_1 + P_3, 0f);
		GL.Vertex3(P_0, P_1 + P_3, 0f);
	}

	public static void FillRectGradientGl(float P_0, float P_1, float P_2, float P_3, Color P_4, Color P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GL.Color(P_4);
		GL.Vertex3(P_0, P_1, 0f);
		GL.Vertex3(P_0 + P_2, P_1, 0f);
		GL.Color(P_5);
		GL.Vertex3(P_0 + P_2, P_1 + P_3, 0f);
		GL.Vertex3(P_0, P_1 + P_3, 0f);
	}

	public static void DrawLineGl(Vector2 P_0, Vector2 P_1, Color P_2, float P_3 = 1.4f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		float num = P_1.x - P_0.x;
		float num2 = P_1.y - P_0.y;
		float num3 = num * num + num2 * num2;
		if (!(num3 < 0.01f))
		{
			float num4 = P_3 * 0.5f / Mathf.Sqrt(num3);
			float num5 = (0f - num2) * num4;
			float num6 = num * num4;
			GL.Color(P_2);
			GL.Vertex3(P_0.x - num5, P_0.y - num6, 0f);
			GL.Vertex3(P_0.x + num5, P_0.y + num6, 0f);
			GL.Vertex3(P_1.x + num5, P_1.y + num6, 0f);
			GL.Vertex3(P_1.x - num5, P_1.y - num6, 0f);
		}
	}

	public static void DrawLineGradientGl(Vector2 P_0, Vector2 P_1, Color P_2, Color P_3, float P_4, float P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		float num = P_1.x - P_0.x;
		float num2 = P_1.y - P_0.y;
		float num3 = num * num + num2 * num2;
		if (!(num3 < 0.01f))
		{
			float num4 = 1f / Mathf.Sqrt(num3);
			float num5 = (0f - num2) * num4;
			float num6 = num * num4;
			float num7 = P_4 * 0.5f;
			float num8 = P_5 * 0.5f;
			GL.Color(P_2);
			GL.Vertex3(P_0.x - num5 * num7, P_0.y - num6 * num7, 0f);
			GL.Vertex3(P_0.x + num5 * num7, P_0.y + num6 * num7, 0f);
			GL.Color(P_3);
			GL.Vertex3(P_1.x + num5 * num8, P_1.y + num6 * num8, 0f);
			GL.Vertex3(P_1.x - num5 * num8, P_1.y - num6 * num8, 0f);
		}
	}

	public static void DrawLineGlow(Vector2 P_0, Vector2 P_1, Color P_2, float P_3 = 1.6f, float P_4 = 3.2f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Color val = new Color(P_2.r, P_2.g, P_2.b, P_2.a * 0.24f);
		DrawLineGl(P_0, P_1, val, P_3 * P_4);
		DrawLineGl(P_0, P_1, P_2, P_3);
	}

	public static void DrawLineGlowGl(Vector2 P_0, Vector2 P_1, Color P_2, float P_3 = 2.2f, float P_4 = 0.9f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		float num = P_1.x - P_0.x;
		float num2 = P_1.y - P_0.y;
		float num3 = num * num + num2 * num2;
		if (!(num3 < 0.04f))
		{
			float num4 = 1f / Mathf.Sqrt(num3);
			float num5 = (0f - num2) * num4;
			float num6 = num * num4;
			float num7 = Mathf.Max(0.25f, P_3 * 0.5f - P_4 * 0.35f);
			float num8 = num7 + Mathf.Max(0.2f, P_4);
			Color val = new Color(P_2.r, P_2.g, P_2.b, 0f);
			float num9 = num5 * num7;
			float num10 = num6 * num7;
			float num11 = num5 * num8;
			float num12 = num6 * num8;
			GL.Color(val);
			GL.Vertex3(P_0.x - num11, P_0.y - num12, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_0.x - num9, P_0.y - num10, 0f);
			GL.Vertex3(P_1.x - num9, P_1.y - num10, 0f);
			GL.Color(val);
			GL.Vertex3(P_1.x - num11, P_1.y - num12, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_0.x - num9, P_0.y - num10, 0f);
			GL.Vertex3(P_0.x + num9, P_0.y + num10, 0f);
			GL.Vertex3(P_1.x + num9, P_1.y + num10, 0f);
			GL.Vertex3(P_1.x - num9, P_1.y - num10, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_0.x + num9, P_0.y + num10, 0f);
			GL.Color(val);
			GL.Vertex3(P_0.x + num11, P_0.y + num12, 0f);
			GL.Vertex3(P_1.x + num11, P_1.y + num12, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_1.x + num9, P_1.y + num10, 0f);
		}
	}

	public static void DrawRingGl(Vector2 P_0, float P_1, Color P_2, float P_3 = 1.35f, int P_4 = 16)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (!(P_1 <= 0.15f) && P_4 >= 6 && !(P_2.a <= 0.002f))
		{
			float num = Mathf.Max(0.15f, P_1 - P_3 * 0.3f);
			float num2 = num + Mathf.Max(0.25f, P_3);
			Color val = new Color(P_2.r, P_2.g, P_2.b, 0f);
			float num3 = (float)Math.PI * 2f / (float)P_4;
			float num4 = 1f;
			float num5 = 0f;
			for (int i = 1; i <= P_4; i++)
			{
				float num6 = (float)i * num3;
				float num7 = Mathf.Cos(num6);
				float num8 = Mathf.Sin(num6);
				GL.Color(P_2);
				GL.Vertex3(P_0.x, P_0.y, 0f);
				GL.Vertex3(P_0.x + num4 * num, P_0.y + num5 * num, 0f);
				GL.Vertex3(P_0.x + num7 * num, P_0.y + num8 * num, 0f);
				GL.Vertex3(P_0.x, P_0.y, 0f);
				GL.Color(P_2);
				GL.Vertex3(P_0.x + num4 * num, P_0.y + num5 * num, 0f);
				GL.Color(val);
				GL.Vertex3(P_0.x + num4 * num2, P_0.y + num5 * num2, 0f);
				GL.Vertex3(P_0.x + num7 * num2, P_0.y + num8 * num2, 0f);
				GL.Color(P_2);
				GL.Vertex3(P_0.x + num7 * num, P_0.y + num8 * num, 0f);
				num4 = num7;
				num5 = num8;
			}
		}
	}

	public static void DrawPolylineGl(Vector2[] P_0, int P_1, Color P_2, float P_3 = 2.2f, float P_4 = 1.35f, float P_5 = 11f, bool P_6 = true, bool P_7 = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_1 < 2 || P_2.a <= 0.002f)
		{
			return;
		}
		int num = 0;
		F0299[num++] = P_0[0];
		Vector2 val6;
		for (int i = 1; i < P_1 - 1; i++)
		{
			Vector2 val = P_0[i - 1];
			Vector2 val2 = P_0[i];
			Vector2 val3 = P_0[i + 1];
			Vector2 val4 = val2 - val;
			Vector2 val5 = val3 - val2;
			float magnitude = val4.magnitude;
			float magnitude2 = val5.magnitude;
			if (magnitude < 1.2f || magnitude2 < 1.2f || P_5 <= 0.5f)
			{
				if (num < F0299.Length - 2)
				{
					val6 = val2 - F0299[num - 1];
					if (val6.sqrMagnitude > 0.09f)
					{
						F0299[num++] = val2;
					}
				}
				continue;
			}
			Vector2 val7 = val4 / magnitude;
			Vector2 val8 = val5 / magnitude2;
			float num2 = Vector2.Dot(val7, val8);
			if (num2 > 0.996f)
			{
				if (num < F0299.Length - 2)
				{
					val6 = val2 - F0299[num - 1];
					if (val6.sqrMagnitude > 0.09f)
					{
						F0299[num++] = val2;
					}
				}
				continue;
			}
			float num3 = ((num2 < -0.35f) ? 0.22f : 0.38f);
			float num4 = Mathf.Min(Mathf.Min(magnitude, magnitude2) * num3, P_5);
			if (num4 < 1f)
			{
				if (num < F0299.Length - 2)
				{
					val6 = val2 - F0299[num - 1];
					if (val6.sqrMagnitude > 0.09f)
					{
						F0299[num++] = val2;
					}
				}
				continue;
			}
			Vector2 val9 = val2 - val7 * num4;
			Vector2 val10 = val2 + val8 * num4;
			for (int j = 0; j <= 4; j++)
			{
				if (num >= F0299.Length - 2)
				{
					break;
				}
				float num5 = (float)j / 4f;
				float num6 = 1f - num5;
				Vector2 val11 = num6 * num6 * val9 + 2f * num6 * num5 * val2 + num5 * num5 * val10;
				val6 = val11 - F0299[num - 1];
				if (val6.sqrMagnitude > 0.09f)
				{
					F0299[num++] = val11;
				}
			}
		}
		Vector2 val12 = P_0[P_1 - 1];
		val6 = val12 - F0299[num - 1];
		if (val6.sqrMagnitude > 0.09f && num < F0299.Length)
		{
			F0299[num++] = val12;
		}
		if (num < 2)
		{
			if (P_6 | P_7)
			{
				DrawRingGl(P_0[0], Mathf.Max(0.6f, P_3 * 0.5f), P_2, P_4, 14);
			}
			return;
		}
		float num7 = Mathf.Max(0.2f, P_3 * 0.5f - P_4 * 0.35f);
		float num8 = num7 + Mathf.Max(0.25f, P_4);
		Color val13 = new Color(P_2.r, P_2.g, P_2.b, 0f);
		val6 = F0299[1] - F0299[0];
		Vector2 normalized = val6.normalized;
		val6 = F0299[num - 1] - F0299[num - 2];
		Vector2 normalized2 = val6.normalized;
		F0300[0] = new Vector2(0f - normalized.y, normalized.x);
		F0300[num - 1] = new Vector2(0f - normalized2.y, normalized2.x);
		for (int k = 1; k < num - 1; k++)
		{
			val6 = F0299[k] - F0299[k - 1];
			Vector2 normalized3 = val6.normalized;
			val6 = F0299[k + 1] - F0299[k];
			Vector2 normalized4 = val6.normalized;
			Vector2 val14 = new Vector2(0f - normalized3.y, normalized3.x);
			Vector2 val15 = new Vector2(0f - normalized4.y, normalized4.x);
			Vector2 val16 = val14 + val15;
			float sqrMagnitude = val16.sqrMagnitude;
			if (sqrMagnitude < 0.01f)
			{
				F0300[k] = val14;
				continue;
			}
			Vector2 val17 = val16 / Mathf.Sqrt(sqrMagnitude);
			float num9 = Vector2.Dot(val17, val14);
			float num10 = ((num9 > 0.62f) ? (1f / num9) : 1f);
			F0300[k] = val17 * num10;
		}
		for (int l = 0; l < num - 1; l++)
		{
			Vector2 val18 = F0299[l];
			Vector2 val19 = F0299[l + 1];
			Vector2 val20 = F0300[l];
			Vector2 val21 = F0300[l + 1];
			Vector2 val22 = val20 * num7;
			Vector2 val23 = val21 * num7;
			Vector2 val24 = val20 * num8;
			Vector2 val25 = val21 * num8;
			GL.Color(val13);
			GL.Vertex3(val18.x - val24.x, val18.y - val24.y, 0f);
			GL.Color(P_2);
			GL.Vertex3(val18.x - val22.x, val18.y - val22.y, 0f);
			GL.Vertex3(val19.x - val23.x, val19.y - val23.y, 0f);
			GL.Color(val13);
			GL.Vertex3(val19.x - val25.x, val19.y - val25.y, 0f);
			GL.Color(P_2);
			GL.Vertex3(val18.x - val22.x, val18.y - val22.y, 0f);
			GL.Vertex3(val18.x + val22.x, val18.y + val22.y, 0f);
			GL.Vertex3(val19.x + val23.x, val19.y + val23.y, 0f);
			GL.Vertex3(val19.x - val23.x, val19.y - val23.y, 0f);
			GL.Color(P_2);
			GL.Vertex3(val18.x + val22.x, val18.y + val22.y, 0f);
			GL.Color(val13);
			GL.Vertex3(val18.x + val24.x, val18.y + val24.y, 0f);
			GL.Vertex3(val19.x + val25.x, val19.y + val25.y, 0f);
			GL.Color(P_2);
			GL.Vertex3(val19.x + val23.x, val19.y + val23.y, 0f);
		}
		if (P_6)
		{
			M0404(F0299[0], F0300[0], -normalized, P_2, val13, num7, num8);
		}
		if (P_7)
		{
			M0404(F0299[num - 1], -F0300[num - 1], normalized2, P_2, val13, num7, num8);
		}
	}

	private static void M0404(Vector2 P_0, Vector2 P_1, Vector2 P_2, Color P_3, Color P_4, float P_5, float P_6)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = P_1;
		for (int i = 1; i <= 4; i++)
		{
			float num = (float)Math.PI * (float)i / 4f;
			Vector2 val2 = P_1 * Mathf.Cos(num) + P_2 * Mathf.Sin(num);
			GL.Color(P_3);
			GL.Vertex3(P_0.x, P_0.y, 0f);
			GL.Vertex3(P_0.x + val.x * P_5, P_0.y + val.y * P_5, 0f);
			GL.Vertex3(P_0.x + val2.x * P_5, P_0.y + val2.y * P_5, 0f);
			GL.Vertex3(P_0.x, P_0.y, 0f);
			GL.Color(P_3);
			GL.Vertex3(P_0.x + val.x * P_5, P_0.y + val.y * P_5, 0f);
			GL.Color(P_4);
			GL.Vertex3(P_0.x + val.x * P_6, P_0.y + val.y * P_6, 0f);
			GL.Vertex3(P_0.x + val2.x * P_6, P_0.y + val2.y * P_6, 0f);
			GL.Color(P_3);
			GL.Vertex3(P_0.x + val2.x * P_5, P_0.y + val2.y * P_5, 0f);
			val = val2;
		}
	}

	public static void FillRoundedRect(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1f)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		P_3 = Mathf.Round(P_3);
		if (!(P_2 < 2f) && !(P_3 < 2f))
		{
			Color val = new Color(0.015f, 0.02f, 0.035f, P_4.a * 0.85f);
			Color val2 = new Color(0.015f, 0.02f, 0.035f, P_4.a * 0.55f);
			FillRectGl(P_0 - 1f, P_1 - 1f, P_2 + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1 + P_3, P_2 + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1, 1f, P_3, val);
			FillRectGl(P_0 + P_2, P_1, 1f, P_3, val);
			if (P_2 > 4f && P_3 > 4f)
			{
				FillRectGl(P_0 + P_5, P_1 + P_5, P_2 - P_5 * 2f, 1f, val2);
				FillRectGl(P_0 + P_5, P_1 + P_3 - P_5 - 1f, P_2 - P_5 * 2f, 1f, val2);
				FillRectGl(P_0 + P_5, P_1 + P_5 + 1f, 1f, P_3 - P_5 * 2f - 2f, val2);
				FillRectGl(P_0 + P_2 - P_5 - 1f, P_1 + P_5 + 1f, 1f, P_3 - P_5 * 2f - 2f, val2);
			}
			FillRectGl(P_0, P_1, P_2, P_5, P_4);
			FillRectGl(P_0, P_1 + P_3 - P_5, P_2, P_5, P_4);
			FillRectGl(P_0, P_1 + P_5, P_5, Mathf.Max(0f, P_3 - P_5 * 2f), P_4);
			FillRectGl(P_0 + P_2 - P_5, P_1 + P_5, P_5, Mathf.Max(0f, P_3 - P_5 * 2f), P_4);
			if (P_2 >= 14f && P_3 >= 14f)
			{
				Color val3 = Color.Lerp(P_4, Color.white, 0.35f);
				val3.a = P_4.a;
				float num = Mathf.Clamp(Mathf.Round(Mathf.Min(P_2, P_3) * 0.14f), 2f, 5f);
				FillRectGl(P_0, P_1, num, P_5, val3);
				FillRectGl(P_0 + P_2 - num, P_1, num, P_5, val3);
				FillRectGl(P_0, P_1 + P_3 - P_5, num, P_5, val3);
				FillRectGl(P_0 + P_2 - num, P_1 + P_3 - P_5, num, P_5, val3);
			}
		}
	}

	public static void DrawCornerBox(float P_0, float P_1, float P_2, float P_3, Color P_4, bool P_5 = false, float P_6 = 1f)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		P_3 = Mathf.Round(P_3);
		if (!(P_2 < 4f) && !(P_3 < 4f))
		{
			float num = Mathf.Clamp(Mathf.Round(P_2 * 0.24f), 4f, 18f);
			float num2 = Mathf.Clamp(Mathf.Round(P_3 * 0.18f), 4f, 24f);
			Color val = new Color(0.015f, 0.02f, 0.035f, P_4.a * 0.85f);
			FillRectGl(P_0 - 1f, P_1 - 1f, num + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1, 1f, num2 + 1f, val);
			FillRectGl(P_0 + P_6, P_1 + P_6, Mathf.Max(0f, num - P_6), 1f, val);
			FillRectGl(P_0 + P_6, P_1 + P_6 + 1f, 1f, Mathf.Max(0f, num2 - P_6 - 1f), val);
			FillRectGl(P_0 + P_2 - num - 1f, P_1 - 1f, num + 2f, 1f, val);
			FillRectGl(P_0 + P_2, P_1, 1f, num2 + 1f, val);
			FillRectGl(P_0 + P_2 - num, P_1 + P_6, Mathf.Max(0f, num - P_6), 1f, val);
			FillRectGl(P_0 + P_2 - P_6 - 1f, P_1 + P_6 + 1f, 1f, Mathf.Max(0f, num2 - P_6 - 1f), val);
			FillRectGl(P_0 - 1f, P_1 + P_3, num + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1 + P_3 - num2 - 1f, 1f, num2 + 1f, val);
			FillRectGl(P_0 + P_6, P_1 + P_3 - P_6 - 1f, Mathf.Max(0f, num - P_6), 1f, val);
			FillRectGl(P_0 + P_6, P_1 + P_3 - num2, 1f, Mathf.Max(0f, num2 - P_6 - 1f), val);
			FillRectGl(P_0 + P_2 - num - 1f, P_1 + P_3, num + 2f, 1f, val);
			FillRectGl(P_0 + P_2, P_1 + P_3 - num2 - 1f, 1f, num2 + 1f, val);
			FillRectGl(P_0 + P_2 - num, P_1 + P_3 - P_6 - 1f, Mathf.Max(0f, num - P_6), 1f, val);
			FillRectGl(P_0 + P_2 - P_6 - 1f, P_1 + P_3 - num2, 1f, Mathf.Max(0f, num2 - P_6 - 1f), val);
			if (P_5)
			{
				Color val2 = new Color(P_4.r, P_4.g, P_4.b, P_4.a * 0.16f);
				FillRectGl(P_0, P_1 - 2f, num, 1f, val2);
				FillRectGl(P_0 + P_2 - num, P_1 - 2f, num, 1f, val2);
				FillRectGl(P_0, P_1 + P_3 + 1f, num, 1f, val2);
				FillRectGl(P_0 + P_2 - num, P_1 + P_3 + 1f, num, 1f, val2);
			}
			FillRectGl(P_0, P_1, num, P_6, P_4);
			FillRectGl(P_0, P_1 + P_6, P_6, Mathf.Max(0f, num2 - P_6), P_4);
			FillRectGl(P_0 + P_2 - num, P_1, num, P_6, P_4);
			FillRectGl(P_0 + P_2 - P_6, P_1 + P_6, P_6, Mathf.Max(0f, num2 - P_6), P_4);
			FillRectGl(P_0, P_1 + P_3 - P_6, num, P_6, P_4);
			FillRectGl(P_0, P_1 + P_3 - num2, P_6, Mathf.Max(0f, num2 - P_6), P_4);
			FillRectGl(P_0 + P_2 - num, P_1 + P_3 - P_6, num, P_6, P_4);
			FillRectGl(P_0 + P_2 - P_6, P_1 + P_3 - num2, P_6, Mathf.Max(0f, num2 - P_6), P_4);
		}
	}

	public static void DrawCornerBracketBox(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1.15f)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		P_3 = Mathf.Round(P_3);
		if (!(P_2 < 4f) && !(P_3 < 4f))
		{
			float num = Mathf.Clamp(Mathf.Round(P_2 * 0.22f), 3f, 11f);
			Color val = new Color(0.015f, 0.02f, 0.035f, P_4.a * 0.85f);
			FillRectGl(P_0 - 1f, P_1 - 1f, num + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1 + P_3, num + 2f, 1f, val);
			FillRectGl(P_0 - 1f, P_1, 1f, P_3, val);
			FillRectGl(P_0 + P_2 - num - 1f, P_1 - 1f, num + 2f, 1f, val);
			FillRectGl(P_0 + P_2 - num - 1f, P_1 + P_3, num + 2f, 1f, val);
			FillRectGl(P_0 + P_2, P_1, 1f, P_3, val);
			FillRectGl(P_0, P_1, P_5, P_3, P_4);
			FillRectGl(P_0 + P_5, P_1, num - P_5, P_5, P_4);
			FillRectGl(P_0 + P_5, P_1 + P_3 - P_5, num - P_5, P_5, P_4);
			FillRectGl(P_0 + P_2 - P_5, P_1, P_5, P_3, P_4);
			FillRectGl(P_0 + P_2 - num, P_1, num - P_5, P_5, P_4);
			FillRectGl(P_0 + P_2 - num, P_1 + P_3 - P_5, num - P_5, P_5, P_4);
			if (P_3 >= 24f)
			{
				Color val2 = new Color(P_4.r, P_4.g, P_4.b, P_4.a * 0.52f);
				float num2 = Mathf.Round(P_1 + P_3 * 0.5f);
				FillRectGl(P_0 + P_5, num2, 3f, 1f, val2);
				FillRectGl(P_0 + P_2 - P_5 - 3f, num2, 3f, 1f, val2);
			}
		}
	}

	public static void DrawRoundedOutline(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1.15f)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		P_3 = Mathf.Round(P_3);
		if (P_2 < 6f || P_3 < 6f)
		{
			FillRoundedRect(P_0, P_1, P_2, P_3, P_4);
			return;
		}
		float num = Mathf.Clamp(Mathf.Round(Mathf.Min(P_2, P_3) * 0.12f), 3f, 7f);
		Color val = new Color(0.015f, 0.02f, 0.035f, P_4.a * 0.78f);
		M0409(P_0, P_1, P_2, P_3, num, val, P_5 + 1.6f);
		M0409(P_0, P_1, P_2, P_3, num, P_4, P_5);
	}

	private static void M0409(float P_0, float P_1, float P_2, float P_3, float P_4, Color P_5, float P_6)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		float num = P_6 * 0.5f;
		float num2 = P_0 + num;
		float num3 = P_0 + P_2 - num;
		float num4 = P_1 + num;
		float num5 = P_1 + P_3 - num;
		FillRectGl(P_0 + P_4, P_1, P_2 - P_4 * 2f, P_6, P_5);
		FillRectGl(P_0 + P_4, P_1 + P_3 - P_6, P_2 - P_4 * 2f, P_6, P_5);
		FillRectGl(P_0, P_1 + P_4, P_6, P_3 - P_4 * 2f, P_5);
		FillRectGl(P_0 + P_2 - P_6, P_1 + P_4, P_6, P_3 - P_4 * 2f, P_5);
		M0410(P_0 + P_4, P_1 + P_4, P_4 - num, (float)Math.PI, 4.712389f, P_5, P_6);
		M0410(num3 - P_4 + num, num4 + P_4 - num, P_4 - num, -(float)Math.PI / 2f, 0f, P_5, P_6);
		M0410(num3 - P_4 + num, num5 - P_4 + num, P_4 - num, 0f, (float)Math.PI / 2f, P_5, P_6);
		M0410(num2 + P_4 - num, num5 - P_4 + num, P_4 - num, (float)Math.PI / 2f, (float)Math.PI, P_5, P_6);
	}

	private static void M0410(float P_0, float P_1, float P_2, float P_3, float P_4, Color P_5, float P_6)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = new Vector2(P_0 + Mathf.Cos(P_3) * P_2, P_1 + Mathf.Sin(P_3) * P_2);
		for (int i = 1; i <= 3; i++)
		{
			float num = Mathf.Lerp(P_3, P_4, (float)i / 3f);
			Vector2 val2 = new Vector2(P_0 + Mathf.Cos(num) * P_2, P_1 + Mathf.Sin(num) * P_2);
			DrawLineGl(val, val2, P_5, P_6);
			val = val2;
		}
	}

	public static void DrawGlassPanel(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1.25f)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		P_3 = Mathf.Round(P_3);
		if (!(P_2 < 4f) && !(P_3 < 4f))
		{
			FillRoundedRect(P_0, P_1, P_2, P_3, new Color(P_4.r, P_4.g, P_4.b, P_4.a * 0.3f));
			DrawCornerBox(P_0, P_1, P_2, P_3, P_4, true, P_5);
			float num = Mathf.Clamp(Mathf.Round(P_2 * 0.3f), 4f, 18f);
			float num2 = Mathf.Round(P_0 + (P_2 - num) * 0.5f);
			FillRectGl(num2, P_1, num, 1f, new Color(1f, 1f, 1f, P_4.a * 0.34f));
			FillRectGl(num2, P_1 + P_3 - 1f, num, 1f, new Color(P_4.r, P_4.g, P_4.b, P_4.a * 0.55f));
		}
	}

	public static void DrawVerticalSlider(float P_0, float P_1, float P_2, float P_3, float P_4 = 1f, bool P_5 = false)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		if (!(P_2 < 2f))
		{
			float num = Mathf.Clamp01(P_3);
			float num2 = (P_5 ? 3f : 2f);
			FillRectGl(P_0 - 1f, P_1 - 1f, num2 + 2f, P_2 + 2f, new Color(0.015f, 0.02f, 0.035f, 0.88f * P_4));
			FillRectGl(P_0, P_1, num2, P_2, new Color(0.04f, 0.05f, 0.085f, 0.76f * P_4));
			if (num > 0.005f)
			{
				float num3 = Mathf.Max(2f, Mathf.Round(P_2 * num));
				Color val = HealthColor(num);
				Color val2 = Color.Lerp(val, Color.white, 0.18f);
				Color val3 = Color.Lerp(val, Color.black, 0.14f);
				val2.a = P_4;
				val3.a = P_4;
				FillRectGradientGl(P_0, P_1 + (P_2 - num3), num2, num3, val2, val3);
			}
			if (P_5 && P_2 >= 18f)
			{
				Color val4 = new Color(0.015f, 0.02f, 0.035f, 0.72f * P_4);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.25f), num2, 1f, val4);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.5f), num2, 1f, val4);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.75f), num2, 1f, val4);
			}
		}
	}

	public static void DrawSliderTrack(float P_0, float P_1, float P_2, float P_3 = 1f, bool P_4 = false)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Round(P_0);
		P_1 = Mathf.Round(P_1);
		P_2 = Mathf.Round(P_2);
		if (!(P_2 < 2f))
		{
			float num = (P_4 ? 3f : 2f);
			FillRectGl(P_0 - 1f, P_1 - 1f, num + 2f, P_2 + 2f, new Color(0.015f, 0.02f, 0.035f, 0.78f * P_3));
			FillRectGl(P_0, P_1, num, P_2, new Color(0.06f, 0.075f, 0.12f, 0.72f * P_3));
			Color val = new Color(0.56f, 0.64f, 0.78f, 0.62f * P_3);
			Color val2 = new Color(0.36f, 0.42f, 0.54f, 0.52f * P_3);
			FillRectGradientGl(P_0, P_1, num, P_2, val, val2);
			if (P_4 && P_2 >= 18f)
			{
				Color val3 = new Color(0.015f, 0.02f, 0.035f, 0.65f * P_3);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.25f), num, 1f, val3);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.5f), num, 1f, val3);
				FillRectGl(P_0, Mathf.Round(P_1 + P_2 * 0.75f), num, 1f, val3);
			}
		}
	}

	public static void DrawDiamondMarker(Vector2 P_0, float P_1, Color P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Round(P_0.x);
		float num2 = Mathf.Round(P_0.y);
		Vector2 val = new Vector2(num, num2 - P_1);
		Vector2 val2 = new Vector2(num + P_1, num2);
		Vector2 val3 = new Vector2(num, num2 + P_1);
		Vector2 val4 = new Vector2(num - P_1, num2);
		Color val5 = new Color(0.02f, 0.03f, 0.05f, P_2.a * 0.78f);
		DrawLineGl(val, val2, val5, 2.2f);
		DrawLineGl(val2, val3, val5, 2.2f);
		DrawLineGl(val3, val4, val5, 2.2f);
		DrawLineGl(val4, val, val5, 2.2f);
		DrawLineGl(val, val2, P_2, 1.1f);
		DrawLineGl(val2, val3, P_2, 1.1f);
		DrawLineGl(val3, val4, P_2, 1.1f);
		DrawLineGl(val4, val, P_2, 1.1f);
		FillRectGl(num - 0.75f, num2 - 0.75f, 1.5f, 1.5f, new Color(1f, 1f, 1f, P_2.a));
	}

	public static void DrawWorldBox3D(Camera P_0, Transform P_1, Vector3 P_2, Vector3 P_3, Color P_4, float P_5 = 1.35f)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null || !EnsureCamera(P_0))
		{
			return;
		}
		Vector3 val = P_3 * 0.5f;
		Matrix4x4 localToWorldMatrix = P_1.localToWorldMatrix;
		Vector3[] array = batchWorldPoints;
		Vector3[] array2 = batchWorldPointsTemp;
		bool flag = true;
		float[] sharedProjBatchInput = SharedProjBatchInput;
		for (int i = 0; i < 8; i++)
		{
			Vector3 val2 = P_2 + new Vector3(((i & 1) == 0) ? (0f - val.x) : val.x, ((i & 2) == 0) ? (0f - val.y) : val.y, ((i & 4) == 0) ? (0f - val.z) : val.z);
			Vector3 val3 = (array[i] = localToWorldMatrix.MultiplyPoint3x4(val2));
			float num = 0f - (F0308 * val3.x + F0309 * val3.y + F0310 * val3.z + F0311);
			array2[i].z = num;
			if (num < 0.07f)
			{
				flag = false;
			}
			int num2 = i * 3;
			sharedProjBatchInput[num2] = val3.x;
			sharedProjBatchInput[num2 + 1] = val3.y;
			sharedProjBatchInput[num2 + 2] = val3.z;
		}
		Color val4 = new Color(P_4.r, P_4.g, P_4.b, P_4.a * 0.22f);
		if (flag && WorldToScreenBatch(P_0, sharedProjBatchInput, 8, batchScreenPoints, batchVisible) > 0)
		{
			for (int j = 0; j < 12; j++)
			{
				int num3 = boxEdgeIndices[j, 0];
				int num4 = boxEdgeIndices[j, 1];
				if (batchVisible[num3] && batchVisible[num4])
				{
					Vector2 val5 = batchScreenPoints[num3];
					Vector2 val6 = batchScreenPoints[num4];
					if (ClipLineToScreen(ref val5, ref val6, 180f))
					{
						DrawLineGl(val5, val6, val4, P_5 + 2.2f);
						DrawLineGl(val5, val6, P_4, P_5);
					}
				}
			}
			return;
		}
		for (int k = 0; k < 12; k++)
		{
			int num5 = boxEdgeIndices[k, 0];
			int num6 = boxEdgeIndices[k, 1];
			float z = array2[num5].z;
			float z2 = array2[num6].z;
			if (!(z < 0.07f) || !(z2 < 0.07f))
			{
				Vector3 val7 = array[num5];
				Vector3 val8 = array[num6];
				if (z < 0.07f)
				{
					float num7 = (0.07f - z) / (z2 - z);
					val7 = Vector3.Lerp(val7, val8, num7);
				}
				else if (z2 < 0.07f)
				{
					float num8 = (0.07f - z2) / (z - z2);
					val8 = Vector3.Lerp(val8, val7, num8);
				}
				if (WorldToScreen(P_0, val7, out var val9) && WorldToScreen(P_0, val8, out var val10) && ClipLineToScreen(ref val9, ref val10, 180f))
				{
					DrawLineGl(val9, val10, val4, P_5 + 2.2f);
					DrawLineGl(val9, val10, P_4, P_5);
				}
			}
		}
	}

	public static void DrawRectBorder(Vector2 P_0, Vector2 P_1, Color P_2, int P_3)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		switch (P_3)
		{
		case 0:
			DrawLineGl(P_0, P_1, new Color(0f, 0f, 0f, P_2.a * 0.45f), 2.3f);
			DrawLineGl(P_0, P_1, P_2, 1.15f);
			return;
		case 1:
			DrawLineGlow(P_0, P_1, P_2, 1.45f, 3.6f);
			FillCircleGl(P_1, 2.6f, P_2, 8);
			return;
		case 2:
		{
			Vector2 val2 = P_1 - P_0;
			float magnitude = val2.magnitude;
			if (!(magnitude < 4f))
			{
				Vector2 val3 = val2 / magnitude;
				for (float num = 0f; num < magnitude; num += 12f)
				{
					float num2 = Mathf.Min(num + 7f, magnitude);
					DrawLineGl(P_0 + val3 * num, P_0 + val3 * num2, new Color(P_2.r, P_2.g, P_2.b, P_2.a * 0.85f));
				}
				FillDiamondGl(P_1, 3.4f, P_2);
			}
			return;
		}
		case 3:
		{
			Color val = new Color(P_2.r, P_2.g, P_2.b, 0.04f);
			DrawLineGradientGl(P_0, P_1, val, P_2, 0.9f, 2.2f);
			FillCircleGl(P_1, 2.8f, P_2, 8);
			return;
		}
		}
		float num3 = Mathf.Clamp(Mathf.Abs(P_1.x - P_0.x) * 0.14f + 22f, 18f, 90f);
		Vector2 val4 = (P_0 + P_1) * 0.5f + new Vector2(0f, (P_0.y > (float)Screen.height * 0.5f) ? (num3 * 0.35f) : ((0f - num3) * 0.35f));
		Vector2 val5 = P_0;
		for (int i = 1; i <= 14; i++)
		{
			float num4 = (float)i / 14f;
			float num5 = 1f - num4;
			Vector2 val6 = num5 * num5 * P_0 + 2f * num5 * num4 * val4 + num4 * num4 * P_1;
			Color val7 = new Color(P_2.r, P_2.g, P_2.b, Mathf.Lerp(0.18f, P_2.a, num4));
			DrawLineGl(val5, val6, new Color(val7.r, val7.g, val7.b, val7.a * 0.25f), 3.8f);
			DrawLineGl(val5, val6, val7, Mathf.Lerp(1f, 1.85f, num4));
			val5 = val6;
		}
		FillDiamondGl(P_1, 3.6f, P_2);
	}

	public static void DrawCircleOutline(Vector2 P_0, float P_1, Color P_2, float P_3 = 1.4f, int P_4 = 48)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!(P_1 < 1f))
		{
			float num = (float)Math.PI * 2f / (float)P_4;
			Vector2 val = new Vector2(P_0.x + P_1, P_0.y);
			for (int i = 1; i <= P_4; i++)
			{
				float num2 = (float)i * num;
				Vector2 val2 = new Vector2(P_0.x + Mathf.Cos(num2) * P_1, P_0.y + Mathf.Sin(num2) * P_1);
				DrawLineGl(val, val2, P_2, P_3);
				val = val2;
			}
		}
	}

	public static void DrawRingGlow(Vector2 P_0, float P_1, Color P_2, float P_3 = 1.9f, int P_4 = 24, float P_5 = 0.85f)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (P_1 < 0.8f || P_4 < 8)
		{
			return;
		}
		float num = Mathf.Max(0.25f, P_3 * 0.5f - P_5 * 0.35f);
		float num2 = Mathf.Max(0.15f, P_1 - num);
		float num3 = P_1 + num;
		float num4 = Mathf.Max(0f, num2 - P_5);
		float num5 = num3 + P_5;
		Color val = new Color(P_2.r, P_2.g, P_2.b, 0f);
		float num6 = (float)Math.PI * 2f / (float)P_4;
		float num7 = 1f;
		float num8 = 0f;
		for (int i = 1; i <= P_4; i++)
		{
			float num9 = (float)i * num6;
			float num10 = Mathf.Cos(num9);
			float num11 = Mathf.Sin(num9);
			if (num2 > num4 + 0.05f)
			{
				GL.Color(val);
				GL.Vertex3(P_0.x + num7 * num4, P_0.y + num8 * num4, 0f);
				GL.Color(P_2);
				GL.Vertex3(P_0.x + num7 * num2, P_0.y + num8 * num2, 0f);
				GL.Vertex3(P_0.x + num10 * num2, P_0.y + num11 * num2, 0f);
				GL.Color(val);
				GL.Vertex3(P_0.x + num10 * num4, P_0.y + num11 * num4, 0f);
			}
			GL.Color(P_2);
			GL.Vertex3(P_0.x + num7 * num2, P_0.y + num8 * num2, 0f);
			GL.Vertex3(P_0.x + num7 * num3, P_0.y + num8 * num3, 0f);
			GL.Vertex3(P_0.x + num10 * num3, P_0.y + num11 * num3, 0f);
			GL.Vertex3(P_0.x + num10 * num2, P_0.y + num11 * num2, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_0.x + num7 * num3, P_0.y + num8 * num3, 0f);
			GL.Color(val);
			GL.Vertex3(P_0.x + num7 * num5, P_0.y + num8 * num5, 0f);
			GL.Vertex3(P_0.x + num10 * num5, P_0.y + num11 * num5, 0f);
			GL.Color(P_2);
			GL.Vertex3(P_0.x + num10 * num3, P_0.y + num11 * num3, 0f);
			num7 = num10;
			num8 = num11;
		}
	}

	public static void FillCircleGl(Vector2 P_0, float P_1, Color P_2, int P_3 = 10)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		GL.Color(P_2);
		float num = (float)Math.PI * 2f / (float)P_3;
		for (int i = 0; i < P_3; i++)
		{
			float num2 = (float)i * num;
			float num3 = (float)(i + 1) * num;
			GL.Vertex3(P_0.x, P_0.y, 0f);
			GL.Vertex3(P_0.x + Mathf.Cos(num2) * P_1, P_0.y + Mathf.Sin(num2) * P_1, 0f);
			GL.Vertex3(P_0.x + Mathf.Cos(num3) * P_1, P_0.y + Mathf.Sin(num3) * P_1, 0f);
			GL.Vertex3(P_0.x, P_0.y, 0f);
		}
	}

	public static void FillDiamondGl(Vector2 P_0, float P_1, Color P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		GL.Color(P_2);
		GL.Vertex3(P_0.x, P_0.y - P_1, 0f);
		GL.Vertex3(P_0.x + P_1, P_0.y, 0f);
		GL.Vertex3(P_0.x, P_0.y + P_1, 0f);
		GL.Vertex3(P_0.x - P_1, P_0.y, 0f);
	}

	static GraphicsDraw()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}

	[CompilerGenerated]
	internal static bool ClipTest1D(float P_0, float P_1, ref T0047 P_2)
	{
		if (Mathf.Abs(P_0) < 1E-06f)
		{
			return P_1 >= 0f;
		}
		float num = P_1 / P_0;
		if (P_0 < 0f)
		{
			if (num > P_2.F0317)
			{
				return false;
			}
			if (num > P_2.F0318)
			{
				P_2.F0318 = num;
			}
		}
		else
		{
			if (num < P_2.F0318)
			{
				return false;
			}
			if (num < P_2.F0317)
			{
				P_2.F0317 = num;
			}
		}
		return true;
	}
}
