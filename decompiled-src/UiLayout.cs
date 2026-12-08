using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class UiLayout
{
	private sealed class T0056
	{
		public Texture2D F0447;

		public float F0448 = -99f;
	}

	private static readonly GUIContent F0424 = new GUIContent();

	private readonly float[] sectionHeights = new float[96];

	[CompilerGenerated]
	private bool F0426;

	[CompilerGenerated]
	private float F0427;

	private float F0428;

	private float F0429 = 9999f;

	private float F0430;

	private float columnWidth;

	private float F0432;

	private float F0433;

	private float leftY;

	private float rightY;

	private int column;

	private int sectionIndex;

	private float sectionTop;

	private bool F0439;

	private static readonly Dictionary<string, Rect> F0440 = new Dictionary<string, Rect>();

	private static Texture2D hueTexture;

	private static readonly Color32[] huePixels = new Color32[2304];

	private static readonly Dictionary<string, T0056> colorState = new Dictionary<string, T0056>();

	private static readonly Dictionary<string, Vector3> hsvCache = new Dictionary<string, Vector3>();

	private static readonly Dictionary<string, string> hexCache = new Dictionary<string, string>();

	private static GUIStyle hexFieldStyle;

	public bool MeasureOnly
	{
		[CompilerGenerated]
		get
		{
			return F0426;
		}
		[CompilerGenerated]
		private set
		{
			F0426 = f;
		}
	}

	public float TotalContentHeight
	{
		[CompilerGenerated]
		get
		{
			return F0427;
		}
		[CompilerGenerated]
		private set
		{
			F0427 = f;
		}
	}

	public float CardInnerX => ((column == 0) ? F0432 : F0433) + 12f;

	public float CardInnerWidth => columnWidth - 24f;

	public float CurrentY
	{
		get
		{
			if (column != 0)
			{
				return rightY;
			}
			return leftY;
		}
	}

	public void Begin(bool P_0, float P_1, float P_2, float P_3 = 9999f)
	{
		MeasureOnly = P_0;
		F0428 = P_1;
		F0429 = ((P_3 > 1f) ? P_3 : 9999f);
		F0430 = (P_0 ? 0f : P_2);
		if (!P_0)
		{
			UiTheme.F0398 = F0430;
		}
		columnWidth = Mathf.Floor((F0428 - 36f - 14f) * 0.5f);
		F0432 = 18f;
		F0433 = 18f + columnWidth + 14f;
		leftY = 14f - F0430;
		rightY = 14f - F0430;
		column = 0;
		sectionIndex = 0;
		F0439 = false;
	}

	public void End()
	{
		UiTheme.F0398 = 0f;
		if (MeasureOnly)
		{
			TotalContentHeight = Mathf.Max(leftY, rightY) + 14f;
		}
	}

	public void NextColumn()
	{
		column = 1;
	}

	private void Advance(float P_0)
	{
		if (column == 0)
		{
			leftY += P_0;
		}
		else
		{
			rightY += P_0;
		}
	}

	public void Space(float P_0)
	{
		Advance(P_0);
	}

	private void DrawRowSeparator(Rect P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!MeasureOnly && F0439 && (int)Event.current.type == 7 && P_0.width > 20f)
		{
			GraphicsDraw.FillRect(P_0.x + 4f, P_0.y, P_0.width - 8f, 1f, new Color(UiTheme.F0342.r, UiTheme.F0342.g, UiTheme.F0342.b, UiTheme.F0342.a * 0.56f * GUI.color.a));
		}
		F0439 = true;
	}

	public void BeginSection(string P_0, string P_1 = null)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		int num = sectionIndex++;
		float num2 = ((column == 0) ? F0432 : F0433);
		float currentY = CurrentY;
		F0439 = false;
		if (!string.IsNullOrEmpty(P_0))
		{
			if (!MeasureOnly && (int)Event.current.type == 7)
			{
				GraphicsDraw.FillRect(num2 + 3f, currentY + 4f, 2.5f, 12f, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.9f * GUI.color.a));
				UiTheme.DrawText(UiTheme.PixelRect(num2 + 10f, currentY, columnWidth - 120f, 20f), P_0, UiTheme.F0377, UiTheme.F0377.normal.textColor);
				if (!string.IsNullOrEmpty(P_1))
				{
					UiTheme.DrawText(UiTheme.PixelRect(num2 + columnWidth - 134f, currentY, 130f, 20f), P_1, UiTheme.F0378, UiTheme.F0339);
				}
			}
			Advance(24f);
		}
		sectionTop = CurrentY;
		if (!MeasureOnly)
		{
			float num3 = ((num < sectionHeights.Length) ? sectionHeights[num] : 52f);
			UiTheme.DrawStyleRect(UiTheme.PixelRect(num2, sectionTop, columnWidth, num3), UiTheme.F0349);
		}
		Advance(8f);
	}

	public void EndSection()
	{
		Advance(8f);
		int num = sectionIndex - 1;
		if (MeasureOnly && num >= 0 && num < sectionHeights.Length)
		{
			sectionHeights[num] = CurrentY - sectionTop;
		}
		F0439 = false;
		Advance(16f);
	}

	public Rect Row(float P_0)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		float currentY = CurrentY;
		Advance(P_0);
		return UiTheme.PixelRect(CardInnerX, currentY, CardInnerWidth, P_0);
	}

	public void Separator()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(9f);
		if (!MeasureOnly && (int)Event.current.type == 7)
		{
			GraphicsDraw.FillRect(val.x, val.y + 4f, val.width, 1f, new Color(UiTheme.F0342.r, UiTheme.F0342.g, UiTheme.F0342.b, UiTheme.F0342.a * GUI.color.a));
		}
		F0439 = false;
	}

	public void Paragraph(string P_0)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Max(80f, CardInnerWidth - 10f);
		float num2 = 22f;
		if (!string.IsNullOrEmpty(P_0) && UiTheme.F0387 != null)
		{
			F0424.text = P_0;
			num2 = Mathf.Max(20f, Mathf.Ceil(UiTheme.F0387.CalcHeight(F0424, num)) + 5f);
		}
		Rect val = Row(num2);
		if (!MeasureOnly && (int)Event.current.type == 7)
		{
			GraphicsDraw.FillRect(val.x + 1f, val.y + 2f, 2f, Mathf.Max(10f, val.height - 6f), new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, 0.35f * GUI.color.a));
			UiTheme.DrawText(new Rect(val.x + 8f, val.y + 1f, val.width - 10f, val.height - 2f), P_0, UiTheme.F0387 ?? UiTheme.F0385, UiTheme.F0339);
		}
		F0439 = false;
	}

	public bool Toggle(string P_0, string P_1, bool P_2, string P_3 = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !string.IsNullOrEmpty(P_3);
		float num = (flag ? 42f : 32f);
		Rect val = Row(num);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return P_2;
		}
		Event current = Event.current;
		bool flag2 = UiTheme.F0397 && val.Contains(current.mousePosition);
		if (flag2)
		{
			UiTheme.DrawStyleRect(new Rect(val.x - 5f, val.y + 1f, val.width + 10f, val.height - 2f), UiTheme.F0359);
		}
		Rect val2 = UiTheme.PixelRect(val.xMax - 34f, val.y + (num - 19f) * 0.5f, 34f, 19f);
		float num2 = val2.x - val.x - 8f;
		if (flag)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, num2, 18f), P_1, UiTheme.F0379, (P_2 | flag2) ? UiTheme.F0337 : UiTheme.F0338);
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 22f, num2, 16f), P_3, UiTheme.F0385, UiTheme.F0339);
		}
		else
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, num2, num), P_1, UiTheme.F0379, (P_2 | flag2) ? UiTheme.F0337 : UiTheme.F0338);
		}
		bool result = UiTheme.ToggleSwitch(P_0, val2, P_2);
		if ((((int)current.type == 0 && current.button == 0) & flag2) && !val2.Contains(current.mousePosition))
		{
			result = !P_2;
			current.Use();
		}
		return result;
	}

	public bool Keybind(string P_0, string P_1, bool P_2, ref KeyCode P_3, string P_4 = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !string.IsNullOrEmpty(P_4);
		float num = (flag ? 42f : 32f);
		Rect val = Row(num);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return P_2;
		}
		Event current = Event.current;
		bool flag2 = UiTheme.F0397 && val.Contains(current.mousePosition);
		if (flag2)
		{
			UiTheme.DrawStyleRect(new Rect(val.x - 5f, val.y + 1f, val.width + 10f, val.height - 2f), UiTheme.F0359);
		}
		Rect val2 = UiTheme.PixelRect(val.xMax - 34f, val.y + (num - 19f) * 0.5f, 34f, 19f);
		float num2 = UiTheme.MeasureKeyLabel(P_0, P_3);
		Rect val3 = UiTheme.PixelRect(val2.x - num2 - 7f, val.y + (num - 20f) * 0.5f, num2, 20f);
		float num3 = val3.x - val.x - 7f;
		if (flag)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, num3, 18f), P_1, UiTheme.F0379, (P_2 | flag2) ? UiTheme.F0337 : UiTheme.F0338);
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 22f, num3, 16f), P_4, UiTheme.F0385, UiTheme.F0339);
		}
		else
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, num3, num), P_1, UiTheme.F0379, (P_2 | flag2) ? UiTheme.F0337 : UiTheme.F0338);
		}
		UiTheme.DrawKeyField(P_0, val3, ref P_3);
		bool result = UiTheme.ToggleSwitch(P_0, val2, P_2);
		if ((((int)current.type == 0 && current.button == 0) & flag2) && !val2.Contains(current.mousePosition) && !val3.Contains(current.mousePosition))
		{
			result = !P_2;
			current.Use();
		}
		return result;
	}

	public void KeybindRow(string P_0, string P_1, string P_2, ref KeyCode P_3, Action P_4)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(34f);
		DrawRowSeparator(val);
		if (!MeasureOnly)
		{
			Rect val2 = UiTheme.PixelRect(val.xMax - 84f, val.y + 5f, 84f, 24f);
			float num = UiTheme.MeasureKeyLabel(P_0, P_3);
			Rect val3 = UiTheme.PixelRect(val2.x - num - 7f, val.y + 7f, num, 20f);
			float num2 = val3.x - val.x - 7f;
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, num2, val.height), P_1, UiTheme.F0379, UiTheme.F0338);
			UiTheme.DrawKeyField(P_0, val3, ref P_3);
			if (UiTheme.Button(val2, P_2))
			{
				P_4?.Invoke();
			}
		}
	}

	public void KeybindCompact(string P_0, string P_1, ref KeyCode P_2, string P_3 = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !string.IsNullOrEmpty(P_3);
		float num = (flag ? 40f : 32f);
		Rect val = Row(num);
		DrawRowSeparator(val);
		if (!MeasureOnly)
		{
			Event current = Event.current;
			if (UiTheme.F0397 && val.Contains(current.mousePosition))
			{
				UiTheme.DrawStyleRect(new Rect(val.x - 5f, val.y + 1f, val.width + 10f, val.height - 2f), UiTheme.F0359);
			}
			float num2 = Mathf.Max(46f, UiTheme.MeasureKeyLabel(P_0, P_2));
			Rect val2 = UiTheme.PixelRect(val.xMax - num2, val.y + (num - 20f) * 0.5f, num2, 20f);
			float num3 = val2.x - val.x - 8f;
			if (flag)
			{
				UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, num3, 18f), P_1, UiTheme.F0379, UiTheme.F0338);
				UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 21f, num3, 16f), P_3, UiTheme.F0385, UiTheme.F0339);
			}
			else
			{
				UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, num3, num), P_1, UiTheme.F0379, UiTheme.F0338);
			}
			UiTheme.DrawKeyField(P_0, val2, ref P_2);
		}
	}

	public float Slider(string P_0, string P_1, float P_2, float P_3, float P_4, string P_5 = "0", string P_6 = "")
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Invalid comparison between Unknown and I4
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Invalid comparison between Unknown and I4
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Invalid comparison between Unknown and I4
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(40f);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return P_2;
		}
		Rect val2 = new Rect(val.x, val.y + 20f, val.width, 19f);
		int controlID = GUIUtility.GetControlID(P_0.GetHashCode(), (FocusType)2, val2);
		Event current = Event.current;
		bool flag = GUIUtility.hotControl == controlID;
		bool flag2 = UiTheme.F0397 && val2.Contains(current.mousePosition);
		bool flag3 = UiTheme.F0397 && val.Contains(current.mousePosition);
		UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, val.width - 78f, 18f), P_1, UiTheme.F0379, (flag3 | flag) ? UiTheme.F0337 : UiTheme.F0338);
		UiTheme.DrawText(UiTheme.PixelRect(val.xMax - 76f, val.y + 3f, 76f, 18f), P_2.ToString(P_5) + P_6, UiTheme.F0388, flag ? UiTheme.F0337 : UiTheme.F0339);
		float num = val.x + 7f;
		float num2 = val.xMax - 7f;
		float num3 = Mathf.Max(1f, num2 - num);
		if (((int)current.type == 0 || (int)current.type == 3) && current.button == 0)
		{
			if ((int)current.type == 0 && UiTheme.F0397 && val2.Contains(current.mousePosition))
			{
				GUIUtility.hotControl = controlID;
			}
			if (GUIUtility.hotControl == controlID)
			{
				float num4 = Mathf.Clamp01((current.mousePosition.x - num) / num3);
				P_2 = Mathf.Lerp(P_3, P_4, num4);
				current.Use();
			}
		}
		else if ((int)current.type == 1 && GUIUtility.hotControl == controlID)
		{
			GUIUtility.hotControl = 0;
			current.Use();
		}
		if ((int)current.type == 7)
		{
			if (UiTheme.F0415.Count > 512)
			{
				UiTheme.F0415.Clear();
				UiTheme.F0416.Clear();
			}
			float num5 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			float num6 = Mathf.InverseLerp(P_3, P_4, P_2);
			if (!UiTheme.F0415.TryGetValue(P_0, out var value))
			{
				value = num6;
			}
			if (!UiTheme.F0416.TryGetValue(P_0, out var value2))
			{
				value2 = ((flag2 | flag) ? 1f : 0f);
			}
			float num7 = (flag ? 38f : 24f);
			value = Mathf.Lerp(value, num6, 1f - Mathf.Exp((0f - num5) * num7));
			if (Mathf.Abs(value - num6) < 0.0005f)
			{
				value = num6;
			}
			value2 = Mathf.Lerp(value2, (flag2 | flag) ? 1f : 0f, 1f - Mathf.Exp((0f - num5) * 22f));
			UiTheme.F0415[P_0] = value;
			UiTheme.F0416[P_0] = value2;
			float num8 = val.y + 29f;
			float num9 = num3 * value;
			UiTheme.DrawStyleRect(UiTheme.PixelRect(num, num8 - 2.5f, num3, 5f), UiTheme.F0369);
			if (num9 > 1.5f)
			{
				UiTheme.DrawStyleRect(UiTheme.PixelRect(num, num8 - 2.5f, Mathf.Max(6f, num9), 5f), UiTheme.F0370);
			}
			float num10 = Mathf.Lerp(12.5f, flag ? 15.5f : 14f, value2);
			float num11 = num + num9;
			if (value2 > 0.02f)
			{
				float num12 = num10 + 6.5f * value2;
				UiTheme.DrawDot(new Rect(num11 - num12 * 0.5f, num8 - num12 * 0.5f, num12, num12), new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, (flag ? 0.3f : 0.18f) * value2));
			}
			UiTheme.DrawDot(new Rect(num11 - num10 * 0.5f, num8 - num10 * 0.5f + 0.8f, num10, num10), new Color(0f, 0f, 0f, 0.34f));
			UiTheme.DrawDot(new Rect(num11 - num10 * 0.5f, num8 - num10 * 0.5f, num10, num10), Color.white);
		}
		return P_2;
	}

	public int Dropdown(string P_0, string P_1, int P_2, string[] P_3)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (P_3 == null || P_3.Length == 0)
		{
			return P_2;
		}
		bool flag = !string.IsNullOrEmpty(P_1);
		int num = ComputeSegmentCount(CardInnerWidth, P_3);
		int num2 = (P_3.Length + num - 1) / num;
		float num3 = ((num2 <= 1) ? 28f : (6f + (float)num2 * 25f + (float)(num2 - 1) * 3f));
		float num4 = (flag ? 24f : 5f) + num3 + 4f;
		Rect val = Row(num4);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return P_2;
		}
		Rect val2;
		if (flag)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, val.width, 18f), P_1, UiTheme.F0379, UiTheme.F0338);
			val2 = UiTheme.PixelRect(val.x, val.y + 23f, val.width, num3);
		}
		else
		{
			val2 = UiTheme.PixelRect(val.x, val.y + 3f, val.width, num3);
		}
		return DrawPopupList(P_0, val2, P_2, P_3, num);
	}

	private static int ComputeSegmentCount(float P_0, string[] P_1)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		int num = P_1?.Length ?? 0;
		if (num <= 1)
		{
			return 1;
		}
		GUIStyle val = UiTheme.F0384 ?? UiTheme.F0382;
		if (val == null)
		{
			return Mathf.Min(num, 3);
		}
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			F0424.text = P_1[i] ?? string.Empty;
			float x = val.CalcSize(F0424).x;
			if (x > num2)
			{
				num2 = x;
			}
		}
		float num3 = Mathf.Max(80f, P_0 - 6f);
		if (num <= 6 && num3 / (float)num >= num2 + 16f)
		{
			return num;
		}
		if (num != 4 && num != 8 && num != 10 && num >= 3 && num3 / 3f >= num2 + 14f)
		{
			return 3;
		}
		if (num >= 2 && num3 / 2f >= num2 + 12f)
		{
			return 2;
		}
		return 1;
	}

	public static int DrawPopupList(string P_0, Rect P_1, int P_2, string[] P_3, int P_4 = 0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Invalid comparison between Unknown and I4
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		int num = P_3.Length;
		P_2 = Mathf.Clamp(P_2, 0, num - 1);
		if (P_4 <= 0)
		{
			P_4 = ComputeSegmentCount(P_1.width, P_3);
		}
		int num2 = (num + P_4 - 1) / P_4;
		UiTheme.DrawStyleRect(P_1, UiTheme.F0350);
		if (num2 <= 1)
		{
			float num3 = (P_1.width - 6f) / (float)num;
			float num4 = Mathf.Round(P_1.y + 3f);
			float num5 = Mathf.Round(P_1.height - 6f);
			if (!UiTheme.F0411.TryGetValue(P_0, out var value))
			{
				value = P_2;
			}
			if ((int)current.type == 7)
			{
				if (UiTheme.F0411.Count > 256)
				{
					UiTheme.F0411.Clear();
				}
				float num6 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
				value = Mathf.Lerp(value, (float)P_2, 1f - Mathf.Exp((0f - num6) * 26f));
				if (Mathf.Abs(value - (float)P_2) < 0.001f)
				{
					value = P_2;
				}
				UiTheme.F0411[P_0] = value;
				UiTheme.DrawStyleRect(new Rect(P_1.x + 3f + value * num3, num4, num3, num5), UiTheme.F0356);
			}
			bool flag = false;
			float num7 = Mathf.Max(8f, num3 - 8f);
			for (int i = 0; i < num; i++)
			{
				F0424.text = P_3[i] ?? string.Empty;
				if (UiTheme.F0382.CalcSize(F0424).x > num7)
				{
					flag = true;
					break;
				}
			}
			GUIStyle val = (flag ? UiTheme.F0383 : UiTheme.F0381);
			GUIStyle val2 = (flag ? UiTheme.F0384 : UiTheme.F0382);
			for (int j = 0; j < num; j++)
			{
				Rect val3 = new Rect(P_1.x + 3f + (float)j * num3, P_1.y, num3, P_1.height);
				bool flag2 = UiTheme.F0397 && val3.Contains(current.mousePosition);
				if (((int)current.type == 0 && current.button == 0) & flag2)
				{
					P_2 = j;
					current.Use();
				}
				Color val4;
				if (j == P_2)
				{
					val4 = UiTheme.F0337;
				}
				else
				{
					val4 = (flag2 ? UiTheme.F0338 : UiTheme.F0339);
				}
				UiTheme.DrawText(UiTheme.PixelRect(val3.x + 2f, num4, Mathf.Max(4f, val3.width - 4f), num5), P_3[j], (j == P_2) ? val2 : val, val4);
			}
			return P_2;
		}
		float num8 = (P_1.height - 6f - 3f * (float)(num2 - 1)) / (float)num2;
		int num9 = P_2 / P_4;
		int num10 = num9 * P_4;
		int num11 = Mathf.Min(P_4, num - num10);
		int num12 = P_2 - num10;
		float num13 = (P_1.width - 6f) / (float)num11;
		Rect val5 = new Rect(P_1.x + 3f + (float)num12 * num13, Mathf.Round(P_1.y + 3f + (float)num9 * (num8 + 3f)), num13, Mathf.Round(num8));
		if (!F0440.TryGetValue(P_0, out var value2) || value2.width <= 1f)
		{
			value2 = val5;
		}
		if ((int)current.type == 7)
		{
			if (F0440.Count > 256)
			{
				F0440.Clear();
			}
			float num14 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			float num15 = 1f - Mathf.Exp((0f - num14) * 26f);
			value2.x = Mathf.Lerp(value2.x, val5.x, num15);
			value2.y = Mathf.Lerp(value2.y, val5.y, num15);
			value2.width = Mathf.Lerp(value2.width, val5.width, num15);
			value2.height = val5.height;
			if (Mathf.Abs(value2.x - val5.x) < 0.25f)
			{
				value2.x = val5.x;
			}
			if (Mathf.Abs(value2.y - val5.y) < 0.25f)
			{
				value2.y = val5.y;
			}
			if (Mathf.Abs(value2.width - val5.width) < 0.25f)
			{
				value2.width = val5.width;
			}
			F0440[P_0] = value2;
			UiTheme.DrawStyleRect(value2, UiTheme.F0356);
		}
		float num16 = (P_1.width - 6f) / (float)P_4;
		bool flag3 = false;
		for (int k = 0; k < num; k++)
		{
			F0424.text = P_3[k] ?? string.Empty;
			if (UiTheme.F0382.CalcSize(F0424).x > num16 - 8f)
			{
				flag3 = true;
				break;
			}
		}
		GUIStyle val6 = (flag3 ? UiTheme.F0383 : UiTheme.F0381);
		GUIStyle val7 = (flag3 ? UiTheme.F0384 : UiTheme.F0382);
		for (int l = 0; l < num2; l++)
		{
			int num17 = l * P_4;
			int num18 = Mathf.Min(P_4, num - num17);
			float num19 = (P_1.width - 6f) / (float)num18;
			float num20 = Mathf.Round(P_1.y + 3f + (float)l * (num8 + 3f));
			float num21 = Mathf.Round(num8);
			for (int m = 0; m < num18; m++)
			{
				int num22 = num17 + m;
				Rect val8 = new Rect(P_1.x + 3f + (float)m * num19, num20, num19, num21);
				bool flag4 = UiTheme.F0397 && val8.Contains(current.mousePosition);
				if (((int)current.type == 0 && current.button == 0) & flag4)
				{
					P_2 = num22;
					current.Use();
				}
				Color val9;
				if (num22 == P_2)
				{
					val9 = UiTheme.F0337;
				}
				else
				{
					val9 = (flag4 ? UiTheme.F0338 : UiTheme.F0339);
				}
				UiTheme.DrawText(UiTheme.PixelRect(val8.x + 2f, num20, Mathf.Max(4f, val8.width - 4f), num21), P_3[num22], (num22 == P_2) ? val7 : val6, val9);
			}
		}
		return P_2;
	}

	public int ColorSwatchRow(string P_0, int P_1)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !string.IsNullOrEmpty(P_0);
		float num = (flag ? 46f : 28f);
		Rect val = Row(num);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return P_1;
		}
		P_1 = Mathf.Clamp(P_1, 0, UiTheme.F0323.Length - 1);
		if (flag)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y + 3f, val.width - 108f, 18f), P_0, UiTheme.F0379, UiTheme.F0338);
			UiTheme.DrawText(UiTheme.PixelRect(val.xMax - 106f, val.y + 3f, 106f, 18f), UiTheme.F0323[P_1].Name, UiTheme.F0386, UiTheme.F0339);
		}
		float num2 = (flag ? (val.y + 23f) : (val.y + 5f));
		int num3 = UiTheme.F0323.Length;
		float num4 = 4f;
		float num5 = Mathf.Floor((val.width - num4 * (float)(num3 - 1)) / (float)num3);
		Event current = Event.current;
		for (int i = 0; i < num3; i++)
		{
			Rect val2 = UiTheme.PixelRect(val.x + (float)i * (num5 + num4), num2, num5, 18f);
			bool flag2 = i == P_1;
			bool flag3 = UiTheme.F0397 && val2.Contains(current.mousePosition);
			Color val3 = Color32.op_Implicit(UiTheme.F0323[i].Color);
			if ((int)current.type == 7)
			{
				if (flag2)
				{
					GraphicsDraw.DrawRectOutline(val2.x - 1f, val2.y - 1f, val2.width + 2f, val2.height + 2f, UiTheme.F0337);
				}
				else if (flag3)
				{
					GraphicsDraw.DrawRectOutline(val2.x - 1f, val2.y - 1f, val2.width + 2f, val2.height + 2f, UiTheme.F0339);
				}
				GraphicsDraw.FillRect(val2.x + 1f, val2.y + 1f, val2.width - 2f, val2.height - 2f, val3);
			}
			if (((int)current.type == 0 && current.button == 0) & flag3)
			{
				P_1 = i;
				current.Use();
			}
		}
		return P_1;
	}

	public void Button(string P_0, Action P_1, int P_2 = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Space(2f);
		Rect val = Row(28f);
		Space(2f);
		if (!MeasureOnly && UiTheme.Button(val, P_0, P_2))
		{
			P_1?.Invoke();
		}
	}

	public void ButtonRow(params (string text, Action onClick, int kind)[] P_0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_0.Length == 0)
		{
			return;
		}
		Space(2f);
		Rect val = Row(28f);
		Space(2f);
		if (MeasureOnly)
		{
			return;
		}
		int num = P_0.Length;
		float num2 = 6f;
		float num3 = (val.width - num2 * (float)(num - 1)) / (float)num;
		for (int i = 0; i < num; i++)
		{
			if (UiTheme.Button(new Rect(val.x + (float)i * (num3 + num2), val.y, num3, val.height), P_0[i].text, P_0[i].kind))
			{
				P_0[i].onClick?.Invoke();
			}
		}
	}

	public string InputField(string P_0, string P_1, string P_2)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		Space(2f);
		Rect val = Row(28f);
		Space(4f);
		if (MeasureOnly)
		{
			return P_1;
		}
		bool flag = !string.IsNullOrEmpty(P_1);
		Rect val2 = (flag ? UiTheme.PixelRect(val.x, val.y, val.width - 30f, 28f) : UiTheme.PixelRect(val.x, val.y, val.width, 28f));
		int left = UiTheme.F0374.padding.left;
		UiTheme.F0374.padding.left = 28;
		P_1 = GUI.TextField(val2, P_1 ?? "", 48, UiTheme.F0374);
		UiTheme.F0374.padding.left = left;
		UiTheme.DrawIcon(new Rect(val2.x + 8f, val2.y + 7f, 14f, 14f), UiTextureLibrary.F0071, UiTheme.F0339);
		if (string.IsNullOrEmpty(P_1))
		{
			UiTheme.DrawText(new Rect(val2.x + 28f, val2.y, val2.width - 32f, val2.height), P_2, UiTheme.F0385, UiTheme.F0340);
		}
		if (flag)
		{
			Rect val3 = UiTheme.PixelRect(val.xMax - 27f, val.y, 27f, 28f);
			if (UiTheme.Button(val3, ""))
			{
				P_1 = "";
				GUIUtility.keyboardControl = 0;
			}
			UiTheme.DrawIcon(new Rect(val3.x + 7.5f, val3.y + 8f, 12f, 12f), UiTextureLibrary.F0072, UiTheme.F0338);
		}
		return P_1;
	}

	public void CustomRow(string P_0, float P_1, int P_2, float P_3, Action<int, Rect> P_4)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(P_1);
		Space(2f);
		if (MeasureOnly)
		{
			return;
		}
		UiTheme.DrawStyleRect(val, UiTheme.F0350);
		float num = val.height - 6f;
		float num2 = Mathf.Max(num, (float)P_2 * P_3);
		float num3 = Mathf.Max(0f, num2 - num);
		UiTheme.F0418.TryGetValue(P_0, out var value);
		if (!UiTheme.F0419.TryGetValue(P_0, out var value2))
		{
			value2 = value;
		}
		Event current = Event.current;
		if ((int)current.type == 6 && UiTheme.F0397 && val.Contains(current.mousePosition))
		{
			value2 = Mathf.Clamp(value2 + current.delta.y * 24f, 0f, num3);
			current.Use();
		}
		value2 = Mathf.Clamp(value2, 0f, num3);
		if ((int)current.type == 7)
		{
			float num4 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			value = Mathf.Lerp(value, value2, 1f - Mathf.Exp((0f - num4) * 24f));
		}
		value = Mathf.Clamp(value, 0f, num3);
		UiTheme.F0418[P_0] = value;
		UiTheme.F0419[P_0] = value2;
		Rect val2 = UiTheme.PixelRect(val.x + 3f, val.y + 3f, val.width - ((num3 > 1f) ? 12f : 6f), num);
		bool f = UiTheme.F0397;
		UiTheme.F0397 = f && val2.Contains(current.mousePosition);
		GUI.BeginClip(val2);
		if (P_2 == 0)
		{
			UiTheme.DrawText(new Rect(8f, 4f, val2.width - 16f, 20f), "No matching entries found.", UiTheme.F0385, UiTheme.F0339);
		}
		else
		{
			float f2 = UiTheme.F0398;
			UiTheme.F0398 += value;
			try
			{
				int num5 = Mathf.Max(0, Mathf.FloorToInt(value / P_3) - 1);
				int num6 = Mathf.Min(P_2 - 1, Mathf.CeilToInt((value + num) / P_3) + 1);
				for (int i = num5; i <= num6; i++)
				{
					Rect arg = UiTheme.PixelRect(0f, (float)i * P_3 - value, val2.width, P_3 - 1f);
					P_4(i, arg);
				}
			}
			finally
			{
				UiTheme.F0398 = f2;
			}
		}
		GUI.EndClip();
		UiTheme.F0397 = f;
		if (num3 > 1f && (int)current.type == 7)
		{
			float num7 = Mathf.Max(18f, num * (num / num2));
			float num8 = val.y + 3f + (num - num7) * (value / num3);
			UiTheme.DrawStyleRect(UiTheme.PixelRect(val.xMax - 6f, num8, 3f, num7), UiTheme.F0371);
		}
	}

	public bool ListItem(Rect P_0, string P_1, string P_2 = null, Nullable P_3 = null, bool P_4 = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ListItemDetailed(P_0, P_1, P_2, null, P_3, P_4);
	}

	public bool ListItemDetailed(Rect P_0, string P_1, string P_2, Texture2D P_3, Nullable P_4, bool P_5, float P_6 = 20f)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		if (MeasureOnly)
		{
			return false;
		}
		Event current = Event.current;
		bool flag = UiTheme.F0397 && P_0.Contains(current.mousePosition);
		if (P_5)
		{
			UiTheme.DrawStyleRect(P_0, UiTheme.F0357);
		}
		else if (flag)
		{
			UiTheme.DrawStyleRect(P_0, UiTheme.F0359);
		}
		float num = P_0.x + 8f;
		if ((Object)(object)P_3 != (Object)null)
		{
			float num2 = Mathf.Min(P_0.height - 4f, 20f);
			Rect val = UiTheme.PixelRect(num, P_0.y + (P_0.height - num2) * 0.5f, P_6, num2);
			if ((int)current.type == 7)
			{
				GraphicsDraw.FillRect(val.x - 1f, val.y - 1f, val.width + 2f, val.height + 2f, (Color)(P_5 ? UiTheme.F0324 : new Color(1f, 1f, 1f, 0.1f)));
				GUI.DrawTexture(val, (Texture)(object)P_3, (ScaleMode)1);
			}
			num += P_6 + 8f;
		}
		else if (P_4.HasValue)
		{
			UiTheme.DrawDot(new Rect(num, P_0.y + (P_0.height - 6f) * 0.5f, 6f, 6f), P_4.Value);
			num += 11f;
		}
		else if (P_5)
		{
			GraphicsDraw.FillRect(P_0.x + 2f, P_0.y + 4f, 2.5f, P_0.height - 8f, UiTheme.F0324);
			num += 5f;
		}
		float num3 = (string.IsNullOrEmpty(P_2) ? 0f : 74f);
		UiTheme.DrawText(new Rect(num, P_0.y, P_0.width - (num - P_0.x) - num3 - 6f, P_0.height), P_1, P_5 ? UiTheme.F0380 : UiTheme.F0379, (P_5 | flag) ? UiTheme.F0337 : UiTheme.F0338);
		if (!string.IsNullOrEmpty(P_2))
		{
			UiTheme.DrawText(new Rect(P_0.xMax - num3 - 6f, P_0.y, num3, P_0.height), P_2, UiTheme.F0386, UiTheme.F0339);
		}
		if (((int)current.type == 0 && current.button == 0) & flag)
		{
			current.Use();
			return true;
		}
		return false;
	}

	public void MediaCard(Texture2D P_0, string P_1, string P_2, Texture2D P_3 = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(58f);
		Space(2f);
		if (MeasureOnly)
		{
			return;
		}
		UiTheme.DrawStyleRect(val, UiTheme.F0350);
		float num = val.x + 7f;
		float num2 = 44f;
		Rect val2 = UiTheme.PixelRect(num, val.y + 7f, num2 * 1.35f, num2);
		if ((int)Event.current.type == 7)
		{
			GraphicsDraw.FillRect(val2.x - 1f, val2.y - 1f, val2.width + 2f, val2.height + 2f, new Color(1f, 1f, 1f, 0.08f));
			if ((Object)(object)P_0 != (Object)null)
			{
				GUI.DrawTexture(val2, (Texture)(object)P_0, (ScaleMode)1);
				if ((Object)(object)P_3 != (Object)null)
				{
					Color color = GUI.color;
					GUI.color = new Color(1f, 1f, 1f, 0.65f);
					GUI.DrawTexture(val2, (Texture)(object)P_3, (ScaleMode)1);
					GUI.color = color;
				}
			}
			else
			{
				GraphicsDraw.FillRect(val2.x, val2.y, val2.width, val2.height, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.25f));
			}
		}
		float num3 = val2.xMax + 11f;
		float num4 = val.xMax - num3 - 8f;
		UiTheme.DrawText(UiTheme.PixelRect(num3, val.y + 10f, num4, 20f), P_1, UiTheme.F0380, UiTheme.F0337);
		UiTheme.DrawText(UiTheme.PixelRect(num3, val.y + 30f, num4, 18f), P_2, UiTheme.F0385, UiTheme.F0339);
	}

	public static int DrawTabBar(Rect P_0, string[] P_1, int P_2, string[] P_3 = null, string P_4 = "sub")
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0350);
		int num = P_1.Length;
		P_2 = Mathf.Clamp(P_2, 0, Mathf.Max(0, num - 1));
		float num2 = (P_0.width - 6f) / (float)Mathf.Max(1, num);
		float num3 = Mathf.Round(P_0.y + 3f);
		float num4 = Mathf.Round(P_0.height - 6f);
		Event current = Event.current;
		if ((int)current.type == 7 && num > 0)
		{
			if (UiTheme.F0414.Count > 256)
			{
				UiTheme.F0414.Clear();
			}
			if (!UiTheme.F0414.TryGetValue(P_4, out var value))
			{
				value = P_2;
			}
			float num5 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			value = Mathf.Lerp(value, (float)P_2, 1f - Mathf.Exp((0f - num5) * 26f));
			if (Mathf.Abs(value - (float)P_2) < 0.001f)
			{
				value = P_2;
			}
			UiTheme.F0414[P_4] = value;
			Rect val = new Rect(P_0.x + 3f + value * num2, num3, num2, num4);
			UiTheme.DrawStyleRect(val, UiTheme.F0356);
			float num6 = Mathf.Min(34f, Mathf.Max(14f, val.width * 0.42f));
			GraphicsDraw.FillRect(val.x + (val.width - num6) * 0.5f, val.yMax - 2.2f, num6, 2f, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.92f * GUI.color.a));
		}
		for (int i = 0; i < num; i++)
		{
			Rect val2 = UiTheme.PixelRect(P_0.x + 3f + (float)i * num2, num3, num2, num4);
			bool flag = i == P_2;
			bool flag2 = UiTheme.F0397 && val2.Contains(current.mousePosition);
			if ((int)current.type == 7)
			{
				if (!flag & flag2)
				{
					UiTheme.DrawStyleRect(val2, UiTheme.F0359);
				}
				Texture2D val3 = ((P_3 != null && i < P_3.Length) ? EmbeddedAssetStore.LoadIcon(P_3[i]) : null);
				if ((Object)(object)val3 != (Object)null)
				{
					float x = UiTheme.F0379.CalcSize(new GUIContent(P_1[i])).x;
					float num7 = 20f + x;
					float num8 = val2.x + (val2.width - num7) * 0.5f;
					UiTheme.DrawIcon(UiTheme.PixelRect(num8, val2.y + (val2.height - 14f) * 0.5f, 14f, 14f), val3, flag ? UiTheme.F0324 : (flag2 ? UiTheme.F0338 : UiTheme.F0339));
					UiTheme.DrawText(UiTheme.PixelRect(num8 + 20f, val2.y, x + 6f, val2.height), P_1[i], flag ? UiTheme.F0380 : UiTheme.F0379, flag ? UiTheme.F0337 : (flag2 ? UiTheme.F0338 : UiTheme.F0339));
				}
				else
				{
					bool flag3 = num >= 7;
					GUIStyle val4;
					if (flag)
					{
						val4 = (flag3 ? UiTheme.F0384 : UiTheme.F0382);
					}
					else
					{
						val4 = (flag3 ? UiTheme.F0383 : UiTheme.F0381);
					}
					UiTheme.DrawText(val2, P_1[i], val4, flag ? UiTheme.F0337 : (flag2 ? UiTheme.F0338 : UiTheme.F0339));
				}
			}
			if (((int)current.type == 0 && current.button == 0) & flag2)
			{
				P_2 = i;
				current.Use();
			}
		}
		return P_2;
	}

	private static Texture2D BuildHueTexture(string P_0, float P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)hueTexture == (Object)null)
		{
			hueTexture = new Texture2D(128, 1, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			for (int i = 0; i < 128; i++)
			{
				hueTexture.SetPixel(i, 0, Color.HSVToRGB((float)i / 127f, 1f, 1f));
			}
			hueTexture.Apply();
		}
		string key = (string.IsNullOrEmpty(P_0) ? "__default" : P_0);
		if (!colorState.TryGetValue(key, out var value) || value == null || (Object)(object)value.F0447 == (Object)null)
		{
			if (colorState.Count > 24)
			{
				foreach (T0056 value2 in colorState.Values)
				{
					if ((Object)(object)value2?.F0447 != (Object)null)
					{
						Object.Destroy((Object)(object)value2.F0447);
					}
				}
				colorState.Clear();
			}
			value = new T0056
			{
				F0447 = new Texture2D(48, 48, (TextureFormat)4, false)
				{
					wrapMode = (TextureWrapMode)1,
					filterMode = (FilterMode)1,
					hideFlags = (HideFlags)61
				},
				F0448 = -99f
			};
			colorState[key] = value;
		}
		if (Mathf.Abs(P_1 - value.F0448) > 0.004f)
		{
			value.F0448 = P_1;
			for (int j = 0; j < 48; j++)
			{
				float num = (float)j / 47f;
				int num2 = j * 48;
				for (int k = 0; k < 48; k++)
				{
					float num3 = (float)k / 47f;
					huePixels[num2 + k] = Color32.op_Implicit(Color.HSVToRGB(P_1, num3, num));
				}
			}
			value.F0447.SetPixels32(huePixels);
			value.F0447.Apply(false);
		}
		return value.F0447;
	}

	public string ColorPicker(string P_0, string P_1, string P_2)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Invalid comparison between Unknown and I4
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Invalid comparison between Unknown and I4
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Invalid comparison between Unknown and I4
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Row(104f);
		if (MeasureOnly)
		{
			return P_2;
		}
		if (!UiTheme.M0469(P_2, out var val2))
		{
			val2 = new Color32((byte)139, (byte)92, (byte)246, byte.MaxValue);
		}
		string text = (string.IsNullOrEmpty(P_2) ? UiTheme.M0471(val2) : P_2);
		Rect val3 = UiTheme.PixelRect(val.x, val.y + 22f, val.width, 58f);
		Rect val4 = UiTheme.PixelRect(val.x, val.y + 84f, val.width, 14f);
		int controlID = GUIUtility.GetControlID((P_0 + "_sv").GetHashCode(), (FocusType)2, val3);
		int controlID2 = GUIUtility.GetControlID((P_0 + "_hue").GetHashCode(), (FocusType)2, val4);
		bool flag = GUIUtility.hotControl == controlID || GUIUtility.hotControl == controlID2;
		if (!hsvCache.TryGetValue(P_0, out var value) || (!flag && (!hexCache.TryGetValue(P_0, out var value2) || !string.Equals(value2, text, StringComparison.OrdinalIgnoreCase))))
		{
			float num = default;
			float num2 = default;
			float num3 = default;
			Color.RGBToHSV(Color32.op_Implicit(val2), ref num, ref num2, ref num3);
			value = new Vector3(num, num2, num3);
			hsvCache[P_0] = value;
			hexCache[P_0] = text;
		}
		UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, val.width - 128f, 22f), P_1, UiTheme.F0379, UiTheme.F0338);
		GraphicsDraw.FillRect(val.xMax - 124f, val.y + 2f, 24f, 18f, Color32.op_Implicit(val2));
		GraphicsDraw.DrawRectOutline(val.xMax - 124f, val.y + 2f, 24f, 18f, new Color(1f, 1f, 1f, 0.25f));
		Rect val5 = UiTheme.PixelRect(val.xMax - 96f, val.y, 96f, 22f);
		UiTheme.DrawStyleRect(val5, UiTheme.F0350);
		if (hexFieldStyle == null || (Object)(object)hexFieldStyle.font != (Object)(object)UiTheme.F0388.font || hexFieldStyle.fontSize != UiTheme.F0388.fontSize)
		{
			hexFieldStyle = new GUIStyle(UiTheme.F0388)
			{
				alignment = (TextAnchor)4,
				contentOffset = new Vector2(0f, -1.5f)
			};
		}
		hexFieldStyle.normal.textColor = UiTheme.F0337;
		hexFieldStyle.focused.textColor = UiTheme.F0337;
		hexFieldStyle.hover.textColor = UiTheme.F0337;
		string text2 = GUI.TextField(val5, text, 7, hexFieldStyle);
		if (!string.Equals(text2, text, StringComparison.Ordinal))
		{
			P_2 = text2;
			hexCache[P_0] = text2;
			if (UiTheme.M0469(text2, out var val6))
			{
				float num4 = default;
				float num5 = default;
				float num6 = default;
				Color.RGBToHSV(Color32.op_Implicit(val6), ref num4, ref num5, ref num6);
				value = new Vector3(num4, num5, num6);
				hsvCache[P_0] = value;
			}
		}
		Event current = Event.current;
		if (((int)current.type == 0 || (int)current.type == 3) && current.button == 0)
		{
			if ((int)current.type == 0 && UiTheme.F0397 && val3.Contains(current.mousePosition))
			{
				GUIUtility.hotControl = controlID;
			}
			else if ((int)current.type == 0 && UiTheme.F0397 && val4.Contains(current.mousePosition))
			{
				GUIUtility.hotControl = controlID2;
			}
			if (GUIUtility.hotControl == controlID)
			{
				value.y = Mathf.Clamp01((current.mousePosition.x - val3.x) / Mathf.Max(1f, val3.width));
				value.z = 1f - Mathf.Clamp01((current.mousePosition.y - val3.y) / Mathf.Max(1f, val3.height));
				hsvCache[P_0] = value;
				P_2 = UiTheme.M0471(Color32.op_Implicit(Color.HSVToRGB(value.x, value.y, value.z)));
				hexCache[P_0] = P_2;
				current.Use();
			}
			else if (GUIUtility.hotControl == controlID2)
			{
				value.x = Mathf.Clamp01((current.mousePosition.x - val4.x) / Mathf.Max(1f, val4.width));
				hsvCache[P_0] = value;
				P_2 = UiTheme.M0471(Color32.op_Implicit(Color.HSVToRGB(value.x, value.y, value.z)));
				hexCache[P_0] = P_2;
				current.Use();
			}
		}
		else if ((int)current.type == 1 && (GUIUtility.hotControl == controlID || GUIUtility.hotControl == controlID2))
		{
			GUIUtility.hotControl = 0;
			current.Use();
		}
		if ((int)current.type == 7)
		{
			Texture2D val7 = BuildHueTexture(P_0, value.x);
			GUI.DrawTexture(val3, (Texture)(object)val7, (ScaleMode)0);
			GraphicsDraw.DrawRectOutline(val3.x, val3.y, val3.width, val3.height, new Color(1f, 1f, 1f, 0.14f));
			float num7 = val3.x + value.y * val3.width;
			float num8 = val3.y + (1f - value.z) * val3.height;
			GraphicsDraw.DrawRectOutline(num7 - 4f, num8 - 4f, 8f, 8f, Color.black);
			GraphicsDraw.DrawRectOutline(num7 - 3f, num8 - 3f, 6f, 6f, Color.white);
			GUI.DrawTexture(val4, (Texture)(object)hueTexture, (ScaleMode)0);
			GraphicsDraw.DrawRectOutline(val4.x, val4.y, val4.width, val4.height, new Color(1f, 1f, 1f, 0.14f));
			float num9 = val4.x + value.x * val4.width;
			GraphicsDraw.FillRect(num9 - 2f, val4.y - 1f, 4f, val4.height + 2f, Color.white);
			GraphicsDraw.DrawRectOutline(num9 - 2f, val4.y - 1f, 4f, val4.height + 2f, Color.black);
		}
		return P_2;
	}

	public bool Foldout(string P_0, string P_1, bool P_2 = false)
	{
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		if (!UiTheme.F0420.TryGetValue(P_0, out var value))
		{
			value = P_2;
			UiTheme.F0420[P_0] = value;
		}
		Rect val = Row(31f);
		DrawRowSeparator(val);
		if (MeasureOnly)
		{
			return value;
		}
		Event current = Event.current;
		bool flag = UiTheme.F0397 && val.Contains(current.mousePosition);
		if ((int)current.type == 7)
		{
			if (UiTheme.F0417.Count > 256)
			{
				UiTheme.F0417.Clear();
			}
			float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			if (!UiTheme.F0417.TryGetValue(P_0, out var value2))
			{
				value2 = (value ? 1f : 0f);
			}
			value2 = Mathf.Lerp(value2, value ? 1f : 0f, 1f - Mathf.Exp((0f - num) * 24f));
			if (Mathf.Abs(value2 - (value ? 1f : 0f)) < 0.001f)
			{
				value2 = (value ? 1f : 0f);
			}
			UiTheme.F0417[P_0] = value2;
			if (flag)
			{
				UiTheme.DrawStyleRect(new Rect(val.x - 5f, val.y + 1f, val.width + 10f, val.height - 2f), UiTheme.F0359);
			}
			Rect val2 = UiTheme.PixelRect(val.x, val.y, 16f, val.height);
			Color val3 = ((value | flag) ? UiTheme.F0337 : UiTheme.F0339);
			if (val2.y >= 1f && val2.yMax <= F0429 - 1f && value2 > 0.01f)
			{
				Matrix4x4 matrix = GUI.matrix;
				try
				{
					UiTheme.M0489(90f * value2, val2.center);
					UiTheme.DrawText(val2, ">", UiTheme.F0382, val3);
				}
				finally
				{
					GUI.matrix = matrix;
				}
			}
			else
			{
				UiTheme.DrawText(val2, value ? "v" : ">", UiTheme.F0382, val3);
			}
			Color val4 = ((value | flag) ? UiTheme.F0337 : UiTheme.F0339);
			UiTheme.DrawText(UiTheme.PixelRect(val.x + 19f, val.y, val.width - 22f, val.height), P_1, UiTheme.F0379, val4);
		}
		if (((int)current.type == 0 && current.button == 0) & flag)
		{
			value = !value;
			UiTheme.F0420[P_0] = value;
			current.Use();
		}
		return value;
	}

	internal static void Cleanup()
	{
		if ((Object)(object)hueTexture != (Object)null)
		{
			Object.Destroy((Object)(object)hueTexture);
			hueTexture = null;
		}
		foreach (T0056 value in colorState.Values)
		{
			if ((Object)(object)value?.F0447 != (Object)null)
			{
				Object.Destroy((Object)(object)value.F0447);
			}
		}
		colorState.Clear();
		hsvCache.Clear();
		hexCache.Clear();
		hexFieldStyle = null;
		F0440.Clear();
	}

	static UiLayout()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
