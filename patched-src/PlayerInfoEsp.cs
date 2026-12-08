using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SDG.Unturned;
using UnityEngine;

public class PlayerInfoEsp
{
	private struct T0118
	{
		public Transform Root;

		public Transform Pelvis;

		public Transform Spine;

		public Transform Skull;

		public Transform LShoulder;

		public Transform LArm;

		public Transform LHand;

		public Transform LHook;

		public Transform RShoulder;

		public Transform RArm;

		public Transform RHand;

		public Transform RHook;

		public Transform LHip;

		public Transform LLeg;

		public Transform LFoot;

		public Transform RHip;

		public Transform RLeg;

		public Transform RFoot;

		public bool HadPelvis;

		public bool HadSpine;

		public bool HadSkull;

		public bool Valid;
	}

	private struct T0119
	{
		public bool Present;

		public Vector3 World;

		public float Depth;

		public Vector2 Gui;

		public bool GuiValid;
	}

	private struct T0120
	{
		public Transform Root;

		public Vector3[] RelOffsets;

		public bool[] Valid;

		public int LastFrame;
	}

	private struct T0121
	{
		public float X;

		public float Y;

		public string Text;

		public Color Col;

		public Color AccentCol;

		public Vector2 BadgeSize;

		public bool Centered;

		public bool Big;

		public bool Small;

		public bool Pill;
	}

	private struct T0122 : IEquatable<T0122>
	{
		public int EntityId;

		public int CategoryTag;

		public bool Equals(T0122 P_0)
		{
			if (EntityId == P_0.EntityId)
			{
				return CategoryTag == P_0.CategoryTag;
			}
			return false;
		}

		public override bool Equals(object P_0)
		{
			if (P_0 is T0122 t)
			{
				return Equals(t);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (EntityId * 397) ^ CategoryTag;
		}
	}

	private struct T0123
	{
		public string Prefix;

		public string Suffix;

		public int Value1;

		public int Value2;

		public string Formatted;
	}

	private struct T0124
	{
		public ItemDrop Drop;

		public string Label;

		public Color Col;

		public bool IsWishlist;
	}

	private struct T0125
	{
		public BarricadeDrop Drop;

		public InteractableGenerator Gen;

		public InteractableBed Bed;

		public InteractableSentry Sentry;

		public int Category;

		public bool IsLocked;

		public string BaseName;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct T0126
	{
		public float[] F1173;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct T0127
	{
		public int F1174;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct T0128
	{
		public Vector3 F1175;

		public float F1176;
	}

	private readonly CheatConfig config;

	public int F1120;

	public int F1121;

	public int F1122;

	public int F1123;

	public int F1124;

	public int F1125;

	public int F1126;

	public int F1127;

	public int F1128;

	public int F1129;

	public int F1130;

	public int F1131;

	public int F1132;

	private Carepackage[] carepackages = Array.Empty<Carepackage>();

	private float F1134;

	private InteractableObjectNPC[] npcs = Array.Empty<InteractableObjectNPC>();

	private float F1136;

	private readonly List<(string name, Vector3 pos)> F1137 = new List<(string, Vector3)>();

	private bool F1138;

	private readonly List<T0124> items = new List<T0124>(128);

	private readonly List<T0125> worldObjects = new List<T0125>(128);

	private readonly List<ResourceSpawnpoint> resources = new List<ResourceSpawnpoint>(128);

	private float F1142;

	private float offlineEspLogTime;
	private int offlineEspRectFails;

	private Vector3 F1143;

	private int F1144;

	private readonly List<T0121> labels = new List<T0121>(256);

	private static readonly string[] distanceLabels = BuildDistanceLabels();

	private static readonly string[] distanceLabelsCeil = BuildDistanceLabelsCeil();

	private static readonly Dictionary<T0122, T0123> labelCache = new Dictionary<T0122, T0123>(256);

	private static readonly Dictionary<int, T0118> skeletonCache = new Dictionary<int, T0118>(256);

	private static readonly Dictionary<int, T0120> boneOffsetCache = new Dictionary<int, T0120>(256);

	private static readonly List<Transform> F1151 = new List<Transform>(64);

	private static readonly List<int> F1152 = new List<int>(64);

	private static readonly Vector3[] F1153 = new Vector3[18];

	private static readonly bool[] F1154 = new bool[18];

	private static readonly T0119[] F1155 = new T0119[18];

	private static readonly Vector2[] F1156 = new Vector2[12];

	private static readonly int[] F1157 = new int[7] { 8, 7, 6, 2, 9, 10, 11 };

	private static readonly int[] F1158 = new int[7] { 14, 13, 12, 0, 15, 16, 17 };

	private static readonly int[] F1159 = new int[4] { 0, 1, 2, 3 };

	private static readonly Vector3[] F1160 = new Vector3[8];

	private static readonly float[] F1161 = new float[8];

	private static readonly int[] F1162 = new int[18];

	private static readonly Vector2[] F1163 = new Vector2[32];

	private static readonly bool[] F1164 = new bool[32];

	private static readonly float[] F1165 = new float[32];

	private const int F1166 = 512;

	private static readonly int[] F1167 = new int[512];

	private static readonly float[] F1168 = new float[512];

	private static readonly Vector2[] F1169 = new Vector2[512];

	private static readonly bool[] F1170 = new bool[512];

	private static readonly int[,] F1171 = new int[12, 2]
	{
		{ 0, 1 },
		{ 1, 2 },
		{ 2, 3 },
		{ 3, 0 },
		{ 4, 5 },
		{ 5, 6 },
		{ 6, 7 },
		{ 7, 4 },
		{ 0, 4 },
		{ 1, 5 },
		{ 2, 6 },
		{ 3, 7 }
	};

	public static readonly Color[] rarityColors = new Color[6]
	{
		new Color(0.85f, 0.85f, 0.85f),
		new Color(0.35f, 0.85f, 0.35f),
		new Color(0.3f, 0.55f, 1f),
		new Color(0.7f, 0.35f, 1f),
		new Color(1f, 0.25f, 0.6f),
		new Color(1f, 0.55f, 0.1f)
	};

	public IReadOnlyList<Carepackage> ActivePackages => carepackages;

	public IReadOnlyList<InteractableObjectNPC> ActiveNpcs => npcs;

	private static string[] BuildDistanceLabels()
	{
		string[] array = new string[2501];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i + "m";
		}
		return array;
	}

	private static string[] BuildDistanceLabelsCeil()
	{
		string[] array = new string[201];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i + " HP";
		}
		return array;
	}

	public static string FormatDistance(float P_0)
	{
		int num = Mathf.RoundToInt(P_0);
		if ((uint)num < (uint)distanceLabels.Length)
		{
			return distanceLabels[num];
		}
		return num + "m";
	}

	public static string FormatDistanceCeil(float P_0)
	{
		int num = Mathf.CeilToInt(P_0);
		if ((uint)num < (uint)distanceLabelsCeil.Length)
		{
			return distanceLabelsCeil[num];
		}
		return num + " HP";
	}

	private static string M1386(int P_0, int P_1, string P_2, string P_3, string P_4, int P_5, int P_6)
	{
		T0122 key = new T0122
		{
			EntityId = P_0,
			CategoryTag = P_1
		};
		if (labelCache.TryGetValue(key, out var value) && value.Value1 == P_5 && value.Value2 == P_6 && string.Equals(value.Prefix, P_2, StringComparison.Ordinal) && string.Equals(value.Suffix, P_3, StringComparison.Ordinal))
		{
			return value.Formatted;
		}
		if (labelCache.Count > 2048)
		{
			labelCache.Clear();
		}
		string text = (P_2 ?? string.Empty) + P_4 + (P_3 ?? string.Empty);
		labelCache[key] = new T0123
		{
			Prefix = P_2,
			Suffix = P_3,
			Value1 = P_5,
			Value2 = P_6,
			Formatted = text
		};
		return text;
	}

	public void RefreshNpcs()
	{
		if (!(Time.realtimeSinceStartup < F1136))
		{
			F1136 = Time.realtimeSinceStartup + 2f;
			npcs = Object.FindObjectsOfType<InteractableObjectNPC>() ?? Array.Empty<InteractableObjectNPC>();
		}
	}

	public PlayerInfoEsp(CheatConfig P_0)
	{
		config = P_0;
	}

	public void Reset()
	{
		F1138 = false;
		F1137.Clear();
		carepackages = Array.Empty<Carepackage>();
		npcs = Array.Empty<InteractableObjectNPC>();
		F1136 = 0f;
		items.Clear();
		worldObjects.Clear();
		resources.Clear();
		F1142 = 0f;
		skeletonCache.Clear();
		boneOffsetCache.Clear();
		labelCache.Clear();
	}

