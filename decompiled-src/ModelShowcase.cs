using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class ModelShowcase
{
	private sealed class T0130
	{
		public string F1244;

		public Texture2D F1245;

		public int F1246;

		public int F1247;

		public Color32[] F1248;

		public T0131[] F1249;

		public bool F1250;
	}

	private struct T0131
	{
		public int Index;

		public ushort X;

		public float U;

		public float V;

		public float Lum;

		public float Rim;

		public float Nx;

		public float Ny;

		public byte BaseA;

		public bool IsOptic;

		public bool IsEdge;
	}

	[CompilerGenerated]
	private sealed class T0132
	{
		public ModelShowcase F1251;

		public Action F1252;

		internal void M1494()
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			F1251.config.ChamsPreviewWallSplit = 0.54f;
			F1251.F1211 = Vector2.zero;
			F1251.F1212 = 1f;
		}

		internal void M1495()
		{
			F1252();
		}

		internal void M1496()
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			F1251.config.ChamsPreviewWallSplit = 0.54f;
			F1251.F1211 = Vector2.zero;
			F1251.F1212 = 1f;
		}
	}

	private const uint F1177 = 944264013u;

	private const float F1178 = 38f;

	private const float F1179 = 0.92f;

	public static readonly string[] F1180 = new string[3] { "Unturned", "Jett", "Phoenix" };

	public static readonly string[] F1181 = new string[7] { "Auto", "Timberwolf", "Maplestrike", "Knife", "Unturned", "Jett", "Phoenix" };

	private static readonly string[] F1182 = new string[3] { "Unturned", "CyberRunner", "StreetAvatar" };

	private static readonly string[] F1183 = new string[3] { "Agent_Unturned.png", "Agent_Jett.png", "Agent_Phoenix.png" };

	private static readonly string[] F1184 = new string[3] { "Agent_Unturned_Bg.png", "Agent_Jett_Bg.png", "Agent_Phoenix_Bg.png" };

	private static readonly string[] F1185 = new string[3] { "[Maplestrike]", "[Timberwolf]", "[Military Knife]" };

	private static readonly int[,] F1186 = new int[17, 2]
	{
		{ 0, 1 },
		{ 1, 2 },
		{ 2, 3 },
		{ 3, 4 },
		{ 4, 5 },
		{ 3, 6 },
		{ 6, 7 },
		{ 7, 8 },
		{ 3, 9 },
		{ 9, 10 },
		{ 10, 11 },
		{ 5, 12 },
		{ 12, 13 },
		{ 13, 14 },
		{ 5, 15 },
		{ 15, 16 },
		{ 16, 17 }
	};

	private static readonly int[] F1187 = new int[7] { 8, 7, 6, 3, 9, 10, 11 };

	private static readonly int[] F1188 = new int[7] { 14, 13, 12, 5, 15, 16, 17 };

	private static readonly int[] F1189 = new int[5] { 5, 4, 3, 2, 1 };

	private static readonly Vector2[] F1190 = new Vector2[8];

	private static readonly Vector2[][] F1191 = new Vector2[4][]
	{
		new Vector2[18]
		{
			new Vector2(0.5f, 0.035f),
			new Vector2(0.5f, 0.29f),
			new Vector2(0.5f, 0.305f),
			new Vector2(0.5f, 0.38f),
			new Vector2(0.5f, 0.5f),
			new Vector2(0.5f, 0.63f),
			new Vector2(0.22f, 0.385f),
			new Vector2(0.145f, 0.525f),
			new Vector2(0.12f, 0.675f),
			new Vector2(0.78f, 0.385f),
			new Vector2(0.855f, 0.525f),
			new Vector2(0.88f, 0.675f),
			new Vector2(0.385f, 0.64f),
			new Vector2(0.38f, 0.805f),
			new Vector2(0.375f, 0.955f),
			new Vector2(0.615f, 0.64f),
			new Vector2(0.62f, 0.805f),
			new Vector2(0.625f, 0.955f)
		},
		new Vector2[18]
		{
			new Vector2(0.36f, 0.04f),
			new Vector2(0.36f, 0.11f),
			new Vector2(0.33f, 0.16f),
			new Vector2(0.31f, 0.24f),
			new Vector2(0.33f, 0.35f),
			new Vector2(0.35f, 0.45f),
			new Vector2(0.19f, 0.22f),
			new Vector2(0.16f, 0.35f),
			new Vector2(0.17f, 0.46f),
			new Vector2(0.38f, 0.21f),
			new Vector2(0.44f, 0.34f),
			new Vector2(0.68f, 0.35f),
			new Vector2(0.24f, 0.47f),
			new Vector2(0.2f, 0.69f),
			new Vector2(0.22f, 0.92f),
			new Vector2(0.43f, 0.47f),
			new Vector2(0.56f, 0.69f),
			new Vector2(0.68f, 0.93f)
		},
		new Vector2[18]
		{
			new Vector2(0.46f, 0.02f),
			new Vector2(0.45f, 0.08f),
			new Vector2(0.41f, 0.14f),
			new Vector2(0.4f, 0.24f),
			new Vector2(0.42f, 0.36f),
			new Vector2(0.43f, 0.47f),
			new Vector2(0.25f, 0.19f),
			new Vector2(0.29f, 0.34f),
			new Vector2(0.36f, 0.49f),
			new Vector2(0.54f, 0.22f),
			new Vector2(0.6f, 0.38f),
			new Vector2(0.74f, 0.43f),
			new Vector2(0.34f, 0.49f),
			new Vector2(0.21f, 0.7f),
			new Vector2(0.14f, 0.92f),
			new Vector2(0.52f, 0.49f),
			new Vector2(0.55f, 0.7f),
			new Vector2(0.6f, 0.92f)
		},
		new Vector2[18]
		{
			new Vector2(0.4f, 0.045f),
			new Vector2(0.435f, 0.28f),
			new Vector2(0.455f, 0.295f),
			new Vector2(0.48f, 0.37f),
			new Vector2(0.495f, 0.495f),
			new Vector2(0.505f, 0.625f),
			new Vector2(0.22f, 0.375f),
			new Vector2(0.135f, 0.515f),
			new Vector2(0.105f, 0.665f),
			new Vector2(0.75f, 0.375f),
			new Vector2(0.855f, 0.51f),
			new Vector2(0.895f, 0.64f),
			new Vector2(0.39f, 0.645f),
			new Vector2(0.38f, 0.805f),
			new Vector2(0.37f, 0.955f),
			new Vector2(0.62f, 0.645f),
			new Vector2(0.645f, 0.805f),
			new Vector2(0.675f, 0.95f)
		}
	};

	private static readonly int[,] F1192 = new int[12, 2]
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

	private readonly CheatConfig config;

	private ChamsRenderer F1194;

	private string F1195;

	private bool F1196;

	private readonly Dictionary<string, T0130> modelCache = new Dictionary<string, T0130>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private Texture2D F1199;

	private Color32[] F1200;

	private string F1201 = "";

	private float F1202;

	private Color32[] F1203;

	private int F1204;

	private int F1205;

	private Texture2D F1206;

	private Color32[] F1207;

	private int F1208;

	private int F1209;

	private Texture2D F1210;

	private Vector2 F1211 = Vector2.zero;

	private float F1212 = 1f;

	private bool F1213;

	private Rect F1214;

	private bool F1215;

	private int F1216 = -1;

	private Mesh F1217;

	private Vector2[] F1218;

	private int F1219 = -1;

	private Mesh F1220;

	private float F1221 = -1f;

	private Mesh F1222;

	private Vector2[] F1223;

	private int F1224 = -1;

	private Mesh F1225;

	private float F1226 = -1f;

	private Mesh F1227;

	private Material F1228;

	private Mesh F1229;

	private Texture2D F1230;

	private Vector3[] F1231;

	private Material F1232;

	private Material F1233;

	private RenderTexture previewRenderTexture;

	private CommandBuffer commandBuffer;

	private float F1236 = 18f;

	private float F1237 = 6f;

	private float F1238 = 2.85f;

	private bool F1239;

	private Vector2 F1240;

	private int F1241 = 340;

	private int F1242 = 356;

	[CompilerGenerated]
	private string F1243 = "Unturned HD Studio";

	public string ModelStatus
	{
		[CompilerGenerated]
		get
		{
			return F1243;
		}
		[CompilerGenerated]
		private set
		{
			F1243 = f;
		}
	}

	public ModelShowcase(CheatConfig P_0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
	}

	public void SelectEspModel(int P_0)
	{
		P_0 = Mathf.Clamp(P_0, 0, F1180.Length - 1);
		config.EspPreviewModel = P_0;
		if (P_0 % F1182.Length != F1216)
		{
			F1215 = false;
		}
	}

	private string M1438()
	{
		return null;
	}

	private Texture2D LoadPreviewTexture(string P_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		if (textureCache.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (!EmbeddedAssetStore.TryReadResource("PreviewAssets/" + P_0, out var array) || array == null || array.Length == 0)
		{
			return null;
		}
		Texture2D val = null;
		try
		{
			val = new Texture2D(2, 2, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			if (ImageConversion.LoadImage(val, array, false))
			{
				textureCache[P_0] = val;
				return val;
			}
			Object.Destroy((Object)(object)val);
		}
		catch
		{
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
		finally
		{
			NativeSecurity.ZeroMemory(array);
		}
		return null;
	}

	private T0130 LoadPreviewModel(string P_0, bool P_1 = false)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		if (modelCache.TryGetValue(P_0, out var value))
		{
			return value;
		}
		Texture2D val = LoadPreviewTexture(P_0);
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		Color32[] pixels = GetPixels(val, out var num, out var num2);
		if (pixels == null || num <= 0 || num2 <= 0 || pixels.Length != num * num2)
		{
			return null;
		}
		float num3 = Mathf.Min(1f, 310f / (float)Mathf.Max(num, num2));
		int num4 = Mathf.Max(32, Mathf.RoundToInt((float)num * num3));
		int num5 = Mathf.Max(32, Mathf.RoundToInt((float)num2 * num3));
		Color32[] array = new Color32[num4 * num5];
		float[] array2 = new float[num4 * num5];
		float[] array3 = new float[num4 * num5];
		for (int i = 0; i < num5; i++)
		{
			int num6 = Mathf.Clamp(Mathf.RoundToInt(((float)i + 0.5f) / (float)num5 * (float)num2 - 0.5f), 0, num2 - 1) * num;
			int num7 = i * num4;
			for (int j = 0; j < num4; j++)
			{
				int num8 = Mathf.Clamp(Mathf.RoundToInt(((float)j + 0.5f) / (float)num4 * (float)num - 0.5f), 0, num - 1);
				Color32 val2 = (array[num7 + j] = pixels[num6 + num8]);
				array2[num7 + j] = (float)(int)val2.a / 255f;
				array3[num7 + j] = (0.299f * (float)(int)val2.r + 0.587f * (float)(int)val2.g + 0.114f * (float)(int)val2.b) / 255f;
			}
		}
		float[] array4 = new float[num4 * num5];
		float[] array5 = new float[num4 * num5];
		Array.Copy(array2, array4, num4 * num5);
		for (int k = 0; k < 3; k++)
		{
			for (int l = 0; l < num5; l++)
			{
				int num9 = l * num4;
				for (int m = 0; m < num4; m++)
				{
					float num10 = array4[num9 + m] * 2f;
					float num11 = 2f;
					if (m > 0)
					{
						num10 += array4[num9 + m - 1];
						num11++;
					}
					if (m < num4 - 1)
					{
						num10 += array4[num9 + m + 1];
						num11++;
					}
					if (l > 0)
					{
						num10 += array4[num9 - num4 + m];
						num11++;
					}
					if (l < num5 - 1)
					{
						num10 += array4[num9 + num4 + m];
						num11++;
					}
					array5[num9 + m] = num10 / num11;
				}
			}
			float[] array6 = array4;
			array4 = array5;
			array5 = array6;
		}
		List<T0131> list = new List<T0131>(num4 * num5 / 2);
		for (int n = 0; n < num5; n++)
		{
			int num12 = n * num4;
			float num13 = (float)n / (float)Mathf.Max(1, num5 - 1);
			for (int num14 = 0; num14 < num4; num14++)
			{
				int num15 = num12 + num14;
				byte a = array[num15].a;
				if (a >= 10)
				{
					float num16 = (float)num14 / (float)Mathf.Max(1, num4 - 1);
					float num17 = array4[num15];
					float num18 = Mathf.Clamp01((1f - num17) * 2.35f);
					float num19 = ((num14 > 0) ? array4[num15 - 1] : 0f);
					float num20 = ((num14 < num4 - 1) ? array4[num15 + 1] : 0f);
					float num21 = ((n > 0) ? array4[num15 - num4] : 0f);
					float num22 = ((n < num5 - 1) ? array4[num15 + num4] : 0f);
					float num23 = ((num14 > 0) ? array3[num15 - 1] : array3[num15]);
					float num24 = ((num14 < num4 - 1) ? array3[num15 + 1] : array3[num15]);
					float num25 = ((n > 0) ? array3[num15 - num4] : array3[num15]);
					float num26 = ((n < num5 - 1) ? array3[num15 + num4] : array3[num15]);
					float nx = Mathf.Clamp((num19 - num20) * 2.2f + (num23 - num24) * 1.4f, -1f, 1f);
					float ny = Mathf.Clamp((num21 - num22) * 2.2f + (num25 - num26) * 1.4f, -1f, 1f);
					bool isEdge = num19 < 0.35f || num20 < 0.35f || num21 < 0.35f || num22 < 0.35f || num18 > 0.62f;
					bool isOptic = false;
					if (P_1 && num16 >= 0.342f && num16 <= 0.558f && num13 >= 0.711f && num13 <= 0.972f)
					{
						isOptic = true;
					}
					list.Add(new T0131
					{
						Index = num15,
						X = (ushort)num14,
						U = num16,
						V = num13,
						Lum = Mathf.Clamp(array3[num15] * 1.25f + 0.16f, 0.18f, 1.25f),
						Rim = num18,
						Nx = nx,
						Ny = ny,
						BaseA = a,
						IsOptic = isOptic,
						IsEdge = isEdge
					});
				}
			}
		}
		T0130 t = new T0130
		{
			F1244 = P_0,
			F1245 = val,
			F1246 = num4,
			F1247 = num5,
			F1248 = array,
			F1249 = list.ToArray(),
			F1250 = P_1
		};
		modelCache[P_0] = t;
		return t;
	}

	private string M1441(int P_0, out bool P_1, out string P_2)
	{
		P_1 = false;
		switch (Mathf.Clamp(config.ChamsPreviewModel, 0, F1181.Length - 1))
		{
		case 0:
			switch (Mathf.Clamp(P_0, 0, 7))
			{
			case 0:
				P_2 = "Zombie (Unturned)";
				return "Agent_Zombie.png";
			case 1:
				P_2 = "Military Knife (Hands)";
				return "Wep_MilitaryKnife.png";
			case 2:
				P_1 = true;
				P_2 = "Timberwolf 16x";
				return "Wep_Timberwolf.png";
			case 3:
				P_2 = "Phoenix (3P Character)";
				return "Agent_Phoenix.png";
			case 4:
				P_2 = "Wildlife Predator";
				return "Prop_Animal.png";
			case 5:
				P_2 = "Armored Tactical SUV";
				return "Prop_Vehicle.png";
			case 6:
				P_2 = "Supply Crate";
				return "Prop_LootCrate.png";
			default:
				P_2 = "Unturned (Player)";
				return "Agent_Unturned.png";
			}
		case 1:
			P_1 = true;
			P_2 = "Timberwolf 16x";
			return "Wep_Timberwolf.png";
		case 2:
			P_2 = "Maplestrike";
			return "Wep_Maplestrike.png";
		case 3:
			P_2 = "Military Knife";
			return "Wep_MilitaryKnife.png";
		case 4:
			P_2 = "Unturned";
			return "Agent_Unturned.png";
		case 5:
			P_2 = "Jett";
			return "Agent_Jett.png";
		default:
			P_2 = "Phoenix";
			return "Agent_Phoenix.png";
		}
	}

	private static Color32[] GetPixels(Texture2D P_0, out int P_1, out int P_2)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		P_1 = 0;
		P_2 = 0;
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		P_1 = ((Texture)P_0).width;
		P_2 = ((Texture)P_0).height;
		if (P_1 <= 0 || P_2 <= 0)
		{
			return null;
		}
		if (((Texture)P_0).isReadable)
		{
			try
			{
				return P_0.GetPixels32();
			}
			catch
			{
			}
		}
		RenderTexture temporary = RenderTexture.GetTemporary(P_1, P_2, 0, (RenderTextureFormat)0);
		RenderTexture active = RenderTexture.active;
		Texture2D val = null;
		try
		{
			Graphics.Blit((Texture)(object)P_0, temporary);
			RenderTexture.active = temporary;
			val = new Texture2D(P_1, P_2, (TextureFormat)4, false);
			val.ReadPixels(new Rect(0f, 0f, (float)P_1, (float)P_2), 0, 0, false);
			val.Apply(false, false);
			return val.GetPixels32();
		}
		catch
		{
			return null;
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

	private void M1443(Texture2D P_0, Texture2D P_1)
	{
		if (P_0 != F1206)
		{
			F1206 = P_0;
			F1203 = GetPixels(P_0, out F1204, out F1205);
		}
		if (P_1 != F1210)
		{
			F1210 = P_1;
			F1207 = GetPixels(P_1, out F1208, out F1209);
		}
	}

	private static float M1444(float P_0, bool P_1)
	{
		if (!P_1)
		{
			return P_0 - Mathf.Floor(P_0);
		}
		float num = P_0 - Mathf.Floor(P_0 * 0.5f) * 2f;
		if (!(num > 1f))
		{
			return num;
		}
		return 2f - num;
	}

	private Color SamplePixel(Color32[] P_0, int P_1, int P_2, Texture2D P_3, float P_4, float P_5)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_1 <= 0 || P_2 <= 0)
		{
			return Color.white;
		}
		bool flag = (Object)(object)P_3 != (Object)null && (int)((Texture)P_3).wrapModeU == 2;
		bool flag2 = (Object)(object)P_3 != (Object)null && (int)((Texture)P_3).wrapModeV == 2;
		float num = M1444(P_4, flag);
		float num2 = M1444(P_5, flag2);
		int num3 = Mathf.Clamp((int)(num * (float)P_1), 0, P_1 - 1);
		int num4 = Mathf.Clamp((int)(num2 * (float)P_2), 0, P_2 - 1);
		Color32 val = P_0[num4 * P_1 + num3];
		return new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f, (float)(int)val.a / 255f);
	}

	private static Color M1446(Color32[] P_0, int P_1, int P_2, float P_3, float P_4)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_1 <= 0 || P_2 <= 0)
		{
			return Color.white;
		}
		float num = P_3 - Mathf.Floor(P_3);
		float num2 = P_4 - Mathf.Floor(P_4);
		int num3 = Mathf.Clamp((int)(num * (float)P_1), 0, P_1 - 1);
		int num4 = Mathf.Clamp((int)(num2 * (float)P_2), 0, P_2 - 1);
		Color32 val = P_0[num4 * P_1 + num3];
		return new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f, (float)(int)val.a / 255f);
	}

	private Texture2D RasterizePreview(T0130 P_0, int P_1)
	{
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected Obj, but got Unknown
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_104e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_133f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1344: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_136c: Unknown result type (might be due to invalid IL or missing references)
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1400: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1437: Unknown result type (might be due to invalid IL or missing references)
		//IL_1521: Unknown result type (might be due to invalid IL or missing references)
		//IL_1606: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_188a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1993: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Unknown result type (might be due to invalid IL or missing references)
		//IL_1163: Unknown result type (might be due to invalid IL or missing references)
		//IL_1556: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Unknown result type (might be due to invalid IL or missing references)
		//IL_1548: Unknown result type (might be due to invalid IL or missing references)
		//IL_154f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1622: Unknown result type (might be due to invalid IL or missing references)
		//IL_160f: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_117f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1183: Unknown result type (might be due to invalid IL or missing references)
		//IL_1188: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_124c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1251: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_1285: Unknown result type (might be due to invalid IL or missing references)
		//IL_155b: Unknown result type (might be due to invalid IL or missing references)
		//IL_155d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1563: Unknown result type (might be due to invalid IL or missing references)
		//IL_1582: Unknown result type (might be due to invalid IL or missing references)
		//IL_1588: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1629: Unknown result type (might be due to invalid IL or missing references)
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		//IL_1648: Unknown result type (might be due to invalid IL or missing references)
		//IL_1653: Unknown result type (might be due to invalid IL or missing references)
		//IL_1671: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1716: Unknown result type (might be due to invalid IL or missing references)
		//IL_1724: Unknown result type (might be due to invalid IL or missing references)
		//IL_172a: Unknown result type (might be due to invalid IL or missing references)
		//IL_174c: Unknown result type (might be due to invalid IL or missing references)
		//IL_175f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1787: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1812: Unknown result type (might be due to invalid IL or missing references)
		//IL_181d: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_192d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_129e: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1475: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12af: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return null;
		}
		P_1 = Mathf.Clamp(P_1, 0, 7);
		int num = Mathf.Clamp(config.ChamsMode[P_1], 0, ChamsRenderer.F0591.Length - 1);
		Texture2D val = null;
		Texture2D val2 = null;
		if (F1194 != null)
		{
			F1194.M0658(P_1, num, out val, out val2);
		}
		M1443(val, val2);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num2 = config.ChamsScrollSpeed[P_1];
		float num3 = config.ChamsPulseSpeed[P_1];
		bool flag = Mathf.Abs(num2) > 0.005f || num == 4 || num == 5 || num == 8 || num == 9 || num == 11 || num == 12 || num == 13 || num == 15 || num == 17 || num == 20 || num == 22 || num == 23 || num == 25 || num == 27 || num == 28 || num == 29 || config.ChamsReactiveKillGlow;
		int num4 = ChamsRenderer.M0637(config.ChamsUvAngle);
		string text = $"{P_0.F1244}|{P_1}|{num}|{config.ChamsVisColor[P_1]}|{config.ChamsHidColor[P_1]}|{config.ChamsVisAlpha[P_1]:F2}|{config.ChamsHidAlpha[P_1]:F2}|{config.ChamsBrightness[P_1]:F2}|{config.ChamsRimStrength[P_1]:F2}|{config.ChamsPulseSpeed[P_1]:F2}|{config.ChamsTiling[P_1]:F2}|{config.ChamsGlowShell[P_1]}|{config.GunChamsSkipOptics}|{config.ChamsSkinSheen}|{config.CelToonGlobalOutline}|{config.ChamsPreviewSplitWall}|{config.ChamsPreviewWallSplit:F2}|{config.ChamsTextureName[P_1]}|{config.ChamsFxOverlayName[P_1]}|{num4}";
		int f = P_0.F1246;
		int f2 = P_0.F1247;
		if ((Object)(object)F1199 != (Object)null && (((Texture)F1199).width != f || ((Texture)F1199).height != f2))
		{
			Object.Destroy((Object)(object)F1199);
			F1199 = null;
			F1200 = null;
			F1201 = "";
		}
		if ((Object)(object)F1199 != (Object)null && text == F1201 && (!flag || realtimeSinceStartup < F1202))
		{
			return F1199;
		}
		F1201 = text;
		F1202 = realtimeSinceStartup + 0.033f;
		if ((Object)(object)F1199 == (Object)null)
		{
			F1199 = new Texture2D(f, f2, (TextureFormat)4, false)
			{
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			F1200 = new Color32[f * f2];
		}
		Array.Clear(F1200, 0, F1200.Length);
		Color val3 = UiTheme.M0468(config.ChamsVisColor[P_1]);
		Color val4 = UiTheme.M0468(config.ChamsHidColor[P_1]);
		float num5 = Mathf.Clamp01(config.ChamsVisAlpha[P_1]);
		float num6 = Mathf.Clamp01(config.ChamsHidAlpha[P_1]);
		float num7 = Mathf.Clamp(config.ChamsBrightness[P_1], 0.35f, 2.5f);
		float num8 = Mathf.Clamp(config.ChamsRimStrength[P_1], 0.15f, 2f);
		float num9 = Mathf.Clamp(config.ChamsTiling[P_1], 0.25f, 5f);
		float num10 = 0.88f + 0.12f * Mathf.Sin(realtimeSinceStartup * num3 * 3.1f);
		bool chamsPreviewSplitWall = config.ChamsPreviewSplitWall;
		int num11 = (chamsPreviewSplitWall ? Mathf.RoundToInt(Mathf.Clamp(config.ChamsPreviewWallSplit, 0.18f, 0.82f) * (float)f) : (f + 10));
		bool flag2 = ChamsRenderer.M0641(num) || config.ChamsGlowShell[P_1] || num == 4 || num == 8 || num == 11;
		bool flag3 = num == 18 || config.CelToonGlobalOutline;
		bool flag4 = P_0.F1250 && config.GunChamsSkipOptics;
		bool flag5 = config.ChamsVisColor[P_1] == 0;
		T0131[] f3 = P_0.F1249;
		Color32[] f4 = P_0.F1248;
		float num12 = (float)(-num4) * ((float)Math.PI / 180f);
		float num13 = Mathf.Cos(num12);
		float num14 = Mathf.Sin(num12);
		bool flag6 = num4 != 0;
		for (int i = 0; i < f3.Length; i++)
		{
			T0131 t = f3[i];
			float num15 = t.U;
			float num16 = t.V;
			if (flag6)
			{
				Vector2 val5 = ChamsRenderer.M0639(t.U, t.V, num13, num14);
				num15 = val5.x;
				num16 = val5.y;
			}
			float num17 = (float)(int)t.BaseA / 255f;
			if (flag4 && t.IsOptic)
			{
				Color32 val6 = f4[t.Index];
				byte b = (byte)Mathf.RoundToInt(Mathf.Lerp((float)(int)val6.a, 245f, 0.55f));
				byte b2 = (byte)Mathf.Clamp(Mathf.RoundToInt((float)(int)val6.r * 0.55f + 28f), 0, 255);
				byte b3 = (byte)Mathf.Clamp(Mathf.RoundToInt((float)(int)val6.g * 0.65f + 165f * (1f - t.Rim * 0.4f)), 0, 255);
				byte b4 = (byte)Mathf.Clamp(Mathf.RoundToInt((float)(int)val6.b * 0.65f + 195f), 0, 255);
				F1200[t.Index] = new Color32(b2, b3, b4, b);
				continue;
			}
			if (chamsPreviewSplitWall && t.X >= num11)
			{
				if (!flag2)
				{
					byte b5 = (byte)Mathf.RoundToInt(num17 * 28f);
					F1200[t.Index] = new Color32((byte)28, (byte)26, (byte)38, b5);
					continue;
				}
				float num18 = Mathf.Lerp(0.68f, 1.25f, t.Rim) * num10;
				Color val7 = val4 * num18;
				float num19 = Mathf.Clamp01(num6 * Mathf.Lerp(0.75f, 1f, t.Rim)) * num17;
				F1200[t.Index] = M1448(val7.r, val7.g, val7.b, num19);
				continue;
			}
			float r = val3.r;
			float g = val3.g;
			float b6 = val3.b;
			float num20 = num5;
			float lum = t.Lum;
			float num21 = Mathf.Pow(t.Rim, 1.35f) * num8;
			switch (num)
			{
			case 0:
				r *= (0.48f + 0.62f * lum) * num7;
				g *= (0.48f + 0.62f * lum) * num7;
				b6 *= (0.48f + 0.62f * lum) * num7;
				break;
			case 1:
			{
				float num27 = 0.5f + 0.5f * Mathf.Sin((t.Nx * 3.4f + t.Ny * 2.6f + t.V * 4.2f) * (float)Math.PI);
				float num28 = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(t.Nx * 0.7f + t.Ny * 0.5f - 0.18f)), 5f);
				_003F val25 = (flag5 ? new Color(0.78f, 0.83f, 0.92f) : val3);
				r = (((Color)val25).r * (0.35f + 0.85f * num27) + num28 * 0.75f) * num7;
				g = (((Color)val25).g * (0.35f + 0.85f * num27) + num28 * 0.78f) * num7;
				b6 = (((Color)val25).b * (0.38f + 0.88f * num27) + num28 * 0.85f) * num7;
				break;
			}
			case 2:
				r = (val3.r * (0.62f + 0.38f * lum) + num21 * 0.08f) * num7;
				g = (val3.g * (0.62f + 0.38f * lum) + num21 * 0.08f) * num7;
				b6 = (val3.b * (0.62f + 0.38f * lum) + num21 * 0.08f) * num7;
				break;
			case 3:
				r = Mathf.Lerp(val3.r * 0.35f, 1f, Mathf.Clamp01(num21 * 0.85f)) * num7;
				g = Mathf.Lerp(val3.g * 0.35f, 1f, Mathf.Clamp01(num21 * 0.85f)) * num7;
				b6 = Mathf.Lerp(val3.b * 0.42f, 1f, Mathf.Clamp01(num21 * 0.92f)) * num7;
				num20 = Mathf.Clamp01(0.22f + num21 * 0.72f) * num5;
				break;
			case 4:
				r = (val3.r * 0.14f + val3.r * num21 * 1.45f * num10) * num7;
				g = (val3.g * 0.14f + val3.g * num21 * 1.45f * num10) * num7;
				b6 = (val3.b * 0.18f + val3.b * num21 * 1.55f * num10) * num7;
				num20 = Mathf.Clamp01(0.45f + num21 * 0.55f) * num5;
				break;
			case 5:
			{
				Color val11 = Color.HSVToRGB(Mathf.Repeat(num15 - realtimeSinceStartup * 0.28f * num3, 1f), 0.78f, 1f);
				r = (val11.r * (0.55f + 0.55f * lum) + num21 * 0.25f) * num7;
				g = (val11.g * (0.55f + 0.55f * lum) + num21 * 0.25f) * num7;
				b6 = (val11.b * (0.55f + 0.55f * lum) + num21 * 0.25f) * num7;
				break;
			}
			case 6:
			case 7:
			case 9:
			{
				Color val37 = SamplePixel(F1203, F1204, F1205, F1206, num15 * num9 - realtimeSinceStartup * num2, num16 * num9);
				Color val38 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.65f));
				float num34 = Mathf.Lerp(0.76f, 1.15f, lum);
				float num35 = (config.ChamsSkinSheen ? (Mathf.Pow(Mathf.Clamp01(lum * 0.72f + (1f - t.Rim) * 0.28f), 5.5f) * 0.14f) : 0f);
				r = (val37.r * val38.r * num34 + num35) * num7;
				g = (val37.g * val38.g * num34 + num35) * num7;
				b6 = (val37.b * val38.b * num34 + num35) * num7;
				if (num == 9)
				{
					float num36 = ((Mathf.Abs(num2) > 0.01f) ? (num2 * 1.35f) : 0.22f);
					Color val39 = (Color)((F1207 != null) ? M1446(F1207, F1208, F1209, num15 * num9 * 1.15f - realtimeSinceStartup * num36, num16 * num9 * 1.15f) : new Color(val3.r, val3.g, val3.b, num21));
					float num37 = (val39.r + val39.g + val39.b) * 0.333f * val39.a * num8 * num10;
					Color val40 = (Color)(flag5 ? new Color(0.68f, 0.45f, 1f) : val3);
					r += val40.r * num37 * 0.85f;
					g += val40.g * num37 * 0.85f;
					b6 += val40.b * num37 * 0.85f;
				}
				break;
			}
			case 8:
				r = (val3.r * 0.28f + val3.r * num21 * 1.35f) * num7 * num10;
				g = (val3.g * 0.28f + val3.g * num21 * 1.35f) * num7 * num10;
				b6 = (val3.b * 0.32f + val3.b * num21 * 1.45f) * num7 * num10;
				num20 = Mathf.Clamp01(0.16f + num21 * 0.78f) * num5;
				break;
			case 10:
			{
				float num38 = Mathf.Clamp01(lum * 0.78f + (1f - t.Rim) * 0.35f);
				Color val43;
				if (num38 < 0.35f)
				{
					val43 = Color.Lerp(new Color(0.08f, 0.04f, 0.32f), new Color(0.72f, 0.12f, 0.58f), num38 / 0.35f);
				}
				else
				{
					val43 = ((num38 < 0.72f) ? Color.Lerp(new Color(0.72f, 0.12f, 0.58f), new Color(1f, 0.52f, 0.08f), (num38 - 0.35f) / 0.37f) : Color.Lerp(new Color(1f, 0.52f, 0.08f), new Color(1f, 0.98f, 0.78f), (num38 - 0.72f) / 0.28f));
				}
				r = val43.r * num7;
				g = val43.g * num7;
				b6 = val43.b * num7;
				break;
			}
			case 11:
			{
				float num24 = 0.65f + 0.35f * Mathf.Sin(num16 * 46f - realtimeSinceStartup * 6f * num3);
				float num25 = ((Mathf.Abs(num2) > 0.01f) ? num2 : 0.22f) * num3;
				Color val17 = M1446(F1203, F1204, F1205, num15 * num9 * 1.5f - realtimeSinceStartup * num25, num16 * num9 * 1.5f);
				_003F val18 = (flag5 ? new Color(0.18f, 0.88f, 1f) : val3);
				r = ((Color)val18).r * (0.35f + val17.r * 0.65f + num21 * 0.9f) * num24 * num7;
				g = ((Color)val18).g * (0.35f + val17.g * 0.65f + num21 * 0.9f) * num24 * num7;
				b6 = ((Color)val18).b * (0.35f + val17.b * 0.65f + num21 * 0.9f) * num24 * num7;
				num20 = Mathf.Clamp01(0.48f + num21 * 0.45f) * num5;
				break;
			}
			case 12:
			{
				Color val22 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * (num2 + 0.04f) * num3, num16 * num9);
				r = val22.r * num7 * num10 + num21 * 0.35f;
				g = val22.g * num7 * num10 + num21 * 0.12f;
				b6 = val22.b * num7;
				break;
			}
			case 13:
			{
				Color val31 = M1446(F1203, F1204, F1205, num15 * num9 * 1.45f - realtimeSinceStartup * (num2 + 0.28f) * num3, num16 * num9 * 1.45f);
				r = (0.03f + val31.r * 0.35f) * num7;
				g = (0.1f + val31.g * 1.15f + num21 * 0.45f) * num7;
				b6 = (0.05f + val31.b * 0.45f) * num7;
				break;
			}
			case 14:
			{
				float num33 = Mathf.Clamp01(0.5f + 0.5f * (t.Nx * 0.8f - t.Ny * 0.6f) + t.Rim * 0.35f);
				_003F val34 = (flag5 ? new Color(0.55f, 0.32f, 0.96f) : val3);
				Color val35 = val4;
				Color val36 = Color.Lerp((Color)val34, val35, num33);
				r = (val36.r * (0.58f + 0.52f * lum) + num21 * 0.28f) * num7;
				g = (val36.g * (0.58f + 0.52f * lum) + num21 * 0.28f) * num7;
				b6 = (val36.b * (0.58f + 0.52f * lum) + num21 * 0.28f) * num7;
				break;
			}
			case 15:
			{
				float num26 = ((Mathf.Sin(num16 * 28f + realtimeSinceStartup * 14f) > 0.72f) ? 0.045f : 0f);
				Color val19 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * (num2 + 0.35f) * num3 + num26, num16 * num9);
				Color val20 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * (num2 + 0.35f) * num3 - num26, num16 * num9);
				_003F val21 = (flag5 ? new Color(0.75f, 0.32f, 1f) : val3);
				r = (((Color)val21).r * 0.55f + val19.r * 0.75f + ((num26 > 0f) ? 0.35f : 0f)) * num7;
				g = (((Color)val21).g * 0.55f + val20.g * 0.55f) * num7;
				b6 = (((Color)val21).b * 0.55f + val20.b * 0.85f + num21 * 0.45f) * num7;
				break;
			}
			case 16:
			{
				Color val14 = M1446(F1203, F1204, F1205, num15 * num9, num16 * num9);
				r = (0.35f + val14.r * 0.55f + num21 * 0.55f) * num7;
				g = (0.72f + val14.g * 0.35f + num21 * 0.45f) * num7;
				b6 = (0.95f + val14.b * 0.25f + num21 * 0.45f) * num7;
				num20 = Mathf.Clamp01(0.74f + num21 * 0.26f) * num5;
				break;
			}
			case 17:
			{
				Color val46 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * (num2 + 0.04f), num16 * num9);
				r = (val46.r + num21 * 0.28f * val3.r) * num7;
				g = (val46.g + num21 * 0.28f * val3.g) * num7;
				b6 = (val46.b + num21 * 0.35f * val3.b) * num7;
				break;
			}
			case 18:
			{
				float num31;
				if (lum > 0.78f)
				{
					num31 = 1.08f;
				}
				else
				{
					num31 = ((lum > 0.46f) ? 0.78f : 0.46f);
				}
				_003F val30 = (flag5 ? new Color((float)(int)f4[t.Index].r / 255f, (float)(int)f4[t.Index].g / 255f, (float)(int)f4[t.Index].b / 255f) : val3);
				r = ((Color)val30).r * num31 * num7;
				g = ((Color)val30).g * num31 * num7;
				b6 = ((Color)val30).b * num31 * num7;
				break;
			}
			case 19:
			{
				Color val26 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * num2 * 0.4f, num16 * num9);
				float num29 = Mathf.Pow(Mathf.Clamp01(lum), 4.5f) * 0.32f;
				Color val27 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.42f));
				r = (val26.r * val27.r * (0.72f + 0.48f * lum) + num29) * num7;
				g = (val26.g * val27.g * (0.72f + 0.48f * lum) + num29 * 0.92f) * num7;
				b6 = (val26.b * val27.b * (0.72f + 0.48f * lum) + num29 * 0.65f) * num7;
				break;
			}
			case 20:
			{
				Color val12 = M1446(F1203, F1204, F1205, num15 * num9 - realtimeSinceStartup * (num2 + 0.05f) * num3, num16 * num9);
				Color val13 = (Color)(flag5 ? new Color(0.68f, 0.22f, 1f) : val3);
				r = (val12.r * num10 + num21 * val13.r * 0.95f) * num7;
				g = (val12.g * num10 + num21 * val13.g * 0.95f) * num7;
				b6 = (val12.b * num10 + num21 * val13.b * 1.05f) * num7;
				break;
			}
			case 21:
			{
				Color val44 = M1446(F1203, F1204, F1205, num15 * num9 * 2f, num16 * num9 * 2f);
				Color val45 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.58f));
				float num39 = Mathf.Pow(Mathf.Clamp01(lum), 4f) * 0.24f;
				r = (val44.r * val45.r * (0.75f + 0.45f * lum) + num39 + num21 * 0.18f * val45.r) * num7;
				g = (val44.g * val45.g * (0.75f + 0.45f * lum) + num39 + num21 * 0.18f * val45.g) * num7;
				b6 = (val44.b * val45.b * (0.75f + 0.45f * lum) + num39 * 1.1f + num21 * 0.22f * val45.b) * num7;
				break;
			}
			case 22:
			{
				Color val41 = M1446(F1203, F1204, F1205, num15 * num9 * 1.15f - realtimeSinceStartup * (num2 + 0.06f) * num3, num16 * num9 * 1.15f);
				Color val42 = (Color)(flag5 ? new Color(0.72f, 0.18f, 1f) : val3);
				r = (val41.r * num10 + num21 * val42.r * 1.05f) * num7;
				g = (val41.g * num10 + num21 * val42.g * 0.95f) * num7;
				b6 = (val41.b * num10 + num21 * val42.b * 1.15f) * num7;
				break;
			}
			case 23:
			{
				Color val32 = M1446(F1203, F1204, F1205, num15 * num9 * 1.15f - realtimeSinceStartup * (num2 + 0.03f) * num3, num16 * num9 * 1.15f);
				float num32 = Mathf.Pow(Mathf.Clamp01(lum), 4.5f) * 0.26f;
				Color val33 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.48f));
				r = (val32.r * val33.r * (0.78f + 0.42f * lum) + num32 + num21 * 0.42f) * num7;
				g = (val32.g * val33.g * (0.78f + 0.42f * lum) + num32 * 0.55f + num21 * 0.08f) * num7;
				b6 = (val32.b * val33.b * (0.78f + 0.42f * lum) + num32 * 0.65f + num21 * 0.14f) * num7;
				break;
			}
			case 24:
			{
				Color val28 = M1446(F1203, F1204, F1205, num15 * num9 * 1.18f - realtimeSinceStartup * num2 * 0.25f, num16 * num9 * 1.18f);
				float num30 = Mathf.Pow(Mathf.Clamp01(lum), 5f) * 0.28f;
				Color val29 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.45f));
				r = (val28.r * val29.r * (0.76f + 0.4f * lum) + num30 * 0.7f + num21 * 0.12f) * num7;
				g = (val28.g * val29.g * (0.8f + 0.42f * lum) + num30 + num21 * 0.45f) * num7;
				b6 = (val28.b * val29.b * (0.78f + 0.4f * lum) + num30 * 0.85f + num21 * 0.28f) * num7;
				break;
			}
			case 25:
			{
				Color val23 = M1446(F1203, F1204, F1205, num15 * num9 * 1.35f - realtimeSinceStartup * (num2 + 0.1f) * num3, num16 * num9 * 1.35f);
				Color val24 = (Color)(flag5 ? new Color(0.14f, 0.92f, 1f) : val3);
				r = (val23.r * num10 + num21 * val24.r * 0.85f) * num7;
				g = (val23.g * num10 + num21 * val24.g * 0.95f) * num7;
				b6 = (val23.b * num10 + num21 * val24.b * 1.05f) * num7;
				break;
			}
			case 26:
			{
				Color val15 = M1446(F1203, F1204, F1205, num15 * num9 * 1.45f - realtimeSinceStartup * num2 * 0.3f, num16 * num9 * 1.45f);
				float num23 = Mathf.Pow(Mathf.Clamp01(lum), 5f) * 0.34f;
				Color val16 = (flag5 ? Color.white : Color.Lerp(Color.white, val3, 0.42f));
				r = (val15.r * val16.r * (0.72f + 0.5f * lum) + num23) * num7;
				g = (val15.g * val16.g * (0.72f + 0.5f * lum) + num23) * num7;
				b6 = (val15.b * val16.b * (0.72f + 0.5f * lum) + num23 * 1.05f) * num7;
				break;
			}
			case 27:
			{
				float num22 = ((Mathf.Sin(realtimeSinceStartup * 17f * num3) > 0.78f) ? 1.26f : 0.96f);
				Color val10 = M1446(F1203, F1204, F1205, num15 * num9 * 1.25f - realtimeSinceStartup * (num2 + 0.22f) * num3, num16 * num9 * 1.25f);
				r = (val10.r * num22 + num21 * 0.35f) * num7;
				g = (val10.g * num22 + num21 * 0.72f) * num7;
				b6 = (val10.b * num22 + num21 * 1.05f) * num7;
				break;
			}
			case 28:
			{
				Color val9 = M1446(F1203, F1204, F1205, num15 * num9 * 1.25f - realtimeSinceStartup * (num2 + 0.08f) * num3, num16 * num9 * 1.25f + realtimeSinceStartup * 0.045f * num3);
				r = (val9.r + num21 * 0.36f) * num7;
				g = (val9.g + num21 * 0.16f) * num7;
				b6 = (val9.b + num21 * 0.26f) * num7;
				break;
			}
			default:
			{
				Color val8 = M1446(F1203, F1204, F1205, num15 * num9 * 1.2f - realtimeSinceStartup * (num2 + 0.1f) * num3, num16 * num9 * 1.2f);
				r = (val8.r * num10 + num21 * 0.95f) * num7;
				g = (val8.g * num10 + num21 * 0.52f) * num7;
				b6 = (val8.b * num10 + num21 * 0.12f) * num7;
				break;
			}
			}
			if (flag3 && t.IsEdge)
			{
				r = 0.04f;
				g = 0.03f;
				b6 = 0.06f;
				num20 = 1f;
			}
			else if (config.ChamsGlowShell[P_1] && t.IsEdge)
			{
				r = Mathf.Lerp(r, val4.r * 1.35f, 0.72f);
				g = Mathf.Lerp(g, val4.g * 1.35f, 0.72f);
				b6 = Mathf.Lerp(b6, val4.b * 1.35f, 0.72f);
			}
			F1200[t.Index] = M1448(r, g, b6, num20 * num17);
		}
		F1199.SetPixels32(F1200);
		F1199.Apply(false);
		return F1199;
	}

	private static Color32 M1448(float P_0, float P_1, float P_2, float P_3)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		return new Color32((byte)Mathf.Clamp(Mathf.RoundToInt(P_0 * 255f), 0, 255), (byte)Mathf.Clamp(Mathf.RoundToInt(P_1 * 255f), 0, 255), (byte)Mathf.Clamp(Mathf.RoundToInt(P_2 * 255f), 0, 255), (byte)Mathf.Clamp(Mathf.RoundToInt(P_3 * 255f), 0, 255));
	}

	private static string M1449()
	{
		return null;
	}

	private void InvalidatePreviewCache()
	{
		F1218 = null;
		F1219 = -1;
		if ((Object)(object)F1217 != (Object)null)
		{
			Object.Destroy((Object)(object)F1217);
			F1217 = null;
		}
		if ((Object)(object)F1220 != (Object)null)
		{
			Object.Destroy((Object)(object)F1220);
			F1220 = null;
		}
		F1221 = -1f;
		if ((Object)(object)F1230 != (Object)null)
		{
			Object.Destroy((Object)(object)F1230);
			F1230 = null;
		}
		if ((Object)(object)F1232 != (Object)null)
		{
			Object.Destroy((Object)(object)F1232);
			F1232 = null;
		}
	}

	private void SelectChamsModel(int P_0)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected Obj, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		P_0 = Mathf.Clamp(P_0, 0, F1182.Length - 1);
		if (F1215 && F1216 == P_0)
		{
			return;
		}
		F1215 = true;
		F1216 = P_0;
		InvalidatePreviewCache();
		string text = F1182[P_0];
		bool flag = false;
		byte[] array = null;
		byte[] array2 = null;
		if (P_0 > 0)
		{
			if (!EmbeddedAssetStore.TryReadResource("Models/" + text + "_Albedo.png", out array))
			{
				EmbeddedAssetStore.TryReadResource("Models/" + text + "_Albedo.jpg", out array);
			}
			if (array != null && array.Length != 0)
			{
				try
				{
					F1230 = new Texture2D(2, 2, (TextureFormat)4, true)
					{
						wrapMode = (TextureWrapMode)0,
						filterMode = (FilterMode)1,
						hideFlags = (HideFlags)61
					};
					if (!ImageConversion.LoadImage(F1230, array, true))
					{
						Object.Destroy((Object)(object)F1230);
						F1230 = null;
					}
				}
				catch
				{
					if ((Object)(object)F1230 != (Object)null)
					{
						Object.Destroy((Object)(object)F1230);
					}
					F1230 = null;
				}
				finally
				{
					NativeSecurity.ZeroMemory(array);
				}
			}
			if (EmbeddedAssetStore.TryReadResource("Models/" + text + ".meshbin", out array2))
			{
				try
				{
					using MemoryStream memoryStream = new MemoryStream(array2, writable: false);
					flag = LoadObjStream(memoryStream);
				}
				catch
				{
					flag = false;
				}
				finally
				{
					NativeSecurity.ZeroMemory(array2);
				}
			}
		}
		if (!flag)
		{
			M1457();
			ModelStatus = ((P_0 == 0) ? "Unturned 3D" : "Unturned 3D Rig");
		}
		else
		{
			ModelStatus = text + " 3D";
		}
		F1221 = 0.012f;
		F1220 = BuildOutlineMesh(F1217, F1221);
		if ((Object)(object)F1229 == (Object)null)
		{
			F1229 = BuildGridMesh();
		}
		Shader val = (((Object)(object)F1230 != (Object)null) ? (Shader.Find("Unlit/Texture") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Standard") ?? Shader.Find("Hidden/Internal-Colored")) : (Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Standard")));
		if ((Object)(object)val != (Object)null)
		{
			F1232 = new Material(val)
			{
				hideFlags = (HideFlags)61
			};
			Texture mainTexture = (Texture)(object)(((Object)(object)F1230 != (Object)null) ? F1230 : GraphicsDraw.White);
			if (F1232.HasProperty("_MainTex"))
			{
				F1232.mainTexture = mainTexture;
			}
			if (F1232.HasProperty("_Color"))
			{
				F1232.SetColor("_Color", (Color)(((Object)(object)F1230 != (Object)null) ? Color.white : new Color(0.62f, 0.66f, 0.74f, 1f)));
			}
			if (F1232.HasProperty("_ZWrite"))
			{
				F1232.SetInt("_ZWrite", 1);
			}
			if (F1232.HasProperty("_ZTest"))
			{
				F1232.SetInt("_ZTest", 4);
			}
			if (F1232.HasProperty("_Cull"))
			{
				F1232.SetInt("_Cull", 0);
			}
		}
		EnsureGlMaterial();
	}

	private void EnsureGlMaterial()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)F1233 != (Object)null))
		{
			Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
			if ((Object)(object)val != (Object)null)
			{
				F1233 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				F1233.SetColor("_Color", Color.white);
				F1233.SetInt("_SrcBlend", 5);
				F1233.SetInt("_DstBlend", 10);
				F1233.SetInt("_Cull", 0);
				F1233.SetInt("_ZWrite", 0);
				F1233.SetInt("_ZTest", 4);
			}
		}
	}

	private bool LoadObjFile(string P_0)
	{
		try
		{
			if (string.IsNullOrEmpty(P_0) || !File.Exists(P_0))
			{
				return false;
			}
			using FileStream fileStream = File.OpenRead(P_0);
			return LoadObjStream(fileStream);
		}
		catch
		{
			return false;
		}
	}

	private bool LoadObjStream(Stream P_0)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		try
		{
			if (P_0 == null)
			{
				return false;
			}
			using BinaryReader binaryReader = new BinaryReader(P_0);
			if (binaryReader.ReadUInt32() != 944264013 || binaryReader.ReadInt32() != 1)
			{
				return false;
			}
			int num = binaryReader.ReadInt32();
			if (num <= 0 || num > 128)
			{
				return false;
			}
			F1231 = new Vector3[num];
			for (int i = 0; i < num; i++)
			{
				F1231[i] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			}
			int num2 = binaryReader.ReadInt32();
			if (num2 <= 0 || num2 > 65535)
			{
				return false;
			}
			Vector3[] array = new Vector3[num2];
			Vector3[] array2 = new Vector3[num2];
			Vector2[] array3 = new Vector2[num2];
			Color32[] array4 = new Color32[num2];
			for (int j = 0; j < num2; j++)
			{
				array[j] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array2[j] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array3[j] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array4[j] = new Color32(binaryReader.ReadByte(), binaryReader.ReadByte(), binaryReader.ReadByte(), binaryReader.ReadByte());
			}
			int num3 = binaryReader.ReadInt32();
			if (num3 <= 0)
			{
				return false;
			}
			int[] array5 = new int[num3];
			for (int k = 0; k < num3; k++)
			{
				array5[k] = binaryReader.ReadUInt16();
			}
			F1217 = new Mesh
			{
				name = "thojyy_vanguard_soldier",
				hideFlags = (HideFlags)61
			};
			F1217.vertices = array;
			F1217.normals = array2;
			F1217.uv = array3;
			F1217.colors32 = array4;
			F1217.triangles = array5;
			F1217.RecalculateBounds();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static Texture2D M1455()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(8, 1, (TextureFormat)4, false)
		{
			name = "thojyy_unturned_pal",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)0,
			hideFlags = (HideFlags)61
		};
		val.SetPixels32(new Color32[8]
		{
			new Color32((byte)216, (byte)173, (byte)138, byte.MaxValue),
			new Color32((byte)55, (byte)68, (byte)49, byte.MaxValue),
			new Color32((byte)68, (byte)84, (byte)58, byte.MaxValue),
			new Color32((byte)34, (byte)38, (byte)44, byte.MaxValue),
			new Color32((byte)142, (byte)132, (byte)98, byte.MaxValue),
			new Color32((byte)58, (byte)228, (byte)148, byte.MaxValue),
			new Color32((byte)46, (byte)52, (byte)62, byte.MaxValue),
			new Color32((byte)96, (byte)72, (byte)52, byte.MaxValue)
		});
		val.Apply(false, false);
		return val;
	}

	private static void AppendQuad(List<Vector3> P_0, List<Vector3> P_1, List<Vector2> P_2, List<int> P_3, Vector3 P_4, Vector3 P_5, int P_6)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		M1464(P_0, P_1, P_3, P_4, P_5);
		Vector2 item = new Vector2(((float)P_6 + 0.5f) / 8f, 0.5f);
		for (int i = count; i < P_0.Count; i++)
		{
			P_2.Add(item);
		}
	}

	private void M1457()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Expected Obj, but got Unknown
		F1231 = new Vector3[18]
		{
			new Vector3(0f, 1.88f, 0f),
			new Vector3(0f, 1.66f, 0f),
			new Vector3(0f, 1.46f, 0f),
			new Vector3(0f, 1.32f, 0f),
			new Vector3(0f, 1.12f, 0f),
			new Vector3(0f, 0.9f, 0f),
			new Vector3(0.32f, 1.36f, 0f),
			new Vector3(0.38f, 1.12f, -0.06f),
			new Vector3(0.24f, 0.98f, -0.22f),
			new Vector3(-0.32f, 1.36f, 0f),
			new Vector3(-0.38f, 1.12f, -0.06f),
			new Vector3(-0.18f, 1f, -0.24f),
			new Vector3(0.11f, 0.86f, 0f),
			new Vector3(0.11f, 0.46f, 0f),
			new Vector3(0.11f, 0.08f, -0.02f),
			new Vector3(-0.11f, 0.86f, 0f),
			new Vector3(-0.11f, 0.46f, 0f),
			new Vector3(-0.11f, 0.08f, -0.02f)
		};
		if ((Object)(object)F1230 == (Object)null)
		{
			F1230 = M1455();
		}
		List<Vector3> list = new List<Vector3>(1024);
		List<Vector3> list2 = new List<Vector3>(1024);
		List<Vector2> list3 = new List<Vector2>(1024);
		List<int> list4 = new List<int>(2048);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.17f, 1.49f, -0.17f), new Vector3(0.17f, 1.8f, 0.17f), 0);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.19f, 1.69f, -0.19f), new Vector3(0.19f, 1.89f, 0.19f), 1);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.2f, 1.66f, -0.08f), new Vector3(-0.17f, 1.76f, 0.17f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.17f, 1.66f, -0.08f), new Vector3(0.2f, 1.76f, 0.17f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.08f, 1.73f, -0.22f), new Vector3(0.08f, 1.83f, -0.18f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.06f, 1.75f, -0.235f), new Vector3(-0.015f, 1.8f, -0.21f), 5);
		AppendQuad(list, list2, list3, list4, new Vector3(0.015f, 1.75f, -0.235f), new Vector3(0.06f, 1.8f, -0.21f), 5);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.1f, 1.6f, -0.182f), new Vector3(-0.04f, 1.65f, -0.165f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.04f, 1.6f, -0.182f), new Vector3(0.1f, 1.65f, -0.165f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.105f, 1.665f, -0.18f), new Vector3(-0.035f, 1.685f, -0.165f), 7);
		AppendQuad(list, list2, list3, list4, new Vector3(0.035f, 1.665f, -0.18f), new Vector3(0.105f, 1.685f, -0.165f), 7);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.07f, 1.43f, -0.07f), new Vector3(0.07f, 1.5f, 0.07f), 0);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.22f, 0.88f, -0.13f), new Vector3(0.22f, 1.44f, 0.13f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.235f, 0.96f, -0.155f), new Vector3(0.235f, 1.41f, 0.155f), 1);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.16f, 1.14f, -0.17f), new Vector3(0.16f, 1.36f, -0.14f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.23f, 0.87f, -0.145f), new Vector3(0.23f, 0.94f, 0.145f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.05f, 0.865f, -0.155f), new Vector3(0.05f, 0.945f, -0.135f), 4);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.39f, 1.12f, -0.08f), new Vector3(-0.23f, 1.43f, 0.08f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(0.23f, 1.12f, -0.08f), new Vector3(0.39f, 1.43f, 0.08f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.37f, 0.95f, -0.23f), new Vector3(-0.22f, 1.14f, -0.05f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(0.2f, 0.95f, -0.23f), new Vector3(0.37f, 1.14f, -0.05f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.24f, 0.95f, -0.29f), new Vector3(-0.12f, 1.07f, -0.18f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.14f, 0.95f, -0.29f), new Vector3(0.26f, 1.07f, -0.18f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.28f, 0.98f, -0.27f), new Vector3(0.28f, 1.09f, -0.2f), 6);
		AppendQuad(list, list2, list3, list4, new Vector3(0.28f, 1.015f, -0.25f), new Vector3(0.46f, 1.055f, -0.22f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.04f, 1.09f, -0.265f), new Vector3(0.06f, 1.15f, -0.205f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.06f, 0.84f, -0.26f), new Vector3(0.13f, 0.99f, -0.21f), 4);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.21f, 0.16f, -0.1f), new Vector3(-0.02f, 0.88f, 0.1f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(0.02f, 0.16f, -0.1f), new Vector3(0.21f, 0.88f, 0.1f), 2);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.215f, 0.41f, -0.12f), new Vector3(-0.015f, 0.51f, -0.09f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.015f, 0.41f, -0.12f), new Vector3(0.215f, 0.51f, -0.09f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(-0.22f, 0f, -0.14f), new Vector3(-0.01f, 0.17f, 0.11f), 3);
		AppendQuad(list, list2, list3, list4, new Vector3(0.01f, 0f, -0.14f), new Vector3(0.22f, 0.17f, 0.11f), 3);
		Color32[] array = new Color32[list.Count];
		Color32 val = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = val;
		}
		F1217 = new Mesh
		{
			name = "thojyy_unturned_soldier",
			hideFlags = (HideFlags)61
		};
		F1217.SetVertices(list);
		F1217.SetNormals(list2);
		F1217.SetUVs(0, list3);
		F1217.colors32 = array;
		F1217.SetTriangles(list4, 0);
		F1217.RecalculateBounds();
	}

	private static long HashPosition(Vector3 P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		long num = Mathf.RoundToInt(P_0.x * 2000f) & 0x1FFFFFL;
		long num2 = Mathf.RoundToInt(P_0.y * 2000f) & 0x1FFFFFL;
		long num3 = Mathf.RoundToInt(P_0.z * 2000f) & 0x1FFFFFL;
		return num | (num2 << 21) | (num3 << 42);
	}

	private static Mesh BuildOutlineMesh(Mesh P_0, float P_1 = 0.012f)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		Mesh val = Object.Instantiate<Mesh>(P_0);
		((Object)val).hideFlags = (HideFlags)61;
		Vector3[] vertices = val.vertices;
		Vector3[] normals = val.normals;
		if (normals != null && normals.Length == vertices.Length)
		{
			Dictionary<long, Vector3> dictionary = new Dictionary<long, Vector3>(vertices.Length);
			for (int i = 0; i < vertices.Length; i++)
			{
				long key = HashPosition(vertices[i]);
				Vector3 val2 = normals[i];
				if (val2.sqrMagnitude > 1E-08f)
				{
					val2.Normalize();
				}
				dictionary[key] = (dictionary.TryGetValue(key, out var value) ? (value + val2) : val2);
			}
			Vector3[] array = new Vector3[vertices.Length];
			Color32[] array2 = new Color32[vertices.Length];
			Color32 val3 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			for (int j = 0; j < vertices.Length; j++)
			{
				long key2 = HashPosition(vertices[j]);
				Vector3 val4;
				if (dictionary.TryGetValue(key2, out var value2) && value2.sqrMagnitude > 1E-08f)
				{
					val4 = value2.normalized;
				}
				else
				{
					val4 = ((normals[j].sqrMagnitude > 1E-08f) ? normals[j].normalized : Vector3.up);
				}
				ref Vector3 reference = ref vertices[j];
				reference += val4 * P_1;
				array[j] = val4;
				array2[j] = val3;
			}
			val.vertices = vertices;
			val.normals = array;
			val.colors32 = array2;
			val.RecalculateBounds();
		}
		return val;
	}

	private static Mesh BuildGridMesh()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		Vector3[] array = new Vector3[200];
		Color[] array2 = new Color[array.Length];
		int[] array3 = new int[588];
		int num = 0;
		int num2 = 0;
		M1461(0.56f, 0.58f, new Color(0.54f, 0.36f, 0.96f, 0.48f), 48, array, array2, array3, ref num, ref num2);
		M1461(0.32f, 0.335f, new Color(0.75f, 0.62f, 0.98f, 0.22f), 48, array, array2, array3, ref num, ref num2);
		M1462(new Vector3(-0.62f, 0.002f, -0.006f), new Vector3(0.62f, 0.002f, 0.006f), new Color(0.54f, 0.36f, 0.96f, 0.16f), array, array2, array3, ref num, ref num2);
		M1462(new Vector3(-0.006f, 0.002f, -0.62f), new Vector3(0.006f, 0.002f, 0.62f), new Color(0.54f, 0.36f, 0.96f, 0.16f), array, array2, array3, ref num, ref num2);
		Mesh val = new Mesh
		{
			name = "thojyy_preview_floor",
			hideFlags = (HideFlags)61,
			vertices = array,
			colors = array2,
			triangles = array3
		};
		val.RecalculateBounds();
		return val;
	}

	private static void M1461(float P_0, float P_1, Color P_2, int P_3, Vector3[] P_4, Color[] P_5, int[] P_6, ref int P_7, ref int P_8)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		int num = P_7;
		for (int i = 0; i < P_3; i++)
		{
			float num2 = (float)i / (float)P_3 * (float)Math.PI * 2f;
			float num3 = Mathf.Cos(num2);
			float num4 = Mathf.Sin(num2);
			P_4[P_7] = new Vector3(num3 * P_0, 0.002f, num4 * P_0);
			P_5[P_7] = P_2;
			P_4[P_7 + 1] = new Vector3(num3 * P_1, 0.002f, num4 * P_1);
			P_5[P_7 + 1] = P_2;
			P_7 += 2;
		}
		for (int j = 0; j < P_3; j++)
		{
			int num5 = num + j * 2;
			int num6 = num + (j + 1) % P_3 * 2;
			P_6[P_8++] = num5;
			P_6[P_8++] = num6 + 1;
			P_6[P_8++] = num5 + 1;
			P_6[P_8++] = num5;
			P_6[P_8++] = num6;
			P_6[P_8++] = num6 + 1;
		}
	}

	private static void M1462(Vector3 P_0, Vector3 P_1, Color P_2, Vector3[] P_3, Color[] P_4, int[] P_5, ref int P_6, ref int P_7)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		int num = P_6;
		P_3[P_6] = new Vector3(P_0.x, P_0.y, P_0.z);
		P_4[P_6++] = P_2;
		P_3[P_6] = new Vector3(P_1.x, P_0.y, P_0.z);
		P_4[P_6++] = P_2;
		P_3[P_6] = new Vector3(P_1.x, P_0.y, P_1.z);
		P_4[P_6++] = P_2;
		P_3[P_6] = new Vector3(P_0.x, P_0.y, P_1.z);
		P_4[P_6++] = P_2;
		P_5[P_7++] = num;
		P_5[P_7++] = num + 2;
		P_5[P_7++] = num + 1;
		P_5[P_7++] = num;
		P_5[P_7++] = num + 3;
		P_5[P_7++] = num + 2;
	}

	private void EnsurePreviewMeshes()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F1222 == (Object)null || (Object)(object)F1227 == (Object)null)
		{
			BuildFallbackMeshes(out F1222, out F1227);
			F1226 = 0.0085f;
			F1225 = BuildOutlineMesh(F1222, F1226);
		}
		if ((Object)(object)F1229 == (Object)null)
		{
			F1229 = BuildGridMesh();
		}
		EnsureGlMaterial();
		if ((Object)(object)F1228 == (Object)null)
		{
			Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
			if ((Object)(object)val != (Object)null)
			{
				F1228 = new Material(val)
				{
					hideFlags = (HideFlags)61
				};
				F1228.SetColor("_Color", Color.white);
				F1228.SetInt("_SrcBlend", 5);
				F1228.SetInt("_DstBlend", 10);
				F1228.SetInt("_Cull", 0);
				F1228.SetInt("_ZWrite", 0);
				F1228.SetInt("_ZTest", 4);
			}
		}
	}

	private static void M1464(List<Vector3> P_0, List<Vector3> P_1, List<int> P_2, Vector3 P_3, Vector3 P_4, float P_5 = 0f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(P_3.x, P_3.y, P_3.z);
		Vector3 val2 = new Vector3(P_4.x, P_3.y, P_3.z);
		Vector3 val3 = new Vector3(P_4.x, P_3.y, P_4.z);
		Vector3 val4 = new Vector3(P_3.x, P_3.y, P_4.z);
		Vector3 val5 = new Vector3(P_3.x + P_5, P_4.y, P_3.z);
		Vector3 val6 = new Vector3(P_4.x + P_5, P_4.y, P_3.z);
		Vector3 val7 = new Vector3(P_4.x + P_5, P_4.y, P_4.z);
		Vector3 val8 = new Vector3(P_3.x + P_5, P_4.y, P_4.z);
		M1465(P_0, P_1, P_2, val, val5, val6, val2, Vector3.back);
		M1465(P_0, P_1, P_2, val3, val7, val8, val4, Vector3.forward);
		M1465(P_0, P_1, P_2, val4, val8, val5, val, Vector3.left);
		M1465(P_0, P_1, P_2, val2, val6, val7, val3, Vector3.right);
		M1465(P_0, P_1, P_2, val5, val8, val7, val6, Vector3.up);
		M1465(P_0, P_1, P_2, val4, val, val2, val3, Vector3.down);
	}

	private static void M1465(List<Vector3> P_0, List<Vector3> P_1, List<int> P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, Vector3 P_7)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		Vector3 val = Vector3.Cross(P_4 - P_3, P_5 - P_3);
		if (val.sqrMagnitude > 1E-08f)
		{
			val.Normalize();
			if (Vector3.Dot(val, P_7) < 0f)
			{
				Vector3 val2 = P_4;
				P_4 = P_6;
				P_6 = val2;
				val = -val;
			}
		}
		else
		{
			val = P_7;
		}
		P_0.Add(P_3);
		P_0.Add(P_4);
		P_0.Add(P_5);
		P_0.Add(P_6);
		P_1.Add(val);
		P_1.Add(val);
		P_1.Add(val);
		P_1.Add(val);
		P_2.Add(count);
		P_2.Add(count + 1);
		P_2.Add(count + 2);
		P_2.Add(count);
		P_2.Add(count + 2);
		P_2.Add(count + 3);
	}

	private static void M1466(List<Vector3> P_0, List<Vector3> P_1, List<int> P_2, float P_3, float P_4, float P_5, float P_6, float P_7, float P_8, int P_9, bool P_10, bool P_11)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < P_9; i++)
		{
			float num = (float)i / (float)P_9 * (float)Math.PI * 2f;
			float num2 = (float)(i + 1) / (float)P_9 * (float)Math.PI * 2f;
			Vector3 val = new Vector3(0f, Mathf.Cos(num), Mathf.Sin(num));
			Vector3 val2 = new Vector3(0f, Mathf.Cos(num2), Mathf.Sin(num2));
			Vector3 val3 = new Vector3(P_3, P_5, P_6) + val * P_7;
			Vector3 val4 = new Vector3(P_3, P_5, P_6) + val2 * P_7;
			Vector3 val5 = new Vector3(P_4, P_5, P_6) + val2 * P_8;
			Vector3 val6 = new Vector3(P_4, P_5, P_6) + val * P_8;
			Vector3 val7 = val + val2;
			M1465(P_0, P_1, P_2, val3, val4, val5, val6, val7.normalized);
			if (P_10)
			{
				int count = P_0.Count;
				P_0.Add(new Vector3(P_3, P_5, P_6));
				P_0.Add(val4);
				P_0.Add(val3);
				P_1.Add(Vector3.left);
				P_1.Add(Vector3.left);
				P_1.Add(Vector3.left);
				P_2.Add(count);
				P_2.Add(count + 1);
				P_2.Add(count + 2);
			}
			if (P_11)
			{
				int count2 = P_0.Count;
				P_0.Add(new Vector3(P_4, P_5, P_6));
				P_0.Add(val6);
				P_0.Add(val5);
				P_1.Add(Vector3.right);
				P_1.Add(Vector3.right);
				P_1.Add(Vector3.right);
				P_2.Add(count2);
				P_2.Add(count2 + 1);
				P_2.Add(count2 + 2);
			}
		}
	}

	private static void BuildFallbackMeshes(out Mesh P_0, out Mesh P_1)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected Obj, but got Unknown
		List<Vector3> list = new List<Vector3>(1024);
		List<Vector3> list2 = new List<Vector3>(1024);
		List<int> list3 = new List<int>(2048);
		M1464(list, list2, list3, new Vector3(-0.77f, 0.77f, -0.036f), new Vector3(-0.73f, 1.02f, 0.036f));
		M1464(list, list2, list3, new Vector3(-0.73f, 0.84f, -0.03f), new Vector3(-0.37f, 1.01f, 0.03f));
		M1464(list, list2, list3, new Vector3(-0.69f, 0.78f, -0.022f), new Vector3(-0.46f, 0.85f, 0.022f), 0.06f);
		M1466(list, list2, list3, -0.37f, -0.24f, 0.96f, 0f, 0.024f, 0.024f, 10, false, false);
		M1464(list, list2, list3, new Vector3(-0.25f, 0.85f, -0.042f), new Vector3(0.15f, 1.03f, 0.042f));
		M1464(list, list2, list3, new Vector3(-0.08f, 0.95f, -0.048f), new Vector3(0.08f, 1f, 0.048f));
		M1464(list, list2, list3, new Vector3(-0.27f, 1f, -0.026f), new Vector3(-0.21f, 1.028f, 0.026f));
		M1464(list, list2, list3, new Vector3(-0.25f, 0.65f, -0.027f), new Vector3(-0.15f, 0.86f, 0.027f), 0.055f);
		M1464(list, list2, list3, new Vector3(-0.14f, 0.8f, -0.014f), new Vector3(-0.01f, 0.84f, 0.014f));
		M1464(list, list2, list3, new Vector3(0f, 0.69f, -0.026f), new Vector3(0.11f, 0.86f, 0.026f), -0.025f);
		M1464(list, list2, list3, new Vector3(0.03f, 0.56f, -0.026f), new Vector3(0.14f, 0.7f, 0.026f), -0.035f);
		M1464(list, list2, list3, new Vector3(-0.23f, 1.03f, -0.024f), new Vector3(0.48f, 1.056f, 0.024f));
		M1464(list, list2, list3, new Vector3(0.15f, 0.89f, -0.036f), new Vector3(0.5f, 1.025f, 0.036f));
		M1464(list, list2, list3, new Vector3(0.28f, 0.73f, -0.02f), new Vector3(0.35f, 0.89f, 0.02f));
		M1466(list, list2, list3, 0.5f, 0.73f, 0.962f, 0f, 0.019f, 0.019f, 12, false, false);
		M1464(list, list2, list3, new Vector3(0.52f, 0.96f, -0.022f), new Vector3(0.57f, 1.02f, 0.022f));
		M1466(list, list2, list3, 0.73f, 0.84f, 0.962f, 0f, 0.027f, 0.025f, 12, true, true);
		M1464(list, list2, list3, new Vector3(-0.16f, 1.055f, -0.022f), new Vector3(-0.11f, 1.105f, 0.022f));
		M1464(list, list2, list3, new Vector3(0.03f, 1.055f, -0.022f), new Vector3(0.08f, 1.105f, 0.022f));
		M1466(list, list2, list3, -0.25f, -0.17f, 1.142f, 0f, 0.05f, 0.04f, 16, false, false);
		M1466(list, list2, list3, -0.17f, 0.09f, 1.142f, 0f, 0.038f, 0.038f, 16, false, false);
		M1466(list, list2, list3, 0.09f, 0.21f, 1.142f, 0f, 0.038f, 0.056f, 16, false, false);
		M1464(list, list2, list3, new Vector3(-0.06f, 1.178f, -0.02f), new Vector3(-0.01f, 1.21f, 0.02f));
		int count = list.Count;
		Vector2[] array = new Vector2[count];
		Color32[] array2 = new Color32[count];
		Color32 val = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int i = 0; i < count; i++)
		{
			Vector3 val2 = list[i];
			array[i] = new Vector2((val2.x + 0.78f + val2.z * 0.12f) / 1.64f, (val2.y - 0.55f + val2.z * 0.08f) / 0.68f);
			array2[i] = val;
		}
		P_0 = new Mesh
		{
			name = "thojyy_preview_rifle",
			hideFlags = (HideFlags)61
		};
		P_0.SetVertices(list);
		P_0.SetNormals(list2);
		P_0.uv = array;
		P_0.colors32 = array2;
		P_0.SetTriangles(list3, 0);
		P_0.RecalculateBounds();
		List<Vector3> list4 = new List<Vector3>(128);
		List<Color> list5 = new List<Color>(128);
		List<int> list6 = new List<int>(256);
		Color val3 = new Color(0.16f, 0.88f, 0.96f, 0.58f);
		Color val4 = new Color(0.45f, 0.98f, 1f, 0.82f);
		Color val5 = new Color(1f, 0.22f, 0.28f, 0.95f);
		M1468(list4, list5, list6, 0.206f, 1.142f, 0f, 0.052f, 18, val3, val4);
		M1468(list4, list5, list6, -0.246f, 1.142f, 0f, 0.046f, 18, val3, val4);
		M1469(list4, list5, list6, -0.248f, 1.142f, 0f, 0.036f, 0.003f, val5);
		M1469(list4, list5, list6, -0.248f, 1.142f, 0f, 0.003f, 0.036f, val5);
		P_1 = new Mesh
		{
			name = "Scope_Reticule_Lens",
			hideFlags = (HideFlags)61
		};
		P_1.SetVertices(list4);
		P_1.SetColors(list5);
		P_1.SetTriangles(list6, 0);
		P_1.RecalculateNormals();
		P_1.RecalculateBounds();
	}

	private static void M1468(List<Vector3> P_0, List<Color> P_1, List<int> P_2, float P_3, float P_4, float P_5, float P_6, int P_7, Color P_8, Color P_9)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		P_0.Add(new Vector3(P_3, P_4, P_5));
		P_1.Add(P_8);
		for (int i = 0; i < P_7; i++)
		{
			float num = (float)i / (float)P_7 * (float)Math.PI * 2f;
			P_0.Add(new Vector3(P_3, P_4 + Mathf.Cos(num) * P_6, P_5 + Mathf.Sin(num) * P_6));
			P_1.Add(P_9);
		}
		for (int j = 0; j < P_7; j++)
		{
			int item = count + 1 + j;
			int item2 = count + 1 + (j + 1) % P_7;
			P_2.Add(count);
			P_2.Add(item);
			P_2.Add(item2);
			P_2.Add(count);
			P_2.Add(item2);
			P_2.Add(item);
		}
	}

	private static void M1469(List<Vector3> P_0, List<Color> P_1, List<int> P_2, float P_3, float P_4, float P_5, float P_6, float P_7, Color P_8)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int count = P_0.Count;
		P_0.Add(new Vector3(P_3, P_4 - P_6, P_5 - P_7));
		P_1.Add(P_8);
		P_0.Add(new Vector3(P_3, P_4 + P_6, P_5 - P_7));
		P_1.Add(P_8);
		P_0.Add(new Vector3(P_3, P_4 + P_6, P_5 + P_7));
		P_1.Add(P_8);
		P_0.Add(new Vector3(P_3, P_4 - P_6, P_5 + P_7));
		P_1.Add(P_8);
		P_2.Add(count);
		P_2.Add(count + 1);
		P_2.Add(count + 2);
		P_2.Add(count);
		P_2.Add(count + 2);
		P_2.Add(count + 3);
	}

	private void ResizePreviewTarget()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		int num = Mathf.Clamp(F1241, 128, 768);
		int num2 = Mathf.Clamp(F1242, 128, 768);
		if ((Object)(object)previewRenderTexture != (Object)null && (Mathf.Abs(((Texture)previewRenderTexture).width - num) > 8 || Mathf.Abs(((Texture)previewRenderTexture).height - num2) > 8))
		{
			previewRenderTexture.Release();
			Object.Destroy((Object)(object)previewRenderTexture);
			previewRenderTexture = null;
		}
		if ((Object)(object)previewRenderTexture == (Object)null)
		{
			previewRenderTexture = new RenderTexture(num, num2, 24, (RenderTextureFormat)0)
			{
				name = "thojyy_esp_preview_rt",
				antiAliasing = 4,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			previewRenderTexture.Create();
		}
		if (commandBuffer == null)
		{
			commandBuffer = new CommandBuffer
			{
				name = "thojyy_esp_preview_cmd"
			};
		}
	}

	public static int M1471(int P_0)
	{
		return P_0 switch
		{
			1 => 0, 
			6 => 5, 
			7 => 6, 
			8 => 4, 
			_ => 7, 
		};
	}

	private bool M1472(bool P_0, int P_1)
	{
		if (!P_0)
		{
			return false;
		}
		switch (Mathf.Clamp(config.ChamsPreviewModel, 0, F1181.Length - 1))
		{
		case 0:
			return P_1 == 2;
		default:
			return false;
		case 1:
		case 2:
			return true;
		}
	}

	public void RenderPreview(bool P_0, ChamsRenderer P_1, int P_2, bool P_3)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		F1194 = P_1;
		if (!P_0)
		{
			return;
		}
		config.PreviewUse3DOrbit = false;
		if (!config.PreviewUse3DOrbit)
		{
			return;
		}
		bool flag = M1472(P_3, P_2);
		if (flag)
		{
			EnsurePreviewMeshes();
			if ((Object)(object)F1222 == (Object)null)
			{
				return;
			}
		}
		else
		{
			int num = Mathf.Clamp(config.ChamsPreviewModel, 0, F1181.Length - 1);
			int num2;
			if (P_3)
			{
				num2 = ((num != 0) ? Mathf.Clamp(num - 4, 0, F1182.Length - 1) : ((P_2 == 3) ? 2 : 0));
			}
			else
			{
				num2 = Mathf.Clamp(config.EspPreviewModel, 0, F1180.Length - 1) % F1182.Length;
			}
			SelectChamsModel(num2);
			if ((Object)(object)F1217 == (Object)null)
			{
				return;
			}
		}
		ResizePreviewTarget();
		if ((Object)(object)previewRenderTexture == (Object)null || commandBuffer == null)
		{
			return;
		}
		if (config.EspPreviewAutoSpin && !F1239)
		{
			F1236 = Mathf.Repeat(F1236 + Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 24f, 360f);
		}
		float num3 = (float)((Texture)previewRenderTexture).width / (float)Mathf.Max(1, ((Texture)previewRenderTexture).height);
		float num4 = (flag ? Mathf.Clamp(F1238 * 0.8f, 1.45f, 3.1f) : F1238);
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = 1f;
		identity.m11 = 1f;
		identity.m13 = -0.92f;
		identity.m22 = -1f;
		identity.m23 = 0f - num4;
		Matrix4x4 val = Matrix4x4.Perspective(38f, num3, 0.1f, 20f);
		float num5 = (P_3 ? F1237 : 0f);
		Matrix4x4 val2 = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, F1236, 0f), Vector3.one);
		Matrix4x4 val3 = (flag ? (Matrix4x4.TRS(new Vector3(0f, 0.92f, 0f), Quaternion.Euler(num5, F1236, 0f), Vector3.one) * Matrix4x4.TRS(new Vector3(0f, -0.92f, 0f), Quaternion.identity, Vector3.one)) : Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(num5, F1236, 0f), Vector3.one));
		Vector4 globalVector = Shader.GetGlobalVector("_WorldSpaceCameraPos");
		Vector4 globalVector2 = Shader.GetGlobalVector("unity_FogParams");
		Vector4 globalVector3 = Shader.GetGlobalVector("_WorldSpaceLightPos0");
		Vector4 globalVector4 = Shader.GetGlobalVector("_LightColor0");
		commandBuffer.Clear();
		commandBuffer.SetRenderTarget(RenderTargetIdentifier.op_Implicit((Texture)(object)previewRenderTexture));
		commandBuffer.ClearRenderTarget(true, true, new Color(0.05f, 0.042f, 0.082f, 1f));
		commandBuffer.SetViewProjectionMatrices(identity, val);
		commandBuffer.SetGlobalVector("_WorldSpaceCameraPos", new Vector4(0f, 0.92f, 0f - num4, 1f));
		commandBuffer.SetGlobalVector("unity_FogParams", Vector4.zero);
		commandBuffer.SetGlobalVector("_WorldSpaceLightPos0", new Vector4(-0.32f, 0.68f, -0.65f, 0f));
		commandBuffer.SetGlobalVector("_LightColor0", new Vector4(1.3f, 1.28f, 1.25f, 1f));
		if ((Object)(object)F1229 != (Object)null && (Object)(object)F1233 != (Object)null)
		{
			commandBuffer.DrawMesh(F1229, val2, F1233, 0, 0);
		}
		Mesh val4 = (flag ? F1222 : F1217);
		if ((Object)(object)val4 != (Object)null)
		{
			int num6 = ChamsRenderer.M0637(config.ChamsUvAngle);
			if (flag)
			{
				if (F1223 == null || F1223.Length != val4.vertexCount)
				{
					F1223 = val4.uv;
					F1224 = 0;
				}
				if (F1224 != num6 && F1223 != null && F1223.Length == val4.vertexCount)
				{
					RotateUVs(val4, F1223, num6);
					F1224 = num6;
				}
			}
			else
			{
				if (F1218 == null || F1218.Length != val4.vertexCount)
				{
					F1218 = val4.uv;
					F1219 = 0;
				}
				if (F1219 != num6 && F1218 != null && F1218.Length == val4.vertexCount)
				{
					RotateUVs(val4, F1218, num6);
					F1219 = num6;
				}
			}
		}
		if ((P_3 || config.EspPreviewShowChams) && P_1 != null)
		{
			Material val5 = P_1.M0657(P_2, out var val6, out var flag2, out var val7);
			if ((Object)(object)val5 != (Object)null)
			{
				commandBuffer.DrawMesh(val4, val3, val5, 0, 0);
				Mesh val8 = null;
				if (flag2 || (Object)(object)val7 != (Object)null)
				{
					bool flag3 = config.CelToonGlobalOutline || (P_2 >= 0 && P_2 < 8 && config.ChamsMode[P_2] == 18);
					if (flag)
					{
						float num7 = (flag3 ? Mathf.Clamp(config.CelToonOutlineWidth * 0.65f, 0.003f, 0.035f) : 0.0085f);
						if ((Object)(object)F1225 == (Object)null || Mathf.Abs(F1226 - num7) > 0.0005f)
						{
							if ((Object)(object)F1225 != (Object)null)
							{
								Object.Destroy((Object)(object)F1225);
							}
							F1225 = BuildOutlineMesh(F1222, num7);
							F1226 = num7;
						}
						val8 = F1225;
					}
					else
					{
						float num8 = (flag3 ? Mathf.Clamp(config.CelToonOutlineWidth * 0.85f, 0.004f, 0.055f) : 0.012f);
						if ((Object)(object)F1220 == (Object)null || Mathf.Abs(F1221 - num8) > 0.0005f)
						{
							if ((Object)(object)F1220 != (Object)null)
							{
								Object.Destroy((Object)(object)F1220);
							}
							F1220 = BuildOutlineMesh(F1217, num8);
							F1221 = num8;
						}
						val8 = F1220;
					}
				}
				if ((Object)(object)val6 != (Object)null)
				{
					Mesh val9 = ((flag2 && (Object)(object)val8 != (Object)null) ? val8 : val4);
					commandBuffer.DrawMesh(val9, val3, val6, 0, 0);
				}
				if ((Object)(object)val7 != (Object)null && (Object)(object)val8 != (Object)null)
				{
					commandBuffer.DrawMesh(val8, val3, val7, 0, 0);
				}
				if (flag && (Object)(object)F1227 != (Object)null)
				{
					Material val10 = (config.GunChamsSkipOptics ? F1228 : val5);
					if ((Object)(object)val10 != (Object)null)
					{
						commandBuffer.DrawMesh(F1227, val3, val10, 0, 0);
					}
				}
			}
			else if ((Object)(object)F1232 != (Object)null)
			{
				commandBuffer.DrawMesh(val4, val3, F1232, 0, 0);
			}
		}
		else if ((Object)(object)F1232 != (Object)null)
		{
			commandBuffer.DrawMesh(val4, val3, F1232, 0, 0);
		}
		commandBuffer.SetGlobalVector("_WorldSpaceCameraPos", globalVector);
		commandBuffer.SetGlobalVector("unity_FogParams", globalVector2);
		commandBuffer.SetGlobalVector("_WorldSpaceLightPos0", globalVector3);
		commandBuffer.SetGlobalVector("_LightColor0", globalVector4);
		RenderTexture active = RenderTexture.active;
		try
		{
			Graphics.ExecuteCommandBuffer(commandBuffer);
		}
		finally
		{
			RenderTexture.active = active;
		}
	}

	public void DrawEspPreviewSettings(UiLayout P_0, int P_1)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		P_0.BeginSection("Preview");
		config.PreviewUse3DOrbit = false;
		Rect val = P_0.Row(308f);
		P_0.Space(6f);
		int num = Mathf.Clamp(config.EspPreviewModel, 0, F1180.Length - 1);
		int num2 = P_0.Dropdown("prev_mdl", "Model", num, F1180);
		if (num2 != num)
		{
			SelectEspModel(num2);
		}
		config.EspPreviewShowChams = P_0.Toggle("prev_cham", "Preview Chams", config.EspPreviewShowChams);
		P_0.Button("Reset View", () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			F1211 = Vector2.zero;
			F1212 = 1f;
		});
		if (!P_0.MeasureOnly)
		{
			DrawPreviewPanel(val, false);
			if ((int)Event.current.type == 7)
			{
				DrawPreviewIcon(val, P_1);
			}
		}
		P_0.EndSection();
	}

	public void DrawChamsPreviewSettings(UiLayout P_0, int P_1, Action P_2 = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		P_0.BeginSection("Preview");
		config.PreviewUse3DOrbit = false;
		Rect val = P_0.Row(298f);
		P_0.Space(6f);
		int num = Mathf.Clamp(config.ChamsPreviewModel, 0, F1181.Length - 1);
		int num2 = P_0.Dropdown("cham_prev_mdl", "Model", num, F1181);
		if (num2 != num)
		{
			config.ChamsPreviewModel = num2;
		}
		config.ChamsPreviewSplitWall = P_0.Toggle("cham_split", "Wall Split", config.ChamsPreviewSplitWall);
		if (P_2 != null)
		{
			P_0.ButtonRow(("Reset View", () =>
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				config.ChamsPreviewWallSplit = 0.54f;
				F1211 = Vector2.zero;
				F1212 = 1f;
			}, 0), ("Third Person", () =>
			{
				P_2();
			}, 0));
		}
		else
		{
			P_0.Button("Reset View", () =>
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				config.ChamsPreviewWallSplit = 0.54f;
				F1211 = Vector2.zero;
				F1212 = 1f;
			});
		}
		if (!P_0.MeasureOnly)
		{
			DrawPreviewPanel(val, config.ChamsPreviewSplitWall);
			if ((int)Event.current.type == 7)
			{
				M1482(val, P_1);
			}
		}
		P_0.EndSection();
	}

	private void DrawPreviewPanel(Rect P_0, bool P_1)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Invalid comparison between Unknown and I4
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Invalid comparison between Unknown and I4
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		bool flag = UiTheme.F0397 && P_0.Contains(current.mousePosition);
		Rect val = (Rect)((F1214.width > 16f) ? new Rect(P_0.x + F1214.x, P_0.y + F1214.y, F1214.width, F1214.height) : P_0);
		if (((int)current.type == 0 && current.button == 0) & flag)
		{
			float num = val.x + Mathf.Clamp(config.ChamsPreviewWallSplit, 0.18f, 0.82f) * val.width;
			num = Mathf.Clamp(num, P_0.x + 24f, P_0.xMax - 24f);
			if (P_1 && Mathf.Abs(current.mousePosition.x - num) <= 18f)
			{
				F1213 = true;
				config.ChamsPreviewWallSplit = Mathf.Clamp((current.mousePosition.x - val.x) / Mathf.Max(1f, val.width), 0.18f, 0.82f);
			}
			else
			{
				F1239 = true;
				F1240 = current.mousePosition;
			}
			current.Use();
		}
		else if ((int)current.type == 3)
		{
			if (F1213)
			{
				config.ChamsPreviewWallSplit = Mathf.Clamp((current.mousePosition.x - val.x) / Mathf.Max(1f, val.width), 0.18f, 0.82f);
				current.Use();
			}
			else if (F1239)
			{
				Vector2 val2 = current.mousePosition - F1240;
				F1240 = current.mousePosition;
				F1211.x = Mathf.Clamp(F1211.x + val2.x, -48f, 48f);
				F1211.y = Mathf.Clamp(F1211.y + val2.y, -36f, 36f);
				current.Use();
			}
		}
		else if ((int)current.type == 1 || !Input.GetMouseButton(0))
		{
			F1239 = false;
			F1213 = false;
		}
		else if (((int)current.type == 6) & flag)
		{
			F1212 = Mathf.Clamp(F1212 - current.delta.y * 0.045f, 0.78f, 1.38f);
			current.Use();
		}
	}

	private void ClearPreviewBackground(Rect P_0, Texture2D P_1, float P_2)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		GraphicsDraw.FillRect(0f, 0f, P_0.width, P_0.height, new Color(0.035f, 0.028f, 0.062f, 0.96f * P_2));
		if (GraphicsDraw.BeginGlWorld())
		{
			try
			{
				GraphicsDraw.FillRectGradientGl(0f, 0f, P_0.width, P_0.height * 0.65f, new Color(UiTheme.F0324.r * 0.22f, UiTheme.F0324.g * 0.16f, UiTheme.F0324.b * 0.34f, 0.28f * P_2), new Color(0.03f, 0.024f, 0.055f, 0f));
				float num = P_0.height * 0.82f;
				GraphicsDraw.FillRectGradientGl(0f, num, P_0.width, P_0.height - num, new Color(UiTheme.F0324.r * 0.18f, UiTheme.F0324.g * 0.12f, UiTheme.F0324.b * 0.28f, 0.05f * P_2), new Color(UiTheme.F0324.r * 0.32f, UiTheme.F0324.g * 0.22f, UiTheme.F0324.b * 0.48f, 0.22f * P_2));
				Color val = new Color(0.85f, 0.8f, 1f, 0.035f * P_2);
				for (float num2 = 28f; num2 < P_0.width; num2 += 32f)
				{
					GraphicsDraw.FillRectGl(num2, 0f, 1f, P_0.height, val);
				}
				for (float num3 = 28f; num3 < P_0.height; num3 += 32f)
				{
					GraphicsDraw.FillRectGl(0f, num3, P_0.width, 1f, val);
				}
			}
			finally
			{
				GraphicsDraw.EndGl();
			}
		}
		if ((Object)(object)P_1 != (Object)null)
		{
			Color color = GUI.color;
			GUI.color = new Color(UiTheme.F0324.r * 0.55f + 0.45f, UiTheme.F0324.g * 0.55f + 0.45f, UiTheme.F0324.b * 0.55f + 0.45f, 0.11f * P_2);
			float num4 = P_0.height * 0.92f;
			float num5 = num4 * ((float)((Texture)P_1).width / Mathf.Max(1f, (float)((Texture)P_1).height));
			GUI.DrawTexture(new Rect((P_0.width - num5) * 0.5f, (P_0.height - num4) * 0.5f, num5, num4), (Texture)(object)P_1, (ScaleMode)0, true);
			GUI.color = color;
		}
	}

	private static Rect ComputeModelRect(Rect P_0, int P_1, int P_2, float P_3, Vector2 P_4, float P_5, float P_6 = 0.53f)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		float num = P_0.width * 0.84f * P_5;
		float num2 = P_0.height * P_3 * P_5;
		float num3 = (float)P_1 / Mathf.Max(1f, (float)P_2);
		float num4 = num2;
		float num5 = num4 * num3;
		if (num5 > num)
		{
			num5 = num;
			num4 = num5 / Mathf.Max(0.05f, num3);
		}
		float num6 = (P_0.width - num5) * 0.5f + P_4.x;
		float num7 = (P_0.height - num4) * P_6 + P_4.y;
		return new Rect(Mathf.Round(num6), Mathf.Round(num7), Mathf.Round(num5), Mathf.Round(num4));
	}

	private void DrawPreviewIcon(Rect P_0, int P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0350);
		float a = GUI.color.a;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num = Mathf.Clamp(config.EspPreviewModel, 0, F1180.Length - 1);
		string text = null;
		int num2 = -1;
		string text2;
		float num3;
		switch (P_1)
		{
		case 0:
			text2 = F1183[num];
			text = F1184[num];
			num2 = num;
			num3 = 0.81f;
			break;
		case 11:
		{
			int num4 = (num + 1) % F1183.Length;
			text2 = F1183[num4];
			text = F1184[num4];
			num2 = num4;
			num3 = 0.81f;
			break;
		}
		case 1:
			text2 = "Agent_Zombie.png";
			num2 = 3;
			num3 = 0.81f;
			break;
		case 2:
			text2 = "Prop_Bed.png";
			num3 = 0.46f;
			break;
		case 3:
			text2 = "Prop_FlagSpike.png";
			num3 = 0.68f;
			break;
		case 4:
			text2 = "Prop_StorageSafe.png";
			num3 = 0.58f;
			break;
		case 5:
			text2 = "Prop_Sentry.png";
			num3 = 0.68f;
			break;
		case 6:
			text2 = "Prop_Vehicle.png";
			num3 = 0.54f;
			break;
		case 7:
			text2 = "Wep_Maplestrike.png";
			num3 = 0.34f;
			break;
		case 8:
			text2 = "Prop_Animal.png";
			num3 = 0.58f;
			break;
		case 9:
			text2 = "Prop_LootCrate.png";
			num3 = 0.56f;
			break;
		default:
			text2 = F1183[num];
			text = F1184[num];
			num2 = num;
			num3 = 0.78f;
			break;
		}
		T0130 t = LoadPreviewModel(text2);
		Texture2D val = LoadPreviewTexture(text);
		GUI.BeginClip(P_0);
		try
		{
			Rect val2 = new Rect(0f, 0f, P_0.width, P_0.height);
			ClearPreviewBackground(val2, val, a);
			if (t == null || (Object)(object)t.F1245 == (Object)null)
			{
				UiTheme.DrawText(val2, "Preview asset missing", UiTheme.F0381, UiTheme.F0339);
				return;
			}
			Rect val3 = ComputeModelRect(val2, ((Texture)t.F1245).width, ((Texture)t.F1245).height, num3, F1211, F1212, 0.52f);
			if ((Object)(object)UiTheme.F0396 != (Object)null)
			{
				Color color = GUI.color;
				GUI.color = new Color(0f, 0f, 0f, 0.52f * a);
				GUI.DrawTexture(new Rect(val3.center.x - val3.width * 0.44f, val3.yMax - 10f, val3.width * 0.88f, 22f), (Texture)(object)UiTheme.F0396);
				GUI.color = color;
			}
			Texture2D val4 = t.F1245;
			if (config.EspPreviewShowChams)
			{
				int num5 = M1471(P_1);
				Texture2D val5 = RasterizePreview(t, num5);
				if ((Object)(object)val5 != (Object)null)
				{
					val4 = val5;
				}
			}
			Color color2 = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, a);
			GUI.DrawTexture(val3, (Texture)(object)val4, (ScaleMode)0, true);
			GUI.color = color2;
			M1480(val2, val3, P_1, num2, a, realtimeSinceStartup);
		}
		finally
		{
			GUI.EndClip();
		}
		GraphicsDraw.DrawRectOutline(P_0.x, P_0.y, P_0.width, P_0.height, new Color(1f, 1f, 1f, 0.08f * a));
	}

	private void M1480(Rect P_0, Rect P_1, int P_2, int P_3, float P_4, float P_5)
	{
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1294: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1313: Unknown result type (might be due to invalid IL or missing references)
		//IL_131d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_125e: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Unknown result type (might be due to invalid IL or missing references)
		//IL_1276: Unknown result type (might be due to invalid IL or missing references)
		//IL_1278: Unknown result type (might be due to invalid IL or missing references)
		//IL_122d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1231: Unknown result type (might be due to invalid IL or missing references)
		//IL_124c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1005: Unknown result type (might be due to invalid IL or missing references)
		//IL_100a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1024: Unknown result type (might be due to invalid IL or missing references)
		//IL_1037: Unknown result type (might be due to invalid IL or missing references)
		//IL_103c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1056: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1088: Unknown result type (might be due to invalid IL or missing references)
		//IL_109b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_112a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1157: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1407: Unknown result type (might be due to invalid IL or missing references)
		//IL_140e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.MenuEnabled && config.EspMaster;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		string text = "";
		string text2 = "18m";
		float num = 0.88f;
		int num2 = Mathf.Clamp(config.EspPreviewModel, 0, F1180.Length - 1);
		bool flag7;
		bool flag8;
		string text3;
		Color val;
		switch (P_2)
		{
		case 0:
			if (flag)
			{
			}
			flag7 = config.PlayerBox;
			flag2 = config.PlayerSkeleton;
			flag3 = config.PlayerHealth;
			flag5 = config.PlayerHeadDot;
			flag6 = config.PlayerSnapline;
			flag8 = config.PlayerDistance;
			text3 = (config.PlayerName ? F1180[num2] : "");
			text = (config.PlayerWeapon ? F1185[num2] : "");
			val = UiTheme.M0468(config.PlayerColorIdx);
			break;
		case 11:
		{
			int num3 = (num2 + 1) % F1180.Length;
			if (flag)
			{
			}
			flag7 = config.NpcBox;
			flag2 = config.NpcSkeleton;
			flag3 = config.NpcHealth;
			flag5 = config.NpcHeadDot;
			flag6 = config.NpcSnapline;
			flag8 = config.NpcDistance;
			text3 = (config.NpcName ? (F1180[num3] + "  ·  NPC") : "");
			text2 = "14m";
			num = 1f;
			val = UiTheme.M0468(config.NpcColorIdx);
			break;
		}
		case 1:
			if (flag)
			{
			}
			flag7 = config.ZombieBox;
			flag2 = config.ZombieSkeleton;
			flag3 = config.ZombieHealth;
			flag4 = config.ZombieHealthText;
			flag5 = config.ZombieHeadDot;
			flag6 = config.ZombieSnapline;
			flag8 = config.ZombieDistance;
			text3 = (config.ZombieName ? "Mega Zombie [BOSS]" : "");
			text2 = "12m";
			num = 0.76f;
			val = (Color)(config.ZombieUseCustomColor ? UiTheme.M0468(config.ZombieColorIdx) : new Color(1f, 0.84f, 0.22f));
			break;
		case 2:
			if (flag)
			{
			}
			flag7 = config.BedBox;
			flag6 = config.BedSnapline;
			flag8 = config.BedDistance;
			text3 = (config.BedShowClaimed ? "Spec-Ops Cot [CLAIMED]" : "Spec-Ops Cot");
			text2 = "22m";
			val = UiTheme.M0468(config.BedColorIdx);
			break;
		case 3:
			if (flag)
			{
			}
			flag7 = config.FlagBox;
			flag6 = config.FlagSnapline;
			flag8 = config.FlagDistance;
			text3 = (config.FlagShowStatus ? "Claim Flag [ACTIVE]" : "Claim Flag");
			text2 = "34m";
			val = UiTheme.M0468(config.FlagColorIdx);
			break;
		case 4:
			if (flag)
			{
			}
			flag7 = config.StorageBox;
			flag6 = config.StorageSnapline;
			flag8 = config.StorageDistance;
			text3 = (config.StorageShowLocked ? "Metal Locker [LOCKED]" : "Metal Locker");
			text2 = "16m";
			val = UiTheme.M0468(config.StorageColorIdx);
			break;
		case 5:
			if (flag)
			{
			}
			flag7 = config.SentryBox;
			flag6 = config.SentrySnapline;
			flag8 = config.SentryDistance;
			text3 = (config.SentryShowStatus ? "Sentry Turret [POWERED]" : "Sentry Turret");
			text2 = "26m";
			val = UiTheme.M0468(config.SentryColorIdx);
			break;
		case 6:
			if (flag)
			{
			}
			flag7 = config.VehicleBox3D || config.VehicleBox2D;
			flag6 = config.VehicleSnapline;
			flag8 = config.VehicleDistance;
			text3 = (config.VehicleName ? "Armored APC [UNLOCKED]" : "");
			text = (config.VehicleStats ? "HP 94%  |  Fuel 78%" : "");
			text2 = "45m";
			val = (Color)(config.VehicleUseCustomColor ? UiTheme.M0468(config.VehicleColorIdx) : new Color(1f, 0.85f, 0.3f));
			break;
		case 7:
			if (flag)
			{
			}
			flag7 = config.ItemBox;
			flag6 = config.ItemSnapline;
			flag8 = config.ItemDistance;
			text3 = (config.ItemName ? "Maplestrike x1" : "");
			text = "[Military Rifle]";
			text2 = "8m";
			val = PlayerInfoEsp.rarityColors[Mathf.Clamp(5, 0, PlayerInfoEsp.rarityColors.Length - 1)];
			break;
		case 8:
			if (flag)
			{
			}
			flag7 = config.AnimalBox;
			flag3 = config.AnimalHealth;
			flag6 = config.AnimalSnapline;
			flag8 = config.AnimalDistance;
			text3 = (config.AnimalName ? "Alpha Wolf" : "");
			text2 = "29m";
			num = 0.82f;
			val = (Color)(config.AnimalUseCustomColor ? UiTheme.M0468(config.AnimalColorIdx) : new Color(0.3f, 0.85f, 1f));
			break;
		case 9:
			if (flag && !config.AirdropEsp && !config.ResourceEsp && !config.LocationEsp)
			{
			}
			flag7 = true;
			flag6 = config.AirdropEsp;
			flag8 = true;
			if (config.AirdropEsp)
			{
				text3 = "[CARE PACKAGE]";
			}
			else if (config.FarmEsp)
			{
				text3 = "[CROP 100%]";
			}
			else
			{
				text3 = (config.ResourceEsp ? "[ORE VEIN]" : "[SEATTLE BASE]");
			}
			text2 = "185m";
			val = new Color(0.25f, 0.96f, 0.92f);
			break;
		default:
			if (flag && !config.SoundEsp && !config.ZombieVisionCone && !config.PlayerVisionCone && !config.BulletImpactMarkers)
			{
			}
			flag7 = true;
			flag2 = true;
			flag8 = true;
			text3 = F1180[num2] + " [TACTICAL]";
			text = (config.SoundEsp ? "[FOOTSTEP RING 75m]" : "[VISION CONE 72 deg]");
			text2 = "19m";
			val = new Color(0.24f, 0.88f, 1f);
			break;
		}
		Color val2 = M1490(val, P_5);
		val2.a *= P_4;
		Rect val3 = new Rect(Mathf.Clamp(P_1.x - 4f, 8f, P_0.width - 16f), Mathf.Clamp(P_1.y - 3f, 12f, P_0.height - 24f), Mathf.Clamp(P_1.width + 8f, 16f, P_0.width - 16f), Mathf.Clamp(P_1.height + 6f, 16f, P_0.height - 36f));
		Vector2 val4 = config.SnaplineOrigin switch
		{
			1 => new Vector2(P_0.width * 0.5f, P_0.height * 0.5f), 
			2 => new Vector2(P_0.width * 0.5f, 20f), 
			_ => new Vector2(P_0.width * 0.5f, P_0.height - 4f), 
		};
		if (GraphicsDraw.BeginGlWorld())
		{
			try
			{
				switch (P_2)
				{
				case 9:
					GraphicsDraw.FillRectGradientGl(P_1.center.x - 2f, 20f, 4f, Mathf.Max(8f, P_1.y - 20f), new Color(val2.r, val2.g, val2.b, 0.05f), new Color(val2.r, val2.g, val2.b, 0.72f * P_4));
					break;
				case 10:
				{
					float num4 = Mathf.Repeat(P_5 * 0.65f, 1f);
					float num5 = Mathf.Lerp(14f, 68f, num4);
					Color val5 = new Color(val2.r, val2.g, val2.b, (1f - num4) * 0.75f * P_4);
					GraphicsDraw.DrawCircleOutline(new Vector2(P_1.center.x, P_1.yMax - 6f), num5, val5, 1.8f, 28);
					if (P_3 >= 0)
					{
						Vector2 val6 = M1481(P_1, P_3, 1);
						Vector2 val7 = val6 + new Vector2(68f, -26f);
						Vector2 val8 = val6 + new Vector2(68f, 28f);
						GL.Color(new Color(1f, 0.42f, 0.28f, 0.16f * P_4));
						GL.Vertex3(val6.x, val6.y, 0f);
						GL.Vertex3(val7.x, val7.y, 0f);
						GL.Vertex3(val8.x, val8.y, 0f);
						GL.Vertex3(val6.x, val6.y, 0f);
						GraphicsDraw.DrawLineGl(val6, val7, new Color(1f, 0.48f, 0.32f, 0.65f * P_4), 1.3f);
						GraphicsDraw.DrawLineGl(val6, val8, new Color(1f, 0.48f, 0.32f, 0.65f * P_4), 1.3f);
					}
					break;
				}
				}
				if (flag2 && P_3 >= 0 && P_3 < F1191.Length)
				{
					float num6 = Mathf.Clamp(config.SkeletonThickness, 1.2f, 4.2f) * 0.9f;
					float num7 = Mathf.Clamp(num6 * 0.56f, 1.15f, 1.85f);
					float num8 = Mathf.Clamp(num7 + 0.95f, 1.85f, 2.75f);
					float num9 = Mathf.Clamp(num6 * 3f + 2.5f, 5f, 13f);
					Color val9 = new Color(Mathf.Lerp(0.96f, val2.r, 0.38f), Mathf.Lerp(0.98f, val2.g, 0.38f), Mathf.Lerp(1f, val2.b, 0.38f), 0.95f * P_4);
					Color val10 = new Color(0.01f, 0.015f, 0.03f, 0.24f * P_4);
					Vector2 val11 = M1481(P_1, P_3, 0);
					Vector2 val12 = M1481(P_1, P_3, 1);
					Vector2 val13 = (val11 + val12) * 0.5f;
					float num10 = Mathf.Clamp(Vector2.Distance(val11, val12) * 0.56f, 4f, 14f);
					float num11 = Mathf.Max(1.4f, num6 * 0.88f);
					for (int i = 0; i < 2; i++)
					{
						bool flag9 = i == 0;
						Color val14 = (flag9 ? val10 : val9);
						float num12 = (flag9 ? (num6 + 2.2f) : num6);
						float num13 = (flag9 ? num8 : num7);
						for (int j = 0; j < F1187.Length; j++)
						{
							F1190[j] = M1481(P_1, P_3, F1187[j]);
						}
						GraphicsDraw.DrawPolylineGl(F1190, F1187.Length, val14, num12, num13, num9);
						for (int k = 0; k < F1188.Length; k++)
						{
							F1190[k] = M1481(P_1, P_3, F1188[k]);
						}
						GraphicsDraw.DrawPolylineGl(F1190, F1188.Length, val14, num12, num13, num9);
						for (int l = 0; l < F1189.Length - 1; l++)
						{
							F1190[l] = M1481(P_1, P_3, F1189[l]);
						}
						Vector2 val15 = F1190[F1189.Length - 2];
						Vector2 val16 = val13 - val15;
						float magnitude = val16.magnitude;
						int num14 = F1189.Length - 1;
						if (magnitude > num10 + 1f)
						{
							F1190[num14++] = val13 - val16 / magnitude * num10;
						}
						if (num14 >= 2)
						{
							GraphicsDraw.DrawPolylineGl(F1190, num14, val14, num12, num13, num9, false, false);
						}
						GraphicsDraw.DrawRingGlow(val13, num10, val14, flag9 ? (num11 + 2f) : num11, 30, num13 + 0.1f);
					}
				}
				if (flag7)
				{
					if (config.EspBoxFill)
					{
						float num15 = Mathf.Round(val3.x) + 1f;
						float num16 = Mathf.Round(val3.y) + 1f;
						float num17 = Mathf.Max(0f, Mathf.Round(val3.width) - 2f);
						float num18 = Mathf.Max(0f, Mathf.Round(val3.height) - 2f);
						if (num17 > 1f && num18 > 1f)
						{
							GraphicsDraw.FillRectGradientGl(num15, num16, num17, num18, new Color(val2.r, val2.g, val2.b, 0.11f * P_4), new Color(0.03f, 0.04f, 0.07f, 0.05f * P_4));
						}
					}
					if ((P_2 == 6 && config.VehicleBox3D) || config.BoxStyle == 4)
					{
						float num19 = 12f;
						float num20 = -9f;
						Rect val17 = new Rect(val3.x + num19, val3.y + num20, val3.width, val3.height);
						Color val18 = new Color(val2.r, val2.g, val2.b, val2.a * 0.55f);
						GraphicsDraw.FillRoundedRect(val17.x, val17.y, val17.width, val17.height, val18);
						GraphicsDraw.FillRoundedRect(val3.x, val3.y, val3.width, val3.height, val2);
						GraphicsDraw.DrawLineGl(new Vector2(val3.xMin, val3.yMin), new Vector2(val17.xMin, val17.yMin), val18, 1f);
						GraphicsDraw.DrawLineGl(new Vector2(val3.xMax, val3.yMin), new Vector2(val17.xMax, val17.yMin), val18, 1f);
						GraphicsDraw.DrawLineGl(new Vector2(val3.xMin, val3.yMax), new Vector2(val17.xMin, val17.yMax), val18, 1f);
						GraphicsDraw.DrawLineGl(new Vector2(val3.xMax, val3.yMax), new Vector2(val17.xMax, val17.yMax), val18, 1f);
					}
					else
					{
						switch (config.BoxStyle)
						{
						case 1:
							GraphicsDraw.DrawCornerBox(val3.x, val3.y, val3.width, val3.height, val2, true);
							break;
						case 2:
							GraphicsDraw.DrawCornerBracketBox(val3.x, val3.y, val3.width, val3.height, val2);
							break;
						case 3:
							GraphicsDraw.DrawGlassPanel(val3.x, val3.y, val3.width, val3.height, val2);
							break;
						case 5:
							GraphicsDraw.DrawRoundedOutline(val3.x, val3.y, val3.width, val3.height, val2);
							break;
						default:
							GraphicsDraw.FillRoundedRect(val3.x, val3.y, val3.width, val3.height, val2);
							break;
						}
					}
				}
				if (flag3 && val3.x >= 10f)
				{
					GraphicsDraw.DrawVerticalSlider(val3.x - ((config.EspStyle == 2) ? 7f : ((config.EspStyle == 3) ? 5f : 6f)), val3.y, val3.height, num, P_4, config.EspStyle == 2);
				}
				if (flag5 && P_3 >= 0)
				{
					GraphicsDraw.DrawDiamondMarker(M1481(P_1, P_3, 1), 3.6f, new Color(0.98f, 0.3f, 0.39f, P_4));
				}
				if (flag6)
				{
					Vector2 val19 = new Vector2(val3.center.x, val3.yMax);
					GraphicsDraw.DrawRectBorder(val4, val19, val2, config.SnaplineStyle);
				}
			}
			finally
			{
				GraphicsDraw.EndGl();
			}
		}
		float x = val3.center.x;
		int espStyle = config.EspStyle;
		if (!string.IsNullOrEmpty(text3))
		{
			float num21 = Mathf.Max(6f, val3.y - espStyle switch
			{
				1 => 15f, 
				3 => 13f, 
				2 => 19f, 
				_ => 17f, 
			});
			GraphicsDraw.DrawBadge(x, num21, text3, new Color(0.97f, 0.98f, 1f, P_4), val2, false, 0.62f, espStyle);
		}
		float num22 = Mathf.Min(P_0.height - 16f, val3.yMax + 3f);
		string text4;
		if (string.IsNullOrEmpty(text))
		{
			text4 = (flag4 ? $"{Mathf.RoundToInt(num * 100f)} HP" : null);
		}
		else
		{
			text4 = text.Trim('[', ']');
		}
		string text5 = ((flag8 && !string.IsNullOrEmpty(text2)) ? text2 : null);
		string text6 = espStyle switch
		{
			3 => " ", 
			2 => " | ", 
			_ => "  ·  ", 
		};
		string text7 = ((!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5)) ? (text4 + text6 + text5) : (text4 ?? text5));
		if (!string.IsNullOrEmpty(text7))
		{
			GraphicsDraw.DrawSmallText(x, num22, text7, new Color(0.82f, 0.87f, 0.95f, P_4));
		}
	}

	private static Vector2 M1481(Rect P_0, int P_1, int P_2)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] array = F1191[Mathf.Clamp(P_1, 0, F1191.Length - 1)];
		Vector2 val = array[Mathf.Clamp(P_2, 0, array.Length - 1)];
		return new Vector2(P_0.x + val.x * P_0.width, P_0.y + val.y * P_0.height);
	}

	private void M1482(Rect P_0, int P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0350);
		float a = GUI.color.a;
		int num = Mathf.Clamp(P_1, 0, 7);
		string text = M1441(num, out var flag, out var _);
		T0130 t = LoadPreviewModel(text, flag);
		GUI.BeginClip(P_0);
		try
		{
			Rect val = new Rect(0f, 0f, P_0.width, P_0.height);
			ClearPreviewBackground(val, null, a);
			if (t == null)
			{
				UiTheme.DrawText(val, "Preview asset missing", UiTheme.F0381, UiTheme.F0339);
				return;
			}
			bool flag2 = (float)((Texture)t.F1245).width > (float)((Texture)t.F1245).height * 1.4f;
			float num2 = (flag2 ? 0.42f : 0.8f);
			Rect val2 = (F1214 = ComputeModelRect(val, t.F1246, t.F1247, num2, F1211, F1212, flag2 ? 0.5f : 0.54f));
			float num3 = val2.x + Mathf.Clamp(config.ChamsPreviewWallSplit, 0.18f, 0.82f) * val2.width;
			if (config.ChamsPreviewSplitWall)
			{
				num3 = Mathf.Clamp(num3, 24f, val.width - 24f);
				GraphicsDraw.FillRect(num3, 0f, val.width - num3, val.height, new Color(0.06f, 0.05f, 0.1f, 0.58f * a));
			}
			Texture2D val3 = RasterizePreview(t, num);
			if ((Object)(object)val3 != (Object)null)
			{
				Color color = GUI.color;
				GUI.color = new Color(1f, 1f, 1f, a);
				GUI.DrawTexture(val2, (Texture)(object)val3, (ScaleMode)0, true);
				GUI.color = color;
			}
			if (config.ChamsPreviewSplitWall)
			{
				GraphicsDraw.FillRect(num3 - 0.5f, 0f, 1.5f, val.height, new Color(1f, 1f, 1f, 0.28f * a));
				Rect val4 = new Rect(num3 - 10f, val.height * 0.5f - 10f, 20f, 20f);
				UiTheme.DrawStyleRect(val4, UiTheme.F0351, 0.92f);
				UiTheme.DrawText(val4, "||", UiTheme.F0384, UiTheme.F0337);
				UiTheme.DrawText(new Rect(10f, val.height - 20f, Mathf.Max(40f, num3 - 16f), 16f), "Visible", UiTheme.F0385, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, 0.85f * a));
				UiTheme.DrawText(new Rect(num3 + 6f, val.height - 20f, Mathf.Max(40f, val.width - num3 - 16f), 16f), "Behind Wall", UiTheme.F0386, new Color(UiTheme.F0339.r, UiTheme.F0339.g, UiTheme.F0339.b, 0.85f * a));
			}
		}
		finally
		{
			GUI.EndClip();
		}
		GraphicsDraw.DrawRectOutline(P_0.x, P_0.y, P_0.width, P_0.height, new Color(1f, 1f, 1f, 0.08f * a));
	}

	private void M1483(Rect P_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if ((int)current.type == 0 && current.button == 0 && UiTheme.F0397 && P_0.Contains(current.mousePosition))
		{
			F1239 = true;
			F1240 = current.mousePosition;
			current.Use();
		}
		else if ((int)current.type == 3 && F1239)
		{
			float num = current.mousePosition.x - F1240.x;
			float num2 = current.mousePosition.y - F1240.y;
			F1240 = current.mousePosition;
			F1236 = Mathf.Repeat(F1236 - num * 0.72f, 360f);
			F1237 = Mathf.Clamp(F1237 + num2 * 0.45f, -32f, 32f);
			current.Use();
		}
		else if ((int)current.type == 1 || !Input.GetMouseButton(0))
		{
			F1239 = false;
		}
		else if ((int)current.type == 6 && UiTheme.F0397 && P_0.Contains(current.mousePosition))
		{
			F1238 = Mathf.Clamp(F1238 + current.delta.y * 0.08f, 1.65f, 3.65f);
			current.Use();
		}
	}

	private void M1484(Rect P_0, bool P_1, int P_2, int P_3 = 0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0350);
		if ((Object)(object)previewRenderTexture != (Object)null)
		{
			Color color = GUI.color;
			GUI.DrawTexture(P_0, (Texture)(object)previewRenderTexture, (ScaleMode)0, false);
			GUI.color = color;
			GUI.BeginClip(P_0);
			try
			{
				float a = GUI.color.a;
				if (P_1)
				{
					M1486(P_0, P_2, a);
				}
				return;
			}
			finally
			{
				GUI.EndClip();
			}
		}
		UiTheme.DrawText(P_0, "Initializing 3D Viewport...", UiTheme.F0381, UiTheme.F0339);
	}

	private bool M1485(Vector3 P_0, Rect P_1, out Vector2 P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		float num = P_0.z + F1238;
		if (num <= 0.15f)
		{
			P_2 = default;
			return false;
		}
		float num2 = 1f / Mathf.Tan((float)Math.PI * 19f / 180f);
		float num3 = P_1.width / Mathf.Max(1f, P_1.height);
		float num4 = P_0.x * num2 / num3 / num;
		float num5 = (P_0.y - 0.92f) * num2 / num;
		P_2 = new Vector2((num4 * 0.5f + 0.5f) * P_1.width, (0.5f - num5 * 0.5f) * P_1.height);
		return true;
	}

	private void M1486(Rect P_0, int P_1, float P_2)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = Quaternion.Euler(0f, F1236, 0f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = false;
		Color val2;
		bool flag2;
		switch (P_1)
		{
		case 0:
			val2 = UiTheme.M0468(config.PlayerColorIdx);
			flag2 = config.PlayerBox;
			flag = config.PlayerSkeleton;
			break;
		case 1:
			val2 = (Color)(config.ZombieUseCustomColor ? UiTheme.M0468(config.ZombieColorIdx) : new Color(1f, 0.84f, 0.22f));
			flag2 = config.ZombieBox;
			flag = config.ZombieSkeleton;
			break;
		case 2:
			val2 = UiTheme.M0468(config.BedColorIdx);
			flag2 = config.BedBox;
			break;
		case 3:
			val2 = UiTheme.M0468(config.FlagColorIdx);
			flag2 = config.FlagBox;
			break;
		case 4:
			val2 = UiTheme.M0468(config.StorageColorIdx);
			flag2 = config.StorageBox;
			break;
		case 5:
			val2 = UiTheme.M0468(config.SentryColorIdx);
			flag2 = config.SentryBox;
			break;
		case 6:
			val2 = (Color)(config.VehicleUseCustomColor ? UiTheme.M0468(config.VehicleColorIdx) : new Color(1f, 0.85f, 0.3f));
			flag2 = config.VehicleBox3D || config.VehicleBox2D;
			break;
		case 7:
			val2 = PlayerInfoEsp.rarityColors[Mathf.Clamp(5, 0, PlayerInfoEsp.rarityColors.Length - 1)];
			flag2 = config.ItemBox;
			break;
		case 11:
			val2 = UiTheme.M0468(config.NpcColorIdx);
			flag2 = config.NpcBox;
			flag = config.NpcSkeleton;
			break;
		case 8:
			val2 = (Color)(config.AnimalUseCustomColor ? UiTheme.M0468(config.AnimalColorIdx) : new Color(0.3f, 0.85f, 1f));
			flag2 = config.AnimalBox;
			break;
		default:
			val2 = new Color(0.24f, 0.88f, 1f);
			flag2 = true;
			flag = P_1 == 10;
			break;
		}
		Color val3 = M1490(val2, realtimeSinceStartup);
		val3.a *= P_2;
		if (!M1485(val * Vector3.zero, P_0, out var val4) || !M1485(val * new Vector3(0f, 1.82f, 0f), P_0, out var val5))
		{
			return;
		}
		float num = Mathf.Max(22f, Mathf.Abs(val4.y - val5.y));
		float num2 = num * 0.42f;
		Rect val6 = new Rect(val4.x - num2 * 0.5f, val5.y, num2, num);
		Rect val7 = new Rect(2f, 2f, Mathf.Max(8f, P_0.width - 4f), Mathf.Max(8f, P_0.height - 4f));
		if (!GraphicsDraw.BeginGlWorld())
		{
			return;
		}
		try
		{
			if (flag && F1231 != null && F1231.Length >= 18)
			{
				float num3 = Mathf.Clamp(config.SkeletonThickness, 1.2f, 4.2f) * 0.85f;
				float num4 = Mathf.Clamp(num3 * 0.56f, 1.1f, 1.75f);
				float num5 = Mathf.Clamp(num4 + 0.9f, 1.8f, 2.65f);
				float num6 = Mathf.Clamp(num3 * 2.8f + 2.2f, 5f, 12f);
				Color val8 = new Color(0.95f, 0.97f, 1f, 0.92f * P_2);
				Color val9 = new Color(0.01f, 0.015f, 0.03f, 0.24f * P_2);
				for (int i = 0; i < 2; i++)
				{
					bool flag3 = i == 0;
					Color val10 = (flag3 ? val9 : val8);
					float num7 = (flag3 ? (num3 + 2f) : num3);
					float num8 = (flag3 ? num5 : num4);
					bool flag4 = true;
					for (int j = 0; j < F1187.Length; j++)
					{
						if (!M1485(val * F1231[F1187[j]], P_0, out F1190[j]))
						{
							flag4 = false;
							break;
						}
					}
					if (flag4)
					{
						GraphicsDraw.DrawPolylineGl(F1190, F1187.Length, val10, num7, num8, num6);
					}
					bool flag5 = true;
					for (int k = 0; k < F1188.Length; k++)
					{
						if (!M1485(val * F1231[F1188[k]], P_0, out F1190[k]))
						{
							flag5 = false;
							break;
						}
					}
					if (flag5)
					{
						GraphicsDraw.DrawPolylineGl(F1190, F1188.Length, val10, num7, num8, num6);
					}
					bool flag6 = true;
					for (int l = 0; l < F1189.Length; l++)
					{
						if (!M1485(val * F1231[F1189[l]], P_0, out F1190[l]))
						{
							flag6 = false;
							break;
						}
					}
					if (flag6)
					{
						GraphicsDraw.DrawPolylineGl(F1190, F1189.Length, val10, num7, num8, num6, false);
					}
				}
			}
			if (!flag2)
			{
				return;
			}
			if ((P_1 == 6 && config.VehicleBox3D) || config.BoxStyle == 4)
			{
				M1487(P_0, val7, val, new Vector3(0f, 0.91f, 0f), new Vector3(0.76f, 1.82f, 0.76f), val3);
				return;
			}
			switch (config.BoxStyle)
			{
			case 1:
				GraphicsDraw.DrawCornerBox(val6.x, val6.y, val6.width, val6.height, val3, true);
				break;
			case 2:
				GraphicsDraw.DrawCornerBracketBox(val6.x, val6.y, val6.width, val6.height, val3);
				break;
			case 3:
				GraphicsDraw.DrawGlassPanel(val6.x, val6.y, val6.width, val6.height, val3);
				break;
			case 5:
				GraphicsDraw.DrawRoundedOutline(val6.x, val6.y, val6.width, val6.height, val3);
				break;
			default:
				GraphicsDraw.FillRoundedRect(val6.x, val6.y, val6.width, val6.height, val3);
				break;
			}
		}
		finally
		{
			GraphicsDraw.EndGl();
		}
	}

	private void M1487(Rect P_0, Rect P_1, Quaternion P_2, Vector3 P_3, Vector3 P_4, Color P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_4 * 0.5f;
		Vector2[] array = new Vector2[8];
		for (int i = 0; i < 8; i++)
		{
			Vector3 val2 = P_3 + new Vector3(((i & 1) == 0) ? (0f - val.x) : val.x, ((i & 2) == 0) ? (0f - val.y) : val.y, ((i & 4) == 0) ? (0f - val.z) : val.z);
			if (!M1485(P_2 * val2, P_0, out array[i]))
			{
				return;
			}
		}
		for (int j = 0; j < 12; j++)
		{
			if (M1488(array[F1192[j, 0]], array[F1192[j, 1]], P_1, out var val3, out var val4))
			{
				GraphicsDraw.DrawLineGl(val3, val4, P_5, 1.35f);
			}
		}
	}

	private static bool M1488(Vector2 P_0, Vector2 P_1, Rect P_2, out Vector2 P_3, out Vector2 P_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		P_3 = P_0;
		P_4 = P_1;
		float num = P_1.x - P_0.x;
		float num2 = P_1.y - P_0.y;
		float num3 = 0f;
		float num4 = 1f;
		if (!M1489(0f - num, P_0.x - P_2.xMin, ref num3, ref num4))
		{
			return false;
		}
		if (!M1489(num, P_2.xMax - P_0.x, ref num3, ref num4))
		{
			return false;
		}
		if (!M1489(0f - num2, P_0.y - P_2.yMin, ref num3, ref num4))
		{
			return false;
		}
		if (!M1489(num2, P_2.yMax - P_0.y, ref num3, ref num4))
		{
			return false;
		}
		P_3 = new Vector2(P_0.x + num3 * num, P_0.y + num3 * num2);
		P_4 = new Vector2(P_0.x + num4 * num, P_0.y + num4 * num2);
		return true;
	}

	private static bool M1489(float P_0, float P_1, ref float P_2, ref float P_3)
	{
		if (Mathf.Abs(P_0) < 1E-06f)
		{
			return P_1 >= 0f;
		}
		float num = P_1 / P_0;
		if (P_0 < 0f)
		{
			if (num > P_3)
			{
				return false;
			}
			if (num > P_2)
			{
				P_2 = num;
			}
		}
		else
		{
			if (num < P_2)
			{
				return false;
			}
			if (num < P_3)
			{
				P_3 = num;
			}
		}
		return true;
	}

	private Color M1490(Color P_0, float P_1)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (config.EspColorMode == 1)
		{
			return new Color(0.95f, 0.45f, 0.35f, 1f);
		}
		if (config.EspColorMode == 2)
		{
			return Color.HSVToRGB(Mathf.Repeat(P_1 * 0.22f, 1f), 0.78f, 1f);
		}
		return P_0;
	}

	private static void RotateUVs(Mesh P_0, Vector2[] P_1, int P_2)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || P_1 == null || P_1.Length == 0)
		{
			return;
		}
		if (P_2 == 0)
		{
			P_0.uv = P_1;
			return;
		}
		float num = (float)(-P_2) * ((float)Math.PI / 180f);
		float num2 = Mathf.Cos(num);
		float num3 = Mathf.Sin(num);
		Vector2[] array = new Vector2[P_1.Length];
		for (int i = 0; i < P_1.Length; i++)
		{
			array[i] = ChamsRenderer.M0639(P_1[i].x, P_1[i].y, num2, num3);
		}
		P_0.uv = array;
	}

	public void Dispose()
	{
		F1218 = null;
		F1223 = null;
		F1219 = -1;
		F1224 = -1;
		if ((Object)(object)F1199 != (Object)null)
		{
			Object.Destroy((Object)(object)F1199);
			F1199 = null;
		}
		foreach (KeyValuePair<string, Texture2D> item in textureCache)
		{
			if ((Object)(object)item.Value != (Object)null)
			{
				Object.Destroy((Object)(object)item.Value);
			}
		}
		textureCache.Clear();
		modelCache.Clear();
		if ((Object)(object)F1217 != (Object)null)
		{
			Object.Destroy((Object)(object)F1217);
			F1217 = null;
		}
		if ((Object)(object)F1220 != (Object)null)
		{
			Object.Destroy((Object)(object)F1220);
			F1220 = null;
		}
		if ((Object)(object)F1222 != (Object)null)
		{
			Object.Destroy((Object)(object)F1222);
			F1222 = null;
		}
		if ((Object)(object)F1225 != (Object)null)
		{
			Object.Destroy((Object)(object)F1225);
			F1225 = null;
		}
		if ((Object)(object)F1227 != (Object)null)
		{
			Object.Destroy((Object)(object)F1227);
			F1227 = null;
		}
		if ((Object)(object)F1228 != (Object)null)
		{
			Object.Destroy((Object)(object)F1228);
			F1228 = null;
		}
		if ((Object)(object)F1229 != (Object)null)
		{
			Object.Destroy((Object)(object)F1229);
			F1229 = null;
		}
		if ((Object)(object)F1230 != (Object)null)
		{
			Object.Destroy((Object)(object)F1230);
			F1230 = null;
		}
		if ((Object)(object)F1232 != (Object)null)
		{
			Object.Destroy((Object)(object)F1232);
			F1232 = null;
		}
		if ((Object)(object)F1233 != (Object)null)
		{
			Object.Destroy((Object)(object)F1233);
			F1233 = null;
		}
		if ((Object)(object)previewRenderTexture != (Object)null)
		{
			previewRenderTexture.Release();
			Object.Destroy((Object)(object)previewRenderTexture);
			previewRenderTexture = null;
		}
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
			commandBuffer = null;
		}
	}

	static ModelShowcase()
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
	}

	[CompilerGenerated]
	private void ResetView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		F1211 = Vector2.zero;
		F1212 = 1f;
	}
}
