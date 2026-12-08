using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public class ChamsRenderer
{
	public struct T0079
	{
		public string Key;

		public string DisplayName;
	}

	private readonly struct T0080(int P_0, int P_1, int P_2) : IEquatable<T0080>
	{
		public readonly int X = P_0;

		public readonly int Y = P_1;

		public readonly int Z = P_2;

		public bool Equals(T0080 P_0)
		{
			if (X == P_0.X && Y == P_0.Y)
			{
				return Z == P_0.Z;
			}
			return false;
		}

		public override bool Equals(object P_0)
		{
			if (P_0 is T0080 t)
			{
				return Equals(t);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (X * 73856093) ^ (Y * 19349663) ^ (Z * 83492791);
		}
	}

	private readonly struct T0081(int P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5, int P_6 = 0) : IEquatable<T0081>
	{
		public readonly int MeshId = P_0;

		public readonly int RelHash = P_1;

		public readonly int Channel = P_2;

		public readonly int AngleDeg = P_3;

		public readonly bool ForceWeaponPlanar = P_4;

		public readonly bool GenerateUvs = P_5;

		public readonly int KindFlags = P_6;

		public bool Equals(T0081 P_0)
		{
			if (MeshId == P_0.MeshId && RelHash == P_0.RelHash && Channel == P_0.Channel && AngleDeg == P_0.AngleDeg && ForceWeaponPlanar == P_0.ForceWeaponPlanar && GenerateUvs == P_0.GenerateUvs)
			{
				return KindFlags == P_0.KindFlags;
			}
			return false;
		}

		public override bool Equals(object P_0)
		{
			if (P_0 is T0081 t)
			{
				return Equals(t);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (((MeshId * 397) ^ RelHash) * 397) ^ (Channel | (AngleDeg << 4) | (ForceWeaponPlanar ? 16384 : 0) | (GenerateUvs ? 32768 : 0) | (KindFlags << 16));
		}
	}

	private sealed class T0082
	{
		public Renderer F0682;

		public Material[] F0683;

		public ShadowCastingMode F0684;

		public Mesh F0685;

		public Mesh F0686;

		public bool F0687;

		public bool F0688;

		public int F0689;

		public int F0690;

		public bool F0691;

		public bool F0692;

		public bool F0693;

		public int F0694;

		public Transform F0695;

		public Zombie F0696;

		public Animal F0697;

		public InteractableVehicle F0698;

		public Player F0699;

		public bool F0700;

		public bool F0701;

		public bool F0702;

		public bool F0703;

		public int F0704 = -1;

		public GameObject F0705;

		public Renderer F0706;

		public MeshFilter F0707;

		public Material[] F0708;

		public Material F0709;

		public GameObject F0710;

		public Renderer F0711;

		public MeshFilter F0712;

		public Material[] F0713;

		public Material F0714;

		public GameObject F0715;

		public Renderer F0716;

		public MeshFilter F0717;

		public Material[] F0718;

		public Material F0719;

		public MeshFilter F0720;

		public Material[] F0721;

		public Material F0722;

		public bool F0723;

		public float F0724;

		public Attachments F0725;

		public Attachments F0726;

		public bool F0727;

		public bool F0728;
	}

	private sealed class T0083
	{
		public Material F0729;

		public Material F0730;

		public Material F0731;

		public Material F0732;

		public Material F0733;

		public Texture2D F0734;

		public Texture2D F0735;

		public string F0736;

		public string F0737;

		public bool F0738;

		public int F0739 = -1;

		public int F0740 = -1;

		public int F0741 = -1;

		public int F0742 = -1;

		public int F0743 = -1;

		public float F0744 = -1f;

		public float F0745 = -1f;

		public float F0746 = -1f;

		public float F0747 = -1f;

		public float F0748 = -1f;

		public float F0749 = -999f;

		public float F0750 = -1f;

		public string F0751;

		public string F0752;

		public bool F0753;

		public bool F0754;

		public bool F0755;

		public bool F0756;

		public bool F0757;

		public bool F0758;

		public bool F0759;

		public bool F0760;

		public bool F0761;

		public bool F0762;

		public bool F0763;

		public bool F0764;

		public bool F0765;

		public bool F0766;

		public Texture2D F0767;

		public void M0742()
		{
			F0738 = false;
			F0756 = false;
			F0757 = false;
			F0758 = false;
			F0759 = false;
			F0760 = false;
			F0762 = false;
			F0767 = null;
		}
	}

	public static readonly string[] F0590 = new string[8] { "Zombies", "Hands & Arms", "Held Gun", "Character (3P)", "Animals", "Vehicles", "Ground Loot", "Players & NPCs" };

	public static readonly string[] F0591 = new string[30]
	{
		"XQZ Shaded", "Liquid Metal", "Satin Matte", "Crystal Glass", "Neon Rim", "Prismatic Chroma", "Argon Skin", "Argon + XQZ", "Phantom Ghost", "Argon + FX",
		"Thermal FLIR", "Cyber Hologram", "Lava Cracks", "Matrix Rain", "Pearlescent", "Cyber Glitch", "Frosted Ice", "Galaxy Nebula", "Cel-Toon Ink", "Gold Damascus",
		"Dark Matter", "Carbon Forged", "Void Singularity", "Blood Moon", "Emerald Jade", "Cyber Hex", "Bismuth Crystal", "Storm Lightning", "Sakura Drift", "Solar Flare"
	};

	private static readonly string[] F0592 = new string[14]
	{
		"Face", "Decal", "Blood", "Wound", "Shadow", "Nav", "Clip", "Collider", "Trigger", "Laser",
		"Muzzle", "Flash", "Smoke", "Eject"
	};

	private readonly CheatConfig F0593;

	private readonly Dictionary<int, T0082> F0594 = new Dictionary<int, T0082>(512);

	private readonly Dictionary<string, Texture2D> F0595 = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> F0596 = new List<string>(96);

	private readonly List<T0079> F0597 = new List<T0079>(96);

	private readonly List<string> F0598 = new List<string>(16);

	private readonly T0083[] F0599 = new T0083[8];

	private readonly T0083[] F0600 = new T0083[4];

	private readonly Dictionary<T0081, Mesh> F0601 = new Dictionary<T0081, Mesh>(128);

	private readonly Dictionary<long, Mesh> F0602 = new Dictionary<long, Mesh>(128);

	private readonly HashSet<int> F0603 = new HashSet<int>(64);

	private readonly List<T0081> F0604 = new List<T0081>(64);

	private int F0605 = -1;

	private Texture2D F0606;

	private Texture2D F0607;

	private Texture2D F0608;

	private Texture2D F0609;

	private Texture2D F0610;

	private Texture2D F0611;

	private Texture2D F0612;

	private Texture2D F0613;

	private Texture2D F0614;

	private Texture2D F0615;

	private Texture2D F0616;

	private Texture2D F0617;

	private Texture2D F0618;

	private Texture2D F0619;

	private Texture2D F0620;

	private Texture2D F0621;

	private Texture2D F0622;

	private Texture2D F0623;

	private Texture2D F0624;

	private Texture2D F0625;

	private GameObject F0626;

	private ReflectionProbe F0627;

	private Cubemap F0628;

	private float F0629;

	private int F0630 = -1;

	private DateTime F0631 = DateTime.MinValue;

	private int F0632 = -100;

	private float F0633;

	private ushort F0634 = ushort.MaxValue;

	private int F0635 = -1;

	private int F0636 = int.MinValue;

	private int F0637 = -1;

	private readonly List<T0082> F0638 = new List<T0082>(48);

	[CompilerGenerated]
	private int F0639;

	private bool F0640;

	private string F0641;

	private bool F0642;

	private Shader F0643;

	private Shader F0644;

	private Shader F0645;

	private Shader F0646;

	private Shader F0647;

	private Shader F0648;

	private FieldInfo F0649;

	private FieldInfo F0650;

	private FieldInfo F0651;

	private FieldInfo F0652;

	private FieldInfo F0653;

	private FieldInfo F0654;

	private FieldInfo F0655;

	private FieldInfo F0656;

	private bool F0657;

	private float F0658;

	private float F0659;

	private float F0660;

	private float F0661;

	private float F0662;

	private float F0663;

	private int F0664;

	private int F0665 = 1;

	private readonly Dictionary<int, int> F0666 = new Dictionary<int, int>(512);

	private InteractableObjectNPC[] F0667 = Array.Empty<InteractableObjectNPC>();

	private readonly Collider[] F0668 = new Collider[64];

	private readonly HashSet<Transform> F0669 = new HashSet<Transform>();

	private readonly List<Renderer> F0670 = new List<Renderer>(32);

	private readonly List<Renderer> F0671 = new List<Renderer>(32);

	private readonly List<Renderer> F0672 = new List<Renderer>(16);

	private readonly List<Material> F0673 = new List<Material>(8);

	private readonly List<int> F0674 = new List<int>(64);

	public string F0675 = "";

	public int F0676;

	public string F0677 = "";

	public readonly List<T0079> F0678 = new List<T0079>(96);

	[CompilerGenerated]
	private string F0679 = "";

	[CompilerGenerated]
	private string F0680 = "";

	public static readonly string[] F0681 = new string[5] { "Right", "Up", "Left", "Down", "Custom" };

	public int CustomSkinCount
	{
		[CompilerGenerated]
		get
		{
			return F0639;
		}
		[CompilerGenerated]
		private set
		{
			F0639 = f;
		}
	}

	public IReadOnlyList<string> FxOverlayNames => F0598;

	public string ShaderDiagnostics
	{
		[CompilerGenerated]
		get
		{
			return F0679;
		}
		[CompilerGenerated]
		private set
		{
			F0679 = f;
		}
	}

	public int NonReadableMeshCount => F0603.Count;

	public string LastNonReadableMeshName
	{
		[CompilerGenerated]
		get
		{
			return F0680;
		}
		[CompilerGenerated]
		private set
		{
			F0680 = f;
		}
	}

	public string MeshDiagnostics
	{
		get
		{
			if (F0603.Count <= 0)
			{
				return $"UV Meshes: {F0601.Count} | Read/Write Off: 0";
			}
			return $"UV Meshes: {F0601.Count} | Read/Write Off: {F0603.Count} ({LastNonReadableMeshName})";
		}
	}

	private static int M0635(PlayerEquipment P_0)
	{
		if ((Object)(object)P_0 == (Object)null || P_0.asset == null || P_0.state == null || P_0.state.Length < 8)
		{
			return 0;
		}
		int num = 17;
		for (int i = 0; i < 8; i++)
		{
			num = num * 31 + P_0.state[i];
		}
		return num;
	}

	public ChamsRenderer(CheatConfig P_0)
	{
		F0593 = P_0;
		for (int i = 0; i < F0599.Length; i++)
		{
			F0599[i] = new T0083();
		}
		for (int j = 0; j < F0600.Length; j++)
		{
			F0600[j] = new T0083();
		}
	}

	public static string M0636()
	{
		return null;
	}

	public static int M0637(float P_0)
	{
		if (float.IsNaN(P_0) || float.IsInfinity(P_0))
		{
			return 0;
		}
		int num = Mathf.RoundToInt(Mathf.Repeat(P_0, 360f)) % 360;
		if (num >= 0)
		{
			return num;
		}
		return num + 360;
	}

	public static int M0638(float P_0)
	{
		int num = M0637(P_0);
		if (num <= 1 || num >= 359)
		{
			return 0;
		}
		if (Mathf.Abs(num - 90) <= 1)
		{
			return 1;
		}
		if (Mathf.Abs(num - 180) <= 1)
		{
			return 2;
		}
		if (Mathf.Abs(num - 270) <= 1)
		{
			return 3;
		}
		return 4;
	}

	public static Vector2 M0639(float P_0, float P_1, float P_2, float P_3)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		float num = P_0 - 0.5f;
		float num2 = P_1 - 0.5f;
		return new Vector2(num * P_2 - num2 * P_3 + 0.5f, num * P_3 + num2 * P_2 + 0.5f);
	}

	public static Vector2 M0640(float P_0, float P_1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(Mathf.Repeat((0f - P_1) * P_0, 1f), 0f);
	}

	public static bool M0641(int P_0)
	{
		if (P_0 != 0 && P_0 != 3 && P_0 != 7 && P_0 != 8 && P_0 != 10 && P_0 != 22)
		{
			return P_0 == 23;
		}
		return true;
	}

	public static bool M0642(int P_0)
	{
		return P_0 == 9;
	}

	public static bool M0643(int P_0)
	{
		if (P_0 != 6 && P_0 != 7)
		{
			return P_0 == 9;
		}
		return true;
	}

	public static bool M0644(int P_0)
	{
		if (P_0 != 4 && P_0 != 11 && P_0 != 18 && P_0 != 20 && P_0 != 22 && P_0 != 25 && P_0 != 27)
		{
			return P_0 == 29;
		}
		return true;
	}

	public static bool M0645(int P_0)
	{
		if (!M0643(P_0) && P_0 != 1 && P_0 != 5 && P_0 != 10 && P_0 != 11 && P_0 != 12 && P_0 != 13 && P_0 != 14 && P_0 != 15 && P_0 != 16 && P_0 != 17 && P_0 != 19 && P_0 != 20 && P_0 != 21)
		{
			if (P_0 >= 22)
			{
				return P_0 <= 29;
			}
			return false;
		}
		return true;
	}

	public static bool M0646(int P_0)
	{
		return false;
	}

	public static string FormatSkinName(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "Skin";
		}
		if (P_0.StartsWith("FX_", StringComparison.OrdinalIgnoreCase))
		{
			P_0 = P_0.Substring(3);
		}
		StringBuilder stringBuilder = new StringBuilder(P_0.Length + 6);
		for (int i = 0; i < P_0.Length; i++)
		{
			char c = P_0[i];
			if (c == '_' || c == '-')
			{
				if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != ' ')
				{
					stringBuilder.Append(' ');
				}
				continue;
			}
			if (i > 0 && char.IsUpper(c) && char.IsLower(P_0[i - 1]) && stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] != ' ')
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	public void ScanSkinLibrary()
	{
		if (F0640)
		{
			return;
		}
		F0640 = true;
		F0596.Clear();
		F0597.Clear();
		F0598.Clear();
		F0598.Add("None");
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = M0636();
		if (!string.IsNullOrEmpty(text))
		{
			string path = Path.Combine(text, "Chams");
			if (Directory.Exists(path))
			{
				try
				{
					string[] files = Directory.GetFiles(path, "*.png");
					Array.Sort(files, StringComparer.OrdinalIgnoreCase);
					string[] array = files;
					for (int i = 0; i < array.Length; i++)
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(array[i]);
						if (!string.IsNullOrEmpty(fileNameWithoutExtension) && fileNameWithoutExtension.IndexOf("Showcase", StringComparison.OrdinalIgnoreCase) < 0 && hashSet.Add(fileNameWithoutExtension))
						{
							if (fileNameWithoutExtension.StartsWith("FX_", StringComparison.OrdinalIgnoreCase))
							{
								F0598.Add(fileNameWithoutExtension);
								continue;
							}
							F0596.Add(fileNameWithoutExtension);
							F0597.Add(new T0079
							{
								Key = fileNameWithoutExtension,
								DisplayName = FormatSkinName(fileNameWithoutExtension)
							});
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning((object)("[thojyy.cc] Failed to scan ArgonAssets/Chams: " + ex.Message));
				}
			}
		}
		IReadOnlyList<string> readOnlyList = EmbeddedAssetStore.FindResources("ArgonAssets/Chams/", ".png");
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(readOnlyList[j]);
			if (!string.IsNullOrEmpty(fileNameWithoutExtension2) && fileNameWithoutExtension2.IndexOf("Showcase", StringComparison.OrdinalIgnoreCase) < 0 && hashSet.Add(fileNameWithoutExtension2))
			{
				if (fileNameWithoutExtension2.StartsWith("FX_", StringComparison.OrdinalIgnoreCase))
				{
					F0598.Add(fileNameWithoutExtension2);
					continue;
				}
				F0596.Add(fileNameWithoutExtension2);
				F0597.Add(new T0079
				{
					Key = fileNameWithoutExtension2,
					DisplayName = FormatSkinName(fileNameWithoutExtension2)
				});
			}
		}
		CustomSkinCount = 0;
		try
		{
			string customSkinsRoot = EmbeddedAssetStore.CustomSkinsRoot;
			if (Directory.Exists(customSkinsRoot))
			{
				string[] files2 = Directory.GetFiles(customSkinsRoot);
				Array.Sort(files2, StringComparer.OrdinalIgnoreCase);
				int num = 0;
				DateTime dateTime = DateTime.MinValue;
				for (int k = 0; k < files2.Length; k++)
				{
					string extension = Path.GetExtension(files2[k]);
					if (string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
					{
						num++;
						DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(files2[k]);
						if (lastWriteTimeUtc > dateTime)
						{
							dateTime = lastWriteTimeUtc;
						}
						string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(files2[k]);
						if (!string.IsNullOrEmpty(fileNameWithoutExtension3))
						{
							string text2 = "Custom:" + fileNameWithoutExtension3;
							F0596.Add(text2);
							F0597.Add(new T0079
							{
								Key = text2,
								DisplayName = "[Custom] " + FormatSkinName(fileNameWithoutExtension3)
							});
							CustomSkinCount++;
						}
					}
				}
				F0630 = num;
				F0631 = dateTime;
			}
		}
		catch
		{
		}
		if (F0596.Count == 0)
		{
			F0596.Add("DopplerWave");
			F0597.Add(new T0079
			{
				Key = "DopplerWave",
				DisplayName = "Doppler Wave"
			});
		}
		F0641 = null;
		M0651();
	}

	public void ReloadCustomSkins()
	{
		try
		{
			string customSkinsRoot = EmbeddedAssetStore.CustomSkinsRoot;
			if (!Directory.Exists(customSkinsRoot))
			{
				Directory.CreateDirectory(customSkinsRoot);
			}
		}
		catch
		{
		}
		List<string> list = new List<string>();
		foreach (string key in F0595.Keys)
		{
			if (key.StartsWith("Custom:", StringComparison.OrdinalIgnoreCase))
			{
				if ((Object)(object)F0595[key] != (Object)null)
				{
					Object.Destroy((Object)(object)F0595[key]);
				}
				list.Add(key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			F0595.Remove(list[i]);
		}
		for (int j = 0; j < F0599.Length; j++)
		{
			F0599[j].F0736 = null;
		}
		for (int k = 0; k < F0600.Length; k++)
		{
			F0600[k].F0736 = null;
		}
		EmbeddedAssetStore.ClearChamCache();
		F0640 = false;
		F0641 = null;
		ScanSkinLibrary();
		F0675 = "CustomSkins reloaded (" + CustomSkinCount + " skin" + ((CustomSkinCount == 1) ? "" : "s") + ")";
	}

	private void M0650(float P_0)
	{
		if (!F0593.ChamsLiveSkinWatcher || P_0 < F0629)
		{
			return;
		}
		bool flag = (Object)(object)MenuGui.Instance != (Object)null && MenuGui.Instance.IsMenuOpen;
		F0629 = P_0 + (flag ? 3f : 12f);
		if (!flag && !F0593.ChamsMaster)
		{
			return;
		}
		try
		{
			string customSkinsRoot = EmbeddedAssetStore.CustomSkinsRoot;
			if (!Directory.Exists(customSkinsRoot))
			{
				return;
			}
			string[] files = Directory.GetFiles(customSkinsRoot);
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			for (int i = 0; i < files.Length; i++)
			{
				string extension = Path.GetExtension(files[i]);
				if (string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase))
				{
					num++;
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(files[i]);
					if (lastWriteTimeUtc > dateTime)
					{
						dateTime = lastWriteTimeUtc;
					}
				}
			}
			if (F0630 >= 0 && (num != F0630 || dateTime > F0631))
			{
				ReloadCustomSkins();
			}
			else if (F0630 < 0 && num > 0)
			{
				ReloadCustomSkins();
			}
		}
		catch
		{
		}
	}

	public void M0651()
	{
		ScanSkinLibrary();
		string text = (F0677 ?? "").Trim();
		if (F0641 == text)
		{
			return;
		}
		F0641 = text;
		F0678.Clear();
		for (int i = 0; i < F0597.Count; i++)
		{
			T0079 item = F0597[i];
			if (text.Length == 0 || item.DisplayName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || item.Key.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				F0678.Add(item);
			}
		}
	}

	public void M0652()
	{
		DisableAllChams();
		F0638.Clear();
		F0666.Clear();
		F0633 = 0f;
		F0658 = 0f;
		F0659 = 0f;
		F0661 = 0f;
		F0662 = 0f;
		F0667 = Array.Empty<InteractableObjectNPC>();
		F0640 = false;
		F0641 = null;
		foreach (Mesh value in F0601.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		F0601.Clear();
		foreach (Mesh value2 in F0602.Values)
		{
			if ((Object)(object)value2 != (Object)null)
			{
				Object.Destroy((Object)(object)value2);
			}
		}
		F0602.Clear();
		F0603.Clear();
		LastNonReadableMeshName = "";
	}

	public void M0653()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !F0593.Is3dFxAllowed || !F0593.ChamsMaster)
		{
			return;
		}
		long num = PerformanceStats.Timestamp();
		try
		{
			if (!F0593.ChamsEnabled[1] && !F0593.ChamsEnabled[2] && !F0593.ChamsEnabled[3])
			{
				return;
			}
			M0673();
			if ((Object)(object)F0646 != (Object)null || (Object)(object)F0643 != (Object)null)
			{
				if ((F0593.ChamsEnabled[1] && (Object)(object)F0599[1].F0729 == (Object)null) || (F0593.ChamsEnabled[2] && (Object)(object)F0599[2].F0729 == (Object)null) || (F0593.ChamsEnabled[3] && (Object)(object)F0599[3].F0729 == (Object)null))
				{
					M0681();
				}
				Player localPlayer = Player.LocalPlayer;
				ushort num2 = (((Object)(object)((localPlayer != null) ? localPlayer.equipment : null) != (Object)null) ? localPlayer.equipment.itemID : ushort.MaxValue);
				int num3 = ((!((Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null)) ? (-1) : ((int)localPlayer.look.perspective));
				int num4 = M0635((localPlayer != null) ? localPlayer.equipment : null);
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (realtimeSinceStartup >= F0633 || num2 != F0634 || num3 != F0635 || num4 != F0636 || F0638.Count == 0)
				{
					F0634 = num2;
					F0635 = num3;
					F0636 = num4;
					F0633 = realtimeSinceStartup + 1.25f;
					M0695(true);
				}
				else
				{
					M0694();
				}
				F0632 = Time.frameCount;
			}
		}
		finally
		{
			PerformanceStats.AddChamsTime(num);
		}
	}

	public void RebuildChannel(int P_0, bool P_1)
	{
		P_0 = Mathf.Clamp(P_0, 0, 7);
		F0593.ChamsEnabled[P_0] = P_1;
		F0593.SyncChamsMaster();
	}

	public void ApplyChannelPreset(CheatConfig P_0, int P_1, int P_2)
	{
		if (P_0 != null)
		{
			P_1 = Mathf.Clamp(P_1, 0, 7);
			P_2 = Mathf.Clamp(P_2, 0, F0591.Length - 1);
			P_0.ChamsMode[P_1] = P_2;
			float num = 1f;
			float num2 = 0f;
			float num3 = 1.05f;
			float num4 = 0.9f;
			float num5 = 1f;
			float num6 = 0.65f;
			float num7 = 1f;
			bool flag = false;
			switch (P_2)
			{
			case 0:
				num3 = 1.1f;
				num6 = 0.72f;
				num4 = 0.85f;
				break;
			case 1:
				num3 = 1.18f;
				num4 = 1.15f;
				flag = false;
				break;
			case 2:
				num3 = 1.05f;
				num4 = 0.55f;
				break;
			case 3:
				num3 = 1.25f;
				num5 = 0.44f;
				num6 = 0.55f;
				num4 = 1.35f;
				flag = true;
				break;
			case 4:
				num3 = 1.35f;
				num4 = 1.45f;
				num7 = 1.15f;
				flag = true;
				break;
			case 5:
				num3 = 1.22f;
				num7 = 1.25f;
				num4 = 1.1f;
				flag = true;
				break;
			case 6:
				num = ((P_1 == 2) ? 1f : 1.15f);
				num2 = 0f;
				num3 = 1.05f;
				num5 = 1f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 7:
				num = ((P_1 == 2) ? 1f : 1.15f);
				num2 = 0f;
				num3 = 1.05f;
				num6 = 0.68f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 8:
				num3 = 1.28f;
				num5 = 0.42f;
				num6 = 0.62f;
				num7 = 1.35f;
				num4 = 1.3f;
				flag = true;
				break;
			case 9:
				num = ((P_1 == 2) ? 1f : 1.15f);
				num2 = 0.14f;
				num3 = 1.08f;
				num4 = 1.1f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 10:
				num3 = 1.32f;
				num6 = 0.78f;
				num7 = 1.2f;
				break;
			case 11:
				num = 1.6f;
				num2 = 0.18f;
				num3 = 1.35f;
				num5 = 0.5f;
				num7 = 1.4f;
				num4 = 1.4f;
				flag = true;
				break;
			case 12:
				num = ((P_1 == 2) ? 1.15f : 1.4f);
				num2 = 0.05f;
				num3 = 1.28f;
				num7 = 1.15f;
				break;
			case 13:
				num = ((P_1 == 2) ? 1.35f : 1.65f);
				num2 = 0.32f;
				num3 = 1.25f;
				num7 = 1.15f;
				break;
			case 14:
				num3 = 1.2f;
				num7 = 0.9f;
				num4 = 1.15f;
				break;
			case 15:
				num = ((P_1 == 2) ? 1.2f : 1.45f);
				num2 = 0.25f;
				num3 = 1.3f;
				num7 = 1.45f;
				flag = true;
				break;
			case 16:
				num = 1.25f;
				num3 = 1.2f;
				num5 = 0.76f;
				num4 = 1.25f;
				break;
			case 17:
				num = ((P_1 == 2) ? 1.05f : 1.3f);
				num2 = 0.04f;
				num3 = 1.25f;
				num7 = 0.85f;
				break;
			case 18:
				num3 = 1.12f;
				num4 = 1f;
				flag = true;
				break;
			case 19:
				num = ((P_1 == 2) ? 1.15f : 1.35f);
				num2 = 0.02f;
				num3 = 1.22f;
				num4 = 1.15f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 20:
				num = ((P_1 == 2) ? 1.1f : 1.3f);
				num2 = 0.06f;
				num3 = 1.3f;
				num7 = 1.25f;
				num4 = 1.4f;
				flag = true;
				break;
			case 21:
				num = ((P_1 == 2) ? 1.5f : 1.85f);
				num2 = 0f;
				num3 = 1.18f;
				num4 = 1f;
				break;
			case 22:
				num = ((P_1 == 2) ? 1.05f : 1.25f);
				num2 = 0.07f;
				num3 = 1.28f;
				num6 = 0.72f;
				num7 = 1.3f;
				num4 = 1.45f;
				flag = true;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 23:
				num = ((P_1 == 2) ? 1.05f : 1.2f);
				num2 = 0.04f;
				num3 = 1.22f;
				num6 = 0.68f;
				num7 = 1.1f;
				num4 = 1.25f;
				flag = false;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 24:
				num = ((P_1 == 2) ? 1.1f : 1.25f);
				num2 = 0.02f;
				num3 = 1.2f;
				num5 = 0.94f;
				num4 = 1.2f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 25:
				num = ((P_1 == 2) ? 1.2f : 1.45f);
				num2 = 0.12f;
				num3 = 1.28f;
				num7 = 1.25f;
				num4 = 1.35f;
				flag = true;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 26:
				num = ((P_1 == 2) ? 1.35f : 1.65f);
				num2 = 0.03f;
				num3 = 1.24f;
				num7 = 0.95f;
				num4 = 1.2f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 27:
				num = ((P_1 == 2) ? 1.15f : 1.35f);
				num2 = 0.22f;
				num3 = 1.34f;
				num7 = 1.55f;
				num4 = 1.45f;
				flag = true;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 28:
				num = ((P_1 == 2) ? 1.1f : 1.3f);
				num2 = 0.09f;
				num3 = 1.2f;
				num7 = 1f;
				num4 = 1.1f;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			case 29:
				num = ((P_1 == 2) ? 1.1f : 1.3f);
				num2 = 0.11f;
				num3 = 1.32f;
				num7 = 1.35f;
				num4 = 1.45f;
				flag = true;
				P_0.ChamsVisColor[P_1] = 0;
				break;
			}
			P_0.ChamsTiling[P_1] = num;
			P_0.ChamsScrollSpeed[P_1] = num2;
			P_0.ChamsBrightness[P_1] = num3;
			P_0.ChamsRimStrength[P_1] = num4;
			P_0.ChamsVisAlpha[P_1] = num5;
			P_0.ChamsHidAlpha[P_1] = num6;
			P_0.ChamsPulseSpeed[P_1] = num7;
			P_0.ChamsGlowShell[P_1] = flag;
			F0675 = "Preset applied: " + F0591[P_2] + " -> " + F0590[P_1];
		}
	}

	public Material M0656(int P_0, out Material P_1, out bool P_2)
	{
		Material val;
		return M0657(P_0, out P_1, out P_2, out val);
	}

	public Material M0657(int P_0, out Material P_1, out bool P_2, out Material P_3)
	{
		P_0 = Mathf.Clamp(P_0, 0, 7);
		ScanSkinLibrary();
		M0673();
		if ((Object)(object)F0646 == (Object)null && (Object)(object)F0643 == (Object)null)
		{
			P_1 = null;
			P_2 = false;
			P_3 = null;
			return null;
		}
		M0682(P_0, Time.realtimeSinceStartup);
		T0083 t = F0599[P_0];
		int num = Mathf.Clamp(F0593.ChamsMode[P_0], 0, F0591.Length - 1);
		bool flag = M0680(num, P_0);
		if (M0642(num))
		{
			P_1 = t.F0732;
			P_2 = false;
			P_3 = (flag ? t.F0733 : null);
		}
		else if (M0641(num))
		{
			P_1 = t.F0731;
			P_2 = false;
			P_3 = (flag ? t.F0733 : null);
		}
		else if (flag)
		{
			P_1 = t.F0733;
			P_2 = true;
			P_3 = null;
		}
		else
		{
			P_1 = null;
			P_2 = false;
			P_3 = null;
		}
		return t.F0729;
	}

	public void M0658(int P_0, int P_1, out Texture2D P_2, out Texture2D P_3)
	{
		P_0 = Mathf.Clamp(P_0, 0, 7);
		P_1 = Mathf.Clamp(P_1, 0, F0591.Length - 1);
		ScanSkinLibrary();
		P_2 = null;
		P_3 = null;
		switch (P_1)
		{
		case 6:
		case 7:
		case 9:
			P_2 = M0660(F0593.ChamsTextureName[P_0]);
			if (P_1 == 9)
			{
				P_3 = M0660(F0593.ChamsFxOverlayName[P_0]);
			}
			break;
		case 22:
			P_2 = M0660("AbyssalVoidPlasma") ?? M0671(20);
			break;
		case 23:
			P_2 = M0660("RoninCrimsonSilk") ?? M0671(19);
			break;
		case 24:
			P_2 = M0660("ImperialEmeraldJade") ?? M0671(16);
			break;
		case 25:
			P_2 = M0660("CyberneticHexPulse") ?? M0671(11);
			break;
		default:
			P_2 = M0671(P_1);
			break;
		}
	}

	private static void M0659(Texture2D P_0)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		((Texture)P_0).filterMode = (FilterMode)2;
		((Texture)P_0).anisoLevel = 16;
		((Texture)P_0).mipMapBias = -0.45f;
		if (!((Texture)P_0).isReadable || ((Texture)P_0).width < 8 || ((Texture)P_0).height < 8)
		{
			((Texture)P_0).wrapMode = (TextureWrapMode)0;
			return;
		}
		try
		{
			int width = ((Texture)P_0).width;
			int height = ((Texture)P_0).height;
			Color32[] pixels = P_0.GetPixels32();
			int num = Math.Max(1, height / 64);
			int num2 = Math.Max(1, width / 64);
			float num3 = 0f;
			int num4 = 0;
			for (int i = 0; i < height; i += num)
			{
				Color32 val = pixels[i * width];
				Color32 val2 = pixels[i * width + (width - 1)];
				num3 += (float)(Math.Abs(val.r - val2.r) + Math.Abs(val.g - val2.g) + Math.Abs(val.b - val2.b)) * (1f / 3f);
				num4++;
			}
			float num5 = 0f;
			int num6 = 0;
			int num7 = (height - 1) * width;
			for (int j = 0; j < width; j += num2)
			{
				Color32 val3 = pixels[j];
				Color32 val4 = pixels[num7 + j];
				num5 += (float)(Math.Abs(val3.r - val4.r) + Math.Abs(val3.g - val4.g) + Math.Abs(val3.b - val4.b)) * (1f / 3f);
				num6++;
			}
			float num8 = ((num4 > 0) ? (num3 / (float)num4) : 0f);
			float num9 = ((num6 > 0) ? (num5 / (float)num6) : 0f);
			((Texture)P_0).wrapModeU = (TextureWrapMode)((num8 > 20f) ? 2 : 0);
			((Texture)P_0).wrapModeV = (TextureWrapMode)((num9 > 20f) ? 2 : 0);
		}
		catch
		{
			((Texture)P_0).wrapMode = (TextureWrapMode)0;
		}
	}

	private Texture2D M0660(string P_0)
	{
		if (string.IsNullOrEmpty(P_0) || string.Equals(P_0, "None", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text = CheatConfig.MigrateThemePresetName(P_0);
		if (F0595.TryGetValue(text, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = M0661(text);
		if ((Object)(object)val == (Object)null && !text.StartsWith("FX_", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "ObsidianKintsugi24K", StringComparison.OrdinalIgnoreCase))
		{
			val = M0661("ObsidianKintsugi24K") ?? M0661("DopplerWave");
		}
		if ((Object)(object)val != (Object)null)
		{
			((Object)val).name = "thojyy_skin_" + text;
			M0659(val);
			F0595[text] = val;
		}
		return val;
	}

	private static Texture2D M0661(string P_0)
	{
		Texture2D val = null;
		if (P_0.StartsWith("Custom:", StringComparison.OrdinalIgnoreCase))
		{
			string text = P_0.Substring(7);
			string customSkinsRoot = EmbeddedAssetStore.CustomSkinsRoot;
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
						val = EmbeddedAssetStore.LoadTextureFromFile(array[i], (FilterMode)2, (TextureWrapMode)0, true, true);
						break;
					}
				}
			}
		}
		else
		{
			string text2 = M0636();
			if (!string.IsNullOrEmpty(text2))
			{
				val = EmbeddedAssetStore.LoadTextureFromFile(Path.Combine(text2, "Chams", P_0 + ".png"), (FilterMode)2, (TextureWrapMode)0, true, true);
			}
			if ((Object)(object)val == (Object)null && EmbeddedAssetStore.TryReadResource("ArgonAssets/Chams/" + P_0 + ".png", out var array2))
			{
				val = EmbeddedAssetStore.DecodeTexture(array2, (FilterMode)2, (TextureWrapMode)0, true, true);
			}
		}
		return val;
	}

	public static uint M0662(int P_0, int P_1, int P_2, int P_3, uint P_4)
	{
		int num = (P_0 % P_2 + P_2) % P_2;
		int num2 = (P_1 % P_3 + P_3) % P_3;
		int num3 = (num * 374761393 + num2 * 668265263) ^ (int)P_4;
		int num4 = (num3 ^ (num3 >>> 13)) * 1274126177;
		return (uint)(num4 ^ (num4 >>> 16));
	}

	public static float M0663(float P_0, float P_1, int P_2, int P_3, uint P_4)
	{
		float num = P_0 * (float)P_2;
		float num2 = P_1 * (float)P_3;
		int num3 = Mathf.FloorToInt(num);
		int num4 = Mathf.FloorToInt(num2);
		float num5 = num - (float)num3;
		float num6 = num2 - (float)num4;
		num5 = num5 * num5 * (3f - 2f * num5);
		num6 = num6 * num6 * (3f - 2f * num6);
		float num7 = (float)(M0662(num3, num4, P_2, P_3, P_4) & 0xFFFF) / 65535f;
		float num8 = (float)(M0662(num3 + 1, num4, P_2, P_3, P_4) & 0xFFFF) / 65535f;
		float num9 = (float)(M0662(num3, num4 + 1, P_2, P_3, P_4) & 0xFFFF) / 65535f;
		float num10 = (float)(M0662(num3 + 1, num4 + 1, P_2, P_3, P_4) & 0xFFFF) / 65535f;
		return Mathf.Lerp(Mathf.Lerp(num7, num8, num5), Mathf.Lerp(num9, num10, num5), num6);
	}

	private static float M0664(float P_0, float P_1, int P_2, uint P_3)
	{
		float num = 0f;
		float num2 = 0.54f;
		int num3 = P_2;
		for (int i = 0; i < 3; i++)
		{
			num += M0663(P_0, P_1, num3, num3, P_3 + (uint)(int)(i * -1640531527L)) * num2;
			num3 *= 2;
			num2 *= 0.5f;
		}
		return Mathf.Clamp01(num * 1.06f);
	}

	private static Texture2D M0665(int P_0, Color32[] P_1, [Optional] FilterMode P_2)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		Texture2D val = new Texture2D(P_0, P_0, (TextureFormat)4, true)
		{
			wrapMode = (TextureWrapMode)0,
			filterMode = P_2,
			anisoLevel = 16,
			mipMapBias = -0.45f,
			hideFlags = (HideFlags)61
		};
		val.SetPixels32(P_1);
		val.Apply(true, false);
		return val;
	}

	private static Texture2D M0666(int P_0, Color32[] P_1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		Texture2D val = new Texture2D(P_0, P_0, (TextureFormat)4, true, true)
		{
			wrapMode = (TextureWrapMode)0,
			filterMode = (FilterMode)2,
			anisoLevel = 8,
			hideFlags = (HideFlags)61
		};
		val.SetPixels32(P_1);
		val.Apply(true, false);
		return val;
	}

	private static Color32 M0667(float P_0, float P_1, float P_2)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(P_0, P_1, P_2);
		Vector3 normalized = val.normalized;
		byte b = (byte)Mathf.Clamp(Mathf.RoundToInt((normalized.x * 0.5f + 0.5f) * 255f), 0, 255);
		byte b2 = (byte)Mathf.Clamp(Mathf.RoundToInt((normalized.y * 0.5f + 0.5f) * 255f), 0, 255);
		byte b3 = (byte)Mathf.Clamp(Mathf.RoundToInt((normalized.z * 0.5f + 0.5f) * 255f), 0, 255);
		return new Color32(b, b2, b3, b);
	}

	private Texture2D M0668()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0623 != (Object)null)
		{
			return F0623;
		}
		Color32[] array = new Color32[65536];
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				int num = ((j & 0xF) + (i & 0xF)) & 0xF;
				float num2 = Mathf.Cos((float)(num & 7) / 8f * (float)Math.PI * 2f) * 0.45f;
				bool flag = num < 8;
				array[i * 256 + j] = M0667(flag ? num2 : ((0f - num2) * 0.3f), flag ? (num2 * 0.3f) : num2, 1f);
			}
		}
		F0623 = M0666(256, array);
		return F0623;
	}

	private Texture2D M0669()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0624 != (Object)null)
		{
			return F0624;
		}
		Color32[] array = new Color32[65536];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i / 256f;
			for (int j = 0; j < 256; j++)
			{
				float num2 = (float)j / 256f * 8f;
				float num3 = num * 8f;
				float num4 = num2 - Mathf.Floor(num2) - 0.5f;
				float num5 = num3 - Mathf.Floor(num3) - 0.5f;
				float num6 = num2 + 0.5f - Mathf.Floor(num2 + 0.5f) - 0.5f;
				float num7 = num3 + 0.5f - Mathf.Floor(num3 + 0.5f) - 0.5f;
				float num8 = num4 * num4 + num5 * num5;
				float num9 = num6 * num6 + num7 * num7;
				float num10 = ((num8 < num9) ? num4 : num6);
				float num11 = ((num8 < num9) ? num5 : num7);
				float num12 = ((Mathf.Sqrt(num10 * num10 + num11 * num11) > 0.34f) ? 0.95f : 0.14f);
				array[i * 256 + j] = M0667((0f - num10) * num12, (0f - num11) * num12, 1f);
			}
		}
		F0624 = M0666(256, array);
		return F0624;
	}

	private Texture2D M0670()
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0625 != (Object)null)
		{
			return F0625;
		}
		Color32[] array = new Color32[65536];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i / 256f;
			for (int j = 0; j < 256; j++)
			{
				float num2 = (float)j / 256f;
				float num3 = M0664(Mathf.Repeat(num2 - 1f / 256f, 1f), num, 8, 12711u);
				float num4 = M0664(Mathf.Repeat(num2 + 1f / 256f, 1f), num, 8, 12711u);
				float num5 = M0664(num2, Mathf.Repeat(num - 1f / 256f, 1f), 8, 12711u);
				float num6 = M0664(num2, Mathf.Repeat(num + 1f / 256f, 1f), 8, 12711u);
				float num7 = Mathf.Sin((num2 * 6f + num * 4f) * (float)Math.PI * 2f) * 0.22f;
				float num8 = Mathf.Cos((num2 * 4f - num * 6f) * (float)Math.PI * 2f) * 0.22f;
				array[i * 256 + j] = M0667((num3 - num4) * 3.2f + num7, (num5 - num6) * 3.2f + num8, 1f);
			}
		}
		F0625 = M0666(256, array);
		return F0625;
	}

	private Texture2D M0671(int P_0)
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1125: Unknown result type (might be due to invalid IL or missing references)
		//IL_112c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1131: Unknown result type (might be due to invalid IL or missing references)
		//IL_1147: Unknown result type (might be due to invalid IL or missing references)
		//IL_1160: Unknown result type (might be due to invalid IL or missing references)
		//IL_1167: Unknown result type (might be due to invalid IL or missing references)
		//IL_116c: Unknown result type (might be due to invalid IL or missing references)
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_118c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1191: Unknown result type (might be due to invalid IL or missing references)
		//IL_1196: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1304: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1602: Unknown result type (might be due to invalid IL or missing references)
		//IL_1611: Unknown result type (might be due to invalid IL or missing references)
		//IL_1613: Unknown result type (might be due to invalid IL or missing references)
		//IL_1618: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17de: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1812: Unknown result type (might be due to invalid IL or missing references)
		//IL_1819: Unknown result type (might be due to invalid IL or missing references)
		//IL_181e: Unknown result type (might be due to invalid IL or missing references)
		//IL_182d: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1834: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1903: Unknown result type (might be due to invalid IL or missing references)
		//IL_1908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1344: Unknown result type (might be due to invalid IL or missing references)
		//IL_1346: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_130f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1311: Unknown result type (might be due to invalid IL or missing references)
		//IL_1324: Unknown result type (might be due to invalid IL or missing references)
		//IL_1329: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_147e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1483: Unknown result type (might be due to invalid IL or missing references)
		//IL_1488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		switch (P_0)
		{
		case 1:
		{
			if ((Object)(object)F0612 != (Object)null)
			{
				return F0612;
			}
			Color32[] array7 = new Color32[65536];
			for (int num48 = 0; num48 < 256; num48++)
			{
				float num49 = (float)num48 / 256f;
				for (int num50 = 0; num50 < 256; num50++)
				{
					float num51 = (float)num50 / 256f;
					float num52 = 0.5f + 0.5f * Mathf.Sin((num51 * 2f + num49 * 3f + 0.2f * Mathf.Sin(num51 * (float)Math.PI * 2f)) * (float)Math.PI * 2f);
					float num53 = Mathf.Pow(Mathf.Clamp01(0.5f + 0.5f * Mathf.Cos((num51 * 1f - num49 * 2f) * (float)Math.PI * 2f)), 7f);
					float num54 = Mathf.Pow(num52, 1.55f);
					float num55 = Mathf.Clamp01(0.1f + 0.72f * num54 + num53 * 0.75f);
					float num56 = Mathf.Clamp01(0.12f + 0.75f * num54 + num53 * 0.78f);
					float num57 = Mathf.Clamp01(0.16f + 0.8f * num54 + num53 * 0.86f);
					array7[num48 * 256 + num50] = Color32.op_Implicit(new Color(num55, num56, num57, 1f));
				}
			}
			F0612 = M0665(256, array7, (FilterMode)2);
			return F0612;
		}
		case 5:
		{
			if ((Object)(object)F0613 != (Object)null)
			{
				return F0613;
			}
			Color32[] array13 = new Color32[65536];
			for (int num100 = 0; num100 < 256; num100++)
			{
				float num101 = (float)num100 / 256f;
				for (int num102 = 0; num102 < 256; num102++)
				{
					float num103 = Mathf.Repeat((float)num102 / 256f + num101 + 0.08f * Mathf.Sin(num101 * (float)Math.PI * 2f), 1f);
					array13[num100 * 256 + num102] = Color32.op_Implicit(Color.HSVToRGB(num103, 0.86f, 1f));
				}
			}
			F0613 = M0665(256, array13, (FilterMode)2);
			return F0613;
		}
		case 10:
		{
			if ((Object)(object)F0614 != (Object)null)
			{
				return F0614;
			}
			Color32[] array8 = new Color32[65536];
			for (int num58 = 0; num58 < 256; num58++)
			{
				float num59 = (float)num58 / 256f;
				for (int num60 = 0; num60 < 256; num60++)
				{
					float num61 = (float)num60 / 256f;
					float num62 = 0.52f + 0.28f * Mathf.Sin(num59 * (float)Math.PI * 2f) + 0.2f * Mathf.Cos(num61 * (float)Math.PI * 2f);
					float num63 = M0664(num61, num59, 4, 4271u) * 0.26f;
					float num64 = Mathf.Clamp01(num62 * 0.82f + num63);
					Color val6;
					if (num64 < 0.35f)
					{
						val6 = Color.Lerp(new Color(0.05f, 0.02f, 0.28f, 1f), new Color(0.76f, 0.1f, 0.6f, 1f), num64 / 0.35f);
					}
					else
					{
						val6 = ((num64 < 0.72f) ? Color.Lerp(new Color(0.76f, 0.1f, 0.6f, 1f), new Color(1f, 0.5f, 0.05f, 1f), (num64 - 0.35f) / 0.37f) : Color.Lerp(new Color(1f, 0.5f, 0.05f, 1f), new Color(1f, 0.98f, 0.8f, 1f), (num64 - 0.72f) / 0.28f));
					}
					array8[num58 * 256 + num60] = Color32.op_Implicit(val6);
				}
			}
			F0614 = M0665(256, array8, (FilterMode)2);
			return F0614;
		}
		case 11:
		{
			if ((Object)(object)F0611 != (Object)null)
			{
				return F0611;
			}
			Color32[] array3 = new Color32[65536];
			for (int m = 0; m < 256; m++)
			{
				bool flag = (m & 3) == 0;
				for (int n = 0; n < 256; n++)
				{
					bool num14 = (n & 0x1F) == 0 || (m & 0x1F) == 0;
					bool flag2 = (n & 0xF) == 0 || (m & 0xF) == 0;
					float num15;
					if (num14)
					{
						num15 = 1f;
					}
					else if (flag2)
					{
						num15 = 0.78f;
					}
					else
					{
						num15 = (flag ? 0.48f : 0.2f);
					}
					array3[m * 256 + n] = Color32.op_Implicit(new Color(num15 * 0.42f, num15 * 0.94f, num15, 1f));
				}
			}
			F0611 = M0665(256, array3, (FilterMode)2);
			return F0611;
		}
		case 12:
		{
			if ((Object)(object)F0606 != (Object)null)
			{
				return F0606;
			}
			Color32[] array14 = new Color32[65536];
			for (int num104 = 0; num104 < 256; num104++)
			{
				float num105 = (float)num104 / 256f;
				for (int num106 = 0; num106 < 256; num106++)
				{
					float num107 = (float)num106 / 256f;
					float num108 = M0664(num107, num105, 6, 19057u) - 0.5f;
					float num109 = M0664(num107, num105, 12, 35619u) - 0.5f;
					float num110 = Mathf.Abs(Mathf.Sin((num107 * 3f + num108 * 0.55f) * (float)Math.PI * 2f));
					float num111 = Mathf.Abs(Mathf.Cos((num105 * 3f + num109 * 0.55f) * (float)Math.PI * 2f));
					float num112 = Mathf.Abs(Mathf.Sin((num107 * 2f - num105 * 2f + num108 * 0.4f) * (float)Math.PI * 2f));
					float num113 = 1f - Mathf.Clamp01(Mathf.Min(num110, Mathf.Min(num111, num112 * 1.12f)) * 4.8f);
					num113 *= num113;
					float num114 = M0663(num107, num105, 24, 24, 39185u) * 0.06f;
					Color val18 = new Color(0.035f + num114, 0.03f + num114 * 0.8f, 0.045f + num114, 1f);
					Color val19 = Color.Lerp(new Color(0.96f, 0.14f, 0.01f, 1f), new Color(1f, 0.94f, 0.34f, 1f), num113);
					array14[num104 * 256 + num106] = Color32.op_Implicit(Color.Lerp(val18, val19, num113));
				}
			}
			F0606 = M0665(256, array14, (FilterMode)2);
			return F0606;
		}
		case 13:
		{
			if ((Object)(object)F0607 != (Object)null)
			{
				return F0607;
			}
			Color32[] array15 = new Color32[65536];
			for (int num115 = 0; num115 < 256; num115++)
			{
				for (int num116 = 0; num116 < 256; num116++)
				{
					int num117 = (num116 / 8) & 0x1F;
					int num118 = (num115 / 8) & 0x1F;
					int num119 = num116 & 7;
					int num120 = num115 & 7;
					int num121 = (num117 * 73856093) ^ 0x5A17C3;
					float num122 = Mathf.Repeat((float)(num121 & 0x3FF) / 1023f + (float)num118 / 32f, 1f);
					int num123 = (num121 ^ (num118 * 19349663)) & 0xFFFF;
					bool flag6 = num119 >= 1 && num119 <= 6 && num120 >= 1 && num120 <= 6 && (((num123 >> ((num119 + num120 * 3) & 0xF)) & 1) == 1 || num119 == 3 || (num120 == 4 && (num123 & 3) != 0));
					Color val20 = new Color(0.008f, 0.025f, 0.012f, 1f);
					Color val21 = ((num122 > 0.9f) ? new Color(0.86f, 1f, 0.92f, 1f) : new Color(0.03f, Mathf.Clamp01(Mathf.Pow(num122, 1.45f) * 1f), 0.22f, 1f));
					array15[num115 * 256 + num116] = Color32.op_Implicit(flag6 ? val21 : val20);
				}
			}
			F0607 = M0665(256, array15, (FilterMode)2);
			return F0607;
		}
		case 14:
		{
			if ((Object)(object)F0615 != (Object)null)
			{
				return F0615;
			}
			Color32[] array4 = new Color32[65536];
			for (int num16 = 0; num16 < 256; num16++)
			{
				float num17 = (float)num16 / 256f;
				for (int num18 = 0; num18 < 256; num18++)
				{
					float num19 = (float)num18 / 256f;
					float num20 = 0.5f + 0.5f * Mathf.Sin((num19 - num17) * (float)Math.PI * 2f + 0.6f * Mathf.Sin(num17 * (float)Math.PI * 2f));
					array4[num16 * 256 + num18] = Color32.op_Implicit(Color.Lerp(new Color(0.46f, 0.74f, 1f, 1f), new Color(1f, 0.5f, 0.96f, 1f), num20));
				}
			}
			F0615 = M0665(256, array4, (FilterMode)2);
			return F0615;
		}
		case 15:
		{
			if ((Object)(object)F0608 != (Object)null)
			{
				return F0608;
			}
			Color32[] array10 = new Color32[65536];
			for (int num73 = 0; num73 < 256; num73++)
			{
				uint num74 = (uint)(((num73 / 8) & 0x1F) * -1640531535L);
				bool flag4 = (num74 & 7) >= 5;
				int num75 = (int)(flag4 ? (((num74 >> 4) & 0x1F) - 16) : 0);
				bool flag5 = (num73 & 3) == 0;
				for (int num76 = 0; num76 < 256; num76++)
				{
					int num77 = (num76 + num75 + 256) & 0xFF;
					int num78 = (num77 / 16) & 0xF;
					uint num79 = num74 ^ (uint)(int)(num78 * -2048144777L);
					Color val11 = new Color(0.025f, 0.032f, 0.075f, 1f);
					if (flag4 && (num79 & 3) == 0)
					{
						val11 = (((num79 & 4) != 0) ? new Color(1f, 0.1f, 0.68f, 1f) : new Color(0.06f, 0.96f, 1f, 1f));
					}
					else if ((num79 & 0xF) == 1 && (num73 & 7) >= 2 && (num73 & 7) <= 4)
					{
						val11 = new Color(0.92f, 0.96f, 1f, 1f);
					}
					else if (!flag5)
					{
						float num80 = (((num77 & 0x1F) == 0 || (num73 & 0x1F) == 0) ? 0.26f : 0f);
						val11 += new Color(num80 * 0.35f, num80 * 0.85f, num80, 0f);
					}
					if (flag5)
					{
						val11 *= 0.62f;
					}
					val11.a = 1f;
					array10[num73 * 256 + num76] = Color32.op_Implicit(val11);
				}
			}
			F0608 = M0665(256, array10, (FilterMode)0);
			return F0608;
		}
		case 16:
		{
			if ((Object)(object)F0609 != (Object)null)
			{
				return F0609;
			}
			Color32[] array17 = new Color32[65536];
			for (int num134 = 0; num134 < 256; num134++)
			{
				float num135 = (float)num134 / 256f;
				for (int num136 = 0; num136 < 256; num136++)
				{
					float num137 = (float)num136 / 256f;
					float num138 = 0.5f + 0.5f * Mathf.Sin((num137 * 6f + num135 * 4f) * (float)Math.PI * 2f) * Mathf.Cos((num137 * 4f - num135 * 6f) * (float)Math.PI * 2f);
					float num139 = M0664(num137, num135, 8, 29122u);
					float num140 = 1f - Mathf.Clamp01(Mathf.Abs(Mathf.Sin((num137 * 3f + (num139 - 0.5f) * 0.55f - num135 * 2f) * (float)Math.PI * 2f)) * 7.2f);
					float num141 = Mathf.Clamp01(Mathf.Pow(num138 * 0.55f + num139 * 0.45f, 1.85f) + num140 * 0.82f);
					Color val23 = new Color(0.14f, 0.62f, 0.96f, 1f);
					Color val24 = new Color(0.94f, 0.99f, 1f, 1f);
					array17[num134 * 256 + num136] = Color32.op_Implicit(Color.Lerp(val23, val24, num141));
				}
			}
			F0609 = M0665(256, array17, (FilterMode)2);
			return F0609;
		}
		case 17:
		{
			if ((Object)(object)F0610 != (Object)null)
			{
				return F0610;
			}
			Color32[] array9 = new Color32[65536];
			for (int num65 = 0; num65 < 256; num65++)
			{
				float num66 = (float)num65 / 256f;
				for (int num67 = 0; num67 < 256; num67++)
				{
					float num68 = (float)num67 / 256f;
					float num69 = M0664(num68, num66, 4, 20898u);
					float num70 = M0664(num68, num66, 8, 10740u);
					float num71 = M0663(Mathf.Repeat(num68 + num69 * 0.25f, 1f), Mathf.Repeat(num66 + num70 * 0.25f, 1f), 16, 16, 52353u);
					Color val7 = new Color(0.015f, 0.01f, 0.055f, 1f);
					Color val8 = new Color(0.62f, 0.14f, 0.98f, 1f);
					Color val9 = new Color(0.1f, 0.86f, 1f, 1f);
					Color val10 = Color.Lerp(val7, Color.Lerp(val8, val9, num70), Mathf.Clamp01(Mathf.Pow(num69, 1.25f) * 0.95f + num71 * 0.28f));
					uint num72 = M0662(num67, num65, 256, 256, 30689u) & 0x3FF;
					if (num72 >= 1021)
					{
						val10 = Color.white;
					}
					else if (num72 >= 1014)
					{
						val10 = Color.Lerp(val10, new Color(0.86f, 0.94f, 1f, 1f), 0.8f);
					}
					val10.a = 1f;
					array9[num65 * 256 + num67] = Color32.op_Implicit(val10);
				}
			}
			F0610 = M0665(256, array9, (FilterMode)2);
			return F0610;
		}
		case 19:
		{
			if ((Object)(object)F0616 != (Object)null)
			{
				return F0616;
			}
			Color32[] array2 = new Color32[65536];
			for (int k = 0; k < 256; k++)
			{
				float num6 = (float)k / 256f;
				for (int l = 0; l < 256; l++)
				{
					float num7 = (float)l / 256f;
					float num8 = M0664(num7, num6, 5, 54289u) - 0.5f;
					float num9 = M0664(Mathf.Repeat(num7 + num8 * 0.35f, 1f), Mathf.Repeat(num6 - num8 * 0.35f, 1f), 10, 54306u) - 0.5f;
					float num10 = (num7 * 2f + num6 * 2f + num8 * 1.4f + num9 * 0.65f) * (float)Math.PI * 2f;
					float num11 = Mathf.Abs(Mathf.Sin(num10 * 2f));
					float num12 = Mathf.Pow(1f - Mathf.Clamp01(num11 * 2.9f), 2.3f);
					float num13 = 0.5f + 0.5f * Mathf.Cos(num10);
					Color val2 = Color.Lerp(new Color(0.025f, 0.028f, 0.042f, 1f), new Color(0.12f, 0.13f, 0.18f, 1f), num13);
					Color val3 = Color.Lerp(new Color(0.88f, 0.64f, 0.12f, 1f), new Color(1f, 0.94f, 0.52f, 1f), num12);
					array2[k * 256 + l] = Color32.op_Implicit(Color.Lerp(val2, val3, Mathf.Clamp01(num12 * 1.18f)));
				}
			}
			F0616 = M0665(256, array2, (FilterMode)2);
			return F0616;
		}
		case 20:
		{
			if ((Object)(object)F0617 != (Object)null)
			{
				return F0617;
			}
			Color32[] array12 = new Color32[65536];
			for (int num93 = 0; num93 < 256; num93++)
			{
				float num94 = (float)num93 / 256f;
				for (int num95 = 0; num95 < 256; num95++)
				{
					float num96 = (float)num95 / 256f;
					float num97 = M0664(num96, num94, 6, 25265u) - 0.5f;
					float num98 = M0664(num96, num94, 12, 37316u);
					float num99 = 1f - Mathf.Clamp01(Mathf.Abs(Mathf.Sin((num96 * 2f - num94 * 2f + num97 * 0.85f) * (float)Math.PI * 2f)) * 4.8f);
					num99 *= num99;
					Color val15 = new Color(0.012f, 0.006f, 0.032f, 1f);
					Color val16 = Color.Lerp(new Color(0.58f, 0.1f, 0.98f, 1f), new Color(1f, 0.22f, 0.66f, 1f), num98);
					Color val17 = Color.Lerp(val15, val16, Mathf.Clamp01(num99 * 0.94f + num98 * 0.12f));
					if (num99 > 0.8f)
					{
						val17 = Color.Lerp(val17, Color.white, (num99 - 0.8f) * 3.4f);
					}
					val17.a = 1f;
					array12[num93 * 256 + num95] = Color32.op_Implicit(val17);
				}
			}
			F0617 = M0665(256, array12, (FilterMode)2);
			return F0617;
		}
		case 21:
		{
			if ((Object)(object)F0618 != (Object)null)
			{
				return F0618;
			}
			Color32[] array5 = new Color32[65536];
			for (int num21 = 0; num21 < 256; num21++)
			{
				for (int num22 = 0; num22 < 256; num22++)
				{
					int num23 = ((num22 & 0xF) + (num21 & 0xF)) & 0xF;
					bool flag3 = num23 < 8;
					float num24 = (flag3 ? Mathf.Sin((float)num23 / 8f * (float)Math.PI) : Mathf.Sin((float)(num23 - 8) / 8f * (float)Math.PI));
					float num25 = (flag3 ? (0.045f + 0.16f * num24) : (0.025f + 0.1f * num24));
					float num26 = Mathf.Pow(num24, 4f) * (flag3 ? 0.14f : 0.07f);
					array5[num21 * 256 + num22] = Color32.op_Implicit(new Color(num25 + num26, num25 + num26 * 1.05f, num25 * 1.14f + num26 * 1.25f, 1f));
				}
			}
			F0618 = M0665(256, array5, (FilterMode)2);
			return F0618;
		}
		case 26:
		{
			if ((Object)(object)F0619 != (Object)null)
			{
				return F0619;
			}
			Color32[] array16 = new Color32[65536];
			for (int num124 = 0; num124 < 256; num124++)
			{
				float num125 = (float)num124 / 256f;
				for (int num126 = 0; num126 < 256; num126++)
				{
					float num127 = (float)num126 / 256f;
					float num128 = num127 * 6f - Mathf.Floor(num127 * 6f);
					float num129 = num125 * 6f - Mathf.Floor(num125 * 6f);
					float num130 = Mathf.Max(Mathf.Abs(num128 - 0.5f), Mathf.Abs(num129 - 0.5f)) * 2f;
					float num131 = Mathf.Floor(num130 * 5f) / 5f;
					float num132 = 1f - Mathf.Clamp01(Mathf.Abs(num130 * 5f - Mathf.Round(num130 * 5f)) * 6.5f);
					float num133 = M0663(num127, num125, 6, 6, 45402u);
					Color val22 = Color.HSVToRGB(Mathf.Repeat(num131 * 0.72f + num133 * 0.35f + 0.52f, 1f), 0.82f, 0.32f + 0.64f * num132 + 0.22f * (1f - num131));
					array16[num124 * 256 + num126] = Color32.op_Implicit(val22);
				}
			}
			F0619 = M0665(256, array16, (FilterMode)2);
			return F0619;
		}
		case 27:
		{
			if ((Object)(object)F0620 != (Object)null)
			{
				return F0620;
			}
			Color32[] array11 = new Color32[65536];
			for (int num81 = 0; num81 < 256; num81++)
			{
				float num82 = (float)num81 / 256f;
				for (int num83 = 0; num83 < 256; num83++)
				{
					float num84 = (float)num83 / 256f;
					float num85 = M0664(num84, num82, 8, 57836u) - 0.5f;
					float num86 = M0664(num84, num82, 16, 58105u) - 0.5f;
					float num87 = Mathf.Abs(Mathf.Sin((num82 * 2f + num84 * 1f + num85 * 0.68f + num86 * 0.26f) * (float)Math.PI * 2f));
					float num88 = Mathf.Abs(Mathf.Sin((num84 * 2f - num82 * 1f + num86 * 0.54f) * (float)Math.PI * 2f));
					float num89 = Mathf.Pow(1f - Mathf.Clamp01(num87 * 7.5f), 2.4f);
					float num90 = Mathf.Pow(1f - Mathf.Clamp01(num88 * 9.5f), 2.6f) * 0.75f;
					float num91 = Mathf.Pow(1f - Mathf.Clamp01(num87 * 2.2f), 2.2f) * 0.45f;
					float num92 = Mathf.Clamp01(num89 + num90);
					Color val12 = new Color(0.015f, 0.025f, 0.075f, 1f);
					Color val13 = new Color(0.18f, 0.58f, 1f, 1f);
					Color val14 = Color.Lerp(val12, val13, Mathf.Clamp01(num91 + num92 * 0.65f));
					val14 = Color.Lerp(val14, new Color(0.92f, 0.98f, 1f, 1f), num92);
					array11[num81 * 256 + num83] = Color32.op_Implicit(val14);
				}
			}
			F0620 = M0665(256, array11, (FilterMode)2);
			return F0620;
		}
		case 28:
		{
			if ((Object)(object)F0621 != (Object)null)
			{
				return F0621;
			}
			Color32[] array6 = new Color32[65536];
			for (int num27 = 0; num27 < 256; num27++)
			{
				float num28 = (float)num27 / 256f;
				for (int num29 = 0; num29 < 256; num29++)
				{
					float num30 = (float)num29 / 256f;
					float num31 = M0664(num30, num28, 6, 23168u);
					Color val4 = Color.Lerp(new Color(0.035f, 0.02f, 0.065f, 1f), new Color(0.12f, 0.05f, 0.16f, 1f), num31);
					float num32 = 0f;
					int num33 = Mathf.FloorToInt(num30 * 7f);
					int num34 = Mathf.FloorToInt(num28 * 7f);
					for (int num35 = -1; num35 <= 1; num35++)
					{
						for (int num36 = -1; num36 <= 1; num36++)
						{
							uint num37 = M0662(num33 + num36, num34 + num35, 7, 7, 23234u);
							if ((num37 & 3) != 0)
							{
								float num38 = ((float)(num33 + num36) + (float)(num37 & 0xFF) / 255f) / 7f;
								float num39 = ((float)(num34 + num35) + (float)((num37 >> 8) & 0xFF) / 255f) / 7f;
								float num40 = num30 - num38;
								float num41 = num28 - num39;
								if (num40 > 0.5f)
								{
									num40--;
								}
								else if (num40 < -0.5f)
								{
									num40++;
								}
								if (num41 > 0.5f)
								{
									num41--;
								}
								else if (num41 < -0.5f)
								{
									num41++;
								}
								float num42 = (float)((num37 >> 16) & 0xFF) / 255f * (float)Math.PI * 2f;
								float num43 = Mathf.Cos(num42);
								float num44 = Mathf.Sin(num42);
								float num45 = (num40 * num43 - num41 * num44) * 26f;
								float num46 = (num40 * num44 + num41 * num43) * 44f;
								float num47 = num45 * num45 + num46 * num46;
								if (num47 < 1f)
								{
									num32 = Mathf.Max(num32, 1f - num47);
								}
							}
						}
					}
					Color val5 = Color.Lerp(new Color(1f, 0.36f, 0.66f, 1f), new Color(1f, 0.88f, 0.94f, 1f), num32);
					array6[num27 * 256 + num29] = Color32.op_Implicit(Color.Lerp(val4, val5, Mathf.Clamp01(num32 * 1.25f)));
				}
			}
			F0621 = M0665(256, array6, (FilterMode)2);
			return F0621;
		}
		case 29:
		{
			if ((Object)(object)F0622 != (Object)null)
			{
				return F0622;
			}
			Color32[] array = new Color32[65536];
			for (int i = 0; i < 256; i++)
			{
				float num = (float)i / 256f;
				for (int j = 0; j < 256; j++)
				{
					float num2 = (float)j / 256f;
					float num3 = M0664(num2, num, 6, 20506u);
					float num4 = M0664(Mathf.Repeat(num2 + num3 * 0.28f, 1f), Mathf.Repeat(num - num3 * 0.28f, 1f), 12, 20523u);
					float num5 = Mathf.Clamp01(num3 * 0.62f + num4 * 0.58f - 0.12f);
					Color val;
					if (num5 < 0.42f)
					{
						val = Color.Lerp(new Color(0.16f, 0.02f, 0.01f, 1f), new Color(0.92f, 0.2f, 0.02f, 1f), num5 / 0.42f);
					}
					else
					{
						val = ((num5 < 0.78f) ? Color.Lerp(new Color(0.92f, 0.2f, 0.02f, 1f), new Color(1f, 0.74f, 0.08f, 1f), (num5 - 0.42f) / 0.36f) : Color.Lerp(new Color(1f, 0.74f, 0.08f, 1f), new Color(1f, 0.99f, 0.82f, 1f), (num5 - 0.78f) / 0.22f));
					}
					array[i * 256 + j] = Color32.op_Implicit(val);
				}
			}
			F0622 = M0665(256, array, (FilterMode)2);
			return F0622;
		}
		default:
			return null;
		}
	}

	private static Shader M0672(params string[] P_0)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			Shader val = Shader.Find(P_0[i]);
			if ((Object)(object)val != (Object)null && val.isSupported)
			{
				return val;
			}
		}
		Shader[] array = Resources.FindObjectsOfTypeAll<Shader>();
		for (int j = 0; j < P_0.Length; j++)
		{
			for (int k = 0; k < array.Length; k++)
			{
				if ((Object)(object)array[k] != (Object)null && array[k].isSupported && string.Equals(((Object)array[k]).name, P_0[j], StringComparison.OrdinalIgnoreCase))
				{
					return array[k];
				}
			}
		}
		return null;
	}

	private void M0673()
	{
		if (!F0642)
		{
			F0642 = true;
			F0643 = M0672("Hidden/Internal-Colored", "Unlit/Color");
			F0644 = M0672("Standard (Specular setup)", "Standard", "Legacy Shaders/Diffuse", "Mobile/Diffuse", "Hidden/Internal-Colored");
			F0646 = M0672("Standard (Specular setup)", "Standard", "Legacy Shaders/Diffuse", "Mobile/Diffuse", "Hidden/Internal-Colored");
			F0647 = F0646;
			F0645 = F0646 ?? F0643;
			F0648 = M0672("Legacy Shaders/Particles/Additive", "Particles/Additive", "Particles/Standard Unlit", "Hidden/Internal-Colored");
			string[] array = new string[6] { "Color:", null, null, null, null, null };
			Shader f = F0643;
			array[1] = ((f != null) ? ((Object)f).name : null) ?? "None";
			array[2] = " | PBR:";
			Shader f2 = F0646;
			array[3] = ((f2 != null) ? ((Object)f2).name : null) ?? "None";
			array[4] = " | FX:";
			Shader f3 = F0648;
			array[5] = ((f3 != null) ? ((Object)f3).name : null) ?? "None";
			ShaderDiagnostics = string.Concat(array);
		}
		if (!F0657)
		{
			F0657 = true;
			F0649 = typeof(HumanClothes).GetField("characterMeshRenderers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0650 = typeof(PlayerAnimator).GetField("viewmodelParentTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0651 = typeof(PlayerAnimator).GetField("firstRenderer_0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0652 = typeof(PlayerAnimator).GetField("thirdRenderer_0", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0653 = typeof(PlayerAnimator).GetField("thirdRenderer_1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0654 = typeof(UseableGun).GetField("firstAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0655 = typeof(UseableGun).GetField("thirdAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			F0656 = typeof(Attachments).GetField("reticuleMaterial", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
	}

	public void M0674()
	{
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld)
		{
			if (F0594.Count > 0)
			{
				DisableAllChams();
			}
			M0679();
			return;
		}
		M0673();
		if ((Object)(object)F0643 == (Object)null && (Object)(object)F0646 == (Object)null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		M0650(realtimeSinceStartup);
		bool num = F0593.Is3dFxAllowed && F0593.ChamsMaster;
		bool flag = false;
		if (num)
		{
			for (int i = 0; i < 8; i++)
			{
				if (F0593.ChamsEnabled[i])
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			if (F0594.Count > 0)
			{
				DisableAllChams();
			}
			M0679();
			return;
		}
		M0677();
		int num2 = M0637(F0593.ChamsUvAngle);
		bool flag2 = F0605 != num2;
		if (flag2)
		{
			F0605 = num2;
			F0659 = 0f;
			F0633 = 0f;
			F0658 = 0f;
			F0660 = 0f;
		}
		if (F0637 != F0593.ChamsHairMode)
		{
			F0637 = F0593.ChamsHairMode;
			F0659 = 0f;
			F0633 = 0f;
			F0658 = 0f;
		}
		int num3 = M0678(num2);
		if (num3 != F0664)
		{
			F0664 = num3;
			F0665++;
			F0666.Clear();
			F0658 = 0f;
			F0662 = 0f;
		}
		bool flag3 = realtimeSinceStartup >= F0662;
		if (flag3)
		{
			F0662 = realtimeSinceStartup + 0.18f;
		}
		M0736(flag3);
		M0681();
		Player localPlayer = Player.LocalPlayer;
		ushort num4 = (((Object)(object)((localPlayer != null) ? localPlayer.equipment : null) != (Object)null) ? localPlayer.equipment.itemID : ushort.MaxValue);
		int num5 = ((!((Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null)) ? (-1) : ((int)localPlayer.look.perspective));
		int num6 = M0635((localPlayer != null) ? localPlayer.equipment : null);
		if ((num4 != F0634 || num5 != F0635 || num6 != F0636 || realtimeSinceStartup >= F0659) && Time.frameCount - F0632 > 2)
		{
			F0634 = num4;
			F0635 = num5;
			F0636 = num6;
			F0659 = realtimeSinceStartup + 1.25f;
			M0695(true);
		}
		if (realtimeSinceStartup >= F0658)
		{
			F0658 = realtimeSinceStartup + 0.28f;
			if (realtimeSinceStartup >= F0663)
			{
				F0663 = realtimeSinceStartup + 7.5f;
				F0666.Clear();
			}
			M0703();
		}
		if (F0593.ChamsEnabled[0] && F0593.ChamsIncludeRagdolls && realtimeSinceStartup >= F0660)
		{
			F0660 = realtimeSinceStartup + 0.55f;
			M0706();
		}
		if (flag2)
		{
			M0675(num2);
		}
	}

	private void M0675(int P_0)
	{
		if (F0601.Count == 0)
		{
			return;
		}
		F0604.Clear();
		foreach (KeyValuePair<T0081, Mesh> item in F0601)
		{
			if (item.Key.GenerateUvs && item.Key.AngleDeg != P_0)
			{
				F0604.Add(item.Key);
			}
		}
		for (int i = 0; i < F0604.Count; i++)
		{
			T0081 key = F0604[i];
			if (F0601.TryGetValue(key, out var value) && (Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
			F0601.Remove(key);
		}
		F0604.Clear();
	}

	private Cubemap M0676()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected I4, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0628 != (Object)null)
		{
			return F0628;
		}
		F0628 = new Cubemap(64, (TextureFormat)4, true)
		{
			name = "__thojyy_studio_cubemap",
			filterMode = (FilterMode)2,
			wrapMode = (TextureWrapMode)1,
			hideFlags = (HideFlags)61
		};
		Color[] array = new Color[4096];
		CubemapFace[] array2 = new CubemapFace[6];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(PrivateImplementationDetails.F2931));
		CubemapFace[] array3 = array2;
		Vector3 val = new Vector3(0.52f, 0.72f, 0.46f);
		Vector3 normalized = val.normalized;
		val = new Vector3(-0.62f, 0.58f, -0.52f);
		Vector3 normalized2 = val.normalized;
		val = new Vector3(0f, 0.24f, -0.97f);
		Vector3 normalized3 = val.normalized;
		foreach (CubemapFace val2 in array3)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = ((float)j + 0.5f) / 64f * 2f - 1f;
				for (int k = 0; k < 64; k++)
				{
					float num2 = ((float)k + 0.5f) / 64f * 2f - 1f;
					Vector3 val3 = (int)val2 switch
					{
						0 => new Vector3(1f, 0f - num, 0f - num2), 
						1 => new Vector3(-1f, 0f - num, num2), 
						2 => new Vector3(num2, 1f, num), 
						3 => new Vector3(num2, -1f, 0f - num), 
						4 => new Vector3(num2, 0f - num, 1f), 
						_ => new Vector3(0f - num2, 0f - num, -1f), 
					};
					val3.Normalize();
					Color val4 = ((val3.y >= 0f) ? Color.Lerp(new Color(0.2f, 0.24f, 0.34f, 1f), new Color(0.42f, 0.5f, 0.68f, 1f), Mathf.Pow(val3.y, 0.72f)) : Color.Lerp(new Color(0.14f, 0.16f, 0.22f, 1f), new Color(0.05f, 0.06f, 0.1f, 1f), Mathf.Pow(0f - val3.y, 0.6f)));
					float num3 = Mathf.Exp((0f - val3.y) * val3.y * 22f);
					Color val5 = val4 + new Color(0.32f, 0.38f, 0.5f, 0f) * num3;
					float num4 = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(val3, normalized)), 9f);
					float num5 = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(val3, normalized2)), 11f);
					float num6 = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(val3, normalized3)), 15f);
					Color val6 = val5 + new Color(1f, 0.97f, 0.92f, 0f) * (num4 * 1.15f) + new Color(0.76f, 0.88f, 1f, 0f) * (num5 * 0.95f) + new Color(0.92f, 0.96f, 1f, 0f) * (num6 * 0.9f);
					val6.r = Mathf.Clamp01(val6.r);
					val6.g = Mathf.Clamp01(val6.g);
					val6.b = Mathf.Clamp01(val6.b);
					val6.a = 1f;
					array[j * 64 + k] = val6;
				}
			}
			F0628.SetPixels(array, val2);
		}
		F0628.Apply(true, false);
		return F0628;
	}

	private void M0677()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		bool flag = F0593.ChromeReflectionProbe;
		if (!flag && F0593.Is3dFxAllowed && F0593.ChamsMaster)
		{
			for (int i = 0; i < 8; i++)
			{
				if (F0593.ChamsEnabled[i])
				{
					int num = F0593.ChamsMode[i];
					if (num == 1 || num == 3 || num == 14 || num == 16 || num == 19 || num == 21 || num == 23 || num == 24 || num == 25 || num == 26)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!F0593.Is3dFxAllowed || !flag || !WorldState.InWorld)
		{
			M0679();
			return;
		}
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			if ((Object)(object)F0626 == (Object)null)
			{
				F0626 = new GameObject("__thojyy_reflection_probe")
				{
					hideFlags = (HideFlags)61
				};
				F0627 = F0626.AddComponent<ReflectionProbe>();
				F0627.mode = (ReflectionProbeMode)2;
				F0627.customBakedTexture = (Texture)(object)M0676();
				F0627.size = new Vector3(180f, 180f, 180f);
				F0627.hdr = false;
				F0627.boxProjection = false;
			}
			F0626.transform.position = ((Component)instance).transform.position;
			F0627.intensity = Mathf.Clamp(F0593.ChromeReflectionProbe ? F0593.ChromeReflectionIntensity : 1.8f, 0.5f, 3f);
		}
	}

	private int M0678(int P_0)
	{
		int num = 527 + P_0;
		num = num * 31 + F0593.ChamsHairMode;
		num = num * 31 + (F0593.CelToonGlobalOutline ? 1 : 0);
		num = num * 31 + (F0593.PlayerChamsAlwaysOnTop ? 1 : 0);
		num = num * 31 + (F0593.GunChamsSkipOptics ? 1 : 0);
		for (int i = 0; i < 8; i++)
		{
			num = num * 31 + (F0593.ChamsEnabled[i] ? 1 : 0);
			num = num * 31 + F0593.ChamsMode[i];
			num = num * 31 + ((i < F0593.ChamsGlowShell.Length && F0593.ChamsGlowShell[i]) ? 1 : 0);
		}
		return num;
	}

	private void M0679()
	{
		if ((Object)(object)F0626 != (Object)null)
		{
			Object.Destroy((Object)(object)F0626);
			F0626 = null;
			F0627 = null;
		}
	}

	private bool M0680(int P_0, int P_1)
	{
		if (M0644(P_0) || F0593.CelToonGlobalOutline)
		{
			return true;
		}
		if (P_1 >= 0 && P_1 < F0593.ChamsGlowShell.Length)
		{
			return F0593.ChamsGlowShell[P_1];
		}
		return false;
	}

	private void M0681()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int i = 0; i < 8; i++)
		{
			if (F0593.ChamsEnabled[i])
			{
				M0682(i, realtimeSinceStartup);
			}
		}
		if (F0593.ChamsPerAttachment && F0593.ChamsEnabled[2])
		{
			M0685(F0600[0], 2, F0593.ChamsAttachSightMode, F0593.ChamsAttachSightColor, F0593.ChamsHidColor[2], F0593.ChamsBrightness[2], F0593.ChamsVisAlpha[2], F0593.ChamsHidAlpha[2], F0593.ChamsRimStrength[2], F0593.ChamsPulseSpeed[2], F0593.ChamsScrollSpeed[2], F0593.ChamsTiling[2], F0593.ChamsTextureName[2], F0593.ChamsFxOverlayName[2], realtimeSinceStartup, true);
			M0685(F0600[1], 2, F0593.ChamsAttachBarrelMode, F0593.ChamsAttachBarrelColor, F0593.ChamsHidColor[2], F0593.ChamsBrightness[2], F0593.ChamsVisAlpha[2], F0593.ChamsHidAlpha[2], F0593.ChamsRimStrength[2], F0593.ChamsPulseSpeed[2], F0593.ChamsScrollSpeed[2], F0593.ChamsTiling[2], F0593.ChamsTextureName[2], F0593.ChamsFxOverlayName[2], realtimeSinceStartup, true);
			M0685(F0600[2], 2, F0593.ChamsAttachMagMode, F0593.ChamsAttachMagColor, F0593.ChamsHidColor[2], F0593.ChamsBrightness[2], F0593.ChamsVisAlpha[2], F0593.ChamsHidAlpha[2], F0593.ChamsRimStrength[2], F0593.ChamsPulseSpeed[2], F0593.ChamsScrollSpeed[2], F0593.ChamsTiling[2], F0593.ChamsTextureName[2], F0593.ChamsFxOverlayName[2], realtimeSinceStartup, true);
			M0685(F0600[3], 2, F0593.ChamsAttachGripMode, F0593.ChamsAttachGripColor, F0593.ChamsHidColor[2], F0593.ChamsBrightness[2], F0593.ChamsVisAlpha[2], F0593.ChamsHidAlpha[2], F0593.ChamsRimStrength[2], F0593.ChamsPulseSpeed[2], F0593.ChamsScrollSpeed[2], F0593.ChamsTiling[2], F0593.ChamsTextureName[2], F0593.ChamsFxOverlayName[2], realtimeSinceStartup, true);
		}
	}

	private void M0682(int P_0, float P_1)
	{
		M0685(F0599[P_0], P_0, F0593.ChamsMode[P_0], F0593.ChamsVisColor[P_0], F0593.ChamsHidColor[P_0], F0593.ChamsBrightness[P_0], (P_0 < F0593.ChamsVisAlpha.Length) ? F0593.ChamsVisAlpha[P_0] : 1f, F0593.ChamsHidAlpha[P_0], F0593.ChamsRimStrength[P_0], (P_0 < F0593.ChamsPulseSpeed.Length) ? F0593.ChamsPulseSpeed[P_0] : 1f, F0593.ChamsScrollSpeed[P_0], F0593.ChamsTiling[P_0], F0593.ChamsTextureName[P_0], F0593.ChamsFxOverlayName[P_0], P_1, P_0 == 2);
	}

	public static bool M0683(int P_0, float P_1)
	{
		if (P_0 == 5 || P_0 == 8 || P_0 == 10 || P_0 == 11 || P_0 == 12 || P_0 == 13 || P_0 == 14 || P_0 == 15 || P_0 == 17 || P_0 == 20 || P_0 == 22 || P_0 == 23 || P_0 == 25 || P_0 == 27 || P_0 == 28 || P_0 == 29)
		{
			return true;
		}
		if ((M0643(P_0) || P_0 == 1 || P_0 == 19 || P_0 == 24 || P_0 == 26) && Mathf.Abs(P_1) > 0.001f)
		{
			return true;
		}
		return false;
	}

	private static Color M0684(int P_0, Color P_1, Color P_2, int P_3, float P_4, float P_5, int P_6)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		if (P_3 != 0)
		{
			return Color.Lerp(new Color(0.06f, 0.06f, 0.09f, 1f), P_1, 0.72f);
		}
		switch (P_0)
		{
		case 1:
			return new Color(0.72f, 0.78f, 0.88f, 1f);
		case 5:
			return Color.HSVToRGB(Mathf.Repeat(P_4 * 0.2f * P_5 + (float)P_6 * 0.1f, 1f), 0.65f, 0.88f);
		case 6:
		case 7:
		case 9:
			return Color.Lerp(new Color(0.1f, 0.11f, 0.16f, 1f), P_2, 0.34f);
		case 10:
			return new Color(0.95f, 0.44f, 0.1f, 1f);
		case 11:
		case 25:
			return new Color(0.12f, 0.78f, 0.96f, 1f);
		case 12:
			return new Color(0.78f, 0.2f, 0.05f, 1f);
		case 13:
			return new Color(0.08f, 0.72f, 0.28f, 1f);
		case 14:
			return new Color(0.58f, 0.42f, 0.92f, 1f);
		case 15:
			return new Color(0.72f, 0.18f, 0.85f, 1f);
		case 16:
			return new Color(0.52f, 0.84f, 0.98f, 1f);
		case 17:
		case 20:
		case 22:
			return new Color(0.46f, 0.16f, 0.86f, 1f);
		case 19:
			return new Color(0.78f, 0.58f, 0.16f, 1f);
		case 21:
			return new Color(0.12f, 0.13f, 0.17f, 1f);
		case 23:
			return new Color(0.76f, 0.08f, 0.18f, 1f);
		case 24:
			return new Color(0.08f, 0.68f, 0.42f, 1f);
		case 26:
			return new Color(0.28f, 0.74f, 0.88f, 1f);
		case 27:
			return new Color(0.32f, 0.72f, 1f, 1f);
		case 28:
			return new Color(0.92f, 0.42f, 0.68f, 1f);
		case 29:
			return new Color(0.98f, 0.56f, 0.1f, 1f);
		default:
			return P_1;
		}
	}

	private void M0685(T0083 P_0, int P_1, int P_2, int P_3, int P_4, float P_5, float P_6, float P_7, float P_8, float P_9, float P_10, float P_11, string P_12, string P_13, float P_14, bool P_15)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected Obj, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Expected Obj, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Invalid comparison between Unknown and I4
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(P_2, 0, F0591.Length - 1);
		Color val = UiTheme.M0468(P_3);
		Color val2 = UiTheme.M0468(P_4);
		P_5 = Mathf.Clamp(P_5, 0.25f, 3f);
		P_6 = Mathf.Clamp(P_6, 0.15f, 1f);
		P_7 = Mathf.Clamp(P_7, 0.1f, 1f);
		P_8 = Mathf.Clamp(P_8, 0.1f, 2f);
		P_9 = Mathf.Clamp(P_9, 0.2f, 5f);
		P_11 = Mathf.Clamp(P_11, 0.2f, 5f);
		if (P_15 && F0593.ChamsReactiveKillGlow)
		{
			float killHeat = HitFeedback.KillHeat;
			if (killHeat > 0.001f)
			{
				P_5 *= 1f + killHeat * 1.45f;
				P_9 *= 1f + killHeat * 2.2f;
				P_8 *= 1f + killHeat * 0.65f;
			}
		}
		if (num == 9 && (string.IsNullOrEmpty(P_13) || string.Equals(P_13, "None", StringComparison.OrdinalIgnoreCase)))
		{
			P_13 = "FX_IridescentSheen";
		}
		Shader val3 = (M0646(num) ? (F0643 ?? F0646) : (F0646 ?? F0643));
		if ((Object)(object)P_0.F0729 == (Object)null || (Object)(object)P_0.F0729.shader != (Object)(object)val3)
		{
			if ((Object)(object)P_0.F0729 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0729);
			}
			P_0.F0729 = new Material(val3)
			{
				hideFlags = (HideFlags)61
			};
			P_0.F0762 = false;
			P_0.F0738 = false;
		}
		bool flag = P_1 == 7 && F0593.PlayerChamsAlwaysOnTop;
		bool flag2 = M0641(num) | flag;
		if (flag2)
		{
			Shader val4 = F0643 ?? F0646;
			if ((Object)(object)P_0.F0731 == (Object)null || (Object)(object)P_0.F0731.shader != (Object)(object)val4)
			{
				if ((Object)(object)P_0.F0731 != (Object)null)
				{
					Object.Destroy((Object)(object)P_0.F0731);
				}
				P_0.F0731 = new Material(val4)
				{
					hideFlags = (HideFlags)61
				};
				P_0.F0757 = false;
			}
		}
		else if ((Object)(object)P_0.F0731 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0731);
			P_0.F0731 = null;
			P_0.F0757 = false;
		}
		if (M0642(num))
		{
			Shader val5 = F0648 ?? F0643;
			if ((Object)(object)P_0.F0732 == (Object)null || (Object)(object)P_0.F0732.shader != (Object)(object)val5)
			{
				if ((Object)(object)P_0.F0732 != (Object)null)
				{
					Object.Destroy((Object)(object)P_0.F0732);
				}
				P_0.F0732 = new Material(val5)
				{
					hideFlags = (HideFlags)61
				};
				P_0.F0759 = false;
			}
		}
		else if ((Object)(object)P_0.F0732 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0732);
			P_0.F0732 = null;
			P_0.F0759 = false;
		}
		if (M0680(num, P_1))
		{
			Shader val6 = F0643 ?? F0648;
			if ((Object)(object)P_0.F0733 == (Object)null || (Object)(object)P_0.F0733.shader != (Object)(object)val6)
			{
				if ((Object)(object)P_0.F0733 != (Object)null)
				{
					Object.Destroy((Object)(object)P_0.F0733);
				}
				P_0.F0733 = new Material(val6)
				{
					hideFlags = (HideFlags)61
				};
				P_0.F0760 = false;
			}
		}
		else if ((Object)(object)P_0.F0733 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0733);
			P_0.F0733 = null;
			P_0.F0760 = false;
		}
		if ((P_1 == 0 || P_1 == 3 || P_1 == 7) && F0593.ChamsHairMode == 0 && !P_15)
		{
			Shader val7 = F0646 ?? F0643;
			if ((Object)(object)P_0.F0730 == (Object)null || (Object)(object)P_0.F0730.shader != (Object)(object)val7)
			{
				if ((Object)(object)P_0.F0730 != (Object)null)
				{
					Object.Destroy((Object)(object)P_0.F0730);
				}
				P_0.F0730 = new Material(val7)
				{
					hideFlags = (HideFlags)61
				};
				P_0.F0758 = false;
			}
		}
		else if ((Object)(object)P_0.F0730 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0730);
			P_0.F0730 = null;
			P_0.F0758 = false;
		}
		bool flag3 = num == 3 || num == 8 || num == 11 || num == 16 || P_6 < 0.96f;
		bool flag4 = (Object)(object)MainCamera.instance != (Object)null && (int)MainCamera.instance.actualRenderingPath == 3;
		bool flag5 = (flag4 & flag2) && !flag3;
		bool flag6 = !P_0.F0738 || P_0.F0739 != P_1 || P_0.F0740 != num || P_0.F0741 != F0593.ChamsHairMode || P_0.F0742 != P_3 || P_0.F0743 != P_4 || !Mathf.Approximately(P_0.F0744, P_5) || !Mathf.Approximately(P_0.F0745, P_6) || !Mathf.Approximately(P_0.F0746, P_7) || !Mathf.Approximately(P_0.F0747, P_8) || !Mathf.Approximately(P_0.F0748, P_9) || !Mathf.Approximately(P_0.F0749, P_10) || !Mathf.Approximately(P_0.F0750, P_11) || !string.Equals(P_0.F0751, P_12, StringComparison.Ordinal) || !string.Equals(P_0.F0752, P_13, StringComparison.Ordinal) || P_0.F0753 != F0593.ChamsSkinSheen || P_0.F0754 != flag || P_0.F0755 != F0593.CelToonGlobalOutline || P_0.F0756 != flag4;
		if ((Object)(object)P_0.F0730 != (Object)null && (flag6 || !P_0.F0758 || num == 5))
		{
			Material f = P_0.F0730;
			Color val8 = M0684(num, val, val2, P_3, P_14, P_9, P_1);
			Color val9 = val8 * 0.58f;
			val9.a = 1f;
			Color val10 = val8 * (0.78f * Mathf.Clamp(P_5, 0.5f, 2f));
			Color val11 = new Color(val10.r, val10.g, val10.b, 1f);
			bool flag7 = f.HasProperty("_EmissionMap") || f.HasProperty("_Metallic");
			Texture2D val12 = GraphicsDraw.White ?? Texture2D.whiteTexture;
			M0687(f, "_Color", val9);
			M0687(f, "_TintColor", val9);
			if (f.HasProperty("_EmissionColor"))
			{
				f.SetColor("_EmissionColor", val11);
			}
			if (!P_0.F0758 | flag6)
			{
				f.mainTexture = (Texture)(object)val12;
				if (flag7)
				{
					StandardShaderUtils.setModeToOpaque(f);
					f.SetOverrideTag("RenderType", "Opaque");
					if (f.HasProperty("_Metallic"))
					{
						f.SetFloat("_Metallic", 0.16f);
					}
					if (f.HasProperty("_Glossiness"))
					{
						f.SetFloat("_Glossiness", 0.52f);
					}
					if (f.HasProperty("_BumpMap"))
					{
						f.SetTexture("_BumpMap", (Texture)null);
					}
					f.DisableKeyword("_NORMALMAP");
					if (f.HasProperty("_EmissionMap"))
					{
						f.SetTexture("_EmissionMap", (Texture)(object)val12);
					}
					f.globalIlluminationFlags = (MaterialGlobalIlluminationFlags)1;
					f.EnableKeyword("_EMISSION");
					StandardShaderUtils.fixupEmission(f);
					if (val11.maxColorComponent >= 0.01f)
					{
						f.EnableKeyword("_EMISSION");
					}
				}
				else
				{
					f.SetInt("_ZWrite", 1);
					f.SetInt("_SrcBlend", 1);
					f.SetInt("_DstBlend", 0);
				}
				f.SetInt("_ZTest", 4);
				f.SetInt("_Cull", 0);
				f.renderQueue = ((P_1 == 7) ? 2036 : 2021);
				P_0.F0758 = true;
			}
		}
		if ((Object)(object)P_0.F0731 != (Object)null && (flag6 || !P_0.F0757 || num == 8 || num == 22))
		{
			Material f2 = P_0.F0731;
			Color val13 = val2;
			if (num == 8 || num == 22)
			{
				float num2 = 0.8f + 0.24f * Mathf.Sin(P_14 * 2.6f * P_9 + (float)P_1);
				if (num == 22 && P_4 == P_3)
				{
					val13 = new Color(0.68f, 0.18f, 1f, 1f);
				}
				val13 *= num2;
			}
			else if (num == 23 && P_4 == P_3)
			{
				val13 = new Color(0.95f, 0.1f, 0.22f, 1f);
			}
			else if (num == 10 && P_4 == P_3)
			{
				val13 = new Color(0.18f, 0.38f, 1f, 1f);
			}
			else if (num == 3 && P_4 == P_3)
			{
				val13 = Color.Lerp(val, new Color(0.55f, 0.9f, 1f, 1f), 0.35f);
			}
			float num3 = (flag ? 0.42f : 0.22f);
			float num4 = Mathf.Clamp(P_7 * (flag ? 0.94f : 0.88f), num3, 0.96f);
			Color val14 = new Color(Mathf.Clamp01(val13.r * 1.25f), Mathf.Clamp01(val13.g * 1.25f), Mathf.Clamp01(val13.b * 1.25f), num4);
			M0687(f2, "_Color", val14);
			M0687(f2, "_TintColor", val14);
			if (!P_0.F0757 | flag6)
			{
				M0688(f2);
				f2.SetInt("_ZWrite", 0);
				f2.SetInt("_ZTest", 5);
				f2.SetInt("_Cull", 2);
				f2.SetInt("_SrcBlend", 5);
				f2.SetInt("_DstBlend", 10);
				_003F val15 = f2;
				int renderQueue;
				if (flag3)
				{
					renderQueue = 3100 + P_1 * 2;
				}
				else
				{
					renderQueue = (flag5 ? (2502 + P_1) : (2460 + P_1));
				}
				((Material)val15).renderQueue = renderQueue;
				P_0.F0757 = true;
			}
		}
		if (flag6 || !P_0.F0762 || M0683(num, P_10))
		{
			Material f3 = P_0.F0729;
			M0686(P_0, f3, num, val, val2, P_3, P_4, P_5, P_6, P_8, P_9, P_10, P_11, P_12, P_14, P_1, flag6, flag4, flag2);
		}
		if ((Object)(object)P_0.F0732 != (Object)null)
		{
			if (!string.Equals(P_0.F0737, P_13, StringComparison.Ordinal))
			{
				P_0.F0737 = P_13;
				P_0.F0735 = M0660(P_13);
				P_0.F0759 = false;
			}
			Material f4 = P_0.F0732;
			_003F val16 = ((P_3 == 0) ? new Color(0.55f, 0.85f, 1f, 1f) : val);
			float num5 = 0.78f + 0.25f * Mathf.Sin(P_14 * 3.1f * P_9 + (float)P_1);
			Color val17 = (Color)val16 * (P_5 * P_8 * 0.78f * num5);
			val17.a = Mathf.Clamp(0.32f * P_8 + 0.18f, 0.16f, 0.68f);
			float num6 = P_11 * 1.15f;
			float num7 = ((Mathf.Abs(P_10) > 0.01f) ? (P_10 * 1.35f) : 0.22f);
			if (!P_0.F0759 | flag6)
			{
				f4.mainTexture = (Texture)(object)(((Object)(object)P_0.F0735 != (Object)null) ? P_0.F0735 : (GraphicsDraw.White ?? Texture2D.whiteTexture));
				f4.mainTextureScale = new Vector2(num6, num6);
				M0687(f4, "_RendererColor", Color.white);
				f4.SetInt("_ZWrite", 0);
				f4.SetInt("_ZTest", 4);
				f4.SetInt("_Cull", 2);
				f4.SetInt("_SrcBlend", 5);
				f4.SetInt("_DstBlend", 1);
				f4.renderQueue = ((P_1 == 7) ? 3160 : (3042 + P_1 * 4));
				P_0.F0759 = true;
			}
			f4.mainTextureOffset = M0640(num7, P_14);
			M0687(f4, "_Color", val17);
			M0687(f4, "_TintColor", val17 * 0.55f);
		}
		if ((Object)(object)P_0.F0733 != (Object)null)
		{
			Material f5 = P_0.F0733;
			bool flag8 = num == 18 || F0593.CelToonGlobalOutline;
			if (((!P_0.F0760 || P_0.F0761 != flag8) | flag6) || !flag8)
			{
				if ((!P_0.F0760 || P_0.F0761 != flag8) | flag6)
				{
					M0688(f5);
					if (flag8)
					{
						Color val18 = new Color(0.02f, 0.02f, 0.03f, 1f);
						M0687(f5, "_Color", val18);
						M0687(f5, "_TintColor", val18);
						f5.SetInt("_ZWrite", 0);
						f5.SetInt("_ZTest", 4);
						f5.SetInt("_Cull", 1);
						f5.SetInt("_SrcBlend", 1);
						f5.SetInt("_DstBlend", 0);
						_003F val19 = f5;
						int renderQueue2;
						if (flag3)
						{
							renderQueue2 = 3120 + P_1 * 2;
						}
						else if (flag5)
						{
							renderQueue2 = 2512 + P_1;
						}
						else if (flag2)
						{
							renderQueue2 = 2470 + P_1;
						}
						else
						{
							renderQueue2 = ((P_1 == 7) ? 2033 : 2018);
						}
						((Material)val19).renderQueue = renderQueue2;
					}
					else
					{
						f5.SetInt("_ZWrite", 0);
						f5.SetInt("_ZTest", ((num == 4 || num == 11) | flag) ? 8 : 4);
						f5.SetInt("_Cull", 1);
						f5.SetInt("_SrcBlend", 5);
						f5.SetInt("_DstBlend", 1);
						_003F val20 = f5;
						int renderQueue3;
						if (flag3)
						{
							renderQueue3 = 3120 + P_1 * 2;
						}
						else if (flag5)
						{
							renderQueue3 = 2512 + P_1;
						}
						else
						{
							renderQueue3 = (flag2 ? (2470 + P_1) : (3040 + P_1 * 4));
						}
						((Material)val20).renderQueue = renderQueue3;
					}
					P_0.F0761 = flag8;
					P_0.F0760 = true;
				}
				if (!flag8)
				{
					float num8 = 0.82f + 0.24f * Mathf.Sin(P_14 * 3.4f * P_9 + (float)P_1);
					Color val21;
					if (num == 5)
					{
						val21 = Color.HSVToRGB(Mathf.Repeat(P_14 * 0.22f * P_9 + (float)P_1 * 0.14f, 1f), 0.78f, 1f);
					}
					else if ((num == 11 || num == 25) && P_3 == 0)
					{
						val21 = new Color(0.14f, 0.92f, 1f, 1f);
					}
					else if ((num == 20 || num == 22) && P_3 == 0)
					{
						val21 = new Color(0.72f, 0.18f, 1f, 1f);
					}
					else if (num == 27 && P_3 == 0)
					{
						val21 = new Color(0.45f, 0.84f, 1f, 1f);
					}
					else
					{
						val21 = ((num != 29 || P_3 != 0) ? val : new Color(1f, 0.62f, 0.12f, 1f));
					}
					Color val22 = val21 * (P_5 * Mathf.Clamp(P_8, 0.35f, 2f) * num8 * 1.22f);
					val22.a = Mathf.Clamp(0.46f * P_8 + 0.26f, 0.3f, 0.94f);
					M0687(f5, "_Color", val22);
					M0687(f5, "_TintColor", val22);
				}
			}
		}
		if (flag6)
		{
			P_0.F0738 = true;
			P_0.F0739 = P_1;
			P_0.F0740 = num;
			P_0.F0741 = F0593.ChamsHairMode;
			P_0.F0742 = P_3;
			P_0.F0743 = P_4;
			P_0.F0744 = P_5;
			P_0.F0745 = P_6;
			P_0.F0746 = P_7;
			P_0.F0747 = P_8;
			P_0.F0748 = P_9;
			P_0.F0749 = P_10;
			P_0.F0750 = P_11;
			P_0.F0751 = P_12;
			P_0.F0752 = P_13;
			P_0.F0753 = F0593.ChamsSkinSheen;
			P_0.F0754 = flag;
			P_0.F0755 = F0593.CelToonGlobalOutline;
			P_0.F0756 = flag4;
		}
	}

	private void M0686(T0083 P_0, Material P_1, int P_2, Color P_3, Color P_4, int P_5, int P_6, float P_7, float P_8, float P_9, float P_10, float P_11, float P_12, string P_13, float P_14, int P_15, bool P_16, bool P_17, bool P_18)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Unknown result type (might be due to invalid IL or missing references)
		//IL_1015: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_109d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1148: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1033: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1199: Unknown result type (might be due to invalid IL or missing references)
		//IL_1186: Unknown result type (might be due to invalid IL or missing references)
		//IL_118b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1192: Unknown result type (might be due to invalid IL or missing references)
		//IL_124e: Unknown result type (might be due to invalid IL or missing references)
		//IL_123b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_1247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1038: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Unknown result type (might be due to invalid IL or missing references)
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_1050: Unknown result type (might be due to invalid IL or missing references)
		//IL_1055: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1253: Unknown result type (might be due to invalid IL or missing references)
		//IL_125f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_1266: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_133e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1357: Unknown result type (might be due to invalid IL or missing references)
		//IL_135c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_1105: Unknown result type (might be due to invalid IL or missing references)
		//IL_1112: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_140b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1412: Unknown result type (might be due to invalid IL or missing references)
		//IL_1419: Unknown result type (might be due to invalid IL or missing references)
		//IL_1425: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_182d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1834: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1844: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_180a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1811: Unknown result type (might be due to invalid IL or missing references)
		//IL_1826: Unknown result type (might be due to invalid IL or missing references)
		//IL_144a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1849: Unknown result type (might be due to invalid IL or missing references)
		//IL_175a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1767: Unknown result type (might be due to invalid IL or missing references)
		//IL_177a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1787: Unknown result type (might be due to invalid IL or missing references)
		//IL_179a: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_185d: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14db: Unknown result type (might be due to invalid IL or missing references)
		//IL_1926: Unknown result type (might be due to invalid IL or missing references)
		//IL_192d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1934: Unknown result type (might be due to invalid IL or missing references)
		//IL_193d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1922: Unknown result type (might be due to invalid IL or missing references)
		//IL_1708: Unknown result type (might be due to invalid IL or missing references)
		//IL_194d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1969: Unknown result type (might be due to invalid IL or missing references)
		//IL_1970: Expected I4, but got Unknown
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_1692: Unknown result type (might be due to invalid IL or missing references)
		//IL_1699: Expected I4, but got Unknown
		bool flag = P_1.HasProperty("_EmissionMap") || P_1.HasProperty("_Metallic");
		bool flag2 = P_2 == 3 || P_2 == 8 || P_2 == 11 || P_2 == 16;
		bool flag3 = flag2 || P_8 < 0.96f;
		bool flag4 = (!F0593.ChamsSkinSheen && M0643(P_2)) || P_2 == 5 || P_2 == 10 || P_2 == 12 || P_2 == 13 || P_2 == 15 || P_2 == 17 || P_2 == 20 || P_2 == 22 || P_2 == 27 || P_2 == 28 || P_2 == 29;
		Texture2D val = null;
		Texture2D val2 = null;
		float num = 0.65f;
		Vector2 val3 = Vector2.one;
		Vector2 val4 = Vector2.zero;
		Color val5 = P_3;
		Color val6 = P_3 * (0.42f * P_7);
		Color val7 = Color.white;
		float num2 = 0.24f;
		float num3 = 0.68f;
		if (M0643(P_2))
		{
			if (!string.Equals(P_0.F0736, P_13, StringComparison.Ordinal))
			{
				P_0.F0736 = P_13;
				P_0.F0734 = M0660(P_13);
			}
			val = (((Object)(object)P_0.F0734 != (Object)null) ? P_0.F0734 : GraphicsDraw.White);
			val3 = new Vector2(P_12, P_12);
			val4 = M0640(P_11, P_14);
			Color val8 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.68f));
			val7 = val8 * Mathf.Clamp(P_7 * 1.12f, 0.35f, 2.6f);
			if (F0593.ChamsSkinSheen)
			{
				val5 = val8 * (0.28f * P_7);
				val6 = val8 * (1.16f * P_7);
				num2 = 0.04f;
				num3 = 0.28f;
			}
			else
			{
				val5 = val8 * (0.15f * P_7);
				val6 = val8 * (1.22f * P_7);
				num2 = 0f;
				num3 = 0f;
			}
		}
		else
		{
			switch (P_2)
			{
			case 0:
				val5 = P_3 * 0.72f;
				val6 = P_3 * (0.94f * P_7);
				num2 = 0.18f;
				num3 = 0.62f;
				break;
			case 1:
			{
				val = M0671(1);
				val3 = new Vector2(P_12 * 1.15f, P_12 * 1.15f);
				val4 = M0640(P_11 * 0.35f, P_14);
				_003F val16 = ((P_5 == 0) ? new Color(0.86f, 0.9f, 0.98f, 1f) : Color.Lerp(P_3, Color.white, 0.16f));
				val5 = (Color)val16 * 0.88f;
				val6 = (Color)val16 * (0.78f * P_7);
				num2 = 0.9f;
				num3 = 0.95f;
				break;
			}
			case 2:
				val5 = P_3 * 0.78f;
				val6 = P_3 * (0.84f * P_7);
				num2 = 0.05f;
				num3 = 0.32f;
				break;
			case 3:
				val5 = P_3;
				val6 = Color.Lerp(P_3, Color.white, 0.22f) * (0.92f * P_7 * P_9);
				num2 = 0.18f;
				num3 = 0.96f;
				break;
			case 4:
				val5 = Color.Lerp(new Color(0.03f, 0.035f, 0.06f, 1f), P_3, 0.24f);
				val6 = P_3 * (0.42f * P_7);
				num2 = 0.42f;
				num3 = 0.86f;
				break;
			case 5:
				val = M0671(5);
				val3 = new Vector2(P_12 * 0.85f, P_12 * 0.85f);
				val4 = M0640(((Mathf.Abs(P_11) > 0.01f) ? P_11 : 0.28f) * P_10, P_14);
				val7 = Color.white * (1.14f * P_7);
				val5 = Color.white * (0.28f * P_7);
				val6 = Color.white * (1.14f * P_7);
				num2 = 0.1f;
				num3 = 0.45f;
				break;
			case 8:
			{
				float num11 = 0.88f + 0.14f * Mathf.Sin(P_14 * 2.8f * P_10 + (float)P_15);
				val5 = Color.Lerp(new Color(0.05f, 0.08f, 0.16f, 1f), P_3, 0.48f);
				val6 = P_3 * (0.94f * P_7 * P_9 * num11);
				num2 = 0.2f;
				num3 = 0.92f;
				break;
			}
			case 10:
			{
				val = M0671(10);
				val3 = new Vector2(P_12 * 0.95f, P_12 * 0.95f);
				val4 = M0640(0.06f * P_10, P_14);
				Color val29 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.36f));
				val7 = val29 * (1.15f * P_7);
				val5 = val29 * (0.24f * P_7);
				val6 = val29 * (1.16f * P_7);
				num2 = 0f;
				num3 = 0.12f;
				break;
			}
			case 11:
			{
				val = M0671(11);
				val3 = new Vector2(P_12 * 1.5f, P_12 * 1.5f);
				val4 = M0640(((Mathf.Abs(P_11) > 0.01f) ? P_11 : 0.22f) * P_10, P_14);
				float num5 = 0.8f + 0.22f * Mathf.Sin(P_14 * 5.8f * P_10 + (float)P_15 * 1.1f);
				_003F val10 = ((P_5 == 0) ? new Color(0.18f, 0.92f, 1f, 1f) : P_3);
				val5 = (Color)val10 * (0.48f * num5);
				val6 = (Color)val10 * (1.14f * P_7 * P_9 * num5);
				num2 = 0.15f;
				num3 = 0.9f;
				break;
			}
			case 12:
			{
				val = M0671(12);
				val3 = new Vector2(P_12 * 1.3f, P_12 * 1.3f);
				val4 = M0640((P_11 + 0.04f) * P_10, P_14);
				float num8 = 0.92f + 0.18f * Mathf.Sin(P_14 * 2.8f * P_10);
				Color val15 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.48f));
				val7 = val15 * (1.18f * P_7 * num8);
				val5 = val15 * (0.22f * P_7);
				val6 = val15 * (1.2f * P_7 * num8);
				num2 = 0.04f;
				num3 = 0.18f;
				break;
			}
			case 13:
			{
				val = M0671(13);
				val3 = new Vector2(P_12 * 1.45f, P_12 * 1.45f);
				val4 = M0640((P_11 + 0.28f) * P_10, P_14);
				Color val28 = ((P_5 == 0) ? Color.white : Color.Lerp(new Color(0.2f, 1f, 0.4f, 1f), P_3, 0.68f));
				val7 = val28 * (1.2f * P_7);
				val5 = val28 * (0.2f * P_7);
				val6 = val28 * (1.24f * P_7);
				num2 = 0f;
				num3 = 0.06f;
				break;
			}
			case 14:
			{
				val = M0671(14);
				val3 = new Vector2(P_12 * 0.9f, P_12 * 0.9f);
				val4 = M0640((P_11 + 0.06f) * P_10, P_14);
				_003F val19 = ((P_5 == 0) ? new Color(0.58f, 0.36f, 0.98f, 1f) : P_3);
				Color val20 = (Color)((P_6 == P_5) ? new Color(0.2f, 0.88f, 1f, 1f) : P_4);
				Color val21 = Color.Lerp((Color)val19, val20, 0.5f + 0.35f * Mathf.Sin(P_14 * 0.8f * P_10 + (float)P_15));
				val5 = val21 * 0.82f;
				val6 = val21 * (0.86f * P_7);
				num2 = 0.82f;
				num3 = 0.94f;
				break;
			}
			case 15:
			{
				val = M0671(15);
				bool flag5 = Mathf.Sin(P_14 * 23f * P_10 + (float)P_15) > 0.72f;
				float num13 = (flag5 ? Mathf.Repeat(Mathf.Sin(P_14 * 97f) * 0.38f, 1f) : 0f);
				val3 = new Vector2(P_12 * (flag5 ? 2.1f : 1.25f), P_12 * 1.25f);
				val4 = new Vector2(Mathf.Repeat((0f - P_14) * (P_11 + 0.35f) * P_10 + num13, 1f), 0f);
				Color val27;
				if (flag5)
				{
					val27 = Color.Lerp(new Color(1f, 0.18f, 0.78f, 1f), new Color(0.16f, 0.95f, 1f, 1f), Mathf.Repeat(P_14 * 11f, 1f));
				}
				else
				{
					val27 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.58f));
				}
				val7 = val27 * (flag5 ? (1.35f * P_7) : (1.16f * P_7));
				val5 = val27 * (0.24f * P_7);
				val6 = val27 * (flag5 ? (1.32f * P_7) : (1.16f * P_7));
				num2 = 0f;
				num3 = 0.08f;
				break;
			}
			case 16:
			{
				val = M0671(16);
				val2 = M0670();
				num = 0.55f;
				val3 = new Vector2(P_12 * 1.3f, P_12 * 1.3f);
				val4 = Vector2.zero;
				_003F val24 = ((P_5 == 0) ? new Color(0.75f, 0.93f, 1f, 1f) : Color.Lerp(Color.white, P_3, 0.6f));
				val5 = (Color)val24 * 0.85f;
				val6 = (Color)val24 * (0.9f * P_7 * P_9);
				num2 = 0.24f;
				num3 = 0.95f;
				break;
			}
			case 17:
			{
				val = M0671(17);
				val3 = new Vector2(P_12 * 1.2f, P_12 * 1.2f);
				val4 = M0640(P_11 + 0.04f, P_14);
				Color val18 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.5f));
				val7 = val18 * (1.18f * P_7);
				val5 = val18 * (0.24f * P_7);
				val6 = val18 * (1.2f * P_7);
				num2 = 0.04f;
				num3 = 0.2f;
				break;
			}
			case 18:
				val5 = P_3 * 0.78f;
				val6 = P_3 * (0.92f * P_7);
				num2 = 0.02f;
				num3 = 0.12f;
				break;
			case 19:
			{
				val = M0671(19);
				val3 = new Vector2(P_12 * 1.25f, P_12 * 1.25f);
				val4 = M0640(P_11 * 0.4f, P_14);
				Color val11 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.46f));
				val5 = val11 * (0.72f * P_7);
				val6 = val11 * (1.06f * P_7);
				num2 = 0.88f;
				num3 = 0.92f;
				break;
			}
			case 20:
			{
				val = M0671(20);
				val3 = new Vector2(P_12 * 1.2f, P_12 * 1.2f);
				val4 = M0640((P_11 + 0.05f) * P_10, P_14);
				float num6 = 0.92f + 0.2f * Mathf.Sin(P_14 * 2.6f * P_10 + (float)P_15);
				Color val12 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.58f));
				val7 = val12 * (1.2f * P_7 * num6);
				val5 = val12 * (0.22f * P_7);
				val6 = val12 * (1.22f * P_7 * num6);
				num2 = 0.12f;
				num3 = 0.55f;
				break;
			}
			case 21:
			{
				val = M0671(21);
				val2 = M0668();
				num = 0.75f;
				val3 = new Vector2(P_12 * 2f, P_12 * 2f);
				val4 = Vector2.zero;
				Color val26 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.62f));
				val5 = val26 * (0.7f * P_7);
				val6 = val26 * (1.02f * P_7);
				num2 = 0.62f;
				num3 = 0.82f;
				break;
			}
			case 22:
			{
				val = M0660("AbyssalVoidPlasma") ?? M0671(20);
				val3 = new Vector2(P_12 * 1.15f, P_12 * 1.15f);
				val4 = M0640((P_11 + 0.06f) * P_10, P_14);
				float num10 = 0.94f + 0.18f * Mathf.Sin(P_14 * 2.9f * P_10 + (float)P_15);
				Color val22 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.54f));
				val7 = val22 * (1.2f * P_7 * num10);
				val5 = val22 * (0.22f * P_7);
				val6 = val22 * (1.24f * P_7 * num10);
				num2 = 0.14f;
				num3 = 0.56f;
				break;
			}
			case 23:
			{
				val = M0660("RoninCrimsonSilk") ?? M0671(19);
				val3 = new Vector2(P_12 * 1.15f, P_12 * 1.15f);
				val4 = M0640((P_11 + 0.03f) * P_10, P_14);
				float num7 = 0.94f + 0.14f * Mathf.Sin(P_14 * 2.2f * P_10 + (float)P_15);
				Color val14 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.52f));
				val5 = val14 * (0.58f * P_7);
				val6 = val14 * (1.14f * P_7 * num7);
				num2 = 0.68f;
				num3 = 0.86f;
				break;
			}
			case 24:
			{
				val = M0660("ImperialEmeraldJade") ?? M0671(16);
				val2 = M0670();
				num = 0.42f;
				val3 = new Vector2(P_12 * 1.18f, P_12 * 1.18f);
				val4 = M0640(P_11 * 0.25f, P_14);
				Color val30 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.48f));
				val5 = val30 * (0.62f * P_7);
				val6 = val30 * (1.1f * P_7);
				num2 = 0.3f;
				num3 = 0.88f;
				break;
			}
			case 25:
			{
				val = M0660("CyberneticHexPulse") ?? M0671(11);
				val2 = M0669();
				num = 0.8f;
				val3 = new Vector2(P_12 * 1.35f, P_12 * 1.35f);
				val4 = M0640((P_11 + 0.1f) * P_10, P_14);
				float num12 = 0.92f + 0.18f * Mathf.Sin(P_14 * 3.6f * P_10 + (float)P_15);
				Color val25 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.58f));
				val5 = val25 * (0.48f * P_7);
				val6 = val25 * (1.16f * P_7 * num12);
				num2 = 0.56f;
				num3 = 0.84f;
				break;
			}
			case 26:
			{
				val = M0671(26);
				val2 = M0670();
				num = 0.65f;
				val3 = new Vector2(P_12 * 1.45f, P_12 * 1.45f);
				val4 = M0640(P_11 * 0.3f, P_14);
				Color val23 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.46f));
				val5 = val23 * (0.74f * P_7);
				val6 = val23 * (1.06f * P_7);
				num2 = 0.88f;
				num3 = 0.94f;
				break;
			}
			case 27:
			{
				val = M0671(27);
				val3 = new Vector2(P_12 * 1.25f, P_12 * 1.25f);
				val4 = M0640((P_11 + 0.22f) * P_10, P_14);
				float num9 = ((Mathf.Sin(P_14 * 17f * P_10 + (float)P_15) > 0.78f) ? 1.36f : 1.04f);
				Color val17 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.56f));
				val7 = val17 * (1.16f * P_7 * num9);
				val5 = val17 * (0.24f * P_7);
				val6 = val17 * (1.18f * P_7 * num9);
				num2 = 0.14f;
				num3 = 0.58f;
				break;
			}
			case 28:
			{
				val = M0671(28);
				val3 = new Vector2(P_12 * 1.25f, P_12 * 1.25f);
				val4 = new Vector2(Mathf.Repeat((0f - P_14) * (P_11 + 0.08f) * P_10, 1f), Mathf.Repeat(P_14 * 0.045f * P_10, 1f));
				Color val13 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.48f));
				val7 = val13 * (1.16f * P_7);
				val5 = val13 * (0.28f * P_7);
				val6 = val13 * (1.16f * P_7);
				num2 = 0.1f;
				num3 = 0.44f;
				break;
			}
			case 29:
			{
				val = M0671(29);
				val3 = new Vector2(P_12 * 1.2f, P_12 * 1.2f);
				val4 = M0640((P_11 + 0.1f) * P_10, P_14);
				float num4 = 0.94f + 0.18f * Mathf.Sin(P_14 * 3.2f * P_10 + (float)P_15);
				Color val9 = ((P_5 == 0) ? Color.white : Color.Lerp(Color.white, P_3, 0.46f));
				val7 = val9 * (1.2f * P_7 * num4);
				val5 = val9 * (0.24f * P_7);
				val6 = val9 * (1.24f * P_7 * num4);
				num2 = 0.08f;
				num3 = 0.34f;
				break;
			}
			}
		}
		float num14 = (val5.a = ((!flag3) ? 1f : (P_2 switch
		{
			16 => Mathf.Clamp(P_8 * 0.76f, 0.36f, 0.92f), 
			11 => Mathf.Clamp(P_8 * 0.56f, 0.28f, 0.76f), 
			8 => Mathf.Clamp(P_8 * 0.5f, 0.26f, 0.7f), 
			3 => Mathf.Clamp(P_8 * 0.48f, 0.24f, 0.68f), 
			_ => Mathf.Clamp(P_8, 0.2f, 0.95f), 
		})));
		if (flag3 && !flag2)
		{
			val6 *= Mathf.Clamp(num14 * 1.35f, 0.45f, 1f);
		}
		bool flag6 = M0646(P_2);
		bool flag7 = P_16 || !P_0.F0762 || P_0.F0763 != flag3 || P_0.F0764 != flag2 || P_0.F0765 != flag || P_0.F0766 != flag6 || (Object)(object)P_0.F0767 != (Object)(object)val2;
		Texture2D val31 = (((Object)(object)val != (Object)null) ? val : (GraphicsDraw.White ?? Texture2D.whiteTexture));
		if (flag7 || P_2 == 15)
		{
			P_1.mainTextureScale = val3;
		}
		P_1.mainTextureOffset = val4;
		CullMode val32 = (CullMode)((flag3 || (P_15 != 0 && P_15 != 1 && P_15 != 3 && P_15 != 7)) ? 2 : 0);
		if (flag && !flag6)
		{
			Color val33 = new Color(val6.r, val6.g, val6.b, 1f);
			M0687(P_1, "_Color", val5);
			if (P_1.HasProperty("_EmissionColor"))
			{
				P_1.SetColor("_EmissionColor", val33);
			}
			if (flag7)
			{
				P_1.mainTexture = (Texture)(object)val31;
				if (P_1.HasProperty("_Metallic"))
				{
					P_1.SetFloat("_Metallic", num2);
				}
				else if (P_1.HasProperty("_SpecColor"))
				{
					Color val34 = Color.Lerp(new Color(0.25f, 0.25f, 0.25f, 1f), P_3, 0.35f) * Mathf.Lerp(0.18f, 0.92f, num2);
					val34.a = 1f;
					P_1.SetColor("_SpecColor", val34);
				}
				if (P_1.HasProperty("_Glossiness"))
				{
					P_1.SetFloat("_Glossiness", num3);
				}
				if (P_1.HasProperty("_BumpMap"))
				{
					P_1.SetTexture("_BumpMap", (Texture)(object)val2);
					if ((Object)(object)val2 != (Object)null)
					{
						P_1.SetTextureScale("_BumpMap", val3);
						if (P_1.HasProperty("_BumpScale"))
						{
							P_1.SetFloat("_BumpScale", num);
						}
						P_1.EnableKeyword("_NORMALMAP");
					}
					else
					{
						P_1.DisableKeyword("_NORMALMAP");
					}
				}
				if (P_1.HasProperty("_SpecularHighlights"))
				{
					P_1.SetFloat("_SpecularHighlights", 1f);
				}
				if (P_1.HasProperty("_GlossyReflections"))
				{
					P_1.SetFloat("_GlossyReflections", 1f);
				}
				P_1.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
				P_1.DisableKeyword("_GLOSSYREFLECTIONS_OFF");
				if (flag3)
				{
					if (flag2)
					{
						StandardShaderUtils.setModeToTransparent(P_1);
					}
					else
					{
						StandardShaderUtils.setModeToFade(P_1);
					}
					P_1.renderQueue = ((P_15 == 7) ? 3145 : (3140 + P_15));
				}
				else
				{
					StandardShaderUtils.setModeToOpaque(P_1);
					P_1.SetOverrideTag("RenderType", "Opaque");
					_003F val35 = P_1;
					int renderQueue;
					if (P_17 & P_18)
					{
						renderQueue = 2522 + P_15;
					}
					else if (P_18)
					{
						renderQueue = 2480 + P_15;
					}
					else
					{
						renderQueue = ((P_15 == 7) ? 2035 : 2020);
					}
					((Material)val35).renderQueue = renderQueue;
				}
				if (P_1.HasProperty("_EmissionMap"))
				{
					P_1.SetTexture("_EmissionMap", (Texture)(object)val31);
					P_1.SetTextureScale("_EmissionMap", val3);
				}
				P_1.globalIlluminationFlags = (MaterialGlobalIlluminationFlags)1;
				P_1.EnableKeyword("_EMISSION");
				StandardShaderUtils.fixupEmission(P_1);
				if (val33.maxColorComponent >= 0.01f)
				{
					P_1.EnableKeyword("_EMISSION");
				}
				P_1.SetInt("_Cull", (int)val32);
				P_0.F0762 = true;
				P_0.F0763 = flag3;
				P_0.F0764 = flag2;
				P_0.F0765 = true;
				P_0.F0766 = false;
				P_0.F0767 = val2;
			}
			else if (val33.maxColorComponent >= 0.01f)
			{
				P_1.EnableKeyword("_EMISSION");
			}
			if (P_1.HasProperty("_EmissionMap"))
			{
				if (!flag7 && P_2 == 15)
				{
					P_1.SetTextureScale("_EmissionMap", val3);
				}
				P_1.SetTextureOffset("_EmissionMap", val4);
			}
			if ((Object)(object)val2 != (Object)null && P_1.HasProperty("_BumpMap"))
			{
				P_1.SetTextureOffset("_BumpMap", val4);
			}
			return;
		}
		Color val36;
		if (flag6)
		{
			float num15 = (flag3 ? Mathf.Clamp(num14, 0.24f, 0.92f) : 1f);
			val36 = new Color(Mathf.Clamp01(val5.r * 0.72f + val6.r * 0.55f), Mathf.Clamp01(val5.g * 0.72f + val6.g * 0.55f), Mathf.Clamp01(val5.b * 0.72f + val6.b * 0.55f), num15);
			if (flag7)
			{
				M0688(P_1);
			}
		}
		else
		{
			val36 = (flag4 ? new Color(val7.r, val7.g, val7.b, num14) : new Color(Mathf.Clamp01(val5.r + val6.r * 0.5f), Mathf.Clamp01(val5.g + val6.g * 0.5f), Mathf.Clamp01(val5.b + val6.b * 0.5f), num14));
			if (flag7)
			{
				P_1.mainTexture = (Texture)(object)val31;
			}
		}
		M0687(P_1, "_Color", val36);
		if (flag7)
		{
			P_1.SetInt("_ZWrite", (!flag3) ? 1 : 0);
			P_1.SetInt("_SrcBlend", (!flag3) ? 1 : 5);
			P_1.SetInt("_DstBlend", flag3 ? 10 : 0);
			_003F val37 = P_1;
			int renderQueue2;
			if (flag3)
			{
				renderQueue2 = ((P_15 == 7) ? 3145 : (3140 + P_15));
			}
			else if (P_17 & P_18)
			{
				renderQueue2 = 2522 + P_15;
			}
			else if (P_18)
			{
				renderQueue2 = 2480 + P_15;
			}
			else
			{
				renderQueue2 = ((P_15 == 7) ? 2035 : 2020);
			}
			((Material)val37).renderQueue = renderQueue2;
			P_0.F0762 = true;
			P_0.F0763 = flag3;
			P_0.F0764 = flag2;
			P_0.F0765 = false;
			P_0.F0766 = flag6;
			P_0.F0767 = null;
		}
		M0687(P_1, "_TintColor", (Color)(flag4 ? new Color(val7.r, val7.g, val7.b, num14) : val5));
		M0687(P_1, "_RendererColor", Color.white);
		P_1.SetInt("_ZTest", 4);
		P_1.SetInt("_Cull", (int)val32);
	}

	private static void M0687(Material P_0, string P_1, Color P_2)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 != (Object)null && P_0.HasProperty(P_1))
		{
			P_0.SetColor(P_1, P_2);
		}
	}

	private static void M0688(Material P_0)
	{
		if ((Object)(object)P_0 != (Object)null && P_0.HasProperty("_MainTex"))
		{
			P_0.mainTexture = null;
		}
	}

	private static bool M0689()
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
		UseableGun val = (UseableGun)((obj is UseableGun) ? obj : null);
		if (val != null)
		{
			return val.isAiming;
		}
		return false;
	}

	private static Mesh M0690(Renderer P_0)
	{
		SkinnedMeshRenderer val = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
		if (val != null)
		{
			return val.sharedMesh;
		}
		MeshFilter val2 = (((Object)(object)P_0 != (Object)null) ? ((Component)P_0).GetComponent<MeshFilter>() : null);
		if (!((Object)(object)val2 != (Object)null))
		{
			return null;
		}
		return val2.sharedMesh;
	}

	private static bool M0691(Transform P_0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		Vector3 lossyScale = P_0.lossyScale;
		return lossyScale.x * lossyScale.y * lossyScale.z < 0f;
	}

	private static bool M0692(Renderer P_0, Player P_1 = null)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		Transform val = ((Component)P_0).transform;
		for (int i = 0; i < 5; i++)
		{
			if (!((Object)(object)val != (Object)null))
			{
				break;
			}
			if (!((Object)(object)P_1 == (Object)null) && !((Object)(object)val != (Object)(object)((Component)P_1).transform))
			{
				break;
			}
			if ((Object)(object)P_1 != (Object)null && (Object)(object)P_1.clothing != (Object)null)
			{
				HumanClothes thirdClothes = P_1.clothing.thirdClothes;
				if ((Object)(object)thirdClothes != (Object)null && ((Object)(object)val == (Object)(object)thirdClothes.hairModel || (Object)(object)val == (Object)(object)thirdClothes.beardModel))
				{
					return true;
				}
				HumanClothes characterClothes = P_1.clothing.characterClothes;
				if ((Object)(object)characterClothes != (Object)null && ((Object)(object)val == (Object)(object)characterClothes.hairModel || (Object)(object)val == (Object)(object)characterClothes.beardModel))
				{
					return true;
				}
				HumanClothes firstClothes = P_1.clothing.firstClothes;
				if ((Object)(object)firstClothes != (Object)null && ((Object)(object)val == (Object)(object)firstClothes.hairModel || (Object)(object)val == (Object)(object)firstClothes.beardModel))
				{
					return true;
				}
			}
			string text = ((Object)val).name ?? "";
			if (string.Equals(text, "Hair", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Beard", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Hair_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("Beard_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ExtraHair", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			val = val.parent;
		}
		string text2 = ((Object)P_0).name ?? "";
		if (text2.IndexOf("Hair", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text2.IndexOf("Beard", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private bool M0693(Renderer P_0, int P_1, bool P_2 = false, Player P_3 = null)
	{
		if ((Object)(object)P_0 == (Object)null || !P_0.enabled || !((Component)P_0).gameObject.activeInHierarchy)
		{
			return true;
		}
		if (((Object)((Component)P_0).gameObject).name == "__thojyy_chams_fx")
		{
			return true;
		}
		if (!(P_0 is MeshRenderer) && !(P_0 is SkinnedMeshRenderer))
		{
			return true;
		}
		if (!P_2 && (P_1 == 0 || P_1 == 3 || P_1 == 7) && F0593.ChamsHairMode == 2 && M0692(P_0, P_3))
		{
			return true;
		}
		Transform val = ((Component)P_0).transform;
		for (int i = 0; i < 5; i++)
		{
			if (!((Object)(object)val != (Object)null))
			{
				break;
			}
			string name = ((Object)val).name;
			if (name == "__thojyy_charm_anchor" || name == "__thojyy_stattrak")
			{
				return true;
			}
			val = val.parent;
		}
		bool flag = (P_1 == 2) | P_2;
		if (flag && F0593.GunChamsSkipOptics && M0714(P_0))
		{
			return true;
		}
		string text = ((Object)P_0).name ?? "";
		string text2 = ((Object)((Component)P_0).gameObject).name ?? "";
		for (int j = 0; j < F0592.Length; j++)
		{
			string text3 = F0592[j];
			if (flag)
			{
				switch (text3)
				{
				case "Clip":
				case "Muzzle":
				case "Laser":
				case "Flash":
				{
					Mesh val2 = M0690(P_0);
					if ((Object)(object)val2 == (Object)null || val2.vertexCount > 8)
					{
						continue;
					}
					break;
				}
				}
			}
			if (text.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		if (P_1 == 0 || P_1 == 1 || P_1 == 3 || P_1 == 7)
		{
			Mesh val3 = M0690(P_0);
			if ((Object)(object)val3 != (Object)null && val3.vertexCount <= 6)
			{
				return true;
			}
			if (F0594.TryGetValue(((Object)P_0).GetInstanceID(), out var value) && value.F0683 != null)
			{
				Material[] f = value.F0683;
				if (f.Length == 1)
				{
					Material val4 = f[0];
					if ((Object)(object)val4 != (Object)null)
					{
						string text4 = ((Object)val4).name ?? "";
						if (text4.IndexOf("Face", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("Decal", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
				}
			}
			else
			{
				Material sharedMaterial = P_0.sharedMaterial;
				if ((Object)(object)sharedMaterial != (Object)null)
				{
					string text5 = ((Object)sharedMaterial).name ?? "";
					if (text5.IndexOf("Face", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("Decal", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						F0673.Clear();
						P_0.GetSharedMaterials(F0673);
						if (F0673.Count == 1)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void M0694()
	{
		for (int num = F0638.Count - 1; num >= 0; num--)
		{
			T0082 t = F0638[num];
			Renderer val = t?.F0682;
			if ((Object)(object)val == (Object)null || !F0593.ChamsEnabled[t.F0694] || !val.enabled || !((Component)val).gameObject.activeInHierarchy)
			{
				if (t != null)
				{
					if ((Object)(object)t.F0706 != (Object)null)
					{
						t.F0706.enabled = false;
					}
					if ((Object)(object)t.F0711 != (Object)null)
					{
						t.F0711.enabled = false;
					}
					if ((Object)(object)t.F0716 != (Object)null)
					{
						t.F0716.enabled = false;
					}
					if ((Object)(object)val == (Object)null || !F0593.ChamsEnabled[t.F0694])
					{
						M0732(t);
					}
				}
				if ((Object)(object)val != (Object)null && !F0593.ChamsEnabled[t.F0694])
				{
					F0594.Remove(((Object)val).GetInstanceID());
				}
				F0638.RemoveAt(num);
			}
			else
			{
				bool flag = val.enabled && ((Component)val).gameObject.activeInHierarchy;
				if ((Object)(object)t.F0706 != (Object)null && t.F0706.enabled != flag)
				{
					t.F0706.enabled = flag;
				}
				if ((Object)(object)t.F0711 != (Object)null && t.F0711.enabled != flag)
				{
					t.F0711.enabled = flag;
				}
				if ((Object)(object)t.F0716 != (Object)null && t.F0716.enabled != flag)
				{
					t.F0716.enabled = flag;
				}
				if ((Object)(object)t.F0722 != (Object)null && t.F0721 != null && (Object)(object)val.sharedMaterial != (Object)(object)t.F0722)
				{
					val.sharedMaterials = t.F0721;
				}
			}
		}
	}

	private void M0695(bool P_0 = false)
	{
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)((Component)localPlayer).transform == (Object)null)
		{
			return;
		}
		if (F0593.ChamsEnabled[1])
		{
			Transform val = (((Object)(object)localPlayer.first != (Object)null) ? localPlayer.first : ((Component)localPlayer).transform);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				object obj = F0651?.GetValue(localPlayer.animator);
				Renderer val2 = (Renderer)((obj is Renderer) ? obj : null);
				if (val2 != null && !M0693(val2, 1, false, localPlayer))
				{
					M0734(val2, 1, null, null, null, false, false, localPlayer, val);
				}
				if ((Object)(object)localPlayer.animator.firstSkeleton != (Object)null)
				{
					M0698(localPlayer.animator.firstSkeleton, localPlayer, 1, true, false, val);
				}
				object obj2 = F0650?.GetValue(localPlayer.animator);
				Transform val3 = (Transform)((obj2 is Transform) ? obj2 : null);
				if (val3 != null && (Object)(object)val3 != (Object)null)
				{
					M0698(val3, localPlayer, 1, true, false, val);
				}
				Transform val4 = ((Component)localPlayer.animator).transform.Find("First_Arms");
				if ((Object)(object)val4 != (Object)null)
				{
					M0698(val4, localPlayer, 1, false, false, val4);
				}
			}
			if ((Object)(object)localPlayer.first != (Object)null)
			{
				M0698(localPlayer.first, localPlayer, 1, true, false, localPlayer.first);
			}
			if ((Object)(object)localPlayer.clothing != (Object)null && (Object)(object)localPlayer.clothing.firstClothes != (Object)null)
			{
				M0697(localPlayer.clothing.firstClothes, 1, localPlayer, val);
			}
		}
		if (F0593.ChamsEnabled[2] && (Object)(object)localPlayer.equipment != (Object)null)
		{
			if (localPlayer.equipment.HasValidUseable)
			{
				if ((Object)(object)localPlayer.equipment.firstModel != (Object)null)
				{
					M0707(localPlayer.equipment.firstModel, 2, false, F0593.GunChamsSkipOptics, null, null, null, false, false, null, localPlayer.equipment.firstModel);
				}
				if ((Object)(object)localPlayer.equipment.thirdModel != (Object)null)
				{
					M0707(localPlayer.equipment.thirdModel, 2, false, F0593.GunChamsSkipOptics, null, null, null, false, false, null, localPlayer.equipment.thirdModel);
				}
				if ((Object)(object)localPlayer.equipment.characterModel != (Object)null)
				{
					M0707(localPlayer.equipment.characterModel, 2, false, F0593.GunChamsSkipOptics, null, null, null, false, false, null, localPlayer.equipment.characterModel);
				}
			}
			if (F0593.GunChamsIncludeHolstered)
			{
				M0696(localPlayer.equipment.thirdPrimaryLargeGunSlot, 2);
				M0696(localPlayer.equipment.thirdPrimarySmallGunSlot, 2);
				M0696(localPlayer.equipment.thirdSecondaryGunSlot, 2);
				M0696(localPlayer.equipment.thirdPrimaryMeleeSlot, 2);
				M0696(localPlayer.equipment.thirdSecondaryMeleeSlot, 2);
				M0696(localPlayer.equipment.characterPrimaryLargeGunSlot, 2);
				M0696(localPlayer.equipment.characterPrimarySmallGunSlot, 2);
				M0696(localPlayer.equipment.characterSecondaryGunSlot, 2);
				M0696(localPlayer.equipment.characterPrimaryMeleeSlot, 2);
				M0696(localPlayer.equipment.characterSecondaryMeleeSlot, 2);
			}
		}
		if (F0593.ChamsEnabled[3])
		{
			bool flag = F0593.ChamsEnabled[2];
			Transform transform = ((Component)localPlayer).transform;
			Transform val5 = (((Object)(object)localPlayer.character != (Object)null) ? localPlayer.character : ((Component)localPlayer).transform);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				object obj3 = F0652?.GetValue(localPlayer.animator);
				Renderer val6 = (Renderer)((obj3 is Renderer) ? obj3 : null);
				if (val6 != null && !M0693(val6, 3, false, localPlayer))
				{
					M0734(val6, 3, null, null, null, false, false, localPlayer, transform);
				}
				object obj4 = F0653?.GetValue(localPlayer.animator);
				Renderer val7 = (Renderer)((obj4 is Renderer) ? obj4 : null);
				if (val7 != null && !M0693(val7, 3, false, localPlayer))
				{
					M0734(val7, 3, null, null, null, false, false, localPlayer, val5);
				}
				if ((Object)(object)localPlayer.animator.thirdSkeleton != (Object)null)
				{
					M0698(localPlayer.animator.thirdSkeleton, localPlayer, 3, flag, false, transform);
				}
			}
			if ((Object)(object)localPlayer.third != (Object)null)
			{
				M0698(localPlayer.third, localPlayer, 3, flag, false, transform);
			}
			if ((Object)(object)localPlayer.character != (Object)null)
			{
				M0698(localPlayer.character, localPlayer, 3, flag, false, val5);
			}
			if ((Object)(object)localPlayer.clothing != (Object)null)
			{
				if ((Object)(object)localPlayer.clothing.thirdClothes != (Object)null)
				{
					M0697(localPlayer.clothing.thirdClothes, 3, localPlayer, transform);
				}
				if ((Object)(object)localPlayer.clothing.characterClothes != (Object)null)
				{
					M0697(localPlayer.clothing.characterClothes, 3, localPlayer, val5);
				}
			}
		}
		if (!P_0)
		{
			return;
		}
		F0638.Clear();
		foreach (T0082 value in F0594.Values)
		{
			if ((value.F0694 == 1 || value.F0694 == 2 || value.F0694 == 3) && (Object)(object)value.F0682 != (Object)null)
			{
				F0638.Add(value);
			}
		}
	}

	private void M0696(Transform P_0, int P_1)
	{
		if ((Object)(object)P_0 == (Object)null || P_0.childCount <= 0)
		{
			return;
		}
		for (int i = 0; i < P_0.childCount; i++)
		{
			Transform child = P_0.GetChild(i);
			if (!((Object)(object)child == (Object)null) && ((Component)child).gameObject.activeInHierarchy)
			{
				M0707(child, P_1, false, F0593.GunChamsSkipOptics, null, null, null, false, true, null, child);
			}
		}
	}

	private void M0697(HumanClothes P_0, int P_1, Player P_2 = null, Transform P_3 = null)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		Transform val;
		if ((Object)(object)P_3 != (Object)null)
		{
			val = P_3;
		}
		else
		{
			val = (((Object)(object)P_2 != (Object)null) ? ((Component)P_2).transform : ((Component)P_0).transform);
		}
		if (F0649 != null)
		{
			object value = F0649.GetValue(P_0);
			if (value is SkinnedMeshRenderer[] array)
			{
				foreach (SkinnedMeshRenderer val2 in array)
				{
					if (!M0693((Renderer)(object)val2, P_1, false, P_2))
					{
						M0734((Renderer)(object)val2, P_1, null, null, null, false, false, P_2, val);
					}
				}
			}
			else if (value is IList list)
			{
				for (int j = 0; j < list.Count; j++)
				{
					object obj = list[j];
					Renderer val3 = (Renderer)((obj is Renderer) ? obj : null);
					if (val3 != null && !M0693(val3, P_1, false, P_2))
					{
						M0734(val3, P_1, null, null, null, false, false, P_2, val);
					}
				}
			}
		}
		M0707(P_0.hatModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.backpackModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.vestModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.maskModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.glassesModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.hairModel, P_1, false, false, null, null, null, false, false, P_2, val);
		M0707(P_0.beardModel, P_1, false, false, null, null, null, false, false, P_2, val);
		F0671.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F0671);
		for (int k = 0; k < F0671.Count; k++)
		{
			Renderer val4 = F0671[k];
			Transform val5 = ((!M0702(((Component)val4).transform, P_2) && (Object)(object)P_2 != (Object)null) ? M0701(((Component)val4).transform, P_2) : null);
			if (!M0693(val4, P_1, (Object)(object)val5 != (Object)null, P_2) && (!((Object)(object)P_2 != (Object)null) || !F0593.ChamsEnabled[2] || !((Object)(object)val5 != (Object)null)))
			{
				Transform val6 = (((Object)(object)val5 != (Object)null) ? val5 : val);
				M0734(val4, P_1, null, null, null, false, false, P_2, val6);
			}
		}
	}

	private void M0698(Transform P_0, Player P_1, int P_2, bool P_3, bool P_4, Transform P_5 = null)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		Transform val;
		if ((Object)(object)P_5 != (Object)null)
		{
			val = P_5;
		}
		else
		{
			val = (((Object)(object)P_1 != (Object)null) ? ((Component)P_1).transform : P_0);
		}
		F0670.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F0670);
		for (int i = 0; i < F0670.Count; i++)
		{
			Renderer val2 = F0670[i];
			Transform val3 = ((!M0702(((Component)val2).transform, P_1)) ? M0701(((Component)val2).transform, P_1) : null);
			if ((!P_3 || (!((Object)(object)val3 != (Object)null) && !M0699(((Component)val2).transform, P_1))) && !M0693(val2, P_2, (Object)(object)val3 != (Object)null, P_1) && (!P_4 || !M0714(val2)))
			{
				Transform val4 = (((Object)(object)val3 != (Object)null) ? val3 : val);
				M0734(val2, P_2, null, null, null, false, false, P_1, val4);
			}
		}
	}

	private static bool M0699(Transform P_0, Player P_1)
	{
		if (!((Object)(object)M0701(P_0, P_1) != (Object)null))
		{
			return M0700(P_0, P_1);
		}
		return true;
	}

	private static bool M0700(Transform P_0, Player P_1)
	{
		while ((Object)(object)P_0 != (Object)null && ((Object)(object)P_1 == (Object)null || (Object)(object)P_0 != (Object)(object)((Component)P_1).transform))
		{
			string name = ((Object)P_0).name;
			if (name.IndexOf("Hook", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Item", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			P_0 = P_0.parent;
		}
		return false;
	}

	private static Transform M0701(Transform P_0, Player P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		if (M0702(P_0, P_1))
		{
			return null;
		}
		PlayerEquipment val = (((Object)(object)P_1 != (Object)null) ? P_1.equipment : null);
		Transform val2 = P_0;
		Transform val3 = P_0;
		while ((Object)(object)val2 != (Object)null && ((Object)(object)P_1 == (Object)null || (Object)(object)val2 != (Object)(object)((Component)P_1).transform))
		{
			if ((Object)(object)val != (Object)null)
			{
				if ((Object)(object)val2 == (Object)(object)val.firstModel || (Object)(object)val2 == (Object)(object)val.thirdModel || (Object)(object)val2 == (Object)(object)val.characterModel)
				{
					return val2;
				}
				Transform parent = val2.parent;
				if ((Object)(object)parent != (Object)null && ((Object)(object)parent == (Object)(object)val.thirdPrimaryLargeGunSlot || (Object)(object)parent == (Object)(object)val.thirdPrimarySmallGunSlot || (Object)(object)parent == (Object)(object)val.thirdSecondaryGunSlot || (Object)(object)parent == (Object)(object)val.thirdPrimaryMeleeSlot || (Object)(object)parent == (Object)(object)val.thirdSecondaryMeleeSlot || (Object)(object)parent == (Object)(object)val.characterPrimaryLargeGunSlot || (Object)(object)parent == (Object)(object)val.characterPrimarySmallGunSlot || (Object)(object)parent == (Object)(object)val.characterSecondaryGunSlot || (Object)(object)parent == (Object)(object)val.characterPrimaryMeleeSlot || (Object)(object)parent == (Object)(object)val.characterSecondaryMeleeSlot || (Object)(object)parent == (Object)(object)val.firstLeftHook || (Object)(object)parent == (Object)(object)val.firstRightHook || (Object)(object)parent == (Object)(object)val.thirdLeftHook || (Object)(object)parent == (Object)(object)val.thirdRightHook || (Object)(object)parent == (Object)(object)val.characterLeftHook || (Object)(object)parent == (Object)(object)val.characterRightHook))
				{
					return val2;
				}
			}
			if ((Object)(object)((Component)val2).GetComponent<UseableGun>() != (Object)null || (Object)(object)((Component)val2).GetComponent<Attachments>() != (Object)null)
			{
				return val2;
			}
			switch (((Object)val2).name ?? "")
			{
			case "Right_Hook":
			case "Left_Hook":
			case "Spine_Hook":
			case "Primary_Large_Gun":
			case "Primary_Small_Gun":
			case "Secondary_Gun":
			case "Primary_Melee":
			case "Secondary_Melee":
				if (!((Object)(object)val3 != (Object)(object)val2))
				{
					return val2;
				}
				return val3;
			}
			val3 = val2;
			val2 = val2.parent;
		}
		return null;
	}

	private static bool M0702(Transform P_0, Player P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		Transform val = P_0;
		while ((Object)(object)val != (Object)null && ((Object)(object)P_1 == (Object)null || (Object)(object)val != (Object)(object)((Component)P_1).transform))
		{
			if ((Object)(object)P_1 != (Object)null && (Object)(object)P_1.clothing != (Object)null)
			{
				HumanClothes thirdClothes = P_1.clothing.thirdClothes;
				if ((Object)(object)thirdClothes != (Object)null && ((Object)(object)val == (Object)(object)thirdClothes.hatModel || (Object)(object)val == (Object)(object)thirdClothes.backpackModel || (Object)(object)val == (Object)(object)thirdClothes.vestModel || (Object)(object)val == (Object)(object)thirdClothes.maskModel || (Object)(object)val == (Object)(object)thirdClothes.glassesModel || (Object)(object)val == (Object)(object)thirdClothes.hairModel || (Object)(object)val == (Object)(object)thirdClothes.beardModel))
				{
					return true;
				}
				HumanClothes characterClothes = P_1.clothing.characterClothes;
				if ((Object)(object)characterClothes != (Object)null && ((Object)(object)val == (Object)(object)characterClothes.hatModel || (Object)(object)val == (Object)(object)characterClothes.backpackModel || (Object)(object)val == (Object)(object)characterClothes.vestModel || (Object)(object)val == (Object)(object)characterClothes.maskModel || (Object)(object)val == (Object)(object)characterClothes.glassesModel || (Object)(object)val == (Object)(object)characterClothes.hairModel || (Object)(object)val == (Object)(object)characterClothes.beardModel))
				{
					return true;
				}
				HumanClothes firstClothes = P_1.clothing.firstClothes;
				if ((Object)(object)firstClothes != (Object)null && ((Object)(object)val == (Object)(object)firstClothes.hatModel || (Object)(object)val == (Object)(object)firstClothes.backpackModel || (Object)(object)val == (Object)(object)firstClothes.vestModel || (Object)(object)val == (Object)(object)firstClothes.maskModel || (Object)(object)val == (Object)(object)firstClothes.glassesModel || (Object)(object)firstClothes.hairModel == (Object)(object)val || (Object)(object)val == (Object)(object)firstClothes.beardModel))
				{
					return true;
				}
			}
			switch (((Object)val).name ?? "")
			{
			case "Backpack":
			case "Vest":
			case "Hat":
			case "Mask":
			case "Glasses":
			case "Hair":
			case "Beard":
				return true;
			}
			val = val.parent;
		}
		return false;
	}

	private void M0703()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		Vector3 val = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : Vector3.zero);
		int num = F0665 << 2;
		Vector3 val4;
		if (F0593.ChamsEnabled[0] && ZombieManager.regions != null)
		{
			float num2 = F0593.ZombieMaxDistance * F0593.ZombieMaxDistance;
			bool flag = M0680(F0593.ChamsMode[0], 0);
			for (int i = 0; i < ZombieManager.regions.Length; i++)
			{
				ZombieRegion val2 = ZombieManager.regions[i];
				if (((val2 != null) ? val2.zombies : null) == null)
				{
					continue;
				}
				for (int j = 0; j < val2.zombies.Count; j++)
				{
					Zombie val3 = val2.zombies[j];
					if ((Object)(object)val3 == (Object)null || val3.isDead || (Object)(object)((Component)val3).transform == (Object)null)
					{
						continue;
					}
					float num3;
					if (!((Object)(object)instance != (Object)null))
					{
						num3 = 0f;
					}
					else
					{
						val4 = ((Component)val3).transform.position - val;
						num3 = val4.sqrMagnitude;
					}
					float num4 = num3;
					if (!((Object)(object)instance != (Object)null) || !(num4 > num2))
					{
						int instanceID = ((Object)val3).GetInstanceID();
						int num5 = num | ((flag && num4 <= 1764f) ? 1 : 0);
						if (!F0666.TryGetValue(instanceID, out var value) || value != num5)
						{
							M0707(((Component)val3).transform, 0, false, false, val3);
							F0666[instanceID] = num5;
						}
					}
				}
			}
		}
		if (F0593.ChamsEnabled[4] && AnimalManager.animals != null)
		{
			float num6 = F0593.AnimalMaxDistance * F0593.AnimalMaxDistance;
			bool flag2 = M0680(F0593.ChamsMode[4], 4);
			for (int k = 0; k < AnimalManager.animals.Count; k++)
			{
				Animal val5 = AnimalManager.animals[k];
				if ((Object)(object)val5 == (Object)null || val5.isDead || (Object)(object)((Component)val5).transform == (Object)null)
				{
					continue;
				}
				float num7;
				if (!((Object)(object)instance != (Object)null))
				{
					num7 = 0f;
				}
				else
				{
					val4 = ((Component)val5).transform.position - val;
					num7 = val4.sqrMagnitude;
				}
				float num8 = num7;
				if (!((Object)(object)instance != (Object)null) || !(num8 > num6))
				{
					int instanceID2 = ((Object)val5).GetInstanceID();
					int num9 = num | ((flag2 && num8 <= 1764f) ? 1 : 0);
					if (!F0666.TryGetValue(instanceID2, out var value2) || value2 != num9)
					{
						M0707(((Component)val5).transform, 4, false, false, null, val5);
						F0666[instanceID2] = num9;
					}
				}
			}
		}
		if (F0593.ChamsEnabled[5] && VehicleManager.vehicles != null)
		{
			float num10 = F0593.VehicleMaxDistance * F0593.VehicleMaxDistance;
			bool flag3 = M0680(F0593.ChamsMode[5], 5);
			for (int l = 0; l < VehicleManager.vehicles.Count; l++)
			{
				InteractableVehicle val6 = VehicleManager.vehicles[l];
				if ((Object)(object)val6 == (Object)null || val6.isExploded || (Object)(object)((Component)val6).transform == (Object)null)
				{
					continue;
				}
				float num11;
				if (!((Object)(object)instance != (Object)null))
				{
					num11 = 0f;
				}
				else
				{
					val4 = ((Component)val6).transform.position - val;
					num11 = val4.sqrMagnitude;
				}
				float num12 = num11;
				if (!((Object)(object)instance != (Object)null) || !(num12 > num10))
				{
					int instanceID3 = ((Object)val6).GetInstanceID();
					int num13 = num | ((flag3 && num12 <= 1764f) ? 1 : 0);
					if (!F0666.TryGetValue(instanceID3, out var value3) || value3 != num13)
					{
						M0707(((Component)val6).transform, 5, false, false, null, null, val6);
						F0666[instanceID3] = num13;
					}
				}
			}
		}
		if (F0593.ChamsEnabled[6] && ItemManager.regions != null && (Object)(object)Player.LocalPlayer != (Object)null)
		{
			Vector3 position = ((Component)Player.LocalPlayer).transform.position;
			ItemRegion[,] regions = ItemManager.regions;
			int length = regions.GetLength(0);
			int length2 = regions.GetLength(1);
			float num14 = Mathf.Max(60f, F0593.ItemMaxDistance) * Mathf.Max(60f, F0593.ItemMaxDistance);
			bool flag4 = M0680(F0593.ChamsMode[6], 6);
			PlayerInfoEsp.WorldToRegion(position, length, length2, 2, out var num15, out var num16, out var num17, out var num18);
			for (int m = num15; m <= num16; m++)
			{
				for (int n = num17; n <= num18; n++)
				{
					ItemRegion val7 = regions[m, n];
					if (((val7 != null) ? val7.drops : null) == null)
					{
						continue;
					}
					for (int num19 = 0; num19 < val7.drops.Count; num19++)
					{
						ItemDrop val8 = val7.drops[num19];
						if ((Object)(object)((val8 != null) ? val8.model : null) == (Object)null)
						{
							continue;
						}
						val4 = val8.model.position - position;
						float sqrMagnitude = val4.sqrMagnitude;
						if (!(sqrMagnitude > num14))
						{
							int instanceID4 = ((Object)val8.model).GetInstanceID();
							int num20 = num | ((flag4 && sqrMagnitude <= 1764f) ? 1 : 0);
							if (!F0666.TryGetValue(instanceID4, out var value4) || value4 != num20)
							{
								M0707(val8.model, 6, false, false);
								F0666[instanceID4] = num20;
							}
						}
					}
				}
			}
		}
		if (!F0593.ChamsEnabled[7] || Provider.clients == null || !((Object)(object)Player.LocalPlayer != (Object)null))
		{
			return;
		}
		float num21 = F0593.PlayerMaxDistance * F0593.PlayerMaxDistance;
		bool flag5 = M0680(F0593.ChamsMode[7], 7);
		Material f = F0599[7].F0729;
		int num22 = Time.frameCount & 0xF;
		for (int num23 = 0; num23 < Provider.clients.Count; num23++)
		{
			SteamPlayer val9 = Provider.clients[num23];
			if ((Object)(object)((val9 != null) ? val9.player : null) == (Object)null || (Object)(object)val9.player == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val9.player).transform == (Object)null)
			{
				continue;
			}
			int instanceID5 = ((Object)val9.player).GetInstanceID();
			if ((Object)(object)val9.player.life != (Object)null && val9.player.life.isDead)
			{
				F0666.Remove(instanceID5);
				continue;
			}
			Vector3 position2 = ((Component)val9.player).transform.position;
			val4 = position2 - PlayerManager.CulledPosition;
			if (val4.sqrMagnitude < 4f)
			{
				F0666.Remove(instanceID5);
				continue;
			}
			val4 = position2 - val;
			float sqrMagnitude2 = val4.sqrMagnitude;
			if (sqrMagnitude2 > num21)
			{
				F0666.Remove(instanceID5);
				continue;
			}
			ushort num24 = (ushort)(((Object)(object)val9.player.equipment != (Object)null) ? val9.player.equipment.itemID : 0);
			int num25 = (val9.shirtItem * 31) ^ (val9.pantsItem * 37) ^ (val9.hatItem * 41) ^ (val9.vestItem * 43) ^ (val9.maskItem * 47) ^ (val9.backpackItem * 53) ^ (val9.glassesItem * 59) ^ (((Object)(object)val9.player.animator != (Object)null && (Object)(object)val9.player.animator.thirdSkeleton != (Object)null) ? 65536 : 0);
			int num26 = num ^ (num24 * 397) ^ (num25 * 13) ^ ((flag5 && sqrMagnitude2 <= 1764f) ? 1 : 0);
			if (((num23 & 0xF) == num22 && M0704(val9.player, f)) || !F0666.TryGetValue(instanceID5, out var value5) || value5 != num26)
			{
				M0705(val9.player, 7);
				F0666[instanceID5] = num26;
			}
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F0661)
		{
			F0661 = realtimeSinceStartup + 2f;
			F0667 = Object.FindObjectsOfType<InteractableObjectNPC>() ?? Array.Empty<InteractableObjectNPC>();
		}
		for (int num27 = 0; num27 < F0667.Length; num27++)
		{
			InteractableObjectNPC val10 = F0667[num27];
			if ((Object)(object)val10 == (Object)null || (Object)(object)((Component)val10).transform == (Object)null || !((Component)val10).gameObject.activeInHierarchy)
			{
				continue;
			}
			val4 = ((Component)val10).transform.position - val;
			float sqrMagnitude3 = val4.sqrMagnitude;
			if (!(sqrMagnitude3 > num21))
			{
				int instanceID6 = ((Object)val10).GetInstanceID();
				int num28 = num | ((flag5 && sqrMagnitude3 <= 1764f) ? 1 : 0);
				if (!F0666.TryGetValue(instanceID6, out var value6) || value6 != num28)
				{
					M0707(((Component)val10).transform, 7, false, false);
					F0666[instanceID6] = num28;
				}
			}
		}
	}

	private bool M0704(Player P_0, Material P_1)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null)
		{
			return false;
		}
		if ((Object)(object)P_0.animator != (Object)null)
		{
			object obj = F0652?.GetValue(P_0.animator);
			Renderer val = (Renderer)((obj is Renderer) ? obj : null);
			if (val != null && (Object)(object)val != (Object)null && val.enabled && !M0693(val, 7, false, P_0) && (Object)(object)val.sharedMaterial != (Object)(object)P_1)
			{
				return true;
			}
		}
		Transform val2 = (((Object)(object)P_0.animator != (Object)null) ? P_0.animator.thirdSkeleton : null);
		if ((Object)(object)val2 != (Object)null)
		{
			F0670.Clear();
			((Component)val2).GetComponentsInChildren<Renderer>(false, F0670);
			for (int i = 0; i < F0670.Count; i++)
			{
				Renderer val3 = F0670[i];
				if ((Object)(object)val3 != (Object)null && !M0693(val3, 7, false, P_0))
				{
					return (Object)(object)val3.sharedMaterial != (Object)(object)P_1;
				}
			}
		}
		return false;
	}

	private void M0705(Player P_0, int P_1)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			bool flag = P_1 == 2 && F0593.GunChamsSkipOptics;
			Transform transform = ((Component)P_0).transform;
			PlayerAnimator animator = P_0.animator;
			if ((Object)(object)((animator != null) ? animator.thirdSkeleton : null) != (Object)null)
			{
				M0707(P_0.animator.thirdSkeleton, P_1, false, flag, null, null, null, false, false, P_0, transform);
			}
			if ((Object)(object)P_0.third != (Object)null)
			{
				M0707(P_0.third, P_1, false, flag, null, null, null, false, false, P_0, transform);
			}
			PlayerClothing clothing = P_0.clothing;
			if ((Object)(object)((clothing != null) ? clothing.thirdClothes : null) != (Object)null)
			{
				M0697(P_0.clothing.thirdClothes, P_1, P_0, transform);
			}
		}
	}

	private void M0706()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		F0669.Clear();
		int num = Physics.OverlapSphereNonAlloc(((Component)instance).transform.position, Mathf.Clamp(F0593.ZombieMaxDistance, 25f, 95f), F0668, 4096);
		for (int i = 0; i < num; i++)
		{
			Collider val = F0668[i];
			if ((Object)(object)val == (Object)null || (Object)(object)((Component)val).transform == (Object)null)
			{
				continue;
			}
			Transform root = ((Component)val).transform.root;
			if (!((Object)(object)root == (Object)null) && F0669.Add(root))
			{
				string text = ((Object)root).name ?? "";
				if (text.IndexOf("Zombie", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					M0707(root, 0, false, false, null, null, null, true, false, null, root);
				}
				else if (F0593.ChamsEnabled[4] && text.IndexOf("Animal", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					M0707(root, 4, false, false, null, null, null, true, false, null, root);
				}
				else if (F0593.ChamsEnabled[7] && text.IndexOf("Player", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					M0707(root, 7, false, false, null, null, null, true, false, null, root);
				}
			}
		}
	}

	private void M0707(Transform P_0, int P_1, bool P_2, bool P_3, Zombie P_4 = null, Animal P_5 = null, InteractableVehicle P_6 = null, bool P_7 = false, bool P_8 = false, Player P_9 = null, Transform P_10 = null)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		Transform val;
		if ((Object)(object)P_10 != (Object)null)
		{
			val = P_10;
		}
		else if ((Object)(object)P_9 != (Object)null)
		{
			val = ((Component)P_9).transform;
		}
		else if ((Object)(object)P_4 != (Object)null)
		{
			val = ((Component)P_4).transform;
		}
		else if ((Object)(object)P_5 != (Object)null)
		{
			val = ((Component)P_5).transform;
		}
		else
		{
			val = (((Object)(object)P_6 != (Object)null) ? ((Component)P_6).transform : P_0);
		}
		F0670.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F0670);
		for (int i = 0; i < F0670.Count; i++)
		{
			Renderer val2 = F0670[i];
			Transform val3 = ((!M0702(((Component)val2).transform, P_9) && (Object)(object)P_9 != (Object)null) ? M0701(((Component)val2).transform, P_9) : null);
			if ((!P_2 || (!((Object)(object)val3 != (Object)null) && !M0708(((Component)val2).transform, P_0))) && !M0693(val2, P_1, (Object)(object)val3 != (Object)null, P_9) && (!P_3 || !M0714(val2)))
			{
				Transform val4 = (((Object)(object)val3 != (Object)null) ? val3 : val);
				M0734(val2, P_1, P_4, P_5, P_6, P_7, P_8, P_9, val4);
			}
		}
	}

	private static bool M0708(Transform P_0, Transform P_1)
	{
		while ((Object)(object)P_0 != (Object)null && (Object)(object)P_0 != (Object)(object)P_1)
		{
			string name = ((Object)P_0).name;
			if (name.IndexOf("Model_", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Hook", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Item", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			P_0 = P_0.parent;
		}
		return false;
	}

	private static bool M0709(Transform P_0, Transform P_1)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null)
		{
			return false;
		}
		Transform val = P_0;
		for (int i = 0; i < 6; i++)
		{
			if (!((Object)(object)val != (Object)null))
			{
				break;
			}
			if ((Object)(object)val == (Object)(object)P_1)
			{
				return true;
			}
			val = val.parent;
		}
		return false;
	}

	private static bool M0710(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Lens", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Reticle", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Reticule", StringComparison.OrdinalIgnoreCase) < 0 && !string.Equals(P_0, "Scope", StringComparison.OrdinalIgnoreCase) && P_0.IndexOf("Glass", StringComparison.OrdinalIgnoreCase) < 0 && !string.Equals(P_0, "Dot", StringComparison.OrdinalIgnoreCase) && P_0.IndexOf("Crosshair", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("DistanceMarker", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return string.Equals(P_0, "Aim", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void M0711(out Attachments P_0, out Attachments P_1)
	{
		P_0 = null;
		P_1 = null;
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
		UseableGun val = (UseableGun)((obj is UseableGun) ? obj : null);
		if (val != null)
		{
			object obj2 = F0654?.GetValue(val);
			P_0 = (Attachments)((obj2 is Attachments) ? obj2 : null);
			object obj3 = F0655?.GetValue(val);
			P_1 = (Attachments)((obj3 is Attachments) ? obj3 : null);
		}
	}

	private bool M0712(Material P_0, Attachments P_1, Attachments P_2)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		if ((Object)(object)P_1 != (Object)null && F0656 != null && P_0 == F0656.GetValue(P_1))
		{
			return true;
		}
		if ((Object)(object)P_2 != (Object)null && F0656 != null && P_0 == F0656.GetValue(P_2))
		{
			return true;
		}
		if (P_0.mainTexture is RenderTexture)
		{
			return true;
		}
		if (P_0.HasProperty("_MainTex") && P_0.GetTexture("_MainTex") is RenderTexture)
		{
			return true;
		}
		if (P_0.renderQueue >= 2450)
		{
			return true;
		}
		if (M0710(((Object)P_0).name ?? ""))
		{
			return true;
		}
		if ((Object)(object)P_0.shader != (Object)null)
		{
			string text = ((Object)P_0.shader).name ?? "";
			if (text.IndexOf("Transparent", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Additive", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Alpha", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Unlit/Transparent", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool M0713(Transform P_0)
	{
		M0711(out var val, out var val2);
		if ((Object)(object)val != (Object)null && (M0709(P_0, val.sightModel) || M0709(P_0, val.sightHook) || M0709(P_0, val.scopeHook)))
		{
			return true;
		}
		if ((Object)(object)val2 != (Object)null && (M0709(P_0, val2.sightModel) || M0709(P_0, val2.sightHook) || M0709(P_0, val2.scopeHook)))
		{
			return true;
		}
		return false;
	}

	private bool M0714(Renderer P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return false;
		}
		if (M0710(((Object)P_0).name) || M0710(((Object)((Component)P_0).gameObject).name))
		{
			return true;
		}
		M0711(out var val, out var val2);
		Transform transform = ((Component)P_0).transform;
		if ((Object)(object)val != (Object)null && (M0709(transform, val.scopeHook) || M0709(transform, val.reticuleHook) || M0709(transform, val.aimHook)))
		{
			return true;
		}
		if ((Object)(object)val2 != (Object)null && (M0709(transform, val2.scopeHook) || M0709(transform, val2.reticuleHook) || M0709(transform, val2.aimHook)))
		{
			return true;
		}
		Material[] array = ((F0594.TryGetValue(((Object)P_0).GetInstanceID(), out var value) && value.F0683 != null) ? value.F0683 : P_0.sharedMaterials);
		if (array != null && array.Length != 0)
		{
			bool flag = false;
			bool flag2 = true;
			foreach (Material val3 in array)
			{
				if (!((Object)(object)val3 == (Object)null))
				{
					flag = true;
					if (!M0712(val3, val, val2))
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag & flag2)
			{
				return true;
			}
		}
		return false;
	}

	private static void M0715(ref Vector3 P_0, ref Vector3 P_1, out Vector3 P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (P_1.sqrMagnitude < 1E-06f)
		{
			P_1 = Vector3.up;
		}
		else
		{
			P_1.Normalize();
		}
		P_0 = Vector3.ProjectOnPlane(P_0, P_1);
		if (P_0.sqrMagnitude < 1E-06f)
		{
			Vector3 val = ((Mathf.Abs(Vector3.Dot(P_1, Vector3.right)) < 0.85f) ? Vector3.right : Vector3.forward);
			P_0 = Vector3.ProjectOnPlane(val, P_1);
		}
		P_0.Normalize();
		Vector3 val2 = Vector3.Cross(P_0, P_1);
		P_2 = val2.normalized;
	}

	private static Transform M0716(Transform P_0, string P_1, string P_2 = null)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		Transform[] componentsInChildren = ((Component)P_0).GetComponentsInChildren<Transform>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			string text = ((Object)componentsInChildren[i]).name ?? "";
			if (text.IndexOf(P_1, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return componentsInChildren[i];
			}
			if (!string.IsNullOrEmpty(P_2) && text.IndexOf(P_2, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return componentsInChildren[i];
			}
		}
		return null;
	}

	private Bounds M0717(Transform P_0, Bounds P_1)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return P_1;
		}
		F0672.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(true, F0672);
		Matrix4x4 worldToLocalMatrix = P_0.worldToLocalMatrix;
		Bounds result = new Bounds(Vector3.zero, Vector3.zero);
		bool flag = false;
		for (int i = 0; i < F0672.Count; i++)
		{
			Renderer val = F0672[i];
			if ((Object)(object)val == (Object)null || !val.enabled || ((Object)((Component)val).gameObject).name == "__thojyy_chams_fx" || (!(val is MeshRenderer) && !(val is SkinnedMeshRenderer)) || (M0714(val) && F0593.GunChamsSkipOptics))
			{
				continue;
			}
			Mesh val2 = M0690(val);
			if ((Object)(object)val2 == (Object)null)
			{
				continue;
			}
			Bounds bounds = val2.bounds;
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			Matrix4x4 val3 = worldToLocalMatrix * ((Component)val).transform.localToWorldMatrix;
			for (int j = 0; j < 8; j++)
			{
				Vector3 val4 = center + new Vector3(((j & 1) != 0) ? extents.x : (0f - extents.x), ((j & 2) != 0) ? extents.y : (0f - extents.y), ((j & 4) != 0) ? extents.z : (0f - extents.z));
				Vector3 val5 = val3.MultiplyPoint3x4(val4);
				if (!flag)
				{
					result = new Bounds(val5, Vector3.zero);
					flag = true;
				}
				else
				{
					result.Encapsulate(val5);
				}
			}
		}
		F0672.Clear();
		if (!flag)
		{
			return P_1;
		}
		return result;
	}

	private void M0718(Transform P_0, Bounds P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, out Vector3 P_5, out Vector3 P_6)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		float num5 = float.MaxValue;
		float num6 = float.MinValue;
		bool flag = false;
		if ((Object)(object)P_0 != (Object)null)
		{
			F0672.Clear();
			((Component)P_0).GetComponentsInChildren<Renderer>(true, F0672);
			Matrix4x4 worldToLocalMatrix = P_0.worldToLocalMatrix;
			for (int i = 0; i < F0672.Count; i++)
			{
				Renderer val = F0672[i];
				if ((Object)(object)val == (Object)null || !val.enabled || ((Object)((Component)val).gameObject).name == "__thojyy_chams_fx" || (!(val is MeshRenderer) && !(val is SkinnedMeshRenderer)) || (M0714(val) && F0593.GunChamsSkipOptics))
				{
					continue;
				}
				Mesh val2 = M0690(val);
				if ((Object)(object)val2 == (Object)null)
				{
					continue;
				}
				Bounds bounds = val2.bounds;
				Vector3 center = bounds.center;
				Vector3 extents = bounds.extents;
				Matrix4x4 val3 = worldToLocalMatrix * ((Component)val).transform.localToWorldMatrix;
				for (int j = 0; j < 8; j++)
				{
					Vector3 val4 = center + new Vector3(((j & 1) != 0) ? extents.x : (0f - extents.x), ((j & 2) != 0) ? extents.y : (0f - extents.y), ((j & 4) != 0) ? extents.z : (0f - extents.z));
					Vector3 val5 = val3.MultiplyPoint3x4(val4);
					float num7 = Vector3.Dot(val5, P_2);
					float num8 = Vector3.Dot(val5, P_3);
					float num9 = Vector3.Dot(val5, P_4);
					if (!flag)
					{
						num = (num2 = num7);
						num3 = (num4 = num8);
						num5 = (num6 = num9);
						flag = true;
						continue;
					}
					if (num7 < num)
					{
						num = num7;
					}
					if (num7 > num2)
					{
						num2 = num7;
					}
					if (num8 < num3)
					{
						num3 = num8;
					}
					if (num8 > num4)
					{
						num4 = num8;
					}
					if (num9 < num5)
					{
						num5 = num9;
					}
					if (num9 > num6)
					{
						num6 = num9;
					}
				}
			}
			F0672.Clear();
		}
		if (!flag)
		{
			Vector3 center2 = P_1.center;
			Vector3 extents2 = P_1.extents;
			for (int k = 0; k < 8; k++)
			{
				Vector3 val6 = center2 + new Vector3(((k & 1) != 0) ? extents2.x : (0f - extents2.x), ((k & 2) != 0) ? extents2.y : (0f - extents2.y), ((k & 4) != 0) ? extents2.z : (0f - extents2.z));
				float num10 = Vector3.Dot(val6, P_2);
				float num11 = Vector3.Dot(val6, P_3);
				float num12 = Vector3.Dot(val6, P_4);
				if (!flag)
				{
					num = (num2 = num10);
					num3 = (num4 = num11);
					num5 = (num6 = num12);
					flag = true;
					continue;
				}
				if (num10 < num)
				{
					num = num10;
				}
				if (num10 > num2)
				{
					num2 = num10;
				}
				if (num11 < num3)
				{
					num3 = num11;
				}
				if (num11 > num4)
				{
					num4 = num11;
				}
				if (num12 < num5)
				{
					num5 = num12;
				}
				if (num12 > num6)
				{
					num6 = num12;
				}
			}
		}
		P_5 = new Vector3(num, num3, num5);
		P_6 = new Vector3(num2, num4, num6);
	}

	private static bool M0719(SkinnedMeshRenderer P_0, Mesh P_1, Transform P_2, out Vector3 P_3, out Vector3 P_4, out Vector3 P_5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		P_3 = Vector3.right;
		P_4 = Vector3.up;
		P_5 = Vector3.forward;
		Transform[] array = (((Object)(object)P_0 != (Object)null) ? P_0.bones : null);
		Matrix4x4[] array2 = (((Object)(object)P_1 != (Object)null) ? P_1.bindposes : null);
		if (array == null || array2 == null || array.Length == 0 || array2.Length != array.Length)
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		int num7 = -1;
		int num8 = -1;
		int num9 = -1;
		int num10 = -1;
		int num11 = -1;
		int num12 = -1;
		int num13 = -1;
		for (int i = 0; i < array.Length; i++)
		{
			Transform val = array[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			string text = ((Object)val).name ?? "";
			if (num < 0 && (text.IndexOf("Skull", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Head", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				num = i;
			}
			else if (num2 < 0 && (text.IndexOf("Neck", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Chest", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Upper", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				num2 = i;
			}
			else if (num4 < 0 && (text.IndexOf("Pelvis", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hips", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				num4 = i;
			}
			else if (num3 < 0 && text.IndexOf("Spine", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				num3 = i;
			}
			else if (num5 < 0 && string.Equals(text, "Skeleton", StringComparison.OrdinalIgnoreCase))
			{
				num5 = i;
			}
			if (text.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (num6 < 0 && text.IndexOf("Shoulder", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num6 = i;
				}
				else if (num8 < 0 && (text.IndexOf("Arm", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hand", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num8 = i;
				}
				else if (num10 < 0 && (text.IndexOf("Hip", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Thigh", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num10 = i;
				}
				else if (num12 < 0 && (text.IndexOf("Leg", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foot", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num12 = i;
				}
			}
			else if (text.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (num7 < 0 && text.IndexOf("Shoulder", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num7 = i;
				}
				else if (num9 < 0 && (text.IndexOf("Arm", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hand", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num9 = i;
				}
				else if (num11 < 0 && (text.IndexOf("Hip", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Thigh", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num11 = i;
				}
				else if (num13 < 0 && (text.IndexOf("Leg", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foot", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num13 = i;
				}
			}
		}
		Vector3 val2 = Vector3.up;
		bool flag = false;
		int num14;
		if (num >= 0)
		{
			num14 = num;
		}
		else
		{
			num14 = ((num2 >= 0) ? num2 : num3);
		}
		int num15;
		if (num4 >= 0)
		{
			num15 = num4;
		}
		else if (num12 >= 0)
		{
			num15 = num12;
		}
		else if (num13 >= 0)
		{
			num15 = num13;
		}
		else
		{
			num15 = ((num10 >= 0) ? num10 : num11);
		}
		Matrix4x4 inverse;
		if (num14 >= 0 && num15 >= 0 && num14 != num15)
		{
			inverse = array2[num14].inverse;
			Vector3 val3 = inverse.MultiplyPoint3x4(Vector3.zero);
			inverse = array2[num15].inverse;
			Vector3 val4 = inverse.MultiplyPoint3x4(Vector3.zero);
			Vector3 val5 = val3 - val4;
			if (val5.sqrMagnitude > 0.0001f)
			{
				val2 = val5;
				flag = true;
			}
		}
		Vector3 val6 = Vector3.right;
		bool flag2 = false;
		int num16;
		if (num6 >= 0 && num7 >= 0)
		{
			num16 = num6;
		}
		else if (num8 >= 0 && num9 >= 0)
		{
			num16 = num8;
		}
		else if (num10 >= 0 && num11 >= 0)
		{
			num16 = num10;
		}
		else
		{
			num16 = ((num12 >= 0 && num13 >= 0) ? num12 : (-1));
		}
		int num17;
		if (num16 == num6)
		{
			num17 = num7;
		}
		else if (num16 == num8)
		{
			num17 = num9;
		}
		else
		{
			num17 = ((num16 == num10) ? num11 : num13);
		}
		if (num16 >= 0 && num17 >= 0)
		{
			inverse = array2[num16].inverse;
			Vector3 val7 = inverse.MultiplyPoint3x4(Vector3.zero);
			inverse = array2[num17].inverse;
			Vector3 val8 = inverse.MultiplyPoint3x4(Vector3.zero) - val7;
			if (val8.sqrMagnitude > 0.0001f)
			{
				val6 = val8;
				flag2 = true;
			}
		}
		if ((!flag || !flag2) && (Object)(object)P_2 != (Object)null)
		{
			int num18;
			if (num3 >= 0)
			{
				num18 = num3;
			}
			else
			{
				num18 = ((num4 >= 0) ? num4 : ((num5 >= 0) ? num5 : 0));
			}
			Transform val9 = array[num18];
			if ((Object)(object)val9 != (Object)null)
			{
				Matrix4x4 val10 = P_2.worldToLocalMatrix * val9.localToWorldMatrix * array2[num18];
				if (Mathf.Abs(val10.determinant) > 1E-08f)
				{
					Matrix4x4 inverse2 = val10.inverse;
					if (!flag)
					{
						Vector3 val11 = inverse2.MultiplyVector(Vector3.up);
						if (val11.sqrMagnitude > 0.0001f)
						{
							val2 = val11;
							flag = true;
						}
					}
					if (!flag2)
					{
						Vector3 val12 = inverse2.MultiplyVector(Vector3.right);
						if (val12.sqrMagnitude > 0.0001f)
						{
							val6 = val12;
							flag2 = true;
						}
					}
				}
			}
		}
		if (!flag && !flag2)
		{
			return false;
		}
		P_4 = val2;
		P_3 = val6;
		M0715(ref P_3, ref P_4, out P_5);
		return true;
	}

	private static void M0720(Vector3 P_0, out Vector3 P_1, out Vector3 P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		float x = P_0.x;
		float y = P_0.y;
		float z = P_0.z;
		if (x >= y && x >= z)
		{
			P_1 = Vector3.right;
			P_2 = ((y >= z) ? Vector3.up : Vector3.forward);
		}
		else if (z >= x && z >= y)
		{
			P_1 = Vector3.forward;
			P_2 = ((y >= x) ? Vector3.up : Vector3.right);
		}
		else
		{
			P_1 = Vector3.up;
			P_2 = ((z >= x) ? Vector3.forward : Vector3.right);
		}
	}

	private static bool M0721(in Matrix4x4 P_0)
	{
		if (P_0.m00 == 1f && P_0.m11 == 1f && P_0.m22 == 1f && P_0.m33 == 1f && P_0.m01 == 0f && P_0.m02 == 0f && P_0.m03 == 0f && P_0.m10 == 0f && P_0.m12 == 0f && P_0.m13 == 0f && P_0.m20 == 0f && P_0.m21 == 0f && P_0.m23 == 0f && P_0.m30 == 0f && P_0.m31 == 0f)
		{
			return P_0.m32 == 0f;
		}
		return false;
	}

	public static void M0722(Vector3[] P_0, Matrix4x4 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, out Vector3 P_5, out Vector3 P_6)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_0.Length == 0)
		{
			P_5 = Vector3.zero;
			P_6 = Vector3.zero;
			return;
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		float num5 = float.MaxValue;
		float num6 = float.MinValue;
		bool flag = M0721(in P_1);
		for (int i = 0; i < P_0.Length; i++)
		{
			Vector3 val = (flag ? P_0[i] : P_1.MultiplyPoint3x4(P_0[i]));
			float num7 = Vector3.Dot(val, P_2);
			float num8 = Vector3.Dot(val, P_3);
			float num9 = Vector3.Dot(val, P_4);
			if (num7 < num)
			{
				num = num7;
			}
			if (num7 > num2)
			{
				num2 = num7;
			}
			if (num8 < num3)
			{
				num3 = num8;
			}
			if (num8 > num4)
			{
				num4 = num8;
			}
			if (num9 < num5)
			{
				num5 = num9;
			}
			if (num9 > num6)
			{
				num6 = num9;
			}
		}
		P_5 = new Vector3(num, num3, num5);
		P_6 = new Vector3(num2, num4, num6);
	}

	public static void M0723(Vector3 P_0, Vector3 P_1, Nullable P_2, Nullable P_3, Nullable P_4, Nullable P_5, out Vector3 P_6, out Vector3 P_7, out Vector3 P_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		M0720(P_0, out P_6, out P_7);
		float num = Mathf.Max(1E-08f, P_0.sqrMagnitude);
		bool flag = false;
		if (P_2.HasValue)
		{
			Vector3 val = P_2.Value - P_1;
			if (val.sqrMagnitude > num * 0.01f)
			{
				Vector3 normalized = val.normalized;
				if (Mathf.Abs(Vector3.Dot(normalized, P_6)) >= 0.55f)
				{
					P_6 = normalized;
				}
				else
				{
					P_6 = ((Vector3.Dot(normalized, P_6) >= 0f) ? P_6 : (-P_6));
				}
			}
		}
		if (P_3.HasValue)
		{
			Vector3 val2 = Vector3.ProjectOnPlane(P_3.Value - P_1, P_6);
			if (val2.sqrMagnitude > num * 0.002f)
			{
				P_7 = val2.normalized;
				flag = true;
			}
		}
		if (!flag && P_4.HasValue)
		{
			Vector3 val3 = Vector3.ProjectOnPlane(P_4.Value, P_6);
			if (val3.sqrMagnitude > 0.04f)
			{
				P_7 = val3.normalized;
				flag = true;
			}
		}
		if (!flag && P_5.HasValue)
		{
			Vector3 val4 = Vector3.ProjectOnPlane(P_5.Value, P_6);
			if (val4.sqrMagnitude > 0.04f)
			{
				P_7 = val4.normalized;
			}
		}
		M0715(ref P_6, ref P_7, out P_8);
	}

	public static void M0724(float P_0, float P_1, out float P_2, out float P_3)
	{
		float num = Mathf.Max(0.0001f, P_0);
		float num2 = Mathf.Max(0.0001f, P_1);
		P_2 = Mathf.Max(0.0001f, num * 0.96f);
		P_3 = Mathf.Max(0.0001f, Mathf.Max(num2 * 1.1f, P_2 * 0.36f));
	}

	public static void M0725(ref Vector3 P_0, ref Vector3 P_1, ref Vector3 P_2, Vector3[] P_3, bool P_4, out Vector3 P_5, out float P_6, out float P_7)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		M0722(P_3, Matrix4x4.identity, P_0, P_1, P_2, out var val, out var val2);
		float num = val2.x - val.x;
		float num2 = val2.y - val.y;
		float num3 = val2.z - val.z;
		if (P_4 && num3 > num * 1.45f)
		{
			P_0 = P_2;
			M0715(ref P_0, ref P_1, out P_2);
			M0722(P_3, Matrix4x4.identity, P_0, P_1, P_2, out val, out val2);
			num = val2.x - val.x;
			num2 = val2.y - val.y;
		}
		float num4 = Mathf.Max(0.0001f, Mathf.Max(num, num2));
		P_6 = Mathf.Max(0.0001f, Mathf.Max(num, num4 * 0.45f) * 0.96f);
		P_7 = Mathf.Max(0.0001f, Mathf.Max(num2, num4 * 0.45f) * 0.96f);
		P_5 = (val + val2) * 0.5f;
	}

	public static float M0726(Bounds P_0, bool P_1, float P_2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 size = P_0.size;
		float num = Mathf.Max(0.0001f, size.magnitude);
		if (!P_1)
		{
			return num * 0.0075f;
		}
		return num * P_2 * 0.45f;
	}

	public static void M0727(Vector3[] P_0, Matrix4x4 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, float P_5, float P_6, float P_7, float P_8, float P_9, float P_10, float P_11, float P_12, int P_13, Vector2[] P_14)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 != null && P_14 != null && P_14.Length >= P_0.Length)
		{
			float num = Mathf.Max(0.0001f, P_8);
			float num2 = Mathf.Max(0.0001f, P_9);
			float num3 = (float)(-P_13) * ((float)Math.PI / 180f);
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			bool flag = P_13 != 0;
			bool flag2 = M0721(in P_1);
			for (int i = 0; i < P_0.Length; i++)
			{
				Vector3 val = (flag2 ? P_0[i] : P_1.MultiplyPoint3x4(P_0[i]));
				float num6 = Vector3.Dot(val, P_2) - P_5;
				float num7 = Vector3.Dot(val, P_3) - P_6;
				float num8 = Vector3.Dot(val, P_4) - P_7;
				float num9 = (num6 + num8 * P_10) / num + 0.5f;
				float num10 = (num7 + num8 * P_11) / num2 + P_12;
				P_14[i] = (Vector2)(flag ? M0639(num9, num10, num4, num5) : new Vector2(num9, num10));
			}
		}
	}

	private void M0728(Mesh P_0)
	{
		if (!((Object)(object)P_0 == (Object)null) && F0603.Count < 256 && F0603.Add(((Object)P_0).GetInstanceID()))
		{
			LastNonReadableMeshName = (string.IsNullOrEmpty(((Object)P_0).name) ? "<unnamed>" : ((Object)P_0).name);
		}
	}

	private Mesh M0729(Renderer P_0, Mesh P_1, int P_2, Transform P_3, bool P_4, bool P_5, int P_6, bool P_7, bool P_8)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Expected Obj, but got Unknown
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Expected Obj, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Expected Obj, but got Unknown
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Expected Obj, but got Unknown
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null)
		{
			return null;
		}
		if (!P_1.isReadable)
		{
			M0728(P_1);
			return null;
		}
		int instanceID = ((Object)P_1).GetInstanceID();
		bool flag = P_0 is SkinnedMeshRenderer;
		int num = (P_7 ? 1 : (P_8 ? 2 : 0));
		int num2 = (flag ? 536870912 : 0);
		if (P_8)
		{
			num2 |= 0x40000001;
		}
		else if ((!flag & P_5) && (Object)(object)P_0 != (Object)null && (Object)(object)P_3 != (Object)null && (Object)(object)((Component)P_0).transform != (Object)(object)P_3)
		{
			Vector3 val = P_3.InverseTransformPoint(((Component)P_0).transform.position);
			int num3 = Mathf.RoundToInt(val.x * 40f) & 0x3FF;
			int num4 = Mathf.RoundToInt(val.y * 40f) & 0x3FF;
			int num5 = Mathf.RoundToInt(val.z * 40f) & 0x3FF;
			num2 |= (num3 << 20) | (num4 << 10) | num5;
			Matrix4x4 val2 = P_3.worldToLocalMatrix * ((Component)P_0).transform.localToWorldMatrix;
			Vector4 column = val2.GetColumn(0);
			int num6 = Mathf.RoundToInt(column.magnitude * 16f) & 0xFF;
			column = val2.GetColumn(1);
			int num7 = Mathf.RoundToInt(column.magnitude * 16f) & 0xFF;
			column = val2.GetColumn(2);
			int num8 = Mathf.RoundToInt(column.magnitude * 16f) & 0xFF;
			num2 ^= (num6 << 16) ^ (num7 << 8) ^ num8;
			if (P_7)
			{
				Vector3 val3 = P_3.InverseTransformDirection(((Component)P_0).transform.forward);
				Vector3 normalized = val3.normalized;
				int num9 = (Mathf.RoundToInt(normalized.x * 10f) + 12) & 0x1F;
				int num10 = (Mathf.RoundToInt(normalized.y * 10f) + 12) & 0x1F;
				int num11 = (Mathf.RoundToInt(normalized.z * 10f) + 12) & 0x1F;
				num2 ^= (num9 << 10) ^ (num10 << 5) ^ num11;
			}
		}
		T0081 key = new T0081(instanceID, num2, P_2, P_6, P_4, P_5, num);
		if (F0601.TryGetValue(key, out var value))
		{
			return value;
		}
		if (F0601.Count > 768)
		{
			M0737();
		}
		Vector3[] vertices = P_1.vertices;
		int num12 = vertices?.Length ?? 0;
		if (num12 < 3)
		{
			F0601[key] = null;
			return null;
		}
		Color32[] colors = P_1.colors32;
		bool flag2 = false;
		if (colors != null && colors.Length != 0)
		{
			for (int i = 0; i < colors.Length; i++)
			{
				if (colors[i].r < 220 || colors[i].g < 220 || colors[i].b < 220 || colors[i].a < 220)
				{
					flag2 = true;
					break;
				}
			}
		}
		Vector2[] uv = P_1.uv;
		bool flag3 = P_5 && (((P_2 != 2) | P_4) || uv == null || uv.Length != num12);
		Vector3[] normals = P_1.normals;
		bool flag4 = normals == null || normals.Length != num12;
		if (!flag2 && !flag3 && !flag4)
		{
			F0601[key] = null;
			return null;
		}
		Mesh val4 = Object.Instantiate<Mesh>(P_1);
		((Object)val4).hideFlags = (HideFlags)61;
		val4.bounds = P_1.bounds;
		if (flag2 && colors != null)
		{
			Color32[] array = new Color32[colors.Length];
			Color32 val5 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = val5;
			}
			val4.colors32 = array;
		}
		Vector2[] array2;
		int num13;
		Matrix4x4 val6;
		int num20;
		Matrix4x4 val21;
		if (flag3)
		{
			array2 = new Vector2[num12];
			if (P_7)
			{
				if (!flag && (Object)(object)P_0 != (Object)null)
				{
					num13 = (((Object)(object)P_3 != (Object)null) ? 1 : 0);
					if (num13 != 0)
					{
						val6 = P_3.worldToLocalMatrix * ((Component)P_0).transform.localToWorldMatrix;
						goto IL_0422;
					}
				}
				else
				{
					num13 = 0;
				}
				val6 = Matrix4x4.identity;
				goto IL_0422;
			}
			if (P_8)
			{
				if (!flag || !M0719((SkinnedMeshRenderer)P_0, P_1, P_3, out var val7, out var val8, out var val9))
				{
					Bounds bounds = P_1.bounds;
					M0720(bounds.size, out val8, out val7);
					M0715(ref val7, ref val8, out val9);
				}
				M0725(ref val7, ref val8, ref val9, vertices, true, out var val10, out var num14, out var num15);
				if (P_2 == 0 || P_2 == 3 || P_2 == 7)
				{
					float num16 = (((Object)(object)P_0 != (Object)null) ? Mathf.Max(0.2f, Mathf.Abs(((Component)P_0).transform.lossyScale.y)) : 1f);
					float num17 = 1.12f / num16;
					num14 = Mathf.Max(num14, num17);
					num15 = Mathf.Max(num15, num17);
				}
				M0727(vertices, Matrix4x4.identity, val7, val8, val9, val10.x, val10.y, val10.z, num14, num15, 0.46f, 0.34f, 0.5f, P_6, array2);
			}
			else if (P_2 == 1)
			{
				if (flag && M0719((SkinnedMeshRenderer)P_0, P_1, P_3, out var val11, out var val12, out var val13))
				{
					M0722(vertices, Matrix4x4.identity, val11, val12, val13, out var val14, out var val15);
					Vector3 val16 = (val14 + val15) * 0.5f;
					float num18 = Mathf.Max(0.0001f, Mathf.Max(val15.x - val14.x, val15.y - val14.y) * 1.04f);
					M0727(vertices, Matrix4x4.identity, val11, val12, val13, val16.x, val16.y, val16.z, num18, num18, 0.36f, 0.28f, 0.5f, P_6, array2);
				}
				else
				{
					Matrix4x4 val17 = ((!flag && (Object)(object)P_0 != (Object)null && (Object)(object)P_3 != (Object)null) ? (P_3.worldToLocalMatrix * ((Component)P_0).transform.localToWorldMatrix) : Matrix4x4.identity);
					M0722(vertices, val17, Vector3.right, Vector3.up, Vector3.forward, out var val18, out var val19);
					Vector3 val20 = (val18 + val19) * 0.5f;
					float num19 = Mathf.Max(0.0001f, Mathf.Max(val19.x - val18.x, val19.y - val18.y) * 1.04f);
					M0727(vertices, val17, Vector3.right, Vector3.up, Vector3.forward, val20.x, val20.y, val20.z, num19, num19, 0.36f, 0.28f, 0.5f, P_6, array2);
				}
			}
			else
			{
				if (!flag || (P_2 != 0 && P_2 != 3 && P_2 != 7))
				{
					if (!flag && (Object)(object)P_0 != (Object)null)
					{
						num20 = (((Object)(object)P_3 != (Object)null) ? 1 : 0);
						if (num20 != 0)
						{
							val21 = P_3.worldToLocalMatrix * ((Component)P_0).transform.localToWorldMatrix;
							goto IL_0c01;
						}
					}
					else
					{
						num20 = 0;
					}
					val21 = Matrix4x4.identity;
					goto IL_0c01;
				}
				SkinnedMeshRenderer val22 = (SkinnedMeshRenderer)P_0;
				if (!M0719(val22, P_1, P_3, out var val23, out var val24, out var val25))
				{
					Bounds bounds2 = P_1.bounds;
					Vector3 size = bounds2.size;
					if (size.y >= size.x && size.y >= size.z)
					{
						val24 = Vector3.up;
					}
					else
					{
						val24 = ((size.z >= size.x) ? Vector3.forward : Vector3.right);
					}
					val23 = ((val24 == Vector3.right) ? Vector3.forward : Vector3.right);
					M0715(ref val23, ref val24, out val25);
				}
				if (M0738(val22, P_1, val23, val24, val25, out var num21, out var num22, out var num23, out var num24, out var num25))
				{
					M0727(vertices, Matrix4x4.identity, val23, val24, val25, num21, num22, num23, num24, num25, 0.46f, 0.34f, 0f, P_6, array2);
				}
				else
				{
					M0722(vertices, Matrix4x4.identity, val23, val24, val25, out var val26, out var val27);
					float num26 = Mathf.Max(0.0001f, val27.y - val26.y);
					float num27 = Mathf.Max(0.0001f, val27.x - val26.x);
					float num28 = Mathf.Max(1.45f, num26 * 1.02f);
					float num29 = Mathf.Max(num27 * 1.04f, num28 * 0.68f);
					float num30 = (val26.x + val27.x) * 0.5f;
					float num31 = (val26.z + val27.z) * 0.5f;
					M0727(vertices, Matrix4x4.identity, val23, val24, val25, num30, val26.y, num31, num29, num28, 0.46f, 0.34f, 0f, P_6, array2);
				}
			}
			goto IL_0d41;
		}
		goto IL_0d4a;
		IL_0c01:
		Matrix4x4 val28 = val21;
		Bounds val29 = ((num20 != 0 && (Object)(object)((Component)P_0).transform != (Object)(object)P_3) ? M0717(P_3, P_1.bounds) : P_1.bounds);
		M0720(val29.size, out var val30, out var val31);
		M0715(ref val30, ref val31, out var val32);
		Vector3 val33;
		Vector3 val34;
		if (num20 != 0 && (Object)(object)((Component)P_0).transform != (Object)(object)P_3)
		{
			M0718(P_3, P_1.bounds, val30, val31, val32, out val33, out val34);
		}
		else
		{
			M0722(vertices, val28, val30, val31, val32, out val33, out val34);
		}
		float num32 = Mathf.Max(0.0001f, val34.x - val33.x);
		float num33 = Mathf.Max(0.0001f, val34.y - val33.y);
		float num34 = Mathf.Max(0.0001f, num32 * 0.9f);
		float num35 = Mathf.Max(0.0001f, Mathf.Max(num33 * 0.95f, num34 * 0.36f));
		Vector3 val35 = (val33 + val34) * 0.5f;
		M0727(vertices, val28, val30, val31, val32, val35.x, val35.y, val35.z, num34, num35, 0.24f, 0.14f, 0.5f, P_6, array2);
		goto IL_0d41;
		IL_0d41:
		val4.uv = array2;
		goto IL_0d4a;
		IL_0d4a:
		if (flag4)
		{
			val4.RecalculateNormals();
		}
		F0601[key] = val4;
		return val4;
		IL_0422:
		Matrix4x4 val36 = val6;
		Vector3 val47;
		Vector3 val48;
		Vector3 val49;
		Vector3 val50;
		Vector3 val51;
		if (num13 != 0)
		{
			Bounds val37 = M0717(P_3, P_1.bounds);
			M0711(out var val38, out var val39);
			Attachments val40 = null;
			if ((Object)(object)val38 != (Object)null && M0709(((Component)val38).transform, P_3))
			{
				val40 = val38;
			}
			else if ((Object)(object)val39 != (Object)null && M0709(((Component)val39).transform, P_3))
			{
				val40 = val39;
			}
			Transform val41 = (((Object)(object)val40 != (Object)null) ? val40.barrelHook : null);
			Transform val42 = (((Object)(object)val40 != (Object)null) ? val40.sightHook : null);
			if ((Object)(object)val41 == (Object)null)
			{
				val41 = M0716(P_3, "Barrel_Hook", "Muzzle_Hook") ?? M0716(P_3, "Barrel");
			}
			if ((Object)(object)val42 == (Object)null)
			{
				val42 = M0716(P_3, "Sight_Hook", "Scope_Hook") ?? M0716(P_3, "Sight");
			}
			Nullable val43 = (((Object)(object)val41 != (Object)null) ? new Nullable(P_3.InverseTransformPoint(val41.position)) : ((Nullable)null));
			Nullable val44 = (((Object)(object)val42 != (Object)null) ? new Nullable(P_3.InverseTransformPoint(val42.position)) : ((Nullable)null));
			Nullable val45 = (((Object)(object)val42 != (Object)null) ? new Nullable(P_3.InverseTransformDirection(val42.up)) : ((Nullable)null));
			Nullable val46 = P_3.InverseTransformDirection(Vector3.up);
			M0723(val37.size, val37.center, val43, val44, val45, val46, out val47, out val48, out val49);
			M0718(P_3, P_1.bounds, val47, val48, val49, out val50, out val51);
			if (val51.z - val50.z > (val51.y - val50.y) * 1.45f)
			{
				val48 = val49;
				M0715(ref val47, ref val48, out val49);
				M0718(P_3, P_1.bounds, val47, val48, val49, out val50, out val51);
			}
		}
		else
		{
			Bounds bounds3 = P_1.bounds;
			M0723(bounds3.size, bounds3.center, null, null, null, null, out val47, out val48, out val49);
			M0722(vertices, Matrix4x4.identity, val47, val48, val49, out val50, out val51);
			if (val51.z - val50.z > (val51.y - val50.y) * 1.45f)
			{
				val48 = val49;
				M0715(ref val47, ref val48, out val49);
				M0722(vertices, Matrix4x4.identity, val47, val48, val49, out val50, out val51);
			}
		}
		Vector3 val52 = (val50 + val51) * 0.5f;
		M0724(val51.x - val50.x, val51.y - val50.y, out var num36, out var num37);
		M0727(vertices, val36, val47, val48, val49, val52.x, val52.y, val52.z, num36, num37, 0.14f, 0.16f, 0.5f, P_6, array2);
		goto IL_0d41;
	}

	private Mesh M0730(Mesh P_0, int P_1)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		if (!P_0.isReadable)
		{
			M0728(P_0);
			return null;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		bool flag = (P_1 >= 0 && P_1 < 8 && F0593.ChamsMode[P_1] == 18) || F0593.CelToonGlobalOutline;
		float num = (flag ? Mathf.Clamp(F0593.CelToonOutlineWidth, 0.005f, 0.06f) : 0.0075f);
		int num2 = Mathf.RoundToInt(num * 10000f);
		long num3 = (long)((ulong)(uint)instanceID << 16);
		long key = num3 | (uint)num2;
		if (F0602.TryGetValue(key, out var value))
		{
			return value;
		}
		long key2 = 0L;
		bool flag2 = false;
		foreach (KeyValuePair<long, Mesh> item in F0602)
		{
			if ((item.Key & -65536L) == num3)
			{
				key2 = item.Key;
				flag2 = true;
				if ((Object)(object)item.Value != (Object)null)
				{
					Object.Destroy((Object)(object)item.Value);
				}
				break;
			}
		}
		if (flag2)
		{
			F0602.Remove(key2);
		}
		Vector3[] vertices = P_0.vertices;
		int[] triangles = P_0.triangles;
		int num4 = vertices?.Length ?? 0;
		if (num4 == 0 || triangles == null || triangles.Length < 3)
		{
			F0602[key] = null;
			return null;
		}
		Bounds bounds = P_0.bounds;
		float num5 = Mathf.Max(0.0001f, Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z)));
		float num6 = Mathf.Max(1E-06f, num5 * 0.0005f);
		float num7 = 1f / num6;
		T0080[] array = new T0080[num4];
		Dictionary<T0080, Vector3> dictionary = new Dictionary<T0080, Vector3>(num4);
		for (int i = 0; i < num4; i++)
		{
			Vector3 val = vertices[i];
			T0080 key3 = (array[i] = new T0080(Mathf.RoundToInt((val.x - bounds.min.x) * num7), Mathf.RoundToInt((val.y - bounds.min.y) * num7), Mathf.RoundToInt((val.z - bounds.min.z) * num7)));
			if (!dictionary.ContainsKey(key3))
			{
				dictionary[key3] = Vector3.zero;
			}
		}
		for (int j = 0; j + 2 < triangles.Length; j += 3)
		{
			int num8 = triangles[j];
			int num9 = triangles[j + 1];
			int num10 = triangles[j + 2];
			if ((uint)num8 < (uint)num4 && (uint)num9 < (uint)num4 && (uint)num10 < (uint)num4)
			{
				Vector3 val2 = Vector3.Cross(vertices[num9] - vertices[num8], vertices[num10] - vertices[num8]);
				Dictionary<T0080, Vector3> dictionary2 = dictionary;
				T0080 key4 = array[num8];
				dictionary2[key4] += val2;
				dictionary2 = dictionary;
				key4 = array[num9];
				dictionary2[key4] += val2;
				dictionary2 = dictionary;
				key4 = array[num10];
				dictionary2[key4] += val2;
			}
		}
		Vector3[] normals = P_0.normals;
		Vector3[] array2 = new Vector3[num4];
		Vector3[] array3 = new Vector3[num4];
		float num11 = M0726(bounds, flag, num);
		for (int k = 0; k < num4; k++)
		{
			Vector3 val3 = dictionary[array[k]];
			if (val3.sqrMagnitude < 1E-10f)
			{
				val3 = ((normals != null && k < normals.Length && normals[k].sqrMagnitude > 1E-06f) ? normals[k] : Vector3.up);
			}
			val3.Normalize();
			array2[k] = val3;
			array3[k] = vertices[k] + val3 * num11;
		}
		Mesh val4 = Object.Instantiate<Mesh>(P_0);
		((Object)val4).hideFlags = (HideFlags)61;
		val4.vertices = array3;
		val4.normals = array2;
		if (P_0.colors32 != null && P_0.colors32.Length == num4)
		{
			Color32[] array4 = new Color32[num4];
			Color32 val5 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			for (int l = 0; l < num4; l++)
			{
				array4[l] = val5;
			}
			val4.colors32 = array4;
		}
		val4.RecalculateBounds();
		F0602[key] = val4;
		return val4;
	}

	private void M0731(Renderer P_0, T0082 P_1, bool P_2)
	{
		bool flag = P_1.F0694 == 2 || P_1.F0701;
		bool flag2 = !flag && P_1.F0702;
		int num = (flag ? 1 : (flag2 ? 2 : 0));
		bool flag3 = (P_1.F0694 == 2 && F0593.WeaponPlanarUvFix) || (P_1.F0694 != 2 && P_1.F0701);
		int num2 = M0637(F0593.ChamsUvAngle);
		SkinnedMeshRenderer val = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
		if (val != null && (Object)(object)val.sharedMesh != (Object)null)
		{
			if ((Object)(object)P_1.F0685 == (Object)null || ((Object)(object)val.sharedMesh != (Object)(object)P_1.F0685 && (Object)(object)val.sharedMesh != (Object)(object)P_1.F0686))
			{
				P_1.F0685 = val.sharedMesh;
				P_1.F0691 = false;
			}
			if (!P_1.F0691 || P_1.F0687 != flag3 || P_1.F0688 != P_2 || P_1.F0689 != num2 || P_1.F0690 != num)
			{
				P_1.F0686 = M0729(P_0, P_1.F0685, P_1.F0694, P_1.F0695, flag3, P_2, num2, flag, flag2);
				P_1.F0687 = flag3;
				P_1.F0688 = P_2;
				P_1.F0689 = num2;
				P_1.F0690 = num;
				P_1.F0691 = true;
			}
			Mesh val2 = P_1.F0686 ?? P_1.F0685;
			if ((Object)(object)val2 != (Object)null && (Object)(object)val.sharedMesh != (Object)(object)val2)
			{
				val.sharedMesh = val2;
			}
		}
		else
		{
			if (!(P_0 is MeshRenderer))
			{
				return;
			}
			MeshFilter val3 = P_1.F0720 ?? (P_1.F0720 = ((Component)P_0).GetComponent<MeshFilter>());
			if ((Object)(object)val3 != (Object)null && (Object)(object)val3.sharedMesh != (Object)null)
			{
				if ((Object)(object)P_1.F0685 == (Object)null || ((Object)(object)val3.sharedMesh != (Object)(object)P_1.F0685 && (Object)(object)val3.sharedMesh != (Object)(object)P_1.F0686))
				{
					P_1.F0685 = val3.sharedMesh;
					P_1.F0691 = false;
				}
				if (!P_1.F0691 || P_1.F0687 != flag3 || P_1.F0688 != P_2 || P_1.F0689 != num2 || P_1.F0690 != num)
				{
					P_1.F0686 = M0729(P_0, P_1.F0685, P_1.F0694, P_1.F0695, flag3, P_2, num2, flag, flag2);
					P_1.F0687 = flag3;
					P_1.F0688 = P_2;
					P_1.F0689 = num2;
					P_1.F0690 = num;
					P_1.F0691 = true;
				}
				Mesh val4 = P_1.F0686 ?? P_1.F0685;
				if ((Object)(object)val4 != (Object)null && (Object)(object)val3.sharedMesh != (Object)(object)val4)
				{
					val3.sharedMesh = val4;
				}
			}
		}
	}

	private static void M0732(T0082 P_0)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0.F0705 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0705);
			P_0.F0705 = null;
			P_0.F0706 = null;
		}
		if ((Object)(object)P_0.F0710 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0710);
			P_0.F0710 = null;
			P_0.F0711 = null;
		}
		if ((Object)(object)P_0.F0715 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0.F0715);
			P_0.F0715 = null;
			P_0.F0716 = null;
		}
		if (!((Object)(object)P_0.F0682 != (Object)null))
		{
			return;
		}
		if (P_0.F0683 != null)
		{
			P_0.F0682.sharedMaterials = P_0.F0683;
		}
		P_0.F0682.shadowCastingMode = P_0.F0684;
		Renderer f = P_0.F0682;
		SkinnedMeshRenderer val = (SkinnedMeshRenderer)(object)((f is SkinnedMeshRenderer) ? f : null);
		if (val != null)
		{
			if (P_0.F0693)
			{
				val.updateWhenOffscreen = P_0.F0692;
			}
			if ((Object)(object)P_0.F0685 != (Object)null && (Object)(object)P_0.F0686 != (Object)null && (Object)(object)val.sharedMesh == (Object)(object)P_0.F0686)
			{
				val.sharedMesh = P_0.F0685;
			}
		}
		else if (P_0.F0682 is MeshRenderer && (Object)(object)P_0.F0685 != (Object)null && (Object)(object)P_0.F0686 != (Object)null)
		{
			MeshFilter component = ((Component)P_0.F0682).GetComponent<MeshFilter>();
			if ((Object)(object)component != (Object)null && (Object)(object)component.sharedMesh == (Object)(object)P_0.F0686)
			{
				component.sharedMesh = P_0.F0685;
			}
		}
	}

	private int M0733(Renderer P_0)
	{
		Transform transform = ((Component)P_0).transform;
		M0711(out var val, out var val2);
		if ((Object)(object)val != (Object)null)
		{
			if (M0709(transform, val.sightModel) || M0709(transform, val.sightHook) || M0709(transform, val.scopeHook))
			{
				return 0;
			}
			if (M0709(transform, val.barrelModel) || M0709(transform, val.barrelHook))
			{
				return 1;
			}
			if (M0709(transform, val.magazineModel) || M0709(transform, val.magazineHook))
			{
				return 2;
			}
			if (M0709(transform, val.gripModel) || M0709(transform, val.gripHook) || M0709(transform, val.tacticalModel) || M0709(transform, val.tacticalHook))
			{
				return 3;
			}
		}
		if ((Object)(object)val2 != (Object)null)
		{
			if (M0709(transform, val2.sightModel) || M0709(transform, val2.sightHook) || M0709(transform, val2.scopeHook))
			{
				return 0;
			}
			if (M0709(transform, val2.barrelModel) || M0709(transform, val2.barrelHook))
			{
				return 1;
			}
			if (M0709(transform, val2.magazineModel) || M0709(transform, val2.magazineHook))
			{
				return 2;
			}
			if (M0709(transform, val2.gripModel) || M0709(transform, val2.gripHook) || M0709(transform, val2.tacticalModel) || M0709(transform, val2.tacticalHook))
			{
				return 3;
			}
		}
		Transform val3 = transform;
		for (int i = 0; i < 4; i++)
		{
			if (!((Object)(object)val3 != (Object)null))
			{
				break;
			}
			string text = ((Object)val3).name ?? "";
			if (text.IndexOf("Sight", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Scope", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Holo", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("RedDot", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Optic", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 0;
			}
			if (text.IndexOf("Barrel", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Muzzle", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Suppress", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Silencer", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 1;
			}
			if (text.IndexOf("Mag", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Clip", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Drum", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 2;
			}
			if (text.IndexOf("Grip", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Tactical", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bipod", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Laser", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Light", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Flash", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Rangefinder", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bayonet", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 3;
			}
			val3 = val3.parent;
		}
		return -1;
	}

	private void M0734(Renderer P_0, int P_1, Zombie P_2 = null, Animal P_3 = null, InteractableVehicle P_4 = null, bool P_5 = false, bool P_6 = false, Player P_7 = null, Transform P_8 = null)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		T0083 t = F0599[P_1];
		int num = Mathf.Clamp(F0593.ChamsMode[P_1], 0, F0591.Length - 1);
		if (P_1 == 2 && F0593.ChamsPerAttachment && !P_6)
		{
			int num2 = M0733(P_0);
			if (num2 >= 0 && (Object)(object)F0600[num2].F0729 != (Object)null)
			{
				t = F0600[num2];
				num = Mathf.Clamp(num2 switch
				{
					2 => F0593.ChamsAttachMagMode, 
					1 => F0593.ChamsAttachBarrelMode, 
					0 => F0593.ChamsAttachSightMode, 
					_ => F0593.ChamsAttachGripMode, 
				}, 0, F0591.Length - 1);
			}
		}
		if ((Object)(object)t.F0729 == (Object)null)
		{
			return;
		}
		bool flag = M0689();
		bool flag2 = !P_6 && (P_1 == 1 || P_1 == 2);
		bool flag3 = P_1 == 7 && F0593.PlayerChamsAlwaysOnTop;
		Material val = null;
		Material val2 = null;
		if (M0642(num))
		{
			val = t.F0732;
			if (flag3 && (Object)(object)t.F0731 != (Object)null)
			{
				val2 = t.F0731;
			}
		}
		else if (M0641(num) | flag3)
		{
			val = (flag2 ? null : t.F0731);
		}
		Material val3 = null;
		if (M0680(num, P_1))
		{
			bool num3 = (flag & flag2) && (num == 4 || num == 11 || (P_1 == 2 && M0713(((Component)P_0).transform)));
			int num4;
			if (!flag2 && P_1 != 3 && (Object)(object)MainCamera.instance != (Object)null)
			{
				Vector3 val4 = ((Component)P_0).transform.position - ((Component)MainCamera.instance).transform.position;
				num4 = ((val4.sqrMagnitude > 1764f) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			bool flag4 = (byte)num4 != 0;
			if (!num3 && !flag4)
			{
				val3 = t.F0733;
			}
		}
		bool flag5 = M0702(((Component)P_0).transform, P_7);
		Transform val5;
		if (P_1 == 2)
		{
			val5 = P_8;
		}
		else
		{
			val5 = ((!flag5 && (Object)(object)P_7 != (Object)null) ? M0701(((Component)P_0).transform, P_7) : null);
		}
		bool flag6 = P_1 == 2 || (Object)(object)val5 != (Object)null;
		bool flag7 = !flag6 && (P_1 == 0 || P_1 == 3 || P_1 == 7) && M0692(P_0, P_7);
		bool flag8 = flag7 && F0593.ChamsHairMode == 0 && (Object)(object)t.F0730 != (Object)null;
		Transform val6;
		if ((Object)(object)val5 != (Object)null)
		{
			val6 = val5;
		}
		else
		{
			val6 = (flag5 ? ((Component)P_0).transform : P_8);
		}
		if (flag8 && M0642(num))
		{
			val = null;
		}
		if ((Object)(object)val3 != (Object)null && (flag7 || M0691(((Component)P_0).transform)))
		{
			val3 = null;
		}
		if (!F0594.TryGetValue(instanceID, out var value))
		{
			T0082 t2 = new T0082
			{
				F0682 = P_0,
				F0683 = P_0.sharedMaterials,
				F0684 = P_0.shadowCastingMode
			};
			SkinnedMeshRenderer val7 = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
			t2.F0692 = val7 != null && val7.updateWhenOffscreen;
			t2.F0693 = P_0 is SkinnedMeshRenderer;
			t2.F0694 = P_1;
			t2.F0695 = val6;
			t2.F0696 = P_2;
			t2.F0697 = P_3;
			t2.F0698 = P_4;
			t2.F0699 = P_7;
			t2.F0700 = P_5;
			t2.F0701 = flag6;
			t2.F0702 = flag5;
			t2.F0703 = flag7;
			t2.F0704 = F0593.ChamsHairMode;
			t2.F0728 = P_6;
			value = t2;
			F0594[instanceID] = value;
		}
		else
		{
			value.F0694 = P_1;
			if ((Object)(object)val6 != (Object)null && (Object)(object)value.F0695 != (Object)(object)val6)
			{
				value.F0695 = val6;
				value.F0691 = false;
			}
			if (value.F0701 != flag6 || value.F0702 != flag5 || value.F0703 != flag7 || value.F0704 != F0593.ChamsHairMode)
			{
				value.F0701 = flag6;
				value.F0702 = flag5;
				value.F0703 = flag7;
				value.F0704 = F0593.ChamsHairMode;
				value.F0691 = false;
			}
			if ((Object)(object)P_2 != (Object)null)
			{
				value.F0696 = P_2;
			}
			if ((Object)(object)P_3 != (Object)null)
			{
				value.F0697 = P_3;
			}
			if ((Object)(object)P_4 != (Object)null)
			{
				value.F0698 = P_4;
			}
			if ((Object)(object)P_7 != (Object)null)
			{
				value.F0699 = P_7;
			}
			value.F0700 = P_5;
			value.F0728 = P_6;
		}
		int num5 = Math.Max(1, (value.F0683 == null) ? 1 : value.F0683.Length);
		M0731(P_0, value, !flag8 && M0645(num));
		if (flag2)
		{
			SkinnedMeshRenderer val8 = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
			if (val8 != null && !val8.updateWhenOffscreen)
			{
				val8.updateWhenOffscreen = true;
			}
		}
		Attachments val9 = null;
		Attachments val10 = null;
		bool flag9 = P_1 == 2 && F0593.GunChamsSkipOptics && value.F0683 != null && num5 > 1;
		if (flag9 || (P_1 == 2 && F0593.GunChamsSkipOptics))
		{
			M0711(out val9, out val10);
		}
		value.F0725 = val9;
		value.F0726 = val10;
		value.F0727 = F0593.GunChamsSkipOptics;
		Material val11 = (flag8 ? t.F0730 : t.F0729);
		bool flag10 = false;
		bool flag11 = false;
		if (value.F0721 == null || value.F0721.Length != num5)
		{
			value.F0721 = new Material[num5];
			flag11 = true;
		}
		Material[] f = value.F0721;
		bool flag12 = flag11;
		for (int i = 0; i < num5; i++)
		{
			Material val12 = ((value.F0683 != null && i < value.F0683.Length) ? value.F0683[i] : null);
			Material val13 = ((flag9 && (Object)(object)val12 != (Object)null && M0712(val12, val9, val10)) ? val12 : val11);
			if ((((Object)(object)val13 == (Object)(object)val12) & flag9) && (Object)(object)val12 != (Object)null)
			{
				flag10 = true;
			}
			if ((Object)(object)f[i] != (Object)(object)val13)
			{
				f[i] = val13;
				flag12 = true;
			}
		}
		bool flag13 = false;
		if (num5 == 1)
		{
			if (((Object)(object)P_0.sharedMaterial != (Object)(object)f[0]) | flag12)
			{
				flag13 = true;
			}
		}
		else
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (flag12 || (Object)(object)P_0.sharedMaterial != (Object)(object)f[0] || !value.F0723 || realtimeSinceStartup >= value.F0724)
			{
				Material[] sharedMaterials = P_0.sharedMaterials;
				bool flag14 = sharedMaterials != null && sharedMaterials.Length == num5;
				if (flag14)
				{
					for (int j = 0; j < num5; j++)
					{
						if ((Object)(object)sharedMaterials[j] != (Object)(object)f[j])
						{
							flag14 = false;
							break;
						}
					}
				}
				flag13 = !flag14;
				value.F0723 = flag14 | flag13;
				value.F0724 = realtimeSinceStartup + 0.45f;
			}
		}
		if (flag13)
		{
			P_0.sharedMaterials = f;
			value.F0722 = f[0];
		}
		if ((int)P_0.shadowCastingMode != 0)
		{
			P_0.shadowCastingMode = (ShadowCastingMode)0;
		}
		if ((Object)(object)value.F0720 == (Object)null && P_0 is MeshRenderer)
		{
			value.F0720 = ((Component)P_0).GetComponent<MeshFilter>();
		}
		if ((Object)(object)val != (Object)null && !flag10)
		{
			M0735(P_0, value.F0685, ref value.F0705, ref value.F0706, ref value.F0707, ref value.F0708, ref value.F0709, value.F0720, val, num5, false, value.F0694, flag2);
		}
		else if ((Object)(object)value.F0705 != (Object)null)
		{
			Object.Destroy((Object)(object)value.F0705);
			value.F0705 = null;
			value.F0706 = null;
			value.F0707 = null;
			value.F0709 = null;
		}
		if ((Object)(object)val2 != (Object)null && !flag10)
		{
			M0735(P_0, value.F0685, ref value.F0710, ref value.F0711, ref value.F0712, ref value.F0713, ref value.F0714, value.F0720, val2, num5, false, value.F0694, flag2);
		}
		else if ((Object)(object)value.F0710 != (Object)null)
		{
			Object.Destroy((Object)(object)value.F0710);
			value.F0710 = null;
			value.F0711 = null;
			value.F0712 = null;
			value.F0714 = null;
		}
		if ((Object)(object)val3 != (Object)null && !flag10)
		{
			M0735(P_0, value.F0685, ref value.F0715, ref value.F0716, ref value.F0717, ref value.F0718, ref value.F0719, value.F0720, val3, num5, true, value.F0694, flag2);
		}
		else if ((Object)(object)value.F0715 != (Object)null)
		{
			Object.Destroy((Object)(object)value.F0715);
			value.F0715 = null;
			value.F0716 = null;
			value.F0717 = null;
			value.F0719 = null;
		}
	}

	private void M0735(Renderer P_0, Mesh P_1, ref GameObject P_2, ref Renderer P_3, ref MeshFilter P_4, ref Material[] P_5, ref Material P_6, MeshFilter P_7, Material P_8, int P_9, bool P_10, int P_11, bool P_12)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		Mesh val = null;
		SkinnedMeshRenderer val2 = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
		if (val2 != null)
		{
			val = val2.sharedMesh;
		}
		else
		{
			MeshFilter val3 = P_7 ?? ((Component)P_0).GetComponent<MeshFilter>();
			if ((Object)(object)val3 != (Object)null)
			{
				val = val3.sharedMesh;
			}
		}
		Mesh val4 = P_1 ?? val;
		Mesh val5 = (P_10 ? M0730(val4, P_11) : null);
		if (P_10 && (Object)(object)val5 == (Object)null)
		{
			if ((Object)(object)P_2 != (Object)null)
			{
				Object.Destroy((Object)(object)P_2);
				P_2 = null;
				P_3 = null;
				P_4 = null;
				P_6 = null;
			}
			return;
		}
		Mesh val6 = (P_10 ? val5 : val);
		bool flag = false;
		if ((Object)(object)P_2 == (Object)null)
		{
			GameObject val7 = new GameObject("__thojyy_chams_fx")
			{
				hideFlags = (HideFlags)61
			};
			val7.layer = ((Component)P_0).gameObject.layer;
			val7.transform.SetParent(((Component)P_0).transform, false);
			val7.transform.localPosition = Vector3.zero;
			val7.transform.localRotation = Quaternion.identity;
			val7.transform.localScale = Vector3.one;
			SkinnedMeshRenderer val8 = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
			if (val8 != null)
			{
				SkinnedMeshRenderer val9 = val7.AddComponent<SkinnedMeshRenderer>();
				val9.sharedMesh = val6 ?? val8.sharedMesh;
				val9.bones = val8.bones;
				val9.rootBone = val8.rootBone;
				val9.updateWhenOffscreen = P_12 || val8.updateWhenOffscreen;
				((Renderer)val9).shadowCastingMode = (ShadowCastingMode)0;
				((Renderer)val9).receiveShadows = false;
				((Renderer)val9).motionVectorGenerationMode = (MotionVectorGenerationMode)2;
				P_3 = (Renderer)(object)val9;
				P_4 = null;
			}
			else
			{
				if (!(P_0 is MeshRenderer))
				{
					Object.Destroy((Object)(object)val7);
					return;
				}
				MeshFilter val10 = P_7 ?? ((Component)P_0).GetComponent<MeshFilter>();
				if ((Object)(object)val10 == (Object)null || (Object)(object)val10.sharedMesh == (Object)null)
				{
					Object.Destroy((Object)(object)val7);
					return;
				}
				MeshFilter val11 = val7.AddComponent<MeshFilter>();
				val11.sharedMesh = val6 ?? val10.sharedMesh;
				P_4 = val11;
				MeshRenderer val12 = val7.AddComponent<MeshRenderer>();
				((Renderer)val12).shadowCastingMode = (ShadowCastingMode)0;
				((Renderer)val12).receiveShadows = false;
				((Renderer)val12).motionVectorGenerationMode = (MotionVectorGenerationMode)2;
				P_3 = (Renderer)(object)val12;
			}
			P_2 = val7;
			P_6 = null;
			flag = true;
		}
		if (!((Object)(object)P_3 != (Object)null))
		{
			return;
		}
		Renderer obj = P_3;
		SkinnedMeshRenderer val13 = (SkinnedMeshRenderer)(object)((obj is SkinnedMeshRenderer) ? obj : null);
		if (val13 != null)
		{
			SkinnedMeshRenderer val14 = (SkinnedMeshRenderer)(object)((P_0 is SkinnedMeshRenderer) ? P_0 : null);
			if (val14 != null)
			{
				Mesh val15 = val6 ?? val14.sharedMesh;
				if ((Object)(object)val13.sharedMesh != (Object)(object)val15)
				{
					val13.sharedMesh = val15;
					val13.bones = val14.bones;
				}
				if ((Object)(object)val13.rootBone != (Object)(object)val14.rootBone)
				{
					val13.rootBone = val14.rootBone;
				}
				bool flag2 = P_12 || val14.updateWhenOffscreen;
				if (val13.updateWhenOffscreen != flag2)
				{
					val13.updateWhenOffscreen = flag2;
				}
				if (((Renderer)val13).enabled != ((Renderer)val14).enabled)
				{
					((Renderer)val13).enabled = ((Renderer)val14).enabled;
				}
				goto IL_0384;
			}
		}
		if (P_3 is MeshRenderer)
		{
			MeshFilter val16 = P_4 ?? (P_4 = ((Component)P_3).GetComponent<MeshFilter>());
			MeshFilter val17 = P_7 ?? ((Component)P_0).GetComponent<MeshFilter>();
			Mesh val18 = val6 ?? (((Object)(object)val17 != (Object)null) ? val17.sharedMesh : null);
			if ((Object)(object)val16 != (Object)null && (Object)(object)val18 != (Object)null && (Object)(object)val16.sharedMesh != (Object)(object)val18)
			{
				val16.sharedMesh = val18;
			}
			if (P_3.enabled != P_0.enabled)
			{
				P_3.enabled = P_0.enabled;
			}
		}
		goto IL_0384;
		IL_0384:
		bool flag3 = P_5 == null || P_5.Length != P_9;
		if ((flag | flag3) || (Object)(object)P_6 != (Object)(object)P_8 || (P_9 == 1 && (Object)(object)P_3.sharedMaterial != (Object)(object)P_8))
		{
			if (flag3)
			{
				P_5 = new Material[P_9];
			}
			for (int i = 0; i < P_9; i++)
			{
				P_5[i] = P_8;
			}
			P_3.sharedMaterials = P_5;
			P_6 = P_8;
		}
	}

	private void M0736(bool P_0)
	{
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		if (F0594.Count == 0)
		{
			return;
		}
		F0674.Clear();
		if (!P_0)
		{
			foreach (KeyValuePair<int, T0082> item in F0594)
			{
				T0082 value = item.Value;
				if ((Object)(object)value.F0682 == (Object)null || !F0593.ChamsEnabled[value.F0694] || ((Object)(object)value.F0696 != (Object)null && value.F0696.isDead) || ((Object)(object)value.F0697 != (Object)null && value.F0697.isDead) || ((Object)(object)value.F0698 != (Object)null && value.F0698.isExploded) || ((Object)(object)value.F0699 != (Object)null && (Object)(object)value.F0699.life != (Object)null && value.F0699.life.isDead))
				{
					F0674.Add(item.Key);
				}
			}
			for (int i = 0; i < F0674.Count; i++)
			{
				int key = F0674[i];
				if (F0594.TryGetValue(key, out var value2))
				{
					M0732(value2);
					F0594.Remove(key);
				}
			}
			return;
		}
		Camera instance = MainCamera.instance;
		bool flag = (Object)(object)instance != (Object)null;
		Vector3 val = (flag ? ((Component)instance).transform.position : Vector3.zero);
		float num = (F0593.ZombieMaxDistance + 8f) * (F0593.ZombieMaxDistance + 8f);
		float num2 = (F0593.AnimalMaxDistance + 8f) * (F0593.AnimalMaxDistance + 8f);
		float num3 = (F0593.VehicleMaxDistance + 12f) * (F0593.VehicleMaxDistance + 12f);
		float num4 = (F0593.ItemMaxDistance + 8f) * (F0593.ItemMaxDistance + 8f);
		float num5 = (F0593.PlayerMaxDistance + 12f) * (F0593.PlayerMaxDistance + 12f);
		Attachments val2 = null;
		Attachments val3 = null;
		bool flag2 = false;
		foreach (KeyValuePair<int, T0082> item2 in F0594)
		{
			T0082 value3 = item2.Value;
			Renderer f = value3.F0682;
			if ((Object)(object)f == (Object)null || !F0593.ChamsEnabled[value3.F0694] || !f.enabled || !((Component)f).gameObject.activeInHierarchy)
			{
				F0674.Add(item2.Key);
				continue;
			}
			Vector3 val4;
			if ((Object)(object)value3.F0696 != (Object)null)
			{
				if (value3.F0696.isDead)
				{
					goto IL_031d;
				}
				if (flag)
				{
					val4 = ((Component)value3.F0696).transform.position - val;
					if (val4.sqrMagnitude > num)
					{
						goto IL_031d;
					}
				}
			}
			if ((Object)(object)value3.F0697 != (Object)null)
			{
				if (value3.F0697.isDead)
				{
					goto IL_0378;
				}
				if (flag)
				{
					val4 = ((Component)value3.F0697).transform.position - val;
					if (val4.sqrMagnitude > num2)
					{
						goto IL_0378;
					}
				}
			}
			if ((Object)(object)value3.F0698 != (Object)null)
			{
				if (value3.F0698.isExploded)
				{
					goto IL_03d3;
				}
				if (flag)
				{
					val4 = ((Component)value3.F0698).transform.position - val;
					if (val4.sqrMagnitude > num3)
					{
						goto IL_03d3;
					}
				}
			}
			if ((Object)(object)value3.F0699 != (Object)null)
			{
				if ((Object)(object)value3.F0699.life == (Object)null || value3.F0699.life.isDead)
				{
					goto IL_0452;
				}
				if ((value3.F0694 == 7) & flag)
				{
					val4 = ((Component)value3.F0699).transform.position - val;
					if (val4.sqrMagnitude > num5)
					{
						goto IL_0452;
					}
				}
			}
			if ((value3.F0694 == 6) & flag)
			{
				val4 = ((Component)f).transform.position - val;
				if (val4.sqrMagnitude > num4)
				{
					F0674.Add(item2.Key);
					continue;
				}
			}
			if (value3.F0703 && F0593.ChamsHairMode == 2)
			{
				F0674.Add(item2.Key);
			}
			else if (value3.F0700 && !F0593.ChamsIncludeRagdolls)
			{
				F0674.Add(item2.Key);
			}
			else
			{
				if (value3.F0694 != 2)
				{
					continue;
				}
				if (value3.F0728 && !F0593.GunChamsIncludeHolstered)
				{
					F0674.Add(item2.Key);
				}
				else if (F0593.GunChamsSkipOptics)
				{
					if (!flag2)
					{
						M0711(out val2, out val3);
						flag2 = true;
					}
					if (!value3.F0727 || (Object)(object)val2 != (Object)(object)value3.F0725 || (Object)(object)val3 != (Object)(object)value3.F0726)
					{
						value3.F0725 = val2;
						value3.F0726 = val3;
						value3.F0727 = true;
						if (M0714(f))
						{
							F0674.Add(item2.Key);
						}
					}
				}
				else
				{
					value3.F0727 = false;
				}
			}
			continue;
			IL_03d3:
			F0674.Add(item2.Key);
			continue;
			IL_0452:
			F0674.Add(item2.Key);
			continue;
			IL_0378:
			F0674.Add(item2.Key);
			continue;
			IL_031d:
			F0674.Add(item2.Key);
		}
		for (int j = 0; j < F0674.Count; j++)
		{
			int key2 = F0674[j];
			if (F0594.TryGetValue(key2, out var value4))
			{
				M0732(value4);
				F0594.Remove(key2);
			}
		}
	}

	private void M0737()
	{
		HashSet<Mesh> hashSet = new HashSet<Mesh>();
		foreach (T0082 value2 in F0594.Values)
		{
			if ((Object)(object)value2.F0686 != (Object)null)
			{
				hashSet.Add(value2.F0686);
			}
		}
		F0604.Clear();
		foreach (KeyValuePair<T0081, Mesh> item in F0601)
		{
			if ((Object)(object)item.Value == (Object)null || !hashSet.Contains(item.Value))
			{
				F0604.Add(item.Key);
			}
		}
		for (int i = 0; i < F0604.Count; i++)
		{
			T0081 key = F0604[i];
			if (F0601.TryGetValue(key, out var value) && (Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
			F0601.Remove(key);
		}
		F0604.Clear();
	}

	private static bool M0738(SkinnedMeshRenderer P_0, Mesh P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, out float P_5, out float P_6, out float P_7, out float P_8, out float P_9)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		P_5 = (P_6 = (P_7 = 0f));
		P_8 = (P_9 = 1f);
		Transform[] array = (((Object)(object)P_0 != (Object)null) ? P_0.bones : null);
		Matrix4x4[] array2 = (((Object)(object)P_1 != (Object)null) ? P_1.bindposes : null);
		if (array == null || array2 == null || array.Length == 0 || array2.Length != array.Length)
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < array.Length; i++)
		{
			Transform val = array[i];
			if (!((Object)(object)val == (Object)null))
			{
				string text = ((Object)val).name ?? "";
				if (num < 0 && (text.IndexOf("Skull", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Head", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num = i;
				}
				else if (num2 < 0 && (text.IndexOf("Pelvis", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hips", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num2 = i;
				}
			}
		}
		if (num < 0 || num2 < 0 || num == num2)
		{
			return false;
		}
		Matrix4x4 inverse = array2[num].inverse;
		Vector3 val2 = inverse.MultiplyPoint3x4(Vector3.zero);
		inverse = array2[num2].inverse;
		Vector3 val3 = inverse.MultiplyPoint3x4(Vector3.zero);
		float num3 = Mathf.Abs(Vector3.Dot(val2 - val3, P_3));
		if (num3 < 0.15f)
		{
			return false;
		}
		float num4 = Vector3.Dot(val3, P_3);
		P_5 = Vector3.Dot(val3, P_2);
		P_7 = Vector3.Dot(val3, P_4);
		P_6 = num4 - num3 * 1.18f;
		P_9 = Mathf.Max(0.85f, num3 * 2.6f);
		P_8 = Mathf.Max(0.65f, num3 * 1.62f);
		return true;
	}

	public void DisableAllChams()
	{
		foreach (T0082 value in F0594.Values)
		{
			try
			{
				M0732(value);
			}
			catch
			{
			}
		}
		F0594.Clear();
		F0638.Clear();
		F0666.Clear();
	}

	public void M0740()
	{
		DisableAllChams();
		M0679();
		F0667 = Array.Empty<InteractableObjectNPC>();
		F0661 = 0f;
		for (int i = 0; i < F0599.Length; i++)
		{
			M0741(F0599[i]);
		}
		for (int j = 0; j < F0600.Length; j++)
		{
			M0741(F0600[j]);
		}
		if ((Object)(object)F0606 != (Object)null)
		{
			Object.Destroy((Object)(object)F0606);
		}
		if ((Object)(object)F0607 != (Object)null)
		{
			Object.Destroy((Object)(object)F0607);
		}
		if ((Object)(object)F0608 != (Object)null)
		{
			Object.Destroy((Object)(object)F0608);
		}
		if ((Object)(object)F0609 != (Object)null)
		{
			Object.Destroy((Object)(object)F0609);
		}
		if ((Object)(object)F0610 != (Object)null)
		{
			Object.Destroy((Object)(object)F0610);
		}
		if ((Object)(object)F0611 != (Object)null)
		{
			Object.Destroy((Object)(object)F0611);
		}
		if ((Object)(object)F0612 != (Object)null)
		{
			Object.Destroy((Object)(object)F0612);
		}
		if ((Object)(object)F0613 != (Object)null)
		{
			Object.Destroy((Object)(object)F0613);
		}
		if ((Object)(object)F0614 != (Object)null)
		{
			Object.Destroy((Object)(object)F0614);
		}
		if ((Object)(object)F0615 != (Object)null)
		{
			Object.Destroy((Object)(object)F0615);
		}
		if ((Object)(object)F0616 != (Object)null)
		{
			Object.Destroy((Object)(object)F0616);
		}
		if ((Object)(object)F0617 != (Object)null)
		{
			Object.Destroy((Object)(object)F0617);
		}
		if ((Object)(object)F0618 != (Object)null)
		{
			Object.Destroy((Object)(object)F0618);
		}
		if ((Object)(object)F0619 != (Object)null)
		{
			Object.Destroy((Object)(object)F0619);
		}
		if ((Object)(object)F0620 != (Object)null)
		{
			Object.Destroy((Object)(object)F0620);
		}
		if ((Object)(object)F0621 != (Object)null)
		{
			Object.Destroy((Object)(object)F0621);
		}
		if ((Object)(object)F0622 != (Object)null)
		{
			Object.Destroy((Object)(object)F0622);
		}
		if ((Object)(object)F0623 != (Object)null)
		{
			Object.Destroy((Object)(object)F0623);
		}
		if ((Object)(object)F0624 != (Object)null)
		{
			Object.Destroy((Object)(object)F0624);
		}
		if ((Object)(object)F0625 != (Object)null)
		{
			Object.Destroy((Object)(object)F0625);
		}
		if ((Object)(object)F0628 != (Object)null)
		{
			Object.Destroy((Object)(object)F0628);
			F0628 = null;
		}
		F0606 = (F0607 = (F0608 = (F0609 = (F0610 = (F0611 = null)))));
		F0612 = (F0613 = (F0614 = (F0615 = null)));
		F0616 = (F0617 = (F0618 = null));
		F0619 = (F0620 = (F0621 = (F0622 = null)));
		F0623 = (F0624 = (F0625 = null));
		foreach (Texture2D value in F0595.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		F0595.Clear();
		foreach (Mesh value2 in F0601.Values)
		{
			if ((Object)(object)value2 != (Object)null)
			{
				Object.Destroy((Object)(object)value2);
			}
		}
		F0601.Clear();
		foreach (Mesh value3 in F0602.Values)
		{
			if ((Object)(object)value3 != (Object)null)
			{
				Object.Destroy((Object)(object)value3);
			}
		}
		F0602.Clear();
		F0603.Clear();
		LastNonReadableMeshName = "";
	}

	private static void M0741(T0083 P_0)
	{
		if (P_0 != null)
		{
			if ((Object)(object)P_0.F0729 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0729);
			}
			if ((Object)(object)P_0.F0730 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0730);
			}
			if ((Object)(object)P_0.F0731 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0731);
			}
			if ((Object)(object)P_0.F0732 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0732);
			}
			if ((Object)(object)P_0.F0733 != (Object)null)
			{
				Object.Destroy((Object)(object)P_0.F0733);
			}
			P_0.F0729 = (P_0.F0730 = (P_0.F0731 = (P_0.F0732 = (P_0.F0733 = null))));
			P_0.M0742();
		}
	}
}
