using System;
using System.Collections.Generic;
using System.IO;
using SDG.Unturned;
using UnityEngine;

public class MapOverlay
{
	private readonly CheatConfig F1299;

	private string F1300;

	private Texture2D F1301;

	private Texture2D F1302;

	private float F1303 = 1f;

	private Vector2 F1304 = new Vector2(0.5f, 0.5f);

	private bool F1305;

	private Vector2 F1306;

	public Vector2 F1307;

	public bool F1308;

	public float Zoom => F1303;

	public MapOverlay(CheatConfig P_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		F1299 = P_0;
	}

	public void M1524()
	{
		M1526();
		F1300 = null;
		M1527();
	}

	public void M1525()
	{
		M1526();
	}

	private void M1526()
	{
		if ((Object)(object)F1301 != (Object)null)
		{
			Object.Destroy((Object)(object)F1301);
			F1301 = null;
		}
		if ((Object)(object)F1302 != (Object)null)
		{
			Object.Destroy((Object)(object)F1302);
			F1302 = null;
		}
	}

	public void M1527()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		F1303 = 1f;
		F1304 = new Vector2(0.5f, 0.5f);
	}

	public void M1528()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Player.LocalPlayer == (Object)null))
		{
			Vector2 val = M1532(((Component)Player.LocalPlayer).transform.position);
			F1304 = M1534(val, F1303);
		}
	}

	public void M1529(Vector3 P_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		F1303 = Mathf.Max(F1303, 2.2f);
		Vector2 val = M1532(P_0);
		F1304 = M1534(val, F1303);
	}

	private void M1530()
	{
		string text = ((Level.info != null) ? Level.info.path : null);
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.Equals(F1300, text, StringComparison.OrdinalIgnoreCase))
			{
				M1526();
				F1300 = text;
				M1527();
			}
			if (!F1299.MapUseChart && (Object)(object)F1301 == (Object)null)
			{
				F1301 = M1531(Path.Combine(text, "Map.png")) ?? M1531(Path.Combine(text, "Chart.png"));
			}
			else if (F1299.MapUseChart && (Object)(object)F1302 == (Object)null)
			{
				F1302 = M1531(Path.Combine(text, "Chart.png")) ?? M1531(Path.Combine(text, "Map.png"));
			}
		}
	}

	private static Texture2D M1531(string P_0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(P_0) || !File.Exists(P_0))
		{
			return null;
		}
		try
		{
			byte[] array = File.ReadAllBytes(P_0);
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			if (ImageConversion.LoadImage(val, array, false))
			{
				return val;
			}
			Object.Destroy((Object)(object)val);
		}
		catch
		{
		}
		return null;
	}

	public static Vector2 M1532(Vector3 P_0)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CartographyVolumeManager val = VolumeManager<CartographyVolume, CartographyVolumeManager>.Get();
		CartographyVolume val2 = ((val != null) ? val.GetMainVolume() : null);
		if ((Object)(object)val2 != (Object)null && (Object)(object)((Component)val2).transform != (Object)null)
		{
			Vector3 val3 = ((Component)val2).transform.InverseTransformPoint(P_0);
			return new Vector2(val3.x + 0.5f, val3.z + 0.5f);
		}
		float num = Mathf.Max(128f, (float)(int)Level.size - (float)(int)Level.border * 2f);
		return new Vector2(P_0.x / num + 0.5f, P_0.z / num + 0.5f);
	}

	public static Vector3 M1533(Vector2 P_0)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CartographyVolumeManager val = VolumeManager<CartographyVolume, CartographyVolumeManager>.Get();
		CartographyVolume val2 = ((val != null) ? val.GetMainVolume() : null);
		if ((Object)(object)val2 != (Object)null && (Object)(object)((Component)val2).transform != (Object)null)
		{
			return ((Component)val2).transform.TransformPoint(new Vector3(P_0.x - 0.5f, 0f, P_0.y - 0.5f));
		}
		float num = Mathf.Max(128f, (float)(int)Level.size - (float)(int)Level.border * 2f);
		return new Vector3((P_0.x - 0.5f) * num, 0f, (P_0.y - 0.5f) * num);
	}

	private static Vector2 M1534(Vector2 P_0, float P_1)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.5f / Mathf.Max(1f, P_1);
		return new Vector2(Mathf.Clamp(P_0.x, num, 1f - num), Mathf.Clamp(P_0.y, num, 1f - num));
	}

	private bool M1535(Vector2 P_0, Rect P_1, float P_2, out Vector2 P_3)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		float num = F1304.x - P_2;
		float num2 = F1304.y - P_2;
		float num3 = P_2 * 2f;
		float num4 = (P_0.x - num) / num3;
		float num5 = 1f - (P_0.y - num2) / num3;
		P_3 = new Vector2(num4 * P_1.width, num5 * P_1.height);
		if (num4 >= -0.02f && num4 <= 1.02f && num5 >= -0.02f)
		{
			return num5 <= 1.02f;
		}
		return false;
	}

	private Vector2 M1536(Vector2 P_0, float P_1, float P_2, float P_3)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		float num = P_3 * 2f;
		float num2 = F1304.x - P_3 + Mathf.Clamp01(P_0.x / Mathf.Max(1f, P_1)) * num;
		float num3 = F1304.y - P_3 + (1f - Mathf.Clamp01(P_0.y / Mathf.Max(1f, P_2))) * num;
		return new Vector2(num2, num3);
	}

	public void M1537(Rect P_0, TeleportTools P_1, PlayerInfoEsp P_2, AdminWatcher P_3 = null, ulong P_4 = 0uL)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Invalid comparison between Unknown and I4
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Invalid comparison between Unknown and I4
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Invalid comparison between Unknown and I4
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Invalid comparison between Unknown and I4
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Invalid comparison between Unknown and I4
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Invalid comparison between Unknown and I4
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		M1530();
		Texture2D val = (F1299.MapUseChart ? (F1302 ?? F1301) : (F1301 ?? F1302));
		UiTheme.DrawStyleRect(P_0, UiTheme.F0350);
		Rect val2 = UiTheme.PixelRect(P_0.x + 3f, P_0.y + 3f, P_0.width - 6f, P_0.height - 6f);
		Event current = Event.current;
		bool num = UiTheme.F0397 && val2.Contains(current.mousePosition);
		float num2 = 0.5f / Mathf.Max(1f, F1303);
		if (num)
		{
			Vector2 val3 = current.mousePosition - val2.position;
			Vector2 val4 = M1536(val3, val2.width, val2.height, num2);
			Vector3 val5 = M1533(val4);
			F1307 = new Vector2(val5.x, val5.z);
			F1308 = true;
			if ((int)current.type == 6)
			{
				float f = F1303;
				float num3 = ((current.delta.y < 0f) ? 1.18f : 0.84745765f);
				F1303 = Mathf.Clamp(F1303 * num3, 1f, 6f);
				if (!Mathf.Approximately(f, F1303))
				{
					float num4 = 0.5f / F1303;
					float num5 = Mathf.Clamp01(val3.x / val2.width);
					float num6 = 1f - Mathf.Clamp01(val3.y / val2.height);
					F1304.x = val4.x - (num5 - 0.5f) * (num4 * 2f);
					F1304.y = val4.y - (num6 - 0.5f) * (num4 * 2f);
					F1304 = M1534(F1304, F1303);
				}
				current.Use();
				num2 = 0.5f / F1303;
			}
			if ((int)current.type == 0 && (current.button == 1 || current.button == 2))
			{
				F1305 = true;
				F1306 = current.mousePosition;
				current.Use();
			}
			if (!WorldState.IsExternalMultiplayer && (int)current.type == 0 && current.button == 0)
			{
				P_1.TeleportTo(val5.x, val5.z, "Map Click");
				current.Use();
			}
		}
		else
		{
			F1308 = false;
		}
		if (F1305)
		{
			if ((int)current.type == 3 && (current.button == 1 || current.button == 2))
			{
				Vector2 val6 = current.mousePosition - F1306;
				F1306 = current.mousePosition;
				float num7 = num2 * 2f;
				F1304.x -= val6.x / Mathf.Max(1f, val2.width) * num7;
				F1304.y += val6.y / Mathf.Max(1f, val2.height) * num7;
				F1304 = M1534(F1304, F1303);
				current.Use();
			}
			else if ((int)current.type == 1 || (!Input.GetMouseButton(1) && !Input.GetMouseButton(2)))
			{
				F1305 = false;
				if ((int)current.type == 1)
				{
					current.Use();
				}
			}
		}
		if ((int)current.type != 7)
		{
			return;
		}
		F1304 = M1534(F1304, F1303);
		num2 = 0.5f / F1303;
		Rect val7 = new Rect(0f, 0f, val2.width, val2.height);
		GUI.BeginClip(val2);
		try
		{
			if ((Object)(object)val != (Object)null)
			{
				Rect val8 = new Rect(F1304.x - num2, F1304.y - num2, num2 * 2f, num2 * 2f);
				GUI.DrawTextureWithTexCoords(val7, (Texture)(object)val, val8, true);
			}
			else
			{
				GraphicsDraw.FillRect(0f, 0f, val7.width, val7.height, Color32.op_Implicit(new Color32((byte)18, (byte)22, (byte)28, byte.MaxValue)));
				UiTheme.DrawText(new Rect(12f, val7.height * 0.5f - 10f, val7.width - 24f, 20f), "Map texture unavailable for this level", UiTheme.F0381, UiTheme.F0339);
			}
			Color val9 = new Color(1f, 1f, 1f, 0.05f);
			for (int i = 1; i <= 3; i++)
			{
				float num8 = Mathf.Round(val7.width * ((float)i * 0.25f));
				float num9 = Mathf.Round(val7.height * ((float)i * 0.25f));
				GraphicsDraw.FillRect(num8, 0f, 1f, val7.height, val9);
				GraphicsDraw.FillRect(0f, num9, val7.width, 1f, val9);
			}
			if (F1299.MapShowLocations)
			{
				IReadOnlyList<(string, Vector3)> readOnlyList = P_1.M2221();
				Color val10 = new Color(1f, 0.94f, 0.72f, 0.92f);
				for (int j = 0; j < readOnlyList.Count; j++)
				{
					Vector2 val11 = M1532(readOnlyList[j].Item2);
					if (M1535(val11, val7, num2, out var val12))
					{
						GraphicsDraw.DrawDot(val12, 3f, val10);
						GraphicsDraw.DrawText(val12.x, val12.y + 3f, readOnlyList[j].Item1, val10);
					}
				}
			}
			if (F1299.MapShowWaypoints)
			{
				Color val13 = new Color(0.75f, 0.55f, 1f, 0.95f);
				for (int k = 0; k < 10; k++)
				{
					if (F1299.SavedPositionUsed[k])
					{
						Vector2 val14 = M1532(F1299.SavedPositions[k]);
						if (M1535(val14, val7, num2, out var val15))
						{
							GraphicsDraw.DrawDot(val15, 5f, val13);
							GraphicsDraw.DrawText(val15.x, val15.y - 14f, F1299.SavedPositionNames[k], val13);
						}
					}
				}
			}
			if (F1299.MapShowZombies && ZombieManager.regions != null)
			{
				ZombieRegion[] regions = ZombieManager.regions;
				foreach (ZombieRegion val16 in regions)
				{
					if (((val16 != null) ? val16.zombies : null) == null)
					{
						continue;
					}
					for (int m = 0; m < val16.zombies.Count; m++)
					{
						Zombie val17 = val16.zombies[m];
						if ((Object)(object)val17 == (Object)null || val17.isDead || (Object)(object)((Component)val17).transform == (Object)null)
						{
							continue;
						}
						Vector2 val18 = M1532(((Component)val17).transform.position);
						if (M1535(val18, val7, num2, out var val19))
						{
							bool flag = val17.isBoss || val17.isMega;
							GraphicsDraw.DrawDot(val19, flag ? 5.5f : 3f, PlayerInfoEsp.GetZombieColor(val17));
							if (flag)
							{
								GraphicsDraw.DrawText(val19.x, val19.y + 4f, val17.isBoss ? "BOSS" : "MEGA", new Color(1f, 0.45f, 0.2f));
							}
						}
					}
				}
			}
			if (F1299.MapShowVehicles && VehicleManager.vehicles != null)
			{
				for (int n = 0; n < VehicleManager.vehicles.Count; n++)
				{
					InteractableVehicle val20 = VehicleManager.vehicles[n];
					if ((Object)(object)val20 == (Object)null || val20.isExploded || (Object)(object)((Component)val20).transform == (Object)null)
					{
						continue;
					}
					Vector2 val21 = M1532(((Component)val20).transform.position);
					if (M1535(val21, val7, num2, out var val22))
					{
						Color val23 = (Color)(val20.isLocked ? new Color(1f, 0.52f, 0.52f) : UiTheme.F0345);
						GraphicsDraw.DrawDot(val22, 4.5f, val23);
						if (F1303 >= 2f && val20.asset != null)
						{
							GraphicsDraw.DrawText(val22.x, val22.y + 4f, val20.asset.vehicleName, val23);
						}
					}
				}
			}
			if (F1299.MapShowAirdrops && P_2 != null)
			{
				P_2.RefreshCarepackages();
				Color val24 = new Color(0.25f, 0.95f, 0.92f);
				foreach (Carepackage activePackage in P_2.ActivePackages)
				{
					if (!((Object)(object)activePackage == (Object)null) && !((Object)(object)((Component)activePackage).transform == (Object)null))
					{
						Vector2 val25 = M1532(((Component)activePackage).transform.position);
						if (M1535(val25, val7, num2, out var val26))
						{
							GraphicsDraw.DrawDot(val26, 6f, val24);
							GraphicsDraw.DrawText(val26.x, val26.y + 5f, "AIRDROP", val24);
						}
					}
				}
			}
			if (Provider.clients != null)
			{
				Player localPlayer = Player.LocalPlayer;
				for (int num10 = 0; num10 < Provider.clients.Count; num10++)
				{
					SteamPlayer val27 = Provider.clients[num10];
					if ((Object)(object)((val27 != null) ? val27.player : null) == (Object)null || (Object)(object)val27.player == (Object)(object)localPlayer || (Object)(object)((Component)val27.player).transform == (Object)null || ((Object)(object)val27.player.life != (Object)null && val27.player.life.isDead))
					{
						continue;
					}
					Vector3 position = ((Component)val27.player).transform.position;
					Vector3 val28 = position - PlayerManager.CulledPosition;
					if (val28.sqrMagnitude < 4f)
					{
						continue;
					}
					Vector2 val29 = M1532(position);
					if (M1535(val29, val7, num2, out var val30))
					{
						ulong num11 = AdminWatcher.M1612(val27, val27.player);
						int relationKind = F1299.GetRelationKind(num11);
						bool flag2 = AdminWatcher.M1611(localPlayer, val27.player);
						bool flag3 = AdminWatcher.M1615(val27) || (int)val27.player.AdminUsageFlags > 0;
						bool flag4 = num11 != 0L && (num11 == P_4 || (P_3 != null && num11 == P_3.SpectateSteamId));
						Color val31 = new Color(0.96f, 0.42f, 0.48f);
						if (relationKind == 1)
						{
							val31 = new Color(0.2f, 0.92f, 0.56f);
						}
						else if (flag2)
						{
							val31 = new Color(0.24f, 0.78f, 0.98f);
						}
						else if (relationKind == 2)
						{
							val31 = new Color(1f, 0.18f, 0.3f);
						}
						else if (flag3)
						{
							val31 = new Color(0.98f, 0.74f, 0.16f);
						}
						if (flag4)
						{
							UiTheme.DrawDot(new Rect(val30.x - 8f, val30.y - 8f, 16f, 16f), new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, 0.38f));
						}
						GraphicsDraw.DrawDot(val30, flag4 ? 5.5f : 4.2f, val31);
						if ((((F1303 >= 1.4f) | flag4) || relationKind == 2) | flag3)
						{
							GraphicsDraw.DrawText(val30.x, val30.y + 4f, AdminWatcher.M1616(val27), val31);
						}
					}
				}
			}
			Player localPlayer2 = Player.LocalPlayer;
			if ((Object)(object)((localPlayer2 != null) ? localPlayer2.quests : null) != (Object)null && Player.LocalPlayer.quests.isMarkerPlaced)
			{
				Vector2 val32 = M1532(Player.LocalPlayer.quests.markerPosition);
				if (M1535(val32, val7, num2, out var val33))
				{
					GraphicsDraw.DrawDot(val33, 5f, UiTheme.F0344);
					GraphicsDraw.DrawText(val33.x, val33.y - 14f, "MARKER", UiTheme.F0344);
				}
			}
			if ((Object)(object)Player.LocalPlayer != (Object)null && (Object)(object)((Component)Player.LocalPlayer).transform != (Object)null)
			{
				Vector2 val34 = M1532(((Component)Player.LocalPlayer).transform.position);
				if (M1535(val34, val7, num2, out var val35))
				{
					Camera instance = MainCamera.instance;
					CartographyVolumeManager val36 = VolumeManager<CartographyVolume, CartographyVolumeManager>.Get();
					CartographyVolume val37 = ((val36 != null) ? val36.GetMainVolume() : null);
					float num12 = (((Object)(object)val37 != (Object)null && (Object)(object)((Component)val37).transform != (Object)null) ? ((Component)val37).transform.eulerAngles.y : 0f);
					float num13 = ((((Object)(object)instance != (Object)null && (Object)(object)((Component)instance).transform != (Object)null) ? ((Component)instance).transform.eulerAngles.y : ((Component)Player.LocalPlayer).transform.eulerAngles.y) - num12) * ((float)Math.PI / 180f);
					Vector2 val38 = new Vector2(Mathf.Sin(num13), 0f - Mathf.Cos(num13));
					GraphicsDraw.DrawLine(val35, val35 + val38 * 14f, UiTheme.F0324, 2f);
					UiTheme.DrawDot(new Rect(val35.x - 5f, val35.y - 5f, 10f, 10f), new Color(0f, 0f, 0f, 0.65f));
					UiTheme.DrawDot(new Rect(val35.x - 3.5f, val35.y - 3.5f, 7f, 7f), Color.white);
					UiTheme.DrawDot(new Rect(val35.x - 2f, val35.y - 2f, 4f, 4f), UiTheme.F0324);
				}
			}
			Rect val39 = new Rect(8f, 8f, 62f, 18f);
			UiTheme.DrawStyleRect(val39, UiTheme.F0372);
			UiTheme.DrawText(val39, $"{F1303:0.0}x", UiTheme.F0382, UiTheme.F0337);
		}
		finally
		{
			GUI.EndClip();
		}
	}
}
