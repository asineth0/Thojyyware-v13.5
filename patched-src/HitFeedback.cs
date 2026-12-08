using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Networking;

public class HitFeedback
{
	public struct T0093
	{
		public string Name;

		public string FilePath;

		public bool IsBuiltIn;

		public AudioClip Clip;

		public bool Loading;
	}

	public struct T0094
	{
		public string Victim;

		public string Weapon;

		public bool Headshot;

		public int Distance;

		public float SpawnTime;
	}

	public struct T0095
	{
		public string Victim;

		public string Bone;

		public float Damage;

		public int Distance;

		public bool Headshot;

		public bool Killed;

		public float SpawnTime;

		public string CachedMsg;
	}

	private struct T0096
	{
		public Vector3 WorldPos;

		public string Label;

		public Color Accent;

		public float SpawnTime;

		public float Duration;

		public bool IsKill;

		public float SeedAngle;
	}

	private struct T0097
	{
		public Player PlayerRef;

		public float EstHp;

		public float LastHitTime;

		public int HitCount;
	}

	private struct T0098
	{
		public Player PlayerRef;

		public int EntityId;

		public string VictimName;

		public string BoneName;

		public float EstimatedDamage;

		public int Distance;

		public Vector3 Position;

		public bool Headshot;

		public float TimeCreated;

		public bool HitPlayed;

		public bool FromClientHit;
	}

	private abstract class T0099
	{
		public GameObject F0887;

		public float F0888;

		public readonly List<Material> F0889 = new List<Material>(4);

		public virtual void Update(float P_0)
		{
		}

		public virtual void DisposeFx()
		{
			for (int i = 0; i < F0889.Count; i++)
			{
				if ((Object)(object)F0889[i] != (Object)null)
				{
					Object.Destroy((Object)(object)F0889[i]);
				}
			}
			F0889.Clear();
		}
	}

	private sealed class T0100 : T0099
	{
	}

	private sealed class T0101 : T0099
	{
		public Transform F0890;

		public Material F0891;

		public Light F0892;

		public float F0893;

		public float F0894;

		public float F0895;

		public float F0896;

		public float F0897;

		public float F0898;

		public float F0899;

		public float F0900;

		public bool F0901;

		public bool F0902;

		public Color F0903;