	public void Draw(Camera P_0)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7)
		{
			return;
		}
		F1120 = (F1121 = (F1122 = (F1123 = (F1124 = (F1125 = (F1126 = 0))))));
		F1127 = (F1128 = (F1129 = (F1130 = (F1131 = (F1132 = 0)))));
		if (!config.IsEspAllowed || !config.EspMaster || (Object)(object)P_0 == (Object)null)
		{
			return;
		}
		long num = PerformanceStats.Timestamp();
		try
		{
			Vector3 position = ((Component)P_0).transform.position;
			RefreshEntityCaches(position);
			labels.Clear();
			float num2 = Mathf.Repeat(Time.realtimeSinceStartup * 0.22f, 1f);
			Vector2 snaplineOrigin = GetSnaplineOrigin();
			GraphicsDraw.SetCamera(P_0);
			try
			{
				if (GraphicsDraw.BeginGl2D())
				{
					try
					{
						if (config.PlayerEsp)
						{
							try
							{
								DrawPlayerEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.NpcEsp)
						{
							try
							{
								DrawNpcEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.ZombieEsp)
						{
							try
							{
								DrawZombieEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.AnimalEsp)
						{
							try
							{
								DrawAnimalEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.ItemEsp)
						{
							try
							{
								DrawItemEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.VehicleEsp)
						{
							try
							{
								DrawVehicleEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.AirdropEsp)
						{
							try
							{
								DrawAirdropEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.BedEsp || config.FlagEsp || config.StorageEsp || config.SentryEsp)
						{
							try
							{
								DrawWorldObjectEsp(P_0, position, snaplineOrigin, num2);
							}
							catch
							{
							}
						}
						if (config.ResourceEsp)
						{
							try
							{
								DrawResourceEsp(P_0, position, num2);
							}
							catch
							{
							}
						}
						if (config.LocationEsp)
						{
							try
							{
								DrawLocationEsp(P_0, position, num2);
							}
							catch
							{
							}
						}
					}
					finally
					{
						GraphicsDraw.EndGl();
					}
				}
				bool flag = false;
				int espStyle = config.EspStyle;
				for (int i = 0; i < labels.Count; i++)
				{
					T0121 value = labels[i];
					if (value.Pill)
					{
						value.BadgeSize = GraphicsDraw.GetTextSize(value.Text, value.Big, espStyle);
						labels[i] = value;
						flag = true;
					}
				}
				if (flag && espStyle != 1 && espStyle != 3 && GraphicsDraw.BeginGl2D())
				{
					try
					{
						for (int j = 0; j < labels.Count; j++)
						{
							T0121 t = labels[j];
							if (t.Pill)
							{
								GraphicsDraw.DrawBadgeBackground(t.X, t.Y, t.BadgeSize, t.Col.a, t.AccentCol, 0.62f, espStyle);
							}
						}
					}
					finally
					{
						GraphicsDraw.EndGl();
					}
				}
				bool flag2 = labels.Count > 48;
				for (int k = 0; k < labels.Count; k++)
				{
					T0121 t2 = labels[k];
					if (t2.Pill)
					{
						GraphicsDraw.DrawBadgeText(t2.X, t2.Y, t2.BadgeSize, t2.Text, t2.Col, t2.Big, espStyle);
					}
					else if (t2.Small)
					{
						GraphicsDraw.DrawSmallText(t2.X, t2.Y, t2.Text, t2.Col, t2.Centered, !flag2);
					}
					else
					{
						GraphicsDraw.DrawText(t2.X, t2.Y, t2.Text, t2.Col, t2.Centered, t2.Big);
					}
				}
			}
			finally
			{
				GraphicsDraw.ResetCamera();
			}
		}
		finally
		{
			PerformanceStats.AddEspTime(num);
		}
	}

	private Vector2 GetSnaplineOrigin()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Screen.width * 0.5f;
		return config.SnaplineOrigin switch
		{
			1 => new Vector2(num, (float)Screen.height * 0.5f), 
			2 => new Vector2(num, 0f), 
			_ => new Vector2(num, (float)Screen.height), 
		};
	}

	private Color GetEspColor(Color P_0, float P_1, float P_2, float P_3, int P_4)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (config.EspColorMode == 1)
		{
			float num = Mathf.Clamp01(P_1 / Mathf.Max(1f, P_2));
			Color val = new Color(1f, 0.28f, 0.34f);
			Color val2 = new Color(1f, 0.85f, 0.25f);
			Color val3 = new Color(0.28f, 0.82f, 1f);
			if (!(num < 0.5f))
			{
				return Color.Lerp(val2, val3, (num - 0.5f) * 2f);
			}
			return Color.Lerp(val, val2, num * 2f);
		}
		if (config.EspColorMode == 2)
		{
			return Color.HSVToRGB(Mathf.Repeat(P_3 + (float)P_4 * 0.045f, 1f), 0.78f, 1f);
		}
		return P_0;
	}

	private static float GetDistanceAlpha(float P_0, float P_1)
	{
		float num = Mathf.Clamp01((P_0 - P_1 * 0.55f) / Mathf.Max(1f, P_1 * 0.45f));
		return Mathf.Lerp(1f, 0.58f, num);
	}

	private void QueueLabel(float P_0, float P_1, string P_2, Color P_3, bool P_4 = true, bool P_5 = false, bool P_6 = false, bool P_7 = false, Color P_8 = default(Color))
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		labels.Add(new T0121
		{
			X = P_0,
			Y = P_1,
			Text = P_2,
			Col = P_3,
			AccentCol = ((P_8.a > 0.01f) ? P_8 : P_3),
			Centered = P_4,
			Big = P_5,
			Small = P_6,
			Pill = P_7
		});
	}

	private void DrawEspBox(Camera P_0, Transform P_1, float P_2, float P_3, Rect P_4, Color P_5)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (config.EspBoxFill && config.BoxStyle != 4)
		{
			float num = Mathf.Round(P_4.x) + 1f;
			float num2 = Mathf.Round(P_4.y) + 1f;
			float num3 = Mathf.Max(0f, Mathf.Round(P_4.width) - 2f);
			float num4 = Mathf.Max(0f, Mathf.Round(P_4.height) - 2f);
			if (num3 > 1f && num4 > 1f)
			{
				GraphicsDraw.FillRectGradientGl(num, num2, num3, num4, new Color(P_5.r, P_5.g, P_5.b, P_5.a * 0.11f), new Color(0.03f, 0.04f, 0.07f, P_5.a * 0.05f));
			}
		}
		switch (config.BoxStyle)
		{
		case 1:
			GraphicsDraw.DrawCornerBox(P_4.x, P_4.y, P_4.width, P_4.height, P_5, true);
			break;
		case 2:
			GraphicsDraw.DrawCornerBracketBox(P_4.x, P_4.y, P_4.width, P_4.height, P_5);
			break;
		case 3:
			GraphicsDraw.DrawGlassPanel(P_4.x, P_4.y, P_4.width, P_4.height, P_5);
			break;
		case 4:
			if ((Object)(object)P_1 != (Object)null)
			{
				GraphicsDraw.DrawWorldBox3D(P_0, P_1, new Vector3(0f, P_2 * 0.5f, 0f), new Vector3(P_3, P_2, P_3), P_5);
			}
			else
			{
				GraphicsDraw.DrawCornerBox(P_4.x, P_4.y, P_4.width, P_4.height, P_5, true);
			}
			break;
		case 5:
			GraphicsDraw.DrawRoundedOutline(P_4.x, P_4.y, P_4.width, P_4.height, P_5);
			break;
		default:
			GraphicsDraw.FillRoundedRect(P_4.x, P_4.y, P_4.width, P_4.height, P_5);
			break;
		}
	}

	private void DrawVerticalBar(float P_0, float P_1, float P_2, float P_3, Color P_4, float P_5 = 1f)
	{
		GraphicsDraw.DrawVerticalSlider(P_0, P_1, P_2, P_3, P_5, config.EspStyle == 2);
	}

	private static void M1396(Vector2 P_0, float P_1, Color P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		GraphicsDraw.FillDiamondGl(P_0, P_1 + 1.1f, new Color(0.02f, 0.03f, 0.05f, 0.78f * P_2.a));
		GraphicsDraw.FillDiamondGl(P_0, P_1, P_2);
	}

	private int ComputeCacheKey()
	{
		return ((((((((((527 + (config.ItemEsp ? 1 : 0)) * 31 + config.ItemMinRarity) * 31 + config.ItemCategoryFilter) * 31 + Mathf.RoundToInt(config.ItemMaxDistance)) * 31 + (config.ItemWishlistEnabled ? 1 : 0) + (config.ItemWishlistOnlyInEsp ? 2 : 0)) * 31 + Mathf.RoundToInt(config.ItemWishlistRange) * 31 + config.ItemWishlistColorIdx) * 31 + ((config.ItemWishlistQuery != null) ? config.ItemWishlistQuery.GetHashCode() : 0)) * 31 + (config.BedEsp ? 1 : 0) + (config.FlagEsp ? 2 : 0) + (config.StorageEsp ? 4 : 0) + (config.SentryEsp ? 8 : 0) + (config.SentryShowGenerators ? 16 : 0)) * 31 + Mathf.RoundToInt(config.BedMaxDistance + config.FlagMaxDistance + config.StorageMaxDistance + config.SentryMaxDistance)) * 31 + (config.ResourceEsp ? 1 : 0)) * 31 + Mathf.RoundToInt(config.ResourceMaxDistance);
	}

	private void RefreshEntityCaches(Vector3 P_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num = ComputeCacheKey();
		Vector3 val = P_0 - F1143;
		bool flag = val.sqrMagnitude > 36f;
		if (((realtimeSinceStartup >= F1142) | flag) || num != F1144)
		{
			F1142 = realtimeSinceStartup + 0.18f;
			F1143 = P_0;
			F1144 = num;
			if (config.ItemEsp)
			{
				RefreshItems(P_0);
			}
			else
			{
				items.Clear();
			}
			if (config.BedEsp || config.FlagEsp || config.StorageEsp || config.SentryEsp)
			{
				RefreshWorldObjects(P_0);
			}
			else
			{
				worldObjects.Clear();
			}
			if (config.ResourceEsp)
			{
				RefreshResources(P_0);
			}
			else
			{
				resources.Clear();
			}
		}
		if (config.NpcEsp)
		{
			RefreshNpcs();
		}
		else
		{
			npcs = Array.Empty<InteractableObjectNPC>();
		}
	}

	private void RefreshItems(Vector3 P_0)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected I4, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Invalid comparison between Unknown and I4
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		items.Clear();
		ItemRegion[,] regions = ItemManager.regions;
		if (regions == null)
		{
			return;
		}
		float num = config.ItemMaxDistance * config.ItemMaxDistance;
		float num2 = (config.ItemWishlistEnabled ? Mathf.Max(config.ItemMaxDistance, config.ItemWishlistRange) : config.ItemMaxDistance);
		float num3 = num2 * num2;
		float num4 = config.ItemWishlistRange * config.ItemWishlistRange;
		Color val = UiTheme.M0468(config.ItemWishlistColorIdx);
		int length = regions.GetLength(0);
		int length2 = regions.GetLength(1);
		WorldToRegionRange(P_0, length, length2, num2, out var num5, out var num6, out var num7, out var num8);
		for (int i = num5; i <= num6; i++)
		{
			for (int j = num7; j <= num8; j++)
			{
				ItemRegion val2 = regions[i, j];
				if (((val2 != null) ? val2.drops : null) == null || val2.drops.Count == 0)
				{
					continue;
				}
				for (int k = 0; k < val2.drops.Count; k++)
				{
					ItemDrop val3 = val2.drops[k];
					Transform val4 = ((val3 != null) ? val3.model : null);
					if ((Object)(object)val4 == (Object)null)
					{
						continue;
					}
					Vector3 val5 = val4.position - P_0;
					float sqrMagnitude = val5.sqrMagnitude;
					if (sqrMagnitude > num3)
					{
						continue;
					}
					ItemAsset val6 = (((Object)(object)val3.interactableItem != (Object)null) ? val3.interactableItem.asset : null);
					if (val6 == null)
					{
						continue;
					}
					bool flag = ItemGrabber.IsWishlisted(config, val6);
					if (flag)
					{
						if (sqrMagnitude > num4)
						{
							continue;
						}
					}
					else if ((config.ItemWishlistEnabled && config.ItemWishlistOnlyInEsp) || sqrMagnitude > num || (int)val6.rarity < config.ItemMinRarity || !IsItemEspVisible(val6.type, config.ItemCategoryFilter))
					{
						continue;
					}
					int num9 = (int)val6.rarity;
					byte b = (byte)((val3.interactableItem.item == null) ? 1 : val3.interactableItem.item.amount);
					string text = ((b > 1) ? $"{val6.itemName} x{b}" : val6.itemName);
					string label = (flag ? (text + " [WISH]") : text);
					Color col = (flag ? val : rarityColors[Mathf.Clamp(num9, 0, rarityColors.Length - 1)]);
					items.Add(new T0124
					{
						Drop = val3,
						Label = label,
						Col = col,
						IsWishlist = flag
					});
				}
			}
		}
	}

	private void RefreshWorldObjects(Vector3 P_0)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Invalid comparison between Unknown and I4
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Invalid comparison between Unknown and I4
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Invalid comparison between Unknown and I4
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Invalid comparison between Unknown and I4
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Invalid comparison between Unknown and I4
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Invalid comparison between Unknown and I4
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Invalid comparison between Unknown and I4
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Invalid comparison between Unknown and I4
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Invalid comparison between Unknown and I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Invalid comparison between Unknown and I4
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Invalid comparison between Unknown and I4
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Invalid comparison between Unknown and I4
		worldObjects.Clear();
		BarricadeRegion[,] regions = BarricadeManager.regions;
		if (regions == null)
		{
			return;
		}
		float num = Mathf.Max(config.BedEsp ? config.BedMaxDistance : 0f, Mathf.Max(config.FlagEsp ? config.FlagMaxDistance : 0f, Mathf.Max(config.StorageEsp ? config.StorageMaxDistance : 0f, config.SentryEsp ? config.SentryMaxDistance : 0f)));
		if (num < 1f)
		{
			return;
		}
		float num2 = num * num;
		int length = regions.GetLength(0);
		int length2 = regions.GetLength(1);
		WorldToRegionRange(P_0, length, length2, num, out var num3, out var num4, out var num5, out var num6);
		for (int i = num3; i <= num4; i++)
		{
			for (int j = num5; j <= num6; j++)
			{
				BarricadeRegion val = regions[i, j];
				if (((val != null) ? val.drops : null) == null || val.drops.Count == 0)
				{
					continue;
				}
				for (int k = 0; k < val.drops.Count; k++)
				{
					BarricadeDrop val2 = val.drops[k];
					Transform val3 = ((val2 != null) ? val2.model : null);
					if ((Object)(object)val3 == (Object)null || val2.asset == null)
					{
						continue;
					}
					Vector3 val4 = val3.position - P_0;
					if (val4.sqrMagnitude > num2)
					{
						continue;
					}
					EBuild build = val2.asset.build;
					InteractableBed bed = null;
					InteractableSentry sentry = null;
					InteractableGenerator gen = null;
					int num7;
					if ((int)build == 4)
					{
						num7 = 0;
						if (!config.BedEsp)
						{
							continue;
						}
						Interactable interactable = val2.interactable;
						bed = (InteractableBed)(object)((interactable is InteractableBed) ? interactable : null);
					}
					else if ((int)build == 18 || (int)build == 19)
					{
						num7 = 1;
						if (!config.FlagEsp)
						{
							continue;
						}
					}
					else if ((int)build == 6 || (int)build == 20 || (int)build == 35 || (int)build == 30)
					{
						num7 = 2;
						if (!config.StorageEsp)
						{
							continue;
						}
					}
					else if ((int)build == 27 || (int)build == 28)
					{
						num7 = 3;
						if (!config.SentryEsp)
						{
							continue;
						}
						Interactable interactable2 = val2.interactable;
						sentry = (InteractableSentry)(object)((interactable2 is InteractableSentry) ? interactable2 : null);
					}
					else
					{
						if ((int)build != 12 && (int)build != 25 && (int)build != 21 && (int)build != 14 && (int)build != 31)
						{
							continue;
						}
						num7 = 4;
						if (!config.SentryEsp || !config.SentryShowGenerators)
						{
							continue;
						}
						Interactable interactable3 = val2.interactable;
						gen = (InteractableGenerator)(object)((interactable3 is InteractableGenerator) ? interactable3 : null);
					}
					bool isLocked = false;
					if (num7 == 2 && config.StorageShowLocked && val2.asset.isLocked)
					{
						BarricadeData serversideData = val2.GetServersideData();
						isLocked = serversideData == null || serversideData.owner > 0L;
					}
					worldObjects.Add(new T0125
					{
						Drop = val2,
						Bed = bed,
						Sentry = sentry,
						Gen = gen,
						Category = num7,
						IsLocked = isLocked,
						BaseName = ((ItemAsset)val2.asset).itemName
					});
				}
			}
		}
	}

	private void RefreshResources(Vector3 P_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		resources.Clear();
		float num = config.ResourceMaxDistance * config.ResourceMaxDistance;
		int wORLD_SIZE = Regions.WORLD_SIZE;
		WorldToRegionRange(P_0, wORLD_SIZE, wORLD_SIZE, config.ResourceMaxDistance, out var num2, out var num3, out var num4, out var num5);
		for (int i = num2; i <= num3; i++)
		{
			for (int j = num4; j <= num5; j++)
			{
				List<ResourceSpawnpoint> treesOrNullInRegion = LevelGround.GetTreesOrNullInRegion((byte)i, (byte)j);
				if (treesOrNullInRegion == null)
				{
					continue;
				}
				for (int k = 0; k < treesOrNullInRegion.Count; k++)
				{
					ResourceSpawnpoint val = treesOrNullInRegion[k];
					if (val != null && !val.isDead && val.asset != null)
					{
						Vector3 val2 = val.point - P_0;
						if (!(val2.sqrMagnitude > num))
						{
							resources.Add(val);
						}
					}
				}
			}
		}
	}

