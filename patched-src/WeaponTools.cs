using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public class WeaponTools
{
	public struct T0208
	{
		public Vector3 WorldPos;

		public string Text;

		public Color Color;

		public float SpawnTime;
	}

	private struct T0209
	{
		public Vector3 Start;

		public Vector3 End;

		public float SpawnTime;

		public bool Headshot;

		public bool HitEntity;

		public int Seed;
	}

	private struct T0210
	{
		public Vector3 Point;

		public float SpawnTime;

		public bool Headshot;
	}

	private sealed class T0211
	{
		public ItemMeleeAsset F2364;

		public float F2365;

		public byte F2366;

		public bool F2367;

		public float F2368;

		public float F2369;

		public float F2370;

		public float F2371;

		public float F2372;
	}

	private sealed class T0212
	{
		public ItemGunAsset F2373;

		public byte F2374;

		public bool F2375;

		public bool F2376;

		public bool F2377;

		public float F2378;

		public float F2379;

		public float F2380;

		public float F2381;

		public float F2382;

		public float F2383;

		public float F2384;

		public float F2385;

		public float F2386;

		public float F2387;

		public float F2388;

		public float F2389;

		public float F2390;

		public float F2391;

		public float F2392;

		public float F2393;

		public float F2394;

		public float F2395;

		public float F2396;

		public float F2397;

		public float F2398;

		public float F2399;

		public float F2400;

		public float F2401;

		public float F2402;

		public float F2403;

		public float F2404;

		public float F2405;

		public bool F2406;

		public bool F2407;

		public float F2408;

		public float F2409;

		public float F2410;

		public float F2411;

		public byte F2412;

		public float F2413;

		public float F2414;

		public float F2415;

		public float F2416;

		public float F2417;
	}

	private struct T0213
	{
		public bool Valid;

		public bool Sp;

		public bool IsActive;

		public bool NoRecoil;

		public bool NoSpread;

		public bool SilentSpreadless;

		public bool RapidFire;

		public bool ForceFullAuto;

		public bool InstantReload;

		public bool InstantAds;

		public bool NoGunJam;

		public bool NoBulletDrop;

		public bool ExtendedRange;

		public bool DemolitionBullets;

		public int RecoilPctX100;

		public int FireRateX100;

		public bool M2450(in T0213 P_0)
		{
			if (Valid && P_0.Valid && Sp == P_0.Sp && IsActive == P_0.IsActive && NoRecoil == P_0.NoRecoil && NoSpread == P_0.NoSpread && SilentSpreadless == P_0.SilentSpreadless && RapidFire == P_0.RapidFire && ForceFullAuto == P_0.ForceFullAuto && InstantReload == P_0.InstantReload && InstantAds == P_0.InstantAds && NoGunJam == P_0.NoGunJam && NoBulletDrop == P_0.NoBulletDrop && ExtendedRange == P_0.ExtendedRange && DemolitionBullets == P_0.DemolitionBullets && RecoilPctX100 == P_0.RecoilPctX100)
			{
				return FireRateX100 == P_0.FireRateX100;
			}
			return false;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0214
	{
		public static readonly T0214 _003C_003E9 = new T0214();

		public static Comparison<RaycastHit> _003C_003E9__96_0;

		public static Predicate<ItemCaliberAsset> _003C_003E9__224_0;

		public static Comparison<ItemCaliberAsset> _003C_003E9__224_1;

		internal int M2451(RaycastHit P_0, RaycastHit P_1)
		{
			return P_0.distance.CompareTo(P_1.distance);
		}

		internal bool M2452(ItemCaliberAsset P_0)
		{
			if (P_0 != null && !string.IsNullOrEmpty(((ItemAsset)P_0).itemName))
			{
				return ((Asset)P_0).id == 0;
			}
			return true;
		}

		internal int M2453(ItemCaliberAsset P_0, ItemCaliberAsset P_1)
		{
			return string.Compare(((ItemAsset)P_0).itemName, ((ItemAsset)P_1).itemName, StringComparison.OrdinalIgnoreCase);
		}
	}

	private static readonly FieldInfo F2216 = typeof(ItemGunAsset).GetField("<baseSpreadAngleRadians>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2217 = typeof(ItemGunAsset).GetField("<aimInDuration>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2218 = typeof(ItemGunAsset).GetField("<canAimDuringSprint>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2219 = typeof(ItemGunAsset).GetField("<ShouldForceStopAimingAfterShooting>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2220 = typeof(ItemGunAsset).GetField("<bulletGravityMultiplier>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2221 = typeof(ItemGunAsset).GetField("<canEverJam>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly MethodInfo F2222 = typeof(ItemGunAsset).GetProperty("canEverJam", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetSetMethod(nonPublic: true);

	private static readonly FieldInfo F2223 = typeof(ItemMeleeAsset).GetField("_stamina", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo F2224 = typeof(ItemMeleeAsset).GetField("_isRepeated", BindingFlags.Instance | BindingFlags.NonPublic);

	public static readonly (string label, ERagdollEffect fx)[] RagdollEffects = new (string, ERagdollEffect)[10]
	{
		("Default", (ERagdollEffect)0),
		("Gold", (ERagdollEffect)3),
		("Zero Kelvin", (ERagdollEffect)4),
		("Rainbow", (ERagdollEffect)12),
		("Soul Red", (ERagdollEffect)8),
		("Soul Magenta", (ERagdollEffect)7),
		("Soul Green", (ERagdollEffect)6),
		("Void", (ERagdollEffect)11),
		("Silver", (ERagdollEffect)2),
		("Rosegold", (ERagdollEffect)10)
	};

	private readonly CheatConfig config;

	private readonly List<T0208> F2227 = new List<T0208>();

	private readonly List<T0209> F2228 = new List<T0209>(48);

	private readonly List<T0210> F2229 = new List<T0210>(24);

	private readonly Dictionary<ushort, T0212> gunStateCache = new Dictionary<ushort, T0212>();

	private readonly Dictionary<ushort, T0211> meleeStateCache = new Dictionary<ushort, T0211>();

	private readonly List<ItemCaliberAsset> compatibleAttachments = new List<ItemCaliberAsset>();

	private List<ItemCaliberAsset> F2233;

	private bool F2234;

	private EarlyUpdateDriver F2235;

	private LateUpdateDriver F2236;

	private float F2237;

	private float F2238 = -10f;

	private bool F2239;

	private float F2240 = 1f;

	private bool F2241;

	private bool F2242;

	private bool F2243;

	private EFiremode F2244 = (EFiremode)1;

	private ushort F2245;

	private ushort F2246;

	private float F2247;

	private float F2248;

	private UseableMelee F2249;

	private float F2250;

	private float F2251;

	private uint F2252;

	private uint F2253;

	private bool F2254;

	private ushort F2255;

	private UseableGun F2256;

	private bool F2257;

	private UseableGun F2258;

	private uint F2259;

	private bool F2260;

	private Rk4Spring3 F2261;

	private Vector3 F2262;

	private bool F2263;

	private float F2264;

	private float F2265;

	private int F2266;

	private int F2267 = -1;

	private static readonly object[] F2268 = new object[1] { 0.02f };

	private bool F2269;

	private Vector3 F2270;

	private int F2271;

	public static bool F2272;

	public static float F2273;

	public static float F2274;

	private UseableGun F2275;

	private float F2276 = -1f;

	private float F2277 = -1f;

	private int F2278 = -1;

	private int F2279;

	private CommandBuffer F2280;

	private Camera F2281;

	private Mesh F2282;

	private Material F2283;

	private readonly List<Vector3> F2284 = new List<Vector3>(1024);

	private readonly List<Color> F2285 = new List<Color>(1024);

	private readonly List<int> F2286 = new List<int>(2048);

	public int F2287;

	public string F2288 = "";

	public string F2289 = "";

	private ushort F2290;

	private int F2291 = -1;

	private string F2292;

	private static readonly int F2293 = RayMasks.BLOCK_COLLISION & -25171457;

	private const BindingFlags F2294 = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly MethodInfo F2295 = typeof(UseableGun).GetMethod("updateInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F2296 = typeof(UseableGun).GetMethod("UpdateAimInDuration", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F2297 = typeof(UseableGun).GetMethod("UpdateMovementSpeedMultiplier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2298 = typeof(UseableGun).GetField("firemode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2299 = typeof(UseableGun).GetField("isReloading", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2300 = typeof(UseableGun).GetField("isHammering", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2301 = typeof(UseableGun).GetField("isAttaching", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2302 = typeof(UseableGun).GetField("isUnjamming", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2303 = typeof(UseableGun).GetField("needsHammer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2304 = typeof(UseableGun).GetField("needsRechamber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2305 = typeof(UseableGun).GetField("needsUnplace", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2306 = typeof(UseableGun).GetField("needsReplace", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2307 = typeof(UseableGun).GetField("shotCountForRechamber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2308 = typeof(UseableGun).GetField("firstAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2309 = typeof(UseableGun).GetField("thirdAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2310 = typeof(UseableGun).GetField("reloadTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2311 = typeof(UseableGun).GetField("hammerTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2312 = typeof(UseableGun).GetField("unjamChamberDuration", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2313 = typeof(UseableGun).GetField("ammo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2314 = typeof(UseableGun).GetField("lastShot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2315 = typeof(PlayerEquipment).GetField("equipAnimCompletedTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2316 = typeof(PlayerEquipment).GetField("equipAnimLengthFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2317 = typeof(PlayerEquipment).GetField("lastEquip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2318 = typeof(UseableMelee).GetField("weakAttackAnimLengthSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2319 = typeof(UseableMelee).GetField("strongAttackAnimLengthSeconds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2320 = typeof(UseableMelee).GetField("weakAttackAnimLengthFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2321 = typeof(UseableMelee).GetField("strongAttackAnimLengthFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2322 = typeof(PlayerLook).GetField("_yaw", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2323 = typeof(PlayerLook).GetField("_pitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2324 = typeof(PlayerLook).GetField("recoil_x", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2325 = typeof(PlayerLook).GetField("recoil_y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F2326 = typeof(PlayerLook).GetMethod("clampPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F2327 = typeof(PlayerLook).GetMethod("clampYaw", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F2328 = typeof(PlayerLook).GetMethod("updateAim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2329 = typeof(PlayerLook).GetField("flinchLocalRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2330 = typeof(PlayerLook).GetField("smoothedExplosionLocalRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2331 = typeof(PlayerLook).GetField("targetExplosionLocalRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2332 = typeof(Rk4Spring3).GetField("currentVelocity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2333 = typeof(Rk4Spring2).GetField("currentVelocity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2334 = typeof(Rk4SpringQ).GetField("currentVelocity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2335 = typeof(UseableGun).GetField("steadyAccuracy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2336 = typeof(UseableGun).GetField("swayTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2337 = typeof(PlayerAnimator).GetField("blendedViewmodelSwayMultiplier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2338 = typeof(PlayerAnimator).GetField("lastFramePitchInput", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2339 = typeof(PlayerAnimator).GetField("lastFrameYawInput", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2340 = typeof(PlayerAnimator).GetField("lastFrameHadItemPosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F2341 = typeof(PlayerAnimator).GetField("viewmodelSmoothedExplosionLocalRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly Action<PlayerLook, float> F2342 = ReflectionHelpers.CreateFieldSetter<PlayerLook, float>(F2322);

	private static readonly Action<PlayerLook, float> F2343 = ReflectionHelpers.CreateFieldSetter<PlayerLook, float>(F2323);

	private static readonly Action<PlayerLook, float> F2344 = ReflectionHelpers.CreateFieldSetter<PlayerLook, float>(F2324);

	private static readonly Action<PlayerLook, float> F2345 = ReflectionHelpers.CreateFieldSetter<PlayerLook, float>(F2325);

	private static readonly Action<PlayerLook> F2346 = ReflectionHelpers.CreateInstanceMethodInvoker<PlayerLook>(F2326);

	private static readonly Action<PlayerLook> F2347 = ReflectionHelpers.CreateInstanceMethodInvoker<PlayerLook>(F2327);

	private static readonly Action<PlayerLook, float> F2348 = ReflectionHelpers.CreateInstanceMethodInvoker1<PlayerLook, float>(F2328);

	private static readonly Action<PlayerLook, Quaternion> F2349 = ReflectionHelpers.CreateFieldSetter<PlayerLook, Quaternion>(F2329);

	private static readonly Action<PlayerLook, Quaternion> F2350 = ReflectionHelpers.CreateFieldSetter<PlayerLook, Quaternion>(F2330);

	private static readonly Action<PlayerAnimator, Quaternion> F2351 = ReflectionHelpers.CreateFieldSetter<PlayerAnimator, Quaternion>(F2341);

	private static readonly Action<PlayerAnimator, float> F2352 = ReflectionHelpers.CreateFieldSetter<PlayerAnimator, float>(F2337);

	private static readonly Action<PlayerAnimator, float> F2353 = ReflectionHelpers.CreateFieldSetter<PlayerAnimator, float>(F2338);

	private static readonly Action<PlayerAnimator, float> F2354 = ReflectionHelpers.CreateFieldSetter<PlayerAnimator, float>(F2339);

	private static readonly Action<PlayerAnimator, bool> F2355 = ReflectionHelpers.CreateFieldSetter<PlayerAnimator, bool>(F2340);

	private static readonly global::StructFieldGetter<Rk4Spring3, Vector3> F2356 = ReflectionHelpers.CreateStructFieldGetter<Rk4Spring3, Vector3>(F2332);

	private static readonly global::StructFieldSetter<Rk4Spring3, Vector3> F2357 = ReflectionHelpers.CreateStructFieldSetter<Rk4Spring3, Vector3>(F2332);

	private static readonly global::StructFieldSetter<Rk4Spring2, Vector2> F2358 = ReflectionHelpers.CreateStructFieldSetter<Rk4Spring2, Vector2>(F2333);

	private static readonly global::StructFieldSetter<Rk4SpringQ, Vector3> F2359 = ReflectionHelpers.CreateStructFieldSetter<Rk4SpringQ, Vector3>(F2334);

	private static readonly Func<UseableGun, uint> F2360 = ReflectionHelpers.CreateFieldGetter<UseableGun, uint>(F2335);

	private static readonly Action<UseableGun, uint> F2361 = ReflectionHelpers.CreateFieldSetter<UseableGun, uint>(F2335);

	private static readonly Action<UseableGun, float> F2362 = ReflectionHelpers.CreateFieldSetter<UseableGun, float>(F2336);

	private T0213 F2363;

	public IReadOnlyList<ItemCaliberAsset> CompatibleAttachments => compatibleAttachments;

	public ItemGunAsset HeldGun
	{
		get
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
				obj = ((equipment != null) ? equipment.asset : null);
			}
			return (ItemGunAsset)((obj is ItemGunAsset) ? obj : null);
		}
	}

	private static void M2381(ItemGunAsset P_0, bool P_1)
	{
		if (P_0 != null)
		{
			if (F2221 != null)
			{
				F2221.SetValue(P_0, P_1);
				return;
			}
			F2222?.Invoke(P_0, new object[1] { P_1 });
		}
	}

	public void M2382()
	{
		F2267 = F2266;
	}

	public static bool IsLocalInstigator(object P_0, Player P_1)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null)
		{
			return false;
		}
		if (Time.realtimeSinceStartup <= F2273)
		{
			return true;
		}
		if (P_0 == null)
		{
			return false;
		}
		if (P_0 == P_1)
		{
			return true;
		}
		Component val = (Component)((P_0 is Component) ? P_0 : null);
		if (val != null && (Object)(object)val.transform != (Object)null && val.transform.IsChildOf(((Component)P_1).transform))
		{
			return true;
		}
		if (P_1.channel?.owner != null && P_1.channel.owner.playerID != null && P_0.Equals(P_1.channel.owner.playerID.steamID))
		{
			return true;
		}
		return false;
	}

	public WeaponTools(CheatConfig P_0)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
	}

	public void Initialize(GameObject P_0 = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		if ((Object)(object)P_0 != (Object)null)
		{
			if ((Object)(object)F2235 == (Object)null)
			{
				F2235 = P_0.GetComponent<EarlyUpdateDriver>() ?? P_0.AddComponent<EarlyUpdateDriver>();
			}
			F2235.F2418 = this;
			if ((Object)(object)F2236 == (Object)null)
			{
				F2236 = P_0.GetComponent<LateUpdateDriver>() ?? P_0.AddComponent<LateUpdateDriver>();
			}
			F2236.F2419 = this;
		}
		if (!F2234)
		{
			DamageTool.damageZombieRequested += OnDamageZombie;
			DamageTool.damageAnimalRequested += OnDamageAnimal;
			DamageTool.damagePlayerRequested += OnDamagePlayer;
			UseableGun.onBulletHit += OnBulletHit;
			F2234 = true;
		}
	}

	public void Shutdown()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		M2408();
		M2409(Player.LocalPlayer, false);
		if ((Object)(object)F2235 != (Object)null)
		{
			F2235.F2418 = null;
			Object.Destroy((Object)(object)F2235);
			F2235 = null;
		}
		if ((Object)(object)F2236 != (Object)null)
		{
			F2236.F2419 = null;
			Object.Destroy((Object)(object)F2236);
			F2236 = null;
		}
		if (F2234)
		{
			DamageTool.damageZombieRequested -= OnDamageZombie;
			DamageTool.damageAnimalRequested -= OnDamageAnimal;
			DamageTool.damagePlayerRequested -= OnDamagePlayer;
			UseableGun.onBulletHit -= OnBulletHit;
			F2234 = false;
		}
		ResetWeaponState();
		M2426();
		DisposeTracers();
	}

	public void SpawnTracer(Vector3 P_0, Vector3 P_1, bool P_2, bool P_3)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (!config.BulletTracers)
		{
			return;
		}
		if (F2228.Count > 44)
		{
			F2228.RemoveAt(0);
		}
		F2278 = Time.frameCount;
		F2228.Add(new T0209
		{
			Start = P_0,
			End = P_1,
			SpawnTime = Time.realtimeSinceStartup,
			Headshot = P_2,
			HitEntity = P_3,
			Seed = ++F2279
		});
		if (config.BulletImpactRing)
		{
			if (F2229.Count > 24)
			{
				F2229.RemoveAt(0);
			}
			F2229.Add(new T0210
			{
				Point = P_1,
				SpawnTime = Time.realtimeSinceStartup,
				Headshot = P_2
			});
		}
		if (config.BulletImpactMarkers)
		{
			TacticalSensors.AddBulletImpact(P_1, Vector3.Distance(P_0, P_1), P_2);
		}
	}

	public void M2387(Vector3 P_0, bool P_1)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (WorldState.InWorld && config.IsActive)
		{
			if (config.Hitmarkers)
			{
				F2238 = Time.realtimeSinceStartup;
				F2239 = P_1;
			}
			if (WorldState.InSingleplayerWorld && config.ExplosiveBullets && P_0 != Vector3.zero)
			{
				M2393(P_0);
			}
		}
	}

	private void OnBulletHit(UseableGun P_0, BulletInfo P_1, InputInfo P_2, ref bool P_3)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		if (!P_3 || !WorldState.InSingleplayerWorld || !config.IsActive || P_2 == null || (Object)(object)P_0 == (Object)null || (Object)(object)((PlayerCaller)P_0).player != (Object)(object)Player.LocalPlayer)
		{
			return;
		}
		bool flag = (Object)(object)P_2.zombie != (Object)null || (Object)(object)P_2.animal != (Object)null || (Object)(object)P_2.player != (Object)null || (Object)(object)P_2.vehicle != (Object)null;
		bool flag2 = (int)P_2.limb == 13 && ((Object)(object)P_2.zombie != (Object)null || (Object)(object)P_2.animal != (Object)null || (Object)(object)P_2.player != (Object)null);
		Vector3 val = P_2.point;
		Camera instance = MainCamera.instance;
		Vector3 val2;
		if (P_1 != null && P_1.origin != Vector3.zero)
		{
			val2 = P_1.origin;
		}
		else
		{
			val2 = (((Object)(object)instance != (Object)null) ? (((Component)instance).transform.position + ((Component)instance).transform.right * 0.14f - ((Component)instance).transform.up * 0.1f + ((Component)instance).transform.forward * 0.25f) : (((Component)((PlayerCaller)P_0).player).transform.position + Vector3.up * 1.5f));
		}
		if (config.Wallbang && !flag && P_2.point != Vector3.zero && TryApplyBulletHit(P_0, val2, P_2.point, out var val3, out var flag3))
		{
			val = val3;
			flag = true;
			flag2 = flag3;
		}
		if (config.BulletTracers && val != Vector3.zero)
		{
			if (Time.frameCount == F2278 && F2228.Count > 0)
			{
				int index = F2228.Count - 1;
				T0209 value = F2228[index];
				value.End = val;
				value.Headshot |= flag2;
				value.HitEntity |= flag;
				F2228[index] = value;
				if (config.BulletImpactRing && F2229.Count > 0)
				{
					int index2 = F2229.Count - 1;
					T0210 value2 = F2229[index2];
					value2.Point = val;
					value2.Headshot |= flag2;
					F2229[index2] = value2;
				}
			}
			else
			{
				SpawnTracer(val2, val, flag2, flag);
			}
		}
		else if (config.BulletImpactMarkers && val != Vector3.zero)
		{
			TacticalSensors.AddBulletImpact(val, Vector3.Distance(val2, val), flag2);
		}
		if (config.Hitmarkers & flag)
		{
			F2238 = Time.realtimeSinceStartup;
			F2239 = flag2;
		}
		if (config.ExplosiveBullets && val != Vector3.zero)
		{
			M2393(val);
		}
	}

	private float M2389(UseableGun P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return 1f;
		}
		float num = 1f;
		if (!config.InfiniteDurability)
		{
			Player player = ((PlayerCaller)P_0).player;
			if ((Object)(object)((player != null) ? player.equipment : null) != (Object)null && ((PlayerCaller)P_0).player.equipment.quality < 50)
			{
				num = 0.5f + 0.5f * ((float)(int)((PlayerCaller)P_0).player.equipment.quality / 50f);
			}
		}
		ItemBarrelAsset val = null;
		Player player2 = ((PlayerCaller)P_0).player;
		object obj;
		if (player2 == null)
		{
			obj = null;
		}
		else
		{
			PlayerEquipment equipment = player2.equipment;
			obj = ((equipment != null) ? equipment.state : null);
		}
		byte[] array = (byte[])obj;
		if (array != null && array.Length >= 8)
		{
			ushort num2 = BitConverter.ToUInt16(array, 6);
			if (num2 != 0)
			{
				Asset val2 = Assets.find((EAssetType)1, num2);
				val = (ItemBarrelAsset)(object)((val2 is ItemBarrelAsset) ? val2 : null);
			}
		}
		float num3 = ((val != null && ((ItemCaliberAsset)val).ballisticDamageMultiplier > 0.01f) ? ((ItemCaliberAsset)val).ballisticDamageMultiplier : 1f);
		return num * num3;
	}

	private static float M2390(Vector3 P_0, Vector3 P_1, Vector3 P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_0 - P_1 * 0.06f;
		RaycastHit val2 = default;
		if (Physics.Linecast(P_2, val, out val2, F2293, (QueryTriggerInteraction)1))
		{
			return Mathf.Max(0.12f, Vector3.Distance(P_0, val2.point));
		}
		if (Physics.CheckSphere(P_2, 0.03f, F2293, (QueryTriggerInteraction)1))
		{
			return Vector3.Distance(P_0, P_2);
		}
		return 0.12f;
	}

	private bool TryApplyBulletHit(UseableGun P_0, Vector3 P_1, Vector3 P_2, out Vector3 P_3, out bool P_4)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Invalid comparison between Unknown and I4
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Invalid comparison between Unknown and I4
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Invalid comparison between Unknown and I4
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Invalid comparison between Unknown and I4
		P_3 = P_2;
		P_4 = false;
		ItemGunAsset equippedGunAsset = P_0.equippedGunAsset;
		Player player = ((PlayerCaller)P_0).player;
		if (equippedGunAsset == null || (Object)(object)player == (Object)null)
		{
			return false;
		}
		Vector3 val = P_2 - P_1;
		float magnitude = val.magnitude;
		if (magnitude < 0.05f)
		{
			return false;
		}
		Vector3 val2 = val / magnitude;
		float num = (config.ExtendedRange ? Mathf.Max(((ItemWeaponAsset)equippedGunAsset).range, 850f) : ((ItemWeaponAsset)equippedGunAsset).range) - magnitude;
		if (num <= 0.35f)
		{
			return false;
		}
		float num2 = Mathf.Clamp(config.WallbangThickness, 1f, 18f);
		float num3 = Mathf.Min(num, num2 + 65f);
		RaycastHit[] array = Physics.RaycastAll(P_2 + val2 * 0.12f, val2, num3, RayMasks.DAMAGE_CLIENT, (QueryTriggerInteraction)1);
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Array.Sort(array, (RaycastHit val8, RaycastHit val9) => val8.distance.CompareTo(val9.distance));
		float num4 = 0f;
		float times = M2389(P_0);
		ERagdollEffect ragdollEffect = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length) ? ((int)RagdollEffects[config.RagdollEffectIndex].fx) : 0);
		EPlayerKill val5 = default;
		uint num11 = default;
		for (int num5 = 0; num5 < array.Length; num5++)
		{
			RaycastHit val3 = array[num5];
			if ((Object)(object)val3.transform == (Object)null || (Object)(object)val3.transform == (Object)(object)((Component)player).transform || val3.transform.IsChildOf(((Component)player).transform))
			{
				continue;
			}
			ELimb limb = DamageTool.getLimb(val3.transform);
			Player player2 = DamageTool.getPlayer(val3.transform);
			if ((Object)(object)player2 != (Object)null && (Object)(object)player2 != (Object)(object)player && (Object)(object)player2.life != (Object)null && !player2.life.isDead)
			{
				float num6 = Mathf.Max(num4, M2390(P_2, val2, val3.point));
				if (num6 > num2)
				{
					return false;
				}
				float num7 = Mathf.Lerp(0.92f, 0.55f, Mathf.Clamp01(num6 / num2));
				float damage = ((ItemWeaponAsset)equippedGunAsset).playerDamageMultiplier.multiply(limb) * num7;
				DamagePlayerParameters val4 = new DamagePlayerParameters(player2);
				val4.cause = (EDeathCause)6;
				val4.limb = limb;
				val4.killer = Provider.client;
				val4.direction = val2;
				val4.damage = damage;
				val4.times = times;
				val4.respectArmor = true;
				val4.applyGlobalArmorMultiplier = true;
				val4.trackKill = true;
				val4.ragdollEffect = ragdollEffect;
				DamageTool.damagePlayer(val4, out val5);
				P_3 = val3.point;
				P_4 = (int)limb == 13;
				return true;
			}
			Zombie zombie = DamageTool.getZombie(val3.transform);
			if ((Object)(object)zombie != (Object)null && !zombie.isDead)
			{
				float num8 = Mathf.Max(num4, M2390(P_2, val2, val3.point));
				if (num8 > num2)
				{
					return false;
				}
				float num9 = Mathf.Lerp(0.92f, 0.55f, Mathf.Clamp01(num8 / num2));
				float num10 = ((ItemWeaponAsset)equippedGunAsset).zombieDamageMultiplier.multiply(limb) * num9;
				if (equippedGunAsset.instakillHeadshots && (int)limb == 13 && !zombie.isMega && !zombie.isBoss)
				{
					num10 = Mathf.Max(num10, 65000f);
				}
				DamageZombieParameters val6 = new DamageZombieParameters(zombie, val2, num10);
				val6.times = times;
				val6.limb = limb;
				val6.allowBackstab = true;
				val6.respectArmor = true;
				val6.applyGlobalArmorMultiplier = true;
				val6.zombieStunOverride = ((ItemWeaponAsset)equippedGunAsset).zombieStunOverride;
				val6.ragdollEffect = ragdollEffect;
				val6.RagdollForceMultiplier = ((ItemWeaponAsset)equippedGunAsset).ZombieRagdollForceMultiplier;
				val6.AlertPosition = ((Component)player).transform.position;
				val6.instigator = player;
				DamageTool.damageZombie(val6, out val5, out num11);
				P_3 = val3.point;
				P_4 = (int)limb == 13;
				return true;
			}
			Animal animal = DamageTool.getAnimal(val3.transform);
			if ((Object)(object)animal != (Object)null && !animal.isDead)
			{
				float num12 = Mathf.Max(num4, M2390(P_2, val2, val3.point));
				if (num12 > num2)
				{
					return false;
				}
				float num13 = Mathf.Lerp(0.92f, 0.55f, Mathf.Clamp01(num12 / num2));
				float num14 = ((ItemWeaponAsset)equippedGunAsset).animalDamageMultiplier.multiply(limb) * num13;
				DamageAnimalParameters val7 = new DamageAnimalParameters(animal, val2, num14);
				val7.times = times;
				val7.limb = limb;
				val7.applyGlobalArmorMultiplier = true;
				val7.ragdollEffect = ragdollEffect;
				val7.AlertPosition = ((Component)player).transform.position;
				val7.instigator = player;
				DamageTool.damageAnimal(val7, out val5, out num11);
				P_3 = val3.point;
				P_4 = (int)limb == 13;
				return true;
			}
			num4 += 0.65f;
			if (num4 > num2)
			{
				break;
			}
		}
		return false;
	}

	public void SpawnExplosiveBullet(Vector3 P_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (config.ExplosiveBullets && P_0 != Vector3.zero)
		{
			M2393(P_0);
		}
	}

	private void M2393(Vector3 P_0)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Asset val = Assets.find((EAssetType)2, (ushort)20);
			EffectAsset val2 = (EffectAsset)(object)((val is EffectAsset) ? val : null);
			if (val2 != null)
			{
				TriggerEffectParameters val3 = new TriggerEffectParameters(val2);
				val3.position = P_0;
				val3.relevantDistance = 180f;
				val3.wasInstigatedByPlayer = true;
				EffectManager.triggerEffect(val3);
			}
			ERagdollEffect ragdollEffect = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length) ? ((int)RagdollEffects[config.RagdollEffectIndex].fx) : 0);
			float num = Mathf.Clamp(config.ExplosionRadius, 1.5f, 25f);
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
			Vector3 val5;
			int num3;
			if ((Object)(object)localPlayer != (Object)null)
			{
				val5 = ((Component)localPlayer).transform.position - P_0;
				if (val5.sqrMagnitude <= num2 * num2)
				{
					num3 = 1;
					goto IL_011f;
				}
			}
			if ((Object)(object)val4 != (Object)null)
			{
				val5 = ((Component)val4).transform.position - P_0;
				num3 = ((val5.sqrMagnitude <= num2 * num2) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			goto IL_011f;
			IL_011f:
			bool flag = (byte)num3 != 0;
			ExplosionParameters val6 = new ExplosionParameters(P_0, num, (EDeathCause)17);
			val6.playerDamage = 0f;
			val6.zombieDamage = (config.OneHitKillPvE ? 65000f : (350f * Mathf.Max(1f, config.PvEDamageMultiplier)));
			val6.animalDamage = (config.OneHitKillPvE ? 65000f : (350f * Mathf.Max(1f, config.PvEDamageMultiplier)));
			val6.barricadeDamage = (config.DemolitionBullets ? 2500f : 120f);
			val6.structureDamage = (config.DemolitionBullets ? 2500f : 120f);
			float vehicleDamage;
			if (config.DemolitionBullets && (Object)(object)val4 == (Object)null)
			{
				vehicleDamage = 2500f;
			}
			else
			{
				vehicleDamage = (flag ? 0f : 180f);
			}
			val6.vehicleDamage = vehicleDamage;
			val6.resourceDamage = (config.DemolitionBullets ? 2500f : 250f);
			val6.objectDamage = (config.DemolitionBullets ? 2500f : 250f);
			val6.launchSpeed = 14f * Mathf.Max(1f, config.KnockbackMultiplier);
			val6.playImpactEffect = true;
			val6.ragdollEffect = ragdollEffect;
			ExplosionParameters val7 = val6;
			float f = F2273;
			F2273 = Time.realtimeSinceStartup + 0.12f;
			F2274 = Time.realtimeSinceStartup + 1.6f;
			try
			{
				List<EPlayerKill> list = default;
				DamageTool.explode(val7, out list);
			}
			finally
			{
				F2273 = f;
			}
		}
		catch
		{
		}
	}

	private void OnDamageZombie(ref DamageZombieParameters P_0, ref bool P_1)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (P_1 && !F2272 && WorldState.InSingleplayerWorld && config.IsActive && !((Object)(object)P_0.zombie == (Object)null) && IsLocalInstigator(P_0.instigator, Player.LocalPlayer))
		{
			if (config.OneHitKillPvE)
			{
				P_0.damage = 65000f;
				P_0.times = 1f;
			}
			else if (config.PvEDamageMultiplier > 1.01f)
			{
				P_0.damage *= config.PvEDamageMultiplier;
			}
			if (config.AlwaysStunZombies)
			{
				P_0.zombieStunOverride = (EZombieStunOverride)2;
			}
			if (config.KnockbackMultiplier > 1.01f)
			{
				ref Vector3 direction = ref P_0.direction;
				direction *= config.KnockbackMultiplier;
			}
			if (config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length)
			{
				P_0.ragdollEffect = RagdollEffects[config.RagdollEffectIndex].fx;
			}
			if (config.DamagePopups)
			{
				float num = Mathf.Min(99999f, P_0.damage * P_0.times);
				bool flag = (int)P_0.limb == 13;
				Color val = (flag ? UiTheme.F0344 : UiTheme.F0345);
				AddDamagePopup(((Component)P_0.zombie).transform.position + Vector3.up * (PlayerInfoEsp.GetZombieBoxHeight(P_0.zombie) + 0.18f), (flag ? "CRIT -" : "-") + Mathf.RoundToInt(num), val);
			}
		}
	}

	private void OnDamageAnimal(ref DamageAnimalParameters P_0, ref bool P_1)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (P_1 && !F2272 && WorldState.InSingleplayerWorld && config.IsActive && !((Object)(object)P_0.animal == (Object)null) && IsLocalInstigator(P_0.instigator, Player.LocalPlayer))
		{
			if (config.OneHitKillPvE)
			{
				P_0.damage = 65000f;
				P_0.times = 1f;
			}
			else if (config.PvEDamageMultiplier > 1.01f)
			{
				P_0.damage *= config.PvEDamageMultiplier;
			}
			if (config.KnockbackMultiplier > 1.01f)
			{
				ref Vector3 direction = ref P_0.direction;
				direction *= config.KnockbackMultiplier;
			}
			if (config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length)
			{
				P_0.ragdollEffect = RagdollEffects[config.RagdollEffectIndex].fx;
			}
			if (config.DamagePopups)
			{
				float num = Mathf.Min(99999f, P_0.damage * P_0.times);
				AddDamagePopup(((Component)P_0.animal).transform.position + Vector3.up * 1.4f, "-" + Mathf.RoundToInt(num), new Color(0.4f, 0.85f, 1f));
			}
		}
	}

	private void OnDamagePlayer(ref DamagePlayerParameters P_0, ref bool P_1)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		if (!P_1 || F2272 || !WorldState.InSingleplayerWorld || !config.IsActive)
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
			if ((obj == null || !(P_0.killer == localPlayer.channel.owner.playerID.steamID)) && !(Time.realtimeSinceStartup <= F2273))
			{
				return;
			}
		}
		if (config.KnockbackMultiplier > 1.01f)
		{
			ref Vector3 direction = ref P_0.direction;
			direction *= config.KnockbackMultiplier;
		}
		if (config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length)
		{
			P_0.ragdollEffect = RagdollEffects[config.RagdollEffectIndex].fx;
		}
		if (config.DamagePopups)
		{
			float num = Mathf.Min(99999f, P_0.damage * P_0.times);
			bool flag = (int)P_0.limb == 13;
			Color val = (flag ? UiTheme.F0344 : UiTheme.F0345);
			AddDamagePopup(((Component)P_0.player).transform.position + Vector3.up * 1.85f, (flag ? "CRIT -" : "-") + Mathf.RoundToInt(num), val);
		}
	}

	public void OnHit(Vector3 P_0, Vector3 P_1, bool P_2, bool P_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SpawnTracer(P_0, P_1, P_3, P_2);
		if (config.Hitmarkers & P_2)
		{
			F2238 = Time.realtimeSinceStartup;
			F2239 = P_3;
		}
	}

	private void AddDamagePopup(Vector3 P_0, string P_1, Color P_2)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (F2227.Count > 40)
		{
			F2227.RemoveAt(0);
		}
		Vector3 val = new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), UnityEngine.Random.Range(0f, 0.2f), UnityEngine.Random.Range(-0.25f, 0.25f));
		F2227.Add(new T0208
		{
			WorldPos = P_0 + val,
			Text = P_1,
			Color = P_2,
			SpawnTime = Time.realtimeSinceStartup
		});
	}

	private T0213 M2399(bool P_0)
	{
		return new T0213
		{
			Valid = true,
			Sp = P_0,
			IsActive = config.IsActive,
			NoRecoil = config.NoRecoil,
			NoSpread = config.NoSpread,
			SilentSpreadless = (config.SilentAim && config.SilentAimSpreadless),
			RapidFire = config.RapidFire,
			ForceFullAuto = config.ForceFullAuto,
			InstantReload = config.InstantReload,
			InstantAds = config.InstantAds,
			NoGunJam = config.NoGunJam,
			NoBulletDrop = config.NoBulletDrop,
			ExtendedRange = config.ExtendedRange,
			DemolitionBullets = config.DemolitionBullets,
			RecoilPctX100 = Mathf.RoundToInt(Mathf.Clamp(config.RecoilControlPercent, 0f, 100f) * 100f),
			FireRateX100 = Mathf.RoundToInt(config.FireRateMultiplier * 100f)
		};
	}

	private static Rk4SpringQ M2400(Rk4SpringQ P_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		P_0.currentRotation = Quaternion.identity;
		P_0.targetRotation = Quaternion.identity;
		F2359?.Invoke(ref P_0, Vector3.zero);
		return P_0;
	}

	private static Vector3 M2401(Rk4Spring3 P_0)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (F2356 == null)
		{
			return Vector3.zero;
		}
		return F2356(ref P_0);
	}

	private static Rk4Spring3 M2402(Rk4Spring3 P_0, bool P_1 = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		P_0.currentPosition = Vector3.zero;
		if (P_1)
		{
			P_0.targetPosition = Vector3.zero;
		}
		F2357?.Invoke(ref P_0, Vector3.zero);
		return P_0;
	}

	private static Rk4Spring2 M2403(Rk4Spring2 P_0, bool P_1 = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		P_0.currentPosition = Vector2.zero;
		if (P_1)
		{
			P_0.targetPosition = Vector2.zero;
		}
		F2358?.Invoke(ref P_0, Vector2.zero);
		return P_0;
	}

	private static void M2404(PlayerLook P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			F2344?.Invoke(P_0, 0f);
			F2345?.Invoke(P_0, 0f);
		}
	}

	private static void M2405(PlayerLook P_0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.targetExplosionLocalRotation = M2400(P_0.targetExplosionLocalRotation);
		}
	}

	private static void M2406(PlayerLook P_0, PlayerAnimator P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 != (Object)null)
		{
			F2349?.Invoke(P_0, Quaternion.identity);
			F2350?.Invoke(P_0, Quaternion.identity);
			M2405(P_0);
		}
		if ((Object)(object)P_1 != (Object)null)
		{
			F2351?.Invoke(P_1, Quaternion.identity);
			P_1.viewmodelTargetExplosionLocalRotation = M2400(P_1.viewmodelTargetExplosionLocalRotation);
		}
	}

	private static void M2407(PlayerAnimator P_0)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.viewmodelMovementOffset = M2403(P_0.viewmodelMovementOffset);
			P_0.viewmodelCameraMovementLocalRotation = M2403(P_0.viewmodelCameraMovementLocalRotation);
			P_0.rotationInputViewmodelRoll = M2402(P_0.rotationInputViewmodelRoll);
			P_0.viewmodelItemInertiaRotation = M2402(P_0.viewmodelItemInertiaRotation);
		}
	}

	private void M2408()
	{
		if (!F2257)
		{
			return;
		}
		F2257 = false;
		UseableGun f = F2258;
		F2258 = null;
		if ((Object)(object)f == (Object)null)
		{
			return;
		}
		try
		{
			F2361?.Invoke(f, F2259);
		}
		catch
		{
		}
	}

	private void M2409(Player P_0, bool P_1)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (!F2260)
		{
			return;
		}
		F2260 = false;
		if (P_1 || (Object)(object)((P_0 != null) ? P_0.animator : null) == (Object)null)
		{
			return;
		}
		try
		{
			Rk4Spring3 recoilViewmodelCameraRotation = P_0.animator.recoilViewmodelCameraRotation;
			ref Vector3 currentPosition = ref recoilViewmodelCameraRotation.currentPosition;
			currentPosition += F2261.currentPosition;
			ref Vector3 targetPosition = ref recoilViewmodelCameraRotation.targetPosition;
			targetPosition += F2261.targetPosition;
			if (F2356 != null && F2357 != null)
			{
				F2357(ref recoilViewmodelCameraRotation, F2356(ref recoilViewmodelCameraRotation) + F2262);
			}
			P_0.animator.recoilViewmodelCameraRotation = recoilViewmodelCameraRotation;
		}
		catch
		{
		}
	}

	private void M2410(PlayerEquipment P_0, UseableGun P_1, bool P_2)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null || F2298 == null)
		{
			return;
		}
		try
		{
			EFiremode val = (EFiremode)F2298.GetValue(P_1);
			if (config.ForceFullAuto)
			{
				if (!F2243)
				{
					F2244 = val;
					F2243 = true;
				}
				if ((int)val == 2 || (int)val == 0)
				{
					return;
				}
				F2298.SetValue(P_1, (object)(EFiremode)2);
				if (P_0.state != null && P_0.state.Length >= 12 && P_0.state[11] != 2)
				{
					P_0.state[11] = 2;
					if (P_2)
					{
						F2295?.Invoke(P_1, null);
					}
				}
			}
			else
			{
				if (!F2243)
				{
					return;
				}
				F2243 = false;
				ItemAsset asset = P_0.asset;
				ItemGunAsset val2 = (ItemGunAsset)(object)((asset is ItemGunAsset) ? asset : null);
				if (val2 != null && !val2.hasAuto)
				{
					EFiremode val3 = (EFiremode)(val2.hasSemi ? 1 : ((!val2.hasSafety) ? ((int)F2244) : 0));
					F2298.SetValue(P_1, val3);
					if (P_0.state != null && P_0.state.Length >= 12)
					{
						P_0.state[11] = (byte)val3;
					}
					if (P_2)
					{
						F2295?.Invoke(P_1, null);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void M2411(Player P_0, bool P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		PlayerEquipment equipment = P_0.equipment;
		object obj;
		if (!((Object)(object)equipment != (Object)null) || !equipment.HasValidUseable)
		{
			obj = null;
		}
		else
		{
			ItemAsset asset = equipment.asset;
			obj = ((asset is ItemGunAsset) ? asset : null);
		}
		ItemGunAsset val = (ItemGunAsset)obj;
		ushort num = (val != null) ? val.id : (ushort)0;
		if (F2245 != 0 && F2245 != num)
		{
			if (gunStateCache.TryGetValue(F2245, out var value))
			{
				RestoreGunStats(value);
			}
			F2245 = 0;
			F2254 = false;
		}
		if (val == null)
		{
			F2255 = 0;
			F2256 = null;
			F2254 = false;
			return;
		}
		Useable useable = equipment.useable;
		UseableGun val2 = (UseableGun)(object)((useable is UseableGun) ? useable : null);
		T0213 f = M2399(P_1);
		if (!F2254 || F2255 != num || F2256 != val2 || !f.M2450(in F2363))
		{
			ApplyGunStats(val, val2, P_1);
			F2363 = f;
			F2255 = num;
			F2256 = val2;
			F2254 = true;
		}
	}

	internal void FixedUpdateEarly()
	{
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		F2266++;
		F2263 = false;
		Player localPlayer = Player.LocalPlayer;
		M2409(localPlayer, false);
		if (!WorldState.InWorld || !config.IsActive || (Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead)
		{
			return;
		}
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		M2411(localPlayer, inSingleplayerWorld);
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null) || !localPlayer.equipment.HasValidUseable)
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		if (inSingleplayerWorld && (Object)(object)val != (Object)null)
		{
			M2410(localPlayer.equipment, val, true);
			if (config.RapidFire && F2304 != null && (bool)F2304.GetValue(val))
			{
				bool num = F2299 != null && (bool)F2299.GetValue(val);
				bool flag = F2302 != null && (bool)F2302.GetValue(val);
				if (!num && !flag && config.FireRateMultiplier >= 1.75f)
				{
					F2304.SetValue(val, false);
					F2307?.SetValue(val, 0);
					localPlayer.equipment.isBusy = false;
				}
			}
		}
		if (config.NoSway && (Object)(object)localPlayer.animator != (Object)null)
		{
			localPlayer.animator.scopeSway = Vector3.zero;
			if ((Object)(object)val != (Object)null)
			{
				try
				{
					F2361?.Invoke(val, 4u);
					F2362?.Invoke(val, 0f);
				}
				catch
				{
				}
			}
			if ((Object)(object)localPlayer.look != (Object)null && F2348 != null)
			{
				try
				{
					F2348(localPlayer.look, 0.02f);
				}
				catch
				{
				}
			}
		}
		float num2 = M2422(config);
		bool flag2 = num2 < 0.999f;
		bool flag3 = flag2 && num2 <= 0.001f;
		if (flag2 && (Object)(object)localPlayer.look != (Object)null && ((Object)(object)localPlayer.movement == (Object)null || (Object)(object)localPlayer.movement.getVehicle() == (Object)null))
		{
			F2264 = localPlayer.look.yaw;
			F2265 = localPlayer.look.pitch;
			F2263 = true;
		}
		if (flag3)
		{
			M2404(localPlayer.look);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				localPlayer.animator.recoilViewmodelCameraMask = Vector3.zero;
				localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
				localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
			}
		}
		else if (config.NoSpread && (Object)(object)localPlayer.animator != (Object)null)
		{
			F2261 = localPlayer.animator.recoilViewmodelCameraRotation;
			F2262 = M2401(F2261);
			F2260 = true;
			localPlayer.animator.recoilViewmodelCameraRotation = M2402(F2261);
		}
		if (config.NoFlinch | flag3)
		{
			M2406(localPlayer.look, localPlayer.animator);
		}
	}

	internal void FixedUpdateLate()
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		float num = M2422(config);
		bool flag = num < 0.999f;
		bool flag2 = ((WorldState.InWorld && config.IsActive) & flag) && num <= 0.001f;
		M2409(localPlayer, flag2);
		bool f = F2263;
		F2263 = false;
		if (!WorldState.InWorld || !config.IsActive || (Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		if ((f & flag) && F2267 != F2266 && (Object)(object)localPlayer.look != (Object)null && ((Object)(object)localPlayer.movement == (Object)null || (Object)(object)localPlayer.movement.getVehicle() == (Object)null))
		{
			float num2 = Mathf.DeltaAngle(F2264, localPlayer.look.yaw);
			float num3 = localPlayer.look.pitch - F2265;
			if ((Mathf.Abs(num2) > 0.0001f || Mathf.Abs(num3) > 0.0001f) && Mathf.Abs(num2) < 25f && Mathf.Abs(num3) < 25f)
			{
				float arg = Mathf.Repeat(F2264 + num2 * num, 360f);
				float arg2 = Mathf.Clamp(F2265 + num3 * num, 0f, 180f);
				F2342?.Invoke(localPlayer.look, arg);
				F2343?.Invoke(localPlayer.look, arg2);
				F2346?.Invoke(localPlayer.look);
				F2347?.Invoke(localPlayer.look);
				((Component)localPlayer).transform.localRotation = Quaternion.Euler(0f, localPlayer.look.yaw, 0f);
			}
		}
		if (flag2)
		{
			M2404(localPlayer.look);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				localPlayer.animator.recoilViewmodelCameraMask = Vector3.zero;
				localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
				localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
			}
		}
		if (config.NoFlinch | flag2)
		{
			M2406(localPlayer.look, localPlayer.animator);
		}
		if (!config.NoSway || !((Object)(object)localPlayer.animator != (Object)null))
		{
			return;
		}
		localPlayer.animator.scopeSway = Vector3.zero;
		localPlayer.animator.viewmodelSwayMultiplier = 0f;
		try
		{
			F2352?.Invoke(localPlayer.animator, 0f);
		}
		catch
		{
		}
	}

	internal void UpdateEarly()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		F2269 = false;
		if (!WorldState.InWorld || !config.IsActive)
		{
			M2408();
			M2426();
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			M2408();
			return;
		}
		M2411(localPlayer, WorldState.InSingleplayerWorld);
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null) || !localPlayer.equipment.HasValidUseable)
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		M2425(localPlayer.animator, localPlayer.look, val, true);
		float num = M2422(config);
		bool flag = num < 0.999f && num <= 0.001f;
		if (flag)
		{
			M2404(localPlayer.look);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
				localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
			}
		}
		if (config.NoFlinch | flag)
		{
			M2406(localPlayer.look, localPlayer.animator);
		}
	}

	internal void UpdateLate()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		M2408();
		if (!WorldState.InWorld || !config.IsActive)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		bool flag = config.NoSway && (Object)(object)localPlayer.animator != (Object)null;
		if (flag)
		{
			F2270 = localPlayer.animator.scopeSway;
			F2269 = F2270.sqrMagnitude > 1E-06f;
			M2424(localPlayer.animator, localPlayer.look, null, false);
		}
		float num = M2422(config);
		bool flag2 = num < 0.999f && num <= 0.001f;
		if (flag2)
		{
			M2404(localPlayer.look);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
				localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
			}
		}
		if (config.NoFlinch | flag2)
		{
			M2406(localPlayer.look, localPlayer.animator);
		}
		if (((flag || config.NoFlinch) | flag2) && (Object)(object)localPlayer.look != (Object)null && !localPlayer.look.IsLocallyUsingFreecam && (Object)(object)MainCamera.instance != (Object)null && (Object)(object)localPlayer.life != (Object)null && localPlayer.life.IsAlive && (Object)(object)localPlayer.stance != (Object)null && (int)localPlayer.stance.stance != 6 && (int)localPlayer.stance.stance != 7)
		{
			if ((int)localPlayer.look.perspective == 0)
			{
				((Component)MainCamera.instance).transform.localRotation = Quaternion.Euler(localPlayer.look.pitch - 90f, 0f, 0f);
			}
			else if (flag && (Object)(object)localPlayer.animator != (Object)null)
			{
				((Component)MainCamera.instance).transform.localRotation = Quaternion.Euler(localPlayer.look.pitch - 90f, localPlayer.animator.shoulder * -5f, 0f);
			}
			else if (F2269)
			{
				((Component)MainCamera.instance).transform.localRotation = Quaternion.Euler(localPlayer.look.pitch - 90f, ((Object)(object)localPlayer.animator != (Object)null) ? (localPlayer.animator.shoulder * -5f) : 0f, 0f);
			}
		}
	}

	internal void LateUpdateLate()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !config.IsActive)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		if (config.NoSway && (Object)(object)localPlayer.animator != (Object)null)
		{
			localPlayer.animator.scopeSway = Vector3.zero;
			localPlayer.animator.viewmodelSwayMultiplier = 0f;
			try
			{
				F2352?.Invoke(localPlayer.animator, 0f);
			}
			catch
			{
			}
			M2407(localPlayer.animator);
		}
		float num = M2422(config);
		bool flag = num < 0.999f && num <= 0.001f;
		if (flag)
		{
			M2404(localPlayer.look);
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
				localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
			}
		}
		if (config.NoFlinch | flag)
		{
			M2406(localPlayer.look, localPlayer.animator);
		}
	}

	public void UpdateWeaponSelection()
	{
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
		M2411(localPlayer, inSingleplayerWorld);
		PlayerEquipment equipment = localPlayer.equipment;
		object obj;
		if (!((Object)(object)equipment != (Object)null) || !equipment.HasValidUseable)
		{
			obj = null;
		}
		else
		{
			Useable useable = equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		if ((Object)(object)F2235 == (Object)null)
		{
			M2425(localPlayer.animator, localPlayer.look, val);
		}
		int num;
		if ((Object)(object)equipment != (Object)null && equipment.HasValidUseable)
		{
			ItemAsset asset = equipment.asset;
			ItemGunAsset val2 = (ItemGunAsset)(object)((asset is ItemGunAsset) ? asset : null);
			if (val2 != null)
			{
				num = ((Asset)val2).id;
				goto IL_0093;
			}
		}
		num = 0;
		goto IL_0093;
		IL_00fe:
		int num3;
		ushort num2 = (ushort)num3;
		if ((!inSingleplayerWorld || num2 == 0 || F2246 != num2) && F2246 != 0)
		{
			if (meleeStateCache.TryGetValue(F2246, out var value))
			{
				RestoreMeleeStats(value);
			}
			F2246 = 0;
		}
		if ((Object)(object)equipment == (Object)null || !equipment.HasValidUseable || equipment.asset == null)
		{
			F2275 = null;
			F2249 = null;
			F2277 = -1f;
			return;
		}
		if (inSingleplayerWorld && config.InstantEquip)
		{
			F2315?.SetValue(equipment, 0.0);
			F2316?.SetValue(equipment, 0u);
			F2317?.SetValue(equipment, -10f);
		}
		Useable useable2 = equipment.useable;
		UseableGun val3 = (UseableGun)(object)((useable2 is UseableGun) ? useable2 : null);
		bool flag = false;
		if ((Object)(object)val3 != (Object)null)
		{
			if ((Object)(object)val3 != (Object)(object)F2275)
			{
				F2275 = val3;
				F2276 = ((F2314 != null) ? ((float)F2314.GetValue(val3)) : (-1f));
				F2277 = -1f;
				F2243 = false;
			}
			if (inSingleplayerWorld)
			{
				M2410(equipment, val3, true);
			}
			bool flag2 = F2299 != null && (bool)F2299.GetValue(val3);
			bool flag3 = F2300 != null && (bool)F2300.GetValue(val3);
			bool flag4 = F2301 != null && (bool)F2301.GetValue(val3);
			bool flag5 = F2302 != null && (bool)F2302.GetValue(val3);
			flag = !flag2 && !flag3 && !flag4 && !flag5 && !equipment.isBusy;
			if (inSingleplayerWorld && config.InstantReload)
			{
				if (flag2 && F2310 != null)
				{
					if ((float)F2310.GetValue(val3) > 0.24f)
					{
						F2310.SetValue(val3, 0.22f);
						try
						{
							PlayerAnimator animator = localPlayer.animator;
							if (animator != null)
							{
								animator.setAnimationSpeed("Reload", 6.5f);
							}
						}
						catch
						{
						}
					}
					if (F2306 != null && (bool)F2306.GetValue(val3))
					{
						F2305?.SetValue(val3, false);
						F2306.SetValue(val3, false);
						object obj3 = F2308?.GetValue(val3);
						Attachments val4 = (Attachments)((obj3 is Attachments) ? obj3 : null);
						if (val4 != null && (Object)(object)val4.magazineModel != (Object)null)
						{
							((Component)val4.magazineModel).gameObject.SetActive(true);
						}
						object obj4 = F2309?.GetValue(val3);
						Attachments val5 = (Attachments)((obj4 is Attachments) ? obj4 : null);
						if (val5 != null && (Object)(object)val5.magazineModel != (Object)null)
						{
							((Component)val5.magazineModel).gameObject.SetActive(true);
						}
					}
				}
				if (flag3 && F2311 != null && (float)F2311.GetValue(val3) > 0.08f)
				{
					F2311.SetValue(val3, 0.06f);
					try
					{
						PlayerAnimator animator2 = localPlayer.animator;
						if (animator2 != null)
						{
							animator2.setAnimationSpeed("Hammer", 8f);
						}
					}
					catch
					{
					}
				}
			}
			if (inSingleplayerWorld && config.NoGunJam)
			{
				F2307?.SetValue(val3, 0);
				if (flag5 && F2312 != null && (float)F2312.GetValue(val3) > 0.03f)
				{
					F2312.SetValue(val3, 0.02f);
				}
			}
			if (equipment.isBusy && !flag2 && !flag3 && !flag4 && !flag5)
			{
				if (F2277 < 0f)
				{
					F2277 = Time.realtimeSinceStartup;
				}
				else if (Time.realtimeSinceStartup - F2277 > 0.3f)
				{
					equipment.isBusy = false;
					F2277 = -1f;
				}
			}
			else
			{
				F2277 = -1f;
			}
			if (F2314 != null)
			{
				float num4 = (float)F2314.GetValue(val3);
				if (F2276 >= 0f && num4 != F2276)
				{
					F2276 = num4;
					Camera instance = MainCamera.instance;
					CharmRenderer.OnPreCull(localPlayer, instance);
					if ((config.BulletTracers || config.BulletImpactMarkers) && Time.frameCount != F2278 && (Object)(object)instance != (Object)null)
					{
						ItemAsset asset2 = equipment.asset;
						ItemGunAsset val6 = (ItemGunAsset)(object)((asset2 is ItemGunAsset) ? asset2 : null);
						float num5 = ((val6 != null) ? Mathf.Max(60f, ((ItemWeaponAsset)val6).range) : 250f);
						Vector3 val7 = M2418(localPlayer, instance);
						RaycastHit val9 = default;
						Vector3 val8 = (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, out val9, num5, RayMasks.BLOCK_COLLISION) ? val9.point : (((Component)instance).transform.position + ((Component)instance).transform.forward * Mathf.Min(num5, 220f)));
						if (config.BulletTracers)
						{
							SpawnTracer(val7, val8, false, false);
						}
						else if (config.BulletImpactMarkers)
						{
							TacticalSensors.AddBulletImpact(val8, Vector3.Distance(val7, val8), false);
						}
					}
				}
				else
				{
					F2276 = num4;
				}
			}
		}
		else
		{
			F2275 = null;
			F2277 = -1f;
		}
		if (Time.realtimeSinceStartup < F2237)
		{
			return;
		}
		F2237 = Time.realtimeSinceStartup + 0.08f;
		if (inSingleplayerWorld && config.InfiniteDurability && equipment.quality < 100)
		{
			equipment.quality = 100;
			equipment.sendUpdateQuality();
		}
		ItemAsset asset3 = equipment.asset;
		ItemGunAsset val10 = (ItemGunAsset)(object)((asset3 is ItemGunAsset) ? asset3 : null);
		if (val10 != null)
		{
			F2249 = null;
			if (inSingleplayerWorld && config.RapidFire && equipment.state != null && equipment.state.Length >= 8)
			{
				int num6 = (equipment.state[0] << 24) ^ (equipment.state[2] << 16) ^ (equipment.state[4] << 8) ^ equipment.state[6];
				if (num6 != F2271)
				{
					F2271 = num6;
					F2254 = false;
					M2411(localPlayer, inSingleplayerWorld);
				}
			}
			if (!inSingleplayerWorld || equipment.state == null || equipment.state.Length < 18)
			{
				return;
			}
			bool flag6 = false;
			bool flag7 = false;
			if (config.InfiniteAmmo)
			{
				ushort num7 = BitConverter.ToUInt16(equipment.state, 8);
				if (num7 == 0)
				{
					ushort defaultMagazineLegacyId = val10.GetDefaultMagazineLegacyId();
					if (defaultMagazineLegacyId != 0)
					{
						byte[] bytes = BitConverter.GetBytes(defaultMagazineLegacyId);
						equipment.state[8] = bytes[0];
						equipment.state[9] = bytes[1];
						equipment.state[17] = 100;
						num7 = defaultMagazineLegacyId;
						flag6 = true;
					}
				}
				byte b = (byte)((val10.ammoMax > 0) ? val10.ammoMax : 30);
				if (num7 != 0)
				{
					Asset val11 = Assets.find((EAssetType)1, num7);
					ItemMagazineAsset val12 = (ItemMagazineAsset)(object)((val11 is ItemMagazineAsset) ? val11 : null);
					if (val12 != null && ((ItemAsset)val12).amount > 0)
					{
						b = ((ItemAsset)val12).amount;
					}
				}
				if (equipment.state[10] < b)
				{
					equipment.state[10] = b;
					flag7 = true;
				}
				if ((Object)(object)val3 != (Object)null && F2313 != null && (byte)F2313.GetValue(val3) < b)
				{
					F2313.SetValue(val3, b);
					flag7 = true;
				}
			}
			else if (((config.AutoReload && (Object)(object)val3 != (Object)null) & flag) && equipment.state[10] == 0 && (F2313 == null || (byte)F2313.GetValue(val3) == 0) && Time.realtimeSinceStartup >= F2247 && M2428(localPlayer, equipment, val3, val10))
			{
				F2247 = Time.realtimeSinceStartup + (config.InstantReload ? 0.12f : 0.45f);
			}
			if (config.ForceFullAuto && equipment.state[11] != 2)
			{
				equipment.state[11] = 2;
				flag7 = true;
			}
			if (config.InfiniteDurability)
			{
				for (int i = 13; i <= 17; i++)
				{
					if (equipment.state[i] < 100)
					{
						equipment.state[i] = 100;
						flag6 = true;
					}
				}
			}
			if (flag6)
			{
				equipment.sendUpdateState();
			}
			else if (flag7 && (Object)(object)val3 != (Object)null && F2295 != null)
			{
				try
				{
					F2295.Invoke(val3, null);
					return;
				}
				catch
				{
					return;
				}
			}
			return;
		}
		ItemAsset asset4 = equipment.asset;
		ItemMeleeAsset val13 = (ItemMeleeAsset)(object)((asset4 is ItemMeleeAsset) ? asset4 : null);
		if (val13 != null)
		{
			Useable useable3 = equipment.useable;
			UseableMelee val14 = (UseableMelee)(object)((useable3 is UseableMelee) ? useable3 : null);
			if (inSingleplayerWorld)
			{
				ApplyMeleeStats(val13, val14);
				if (config.MeleeAura && (Object)(object)val14 != (Object)null)
				{
					M2435(localPlayer, val13);
				}
			}
			else
			{
				M2433(val14);
			}
		}
		else
		{
			F2249 = null;
		}
		return;
		IL_0093:
		ushort num8 = (ushort)num;
		if (F2245 != 0 && F2245 != num8)
		{
			if (gunStateCache.TryGetValue(F2245, out var value2))
			{
				RestoreGunStats(value2);
			}
			F2245 = 0;
			F2254 = false;
		}
		if ((Object)(object)equipment != (Object)null && equipment.HasValidUseable)
		{
			ItemAsset asset5 = equipment.asset;
			ItemMeleeAsset val15 = (ItemMeleeAsset)(object)((asset5 is ItemMeleeAsset) ? asset5 : null);
			if (val15 != null)
			{
				num3 = ((Asset)val15).id;
				goto IL_00fe;
			}
		}
		num3 = 0;
		goto IL_00fe;
	}

	private static Vector3 M2418(Player P_0, Camera P_1)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (P_0 == null)
		{
			obj = null;
		}
		else
		{
			PlayerEquipment equipment = P_0.equipment;
			obj = ((equipment != null) ? equipment.firstModel : null);
		}
		if ((Object)obj != (Object)null && (Object)(object)P_0.look != (Object)null && (int)P_0.look.perspective == 0)
		{
			Transform val = P_0.equipment.firstModel.Find("Barrel");
			if ((Object)(object)val != (Object)null)
			{
				return val.position;
			}
		}
		return ((Component)P_1).transform.position + ((Component)P_1).transform.right * 0.14f - ((Component)P_1).transform.up * 0.1f + ((Component)P_1).transform.forward * 0.35f;
	}

	internal static float M2419(bool P_0, bool P_1, float P_2)
	{
		if (!P_0 || !P_1)
		{
			return 1f;
		}
		float num = Mathf.Clamp(P_2, 0f, 100f);
		return 1f - num * 0.01f;
	}

	internal static byte M2420(byte P_0, int P_1, float P_2)
	{
		float num = Mathf.Max(1f, P_2);
		int num2 = Mathf.Max(0, P_0 - P_1) + 1;
		return (byte)Mathf.Clamp(Mathf.Max(1, Mathf.RoundToInt((float)num2 / num)) - 1 + P_1, 0, 255);
	}

	private static int M2421(UseableGun P_0)
	{
		if ((Object)(object)P_0 == (Object)null || F2309 == null)
		{
			return 0;
		}
		try
		{
			object value = F2309.GetValue(P_0);
			Attachments val = (Attachments)((value is Attachments) ? value : null);
			if (val == null)
			{
				return 0;
			}
			int num = 0;
			if (val.sightAsset != null)
			{
				num += ((ItemCaliberAsset)val.sightAsset).FirerateOffset;
			}
			if (val.tacticalAsset != null)
			{
				num += ((ItemCaliberAsset)val.tacticalAsset).FirerateOffset;
			}
			if (val.gripAsset != null)
			{
				num += ((ItemCaliberAsset)val.gripAsset).FirerateOffset;
			}
			if (val.barrelAsset != null)
			{
				num += ((ItemCaliberAsset)val.barrelAsset).FirerateOffset;
			}
			if (val.magazineAsset != null)
			{
				num += ((ItemCaliberAsset)val.magazineAsset).FirerateOffset;
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	internal static float M2422(CheatConfig P_0)
	{
		if (P_0 == null)
		{
			return 1f;
		}
		return M2419(P_0.IsActive, P_0.NoRecoil, P_0.RecoilControlPercent);
	}

	public void UpdateFallback()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		long num = PerformanceStats.Timestamp();
		try
		{
			if (!WorldState.InWorld || !config.IsActive)
			{
				RemoveTracerBuffer();
				return;
			}
			if ((Object)(object)F2236 == (Object)null)
			{
				Player localPlayer = Player.LocalPlayer;
				if ((Object)(object)localPlayer != (Object)null)
				{
					float num2 = M2422(config);
					bool flag = num2 < 0.999f;
					bool flag2 = flag && num2 <= 0.001f;
					if (config.NoSway && (Object)(object)localPlayer.animator != (Object)null)
					{
						localPlayer.animator.scopeSway = Vector3.zero;
						M2407(localPlayer.animator);
					}
					if (flag)
					{
						if (flag2)
						{
							M2404(localPlayer.look);
							if ((Object)(object)localPlayer.animator != (Object)null)
							{
								localPlayer.animator.recoilViewmodelCameraMask = Vector3.zero;
								localPlayer.animator.recoilViewmodelCameraOffset = M2402(localPlayer.animator.recoilViewmodelCameraOffset);
								localPlayer.animator.recoilViewmodelCameraRotation = M2402(localPlayer.animator.recoilViewmodelCameraRotation);
							}
						}
						else if ((Object)(object)localPlayer.animator != (Object)null)
						{
							localPlayer.animator.recoilViewmodelCameraMask = Vector3.one;
						}
					}
					if (config.NoFlinch | flag2)
					{
						M2406(localPlayer.look, localPlayer.animator);
					}
				}
			}
			M2439();
		}
		finally
		{
			PerformanceStats.AddWeaponTime(num);
		}
	}

	private void M2424(PlayerAnimator P_0, PlayerLook P_1, UseableGun P_2, bool P_3)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		if (!F2241)
		{
			F2240 = P_0.viewmodelSwayMultiplier;
			F2241 = true;
		}
		P_0.scopeSway = Vector3.zero;
		P_0.viewmodelSwayMultiplier = 0f;
		try
		{
			F2352?.Invoke(P_0, 0f);
			if ((Object)(object)P_1 != (Object)null)
			{
				F2353?.Invoke(P_0, P_1.pitch);
				F2354?.Invoke(P_0, P_1.yaw);
			}
			F2355?.Invoke(P_0, arg2: false);
		}
		catch
		{
		}
		M2407(P_0);
		if (!((Object)(object)P_2 != (Object)null))
		{
			return;
		}
		try
		{
			if (P_3 && !F2257 && F2360 != null)
			{
				F2259 = F2360(P_2);
				F2258 = P_2;
				F2257 = true;
			}
			F2361?.Invoke(P_2, 4u);
			F2362?.Invoke(P_2, 0f);
		}
		catch
		{
		}
	}

	private void M2425(PlayerAnimator P_0, PlayerLook P_1 = null, UseableGun P_2 = null, bool P_3 = false)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		if (config.NoSway)
		{
			M2424(P_0, P_1, P_2, P_3);
		}
		else if (F2241)
		{
			P_0.viewmodelSwayMultiplier = F2240;
			try
			{
				F2352?.Invoke(P_0, F2240);
			}
			catch
			{
			}
			F2241 = false;
		}
		float num = M2422(config);
		if (num < 0.999f)
		{
			F2242 = true;
			P_0.recoilViewmodelCameraMask = ((num <= 0.001f) ? Vector3.zero : Vector3.one);
		}
		else if (F2242)
		{
			P_0.recoilViewmodelCameraMask = Vector3.one;
			F2242 = false;
		}
	}

	private void M2426()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		PlayerAnimator val = ((localPlayer != null) ? localPlayer.animator : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		if (F2241)
		{
			val.viewmodelSwayMultiplier = F2240;
			try
			{
				F2352?.Invoke(val, F2240);
			}
			catch
			{
			}
			F2241 = false;
		}
		if (F2242)
		{
			val.recoilViewmodelCameraMask = Vector3.one;
			F2242 = false;
		}
	}

	private T0212 M2427(ItemGunAsset P_0)
	{
		if (gunStateCache.TryGetValue(((Asset)P_0).id, out var value))
		{
			return value;
		}
		value = new T0212
		{
			F2373 = P_0,
			F2374 = P_0.firerate,
			F2375 = P_0.hasAuto,
			F2376 = P_0.hasSemi,
			F2377 = P_0.canEverJam,
			F2378 = P_0.recoilMin_x,
			F2379 = P_0.recoilMin_y,
			F2380 = P_0.recoilMax_x,
			F2381 = P_0.recoilMax_y,
			F2382 = P_0.aimingRecoilMultiplier,
			F2383 = P_0.recoilSprint,
			F2384 = P_0.recoilCrouch,
			F2385 = P_0.recoilProne,
			F2386 = P_0.recoilMidair,
			F2387 = P_0.recoilSwimming,
			F2388 = P_0.shakeMin_x,
			F2389 = P_0.shakeMin_y,
			F2390 = P_0.shakeMin_z,
			F2391 = P_0.shakeMax_x,
			F2392 = P_0.shakeMax_y,
			F2393 = P_0.shakeMax_z,
			F2394 = P_0.baseSpreadAngleRadians,
			F2395 = P_0.spreadAim,
			F2396 = P_0.spreadSprint,
			F2397 = P_0.spreadCrouch,
			F2398 = P_0.spreadProne,
			F2399 = P_0.spreadMidair,
			F2400 = P_0.spreadSwimming,
			F2401 = P_0.reloadTime,
			F2402 = P_0.hammerTime,
			F2403 = P_0.aimInDuration,
			F2404 = P_0.aimingMovementSpeedMultiplier,
			F2405 = P_0.RechamberAfterShotDelay,
			F2406 = P_0.canAimDuringSprint,
			F2407 = P_0.ShouldForceStopAimingAfterShooting,
			F2408 = P_0.bulletGravityMultiplier,
			F2412 = P_0.ballisticSteps,
			F2409 = P_0.ballisticTravel,
			F2410 = P_0.damageFalloffMultiplier,
			F2411 = ((ItemWeaponAsset)P_0).range,
			F2413 = ((ItemWeaponAsset)P_0).barricadeDamage,
			F2414 = ((ItemWeaponAsset)P_0).structureDamage,
			F2415 = ((ItemWeaponAsset)P_0).vehicleDamage,
			F2416 = ((ItemWeaponAsset)P_0).resourceDamage,
			F2417 = ((ItemWeaponAsset)P_0).objectDamage
		};
		gunStateCache[((Asset)P_0).id] = value;
		return value;
	}

	private bool M2428(Player P_0, PlayerEquipment P_1, UseableGun P_2, ItemGunAsset P_3)
	{
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		object obj;
		if (P_0 == null)
		{
			obj = null;
		}
		else
		{
			PlayerInventory inventory = P_0.inventory;
			obj = ((inventory != null) ? inventory.items : null);
		}
		if (obj == null || P_3 == null || ((P_1 != null) ? P_1.state : null) == null || P_1.state.Length < 18)
		{
			return false;
		}
		byte b = 0;
		byte b2 = 0;
		ItemJar val = null;
		string text = null;
		ushort defaultMagazineLegacyId = P_3.GetDefaultMagazineLegacyId();
		for (byte b3 = 0; b3 < 7; b3++)
		{
			Items val2 = P_0.inventory.items[b3];
			if (val2 != null)
			{
				int itemCount = val2.getItemCount();
				for (int i = 0; i < itemCount; i++)
				{
					ItemJar item = val2.getItem((byte)i);
					if (((item != null) ? item.item : null) != null && item.item.amount != 0)
					{
						Asset val3 = Assets.find((EAssetType)1, item.item.id);
						ItemMagazineAsset val4 = (ItemMagazineAsset)(object)((val3 is ItemMagazineAsset) ? val3 : null);
						if (val4 != null && ((ItemAsset)val4).amount != 0 && ((P_3.magazineCalibers != null && P_3.magazineCalibers.Length != 0 && ((ItemCaliberAsset)val4).CalibersContainAnyOfIds(P_3.magazineCalibers)) || (defaultMagazineLegacyId != 0 && ((Asset)val4).id == defaultMagazineLegacyId)) && (val == null || item.item.amount > val.item.amount))
						{
							b = b3;
							b2 = (byte)i;
							val = item;
							text = ((ItemAsset)val4).itemName;
						}
					}
				}
			}
		}
		if (val == null)
		{
			return false;
		}
		ushort num = BitConverter.ToUInt16(P_1.state, 8);
		byte b4 = P_1.state[17];
		byte[] bytes = BitConverter.GetBytes(val.item.id);
		P_1.state[8] = bytes[0];
		P_1.state[9] = bytes[1];
		P_1.state[10] = val.item.amount;
		P_1.state[17] = val.item.quality;
		P_0.inventory.removeItem(b, b2);
		if (num != 0 && !P_3.shouldDeleteEmptyMagazines)
		{
			P_0.inventory.forceAddItem(new Item(num, (byte)0, b4), true);
		}
		F2313?.SetValue(P_2, P_1.state[10]);
		F2303?.SetValue(P_2, false);
		F2304?.SetValue(P_2, false);
		F2307?.SetValue(P_2, 0);
		P_1.sendUpdateState();
		P_1.updateState();
		try
		{
			F2295?.Invoke(P_2, null);
		}
		catch
		{
		}
		F2289 = "Auto-reloaded " + (string.IsNullOrEmpty(text) ? val.item.id.ToString() : text);
		return true;
	}

	private void ApplyGunStats(ItemGunAsset P_0, UseableGun P_1, bool P_2)
	{
		bool flag = P_2 && config.RapidFire;
		bool flag2 = P_2 && config.ForceFullAuto;
		bool flag3 = P_2 && config.InstantReload;
		bool flag4 = P_2 && config.InstantAds;
		bool flag5 = P_2 && config.NoGunJam;
		bool flag6 = P_2 && config.NoBulletDrop;
		bool flag7 = P_2 && config.ExtendedRange;
		bool flag8 = P_2 && config.DemolitionBullets;
		float num = M2422(config);
		bool flag9 = num < 0.999f;
		if (!((flag9 || config.NoSpread || (config.SilentAim && config.SilentAimSpreadless)) | flag | flag2 | flag3 | flag4 | flag5 | flag6 | flag7 | flag8))
		{
			if (gunStateCache.TryGetValue(((Asset)P_0).id, out var value))
			{
				RestoreGunStats(value, P_1);
				gunStateCache.Remove(((Asset)P_0).id);
			}
			if (F2245 == ((Asset)P_0).id)
			{
				F2245 = 0;
			}
			return;
		}
		T0212 t = M2427(P_0);
		F2245 = ((Asset)P_0).id;
		if (flag9)
		{
			P_0.recoilMin_x = t.F2378 * num;
			P_0.recoilMin_y = t.F2379 * num;
			P_0.recoilMax_x = t.F2380 * num;
			P_0.recoilMax_y = t.F2381 * num;
			if (num <= 0.001f)
			{
				P_0.aimingRecoilMultiplier = 0f;
				P_0.recoilSprint = 0f;
				P_0.recoilCrouch = 0f;
				P_0.recoilProne = 0f;
				P_0.recoilMidair = 0f;
				P_0.recoilSwimming = 0f;
			}
			else
			{
				P_0.aimingRecoilMultiplier = t.F2382;
				P_0.recoilSprint = t.F2383;
				P_0.recoilCrouch = t.F2384;
				P_0.recoilProne = t.F2385;
				P_0.recoilMidair = t.F2386;
				P_0.recoilSwimming = t.F2387;
			}
			P_0.shakeMin_x = t.F2388 * num;
			P_0.shakeMin_y = t.F2389 * num;
			P_0.shakeMin_z = t.F2390 * num;
			P_0.shakeMax_x = t.F2391 * num;
			P_0.shakeMax_y = t.F2392 * num;
			P_0.shakeMax_z = t.F2393 * num;
		}
		else
		{
			P_0.recoilMin_x = t.F2378;
			P_0.recoilMin_y = t.F2379;
			P_0.recoilMax_x = t.F2380;
			P_0.recoilMax_y = t.F2381;
			P_0.aimingRecoilMultiplier = t.F2382;
			P_0.recoilSprint = t.F2383;
			P_0.recoilCrouch = t.F2384;
			P_0.recoilProne = t.F2385;
			P_0.recoilMidair = t.F2386;
			P_0.recoilSwimming = t.F2387;
			P_0.shakeMin_x = t.F2388;
			P_0.shakeMin_y = t.F2389;
			P_0.shakeMin_z = t.F2390;
			P_0.shakeMax_x = t.F2391;
			P_0.shakeMax_y = t.F2392;
			P_0.shakeMax_z = t.F2393;
		}
		if (config.NoSpread || (config.SilentAim && config.SilentAimSpreadless))
		{
			F2216?.SetValue(P_0, 0f);
			P_0.spreadAim = 0f;
			P_0.spreadSprint = 0f;
			P_0.spreadCrouch = 0f;
			P_0.spreadProne = 0f;
			P_0.spreadMidair = 0f;
			P_0.spreadSwimming = 0f;
		}
		else
		{
			F2216?.SetValue(P_0, t.F2394);
			P_0.spreadAim = t.F2395;
			P_0.spreadSprint = t.F2396;
			P_0.spreadCrouch = t.F2397;
			P_0.spreadProne = t.F2398;
			P_0.spreadMidair = t.F2399;
			P_0.spreadSwimming = t.F2400;
		}
		if (flag)
		{
			int num2 = M2421(P_1);
			P_0.firerate = M2420(t.F2374, num2, config.FireRateMultiplier);
			P_0.RechamberAfterShotDelay = t.F2405 / Mathf.Clamp(config.FireRateMultiplier, 1f, 6f);
		}
		else
		{
			P_0.firerate = t.F2374;
			P_0.RechamberAfterShotDelay = t.F2405;
		}
		P_0.hasAuto = flag2 || t.F2375;
		P_0.hasSemi = t.F2376;
		M2381(P_0, !flag5 && t.F2377);
		if (flag3)
		{
			P_0.reloadTime = Mathf.Clamp(t.F2401 * 0.18f, 0.22f, 0.34f);
			P_0.hammerTime = 0.06f;
		}
		else
		{
			P_0.reloadTime = t.F2401;
			P_0.hammerTime = t.F2402;
		}
		if (flag4)
		{
			F2217?.SetValue(P_0, 0.02f);
			P_0.aimingMovementSpeedMultiplier = 1f;
			F2218?.SetValue(P_0, true);
			F2219?.SetValue(P_0, false);
		}
		else
		{
			F2217?.SetValue(P_0, t.F2403);
			P_0.aimingMovementSpeedMultiplier = t.F2404;
			F2218?.SetValue(P_0, t.F2406);
			F2219?.SetValue(P_0, t.F2407);
		}
		if ((Object)(object)P_1 != (Object)null)
		{
			try
			{
				F2296?.Invoke(P_1, null);
				F2297?.Invoke(P_1, null);
			}
			catch
			{
			}
		}
		float num3 = (((ItemWeaponAsset)P_0).range = (flag7 ? Mathf.Max(t.F2411, 850f) : t.F2411));
		if (flag6)
		{
			F2220?.SetValue(P_0, 0f);
			P_0.ballisticSteps = 1;
			P_0.ballisticTravel = num3;
			P_0.damageFalloffMultiplier = 1f;
		}
		else
		{
			F2220?.SetValue(P_0, t.F2408);
			if (flag7)
			{
				float num4 = Mathf.Max(t.F2409, 5f);
				int num5 = Mathf.Clamp(Mathf.CeilToInt(num3 / num4), Mathf.Max((int)t.F2412, 1), 255);
				P_0.ballisticSteps = (byte)num5;
				P_0.ballisticTravel = Mathf.Max(num4, num3 / (float)num5);
				P_0.damageFalloffMultiplier = 1f;
			}
			else
			{
				P_0.ballisticSteps = t.F2412;
				P_0.ballisticTravel = t.F2409;
				P_0.damageFalloffMultiplier = t.F2410;
			}
		}
		if (flag8)
		{
			((ItemWeaponAsset)P_0).barricadeDamage = Mathf.Max(t.F2413 * 15f, 1500f);
			((ItemWeaponAsset)P_0).structureDamage = Mathf.Max(t.F2414 * 15f, 1500f);
			((ItemWeaponAsset)P_0).vehicleDamage = Mathf.Max(t.F2415 * 10f, 1000f);
			((ItemWeaponAsset)P_0).resourceDamage = Mathf.Max(t.F2416 * 20f, 2000f);
			((ItemWeaponAsset)P_0).objectDamage = Mathf.Max(t.F2417 * 20f, 2000f);
		}
		else
		{
			((ItemWeaponAsset)P_0).barricadeDamage = t.F2413;
			((ItemWeaponAsset)P_0).structureDamage = t.F2414;
			((ItemWeaponAsset)P_0).vehicleDamage = t.F2415;
			((ItemWeaponAsset)P_0).resourceDamage = t.F2416;
			((ItemWeaponAsset)P_0).objectDamage = t.F2417;
		}
	}

	private static void RestoreGunStats(T0212 P_0, UseableGun P_1 = null)
	{
		ItemGunAsset val = P_0?.F2373;
		if (val == null)
		{
			return;
		}
		val.firerate = P_0.F2374;
		val.hasAuto = P_0.F2375;
		val.hasSemi = P_0.F2376;
		M2381(val, P_0.F2377);
		val.recoilMin_x = P_0.F2378;
		val.recoilMin_y = P_0.F2379;
		val.recoilMax_x = P_0.F2380;
		val.recoilMax_y = P_0.F2381;
		val.aimingRecoilMultiplier = P_0.F2382;
		val.recoilSprint = P_0.F2383;
		val.recoilCrouch = P_0.F2384;
		val.recoilProne = P_0.F2385;
		val.recoilMidair = P_0.F2386;
		val.recoilSwimming = P_0.F2387;
		val.shakeMin_x = P_0.F2388;
		val.shakeMin_y = P_0.F2389;
		val.shakeMin_z = P_0.F2390;
		val.shakeMax_x = P_0.F2391;
		val.shakeMax_y = P_0.F2392;
		val.shakeMax_z = P_0.F2393;
		F2216?.SetValue(val, P_0.F2394);
		val.spreadAim = P_0.F2395;
		val.spreadSprint = P_0.F2396;
		val.spreadCrouch = P_0.F2397;
		val.spreadProne = P_0.F2398;
		val.spreadMidair = P_0.F2399;
		val.spreadSwimming = P_0.F2400;
		val.reloadTime = P_0.F2401;
		val.hammerTime = P_0.F2402;
		val.RechamberAfterShotDelay = P_0.F2405;
		F2217?.SetValue(val, P_0.F2403);
		val.aimingMovementSpeedMultiplier = P_0.F2404;
		F2218?.SetValue(val, P_0.F2406);
		F2219?.SetValue(val, P_0.F2407);
		F2220?.SetValue(val, P_0.F2408);
		val.ballisticSteps = P_0.F2412;
		val.ballisticTravel = P_0.F2409;
		val.damageFalloffMultiplier = P_0.F2410;
		((ItemWeaponAsset)val).range = P_0.F2411;
		((ItemWeaponAsset)val).barricadeDamage = P_0.F2413;
		((ItemWeaponAsset)val).structureDamage = P_0.F2414;
		((ItemWeaponAsset)val).vehicleDamage = P_0.F2415;
		((ItemWeaponAsset)val).resourceDamage = P_0.F2416;
		((ItemWeaponAsset)val).objectDamage = P_0.F2417;
		if (!((Object)(object)P_1 != (Object)null))
		{
			return;
		}
		try
		{
			F2296?.Invoke(P_1, null);
			F2297?.Invoke(P_1, null);
		}
		catch
		{
		}
	}

	private T0211 M2431(ItemMeleeAsset P_0)
	{
		if (meleeStateCache.TryGetValue(((Asset)P_0).id, out var value))
		{
			return value;
		}
		value = new T0211
		{
			F2364 = P_0,
			F2365 = ((ItemWeaponAsset)P_0).range,
			F2366 = ((F2223 != null) ? ((byte)F2223.GetValue(P_0)) : P_0.stamina),
			F2367 = ((F2224 != null) ? ((bool)F2224.GetValue(P_0)) : P_0.isRepeated),
			F2368 = ((ItemWeaponAsset)P_0).barricadeDamage,
			F2369 = ((ItemWeaponAsset)P_0).structureDamage,
			F2370 = ((ItemWeaponAsset)P_0).vehicleDamage,
			F2371 = ((ItemWeaponAsset)P_0).resourceDamage,
			F2372 = ((ItemWeaponAsset)P_0).objectDamage
		};
		meleeStateCache[((Asset)P_0).id] = value;
		return value;
	}

	private void ApplyMeleeStats(ItemMeleeAsset P_0, UseableMelee P_1)
	{
		if (!config.MeleeReach && !config.FastMelee && !config.DemolitionBullets)
		{
			if (meleeStateCache.TryGetValue(((Asset)P_0).id, out var value))
			{
				RestoreMeleeStats(value);
				meleeStateCache.Remove(((Asset)P_0).id);
			}
			if (F2246 == ((Asset)P_0).id)
			{
				F2246 = 0;
			}
			M2433(P_1);
			return;
		}
		T0211 t = M2431(P_0);
		F2246 = ((Asset)P_0).id;
		((ItemWeaponAsset)P_0).range = (config.MeleeReach ? Mathf.Max(t.F2365, Mathf.Clamp(config.MeleeReachMeters, 2.5f, 16f)) : t.F2365);
		if (config.FastMelee)
		{
			F2223?.SetValue(P_0, (byte)0);
			F2224?.SetValue(P_0, true);
			if ((Object)(object)P_1 != (Object)null)
			{
				if ((Object)(object)F2249 != (Object)(object)P_1)
				{
					F2249 = P_1;
					F2250 = ((F2318 != null) ? ((float)F2318.GetValue(P_1)) : 0.5f);
					F2251 = ((F2319 != null) ? ((float)F2319.GetValue(P_1)) : 0.75f);
					F2252 = ((F2320 != null) ? ((uint)F2320.GetValue(P_1)) : 10u);
					F2253 = ((F2321 != null) ? ((uint)F2321.GetValue(P_1)) : 15u);
				}
				F2318?.SetValue(P_1, Mathf.Max(0.1f, F2250 * 0.42f));
				F2319?.SetValue(P_1, Mathf.Max(0.14f, F2251 * 0.42f));
				F2320?.SetValue(P_1, (uint)Mathf.Max(2, Mathf.RoundToInt((float)F2252 * 0.42f)));
				F2321?.SetValue(P_1, (uint)Mathf.Max(3, Mathf.RoundToInt((float)F2253 * 0.42f)));
			}
		}
		else
		{
			F2223?.SetValue(P_0, t.F2366);
			F2224?.SetValue(P_0, t.F2367);
			M2433(P_1);
		}
		if (config.DemolitionBullets)
		{
			((ItemWeaponAsset)P_0).barricadeDamage = Mathf.Max(t.F2368 * 15f, 1500f);
			((ItemWeaponAsset)P_0).structureDamage = Mathf.Max(t.F2369 * 15f, 1500f);
			((ItemWeaponAsset)P_0).vehicleDamage = Mathf.Max(t.F2370 * 10f, 1000f);
			((ItemWeaponAsset)P_0).resourceDamage = Mathf.Max(t.F2371 * 20f, 2000f);
			((ItemWeaponAsset)P_0).objectDamage = Mathf.Max(t.F2372 * 20f, 2000f);
		}
		else
		{
			((ItemWeaponAsset)P_0).barricadeDamage = t.F2368;
			((ItemWeaponAsset)P_0).structureDamage = t.F2369;
			((ItemWeaponAsset)P_0).vehicleDamage = t.F2370;
			((ItemWeaponAsset)P_0).resourceDamage = t.F2371;
			((ItemWeaponAsset)P_0).objectDamage = t.F2372;
		}
	}

	private void M2433(UseableMelee P_0)
	{
		UseableMelee val = P_0 ?? F2249;
		if ((Object)(object)val != (Object)null && (Object)(object)F2249 == (Object)(object)val)
		{
			F2318?.SetValue(val, F2250);
			F2319?.SetValue(val, F2251);
			F2320?.SetValue(val, F2252);
			F2321?.SetValue(val, F2253);
		}
		F2249 = null;
	}

	private static void RestoreMeleeStats(T0211 P_0)
	{
		ItemMeleeAsset val = P_0?.F2364;
		if (val != null)
		{
			((ItemWeaponAsset)val).range = P_0.F2365;
			F2223?.SetValue(val, P_0.F2366);
			F2224?.SetValue(val, P_0.F2367);
			((ItemWeaponAsset)val).barricadeDamage = P_0.F2368;
			((ItemWeaponAsset)val).structureDamage = P_0.F2369;
			((ItemWeaponAsset)val).vehicleDamage = P_0.F2370;
			((ItemWeaponAsset)val).resourceDamage = P_0.F2371;
			((ItemWeaponAsset)val).objectDamage = P_0.F2372;
		}
	}

	private void M2435(Player P_0, ItemMeleeAsset P_1)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F2248)
		{
			return;
		}
		Vector3 val = ((Component)P_0).transform.position + Vector3.up * 1.1f;
		float num = Mathf.Clamp(config.MeleeAuraRadius, 2.5f, 14f);
		float num2 = num * num;
		Player val2 = null;
		Zombie val3 = null;
		Animal val4 = null;
		float num3 = num2;
		Vector3 val8;
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val5 = Provider.clients[i];
				Player val6 = ((val5 != null) ? val5.player : null);
				if (!((Object)(object)val6 == (Object)null) && !((Object)(object)val6 == (Object)(object)P_0) && !((Object)(object)((Component)val6).transform == (Object)null) && !((Object)(object)val6.life == (Object)null) && !val6.life.isDead && !AdminWatcher.M1613(config, P_0, val6, val5))
				{
					Vector3 val7 = ((Component)val6).transform.position + Vector3.up * 1.1f;
					val8 = val7 - val;
					float sqrMagnitude = val8.sqrMagnitude;
					if (!(sqrMagnitude >= num3) && (config.Wallbang || !Physics.Linecast(val, val7, F2293, (QueryTriggerInteraction)1)))
					{
						num3 = sqrMagnitude;
						val2 = val6;
					}
				}
			}
		}
		if ((Object)(object)val2 == (Object)null && config.SilentAimZombies && ZombieManager.regions != null)
		{
			for (int j = 0; j < ZombieManager.regions.Length; j++)
			{
				ZombieRegion val9 = ZombieManager.regions[j];
				if (((val9 != null) ? val9.zombies : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val9.zombies.Count; k++)
				{
					Zombie val10 = val9.zombies[k];
					if (!((Object)(object)val10 == (Object)null) && !val10.isDead && !((Object)(object)((Component)val10).transform == (Object)null))
					{
						Vector3 val11 = ((Component)val10).transform.position + Vector3.up * 1f;
						val8 = val11 - val;
						float sqrMagnitude2 = val8.sqrMagnitude;
						if (!(sqrMagnitude2 >= num3) && (config.Wallbang || !Physics.Linecast(val, val11, F2293, (QueryTriggerInteraction)1)))
						{
							num3 = sqrMagnitude2;
							val3 = val10;
						}
					}
				}
			}
		}
		if ((Object)(object)val2 == (Object)null && (Object)(object)val3 == (Object)null && config.SilentAimAnimals && AnimalManager.animals != null)
		{
			for (int l = 0; l < AnimalManager.animals.Count; l++)
			{
				Animal val12 = AnimalManager.animals[l];
				if (!((Object)(object)val12 == (Object)null) && !val12.isDead && !((Object)(object)((Component)val12).transform == (Object)null))
				{
					Vector3 val13 = ((Component)val12).transform.position + Vector3.up * 0.8f;
					val8 = val13 - val;
					float sqrMagnitude3 = val8.sqrMagnitude;
					if (!(sqrMagnitude3 >= num3) && (config.Wallbang || !Physics.Linecast(val, val13, F2293, (QueryTriggerInteraction)1)))
					{
						num3 = sqrMagnitude3;
						val4 = val12;
					}
				}
			}
		}
		if (!((Object)(object)val2 == (Object)null) || !((Object)(object)val3 == (Object)null) || !((Object)(object)val4 == (Object)null))
		{
			F2248 = realtimeSinceStartup + (config.FastMelee ? 0.16f : 0.28f);
			CharmRenderer.OnPreCull(P_0, MainCamera.instance);
			ERagdollEffect ragdollEffect = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < RagdollEffects.Length) ? ((int)RagdollEffects[config.RagdollEffectIndex].fx) : 0);
			EPlayerKill val16 = default;
			uint num5 = default;
			if ((Object)(object)val2 != (Object)null)
			{
				Vector3 val14 = ((Component)val2).transform.position + Vector3.up * 1.55f;
				val8 = val14 - val;
				Vector3 normalized = val8.normalized;
				float damage = ((ItemWeaponAsset)P_1).playerDamageMultiplier.multiply((ELimb)13);
				DamagePlayerParameters val15 = new DamagePlayerParameters(val2);
				val15.cause = (EDeathCause)7;
				val15.limb = (ELimb)13;
				val15.killer = Provider.client;
				val15.direction = normalized;
				val15.damage = damage;
				val15.times = 1f;
				val15.respectArmor = true;
				val15.applyGlobalArmorMultiplier = true;
				val15.trackKill = true;
				val15.ragdollEffect = ragdollEffect;
				DamageTool.damagePlayer(val15, out val16);
				M2387(val14, true);
			}
			else if ((Object)(object)val3 != (Object)null)
			{
				Vector3 zombieHeadPosition = PlayerInfoEsp.GetZombieHeadPosition(val3, true);
				val8 = zombieHeadPosition - val;
				Vector3 normalized2 = val8.normalized;
				float num4 = ((ItemWeaponAsset)P_1).zombieDamageMultiplier.multiply((ELimb)13);
				DamageZombieParameters val17 = new DamageZombieParameters(val3, normalized2, num4);
				val17.times = 1f;
				val17.limb = (ELimb)13;
				val17.allowBackstab = true;
				val17.respectArmor = true;
				val17.applyGlobalArmorMultiplier = true;
				val17.ragdollEffect = ragdollEffect;
				val17.AlertPosition = ((Component)P_0).transform.position;
				val17.instigator = P_0;
				DamageTool.damageZombie(val17, out val16, out num5);
				M2387(zombieHeadPosition, true);
			}
			else if ((Object)(object)val4 != (Object)null)
			{
				Vector3 val18 = ((Component)val4).transform.position + Vector3.up * 0.9f;
				val8 = val18 - val;
				Vector3 normalized3 = val8.normalized;
				float num6 = ((ItemWeaponAsset)P_1).animalDamageMultiplier.multiply((ELimb)13);
				DamageAnimalParameters val19 = new DamageAnimalParameters(val4, normalized3, num6);
				val19.times = 1f;
				val19.limb = (ELimb)13;
				val19.applyGlobalArmorMultiplier = true;
				val19.ragdollEffect = ragdollEffect;
				val19.AlertPosition = ((Component)P_0).transform.position;
				val19.instigator = P_0;
				DamageTool.damageAnimal(val19, out val16, out num5);
				M2387(val18, true);
			}
		}
	}

	public void ResetWeaponState()
	{
		M2408();
		M2409(Player.LocalPlayer, false);
		F2254 = false;
		F2255 = 0;
		F2256 = null;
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
		foreach (T0212 value in gunStateCache.Values)
		{
			RestoreGunStats(value, ((Object)(object)val != (Object)null && val.equippedGunAsset == value.F2373) ? val : null);
		}
		gunStateCache.Clear();
		F2245 = 0;
		foreach (T0211 value2 in meleeStateCache.Values)
		{
			RestoreMeleeStats(value2);
		}
		meleeStateCache.Clear();
		F2246 = 0;
		Player localPlayer2 = Player.LocalPlayer;
		object obj2;
		if (localPlayer2 == null)
		{
			obj2 = null;
		}
		else
		{
			PlayerEquipment equipment2 = localPlayer2.equipment;
			obj2 = ((equipment2 != null) ? equipment2.useable : null);
		}
		M2433((UseableMelee)((obj2 is UseableMelee) ? obj2 : null));
		M2426();
	}

	private void RemoveTracerBuffer()
	{
		if ((Object)(object)F2281 != (Object)null && F2280 != null)
		{
			try
			{
				F2281.RemoveCommandBuffer((CameraEvent)17, F2280);
			}
			catch
			{
			}
		}
		F2281 = null;
	}

	private void DisposeTracers()
	{
		RemoveTracerBuffer();
		if (F2280 != null)
		{
			F2280.Release();
			F2280 = null;
		}
		if ((Object)(object)F2282 != (Object)null)
		{
			Object.Destroy((Object)(object)F2282);
			F2282 = null;
		}
		if ((Object)(object)F2283 != (Object)null)
		{
			Object.Destroy((Object)(object)F2283);
			F2283 = null;
		}
		F2228.Clear();
		F2229.Clear();
	}

	private void M2439()
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		Camera instance = MainCamera.instance;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = Mathf.Clamp(config.BulletTracerDuration, 0.15f, 3f);
		for (int num2 = F2228.Count - 1; num2 >= 0; num2--)
		{
			if (realtimeSinceStartup - F2228[num2].SpawnTime > num)
			{
				F2228.RemoveAt(num2);
			}
		}
		for (int num3 = F2229.Count - 1; num3 >= 0; num3--)
		{
			if (realtimeSinceStartup - F2229[num3].SpawnTime > Mathf.Min(0.65f, num))
			{
				F2229.RemoveAt(num3);
			}
		}
		if (!config.BulletTracers || !config.Is3dFxAllowed || (Object)(object)instance == (Object)null || (F2228.Count == 0 && F2229.Count == 0))
		{
			RemoveTracerBuffer();
			return;
		}
		if ((Object)(object)F2283 == (Object)null)
		{
			Shader val = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
			if ((Object)(object)val == (Object)null)
			{
				return;
			}
			F2283 = new Material(val)
			{
				hideFlags = (HideFlags)61
			};
			F2283.SetInt("_SrcBlend", 5);
			F2283.SetInt("_DstBlend", 1);
			F2283.SetInt("_ZWrite", 0);
			F2283.SetInt("_ZTest", 4);
			F2283.SetInt("_Cull", 0);
		}
		if ((Object)(object)F2282 == (Object)null)
		{
			F2282 = new Mesh
			{
				name = "__thojyy_tracers",
				hideFlags = (HideFlags)61
			};
			F2282.MarkDynamic();
		}
		if (F2280 == null)
		{
			F2280 = new CommandBuffer
			{
				name = "thojyy_3DTracers"
			};
		}
		if ((Object)(object)F2281 != (Object)(object)instance)
		{
			RemoveTracerBuffer();
			F2281 = instance;
			F2281.AddCommandBuffer((CameraEvent)17, F2280);
		}
		F2284.Clear();
		F2285.Clear();
		F2286.Clear();
		Vector3 position = ((Component)instance).transform.position;
		Color val2 = UiTheme.M0468(config.BulletTracerColorIdx);
		float num4 = Mathf.Clamp(config.BulletTracerWidth, 0.01f, 0.18f);
		int num5 = Mathf.Clamp(config.BulletTracerStyle, 0, 6);
		for (int i = 0; i < F2228.Count; i++)
		{
			T0209 t = F2228[i];
			float num6 = Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / num);
			float num7 = Mathf.Pow(1f - num6, 1.35f);
			Color val3 = (Color)(t.Headshot ? new Color(1f, 0.3f, 0.36f, 1f) : val2);
			float num8 = Vector3.Distance(t.Start, t.End);
			if (num8 < 0.05f)
			{
				continue;
			}
			switch (num5)
			{
			case 0:
				M2441(position, t.Start, t.End, num4 * 2.2f, M2440(val3, num7 * 0.28f), M2440(val3, num7 * 0.28f));
				M2441(position, t.Start, t.End, num4 * 0.7f, M2440(val3, num7 * 0.95f), M2440(Color.white, num7));
				break;
			case 1:
				M2441(position, t.Start, t.End, num4 * 3f, M2440(val3, num7 * 0.22f), M2440(val3, num7 * 0.34f));
				M2441(position, t.Start, t.End, num4 * 1.15f, M2440(val3, num7 * 0.72f), M2440(val3, num7 * 0.85f));
				M2441(position, t.Start, t.End, num4 * 0.36f, M2440(Color.white, num7 * 0.85f), M2440(Color.white, num7));
				break;
			case 2:
			{
				int num12 = Mathf.Clamp(Mathf.RoundToInt(num8 * 0.45f), 6, 18);
				Vector3 val5 = (t.End - t.Start) / num8;
				Vector3 val6 = Vector3.Cross(val5, Vector3.up);
				if (val6.sqrMagnitude < 0.01f)
				{
					val6 = Vector3.Cross(val5, Vector3.right);
				}
				val6.Normalize();
				Vector3 val7 = Vector3.Cross(val5, val6);
				Vector3 normalized = val7.normalized;
				Vector3 val8 = t.Start;
				for (int k = 1; k <= num12; k++)
				{
					float num13 = (float)k / (float)num12;
					Vector3 val9 = Vector3.Lerp(t.Start, t.End, num13);
					if (k < num12)
					{
						float num14 = Mathf.Sin(num13 * 21.3f + (float)t.Seed * 3.7f) * 0.24f * Mathf.Sin(num13 * (float)Math.PI);
						float num15 = Mathf.Cos(num13 * 17.9f + (float)t.Seed * 5.1f) * 0.24f * Mathf.Sin(num13 * (float)Math.PI);
						val9 += val6 * num14 + normalized * num15;
					}
					M2441(position, val8, val9, num4 * 2.1f, M2440(val3, num7 * 0.32f), M2440(val3, num7 * 0.32f));
					M2441(position, val8, val9, num4 * 0.52f, M2440(Color.white, num7 * 0.92f), M2440(Color.white, num7));
					val8 = val9;
				}
				break;
			}
			case 3:
			{
				float num22 = Mathf.Clamp01(num6 * 2.4f);
				float num23 = Mathf.Max(0f, num22 - 0.36f);
				Vector3 val16 = Vector3.Lerp(t.Start, t.End, num23);
				Vector3 val17 = Vector3.Lerp(t.Start, t.End, num22);
				M2441(position, t.Start, val16, num4 * 0.75f, M2440(val3, num7 * 0.1f), M2440(val3, num7 * 0.4f));
				M2441(position, val16, val17, num4 * 2.4f, M2440(val3, num7 * 0.35f), M2440(val3, num7 * 0.9f));
				M2441(position, val16, val17, num4 * 0.65f, M2440(Color.white, num7 * 0.6f), M2440(Color.white, num7));
				break;
			}
			case 4:
			{
				int num18 = Mathf.Clamp(Mathf.RoundToInt(num8 * 0.8f), 4, 24);
				for (int m = 0; m < num18; m += 2)
				{
					float num19 = (float)m / (float)num18;
					float num20 = Mathf.Min(1f, (float)(m + 1) / (float)num18);
					Vector3 val14 = Vector3.Lerp(t.Start, t.End, num19);
					Vector3 val15 = Vector3.Lerp(t.Start, t.End, num20);
					float num21 = num7 * Mathf.Lerp(0.35f, 1f, num20);
					M2441(position, val14, val15, num4 * 1.15f, M2440(val3, num21), M2440(Color.white, num21));
				}
				break;
			}
			case 5:
			{
				Vector3 val10 = t.Start;
				for (int l = 1; l <= 10; l++)
				{
					float num16 = (float)(l - 1) / 10f;
					float num17 = (float)l / 10f;
					Vector3 val11 = Vector3.Lerp(t.Start, t.End, num17);
					Color val12 = Color.HSVToRGB(Mathf.Repeat(realtimeSinceStartup * 0.65f + num16 * 0.9f + (float)t.Seed * 0.1f, 1f), 0.85f, 1f);
					Color val13 = Color.HSVToRGB(Mathf.Repeat(realtimeSinceStartup * 0.65f + num17 * 0.9f + (float)t.Seed * 0.1f, 1f), 0.85f, 1f);
					M2441(position, val10, val11, num4 * 2.4f, M2440(val12, num7 * 0.3f), M2440(val13, num7 * 0.3f));
					M2441(position, val10, val11, num4 * 0.8f, M2440(val12, num7 * 0.95f), M2440(val13, num7));
					val10 = val11;
				}
				break;
			}
			default:
			{
				M2441(position, t.Start, t.End, num4 * 0.7f, M2440(val3, num7 * 0.45f), M2440(val3, num7 * 0.75f));
				int num9 = Mathf.Clamp(Mathf.RoundToInt(num8 * 0.35f), 3, 12);
				for (int j = 1; j <= num9; j++)
				{
					float num10 = (float)j / (float)(num9 + 1);
					Vector3 val4 = Vector3.Lerp(t.Start, t.End, num10);
					float num11 = num4 * (1.8f + 0.9f * Mathf.Sin(realtimeSinceStartup * 9f + (float)j));
					M2442(instance, val4, num11, M2440(Color.Lerp(val3, Color.white, 0.55f), num7));
				}
				break;
			}
			}
		}
		if (config.BulletImpactRing)
		{
			float num24 = Mathf.Min(0.55f, num);
			for (int n = 0; n < F2229.Count; n++)
			{
				T0210 t2 = F2229[n];
				float num25 = Mathf.Clamp01((realtimeSinceStartup - t2.SpawnTime) / num24);
				float num26 = (1f - num25) * 0.92f;
				float num27 = 0.08f + num25 * 0.65f;
				Color val18 = (Color)(t2.Headshot ? new Color(1f, 0.28f, 0.35f, num26) : M2440(val2, num26));
				M2443(instance, t2.Point, num27, Mathf.Max(0.015f, num4 * 0.55f * (1f - num25 * 0.5f)), val18, 16);
			}
		}
		F2282.Clear();
		F2282.SetVertices(F2284);
		F2282.SetColors(F2285);
		F2282.SetTriangles(F2286, 0);
		F2280.Clear();
		if (F2286.Count > 0)
		{
			F2280.DrawMesh(F2282, Matrix4x4.identity, F2283);
		}
	}

	private static Color M2440(Color P_0, float P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Color(P_0.r, P_0.g, P_0.b, Mathf.Clamp01(P_1));
	}

	private void M2441(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, Color P_4, Color P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_2 - P_1;
		if (!(val.sqrMagnitude < 0.0001f))
		{
			Vector3 val2 = (P_1 + P_2) * 0.5f;
			Vector3 val3 = Vector3.Cross(val, P_0 - val2);
			if (val3.sqrMagnitude < 1E-05f)
			{
				val3 = Vector3.Cross(val, Vector3.up);
			}
			val3 = val3.normalized * (P_3 * 0.5f);
			int count = F2284.Count;
			F2284.Add(P_1 - val3);
			F2285.Add(P_4);
			F2284.Add(P_1 + val3);
			F2285.Add(P_4);
			F2284.Add(P_2 + val3);
			F2285.Add(P_5);
			F2284.Add(P_2 - val3);
			F2285.Add(P_5);
			F2286.Add(count);
			F2286.Add(count + 1);
			F2286.Add(count + 2);
			F2286.Add(count);
			F2286.Add(count + 2);
			F2286.Add(count + 3);
		}
	}

	private void M2442(Camera P_0, Vector3 P_1, float P_2, Color P_3)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)P_0).transform.right * P_2;
		Vector3 val2 = ((Component)P_0).transform.up * P_2;
		int count = F2284.Count;
		F2284.Add(P_1 - val);
		F2285.Add(P_3);
		F2284.Add(P_1 + val2);
		F2285.Add(P_3);
		F2284.Add(P_1 + val);
		F2285.Add(P_3);
		F2284.Add(P_1 - val2);
		F2285.Add(P_3);
		F2286.Add(count);
		F2286.Add(count + 1);
		F2286.Add(count + 2);
		F2286.Add(count);
		F2286.Add(count + 2);
		F2286.Add(count + 3);
	}

	private void M2443(Camera P_0, Vector3 P_1, float P_2, float P_3, Color P_4, int P_5)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 right = ((Component)P_0).transform.right;
		Vector3 up = ((Component)P_0).transform.up;
		float num = Mathf.Max(0.01f, P_2 - P_3 * 0.5f);
		float num2 = P_2 + P_3 * 0.5f;
		float num3 = (float)Math.PI * 2f / (float)P_5;
		for (int i = 0; i < P_5; i++)
		{
			float num4 = (float)i * num3;
			float num5 = (float)(i + 1) * num3;
			Vector3 val = right * Mathf.Cos(num4) + up * Mathf.Sin(num4);
			Vector3 val2 = right * Mathf.Cos(num5) + up * Mathf.Sin(num5);
			int count = F2284.Count;
			F2284.Add(P_1 + val * num);
			F2285.Add(P_4);
			F2284.Add(P_1 + val * num2);
			F2285.Add(P_4);
			F2284.Add(P_1 + val2 * num2);
			F2285.Add(P_4);
			F2284.Add(P_1 + val2 * num);
			F2285.Add(P_4);
			F2286.Add(count);
			F2286.Add(count + 1);
			F2286.Add(count + 2);
			F2286.Add(count);
			F2286.Add(count + 2);
			F2286.Add(count + 3);
		}
	}

	public void DrawOverlay(Camera P_0)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (config.Hitmarkers && config.IsHudAllowed)
		{
			float num = realtimeSinceStartup - F2238;
			if (num >= 0f && num < 0.22f)
			{
				float a = 1f - num / 0.22f;
				float num2 = (float)Screen.width * 0.5f;
				float num3 = (float)Screen.height * 0.5f;
				float num4 = 4f + num * 10f;
				float num5 = 6f;
				Color val = (F2239 ? UiTheme.F0344 : Color.white);
				val.a = a;
				GraphicsDraw.DrawLine(new Vector2(num2 - num4 - num5, num3 - num4 - num5), new Vector2(num2 - num4, num3 - num4), val, 1.8f);
				GraphicsDraw.DrawLine(new Vector2(num2 + num4, num3 - num4), new Vector2(num2 + num4 + num5, num3 - num4 - num5), val, 1.8f);
				GraphicsDraw.DrawLine(new Vector2(num2 - num4 - num5, num3 + num4 + num5), new Vector2(num2 - num4, num3 + num4), val, 1.8f);
				GraphicsDraw.DrawLine(new Vector2(num2 + num4, num3 + num4), new Vector2(num2 + num4 + num5, num3 + num4 + num5), val, 1.8f);
			}
		}
		if (!config.DamagePopups || !config.IsEspAllowed || F2227.Count <= 0)
		{
			return;
		}
		for (int num6 = F2227.Count - 1; num6 >= 0; num6--)
		{
			T0208 t = F2227[num6];
			float num7 = realtimeSinceStartup - t.SpawnTime;
			if (num7 > 1.25f)
			{
				F2227.RemoveAt(num6);
			}
			else
			{
				Vector3 val2 = t.WorldPos + Vector3.up * (num7 * 1.1f);
				if (GraphicsDraw.WorldToScreen(P_0, val2, out var val3) && GraphicsDraw.IsPointOnScreen(val3))
				{
					Color color = t.Color;
					color.a = Mathf.Clamp01(1f - num7 / 1.25f);
					GraphicsDraw.DrawText(val3.x, val3.y, t.Text, color, true, true);
				}
			}
		}
	}

	public void RefreshCompatibleAttachments()
	{
		F2233 = null;
		compatibleAttachments.Clear();
		F2290 = 0;
		F2291 = -1;
	}

	private void M2446()
	{
		if (F2233 == null)
		{
			F2233 = new List<ItemCaliberAsset>();
			Assets.find<ItemCaliberAsset>(F2233);
			F2233.RemoveAll((ItemCaliberAsset P_0) => P_0 == null || string.IsNullOrEmpty(((ItemAsset)P_0).itemName) || ((Asset)P_0).id == 0);
			F2233.Sort((ItemCaliberAsset P_0, ItemCaliberAsset P_1) => string.Compare(((ItemAsset)P_0).itemName, ((ItemAsset)P_1).itemName, StringComparison.OrdinalIgnoreCase));
		}
	}

	public void AddDefaultMagazine(int P_0)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		if (!WorldState.InSingleplayerWorld)
		{
			F2289 = "Singleplayer only";
			return;
		}
		ItemGunAsset heldGun = HeldGun;
		if (heldGun == null)
		{
			F2289 = "Equip a firearm first";
			return;
		}
		PlayerEquipment equipment = Player.LocalPlayer.equipment;
		ushort num = (ushort)((equipment.state != null && equipment.state.Length >= 10) ? BitConverter.ToUInt16(equipment.state, 8) : 0);
		if (num == 0)
		{
			num = heldGun.GetDefaultMagazineLegacyId();
		}
		if (num == 0)
		{
			F2289 = "No default magazine found for this weapon";
			return;
		}
		Asset val = Assets.find((EAssetType)1, num);
		ItemAsset val2 = (ItemAsset)(object)((val is ItemAsset) ? val : null);
		for (int i = 0; i < P_0; i++)
		{
			Player.LocalPlayer.inventory.forceAddItem(new Item(num, (EItemOrigin)1), true);
		}
		F2289 = $"Added {((val2 != null) ? val2.itemName : num.ToString())} x{P_0}";
	}

	public void M2448()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		ItemGunAsset heldGun = HeldGun;
		if (heldGun == null)
		{
			compatibleAttachments.Clear();
		}
		else
		{
			if (((Asset)heldGun).id == F2290 && F2287 == F2291 && F2288 == F2292)
			{
				return;
			}
			F2290 = ((Asset)heldGun).id;
			F2291 = F2287;
			F2292 = F2288;
			M2446();
			compatibleAttachments.Clear();
			EItemType val = F2287 switch
			{
				0 => (EItemType)8, 
				1 => (EItemType)9, 
				2 => (EItemType)10, 
				3 => (EItemType)11, 
				_ => (EItemType)12, 
			};
			ushort[] array = ((F2287 == 4) ? heldGun.magazineCalibers : heldGun.attachmentCalibers);
			string text = (F2288 ?? "").Trim().ToLowerInvariant();
			foreach (ItemCaliberAsset item in F2233)
			{
				if (((ItemAsset)item).type == val && (item.calibers == null || item.calibers.Length == 0 || (array != null && array.Length != 0 && item.CalibersContainAnyOfIds(array)) || (!heldGun.requiresNonZeroAttachmentCaliber && F2287 != 4)) && (text.Length <= 0 || ((ItemAsset)item).itemName.ToLowerInvariant().Contains(text) || ((Asset)item).id.ToString().Contains(text)))
				{
					compatibleAttachments.Add(item);
					if (compatibleAttachments.Count >= 200)
					{
						break;
					}
				}
			}
		}
	}

	public void EquipAttachment(int P_0, ushort P_1)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2289 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerEquipment val = ((localPlayer != null) ? localPlayer.equipment : null);
		if (!((Object)(object)val == (Object)null))
		{
			ItemAsset asset = val.asset;
			ItemGunAsset val2 = (ItemGunAsset)(object)((asset is ItemGunAsset) ? asset : null);
			if (val2 != null && val.state != null && val.state.Length >= 18)
			{
				int num = P_0 * 2;
				byte[] bytes = BitConverter.GetBytes(P_1);
				val.state[num] = bytes[0];
				val.state[num + 1] = bytes[1];
				val.state[13 + P_0] = 100;
				Useable useable = val.useable;
				UseableGun val3 = (UseableGun)(object)((useable is UseableGun) ? useable : null);
				switch (P_0)
				{
				case 4:
					if (P_1 != 0)
					{
						Asset val4 = Assets.find((EAssetType)1, P_1);
						ItemMagazineAsset val5 = (ItemMagazineAsset)(object)((val4 is ItemMagazineAsset) ? val4 : null);
						if (val5 != null)
						{
							val.state[10] = ((ItemAsset)val5).amount;
							goto IL_00d2;
						}
					}
					val.state[10] = 0;
					goto IL_00d2;
				case 1:
					{
						val.state[12] = 1;
						break;
					}
					IL_00d2:
					if ((Object)(object)val3 != (Object)null)
					{
						F2313?.SetValue(val3, val.state[10]);
						F2303?.SetValue(val3, false);
						F2304?.SetValue(val3, false);
						F2307?.SetValue(val3, 0);
					}
					break;
				}
				val.sendUpdateState();
				val.updateState();
				if ((Object)(object)val3 != (Object)null)
				{
					try
					{
						F2295?.Invoke(val3, null);
						F2296?.Invoke(val3, null);
						F2297?.Invoke(val3, null);
					}
					catch
					{
					}
				}
				if (P_1 == 0)
				{
					F2289 = "Attachment detached";
					return;
				}
				Asset val6 = Assets.find((EAssetType)1, P_1);
				Asset obj2 = ((val6 is ItemAsset) ? val6 : null);
				string text = ((obj2 != null) ? ((ItemAsset)obj2).itemName : null) ?? P_1.ToString();
				F2289 = "Equipped " + text + " on " + ((ItemAsset)val2).itemName;
				return;
			}
		}
		F2289 = "No compatible firearm equipped";
	}
}
