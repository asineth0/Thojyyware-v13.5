using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

public static class EmbeddedAssetStore
{
	public struct T0002(string P_0, string P_1)
	{
		public string FileName = P_0;

		public string DisplayName = P_1;
	}

	public static readonly T0002[] LogoEntries = new T0002[20]
	{
		new T0002("01_ArchitecturalBlade.png", "Architectural Blade"),
		new T0002("02_EsportsCrest.png", "Esports Crest"),
		new T0002("03_ValorantShard.png", "Valorant Shard"),
		new T0002("04_RoninBloodMoon.png", "Ronin Blood Moon"),
		new T0002("05_NobleAtom18.png", "Noble Atom 18"),
		new T0002("06_LiquidChromeY2K.png", "Liquid Chrome Y2K"),
		new T0002("07_ImpossiblePenrose.png", "Impossible Penrose"),
		new T0002("08_ImperialGoldCrown.png", "Imperial Crown"),
		new T0002("09_CyberGlitchRGB.png", "Cyber Glitch RGB"),
		new T0002("10_GargantuaEclipse.png", "Gargantua Eclipse"),
		new T0002("11_DeadeyeReticle.png", "Deadeye Reticle"),
		new T0002("12_ShinobiCrimsonCloud.png", "Shinobi Crimson"),
		new T0002("13_SynthwaveOutrun.png", "Synthwave Outrun"),
		new T0002("14_DiamondPrismVVS.png", "Diamond Prism"),
		new T0002("15_ViperBiohazard.png", "Viper Biohazard"),
		new T0002("16_MechaValkyrie.png", "Mecha Valkyrie"),
		new T0002("17_ArcaneElderSigil.png", "Arcane Sigil"),
		new T0002("18_StealthPhantomWing.png", "Phantom Wing"),
		new T0002("19_DamascusKintsugi.png", "Damascus Kintsugi"),
		new T0002("20_ArcadeNeon16Bit.png", "Arcade Neon")
	};

