using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SDG.Framework.Foliage;
using SDG.Framework.Water;
using SDG.Unturned;
using UnityEngine;

public sealed class WorldColors
{
	private struct T0218
	{
		public Material Mat;

		public bool HadColor;

		public Color OrigColor;

		public bool HadTint;

		public Color OrigTint;

		public bool HadBaseColor;

		public Color OrigBaseColor;

		public bool HadMainColor;

		public Color OrigMainColor;
	}

	private sealed class T0219
	{
		public TerrainLayer F2458;

		public Texture2D F2459;

		public Vector4 F2460;

		public Color32[] F2461;

		public Color32[] F2462;

		public int F2463;

		public int F2464;

		public Texture2D F2465;
	}

	public static readonly string[] F2420 = new string[10] { "Tree Leaves", "Tree Trunks", "Grass & Foliage", "Terrain / Ground", "Rocks & Cliffs", "Buildings (Large)", "Roads & Asphalt", "Props & Furniture", "Water Surface", "Sky & Horizon Fog" };

	public static readonly string[] F2421 = new string[6] { "Sakura Spring", "Toxic Wasteland", "Midnight Neon", "Arctic Frost", "Golden Autumn", "Alien Violet" };

	private readonly CheatConfig F2422;

	private readonly List<Material>[] F2423 = new List<Material>[10];

	private readonly HashSet<int>[] F2424 = new HashSet<int>[10];

	private readonly Dictionary<int, T0218> F2425 = new Dictionary<int, T0218>(768);

	private readonly Dictionary<int, T0219> F2426 = new Dictionary<int, T0219>(16);

	private readonly List<TerrainData> F2427 = new List<TerrainData>(32);

	private readonly List<Renderer> F2428 = new List<Renderer>(32);

	private readonly bool[] F2429 = new bool[10];

	private readonly string[] F2430 = new string[10];

	private readonly float[] F2431 = new float[10];

	private FieldInfo F2432;

	private bool F2433;

	private string F2434 = "";

	private bool F2435;

	private bool F2436;

	private float F2437;

	private Vector3 F2438;

	private float F2439;

	private bool F2440;

	private Color F2441;

	private float F2442;

	private bool F2443;

	private Color F2444 = new Color(0.08f, 0.32f, 0.44f, 1f);

	private Color F2445 = new Color(0.18f, 0.45f, 0.58f, 1f);

	private Color F2446 = Color.cyan;

	private float F2447 = 1f;

	private bool F2448;

	private bool F2449;

	private Color F2450;

	private Color F2451;

	private Color F2452;

	private Color F2453;

	private Color F2454;

	private Color F2455 = Color.magenta;

	private float F2456 = 1f;

	private static readonly FieldInfo F2457 = typeof(LevelRoads).GetField("_models", BindingFlags.Static | BindingFlags.NonPublic);

