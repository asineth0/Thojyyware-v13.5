using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Framework.Foliage;
using SDG.Framework.Water;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class ObjectRemover
{
	private struct T0229
	{
		public Renderer Rend;

		public MeshFilter Filter;

		public Mesh OrigMesh;

		public Material[] OrigMats;

		public ShadowCastingMode OrigShadow;
	}

	private struct T0230
	{
		public Terrain TerrainRef;

		public bool DrawFoliage;

		public float DetailDist;

		public float DetailDensity;
	}

	private struct T0231
	{
		public Renderer Rend;

		public bool OrigEnabled;

		public bool OrigForceOff;
	}

	private sealed class T0232
	{
		public string F2742;

		public LevelObject F2743;

		public ResourceSpawnpoint F2744;

		public readonly List<T0231> F2745 = new List<T0231>(12);
	}

	private readonly CheatConfig config;

	private readonly List<ResourceSpawnpoint> F2671 = new List<ResourceSpawnpoint>(4096);

	private readonly List<Renderer> F2672 = new List<Renderer>(64);

	private readonly Dictionary<int, KeyValuePair<Renderer, bool>> hiddenRenderers = new Dictionary<int, KeyValuePair<Renderer, bool>>(8192);

	private readonly List<T0229> F2674 = new List<T0229>(256);

	private int F2675;

	private readonly Dictionary<int, KeyValuePair<Renderer, bool>> F2676 = new Dictionary<int, KeyValuePair<Renderer, bool>>(4096);

	private readonly Dictionary<int, T0229> F2677 = new Dictionary<int, T0229>(2048);

	private readonly List<T0229> F2678 = new List<T0229>(2048);

	private readonly Dictionary<long, Mesh> F2679 = new Dictionary<long, Mesh>(32);

	private int F2680;

	private readonly Dictionary<int, KeyValuePair<Renderer, bool>> F2681 = new Dictionary<int, KeyValuePair<Renderer, bool>>(1024);

	private readonly HashSet<int> F2682 = new HashSet<int>();

	private readonly Dictionary<int, KeyValuePair<Renderer, bool>> F2683 = new Dictionary<int, KeyValuePair<Renderer, bool>>(128);

	private readonly Dictionary<int, KeyValuePair<WaterVolume, bool>> F2684 = new Dictionary<int, KeyValuePair<WaterVolume, bool>>(32);

	private readonly Dictionary<int, KeyValuePair<DecalRenderer, bool>> F2685 = new Dictionary<int, KeyValuePair<DecalRenderer, bool>>(8);

	private readonly Dictionary<int, KeyValuePair<Light, bool>> F2686 = new Dictionary<int, KeyValuePair<Light, bool>>(256);

	private Camera F2687;

	private DecalRenderer F2688;

	private readonly Stack<T0232> eraseUndoStack = new Stack<T0232>(32);

	private Material F2690;

	private FieldInfo F2691;

	private FieldInfo F2692;

	private FieldInfo F2693;

	private MethodInfo F2694;

	private MethodInfo F2695;

	private bool F2696;

	private string F2697 = "";

	private bool F2698;

	private float F2699;

	private bool F2700;

	private bool F2701;

	private bool F2702;

	private bool F2703;

	private bool F2704;

	private bool F2705;

	private bool F2706;

	private bool F2707;

	private bool F2708;

	private bool F2709;

	private bool F2710;

	private bool F2711;

	private bool F2712;

	private bool F2713;

	private float F2714 = -1f;

	private float F2715 = -1f;

	private bool F2716;

	private bool F2717 = true;

	private bool F2718 = true;

	private readonly Dictionary<int, T0230> F2719 = new Dictionary<int, T0230>(32);

	private bool F2720;

	private bool F2721 = true;

	private bool F2722;

	private bool F2723;

	private float F2724;

	private float F2725;

	private float F2726;

	private float F2727;

	private float F2728;

	private int F2729;

	private float[] F2730;

	private float[] F2731;

	private bool F2732;

	private ShadowQuality F2733;

	private float F2734;

	private float F2735;

	private int F2736;

	private bool F2737;

	private bool F2738;

	private Camera F2739;

	[CompilerGenerated]
	private string F2740 = "Ready";

	private static readonly FieldInfo F2741 = typeof(LevelRoads).GetField("_models", BindingFlags.Static | BindingFlags.NonPublic);

	public int HiddenObjectCount => F2675 + F2680 + F2681.Count + eraseUndoStack.Count;

	public int ErasedCount => eraseUndoStack.Count;

	public string LastEraseMessage
	{
		[CompilerGenerated]
		get
		{
			return F2740;
		}
		[CompilerGenerated]
		private set
		{
			F2740 = value;
		}
	}

	public ObjectRemover(CheatConfig P_0)
	{
		config = P_0;
	}

	private void InitReflection()
	{
		if (!F2696)
		{
			F2696 = true;
			F2691 = typeof(LevelLighting).GetField("skybox", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2692 = typeof(LevelLighting).GetField("cloudOverrideParticles", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2693 = typeof(LevelLighting).GetField("legacyWaterTransform", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F2694 = typeof(LevelObjects).GetMethod("FindLevelObject", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(GameObject) }, null);
			F2695 = typeof(LevelGround).GetMethod("FindResourceSpawnpointByTransform", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Transform) }, null);
		}
	}

	public void Tick()
	{
		if (!WorldState.InWorld)
		{
			if (F2698 || eraseUndoStack.Count > 0)
			{
				M2648();
			}
			return;
		}
		string text = ((Level.info != null) ? Level.info.name : "") + "_" + Level.isLoaded;
		if (!string.Equals(F2697, text, StringComparison.Ordinal))
		{
			M2648();
			F2697 = text;
		}
		if (!Level.isLoaded)
		{
			return;
		}
		if (!config.Is3dFxAllowed || (!config.RemoverMaster && !config.AnyRemoverEnabled()))
		{
			if (F2698)
			{
				DisableAllRemovals();
			}
			return;
		}
		config.RemoverMaster = true;
		F2698 = true;
		if (config.RemGrass != F2700)
		{
			F2700 = config.RemGrass;
			ApplyGrassRemoval(F2700);
		}
		bool num = config.RemTrees != F2701 || config.RemTreeLeavesOnly != F2702 || config.RemRocks != F2703;
		bool flag = config.RemDecals != F2707;
		bool flag2 = config.RemWater != F2710;
		bool flag3 = (((num || config.RemBuildingsLarge != F2704 || config.RemObjectsMedium != F2705 || config.RemPropsSmall != F2706) | flag) || config.RemRubble != F2708) | flag2;
		if (num)
		{
			F2701 = config.RemTrees;
			F2702 = config.RemTreeLeavesOnly;
			F2703 = config.RemRocks;
			ApplyTreeRemoval(F2701, F2702, F2703);
		}
		if (flag3)
		{
			F2704 = config.RemBuildingsLarge;
			F2705 = config.RemObjectsMedium;
			F2706 = config.RemPropsSmall;
			F2707 = config.RemDecals;
			F2708 = config.RemRubble;
			F2710 = config.RemWater;
			M2616();
			if (flag)
			{
				ApplyDecalRemoval(F2707);
			}
			if (flag2)
			{
				ApplyWaterSurfaceRemoval(F2710);
			}
		}
		if (config.RemBarricades != F2709)
		{
			F2709 = config.RemBarricades;
			ApplyBuildableRemoval(F2709);
		}
		if (config.RemCloudsAndLights != F2711)
		{
			F2711 = config.RemCloudsAndLights;
			ApplyLightAndCloudRemoval(F2711);
		}
		if (config.RemCustomDistance != F2712 || (config.RemCustomDistance && (Mathf.Abs(config.RemObjectDrawDist - F2714) > 0.01f || Mathf.Abs(config.RemTreeDrawDist - F2715) > 0.01f)))
		{
			F2712 = config.RemCustomDistance;
			F2714 = config.RemObjectDrawDist;
			F2715 = config.RemTreeDrawDist;
			ApplyDrawDistanceBoost(F2712, F2714, F2715);
		}
		if (config.RemPotatoQuality != F2713)
		{
			F2713 = config.RemPotatoQuality;
			ApplyLowGraphicsMode(F2713);
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F2699)
		{
			F2699 = realtimeSinceStartup + 1.5f;
			if (F2709)
			{
				ApplyBuildableRemoval(true);
			}
			if (F2710)
			{
				M2631();
			}
		}
	}

	public void UpdateRemovals()
	{
		if (!WorldState.InWorld || !Level.isLoaded)
		{
			return;
		}
		if (eraseUndoStack.Count > 0 && config.Is3dFxAllowed)
		{
			M2598();
		}
		if (!F2698 || !config.Is3dFxAllowed)
		{
			return;
		}
		if (F2700)
		{
			if (FoliageSettings.enabled)
			{
				FoliageSettings.enabled = false;
			}
			if ((Object)(object)FoliageSystem.instance != (Object)null && ((Behaviour)FoliageSystem.instance).enabled)
			{
				((Behaviour)FoliageSystem.instance).enabled = false;
			}
		}
		if (F2710)
		{
			WaterVolume seaLevelVolume = WaterVolumeManager.seaLevelVolume;
			if ((Object)(object)seaLevelVolume != (Object)null && seaLevelVolume.isSurfaceVisible)
			{
				seaLevelVolume.isSurfaceVisible = false;
			}
			Shader.SetGlobalFloat("_AtmosphericFog", 0f);
		}
		Camera instance = MainCamera.instance;
		if (F2707 && (Object)(object)instance != (Object)null)
		{
			if ((Object)(object)instance != (Object)(object)F2687)
			{
				F2687 = instance;
				F2688 = ((Component)instance).GetComponent<DecalRenderer>();
			}
			if ((Object)(object)F2688 != (Object)null && ((Behaviour)F2688).enabled)
			{
				M2629(F2688);
			}
		}
		if (F2711 && F2722 && Shader.IsKeywordEnabled("WITH_CLOUDS"))
		{
			Shader.DisableKeyword("WITH_CLOUDS");
		}
		if (F2712 && F2731 != null && (Object)(object)instance != (Object)null && (Object)(object)instance != (Object)(object)F2739)
		{
			F2739 = instance;
			instance.layerCullDistances = F2731;
		}
	}

	public string EraseUnderCrosshair()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !Level.isLoaded)
		{
			LastEraseMessage = "Enter a world first";
			return LastEraseMessage;
		}
		InitReflection();
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			LastEraseMessage = "No active camera";
			return LastEraseMessage;
		}
		Ray val = new Ray(((Component)instance).transform.position, ((Component)instance).transform.forward);
		int num = -18877985;
		RaycastHit val2 = default;
		if (!Physics.Raycast(val, out val2, 800f, num, (QueryTriggerInteraction)1) || (Object)(object)val2.transform == (Object)null)
		{
			LastEraseMessage = "Nothing under crosshair";
			return LastEraseMessage;
		}
		Transform transform = val2.transform;
		if ((Object)(object)((Component)transform).GetComponentInParent<Player>() != (Object)null || (Object)(object)((Component)transform).GetComponentInParent<Zombie>() != (Object)null || (Object)(object)((Component)transform).GetComponentInParent<Animal>() != (Object)null || (Object)(object)((Component)transform).GetComponentInParent<InteractableVehicle>() != (Object)null)
		{
			LastEraseMessage = "Skipped living/vehicle entity";
			return LastEraseMessage;
		}
		if ((Object)(object)((Component)transform).GetComponent<Terrain>() != (Object)null || (Object)(object)((Component)transform).GetComponentInParent<Terrain>() != (Object)null || ((Object)(object)LevelGround.terrain != (Object)null && (Object)(object)transform == (Object)(object)((Component)LevelGround.terrain).transform) || ((Object)(object)LevelGround.terrain2 != (Object)null && (Object)(object)transform == (Object)(object)((Component)LevelGround.terrain2).transform))
		{
			LastEraseMessage = "Cannot erase base terrain";
			return LastEraseMessage;
		}
		LevelObject val3 = FindLevelObject(transform);
		if (val3 != null)
		{
			T0232 t = new T0232
			{
				F2742 = ((val3.asset != null && !string.IsNullOrEmpty(((Asset)val3.asset).FriendlyName)) ? ((Asset)val3.asset).FriendlyName : ((val3.asset != null) ? val3.asset.objectName : val3.name)),
				F2743 = val3
			};
			if (CollectRenderers(val3.transform, t.F2745) + CollectRenderers(val3.skybox, t.F2745) == 0)
			{
				LastEraseMessage = "Object already hidden";
				return LastEraseMessage;
			}
			eraseUndoStack.Push(t);
			LastEraseMessage = "Erased: " + t.F2742;
			return LastEraseMessage;
		}
		ResourceSpawnpoint val4 = FindResourceSpawnpoint(transform);
		if (val4 != null)
		{
			string f;
			if (val4.asset != null && !string.IsNullOrEmpty(((Asset)val4.asset).FriendlyName))
			{
				f = ((Asset)val4.asset).FriendlyName;
			}
			else
			{
				f = ((val4.asset != null) ? val4.asset.resourceName : "Resource");
			}
			T0232 t2 = new T0232
			{
				F2742 = f,
				F2744 = val4
			};
			if (CollectRenderers(val4.model, t2.F2745) + CollectRenderers(val4.skybox, t2.F2745) + CollectRenderers(val4.stump, t2.F2745) == 0)
			{
				LastEraseMessage = "Resource already hidden";
				return LastEraseMessage;
			}
			eraseUndoStack.Push(t2);
			LastEraseMessage = "Erased: " + t2.F2742;
			return LastEraseMessage;
		}
		Transform val5 = M2605(transform);
		T0232 t3 = new T0232
		{
			F2742 = GetObjectLabel(((Object)val5).name)
		};
		if (CollectRenderers(val5, t3.F2745) == 0)
		{
			LastEraseMessage = "Object already hidden";
			return LastEraseMessage;
		}
		eraseUndoStack.Push(t3);
		LastEraseMessage = "Erased: " + t3.F2742;
		return LastEraseMessage;
	}

	private static string GetObjectLabel(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "Object";
		}
		int num = P_0.IndexOf("(Clone)", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			P_0 = P_0.Substring(0, num).Trim();
		}
		if (!string.IsNullOrEmpty(P_0))
		{
			return P_0;
		}
		return "Object";
	}

	private int CollectRenderers(Transform P_0, List<T0231> P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return 0;
		}
		F2672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
		int num = 0;
		for (int i = 0; i < F2672.Count; i++)
		{
			Renderer val = F2672[i];
			if (!((Object)(object)val == (Object)null) && (val.enabled || !val.forceRenderingOff))
			{
				P_1.Add(new T0231
				{
					Rend = val,
					OrigEnabled = val.enabled,
					OrigForceOff = val.forceRenderingOff
				});
				val.forceRenderingOff = true;
				val.enabled = false;
				num++;
			}
		}
		F2672.Clear();
		return num;
	}

	private void M2598()
	{
		foreach (T0232 item in eraseUndoStack)
		{
			if (item == null)
			{
				continue;
			}
			for (int i = 0; i < item.F2745.Count; i++)
			{
				Renderer rend = item.F2745[i].Rend;
				if (!((Object)(object)rend == (Object)null))
				{
					if (!rend.forceRenderingOff)
					{
						rend.forceRenderingOff = true;
					}
					if (rend.enabled)
					{
						rend.enabled = false;
					}
				}
			}
		}
	}

	public string UndoErase()
	{
		if (eraseUndoStack.Count == 0)
		{
			LastEraseMessage = "Nothing to undo";
			return LastEraseMessage;
		}
		T0232 t = eraseUndoStack.Pop();
		RestoreErasedObject(t);
		LastEraseMessage = "Restored: " + t.F2742;
		return LastEraseMessage;
	}

	public void RestoreAllErased()
	{
		while (eraseUndoStack.Count > 0)
		{
			RestoreErasedObject(eraseUndoStack.Pop());
		}
		LastEraseMessage = "Restored all crosshair erasures";
	}

	private static void RestoreErasedObject(T0232 P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < P_0.F2745.Count; i++)
			{
				T0231 t = P_0.F2745[i];
				if ((Object)(object)t.Rend != (Object)null)
				{
					t.Rend.forceRenderingOff = t.OrigForceOff;
					t.Rend.enabled = t.OrigEnabled;
				}
			}
		}
		catch
		{
		}
	}

	private ResourceSpawnpoint FindResourceSpawnpoint(Transform P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		if (F2695 != null)
		{
			try
			{
				object obj = F2695.Invoke(null, new object[1] { P_0 });
				ResourceSpawnpoint val = (ResourceSpawnpoint)((obj is ResourceSpawnpoint) ? obj : null);
				if (val != null)
				{
					return val;
				}
			}
			catch
			{
			}
		}
		F2671.Clear();
		LevelGround.GatherAllTrees(F2671);
		for (int i = 0; i < F2671.Count; i++)
		{
			ResourceSpawnpoint val2 = F2671[i];
			if (val2 != null && (((Object)(object)val2.model != (Object)null && P_0.IsChildOf(val2.model)) || ((Object)(object)val2.skybox != (Object)null && P_0.IsChildOf(val2.skybox)) || ((Object)(object)val2.stump != (Object)null && P_0.IsChildOf(val2.stump))))
			{
				return val2;
			}
		}
		return null;
	}

	private LevelObject FindLevelObject(Transform P_0)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		if (F2694 != null)
		{
			try
			{
				object obj = F2694.Invoke(null, new object[1] { ((Component)P_0).gameObject });
				LevelObject val = (LevelObject)((obj is LevelObject) ? obj : null);
				if (val != null)
				{
					return val;
				}
			}
			catch
			{
			}
		}
		List<LevelObject>[,] objects = LevelObjects.objects;
		if (objects == null)
		{
			return null;
		}
		Transform val2 = P_0;
		while ((Object)(object)val2.parent != (Object)null && (Object)(object)val2.parent != (Object)(object)LevelObjects.models)
		{
			val2 = val2.parent;
		}
		int length = objects.GetLength(0);
		int length2 = objects.GetLength(1);
		byte b = default;
		byte b2 = default;
		if (Regions.tryGetCoordinate(val2.position, out b, out b2))
		{
			int num = Mathf.Max(0, b - 1);
			int num2 = Mathf.Min(length - 1, b + 1);
			int num3 = Mathf.Max(0, b2 - 1);
			int num4 = Mathf.Min(length2 - 1, b2 + 1);
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					List<LevelObject> list = objects[i, j];
					if (list == null)
					{
						continue;
					}
					for (int k = 0; k < list.Count; k++)
					{
						LevelObject val3 = list[k];
						if (val3 != null && ((Object)(object)val3.transform == (Object)(object)val2 || (Object)(object)val3.skybox == (Object)(object)val2 || ((Object)(object)val3.transform != (Object)null && P_0.IsChildOf(val3.transform))))
						{
							return val3;
						}
					}
				}
			}
		}
		return null;
	}

	private static Transform M2604()
	{
		if (!(F2741 != null))
		{
			return null;
		}
		object value = F2741.GetValue(null);
		return (Transform)((value is Transform) ? value : null);
	}

	private static Transform M2605(Transform P_0)
	{
		Transform val = M2604();
		Transform val2 = P_0;
		while ((Object)(object)val2.parent != (Object)null)
		{
			Transform parent = val2.parent;
			if ((Object)(object)parent == (Object)(object)LevelGround.models || (Object)(object)parent == (Object)(object)LevelGround.models2 || (Object)(object)parent == (Object)(object)LevelObjects.models || ((Object)(object)val != (Object)null && (Object)(object)parent == (Object)(object)val))
			{
				return val2;
			}
			string text = ((Object)parent).name ?? "";
			if (text.IndexOf("Region", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Trees", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Objects", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Barricades", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Structures", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Roads", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return val2;
			}
			val2 = parent;
		}
		return val2;
	}

	private void ApplyGrassRemoval(bool P_0)
	{
		try
		{
			if (P_0)
			{
				if (!F2716)
				{
					F2717 = FoliageSettings.enabled;
					if ((Object)(object)FoliageSystem.instance != (Object)null)
					{
						F2718 = ((Behaviour)FoliageSystem.instance).enabled;
					}
					F2716 = true;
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
						M2607(activeTerrains[i]);
					}
				}
				M2607(LevelGround.terrain);
				M2607(LevelGround.terrain2);
			}
			else
			{
				if (!F2716)
				{
					return;
				}
				if (!config.IsActive || !config.HideGrass)
				{
					FoliageSettings.enabled = F2717;
					if ((Object)(object)FoliageSystem.instance != (Object)null)
					{
						((Behaviour)FoliageSystem.instance).enabled = F2718;
					}
					foreach (T0230 value in F2719.Values)
					{
						if (!((Object)(object)value.TerrainRef == (Object)null))
						{
							value.TerrainRef.drawTreesAndFoliage = value.DrawFoliage;
							value.TerrainRef.detailObjectDistance = value.DetailDist;
							value.TerrainRef.detailObjectDensity = value.DetailDensity;
						}
					}
				}
				F2719.Clear();
				F2716 = false;
			}
		}
		catch
		{
		}
	}

	private void M2607(Terrain P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F2719.ContainsKey(instanceID))
			{
				F2719[instanceID] = new T0230
				{
					TerrainRef = P_0,
					DrawFoliage = P_0.drawTreesAndFoliage,
					DetailDist = P_0.detailObjectDistance,
					DetailDensity = P_0.detailObjectDensity
				};
			}
			P_0.drawTreesAndFoliage = false;
			P_0.detailObjectDistance = 0f;
			P_0.detailObjectDensity = 0f;
		}
	}

	private void ApplyTreeRemoval(bool P_0, bool P_1, bool P_2)
	{
		RestoreRenderers();
		if (!P_0 && !P_1 && !P_2)
		{
			return;
		}
		try
		{
			Material val = (P_1 ? M2643() : null);
			F2671.Clear();
			LevelGround.GatherAllTrees(F2671);
			for (int i = 0; i < F2671.Count; i++)
			{
				ResourceSpawnpoint val2 = F2671[i];
				if (val2 == null)
				{
					continue;
				}
				if (M2609(val2.asset))
				{
					if (P_2)
					{
						F2680++;
						HideRenderers(val2.model);
						HideRenderers(val2.skybox);
						HideRenderers(val2.stump);
					}
				}
				else if (P_0)
				{
					F2680++;
					HideRenderers(val2.model);
					HideRenderers(val2.skybox);
					HideRenderers(val2.stump);
				}
				else if (P_1)
				{
					F2680++;
					HideRenderers(val2.skybox);
					ApplyReplacementMaterial(val2.model, val, true);
				}
			}
		}
		catch
		{
		}
	}

	private static bool M2609(ResourceAsset P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (P_0 == null)
		{
			return false;
		}
		if ((int)P_0.chart == 10)
		{
			return true;
		}
		string text = P_0.resourceName ?? "";
		string text2 = ((Asset)P_0).FriendlyName ?? "";
		string text3 = ((Asset)P_0).name ?? "";
		if (M2620(text) || M2620(text2) || M2620(text3))
		{
			return true;
		}
		if (M2621(text) || M2621(text2) || M2621(text3))
		{
			return false;
		}
		if (P_0.log == 0 && P_0.stick == 0)
		{
			return !P_0.isForage;
		}
		return false;
	}

	private void HideRenderers(Transform P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		F2672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
		for (int i = 0; i < F2672.Count; i++)
		{
			Renderer val = F2672[i];
			if (!((Object)(object)val == (Object)null))
			{
				int instanceID = ((Object)val).GetInstanceID();
				if (!F2676.ContainsKey(instanceID))
				{
					F2676[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				if (!val.forceRenderingOff)
				{
					val.forceRenderingOff = true;
				}
			}
		}
		F2672.Clear();
	}

	private static bool M2611(Material P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		string text = ((Object)P_0).name ?? "";
		if (text.IndexOf("Bark", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Trunk", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Wood", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Log", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Stem", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("Stump", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2612(Material P_0)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0.shader == (Object)null)
		{
			return false;
		}
		if (M2611(P_0))
		{
			return false;
		}
		string text = ((Object)P_0).name ?? "";
		if (text.IndexOf("Leaf", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Leaves", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foliage", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Frond", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Needle", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Canopy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Crown", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bush", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Card", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Billboard", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Branch", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		string text2 = ((Object)P_0.shader).name ?? "";
		if (text2.IndexOf("Foliage", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Leaves", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Card", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Billboard", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Cutout", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("SpeedTree", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (P_0.IsKeywordEnabled("_ALPHATEST_ON") || P_0.renderQueue >= 2425)
		{
			return true;
		}
		return false;
	}

	private Mesh SplitMeshSubmeshes(Mesh P_0, bool[] P_1, int P_2)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || !P_0.isReadable || P_2 <= 0 || P_0.subMeshCount != P_1.Length)
		{
			return null;
		}
		uint num = 0u;
		for (int i = 0; i < P_1.Length && i < 16; i++)
		{
			if (!P_1[i])
			{
				num |= (uint)(1 << i);
			}
		}
		long key = (long)(((ulong)(uint)((Object)P_0).GetInstanceID() << 16) | num);
		if (F2679.TryGetValue(key, out var value))
		{
			return value;
		}
		if (F2679.Count >= 128)
		{
			return null;
		}
		try
		{
			Mesh val = new Mesh
			{
				name = "__thojyy_trunk_" + ((Object)P_0).name,
				hideFlags = (HideFlags)61
			};
			val.vertices = P_0.vertices;
			Vector3[] normals = P_0.normals;
			if (normals != null && normals.Length != 0)
			{
				val.normals = normals;
			}
			Vector4[] tangents = P_0.tangents;
			if (tangents != null && tangents.Length != 0)
			{
				val.tangents = tangents;
			}
			Vector2[] uv = P_0.uv;
			if (uv != null && uv.Length != 0)
			{
				val.uv = uv;
			}
			Color32[] colors = P_0.colors32;
			if (colors != null && colors.Length != 0)
			{
				val.colors32 = colors;
			}
			val.subMeshCount = P_2;
			int num2 = 0;
			for (int j = 0; j < P_1.Length; j++)
			{
				if (!P_1[j])
				{
					val.SetTriangles(P_0.GetTriangles(j), num2++);
				}
			}
			val.bounds = P_0.bounds;
			val.UploadMeshData(true);
			F2679[key] = val;
			return val;
		}
		catch
		{
			F2679[key] = null;
			return null;
		}
	}

	private void ApplyReplacementMaterial(Transform P_0, Material P_1, bool P_2)
	{
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null)
		{
			return;
		}
		F2672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
		for (int i = 0; i < F2672.Count; i++)
		{
			Renderer val = F2672[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			int instanceID = ((Object)val).GetInstanceID();
			if ((P_2 && (F2677.ContainsKey(instanceID) || F2676.ContainsKey(instanceID))) || (!P_2 && hiddenRenderers.ContainsKey(instanceID)))
			{
				continue;
			}
			Material[] sharedMaterials = val.sharedMaterials;
			if (sharedMaterials == null || sharedMaterials.Length == 0)
			{
				continue;
			}
			string text = ((Object)((Component)val).gameObject).name ?? "";
			if ((text.IndexOf("Skybox", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Card", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Billboard", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Leaves", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Leaf", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Canopy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foliage", StringComparison.OrdinalIgnoreCase) >= 0) && sharedMaterials.Length == 1 && !M2611(sharedMaterials[0]))
			{
				if (P_2)
				{
					F2676[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				else
				{
					hiddenRenderers[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				val.forceRenderingOff = true;
				continue;
			}
			bool[] array = new bool[sharedMaterials.Length];
			int num = 0;
			int num2 = 0;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (M2611(sharedMaterials[j]))
				{
					num2++;
				}
				else if (M2612(sharedMaterials[j]))
				{
					array[j] = true;
					num++;
				}
			}
			if (num == 0 && sharedMaterials.Length >= 2)
			{
				if (num2 > 0)
				{
					for (int k = 0; k < sharedMaterials.Length; k++)
					{
						if (!M2611(sharedMaterials[k]))
						{
							array[k] = true;
							num++;
						}
					}
				}
				else
				{
					for (int l = 1; l < sharedMaterials.Length; l++)
					{
						array[l] = true;
						num++;
					}
				}
			}
			if (num == 0)
			{
				continue;
			}
			if (num == sharedMaterials.Length)
			{
				if (P_2)
				{
					F2676[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				else
				{
					hiddenRenderers[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				val.forceRenderingOff = true;
				continue;
			}
			int num3 = sharedMaterials.Length - num;
			MeshFilter val2 = ((val is MeshRenderer) ? ((Component)val).GetComponent<MeshFilter>() : null);
			Mesh val3 = (((Object)(object)val2 != (Object)null) ? val2.sharedMesh : null);
			Mesh val4 = (((Object)(object)val3 != (Object)null) ? SplitMeshSubmeshes(val3, array, num3) : null);
			Material[] array2;
			if ((Object)(object)val4 != (Object)null)
			{
				array2 = new Material[num3];
				int num4 = 0;
				for (int m = 0; m < sharedMaterials.Length; m++)
				{
					if (!array[m])
					{
						array2[num4++] = sharedMaterials[m];
					}
				}
				val2.sharedMesh = val4;
			}
			else
			{
				array2 = new Material[sharedMaterials.Length];
				for (int n = 0; n < sharedMaterials.Length; n++)
				{
					array2[n] = (array[n] ? P_1 : sharedMaterials[n]);
				}
			}
			T0229 t = new T0229
			{
				Rend = val,
				Filter = (((Object)(object)val4 != (Object)null) ? val2 : null),
				OrigMesh = (((Object)(object)val4 != (Object)null) ? val3 : null),
				OrigMats = sharedMaterials,
				OrigShadow = val.shadowCastingMode
			};
			if (P_2)
			{
				F2677[instanceID] = t;
				F2678.Add(t);
			}
			else
			{
				F2674.Add(t);
			}
			val.sharedMaterials = array2;
			val.shadowCastingMode = (ShadowCastingMode)0;
		}
		F2672.Clear();
	}

	private void RestoreRenderers()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Renderer, bool> value in F2676.Values)
		{
			try
			{
				if ((Object)(object)value.Key != (Object)null)
				{
					value.Key.forceRenderingOff = value.Value;
				}
			}
			catch
			{
			}
		}
		F2676.Clear();
		for (int i = 0; i < F2678.Count; i++)
		{
			T0229 t = F2678[i];
			try
			{
				if ((Object)(object)t.Filter != (Object)null && (Object)(object)t.OrigMesh != (Object)null)
				{
					t.Filter.sharedMesh = t.OrigMesh;
				}
				if ((Object)(object)t.Rend != (Object)null && t.OrigMats != null)
				{
					t.Rend.sharedMaterials = t.OrigMats;
					t.Rend.shadowCastingMode = t.OrigShadow;
				}
			}
			catch
			{
			}
		}
		F2677.Clear();
		F2678.Clear();
		F2680 = 0;
	}

	private void M2616()
	{
		M2618();
		F2675 = 0;
		if (!F2703 && !F2704 && !F2705 && !F2706 && !F2707 && !F2708 && !F2710 && !F2701 && !F2702)
		{
			return;
		}
		try
		{
			List<LevelObject>[,] objects = LevelObjects.objects;
			if (objects == null)
			{
				return;
			}
			Material val = ((F2702 && !F2701) ? M2643() : null);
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
						LevelObject val2 = list[k];
						if (val2 == null)
						{
							continue;
						}
						switch (M2619(val2))
						{
						case 1:
							F2675++;
							M2617(val2.transform);
							M2617(val2.skybox);
							break;
						case 2:
							if ((Object)(object)val != (Object)null)
							{
								F2675++;
								M2617(val2.skybox);
								ApplyReplacementMaterial(val2.transform, val, false);
							}
							break;
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private void M2617(Transform P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		F2672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
		for (int i = 0; i < F2672.Count; i++)
		{
			Renderer val = F2672[i];
			if (!((Object)(object)val == (Object)null))
			{
				int instanceID = ((Object)val).GetInstanceID();
				if (!hiddenRenderers.ContainsKey(instanceID))
				{
					hiddenRenderers[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				if (!val.forceRenderingOff)
				{
					val.forceRenderingOff = true;
				}
			}
		}
		F2672.Clear();
	}

	private void M2618()
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Renderer, bool> value in hiddenRenderers.Values)
		{
			try
			{
				if ((Object)(object)value.Key != (Object)null)
				{
					value.Key.forceRenderingOff = value.Value;
				}
			}
			catch
			{
			}
		}
		hiddenRenderers.Clear();
		for (int i = 0; i < F2674.Count; i++)
		{
			T0229 t = F2674[i];
			try
			{
				if ((Object)(object)t.Filter != (Object)null && (Object)(object)t.OrigMesh != (Object)null)
				{
					t.Filter.sharedMesh = t.OrigMesh;
				}
				if ((Object)(object)t.Rend != (Object)null && t.OrigMats != null)
				{
					t.Rend.sharedMaterials = t.OrigMats;
					t.Rend.shadowCastingMode = t.OrigShadow;
				}
			}
			catch
			{
			}
		}
		F2674.Clear();
	}

	private int M2619(LevelObject P_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected I4, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Invalid comparison between Unknown and I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		ObjectAsset asset = P_0.asset;
		if (asset == null)
		{
			return 0;
		}
		if (F2710 && (int)asset.chart == 9)
		{
			return 1;
		}
		if ((int)asset.type == 4)
		{
			return F2707 ? 1 : 0;
		}
		if ((int)asset.type == 2 && F2706)
		{
			return 1;
		}
		if (F2707 && (int)asset.type == 2 && (Object)(object)P_0.transform != (Object)null && (Object)(object)((Component)P_0.transform).GetComponentInChildren<Decal>(true) != (Object)null)
		{
			return 1;
		}
		string text = asset.objectName ?? P_0.name ?? "";
		string text2 = ((Asset)asset).FriendlyName ?? "";
		if ((int)asset.chart == 3 || (int)asset.chart == 4 || (int)asset.chart == 5 || (int)asset.chart == 6)
		{
			return 0;
		}
		if ((int)asset.chart == 10 || M2620(text) || M2620(text2))
		{
			return F2703 ? 1 : 0;
		}
		if (M2622(text, text2))
		{
			if (F2701 || F2702 || ((int)asset.type == 2 && F2706))
			{
				return 1;
			}
		}
		else if (M2624(text, text2))
		{
			if (F2701)
			{
				return 1;
			}
			if (F2702)
			{
				return 2;
			}
		}
		if (F2708)
		{
			if (M2626(text) || M2626(text2))
			{
				return 1;
			}
			if ((Object)(object)P_0.rubble != (Object)null && (int)asset.type != 0)
			{
				return 1;
			}
		}
		EObjectType type = asset.type;
		switch ((int)type)
		{
		case 0:
			return F2704 ? 1 : 0;
		case 1:
			return F2705 ? 1 : 0;
		case 2:
			return F2706 ? 1 : 0;
		default:
			if (!F2706 || !asset.IsClutter)
			{
				return 0;
			}
			return 1;
		}
	}

	private static bool M2620(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Rock", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Boulder", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Cliff", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Crag", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Metal_", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Ore", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Sulfur", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Crystal", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2621(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Pine", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Maple", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Birch", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Palm", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Oak", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Bush", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Berry", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Log", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2622(string P_0, string P_1)
	{
		if (!M2623(P_0))
		{
			return M2623(P_1);
		}
		return true;
	}

	private static bool M2623(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Planter", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Pot", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return false;
		}
		if (P_0.IndexOf("Bush", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Shrub", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Hedge", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Fern", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Ivy", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Weed", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2624(string P_0, string P_1)
	{
		if (!M2625(P_0))
		{
			return M2625(P_1);
		}
		return true;
	}

	private static bool M2625(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Treehouse", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Street", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Log", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Plank", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Stump", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Lumber", StringComparison.OrdinalIgnoreCase) >= 0 || P_0.IndexOf("Sawmill", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return false;
		}
		if (P_0.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Palm", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Pine_", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Birch_", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Maple_", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Willow", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2626(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Rubble", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Wreck", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Debris", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Ruins", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private void ApplyDecalRemoval(bool P_0)
	{
		try
		{
			if (P_0)
			{
				if (!F2720)
				{
					F2721 = DecalSystem.IsVisible;
					F2720 = true;
				}
				DecalSystem.IsVisible = false;
				M2628();
				return;
			}
			if (F2720)
			{
				DecalSystem.IsVisible = F2721;
				F2720 = false;
			}
			foreach (KeyValuePair<DecalRenderer, bool> value in F2685.Values)
			{
				if ((Object)(object)value.Key != (Object)null)
				{
					((Behaviour)value.Key).enabled = value.Value;
				}
			}
			F2685.Clear();
		}
		catch
		{
		}
	}

	private void M2628()
	{
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null)
		{
			DecalRenderer[] componentsInChildren = ((Component)instance).GetComponentsInChildren<DecalRenderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				M2629(componentsInChildren[i]);
			}
		}
		DecalRenderer[] array = Object.FindObjectsOfType<DecalRenderer>();
		if (array != null)
		{
			for (int j = 0; j < array.Length; j++)
			{
				M2629(array[j]);
			}
		}
	}

	private void M2629(DecalRenderer P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F2685.ContainsKey(instanceID))
			{
				F2685[instanceID] = new KeyValuePair<DecalRenderer, bool>(P_0, ((Behaviour)P_0).enabled);
			}
			if (((Behaviour)P_0).enabled)
			{
				((Behaviour)P_0).enabled = false;
			}
		}
	}

	private void ApplyWaterSurfaceRemoval(bool P_0)
	{
		InitReflection();
		try
		{
			if (P_0)
			{
				M2632();
				object obj = F2693?.GetValue(null);
				Transform val = (Transform)((obj is Transform) ? obj : null);
				if ((Object)(object)val != (Object)null)
				{
					M2634(val);
				}
				MeshRenderer[] array = Object.FindObjectsOfType<MeshRenderer>();
				foreach (MeshRenderer val2 in array)
				{
					if (!((Object)(object)val2 == (Object)null) && !((Object)((Component)val2).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal) && (((Component)val2).gameObject.layer == 4 || ((Object)((Component)val2).gameObject).name.IndexOf("Water_Tile", StringComparison.OrdinalIgnoreCase) >= 0))
					{
						M2635((Renderer)(object)val2);
					}
				}
				return;
			}
			if (!config.IsActive || !config.HideWaterSurface)
			{
				foreach (KeyValuePair<WaterVolume, bool> value in F2684.Values)
				{
					if ((Object)(object)value.Key != (Object)null)
					{
						value.Key.isSurfaceVisible = value.Value;
					}
				}
				foreach (KeyValuePair<Renderer, bool> value2 in F2683.Values)
				{
					if ((Object)(object)value2.Key != (Object)null)
					{
						value2.Key.forceRenderingOff = value2.Value;
					}
				}
			}
			F2684.Clear();
			F2683.Clear();
		}
		catch
		{
		}
	}

	private void M2631()
	{
		try
		{
			WaterVolumeManager val = VolumeManager<WaterVolume, WaterVolumeManager>.Get();
			if (val != null)
			{
				IReadOnlyList<WaterVolume> allVolumes = ((VolumeManager<WaterVolume, WaterVolumeManager>)(object)val).GetAllVolumes();
				if (allVolumes != null)
				{
					for (int i = 0; i < allVolumes.Count; i++)
					{
						M2633(allVolumes[i]);
					}
				}
			}
		}
		catch
		{
		}
		M2633(WaterVolumeManager.seaLevelVolume);
	}

	private void M2632()
	{
		M2631();
		WaterVolume[] array = Object.FindObjectsOfType<WaterVolume>();
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				M2633(array[i]);
			}
		}
	}

	private void M2633(WaterVolume P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			bool flag = F2684.ContainsKey(instanceID);
			if (!flag)
			{
				F2684[instanceID] = new KeyValuePair<WaterVolume, bool>(P_0, P_0.isSurfaceVisible);
			}
			if (P_0.isSurfaceVisible)
			{
				P_0.isSurfaceVisible = false;
			}
			if (!flag)
			{
				M2634(((Component)P_0).transform);
			}
		}
	}

	private void M2634(Transform P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			F2672.Clear();
			((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
			for (int i = 0; i < F2672.Count; i++)
			{
				M2635(F2672[i]);
			}
			F2672.Clear();
		}
	}

	private void M2635(Renderer P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F2683.ContainsKey(instanceID))
			{
				F2683[instanceID] = new KeyValuePair<Renderer, bool>(P_0, P_0.forceRenderingOff);
			}
			if (!P_0.forceRenderingOff)
			{
				P_0.forceRenderingOff = true;
			}
		}
	}

	private void ApplyBuildableRemoval(bool P_0)
	{
		try
		{
			if (!P_0)
			{
				foreach (KeyValuePair<Renderer, bool> value in F2681.Values)
				{
					if ((Object)(object)value.Key != (Object)null)
					{
						value.Key.forceRenderingOff = value.Value;
					}
				}
				F2681.Clear();
				F2682.Clear();
				return;
			}
			BarricadeRegion[,] regions = BarricadeManager.regions;
			if (regions != null)
			{
				int length = regions.GetLength(0);
				int length2 = regions.GetLength(1);
				for (int i = 0; i < length; i++)
				{
					for (int j = 0; j < length2; j++)
					{
						M2637(regions[i, j]);
					}
				}
			}
			IReadOnlyList<VehicleBarricadeRegion> vehicleRegions = BarricadeManager.vehicleRegions;
			if (vehicleRegions != null)
			{
				for (int k = 0; k < vehicleRegions.Count; k++)
				{
					M2637((BarricadeRegion)(object)vehicleRegions[k]);
				}
			}
			StructureRegion[,] regions2 = StructureManager.regions;
			if (regions2 != null)
			{
				int length3 = regions2.GetLength(0);
				int length4 = regions2.GetLength(1);
				for (int l = 0; l < length3; l++)
				{
					for (int m = 0; m < length4; m++)
					{
						StructureRegion val = regions2[l, m];
						if (((val != null) ? val.drops : null) != null)
						{
							for (int n = 0; n < val.drops.Count; n++)
							{
								StructureDrop val2 = val.drops[n];
								M2638((val2 != null) ? val2.model : null);
							}
						}
					}
				}
			}
			List<LevelBuildableObject>[,] buildables = LevelObjects.buildables;
			if (buildables == null)
			{
				return;
			}
			int length5 = buildables.GetLength(0);
			int length6 = buildables.GetLength(1);
			for (int num = 0; num < length5; num++)
			{
				for (int num2 = 0; num2 < length6; num2++)
				{
					List<LevelBuildableObject> list = buildables[num, num2];
					if (list != null)
					{
						for (int num3 = 0; num3 < list.Count; num3++)
						{
							LevelBuildableObject val3 = list[num3];
							M2638((val3 != null) ? val3.transform : null);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private void M2637(BarricadeRegion P_0)
	{
		if (((P_0 != null) ? P_0.drops : null) != null)
		{
			for (int i = 0; i < P_0.drops.Count; i++)
			{
				BarricadeDrop val = P_0.drops[i];
				M2638((val != null) ? val.model : null);
			}
		}
	}

	private void M2638(Transform P_0)
	{
		if ((Object)(object)P_0 == (Object)null || !F2682.Add(((Object)P_0).GetInstanceID()))
		{
			return;
		}
		F2672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F2672);
		for (int i = 0; i < F2672.Count; i++)
		{
			Renderer val = F2672[i];
			if (!((Object)(object)val == (Object)null))
			{
				int instanceID = ((Object)val).GetInstanceID();
				if (!F2681.ContainsKey(instanceID))
				{
					F2681[instanceID] = new KeyValuePair<Renderer, bool>(val, val.forceRenderingOff);
				}
				if (!val.forceRenderingOff)
				{
					val.forceRenderingOff = true;
				}
			}
		}
		F2672.Clear();
	}

	private void ApplyLightAndCloudRemoval(bool P_0)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		InitReflection();
		try
		{
			if (!P_0)
			{
				if (!config.IsActive || !config.MapBlackout)
				{
					foreach (KeyValuePair<Light, bool> value2 in F2686.Values)
					{
						if ((Object)(object)value2.Key != (Object)null)
						{
							((Behaviour)value2.Key).enabled = value2.Value;
						}
					}
				}
				F2686.Clear();
				if (!F2722)
				{
					return;
				}
				F2722 = false;
				if (!config.IsActive || !config.HideClouds)
				{
					Shader.EnableKeyword("WITH_CLOUDS");
					object obj = F2691?.GetValue(null);
					Material val = (Material)((obj is Material) ? obj : null);
					if ((Object)(object)val != (Object)null)
					{
						val.EnableKeyword("WITH_CLOUDS");
					}
				}
				return;
			}
			Light[] array = Object.FindObjectsOfType<Light>();
			foreach (Light val2 in array)
			{
				if (!((Object)(object)val2 == (Object)null) && (int)val2.type != 1 && !((Object)((Component)val2).gameObject).name.StartsWith("__thojyy_", StringComparison.Ordinal))
				{
					int instanceID = ((Object)val2).GetInstanceID();
					if (!F2686.ContainsKey(instanceID))
					{
						F2686[instanceID] = new KeyValuePair<Light, bool>(val2, ((Behaviour)val2).enabled);
					}
					if (((Behaviour)val2).enabled)
					{
						((Behaviour)val2).enabled = false;
					}
				}
			}
			F2722 = true;
			Shader.DisableKeyword("WITH_CLOUDS");
			object obj2 = F2691?.GetValue(null);
			Material val3 = (Material)((obj2 is Material) ? obj2 : null);
			if ((Object)(object)val3 != (Object)null)
			{
				val3.DisableKeyword("WITH_CLOUDS");
			}
			if (!(F2692?.GetValue(null) is Array array2))
			{
				return;
			}
			for (int j = 0; j < array2.Length; j++)
			{
				object value = array2.GetValue(j);
				ParticleSystem val4 = (ParticleSystem)((value is ParticleSystem) ? value : null);
				if (val4 != null && (Object)(object)val4 != (Object)null)
				{
					val4.Stop(true);
					val4.Clear(true);
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyDrawDistanceBoost(bool P_0, float P_1, float P_2)
	{
		try
		{
			Camera instance = MainCamera.instance;
			if (P_0)
			{
				if (!F2723)
				{
					F2724 = LevelObjects.RegularObjectMaxDistance;
					F2725 = LevelObjects.SkyboxObjectMaxDistance;
					F2726 = LevelGround.RegularTreeMaxDistance;
					F2727 = LevelGround.SkyboxTreeMaxDistance;
					F2728 = LevelRoads.RoadMaxDistance;
					F2729 = FoliageSettings.drawDistance;
					F2723 = true;
				}
				if ((Object)(object)instance != (Object)null && ((Object)(object)F2739 != (Object)(object)instance || F2730 == null))
				{
					float[] layerCullDistances = instance.layerCullDistances;
					if (layerCullDistances != null && layerCullDistances.Length == 32)
					{
						F2730 = (float[])layerCullDistances.Clone();
						F2739 = instance;
					}
				}
				float num = Mathf.Clamp(P_1, 0.05f, 1.5f);
				float num2 = Mathf.Clamp(P_2, 0.05f, 1.5f);
				float num3 = ((F2724 > 10f) ? F2724 : 300f);
				float num4 = ((F2725 > 20f) ? F2725 : 900f);
				float num5 = ((F2726 > 10f) ? F2726 : 300f);
				float num6 = ((F2727 > 20f) ? F2727 : 900f);
				float num7 = ((F2728 > 20f) ? F2728 : 512f);
				LevelObjects.RegularObjectMaxDistance = Mathf.Max(18f, num3 * num);
				LevelObjects.SkyboxObjectMaxDistance = Mathf.Max(25f, num4 * num);
				LevelGround.RegularTreeMaxDistance = Mathf.Max(18f, num5 * num2);
				LevelGround.SkyboxTreeMaxDistance = Mathf.Max(25f, num6 * num2);
				LevelRoads.RoadMaxDistance = Mathf.Max(40f, num7 * num);
				FoliageSettings.drawDistance = Mathf.Clamp(Mathf.RoundToInt((float)Mathf.Max(1, F2729) * num), 1, 5);
				if ((Object)(object)instance != (Object)null && F2730 != null && F2730.Length == 32)
				{
					float[] array = (float[])F2730.Clone();
					array[14] = Mathf.Max(18f, ((F2730[14] > 1f) ? F2730[14] : num5) * num2);
					array[15] = Mathf.Max(22f, ((F2730[15] > 1f) ? F2730[15] : num3) * num);
					array[16] = Mathf.Max(16f, ((F2730[16] > 1f) ? F2730[16] : (num3 * 0.7f)) * num);
					array[17] = Mathf.Max(10f, ((F2730[17] > 1f) ? F2730[17] : (num3 * 0.35f)) * num);
					array[18] = Mathf.Max(30f, ((F2730[18] > 1f) ? F2730[18] : num4) * Mathf.Max(num, num2));
					F2731 = array;
					instance.layerCullDistances = array;
				}
				ForceInstantLevelLoad();
			}
			else if (F2723)
			{
				LevelObjects.RegularObjectMaxDistance = F2724;
				LevelObjects.SkyboxObjectMaxDistance = F2725;
				LevelGround.RegularTreeMaxDistance = F2726;
				LevelGround.SkyboxTreeMaxDistance = F2727;
				LevelRoads.RoadMaxDistance = F2728;
				FoliageSettings.drawDistance = F2729;
				Camera val = (((Object)(object)F2739 != (Object)null) ? F2739 : instance);
				if ((Object)(object)val != (Object)null && F2730 != null && (!config.IsActive || !config.WorldDrawDistBoost))
				{
					val.layerCullDistances = (float[])F2730.Clone();
				}
				F2731 = null;
				F2730 = null;
				F2739 = null;
				F2723 = false;
				ForceInstantLevelLoad();
			}
		}
		catch
		{
		}
	}

	private void ApplyLowGraphicsMode(bool P_0)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (P_0)
			{
				if (!F2732)
				{
					F2733 = QualitySettings.shadows;
					F2734 = QualitySettings.shadowDistance;
					F2735 = QualitySettings.lodBias;
					F2736 = QualitySettings.pixelLightCount;
					F2737 = QualitySettings.softParticles;
					F2738 = QualitySettings.realtimeReflectionProbes;
					F2732 = true;
				}
				QualitySettings.shadows = (ShadowQuality)0;
				QualitySettings.shadowDistance = 0f;
				QualitySettings.lodBias = Mathf.Min((F2735 > 0.05f) ? F2735 : 1f, 0.55f);
				QualitySettings.pixelLightCount = 0;
				QualitySettings.softParticles = false;
				QualitySettings.realtimeReflectionProbes = false;
			}
			else if (F2732)
			{
				QualitySettings.shadows = F2733;
				QualitySettings.shadowDistance = F2734;
				QualitySettings.lodBias = F2735;
				QualitySettings.pixelLightCount = F2736;
				QualitySettings.softParticles = F2737;
				QualitySettings.realtimeReflectionProbes = F2738;
				F2732 = false;
			}
		}
		catch
		{
		}
	}

	private static void ForceInstantLevelLoad()
	{
		typeof(LevelObjects).GetProperty("shouldInstantlyLoad", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, true, null);
		typeof(LevelGround).GetProperty("shouldInstantlyLoad", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, true, null);
	}

	private Material M2643()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2690 != (Object)null)
		{
			return F2690;
		}
		Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		F2690 = new Material(val)
		{
			hideFlags = (HideFlags)61
		};
		if (F2690.HasProperty("_Color"))
		{
			F2690.SetColor("_Color", new Color(0f, 0f, 0f, 0f));
		}
		if (F2690.HasProperty("_SrcBlend"))
		{
			F2690.SetInt("_SrcBlend", 0);
		}
		if (F2690.HasProperty("_DstBlend"))
		{
			F2690.SetInt("_DstBlend", 1);
		}
		if (F2690.HasProperty("_ZWrite"))
		{
			F2690.SetInt("_ZWrite", 0);
		}
		if (F2690.HasProperty("_ZTest"))
		{
			F2690.SetInt("_ZTest", 1);
		}
		if (F2690.HasProperty("_ColorMask"))
		{
			F2690.SetInt("_ColorMask", 0);
		}
		F2690.renderQueue = 1998;
		return F2690;
	}

	private void DisableAllRemovals()
	{
		ApplyGrassRemoval(false);
		RestoreRenderers();
		M2618();
		F2675 = 0;
		ApplyDecalRemoval(false);
		ApplyWaterSurfaceRemoval(false);
		ApplyBuildableRemoval(false);
		ApplyLightAndCloudRemoval(false);
		ApplyDrawDistanceBoost(false, 1f, 1f);
		ApplyLowGraphicsMode(false);
		M2647();
		F2698 = false;
	}

	public void ResetAll(bool P_0)
	{
		if (P_0)
		{
			DisableAllRemovals();
			{
				foreach (T0232 item in eraseUndoStack)
				{
					RestoreErasedObject(item);
				}
				return;
			}
		}
		if (eraseUndoStack.Count > 0)
		{
			M2598();
		}
	}

	public void RestoreAll()
	{
		DisableAllRemovals();
		RestoreAllErased();
	}

	private void M2647()
	{
		F2700 = (F2701 = (F2702 = (F2703 = (F2704 = (F2705 = (F2706 = (F2707 = (F2708 = (F2709 = (F2710 = (F2711 = (F2712 = (F2713 = false)))))))))))));
		F2714 = (F2715 = -1f);
	}

	private void M2648()
	{
		try
		{
			if (F2716)
			{
				FoliageSettings.enabled = F2717;
				if ((Object)(object)FoliageSystem.instance != (Object)null)
				{
					((Behaviour)FoliageSystem.instance).enabled = F2718;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (F2720)
			{
				DecalSystem.IsVisible = F2721;
			}
			foreach (KeyValuePair<DecalRenderer, bool> value in F2685.Values)
			{
				if ((Object)(object)value.Key != (Object)null)
				{
					((Behaviour)value.Key).enabled = value.Value;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (F2722)
			{
				Shader.EnableKeyword("WITH_CLOUDS");
			}
		}
		catch
		{
		}
		try
		{
			if (F2723)
			{
				LevelObjects.RegularObjectMaxDistance = F2724;
				LevelObjects.SkyboxObjectMaxDistance = F2725;
				LevelGround.RegularTreeMaxDistance = F2726;
				LevelGround.SkyboxTreeMaxDistance = F2727;
				LevelRoads.RoadMaxDistance = F2728;
				FoliageSettings.drawDistance = F2729;
			}
		}
		catch
		{
		}
		try
		{
			if (F2732)
			{
				ApplyLowGraphicsMode(false);
			}
		}
		catch
		{
		}
		F2732 = false;
		hiddenRenderers.Clear();
		F2674.Clear();
		F2675 = 0;
		F2676.Clear();
		F2677.Clear();
		F2678.Clear();
		F2680 = 0;
		foreach (Mesh value2 in F2679.Values)
		{
			if ((Object)(object)value2 != (Object)null)
			{
				Object.Destroy((Object)(object)value2);
			}
		}
		F2679.Clear();
		F2681.Clear();
		F2682.Clear();
		F2683.Clear();
		F2684.Clear();
		F2685.Clear();
		F2686.Clear();
		F2719.Clear();
		eraseUndoStack.Clear();
		F2671.Clear();
		F2672.Clear();
		F2687 = null;
		F2688 = null;
		F2716 = false;
		F2720 = false;
		F2722 = false;
		F2723 = false;
		F2731 = null;
		F2730 = null;
		F2739 = null;
		F2698 = false;
		M2647();
	}

	public void Shutdown()
	{
		if (WorldState.InWorld && Level.isLoaded)
		{
			RestoreAll();
		}
		M2648();
		if ((Object)(object)F2690 != (Object)null)
		{
			Object.Destroy((Object)(object)F2690);
			F2690 = null;
		}
	}
}
