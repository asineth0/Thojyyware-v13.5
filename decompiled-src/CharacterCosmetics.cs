using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public class CharacterCosmetics
{
	private sealed class T0109
	{
		public GameObject F1045;

		public float F1046;

		public float F1047;

		public Material F1048;

		public Material F1049;

		public LineRenderer F1050;

		public LineRenderer F1051;

		public Transform F1052;

		public Color F1053;

		public float F1054;

		public float F1055;

		public float F1056;
	}

	private sealed class T0110
	{
		public GameObject F1057;

		public MeshRenderer F1058;

		public float F1059;

		public float F1060;

		public Color F1061;

		public Vector3 F1062;
	}

	private sealed class T0111
	{
		public GameObject F1063;

		public MeshFilter F1064;

		public MeshRenderer F1065;

		public Mesh F1066;

		public GameObject F1067;

		public MeshFilter F1068;

		public MeshRenderer F1069;

		public Mesh F1070;

		public GameObject F1071;

		public MeshRenderer F1072;
	}

	private sealed class T0112
	{
		public GameObject F1073;

		public Transform F1074;

		public Transform F1075;

		public Transform F1076;

		public Transform F1077;

		public Transform F1078;

		public Transform F1079;

		public Transform F1080;

		public Transform F1081;

		public Transform[] F1082;

		public Transform[] F1083;

		public Vector3[] F1084;

		public Vector3[] F1085;

		public readonly List<Mesh> F1086 = new List<Mesh>(16);

		public int F1087 = -1;

		public float F1088;

		public float F1089 = 2.6f;

		public float F1090 = 0.85f;

		public float F1091 = 36f;

		public bool F1092;
	}

	private sealed class T0113
	{
		public Transform F1093;

		public Transform F1094;

		public SkinnedMeshRenderer F1095;

		public Vector3 F1096;

		public Vector3 F1097;

		public bool F1098;

		public float F1099 = 0.42f;

		public float F1100 = 0.2f;

		public bool F1101;

		public int F1102;
	}

	private sealed class T0114
	{
		public Mesh F1103;

		public Matrix4x4 F1104;

		public float F1105;

		public float F1106;

		public Color F1107;

		public int F1108;
	}

	private readonly CheatConfig F0950;

	public static readonly string[] PetStyleNames = new string[10] { "Spirit Kitsune", "Dire Wolf", "Shadow Panther", "Mini Wyvern", "Celestial Owl", "Arcane Phoenix", "Cyber Drone", "Mini Seraph", "Astral Crystal", "Void Wisp" };

	public static readonly string[] PetBehaviorNames = new string[4] { "Shoulder Hover", "Orbit Guard", "Ground Trot", "Scout Lead" };

	public static readonly string[] AuraNames = new string[6] { "Fireflies", "Sakura Petals", "Ember Sparks", "Snowfall", "Cyber Matrix", "Starlight Orbit" };

	public static readonly string[] ChinaHatNames = new string[12]
	{
		"Neon Cone", "Cyber Halo", "Imperial Crown", "Demon Horns", "Orbiting Shards", "Cyber Tiara", "Seraph Sunburst", "Lich Overlord", "Golden Laurel", "Dragon Horns",
		"Valkyrie Diadem", "Solar Eclipse"
	};

	public static readonly string[] WingsNames = new string[8] { "Seraph Angel", "Abyssal Demon", "Cyber Valkyrie", "Elder Dragon", "Solar Phoenix", "Monarch Fae", "Frost Crystal", "Archangel 6-Wing" };

	public static readonly string[] TrailNames = new string[4] { "Hellfire", "Sub-Zero Ice", "Cyber Neon", "Rainbow Chroma" };

	private GameObject petRoot;

	private int F0958 = -1;

	private Material F0959;

	private Material F0960;

	private Material F0961;

	private Material F0962;

	private Material F0963;

	private Material F0964;

	private Material F0965;

	private Material F0966;

	private Material F0967;

	private Material F0968;

	private ParticleSystem petParticles;

	private static readonly List<Renderer> F0970 = new List<Renderer>(8);

	private readonly List<Mesh> F0971 = new List<Mesh>(32);

	private Transform F0972;

	private Transform F0973;

	private Transform F0974;

	private Transform F0975;

	private Transform F0976;

	private Transform F0977;

	private Vector3 F0978 = new Vector3(0.026f, 0.024f, 0.026f);

	private Vector3 F0979 = new Vector3(0.026f, 0.024f, 0.026f);

	private readonly Transform[] F0980 = new Transform[4];

	private readonly Transform[] F0981 = new Transform[4];

	private readonly List<List<Transform>> F0982 = new List<List<Transform>>(3);

	private readonly List<Transform> F0983 = new List<Transform>();

	private readonly List<Transform> F0984 = new List<Transform>();

	private readonly List<Transform> F0985 = new List<Transform>();

	private Transform F0986;

	private Transform F0987;

	private Transform F0988;

	private Transform F0989;

	private Transform F0990;

	private Transform F0991;

	private Transform F0992;

	private Transform F0993;

	private bool F0994;

	private float F0995 = 0.28f;

	private Vector3 F0996;

	private float F0997;

	private float F0998;

	private float F0999;

	private Quaternion F1000 = Quaternion.identity;

	private float F1001;

	private float F1002;

	private float F1003;

	private readonly List<T0109> F1004 = new List<T0109>();

	private GameObject F1005;

	private ParticleSystem F1006;

	private Material F1007;

	private int F1008 = -1;

	private GameObject F1009;

	private ParticleSystem F1010;

	private Material F1011;

	private readonly List<T0110> F1012 = new List<T0110>();

	private Material[] F1013;

	private MaterialPropertyBlock F1014;

	private Vector3 F1015;

	private bool F1016;

	private bool F1017;

	private T0111 F1018;

	private readonly Dictionary<int, T0111> F1019 = new Dictionary<int, T0111>();

	private Material F1020;

	private Material F1021;

	private Material F1022;

	private int F1023 = -1;

	private static readonly Vector3[] F1024 = new Vector3[6]
	{
		Vector3.right,
		-Vector3.right,
		Vector3.up,
		-Vector3.up,
		Vector3.forward,
		-Vector3.forward
	};

	private readonly Dictionary<int, T0113> F1025 = new Dictionary<int, T0113>();

	private T0112 F1026;

	private readonly Dictionary<int, T0112> F1027 = new Dictionary<int, T0112>();

	private readonly HashSet<int> F1028 = new HashSet<int>();

	private readonly List<int> F1029 = new List<int>(16);

	private Material F1030;

	private Material F1031;

	private Material F1032;

	private Material F1033;

	private int F1034 = -1;

	private bool F1035;

	private int F1036 = -1;

	private readonly List<T0114> F1037 = new List<T0114>();

	private Material F1038;

	private MaterialPropertyBlock F1039;

	private float F1040;

	private float F1041;

	private readonly List<Mesh> F1042 = new List<Mesh>(8);

	private readonly List<CombineInstance> F1043 = new List<CombineInstance>(8);

	private readonly Stack<Mesh> F1044 = new Stack<Mesh>(24);

	private static int PetGroundMask => RayMasks.BLOCK_COLLISION & -25171457;

	public CharacterCosmetics(CheatConfig P_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		F0950 = P_0;
	}

	private void EnablePreCullHook()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (!F1035)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Combine((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(OnPreCull));
			F1035 = true;
		}
	}

	private void DisablePreCullHook()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (F1035)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Remove((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(OnPreCull));
			F1035 = false;
		}
	}

	private void OnPreCull(Camera P_0)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		if ((Object)(object)P_0 == (Object)null || !WorldState.InWorld || F0950 == null || !F0950.Is3dFxAllowed || (!F0950.ChinaHat && !F0950.WingsEnabled))
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if (((Object)(object)instance != (Object)null && (Object)(object)P_0 != (Object)(object)instance) || F1036 == Time.frameCount)
		{
			return;
		}
		F1036 = Time.frameCount;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		F1041 = Time.unscaledTime;
		if (!F0950.PhotoStudioMode && (Object)(object)localPlayer.look != (Object)null && (int)localPlayer.look.perspective == 0)
		{
			if (F1018 != null && (Object)(object)F1018.F1063 != (Object)null && F1018.F1063.activeSelf)
			{
				F1018.F1063.SetActive(false);
			}
			if (F1026 != null && (Object)(object)F1026.F1073 != (Object)null && F1026.F1073.activeSelf)
			{
				F1026.F1073.SetActive(false);
			}
		}
		if (F0950.ChinaHat)
		{
			UpdateChinaHatTransform(localPlayer);
		}
		if (F0950.WingsEnabled)
		{
			UpdateWingTransform(localPlayer);
		}
	}

	public void Update()
	{
		F1041 = Time.unscaledTime;
		float num = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.05f);
		TickTransientFx(num);
		if (!WorldState.InWorld || !F0950.Is3dFxAllowed)
		{
			DisableAll();
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			DisableAll();
			return;
		}
		UpdateAura(localPlayer);
		UpdateFootprints(localPlayer);
		M1321(localPlayer, num);
		UpdateGhostTrail(localPlayer, num);
	}

	public void LateUpdate()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		F1041 = Time.unscaledTime;
		float num = Mathf.Clamp(Time.unscaledDeltaTime, 0.001f, 0.05f);
		if (!WorldState.InWorld || !F0950.Is3dFxAllowed)
		{
			DisableAll();
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			DisableAll();
			return;
		}
		if (F0950.ChinaHat || F0950.WingsEnabled)
		{
			EnablePreCullHook();
		}
		else
		{
			DisablePreCullHook();
		}
		if ((Object)(object)F1005 != (Object)null)
		{
			F1005.transform.position = ((Component)localPlayer).transform.position + Vector3.up * 1.05f;
		}
		if ((Object)(object)F1009 != (Object)null)
		{
			F1009.transform.position = ((Component)localPlayer).transform.position + Vector3.up * 0.08f;
		}
		M1292(localPlayer, num);
		UpdateChinaHat(localPlayer);
		UpdateWings(localPlayer, num);
	}

	public void DrawPetName(Camera P_0)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (F0950.Is3dFxAllowed && F0950.CompanionPet && F0950.PetShowName && !((Object)(object)petRoot == (Object)null) && petRoot.activeInHierarchy && !((Object)(object)P_0 == (Object)null))
		{
			string text = (string.IsNullOrEmpty(F0950.PetName) ? PetStyleNames[Mathf.Clamp(F0950.PetStyle, 0, PetStyleNames.Length - 1)] : F0950.PetName);
			float num = Mathf.Clamp(F0950.PetScale, 0.4f, 2.2f);
			Vector3 val = petRoot.transform.position + Vector3.up * (0.38f * num + 0.14f);
			if (GraphicsDraw.WorldToScreen(P_0, val, out var val2))
			{
				Color petColor = GetPetColor(F1041);
				GraphicsDraw.DrawText(val2.x, val2.y, text, petColor);
			}
		}
	}

	public void Shutdown()
	{
		DisablePreCullHook();
		DisposeMeshes();
		DestroyAura();
		M1324();
		M1342();
		M1363();
		DisposeGhostTrail();
		ClearTransients();
		if (F1025.Count > 0)
		{
			F1025.Clear();
		}
	}

	private void DisableAll()
	{
		DisablePreCullHook();
		DisposeMeshes();
		DestroyAura();
		M1324();
		M1342();
		M1363();
		DisposeGhostTrail();
		if (F1025.Count > 0)
		{
			F1025.Clear();
		}
	}

	private static Color RainbowColor(float P_0, float P_1 = 0.25f, float P_2 = 0f, float P_3 = 0.85f, float P_4 = 1f)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return Color.HSVToRGB(Mathf.Repeat(P_0 * P_1 + P_2, 1f), P_3, P_4);
	}

	private static void M1278(MaterialPropertyBlock P_0, Color P_1, Material P_2)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 != null)
		{
			P_0.SetColor("_Color", P_1);
			if ((Object)(object)P_2 != (Object)null && (Object)(object)P_2.shader != (Object)null)
			{
				string text = ((Object)P_2.shader).name ?? string.Empty;
				Color val = (Color)((text.Contains("Legacy") || text.StartsWith("Particles/", StringComparison.OrdinalIgnoreCase)) ? new Color(P_1.r * 0.55f, P_1.g * 0.55f, P_1.b * 0.55f, P_1.a * 0.85f) : P_1);
				P_0.SetColor("_TintColor", val);
			}
			else
			{
				P_0.SetColor("_TintColor", P_1);
			}
		}
	}

	private static bool IsPlayerAlive(Player P_0)
	{
		if ((Object)(object)P_0 != (Object)null && (Object)(object)P_0.life != (Object)null && !P_0.life.isDead)
		{
			return ((Component)P_0).gameObject.activeInHierarchy;
		}
		return false;
	}

	private static Vector3 M1280(Transform P_0, Vector3 P_1, Nullable P_2 = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		float num = -2f;
		Vector3 result = Vector3.up;
		for (int i = 0; i < F1024.Length; i++)
		{
			Vector3 val = F1024[i];
			if (P_2.HasValue && Mathf.Abs(Vector3.Dot(val, P_2.Value)) > 0.9f)
			{
				continue;
			}
			Vector3 val2 = P_0.TransformDirection(val);
			if (!(val2.sqrMagnitude < 0.0001f))
			{
				float num2 = Vector3.Dot(val2.normalized, P_1);
				if (num2 > num)
				{
					num = num2;
					result = val;
				}
			}
		}
		return result;
	}

	private T0113 M1281(Player P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		Transform val;
		if ((Object)(object)P_0.animator != (Object)null && (Object)(object)P_0.animator.thirdSkeleton != (Object)null)
		{
			val = P_0.animator.thirdSkeleton;
		}
		else
		{
			val = (((Object)(object)P_0.third != (Object)null) ? P_0.third.Find("Skeleton") : null);
		}
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		int instanceID = ((Object)val).GetInstanceID();
		if (!F1025.TryGetValue(instanceID, out var value) || value == null || (Object)(object)value.F1093 == (Object)null || (Object)(object)value.F1094 == (Object)null)
		{
			if (F1025.Count > 64)
			{
				F1025.Clear();
			}
			Transform val2 = val.Find("Spine");
			if ((Object)(object)val2 == (Object)null)
			{
				Transform[] componentsInChildren = ((Component)val).GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if ((Object)(object)componentsInChildren[i] != (Object)null && string.Equals(((Object)componentsInChildren[i]).name, "Spine", StringComparison.OrdinalIgnoreCase))
					{
						val2 = componentsInChildren[i];
						break;
					}
				}
			}
			Transform val3 = (((Object)(object)val2 != (Object)null) ? val2.Find("Skull") : null);
			if ((Object)(object)val3 == (Object)null)
			{
				val3 = PlayerInfoEsp.FindSkull(val);
			}
			SkinnedMeshRenderer val4 = null;
			if ((Object)(object)P_0.third != (Object)null)
			{
				Transform val5 = P_0.third.Find("Model_0") ?? P_0.third.Find("Model_1");
				if ((Object)(object)val5 != (Object)null)
				{
					val4 = ((Component)val5).GetComponent<SkinnedMeshRenderer>();
				}
				if ((Object)(object)val4 == (Object)null)
				{
					SkinnedMeshRenderer[] componentsInChildren2 = ((Component)P_0.third).GetComponentsInChildren<SkinnedMeshRenderer>(true);
					for (int j = 0; j < componentsInChildren2.Length; j++)
					{
						if ((Object)(object)componentsInChildren2[j] != (Object)null && ((Object)((Component)componentsInChildren2[j]).gameObject).name != "__thojyy_chams_fx")
						{
							val4 = componentsInChildren2[j];
							break;
						}
					}
				}
			}
			value = new T0113
			{
				F1093 = val2,
				F1094 = val3,
				F1095 = val4
			};
			F1025[instanceID] = value;
		}
		M1282(P_0, value);
		return value;
	}

	private static void M1282(Player P_0, T0113 P_1)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		if (P_1 == null || (Object)(object)P_1.F1094 == (Object)null || (Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return;
		}
		bool flag = ((Object)(object)P_0.stance == (Object)null || (int)P_0.stance.stance != 5) && Vector3.Dot(((Component)P_0).transform.up, Vector3.up) > 0.8f;
		Vector3 val2;
		if (!P_1.F1098 & flag)
		{
			Quaternion val = Quaternion.AngleAxis(((Object)(object)P_0.look != (Object)null) ? (Mathf.Clamp(P_0.look.pitch, 1f, 179f) - 90f) : 0f, ((Component)P_0).transform.right);
			val2 = val * ((Component)P_0).transform.up;
			Vector3 normalized = val2.normalized;
			val2 = val * ((Component)P_0).transform.forward;
			Vector3 normalized2 = val2.normalized;
			P_1.F1096 = M1280(P_1.F1094, normalized);
			P_1.F1097 = M1280(P_1.F1094, normalized2, P_1.F1096);
			P_1.F1098 = true;
		}
		if (!((!P_1.F1101 && P_1.F1098) & flag) || P_1.F1102 >= 10 || !((Object)(object)P_1.F1095 != (Object)null) || !((Renderer)P_1.F1095).enabled || !((Component)P_1.F1095).gameObject.activeInHierarchy || !((Object)(object)P_1.F1095.sharedMesh != (Object)null))
		{
			return;
		}
		P_1.F1102++;
		Mesh val3 = new Mesh();
		try
		{
			P_1.F1095.BakeMesh(val3);
			Vector3[] vertices = val3.vertices;
			if (vertices == null || vertices.Length < 16)
			{
				return;
			}
			Matrix4x4 val4 = Matrix4x4.TRS(((Component)P_1.F1095).transform.position, ((Component)P_1.F1095).transform.rotation, Vector3.one);
			Vector3 position = P_1.F1094.position;
			val2 = P_1.F1094.TransformDirection(P_1.F1096);
			Vector3 normalized3 = val2.normalized;
			float num = -1f;
			int num2 = 0;
			bool flag2 = (Object)(object)P_1.F1093 != (Object)null;
			Vector3 val5 = (flag2 ? Vector3.Lerp(P_1.F1093.position, position, 0.52f) : position);
			Vector3 val6;
			if (flag2)
			{
				val2 = position - P_1.F1093.position;
				if (val2.sqrMagnitude > 0.0004f)
				{
					val2 = position - P_1.F1093.position;
					val6 = val2.normalized;
					goto IL_02b4;
				}
			}
			val6 = ((Component)P_0).transform.up;
			goto IL_02b4;
			IL_02b4:
			Vector3 val7 = val6;
			Vector3 right = ((Component)P_0).transform.right;
			Vector3 val8 = -((Component)P_0).transform.forward;
			float num3 = -1f;
			int num4 = 0;
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 val9 = val4.MultiplyPoint3x4(vertices[i]);
				Vector3 val10 = val9 - position;
				float num5 = Vector3.Dot(val10, normalized3);
				if (num5 > 0.04f && num5 < 0.64f)
				{
					Vector3 val11 = val10 - normalized3 * num5;
					if (val11.sqrMagnitude < 0.0784f)
					{
						if (num5 > num)
						{
							num = num5;
						}
						num2++;
					}
				}
				if (!flag2)
				{
					continue;
				}
				Vector3 val12 = val9 - val5;
				if (!(Mathf.Abs(Vector3.Dot(val12, val7)) < 0.16f) || !(Mathf.Abs(Vector3.Dot(val12, right)) < 0.2f))
				{
					continue;
				}
				float num6 = Vector3.Dot(val12, val8);
				if (num6 > 0.06f && num6 < 0.34f)
				{
					if (num6 > num3)
					{
						num3 = num6;
					}
					num4++;
				}
			}
			if (num2 >= 6 && num > 0.2f)
			{
				P_1.F1099 = Mathf.Clamp(num, 0.34f, 0.54f);
				if (num4 >= 4 && num3 > 0.1f)
				{
					P_1.F1100 = Mathf.Clamp(num3, 0.16f, 0.26f);
				}
				P_1.F1101 = true;
			}
		}
		catch
		{
		}
		finally
		{
			Object.Destroy((Object)(object)val3);
		}
	}

	private void M1283(Player P_0, out Vector3 P_1, out Vector3 P_2, out Vector3 P_3)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Invalid comparison between Unknown and I4
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		T0113 t = M1281(P_0);
		Vector3 val;
		Vector3 val2;
		if ((Object)(object)P_0 != (Object)null && (Object)(object)((Component)P_0).transform != (Object)null)
		{
			val = ((Component)P_0).transform.up;
			if (val.sqrMagnitude > 0.0001f)
			{
				val = ((Component)P_0).transform.up;
				val2 = val.normalized;
				goto IL_0055;
			}
		}
		val2 = Vector3.up;
		goto IL_0055;
		IL_00a3:
		Vector3 val4;
		Vector3 val3 = val4;
		Transform f;
		Vector3 val5;
		Vector3 val6;
		if (t != null && (Object)(object)t.F1094 != (Object)null)
		{
			f = t.F1094;
			if (t.F1098)
			{
				P_2 = f.TransformDirection(t.F1096);
				P_3 = f.TransformDirection(t.F1097);
				goto IL_0196;
			}
			if ((Object)(object)t.F1093 != (Object)null)
			{
				val = f.position - t.F1093.position;
				if (val.sqrMagnitude > 0.0004f)
				{
					val = f.position - t.F1093.position;
					val5 = val.normalized;
					goto IL_014f;
				}
			}
			val5 = val6;
			goto IL_014f;
		}
		P_2 = val6;
		P_3 = val3;
		float num = 1.86f;
		if ((Object)(object)P_0 != (Object)null && (Object)(object)P_0.stance != (Object)null)
		{
			if ((int)P_0.stance.stance == 4)
			{
				num = 1.3f;
			}
			else if ((int)P_0.stance.stance == 5)
			{
				num = 0.48f;
			}
		}
		P_1 = (((Object)(object)P_0 != (Object)null) ? ((Component)P_0).transform.position : Vector3.zero) + val6 * num;
		return;
		IL_014f:
		Vector3 val7 = val5;
		Vector3 val8 = M1280(f, val7);
		Vector3 val9 = M1280(f, val3, val8);
		P_2 = f.TransformDirection(val8);
		P_3 = f.TransformDirection(val9);
		goto IL_0196;
		IL_0196:
		if (P_2.sqrMagnitude < 0.0001f)
		{
			P_2 = val6;
		}
		else
		{
			P_2.Normalize();
		}
		P_3 = Vector3.ProjectOnPlane(P_3, P_2);
		if (P_3.sqrMagnitude < 0.0001f)
		{
			P_3 = Vector3.ProjectOnPlane(val3, P_2);
		}
		if (P_3.sqrMagnitude < 0.0001f)
		{
			P_3 = Vector3.forward;
		}
		P_3.Normalize();
		float num2 = t.F1099;
		float num3 = num2;
		HumanClothes val10 = (((Object)(object)P_0.clothing != (Object)null) ? P_0.clothing.thirdClothes : null);
		if ((Object)(object)val10 != (Object)null)
		{
			Transform[] array = new Transform[2] { val10.hatModel, val10.hairModel };
			foreach (Transform val11 in array)
			{
				if ((Object)(object)val11 == (Object)null || !((Component)val11).gameObject.activeInHierarchy)
				{
					continue;
				}
				F0970.Clear();
				((Component)val11).GetComponentsInChildren<Renderer>(false, F0970);
				for (int j = 0; j < F0970.Count; j++)
				{
					Renderer val12 = F0970[j];
					if (!((Object)(object)val12 == (Object)null) && val12.enabled)
					{
						Bounds bounds = val12.bounds;
						Vector3 extents = bounds.extents;
						float num4 = Mathf.Abs(P_2.x) * extents.x + Mathf.Abs(P_2.y) * extents.y + Mathf.Abs(P_2.z) * extents.z;
						float num5 = Vector3.Dot(bounds.center - f.position, P_2) + num4;
						if (num5 > num3)
						{
							num3 = num5;
						}
					}
				}
			}
			F0970.Clear();
		}
		if (num3 > num2)
		{
			num2 = Mathf.Min(num2 + 0.24f, num3 + 0.012f);
		}
		else if ((Object)(object)P_0.clothing != (Object)null && (P_0.clothing.hat != 0 || ((Object)(object)val10 != (Object)null && val10.hair != 0)))
		{
			num2 += 0.055f;
		}
		P_1 = f.position + P_2 * num2;
		return;
		IL_0055:
		val6 = val2;
		if ((Object)(object)P_0 != (Object)null && (Object)(object)((Component)P_0).transform != (Object)null)
		{
			val = ((Component)P_0).transform.forward;
			if (val.sqrMagnitude > 0.0001f)
			{
				val = ((Component)P_0).transform.forward;
				val4 = val.normalized;
				goto IL_00a3;
			}
		}
		val4 = Vector3.forward;
		goto IL_00a3;
	}

	private static void M1284(Material P_0)
	{
		if ((Object)(object)P_0 != (Object)null && P_0.HasProperty("_Cull"))
		{
			P_0.SetInt("_Cull", 0);
		}
	}

	private void TickTransientFx(float P_0)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		Camera val = (((Object)(object)MainCamera.instance != (Object)null) ? MainCamera.instance : Camera.main);
		for (int num = F1004.Count - 1; num >= 0; num--)
		{
			T0109 t = F1004[num];
			if (t == null || (Object)(object)t.F1045 == (Object)null)
			{
				F1004.RemoveAt(num);
			}
			else
			{
				t.F1046 += P_0;
				if (t.F1046 >= t.F1047)
				{
					DisposeTransient(t);
					F1004.RemoveAt(num);
				}
				else
				{
					float num2 = Mathf.Clamp01(t.F1046 / Mathf.Max(0.001f, t.F1047));
					float num3 = FxTextureLibrary.EaseOutCubic(num2);
					float num4 = Mathf.Clamp01(1f - num2 * num2);
					if ((Object)(object)t.F1050 != (Object)null)
					{
						float num5 = 1f - FxTextureLibrary.EaseOutCubic(num2);
						t.F1050.widthMultiplier = Mathf.Max(0.005f, t.F1054 * num5);
						if ((Object)(object)t.F1048 != (Object)null)
						{
							FxTextureLibrary.SetMaterialColor(t.F1048, new Color(t.F1053.r, t.F1053.g, t.F1053.b, t.F1053.a * num4));
						}
					}
					if ((Object)(object)t.F1051 != (Object)null)
					{
						float num6 = 1f - num2;
						t.F1051.widthMultiplier = Mathf.Max(0.005f, t.F1055 * num6);
						if ((Object)(object)t.F1049 != (Object)null)
						{
							FxTextureLibrary.SetMaterialColor(t.F1049, new Color(t.F1053.r, t.F1053.g, t.F1053.b, t.F1053.a * 0.45f * num4));
						}
					}
					if ((Object)(object)t.F1052 != (Object)null)
					{
						if ((Object)(object)val != (Object)null)
						{
							Vector3 val2 = ((Component)val).transform.position - t.F1052.position;
							if (val2.sqrMagnitude > 0.0001f)
							{
								t.F1052.rotation = Quaternion.LookRotation(-val2.normalized, ((Component)val).transform.up);
							}
						}
						t.F1052.Rotate(0f, 0f, t.F1056 * t.F1046, (Space)1);
						float num7 = Mathf.Lerp(t.F1054, t.F1055, num3);
						t.F1052.localScale = new Vector3(num7, num7, num7);
						if ((Object)(object)t.F1048 != (Object)null)
						{
							float num8 = ((num2 < 0.15f) ? Mathf.Lerp(0.35f, 1f, num2 / 0.15f) : Mathf.Clamp01(1f - (num2 - 0.15f) / 0.85f));
							FxTextureLibrary.SetMaterialColor(t.F1048, new Color(t.F1053.r, t.F1053.g, t.F1053.b, t.F1053.a * num8));
						}
					}
				}
			}
		}
	}

	private static void DisposeTransient(T0109 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F1048 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1048);
			}
			if ((Object)(object)P_0.F1049 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1049);
			}
			if ((Object)(object)P_0.F1045 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1045);
			}
		}
	}

	private void ClearTransients()
	{
		for (int i = 0; i < F1004.Count; i++)
		{
			DisposeTransient(F1004[i]);
		}
		F1004.Clear();
	}

	private void SpawnPulse(Vector3 P_0, Texture2D P_1, Color P_2, float P_3, float P_4, float P_5, float P_6)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		GameObject val = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "SandboxTransientPulse", null, P_0, Vector3.one * P_3, null);
		val.layer = effectLayer;
		FxTextureLibrary.StripColliders(val);
		Material val2 = FxTextureLibrary.CreateAdditiveMaterial(P_1, P_2, 3160);
		MeshRenderer component = val.GetComponent<MeshRenderer>();
		if ((Object)(object)component != (Object)null)
		{
			((Renderer)component).sharedMaterial = val2;
		}
		F1004.Add(new T0109
		{
			F1045 = val,
			F1046 = 0f,
			F1047 = P_5,
			F1048 = val2,
			F1052 = val.transform,
			F1053 = P_2,
			F1054 = P_3,
			F1055 = P_4,
			F1056 = P_6
		});
	}

	private void SpawnRing(Vector3 P_0, Color P_1, Texture2D P_2, int P_3, float P_4, float P_5, float P_6)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		GameObject val = new GameObject("SandboxTransientBurst");
		val.transform.position = P_0;
		val.layer = effectLayer;
		FxTextureLibrary.StripColliders(val);
		Material val2 = FxTextureLibrary.CreateAdditiveMaterial(P_2, P_1, 3165);
		ParticleSystem val3 = FxTextureLibrary.AddParticleSystem(val, val2, (ParticleSystemSimulationSpace)1, P_3 + 8);
		MainModule main = val3.main;
		main.loop = false;
		main.duration = P_6;
		main.startLifetime = new MinMaxCurve(P_6 * 0.55f, P_6);
		main.startSpeed = new MinMaxCurve(P_4 * 0.45f, P_4);
		main.startSize = new MinMaxCurve(P_5 * 0.6f, P_5 * 1.25f);
		main.startColor = MinMaxGradient.op_Implicit(Color.white);
		main.gravityModifier = MinMaxCurve.op_Implicit(0.25f);
		main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		EmissionModule emission = val3.emission;
		emission.enabled = true;
		emission.rateOverTime = MinMaxCurve.op_Implicit(0f);
		emission.SetBursts(new Burst[1]
		{
			new Burst(0f, (short)P_3)
		});
		ShapeModule shape = val3.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = 0.14f;
		ColorOverLifetimeModule colorOverLifetime = val3.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val4 = new Gradient();
		val4.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(P_1, 0.4f),
			new GradientColorKey(P_1 * 0.5f, 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0.85f, 0.35f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val4);
		SizeOverLifetimeModule sizeOverLifetime = val3.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
		val3.Play();
		F1004.Add(new T0109
		{
			F1045 = val,
			F1046 = 0f,
			F1047 = P_6 + 0.15f,
			F1048 = val2,
			F1053 = P_1
		});
	}

	private void SpawnBeam(Vector3 P_0, Vector3 P_1, Color P_2)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		GameObject val = new GameObject("SandboxPetZapBeam");
		val.layer = effectLayer;
		Material val2 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.LightningArc, P_2, 3170);
		Material val3 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(P_2.r, P_2.g, P_2.b, 0.5f), 3165);
		Vector3[] array = new Vector3[11];
		Vector3 val4 = P_1 - P_0;
		float num = Mathf.Max(0.1f, val4.magnitude);
		Vector3 val5 = val4 / num;
		Vector3 val6 = Vector3.Cross(val5, Vector3.up);
		if (val6.sqrMagnitude < 0.001f)
		{
			val6 = Vector3.Cross(val5, Vector3.right);
		}
		val6.Normalize();
		Vector3 val7 = Vector3.Cross(val6, val5);
		Vector3 normalized = val7.normalized;
		for (int i = 0; i < 11; i++)
		{
			float num2 = (float)i / 10f;
			Vector3 val8 = Vector3.Lerp(P_0, P_1, num2);
			if (i > 0 && i < 10)
			{
				float num3 = Mathf.Sin(num2 * (float)Math.PI) * Mathf.Min(0.45f, num * 0.09f);
				val8 += val6 * Random.Range(0f - num3, num3) + normalized * Random.Range(0f - num3, num3);
			}
			array[i] = val8;
		}
		GameObject val9 = new GameObject("ZapMain");
		val9.transform.SetParent(val.transform, false);
		val9.layer = effectLayer;
		LineRenderer val10 = val9.AddComponent<LineRenderer>();
		((Renderer)val10).sharedMaterial = val2;
		val10.useWorldSpace = true;
		val10.positionCount = 11;
		val10.SetPositions(array);
		val10.numCapVertices = 2;
		val10.numCornerVertices = 2;
		val10.startColor = Color.Lerp(P_2, Color.white, 0.45f);
		val10.endColor = P_2;
		val10.widthMultiplier = 0.085f;
		((Renderer)val10).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val10).receiveShadows = false;
		GameObject val11 = new GameObject("ZapGlow");
		val11.transform.SetParent(val.transform, false);
		val11.layer = effectLayer;
		LineRenderer val12 = val11.AddComponent<LineRenderer>();
		((Renderer)val12).sharedMaterial = val3;
		val12.useWorldSpace = true;
		val12.positionCount = 11;
		val12.SetPositions(array);
		val12.startColor = new Color(P_2.r, P_2.g, P_2.b, 0.55f);
		val12.endColor = new Color(P_2.r, P_2.g, P_2.b, 0.35f);
		val12.widthMultiplier = 0.22f;
		((Renderer)val12).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val12).receiveShadows = false;
		FxTextureLibrary.StripColliders(val);
		F1004.Add(new T0109
		{
			F1045 = val,
			F1046 = 0f,
			F1047 = 0.26f,
			F1048 = val2,
			F1049 = val3,
			F1050 = val10,
			F1051 = val12,
			F1053 = P_2,
			F1054 = 0.085f,
			F1055 = 0.22f
		});
		SpawnPulse(P_1, FxTextureLibrary.RingShockwave, P_2, 0.16f, 0.92f, 0.28f, 180f);
		SpawnPulse(P_1, FxTextureLibrary.StarGlint, Color.Lerp(P_2, Color.white, 0.5f), 0.12f, 0.65f, 0.22f, -220f);
		SpawnRing(P_1, P_2, FxTextureLibrary.SparkStreak, 14, 4.2f, 0.16f, 0.36f);
	}

	private Color GetPetColor(float P_0)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (F0950.PetRainbow || F0950.PetColorIdx == 0)
		{
			return RainbowColor(P_0, 0.3f, 0f, 0.84f);
		}
		return UiTheme.M0468(F0950.PetColorIdx);
	}

	private void M1292(Player P_0, float P_1)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		if (!F0950.CompanionPet)
		{
			DisposeMeshes();
			return;
		}
		if (((Object)(object)P_0.life != (Object)null && P_0.life.isDead) || ((Object)(object)P_0.movement != (Object)null && (Object)(object)P_0.movement.getVehicle() != (Object)null))
		{
			if ((Object)(object)petRoot != (Object)null && petRoot.activeSelf)
			{
				petRoot.SetActive(false);
			}
			return;
		}
		int num = Mathf.Clamp(F0950.PetStyle, 0, PetStyleNames.Length - 1);
		if ((Object)(object)petRoot == (Object)null || F0958 != num)
		{
			M1299(P_0, num);
		}
		if ((Object)(object)petRoot == (Object)null)
		{
			return;
		}
		if (!petRoot.activeSelf)
		{
			petRoot.SetActive(true);
		}
		Transform val = (((Object)(object)P_0.look != (Object)null && (Object)(object)P_0.look.aim != (Object)null) ? P_0.look.aim : ((Component)P_0).transform);
		Vector3 val2 = Vector3.ProjectOnPlane(val.forward, Vector3.up);
		if (val2.sqrMagnitude < 0.001f)
		{
			val2 = ((Component)P_0).transform.forward;
		}
		val2.Normalize();
		Vector3 val3 = Vector3.Cross(Vector3.up, val2);
		Vector3 normalized = val3.normalized;
		float num2 = Mathf.Clamp(F0950.PetScale, 0.4f, 2.2f);
		float num3 = Mathf.Clamp(F0950.PetDistance, 0.4f, 2.5f);
		petRoot.transform.localScale = Vector3.one * num2;
		int num4 = Mathf.Clamp(F0950.PetBehavior, 0, PetBehaviorNames.Length - 1);
		float num5 = (Mathf.Sin(F1041 * 2.4f) + 0.35f * Mathf.Sin(F1041 * 5.1f)) * 0.075f;
		float num6;
		if (!((Object)(object)P_0.movement != (Object)null) || !((Object)(object)P_0.movement.controller != (Object)null))
		{
			num6 = 0f;
		}
		else
		{
			val3 = Vector3.ProjectOnPlane(P_0.movement.controller.velocity, Vector3.up);
			num6 = val3.magnitude;
		}
		bool flag = num6 > 0.45f || ((Object)(object)P_0.movement != (Object)null && P_0.movement.isMoving);
		bool flag2 = false;
		float num7 = 0f;
		Vector3 val4;
		switch (num4)
		{
		case 1:
		{
			float num13 = F1041 * 1.15f;
			float num14 = (1.38f + 0.12f * Mathf.Sin(F1041 * 1.7f)) * num3;
			val4 = ((Component)P_0).transform.position + Vector3.up * (1.36f + num5 * 1.1f) + new Vector3(Mathf.Cos(num13) * num14, 0f, Mathf.Sin(num13) * num14);
			break;
		}
		case 2:
		{
			Vector3 val5 = ((Component)P_0).transform.position + normalized * (0.94f * num3) - val2 * (0.3f * num3);
			RaycastHit val6 = default;
			if (Physics.Raycast(val5 + Vector3.up * 2.3f, Vector3.down, ref val6, 6f, PetGroundMask, (QueryTriggerInteraction)1) && val6.normal.y > 0.35f)
			{
				flag2 = true;
				float num11 = (F0994 ? F0995 : 0.62f) * num2;
				float num12 = (F0994 ? 0f : (num5 * 0.7f));
				val4 = new Vector3(val5.x, val6.point.y + num11 + num12, val5.z);
				Vector3 val7 = Vector3.ProjectOnPlane(val2, val6.normal);
				if (val7.sqrMagnitude > 0.001f)
				{
					val7.Normalize();
					num7 = Mathf.Clamp((0f - Mathf.Asin(Mathf.Clamp(val7.y, -0.7f, 0.7f))) * 57.29578f, -32f, 32f);
				}
			}
			else
			{
				val4 = val5 + Vector3.up * (1.15f + num5);
			}
			break;
		}
		case 3:
		{
			float num8 = (flag ? (1.45f * num3) : (-0.28f * num3));
			float num9 = (flag ? (0.62f * num3) : (0.72f * num3));
			float num10 = (flag ? 1.48f : 1.66f);
			val4 = ((Component)P_0).transform.position + Vector3.up * (num10 + num5) + normalized * num9 + val2 * num8;
			break;
		}
		default:
			val4 = ((Component)P_0).transform.position + Vector3.up * (1.58f + num5) + normalized * (0.76f * num3) - val2 * (0.44f * num3);
			break;
		}
		Vector3 position = petRoot.transform.position;
		val3 = val4 - position;
		if (val3.sqrMagnitude > 320f)
		{
			petRoot.transform.position = val4;
			F0996 = Vector3.zero;
		}
		else
		{
			float num15 = (flag2 ? 0.13f : 0.18f);
			petRoot.transform.position = Vector3.SmoothDamp(position, val4, ref F0996, num15, 42f, P_1);
		}
		Vector3 val8 = Vector3.ProjectOnPlane(F0996, Vector3.up);
		float magnitude = val8.magnitude;
		float magnitude2 = F0996.magnitude;
		Vector3 val9 = ((((num4 == 1) | flag2) && magnitude > 0.32f) ? val8.normalized : val2);
		if (val9.sqrMagnitude < 0.001f)
		{
			val9 = val2;
		}
		val3 = Vector3.Cross(Vector3.up, val9);
		Vector3 normalized2 = val3.normalized;
		F0999 = Mathf.Lerp(F0999, num7, 1f - Mathf.Exp((0f - P_1) * 10f));
		float num16 = Vector3.Dot(normalized2, F0996);
		float num17 = Vector3.Dot(val9, F0996);
		float num18 = (flag2 ? Mathf.Clamp((0f - num16) * 3.2f, -16f, 16f) : Mathf.Clamp((0f - num16) * 6.8f, -34f, 34f));
		float num19 = (flag2 ? F0999 : Mathf.Clamp(num17 * 3.4f, -20f, 22f));
		float num20 = (flag2 ? 0f : (Mathf.Sin(F1041 * 0.92f) * 6.5f));
		Quaternion val10 = Quaternion.LookRotation(val9, Vector3.up) * Quaternion.Euler(num19, num20, num18);
		petRoot.transform.rotation = Quaternion.Slerp(petRoot.transform.rotation, val10, 1f - Mathf.Exp((0f - P_1) * 11f));
		if (!F0950.PhotoStudioMode && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0 && (Object)(object)MainCamera.instance != (Object)null)
		{
			float num21 = 0.52f + 0.15f * num2;
			val3 = petRoot.transform.position - ((Component)MainCamera.instance).transform.position;
			bool flag3 = val3.sqrMagnitude < num21 * num21;
			if (petRoot.activeSelf == flag3)
			{
				petRoot.SetActive(!flag3);
			}
			if (flag3)
			{
				return;
			}
		}
		Color petColor = GetPetColor(F1041);
		Color val11 = Color.Lerp(petColor, Color.white, 0.52f);
		Color val12 = new Color(petColor.r, petColor.g, petColor.b, 0.78f);
		float num22 = num switch
		{
			6 => 0.16f, 
			8 => 0.36f, 
			_ => 0.18f, 
		};
		float num23 = ((num == 8) ? 0.52f : 0.34f);
		if ((Object)(object)F0959 != (Object)null)
		{
			FxTextureLibrary.M0544(F0959, petColor, num22);
		}
		if ((Object)(object)F0960 != (Object)null)
		{
			FxTextureLibrary.M0544(F0960, (num == 2) ? petColor : val11, num23);
		}
		if ((Object)(object)F0962 != (Object)null)
		{
			FxTextureLibrary.M0544(F0962, Color.Lerp(new Color(0.86f, 0.8f, 0.64f, 1f), val11, 0.32f), 0.14f);
		}
		if ((Object)(object)F0963 != (Object)null)
		{
			FxTextureLibrary.M0544(F0963, (num == 0 || num == 5) ? val11 : petColor, 1.45f);
		}
		if ((Object)(object)F0965 != (Object)null)
		{
			FxTextureLibrary.SetMaterialColor(F0965, new Color(petColor.r, petColor.g, petColor.b, 0.72f));
		}
		if ((Object)(object)F0966 != (Object)null)
		{
			FxTextureLibrary.SetMaterialColor(F0966, val12);
		}
		if ((Object)(object)F0967 != (Object)null)
		{
			FxTextureLibrary.SetMaterialColor(F0967, new Color(val11.r, val11.g, val11.b, 0.85f));
		}
		if ((Object)(object)F0968 != (Object)null)
		{
			FxTextureLibrary.SetMaterialColor(F0968, petColor);
		}
		if ((Object)(object)petParticles != (Object)null)
		{
			MainModule main = petParticles.main;
			main.startSize = new MinMaxCurve(0.06f * num2, 0.14f * num2);
			EmissionModule emission = petParticles.emission;
			float num24 = ((flag2 && F0994) ? 3f : 7f);
			emission.rateOverTime = MinMaxCurve.op_Implicit(num24 + Mathf.Min(magnitude2 * 4.5f, 26f));
		}
		M1294(P_0, val, num, magnitude2, magnitude, flag2, num2, P_1);
		if (F0950.PetCombatZap)
		{
			F1002 -= P_1;
			if (F1002 <= 0f)
			{
				F1002 = 1.65f;
				M1311(petRoot.transform.position, petColor);
			}
		}
		if (F0950.PetLootMagnet)
		{
			F1003 -= P_1;
			if (F1003 <= 0f)
			{
				F1003 = 0.85f;
				M1312(petRoot.transform.position, val11);
			}
		}
	}

	private Vector3 SampleGroundHeight(Player P_0, Transform P_1)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = petRoot.transform.position;
		if (ZombieManager.regions != null)
		{
			Zombie val = null;
			float num = 256f;
			for (int i = 0; i < ZombieManager.regions.Length; i++)
			{
				ZombieRegion val2 = ZombieManager.regions[i];
				if (val2 == null || val2.zombies == null)
				{
					continue;
				}
				for (int j = 0; j < val2.zombies.Count; j++)
				{
					Zombie val3 = val2.zombies[j];
					if (!((Object)(object)val3 == (Object)null) && !val3.isDead && !((Object)(object)((Component)val3).transform == (Object)null))
					{
						Vector3 val4 = ((Component)val3).transform.position - position;
						float sqrMagnitude = val4.sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							val = val3;
						}
					}
				}
			}
			if ((Object)(object)val != (Object)null)
			{
				return PlayerInfoEsp.GetZombieHeadPosition(val, true);
			}
		}
		if ((Object)(object)P_1 != (Object)null)
		{
			return P_1.position + P_1.forward * 14f;
		}
		return position + petRoot.transform.forward * 5f;
	}

	private void M1294(Player P_0, Transform P_1, int P_2, float P_3, float P_4, bool P_5, float P_6, float P_7)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
		Camera val = (((Object)(object)MainCamera.instance != (Object)null) ? MainCamera.instance : Camera.main);
		if (F1041 >= F1001)
		{
			F1001 = F1041 + Random.Range(3.1f, 5.8f);
		}
		float num = F1001 - F1041;
		float num2 = ((num < 0.13f) ? Mathf.Clamp01(Mathf.Abs(num - 0.065f) / 0.065f) : 1f);
		float num3 = ((P_2 == 6) ? 1f : Mathf.Lerp(0.12f, 1f, num2));
		if ((Object)(object)F0976 != (Object)null)
		{
			F0976.localScale = new Vector3(F0978.x, F0978.y * num3, F0978.z);
		}
		if ((Object)(object)F0977 != (Object)null)
		{
			F0977.localScale = new Vector3(F0979.x, F0979.y * num3, F0979.z);
		}
		if ((Object)(object)F0974 != (Object)null || (Object)(object)F0975 != (Object)null)
		{
			float num4 = Mathf.Clamp01(P_4 / 7f) * 22f;
			float num5 = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(F1041 * 2.9f)), 12f) * 14f;
			float num6 = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(F1041 * 3.4f + 1.7f)), 12f) * 14f;
			if ((Object)(object)F0974 != (Object)null)
			{
				F0974.localRotation = Quaternion.Euler(0f - num4 + num5 * 0.4f, 0f, 16f + num5);
			}
			if ((Object)(object)F0975 != (Object)null)
			{
				F0975.localRotation = Quaternion.Euler(0f - num4 + num6 * 0.4f, 0f, -16f - num6);
			}
		}
		if ((Object)(object)F0973 != (Object)null)
		{
			Quaternion val2 = Quaternion.identity;
			if (F0950.PetRealisticTracking)
			{
				Vector3 val3 = SampleGroundHeight(P_0, P_1);
				Vector3 val4 = (((Object)(object)F0973.parent != (Object)null) ? (F0973.parent.InverseTransformPoint(val3) - F0973.localPosition) : petRoot.transform.InverseTransformPoint(val3));
				if (val4.sqrMagnitude > 0.01f)
				{
					val4.Normalize();
					float num7 = Mathf.Clamp(Mathf.Atan2(val4.x, Mathf.Max(0.15f, val4.z)) * 57.29578f, -48f, 48f);
					float num8 = Mathf.Clamp((0f - Mathf.Asin(Mathf.Clamp(val4.y, -0.75f, 0.75f))) * 57.29578f, -28f, 30f);
					float num9 = ((P_4 < 0.35f && P_2 <= 5) ? (Mathf.Sin(F1041 * 1.35f) * 7.5f) : 0f);
					val2 = Quaternion.Euler(num8, num7, num9);
				}
			}
			F1000 = Quaternion.Slerp(F1000, val2, 1f - Mathf.Exp((0f - P_7) * 9.5f));
			F0973.localRotation = F1000;
		}
		if (F0994)
		{
			float num10 = (F0950.PetRealisticTracking ? Mathf.Clamp01(P_4 / 2.2f) : 0f);
			F0998 = Mathf.Lerp(F0998, num10, 1f - Mathf.Exp((0f - P_7) * 9f));
			float num11 = Mathf.Lerp(4.5f, 12.5f, Mathf.Clamp01(P_4 / 7.5f));
			F0997 = Mathf.Repeat(F0997 + P_7 * num11 * (0.25f + 0.75f * F0998), (float)Math.PI * 200f);
			bool flag = P_4 > 5.4f;
			float[] array = ((!flag) ? new float[4]
			{
				0f,
				(float)Math.PI,
				(float)Math.PI,
				0f
			} : new float[4] { 0f, 0.45f, 3.3415928f, 3.7915926f });
			for (int i = 0; i < 4; i++)
			{
				Transform val5 = F0980[i];
				if ((Object)(object)val5 == (Object)null)
				{
					continue;
				}
				Transform val6 = F0981[i];
				if (P_5)
				{
					float num12 = F0997 + array[i];
					float num13 = Mathf.Sin(num12) * 34f * F0998;
					float num14 = Mathf.Max(0f, Mathf.Cos(num12)) * 38f * F0998;
					float num15 = ((i >= 2) ? 8f : (-4f)) * (1f - F0998);
					val5.localRotation = Quaternion.Euler(num13 + num15 - num14 * 0.35f, 0f, 0f);
					if ((Object)(object)val6 != (Object)null)
					{
						val6.localRotation = Quaternion.Euler(num14 + 10f * (1f - F0998), 0f, 0f);
					}
				}
				else
				{
					float num16 = Mathf.Sin(F1041 * 3.4f + (float)i * 0.8f) * 8f;
					float num17 = ((i < 2) ? 28f : 42f);
					val5.localRotation = Quaternion.Euler(num17 + num16, 0f, 0f);
					if ((Object)(object)val6 != (Object)null)
					{
						val6.localRotation = Quaternion.Euler((i < 2) ? 36f : (-28f), 0f, 0f);
					}
				}
			}
			if ((Object)(object)F0972 != (Object)null)
			{
				float num18 = 1f + Mathf.Sin(F1041 * 3.1f) * 0.024f;
				float num19 = (P_5 ? (Mathf.Abs(Mathf.Sin(F0997)) * 0.036f * F0998) : 0f);
				float num20 = ((P_5 & flag) ? (Mathf.Cos(F0997) * 6.5f * F0998) : 0f);
				F0972.localPosition = new Vector3(0f, num19, 0f);
				F0972.localRotation = Quaternion.Euler(num20, 0f, 0f);
				F0972.localScale = new Vector3(num18, num18, 1f);
			}
		}
		else if ((Object)(object)F0972 != (Object)null)
		{
			float num21 = 1f + Mathf.Sin(F1041 * 2.8f) * 0.022f;
			F0972.localScale = new Vector3(num21, num21, num21);
		}
		float num22 = 1f + Mathf.Min(P_3 * 0.12f, 0.85f);
		for (int j = 0; j < F0982.Count; j++)
		{
			List<Transform> list = F0982[j];
			if (list == null)
			{
				continue;
			}
			float num23 = ((F0982.Count > 1) ? (((float)j - (float)(F0982.Count - 1) * 0.5f) * 24f) : 0f);
			for (int k = 0; k < list.Count; k++)
			{
				if (!((Object)(object)list[k] == (Object)null))
				{
					float num24 = F1041 * 4.8f - (float)k * 0.72f + (float)j * 0.65f;
					float num25 = ((k == 0) ? num23 : 0f) + Mathf.Sin(num24) * (12f + (float)k * 6.5f) * num22;
					float num26 = ((k == 0 && P_2 <= 1) ? 24f : (-5f)) + Mathf.Cos(num24 * 0.75f) * (5f + (float)k * 3.2f);
					list[k].localRotation = Quaternion.Euler(num26, num25, 0f);
				}
			}
		}
		if ((Object)(object)F0986 != (Object)null && (Object)(object)F0988 != (Object)null)
		{
			float num27 = ((P_2 == 4) ? 5.6f : 6.4f) + Mathf.Min(P_3 * 0.55f, 4.2f);
			float num28 = ((P_5 && P_4 < 0.4f && (P_2 == 3 || P_2 == 4)) ? 0.28f : 1f);
			float num29 = Mathf.Sin(F1041 * num27) * 28f * num28;
			float num30 = Mathf.Sin(F1041 * num27 - 0.48f) * 24f * num28;
			float num31 = ((P_5 && P_4 < 0.4f && P_2 == 4) ? 38f : 16f);
			F0986.localRotation = Quaternion.Euler(0f, 0f - num31 + num29 * 0.25f, 14f + num29);
			if ((Object)(object)F0987 != (Object)null)
			{
				F0987.localRotation = Quaternion.Euler(0f, -8f, 6f + num30);
			}
			F0988.localRotation = Quaternion.Euler(0f, num31 - num29 * 0.25f, -14f - num29);
			if ((Object)(object)F0989 != (Object)null)
			{
				F0989.localRotation = Quaternion.Euler(0f, 8f, -6f - num30);
			}
			for (int l = 0; l + 1 < F0985.Count; l += 2)
			{
				float num32 = ((l == 0) ? 0.55f : (-0.6f));
				float num33 = Mathf.Sin(F1041 * num27 + num32) * 22f;
				float num34 = ((l == 0) ? 34f : (-26f));
				if ((Object)(object)F0985[l] != (Object)null)
				{
					F0985[l].localRotation = Quaternion.Euler(0f, -22f, num34 + num33);
				}
				if ((Object)(object)F0985[l + 1] != (Object)null)
				{
					F0985[l + 1].localRotation = Quaternion.Euler(0f, 22f, 0f - num34 - num33);
				}
			}
		}
		for (int m = 0; m < F0984.Count; m++)
		{
			if (!((Object)(object)F0984[m] == (Object)null))
			{
				float num35 = ((m % 2 == 0) ? 1f : (-1f));
				F0984[m].Rotate(0f, (540f + P_3 * 65f) * num35 * P_7, 0f, (Space)1);
			}
		}
		if ((Object)(object)F0992 != (Object)null)
		{
			float num36 = 1f + 0.24f * Mathf.Sin(F1041 * 24f) + Mathf.Min(P_3 * 0.08f, 0.5f);
			F0992.localScale = new Vector3(0.36f * num36, 0.36f * num36, 0.36f * num36);
		}
		if ((Object)(object)F0990 != (Object)null)
		{
			F0990.Rotate((P_2 == 7) ? (65f * P_7) : 0f, 95f * P_7, 110f * P_7, (Space)1);
		}
		if ((Object)(object)F0991 != (Object)null)
		{
			F0991.Rotate(-85f * P_7, -70f * P_7, 90f * P_7, (Space)1);
		}
		if ((Object)(object)F0993 != (Object)null && (Object)(object)val != (Object)null)
		{
			Vector3 val7 = ((Component)val).transform.position - F0993.position;
			if (val7.sqrMagnitude > 0.001f)
			{
				F0993.rotation = Quaternion.LookRotation(-val7.normalized, ((Component)val).transform.up);
			}
			float num37 = 0.54f + 0.08f * Mathf.Sin(F1041 * 4.2f);
			F0993.localScale = new Vector3(num37, num37, num37);
		}
		if (F0983.Count <= 0)
		{
			return;
		}
		int count = F0983.Count;
		for (int n = 0; n < count; n++)
		{
			Transform val8 = F0983[n];
			if (!((Object)(object)val8 == (Object)null))
			{
				float num38 = F1041 * ((P_2 == 9) ? 2.7f : 2.1f) + (float)n * ((float)Math.PI * 2f / (float)count);
				float num39;
				if (P_2 == 9)
				{
					num39 = 0.34f;
				}
				else
				{
					num39 = ((n % 2 == 0) ? 0.36f : 0.26f);
				}
				float num40 = Mathf.Sin(F1041 * 2.9f + (float)n * 1.3f) * 0.15f;
				val8.localPosition = new Vector3(Mathf.Cos(num38) * num39, num40, Mathf.Sin(num38) * num39);
				val8.localRotation = Quaternion.Euler(F1041 * 90f + (float)n * 40f, num38 * 57.29578f, 22f);
			}
		}
	}

	private void M1295(Transform P_0, bool P_1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			if (P_1)
			{
				F0976 = P_0;
				F0978 = P_0.localScale;
			}
			else
			{
				F0977 = P_0;
				F0979 = P_0.localScale;
			}
		}
	}

	private Transform M1296(string P_0, Transform P_1, Vector3 P_2, Vector3 P_3, bool P_4, bool P_5 = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(P_0);
		val.transform.SetParent(P_1, false);
		val.transform.localPosition = P_2;
		val.transform.localScale = P_3;
		Material val2 = (((Object)(object)F0963 != (Object)null) ? F0963 : F0960);
		Material val3 = (((Object)(object)F0964 != (Object)null) ? F0964 : F0961);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, P_0 + "_Iris", val.transform, Vector3.zero, Vector3.one, val2);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, P_0 + "_Pupil", val.transform, new Vector3(0f, 0f, 0.34f), new Vector3(P_5 ? 0.34f : 0.56f, 0.66f, 0.45f), val3);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, P_0 + "_Catchlight", val.transform, new Vector3(P_4 ? 0.18f : (-0.18f), 0.22f, 0.46f), new Vector3(0.24f, 0.24f, 0.2f), F0960);
		M1295(val.transform, P_4);
		return val.transform;
	}

	private GameObject M1297(string P_0, Transform P_1, Vector3 P_2, Quaternion P_3, Mesh P_4, Material P_5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		GameObject val = new GameObject(P_0);
		val.transform.SetParent(P_1, false);
		val.transform.localPosition = P_2;
		val.transform.localRotation = P_3;
		val.AddComponent<MeshFilter>().sharedMesh = P_4;
		MeshRenderer val2 = val.AddComponent<MeshRenderer>();
		((Renderer)val2).sharedMaterial = P_5;
		((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val2).receiveShadows = false;
		if ((Object)(object)P_4 != (Object)null)
		{
			F0971.Add(P_4);
		}
		return val;
	}

	private static Mesh M1298(Vector3[] P_0, Vector2[] P_1, Nullable P_2, Nullable P_3, Color P_4, Color P_5)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		int num = P_0.Length;
		List<Vector3> list = new List<Vector3>(num * 13 + 4);
		List<Color> list2 = new List<Color>(num * 13 + 4);
		List<int> list3 = new List<int>(num * 12 * 6 + 72);
		int num2 = -1;
		if (P_3.HasValue)
		{
			num2 = list.Count;
			list.Add(P_3.Value);
			list2.Add(Color.Lerp(P_4, P_5, 0.35f));
		}
		int count = list.Count;
		for (int i = 0; i < num; i++)
		{
			Vector3 val = P_0[i];
			Vector3 val2 = ((i > 0) ? P_0[i - 1] : (P_3 ?? val));
			Vector3 val3 = ((i + 1 < num) ? P_0[i + 1] : (P_2 ?? val)) - val2;
			if (val3.sqrMagnitude < 1E-05f)
			{
				val3 = Vector3.forward;
			}
			val3.Normalize();
			Vector3 val4 = Vector3.Cross((Mathf.Abs(Vector3.Dot(val3, Vector3.up)) > 0.92f) ? Vector3.forward : Vector3.up, val3);
			Vector3 normalized = val4.normalized;
			val4 = Vector3.Cross(val3, normalized);
			Vector3 normalized2 = val4.normalized;
			float x = P_1[i].x;
			float y = P_1[i].y;
			for (int j = 0; j <= 12; j++)
			{
				float num3 = (float)j * ((float)Math.PI / 6f);
				float num4 = Mathf.Cos(num3);
				float num5 = Mathf.Sin(num3);
				Vector3 item = val + normalized * (num4 * x) + normalized2 * (num5 * y);
				list.Add(item);
				float num6 = Mathf.Clamp01(0.5f + 0.5f * num5);
				list2.Add(Color.Lerp(P_5, P_4, num6));
			}
		}
		int num7 = -1;
		if (P_2.HasValue)
		{
			num7 = list.Count;
			list.Add(P_2.Value);
			list2.Add(P_5);
		}
		int num8 = 13;
		if (num2 >= 0)
		{
			for (int k = 0; k < 12; k++)
			{
				list3.Add(num2);
				list3.Add(count + k + 1);
				list3.Add(count + k);
			}
		}
		for (int l = 0; l < num - 1; l++)
		{
			int num9 = count + l * num8;
			int num10 = count + (l + 1) * num8;
			for (int m = 0; m < 12; m++)
			{
				list3.Add(num9 + m);
				list3.Add(num10 + m);
				list3.Add(num9 + m + 1);
				list3.Add(num9 + m + 1);
				list3.Add(num10 + m);
				list3.Add(num10 + m + 1);
			}
		}
		if (num7 >= 0)
		{
			int num11 = count + (num - 1) * num8;
			for (int n = 0; n < 12; n++)
			{
				list3.Add(num11 + n);
				list3.Add(num7);
				list3.Add(num11 + n + 1);
			}
		}
		return M1334(list, list2, list3);
	}

	private void M1299(Player P_0, int P_1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected Obj, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected Obj, but got Unknown
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		DisposeMeshes();
		F0958 = P_1;
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Color petColor = GetPetColor(F1041);
		Color val = Color.Lerp(petColor, Color.white, 0.52f);
		bool flag = P_1 == 6;
		bool flag2 = P_1 == 8;
		ref Material f = ref F0959;
		Color val2 = petColor;
		float num;
		if (flag)
		{
			num = 0.68f;
		}
		else
		{
			num = (flag2 ? 0.28f : 0.14f);
		}
		ref Material reference = ref f;
		Color val3 = val2;
		float num2 = num;
		float num3;
		if (flag)
		{
			num3 = 0.8f;
		}
		else
		{
			num3 = (flag2 ? 0.92f : 0.54f);
		}
		ref Material reference2 = ref reference;
		Color val4 = val3;
		float num4 = num2;
		float num5 = num3;
		float num6;
		if (flag2)
		{
			num6 = 0.36f;
		}
		else
		{
			num6 = (flag ? 0.16f : 0.18f);
		}
		reference2 = FxTextureLibrary.CreateStandardMaterial(val4, num4, num5, num6);
		F0960 = FxTextureLibrary.CreateStandardMaterial(val, flag ? 0.72f : 0.24f, flag2 ? 0.9f : 0.72f, flag2 ? 0.52f : 0.34f, 2002);
		F0961 = FxTextureLibrary.CreateStandardMaterial(new Color(0.1f, 0.11f, 0.15f, 1f), 0.18f, 0.44f, 0.03f, 2001);
		F0962 = FxTextureLibrary.CreateStandardMaterial(Color.Lerp(new Color(0.86f, 0.8f, 0.64f, 1f), val, 0.32f), 0.88f, 0.84f, 0.14f, 2003);
		F0963 = FxTextureLibrary.CreateStandardMaterial((P_1 == 0 || P_1 == 5) ? val : petColor, 0.05f, 0.9f, 1.45f, 2006);
		F0964 = FxTextureLibrary.CreateStandardMaterial(new Color(0.02f, 0.02f, 0.03f, 1f), 0.08f, 0.94f, 0f, 2007);
		F0965 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SurfaceGrain, new Color(petColor.r, petColor.g, petColor.b, 0.72f), 3096);
		M1284(F0965);
		F0966 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(petColor.r, petColor.g, petColor.b, 0.78f), 3145);
		F0967 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.MagicRune, val);
		F0968 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, petColor, 3140);
		Vector3 position = ((Component)P_0).transform.position + Vector3.up * 1.55f;
		petRoot = new GameObject("SandboxCompanionPet");
		petRoot.transform.position = position;
		petRoot.layer = effectLayer;
		GameObject val5 = new GameObject("PetBodyPivot");
		val5.transform.SetParent(petRoot.transform, false);
		F0972 = val5.transform;
		F0994 = false;
		F0995 = 0.28f;
		switch (P_1)
		{
		case 0:
			M1300(F0972, 0);
			break;
		case 1:
			M1300(F0972, 1);
			break;
		case 2:
			M1300(F0972, 2);
			break;
		case 3:
			M1301(F0972);
			break;
		case 4:
			M1302(F0972);
			break;
		case 5:
			M1303(F0972);
			break;
		case 6:
			M1305(F0972);
			break;
		case 7:
			M1306(F0972);
			break;
		case 8:
			M1307(F0972);
			break;
		default:
			M1308(F0972);
			break;
		}
		GameObject val6 = new GameObject("PetWakeTrail");
		val6.transform.SetParent(petRoot.transform, false);
		val6.transform.localPosition = new Vector3(0f, 0f, -0.1f);
		petParticles = FxTextureLibrary.AddParticleSystem(val6, F0968, (ParticleSystemSimulationSpace)1, 110);
		MainModule main = petParticles.main;
		main.startLifetime = new MinMaxCurve(0.4f, 0.72f);
		main.startSpeed = new MinMaxCurve(0.04f, 0.18f);
		main.startSize = new MinMaxCurve(0.06f, 0.14f);
		main.startColor = MinMaxGradient.op_Implicit(Color.white);
		main.gravityModifier = MinMaxCurve.op_Implicit(-0.03f);
		EmissionModule emission = petParticles.emission;
		emission.rateOverTime = MinMaxCurve.op_Implicit(8f);
		ShapeModule shape = petParticles.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = 0.08f;
		ColorOverLifetimeModule colorOverLifetime = petParticles.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val7 = new Gradient();
		val7.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.68f, 0.2f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val7);
		SizeOverLifetimeModule sizeOverLifetime = petParticles.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
		petParticles.Play();
		SetLayerRecursive(petRoot, effectLayer);
		FxTextureLibrary.StripColliders(petRoot);
	}

	private void M1300(Transform P_0, int P_1)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Expected Obj, but got Unknown
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Expected Obj, but got Unknown
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Expected Obj, but got Unknown
		//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Expected Obj, but got Unknown
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f23: Expected Obj, but got Unknown
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1042: Unknown result type (might be due to invalid IL or missing references)
		//IL_1043: Unknown result type (might be due to invalid IL or missing references)
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1082: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		F0994 = true;
		F0995 = P_1 switch
		{
			2 => 0.29f, 
			1 => 0.32f, 
			_ => 0.27f, 
		};
		Material val = ((P_1 == 2) ? F0961 : F0959);
		Material val2 = ((P_1 == 2) ? F0960 : F0960);
		Color white = Color.white;
		Color val3 = ((P_1 == 2) ? new Color(0.85f, 0.88f, 0.95f, 1f) : new Color(0.92f, 0.95f, 1f, 1f));
		float num = P_1 switch
		{
			2 => 1.04f, 
			1 => 1.18f, 
			_ => 0.92f, 
		};
		float num2 = ((P_1 == 2) ? 1.15f : 1f);
		Vector3[] array = new Vector3[5]
		{
			new Vector3(0f, 0.02f, -0.22f * num2),
			new Vector3(0f, 0.01f, -0.11f * num2),
			new Vector3(0f, 0f, 0.02f * num2),
			new Vector3(0f, 0.01f, 0.14f * num2),
			new Vector3(0f, 0.04f, 0.23f * num2)
		};
		Vector2[] array2 = new Vector2[5]
		{
			new Vector2(0.078f * num, 0.085f * num),
			new Vector2(0.068f * num, 0.074f * num),
			new Vector2(0.088f * num, 0.102f * num),
			new Vector2(0.095f * num, 0.11f * num),
			new Vector2(0.075f * num, 0.088f * num)
		};
		Mesh val4 = M1298(array, array2, new Vector3(0f, 0.06f, 0.28f * num2), new Vector3(0f, 0.02f, -0.27f * num2), white, val3);
		M1297("QuadTorso", P_0, Vector3.zero, Quaternion.identity, val4, val);
		for (int i = 0; i < 4; i++)
		{
			float num3 = Mathf.Lerp(-0.14f, 0.14f, (float)i / 3f) * num2;
			M1297("DorsalCrest_" + i, P_0, new Vector3(0f, 0.088f * num, num3), Quaternion.Euler(-24f - (float)i * 4f, 0f, 0f), M1310(0.014f, P_1 switch
			{
				2 => 0.034f, 
				1 => 0.052f, 
				_ => 0.044f, 
			}), (P_1 == 2) ? F0960 : val2);
		}
		M1297("PetCollar", P_0, new Vector3(0f, 0.08f, 0.21f * num2), Quaternion.Euler(52f, 0f, 0f), M1309(0.068f * num, 0.084f * num, 0.02f, 18), F0962);
		M1297("CollarMedallion", P_0, new Vector3(0f, 0.03f, 0.245f * num2), Quaternion.Euler(18f, 0f, 0f), M1310(0.022f, 0.038f), F0963);
		if (P_1 == 1)
		{
			for (int j = -1; j <= 1; j++)
			{
				M1297("WolfCollarSpike_" + j, P_0, new Vector3((float)j * 0.052f * num, 0.115f, 0.2f * num2), Quaternion.Euler(28f, (float)j * 38f, 0f), M1310(0.01f, 0.034f), F0962);
			}
		}
		if (P_1 == 0 || P_1 == 1)
		{
			Vector3[] array3 = new Vector3[3]
			{
				new Vector3(0f, -0.02f, 0.12f),
				new Vector3(0f, 0.03f, 0.2f),
				new Vector3(0f, 0.09f, 0.24f)
			};
			Vector2[] array4 = new Vector2[3]
			{
				new Vector2(0.088f * num, 0.095f * num),
				new Vector2(0.106f * num, 0.112f * num),
				new Vector2(0.078f * num, 0.082f * num)
			};
			Mesh val5 = M1298(array3, array4, new Vector3(0f, 0.12f, 0.27f), new Vector3(0f, -0.05f, 0.08f), Color.white, val3);
			M1297("NeckRuff", P_0, Vector3.zero, Quaternion.identity, val5, val2);
		}
		else
		{
			GameObject val6 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "PantherShadowAura", P_0, Vector3.zero, new Vector3(0.52f, 0.52f, 0.52f), F0966);
			F0993 = val6.transform;
		}
		GameObject val7 = new GameObject("QuadHeadPivot");
		val7.transform.SetParent(P_0, false);
		val7.transform.localPosition = new Vector3(0f, 0.11f, 0.24f * num2);
		F0973 = val7.transform;
		float num4 = P_1 switch
		{
			1 => 0.185f, 
			2 => 0.145f, 
			_ => 0.175f, 
		};
		float num5 = P_1 switch
		{
			2 => 0.046f, 
			1 => 0.044f, 
			_ => 0.028f, 
		};
		Vector3[] array5 = new Vector3[4]
		{
			new Vector3(0f, 0.02f, -0.03f),
			new Vector3(0f, 0.035f, 0.03f),
			new Vector3(0f, 0.025f, 0.085f),
			new Vector3(0f, 0.008f, num4)
		};
		Vector2[] array6 = new Vector2[4]
		{
			new Vector2(0.072f * num, 0.068f * num),
			new Vector2(0.084f * num, 0.078f * num),
			new Vector2(0.058f * num, 0.052f * num),
			new Vector2(num5, num5 * 0.85f)
		};
		Mesh val8 = M1298(array5, array6, new Vector3(0f, 0.005f, num4 + 0.032f), new Vector3(0f, 0.01f, -0.065f), white, val3);
		M1297("QuadSkull", F0973, Vector3.zero, Quaternion.identity, val8, val);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "NoseTip", F0973, new Vector3(0f, 0.014f, num4 + 0.03f), new Vector3(0.026f, 0.02f, 0.024f), F0964);
		M1297("LowerJaw", F0973, new Vector3(0f, -0.018f, 0.075f), Quaternion.Euler(86f, 0f, 0f), M1310(num5 * 0.82f, num4 * 0.85f), (P_1 == 2) ? F0961 : val2);
		for (int k = -1; k <= 1; k += 2)
		{
			M1296((k < 0) ? "LeftEye" : "RightEye", F0973, new Vector3((float)k * 0.048f * num, 0.046f, 0.084f), new Vector3(0.026f, 0.024f, 0.024f), k < 0, P_1 == 2);
			M1297((k < 0) ? "BrowL" : "BrowR", F0973, new Vector3((float)k * 0.048f * num, 0.062f, 0.072f), Quaternion.Euler(22f, (float)k * 14f, (float)(-k) * 16f), M1310(0.014f, 0.042f), val);
			M1297((k < 0) ? "CheekTuftL" : "CheekTuftR", F0973, new Vector3((float)k * 0.078f * num, 0.012f, 0.015f), Quaternion.Euler(-12f, (float)k * 54f, (float)(-k) * 38f), M1310(0.02f, 0.062f), val2);
			GameObject val9 = new GameObject((k < 0) ? "LeftEarPivot" : "RightEarPivot");
			val9.transform.SetParent(F0973, false);
			val9.transform.localPosition = new Vector3((float)k * 0.056f * num, 0.082f, 0.015f);
			val9.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(-k) * 16f);
			float num6 = P_1 switch
			{
				1 => 0.095f, 
				0 => 0.125f, 
				_ => 0.062f, 
			};
			float num7 = ((P_1 == 2) ? 0.036f : 0.032f);
			Vector3[] array7 = new Vector3[2]
			{
				Vector3.zero,
				new Vector3(0f, num6 * 0.55f, 0.005f)
			};
			float[] array8 = new float[2]
			{
				num7,
				num7 * 0.62f
			};
			Mesh val10 = M1357(array7, array8, new Vector3(0f, num6, 0.01f), val3, white);
			M1297("EarOuter", val9.transform, Vector3.zero, Quaternion.identity, val10, val);
			M1297("EarInner", val9.transform, new Vector3(0f, 0.01f, 0.008f), Quaternion.identity, M1310(num7 * 0.52f, num6 * 0.72f), val2);
			if (k < 0)
			{
				F0974 = val9.transform;
			}
			else
			{
				F0975 = val9.transform;
			}
		}
		float num8 = 0.068f * num;
		float num9 = 0.16f * num2;
		float num10 = -0.17f * num2;
		float num11 = F0995 * 0.54f;
		float num12 = F0995 * 0.52f;
		Vector3[] array9 = new Vector3[4]
		{
			new Vector3(0f - num8, -0.02f, num9),
			new Vector3(num8, -0.02f, num9),
			new Vector3((0f - num8) * 1.05f, -0.01f, num10),
			new Vector3(num8 * 1.05f, -0.01f, num10)
		};
		for (int l = 0; l < 4; l++)
		{
			GameObject val11 = new GameObject("LegHip_" + l);
			val11.transform.SetParent(P_0, false);
			val11.transform.localPosition = array9[l];
			Vector3[] array10 = new Vector3[3]
			{
				Vector3.zero,
				new Vector3(0f, (0f - num11) * 0.55f, 0f),
				new Vector3(0f, 0f - num11, 0f)
			};
			float[] array11 = new float[3]
			{
				0.034f * num,
				0.026f * num,
				0.02f * num
			};
			M1297("UpperLeg_" + l, val11.transform, Vector3.zero, Quaternion.identity, M1356(array10, array11, white, val3), val);
			GameObject val12 = new GameObject("LegKnee_" + l);
			val12.transform.SetParent(val11.transform, false);
			val12.transform.localPosition = new Vector3(0f, 0f - num11, 0f);
			Vector3[] array12 = new Vector3[3]
			{
				Vector3.zero,
				new Vector3(0f, (0f - num12) * 0.6f, 0.008f),
				new Vector3(0f, 0f - num12, 0.016f)
			};
			float[] array13 = new float[3]
			{
				0.02f * num,
				0.016f * num,
				0.014f * num
			};
			Material val13 = ((P_1 == 0) ? val2 : val);
			M1297("LowerLeg_" + l, val12.transform, Vector3.zero, Quaternion.identity, M1356(array12, array13, val3, Color.white), val13);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "Paw_" + l, val12.transform, new Vector3(0f, 0f - num12, 0.026f), new Vector3(0.036f, 0.024f, 0.046f), (P_1 == 0) ? F0961 : val2);
			for (int m = -1; m <= 1; m++)
			{
				M1297($"Claw_{l}_{m}", val12.transform, new Vector3((float)m * 0.009f, 0f - num12 - 0.004f, 0.048f), Quaternion.Euler(78f, (float)m * 8f, 0f), M1310(0.0045f, 0.022f), F0964);
			}
			if (P_1 != 2)
			{
				M1297("AnkleCuff_" + l, val12.transform, new Vector3(0f, (0f - num12) * 0.78f, 0.014f), Quaternion.identity, M1309(0.015f * num, 0.021f * num, 0.01f, 12), F0962);
			}
			F0980[l] = val11.transform;
			F0981[l] = val12.transform;
		}
		int num13 = ((P_1 != 0) ? 1 : 3);
		int num14 = ((P_1 == 2) ? 5 : 4);
		for (int n = 0; n < num13; n++)
		{
			List<Transform> list = new List<Transform>(num14);
			Transform val14 = P_0;
			float num15 = ((num13 > 1) ? ((float)(n - 1) * 0.032f) : 0f);
			Vector3 localPosition = new Vector3(num15, 0.04f, -0.23f * num2);
			for (int num16 = 0; num16 < num14; num16++)
			{
				GameObject val15 = new GameObject($"Tail_{n}_{num16}");
				val15.transform.SetParent(val14, false);
				val15.transform.localPosition = localPosition;
				float num17 = ((P_1 == 2) ? 0.105f : 0.125f);
				float num18 = ((P_1 == 2) ? 0.022f : (num16 switch
				{
					1 => 0.056f, 
					0 => 0.042f, 
					_ => 0.046f, 
				}));
				float num19;
				if (P_1 == 2)
				{
					num19 = 0.018f;
				}
				else
				{
					num19 = ((num16 == num14 - 1) ? 0.014f : (num18 * 0.88f));
				}
				bool flag = num16 == num14 - 1;
				Vector3[] array14 = new Vector3[3]
				{
					Vector3.zero,
					new Vector3(0f, 0f, (0f - num17) * 0.55f),
					new Vector3(0f, 0f, 0f - num17)
				};
				float[] array15 = new float[3]
				{
					num18,
					(num18 + num19) * 0.55f,
					num19
				};
				Mesh val16 = (flag ? M1357(array14, array15, new Vector3(0f, 0f, (0f - num17) * 1.35f), white, Color.white) : M1356(array14, array15, white, val3));
				Material val17 = ((flag && P_1 != 2) ? val2 : val);
				M1297($"TailMesh_{n}_{num16}", val15.transform, Vector3.zero, Quaternion.identity, val16, val17);
				list.Add(val15.transform);
				val14 = val15.transform;
				localPosition = new Vector3(0f, 0f, (0f - num17) * 0.92f);
			}
			F0982.Add(list);
		}
	}

	private void M1301(Transform P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected Obj, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Expected Obj, but got Unknown
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Expected Obj, but got Unknown
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Expected Obj, but got Unknown
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		Color val = new Color(0.84f, 0.88f, 0.96f, 1f);
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, -0.02f, -0.2f),
			new Vector3(0f, 0f, -0.06f),
			new Vector3(0f, 0.03f, 0.09f),
			new Vector3(0f, 0.09f, 0.2f)
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0.062f, 0.068f),
			new Vector2(0.096f, 0.105f),
			new Vector2(0.105f, 0.115f),
			new Vector2(0.065f, 0.072f)
		};
		M1297("WyvernBody", P_0, Vector3.zero, Quaternion.identity, M1298(array, array2, new Vector3(0f, 0.14f, 0.25f), new Vector3(0f, -0.03f, -0.25f), white, val), F0959);
		for (int i = 0; i < 5; i++)
		{
			float num = Mathf.Lerp(-0.17f, 0.15f, (float)i / 4f);
			M1297("SpineSpike_" + i, P_0, new Vector3(0f, 0.105f + (float)i * 0.006f, num), Quaternion.Euler(-22f, 0f, 0f), M1310(0.016f, 0.078f), F0960);
			if (i < 4)
			{
				M1297("BellyScute_" + i, P_0, new Vector3(0f, -0.055f + (float)i * 0.014f, num + 0.02f), Quaternion.Euler(82f, 0f, 0f), M1310(0.052f, 0.075f), F0961);
			}
		}
		for (int j = -1; j <= 1; j += 2)
		{
			M1297("ShoulderPauldron_" + j, P_0, new Vector3((float)j * 0.078f, 0.058f, 0.085f), Quaternion.Euler(14f, (float)j * 18f, (float)(-j) * 32f), M1310(0.03f, 0.085f), F0962);
			Vector3[] array3 = new Vector3[2]
			{
				new Vector3((float)j * 0.052f, -0.035f, -0.06f),
				new Vector3((float)j * 0.062f, -0.105f, -0.08f)
			};
			M1297("WyvernTalon_" + j, P_0, Vector3.zero, Quaternion.identity, M1357(array3, new float[2] { 0.02f, 0.012f }, new Vector3((float)j * 0.065f, -0.125f, -0.025f), val, Color.white), F0961);
		}
		GameObject val2 = new GameObject("WyvernHeadPivot");
		val2.transform.SetParent(P_0, false);
		val2.transform.localPosition = new Vector3(0f, 0.15f, 0.23f);
		F0973 = val2.transform;
		Vector3[] array4 = new Vector3[3]
		{
			new Vector3(0f, 0f, -0.02f),
			new Vector3(0f, 0.02f, 0.05f),
			new Vector3(0f, 0.005f, 0.15f)
		};
		Vector2[] array5 = new Vector2[3]
		{
			new Vector2(0.062f, 0.058f),
			new Vector2(0.068f, 0.062f),
			new Vector2(0.038f, 0.034f)
		};
		M1297("WyvernSkull", F0973, Vector3.zero, Quaternion.identity, M1298(array4, array5, new Vector3(0f, 0f, 0.2f), new Vector3(0f, 0f, -0.05f), white, val), F0959);
		M1297("WyvernJaw", F0973, new Vector3(0f, -0.022f, 0.085f), Quaternion.Euler(94f, 0f, 0f), M1310(0.036f, 0.135f), F0961);
		for (int k = -1; k <= 1; k += 2)
		{
			M1296((k < 0) ? "LeftEye" : "RightEye", F0973, new Vector3((float)k * 0.048f, 0.032f, 0.078f), new Vector3(0.026f, 0.022f, 0.026f), k < 0, true);
			M1297("BrowRidge_" + k, F0973, new Vector3((float)k * 0.045f, 0.048f, 0.068f), Quaternion.Euler(24f, (float)k * 12f, (float)(-k) * 18f), M1310(0.015f, 0.058f), F0961);
			M1297("DragonFang_" + k, F0973, new Vector3((float)k * 0.022f, -0.008f, 0.145f), Quaternion.Euler(172f, 0f, 0f), M1310(0.007f, 0.03f), F0960);
			M1297("NostrilHorn_" + k, F0973, new Vector3((float)k * 0.014f, 0.02f, 0.172f), Quaternion.Euler(-28f, (float)k * 10f, 0f), M1310(0.006f, 0.026f), F0962);
			Vector3[] array6 = new Vector3[3]
			{
				new Vector3((float)k * 0.042f, 0.048f, 0.02f),
				new Vector3((float)k * 0.072f, 0.088f, -0.04f),
				new Vector3((float)k * 0.082f, 0.125f, -0.11f)
			};
			float[] array7 = new float[3] { 0.022f, 0.015f, 0.008f };
			M1297("DragonHorn_" + k, F0973, Vector3.zero, Quaternion.identity, M1357(array6, array7, new Vector3((float)k * 0.075f, 0.155f, -0.17f), val, Color.white), F0960);
		}
		for (int l = -1; l <= 1; l += 2)
		{
			GameObject val3 = new GameObject((l < 0) ? "WyvernLeftInner" : "WyvernRightInner");
			val3.transform.SetParent(P_0, false);
			val3.transform.localPosition = new Vector3((float)l * 0.075f, 0.07f, 0.08f);
			Vector3[] array8 = new Vector3[2]
			{
				Vector3.zero,
				new Vector3((float)l * 0.18f, 0.07f, -0.02f)
			};
			M1297("InnerBone", val3.transform, Vector3.zero, Quaternion.identity, M1356(array8, new float[2] { 0.022f, 0.017f }, white, Color.white), F0959);
			M1297("InnerWeb", val3.transform, Vector3.zero, Quaternion.identity, M1358(Vector3.zero, new Vector3((float)l * 0.18f, 0.065f, -0.02f), new Vector3((float)l * 0.02f, -0.04f, -0.18f), new Vector3((float)l * 0.17f, -0.05f, -0.22f), Color.white, val), F0965);
			GameObject val4 = new GameObject((l < 0) ? "WyvernLeftOuter" : "WyvernRightOuter");
			val4.transform.SetParent(val3.transform, false);
			val4.transform.localPosition = new Vector3((float)l * 0.18f, 0.07f, -0.02f);
			Vector3[] array9 = new Vector3[2]
			{
				Vector3.zero,
				new Vector3((float)l * 0.24f, 0.04f, -0.03f)
			};
			M1297("OuterBone", val4.transform, Vector3.zero, Quaternion.identity, M1357(array9, new float[2] { 0.017f, 0.01f }, new Vector3((float)l * 0.29f, 0.03f, -0.04f), Color.white, val), F0960);
			M1297("WingClaw", val4.transform, new Vector3(0f, 0.03f, 0.02f), Quaternion.Euler(25f, 0f, (float)(-l) * 20f), M1310(0.014f, 0.065f), F0960);
			M1297("OuterWeb", val4.transform, Vector3.zero, Quaternion.identity, M1358(Vector3.zero, new Vector3((float)l * 0.27f, 0.035f, -0.04f), new Vector3((float)(-l) * 0.01f, -0.06f, -0.2f), new Vector3((float)l * 0.24f, -0.04f, -0.24f), Color.white, val), F0965);
			if (l < 0)
			{
				F0986 = val3.transform;
				F0987 = val4.transform;
			}
			else
			{
				F0988 = val3.transform;
				F0989 = val4.transform;
			}
		}
		List<Transform> list = new List<Transform>(5);
		Transform val5 = P_0;
		Vector3 localPosition = new Vector3(0f, -0.02f, -0.21f);
		for (int m = 0; m < 5; m++)
		{
			GameObject val6 = new GameObject("WyvernTail_" + m);
			val6.transform.SetParent(val5, false);
			val6.transform.localPosition = localPosition;
			float num2 = Mathf.Lerp(0.042f, 0.014f, (float)m / 5f);
			float num3 = Mathf.Lerp(0.032f, 0.009f, (float)m / 5f);
			M1297("TailSeg_" + m, val6.transform, Vector3.zero, Quaternion.identity, M1356(new Vector3[2]
			{
				Vector3.zero,
				new Vector3(0f, 0f, -0.105f)
			}, new float[2] { num2, num3 }, white, val), F0959);
			if (m == 4)
			{
				M1297("TailSpade", val6.transform, new Vector3(0f, 0f, -0.135f), Quaternion.Euler(90f, 0f, 0f), M1310(0.045f, 0.11f), F0960);
			}
			list.Add(val6.transform);
			val5 = val6.transform;
			localPosition = new Vector3(0f, 0f, -0.1f);
		}
		F0982.Add(list);
	}

	private void M1302(Transform P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Expected Obj, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Expected Obj, but got Unknown
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		Color val = new Color(0.92f, 0.95f, 1f, 1f);
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, -0.08f, -0.12f),
			new Vector3(0f, -0.02f, -0.03f),
			new Vector3(0f, 0.05f, 0.05f),
			new Vector3(0f, 0.11f, 0.09f)
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0.068f, 0.065f),
			new Vector2(0.112f, 0.108f),
			new Vector2(0.118f, 0.115f),
			new Vector2(0.085f, 0.082f)
		};
		M1297("OwlBody", P_0, Vector3.zero, Quaternion.identity, M1298(array, array2, new Vector3(0f, 0.14f, 0.11f), new Vector3(0f, -0.11f, -0.16f), white, val), F0959);
		M1297("OwlChestPlastron", P_0, new Vector3(0f, 0.03f, 0.105f), Quaternion.Euler(-16f, 0f, 0f), M1310(0.056f, 0.11f), F0960);
		M1297("OwlChestBrooch", P_0, new Vector3(0f, 0.075f, 0.118f), Quaternion.identity, M1309(0.018f, 0.028f, 0.01f, 14), F0962);
		for (int i = -1; i <= 1; i += 2)
		{
			Vector3[] array3 = new Vector3[2]
			{
				new Vector3((float)i * 0.044f, -0.075f, 0.01f),
				new Vector3((float)i * 0.048f, -0.145f, 0.03f)
			};
			M1297("OwlLeg_" + i, P_0, Vector3.zero, Quaternion.identity, M1357(array3, new float[2] { 0.024f, 0.013f }, new Vector3((float)i * 0.05f, -0.165f, 0.065f), white, val), F0960);
			for (int j = -1; j <= 1; j++)
			{
				M1297($"OwlTalon_{i}_{j}", P_0, new Vector3((float)i * 0.048f + (float)j * 0.01f, -0.158f, 0.055f), Quaternion.Euler(105f, (float)j * 14f, 0f), M1310(0.005f, 0.024f), F0964);
			}
		}
		GameObject val2 = new GameObject("OwlHeadPivot");
		val2.transform.SetParent(P_0, false);
		val2.transform.localPosition = new Vector3(0f, 0.15f, 0.09f);
		F0973 = val2.transform;
		Vector3[] array4 = new Vector3[3]
		{
			new Vector3(0f, 0f, -0.04f),
			new Vector3(0f, 0.02f, 0.02f),
			new Vector3(0f, 0.015f, 0.075f)
		};
		Vector2[] array5 = new Vector2[3]
		{
			new Vector2(0.082f, 0.078f),
			new Vector2(0.098f, 0.09f),
			new Vector2(0.082f, 0.076f)
		};
		M1297("OwlHead", F0973, Vector3.zero, Quaternion.identity, M1298(array4, array5, new Vector3(0f, 0.01f, 0.095f), new Vector3(0f, 0f, -0.07f), white, val), F0959);
		M1297("OwlBeak", F0973, new Vector3(0f, -0.005f, 0.104f), Quaternion.Euler(128f, 0f, 0f), M1310(0.02f, 0.066f), F0962);
		for (int k = -1; k <= 1; k += 2)
		{
			M1296((k < 0) ? "LeftOwlEye" : "RightOwlEye", F0973, new Vector3((float)k * 0.044f, 0.024f, 0.084f), new Vector3(0.038f, 0.038f, 0.024f), k < 0);
			M1297((k < 0) ? "FacialDiscL" : "FacialDiscR", F0973, new Vector3((float)k * 0.044f, 0.024f, 0.074f), Quaternion.Euler(90f, (float)k * 12f, 0f), M1309(0.032f, 0.044f, 0.012f, 18), F0960);
			GameObject val3 = new GameObject((k < 0) ? "OwlTuftL" : "OwlTuftR");
			val3.transform.SetParent(F0973, false);
			val3.transform.localPosition = new Vector3((float)k * 0.068f, 0.068f, 0.025f);
			M1297("TuftPlume", val3.transform, Vector3.zero, Quaternion.Euler(-20f, 0f, (float)(-k) * 32f), M1354(k, 0.1f, 0.035f, 0.014f, 0.01f), F0960);
			if (k < 0)
			{
				F0974 = val3.transform;
			}
			else
			{
				F0975 = val3.transform;
			}
		}
		M1304(P_0, 0.22f, 0.26f, 0.035f, false);
		for (int l = -2; l <= 2; l++)
		{
			M1297("OwlTail_" + l, P_0, new Vector3((float)l * 0.022f, -0.09f, -0.14f), Quaternion.Euler(-26f, 180f + (float)l * 11f, -90f), M1354(1f, 0.18f, 0.048f, 0.012f, 0.01f), (Mathf.Abs(l) == 2) ? F0960 : F0959);
		}
	}

	private void M1303(Transform P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected Obj, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Expected Obj, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		Color val = new Color(0.94f, 0.9f, 0.82f, 1f);
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, -0.04f, -0.16f),
			new Vector3(0f, 0f, -0.03f),
			new Vector3(0f, 0.05f, 0.1f),
			new Vector3(0f, 0.11f, 0.18f)
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0.055f, 0.058f),
			new Vector2(0.092f, 0.098f),
			new Vector2(0.096f, 0.104f),
			new Vector2(0.062f, 0.068f)
		};
		M1297("PhoenixBody", P_0, Vector3.zero, Quaternion.identity, M1298(array, array2, new Vector3(0f, 0.14f, 0.22f), new Vector3(0f, -0.05f, -0.21f), white, val), F0959);
		M1297("PhoenixGorget", P_0, new Vector3(0f, 0.1f, 0.165f), Quaternion.Euler(42f, 0f, 0f), M1309(0.056f, 0.074f, 0.018f, 18), F0962);
		M1297("PhoenixSunGem", P_0, new Vector3(0f, 0.05f, 0.185f), Quaternion.Euler(18f, 0f, 0f), M1310(0.024f, 0.046f), F0963);
		for (int i = -1; i <= 1; i += 2)
		{
			Vector3[] array3 = new Vector3[2]
			{
				new Vector3((float)i * 0.042f, -0.05f, 0.02f),
				new Vector3((float)i * 0.045f, -0.125f, 0.04f)
			};
			M1297("PhoenixTalonLeg_" + i, P_0, Vector3.zero, Quaternion.identity, M1357(array3, new float[2] { 0.016f, 0.01f }, new Vector3((float)i * 0.046f, -0.142f, 0.075f), white, val), F0962);
		}
		GameObject val2 = new GameObject("PhoenixHeadPivot");
		val2.transform.SetParent(P_0, false);
		val2.transform.localPosition = new Vector3(0f, 0.15f, 0.19f);
		F0973 = val2.transform;
		Vector3[] array4 = new Vector3[3]
		{
			new Vector3(0f, 0f, -0.02f),
			new Vector3(0f, 0.02f, 0.04f),
			new Vector3(0f, 0.01f, 0.09f)
		};
		Vector2[] array5 = new Vector2[3]
		{
			new Vector2(0.056f, 0.056f),
			new Vector2(0.064f, 0.062f),
			new Vector2(0.038f, 0.036f)
		};
		M1297("PhoenixHead", F0973, Vector3.zero, Quaternion.identity, M1298(array4, array5, new Vector3(0f, 0.005f, 0.145f), new Vector3(0f, 0f, -0.05f), white, val), F0959);
		M1297("PhoenixBeak", F0973, new Vector3(0f, 0.002f, 0.135f), Quaternion.Euler(108f, 0f, 0f), M1310(0.016f, 0.054f), F0962);
		for (int j = -1; j <= 1; j += 2)
		{
			M1296((j < 0) ? "LeftEye" : "RightEye", F0973, new Vector3((float)j * 0.042f, 0.026f, 0.064f), new Vector3(0.025f, 0.021f, 0.022f), j < 0, true);
		}
		for (int k = -1; k <= 1; k++)
		{
			float num = ((k == 0) ? 0.19f : 0.14f);
			M1297("PhoenixCrest_" + k, F0973, new Vector3((float)k * 0.018f, 0.055f, 0.01f), Quaternion.Euler(28f + (float)Mathf.Abs(k) * 8f, 90f + (float)k * 14f, 0f), M1354(1f, num, 0.038f, 0.012f, -0.02f), F0960);
		}
		M1304(P_0, 0.25f, 0.32f, -0.045f, true);
		for (int l = 0; l < 3; l++)
		{
			List<Transform> list = new List<Transform>(4);
			Transform val3 = P_0;
			Vector3 localPosition = new Vector3((float)(l - 1) * 0.035f, -0.03f, -0.18f);
			for (int m = 0; m < 4; m++)
			{
				GameObject val4 = new GameObject($"PhoenixStreamer_{l}_{m}");
				val4.transform.SetParent(val3, false);
				val4.transform.localPosition = localPosition;
				M1297("RibbonSeg", val4.transform, Vector3.zero, Quaternion.Euler(0f, 90f, 0f), M1354(1f, 0.15f, 0.044f - (float)m * 0.006f, 0.01f, 0f), (m >= 2 || l == 1) ? F0960 : F0959);
				list.Add(val4.transform);
				val3 = val4.transform;
				localPosition = new Vector3(0f, 0f, -0.135f);
			}
			F0982.Add(list);
		}
	}

	private void M1304(Transform P_0, float P_1, float P_2, float P_3, bool P_4)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		for (int i = -1; i <= 1; i += 2)
		{
			GameObject val = new GameObject((i < 0) ? "BirdLeftInner" : "BirdRightInner");
			val.transform.SetParent(P_0, false);
			val.transform.localPosition = new Vector3((float)i * 0.085f, 0.05f, 0.04f);
			for (int j = 0; j < 3; j++)
			{
				float num = (float)j / 2f;
				M1297("InnerPlume_" + j, val.transform, new Vector3((float)i * P_1 * num * 0.7f, 0.01f, -0.01f * (float)j), Quaternion.Euler(0f, (float)i * 12f, (float)i * (-24f + (float)j * 10f)), M1354(i, P_1, 0.068f, 0.016f, P_3), (j == 2) ? F0960 : F0959);
			}
			GameObject val2 = new GameObject((i < 0) ? "BirdLeftOuter" : "BirdRightOuter");
			val2.transform.SetParent(val.transform, false);
			val2.transform.localPosition = new Vector3((float)i * P_1 * 0.85f, 0.03f, -0.015f);
			for (int k = 0; k < 4; k++)
			{
				float num2 = (float)k / 3f;
				float num3 = Mathf.Lerp(P_2 * 0.78f, P_2 * 1.12f, num2);
				M1297("OuterPlume_" + k, val2.transform, new Vector3((float)i * P_2 * num2 * 0.45f, 0f, -0.01f * (float)k), Quaternion.Euler(0f, (float)i * (10f + (float)k * 4f), (float)i * (-18f + (float)k * 11f)), M1354(i, num3, 0.064f, 0.014f, P_3), (k >= 2) ? F0960 : F0959);
			}
			if (P_4)
			{
				FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "BirdWingGlow", val2.transform, new Vector3((float)i * P_2 * 0.5f, 0f, -0.02f), new Vector3(P_2 * 1.2f, 0.2f, 1f), F0966).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			}
			if (i < 0)
			{
				F0986 = val.transform;
				F0987 = val2.transform;
			}
			else
			{
				F0988 = val.transform;
				F0989 = val2.transform;
			}
		}
	}

	private void M1305(Transform P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected Obj, but got Unknown
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Expected Obj, but got Unknown
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		Color white = Color.white;
		Color val = new Color(0.75f, 0.8f, 0.9f, 1f);
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, 0f, -0.2f),
			new Vector3(0f, 0.01f, -0.06f),
			new Vector3(0f, 0.01f, 0.1f),
			new Vector3(0f, 0f, 0.2f)
		};
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0.085f, 0.048f),
			new Vector2(0.155f, 0.078f),
			new Vector2(0.145f, 0.072f),
			new Vector2(0.078f, 0.042f)
		};
		M1297("DroneHull", P_0, Vector3.zero, Quaternion.identity, M1298(array, array2, new Vector3(0f, -0.005f, 0.25f), new Vector3(0f, 0.01f, -0.25f), white, val), F0961);
		M1297("DroneArmorSpine", P_0, new Vector3(0f, 0.062f, -0.01f), Quaternion.Euler(90f, 0f, 0f), M1310(0.11f, 0.3f), F0959);
		for (int i = -1; i <= 1; i += 2)
		{
			M1297("DroneWinglet_" + i, P_0, new Vector3((float)i * 0.075f, 0.038f, -0.145f), Quaternion.Euler(14f, (float)i * 24f, (float)(-i) * 38f), M1355(i, 0.135f, 0.036f, 0.01f), F0960);
			M1297("DroneAntenna_" + i, P_0, new Vector3((float)i * 0.038f, 0.064f, -0.12f), Quaternion.Euler(-16f, 0f, (float)(-i) * 8f), M1357(new Vector3[2]
			{
				Vector3.zero,
				new Vector3(0f, 0.075f, 0f)
			}, new float[2] { 0.007f, 0.004f }, new Vector3(0f, 0.12f, 0f), white, val), F0962);
		}
		GameObject val2 = new GameObject("DroneGimbalHead");
		val2.transform.SetParent(P_0, false);
		val2.transform.localPosition = new Vector3(0f, -0.025f, 0.18f);
		F0973 = val2.transform;
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "GimbalBall", F0973, Vector3.zero, new Vector3(0.105f, 0.105f, 0.105f), F0961);
		M1297("GimbalBezel", F0973, new Vector3(0f, 0f, 0.044f), Quaternion.Euler(90f, 0f, 0f), M1309(0.032f, 0.044f, 0.018f, 18), F0962);
		GameObject val3 = FxTextureLibrary.CreatePrimitive((PrimitiveType)2, "GimbalOptic", F0973, new Vector3(0f, 0f, 0.048f), new Vector3(0.058f, 0.016f, 0.058f), F0963);
		val3.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "GimbalPupilGlass", F0973, new Vector3(0f, 0f, 0.056f), new Vector3(0.032f, 0.032f, 0.016f), F0964);
		M1295(val3.transform, true);
		Vector3[] array3 = new Vector3[4]
		{
			new Vector3(-0.24f, 0.03f, 0.19f),
			new Vector3(0.24f, 0.03f, 0.19f),
			new Vector3(-0.24f, 0.03f, -0.19f),
			new Vector3(0.24f, 0.03f, -0.19f)
		};
		for (int j = 0; j < 4; j++)
		{
			Vector3 val4 = array3[j];
			M1297("DroneBoom_" + j, P_0, Vector3.zero, Quaternion.identity, M1356(new Vector3[2]
			{
				new Vector3(val4.x * 0.3f, 0.01f, val4.z * 0.3f),
				val4
			}, new float[2] { 0.022f, 0.016f }, white, val), F0961);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)2, "MotorPod_" + j, P_0, val4, new Vector3(0.068f, 0.038f, 0.068f), F0962);
			M1297("RotorShroud_" + j, P_0, val4 + new Vector3(0f, 0.038f, 0f), Quaternion.identity, M1309(0.142f, 0.162f, 0.024f, 20), F0961);
			GameObject val5 = new GameObject("RotorPivot_" + j);
			val5.transform.SetParent(P_0, false);
			val5.transform.localPosition = val4 + new Vector3(0f, 0.048f, 0f);
			for (int k = 0; k < 3; k++)
			{
				M1297($"Blade_{j}_{k}", val5.transform, Vector3.zero, Quaternion.Euler(0f, (float)k * 120f, 0f), M1355(1f, 0.135f, 0.024f, 0.006f), F0960);
			}
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "RotorRune_" + j, val5.transform, Vector3.zero, new Vector3(0.26f, 0.26f, 0.26f), F0967).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
			F0984.Add(val5.transform);
		}
		GameObject val6 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ThrusterFlare", P_0, new Vector3(0f, -0.09f, 0f), new Vector3(0.36f, 0.36f, 0.36f), F0966);
		val6.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		F0992 = val6.transform;
	}

	private void M1306(Transform P_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		M1297("SeraphCrystalCore", P_0, Vector3.zero, Quaternion.identity, M1310(0.11f, 0.26f), F0963);
		M1297("SeraphArmorWaist", P_0, Vector3.zero, Quaternion.identity, M1309(0.095f, 0.118f, 0.026f, 12), F0962);
		GameObject val = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "SeraphAura", P_0, Vector3.zero, new Vector3(0.5f, 0.5f, 0.5f), F0966);
		F0993 = val.transform;
		GameObject val2 = new GameObject("OphanimWheelA");
		val2.transform.SetParent(P_0, false);
		M1297("WheelMeshA", val2.transform, Vector3.zero, Quaternion.identity, M1309(0.19f, 0.22f, 0.022f, 24), F0962);
		for (int i = 0; i < 4; i++)
		{
			float num = (float)i * ((float)Math.PI / 2f);
			M1297("OphanimEye_" + i, val2.transform, new Vector3(Mathf.Cos(num) * 0.205f, 0f, Mathf.Sin(num) * 0.205f), Quaternion.identity, M1310(0.02f, 0.044f), F0963);
		}
		F0990 = val2.transform;
		GameObject val3 = new GameObject("OphanimWheelB");
		val3.transform.SetParent(P_0, false);
		val3.transform.localRotation = Quaternion.Euler(65f, 0f, 35f);
		M1297("WheelMeshB", val3.transform, Vector3.zero, Quaternion.identity, M1309(0.225f, 0.25f, 0.018f, 24), F0959);
		F0991 = val3.transform;
		M1304(P_0, 0.22f, 0.26f, 0.03f, true);
		float[] array = new float[2] { 0.11f, -0.09f };
		float[] array2 = new float[2] { 34f, -26f };
		for (int j = 0; j < 2; j++)
		{
			for (int k = -1; k <= 1; k += 2)
			{
				GameObject val4 = new GameObject($"SeraphExtraWing_{j}_{k}");
				val4.transform.SetParent(P_0, false);
				val4.transform.localPosition = new Vector3((float)k * 0.075f, array[j], -0.02f);
				val4.transform.localRotation = Quaternion.Euler(0f, (float)k * 22f, (float)k * array2[j]);
				for (int l = 0; l < 3; l++)
				{
					M1297("ExtraPlume_" + l, val4.transform, new Vector3((float)(k * l) * 0.055f, 0f, 0f), Quaternion.Euler(0f, 0f, (float)k * (-12f + (float)l * 10f)), M1354(k, 0.24f + (float)l * 0.04f, 0.056f, 0.014f, 0.02f), (l == 2) ? F0960 : F0959);
				}
				F0985.Add(val4.transform);
			}
		}
	}

	private void M1307(Transform P_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Obj, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		M1297("CrystalObelisk", P_0, Vector3.zero, Quaternion.identity, M1310(0.145f, 0.38f), F0959);
		M1297("CrystalInnerCore", P_0, Vector3.zero, Quaternion.Euler(0f, 45f, 0f), M1310(0.095f, 0.28f), F0963);
		M1297("CrystalWaistHarness", P_0, Vector3.zero, Quaternion.identity, M1309(0.135f, 0.162f, 0.022f, 8), F0962);
		M1297("CrystalCapTop", P_0, new Vector3(0f, 0.155f, 0f), Quaternion.identity, M1309(0.036f, 0.056f, 0.018f, 8), F0962);
		M1297("CrystalCapBot", P_0, new Vector3(0f, -0.155f, 0f), Quaternion.identity, M1309(0.036f, 0.056f, 0.018f, 8), F0962);
		GameObject val = new GameObject("AstrolabeRingA");
		val.transform.SetParent(P_0, false);
		val.transform.localRotation = Quaternion.Euler(24f, 0f, 18f);
		M1297("AstrolabeMeshA", val.transform, Vector3.zero, Quaternion.identity, M1309(0.22f, 0.25f, 0.018f, 28), F0960);
		F0990 = val.transform;
		GameObject val2 = new GameObject("AstrolabeRingB");
		val2.transform.SetParent(P_0, false);
		val2.transform.localRotation = Quaternion.Euler(-32f, 45f, -15f);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "CrystalRune", val2.transform, Vector3.zero, new Vector3(0.58f, 0.58f, 0.58f), F0967).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		F0991 = val2.transform;
		for (int i = 0; i < 6; i++)
		{
			GameObject val3 = M1297("CrystalShard_" + i, P_0, Vector3.zero, Quaternion.identity, M1310(0.045f, 0.135f), (i % 2 == 0) ? F0960 : F0959);
			F0983.Add(val3.transform);
		}
	}

	private void M1308(Transform P_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "WispDarkCore", P_0, Vector3.zero, new Vector3(0.22f, 0.22f, 0.22f), F0961);
		M1297("WispShroudHood", P_0, new Vector3(0f, 0.02f, -0.02f), Quaternion.Euler(-22f, 0f, 0f), M1309(0.115f, 0.142f, 0.055f, 16), F0961);
		for (int i = -1; i <= 1; i += 2)
		{
			M1296((i < 0) ? "WispEyeL" : "WispEyeR", P_0, new Vector3((float)i * 0.044f, 0.018f, 0.098f), new Vector3(0.032f, 0.024f, 0.02f), i < 0, true);
		}
		GameObject val = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "WispCoreAura", P_0, Vector3.zero, new Vector3(0.56f, 0.56f, 0.56f), F0966);
		F0993 = val.transform;
		GameObject val2 = new GameObject("VoidAccretionA");
		val2.transform.SetParent(P_0, false);
		val2.transform.localRotation = Quaternion.Euler(35f, 0f, 20f);
		M1297("VoidRingA", val2.transform, Vector3.zero, Quaternion.identity, M1309(0.18f, 0.21f, 0.012f, 24), F0960);
		F0990 = val2.transform;
		GameObject val3 = new GameObject("VoidAccretionB");
		val3.transform.SetParent(P_0, false);
		val3.transform.localRotation = Quaternion.Euler(-40f, 60f, -25f);
		M1297("VoidRingB", val3.transform, Vector3.zero, Quaternion.identity, M1309(0.23f, 0.25f, 0.01f, 24), F0959);
		F0991 = val3.transform;
		for (int j = 0; j < 4; j++)
		{
			GameObject val4 = new GameObject("PlasmaWisp_" + j);
			val4.transform.SetParent(P_0, false);
			M1297("WispShard_" + j, val4.transform, Vector3.zero, Quaternion.identity, M1310(0.038f, 0.095f), F0960);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "WispCorona_" + j, val4.transform, Vector3.zero, new Vector3(0.22f, 0.22f, 0.22f), F0966);
			F0983.Add(val4.transform);
		}
	}

	private static Mesh M1309(float P_0, float P_1, float P_2, int P_3)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		M1335(list, list2, list3, P_0, P_1, P_2, P_3, Color.white, new Color(0.75f, 0.8f, 0.92f, 1f));
		return M1334(list, list2, list3);
	}

	private static Mesh M1310(float P_0, float P_1)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>(6);
		List<Color> list2 = new List<Color>(6);
		List<int> list3 = new List<int>(24);
		M1339(list, list2, list3, Vector3.zero, P_0, P_1, Color.white, new Color(0.74f, 0.8f, 0.92f, 1f));
		return M1334(list, list2, list3);
	}

	private void M1311(Vector3 P_0, Color P_1)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (ZombieManager.regions == null)
		{
			return;
		}
		Zombie val = null;
		float num = 196f;
		for (int i = 0; i < ZombieManager.regions.Length; i++)
		{
			ZombieRegion val2 = ZombieManager.regions[i];
			if (val2 == null || val2.zombies == null)
			{
				continue;
			}
			for (int j = 0; j < val2.zombies.Count; j++)
			{
				Zombie val3 = val2.zombies[j];
				if (!((Object)(object)val3 == (Object)null) && !val3.isDead && !((Object)(object)((Component)val3).transform == (Object)null))
				{
					Vector3 val4 = ((Component)val3).transform.position - P_0;
					float sqrMagnitude = val4.sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						val = val3;
					}
				}
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			Vector3 zombieHeadPosition = PlayerInfoEsp.GetZombieHeadPosition(val, true);
			SpawnBeam(P_0, zombieHeadPosition, P_1);
		}
	}

	private void M1312(Vector3 P_0, Color P_1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (ItemManager.regions == null)
		{
			return;
		}
		int length = ItemManager.regions.GetLength(0);
		int length2 = ItemManager.regions.GetLength(1);
		PlayerInfoEsp.WorldToRegion(P_0, length, length2, 1, out var num, out var num2, out var num3, out var num4);
		int num5 = 0;
		for (int i = num; i <= num2; i++)
		{
			if (num5 >= 4)
			{
				break;
			}
			for (int j = num3; j <= num4; j++)
			{
				if (num5 >= 4)
				{
					break;
				}
				ItemRegion val = ItemManager.regions[i, j];
				if (val == null || val.drops == null)
				{
					continue;
				}
				for (int k = 0; k < val.drops.Count; k++)
				{
					if (num5 >= 4)
					{
						break;
					}
					ItemDrop val2 = val.drops[k];
					if (val2 != null && !((Object)(object)val2.model == (Object)null))
					{
						Vector3 position = val2.model.position;
						Vector3 val3 = position - P_0;
						if (val3.sqrMagnitude <= 144f)
						{
							SpawnPulse(position + Vector3.up * 0.24f, FxTextureLibrary.StarGlint, P_1, 0.1f, 0.42f, 0.55f, 95f);
							num5++;
						}
					}
				}
			}
		}
	}

	private void DisposeMeshes()
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < F0971.Count; i++)
		{
			if ((Object)(object)F0971[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F0971[i]);
			}
		}
		F0971.Clear();
		if ((Object)(object)petRoot != (Object)null)
		{
			Object.Destroy((Object)(object)petRoot);
			petRoot = null;
		}
		if ((Object)(object)F0959 != (Object)null)
		{
			Object.Destroy((Object)(object)F0959);
			F0959 = null;
		}
		if ((Object)(object)F0960 != (Object)null)
		{
			Object.Destroy((Object)(object)F0960);
			F0960 = null;
		}
		if ((Object)(object)F0961 != (Object)null)
		{
			Object.Destroy((Object)(object)F0961);
			F0961 = null;
		}
		if ((Object)(object)F0962 != (Object)null)
		{
			Object.Destroy((Object)(object)F0962);
			F0962 = null;
		}
		if ((Object)(object)F0963 != (Object)null)
		{
			Object.Destroy((Object)(object)F0963);
			F0963 = null;
		}
		if ((Object)(object)F0964 != (Object)null)
		{
			Object.Destroy((Object)(object)F0964);
			F0964 = null;
		}
		if ((Object)(object)F0965 != (Object)null)
		{
			Object.Destroy((Object)(object)F0965);
			F0965 = null;
		}
		if ((Object)(object)F0966 != (Object)null)
		{
			Object.Destroy((Object)(object)F0966);
			F0966 = null;
		}
		if ((Object)(object)F0967 != (Object)null)
		{
			Object.Destroy((Object)(object)F0967);
			F0967 = null;
		}
		if ((Object)(object)F0968 != (Object)null)
		{
			Object.Destroy((Object)(object)F0968);
			F0968 = null;
		}
		petParticles = null;
		F0972 = null;
		F0973 = null;
		F0974 = null;
		F0975 = null;
		F0976 = null;
		F0977 = null;
		F0978 = new Vector3(0.026f, 0.024f, 0.026f);
		F0979 = new Vector3(0.026f, 0.024f, 0.026f);
		for (int j = 0; j < 4; j++)
		{
			F0980[j] = null;
			F0981[j] = null;
		}
		F0982.Clear();
		F0983.Clear();
		F0984.Clear();
		F0985.Clear();
		F0986 = null;
		F0987 = null;
		F0988 = null;
		F0989 = null;
		F0990 = null;
		F0991 = null;
		F0992 = null;
		F0993 = null;
		F0994 = false;
		F0998 = 0f;
		F0999 = 0f;
		F1000 = Quaternion.identity;
		F0958 = -1;
		F0996 = Vector3.zero;
	}

	private Color GetAuraColor(float P_0, int P_1)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (F0950.ParticleAuraRainbow)
		{
			return RainbowColor(P_0, 0.28f);
		}
		if (P_1 == 1 && F0950.ParticleAuraColorIdx == 0)
		{
			return new Color(1f, 0.72f, 0.84f, 0.92f);
		}
		if (P_1 == 3 && F0950.ParticleAuraColorIdx == 0)
		{
			return new Color(0.86f, 0.96f, 1f, 0.92f);
		}
		return UiTheme.M0468(F0950.ParticleAuraColorIdx);
	}

	private void UpdateAura(Player P_0)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		if (!F0950.ParticleAura)
		{
			DestroyAura();
			return;
		}
		int num = Mathf.Clamp(F0950.ParticleAuraStyle, 0, AuraNames.Length - 1);
		if ((Object)(object)F1005 == (Object)null || (Object)(object)F1006 == (Object)null || F1008 != num)
		{
			M1316(num);
		}
		if (!((Object)(object)F1005 == (Object)null) && !((Object)(object)F1006 == (Object)null))
		{
			F1005.transform.position = ((Component)P_0).transform.position + Vector3.up * 1.05f;
			float radius = Mathf.Clamp(F0950.ParticleAuraRadius, 0.8f, 5.5f);
			float num2 = Mathf.Clamp(F0950.ParticleAuraDensity, 0.2f, 3f);
			Color auraColor = GetAuraColor(F1041, num);
			if ((Object)(object)F1007 != (Object)null)
			{
				FxTextureLibrary.SetMaterialColor(F1007, auraColor);
			}
			ShapeModule shape = F1006.shape;
			shape.radius = radius;
			EmissionModule emission = F1006.emission;
			float num3 = ((num == 4) ? 26f : 18f);
			emission.rateOverTime = MinMaxCurve.op_Implicit(num3 * num2);
		}
	}

	private void M1316(int P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Expected Obj, but got Unknown
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Expected Obj, but got Unknown
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		DestroyAura();
		F1008 = P_0;
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Color auraColor = GetAuraColor(F1041, P_0);
		switch (P_0)
		{
		case 0:
			F1007 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, auraColor);
			break;
		case 1:
			F1007 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.CrispSakuraPetal, auraColor, 3085);
			break;
		case 2:
			F1007 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, auraColor, 3155);
			break;
		case 3:
			F1007 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.CrispSnowFlake, auraColor, 3085);
			break;
		case 4:
			F1007 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, auraColor, 3155);
			break;
		default:
			F1007 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.StarGlint, auraColor, 3155);
			break;
		}
		F1005 = new GameObject("SandboxParticleAura");
		F1005.layer = effectLayer;
		FxTextureLibrary.StripColliders(F1005);
		F1006 = FxTextureLibrary.AddParticleSystem(F1005, F1007, (ParticleSystemSimulationSpace)1, 260);
		MainModule main = F1006.main;
		ShapeModule shape = F1006.shape;
		VelocityOverLifetimeModule velocityOverLifetime = F1006.velocityOverLifetime;
		RotationOverLifetimeModule rotationOverLifetime = F1006.rotationOverLifetime;
		ColorOverLifetimeModule colorOverLifetime = F1006.colorOverLifetime;
		SizeOverLifetimeModule sizeOverLifetime = F1006.sizeOverLifetime;
		main.startColor = MinMaxGradient.op_Implicit(Color.white);
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = Mathf.Clamp(F0950.ParticleAuraRadius, 0.8f, 5.5f);
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)0;
		switch (P_0)
		{
		case 0:
			main.startLifetime = new MinMaxCurve(2.2f, 3.6f);
			main.startSpeed = new MinMaxCurve(0.05f, 0.2f);
			main.startSize = new MinMaxCurve(0.08f, 0.16f);
			velocityOverLifetime.x = new MinMaxCurve(-0.35f, 0.35f);
			velocityOverLifetime.y = new MinMaxCurve(-0.15f, 0.32f);
			velocityOverLifetime.z = new MinMaxCurve(-0.35f, 0.35f);
			break;
		case 1:
			main.startLifetime = new MinMaxCurve(2.8f, 4.2f);
			main.startSpeed = new MinMaxCurve(0.05f, 0.15f);
			main.startSize = new MinMaxCurve(0.11f, 0.19f);
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			shape.shapeType = (ParticleSystemShapeType)10;
			shape.radius = Mathf.Clamp(F0950.ParticleAuraRadius, 0.8f, 5.5f);
			velocityOverLifetime.x = new MinMaxCurve(0.18f, 0.52f);
			velocityOverLifetime.y = new MinMaxCurve(-0.75f, -0.42f);
			velocityOverLifetime.z = new MinMaxCurve(-0.25f, 0.25f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(-1.8f, 1.8f);
			break;
		case 2:
			main.startLifetime = new MinMaxCurve(1.4f, 2.3f);
			main.startSpeed = new MinMaxCurve(0.1f, 0.3f);
			main.startSize = new MinMaxCurve(0.09f, 0.18f);
			velocityOverLifetime.x = new MinMaxCurve(-0.22f, 0.22f);
			velocityOverLifetime.y = new MinMaxCurve(0.85f, 1.65f);
			velocityOverLifetime.z = new MinMaxCurve(-0.22f, 0.22f);
			break;
		case 3:
			main.startLifetime = new MinMaxCurve(2.8f, 4f);
			main.startSpeed = new MinMaxCurve(0.05f, 0.15f);
			main.startSize = new MinMaxCurve(0.1f, 0.18f);
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.x = new MinMaxCurve(-0.2f, 0.2f);
			velocityOverLifetime.y = new MinMaxCurve(-0.82f, -0.45f);
			velocityOverLifetime.z = new MinMaxCurve(-0.2f, 0.2f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(-1.2f, 1.2f);
			break;
		case 4:
			main.startLifetime = new MinMaxCurve(1.1f, 1.7f);
			main.startSpeed = MinMaxCurve.op_Implicit(0f);
			main.startSize = new MinMaxCurve(0.11f, 0.2f);
			velocityOverLifetime.y = new MinMaxCurve(-2.4f, -1.6f);
			break;
		default:
			main.startLifetime = new MinMaxCurve(2f, 3f);
			main.startSpeed = MinMaxCurve.op_Implicit(0.05f);
			main.startSize = new MinMaxCurve(0.11f, 0.2f);
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.orbitalY = new MinMaxCurve(1.8f);
			velocityOverLifetime.y = new MinMaxCurve(-0.12f, 0.22f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(1.4f, 2.4f);
			break;
		}
		colorOverLifetime.enabled = true;
		Gradient val = new Gradient();
		val.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.9f, 0.22f),
			new GradientAlphaKey(0.85f, 0.72f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val);
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe[3]
		{
			new Keyframe(0f, 0.45f),
			new Keyframe(0.25f, 1f),
			new Keyframe(1f, 0.25f)
		}));
		F1006.Play();
	}

	private void DestroyAura()
	{
		if ((Object)(object)F1005 != (Object)null)
		{
			Object.Destroy((Object)(object)F1005);
			F1005 = null;
			F1006 = null;
		}
		if ((Object)(object)F1007 != (Object)null)
		{
			Object.Destroy((Object)(object)F1007);
			F1007 = null;
		}
		F1008 = -1;
	}

	private Color M1318(int P_0, float P_1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == 3 || F0950.FootprintColorIdx == 0)
		{
			return RainbowColor(P_1, 0.38f, 0f, 0.9f);
		}
		return UiTheme.M0468(F0950.FootprintColorIdx);
	}

	private void UpdateFootprints(Player P_0)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		if (!F0950.FootstepTrail)
		{
			if ((Object)(object)F1009 != (Object)null)
			{
				Object.Destroy((Object)(object)F1009);
				F1009 = null;
				F1010 = null;
			}
			if ((Object)(object)F1011 != (Object)null)
			{
				Object.Destroy((Object)(object)F1011);
				F1011 = null;
			}
			return;
		}
		int num = Mathf.Clamp(F0950.FootprintStyle, 0, TrailNames.Length - 1);
		Color val = M1318(num, F1041);
		if ((Object)(object)F1009 == (Object)null || (Object)(object)F1010 == (Object)null)
		{
			int effectLayer = FxTextureLibrary.GetEffectLayer();
			F1011 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, val, 3145);
			F1009 = new GameObject("SandboxFootstepTrailPs");
			F1009.layer = effectLayer;
			FxTextureLibrary.StripColliders(F1009);
			F1010 = FxTextureLibrary.AddParticleSystem(F1009, F1011, (ParticleSystemSimulationSpace)1, 180);
			MainModule main = F1010.main;
			main.startLifetime = new MinMaxCurve(0.55f, 0.95f);
			main.startSpeed = new MinMaxCurve(0.08f, 0.28f);
			main.startSize = new MinMaxCurve(0.1f, 0.2f);
			main.startColor = MinMaxGradient.op_Implicit(Color.white);
			main.gravityModifier = MinMaxCurve.op_Implicit(-0.05f);
			ShapeModule shape = F1010.shape;
			shape.enabled = true;
			shape.shapeType = (ParticleSystemShapeType)10;
			shape.radius = 0.22f;
			ColorOverLifetimeModule colorOverLifetime = F1010.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val2 = new Gradient();
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[2]
			{
				new GradientAlphaKey(0.85f, 0f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new MinMaxGradient(val2);
			SizeOverLifetimeModule sizeOverLifetime = F1010.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.1f));
			F1010.Play();
		}
		F1009.transform.position = ((Component)P_0).transform.position + Vector3.up * 0.08f;
		if ((Object)(object)F1011 != (Object)null)
		{
			FxTextureLibrary.SetMaterialColor(F1011, val);
		}
		bool flag = (Object)(object)P_0.movement != (Object)null && P_0.movement.isMoving && P_0.movement.isGrounded;
		EmissionModule emission = F1010.emission;
		emission.rateOverTime = MinMaxCurve.op_Implicit(flag ? 26f : 3f);
	}

	private void M1320()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		if (F1013 == null || F1013.Length != 4)
		{
			F1013 = new Material[4];
			F1013[0] = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.ScorchCrater, Color.white, 3090);
			F1013[1] = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SnowCrystal, Color.white, 3145);
			F1013[2] = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.MagicRune, Color.white, 3145);
			F1013[3] = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.RingShockwave, Color.white, 3145);
			if (F1014 == null)
			{
				F1014 = new MaterialPropertyBlock();
			}
		}
	}

	private void M1321(Player P_0, float P_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		M1323(P_1);
		if (!F0950.FootstepTrail)
		{
			F1016 = false;
			return;
		}
		if ((Object)(object)P_0.movement == (Object)null || !P_0.movement.isGrounded)
		{
			F1016 = false;
			return;
		}
		Vector3 position = ((Component)P_0).transform.position;
		if (!F1016)
		{
			F1015 = position;
			F1016 = true;
			return;
		}
		Vector3 val = position - F1015;
		if (val.sqrMagnitude >= 0.46240002f)
		{
			F1015 = position;
			F1017 = !F1017;
			Vector3 val2 = ((Component)P_0).transform.right * (F1017 ? (-0.17f) : 0.17f);
			M1322(position + val2, ((Component)P_0).transform.forward);
		}
	}

	private void M1322(Vector3 P_0, Vector3 P_1)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		M1320();
		RaycastHit val = default;
		if (Physics.Raycast(P_0 + Vector3.up * 0.75f, Vector3.down, ref val, 2.2f, 1146880))
		{
			int num = Mathf.Clamp(F0950.FootprintStyle, 0, TrailNames.Length - 1);
			Color f = M1318(num, F1041);
			Material val2 = F1013[num];
			int effectLayer = FxTextureLibrary.GetEffectLayer();
			Vector3 val3 = Vector3.ProjectOnPlane(P_1, val.normal);
			if (val3.sqrMagnitude < 0.001f)
			{
				val3 = Vector3.ProjectOnPlane(Vector3.forward, val.normal);
			}
			val3.Normalize();
			Quaternion rotation = Quaternion.LookRotation(val3, val.normal) * Quaternion.Euler(90f, 0f, 0f);
			Vector3 val4 = ((num == 0) ? new Vector3(0.46f, 0.46f, 0.46f) : new Vector3(0.42f, 0.42f, 0.42f));
			T0110 t;
			if (F1012.Count >= 32)
			{
				t = F1012[0];
				F1012.RemoveAt(0);
			}
			else
			{
				GameObject val5 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "SandboxFootprint", null, val.point, val4, val2);
				val5.layer = effectLayer;
				FxTextureLibrary.StripColliders(val5);
				t = new T0110
				{
					F1057 = val5,
					F1058 = val5.GetComponent<MeshRenderer>()
				};
			}
			t.F1057.layer = effectLayer;
			t.F1057.transform.position = val.point + val.normal * 0.018f;
			t.F1057.transform.rotation = rotation;
			t.F1057.transform.localScale = val4 * 0.72f;
			t.F1057.SetActive(true);
			if ((Object)(object)t.F1058 != (Object)null)
			{
				((Renderer)t.F1058).sharedMaterial = val2;
			}
			t.F1059 = 0f;
			t.F1060 = 2.6f;
			t.F1061 = f;
			t.F1062 = val4;
			F1012.Add(t);
		}
	}

	private void M1323(float P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (F1012.Count == 0)
		{
			return;
		}
		if (F1014 == null)
		{
			F1014 = new MaterialPropertyBlock();
		}
		for (int num = F1012.Count - 1; num >= 0; num--)
		{
			T0110 t = F1012[num];
			if (t == null || (Object)(object)t.F1057 == (Object)null)
			{
				F1012.RemoveAt(num);
			}
			else
			{
				t.F1059 += P_0;
				if (t.F1059 >= t.F1060)
				{
					Object.Destroy((Object)(object)t.F1057);
					F1012.RemoveAt(num);
				}
				else
				{
					float num2 = Mathf.Clamp01(t.F1059 / t.F1060);
					float num3 = ((num2 < 0.08f) ? Mathf.Lerp(0.72f, 1.04f, FxTextureLibrary.EaseOutCubic(num2 / 0.08f)) : Mathf.Lerp(1.04f, 0.9f, (num2 - 0.08f) / 0.92f));
					t.F1057.transform.localScale = t.F1062 * num3;
					float num4 = ((num2 < 0.1f) ? (num2 / 0.1f) : Mathf.Clamp01(1f - (num2 - 0.1f) / 0.9f));
					Color val = new Color(t.F1061.r, t.F1061.g, t.F1061.b, t.F1061.a * num4 * 0.9f);
					if ((Object)(object)t.F1058 != (Object)null)
					{
						M1278(F1014, val, ((Renderer)t.F1058).sharedMaterial);
						((Renderer)t.F1058).SetPropertyBlock(F1014);
					}
				}
			}
		}
	}

	private void M1324()
	{
		if ((Object)(object)F1009 != (Object)null)
		{
			Object.Destroy((Object)(object)F1009);
			F1009 = null;
			F1010 = null;
		}
		if ((Object)(object)F1011 != (Object)null)
		{
			Object.Destroy((Object)(object)F1011);
			F1011 = null;
		}
		for (int i = 0; i < F1012.Count; i++)
		{
			if (F1012[i] != null && (Object)(object)F1012[i].F1057 != (Object)null)
			{
				Object.Destroy((Object)(object)F1012[i].F1057);
			}
		}
		F1012.Clear();
		if (F1013 != null)
		{
			for (int j = 0; j < F1013.Length; j++)
			{
				if ((Object)(object)F1013[j] != (Object)null)
				{
					Object.Destroy((Object)(object)F1013[j]);
				}
			}
			F1013 = null;
		}
		F1016 = false;
	}

	private Color GetChinaHatColor(float P_0)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Color result = (F0950.ChinaHatRainbow ? RainbowColor(P_0, 0.25f, 0.12f) : UiTheme.M0468(F0950.ChinaHatColorIdx));
		result.a = 1f;
		return result;
	}

	private void M1326(Color P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Color val = Color.Lerp(P_0, Color.white, 0.56f);
		val.a = 1f;
		Color val2 = new Color(val.r, val.g, val.b, 0.42f);
		if ((Object)(object)F1020 == (Object)null)
		{
			F1020 = FxTextureLibrary.CreateStandardMaterial(P_0, 0.3f, 0.72f, 0.32f, 2004);
		}
		else
		{
			FxTextureLibrary.M0544(F1020, P_0, 0.32f);
		}
		if ((Object)(object)F1021 == (Object)null)
		{
			F1021 = FxTextureLibrary.CreateStandardMaterial(val, 0.72f, 0.86f, 0.58f, 2006);
		}
		else
		{
			FxTextureLibrary.M0544(F1021, val, 0.58f);
		}
		if ((Object)(object)F1022 == (Object)null)
		{
			F1022 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, val2, 3140);
		}
		else
		{
			FxTextureLibrary.SetMaterialColor(F1022, val2);
		}
	}

	private void UpdateChinaHat(Player P_0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		if (!F0950.ChinaHat)
		{
			M1342();
			return;
		}
		int num = Mathf.Clamp(F0950.ChinaHatStyle, 0, ChinaHatNames.Length - 1);
		Color chinaHatColor = GetChinaHatColor(F1041);
		M1326(chinaHatColor);
		bool flag = F1023 != num;
		F1023 = num;
		if (((Object)(object)P_0.life == (Object)null || !P_0.life.isDead) && (F0950.PhotoStudioMode || (Object)(object)P_0.look == (Object)null || (int)P_0.look.perspective == 1))
		{
			if (F1018 == null || (Object)(object)F1018.F1063 == (Object)null)
			{
				if (F1018 != null)
				{
					M1340(F1018);
				}
				F1018 = M1329("SandboxLocalChinaHat", num);
			}
			else if (flag)
			{
				M1330(F1018, num);
			}
			M1331(F1018, P_0, num, true);
		}
		else if (F1018 != null)
		{
			M1340(F1018);
			F1018 = null;
		}
		if (!F0950.ApplyCosmeticsToPlayers || Provider.clients == null)
		{
			M1341();
			return;
		}
		F1028.Clear();
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			if (val == null || (Object)(object)val.player == (Object)null || (Object)(object)val.player == (Object)(object)P_0 || !IsPlayerAlive(val.player))
			{
				continue;
			}
			int instanceID = ((Object)val.player).GetInstanceID();
			F1028.Add(instanceID);
			if (!F1019.TryGetValue(instanceID, out var value) || value == null || (Object)(object)value.F1063 == (Object)null)
			{
				if (value != null)
				{
					M1340(value);
				}
				value = M1329("SandboxRemoteHat_" + instanceID, num);
				F1019[instanceID] = value;
			}
			else if (flag)
			{
				M1330(value, num);
			}
			M1331(value, val.player, num, false);
		}
		F1029.Clear();
		foreach (KeyValuePair<int, T0111> item in F1019)
		{
			if (!F1028.Contains(item.Key))
			{
				F1029.Add(item.Key);
			}
		}
		for (int j = 0; j < F1029.Count; j++)
		{
			int key = F1029[j];
			M1340(F1019[key]);
			F1019.Remove(key);
		}
	}

	private void UpdateChinaHatTransform(Player P_0)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		int num = Mathf.Clamp(F0950.ChinaHatStyle, 0, ChinaHatNames.Length - 1);
		if (F1018 != null && (Object)(object)F1018.F1063 != (Object)null && (Object)(object)P_0 != (Object)null)
		{
			if (!F0950.PhotoStudioMode && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0)
			{
				if (F1018.F1063.activeSelf)
				{
					F1018.F1063.SetActive(false);
				}
			}
			else
			{
				if (!F1018.F1063.activeSelf)
				{
					F1018.F1063.SetActive(true);
				}
				M1331(F1018, P_0, num, true);
			}
		}
		if (F1019.Count == 0 || Provider.clients == null)
		{
			return;
		}
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			if (val != null && !((Object)(object)val.player == (Object)null) && !((Object)(object)val.player == (Object)(object)P_0))
			{
				int instanceID = ((Object)val.player).GetInstanceID();
				if (F1019.TryGetValue(instanceID, out var value) && value != null && (Object)(object)value.F1063 != (Object)null)
				{
					M1331(value, val.player, num, false);
				}
			}
		}
	}

	private T0111 M1329(string P_0, int P_1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		GameObject val = new GameObject(P_0);
		val.layer = effectLayer;
		MeshFilter f = val.AddComponent<MeshFilter>();
		MeshRenderer val2 = val.AddComponent<MeshRenderer>();
		((Renderer)val2).sharedMaterial = F1020;
		((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val2).receiveShadows = false;
		GameObject val3 = new GameObject("HatAccentSub");
		val3.transform.SetParent(val.transform, false);
		val3.layer = effectLayer;
		MeshFilter f2 = val3.AddComponent<MeshFilter>();
		MeshRenderer val4 = val3.AddComponent<MeshRenderer>();
		((Renderer)val4).sharedMaterial = F1021;
		((Renderer)val4).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val4).receiveShadows = false;
		GameObject val5 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "HatCrownGlow", val.transform, new Vector3(0f, 0.04f, 0f), new Vector3(0.56f, 0.56f, 0.56f), F1022);
		val5.layer = effectLayer;
		val5.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		MeshRenderer component = val5.GetComponent<MeshRenderer>();
		FxTextureLibrary.StripColliders(val);
		T0111 t = new T0111
		{
			F1063 = val,
			F1064 = f,
			F1065 = val2,
			F1067 = val3,
			F1068 = f2,
			F1069 = val4,
			F1071 = val5,
			F1072 = component
		};
		M1330(t, P_1);
		return t;
	}

	private void M1330(T0111 P_0, int P_1)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 != null && !((Object)(object)P_0.F1064 == (Object)null))
		{
			if ((Object)(object)P_0.F1066 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1066);
				P_0.F1066 = null;
			}
			if ((Object)(object)P_0.F1070 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1070);
				P_0.F1070 = null;
			}
			M1332(P_1, out var val, out var val2);
			P_0.F1066 = val;
			P_0.F1070 = val2;
			P_0.F1064.sharedMesh = val;
			if ((Object)(object)P_0.F1068 != (Object)null && (Object)(object)P_0.F1067 != (Object)null)
			{
				P_0.F1068.sharedMesh = val2;
				P_0.F1067.SetActive((Object)(object)val2 != (Object)null);
				P_0.F1067.transform.localPosition = Vector3.zero;
				P_0.F1067.transform.localRotation = Quaternion.identity;
			}
			if ((Object)(object)P_0.F1065 != (Object)null)
			{
				((Renderer)P_0.F1065).sharedMaterial = F1020;
			}
			if ((Object)(object)P_0.F1069 != (Object)null)
			{
				((Renderer)P_0.F1069).sharedMaterial = F1021;
			}
			if ((Object)(object)P_0.F1072 != (Object)null)
			{
				((Renderer)P_0.F1072).sharedMaterial = F1022;
			}
			if ((Object)(object)P_0.F1071 != (Object)null)
			{
				float num = ((P_1 == 1 || P_1 == 4 || P_1 == 6 || P_1 == 11) ? 0.72f : 0.5f);
				P_0.F1071.transform.localPosition = new Vector3(0f, P_1 switch
				{
					6 => 0f, 
					0 => 0.08f, 
					_ => 0.02f, 
				}, 0f);
				P_0.F1071.transform.localScale = new Vector3(num, num, num);
			}
		}
	}

	private void M1331(T0111 P_0, Player P_1, int P_2, bool P_3)
	{
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || (Object)(object)P_0.F1063 == (Object)null || (Object)(object)P_1 == (Object)null)
		{
			return;
		}
		M1283(P_1, out var val, out var val2, out var val3);
		float num = (P_3 ? Mathf.Clamp(F0950.ChinaHatScale, 0.5f, 1.8f) : 1f);
		float num2 = (P_3 ? F0950.ChinaHatHeightOffset : 0f);
		float num3 = (P_3 ? Mathf.Clamp(F0950.ChinaHatSpinSpeed, 0f, 3f) : 1f);
		float num4 = 0f;
		float num5;
		switch (P_2)
		{
		case 0:
			num5 = 0.022f * num;
			break;
		case 1:
			num5 = 0.145f * num + Mathf.Sin(F1041 * 2.5f) * 0.018f;
			break;
		case 2:
			num5 = 0.032f * num;
			break;
		case 3:
			num5 = -0.012f * num;
			num4 = 0.028f * num;
			break;
		case 4:
			num5 = 0.125f * num + Mathf.Sin(F1041 * 2.3f) * 0.016f;
			break;
		case 5:
			num5 = 0.018f * num;
			num4 = 0.022f * num;
			break;
		case 6:
			num5 = 0.024f * num + Mathf.Sin(F1041 * 2f) * 0.01f;
			num4 = -0.105f * num;
			break;
		case 7:
			num5 = 0.028f * num;
			break;
		case 8:
			num5 = 0.014f * num;
			num4 = 0.01f * num;
			break;
		case 9:
			num5 = -0.01f * num;
			num4 = 0.022f * num;
			break;
		case 10:
			num5 = 0.02f * num;
			num4 = 0.018f * num;
			break;
		default:
			num5 = 0.155f * num + Mathf.Sin(F1041 * 2.2f) * 0.018f;
			break;
		}
		Vector3 position = val + val2 * (num5 + num2) + val3 * num4;
		P_0.F1063.transform.position = position;
		P_0.F1063.transform.localScale = Vector3.one * num;
		switch (P_2)
		{
		case 1:
		case 4:
		case 11:
		{
			Vector3 up = ((Component)P_1).transform.up;
			Vector3 val6;
			if (!(Vector3.Dot(val2, up) < 0.4f))
			{
				Vector3 val5 = Vector3.Slerp(up, val2, 0.38f);
				val6 = val5.normalized;
			}
			else
			{
				val6 = val2;
			}
			Vector3 val7 = val6;
			Vector3 val8 = Vector3.ProjectOnPlane(val3, val7);
			if (val8.sqrMagnitude < 0.0001f)
			{
				val8 = Vector3.forward;
			}
			val8.Normalize();
			Quaternion val9 = Quaternion.LookRotation(val8, val7);
			float num7 = F1041 * 54f * num3;
			Quaternion val10 = P_2 switch
			{
				1 => Quaternion.Euler(Mathf.Sin(F1041 * 1.6f) * 4.2f, num7, Mathf.Cos(F1041 * 1.25f) * 4.2f), 
				11 => Quaternion.Euler(Mathf.Sin(F1041 * 1.3f) * 6f, num7, Mathf.Cos(F1041 * 1.3f) * 6f), 
				_ => Quaternion.Euler(0f, num7, 0f), 
			};
			P_0.F1063.transform.rotation = val9 * val10;
			if ((Object)(object)P_0.F1067 != (Object)null && P_0.F1067.activeSelf)
			{
				float num8 = ((P_2 == 11) ? 14f : 0f);
				P_0.F1067.transform.localRotation = Quaternion.Euler(num8, (0f - F1041) * 124f * num3, 0f);
			}
			break;
		}
		case 6:
		{
			Quaternion val4 = Quaternion.LookRotation(val3, val2);
			float num6 = F1041 * 36f * num3;
			P_0.F1063.transform.rotation = val4 * Quaternion.Euler(74f, 0f, 0f) * Quaternion.Euler(0f, num6, 0f);
			if ((Object)(object)P_0.F1067 != (Object)null && P_0.F1067.activeSelf)
			{
				P_0.F1067.transform.localRotation = Quaternion.Euler(0f, (0f - F1041) * 82f * num3, 0f);
			}
			break;
		}
		default:
			P_0.F1063.transform.rotation = Quaternion.LookRotation(val3, val2);
			if ((Object)(object)P_0.F1067 != (Object)null && P_0.F1067.activeSelf)
			{
				P_0.F1067.transform.localRotation = Quaternion.identity;
			}
			break;
		}
	}

	private static void M1332(int P_0, out Mesh P_1, out Mesh P_2)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_100f: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13df: Unknown result type (might be due to invalid IL or missing references)
		//IL_121c: Unknown result type (might be due to invalid IL or missing references)
		//IL_121e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_123e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1252: Unknown result type (might be due to invalid IL or missing references)
		//IL_1257: Unknown result type (might be due to invalid IL or missing references)
		//IL_125c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1260: Unknown result type (might be due to invalid IL or missing references)
		//IL_1265: Unknown result type (might be due to invalid IL or missing references)
		//IL_127e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_1282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_104a: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1088: Unknown result type (might be due to invalid IL or missing references)
		//IL_108d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1108: Unknown result type (might be due to invalid IL or missing references)
		//IL_110a: Unknown result type (might be due to invalid IL or missing references)
		//IL_112c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1131: Unknown result type (might be due to invalid IL or missing references)
		//IL_114b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_116f: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11da: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1417: Unknown result type (might be due to invalid IL or missing references)
		//IL_1432: Unknown result type (might be due to invalid IL or missing references)
		//IL_143a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1441: Unknown result type (might be due to invalid IL or missing references)
		//IL_1446: Unknown result type (might be due to invalid IL or missing references)
		//IL_1448: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_152e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_130c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1310: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Unknown result type (might be due to invalid IL or missing references)
		//IL_1317: Unknown result type (might be due to invalid IL or missing references)
		//IL_1326: Unknown result type (might be due to invalid IL or missing references)
		//IL_132b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1330: Unknown result type (might be due to invalid IL or missing references)
		//IL_1334: Unknown result type (might be due to invalid IL or missing references)
		//IL_1339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1380: Unknown result type (might be due to invalid IL or missing references)
		//IL_1382: Unknown result type (might be due to invalid IL or missing references)
		//IL_1384: Unknown result type (might be due to invalid IL or missing references)
		//IL_139d: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1357: Unknown result type (might be due to invalid IL or missing references)
		//IL_1359: Unknown result type (might be due to invalid IL or missing references)
		//IL_135b: Unknown result type (might be due to invalid IL or missing references)
		//IL_136e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1370: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1474: Unknown result type (might be due to invalid IL or missing references)
		//IL_1476: Unknown result type (might be due to invalid IL or missing references)
		//IL_1478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		List<Vector3> list4 = new List<Vector3>();
		List<Color> list5 = new List<Color>();
		List<int> list6 = new List<int>();
		Color white = Color.white;
		Color val = new Color(0.88f, 0.9f, 0.96f, 1f);
		Color val2 = new Color(0.68f, 0.72f, 0.84f, 1f);
		Vector3 val7;
		switch (P_0)
		{
		case 0:
		{
			float[] array9 = new float[5] { 0f, 0.11f, 0.23f, 0.355f, 0.475f };
			float[] array10 = new float[5] { 0.235f, 0.168f, 0.104f, 0.046f, 0f };
			Color[] array11 = new Color[5] { white, white, val, val, val2 };
			list.Add(new Vector3(0f, array10[0], 0f));
			list2.Add(array11[0]);
			for (int num41 = 1; num41 < array9.Length; num41++)
			{
				for (int num42 = 0; num42 <= 36; num42++)
				{
					float num43 = (float)num42 * ((float)Math.PI / 18f);
					list.Add(new Vector3(Mathf.Cos(num43) * array9[num41], array10[num41], Mathf.Sin(num43) * array9[num41]));
					list2.Add(array11[num41]);
				}
			}
			int num44 = 37;
			for (int num45 = 0; num45 < 36; num45++)
			{
				list3.Add(0);
				list3.Add(1 + num45);
				list3.Add(1 + num45 + 1);
			}
			for (int num46 = 1; num46 < array9.Length - 1; num46++)
			{
				int num47 = 1 + (num46 - 1) * num44;
				int num48 = 1 + num46 * num44;
				for (int num49 = 0; num49 < 36; num49++)
				{
					list3.Add(num47 + num49);
					list3.Add(num48 + num49);
					list3.Add(num47 + num49 + 1);
					list3.Add(num47 + num49 + 1);
					list3.Add(num48 + num49);
					list3.Add(num48 + num49 + 1);
				}
			}
			M1335(list4, list5, list6, 0.458f, 0.484f, 0.018f, 36, white, val);
			M1336(list4, list5, list6, 0.232f, 0.25f, 0.026f, -0.008f, 24, val, val2);
			M1339(list4, list5, list6, new Vector3(0f, 0.252f, 0f), 0.022f, 0.052f, white, val);
			break;
		}
		case 1:
		{
			M1335(list, list2, list3, 0.285f, 0.345f, 0.024f, 32, white, val);
			for (int num20 = 0; num20 < 4; num20++)
			{
				float num21 = (float)num20 * ((float)Math.PI / 2f);
				M1339(list, list2, list3, new Vector3(Mathf.Cos(num21) * 0.315f, 0f, Mathf.Sin(num21) * 0.315f), 0.028f, 0.068f, white, val);
			}
			M1335(list4, list5, list6, 0.188f, 0.222f, 0.018f, 28, white, val);
			for (int num22 = 0; num22 < 8; num22++)
			{
				float num23 = (float)num22 * ((float)Math.PI / 4f);
				M1339(list4, list5, list6, new Vector3(Mathf.Cos(num23) * 0.205f, 0f, Mathf.Sin(num23) * 0.205f), 0.016f, 0.038f, white, val);
			}
			break;
		}
		case 2:
		{
			M1335(list, list2, list3, 0.246f, 0.276f, 0.062f, 28, val, val2);
			M1336(list4, list5, list6, 0.274f, 0.284f, 0.014f, -0.024f, 28, white, val);
			float num25 = (float)Math.PI / 4f;
			for (int num26 = 0; num26 < 8; num26++)
			{
				bool flag3 = num26 % 2 == 0;
				float num27 = (flag3 ? 0.198f : 0.132f);
				float num28 = (flag3 ? 0.286f : 0.278f);
				float num29 = ((float)num26 + 0.06f) * num25;
				float num30 = ((float)num26 + 0.5f) * num25;
				float num31 = ((float)num26 + 0.94f) * num25;
				Vector3 item = new Vector3(Mathf.Cos(num29) * 0.246f, 0.031f, Mathf.Sin(num29) * 0.246f);
				Vector3 item2 = new Vector3(Mathf.Cos(num29) * 0.276f, 0.031f, Mathf.Sin(num29) * 0.276f);
				Vector3 item3 = new Vector3(Mathf.Cos(num31) * 0.276f, 0.031f, Mathf.Sin(num31) * 0.276f);
				Vector3 item4 = new Vector3(Mathf.Cos(num31) * 0.246f, 0.031f, Mathf.Sin(num31) * 0.246f);
				Vector3 item5 = new Vector3(Mathf.Cos(num30) * num28, num27, Mathf.Sin(num30) * num28);
				int count = list.Count;
				list.Add(item);
				list2.Add(val);
				list.Add(item2);
				list2.Add(val);
				list.Add(item3);
				list2.Add(val);
				list.Add(item4);
				list2.Add(val);
				list.Add(item5);
				list2.Add(white);
				list3.Add(count + 1);
				list3.Add(count + 4);
				list3.Add(count + 2);
				list3.Add(count + 3);
				list3.Add(count + 4);
				list3.Add(count);
				list3.Add(count);
				list3.Add(count + 4);
				list3.Add(count + 1);
				list3.Add(count + 2);
				list3.Add(count + 4);
				list3.Add(count + 3);
				if (flag3)
				{
					M1339(list4, list5, list6, new Vector3(Mathf.Cos(num30) * (num28 + 0.004f), num27 + 0.026f, Mathf.Sin(num30) * (num28 + 0.004f)), 0.02f, 0.046f, white, val);
				}
			}
			break;
		}
		case 3:
		{
			for (int l = -1; l <= 1; l += 2)
			{
				Vector3[] array = new Vector3[5]
				{
					new Vector3((float)l * 0.155f, 0f, 0.025f),
					new Vector3((float)l * 0.225f, 0.055f, 0.035f),
					new Vector3((float)l * 0.268f, 0.135f, 0.048f),
					new Vector3((float)l * 0.262f, 0.215f, 0.072f),
					new Vector3((float)l * 0.235f, 0.275f, 0.098f)
				};
				float[] array2 = new float[5] { 0.054f, 0.044f, 0.033f, 0.021f, 0.011f };
				Vector3 val8 = new Vector3((float)l * 0.205f, 0.335f, 0.125f);
				M1338(list, list2, list3, array, array2, val8, val2, white);
				M1339(list4, list5, list6, new Vector3((float)l * 0.175f, 0.018f, 0.028f), 0.058f, 0.036f, white, val);
			}
			break;
		}
		case 4:
		{
			for (int m = 0; m < 6; m++)
			{
				float num7 = (float)m * ((float)Math.PI / 3f);
				float num8 = ((m % 2 == 0) ? 0.038f : (-0.022f));
				M1339(list, list2, list3, new Vector3(Mathf.Cos(num7) * 0.335f, num8, Mathf.Sin(num7) * 0.335f), 0.046f, 0.145f, white, val2);
			}
			M1335(list4, list5, list6, 0.195f, 0.215f, 0.014f, 24, white, val);
			for (int n = 0; n < 3; n++)
			{
				float num9 = (float)n * ((float)Math.PI * 2f / 3f) + 0.52f;
				M1339(list4, list5, list6, new Vector3(Mathf.Cos(num9) * 0.205f, 0f, Mathf.Sin(num9) * 0.205f), 0.022f, 0.062f, white, val);
			}
			break;
		}
		case 5:
		{
			M1337(list, list2, list3, 0.248f, 0.278f, 0.034f, -20f, 200f, 22, val, val2);
			M1336(list, list2, list3, 0.244f, 0.264f, 0.018f, -0.008f, 24, val2, val2);
			for (int num50 = -2; num50 <= 2; num50++)
			{
				int num51 = Mathf.Abs(num50);
				float num52 = (float)Math.PI / 2f + (float)num50 * 0.3f;
				float num53 = num51 switch
				{
					1 => 0.054f, 
					0 => 0.078f, 
					_ => 0.036f, 
				};
				float num54 = num51 switch
				{
					1 => 0.108f, 
					0 => 0.155f, 
					_ => 0.072f, 
				};
				M1339(list4, list5, list6, new Vector3(Mathf.Cos(num52) * 0.274f, num53, Mathf.Sin(num52) * 0.274f), num51 switch
				{
					1 => 0.028f, 
					0 => 0.036f, 
					_ => 0.022f, 
				}, num54, white, val);
			}
			break;
		}
		case 6:
		{
			M1335(list, list2, list3, 0.285f, 0.325f, 0.02f, 36, white, val);
			for (int num10 = 0; num10 < 12; num10++)
			{
				float num11 = (float)num10 * ((float)Math.PI / 6f);
				bool flag2 = num10 % 2 == 0;
				Vector3 val9 = new Vector3(Mathf.Cos(num11), 0f, Mathf.Sin(num11));
				Vector3 val10 = new Vector3(0f - Mathf.Sin(num11), 0f, Mathf.Cos(num11));
				float num12 = (flag2 ? 0.185f : 0.115f);
				float num13 = (flag2 ? 0.034f : 0.022f);
				M1333(list, list2, list3, val9 * 0.312f, val9, val10, num12, num13, 0.014f, 0.24f, val, white, white);
			}
			M1335(list4, list5, list6, 0.228f, 0.252f, 0.015f, 32, white, val);
			for (int num14 = 0; num14 < 8; num14++)
			{
				float num15 = (float)num14 * ((float)Math.PI / 4f);
				Vector3 val11 = new Vector3(Mathf.Cos(num15), 0f, Mathf.Sin(num15));
				Vector3 val12 = new Vector3(0f - Mathf.Sin(num15), 0f, Mathf.Cos(num15));
				M1333(list4, list5, list6, val11 * 0.246f, val11, val12, 0.052f, 0.016f, 0.012f, 0.35f, white, white, val);
			}
			break;
		}
		case 7:
		{
			M1335(list, list2, list3, 0.25f, 0.282f, 0.068f, 32, val, val2);
			M1336(list4, list5, list6, 0.28f, 0.292f, 0.014f, -0.026f, 32, white, val);
			M1336(list4, list5, list6, 0.28f, 0.29f, 0.01f, 0.026f, 32, white, val);
			for (int k = 0; k < 8; k++)
			{
				float num3 = (float)Math.PI / 2f + (float)k * ((float)Math.PI / 4f);
				Vector3 val5 = new Vector3(Mathf.Cos(num3), 0f, Mathf.Sin(num3));
				Vector3 val6 = new Vector3(0f - Mathf.Sin(num3), 0f, Mathf.Cos(num3));
				float num4;
				switch (k)
				{
				default:
					num4 = ((k % 2 == 0) ? 0.168f : 0.12f);
					break;
				case 1:
				case 7:
					num4 = 0.195f;
					break;
				case 0:
					num4 = 0.255f;
					break;
				}
				float num5 = num4;
				float num6 = ((k == 0) ? 0.16f : 0.22f);
				val7 = Vector3.up + val5 * num6;
				Vector3 normalized = val7.normalized;
				M1333(list, list2, list3, val5 * 0.268f + Vector3.up * 0.024f, normalized, val6, num5, (k == 0) ? 0.044f : 0.032f, 0.022f, 0.28f, val2, val, white);
				if (k == 0 || k == 2 || k == 4 || k == 6)
				{
					M1339(list4, list5, list6, val5 * (0.278f + num5 * num6 * 0.55f) + Vector3.up * (0.045f + num5 * 0.42f), 0.018f, 0.058f, white, val);
				}
			}
			M1339(list4, list5, list6, new Vector3(0f, 0.245f, 0f), 0.034f, 0.095f, white, val2);
			break;
		}
		case 8:
		{
			for (int num32 = -1; num32 <= 1; num32 += 2)
			{
				Vector3[] array7 = new Vector3[7];
				float[] array8 = new float[7] { 0.013f, 0.014f, 0.014f, 0.013f, 0.012f, 0.01f, 0.008f };
				for (int num33 = 0; num33 < 7; num33++)
				{
					float num34 = (float)num33 / 6f;
					float num35 = ((num32 > 0) ? Mathf.Lerp(-82f, 76f, num34) : Mathf.Lerp(-98f, -256f, num34)) * ((float)Math.PI / 180f);
					float num36 = Mathf.Lerp(-0.012f, 0.022f, num34);
					array7[num33] = new Vector3(Mathf.Cos(num35) * 0.258f, num36, Mathf.Sin(num35) * 0.258f);
				}
				val7 = array7[6] - array7[5];
				Vector3 normalized4 = val7.normalized;
				M1338(list, list2, list3, array7, array8, array7[6] + normalized4 * 0.022f, val2, white);
				for (int num37 = 0; num37 < 9; num37++)
				{
					float num38 = ((float)num37 + 0.35f) / 9.2f;
					float num39 = ((num32 > 0) ? Mathf.Lerp(-72f, 68f, num38) : Mathf.Lerp(-108f, -248f, num38)) * ((float)Math.PI / 180f);
					Vector3 val16 = new Vector3(Mathf.Cos(num39), 0f, Mathf.Sin(num39));
					Vector3 val17 = ((num32 > 0) ? new Vector3(0f - Mathf.Sin(num39), 0f, Mathf.Cos(num39)) : new Vector3(Mathf.Sin(num39), 0f, 0f - Mathf.Cos(num39)));
					float num40 = Mathf.Lerp(-0.01f, 0.022f, num38);
					Vector3 val18 = val16 * 0.262f + Vector3.up * num40;
					val7 = val17 * 0.8f + Vector3.up * 0.52f + val16 * 0.24f;
					Vector3 normalized5 = val7.normalized;
					val7 = Vector3.Cross(normalized5, val16);
					Vector3 normalized6 = val7.normalized;
					M1333(list, list2, list3, val18, normalized5, normalized6, 0.092f, 0.024f, 0.009f, 0.4f, val, white, white);
					val7 = val17 * 0.86f - Vector3.up * 0.22f + val16 * 0.28f;
					Vector3 normalized7 = val7.normalized;
					val7 = Vector3.Cross(normalized7, val16);
					Vector3 normalized8 = val7.normalized;
					M1333(list4, list5, list6, val18 - Vector3.up * 0.006f, normalized7, normalized8, 0.076f, 0.02f, 0.008f, 0.4f, val, white, val);
				}
			}
			M1339(list4, list5, list6, new Vector3(0f, 0.032f, 0.274f), 0.024f, 0.056f, white, val);
			break;
		}
		case 9:
		{
			M1337(list, list2, list3, 0.248f, 0.274f, 0.028f, 25f, 155f, 16, val, val2);
			M1339(list4, list5, list6, new Vector3(0f, 0.028f, 0.28f), 0.03f, 0.078f, white, val);
			for (int num24 = -1; num24 <= 1; num24 += 2)
			{
				Vector3[] array3 = new Vector3[5]
				{
					new Vector3((float)num24 * 0.145f, 0.01f, 0.11f),
					new Vector3((float)num24 * 0.215f, 0.068f, 0.035f),
					new Vector3((float)num24 * 0.265f, 0.145f, -0.065f),
					new Vector3((float)num24 * 0.278f, 0.235f, -0.185f),
					new Vector3((float)num24 * 0.245f, 0.315f, -0.295f)
				};
				float[] array4 = new float[5] { 0.056f, 0.046f, 0.035f, 0.023f, 0.012f };
				Vector3 val15 = new Vector3((float)num24 * 0.195f, 0.385f, -0.385f);
				M1338(list, list2, list3, array3, array4, val15, val2, white);
				Vector3[] array5 = new Vector3[3]
				{
					new Vector3((float)num24 * 0.195f, -0.005f, 0.075f),
					new Vector3((float)num24 * 0.252f, 0.035f, 0.015f),
					new Vector3((float)num24 * 0.288f, 0.088f, -0.055f)
				};
				float[] array6 = new float[3] { 0.028f, 0.019f, 0.01f };
				M1338(list4, list5, list6, array5, array6, new Vector3((float)num24 * 0.305f, 0.135f, -0.115f), val, white);
				M1339(list4, list5, list6, new Vector3((float)num24 * 0.165f, 0.022f, 0.095f), 0.052f, 0.034f, white, val);
			}
			break;
		}
		case 10:
		{
			M1337(list, list2, list3, 0.248f, 0.278f, 0.034f, -15f, 195f, 22, val, val2);
			Vector3 val13 = new Vector3(0f, 0.012f, 0.278f);
			val7 = Vector3.up + new Vector3(0f, 0f, 0.12f);
			M1333(list4, list5, list6, val13, val7.normalized, Vector3.right, 0.185f, 0.034f, 0.018f, 0.3f, val, white, white);
			for (int num16 = -1; num16 <= 1; num16 += 2)
			{
				for (int num17 = 0; num17 < 5; num17++)
				{
					float num18 = (float)num17 / 4f;
					Vector3 val14 = new Vector3((float)num16 * (0.248f + num18 * 0.018f), 0.008f + num18 * 0.022f, 0.065f - num18 * 0.055f);
					val7 = new Vector3((float)num16 * (0.26f + num18 * 0.1f), 0.42f + num18 * 0.28f, -0.86f + num18 * 0.12f);
					Vector3 normalized2 = val7.normalized;
					val7 = Vector3.Cross(normalized2, new Vector3((float)num16, 0f, 0f));
					Vector3 normalized3 = val7.normalized;
					float num19 = Mathf.Lerp(0.22f, 0.36f, num18);
					if (num17 % 2 == 0)
					{
						M1333(list, list2, list3, val14, normalized2, normalized3, num19, 0.032f, 0.012f, 0.36f, val, white, white);
					}
					else
					{
						M1333(list4, list5, list6, val14, normalized2, normalized3, num19 * 0.94f, 0.028f, 0.012f, 0.36f, val, white, white);
					}
				}
			}
			break;
		}
		default:
		{
			M1335(list, list2, list3, 0.248f, 0.304f, 0.026f, 36, val, val2);
			for (int i = 0; i < 8; i++)
			{
				float num = (float)i * ((float)Math.PI / 4f);
				bool flag = i % 2 == 0;
				Vector3 val3 = new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num));
				Vector3 val4 = new Vector3(0f - Mathf.Sin(num), 0f, Mathf.Cos(num));
				M1333(list, list2, list3, val3 * 0.295f, val3, val4, flag ? 0.155f : 0.095f, flag ? 0.032f : 0.022f, 0.014f, 0.25f, val2, white, white);
			}
			M1335(list4, list5, list6, 0.355f, 0.376f, 0.014f, 32, white, val);
			for (int j = 0; j < 4; j++)
			{
				float num2 = (float)j * ((float)Math.PI / 2f) + 0.39f;
				M1339(list4, list5, list6, new Vector3(Mathf.Cos(num2) * 0.366f, 0f, Mathf.Sin(num2) * 0.366f), 0.028f, 0.068f, white, val);
			}
			M1339(list4, list5, list6, new Vector3(0f, 0.055f, 0f), 0.032f, 0.082f, white, val);
			break;
		}
		}
		P_1 = M1334(list, list2, list3);
		P_2 = ((list4.Count >= 3) ? M1334(list4, list5, list6) : null);
	}

	private static void M1333(List<Vector3> P_0, List<Color> P_1, List<int> P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, float P_6, float P_7, float P_8, float P_9, Color P_10, Color P_11, Color P_12)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((P_4.sqrMagnitude > 0.0001f) ? P_4.normalized : Vector3.up);
		Vector3 val2 = Vector3.ProjectOnPlane(P_5, val);
		if (val2.sqrMagnitude < 0.0001f)
		{
			val2 = Vector3.Cross(val, (Mathf.Abs(val.y) > 0.9f) ? Vector3.right : Vector3.up);
		}
		val2.Normalize();
		Vector3 val3 = Vector3.Cross(val, val2);
		Vector3 normalized = val3.normalized;
		Vector3 val4 = P_3 + val * (P_6 * Mathf.Clamp(P_9, 0.12f, 0.85f));
		int count = P_0.Count;
		P_0.Add(P_3);
		P_1.Add(P_10);
		P_0.Add(val4 + val2 * P_7);
		P_1.Add(P_11);
		P_0.Add(val4 + normalized * P_8);
		P_1.Add(P_12);
		P_0.Add(val4 - val2 * P_7);
		P_1.Add(P_11);
		P_0.Add(val4 - normalized * P_8);
		P_1.Add(P_12);
		P_0.Add(P_3 + val * P_6);
		P_1.Add(P_12);
		for (int i = 0; i < 4; i++)
		{
			int item = count + 1 + i;
			int item2 = count + 1 + ((i + 1) & 3);
			P_2.Add(count);
			P_2.Add(item2);
			P_2.Add(item);
			P_2.Add(item);
			P_2.Add(item2);
			P_2.Add(count + 5);
		}
	}

	private static Mesh M1334(List<Vector3> P_0, List<Color> P_1, List<int> P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Mesh val = new Mesh
		{
			hideFlags = (HideFlags)61
		};
		val.SetVertices(P_0);
		val.SetColors(P_1);
		List<Vector2> list = new List<Vector2>(P_0.Count);
		for (int i = 0; i < P_0.Count; i++)
		{
			Vector3 val2 = P_0[i];
			list.Add(new Vector2(val2.x * 2.2f + val2.z * 1.4f, val2.y * 2.8f + ((i < P_1.Count) ? (P_1[i].g * 0.25f) : 0f)));
		}
		val.SetUVs(0, list);
		val.SetTriangles(P_2, 0);
		val.RecalculateNormals();
		val.RecalculateBounds();
		return val;
	}

	private static void M1335(List<Vector3> P_0, List<Color> P_1, List<int> P_2, float P_3, float P_4, float P_5, int P_6, Color P_7, Color P_8)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		M1336(P_0, P_1, P_2, P_3, P_4, P_5, 0f, P_6, P_7, P_8);
	}

	private static void M1336(List<Vector3> P_0, List<Color> P_1, List<int> P_2, float P_3, float P_4, float P_5, float P_6, int P_7, Color P_8, Color P_9)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		float num = P_6 + P_5 * 0.5f;
		float num2 = P_6 - P_5 * 0.5f;
		for (int i = 0; i <= P_7; i++)
		{
			float num3 = (float)i * ((float)Math.PI * 2f / (float)P_7);
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			P_0.Add(new Vector3(num4 * P_3, num, num5 * P_3));
			P_1.Add(P_8);
			P_0.Add(new Vector3(num4 * P_4, num, num5 * P_4));
			P_1.Add(P_8);
			P_0.Add(new Vector3(num4 * P_4, num2, num5 * P_4));
			P_1.Add(P_9);
			P_0.Add(new Vector3(num4 * P_3, num2, num5 * P_3));
			P_1.Add(P_9);
		}
		for (int j = 0; j < P_7; j++)
		{
			int num6 = count + j * 4;
			int num7 = num6 + 4;
			P_2.Add(num6);
			P_2.Add(num7);
			P_2.Add(num6 + 1);
			P_2.Add(num6 + 1);
			P_2.Add(num7);
			P_2.Add(num7 + 1);
			P_2.Add(num6 + 1);
			P_2.Add(num7 + 1);
			P_2.Add(num6 + 2);
			P_2.Add(num6 + 2);
			P_2.Add(num7 + 1);
			P_2.Add(num7 + 2);
			P_2.Add(num6 + 3);
			P_2.Add(num6 + 2);
			P_2.Add(num7 + 3);
			P_2.Add(num6 + 2);
			P_2.Add(num7 + 2);
			P_2.Add(num7 + 3);
			P_2.Add(num6);
			P_2.Add(num6 + 3);
			P_2.Add(num7);
			P_2.Add(num6 + 3);
			P_2.Add(num7 + 3);
			P_2.Add(num7);
		}
	}

	private static void M1337(List<Vector3> P_0, List<Color> P_1, List<int> P_2, float P_3, float P_4, float P_5, float P_6, float P_7, int P_8, Color P_9, Color P_10)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		float num = P_5 * 0.5f;
		for (int i = 0; i <= P_8; i++)
		{
			float num2 = (float)i / (float)P_8;
			float num3 = Mathf.Lerp(P_6, P_7, num2) * ((float)Math.PI / 180f);
			float num4 = Mathf.Sin(num2 * (float)Math.PI) * 0.018f;
			float num5 = Mathf.Cos(num3);
			float num6 = Mathf.Sin(num3);
			P_0.Add(new Vector3(num5 * P_3, num + num4, num6 * P_3));
			P_1.Add(P_9);
			P_0.Add(new Vector3(num5 * P_4, num + num4, num6 * P_4));
			P_1.Add(P_9);
			P_0.Add(new Vector3(num5 * P_4, 0f - num + num4 * 0.4f, num6 * P_4));
			P_1.Add(P_10);
			P_0.Add(new Vector3(num5 * P_3, 0f - num + num4 * 0.4f, num6 * P_3));
			P_1.Add(P_10);
		}
		for (int j = 0; j < P_8; j++)
		{
			int num7 = count + j * 4;
			int num8 = num7 + 4;
			P_2.Add(num7);
			P_2.Add(num8);
			P_2.Add(num7 + 1);
			P_2.Add(num7 + 1);
			P_2.Add(num8);
			P_2.Add(num8 + 1);
			P_2.Add(num7 + 1);
			P_2.Add(num8 + 1);
			P_2.Add(num7 + 2);
			P_2.Add(num7 + 2);
			P_2.Add(num8 + 1);
			P_2.Add(num8 + 2);
			P_2.Add(num7 + 3);
			P_2.Add(num7 + 2);
			P_2.Add(num8 + 3);
			P_2.Add(num7 + 2);
			P_2.Add(num8 + 2);
			P_2.Add(num8 + 3);
			P_2.Add(num7);
			P_2.Add(num7 + 3);
			P_2.Add(num8);
			P_2.Add(num7 + 3);
			P_2.Add(num8 + 3);
			P_2.Add(num8);
		}
	}

	private static void M1338(List<Vector3> P_0, List<Color> P_1, List<int> P_2, Vector3[] P_3, float[] P_4, Vector3 P_5, Color P_6, Color P_7)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		int num = P_3.Length;
		int count = P_0.Count;
		for (int i = 0; i < num; i++)
		{
			Vector3 val = P_3[i];
			Vector3 val2 = ((i + 1 < num) ? P_3[i + 1] : P_5);
			Vector3 val3 = ((i > 0) ? P_3[i - 1] : val);
			Vector3 val4 = val2 - val3;
			if (val4.sqrMagnitude < 0.0001f)
			{
				val4 = Vector3.up;
			}
			val4.Normalize();
			Vector3 val5 = ((Mathf.Abs(Vector3.Dot(val4, Vector3.forward)) > 0.9f) ? Vector3.right : Vector3.forward);
			Vector3 val6 = Vector3.Cross(val4, val5);
			Vector3 normalized = val6.normalized;
			val6 = Vector3.Cross(val4, normalized);
			Vector3 normalized2 = val6.normalized;
			Color item = Color.Lerp(P_6, P_7, (float)i / (float)num);
			float num2 = ((i % 2 == 1) ? 1.06f : 1f);
			float num3 = P_4[i] * num2;
			for (int j = 0; j <= 12; j++)
			{
				float num4 = (float)j * ((float)Math.PI / 6f);
				Vector3 val7 = (normalized * Mathf.Cos(num4) + normalized2 * Mathf.Sin(num4)) * num3;
				P_0.Add(val + val7);
				P_1.Add(item);
			}
		}
		int count2 = P_0.Count;
		P_0.Add(P_5);
		P_1.Add(P_7);
		int num5 = 13;
		for (int k = 0; k < num - 1; k++)
		{
			int num6 = count + k * num5;
			int num7 = count + (k + 1) * num5;
			for (int l = 0; l < 12; l++)
			{
				P_2.Add(num6 + l);
				P_2.Add(num7 + l);
				P_2.Add(num6 + l + 1);
				P_2.Add(num6 + l + 1);
				P_2.Add(num7 + l);
				P_2.Add(num7 + l + 1);
			}
		}
		int num8 = count + (num - 1) * num5;
		for (int m = 0; m < 12; m++)
		{
			P_2.Add(num8 + m);
			P_2.Add(count2);
			P_2.Add(num8 + m + 1);
		}
	}

	private static void M1339(List<Vector3> P_0, List<Color> P_1, List<int> P_2, Vector3 P_3, float P_4, float P_5, Color P_6, Color P_7)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		float num = P_5 * 0.5f;
		Color item = Color.Lerp(P_6, P_7, 0.45f);
		P_0.Add(P_3 + Vector3.up * num);
		P_1.Add(P_6);
		P_0.Add(P_3 - Vector3.up * num);
		P_1.Add(P_7);
		P_0.Add(P_3 + new Vector3(P_4, 0f, 0f));
		P_1.Add(item);
		P_0.Add(P_3 + new Vector3(0f, 0f, P_4));
		P_1.Add(item);
		P_0.Add(P_3 + new Vector3(0f - P_4, 0f, 0f));
		P_1.Add(item);
		P_0.Add(P_3 + new Vector3(0f, 0f, 0f - P_4));
		P_1.Add(item);
		P_2.Add(count);
		P_2.Add(count + 2);
		P_2.Add(count + 3);
		P_2.Add(count);
		P_2.Add(count + 3);
		P_2.Add(count + 4);
		P_2.Add(count);
		P_2.Add(count + 4);
		P_2.Add(count + 5);
		P_2.Add(count);
		P_2.Add(count + 5);
		P_2.Add(count + 2);
		P_2.Add(count + 1);
		P_2.Add(count + 3);
		P_2.Add(count + 2);
		P_2.Add(count + 1);
		P_2.Add(count + 4);
		P_2.Add(count + 3);
		P_2.Add(count + 1);
		P_2.Add(count + 5);
		P_2.Add(count + 4);
		P_2.Add(count + 1);
		P_2.Add(count + 2);
		P_2.Add(count + 5);
	}

	private static void M1340(T0111 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F1066 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1066);
				P_0.F1066 = null;
			}
			if ((Object)(object)P_0.F1070 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1070);
				P_0.F1070 = null;
			}
			if ((Object)(object)P_0.F1063 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1063);
				P_0.F1063 = null;
			}
		}
	}

	private void M1341()
	{
		foreach (KeyValuePair<int, T0111> item in F1019)
		{
			M1340(item.Value);
		}
		F1019.Clear();
	}

	private void M1342()
	{
		if (F1018 != null)
		{
			M1340(F1018);
			F1018 = null;
		}
		M1341();
		if ((Object)(object)F1020 != (Object)null)
		{
			Object.Destroy((Object)(object)F1020);
			F1020 = null;
		}
		if ((Object)(object)F1021 != (Object)null)
		{
			Object.Destroy((Object)(object)F1021);
			F1021 = null;
		}
		if ((Object)(object)F1022 != (Object)null)
		{
			Object.Destroy((Object)(object)F1022);
			F1022 = null;
		}
		F1023 = -1;
	}

	private Color GetWingsColor(float P_0)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (F0950.WingsRainbow)
		{
			return RainbowColor(P_0, 0.25f, 0.25f);
		}
		return UiTheme.M0468(F0950.WingsColorIdx);
	}

	private void M1344()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(F0950.WingsStyle, 0, WingsNames.Length - 1);
		Color wingsColor = GetWingsColor(F1041);
		Color val = Color.Lerp(wingsColor, Color.white, 0.55f);
		if (F1034 != num)
		{
			if ((Object)(object)F1030 != (Object)null)
			{
				Object.Destroy((Object)(object)F1030);
				F1030 = null;
			}
			if ((Object)(object)F1031 != (Object)null)
			{
				Object.Destroy((Object)(object)F1031);
				F1031 = null;
			}
			F1034 = num;
		}
		float num2 = 0.18f;
		float num3 = 0.56f;
		float num4 = 0.22f;
		float num5 = 0.45f;
		float num6 = 0.72f;
		float num7 = 0.4f;
		switch (num)
		{
		case 2:
			num2 = 0.78f;
			num3 = 0.86f;
			num4 = 0.28f;
			num5 = 0.88f;
			num6 = 0.9f;
			num7 = 0.62f;
			break;
		case 6:
			num2 = 0.3f;
			num3 = 0.94f;
			num4 = 0.38f;
			num5 = 0.45f;
			num6 = 0.96f;
			num7 = 0.68f;
			break;
		case 1:
		case 3:
			num2 = 0.22f;
			num3 = 0.48f;
			num4 = 0.14f;
			num5 = 0.52f;
			num6 = 0.74f;
			num7 = 0.3f;
			break;
		case 4:
			num2 = 0.26f;
			num3 = 0.64f;
			num4 = 0.34f;
			num5 = 0.62f;
			num6 = 0.82f;
			num7 = 0.58f;
			break;
		}
		if ((Object)(object)F1030 == (Object)null)
		{
			F1030 = FxTextureLibrary.CreateStandardMaterial(wingsColor, num2, num3, num4);
		}
		else
		{
			FxTextureLibrary.M0544(F1030, wingsColor, num4);
		}
		if ((Object)(object)F1031 == (Object)null)
		{
			F1031 = FxTextureLibrary.CreateStandardMaterial(val, num5, num6, num7, 2002);
		}
		else
		{
			FxTextureLibrary.M0544(F1031, val, num7);
		}
		if ((Object)(object)F1032 == (Object)null)
		{
			F1032 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SurfaceGrain, new Color(wingsColor.r, wingsColor.g, wingsColor.b, 0.68f), 3092);
			M1284(F1032);
		}
		else
		{
			FxTextureLibrary.SetMaterialColor(F1032, new Color(wingsColor.r, wingsColor.g, wingsColor.b, 0.68f));
		}
		if ((Object)(object)F1033 == (Object)null)
		{
			F1033 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(val.r, val.g, val.b, 0.58f), 3145);
		}
		else
		{
			FxTextureLibrary.SetMaterialColor(F1033, new Color(val.r, val.g, val.b, 0.58f));
		}
	}

	private void UpdateWings(Player P_0, float P_1)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		if (!F0950.WingsEnabled)
		{
			M1363();
			return;
		}
		int num = Mathf.Clamp(F0950.WingsStyle, 0, WingsNames.Length - 1);
		M1344();
		if (((Object)(object)P_0.life == (Object)null || !P_0.life.isDead) && (F0950.PhotoStudioMode || (Object)(object)P_0.look == (Object)null || (int)P_0.look.perspective == 1))
		{
			if (F1026 == null || (Object)(object)F1026.F1073 == (Object)null || F1026.F1087 != num)
			{
				if (F1026 != null)
				{
					M1361(F1026);
				}
				F1026 = M1347("SandboxLocalWings", num);
			}
			M1359(F1026, P_0, P_1, true);
			M1360(F1026, P_0, true);
		}
		else if (F1026 != null)
		{
			M1361(F1026);
			F1026 = null;
		}
		if (!F0950.ApplyCosmeticsToPlayers || Provider.clients == null)
		{
			M1362();
			return;
		}
		F1028.Clear();
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			if (val == null || (Object)(object)val.player == (Object)null || (Object)(object)val.player == (Object)(object)P_0 || !IsPlayerAlive(val.player))
			{
				continue;
			}
			int instanceID = ((Object)val.player).GetInstanceID();
			F1028.Add(instanceID);
			if (!F1027.TryGetValue(instanceID, out var value) || value == null || (Object)(object)value.F1073 == (Object)null || value.F1087 != num)
			{
				if (value != null)
				{
					M1361(value);
				}
				value = M1347("SandboxRemoteWings_" + instanceID, num);
				F1027[instanceID] = value;
			}
			M1359(value, val.player, P_1, false);
			M1360(value, val.player, false);
		}
		F1029.Clear();
		foreach (KeyValuePair<int, T0112> item in F1027)
		{
			if (!F1028.Contains(item.Key))
			{
				F1029.Add(item.Key);
			}
		}
		for (int j = 0; j < F1029.Count; j++)
		{
			int key = F1029[j];
			M1361(F1027[key]);
			F1027.Remove(key);
		}
	}

	private void UpdateWingTransform(Player P_0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		if (F1026 != null && (Object)(object)F1026.F1073 != (Object)null && (Object)(object)P_0 != (Object)null)
		{
			if (!F0950.PhotoStudioMode && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0)
			{
				if (F1026.F1073.activeSelf)
				{
					F1026.F1073.SetActive(false);
				}
			}
			else
			{
				if (!F1026.F1073.activeSelf)
				{
					F1026.F1073.SetActive(true);
				}
				M1360(F1026, P_0, true);
			}
		}
		if (F1027.Count == 0 || Provider.clients == null)
		{
			return;
		}
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			if (val != null && !((Object)(object)val.player == (Object)null) && !((Object)(object)val.player == (Object)(object)P_0))
			{
				int instanceID = ((Object)val.player).GetInstanceID();
				if (F1027.TryGetValue(instanceID, out var value) && value != null && (Object)(object)value.F1073 != (Object)null)
				{
					M1360(value, val.player, false);
				}
			}
		}
	}

	private T0112 M1347(string P_0, int P_1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		GameObject val = new GameObject(P_0);
		val.layer = effectLayer;
		T0112 t = new T0112
		{
			F1073 = val,
			F1087 = P_1
		};
		Mesh val2 = M1353(P_1);
		M1352(t, "DorsalSpineCrest", val.transform, new Vector3(0f, 0.02f, 0.005f), Quaternion.identity, val2, (P_1 == 1 || P_1 == 3) ? F1030 : F1031);
		float num = ((P_1 == 4 || P_1 == 7) ? 0.62f : 0.46f);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "WingBackGlow", val.transform, new Vector3(0f, 0.03f, -0.025f), new Vector3(num, num, num), F1033).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		t.F1074 = M1350(t, val.transform, -1f, P_1, out t.F1076, out t.F1082, out t.F1084);
		t.F1075 = M1350(t, val.transform, 1f, P_1, out t.F1077, out t.F1083, out t.F1085);
		switch (P_1)
		{
		case 7:
			t.F1078 = M1348(t, val.transform, -1f, true);
			t.F1079 = M1348(t, val.transform, 1f, true);
			t.F1080 = M1348(t, val.transform, -1f, false);
			t.F1081 = M1348(t, val.transform, 1f, false);
			break;
		case 4:
			t.F1080 = M1349(t, val.transform, -1f);
			t.F1081 = M1349(t, val.transform, 1f);
			break;
		}
		SetLayerRecursive(val, effectLayer);
		FxTextureLibrary.StripColliders(val);
		return t;
	}

	private Transform M1348(T0112 P_0, Transform P_1, float P_2, bool P_3)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject((P_3 ? "UpperSeraph_" : "LowerSeraph_") + ((P_2 < 0f) ? "L" : "R"));
		val.transform.SetParent(P_1, false);
		val.transform.localPosition = new Vector3(P_2 * 0.065f, P_3 ? 0.115f : (-0.095f), -0.018f);
		Color white = Color.white;
		Color val2 = new Color(0.86f, 0.88f, 0.96f, 1f);
		float num = (P_3 ? 0.62f : 0.58f);
		Vector3[] array = new Vector3[4]
		{
			Vector3.zero,
			new Vector3(P_2 * num * 0.36f, P_3 ? 0.1f : 0.04f, -0.012f),
			new Vector3(P_2 * num * 0.72f, P_3 ? 0.16f : 0.05f, -0.024f),
			new Vector3(P_2 * num, P_3 ? 0.15f : 0.02f, -0.034f)
		};
		float[] array2 = new float[4] { 0.024f, 0.02f, 0.015f, 0.009f };
		M1352(P_0, "SubSeraphSpar", val.transform, Vector3.zero, Quaternion.identity, M1356(array, array2, val2, white), F1031);
		for (int i = 0; i < 5; i++)
		{
			float num2 = (float)i / 4f;
			Vector3 val3 = Vector3.Lerp(array[0] + new Vector3(P_2 * 0.08f, 0.02f, -0.005f), array[3], num2);
			float num3 = Mathf.Lerp(0.42f, P_3 ? 0.74f : 0.68f, num2);
			float num4 = (P_3 ? Mathf.Lerp(-24f, 14f, num2) : Mathf.Lerp(-38f, -4f, num2));
			Mesh val4 = M1354(P_2, num3, 0.092f, 0.022f, P_3 ? 0.035f : 0.055f);
			M1352(P_0, "SubSeraphPlume_" + i, val.transform, val3, Quaternion.Euler(0f, P_2 * (6f + num2 * 6f), P_2 * num4), val4, (i % 2 == 0) ? F1030 : F1031);
		}
		return val.transform;
	}

	private Transform M1349(T0112 P_0, Transform P_1, float P_2)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("PhoenixStreamers_" + ((P_2 < 0f) ? "L" : "R"));
		val.transform.SetParent(P_1, false);
		val.transform.localPosition = new Vector3(P_2 * 0.06f, -0.06f, -0.022f);
		for (int i = 0; i < 3; i++)
		{
			float num = (float)i / 2f;
			float num2 = Mathf.Lerp(0.86f, 0.64f, num);
			Quaternion val2 = Quaternion.Euler(0f, P_2 * (12f + num * 8f), P_2 * (-74f + num * 14f));
			Mesh val3 = M1354(P_2, num2, 0.085f, 0.018f, -0.045f);
			M1352(P_0, "PhoenixRibbon_" + i, val.transform, new Vector3(P_2 * (0.02f + num * 0.05f), -0.02f * (float)i, -0.01f * (float)i), val2, val3, (i == 1) ? F1031 : F1030);
		}
		return val.transform;
	}

	private Transform M1350(T0112 P_0, Transform P_1, float P_2, int P_3, out Transform P_4, out Transform[] P_5, out Vector3[] P_6)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1154: Unknown result type (might be due to invalid IL or missing references)
		//IL_116c: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1233: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Expected Obj, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Expected Obj, but got Unknown
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1271: Unknown result type (might be due to invalid IL or missing references)
		//IL_1278: Expected Obj, but got Unknown
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_131a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1330: Unknown result type (might be due to invalid IL or missing references)
		//IL_1337: Unknown result type (might be due to invalid IL or missing references)
		//IL_133c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1367: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1016: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_104e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_1386: Unknown result type (might be due to invalid IL or missing references)
		//IL_1394: Unknown result type (might be due to invalid IL or missing references)
		//IL_1396: Unknown result type (might be due to invalid IL or missing references)
		//IL_13de: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_1544: Unknown result type (might be due to invalid IL or missing references)
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1561: Unknown result type (might be due to invalid IL or missing references)
		//IL_1582: Unknown result type (might be due to invalid IL or missing references)
		//IL_1451: Unknown result type (might be due to invalid IL or missing references)
		//IL_1467: Unknown result type (might be due to invalid IL or missing references)
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_148e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1604: Unknown result type (might be due to invalid IL or missing references)
		//IL_161a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1621: Unknown result type (might be due to invalid IL or missing references)
		//IL_1642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Expected Obj, but got Unknown
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_1697: Unknown result type (might be due to invalid IL or missing references)
		//IL_169e: Expected Obj, but got Unknown
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_174f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1765: Unknown result type (might be due to invalid IL or missing references)
		//IL_176c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1771: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_170f: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1823: Unknown result type (might be due to invalid IL or missing references)
		//IL_1828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_18eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_187e: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cf: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject((P_2 < 0f) ? "LeftWingArm" : "RightWingArm");
		val.transform.SetParent(P_1, false);
		val.transform.localPosition = new Vector3(P_2 * 0.075f, 0.02f, -0.01f);
		GameObject val2 = new GameObject((P_2 < 0f) ? "LeftOuterWing" : "RightOuterWing");
		val2.transform.SetParent(val.transform, false);
		val2.transform.localPosition = new Vector3(P_2 * 0.42f, 0.19f, -0.03f);
		P_4 = val2.transform;
		P_5 = new Transform[8];
		P_6 = new Vector3[8];
		Color white = Color.white;
		Color val3 = new Color(0.86f, 0.88f, 0.96f, 1f);
		Color val4 = new Color(0.62f, 0.66f, 0.78f, 1f);
		if (P_3 != 6)
		{
			float num = P_3 switch
			{
				5 => 0.68f, 
				3 => 1.28f, 
				_ => 1f, 
			};
			Vector3[] array = new Vector3[4]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(P_2 * 0.14f, 0.08f, -0.01f),
				new Vector3(P_2 * 0.28f, 0.15f, -0.02f),
				new Vector3(P_2 * 0.43f, 0.195f, -0.03f)
			};
			float[] array2 = new float[4]
			{
				0.036f * num,
				0.032f * num,
				0.028f * num,
				0.024f * num
			};
			M1352(P_0, "InnerWingArch", val.transform, Vector3.zero, Quaternion.identity, M1356(array, array2, val3, white), (P_3 == 2 || P_3 == 5) ? F1031 : F1030);
			Vector3[] array3 = new Vector3[4]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(P_2 * 0.16f, 0.055f, -0.01f),
				new Vector3(P_2 * 0.32f, 0.085f, -0.022f),
				new Vector3(P_2 * 0.46f, 0.075f, -0.035f)
			};
			float[] array4 = new float[4]
			{
				0.025f * num,
				0.021f * num,
				0.016f * num,
				0.01f * num
			};
			M1352(P_0, "OuterWingArch", val2.transform, Vector3.zero, Quaternion.identity, M1356(array3, array4, white, val3), (P_3 == 1 || P_3 == 3) ? F1030 : F1031);
			M1352(P_0, "ShoulderRootCollar", val.transform, new Vector3(P_2 * 0.02f, 0.01f, 0f), Quaternion.Euler(0f, 0f, 90f), M1309(0.028f * num, 0.044f * num, 0.036f, 12), F1031);
			M1352(P_0, "CarpalJointCuff", val2.transform, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), M1309(0.022f * num, 0.034f * num, 0.03f, 12), F1031);
		}
		switch (P_3)
		{
		case 1:
		case 3:
		{
			bool flag5 = P_3 == 3;
			float num19 = (flag5 ? 0.31f : 0.24f);
			Vector3[] array7 = new Vector3[3]
			{
				new Vector3(0f, 0.01f, 0f),
				new Vector3(P_2 * 0.04f, num19 * 0.38f, -0.005f),
				new Vector3(P_2 * 0.062f, num19 * 0.72f, -0.01f)
			};
			float[] array8 = ((!flag5) ? new float[3] { 0.026f, 0.018f, 0.009f } : new float[3] { 0.034f, 0.023f, 0.012f });
			Mesh val23 = M1357(array7, array8, new Vector3(P_2 * 0.048f, num19, -0.015f), val4, white);
			M1352(P_0, "ApexWingTalon", val2.transform, Vector3.zero, Quaternion.identity, val23, F1031);
			if (flag5)
			{
				Mesh val24 = M1355(P_2, 0.14f, 0.048f, 0.028f);
				for (int n = 0; n < 3; n++)
				{
					float num20 = ((float)n + 0.4f) / 3f;
					M1352(P_0, "DragonArchSpike_" + n, val.transform, new Vector3(P_2 * (0.1f + num20 * 0.28f), 0.06f + num20 * 0.13f, -0.015f), Quaternion.Euler(0f, 0f, P_2 * 52f), (n == 0) ? val24 : M1355(P_2, 0.13f, 0.044f, 0.026f), F1031);
				}
				Vector3[] array9 = new Vector3[2]
				{
					new Vector3(0f, 0.01f, 0f),
					new Vector3((0f - P_2) * 0.03f, 0.09f, -0.02f)
				};
				float[] array10 = new float[2] { 0.022f, 0.011f };
				M1352(P_0, "DragonThumbSpur", val2.transform, Vector3.zero, Quaternion.identity, M1357(array9, array10, new Vector3((0f - P_2) * 0.05f, 0.16f, -0.03f), val4, white), F1031);
			}
			float num21 = (flag5 ? 1.16f : 1f);
			Mesh val25 = M1358(new Vector3(P_2 * 0.04f, -0.02f, -0.005f), new Vector3(P_2 * 0.42f, 0.18f, -0.03f), new Vector3(P_2 * 0.08f, -0.44f * num21, -0.02f), new Vector3(P_2 * 0.4f, -0.46f * num21, -0.04f), val3, val4);
			M1352(P_0, "InnerLeatheryMembrane", val.transform, Vector3.zero, Quaternion.identity, val25, F1032);
			Mesh val26 = M1358(new Vector3(0f, -0.01f, 0f), new Vector3(P_2 * (flag5 ? 0.52f : 0.45f), 0.07f, -0.035f), new Vector3((0f - P_2) * 0.02f, -0.64f * num21, -0.01f), new Vector3(P_2 * (flag5 ? 0.66f : 0.56f), -0.42f * num21, -0.05f), white, val4);
			M1352(P_0, "OuterLeatheryMembrane", val2.transform, Vector3.zero, Quaternion.identity, val26, F1032);
			for (int num22 = 0; num22 < 8; num22++)
			{
				bool flag6 = num22 >= 3;
				Transform val27 = (flag6 ? val2.transform : val.transform);
				GameObject val28 = new GameObject("PhalanxPivot_" + num22);
				val28.transform.SetParent(val27, false);
				Vector3 localPosition4;
				Vector3 val29;
				float num24;
				if (!flag6)
				{
					float num23 = (float)num22 / 2f;
					localPosition4 = Vector3.Lerp(new Vector3(P_2 * 0.08f, 0.04f, -0.008f), new Vector3(P_2 * 0.36f, 0.17f, -0.025f), num23);
					val29 = new Vector3(0f, P_2 * 6f, P_2 * (-68f + (float)num22 * 7f));
					num24 = (0.44f + (float)num22 * 0.09f) * (flag5 ? 1.15f : 1f);
				}
				else
				{
					int num25 = num22 - 3;
					float num26 = (float)num25 / 4f;
					localPosition4 = Vector3.Lerp(new Vector3(P_2 * 0.03f, 0.02f, -0.005f), new Vector3(P_2 * 0.45f, 0.075f, -0.035f), num26);
					val29 = new Vector3(0f, P_2 * (8f + (float)num25 * 2.5f), P_2 * (-54f + (float)num25 * 12f));
					num24 = Mathf.Lerp(0.7f, 0.55f, num26) * (flag5 ? 1.18f : 1f);
				}
				val28.transform.localPosition = localPosition4;
				val28.transform.localRotation = Quaternion.Euler(val29);
				Vector3[] array11 = new Vector3[3]
				{
					Vector3.zero,
					new Vector3(P_2 * num24 * 0.36f, -0.02f, -0.01f),
					new Vector3(P_2 * num24 * 0.74f, -0.055f, -0.02f)
				};
				float[] array12 = ((!flag5) ? new float[3] { 0.021f, 0.015f, 0.009f } : new float[3] { 0.027f, 0.019f, 0.011f });
				Mesh val30 = M1357(array11, array12, new Vector3(P_2 * num24, -0.09f, -0.025f), val3, white);
				M1352(P_0, "WingPhalanx_" + num22, val28.transform, Vector3.zero, Quaternion.identity, val30, (num22 == 7) ? F1031 : F1030);
				if (flag5)
				{
					Mesh val31 = M1355(P_2, 0.12f, 0.036f, 0.022f);
					M1352(P_0, "PhalanxClaw_" + num22, val28.transform, new Vector3(P_2 * num24 * 0.94f, -0.08f, -0.024f), Quaternion.Euler(0f, 0f, P_2 * -28f), val31, F1031);
				}
				P_5[num22] = val28.transform;
				P_6[num22] = val29;
			}
			break;
		}
		case 2:
		{
			Mesh val17 = M1355(P_2, 0.34f, 0.11f, 0.048f);
			M1352(P_0, "ThrusterPod", val.transform, new Vector3(P_2 * 0.08f, 0.06f, -0.01f), Quaternion.Euler(0f, P_2 * 8f, P_2 * 24f), val17, F1031);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ThrusterVentGlow", val.transform, new Vector3(P_2 * 0.22f, 0.12f, -0.03f), new Vector3(0.32f, 0.22f, 1f), F1033).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			for (int m = 0; m < 8; m++)
			{
				bool flag4 = m >= 3;
				Transform val18 = (flag4 ? val2.transform : val.transform);
				GameObject val19 = new GameObject("CyberBladePivot_" + m);
				val19.transform.SetParent(val18, false);
				Vector3 localPosition3;
				Vector3 val20;
				float num16;
				if (!flag4)
				{
					float num15 = (float)m / 2f;
					localPosition3 = Vector3.Lerp(new Vector3(P_2 * 0.1f, 0.05f, -0.012f), new Vector3(P_2 * 0.34f, 0.16f, -0.025f), num15);
					val20 = new Vector3(0f, P_2 * 7f, P_2 * (-40f + (float)m * 9f));
					num16 = 0.46f + (float)m * 0.09f;
				}
				else
				{
					int num17 = m - 3;
					float num18 = (float)num17 / 4f;
					localPosition3 = Vector3.Lerp(new Vector3(P_2 * 0.04f, 0.02f, -0.005f), new Vector3(P_2 * 0.45f, 0.08f, -0.035f), num18);
					val20 = new Vector3(0f, P_2 * (8f + (float)num17 * 3f), P_2 * (-18f + (float)num17 * 9.5f));
					num16 = Mathf.Lerp(0.66f, 0.96f, num18);
				}
				val19.transform.localPosition = localPosition3;
				val19.transform.localRotation = Quaternion.Euler(val20);
				Mesh val21 = M1355(P_2, num16, 0.078f, 0.022f);
				M1352(P_0, "ValkyrieBlade_" + m, val19.transform, Vector3.zero, Quaternion.identity, val21, (m % 2 == 0) ? F1030 : F1031);
				Mesh val22 = M1355(P_2, num16 * 0.88f, 0.026f, 0.028f);
				M1352(P_0, "ValkyrieTrim_" + m, val19.transform, new Vector3(0f, 0.032f, 0f), Quaternion.identity, val22, F1031);
				P_5[m] = val19.transform;
				P_6[m] = val20;
			}
			break;
		}
		case 5:
		{
			Mesh val11 = M1351(P_2, 0.62f, 0.06f, -0.58f, 3, white, val4);
			M1352(P_0, "FaeHindwingSail", val.transform, new Vector3(P_2 * 0.06f, 0.02f, -0.01f), Quaternion.Euler(0f, P_2 * 4f, P_2 * -12f), val11, F1032);
			Mesh val12 = M1351(P_2, 0.88f, 0.36f, -0.34f, 4, white, val3);
			M1352(P_0, "FaeForewingSail", val2.transform, new Vector3((0f - P_2) * 0.06f, -0.02f, -0.005f), Quaternion.Euler(0f, P_2 * 6f, P_2 * 14f), val12, F1032);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "FaeShimmerGlow", val2.transform, new Vector3(P_2 * 0.36f, 0.06f, -0.03f), new Vector3(0.68f, 0.52f, 1f), F1033).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			for (int l = 0; l < 8; l++)
			{
				bool flag3 = l >= 3;
				Transform val13 = (flag3 ? val2.transform : val.transform);
				GameObject val14 = new GameObject("FaeFiligreePivot_" + l);
				val14.transform.SetParent(val13, false);
				Vector3 localPosition2;
				Vector3 val15;
				float num12;
				if (!flag3)
				{
					float num11 = (float)l / 2f;
					localPosition2 = new Vector3(P_2 * (0.08f + num11 * 0.18f), 0.02f + num11 * 0.06f, -0.012f);
					val15 = new Vector3(0f, P_2 * 5f, P_2 * (-60f + (float)l * 12f));
					num12 = 0.52f + (float)l * 0.05f;
				}
				else
				{
					int num13 = l - 3;
					float num14 = (float)num13 / 4f;
					localPosition2 = Vector3.Lerp(new Vector3(0f, 0f, -0.005f), new Vector3(P_2 * 0.34f, 0.08f, -0.025f), num14);
					val15 = new Vector3(0f, P_2 * 7f, P_2 * (-20f + (float)num13 * 11f));
					num12 = Mathf.Lerp(0.6f, 0.84f, num14);
				}
				val14.transform.localPosition = localPosition2;
				val14.transform.localRotation = Quaternion.Euler(val15);
				Vector3[] array5 = new Vector3[3]
				{
					Vector3.zero,
					new Vector3(P_2 * num12 * 0.42f, 0.025f, -0.008f),
					new Vector3(P_2 * num12 * 0.78f, 0.01f, -0.016f)
				};
				float[] array6 = new float[3] { 0.014f, 0.01f, 0.006f };
				M1352(P_0, "FaeVein_" + l, val14.transform, Vector3.zero, Quaternion.identity, M1357(array5, array6, new Vector3(P_2 * num12, -0.015f, -0.02f), white, val3), (l % 2 == 0) ? F1031 : F1030);
				Mesh val16 = M1355(P_2, 0.11f, 0.046f, 0.026f);
				M1352(P_0, "FaeDewdrop_" + l, val14.transform, new Vector3(P_2 * num12 * 0.82f, -0.005f, -0.016f), Quaternion.identity, val16, F1031);
				P_5[l] = val14.transform;
				P_6[l] = val15;
			}
			break;
		}
		case 6:
		{
			Mesh val32 = M1355(P_2, 0.24f, 0.12f, 0.068f);
			M1352(P_0, "FrostShoulderPrism", val.transform, new Vector3(P_2 * 0.09f, 0.06f, -0.012f), Quaternion.Euler(0f, P_2 * 10f, P_2 * 28f), val32, F1031);
			Mesh val33 = M1355(P_2, 0.2f, 0.095f, 0.056f);
			M1352(P_0, "FrostCarpalPrism", val2.transform, new Vector3(P_2 * 0.04f, 0.04f, -0.015f), Quaternion.Euler(0f, P_2 * 12f, P_2 * 18f), val33, F1030);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "FrostNexusGlow", val2.transform, new Vector3(P_2 * 0.18f, 0.02f, -0.03f), new Vector3(0.56f, 0.42f, 1f), F1033).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			for (int num27 = 0; num27 < 8; num27++)
			{
				bool flag7 = num27 >= 3;
				Transform val34 = (flag7 ? val2.transform : val.transform);
				GameObject val35 = new GameObject("FrostShardPivot_" + num27);
				val35.transform.SetParent(val34, false);
				Vector3 localPosition5;
				Vector3 val36;
				float num29;
				if (!flag7)
				{
					float num28 = (float)num27 / 2f;
					localPosition5 = new Vector3(P_2 * (0.12f + num28 * 0.2f), 0.04f + num28 * 0.09f, -0.015f);
					val36 = new Vector3(0f, P_2 * 8f, P_2 * (-46f + (float)num27 * 9f));
					num29 = 0.44f + (float)num27 * 0.08f;
				}
				else
				{
					int num30 = num27 - 3;
					float num31 = (float)num30 / 4f;
					localPosition5 = Vector3.Lerp(new Vector3(P_2 * 0.05f, 0.02f, -0.01f), new Vector3(P_2 * 0.44f, 0.09f, -0.032f), num31);
					val36 = new Vector3(0f, P_2 * (9f + (float)num30 * 3f), P_2 * (-22f + (float)num30 * 10.5f));
					num29 = Mathf.Lerp(0.58f, 0.9f, num31);
				}
				val35.transform.localPosition = localPosition5;
				val35.transform.localRotation = Quaternion.Euler(val36);
				Mesh val37 = M1355(P_2, num29, 0.088f, 0.044f);
				M1352(P_0, "FrostCrystalMain_" + num27, val35.transform, new Vector3(P_2 * 0.085f, 0f, 0f), Quaternion.identity, val37, (num27 % 2 == 0) ? F1030 : F1031);
				Mesh val38 = M1355(P_2, num29 * 0.44f, 0.046f, 0.032f);
				M1352(P_0, "FrostSatellite_" + num27, val35.transform, new Vector3(P_2 * (0.14f + num29 * 0.45f), 0.052f, -0.018f), Quaternion.Euler(0f, 0f, P_2 * 6f), val38, F1031);
				P_5[num27] = val35.transform;
				P_6[num27] = val36;
			}
			break;
		}
		default:
		{
			bool flag = P_3 == 4;
			float num2 = (flag ? (-0.048f) : 0.032f);
			float num3 = (flag ? (-0.068f) : 0.055f);
			float num4 = (flag ? 1.12f : 1f);
			for (int i = 0; i < 4; i++)
			{
				float num5 = (float)i / 3f;
				Mesh val5 = M1354(P_2, (0.3f + num5 * 0.1f) * num4, 0.098f, 0.028f, num2);
				M1352(P_0, "InnerCovert_" + i, val.transform, Vector3.Lerp(new Vector3(P_2 * 0.04f, 0.03f, -0.012f), new Vector3(P_2 * 0.36f, 0.175f, -0.032f), num5), Quaternion.Euler(0f, P_2 * 6f, P_2 * (-34f + num5 * 14f)), val5, F1031);
			}
			for (int j = 0; j < 4; j++)
			{
				float num6 = (float)j / 3f;
				Mesh val6 = M1354(P_2, (0.4f + num6 * 0.09f) * num4, 0.095f, 0.026f, num2);
				M1352(P_0, "OuterCovert_" + j, val2.transform, Vector3.Lerp(new Vector3(P_2 * 0.03f, 0.03f, -0.01f), new Vector3(P_2 * 0.36f, 0.082f, -0.032f), num6), Quaternion.Euler(0f, P_2 * 8f, P_2 * (-10f + num6 * 10f)), val6, F1031);
			}
			for (int k = 0; k < 8; k++)
			{
				bool flag2 = k >= 3;
				Transform val7 = (flag2 ? val2.transform : val.transform);
				GameObject val8 = new GameObject("PlumePivot_" + k);
				val8.transform.SetParent(val7, false);
				Vector3 localPosition;
				Vector3 val9;
				float num8;
				if (!flag2)
				{
					float num7 = (float)k / 2f;
					localPosition = Vector3.Lerp(new Vector3(P_2 * 0.06f, 0.03f, -0.008f), new Vector3(P_2 * 0.34f, 0.15f, -0.024f), num7);
					val9 = new Vector3(0f, P_2 * 6f, P_2 * (-48f + (float)k * 10f));
					num8 = (0.48f + (float)k * 0.09f) * num4;
				}
				else
				{
					int num9 = k - 3;
					float num10 = (float)num9 / 4f;
					localPosition = Vector3.Lerp(new Vector3(P_2 * 0.03f, 0.02f, -0.008f), new Vector3(P_2 * 0.45f, 0.075f, -0.032f), num10);
					val9 = new Vector3(0f, P_2 * (8f + (float)num9 * 2.5f), P_2 * (-22f + (float)num9 * 10f + (flag ? 5f : 0f)));
					num8 = Mathf.Lerp(0.66f, 0.98f, num10) * num4;
				}
				val8.transform.localPosition = localPosition;
				val8.transform.localRotation = Quaternion.Euler(val9);
				Mesh val10 = M1354(P_2, num8, flag ? 0.122f : 0.115f, 0.028f, num3);
				M1352(P_0, "PrimaryPlume_" + k, val8.transform, Vector3.zero, Quaternion.identity, val10, (k % 2 == 0) ? F1030 : F1031);
				if (flag2 | flag)
				{
					FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "PlumeGlow_" + k, val8.transform, new Vector3(P_2 * num8 * 0.52f, -0.02f, -0.018f), new Vector3(num8 * (flag ? 0.95f : 0.8f), flag ? 0.28f : 0.22f, 1f), F1033).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
				}
				P_5[k] = val8.transform;
				P_6[k] = val9;
			}
			break;
		}
		}
		return val.transform;
	}

	private static Mesh M1351(float P_0, float P_1, float P_2, float P_3, int P_4, Color P_5, Color P_6)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>(30);
		List<Color> list2 = new List<Color>(30);
		List<int> list3 = new List<int>(168);
		for (int i = 0; i <= 14; i++)
		{
			float num = (float)i / 14f;
			float num2 = Mathf.Sin(Mathf.Pow(num, 0.72f) * (float)Math.PI);
			float num3 = P_0 * P_1 * num;
			float num4 = P_2 * Mathf.Sin(num * (float)Math.PI * 0.88f);
			float num5 = 1f - 0.14f * Mathf.Abs(Mathf.Sin(num * (float)Math.PI * (float)P_4));
			float num6 = P_3 * num2 * num5;
			float num7 = -0.028f * Mathf.Sin(num * (float)Math.PI);
			Color item = Color.Lerp(P_5, P_6, num);
			list.Add(new Vector3(num3, num4, num7 * 0.5f));
			list2.Add(P_5);
			list.Add(new Vector3(num3, num6, num7));
			list2.Add(item);
		}
		for (int j = 0; j < 14; j++)
		{
			int num8 = j * 2;
			list3.Add(num8);
			list3.Add(num8 + 2);
			list3.Add(num8 + 1);
			list3.Add(num8 + 1);
			list3.Add(num8 + 2);
			list3.Add(num8 + 3);
			list3.Add(num8);
			list3.Add(num8 + 1);
			list3.Add(num8 + 2);
			list3.Add(num8 + 1);
			list3.Add(num8 + 3);
			list3.Add(num8 + 2);
		}
		return M1334(list, list2, list3);
	}

	private static GameObject M1352(T0112 P_0, string P_1, Transform P_2, Vector3 P_3, Quaternion P_4, Mesh P_5, Material P_6)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		GameObject val = new GameObject(P_1);
		val.transform.SetParent(P_2, false);
		val.transform.localPosition = P_3;
		val.transform.localRotation = P_4;
		val.AddComponent<MeshFilter>().sharedMesh = P_5;
		MeshRenderer val2 = val.AddComponent<MeshRenderer>();
		((Renderer)val2).sharedMaterial = P_6;
		((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val2).receiveShadows = false;
		if (P_0 != null && (Object)(object)P_5 != (Object)null)
		{
			P_0.F1086.Add(P_5);
		}
		return val;
	}

	private static Mesh M1353(int P_0)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		Color white = Color.white;
		Color val = new Color(0.65f, 0.7f, 0.84f, 1f);
		float num = ((P_0 == 2 || P_0 == 6) ? 0.082f : 0.064f);
		float num2 = ((P_0 == 3 || P_0 == 7) ? 0.28f : 0.22f);
		M1339(list, list2, list3, Vector3.zero, num, num2, white, val);
		M1339(list, list2, list3, new Vector3(-0.055f, 0.02f, -0.008f), 0.035f, 0.12f, white, val);
		M1339(list, list2, list3, new Vector3(0.055f, 0.02f, -0.008f), 0.035f, 0.12f, white, val);
		if (P_0 == 7)
		{
			M1339(list, list2, list3, new Vector3(0f, 0.13f, -0.012f), 0.042f, 0.12f, white, val);
			M1339(list, list2, list3, new Vector3(0f, -0.12f, -0.012f), 0.042f, 0.12f, white, val);
		}
		return M1334(list, list2, list3);
	}

	private static Mesh M1354(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>(26);
		List<Color> list2 = new List<Color>(26);
		List<int> list3 = new List<int>(132);
		Color white = Color.white;
		Color val = new Color(0.84f, 0.88f, 0.98f, 1f);
		Color val2 = new Color(0.7f, 0.76f, 0.92f, 1f);
		for (int i = 0; i < 5; i++)
		{
			float num = (float)i / 5f;
			float num2 = P_0 * P_1 * num;
			float num3 = (0f - P_4) * num * num;
			float num4 = -0.022f * num * num;
			float num5 = Mathf.Sin(Mathf.Clamp01(num * 0.82f + 0.18f) * (float)Math.PI);
			float num6 = P_2 * 0.34f * num5;
			float num7 = P_2 * 0.66f * num5;
			float num8 = P_3 * 0.5f * (1f - num * 0.65f);
			Color item = Color.Lerp(white, val2, num * 0.7f);
			Color item2 = Color.Lerp(val, val2, num);
			list.Add(new Vector3(num2, num3 + num6, num4));
			list2.Add(item);
			list.Add(new Vector3(num2, num3 + num6 * 0.2f, num4 + num8));
			list2.Add(item);
			list.Add(new Vector3(num2, num3 - num7, num4 - 0.004f));
			list2.Add(item2);
			list.Add(new Vector3(num2, num3 + num6 * 0.2f, num4 - num8));
			list2.Add(item);
		}
		int count = list.Count;
		list.Add(new Vector3(P_0 * P_1, 0f - P_4 - P_2 * 0.08f, -0.028f));
		list2.Add(val2);
		for (int j = 0; j < 4; j++)
		{
			int num9 = j * 4;
			int num10 = (j + 1) * 4;
			for (int k = 0; k < 4; k++)
			{
				int num11 = (k + 1) & 3;
				list3.Add(num9 + k);
				list3.Add(num10 + k);
				list3.Add(num9 + num11);
				list3.Add(num9 + num11);
				list3.Add(num10 + k);
				list3.Add(num10 + num11);
			}
		}
		int num12 = 16;
		for (int l = 0; l < 4; l++)
		{
			int num13 = (l + 1) & 3;
			list3.Add(num12 + l);
			list3.Add(count);
			list3.Add(num12 + num13);
		}
		list3.Add(0);
		list3.Add(2);
		list3.Add(1);
		list3.Add(0);
		list3.Add(3);
		list3.Add(2);
		return M1334(list, list2, list3);
	}

	private static Mesh M1355(float P_0, float P_1, float P_2, float P_3)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>(14);
		List<Color> list2 = new List<Color>(14);
		List<int> list3 = new List<int>(36);
		Color white = Color.white;
		Color val = new Color(0.82f, 0.88f, 0.98f, 1f);
		Color item = new Color(0.66f, 0.76f, 0.94f, 1f);
		float[] array = new float[2] { 0f, 0.72f };
		float num = P_2 * 0.5f;
		float num2 = P_3 * 0.5f;
		for (int i = 0; i < array.Length; i++)
		{
			float num3 = array[i];
			float num4 = P_0 * P_1 * num3;
			float num5 = num * ((i == 0) ? 0.85f : 1f);
			float num6 = num2 * ((i == 0) ? 1f : 0.75f);
			Color item2 = ((i == 0) ? white : val);
			list.Add(new Vector3(num4, num5, 0f));
			list2.Add(white);
			list.Add(new Vector3(num4, 0f, num6));
			list2.Add(item2);
			list.Add(new Vector3(num4, 0f - num5, 0f));
			list2.Add(item2);
			list.Add(new Vector3(num4, 0f, 0f - num6));
			list2.Add(item2);
		}
		int count = list.Count;
		list.Add(new Vector3(P_0 * P_1, num * 0.35f, -0.005f));
		list2.Add(item);
		for (int j = 0; j < 4; j++)
		{
			int num7 = (j + 1) & 3;
			list3.Add(j);
			list3.Add(4 + j);
			list3.Add(num7);
			list3.Add(num7);
			list3.Add(4 + j);
			list3.Add(4 + num7);
			list3.Add(4 + j);
			list3.Add(count);
			list3.Add(4 + num7);
		}
		list3.Add(0);
		list3.Add(2);
		list3.Add(1);
		list3.Add(0);
		list3.Add(3);
		list3.Add(2);
		return M1334(list, list2, list3);
	}

	private static Mesh M1356(Vector3[] P_0, float[] P_1, Color P_2, Color P_3)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		Vector3 val = P_0[P_0.Length - 1] - P_0[P_0.Length - 2];
		Vector3 normalized = val.normalized;
		Vector3 val2 = P_0[P_0.Length - 1] + normalized * (P_1[P_1.Length - 1] * 0.6f);
		M1338(list, list2, list3, P_0, P_1, val2, P_2, P_3);
		return M1334(list, list2, list3);
	}

	private static Mesh M1357(Vector3[] P_0, float[] P_1, Vector3 P_2, Color P_3, Color P_4)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		M1338(list, list2, list3, P_0, P_1, P_2, P_3, P_4);
		return M1334(list, list2, list3);
	}

	private static Mesh M1358(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Color P_4, Color P_5)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>(26);
		List<Color> list2 = new List<Color>(26);
		List<int> list3 = new List<int>(144);
		for (int i = 0; i <= 12; i++)
		{
			float num = (float)i / 12f;
			Vector3 item = Vector3.Lerp(P_0, P_1, num) + new Vector3(0f, Mathf.Sin(num * (float)Math.PI) * 0.04f, 0f);
			float num2 = Mathf.Abs(Mathf.Sin(num * (float)Math.PI * 3f)) * 0.095f;
			Vector3 item2 = Vector3.Lerp(P_2, P_3, num) + new Vector3(0f, num2, -0.015f * Mathf.Sin(num * (float)Math.PI));
			list.Add(item);
			list2.Add(P_4);
			list.Add(item2);
			list2.Add(P_5);
		}
		for (int j = 0; j < 12; j++)
		{
			int num3 = j * 2;
			list3.Add(num3);
			list3.Add(num3 + 2);
			list3.Add(num3 + 1);
			list3.Add(num3 + 1);
			list3.Add(num3 + 2);
			list3.Add(num3 + 3);
			list3.Add(num3);
			list3.Add(num3 + 1);
			list3.Add(num3 + 2);
			list3.Add(num3 + 1);
			list3.Add(num3 + 3);
			list3.Add(num3 + 2);
		}
		return M1334(list, list2, list3);
	}

	private void M1359(T0112 P_0, Player P_1, float P_2, bool P_3)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		if (P_0 != null && !((Object)(object)P_1 == (Object)null))
		{
			float num;
			if (!((Object)(object)P_1.movement != (Object)null) || !((Object)(object)P_1.movement.controller != (Object)null))
			{
				num = 0f;
			}
			else
			{
				Vector3 val = Vector3.ProjectOnPlane(P_1.movement.controller.velocity, Vector3.up);
				num = val.magnitude;
			}
			float num2 = num;
			bool num3 = (Object)(object)P_1.movement != (Object)null && !P_1.movement.isGrounded;
			bool flag = ((Object)(object)P_1.stance != (Object)null && (int)P_1.stance.stance == 2) || num2 > 5.6f;
			bool flag2 = num2 > 0.6f || ((Object)(object)P_1.movement != (Object)null && P_1.movement.isMoving);
			float num5;
			float num6;
			float num4;
			if (num3)
			{
				num4 = 5.4f;
				num5 = 1.25f;
				num6 = 36f;
			}
			else if (flag)
			{
				num4 = 4f;
				num5 = 1.05f;
				num6 = 46f;
			}
			else if (flag2)
			{
				num4 = 2.9f;
				num5 = 0.92f;
				num6 = 39f;
			}
			else
			{
				num4 = 2f;
				num5 = 0.72f;
				num6 = 35f;
			}
			float num7 = (P_3 ? Mathf.Clamp(F0950.WingsFlapSpeed, 0.25f, 2.5f) : 1f);
			num4 *= num7;
			float num8 = (P_0.F1092 ? (1f - Mathf.Exp((0f - P_2) * 8f)) : 1f);
			P_0.F1092 = true;
			P_0.F1089 = Mathf.Lerp(P_0.F1089, num4, num8);
			P_0.F1090 = Mathf.Lerp(P_0.F1090, num5, num8);
			P_0.F1091 = Mathf.Lerp(P_0.F1091, num6, num8);
			P_0.F1088 = Mathf.Repeat(P_0.F1088 + P_2 * P_0.F1089, (float)Math.PI * 200f);
		}
	}

	private void M1360(T0112 P_0, Player P_1, bool P_2)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || (Object)(object)P_0.F1073 == (Object)null || (Object)(object)P_1 == (Object)null || (Object)(object)((Component)P_1).transform == (Object)null)
		{
			return;
		}
		T0113 t = M1281(P_1);
		Vector3 val = ((Component)P_1).transform.up;
		Vector3 val2;
		if (!(val.sqrMagnitude > 0.0001f))
		{
			val2 = Vector3.up;
		}
		else
		{
			val = ((Component)P_1).transform.up;
			val2 = val.normalized;
		}
		Vector3 val3 = val2;
		val = ((Component)P_1).transform.right;
		Vector3 val4;
		if (!(val.sqrMagnitude > 0.0001f))
		{
			val4 = Vector3.right;
		}
		else
		{
			val = ((Component)P_1).transform.right;
			val4 = val.normalized;
		}
		Vector3 val6;
		Vector3 val7;
		if (t != null && (Object)(object)t.F1093 != (Object)null && (Object)(object)t.F1094 != (Object)null)
		{
			Vector3 val5 = t.F1094.position - t.F1093.position;
			val6 = ((val5.sqrMagnitude > 0.0004f) ? val5.normalized : val3);
			val7 = Vector3.Lerp(t.F1093.position, t.F1094.position, 0.54f);
		}
		else if (t != null && (Object)(object)t.F1093 != (Object)null)
		{
			val6 = val3;
			val7 = t.F1093.position + val6 * 0.23f;
		}
		else
		{
			val6 = val3;
			val7 = ((Component)P_1).transform.position + val6 * 1.22f;
		}
		Vector3 val8 = Vector3.ProjectOnPlane(val4, val6);
		if (val8.sqrMagnitude < 0.0001f)
		{
			val8 = Vector3.Cross(val6, ((Component)P_1).transform.forward);
		}
		if (val8.sqrMagnitude < 0.0001f)
		{
			val8 = Vector3.right;
		}
		val8.Normalize();
		val = Vector3.Cross(val8, val6);
		Vector3 normalized = val.normalized;
		float num = t?.F1100 ?? 0.2f;
		bool flag = (Object)(object)P_1.clothing != (Object)null && P_1.clothing.vest != 0;
		Transform val9 = (((Object)(object)P_1.clothing != (Object)null && (Object)(object)P_1.clothing.thirdClothes != (Object)null) ? P_1.clothing.thirdClothes.backpackModel : null);
		bool flag2 = (Object)(object)val9 != (Object)null && ((Component)val9).gameObject.activeInHierarchy && P_1.clothing.backpack != 0;
		float num2 = num + 0.015f + (flag ? 0.025f : 0f) + (flag2 ? 0.065f : 0f) + (P_2 ? F0950.WingsBackOffset : 0f);
		float num3 = (P_2 ? F0950.WingsHeightOffset : 0f);
		float num4 = (P_2 ? Mathf.Clamp(F0950.WingsScale, 0.4f, 2.2f) : 1f);
		P_0.F1073.transform.position = val7 - normalized * num2 + val6 * num3;
		P_0.F1073.transform.rotation = Quaternion.LookRotation(normalized, val6);
		P_0.F1073.transform.localScale = Vector3.one * num4;
		float num5 = Mathf.Sin(P_0.F1088);
		float num6 = Mathf.Cos(P_0.F1088);
		float num7 = Mathf.Clamp(P_0.F1091 + num5 * 8.5f * P_0.F1090, 26f, 58f);
		float num8 = num6 * 9.5f * P_0.F1090;
		float num9 = num5 * 7.5f * P_0.F1090;
		if ((Object)(object)P_0.F1074 != (Object)null)
		{
			P_0.F1074.localRotation = Quaternion.Euler(num9, 0f - num7, 0f - num8);
		}
		if ((Object)(object)P_0.F1075 != (Object)null)
		{
			P_0.F1075.localRotation = Quaternion.Euler(num9, num7, num8);
		}
		float num10 = P_0.F1088 - 0.52f;
		float num11 = Mathf.Clamp(10f + Mathf.Sin(num10) * 7.5f * P_0.F1090, 4f, 26f);
		float num12 = Mathf.Cos(num10) * 11.5f * P_0.F1090;
		float num13 = Mathf.Sin(num10) * 5.5f * P_0.F1090;
		if ((Object)(object)P_0.F1076 != (Object)null)
		{
			P_0.F1076.localRotation = Quaternion.Euler(num13, 0f - num11, 0f - num12);
		}
		if ((Object)(object)P_0.F1077 != (Object)null)
		{
			P_0.F1077.localRotation = Quaternion.Euler(num13, num11, num12);
		}
		if ((Object)(object)P_0.F1078 != (Object)null || (Object)(object)P_0.F1079 != (Object)null)
		{
			float num14 = P_0.F1088 + 0.68f;
			float num15 = Mathf.Clamp(P_0.F1091 + 3f + Mathf.Sin(num14) * 7.5f * P_0.F1090, 28f, 60f);
			float num16 = 24f + Mathf.Cos(num14) * 8.5f * P_0.F1090;
			if ((Object)(object)P_0.F1078 != (Object)null)
			{
				P_0.F1078.localRotation = Quaternion.Euler(0f, 0f - num15, 0f - num16);
			}
			if ((Object)(object)P_0.F1079 != (Object)null)
			{
				P_0.F1079.localRotation = Quaternion.Euler(0f, num15, num16);
			}
		}
		if ((Object)(object)P_0.F1080 != (Object)null || (Object)(object)P_0.F1081 != (Object)null)
		{
			float num17 = P_0.F1088 - 0.68f;
			if (P_0.F1087 == 4)
			{
				float num18 = Mathf.Clamp(16f + Mathf.Sin(num17) * 7.5f * P_0.F1090, 8f, 30f);
				float num19 = Mathf.Clamp(30f + Mathf.Cos(num17) * 5f * P_0.F1090, 24f, 44f);
				float num20 = Mathf.Sin(num17 * 0.8f) * 5.5f * P_0.F1090;
				if ((Object)(object)P_0.F1080 != (Object)null)
				{
					P_0.F1080.localRotation = Quaternion.Euler(num18, 0f - num19, 0f - num20);
				}
				if ((Object)(object)P_0.F1081 != (Object)null)
				{
					P_0.F1081.localRotation = Quaternion.Euler(num18, num19, num20);
				}
			}
			else
			{
				float num21 = Mathf.Clamp(P_0.F1091 + 5f + Mathf.Sin(num17) * 7f * P_0.F1090, 28f, 62f);
				float num22 = -26f + Mathf.Cos(num17) * 8f * P_0.F1090;
				if ((Object)(object)P_0.F1080 != (Object)null)
				{
					P_0.F1080.localRotation = Quaternion.Euler(0f, 0f - num21, 0f - num22);
				}
				if ((Object)(object)P_0.F1081 != (Object)null)
				{
					P_0.F1081.localRotation = Quaternion.Euler(0f, num21, num22);
				}
			}
		}
		if (P_0.F1082 != null && P_0.F1084 != null)
		{
			for (int i = 0; i < P_0.F1082.Length; i++)
			{
				Transform val10 = P_0.F1082[i];
				if (!((Object)(object)val10 == (Object)null))
				{
					float num23 = P_0.F1088 - (float)i * 0.21f;
					float num24 = Mathf.Cos(num23) * (4f + (float)i * 1.15f) * P_0.F1090;
					float num25 = Mathf.Max(0f, Mathf.Sin(num23)) * (3.5f + (float)i * 1f) * P_0.F1090;
					float num26 = Mathf.Sin(num23) * 3.5f * P_0.F1090;
					Vector3 val11 = P_0.F1084[i];
					val10.localRotation = Quaternion.Euler(val11.x + num26, val11.y - num25, val11.z - num24);
				}
			}
		}
		if (P_0.F1083 == null || P_0.F1085 == null)
		{
			return;
		}
		for (int j = 0; j < P_0.F1083.Length; j++)
		{
			Transform val12 = P_0.F1083[j];
			if (!((Object)(object)val12 == (Object)null))
			{
				float num27 = P_0.F1088 - (float)j * 0.21f;
				float num28 = Mathf.Cos(num27) * (4f + (float)j * 1.15f) * P_0.F1090;
				float num29 = Mathf.Max(0f, Mathf.Sin(num27)) * (3.5f + (float)j * 1f) * P_0.F1090;
				float num30 = Mathf.Sin(num27) * 3.5f * P_0.F1090;
				Vector3 val13 = P_0.F1085[j];
				val12.localRotation = Quaternion.Euler(val13.x + num30, val13.y + num29, val13.z + num28);
			}
		}
	}

	private static void M1361(T0112 P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		for (int i = 0; i < P_0.F1086.Count; i++)
		{
			if ((Object)(object)P_0.F1086[i] != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F1086[i]);
			}
		}
		P_0.F1086.Clear();
		if ((Object)(object)P_0.F1073 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F1073);
			P_0.F1073 = null;
		}
	}

	private void M1362()
	{
		foreach (KeyValuePair<int, T0112> item in F1027)
		{
			M1361(item.Value);
		}
		F1027.Clear();
	}

	private void M1363()
	{
		if (F1026 != null)
		{
			M1361(F1026);
			F1026 = null;
		}
		M1362();
		if ((Object)(object)F1030 != (Object)null)
		{
			Object.Destroy((Object)(object)F1030);
			F1030 = null;
		}
		if ((Object)(object)F1031 != (Object)null)
		{
			Object.Destroy((Object)(object)F1031);
			F1031 = null;
		}
		if ((Object)(object)F1032 != (Object)null)
		{
			Object.Destroy((Object)(object)F1032);
			F1032 = null;
		}
		if ((Object)(object)F1033 != (Object)null)
		{
			Object.Destroy((Object)(object)F1033);
			F1033 = null;
		}
		F1034 = -1;
	}

	private Color GetTrailColor(float P_0)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (F0950.GhostTrailColorIdx == 0)
		{
			return RainbowColor(P_0, 0.32f, 0.5f);
		}
		return UiTheme.M0468(F0950.GhostTrailColorIdx);
	}

	private void UpdateGhostTrail(Player P_0, float P_1)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		FadeGhostTrail(P_1);
		if (!F0950.GhostTrail)
		{
			return;
		}
		F1040 -= P_1;
		float f = Mathf.Clamp(F0950.GhostTrailInterval, 0.04f, 0.6f);
		if (!(F1040 <= 0f))
		{
			return;
		}
		F1040 = f;
		if (!((Object)(object)P_0.movement == (Object)null) && !P_0.movement.isMoving)
		{
			if (!((Object)(object)P_0.movement.controller != (Object)null))
			{
				return;
			}
			Vector3 velocity = P_0.movement.controller.velocity;
			if (!(velocity.sqrMagnitude > 0.1f))
			{
				return;
			}
		}
		UpdateGhostTrailTransform(P_0);
	}

	private void UpdateGhostTrailTransform(Player P_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		if (!F0950.PhotoStudioMode && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0)
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = ((Component)P_0).GetComponentsInChildren<SkinnedMeshRenderer>(false);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Color trailColor = GetTrailColor(F1041);
		float f = Mathf.Clamp(F0950.GhostTrailLifetime, 0.15f, 2.5f);
		F1043.Clear();
		int num = 0;
		foreach (SkinnedMeshRenderer val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)null || !((Renderer)val).enabled || !((Component)val).gameObject.activeInHierarchy || (Object)(object)val.sharedMesh == (Object)null || ((Object)((Component)val).gameObject).name == "__thojyy_chams_fx")
			{
				continue;
			}
			Mesh val2;
			if (num < F1042.Count && (Object)(object)F1042[num] != (Object)null)
			{
				val2 = F1042[num];
				val2.Clear();
			}
			else
			{
				val2 = new Mesh
				{
					hideFlags = (HideFlags)61
				};
				if (num < F1042.Count)
				{
					F1042[num] = val2;
				}
				else
				{
					F1042.Add(val2);
				}
			}
			num++;
			val.BakeMesh(val2);
			List<CombineInstance> f2 = F1043;
			CombineInstance item = default;
			item.mesh = val2;
			item.transform = Matrix4x4.TRS(((Component)val).transform.position, ((Component)val).transform.rotation, Vector3.one);
			f2.Add(item);
		}
		if (F1043.Count == 0)
		{
			return;
		}
		Mesh val3 = null;
		while (F1044.Count > 0 && (Object)(object)val3 == (Object)null)
		{
			val3 = F1044.Pop();
		}
		if ((Object)(object)val3 == (Object)null)
		{
			val3 = new Mesh
			{
				hideFlags = (HideFlags)61
			};
		}
		else
		{
			val3.Clear();
		}
		val3.CombineMeshes(F1043.ToArray(), true, true);
		if (F1037.Count >= 22)
		{
			if ((Object)(object)F1037[0].F1103 != (Object)null)
			{
				F1044.Push(F1037[0].F1103);
			}
			F1037.RemoveAt(0);
		}
		F1037.Add(new T0114
		{
			F1103 = val3,
			F1104 = Matrix4x4.identity,
			F1105 = 0f,
			F1106 = f,
			F1107 = trailColor,
			F1108 = effectLayer
		});
	}

	private void FadeGhostTrail(float P_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (F1037.Count == 0)
		{
			return;
		}
		if ((Object)(object)F1038 == (Object)null)
		{
			F1038 = FxTextureLibrary.CreateAdditiveMaterial(Texture2D.whiteTexture, Color.white, 3120);
		}
		if (F1039 == null)
		{
			F1039 = new MaterialPropertyBlock();
		}
		Player localPlayer = Player.LocalPlayer;
		bool flag = !F0950.PhotoStudioMode && (Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null && (int)localPlayer.look.perspective == 0;
		for (int num = F1037.Count - 1; num >= 0; num--)
		{
			T0114 t = F1037[num];
			t.F1105 += P_0;
			if (t.F1105 >= t.F1106 || (Object)(object)t.F1103 == (Object)null)
			{
				if ((Object)(object)t.F1103 != (Object)null)
				{
					F1044.Push(t.F1103);
				}
				F1037.RemoveAt(num);
			}
			else if (!flag)
			{
				float num2 = Mathf.Clamp01(t.F1105 / t.F1106);
				float num3 = (1f - FxTextureLibrary.EaseOutCubic(num2)) * 0.34f;
				Color val = new Color(t.F1107.r, t.F1107.g, t.F1107.b, num3);
				M1278(F1039, val, F1038);
				Graphics.DrawMesh(t.F1103, t.F1104, F1038, t.F1108, (Camera)null, 0, F1039);
			}
		}
	}

	private void DisposeGhostTrail()
	{
		for (int i = 0; i < F1037.Count; i++)
		{
			if (F1037[i] != null && (Object)(object)F1037[i].F1103 != (Object)null)
			{
				Object.Destroy((Object)(object)F1037[i].F1103);
			}
		}
		F1037.Clear();
		while (F1044.Count > 0)
		{
			Mesh val = F1044.Pop();
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
		for (int j = 0; j < F1042.Count; j++)
		{
			if ((Object)(object)F1042[j] != (Object)null)
			{
				Object.Destroy((Object)(object)F1042[j]);
			}
		}
		F1042.Clear();
		if ((Object)(object)F1038 != (Object)null)
		{
			Object.Destroy((Object)(object)F1038);
			F1038 = null;
		}
	}

	private static void SetLayerRecursive(GameObject P_0, int P_1)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.layer = P_1;
			Transform transform = P_0.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				SetLayerRecursive(((Component)transform.GetChild(i)).gameObject, P_1);
			}
		}
	}

	static CharacterCosmetics()
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
	}
}
