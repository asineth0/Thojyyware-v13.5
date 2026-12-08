using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SDG.Framework.Devkit;
using SDG.Framework.Foliage;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public class WorldVisuals
{
	private sealed class T0221
	{
		public GameObject F2602;

		public Transform F2603;

		public Transform F2604;

		public Transform F2605;

		public Light F2606;

		public ParticleSystem F2607;

		public ParticleSystem F2608;

		public Material F2609;

		public Material F2610;

		public readonly List<Material> F2611 = new List<Material>(8);

		public Vector3 F2612;

		public Vector3 F2613;

		public float F2614;

		public float F2615;

		public float F2616;
	}

	private sealed class T0222
	{
		public GameObject F2617;

		public Transform F2618;

		public Transform F2619;

		public Transform F2620;

		public Material F2621;

		public Material F2622;

		public Material F2623;

		public Material F2624;

		public Material F2625;

		public Light F2626;

		public readonly List<Material> F2627 = new List<Material>(10);

		public float F2628;

		public float F2629;

		public float F2630;
	}

	private sealed class T0223
	{
		public Transform F2631;

		public Material F2632;

		public Color F2633;

		public float F2634;

		public float F2635;

		public float F2636;

		public float F2637;
	}

	private struct T0224
	{
		public Material Mat;

		public bool HadColor;

		public Color OrigColor;

		public bool HadEmission;

		public Color OrigEmission;

		public bool EmissionKwWasOn;

		public bool HadGloss;

		public float OrigGloss;
	}

	private sealed class T0225
	{
		public GameObject F2638;

		public Light F2639;

		public LineRenderer F2640;

		public LineRenderer F2641;

		public readonly List<LineRenderer> F2642 = new List<LineRenderer>(4);

		public Transform F2643;

		public Transform F2644;

		public Transform F2645;

		public Material F2646;

		public Material F2647;

		public Material F2648;

		public readonly List<Material> F2649 = new List<Material>(8);

		public Vector3 F2650;

		public float F2651;

		public float F2652;

		public float F2653;
	}

	private sealed class T0226
	{
		public bool F2654;

		public int F2655;

		public Bounds F2656;

		public readonly Vector3[][] F2657 = new Vector3[3][];
	}

	private sealed class T0227
	{
		public GameObject F2658;

		public ParticleSystem F2659;

		public ParticleSystem F2660;

		public LineRenderer[] F2661;

		public ResourceSpawnpoint F2662;

		public MeshRenderer F2663;

		public T0226 F2664;

		public Vector3 F2665;

		public float F2666 = 9f;

		public float F2667 = 3.2f;

		public float F2668;

		public bool F2669;
	}

	private readonly CheatConfig config;

	private int F2467 = -1;

	private Texture2D F2468;

	private Mesh F2469;

	private Mesh F2470;

	private readonly List<T0221> meteors = new List<T0221>(8);

	private readonly List<T0222> F2472 = new List<T0222>(12);

	private float F2473;

	private AudioClip F2474;

	private readonly List<string> panoramaNames = new List<string>(16);

	private readonly Dictionary<string, Texture2D> F2476 = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private bool F2477;

	private Material F2478;

	private Material F2479;

	private GameObject F2480;

	private CommandBuffer F2481;

	private Camera F2482;

	private bool F2483;

	private Material F2484;

	private bool F2485;

	private string F2486;

	private GameObject F2487;

	private int F2488 = -1;

	private Material F2489;

	private Material F2490;

	private Material F2491;

	private Transform F2492;

	private readonly List<T0223> F2493 = new List<T0223>(8);

	private readonly List<Material> F2494 = new List<Material>(8);

	private readonly Dictionary<int, T0224> F2495 = new Dictionary<int, T0224>(128);

	private readonly Dictionary<int, T0224> F2496 = new Dictionary<int, T0224>(128);

	private readonly Dictionary<int, T0224> F2497 = new Dictionary<int, T0224>(64);

	private readonly List<Renderer> F2498 = new List<Renderer>(32);

	private int F2499;

	private bool F2500;

	private bool F2501;

	private float F2502 = -1f;

	private bool F2503;

	private bool F2504;

	private float F2505 = -1f;

	private float F2506 = -1f;

	private object F2507;

	private object F2508;

	private static readonly object F2509 = true;

	private int F2510 = -1;

	private float F2511 = -1f;

	private float F2512 = -1f;

	private const int F2513 = 470908928;

	private string F2514 = "";

	private MeshRenderer[] F2515;

	private Light[] F2516;

	private Mesh F2517;

	private GameObject F2518;

	private ParticleSystem F2519;

	private ParticleSystemRenderer F2520;

	private Material F2521;

	private GameObject F2522;

	private ParticleSystem F2523;

	private ParticleSystemRenderer F2524;

	private Material F2525;

	private Mesh F2526;

	private float F2527;

	private int F2528 = -1;

	private bool F2529;

	private float F2530;

	private Vector4 F2531;

	private bool F2532;

	private bool F2533;

	private PropertyInfo F2534;

	private FieldInfo F2535;

	private PropertyInfo F2536;

	private PropertyInfo F2537;

	private float F2538;

	private readonly Dictionary<int, bool> F2539 = new Dictionary<int, bool>(256);

	private readonly Dictionary<int, T0224> F2540 = new Dictionary<int, T0224>(128);

	private bool F2541;

	private bool F2542;

	private Color F2543;

	private FieldInfo F2544;

	private FieldInfo F2545;

	private FieldInfo F2546;

	private FieldInfo F2547;

	private bool F2548;

	private bool F2549;

	private float F2550;

	private float F2551;

	private bool F2552;

	private bool F2553;

	private bool F2554;

	private FogMode F2555;

	private Color F2556;

	private float F2557;

	private AmbientMode F2558;

	private Color F2559;

	private GameObject F2560;

	private AudioSource F2561;

	private AudioClip F2562;

	private float F2563;

	private readonly List<T0225> F2564 = new List<T0225>(8);

	private float F2565;

	private AudioClip F2566;

	private AudioSource F2567;

	private GameObject F2568;

	private Material F2569;

	private readonly Dictionary<int, Vector3> F2570 = new Dictionary<int, Vector3>(512);

	private bool F2571;

	private float F2572 = 1f;

	private float F2573;

	private float F2574;

	private readonly Dictionary<int, KeyValuePair<Collider, bool>> F2575 = new Dictionary<int, KeyValuePair<Collider, bool>>(128);

	private ushort[] F2576;

	private bool F2577;

	private const int F2578 = 14;

	private readonly List<T0227> F2579 = new List<T0227>(14);

	private readonly Dictionary<int, T0224> F2580 = new Dictionary<int, T0224>(128);

	private readonly Dictionary<int, T0226> F2581 = new Dictionary<int, T0226>(48);

	private readonly ResourceSpawnpoint[] F2582 = new ResourceSpawnpoint[14];

	private readonly float[] F2583 = new float[14];

	private readonly Vector3[] F2584 = new Vector3[7];

	private Material F2585;

	private Material F2586;

	private Material F2587;

	private AnimationCurve F2588;

	private AnimationCurve F2589;

	private Gradient F2590;

	private int F2591 = -1;

	private int F2592 = -1;

	private bool F2593;

	private float F2594;

	public string F2595 = "";

	private bool F2596;

	private Vector3 F2597;

	private Quaternion F2598 = Quaternion.identity;

	private EPlayerPerspective F2599;

	private bool F2600;

	private static readonly string[] F2601 = new string[5] { "TINY_BORDER", "SMALL_BORDER", "MEDIUM_BORDER", "LARGE_BORDER", "INSANE_BORDER" };

	public IReadOnlyList<string> AvailablePanoramas => panoramaNames;

	public WorldVisuals(CheatConfig P_0)
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
	}

	public void Update(bool P_0)
	{
		F2467 = Time.frameCount;
		if (!WorldState.InWorld)
		{
			Dispose();
			return;
		}
		string text = ((Level.info != null) ? Level.info.name : "") + "_" + Level.isLoaded;
		if (!string.Equals(F2514, text, StringComparison.Ordinal))
		{
			M2574(F2495, true, false, false);
			M2574(F2580, true, false, false);
			M2574(F2496, false, true, false);
			M2574(F2497, false, false, true);
			F2514 = text;
			F2515 = null;
			F2516 = null;
			F2499 = 0;
			F2593 = false;
			F2592 = -1;
			F2594 = 0f;
			F2581.Clear();
			F2500 = false;
			F2501 = false;
			F2502 = -1f;
			F2503 = false;
			F2504 = false;
			F2505 = -1f;
			F2549 = false;
			F2541 = false;
			F2542 = false;
			F2539.Clear();
			M2574(F2540, false, true, false);
			F2571 = false;
			F2572 = 1f;
			F2570.Clear();
			F2577 = false;
			F2575.Clear();
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float deltaTime = Time.deltaTime;
		bool is3dFxAllowed = config.Is3dFxAllowed;
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		UpdateMeteors(is3dFxAllowed, realtimeSinceStartup, deltaTime);
		M2506(realtimeSinceStartup);
		ApplyCustomPrecipitation(is3dFxAllowed);
		UpdateLightning(is3dFxAllowed, realtimeSinceStartup);
		ApplyTimelapse(is3dFxAllowed & inSingleplayerWorld, deltaTime);
		ApplyRemoveMapBorders(is3dFxAllowed & inSingleplayerWorld);
		ApplySeasonPreset(is3dFxAllowed);
		ApplyTreeFx(is3dFxAllowed, realtimeSinceStartup);
		M2580(is3dFxAllowed & inSingleplayerWorld);
		ApplyCyberpunkNeon(is3dFxAllowed);
	}

	public void LateUpdate(bool P_0)
	{
		if (!WorldState.InWorld)
		{
			Dispose();
			return;
		}
		if (Time.frameCount != F2467)
		{
			Update(P_0);
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = config.Is3dFxAllowed && Level.isLoaded;
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		M2514(flag);
		ApplyCelestialOverride(flag, realtimeSinceStartup);
		ApplyWind(flag, realtimeSinceStartup);
		M2562(flag, realtimeSinceStartup);
		ApplyWetRoads(flag);
		ApplyMapBlackout(flag);
		M2585(flag & inSingleplayerWorld, P_0, Time.unscaledDeltaTime);
		M2493();
	}

	private void M2493()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		Quaternion rotation = ((Component)instance).transform.rotation;
		for (int i = 0; i < meteors.Count; i++)
		{
			T0221 t = meteors[i];
			if (!((Object)(object)t.F2602 == (Object)null))
			{
				if ((Object)(object)t.F2603 != (Object)null)
				{
					t.F2603.rotation = rotation;
				}
				if ((Object)(object)t.F2604 != (Object)null)
				{
					t.F2604.rotation = rotation * Quaternion.Euler(0f, 0f, (Time.realtimeSinceStartup * 140f + t.F2616) % 360f);
				}
			}
		}
		for (int j = 0; j < F2472.Count; j++)
		{
			T0222 t2 = F2472[j];
			if ((Object)(object)t2.F2617 != (Object)null && (Object)(object)t2.F2620 != (Object)null)
			{
				t2.F2620.rotation = rotation;
			}
		}
		for (int k = 0; k < F2493.Count; k++)
		{
			T0223 t3 = F2493[k];
			if (!((Object)(object)t3.F2631 == (Object)null))
			{
				float num = ((t3.F2635 != 0f) ? Mathf.Repeat(Time.realtimeSinceStartup * t3.F2635, 360f) : 0f);
				t3.F2631.rotation = rotation * Quaternion.Euler(0f, 0f, num);
			}
		}
	}

	private Texture2D M2494()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2468 != (Object)null)
		{
			return F2468;
		}
		F2468 = new Texture2D(4, 32, (TextureFormat)4, false)
		{
			name = "__thojyy_beam_tex",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[128];
		for (int i = 0; i < 32; i++)
		{
			float num = (float)i / 31f * 2f - 1f;
			float num2 = Mathf.Exp((0f - num) * num * 5.2f);
			float num3 = Mathf.Clamp01(1f - Mathf.Abs(num));
			byte b = (byte)Mathf.RoundToInt(Mathf.Clamp01(num2 * 0.85f + num3 * num3 * 0.35f) * 255f);
			for (int j = 0; j < 4; j++)
			{
				array[i * 4 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, b);
			}
		}
		F2468.SetPixels32(array);
		F2468.Apply(false, true);
		return F2468;
	}

	private static void M2495(GameObject P_0, int P_1)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.layer = P_1;
			Transform transform = P_0.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				M2495(((Component)transform.GetChild(i)).gameObject, P_1);
			}
		}
	}

	private static void M2496(Renderer P_0, Material P_1)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.sharedMaterial = P_1;
			P_0.shadowCastingMode = (ShadowCastingMode)0;
			P_0.receiveShadows = false;
			P_0.lightProbeUsage = (LightProbeUsage)0;
			P_0.reflectionProbeUsage = (ReflectionProbeUsage)0;
		}
	}

	private static void M2497(Vector3 P_0, out Vector3 P_1, out Vector3 P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		Vector3 normal;
		RaycastHit val3 = default;
		if (Physics.Raycast(P_0 + Vector3.up * 8f, Vector3.down, out val, 24f, 1572864, (QueryTriggerInteraction)1))
		{
			P_1 = val.point;
			normal = val.normal;
			Vector3 val2;
			if (!(normal.sqrMagnitude > 0.01f))
			{
				val2 = Vector3.up;
			}
			else
			{
				normal = val.normal;
				val2 = normal.normalized;
			}
			P_2 = val2;
		}
		else if (Physics.Raycast(P_0 + Vector3.up * 8f, Vector3.down, out val3, 24f, -2145812480, (QueryTriggerInteraction)1))
		{
			P_1 = val3.point;
			normal = val3.normal;
			Vector3 val4;
			if (!(normal.sqrMagnitude > 0.01f))
			{
				val4 = Vector3.up;
			}
			else
			{
				normal = val3.normal;
				val4 = normal.normalized;
			}
			P_2 = val4;
		}
		else
		{
			P_1 = P_0;
			P_2 = Vector3.up;
		}
	}

	private static Quaternion M2498(Vector3 P_0, float P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((P_0.sqrMagnitude > 0.001f) ? P_0.normalized : Vector3.up);
		Vector3 val2 = Vector3.Cross(val, Vector3.right);
		if (val2.sqrMagnitude < 0.001f)
		{
			val2 = Vector3.Cross(val, Vector3.forward);
		}
		return Quaternion.LookRotation(-val, val2.normalized) * Quaternion.AngleAxis(P_1, Vector3.forward);
	}

	private static float M2499(Vector3 P_0, float P_1)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return 0.7f;
		}
		float num = Vector3.Distance(((Component)instance).transform.position, P_0);
		float num2 = Mathf.Clamp01(1f - num / Mathf.Max(10f, P_1));
		return num2 * num2;
	}

	private static void M2500(List<Material> P_0)
	{
		for (int i = 0; i < P_0.Count; i++)
		{
			if ((Object)(object)P_0[i] != (Object)null)
			{
				Object.Destroy((Object)(object)P_0[i]);
			}
		}
		P_0.Clear();
	}

	public void M2501()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			RaycastHit val2 = default;
			Vector3 val = (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, out val2, 520f, 1671168, (QueryTriggerInteraction)1) ? val2.point : (((Component)instance).transform.position + ((Component)instance).transform.forward * 75f));
			M2503(val);
			F2595 = $"Meteor launched toward ({val.x:0}, {val.z:0})";
		}
	}

	public void SpawnMeteor()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			Vector2 val = UnityEngine.Random.insideUnitCircle * 54f;
			Vector3 val2 = ((Component)localPlayer).transform.position + new Vector3(val.x, 120f, val.y);
			RaycastHit val4 = default;
			Vector3 val3 = (Vector3)(Physics.Raycast(val2, Vector3.down, out val4, 240f, 1671168, (QueryTriggerInteraction)1) ? val4.point : new Vector3(val2.x, ((Component)localPlayer).transform.position.y, val2.z));
			M2503(val3);
			F2595 = $"Meteor incoming near ({val3.x:0}, {val3.z:0})";
		}
	}

	private void M2503(Vector3 P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Expected Obj, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Expected Obj, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected Obj, but got Unknown
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Expected Obj, but got Unknown
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Expected Obj, but got Unknown
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Vector3 val = P_0 + new Vector3(UnityEngine.Random.Range(-32f, 32f), 118f, UnityEngine.Random.Range(-32f, 32f));
		Vector3 val2 = P_0 - val;
		Vector3 normalized = val2.normalized;
		T0221 t = new T0221
		{
			F2612 = normalized * 82f,
			F2613 = P_0,
			F2614 = Time.realtimeSinceStartup,
			F2615 = Time.realtimeSinceStartup + 4.5f,
			F2616 = UnityEngine.Random.Range(0f, 360f)
		};
		GameObject val3 = new GameObject("__thojyy_meteor")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val3.transform.position = val;
		t.F2602 = val3;
		Material val4 = FxTextureLibrary.CreateUnlitMaterial(new Color(1f, 0.56f, 0.14f, 1f), 3110);
		t.F2611.Add(val4);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "Core", val3.transform, Vector3.zero, Vector3.one * 1.75f, val4);
		Material val5 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(1f, 0.44f, 0.1f, 0.92f), 3160);
		Material val6 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.StarGlint, new Color(1f, 0.88f, 0.46f, 0.95f), 3170);
		t.F2611.Add(val5);
		t.F2611.Add(val6);
		GameObject val7 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "CoronaFlare", val3.transform, Vector3.zero, Vector3.one * 7.2f, val5);
		GameObject val8 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "CoronaStar", val3.transform, Vector3.zero, Vector3.one * 4.8f, val6);
		t.F2603 = val7.transform;
		t.F2604 = val8.transform;
		GameObject val9 = new GameObject("ReentryStreak")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val9.transform.SetParent(val3.transform, false);
		Transform transform = val9.transform;
		val2 = Vector3.Cross(normalized, Vector3.right);
		transform.rotation = Quaternion.LookRotation((val2.sqrMagnitude > 0.01f) ? Vector3.Cross(normalized, Vector3.right) : Vector3.forward, -normalized);
		t.F2605 = val9.transform;
		Material val10 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.MuzzleFlash, new Color(1f, 0.52f, 0.14f, 0.86f), 3155);
		t.F2611.Add(val10);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "StreakA", val9.transform, new Vector3(0f, 5.2f, 0f), new Vector3(3.4f, 11.5f, 1f), val10);
		FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "StreakB", val9.transform, new Vector3(0f, 5.2f, 0f), new Vector3(3.4f, 11.5f, 1f), val10).transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		Material val11 = FxTextureLibrary.CreateAdditiveMaterial(M2494(), Color.white, 3152);
		t.F2611.Add(val11);
		TrailRenderer val12 = val3.AddComponent<TrailRenderer>();
		val12.time = 1.05f;
		val12.startWidth = 2.6f;
		val12.endWidth = 0.08f;
		((Renderer)val12).sharedMaterial = val11;
		((Renderer)val12).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val12).receiveShadows = false;
		Gradient val13 = new Gradient();
		val13.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(new Color(1f, 0.92f, 0.65f), 0f),
			new GradientColorKey(new Color(1f, 0.45f, 0.1f), 0.42f),
			new GradientColorKey(new Color(0.75f, 0.12f, 0.04f), 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0.95f, 0f),
			new GradientAlphaKey(0.65f, 0.45f),
			new GradientAlphaKey(0f, 1f)
		});
		val12.colorGradient = val13;
		GameObject val14 = new GameObject("__thojyy_meteor_smoke")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val14.transform.SetParent(val3.transform, false);
		ParticleSystem val15 = FxTextureLibrary.AddParticleSystem(val14, t.F2609 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SmokeWisp, Color.white, 3090), (ParticleSystemSimulationSpace)1);
		MainModule main = val15.main;
		main.loop = true;
		main.startLifetime = new MinMaxCurve(1.8f, 2.8f);
		main.startSpeed = new MinMaxCurve(0.8f, 2.6f);
		main.startSize = new MinMaxCurve(2.2f, 3.8f);
		main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		main.gravityModifier = (MinMaxCurve)(-0.08f);
		EmissionModule emission = val15.emission;
		emission.rateOverTime = (MinMaxCurve)(52f);
		ColorOverLifetimeModule colorOverLifetime = val15.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val16 = new Gradient();
		val16.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(new Color(0.95f, 0.5f, 0.2f), 0f),
			new GradientColorKey(new Color(0.28f, 0.22f, 0.2f), 0.28f),
			new GradientColorKey(new Color(0.16f, 0.15f, 0.16f), 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0.55f, 0f),
			new GradientAlphaKey(0.45f, 0.35f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val16);
		SizeOverLifetimeModule sizeOverLifetime = val15.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.65f, 1f, 2.3f));
		val15.Play();
		t.F2607 = val15;
		GameObject val17 = new GameObject("__thojyy_meteor_sparks")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val17.transform.SetParent(val3.transform, false);
		ParticleSystem val18 = FxTextureLibrary.AddParticleSystem(val17, t.F2610 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, Color.white, 3165), (ParticleSystemSimulationSpace)1, 300);
		MainModule main2 = val18.main;
		main2.loop = true;
		main2.startLifetime = new MinMaxCurve(0.65f, 1.35f);
		main2.startSpeed = new MinMaxCurve(4f, 12f);
		main2.startSize = new MinMaxCurve(0.2f, 0.38f);
		main2.gravityModifier = (MinMaxCurve)(0.85f);
		EmissionModule emission2 = val18.emission;
		emission2.rateOverTime = (MinMaxCurve)(85f);
		ShapeModule shape = val18.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)0;
		shape.radius = 1.1f;
		ColorOverLifetimeModule colorOverLifetime2 = val18.colorOverLifetime;
		colorOverLifetime2.enabled = true;
		Gradient val19 = new Gradient();
		val19.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(new Color(1f, 0.92f, 0.55f), 0f),
			new GradientColorKey(new Color(1f, 0.42f, 0.08f), 0.55f),
			new GradientColorKey(new Color(0.7f, 0.1f, 0.02f), 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0.85f, 0.45f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime2.color = new MinMaxGradient(val19);
		ParticleSystemRenderer val20 = default;
		if (val17.TryGetComponent<ParticleSystemRenderer>(out val20))
		{
			val20.renderMode = (ParticleSystemRenderMode)1;
			val20.lengthScale = 2.8f;
			val20.velocityScale = 0.06f;
		}
		val18.Play();
		t.F2608 = val18;
		Light val21 = val3.AddComponent<Light>();
		val21.type = (LightType)2;
		val21.color = new Color(1f, 0.54f, 0.16f);
		val21.range = 48f;
		val21.intensity = 6.5f;
		t.F2606 = val21;
		FxTextureLibrary.StripColliders(val3);
		M2495(val3, effectLayer);
		meteors.Add(t);
	}

	private void UpdateMeteors(bool P_0, float P_1, float P_2)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 && config.MeteorShowerAuto && P_1 >= F2473)
		{
			F2473 = P_1 + Mathf.Clamp(config.MeteorInterval, 3f, 60f);
			SpawnMeteor();
		}
		Camera instance = MainCamera.instance;
		for (int num = meteors.Count - 1; num >= 0; num--)
		{
			T0221 t = meteors[num];
			if ((Object)(object)t.F2602 == (Object)null || P_1 >= t.F2615)
			{
				M2508(t);
				meteors.RemoveAt(num);
			}
			else
			{
				Transform transform = t.F2602.transform;
				transform.position += t.F2612 * P_2;
				float num2 = 0.88f + 0.18f * Mathf.Sin((P_1 - t.F2614) * 28f + t.F2616);
				if ((Object)(object)t.F2606 != (Object)null)
				{
					t.F2606.intensity = 6.5f * num2;
				}
				if ((Object)(object)t.F2603 != (Object)null)
				{
					t.F2603.localScale = Vector3.one * (7.2f * num2);
					if ((Object)(object)instance != (Object)null)
					{
						t.F2603.rotation = ((Component)instance).transform.rotation;
					}
				}
				if ((Object)(object)t.F2604 != (Object)null)
				{
					t.F2604.localScale = Vector3.one * (4.8f * (1.1f - 0.15f * Mathf.Sin(P_1 * 21f)));
					if ((Object)(object)instance != (Object)null)
					{
						t.F2604.rotation = ((Component)instance).transform.rotation * Quaternion.Euler(0f, 0f, (P_1 * 140f + t.F2616) % 360f);
					}
				}
				Vector3 val = t.F2602.transform.position - t.F2613;
				if (val.sqrMagnitude < 5.5f || t.F2602.transform.position.y <= t.F2613.y + 0.75f)
				{
					M2505(t.F2613, t.F2607, t.F2608, t.F2609, t.F2610);
					t.F2607 = null;
					t.F2608 = null;
					t.F2609 = null;
					t.F2610 = null;
					M2508(t);
					meteors.RemoveAt(num);
				}
			}
		}
	}

	private void M2505(Vector3 P_0, ParticleSystem P_1, ParticleSystem P_2, Material P_3, Material P_4)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected Obj, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected Obj, but got Unknown
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Expected Obj, but got Unknown
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Expected Obj, but got Unknown
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Expected Obj, but got Unknown
		//IL_0c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Expected Obj, but got Unknown
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int effectLayer = FxTextureLibrary.GetEffectLayer();
			M2497(P_0, out var val, out var val2);
			float num = Mathf.Clamp(config.StrikeRadius / 18f, 0.7f, 2.2f);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			GameObject val3 = new GameObject("__thojyy_meteor_crater")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val3.transform.position = val;
			T0222 t = new T0222
			{
				F2617 = val3,
				F2628 = realtimeSinceStartup,
				F2629 = realtimeSinceStartup + 14f,
				F2630 = 18f * num
			};
			if ((Object)(object)P_1 != (Object)null)
			{
				P_1.Stop(false, (ParticleSystemStopBehavior)1);
				((Component)P_1).transform.SetParent(val3.transform, true);
				if ((Object)(object)P_3 != (Object)null)
				{
					t.F2627.Add(P_3);
				}
			}
			else if ((Object)(object)P_3 != (Object)null)
			{
				Object.Destroy((Object)(object)P_3);
			}
			if ((Object)(object)P_2 != (Object)null)
			{
				P_2.Stop(false, (ParticleSystemStopBehavior)1);
				((Component)P_2).transform.SetParent(val3.transform, true);
				if ((Object)(object)P_4 != (Object)null)
				{
					t.F2627.Add(P_4);
				}
			}
			else if ((Object)(object)P_4 != (Object)null)
			{
				Object.Destroy((Object)(object)P_4);
			}
			float num2 = UnityEngine.Random.Range(0f, 360f);
			Quaternion rotation = M2498(val2, num2);
			t.F2621 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.ScorchCrater, new Color(0.06f, 0.03f, 0.02f, 0.92f), 3060);
			t.F2622 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.ScorchCrater, new Color(1f, 0.92f, 0.68f, 1f), 3070);
			t.F2627.Add(t.F2621);
			t.F2627.Add(t.F2622);
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "CraterCharred", val3.transform, val2 * 0.05f, Vector3.one * (12.5f * num), t.F2621).transform.rotation = rotation;
			FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "CraterMolten", val3.transform, val2 * 0.08f, Vector3.one * (10.2f * num), t.F2622).transform.rotation = M2498(val2, num2 + 18f);
			t.F2623 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.RingShockwave, new Color(1f, 0.82f, 0.44f, 0.96f), 3160);
			t.F2624 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.RingShockwave, new Color(1f, 0.64f, 0.34f, 0.72f), 3158);
			t.F2627.Add(t.F2623);
			t.F2627.Add(t.F2624);
			GameObject val4 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ShockRingPrimary", val3.transform, val2 * 0.14f, Vector3.one * 2f, t.F2623);
			val4.transform.rotation = rotation;
			t.F2618 = val4.transform;
			GameObject val5 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ShockRingOuter", val3.transform, val2 * 0.18f, Vector3.one * 1.5f, t.F2624);
			val5.transform.rotation = M2498(val2, num2 + 45f);
			t.F2619 = val5.transform;
			t.F2625 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(1f, 0.92f, 0.72f, 1f), 3175);
			t.F2627.Add(t.F2625);
			GameObject val6 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ImpactFlash", val3.transform, val2 * 1.6f, Vector3.one * (6f * num), t.F2625);
			t.F2620 = val6.transform;
			GameObject val7 = new GameObject("__thojyy_crater_light")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val7.transform.SetParent(val3.transform, false);
			val7.transform.localPosition = val2 * 2.4f;
			Light val8 = val7.AddComponent<Light>();
			val8.type = (LightType)2;
			val8.color = new Color(1f, 0.62f, 0.22f);
			val8.range = 64f * num;
			val8.intensity = 12f;
			t.F2626 = val8;
			GameObject val9 = new GameObject("MushroomPlume")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val9.transform.SetParent(val3.transform, false);
			Material val10 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SmokeWisp, Color.white, 3115);
			t.F2627.Add(val10);
			ParticleSystem val11 = FxTextureLibrary.AddParticleSystem(val9, val10, (ParticleSystemSimulationSpace)1, 128);
			MainModule main = val11.main;
			main.loop = false;
			main.duration = 6.5f;
			main.gravityModifier = (MinMaxCurve)(-0.14f);
			EmissionModule emission = val11.emission;
			emission.enabled = false;
			ColorOverLifetimeModule colorOverLifetime = val11.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val12 = new Gradient();
			val12.SetKeys(new GradientColorKey[4]
			{
				new GradientColorKey(new Color(1f, 0.68f, 0.24f), 0f),
				new GradientColorKey(new Color(0.85f, 0.34f, 0.12f), 0.18f),
				new GradientColorKey(new Color(0.24f, 0.2f, 0.19f), 0.48f),
				new GradientColorKey(new Color(0.14f, 0.14f, 0.15f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0.88f, 0f),
				new GradientAlphaKey(0.76f, 0.25f),
				new GradientAlphaKey(0.45f, 0.68f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new MinMaxGradient(val12);
			SizeOverLifetimeModule sizeOverLifetime = val11.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.55f, 1f, 2.4f));
			NoiseModule noise = val11.noise;
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(1.6f);
			noise.frequency = 0.45f;
			EmitParams val14;
			for (int i = 0; i < 16; i++)
			{
				Vector2 val13 = UnityEngine.Random.insideUnitCircle * (2.2f * num);
				val14 = default;
				val14.position = val + val2 * UnityEngine.Random.Range(0.6f, 3.6f) + new Vector3(val13.x, 0f, val13.y);
				val14.velocity = val2 * UnityEngine.Random.Range(4.5f, 11.5f) * num + new Vector3(val13.x, 0f, val13.y) * 0.6f;
				val14.startSize = UnityEngine.Random.Range(3.2f, 5.4f) * num;
				val14.startLifetime = UnityEngine.Random.Range(3.6f, 5.4f);
				val14.rotation = UnityEngine.Random.Range(0f, 360f);
				val14.startColor = (Color32)(Color.white);
				EmitParams val15 = val14;
				val11.Emit(val15, 1);
			}
			for (int j = 0; j < 24; j++)
			{
				float num3 = (float)j / 24f * (float)Math.PI * 2f + UnityEngine.Random.Range(-0.12f, 0.12f);
				Vector3 val16 = new Vector3(Mathf.Cos(num3), 0f, Mathf.Sin(num3));
				val14 = default;
				val14.position = val + val2 * (5.2f * num) + val16 * (2.4f * num);
				val14.velocity = val16 * UnityEngine.Random.Range(4.8f, 9.2f) * num + val2 * UnityEngine.Random.Range(6.5f, 12.5f) * num;
				val14.startSize = UnityEngine.Random.Range(4.2f, 6.8f) * num;
				val14.startLifetime = UnityEngine.Random.Range(4.2f, 6.2f);
				val14.rotation = UnityEngine.Random.Range(0f, 360f);
				val14.startColor = (Color32)(new Color(1f, 0.92f, 0.85f, 0.92f));
				EmitParams val17 = val14;
				val11.Emit(val17, 1);
			}
			val11.Play();
			GameObject val18 = new GameObject("EmberFountain")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val18.transform.SetParent(val3.transform, false);
			Material val19 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, Color.white, 3168);
			t.F2627.Add(val19);
			ParticleSystem val20 = FxTextureLibrary.AddParticleSystem(val18, val19, (ParticleSystemSimulationSpace)1, 160);
			MainModule main2 = val20.main;
			main2.loop = false;
			main2.duration = 4.2f;
			main2.gravityModifier = (MinMaxCurve)(1.65f);
			EmissionModule emission2 = val20.emission;
			emission2.enabled = false;
			ColorOverLifetimeModule colorOverLifetime2 = val20.colorOverLifetime;
			colorOverLifetime2.enabled = true;
			Gradient val21 = new Gradient();
			val21.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.96f, 0.7f), 0f),
				new GradientColorKey(new Color(1f, 0.48f, 0.1f), 0.42f),
				new GradientColorKey(new Color(0.72f, 0.12f, 0.03f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0.92f, 0.55f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime2.color = new MinMaxGradient(val21);
			ParticleSystemRenderer val22 = default;
			if (val18.TryGetComponent<ParticleSystemRenderer>(out val22))
			{
				val22.renderMode = (ParticleSystemRenderMode)1;
				val22.lengthScale = 3.2f;
				val22.velocityScale = 0.06f;
			}
			Vector3 val24;
			for (int k = 0; k < 72; k++)
			{
				Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				Vector2 val23 = insideUnitCircle.normalized * UnityEngine.Random.Range(0.18f, 1f);
				val24 = val2 * UnityEngine.Random.Range(0.75f, 1.85f) + new Vector3(val23.x, 0f, val23.y);
				Vector3 velocity = val24.normalized * UnityEngine.Random.Range(14f, 36f) * num;
				val14 = default;
				val14.position = val + val2 * 0.45f + new Vector3(val23.x, 0f, val23.y) * 1.4f;
				val14.velocity = velocity;
				val14.startSize = UnityEngine.Random.Range(0.24f, 0.52f) * num;
				val14.startLifetime = UnityEngine.Random.Range(1.4f, 3.4f);
				val14.startColor = (Color32)(Color.white);
				EmitParams val25 = val14;
				val20.Emit(val25, 1);
			}
			val20.Play();
			GameObject val26 = new GameObject("FlameJetBurst")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val26.transform.SetParent(val3.transform, false);
			Material val27 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlameJet, Color.white, 3162);
			t.F2627.Add(val27);
			ParticleSystem val28 = FxTextureLibrary.AddParticleSystem(val26, val27, (ParticleSystemSimulationSpace)1, 96);
			MainModule main3 = val28.main;
			main3.loop = false;
			main3.duration = 2.4f;
			main3.gravityModifier = (MinMaxCurve)(-0.25f);
			EmissionModule emission3 = val28.emission;
			emission3.enabled = false;
			ColorOverLifetimeModule colorOverLifetime3 = val28.colorOverLifetime;
			colorOverLifetime3.enabled = true;
			Gradient val29 = new Gradient();
			val29.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.9f, 0.52f), 0f),
				new GradientColorKey(new Color(1f, 0.4f, 0.08f), 0.35f),
				new GradientColorKey(new Color(0.65f, 0.1f, 0.02f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0.95f, 0f),
				new GradientAlphaKey(0.75f, 0.35f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime3.color = new MinMaxGradient(val29);
			SizeOverLifetimeModule sizeOverLifetime2 = val28.sizeOverLifetime;
			sizeOverLifetime2.enabled = true;
			sizeOverLifetime2.size = new MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 2.2f));
			for (int l = 0; l < 44; l++)
			{
				Vector2 insideUnitCircle2 = UnityEngine.Random.insideUnitCircle;
				val24 = val2 * UnityEngine.Random.Range(0.9f, 2f) + new Vector3(insideUnitCircle2.x, 0f, insideUnitCircle2.y) * 0.85f;
				Vector3 velocity2 = val24.normalized * UnityEngine.Random.Range(8f, 22f) * num;
				val14 = default;
				val14.position = val + val2 * 0.6f + new Vector3(insideUnitCircle2.x, 0f, insideUnitCircle2.y) * 1.8f;
				val14.velocity = velocity2;
				val14.startSize = UnityEngine.Random.Range(2.2f, 4.4f) * num;
				val14.startLifetime = UnityEngine.Random.Range(0.9f, 1.9f);
				val14.rotation = UnityEngine.Random.Range(0f, 360f);
				val14.startColor = (Color32)(Color.white);
				EmitParams val30 = val14;
				val28.Emit(val30, 1);
			}
			val28.Play();
			float num4 = 0.88f * M2499(val, 300f);
			if (num4 > 0.01f)
			{
				AudioSource val31 = val3.AddComponent<AudioSource>();
				val31.spatialBlend = 0.25f;
				val31.playOnAwake = false;
				val31.rolloffMode = (AudioRolloffMode)1;
				val31.maxDistance = 320f;
				val31.PlayOneShot(M2507(), num4);
			}
			FxTextureLibrary.StripColliders(val3);
			M2495(val3, effectLayer);
			F2472.Add(t);
		}
		catch
		{
		}
	}

	private void M2506(float P_0)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		for (int num = F2472.Count - 1; num >= 0; num--)
		{
			T0222 t = F2472[num];
			if ((Object)(object)t.F2617 == (Object)null || P_0 >= t.F2629)
			{
				M2509(t);
				F2472.RemoveAt(num);
			}
			else
			{
				float num2 = P_0 - t.F2628;
				float num3 = Mathf.Max(0.1f, t.F2629 - t.F2628);
				if ((Object)(object)t.F2618 != (Object)null && (Object)(object)t.F2623 != (Object)null)
				{
					float num4 = Mathf.Clamp01(num2 / 0.88f);
					if (num4 < 1f)
					{
						float num5 = FxTextureLibrary.EaseOutQuint(num4);
						t.F2618.localScale = Vector3.one * Mathf.Lerp(2.2f, t.F2630 * 1.95f, num5);
						float num6 = (1f - num4) * (1f - num4) * 0.96f;
						FxTextureLibrary.SetMaterialColor(t.F2623, new Color(1f, Mathf.Lerp(0.85f, 0.35f, num4), Mathf.Lerp(0.48f, 0.08f, num4), num6));
					}
					else
					{
						((Component)t.F2618).gameObject.SetActive(false);
					}
				}
				if ((Object)(object)t.F2619 != (Object)null && (Object)(object)t.F2624 != (Object)null)
				{
					float num7 = Mathf.Clamp01((num2 - 0.08f) / 1.25f);
					if (num7 < 1f && num2 >= 0.08f)
					{
						float num8 = FxTextureLibrary.EaseOutQuint(num7);
						t.F2619.localScale = Vector3.one * Mathf.Lerp(1.6f, t.F2630 * 2.55f, num8);
						float num9 = (1f - num7) * 0.68f;
						FxTextureLibrary.SetMaterialColor(t.F2624, new Color(1f, 0.66f, 0.36f, num9));
					}
					else if (num2 >= 1.35f)
					{
						((Component)t.F2619).gameObject.SetActive(false);
					}
				}
				if ((Object)(object)t.F2620 != (Object)null && (Object)(object)t.F2625 != (Object)null)
				{
					float num10 = Mathf.Clamp01(num2 / 0.68f);
					if (num10 < 1f)
					{
						float num11 = FxTextureLibrary.EaseOutCubic(num10);
						t.F2620.localScale = Vector3.one * Mathf.Lerp(4.5f, t.F2630 * 1.4f, num11);
						if ((Object)(object)instance != (Object)null)
						{
							t.F2620.rotation = ((Component)instance).transform.rotation;
						}
						FxTextureLibrary.SetMaterialColor(t.F2625, new Color(1f, Mathf.Lerp(0.95f, 0.45f, num10), Mathf.Lerp(0.75f, 0.12f, num10), (1f - num10) * (1f - num10)));
					}
					else
					{
						((Component)t.F2620).gameObject.SetActive(false);
					}
				}
				if ((Object)(object)t.F2622 != (Object)null)
				{
					float num12 = Mathf.Clamp01(num2 / num3);
					Color val;
					if (num12 < 0.04f)
					{
						val = Color.Lerp(new Color(1f, 0.96f, 0.78f, 1f), new Color(1f, 0.58f, 0.16f, 0.96f), num12 / 0.04f);
					}
					else if (num12 < 0.45f)
					{
						val = Color.Lerp(new Color(1f, 0.58f, 0.16f, 0.96f), new Color(0.95f, 0.28f, 0.05f, 0.76f), (num12 - 0.04f) / 0.41f);
					}
					else
					{
						float num13 = 0.88f + 0.12f * Mathf.Sin(P_0 * 3.8f + t.F2628);
						float num14 = 1f - FxTextureLibrary.SmoothStepRange(0.45f, 1f, num12);
						val = new Color(0.82f * num13, 0.16f * num13, 0.03f, 0.76f * num14);
					}
					FxTextureLibrary.SetMaterialColor(t.F2622, val);
				}
				if ((Object)(object)t.F2621 != (Object)null)
				{
					float num15 = 1f - FxTextureLibrary.SmoothStepRange(num3 - 3.2f, num3, num2);
					FxTextureLibrary.SetMaterialColor(t.F2621, new Color(0.06f, 0.03f, 0.02f, 0.92f * num15));
				}
				if ((Object)(object)t.F2626 != (Object)null)
				{
					if (num2 < 0.75f)
					{
						float num16 = 1f - num2 / 0.75f;
						t.F2626.intensity = Mathf.Lerp(2.4f, 12f, num16 * num16);
					}
					else
					{
						float num17 = 1f - FxTextureLibrary.SmoothStepRange(0.75f, 11.5f, num2);
						float num18 = 0.86f + 0.14f * Mathf.Sin(P_0 * 7.5f + t.F2628);
						t.F2626.intensity = 2.4f * num17 * num18;
					}
				}
			}
		}
	}

	private AudioClip M2507()
	{
		if ((Object)(object)F2474 != (Object)null)
		{
			return F2474;
		}
		int num = Mathf.RoundToInt(57329.996f);
		float[] array = new float[num];
		System.Random random = new System.Random(4242);
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		for (int i = 0; i < num; i++)
		{
			float num5 = (float)i / 22050f;
			float num6 = (float)i / (float)num;
			float num7 = 30f + 64f * Mathf.Exp((0f - num5) * 5.8f);
			num2 += (float)Math.PI * 2f * num7 / 22050f;
			float num8 = Mathf.Sin(num2) * Mathf.Exp((0f - num5) * 2.1f) * 0.78f;
			float num9 = (float)(random.NextDouble() * 2.0 - 1.0);
			num3 = num3 * 0.945f + num9 * 0.055f;
			float num10 = num3 * 3.4f * Mathf.Exp((0f - num5) * 1.45f);
			float num11 = ((num5 < 0.095f) ? (num9 * (1f - num5 / 0.095f) * 0.65f) : 0f);
			float num12 = num9 - num4;
			num4 = num3;
			float num13 = ((random.NextDouble() > 0.965) ? 1f : 0.08f);
			float num14 = num12 * num13 * Mathf.Exp((0f - num5) * 1.85f) * 0.55f;
			float num15 = 1f - FxTextureLibrary.SmoothStepRange(0.78f, 1f, num6);
			float num16 = (num8 + num10 + num11 + num14) * num15;
			array[i] = (float)Math.Tanh((double)num16 * 1.25);
		}
		F2474 = AudioClip.Create("thojyy_meteor_boom", num, 1, 22050, false);
		F2474.SetData(array, 0);
		return F2474;
	}

	private static void M2508(T0221 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F2602 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F2602);
			}
			if ((Object)(object)P_0.F2609 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F2609);
			}
			if ((Object)(object)P_0.F2610 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F2610);
			}
			M2500(P_0.F2611);
		}
	}

	private static void M2509(T0222 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F2617 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F2617);
			}
			M2500(P_0.F2627);
		}
	}

	public void RefreshPanoramas()
	{
		F2477 = true;
		panoramaNames.Clear();
		panoramaNames.Add("ProceduralNebula");
		panoramaNames.Add("ProceduralSunset");
		panoramaNames.Add("ProceduralCyberGrid");
		try
		{
			string panoramasRoot = EmbeddedAssetStore.PanoramasRoot;
			if (!Directory.Exists(panoramasRoot))
			{
				Directory.CreateDirectory(panoramasRoot);
			}
			string[] files = Directory.GetFiles(panoramasRoot);
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < files.Length; i++)
			{
				string text = Path.GetExtension(files[i]).ToLowerInvariant();
				if (!(text != ".png") || !(text != ".jpg") || !(text != ".jpeg"))
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
					if (!string.IsNullOrEmpty(fileNameWithoutExtension) && !panoramaNames.Contains(fileNameWithoutExtension))
					{
						panoramaNames.Add(fileNameWithoutExtension);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void M2511(bool P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		if (P_0 && !F2483)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Combine((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(M2513));
			F2483 = true;
		}
		else if (!P_0 && F2483)
		{
			Camera.onPreCull = (CameraCallback)Delegate.Remove((Delegate)(object)Camera.onPreCull, (Delegate)new CameraCallback(M2513));
			F2483 = false;
		}
	}

	private void M2512()
	{
		if ((Object)(object)F2482 != (Object)null && F2481 != null)
		{
			try
			{
				F2482.RemoveCommandBuffer((CameraEvent)15, F2481);
			}
			catch
			{
			}
		}
		F2482 = null;
		if (F2481 != null)
		{
			F2481.Clear();
		}
	}

	private void M2513(Camera P_0)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (F2481 != null)
		{
			Camera instance = MainCamera.instance;
			if (!config.Is3dFxAllowed || !config.PanoramaSkybox || (Object)(object)instance == (Object)null || (Object)(object)P_0 != (Object)(object)instance || (Object)(object)F2517 == (Object)null || (Object)(object)F2479 == (Object)null)
			{
				F2481.Clear();
				return;
			}
			Matrix4x4 worldToCameraMatrix = P_0.worldToCameraMatrix;
			Matrix4x4 val = worldToCameraMatrix;
			val.SetColumn(3, new Vector4(0f, 0f, 0f, 1f));
			Matrix4x4 projectionMatrix = P_0.projectionMatrix;
			Matrix4x4 val2 = projectionMatrix;
			Vector4 row = projectionMatrix.GetRow(3);
			val2.SetRow(2, row * 0.999998f);
			Quaternion val3 = Quaternion.Euler(0f, Mathf.Repeat(config.PanoramaRotation, 360f), 0f);
			Matrix4x4 val4 = Matrix4x4.TRS(Vector3.zero, val3, new Vector3(12f, 12f, 12f));
			F2481.Clear();
			F2481.SetViewProjectionMatrices(val, val2);
			F2481.DrawMesh(F2517, val4, F2479, 0, 0);
			F2481.SetViewProjectionMatrices(worldToCameraMatrix, projectionMatrix);
		}
	}

	private void M2514(bool P_0)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected Obj, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		if (!F2477)
		{
			RefreshPanoramas();
		}
		if (!P_0 || !config.PanoramaSkybox)
		{
			M2511(false);
			M2512();
			if (F2485)
			{
				if ((Object)(object)F2484 != (Object)null && (((int)((int)((Object)F2484).hideFlags & 0x3D))) == 0)
				{
					RenderSettings.skybox = F2484;
				}
				else
				{
					LevelLighting.updateLighting();
				}
				F2485 = false;
			}
			if ((Object)(object)F2480 != (Object)null)
			{
				Object.Destroy((Object)(object)F2480);
				F2480 = null;
			}
			F2486 = null;
			return;
		}
		if (config.CustomSkybox)
		{
			config.CustomSkybox = false;
		}
		if (config.CustomGradSky)
		{
			config.CustomGradSky = false;
		}
		string text = (string.IsNullOrEmpty(config.PanoramaName) ? "ProceduralNebula" : config.PanoramaName);
		if (!F2485)
		{
			Material skybox = RenderSettings.skybox;
			F2484 = (((Object)(object)skybox != (Object)null && (((int)((int)((Object)skybox).hideFlags & 0x3D))) == 0) ? skybox : null);
			F2485 = true;
		}
		Texture2D val = M2517(text);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		M2515(val);
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null && (Object)(object)F2479 != (Object)null && (Object)(object)F2517 != (Object)null)
		{
			if (F2481 == null)
			{
				F2481 = new CommandBuffer
				{
					name = "thojyy_panorama_sky_cmd"
				};
			}
			if ((Object)(object)F2482 != (Object)(object)instance)
			{
				M2512();
				instance.AddCommandBuffer((CameraEvent)15, F2481);
				F2482 = instance;
			}
			M2511(true);
		}
		Shader val2 = Shader.Find("Skybox/Panoramic");
		if (!((Object)(object)val2 != (Object)null) || !val2.isSupported)
		{
			return;
		}
		if ((Object)(object)F2478 == (Object)null || (Object)(object)F2478.shader != (Object)(object)val2)
		{
			if ((Object)(object)F2478 != (Object)null)
			{
				Object.Destroy((Object)(object)F2478);
			}
			F2478 = new Material(val2)
			{
				hideFlags = (HideFlags)61
			};
		}
		if (!string.Equals(F2486, text, StringComparison.Ordinal))
		{
			F2486 = text;
			F2478.SetTexture("_MainTex", (Texture)(object)val);
		}
		if (F2478.HasProperty("_Exposure"))
		{
			F2478.SetFloat("_Exposure", Mathf.Clamp(config.PanoramaExposure, 0.2f, 2.8f));
		}
		if (F2478.HasProperty("_Rotation"))
		{
			F2478.SetFloat("_Rotation", Mathf.Repeat(config.PanoramaRotation, 360f));
		}
		if (F2478.HasProperty("_Mapping"))
		{
			F2478.SetFloat("_Mapping", 1f);
		}
		if ((Object)(object)RenderSettings.skybox != (Object)(object)F2478)
		{
			RenderSettings.skybox = F2478;
		}
	}

	private void M2515(Texture2D P_0)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		if ((Object)(object)F2517 == (Object)null)
		{
			F2517 = M2516(28, 48);
		}
		if ((Object)(object)F2479 == (Object)null)
		{
			Shader val = Shader.Find("Unlit/Texture") ?? Shader.Find("Sprites/Default") ?? FxTextureLibrary.AlphaShader();
			if ((Object)(object)val != (Object)null)
			{
				F2479 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				if (F2479.HasProperty("_Cull"))
				{
					F2479.SetInt("_Cull", 0);
				}
				if (F2479.HasProperty("_ZWrite"))
				{
					F2479.SetInt("_ZWrite", 0);
				}
			}
			else
			{
				F2479 = FxTextureLibrary.CreateAlphaMaterial(P_0, Color.white, 1000);
			}
		}
		if ((Object)(object)F2479 != (Object)null)
		{
			F2479.mainTexture = (Texture)(object)P_0;
			float num = Mathf.Clamp(config.PanoramaExposure, 0.2f, 2.8f);
			FxTextureLibrary.SetMaterialColor(F2479, new Color(num, num, num, 1f));
		}
	}

	private static Mesh M2516(int P_0, int P_1)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		int num = P_0 + 1;
		int num2 = P_1 + 1;
		Vector3[] array = new Vector3[num * num2];
		Vector2[] array2 = new Vector2[num * num2];
		int[] array3 = new int[P_0 * P_1 * 6];
		for (int i = 0; i < num; i++)
		{
			float num3 = (float)i / (float)P_0;
			float num4 = (num3 - 0.5f) * (float)Math.PI;
			float num5 = Mathf.Cos(num4);
			float num6 = Mathf.Sin(num4);
			for (int j = 0; j < num2; j++)
			{
				float num7 = (float)j / (float)P_1;
				float num8 = num7 * (float)Math.PI * 2f;
				int num9 = i * num2 + j;
				array[num9] = new Vector3(num5 * Mathf.Sin(num8), num6, num5 * Mathf.Cos(num8));
				array2[num9] = new Vector2(num7, num3);
			}
		}
		int num10 = 0;
		for (int k = 0; k < P_0; k++)
		{
			for (int l = 0; l < P_1; l++)
			{
				int num11 = k * num2 + l;
				int num12 = num11 + 1;
				int num13 = num11 + num2;
				int num14 = num13 + 1;
				array3[num10++] = num11;
				array3[num10++] = num13;
				array3[num10++] = num14;
				array3[num10++] = num11;
				array3[num10++] = num14;
				array3[num10++] = num12;
			}
		}
		return new Mesh
		{
			name = "thojyy_pano_sphere_24x36",
			hideFlags = (HideFlags)61,
			vertices = array,
			uv = array2,
			triangles = array3,
			bounds = new Bounds(Vector3.zero, Vector3.one * 2000f)
		};
	}

	private Texture2D M2517(string P_0)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		if (F2476.TryGetValue(P_0, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = null;
		if (!P_0.StartsWith("Procedural", StringComparison.Ordinal))
		{
			try
			{
				string panoramasRoot = EmbeddedAssetStore.PanoramasRoot;
				string[] array = new string[3] { ".png", ".jpg", ".jpeg" };
				for (int i = 0; i < array.Length; i++)
				{
					string path = Path.Combine(panoramasRoot, P_0 + array[i]);
					if (File.Exists(path))
					{
						byte[] array2 = File.ReadAllBytes(path);
						val = new Texture2D(2, 2, (TextureFormat)4, false);
						if (ImageConversion.LoadImage(val, array2, false))
						{
							((Texture)val).wrapMode = (TextureWrapMode)0;
							((Texture)val).filterMode = (FilterMode)1;
							((Object)val).hideFlags = (HideFlags)61;
							break;
						}
						Object.Destroy((Object)(object)val);
						val = null;
					}
				}
			}
			catch
			{
				val = null;
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			val = M2518((P_0 == "ProceduralSunset") ? 1 : ((P_0 == "ProceduralCyberGrid") ? 2 : 0));
		}
		F2476[P_0] = val;
		return val;
	}

	private static Texture2D M2518(int P_0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(512, 256, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)0,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color[] array = new Color[131072];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i / 255f;
			float num2 = Mathf.Abs(num - 0.5f) * 2f;
			for (int j = 0; j < 512; j++)
			{
				float num3 = (float)j / 512f;
				float num4 = Mathf.Sin(num3 * (float)Math.PI * 4f + num * 5f) * 0.5f + 0.5f;
				Color val2;
				switch (P_0)
				{
				case 1:
					val2 = Color.Lerp(new Color(1f, 0.36f, 0.14f), new Color(0.11f, 0.08f, 0.28f), Mathf.Clamp01(num2 * 1.15f));
					val2 += new Color(0.22f, 0.12f, 0.06f) * Mathf.Pow(num4, 3f) * (1f - num2);
					break;
				case 2:
				{
					val2 = Color.Lerp(new Color(0.03f, 0.09f, 0.22f), new Color(0.01f, 0.02f, 0.07f), num2);
					float num6 = Mathf.Abs(num3 * 24f % 1f - 0.5f);
					float num7 = Mathf.Abs(num * 12f % 1f - 0.5f);
					if (num6 < 0.04f || num7 < 0.04f)
					{
						val2 += new Color(0.1f, 0.85f, 1f) * (0.45f * (1f - num2 * 0.7f));
					}
					break;
				}
				default:
				{
					val2 = Color.Lerp(new Color(0.05f, 0.08f, 0.19f), new Color(0.01f, 0.02f, 0.05f), num2);
					float num5 = Mathf.Sin(num3 * (float)Math.PI * 6f + num * 3f) * Mathf.Cos(num * (float)Math.PI * 4f - num3 * 4f) * 0.5f + 0.5f;
					val2 += Color.Lerp(new Color(0.45f, 0.14f, 0.72f), new Color(0.12f, 0.72f, 0.95f), num3) * (num5 * 0.42f);
					if ((((j * 73856093) ^ (i * 19349663)) & 0x3FF) > 1018)
					{
						val2 += Color.white * 0.85f;
					}
					break;
				}
				}
				val2.a = 1f;
				array[i * 512 + j] = val2;
			}
		}
		val.SetPixels(array);
		val.Apply(false, false);
		return val;
	}

	private void ApplyCelestialOverride(bool P_0, float P_1)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.CelestialOverride)
		{
			M2526();
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		int num = Mathf.Clamp(config.CelestialMode, 0, 3);
		if ((Object)(object)F2487 == (Object)null || F2488 != num)
		{
			M2520(num);
		}
		if (!((Object)(object)F2487 != (Object)null))
		{
			return;
		}
		F2487.transform.position = ((Component)instance).transform.position;
		F2487.transform.rotation = Quaternion.Euler(0f, P_1 * 0.8f, 0f);
		F2487.transform.localScale = Vector3.one * Mathf.Clamp(config.CelestialScale, 0.4f, 2.8f);
		Color val = UiTheme.M0468(config.CelestialColorIdx);
		if ((Object)(object)F2489 != (Object)null)
		{
			Color val2 = (Color)(num switch
			{
				3 => Color.black, 
				1 => new Color(0.95f, 0.14f, 0.18f), 
				_ => val, 
			});
			FxTextureLibrary.SetMaterialColor(F2489, val2);
		}
		if ((Object)(object)F2490 != (Object)null)
		{
			Color val3 = ((num == 2) ? Color.Lerp(val, new Color(0.96f, 0.88f, 0.72f), 0.55f) : Color.Lerp(val, Color.white, 0.45f));
			FxTextureLibrary.SetMaterialColor(F2490, val3);
		}
		if ((Object)(object)F2491 != (Object)null)
		{
			Color val4 = ((num == 3) ? Color.Lerp(val, new Color(1f, 0.62f, 0.22f), 0.45f) : val);
			val4.a = ((num == 3) ? 0.88f : 0.78f);
			FxTextureLibrary.SetMaterialColor(F2491, val4);
		}
		if ((Object)(object)F2492 != (Object)null)
		{
			F2492.localRotation = Quaternion.Euler(16f, P_1 * ((num == 3) ? 22f : 6f), (num == 3) ? 12f : (-18f));
		}
		Quaternion rotation = ((Component)instance).transform.rotation;
		for (int i = 0; i < F2493.Count; i++)
		{
			T0223 t = F2493[i];
			if (!((Object)(object)t.F2631 == (Object)null) && !((Object)(object)t.F2632 == (Object)null))
			{
				float num2 = ((t.F2635 != 0f) ? Mathf.Repeat(P_1 * t.F2635, 360f) : 0f);
				t.F2631.rotation = rotation * Quaternion.Euler(0f, 0f, num2);
				float num3 = 1f + t.F2637 * Mathf.Sin(P_1 * t.F2636 + (float)i * 1.3f);
				t.F2631.localScale = Vector3.one * (t.F2634 * num3);
				Color val5 = (Color)((num == 1) ? new Color(Mathf.Lerp(0.95f, val.r, 0.25f), Mathf.Lerp(0.18f, val.g, 0.2f), Mathf.Lerp(0.22f, val.b, 0.2f), t.F2633.a) : Color.Lerp(t.F2633, val, 0.65f));
				val5.a = t.F2633.a;
				FxTextureLibrary.SetMaterialColor(t.F2632, val5);
			}
		}
	}

	private void M2520(int P_0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Expected Obj, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		M2526();
		F2488 = P_0;
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		F2487 = new GameObject("__thojyy_celestial")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		Color val = UiTheme.M0468(config.CelestialColorIdx);
		F2489 = FxTextureLibrary.CreateUnlitMaterial((P_0 == 3) ? Color.black : val, 3095);
		F2490 = FxTextureLibrary.CreateUnlitMaterial(Color.Lerp(val, Color.white, 0.45f), 3096);
		F2491 = FxTextureLibrary.CreateAdditiveMaterial((P_0 == 3) ? FxTextureLibrary.MagicRune : FxTextureLibrary.FlareSoft, new Color(val.r, val.g, val.b, 0.8f), 3125);
		switch (P_0)
		{
		case 0:
		{
			GameObject val7 = M2521("SunA", new Vector3(110f, 160f, 220f), 24f, F2489, effectLayer);
			M2522(val7.transform, FxTextureLibrary.FlareSoft, new Color(1f, 0.78f, 0.36f, 0.72f), 3.9f, 0f, 1.8f, 0.06f, effectLayer);
			M2522(val7.transform, FxTextureLibrary.StarGlint, new Color(1f, 0.92f, 0.7f, 0.52f), 3.1f, 8f, 2.2f, 0.08f, effectLayer);
			GameObject val8 = M2521("SunB", new Vector3(58f, 132f, 240f), 15f, F2490, effectLayer);
			M2522(val8.transform, FxTextureLibrary.FlareSoft, new Color(0.82f, 0.92f, 1f, 0.66f), 3.7f, 0f, 2.1f, 0.05f, effectLayer);
			M2522(val8.transform, FxTextureLibrary.MagicRune, new Color(1f, 0.84f, 0.52f, 0.24f), 2.5f, -6f, 1.4f, 0.04f, effectLayer);
			break;
		}
		case 1:
		{
			GameObject val6 = M2521("BloodMoon", new Vector3(-90f, 155f, 220f), 34f, F2489, effectLayer);
			M2522(val6.transform, FxTextureLibrary.FlareSoft, new Color(0.95f, 0.14f, 0.18f, 0.68f), 3.4f, 0f, 1.3f, 0.06f, effectLayer);
			M2522(val6.transform, FxTextureLibrary.RingShockwave, new Color(1f, 0.3f, 0.22f, 0.45f), 1.48f, 0f, 1.6f, 0.03f, effectLayer);
			M2522(val6.transform, FxTextureLibrary.MagicRune, new Color(0.92f, 0.12f, 0.2f, 0.32f), 2.15f, 5f, 1.1f, 0.04f, effectLayer);
			break;
		}
		case 2:
		{
			GameObject val4 = M2521("Saturn", new Vector3(85f, 150f, 225f), 28f, F2490, effectLayer);
			M2522(val4.transform, FxTextureLibrary.FlareSoft, new Color(0.95f, 0.85f, 0.65f, 0.48f), 2.9f, 0f, 1.2f, 0.04f, effectLayer);
			GameObject val5 = new GameObject("SaturnRing")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val5.transform.SetParent(val4.transform, false);
			val5.transform.localRotation = Quaternion.Euler(22f, 0f, -18f);
			val5.AddComponent<MeshFilter>().sharedMesh = M2523();
			M2496((Renderer)(object)val5.AddComponent<MeshRenderer>(), F2491);
			F2492 = val5.transform;
			break;
		}
		default:
		{
			GameObject val2 = M2521("Blackhole", new Vector3(0f, 145f, 235f), 26f, F2489, effectLayer);
			M2522(val2.transform, FxTextureLibrary.RingShockwave, new Color(1f, 0.72f, 0.3f, 0.88f), 1.38f, 0f, 2.4f, 0.03f, effectLayer);
			M2522(val2.transform, FxTextureLibrary.FlareSoft, new Color(1f, 0.56f, 0.22f, 0.55f), 3.6f, 0f, 1.5f, 0.07f, effectLayer);
			M2522(val2.transform, FxTextureLibrary.StarGlint, new Color(1f, 0.88f, 0.6f, 0.36f), 2.8f, 12f, 1.8f, 0.05f, effectLayer);
			GameObject val3 = new GameObject("AccretionDisk")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val3.transform.SetParent(val2.transform, false);
			val3.transform.localRotation = Quaternion.Euler(16f, 0f, 12f);
			val3.AddComponent<MeshFilter>().sharedMesh = M2524();
			M2496((Renderer)(object)val3.AddComponent<MeshRenderer>(), F2491);
			F2492 = val3.transform;
			break;
		}
		}
		FxTextureLibrary.StripColliders(F2487);
		M2495(F2487, effectLayer);
	}

	private GameObject M2521(string P_0, Vector3 P_1, float P_2, Material P_3, int P_4)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = FxTextureLibrary.CreatePrimitive((PrimitiveType)0, P_0, F2487.transform, P_1, Vector3.one * P_2, P_3);
		val.layer = P_4;
		return val;
	}

	private void M2522(Transform P_0, Texture2D P_1, Color P_2, float P_3, float P_4, float P_5, float P_6, int P_7)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Material val = FxTextureLibrary.CreateAdditiveMaterial(P_1, P_2, 3132);
		F2494.Add(val);
		GameObject val2 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "Halo", P_0, Vector3.zero, Vector3.one * P_3, val);
		val2.layer = P_7;
		F2493.Add(new T0223
		{
			F2631 = val2.transform,
			F2632 = val,
			F2633 = P_2,
			F2634 = P_3,
			F2635 = P_4,
			F2636 = P_5,
			F2637 = P_6
		});
	}

	private Mesh M2523()
	{
		if ((Object)(object)F2469 != (Object)null)
		{
			return F2469;
		}
		F2469 = M2525("__thojyy_saturn_ring", 1.38f, 2.55f, 64, true);
		return F2469;
	}

	private Mesh M2524()
	{
		if ((Object)(object)F2470 != (Object)null)
		{
			return F2470;
		}
		F2470 = M2525("__thojyy_blackhole_disk", 1.18f, 3.25f, 64, false);
		return F2470;
	}

	private static Mesh M2525(string P_0, float P_1, float P_2, int P_3, bool P_4)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		int num = P_3 + 1;
		Vector3[] array = new Vector3[num * 5];
		Vector2[] array2 = new Vector2[array.Length];
		Color[] array3 = new Color[array.Length];
		int[] array4 = new int[P_3 * 4 * 6];
		for (int i = 0; i <= 4; i++)
		{
			float num2 = (float)i / 4f;
			float num3 = Mathf.Lerp(P_1, P_2, num2);
			float num4 = Mathf.Sin(num2 * (float)Math.PI);
			if (P_4 && i == 2)
			{
				num4 *= 0.45f;
			}
			for (int j = 0; j <= P_3; j++)
			{
				float num5 = (float)j / (float)P_3 * (float)Math.PI * 2f;
				int num6 = i * num + j;
				array[num6] = new Vector3(Mathf.Cos(num5) * num3, 0f, Mathf.Sin(num5) * num3);
				array2[num6] = new Vector2(0.5f + Mathf.Cos(num5) * 0.45f * (0.35f + 0.65f * num2), 0.5f + Mathf.Sin(num5) * 0.45f * (0.35f + 0.65f * num2));
				array3[num6] = new Color(1f, 1f, 1f, num4);
			}
		}
		int num7 = 0;
		for (int k = 0; k < 4; k++)
		{
			for (int l = 0; l < P_3; l++)
			{
				int num8 = k * num + l;
				int num9 = num8 + num;
				array4[num7++] = num8;
				array4[num7++] = num9;
				array4[num7++] = num8 + 1;
				array4[num7++] = num8 + 1;
				array4[num7++] = num9;
				array4[num7++] = num9 + 1;
			}
		}
		Mesh val = new Mesh
		{
			name = P_0,
			hideFlags = (HideFlags)61,
			vertices = array,
			uv = array2,
			colors = array3,
			triangles = array4
		};
		val.RecalculateNormals();
		val.RecalculateBounds();
		return val;
	}

	private void M2526()
	{
		if ((Object)(object)F2487 != (Object)null)
		{
			Object.Destroy((Object)(object)F2487);
			F2487 = null;
		}
		if ((Object)(object)F2489 != (Object)null)
		{
			Object.Destroy((Object)(object)F2489);
			F2489 = null;
		}
		if ((Object)(object)F2490 != (Object)null)
		{
			Object.Destroy((Object)(object)F2490);
			F2490 = null;
		}
		if ((Object)(object)F2491 != (Object)null)
		{
			Object.Destroy((Object)(object)F2491);
			F2491 = null;
		}
		for (int i = 0; i < F2494.Count; i++)
		{
			if ((Object)(object)F2494[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F2494[i]);
			}
		}
		F2494.Clear();
		F2493.Clear();
		F2492 = null;
		F2488 = -1;
	}

	private void ApplySeasonPreset(bool P_0)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.WorldColorizerEnabled && config.WorldColEnabled != null && config.WorldColEnabled.Length != 0 && config.WorldColEnabled[0];
		int num = ((P_0 && !flag) ? Mathf.Clamp(config.SeasonPreset, 0, 3) : 0);
		if (num == 0 && F2499 == 0)
		{
			return;
		}
		if (num == 0)
		{
			M2574(F2495, true, false, false);
			F2499 = 0;
		}
		else
		{
			if (num == F2499)
			{
				return;
			}
			if (F2499 != 0)
			{
				M2574(F2495, true, false, false);
			}
			F2499 = num;
			Color val = num switch
			{
				2 => new Color(0.88f, 0.95f, 1f, 1f), 
				1 => new Color(0.96f, 0.38f, 0.14f, 1f), 
				_ => new Color(0.9f, 0.74f, 0.42f, 1f), 
			};
			Color val2 = num switch
			{
				2 => new Color(0.94f, 0.98f, 1f, 1f), 
				1 => new Color(0.95f, 0.68f, 0.16f, 1f), 
				_ => new Color(0.82f, 0.64f, 0.36f, 1f), 
			};
			List<ResourceSpawnpoint> list = new List<ResourceSpawnpoint>(4096);
			LevelGround.GatherAllTrees(list);
			for (int i = 0; i < list.Count; i++)
			{
				ResourceSpawnpoint val3 = list[i];
				if (val3 != null)
				{
					Color val4 = (((i & 1) == 0) ? val : val2);
					M2528(val3.model, val4);
					M2528(val3.skybox, val4);
				}
			}
			if (config.WorldColorizerEnabled && config.WorldColEnabled != null && config.WorldColEnabled.Length > 2 && config.WorldColEnabled[2])
			{
				return;
			}
			try
			{
				Color val5 = num switch
				{
					2 => new Color(0.9f, 0.96f, 1f, 1f), 
					1 => new Color(0.86f, 0.6f, 0.24f, 1f), 
					_ => new Color(0.86f, 0.75f, 0.46f, 1f), 
				};
				List<FoliageInstancedMeshInfoAsset> list2 = new List<FoliageInstancedMeshInfoAsset>(64);
				Assets.find<FoliageInstancedMeshInfoAsset>(list2);
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2[j] == null)
					{
						continue;
					}
					Material val6 = Assets.load<Material>(list2[j].material);
					if ((Object)(object)val6 != (Object)null && val6.HasProperty("_Color"))
					{
						int instanceID = ((Object)val6).GetInstanceID();
						if (!F2495.ContainsKey(instanceID))
						{
							F2495[instanceID] = M2573(val6);
						}
						val6.SetColor("_Color", val5);
					}
				}
			}
			catch
			{
			}
		}
	}

	private void M2528(Transform P_0, Color P_1)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		F2498.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2498);
		for (int i = 0; i < F2498.Count; i++)
		{
			Renderer val = F2498[i];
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
				if ((Object)(object)val2 == (Object)null)
				{
					continue;
				}
				string name = ((Object)val2).name;
				if (name.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) < 0)
				{
					int instanceID = ((Object)val2).GetInstanceID();
					if (!F2495.ContainsKey(instanceID))
					{
						F2495[instanceID] = M2573(val2);
					}
					if (val2.HasProperty("_Color"))
					{
						val2.SetColor("_Color", P_1);
					}
				}
			}
		}
	}

	private static bool M2529(ResourceSpawnpoint P_0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if (P_0 == null || P_0.isDead || (Object)(object)P_0.model == (Object)null || !((Component)P_0.model).gameObject.activeInHierarchy || P_0.asset == null)
		{
			return false;
		}
		ResourceAsset asset = P_0.asset;
		if (asset.isForage || (int)asset.chart == 10)
		{
			return false;
		}
		if (asset.log != 0 || asset.stick != 0)
		{
			return true;
		}
		string text = asset.resourceName ?? ((Asset)asset).FriendlyName ?? ((Asset)asset).name ?? "";
		if (text.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Pine", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Birch", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Maple", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Oak", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("Palm", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2530(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Wood", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Log", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Stem", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Stump", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2531(Material P_0)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0.shader == (Object)null)
		{
			return false;
		}
		if (M2530(((Object)P_0).name))
		{
			return false;
		}
		string text = ((Object)P_0).name ?? "";
		if (text.IndexOf("Leaf", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Leaves", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foliage", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Frond", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Needle", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Canopy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Crown", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Branch", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		string text2 = ((Object)P_0.shader).name ?? "";
		if (text2.IndexOf("Foliage", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Leaves", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("SpeedTree", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (!P_0.IsKeywordEnabled("_ALPHATEST_ON"))
		{
			return P_0.renderQueue >= 2425;
		}
		return true;
	}

	private void M2532()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		if (F2590 == null)
		{
			F2590 = new Gradient();
			F2590.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.95f, 0.14f),
				new GradientAlphaKey(0.92f, 0.72f),
				new GradientAlphaKey(0f, 1f)
			});
		}
		if (F2588 == null)
		{
			F2588 = new AnimationCurve(new Keyframe[4]
			{
				new Keyframe(0f, 0.35f),
				new Keyframe(0.18f, 1f),
				new Keyframe(0.8f, 0.92f),
				new Keyframe(1f, 0.28f)
			});
		}
		if (F2589 == null)
		{
			F2589 = new AnimationCurve(new Keyframe[4]
			{
				new Keyframe(0f, 0f),
				new Keyframe(0.16f, 1f),
				new Keyframe(0.55f, 0.72f),
				new Keyframe(1f, 0f)
			});
		}
	}

	private void M2533(int P_0, float P_1, out Color P_2, out Color P_3, out Color P_4, out Color P_5)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		switch (P_0)
		{
		case 0:
			P_2 = new Color(1f, 0.74f, 0.87f, 0.94f);
			P_3 = new Color(1f, 0.93f, 0.97f, 0.92f);
			P_4 = new Color(1f, 0.68f, 0.84f, 0.9f);
			P_5 = new Color(1f, 0.56f, 0.76f, 1f);
			return;
		case 1:
			P_2 = new Color(0.45f, 0.88f, 1f, 0.96f);
			P_3 = new Color(0.88f, 0.97f, 1f, 0.95f);
			P_4 = new Color(0.38f, 0.82f, 1f, 0.92f);
			P_5 = new Color(0.68f, 0.86f, 1f, 1f);
			return;
		case 2:
			P_2 = new Color(0.14f, 0.94f, 1f, 0.94f);
			P_3 = new Color(0.86f, 0.36f, 1f, 0.94f);
			P_4 = new Color(0.3f, 0.96f, 0.92f, 0.9f);
			P_5 = new Color(0.48f, 0.92f, 0.98f, 1f);
			return;
		case 3:
			P_2 = new Color(1f, 0.52f, 0.14f, 0.95f);
			P_3 = new Color(1f, 0.24f, 0.08f, 0.92f);
			P_4 = new Color(1f, 0.76f, 0.24f, 0.92f);
			P_5 = new Color(0.96f, 0.44f, 0.18f, 1f);
			return;
		case 4:
			P_2 = new Color(0.84f, 0.96f, 1f, 0.92f);
			P_3 = new Color(0.56f, 0.86f, 1f, 0.9f);
			P_4 = new Color(0.78f, 0.95f, 1f, 0.88f);
			P_5 = new Color(0.76f, 0.92f, 1f, 1f);
			return;
		case 5:
			P_2 = new Color(0.66f, 0.32f, 1f, 0.92f);
			P_3 = new Color(0.32f, 0.16f, 0.72f, 0.88f);
			P_4 = new Color(0.8f, 0.44f, 1f, 0.88f);
			P_5 = new Color(0.56f, 0.38f, 0.86f, 1f);
			return;
		}
		float num = Mathf.Repeat(P_1 * 0.2f, 1f);
		float num2 = Mathf.Repeat(num + 0.32f, 1f);
		P_2 = Color.HSVToRGB(num, 0.74f, 1f);
		P_2.a = 0.92f;
		P_3 = Color.HSVToRGB(num2, 0.74f, 1f);
		P_3.a = 0.92f;
		P_4 = Color.HSVToRGB(Mathf.Repeat(num + 0.16f, 1f), 0.68f, 1f);
		P_4.a = 0.9f;
		P_5 = Color.Lerp(Color.white, P_2, 0.52f);
		P_5.a = 1f;
	}

	private void M2534(int P_0)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		if (F2591 == P_0 && (Object)(object)F2585 != (Object)null && (Object)(object)F2586 != (Object)null && (Object)(object)F2587 != (Object)null)
		{
			return;
		}
		M2547();
		F2591 = P_0;
		Texture2D val = P_0 switch
		{
			5 => FxTextureLibrary.StarGlint, 
			4 => FxTextureLibrary.CrispSnowFlake, 
			3 => FxTextureLibrary.StarGlint, 
			2 => FxTextureLibrary.CrispRuneMote, 
			1 => FxTextureLibrary.CrispRuneMote, 
			0 => FxTextureLibrary.CrispSakuraPetal, 
			_ => FxTextureLibrary.CrispRuneMote, 
		};
		bool flag = P_0 == 0 || P_0 == 4;
		F2585 = (flag ? FxTextureLibrary.CreateAlphaMaterial(val, Color.white, 3094) : FxTextureLibrary.CreateAdditiveMaterial(val, Color.white));
		Texture2D val2 = P_0 switch
		{
			5 => FxTextureLibrary.CrispRuneMote, 
			4 => FxTextureLibrary.CrispSnowFlake, 
			3 => FxTextureLibrary.StarGlint, 
			2 => FxTextureLibrary.MagicRune, 
			1 => FxTextureLibrary.StarGlint, 
			0 => FxTextureLibrary.CrispBlossomCluster, 
			_ => FxTextureLibrary.StarGlint, 
		};
		bool flag2 = P_0 == 0 || P_0 == 4;
		F2586 = (flag2 ? FxTextureLibrary.CreateAlphaMaterial(val2, Color.white, 3096) : FxTextureLibrary.CreateAdditiveMaterial(val2, Color.white, 3156));
		F2587 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.CrispBoltBeam, Color.white, 3164);
		ParticleSystemRenderer val3 = default;
		ParticleSystemRenderer val4 = default;
		for (int i = 0; i < F2579.Count; i++)
		{
			T0227 t = F2579[i];
			if (t == null)
			{
				continue;
			}
			if ((Object)(object)t.F2659 != (Object)null && ((Component)t.F2659).TryGetComponent<ParticleSystemRenderer>(out val3))
			{
				((Renderer)val3).sharedMaterial = F2585;
			}
			if ((Object)(object)t.F2660 != (Object)null && ((Component)t.F2660).TryGetComponent<ParticleSystemRenderer>(out val4))
			{
				((Renderer)val4).sharedMaterial = F2586;
			}
			if (t.F2661 == null)
			{
				continue;
			}
			for (int j = 0; j < t.F2661.Length; j++)
			{
				if ((Object)(object)t.F2661[j] != (Object)null)
				{
					((Renderer)t.F2661[j]).sharedMaterial = F2587;
				}
			}
		}
	}

	private T0227 M2535(int P_0, int P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		M2532();
		GameObject val = new GameObject("TreeFxSlot_" + P_0)
		{
			hideFlags = (HideFlags)61,
			layer = P_1
		};
		GameObject val2 = new GameObject("CanopyEmitter")
		{
			hideFlags = (HideFlags)61,
			layer = P_1
		};
		val2.transform.SetParent(val.transform, false);
		ParticleSystem val3 = FxTextureLibrary.AddParticleSystem(val2, F2585, (ParticleSystemSimulationSpace)1, 72);
		M2536(val3);
		GameObject val4 = new GameObject("CanopyAccentEmitter")
		{
			hideFlags = (HideFlags)61,
			layer = P_1
		};
		val4.transform.SetParent(val.transform, false);
		ParticleSystem val5 = FxTextureLibrary.AddParticleSystem(val4, F2586, (ParticleSystemSimulationSpace)1, 42);
		M2536(val5);
		LineRenderer[] array = new LineRenderer[3];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject val6 = new GameObject("BranchVein_" + i)
			{
				hideFlags = (HideFlags)61,
				layer = P_1
			};
			val6.transform.SetParent(val.transform, false);
			LineRenderer val7 = val6.AddComponent<LineRenderer>();
			((Renderer)val7).sharedMaterial = F2587;
			val7.useWorldSpace = true;
			val7.textureMode = (LineTextureMode)0;
			val7.numCapVertices = 2;
			val7.positionCount = F2584.Length;
			val7.widthCurve = F2589;
			((Renderer)val7).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)val7).receiveShadows = false;
			((Renderer)val7).enabled = false;
			array[i] = val7;
		}
		return new T0227
		{
			F2658 = val,
			F2659 = val3,
			F2660 = val5,
			F2661 = array
		};
	}

	private void M2536(ParticleSystem P_0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ColorOverLifetimeModule colorOverLifetime = P_0.colorOverLifetime;
		colorOverLifetime.enabled = true;
		colorOverLifetime.color = new MinMaxGradient(F2590);
		SizeOverLifetimeModule sizeOverLifetime = P_0.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, F2588);
	}

	private T0226 M2537(ResourceSpawnpoint P_0, out MeshRenderer P_1, out float P_2, out float P_3)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		P_1 = null;
		P_2 = 9.5f;
		P_3 = 3.2f;
		if (P_0 == null || (Object)(object)P_0.model == (Object)null)
		{
			return null;
		}
		F2498.Clear();
		((Component)P_0.model).GetComponentsInChildren<Renderer>(false, F2498);
		MeshRenderer val = null;
		int num = int.MinValue;
		int num2 = -1;
		Bounds val2 = default;
		bool flag = false;
		for (int i = 0; i < F2498.Count; i++)
		{
			Renderer val3 = F2498[i];
			MeshRenderer val4 = (MeshRenderer)(object)((val3 is MeshRenderer) ? val3 : null);
			if (val4 == null || !((Renderer)val4).enabled)
			{
				continue;
			}
			string text = ((Object)((Component)val4).gameObject).name ?? "";
			if (text.StartsWith("__thojyy_", StringComparison.Ordinal) || text.IndexOf("Skybox", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			if (!flag)
			{
				val2 = ((Renderer)val4).bounds;
				flag = true;
			}
			else
			{
				val2.Encapsulate(((Renderer)val4).bounds);
			}
			Material[] sharedMaterials = ((Renderer)val4).sharedMaterials;
			int num3 = -1;
			if (sharedMaterials != null)
			{
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					if (M2531(sharedMaterials[j]))
					{
						num3 = j;
						break;
					}
				}
				if (num3 < 0 && sharedMaterials.Length >= 2)
				{
					for (int k = 0; k < sharedMaterials.Length; k++)
					{
						if ((Object)(object)sharedMaterials[k] != (Object)null && !M2530(((Object)sharedMaterials[k]).name))
						{
							num3 = k;
							break;
						}
					}
				}
			}
			int num4 = ((num3 >= 0) ? 100 : 0) + ((text.IndexOf("Model_0", StringComparison.OrdinalIgnoreCase) >= 0) ? 25 : 0);
			if (num4 > num)
			{
				num = num4;
				val = val4;
				num2 = num3;
			}
		}
		F2498.Clear();
		if (flag)
		{
			P_2 = Mathf.Clamp(val2.size.y, 4f, 24f);
			P_3 = Mathf.Clamp(Mathf.Max(val2.extents.x, val2.extents.z), 1.4f, 6.8f);
		}
		P_1 = val;
		if ((Object)(object)P_1 == (Object)null)
		{
			return null;
		}
		MeshFilter component = ((Component)P_1).GetComponent<MeshFilter>();
		Mesh val5 = (((Object)(object)component != (Object)null) ? component.sharedMesh : null);
		if ((Object)(object)val5 == (Object)null)
		{
			return null;
		}
		int key = ((Object)val5).GetInstanceID() ^ (num2 * 397);
		if (F2581.TryGetValue(key, out var value))
		{
			return value;
		}
		if (F2581.Count >= 48)
		{
			F2581.Clear();
		}
		T0226 t = M2538(val5, num2);
		F2581[key] = t;
		return t;
	}

	private static T0226 M2538(Mesh P_0, int P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		T0226 t = new T0226
		{
			F2655 = P_1,
			F2656 = P_0.bounds
		};
		Bounds bounds = P_0.bounds;
		float y = bounds.min.y;
		float num = Mathf.Max(2f, bounds.size.y);
		float num2 = Mathf.Clamp(Mathf.Max(bounds.extents.x, bounds.extents.z) * 0.72f, 0.8f, 5.5f);
		Vector3 val = new Vector3(bounds.center.x, 0f, bounds.center.z);
		if (P_0.isReadable && P_0.vertexCount > 6)
		{
			try
			{
				Vector3[] vertices = P_0.vertices;
				int[] array = ((P_0.subMeshCount > 1 && P_1 != 0) ? P_0.GetTriangles(0) : null);
				Vector3 val2 = Vector3.zero;
				int num3 = 0;
				Vector3[] array2 = new Vector3[3];
				int[] array3 = new int[3];
				int num4 = ((array != null && array.Length != 0) ? array.Length : vertices.Length);
				int num5 = Math.Max(1, num4 / 450);
				for (int i = 0; i < num4; i += num5)
				{
					Vector3 val3 = ((array != null) ? vertices[array[i]] : vertices[i]);
					float num6 = (val3.y - y) / num;
					if (num6 <= 0.16f)
					{
						val2 += val3;
						num3++;
					}
					if (num6 >= 0.42f && num6 <= 0.88f)
					{
						int num7 = Mathf.Clamp((int)(Mathf.Repeat(Mathf.Atan2(val3.z - val.z, val3.x - val.x), (float)Math.PI * 2f) / ((float)Math.PI * 2f / 3f)), 0, 2);
						ref Vector3 reference = ref array2[num7];
						reference += val3;
						array3[num7]++;
					}
				}
				Vector3 val4 = (Vector3)((num3 > 0) ? (val2 / (float)num3) : new Vector3(val.x, y + num * 0.06f, val.z));
				val4.y = Mathf.Min(val4.y, y + num * 0.1f);
				for (int j = 0; j < 3; j++)
				{
					float num8 = (float)j * 2.094395f + 0.45f;
					Vector3 val5 = (Vector3)((array3[j] > 0) ? (array2[j] / (float)array3[j]) : new Vector3(val4.x + Mathf.Cos(num8) * num2 * 0.65f, y + num * 0.72f, val4.z + Mathf.Sin(num8) * num2 * 0.65f));
					Vector3 val6 = new Vector3(Mathf.Lerp(val4.x, val5.x, 0.25f), Mathf.Lerp(val4.y, val5.y, 0.48f), Mathf.Lerp(val4.z, val5.z, 0.25f));
					Vector3[] array4 = new Vector3[7];
					for (int k = 0; k < array4.Length; k++)
					{
						float num9 = (float)k / (float)(array4.Length - 1);
						array4[k] = ((num9 < 0.45f) ? Vector3.Lerp(val4, val6, num9 / 0.45f) : Vector3.Lerp(val6, val5, (num9 - 0.45f) / 0.55f));
					}
					t.F2657[j] = array4;
				}
				t.F2654 = true;
				return t;
			}
			catch
			{
			}
		}
		Vector3 val7 = new Vector3(val.x, y + num * 0.08f, val.z);
		for (int l = 0; l < 3; l++)
		{
			float num10 = (float)l * 2.094395f + 0.35f;
			Vector3 val8 = val7 + new Vector3(Mathf.Cos(num10) * (num2 * 0.14f), num * 0.42f, Mathf.Sin(num10) * (num2 * 0.14f));
			Vector3 val9 = val7 + new Vector3(Mathf.Cos(num10) * (num2 * 0.62f), num * 0.74f, Mathf.Sin(num10) * (num2 * 0.62f));
			Vector3[] array5 = new Vector3[7];
			for (int m = 0; m < array5.Length; m++)
			{
				float num11 = (float)m / (float)(array5.Length - 1);
				array5[m] = ((num11 < 0.45f) ? Vector3.Lerp(val7, val8, num11 / 0.45f) : Vector3.Lerp(val8, val9, (num11 - 0.45f) / 0.55f));
			}
			t.F2657[l] = array5;
		}
		t.F2654 = true;
		return t;
	}

	private void M2539(ParticleSystem P_0, T0227 P_1, float P_2, float P_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ShapeModule shape = P_0.shape;
		shape.enabled = true;
		if ((Object)(object)P_1.F2663 != (Object)null && ((Component)P_1.F2663).gameObject.activeInHierarchy)
		{
			((Component)P_0).transform.position = ((Component)P_1.F2663).transform.position;
			((Component)P_0).transform.rotation = ((Component)P_1.F2663).transform.rotation;
			shape.shapeType = (ParticleSystemShapeType)13;
			shape.meshRenderer = P_1.F2663;
			shape.meshShapeType = (ParticleSystemMeshShapeType)2;
			shape.meshSpawnMode = (ParticleSystemShapeMultiModeValue)0;
			if (P_1.F2664 != null && P_1.F2664.F2655 >= 0)
			{
				shape.useMeshMaterialIndex = true;
				shape.meshMaterialIndex = P_1.F2664.F2655;
			}
			else
			{
				shape.useMeshMaterialIndex = false;
			}
		}
		else
		{
			((Component)P_0).transform.position = P_1.F2665 + Vector3.up * (P_1.F2666 * P_2);
			((Component)P_0).transform.rotation = Quaternion.identity;
			shape.shapeType = (ParticleSystemShapeType)0;
			shape.meshRenderer = null;
			shape.useMeshMaterialIndex = false;
			shape.radius = Mathf.Clamp(P_1.F2667 * P_3, 1f, 5.2f);
		}
	}

	private void M2540(T0227 P_0, int P_1, float P_2, Color P_3, Color P_4, Color P_5)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		M2532();
		float num = Mathf.Clamp(P_0.F2666 / 9.5f, 0.72f, 1.38f);
		M2539(P_0.F2659, P_0, 0.68f, 0.85f);
		MainModule main = P_0.F2659.main;
		main.startColor = new MinMaxGradient(P_3, P_4);
		main.startLifetime = P_1 switch
		{
			1 => new MinMaxCurve(0.28f, 0.62f), 
			4 => new MinMaxCurve(3.2f, 5f), 
			3 => new MinMaxCurve(1.6f, 2.8f), 
			0 => new MinMaxCurve(3.6f, 5.8f), 
			_ => new MinMaxCurve(1.4f, 2.5f), 
		};
		main.startSpeed = P_1 switch
		{
			1 => new MinMaxCurve(0.04f, 0.16f), 
			3 => new MinMaxCurve(0.12f, 0.42f), 
			4 => new MinMaxCurve(0.04f, 0.14f), 
			0 => new MinMaxCurve(0.05f, 0.18f), 
			_ => new MinMaxCurve(0.05f, 0.22f), 
		};
		main.startSize = P_1 switch
		{
			1 => new MinMaxCurve(0.045f * num, 0.095f * num), 
			3 => new MinMaxCurve(0.035f * num, 0.08f * num), 
			4 => new MinMaxCurve(0.065f * num, 0.135f * num), 
			0 => new MinMaxCurve(0.075f * num, 0.145f * num), 
			_ => new MinMaxCurve(0.055f * num, 0.115f * num), 
		};
		main.gravityModifier = (MinMaxCurve)(0f);
		main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		VelocityOverLifetimeModule velocityOverLifetime = P_0.F2659.velocityOverLifetime;
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
		switch (P_1)
		{
		case 0:
			velocityOverLifetime.x = new MinMaxCurve(0.22f, 0.58f);
			velocityOverLifetime.y = new MinMaxCurve(-0.55f, -0.26f);
			velocityOverLifetime.z = new MinMaxCurve(0.08f, 0.34f);
			break;
		case 4:
			velocityOverLifetime.x = new MinMaxCurve(-0.14f, 0.24f);
			velocityOverLifetime.y = new MinMaxCurve(-0.42f, -0.18f);
			velocityOverLifetime.z = new MinMaxCurve(-0.12f, 0.18f);
			break;
		case 3:
			velocityOverLifetime.x = new MinMaxCurve(-0.12f, 0.12f);
			velocityOverLifetime.y = new MinMaxCurve(0.45f, 1.05f);
			velocityOverLifetime.z = new MinMaxCurve(-0.12f, 0.12f);
			break;
		case 5:
			velocityOverLifetime.x = new MinMaxCurve(-0.08f, 0.08f);
			velocityOverLifetime.y = new MinMaxCurve(0.14f, 0.42f);
			velocityOverLifetime.z = new MinMaxCurve(-0.08f, 0.08f);
			break;
		default:
			velocityOverLifetime.x = new MinMaxCurve(-0.06f, 0.06f);
			velocityOverLifetime.y = new MinMaxCurve(0.04f, 0.2f);
			velocityOverLifetime.z = new MinMaxCurve(-0.06f, 0.06f);
			break;
		}
		EmissionModule emission = P_0.F2659.emission;
		emission.enabled = true;
		emission.rateOverTime = (MinMaxCurve)(P_1 switch
		{
			4 => 12f, 
			0 => 15f, 
			_ => 9f, 
		} * P_2);
		NoiseModule noise = P_0.F2659.noise;
		noise.enabled = true;
		noise.strength = (MinMaxCurve)(P_1 switch
		{
			4 => 0.42f, 
			0 => 0.55f, 
			_ => 0.28f, 
		});
		noise.frequency = ((P_1 == 0) ? 0.45f : 0.65f);
		RotationOverLifetimeModule rotationOverLifetime = P_0.F2659.rotationOverLifetime;
		rotationOverLifetime.enabled = P_1 == 0 || P_1 == 4 || P_1 == 6;
		rotationOverLifetime.z = new MinMaxCurve(-1.8f, 1.8f);
		M2539(P_0.F2660, P_0, 0.7f, 0.8f);
		MainModule main2 = P_0.F2660.main;
		main2.startColor = (MinMaxGradient)(P_5);
		main2.startLifetime = P_1 switch
		{
			1 => new MinMaxCurve(0.14f, 0.34f), 
			0 => new MinMaxCurve(2.2f, 4f), 
			_ => new MinMaxCurve(0.75f, 1.65f), 
		};
		main2.startSpeed = new MinMaxCurve(0f, 0.04f);
		main2.startSize = P_1 switch
		{
			1 => new MinMaxCurve(0.055f * num, 0.115f * num), 
			0 => new MinMaxCurve(0.095f * num, 0.185f * num), 
			_ => new MinMaxCurve(0.05f * num, 0.105f * num), 
		};
		main2.gravityModifier = (MinMaxCurve)(0f);
		main2.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
		EmissionModule emission2 = P_0.F2660.emission;
		emission2.enabled = true;
		emission2.rateOverTime = (MinMaxCurve)(P_1 switch
		{
			1 => 11f, 
			0 => 8.5f, 
			_ => 5.5f, 
		} * P_2);
	}

	private static bool M2541(int P_0)
	{
		if (P_0 != 0)
		{
			return P_0 != 4;
		}
		return false;
	}

	private void M2542(T0227 P_0, int P_1, Color P_2, Color P_3)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.F2661 == null || P_0.F2664 == null || !P_0.F2664.F2654)
		{
			return;
		}
		Matrix4x4 val = (((Object)(object)P_0.F2663 != (Object)null) ? ((Component)P_0.F2663).transform.localToWorldMatrix : Matrix4x4.TRS(P_0.F2665, Quaternion.identity, Vector3.one));
		float num = P_1 switch
		{
			2 => 0.08f, 
			1 => 0.16f, 
			_ => 0.1f, 
		};
		float num2 = ((P_1 == 1) ? 0.032f : 0.022f);
		for (int i = 0; i < P_0.F2661.Length; i++)
		{
			LineRenderer val2 = P_0.F2661[i];
			if ((Object)(object)val2 == (Object)null)
			{
				continue;
			}
			Vector3[] array = P_0.F2664.F2657[i];
			if (array == null || array.Length != F2584.Length)
			{
				((Renderer)val2).enabled = false;
				continue;
			}
			if (i != 0 && !(UnityEngine.Random.value < 0.72f))
			{
				((Renderer)val2).enabled = false;
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				float num3 = (float)j / (float)(array.Length - 1);
				Vector3 val3 = val.MultiplyPoint3x4(array[j]);
				if (j > 0 && j < array.Length - 1)
				{
					float num4 = Mathf.Sin(num3 * (float)Math.PI);
					val3 += UnityEngine.Random.insideUnitSphere * (num * num4);
				}
				F2584[j] = val3;
			}
			float num5 = ((i == 0) ? 1f : 0.72f);
			val2.widthMultiplier = num2 * num5;
			val2.widthCurve = F2589;
			Color startColor = Color.Lerp(Color.white, P_3, 0.45f);
			startColor.a = 0.85f;
			Color endColor = P_2;
			endColor.a = 0.75f;
			val2.startColor = startColor;
			val2.endColor = endColor;
			val2.SetPositions(F2584);
			((Renderer)val2).enabled = true;
		}
	}

	private void M2543(bool P_0, int P_1, Color P_2)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.WorldColorizerEnabled && config.WorldColEnabled != null && config.WorldColEnabled.Length != 0 && config.WorldColEnabled[0];
		bool flag2 = config.SeasonPreset != 0;
		if (!P_0 || flag || flag2)
		{
			if (F2593)
			{
				M2574(F2580, true, false, false);
				F2593 = false;
				F2592 = -1;
			}
		}
		else
		{
			if (F2593 && F2592 == P_1 && P_1 != 6)
			{
				return;
			}
			if (F2593 && F2592 != P_1 && P_1 != 6)
			{
				M2574(F2580, true, false, false);
			}
			List<ResourceSpawnpoint> list = new List<ResourceSpawnpoint>(4096);
			LevelGround.GatherAllTrees(list);
			for (int i = 0; i < list.Count; i++)
			{
				ResourceSpawnpoint val = list[i];
				if (M2529(val))
				{
					Color val2 = Color.Lerp(P_2, (Color)((P_1 == 0) ? new Color(1f, 0.8f, 0.9f, 1f) : Color.white), (float)(i % 3) * 0.08f);
					M2544(val.model, val2);
					M2544(val.skybox, val2);
				}
			}
			F2593 = true;
			F2592 = P_1;
		}
	}

	private void M2544(Transform P_0, Color P_1)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		F2498.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2498);
		for (int i = 0; i < F2498.Count; i++)
		{
			Renderer val = F2498[i];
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
				if (!((Object)(object)val2 == (Object)null) && !M2530(((Object)val2).name))
				{
					int instanceID = ((Object)val2).GetInstanceID();
					if (!F2580.TryGetValue(instanceID, out var value))
					{
						value = M2573(val2);
						F2580[instanceID] = value;
					}
					if (value.HadColor && val2.HasProperty("_Color"))
					{
						float num = Mathf.Clamp(value.OrigColor.r * 0.299f + value.OrigColor.g * 0.587f + value.OrigColor.b * 0.114f, 0.45f, 1.15f);
						Color val3 = new Color(P_1.r * num, P_1.g * num, P_1.b * num, value.OrigColor.a);
						val2.SetColor("_Color", Color.Lerp(value.OrigColor, val3, 0.8f));
					}
				}
			}
		}
		F2498.Clear();
	}

	private void M2545(T0227 P_0)
	{
		if (P_0?.F2661 == null)
		{
			return;
		}
		for (int i = 0; i < P_0.F2661.Length; i++)
		{
			if ((Object)(object)P_0.F2661[i] != (Object)null)
			{
				((Renderer)P_0.F2661[i]).enabled = false;
			}
		}
	}

	private void ApplyTreeFx(bool P_0, float P_1)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.TreeFxEnabled || !Level.isLoaded || !((Object)(object)Player.LocalPlayer != (Object)null))
		{
			for (int i = 0; i < F2579.Count; i++)
			{
				T0227 t = F2579[i];
				if (t != null)
				{
					t.F2669 = false;
					t.F2662 = null;
					t.F2663 = null;
					if ((Object)(object)t.F2659 != (Object)null)
					{
						t.F2659.Stop(true, (ParticleSystemStopBehavior)0);
					}
					if ((Object)(object)t.F2660 != (Object)null)
					{
						t.F2660.Stop(true, (ParticleSystemStopBehavior)0);
					}
					M2545(t);
				}
			}
			M2543(false, -1, Color.white);
			return;
		}
		int num = Mathf.Clamp(config.TreeFxMode, 0, 6);
		float num2 = Mathf.Clamp(config.TreeFxIntensity, 0.35f, 2f);
		bool flag = F2591 != num;
		M2534(num);
		M2533(num, P_1, out var val, out var val2, out var val3, out var val4);
		M2543(config.TreeFxLeafTint, num, val4);
		Vector3 position = ((Component)Player.LocalPlayer).transform.position;
		if (P_1 >= F2594 || F2579.Count == 0)
		{
			F2594 = P_1 + 0.28f;
			int num3 = 0;
			int wORLD_SIZE = Regions.WORLD_SIZE;
			PlayerInfoEsp.WorldToRegionRange(position, wORLD_SIZE, wORLD_SIZE, 54f, out var num4, out var num5, out var num6, out var num7);
			for (int j = num4; j <= num5; j++)
			{
				for (int k = num6; k <= num7; k++)
				{
					List<ResourceSpawnpoint> treesOrNullInRegion = LevelGround.GetTreesOrNullInRegion((byte)j, (byte)k);
					if (treesOrNullInRegion == null)
					{
						continue;
					}
					for (int l = 0; l < treesOrNullInRegion.Count; l++)
					{
						ResourceSpawnpoint val5 = treesOrNullInRegion[l];
						if (!M2529(val5))
						{
							continue;
						}
						Vector3 val6 = val5.point - position;
						float sqrMagnitude = val6.sqrMagnitude;
						if (sqrMagnitude > 2916f)
						{
							continue;
						}
						if (num3 < 14)
						{
							int num8 = num3++;
							while (num8 > 0 && sqrMagnitude < F2583[num8 - 1])
							{
								F2583[num8] = F2583[num8 - 1];
								F2582[num8] = F2582[num8 - 1];
								num8--;
							}
							F2583[num8] = sqrMagnitude;
							F2582[num8] = val5;
						}
						else if (sqrMagnitude < F2583[13])
						{
							int num9 = 13;
							while (num9 > 0 && sqrMagnitude < F2583[num9 - 1])
							{
								F2583[num9] = F2583[num9 - 1];
								F2582[num9] = F2582[num9 - 1];
								num9--;
							}
							F2583[num9] = sqrMagnitude;
							F2582[num9] = val5;
						}
					}
				}
			}
			int effectLayer = FxTextureLibrary.GetEffectLayer();
			while (F2579.Count < num3)
			{
				F2579.Add(M2535(F2579.Count, effectLayer));
			}
			for (int m = 0; m < F2579.Count; m++)
			{
				T0227 t2 = F2579[m];
				if (!t2.F2669 || t2.F2662 == null)
				{
					continue;
				}
				bool flag2 = false;
				for (int n = 0; n < num3; n++)
				{
					if (F2582[n] == t2.F2662)
					{
						F2582[n] = null;
						flag2 = true;
						break;
					}
				}
				if (!flag2 || t2.F2662.isDead || (Object)(object)t2.F2662.model == (Object)null || !((Component)t2.F2662.model).gameObject.activeInHierarchy)
				{
					t2.F2669 = false;
					t2.F2662 = null;
					t2.F2663 = null;
				}
			}
			for (int num10 = 0; num10 < num3; num10++)
			{
				ResourceSpawnpoint val7 = F2582[num10];
				F2582[num10] = null;
				if (val7 == null)
				{
					continue;
				}
				T0227 t3 = null;
				for (int num11 = 0; num11 < F2579.Count; num11++)
				{
					if (!F2579[num11].F2669)
					{
						t3 = F2579[num11];
						break;
					}
				}
				if (t3 == null)
				{
					break;
				}
				t3.F2669 = true;
				t3.F2662 = val7;
				t3.F2665 = val7.point;
				t3.F2664 = M2537(val7, out t3.F2663, out t3.F2666, out t3.F2667);
				M2540(t3, num, num2, val, val2, val3);
				if (!t3.F2659.isPlaying)
				{
					t3.F2659.Play();
				}
				if (!t3.F2660.isPlaying)
				{
					t3.F2660.Play();
				}
				t3.F2668 = 0f;
			}
		}
		bool flag3 = config.TreeFxBranchArcs && M2541(num);
		for (int num12 = 0; num12 < F2579.Count; num12++)
		{
			T0227 t4 = F2579[num12];
			if (t4 == null || !t4.F2669)
			{
				continue;
			}
			if (t4.F2662 == null || t4.F2662.isDead || (Object)(object)t4.F2662.model == (Object)null || !((Component)t4.F2662.model).gameObject.activeInHierarchy)
			{
				t4.F2669 = false;
				t4.F2662 = null;
				t4.F2663 = null;
				if ((Object)(object)t4.F2659 != (Object)null)
				{
					t4.F2659.Stop(true, (ParticleSystemStopBehavior)1);
				}
				if ((Object)(object)t4.F2660 != (Object)null)
				{
					t4.F2660.Stop(true, (ParticleSystemStopBehavior)1);
				}
				M2545(t4);
				continue;
			}
			if (flag)
			{
				M2540(t4, num, num2, val, val2, val3);
			}
			EmissionModule emission = t4.F2659.emission;
			emission.rateOverTime = (MinMaxCurve)(num switch
			{
				4 => 12f, 
				0 => 15f, 
				_ => 9f, 
			} * num2);
			EmissionModule emission2 = t4.F2660.emission;
			emission2.rateOverTime = (MinMaxCurve)(num switch
			{
				1 => 11f, 
				0 => 8.5f, 
				_ => 5.5f, 
			} * num2);
			if (num == 6)
			{
				MainModule main = t4.F2659.main;
				main.startColor = new MinMaxGradient(val, val2);
				MainModule main2 = t4.F2660.main;
				main2.startColor = (MinMaxGradient)(val3);
			}
			if (flag3)
			{
				if (P_1 >= t4.F2668)
				{
					float num13 = ((num == 1) ? UnityEngine.Random.Range(0.08f, 0.16f) : UnityEngine.Random.Range(0.22f, 0.4f));
					t4.F2668 = P_1 + num13 / Mathf.Max(0.5f, num2 * 0.75f);
					M2542(t4, num, val, val2);
				}
			}
			else
			{
				M2545(t4);
			}
		}
	}

	private void M2547()
	{
		if ((Object)(object)F2585 != (Object)null)
		{
			Object.Destroy((Object)(object)F2585);
			F2585 = null;
		}
		if ((Object)(object)F2586 != (Object)null)
		{
			Object.Destroy((Object)(object)F2586);
			F2586 = null;
		}
		if ((Object)(object)F2587 != (Object)null)
		{
			Object.Destroy((Object)(object)F2587);
			F2587 = null;
		}
		F2591 = -1;
	}

	private void M2548()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		M2543(false, -1, Color.white);
		F2581.Clear();
		for (int i = 0; i < F2579.Count; i++)
		{
			T0227 t = F2579[i];
			if ((Object)(object)t?.F2658 != (Object)null)
			{
				Object.Destroy((Object)(object)t.F2658);
			}
		}
		F2579.Clear();
		M2547();
	}

	private Mesh M2549()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2526 != (Object)null)
		{
			return F2526;
		}
		Mesh val = new Mesh
		{
			name = "__thojyy_precip_quad",
			hideFlags = (HideFlags)61
		};
		val.vertices = new Vector3[8]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f),
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f)
		};
		val.uv = new Vector2[8]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f),
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f)
		};
		val.normals = new Vector3[8]
		{
			Vector3.back,
			Vector3.back,
			Vector3.back,
			Vector3.back,
			Vector3.forward,
			Vector3.forward,
			Vector3.forward,
			Vector3.forward
		};
		val.triangles = new int[12]
		{
			0, 1, 2, 0, 2, 3, 4, 5, 6, 4,
			6, 7
		};
		val.RecalculateBounds();
		F2526 = val;
		return F2526;
	}

	private static Vector3 M2550(Camera P_0, int P_1, Vector3 P_2, bool P_3)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)P_0).transform.position;
		switch (P_1)
		{
		case 0:
		case 3:
			if (!P_3)
			{
				return position + P_2 * 5f + Vector3.up * 10.5f;
			}
			return position + P_2 * 5f + Vector3.up * 2.5f;
		case 1:
			return position + P_2 * 5.5f + Vector3.up * 0.4f;
		case 2:
			return position + P_2 * 4.5f + Vector3.up * 2.2f;
		default:
			if (!P_3)
			{
				return position + P_2 * 6f + Vector3.up * 13.5f;
			}
			return position;
		}
	}

	private void ApplyCustomPrecipitation(bool P_0)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.CustomPrecipitation)
		{
			M2555();
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		int num = Mathf.Clamp(config.PrecipitationStyle, 0, 6);
		Vector3 val = Vector3.ProjectOnPlane(((Component)instance).transform.forward, Vector3.up);
		if (val.sqrMagnitude < 0.001f)
		{
			val = Vector3.forward;
		}
		val.Normalize();
		if ((Object)(object)F2518 == (Object)null || F2528 != num)
		{
			M2552(num, instance, val);
			F2510 = -1;
		}
		float num2 = Mathf.Clamp(config.PrecipitationDensity, 0.25f, 2.5f);
		float num3 = (config.WindControl ? Mathf.Clamp(config.WindStrength * 0.55f, 0.3f, 3.2f) : 1f);
		bool flag = F2510 != num || Mathf.Abs(F2511 - num2) > 0.002f || Mathf.Abs(F2512 - num3) > 0.002f;
		if ((Object)(object)F2518 != (Object)null && (Object)(object)F2519 != (Object)null)
		{
			F2518.transform.position = M2550(instance, num, val, false);
			if (flag)
			{
				F2518.transform.rotation = Quaternion.identity;
				EmissionModule emission = F2519.emission;
				float num4 = ((num >= 4) ? 320f : (num switch
				{
					0 => 110f, 
					3 => 190f, 
					_ => 90f, 
				}));
				emission.rateOverTime = (MinMaxCurve)(num4 * num2);
				VelocityOverLifetimeModule velocityOverLifetime = F2519.velocityOverLifetime;
				if (num == 0)
				{
					velocityOverLifetime.x = new MinMaxCurve(1.4f * num3, 3f * num3);
					velocityOverLifetime.z = new MinMaxCurve(0.4f * num3, 1.3f * num3);
				}
				else if (num == 3)
				{
					velocityOverLifetime.x = new MinMaxCurve(3.4f * num3, 6.4f * num3);
					velocityOverLifetime.z = new MinMaxCurve(1.2f * num3, 2.8f * num3);
				}
				else if (num >= 4)
				{
					velocityOverLifetime.x = new MinMaxCurve(2.2f * num3, 3.4f * num3);
					velocityOverLifetime.z = new MinMaxCurve(0.8f * num3, 1.6f * num3);
				}
			}
		}
		if ((Object)(object)F2522 != (Object)null && (Object)(object)F2523 != (Object)null)
		{
			F2522.transform.position = M2550(instance, num, val, true);
			if (num >= 4)
			{
				float num5 = 36f * num2;
				F2527 = Mathf.Min(F2527 + num5 * Time.deltaTime, 2.5f);
				int num6 = Mathf.Min((int)F2527, 2);
				if (num6 > 0)
				{
					F2527 -= num6;
					Vector3 position = ((Component)instance).transform.position;
					Vector3 val2 = Vector3.Cross(Vector3.up, val);
					Vector3 normalized = val2.normalized;
					RaycastHit val3 = default;
					for (int i = 0; i < num6; i++)
					{
						float num7 = UnityEngine.Random.Range(-6f, 22f);
						float num8 = UnityEngine.Random.Range(-15f, 15f);
						if (Physics.Raycast(position + val * num7 + normalized * num8 + Vector3.up * 22f, Vector3.down, out val3, 38f, 470908928, (QueryTriggerInteraction)1) && val3.normal.y > 0.72f && val3.point.y >= position.y - 12f && val3.point.y <= position.y + 8f)
						{
							EmitParams val4 = default;
							val4.position = val3.point + val3.normal * 0.045f;
							val4.velocity = Vector3.zero;
							val4.startSize = UnityEngine.Random.Range(0.24f, 0.56f);
							val4.startLifetime = UnityEngine.Random.Range(0.28f, 0.46f);
							val4.rotation = UnityEngine.Random.Range(0f, 360f);
							EmitParams val5 = val4;
							switch (num)
							{
							case 4:
								val5.startColor = ((UnityEngine.Random.value > 0.45f) ? new Color32((byte)50, (byte)238, byte.MaxValue, (byte)220) : new Color32((byte)226, (byte)86, byte.MaxValue, (byte)210));
								break;
							case 5:
								val5.startColor = ((UnityEngine.Random.value > 0.4f) ? new Color32((byte)95, byte.MaxValue, (byte)110, (byte)220) : new Color32((byte)186, byte.MaxValue, (byte)64, (byte)210));
								break;
							default:
								val5.startColor = new Color32((byte)205, (byte)226, (byte)250, (byte)175);
								break;
							}
							F2523.Emit(val5, 1);
						}
					}
				}
			}
			else if (flag)
			{
				F2522.transform.rotation = Quaternion.identity;
				EmissionModule emission2 = F2523.emission;
				emission2.rateOverTime = (MinMaxCurve)(num switch
				{
					0 => 34f, 
					3 => 65f, 
					_ => 28f, 
				} * num2);
			}
		}
		if (flag)
		{
			F2510 = num;
			F2511 = num2;
			F2512 = num3;
		}
	}

	private void M2552(int P_0, Camera P_1, Vector3 P_2)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Expected Obj, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Expected Obj, but got Unknown
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Expected Obj, but got Unknown
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dff: Unknown result type (might be due to invalid IL or missing references)
		M2555();
		F2528 = P_0;
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		Texture2D val = P_0 switch
		{
			3 => FxTextureLibrary.CrispSnowFlake, 
			2 => FxTextureLibrary.StarGlint, 
			1 => FxTextureLibrary.FlareSoft, 
			0 => FxTextureLibrary.CrispSakuraPetal, 
			_ => FxTextureLibrary.CrispRainNeedle, 
		};
		bool flag = P_0 == 0 || P_0 == 3;
		F2521 = (flag ? FxTextureLibrary.CreateAlphaMaterial(val, Color.white, 3095) : FxTextureLibrary.CreateAdditiveMaterial(val, Color.white));
		F2518 = new GameObject("__thojyy_precip")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		F2518.transform.position = M2550(P_1, P_0, P_2, false);
		F2518.transform.rotation = Quaternion.identity;
		F2519 = FxTextureLibrary.AddParticleSystem(F2518, F2521, (ParticleSystemSimulationSpace)1, 1100);
		F2520 = F2518.GetComponent<ParticleSystemRenderer>();
		MainModule main = F2519.main;
		main.loop = true;
		ShapeModule shape = F2519.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)5;
		shape.randomDirectionAmount = ((P_0 >= 4) ? 0f : 1f);
		ColorOverLifetimeModule colorOverLifetime = F2519.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val2 = new Gradient();
		NoiseModule noise = F2519.noise;
		RotationOverLifetimeModule rotationOverLifetime = F2519.rotationOverLifetime;
		VelocityOverLifetimeModule velocityOverLifetime = F2519.velocityOverLifetime;
		SizeOverLifetimeModule sizeOverLifetime = F2519.sizeOverLifetime;
		CollisionModule collision = F2519.collision;
		if (P_0 == 0)
		{
			shape.scale = new Vector3(36f, 6f, 30f);
			main.startColor = new MinMaxGradient(new Color(1f, 0.9f, 0.95f, 0.96f), new Color(1f, 0.66f, 0.83f, 0.92f));
			main.startLifetime = new MinMaxCurve(5.2f, 7.6f);
			main.startSpeed = new MinMaxCurve(0.25f, 0.65f);
			main.startSize = new MinMaxCurve(0.14f, 0.25f);
			main.gravityModifier = (MinMaxCurve)(0f);
			main.startRotation3D = true;
			main.startRotationX = new MinMaxCurve(0f, (float)Math.PI * 2f);
			main.startRotationY = new MinMaxCurve(0f, (float)Math.PI * 2f);
			main.startRotationZ = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
			velocityOverLifetime.x = new MinMaxCurve(1.4f, 3f);
			velocityOverLifetime.y = new MinMaxCurve(-2.7f, -1.7f);
			velocityOverLifetime.z = new MinMaxCurve(0.4f, 1.3f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.separateAxes = true;
			rotationOverLifetime.x = new MinMaxCurve(-2.2f, 2.2f);
			rotationOverLifetime.y = new MinMaxCurve(-2.6f, 2.6f);
			rotationOverLifetime.z = new MinMaxCurve(-1.8f, 1.8f);
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(1.45f);
			noise.frequency = 0.36f;
			noise.scrollSpeed = (MinMaxCurve)(0.3f);
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe[4]
			{
				new Keyframe(0f, 0.35f),
				new Keyframe(0.12f, 1f),
				new Keyframe(0.84f, 0.96f),
				new Keyframe(1f, 0.25f)
			}));
			val2.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(new Color(1f, 0.88f, 0.94f), 0.7f),
				new GradientColorKey(new Color(1f, 0.74f, 0.86f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.95f, 0.14f),
				new GradientAlphaKey(0.92f, 0.8f),
				new GradientAlphaKey(0f, 1f)
			});
			collision.enabled = false;
			F2520.renderMode = (ParticleSystemRenderMode)4;
			F2520.mesh = M2549();
			F2520.alignment = (ParticleSystemRenderSpace)2;
			M2553(effectLayer, P_1, P_2, P_0);
		}
		else if (P_0 == 1)
		{
			shape.scale = new Vector3(32f, 4f, 28f);
			main.startColor = new MinMaxGradient(new Color(1f, 0.84f, 0.38f, 0.96f), new Color(1f, 0.4f, 0.08f, 0.92f));
			main.startLifetime = new MinMaxCurve(3.4f, 5.4f);
			main.startSpeed = new MinMaxCurve(0.2f, 0.6f);
			main.startSize = new MinMaxCurve(0.06f, 0.16f);
			main.gravityModifier = (MinMaxCurve)(0f);
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
			velocityOverLifetime.x = new MinMaxCurve(-0.9f, 1.3f);
			velocityOverLifetime.y = new MinMaxCurve(1.8f, 3.8f);
			velocityOverLifetime.z = new MinMaxCurve(-0.9f, 1.3f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(-2.2f, 2.2f);
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(2.1f);
			noise.frequency = 0.58f;
			noise.scrollSpeed = (MinMaxCurve)(0.7f);
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe[4]
			{
				new Keyframe(0f, 0.3f),
				new Keyframe(0.2f, 1f),
				new Keyframe(0.65f, 0.75f),
				new Keyframe(1f, 0.05f)
			}));
			val2.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.92f, 0.52f), 0f),
				new GradientColorKey(new Color(1f, 0.38f, 0.06f), 0.52f),
				new GradientColorKey(new Color(0.62f, 0.08f, 0.02f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.98f, 0.15f),
				new GradientAlphaKey(0.84f, 0.72f),
				new GradientAlphaKey(0f, 1f)
			});
			F2520.renderMode = (ParticleSystemRenderMode)0;
			M2553(effectLayer, P_1, P_2, P_0);
		}
		else if (P_0 == 2)
		{
			shape.scale = new Vector3(30f, 12f, 26f);
			main.startColor = new MinMaxGradient(new Color(1f, 0.88f, 0.44f, 0.96f), new Color(0.76f, 0.86f, 1f, 0.92f));
			main.startLifetime = new MinMaxCurve(3.8f, 5.8f);
			main.startSpeed = new MinMaxCurve(0.08f, 0.35f);
			main.startSize = new MinMaxCurve(0.11f, 0.25f);
			main.gravityModifier = (MinMaxCurve)(0f);
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
			velocityOverLifetime.x = new MinMaxCurve(-0.35f, 0.45f);
			velocityOverLifetime.y = new MinMaxCurve(-0.2f, 0.35f);
			velocityOverLifetime.z = new MinMaxCurve(-0.35f, 0.45f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(-1.2f, 1.2f);
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(0.85f);
			noise.frequency = 0.42f;
			noise.scrollSpeed = (MinMaxCurve)(0.25f);
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe[5]
			{
				new Keyframe(0f, 0.1f),
				new Keyframe(0.24f, 1f),
				new Keyframe(0.5f, 0.48f),
				new Keyframe(0.76f, 1.05f),
				new Keyframe(1f, 0.08f)
			}));
			val2.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.94f, 0.65f), 0f),
				new GradientColorKey(new Color(0.88f, 0.82f, 1f), 0.55f),
				new GradientColorKey(new Color(1f, 0.8f, 0.36f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(1f, 0.18f),
				new GradientAlphaKey(0.92f, 0.78f),
				new GradientAlphaKey(0f, 1f)
			});
			F2520.renderMode = (ParticleSystemRenderMode)0;
			M2553(effectLayer, P_1, P_2, P_0);
		}
		else if (P_0 == 3)
		{
			shape.scale = new Vector3(36f, 6f, 30f);
			main.startColor = new MinMaxGradient(new Color(0.95f, 0.98f, 1f, 0.94f), new Color(0.78f, 0.9f, 1f, 0.88f));
			main.startLifetime = new MinMaxCurve(3.8f, 5.6f);
			main.startSpeed = new MinMaxCurve(0.4f, 0.9f);
			main.startSize = new MinMaxCurve(0.11f, 0.21f);
			main.gravityModifier = (MinMaxCurve)(0f);
			main.startRotation3D = true;
			main.startRotationX = new MinMaxCurve(0f, (float)Math.PI * 2f);
			main.startRotationY = new MinMaxCurve(0f, (float)Math.PI * 2f);
			main.startRotationZ = new MinMaxCurve(0f, (float)Math.PI * 2f);
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
			velocityOverLifetime.x = new MinMaxCurve(3.4f, 6.4f);
			velocityOverLifetime.y = new MinMaxCurve(-4.6f, -3.1f);
			velocityOverLifetime.z = new MinMaxCurve(1.2f, 2.8f);
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.separateAxes = true;
			rotationOverLifetime.x = new MinMaxCurve(-2f, 2f);
			rotationOverLifetime.y = new MinMaxCurve(-2f, 2f);
			rotationOverLifetime.z = new MinMaxCurve(-2.8f, 2.8f);
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(1.65f);
			noise.frequency = 0.55f;
			noise.scrollSpeed = (MinMaxCurve)(0.85f);
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(new Color(0.84f, 0.94f, 1f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.94f, 0.14f),
				new GradientAlphaKey(0.88f, 0.82f),
				new GradientAlphaKey(0f, 1f)
			});
			collision.enabled = false;
			F2520.renderMode = (ParticleSystemRenderMode)4;
			F2520.mesh = M2549();
			F2520.alignment = (ParticleSystemRenderSpace)2;
			M2553(effectLayer, P_1, P_2, P_0);
		}
		else
		{
			Color val3 = P_0 switch
			{
				5 => new Color(0.3f, 1f, 0.36f, 0.84f), 
				4 => new Color(0.2f, 0.94f, 1f, 0.84f), 
				_ => new Color(0.68f, 0.82f, 0.98f, 0.58f), 
			};
			Color val4 = P_0 switch
			{
				5 => new Color(0.72f, 1f, 0.2f, 0.8f), 
				4 => new Color(0.88f, 0.32f, 1f, 0.8f), 
				_ => new Color(0.86f, 0.94f, 1f, 0.5f), 
			};
			shape.scale = new Vector3(34f, 5f, 28f);
			main.startColor = new MinMaxGradient(val3, val4);
			main.startLifetime = new MinMaxCurve(0.85f, 1.18f);
			main.startSpeed = (MinMaxCurve)(0f);
			main.startSize = new MinMaxCurve(0.055f, 0.095f);
			main.gravityModifier = (MinMaxCurve)(0f);
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
			velocityOverLifetime.x = new MinMaxCurve(2.2f, 3.4f);
			velocityOverLifetime.y = new MinMaxCurve(-27f, -21f);
			velocityOverLifetime.z = new MinMaxCurve(0.8f, 1.6f);
			noise.enabled = false;
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(val3, 0f),
				new GradientColorKey(val4, 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(1f, 0.08f),
				new GradientAlphaKey(0.88f, 0.85f),
				new GradientAlphaKey(0f, 1f)
			});
			collision.enabled = false;
			F2520.renderMode = (ParticleSystemRenderMode)1;
			F2520.lengthScale = 3.2f;
			F2520.velocityScale = 0.042f;
			M2554(effectLayer, P_1, P_2, P_0);
		}
		colorOverLifetime.color = new MinMaxGradient(val2);
		F2519.Play();
		F2519.Simulate((P_0 >= 4) ? 0.65f : 2.6f, true, false);
		F2519.Play();
	}

	private void M2553(int P_0, Camera P_1, Vector3 P_2, int P_3)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = ((P_3 == 1 || P_3 == 3) ? FxTextureLibrary.SmokeWisp : FxTextureLibrary.FlareSoft);
		F2525 = FxTextureLibrary.CreateAdditiveMaterial(val, Color.white, 3142);
		F2522 = new GameObject("__thojyy_precip_aux")
		{
			hideFlags = (HideFlags)61,
			layer = P_0
		};
		F2522.transform.position = M2550(P_1, P_3, P_2, true);
		F2522.transform.rotation = Quaternion.identity;
		F2523 = FxTextureLibrary.AddParticleSystem(F2522, F2525, (ParticleSystemSimulationSpace)1, 260);
		F2524 = F2522.GetComponent<ParticleSystemRenderer>();
		F2524.renderMode = (ParticleSystemRenderMode)0;
		MainModule main = F2523.main;
		main.loop = true;
		ShapeModule shape = F2523.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)5;
		shape.scale = new Vector3(28f, 9f, 24f);
		VelocityOverLifetimeModule velocityOverLifetime = F2523.velocityOverLifetime;
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
		ColorOverLifetimeModule colorOverLifetime = F2523.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val2 = new Gradient();
		switch (P_3)
		{
		case 0:
			main.startColor = new MinMaxGradient(new Color(1f, 0.78f, 0.9f, 0.42f), new Color(1f, 0.9f, 0.72f, 0.36f));
			main.startLifetime = new MinMaxCurve(3f, 4.6f);
			main.startSpeed = new MinMaxCurve(0.05f, 0.25f);
			main.startSize = new MinMaxCurve(0.06f, 0.14f);
			velocityOverLifetime.x = new MinMaxCurve(0.6f, 1.4f);
			velocityOverLifetime.y = new MinMaxCurve(-0.55f, -0.15f);
			velocityOverLifetime.z = new MinMaxCurve(0.2f, 0.6f);
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(new Color(1f, 0.85f, 0.92f), 0f),
				new GradientColorKey(new Color(1f, 0.92f, 0.78f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.45f, 0.25f),
				new GradientAlphaKey(0f, 1f)
			});
			break;
		case 1:
			main.startColor = new MinMaxGradient(new Color(1f, 0.45f, 0.12f, 0.16f), new Color(0.85f, 0.24f, 0.06f, 0.12f));
			main.startLifetime = new MinMaxCurve(2.6f, 4.2f);
			main.startSpeed = new MinMaxCurve(0.1f, 0.4f);
			main.startSize = new MinMaxCurve(0.55f, 1.25f);
			velocityOverLifetime.x = new MinMaxCurve(-0.4f, 0.5f);
			velocityOverLifetime.y = new MinMaxCurve(0.9f, 1.9f);
			velocityOverLifetime.z = new MinMaxCurve(-0.4f, 0.5f);
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(new Color(1f, 0.5f, 0.16f), 0f),
				new GradientColorKey(new Color(0.55f, 0.12f, 0.04f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.18f, 0.25f),
				new GradientAlphaKey(0f, 1f)
			});
			break;
		case 2:
			main.startColor = new MinMaxGradient(new Color(0.75f, 0.82f, 1f, 0.26f), new Color(1f, 0.84f, 0.52f, 0.24f));
			main.startLifetime = new MinMaxCurve(3.4f, 5.2f);
			main.startSpeed = new MinMaxCurve(0.05f, 0.2f);
			main.startSize = new MinMaxCurve(0.14f, 0.3f);
			velocityOverLifetime.x = new MinMaxCurve(-0.2f, 0.2f);
			velocityOverLifetime.y = new MinMaxCurve(-0.12f, 0.18f);
			velocityOverLifetime.z = new MinMaxCurve(-0.2f, 0.2f);
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(new Color(0.82f, 0.88f, 1f), 0f),
				new GradientColorKey(new Color(1f, 0.86f, 0.56f), 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.28f, 0.3f),
				new GradientAlphaKey(0f, 1f)
			});
			break;
		default:
			main.startColor = new MinMaxGradient(new Color(0.82f, 0.92f, 1f, 0.12f), new Color(0.92f, 0.97f, 1f, 0.1f));
			main.startLifetime = new MinMaxCurve(2.2f, 3.4f);
			main.startSpeed = new MinMaxCurve(0.2f, 0.6f);
			main.startSize = new MinMaxCurve(1.4f, 2.8f);
			velocityOverLifetime.x = new MinMaxCurve(3.5f, 6f);
			velocityOverLifetime.y = new MinMaxCurve(-1.4f, -0.5f);
			velocityOverLifetime.z = new MinMaxCurve(1.2f, 2.4f);
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(new Color(0.86f, 0.94f, 1f), 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.14f, 0.25f),
				new GradientAlphaKey(0f, 1f)
			});
			break;
		}
		colorOverLifetime.color = new MinMaxGradient(val2);
		F2523.Play();
		F2523.Simulate(1.6f, true, false);
		F2523.Play();
	}

	private void M2554(int P_0, Camera P_1, Vector3 P_2, int P_3)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		F2525 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.CrispRainRipple, Color.white, 3144);
		F2522 = new GameObject("__thojyy_precip_ripples")
		{
			hideFlags = (HideFlags)61,
			layer = P_0
		};
		F2522.transform.position = ((Component)P_1).transform.position;
		F2522.transform.rotation = Quaternion.identity;
		F2523 = FxTextureLibrary.AddParticleSystem(F2522, F2525, (ParticleSystemSimulationSpace)1, 320);
		F2524 = F2522.GetComponent<ParticleSystemRenderer>();
		F2524.renderMode = (ParticleSystemRenderMode)2;
		MainModule main = F2523.main;
		main.loop = true;
		main.startSpeed = (MinMaxCurve)(0f);
		EmissionModule emission = F2523.emission;
		emission.enabled = false;
		SizeOverLifetimeModule sizeOverLifetime = F2523.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, new AnimationCurve(new Keyframe[3]
		{
			new Keyframe(0f, 0.16f),
			new Keyframe(0.55f, 0.85f),
			new Keyframe(1f, 1.3f)
		}));
		ColorOverLifetimeModule colorOverLifetime = F2523.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val = new Gradient();
		val.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.92f, 0.12f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val);
		F2523.Play();
	}

	private void M2555()
	{
		if ((Object)(object)F2518 != (Object)null)
		{
			Object.Destroy((Object)(object)F2518);
			F2518 = null;
			F2519 = null;
			F2520 = null;
		}
		if ((Object)(object)F2521 != (Object)null)
		{
			Object.Destroy((Object)(object)F2521);
			F2521 = null;
		}
		if ((Object)(object)F2522 != (Object)null)
		{
			Object.Destroy((Object)(object)F2522);
			F2522 = null;
			F2523 = null;
			F2524 = null;
		}
		if ((Object)(object)F2525 != (Object)null)
		{
			Object.Destroy((Object)(object)F2525);
			F2525 = null;
		}
		F2527 = 0f;
		F2528 = -1;
	}

	private object M2556()
	{
		if (!F2533)
		{
			F2533 = true;
			F2534 = typeof(LevelLighting).GetProperty("windZone", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2535 = typeof(LevelLighting).GetField("windZone", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		object obj;
		if (F2534 != null)
		{
			obj = F2534.GetValue(null, null);
		}
		else
		{
			obj = ((F2535 != null) ? F2535.GetValue(null) : null);
		}
		if (obj != null && F2536 == null)
		{
			Type type = obj.GetType();
			F2536 = type.GetProperty("windMain");
			F2537 = type.GetProperty("windTurbulence");
		}
		return obj;
	}

	private void M2557(float P_0, float? P_1)
	{
		try
		{
			object obj = M2556();
			if (obj != null)
			{
				F2536?.SetValue(obj, P_0, null);
				if (P_1.HasValue)
				{
					F2537?.SetValue(obj, P_1.Value, null);
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyWind(bool P_0, float P_1)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.WindControl)
		{
			if (F2529)
			{
				M2557(F2530, 0.2f);
				if (F2532)
				{
					Shader.SetGlobalVector("_Wind", F2531);
				}
				F2529 = false;
				F2532 = false;
			}
			return;
		}
		if (!F2529)
		{
			F2530 = 0.25f;
			try
			{
				object obj = M2556();
				if (obj != null && F2536 != null)
				{
					F2530 = (float)(F2536.GetValue(obj, null) ?? ((object)0.25f));
				}
			}
			catch
			{
			}
			F2531 = Shader.GetGlobalVector("_Wind");
			F2529 = true;
			F2538 = 0f;
		}
		float num = Mathf.Clamp(config.WindStrength, 0.2f, 8f);
		float num2 = Mathf.Sin(P_1 * 2.1f) * 0.35f + 1f;
		if (P_1 >= F2538)
		{
			F2538 = P_1 + 0.08f;
			M2557(num * 1.45f * num2, num * 0.65f);
		}
		Shader.SetGlobalVector("_Wind", new Vector4(num * 0.65f * num2, 0.1f * num, num * 0.4f * num2, num * 0.45f));
		F2532 = true;
	}

	private Light[] M2559()
	{
		if (F2516 == null)
		{
			F2516 = Object.FindObjectsOfType<Light>();
		}
		return F2516;
	}

	private MeshRenderer[] M2560()
	{
		if (F2515 == null)
		{
			F2515 = Object.FindObjectsOfType<MeshRenderer>();
		}
		return F2515;
	}

	private void ApplyMapBlackout(bool P_0)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.MapBlackout)
		{
			if (!F2541)
			{
				return;
			}
			if (!config.IsActive || !config.RemoverMaster || !config.RemCloudsAndLights)
			{
				Light[] array = M2559();
				foreach (Light val in array)
				{
					if (!((Object)(object)val == (Object)null) && F2539.TryGetValue(((Object)val).GetInstanceID(), out var value))
					{
						((Behaviour)val).enabled = value;
					}
				}
			}
			F2539.Clear();
			M2574(F2540, false, true, false);
			if (F2542)
			{
				if (!config.Fullbright && !config.WorldAmbientOverride && !config.SilentHillMode)
				{
					RenderSettings.ambientLight = F2543;
				}
				F2542 = false;
			}
			F2541 = false;
			return;
		}
		if (!F2541)
		{
			F2541 = true;
			Light[] array2 = (F2516 = Object.FindObjectsOfType<Light>());
			foreach (Light val2 in array2)
			{
				if (!((Object)(object)val2 == (Object)null) && (int)val2.type != 1 && !((Object)((Component)val2).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal))
				{
					int instanceID = ((Object)val2).GetInstanceID();
					if (!F2539.ContainsKey(instanceID))
					{
						F2539[instanceID] = ((Behaviour)val2).enabled;
					}
					if (((Behaviour)val2).enabled)
					{
						((Behaviour)val2).enabled = false;
					}
				}
			}
			if (!config.CyberpunkNeon)
			{
				MeshRenderer[] array3 = M2560();
				foreach (MeshRenderer val3 in array3)
				{
					if ((Object)(object)val3 == (Object)null || ((Object)((Component)val3).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal))
					{
						continue;
					}
					Material[] sharedMaterials = ((Renderer)val3).sharedMaterials;
					if (sharedMaterials == null)
					{
						continue;
					}
					foreach (Material val4 in sharedMaterials)
					{
						if (!((Object)(object)val4 == (Object)null) && val4.HasProperty("_EmissionColor"))
						{
							int instanceID2 = ((Object)val4).GetInstanceID();
							if (!F2540.ContainsKey(instanceID2))
							{
								F2540[instanceID2] = M2573(val4);
							}
							val4.SetColor("_EmissionColor", Color.black);
							val4.DisableKeyword("_EMISSION");
						}
					}
				}
			}
		}
		if (!config.Fullbright && !config.WorldAmbientOverride && !config.SilentHillMode)
		{
			if (!F2542)
			{
				F2543 = RenderSettings.ambientLight;
				F2542 = true;
			}
			RenderSettings.ambientLight = new Color(0.03f, 0.035f, 0.05f, 1f);
		}
	}

	private void M2562(bool P_0, float P_1)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.SilentHillMode)
		{
			if (F2553)
			{
				RenderSettings.fog = F2554;
				RenderSettings.fogMode = F2555;
				RenderSettings.fogColor = F2556;
				RenderSettings.fogDensity = F2557;
				RenderSettings.ambientMode = F2558;
				RenderSettings.ambientLight = F2559;
				F2553 = false;
				try
				{
					LevelLighting.updateLighting();
				}
				catch
				{
				}
			}
			if ((Object)(object)F2561 != (Object)null && F2561.isPlaying)
			{
				F2561.Stop();
			}
			return;
		}
		if (!F2553)
		{
			F2554 = RenderSettings.fog;
			F2555 = RenderSettings.fogMode;
			F2556 = RenderSettings.fogColor;
			F2557 = RenderSettings.fogDensity;
			F2558 = RenderSettings.ambientMode;
			F2559 = RenderSettings.ambientLight;
			F2553 = true;
		}
		RenderSettings.fog = true;
		RenderSettings.fogMode = (FogMode)3;
		RenderSettings.fogColor = new Color(0.38f, 0.39f, 0.42f, 1f);
		RenderSettings.fogDensity = 0.045f;
		RenderSettings.ambientMode = (AmbientMode)3;
		RenderSettings.ambientLight = new Color(0.24f, 0.25f, 0.27f, 1f);
		Shader.SetGlobalFloat("_AtmosphericFog", 0f);
		if (P_1 >= F2563)
		{
			F2563 = P_1 + 24f;
			M2563();
		}
	}

	private void M2563()
	{
		M2564();
		if ((Object)(object)F2561 != (Object)null && (Object)(object)F2562 != (Object)null && !F2561.isPlaying)
		{
			F2561.volume = 0.16f;
			F2561.PlayOneShot(F2562);
		}
	}

	private void M2564()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if ((Object)(object)F2561 == (Object)null)
		{
			F2560 = new GameObject("__thojyy_sh_siren")
			{
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F2560);
			F2561 = F2560.AddComponent<AudioSource>();
			F2561.spatialBlend = 0f;
			F2561.playOnAwake = false;
		}
		if ((Object)(object)F2562 == (Object)null)
		{
			int num = Mathf.RoundToInt(73600f);
			float[] array = new float[num];
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				float num3 = (float)i / (float)num;
				float num4 = ((num3 < 0.45f) ? Mathf.Lerp(190f, 345f, num3 / 0.45f) : Mathf.Lerp(345f, 175f, (num3 - 0.45f) / 0.55f));
				num2 += (float)Math.PI * 2f * num4 / 16000f;
				float num5 = Mathf.Sin(Mathf.Min(1f, num3 * 6f) * (float)Math.PI * 0.5f) * Mathf.Sin(Mathf.Min(1f, (1f - num3) * 5f) * (float)Math.PI * 0.5f);
				array[i] = Mathf.Clamp((Mathf.Sin(num2) * 0.7f + Mathf.Sin(num2 * 1.5f) * 0.25f) * num5 * 0.45f, -0.8f, 0.8f);
			}
			F2562 = AudioClip.Create("thojyy_sh_siren", num, 1, 16000, false);
			F2562.SetData(array, 0);
		}
	}

	private void M2565()
	{
		if (!F2548)
		{
			F2548 = true;
			F2544 = typeof(LevelLighting).GetField("puddles", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			Type type = F2544?.FieldType;
			if (type != null)
			{
				F2545 = type.GetField("Water_Level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				F2546 = type.GetField("Intensity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				F2547 = type.GetField("isRaining", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
		}
	}

	private static bool M2566(string P_0, string P_1)
	{
		if (!M2567(P_0, "Glass", "Window", "Sign", "Neon", "Lamp", "Light", "Screen", "Billboard", "Poster", "Vending", "Arcade", "Trim", "Stripe", "Metal", "Chrome"))
		{
			return M2567(P_1, "Sign", "Billboard", "Lamp", "Streetlight", "Traffic", "Vending", "ATM", "Arcade", "Neon", "Poster", "Antenna", "Tower");
		}
		return true;
	}

	private static bool M2567(string P_0, params string[] P_1)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		for (int i = 0; i < P_1.Length; i++)
		{
			if (P_0.IndexOf(P_1[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private void ApplyCyberpunkNeon(bool P_0)
	{
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.CyberpunkNeon)
		{
			if (F2500)
			{
				M2574(F2496, true, true, false);
				F2500 = false;
				F2501 = false;
				F2502 = -1f;
			}
			return;
		}
		float num = Mathf.Clamp(config.CyberpunkIntensity, 0.2f, 3f);
		if (F2500 && Mathf.Abs(F2502 - num) < 0.01f)
		{
			return;
		}
		F2500 = true;
		F2502 = num;
		if (!F2501)
		{
			F2501 = true;
			List<LevelObject>[,] objects = LevelObjects.objects;
			if (objects != null)
			{
				int length = objects.GetLength(0);
				int length2 = objects.GetLength(1);
				for (int i = 0; i < length; i++)
				{
					for (int j = 0; j < length2; j++)
					{
						List<LevelObject> list = objects[i, j];
						if (list == null)
						{
							continue;
						}
						for (int k = 0; k < list.Count; k++)
						{
							LevelObject val = list[k];
							if (val != null)
							{
								M2569(val.transform);
								M2569(val.skybox);
							}
						}
					}
				}
			}
			MeshRenderer[] array = M2560();
			foreach (MeshRenderer val2 in array)
			{
				if (!((Object)(object)val2 == (Object)null) && !((Object)((Component)val2).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal))
				{
					M2570((Renderer)(object)val2);
				}
			}
		}
		bool flag = !config.WorldColorizerEnabled || !config.AnyWorldColorEnabled();
		foreach (KeyValuePair<int, T0224> item in F2496)
		{
			int key = item.Key;
			T0224 value = item.Value;
			Material mat = value.Mat;
			if (!((Object)(object)mat == (Object)null))
			{
				Color val3 = (Math.Abs(key) % 3) switch
				{
					1 => new Color(1f, 0.16f, 0.74f), 
					0 => new Color(0.1f, 0.94f, 1f), 
					_ => new Color(0.62f, 0.28f, 1f), 
				};
				if (value.HadEmission)
				{
					mat.EnableKeyword("_EMISSION");
					mat.SetColor("_EmissionColor", val3 * (num * 1.15f));
				}
				if (value.HadColor & flag)
				{
					mat.SetColor("_Color", Color.Lerp(value.OrigColor, val3, Mathf.Clamp01(0.45f * num)));
				}
			}
		}
	}

	private void M2569(Transform P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			F2498.Clear();
			((Component)P_0).GetComponentsInChildren<Renderer>(true, F2498);
			for (int i = 0; i < F2498.Count; i++)
			{
				M2570(F2498[i]);
			}
		}
	}

	private void M2570(Renderer P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		string text = ((Object)((Component)P_0).gameObject).name ?? "";
		if (text.StartsWith("__thojyy_", StringComparison.Ordinal))
		{
			return;
		}
		Material[] sharedMaterials = P_0.sharedMaterials;
		if (sharedMaterials == null)
		{
			return;
		}
		foreach (Material val in sharedMaterials)
		{
			if (!((Object)(object)val == (Object)null))
			{
				int instanceID = ((Object)val).GetInstanceID();
				if (!F2496.ContainsKey(instanceID) && M2566(((Object)val).name ?? "", text))
				{
					F2496[instanceID] = M2573(val);
				}
			}
		}
	}

	private void ApplyWetRoads(bool P_0)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Invalid comparison between Unknown and I4
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Invalid comparison between Unknown and I4
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Invalid comparison between Unknown and I4
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Invalid comparison between Unknown and I4
		M2565();
		if (!P_0 || !config.WetRoads)
		{
			if (!F2503)
			{
				return;
			}
			M2574(F2497, false, false, true);
			if (F2549)
			{
				try
				{
					object obj = F2544?.GetValue(null);
					if (obj != null)
					{
						F2545?.SetValue(obj, F2550);
						F2546?.SetValue(obj, F2551);
					}
					Shader.SetGlobalFloat("_Rain_Water_Level", F2550);
					Shader.SetGlobalFloat("_Rain_Intensity", F2551);
					if (!F2552)
					{
						AssetReference<WeatherAssetBase> dEFAULT_RAIN = WeatherAssetBase.DEFAULT_RAIN;
						if (!LevelLighting.IsWeatherActive(dEFAULT_RAIN.Find()))
						{
							Shader.DisableKeyword("IS_RAINING");
						}
					}
				}
				catch
				{
				}
				F2549 = false;
			}
			F2503 = false;
			F2504 = false;
			F2505 = -1f;
			return;
		}
		float num = Mathf.Clamp(config.WetRoadsGloss, 0.3f, 1f);
		try
		{
			object obj3 = F2544?.GetValue(null);
			if (!F2549)
			{
				if (obj3 != null)
				{
					F2550 = (float)(F2545?.GetValue(obj3) ?? ((object)0f));
					F2551 = (float)(F2546?.GetValue(obj3) ?? ((object)0f));
				}
				F2552 = Shader.IsKeywordEnabled("IS_RAINING");
				F2549 = true;
			}
			float num2 = Mathf.Lerp(0.38f, 1f, (num - 0.3f) / 0.7f);
			float num3 = num2 * 0.45f;
			if (F2507 == null || Mathf.Abs(F2506 - num) > 0.001f)
			{
				F2507 = num2;
				F2508 = num3;
				F2506 = num;
			}
			if (obj3 != null)
			{
				F2545?.SetValue(obj3, F2507);
				F2546?.SetValue(obj3, F2508);
				F2547?.SetValue(obj3, F2509);
			}
			if (!Shader.IsKeywordEnabled("IS_RAINING"))
			{
				Shader.EnableKeyword("IS_RAINING");
			}
			if (Mathf.Abs(Shader.GetGlobalFloat("_Rain_Water_Level") - num2) > 0.002f)
			{
				Shader.SetGlobalFloat("_Rain_Water_Level", num2);
			}
			if (Mathf.Abs(Shader.GetGlobalFloat("_Rain_Intensity") - num3) > 0.002f)
			{
				Shader.SetGlobalFloat("_Rain_Intensity", num3);
			}
		}
		catch
		{
		}
		if (F2503 && Mathf.Abs(F2505 - num) < 0.01f)
		{
			return;
		}
		F2503 = true;
		F2505 = num;
		if (!F2504)
		{
			F2504 = true;
			try
			{
				RoadMaterial[] materials = LevelRoads.materials;
				if (materials != null)
				{
					foreach (RoadMaterial obj5 in materials)
					{
						M2572((obj5 != null) ? obj5.material : null);
					}
				}
				FieldInfo field = typeof(LevelRoads).GetField("_models", BindingFlags.Static | BindingFlags.NonPublic);
				object obj6;
				if (!(field != null))
				{
					obj6 = null;
				}
				else
				{
					object value = field.GetValue(null);
					obj6 = ((value is Transform) ? value : null);
				}
				Transform val = (Transform)obj6;
				if ((Object)(object)val != (Object)null)
				{
					F2498.Clear();
					((Component)val).GetComponentsInChildren<Renderer>(true, F2498);
					for (int j = 0; j < F2498.Count; j++)
					{
						Renderer val2 = F2498[j];
						Material[] array = ((val2 != null) ? val2.sharedMaterials : null);
						if (array != null)
						{
							for (int k = 0; k < array.Length; k++)
							{
								M2572(array[k]);
							}
						}
					}
				}
			}
			catch
			{
			}
			List<LevelObject>[,] objects = LevelObjects.objects;
			if (objects != null)
			{
				int length = objects.GetLength(0);
				int length2 = objects.GetLength(1);
				for (int l = 0; l < length; l++)
				{
					for (int m = 0; m < length2; m++)
					{
						List<LevelObject> list = objects[l, m];
						if (list == null)
						{
							continue;
						}
						for (int n = 0; n < list.Count; n++)
						{
							LevelObject val3 = list[n];
							if ((Object)(object)((val3 != null) ? val3.transform : null) == (Object)null)
							{
								continue;
							}
							ObjectAsset asset = val3.asset;
							EObjectChart val4 = (EObjectChart)((asset != null) ? ((int)asset.chart) : 0);
							bool flag = (int)val4 == 3 || (int)val4 == 4 || (int)val4 == 5 || (int)val4 == 6;
							F2498.Clear();
							((Component)val3.transform).GetComponentsInChildren<Renderer>(true, F2498);
							for (int num4 = 0; num4 < F2498.Count; num4++)
							{
								Renderer val5 = F2498[num4];
								Material[] array2 = ((val5 != null) ? val5.sharedMaterials : null);
								if (array2 == null)
								{
									continue;
								}
								foreach (Material val6 in array2)
								{
									if (!((Object)(object)val6 == (Object)null) && (flag || M2567(((Object)val6).name ?? "", "Road", "Asphalt", "Concrete", "Pavement", "Highway", "Street", "Sidewalk", "Runway")))
									{
										M2572(val6);
									}
								}
							}
						}
					}
				}
			}
		}
		foreach (T0224 value2 in F2497.Values)
		{
			Material mat = value2.Mat;
			if (!((Object)(object)mat == (Object)null))
			{
				if (value2.HadGloss)
				{
					mat.SetFloat("_Glossiness", num);
				}
				if (mat.HasProperty("_Smoothness"))
				{
					mat.SetFloat("_Smoothness", num);
				}
			}
		}
	}

	private void M2572(Material P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!F2497.ContainsKey(instanceID))
		{
			bool flag = P_0.HasProperty("_Glossiness");
			bool flag2 = P_0.HasProperty("_Smoothness");
			if (flag || flag2)
			{
				F2497[instanceID] = M2573(P_0);
			}
		}
	}

	private static T0224 M2573(Material P_0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		bool flag = P_0.HasProperty("_Color");
		bool flag2 = P_0.HasProperty("_EmissionColor");
		bool flag3 = P_0.HasProperty("_Glossiness");
		return new T0224
		{
			Mat = P_0,
			HadColor = flag,
			OrigColor = (flag ? P_0.GetColor("_Color") : Color.white),
			HadEmission = flag2,
			OrigEmission = (flag2 ? P_0.GetColor("_EmissionColor") : Color.black),
			EmissionKwWasOn = P_0.IsKeywordEnabled("_EMISSION"),
			HadGloss = flag3,
			OrigGloss = (flag3 ? P_0.GetFloat("_Glossiness") : 0.2f)
		};
	}

	private static void M2574(Dictionary<int, T0224> P_0, bool P_1, bool P_2, bool P_3)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		foreach (T0224 value in P_0.Values)
		{
			if ((Object)(object)value.Mat == (Object)null)
			{
				continue;
			}
			try
			{
				if (P_1 && value.HadColor && value.Mat.HasProperty("_Color"))
				{
					value.Mat.SetColor("_Color", value.OrigColor);
				}
				if (P_2 && value.HadEmission && value.Mat.HasProperty("_EmissionColor"))
				{
					value.Mat.SetColor("_EmissionColor", value.OrigEmission);
					if (!value.EmissionKwWasOn)
					{
						value.Mat.DisableKeyword("_EMISSION");
					}
				}
				if (P_3 && value.HadGloss && value.Mat.HasProperty("_Glossiness"))
				{
					value.Mat.SetFloat("_Glossiness", value.OrigGloss);
					if (value.Mat.HasProperty("_Smoothness"))
					{
						value.Mat.SetFloat("_Smoothness", value.OrigGloss);
					}
				}
			}
			catch
			{
			}
		}
		P_0.Clear();
	}

	public void M2575()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null))
		{
			Vector2 val = UnityEngine.Random.insideUnitCircle * 68f;
			if (val.magnitude < 14f)
			{
				val = val.normalized * 18f;
			}
			Vector3 val2 = ((Component)localPlayer).transform.position + new Vector3(val.x, 120f, val.y);
			RaycastHit val4 = default;
			Vector3 val3 = (Vector3)(Physics.Raycast(val2, Vector3.down, out val4, 250f, 1671168, (QueryTriggerInteraction)1) ? val4.point : new Vector3(val2.x, ((Component)localPlayer).transform.position.y, val2.z));
			M2576(val3);
			F2595 = $"Lightning struck ({val3.x:0}, {val3.z:0})";
		}
	}

	private void M2576(Vector3 P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Expected Obj, but got Unknown
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Expected Obj, but got Unknown
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		int effectLayer = FxTextureLibrary.GetEffectLayer();
		M2497(P_0, out var val, out var val2);
		GameObject val3 = new GameObject("__thojyy_lightning")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val3.transform.position = val;
		T0225 t = new T0225
		{
			F2638 = val3,
			F2650 = val,
			F2651 = Time.realtimeSinceStartup,
			F2652 = 0.48f,
			F2653 = Time.realtimeSinceStartup + 1.25f
		};
		Vector3[] array = new Vector3[22];
		Vector3 val4 = val + new Vector3(UnityEngine.Random.Range(-14f, 14f), 124f, UnityEngine.Random.Range(-14f, 14f));
		for (int i = 0; i < 22; i++)
		{
			float num = (float)i / 21f;
			Vector3 val5 = Vector3.Lerp(val4, val, num);
			if (i > 0 && i < 21)
			{
				float num2 = Mathf.Sin(num * (float)Math.PI) * 5.8f + 1.2f;
				val5 += new Vector3(UnityEngine.Random.Range(0f - num2, num2), 0f, UnityEngine.Random.Range(0f - num2, num2));
			}
			array[i] = val5;
		}
		Material sharedMaterial = M2588();
		GameObject val6 = new GameObject("BoltCore")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val6.transform.SetParent(val3.transform, false);
		LineRenderer val7 = val6.AddComponent<LineRenderer>();
		((Renderer)val7).sharedMaterial = sharedMaterial;
		val7.useWorldSpace = true;
		val7.positionCount = 22;
		val7.SetPositions(array);
		val7.startWidth = 1.05f;
		val7.endWidth = 0.34f;
		val7.startColor = Color.white;
		val7.endColor = new Color(0.78f, 0.94f, 1f, 0.98f);
		((Renderer)val7).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val7).receiveShadows = false;
		t.F2640 = val7;
		GameObject val8 = new GameObject("BoltGlow")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val8.transform.SetParent(val3.transform, false);
		LineRenderer val9 = val8.AddComponent<LineRenderer>();
		((Renderer)val9).sharedMaterial = sharedMaterial;
		val9.useWorldSpace = true;
		val9.positionCount = 22;
		val9.SetPositions(array);
		val9.startWidth = 3.6f;
		val9.endWidth = 1.25f;
		val9.startColor = new Color(0.38f, 0.72f, 1f, 0.56f);
		val9.endColor = new Color(0.28f, 0.62f, 1f, 0.42f);
		((Renderer)val9).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val9).receiveShadows = false;
		t.F2641 = val9;
		int num3 = UnityEngine.Random.Range(3, 5);
		Vector2 insideUnitCircle;
		for (int j = 0; j < num3; j++)
		{
			int num4 = Mathf.Clamp(3 + j * 3 + UnityEngine.Random.Range(0, 2), 2, 17);
			Vector3 val10 = array[num4];
			insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Vector2 normalized = insideUnitCircle.normalized;
			float num5 = UnityEngine.Random.Range(24f, 48f);
			Vector3 val11 = val10 + new Vector3(normalized.x * num5 * 0.75f, (0f - num5) * UnityEngine.Random.Range(0.75f, 1.05f), normalized.y * num5 * 0.75f);
			GameObject val12 = new GameObject($"BoltFork_{j}")
			{
				hideFlags = (HideFlags)61,
				layer = effectLayer
			};
			val12.transform.SetParent(val3.transform, false);
			LineRenderer val13 = val12.AddComponent<LineRenderer>();
			((Renderer)val13).sharedMaterial = sharedMaterial;
			val13.useWorldSpace = true;
			val13.positionCount = 9;
			val13.startWidth = 0.48f;
			val13.endWidth = 0.05f;
			val13.startColor = new Color(0.82f, 0.94f, 1f, 0.92f);
			val13.endColor = new Color(0.35f, 0.68f, 1f, 0.05f);
			((Renderer)val13).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)val13).receiveShadows = false;
			for (int k = 0; k < 9; k++)
			{
				float num6 = (float)k / 8f;
				Vector3 val14 = Vector3.Lerp(val10, val11, num6);
				if (k > 0 && k < 8)
				{
					val14 += new Vector3(UnityEngine.Random.Range(-2.6f, 2.6f), UnityEngine.Random.Range(-1.2f, 1.2f), UnityEngine.Random.Range(-2.6f, 2.6f));
				}
				val13.SetPosition(k, val14);
			}
			t.F2642.Add(val13);
		}
		t.F2646 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.LightningArc, new Color(0.72f, 0.9f, 1f, 0.96f), 3172);
		t.F2649.Add(t.F2646);
		GameObject val15 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "LightningArcBillboard", val3.transform, Vector3.up * 46f, new Vector3(28f, 94f, 1f), t.F2646);
		t.F2643 = val15.transform;
		t.F2647 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.RingShockwave, new Color(0.62f, 0.88f, 1f, 0.95f), 3164);
		t.F2649.Add(t.F2647);
		GameObject val16 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "StrikeRing", val3.transform, val2 * 0.1f, Vector3.one * 1.2f, t.F2647);
		val16.transform.rotation = M2498(val2, UnityEngine.Random.Range(0f, 360f));
		t.F2644 = val16.transform;
		t.F2648 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, new Color(0.76f, 0.92f, 1f, 0.95f), 3175);
		t.F2649.Add(t.F2648);
		GameObject val17 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "StrikeFlash", val3.transform, val2 * 1.2f, Vector3.one * 14f, t.F2648);
		t.F2645 = val17.transform;
		GameObject val18 = new GameObject("StrikeSparks")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val18.transform.SetParent(val3.transform, false);
		Material val19 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, Color.white, 3168);
		t.F2649.Add(val19);
		ParticleSystem val20 = FxTextureLibrary.AddParticleSystem(val18, val19, (ParticleSystemSimulationSpace)1, 64);
		MainModule main = val20.main;
		main.loop = false;
		main.duration = 1.2f;
		main.gravityModifier = (MinMaxCurve)(1.35f);
		EmissionModule emission = val20.emission;
		emission.enabled = false;
		ColorOverLifetimeModule colorOverLifetime = val20.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val21 = new Gradient();
		val21.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(new Color(0.45f, 0.85f, 1f), 0.45f),
			new GradientColorKey(new Color(0.25f, 0.48f, 1f), 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0.85f, 0.5f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val21);
		ParticleSystemRenderer val22 = default;
		if (val18.TryGetComponent<ParticleSystemRenderer>(out val22))
		{
			val22.renderMode = (ParticleSystemRenderMode)1;
			val22.lengthScale = 2.8f;
			val22.velocityScale = 0.06f;
		}
		for (int l = 0; l < 38; l++)
		{
			insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Vector2 normalized2 = insideUnitCircle.normalized;
			Vector3 val23 = val2 * UnityEngine.Random.Range(0.6f, 1.8f) + new Vector3(normalized2.x, 0f, normalized2.y);
			Vector3 velocity = val23.normalized * UnityEngine.Random.Range(9f, 22f);
			EmitParams val24 = default;
			val24.position = val + val2 * 0.35f;
			val24.velocity = velocity;
			val24.startSize = UnityEngine.Random.Range(0.18f, 0.38f);
			val24.startLifetime = UnityEngine.Random.Range(0.45f, 1.05f);
			val24.startColor = (Color32)(Color.white);
			EmitParams val25 = val24;
			val20.Emit(val25, 1);
		}
		val20.Play();
		GameObject val26 = new GameObject("__thojyy_bolt_light")
		{
			hideFlags = (HideFlags)61,
			layer = effectLayer
		};
		val26.transform.SetParent(val3.transform, false);
		val26.transform.localPosition = Vector3.up * 12f;
		Light val27 = val26.AddComponent<Light>();
		val27.type = (LightType)2;
		val27.color = new Color(0.7f, 0.88f, 1f);
		val27.range = 75f;
		val27.intensity = 10f;
		t.F2639 = val27;
		FxTextureLibrary.StripColliders(val3);
		M2495(val3, effectLayer);
		F2564.Add(t);
		M2579(val);
	}

	private void UpdateLightning(bool P_0, float P_1)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 && config.AutoLightning && P_1 >= F2565)
		{
			F2565 = P_1 + Mathf.Clamp(config.LightningInterval, 3f, 45f);
			M2575();
		}
		Camera instance = MainCamera.instance;
		for (int num = F2564.Count - 1; num >= 0; num--)
		{
			T0225 t = F2564[num];
			if ((Object)(object)t.F2638 == (Object)null || P_1 >= t.F2653)
			{
				M2578(t);
				F2564.RemoveAt(num);
			}
			else
			{
				float num2 = P_1 - t.F2651;
				float num3 = Mathf.Clamp01(1f - num2 / t.F2652);
				float num4;
				if (num2 < 0.05f)
				{
					num4 = 1f;
				}
				else if (num2 < 0.1f)
				{
					num4 = 0.35f;
				}
				else
				{
					num4 = ((num2 < 0.16f) ? 0.95f : 1f);
				}
				float num5 = num3 * num3 * num4;
				if ((Object)(object)t.F2639 != (Object)null)
				{
					t.F2639.intensity = 10f * num5;
				}
				if ((Object)(object)t.F2640 != (Object)null)
				{
					((Renderer)t.F2640).enabled = num3 > 0.01f;
					t.F2640.startColor = new Color(1f, 1f, 1f, num5);
					t.F2640.endColor = new Color(0.75f, 0.94f, 1f, num5 * 0.95f);
				}
				if ((Object)(object)t.F2641 != (Object)null)
				{
					((Renderer)t.F2641).enabled = num3 > 0.01f;
					t.F2641.startColor = new Color(0.38f, 0.72f, 1f, num5 * 0.56f);
					t.F2641.endColor = new Color(0.28f, 0.62f, 1f, num5 * 0.42f);
				}
				for (int i = 0; i < t.F2642.Count; i++)
				{
					LineRenderer val = t.F2642[i];
					if (!((Object)(object)val == (Object)null))
					{
						((Renderer)val).enabled = num3 > 0.01f;
						val.startColor = new Color(0.82f, 0.94f, 1f, num5 * 0.9f);
						val.endColor = new Color(0.35f, 0.68f, 1f, num5 * 0.08f);
					}
				}
				if ((Object)(object)t.F2643 != (Object)null && (Object)(object)t.F2646 != (Object)null)
				{
					if (num3 > 0.01f)
					{
						if ((Object)(object)instance != (Object)null)
						{
							Vector3 val2 = ((Component)instance).transform.position - t.F2643.position;
							val2.y = 0f;
							if (val2.sqrMagnitude > 0.001f)
							{
								t.F2643.rotation = Quaternion.LookRotation(-val2.normalized, Vector3.up);
							}
						}
						FxTextureLibrary.SetMaterialColor(t.F2646, new Color(0.72f, 0.9f, 1f, num5 * 0.92f));
					}
					else
					{
						((Component)t.F2643).gameObject.SetActive(false);
					}
				}
				if ((Object)(object)t.F2645 != (Object)null && (Object)(object)t.F2648 != (Object)null)
				{
					if (num3 > 0.01f)
					{
						if ((Object)(object)instance != (Object)null)
						{
							t.F2645.rotation = ((Component)instance).transform.rotation;
						}
						t.F2645.localScale = Vector3.one * Mathf.Lerp(18f, 6f, 1f - num3);
						FxTextureLibrary.SetMaterialColor(t.F2648, new Color(0.78f, 0.92f, 1f, num5 * 0.9f));
					}
					else
					{
						((Component)t.F2645).gameObject.SetActive(false);
					}
				}
				if ((Object)(object)t.F2644 != (Object)null && (Object)(object)t.F2647 != (Object)null)
				{
					float num6 = Mathf.Clamp01(num2 / 0.58f);
					if (num6 < 1f)
					{
						float num7 = FxTextureLibrary.EaseOutQuint(num6);
						t.F2644.localScale = Vector3.one * Mathf.Lerp(1.2f, 18.5f, num7);
						FxTextureLibrary.SetMaterialColor(t.F2647, new Color(0.62f, 0.88f, 1f, (1f - num6) * 0.92f));
					}
					else
					{
						((Component)t.F2644).gameObject.SetActive(false);
					}
				}
			}
		}
	}

	private static void M2578(T0225 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F2638 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F2638);
			}
			M2500(P_0.F2649);
		}
	}

	private void M2579(Vector3 P_0)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2567 == (Object)null)
		{
			F2568 = new GameObject("__thojyy_world_audio")
			{
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F2568);
			F2567 = F2568.AddComponent<AudioSource>();
			F2567.spatialBlend = 0f;
		}
		if ((Object)(object)F2566 == (Object)null)
		{
			int num = 38400;
			float[] array = new float[num];
			System.Random random = new System.Random(1337);
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				float num3 = (float)i / 16000f;
				float num4 = (float)i / (float)num;
				float num5 = (float)(random.NextDouble() * 2.0 - 1.0);
				num2 = num2 * 0.93f + num5 * 0.07f;
				float num6 = ((num3 < 0.09f) ? ((1f - num3 / 0.09f) * num5 * 0.82f) : 0f);
				float num7 = Mathf.Sin(num3 * 2.8f * (float)Math.PI) * 0.25f + 0.75f;
				float num8 = Mathf.Pow(1f - num4, 1.28f) * num7;
				array[i] = Mathf.Clamp((num2 * 3.9f + num6) * num8, -0.92f, 0.92f);
			}
			F2566 = AudioClip.Create("thojyy_thunder", num, 1, 16000, false);
			F2566.SetData(array, 0);
		}
		float num9 = Mathf.Max(0.14f, M2499(P_0, 320f));
		F2567.PlayOneShot(F2566, 0.78f * num9);
	}

	private void M2580(bool P_0)
	{
		int num;
		float num2;
		if (P_0)
		{
			num = (config.NatureScaleEnabled ? 1 : 0);
			if (num != 0)
			{
				num2 = Mathf.Clamp(config.NatureScaleMultiplier, 0.25f, 3f);
				goto IL_0035;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 1f;
		goto IL_0035;
		IL_0035:
		float num3 = num2;
		if (num == 0)
		{
			if (F2571)
			{
				M2581(1f, true);
				F2570.Clear();
				F2571 = false;
				F2572 = 1f;
			}
		}
		else if (!F2571 || !(Mathf.Abs(F2572 - num3) < 0.01f))
		{
			F2571 = true;
			F2572 = num3;
			M2581(num3, false);
		}
	}

	private void M2581(float P_0, bool P_1)
	{
		List<ResourceSpawnpoint> list = new List<ResourceSpawnpoint>(4096);
		LevelGround.GatherAllTrees(list);
		for (int i = 0; i < list.Count; i++)
		{
			ResourceSpawnpoint val = list[i];
			if (val != null)
			{
				M2582(val.model, P_0, P_1);
				M2582(val.skybox, P_0, P_1);
			}
		}
	}

	private void M2582(Transform P_0, float P_1, bool P_2)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!F2570.TryGetValue(instanceID, out var value))
		{
			if (P_2)
			{
				return;
			}
			value = P_0.localScale;
			F2570[instanceID] = value;
		}
		P_0.localScale = (P_2 ? value : (value * P_1));
	}

	private void ApplyTimelapse(bool P_0, float P_1)
	{
		if (P_0 && config.TimelapseMode && LightingManager.cycle != 0)
		{
			F2573 += P_1 * Mathf.Clamp(config.TimelapseSpeed, 2f, 80f) * 14f;
			uint num = (uint)F2573;
			if (num != 0)
			{
				F2573 -= num;
				LightingManager.time = (LightingManager.time + num) % LightingManager.cycle;
			}
		}
	}

	private void M2584()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!F2596)
		{
			return;
		}
		F2596 = false;
		if (F2600)
		{
			Player localPlayer = Player.LocalPlayer;
			PlayerLook val = ((localPlayer != null) ? localPlayer.look : null);
			if ((Object)(object)val != (Object)null)
			{
				FreecamController.SetPerspective(val, F2599);
			}
			F2600 = false;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null)
		{
			((Component)instance).transform.localPosition = F2597;
			((Component)instance).transform.localRotation = F2598;
		}
	}

	private void M2585(bool P_0, bool P_1, float P_2)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0 || !config.TimelapseMode || !config.TimelapseOrbitCam || config.PhotoStudioMode)
		{
			M2584();
			return;
		}
		Camera instance = MainCamera.instance;
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)instance != (Object)null) || !((Object)(object)localPlayer != (Object)null))
		{
			return;
		}
		if (!F2596)
		{
			F2596 = true;
			F2597 = ((Component)instance).transform.localPosition;
			F2598 = ((Component)instance).transform.localRotation;
			if ((Object)(object)localPlayer.look != (Object)null && (int)localPlayer.look.perspective == 0)
			{
				F2599 = (EPlayerPerspective)0;
				if (FreecamController.SetPerspective(localPlayer.look, (EPlayerPerspective)1))
				{
					F2600 = true;
				}
			}
		}
		else if ((Object)(object)localPlayer.look != (Object)null && (int)localPlayer.look.perspective == 0)
		{
			if (!F2600)
			{
				F2599 = (EPlayerPerspective)0;
			}
			if (FreecamController.SetPerspective(localPlayer.look, (EPlayerPerspective)1))
			{
				F2600 = true;
			}
		}
		F2574 = Mathf.Repeat(F2574 + P_2 * 18f, 360f);
		float num = F2574 * ((float)Math.PI / 180f);
		Vector3 val = ((Component)localPlayer).transform.position + Vector3.up * 2.2f;
		Vector3 val2 = new Vector3(Mathf.Cos(num) * 9.5f, 4.2f, Mathf.Sin(num) * 9.5f);
		((Component)instance).transform.position = val + val2;
		((Component)instance).transform.LookAt(val);
	}

	private void ApplyRemoveMapBorders(bool P_0)
	{
		bool flag = P_0 && config.RemoveMapBorders;
		if (flag == F2577)
		{
			return;
		}
		if (flag)
		{
			Transform clips = Level.clips;
			if ((Object)(object)clips != (Object)null)
			{
				Collider[] componentsInChildren = ((Component)clips).GetComponentsInChildren<Collider>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					M2587(componentsInChildren[i]);
				}
			}
			Collider[] array = Object.FindObjectsOfType<Collider>();
			foreach (Collider val in array)
			{
				if (!((Object)(object)val == (Object)null) && (((Component)val).gameObject.layer == 21 || (Object)(object)((Component)val).GetComponent<PlayerClipVolume>() != (Object)null))
				{
					M2587(val);
				}
			}
			try
			{
				if (F2576 == null)
				{
					F2576 = new ushort[F2601.Length];
					for (int k = 0; k < F2601.Length; k++)
					{
						FieldInfo field = typeof(Level).GetField(F2601[k], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
						F2576[k] = (ushort)((field != null) ? ((ushort)field.GetValue(null)) : 16);
					}
				}
				for (int l = 0; l < F2601.Length; l++)
				{
					typeof(Level).GetField(F2601[l], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, (ushort)1);
				}
			}
			catch
			{
			}
			F2577 = true;
			return;
		}
		foreach (KeyValuePair<Collider, bool> value in F2575.Values)
		{
			if ((Object)(object)value.Key != (Object)null)
			{
				value.Key.enabled = value.Value;
			}
		}
		F2575.Clear();
		if (F2576 != null)
		{
			try
			{
				for (int m = 0; m < F2601.Length; m++)
				{
					typeof(Level).GetField(F2601[m], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, F2576[m]);
				}
			}
			catch
			{
			}
		}
		F2577 = false;
	}

	private void M2587(Collider P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F2575.ContainsKey(instanceID))
			{
				F2575[instanceID] = new KeyValuePair<Collider, bool>(P_0, P_0.enabled);
			}
			P_0.enabled = false;
		}
	}

	private Material M2588()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2569 != (Object)null)
		{
			return F2569;
		}
		F2569 = FxTextureLibrary.CreateAdditiveMaterial(M2494(), Color.white, 3175);
		return F2569;
	}

	private void Dispose()
	{
		for (int i = 0; i < meteors.Count; i++)
		{
			M2508(meteors[i]);
		}
		meteors.Clear();
		for (int j = 0; j < F2472.Count; j++)
		{
			M2509(F2472[j]);
		}
		F2472.Clear();
		for (int k = 0; k < F2564.Count; k++)
		{
			M2578(F2564[k]);
		}
		F2564.Clear();
		M2514(false);
		M2584();
		M2526();
		M2555();
		ApplyWind(false, 0f);
		ApplyMapBlackout(false);
		M2562(false, 0f);
		ApplySeasonPreset(false);
		M2548();
		M2580(false);
		ApplyCyberpunkNeon(false);
		ApplyWetRoads(false);
		ApplyRemoveMapBorders(false);
		F2515 = null;
		F2516 = null;
		F2514 = "";
	}

	public void RestoreAll(bool P_0)
	{
		if (P_0)
		{
			for (int i = 0; i < meteors.Count; i++)
			{
				M2508(meteors[i]);
			}
			meteors.Clear();
			for (int j = 0; j < F2472.Count; j++)
			{
				M2509(F2472[j]);
			}
			F2472.Clear();
			for (int k = 0; k < F2564.Count; k++)
			{
				M2578(F2564[k]);
			}
			F2564.Clear();
			M2514(false);
			M2511(false);
			M2512();
			M2584();
			ApplyWind(false, 0f);
			ApplyMapBlackout(false);
			M2562(false, 0f);
			ApplySeasonPreset(false);
			ApplyTreeFx(false, 0f);
			M2580(false);
			ApplyCyberpunkNeon(false);
			ApplyWetRoads(false);
			ApplyRemoveMapBorders(false);
		}
	}

	public void Shutdown()
	{
		Dispose();
		M2511(false);
		M2512();
		if (F2481 != null)
		{
			F2481.Release();
			F2481 = null;
		}
		foreach (Texture2D value in F2476.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		F2476.Clear();
		if ((Object)(object)F2478 != (Object)null)
		{
			Object.Destroy((Object)(object)F2478);
			F2478 = null;
		}
		if ((Object)(object)F2479 != (Object)null)
		{
			Object.Destroy((Object)(object)F2479);
			F2479 = null;
		}
		if ((Object)(object)F2517 != (Object)null)
		{
			Object.Destroy((Object)(object)F2517);
			F2517 = null;
		}
		if ((Object)(object)F2569 != (Object)null)
		{
			Object.Destroy((Object)(object)F2569);
			F2569 = null;
		}
		if ((Object)(object)F2468 != (Object)null)
		{
			Object.Destroy((Object)(object)F2468);
			F2468 = null;
		}
		if ((Object)(object)F2469 != (Object)null)
		{
			Object.Destroy((Object)(object)F2469);
			F2469 = null;
		}
		if ((Object)(object)F2470 != (Object)null)
		{
			Object.Destroy((Object)(object)F2470);
			F2470 = null;
		}
		if ((Object)(object)F2526 != (Object)null)
		{
			Object.Destroy((Object)(object)F2526);
			F2526 = null;
		}
		if ((Object)(object)F2474 != (Object)null)
		{
			Object.Destroy((Object)(object)F2474);
			F2474 = null;
		}
		if ((Object)(object)F2562 != (Object)null)
		{
			Object.Destroy((Object)(object)F2562);
			F2562 = null;
		}
		if ((Object)(object)F2560 != (Object)null)
		{
			Object.Destroy((Object)(object)F2560);
			F2560 = null;
			F2561 = null;
		}
		if ((Object)(object)F2566 != (Object)null)
		{
			Object.Destroy((Object)(object)F2566);
			F2566 = null;
		}
		if ((Object)(object)F2568 != (Object)null)
		{
			Object.Destroy((Object)(object)F2568);
			F2568 = null;
			F2567 = null;
		}
	}
}