	private void DrawPlayerEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected I4, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Invalid comparison between Unknown and I4
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		float num = config.PlayerMaxDistance * config.PlayerMaxDistance;
		Color val = UiTheme.M0468(config.PlayerColorIdx);
		Player localPlayer = Player.LocalPlayer;
		int num2 = 0;
		List<SteamPlayer> clients = Provider.clients;
		if (clients == null)
		{
			return;
		}
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		int espStyle = config.EspStyle;
		float num3 = espStyle switch
		{
			1 => 15f, 
			3 => 13f, 
			2 => 19f, 
			_ => 17f, 
		};
		float num4 = espStyle switch
		{
			3 => 5f, 
			2 => 7f, 
			_ => 6f, 
		};
		string text = espStyle switch
		{
			3 => " ", 
			2 => " | ", 
			_ => "  ·  ", 
		};
		for (int i = 0; i < clients.Count; i++)
		{
			try
			{
				SteamPlayer val2 = clients[i];
				Player val3 = ((val2 != null) ? val2.player : null);
				if ((Object)(object)val3 == (Object)null || (Object)(object)((Component)val3).transform == (Object)null || ((Object)(object)val3.life != (Object)null && val3.life.isDead))
				{
					continue;
				}
				bool flag = (Object)(object)val3 == (Object)(object)localPlayer;
				if (flag && (!config.PlayerSelfThirdPerson || (Object)(object)val3.look == (Object)null || (int)val3.look.perspective != 1))
				{
					continue;
				}
				bool flag2 = !flag && AdminWatcher.M1611(localPlayer, val3);
				if ((!flag && config.PlayerEspIgnoreGroup) & flag2)
				{
					continue;
				}
				Vector3 position = ((Component)val3).transform.position;
				Vector3 val4 = position - PlayerManager.CulledPosition;
				if (val4.sqrMagnitude < 4f)
				{
					continue;
				}
				val4 = position - P_1;
				float sqrMagnitude = val4.sqrMagnitude;
				if (sqrMagnitude > num)
				{
					continue;
				}
				float num5 = 1.96f;
				if ((Object)(object)val3.stance != (Object)null)
				{
					EPlayerStance stance = val3.stance.stance;
					switch ((int)stance - 1)
					{
					case 4:
						num5 = 0.74f;
						break;
					case 3:
					case 5:
					case 6:
						num5 = 1.32f;
						break;
					case 0:
						num5 = 1.42f;
						break;
					}
				}
				Rect val5;
				Vector2 val6;
				if (!TryGetWorldRect(P_0, position, num5, 0.42f, out val5, out val6))
				{
					offlineEspRectFails++;
					if (!GraphicsDraw.WorldToScreen(P_0, position, out var feet) || !GraphicsDraw.WorldToScreen(P_0, position + Vector3.up * num5, out var head))
					{
						continue;
					}
					float boxHeight = Mathf.Abs(feet.y - head.y);
					if (boxHeight < 8f)
					{
						float depth = Mathf.Max(0.07f, GraphicsDraw.GetViewDepth(P_0, position));
						float focal = (float)P_0.pixelHeight * 0.5f / Mathf.Max(0.08f, Mathf.Tan(P_0.fieldOfView * 0.5f * ((float)Math.PI / 180f)));
						boxHeight = Mathf.Clamp(num5 * focal / depth, 8f, 220f);
					}
					float boxWidth = Mathf.Max(4f, boxHeight * 0.42f);
					float centerX = (feet.x + head.x) * 0.5f;
					val5 = new Rect(centerX - boxWidth * 0.5f, Mathf.Min(feet.y, head.y), boxWidth, boxHeight);
					val6 = feet;
				}
				float num6 = Mathf.Sqrt(sqrMagnitude);
				bool flag3 = num6 < 2.6f;
				Rect val7 = ClipRectToScreen(val5, flag3, Screen.width, Screen.height, out var flag4);
				if (flag3 && !flag4)
				{
					if (config.PlayerSnapline)
					{
						GraphicsDraw.DrawRectBorder(P_2, val6, val, config.SnaplineStyle);
					}
					F1120++;
					num2++;
					continue;
				}
				float distanceAlpha = GetDistanceAlpha(num6, config.PlayerMaxDistance);
				ulong num7 = AdminWatcher.M1612(val2, val3);
				int num8 = ((!flag) ? config.GetRelationKind(num7) : 0);
				bool flag5 = !flag && (AdminWatcher.M1615(val2) || (int)val3.AdminUsageFlags > 0);
				Color val8 = val;
				if (!flag && config.PlayerEspShowRelations)
				{
					if (num8 == 1)
					{
						val8 = new Color(0.2f, 0.92f, 0.56f);
					}
					else if (flag2)
					{
						val8 = new Color(0.24f, 0.78f, 0.98f);
					}
					else if (num8 == 2)
					{
						val8 = new Color(0.98f, 0.22f, 0.34f);
					}
					else if (flag5)
					{
						val8 = new Color(0.98f, 0.74f, 0.16f);
					}
				}
				Color val9 = ((!flag && config.PlayerEspShowRelations && ((num8 != 0) | flag2 | flag5)) ? val8 : GetEspColor(val8, num6, config.PlayerMaxDistance, P_3, num2));
				val9.a *= distanceAlpha;
				Transform val10;
				if ((Object)(object)val3.animator != (Object)null && (Object)(object)val3.animator.thirdSkeleton != (Object)null)
				{
					val10 = val3.animator.thirdSkeleton;
				}
				else
				{
					val10 = (((Object)(object)val3.third != (Object)null) ? val3.third : ((Component)val3).transform);
				}
				if (config.PlayerSkeleton && sqrMagnitude < 32400f)
				{
					DrawSkeleton(P_0, val10, position, val9, num6, true);
				}
				if (config.PlayerBox)
				{
					DrawEspBox(P_0, ((Component)val3).transform, num5, 0.74f, val7, val9);
				}
				if (config.PlayerHealth)
				{
					float num9 = ((num6 < 2.6f) ? Mathf.Clamp(val7.x - num4, 4f, (float)Screen.width - 10f) : (val7.x - num4));
					float num16;
					int num17;
					if ((((Object)(object)val3.life == (Object)null) | flag | inSingleplayerWorld) || val3.life.health > 0)
					{
						float num10 = (((Object)(object)val3.life != (Object)null) ? ((float)(int)val3.life.health) : 100f);
						float num11 = Mathf.Clamp01(num10 / 100f);
						DrawVerticalBar(num9, val7.y, val7.height, num11, GraphicsDraw.HealthColor(num11), distanceAlpha);
						if (num11 < 0.99f && num6 < 160f)
						{
							float num12 = Mathf.Clamp(val7.y + val7.height * (1f - num11) - 6f, val7.y - 4f, val7.yMax - 9f);
							int num13 = Mathf.RoundToInt(num10);
							PlayerInfoEsp playerInfoEsp = this;
							float num14 = num9 - 8f;
							float num15 = num12;
							string text2;
							if ((uint)num13 > 200u)
							{
								text2 = num13.ToString();
							}
							else
							{
								text2 = ((num13 == 100) ? "100" : num13.ToString());
							}
							playerInfoEsp.QueueLabel(num14, num15, text2, new Color(0.95f, 0.97f, 1f, distanceAlpha), true, false, true);
						}
					}
					else if (HitFeedback.M1209(val3, out num16, out num17))
					{
						float num18 = Mathf.Clamp01(num16 / 100f);
						DrawVerticalBar(num9, val7.y, val7.height, num18, GraphicsDraw.HealthColor(num18), distanceAlpha);
						if (num6 < 160f)
						{
							float num19 = Mathf.Clamp(val7.y + val7.height * (1f - num18) - 6f, val7.y - 4f, val7.yMax - 9f);
							QueueLabel(num9 - 10f, num19, "~" + Mathf.RoundToInt(num16), new Color(1f, 0.88f, 0.56f, distanceAlpha), true, false, true);
						}
					}
					else
					{
						GraphicsDraw.DrawSliderTrack(num9, val7.y, val7.height, distanceAlpha, config.EspStyle == 2);
						if (num6 < 75f)
						{
							QueueLabel(num9 - 6f, val7.y - 2f, "?", new Color(0.66f, 0.73f, 0.84f, distanceAlpha * 0.85f), true, false, true);
						}
					}
				}
				if (config.PlayerHeadDot)
				{
					Vector3 val11 = M1410(FindSkull(val10), position + Vector3.up * (num5 * 0.89f), 1f);
					if (GraphicsDraw.WorldToScreen(P_0, val11, out var val12))
					{
						GraphicsDraw.DrawDiamondMarker(val12, 3.6f, new Color(0.98f, 0.3f, 0.39f, distanceAlpha));
					}
				}
				float num20 = ((num6 < 2.6f) ? Mathf.Clamp(val7.center.x, 42f, (float)Screen.width - 42f) : val7.center.x);
				if (config.PlayerName)
				{
					SteamPlayerID playerID = val2.playerID;
					string text3;
					if (playerID == null)
					{
						text3 = "Player";
					}
					else if (string.IsNullOrEmpty(playerID.characterName))
					{
						text3 = ((!string.IsNullOrEmpty(playerID.playerName)) ? playerID.playerName : "Player");
					}
					else
					{
						text3 = playerID.characterName;
					}
					if (!flag && config.PlayerEspShowRelations)
					{
						if (num8 == 1)
						{
							text3 += " [FR]";
						}
						else if (flag2)
						{
							text3 += " [GRP]";
						}
						else if (num8 == 2)
						{
							text3 += " [KOS]";
						}
						else if (flag5)
						{
							text3 += " [ADM]";
						}
					}
					float num21 = ((num6 < 2.6f) ? Mathf.Clamp(val7.y - num3, 16f, (float)Screen.height - 34f) : (val7.y - num3));
					QueueLabel(num20, num21, text3, new Color(0.97f, 0.98f, 1f, distanceAlpha), true, false, false, true, val9);
				}
				string text4 = ((config.PlayerWeapon && (Object)(object)val3.equipment != (Object)null && val3.equipment.HasValidUseable && val3.equipment.asset != null) ? val3.equipment.asset.itemName : null);
				string text5 = (config.PlayerDistance ? FormatDistance(num6) : null);
				string text6 = ((!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5)) ? M1386(((Object)val3).GetInstanceID(), 10 + espStyle, text4, text5, text, Mathf.RoundToInt(num6), espStyle) : (text4 ?? text5));
				if (!string.IsNullOrEmpty(text6))
				{
					Color val13 = ((!string.IsNullOrEmpty(text4)) ? new Color(0.84f, 0.89f, 0.97f, distanceAlpha) : new Color(0.68f, 0.74f, 0.84f, distanceAlpha));
					float num22 = ((num6 < 2.6f) ? Mathf.Clamp(val7.yMax + 3f, 28f, (float)Screen.height - 16f) : (val7.yMax + 3f));
					QueueLabel(num20, num22, text6, val13, true, false, true);
				}
				if (config.PlayerSnapline)
				{
					Vector2 val14 = (Vector2)((num6 < 2.6f && !GraphicsDraw.IsPointOnScreen(val6, 8f)) ? new Vector2(num20, Mathf.Clamp(val7.yMax, 4f, (float)Screen.height - 2f)) : val6);
					GraphicsDraw.DrawRectBorder(P_2, val14, val9, config.SnaplineStyle);
				}
				F1120++;
				num2++;
			}
			catch
			{
			}
		}
		if (OfflineRuntime.DebugFeatures && Time.realtimeSinceStartup >= offlineEspLogTime)
		{
			offlineEspLogTime = Time.realtimeSinceStartup + 2f;
			Debug.Log((object)("[thojyy.cc] player ESP clients=" + clients.Count + " drawn=" + num2 + " rectFails=" + offlineEspRectFails + " playerEsp=" + config.PlayerEsp + " box=" + config.PlayerBox));
		}
	}

	private void DrawNpcEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		if (npcs == null || npcs.Length == 0)
		{
			return;
		}
		float num = config.NpcMaxDistance * config.NpcMaxDistance;
		Color val = UiTheme.M0468(config.NpcColorIdx);
		int espStyle = config.EspStyle;
		float num2 = espStyle switch
		{
			1 => 16f, 
			3 => 14f, 
			2 => 20f, 
			_ => 18f, 
		};
		float num3 = espStyle switch
		{
			3 => 5f, 
			2 => 7f, 
			_ => 6f, 
		};
		int num4 = 0;
		for (int i = 0; i < npcs.Length; i++)
		{
			try
			{
				InteractableObjectNPC val2 = npcs[i];
				if ((Object)(object)val2 == (Object)null || (Object)(object)((Component)val2).transform == (Object)null || !((Component)val2).gameObject.activeInHierarchy)
				{
					continue;
				}
				Vector3 position = ((Component)val2).transform.position;
				Vector3 val3 = position - P_1;
				float sqrMagnitude = val3.sqrMagnitude;
				if (sqrMagnitude > num || !TryGetWorldRect(P_0, position, 1.96f, 0.42f, out var val4, out var val5))
				{
					continue;
				}
				float num5 = Mathf.Sqrt(sqrMagnitude);
				Rect val6 = ClipRectToScreen(val4, num5 < 2.6f, Screen.width, Screen.height, out var flag);
				if (num5 < 2.6f && !flag)
				{
					if (config.NpcSnapline)
					{
						GraphicsDraw.DrawRectBorder(P_2, val5, val, config.SnaplineStyle);
					}
					F1121++;
					num4++;
					continue;
				}
				float distanceAlpha = GetDistanceAlpha(num5, config.NpcMaxDistance);
				Color espColor = GetEspColor(val, num5, config.NpcMaxDistance, P_3, num4);
				espColor.a *= distanceAlpha;
				if (config.NpcSkeleton && sqrMagnitude < 22500f)
				{
					DrawSkeleton(P_0, ((Component)val2).transform, position, espColor, num5, false);
				}
				if (config.NpcBox)
				{
					DrawEspBox(P_0, ((Component)val2).transform, 1.96f, 0.76f, val6, espColor);
				}
				if (config.NpcHealth)
				{
					DrawVerticalBar((num5 < 2.6f) ? Mathf.Clamp(val6.x - num3, 4f, (float)Screen.width - 10f) : (val6.x - num3), val6.y, val6.height, 1f, GraphicsDraw.HealthColor(1f), distanceAlpha);
				}
				if (config.NpcHeadDot)
				{
					Vector3 val7 = M1410(FindSkull(((Component)val2).transform), position + Vector3.up * 1.75f, 1f);
					if (GraphicsDraw.WorldToScreen(P_0, val7, out var val8))
					{
						GraphicsDraw.DrawDiamondMarker(val8, 3.6f, new Color(val.r, val.g, val.b, distanceAlpha));
					}
				}
				float num6 = ((num5 < 2.6f) ? Mathf.Clamp(val6.center.x, 42f, (float)Screen.width - 42f) : val6.center.x);
				if (config.NpcName)
				{
					string text = ((val2.npcAsset != null && !string.IsNullOrEmpty(val2.npcAsset.npcName)) ? val2.npcAsset.npcName : "Survivor");
					float num7 = ((num5 < 2.6f) ? Mathf.Clamp(val6.y - num2, 16f, (float)Screen.height - 34f) : (val6.y - num2));
					QueueLabel(num6, num7, text + "  ·  NPC", new Color(0.92f, 0.97f, 1f, distanceAlpha), true, false, false, true, espColor);
				}
				if (config.NpcDistance)
				{
					QueueLabel(num6, (num5 < 2.6f) ? Mathf.Clamp(val6.yMax + 3f, 28f, (float)Screen.height - 16f) : (val6.yMax + 3f), FormatDistance(num5), new Color(0.68f, 0.74f, 0.84f, distanceAlpha), true, false, true);
				}
				if (config.NpcSnapline)
				{
					GraphicsDraw.DrawRectBorder(P_2, (Vector2)((num5 < 2.6f && !GraphicsDraw.IsPointOnScreen(val5, 8f)) ? new Vector2(num6, Mathf.Clamp(val6.yMax, 4f, (float)Screen.height - 2f)) : val5), espColor, config.SnaplineStyle);
				}
				F1121++;
				num4++;
			}
			catch
			{
			}
		}
	}

	private void DrawZombieEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		if (ZombieManager.regions == null)
		{
			return;
		}
		float num = config.ZombieMaxDistance * config.ZombieMaxDistance;
		int num2 = 0;
		for (int i = 0; i < ZombieManager.regions.Length; i++)
		{
			ZombieRegion val = ZombieManager.regions[i];
			if (((val != null) ? val.zombies : null) == null)
			{
				continue;
			}
			for (int j = 0; j < val.zombies.Count; j++)
			{
				Zombie val2 = val.zombies[j];
				if ((Object)(object)val2 == (Object)null || (Object)(object)((Component)val2).transform == (Object)null || (val2.isDead && !config.ZombieShowDead) || (config.ZombieOnlySpecial && (int)val2.speciality == 1 && !val2.isBoss && !val2.isMega))
				{
					continue;
				}
				Vector3 position = ((Component)val2).transform.position;
				Vector3 val3 = position - P_1;
				float sqrMagnitude = val3.sqrMagnitude;
				if (sqrMagnitude > num)
				{
					continue;
				}
				float zombieBoxHeight = GetZombieBoxHeight(val2);
				if (!TryGetWorldRect(P_0, position, zombieBoxHeight, 0.45f, out var val4, out var val5))
				{
					continue;
				}
				float num3 = Mathf.Sqrt(sqrMagnitude);
				Rect val6 = ClipRectToScreen(val4, num3 < 3f, Screen.width, Screen.height, out var flag);
				if (num3 < 3f && !flag)
				{
					if (config.ZombieSnapline)
					{
						GraphicsDraw.DrawRectBorder(P_2, val5, GetZombieColor(val2), config.SnaplineStyle);
					}
					F1122++;
					num2++;
					continue;
				}
				float distanceAlpha = GetDistanceAlpha(num3, config.ZombieMaxDistance);
				Color val7;
				if (val2.isDead)
				{
					val7 = new Color(0.55f, 0.58f, 0.65f);
				}
				else
				{
					val7 = ((config.ZombieUseCustomColor && !val2.isBoss && !val2.isMega) ? UiTheme.M0468(config.ZombieColorIdx) : GetZombieColor(val2));
				}
				Color val8 = (Color)(val2.isDead ? new Color(0.55f, 0.58f, 0.65f, distanceAlpha * 0.75f) : GetEspColor(val7, num3, config.ZombieMaxDistance, P_3, num2));
				if (!val2.isDead)
				{
					val8.a *= distanceAlpha;
				}
				if (config.ZombieSkeleton && !val2.isDead && sqrMagnitude < 22500f)
				{
					DrawSkeleton(P_0, ((Component)val2).transform, position, val8, num3, val2.isBoss || val2.isMega || val2.isHunting);
				}
				if (config.ZombieBox)
				{
					DrawEspBox(P_0, ((Component)val2).transform, zombieBoxHeight, zombieBoxHeight * 0.42f, val6, val8);
				}
				float num4 = ((num3 < 3f) ? Mathf.Clamp(val6.center.x, 42f, (float)Screen.width - 42f) : val6.center.x);
				if (!val2.isDead)
				{
					float health = val2.GetHealth();
					float maxHealth = val2.GetMaxHealth();
					float num5 = ((maxHealth > 0f) ? (health / maxHealth) : 0f);
					if (config.ZombieHealth)
					{
						DrawVerticalBar((num3 < 3f) ? Mathf.Clamp(val6.x - 6f, 4f, (float)Screen.width - 10f) : (val6.x - 6f), val6.y, val6.height, num5, GraphicsDraw.HealthColor(num5), distanceAlpha);
					}
					if (config.ZombieHeadDot && GraphicsDraw.WorldToScreen(P_0, GetZombieHeadPosition(val2, true), out var val9))
					{
						GraphicsDraw.DrawDiamondMarker(val9, 3.2f, new Color(0.98f, 0.3f, 0.39f, distanceAlpha));
					}
					if (config.ZombieName)
					{
						bool flag2 = val2.isBoss || val2.isMega;
						float num6 = ((num3 < 3f) ? Mathf.Clamp(val6.y - (flag2 ? 17f : 14f), 16f, (float)Screen.height - 34f) : (val6.y - (flag2 ? 17f : 14f)));
						QueueLabel(num4, num6, GetZombieName(val2), new Color(0.95f, 0.96f, 0.99f, distanceAlpha), true, false, false, flag2, val8);
					}
					string text = (config.ZombieHealthText ? FormatDistanceCeil(health) : null);
					string text2 = (config.ZombieDistance ? FormatDistance(num3) : null);
					string text3 = ((!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2)) ? M1386(((Object)val2).GetInstanceID(), 2, text, text2, "  ·  ", Mathf.CeilToInt(health), Mathf.RoundToInt(num3)) : (text ?? text2));
					if (!string.IsNullOrEmpty(text3))
					{
						QueueLabel(num4, (num3 < 3f) ? Mathf.Clamp(val6.yMax + 3f, 28f, (float)Screen.height - 16f) : (val6.yMax + 3f), text3, new Color(0.76f, 0.81f, 0.89f, distanceAlpha), true, false, true);
					}
				}
				else if (config.ZombieName)
				{
					QueueLabel(num4, (num3 < 3f) ? Mathf.Clamp(val6.y - 14f, 16f, (float)Screen.height - 34f) : (val6.y - 14f), GetZombieName(val2) + " · Dead", new Color(0.62f, 0.65f, 0.72f, distanceAlpha * 0.75f), true, false, true);
				}
				if (config.ZombieSnapline)
				{
					GraphicsDraw.DrawRectBorder(P_2, (Vector2)((num3 < 3f && !GraphicsDraw.IsPointOnScreen(val5, 8f)) ? new Vector2(num4, Mathf.Clamp(val6.yMax, 4f, (float)Screen.height - 2f)) : val5), val8, config.SnaplineStyle);
				}
				F1122++;
				num2++;
			}
		}
	}

	public static float GetZombieBoxHeight(Zombie P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (P_0.isMega || P_0.isBoss)
		{
			return 3.2f;
		}
		if ((int)P_0.speciality == 3)
		{
			return 0.9f;
		}
		return 1.85f;
	}

	private static void TrimCaches()
	{
		if (skeletonCache.Count <= 768)
		{
			return;
		}
		F1152.Clear();
		foreach (KeyValuePair<int, T0118> item in skeletonCache)
		{
			if ((Object)(object)item.Value.Root == (Object)null)
			{
				F1152.Add(item.Key);
			}
		}
		for (int i = 0; i < F1152.Count; i++)
		{
			skeletonCache.Remove(F1152[i]);
		}
		F1152.Clear();
		if (skeletonCache.Count > 1024)
		{
			skeletonCache.Clear();
		}
	}

	private static bool IsSkeletonCacheValid(in T0118 P_0, Transform P_1)
	{
		if (!((Object)(object)P_0.Root != (Object)(object)P_1) && (!P_0.HadPelvis || !((Object)(object)P_0.Pelvis == (Object)null)) && (!P_0.HadSpine || !((Object)(object)P_0.Spine == (Object)null)))
		{
			if (P_0.HadSkull)
			{
				return (Object)(object)P_0.Skull == (Object)null;
			}
			return false;
		}
		return true;
	}

	public static Transform FindSkull(Transform P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!skeletonCache.TryGetValue(instanceID, out var value) || IsSkeletonCacheValid(in value, P_0))
		{
			TrimCaches();
			value = CaptureSkeleton(P_0);
			skeletonCache[instanceID] = value;
		}
		return value.Skull;
	}

	public static Vector3 GetZombieHeadPosition(Zombie P_0, bool P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return Vector3.zero;
		}
		int instanceID = ((Object)((Component)P_0).transform).GetInstanceID();
		if (!skeletonCache.TryGetValue(instanceID, out var value) || IsSkeletonCacheValid(in value, ((Component)P_0).transform))
		{
			TrimCaches();
			value = CaptureSkeleton(((Component)P_0).transform);
			skeletonCache[instanceID] = value;
		}
		if (P_1 && (Object)(object)value.Skull != (Object)null)
		{
			return value.Skull.position + ((Component)P_0).transform.up * 0.08f;
		}
		if (!P_1 && (Object)(object)value.Spine != (Object)null)
		{
			return value.Spine.position;
		}
		if ((Object)(object)value.Skull != (Object)null)
		{
			return value.Skull.position;
		}
		return ((Component)P_0).transform.position + Vector3.up * (GetZombieBoxHeight(P_0) * (P_1 ? 0.86f : 0.56f));
	}

	private static Vector3 M1410(Transform P_0, Vector3 P_1, float P_2)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return P_1;
		}
		Vector3 val = -(P_0.rotation * Vector3.right);
		if (val.sqrMagnitude < 0.0001f)
		{
			val = Vector3.up;
		}
		else
		{
			val.Normalize();
		}
		return P_0.position + val * (0.43f * P_2);
	}

	private static bool M1411(Transform P_0, Transform P_1, Transform P_2, float P_3, float P_4, Vector3 P_5, float P_6, out Vector3 P_7)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		P_7 = default;
		if ((Object)(object)P_1 == (Object)null)
		{
			return false;
		}
		Vector3 position = P_1.position;
		Vector3 val3;
		if ((Object)(object)P_2 != (Object)null)
		{
			Vector3 val = P_2.position - position;
			float sqrMagnitude = val.sqrMagnitude;
			if (sqrMagnitude > 0.0004f && sqrMagnitude < 4.5f)
			{
				Vector3 val2 = position + val * P_3;
				if (IsFinite(val2))
				{
					val3 = val2 - P_5;
					if (val3.sqrMagnitude <= P_6 * P_6)
					{
						P_7 = val2;
						return true;
					}
				}
			}
		}
		Vector3 val4 = P_1.TransformPoint(new Vector3(0f - P_4, 0f, 0f)) - position;
		if (val4.sqrMagnitude > 1E-06f)
		{
			if ((Object)(object)P_0 != (Object)null)
			{
				Vector3 val5 = position - P_0.position;
				val4 = ((!(val5.sqrMagnitude > 1E-05f) || !(Vector3.Dot(val4, val5) < -0.5f * val4.magnitude * val5.magnitude)) ? (val4.normalized * P_4) : (val5.normalized * P_4));
			}
			else
			{
				val4 = val4.normalized * P_4;
			}
			Vector3 val6 = position + val4;
			if (IsFinite(val6))
			{
				val3 = val6 - P_5;
				if (val3.sqrMagnitude <= P_6 * P_6)
				{
					P_7 = val6;
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsFinite(Vector3 P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!float.IsNaN(P_0.x) && !float.IsInfinity(P_0.x) && !float.IsNaN(P_0.y) && !float.IsInfinity(P_0.y) && !float.IsNaN(P_0.z))
		{
			return !float.IsInfinity(P_0.z);
		}
		return false;
	}

	public static Vector3 ClampSnapline(Vector3 P_0, Vector3 P_1, float P_2, float P_3 = 42f, float P_4 = 0.64f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_1 - P_0;
		if (val.sqrMagnitude > P_4)
		{
			return P_1;
		}
		float num = Mathf.Clamp(P_2, 0.001f, 0.05f);
		float num2 = 1f - Mathf.Exp((0f - P_3) * num);
		return Vector3.Lerp(P_0, P_1, num2);
	}

	private void DrawSkeleton(Camera P_0, Transform P_1, Vector3 P_2, Color P_3, float P_4, bool P_5)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null)
		{
			return;
		}
		int instanceID = ((Object)P_1).GetInstanceID();
		if (!skeletonCache.TryGetValue(instanceID, out var value) || IsSkeletonCacheValid(in value, P_1))
		{
			TrimCaches();
			value = CaptureSkeleton(P_1);
			skeletonCache[instanceID] = value;
		}
		if (!value.Valid)
		{
			return;
		}
		Transform val = (((Object)(object)value.Pelvis != (Object)null) ? value.Pelvis : value.Spine);
		if ((Object)(object)val == (Object)null || (Object)(object)value.Skull == (Object)null)
		{
			return;
		}
		T0128 t = default;
		t.F1175 = val.position;
		Vector3 position = value.Skull.position;
		if (!IsFinite(t.F1175) || !IsFinite(position))
		{
			return;
		}
		Vector3 val2 = position - t.F1175;
		float magnitude = val2.magnitude;
		if (magnitude < 0.08f || magnitude > 4.2f)
		{
			return;
		}
		Vector3 val3 = val2 / magnitude;
		float num = Mathf.Clamp(magnitude / 0.585f, 0.45f, 3f);
		t.F1176 = 3.2f * num;
		Vector3 val4 = -(value.Skull.rotation * Vector3.right);
		if (val4.sqrMagnitude < 0.0001f)
		{
			val4 = val3;
		}
		else
		{
			val4.Normalize();
		}
		Vector3 val5 = Vector3.Lerp(t.F1175, position, 0.13f);
		Vector3 val6 = position + val3 * (0.045f * num);
		Vector3 val7 = Vector3.Lerp(val5, val6, 0.5f);
		Vector3 val8 = position + val4 * (0.14f * num);
		Vector3 val9 = position + val4 * (0.43f * num);
		Vector3 val10 = position + val4 * (0.63f * num);
		Array.Clear(F1154, 0, 18);
		M1435(0, val5, ref t);
		M1435(1, val7, ref t);
		M1435(2, val6, ref t);
		M1435(3, val8, ref t);
		M1435(4, val9, ref t);
		M1435(5, val10, ref t);
		Vector3 val11;
		int num2;
		if ((Object)(object)value.LShoulder != (Object)null && (Object)(object)value.LArm != (Object)null)
		{
			val11 = value.LShoulder.position - position;
			num2 = ((val11.sqrMagnitude > 0.02f) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		int num3;
		if ((Object)(object)value.RShoulder != (Object)null && (Object)(object)value.RArm != (Object)null)
		{
			val11 = value.RShoulder.position - position;
			num3 = ((val11.sqrMagnitude > 0.02f) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		bool flag = (byte)num3 != 0;
		if (num2 != 0)
		{
			M1435(6, value.LShoulder.position, ref t);
			M1435(7, value.LArm.position, ref t);
			if ((Object)(object)value.LHand != (Object)null)
			{
				M1435(8, value.LHand.position, ref t);
			}
		}
		else if ((Object)(object)value.LArm != (Object)null)
		{
			M1435(6, Vector3.Lerp(position, value.LArm.position, 0.88f), ref t);
			if ((Object)(object)value.LHand != (Object)null)
			{
				M1435(7, value.LHand.position, ref t);
				if (M1411(value.LArm, value.LHand, value.LHook, 0.7f, 0.34f * num, t.F1175, t.F1176, out var val12))
				{
					M1435(8, val12, ref t);
				}
			}
		}
		if (flag)
		{
			M1435(9, value.RShoulder.position, ref t);
			M1435(10, value.RArm.position, ref t);
			if ((Object)(object)value.RHand != (Object)null)
			{
				M1435(11, value.RHand.position, ref t);
			}
		}
		else if ((Object)(object)value.RArm != (Object)null)
		{
			M1435(9, Vector3.Lerp(position, value.RArm.position, 0.88f), ref t);
			if ((Object)(object)value.RHand != (Object)null)
			{
				M1435(10, value.RHand.position, ref t);
				if (M1411(value.RArm, value.RHand, value.RHook, 0.7f, 0.34f * num, t.F1175, t.F1176, out var val13))
				{
					M1435(11, val13, ref t);
				}
			}
		}
		int num4;
		if ((Object)(object)value.LHip != (Object)null && (Object)(object)value.LLeg != (Object)null)
		{
			val11 = value.LHip.position - t.F1175;
			num4 = ((val11.sqrMagnitude > 0.015f) ? 1 : 0);
		}
		else
		{
			num4 = 0;
		}
		int num5;
		if ((Object)(object)value.RHip != (Object)null && (Object)(object)value.RLeg != (Object)null)
		{
			val11 = value.RHip.position - t.F1175;
			num5 = ((val11.sqrMagnitude > 0.015f) ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		bool flag2 = (byte)num5 != 0;
		if (num4 != 0)
		{
			M1435(12, value.LHip.position, ref t);
			M1435(13, value.LLeg.position, ref t);
			if ((Object)(object)value.LFoot != (Object)null)
			{
				M1435(14, value.LFoot.position, ref t);
			}
		}
		else if ((Object)(object)value.LLeg != (Object)null)
		{
			M1435(12, Vector3.Lerp(t.F1175, value.LLeg.position, 0.78f) - val3 * (0.015f * num), ref t);
			if ((Object)(object)value.LFoot != (Object)null)
			{
				M1435(13, value.LFoot.position, ref t);
				if (M1411(value.LLeg, value.LFoot, null, 0f, 0.35f * num, t.F1175, t.F1176, out var val14))
				{
					M1435(14, val14, ref t);
				}
			}
		}
		if (flag2)
		{
			M1435(15, value.RHip.position, ref t);
			M1435(16, value.RLeg.position, ref t);
			if ((Object)(object)value.RFoot != (Object)null)
			{
				M1435(17, value.RFoot.position, ref t);
			}
		}
		else if ((Object)(object)value.RLeg != (Object)null)
		{
			M1435(15, Vector3.Lerp(t.F1175, value.RLeg.position, 0.78f) - val3 * (0.015f * num), ref t);
			if ((Object)(object)value.RFoot != (Object)null)
			{
				M1435(16, value.RFoot.position, ref t);
				if (M1411(value.RLeg, value.RFoot, null, 0f, 0.35f * num, t.F1175, t.F1176, out var val15))
				{
					M1435(17, val15, ref t);
				}
			}
		}
		if (!boneOffsetCache.TryGetValue(instanceID, out var value2) || (Object)(object)value2.Root != (Object)(object)P_1)
		{
			if (boneOffsetCache.Count > 512)
			{
				boneOffsetCache.Clear();
			}
			value2 = new T0120
			{
				Root = P_1,
				RelOffsets = new Vector3[18],
				Valid = new bool[18],
				LastFrame = -1
			};
			boneOffsetCache[instanceID] = value2;
		}
		bool flag3 = value2.LastFrame != Time.frameCount;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float[] sharedProjBatchInput = GraphicsDraw.SharedProjBatchInput;
		int num6 = 0;
		for (int i = 0; i < 18; i++)
		{
			if (!F1154[i])
			{
				F1155[i].Present = false;
				F1155[i].GuiValid = false;
				if (flag3)
				{
					value2.Valid[i] = false;
				}
				continue;
			}
			Vector3 val16 = F1153[i] - P_2;
			Vector3 val18;
			if (value2.Valid[i])
			{
				Vector3 val17 = (flag3 ? ClampSnapline(value2.RelOffsets[i], val16, unscaledDeltaTime) : value2.RelOffsets[i]);
				if (flag3)
				{
					value2.RelOffsets[i] = val17;
				}
				val18 = P_2 + val17;
			}
			else
			{
				if (flag3)
				{
					value2.RelOffsets[i] = val16;
					value2.Valid[i] = true;
				}
				val18 = F1153[i];
			}
			F1155[i].Present = true;
			F1155[i].World = val18;
			F1155[i].GuiValid = false;
			F1162[num6] = i;
			int num7 = num6 * 3;
			sharedProjBatchInput[num7] = val18.x;
			sharedProjBatchInput[num7 + 1] = val18.y;
			sharedProjBatchInput[num7 + 2] = val18.z;
			num6++;
		}
		if (num6 > 0)
		{
			GraphicsDraw.WorldToScreenBatch(P_0, sharedProjBatchInput, num6, F1163, F1164, F1165);
			for (int j = 0; j < num6; j++)
			{
				int num8 = F1162[j];
				float num9 = F1165[j];
				F1155[num8].Depth = num9;
				if (num9 >= 0.07f && F1164[j])
				{
					F1155[num8].Gui = F1163[j];
					F1155[num8].GuiValid = true;
				}
			}
		}
		if (flag3)
		{
			value2.LastFrame = Time.frameCount;
			boneOffsetCache[instanceID] = value2;
		}
		float num10 = Mathf.Clamp(config.SkeletonThickness, 1.2f, 4.2f);
		float num11 = Mathf.Lerp(1.06f, 0.62f, Mathf.Clamp01((P_4 - 12f) / 115f));
		float num12 = num10 * num11;
		float num13 = Mathf.Clamp(num12 * 0.56f, 1.15f, 1.85f);
		float num14 = num12 + 2.3f;
		float num15 = Mathf.Clamp(num13 + 1f, 1.85f, 2.75f);
		float num16 = Mathf.Clamp(num12 * 3.4f + 3f, 5.5f, 14.5f);
		Color val19 = (Color)(P_5 ? Color.Lerp(new Color(0.96f, 0.98f, 1f, P_3.a), P_3, 0.38f) : new Color(0.94f, 0.96f, 1f, 0.92f * P_3.a));
		Color val20 = new Color(0.01f, 0.015f, 0.03f, 0.24f * P_3.a);
		Color val21 = new Color(P_3.r, P_3.g, P_3.b, 0.14f * P_3.a);
		float num17 = 0f;
		bool flag4 = false;
		Vector2 val22 = default;
		if (F1155[4].Present && F1155[4].GuiValid)
		{
			val22 = F1155[4].Gui;
			float num18 = 0f;
			if (F1155[5].Present && F1155[5].GuiValid)
			{
				num18 = Vector2.Distance(val22, F1155[5].Gui) * 2f;
			}
			else if (F1155[3].Present && F1155[3].GuiValid)
			{
				num18 = Vector2.Distance(F1155[3].Gui, val22) * 1.45f;
			}
			if (num18 > 1.5f && GraphicsDraw.IsPointOnScreen(val22, 140f))
			{
				num17 = Mathf.Clamp(num18 * 0.44f, 2.4f, 16f);
				flag4 = true;
			}
		}
		float num19 = Mathf.Clamp(num12 * 0.88f, 1.35f, 3.2f);
		int num20 = ((num17 > 9f) ? 34 : 24);
		for (int k = 0; k < 2; k++)
		{
			bool flag5 = k == 0;
			Color val23 = (flag5 ? val20 : val19);
			float num21 = (flag5 ? num14 : num12);
			float num22 = (flag5 ? num15 : num13);
			if ((flag5 & P_5) && P_4 < 85f)
			{
				DrawBoneChain(F1157, F1157.Length, val21, num14 + 1.8f, num15 + 0.5f, num16, true, true);
				DrawBoneChain(F1158, F1158.Length, val21, num14 + 1.8f, num15 + 0.5f, num16, true, true);
				DrawBoneSegment(flag4, val22, num17, val21, num14 + 1.8f, num15 + 0.5f, num16);
				if (flag4)
				{
					GraphicsDraw.DrawRingGlow(val22, num17, val21, num19 + 3.2f, num20, num15 + 0.5f);
				}
			}
			DrawBoneChain(F1157, F1157.Length, val23, num21, num22, num16, true, true);
			DrawBoneChain(F1158, F1158.Length, val23, num21, num22, num16, true, true);
			DrawBoneSegment(flag4, val22, num17, val23, num21, num22, num16);
			if (flag4)
			{
				GraphicsDraw.DrawRingGlow(val22, num17, val23, flag5 ? (num19 + 2.1f) : num19, num20, flag5 ? num15 : (num13 + 0.1f));
			}
		}
	}

	private static void DrawBoneChain(int[] P_0, int P_1, Color P_2, float P_3, float P_4, float P_5, bool P_6, bool P_7)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = true;
		for (int i = 0; i < P_1 - 1; i++)
		{
			if (TryProjectBone(P_0[i], P_0[i + 1], out var val, out var val2))
			{
				if (num == 0)
				{
					flag = i == 0;
					F1156[num++] = val;
				}
				if (num < F1156.Length)
				{
					F1156[num++] = val2;
				}
			}
			else
			{
				if (num >= 2)
				{
					GraphicsDraw.DrawPolylineGl(F1156, num, P_2, P_3, P_4, P_5, P_6 & flag);
				}
				num = 0;
			}
		}
		if (num >= 2)
		{
			GraphicsDraw.DrawPolylineGl(F1156, num, P_2, P_3, P_4, P_5, P_6 & flag, P_7);
		}
	}

	private static void DrawBoneSegment(bool P_0, Vector2 P_1, float P_2, Color P_3, float P_4, float P_5, float P_6)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			if (TryProjectBone(F1159[i], F1159[i + 1], out var val, out var val2))
			{
				if (num == 0)
				{
					F1156[num++] = val;
				}
				if (num < F1156.Length)
				{
					F1156[num++] = val2;
				}
			}
			else
			{
				if (num >= 2)
				{
					GraphicsDraw.DrawPolylineGl(F1156, num, P_3, P_4, P_5, P_6, false, false);
				}
				num = 0;
			}
		}
		if (TryProjectBone(F1159[2], F1159[3], out var val3, out var val4))
		{
			if (num == 0)
			{
				F1156[num++] = val3;
			}
			if (P_0)
			{
				float num2 = Vector2.Distance(val4, P_1);
				if (num2 > P_2 + 1.2f)
				{
					if (num < F1156.Length)
					{
						F1156[num++] = val4;
					}
					Vector2 val5 = (P_1 - val4) / num2;
					Vector2 val6 = P_1 - val5 * P_2;
					if (num < F1156.Length && Vector2.Distance(val4, val6) > 0.8f)
					{
						F1156[num++] = val6;
					}
				}
				else
				{
					float num3 = Vector2.Distance(val3, P_1);
					if (num3 > P_2 + 1.2f)
					{
						Vector2 val7 = (P_1 - val3) / num3;
						Vector2 val8 = P_1 - val7 * P_2;
						if (num < F1156.Length && Vector2.Distance(val3, val8) > 0.8f)
						{
							F1156[num++] = val8;
						}
					}
				}
			}
			else if (num < F1156.Length)
			{
				F1156[num++] = val4;
			}
		}
		else if (P_0 && num > 0)
		{
			Vector2 val9 = F1156[num - 1];
			float num4 = Vector2.Distance(val9, P_1);
			if (num4 > P_2 + 1.2f && num < F1156.Length)
			{
				F1156[num++] = P_1 - (P_1 - val9) / num4 * P_2;
			}
		}
		if (num >= 2)
		{
			GraphicsDraw.DrawPolylineGl(F1156, num, P_3, P_4, P_5, P_6, false, !P_0);
		}
	}

	private static bool TryProjectBone(int P_0, int P_1, out Vector2 P_2, out Vector2 P_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		P_2 = default;
		P_3 = default;
		if (!F1155[P_0].Present || !F1155[P_1].Present)
		{
			return false;
		}
		if (F1155[P_0].GuiValid && F1155[P_1].GuiValid)
		{
			P_2 = F1155[P_0].Gui;
			P_3 = F1155[P_1].Gui;
		}
		else
		{
			float depth = F1155[P_0].Depth;
			float depth2 = F1155[P_1].Depth;
			if (depth < 0.07f && depth2 < 0.07f)
			{
				return false;
			}
			Vector3 val = F1155[P_0].World;
			Vector3 val2 = F1155[P_1].World;
			float num = depth2 - depth;
			if (Mathf.Abs(num) < 0.0001f)
			{
				return false;
			}
			if (depth < 0.07f)
			{
				val = Vector3.Lerp(val, val2, (0.07f - depth) / num);
			}
			else if (depth2 < 0.07f)
			{
				val2 = Vector3.Lerp(val2, val, (0.07f - depth2) / (0f - num));
			}
			Camera val3 = (((Object)(object)MainCamera.instance != (Object)null) ? MainCamera.instance : Camera.main);
			if ((Object)(object)val3 == (Object)null || !GraphicsDraw.WorldToScreen(val3, val, out P_2) || !GraphicsDraw.WorldToScreen(val3, val2, out P_3))
			{
				return false;
			}
		}
		return GraphicsDraw.ClipLineToScreen(ref P_2, ref P_3, 140f);
	}

	private static T0118 CaptureSkeleton(Transform P_0)
	{
		T0118 result = new T0118
		{
			Root = P_0
		};
		if ((Object)(object)P_0 == (Object)null)
		{
			return result;
		}
		F1151.Clear();
		((Component)P_0).GetComponentsInChildren<Transform>(true, F1151);
		for (int i = 0; i < F1151.Count; i++)
		{
			Transform val = F1151[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			switch (((Object)val).name)
			{
			case "Hips":
			case "Pelvis":
				if ((Object)(object)result.Pelvis == (Object)null)
				{
					result.Pelvis = val;
				}
				break;
			case "Spine":
				if ((Object)(object)result.Spine == (Object)null)
				{
					result.Spine = val;
				}
				break;
			case "Head":
			case "Skull":
				if ((Object)(object)result.Skull == (Object)null)
				{
					result.Skull = val;
				}
				break;
			case "Left_Shoulder":
				if ((Object)(object)result.LShoulder == (Object)null)
				{
					result.LShoulder = val;
				}
				break;
			case "Left_Arm":
				if ((Object)(object)result.LArm == (Object)null)
				{
					result.LArm = val;
				}
				break;
			case "Left_Hand":
				if ((Object)(object)result.LHand == (Object)null)
				{
					result.LHand = val;
				}
				break;
			case "Left_Hook":
				if ((Object)(object)result.LHook == (Object)null)
				{
					result.LHook = val;
				}
				break;
			case "Right_Shoulder":
				if ((Object)(object)result.RShoulder == (Object)null)
				{
					result.RShoulder = val;
				}
				break;
			case "Right_Arm":
				if ((Object)(object)result.RArm == (Object)null)
				{
					result.RArm = val;
				}
				break;
			case "Right_Hand":
				if ((Object)(object)result.RHand == (Object)null)
				{
					result.RHand = val;
				}
				break;
			case "Right_Hook":
				if ((Object)(object)result.RHook == (Object)null)
				{
					result.RHook = val;
				}
				break;
			case "Left_Hip":
				if ((Object)(object)result.LHip == (Object)null)
				{
					result.LHip = val;
				}
				break;
			case "Left_Leg":
				if ((Object)(object)result.LLeg == (Object)null)
				{
					result.LLeg = val;
				}
				break;
			case "Left_Foot":
				if ((Object)(object)result.LFoot == (Object)null)
				{
					result.LFoot = val;
				}
				break;
			case "Right_Hip":
				if ((Object)(object)result.RHip == (Object)null)
				{
					result.RHip = val;
				}
				break;
			case "Right_Leg":
				if ((Object)(object)result.RLeg == (Object)null)
				{
					result.RLeg = val;
				}
				break;
			case "Right_Foot":
				if ((Object)(object)result.RFoot == (Object)null)
				{
					result.RFoot = val;
				}
				break;
			}
		}
		F1151.Clear();
		result.HadPelvis = (Object)(object)result.Pelvis != (Object)null;
		result.HadSpine = (Object)(object)result.Spine != (Object)null;
		result.HadSkull = (Object)(object)result.Skull != (Object)null;
		result.Valid = ((Object)(object)result.Spine != (Object)null || (Object)(object)result.Pelvis != (Object)null) && (Object)(object)result.Skull != (Object)null;
		return result;
	}

	public static Color GetZombieColor(Zombie P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.isBoss)
		{
			return new Color(1f, 0.15f, 0.15f);
		}
		if (P_0.isMega)
		{
			return new Color(1f, 0.45f, 0f);
		}
		EZombieSpeciality speciality = P_0.speciality;
		return ((int)speciality - 1) switch
		{
			0 => new Color(0.3f, 1f, 0.4f), 
			3 => Color.yellow, 
			2 => new Color(0.6f, 0.9f, 0.3f), 
			_ => new Color(0.75f, 0.45f, 1f), 
		};
	}

	public static string GetZombieName(Zombie P_0)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if ((Object)(object)P_0 == (Object)null)
		{
			return "Zombie";
		}
		string text = ((object)P_0.speciality/*cast due to constrained. prefix*/).ToString().Replace('_', ' ').ToLowerInvariant();
		if ((int)P_0.speciality == 1 || string.IsNullOrEmpty(text))
		{
			text = "zombie";
		}
		text = char.ToUpperInvariant(text[0]) + text.Substring(1);
		if (P_0.isBoss)
		{
			text = "Boss · " + text;
		}
		else if (P_0.isMega)
		{
			text = "Mega · " + text;
		}
		if (P_0.isRadioactive)
		{
			text += " · RAD";
		}
		return text;
	}

	private void DrawAnimalEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		List<Animal> animals = AnimalManager.animals;
		if (animals == null)
		{
			return;
		}
		float num = config.AnimalMaxDistance * config.AnimalMaxDistance;
		Color val = UiTheme.M0468(config.AnimalColorIdx);
		for (int i = 0; i < animals.Count; i++)
		{
			Animal val2 = animals[i];
			if ((Object)(object)val2 == (Object)null || val2.isDead || (Object)(object)((Component)val2).transform == (Object)null)
			{
				continue;
			}
			Vector3 position = ((Component)val2).transform.position;
			Vector3 val3 = position - P_1;
			float sqrMagnitude = val3.sqrMagnitude;
			if (sqrMagnitude > num || !TryGetWorldRect(P_0, position, 1.3f, 1.1f, out var val4, out var val5))
			{
				continue;
			}
			float num2 = Mathf.Sqrt(sqrMagnitude);
			float distanceAlpha = GetDistanceAlpha(num2, config.AnimalMaxDistance);
			Color val6;
			if (config.AnimalUseCustomColor)
			{
				val6 = val;
			}
			else
			{
				val6 = (val2.isHunting ? new Color(0.98f, 0.38f, 0.34f) : new Color(0.28f, 0.85f, 0.98f));
			}
			Color espColor = GetEspColor(val6, num2, config.AnimalMaxDistance, P_3, i);
			espColor.a *= distanceAlpha;
			if (config.AnimalBox)
			{
				DrawEspBox(P_0, ((Component)val2).transform, 1.3f, 1.5f, val4, espColor);
			}
			if (config.AnimalHealth && val2.asset != null && val2.asset.health > 0)
			{
				float num3 = val2.GetHealth() / (float)(int)val2.asset.health;
				DrawVerticalBar(val4.x - 6f, val4.y, val4.height, num3, GraphicsDraw.HealthColor(num3), distanceAlpha);
			}
			float x = val4.center.x;
			if (config.AnimalName)
			{
				string text = ((val2.asset != null) ? val2.asset.animalName : "Animal");
				if (val2.isHunting)
				{
					text += " · Agro";
				}
				QueueLabel(x, val4.y - 14f, text, new Color(0.94f, 0.96f, 0.99f, distanceAlpha));
			}
			if (config.AnimalDistance)
			{
				QueueLabel(x, val4.yMax + 3f, FormatDistance(num2), new Color(0.72f, 0.78f, 0.88f, distanceAlpha), true, false, true);
			}
			if (config.AnimalSnapline)
			{
				GraphicsDraw.DrawRectBorder(P_2, val5, espColor, config.SnaplineStyle);
			}
			F1127++;
		}
	}

	public static bool IsItemEspVisible(EItemType P_0, int P_1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		if (P_1 <= 0)
		{
			return true;
		}
		switch (P_1)
		{
		case 1:
			if ((int)P_0 != 7 && (int)P_0 != 16)
			{
				return (int)P_0 == 26;
			}
			return true;
		case 2:
			if ((int)P_0 != 12 && (int)P_0 != 8 && (int)P_0 != 9 && (int)P_0 != 10)
			{
				return (int)P_0 == 11;
			}
			return true;
		case 3:
			return (int)P_0 == 15;
		case 4:
			if ((int)P_0 != 4 && (int)P_0 != 5 && (int)P_0 != 0 && (int)P_0 != 2 && (int)P_0 != 1 && (int)P_0 != 3)
			{
				return (int)P_0 == 6;
			}
			return true;
		case 5:
			if ((int)P_0 != 13 && (int)P_0 != 14)
			{
				return (int)P_0 == 29;
			}
			return true;
		case 6:
			if ((int)P_0 != 19 && (int)P_0 != 24 && (int)P_0 != 20 && (int)P_0 != 38 && (int)P_0 != 43 && (int)P_0 != 40 && (int)P_0 != 39)
			{
				return (int)P_0 == 21;
			}
			return true;
		default:
			return true;
		}
	}

	private void DrawItemEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		float num = config.ItemMaxDistance * config.ItemMaxDistance;
		float num2 = config.ItemWishlistRange * config.ItemWishlistRange;
		float[] sharedProjBatchInput = GraphicsDraw.SharedProjBatchInput;
		int count = items.Count;
		int i = 0;
		while (i < count)
		{
			int num3 = 0;
			for (; i < count; i++)
			{
				if (num3 >= 512)
				{
					break;
				}
				T0124 t = items[i];
				ItemDrop drop = t.Drop;
				Transform val = ((drop != null) ? drop.model : null);
				if (!((Object)(object)val == (Object)null))
				{
					float num4 = (t.IsWishlist ? num2 : num);
					Vector3 position = val.position;
					Vector3 val2 = position - P_1;
					float sqrMagnitude = val2.sqrMagnitude;
					if (!(sqrMagnitude > num4))
					{
						F1167[num3] = i;
						F1168[num3] = sqrMagnitude;
						int num5 = num3 * 3;
						sharedProjBatchInput[num5] = position.x;
						sharedProjBatchInput[num5 + 1] = position.y;
						sharedProjBatchInput[num5 + 2] = position.z;
						num3++;
					}
				}
			}
			if (num3 == 0)
			{
				continue;
			}
			GraphicsDraw.WorldToScreenBatch(P_0, sharedProjBatchInput, num3, F1169, F1170);
			for (int j = 0; j < num3; j++)
			{
				if (!F1170[j])
				{
					continue;
				}
				Vector2 val3 = F1169[j];
				if (GraphicsDraw.IsPointOnScreen(val3))
				{
					int num6 = F1167[j];
					T0124 t2 = items[num6];
					Transform model = t2.Drop.model;
					float num7 = (t2.IsWishlist ? config.ItemWishlistRange : config.ItemMaxDistance);
					float num8 = Mathf.Sqrt(F1168[j]);
					float distanceAlpha = GetDistanceAlpha(num8, num7);
					Color val4 = (t2.IsWishlist ? t2.Col : GetEspColor(t2.Col, num8, num7, P_3, num6));
					val4.a *= distanceAlpha;
					Vector2 val7;
					if (config.ItemBox && TryGetWorldRect(P_0, model.position - Vector3.up * 0.15f, 0.42f, 1.15f, out var val5, out var _))
					{
						DrawEspBox(P_0, model, 0.42f, 0.45f, val5, val4);
						val7 = new Vector2(val5.center.x, val5.yMax + 2f);
					}
					else
					{
						M1396(val3, t2.IsWishlist ? 3.9f : 2.8f, val4);
						val7 = new Vector2(val3.x, val3.y + (t2.IsWishlist ? 6f : 4f));
					}
					string text = (config.ItemDistance ? FormatDistance(num8) : null);
					string text2;
					if (config.ItemName && config.ItemDistance)
					{
						text2 = M1386(((object)t2.Drop).GetHashCode(), t2.IsWishlist ? 4 : 3, t2.Label, text, "  ·  ", Mathf.RoundToInt(num8), 0);
					}
					else
					{
						text2 = (config.ItemName ? t2.Label : text);
					}
					if (!string.IsNullOrEmpty(text2))
					{
						QueueLabel(val7.x, val7.y, text2, val4, true, false, !t2.IsWishlist);
					}
					if (config.ItemSnapline)
					{
						GraphicsDraw.DrawRectBorder(P_2, val3, val4, config.SnaplineStyle);
					}
					F1128++;
				}
			}
		}
	}

	private void DrawVehicleEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		List<InteractableVehicle> vehicles = VehicleManager.vehicles;
		if (vehicles == null)
		{
			return;
		}
		float num = config.VehicleMaxDistance * config.VehicleMaxDistance;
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
		InteractableVehicle val = (InteractableVehicle)obj;
		Color val2 = UiTheme.M0468(config.VehicleColorIdx);
		for (int i = 0; i < vehicles.Count; i++)
		{
			InteractableVehicle val3 = vehicles[i];
			if ((Object)(object)val3 == (Object)null || val3.isExploded || (Object)(object)((Component)val3).transform == (Object)null || (Object)(object)val3 == (Object)(object)val || (val3.isLocked && !config.VehicleShowLocked))
			{
				continue;
			}
			Vector3 val4 = ((Component)val3).transform.position + Vector3.up * 1f;
			Vector3 val5 = val4 - P_1;
			float sqrMagnitude = val5.sqrMagnitude;
			if (sqrMagnitude > num || !GraphicsDraw.WorldToScreen(P_0, val4, out var val6) || !GraphicsDraw.IsPointOnScreen(val6))
			{
				continue;
			}
			float num2 = Mathf.Sqrt(sqrMagnitude);
			float distanceAlpha = GetDistanceAlpha(num2, config.VehicleMaxDistance);
			Color val7;
			if (config.VehicleUseCustomColor)
			{
				val7 = val2;
			}
			else
			{
				val7 = (val3.isLocked ? new Color(0.98f, 0.42f, 0.48f) : new Color(0.98f, 0.8f, 0.28f));
			}
			Color espColor = GetEspColor(val7, num2, config.VehicleMaxDistance, P_3, i);
			espColor.a *= distanceAlpha;
			float x = val6.x;
			float num3 = val6.y + 5f;
			Rect val8;
			Vector2 val9;
			if (config.VehicleBox3D)
			{
				GraphicsDraw.DrawWorldBox3D(P_0, ((Component)val3).transform, new Vector3(0f, 1.1f, 0f), new Vector3(2.4f, 2f, 4.6f), espColor);
			}
			else if (config.VehicleBox2D && TryGetWorldRect(P_0, ((Component)val3).transform.position, 2.1f, 1.45f, out val8, out val9))
			{
				DrawEspBox(P_0, ((Component)val3).transform, 2.1f, 3f, val8, espColor);
				x = val8.center.x;
				num3 = val8.yMax + 2f;
			}
			else
			{
				M1396(val6, 3.5f, espColor);
			}
			if (config.VehicleName)
			{
				string text = ((val3.asset != null) ? val3.asset.vehicleName : "Vehicle");
				if (val3.isLocked)
				{
					text += " · Locked";
				}
				if (val3.anySeatsOccupied)
				{
					text += " · Occupied";
				}
				QueueLabel(x, num3, text, new Color(0.96f, 0.97f, 1f, distanceAlpha), true, false, false, val3.anySeatsOccupied, espColor);
				num3 += 13f;
			}
			string text2 = null;
			if (config.VehicleStats && val3.asset != null)
			{
				int num4 = ((val3.asset.health > 0) ? Mathf.RoundToInt(100f * (float)(int)val3.health / (float)(int)val3.asset.health) : 0);
				int num5 = ((val3.asset.fuel > 0) ? Mathf.RoundToInt(100f * (float)(int)val3.fuel / (float)(int)val3.asset.fuel) : 0);
				text2 = $"HP {num4}% · Fuel {num5}%";
			}
			string text3 = (config.VehicleDistance ? FormatDistance(num2) : null);
			string text4 = ((!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3)) ? M1386(((Object)val3).GetInstanceID(), 4, text2, text3, " · ", Mathf.RoundToInt(num2), 0) : (text2 ?? text3));
			if (!string.IsNullOrEmpty(text4))
			{
				QueueLabel(x, num3, text4, new Color(0.76f, 0.81f, 0.9f, distanceAlpha), true, false, true);
			}
			if (config.VehicleSnapline)
			{
				GraphicsDraw.DrawRectBorder(P_2, val6, espColor, config.SnaplineStyle);
			}
			F1129++;
		}
	}

	private void DrawWorldObjectEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Invalid comparison between Unknown and I4
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < worldObjects.Count; i++)
		{
			T0125 t = worldObjects[i];
			BarricadeDrop drop = t.Drop;
			if ((Object)(object)((drop != null) ? drop.model : null) == (Object)null)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = true;
			bool flag5 = false;
			float num = 200f;
			Color val = Color.white;
			float num2 = 1f;
			float num3 = 0.9f;
			switch (t.Category)
			{
			case 0:
				flag = config.BedEsp;
				num = config.BedMaxDistance;
				flag2 = config.BedBox;
				flag3 = config.BedShowClaimed;
				flag4 = config.BedDistance;
				flag5 = config.BedSnapline;
				val = UiTheme.M0468(config.BedColorIdx);
				num2 = 0.55f;
				num3 = 1.65f;
				break;
			case 1:
				flag = config.FlagEsp;
				num = config.FlagMaxDistance;
				flag2 = config.FlagBox;
				flag3 = config.FlagShowStatus;
				flag4 = config.FlagDistance;
				flag5 = config.FlagSnapline;
				val = UiTheme.M0468(config.FlagColorIdx);
				num2 = 1.5f;
				num3 = 0.45f;
				break;
			case 2:
				flag = config.StorageEsp;
				num = config.StorageMaxDistance;
				flag2 = config.StorageBox;
				flag3 = config.StorageShowLocked;
				flag4 = config.StorageDistance;
				flag5 = config.StorageSnapline;
				val = UiTheme.M0468(config.StorageColorIdx);
				num2 = 1.05f;
				num3 = 0.95f;
				break;
			case 3:
				flag = config.SentryEsp;
				num = config.SentryMaxDistance;
				flag2 = config.SentryBox;
				flag3 = config.SentryShowStatus;
				flag4 = config.SentryDistance;
				flag5 = config.SentrySnapline;
				val = UiTheme.M0468(config.SentryColorIdx);
				num2 = 1.1f;
				num3 = 0.85f;
				break;
			case 4:
				flag = config.SentryEsp && config.SentryShowGenerators;
				num = config.SentryMaxDistance;
				flag2 = config.SentryBox;
				flag3 = config.SentryShowStatus;
				flag4 = config.SentryDistance;
				flag5 = config.SentrySnapline;
				val = Color.Lerp(UiTheme.M0468(config.SentryColorIdx), new Color(0.35f, 0.85f, 1f), 0.45f);
				num2 = 1f;
				num3 = 0.95f;
				break;
			}
			if (!flag)
			{
				continue;
			}
			Vector3 position = t.Drop.model.position;
			Vector3 val2 = position + Vector3.up * (num2 * 0.45f);
			Vector3 val3 = val2 - P_1;
			float sqrMagnitude = val3.sqrMagnitude;
			if (sqrMagnitude > num * num || !GraphicsDraw.WorldToScreen(P_0, val2, out var val4) || !GraphicsDraw.IsPointOnScreen(val4))
			{
				continue;
			}
			float num4 = Mathf.Sqrt(sqrMagnitude);
			float distanceAlpha = GetDistanceAlpha(num4, num);
			Color espColor = GetEspColor(val, num4, num, P_3, i);
			espColor.a *= distanceAlpha;
			Vector2 val5 = val4;
			Vector2 val8;
			if (flag2 && TryGetWorldRect(P_0, position, num2, num3 / Mathf.Max(0.4f, num2), out var val6, out var val7))
			{
				DrawEspBox(P_0, t.Drop.model, num2, num3, val6, espColor);
				val8 = new Vector2(val6.center.x, val6.yMax + 2f);
				val5 = val7;
			}
			else
			{
				M1396(val4, 3.2f, espColor);
				val8 = new Vector2(val4.x, val4.y + 4f);
			}
			string text = "";
			if (flag3)
			{
				if (t.Category == 0 && (Object)(object)t.Bed != (Object)null)
				{
					text = (t.Bed.isClaimed ? " · Claimed" : " · Unclaimed");
				}
				else if (t.Category == 1)
				{
					text = ((t.Drop.asset != null && (int)t.Drop.asset.build == 19) ? " · Beacon" : " · Claim");
				}
				else if (t.Category == 2)
				{
					text = (t.IsLocked ? " · Locked" : "");
				}
				else if (t.Category == 3 && (Object)(object)t.Sentry != (Object)null)
				{
					text = (t.Sentry.isPowered ? " · Powered" : " · Idle");
				}
				else if (t.Category == 4 && (Object)(object)t.Gen != (Object)null)
				{
					text = (t.Gen.isPowered ? $" · On ({t.Gen.fuel})" : $" · Off ({t.Gen.fuel})");
				}
			}
			string text2;
			if (flag4)
			{
				text2 = M1386(((Object)t.Drop.model).GetInstanceID(), 5, string.IsNullOrEmpty(text) ? t.BaseName : (t.BaseName + text), FormatDistance(num4), " · ", Mathf.RoundToInt(num4), t.Category);
			}
			else
			{
				text2 = (string.IsNullOrEmpty(text) ? t.BaseName : M1386(((Object)t.Drop.model).GetInstanceID(), 6, t.BaseName, text, "", 0, t.Category));
			}
			QueueLabel(val8.x, val8.y, text2, new Color(espColor.r, espColor.g, espColor.b, distanceAlpha), true, false, true);
			if (flag5)
			{
				GraphicsDraw.DrawRectBorder(P_2, val5, espColor, config.SnaplineStyle);
			}
			if (t.Category == 0)
			{
				F1123++;
			}
			else if (t.Category == 1)
			{
				F1124++;
			}
			else if (t.Category == 2)
			{
				F1125++;
			}
			else if (t.Category == 3 || t.Category == 4)
			{
				F1126++;
			}
			F1130++;
		}
	}

	public void RefreshCarepackages()
	{
		if (!(Time.realtimeSinceStartup < F1134))
		{
			F1134 = Time.realtimeSinceStartup + 1f;
			carepackages = Object.FindObjectsOfType<Carepackage>() ?? Array.Empty<Carepackage>();
		}
	}

	private void DrawAirdropEsp(Camera P_0, Vector3 P_1, Vector2 P_2, float P_3)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		RefreshCarepackages();
		Color val = new Color(0.25f, 1f, 0.95f);
		int num = 0;
		Carepackage[] array = carepackages;
		foreach (Carepackage val2 in array)
		{
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).transform == (Object)null))
			{
				Vector3 position = ((Component)val2).transform.position;
				if (GraphicsDraw.WorldToScreen(P_0, position, out var val3) && GraphicsDraw.IsPointOnScreen(val3))
				{
					float num2 = Vector3.Distance(P_1, position);
					Color espColor = GetEspColor(val, num2, 2500f, P_3, num++);
					int num3 = Mathf.RoundToInt(num2);
					GraphicsDraw.DrawDiamondMarker(val3, 5f, espColor);
					GraphicsDraw.DrawRectBorder(P_2, val3, new Color(espColor.r, espColor.g, espColor.b, 0.45f), config.SnaplineStyle);
					QueueLabel(val3.x, val3.y + 8f, $"AIRDROP  ·  {num3}m", new Color(0.95f, 0.99f, 1f), true, true, false, true, espColor);
					F1131++;
				}
			}
		}
	}

	private void DrawResourceEsp(Camera P_0, Vector3 P_1, float P_2)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		float num = config.ResourceMaxDistance * config.ResourceMaxDistance;
		Color val = new Color(0.55f, 0.92f, 0.58f);
		float[] sharedProjBatchInput = GraphicsDraw.SharedProjBatchInput;
		int count = resources.Count;
		int i = 0;
		while (i < count)
		{
			int num2 = 0;
			for (; i < count; i++)
			{
				if (num2 >= 512)
				{
					break;
				}
				ResourceSpawnpoint val2 = resources[i];
				if (val2 != null && !val2.isDead && val2.asset != null)
				{
					Vector3 val3 = val2.point - P_1;
					float sqrMagnitude = val3.sqrMagnitude;
					if (!(sqrMagnitude > num))
					{
						F1167[num2] = i;
						F1168[num2] = sqrMagnitude;
						int num3 = num2 * 3;
						sharedProjBatchInput[num3] = val2.point.x;
						sharedProjBatchInput[num3 + 1] = val2.point.y + 1.2f;
						sharedProjBatchInput[num3 + 2] = val2.point.z;
						num2++;
					}
				}
			}
			if (num2 == 0)
			{
				continue;
			}
			GraphicsDraw.WorldToScreenBatch(P_0, sharedProjBatchInput, num2, F1169, F1170);
			for (int j = 0; j < num2; j++)
			{
				if (F1170[j])
				{
					Vector2 val4 = F1169[j];
					if (GraphicsDraw.IsPointOnScreen(val4))
					{
						int num4 = F1167[j];
						ResourceSpawnpoint val5 = resources[num4];
						float num5 = Mathf.Sqrt(F1168[j]);
						float distanceAlpha = GetDistanceAlpha(num5, config.ResourceMaxDistance);
						Color espColor = GetEspColor(val, num5, config.ResourceMaxDistance, P_2, num4);
						espColor.a *= distanceAlpha;
						M1396(val4, 2.4f, espColor);
						QueueLabel(val4.x, val4.y + 4f, M1386(((Asset)val5.asset).id ^ num4, 7, val5.asset.resourceName, FormatDistance(num5), " · ", Mathf.RoundToInt(num5), 0), espColor, true, false, true);
						F1132++;
					}
				}
			}
		}
	}

	private void EnsureLocationMarkers()
	{
		if (!F1138)
		{
			F1138 = true;
			TeleportTools.M2220(F1137);
		}
	}

	private void DrawLocationEsp(Camera P_0, Vector3 P_1, float P_2)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		EnsureLocationMarkers();
		float num = config.LocationMaxDistance * config.LocationMaxDistance;
		Color val = new Color(0.98f, 0.89f, 0.56f, 0.92f);
		float[] sharedProjBatchInput = GraphicsDraw.SharedProjBatchInput;
		int count = F1137.Count;
		int i = 0;
		while (i < count)
		{
			int num2 = 0;
			for (; i < count; i++)
			{
				if (num2 >= 512)
				{
					break;
				}
				Vector3 item = F1137[i].pos;
				float x = item.x;
				float num3 = item.y + 18f;
				float z = item.z;
				float num4 = x - P_1.x;
				float num5 = num3 - P_1.y;
				float num6 = z - P_1.z;
				float num7 = num4 * num4 + num5 * num5 + num6 * num6;
				if (!(num7 > num) && !(num7 < 400f))
				{
					F1167[num2] = i;
					F1168[num2] = num7;
					int num8 = num2 * 3;
					sharedProjBatchInput[num8] = x;
					sharedProjBatchInput[num8 + 1] = num3;
					sharedProjBatchInput[num8 + 2] = z;
					num2++;
				}
			}
			if (num2 == 0)
			{
				continue;
			}
			GraphicsDraw.WorldToScreenBatch(P_0, sharedProjBatchInput, num2, F1169, F1170);
			for (int j = 0; j < num2; j++)
			{
				if (F1170[j])
				{
					Vector2 val2 = F1169[j];
					if (GraphicsDraw.IsPointOnScreen(val2))
					{
						int num9 = F1167[j];
						string item2 = F1137[num9].name;
						float num10 = Mathf.Sqrt(F1168[j]);
						float distanceAlpha = GetDistanceAlpha(num10, config.LocationMaxDistance);
						Color espColor = GetEspColor(val, num10, config.LocationMaxDistance, P_2, num9);
						espColor.a *= distanceAlpha;
						M1396(val2, 2.8f, espColor);
						QueueLabel(val2.x, val2.y + 5f, M1386(num9, 8, item2, FormatDistance(num10), " · ", Mathf.RoundToInt(num10), 0), new Color(0.98f, 0.95f, 0.88f, distanceAlpha), true, false, false, true, espColor);
					}
				}
			}
		}
	}

	public static void WorldToRegion(Vector3 P_0, int P_1, int P_2, int P_3, out int P_4, out int P_5, out int P_6, out int P_7)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		byte b = default;
		byte b2 = default;
		if (Regions.tryGetCoordinate(P_0, out b, out b2))
		{
			P_4 = Mathf.Max(0, b - P_3);
			P_5 = Mathf.Min(P_1 - 1, b + P_3);
			P_6 = Mathf.Max(0, b2 - P_3);
			P_7 = Mathf.Min(P_2 - 1, b2 + P_3);
		}
		else
		{
			P_4 = 0;
			P_5 = P_1 - 1;
			P_6 = 0;
			P_7 = P_2 - 1;
		}
	}

	public static void WorldToRegionRange(Vector3 P_0, int P_1, int P_2, float P_3, out int P_4, out int P_5, out int P_6, out int P_7)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(Mathf.CeilToInt(P_3 / Mathf.Max(1f, (float)(int)Regions.REGION_SIZE)) + 1, 1, 3);
		WorldToRegion(P_0, P_1, P_2, num, out P_4, out P_5, out P_6, out P_7);
	}

	internal static Rect ClipRectToScreen(Rect P_0, bool P_1, float P_2, float P_3, out bool P_4)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		P_4 = P_0.xMax > 2f && P_0.xMin < P_2 - 2f && P_0.yMax > 2f && P_0.yMin < P_3 - 2f;
		if (!P_1 || !P_4)
		{
			return P_0;
		}
		float num = Mathf.Max(20f, P_2 - 8f);
		float num2 = Mathf.Max(34f, P_3 - 24f);
		float num3 = Mathf.Max(P_0.xMin, 8f);
		float num4 = Mathf.Min(P_0.xMax, num);
		float num5 = Mathf.Max(P_0.yMin, 22f);
		float num6 = Mathf.Min(P_0.yMax, num2);
		if (num4 - num3 < 12f)
		{
			if (P_0.xMax <= 12f)
			{
				num3 = 8f;
				num4 = 20f;
			}
			else if (P_0.xMin >= num - 4f)
			{
				num4 = num;
				num3 = num - 12f;
			}
			else
			{
				float num7 = (num3 + num4) * 0.5f;
				num3 = num7 - 6f;
				num4 = num7 + 6f;
			}
		}
		if (num6 - num5 < 12f)
		{
			if (P_0.yMax <= 26f)
			{
				num5 = 22f;
				num6 = 34f;
			}
			else if (P_0.yMin >= num2 - 4f)
			{
				num6 = num2;
				num5 = num2 - 12f;
			}
			else
			{
				float num8 = (num5 + num6) * 0.5f;
				num5 = num8 - 6f;
				num6 = num8 + 6f;
			}
		}
		return Rect.MinMaxRect(num3, num5, num4, num6);
	}

	private static bool TryGetWorldRect(Camera P_0, Vector3 P_1, float P_2, float P_3, out Rect P_4, out Vector2 P_5)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		P_4 = default;
		P_5 = default;
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		Vector3 val = P_1 + Vector3.up * P_2;
		float viewDepth = GraphicsDraw.GetViewDepth(P_0, P_1);
		float viewDepth2 = GraphicsDraw.GetViewDepth(P_0, val);
		T0126 t = default;
		t.F1173 = GraphicsDraw.SharedProjBatchInput;
		if (viewDepth < 2.2f || viewDepth2 < 2.2f)
		{
			float num = Mathf.Max(0.26f, P_2 * P_3 * 0.54f);
			Vector3[] f = F1160;
			float[] f2 = F1161;
			for (int i = 0; i < 8; i++)
			{
				f[i] = new Vector3(P_1.x + (((i & 1) == 0) ? (0f - num) : num), P_1.y + (((i & 2) == 0) ? 0f : P_2), P_1.z + (((i & 4) == 0) ? (0f - num) : num));
				f2[i] = GraphicsDraw.GetViewDepth(P_0, f[i]);
			}
			T0127 t2 = default;
			t2.F1174 = 0;
			for (int j = 0; j < 8; j++)
			{
				if (f2[j] >= 0.07f)
				{
					M1436(f[j], ref t, ref t2);
				}
			}
			for (int k = 0; k < 12; k++)
			{
				int num2 = F1171[k, 0];
				int num3 = F1171[k, 1];
				float num4 = f2[num2];
				float num5 = f2[num3];
				if ((!(num4 < 0.07f) || !(num5 < 0.07f)) && (!(num4 >= 0.07f) || !(num5 >= 0.07f)))
				{
					float num6 = num5 - num4;
					if (!(Mathf.Abs(num6) < 0.0001f))
					{
						float num7 = Mathf.Clamp01((0.07f - num4) / num6);
						M1436(Vector3.Lerp(f[num2], f[num3], num7), ref t, ref t2);
					}
				}
			}
			int num8 = -1;
			if (viewDepth >= 0.07f && t2.F1174 < 32)
			{
				num8 = t2.F1174;
				M1436(P_1, ref t, ref t2);
			}
			if (t2.F1174 == 0)
			{
				return false;
			}
			GraphicsDraw.WorldToScreenBatch(P_0, t.F1173, t2.F1174, F1163, F1164);
			int num9 = ((num8 >= 0) ? num8 : t2.F1174);
			float num10 = float.MaxValue;
			float num11 = float.MaxValue;
			float num12 = float.MinValue;
			float num13 = float.MinValue;
			bool flag = false;
			for (int l = 0; l < num9; l++)
			{
				if (!F1164[l])
				{
					continue;
				}
				Vector2 val2 = F1163[l];
				if (!float.IsNaN(val2.x) && !float.IsNaN(val2.y) && !float.IsInfinity(val2.x) && !float.IsInfinity(val2.y))
				{
					if (val2.x < num10)
					{
						num10 = val2.x;
					}
					if (val2.x > num12)
					{
						num12 = val2.x;
					}
					if (val2.y < num11)
					{
						num11 = val2.y;
					}
					if (val2.y > num13)
					{
						num13 = val2.y;
					}
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
			if (num12 < -240f || num10 > (float)Screen.width + 240f || num13 < -240f || num11 > (float)Screen.height + 240f)
			{
				return false;
			}
			if (num12 - num10 < 18f)
			{
				float num14 = (num10 + num12) * 0.5f;
				num10 = num14 - 9f;
				num12 = num14 + 9f;
			}
			if (num13 - num11 < 18f)
			{
				float num15 = (num11 + num13) * 0.5f;
				num11 = num15 - 9f;
				num13 = num15 + 9f;
			}
			P_4 = Rect.MinMaxRect(num10, num11, num12, num13);
			if (num8 >= 0 && F1164[num8])
			{
				P_5 = F1163[num8];
			}
			else
			{
				P_5 = new Vector2(Mathf.Clamp((num10 + num12) * 0.5f, 4f, (float)Screen.width - 4f), Mathf.Clamp(num13, 4f, (float)Screen.height - 2f));
			}
			return true;
		}
		t.F1173[0] = P_1.x;
		t.F1173[1] = P_1.y;
		t.F1173[2] = P_1.z;
		t.F1173[3] = val.x;
		t.F1173[4] = val.y;
		t.F1173[5] = val.z;
		GraphicsDraw.WorldToScreenBatch(P_0, t.F1173, 2, F1163, F1164);
		if (!F1164[0] || !F1164[1])
		{
			return false;
		}
		P_5 = F1163[0];
		Vector2 val3 = F1163[1];
		float num17;
		float num16 = (num17 = Mathf.Abs(P_5.y - val3.y));
		float num21;
		if (num17 < 8f)
		{
			float num18 = Mathf.Max(0.4f, (Mathf.Max(0.07f, viewDepth) + Mathf.Max(0.07f, viewDepth2)) * 0.5f);
			float num19 = (float)P_0.pixelHeight * 0.5f / Mathf.Max(0.08f, Mathf.Tan(P_0.fieldOfView * 0.5f * ((float)Math.PI / 180f)));
			float num20 = Mathf.Clamp(P_2 * num19 / num18, 6f, 220f);
			if (num17 < 4f)
			{
				num17 = num20;
			}
			num21 = Mathf.Max(4f, Mathf.Max(num17, num20 * 0.65f) * P_3);
		}
		else
		{
			num21 = Mathf.Max(4f, num17 * P_3);
		}
		float num22 = ((num16 < 4f) ? ((val3.y + P_5.y) * 0.5f - num17 * 0.5f) : Mathf.Min(val3.y, P_5.y));
		float num23 = (P_5.x + val3.x) * 0.5f;
		P_4 = new Rect(num23 - num21 * 0.5f, num22, num21, num17);
		if (P_4.xMax < -240f || P_4.x > (float)Screen.width + 240f || P_4.yMax < -240f || P_4.y > (float)Screen.height + 240f)
		{
			return false;
		}
		return true;
	}

	static PlayerInfoEsp()
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
	}

	[CompilerGenerated]
	private static void M1435(int P_0, Vector3 P_1, ref T0128 P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (IsFinite(P_1))
		{
			Vector3 val = P_1 - P_2.F1175;
			if (val.sqrMagnitude <= P_2.F1176 * P_2.F1176)
			{
				F1153[P_0] = P_1;
				F1154[P_0] = true;
			}
		}
	}

	[CompilerGenerated]
	private static void M1436(Vector3 P_0, ref T0126 P_1, ref T0127 P_2)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (P_2.F1174 < 32)
		{
			int num = P_2.F1174 * 3;
			P_1.F1173[num] = P_0.x;
			P_1.F1173[num + 1] = P_0.y;
			P_1.F1173[num + 2] = P_0.z;
			P_2.F1174++;
		}
	}
}
