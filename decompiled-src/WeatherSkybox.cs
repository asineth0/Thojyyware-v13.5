using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Framework.Foliage;
using SDG.Framework.Water;
using SDG.Unturned;
using Steamworks;
using UnityEngine;
using UnityEngine.Rendering;

public class WeatherSkybox
{
	public struct T0234
	{
		public string Key;

		public string DisplayName;

		public string DirectoryPath;

		public string EmbeddedPrefix;

		public bool IsProcedural;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0235
	{
		public static readonly T0235 _003C_003E9 = new T0235();

		public static Predicate<WeatherAssetBase> _003C_003E9__208_0;

		public static Comparison<WeatherAssetBase> _003C_003E9__208_1;

		internal bool M2733(WeatherAssetBase P_0)
		{
			return P_0 == null;
		}

		internal int M2734(WeatherAssetBase P_0, WeatherAssetBase P_1)
		{
			return string.Compare(((Asset)P_0).FriendlyName, ((Asset)P_1).FriendlyName, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly CheatConfig config;

	private readonly List<Zombie> F2747 = new List<Zombie>();

	private readonly List<Animal> F2748 = new List<Animal>();

	private readonly List<RegionCoordinate> F2749 = new List<RegionCoordinate>();

	private readonly List<Transform> F2750 = new List<Transform>();

	private readonly List<WeatherAssetBase> F2751 = new List<WeatherAssetBase>();

	private readonly List<T0234> panoramas = new List<T0234>();

	private bool F2753;

	private string F2754;

	private Material F2755;

	private readonly Texture2D[] F2756 = new Texture2D[6];

	private Material[] F2757;

	private Mesh F2758;

	private Shader F2759;

	private CommandBuffer F2760;

	private Camera F2761;

	private bool F2762;

	private Skybox F2763;

	private Material F2764;

	private bool F2765;

	private float F2766;

	private Color F2767 = new Color(0.18f, 0.24f, 0.38f, 1f);

	private bool F2768;

	private Color F2769;

	private Color F2770;

	private float F2771;

	private AmbientMode F2772;

	private Color F2773;

	private bool F2774;

	private FieldInfo F2775;

	private FieldInfo F2776;

	private FieldInfo F2777;

	private FieldInfo F2778;

	private FieldInfo F2779;

	private MethodInfo F2780;

	private Color F2781;

	private float F2782;

	private LightShadows F2783;

	private float F2784;

	private Light F2785;

	private bool F2786;

	private bool F2787;

	private float F2788;

	private bool F2789;

	private bool F2790;

	private FogMode F2791;

	private Color F2792;

	private float F2793;

	private bool F2794;

	private bool F2795;

	private bool F2796;

	private bool F2797;

	private float F2798;

	private float F2799;

	private float F2800;

	private bool F2801;

	private bool F2802;

	private float F2803 = -999f;

	private readonly Dictionary<int, Color> F2804 = new Dictionary<int, Color>(256);

	private readonly Dictionary<int, float> F2805 = new Dictionary<int, float>(8);

	private float F2806;

	private bool F2807;

	private float F2808;

	private float F2809;

	private float F2810;

	private float F2811;

	private float F2812;

	private int F2813;

	private float[] F2814;

	private Camera F2815;

	private bool F2816;

	private float F2817;

	private float F2818;

	private GameObject F2819;

	private readonly List<Material> F2820 = new List<Material>(6);

	private Mesh F2821;

	private bool F2822;

	private bool F2823;

	private bool F2824;

	private bool F2825;

	private float F2826;

	private Color F2827;

	private Color F2828;

	private Color F2829;

	private Color F2830;

	private float F2831;

	private bool F2832;

	private Color F2833;

	private Color F2834;

	private float F2835;

	private float F2836;

	private FieldInfo F2837;

	private MethodInfo F2838;

	private MethodInfo F2839;

	private static readonly object[] F2840 = new object[1] { true };

	private readonly Dictionary<int, bool> F2841 = new Dictionary<int, bool>();

	private readonly Dictionary<int, KeyValuePair<Renderer, bool>> F2842 = new Dictionary<int, KeyValuePair<Renderer, bool>>();

	private float F2843;

	private bool F2844;

	private Action<Color> F2845;

	private Action<Color> F2846;

	private Action<Color> F2847;

	private Action<float> F2848;

	private Action F2849;

	private FieldInfo F2850;

	private bool F2851;

	private readonly Dictionary<int, float> F2852 = new Dictionary<int, float>();

	private readonly Dictionary<int, bool> F2853 = new Dictionary<int, bool>();

	private bool F2854 = true;

	private bool F2855 = true;

	private bool F2856;

	private FieldInfo F2857;

	private FieldInfo F2858;

	private FieldInfo F2859;

	private FieldInfo F2860;

	private FieldInfo F2861;

	private FieldInfo F2862;

	private FieldInfo F2863;

	private FieldInfo F2864;

	private FieldInfo F2865;

	private FieldInfo F2866;

	private FieldInfo F2867;

	private bool F2868;

	private float F2869;

	private ushort F2870;

	private int F2871;

	private bool F2872;

	private uint F2873;

	private bool F2874;

	private float F2875;

	private bool F2876;

	public string lastMessage = "";

	[CompilerGenerated]
	private string F2878 = "Inactive";

	private static readonly (string suffix, string shaderProp)[] F2879 = new (string, string)[6]
	{
		("_ft", "_FrontTex"),
		("_lf", "_LeftTex"),
		("_bk", "_BackTex"),
		("_rt", "_RightTex"),
		("_up", "_UpTex"),
		("_dn", "_DownTex")
	};

	public string SkyboxStatus
	{
		[CompilerGenerated]
		get
		{
			return F2878;
		}
		[CompilerGenerated]
		private set
		{
			F2878 = f;
		}
	}

	public IReadOnlyList<WeatherAssetBase> Weathers => F2751;

	public IReadOnlyList<T0234> Skyboxes => panoramas;

	public float TimeFraction
	{
		get
		{
			if (LightingManager.cycle != 0)
			{
				return (float)LightingManager.time / (float)LightingManager.cycle;
			}
			return 0f;
		}
	}

	public WeatherSkybox(CheatConfig P_0)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
	}

	public void ResetPanoramas()
	{
		F2876 = false;
		F2751.Clear();
		F2765 = false;
		F2774 = false;
		F2794 = false;
		F2795 = false;
		F2796 = false;
		F2797 = false;
		F2802 = false;
		F2803 = -999f;
		F2804.Clear();
		F2805.Clear();
		F2807 = false;
		F2814 = null;
		F2815 = null;
		F2816 = false;
		M2690();
		F2822 = false;
		F2823 = false;
		F2824 = false;
		F2841.Clear();
		F2842.Clear();
		F2785 = null;
		F2852.Clear();
		F2853.Clear();
		F2856 = false;
	}

	private void M2651()
	{
		if (!F2851)
		{
			F2851 = true;
			F2775 = typeof(LevelLighting).GetField("sunLight", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2776 = typeof(LevelLighting).GetField("skybox", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2777 = typeof(LevelLighting).GetField("cloudOverrideParticles", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2778 = typeof(LevelLighting).GetField("auroraBorealisTargetIntensity", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2779 = typeof(LevelLighting).GetField("auroraBorealisCurrentIntensity", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2850 = typeof(LevelLighting).GetField("legacyWaterTransform", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2780 = typeof(LevelLighting).GetMethod("UpdateLegacyWaterTransform", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			MethodInfo method = typeof(LevelLighting).GetMethod("setSkyColor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				F2845 = (Action<Color>)Delegate.CreateDelegate(typeof(Action<Color>), method);
			}
			MethodInfo method2 = typeof(LevelLighting).GetMethod("setEquatorColor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				F2846 = (Action<Color>)Delegate.CreateDelegate(typeof(Action<Color>), method2);
			}
			MethodInfo method3 = typeof(LevelLighting).GetMethod("setGroundColor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method3 != null)
			{
				F2847 = (Action<Color>)Delegate.CreateDelegate(typeof(Action<Color>), method3);
			}
			MethodInfo method4 = typeof(LevelLighting).GetMethod("setAtmosphericFog", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method4 != null)
			{
				F2848 = (Action<float>)Delegate.CreateDelegate(typeof(Action<float>), method4);
			}
			MethodInfo method5 = typeof(LevelLighting).GetMethod("updateSkyboxColors", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method5 != null)
			{
				F2849 = (Action)Delegate.CreateDelegate(typeof(Action), method5);
			}
		}
	}

	public void ScanPanoramas()
	{
		if (F2753)
		{
			return;
		}
		F2753 = true;
		panoramas.Clear();
		string text = ChamsRenderer.M0636();
		string text2 = ((!string.IsNullOrEmpty(text)) ? Path.Combine(text, "Skyboxes") : null);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(text2) && Directory.Exists(text2))
		{
			try
			{
				string[] files = Directory.GetFiles(text2, "*_ft.png", SearchOption.AllDirectories);
				Array.Sort(files, StringComparer.OrdinalIgnoreCase);
				string[] array = files;
				foreach (string path in array)
				{
					string directoryName = Path.GetDirectoryName(path);
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
					if (!string.IsNullOrEmpty(directoryName) && fileNameWithoutExtension != null && fileNameWithoutExtension.EndsWith("_ft", StringComparison.OrdinalIgnoreCase))
					{
						string text3 = fileNameWithoutExtension.Substring(0, fileNameWithoutExtension.Length - 3);
						string text4 = ((directoryName.Length > text2.Length) ? directoryName.Substring(text2.Length).TrimStart('\\', '/') : "");
						string text5 = (string.IsNullOrEmpty(text4) ? text3 : (text4 + "/" + text3));
						if (hashSet.Add(text5) && File.Exists(Path.Combine(directoryName, text3 + "_bk.png")) && File.Exists(Path.Combine(directoryName, text3 + "_lf.png")) && File.Exists(Path.Combine(directoryName, text3 + "_rt.png")) && File.Exists(Path.Combine(directoryName, text3 + "_up.png")) && File.Exists(Path.Combine(directoryName, text3 + "_dn.png")))
						{
							string displayName = (string.IsNullOrEmpty(text4) ? ChamsRenderer.FormatSkinName(text3) : ChamsRenderer.FormatSkinName(text4));
							panoramas.Add(new T0234
							{
								Key = text5,
								DisplayName = displayName,
								DirectoryPath = directoryName,
								EmbeddedPrefix = "",
								IsProcedural = false
							});
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning((object)("[thojyy.cc] Failed to scan ArgonAssets/Skyboxes: " + ex.Message));
			}
		}
		IReadOnlyList<string> readOnlyList = EmbeddedAssetStore.FindResources("ArgonAssets/Skyboxes/", "_ft.png");
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			string path2 = readOnlyList[j];
			string text6 = Path.GetDirectoryName(path2)?.Replace('\\', '/') ?? "ArgonAssets/Skyboxes";
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(path2);
			if (!string.IsNullOrEmpty(fileNameWithoutExtension2) && fileNameWithoutExtension2.EndsWith("_ft", StringComparison.OrdinalIgnoreCase))
			{
				string text7 = fileNameWithoutExtension2.Substring(0, fileNameWithoutExtension2.Length - 3);
				string text8 = ((text6.Length > "ArgonAssets/Skyboxes".Length) ? text6.Substring("ArgonAssets/Skyboxes".Length).TrimStart('/') : "");
				string text9 = (string.IsNullOrEmpty(text8) ? text7 : (text8 + "/" + text7));
				if (!hashSet.Contains(text9) && EmbeddedAssetStore.HasResource(text6 + "/" + text7 + "_bk.png") && EmbeddedAssetStore.HasResource(text6 + "/" + text7 + "_lf.png") && EmbeddedAssetStore.HasResource(text6 + "/" + text7 + "_rt.png") && EmbeddedAssetStore.HasResource(text6 + "/" + text7 + "_up.png") && EmbeddedAssetStore.HasResource(text6 + "/" + text7 + "_dn.png"))
				{
					hashSet.Add(text9);
					string displayName2 = (string.IsNullOrEmpty(text8) ? ChamsRenderer.FormatSkinName(text7) : ChamsRenderer.FormatSkinName(text8));
					panoramas.Add(new T0234
					{
						Key = text9,
						DisplayName = displayName2,
						DirectoryPath = "",
						EmbeddedPrefix = text6,
						IsProcedural = false
					});
				}
			}
		}
		M2653("ProceduralAuroraViolet", "Aurora Violet HD (Built-in)", hashSet);
		M2653("ProceduralCyberNight", "Cyber Night HD (Built-in)", hashSet);
		M2653("ProceduralSunsetSynth", "Sunset Synth HD (Built-in)", hashSet);
		M2653("ProceduralDeepSpace", "Deep Space Nebula HD (Built-in)", hashSet);
		M2653("ProceduralCrimsonEclipse", "Crimson Eclipse HD (Built-in)", hashSet);
	}

	private void M2653(string P_0, string P_1, HashSet<string> P_2)
	{
		if (P_2.Add(P_0))
		{
			panoramas.Add(new T0234
			{
				Key = P_0,
				DisplayName = P_1,
				DirectoryPath = "",
				IsProcedural = true
			});
		}
	}

	public void UpdateTime()
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		if (inSingleplayerWorld && config.IsActive && config.FreezeTime && !config.TimelapseMode)
		{
			if (!F2874)
			{
				F2873 = LightingManager.time;
				F2874 = true;
			}
			if (LightingManager.time != F2873)
			{
				LightingManager.time = F2873;
			}
		}
		else
		{
			F2874 = false;
			if (inSingleplayerWorld && config.IsActive && config.WorldTimeSpeed > 0.05f && LightingManager.cycle != 0)
			{
				F2843 += Time.deltaTime * config.WorldTimeSpeed * 8f;
				uint num = (uint)F2843;
				if (num != 0)
				{
					F2843 -= num;
					LightingManager.time = (LightingManager.time + num) % LightingManager.cycle;
				}
			}
		}
		if (inSingleplayerWorld && config.IsActive && !Mathf.Approximately(config.WorldGravityScale, 1f))
		{
			F2844 = true;
			Physics.gravity = new Vector3(0f, -9.81f * Mathf.Clamp(config.WorldGravityScale, -0.5f, 2.5f), 0f);
		}
		else if (F2844)
		{
			F2844 = false;
			Physics.gravity = new Vector3(0f, -9.81f, 0f);
		}
		if (inSingleplayerWorld && config.IsActive && config.AutoKillZombies && Time.realtimeSinceStartup >= F2875)
		{
			F2875 = Time.realtimeSinceStartup + 0.45f;
			M2720(config.KillRadius, true);
		}
		if (inSingleplayerWorld && config.IsActive)
		{
			M2706();
			return;
		}
		F2872 = false;
		F2871 = 0;
	}

	public void M2655(bool P_0)
	{
		ApplySkybox();
		RefreshWeatherList();
		M2671();
		ApplyHideGrass();
		if (WorldState.InSingleplayerWorld)
		{
			M2707(P_0);
		}
		if ((config.Is3dFxAllowed && (config.WaterColorOverride || config.WaterRainbow)) || F2824)
		{
			M2677();
		}
	}

	public void M2656(bool P_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (P_0)
		{
			M2660();
			M2658(false);
			if (F2844)
			{
				Physics.gravity = new Vector3(0f, -9.81f, 0f);
				F2844 = false;
			}
			M2669();
			M2674();
			M2691();
			M2702();
		}
	}

	public void M2657()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		M2660();
		if (F2762)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Remove((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(M2661));
			F2762 = false;
		}
		if (F2760 != null)
		{
			F2760.Release();
			F2760 = null;
		}
		if (F2844)
		{
			Physics.gravity = new Vector3(0f, -9.81f, 0f);
			F2844 = false;
		}
		M2669();
		M2674();
		M2691();
		M2702();
		M2670();
	}

	private void M2658(bool P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		if (P_0 && !F2762)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Combine((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(M2661));
			F2762 = true;
		}
		else if (!P_0 && F2762)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Remove((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(M2661));
			F2762 = false;
		}
	}

	private void M2659(Camera P_0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		if ((Object)(object)P_0 == (Object)null)
		{
			M2660();
			return;
		}
		if (F2760 == null)
		{
			F2760 = new CommandBuffer
			{
				name = "thojyy_skybox_cmd"
			};
		}
		if ((Object)(object)F2761 != (Object)(object)P_0)
		{
			M2660();
			P_0.AddCommandBuffer((CameraEvent)15, F2760);
			F2761 = P_0;
		}
	}

	private void M2660()
	{
		if ((Object)(object)F2761 != (Object)null && F2760 != null)
		{
			try
			{
				F2761.RemoveCommandBuffer((CameraEvent)15, F2760);
			}
			catch
			{
			}
		}
		F2761 = null;
		if (F2760 != null)
		{
			F2760.Clear();
		}
	}

	private void M2661(Camera P_0)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (F2760 == null)
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if (!config.Is3dFxAllowed || (!config.CustomSkybox && !config.CustomGradSky) || (Object)(object)instance == (Object)null || (Object)(object)P_0 != (Object)(object)instance || (Object)(object)F2758 == (Object)null || F2757 == null)
		{
			F2760.Clear();
			return;
		}
		Matrix4x4 worldToCameraMatrix = P_0.worldToCameraMatrix;
		Matrix4x4 val = worldToCameraMatrix;
		val.SetColumn(3, new Vector4(0f, 0f, 0f, 1f));
		Matrix4x4 projectionMatrix = P_0.projectionMatrix;
		Matrix4x4 val2 = projectionMatrix;
		Vector4 row = projectionMatrix.GetRow(3);
		val2.SetRow(2, row * 0.999998f);
		Quaternion val3 = Quaternion.Euler(0f, Mathf.Repeat(config.SkyboxRotation + F2766, 360f), 0f);
		Matrix4x4 val4 = Matrix4x4.TRS(Vector3.zero, val3, new Vector3(12f, 12f, 12f));
		F2760.Clear();
		F2760.SetViewProjectionMatrices(val, val2);
		for (int i = 0; i < 6; i++)
		{
			Material val5 = F2757[i];
			if ((Object)(object)val5 != (Object)null)
			{
				F2760.DrawMesh(F2758, val4, val5, i, 0);
			}
		}
		F2760.SetViewProjectionMatrices(worldToCameraMatrix, projectionMatrix);
	}

	private void RefreshWeatherList()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Invalid comparison between Unknown and I4
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		if (!config.Is3dFxAllowed || (!config.CustomSkybox && !config.CustomGradSky))
		{
			M2658(false);
			M2660();
			M2669();
			SkyboxStatus = "Disabled (Vanilla)";
			if (config.Is3dFxAllowed && config.SkyColorOverride && !config.PanoramaSkybox)
			{
				M2651();
				Color val = UiTheme.M0468(config.SkyColorPresetIdx);
				Color val2 = Color.Lerp(val, Color.white, 0.18f) * 0.82f;
				val2.a = 1f;
				Color val3 = Color.Lerp(val, Color.black, 0.55f);
				val3.a = 1f;
				F2845?.Invoke(val);
				F2846?.Invoke(val2);
				F2847?.Invoke(val3);
				F2849?.Invoke();
				Material skybox = RenderSettings.skybox;
				if ((Object)(object)skybox != (Object)null)
				{
					if (skybox.HasProperty("_SkyColor"))
					{
						skybox.SetColor("_SkyColor", val);
					}
					if (skybox.HasProperty("_EquatorColor"))
					{
						skybox.SetColor("_EquatorColor", val2);
					}
					if (skybox.HasProperty("_GroundColor"))
					{
						skybox.SetColor("_GroundColor", val3);
					}
					if (skybox.HasProperty("_Tint"))
					{
						skybox.SetColor("_Tint", val * 0.6f);
					}
				}
				object obj = F2776?.GetValue(null);
				Material val4 = (Material)((obj is Material) ? obj : null);
				if ((Object)(object)val4 != (Object)null && (Object)(object)val4 != (Object)(object)skybox)
				{
					if (val4.HasProperty("_SkyColor"))
					{
						val4.SetColor("_SkyColor", val);
					}
					if (val4.HasProperty("_EquatorColor"))
					{
						val4.SetColor("_EquatorColor", val2);
					}
					if (val4.HasProperty("_GroundColor"))
					{
						val4.SetColor("_GroundColor", val3);
					}
				}
				Shader.SetGlobalColor("_SkyHackAmbientEquator", val2);
				Shader.SetGlobalColor("_SkyHackAmbientGround", val3);
				F2795 = true;
			}
			else if (F2795)
			{
				LevelLighting.updateLighting();
				F2795 = false;
			}
			return;
		}
		T0234 t;
		if (config.CustomGradSky)
		{
			string text = (string.IsNullOrEmpty(config.CustomSkyZenithHex) ? "#1B1038" : config.CustomSkyZenithHex);
			string text2 = (string.IsNullOrEmpty(config.CustomSkyHorizonHex) ? "#7C3AED" : config.CustomSkyHorizonHex);
			t = new T0234
			{
				Key = "__CustomGrad_" + text + "_" + text2,
				DisplayName = "Custom Gradient Sky",
				DirectoryPath = "",
				IsProcedural = true
			};
		}
		else
		{
			ScanPanoramas();
			if (panoramas.Count == 0)
			{
				SkyboxStatus = "ArgonAssets/Skyboxes not found";
				return;
			}
			t = GetPanoramaInfo(config.SkyboxName);
		}
		bool flag = !string.Equals(F2754, t.Key, StringComparison.OrdinalIgnoreCase);
		if ((Object)(object)F2758 == (Object)null || (flag && (!config.CustomGradSky || Time.realtimeSinceStartup >= F2771)))
		{
			if (config.CustomGradSky)
			{
				F2771 = Time.realtimeSinceStartup + 0.14f;
			}
			M2665(t);
		}
		if (Mathf.Abs(config.SkyboxAutoSpin) > 0.01f)
		{
			F2766 = Mathf.Repeat(F2766 + Time.unscaledDeltaTime * config.SkyboxAutoSpin, 360f);
		}
		else
		{
			F2766 = 0f;
		}
		float num = Mathf.Clamp(config.SkyboxExposure, 0.15f, 3f);
		Color val5 = ((config.SkyboxTintIdx == 0) ? Color.white : Color.Lerp(Color.white, UiTheme.M0468(config.SkyboxTintIdx), 0.72f));
		Camera instance = MainCamera.instance;
		if ((Object)(object)F2755 != (Object)null)
		{
			Material skybox2 = RenderSettings.skybox;
			if (!F2765 && (Object)(object)skybox2 != (Object)(object)F2755 && ((Object)(object)skybox2 == (Object)null || (((Object)skybox2).hideFlags & 0x3D) == 0))
			{
				F2764 = skybox2;
				F2765 = true;
			}
			Color val6 = new Color(0.5f, 0.5f, 0.5f, 1f);
			Color val7 = ((config.SkyboxTintIdx == 0) ? val6 : Color.Lerp(val6, UiTheme.M0468(config.SkyboxTintIdx) * 0.62f, 0.75f));
			float num2 = Mathf.Repeat(config.SkyboxRotation + F2766, 360f);
			if (!F2832 || !M2676(F2833, val7) || Mathf.Abs(F2835 - num) > 0.002f || Mathf.Abs(F2836 - num2) > 0.01f)
			{
				F2755.SetColor("_Tint", val7);
				F2755.SetFloat("_Exposure", num);
				F2755.SetFloat("_Rotation", num2);
				F2833 = val7;
				F2835 = num;
				F2836 = num2;
			}
			if ((Object)(object)RenderSettings.skybox != (Object)(object)F2755)
			{
				RenderSettings.skybox = F2755;
			}
			if ((Object)(object)instance != (Object)null)
			{
				if ((int)instance.clearFlags != 1)
				{
					instance.clearFlags = (CameraClearFlags)1;
				}
				if ((Object)(object)F2763 == (Object)null || (Object)(object)((Component)F2763).gameObject != (Object)(object)((Component)instance).gameObject)
				{
					F2763 = ((Component)instance).GetComponent<Skybox>() ?? ((Component)instance).gameObject.AddComponent<Skybox>();
				}
				if (!((Behaviour)F2763).enabled)
				{
					((Behaviour)F2763).enabled = true;
				}
				if ((Object)(object)F2763.material != (Object)(object)F2755)
				{
					F2763.material = F2755;
				}
			}
		}
		if (F2757 != null && (Object)(object)F2758 != (Object)null)
		{
			Color val8 = new Color(val5.r * num, val5.g * num, val5.b * num, 1f);
			if (!F2832 || !M2676(F2834, val8))
			{
				F2834 = val8;
				for (int i = 0; i < F2757.Length; i++)
				{
					if ((Object)(object)F2757[i] != (Object)null)
					{
						if (F2757[i].HasProperty("_Color"))
						{
							F2757[i].SetColor("_Color", val8);
						}
						if (F2757[i].HasProperty("_TintColor"))
						{
							F2757[i].SetColor("_TintColor", val8 * 0.5f);
						}
					}
				}
			}
			F2832 = true;
			M2659(instance);
			M2658(true);
		}
		else if ((Object)(object)F2755 != (Object)null)
		{
			F2832 = true;
		}
		bool flag2 = config.WorldColorizerEnabled && config.WorldColEnabled != null && config.WorldColEnabled.Length > 9 && config.WorldColEnabled[9];
		if (config.SkyboxSyncAtmosphere && !config.SilentHillMode && !flag2)
		{
			if (!F2768)
			{
				F2769 = RenderSettings.fogColor;
				F2770 = RenderSettings.ambientLight;
				F2768 = true;
			}
			Color val9 = new Color(Mathf.Clamp01(F2767.r * val5.r * Mathf.Lerp(1f, num, 0.55f)), Mathf.Clamp01(F2767.g * val5.g * Mathf.Lerp(1f, num, 0.55f)), Mathf.Clamp01(F2767.b * val5.b * Mathf.Lerp(1f, num, 0.55f)), 1f);
			if (!config.NoFog)
			{
				RenderSettings.fogColor = Color.Lerp(F2769, val9, 0.78f);
			}
			if (!config.Fullbright && !config.WorldAmbientOverride)
			{
				RenderSettings.ambientLight = Color.Lerp(F2770, val9 * 0.85f, 0.42f);
			}
		}
		else if (F2768)
		{
			RenderSettings.fogColor = F2769;
			if (!config.Fullbright && !config.WorldAmbientOverride)
			{
				RenderSettings.ambientLight = F2770;
			}
			F2768 = false;
			if (!config.NoFog && !config.CustomFog && !config.Fullbright && !config.WorldAmbientOverride && !config.SilentHillMode)
			{
				try
				{
					LevelLighting.updateLighting();
				}
				catch
				{
				}
			}
		}
		string skyboxStatus;
		if (F2757 == null)
		{
			skyboxStatus = "Shader Unavailable";
		}
		else
		{
			Shader f = F2759;
			skyboxStatus = "HD Dome Active (" + (((f != null) ? ((Object)f).name : null) ?? "OK") + ")";
		}
		SkyboxStatus = skyboxStatus;
	}

	private T0234 GetPanoramaInfo(string P_0)
	{
		ScanPanoramas();
		if (panoramas.Count == 0)
		{
			return default;
		}
		if (string.IsNullOrEmpty(P_0))
		{
			return panoramas[0];
		}
		for (int i = 0; i < panoramas.Count; i++)
		{
			if (string.Equals(panoramas[i].Key, P_0, StringComparison.OrdinalIgnoreCase))
			{
				return panoramas[i];
			}
		}
		for (int j = 0; j < panoramas.Count; j++)
		{
			if (panoramas[j].Key.IndexOf(P_0, StringComparison.OrdinalIgnoreCase) >= 0 || panoramas[j].DisplayName.IndexOf(P_0, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return panoramas[j];
			}
		}
		return panoramas[0];
	}

	private static Shader M2664()
	{
		string[] array = new string[5] { "Unlit/Texture", "Sprites/Default", "Particles/Standard Unlit", "Particles/Alpha Blended", "UI/Default" };
		for (int i = 0; i < array.Length; i++)
		{
			Shader val = Shader.Find(array[i]);
			if ((Object)(object)val != (Object)null && val.isSupported)
			{
				return val;
			}
		}
		Shader[] array2 = Resources.FindObjectsOfTypeAll<Shader>();
		for (int j = 0; j < array.Length; j++)
		{
			for (int k = 0; k < array2.Length; k++)
			{
				if ((Object)(object)array2[k] != (Object)null && array2[k].isSupported && string.Equals(((Object)array2[k]).name, array[j], StringComparison.OrdinalIgnoreCase))
				{
					return array2[k];
				}
			}
		}
		return null;
	}

	private void M2665(T0234 P_0)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		M2670();
		F2832 = false;
		Nullable val = null;
		Nullable val2 = null;
		if (P_0.Key.StartsWith("__CustomGrad_", StringComparison.Ordinal))
		{
			if (!UiTheme.M0470(config.CustomSkyZenithHex, out var value))
			{
				value = new Color(0.11f, 0.06f, 0.22f);
			}
			if (!UiTheme.M0470(config.CustomSkyHorizonHex, out var val3))
			{
				val3 = new Color(0.49f, 0.23f, 0.93f);
			}
			val = value;
			val2 = val3;
			F2767 = val3;
		}
		string fileName = Path.GetFileName(P_0.Key);
		for (int i = 0; i < 6; i++)
		{
			byte[] array;
			if (P_0.IsProcedural)
			{
				F2756[i] = M2668(P_0.Key, i, val, val2, out var f);
				if (i == 0 && !val2.HasValue)
				{
					F2767 = f;
				}
			}
			else if (!string.IsNullOrEmpty(P_0.DirectoryPath))
			{
				string text = Path.Combine(P_0.DirectoryPath, fileName + F2879[i].suffix + ".png");
				F2756[i] = EmbeddedAssetStore.LoadTextureFromFile(text, (FilterMode)1, (TextureWrapMode)1);
				if (i == 0 && (Object)(object)F2756[i] != (Object)null)
				{
					F2767 = M2666(F2756[i]);
				}
			}
			else if (!string.IsNullOrEmpty(P_0.EmbeddedPrefix) && EmbeddedAssetStore.TryReadResource(P_0.EmbeddedPrefix + "/" + fileName + F2879[i].suffix + ".png", out array))
			{
				F2756[i] = EmbeddedAssetStore.DecodeTexture(array, (FilterMode)1, (TextureWrapMode)1);
				if (i == 0 && (Object)(object)F2756[i] != (Object)null)
				{
					F2767 = M2666(F2756[i]);
				}
			}
			if ((Object)(object)F2756[i] != (Object)null)
			{
				((Texture)F2756[i]).anisoLevel = 4;
				((Object)F2756[i]).name = "thojyy_sky_" + P_0.Key + F2879[i].suffix;
			}
		}
		Shader val4 = Shader.Find("Skybox/6 Sided");
		if ((Object)(object)val4 != (Object)null && val4.isSupported)
		{
			Material val5 = new Material(val4)
			{
				hideFlags = (HideFlags)61
			};
			for (int j = 0; j < 6; j++)
			{
				if ((Object)(object)F2756[j] != (Object)null)
				{
					val5.SetTexture(F2879[j].shaderProp, (Texture)(object)F2756[j]);
				}
			}
			F2755 = val5;
		}
		F2759 = M2664();
		if ((Object)(object)F2759 != (Object)null)
		{
			F2758 = M2667(24);
			F2757 = new Material[6];
			for (int k = 0; k < 6; k++)
			{
				Material val6 = new Material(F2759)
				{
					hideFlags = (HideFlags)61
				};
				val6.mainTexture = (Texture)(object)F2756[k];
				if (val6.HasProperty("_Mode"))
				{
					val6.SetFloat("_Mode", 0f);
				}
				if (val6.HasProperty("_ZWrite"))
				{
					val6.SetInt("_ZWrite", 0);
				}
				if (val6.HasProperty("_Cull"))
				{
					val6.SetInt("_Cull", 0);
				}
				if (val6.HasProperty("_RendererColor"))
				{
					val6.SetColor("_RendererColor", Color.white);
				}
				if (val6.HasProperty("_Flip"))
				{
					val6.SetVector("_Flip", Vector4.one);
				}
				F2757[k] = val6;
			}
		}
		F2754 = P_0.Key;
	}

	private static Color M2666(Texture2D P_0)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)P_0 != (Object)null && ((Texture)P_0).isReadable)
			{
				int num = Mathf.Clamp(Mathf.RoundToInt((float)((Texture)P_0).height * 0.42f), 0, ((Texture)P_0).height - 1);
				Color pixel = P_0.GetPixel(((Texture)P_0).width / 4, num);
				Color pixel2 = P_0.GetPixel(((Texture)P_0).width / 2, num);
				Color pixel3 = P_0.GetPixel(((Texture)P_0).width * 3 / 4, num);
				return (pixel + pixel2 + pixel3) * (1f / 3f);
			}
		}
		catch
		{
		}
		return new Color(0.24f, 0.28f, 0.38f, 1f);
	}

	private static Mesh M2667(int P_0)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		int num = P_0 + 1;
		int num2 = num * num;
		Vector3[] array = new Vector3[6 * num2];
		Vector2[] array2 = new Vector2[6 * num2];
		for (int i = 0; i < 6; i++)
		{
			int num3 = i * num2;
			for (int j = 0; j < num; j++)
			{
				float num4 = (float)j / (float)P_0;
				for (int k = 0; k < num; k++)
				{
					float num5 = (float)k / (float)P_0;
					Vector3 val = i switch
					{
						0 => new Vector3(num5 * 2f - 1f, num4 * 2f - 1f, 1f), 
						1 => new Vector3(1f, num4 * 2f - 1f, 1f - num5 * 2f), 
						2 => new Vector3(1f - num5 * 2f, num4 * 2f - 1f, -1f), 
						3 => new Vector3(-1f, num4 * 2f - 1f, num5 * 2f - 1f), 
						4 => new Vector3(num4 * 2f - 1f, 1f, num5 * 2f - 1f), 
						_ => new Vector3(1f - num4 * 2f, -1f, num5 * 2f - 1f), 
					};
					int num6 = num3 + j * num + k;
					array[num6] = val.normalized;
					array2[num6] = new Vector2(num5, num4);
				}
			}
		}
		Mesh val2 = new Mesh
		{
			name = "thojyy_skydome_mesh_hd",
			subMeshCount = 6,
			hideFlags = (HideFlags)61
		};
		val2.vertices = array;
		val2.uv = array2;
		Color32[] array3 = new Color32[array.Length];
		for (int l = 0; l < array3.Length; l++)
		{
			array3[l] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		val2.colors32 = array3;
		int[] array4 = new int[P_0 * P_0 * 6];
		for (int m = 0; m < 6; m++)
		{
			int num7 = m * num2;
			int num8 = 0;
			for (int n = 0; n < P_0; n++)
			{
				for (int num9 = 0; num9 < P_0; num9++)
				{
					int num10 = num7 + n * num + num9;
					int num11 = num10 + 1;
					int num12 = num10 + num;
					int num13 = num12 + 1;
					array4[num8++] = num10;
					array4[num8++] = num12;
					array4[num8++] = num13;
					array4[num8++] = num10;
					array4[num8++] = num13;
					array4[num8++] = num11;
				}
			}
			val2.SetTriangles(array4, m, false);
		}
		val2.bounds = new Bounds(Vector3.zero, Vector3.one * 25000f);
		return val2;
	}

	private static Texture2D M2668(string P_0, int P_1, Nullable P_2, Nullable P_3, out Color P_4)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(256, 256, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color val2;
		Color val3;
		Color val4;
		Color val5;
		Color val6;
		if (P_2.HasValue && P_3.HasValue)
		{
			val2 = P_2.Value;
			val3 = P_3.Value;
			val4 = Color.Lerp(val3, val2, 0.52f);
			val5 = Color.Lerp(val3, Color.black, 0.78f);
			val6 = Color.Lerp(val3, Color.white, 0.25f);
		}
		else if (string.Equals(P_0, "ProceduralSunsetSynth", StringComparison.OrdinalIgnoreCase))
		{
			val2 = new Color(0.08f, 0.03f, 0.2f);
			val4 = new Color(0.42f, 0.12f, 0.44f);
			val3 = new Color(0.98f, 0.38f, 0.32f);
			val5 = new Color(0.07f, 0.03f, 0.11f);
			val6 = new Color(1f, 0.8f, 0.32f);
		}
		else if (string.Equals(P_0, "ProceduralDeepSpace", StringComparison.OrdinalIgnoreCase))
		{
			val2 = new Color(0.01f, 0.015f, 0.055f);
			val4 = new Color(0.04f, 0.06f, 0.16f);
			val3 = new Color(0.09f, 0.16f, 0.34f);
			val5 = new Color(0.01f, 0.01f, 0.03f);
			val6 = new Color(0.44f, 0.74f, 1f);
		}
		else if (string.Equals(P_0, "ProceduralAuroraViolet", StringComparison.OrdinalIgnoreCase))
		{
			val2 = new Color(0.04f, 0.02f, 0.12f);
			val4 = new Color(0.16f, 0.07f, 0.34f);
			val3 = new Color(0.48f, 0.22f, 0.86f);
			val5 = new Color(0.03f, 0.02f, 0.08f);
			val6 = new Color(0.26f, 0.94f, 0.78f);
		}
		else if (string.Equals(P_0, "ProceduralCrimsonEclipse", StringComparison.OrdinalIgnoreCase))
		{
			val2 = new Color(0.05f, 0.01f, 0.03f);
			val4 = new Color(0.22f, 0.03f, 0.08f);
			val3 = new Color(0.76f, 0.12f, 0.2f);
			val5 = new Color(0.04f, 0.01f, 0.02f);
			val6 = new Color(1f, 0.42f, 0.24f);
		}
		else
		{
			val2 = new Color(0.02f, 0.04f, 0.14f);
			val4 = new Color(0.07f, 0.18f, 0.4f);
			val3 = new Color(0.14f, 0.56f, 0.86f);
			val5 = new Color(0.02f, 0.03f, 0.08f);
			val6 = new Color(0.84f, 0.3f, 0.96f);
		}
		P_4 = val3;
		bool flag = val2.r * 0.299f + val2.g * 0.587f + val2.b * 0.114f < 0.3f;
		Vector3 val7 = new Vector3(0.38f, 0.22f, 0.89f);
		Vector3 normalized = val7.normalized;
		Color32[] array = new Color32[65536];
		for (int i = 0; i < 256; i++)
		{
			float num = ((float)i + 0.5f) / 256f * 2f - 1f;
			for (int j = 0; j < 256; j++)
			{
				float num2 = ((float)j + 0.5f) / 256f * 2f - 1f;
				val7 = P_1 switch
				{
					0 => new Vector3(num2, num, 1f), 
					1 => new Vector3(1f, num, 0f - num2), 
					2 => new Vector3(0f - num2, num, -1f), 
					3 => new Vector3(-1f, num, num2), 
					4 => new Vector3(num, 1f, num2), 
					_ => new Vector3(0f - num, -1f, num2), 
				};
				Vector3 val8 = val7;
				val8.Normalize();
				Color val9;
				if (val8.y >= 0f)
				{
					float num3 = Mathf.Clamp01(val8.y);
					val9 = ((!(num3 < 0.38f)) ? Color.Lerp(val4, val2, Mathf.Pow((num3 - 0.38f) / 0.62f, 0.78f)) : Color.Lerp(val3, val4, Mathf.SmoothStep(0f, 1f, num3 / 0.38f)));
				}
				else
				{
					val9 = Color.Lerp(val3, val5, Mathf.Pow(Mathf.Clamp01(0f - val8.y), 0.55f));
				}
				if (val8.y > -0.05f && !P_2.HasValue)
				{
					float num4 = Mathf.Sin(val8.x * 3.6f + val8.z * 2.7f) * 0.5f + Mathf.Cos(val8.x * 6.2f - val8.z * 4.4f) * 0.25f;
					float num5 = Mathf.Exp((0f - Mathf.Abs(val8.y - (0.28f + num4 * 0.1f))) * 7.5f) * Mathf.Clamp01(0.55f + num4);
					val9 = Color.Lerp(val9, val6, num5 * 0.36f);
				}
				float num6 = Vector3.Dot(val8, normalized);
				if (num6 > 0.85f)
				{
					float num7 = Mathf.Pow(Mathf.Clamp01((num6 - 0.85f) / 0.15f), 2.4f);
					val9 = Color.Lerp(val9, Color.Lerp(val6, Color.white, 0.55f), num7 * 0.68f);
					if (num6 > 0.9965f)
					{
						val9 = Color.Lerp(val9, Color.white, 0.92f);
					}
				}
				if (flag && val8.y > 0.04f)
				{
					uint num8 = (uint)(((j + P_1 * 313) * 747796405) ^ (int)((i + P_1 * 173) * -1403630843L));
					num8 = ((num8 >> 16) ^ num8) * 2246822519u;
					uint num9 = num8 & 0x3FF;
					float num10 = Mathf.Clamp01((val8.y - 0.04f) * 3.5f);
					if (num9 == 1023)
					{
						val9 = Color.Lerp(val9, Color.white, 0.92f * num10);
					}
					else if (num9 >= 1019)
					{
						val9 = Color.Lerp(val9, new Color(0.82f, 0.88f, 1f), 0.55f * num10);
					}
				}
				float num11 = ((float)((j * 3 + i * 5) & 7) - 3.5f) * 0.0025490194f;
				val9.r = Mathf.Clamp01(val9.r + num11);
				val9.g = Mathf.Clamp01(val9.g + num11);
				val9.b = Mathf.Clamp01(val9.b + num11);
				val9.a = 1f;
				array[i * 256 + j] = Color32.op_Implicit(val9);
			}
		}
		val.SetPixels32(array);
		val.Apply(false, false);
		return val;
	}

	private void M2669()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		F2832 = false;
		if (F2760 != null)
		{
			F2760.Clear();
		}
		if ((Object)(object)F2763 != (Object)null)
		{
			((Behaviour)F2763).enabled = false;
		}
		if (F2768)
		{
			RenderSettings.fogColor = F2769;
			if (!config.Fullbright && !config.WorldAmbientOverride)
			{
				RenderSettings.ambientLight = F2770;
			}
			F2768 = false;
		}
		if (F2765)
		{
			if ((Object)(object)F2764 != (Object)null && (((Object)F2764).hideFlags & 0x3D) == 0)
			{
				RenderSettings.skybox = F2764;
			}
			else
			{
				LevelLighting.updateLighting();
			}
			F2765 = false;
		}
		if (F2795)
		{
			LevelLighting.updateLighting();
			F2795 = false;
		}
	}

	private void M2670()
	{
		M2660();
		if ((Object)(object)F2758 != (Object)null)
		{
			Object.Destroy((Object)(object)F2758);
			F2758 = null;
		}
		if (F2757 != null)
		{
			for (int i = 0; i < F2757.Length; i++)
			{
				if ((Object)(object)F2757[i] != (Object)null)
				{
					Object.Destroy((Object)(object)F2757[i]);
				}
			}
			F2757 = null;
		}
		if ((Object)(object)F2755 != (Object)null)
		{
			Object.Destroy((Object)(object)F2755);
			F2755 = null;
		}
		for (int j = 0; j < F2756.Length; j++)
		{
			if ((Object)(object)F2756[j] != (Object)null)
			{
				Object.Destroy((Object)(object)F2756[j]);
				F2756[j] = null;
			}
		}
		F2754 = null;
	}

	private void M2671()
	{
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.Is3dFxAllowed && config.SilentHillMode;
		if (flag)
		{
			F2774 = false;
		}
		else if (config.Is3dFxAllowed && (config.Fullbright || config.WorldAmbientOverride))
		{
			if (!F2774)
			{
				F2772 = RenderSettings.ambientMode;
				F2773 = RenderSettings.ambientLight;
				F2774 = true;
			}
			if ((int)RenderSettings.ambientMode != 3)
			{
				RenderSettings.ambientMode = (AmbientMode)3;
			}
			Color val = (Color)((config.Fullbright && !config.WorldAmbientOverride) ? new Color(0.86f, 0.89f, 0.94f, 1f) : (UiTheme.M0468(config.WorldAmbientColorIdx) * Mathf.Clamp(config.WorldAmbientIntensity, 0.1f, 3f)));
			if (!M2676(RenderSettings.ambientLight, val))
			{
				RenderSettings.ambientLight = val;
			}
		}
		else if (F2774)
		{
			RenderSettings.ambientMode = F2772;
			RenderSettings.ambientLight = F2773;
			F2774 = false;
		}
		if (F2775 == null)
		{
			F2775 = typeof(LevelLighting).GetField("sunLight", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		object obj = F2775?.GetValue(null);
		Light val2 = (Light)((obj is Light) ? obj : null);
		bool flag2 = config.Is3dFxAllowed && (config.WorldSunOverride || config.DisableShadows || config.WorldShadowStrengthOverride || config.WorldSunPitchOverride || config.WorldAzimuthOverride);
		if ((Object)(object)val2 != (Object)null)
		{
			if (flag2)
			{
				if ((Object)(object)F2785 != (Object)(object)val2)
				{
					F2785 = val2;
					F2781 = val2.color;
					F2782 = val2.intensity;
					F2783 = val2.shadows;
					F2784 = val2.shadowStrength;
				}
				if (config.WorldSunOverride)
				{
					val2.color = UiTheme.M0468(config.WorldSunColorIdx);
					val2.intensity = Mathf.Clamp(config.WorldSunIntensity, 0f, 4f);
				}
				if (config.DisableShadows)
				{
					val2.shadows = (LightShadows)0;
				}
				else
				{
					if ((Object)(object)F2785 == (Object)(object)val2)
					{
						val2.shadows = F2783;
					}
					if (config.WorldShadowStrengthOverride)
					{
						val2.shadowStrength = Mathf.Clamp01(config.WorldShadowStrength);
					}
					else if ((Object)(object)F2785 == (Object)(object)val2)
					{
						val2.shadowStrength = F2784;
					}
				}
				if ((config.WorldSunPitchOverride || config.WorldAzimuthOverride) && (Object)(object)LevelLighting.sun != (Object)null)
				{
					float num = (config.WorldSunPitchOverride ? Mathf.Clamp(config.WorldSunPitch, -15f, 90f) : LevelLighting.sun.eulerAngles.x);
					float num2 = (config.WorldAzimuthOverride ? Mathf.Repeat(config.WorldAzimuthAngle, 360f) : LevelLighting.azimuth);
					LevelLighting.sun.rotation = Quaternion.Euler(num, num2, 0f);
					object obj2 = F2776?.GetValue(null);
					Material val3 = (Material)((obj2 is Material) ? obj2 : null);
					if ((Object)(object)val3 != (Object)null)
					{
						val3.SetVector("_SunDirection", Vector4.op_Implicit(LevelLighting.sun.forward));
						val3.SetVector("_MoonDirection", Vector4.op_Implicit(-LevelLighting.sun.forward));
					}
				}
			}
			else if ((Object)(object)F2785 == (Object)(object)val2)
			{
				val2.color = F2781;
				val2.intensity = F2782;
				val2.shadows = F2783;
				val2.shadowStrength = F2784;
				F2785 = null;
			}
		}
		if (config.Is3dFxAllowed && config.WorldReflectionOverride)
		{
			if (!F2787)
			{
				F2788 = RenderSettings.reflectionIntensity;
				F2787 = true;
			}
			RenderSettings.reflectionIntensity = Mathf.Clamp(config.WorldReflectionIntensity, 0f, 2.5f);
		}
		else if (F2787)
		{
			RenderSettings.reflectionIntensity = F2788;
			F2787 = false;
		}
		if (config.Is3dFxAllowed && config.WorldStarsBoost)
		{
			F2789 = true;
			object obj3 = F2776?.GetValue(null);
			Material val4 = (Material)((obj3 is Material) ? obj3 : null);
			if ((Object)(object)val4 != (Object)null)
			{
				val4.EnableKeyword("WITH_STARS");
				if (val4.HasProperty("_StarsCutoff"))
				{
					val4.SetFloat("_StarsCutoff", -0.25f);
				}
			}
		}
		else if (F2789)
		{
			F2789 = false;
			try
			{
				LevelLighting.updateLighting();
			}
			catch
			{
			}
		}
		if (flag)
		{
			F2794 = false;
			M2673();
		}
		else if (config.Is3dFxAllowed && (config.NoFog || config.CustomFog || config.ClearUnderwater))
		{
			if (!F2794)
			{
				F2790 = RenderSettings.fog;
				F2791 = RenderSettings.fogMode;
				F2792 = RenderSettings.fogColor;
				F2793 = RenderSettings.fogDensity;
				F2794 = true;
			}
			if (config.NoFog)
			{
				if (RenderSettings.fog)
				{
					RenderSettings.fog = false;
				}
				if (Mathf.Abs(Shader.GetGlobalFloat("_AtmosphericFog")) > 0.001f)
				{
					M2651();
					F2848?.Invoke(0f);
					Shader.SetGlobalFloat("_AtmosphericFog", 0f);
				}
			}
			else if (config.CustomFog)
			{
				if (!RenderSettings.fog)
				{
					RenderSettings.fog = true;
				}
				if ((int)RenderSettings.fogMode != 3)
				{
					RenderSettings.fogMode = (FogMode)3;
				}
				Color val5 = UiTheme.M0468(config.CustomFogColorIdx);
				if (!M2676(RenderSettings.fogColor, val5))
				{
					RenderSettings.fogColor = val5;
				}
				float num3 = Mathf.Clamp(config.CustomFogDensity, 0.0002f, 0.06f);
				if (Mathf.Abs(RenderSettings.fogDensity - num3) > 5E-05f)
				{
					RenderSettings.fogDensity = num3;
				}
				if (Mathf.Abs(Shader.GetGlobalFloat("_AtmosphericFog")) > 0.001f)
				{
					M2651();
					F2848?.Invoke(0f);
					Shader.SetGlobalFloat("_AtmosphericFog", 0f);
				}
			}
			else if (config.ClearUnderwater)
			{
				Camera instance = MainCamera.instance;
				if ((Object)(object)instance != (Object)null && WaterUtility.isPointUnderwater(((Component)instance).transform.position))
				{
					if (RenderSettings.fog)
					{
						RenderSettings.fog = false;
					}
					if (Mathf.Abs(Shader.GetGlobalFloat("_AtmosphericFog")) > 0.001f)
					{
						M2651();
						F2848?.Invoke(0f);
						Shader.SetGlobalFloat("_AtmosphericFog", 0f);
					}
				}
				else
				{
					M2672();
				}
			}
			if (config.ClearUnderwater)
			{
				if ((Object)(object)LevelLighting.bubbles != (Object)null && ((Component)LevelLighting.bubbles).gameObject.activeSelf)
				{
					((Component)LevelLighting.bubbles).gameObject.SetActive(false);
					F2796 = true;
				}
			}
			else
			{
				M2673();
			}
		}
		else
		{
			M2672();
			M2673();
		}
	}

	private void M2672()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!F2794)
		{
			return;
		}
		RenderSettings.fog = F2790;
		RenderSettings.fogMode = F2791;
		RenderSettings.fogColor = F2792;
		RenderSettings.fogDensity = F2793;
		F2794 = false;
		if (config.SilentHillMode || (config.IsActive && (config.CustomSkybox || config.CustomGradSky) && config.SkyboxSyncAtmosphere))
		{
			return;
		}
		try
		{
			LevelLighting.updateLighting();
		}
		catch
		{
		}
	}

	private void M2673()
	{
		if (F2796)
		{
			if ((Object)(object)LevelLighting.bubbles != (Object)null)
			{
				((Component)LevelLighting.bubbles).gameObject.SetActive(true);
			}
			F2796 = false;
		}
	}

	private void M2674()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (F2774)
		{
			RenderSettings.ambientMode = F2772;
			RenderSettings.ambientLight = F2773;
			F2774 = false;
		}
		if ((Object)(object)F2785 != (Object)null)
		{
			F2785.color = F2781;
			F2785.intensity = F2782;
			F2785.shadows = F2783;
			F2785.shadowStrength = F2784;
			F2785 = null;
		}
		if (F2787)
		{
			RenderSettings.reflectionIntensity = F2788;
			F2787 = false;
		}
		F2789 = false;
		M2672();
		M2673();
	}

	private void ApplySkybox()
	{
		M2651();
		bool is3dFxAllowed = config.Is3dFxAllowed;
		if (is3dFxAllowed && config.WorldVisualTimeOverride)
		{
			float num = Mathf.Clamp(config.WorldVisualTime, 0f, 0.999f);
			if (!F2786 || Mathf.Abs(LevelLighting.time - num) > 0.002f)
			{
				LevelLighting.time = num;
				F2786 = true;
			}
		}
		else if (F2786)
		{
			F2786 = false;
			float time = ((LightingManager.cycle != 0) ? Mathf.Clamp01((float)LightingManager.time / (float)LightingManager.cycle) : 0.25f);
			try
			{
				LevelLighting.time = time;
			}
			catch
			{
			}
		}
		if (is3dFxAllowed && (config.WorldSeaLevelOverride || config.WorldSnowLevelOverride || config.WorldAzimuthOverride))
		{
			if (!F2797)
			{
				F2798 = LevelLighting.seaLevel;
				F2799 = LevelLighting.snowLevel;
				F2800 = LevelLighting.azimuth;
				F2797 = true;
			}
			if (WorldState.InSingleplayerWorld && config.WorldSeaLevelOverride)
			{
				float num2 = Mathf.Clamp01(F2798 + config.WorldSeaLevelOffset);
				if (!Mathf.Approximately(LevelLighting.seaLevel, num2))
				{
					LevelLighting.seaLevel = num2;
					F2780?.Invoke(null, null);
					M2683(num2, false);
				}
			}
			else
			{
				LevelLighting.seaLevel = F2798;
				M2683(F2798, true);
			}
			if (config.WorldSnowLevelOverride)
			{
				float num3 = (LevelLighting.snowLevel = Mathf.Clamp01(config.WorldSnowLevel));
				LevelInfo info = Level.info;
				if (((info != null) ? info.configData : null) != null)
				{
					if (!F2802)
					{
						F2801 = Level.info.configData.Use_Legacy_Snow_Height;
						F2802 = true;
					}
					Level.info.configData.Use_Legacy_Snow_Height = true;
				}
				if ((config.WorldColorizerEnabled && config.WorldColEnabled != null && config.WorldColEnabled.Length != 0 && config.WorldColEnabled[0]) || config.SeasonPreset > 0)
				{
					M2686();
					F2803 = -999f;
				}
				else if (Mathf.Abs(F2803 - num3) > 0.008f)
				{
					F2803 = num3;
					M2684(num3);
				}
			}
			else
			{
				LevelLighting.snowLevel = F2799;
				M2687();
			}
			LevelLighting.azimuth = (config.WorldAzimuthOverride ? Mathf.Repeat(config.WorldAzimuthAngle, 360f) : F2800);
		}
		else if (F2797)
		{
			LevelLighting.seaLevel = F2798;
			F2780?.Invoke(null, null);
			M2683(F2798, true);
			LevelLighting.snowLevel = F2799;
			M2687();
			LevelLighting.azimuth = F2800;
			F2797 = false;
		}
		if (is3dFxAllowed && config.WorldAuroraOverride)
		{
			if (!F2816)
			{
				F2817 = ((F2778 != null) ? ((float)F2778.GetValue(null)) : 0f);
				F2818 = ((F2779 != null) ? ((float)F2779.GetValue(null)) : 0f);
				F2816 = true;
			}
			float num5 = Mathf.Clamp(config.WorldAuroraIntensity, 0f, 3f);
			F2778?.SetValue(null, num5);
			F2779?.SetValue(null, num5);
			object obj2 = F2776?.GetValue(null);
			Material val = (Material)((obj2 is Material) ? obj2 : null);
			if ((Object)(object)val != (Object)null)
			{
				val.EnableKeyword("WITH_AURORA_BOREALIS");
				if (val.HasProperty("_AuroraBorealisIntensity"))
				{
					val.SetFloat("_AuroraBorealisIntensity", num5);
				}
			}
			Material skybox = RenderSettings.skybox;
			if ((Object)(object)skybox != (Object)null && (Object)(object)skybox != (Object)(object)val && skybox.HasProperty("_AuroraBorealisIntensity"))
			{
				skybox.EnableKeyword("WITH_AURORA_BOREALIS");
				skybox.SetFloat("_AuroraBorealisIntensity", num5);
			}
			M2688(num5);
		}
		else if (F2816)
		{
			F2778?.SetValue(null, F2817);
			F2779?.SetValue(null, F2818);
			object obj3 = F2776?.GetValue(null);
			Material val2 = (Material)((obj3 is Material) ? obj3 : null);
			if ((Object)(object)val2 != (Object)null && val2.HasProperty("_AuroraBorealisIntensity"))
			{
				val2.SetFloat("_AuroraBorealisIntensity", F2818);
			}
			M2690();
			F2816 = false;
		}
		if (is3dFxAllowed && config.HideClouds)
		{
			F2822 = true;
			if (Shader.IsKeywordEnabled("WITH_CLOUDS"))
			{
				Shader.DisableKeyword("WITH_CLOUDS");
			}
			M2651();
			object obj4 = F2776?.GetValue(null);
			Material val3 = (Material)((obj4 is Material) ? obj4 : null);
			if ((Object)(object)val3 != (Object)null && val3.IsKeywordEnabled("WITH_CLOUDS"))
			{
				val3.DisableKeyword("WITH_CLOUDS");
			}
			if (F2777?.GetValue(null) is Array { Length: >0 } array)
			{
				for (int i = 0; i < array.Length; i++)
				{
					object value = array.GetValue(i);
					if (value == null)
					{
						continue;
					}
					ParticleSystem val4 = (ParticleSystem)((value is ParticleSystem) ? value : null);
					if ((Object)(object)val4 == (Object)null)
					{
						if (F2837 == null)
						{
							F2837 = value.GetType().GetField("particleSystem", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						}
						if (F2837 != null)
						{
							object value2 = F2837.GetValue(value);
							val4 = (ParticleSystem)((value2 is ParticleSystem) ? value2 : null);
						}
					}
					if ((Object)(object)val4 != (Object)null)
					{
						if (val4.isPlaying || val4.particleCount > 0)
						{
							val4.Stop(true);
							val4.Clear(true);
						}
						continue;
					}
					Component val5 = (Component)((value is Component) ? value : null);
					if (val5 != null && (Object)(object)val5 != (Object)null)
					{
						if (F2838 == null)
						{
							F2838 = ((object)val5).GetType().GetMethod("Stop", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(bool) }, null);
						}
						if (F2839 == null)
						{
							F2839 = ((object)val5).GetType().GetMethod("Clear", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(bool) }, null);
						}
						F2838?.Invoke(val5, F2840);
						F2839?.Invoke(val5, F2840);
					}
				}
			}
		}
		else if (F2822)
		{
			F2822 = false;
			if (!config.IsActive || !config.RemoverMaster || !config.RemCloudsAndLights)
			{
				if (!Shader.IsKeywordEnabled("WITH_CLOUDS"))
				{
					Shader.EnableKeyword("WITH_CLOUDS");
				}
				M2651();
				object obj5 = F2776?.GetValue(null);
				Material val6 = (Material)((obj5 is Material) ? obj5 : null);
				if ((Object)(object)val6 != (Object)null && !val6.IsKeywordEnabled("WITH_CLOUDS"))
				{
					val6.EnableKeyword("WITH_CLOUDS");
				}
			}
		}
		bool flag = is3dFxAllowed && config.HideWaterSurface;
		if (flag && !F2823)
		{
			F2823 = true;
			WaterVolume[] array2 = Object.FindObjectsOfType<WaterVolume>();
			F2841.Clear();
			F2842.Clear();
			if (array2 != null)
			{
				foreach (WaterVolume val7 in array2)
				{
					if (!((Object)(object)val7 == (Object)null))
					{
						F2841[((Object)val7).GetInstanceID()] = val7.isSurfaceVisible;
						val7.isSurfaceVisible = false;
					}
				}
			}
			object obj6 = F2850?.GetValue(null);
			Transform val8 = (Transform)((obj6 is Transform) ? obj6 : null);
			if ((Object)(object)val8 != (Object)null)
			{
				Renderer[] componentsInChildren = ((Component)val8).GetComponentsInChildren<Renderer>(true);
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					if (!((Object)(object)componentsInChildren[k] == (Object)null))
					{
						F2842[((Object)componentsInChildren[k]).GetInstanceID()] = new KeyValuePair<Renderer, bool>(componentsInChildren[k], componentsInChildren[k].enabled);
						componentsInChildren[k].enabled = false;
					}
				}
			}
			MeshRenderer[] array3 = Object.FindObjectsOfType<MeshRenderer>();
			foreach (MeshRenderer val9 in array3)
			{
				if (!((Object)(object)val9 == (Object)null) && !((Object)((Component)val9).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal) && ((Component)val9).gameObject.layer == 4)
				{
					int instanceID = ((Object)val9).GetInstanceID();
					if (!F2842.ContainsKey(instanceID))
					{
						F2842[instanceID] = new KeyValuePair<Renderer, bool>((Renderer)(object)val9, ((Renderer)val9).enabled);
					}
					((Renderer)val9).enabled = false;
				}
			}
		}
		else if (!flag && F2823)
		{
			M2680();
		}
		Camera instance = MainCamera.instance;
		bool flag2 = is3dFxAllowed && config.RemoverMaster && config.RemCustomDistance;
		if (is3dFxAllowed && config.WorldDrawDistBoost && !flag2)
		{
			if (!F2807)
			{
				F2806 = (((Object)(object)instance != (Object)null) ? instance.farClipPlane : 800f);
				F2808 = LevelObjects.RegularObjectMaxDistance;
				F2809 = LevelObjects.SkyboxObjectMaxDistance;
				F2810 = LevelGround.RegularTreeMaxDistance;
				F2811 = LevelGround.SkyboxTreeMaxDistance;
				F2812 = LevelRoads.RoadMaxDistance;
				F2813 = FoliageSettings.drawDistance;
				F2807 = true;
				LevelObjects.RegularObjectMaxDistance = Mathf.Max(F2808, 1200f);
				LevelObjects.SkyboxObjectMaxDistance = Mathf.Max(F2809, 2400f);
				LevelGround.RegularTreeMaxDistance = Mathf.Max(F2810, 1100f);
				LevelGround.SkyboxTreeMaxDistance = Mathf.Max(F2811, 2400f);
				LevelRoads.RoadMaxDistance = Mathf.Max(F2812, 1800f);
				FoliageSettings.drawDistance = Mathf.Max(F2813, 5);
				ForceInstantLevelLoad();
			}
			if ((Object)(object)instance != (Object)null)
			{
				if (instance.farClipPlane < 2800f)
				{
					instance.farClipPlane = 2800f;
				}
				if ((Object)(object)F2815 != (Object)(object)instance || F2814 == null)
				{
					float[] layerCullDistances = instance.layerCullDistances;
					if (layerCullDistances != null && layerCullDistances.Length == 32)
					{
						F2814 = (float[])layerCullDistances.Clone();
						F2815 = instance;
						float[] array4 = (float[])layerCullDistances.Clone();
						for (int m = 13; m <= 19; m++)
						{
							if (array4[m] > 1f && array4[m] < 2400f)
							{
								array4[m] = 2400f;
							}
						}
						instance.layerCullDistances = array4;
					}
				}
			}
		}
		else if (F2807)
		{
			M2681(flag2);
		}
		M2677();
	}