	public WorldColors(CheatConfig P_0)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		F2422 = P_0;
		for (int i = 0; i < 10; i++)
		{
			F2423[i] = new List<Material>(64);
			F2424[i] = new HashSet<int>();
			F2430[i] = "";
			F2431[i] = -1f;
		}
	}

	private void M2454()
	{
		if (!F2433)
		{
			F2433 = true;
			F2432 = typeof(LevelLighting).GetField("skybox", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
	}

	public void ScanWorldMaterials()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld)
		{
			if (F2436 || F2435)
			{
				Restore();
			}
			return;
		}
		string text = ((Level.info != null) ? Level.info.name : "") + "_" + Level.isLoaded;
		if (!string.Equals(F2434, text, StringComparison.Ordinal))
		{
			if (F2436 || F2425.Count > 0 || F2426.Count > 0)
			{
				Restore();
			}
			else
			{
				M2487();
			}
			F2434 = text;
		}
		if (!F2422.Is3dFxAllowed || (!F2422.WorldColorizerEnabled && !F2422.AnyWorldColorEnabled()) || !Level.isLoaded)
		{
			if (F2436)
			{
				Restore();
			}
			return;
		}
		F2422.WorldColorizerEnabled = true;
		F2436 = true;
		if (!F2435)
		{
			M2460();
			F2438 = (((Object)(object)Player.LocalPlayer != (Object)null) ? ((Component)Player.LocalPlayer).transform.position : Vector3.zero);
			F2437 = Time.realtimeSinceStartup + 8f;
		}
		else if (F2429[2] && Time.realtimeSinceStartup >= F2437)
		{
			F2437 = Time.realtimeSinceStartup + 8f;
			Vector3 val = (((Object)(object)Player.LocalPlayer != (Object)null) ? ((Component)Player.LocalPlayer).transform.position : F2438);
			Vector3 val2 = val - F2438;
			if (val2.sqrMagnitude > 32400f)
			{
				F2438 = val;
				int count = F2425.Count;
				M2461(false);
				if (F2425.Count != count)
				{
					if (!UiTheme.M0470(F2430[2], out var white))
					{
						white = Color.white;
					}
					M2473(F2423[2], white, F2431[2]);
				}
			}
		}
		if (F2440 && Time.realtimeSinceStartup >= F2439)
		{
			F2440 = false;
			if (F2429[3])
			{
				M2475(F2441, F2442);
			}
		}
		for (int i = 0; i < 10; i++)
		{
			bool flag = F2422.WorldColEnabled != null && i < F2422.WorldColEnabled.Length && F2422.WorldColEnabled[i];
			string text2 = ((F2422.WorldColHex != null && i < F2422.WorldColHex.Length && !string.IsNullOrEmpty(F2422.WorldColHex[i])) ? F2422.WorldColHex[i] : "#FFFFFF");
			float num = ((F2422.WorldColIntensity != null && i < F2422.WorldColIntensity.Length) ? Mathf.Clamp(F2422.WorldColIntensity[i], 0.1f, 2f) : 1f);
			if (flag == F2429[i] && string.Equals(text2, F2430[i], StringComparison.OrdinalIgnoreCase) && Mathf.Abs(num - F2431[i]) < 0.004f)
			{
				continue;
			}
			F2429[i] = flag;
			F2430[i] = text2;
			F2431[i] = num;
			if (!flag)
			{
				M2479(i);
				continue;
			}
			if (!UiTheme.M0470(text2, out var white2))
			{
				white2 = Color.white;
			}
			M2472(i, white2, num);
		}
	}

	public void M2456()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!F2436 || !WorldState.InWorld || !Level.isLoaded || !F2422.Is3dFxAllowed || !F2422.WorldColorizerEnabled)
		{
			return;
		}
		long num = PerformanceStats.Timestamp();
		try
		{
			if (F2429[8] && !F2422.WaterColorOverride && !F2422.WaterRainbow)
			{
				M2480(F2446, F2447);
			}
			if (F2429[9] && !F2422.SilentHillMode)
			{
				M2482(F2455, F2456);
			}
		}
		finally
		{
			PerformanceStats.AddWorldTime(num);
		}
	}

	public void M2457()
	{
		Restore();
		if (WorldState.InWorld && F2422.Is3dFxAllowed && F2422.WorldColorizerEnabled && Level.isLoaded)
		{
			ScanWorldMaterials();
		}
	}

	public void ApplyPalettePreset(CheatConfig P_0, int P_1)
	{
		if (P_0 != null)
		{
			P_0.WorldColorizerEnabled = true;
			string[] array;
			float[] array2;
			switch (Mathf.Clamp(P_1, 0, 5))
			{
			case 0:
				array = new string[10] { "#FF7EB6", "#6B4433", "#4ADE80", "#86EFAC", "#94A3B8", "#E2E8F0", "#334155", "#F472B6", "#38BDF8", "#FBCFE8" };
				array2 = new float[10] { 1.15f, 0.95f, 0.9f, 0.75f, 0.7f, 0.65f, 0.8f, 0.85f, 1.05f, 0.85f };
				break;
			case 1:
				array = new string[10] { "#84CC16", "#3F2E1E", "#65A30D", "#4D7C0F", "#57534E", "#78716C", "#1C1917", "#A3E635", "#22C55E", "#365314" };
				array2 = new float[10] { 1.2f, 1f, 1.15f, 0.95f, 0.85f, 0.75f, 0.9f, 1.05f, 1.3f, 0.95f };
				break;
			case 2:
				array = new string[10] { "#A855F7", "#1E1B4B", "#06B6D4", "#1E293B", "#312E81", "#0F172A", "#090D16", "#EC4899", "#22D3EE", "#4C1D95" };
				array2 = new float[10] { 1.35f, 1.05f, 1.25f, 0.95f, 0.95f, 0.9f, 1f, 1.35f, 1.35f, 1.1f };
				break;
			case 3:
				array = new string[10] { "#E0F2FE", "#64748B", "#BAE6FD", "#F1F5F9", "#94A3B8", "#CBD5E1", "#475569", "#7DD3FC", "#0284C7", "#BAE6FD" };
				array2 = new float[10] { 1.15f, 0.85f, 1.1f, 1.05f, 0.85f, 0.75f, 0.8f, 0.9f, 1.1f, 0.9f };
				break;
			case 4:
				array = new string[10] { "#F97316", "#5C3A21", "#EAB308", "#CA8A04", "#78716C", "#D6D3D1", "#292524", "#FB923C", "#0EA5E9", "#FDBA74" };
				array2 = new float[10] { 1.2f, 0.95f, 0.95f, 0.8f, 0.75f, 0.65f, 0.85f, 0.95f, 0.95f, 0.8f };
				break;
			default:
				array = new string[10] { "#C084FC", "#2E1065", "#818CF8", "#3B0764", "#4C1D95", "#1E1B4B", "#0F0A1F", "#F472B6", "#C026D3", "#581C87" };
				array2 = new float[10] { 1.3f, 1.05f, 1.2f, 1f, 0.95f, 0.85f, 1f, 1.25f, 1.3f, 1.05f };
				break;
			}
			for (int i = 0; i < 10; i++)
			{
				P_0.WorldColEnabled[i] = true;
				P_0.WorldColHex[i] = array[i];
				P_0.WorldColIntensity[i] = array2[i];
				F2431[i] = -1f;
			}
		}
	}

	public void ResetAll(CheatConfig P_0)
	{
		if (P_0 != null)
		{
			for (int i = 0; i < 10; i++)
			{
				if (P_0.WorldColEnabled != null && i < P_0.WorldColEnabled.Length)
				{
					P_0.WorldColEnabled[i] = false;
				}
				if (P_0.WorldColIntensity != null && i < P_0.WorldColIntensity.Length)
				{
					P_0.WorldColIntensity[i] = 1f;
				}
			}
			P_0.WorldColorizerEnabled = false;
		}
		Restore();
	}

	private void M2460()
	{
		M2486();
		F2435 = true;
		try
		{
			List<ResourceSpawnpoint> list = new List<ResourceSpawnpoint>(4096);
			LevelGround.GatherAllTrees(list);
			for (int i = 0; i < list.Count; i++)
			{
				ResourceSpawnpoint val = list[i];
				if (val != null)
				{
					M2468(val.model);
					M2468(val.skybox);
					M2468(val.stump, true);
				}
			}
		}
		catch
		{
		}
		M2461(true);
		M2462();
		M2465();
		M2466();
		try
		{
			List<LevelObject>[,] objects = LevelObjects.objects;
			if (objects == null)
			{
				return;
			}
			int length = objects.GetLength(0);
			int length2 = objects.GetLength(1);
			for (int j = 0; j < length; j++)
			{
				for (int k = 0; k < length2; k++)
				{
					List<LevelObject> list2 = objects[j, k];
					if (list2 == null)
					{
						continue;
					}
					for (int l = 0; l < list2.Count; l++)
					{
						LevelObject val2 = list2[l];
						if (val2 != null)
						{
							int num = M2467(val2);
							if ((Object)(object)val2.transform != (Object)null)
							{
								M2469(val2.transform, num);
							}
							if ((Object)(object)val2.skybox != (Object)null)
							{
								M2469(val2.skybox, num);
							}
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private void M2461(bool P_0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			List<FoliageInstancedMeshInfoAsset> list = new List<FoliageInstancedMeshInfoAsset>(64);
			Assets.find<FoliageInstancedMeshInfoAsset>(list);
			for (int i = 0; i < list.Count; i++)
			{
				FoliageInstancedMeshInfoAsset val = list[i];
				if (val != null)
				{
					Material val2 = Assets.load<Material>(val.material);
					if ((Object)(object)val2 != (Object)null)
					{
						M2471(2, val2);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)FoliageSystem.instance == (Object)null)
			{
				return;
			}
			if (typeof(FoliageSystem).GetField("tiles", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(FoliageSystem.instance) is IDictionary dictionary)
			{
				FieldInfo field = typeof(FoliageTile).GetField("instances", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				FieldInfo field2 = typeof(FoliageInstanceList).GetField("batchConfig", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				FieldInfo fieldInfo = field2?.FieldType.GetField("material", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (object value3 in dictionary.Values)
				{
					if (value3 == null || field == null || !(field.GetValue(value3) is IDictionary dictionary2))
					{
						continue;
					}
					foreach (object value4 in dictionary2.Values)
					{
						if (!(value4 is IEnumerable enumerable))
						{
							continue;
						}
						foreach (object item in enumerable)
						{
							if (item == null || field2 == null || fieldInfo == null)
							{
								continue;
							}
							object value = field2.GetValue(item);
							if (value != null)
							{
								object value2 = fieldInfo.GetValue(value);
								Material val3 = (Material)((value2 is Material) ? value2 : null);
								if (val3 != null && (Object)(object)val3 != (Object)null)
								{
									M2471(2, val3);
								}
							}
						}
					}
				}
			}
			if (P_0)
			{
				M2469(((Component)FoliageSystem.instance).transform, 2);
			}
		}
		catch
		{
		}
	}

	private void M2462()
	{
		try
		{
			Terrain[] activeTerrains = Terrain.activeTerrains;
			if (activeTerrains != null)
			{
				for (int i = 0; i < activeTerrains.Length; i++)
				{
					M2463(activeTerrains[i]);
				}
			}
			M2463(LevelGround.terrain);
			M2463(LevelGround.terrain2);
		}
		catch
		{
		}
	}

	private void M2463(Terrain P_0)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		if ((Object)(object)P_0.materialTemplate != (Object)null)
		{
			M2471(3, P_0.materialTemplate);
		}
		TerrainData terrainData = P_0.terrainData;
		if ((Object)(object)terrainData == (Object)null)
		{
			return;
		}
		if (!F2427.Contains(terrainData))
		{
			F2427.Add(terrainData);
		}
		TerrainLayer[] terrainLayers = terrainData.terrainLayers;
		if (terrainLayers == null)
		{
			return;
		}
		foreach (TerrainLayer val in terrainLayers)
		{
			if (!((Object)(object)val == (Object)null) && !((Object)(object)val.diffuseTexture == (Object)null))
			{
				int instanceID = ((Object)val).GetInstanceID();
				if (!F2426.ContainsKey(instanceID))
				{
					F2426[instanceID] = new T0219
					{
						F2458 = val,
						F2459 = val.diffuseTexture,
						F2460 = val.diffuseRemapMax
					};
				}
			}
		}
	}

	private static Transform M2464()
	{
		if (!(F2457 != null))
		{
			return null;
		}
		object value = F2457.GetValue(null);
		return (Transform)((value is Transform) ? value : null);
	}

	private void M2465()
	{
		try
		{
			RoadMaterial[] materials = LevelRoads.materials;
			if (materials != null)
			{
				for (int i = 0; i < materials.Length; i++)
				{
					RoadMaterial obj = materials[i];
					if ((Object)(object)((obj != null) ? obj.material : null) != (Object)null)
					{
						M2471(6, materials[i].material);
					}
				}
			}
			Transform val = M2464();
			if ((Object)(object)val != (Object)null)
			{
				M2469(val, 6);
			}
		}
		catch
		{
		}
	}

	private void M2466()
	{
		try
		{
			FieldInfo field = typeof(WaterVolume).GetField("sharedMaterial", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			WaterVolume[] array = Object.FindObjectsOfType<WaterVolume>();
			if (array == null)
			{
				return;
			}
			foreach (WaterVolume val in array)
			{
				if (!((Object)(object)val == (Object)null))
				{
					object obj = field?.GetValue(val);
					Material val2 = (Material)((obj is Material) ? obj : null);
					if (val2 != null && (Object)(object)val2 != (Object)null)
					{
						M2471(8, val2);
					}
					M2469(((Component)val).transform, 8);
				}
			}
		}
		catch
		{
		}
	}

	private static int M2467(LevelObject P_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		ObjectAsset asset = P_0.asset;
		if (asset == null)
		{
			return 7;
		}
		EObjectChart chart = asset.chart;
		if ((int)chart == 9)
		{
			return 8;
		}
		if ((int)chart == 10)
		{
			return 4;
		}
		if ((int)chart == 3 || (int)chart == 4 || (int)chart == 5 || (int)chart == 6)
		{
			return 6;
		}
		if ((int)chart == 1)
		{
			return 3;
		}
		string text = asset.objectName ?? P_0.name ?? "";
		if (M2490(text, "Rock", "Boulder", "Cliff", "Stone", "Crag", "Pebble"))
		{
			return 4;
		}
		if (M2490(text, "Road", "Highway", "Street", "Asphalt", "Pavement", "Sidewalk", "Runway"))
		{
			return 6;
		}
		if (M2490(text, "Grass", "Bush", "Shrub", "Fern", "Weed", "Flower", "Hedge", "Vine", "Kelp"))
		{
			return 2;
		}
		if (M2490(text, "Water", "Pond", "River", "Puddle"))
		{
			return 8;
		}
		if ((int)asset.type == 0)
		{
			return 5;
		}
		return 7;
	}

	private void M2468(Transform P_0, bool P_1 = false)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		F2428.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2428);
		for (int i = 0; i < F2428.Count; i++)
		{
			Renderer val = F2428[i];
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
				if (!((Object)(object)val2 == (Object)null))
				{
					if (P_1)
					{
						M2471(1, val2);
						continue;
					}
					bool flag = M2490(((Object)val2).name ?? "", "Bark", "Trunk", "Wood", "Log", "Stem", "Stump", "Branch_Bark");
					M2471(flag ? 1 : 0, val2);
				}
			}
		}
	}

	private void M2469(Transform P_0, int P_1)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			F2428.Clear();
			((Component)P_0).GetComponentsInChildren<Renderer>(true, F2428);
			for (int i = 0; i < F2428.Count; i++)
			{
				M2470(F2428[i], P_1);
			}
		}
	}

	private void M2470(Renderer P_0, int P_1)
	{
		if ((Object)(object)P_0 == (Object)null || ((Object)((Component)P_0).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal))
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
				M2471(P_1, val);
			}
		}
	}

	private void M2471(int P_0, Material P_1)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null || P_0 < 0 || P_0 >= 10)
		{
			return;
		}
		int instanceID = ((Object)P_1).GetInstanceID();
		for (int i = 0; i < 10; i++)
		{
			if (F2424[i].Contains(instanceID))
			{
				return;
			}
		}
		bool flag = P_1.HasProperty("_Color");
		bool flag2 = P_1.HasProperty("_TintColor");
		bool flag3 = P_1.HasProperty("_BaseColor");
		bool flag4 = P_1.HasProperty("_MainColor");
		if (flag || flag2 || flag3 || flag4)
		{
			if (!F2425.ContainsKey(instanceID))
			{
				F2425[instanceID] = new T0218
				{
					Mat = P_1,
					HadColor = flag,
					OrigColor = (flag ? P_1.GetColor("_Color") : Color.white),
					HadTint = flag2,
					OrigTint = (flag2 ? P_1.GetColor("_TintColor") : Color.white),
					HadBaseColor = flag3,
					OrigBaseColor = (flag3 ? P_1.GetColor("_BaseColor") : Color.white),
					HadMainColor = flag4,
					OrigMainColor = (flag4 ? P_1.GetColor("_MainColor") : Color.white)
				};
			}
			F2424[P_0].Add(instanceID);
			F2423[P_0].Add(P_1);
		}
	}

	private void M2472(int P_0, Color P_1, float P_2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		M2473(F2423[P_0], P_1, P_2);
		switch (P_0)
		{
		case 3:
			M2474(P_1, P_2);
			break;
		case 8:
			F2446 = P_1;
			F2447 = P_2;
			M2480(P_1, P_2);
			break;
		case 9:
			F2455 = P_1;
			F2456 = P_2;
			M2482(P_1, P_2);
			break;
		}
	}

	private void M2473(List<Material> P_0, Color P_1, float P_2)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01(P_2);
		float num2 = ((P_2 > 1f) ? P_2 : 1f);
		for (int i = 0; i < P_0.Count; i++)
		{
			Material val = P_0[i];
			if (!((Object)(object)val == (Object)null) && F2425.TryGetValue(((Object)val).GetInstanceID(), out var value))
			{
				if (value.HadColor)
				{
					Color val2 = Color.Lerp(value.OrigColor, new Color(P_1.r, P_1.g, P_1.b, value.OrigColor.a), num);
					val2.r *= num2;
					val2.g *= num2;
					val2.b *= num2;
					val2.a = value.OrigColor.a;
					val.SetColor("_Color", val2);
				}
				if (value.HadTint)
				{
					Color val3 = Color.Lerp(value.OrigTint, new Color(P_1.r, P_1.g, P_1.b, value.OrigTint.a), num);
					val3.r *= num2;
					val3.g *= num2;
					val3.b *= num2;
					val3.a = value.OrigTint.a;
					val.SetColor("_TintColor", val3);
				}
				if (value.HadBaseColor)
				{
					Color val4 = Color.Lerp(value.OrigBaseColor, new Color(P_1.r, P_1.g, P_1.b, value.OrigBaseColor.a), num);
					val4.r *= num2;
					val4.g *= num2;
					val4.b *= num2;
					val4.a = value.OrigBaseColor.a;
					val.SetColor("_BaseColor", val4);
				}
				if (value.HadMainColor)
				{
					Color val5 = Color.Lerp(value.OrigMainColor, new Color(P_1.r, P_1.g, P_1.b, value.OrigMainColor.a), num);
					val5.r *= num2;
					val5.g *= num2;
					val5.b *= num2;
					val5.a = value.OrigMainColor.a;
					val.SetColor("_MainColor", val5);
				}
			}
		}
	}

	private void M2474(Color P_0, float P_1)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (F2426.Count == 0)
		{
			M2462();
		}
		if (F2426.Count == 0)
		{
			return;
		}
		float num = Mathf.Clamp01(P_1 * 0.85f);
		float num2 = ((P_1 > 1f) ? Mathf.Lerp(1f, P_1, 0.65f) : 1f);
		Vector4 diffuseRemapMax = new Vector4(Mathf.Lerp(1f, P_0.r * num2, num), Mathf.Lerp(1f, P_0.g * num2, num), Mathf.Lerp(1f, P_0.b * num2, num), 1f);
		foreach (T0219 value in F2426.Values)
		{
			if ((Object)(object)value?.F2458 != (Object)null)
			{
				value.F2458.diffuseRemapMax = diffuseRemapMax;
			}
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F2439)
		{
			F2440 = true;
			F2441 = P_0;
			F2442 = P_1;
		}
		else
		{
			F2440 = false;
			F2439 = realtimeSinceStartup + 0.06f;
			M2475(P_0, P_1);
		}
	}

	private void M2475(Color P_0, float P_1)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01(P_1 * 0.85f);
		float num2 = ((P_1 > 1f) ? Mathf.Lerp(1f, P_1, 0.65f) : 1f);
		float num3 = 1f - num;
		float num4 = P_0.r * num * num2;
		float num5 = P_0.g * num * num2;
		float num6 = P_0.b * num * num2;
		float num7 = num3 * num2 / 255f;
		foreach (T0219 value in F2426.Values)
		{
			if ((Object)(object)value?.F2458 == (Object)null || (Object)(object)value.F2459 == (Object)null)
			{
				continue;
			}
			try
			{
				if (value.F2461 == null)
				{
					M2476(value);
				}
				if (value.F2461 == null || value.F2463 <= 0 || value.F2464 <= 0)
				{
					continue;
				}
				int num8 = value.F2461.Length;
				if (value.F2462 == null || value.F2462.Length != num8)
				{
					value.F2462 = new Color32[num8];
				}
				Color32[] f = value.F2461;
				Color32[] f2 = value.F2462;
				for (int i = 0; i < num8; i++)
				{
					Color32 val = f[i];
					float num9 = (float)(val.r * 77 + val.g * 150 + val.b * 29) * 1.5318628E-05f * 1.65f + 0.18f;
					if (num9 > 1.45f)
					{
						num9 = 1.45f;
					}
					int num10 = (int)(((float)(int)val.r * num7 + num4 * num9) * 255f + 0.5f);
					int num11 = (int)(((float)(int)val.g * num7 + num5 * num9) * 255f + 0.5f);
					int num12 = (int)(((float)(int)val.b * num7 + num6 * num9) * 255f + 0.5f);
					f2[i] = new Color32((byte)((num10 >= 0) ? ((num10 > 255) ? 255u : ((uint)num10)) : 0u), (byte)((num11 >= 0) ? ((num11 > 255) ? 255u : ((uint)num11)) : 0u), (byte)((num12 >= 0) ? ((num12 > 255) ? 255u : ((uint)num12)) : 0u), val.a);
				}
				if ((Object)(object)value.F2465 == (Object)null || ((Texture)value.F2465).width != value.F2463 || ((Texture)value.F2465).height != value.F2464)
				{
					if ((Object)(object)value.F2465 != (Object)null)
					{
						Object.Destroy((Object)(object)value.F2465);
					}
					value.F2465 = new Texture2D(value.F2463, value.F2464, (TextureFormat)4, true)
					{
						name = "__thojyy_terrain_tint",
						wrapMode = (TextureWrapMode)0,
						filterMode = (FilterMode)2,
						anisoLevel = 4,
						hideFlags = (HideFlags)61
					};
				}
				value.F2465.SetPixels32(f2);
				value.F2465.Apply(true, false);
				value.F2458.diffuseTexture = value.F2465;
			}
			catch
			{
			}
		}
		M2478();
	}

	private static void M2476(T0219 P_0)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D f = P_0.F2459;
		if ((Object)(object)f == (Object)null)
		{
			return;
		}
		int num = Mathf.Clamp(((Texture)f).width, 16, 128);
		int num2 = Mathf.Clamp(((Texture)f).height, 16, 128);
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, (RenderTextureFormat)0);
		RenderTexture active = RenderTexture.active;
		Texture2D val = null;
		try
		{
			((Texture)temporary).filterMode = (FilterMode)1;
			Graphics.Blit((Texture)(object)f, temporary);
			RenderTexture.active = temporary;
			val = new Texture2D(num, num2, (TextureFormat)4, false);
			val.ReadPixels(new Rect(0f, 0f, (float)num, (float)num2), 0, 0, false);
			val.Apply(false, false);
			P_0.F2461 = val.GetPixels32();
			P_0.F2463 = num;
			P_0.F2464 = num2;
		}
		catch
		{
			P_0.F2461 = null;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
	}

	private void M2477()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (T0219 value in F2426.Values)
		{
			if (value == null)
			{
				continue;
			}
			try
			{
				if ((Object)(object)value.F2458 != (Object)null && (Object)(object)value.F2459 != (Object)null)
				{
					value.F2458.diffuseTexture = value.F2459;
					value.F2458.diffuseRemapMax = value.F2460;
					flag = true;
				}
				if ((Object)(object)value.F2465 != (Object)null)
				{
					Object.Destroy((Object)(object)value.F2465);
					value.F2465 = null;
				}
			}
			catch
			{
			}
		}
		if (flag)
		{
			M2478();
		}
	}

	private void M2478()
	{
		for (int i = 0; i < F2427.Count; i++)
		{
			TerrainData val = F2427[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			try
			{
				TerrainLayer[] terrainLayers = val.terrainLayers;
				if (terrainLayers != null)
				{
					val.terrainLayers = terrainLayers;
				}
			}
			catch
			{
			}
		}
	}

	private void M2479(int P_0)
	{
		List<Material> list = F2423[P_0];
		for (int i = 0; i < list.Count; i++)
		{
			Material val = list[i];
			if (!((Object)(object)val == (Object)null) && F2425.TryGetValue(((Object)val).GetInstanceID(), out var value))
			{
				M2485(value);
			}
		}
		switch (P_0)
		{
		case 3:
			M2477();
			break;
		case 8:
			M2481();
			break;
		case 9:
			M2484();
			break;
		}
	}

	private void M2480(Color P_0, float P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!F2443)
			{
				F2444 = LevelLighting.getSeaColor("_BaseColor");
				F2445 = LevelLighting.getSeaColor("_ReflectionColor");
				F2443 = true;
			}
			float num = Mathf.Clamp01(P_1);
			float num2 = ((P_1 > 1f) ? P_1 : 1f);
			Color val = Color.Lerp(F2444, P_0, num) * num2;
			val.a = ((F2444.a > 0.01f) ? F2444.a : 0.85f);
			Color val2 = Color.Lerp(F2445, Color.Lerp(P_0, Color.white, 0.25f), num) * num2;
			val2.a = ((F2445.a > 0.01f) ? F2445.a : 0.9f);
			LevelLighting.setSeaColor("_BaseColor", val);
			LevelLighting.setSeaColor("_ReflectionColor", val2);
		}
		catch
		{
		}
	}

	private void M2481()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (F2443)
		{
			try
			{
				LevelLighting.setSeaColor("_BaseColor", F2444);
				LevelLighting.setSeaColor("_ReflectionColor", F2445);
				LevelLighting.updateLighting();
			}
			catch
			{
			}
			F2443 = false;
		}
	}

	private void M2482(Color P_0, float P_1)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		M2454();
		try
		{
			Material skybox = RenderSettings.skybox;
			object obj = F2432?.GetValue(null);
			Material val = (Material)((obj is Material) ? obj : null);
			if (!F2448)
			{
				F2450 = RenderSettings.fogColor;
				F2451 = (((Object)(object)skybox != (Object)null && skybox.HasProperty("_SkyColor")) ? skybox.GetColor("_SkyColor") : LevelLighting.skyboxSky);
				F2452 = (((Object)(object)skybox != (Object)null && skybox.HasProperty("_EquatorColor")) ? skybox.GetColor("_EquatorColor") : LevelLighting.skyboxEquator);
				F2449 = (Object)(object)skybox != (Object)null && skybox.HasProperty("_GroundColor");
				F2453 = (F2449 ? skybox.GetColor("_GroundColor") : Color.black);
				F2454 = RenderSettings.ambientLight;
				F2448 = true;
			}
			float num = Mathf.Clamp01(P_1);
			float num2 = ((P_1 > 1f) ? P_1 : 1f);
			Color val2 = Color.Lerp(F2450, P_0, num) * num2;
			val2.a = 1f;
			if (!F2422.NoFog && !F2422.CustomFog)
			{
				RenderSettings.fogColor = val2;
			}
			Color val3 = Color.Lerp(F2451, P_0 * 0.78f, num) * num2;
			val3.a = 1f;
			M2483(skybox, val3, val2);
			if ((Object)(object)val != (Object)null && (Object)(object)val != (Object)(object)skybox)
			{
				M2483(val, val3, val2);
			}
			if (!F2422.Fullbright && !F2422.WorldAmbientOverride)
			{
				RenderSettings.ambientLight = Color.Lerp(F2454, P_0 * 0.65f, num * 0.65f);
			}
		}
		catch
		{
		}
	}

	private static void M2483(Material P_0, Color P_1, Color P_2)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			if (P_0.HasProperty("_SkyColor"))
			{
				P_0.SetColor("_SkyColor", P_1);
			}
			if (P_0.HasProperty("_EquatorColor"))
			{
				P_0.SetColor("_EquatorColor", P_2);
			}
			if (P_0.HasProperty("_GroundColor"))
			{
				P_0.SetColor("_GroundColor", P_2 * 0.55f);
			}
		}
	}

	private void M2484()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (!F2448)
		{
			return;
		}
		M2454();
		try
		{
			RenderSettings.fogColor = F2450;
			Material skybox = RenderSettings.skybox;
			object obj = F2432?.GetValue(null);
			Material val = (Material)((obj is Material) ? obj : null);
			if ((Object)(object)skybox != (Object)null)
			{
				if (skybox.HasProperty("_SkyColor"))
				{
					skybox.SetColor("_SkyColor", F2451);
				}
				if (skybox.HasProperty("_EquatorColor"))
				{
					skybox.SetColor("_EquatorColor", F2452);
				}
				if (F2449 && skybox.HasProperty("_GroundColor"))
				{
					skybox.SetColor("_GroundColor", F2453);
				}
			}
			if ((Object)(object)val != (Object)null && (Object)(object)val != (Object)(object)skybox)
			{
				if (val.HasProperty("_SkyColor"))
				{
					val.SetColor("_SkyColor", F2451);
				}
				if (val.HasProperty("_EquatorColor"))
				{
					val.SetColor("_EquatorColor", F2452);
				}
				if (F2449 && val.HasProperty("_GroundColor"))
				{
					val.SetColor("_GroundColor", F2453);
				}
			}
			RenderSettings.ambientLight = F2454;
			LevelLighting.updateLighting();
		}
		catch
		{
		}
		F2448 = false;
	}

	private static void M2485(T0218 P_0)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0.Mat == (Object)null))
		{
			if (P_0.HadColor)
			{
				P_0.Mat.SetColor("_Color", P_0.OrigColor);
			}
			if (P_0.HadTint)
			{
				P_0.Mat.SetColor("_TintColor", P_0.OrigTint);
			}
			if (P_0.HadBaseColor)
			{
				P_0.Mat.SetColor("_BaseColor", P_0.OrigBaseColor);
			}
			if (P_0.HadMainColor)
			{
				P_0.Mat.SetColor("_MainColor", P_0.OrigMainColor);
			}
		}
	}

	private void M2486()
	{
		for (int i = 0; i < 10; i++)
		{
			F2423[i].Clear();
			F2424[i].Clear();
			F2429[i] = false;
			F2430[i] = "";
			F2431[i] = -1f;
		}
	}

	private void M2487()
	{
		foreach (T0219 value in F2426.Values)
		{
			if ((Object)(object)value?.F2465 != (Object)null)
			{
				Object.Destroy((Object)(object)value.F2465);
			}
		}
		F2426.Clear();
		F2427.Clear();
		M2486();
		F2425.Clear();
		F2435 = false;
		F2436 = false;
		F2443 = false;
		F2448 = false;
	}

	public void Restore()
	{
		foreach (T0218 value in F2425.Values)
		{
			try
			{
				M2485(value);
			}
			catch
			{
			}
		}
		M2477();
		F2426.Clear();
		F2427.Clear();
		M2481();
		M2484();
		M2486();
		F2425.Clear();
		F2435 = false;
		F2436 = false;
	}

	public void M2489()
	{
		Restore();
		F2434 = "";
	}

	private static bool M2490(string P_0, params string[] P_1)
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
}