	private static readonly Dictionary<string, string> IconAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "esp", "eye" },
		{ "eye", "eye" },
		{ "chams", "layers" },
		{ "layers", "layers" },
		{ "world", "globe" },
		{ "globe", "globe" },
		{ "sky", "sun" },
		{ "sun", "sun" },
		{ "camera", "camera" },
		{ "weapon", "aim" },
		{ "aim", "aim" },
		{ "silent", "silent" },
		{ "player", "shield" },
		{ "shield", "shield" },
		{ "map", "radar" },
		{ "radar", "radar" },
		{ "teleport", "move" },
		{ "move", "move" },
		{ "entities", "skull" },
		{ "skull", "skull" },
		{ "target", "target" },
		{ "vehicles", "gauge" },
		{ "gauge", "gauge" },
		{ "inventory", "folder" },
		{ "folder", "folder" },
		{ "settings", "sliders" },
		{ "sliders", "sliders" },
		{ "search", "search" },
		{ "warn", "warn" },
		{ "flame", "flame" },
		{ "bolt", "bolt" },
		{ "palette", "palette" },
		{ "crown", "crown" },
		{ "wind", "wind" },
		{ "cloud", "cloud" },
		{ "spark", "spark" },
		{ "tag", "tag" },
		{ "check", "check" },
		{ "scan", "scan" },
		{ "pulse", "pulse" },
		{ "sword", "sword" },
		{ "gem", "gem" },
		{ "user", "user" },
		{ "wall", "wall" },
		{ "info", "info" },
		{ "rewind", "rewind" },
		{ "share", "share" },
		{ "terminal", "terminal" },
		{ "hand", "hand" },
		{ "lockopen", "lockopen" },
		{ "audio", "audio" }
	};

	private static readonly Dictionary<string, Texture2D> iconCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<int, Texture2D> logoCache = new Dictionary<int, Texture2D>();

	private static readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private static int F0006 = -1;

	private static int F0007;

	private static Dictionary<string, string> resourceMap;

	private static List<string> resourceList;

	private static readonly object indexLock = new object();

	private static string F0011;

	private static bool F0012;

	private static string moduleRoot;

	public static int EmbeddedResourceCount
	{
		get
		{
			EnsureResourceIndex();
			if (resourceList == null)
			{
				return 0;
			}
			return resourceList.Count;
		}
	}

	public static string ModuleRoot
	{
		get
		{
			if (!string.IsNullOrEmpty(moduleRoot))
			{
				return moduleRoot;
			}
			try
			{
				string assetsRoot = AssetsRoot;
				if (!string.IsNullOrEmpty(assetsRoot))
				{
					moduleRoot = Path.GetDirectoryName(assetsRoot);
					if (!string.IsNullOrEmpty(moduleRoot))
					{
						return moduleRoot;
					}
				}
				string location = Assembly.GetExecutingAssembly().Location;
				string text = ((!string.IsNullOrEmpty(location)) ? Path.GetDirectoryName(location) : null);
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					moduleRoot = text;
					return moduleRoot;
				}
				string path = Path.Combine(Application.persistentDataPath, "thojyy_cc");
				if (Directory.Exists(path))
				{
					moduleRoot = path;
					return moduleRoot;
				}
				string path2 = Path.Combine(Directory.GetCurrentDirectory(), "Modules", "thojyy.cc");
				if (Directory.Exists(path2))
				{
					moduleRoot = path2;
					return moduleRoot;
				}
				if (Directory.Exists("C:\\Program Files (x86)\\Steam\\steamapps\\common\\Unturned\\Modules\\thojyy.cc"))
				{
					moduleRoot = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\Unturned\\Modules\\thojyy.cc";
					return moduleRoot;
				}
				moduleRoot = path;
			}
			catch
			{
				moduleRoot = Application.persistentDataPath;
			}
			return moduleRoot;
		}
	}

	public static string CustomSkinsRoot => Path.Combine(ModuleRoot, "CustomSkins");

	public static string PanoramasRoot => Path.Combine(ModuleRoot, "Panoramas");

	public static string AnnouncerSoundsRoot => Path.Combine(ModuleRoot, "Sounds", "Announcer");

	public static string ScreenshotsRoot => Path.Combine(ModuleRoot, "Screenshots");

	public static string AssetsRoot => null;

	public static int IconCount
	{
		get
		{
			int count = FindResources("ArgonAssets/Icons/", ".png").Count;
			try
			{
				string assetsRoot = AssetsRoot;
				if (!string.IsNullOrEmpty(assetsRoot))
				{
					string path = Path.Combine(assetsRoot, "Icons");
					if (Directory.Exists(path))
					{
						return Math.Max(count, Directory.GetFiles(path, "*.png").Length);
					}
				}
			}
			catch
			{
			}
			return count;
		}
	}

	private static void EnsureResourceIndex()
	{
		if (resourceMap != null)
		{
			return;
		}
		lock (indexLock)
		{
			if (resourceMap != null)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string>(320);
			try
			{
				string[] manifestResourceNames = Assembly.GetExecutingAssembly().GetManifestResourceNames();
				foreach (string text in manifestResourceNames)
				{
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					string text2 = text.Replace('\\', '/');
					if (text2.StartsWith("res/", StringComparison.OrdinalIgnoreCase))
					{
						string text3 = text2.Substring(4);
						if (!dictionary.ContainsKey(text3))
						{
							dictionary[text3] = text;
							list.Add(text3);
						}
					}
				}
				list.Sort(StringComparer.OrdinalIgnoreCase);
			}
			catch
			{
			}
			resourceList = list;
			resourceMap = dictionary;
		}
	}

	public static bool HasResource(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		EnsureResourceIndex();
		string key = P_0.Replace('\\', '/').TrimStart('/');
		return resourceMap.ContainsKey(key);
	}

	public static bool TryReadResource(string P_0, out byte[] P_1)
	{
		P_1 = null;
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		EnsureResourceIndex();
		string key = P_0.Replace('\\', '/').TrimStart('/');
		if (!resourceMap.TryGetValue(key, out var value))
		{
			return false;
		}
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(value);
			if (stream == null || stream.Length <= 0L)
			{
				return false;
			}
			P_1 = new byte[stream.Length];
			int i;
			int num;
			for (i = 0; i < P_1.Length; i += num)
			{
				num = stream.Read(P_1, i, P_1.Length - i);
				if (num <= 0)
				{
					break;
				}
			}
			if (i != P_1.Length)
			{
				Array.Resize(ref P_1, i);
			}
			P_1 = NativeSecurity.DecryptAsset(P_1, value);
			return P_1 != null && P_1.Length != 0;
		}
		catch
		{
			P_1 = null;
			return false;
		}
	}

	public static IReadOnlyList<string> FindResources(string P_0, string P_1 = null)
	{
		EnsureResourceIndex();
		string value = (P_0 ?? "").Replace('\\', '/').TrimStart('/');
		List<string> list = new List<string>();
		for (int i = 0; i < resourceList.Count; i++)
		{
			string text = resourceList[i];
			if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(P_1) || text.EndsWith(P_1, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static Texture2D LoadIcon(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		string text = (IconAliases.TryGetValue(P_0, out var value) ? value : P_0);
		if (iconCache.TryGetValue(text, out var value2))
		{
			return value2;
		}
		Texture2D val = null;
		string assetsRoot = AssetsRoot;
		if (!string.IsNullOrEmpty(assetsRoot))
		{
			val = LoadTextureFromFile(Path.Combine(assetsRoot, "Icons", text + ".png"), (FilterMode)1, (TextureWrapMode)1);
		}
		if ((Object)(object)val == (Object)null && TryReadResource("ArgonAssets/Icons/" + text + ".png", out var array))
		{
			val = DecodeTexture(array, (FilterMode)1, (TextureWrapMode)1);
		}
		iconCache[text] = val;
		return val;
	}

	public static Texture2D LoadLogo(int P_0)
	{
		if (LogoEntries.Length == 0)
		{
			return null;
		}
		int num = Mathf.Clamp(P_0, 0, LogoEntries.Length - 1);
		if (logoCache.TryGetValue(num, out var value))
		{
			return value;
		}
		Texture2D val = null;
		string assetsRoot = AssetsRoot;
		if (!string.IsNullOrEmpty(assetsRoot))
		{
			val = LoadTextureFromFile(Path.Combine(assetsRoot, "Logos", LogoEntries[num].FileName), (FilterMode)1, (TextureWrapMode)1, true);
		}
		if ((Object)(object)val == (Object)null && TryReadResource("ArgonAssets/Logos/" + LogoEntries[num].FileName, out var array))
		{
			val = DecodeTexture(array, (FilterMode)1, (TextureWrapMode)1, true);
		}
		logoCache[num] = val;
		return val;
	}

	public static Texture2D LoadChamTexture(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		string key = "cham_" + P_0;
		if (textureCache.TryGetValue(key, out var value))
		{
			return value;
		}
		Texture2D val = null;
		if (!AllowTextureLoad())
		{
			return null;
		}
		if (P_0.StartsWith("Custom:", StringComparison.OrdinalIgnoreCase))
		{
			string text = P_0.Substring(7);
			string customSkinsRoot = CustomSkinsRoot;
			if (Directory.Exists(customSkinsRoot))
			{
				string[] array = new string[3]
				{
					Path.Combine(customSkinsRoot, text + ".png"),
					Path.Combine(customSkinsRoot, text + ".jpg"),
					Path.Combine(customSkinsRoot, text + ".jpeg")
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (File.Exists(array[i]))
					{
						val = LoadTextureFromFile(array[i], (FilterMode)1, (TextureWrapMode)0);
						break;
					}
				}
			}
		}
		else
		{
			string assetsRoot = AssetsRoot;
			if (!string.IsNullOrEmpty(assetsRoot))
			{
				val = LoadTextureFromFile(Path.Combine(assetsRoot, "Chams", P_0 + ".png"), (FilterMode)1, (TextureWrapMode)0);
			}
			if ((Object)(object)val == (Object)null && TryReadResource("ArgonAssets/Chams/" + P_0 + ".png", out var array2))
			{
				val = DecodeTexture(array2, (FilterMode)1, (TextureWrapMode)0);
			}
		}
		val = MakeThumbnail(val, 96, (TextureWrapMode)0);
		textureCache[key] = val;
		return val;
	}

	private static bool AllowTextureLoad()
	{
		if (Event.current == null)
		{
			return true;
		}
		int frameCount = Time.frameCount;
		if (frameCount != F0006)
		{
			F0006 = frameCount;
			F0007 = 0;
		}
		if (F0007 >= 2)
		{
			return false;
		}
		F0007++;
		return true;
	}

	private static Texture2D MakeThumbnail(Texture2D P_0, int P_1, TextureWrapMode P_2)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		if (((Texture)P_0).width <= P_1 && ((Texture)P_0).height <= P_1)
		{
			return P_0;
		}
		int num = P_1;
		int num2 = P_1;
		if (((Texture)P_0).width > ((Texture)P_0).height && ((Texture)P_0).width > 0)
		{
			num2 = Mathf.Max(16, Mathf.RoundToInt((float)P_1 * ((float)((Texture)P_0).height / (float)((Texture)P_0).width)));
		}
		else if (((Texture)P_0).height > ((Texture)P_0).width && ((Texture)P_0).height > 0)
		{
			num = Mathf.Max(16, Mathf.RoundToInt((float)P_1 * ((float)((Texture)P_0).width / (float)((Texture)P_0).height)));
		}
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, (RenderTextureFormat)0);
		RenderTexture active = RenderTexture.active;
		try
		{
			((Texture)temporary).filterMode = (FilterMode)1;
			Graphics.Blit((Texture)(object)P_0, temporary);
			RenderTexture.active = temporary;
			Texture2D val = new Texture2D(num, num2, (TextureFormat)4, false)
			{
				name = ((Object)P_0).name + "_thumb",
				filterMode = (FilterMode)1,
				wrapMode = P_2,
				hideFlags = (HideFlags)61
			};
			val.ReadPixels(new Rect(0f, 0f, (float)num, (float)num2), 0, 0, false);
			val.Apply(false, true);
			Object.Destroy((Object)(object)P_0);
			return val;
		}
		catch
		{
			return P_0;
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private static Texture2D BuildProceduralSkyThumb(string P_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		string text = P_0 ?? "";
		Color val;
		Color val2;
		Color val3;
		if (text.IndexOf("Aurora", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			val = new Color(0.04f, 0.1f, 0.22f);
			val2 = new Color(0.1f, 0.78f, 0.58f);
			val3 = new Color(0.16f, 0.24f, 0.42f);
		}
		else if (text.IndexOf("Sunset", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			val = new Color(0.16f, 0.08f, 0.32f);
			val2 = new Color(0.95f, 0.42f, 0.24f);
			val3 = new Color(0.98f, 0.72f, 0.34f);
		}
		else if (text.IndexOf("Cyber", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			val = new Color(0.05f, 0.04f, 0.18f);
			val2 = new Color(0.56f, 0.16f, 0.88f);
			val3 = new Color(0.1f, 0.86f, 0.96f);
		}
		else if (text.IndexOf("Crimson", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			val = new Color(0.08f, 0.02f, 0.05f);
			val2 = new Color(0.72f, 0.08f, 0.18f);
			val3 = new Color(0.96f, 0.32f, 0.22f);
		}
		else if (text.IndexOf("Sakura", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			val = new Color(0.14f, 0.1f, 0.28f);
			val2 = new Color(0.88f, 0.46f, 0.7f);
			val3 = new Color(0.98f, 0.8f, 0.88f);
		}
		else
		{
			val = new Color(0.02f, 0.03f, 0.1f);
			val2 = new Color(0.18f, 0.12f, 0.42f);
			val3 = new Color(0.32f, 0.48f, 0.86f);
		}
		Color32[] array = new Color32[2304];
		for (int i = 0; i < 48; i++)
		{
			float num = (float)i / 47f;
			Color32 val4 = Color32.op_Implicit((num < 0.5f) ? Color.Lerp(val3, val2, num * 2f) : Color.Lerp(val2, val, (num - 0.5f) * 2f));
			for (int j = 0; j < 48; j++)
			{
				array[i * 48 + j] = val4;
			}
		}
		Texture2D val5 = new Texture2D(48, 48, (TextureFormat)4, false)
		{
			name = "__thojyy_proc_sky_thumb",
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1,
			hideFlags = (HideFlags)61
		};
		val5.SetPixels32(array);
		val5.Apply(false, true);
		return val5;
	}

	public static void ClearChamCache()
	{
		foreach (Texture2D value in textureCache.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		textureCache.Clear();
		F0006 = -1;
		F0007 = 0;
	}

	public static Texture2D M0012(string P_0)
	{
		return M0013(P_0);
	}

	public static Texture2D M0013(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		string key = "sky_" + P_0;
		if (textureCache.TryGetValue(key, out var value))
		{
			return value;
		}
		if (P_0.StartsWith("Procedural", StringComparison.OrdinalIgnoreCase))
		{
			Texture2D val = BuildProceduralSkyThumb(P_0);
			textureCache[key] = val;
			return val;
		}
		if (!AllowTextureLoad())
		{
			return null;
		}
		Texture2D val2 = null;
		string assetsRoot = AssetsRoot;
		if (!string.IsNullOrEmpty(assetsRoot))
		{
			string text = Path.Combine(assetsRoot, "Skyboxes", P_0);
			if (Directory.Exists(text))
			{
				string[] array = new string[2]
				{
					Path.Combine(text, P_0 + "_ft.png"),
					Path.Combine(text, "ft.png")
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (File.Exists(array[i]))
					{
						val2 = LoadTextureFromFile(array[i], (FilterMode)1, (TextureWrapMode)1);
						break;
					}
				}
				if ((Object)(object)val2 == (Object)null)
				{
					string[] files = Directory.GetFiles(text, "*.png");
					Array.Sort(files, StringComparer.OrdinalIgnoreCase);
					if (files.Length != 0)
					{
						val2 = LoadTextureFromFile(files[0], (FilterMode)1, (TextureWrapMode)1);
					}
				}
			}
			if ((Object)(object)val2 == (Object)null)
			{
				string text2 = Path.Combine(assetsRoot, "Skyboxes", P_0 + "_ft.png");
				if (File.Exists(text2))
				{
					val2 = LoadTextureFromFile(text2, (FilterMode)1, (TextureWrapMode)1);
				}
			}
		}
		if ((Object)(object)val2 == (Object)null)
		{
			string text3 = P_0.Replace('\\', '/').Trim('/');
			string text4 = (text3.Contains("/") ? text3.Substring(text3.LastIndexOf('/') + 1) : text3);
			string[] array2 = new string[3]
			{
				"ArgonAssets/Skyboxes/" + text3 + "/" + text4 + "_ft.png",
				"ArgonAssets/Skyboxes/" + text3 + "/ft.png",
				"ArgonAssets/Skyboxes/" + text3 + "_ft.png"
			};
			for (int j = 0; j < array2.Length; j++)
			{
				if (TryReadResource(array2[j], out var array3))
				{
					val2 = DecodeTexture(array3, (FilterMode)1, (TextureWrapMode)1);
					break;
				}
			}
			if ((Object)(object)val2 == (Object)null)
			{
				IReadOnlyList<string> readOnlyList = FindResources("ArgonAssets/Skyboxes/" + text3 + "/", ".png");
				if (readOnlyList.Count > 0 && TryReadResource(readOnlyList[0], out var array4))
				{
					val2 = DecodeTexture(array4, (FilterMode)1, (TextureWrapMode)1);
				}
			}
		}
		val2 = MakeThumbnail(val2, 96, (TextureWrapMode)1);
		textureCache[key] = val2;
		return val2;
	}

	public static Texture2D LoadTextureFromFile(string P_0, FilterMode P_1, TextureWrapMode P_2, bool P_3 = false, bool P_4 = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(P_0) || !File.Exists(P_0))
			{
				return null;
			}
			return DecodeTexture(File.ReadAllBytes(P_0), P_1, P_2, P_3, P_4);
		}
		catch
		{
			return null;
		}
	}

	public static Texture2D DecodeTexture(byte[] P_0, FilterMode P_1, TextureWrapMode P_2, bool P_3 = false, bool P_4 = false, string P_5 = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (P_0 == null || P_0.Length < 16)
			{
				return null;
			}
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, P_3);
			if (!ImageConversion.LoadImage(val, P_0, !P_4))
			{
				Object.Destroy((Object)(object)val);
				return null;
			}
			if (!string.IsNullOrEmpty(P_5))
			{
				((Object)val).name = P_5;
			}
			((Texture)val).filterMode = P_1;
			((Texture)val).wrapMode = P_2;
			((Object)val).hideFlags = (HideFlags)61;
			return val;
		}
		catch
		{
			return null;
		}
		finally
		{
			NativeSecurity.ZeroMemory(P_0);
		}
	}

	public static void ClearAllCaches()
	{
		foreach (Texture2D value in iconCache.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		iconCache.Clear();
		foreach (Texture2D value2 in logoCache.Values)
		{
			if ((Object)(object)value2 != (Object)null)
			{
				Object.Destroy((Object)(object)value2);
			}
		}
		logoCache.Clear();
		foreach (Texture2D value3 in textureCache.Values)
		{
			if ((Object)(object)value3 != (Object)null)
			{
				Object.Destroy((Object)(object)value3);
			}
		}
		textureCache.Clear();
		F0006 = -1;
		F0007 = 0;
		F0012 = false;
		F0011 = null;
		moduleRoot = null;
	}
}
