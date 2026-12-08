using System;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class FreecamController
{
	private readonly CheatConfig config;

	private Light F2037;

	private float F2038 = -1f;

	private float F2039 = -1f;

	private bool F2040;

	private float F2041;

	private bool F2042;

	private bool F2043;

	private float F2044;

	private float F2045;

	private float F2046;

	private float F2047;

	private float F2048;

	private Transform F2049;

	private Quaternion F2050 = Quaternion.identity;

	private bool F2051;

	private bool F2052;

	private bool F2053;

	private bool F2054;

	public string F2055 = "";

	private bool F2056;

	private bool F2057;

	private Vector3 F2058;

	private Vector3 F2059 = new Vector3(0f, 2.2f, -4.5f);

	private float F2060;

	private float F2061;

	private float F2062;

	private float F2063 = 15f;

	private float F2064 = 5.5f;

	private float F2065 = 1.35f;

	private float F2066;

	private float F2067;

	private Vector3 F2068;

	private float F2069;

	private float F2070;

	private Quaternion F2071 = Quaternion.identity;

	private bool F2072;

	private bool F2073;

	private bool F2074;

	private int F2075 = -1;

	private float F2076 = 1f;

	private float F2077 = 1f;

	private static int F2078 = 0;

	private bool F2079;

	private bool F2080;

	private float F2081;

	private float F2082;

	private float F2083;

	private float F2084;

	private bool F2085;

	private bool F2086;

	private bool F2087;

	private bool F2088;

	private bool F2089;

	private bool F2090;

	private float F2091;

	private float F2092;

	private bool F2093;

	private static readonly MethodInfo setActivePerspectiveMethod = typeof(PlayerLook).GetMethod("setActivePerspective", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo perspectiveField = typeof(PlayerLook).GetField("_perspective", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo viewmodelCameraTransformField = typeof(PlayerAnimator).GetField("viewmodelCameraTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo scopeAlphaField = typeof(PlayerLook).GetField("scopeAlpha", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo mainCameraZoomField = typeof(PlayerLook).GetField("mainCameraZoomFactor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2099 = typeof(PlayerLook).GetField("_yaw", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2100 = typeof(PlayerLook).GetField("_pitch", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2101 = typeof(PlayerAnimator).GetField("firstRenderer_0", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2102 = typeof(PlayerAnimator).GetField("thirdRenderer_0", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2103 = typeof(PlayerAnimator).GetField("thirdRenderer_1", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly MethodInfo F2104 = typeof(PlayerAnimator).GetMethod("UpdateLocalPlayerModelVisibility", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2105 = typeof(PlayerMovement).GetField("_horizontal", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2106 = typeof(PlayerMovement).GetField("_vertical", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2107 = typeof(PlayerMovement).GetField("input_x", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2108 = typeof(PlayerMovement).GetField("input_y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2109 = typeof(PlayerMovement).GetField("_jump", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2110 = typeof(PlayerStance).GetField("_localWantsToCrouch", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2111 = typeof(PlayerStance).GetField("_localWantsToProne", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2112 = typeof(PlayerStance).GetField("_localWantsToSprint", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2113 = typeof(PlayerAnimator).GetField("inputWantsToLeanLeft", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2114 = typeof(PlayerAnimator).GetField("inputWantsToLeanRight", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2115 = typeof(PlayerEquipment).GetField("localWantsToAim", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2116 = typeof(PlayerEquipment).GetField("localWasPrimaryHeldLastFrame", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2117 = typeof(PlayerEquipment).GetField("localWasPrimaryPressedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2118 = typeof(PlayerEquipment).GetField("localWasPrimaryReleasedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2119 = typeof(PlayerEquipment).GetField("localWasSecondaryHeldLastFrame", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2120 = typeof(PlayerEquipment).GetField("localWasSecondaryPressedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2121 = typeof(PlayerEquipment).GetField("localWasSecondaryReleasedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2122 = typeof(PlayerLook).GetField("thirdPersonEyeHeight", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo recentIshPositionField = typeof(MainCamera).GetField("recentIshPosition", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2124 = typeof(SleekScopeOverlay).GetField("scopeOverlay", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2125 = typeof(SleekScopeOverlay).GetField("scopeLeftOverlay", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2126 = typeof(SleekScopeOverlay).GetField("scopeRightOverlay", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2127 = typeof(SleekScopeOverlay).GetField("scopeUpOverlay", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2128 = typeof(SleekScopeOverlay).GetField("scopeDownOverlay", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2129 = typeof(PlayerUI).GetField("painAlpha", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2130 = typeof(PlayerUI).GetField("stunAlpha", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2131 = typeof(PlayerUI).GetField("hallucinationTimer", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2132 = typeof(PlayerUI).GetField("_isBlindfolded", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2133 = typeof(PlayerUI).GetField("colorOverlayImage", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly MethodInfo F2134 = typeof(PlayerUI).GetMethod("UpdateWindowEnabled", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2135 = typeof(LevelLighting).GetField("puddles", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F2136 = typeof(UnturnedPostProcess).GetField("baseProfile", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2137 = typeof(UnturnedPostProcess).GetField("viewmodelProfile", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2138 = typeof(UnturnedPostProcess).GetField("scopeProfile", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly Func<PlayerLook, float> getScopeAlpha = ReflectionHelpers.CreateFieldGetter<PlayerLook, float>(typeof(PlayerLook).GetField("scopeAlpha", BindingFlags.Instance | BindingFlags.NonPublic));

	private static readonly Func<PlayerLook, float> getMainCameraZoom = ReflectionHelpers.CreateFieldGetter<PlayerLook, float>(typeof(PlayerLook).GetField("mainCameraZoomFactor", BindingFlags.Instance | BindingFlags.NonPublic));

	private static readonly Func<SleekScopeOverlay, ISleekImage> F2141 = ReflectionHelpers.CreateFieldGetter<SleekScopeOverlay, ISleekImage>(F2124);

	private static readonly Func<SleekScopeOverlay, ISleekImage> F2142 = ReflectionHelpers.CreateFieldGetter<SleekScopeOverlay, ISleekImage>(F2125);

	private static readonly Func<SleekScopeOverlay, ISleekImage> F2143 = ReflectionHelpers.CreateFieldGetter<SleekScopeOverlay, ISleekImage>(F2126);

	private static readonly Func<SleekScopeOverlay, ISleekImage> F2144 = ReflectionHelpers.CreateFieldGetter<SleekScopeOverlay, ISleekImage>(F2127);

	private static readonly Func<SleekScopeOverlay, ISleekImage> F2145 = ReflectionHelpers.CreateFieldGetter<SleekScopeOverlay, ISleekImage>(F2128);

	private static readonly Func<float> F2146 = ReflectionHelpers.CreateStaticFieldGetter<float>(F2129);

	private static readonly Action<float> F2147 = ReflectionHelpers.CreateStaticFieldSetter<float>(F2129);

	private static readonly Func<float> F2148 = ReflectionHelpers.CreateStaticFieldGetter<float>(F2130);

	private static readonly Action<float> F2149 = ReflectionHelpers.CreateStaticFieldSetter<float>(F2130);

	private static readonly Action<float> F2150 = ReflectionHelpers.CreateStaticFieldSetter<float>(F2131);

	private static readonly Action<bool> F2151 = ReflectionHelpers.CreateStaticFieldSetter<bool>(F2132);

	private static readonly Func<ISleekImage> F2152 = ReflectionHelpers.CreateStaticFieldGetter<ISleekImage>(F2133);

	private static readonly Action F2153 = ReflectionHelpers.CreateStaticMethodInvoker(F2134);

	private static readonly Func<Rain> F2154 = ReflectionHelpers.CreateStaticFieldGetter<Rain>(F2135);

	private static readonly Func<UnturnedPostProcess, object> F2155 = ReflectionHelpers.CreateFieldGetter<UnturnedPostProcess, object>(F2136);

	private static readonly Func<UnturnedPostProcess, object> F2156 = ReflectionHelpers.CreateFieldGetter<UnturnedPostProcess, object>(F2137);

	private static readonly Func<UnturnedPostProcess, object> F2157 = ReflectionHelpers.CreateFieldGetter<UnturnedPostProcess, object>(F2138);

	private static bool F2158;

	private static Func<object, Bloom> F2159;

	private static Func<object, Vignette> F2160;

	private static Func<object, ColorGrading> F2161;

	private static Func<object, DepthOfField> F2162;

	private static Func<object, Grain> F2163;

	public bool IsFreeLookActive => F2080;

	public bool IsFreecamActive => F2056;

	public float FreecamDistance
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			Player localPlayer = Player.LocalPlayer;
			if (!F2056 || (Object)(object)localPlayer == (Object)null)
			{
				return 0f;
			}
			return Vector3.Distance(F2058, ((Component)localPlayer).transform.position);
		}
	}

	public FreecamController(CheatConfig P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
	}

	private void RestoreFreecamRotation()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (F2051)
		{
			if ((Object)(object)F2049 != (Object)null)
			{
				F2049.localRotation = F2050;
			}
			F2051 = false;
			F2049 = null;
		}
	}

	private static bool M2309(Player P_0, bool P_1)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0.look == (Object)null || P_0.look.IsControllingFreecam)
		{
			return false;
		}
		PlayerLook look = P_0.look;
		float num = ((getScopeAlpha != null) ? getScopeAlpha(look) : 0f);
		float num2 = ((getMainCameraZoom != null) ? getMainCameraZoom(look) : 0f);
		if (look.isScopeActive || num > 0.001f || num2 > 0.001f)
		{
			return true;
		}
		Useable val = (((Object)(object)P_0.equipment != (Object)null) ? P_0.equipment.useable : null);
		if (val is UseableOptic)
		{
			return true;
		}
		UseableGun val2 = (UseableGun)(object)((val is UseableGun) ? val : null);
		if (val2 != null)
		{
			if (val2.isAiming)
			{
				return true;
			}
			if (!P_1 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor) && Input.GetMouseButton(1))
			{
				return true;
			}
		}
		return false;
	}

	private static bool M2310(Player P_0, bool P_1)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0.look == (Object)null)
		{
			return false;
		}
		if (P_0.look.IsControllingFreecam)
		{
			return true;
		}
		return M2309(P_0, P_1);
	}

	public void ApplyFeatureToggles(bool P_0 = false, bool P_1 = false)
	{
		RestoreFreecamRotation();
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || !config.Is3dFxAllowed || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead)
		{
			M2344(localPlayer);
			M2341(localPlayer);
			M2349();
			M2354();
			M2336(localPlayer);
			if ((Object)(object)F2037 != (Object)null && ((Behaviour)F2037).enabled)
			{
				((Behaviour)F2037).enabled = false;
			}
			if (F2053)
			{
				Camera instance = MainCamera.instance;
				if ((Object)(object)instance != (Object)null && !M2310(localPlayer, P_0))
				{
					instance.fieldOfView = Mathf.Clamp(OptionsSettings.DesiredVerticalFieldOfView, 50f, 105f);
				}
				F2053 = false;
			}
			if (F2052 && !config.IsActive && !PlayerPauseUI.active)
			{
				Time.timeScale = 1f;
				F2052 = false;
			}
			if (F2040)
			{
				OptionsSettings.cameraShakeIntensity = F2038;
				OptionsSettings.damageFlinchIntensity = F2039;
				F2040 = false;
			}
			if (!config.IsActive)
			{
				M2317();
			}
			M2322();
		}
		else
		{
			ApplyNightvision(localPlayer);
			if (WorldState.InSingleplayerWorld)
			{
				M2319();
			}
			else if (F2052 && !PlayerPauseUI.active)
			{
				Time.timeScale = 1f;
				F2052 = false;
			}
			ApplyNoCameraShake();
			M2316(localPlayer, P_0);
			ApplyViewmodelOffsets();
			if (config.FreecamEnabled && !config.PhotoStudioMode)
			{
				M2344(localPlayer);
				M2334(localPlayer, P_0);
			}
			else if (P_1)
			{
				M2344(localPlayer);
				M2341(localPlayer);
				M2336(localPlayer);
			}
			else
			{
				M2336(localPlayer);
				M2339(localPlayer, P_0);
				M2342(localPlayer, P_0);
			}
		}
	}

	public static float GetAspectRatio(CheatConfig P_0)
	{
		if (P_0 == null)
		{
			return (float)Screen.width / Mathf.Max(1f, (float)Screen.height);
		}
		return P_0.AspectRatioMode switch
		{
			0 => (float)Screen.width / Mathf.Max(1f, (float)Screen.height), 
			1 => 1.3333334f, 
			2 => 1.25f, 
			3 => 1.6f, 
			4 => 1.7777778f, 
			5 => 2.3333333f, 
			_ => Mathf.Clamp(P_0.AspectRatioValue, 0.8f, 3.5f), 
		};
	}

	private void ApplyAspectRatio(Camera P_0, Player P_1, bool P_2 = false)
	{
		if (!P_2 && config.Is3dFxAllowed && config.AspectRatioEnabled)
		{
			float aspectRatio = GetAspectRatio(config);
			if (aspectRatio > 0.4f)
			{
				if ((Object)(object)P_0 != (Object)null)
				{
					P_0.aspect = aspectRatio;
				}
				if ((Object)(object)((P_1 == null) ? null : P_1.animator?.viewmodelCamera) != (Object)null)
				{
					P_1.animator.viewmodelCamera.aspect = aspectRatio;
				}
				F2054 = true;
			}
		}
		else if (F2054)
		{
			if ((Object)(object)P_0 != (Object)null)
			{
				P_0.ResetAspect();
			}
			if ((Object)(object)((P_1 == null) ? null : P_1.animator?.viewmodelCamera) != (Object)null)
			{
				P_1.animator.viewmodelCamera.ResetAspect();
			}
			F2054 = false;
		}
	}

	public void Update(bool P_0 = false, bool P_1 = false)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		long num = PerformanceStats.Timestamp();
		try
		{
			RestoreFreecamRotation();
			Camera instance = MainCamera.instance;
			Player localPlayer = Player.LocalPlayer;
			ApplyAspectRatio(instance, localPlayer);
			bool flag = M2310(localPlayer, P_0);
			if (config.Is3dFxAllowed && config.FreecamEnabled && !config.PhotoStudioMode && F2056 && (Object)(object)instance != (Object)null && (Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.life != (Object)null && !localPlayer.life.isDead)
			{
				M2335(localPlayer, instance);
				M2347(localPlayer);
				return;
			}
			if (!P_1 && config.Is3dFxAllowed && !config.PhotoStudioMode && (Object)(object)instance != (Object)null && (Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.life != (Object)null && !localPlayer.life.isDead)
			{
				M2340(localPlayer, instance, P_0);
				M2343(localPlayer, instance);
			}
			M2347(localPlayer);
			if ((Object)(object)instance != (Object)null && !config.PhotoStudioMode)
			{
				bool flag2 = !P_0 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor);
				if (((config.Is3dFxAllowed && config.ZoomEnabled && (int)config.ZoomKey > 0) & flag2) && Input.GetKey(config.ZoomKey))
				{
					bool? flag3;
					if (localPlayer == null)
					{
						flag3 = null;
					}
					else
					{
						PlayerLook look = localPlayer.look;
						flag3 = ((look != null) ? new bool?(look.isScopeActive) : ((bool?)null));
					}
					bool? flag4 = flag3;
					if (flag4 != true)
					{
						F2053 = true;
						instance.fieldOfView = Mathf.Clamp(config.ZoomFov, 8f, 75f);
						goto IL_0264;
					}
				}
				if (config.Is3dFxAllowed && config.CustomFovEnabled && !flag)
				{
					F2053 = true;
					instance.fieldOfView = Mathf.Clamp(config.CustomFov, 50f, 110f);
				}
				else if (F2053)
				{
					if (!flag)
					{
						instance.fieldOfView = Mathf.Clamp(OptionsSettings.DesiredVerticalFieldOfView, 50f, 105f);
					}
					F2053 = false;
				}
			}
			goto IL_0264;
			IL_0264:
			if (config.Is3dFxAllowed && config.ViewmodelOverride && (Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.animator != (Object)null && Mathf.Abs(config.ViewmodelRoll) > 0.05f && !flag)
			{
				object obj = viewmodelCameraTransformField?.GetValue(localPlayer.animator);
				Transform val = (Transform)((obj is Transform) ? obj : null);
				if (val != null && (Object)(object)val != (Object)null)
				{
					F2049 = val;
					F2050 = val.localRotation;
					F2051 = true;
					val.localRotation = F2050 * Quaternion.Euler(0f, 0f, config.ViewmodelRoll);
				}
			}
		}
		finally
		{
			PerformanceStats.AddVisualsTime(num);
		}
	}

	public void RestoreAll()
	{
		RestoreFreecamRotation();
		ApplyAspectRatio(MainCamera.instance, Player.LocalPlayer, true);
		M2344(Player.LocalPlayer);
		M2341(Player.LocalPlayer);
		M2349();
		M2354();
		M2336(Player.LocalPlayer);
		if ((Object)(object)F2037 != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)F2037).gameObject);
			F2037 = null;
		}
		if (F2053)
		{
			Camera instance = MainCamera.instance;
			if ((Object)(object)instance != (Object)null)
			{
				instance.fieldOfView = Mathf.Clamp(OptionsSettings.DesiredVerticalFieldOfView, 50f, 105f);
			}
			F2053 = false;
		}
		if (F2052 && !PlayerPauseUI.active)
		{
			Time.timeScale = 1f;
		}
		F2052 = false;
		if (F2040)
		{
			OptionsSettings.cameraShakeIntensity = F2038;
			OptionsSettings.damageFlinchIntensity = F2039;
			F2040 = false;
		}
		M2317();
		M2322();
	}

	private void M2316(Player P_0, bool P_1)
	{
		if (config.AdsSensitivityEnabled && !P_1 && !PlayerPauseUI.active && M2309(P_0, P_1))
		{
			if (!F2042)
			{
				F2041 = ControlsSettings.mouseAimSensitivity;
				F2042 = true;
			}
			float num = Mathf.Clamp(config.AdsSensitivityMultiplier, 0.2f, 2.5f);
			ControlsSettings.mouseAimSensitivity = Mathf.Max(0.01f, F2041 * num);
		}
		else
		{
			M2317();
		}
	}

	private void M2317()
	{
		if (F2042)
		{
			ControlsSettings.mouseAimSensitivity = F2041;
			F2042 = false;
		}
	}

	private void ApplyNightvision(Player P_0)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (!config.Nightvision)
		{
			if ((Object)(object)F2037 != (Object)null && ((Behaviour)F2037).enabled)
			{
				((Behaviour)F2037).enabled = false;
			}
			return;
		}
		if ((Object)(object)F2037 == (Object)null)
		{
			GameObject val = new GameObject("thojyy_nvlight");
			Object.DontDestroyOnLoad((Object)(object)val);
			F2037 = val.AddComponent<Light>();
			F2037.type = (LightType)2;
			F2037.shadows = (LightShadows)0;
		}
		((Behaviour)F2037).enabled = true;
		Camera instance = MainCamera.instance;
		((Component)F2037).transform.position = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : ((Component)P_0).transform.position) + Vector3.up * 0.6f;
		F2037.range = config.NightvisionRange;
		F2037.intensity = config.NightvisionIntensity;
		Light f = F2037;
		f.color = config.NightvisionStyle switch
		{
			1 => new Color(0.45f, 1f, 0.55f), 
			2 => new Color(1f, 0.88f, 0.7f), 
			_ => new Color(0.95f, 0.97f, 1f), 
		};
	}

	private void M2319()
	{
		if ((config.PhotoStudioMode && config.PhotoFreezeTime) || PlayerPauseUI.active)
		{
			return;
		}
		float num = Mathf.Clamp(config.TimeScale, 0.1f, 4f);
		if (!Mathf.Approximately(num, 1f))
		{
			if (!Mathf.Approximately(Time.timeScale, num))
			{
				Time.timeScale = num;
			}
			F2052 = true;
		}
		else if (F2052)
		{
			Time.timeScale = 1f;
			F2052 = false;
		}
	}

	private void ApplyNoCameraShake()
	{
		if (config.NoCameraShake)
		{
			if (!F2040)
			{
				F2038 = OptionsSettings.cameraShakeIntensity;
				F2039 = OptionsSettings.damageFlinchIntensity;
				F2040 = true;
			}
			OptionsSettings.cameraShakeIntensity = 0f;
			OptionsSettings.damageFlinchIntensity = 0f;
		}
		else if (F2040)
		{
			OptionsSettings.cameraShakeIntensity = F2038;
			OptionsSettings.damageFlinchIntensity = F2039;
			F2040 = false;
		}
	}

	private void ApplyViewmodelOffsets()
	{
		ViewmodelPreferenceData val = Provider.preferenceData?.Viewmodel;
		if (val == null)
		{
			return;
		}
		if (config.Is3dFxAllowed && config.ViewmodelOverride)
		{
			if (!F2043)
			{
				F2044 = val.Offset_Horizontal;
				F2045 = val.Offset_Vertical;
				F2046 = val.Offset_Depth;
				F2047 = val.Field_Of_View_Hip;
				F2048 = val.Field_Of_View_Aim;
				F2043 = true;
			}
			val.Offset_Horizontal = Mathf.Clamp(config.ViewmodelX, -0.45f, 0.45f);
			val.Offset_Vertical = Mathf.Clamp(config.ViewmodelY, -0.45f, 0.45f);
			val.Offset_Depth = Mathf.Clamp(config.ViewmodelZ, -0.45f, 0.55f);
			val.Field_Of_View_Hip = Mathf.Clamp(config.ViewmodelFov, 35f, 100f);
		}
		else
		{
			M2322();
		}
	}

	private void M2322()
	{
		RestoreFreecamRotation();
		if (F2043)
		{
			F2043 = false;
			ViewmodelPreferenceData val = Provider.preferenceData?.Viewmodel;
			if (val != null)
			{
				val.Offset_Horizontal = F2044;
				val.Offset_Vertical = F2045;
				val.Offset_Depth = F2046;
				val.Field_Of_View_Hip = F2047;
				val.Field_Of_View_Aim = F2048;
			}
		}
	}

	public void ResetViewmodelOffsets()
	{
		config.ViewmodelX = 0f;
		config.ViewmodelY = 0f;
		config.ViewmodelZ = 0f;
		config.ViewmodelRoll = 0f;
		config.ViewmodelFov = 60f;
	}

	public static bool SetPerspective(PlayerLook P_0, EPlayerPerspective P_1)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		if (P_0.perspective == P_1)
		{
			return true;
		}
		try
		{
			if (setActivePerspectiveMethod != null)
			{
				setActivePerspectiveMethod.Invoke(P_0, new object[1] { P_1 });
				if ((int)P_1 == 0 && (Object)(object)MainCamera.instance != (Object)null)
				{
					Player player = ((PlayerCaller)P_0).player;
					if ((Object)(object)((player != null) ? player.first : null) != (Object)null)
					{
						((Component)MainCamera.instance).transform.localRotation = Quaternion.Euler(P_0.pitch - 90f, 0f, 0f);
					}
				}
				return true;
			}
			if (perspectiveField != null)
			{
				perspectiveField.SetValue(P_0, P_1);
				PerspectiveUpdated onPerspectiveUpdated = P_0.onPerspectiveUpdated;
				if (onPerspectiveUpdated != null)
				{
					onPerspectiveUpdated.Invoke(P_1);
				}
				if ((int)P_1 == 0 && (Object)(object)MainCamera.instance != (Object)null)
				{
					Player player2 = ((PlayerCaller)P_0).player;
					if ((Object)(object)((player2 != null) ? player2.first : null) != (Object)null)
					{
						((Component)MainCamera.instance).transform.localRotation = Quaternion.Euler(P_0.pitch - 90f, 0f, 0f);
					}
				}
				return true;
			}
		}
		catch
		{
			if (perspectiveField != null)
			{
				try
				{
					perspectiveField.SetValue(P_0, P_1);
					PerspectiveUpdated onPerspectiveUpdated2 = P_0.onPerspectiveUpdated;
					if (onPerspectiveUpdated2 != null)
					{
						onPerspectiveUpdated2.Invoke(P_1);
					}
					return true;
				}
				catch
				{
				}
			}
		}
		return false;
	}

	public void TogglePerspective()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		Player localPlayer = Player.LocalPlayer;
		PlayerLook val = ((localPlayer != null) ? localPlayer.look : null);
		if (!((Object)(object)val == (Object)null))
		{
			EPlayerPerspective val2 = (EPlayerPerspective)((int)val.perspective == 0);
			if (SetPerspective(val, val2))
			{
				F2055 = (((int)val2 == 1) ? "Switched to Third-Person camera" : "Switched to First-Person camera");
			}
			else
			{
				F2055 = "Perspective toggle unavailable right now";
			}
		}
	}

	public void ToggleTimeScale()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2055 = "Singleplayer only";
		}
		else
		{
			config.TimeScale = (Mathf.Approximately(config.TimeScale, 1f) ? 0.3f : 1f);
		}
	}

	public void UnlockFreecam()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2055 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerLook val = ((localPlayer != null) ? localPlayer.look : null);
		if (!((Object)(object)val == (Object)null))
		{
			val.sendFreecamAllowed(true);
			val.sendWorkzoneAllowed(true);
			val.sendSpecStatsAllowed(true);
			F2055 = "Unlocked: Shift+F1 Freecam  |  Shift+F2 Workzone  |  Shift+F3 SpecStats";
		}
	}

	public void TeleportToFreecam()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (WorldState.IsExternalMultiplayer || !WorldState.InSingleplayerWorld)
		{
			F2055 = "Singleplayer only (server blocks teleport in MP)";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || !F2056)
		{
			F2055 = "Enable Freecam first";
			return;
		}
		localPlayer.teleportToLocationUnsafe(F2068, F2066);
		F2069 = F2066;
		F2071 = Quaternion.Euler(0f, F2069, 0f);
		F2059 = new Vector3(0f, 1.8f, -3.5f);
		F2055 = $"Teleported to Freecam ({F2068.x:0.#}, {F2068.y:0.#}, {F2068.z:0.#})";
	}

	public void ApplyFreecamMovementFreeze(bool P_0 = false)
	{
		if (F2056 && config.Is3dFxAllowed && config.FreecamEnabled && !config.PhotoStudioMode && config.FreecamFreezeMovement)
		{
			Player localPlayer = Player.LocalPlayer;
			if (!((Object)(object)localPlayer == (Object)null) && !((Object)(object)localPlayer.life == (Object)null) && !localPlayer.life.isDead)
			{
				M2330(localPlayer, true);
			}
		}
	}

	private void M2330(Player P_0, bool P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		try
		{
			if ((Object)(object)P_0.movement != (Object)null)
			{
				F2105?.SetValue(P_0.movement, (byte)1);
				F2106?.SetValue(P_0.movement, (byte)1);
				F2109?.SetValue(P_0.movement, false);
				F2107?.SetValue(P_0.movement, 0);
				F2108?.SetValue(P_0.movement, 0);
			}
			if ((Object)(object)P_0.stance != (Object)null)
			{
				F2110?.SetValue(P_0.stance, F2073);
				F2111?.SetValue(P_0.stance, F2074);
				F2112?.SetValue(P_0.stance, false);
			}
			if ((Object)(object)P_0.animator != (Object)null)
			{
				F2113?.SetValue(P_0.animator, false);
				F2114?.SetValue(P_0.animator, false);
			}
			if (P_1 && (Object)(object)P_0.equipment != (Object)null)
			{
				F2115?.SetValue(P_0.equipment, false);
				F2116?.SetValue(P_0.equipment, false);
				F2117?.SetValue(P_0.equipment, false);
				F2118?.SetValue(P_0.equipment, false);
				F2119?.SetValue(P_0.equipment, false);
				F2120?.SetValue(P_0.equipment, false);
				F2121?.SetValue(P_0.equipment, false);
			}
		}
		catch
		{
		}
	}

	internal static void M2331(out float P_0, out float P_1)
	{
		if (F2078 != 2)
		{
			try
			{
				P_0 = Input.GetAxis("mouse_x");
				P_1 = Input.GetAxis("mouse_y");
				F2078 = 1;
				return;
			}
			catch
			{
				F2078 = 2;
			}
		}
		try
		{
			P_0 = Input.GetAxis("Mouse X");
			P_1 = Input.GetAxis("Mouse Y");
		}
		catch
		{
			P_0 = 0f;
			P_1 = 0f;
		}
	}

	internal static float M2332(float P_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		float num = Mathf.Max(0.05f, ControlsSettings.mouseAimSensitivity);
		float num2 = Mathf.Clamp(OptionsSettings.DesiredVerticalFieldOfView, 40f, 110f);
		float num3 = 1f;
		ESensitivityScalingMode sensitivityScalingMode = ControlsSettings.sensitivityScalingMode;
		if ((int)sensitivityScalingMode != 0)
		{
			if (sensitivityScalingMode - 1 <= 1 && num2 > 1f)
			{
				num3 = P_0 / num2;
			}
		}
		else
		{
			float num4 = (float)Math.PI / 180f * P_0 * 0.5f;
			float num5 = (float)Math.PI / 180f * num2 * 0.5f;
			float projectionRatioCoefficient = ControlsSettings.projectionRatioCoefficient;
			float num6 = Mathf.Atan(projectionRatioCoefficient * Mathf.Tan(num5));
			if (Mathf.Abs(num6) > 0.0001f)
			{
				num3 = Mathf.Atan(projectionRatioCoefficient * Mathf.Tan(num4)) / num6;
			}
		}
		return num * num3;
	}

	private void M2333(Player P_0, Camera P_1)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null) && !((Object)(object)P_1 == (Object)null) && !((Object)(object)P_0.look == (Object)null))
		{
			F2069 = P_0.look.yaw;
			F2070 = P_0.look.pitch;
			F2071 = ((Component)P_0).transform.localRotation;
			F2072 = P_0.look.isIgnoringInput;
			F2073 = (Object)(object)P_0.stance != (Object)null && P_0.stance.crouch;
			F2074 = (Object)(object)P_0.stance != (Object)null && P_0.stance.prone;
			F2058 = ((Component)P_1).transform.position;
			Quaternion rotation = ((Component)P_1).transform.rotation;
			Vector3 eulerAngles = rotation.eulerAngles;
			F2060 = eulerAngles.y;
			float num = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
			F2061 = Mathf.Clamp(num, -89f, 89f);
			F2062 = F2060;
			F2063 = Mathf.Clamp((F2061 < -10f) ? 15f : F2061, -80f, 85f);
			Vector3 val = ((Component)P_0).transform.position + Vector3.up * 1.35f;
			float num2 = Vector3.Distance(F2058, val);
			F2064 = Mathf.Clamp((num2 < 1.2f) ? 5.5f : num2, 1.8f, 45f);
			F2065 = 1.35f;
			F2068 = F2058;
			F2066 = F2060;
			F2067 = F2061;
			Vector3 val2 = F2058 - ((Component)P_0).transform.position;
			F2059 = (Vector3)((val2.sqrMagnitude < 0.25f) ? new Vector3(0f, 2.2f, -4.5f) : val2);
			F2075 = config.FreecamMode;
			F2056 = true;
			F2057 = false;
			P_0.look.isIgnoringInput = true;
		}
	}

	private void M2334(Player P_0, bool P_1)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null || (Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null)
		{
			return;
		}
		if (!F2056)
		{
			M2333(P_0, instance);
		}
		P_0.look.isIgnoringInput = true;
		if (config.FreecamMode != F2075)
		{
			Vector3 val = ((Component)P_0).transform.position + Vector3.up * F2065;
			if (config.FreecamMode == 1)
			{
				F2059 = F2068 - ((Component)P_0).transform.position;
				if (F2059.sqrMagnitude < 0.25f)
				{
					F2059 = new Vector3(0f, 2.2f, -4.5f);
				}
			}
			else if (config.FreecamMode == 2)
			{
				Vector3 val2 = F2068 - val;
				F2064 = Mathf.Clamp((val2.magnitude < 1.5f) ? 5.5f : val2.magnitude, 1.8f, 45f);
				Vector3 val3 = val - F2068;
				if (val3.sqrMagnitude > 0.01f)
				{
					Quaternion val4 = Quaternion.LookRotation(val3.normalized, Vector3.up);
					Vector3 eulerAngles = val4.eulerAngles;
					F2062 = eulerAngles.y;
					F2063 = Mathf.Clamp((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x, -85f, 85f);
				}
				F2060 = F2062;
				F2061 = F2063;
			}
			else if (F2075 == 1 || F2075 == 2)
			{
				F2058 = F2068;
				F2060 = F2066;
				F2061 = F2067;
			}
			F2075 = config.FreecamMode;
		}
		if (config.FreecamFreezeMovement)
		{
			if (!F2057 && (Object)(object)P_0.movement != (Object)null)
			{
				F2076 = P_0.movement.pluginSpeedMultiplier;
				F2077 = P_0.movement.pluginJumpMultiplier;
				P_0.movement.sendPluginSpeedMultiplier(0f);
				P_0.movement.sendPluginJumpMultiplier(0f);
				F2073 = (Object)(object)P_0.stance != (Object)null && P_0.stance.crouch;
				F2074 = (Object)(object)P_0.stance != (Object)null && P_0.stance.prone;
				F2057 = true;
			}
			F2099?.SetValue(P_0.look, F2069);
			F2100?.SetValue(P_0.look, F2070);
			if ((Object)(object)P_0.movement == (Object)null || (Object)(object)P_0.movement.getVehicle() == (Object)null)
			{
				((Component)P_0).transform.localRotation = F2071;
			}
			M2330(P_0, true);
		}
		else if (F2057)
		{
			if ((Object)(object)P_0.movement != (Object)null)
			{
				float num = ((WorldState.InSingleplayerWorld && !Mathf.Approximately(config.SpeedMultiplier, 1f)) ? config.SpeedMultiplier : F2076);
				float num2 = ((WorldState.InSingleplayerWorld && !Mathf.Approximately(config.JumpMultiplier, 1f)) ? config.JumpMultiplier : F2077);
				P_0.movement.sendPluginSpeedMultiplier(num);
				P_0.movement.sendPluginJumpMultiplier(num2);
			}
			F2057 = false;
		}
		bool num3 = !P_1 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor);
		float num4 = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
		float num5 = Mathf.Clamp(config.FreecamFov, 25f, 125f);
		if (num3)
		{
			M2331(out var num6, out var num7);
			float num8 = M2332(num5);
			float num9 = num6 * num8;
			float num10 = num7 * num8 * (ControlsSettings.invert ? 1f : (-1f));
			if (config.FreecamMode == 2)
			{
				F2062 = (F2062 + num9) % 360f;
				F2063 = Mathf.Clamp(F2063 + num10, -85f, 85f);
				F2060 = F2062;
				F2061 = F2063;
			}
			else
			{
				F2060 = (F2060 + num9) % 360f;
				F2061 = Mathf.Clamp(F2061 + num10, -89f, 89f);
			}
			float y = Input.mouseScrollDelta.y;
			if (Mathf.Abs(y) > 0.01f)
			{
				if (Input.GetMouseButton(1) || Input.GetKey((KeyCode)122))
				{
					config.FreecamFov = Mathf.Clamp(config.FreecamFov - y * 4f, 25f, 125f);
				}
				else if (config.FreecamMode == 2)
				{
					F2064 = Mathf.Clamp(F2064 * ((y > 0f) ? 0.88f : 1.13f), 1.8f, 45f);
				}
				else
				{
					config.FreecamSpeed = Mathf.Clamp(config.FreecamSpeed * ((y > 0f) ? 1.18f : 0.84745765f), 2f, 90f);
				}
			}
			if (config.FreecamMode == 2)
			{
				bool freecamFreezeMovement = config.FreecamFreezeMovement;
				float num11 = 0f;
				float num12 = 0f;
				if ((freecamFreezeMovement && Input.GetKey((KeyCode)119)) || Input.GetKey((KeyCode)273))
				{
					num11--;
				}
				if ((freecamFreezeMovement && Input.GetKey((KeyCode)115)) || Input.GetKey((KeyCode)274))
				{
					num11++;
				}
				if ((freecamFreezeMovement && (Input.GetKey((KeyCode)101) || Input.GetKey((KeyCode)32))) || Input.GetKey((KeyCode)280))
				{
					num12++;
				}
				if ((freecamFreezeMovement && (Input.GetKey((KeyCode)113) || Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)99))) || Input.GetKey((KeyCode)281))
				{
					num12--;
				}
				if (Input.GetMouseButtonDown(2))
				{
					F2064 = 5.5f;
					F2065 = 1.35f;
					config.FreecamFov = 90f;
				}
				float num13;
				if (Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303))
				{
					num13 = 2.5f;
				}
				else
				{
					num13 = (Input.GetKey((KeyCode)308) ? 0.35f : 1f);
				}
				F2064 = Mathf.Clamp(F2064 + num11 * 9f * num13 * num4, 1.8f, 45f);
				F2065 = Mathf.Clamp(F2065 + num12 * 3.5f * num13 * num4, -4f, 15f);
			}
			else
			{
				Quaternion val5 = Quaternion.Euler(F2061, F2060, 0f);
				Vector3 val6 = val5 * Vector3.forward;
				Vector3 val7 = val5 * Vector3.right;
				Vector3 val8 = Vector3.zero;
				if (config.FreecamFreezeMovement)
				{
					if (Input.GetKey((KeyCode)119))
					{
						val8 += val6;
					}
					if (Input.GetKey((KeyCode)115))
					{
						val8 -= val6;
					}
					if (Input.GetKey((KeyCode)100))
					{
						val8 += val7;
					}
					if (Input.GetKey((KeyCode)97))
					{
						val8 -= val7;
					}
					if (Input.GetKey((KeyCode)101) || Input.GetKey((KeyCode)32))
					{
						val8 += Vector3.up;
					}
					if (Input.GetKey((KeyCode)113) || Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)99))
					{
						val8 -= Vector3.up;
					}
				}
				else
				{
					if (Input.GetKey((KeyCode)273))
					{
						val8 += val6;
					}
					if (Input.GetKey((KeyCode)274))
					{
						val8 -= val6;
					}
					if (Input.GetKey((KeyCode)275))
					{
						val8 += val7;
					}
					if (Input.GetKey((KeyCode)276))
					{
						val8 -= val7;
					}
					if (Input.GetKey((KeyCode)280))
					{
						val8 += Vector3.up;
					}
					if (Input.GetKey((KeyCode)281))
					{
						val8 -= Vector3.up;
					}
					if (Input.GetMouseButtonDown(2))
					{
						F2059 = new Vector3(0f, 2.2f, -4.5f);
						F2058 = ((Component)P_0).transform.position + ((Component)P_0).transform.TransformDirection(F2059);
					}
				}
				if (val8.sqrMagnitude > 0.0001f)
				{
					float num14 = Mathf.Clamp(config.FreecamSpeed, 2f, 90f);
					if (Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303))
					{
						num14 *= 3f;
					}
					else if (Input.GetKey((KeyCode)308))
					{
						num14 *= 0.25f;
					}
					Vector3 val9 = val8.normalized * (num14 * num4);
					if (config.FreecamMode == 1)
					{
						F2059 += val9;
					}
					else
					{
						F2058 += val9;
					}
				}
			}
		}
		float num15 = F2060;
		float num16 = F2061;
		Vector3 val10;
		if (config.FreecamMode == 1)
		{
			val10 = ((Component)P_0).transform.position + F2059;
		}
		else if (config.FreecamMode == 2)
		{
			Vector3 val11 = ((Component)P_0).transform.position + Vector3.up * F2065;
			Quaternion val12 = Quaternion.Euler(F2063, F2062, 0f);
			val10 = val11 - val12 * Vector3.forward * F2064;
			num15 = F2062;
			num16 = F2063;
		}
		else
		{
			val10 = F2058;
		}
		if (config.FreecamSmooth > 0.01f)
		{
			float num17 = Mathf.Clamp01(config.FreecamSmooth);
			float num18 = Mathf.Lerp(34f, 5.5f, num17);
			float num19 = 1f - Mathf.Exp((0f - num18) * num4);
			F2068 = Vector3.Lerp(F2068, val10, num19);
			if (num17 <= 0.15f)
			{
				F2066 = num15;
				F2067 = num16;
				return;
			}
			float num20 = Mathf.Lerp(95f, 22f, (num17 - 0.15f) / 0.85f);
			float num21 = 1f - Mathf.Exp((0f - num20) * num4);
			F2066 = Mathf.LerpAngle(F2066, num15, num21);
			F2067 = Mathf.Lerp(F2067, num16, num21);
		}
		else
		{
			F2068 = val10;
			F2066 = num15;
			F2067 = num16;
		}
	}

	private void M2335(Player P_0, Camera P_1)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (config.FreecamFreezeMovement)
		{
			M2330(P_0, true);
		}
		((Component)P_1).transform.position = F2068;
		if (config.FreecamMode == 2)
		{
			Vector3 val = ((Component)P_0).transform.position + Vector3.up * F2065 - ((Component)P_1).transform.position;
			((Component)P_1).transform.rotation = ((val.sqrMagnitude > 0.001f) ? Quaternion.LookRotation(val.normalized, Vector3.up) : Quaternion.Euler(F2067, F2066, 0f));
		}
		else
		{
			((Component)P_1).transform.rotation = Quaternion.Euler(F2067, F2066, 0f);
		}
		P_1.fieldOfView = Mathf.Clamp(config.FreecamFov, 25f, 125f);
		F2053 = true;
		try
		{
			recentIshPositionField?.SetValue(null, ((Component)P_1).transform.position);
		}
		catch
		{
		}
		M2337(P_0, true);
	}

	private void M2336(Player P_0)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (!F2056)
		{
			return;
		}
		F2056 = false;
		if ((Object)(object)P_0 != (Object)null)
		{
			if ((Object)(object)P_0.look != (Object)null)
			{
				P_0.look.isIgnoringInput = F2072;
			}
			if (F2057)
			{
				if ((Object)(object)P_0.movement != (Object)null)
				{
					float num = ((WorldState.InSingleplayerWorld && !Mathf.Approximately(config.SpeedMultiplier, 1f)) ? config.SpeedMultiplier : F2076);
					float num2 = ((WorldState.InSingleplayerWorld && !Mathf.Approximately(config.JumpMultiplier, 1f)) ? config.JumpMultiplier : F2077);
					P_0.movement.sendPluginSpeedMultiplier(num);
					P_0.movement.sendPluginJumpMultiplier(num2);
				}
				if ((Object)(object)P_0.look != (Object)null)
				{
					F2099?.SetValue(P_0.look, F2069);
					F2100?.SetValue(P_0.look, F2070);
				}
				if ((Object)(object)P_0.movement == (Object)null || (Object)(object)P_0.movement.getVehicle() == (Object)null)
				{
					((Component)P_0).transform.localRotation = F2071;
				}
				F2057 = false;
			}
			M2337(P_0, false);
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null && !config.CustomFovEnabled && !config.ZoomEnabled)
		{
			instance.fieldOfView = Mathf.Clamp(OptionsSettings.DesiredVerticalFieldOfView, 50f, 105f);
			F2053 = false;
		}
	}

	private void M2337(Player P_0, bool P_1)
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Invalid comparison between Unknown and I4
		PlayerAnimator val = ((P_0 != null) ? P_0.animator : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		try
		{
			if (P_1)
			{
				if ((Object)(object)val.viewmodelCamera != (Object)null && ((Behaviour)val.viewmodelCamera).enabled)
				{
					((Behaviour)val.viewmodelCamera).enabled = false;
				}
				object obj = F2101?.GetValue(val);
				Renderer val2 = (Renderer)((obj is Renderer) ? obj : null);
				if (val2 != null && val2.enabled)
				{
					val2.enabled = false;
				}
				if ((Object)(object)val.firstSkeleton != (Object)null && ((Component)val.firstSkeleton).gameObject.activeSelf)
				{
					((Component)val.firstSkeleton).gameObject.SetActive(false);
				}
				bool flag = config.FreecamShowThirdPersonBody && (Object)(object)P_0.life != (Object)null && !P_0.life.isDead;
				object obj2 = F2102?.GetValue(val);
				Renderer val3 = (Renderer)((obj2 is Renderer) ? obj2 : null);
				if (val3 != null && val3.enabled != flag)
				{
					val3.enabled = flag;
				}
				object obj3 = F2103?.GetValue(val);
				Renderer val4 = (Renderer)((obj3 is Renderer) ? obj3 : null);
				if (val4 != null && val4.enabled != flag)
				{
					val4.enabled = flag;
				}
				if ((Object)(object)val.thirdSkeleton != (Object)null && ((Component)val.thirdSkeleton).gameObject.activeSelf != flag)
				{
					((Component)val.thirdSkeleton).gameObject.SetActive(flag);
				}
				return;
			}
			if ((Object)(object)val.viewmodelCamera != (Object)null)
			{
				((Behaviour)val.viewmodelCamera).enabled = true;
			}
			bool flag2 = (Object)(object)P_0.life != (Object)null && P_0.life.isDead;
			EPlayerPerspective val5 = (EPlayerPerspective)(((Object)(object)P_0.look != (Object)null) ? ((int)P_0.look.perspective) : 0);
			bool flag3 = (Object)(object)P_0.quests != (Object)null && P_0.quests.IsCutsceneModeActive();
			if (F2104 != null)
			{
				F2104.Invoke(val, new object[3] { flag2, val5, flag3 });
				return;
			}
			bool flag4 = !flag2 && (int)val5 == 0 && !flag3;
			bool flag5 = !flag2 && (int)val5 == 1;
			object obj4 = F2101?.GetValue(val);
			Renderer val6 = (Renderer)((obj4 is Renderer) ? obj4 : null);
			if (val6 != null)
			{
				val6.enabled = flag4;
			}
			if ((Object)(object)val.firstSkeleton != (Object)null)
			{
				((Component)val.firstSkeleton).gameObject.SetActive(flag4);
			}
			object obj5 = F2102?.GetValue(val);
			Renderer val7 = (Renderer)((obj5 is Renderer) ? obj5 : null);
			if (val7 != null)
			{
				val7.enabled = flag5;
			}
			object obj6 = F2103?.GetValue(val);
			Renderer val8 = (Renderer)((obj6 is Renderer) ? obj6 : null);
			if (val8 != null)
			{
				val8.enabled = flag5;
			}
			if ((Object)(object)val.thirdSkeleton != (Object)null)
			{
				((Component)val.thirdSkeleton).gameObject.SetActive(flag5);
			}
		}
		catch
		{
		}
	}

	private static bool M2338(Player P_0, bool P_1)
	{
		if ((Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null)
		{
			return false;
		}
		if (!P_0.look.isScopeActive)
		{
			PlayerEquipment equipment = P_0.equipment;
			if (!(((equipment != null) ? equipment.useable : null) is UseableOptic))
			{
				return ((scopeAlphaField != null) ? ((float)scopeAlphaField.GetValue(P_0.look)) : 0f) > 0.05f;
			}
		}
		return true;
	}

	private void M2339(Player P_0, bool P_1)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null || !config.Is3dFxAllowed || !config.ForceThirdperson)
		{
			M2341(P_0);
		}
		else if (M2338(P_0, P_1))
		{
			if ((int)P_0.look.perspective != 0)
			{
				SetPerspective(P_0.look, (EPlayerPerspective)0);
			}
			F2079 = true;
		}
		else
		{
			if ((int)P_0.look.perspective != 1)
			{
				SetPerspective(P_0.look, (EPlayerPerspective)1);
			}
			F2079 = true;
		}
	}

	private void M2340(Player P_0, Camera P_1, bool P_2)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null || (Object)(object)P_1 == (Object)null || !config.Is3dFxAllowed || !config.ForceThirdperson || M2338(P_0, P_2))
		{
			return;
		}
		if ((int)P_0.look.perspective != 1)
		{
			SetPerspective(P_0.look, (EPlayerPerspective)1);
		}
		if (F2080)
		{
			return;
		}
		EPlayerStance val = (EPlayerStance)((!((Object)(object)P_0.stance != (Object)null)) ? 3 : ((int)P_0.stance.stance));
		if ((int)val == 6 || (int)val == 7)
		{
			return;
		}
		float num = ((F2122 != null && F2122.GetValue(P_0.look) is float num2) ? num2 : P_0.look.heightLook);
		Vector3 val2 = (((Object)(object)P_0.first != (Object)null) ? P_0.first.position : ((Component)P_0).transform.position) + Vector3.up * num;
		bool flag = Provider.modeConfigData == null || Provider.modeConfigData.Gameplay.Allow_Shoulder_Camera;
		float num3;
		if ((Object)(object)P_0.animator != (Object)null)
		{
			num3 = (flag ? P_0.animator.shoulder : (P_0.animator.shoulder2 * 0.5f));
		}
		else
		{
			num3 = 0f;
		}
		float num4 = (flag ? 0.25f : 0.5f);
		Vector3 val3 = ((Component)P_1).transform.forward * -1.5f + ((Component)P_1).transform.up * num4 + ((Component)P_1).transform.right * num3;
		if (val3.sqrMagnitude < 0.001f)
		{
			val3 = -((Component)P_1).transform.forward;
		}
		val3.Normalize();
		float num5 = Mathf.Clamp(config.ThirdpersonDistance, 1.2f, 6.5f);
		float num6 = num5;
		RaycastHit val4 = default;
		if (Physics.SphereCast(val2, 0.36f, val3, ref val4, num5, RayMasks.BLOCK_PLAYERCAM, (QueryTriggerInteraction)1))
		{
			num6 = Mathf.Max(0.45f, val4.distance);
		}
		((Component)P_1).transform.position = val2 + val3 * num6;
		try
		{
			recentIshPositionField?.SetValue(null, ((Component)P_1).transform.position);
		}
		catch
		{
		}
	}

	private void M2341(Player P_0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		if (!F2079)
		{
			return;
		}
		F2079 = false;
		if (!((Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null))
		{
			bool flag = (Object)(object)P_0.stance != (Object)null && (int)P_0.stance.stance == 6;
			if (((int)Provider.cameraMode == 0 || ((int)Provider.cameraMode == 3 && !flag)) && (int)P_0.look.perspective != 0)
			{
				SetPerspective(P_0.look, (EPlayerPerspective)0);
			}
		}
	}

	private void M2342(Player P_0, bool P_1)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Invalid comparison between Unknown and I4
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Invalid comparison between Unknown and I4
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		bool flag = !P_1 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor);
		if (!((config.Is3dFxAllowed && config.FreeLookEnabled && (int)config.FreeLookKey > 0) & flag) || !Input.GetKey(config.FreeLookKey) || !((Object)(object)((P_0 != null) ? P_0.look : null) != (Object)null) || !((Object)(object)instance != (Object)null) || P_0.look.IsControllingFreecam)
		{
			M2344(P_0);
			return;
		}
		if (!F2080)
		{
			F2080 = true;
			F2083 = P_0.look.yaw;
			F2084 = P_0.look.pitch;
			F2085 = P_0.look.isIgnoringInput;
			Quaternion rotation = ((Component)instance).transform.rotation;
			Vector3 eulerAngles = rotation.eulerAngles;
			F2081 = eulerAngles.y;
			float num = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
			F2082 = Mathf.Clamp(num, -88f, 88f);
			P_0.look.isIgnoringInput = true;
		}
		P_0.look.isIgnoringInput = true;
		F2099?.SetValue(P_0.look, F2083);
		F2100?.SetValue(P_0.look, F2084);
		EPlayerStance val = (EPlayerStance)((!((Object)(object)P_0.stance != (Object)null)) ? 3 : ((int)P_0.stance.stance));
		if ((int)val != 6 && (int)val != 7)
		{
			((Component)P_0).transform.localRotation = Quaternion.Euler(0f, F2083, 0f);
		}
		M2331(out var num2, out var num3);
		float num4 = M2332(instance.fieldOfView) * 2.2f;
		F2081 = Mathf.Repeat(F2081 + num2 * num4, 360f);
		F2082 = Mathf.Clamp(F2082 - num3 * num4, -88f, 88f);
	}

	private void M2343(Player P_0, Camera P_1)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (!F2080 || (Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null || (Object)(object)P_1 == (Object)null)
		{
			return;
		}
		F2099?.SetValue(P_0.look, F2083);
		F2100?.SetValue(P_0.look, F2084);
		if ((Object)(object)P_0.look.aim != (Object)null)
		{
			P_0.look.aim.localRotation = Quaternion.Euler(F2084 - 90f, 0f, 0f);
		}
		Quaternion val = Quaternion.Euler(F2082, F2081, 0f);
		((Component)P_1).transform.rotation = val;
		EPlayerStance val2 = (EPlayerStance)((!((Object)(object)P_0.stance != (Object)null)) ? 3 : ((int)P_0.stance.stance));
		bool flag = (int)val2 == 6 || (int)val2 == 7;
		if (((int)P_0.look.perspective == 1) | flag)
		{
			float num = ((F2122 != null && F2122.GetValue(P_0.look) is float num2) ? num2 : P_0.look.heightLook);
			Vector3 val3 = (((Object)(object)P_0.first != (Object)null) ? P_0.first.position : ((Component)P_0).transform.position) + Vector3.up * num;
			float num3;
			if (flag)
			{
				num3 = 3.8f;
			}
			else
			{
				num3 = (config.ForceThirdperson ? Mathf.Clamp(config.ThirdpersonDistance, 1.2f, 6.5f) : 2.15f);
			}
			Vector3 val4 = -(val * Vector3.forward);
			float num4 = num3;
			RaycastHit val5 = default;
			if (Physics.SphereCast(val3, 0.34f, val4, ref val5, num3, RayMasks.BLOCK_PLAYERCAM, (QueryTriggerInteraction)1))
			{
				num4 = Mathf.Max(0.45f, val5.distance);
			}
			((Component)P_1).transform.position = val3 + val4 * num4;
		}
		else if ((Object)(object)P_0.first != (Object)null)
		{
			((Component)P_1).transform.position = P_0.first.position + Vector3.up * P_0.look.heightLook;
		}
		if ((Object)(object)P_0.animator?.viewmodelParentTransform != (Object)null)
		{
			P_0.animator.viewmodelParentTransform.rotation = Quaternion.Euler(F2084 - 90f, F2083, 0f);
		}
		try
		{
			recentIshPositionField?.SetValue(null, ((Component)P_1).transform.position);
		}
		catch
		{
		}
	}

	private void M2344(Player P_0)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (!F2080)
		{
			return;
		}
		F2080 = false;
		if (!((Object)(object)((P_0 != null) ? P_0.look : null) == (Object)null))
		{
			P_0.look.isIgnoringInput = F2085;
			F2099?.SetValue(P_0.look, F2083);
			F2100?.SetValue(P_0.look, F2084);
			EPlayerStance val = (EPlayerStance)((!((Object)(object)P_0.stance != (Object)null)) ? 3 : ((int)P_0.stance.stance));
			if ((int)val != 6 && (int)val != 7)
			{
				((Component)P_0).transform.localRotation = Quaternion.Euler(0f, F2083, 0f);
			}
			if ((Object)(object)P_0.look.aim != (Object)null)
			{
				P_0.look.aim.localRotation = Quaternion.Euler(F2084 - 90f, 0f, 0f);
			}
			Camera instance = MainCamera.instance;
			if ((Object)(object)instance != (Object)null && (int)P_0.look.perspective == 0 && !M2345(P_0))
			{
				((Component)instance).transform.localRotation = Quaternion.Euler(F2084 - 90f, 0f, 0f);
			}
		}
	}

	private bool M2345(Player P_0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (config.ForceThirdperson && (Object)(object)((P_0 != null) ? P_0.look : null) != (Object)null)
		{
			return (int)P_0.look.perspective == 1;
		}
		return false;
	}

	private static void M2346(object P_0)
	{
		if (!F2158 && P_0 != null)
		{
			F2158 = true;
			Type type = P_0.GetType();
			F2159 = ReflectionHelpers.CreateFieldGetter<object, Bloom>(type.GetField("bloom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			F2160 = ReflectionHelpers.CreateFieldGetter<object, Vignette>(type.GetField("vignette", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			F2161 = ReflectionHelpers.CreateFieldGetter<object, ColorGrading>(type.GetField("colorGrading", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			F2162 = ReflectionHelpers.CreateFieldGetter<object, DepthOfField>(type.GetField("dof", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			F2163 = ReflectionHelpers.CreateFieldGetter<object, Grain>(type.GetField("filmGrain", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
		}
	}

	private void M2347(Player P_0)
	{
		if (!WorldState.InWorld || !config.Is3dFxAllowed || (Object)(object)P_0 == (Object)null)
		{
			M2349();
			M2354();
			return;
		}
		if (config.NoScopeOverlay)
		{
			M2348(P_0);
		}
		else
		{
			M2349();
		}
		ApplyScreenCleaners();
	}

	private void M2348(Player P_0)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SleekScopeOverlay scopeOverlay = PlayerLifeUI.scopeOverlay;
			if (scopeOverlay != null)
			{
				ISleekImage val = F2141?.Invoke(scopeOverlay);
				if (val != null)
				{
					val.TintColor = SleekColor.op_Implicit(new Color(0f, 0f, 0f, 0f));
				}
				ISleekImage val2 = F2142?.Invoke(scopeOverlay);
				if (val2 != null && ((ISleekElement)val2).IsVisible)
				{
					((ISleekElement)val2).IsVisible = false;
				}
				ISleekImage val3 = F2143?.Invoke(scopeOverlay);
				if (val3 != null && ((ISleekElement)val3).IsVisible)
				{
					((ISleekElement)val3).IsVisible = false;
				}
				ISleekImage val4 = F2144?.Invoke(scopeOverlay);
				if (val4 != null && ((ISleekElement)val4).IsVisible)
				{
					((ISleekElement)val4).IsVisible = false;
				}
				ISleekImage val5 = F2145?.Invoke(scopeOverlay);
				if (val5 != null && ((ISleekElement)val5).IsVisible)
				{
					((ISleekElement)val5).IsVisible = false;
				}
				F2086 = true;
			}
			if (PlayerLifeUI.binocularsOverlay != null && ((ISleekElement)PlayerLifeUI.binocularsOverlay).IsVisible)
			{
				((ISleekElement)PlayerLifeUI.binocularsOverlay).IsVisible = false;
				F2087 = true;
			}
			if (PlayerUI.container != null && !PlayerUI.container.IsVisible && scopeOverlay != null && ((SleekWrapper)scopeOverlay).IsVisible)
			{
				PlayerUI.container.IsVisible = true;
				F2088 = true;
			}
			UnturnedPostProcess instance = UnturnedPostProcess.instance;
			if ((Object)(object)instance != (Object)null && instance.IsSingleRenderScopeActive())
			{
				instance.SetSingleRenderScopeIsActive(false);
			}
			if (!((Object)(object)P_0.look != (Object)null) || !((Object)(object)P_0.look.scopeCamera != (Object)null))
			{
				return;
			}
			Component component = ((Component)P_0.look.scopeCamera).GetComponent("GrayscaleEffect");
			if ((Object)(object)component != (Object)null)
			{
				FieldInfo field = ((object)component).GetType().GetField("blend", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null && field.GetValue(component) is float num && num > 0f)
				{
					field.SetValue(component, 0f);
				}
			}
		}
		catch
		{
		}
	}

	private void M2349()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!F2086)
		{
			return;
		}
		try
		{
			SleekScopeOverlay scopeOverlay = PlayerLifeUI.scopeOverlay;
			if (scopeOverlay != null)
			{
				ISleekImage val = F2141?.Invoke(scopeOverlay);
				if (val != null)
				{
					val.TintColor = SleekColor.op_Implicit(Color.white);
				}
				ISleekImage val2 = F2142?.Invoke(scopeOverlay);
				if (val2 != null)
				{
					((ISleekElement)val2).IsVisible = true;
				}
				ISleekImage val3 = F2143?.Invoke(scopeOverlay);
				if (val3 != null)
				{
					((ISleekElement)val3).IsVisible = true;
				}
				ISleekImage val4 = F2144?.Invoke(scopeOverlay);
				if (val4 != null)
				{
					((ISleekElement)val4).IsVisible = true;
				}
				ISleekImage val5 = F2145?.Invoke(scopeOverlay);
				if (val5 != null)
				{
					((ISleekElement)val5).IsVisible = true;
				}
			}
			if (PlayerLifeUI.binocularsOverlay != null && F2087)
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
				if (obj is UseableOptic)
				{
					((ISleekElement)PlayerLifeUI.binocularsOverlay).IsVisible = true;
				}
			}
			if (F2088 && PlayerUI.container != null && scopeOverlay != null && ((SleekWrapper)scopeOverlay).IsVisible)
			{
				PlayerUI.container.IsVisible = false;
			}
		}
		catch
		{
		}
		F2086 = false;
		F2087 = false;
		F2088 = false;
	}

	private void ApplyScreenCleaners()
	{
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if (!config.CleanBloodPain && !config.CleanStunFlash && !config.CleanBlindfoldMask && !config.CleanHallucinationBlur && !config.CleanLensDirt && !config.CleanWeatherScreen && !F2093 && !F2089 && !F2090)
		{
			return;
		}
		try
		{
			if (config.CleanBloodPain)
			{
				F2147?.Invoke(0f);
			}
			if (config.CleanStunFlash)
			{
				F2149?.Invoke(0f);
			}
			if (config.CleanBlindfoldMask && PlayerUI.isBlindfolded)
			{
				F2151?.Invoke(obj: false);
				F2153?.Invoke();
			}
			if (config.CleanBloodPain || config.CleanStunFlash || config.CleanBlindfoldMask)
			{
				ISleekImage val = F2152?.Invoke();
				if (val != null)
				{
					float num;
					if (config.CleanBloodPain)
					{
						num = 0f;
					}
					else
					{
						num = ((F2146 != null) ? F2146() : 0f);
					}
					float num2;
					if (config.CleanStunFlash)
					{
						num2 = 0f;
					}
					else
					{
						num2 = ((F2148 != null) ? F2148() : 0f);
					}
					if (num < 0.001f && num2 < 0.001f && (config.CleanBlindfoldMask || !PlayerUI.isBlindfolded))
					{
						val.TintColor = SleekColor.op_Implicit(new Color(0f, 0f, 0f, 0f));
					}
				}
			}
			UnturnedPostProcess instance = UnturnedPostProcess.instance;
			if ((Object)(object)instance != (Object)null && (config.CleanHallucinationBlur || config.CleanLensDirt))
			{
				object obj = F2155?.Invoke(instance);
				object obj2 = F2156?.Invoke(instance);
				object obj3 = F2157?.Invoke(instance);
				M2346(obj);
				if (config.CleanHallucinationBlur)
				{
					F2150?.Invoke(0f);
					M2351(obj);
					M2351(obj2);
					M2351(obj3);
					F2093 = true;
				}
				else if (F2093)
				{
					F2093 = false;
					instance.applyUserSettings();
				}
				if (config.CleanLensDirt)
				{
					if (obj != null)
					{
						((ParameterOverride<float>)(object)(F2159?.Invoke(obj))?.dirtIntensity).Override(0f);
					}
					if (obj2 != null)
					{
						((ParameterOverride<float>)(object)(F2159?.Invoke(obj2))?.dirtIntensity).Override(0f);
					}
					F2089 = true;
				}
				else if (F2089)
				{
					F2089 = false;
					float num3 = ((Provider.preferenceData?.Graphics != null && Provider.preferenceData.Graphics.Use_Lens_Dirt) ? 1f : 0f);
					if (obj != null)
					{
						((ParameterOverride<float>)(object)(F2159?.Invoke(obj))?.dirtIntensity).Override(num3);
					}
					if (obj2 != null)
					{
						((ParameterOverride<float>)(object)(F2159?.Invoke(obj2))?.dirtIntensity).Override(num3);
					}
				}
			}
			else if (F2093 || F2089)
			{
				RestorePostFx();
			}
			if (config.CleanWeatherScreen)
			{
				if ((int)LevelLighting.rainyness != 0)
				{
					LevelLighting.rainyness = (ELightingRain)0;
				}
				if ((int)LevelLighting.snowyness != 0)
				{
					LevelLighting.snowyness = (ELightingSnow)0;
				}
				Rain val2 = F2154?.Invoke();
				if (val2 != null && (Object)(object)val2 != (Object)null)
				{
					if (!F2090)
					{
						F2091 = val2.Water_Level;
						F2092 = val2.Intensity;
						F2090 = true;
					}
					val2.Water_Level = 0f;
					val2.Intensity = 0f;
				}
			}
			else if (F2090)
			{
				RestoreWeatherOverlay();
			}
		}
		catch
		{
		}
	}

	private static void M2351(object P_0)
	{
		if (P_0 != null)
		{
			Vignette val = F2160?.Invoke(P_0);
			if (val != null && ((PostProcessEffectSettings)val).active)
			{
				((PostProcessEffectSettings)val).active = false;
			}
			ColorGrading val2 = F2161?.Invoke(P_0);
			if (val2 != null && ((PostProcessEffectSettings)val2).active)
			{
				((PostProcessEffectSettings)val2).active = false;
			}
			DepthOfField val3 = F2162?.Invoke(P_0);
			if (val3 != null && ((PostProcessEffectSettings)val3).active)
			{
				((PostProcessEffectSettings)val3).active = false;
			}
			Grain val4 = F2163?.Invoke(P_0);
			if (val4 != null && ((PostProcessEffectSettings)val4).active)
			{
				((PostProcessEffectSettings)val4).active = false;
			}
		}
	}

	private void RestorePostFx()
	{
		UnturnedPostProcess instance = UnturnedPostProcess.instance;
		if ((Object)(object)instance != (Object)null)
		{
			if (F2089)
			{
				object obj = F2155?.Invoke(instance);
				object obj2 = F2156?.Invoke(instance);
				M2346(obj);
				float num = ((Provider.preferenceData?.Graphics != null && Provider.preferenceData.Graphics.Use_Lens_Dirt) ? 1f : 0f);
				if (obj != null)
				{
					((ParameterOverride<float>)(object)(F2159?.Invoke(obj))?.dirtIntensity).Override(num);
				}
				if (obj2 != null)
				{
					((ParameterOverride<float>)(object)(F2159?.Invoke(obj2))?.dirtIntensity).Override(num);
				}
			}
			if (F2093)
			{
				try
				{
					instance.applyUserSettings();
				}
				catch
				{
				}
			}
		}
		F2093 = false;
		F2089 = false;
	}

	private void RestoreWeatherOverlay()
	{
		if (!F2090)
		{
			return;
		}
		F2090 = false;
		try
		{
			object obj = F2135?.GetValue(null);
			Rain val = (Rain)((obj is Rain) ? obj : null);
			if (val != null && (Object)(object)val != (Object)null)
			{
				val.Water_Level = F2091;
				val.Intensity = F2092;
			}
		}
		catch
		{
		}
	}

	private void M2354()
	{
		RestorePostFx();
		RestoreWeatherOverlay();
	}
}