		public override void Update(float P_0)
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			float num = P_0 - F0893 - F0895;
			if (num < 0f)
			{
				if ((Object)(object)F0890 != (Object)null && ((Component)F0890).gameObject.activeSelf)
				{
					((Component)F0890).gameObject.SetActive(false);
				}
				if ((Object)(object)F0892 != (Object)null)
				{
					F0892.intensity = 0f;
				}
				return;
			}
			if ((Object)(object)F0890 != (Object)null && !((Component)F0890).gameObject.activeSelf)
			{
				((Component)F0890).gameObject.SetActive(true);
			}
			float num2 = Mathf.Clamp01(num / Mathf.Max(0.02f, F0894));
			float num3 = (F0902 ? FxTextureLibrary.EaseOutQuint(num2) : FxTextureLibrary.EaseOutCubic(num2));
			float num4 = Mathf.Lerp(F0896, F0897, num3);
			float num5 = (1f - num2) * (1f - num2);
			if ((Object)(object)F0890 != (Object)null)
			{
				F0890.localScale = new Vector3(num4, num4, 1f);
				if (F0901)
				{
					F0890.localRotation = Quaternion.Euler(90f, F0900 + num * F0898, 0f);
				}
				else
				{
					Camera instance = MainCamera.instance;
					if ((Object)(object)instance != (Object)null)
					{
						Vector3 val = ((Component)instance).transform.position - F0890.position;
						if (val.sqrMagnitude > 0.0001f)
						{
							F0890.rotation = Quaternion.LookRotation(-val.normalized, ((Component)instance).transform.up) * Quaternion.Euler(0f, 0f, F0900 + num * F0898);
						}
					}
				}
			}
			if ((Object)(object)F0891 != (Object)null)
			{
				Color val2 = new Color(F0903.r, F0903.g, F0903.b, F0903.a * num5);
				FxTextureLibrary.SetMaterialColor(F0891, val2);
			}
			if ((Object)(object)F0892 != (Object)null)
			{
				F0892.intensity = F0899 * num5;
			}
		}
	}

	private sealed class T0102 : T0099
	{
		public LineRenderer[] F0904;

		public Vector3[][] F0905;

		public Transform[] F0906;

		public Material[] F0907;

		public Light F0908;

		public float F0909;

		public float F0910;

		public float F0911;

		public Color F0912;

		public bool F0913;

		public override void Update(float P_0)
		{
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			float num = P_0 - F0909;
			float num2 = Mathf.Clamp01(num / Mathf.Max(0.02f, F0910));
			float num3 = 1f - FxTextureLibrary.EaseOutCubic(num2);
			float num4 = 0.72f + 0.28f * Mathf.Sin(num * (F0913 ? 78f : 110f));
			if ((Object)(object)F0908 != (Object)null)
			{
				F0908.intensity = num3 * num3 * num4 * F0911;
			}
			if (F0904 != null)
			{
				for (int i = 0; i < F0904.Length; i++)
				{
					LineRenderer val = F0904[i];
					if ((Object)(object)val == (Object)null)
					{
						continue;
					}
					if (F0905 != null && i < F0905.Length && F0905[i] != null)
					{
						Vector3[] array = F0905[i];
						float num5 = ((i == 0) ? 0.14f : 0.1f) * num3;
						for (int j = 1; j < array.Length - 1; j++)
						{
							float num6 = Mathf.Sin(num * 65f + (float)j * 2.1f + (float)i * 3.7f);
							float num7 = Mathf.Cos(num * 52f + (float)j * 1.7f - (float)i * 2.3f);
							val.SetPosition(j, array[j] + new Vector3(num6, 0f, num7) * num5);
						}
					}
					Color startColor = val.startColor;
					startColor.a = num3 * num4;
					val.startColor = startColor;
					Color endColor = val.endColor;
					endColor.a = num3 * 0.75f * num4;
					val.endColor = endColor;
				}
			}
			if (F0907 == null)
			{
				return;
			}
			for (int k = 0; k < F0907.Length; k++)
			{
				if (!((Object)(object)F0907[k] == (Object)null))
				{
					Color f = F0912;
					f.a = num3 * num4;
					FxTextureLibrary.SetMaterialColor(F0907[k], f);
				}
			}
		}
	}

	private sealed class T0103 : T0099
	{
		public Transform F0914;

		public Transform F0915;

		public Material F0916;

		public Material F0917;

		public float F0918;

		public float F0919;

		public Color F0920;

		public override void Update(float P_0)
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Clamp01((P_0 - F0918) / Mathf.Max(0.05f, F0919));
			float num2 = ((num < 0.2f) ? FxTextureLibrary.EaseOutCubic(num / 0.2f) : 1f);
			float num3 = ((num < 0.25f) ? 1f : (1f - FxTextureLibrary.EaseInOutSine((num - 0.25f) / 0.75f)));
			float num4 = Mathf.Lerp(0.18f, 0.72f, num2) * Mathf.Lerp(1f, 0.22f, num);
			float num5 = Mathf.Lerp(0.35f, 1.85f, num2) * Mathf.Lerp(1f, 0.45f, num);
			float num6 = Mathf.Lerp(14f, 34f, FxTextureLibrary.EaseOutCubic(num));
			if ((Object)(object)F0914 != (Object)null)
			{
				F0914.localScale = new Vector3(num4, num6, num4);
				F0914.localRotation = Quaternion.Euler(0f, P_0 * 90f, 0f);
			}
			if ((Object)(object)F0915 != (Object)null)
			{
				F0915.localScale = new Vector3(num5, num6 * 0.92f, num5);
				F0915.localRotation = Quaternion.Euler(0f, (0f - P_0) * 55f, 0f);
			}
			if ((Object)(object)F0916 != (Object)null)
			{
				Color val = Color.Lerp(F0920, Color.white, 0.55f);
				val.a = num3 * 0.82f;
				FxTextureLibrary.SetMaterialColor(F0916, val);
			}
			if ((Object)(object)F0917 != (Object)null)
			{
				Color f = F0920;
				f.a = num3 * 0.46f;
				FxTextureLibrary.SetMaterialColor(F0917, f);
			}
		}
	}

	private sealed class T0104 : T0099
	{
		public Transform F0921;

		public Material F0922;

		public float F0923;

		public float F0924;

		public Color F0925;

		public override void Update(float P_0)
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)F0921 == (Object)null)
			{
				return;
			}
			float num = P_0 - F0923;
			if (num < F0924)
			{
				float num2 = FxTextureLibrary.EaseInOutSine(Mathf.Clamp01(num / F0924));
				float num3 = Mathf.Lerp(0.85f, 0.14f, num2);
				F0921.localScale = Vector3.one * num3;
				if ((Object)(object)F0922 != (Object)null)
				{
					FxTextureLibrary.SetMaterialColor(F0922, Color.Lerp(F0925 * 0.35f, Color.white, num2 * 0.65f));
				}
				return;
			}
			float num4 = Mathf.Clamp01((num - F0924) / 0.14f);
			float num5 = Mathf.Lerp(0.14f, 1.55f, FxTextureLibrary.EaseOutQuint(num4));
			F0921.localScale = Vector3.one * num5;
			if ((Object)(object)F0922 != (Object)null)
			{
				Color f = F0925;
				f.a = 1f - num4;
				FxTextureLibrary.SetMaterialColor(F0922, f);
			}
		}
	}

	private sealed class T0105 : T0099
	{
		public Transform F0926;

		public Vector3 F0927;

		public Vector3 F0928;

		public Transform F0929;

		public ParticleSystem F0930;

		public ParticleSystem F0931;

		public float F0932;

		public float F0933;

		private bool F0934;

		public HashSet<Transform> F0935;

		public override void Update(float P_0)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			float num = Mathf.Clamp01((P_0 - F0932) / Mathf.Max(0.1f, F0933));
			float num2 = FxTextureLibrary.EaseInOutSine(num);
			if ((Object)(object)F0926 != (Object)null)
			{
				float num3 = Mathf.Max(0.001f, 1f - num2);
				F0926.localScale = F0927 * num3;
				if ((Object)(object)F0929 != (Object)null)
				{
					F0929.position = F0926.position + Vector3.up * Mathf.Lerp(0.45f, 0.85f, num2);
				}
			}
			else if ((Object)(object)F0929 != (Object)null)
			{
				F0929.position = F0928 + Vector3.up * Mathf.Lerp(0.45f, 0.85f, num2);
			}
			if (!F0934 && num >= 0.82f)
			{
				F0934 = true;
				if ((Object)(object)F0930 != (Object)null)
				{
					F0930.Stop(false, (ParticleSystemStopBehavior)1);
				}
				if ((Object)(object)F0931 != (Object)null)
				{
					F0931.Stop(false, (ParticleSystemStopBehavior)1);
				}
			}
		}

		public override void DisposeFx()
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)F0926 != (Object)null)
			{
				F0926.localScale = F0927;
				Renderer[] componentsInChildren = ((Component)F0926).GetComponentsInChildren<Renderer>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if ((Object)(object)componentsInChildren[i] != (Object)null)
					{
						componentsInChildren[i].enabled = false;
					}
				}
				F0935?.Remove(F0926);
			}
			base.DisposeFx();
		}
	}

	private static readonly Dictionary<int, T0097> F0824 = new Dictionary<int, T0097>(64);

	public static readonly string[] F0825 = new string[5] { "Cyber Sparks", "Blood Mist", "Neon Splash", "Electric Arc", "Starlight Pop" };

	public static readonly string[] F0826 = new string[6] { "Sky Lightning", "Soul Pillar", "Confetti Fireworks", "Nova Shockwave", "Void Implosion", "Coin Fountain" };

	private static readonly string[] F0827 = new string[20]
	{
		"01_Skeet_Gamesense.wav", "02_Neverlose.wav", "03_Fatality.wav", "04_Primordial.wav", "05_CS_Headshot.wav", "06_Rust_Headshot.wav", "07_COD_Hitmarker.wav", "08_TF2_Crit.wav", "09_Quake_Hit.wav", "10_Minecraft_Crit.wav",
		"11_Soft_Bell.wav", "12_Apple_Pay.wav", "13_Vine_Boom.mp3", "14_Metal_Pipe.mp3", "15_Taco_Bell.mp3", "16_Bonk.wav", "17_Bruh.mp3", "18_Get_Out.mp3", "19_Fortnite_Knocked.mp3", "20_Windows_Error.mp3"
	};

	private static readonly string[] F0828 = new string[20]
	{
		"Skeet / Gamesense", "Neverlose", "Fatality", "Primordial", "CS2 Headshot", "Rust Headshot", "COD Hitmarker", "TF2 Crit", "Quake Hit", "Minecraft Crit",
		"Soft Bell", "Apple Pay", "Vine Boom [Meme]", "Metal Pipe [Meme]", "Taco Bell [Meme]", "Bonk [Meme]", "Bruh [Meme]", "Get Out! [Meme]", "Fortnite Knocked [Meme]", "Windows Error [Meme]"
	};

	private readonly CheatConfig F0829;

	private readonly MonoBehaviour F0830;

	private readonly List<T0093> F0831 = new List<T0093>(32);

	private string[] F0832 = new string[0];

	private readonly List<T0098> F0833 = new List<T0098>(16);

	private readonly List<T0094> F0834 = new List<T0094>(16);

	private readonly List<T0095> F0835 = new List<T0095>(16);

	private readonly List<T0096> F0836 = new List<T0096>(16);

	private readonly Dictionary<int, float> F0837 = new Dictionary<int, float>(64);

	private readonly HashSet<int> F0838 = new HashSet<int>();

	private readonly HashSet<Transform> F0839 = new HashSet<Transform>();

	private readonly List<T0099> F0840 = new List<T0099>(32);

	private readonly HashSet<object> F0841 = new HashSet<object>();

	private readonly List<object> F0842 = new List<object>(16);

	private readonly HashSet<BulletInfo> F0843 = new HashSet<BulletInfo>();

	private readonly Dictionary<BulletInfo, Vector3> F0844 = new Dictionary<BulletInfo, Vector3>(16);

	private readonly List<BulletInfo> F0845 = new List<BulletInfo>(16);

	private static readonly FieldInfo F0846 = typeof(PlayerLifeUI).GetField("activeHitmarkers", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F0847 = typeof(SleekHitmarker).GetField("neImage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F0848 = typeof(UseableGun).GetField("bullets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly AudioClip[] F0849 = new AudioClip[6];

	private readonly AudioClip[] F0850 = new AudioClip[6];

	private int F0851;

	private float F0852 = -100f;

	private AudioSource F0853;

	private AudioSource F0854;

	private AudioSource F0855;

	private GameObject F0856;

	private Material F0857;

	private Material F0858;

	private Material F0859;

	private Material F0860;

	private Material F0861;

	private Material F0862;

	private Material F0863;

	private Material F0864;

	private Material F0865;

	private bool F0866;

	private bool F0867;

	private float F0868 = -10f;

	private float F0869 = -10f;

	private int F0870 = -1;

	private int F0871 = -1;

	[CompilerGenerated]
	private static float F0872;

	[CompilerGenerated]
	private string F0873;

	[CompilerGenerated]
	private int F0874;

	[CompilerGenerated]
	private string F0875;

	[CompilerGenerated]
	private string F0876;

	[CompilerGenerated]
	private float F0877;

	[CompilerGenerated]
	private float F0878 = -100f;

	[CompilerGenerated]
	private bool F0879;

	[CompilerGenerated]
	private bool F0880;

	private static readonly string[] F0881 = new string[6] { "DOUBLE KILL", "TRIPLE KILL", "ULTRA KILL", "RAMPAGE", "UNSTOPPABLE", "GODLIKE" };

	private static readonly string[] F0882 = new string[6] { "2x ELIMINATION", "3x HAT TRICK", "4x UNRELENTING", "5x DOMINATING", "6x WICKED SICK", "7+ BEYOND GODLIKE" };

	private static readonly string[] F0883 = new string[6] { "double", "triple", "ultra", "rampage", "unstoppable", "godlike" };

	private static readonly int[] F0884 = new int[16]
	{
		230, 230, 230, 230, 307, 409, 512, 614, 768, 614,
		512, 409, 307, 230, 230, 230
	};

	private static readonly int[] F0885 = new int[7] { 256, 512, 0, 192, 240, 460, 392 };

	private static readonly int[] F0886 = new int[7] { 0, -256, 0, 64, 0, -208, -232 };

	public static float KillHeat
	{
		[CompilerGenerated]
		get
		{
			return F0872;
		}
		[CompilerGenerated]
		private set
		{
			F0872 = value;
		}
	}

	public string SoundsDirectory
	{
		[CompilerGenerated]
		get
		{
			return F0873;
		}
		[CompilerGenerated]
		private set
		{
			F0873 = value;
		}
	}

	public IReadOnlyList<T0093> Sounds => F0831;

	public IReadOnlyList<T0094> RecentKills => F0834;

	public string[] SoundNames => F0832;

	public int SoundCount => F0831.Count;

	public int AnnouncerCustomCount
	{
		[CompilerGenerated]
		get
		{
			return F0874;
		}
		[CompilerGenerated]
		private set
		{
			F0874 = value;
		}
	}

	public string ActiveStreakTitle
	{
		[CompilerGenerated]
		get
		{
			return F0875;
		}
		[CompilerGenerated]
		private set
		{
			F0875 = value;
		}
	}

	public string ActiveStreakSub
	{
		[CompilerGenerated]
		get
		{
			return F0876;
		}
		[CompilerGenerated]
		private set
		{
			F0876 = value;
		}
	}

	public float ActiveStreakExpire
	{
		[CompilerGenerated]
		get
		{
			return F0877;
		}
		[CompilerGenerated]
		private set
		{
			F0877 = value;
		}
	}

	public float LastHitConfirmTime
	{
		[CompilerGenerated]
		get
		{
			return F0878;
		}
		[CompilerGenerated]
		private set
		{
			F0878 = value;
		}
	}

	public bool LastHitConfirmHeadshot
	{
		[CompilerGenerated]
		get
		{
			return F0879;
		}
		[CompilerGenerated]
		private set
		{
			F0879 = value;
		}
	}

	public bool LastHitConfirmKill
	{
		[CompilerGenerated]
		get
		{
			return F0880;
		}
		[CompilerGenerated]
		private set
		{
			F0880 = value;
		}
	}

	public static bool M1209(Player P_0, out float P_1, out int P_2)
	{
		P_1 = 100f;
		P_2 = 0;
		if ((Object)(object)P_0 == (Object)null || ((Object)(object)P_0.life != (Object)null && P_0.life.isDead))
		{
			return false;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!F0824.TryGetValue(instanceID, out var value) || (Object)(object)value.PlayerRef != (Object)(object)P_0)
		{
			return false;
		}
		if (Time.realtimeSinceStartup - value.LastHitTime > 22f)
		{
			return false;
		}
		P_1 = value.EstHp;
		P_2 = value.HitCount;
		return true;
	}

	public HitFeedback(CheatConfig P_0, MonoBehaviour P_1)
	{
		F0829 = P_0;
		F0830 = P_1;
		SoundsDirectory = M1210();
	}

	private static string M1210()
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			string text = ((!string.IsNullOrEmpty(location)) ? Path.GetDirectoryName(location) : null);
			if (!string.IsNullOrEmpty(text) && Directory.Exists(Path.Combine(text, "Sounds")))
			{
				return Path.Combine(text, "Sounds");
			}
		}
		catch
		{
		}
		try
		{
			string text2 = Path.Combine(EmbeddedAssetStore.ModuleRoot, "Sounds");
			if (Directory.Exists(text2))
			{
				return text2;
			}
		}
		catch
		{
		}
		string text3 = Path.Combine(Directory.GetCurrentDirectory(), "Modules", "thojyy.cc", "Sounds");
		if (Directory.Exists(text3))
		{
			return text3;
		}
		return Path.Combine(EmbeddedAssetStore.ModuleRoot, "Sounds");
	}

	public void AttachHooks()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if (!F0866)
		{
			DamageTool.damagePlayerRequested += OnDamagePlayerRequested;
			PlayerLife.onPlayerLifeUpdated = (PlayerLifeUpdated)Delegate.Combine((Delegate)(object)PlayerLife.onPlayerLifeUpdated, (Delegate)new PlayerLifeUpdated(M1233));
			F0866 = true;
		}
		M1213();
	}

	public void DetachHooks()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if (F0866)
		{
			DamageTool.damagePlayerRequested -= OnDamagePlayerRequested;
			PlayerLife.onPlayerLifeUpdated = (PlayerLifeUpdated)Delegate.Remove((Delegate)(object)PlayerLife.onPlayerLifeUpdated, (Delegate)new PlayerLifeUpdated(M1233));
			F0866 = false;
		}
		F0824.Clear();
	}

	public void M1213()
	{
		if (!F0867)
		{
			F0867 = true;
			M1215();
			M1218();
			ReloadAnnouncer();
		}
	}

	private AudioSource M1214(GameObject P_0)
	{
		AudioSource val = P_0.AddComponent<AudioSource>();
		val.playOnAwake = false;
		val.spatialBlend = 0f;
		val.bypassEffects = true;
		val.bypassListenerEffects = true;
		val.ignoreListenerPause = true;
		val.volume = 1f;
		return val;
	}

	private void M1215()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if ((Object)(object)F0856 == (Object)null)
		{
			F0856 = new GameObject("__thojyy_combat_audio")
			{
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F0856);
		}
		if ((Object)(object)F0853 == (Object)null)
		{
			F0853 = M1214(F0856);
		}
		if ((Object)(object)F0854 == (Object)null)
		{
			F0854 = M1214(F0856);
		}
		if ((Object)(object)F0855 == (Object)null)
		{
			F0855 = M1214(F0856);
		}
	}

	private void M1216()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0857 == (Object)null)
		{
			F0857 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, Color.white);
		}
		if ((Object)(object)F0858 == (Object)null)
		{
			F0858 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SparkStreak, Color.white, 3160);
		}
		if ((Object)(object)F0859 == (Object)null)
		{
			F0859 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.StarGlint, Color.white, 3170);
		}
		if ((Object)(object)F0860 == (Object)null)
		{
			F0860 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.RingShockwave, Color.white, 3145);
		}
		if ((Object)(object)F0861 == (Object)null)
		{
			F0861 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SmokeWisp, Color.white);
		}
		if ((Object)(object)F0862 == (Object)null)
		{
			F0862 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.SmokeWisp, Color.white, 3110);
		}
		if ((Object)(object)F0863 == (Object)null)
		{
			F0863 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlameJet, Color.white, 3130);
		}
		if ((Object)(object)F0864 == (Object)null)
		{
			F0864 = FxTextureLibrary.CreateAlphaMaterial(FxTextureLibrary.SakuraPetal, Color.white, 3090);
		}
		if ((Object)(object)F0865 == (Object)null)
		{
			F0865 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, Color.white, 3165);
		}
	}

	public void ReloadSounds()
	{
		M1218();
	}

	private void M1218()
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < F0831.Count; i++)
		{
			if ((Object)(object)F0831[i].Clip != (Object)null)
			{
				Object.Destroy((Object)(object)F0831[i].Clip);
			}
		}
		F0831.Clear();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int j = 0; j < F0827.Length; j++)
		{
			string text = F0827[j];
			hashSet.Add(text);
			string text2 = Path.GetExtension(text).ToLowerInvariant();
			string text3 = null;
			AudioClip val = null;
			bool flag = false;
			if (EmbeddedAssetStore.TryReadResource("Sounds/" + text, out var array))
			{
				try
				{
					if (text2 == ".wav")
					{
						val = M1262(array, F0828[j]);
					}
					else
					{
						string text4 = M1260(text, array);
						if (!string.IsNullOrEmpty(text4))
						{
							text3 = text4;
							flag = true;
						}
					}
				}
				finally
				{
					NativeSecurity.ZeroMemory(array);
				}
			}
			int count = F0831.Count;
			F0831.Add(new T0093
			{
				Name = F0828[j],
				FilePath = text3,
				IsBuiltIn = true,
				Clip = val,
				Loading = (((Object)(object)val == (Object)null) & flag)
			});
			if ((((Object)(object)val == (Object)null) & flag) && text2 != ".wav" && !string.IsNullOrEmpty(text3) && (Object)(object)F0830 != (Object)null)
			{
				AudioType val2 = (AudioType)((text2 == ".mp3") ? 13 : 14);
				F0830.StartCoroutine(M1219(count, text3, val2));
			}
		}
		if (Directory.Exists(SoundsDirectory))
		{
			try
			{
				string[] files = Directory.GetFiles(SoundsDirectory);
				Array.Sort(files, StringComparer.OrdinalIgnoreCase);
				foreach (string text5 in files)
				{
					string fileName = Path.GetFileName(text5);
					if (hashSet.Contains(fileName))
					{
						continue;
					}
					string text6 = Path.GetExtension(text5).ToLowerInvariant();
					if (!(text6 != ".wav") || !(text6 != ".ogg") || !(text6 != ".mp3"))
					{
						string text7 = "[Custom] " + Path.GetFileNameWithoutExtension(text5).Replace('_', ' ');
						AudioClip val3 = ((text6 == ".wav") ? M1261(text5, text7) : null);
						int count2 = F0831.Count;
						T0093 item = new T0093
						{
							Name = text7,
							FilePath = text5,
							IsBuiltIn = false,
							Clip = val3,
							Loading = ((Object)(object)val3 == (Object)null)
						};
						F0831.Add(item);
						if ((Object)(object)val3 == (Object)null && text6 != ".wav" && (Object)(object)F0830 != (Object)null)
						{
							AudioType val4 = (AudioType)((text6 == ".ogg") ? 14 : 13);
							F0830.StartCoroutine(M1219(count2, text5, val4));
						}
					}
				}
			}
			catch
			{
			}
		}
		F0832 = new string[F0831.Count];
		for (int l = 0; l < F0831.Count; l++)
		{
			F0832[l] = F0831[l].Name;
		}
		if (F0829.HitSoundIndex < 0 || F0829.HitSoundIndex >= F0831.Count)
		{
			F0829.HitSoundIndex = 0;
		}
		if (F0829.KillSoundIndex < 0 || F0829.KillSoundIndex >= F0831.Count)
		{
			F0829.KillSoundIndex = Math.Min(12, Math.Max(0, F0831.Count - 1));
		}
	}

	private IEnumerator M1219(int P_0, string P_1, AudioType P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		string absoluteUri;
		try
		{
			absoluteUri = new Uri(P_1).AbsoluteUri;
		}
		catch
		{
			yield break;
		}
		UnityWebRequest audioClip = UnityWebRequestMultimedia.GetAudioClip(absoluteUri, P_2);
		try
		{
			yield return audioClip.SendWebRequest();
			if (P_0 < 0 || P_0 >= F0831.Count || !string.Equals(F0831[P_0].FilePath, P_1, StringComparison.OrdinalIgnoreCase))
			{
				yield break;
			}
			T0093 value = F0831[P_0];
			value.Loading = false;
			if ((int)audioClip.result == 1)
			{
				try
				{
					AudioClip content = DownloadHandlerAudioClip.GetContent(audioClip);
					if ((Object)(object)content != (Object)null && content.length > 0.005f)
					{
						((Object)content).name = value.Name;
						value.Clip = content;
					}
				}
				catch
				{
				}
			}
			F0831[P_0] = value;
		}
		finally
		{
			((IDisposable)audioClip)?.Dispose();
		}
	}

	public void PreviewSound(int P_0, float P_1, float P_2)
	{
		M1213();
		M1215();
		if (!((Object)(object)F0853 == (Object)null) && F0831.Count != 0)
		{
			int index = Mathf.Clamp(P_0, 0, F0831.Count - 1);
			AudioClip clip = F0831[index].Clip;
			if (!((Object)(object)clip == (Object)null))
			{
				F0853.pitch = Mathf.Clamp(P_2, 0.4f, 2.2f);
				F0853.PlayOneShot(clip, Mathf.Clamp(P_1, 0f, 1.5f));
			}
		}
	}

	private void M1221(bool P_0)
	{
		if (!F0829.HitSoundEnabled || F0831.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(realtimeSinceStartup - F0868 < 0.03f))
		{
			F0868 = realtimeSinceStartup;
			M1215();
			int index = Mathf.Clamp(F0829.HitSoundIndex, 0, F0831.Count - 1);
			AudioClip clip = F0831[index].Clip;
			if (!((Object)(object)clip == (Object)null) && !((Object)(object)F0853 == (Object)null))
			{
				float pitch = Mathf.Clamp(F0829.HitSoundPitch * ((P_0 && F0829.HitSoundHeadshotBoost) ? 1.18f : 1f), 0.4f, 2.2f);
				F0853.pitch = pitch;
				F0853.PlayOneShot(clip, Mathf.Clamp(F0829.HitSoundVolume, 0f, 1.5f));
			}
		}
	}

	private void M1222()
	{
		if (!F0829.KillSoundEnabled || F0831.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(realtimeSinceStartup - F0869 < 0.04f))
		{
			F0869 = realtimeSinceStartup;
			M1215();
			int index = Mathf.Clamp(F0829.KillSoundIndex, 0, F0831.Count - 1);
			AudioClip clip = F0831[index].Clip;
			if (!((Object)(object)clip == (Object)null) && !((Object)(object)F0854 == (Object)null))
			{
				F0854.pitch = Mathf.Clamp(F0829.KillSoundPitch, 0.4f, 2.2f);
				F0854.PlayOneShot(clip, Mathf.Clamp(F0829.KillSoundVolume, 0f, 1.5f));
			}
		}
	}

	public void ReloadAnnouncer()
	{
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < F0850.Length; i++)
		{
			if ((Object)(object)F0850[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F0850[i]);
				F0850[i] = null;
			}
		}
		AnnouncerCustomCount = 0;
		string announcerSoundsRoot = EmbeddedAssetStore.AnnouncerSoundsRoot;
		try
		{
			if (!Directory.Exists(announcerSoundsRoot))
			{
				Directory.CreateDirectory(announcerSoundsRoot);
			}
			string[] files = Directory.GetFiles(announcerSoundsRoot);
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			List<(string, string, int)> list = new List<(string, string, int)>();
			bool[] array = new bool[F0850.Length];
			foreach (string text in files)
			{
				string text2 = Path.GetExtension(text).ToLowerInvariant();
				if (text2 != ".wav" && text2 != ".mp3" && text2 != ".ogg")
				{
					continue;
				}
				string text3 = Path.GetFileNameWithoutExtension(text).ToLowerInvariant();
				int num = -1;
				for (int k = 0; k < F0883.Length; k++)
				{
					if (text3.Contains(F0883[k]) || text3.StartsWith((k + 2).ToString()))
					{
						num = k;
						break;
					}
				}
				if (num >= 0 && num < array.Length && !array[num])
				{
					array[num] = true;
					list.Add((text, text2, num));
				}
				else
				{
					list.Add((text, text2, -1));
				}
			}
			for (int l = 0; l < list.Count; l++)
			{
				int num2 = list[l].Item3;
				if (num2 < 0)
				{
					for (int m = 0; m < array.Length; m++)
					{
						if (!array[m])
						{
							array[m] = true;
							num2 = m;
							break;
						}
					}
				}
				if (num2 < 0 || num2 >= F0850.Length)
				{
					continue;
				}
				string item = list[l].Item1;
				string item2 = list[l].Item2;
				if (item2 == ".wav")
				{
					AudioClip val = M1261(item, "thojyy_ann_" + F0883[num2]);
					if ((Object)(object)val != (Object)null)
					{
						if ((Object)(object)F0850[num2] != (Object)null)
						{
							Object.Destroy((Object)(object)F0850[num2]);
						}
						F0850[num2] = val;
					}
				}
				else if ((Object)(object)F0830 != (Object)null)
				{
					AudioType val2 = (AudioType)((item2 == ".ogg") ? 14 : 13);
					F0830.StartCoroutine(M1225(num2, item, val2));
				}
			}
		}
		catch
		{
		}
		M1224();
		M1226();
	}

	private void M1224()
	{
		int num = 0;
		for (int i = 0; i < F0850.Length; i++)
		{
			if ((Object)(object)F0850[i] != (Object)null)
			{
				num++;
			}
		}
		AnnouncerCustomCount = num;
	}

	private IEnumerator M1225(int P_0, string P_1, AudioType P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		string absoluteUri;
		try
		{
			absoluteUri = new Uri(P_1).AbsoluteUri;
		}
		catch
		{
			yield break;
		}
		UnityWebRequest audioClip = UnityWebRequestMultimedia.GetAudioClip(absoluteUri, P_2);
		try
		{
			yield return audioClip.SendWebRequest();
			if ((int)audioClip.result != 1)
			{
				yield break;
			}
			try
			{
				AudioClip content = DownloadHandlerAudioClip.GetContent(audioClip);
				if ((Object)(object)content != (Object)null && content.length > 0.02f)
				{
					((Object)content).name = "thojyy_ann_" + P_0;
					if ((Object)(object)F0850[P_0] != (Object)null)
					{
						Object.Destroy((Object)(object)F0850[P_0]);
					}
					F0850[P_0] = content;
					M1224();
				}
			}
			catch
			{
			}
		}
		finally
		{
			((IDisposable)audioClip)?.Dispose();
		}
	}

	private void M1226()
	{
		float[][] array = new float[6][]
		{
			new float[3] { 440f, 554.37f, 659.25f },
			new float[3] { 493.88f, 622.25f, 739.99f },
			new float[4] { 523.25f, 659.25f, 783.99f, 987.77f },
			new float[4] { 587.33f, 739.99f, 880f, 1174.66f },
			new float[4] { 659.25f, 830.61f, 987.77f, 1318.51f },
			new float[5] { 523.25f, 659.25f, 783.99f, 1046.5f, 1567.98f }
		};
		for (int i = 0; i < F0849.Length; i++)
		{
			if ((Object)(object)F0849[i] != (Object)null)
			{
				continue;
			}
			float num = 0.42f + (float)i * 0.06f;
			int num2 = Mathf.RoundToInt(22050f * num);
			float[] array2 = new float[num2];
			float[] array3 = array[i];
			for (int j = 0; j < num2; j++)
			{
				float num3 = (float)j / (float)num2;
				float num4 = (float)j / 22050f;
				float num5 = Mathf.Sin(Mathf.Min(1f, num3 * 14f) * (float)Math.PI * 0.5f) * Mathf.Pow(1f - num3, 1.45f);
				float num6 = 0f;
				for (int k = 0; k < array3.Length; k++)
				{
					float num7 = ((num3 >= (float)k * 0.055f) ? 1f : 0f);
					num6 += num7 * (Mathf.Sin((float)Math.PI * 2f * array3[k] * num4) * 0.65f + Mathf.Sin((float)Math.PI * 4f * array3[k] * num4) * 0.18f);
				}
				array2[j] = Mathf.Clamp(num6 / (float)array3.Length * num5 * 0.85f, -0.95f, 0.95f);
			}
			AudioClip val = AudioClip.Create("thojyy_ann_synth_" + i, num2, 1, 22050, false);
			val.SetData(array2, 0);
			F0849[i] = val;
		}
	}

	public void ClearFx()
	{
		M1213();
		F0851 = F0851 % 6 + 2;
		F0852 = Time.realtimeSinceStartup;
		M1229(F0851, Time.realtimeSinceStartup);
	}

	private void M1228(float P_0)
	{
		if (P_0 - F0852 > 6.5f)
		{
			F0851 = 1;
		}
		else
		{
			F0851++;
		}
		F0852 = P_0;
		if (F0851 >= 2)
		{
			M1229(F0851, P_0);
		}
	}

	private void M1229(int P_0, float P_1)
	{
		int num = Mathf.Clamp(P_0 - 2, 0, F0881.Length - 1);
		ActiveStreakTitle = F0881[num];
		ActiveStreakSub = ((P_0 > 7) ? (P_0 + "x BEYOND GODLIKE") : F0882[num]);
		ActiveStreakExpire = P_1 + 2.85f;
		M1215();
		M1226();
		AudioClip val = (((Object)(object)F0850[num] != (Object)null) ? F0850[num] : F0849[num]);
		if ((Object)(object)val != (Object)null && (Object)(object)F0855 != (Object)null)
		{
			F0855.pitch = 1f;
			F0855.PlayOneShot(val, Mathf.Clamp(F0829.AnnouncerVolume, 0.05f, 2f));
		}
	}

	private void M1230(string P_0, string P_1, float P_2, int P_3, bool P_4, bool P_5, float P_6)
	{
		int num = Mathf.Clamp(F0829.HitlogMaxEntries, 3, 14);
		while (F0835.Count >= num)
		{
			F0835.RemoveAt(0);
		}
		string text = (string.IsNullOrEmpty(P_0) ? "Target" : P_0);
		string text2 = (string.IsNullOrEmpty(P_1) ? "Body" : P_1);
		string text3;
		if (P_5)
		{
			text3 = "Kill";
		}
		else
		{
			text3 = (P_4 ? "Head" : "Hit");
		}
		F0835.Add(new T0095
		{
			Victim = text,
			Bone = text2,
			Damage = P_2,
			Distance = P_3,
			Headshot = P_4,
			Killed = P_5,
			SpawnTime = P_6,
			CachedMsg = $"{text3} · {text} · {text2} · -{Mathf.RoundToInt(P_2)} · {P_3}m"
		});
	}

	private void M1231(Vector3 P_0, bool P_1, bool P_2)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[4] { "BAM!", "POW!", "ZAP!", "SNAP!" };
		string[] array2 = new string[4] { "CRIT!!", "KO!!", "SMASH!!", "OWARI!!" };
		string label;
		if (P_2)
		{
			label = array2[UnityEngine.Random.Range(0, array2.Length)];
		}
		else
		{
			label = (P_1 ? "CRIT!!" : array[UnityEngine.Random.Range(0, array.Length)]);
		}
		Color accent;
		if (P_2)
		{
			accent = new Color(1f, 0.25f, 0.45f, 1f);
		}
		else
		{
			accent = (P_1 ? new Color(1f, 0.85f, 0.18f, 1f) : new Color(0.24f, 0.9f, 1f, 1f));
		}
		if (F0836.Count >= 10)
		{
			F0836.RemoveAt(0);
		}
		F0836.Add(new T0096
		{
			WorldPos = P_0 + Vector3.up * 0.25f,
			Label = label,
			Accent = accent,
			SpawnTime = Time.realtimeSinceStartup,
			Duration = (P_2 ? 0.92f : 0.62f),
			IsKill = P_2,
			SeedAngle = UnityEngine.Random.Range(-18f, 18f)
		});
	}

	private void M1232(T0098 P_0)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < F0833.Count; i++)
		{
			if (F0833[i].EntityId != P_0.EntityId)
			{
				continue;
			}
			T0098 value = F0833[i];
			if (P_0.TimeCreated - value.TimeCreated > 0.028f)
			{
				value.EstimatedDamage = P_0.EstimatedDamage;
				value.TimeCreated = P_0.TimeCreated;
				value.HitPlayed = false;
				value.BoneName = P_0.BoneName;
				value.Position = P_0.Position;
				value.Headshot = P_0.Headshot;
				value.Distance = P_0.Distance;
				value.FromClientHit = value.FromClientHit || P_0.FromClientHit;
			}
			else
			{
				value.EstimatedDamage += P_0.EstimatedDamage;
				if (P_0.Headshot && !value.Headshot)
				{
					value.Headshot = true;
					value.BoneName = P_0.BoneName;
					value.Position = P_0.Position;
				}
			}
			F0833[i] = value;
			return;
		}
		F0833.Add(P_0);
	}

	private void M1233(Player P_0)
	{
		if (!((Object)(object)P_0 == (Object)null) && !((Object)(object)P_0.life == (Object)null) && !P_0.life.isDead)
		{
			return;
		}
		if ((Object)(object)P_0 != (Object)null)
		{
			F0824.Remove(((Object)P_0).GetInstanceID());
		}
		if (!WorldState.InWorld || WorldState.InSingleplayerWorld || !F0829.IsActive || (Object)(object)P_0 == (Object)null || (Object)(object)P_0 == (Object)(object)Player.LocalPlayer)
		{
			return;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		for (int i = 0; i < F0833.Count; i++)
		{
			if (F0833[i].EntityId == instanceID)
			{
				M1244();
				break;
			}
		}
	}

	private void M1234()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		if (F0870 == Time.frameCount)
		{
			return;
		}
		F0870 = Time.frameCount;
		if (!WorldState.InWorld)
		{
			F0824.Clear();
		}
		if (!WorldState.InWorld || !F0829.IsActive)
		{
			F0841.Clear();
			F0843.Clear();
			F0844.Clear();
			return;
		}
		List<HitmarkerInfo> list = F0846?.GetValue(null) as List<HitmarkerInfo>;
		if (WorldState.InSingleplayerWorld)
		{
			F0841.Clear();
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].sleekElement != null)
				{
					F0841.Add(list[i].sleekElement);
				}
			}
			return;
		}
		bool flag = Provider.modeConfigData?.Gameplay?.Hitmarkers ?? true;
		if (flag && list != null)
		{
			F0842.Clear();
			foreach (object item in F0841)
			{
				bool flag2 = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].sleekElement == item)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					F0842.Add(item);
				}
			}
			for (int k = 0; k < F0842.Count; k++)
			{
				F0841.Remove(F0842[k]);
			}
			for (int l = 0; l < list.Count; l++)
			{
				HitmarkerInfo val = list[l];
				if (val.sleekElement == null || !F0841.Add(val.sleekElement))
				{
					continue;
				}
				object obj = F0847?.GetValue(val.sleekElement);
				ISleekImage val2 = (ISleekImage)((obj is ISleekImage) ? obj : null);
				if (string.Equals(((Object)(object)((val2 != null) ? val2.Texture : null) != (Object)null) ? ((Object)val2.Texture).name : string.Empty, "Hit_Build", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				bool flag3 = false;
				if (val2 != null)
				{
					SleekColor tintColor = val2.TintColor;
					Color val3 = tintColor.Get();
					Color criticalHitmarkerColor = OptionsSettings.criticalHitmarkerColor;
					Color hitmarkerColor = OptionsSettings.hitmarkerColor;
					if (!M1236(criticalHitmarkerColor, hitmarkerColor))
					{
						flag3 = M1236(val3, criticalHitmarkerColor);
					}
				}
				M1237(val.worldPosition, flag3);
			}
		}
		if (!flag)
		{
			M1235();
		}
		else if (F0843.Count > 0)
		{
			F0843.Clear();
			F0844.Clear();
		}
	}

	private void M1235()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Invalid comparison between Unknown and I4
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
		List<BulletInfo> list = (((Object)(object)val != (Object)null) ? (F0848?.GetValue(val) as List<BulletInfo>) : null);
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)val == (Object)null || list == null)
		{
			F0843.Clear();
			F0844.Clear();
			return;
		}
		F0845.Clear();
		foreach (BulletInfo item in F0843)
		{
			if (!list.Contains(item))
			{
				F0845.Add(item);
			}
		}
		for (int i = 0; i < F0845.Count; i++)
		{
			F0843.Remove(F0845[i]);
			F0844.Remove(F0845[i]);
		}
		RaycastHit val5 = default;
		for (int j = 0; j < list.Count; j++)
		{
			BulletInfo val2 = list[j];
			if (val2 == null)
			{
				continue;
			}
			Vector3 val3 = (F0844.TryGetValue(val2, out var value) ? value : val2.origin);
			F0843.Add(val2);
			Vector3 val4 = val2.position - val3;
			float magnitude = val4.magnitude;
			if (magnitude > 0.02f && Physics.Raycast(new Ray(val3, val4 / magnitude), out val5, magnitude + 0.15f, RayMasks.DAMAGE_CLIENT))
			{
				Transform transform = val5.transform;
				if ((Object)(object)transform != (Object)null)
				{
					Player player = DamageTool.getPlayer(transform);
					if ((Object)(object)player != (Object)null && (Object)(object)player != (Object)(object)localPlayer && (Object)(object)player.life != (Object)null && !player.life.isDead)
					{
						ELimb limb = DamageTool.getLimb(transform);
						M1238(val5.point, player, (int)limb == 13, ((object)limb/*cast due to constrained. prefix*/).ToString());
					}
				}
			}
			F0844[val2] = val2.position;
		}
	}

	private static bool M1236(Color P_0, Color P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(P_0.r - P_1.r) < 0.04f && Mathf.Abs(P_0.g - P_1.g) < 0.04f)
		{
			return Mathf.Abs(P_0.b - P_1.b) < 0.04f;
		}
		return false;
	}

	private void M1237(Vector3 P_0, bool P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Player.LocalPlayer == (Object)null))
		{
			M1240(P_0, 2.5f, out var val, out var flag);
			if (!((Object)(object)val == (Object)null))
			{
				bool flag2 = P_1 | flag;
				M1238(P_0, val, flag2, flag2 ? "SKULL" : "SPINE");
			}
		}
	}

	private void M1238(Vector3 P_0, Player P_1, bool P_2, string P_3)
	{
		try
		{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null) && !((Object)(object)P_1 == (Object)null) && !((Object)(object)P_1 == (Object)(object)localPlayer) && !((Object)(object)P_1.life == (Object)null) && !P_1.life.isDead)
		{
			int instanceID = ((Object)P_1).GetInstanceID();
			SteamChannel channel = P_1.channel;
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
			SteamPlayerID val = (SteamPlayerID)obj;
			string victimName;
			if (val != null && !string.IsNullOrEmpty(val.characterName))
			{
				victimName = val.characterName;
			}
			else
			{
				victimName = ((val != null && !string.IsNullOrEmpty(val.playerName)) ? val.playerName : "Player");
			}
			float num = M1239(P_2, P_1);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (F0824.Count > 192)
			{
				F0824.Clear();
			}
			float num2 = 100f;
			int num3 = 0;
			if (F0824.TryGetValue(instanceID, out var value) && (Object)(object)value.PlayerRef == (Object)(object)P_1 && realtimeSinceStartup - value.LastHitTime <= 22f)
			{
				num2 = value.EstHp;
				num3 = value.HitCount;
			}
			F0824[instanceID] = new T0097
			{
				PlayerRef = P_1,
				EstHp = Mathf.Max(1f, num2 - num),
				LastHitTime = realtimeSinceStartup,
				HitCount = num3 + 1
			};
			int distance = Mathf.RoundToInt(Vector3.Distance(((Component)localPlayer).transform.position, P_0));
			M1232(new T0098
			{
				PlayerRef = P_1,
				EntityId = instanceID,
				VictimName = victimName,
				BoneName = ((!string.IsNullOrEmpty(P_3)) ? P_3 : (P_2 ? "SKULL" : "SPINE")),
				EstimatedDamage = num,
				Distance = distance,
				Position = P_0,
				Headshot = P_2,
				TimeCreated = realtimeSinceStartup,
				FromClientHit = true
			});
		}
	
		}
		catch
		{
		}}

	private static float M1239(bool P_0, Player P_1 = null)
	{
		float num = 35f;
		Player localPlayer = Player.LocalPlayer;
		object obj;
		if (localPlayer == null)
		{
			obj = null;
		}
		else
		{
			PlayerEquipment equipment = localPlayer.equipment;
			obj = ((equipment != null) ? equipment.asset : null);
		}
		ItemAsset val = (ItemAsset)obj;
		ItemGunAsset val2 = (ItemGunAsset)(object)((val is ItemGunAsset) ? val : null);
		if (val2 != null)
		{
			num = ((ItemWeaponAsset)val2).playerDamageMultiplier.damage;
		}
		else
		{
			ItemMeleeAsset val3 = (ItemMeleeAsset)(object)((val is ItemMeleeAsset) ? val : null);
			if (val3 != null)
			{
				num = ((ItemWeaponAsset)val3).playerDamageMultiplier.damage;
			}
		}
		if (P_0)
		{
			num *= 1.1f;
		}
		if ((Object)(object)P_1 != (Object)null && (Object)(object)P_1.clothing != (Object)null)
		{
			float num2 = 1f;
			if (P_0 && P_1.clothing.hatAsset != null)
			{
				float armor = ((ItemClothingAsset)P_1.clothing.hatAsset).armor;
				float num3 = (float)(int)P_1.clothing.hatQuality / 100f;
				num2 *= armor + (1f - armor) * (1f - num3);
			}
			else if (!P_0)
			{
				if (P_1.clothing.vestAsset != null)
				{
					float armor2 = ((ItemClothingAsset)P_1.clothing.vestAsset).armor;
					float num4 = (float)(int)P_1.clothing.vestQuality / 100f;
					num2 *= armor2 + (1f - armor2) * (1f - num4);
				}
				if (P_1.clothing.shirtAsset != null)
				{
					float armor3 = ((ItemClothingAsset)P_1.clothing.shirtAsset).armor;
					float num5 = (float)(int)P_1.clothing.shirtQuality / 100f;
					num2 *= armor3 + (1f - armor3) * (1f - num5);
				}
			}
			num *= Mathf.Clamp(num2, 0.25f, 1f);
		}
		float num6 = Provider.modeConfigData?.Players?.Armor_Multiplier ?? 1f;
		if (num6 > 0.01f && num6 < 5f)
		{
			num *= num6;
		}
		return Mathf.Max(1f, num);
	}

	private static void M1240(Vector3 P_0, float P_1, out Player P_2, out bool P_3)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		P_2 = null;
		P_3 = false;
		float num = P_1 * P_1;
		Player localPlayer = Player.LocalPlayer;
		if (Provider.clients == null)
		{
			return;
		}
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			Player val2 = ((val != null) ? val.player : null);
			if ((Object)(object)val2 == (Object)null || (Object)(object)val2 == (Object)(object)localPlayer || (Object)(object)val2.life == (Object)null || val2.life.isDead || (Object)(object)((Component)val2).transform == (Object)null)
			{
				continue;
			}
			Vector3 position = ((Component)val2).transform.position;
			float num2 = P_0.y - position.y;
			if (!(num2 < -0.45f) && !(num2 > 2.25f))
			{
				Vector3 val3 = position + Vector3.up * 0.95f - P_0;
				float sqrMagnitude = val3.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					P_2 = val2;
					P_3 = num2 >= 1.42f;
				}
			}
		}
	}

	private void OnDamagePlayerRequested(ref DamagePlayerParameters P_0, ref bool P_1)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		if (!P_1 || !WorldState.InSingleplayerWorld || !F0829.IsActive || WeaponTools.F2272)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)P_0.player == (Object)null || (Object)(object)P_0.player == (Object)(object)localPlayer || (Object)(object)P_0.player.life == (Object)null || P_0.player.life.isDead)
		{
			return;
		}
		if (!(P_0.killer == Provider.client))
		{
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
			if ((obj == null || !(P_0.killer == localPlayer.channel.owner.playerID.steamID)) && !(Time.realtimeSinceStartup <= WeaponTools.F2273))
			{
				return;
			}
		}
		Vector3 val = ((Component)P_0.player).transform.position - ((Component)localPlayer).transform.position;
		if (!(val.sqrMagnitude > 202500f))
		{
			bool flag = (int)P_0.limb == 13;
			int distance = Mathf.RoundToInt(Vector3.Distance(((Component)localPlayer).transform.position, ((Component)P_0.player).transform.position));
			SteamPlayerID val2 = (((Object)(object)P_0.player.channel != (Object)null && P_0.player.channel.owner != null) ? P_0.player.channel.owner.playerID : null);
			string text = ((val2 != null) ? val2.characterName : "Player");
			Vector3 position = ((Component)P_0.player).transform.position + Vector3.up * (flag ? 1.62f : 1.05f);
			M1232(new T0098
			{
				PlayerRef = P_0.player,
				EntityId = ((Object)P_0.player).GetInstanceID(),
				VictimName = (string.IsNullOrEmpty(text) ? "Player" : text),
				BoneName = ((object)P_0.limb/*cast due to constrained. prefix*/).ToString(),
				EstimatedDamage = P_0.damage * P_0.times,
				Distance = distance,
				Position = position,
				Headshot = flag,
				TimeCreated = Time.realtimeSinceStartup
			});
		}
	}

	public void M1242()
	{
		if (KillHeat > 0f)
		{
			float num = Mathf.Max(2f, F0829.ChamsKillGlowDuration);
			KillHeat = Mathf.Max(0f, KillHeat - Mathf.Min(Time.unscaledDeltaTime, 0.1f) / num);
		}
		M1234();
		M1244();
		M1246();
	}

	public void M1243()
	{
		M1234();
		M1244();
		M1246();
	}

	private void M1244()
	{
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		if (F0871 == Time.frameCount)
		{
			return;
		}
		F0871 = Time.frameCount;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int num = F0834.Count - 1; num >= 0; num--)
		{
			if (realtimeSinceStartup - F0834[num].SpawnTime > 4.6f)
			{
				F0834.RemoveAt(num);
			}
		}
		for (int num2 = F0835.Count - 1; num2 >= 0; num2--)
		{
			if (realtimeSinceStartup - F0835[num2].SpawnTime > 5.5f)
			{
				F0835.RemoveAt(num2);
			}
		}
		for (int num3 = F0836.Count - 1; num3 >= 0; num3--)
		{
			if (realtimeSinceStartup >= F0836[num3].SpawnTime + F0836[num3].Duration)
			{
				F0836.RemoveAt(num3);
			}
		}
		if (F0833.Count == 0)
		{
			return;
		}
		F0838.Clear();
		for (int num4 = F0833.Count - 1; num4 >= 0; num4--)
		{
			T0098 value = F0833[num4];
			if ((Object)(object)value.PlayerRef != (Object)null && ((Object)(object)value.PlayerRef.life == (Object)null || value.PlayerRef.life.isDead))
			{
				if (!F0838.Add(value.EntityId))
				{
					F0833.RemoveAt(num4);
				}
				else
				{
					if (F0829.KillSoundEnabled)
					{
						M1222();
					}
					else if (!value.HitPlayed)
					{
						M1221(value.Headshot);
					}
					LastHitConfirmTime = realtimeSinceStartup;
					LastHitConfirmHeadshot = value.Headshot;
					LastHitConfirmKill = true;
					if (F0829.KillEffectEnabled)
					{
						PreviewHitFx(value.Position);
					}
					else if (F0829.HitEffectEnabled && !value.HitPlayed)
					{
						PlayHitEffect(value.Position, value.Headshot);
					}
					KillHeat = Mathf.Clamp01(KillHeat + 0.38f);
					CharmRenderer.OnKill(F0829);
					if (F0829.DissolveDeathEffect)
					{
						M1257(value.Position);
					}
					if (F0829.KillstreakAnnouncer)
					{
						M1228(realtimeSinceStartup);
					}
					if (F0829.AnimeHitFx)
					{
						M1231(value.Position, value.Headshot, true);
					}
					if (F0829.DetailedHitlog)
					{
						M1230(value.VictimName, value.BoneName, value.EstimatedDamage, value.Distance, value.Headshot, true, realtimeSinceStartup);
					}
					Player localPlayer = Player.LocalPlayer;
					object obj;
					if (localPlayer == null)
					{
						obj = null;
					}
					else
					{
						PlayerEquipment equipment = localPlayer.equipment;
						obj = ((equipment != null) ? equipment.asset : null);
					}
					string weapon = ((obj != null) ? Player.LocalPlayer.equipment.asset.itemName : "Weapon");
					if (F0834.Count >= 6)
					{
						F0834.RemoveAt(0);
					}
					F0834.Add(new T0094
					{
						Victim = (value.VictimName ?? "Target"),
						Weapon = weapon,
						Headshot = value.Headshot,
						Distance = value.Distance,
						SpawnTime = realtimeSinceStartup
					});
					F0833.RemoveAt(num4);
				}
			}
			else
			{
				if (!value.HitPlayed)
				{
					if (!F0837.TryGetValue(value.EntityId, out var value2) || !(realtimeSinceStartup - value2 < 0.035f))
					{
						F0837[value.EntityId] = realtimeSinceStartup;
						LastHitConfirmTime = realtimeSinceStartup;
						LastHitConfirmHeadshot = value.Headshot;
						LastHitConfirmKill = false;
						M1221(value.Headshot);
						if (F0829.HitEffectEnabled)
						{
							PlayHitEffect(value.Position, value.Headshot);
						}
						if (F0829.AnimeHitFx)
						{
							M1231(value.Position, value.Headshot, false);
						}
						if (F0829.DetailedHitlog)
						{
							M1230(value.VictimName, value.BoneName, value.EstimatedDamage, value.Distance, value.Headshot, false, realtimeSinceStartup);
						}
					}
					value.HitPlayed = true;
					F0833[num4] = value;
				}
				float num5 = (value.FromClientHit ? 2.5f : 0.25f);
				if (realtimeSinceStartup - value.TimeCreated > num5)
				{
					F0833.RemoveAt(num4);
				}
			}
		}
		if (F0837.Count > 160)
		{
			F0837.Clear();
		}
	}

	public void SetHidden(bool P_0)
	{
		bool flag = !P_0 && F0829.Is3dFxAllowed;
		for (int i = 0; i < F0840.Count; i++)
		{
			if ((Object)(object)F0840[i].F0887 != (Object)null && F0840[i].F0887.activeSelf != flag)
			{
				F0840[i].F0887.SetActive(flag);
			}
		}
	}

	private void M1246()
	{
		if (F0840.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool is3dFxAllowed = F0829.Is3dFxAllowed;
		for (int num = F0840.Count - 1; num >= 0; num--)
		{
			T0099 t = F0840[num];
			if ((Object)(object)t.F0887 == (Object)null || realtimeSinceStartup >= t.F0888)
			{
				t.DisposeFx();
				if ((Object)(object)t.F0887 != (Object)null)
				{
					Object.Destroy((Object)(object)t.F0887);
				}
				F0840.RemoveAt(num);
			}
			else
			{
				if (t.F0887.activeSelf != is3dFxAllowed)
				{
					t.F0887.SetActive(is3dFxAllowed);
				}
				if (is3dFxAllowed)
				{
					t.Update(realtimeSinceStartup);
				}
			}
		}
	}

	private GameObject M1247(string P_0, Vector3 P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		GameObject val = new GameObject(P_0)
		{
			hideFlags = (HideFlags)61,
			layer = FxTextureLibrary.GetEffectLayer()
		};
		val.transform.position = P_1;
		return val;
	}

	private ParticleSystem M1248(string P_0, Vector3 P_1, Material P_2, Color P_3, Color P_4, int P_5, float P_6, float P_7, float P_8, float P_9, float P_10, float P_11, ParticleSystemShapeType P_12, float P_13, bool P_14 = false, float P_15 = 2.6f, float P_16 = 0f, float P_17 = 0f, float P_18 = 0f, float P_19 = 0f, float P_20 = 36f, bool P_21 = false, float P_22 = -1f, int P_23 = 0, Gradient P_24 = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Invalid comparison between Unknown and I4
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count > 48 || (Object)(object)P_2 == (Object)null)
		{
			return null;
		}
		GameObject val = M1247(P_0, P_1);
		if (P_21)
		{
			val.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
		}
		ParticleSystem val2 = FxTextureLibrary.AddParticleSystem(val, P_2, (ParticleSystemSimulationSpace)1, Mathf.Max(P_5 + P_23 + 12, 32));
		MainModule main = val2.main;
		float num = Mathf.Max(P_10, (P_22 > 0f) ? (P_22 + P_10) : P_10);
		main.duration = num + 0.2f;
		main.loop = false;
		main.startLifetime = new MinMaxCurve(P_10 * 0.65f, P_10);
		main.startSpeed = new MinMaxCurve(P_6, P_7);
		main.startSize = new MinMaxCurve(P_8, P_9);
		main.gravityModifier = (MinMaxCurve)(P_11);
		if (P_18 > 0.01f)
		{
			main.startRotation = new MinMaxCurve(0f, (float)Math.PI * 2f);
			RotationOverLifetimeModule rotationOverLifetime = val2.rotationOverLifetime;
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new MinMaxCurve(0f - P_18, P_18);
		}
		if (P_24 != null)
		{
			MinMaxGradient startColor = new MinMaxGradient(P_24);
			startColor.mode = (ParticleSystemGradientMode)4;
			main.startColor = startColor;
		}
		else
		{
			main.startColor = (MinMaxGradient)(P_3);
		}
		EmissionModule emission = val2.emission;
		emission.enabled = true;
		emission.rateOverTime = (MinMaxCurve)(0f);
		if (P_22 > 0f && P_23 > 0)
		{
			emission.SetBursts(new Burst[2]
			{
				new Burst(0f, (short)P_5),
				new Burst(P_22, (short)P_23)
			});
		}
		else
		{
			emission.SetBursts(new Burst[1]
			{
				new Burst(0f, (short)P_5)
			});
		}
		ShapeModule shape = val2.shape;
		shape.enabled = true;
		shape.shapeType = P_12;
		shape.radius = P_13;
		if ((int)P_12 == 4)
		{
			shape.angle = P_20;
		}
		ColorOverLifetimeModule colorOverLifetime = val2.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val3 = new Gradient();
		if (P_24 != null)
		{
			val3.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0.85f, 0.55f),
				new GradientAlphaKey(0f, 1f)
			});
		}
		else
		{
			val3.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(P_3, 0f),
				new GradientColorKey(P_4, 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0.85f, 0.45f),
				new GradientAlphaKey(0f, 1f)
			});
		}
		colorOverLifetime.color = new MinMaxGradient(val3);
		SizeOverLifetimeModule sizeOverLifetime = val2.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.06f));
		if (Mathf.Abs(P_16) > 0.01f || Mathf.Abs(P_17) > 0.01f)
		{
			VelocityOverLifetimeModule velocityOverLifetime = val2.velocityOverLifetime;
			velocityOverLifetime.enabled = true;
			velocityOverLifetime.orbitalY = (MinMaxCurve)(P_16);
			velocityOverLifetime.radial = (MinMaxCurve)(P_17);
		}
		if (P_19 > 0.01f)
		{
			NoiseModule noise = val2.noise;
			noise.enabled = true;
			noise.strength = (MinMaxCurve)(P_19);
			noise.frequency = 2.2f;
		}
		ParticleSystemRenderer val4 = default;
		if (val.TryGetComponent<ParticleSystemRenderer>(out val4))
		{
			if (P_14)
			{
				val4.renderMode = (ParticleSystemRenderMode)1;
				val4.lengthScale = P_15;
				val4.velocityScale = 0.14f;
			}
			else
			{
				val4.renderMode = (ParticleSystemRenderMode)0;
			}
		}
		val2.Play();
		F0840.Add(new T0100
		{
			F0887 = val,
			F0888 = Time.realtimeSinceStartup + num + 0.25f
		});
		return val2;
	}

	private void M1249(Vector3 P_0, Texture2D P_1, Color P_2, float P_3, float P_4, float P_5, bool P_6 = false, float P_7 = 0f, bool P_8 = false, float P_9 = 0f, float P_10 = 4.5f, float P_11 = 0f, bool P_12 = true, bool P_13 = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count <= 52)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			GameObject val = M1247("__thojyy_fx_pulse", P_0);
			Material val2 = (P_12 ? FxTextureLibrary.CreateAdditiveMaterial(P_1, P_2, 3155) : FxTextureLibrary.CreateAlphaMaterial(P_1, P_2, 3090));
			GameObject val3 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "PulseQuad", val.transform, (Vector3)(P_6 ? new Vector3(0f, 0.06f, 0f) : Vector3.zero), new Vector3(P_3, P_3, 1f), val2);
			FxTextureLibrary.StripColliders(val);
			Light val4 = null;
			if (P_8 && P_9 > 0.05f)
			{
				val4 = val.AddComponent<Light>();
				val4.type = (LightType)2;
				val4.color = P_2;
				val4.range = P_10;
				val4.intensity = ((P_11 > 0.001f) ? 0f : P_9);
			}
			T0101 t = new T0101
			{
				F0887 = val,
				F0890 = val3.transform,
				F0891 = val2,
				F0892 = val4,
				F0893 = realtimeSinceStartup,
				F0894 = P_5,
				F0895 = P_11,
				F0896 = P_3,
				F0897 = P_4,
				F0898 = P_7,
				F0899 = P_9,
				F0900 = UnityEngine.Random.Range(0f, 360f),
				F0901 = P_6,
				F0902 = P_13,
				F0903 = P_2,
				F0888 = realtimeSinceStartup + P_11 + P_5 + 0.04f
			};
			t.F0889.Add(val2);
			t.Update(realtimeSinceStartup);
			F0840.Add(t);
		}
	}

	public void PlayHitEffect(Vector3 P_0, bool P_1)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		M1216();
		Color val = UiTheme.M0468(F0829.HitEffectColorIdx);
		Color val2 = new Color(1f, 0.86f, 0.3f, 1f);
		if (P_1)
		{
			val = Color.Lerp(val, val2, 0.36f);
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		switch (F0829.HitEffectStyle)
		{
		case 0:
			M1248("__thojyy_hit_streak", P_0, F0857, val * 1.3f, Color.white, 18, 4.5f, 11.5f, 0.05f, 0.11f, 0.38f, 1.35f, (ParticleSystemShapeType)0, 0.14f, true, 3.4f);
			M1248("__thojyy_hit_sparks", P_0, F0858, Color.white, val, 14, 3.2f, 8.8f, 0.08f, 0.18f, 0.42f, 1.1f, (ParticleSystemShapeType)0, 0.16f, false, 2.6f, 0f, 0f, 4.5f);
			M1248("__thojyy_hit_glint", P_0, F0859, Color.white, val, 4, 0.4f, 1.8f, 0.14f, 0.28f, 0.24f, 0f, (ParticleSystemShapeType)0, 0.08f, false, 2.6f, 0f, 0f, 6f);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.18f, P_1 ? 1.18f : 0.78f, 0.21f, false, 120f, P_1, P_1 ? 2.8f : 0f, 4.8f, 0f, true, true);
			break;
		case 1:
		{
			Color val4 = (Color)((F0829.HitEffectColorIdx == 0) ? new Color(0.86f, 0.06f, 0.1f) : val);
			Color val5 = Color.Lerp(val4, new Color(0.26f, 0.01f, 0.02f), 0.65f);
			M1248("__thojyy_hit_mist", P_0, F0861, val4, val5, 14, 1.1f, 3.8f, 0.18f, 0.38f, 0.56f, 0.55f, (ParticleSystemShapeType)0, 0.2f, false, 2.6f, 0f, 0f, 2.2f, 0.65f);
			M1248("__thojyy_hit_drops", P_0, F0857, val4 * 1.25f, val5, 14, 3.2f, 7.6f, 0.04f, 0.09f, 0.36f, 1.95f, (ParticleSystemShapeType)0, 0.12f, true, 2.8f);
			M1249(P_0, FxTextureLibrary.RingShockwave, val4, 0.16f, P_1 ? 0.96f : 0.66f, 0.24f, false, 60f, P_1, P_1 ? 2.4f : 0f, 4.4f, 0f, false);
			break;
		}
		case 2:
			M1248("__thojyy_hit_neon", P_0, F0857, val * 1.45f, Color.white, 18, 3.5f, 9.6f, 0.06f, 0.14f, 0.44f, 0.45f, (ParticleSystemShapeType)0, 0.15f, true, 3.1f);
			M1248("__thojyy_hit_vapor", P_0, F0862, val * 0.9f, new Color(val.r, val.g, val.b, 0.1f), 8, 0.8f, 2.4f, 0.22f, 0.42f, 0.48f, -0.15f, (ParticleSystemShapeType)0, 0.16f, false, 2.6f, 0f, 0f, 2.5f);
			M1248("__thojyy_hit_glints", P_0, F0859, Color.white, val, 10, 1.8f, 5.2f, 0.09f, 0.19f, 0.46f, 0.2f, (ParticleSystemShapeType)0, 0.14f, false, 2.6f, 0f, 0f, 5.5f);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.18f, P_1 ? 1.26f : 0.86f, 0.24f, false, 160f, P_1, P_1 ? 3f : 0f, 5f, 0f, true, true);
			break;
		case 3:
			M1248("__thojyy_hit_arc_sparks", P_0, F0858, Color.white, val * 1.4f, 16, 4f, 10.5f, 0.07f, 0.16f, 0.3f, 0.35f, (ParticleSystemShapeType)0, 0.14f, false, 2.6f, 0f, 0f, 7f);
			M1254(P_0, val, realtimeSinceStartup);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.16f, P_1 ? 1.12f : 0.76f, 0.19f, false, 220f, P_1, P_1 ? 2.6f : 0f, 4.8f, 0f, true, true);
			break;
		default:
		{
			Color val3 = new Color(1f, 0.95f, 0.65f);
			M1248("__thojyy_hit_stars", P_0, F0859, val * 1.35f, val3, 20, 2.1f, 7.2f, 0.11f, 0.24f, 0.58f, -0.38f, (ParticleSystemShapeType)0, 0.16f, false, 2.6f, 0f, 0f, 5.8f, 0.45f);
			M1248("__thojyy_hit_motes", P_0, F0857, val3, val, 12, 1.4f, 4.6f, 0.08f, 0.16f, 0.55f, -0.25f, (ParticleSystemShapeType)0, 0.18f);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.18f, P_1 ? 1.15f : 0.8f, 0.26f, false, 140f, P_1, P_1 ? 2.8f : 0f, 5f);
			break;
		}
		}
		if (P_1)
		{
			M1249(P_0, FxTextureLibrary.StarGlint, val2, 0.22f, 0.95f, 0.2f, false, 240f, false, 0f, 4.5f, 0f, true, true);
		}
	}

	public void PreviewHitFx(Vector3 P_0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Expected Obj, but got Unknown
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		M1216();
		Color val = UiTheme.M0468(F0829.KillEffectColorIdx);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		switch (F0829.KillEffectStyle)
		{
		case 0:
			M1255(P_0, val, realtimeSinceStartup);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.45f, 5.4f, 0.48f, true, 40f, false, 0f, 4.5f, 0f, true, true);
			M1249(P_0 + Vector3.up * 0.45f, FxTextureLibrary.StarGlint, Color.white, 0.5f, 2.8f, 0.28f, false, 200f, false, 0f, 4.5f, 0f, true, true);
			M1248("__thojyy_kill_fountain", P_0 + Vector3.up * 0.1f, F0858, Color.white, val * 1.45f, 36, 5f, 13.5f, 0.11f, 0.26f, 0.68f, 1.45f, (ParticleSystemShapeType)4, 0.22f, false, 2.6f, 0f, 0f, 4.5f, 0f, 32f, true);
			M1248("__thojyy_kill_rays", P_0 + Vector3.up * 0.2f, F0857, val * 1.5f, Color.white, 24, 4.5f, 11.5f, 0.06f, 0.12f, 0.52f, 0.9f, (ParticleSystemShapeType)0, 0.24f, true, 3.6f);
			return;
		case 1:
			M1256(P_0, val, realtimeSinceStartup);
			M1249(P_0, FxTextureLibrary.MagicRune, val, 0.45f, 4.4f, 0.95f, true, 88f);
			M1249(P_0, FxTextureLibrary.RingShockwave, Color.Lerp(val, Color.white, 0.4f), 0.35f, 5f, 0.56f, true, 0f, false, 0f, 4.5f, 0f, true, true);
			M1248("__thojyy_kill_spirits", P_0 + Vector3.up * 0.35f, F0859, Color.white, val * 1.4f, 34, 1.6f, 5.4f, 0.14f, 0.32f, 1.15f, -1.65f, (ParticleSystemShapeType)4, 0.55f, false, 2.6f, 3.4f, 0f, 3.8f, 0f, 16f, true);
			M1248("__thojyy_kill_wisps", P_0 + Vector3.up * 0.4f, F0857, val * 1.35f, Color.white, 22, 1.2f, 4.2f, 0.16f, 0.36f, 1.05f, -1.25f, (ParticleSystemShapeType)0, 0.45f, false, 2.6f, 2.4f, 0f, 0f, 0.7f);
			return;
		case 2:
			M1252(P_0 + Vector3.up * 0.5f);
			return;
		case 3:
			M1249(P_0, FxTextureLibrary.RingShockwave, Color.Lerp(val, Color.white, 0.45f), 0.4f, 7.2f, 0.52f, true, 35f, true, 5.5f, 14f, 0f, true, true);
			M1249(P_0, FxTextureLibrary.RingShockwave, val, 0.3f, 9.4f, 0.72f, true, -25f, false, 0f, 4.5f, 0.08f);
			M1249(P_0, FxTextureLibrary.MagicRune, val, 0.4f, 5.2f, 0.7f, true, 105f);
			M1249(P_0 + Vector3.up * 0.45f, FxTextureLibrary.StarGlint, Color.white, 0.6f, 3.1f, 0.3f, false, 180f, false, 0f, 4.5f, 0f, true, true);
			M1248("__thojyy_kill_nova_sparks", P_0 + Vector3.up * 0.25f, F0858, Color.white, val * 1.4f, 32, 5.8f, 13.5f, 0.12f, 0.26f, 0.65f, 0.15f, (ParticleSystemShapeType)0, 0.25f, false, 2.6f, 0f, 0f, 5.5f);
			M1248("__thojyy_kill_nova_jets", P_0 + Vector3.up * 0.25f, F0863, val * 1.4f, Color.white, 18, 3.8f, 9.5f, 0.18f, 0.42f, 0.55f, 0.05f, (ParticleSystemShapeType)0, 0.22f, false, 2.6f, 0f, 0f, 3.5f);
			return;
		case 4:
		{
			Color val2 = Color.Lerp(new Color(0.46f, 0.14f, 0.96f), val, 0.48f);
			M1253(P_0, val2, realtimeSinceStartup);
			return;
		}
		}
		Color val3 = new Color(1f, 0.88f, 0.22f);
		Color val4 = new Color(1f, 0.58f, 0.06f);
		Gradient val5 = new Gradient();
		val5.SetKeys(new GradientColorKey[3]
		{
			new GradientColorKey(new Color(1f, 0.96f, 0.45f), 0f),
			new GradientColorKey(val3, 0.5f),
			new GradientColorKey(val4, 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		});
		M1248("__thojyy_kill_coins", P_0 + Vector3.up * 0.45f, F0859, val3, val4, 34, 4.4f, 10.6f, 0.14f, 0.24f, 1.25f, 2.35f, (ParticleSystemShapeType)4, 0.22f, false, 2.6f, 0f, 0f, 8.5f, 0f, 30f, true, 0.16f, 24, val5);
		M1248("__thojyy_kill_coin_trails", P_0 + Vector3.up * 0.4f, F0858, Color.white, val3, 28, 3.8f, 9.2f, 0.08f, 0.16f, 0.95f, 1.9f, (ParticleSystemShapeType)4, 0.22f, false, 2.6f, 0f, 0f, 5f, 0f, 34f, true, 0.16f, 16);
		M1249(P_0, FxTextureLibrary.RingShockwave, val3, 0.35f, 3.8f, 0.48f, true, 65f, true, 3.6f, 9f, 0f, true, true);
		M1249(P_0, FxTextureLibrary.MagicRune, val4, 0.3f, 3f, 0.75f, true, -90f);
	}

	private void M1252(Vector3 P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		Gradient val = new Gradient();
		val.SetKeys(new GradientColorKey[4]
		{
			new GradientColorKey(new Color(1f, 0.28f, 0.48f), 0f),
			new GradientColorKey(new Color(1f, 0.86f, 0.2f), 0.33f),
			new GradientColorKey(new Color(0.24f, 0.94f, 0.68f), 0.66f),
			new GradientColorKey(new Color(0.34f, 0.72f, 1f), 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		});
		M1248("__thojyy_fx_confetti_petals", P_0, F0864, Color.white, Color.white, 42, 4.4f, 10.6f, 0.14f, 0.24f, 1.38f, 1.35f, (ParticleSystemShapeType)4, 0.24f, false, 2.6f, 0f, 0f, 6.5f, 1.55f, 40f, true, 0.16f, 28, val);
		M1248("__thojyy_fx_firework_stars", P_0 + Vector3.up * 1.15f, F0859, Color.white, Color.white, 28, 3.8f, 9.2f, 0.13f, 0.26f, 0.92f, 0.55f, (ParticleSystemShapeType)0, 0.25f, false, 2.6f, 0f, 0f, 5.5f, 0f, 36f, false, 0.16f, 24, val);
		M1248("__thojyy_fx_firework_trails", P_0 + Vector3.up * 0.9f, F0857, Color.white, Color.white, 22, 4.5f, 10.2f, 0.05f, 0.1f, 0.72f, 0.85f, (ParticleSystemShapeType)0, 0.22f, true, 3.4f, 0f, 0f, 0f, 0f, 36f, false, 0.16f, 16, val);
		M1249(P_0, FxTextureLibrary.RingShockwave, new Color(1f, 0.86f, 0.36f), 0.3f, 4.2f, 0.45f, false, 110f, true, 3.8f, 10f, 0f, true, true);
	}

	private void M1253(Vector3 P_0, Color P_1, float P_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		M1249(P_0 + Vector3.up * 0.08f, FxTextureLibrary.RingShockwave, P_1, 4.8f, 0.28f, 0.36f, true, -160f);
		M1249(P_0 + Vector3.up * 0.08f, FxTextureLibrary.MagicRune, Color.Lerp(P_1, Color.white, 0.25f), 4f, 0.25f, 0.36f, true, 190f);
		M1249(P_0 + Vector3.up * 0.08f, FxTextureLibrary.RingShockwave, Color.Lerp(P_1, Color.white, 0.5f), 0.3f, 6.2f, 0.48f, true, 90f, true, 5.2f, 13f, 0.36f, true, true);
		M1249(P_0 + Vector3.up * 0.08f, FxTextureLibrary.MagicRune, P_1, 0.3f, 5.2f, 0.56f, true, -120f, false, 0f, 4.5f, 0.36f);
		if (F0840.Count <= 52)
		{
			GameObject val = M1247("__thojyy_fx_void_orb", P_0 + Vector3.up * 0.9f);
			Material val2 = FxTextureLibrary.CreateUnlitMaterial(new Color(0.08f, 0.02f, 0.16f, 0.95f), 3120);
			GameObject val3 = FxTextureLibrary.CreatePrimitive((PrimitiveType)0, "CoreOrb", val.transform, Vector3.zero, Vector3.one * 0.85f, val2);
			FxTextureLibrary.StripColliders(val);
			T0104 t = new T0104
			{
				F0887 = val,
				F0921 = val3.transform,
				F0922 = val2,
				F0923 = P_2,
				F0924 = 0.36f,
				F0925 = P_1,
				F0888 = P_2 + 0.54f
			};
			t.F0889.Add(val2);
			F0840.Add(t);
		}
		M1248("__thojyy_fx_void_vortex", P_0 + Vector3.up * 0.9f, F0862, P_1 * 1.4f, new Color(0.12f, 0.02f, 0.25f), 32, -4.8f, -2.5f, 0.18f, 0.36f, 0.44f, 0f, (ParticleSystemShapeType)0, 2.5f, false, 2.6f, 7.5f, -3.2f, 4f);
		M1248("__thojyy_fx_void_rebound", P_0 + Vector3.up * 0.9f, F0858, Color.white, P_1 * 1.4f, 32, 0.2f, 0.5f, 0.1f, 0.22f, 0.52f, 0.25f, (ParticleSystemShapeType)0, 0.3f, false, 2.6f, 0f, 0f, 6f, 0f, 36f, false, 0.36f, 34);
		M1248("__thojyy_fx_void_embers", P_0 + Vector3.up * 0.9f, F0857, P_1 * 1.5f, Color.white, 6, 5f, 11f, 0.06f, 0.12f, 0.48f, 0.4f, (ParticleSystemShapeType)0, 0.2f, true, 3.4f, 0f, 0f, 0f, 0f, 36f, false, 0.36f, 26);
	}

	private void M1254(Vector3 P_0, Color P_1, float P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count > 52)
		{
			return;
		}
		M1216();
		GameObject val = M1247("__thojyy_fx_hit_arc", P_0);
		LineRenderer[] array = new LineRenderer[4];
		Vector3[][] array2 = new Vector3[4][];
		Material[] array3 = new Material[2];
		Transform[] array4 = new Transform[2];
		for (int i = 0; i < 4; i++)
		{
			GameObject val2 = M1247("arc_" + i, P_0);
			val2.transform.SetParent(val.transform, true);
			LineRenderer val3 = val2.AddComponent<LineRenderer>();
			((Renderer)val3).sharedMaterial = F0865;
			val3.useWorldSpace = true;
			val3.startWidth = ((i == 0) ? 0.11f : 0.065f);
			val3.endWidth = 0.018f;
			val3.startColor = Color.white;
			val3.endColor = P_1;
			val3.positionCount = 7;
			Vector3 val4 = P_0 + UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0.95f, 1.95f);
			Vector3[] array5 = new Vector3[7];
			for (int j = 0; j < 7; j++)
			{
				float num = (float)j / 6f;
				Vector3 val5 = Vector3.Lerp(P_0, val4, num);
				if (j > 0 && j < 6)
				{
					val5 += UnityEngine.Random.insideUnitSphere * 0.24f;
				}
				array5[j] = val5;
				val3.SetPosition(j, val5);
			}
			array[i] = val3;
			array2[i] = array5;
		}
		for (int k = 0; k < 2; k++)
		{
			Material val6 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.LightningArc, P_1, 3175);
			GameObject val7 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "ArcSprite_" + k, val.transform, Vector3.zero, new Vector3(0.55f, 1.45f, 1f), val6);
			val7.transform.localRotation = Quaternion.Euler(UnityEngine.Random.Range(-25f, 25f), (float)k * 90f, UnityEngine.Random.Range(-35f, 35f));
			array4[k] = val7.transform;
			array3[k] = val6;
		}
		FxTextureLibrary.StripColliders(val);
		Light val8 = val.AddComponent<Light>();
		val8.type = (LightType)2;
		val8.color = P_1;
		val8.range = 6.5f;
		val8.intensity = 3.4f;
		T0102 t = new T0102
		{
			F0887 = val,
			F0888 = P_2 + 0.22f,
			F0909 = P_2,
			F0910 = 0.22f,
			F0904 = array,
			F0905 = array2,
			F0906 = array4,
			F0907 = array3,
			F0908 = val8,
			F0911 = 3.4f,
			F0912 = P_1,
			F0913 = false
		};
		for (int l = 0; l < array3.Length; l++)
		{
			t.F0889.Add(array3[l]);
		}
		F0840.Add(t);
	}

	private void M1255(Vector3 P_0, Color P_1, float P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count > 52)
		{
			return;
		}
		M1216();
		GameObject val = M1247("__thojyy_fx_lightning", P_0 + Vector3.up * 1.4f);
		LineRenderer[] array = new LineRenderer[4];
		Vector3[][] array2 = new Vector3[4][];
		Vector3 val2 = P_0 + new Vector3(UnityEngine.Random.Range(-2.2f, 2.2f), 28f, UnityEngine.Random.Range(-2.2f, 2.2f));
		Vector3[] array3 = new Vector3[16];
		for (int i = 0; i < 4; i++)
		{
			GameObject val3 = M1247("bolt_" + i, P_0);
			val3.transform.SetParent(val.transform, true);
			LineRenderer val4 = val3.AddComponent<LineRenderer>();
			((Renderer)val4).sharedMaterial = F0865;
			val4.useWorldSpace = true;
			if (i == 0)
			{
				val4.startWidth = 0.48f;
				val4.endWidth = 0.16f;
				val4.startColor = Color.white;
				val4.endColor = Color.Lerp(P_1, Color.white, 0.35f);
				val4.positionCount = 16;
				for (int j = 0; j < 16; j++)
				{
					float num = (float)j / 15f;
					Vector3 val5 = Vector3.Lerp(val2, P_0, num);
					if (j > 0 && j < 15)
					{
						float num2 = 1.55f * (1f - num * 0.65f);
						val5 += new Vector3(UnityEngine.Random.Range(0f - num2, num2), 0f, UnityEngine.Random.Range(0f - num2, num2));
					}
					array3[j] = val5;
					val4.SetPosition(j, val5);
				}
				array2[i] = array3;
			}
			else
			{
				int num3 = Mathf.Clamp(3 + i * 3, 2, 12);
				Vector3 val6 = array3[num3];
				Vector3 val7 = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f - UnityEngine.Random.Range(0.75f, 1.4f), UnityEngine.Random.Range(-1f, 1f));
				Vector3 normalized = val7.normalized;
				Vector3 val8 = val6 + normalized * UnityEngine.Random.Range(6.5f, 11.5f);
				if (val8.y < P_0.y + 0.1f)
				{
					val8.y = P_0.y + 0.1f;
				}
				val4.startWidth = 0.17f;
				val4.endWidth = 0.03f;
				val4.startColor = Color.Lerp(P_1, Color.white, 0.4f);
				val4.endColor = P_1;
				val4.positionCount = 8;
				Vector3[] array4 = new Vector3[8];
				for (int k = 0; k < 8; k++)
				{
					float num4 = (float)k / 7f;
					Vector3 val9 = Vector3.Lerp(val6, val8, num4);
					if (k > 0 && k < 7)
					{
						val9 += UnityEngine.Random.insideUnitSphere * 0.75f;
					}
					array4[k] = val9;
					val4.SetPosition(k, val9);
				}
				array2[i] = array4;
			}
			array[i] = val4;
		}
		Material[] array5 = new Material[2];
		Transform[] array6 = new Transform[2];
		Vector3 val10 = Vector3.Lerp(P_0, val2, 0.35f);
		for (int l = 0; l < 2; l++)
		{
			Material val11 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.LightningArc, P_1, 3175);
			GameObject val12 = FxTextureLibrary.CreatePrimitive((PrimitiveType)5, "SkyArcQuad_" + l, null, val10, new Vector3(4.2f, 20f, 1f), val11);
			val12.transform.SetParent(val.transform, true);
			val12.transform.rotation = Quaternion.Euler(0f, (float)l * 90f + 22f, 0f);
			array6[l] = val12.transform;
			array5[l] = val11;
		}
		FxTextureLibrary.StripColliders(val);
		Light val13 = val.AddComponent<Light>();
		val13.type = (LightType)2;
		val13.color = P_1;
		val13.range = 20f;
		val13.intensity = 7f;
		T0102 t = new T0102
		{
			F0887 = val,
			F0888 = P_2 + 0.48f,
			F0909 = P_2,
			F0910 = 0.48f,
			F0904 = array,
			F0905 = array2,
			F0906 = array6,
			F0907 = array5,
			F0908 = val13,
			F0911 = 7f,
			F0912 = P_1,
			F0913 = true
		};
		for (int m = 0; m < array5.Length; m++)
		{
			t.F0889.Add(array5[m]);
		}
		F0840.Add(t);
	}

	private void M1256(Vector3 P_0, Color P_1, float P_2)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count <= 52)
		{
			M1216();
			GameObject val = M1247("__thojyy_fx_pillar", P_0);
			Material val2 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlareSoft, Color.Lerp(P_1, Color.white, 0.55f), 3140);
			Material val3 = FxTextureLibrary.CreateAdditiveMaterial(FxTextureLibrary.FlameJet, P_1, 3130);
			GameObject val4 = FxTextureLibrary.CreatePrimitive((PrimitiveType)2, "InnerBeam", val.transform, new Vector3(0f, 14f, 0f), new Vector3(0.7f, 18f, 0.7f), val2);
			GameObject val5 = FxTextureLibrary.CreatePrimitive((PrimitiveType)2, "OuterBeam", val.transform, new Vector3(0f, 13f, 0f), new Vector3(1.6f, 17f, 1.6f), val3);
			FxTextureLibrary.StripColliders(val);
			T0103 t = new T0103
			{
				F0887 = val,
				F0914 = val4.transform,
				F0915 = val5.transform,
				F0916 = val2,
				F0917 = val3,
				F0920 = P_1,
				F0918 = P_2,
				F0919 = 1.08f,
				F0888 = P_2 + 1.12f
			};
			t.F0889.Add(val2);
			t.F0889.Add(val3);
			F0840.Add(t);
		}
	}

	private void M1257(Vector3 P_0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		if (F0840.Count > 52)
		{
			return;
		}
		M1216();
		Color val = UiTheme.M0468(F0829.DissolveColorIdx);
		float num = Mathf.Clamp(1.35f / Mathf.Max(0.25f, F0829.DissolveSpeed), 0.35f, 3.2f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		M1249(P_0 + Vector3.up * 0.05f, FxTextureLibrary.MagicRune, val, 0.35f, 2.8f, num * 0.85f, true, 72f);
		M1249(P_0 + Vector3.up * 0.05f, FxTextureLibrary.RingShockwave, Color.Lerp(val, Color.white, 0.35f), 0.25f, 2.5f, num * 0.65f, true, 0f, false, 0f, 4.5f, 0f, true, true);
		Transform val2 = null;
		try
		{
			Collider[] array = Physics.OverlapSphere(P_0, 2.4f);
			foreach (Collider val3 in array)
			{
				if ((Object)(object)val3 == (Object)null || (Object)(object)((Component)val3).GetComponentInParent<Player>() != (Object)null || (Object)(object)((Component)val3).GetComponentInParent<Zombie>() != (Object)null || (Object)(object)((Component)val3).GetComponentInParent<Animal>() != (Object)null || (Object)(object)((Component)val3).GetComponentInParent<InteractableVehicle>() != (Object)null)
				{
					continue;
				}
				Transform val4 = ((Component)val3).transform;
				Transform val5 = null;
				bool flag = (Object)(object)((Component)val3).GetComponentInParent<CharacterJoint>() != (Object)null;
				while ((Object)(object)val4 != (Object)null)
				{
					if (!F0839.Contains(val4))
					{
						string name = ((Object)val4).name;
						if (name.IndexOf("Ragdoll", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Corpse", StringComparison.OrdinalIgnoreCase) >= 0 || (flag && name.IndexOf("Player", StringComparison.OrdinalIgnoreCase) >= 0))
						{
							val5 = val4;
							break;
						}
					}
					val4 = val4.parent;
				}
				if ((Object)(object)val5 != (Object)null)
				{
					val2 = val5;
					break;
				}
			}
		}
		catch
		{
		}
		GameObject val6 = M1247("__thojyy_fx_dissolve_ctrl", P_0 + Vector3.up * 0.45f);
		GameObject val7 = M1247("DissolveSparks", P_0 + Vector3.up * 0.45f);
		val7.transform.SetParent(val6.transform, true);
		ParticleSystem val8 = M1258(val7, F0858, Color.white, val * 1.45f, 36f, 0.08f, 0.18f, 4.4f, 2.2f, num);
		GameObject val9 = M1247("DissolveMotes", P_0 + Vector3.up * 0.45f);
		val9.transform.SetParent(val6.transform, true);
		ParticleSystem val10 = M1258(val9, F0857, val * 1.35f, new Color(val.r * 0.25f, val.g * 0.25f, val.b * 0.25f, 0f), 26f, 0.1f, 0.24f, 3.4f, 1.6f, num);
		val8.Play();
		val10.Play();
		if ((Object)(object)val2 != (Object)null)
		{
			F0839.Add(val2);
		}
		F0840.Add(new T0105
		{
			F0887 = val6,
			F0926 = val2,
			F0935 = F0839,
			F0927 = (((Object)(object)val2 != (Object)null) ? val2.localScale : Vector3.one),
			F0928 = P_0,
			F0929 = val6.transform,
			F0930 = val8,
			F0931 = val10,
			F0932 = realtimeSinceStartup,
			F0933 = num,
			F0888 = realtimeSinceStartup + num + 0.85f
		});
	}

	private static ParticleSystem M1258(GameObject P_0, Material P_1, Color P_2, Color P_3, float P_4, float P_5, float P_6, float P_7, float P_8, float P_9)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystem val = FxTextureLibrary.AddParticleSystem(P_0, P_1, (ParticleSystemSimulationSpace)1, 120);
		MainModule main = val.main;
		main.duration = P_9;
		main.loop = false;
		main.startLifetime = new MinMaxCurve(0.45f, 0.85f);
		main.startSpeed = new MinMaxCurve(0.25f, 0.9f);
		main.startSize = new MinMaxCurve(P_5, P_6);
		main.startColor = (MinMaxGradient)(P_2);
		main.gravityModifier = (MinMaxCurve)(-0.15f);
		EmissionModule emission = val.emission;
		emission.enabled = true;
		emission.rateOverTime = (MinMaxCurve)(P_4);
		ShapeModule shape = val.shape;
		shape.enabled = true;
		shape.shapeType = (ParticleSystemShapeType)10;
		shape.radius = 0.55f;
		shape.rotation = new Vector3(90f, 0f, 0f);
		VelocityOverLifetimeModule velocityOverLifetime = val.velocityOverLifetime;
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.orbitalY = (MinMaxCurve)(P_7);
		velocityOverLifetime.y = new MinMaxCurve(P_8 * 0.7f, P_8 * 1.2f);
		velocityOverLifetime.radial = (MinMaxCurve)(-0.35f);
		ColorOverLifetimeModule colorOverLifetime = val.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val2 = new Gradient();
		val2.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(P_2, 0f),
			new GradientColorKey(P_3, 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(1f, 0.18f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new MinMaxGradient(val2);
		SizeOverLifetimeModule sizeOverLifetime = val.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.05f));
		return val;
	}

	public void M1259(bool P_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 || !F0829.IsHudAllowed || !F0829.IsActive || (int)Event.current.type != 7)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (F0829.AnimeHitFx && F0836.Count > 0)
		{
			Camera instance = MainCamera.instance;
			for (int i = 0; i < F0836.Count; i++)
			{
				T0096 t = F0836[i];
				float num = Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / t.Duration);
				if (num >= 1f || (Object)(object)instance == (Object)null || !GraphicsDraw.WorldToScreen(instance, t.WorldPos, out var val) || !GraphicsDraw.IsPointOnScreen(val, 80f))
				{
					continue;
				}
				float num2 = ((num < 0.28f) ? Mathf.Lerp(0.18f, 1.22f, FxTextureLibrary.EaseOutBack(num / 0.28f, 2.15f)) : Mathf.Lerp(1.22f, 0.94f, FxTextureLibrary.EaseOutCubic((num - 0.28f) / 0.72f)));
				float num3 = ((num < 0.62f) ? 1f : (1f - FxTextureLibrary.EaseInOutSine((num - 0.62f) / 0.38f)));
				val.y -= FxTextureLibrary.EaseOutCubic(num) * (t.IsKill ? 34f : 24f);
				int num4 = (t.IsKill ? 16 : 10);
				if (GraphicsDraw.BeginGl2D())
				{
					try
					{
						for (int j = 0; j < num4; j++)
						{
							bool flag = j % 2 == 0;
							float num5 = (float)j / (float)num4 * (float)Math.PI * 2f + t.SeedAngle * ((float)Math.PI / 180f);
							float num6 = (flag ? (t.IsKill ? 17f : 12f) : (t.IsKill ? 24f : 17f)) * num2;
							float num7 = (flag ? (t.IsKill ? 52f : 36f) : (t.IsKill ? 38f : 27f)) * num2;
							Vector2 val2 = new Vector2(Mathf.Cos(num5), Mathf.Sin(num5));
							Color val3 = new Color(1f, 1f, 1f, num3 * (flag ? 0.92f : 0.6f));
							Color val4 = new Color(t.Accent.r, t.Accent.g, t.Accent.b, num3 * 0.06f);
							Vector2 val5 = val + val2 * num6;
							Vector2 val6 = val + val2 * num7;
							Color val7 = val3;
							Color val8 = val4;
							float num8;
							if (flag)
							{
								num8 = (t.IsKill ? 3.1f : 2.2f);
							}
							else
							{
								num8 = 1.3f;
							}
							GraphicsDraw.DrawLineGradientGl(val5, val6, val7, val8, num8, 0.4f);
						}
						float num9 = (t.IsKill ? 30f : 22f) * num2;
						float num10 = (t.SeedAngle - 22f) * ((float)Math.PI / 180f);
						Vector2 val9 = new Vector2(Mathf.Cos(num10), Mathf.Sin(num10));
						Color val10 = new Color(t.Accent.r, t.Accent.g, t.Accent.b, num3 * 0.42f);
						GraphicsDraw.DrawLineGradientGl(val - val9 * num9, val + val9 * num9, new Color(val10.r, val10.g, val10.b, 0f), val10, 1f, t.IsKill ? 5.2f : 3.8f);
					}
					finally
					{
						GraphicsDraw.EndGl();
					}
				}
				Color val11 = new Color(t.Accent.r, t.Accent.g, t.Accent.b, num3);
				GraphicsDraw.DrawText(val.x, val.y - 8f, t.Label, val11, true, t.IsKill);
			}
		}
		if (F0829.KillstreakAnnouncer && realtimeSinceStartup < ActiveStreakExpire && !string.IsNullOrEmpty(ActiveStreakTitle))
		{
			float num11 = ActiveStreakExpire - realtimeSinceStartup;
			float num12 = ((num11 < 0.45f) ? Mathf.Clamp01(num11 / 0.45f) : Mathf.Clamp01((2.85f - num11) / 0.16f));
			Rect val12 = UiTheme.PixelRect((float)Screen.width * 0.5f - 124f, 20f + (1f - num12) * -6f, 248f, 44f);
			Color color = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, num12);
			UiTheme.DrawStyleRect(val12, UiTheme.F0372, num12 * 0.94f);
			GraphicsDraw.FillRect(val12.x + 12f, val12.y, val12.width - 24f, 1f, new Color(1f, 1f, 1f, 0.08f * num12));
			UiTheme.DrawText(UiTheme.PixelRect(val12.x + 8f, val12.y + 6f, val12.width - 16f, 18f), ActiveStreakTitle, UiTheme.F0382, UiTheme.F0337);
			UiTheme.DrawText(UiTheme.PixelRect(val12.x + 8f, val12.y + 23f, val12.width - 16f, 15f), ActiveStreakSub ?? "", UiTheme.F0384, UiTheme.F0339);
			GUI.color = color;
		}
		if (!F0829.DetailedHitlog || F0835.Count <= 0)
		{
			return;
		}
		float num13 = ((F0829.Watermark && F0829.WatermarkCorner == 0) ? 58f : 18f);
		if (F0829.HudSpotify && F0829.HudSpotifyCorner == 0)
		{
			num13 += 52f;
		}
		float num14 = 18f;
		if (GraphicsDraw.BeginGl2D())
		{
			try
			{
				for (int k = 0; k < F0835.Count; k++)
				{
					T0095 t2 = F0835[k];
					float num15 = realtimeSinceStartup - t2.SpawnTime;
					if (!(num15 > 5.5f))
					{
						float num16 = ((num15 > 4.6f) ? Mathf.Clamp01((5.5f - num15) / 0.9f) : 1f);
						Rect val13 = UiTheme.PixelRect(num14, num13 + (float)k * 22f, 276f, 20f);
						GraphicsDraw.FillRectGl(val13.x, val13.y, val13.width, val13.height, new Color(0.055f, 0.058f, 0.082f, num16 * 0.86f));
						GraphicsDraw.FillRoundedRect(val13.x, val13.y, val13.width, val13.height, new Color(1f, 1f, 1f, 0.08f * num16));
						Color val14;
						if (t2.Killed)
						{
							val14 = UiTheme.F0344;
						}
						else
						{
							val14 = (t2.Headshot ? UiTheme.F0345 : UiTheme.F0324);
						}
						GraphicsDraw.FillCircleGl(new Vector2(val13.x + 10.5f, val13.y + 10f), 2.5f, new Color(val14.r, val14.g, val14.b, num16), 8);
					}
				}
			}
			finally
			{
				GraphicsDraw.EndGl();
			}
		}
		for (int l = 0; l < F0835.Count; l++)
		{
			T0095 t3 = F0835[l];
			float num17 = realtimeSinceStartup - t3.SpawnTime;
			if (!(num17 > 5.5f))
			{
				float num18 = ((num17 > 4.6f) ? Mathf.Clamp01((5.5f - num17) / 0.9f) : 1f);
				Rect val15 = UiTheme.PixelRect(num14, num13 + (float)l * 22f, 276f, 20f);
				string text = t3.CachedMsg ?? $"{t3.Victim} · {t3.Bone} · -{Mathf.RoundToInt(t3.Damage)}";
				UiTheme.DrawText(UiTheme.PixelRect(val15.x + 16f, val15.y + 2f, val15.width - 22f, 16f), text, UiTheme.F0385, new Color(UiTheme.F0338.r, UiTheme.F0338.g, UiTheme.F0338.b, num18));
			}
		}
	}

	private static string M1260(string P_0, byte[] P_1)
	{
		if (string.IsNullOrEmpty(P_0) || P_1 == null || P_1.Length == 0)
		{
			return null;
		}
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "thojyy_sfx_cache");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = Path.Combine(text, P_0);
			bool flag = !File.Exists(text2);
			if (!flag)
			{
				try
				{
					flag = new FileInfo(text2).Length != P_1.Length;
				}
				catch
				{
					flag = true;
				}
			}
			if (flag)
			{
				File.WriteAllBytes(text2, P_1);
			}
			return text2;
		}
		catch
		{
			return null;
		}
	}

	private static AudioClip M1261(string P_0, string P_1)
	{
		try
		{
			if (string.IsNullOrEmpty(P_0) || !File.Exists(P_0))
			{
				return null;
			}
			return M1262(File.ReadAllBytes(P_0), P_1);
		}
		catch
		{
			return null;
		}
	}

	private static AudioClip M1262(byte[] P_0, string P_1)
	{
		try
		{
			if (P_0 == null || P_0.Length < 44)
			{
				return null;
			}
			if (P_0[0] != 82 || P_0[1] != 73 || P_0[2] != 70 || P_0[3] != 70)
			{
				return null;
			}
			int num = 12;
			int num2 = 1;
			int num3 = 1;
			int num4 = 44100;
			int num5 = 2;
			int num6 = 16;
			int[] array = F0885;
			int[] array2 = F0886;
			int num7 = -1;
			int num8 = 0;
			while (num + 8 <= P_0.Length)
			{
				string text = Encoding.ASCII.GetString(P_0, num, 4);
				int num9 = BitConverter.ToInt32(P_0, num + 4);
				num += 8;
				if (num9 < 0)
				{
					break;
				}
				if (text == "fmt " && num9 >= 16 && num + num9 <= P_0.Length)
				{
					num2 = (ushort)BitConverter.ToInt16(P_0, num);
					num3 = Math.Max(1, (int)BitConverter.ToInt16(P_0, num + 2));
					num4 = Math.Max(8000, BitConverter.ToInt32(P_0, num + 4));
					num5 = Math.Max(1, (int)BitConverter.ToInt16(P_0, num + 12));
					num6 = BitConverter.ToInt16(P_0, num + 14);
					if (num2 == 65534 && num9 >= 40)
					{
						num2 = (ushort)BitConverter.ToInt16(P_0, num + 24);
					}
					else if (num2 == 2 && num9 >= 22)
					{
						int num10 = BitConverter.ToInt16(P_0, num + 20);
						if (num10 > 0 && num10 <= 32 && num9 >= 22 + num10 * 4)
						{
							array = new int[num10];
							array2 = new int[num10];
							for (int i = 0; i < num10; i++)
							{
								array[i] = BitConverter.ToInt16(P_0, num + 22 + i * 4);
								array2[i] = BitConverter.ToInt16(P_0, num + 24 + i * 4);
							}
						}
					}
					if (num2 != 1 && num2 != 2 && num2 != 3)
					{
						return null;
					}
				}
				else if (text == "data")
				{
					num7 = num;
					num8 = Math.Min(num9, P_0.Length - num);
					break;
				}
				if (num + num9 > P_0.Length)
				{
					break;
				}
				num += num9 + (num9 & 1);
			}
			if (num7 < 0 || num8 <= 0)
			{
				return null;
			}
			if (num2 == 2 && num6 == 4)
			{
				float[] array3 = M1263(P_0, num7, num8, num3, num5, array, array2);
				if (array3 == null || array3.Length < num3)
				{
					return null;
				}
				int num11 = array3.Length / num3;
				AudioClip val = AudioClip.Create(P_1, num11, num3, num4, false);
				val.SetData(array3, 0);
				return val;
			}
			int num12 = Math.Max(1, num6 / 8);
			int num13 = num8 / num12;
			int num14 = num13 / num3;
			if (num14 <= 0)
			{
				return null;
			}
			float[] array4 = new float[num13];
			if (num6 == 16 && num2 == 1)
			{
				for (int j = 0; j < num13; j++)
				{
					array4[j] = (float)BitConverter.ToInt16(P_0, num7 + j * 2) / 32768f;
				}
			}
			else if (num6 == 24 && num2 == 1)
			{
				for (int k = 0; k < num13; k++)
				{
					int num15 = num7 + k * 3;
					int num16 = P_0[num15] | (P_0[num15 + 1] << 8) | ((sbyte)P_0[num15 + 2] << 16);
					array4[k] = (float)num16 / 8388608f;
				}
			}
			else if (num6 == 8 && num2 == 1)
			{
				for (int l = 0; l < num13; l++)
				{
					array4[l] = (float)(P_0[num7 + l] - 128) / 128f;
				}
			}
			else if (num6 == 32 && num2 == 3)
			{
				for (int m = 0; m < num13; m++)
				{
					array4[m] = BitConverter.ToSingle(P_0, num7 + m * 4);
				}
			}
			else
			{
				if (num6 != 32 || num2 != 1)
				{
					return null;
				}
				for (int n = 0; n < num13; n++)
				{
					array4[n] = (float)BitConverter.ToInt32(P_0, num7 + n * 4) / 2.1474836E+09f;
				}
			}
			AudioClip val2 = AudioClip.Create(P_1, num14, num3, num4, false);
			val2.SetData(array4, 0);
			return val2;
		}
		catch
		{
			return null;
		}
	}

	private static float[] M1263(byte[] P_0, int P_1, int P_2, int P_3, int P_4, int[] P_5, int[] P_6)
	{
		if ((P_3 != 1 && P_3 != 2) || P_4 < 7 * P_3)
		{
			return null;
		}
		int num = 7 * P_3;
		int num2 = P_3 + (P_4 - num) * 2;
		List<float> list = new List<float>((P_2 + P_4 - 1) / P_4 * num2);
		int[] array = new int[2];
		int[] array2 = new int[2];
		int[] array3 = new int[2];
		int[] array4 = new int[2];
		int[] array5 = new int[2];
		int num3 = Math.Min(P_0.Length, P_1 + P_2);
		for (int i = P_1; i + num <= num3; i += P_4)
		{
			int num4 = Math.Min(num3, i + P_4);
			int num5 = i;
			for (int j = 0; j < P_3; j++)
			{
				int num6 = P_0[num5++];
				if (num6 < 0 || num6 >= P_5.Length)
				{
					num6 = 0;
				}
				array[j] = P_5[num6];
				array2[j] = P_6[num6];
			}
			for (int k = 0; k < P_3; k++)
			{
				array3[k] = BitConverter.ToInt16(P_0, num5);
				num5 += 2;
			}
			for (int l = 0; l < P_3; l++)
			{
				array4[l] = BitConverter.ToInt16(P_0, num5);
				num5 += 2;
			}
			for (int m = 0; m < P_3; m++)
			{
				array5[m] = BitConverter.ToInt16(P_0, num5);
				num5 += 2;
			}
			for (int n = 0; n < P_3; n++)
			{
				list.Add((float)array5[n] / 32768f);
			}
			for (int num7 = 0; num7 < P_3; num7++)
			{
				list.Add((float)array4[num7] / 32768f);
			}
			int num8 = 0;
			while (num5 < num4)
			{
				byte b = P_0[num5++];
				for (int num9 = 0; num9 < 2; num9++)
				{
					int num10 = ((num9 == 0) ? ((b >> 4) & 0xF) : (b & 0xF));
					int num11 = ((num10 >= 8) ? (num10 - 16) : num10);
					int num12 = (array4[num8] * array[num8] + array5[num8] * array2[num8]) / 256 + num11 * array3[num8];
					if (num12 > 32767)
					{
						num12 = 32767;
					}
					else if (num12 < -32768)
					{
						num12 = -32768;
					}
					array5[num8] = array4[num8];
					array4[num8] = num12;
					array3[num8] = Math.Max(16, F0884[num10] * array3[num8] / 256);
					list.Add((float)num12 / 32768f);
					if (P_3 == 2)
					{
						num8 ^= 1;
					}
				}
			}
		}
		if (P_3 == 2 && (list.Count & 1) != 0)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list.ToArray();
	}

	public void Dispose()
	{
		F0833.Clear();
		F0834.Clear();
		F0835.Clear();
		F0836.Clear();
		F0837.Clear();
		F0838.Clear();
		F0839.Clear();
		F0841.Clear();
		F0843.Clear();
		F0844.Clear();
		KillHeat = 0f;
		F0851 = 0;
		ActiveStreakTitle = null;
		ActiveStreakSub = null;
		ActiveStreakExpire = 0f;
		LastHitConfirmTime = -100f;
		LastHitConfirmHeadshot = false;
		LastHitConfirmKill = false;
		for (int i = 0; i < F0840.Count; i++)
		{
			F0840[i].DisposeFx();
			if ((Object)(object)F0840[i].F0887 != (Object)null)
			{
				Object.Destroy((Object)(object)F0840[i].F0887);
			}
		}
		F0840.Clear();
	}

	public void M1265()
	{
		DetachHooks();
		F0833.Clear();
		F0835.Clear();
		F0836.Clear();
		F0837.Clear();
		F0838.Clear();
		F0839.Clear();
		F0841.Clear();
		F0843.Clear();
		F0844.Clear();
		KillHeat = 0f;
		F0851 = 0;
		ActiveStreakTitle = null;
		ActiveStreakSub = null;
		ActiveStreakExpire = 0f;
		LastHitConfirmTime = -100f;
		LastHitConfirmHeadshot = false;
		LastHitConfirmKill = false;
		for (int i = 0; i < F0849.Length; i++)
		{
			if ((Object)(object)F0849[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F0849[i]);
				F0849[i] = null;
			}
		}
		for (int j = 0; j < F0850.Length; j++)
		{
			if ((Object)(object)F0850[j] != (Object)null)
			{
				Object.Destroy((Object)(object)F0850[j]);
				F0850[j] = null;
			}
		}
		AnnouncerCustomCount = 0;
		for (int k = 0; k < F0840.Count; k++)
		{
			F0840[k].DisposeFx();
			if ((Object)(object)F0840[k].F0887 != (Object)null)
			{
				Object.Destroy((Object)(object)F0840[k].F0887);
			}
		}
		F0840.Clear();
		for (int l = 0; l < F0831.Count; l++)
		{
			if ((Object)(object)F0831[l].Clip != (Object)null)
			{
				Object.Destroy((Object)(object)F0831[l].Clip);
			}
		}
		F0831.Clear();
		if ((Object)(object)F0856 != (Object)null)
		{
			Object.Destroy((Object)(object)F0856);
			F0856 = null;
			F0853 = null;
			F0854 = null;
			F0855 = null;
		}
		M1266(ref F0857);
		M1266(ref F0858);
		M1266(ref F0859);
		M1266(ref F0860);
		M1266(ref F0861);
		M1266(ref F0862);
		M1266(ref F0863);
		M1266(ref F0864);
		M1266(ref F0865);
		F0867 = false;
	}

	private static void M1266(ref Material P_0)
	{
		if ((Object)(object)P_0 != (Object)null)
		{
			Object.Destroy((Object)(object)P_0);
			P_0 = null;
		}
	}
}