	private static bool M2676(Color P_0, Color P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(P_0.r - P_1.r) <= 0.0039f && Mathf.Abs(P_0.g - P_1.g) <= 0.0039f && Mathf.Abs(P_0.b - P_1.b) <= 0.0039f)
		{
			return Mathf.Abs(P_0.a - P_1.a) <= 0.0039f;
		}
		return false;
	}

	private void M2677()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		if (!config.Is3dFxAllowed || (!config.WaterColorOverride && !config.WaterRainbow))
		{
			if (F2824)
			{
				M2678();
			}
			return;
		}
		F2824 = true;
		try
		{
			Color val = (config.WaterRainbow ? Color.HSVToRGB(Mathf.Repeat(Time.realtimeSinceStartup * 0.12f, 1f), 0.82f, 0.95f) : UiTheme.M0468(config.WaterColorIdx));
			Color val2 = (config.WaterRainbow ? Color.HSVToRGB(Mathf.Repeat(Time.realtimeSinceStartup * 0.12f + 0.18f, 1f), 0.65f, 1f) : UiTheme.M0468(config.WaterReflectionColorIdx));
			val.a = Mathf.Clamp(config.WaterClarityAlpha, 0.05f, 1f);
			val2.a = Mathf.Clamp(config.WaterClarityAlpha * 0.85f, 0.05f, 1f);
			Color val3 = Color.Lerp(val2, Color.white, 0.55f) * Mathf.Clamp(config.WaterSpecularBoost, 0f, 3f);
			val3.a = 1f;
			Color val4 = Color.white * Mathf.Clamp(config.WaterFoamScale, 0f, 2.5f);
			val4.a = Mathf.Clamp01(config.WaterFoamScale);
			float num = Mathf.Lerp(20f, 180f, Mathf.Clamp01(config.WaterSpecularBoost / 2f));
			bool flag = !F2825 || !M2676(F2827, val) || !M2676(F2828, val2) || !M2676(F2829, val3) || !M2676(F2830, val4) || Mathf.Abs(F2831 - num) > 0.05f;
			if (!flag && Time.realtimeSinceStartup >= F2826)
			{
				F2826 = Time.realtimeSinceStartup + 0.5f;
				if (!M2676(LevelLighting.getSeaColor("_BaseColor"), val) || !M2676(LevelLighting.getSeaColor("_Foam"), val4))
				{
					flag = true;
				}
			}
			if (flag)
			{
				LevelLighting.setSeaColor("_BaseColor", val);
				LevelLighting.setSeaColor("_ReflectionColor", val2);
				LevelLighting.setSeaColor("_SpecularColor", val3);
				LevelLighting.setSeaColor("_Foam", val4);
				LevelLighting.setSeaFloat("_Shininess", num);
				F2827 = val;
				F2828 = val2;
				F2829 = val3;
				F2830 = val4;
				F2831 = num;
				F2825 = true;
			}
		}
		catch
		{
		}
	}

	private void M2678()
	{
		if (!F2824)
		{
			return;
		}
		F2824 = false;
		F2825 = false;
		try
		{
			LevelLighting.updateLighting();
		}
		catch
		{
		}
	}

	public void M2679(int P_0)
	{
		switch (P_0)
		{
		case 0:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 2;
			config.WaterReflectionColorIdx = 1;
			config.WaterClarityAlpha = 0.52f;
			config.WaterSpecularBoost = 1.35f;
			config.WaterFoamScale = 1f;
			lastMessage = "Water preset: Tropical Cyan";
			break;
		case 1:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 4;
			config.WaterReflectionColorIdx = 5;
			config.WaterClarityAlpha = 0.86f;
			config.WaterSpecularBoost = 0.9f;
			config.WaterFoamScale = 0.55f;
			lastMessage = "Water preset: Blood Sea";
			break;
		case 2:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 3;
			config.WaterReflectionColorIdx = 3;
			config.WaterClarityAlpha = 0.78f;
			config.WaterSpecularBoost = 1.6f;
			config.WaterFoamScale = 1.35f;
			lastMessage = "Water preset: Toxic Emerald";
			break;
		case 3:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 7;
			config.WaterReflectionColorIdx = 8;
			config.WaterClarityAlpha = 0.8f;
			config.WaterSpecularBoost = 1.4f;
			config.WaterFoamScale = 0.75f;
			lastMessage = "Water preset: Purple Lean";
			break;
		case 4:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 2;
			config.WaterReflectionColorIdx = 0;
			config.WaterClarityAlpha = 0.16f;
			config.WaterSpecularBoost = 1.15f;
			config.WaterFoamScale = 0.25f;
			config.ClearUnderwater = true;
			lastMessage = "Water preset: Crystal Clear";
			break;
		case 5:
			config.WaterColorOverride = true;
			config.WaterRainbow = false;
			config.WaterColorIdx = 1;
			config.WaterReflectionColorIdx = 1;
			config.WaterClarityAlpha = 0.95f;
			config.WaterSpecularBoost = 0.6f;
			config.WaterFoamScale = 0.3f;
			lastMessage = "Water preset: Midnight Abyss";
			break;
		default:
			config.WaterColorOverride = false;
			config.WaterRainbow = false;
			config.ClearUnderwater = false;
			M2678();
			lastMessage = "Restored vanilla water";
			return;
		}
		M2677();
	}

	private void M2680()
	{
		if (!F2823)
		{
			return;
		}
		if (!config.IsActive || !config.RemoverMaster || !config.RemWater)
		{
			WaterVolume[] array = Object.FindObjectsOfType<WaterVolume>();
			if (array != null)
			{
				foreach (WaterVolume val in array)
				{
					if (!((Object)(object)val == (Object)null) && F2841.TryGetValue(((Object)val).GetInstanceID(), out var value))
					{
						val.isSurfaceVisible = value;
					}
				}
			}
			foreach (KeyValuePair<Renderer, bool> value2 in F2842.Values)
			{
				if ((Object)(object)value2.Key != (Object)null)
				{
					value2.Key.enabled = value2.Value;
				}
			}
		}
		F2841.Clear();
		F2842.Clear();
		F2823 = false;
	}

	private void M2681(bool P_0)
	{
		if (!F2807)
		{
			return;
		}
		if (!P_0)
		{
			LevelObjects.RegularObjectMaxDistance = F2808;
			LevelObjects.SkyboxObjectMaxDistance = F2809;
			LevelGround.RegularTreeMaxDistance = F2810;
			LevelGround.SkyboxTreeMaxDistance = F2811;
			LevelRoads.RoadMaxDistance = F2812;
			FoliageSettings.drawDistance = F2813;
			if ((Object)(object)F2815 != (Object)null && F2814 != null)
			{
				F2815.layerCullDistances = (float[])F2814.Clone();
			}
			ForceInstantLevelLoad();
		}
		if ((Object)(object)MainCamera.instance != (Object)null)
		{
			MainCamera.instance.farClipPlane = Mathf.Max(200f, F2806);
		}
		F2814 = null;
		F2815 = null;
		F2807 = false;
	}

	private static void ForceInstantLevelLoad()
	{
		typeof(LevelObjects).GetProperty("shouldInstantlyLoad", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, true, null);
		typeof(LevelGround).GetProperty("shouldInstantlyLoad", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, true, null);
	}

	private void M2683(float P_0, bool P_1)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			WaterVolume[] array = Object.FindObjectsOfType<WaterVolume>();
			if (array == null)
			{
				return;
			}
			foreach (WaterVolume val in array)
			{
				if ((Object)(object)val == (Object)null || !val.isSeaLevel)
				{
					continue;
				}
				int instanceID = ((Object)val).GetInstanceID();
				if (P_1)
				{
					if (F2805.TryGetValue(instanceID, out var value))
					{
						Vector3 position = ((Component)val).transform.position;
						((Component)val).transform.position = new Vector3(position.x, value, position.z);
					}
					continue;
				}
				if (!F2805.ContainsKey(instanceID))
				{
					F2805[instanceID] = ((Component)val).transform.position.y;
				}
				float num = (P_0 - F2798) * Level.TERRAIN;
				Vector3 position2 = ((Component)val).transform.position;
				((Component)val).transform.position = new Vector3(position2.x, F2805[instanceID] + num, position2.z);
			}
			if (P_1)
			{
				F2805.Clear();
			}
		}
		catch
		{
		}
	}

	private void M2684(float P_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		M2686();
		try
		{
			float num = P_0 * Level.TERRAIN;
			Color val = new Color(0.92f, 0.96f, 1f, 1f);
			List<ResourceSpawnpoint> list = new List<ResourceSpawnpoint>(4096);
			LevelGround.GatherAllTrees(list);
			for (int i = 0; i < list.Count; i++)
			{
				ResourceSpawnpoint val2 = list[i];
				if (val2 != null && !(val2.point.y < num))
				{
					M2685(val2.model, val);
					M2685(val2.skybox, val);
				}
			}
		}
		catch
		{
		}
	}

	private void M2685(Transform P_0, Color P_1)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		Renderer[] componentsInChildren = ((Component)P_0).GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Material[] sharedMaterials = val.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			foreach (Material val2 in sharedMaterials)
			{
				if ((Object)(object)val2 == (Object)null || !val2.HasProperty("_Color"))
				{
					continue;
				}
				string text = ((Object)val2).name ?? "";
				if (text.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) < 0)
				{
					int instanceID = ((Object)val2).GetInstanceID();
					if (!F2804.ContainsKey(instanceID))
					{
						F2804[instanceID] = val2.GetColor("_Color");
					}
					val2.SetColor("_Color", P_1);
				}
			}
		}
	}

	private void M2686()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (F2804.Count == 0)
		{
			return;
		}
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val in array)
		{
			if ((Object)(object)val != (Object)null && F2804.TryGetValue(((Object)val).GetInstanceID(), out var value) && val.HasProperty("_Color"))
			{
				val.SetColor("_Color", value);
			}
		}
		F2804.Clear();
	}

	private void M2687()
	{
		if (F2802)
		{
			LevelInfo info = Level.info;
			if (((info != null) ? info.configData : null) != null)
			{
				Level.info.configData.Use_Legacy_Snow_Height = F2801;
				F2802 = false;
			}
		}
		M2686();
		F2803 = -999f;
	}

	private void M2688(float P_0)
	{
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		object obj = F2776?.GetValue(null);
		Material val = (Material)((obj is Material) ? obj : null);
		if (!((Object)(object)instance != (Object)null) || !(P_0 > 0.05f) || (!config.CustomSkybox && !config.CustomGradSky && !config.PanoramaSkybox && !((Object)(object)val == (Object)null) && val.HasProperty("_AuroraBorealisIntensity")))
		{
			M2690();
			return;
		}
		if ((Object)(object)F2819 == (Object)null)
		{
			int effectLayer = FxTextureLibrary.GetEffectLayer();
			F2819 = new GameObject("__thojyy_aurora_curtain")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			if ((Object)(object)F2821 == (Object)null)
			{
				F2821 = M2689(48);
			}
			Color[] array = new Color[3]
			{
				new Color(0.18f, 0.96f, 0.68f, 0.34f),
				new Color(0.56f, 0.32f, 1f, 0.28f),
				new Color(0.16f, 0.78f, 1f, 0.24f)
			};
			for (int i = 0; i < 3; i++)
			{
				Material val2 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, array[i], 3020 + i);
				if ((Object)(object)val2 != (Object)null && val2.HasProperty("_Cull"))
				{
					val2.SetInt("_Cull", 0);
				}
				F2820.Add(val2);
				GameObject val3 = new GameObject("AuroraBand_" + i)
				{
					hideFlags = (HideFlags)61,
					layer = effectLayer
				};
				val3.transform.SetParent(F2819.transform, false);
				val3.transform.localPosition = new Vector3(0f, 165f + (float)i * 24f, 0f);
				val3.transform.localRotation = Quaternion.Euler(0f, (float)i * 58f, 0f);
				val3.transform.localScale = new Vector3(260f + (float)i * 28f, 88f + (float)i * 14f, 260f + (float)i * 28f);
				val3.AddComponent<MeshFilter>().sharedMesh = F2821;
				MeshRenderer val4 = val3.AddComponent<MeshRenderer>();
				((Renderer)val4).sharedMaterial = val2;
				((Renderer)val4).shadowCastingMode = (ShadowCastingMode)0;
				((Renderer)val4).receiveShadows = false;
			}
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		F2819.transform.position = ((Component)instance).transform.position;
		F2819.transform.rotation = Quaternion.Euler(0f, realtimeSinceStartup * 1.4f, 0f);
		float num = Mathf.Clamp(P_0 / 1.8f, 0.15f, 1.35f);
		for (int j = 0; j < F2820.Count; j++)
		{
			Material val5 = F2820[j];
			if (!((Object)(object)val5 == (Object)null))
			{
				float num2 = 0.78f + 0.22f * Mathf.Sin(realtimeSinceStartup * (0.9f + (float)j * 0.35f) + (float)j * 1.7f);
				Color val6 = j switch
				{
					1 => new Color(0.56f, 0.32f, 1f), 
					0 => new Color(0.18f, 0.96f, 0.68f), 
					_ => new Color(0.16f, 0.78f, 1f), 
				};
				val6.a = Mathf.Clamp01(0.28f * num * num2);
				FxTextureLibrary.SetMaterialColor(val5, val6);
			}
		}
	}

	private static Mesh M2689(int P_0)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		int num = P_0 + 1;
		Vector3[] array = new Vector3[num * 2];
		Vector2[] array2 = new Vector2[num * 2];
		Color[] array3 = new Color[num * 2];
		int[] array4 = new int[P_0 * 6];
		for (int i = 0; i <= P_0; i++)
		{
			float num2 = (float)i / (float)P_0;
			float num3 = (num2 - 0.5f) * (float)Math.PI * 1.35f;
			float num4 = 1f + 0.16f * Mathf.Sin(num2 * (float)Math.PI * 5f) + 0.08f * Mathf.Cos(num2 * (float)Math.PI * 9f);
			float num5 = Mathf.Sin(num3) * num4;
			float num6 = Mathf.Cos(num3) * num4;
			float num7 = Mathf.Sin(num2 * (float)Math.PI);
			array[i * 2] = new Vector3(num5, -0.35f, num6);
			array[i * 2 + 1] = new Vector3(num5 * 0.92f, 0.65f, num6 * 0.92f);
			array2[i * 2] = new Vector2(0.5f, 0.5f);
			array2[i * 2 + 1] = new Vector2(0.5f, 0.12f);
			array3[i * 2] = new Color(1f, 1f, 1f, num7 * 0.95f);
			array3[i * 2 + 1] = new Color(1f, 1f, 1f, 0f);
		}
		int num8 = 0;
		for (int j = 0; j < P_0; j++)
		{
			int num9 = j * 2;
			array4[num8++] = num9;
			array4[num8++] = num9 + 1;
			array4[num8++] = num9 + 2;
			array4[num8++] = num9 + 1;
			array4[num8++] = num9 + 3;
			array4[num8++] = num9 + 2;
		}
		return new Mesh
		{
			name = "__thojyy_aurora_ribbon",
			hideFlags = (HideFlags)61,
			vertices = array,
			uv = array2,
			colors = array3,
			triangles = array4,
			bounds = new Bounds(Vector3.zero, Vector3.one * 2500f)
		};
	}

	private void M2690()
	{
		if ((Object)(object)F2819 != (Object)null)
		{
			Object.Destroy((Object)(object)F2819);
			F2819 = null;
		}
		for (int i = 0; i < F2820.Count; i++)
		{
			if ((Object)(object)F2820[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F2820[i]);
			}
		}
		F2820.Clear();
		if ((Object)(object)F2821 != (Object)null)
		{
			Object.Destroy((Object)(object)F2821);
			F2821 = null;
		}
	}

	private void M2691()
	{
		if (F2797)
		{
			LevelLighting.seaLevel = F2798;
			LevelLighting.snowLevel = F2799;
			LevelLighting.azimuth = F2800;
			F2780?.Invoke(null, null);
			M2683(F2798, true);
			F2797 = false;
		}
		M2687();
		if (F2816)
		{
			F2778?.SetValue(null, F2817);
			F2779?.SetValue(null, F2818);
			F2816 = false;
		}
		M2690();
		if (F2822)
		{
			F2822 = false;
			if (!config.IsActive || !config.RemoverMaster || !config.RemCloudsAndLights)
			{
				Shader.EnableKeyword("WITH_CLOUDS");
				object obj = F2776?.GetValue(null);
				Material val = (Material)((obj is Material) ? obj : null);
				if ((Object)(object)val != (Object)null)
				{
					val.EnableKeyword("WITH_CLOUDS");
				}
			}
		}
		M2680();
		M2678();
		M2681(config.IsActive && config.RemoverMaster && config.RemCustomDistance);
	}

	public void SelectSkybox(int P_0)
	{
		ScanPanoramas();
		switch (P_0)
		{
		case 0:
			M2710(0.76f);
			config.PanoramaSkybox = false;
			config.CustomGradSky = false;
			config.CustomSkybox = true;
			config.SkyboxName = GetPanoramaInfo("Aurora").Key ?? "ProceduralAuroraViolet";
			config.SkyboxExposure = 1.15f;
			config.SkyboxTintIdx = 0;
			config.WorldAuroraOverride = true;
			config.WorldAuroraIntensity = 1.8f;
			config.NoFog = false;
			config.CustomFog = true;
			config.CustomFogColorIdx = 3;
			config.CustomFogDensity = 0.004f;
			config.Fullbright = false;
			config.WorldAmbientOverride = true;
			config.WorldAmbientColorIdx = 3;
			config.WorldAmbientIntensity = 0.9f;
			lastMessage = "Applied preset: Midnight Aurora";
			break;
		case 1:
			M2710(0.45f);
			config.PanoramaSkybox = false;
			config.CustomGradSky = false;
			config.CustomSkybox = true;
			config.SkyboxName = GetPanoramaInfo("Crimson").Key ?? "ProceduralCrimsonEclipse";
			config.SkyboxExposure = 1.15f;
			config.SkyboxTintIdx = 0;
			config.WorldAuroraOverride = false;
			config.CustomFog = true;
			config.CustomFogColorIdx = 9;
			config.CustomFogDensity = 0.008f;
			config.NoFog = false;
			config.WorldSunOverride = true;
			config.WorldSunColorIdx = 9;
			config.WorldSunIntensity = 1.8f;
			lastMessage = "Applied preset: Crimson Eclipse";
			break;
		case 2:
			M2710(0.4f);
			config.PanoramaSkybox = false;
			config.CustomGradSky = false;
			config.CustomSkybox = true;
			config.SkyboxName = GetPanoramaInfo("Sunset").Key ?? "ProceduralSunsetSynth";
			config.SkyboxExposure = 1.1f;
			config.SkyboxTintIdx = 0;
			config.CustomFog = true;
			config.CustomFogColorIdx = 6;
			config.CustomFogDensity = 0.005f;
			config.NoFog = false;
			config.WorldSunOverride = true;
			config.WorldSunColorIdx = 6;
			config.WorldSunIntensity = 1.6f;
			lastMessage = "Applied preset: Golden Sunset";
			break;
		case 3:
			M2710(0.75f);
			config.PanoramaSkybox = false;
			config.CustomGradSky = false;
			config.CustomSkybox = true;
			config.SkyboxName = GetPanoramaInfo("DeepSpace").Key ?? "ProceduralDeepSpace";
			config.SkyboxExposure = 1.2f;
			config.SkyboxTintIdx = 0;
			config.HideClouds = true;
			config.NoFog = true;
			config.CustomFog = false;
			config.Fullbright = true;
			lastMessage = "Applied preset: Deep Space Night";
			break;
		default:
			config.CustomSkybox = false;
			config.CustomGradSky = false;
			config.PanoramaSkybox = false;
			config.SkyColorOverride = false;
			config.WorldAmbientOverride = false;
			config.Fullbright = false;
			config.WorldSunOverride = false;
			config.DisableShadows = false;
			config.NoFog = false;
			config.CustomFog = false;
			config.ClearUnderwater = false;
			config.WorldAuroraOverride = false;
			config.WorldSeaLevelOverride = false;
			config.WorldSnowLevelOverride = false;
			config.WorldAzimuthOverride = false;
			config.WorldSunPitchOverride = false;
			config.WorldShadowStrengthOverride = false;
			config.WorldStarsBoost = false;
			config.WorldReflectionOverride = false;
			config.WorldVisualTimeOverride = false;
			config.HideClouds = false;
			config.HideWaterSurface = false;
			config.WaterColorOverride = false;
			config.WaterRainbow = false;
			config.WorldDrawDistBoost = false;
			config.HideGrass = false;
			config.WorldGravityScale = 1f;
			config.WorldTimeSpeed = 0f;
			M2693();
			lastMessage = "Restored natural vanilla world";
			break;
		}
	}

	public void M2693()
	{
		M2669();
		M2674();
		M2691();
		M2702();
	}

	public void OrbitalStrike()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			RaycastHit val2 = default;
			Vector3 val = (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, ref val2, 550f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1) ? val2.point : (((Component)instance).transform.position + ((Component)instance).transform.forward * 70f));
			DetonateExplosion(val, config.StrikeRadius, 32f);
			lastMessage = $"Orbital strike detonated at ({val.x:0}, {val.z:0})";
		}
	}

	public void MeteorCarpet()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			RaycastHit val2 = default;
			Vector3 val = (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, ref val2, 550f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1) ? val2.point : (((Component)instance).transform.position + ((Component)instance).transform.forward * 70f));
			for (int i = 0; i < 6; i++)
			{
				float num = (float)i / 6f * (float)Math.PI * 2f;
				Vector3 val3 = ((i == 0) ? val : (val + new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * (config.StrikeRadius * 0.7f)));
				DetonateExplosion(val3, config.StrikeRadius * 0.8f, 24f);
			}
			lastMessage = $"Unleashed 6-point meteor carpet ({Mathf.RoundToInt(config.StrikeRadius)}m)";
		}
	}

	public void ShockwavePulse(float P_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			DetonateExplosion(((Component)localPlayer).transform.position, Mathf.Max(10f, P_0), 38f);
			lastMessage = $"Emitted radial shockwave pulse ({Mathf.RoundToInt(P_0)}m)";
		}
	}

	private static SpawnAsset M2697()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		AirdropDevkitNode randomAirdropNode = LevelManager.GetRandomAirdropNode();
		if ((Object)(object)randomAirdropNode != (Object)null)
		{
			CachingBcAssetRef cargoSpawnTableRef = randomAirdropNode.CargoSpawnTableRef;
			SpawnAsset val = cargoSpawnTableRef.Get<SpawnAsset>();
			if (val != null)
			{
				return val;
			}
		}
		List<SpawnAsset> list = new List<SpawnAsset>(64);
		Assets.find<SpawnAsset>(list);
		for (int i = 0; i < list.Count; i++)
		{
			SpawnAsset val2 = list[i];
			if (val2 != null && !string.IsNullOrEmpty(((Asset)val2).name) && (((Asset)val2).name.IndexOf("Airdrop", StringComparison.OrdinalIgnoreCase) >= 0 || ((Asset)val2).name.IndexOf("Carepackage", StringComparison.OrdinalIgnoreCase) >= 0 || ((Asset)val2).name.IndexOf("Drop", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return val2;
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			SpawnAsset val3 = list[j];
			if (val3 != null && !string.IsNullOrEmpty(((Asset)val3).name) && ((Asset)val3).name.IndexOf("Military", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return val3;
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	public void SpawnAirdropCarpet()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		SpawnAsset val = M2697();
		for (int i = 0; i < 3; i++)
		{
			float num = (float)i * ((float)Math.PI * 2f / 3f);
			Vector3 val2 = position + new Vector3(Mathf.Cos(num) * 18f, 0f, Mathf.Sin(num) * 18f);
			if (val != null)
			{
				LevelManager.SpawnAirdrop(val2, val);
			}
			else
			{
				LevelManager.airdrop(val2, (ushort)0, 120f);
			}
		}
		lastMessage = "Dropped 3x Airdrop Carpet around player";
	}

	private void DetonateExplosion(Vector3 P_0, float P_1, float P_2)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Asset val = Assets.find((EAssetType)2, (ushort)20);
			EffectAsset val2 = (EffectAsset)(object)((val is EffectAsset) ? val : null);
			if (val2 != null)
			{
				TriggerEffectParameters val3 = new TriggerEffectParameters(val2);
				val3.position = P_0;
				val3.relevantDistance = 300f;
				val3.wasInstigatedByPlayer = true;
				EffectManager.triggerEffect(val3);
			}
			ERagdollEffect ragdollEffect = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < WeaponTools.RagdollEffects.Length) ? ((int)WeaponTools.RagdollEffects[config.RagdollEffectIndex].fx) : 0);
			float num = Mathf.Clamp(P_1, 4f, 60f);
			Player localPlayer = Player.LocalPlayer;
			object obj;
			if (localPlayer == null)
			{
				obj = null;
			}
			else
			{
				PlayerMovement movement = localPlayer.movement;
				obj = ((movement != null) ? movement.getVehicle() : null);
			}
			InteractableVehicle val4 = (InteractableVehicle)obj;
			float num2 = num + 10f;
			int num3;
			if ((Object)(object)val4 != (Object)null)
			{
				Vector3 val5 = ((Component)val4).transform.position - P_0;
				num3 = ((val5.sqrMagnitude <= num2 * num2) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			bool flag = (byte)num3 != 0;
			ExplosionParameters val6 = new ExplosionParameters(P_0, num, (EDeathCause)17);
			val6.playerDamage = 0f;
			val6.zombieDamage = 65000f;
			val6.animalDamage = 65000f;
			val6.barricadeDamage = 2500f;
			val6.structureDamage = 2500f;
			val6.vehicleDamage = (flag ? 0f : 1500f);
			val6.resourceDamage = 2500f;
			val6.objectDamage = 2500f;
			val6.launchSpeed = P_2;
			val6.playImpactEffect = true;
			val6.ragdollEffect = ragdollEffect;
			ExplosionParameters val7 = val6;
			float f = WeaponTools.F2273;
			WeaponTools.F2273 = Time.realtimeSinceStartup + 0.12f;
			WeaponTools.F2274 = Time.realtimeSinceStartup + 1.6f;
			try
			{
				List<EPlayerKill> list = default;
				DamageTool.explode(val7, ref list);
			}
			finally
			{
				WeaponTools.F2273 = f;
			}
		}
		catch
		{
		}
	}

	private void ApplyHideGrass()
	{
		if (config.Is3dFxAllowed && config.HideGrass)
		{
			if (!F2856)
			{
				F2854 = FoliageSettings.enabled;
				if ((Object)(object)FoliageSystem.instance != (Object)null)
				{
					F2855 = ((Behaviour)FoliageSystem.instance).enabled;
				}
			}
			FoliageSettings.enabled = false;
			if ((Object)(object)FoliageSystem.instance != (Object)null)
			{
				((Behaviour)FoliageSystem.instance).enabled = false;
			}
			Terrain[] activeTerrains = Terrain.activeTerrains;
			if (activeTerrains != null)
			{
				for (int i = 0; i < activeTerrains.Length; i++)
				{
					M2701(activeTerrains[i]);
				}
			}
			M2701(LevelGround.terrain);
			M2701(LevelGround.terrain2);
			F2856 = true;
		}
		else if (F2856)
		{
			M2702();
		}
	}

	private void M2701(Terrain P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F2852.ContainsKey(instanceID))
			{
				F2852[instanceID] = P_0.detailObjectDistance;
				F2853[instanceID] = P_0.drawTreesAndFoliage;
			}
			P_0.detailObjectDistance = 0f;
			P_0.drawTreesAndFoliage = false;
		}
	}

	private void M2702()
	{
		if (!F2856)
		{
			return;
		}
		if (!config.IsActive || !config.RemoverMaster || !config.RemGrass)
		{
			FoliageSettings.enabled = F2854;
			if ((Object)(object)FoliageSystem.instance != (Object)null)
			{
				((Behaviour)FoliageSystem.instance).enabled = F2855;
			}
			Terrain[] activeTerrains = Terrain.activeTerrains;
			if (activeTerrains != null)
			{
				for (int i = 0; i < activeTerrains.Length; i++)
				{
					M2703(activeTerrains[i]);
				}
			}
			M2703(LevelGround.terrain);
			M2703(LevelGround.terrain2);
		}
		F2852.Clear();
		F2853.Clear();
		F2856 = false;
	}

	private void M2703(Terrain P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (F2852.TryGetValue(instanceID, out var value))
			{
				P_0.detailObjectDistance = value;
			}
			if (F2853.TryGetValue(instanceID, out var value2))
			{
				P_0.drawTreesAndFoliage = value2;
			}
		}
	}

	private void M2704()
	{
		if (!F2868)
		{
			F2868 = true;
			F2857 = typeof(UseableBarricade).GetField("help", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2858 = typeof(UseableBarricade).GetField("isValid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2859 = typeof(UseableBarricade).GetField("isBuilding", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2860 = typeof(UseableBarricade).GetField("isUsing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2861 = typeof(UseableBarricade).GetField("rotate_x", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2862 = typeof(UseableBarricade).GetField("rotate_y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2863 = typeof(UseableBarricade).GetField("rotate_z", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2864 = typeof(UseableStructure).GetField("placementPreviewTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2865 = typeof(UseableStructure).GetField("isPlacementPreviewValid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2866 = typeof(UseableStructure).GetField("isUseAnimationPlaying", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F2867 = typeof(UseableStructure).GetField("customRotationOffset", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
	}

	private static int M2705(PlayerInventory P_0, ushort P_1)
	{
		if (((P_0 != null) ? P_0.items : null) == null || P_1 == 0)
		{
			return 0;
		}
		int num = 0;
		for (byte b = 0; b < 7; b++)
		{
			Items val = P_0.items[b];
			if (val != null)
			{
				int itemCount = val.getItemCount();
				for (int i = 0; i < itemCount; i++)
				{
					ItemJar item = val.getItem((byte)i);
					if (((item != null) ? item.item : null) != null && item.item.id == P_1)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	private void M2706()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		if (!config.IsActive || !config.InfiniteBuildItems)
		{
			F2872 = false;
			F2871 = 0;
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerEquipment val = (((Object)(object)localPlayer != (Object)null) ? localPlayer.equipment : null);
		if ((Object)(object)val == (Object)null || (Object)(object)localPlayer.inventory == (Object)null)
		{
			return;
		}
		ItemAsset asset = val.asset;
		if (asset is ItemBarricadeAsset || asset is ItemStructureAsset)
		{
			int num = M2705(localPlayer.inventory, ((Asset)asset).id);
			if (!F2872 || F2870 != ((Asset)asset).id)
			{
				F2870 = ((Asset)asset).id;
				F2871 = num;
				F2872 = true;
			}
			else if (num > F2871)
			{
				F2871 = num;
			}
			else if (num < F2871)
			{
				int num2 = F2871 - num;
				for (int i = 0; i < num2; i++)
				{
					localPlayer.inventory.forceAddItem(new Item(F2870, (EItemOrigin)1), true);
				}
				F2871 = M2705(localPlayer.inventory, F2870);
			}
		}
		else if (F2872 && F2870 != 0)
		{
			int num3 = M2705(localPlayer.inventory, F2870);
			F2872 = false;
			if (num3 < F2871)
			{
				localPlayer.inventory.forceAddItem(new Item(F2870, (EItemOrigin)1), true);
			}
			F2871 = 0;
		}
	}

	private void M2707(bool P_0)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Expected Obj, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected Obj, but got Unknown
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		if (!config.IsActive || !config.BuildAnywhere)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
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
		if ((Object)obj == (Object)null || (Object)(object)instance == (Object)null)
		{
			return;
		}
		M2704();
		bool flag = !P_0 && (PlayerUI.window == null || !PlayerUI.window.showCursor) && GUIUtility.keyboardControl == 0;
		SteamChannel channel = localPlayer.channel;
		object obj2;
		if (channel == null)
		{
			obj2 = null;
		}
		else
		{
			SteamPlayer owner = channel.owner;
			obj2 = ((owner != null) ? owner.playerID : null);
		}
		ulong steamID = ((obj2 != null) ? localPlayer.channel.owner.playerID.steamID : Provider.client).m_SteamID;
		ulong num = (((Object)(object)localPlayer.quests != (Object)null) ? localPlayer.quests.groupID.m_SteamID : 0);
		Useable useable = localPlayer.equipment.useable;
		UseableBarricade val = (UseableBarricade)(object)((useable is UseableBarricade) ? useable : null);
		Transform val2;
		bool num2;
		bool flag2;
		bool flag3;
		Vector3 position;
		if (val != null && val.equippedBarricadeAsset != null)
		{
			object obj3 = F2857?.GetValue(val);
			val2 = (Transform)((obj3 is Transform) ? obj3 : null);
			if ((Object)(object)val2 == (Object)null)
			{
				return;
			}
			num2 = F2858 != null && (bool)F2858.GetValue(val);
			flag2 = F2859 != null && (bool)F2859.GetValue(val);
			flag3 = F2860 != null && (bool)F2860.GetValue(val);
			if (!((Component)val2).gameObject.activeSelf)
			{
				((Component)val2).gameObject.SetActive(true);
			}
			if (num2)
			{
				position = val2.position;
				if (!(position.sqrMagnitude < 0.05f) && !(Vector3.Distance(val2.position, ((Component)instance).transform.position) > 45f))
				{
					goto IL_0357;
				}
			}
			float num3 = Mathf.Clamp(config.BuildAirDistance, 3f, 30f);
			int num4 = RayMasks.BLOCK_COLLISION & -513;
			RaycastHit val3 = default;
			if (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, ref val3, num3, num4, (QueryTriggerInteraction)1))
			{
				val2.position = val3.point + val3.normal * Mathf.Max(0.02f, val.equippedBarricadeAsset.offset);
			}
			else
			{
				val2.position = ((Component)instance).transform.position + ((Component)instance).transform.forward * num3;
			}
			float num5 = ((F2861 != null) ? ((float)F2861.GetValue(val)) : 0f);
			float num6 = ((F2862 != null) ? ((float)F2862.GetValue(val)) : 0f);
			float num7 = ((F2863 != null) ? ((float)F2863.GetValue(val)) : 0f);
			float num8 = (((Object)(object)localPlayer.look != (Object)null) ? localPlayer.look.yaw : ((Component)instance).transform.eulerAngles.y);
			val2.rotation = Quaternion.Euler(num5, num8 + num6, num7);
			goto IL_0357;
		}
		Useable useable2 = localPlayer.equipment.useable;
		UseableStructure val4 = (UseableStructure)(object)((useable2 is UseableStructure) ? useable2 : null);
		if (val4 == null || val4.equippedStructureAsset == null)
		{
			return;
		}
		object obj4 = F2864?.GetValue(val4);
		Transform val5 = (Transform)((obj4 is Transform) ? obj4 : null);
		if ((Object)(object)val5 == (Object)null)
		{
			return;
		}
		bool num9 = F2865 != null && (bool)F2865.GetValue(val4);
		bool flag4 = F2866 != null && (bool)F2866.GetValue(val4);
		if (!((Component)val5).gameObject.activeSelf)
		{
			((Component)val5).gameObject.SetActive(true);
		}
		if (num9)
		{
			position = val5.position;
			if (!(position.sqrMagnitude < 0.05f) && !(Vector3.Distance(val5.position, ((Component)instance).transform.position) > 45f))
			{
				goto IL_05c8;
			}
		}
		float num10 = Mathf.Clamp(config.BuildAirDistance, 3f, 30f);
		int num11 = RayMasks.BLOCK_COLLISION & -513;
		RaycastHit val6 = default;
		if (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, ref val6, num10, num11, (QueryTriggerInteraction)1))
		{
			val5.position = val6.point;
		}
		else
		{
			val5.position = ((Component)instance).transform.position + ((Component)instance).transform.forward * num10;
		}
		float num12 = ((F2867 != null) ? ((float)F2867.GetValue(val4)) : 0f);
		float num13 = (((Object)(object)localPlayer.look != (Object)null) ? localPlayer.look.yaw : ((Component)instance).transform.eulerAngles.y);
		val5.rotation = Quaternion.Euler(-90f, num13 + num12, 0f);
		goto IL_05c8;
		IL_05c8:
		HighlighterTool.help(val5, true, true);
		if (((!num9 && !flag4) & flag) && Input.GetMouseButtonDown(0) && Time.realtimeSinceStartup >= F2869)
		{
			F2869 = Time.realtimeSinceStartup + 0.16f;
			ItemStructureAsset equippedStructureAsset = val4.equippedStructureAsset;
			StructureManager.dropReplicatedStructure(new Structure(equippedStructureAsset, equippedStructureAsset.health), val5.position, val5.rotation, steamID, num);
			M2709(localPlayer);
		}
		return;
		IL_0357:
		HighlighterTool.help(val2, true, true);
		if (((!num2 && !flag2 && !flag3) & flag) && Input.GetMouseButtonDown(0) && Time.realtimeSinceStartup >= F2869)
		{
			F2869 = Time.realtimeSinceStartup + 0.16f;
			ItemBarricadeAsset equippedBarricadeAsset = val.equippedBarricadeAsset;
			byte[] state = ((ItemAsset)equippedBarricadeAsset).getState((EItemOrigin)1);
			M2708(equippedBarricadeAsset, state, steamID, num);
			BarricadeManager.dropNonPlantedBarricade(new Barricade(equippedBarricadeAsset, equippedBarricadeAsset.health, state), val2.position, val2.rotation, steamID, num);
			M2709(localPlayer);
		}
	}

	private static void M2708(ItemBarricadeAsset P_0, byte[] P_1, ulong P_2, ulong P_3)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		if (P_0 != null && P_1 != null && P_1.Length >= 16)
		{
			EBuild build = P_0.build;
			if (P_0.isLocked || (int)build == 4 || (int)build == 6 || (int)build == 20 || (int)build == 27 || (int)build == 28 || (int)build == 2 || (int)build == 3 || (int)build == 34 || (int)build == 16 || (int)build == 37 || (int)build == 33 || (int)build == 35 || (int)build == 30)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(P_2), 0, P_1, 0, 8);
				Buffer.BlockCopy(BitConverter.GetBytes(P_3), 0, P_1, 8, 8);
			}
		}
	}

	private void M2709(Player P_0)
	{
		if (!config.InfiniteBuildItems && !((Object)(object)((P_0 != null) ? P_0.equipment : null) == (Object)null) && !((Object)(object)P_0.inventory == (Object)null))
		{
			byte equippedPage = P_0.equipment.equippedPage;
			byte equipped_x = P_0.equipment.equipped_x;
			byte equipped_y = P_0.equipment.equipped_y;
			byte index = P_0.inventory.getIndex(equippedPage, equipped_x, equipped_y);
			if (index != byte.MaxValue)
			{
				P_0.inventory.removeItem(equippedPage, index);
				P_0.equipment.dequip();
			}
		}
	}

	public void M2710(float P_0)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		uint f = (LightingManager.time = (uint)(Mathf.Repeat(P_0, 1f) * (float)LightingManager.cycle));
		F2873 = f;
	}

	public string GetTimeLabel(float P_0)
	{
		if (P_0 < 0.05f || P_0 > 0.95f)
		{
			return "Dawn";
		}
		if (P_0 < 0.35f)
		{
			return "Daytime";
		}
		if (P_0 < 0.5f)
		{
			return "Dusk";
		}
		return "Night";
	}

	public void M2712()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		bool flag = (LightingManager.isFullMoon = !LightingManager.isFullMoon);
		if (flag && TimeFraction > 0.06f && TimeFraction < 0.48f)
		{
			M2710(0.72f);
		}
		try
		{
			LevelLighting.updateLighting();
		}
		catch
		{
		}
		lastMessage = (flag ? "Full Moon enabled" : "Full Moon disabled");
	}

	public void M2713()
	{
		if (!F2876)
		{
			F2876 = true;
			Assets.find<WeatherAssetBase>(F2751);
			F2751.RemoveAll((WeatherAssetBase P_0) => P_0 == null);
			F2751.Sort((WeatherAssetBase P_0, WeatherAssetBase P_1) => string.Compare(((Asset)P_0).FriendlyName, ((Asset)P_1).FriendlyName, StringComparison.OrdinalIgnoreCase));
		}
	}

	public void M2714()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		LightingManager.DisableWeather();
		LightingManager.ResetScheduledWeather();
		lastMessage = "Cleared weather (Clear Skies)";
	}

	public void M2715()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		AssetReference<WeatherAssetBase> dEFAULT_RAIN = WeatherAssetBase.DEFAULT_RAIN;
		WeatherAssetBase val = dEFAULT_RAIN.Find();
		if (val != null)
		{
			M2717(val);
		}
		else
		{
			lastMessage = "Default rain asset not found";
		}
	}

	public void M2716()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		AssetReference<WeatherAssetBase> dEFAULT_SNOW = WeatherAssetBase.DEFAULT_SNOW;
		WeatherAssetBase val = dEFAULT_SNOW.Find();
		if (val != null)
		{
			M2717(val);
		}
		else
		{
			lastMessage = "Default snow asset not found";
		}
	}

	public void M2717(WeatherAssetBase P_0)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
		}
		else if (P_0 != null)
		{
			LightingManager.ActivatePerpetualWeather(P_0);
			lastMessage = "Weather active: " + ((Asset)P_0).FriendlyName;
		}
	}

	public void M2718()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		AirdropDevkitNode randomAirdropNode = LevelManager.GetRandomAirdropNode();
		if ((Object)(object)randomAirdropNode != (Object)null)
		{
			LevelManager.SpawnAirdropAtNode(randomAirdropNode);
			lastMessage = "Dispatched airdrop plane to a random map node";
		}
		else
		{
			M2719();
		}
	}

	public void M2719()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			Vector3 position = ((Component)localPlayer).transform.position;
			SpawnAsset val = M2697();
			if (val != null)
			{
				LevelManager.SpawnAirdrop(position, val);
			}
			else
			{
				LevelManager.airdrop(position, (ushort)0, 120f);
			}
			lastMessage = $"Called airdrop directly overhead ({position.x:0}, {position.z:0})";
		}
	}

	public void M2720(float P_0, bool P_1 = false)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			if (!P_1)
			{
				lastMessage = "Singleplayer only";
			}
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		F2747.Clear();
		ZombieManager.getZombiesInRadius(((Component)localPlayer).transform.position, P_0 * P_0, F2747);
		ERagdollEffect val = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < WeaponTools.RagdollEffects.Length) ? ((int)WeaponTools.RagdollEffects[config.RagdollEffectIndex].fx) : 0);
		int num = 0;
		WeaponTools.F2272 = true;
		try
		{
			EPlayerKill val4 = default;
			uint num2 = default;
			foreach (Zombie item in F2747)
			{
				if (!((Object)(object)item == (Object)null) && !item.isDead)
				{
					Vector3 val2 = ((Component)item).transform.position - ((Component)localPlayer).transform.position;
					Vector3 val3 = val2.normalized * Mathf.Max(1f, config.KnockbackMultiplier);
					DamageTool.damage(item, val3, 65000f, 1f, ref val4, ref num2, (EZombieStunOverride)2, val);
					num++;
				}
			}
		}
		finally
		{
			WeaponTools.F2272 = false;
		}
		if (!P_1)
		{
			lastMessage = $"Eliminated {num} zombies ({Mathf.RoundToInt(P_0)}m)";
		}
	}

	public void M2721()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
		}
		else if (!((Object)(object)ZombieManager.instance == (Object)null))
		{
			ZombieManager.instance.respawnZombies();
			lastMessage = "Respawned zombies across regions";
		}
	}

	public void M2722(float P_0)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		F2748.Clear();
		AnimalManager.getAnimalsInRadius(((Component)localPlayer).transform.position, P_0 * P_0, F2748);
		int num = 0;
		WeaponTools.F2272 = true;
		try
		{
			EPlayerKill val2 = default;
			uint num2 = default;
			foreach (Animal item in F2748)
			{
				if (!((Object)(object)item == (Object)null) && !item.isDead)
				{
					Vector3 val = ((Component)item).transform.position - ((Component)localPlayer).transform.position;
					Vector3 normalized = val.normalized;
					DamageTool.damage(item, normalized, 65000f, 1f, ref val2, ref num2, (ERagdollEffect)0);
					num++;
				}
			}
		}
		finally
		{
			WeaponTools.F2272 = false;
		}
		lastMessage = $"Eliminated {num} animals ({Mathf.RoundToInt(P_0)}m)";
	}

	public void M2723()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		AnimalManager.askClearAllAnimals();
		lastMessage = "Cleared all animals on map";
	}

	public void M2724(float P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			ItemManager.ServerClearItemsInSphere(((Component)localPlayer).transform.position, P_0);
			lastMessage = $"Cleared ground items within {Mathf.RoundToInt(P_0)}m";
		}
	}

	public void M2725(float P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		int num = 0;
		int num2 = 0;
		F2750.Clear();
		BarricadeManager.getBarricadesInRadius(position, P_0 * P_0, F2750);
		foreach (Transform item in F2750)
		{
			if (!((Object)(object)item == (Object)null))
			{
				BarricadeManager.repair(item, 65000f, 1f);
				num++;
			}
		}
		F2749.Clear();
		F2750.Clear();
		Regions.getRegionsInRadius(position, P_0, F2749);
		StructureManager.getStructuresInRadius(position, P_0 * P_0, F2749, F2750);
		foreach (Transform item2 in F2750)
		{
			if (!((Object)(object)item2 == (Object)null))
			{
				StructureManager.repair(item2, 65000f, 1f);
				num2++;
			}
		}
		lastMessage = $"Repaired {num} barricades + {num2} structures";
	}

	public void M2726(float P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		F2750.Clear();
		BarricadeManager.getBarricadesInRadius(position, P_0 * P_0, F2750);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (Transform item in F2750)
		{
			BarricadeDrop val = BarricadeManager.FindBarricadeByRootTransform(item);
			if ((Object)(object)((val != null) ? val.interactable : null) == (Object)null)
			{
				continue;
			}
			Interactable interactable = val.interactable;
			InteractableGenerator val2 = (InteractableGenerator)(object)((interactable is InteractableGenerator) ? interactable : null);
			if (val2 != null)
			{
				BarricadeManager.sendFuel(item, (ushort)((val2.capacity > 0) ? val2.capacity : 2000));
				if (!val2.isPowered)
				{
					BarricadeManager.ServerSetGeneratorPowered(val2, true);
				}
				num++;
				continue;
			}
			Interactable interactable2 = val.interactable;
			InteractableTank val3 = (InteractableTank)(object)((interactable2 is InteractableTank) ? interactable2 : null);
			if (val3 != null)
			{
				val3.ServerSetAmount((ushort)((val3.capacity > 0) ? val3.capacity : 1000));
				num2++;
				continue;
			}
			if (val.interactable is InteractableRainBarrel)
			{
				BarricadeManager.updateRainBarrel(item, true, true);
				num2++;
				continue;
			}
			if (val.interactable is InteractableFarm)
			{
				BarricadeManager.updateFarm(item, 1u, true);
				num3++;
				continue;
			}
			Interactable interactable3 = val.interactable;
			InteractableSafezone val4 = (InteractableSafezone)(object)((interactable3 is InteractableSafezone) ? interactable3 : null);
			if (val4 != null && !val4.isPowered)
			{
				BarricadeManager.ServerSetSafezonePowered(val4, true);
				continue;
			}
			Interactable interactable4 = val.interactable;
			InteractableOxygenator val5 = (InteractableOxygenator)(object)((interactable4 is InteractableOxygenator) ? interactable4 : null);
			if (val5 != null && !val5.isPowered)
			{
				BarricadeManager.ServerSetOxygenatorPowered(val5, true);
				continue;
			}
			Interactable interactable5 = val.interactable;
			InteractableSpot val6 = (InteractableSpot)(object)((interactable5 is InteractableSpot) ? interactable5 : null);
			if (val6 != null && !val6.isPowered)
			{
				BarricadeManager.ServerSetSpotPowered(val6, true);
			}
		}
		lastMessage = $"Refilled {num} generators, {num2} tanks, grew {num3} crops";
	}

	public void M2727(float P_0, bool P_1)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		F2750.Clear();
		BarricadeManager.getBarricadesInRadius(position, P_0 * P_0, F2750);
		int num = 0;
		foreach (Transform item in F2750)
		{
			BarricadeDrop val = BarricadeManager.FindBarricadeByRootTransform(item);
			Interactable obj = ((val != null) ? val.interactable : null);
			InteractableDoor val2 = (InteractableDoor)(object)((obj is InteractableDoor) ? obj : null);
			if (val2 != null && val2.isOpen != P_1)
			{
				BarricadeManager.ServerSetDoorOpen(val2, P_1);
				num++;
			}
		}
		lastMessage = string.Format("{0} {1} nearby doors", P_1 ? "Opened" : "Closed", num);
	}

	public void M2728(float P_0)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		SteamChannel channel = localPlayer.channel;
		object obj;
		if (channel == null)
		{
			obj = null;
		}
		else
		{
			SteamPlayer owner = channel.owner;
			obj = ((owner != null) ? owner.playerID : null);
		}
		ulong steamID = ((obj != null) ? localPlayer.channel.owner.playerID.steamID : Provider.client).m_SteamID;
		ulong num = (((Object)(object)localPlayer.quests != (Object)null) ? localPlayer.quests.groupID.m_SteamID : 0);
		Vector3 position = ((Component)localPlayer).transform.position;
		int num2 = 0;
		int num3 = 0;
		F2750.Clear();
		BarricadeManager.getBarricadesInRadius(position, P_0 * P_0, F2750);
		foreach (Transform item in F2750)
		{
			if (!((Object)(object)item == (Object)null))
			{
				BarricadeManager.changeOwnerAndGroup(item, steamID, num);
				num2++;
			}
		}
		F2749.Clear();
		F2750.Clear();
		Regions.getRegionsInRadius(position, P_0, F2749);
		StructureManager.getStructuresInRadius(position, P_0 * P_0, F2749, F2750);
		foreach (Transform item2 in F2750)
		{
			if (!((Object)(object)item2 == (Object)null))
			{
				StructureManager.changeOwnerAndGroup(item2, steamID, num);
				num3++;
			}
		}
		lastMessage = $"Claimed ownership of {num2} barricades + {num3} structures";
	}

	public void M2729(float P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			BarricadeManager.DestroyBarricadesInSphere(((Component)localPlayer).transform.position, P_0, true, true);
			lastMessage = $"Destroyed barricades within {Mathf.RoundToInt(P_0)}m";
		}
	}

	public void M2730()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		BarricadeManager.askClearAllBarricades();
		StructureManager.askClearAllStructures();
		lastMessage = "Cleared all barricades and structures on map";
	}

	public void M2731()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		int wORLD_SIZE = Regions.WORLD_SIZE;
		int num = 0;
		for (byte b = 0; b < wORLD_SIZE; b++)
		{
			for (byte b2 = 0; b2 < wORLD_SIZE; b2++)
			{
				List<ResourceSpawnpoint> treesOrNullInRegion = LevelGround.GetTreesOrNullInRegion(b, b2);
				if (treesOrNullInRegion != null)
				{
					for (ushort num2 = 0; num2 < treesOrNullInRegion.Count; num2++)
					{
						if (treesOrNullInRegion[num2] != null && treesOrNullInRegion[num2].isDead)
						{
							ResourceManager.ServerSetResourceAlive(b, b2, num2);
							num++;
						}
					}
				}
			}
		}
		lastMessage = $"Regrew {num} trees and ore nodes";
	}

	public void M2732(float P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		SteamChannel channel = localPlayer.channel;
		object obj;
		if (channel == null)
		{
			obj = null;
		}
		else
		{
			SteamPlayer owner = channel.owner;
			obj = ((owner != null) ? owner.playerID : null);
		}
		CSteamID val = ((obj != null) ? localPlayer.channel.owner.playerID.steamID : Provider.client);
		F2749.Clear();
		F2750.Clear();
		Regions.getRegionsInRadius(position, P_0, F2749);
		ResourceManager.getResourcesInRadius(position, P_0 * P_0, F2749, F2750);
		int num = 0;
		EPlayerKill val2 = default;
		uint num2 = default;
		foreach (Transform item in F2750)
		{
			if (!((Object)(object)item == (Object)null))
			{
				ResourceManager.damage(item, Vector3.up, 65000f, 1f, 1f, ref val2, ref num2, val, (EDamageOrigin)0, false);
				num++;
			}
		}
		lastMessage = $"Harvested {num} trees and ore nodes";
	}
}
