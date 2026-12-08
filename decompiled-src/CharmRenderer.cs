using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public class CharmRenderer
{
	private sealed class T0206
	{
		public GameObject F2204;

		public Transform F2205;

		public readonly List<Material> F2206 = new List<Material>(6);

		public readonly List<Color> F2207 = new List<Color>(6);

		public Light F2208;

		public float F2209;

		public float F2210;

		public float F2211;

		public float F2212;

		public float F2213;

		public float F2214;

		public bool F2215;
	}

	public static readonly string[] CharmNames = new string[5] { "Cyber Skull", "Imperial Crown", "Neon Hypercube", "Plasma Heart", "Tactical Tag" };

	public static readonly string[] TrailNames = new string[5] { "Starburst", "Plasma Ring", "Dragon Breath", "Cyber Cross", "Electric Arc" };

	private static readonly int[] F2166 = new int[10] { 63, 6, 91, 79, 102, 109, 125, 7, 127, 111 };

	private static CharmRenderer F2167;

	private readonly CheatConfig config;

	private readonly List<T0206> activeEffects = new List<T0206>(16);

	private Transform weaponModel;

	private GameObject F2171;

	private Transform F2172;

	private Transform F2173;

	private Material F2174;

	private Material F2175;

	private Material F2176;

	private Shader F2177;

	private readonly Color[] F2178 = new Color[4096];

	private int F2179 = -1;

	private int F2180 = -1;

	private float F2181;

	private GameObject F2182;

	private Texture2D F2183;

	private Material F2184;

	private Material F2185;

	private Material F2186;

	private int F2187 = -999;

	private int F2188 = -1;

	private float F2189;

	private Vector2 F2190;

	private Vector2 F2191;

	private float F2192;

	private float F2193;

	private bool F2194;

	private float F2195 = -1f;

	private const float F2196 = 3.4f;

	private Vector2 F2197;

	private Vector2 F2198;

	private Transform F2199;

	private Vector3 F2200;

	private Quaternion F2201;

	private bool F2202;

	private Material F2203;

	public CharmRenderer(CheatConfig P_0)
	{
		config = P_0;
		F2167 = this;
	}

	public static void OnPreCull(Player P_0, Camera P_1)
	{
		if (F2167 != null && !((Object)(object)P_0 != (Object)(object)Player.LocalPlayer))
		{
			F2167.M2358(P_0, P_1);
		}
	}

	public static void OnKill(CheatConfig P_0)
	{
		if (P_0 != null && P_0.IsActive && P_0.StatTrakEnabled)
		{
			P_0.StatTrakTotalKills = Mathf.Clamp(P_0.StatTrakTotalKills + 1, 0, 999999);
			if (F2167 != null)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				F2167.F2189 = realtimeSinceStartup + 0.85f;
				F2167.F2181 = realtimeSinceStartup + 0.55f;
			}
		}
	}

	public void M2357()
	{
		F2195 = 0f;
	}

	private void M2358(Player P_0, Camera P_1)
	{
		if (config.Is3dFxAllowed)
		{
			F2191.x -= 285f;
			F2191.y += Random.Range(-175f, 175f);
			F2181 = Time.realtimeSinceStartup + 0.22f;
			if (config.CustomMuzzleFlash)
			{
				DrawCharmOnCamera(P_0, P_1);
			}
		}
	}

	private static bool M2359(bool P_0)
	{
		if (P_0 || GUIUtility.keyboardControl != 0 || PlayerPauseUI.active)
		{
			return false;
		}
		if (PlayerUI.window != null && PlayerUI.window.showCursor)
		{
			return false;
		}
		return true;
	}

	public void Update(bool P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		if (!WorldState.InWorld || !config.Is3dFxAllowed)
		{
			Dispose();
			return;
		}
		if (M2359(P_0) && (int)config.InspectWeaponKey != 0 && Input.GetKeyDown(config.InspectWeaponKey))
		{
			Player localPlayer = Player.LocalPlayer;
			if ((Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.equipment != (Object)null)
			{
				Useable useable = localPlayer.equipment.useable;
				UseableGun val = (UseableGun)(object)((useable is UseableGun) ? useable : null);
				if (val != null && val.isAiming)
				{
					goto IL_0089;
				}
			}
			F2195 = 0f;
		}
		goto IL_0089;
		IL_0089:
		M2363();
		UpdateTransientCharmFx();
		Player localPlayer2 = Player.LocalPlayer;
		Transform val2 = (((Object)(object)localPlayer2 != (Object)null && !config.PhotoStudioMode && ((Object)(object)localPlayer2.look == (Object)null || (int)localPlayer2.look.perspective == 0) && (Object)(object)localPlayer2.equipment != (Object)null && localPlayer2.equipment.HasValidUseable) ? localPlayer2.equipment.firstModel : null);
		if ((Object)(object)val2 == (Object)null || (Object)(object)localPlayer2.life == (Object)null || localPlayer2.life.isDead)
		{
			DestroyAll();
			return;
		}
		if ((Object)(object)val2 != (Object)(object)weaponModel)
		{
			DestroyAll();
			weaponModel = val2;
		}
		if (config.WeaponCharm)
		{
			UpdateCharmAttachment(localPlayer2);
		}
		else
		{
			DestroyCharm();
		}
		if (config.StatTrakEnabled)
		{
			BuildStatTrakDisplay();
		}
		else
		{
			DestroyStatTrakDisplay();
		}
	}

	public void LateUpdate(bool P_0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !config.Is3dFxAllowed)
		{
			F2195 = -1f;
			F2197 = Vector2.zero;
			M2363();
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Transform val = (((Object)(object)localPlayer != (Object)null && !config.PhotoStudioMode && ((Object)(object)localPlayer.look == (Object)null || (int)localPlayer.look.perspective == 0) && (Object)(object)localPlayer.equipment != (Object)null && localPlayer.equipment.HasValidUseable) ? localPlayer.equipment.firstModel : null);
		int num;
		if ((Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.equipment != (Object)null)
		{
			Useable useable = localPlayer.equipment.useable;
			UseableGun val2 = (UseableGun)(object)((useable is UseableGun) ? useable : null);
			if (val2 != null)
			{
				num = (val2.isAiming ? 1 : 0);
				goto IL_00cf;
			}
		}
		num = 0;
		goto IL_00cf;
		IL_00cf:
		bool flag = (byte)num != 0;
		if (((Object)(object)val == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead) | flag)
		{
			F2195 = -1f;
			F2197 = Vector2.zero;
			M2363();
		}
		else
		{
			UpdateCharmTransform(val, P_0);
		}
	}

	private void UpdateCharmTransform(Transform P_0, bool P_1)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp(Time.unscaledDeltaTime, 0.0005f, 0.05f);
		bool flag = M2359(P_1);
		bool flag2 = flag && (int)config.InspectWeaponKey != 0 && Input.GetKey(config.InspectWeaponKey);
		if (F2195 >= 0f)
		{
			if (flag2 && F2195 >= 1.2240001f && F2195 < 1.7f)
			{
				F2195 = Mathf.Lerp(F2195, 1.258f, 1f - Mathf.Exp((0f - num) * 8f));
			}
			else
			{
				F2195 += num;
				if (F2195 >= 3.4f)
				{
					F2195 = -1f;
				}
			}
		}
		float num2 = (flag ? Input.GetAxis("Mouse X") : 0f);
		float num3 = (flag ? Input.GetAxis("Mouse Y") : 0f);
		if (flag2 && config.InspectWeaponSpin)
		{
			F2197.x = Mathf.Clamp(F2197.x + num2 * 4.5f, -72f, 72f);
			F2197.y = Mathf.Clamp(F2197.y + num3 * 3.5f, -44f, 44f);
		}
		else
		{
			F2197 = Vector2.Lerp(F2197, Vector2.zero, 1f - Mathf.Exp((0f - num) * 9.5f));
		}
		Vector2 val = (Vector2)((F2195 >= 0f && config.InspectWeaponSpin) ? new Vector2(Mathf.Clamp(num2 * 3.6f, -15f, 15f), Mathf.Clamp(num3 * 2.6f, -11f, 11f)) : Vector2.zero);
		F2198 = Vector2.Lerp(F2198, val, 1f - Mathf.Exp((0f - num) * 11f));
		if (!(F2195 >= 0f) && !(F2197.sqrMagnitude > 0.15f))
		{
			M2363();
			return;
		}
		M2363();
		F2199 = P_0;
		F2200 = P_0.localPosition;
		F2201 = P_0.localRotation;
		F2202 = true;
		Vector3 val2 = Vector3.zero;
		Vector3 val3 = Vector3.zero;
		if (F2195 >= 0f)
		{
			float num4 = Mathf.Clamp01(F2195 / 3.4f);
			float num5 = FxTextureLibrary.SmoothStepRange(0f, 0.22f, num4);
			Vector3 val4 = new Vector3(-0.072f, 0.048f, -0.042f);
			Vector3 val5 = new Vector3(8f, 28f, -36f);
			float num6 = FxTextureLibrary.SmoothStepRange(0.52f, 0.72f, num4);
			Vector3 val6 = new Vector3(-0.056f, 0.036f, -0.062f);
			Vector3 val7 = new Vector3(11f, -30f, 38f);
			float num7 = ((num4 >= 0.82f) ? FxTextureLibrary.EaseOutCubic((num4 - 0.82f) / 0.18f) : 0f);
			float num8 = num5 * (1f - num7);
			float num9 = FxTextureLibrary.SmoothStepRange(0.18f, 0.26f, num4) * (1f - FxTextureLibrary.SmoothStepRange(0.8f, 0.9f, num4));
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Vector3 val8 = new Vector3(Mathf.Sin(realtimeSinceStartup * 1.75f) * 0.0045f, Mathf.Sin(realtimeSinceStartup * 2.45f) * 0.0065f, 0f) * num9;
			Vector3 val9 = new Vector3(Mathf.Sin(realtimeSinceStartup * 2.05f) * 2.3f, Mathf.Cos(realtimeSinceStartup * 1.55f) * 3.1f, Mathf.Sin(realtimeSinceStartup * 1.85f) * 1.9f) * num9;
			Vector3 val10 = new Vector3(F2198.y, 0f - F2198.x, F2198.x * 0.52f) * num9;
			Vector3 val11 = Vector3.Lerp(val4, val6, num6);
			Vector3 val12 = Vector3.Lerp(val5, val7, num6);
			val2 += val11 * num8 + val8;
			val3 += val12 * num8 + val9 + val10;
		}
		val3 += new Vector3(F2197.y, 0f - F2197.x, F2197.x * 0.35f);
		P_0.localPosition = F2200 + val2;
		P_0.localRotation = F2201 * Quaternion.Euler(val3);
	}

	private void M2363()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (F2202 && (Object)(object)F2199 != (Object)null)
		{
			F2199.localPosition = F2200;
			F2199.localRotation = F2201;
		}
		F2202 = false;
		F2199 = null;
		F2198 = Vector2.zero;
	}

	private void UpdateCharmAttachment(Player P_0)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)weaponModel == (Object)null)
		{
			return;
		}
		EnsureCharmMaterials();
		if ((Object)(object)F2171 == (Object)null || F2179 != config.WeaponCharmStyle)
		{
			DestroyCharm();
			BuildCharmGeometry();
		}
		Color val = UiTheme.M0468(config.WeaponCharmColorIdx);
		if (F2180 != config.WeaponCharmColorIdx)
		{
			F2180 = config.WeaponCharmColorIdx;
			if ((Object)(object)F2175 != (Object)null)
			{
				FxTextureLibrary.SetMaterialColor(F2175, val);
				if (F2175.HasProperty("_EmissionColor"))
				{
					F2175.EnableKeyword("_EMISSION");
					F2175.SetColor("_EmissionColor", val * 1.45f);
				}
			}
		}
		if ((Object)(object)F2172 == (Object)null)
		{
			return;
		}
		float num = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.04f);
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null)
		{
			Vector3 eulerAngles = ((Component)instance).transform.eulerAngles;
			if (!F2194)
			{
				F2192 = eulerAngles.y;
				F2193 = eulerAngles.x;
				F2194 = true;
			}
			float num2 = Mathf.DeltaAngle(F2192, eulerAngles.y) / num;
			float num3 = Mathf.DeltaAngle(F2193, eulerAngles.x) / num;
			F2192 = eulerAngles.y;
			F2193 = eulerAngles.x;
			F2191.y -= num2 * 0.068f;
			F2191.x += num3 * 0.058f;
			object obj;
			if (P_0 == null)
			{
				obj = null;
			}
			else
			{
				PlayerMovement movement = P_0.movement;
				obj = ((movement != null) ? movement.controller : null);
			}
			if ((Object)obj != (Object)null)
			{
				Vector3 velocity = P_0.movement.controller.velocity;
				float num4 = Vector3.Dot(((Component)instance).transform.right, velocity);
				float num5 = Vector3.Dot(((Component)instance).transform.forward, velocity);
				F2191.y -= num4 * 2.2f * num;
				F2191.x -= num5 * 1.4f * num;
			}
		}
		Vector2 val2 = -142f * F2190 - 7.2f * F2191;
		F2191 += val2 * num;
		F2190 += F2191 * num;
		F2190.x = Mathf.Clamp(F2190.x, -42f, 42f);
		F2190.y = Mathf.Clamp(F2190.y, -48f, 48f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num6 = Mathf.Sin(realtimeSinceStartup * 2.1f) * 2.4f;
		float num7 = Mathf.Cos(realtimeSinceStartup * 1.65f) * 1.8f;
		F2172.localRotation = Quaternion.Euler(F2190.x + num6, 0f, F2190.y + num7);
		if ((Object)(object)F2173 != (Object)null && (Object)(object)F2176 != (Object)null)
		{
			bool flag = realtimeSinceStartup < F2181;
			float num8 = 0.65f + 0.25f * Mathf.Sin(realtimeSinceStartup * 4.2f) + (flag ? 0.55f : 0f);
			F2173.localScale = Vector3.one * (0.044f * (flag ? 1.35f : 1f));
			F2173.Rotate(0f, 0f, num * 65f, (Space)1);
			Color val3 = Color.Lerp(val, Color.white, flag ? 0.45f : 0.2f);
			val3.a = Mathf.Clamp01(0.42f * num8);
			FxTextureLibrary.SetMaterialColor(F2176, val3);
		}
	}

	private Shader M2365()
	{
		if ((Object)(object)F2177 == (Object)null)
		{
			F2177 = Shader.Find("Standard");
		}
		return F2177;
	}

	private void EnsureCharmMaterials()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		if ((Object)(object)F2174 != (Object)null && (Object)(object)F2175 != (Object)null && (Object)(object)F2176 != (Object)null)
		{
			return;
		}
		Shader val = M2365();
		if ((Object)(object)F2174 == (Object)null)
		{
			if ((Object)(object)val != (Object)null)
			{
				F2174 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				F2174.color = new Color(0.1f, 0.12f, 0.16f, 1f);
				if (F2174.HasProperty("_Metallic"))
				{
					F2174.SetFloat("_Metallic", 0.85f);
				}
				if (F2174.HasProperty("_Glossiness"))
				{
					F2174.SetFloat("_Glossiness", 0.8f);
				}
			}
			else
			{
				F2174 = FxTextureLibrary.CreateUnlitMaterial(new Color(0.1f, 0.12f, 0.16f, 1f));
			}
		}
		if ((Object)(object)F2175 == (Object)null)
		{
			if ((Object)(object)val != (Object)null)
			{
				F2175 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				if (F2175.HasProperty("_Metallic"))
				{
					F2175.SetFloat("_Metallic", 0.55f);
				}
				if (F2175.HasProperty("_Glossiness"))
				{
					F2175.SetFloat("_Glossiness", 0.88f);
				}
			}
			else
			{
				F2175 = FxTextureLibrary.CreateUnlitMaterial(UiTheme.M0468(config.WeaponCharmColorIdx), 3105);
			}
		}
		if ((Object)(object)F2176 == (Object)null)
		{
			F2176 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, UiTheme.M0468(config.WeaponCharmColorIdx), 3160);
		}
	}

	private void BuildCharmGeometry()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		F2179 = Mathf.Clamp(config.WeaponCharmStyle, 0, CharmNames.Length - 1);
		int layer = ((Component)weaponModel).gameObject.layer;
		F2171 = new GameObject("__thojyy_charm_anchor")
		{
			hideFlags = (HideFlags)61,
			layer = layer
		};
		F2171.transform.SetParent(weaponModel, false);
		F2171.transform.localPosition = new Vector3(-0.042f, 0.025f, 0.09f);
		F2171.transform.localRotation = Quaternion.identity;
		CreateCharmPart("Ring", (PrimitiveType)2, F2174, F2171.transform, Vector3.zero, new Vector3(0.013f, 0.0022f, 0.013f), new Vector3(0f, 0f, 90f), layer);
		GameObject val = new GameObject("Pivot")
		{
			hideFlags = (HideFlags)61,
			layer = layer
		};
		val.transform.SetParent(F2171.transform, false);
		val.transform.localPosition = new Vector3(0f, -0.006f, 0f);
		F2172 = val.transform;
		CreateCharmPart("Clasp", (PrimitiveType)0, F2175, F2172, new Vector3(0f, -0.005f, 0f), new Vector3(0.006f, 0.006f, 0.006f), Vector3.zero, layer);
		CreateCharmPart("Cord", (PrimitiveType)2, F2174, F2172, new Vector3(0f, -0.014f, 0f), new Vector3(0.003f, 0.013f, 0.003f), Vector3.zero, layer);
		Vector3 val2 = new Vector3(0f, -0.042f, 0f);
		switch (F2179)
		{
		case 0:
			CreateCharmPart("Cranium", (PrimitiveType)0, F2174, F2172, val2 + new Vector3(0f, 0.004f, 0f), new Vector3(0.032f, 0.032f, 0.034f), Vector3.zero, layer);
			CreateCharmPart("Jaw", (PrimitiveType)3, F2174, F2172, val2 + new Vector3(0f, -0.011f, -0.005f), new Vector3(0.019f, 0.012f, 0.018f), Vector3.zero, layer);
			CreateCharmPart("VisorBar", (PrimitiveType)3, F2175, F2172, val2 + new Vector3(0f, 0.004f, -0.0145f), new Vector3(0.022f, 0.0055f, 0.005f), Vector3.zero, layer);
			CreateCharmPart("EyeL", (PrimitiveType)0, F2175, F2172, val2 + new Vector3(-0.007f, 0.004f, -0.015f), new Vector3(0.007f, 0.007f, 0.006f), Vector3.zero, layer);
			CreateCharmPart("EyeR", (PrimitiveType)0, F2175, F2172, val2 + new Vector3(0.007f, 0.004f, -0.015f), new Vector3(0.007f, 0.007f, 0.006f), Vector3.zero, layer);
			break;
		case 1:
		{
			CreateCharmPart("BaseBand", (PrimitiveType)2, F2175, F2172, val2 + new Vector3(0f, -0.005f, 0f), new Vector3(0.034f, 0.007f, 0.034f), Vector3.zero, layer);
			for (int i = 0; i < 4; i++)
			{
				float num = (float)i * 90f * ((float)Math.PI / 180f);
				Vector3 val3 = new Vector3(Mathf.Cos(num) * 0.012f, 0.009f, Mathf.Sin(num) * 0.012f);
				CreateCharmPart("Spike" + i, (PrimitiveType)3, F2175, F2172, val2 + val3, new Vector3(0.007f, 0.018f, 0.007f), Vector3.zero, layer);
				CreateCharmPart("Gem" + i, (PrimitiveType)0, F2174, F2172, val2 + new Vector3(Mathf.Cos(num) * 0.014f, 0.019f, Mathf.Sin(num) * 0.014f), new Vector3(0.005f, 0.005f, 0.005f), Vector3.zero, layer);
			}
			CreateCharmPart("CrownCore", (PrimitiveType)0, F2174, F2172, val2 + new Vector3(0f, 0.003f, 0f), new Vector3(0.02f, 0.018f, 0.02f), Vector3.zero, layer);
			break;
		}
		case 2:
			CreateCharmPart("OuterCube", (PrimitiveType)3, F2174, F2172, val2, new Vector3(0.027f, 0.027f, 0.027f), new Vector3(25f, 35f, 15f), layer);
			CreateCharmPart("InnerCore", (PrimitiveType)3, F2175, F2172, val2, new Vector3(0.02f, 0.02f, 0.02f), new Vector3(-15f, 45f, 45f), layer);
			CreateCharmPart("RingX", (PrimitiveType)2, F2175, F2172, val2, new Vector3(0.036f, 0.0018f, 0.036f), new Vector3(35f, 0f, 20f), layer);
			break;
		case 3:
			CreateCharmPart("HeartL", (PrimitiveType)0, F2175, F2172, val2 + new Vector3(-0.007f, 0.005f, 0f), new Vector3(0.019f, 0.019f, 0.015f), Vector3.zero, layer);
			CreateCharmPart("HeartR", (PrimitiveType)0, F2175, F2172, val2 + new Vector3(0.007f, 0.005f, 0f), new Vector3(0.019f, 0.019f, 0.015f), Vector3.zero, layer);
			CreateCharmPart("HeartBot", (PrimitiveType)3, F2175, F2172, val2 + new Vector3(0f, -0.004f, 0f), new Vector3(0.021f, 0.021f, 0.013f), new Vector3(0f, 0f, 45f), layer);
			CreateCharmPart("HeartRim", (PrimitiveType)0, F2174, F2172, val2 + new Vector3(0f, 0.001f, 0f), new Vector3(0.012f, 0.012f, 0.018f), Vector3.zero, layer);
			break;
		default:
			CreateCharmPart("Plate", (PrimitiveType)3, F2174, F2172, val2, new Vector3(0.023f, 0.037f, 0.0042f), new Vector3(0f, 12f, 0f), layer);
			CreateCharmPart("AccentBar", (PrimitiveType)3, F2175, F2172, val2 + new Vector3(0f, 0.006f, -0.0026f), new Vector3(0.016f, 0.006f, 0.0022f), new Vector3(0f, 12f, 0f), layer);
			CreateCharmPart("AccentStrip", (PrimitiveType)3, F2175, F2172, val2 + new Vector3(0f, -0.009f, -0.0026f), new Vector3(0.014f, 0.0025f, 0.002f), new Vector3(0f, 12f, 0f), layer);
			break;
		}
		F2173 = CreateCharmPart("CharmFlare", (PrimitiveType)5, F2176, F2172, val2 + new Vector3(0f, 0f, -0.018f), new Vector3(0.044f, 0.044f, 1f), Vector3.zero, layer);
		FxTextureLibrary.StripColliders(F2171);
	}

	private static Transform CreateCharmPart(string P_0, PrimitiveType P_1, Material P_2, Transform P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, int P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.CreatePrimitive(P_1);
		((Object)val).name = P_0;
		val.layer = P_7;
		((Object)val).hideFlags = (HideFlags)61;
		FxTextureLibrary.StripColliders(val);
		Renderer val2 = default;
		if (val.TryGetComponent<Renderer>(ref val2) && (Object)(object)P_2 != (Object)null)
		{
			val2.sharedMaterial = P_2;
			val2.shadowCastingMode = (ShadowCastingMode)0;
			val2.receiveShadows = false;
			val2.lightProbeUsage = (LightProbeUsage)0;
			val2.reflectionProbeUsage = (ReflectionProbeUsage)0;
		}
		val.transform.SetParent(P_3, false);
		val.transform.localPosition = P_4;
		val.transform.localScale = P_5;
		val.transform.localRotation = Quaternion.Euler(P_6);
		return val.transform;
	}

	private void DestroyCharm()
	{
		if ((Object)(object)F2171 != (Object)null)
		{
			Object.Destroy((Object)(object)F2171);
			F2171 = null;
			F2172 = null;
			F2173 = null;
		}
		F2179 = -1;
	}

	private void BuildStatTrakDisplay()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected Obj, but got Unknown
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected Obj, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)weaponModel == (Object)null)
		{
			return;
		}
		Color val = UiTheme.M0468(config.StatTrakColorIdx);
		if ((Object)(object)F2182 == (Object)null)
		{
			EnsureCharmMaterials();
			int layer = ((Component)weaponModel).gameObject.layer;
			F2182 = new GameObject("__thojyy_stattrak")
			{
				hideFlags = (HideFlags)61,
				layer = layer
			};
			F2182.transform.SetParent(weaponModel, false);
			F2182.transform.localPosition = new Vector3(-0.044f, 0.056f, 0.015f);
			F2182.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
			if ((Object)(object)F2186 == (Object)null)
			{
				F2186 = FxTextureLibrary.CreateUnlitMaterial(new Color(0.04f, 0.045f, 0.06f, 1f), 3102);
			}
			if ((Object)(object)F2185 == (Object)null)
			{
				F2185 = FxTextureLibrary.CreateUnlitMaterial(val, 3120);
			}
			CreateCharmPart("StatCase", (PrimitiveType)3, F2174, F2182.transform, Vector3.zero, new Vector3(0.06f, 0.023f, 0.011f), Vector3.zero, layer);
			CreateCharmPart("StatBezel", (PrimitiveType)3, F2186, F2182.transform, new Vector3(0f, 0f, -0.002f), new Vector3(0.055f, 0.0185f, 0.0085f), Vector3.zero, layer);
			CreateCharmPart("FrameTop", (PrimitiveType)3, F2185, F2182.transform, new Vector3(0f, 0.0088f, -0.006f), new Vector3(0.054f, 0.0014f, 0.0012f), Vector3.zero, layer);
			CreateCharmPart("FrameBot", (PrimitiveType)3, F2185, F2182.transform, new Vector3(0f, -0.0088f, -0.006f), new Vector3(0.054f, 0.0014f, 0.0012f), Vector3.zero, layer);
			CreateCharmPart("FrameL", (PrimitiveType)3, F2185, F2182.transform, new Vector3(-0.0265f, 0f, -0.006f), new Vector3(0.0014f, 0.0185f, 0.0012f), Vector3.zero, layer);
			CreateCharmPart("FrameR", (PrimitiveType)3, F2185, F2182.transform, new Vector3(0.0265f, 0f, -0.006f), new Vector3(0.0014f, 0.0185f, 0.0012f), Vector3.zero, layer);
			if ((Object)(object)F2183 == (Object)null)
			{
				F2183 = new Texture2D(128, 32, (TextureFormat)4, false)
				{
					filterMode = (FilterMode)0,
					wrapMode = (TextureWrapMode)1,
					hideFlags = (HideFlags)61
				};
			}
			if ((Object)(object)F2184 == (Object)null)
			{
				Shader val2 = M2365();
				if ((Object)(object)val2 != (Object)null)
				{
					F2184 = new Material(val2)
					{
						hideFlags = (HideFlags)61,
						mainTexture = (Texture)(object)F2183
					};
					StandardShaderUtils.setModeToOpaque(F2184);
					F2184.color = new Color(0.28f, 0.28f, 0.28f, 1f);
					if (F2184.HasProperty("_Metallic"))
					{
						F2184.SetFloat("_Metallic", 0f);
					}
					if (F2184.HasProperty("_Glossiness"))
					{
						F2184.SetFloat("_Glossiness", 0.15f);
					}
					if (F2184.HasProperty("_SpecularHighlights"))
					{
						F2184.SetFloat("_SpecularHighlights", 0f);
					}
					if (F2184.HasProperty("_GlossyReflections"))
					{
						F2184.SetFloat("_GlossyReflections", 0f);
					}
					F2184.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
					F2184.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
					if (F2184.HasProperty("_EmissionMap"))
					{
						F2184.SetTexture("_EmissionMap", (Texture)(object)F2183);
					}
					if (F2184.HasProperty("_EmissionColor"))
					{
						F2184.SetColor("_EmissionColor", Color.white * 1.15f);
					}
					F2184.globalIlluminationFlags = (MaterialGlobalIlluminationFlags)1;
					F2184.EnableKeyword("_EMISSION");
					StandardShaderUtils.fixupEmission(F2184);
				}
				else
				{
					F2184 = FxTextureLibrary.CreateAlphaMaterial(F2183, Color.white, 3130);
				}
			}
			GameObject val3 = GameObject.CreatePrimitive((PrimitiveType)5);
			((Object)val3).name = "StatScreen";
			val3.layer = layer;
			((Object)val3).hideFlags = (HideFlags)61;
			FxTextureLibrary.StripColliders(val3);
			Renderer val4 = default;
			if (val3.TryGetComponent<Renderer>(ref val4))
			{
				val4.sharedMaterial = F2184;
				val4.shadowCastingMode = (ShadowCastingMode)0;
				val4.receiveShadows = false;
			}
			val3.transform.SetParent(F2182.transform, false);
			val3.transform.localPosition = new Vector3(0f, 0f, -0.0064f);
			val3.transform.localRotation = Quaternion.identity;
			val3.transform.localScale = new Vector3(0.05f, 0.0155f, 1f);
			FxTextureLibrary.StripColliders(F2182);
			F2187 = -999;
		}
		if (F2187 != config.StatTrakTotalKills || F2188 != config.StatTrakColorIdx)
		{
			F2187 = config.StatTrakTotalKills;
			F2188 = config.StatTrakColorIdx;
			RenderStatTrakText(config.StatTrakTotalKills, val);
			if ((Object)(object)F2185 != (Object)null)
			{
				FxTextureLibrary.SetMaterialColor(F2185, val);
				if (F2185.HasProperty("_EmissionColor"))
				{
					F2185.EnableKeyword("_EMISSION");
					F2185.SetColor("_EmissionColor", val * 1.8f);
				}
			}
		}
		if ((Object)(object)F2182 != (Object)null)
		{
			float num = ((Time.realtimeSinceStartup < F2189) ? (1f + 0.09f * Mathf.Sin(Time.realtimeSinceStartup * 28f)) : 1f);
			F2182.transform.localScale = Vector3.one * num;
		}
	}

	private void RenderStatTrakText(int P_0, Color P_1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2183 == (Object)null)
		{
			return;
		}
		Color val = new Color(0.025f, 0.03f, 0.042f, 1f);
		Color val2 = new Color(P_1.r * 0.12f, P_1.g * 0.12f, P_1.b * 0.12f, 1f);
		Color[] f = F2178;
		for (int i = 0; i < 32; i++)
		{
			float num = ((i % 2 == 0) ? 1f : 0.84f);
			Color val3 = new Color(val.r * num, val.g * num, val.b * num, 1f);
			int num2 = i * 128;
			for (int j = 0; j < 128; j++)
			{
				f[num2 + j] = val3;
			}
		}
		string text = Mathf.Clamp(P_0, 0, 999999).ToString("D6");
		bool flag = false;
		for (int k = 0; k < 6; k++)
		{
			int num3 = text[k] - 48;
			if (num3 > 0 || k == 5)
			{
				flag = true;
			}
			int num4 = 7 + k * 19;
			int num5 = 5;
			int num6 = F2166[Mathf.Clamp(num3, 0, 9)];
			Color val4 = (Color)(flag ? Color.Lerp(P_1, Color.white, 0.18f) : new Color(P_1.r * 0.3f, P_1.g * 0.3f, P_1.b * 0.3f, 1f));
			FillPixelRect(f, num4 + 2, num5 + 20, 10, 2, ((num6 & 1) != 0) ? val4 : val2);
			FillPixelRect(f, num4 + 12, num5 + 12, 2, 8, ((num6 & 2) != 0) ? val4 : val2);
			FillPixelRect(f, num4 + 12, num5 + 2, 2, 8, ((num6 & 4) != 0) ? val4 : val2);
			FillPixelRect(f, num4 + 2, num5, 10, 2, ((num6 & 8) != 0) ? val4 : val2);
			FillPixelRect(f, num4, num5 + 2, 2, 8, ((num6 & 0x10) != 0) ? val4 : val2);
			FillPixelRect(f, num4, num5 + 12, 2, 8, ((num6 & 0x20) != 0) ? val4 : val2);
			FillPixelRect(f, num4 + 2, num5 + 10, 10, 2, ((num6 & 0x40) != 0) ? val4 : val2);
		}
		F2183.SetPixels(f);
		F2183.Apply();
	}

	private static void FillPixelRect(Color[] P_0, int P_1, int P_2, int P_3, int P_4, Color P_5)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = P_2; i < P_2 + P_4; i++)
		{
			if (i < 0 || i >= 32)
			{
				continue;
			}
			int num = i * 128;
			for (int j = P_1; j < P_1 + P_3; j++)
			{
				if (j >= 0 && j < 128)
				{
					P_0[num + j] = P_5;
				}
			}
		}
	}

	private void DestroyStatTrakDisplay()
	{
		if ((Object)(object)F2182 != (Object)null)
		{
			Object.Destroy((Object)(object)F2182);
			F2182 = null;
		}
	}

	private void EnsureSparkMaterial()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2203 == (Object)null)
		{
			F2203 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, Color.white, 3175);
		}
	}

	private static void SpawnMuzzleQuad(T0206 P_0, Texture2D P_1, Color P_2, Vector3 P_3, Vector3 P_4, Quaternion P_5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Material val = FxTextureLibrary.CreateAdditiveMaterial(P_1, P_2, 3170);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "MuzzleQuad", P_0.F2205, P_3, P_4, val).transform.localRotation = P_5;
		P_0.F2206.Add(val);
		P_0.F2207.Add(P_2);
	}

	private void DrawCharmOnCamera(Player P_0, Camera P_1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Expected Obj, but got Unknown
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Expected Obj, but got Unknown
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null || activeEffects.Count >= 12)
		{
			return;
		}
		EnsureSparkMaterial();
		Vector3 forward = ((Component)P_1).transform.forward;
		Vector3 position = ((Component)P_1).transform.position + forward * 0.65f + ((Component)P_1).transform.right * 0.16f - ((Component)P_1).transform.up * 0.1f;
		object obj;
		if (P_0 == null)
		{
			obj = null;
		}
		else
		{
			PlayerEquipment equipment = P_0.equipment;
			obj = ((equipment != null) ? equipment.firstModel : null);
		}
		if ((Object)obj != (Object)null && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0)
		{
			Transform val = P_0.equipment.firstModel.Find("Barrel");
			if ((Object)(object)val != (Object)null)
			{
				position = val.position;
				forward = ((Component)P_1).transform.forward;
			}
		}
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Color val2 = UiTheme.M0468(config.MuzzleFlashColorIdx);
		Color val3 = Color.Lerp(val2, Color.white, 0.45f);
		float num = Random.Range(0f, 360f);
		GameObject val4 = new GameObject("__thojyy_muzzle_fx")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val4.transform.position = position;
		val4.transform.rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, 0f, num);
		GameObject val5 = new GameObject("FlashQuads")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val5.transform.SetParent(val4.transform, false);
		int num2 = Mathf.Clamp(config.MuzzleFlashStyle, 0, TrailNames.Length - 1);
		T0206 t = new T0206
		{
			F2204 = val4,
			F2205 = val5.transform,
			F2209 = Time.realtimeSinceStartup,
			F2210 = num2 switch
			{
				4 => 0.11f, 
				2 => 0.14f, 
				_ => 0.095f, 
			},
			F2211 = Time.realtimeSinceStartup + 0.3f,
			F2212 = 1f,
			F2213 = num2 switch
			{
				1 => 260f, 
				4 => 640f, 
				_ => 180f, 
			},
			F2214 = ((num2 == 2) ? 3.4f : 2.6f),
			F2215 = (num2 == 4)
		};
		switch (num2)
		{
		case 0:
		{
			for (int j = 0; j < 3; j++)
			{
				float num4 = (float)j * 60f;
				SpawnMuzzleQuad(t, FxTextureLibrary.MuzzleFlash, val2, new Vector3(0f, 0f, 0.14f), new Vector3(0.24f, 0.36f, 1f), Quaternion.Euler(0f, 0f, num4) * Quaternion.Euler(90f, 0f, 0f));
			}
			SpawnMuzzleQuad(t, FxTextureLibrary.StarGlint, val3, Vector3.zero, new Vector3(0.36f, 0.36f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.FlareSoft, val2 * 0.9f, new Vector3(0f, 0f, 0.04f), new Vector3(0.28f, 0.28f, 1f), Quaternion.identity);
			break;
		}
		case 1:
			SpawnMuzzleQuad(t, FxTextureLibrary.RingShockwave, val2, new Vector3(0f, 0f, 0.08f), new Vector3(0.38f, 0.38f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.RingShockwave, val3, new Vector3(0f, 0f, 0.14f), new Vector3(0.24f, 0.24f, 1f), Quaternion.Euler(0f, 0f, 45f));
			SpawnMuzzleQuad(t, FxTextureLibrary.FlameJet, val2, new Vector3(0f, 0f, 0.05f), new Vector3(0.26f, 0.26f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.StarGlint, val3, Vector3.zero, new Vector3(0.22f, 0.22f, 1f), Quaternion.identity);
			break;
		case 2:
		{
			for (int k = 0; k < 4; k++)
			{
				float num5 = (float)k * 45f;
				SpawnMuzzleQuad(t, FxTextureLibrary.MuzzleFlash, val2, new Vector3(0f, 0f, 0.18f), new Vector3(0.3f, 0.48f, 1f), Quaternion.Euler(0f, 0f, num5) * Quaternion.Euler(90f, 0f, 0f));
			}
			SpawnMuzzleQuad(t, FxTextureLibrary.FlameJet, val3, new Vector3(0f, 0f, 0.06f), new Vector3(0.38f, 0.38f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.RingShockwave, val2 * 0.85f, new Vector3(0f, 0f, 0.1f), new Vector3(0.32f, 0.32f, 1f), Quaternion.identity);
			break;
		}
		case 3:
			SpawnMuzzleQuad(t, FxTextureLibrary.StarGlint, val3, Vector3.zero, new Vector3(0.46f, 0.16f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.StarGlint, val2, Vector3.zero, new Vector3(0.16f, 0.46f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.RingShockwave, val2, new Vector3(0f, 0f, 0.04f), new Vector3(0.3f, 0.3f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.MuzzleFlash, val2, new Vector3(0f, 0f, 0.12f), new Vector3(0.2f, 0.3f, 1f), Quaternion.Euler(90f, 0f, 0f));
			break;
		default:
		{
			for (int i = 0; i < 3; i++)
			{
				float num3 = (float)i * 60f;
				SpawnMuzzleQuad(t, FxTextureLibrary.LightningArc, val3, new Vector3(0f, 0f, 0.15f), new Vector3(0.22f, 0.38f, 1f), Quaternion.Euler(0f, 0f, num3) * Quaternion.Euler(90f, 0f, 0f));
			}
			SpawnMuzzleQuad(t, FxTextureLibrary.StarGlint, Color.white, Vector3.zero, new Vector3(0.3f, 0.3f, 1f), Quaternion.identity);
			SpawnMuzzleQuad(t, FxTextureLibrary.RingShockwave, val2, new Vector3(0f, 0f, 0.05f), new Vector3(0.34f, 0.34f, 1f), Quaternion.identity);
			break;
		}
		}
		GameObject val6 = new GameObject("MuzzleSparks")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val6.transform.SetParent(val4.transform, false);
		val6.transform.localPosition = new Vector3(0f, 0f, 0.05f);
		val6.transform.localRotation = Quaternion.identity;
		ParticleSystem val7 = FxTextureLibrary.AddParticleSystem(val6, F2203, (ParticleSystemSimulationSpace)1, 18);
		MainModule main = val7.main;
		main.duration = 0.25f;
		main.loop = false;
		main.startLifetime = new MinMaxCurve(0.11f, 0.21f);
		main.startSpeed = new MinMaxCurve(3.6f, 8.8f);
		main.startSize = new MinMaxCurve(0.03f, 0.075f);
		main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		main.startColor = MinMaxGradient.op_Implicit(val3);
		main.gravityModifier = MinMaxCurve.op_Implicit(0.45f);
		int num6 = num2 switch
		{
			4 => 10, 
			2 => 12, 
			_ => 7, 
		};
		EmissionModule emission = val7.emission;
		emission.enabled = true;
		emission.rateOverTime = MinMaxCurve.op_Implicit(0f);
		emission.SetBursts(new Burst[1]
		{
			new Burst(0f, (short)num6)
		});
		ShapeModule shape = val7.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)4;
		shape.angle = ((num2 == 2) ? 32f : 22f);
		shape.radius = 0.02f;
		ColorOverLifetimeModule colorOverLifetime = val7.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val8 = new Gradient();
		val8.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(val3, 0f),
			new GradientColorKey(val2, 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val8);
		val7.Play();
		Light val9 = val4.AddComponent<Light>();
		val9.type = (LightType)2;
		val9.color = val2;
		val9.range = ((num2 == 2) ? 8.2f : 6.5f);
		val9.intensity = t.F2214;
		t.F2208 = val9;
		FxTextureLibrary.StripColliders(val4);
		activeEffects.Add(t);
	}

	private void UpdateTransientCharmFx()
	{
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		for (int num = activeEffects.Count - 1; num >= 0; num--)
		{
			T0206 t = activeEffects[num];
			if ((Object)(object)t.F2204 == (Object)null || realtimeSinceStartup >= t.F2211)
			{
				if ((Object)(object)t.F2204 != (Object)null)
				{
					Object.Destroy((Object)(object)t.F2204);
				}
				for (int i = 0; i < t.F2206.Count; i++)
				{
					if ((Object)(object)t.F2206[i] != (Object)null)
					{
						Object.Destroy((Object)(object)t.F2206[i]);
					}
				}
				activeEffects.RemoveAt(num);
			}
			else
			{
				float num2 = realtimeSinceStartup - t.F2209;
				if (num2 >= t.F2210)
				{
					if ((Object)(object)t.F2205 != (Object)null && ((Component)t.F2205).gameObject.activeSelf)
					{
						((Component)t.F2205).gameObject.SetActive(false);
					}
					if ((Object)(object)t.F2208 != (Object)null)
					{
						t.F2208.intensity = 0f;
					}
				}
				else
				{
					float num3 = Mathf.Clamp01(num2 / Mathf.Max(0.02f, t.F2210));
					float num4 = 1f - FxTextureLibrary.EaseOutCubic(num3);
					float num5 = (t.F2215 ? (0.65f + 0.35f * Mathf.Sin(num2 * 140f)) : 1f);
					if ((Object)(object)t.F2205 != (Object)null)
					{
						float num6 = t.F2212 * (0.68f + FxTextureLibrary.EaseOutQuint(num3) * 0.58f);
						t.F2205.localScale = Vector3.one * num6;
						t.F2205.Rotate(0f, 0f, t.F2213 * unscaledDeltaTime, (Space)1);
					}
					if ((Object)(object)t.F2208 != (Object)null)
					{
						t.F2208.intensity = t.F2214 * num4 * num4 * num5;
					}
					for (int j = 0; j < t.F2206.Count; j++)
					{
						Material val = t.F2206[j];
						if (!((Object)(object)val == (Object)null))
						{
							Color val2 = t.F2207[j];
							Color val3 = new Color(val2.r, val2.g, val2.b, num4 * num5);
							FxTextureLibrary.SetMaterialColor(val, val3);
						}
					}
				}
			}
		}
	}

	private void DestroyAll()
	{
		DestroyCharm();
		DestroyStatTrakDisplay();
		M2363();
		weaponModel = null;
	}

	private void Dispose()
	{
		DestroyAll();
		for (int i = 0; i < activeEffects.Count; i++)
		{
			if ((Object)(object)activeEffects[i].F2204 != (Object)null)
			{
				Object.Destroy((Object)(object)activeEffects[i].F2204);
			}
			for (int j = 0; j < activeEffects[i].F2206.Count; j++)
			{
				if ((Object)(object)activeEffects[i].F2206[j] != (Object)null)
				{
					Object.Destroy((Object)(object)activeEffects[i].F2206[j]);
				}
			}
		}
		activeEffects.Clear();
	}

	public void Shutdown()
	{
		Dispose();
		if ((Object)(object)F2174 != (Object)null)
		{
			Object.Destroy((Object)(object)F2174);
			F2174 = null;
		}
		if ((Object)(object)F2175 != (Object)null)
		{
			Object.Destroy((Object)(object)F2175);
			F2175 = null;
		}
		if ((Object)(object)F2176 != (Object)null)
		{
			Object.Destroy((Object)(object)F2176);
			F2176 = null;
		}
		if ((Object)(object)F2184 != (Object)null)
		{
			Object.Destroy((Object)(object)F2184);
			F2184 = null;
		}
		if ((Object)(object)F2185 != (Object)null)
		{
			Object.Destroy((Object)(object)F2185);
			F2185 = null;
		}
		if ((Object)(object)F2186 != (Object)null)
		{
			Object.Destroy((Object)(object)F2186);
			F2186 = null;
		}
		if ((Object)(object)F2183 != (Object)null)
		{
			Object.Destroy((Object)(object)F2183);
			F2183 = null;
		}
		if ((Object)(object)F2203 != (Object)null)
		{
			Object.Destroy((Object)(object)F2203);
			F2203 = null;
		}
		if (F2167 == this)
		{
			F2167 = null;
		}
	}
}
