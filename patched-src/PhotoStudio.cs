using System;
using System.Collections;
using System.IO;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PhotoStudio
{
	public sealed class T0151 : MonoBehaviour
	{
		internal CheatConfig F1508;

		internal Material F1509;

		internal Material F1510;

		internal Material F1511;

		internal Material F1512;

		internal RenderTexture F1513;

		internal RenderTexture F1514;

		internal bool F1515;

		internal bool F1516;

		internal float F1517;

		internal bool F1518;

		internal EPlayerPerspective F1519;

		public void M1650()
		{
			F1515 = false;
			if ((Object)(object)F1513 != (Object)null)
			{
				F1513.Release();
				Object.Destroy((Object)(object)F1513);
				F1513 = null;
			}
			if ((Object)(object)F1514 != (Object)null)
			{
				F1514.Release();
				Object.Destroy((Object)(object)F1514);
				F1514 = null;
			}
		}

		private void OnDisable()
		{
			F1515 = false;
		}

		private void OnDestroy()
		{
			M1650();
			if ((Object)(object)F1509 != (Object)null)
			{
				Object.Destroy((Object)(object)F1509);
				F1509 = null;
			}
			if ((Object)(object)F1510 != (Object)null)
			{
				Object.Destroy((Object)(object)F1510);
				F1510 = null;
			}
			if ((Object)(object)F1511 != (Object)null)
			{
				Object.Destroy((Object)(object)F1511);
				F1511 = null;
			}
			if ((Object)(object)F1512 != (Object)null)
			{
				Object.Destroy((Object)(object)F1512);
				F1512 = null;
			}
		}

		private void OnRenderImage(RenderTexture P_0, RenderTexture P_1)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			CheatConfig f = F1508;
			Player localPlayer = Player.LocalPlayer;
			EPlayerPerspective val = (EPlayerPerspective)(((Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null) ? ((int)Player.LocalPlayer.look.perspective) : 0);
			if (!F1518 || val != F1519)
			{
				F1518 = true;
				F1519 = val;
				F1515 = false;
			}
			int num;
			int num2;
			if (f != null && f.IsActive && WorldState.InWorld)
			{
				num = (f.Is3dFxAllowed ? 1 : 0);
				if (num != 0 && F1516)
				{
					num2 = ((F1517 > 0.015f) ? 1 : 0);
					goto IL_008f;
				}
			}
			else
			{
				num = 0;
			}
			num2 = 0;
			goto IL_008f;
			IL_008f:
			bool flag = (byte)num2 != 0;
			bool flag2 = num != 0 && (f.ScreenPostFxMode != 0 || f.ColorGradingEnabled || f.GradingVignette > 0.01f);
			if (!flag && !flag2)
			{
				if (F1515)
				{
					F1515 = false;
				}
				Graphics.Blit((Texture)(object)P_0, P_1);
				return;
			}
			RenderTexture val2 = P_0;
			RenderTexture val3 = null;
			try
			{
				if (flag2 && f.ScreenPostFxMode == 1)
				{
					float num3 = Mathf.Clamp(f.ScreenPostFxStrength, 0.1f, 1.5f);
					int num4 = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(2f, 5f, num3 / 1.5f)), 2, 6);
					int num5 = Mathf.Max(160, Screen.width / num4);
					int num6 = Mathf.Max(90, Screen.height / num4);
					FilterMode filterMode = ((Texture)P_0).filterMode;
					val3 = RenderTexture.GetTemporary(num5, num6, 0, P_0.format);
					((Texture)val3).filterMode = (FilterMode)0;
					((Texture)P_0).filterMode = (FilterMode)0;
					Graphics.Blit((Texture)(object)P_0, val3);
					((Texture)P_0).filterMode = filterMode;
					val2 = val3;
				}
				if (flag)
				{
					M1651(val2, P_1);
				}
				else
				{
					if (F1515)
					{
						F1515 = false;
					}
					Graphics.Blit((Texture)(object)val2, P_1);
				}
			}
			finally
			{
				if ((Object)(object)val3 != (Object)null)
				{
					RenderTexture.ReleaseTemporary(val3);
				}
			}
			if (!flag2)
			{
				return;
			}
			M1654();
			if ((Object)(object)F1509 == (Object)null)
			{
				return;
			}
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = P_1;
			GL.PushMatrix();
			GL.LoadOrtho();
			try
			{
				if (f.ColorGradingEnabled)
				{
					M1656(f);
				}
				else if (f.GradingVignette > 0.01f)
				{
					F1509.SetPass(0);
					GL.Begin(7);
					M1660(Mathf.Clamp01(f.GradingVignette));
					GL.End();
				}
				if (f.ScreenPostFxMode == 2)
				{
					M1657(f.ScreenPostFxStrength);
				}
				else if (f.ScreenPostFxMode == 3)
				{
					M1658(f.ScreenPostFxStrength);
				}
			}
			finally
			{
				GL.PopMatrix();
				RenderTexture.active = active;
			}
		}

		private void M1651(RenderTexture P_0, RenderTexture P_1)
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Expected Obj, but got Unknown
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			int num = Math.Max(16, ((Texture)P_0).width);
			int num2 = Math.Max(16, ((Texture)P_0).height);
			if ((Object)(object)F1513 == (Object)null || ((Texture)F1513).width != num || ((Texture)F1513).height != num2 || F1513.format != P_0.format)
			{
				M1650();
				F1513 = new RenderTexture(num, num2, 0, P_0.format)
				{
					name = "__thojyy_rsmb_accum",
					filterMode = (FilterMode)1,
					wrapMode = (TextureWrapMode)1,
					hideFlags = (HideFlags)61
				};
				F1513.Create();
				F1515 = false;
			}
			M1653();
			if (!F1515 || (Object)(object)F1512 == (Object)null || (Object)(object)F1511 == (Object)null)
			{
				Graphics.Blit((Texture)(object)P_0, F1513);
				M1652(F1513);
				F1515 = true;
				Graphics.Blit((Texture)(object)F1513, P_1);
				return;
			}
			float num3 = Mathf.Clamp(Time.unscaledDeltaTime * 60f, 0.25f, 4f);
			float num4 = Mathf.Clamp(F1517 * 0.34f, 0.04f, 0.44f);
			float num5 = Mathf.Clamp(1f - Mathf.Pow(num4, num3), 0.35f, 0.98f);
			if ((Object)(object)F1514 == (Object)null || ((Texture)F1514).width != num || ((Texture)F1514).height != num2 || F1514.format != P_0.format)
			{
				if ((Object)(object)F1514 != (Object)null)
				{
					F1514.Release();
					Object.Destroy((Object)(object)F1514);
				}
				F1514 = new RenderTexture(num, num2, 0, P_0.format)
				{
					name = "__thojyy_rsmb_clean",
					filterMode = (FilterMode)1,
					wrapMode = (TextureWrapMode)1,
					hideFlags = (HideFlags)61
				};
				F1514.Create();
			}
			Graphics.Blit((Texture)(object)P_0, F1514);
			M1652(F1514);
			F1512.color = new Color(1f, 1f, 1f, num5);
			Graphics.Blit((Texture)(object)F1514, F1513, F1512);
			Graphics.Blit((Texture)(object)F1513, P_1);
		}

		private void M1652(RenderTexture P_0)
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)P_0 == (Object)null) && !((Object)(object)F1511 == (Object)null))
			{
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = P_0;
				GL.PushMatrix();
				GL.LoadOrtho();
				F1511.SetPass(0);
				GL.Begin(7);
				M1661(0f, 0f, 1f, 1f, Color.white);
				GL.End();
				GL.PopMatrix();
				RenderTexture.active = active;
			}
		}

		private void M1653()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Expected Obj, but got Unknown
			if ((Object)(object)F1511 == (Object)null)
			{
				Shader val = Shader.Find("UI/Default") ?? Shader.Find("Hidden/Internal-Colored");
				if ((Object)(object)val != (Object)null)
				{
					F1511 = new Material(val)
					{
						hideFlags = (HideFlags)61
					};
					if (F1511.HasProperty("_SrcBlend"))
					{
						F1511.SetInt("_SrcBlend", 1);
					}
					if (F1511.HasProperty("_DstBlend"))
					{
						F1511.SetInt("_DstBlend", 0);
					}
					if (F1511.HasProperty("_Cull"))
					{
						F1511.SetInt("_Cull", 0);
					}
					if (F1511.HasProperty("_ZWrite"))
					{
						F1511.SetInt("_ZWrite", 0);
					}
					if (F1511.HasProperty("_ZTest"))
					{
						F1511.SetInt("_ZTest", 8);
					}
					if (F1511.HasProperty("_ColorMask"))
					{
						F1511.SetInt("_ColorMask", 1);
					}
				}
			}
			if ((Object)(object)F1512 == (Object)null)
			{
				Shader val2 = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
				if ((Object)(object)val2 != (Object)null)
				{
					F1512 = new Material(val2)
					{
						hideFlags = (HideFlags)61
					};
					F1512.SetInt("_Cull", 0);
					F1512.SetInt("_ZWrite", 0);
					F1512.SetInt("_ZTest", 8);
				}
			}
		}

		private void M1654()
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			if (!((Object)(object)F1509 != (Object)null))
			{
				Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
				if (!((Object)(object)val == (Object)null))
				{
					F1509 = new Material(val)
					{
						hideFlags = (HideFlags)61
					};
					F1509.SetInt("_SrcBlend", 5);
					F1509.SetInt("_DstBlend", 10);
					F1509.SetInt("_Cull", 0);
					F1509.SetInt("_ZWrite", 0);
					F1509.SetInt("_ZTest", 8);
				}
			}
		}

		private void M1655()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			if (!((Object)(object)F1510 != (Object)null))
			{
				Shader val = Shader.Find("Hidden/Internal-Colored");
				if (!((Object)(object)val == (Object)null))
				{
					F1510 = new Material(val)
					{
						hideFlags = (HideFlags)61
					};
					F1510.SetInt("_SrcBlend", 2);
					F1510.SetInt("_DstBlend", 3);
					F1510.SetInt("_Cull", 0);
					F1510.SetInt("_ZWrite", 0);
					F1510.SetInt("_ZTest", 8);
				}
			}
		}

		private void M1656(CheatConfig P_0)
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			F1509.SetPass(0);
			GL.Begin(7);
			float num = Mathf.Clamp(P_0.GradingTemperature, -1f, 1f);
			if (Mathf.Abs(num) > 0.02f)
			{
				M1659((num > 0f) ? new Color(1f, 0.58f, 0.22f, num * 0.22f) : new Color(0.22f, 0.62f, 1f, (0f - num) * 0.22f));
			}
			float num2 = Mathf.Clamp(P_0.GradingBrightness, 0.4f, 1.8f);
			if (num2 < 0.99f)
			{
				M1659(new Color(0f, 0f, 0f, Mathf.Clamp01((1f - num2) * 0.85f)));
			}
			else if (num2 > 1.01f)
			{
				M1659(new Color(1f, 1f, 1f, Mathf.Clamp01((num2 - 1f) * 0.42f)));
			}
			float num3 = Mathf.Clamp(P_0.GradingSaturation, 0f, 1.8f);
			if (num3 < 0.98f)
			{
				M1659(new Color(0.45f, 0.45f, 0.46f, Mathf.Clamp01((1f - num3) * 0.45f)));
			}
			else if (num3 > 1.02f)
			{
				float num4 = Mathf.Clamp((num3 - 1f) * 0.16f, 0f, 0.12f);
				M1660(num4 * 0.85f);
				GL.End();
				M1655();
				if ((Object)(object)F1510 != (Object)null)
				{
					F1510.SetPass(0);
					GL.Begin(7);
					M1659(new Color(0.5f + num4 * 0.62f, 0.5f + num4 * 0.58f, 0.5f + num4 * 0.66f, 1f));
					GL.End();
				}
				F1509.SetPass(0);
				GL.Begin(7);
			}
			float num5 = Mathf.Clamp(P_0.GradingContrast, 0.5f, 1.8f);
			if (num5 > 1.04f)
			{
				M1660(Mathf.Clamp01((num5 - 1f) * 0.42f));
			}
			else if (num5 < 0.96f)
			{
				M1659(new Color(0.5f, 0.5f, 0.5f, Mathf.Clamp01((1f - num5) * 0.35f)));
			}
			if (P_0.GradingVignette > 0.01f)
			{
				M1660(Mathf.Clamp01(P_0.GradingVignette));
			}
			GL.End();
		}

		private void M1657(float P_0)
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Clamp(P_0, 0.1f, 1.5f);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			F1509.SetPass(0);
			GL.Begin(7);
			Color val = new Color(0f, 0f, 0f, Mathf.Clamp01(0.16f * num));
			float num2 = 1f / 96f;
			for (int i = 0; i < 96; i += 2)
			{
				float num3 = (float)i * num2;
				M1661(0f, num3, 1f, num3 + num2 * 0.48f, val);
			}
			float num4 = Mathf.Repeat(realtimeSinceStartup * 0.22f, 1.15f) - 0.08f;
			float num5 = 0.045f;
			M1661(0f, num4, 1f, num4 + num5, new Color(0.75f, 0.92f, 1f, 0.09f * num));
			M1661(0f, num4 + num5 * 0.4f, 1f, num4 + num5 * 0.65f, new Color(1f, 0.24f, 0.52f, 0.11f * num));
			M1661(0f, 0f, 0.012f * num, 1f, new Color(1f, 0.12f, 0.36f, 0.14f * num));
			M1661(1f - 0.012f * num, 0f, 1f, 1f, new Color(0.12f, 0.88f, 1f, 0.14f * num));
			GL.End();
		}

		private void M1658(float P_0)
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Clamp(P_0, 0.1f, 1.5f);
			F1509.SetPass(0);
			GL.Begin(7);
			Color val = new Color(0f, 0f, 0f, Mathf.Clamp01(0.24f * num));
			float num2 = 1f / 120f;
			for (int i = 0; i < 120; i += 2)
			{
				float num3 = (float)i * num2;
				M1661(0f, num3, 1f, num3 + num2 * 0.45f, val);
			}
			M1660(Mathf.Clamp01(0.32f * num));
			GL.End();
		}

		private static void M1659(Color P_0)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			M1661(0f, 0f, 1f, 1f, P_0);
		}

		private static void M1660(float P_0)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			Color val = new Color(0f, 0f, 0f, P_0);
			M1661(0f, 0f, 1f, 0.06f, val);
			M1661(0f, 0.94f, 1f, 1f, val);
			M1661(0f, 0.06f, 0.045f, 0.94f, val);
			M1661(0.955f, 0.06f, 1f, 0.94f, val);
		}

		private static void M1661(float P_0, float P_1, float P_2, float P_3, Color P_4)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			GL.Color(P_4);
			GL.Vertex3(P_0, P_1, 0f);
			GL.Vertex3(P_2, P_1, 0f);
			GL.Vertex3(P_2, P_3, 0f);
			GL.Vertex3(P_0, P_3, 0f);
		}
	}

	public static readonly string[] F1455 = new string[3] { "GPU Shutter", "RSMB Smooth", "Velocity Dynamic" };

	private readonly CheatConfig F1456;

	private readonly MonoBehaviour F1457;

	private T0151 F1458;

	private Camera F1459;

	private GameObject F1460;

	private PostProcessVolume F1461;

	private PostProcessProfile F1462;

	private MotionBlur F1463;

	private Bloom F1464;

	private ChromaticAberration F1465;

	private AmbientOcclusion F1466;

	private GameObject F1467;

	private PostProcessVolume F1468;

	private PostProcessProfile F1469;

	private MotionBlur F1470;

	private FieldInfo F1471;

	private FieldInfo F1472;

	private bool F1473;

	private PostProcessLayer F1474;

	private PostProcessLayer F1475;

	private Camera F1476;

	private DepthTextureMode F1477;

	private bool F1478;

	private Vector3 F1479;

	private Quaternion F1480 = Quaternion.identity;

	private bool F1481;

	private float F1482;

	private bool F1483;

	private Vector3 F1484;

	private float F1485;

	private float F1486;

	private bool F1487;

	private float F1488;

	private bool F1489;

	private float F1490 = 1f;

	private bool F1491;

	private bool F1492;

	private EPlayerPerspective F1493;

	private bool F1494;

	private EPlayerPerspective F1495;

	private bool F1496;

	private int F1497;

	private bool F1498;

	private bool F1499 = true;

	private bool F1500 = true;

	public string F1501 = "";

	public string F1502 = "";

	private Vector3 F1503;

	private Quaternion F1504 = Quaternion.identity;

	private bool F1505;

	private float F1506 = 1f;

	private float F1507 = 1f;

	public bool IsCapturingFrame => F1491;

	public bool ShouldHideHud
	{
		get
		{
			if (!F1491 && (!F1456.IsActive || !F1456.PhotoStudioMode || !F1456.PhotoHideHud))
			{
				if (F1456.IsActive && F1456.TimelapseMode)
				{
					return F1456.TimelapseHideHud;
				}
				return false;
			}
			return true;
		}
	}

	public PhotoStudio(CheatConfig P_0, MonoBehaviour P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		F1456 = P_0;
		F1457 = P_1;
	}

	private void M1637()
	{
		if (!F1473)
		{
			F1473 = true;
			F1471 = typeof(UnturnedPostProcess).GetField("basePostProcessLayer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F1472 = typeof(UnturnedPostProcess).GetField("viewmodelPostProcessLayer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
	}

	private void M1638()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		if ((Object)(object)F1460 == (Object)null)
		{
			F1460 = new GameObject("__thojyy_postfx_base")
			{
				layer = 8,
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F1460);
			F1462 = ScriptableObject.CreateInstance<PostProcessProfile>();
			((Object)F1462).name = "__thojyy_base_profile";
			((Object)F1462).hideFlags = (HideFlags)61;
			F1463 = F1462.AddSettings<MotionBlur>();
			F1464 = F1462.AddSettings<Bloom>();
			F1465 = F1462.AddSettings<ChromaticAberration>();
			F1466 = F1462.AddSettings<AmbientOcclusion>();
			F1461 = F1460.AddComponent<PostProcessVolume>();
			F1461.isGlobal = true;
			F1461.priority = 60f;
			F1461.weight = 1f;
			F1461.sharedProfile = F1462;
		}
		if ((Object)(object)F1467 == (Object)null)
		{
			F1467 = new GameObject("__thojyy_postfx_vm")
			{
				layer = 11,
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F1467);
			F1469 = ScriptableObject.CreateInstance<PostProcessProfile>();
			((Object)F1469).name = "__thojyy_vm_profile";
			((Object)F1469).hideFlags = (HideFlags)61;
			F1470 = F1469.AddSettings<MotionBlur>();
			F1468 = F1467.AddComponent<PostProcessVolume>();
			F1468.isGlobal = true;
			F1468.priority = 60f;
			F1468.weight = 1f;
			F1468.sharedProfile = F1469;
		}
	}

	private void M1639()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F1461 != (Object)null && ((Behaviour)F1461).enabled)
		{
			((Behaviour)F1461).enabled = false;
		}
		if ((Object)(object)F1468 != (Object)null && ((Behaviour)F1468).enabled)
		{
			((Behaviour)F1468).enabled = false;
		}
		if ((Object)(object)F1474 != (Object)null)
		{
			((Behaviour)F1474).enabled = false;
			F1474 = null;
		}
		if ((Object)(object)F1475 != (Object)null)
		{
			((Behaviour)F1475).enabled = false;
			F1475 = null;
		}
		if (F1478 && (Object)(object)F1476 != (Object)null)
		{
			F1476.depthTextureMode = F1477;
		}
		F1478 = false;
		F1476 = null;
		F1481 = false;
		F1496 = false;
		F1497 = 0;
	}

	private void M1640()
	{
		M1639();
		if ((Object)(object)F1460 != (Object)null)
		{
			Object.Destroy((Object)(object)F1460);
			F1460 = null;
			F1461 = null;
		}
		if ((Object)(object)F1462 != (Object)null)
		{
			Object.Destroy((Object)(object)F1462);
			F1462 = null;
		}
		F1463 = null;
		F1464 = null;
		F1465 = null;
		F1466 = null;
		if ((Object)(object)F1467 != (Object)null)
		{
			Object.Destroy((Object)(object)F1467);
			F1467 = null;
			F1468 = null;
		}
		if ((Object)(object)F1469 != (Object)null)
		{
			Object.Destroy((Object)(object)F1469);
			F1469 = null;
		}
		F1470 = null;
	}

	private void M1641(Camera P_0, out bool P_1, out float P_2)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		P_1 = false;
		P_2 = 0f;
		if ((Object)(object)P_0 == (Object)null || !F1456.Is3dFxAllowed)
		{
			M1639();
			return;
		}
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
		bool flag = val != null && val.isAiming;
		float num = ((F1456.MotionBlurAdsReduce & flag) ? 0.22f : 1f);
		float num2 = (F1456.MotionBlurEnabled ? (Mathf.Clamp(F1456.MotionBlurStrength, 0.05f, 1.5f) * num) : 0f);
		Player localPlayer2 = Player.LocalPlayer;
		EPlayerPerspective val2 = (EPlayerPerspective)(((Object)(object)((localPlayer2 != null) ? localPlayer2.look : null) != (Object)null) ? ((int)Player.LocalPlayer.look.perspective) : 0);
		bool num3 = !F1496 || val2 != F1495;
		F1495 = val2;
		F1496 = true;
		if (num3)
		{
			F1497 = 2;
			if ((Object)(object)F1458 != (Object)null)
			{
				F1458.F1515 = false;
			}
			F1482 = 0f;
		}
		else if (F1497 > 0)
		{
			F1497--;
		}
		Vector3 position = ((Component)P_0).transform.position;
		Quaternion rotation = ((Component)P_0).transform.rotation;
		float num4 = Mathf.Max(0.001f, Time.unscaledDeltaTime);
		bool flag2 = num3;
		if (!F1481)
		{
			F1479 = position;
			F1480 = rotation;
			F1481 = true;
			F1482 = 0f;
		}
		else
		{
			Vector3 val3 = position - F1479;
			float magnitude = val3.magnitude;
			float num5 = Quaternion.Angle(F1480, rotation);
			if (magnitude > 1.35f || num5 > 65f)
			{
				flag2 = true;
			}
			if (flag2)
			{
				F1482 = 0f;
				F1497 = Math.Max(F1497, 2);
				if ((Object)(object)F1458 != (Object)null)
				{
					F1458.F1515 = false;
				}
			}
			else
			{
				float num6 = num5 / num4;
				float num7 = magnitude / num4;
				float num8 = Mathf.Clamp01(num6 / 195f + Mathf.Max(0f, num7 - 4f) / 26f);
				F1482 = Mathf.Lerp(F1482, num8, Mathf.Clamp01(num4 * 16f));
			}
			F1479 = position;
			F1480 = rotation;
		}
		int num9 = Mathf.Clamp(F1456.MotionBlurMode, 0, 2);
		float num10;
		if (num9 != 2)
		{
			num10 = num2;
		}
		else
		{
			num10 = ((F1482 > 0.04f) ? (num2 * F1482) : 0f);
		}
		bool flag3 = F1456.PostFxBloom && F1456.PostFxBloomIntensity > 0.02f;
		bool flag4 = F1456.PostFxChromatic && F1456.PostFxChromaticAmount > 0.01f;
		bool flag5 = F1456.PostFxAmbientOcclusion && F1456.PostFxAoIntensity > 0.02f;
		bool flag6 = F1456.MotionBlurEnabled && (num9 == 0 || num9 == 2) && num10 > 0.02f;
		bool num11 = flag6 | flag3 | flag4 | flag5;
		M1637();
		PostProcessLayer val4 = null;
		PostProcessLayer val5 = null;
		if ((Object)(object)UnturnedPostProcess.instance != (Object)null)
		{
			object obj2 = F1471?.GetValue(UnturnedPostProcess.instance);
			val4 = (PostProcessLayer)((obj2 is PostProcessLayer) ? obj2 : null);
			object obj3 = F1472?.GetValue(UnturnedPostProcess.instance);
			val5 = (PostProcessLayer)((obj3 is PostProcessLayer) ? obj3 : null);
		}
		if ((Object)(object)val4 == (Object)null)
		{
			val4 = ((Component)P_0).GetComponent<PostProcessLayer>();
		}
		bool flag7 = (Object)(object)val4 != (Object)null;
		if (num11 & flag7)
		{
			M1638();
			if (!((Behaviour)val4).enabled)
			{
				((Behaviour)val4).enabled = true;
				F1474 = val4;
			}
			if (flag6)
			{
				if (!F1478 || (Object)(object)F1476 != (Object)(object)P_0)
				{
					F1477 = P_0.depthTextureMode;
					F1476 = P_0;
					F1478 = true;
				}
				DepthTextureMode val6 = (DepthTextureMode)5;
				if ((DepthTextureMode)(P_0.depthTextureMode & val6) != val6)
				{
					P_0.depthTextureMode |= val6;
				}
			}
			else if (F1478 && (Object)(object)F1476 != (Object)null)
			{
				F1476.depthTextureMode = F1477;
				F1478 = false;
				F1476 = null;
			}
			float num12 = ((num4 > 0.022f) ? 0.55f : 1f);
			float num13 = Mathf.Lerp(24f, 185f, Mathf.Clamp01(num10 / 1.5f)) * num12;
			int num14 = ((num4 > 0.02f) ? 8 : 14);
			int num15 = Mathf.Clamp(F1456.MotionBlurSamples, 4, num14);
			bool flag8 = flag6 && F1497 == 0;
			((PostProcessEffectSettings)F1463).active = flag8;
			((ParameterOverride<bool>)(object)((PostProcessEffectSettings)F1463).enabled).Override(flag8);
			if (flag8)
			{
				((ParameterOverride<float>)(object)F1463.shutterAngle).Override(num13);
				((ParameterOverride<int>)(object)F1463.sampleCount).Override(num15);
			}
			((PostProcessEffectSettings)F1464).active = flag3;
			((ParameterOverride<bool>)(object)((PostProcessEffectSettings)F1464).enabled).Override(flag3);
			if (flag3)
			{
				((ParameterOverride<float>)(object)F1464.intensity).Override(Mathf.Clamp(F1456.PostFxBloomIntensity, 0.05f, 4f));
				((ParameterOverride<float>)(object)F1464.threshold).Override(Mathf.Clamp(F1456.PostFxBloomThreshold, 0.25f, 2f));
				((ParameterOverride<float>)(object)F1464.softKnee).Override(0.65f);
				((ParameterOverride<float>)(object)F1464.diffusion).Override(7.2f);
				((ParameterOverride<bool>)(object)F1464.fastMode).Override(false);
			}
			((PostProcessEffectSettings)F1465).active = flag4;
			((ParameterOverride<bool>)(object)((PostProcessEffectSettings)F1465).enabled).Override(flag4);
			if (flag4)
			{
				((ParameterOverride<float>)(object)F1465.intensity).Override(Mathf.Clamp(F1456.PostFxChromaticAmount, 0.02f, 1f));
				((ParameterOverride<bool>)(object)F1465.fastMode).Override(false);
			}
			((PostProcessEffectSettings)F1466).active = flag5;
			((ParameterOverride<bool>)(object)((PostProcessEffectSettings)F1466).enabled).Override(flag5);
			if (flag5)
			{
				((ParameterOverride<AmbientOcclusionMode>)(object)F1466.mode).Override((AmbientOcclusionMode)0);
				((ParameterOverride<float>)(object)F1466.intensity).Override(Mathf.Clamp(F1456.PostFxAoIntensity, 0.05f, 2.5f));
				((ParameterOverride<float>)(object)F1466.radius).Override(0.32f);
			}
			if (!((Behaviour)F1461).enabled)
			{
				((Behaviour)F1461).enabled = true;
			}
			if (flag8 && !F1456.MotionBlurKeepGunCrisp && (Object)(object)val5 != (Object)null && ((Behaviour)val5).enabled && ((Component)val5).gameObject.activeInHierarchy)
			{
				((PostProcessEffectSettings)F1470).active = true;
				((ParameterOverride<bool>)(object)((PostProcessEffectSettings)F1470).enabled).Override(true);
				((ParameterOverride<float>)(object)F1470.shutterAngle).Override(num13 * 0.75f);
				((ParameterOverride<int>)(object)F1470.sampleCount).Override(num15);
				if (!((Behaviour)F1468).enabled)
				{
					((Behaviour)F1468).enabled = true;
				}
			}
			else
			{
				if ((Object)(object)F1468 != (Object)null && ((Behaviour)F1468).enabled)
				{
					((Behaviour)F1468).enabled = false;
				}
				if ((Object)(object)F1475 != (Object)null)
				{
					((Behaviour)F1475).enabled = false;
					F1475 = null;
				}
			}
		}
		else
		{
			M1639();
			if (flag6 && !flag7)
			{
				P_1 = true;
				P_2 = num10;
			}
		}
		if (F1456.MotionBlurEnabled && num9 == 1 && num2 > 0.015f)
		{
			float num16 = Mathf.Max(0.2f, F1482);
			P_1 = true;
			P_2 = num2 * num16;
		}
	}

	public void M1642(bool P_0)
	{
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !F1456.IsActive)
		{
			M1646();
			M1643(false);
			M1639();
			if ((Object)(object)F1458 != (Object)null)
			{
				F1458.M1650();
				if (((Behaviour)F1458).enabled)
				{
					((Behaviour)F1458).enabled = false;
				}
			}
			return;
		}
		Camera instance = MainCamera.instance;
		M1641(instance, out var flag, out var f);
		if ((Object)(object)instance != (Object)null)
		{
			if ((Object)(object)F1458 == (Object)null || (Object)(object)F1459 != (Object)(object)instance)
			{
				if ((Object)(object)F1458 != (Object)null)
				{
					F1458.M1650();
					if ((Object)(object)F1458.F1509 != (Object)null)
					{
						Object.Destroy((Object)(object)F1458.F1509);
					}
					if ((Object)(object)F1458.F1510 != (Object)null)
					{
						Object.Destroy((Object)(object)F1458.F1510);
					}
					if ((Object)(object)F1458.F1511 != (Object)null)
					{
						Object.Destroy((Object)(object)F1458.F1511);
					}
					if ((Object)(object)F1458.F1512 != (Object)null)
					{
						Object.Destroy((Object)(object)F1458.F1512);
					}
					Object.Destroy((Object)(object)F1458);
				}
				F1458 = ((Component)instance).gameObject.GetComponent<T0151>() ?? ((Component)instance).gameObject.AddComponent<T0151>();
				((Object)F1458).hideFlags = (HideFlags)61;
				F1458.F1508 = F1456;
				F1459 = instance;
			}
			F1458.F1516 = flag;
			F1458.F1517 = f;
			bool flag2 = F1456.Is3dFxAllowed && (flag || F1456.ScreenPostFxMode != 0 || F1456.ColorGradingEnabled || F1456.GradingVignette > 0.01f);
			if (!flag2 && (Object)(object)F1458.F1513 != (Object)null)
			{
				F1458.M1650();
			}
			if (((Behaviour)F1458).enabled != flag2)
			{
				((Behaviour)F1458).enabled = flag2;
			}
		}
		if (!WorldState.InSingleplayerWorld)
		{
			if (F1456.PhotoStudioMode)
			{
				F1456.PhotoStudioMode = false;
			}
			M1646();
			M1643(false);
			return;
		}
		if (!P_0 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor))
		{
			if ((int)F1456.PhotoStudioKey != 0 && Input.GetKeyDown(F1456.PhotoStudioKey))
			{
				F1456.PhotoStudioMode = !F1456.PhotoStudioMode;
			}
			if ((int)F1456.PhotoCaptureKey != 0 && Input.GetKeyDown(F1456.PhotoCaptureKey))
			{
				M1647();
			}
		}
		M1645(P_0);
		M1643(ShouldHideHud && !PlayerPauseUI.active && !PlayerDashboardUI.active);
	}

	private void M1643(bool P_0)
	{
		if (P_0)
		{
			if (!F1498)
			{
				if (PlayerLifeUI.container != null)
				{
					F1499 = ((SleekWrapper)PlayerLifeUI.container).IsVisible;
				}
				if (PlayerUI.window != null)
				{
					F1500 = PlayerUI.window.isEnabled;
				}
				F1498 = true;
			}
			if (PlayerLifeUI.container != null)
			{
				((SleekWrapper)PlayerLifeUI.container).IsVisible = false;
			}
			if (PlayerUI.window != null && !PlayerUI.window.showCursor)
			{
				PlayerUI.window.isEnabled = false;
			}
		}
		else if (F1498)
		{
			if (PlayerLifeUI.container != null)
			{
				((SleekWrapper)PlayerLifeUI.container).IsVisible = F1499;
			}
			if (PlayerUI.window != null)
			{
				PlayerUI.window.isEnabled = F1500;
			}
			F1498 = false;
		}
	}

	public void M1644(bool P_0)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (WorldState.InSingleplayerWorld && F1456.IsActive && F1456.PhotoStudioMode && F1483)
		{
			Camera instance = MainCamera.instance;
			if (!((Object)(object)instance == (Object)null))
			{
				((Component)instance).transform.position = F1484;
				((Component)instance).transform.rotation = Quaternion.Euler(F1486, F1485, Mathf.Clamp(F1456.PhotoRoll, -45f, 45f));
				instance.fieldOfView = Mathf.Clamp(F1456.PhotoFov, 20f, 120f);
			}
		}
	}

	private void M1645(bool P_0)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Invalid comparison between Unknown and I4
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		if (!F1456.PhotoStudioMode)
		{
			M1646();
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerLook val = ((localPlayer != null) ? localPlayer.look : null);
		if (!F1483)
		{
			F1483 = true;
			F1503 = ((Component)instance).transform.localPosition;
			F1504 = ((Component)instance).transform.localRotation;
			F1505 = true;
			F1484 = ((Component)instance).transform.position;
			Vector3 eulerAngles = ((Component)instance).transform.eulerAngles;
			F1485 = eulerAngles.y;
			F1486 = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
			if (!F1489)
			{
				F1488 = instance.fieldOfView;
				F1489 = true;
			}
			if ((Object)(object)val != (Object)null && (int)val.perspective == 0)
			{
				F1493 = (EPlayerPerspective)0;
				if (FreecamController.SetPerspective(val, (EPlayerPerspective)1))
				{
					F1494 = true;
				}
			}
			F1501 = "Photo Studio active (WASD+QE move, mouse/RMB look)";
		}
		else if ((Object)(object)val != (Object)null && (int)val.perspective == 0)
		{
			if (!F1494)
			{
				F1493 = (EPlayerPerspective)0;
			}
			if (FreecamController.SetPerspective(val, (EPlayerPerspective)1))
			{
				F1494 = true;
			}
		}
		Player localPlayer2 = Player.LocalPlayer;
		PlayerMovement val2 = ((localPlayer2 != null) ? localPlayer2.movement : null);
		if ((Object)(object)val2 != (Object)null)
		{
			if (!F1492)
			{
				F1506 = val2.pluginSpeedMultiplier;
				F1507 = val2.pluginJumpMultiplier;
				F1492 = true;
			}
			val2.sendPluginSpeedMultiplier(0f);
			val2.sendPluginJumpMultiplier(0f);
		}
		if (F1456.PhotoFreezeTime)
		{
			if (!F1487)
			{
				F1490 = ((Time.timeScale > 0.01f) ? Time.timeScale : 1f);
				F1487 = true;
			}
			Time.timeScale = 0f;
		}
		else if (F1487)
		{
			Time.timeScale = (F1456.IsActive ? Mathf.Clamp(F1456.TimeScale, 0.1f, 4f) : F1490);
			F1487 = false;
		}
		if (!P_0 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor))
		{
			float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			if ((int)Cursor.lockState == 1 || Input.GetMouseButton(1))
			{
				F1485 += Input.GetAxisRaw("Mouse X") * 2.2f;
				F1486 = Mathf.Clamp(F1486 - Input.GetAxisRaw("Mouse Y") * 2.2f, -89f, 89f);
			}
			float num2;
			if (Input.GetKey((KeyCode)304))
			{
				num2 = 24f;
			}
			else
			{
				num2 = (Input.GetKey((KeyCode)306) ? 3.5f : 11f);
			}
			Quaternion val3 = Quaternion.Euler(F1486, F1485, 0f);
			Vector3 val4 = Vector3.zero;
			if (Input.GetKey((KeyCode)119))
			{
				val4 += val3 * Vector3.forward;
			}
			if (Input.GetKey((KeyCode)115))
			{
				val4 -= val3 * Vector3.forward;
			}
			if (Input.GetKey((KeyCode)100))
			{
				val4 += val3 * Vector3.right;
			}
			if (Input.GetKey((KeyCode)97))
			{
				val4 -= val3 * Vector3.right;
			}
			if (Input.GetKey((KeyCode)101) || Input.GetKey((KeyCode)32))
			{
				val4 += Vector3.up;
			}
			if (Input.GetKey((KeyCode)113))
			{
				val4 -= Vector3.up;
			}
			if (val4.sqrMagnitude > 0.001f)
			{
				F1484 += val4.normalized * (num2 * num);
			}
			float axisRaw = Input.GetAxisRaw("Mouse ScrollWheel");
			if (Mathf.Abs(axisRaw) > 0.001f)
			{
				F1456.PhotoFov = Mathf.Clamp(F1456.PhotoFov - axisRaw * 16f, 20f, 120f);
			}
		}
	}

	private void M1646()
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (F1492)
		{
			Player localPlayer = Player.LocalPlayer;
			PlayerMovement val = ((localPlayer != null) ? localPlayer.movement : null);
			if ((Object)(object)val != (Object)null)
			{
				float num = ((F1456.IsActive && !Mathf.Approximately(F1456.SpeedMultiplier, 1f)) ? Mathf.Clamp(F1456.SpeedMultiplier, 0.2f, 12f) : F1506);
				float num2 = ((F1456.IsActive && !Mathf.Approximately(F1456.JumpMultiplier, 1f)) ? Mathf.Clamp(F1456.JumpMultiplier, 0.2f, 10f) : F1507);
				val.sendPluginSpeedMultiplier(num);
				val.sendPluginJumpMultiplier(num2);
			}
			F1492 = false;
		}
		if (F1487)
		{
			Time.timeScale = (F1456.IsActive ? Mathf.Clamp(F1456.TimeScale, 0.1f, 4f) : F1490);
			F1487 = false;
		}
		if (F1494)
		{
			Player localPlayer2 = Player.LocalPlayer;
			PlayerLook val2 = ((localPlayer2 != null) ? localPlayer2.look : null);
			if ((Object)(object)val2 != (Object)null)
			{
				FreecamController.SetPerspective(val2, F1493);
			}
			F1494 = false;
		}
		if (F1505)
		{
			Camera instance = MainCamera.instance;
			if ((Object)(object)instance != (Object)null)
			{
				((Component)instance).transform.localPosition = F1503;
				((Component)instance).transform.localRotation = F1504;
			}
			F1505 = false;
		}
		if (F1489)
		{
			Camera instance2 = MainCamera.instance;
			if ((Object)(object)instance2 != (Object)null)
			{
				instance2.fieldOfView = F1488;
			}
			F1489 = false;
		}
		F1483 = false;
	}

	public void M1647()
	{
		if (!F1491 && !((Object)(object)F1457 == (Object)null))
		{
			F1457.StartCoroutine(M1648());
		}
	}

	private IEnumerator M1648()
	{
		F1491 = true;
		Texture2D val = null;
		try
		{
			yield return null;
			yield return (object)new WaitForEndOfFrame();
			try
			{
				string screenshotsRoot = EmbeddedAssetStore.ScreenshotsRoot;
				if (!Directory.Exists(screenshotsRoot))
				{
					Directory.CreateDirectory(screenshotsRoot);
				}
				string text = "thojyy_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
				string text2 = Path.Combine(screenshotsRoot, text);
				val = new Texture2D(Screen.width, Screen.height, (TextureFormat)3, false);
				val.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
				val.Apply();
				byte[] bytes = ImageConversion.EncodeToPNG(val);
				File.WriteAllBytes(text2, bytes);
				F1502 = text2;
				F1501 = "Saved screenshot: " + text;
			}
			catch (Exception ex)
			{
				F1501 = "Screenshot failed: " + ex.Message;
			}
		}
		finally
		{
			PhotoStudio photoStudio = this;
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
			photoStudio.F1491 = false;
		}
	}

	public void M1649()
	{
		M1646();
		M1643(false);
		M1640();
		if ((Object)(object)F1458 != (Object)null)
		{
			F1458.M1650();
			if ((Object)(object)F1458.F1509 != (Object)null)
			{
				Object.Destroy((Object)(object)F1458.F1509);
			}
			if ((Object)(object)F1458.F1510 != (Object)null)
			{
				Object.Destroy((Object)(object)F1458.F1510);
			}
			if ((Object)(object)F1458.F1511 != (Object)null)
			{
				Object.Destroy((Object)(object)F1458.F1511);
			}
			if ((Object)(object)F1458.F1512 != (Object)null)
			{
				Object.Destroy((Object)(object)F1458.F1512);
			}
			Object.Destroy((Object)(object)F1458);
			F1458 = null;
		}
		F1459 = null;
		F1491 = false;
	}
}
