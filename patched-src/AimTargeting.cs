using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using SandboxMenu.Security;
using UnityEngine;

public class AimTargeting
{
	[DefaultExecutionOrder(-5000)]
	internal sealed class T0159 : MonoBehaviour
	{
		public AimTargeting F1687;

		private void FixedUpdate()
		{
			F1687?.FixedUpdateEarly();
		}
	}

	[DefaultExecutionOrder(5000)]
	internal sealed class T0160 : MonoBehaviour
	{
		public AimTargeting F1688;

		private void FixedUpdate()
		{
			F1688?.M2046();
		}
	}

	public struct T0161
	{
		public int InstanceId;

		public string Name;

		public string Kind;

		public float DistanceM;

		public float FovPx;

		public float HpRatio;

		public bool Visible;

		public bool IsPinned;

		public bool IsIgnored;

		public bool IsCurrentLock;
	}

	private struct T0162
	{
		public byte KindTag;

		public Player Pl;

		public Zombie Z;

		public Animal A;

		public Transform Root;

		public Transform Vehicle;

		public Vector3 PrimPt;

		public Vector2 GuiPt;

		public float Px;

		public float Dist;

		public float HpRatio;

		public float ThreatWeight;

		public float Score;

		public int ThreatRank;

		public bool IsPinned;

		public bool IsMegaOrBoss;

		public string Label;

		public int Id;
	}

	private struct T0163
	{
		public T0161 Cand;

		public Transform Root;

		public Transform Vehicle;

		public Vector3 AimPt;
	}

	private struct T0164
	{
		public Vector3 LastPos;

		public float LastTime;

		public Vector3 SmoothedVel;
	}

	private struct T0165
	{
		public Transform Skull;

		public Vector3 OriginalScale;

		public Zombie OwnerZombie;

		public Player OwnerPlayer;

		public Animal OwnerAnimal;
	}

	private struct T0166
	{
		public Transform Root;

		public Vector3 OriginalScale;

		public Zombie OwnerZombie;

		public Player OwnerPlayer;

		public Animal OwnerAnimal;
	}

	private struct T0167
	{
		public Transform Root;

		public Transform Skull;

		public Transform Spine;

		public Collider SkullCol;

		public Collider SpineCol;

		public float NextRescanTime;
	}

	private const BindingFlags F1550 = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly FieldInfo F1551 = typeof(UseableGun).GetField("lastShot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1552 = typeof(UseableGun).GetField("ammo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1553 = typeof(UseableGun).GetField("firemode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1554 = typeof(UseableGun).GetField("isReloading", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1555 = typeof(UseableGun).GetField("isHammering", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1556 = typeof(UseableGun).GetField("isAttaching", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1557 = typeof(UseableGun).GetField("isUnjamming", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1558 = typeof(UseableGun).GetField("needsHammer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1559 = typeof(UseableGun).GetField("needsRechamber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1560 = typeof(UseableGun).GetField("isShooting", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1561 = typeof(UseableGun).GetField("wasTriggerJustPulled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1562 = typeof(UseableGun).GetField("bursts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1563 = typeof(UseableGun).GetField("fireDelayCounter", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1564 = typeof(UseableGun).GetField("firstAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1565 = typeof(UseableGun).GetField("thirdAttachments", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1566 = typeof(PlayerEquipment).GetField("localWasPrimaryPressedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1567 = typeof(PlayerEquipment).GetField("localWasPrimaryHeldLastFrame", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1568 = typeof(PlayerEquipment).GetField("localWasPrimaryReleasedBetweenSimulationFrames", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly PropertyInfo F1569 = typeof(PlayerEquipment).GetProperty("IsEquipAnimationFinished", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1570 = typeof(PlayerLook).GetField("_yaw", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1571 = typeof(PlayerLook).GetField("_pitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1572 = typeof(PlayerLook).GetField("thirdPersonEyeHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F1573 = typeof(PlayerLook).GetMethod("clampPitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F1574 = typeof(PlayerLook).GetMethod("clampYaw", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F1575 = typeof(PlayerLook).GetMethod("updateRot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1576 = typeof(BulletInfo).GetField("<ApproximatePlayerAimDirection>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1577 = typeof(BulletInfo).GetField("<position>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1578 = typeof(BulletInfo).GetField("<velocity>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1579 = typeof(BulletInfo).GetField("gravityMultiplier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1580 = typeof(UseableGun).GetField("bullets", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1581 = typeof(ItemGunAsset).GetField("<baseSpreadAngleRadians>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo F1582 = typeof(UseableGun).GetMethod("CalculateBulletGravityMultiplier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	public static readonly string[] PriorityNames = new string[5] { "Crosshair", "Distance", "Lowest HP", "Boss / Threat", "Pinned Only" };

	private Comparison<T0161> F1584;

	private Comparison<T0162> F1585;

	private readonly List<T0162> F1586 = new List<T0162>(64);

	private readonly List<T0163> F1587 = new List<T0163>(64);

	private Comparison<T0163> F1588;

	private readonly CheatConfig config;

	private readonly WeaponTools weaponModule;

	private bool F1591;

	[CompilerGenerated]
	private Zombie F1592;

	[CompilerGenerated]
	private Animal F1593;

	[CompilerGenerated]
	private Player F1594;

	[CompilerGenerated]
	private Vector3 F1595;

	[CompilerGenerated]
	private Vector2 F1596;

	[CompilerGenerated]
	private string F1597 = "";

	[CompilerGenerated]
	private int F1598;

	[CompilerGenerated]
	private bool F1599;

	private readonly HashSet<int> pinnedIds = new HashSet<int>();

	private readonly HashSet<int> ignoredIds = new HashSet<int>();

	private readonly List<T0161> candidates = new List<T0161>(32);

	private readonly List<T0161> F1603 = new List<T0161>(64);

	private static readonly List<Collider> F1604 = new List<Collider>(32);

	private static readonly List<Transform> F1605 = new List<Transform>(64);

	private static readonly List<Renderer> F1606 = new List<Renderer>(16);

	private float F1607;

	private int F1608;

	private float F1609;

	private uint F1610;

	private float F1611 = -10f;

	private uint F1612;

	private int F1613 = -1;

	private float F1614 = -10f;

	private bool F1615;

	private bool F1616;

	private Vector3 F1617;

	private uint F1618;

	private float F1619 = -10f;

	private bool F1620;

	private float F1621;

	private bool F1622;

	private bool F1623;

	private bool F1624;

	private bool F1625;

	private bool F1626;

	private bool F1627;

	private float F1628 = -1f;

	private int F1629;

	private float F1630;

	private readonly HashSet<BulletInfo> F1631 = new HashSet<BulletInfo>();

	private readonly Queue<BulletInfo> F1632 = new Queue<BulletInfo>(512);

	private readonly HashSet<BulletInfo> F1633 = new HashSet<BulletInfo>();

	private readonly Queue<BulletInfo> F1634 = new Queue<BulletInfo>(512);

	private readonly HashSet<BulletInfo> F1635 = new HashSet<BulletInfo>();

	private readonly Queue<BulletInfo> F1636 = new Queue<BulletInfo>(512);

	private readonly Dictionary<BulletInfo, ELimb> F1637 = new Dictionary<BulletInfo, ELimb>(128);

	private readonly Queue<BulletInfo> F1638 = new Queue<BulletInfo>(128);

	private ELimb F1639 = (ELimb)13;

	private uint F1640;

	private float F1641 = -10f;

	private bool F1642;

	private bool F1643;

	private Vector3 F1644;

	private int F1645;

	private int F1646 = -1;

	private bool F1647;

	private int F1648;

	private float F1649 = -10f;

	private Vector3 F1650;

	private Quaternion F1651 = Quaternion.identity;

	private int F1652;

	private readonly Dictionary<int, T0164> F1653 = new Dictionary<int, T0164>(128);

	private float F1654;

	private T0159 F1655;

	private T0160 F1656;

	private bool F1657;

	private bool F1658;

	private Player F1659;

	private float offlineAimLogTime;

	private float F1660;

	private float F1661;

	private float F1662;

	private float F1663;

	private Quaternion F1664 = Quaternion.identity;

	private Quaternion F1665 = Quaternion.identity;

	private Camera F1666;

	private Vector3 F1667;

	private Quaternion F1668 = Quaternion.identity;

	private bool F1669;

	private ItemGunAsset F1670;

	private float F1671;

	private float F1672;

	private float F1673;

	private float F1674;

	private float F1675;

	private float F1676;

	private float F1677;

	private readonly Dictionary<int, T0165> F1678 = new Dictionary<int, T0165>(64);

	private readonly List<int> F1679 = new List<int>(32);

	private readonly Dictionary<int, T0166> F1680 = new Dictionary<int, T0166>(64);

	private readonly List<int> F1681 = new List<int>(32);

	private float F1682;

	private readonly Dictionary<int, T0167> F1683 = new Dictionary<int, T0167>(32);

	private readonly Dictionary<int, T0167> F1684 = new Dictionary<int, T0167>(128);

	private static readonly int F1685 = RayMasks.DAMAGE_SERVER | 0x4000000;

	private static readonly RaycastHit[] F1686 = new RaycastHit[48];

	public Zombie LockedZombie
	{
		[CompilerGenerated]
		get
		{
			return F1592;
		}
		[CompilerGenerated]
		private set
		{
			F1592 = value;
		}
	}

	public Animal LockedAnimal
	{
		[CompilerGenerated]
		get
		{
			return F1593;
		}
		[CompilerGenerated]
		private set
		{
			F1593 = value;
		}
	}

	public Player LockedPlayer
	{
		[CompilerGenerated]
		get
		{
			return F1594;
		}
		[CompilerGenerated]
		private set
		{
			F1594 = value;
		}
	}

	public Vector3 LockedWorldPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return F1595;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			F1595 = value;
		}
	}

	public Vector2 LockedScreenPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return F1596;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			F1596 = value;
		}
	}

	public bool HasTarget => !M2078();

	public string LockedLabel
	{
		[CompilerGenerated]
		get
		{
			return F1597;
		}
		[CompilerGenerated]
		private set
		{
			F1597 = value;
		}
	}

	public int LockedDistanceMeters
	{
		[CompilerGenerated]
		get
		{
			return F1598;
		}
		[CompilerGenerated]
		private set
		{
			F1598 = value;
		}
	}

	public bool LockedIsPinned
	{
		[CompilerGenerated]
		get
		{
			return F1599;
		}
		[CompilerGenerated]
		private set
		{
			F1599 = value;
		}
	}

	public int PinnedCount => pinnedIds.Count;

	public int IgnoredCount => ignoredIds.Count;

	public bool GetLockInfo(out int P_0, out string P_1, out float P_2, out float P_3, out int P_4, out bool P_5, out bool P_6)
	{
		P_0 = 0;
		P_1 = "";
		P_2 = 0f;
		P_3 = 1f;
		P_4 = LockedDistanceMeters;
		P_5 = LockedIsPinned;
		P_6 = false;
		if ((Object)(object)LockedPlayer != (Object)null && (Object)(object)LockedPlayer.life != (Object)null && !LockedPlayer.life.isDead && (Object)(object)((Component)LockedPlayer).transform != (Object)null)
		{
			P_0 = ((Object)LockedPlayer).GetInstanceID();
			P_1 = (string.IsNullOrEmpty(LockedLabel) ? "Player" : LockedLabel);
			float num;
			int num2;
			if ((Object)(object)LockedPlayer == (Object)(object)Player.LocalPlayer || WorldState.InSingleplayerWorld || Provider.isServer || LockedPlayer.life.health > 0)
			{
				P_2 = (int)LockedPlayer.life.health;
			}
			else if (HitFeedback.M1209(LockedPlayer, out num, out num2))
			{
				P_2 = 0f - Mathf.Clamp(num, 1f, 100f);
			}
			else
			{
				P_2 = -2f;
			}
			P_3 = 100f;
			P_6 = true;
			return true;
		}
		if ((Object)(object)LockedZombie != (Object)null && !LockedZombie.isDead && (Object)(object)((Component)LockedZombie).transform != (Object)null)
		{
			P_0 = ((Object)LockedZombie).GetInstanceID();
			P_1 = (string.IsNullOrEmpty(LockedLabel) ? "Zombie" : LockedLabel);
			P_2 = LockedZombie.GetHealth();
			P_3 = Mathf.Max(1f, LockedZombie.GetMaxHealth());
			P_6 = LockedZombie.isBoss || LockedZombie.isMega;
			return true;
		}
		if ((Object)(object)LockedAnimal != (Object)null && !LockedAnimal.isDead && (Object)(object)((Component)LockedAnimal).transform != (Object)null)
		{
			P_0 = ((Object)LockedAnimal).GetInstanceID();
			P_1 = (string.IsNullOrEmpty(LockedLabel) ? "Wildlife" : LockedLabel);
			P_2 = LockedAnimal.GetHealth();
			P_3 = ((LockedAnimal.asset != null && LockedAnimal.asset.health > 0) ? ((float)(int)LockedAnimal.asset.health) : Mathf.Max(1f, P_2));
			return true;
		}
		return false;
	}

	public bool IsPinned(int P_0)
	{
		return pinnedIds.Contains(P_0);
	}

	public bool IsIgnored(int P_0)
	{
		return ignoredIds.Contains(P_0);
	}

	public AimTargeting(CheatConfig P_0, WeaponTools P_1)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		config = P_0;
		weaponModule = P_1;
		F1584 = M2092;
		F1588 = (T0163 t, T0163 t2) => M2092(t.Cand, t2.Cand);
		F1585 = M2072;
	}

	public void Initialize(GameObject P_0 = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		if ((Object)(object)P_0 != (Object)null)
		{
			if ((Object)(object)F1655 == (Object)null)
			{
				F1655 = P_0.GetComponent<T0159>() ?? P_0.AddComponent<T0159>();
			}
			F1655.F1687 = this;
			if ((Object)(object)F1656 == (Object)null)
			{
				F1656 = P_0.GetComponent<T0160>() ?? P_0.AddComponent<T0160>();
			}
			F1656.F1688 = this;
		}
		if (!F1591)
		{
			UseableGun.onBulletSpawned += OnBulletSpawned;
			UseableGun.onBulletHit += OnBulletHit;
			UseableGun.onProjectileSpawned += OnProjectileSpawned;
			F1591 = true;
		}
	}

	public void Shutdown()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		M2044();
		M2043();
		if ((Object)(object)F1655 != (Object)null)
		{
			F1655.F1687 = null;
			Object.Destroy((Object)(object)F1655);
			F1655 = null;
		}
		if ((Object)(object)F1656 != (Object)null)
		{
			F1656.F1688 = null;
			Object.Destroy((Object)(object)F1656);
			F1656 = null;
		}
		if (F1591)
		{
			UseableGun.onBulletSpawned -= OnBulletSpawned;
			UseableGun.onBulletHit -= OnBulletHit;
			UseableGun.onProjectileSpawned -= OnProjectileSpawned;
			F1591 = false;
			F1631.Clear();
			F1632.Clear();
			F1633.Clear();
			F1634.Clear();
			F1635.Clear();
			F1636.Clear();
			F1683.Clear();
			F1684.Clear();
			M2067();
			M2070();
			ClearLock();
		}
	}

	private static bool M2026(Player P_0)
	{
		PlayerEquipment val = ((P_0 != null) ? P_0.equipment : null);
		if ((Object)(object)val == (Object)null || !val.HasValidUseable)
		{
			return false;
		}
		Useable useable = val.useable;
		UseableGun val2 = (UseableGun)(object)((useable is UseableGun) ? useable : null);
		if (val2 != null && val2.equippedGunAsset != null)
		{
			return true;
		}
		if (val.useable is UseableMelee && val.asset is ItemMeleeAsset)
		{
			return true;
		}
		return false;
	}

	public bool CanSilentAim()
	{
		if (WorldState.InWorld && config.IsActive && config.SilentAim)
		{
			return M2026(Player.LocalPlayer);
		}
		return false;
	}

	private void ClearLock()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		LockedZombie = null;
		LockedAnimal = null;
		LockedPlayer = null;
		LockedLabel = "";
		LockedDistanceMeters = 0;
		LockedIsPinned = false;
		F1643 = false;
		F1644 = Vector3.zero;
	}

	internal static Vector3 PredictAimPoint(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, bool P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_1;
		if (P_5 && P_3 > 1f)
		{
			float num = Vector3.Distance(P_0, P_1);
			if (num > 0.05f && P_2.sqrMagnitude > 0.0625f)
			{
				float num2 = num / P_3;
				Vector3 val2 = Vector3.ClampMagnitude(P_2 * num2, 12f);
				float num3 = Vector3.Distance(P_0, P_1 + val2) / P_3;
				val = P_1 + Vector3.ClampMagnitude(P_2 * num3, 12f);
			}
			float num4 = Vector3.Distance(P_0, val);
			if (num4 > 8f && P_4 > 0.001f)
			{
				float num5 = num4 / P_3;
				val.y += 0.5f * P_4 * num5 * num5;
			}
		}
		return val;
	}

	private void M2030(int P_0, Vector3 P_1)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F1654)
		{
			F1654 = realtimeSinceStartup + 2.5f;
			if (F1653.Count > 96)
			{
				F1653.Clear();
			}
		}
		if (F1653.TryGetValue(P_0, out var value))
		{
			float num = realtimeSinceStartup - value.LastTime;
			if (num < 0.012f)
			{
				return;
			}
			if (num > 0.35f)
			{
				value.LastPos = P_1;
				value.LastTime = realtimeSinceStartup;
				value.SmoothedVel = Vector3.zero;
				F1653[P_0] = value;
				return;
			}
			Vector3 val = P_1 - value.LastPos;
			if (val.sqrMagnitude > 144f)
			{
				value.SmoothedVel = Vector3.zero;
			}
			else
			{
				Vector3 val2 = Vector3.ClampMagnitude(val / num, 45f);
				float num2 = 1f - Mathf.Exp((0f - num) * 12f);
				value.SmoothedVel = Vector3.Lerp(value.SmoothedVel, val2, num2);
				if (value.SmoothedVel.sqrMagnitude < 0.0625f)
				{
					value.SmoothedVel = Vector3.zero;
				}
			}
			value.LastPos = P_1;
			value.LastTime = realtimeSinceStartup;
			F1653[P_0] = value;
		}
		else
		{
			F1653[P_0] = new T0164
			{
				LastPos = P_1,
				LastTime = realtimeSinceStartup,
				SmoothedVel = Vector3.zero
			};
		}
	}

	private Vector3 M2031()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		int num = M2077();
		if (num == 0)
		{
			return Vector3.zero;
		}
		if ((Object)(object)LockedPlayer != (Object)null)
		{
			M2030(num, ((Component)LockedPlayer).transform.position);
		}
		else if ((Object)(object)LockedZombie != (Object)null)
		{
			M2030(num, ((Component)LockedZombie).transform.position);
		}
		else if ((Object)(object)LockedAnimal != (Object)null)
		{
			M2030(num, ((Component)LockedAnimal).transform.position);
		}
		if (!F1653.TryGetValue(num, out var value))
		{
			return Vector3.zero;
		}
		return value.SmoothedVel;
	}

	public void TogglePin(int P_0)
	{
		if (P_0 != 0)
		{
			if (pinnedIds.Contains(P_0))
			{
				pinnedIds.Remove(P_0);
			}
			else
			{
				pinnedIds.Add(P_0);
				ignoredIds.Remove(P_0);
			}
			M2035();
		}
	}

	public void ToggleIgnore(int P_0)
	{
		if (P_0 != 0)
		{
			if (ignoredIds.Contains(P_0))
			{
				ignoredIds.Remove(P_0);
			}
			else
			{
				ignoredIds.Add(P_0);
				pinnedIds.Remove(P_0);
			}
			M2035();
		}
	}

	public void ClearPinsAndIgnores()
	{
		pinnedIds.Clear();
		ignoredIds.Clear();
		LockedIsPinned = false;
		M2035();
	}

	private void M2035()
	{
		F1607 = 0f;
		if (WorldState.InWorld && config.IsActive && config.SilentAim)
		{
			Camera instance = MainCamera.instance;
			if ((Object)(object)instance != (Object)null)
			{
				RefreshTargets(instance, true);
				return;
			}
		}
		int num = M2077();
		LockedIsPinned = num != 0 && pinnedIds.Contains(num);
	}

	public IReadOnlyList<T0161> GetCandidates()
	{
		if (!WorldState.InWorld)
		{
			candidates.Clear();
			return candidates;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F1607)
		{
			int num = M2077();
			for (int i = 0; i < candidates.Count; i++)
			{
				T0161 value = candidates[i];
				bool flag = num != 0 && value.InstanceId == num;
				if (value.IsCurrentLock != flag)
				{
					value.IsCurrentLock = flag;
					candidates[i] = value;
				}
			}
			return candidates;
		}
		F1607 = realtimeSinceStartup + 0.15f;
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			candidates.Clear();
			return candidates;
		}
		M2037(instance);
		return candidates;
	}

	private void M2037(Camera P_0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		F1587.Clear();
		Vector3 position = ((Component)P_0).transform.position;
		Vector2 val = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num = Mathf.Max(config.SilentAimMaxDistance, 160f);
		float num2 = num * num;
		bool flag = config.SilentAimBone != 1;
		int num3 = M2077();
		Vector3 val4;
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val2 = Provider.clients[i];
				Player val3 = ((val2 != null) ? val2.player : null);
				if ((Object)(object)val3 == (Object)null || (Object)(object)val3 == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val3).transform == (Object)null || (Object)(object)val3.life == (Object)null || val3.life.isDead)
				{
					continue;
				}
				val4 = ((Component)val3).transform.position - PlayerManager.CulledPosition;
				if (val4.sqrMagnitude < 4f)
				{
					continue;
				}
				bool flag2 = AdminWatcher.M1613(config, Player.LocalPlayer, val3, val2);
				bool flag3 = !flag2 && AdminWatcher.M1614(config, val3, val2);
				Vector3 val5 = M2086(val3, flag);
				val4 = val5 - position;
				float sqrMagnitude = val4.sqrMagnitude;
				if (!(sqrMagnitude > num2) && !(sqrMagnitude < 0.2f))
				{
					int instanceID = ((Object)val3).GetInstanceID();
					float fovPx = (GraphicsDraw.WorldToScreen(P_0, val5, out var val6) ? Mathf.Min(Vector2.Distance(val6, val), 9999f) : 9999f);
					List<T0163> f = F1587;
					T0163 item = new T0163
					{
						Cand = new T0161
						{
							InstanceId = instanceID,
							Name = (flag3 ? (M2084(val2) + " [KOS]") : (flag2 ? (M2084(val2) + " [FR]") : M2084(val2))),
							Kind = "PLAYER",
							DistanceM = Mathf.Sqrt(sqrMagnitude),
							FovPx = fovPx,
							HpRatio = M2082(val3),
							Visible = false,
							IsPinned = (pinnedIds.Contains(instanceID) | flag3),
							IsIgnored = (ignoredIds.Contains(instanceID) | flag2),
							IsCurrentLock = (num3 != 0 && num3 == instanceID)
						},
						Root = ((Component)val3).transform
					};
					PlayerMovement movement = val3.movement;
					object vehicle;
					if (movement == null)
					{
						vehicle = null;
					}
					else
					{
						InteractableVehicle vehicle2 = movement.getVehicle();
						vehicle = ((vehicle2 != null) ? ((Component)vehicle2).transform : null);
					}
					item.Vehicle = (Transform)vehicle;
					item.AimPt = val5;
					f.Add(item);
				}
			}
		}
		if (config.SilentAimZombies && ZombieManager.regions != null)
		{
			for (int j = 0; j < ZombieManager.regions.Length; j++)
			{
				ZombieRegion val7 = ZombieManager.regions[j];
				if (((val7 != null) ? val7.zombies : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val7.zombies.Count; k++)
				{
					Zombie val8 = val7.zombies[k];
					if ((Object)(object)val8 == (Object)null || val8.isDead || (Object)(object)((Component)val8).transform == (Object)null || !((Component)val8).gameObject.activeInHierarchy)
					{
						continue;
					}
					val4 = ((Component)val8).transform.position - position;
					if (!(val4.sqrMagnitude > (num + 3f) * (num + 3f)))
					{
						Vector3 val9 = M2089(val8, flag);
						val4 = val9 - position;
						float sqrMagnitude2 = val4.sqrMagnitude;
						if (!(sqrMagnitude2 > num2) && !(sqrMagnitude2 < 0.2f))
						{
							int instanceID2 = ((Object)val8).GetInstanceID();
							float fovPx2 = (GraphicsDraw.WorldToScreen(P_0, val9, out var val10) ? Mathf.Min(Vector2.Distance(val10, val), 9999f) : 9999f);
							F1587.Add(new T0163
							{
								Cand = new T0161
								{
									InstanceId = instanceID2,
									Name = M2083(val8),
									Kind = ((val8.isMega || val8.isBoss) ? "MEGA" : "ZOMBIE"),
									DistanceM = Mathf.Sqrt(sqrMagnitude2),
									FovPx = fovPx2,
									HpRatio = M2080(val8),
									Visible = false,
									IsPinned = pinnedIds.Contains(instanceID2),
									IsIgnored = ignoredIds.Contains(instanceID2),
									IsCurrentLock = (num3 != 0 && num3 == instanceID2)
								},
								Root = ((Component)val8).transform,
								Vehicle = null,
								AimPt = val9
							});
						}
					}
				}
			}
		}
		if (config.SilentAimAnimals && AnimalManager.animals != null)
		{
			for (int l = 0; l < AnimalManager.animals.Count; l++)
			{
				Animal val11 = AnimalManager.animals[l];
				if ((Object)(object)val11 == (Object)null || val11.isDead || (Object)(object)((Component)val11).transform == (Object)null || !((Component)val11).gameObject.activeInHierarchy)
				{
					continue;
				}
				val4 = ((Component)val11).transform.position - position;
				if (!(val4.sqrMagnitude > (num + 3f) * (num + 3f)))
				{
					Vector3 val12 = M2091(val11, flag);
					val4 = val12 - position;
					float sqrMagnitude3 = val4.sqrMagnitude;
					if (!(sqrMagnitude3 > num2) && !(sqrMagnitude3 < 0.2f))
					{
						int instanceID3 = ((Object)val11).GetInstanceID();
						float fovPx3 = (GraphicsDraw.WorldToScreen(P_0, val12, out var val13) ? Mathf.Min(Vector2.Distance(val13, val), 9999f) : 9999f);
						F1587.Add(new T0163
						{
							Cand = new T0161
							{
								InstanceId = instanceID3,
								Name = M2085(val11),
								Kind = "ANIMAL",
								DistanceM = Mathf.Sqrt(sqrMagnitude3),
								FovPx = fovPx3,
								HpRatio = M2081(val11),
								Visible = false,
								IsPinned = pinnedIds.Contains(instanceID3),
								IsIgnored = ignoredIds.Contains(instanceID3),
								IsCurrentLock = (num3 != 0 && num3 == instanceID3)
							},
							Root = ((Component)val11).transform,
							Vehicle = null,
							AimPt = val12
						});
					}
				}
			}
		}
		F1587.Sort(F1588 ?? ((Comparison<T0163>)((T0163 t2, T0163 t3) => M2092(t2.Cand, t3.Cand))));
		candidates.Clear();
		int num4 = Mathf.Min(F1587.Count, 24);
		for (int num5 = 0; num5 < num4; num5++)
		{
			T0163 t = F1587[num5];
			t.Cand.Visible = M2097(position, t.AimPt, t.Root, t.Vehicle);
			candidates.Add(t.Cand);
		}
	}

	public string BuildLockLabel()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld)
		{
			return "No target near crosshair";
		}
		Camera instance = MainCamera.instance;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)instance == (Object)null || (Object)(object)localPlayer == (Object)null)
		{
			return "No target near crosshair";
		}
		PlayerLook look = localPlayer.look;
		Vector3 val = (((Object)(object)((look != null) ? look.aim : null) != (Object)null) ? localPlayer.look.aim.position : ((Component)instance).transform.position);
		Vector2 val2 = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num = Mathf.Max(config.SilentAimFov * 1.5f, 220f);
		float num2 = Mathf.Max(config.SilentAimMaxDistance, 160f);
		float num3 = num2 * num2;
		Vector3 position = ((Component)instance).transform.position;
		bool flag = config.SilentAimBone != 1;
		int num4 = 0;
		float num5 = float.MaxValue;
		float num6 = 0f;
		string arg = "";
		Vector3 val5;
		bool flag2;
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val3 = Provider.clients[i];
				Player val4 = ((val3 != null) ? val3.player : null);
				if ((Object)(object)val4 == (Object)null || (Object)(object)val4 == (Object)(object)localPlayer || (Object)(object)((Component)val4).transform == (Object)null || (Object)(object)val4.life == (Object)null || val4.life.isDead)
				{
					continue;
				}
				val5 = ((Component)val4).transform.position - PlayerManager.CulledPosition;
				if (val5.sqrMagnitude < 4f || AdminWatcher.M1613(config, localPlayer, val4, val3))
				{
					continue;
				}
				Vector3 val6 = M2086(val4, flag);
				val5 = val6 - position;
				float sqrMagnitude = val5.sqrMagnitude;
				if (sqrMagnitude > num3 || sqrMagnitude < 0.2f || !GraphicsDraw.WorldToScreen(instance, val6, out var val7))
				{
					continue;
				}
				float num7 = Vector2.Distance(val7, val2);
				if (num7 > num || num7 >= num5)
				{
					continue;
				}
				if (config.SilentAimVisibleOnly)
				{
					Vector3 val8 = M2086(val4, !flag);
					Transform transform = ((Component)val4).transform;
					PlayerMovement movement = val4.movement;
					object obj;
					if (movement == null)
					{
						obj = null;
					}
					else
					{
						InteractableVehicle vehicle = movement.getVehicle();
						obj = ((vehicle != null) ? ((Component)vehicle).transform : null);
					}
					if (!M2095(position, val, val6, val8, transform, out val5, out flag2, (Transform)obj))
					{
						continue;
					}
				}
				num5 = num7;
				num4 = ((Object)val4).GetInstanceID();
				num6 = Mathf.Sqrt(sqrMagnitude);
				arg = M2084(val3);
			}
		}
		if (config.SilentAimZombies && ZombieManager.regions != null)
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
					if ((Object)(object)val10 == (Object)null || val10.isDead || (Object)(object)((Component)val10).transform == (Object)null || !((Component)val10).gameObject.activeInHierarchy)
					{
						continue;
					}
					Vector3 val11 = M2089(val10, flag);
					val5 = val11 - position;
					float sqrMagnitude2 = val5.sqrMagnitude;
					if (!(sqrMagnitude2 > num3) && !(sqrMagnitude2 < 0.2f) && GraphicsDraw.WorldToScreen(instance, val11, out var val12))
					{
						float num8 = Vector2.Distance(val12, val2);
						if (!(num8 > num) && !(num8 >= num5) && (!config.SilentAimVisibleOnly || M2095(position, val, val11, M2089(val10, !flag), ((Component)val10).transform, out val5, out flag2)))
						{
							num5 = num8;
							num4 = ((Object)val10).GetInstanceID();
							num6 = Mathf.Sqrt(sqrMagnitude2);
							arg = M2083(val10);
						}
					}
				}
			}
		}
		if (config.SilentAimAnimals && AnimalManager.animals != null)
		{
			for (int l = 0; l < AnimalManager.animals.Count; l++)
			{
				Animal val13 = AnimalManager.animals[l];
				if ((Object)(object)val13 == (Object)null || val13.isDead || (Object)(object)((Component)val13).transform == (Object)null || !((Component)val13).gameObject.activeInHierarchy)
				{
					continue;
				}
				Vector3 val14 = M2091(val13, flag);
				val5 = val14 - position;
				float sqrMagnitude3 = val5.sqrMagnitude;
				if (!(sqrMagnitude3 > num3) && !(sqrMagnitude3 < 0.2f) && GraphicsDraw.WorldToScreen(instance, val14, out var val15))
				{
					float num9 = Vector2.Distance(val15, val2);
					if (!(num9 > num) && !(num9 >= num5) && (!config.SilentAimVisibleOnly || M2095(position, val, val14, M2091(val13, !flag), ((Component)val13).transform, out val5, out flag2)))
					{
						num5 = num9;
						num4 = ((Object)val13).GetInstanceID();
						num6 = Mathf.Sqrt(sqrMagnitude3);
						arg = M2085(val13);
					}
				}
			}
		}
		if (num4 == 0)
		{
			return "No target near crosshair";
		}
		bool flag3;
		if (pinnedIds.Contains(num4))
		{
			pinnedIds.Remove(num4);
			flag3 = false;
		}
		else
		{
			pinnedIds.Add(num4);
			ignoredIds.Remove(num4);
			flag3 = true;
		}
		F1607 = 0f;
		if (config.IsActive && config.SilentAim)
		{
			RefreshTargets(instance, true);
		}
		else
		{
			int num10 = M2077();
			LockedIsPinned = num10 != 0 && pinnedIds.Contains(num10);
		}
		int num11 = Mathf.RoundToInt(num6);
		if (!flag3)
		{
			return $"Unpinned target: {arg} ({num11}m)";
		}
		return $"Pinned target: {arg} ({num11}m)";
	}

	private void M2039(Player P_0)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (F1642)
		{
			F1642 = false;
			object obj;
			if (P_0 == null)
			{
				obj = null;
			}
			else
			{
				PlayerLook look = P_0.look;
				obj = ((look != null) ? look.aim : null);
			}
			if ((Object)obj != (Object)null && (Object)(object)P_0.animator != (Object)null)
			{
				P_0.look.aim.localRotation = Quaternion.Euler(P_0.look.pitch - 90f + P_0.animator.scopeSway.x, P_0.animator.scopeSway.y, 0f);
			}
		}
	}

	private bool M2040(Player P_0, Camera P_1)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null || (Object)(object)P_0 == (Object)null)
		{
			ClearLock();
			return false;
		}
		if (!HasTarget || M2078())
		{
			RefreshTargets(P_1);
			return HasTarget;
		}
		if (!config.SilentAimVisibleOnly)
		{
			return true;
		}
		object obj;
		if (!((Object)(object)LockedPlayer != (Object)null))
		{
			if (!((Object)(object)LockedZombie != (Object)null))
			{
				Animal lockedAnimal = LockedAnimal;
				obj = ((lockedAnimal != null) ? ((Component)lockedAnimal).transform : null);
			}
			else
			{
				obj = ((Component)LockedZombie).transform;
			}
		}
		else
		{
			obj = ((Component)LockedPlayer).transform;
		}
		Transform val = (Transform)obj;
		if ((Object)(object)val == (Object)null)
		{
			ClearLock();
			return false;
		}
		Player lockedPlayer = LockedPlayer;
		object obj2;
		if (lockedPlayer == null)
		{
			obj2 = null;
		}
		else
		{
			PlayerMovement movement = lockedPlayer.movement;
			if (movement == null)
			{
				obj2 = null;
			}
			else
			{
				InteractableVehicle vehicle = movement.getVehicle();
				obj2 = ((vehicle != null) ? ((Component)vehicle).transform : null);
			}
		}
		Transform val2 = (Transform)obj2;
		Vector3 position = ((Component)P_1).transform.position;
		PlayerLook look = P_0.look;
		Vector3 val3 = (((Object)(object)((look != null) ? look.aim : null) != (Object)null) ? P_0.look.aim.position : position);
		bool flag = config.SilentAimBone != 1;
		Vector3 lockedAimPoint = GetLockedAimPoint(flag);
		Vector3 lockedAimPoint2 = GetLockedAimPoint(!flag);
		if (!M2095(position, val3, lockedAimPoint, lockedAimPoint2, val, out var val4, out var flag2, val2))
		{
			RefreshTargets(P_1, true);
			return HasTarget;
		}
		LockedWorldPoint = val4;
		F1643 = flag && !flag2;
		Vector3 val5 = (flag2 ? lockedAimPoint : lockedAimPoint2);
		F1644 = val4 - val5;
		if (F1644.sqrMagnitude > 0.25f)
		{
			F1644 = Vector3.zero;
		}
		return true;
	}

	private Vector3 GetLockedAimPoint(bool P_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)LockedZombie != (Object)null)
		{
			return M2089(LockedZombie, P_0);
		}
		if ((Object)(object)LockedAnimal != (Object)null)
		{
			return M2091(LockedAnimal, P_0);
		}
		if ((Object)(object)LockedPlayer != (Object)null)
		{
			return M2086(LockedPlayer, P_0);
		}
		return LockedWorldPoint;
	}

	private bool M2042(UseableGun P_0)
	{
		if (config.SilentAimHitChance >= 99.9f)
		{
			return false;
		}
		uint num = M2059(P_0);
		float lastShotTime = GetLastShotTime(P_0);
		if ((num == 0 || num != F1618) && (!(lastShotTime > 0f) || lastShotTime != F1619))
		{
			F1618 = num;
			F1619 = lastShotTime;
			F1620 = UnityEngine.Random.Range(0f, 100f) > config.SilentAimHitChance;
		}
		return F1620;
	}

	private void M2043()
	{
		if (F1670 != null)
		{
			try
			{
				F1581?.SetValue(F1670, F1671);
				F1670.spreadAim = F1672;
				F1670.spreadSprint = F1673;
				F1670.spreadCrouch = F1674;
				F1670.spreadProne = F1675;
				F1670.spreadMidair = F1676;
				F1670.spreadSwimming = F1677;
			}
			catch
			{
			}
			F1670 = null;
		}
	}

	private void M2044()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		if (!F1658)
		{
			return;
		}
		F1658 = false;
		if (F1669 && (Object)(object)F1666 != (Object)null)
		{
			((Component)F1666).transform.position = F1667;
			((Component)F1666).transform.rotation = F1668;
		}
		F1669 = false;
		F1666 = null;
		Player f = F1659;
		F1659 = null;
		if ((Object)(object)f == (Object)null)
		{
			return;
		}
		if ((Object)(object)f.look != (Object)null)
		{
			bool num = (Object)(object)f.movement != (Object)null && (Object)(object)f.movement.getVehicle() != (Object)null;
			float num2 = Mathf.DeltaAngle(F1662, f.look.yaw);
			float num3 = f.look.pitch - F1663;
			float num4 = WeaponTools.M2422(config);
			if (Mathf.Abs(num2) > 25f || Mathf.Abs(num3) > 25f || num4 <= 0.001f)
			{
				num2 = 0f;
				num3 = 0f;
			}
			else if (num4 < 0.999f)
			{
				num2 *= num4;
				num3 *= num4;
			}
			weaponModule?.M2382();
			float num5 = (num ? (F1660 + num2) : Mathf.Repeat(F1660 + num2, 360f));
			float num6 = Mathf.Clamp(F1661 + num3, 0f, 180f);
			F1570?.SetValue(f.look, num5);
			F1571?.SetValue(f.look, num6);
			F1573?.Invoke(f.look, null);
			F1574?.Invoke(f.look, null);
			if (!num)
			{
				((Component)f).transform.localRotation = F1664 * Quaternion.Euler(0f, num2, 0f);
			}
			if ((Object)(object)f.look.aim != (Object)null)
			{
				f.look.aim.localRotation = F1665;
			}
		}
		F1642 = false;
	}

	internal void FixedUpdateEarly()
	{
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Invalid comparison between Unknown and I4
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		M2044();
		M2043();
		if (!WorldState.InWorld || !config.IsActive)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return;
		}
		if ((Object)(object)localPlayer.equipment != (Object)null && (F1624 || F1627))
		{
			M2051(localPlayer.equipment, true);
		}
		if (!CanSilentAim())
		{
			M2039(localPlayer);
			return;
		}
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		object obj2;
		if (!((Object)(object)val == (Object)null) || !((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj2 = null;
		}
		else
		{
			Useable useable2 = localPlayer.equipment.useable;
			obj2 = ((useable2 is UseableMelee) ? useable2 : null);
		}
		UseableMelee val2 = (UseableMelee)obj2;
		object obj3;
		if (!((Object)(object)val2 != (Object)null) || !((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj3 = null;
		}
		else
		{
			ItemAsset asset = localPlayer.equipment.asset;
			obj3 = ((asset is ItemMeleeAsset) ? asset : null);
		}
		ItemMeleeAsset val3 = (ItemMeleeAsset)obj3;
		if (((Object)(object)val == (Object)null || val.equippedGunAsset == null) && ((Object)(object)val2 == (Object)null || val3 == null))
		{
			M2039(localPlayer);
			return;
		}
		RefreshTargets(instance);
		if (!HasTarget)
		{
			M2039(localPlayer);
			return;
		}
		if ((Object)(object)val != (Object)null)
		{
			M2062(val, instance, localPlayer);
		}
		bool flag = F1566 != null && (bool)F1566.GetValue(localPlayer.equipment);
		bool flag2 = F1567 != null && (bool)F1567.GetValue(localPlayer.equipment);
		bool flag3 = (Object)(object)val != (Object)null && F1560 != null && (bool)F1560.GetValue(val);
		bool flag4 = (Object)(object)val != (Object)null && F1561 != null && (bool)F1561.GetValue(val);
		int num = (((Object)(object)val != (Object)null && F1562 != null) ? ((int)F1562.GetValue(val)) : 0);
		int num2 = (((Object)(object)val != (Object)null && F1563 != null) ? ((int)F1563.GetValue(val)) : 0);
		bool flag5 = (int)ControlsSettings.primary != 0 && Input.GetKey(ControlsSettings.primary);
		bool flag6 = (Object)(object)val2 != (Object)null && (int)ControlsSettings.secondary != 0 && Input.GetKey(ControlsSettings.secondary);
		if ((!(((Input.GetMouseButton(0) | flag5 | flag6) || F1657) | flag | flag2 | flag3 | flag4) && num <= 0 && num2 != 1 && !F1624 && !F1625 && !F1626) || (Object)(object)localPlayer.look == (Object)null || (Object)(object)localPlayer.look.aim == (Object)null)
		{
			return;
		}
		if ((Object)(object)val != (Object)null)
		{
			if (!M2050(localPlayer, val, true) || (!WorldState.InSingleplayerWorld && M2042(val)))
			{
				return;
			}
		}
		else
		{
			if (F1569 != null && !(bool)F1569.GetValue(localPlayer.equipment, null))
			{
				return;
			}
			float num3 = (config.MeleeReach ? Mathf.Max(((ItemWeaponAsset)val3).range, config.MeleeReachMeters) : ((ItemWeaponAsset)val3).range);
			Vector3 val4 = GetLockedAimPosition(ChooseAimLimb()) - localPlayer.look.aim.position;
			if (val4.sqrMagnitude > (num3 + 0.65f) * (num3 + 0.65f))
			{
				return;
			}
		}
		if ((Object)(object)val != (Object)null && config.SilentAimSpreadless)
		{
			ItemGunAsset val5 = (F1670 = val.equippedGunAsset);
			F1671 = val5.baseSpreadAngleRadians;
			F1672 = val5.spreadAim;
			F1673 = val5.spreadSprint;
			F1674 = val5.spreadCrouch;
			F1675 = val5.spreadProne;
			F1676 = val5.spreadMidair;
			F1677 = val5.spreadSwimming;
			F1581?.SetValue(val5, 0f);
			val5.spreadAim = 0f;
			val5.spreadSprint = 0f;
			val5.spreadCrouch = 0f;
			val5.spreadProne = 0f;
			val5.spreadMidair = 0f;
			val5.spreadSwimming = 0f;
		}
		Vector3 position = localPlayer.look.aim.position;
		ELimb val6 = (((Object)(object)val != (Object)null) ? M2098(val) : ChooseAimLimb());
		Vector3 lockedAimPosition = GetLockedAimPosition(val6);
		Vector3 val7 = M2031();
		float num4 = Vector3.Distance(position, lockedAimPosition);
		if (num4 <= 0.04f)
		{
			return;
		}
		bool flag7 = Provider.modeConfigData != null && Provider.modeConfigData.Gameplay.Ballistics;
		Vector3 val8 = lockedAimPosition;
		if ((((Object)(object)val != (Object)null && (Object)(object)val.equippedGunAsset.projectile == (Object)null) & flag7) && num4 > 6f)
		{
			float num5 = Mathf.Max(60f, val.equippedGunAsset.muzzleVelocity);
			float num6 = val.equippedGunAsset.bulletGravityMultiplier;
			if (F1582 != null)
			{
				try
				{
					num6 = (float)F1582.Invoke(val, null);
				}
				catch
				{
				}
			}
			float num7 = Mathf.Abs(Physics.gravity.y) * Mathf.Max(0f, num6);
			Vector3 val9 = ((WorldState.InSingleplayerWorld && num4 < 14f) ? Vector3.zero : val7);
			val8 = PredictAimPoint(position, lockedAimPosition, val9, num5, num7, true);
		}
		else if ((Object)(object)val != (Object)null && (Object)(object)val.equippedGunAsset.projectile != (Object)null && num4 > 8f)
		{
			float num8 = Mathf.Abs(Physics.gravity.y) * 0.65f;
			float num9 = Mathf.Clamp(val.equippedGunAsset.muzzleVelocity, 25f, 160f);
			val8 = PredictAimPoint(position, lockedAimPosition, val7, num9, num8, true);
		}
		Vector3 val10 = val8 - position;
		if (val10.sqrMagnitude <= 0.0016f)
		{
			return;
		}
		Vector3 normalized = val10.normalized;
		bool flag8 = (Object)(object)localPlayer.movement != (Object)null && (Object)(object)localPlayer.movement.getVehicle() != (Object)null;
		Vector3 val11 = ((flag8 && (Object)(object)((Component)localPlayer).transform.parent != (Object)null) ? ((Component)localPlayer).transform.parent.InverseTransformDirection(normalized) : normalized);
		Vector2 val12 = (Vector2)(((Object)(object)localPlayer.animator != (Object)null) ? new Vector2(localPlayer.animator.scopeSway.x, localPlayer.animator.scopeSway.y) : Vector2.zero);
		Quaternion val13 = ((!flag8 && (Object)(object)localPlayer.look.aim.parent != (Object)null) ? localPlayer.look.aim.parent.localRotation : Quaternion.identity);
		CoreNativeBridge.AimSolveInput aimSolveInput = new CoreNativeBridge.AimSolveInput
		{
			liftDirX = val11.x,
			liftDirY = val11.y,
			liftDirZ = val11.z,
			swayX = val12.x,
			swayY = val12.y,
			tiltX = val13.x,
			tiltY = val13.y,
			tiltZ = val13.z,
			tiltW = val13.w,
			inVehicle = (flag8 ? 1 : 0)
		};
		if (NativeSecurity.SolveAim(ref aimSolveInput, out var aimSolveResult))
		{
			float solvedYaw = aimSolveResult.solvedYaw;
			float solvedPitch = aimSolveResult.solvedPitch;
			Vector3 val14 = new Vector3(aimSolveResult.finalDirX, aimSolveResult.finalDirY, aimSolveResult.finalDirZ);
			Vector3 val15 = ((flag8 && (Object)(object)((Component)localPlayer).transform.parent != (Object)null) ? ((Component)localPlayer).transform.parent.TransformDirection(val14) : val14);
			if (val15.sqrMagnitude < 1E-06f)
			{
				val15 = normalized;
			}
			else
			{
				val15.Normalize();
			}
			F1659 = localPlayer;
			F1660 = localPlayer.look.yaw;
			F1661 = localPlayer.look.pitch;
			F1664 = ((Component)localPlayer).transform.localRotation;
			F1665 = localPlayer.look.aim.localRotation;
			F1666 = instance;
			F1667 = ((Component)instance).transform.position;
			F1668 = ((Component)instance).transform.rotation;
			F1669 = false;
			F1662 = solvedYaw;
			F1663 = solvedPitch;
			F1658 = true;
			F1570?.SetValue(localPlayer.look, solvedYaw);
			F1571?.SetValue(localPlayer.look, solvedPitch);
			if (!flag8)
			{
				((Component)localPlayer).transform.localRotation = Quaternion.Euler(0f, solvedYaw, 0f);
			}
			Quaternion val16 = (((int)localPlayer.look.perspective == 0 && (Object)(object)localPlayer.animator != (Object)null) ? Quaternion.Euler(localPlayer.animator.recoilViewmodelCameraRotation.currentPosition) : Quaternion.identity);
			localPlayer.look.aim.rotation = Quaternion.LookRotation(val15) * Quaternion.Inverse(val16);
			if ((int)localPlayer.look.perspective == 1)
			{
				((Component)instance).transform.position = position;
				((Component)instance).transform.rotation = Quaternion.LookRotation(val15);
				F1669 = true;
			}
			F1642 = true;
		}
	}

	internal void M2046()
	{
		F1657 = false;
		M2044();
		M2043();
		if (!WorldState.InWorld || !config.IsActive || !config.SilentAim)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return;
		}
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		if (!((Object)(object)val == (Object)null) && val.equippedGunAsset != null)
		{
			if (CanSilentAim() && HasTarget)
			{
				M2062(val, instance, localPlayer);
			}
			M2064(val, instance);
		}
	}

	public void M2047()
	{
		if (((Object)(object)F1655 != (Object)null && (Object)(object)F1656 != (Object)null) || !WorldState.InWorld || !config.IsActive)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return;
		}
		if ((Object)(object)localPlayer.equipment != (Object)null && (F1624 || F1627))
		{
			M2051(localPlayer.equipment, true);
		}
		if (!config.SilentAim)
		{
			M2039(localPlayer);
			return;
		}
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		if ((Object)(object)val == (Object)null || val.equippedGunAsset == null)
		{
			M2039(localPlayer);
			return;
		}
		RefreshTargets(instance);
		if (CanSilentAim() && HasTarget)
		{
			M2062(val, instance, localPlayer);
		}
		M2064(val, instance);
	}

	public void M2048(bool P_0 = false)
	{
		if (!WorldState.InWorld || !config.IsActive)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return;
		}
		M2039(localPlayer);
		if ((Object)(object)localPlayer.equipment != (Object)null && (F1624 || F1627))
		{
			M2051(localPlayer.equipment, false);
		}
		if (config.AimAssist)
		{
			M2057(localPlayer, instance, P_0);
		}
		if (!config.SilentAim)
		{
			return;
		}
		object obj;
		if (!((Object)(object)localPlayer.equipment != (Object)null))
		{
			obj = null;
		}
		else
		{
			Useable useable = localPlayer.equipment.useable;
			obj = ((useable is UseableGun) ? useable : null);
		}
		UseableGun val = (UseableGun)obj;
		if (!((Object)(object)val == (Object)null) && val.equippedGunAsset != null)
		{
			if (!WorldState.InSingleplayerWorld && CanSilentAim() && HasTarget)
			{
				M2062(val, instance, localPlayer);
			}
			M2064(val, instance);
		}
	}

	public void M2049(bool P_0)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !config.IsActive)
		{
			F1657 = false;
			M2044();
			M2043();
			Player localPlayer = Player.LocalPlayer;
			M2054((localPlayer != null) ? localPlayer.equipment : null);
			M2039(Player.LocalPlayer);
			ClearLock();
			F1608 = 0;
			if (F1678.Count > 0)
			{
				M2067();
			}
			if (F1680.Count > 0)
			{
				M2070();
			}
			return;
		}
		Player localPlayer2 = Player.LocalPlayer;
		M2039(localPlayer2);
		if (config.Is3dFxAllowed)
		{
			M2068();
			M2065();
		}
		else
		{
			if (F1678.Count > 0)
			{
				M2067();
			}
			if (F1680.Count > 0)
			{
				M2070();
			}
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer2 == (Object)null || (Object)(object)localPlayer2.life == (Object)null || localPlayer2.life.isDead || (Object)(object)instance == (Object)null)
		{
			M2054((localPlayer2 != null) ? localPlayer2.equipment : null);
			M2039(localPlayer2);
			ClearLock();
			return;
		}
		bool flag = P_0 || PlayerPauseUI.active || (PlayerUI.window != null && PlayerUI.window.showCursor);
		bool flag2 = false;
		bool flag3 = M2026(localPlayer2);
		if (config.SilentAim & flag3)
		{
			if (!flag && (Input.GetMouseButtonDown(0) || ((int)ControlsSettings.primary != 0 && Input.GetKeyDown(ControlsSettings.primary))))
			{
				F1657 = true;
			}
			RefreshTargets(instance);
			object obj;
			if (!((Object)(object)localPlayer2.equipment != (Object)null))
			{
				obj = null;
			}
			else
			{
				Useable useable = localPlayer2.equipment.useable;
				obj = ((useable is UseableGun) ? useable : null);
			}
			UseableGun val = (UseableGun)obj;
			if ((Object)(object)val != (Object)null && val.equippedGunAsset != null)
			{
				M2064(val, instance);
				if (CanSilentAim() && HasTarget)
				{
					M2062(val, instance, localPlayer2);
				}
				if (config.SilentAimAutoShoot && !flag && CanSilentAim() && HasTarget)
				{
					flag2 = M2052(localPlayer2, val);
				}
			}
			else
			{
				F1608 = 0;
			}
		}
		else
		{
			ClearLock();
			F1608 = 0;
		}
		if (!flag2 && config.Triggerbot && !flag)
		{
			flag2 = M2055(localPlayer2, instance);
		}
		else if (!config.Triggerbot | flag)
		{
			F1629 = 0;
			F1628 = -1f;
		}
		if (!flag2)
		{
			M2054(localPlayer2.equipment);
		}
	}

	private bool M2050(Player P_0, UseableGun P_1, bool P_2 = false)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		PlayerEquipment val = ((P_0 != null) ? P_0.equipment : null);
		if ((Object)(object)val == (Object)null || (Object)(object)P_1 == (Object)null || P_1.equippedGunAsset == null)
		{
			return false;
		}
		if (F1569 != null && !(bool)F1569.GetValue(val, null))
		{
			return false;
		}
		if (F1553 != null && (int)(EFiremode)F1553.GetValue(P_1) == 0)
		{
			return false;
		}
		if (!P_2 && (Object)(object)P_0.stance != (Object)null && (int)P_0.stance.stance == 2 && !P_1.equippedGunAsset.canAimDuringSprint)
		{
			return false;
		}
		bool num = F1554 != null && (bool)F1554.GetValue(P_1);
		bool flag = F1555 != null && (bool)F1555.GetValue(P_1);
		bool flag2 = F1556 != null && (bool)F1556.GetValue(P_1);
		bool flag3 = F1557 != null && (bool)F1557.GetValue(P_1);
		bool flag4 = F1558 != null && (bool)F1558.GetValue(P_1);
		bool flag5 = F1559 != null && (bool)F1559.GetValue(P_1);
		if (num | flag | flag2 | flag3 | flag4 | flag5)
		{
			return false;
		}
		if (P_1.equippedGunAsset.infiniteAmmo)
		{
			return true;
		}
		int val2 = ((val.state != null && val.state.Length > 10) ? val.state[10] : 0);
		byte val3 = (byte)((F1552 != null) ? ((byte)F1552.GetValue(P_1)) : 0);
		if ((byte)Math.Max(val2, val3) < Math.Max((byte)1, P_1.equippedGunAsset.ammoPerShot))
		{
			if (WorldState.InSingleplayerWorld)
			{
				return config.InfiniteAmmo;
			}
			return false;
		}
		return true;
	}

	private void M2051(PlayerEquipment P_0, bool P_1)
	{
		if ((Object)(object)P_0 == (Object)null || F1566 == null || F1567 == null || F1568 == null || Input.GetMouseButton(0))
		{
			return;
		}
		if (F1625)
		{
			F1566.SetValue(P_0, true);
		}
		F1567.SetValue(P_0, F1626);
		F1568.SetValue(P_0, F1627);
		if (!P_1)
		{
			return;
		}
		F1625 = false;
		if (F1627)
		{
			F1627 = false;
			if (!F1626)
			{
				F1624 = false;
			}
		}
	}

	private bool M2052(Player P_0, UseableGun P_1)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		PlayerEquipment val = ((P_0 != null) ? P_0.equipment : null);
		if ((Object)(object)val == (Object)null || F1566 == null || F1567 == null || F1568 == null)
		{
			return false;
		}
		if (!M2050(P_0, P_1))
		{
			return false;
		}
		EFiremode val2 = (EFiremode)((!(F1553 != null)) ? 1 : ((int)(EFiremode)F1553.GetValue(P_1)));
		if ((int)val2 == 0)
		{
			return false;
		}
		bool num = (int)val2 == 2 && (P_1.equippedGunAsset.hasAuto || config.ForceFullAuto);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num)
		{
			if (!F1622 || F1623)
			{
				F1625 = true;
			}
			F1626 = true;
			F1627 = false;
			F1624 = true;
			F1622 = true;
			F1623 = false;
			M2051(val, false);
			return true;
		}
		if (F1623)
		{
			if (realtimeSinceStartup >= F1621 - 0.015f)
			{
				F1625 = false;
				F1626 = false;
				F1627 = true;
				F1623 = false;
			}
			else
			{
				F1626 = true;
				F1627 = false;
			}
			F1624 = true;
			F1622 = true;
			M2051(val, false);
			return true;
		}
		if (realtimeSinceStartup >= F1621)
		{
			F1625 = true;
			F1626 = true;
			F1627 = false;
			F1624 = true;
			F1622 = true;
			F1623 = true;
			float num2 = Mathf.Max(0.045f, ((float)(int)P_1.equippedGunAsset.firerate + 1f) * 0.022f);
			F1621 = realtimeSinceStartup + num2;
			M2051(val, false);
		}
		return true;
	}

	private bool M2053(Player P_0)
	{
		PlayerEquipment val = ((P_0 != null) ? P_0.equipment : null);
		if ((Object)(object)val == (Object)null || val.isBusy || F1566 == null || F1567 == null || F1568 == null)
		{
			return false;
		}
		if (F1569 != null && !(bool)F1569.GetValue(val, null))
		{
			return false;
		}
		F1625 = true;
		F1626 = true;
		F1627 = false;
		F1624 = true;
		F1622 = true;
		M2051(val, false);
		return true;
	}

	private void M2054(PlayerEquipment P_0)
	{
		if (F1622 || F1624)
		{
			F1622 = false;
			F1623 = false;
			F1625 = false;
			F1626 = false;
			if ((Object)(object)P_0 != (Object)null && !Input.GetMouseButton(0))
			{
				F1627 = true;
				F1624 = true;
				M2051(P_0, false);
			}
			else
			{
				F1627 = false;
				F1624 = false;
			}
		}
	}

	private bool M2055(Player P_0, Camera P_1)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Invalid comparison between Unknown and I4
		PlayerEquipment equipment = P_0.equipment;
		if ((Object)(object)equipment == (Object)null || !equipment.HasValidUseable || equipment.asset == null)
		{
			F1629 = 0;
			F1628 = -1f;
			return false;
		}
		Useable useable = equipment.useable;
		UseableGun val = (UseableGun)(object)((useable is UseableGun) ? useable : null);
		Useable useable2 = equipment.useable;
		UseableMelee val2 = (UseableMelee)(object)((useable2 is UseableMelee) ? useable2 : null);
		float num;
		if ((Object)(object)val != (Object)null && val.equippedGunAsset != null)
		{
			num = (config.ExtendedRange ? Mathf.Max(((ItemWeaponAsset)val.equippedGunAsset).range, 850f) : ((ItemWeaponAsset)val.equippedGunAsset).range);
			goto IL_00db;
		}
		if ((Object)(object)val2 != (Object)null)
		{
			ItemAsset asset = equipment.asset;
			ItemMeleeAsset val3 = (ItemMeleeAsset)(object)((asset is ItemMeleeAsset) ? asset : null);
			if (val3 != null)
			{
				num = (config.MeleeReach ? Mathf.Max(((ItemWeaponAsset)val3).range, config.MeleeReachMeters) : ((ItemWeaponAsset)val3).range);
				goto IL_00db;
			}
		}
		return false;
		IL_00db:
		int dAMAGE_CLIENT = RayMasks.DAMAGE_CLIENT;
		RaycastHit val4 = default;
		if (!Physics.Raycast(((Component)P_1).transform.position, ((Component)P_1).transform.forward, out val4, Mathf.Max(1.5f, num), dAMAGE_CLIENT, (QueryTriggerInteraction)1) || (Object)(object)val4.transform == (Object)null)
		{
			F1629 = 0;
			F1628 = -1f;
			return false;
		}
		int num2 = 0;
		ELimb limb = DamageTool.getLimb(val4.transform);
		Player val5 = (config.SilentAimPlayers ? DamageTool.getPlayer(val4.transform) : null);
		if ((Object)(object)val5 != (Object)null && (Object)(object)val5 != (Object)(object)P_0 && (Object)(object)val5.life != (Object)null && !val5.life.isDead)
		{
			if (!AdminWatcher.M1613(config, P_0, val5, val5.channel?.owner))
			{
				num2 = ((Object)val5).GetInstanceID();
			}
		}
		else
		{
			Zombie val6 = (config.SilentAimZombies ? DamageTool.getZombie(val4.transform) : null);
			if ((Object)(object)val6 != (Object)null && !val6.isDead)
			{
				num2 = ((Object)val6).GetInstanceID();
			}
			else
			{
				Animal val7 = (config.SilentAimAnimals ? DamageTool.getAnimal(val4.transform) : null);
				if ((Object)(object)val7 != (Object)null && !val7.isDead)
				{
					num2 = ((Object)val7).GetInstanceID();
				}
			}
		}
		if (num2 == 0 || ignoredIds.Contains(num2))
		{
			F1629 = 0;
			F1628 = -1f;
			return false;
		}
		if (config.TriggerbotHeadOnly && (int)limb != 13)
		{
			F1629 = 0;
			F1628 = -1f;
			return false;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (F1629 != num2)
		{
			F1629 = num2;
			F1628 = realtimeSinceStartup;
		}
		float num3 = Mathf.Clamp(config.TriggerbotDelayMs, 0f, 300f) * 0.001f;
		if (realtimeSinceStartup - F1628 < num3)
		{
			return false;
		}
		if (!((Object)(object)val != (Object)null))
		{
			return M2053(P_0);
		}
		return M2052(P_0, val);
	}

	internal static bool M2056(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, float P_5, float P_6, bool P_7, out float P_8, out float P_9)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		float num = P_3;
		float num2 = P_4;
		bool flag = P_7 && P_2.sqrMagnitude > 0.0001f;
		int num3 = ((!flag) ? 1 : 4);
		for (int i = 0; i < num3; i++)
		{
			Vector3 val = P_1;
			if (flag)
			{
				float num4 = (num2 - 90f + P_6) * ((float)Math.PI / 180f);
				float num5 = (num + P_5) * ((float)Math.PI / 180f);
				float num6 = Mathf.Cos(num4);
				float num7 = Mathf.Sin(num4);
				float num8 = Mathf.Cos(num5);
				float num9 = Mathf.Sin(num5);
				float x = P_2.x;
				float num10 = P_2.y * num6 - P_2.z * num7;
				float num11 = P_2.y * num7 + P_2.z * num6;
				val = new Vector3(P_1.x + x * num8 + num11 * num9, P_1.y + num10, P_1.z - x * num9 + num11 * num8);
			}
			Vector3 val2 = P_0 - val;
			float num12 = Mathf.Sqrt(val2.x * val2.x + val2.z * val2.z);
			if (num12 < 0.05f && Mathf.Abs(val2.y) < 0.05f)
			{
				P_8 = P_3;
				P_9 = P_4;
				return false;
			}
			float num13 = Mathf.Atan2(val2.x, val2.z) * 57.29578f;
			float num14 = Mathf.Atan2(val2.y, Mathf.Max(0.0001f, num12)) * 57.29578f;
			num = num13 - P_5;
			num2 = Mathf.Clamp(90f - num14 - P_6, 1f, 179f);
		}
		P_8 = Mathf.Repeat(num, 360f);
		P_9 = num2;
		return true;
	}

	private void M2057(Player P_0, Camera P_1, bool P_2)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I4
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		if (P_2 || PlayerPauseUI.active || (PlayerUI.window != null && PlayerUI.window.showCursor) || (Object)(object)P_0.look == (Object)null || P_0.look.IsControllingFreecam || F1570 == null || F1571 == null || ((Object)(object)P_0.movement != (Object)null && (Object)(object)P_0.movement.getVehicle() != (Object)null))
		{
			return;
		}
		bool flag;
		switch (config.AimAssistGate)
		{
		case 0:
		{
			int num;
			if (!Input.GetMouseButton(1))
			{
				PlayerEquipment equipment = P_0.equipment;
				Useable obj = ((equipment != null) ? equipment.useable : null);
				UseableGun val = (UseableGun)(object)((obj is UseableGun) ? obj : null);
				num = ((val != null && val.isAiming) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			flag = (byte)num != 0;
			break;
		}
		case 1:
			flag = Input.GetMouseButton(0);
			break;
		default:
			flag = true;
			break;
		}
		if (!flag || !M2058(P_1, out var val2, out var num2) || num2 < 2.2f)
		{
			return;
		}
		bool flag2 = (int)P_0.look.perspective == 1;
		float num3 = (((Object)(object)P_0.animator != (Object)null) ? P_0.animator.scopeSway.x : 0f);
		float num4 = (((Object)(object)P_0.animator != (Object)null) ? ((flag2 ? (P_0.animator.shoulder * -5f) : 0f) + P_0.animator.scopeSway.y) : 0f);
		float yaw = P_0.look.yaw;
		float pitch = P_0.look.pitch;
		Vector3 val3 = Vector3.zero;
		Vector3 val4;
		if (flag2)
		{
			float num5 = ((F1572 != null) ? ((float)F1572.GetValue(P_0.look)) : 1.55f);
			val4 = (((Object)(object)P_0.first != (Object)null) ? (P_0.first.position + Vector3.up * num5) : (((Component)P_0).transform.position + Vector3.up * 1.55f));
			Vector3 val5 = Quaternion.Inverse(((Component)P_1).transform.rotation) * (((Component)P_1).transform.position - val4);
			if (!float.IsNaN(val5.x) && !float.IsInfinity(val5.x) && val5.sqrMagnitude < 16f)
			{
				val3 = val5;
			}
		}
		else
		{
			val4 = ((Component)P_1).transform.position;
		}
		if (!M2056(val2, val4, val3, yaw, pitch, num4, num3, flag2, out var num6, out var num7))
		{
			return;
		}
		float num8 = Mathf.Clamp(Time.unscaledDeltaTime, 0.0005f, 0.05f);
		float num9 = Mathf.Clamp(config.AimAssistSmoothing, 1.5f, 20f);
		float num10 = Mathf.Lerp(28f, 2.4f, Mathf.InverseLerp(1.5f, 20f, num9));
		float num11 = 1f - Mathf.Exp((0f - num8) * num10);
		float num12 = Mathf.Repeat(yaw + Mathf.DeltaAngle(yaw, num6) * num11, 360f);
		float num13 = Mathf.Clamp(Mathf.Lerp(pitch, num7, num11), 1f, 179f);
		F1570.SetValue(P_0.look, num12);
		F1571.SetValue(P_0.look, num13);
		F1573?.Invoke(P_0.look, null);
		F1574?.Invoke(P_0.look, null);
		F1575?.Invoke(P_0.look, null);
		((Component)P_0).transform.localRotation = Quaternion.Euler(0f, P_0.look.yaw, 0f);
		if ((Object)(object)P_0.look.aim != (Object)null)
		{
			P_0.look.aim.localRotation = Quaternion.Euler(P_0.look.pitch - 90f, 0f, 0f);
		}
		if (flag2)
		{
			((Component)P_1).transform.localRotation = Quaternion.Euler(P_0.look.pitch - 90f + num3, num4, 0f);
			if (val3.sqrMagnitude > 0.0001f)
			{
				((Component)P_1).transform.position = val4 + ((Component)P_1).transform.rotation * val3;
			}
		}
		else
		{
			((Component)P_1).transform.rotation = Quaternion.Euler(P_0.look.pitch - 90f + num3, P_0.look.yaw + num4, 0f);
		}
	}

	private bool M2058(Camera P_0, out Vector3 P_1, out float P_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		P_1 = Vector3.zero;
		P_2 = float.MaxValue;
		Vector2 val = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num = Mathf.Clamp(config.AimAssistFov, 15f, 350f);
		float num2 = Mathf.Max(config.SilentAimMaxDistance, 25f);
		float num3 = num2 * num2;
		Vector3 position = ((Component)P_0).transform.position;
		bool flag = config.AimAssistBone == 0;
		bool flag2 = false;
		int num4 = int.MaxValue;
		Vector3 val4;
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val2 = Provider.clients[i];
				Player val3 = ((val2 != null) ? val2.player : null);
				if ((Object)(object)val3 == (Object)null || (Object)(object)val3 == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val3).transform == (Object)null || (Object)(object)val3.life == (Object)null || val3.life.isDead)
				{
					continue;
				}
				val4 = ((Component)val3).transform.position - PlayerManager.CulledPosition;
				if (val4.sqrMagnitude < 4f || AdminWatcher.M1613(config, Player.LocalPlayer, val3, val2))
				{
					continue;
				}
				int instanceID = ((Object)val3).GetInstanceID();
				if (ignoredIds.Contains(instanceID))
				{
					continue;
				}
				Vector3 val5 = M2086(val3, flag);
				val4 = val5 - position;
				float sqrMagnitude = val4.sqrMagnitude;
				if (sqrMagnitude > num3 || sqrMagnitude < 0.25f || !GraphicsDraw.WorldToScreen(P_0, val5, out var val6))
				{
					continue;
				}
				float num5 = Vector2.Distance(val6, val);
				bool flag3 = AdminWatcher.M1614(config, val3, val2);
				bool flag4 = pinnedIds.Contains(instanceID) | flag3;
				if (num5 > (flag4 ? (num * 1.3f) : num))
				{
					continue;
				}
				Transform transform = ((Component)val3).transform;
				PlayerMovement movement = val3.movement;
				object obj;
				if (movement == null)
				{
					obj = null;
				}
				else
				{
					InteractableVehicle vehicle = movement.getVehicle();
					obj = ((vehicle != null) ? ((Component)vehicle).transform : null);
				}
				if (M2097(position, val5, transform, (Transform)obj))
				{
					float num6 = (flag3 ? (num5 * 0.65f) : num5);
					if (M2076(0, flag4, 0, num6, flag2, num4, P_2))
					{
						flag2 = flag4;
						num4 = 0;
						P_2 = num6;
						P_1 = val5;
					}
				}
			}
		}
		if (config.SilentAimZombies && ZombieManager.regions != null)
		{
			Vector3 forward = ((Component)P_0).transform.forward;
			float num7 = (config.CharacterScaleEnabled ? 144f : 42f);
			float num8 = (config.CharacterScaleEnabled ? 260f : 140f);
			float num9 = (num2 + 3.5f) * (num2 + 3.5f);
			for (int j = 0; j < ZombieManager.regions.Length; j++)
			{
				ZombieRegion val7 = ZombieManager.regions[j];
				if (((val7 != null) ? val7.zombies : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val7.zombies.Count; k++)
				{
					Zombie val8 = val7.zombies[k];
					if ((Object)(object)val8 == (Object)null || val8.isDead || (Object)(object)((Component)val8).transform == (Object)null || !((Component)val8).gameObject.activeInHierarchy)
					{
						continue;
					}
					int instanceID2 = ((Object)val8).GetInstanceID();
					if (ignoredIds.Contains(instanceID2))
					{
						continue;
					}
					bool flag5 = pinnedIds.Contains(instanceID2);
					if (!M2071(((Component)val8).transform, position, forward, val, P_0, num9, num7, num * (flag5 ? 1.3f : 1f) + num8, flag5))
					{
						continue;
					}
					Vector3 val9 = M2089(val8, flag);
					val4 = val9 - position;
					float sqrMagnitude2 = val4.sqrMagnitude;
					if (sqrMagnitude2 > num3 || sqrMagnitude2 < 0.01f || !GraphicsDraw.WorldToScreen(P_0, val9, out var val10))
					{
						continue;
					}
					float num10 = Vector2.Distance(val10, val);
					if (num10 > (flag5 ? (num * 1.3f) : num) || !M2097(position, val9, ((Component)val8).transform))
					{
						continue;
					}
					int num11;
					int num12;
					if (val8.isMega || val8.isBoss)
					{
						num11 = (config.SilentAimPrioritizeMega ? 1 : 0);
						if (num11 != 0)
						{
							num12 = 1;
							goto IL_0461;
						}
					}
					else
					{
						num11 = 0;
					}
					num12 = 2;
					goto IL_0461;
					IL_0461:
					int num13 = num12;
					float num14 = ((num11 != 0) ? (num10 * 0.72f) : num10);
					if (M2076(0, flag5, num13, num14, flag2, num4, P_2))
					{
						flag2 = flag5;
						num4 = num13;
						P_2 = num14;
						P_1 = val9;
					}
				}
			}
		}
		if (config.SilentAimAnimals && AnimalManager.animals != null)
		{
			Vector3 forward2 = ((Component)P_0).transform.forward;
			float num15 = (config.CharacterScaleEnabled ? 144f : 42f);
			float num16 = (config.CharacterScaleEnabled ? 260f : 140f);
			float num17 = (num2 + 3.5f) * (num2 + 3.5f);
			for (int l = 0; l < AnimalManager.animals.Count; l++)
			{
				Animal val11 = AnimalManager.animals[l];
				if ((Object)(object)val11 == (Object)null || val11.isDead || (Object)(object)((Component)val11).transform == (Object)null || !((Component)val11).gameObject.activeInHierarchy)
				{
					continue;
				}
				int instanceID3 = ((Object)val11).GetInstanceID();
				if (ignoredIds.Contains(instanceID3))
				{
					continue;
				}
				bool flag6 = pinnedIds.Contains(instanceID3);
				if (!M2071(((Component)val11).transform, position, forward2, val, P_0, num17, num15, num * (flag6 ? 1.3f : 1f) + num16, flag6))
				{
					continue;
				}
				Vector3 val12 = M2091(val11, flag);
				val4 = val12 - position;
				float sqrMagnitude3 = val4.sqrMagnitude;
				if (!(sqrMagnitude3 > num3) && !(sqrMagnitude3 < 0.01f) && GraphicsDraw.WorldToScreen(P_0, val12, out var val13))
				{
					float num18 = Vector2.Distance(val13, val);
					if (!(num18 > (flag6 ? (num * 1.3f) : num)) && M2097(position, val12, ((Component)val11).transform) && M2076(0, flag6, 3, num18, flag2, num4, P_2))
					{
						flag2 = flag6;
						num4 = 3;
						P_2 = num18;
						P_1 = val12;
					}
				}
			}
		}
		return num4 != int.MaxValue;
	}

	private static uint M2059(UseableGun P_0)
	{
		object obj;
		if (P_0 == null)
		{
			obj = null;
		}
		else
		{
			Player player = ((PlayerCaller)P_0).player;
			obj = ((player != null) ? player.input : null);
		}
		if (!((Object)obj != (Object)null))
		{
			return 0u;
		}
		return ((PlayerCaller)P_0).player.input.clock;
	}

	private void M2060(BulletInfo P_0)
	{
		if (P_0 != null && F1635.Add(P_0))
		{
			F1636.Enqueue(P_0);
			while (F1636.Count > 512)
			{
				BulletInfo item = F1636.Dequeue();
				F1635.Remove(item);
			}
		}
	}

	private void M2061(UseableGun P_0)
	{
		if ((Object)(object)P_0 == (Object)null || F1580 == null || !(F1580.GetValue(P_0) is List<BulletInfo> { Count: not 0 } list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			BulletInfo val = list[i];
			if (val != null && val.steps < 254)
			{
				val.steps = 254;
				M2102(val);
			}
		}
	}

	private void M2062(UseableGun P_0, Camera P_1, Player P_2)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || P_0.equippedGunAsset == null || F1580 == null || !(F1580.GetValue(P_0) is List<BulletInfo> { Count: not 0 } list) || !HasTarget || !M2040(P_2, P_1))
		{
			return;
		}
		float num = Mathf.Max(1f, P_0.equippedGunAsset.muzzleVelocity);
		bool flag = M2063(P_0);
		Vector3 val = (flag ? M2031() : Vector3.zero);
		object obj;
		if (!((Object)(object)LockedPlayer != (Object)null))
		{
			if (!((Object)(object)LockedZombie != (Object)null))
			{
				Animal lockedAnimal = LockedAnimal;
				obj = ((lockedAnimal != null) ? ((Component)lockedAnimal).transform : null);
			}
			else
			{
				obj = ((Component)LockedZombie).transform;
			}
		}
		else
		{
			obj = ((Component)LockedPlayer).transform;
		}
		Transform val2 = (Transform)obj;
		Player lockedPlayer = LockedPlayer;
		object obj2;
		if (lockedPlayer == null)
		{
			obj2 = null;
		}
		else
		{
			PlayerMovement movement = lockedPlayer.movement;
			if (movement == null)
			{
				obj2 = null;
			}
			else
			{
				InteractableVehicle vehicle = movement.getVehicle();
				obj2 = ((vehicle != null) ? ((Component)vehicle).transform : null);
			}
		}
		Transform val3 = (Transform)obj2;
		for (int i = 0; i < list.Count; i++)
		{
			BulletInfo val4 = list[i];
			if (val4 == null || val4.steps >= 254 || F1635.Contains(val4))
			{
				continue;
			}
			ELimb val5 = M2099(val4, P_0);
			Vector3 lockedAimPosition = GetLockedAimPosition(val5);
			if (F1633.Add(val4))
			{
				F1634.Enqueue(val4);
				while (F1634.Count > 512)
				{
					BulletInfo val6 = F1634.Dequeue();
					F1633.Remove(val6);
					F1637.Remove(val6);
				}
				if (config.SilentAimHitChance < 99.9f && UnityEngine.Random.Range(0f, 100f) > config.SilentAimHitChance)
				{
					M2060(val4);
					continue;
				}
			}
			Vector3 position = val4.position;
			Vector3 val7 = lockedAimPosition - position;
			float magnitude = val7.magnitude;
			if (magnitude < 0.05f)
			{
				continue;
			}
			Vector3 val8 = lockedAimPosition;
			if (flag && magnitude > 4f && val.sqrMagnitude > 0.0625f)
			{
				float num2 = magnitude / num;
				Vector3 val9 = Vector3.ClampMagnitude(val * num2, 8f);
				Vector3 val10 = lockedAimPosition + val9;
				if (!config.SilentAimVisibleOnly || M2097(position, val10, val2, val3))
				{
					val8 = val10;
				}
			}
			Vector3 val11 = val8 - position;
			float magnitude2 = val11.magnitude;
			if (!(magnitude2 < 0.05f) && (!config.SilentAimVisibleOnly || !(val8 == lockedAimPosition) || M2097(position, val8, val2, val3)))
			{
				Vector3 val12 = val11 / magnitude2;
				F1576?.SetValue(val4, val12);
				F1578?.SetValue(val4, val12 * num);
				F1579?.SetValue(val4, 0f);
			}
		}
	}

	private static bool M2063(UseableGun P_0)
	{
		if (((P_0 != null) ? P_0.equippedGunAsset : null) != null)
		{
			return (Object)(object)P_0.equippedGunAsset.projectile == (Object)null;
		}
		return false;
	}

	private void M2064(UseableGun P_0, Camera P_1)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		float lastShotTime = GetLastShotTime(P_0);
		int instanceID = ((Object)P_0).GetInstanceID();
		if (F1608 != instanceID)
		{
			F1608 = instanceID;
			if (lastShotTime <= 0f || Time.realtimeSinceStartup - lastShotTime > 0.055f)
			{
				F1609 = lastShotTime;
				return;
			}
		}
		if (lastShotTime == F1609 || lastShotTime <= 0f)
		{
			return;
		}
		F1609 = lastShotTime;
		if ((Object)(object)P_0.equippedGunAsset.projectile != (Object)null)
		{
			return;
		}
		uint num = M2059(P_0);
		if ((num != 0 && num == F1610) || lastShotTime == F1611 || !CanSilentAim())
		{
			return;
		}
		if ((Object)(object)P_1 == (Object)null)
		{
			P_1 = MainCamera.instance;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)P_1 != (Object)null)
		{
			RefreshTargets(P_1, true);
		}
		if (!HasTarget || !M2040(localPlayer, P_1))
		{
			return;
		}
		F1610 = num;
		F1611 = lastShotTime;
		if (WorldState.InSingleplayerWorld)
		{
			M2061(P_0);
			M2106(P_0, P_1);
			return;
		}
		M2062(P_0, P_1, localPlayer);
		if (!M2042(P_0) && config.BulletTracers)
		{
			Vector3 val;
			if ((Object)(object)P_1 != (Object)null)
			{
				val = ((Component)P_1).transform.position + ((Component)P_1).transform.right * 0.16f - ((Component)P_1).transform.up * 0.12f;
			}
			else
			{
				val = (((Object)(object)((PlayerCaller)P_0).player != (Object)null) ? ((PlayerCaller)P_0).player.look.aim.position : Vector3.zero);
			}
			ELimb val2 = ChooseAimLimb();
			Vector3 lockedAimPosition = GetLockedAimPosition(val2);
			weaponModule.SpawnTracer(val, lockedAimPosition, (int)val2 == 13, true);
		}
	}

	private void M2065()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		if (!config.HitboxExpander)
		{
			if (F1678.Count > 0)
			{
				M2067();
			}
			return;
		}
		float num = Mathf.Clamp(config.HitboxScale, 1f, 4f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F1630)
		{
			return;
		}
		F1630 = realtimeSinceStartup + 0.14f;
		Camera instance = MainCamera.instance;
		Vector3 val = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : Vector3.zero);
		float num2 = config.SilentAimMaxDistance * config.SilentAimMaxDistance;
		float num3 = (config.SilentAimMaxDistance + 8f) * (config.SilentAimMaxDistance + 8f);
		F1679.Clear();
		Vector3 val3;
		foreach (KeyValuePair<int, T0165> item in F1678)
		{
			T0165 value = item.Value;
			bool flag = (Object)(object)value.Skull == (Object)null;
			Transform val2 = null;
			if (!flag)
			{
				if ((Object)(object)value.OwnerZombie != (Object)null)
				{
					flag = !config.SilentAimZombies || value.OwnerZombie.isDead || (Object)(object)((Component)value.OwnerZombie).transform == (Object)null;
					val2 = ((Component)value.OwnerZombie).transform;
				}
				else if ((Object)(object)value.OwnerPlayer != (Object)null)
				{
					flag = !config.SilentAimPlayers || (Object)(object)value.OwnerPlayer.life == (Object)null || value.OwnerPlayer.life.isDead || (Object)(object)((Component)value.OwnerPlayer).transform == (Object)null;
					val2 = ((Component)value.OwnerPlayer).transform;
				}
				else if ((Object)(object)value.OwnerAnimal != (Object)null)
				{
					flag = !config.SilentAimAnimals || value.OwnerAnimal.isDead || (Object)(object)((Component)value.OwnerAnimal).transform == (Object)null;
					val2 = ((Component)value.OwnerAnimal).transform;
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				if (!((Object)(object)instance != (Object)null) || !((Object)(object)val2 != (Object)null))
				{
					continue;
				}
				val3 = val2.position - val;
				if (!(val3.sqrMagnitude > num3))
				{
					continue;
				}
			}
			F1679.Add(item.Key);
		}
		for (int i = 0; i < F1679.Count; i++)
		{
			int key = F1679[i];
			if (F1678.TryGetValue(key, out var value2) && (Object)(object)value2.Skull != (Object)null)
			{
				value2.Skull.localScale = value2.OriginalScale;
			}
			F1678.Remove(key);
		}
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int j = 0; j < Provider.clients.Count; j++)
			{
				SteamPlayer val4 = Provider.clients[j];
				Player val5 = ((val4 != null) ? val4.player : null);
				if ((Object)(object)val5 == (Object)null || (Object)(object)val5 == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val5).transform == (Object)null || (Object)(object)val5.life == (Object)null || val5.life.isDead)
				{
					continue;
				}
				val3 = ((Component)val5).transform.position - PlayerManager.CulledPosition;
				if (val3.sqrMagnitude < 4f || AdminWatcher.M1613(config, Player.LocalPlayer, val5, val4))
				{
					continue;
				}
				if ((Object)(object)instance != (Object)null)
				{
					val3 = ((Component)val5).transform.position - val;
					if (val3.sqrMagnitude > num2)
					{
						continue;
					}
				}
				Transform val6 = (((Object)(object)val5.animator != (Object)null) ? val5.animator.thirdSkeleton : null);
				Transform val7 = (((Object)(object)val6 != (Object)null) ? (PlayerInfoEsp.FindSkull(val6) ?? M2090(val6, "Skull")) : null);
				if (!((Object)(object)val7 == (Object)null))
				{
					M2066(val7, num, null, val5, null);
				}
			}
		}
		if (config.SilentAimZombies && ZombieManager.regions != null)
		{
			for (int k = 0; k < ZombieManager.regions.Length; k++)
			{
				ZombieRegion val8 = ZombieManager.regions[k];
				if (((val8 != null) ? val8.zombies : null) == null)
				{
					continue;
				}
				for (int l = 0; l < val8.zombies.Count; l++)
				{
					Zombie val9 = val8.zombies[l];
					if ((Object)(object)val9 == (Object)null || val9.isDead || (Object)(object)((Component)val9).transform == (Object)null || !((Component)val9).gameObject.activeInHierarchy)
					{
						continue;
					}
					if ((Object)(object)instance != (Object)null)
					{
						val3 = ((Component)val9).transform.position - val;
						if (val3.sqrMagnitude > num2)
						{
							continue;
						}
					}
					T0167 t = M2087(((Object)val9).GetInstanceID(), ((Component)val9).transform, "Zombie");
					Transform val10 = (((Object)(object)t.SkullCol != (Object)null) ? ((Component)t.SkullCol).transform : t.Skull) ?? PlayerInfoEsp.FindSkull(((Component)val9).transform);
					if (!((Object)(object)val10 == (Object)null))
					{
						M2066(val10, num, val9, null, null);
					}
				}
			}
		}
		if (!config.SilentAimAnimals || AnimalManager.animals == null)
		{
			return;
		}
		for (int m = 0; m < AnimalManager.animals.Count; m++)
		{
			Animal val11 = AnimalManager.animals[m];
			if ((Object)(object)val11 == (Object)null || val11.isDead || (Object)(object)((Component)val11).transform == (Object)null || !((Component)val11).gameObject.activeInHierarchy)
			{
				continue;
			}
			if ((Object)(object)instance != (Object)null)
			{
				val3 = ((Component)val11).transform.position - val;
				if (val3.sqrMagnitude > num2)
				{
					continue;
				}
			}
			T0167 t2 = M2087(((Object)val11).GetInstanceID(), ((Component)val11).transform, "Animal");
			Transform val12 = (((Object)(object)t2.SkullCol != (Object)null) ? ((Component)t2.SkullCol).transform : t2.Skull) ?? PlayerInfoEsp.FindSkull(((Component)val11).transform) ?? M2090(((Component)val11).transform, "Skull");
			if (!((Object)(object)val12 == (Object)null))
			{
				M2066(val12, num, null, null, val11);
			}
		}
	}

	private void M2066(Transform P_0, float P_1, Zombie P_2, Player P_3, Animal P_4)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!F1678.TryGetValue(instanceID, out var value))
		{
			value = new T0165
			{
				Skull = P_0,
				OriginalScale = P_0.localScale,
				OwnerZombie = P_2,
				OwnerPlayer = P_3,
				OwnerAnimal = P_4
			};
			F1678[instanceID] = value;
		}
		Vector3 val = value.OriginalScale * P_1;
		Vector3 val2 = P_0.localScale - val;
		if (val2.sqrMagnitude > 0.0001f)
		{
			P_0.localScale = val;
		}
	}

	public void M2067()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (T0165 value in F1678.Values)
		{
			if ((Object)(object)value.Skull != (Object)null)
			{
				value.Skull.localScale = value.OriginalScale;
			}
		}
		F1678.Clear();
		F1630 = 0f;
	}

	private void M2068()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		if (!config.CharacterScaleEnabled || Mathf.Abs(config.CharacterScale - 1f) < 0.02f)
		{
			if (F1680.Count > 0)
			{
				M2070();
			}
			return;
		}
		float num = Mathf.Clamp(config.CharacterScale, 0.5f, 2.5f);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < F1682)
		{
			return;
		}
		F1682 = realtimeSinceStartup + 0.14f;
		Camera instance = MainCamera.instance;
		Vector3 val = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : Vector3.zero);
		float num2 = Mathf.Max(config.SilentAimMaxDistance, 250f);
		float num3 = num2 * num2;
		float num4 = (num2 + 12f) * (num2 + 12f);
		F1681.Clear();
		Vector3 val3;
		foreach (KeyValuePair<int, T0166> item in F1680)
		{
			T0166 value = item.Value;
			bool flag = (Object)(object)value.Root == (Object)null;
			Transform val2 = null;
			if (!flag)
			{
				if ((Object)(object)value.OwnerPlayer != (Object)null)
				{
					flag = !config.CharacterScalePlayers || (Object)(object)value.OwnerPlayer.life == (Object)null || value.OwnerPlayer.life.isDead || (Object)(object)((Component)value.OwnerPlayer).transform == (Object)null;
					val2 = ((Component)value.OwnerPlayer).transform;
				}
				else if ((Object)(object)value.OwnerZombie != (Object)null)
				{
					flag = !config.CharacterScaleZombies || value.OwnerZombie.isDead || (Object)(object)((Component)value.OwnerZombie).transform == (Object)null;
					val2 = ((Component)value.OwnerZombie).transform;
				}
				else if ((Object)(object)value.OwnerAnimal != (Object)null)
				{
					flag = !config.CharacterScaleAnimals || value.OwnerAnimal.isDead || (Object)(object)((Component)value.OwnerAnimal).transform == (Object)null;
					val2 = ((Component)value.OwnerAnimal).transform;
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				if (!((Object)(object)instance != (Object)null) || !((Object)(object)val2 != (Object)null))
				{
					continue;
				}
				val3 = val2.position - val;
				if (!(val3.sqrMagnitude > num4))
				{
					continue;
				}
			}
			F1681.Add(item.Key);
		}
		for (int i = 0; i < F1681.Count; i++)
		{
			int key = F1681[i];
			if (F1680.TryGetValue(key, out var value2) && (Object)(object)value2.Root != (Object)null)
			{
				value2.Root.localScale = value2.OriginalScale;
			}
			F1680.Remove(key);
		}
		if (config.CharacterScalePlayers && Provider.clients != null)
		{
			for (int j = 0; j < Provider.clients.Count; j++)
			{
				SteamPlayer val4 = Provider.clients[j];
				Player val5 = ((val4 != null) ? val4.player : null);
				if ((Object)(object)val5 == (Object)null || (Object)(object)val5 == (Object)(object)Player.LocalPlayer || (Object)(object)((Component)val5).transform == (Object)null || (Object)(object)val5.life == (Object)null || val5.life.isDead)
				{
					continue;
				}
				val3 = ((Component)val5).transform.position - PlayerManager.CulledPosition;
				if (val3.sqrMagnitude < 4f || AdminWatcher.M1613(config, Player.LocalPlayer, val5, val4))
				{
					continue;
				}
				if ((Object)(object)instance != (Object)null)
				{
					val3 = ((Component)val5).transform.position - val;
					if (val3.sqrMagnitude > num3)
					{
						continue;
					}
				}
				Transform val6 = val5.third ?? ((Component)val5).transform.Find("Third");
				if (!((Object)(object)val6 == (Object)null))
				{
					M2069(val6, num, null, val5, null);
				}
			}
		}
		if (config.CharacterScaleZombies && ZombieManager.regions != null)
		{
			for (int k = 0; k < ZombieManager.regions.Length; k++)
			{
				ZombieRegion val7 = ZombieManager.regions[k];
				if (((val7 != null) ? val7.zombies : null) == null)
				{
					continue;
				}
				for (int l = 0; l < val7.zombies.Count; l++)
				{
					Zombie val8 = val7.zombies[l];
					if ((Object)(object)val8 == (Object)null || val8.isDead || (Object)(object)((Component)val8).transform == (Object)null || !((Component)val8).gameObject.activeInHierarchy)
					{
						continue;
					}
					if ((Object)(object)instance != (Object)null)
					{
						val3 = ((Component)val8).transform.position - val;
						if (val3.sqrMagnitude > num3)
						{
							continue;
						}
					}
					Transform val9 = ((Component)val8).transform.Find("Character") ?? ((Component)val8).transform;
					if (!((Object)(object)val9 == (Object)null))
					{
						M2069(val9, num, val8, null, null);
					}
				}
			}
		}
		if (!config.CharacterScaleAnimals || AnimalManager.animals == null)
		{
			return;
		}
		for (int m = 0; m < AnimalManager.animals.Count; m++)
		{
			Animal val10 = AnimalManager.animals[m];
			if ((Object)(object)val10 == (Object)null || val10.isDead || (Object)(object)((Component)val10).transform == (Object)null || !((Component)val10).gameObject.activeInHierarchy)
			{
				continue;
			}
			if ((Object)(object)instance != (Object)null)
			{
				val3 = ((Component)val10).transform.position - val;
				if (val3.sqrMagnitude > num3)
				{
					continue;
				}
			}
			Transform val11 = ((Component)val10).transform.Find("Character") ?? ((Component)val10).transform;
			if (!((Object)(object)val11 == (Object)null))
			{
				M2069(val11, num, null, null, val10);
			}
		}
	}

	private void M2069(Transform P_0, float P_1, Zombie P_2, Player P_3, Animal P_4)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		int instanceID = ((Object)P_0).GetInstanceID();
		if (!F1680.TryGetValue(instanceID, out var value))
		{
			value = new T0166
			{
				Root = P_0,
				OriginalScale = P_0.localScale,
				OwnerZombie = P_2,
				OwnerPlayer = P_3,
				OwnerAnimal = P_4
			};
			F1680[instanceID] = value;
		}
		Vector3 val = value.OriginalScale * P_1;
		Vector3 val2 = P_0.localScale - val;
		if (val2.sqrMagnitude > 0.0001f)
		{
			P_0.localScale = val;
		}
	}

	public void M2070()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (T0166 value in F1680.Values)
		{
			if ((Object)(object)value.Root != (Object)null)
			{
				value.Root.localScale = value.OriginalScale;
			}
		}
		F1680.Clear();
		F1682 = 0f;
	}

	private static bool M2071(Transform P_0, Vector3 P_1, Vector3 P_2, Vector2 P_3, Camera P_4, float P_5, float P_6, float P_7, bool P_8)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = P_0.position;
		Vector3 val = position - P_1;
		float sqrMagnitude = val.sqrMagnitude;
		if (sqrMagnitude > P_5)
		{
			return false;
		}
		if ((sqrMagnitude <= P_6) | P_8)
		{
			return true;
		}
		Vector3 val2 = position + Vector3.up * 1.15f;
		if (Vector3.Dot(val2 - P_1, P_2) <= -1.25f)
		{
			return false;
		}
		if (P_7 >= (float)Screen.width)
		{
			return true;
		}
		if (!GraphicsDraw.WorldToScreen(P_4, val2, out var val3))
		{
			return false;
		}
		return Vector2.Distance(val3, P_3) <= P_7;
	}

	private int M2072(T0162 P_0, T0162 P_1)
	{
		if (P_0.IsPinned != P_1.IsPinned)
		{
			if (!P_0.IsPinned)
			{
				return 1;
			}
			return -1;
		}
		if (P_0.KindTag != P_1.KindTag)
		{
			if (P_0.KindTag == 2 || P_1.KindTag == 2)
			{
				return P_0.KindTag.CompareTo(P_1.KindTag);
			}
			if (config == null || config.SilentAimPriority != 3)
			{
				return P_0.KindTag.CompareTo(P_1.KindTag);
			}
		}
		if (config != null && config.SilentAimPriority == 3)
		{
			if (P_0.ThreatRank != P_1.ThreatRank)
			{
				return P_0.ThreatRank.CompareTo(P_1.ThreatRank);
			}
			int num = P_0.Score.CompareTo(P_1.Score);
			if (num == 0)
			{
				return P_0.Id.CompareTo(P_1.Id);
			}
			return num;
		}
		if (Mathf.Abs(P_0.Score - P_1.Score) > 0.01f)
		{
			return P_0.Score.CompareTo(P_1.Score);
		}
		int num2 = P_0.ThreatRank.CompareTo(P_1.ThreatRank);
		if (num2 == 0)
		{
			return P_0.Id.CompareTo(P_1.Id);
		}
		return num2;
	}

	private int M2073()
	{
		return ((((((((((((527 + config.SilentAimPriority) * 31 + config.SilentAimBone) * 31 + Mathf.RoundToInt(config.SilentAimFov)) * 31 + Mathf.RoundToInt(config.SilentAimMaxDistance)) * 31 + (config.SilentAimVisibleOnly ? 1 : 0)) * 31 + (config.SilentAimPlayers ? 2 : 0)) * 31 + (config.SilentAimZombies ? 4 : 0)) * 31 + (config.SilentAimAnimals ? 8 : 0)) * 31 + (config.SilentAimPrioritizeMega ? 16 : 0)) * 31 + pinnedIds.Count) * 31 + ignoredIds.Count) * 31 + (config.IgnoreGroupMembers ? 32 : 0)) * 31 + ((config.PlayerRelations != null) ? config.PlayerRelations.Count : 0);
	}

	public void RefreshTargets(Camera P_0, bool P_1 = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			F1645 = M2077();
			ClearLock();
			return;
		}
		Vector3 position = ((Component)P_0).transform.position;
		Quaternion rotation = ((Component)P_0).transform.rotation;
		int frameCount = Time.frameCount;
		bool inFixedTimeStep = Time.inFixedTimeStep;
		int instanceID = ((Object)P_0).GetInstanceID();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num = M2073();
		Vector3 val;
		if (!P_1 && instanceID == F1648 && num == F1652 && (!HasTarget || !M2078()))
		{
			if (frameCount == F1646)
			{
				goto IL_00d2;
			}
			if (realtimeSinceStartup - F1649 < 0.02f)
			{
				val = position - F1650;
				if (val.sqrMagnitude < 0.0025f && Quaternion.Angle(rotation, F1651) < 0.25f)
				{
					goto IL_00d2;
				}
			}
		}
		F1646 = frameCount;
		F1647 = inFixedTimeStep;
		F1648 = instanceID;
		F1649 = realtimeSinceStartup;
		F1650 = position;
		F1651 = rotation;
		F1652 = num;
		F1645 = M2077();
		ClearLock();
		Vector2 val2 = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		float num2 = Mathf.Clamp(config.SilentAimFov, 15f, 650f);
		float num3 = Mathf.Max(num2, num2 * 1.35f);
		float num4 = Mathf.Max(config.SilentAimMaxDistance, 1f);
		float num5 = num4 * num4;
		float num6 = (num4 + 3.5f) * (num4 + 3.5f);
		Vector3 forward = ((Component)P_0).transform.forward;
		Player localPlayer = Player.LocalPlayer;
		object obj;
		if (localPlayer == null)
		{
			obj = null;
		}
		else
		{
			PlayerLook look = localPlayer.look;
			obj = ((look != null) ? look.aim : null);
		}
		Vector3 val3 = (((Object)obj != (Object)null) ? localPlayer.look.aim.position : position);
		bool flag = config.SilentAimBone != 1;
		int silentAimPriority = config.SilentAimPriority;
		bool silentAimVisibleOnly = config.SilentAimVisibleOnly;
		float num7 = (silentAimVisibleOnly ? 26f : 0f);
		float num8 = (silentAimVisibleOnly ? 0.55f : 0f);
		float num9 = (num4 + num8) * (num4 + num8);
		float num10 = (config.CharacterScaleEnabled ? 144f : 42f);
		float num11 = (config.CharacterScaleEnabled ? 260f : 140f);
		F1586.Clear();
		if (config.SilentAimPlayers && Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				SteamPlayer val4 = Provider.clients[i];
				Player val5 = ((val4 != null) ? val4.player : null);
				if ((Object)(object)val5 == (Object)null || (Object)(object)val5 == (Object)(object)localPlayer || (Object)(object)((Component)val5).transform == (Object)null || (Object)(object)val5.life == (Object)null || val5.life.isDead)
				{
					continue;
				}
				val = ((Component)val5).transform.position - PlayerManager.CulledPosition;
				if (val.sqrMagnitude < 4f || AdminWatcher.M1613(config, localPlayer, val5, val4))
				{
					continue;
				}
				int instanceID2 = ((Object)val5).GetInstanceID();
				if (ignoredIds.Contains(instanceID2))
				{
					continue;
				}
				bool flag2 = AdminWatcher.M1614(config, val5, val4);
				bool flag3 = pinnedIds.Contains(instanceID2);
				bool flag4 = flag3 | flag2;
				if (silentAimPriority == 4 && !flag3)
				{
					continue;
				}
				Vector3 val6 = M2086(val5, flag);
				val = val6 - position;
				float sqrMagnitude = val.sqrMagnitude;
				if (sqrMagnitude > num9 || sqrMagnitude < 0.01f || !GraphicsDraw.WorldToScreen(P_0, val6, out var val7))
				{
					continue;
				}
				float num12 = Vector2.Distance(val7, val2);
				float num13 = (flag4 ? num3 : num2);
				if (!(num12 > num13 + num7))
				{
					float num14 = Mathf.Sqrt(sqrMagnitude);
					float num15 = ((silentAimPriority == 2) ? M2082(val5) : 1f);
					float num16 = M2075(silentAimPriority, num12, num14, num15, false, 0f, instanceID2 == F1645);
					if (flag2 && silentAimPriority != 4)
					{
						num16 *= 0.42f;
					}
					List<T0162> f = F1586;
					T0162 item = new T0162
					{
						KindTag = 0,
						Pl = val5,
						Root = ((Component)val5).transform
					};
					PlayerMovement movement = val5.movement;
					object vehicle;
					if (movement == null)
					{
						vehicle = null;
					}
					else
					{
						InteractableVehicle vehicle2 = movement.getVehicle();
						vehicle = ((vehicle2 != null) ? ((Component)vehicle2).transform : null);
					}
					item.Vehicle = (Transform)vehicle;
					item.PrimPt = val6;
					item.GuiPt = val7;
					item.Px = num12;
					item.Dist = num14;
					item.HpRatio = num15;
					item.ThreatWeight = 0f;
					item.Score = num16;
					item.ThreatRank = 0;
					item.IsPinned = flag4;
					item.IsMegaOrBoss = false;
					item.Label = (flag2 ? (M2084(val4) + " [KOS]") : M2084(val4));
					item.Id = instanceID2;
					f.Add(item);
				}
			}
		}
		if (config.SilentAimZombies && ZombieManager.regions != null)
		{
			for (int j = 0; j < ZombieManager.regions.Length; j++)
			{
				ZombieRegion val8 = ZombieManager.regions[j];
				if (((val8 != null) ? val8.zombies : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val8.zombies.Count; k++)
				{
					Zombie val9 = val8.zombies[k];
					if ((Object)(object)val9 == (Object)null || val9.isDead || (Object)(object)((Component)val9).transform == (Object)null || !((Component)val9).gameObject.activeInHierarchy)
					{
						continue;
					}
					int instanceID3 = ((Object)val9).GetInstanceID();
					if (ignoredIds.Contains(instanceID3))
					{
						continue;
					}
					bool flag5 = pinnedIds.Contains(instanceID3);
					if (silentAimPriority == 4 && !flag5)
					{
						continue;
					}
					float num17 = (flag5 ? num3 : num2);
					if (!M2071(((Component)val9).transform, position, forward, val2, P_0, num6, num10, num17 + num11, flag5))
					{
						continue;
					}
					Vector3 val10 = M2089(val9, flag);
					val = val10 - position;
					float sqrMagnitude2 = val.sqrMagnitude;
					if (!(sqrMagnitude2 > num9) && !(sqrMagnitude2 < 0.01f) && GraphicsDraw.WorldToScreen(P_0, val10, out var val11))
					{
						float num18 = Vector2.Distance(val11, val2);
						if (!(num18 > num17 + num7))
						{
							float num19 = Mathf.Sqrt(sqrMagnitude2);
							bool flag6 = val9.isMega || val9.isBoss;
							int threatRank = ((flag6 && (config.SilentAimPrioritizeMega || silentAimPriority == 3)) ? 1 : 2);
							float num20 = ((silentAimPriority == 2) ? M2080(val9) : 1f);
							float num21 = M2079(val9);
							F1586.Add(new T0162
							{
								KindTag = 1,
								Z = val9,
								Root = ((Component)val9).transform,
								PrimPt = val10,
								GuiPt = val11,
								Px = num18,
								Dist = num19,
								HpRatio = num20,
								ThreatWeight = num21,
								Score = M2075(silentAimPriority, num18, num19, num20, flag6, num21, instanceID3 == F1645),
								ThreatRank = threatRank,
								IsPinned = flag5,
								IsMegaOrBoss = flag6,
								Label = M2083(val9),
								Id = instanceID3
							});
						}
					}
				}
			}
		}
		if (config.SilentAimAnimals && AnimalManager.animals != null)
		{
			for (int l = 0; l < AnimalManager.animals.Count; l++)
			{
				Animal val12 = AnimalManager.animals[l];
				if ((Object)(object)val12 == (Object)null || val12.isDead || (Object)(object)((Component)val12).transform == (Object)null || !((Component)val12).gameObject.activeInHierarchy)
				{
					continue;
				}
				int instanceID4 = ((Object)val12).GetInstanceID();
				if (ignoredIds.Contains(instanceID4))
				{
					continue;
				}
				bool flag7 = pinnedIds.Contains(instanceID4);
				if (silentAimPriority == 4 && !flag7)
				{
					continue;
				}
				float num22 = (flag7 ? num3 : num2);
				if (!M2071(((Component)val12).transform, position, forward, val2, P_0, num6, num10, num22 + num11, flag7))
				{
					continue;
				}
				Vector3 val13 = M2091(val12, flag);
				val = val13 - position;
				float sqrMagnitude3 = val.sqrMagnitude;
				if (!(sqrMagnitude3 > num9) && !(sqrMagnitude3 < 0.01f) && GraphicsDraw.WorldToScreen(P_0, val13, out var val14))
				{
					float num23 = Vector2.Distance(val14, val2);
					if (!(num23 > num22 + num7))
					{
						float num24 = Mathf.Sqrt(sqrMagnitude3);
						float num25 = ((silentAimPriority == 2) ? M2081(val12) : 1f);
						F1586.Add(new T0162
						{
							KindTag = 2,
							A = val12,
							Root = ((Component)val12).transform,
							PrimPt = val13,
							GuiPt = val14,
							Px = num23,
							Dist = num24,
							HpRatio = num25,
							ThreatWeight = 720f,
							Score = M2075(silentAimPriority, num23, num24, num25, false, 720f, instanceID4 == F1645),
							ThreatRank = 3,
							IsPinned = flag7,
							IsMegaOrBoss = false,
							Label = M2085(val12),
							Id = instanceID4
						});
					}
				}
			}
		}
		if (F1586.Count == 0)
		{
			return;
		}
		if (F1586.Count > 1)
		{
			F1586.Sort(F1585 ?? new Comparison<T0162>(M2072));
		}
		int num26 = (silentAimVisibleOnly ? Math.Min(F1586.Count, 10) : F1586.Count);
		for (int m = 0; m < num26; m++)
		{
			T0162 t = F1586[m];
			Vector3 primPt = t.PrimPt;
			Vector2 guiPt = t.GuiPt;
			float num27 = (t.IsPinned ? num3 : num2);
			float num28 = t.Dist;
			bool flag8 = true;
			Vector3 val15 = t.PrimPt;
			if (silentAimVisibleOnly)
			{
				Vector3 val16;
				if (t.KindTag != 0)
				{
					val16 = ((t.KindTag == 1) ? M2089(t.Z, !flag) : M2091(t.A, !flag));
				}
				else
				{
					val16 = M2086(t.Pl, !flag);
				}
				if (!M2095(position, val3, t.PrimPt, val16, t.Root, out primPt, out flag8, t.Vehicle, m < 4))
				{
					continue;
				}
				val = primPt - position;
				float sqrMagnitude4 = val.sqrMagnitude;
				if (sqrMagnitude4 > num5 || sqrMagnitude4 < 0.01f || !GraphicsDraw.WorldToScreen(P_0, primPt, out guiPt) || Vector2.Distance(guiPt, val2) > num27)
				{
					continue;
				}
				num28 = Mathf.Sqrt(sqrMagnitude4);
				val15 = (flag8 ? t.PrimPt : val16);
			}
			else
			{
				if (t.Px > num27)
				{
					continue;
				}
				val = primPt - position;
				float sqrMagnitude5 = val.sqrMagnitude;
				if (sqrMagnitude5 > num5 || sqrMagnitude5 < 0.01f)
				{
					continue;
				}
			}
			M2030(t.Id, t.Root.position);
			LockedPlayer = ((t.KindTag == 0) ? t.Pl : null);
			LockedZombie = ((t.KindTag == 1) ? t.Z : null);
			LockedAnimal = ((t.KindTag == 2) ? t.A : null);
			LockedWorldPoint = primPt;
			LockedScreenPoint = guiPt;
			LockedDistanceMeters = Mathf.RoundToInt(num28);
			LockedLabel = t.Label;
			LockedIsPinned = t.IsPinned;
			F1643 = flag && !flag8;
			F1644 = (silentAimVisibleOnly ? Vector3.ClampMagnitude(primPt - val15, 0.5f) : Vector3.zero);
			break;
		}
		return;
		IL_00d2:
		if (HasTarget && frameCount != F1646)
		{
			LockedWorldPoint = GetLockedAimPoint(config.SilentAimBone != 1) + F1644;
		}
			if (OfflineRuntime.DebugFeatures && Time.realtimeSinceStartup >= offlineAimLogTime)
		{
			offlineAimLogTime = Time.realtimeSinceStartup + 2f;
			Debug.Log((object)("[thojyy.cc] aim silent=" + config.SilentAim + " assist=" + config.AimAssist + " clients=" + ((Provider.clients != null) ? Provider.clients.Count : -1) + " target=" + HasTarget + " player=" + ((Object)(object)LockedPlayer != (Object)null) + " canSilent=" + CanSilentAim()));
		}
}

	private float M2075(int P_0, float P_1, float P_2, float P_3, bool P_4, float P_5, bool P_6)
	{
		float num = P_0 switch
		{
			1 => P_2 * ((P_4 && config.SilentAimPrioritizeMega) ? 0.8f : 1f), 
			2 => P_3 * 1000f + P_1 * 0.25f, 
			3 => P_5 + P_1 * 0.45f + P_2 * 0.6f, 
			4 => P_1, 
			_ => P_1 * ((P_4 && config.SilentAimPrioritizeMega) ? 0.72f : 1f), 
		};
		if (!P_6)
		{
			return num;
		}
		return num * 0.85f;
	}

	private static bool M2076(int P_0, bool P_1, int P_2, float P_3, bool P_4, int P_5, float P_6)
	{
		if (P_1 != P_4)
		{
			return P_1;
		}
		if (P_0 == 3)
		{
			if (P_2 != P_5)
			{
				return P_2 < P_5;
			}
			return P_3 < P_6;
		}
		if (Mathf.Abs(P_3 - P_6) > 0.01f)
		{
			return P_3 < P_6;
		}
		return P_2 < P_5;
	}

	private int M2077()
	{
		if ((Object)(object)LockedZombie != (Object)null)
		{
			return ((Object)LockedZombie).GetInstanceID();
		}
		if ((Object)(object)LockedAnimal != (Object)null)
		{
			return ((Object)LockedAnimal).GetInstanceID();
		}
		if ((Object)(object)LockedPlayer != (Object)null)
		{
			return ((Object)LockedPlayer).GetInstanceID();
		}
		return 0;
	}

	private bool M2078()
	{
		if ((Object)(object)LockedZombie != (Object)null)
		{
			if (!LockedZombie.isDead)
			{
				return (Object)(object)((Component)LockedZombie).transform == (Object)null;
			}
			return true;
		}
		if ((Object)(object)LockedAnimal != (Object)null)
		{
			if (!LockedAnimal.isDead)
			{
				return (Object)(object)((Component)LockedAnimal).transform == (Object)null;
			}
			return true;
		}
		if ((Object)(object)LockedPlayer != (Object)null)
		{
			if (!((Object)(object)LockedPlayer.life == (Object)null) && !LockedPlayer.life.isDead)
			{
				return (Object)(object)((Component)LockedPlayer).transform == (Object)null;
			}
			return true;
		}
		return true;
	}

	private static float M2079(Zombie P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.isBoss || P_0.isMega)
		{
			return 140f;
		}
		if ((int)P_0.speciality != 1 && (int)P_0.speciality != 0)
		{
			return 260f;
		}
		return 480f;
	}

	private static float M2080(Zombie P_0)
	{
		if ((Object)(object)P_0 == (Object)null || P_0.isDead)
		{
			return 0f;
		}
		float maxHealth = P_0.GetMaxHealth();
		if (maxHealth <= 0.01f)
		{
			return 1f;
		}
		return Mathf.Clamp01(P_0.GetHealth() / maxHealth);
	}

	private static float M2081(Animal P_0)
	{
		if ((Object)(object)P_0 == (Object)null || P_0.isDead)
		{
			return 0f;
		}
		float num = ((P_0.asset != null && P_0.asset.health > 0) ? ((float)(int)P_0.asset.health) : 0f);
		if (num <= 0.01f)
		{
			return 1f;
		}
		return Mathf.Clamp01(P_0.GetHealth() / num);
	}

	private static float M2082(Player P_0)
	{
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0.life == (Object)null || P_0.life.isDead)
		{
			return 0f;
		}
		if ((Object)(object)P_0 == (Object)(object)Player.LocalPlayer || WorldState.InSingleplayerWorld || Provider.isServer || P_0.life.health > 0)
		{
			return Mathf.Clamp01((float)(int)P_0.life.health / 100f);
		}
		if (HitFeedback.M1209(P_0, out var num, out var _))
		{
			return Mathf.Clamp01(num / 100f);
		}
		return 1f;
	}

	private static string M2083(Zombie P_0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		EZombieSpeciality speciality = P_0.speciality;
		switch ((int)speciality - 1)
		{
		case 0:
			if (!P_0.isRadioactive)
			{
				return "Zombie";
			}
			return "Zombie [RAD]";
		case 1:
			if (!P_0.isRadioactive)
			{
				return "Mega Zombie";
			}
			return "Mega Zombie [RAD]";
		case 3:
			if (!P_0.isRadioactive)
			{
				return "Sprinter";
			}
			return "Sprinter [RAD]";
		case 2:
			if (!P_0.isRadioactive)
			{
				return "Crawler";
			}
			return "Crawler [RAD]";
		case 7:
			if (!P_0.isRadioactive)
			{
				return "Acid";
			}
			return "Acid [RAD]";
		case 6:
			if (!P_0.isRadioactive)
			{
				return "Burner";
			}
			return "Burner [RAD]";
		case 4:
			if (!P_0.isRadioactive)
			{
				return "Flanker friendly";
			}
			return "Flanker friendly [RAD]";
		case 5:
			if (!P_0.isRadioactive)
			{
				return "Flanker stalk";
			}
			return "Flanker stalk [RAD]";
		case 13:
			if (!P_0.isRadioactive)
			{
				return "Spirit";
			}
			return "Spirit [RAD]";
		default:
		{
			string text = PlayerInfoEsp.GetZombieName(P_0).Replace(" !", "");
			if (string.Equals(text, "Mega", StringComparison.OrdinalIgnoreCase))
			{
				return "Mega Zombie";
			}
			if (text.StartsWith("Mega ", StringComparison.OrdinalIgnoreCase))
			{
				return text.Insert(4, " Zombie");
			}
			return text;
		}
		}
	}

	private static string M2084(SteamPlayer P_0)
	{
		// Live SteamPlayerID records can have an uninitialized characterName getter; a target
		// label must never abort the silent-aim candidate loop.
		try
		{
			object obj;
			if (P_0 == null)
			{
				obj = null;
			}
			else
			{
				SteamPlayerID playerID = P_0.playerID;
				obj = ((playerID != null) ? playerID.characterName : null);
			}
			string text = (string)obj;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return "Player";
	}

	private static string M2085(Animal P_0)
	{
		string text = ((P_0.asset != null) ? P_0.asset.animalName : null);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "Wildlife";
	}

	private Vector3 M2086(Player P_0, bool P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Invalid comparison between Unknown and I4
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Invalid comparison between Unknown and I4
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return Vector3.zero;
		}
		Transform val = (((Object)(object)P_0.animator != (Object)null) ? P_0.animator.thirdSkeleton : null);
		if ((Object)(object)val != (Object)null)
		{
			int instanceID = ((Object)P_0).GetInstanceID();
			if (!F1683.TryGetValue(instanceID, out var value) || (Object)(object)value.Root != (Object)(object)val)
			{
				if (F1683.Count > 128)
				{
					F1683.Clear();
				}
				Transform val2 = PlayerInfoEsp.FindSkull(val) ?? M2090(val, "Skull");
				Transform val3 = M2090(val, "Spine");
				value = new T0167
				{
					Root = val,
					Skull = val2,
					Spine = val3,
					SkullCol = (((Object)(object)val2 != (Object)null) ? ((Component)val2).GetComponent<Collider>() : null),
					SpineCol = (((Object)(object)val3 != (Object)null) ? ((Component)val3).GetComponent<Collider>() : null)
				};
				F1683[instanceID] = value;
			}
			Transform val4 = ((P_1 && (Object)(object)value.Skull != (Object)null) ? value.Skull : (value.Spine ?? value.Skull));
			Collider val5 = (((Object)(object)val4 == (Object)(object)value.Skull) ? value.SkullCol : value.SpineCol);
			if ((Object)(object)val4 != (Object)null && ((Component)val4).gameObject.activeInHierarchy)
			{
				Vector3 val6;
				if (!((Object)(object)val5 != (Object)null) || !val5.enabled)
				{
					val6 = val4.position;
				}
				else
				{
					Bounds bounds = val5.bounds;
					val6 = bounds.center;
				}
				Vector3 val7 = val6;
				float num = (config.CharacterScaleEnabled ? 36f : 9f);
				Vector3 val8 = val7 - ((Component)P_0).transform.position;
				if (val8.sqrMagnitude <= num)
				{
					return val7;
				}
			}
		}
		float num2 = ((config.CharacterScaleEnabled && config.CharacterScalePlayers) ? Mathf.Clamp(config.CharacterScale, 0.5f, 2.5f) : 1f);
		float num3 = (P_1 ? 1.56f : 1.1f) * num2;
		if ((Object)(object)P_0.stance != (Object)null)
		{
			EPlayerStance stance = P_0.stance.stance;
			if ((int)stance != 4)
			{
				if ((int)stance == 5)
				{
					num3 = (P_1 ? 0.32f : 0.25f) * num2;
				}
			}
			else
			{
				num3 = (P_1 ? 1f : 0.75f) * num2;
			}
		}
		return ((Component)P_0).transform.position + Vector3.up * num3;
	}

	private T0167 M2087(int P_0, Transform P_1, string P_2)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Invalid comparison between Unknown and I4
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Invalid comparison between Unknown and I4
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (F1684.TryGetValue(P_0, out var value) && (Object)(object)value.Root == (Object)(object)P_1)
		{
			bool num = (Object)(object)value.SkullCol != (Object)null && value.SkullCol.enabled && ((Component)value.SkullCol).gameObject.activeInHierarchy;
			bool flag = (Object)(object)value.SpineCol != (Object)null && value.SpineCol.enabled && ((Component)value.SpineCol).gameObject.activeInHierarchy;
			if ((num & flag) || realtimeSinceStartup < value.NextRescanTime)
			{
				return value;
			}
		}
		if (F1684.Count > 256)
		{
			F1684.Clear();
		}
		Collider val = null;
		Collider val2 = null;
		Collider val3 = null;
		Collider val4 = null;
		Collider val5 = null;
		F1604.Clear();
		((Component)P_1).GetComponentsInChildren<Collider>(true, F1604);
		for (int i = 0; i < F1604.Count; i++)
		{
			Collider val6 = F1604[i];
			if ((Object)(object)val6 == (Object)null || val6.isTrigger || val6 is CharacterController || (Object)(object)((Component)val6).transform == (Object)(object)P_1 || !val6.enabled || !((Component)val6).gameObject.activeInHierarchy)
			{
				continue;
			}
			ELimb limb = DamageTool.getLimb(((Component)val6).transform);
			if (!string.IsNullOrEmpty(P_2) && ((Component)val6).CompareTag(P_2))
			{
				if ((int)limb == 13)
				{
					if ((Object)(object)val == (Object)null)
					{
						val = val6;
					}
				}
				else if ((int)limb == 12)
				{
					if ((Object)(object)val2 == (Object)null)
					{
						val2 = val6;
					}
				}
				else if ((Object)(object)val3 == (Object)null)
				{
					val3 = val6;
				}
			}
			else
			{
				string name = ((Object)((Component)val6).transform).name;
				if ((Object)(object)val4 == (Object)null && (string.Equals(name, "Skull", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Head", StringComparison.OrdinalIgnoreCase)))
				{
					val4 = val6;
				}
				else if ((Object)(object)val5 == (Object)null && (string.Equals(name, "Spine", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "Body", StringComparison.OrdinalIgnoreCase)))
				{
					val5 = val6;
				}
			}
		}
		Collider val7 = val ?? val4;
		Collider val8 = val2 ?? val3 ?? val5;
		Transform skull = (((Object)(object)val7 != (Object)null) ? ((Component)val7).transform : (PlayerInfoEsp.FindSkull(P_1) ?? M2090(P_1, "Skull") ?? M2090(P_1, "Head")));
		Transform spine = (((Object)(object)val8 != (Object)null) ? ((Component)val8).transform : (M2090(P_1, "Spine") ?? M2090(P_1, "Body") ?? M2090(P_1, "Pelvis")));
		T0167 t = new T0167
		{
			Root = P_1,
			Skull = skull,
			Spine = spine,
			SkullCol = val7,
			SpineCol = val8,
			NextRescanTime = realtimeSinceStartup + 3f
		};
		F1684[P_0] = t;
		return t;
	}

	private static Vector3 M2088(Collider P_0, Transform P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = P_0.bounds;
		Vector3 center = bounds.center;
		if ((Object)(object)P_1 != (Object)null && bounds.min.y - P_1.position.y < 0.35f)
		{
			center.y += Mathf.Min(bounds.extents.y * 0.24f, 0.06f);
		}
		return center;
	}

	private Vector3 M2089(Zombie P_0, bool P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return Vector3.zero;
		}
		T0167 t = M2087(((Object)P_0).GetInstanceID(), ((Component)P_0).transform, "Zombie");
		bool flag = P_1 && ((Object)(object)t.SkullCol != (Object)null || (Object)(object)t.Skull != (Object)null);
		Collider val = (flag ? (t.SkullCol ?? t.SpineCol) : (t.SpineCol ?? t.SkullCol));
		if ((Object)(object)val != (Object)null && val.enabled && ((Component)val).gameObject.activeInHierarchy)
		{
			return M2088(val, ((Component)P_0).transform);
		}
		Transform val2 = (flag ? t.Skull : (t.Spine ?? t.Skull));
		if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeInHierarchy)
		{
			float num;
			if ((int)P_0.speciality == 3)
			{
				num = 0.06f;
			}
			else
			{
				num = (flag ? 0.07f : 0.02f);
			}
			return val2.position + Vector3.up * num;
		}
		return PlayerInfoEsp.GetZombieHeadPosition(P_0, P_1);
	}

	private static Transform M2090(Transform P_0, string P_1)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		Transform val = P_0.Find(P_1);
		if ((Object)(object)val != (Object)null)
		{
			return val;
		}
		F1605.Clear();
		((Component)P_0).GetComponentsInChildren<Transform>(true, F1605);
		for (int i = 0; i < F1605.Count; i++)
		{
			Transform val2 = F1605[i];
			if ((Object)(object)val2 != (Object)null && string.Equals(((Object)val2).name, P_1, StringComparison.OrdinalIgnoreCase))
			{
				return val2;
			}
		}
		return null;
	}

	private Vector3 M2091(Animal P_0, bool P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)((Component)P_0).transform == (Object)null)
		{
			return Vector3.zero;
		}
		T0167 t = M2087(((Object)P_0).GetInstanceID(), ((Component)P_0).transform, "Animal");
		bool flag = P_1 && ((Object)(object)t.SkullCol != (Object)null || (Object)(object)t.Skull != (Object)null);
		Collider val = (flag ? (t.SkullCol ?? t.SpineCol) : (t.SpineCol ?? t.SkullCol));
		if ((Object)(object)val != (Object)null && val.enabled && ((Component)val).gameObject.activeInHierarchy)
		{
			return M2088(val, ((Component)P_0).transform);
		}
		Transform val2 = (flag ? t.Skull : (t.Spine ?? t.Skull));
		if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeInHierarchy)
		{
			return val2.position + Vector3.up * 0.04f;
		}
		F1606.Clear();
		((Component)P_0).GetComponentsInChildren<Renderer>(false, F1606);
		if (F1606.Count > 0)
		{
			Bounds bounds = F1606[0].bounds;
			for (int i = 1; i < F1606.Count; i++)
			{
				if ((Object)(object)F1606[i] != (Object)null)
				{
					bounds.Encapsulate(F1606[i].bounds);
				}
			}
			Vector3 val3 = bounds.center;
			if (flag)
			{
				val3 += ((Component)P_0).transform.forward * Mathf.Min(bounds.extents.z * 0.45f, 0.45f) + Vector3.up * Mathf.Min(bounds.extents.y * 0.25f, 0.2f);
			}
			return val3;
		}
		float num = ((config.CharacterScaleEnabled && config.CharacterScaleAnimals) ? Mathf.Clamp(config.CharacterScale, 0.5f, 2.5f) : 1f);
		return ((Component)P_0).transform.position + Vector3.up * ((P_1 ? 0.72f : 0.55f) * num) + (flag ? (((Component)P_0).transform.forward * (0.35f * num)) : Vector3.zero);
	}

	private int M2092(T0161 P_0, T0161 P_1)
	{
		if (P_0.IsPinned != P_1.IsPinned)
		{
			if (!P_0.IsPinned)
			{
				return 1;
			}
			return -1;
		}
		if (config != null && config.SilentAimPriority == 3)
		{
			int num = M2093(P_0.Kind);
			int num2 = M2093(P_1.Kind);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
		}
		int num3 = P_0.FovPx.CompareTo(P_1.FovPx);
		if (num3 != 0)
		{
			return num3;
		}
		int num4 = P_0.DistanceM.CompareTo(P_1.DistanceM);
		if (num4 != 0)
		{
			return num4;
		}
		return P_0.InstanceId.CompareTo(P_1.InstanceId);
	}

	private static int M2093(string P_0)
	{
		return P_0 switch
		{
			"PLAYER" => 0, 
			"MEGA" => 1, 
			"ZOMBIE" => 2, 
			_ => 3, 
		};
	}

	private bool M2094(Vector3 P_0, Vector3 P_1, float P_2, float P_3, Transform P_4, Transform P_5, out Vector3 P_6, bool P_7 = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (M2097(P_0, P_1, P_4, P_5))
		{
			P_6 = P_1;
			return true;
		}
		Vector3 val = P_1 + Vector3.up * P_3;
		if (M2097(P_0, val, P_4, P_5))
		{
			P_6 = val;
			return true;
		}
		if (P_7)
		{
			Vector3 val2 = P_1 - P_0;
			Vector3 val3 = ((val2.sqrMagnitude > 0.001f) ? Vector3.Cross(Vector3.up, val2.normalized) : Vector3.right);
			val3 = ((val3.sqrMagnitude > 0.001f) ? val3.normalized : Vector3.right);
			Vector3 val4 = P_1 + val3 * P_2;
			if (M2097(P_0, val4, P_4, P_5))
			{
				P_6 = val4;
				return true;
			}
			Vector3 val5 = P_1 - val3 * P_2;
			if (M2097(P_0, val5, P_4, P_5))
			{
				P_6 = val5;
				return true;
			}
		}
		P_6 = P_1;
		return false;
	}

	private bool M2095(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Transform P_4, out Vector3 P_5, out bool P_6, Transform P_7 = null, bool P_8 = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((P_1 != Vector3.zero) ? P_1 : P_0);
		if (M2094(val, P_2, 0.085f, 0.085f, P_4, P_7, out P_5, P_8))
		{
			P_6 = true;
			return true;
		}
		if (M2094(val, P_3, 0.13f, 0.1f, P_4, P_7, out P_5, P_8))
		{
			P_6 = false;
			return true;
		}
		if (WorldState.InSingleplayerWorld && !config.SilentAimVisibleOnly && config.Wallbang)
		{
			Vector3 val2 = P_2 - val;
			float magnitude = val2.magnitude;
			P_5 = P_2;
			P_6 = true;
			if (magnitude < 0.4f)
			{
				return true;
			}
			Vector3 val3 = val2 / magnitude;
			RaycastHit val4 = default;
			if (Physics.Linecast(val, P_2, out val4, F1685, (QueryTriggerInteraction)1))
			{
				RaycastHit val5 = default;
				if (Physics.Linecast(P_2, val4.point - val3 * 0.06f, out val5, F1685, (QueryTriggerInteraction)1))
				{
					return Vector3.Distance(val4.point, val5.point) <= Mathf.Clamp(config.WallbangThickness, 1f, 18f);
				}
				return true;
			}
			return true;
		}
		P_5 = Vector3.zero;
		P_6 = true;
		return false;
	}

	private static bool M2096(Transform P_0, Transform P_1, Transform P_2, Transform P_3, Transform P_4)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return true;
		}
		if ((Object)(object)P_1 != (Object)null && ((Object)(object)P_0 == (Object)(object)P_1 || P_0.IsChildOf(P_1)))
		{
			return true;
		}
		if ((Object)(object)P_2 != (Object)null && ((Object)(object)P_0 == (Object)(object)P_2 || P_0.IsChildOf(P_2)))
		{
			return true;
		}
		if ((Object)(object)P_3 != (Object)null && ((Object)(object)P_0 == (Object)(object)P_3 || P_0.IsChildOf(P_3)))
		{
			return true;
		}
		if ((Object)(object)P_4 != (Object)null && ((Object)(object)P_0 == (Object)(object)P_4 || P_0.IsChildOf(P_4)))
		{
			return true;
		}
		return false;
	}

	private static bool M2097(Vector3 P_0, Vector3 P_1, Transform P_2, Transform P_3 = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = P_1 - P_0;
		float magnitude = val.magnitude;
		if (magnitude < 0.15f)
		{
			return true;
		}
		RaycastHit val2 = default;
		if (!Physics.Linecast(P_0, P_1, out val2, F1685, (QueryTriggerInteraction)1))
		{
			return true;
		}
		Player localPlayer = Player.LocalPlayer;
		Transform val3 = ((localPlayer != null) ? ((Component)localPlayer).transform : null);
		object obj;
		if (localPlayer == null)
		{
			obj = null;
		}
		else
		{
			PlayerMovement movement = localPlayer.movement;
			if (movement == null)
			{
				obj = null;
			}
			else
			{
				InteractableVehicle vehicle = movement.getVehicle();
				obj = ((vehicle != null) ? ((Component)vehicle).transform : null);
			}
		}
		Transform val4 = (Transform)obj;
		if (!M2096(val2.transform, val3, val4, P_2, P_3))
		{
			return false;
		}
		Vector3 val5 = val / magnitude;
		int num = Physics.RaycastNonAlloc(P_0, val5, F1686, magnitude, F1685, (QueryTriggerInteraction)1);
		for (int i = 0; i < num; i++)
		{
			if (!M2096(F1686[i].transform, val3, val4, P_2, P_3))
			{
				return false;
			}
		}
		if (num == F1686.Length)
		{
			RaycastHit[] array = Physics.RaycastAll(P_0, val5, magnitude, F1685, (QueryTriggerInteraction)1);
			for (int j = 0; j < array.Length; j++)
			{
				if (!M2096(array[j].transform, val3, val4, P_2, P_3))
				{
					return false;
				}
			}
		}
		return true;
	}

	private ELimb M2098(UseableGun P_0)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		uint num = M2059(P_0);
		float lastShotTime = GetLastShotTime(P_0);
		if ((num == 0 || num != F1640) && (!(lastShotTime > 0f) || !(Mathf.Abs(lastShotTime - F1641) < 0.001f)))
		{
			F1639 = ChooseAimLimb();
			F1640 = num;
			F1641 = ((lastShotTime > 0f) ? lastShotTime : Time.realtimeSinceStartup);
		}
		return F1639;
	}

	private ELimb M2099(BulletInfo P_0, UseableGun P_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 != null && F1637.TryGetValue(P_0, out var value))
		{
			return value;
		}
		ELimb val = M2098(P_1);
		if (P_0 != null)
		{
			F1637[P_0] = val;
			F1638.Enqueue(P_0);
			while (F1638.Count > 128)
			{
				BulletInfo key = F1638.Dequeue();
				F1637.Remove(key);
			}
		}
		return val;
	}

	public ELimb ChooseAimLimb()
	{
		if (config.SilentAimVisibleOnly && F1643)
		{
			return (ELimb)12;
		}
		if (config.SilentAimBone != 0)
		{
			if (config.SilentAimBone != 1)
			{
				if (UnityEngine.Random.Range(0f, 100f) <= config.SilentAimHeadshotRate)
				{
					return (ELimb)13;
				}
				return (ELimb)12;
			}
			return (ELimb)12;
		}
		return (ELimb)13;
	}

	public Vector3 GetLockedAimPosition(ELimb P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)P_0 == 13;
		Vector3 val;
		if ((Object)(object)LockedZombie != (Object)null)
		{
			val = M2089(LockedZombie, flag);
		}
		else if ((Object)(object)LockedAnimal != (Object)null)
		{
			val = M2091(LockedAnimal, flag);
		}
		else
		{
			val = ((!((Object)(object)LockedPlayer != (Object)null)) ? LockedWorldPoint : M2086(LockedPlayer, flag));
		}
		if (config.SilentAimVisibleOnly && F1644.sqrMagnitude > 0.0001f)
		{
			val += F1644;
		}
		return val;
	}

	private void M2102(BulletInfo P_0)
	{
		if (P_0 != null && F1631.Add(P_0))
		{
			F1632.Enqueue(P_0);
			while (F1632.Count > 512)
			{
				BulletInfo item = F1632.Dequeue();
				F1631.Remove(item);
			}
		}
	}

	private void OnBulletSpawned(UseableGun P_0, BulletInfo P_1)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || P_1 == null || (Object)(object)((PlayerCaller)P_0).player != (Object)(object)Player.LocalPlayer || !CanSilentAim())
		{
			return;
		}
		Camera instance = MainCamera.instance;
		float lastShotTime = GetLastShotTime(P_0);
		uint num = M2059(P_0);
		if (P_1.pellet != 0)
		{
			bool num2;
			if (num == 0)
			{
				if (Time.frameCount != F1613)
				{
					goto IL_0079;
				}
				num2 = lastShotTime != F1614;
			}
			else
			{
				num2 = num != F1612;
			}
			if (!num2)
			{
				goto IL_0103;
			}
		}
		goto IL_0079;
		IL_0103:
		if (F1615)
		{
			M2102(P_1);
			Vector3 val = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : ((PlayerCaller)P_0).player.look.aim.position);
			Vector3 val2 = (F1616 ? F1617 : (F1617 + Vector3.up * 1.4f + (((Object)(object)instance != (Object)null) ? (((Component)instance).transform.right * 0.9f) : Vector3.right)));
			Vector3 val3 = val2 - val;
			float magnitude = val3.magnitude;
			if (!(magnitude < 0.05f))
			{
				val3 /= magnitude;
				P_1.origin = val;
				F1576?.SetValue(P_1, val3);
				float num3 = ((P_0.equippedGunAsset != null) ? Mathf.Max(900f, P_0.equippedGunAsset.muzzleVelocity) : 950f);
				F1577?.SetValue(P_1, val2 - val3 * 0.42f);
				F1578?.SetValue(P_1, val3 * num3);
				F1579?.SetValue(P_1, 0f);
			}
		}
		return;
		IL_0079:
		if ((Object)(object)instance != (Object)null)
		{
			RefreshTargets(instance, true);
		}
		F1612 = num;
		F1613 = Time.frameCount;
		F1614 = lastShotTime;
		if (!HasTarget)
		{
			F1615 = false;
			F1616 = false;
			return;
		}
		F1610 = num;
		F1611 = lastShotTime;
		F1609 = lastShotTime;
		F1615 = true;
		ELimb val4 = M2098(P_0);
		F1617 = GetLockedAimPosition(val4);
		F1616 = M2107(P_0, instance, val4, F1617);
		goto IL_0103;
	}

	private void OnBulletHit(UseableGun P_0, BulletInfo P_1, InputInfo P_2, ref bool P_3)
	{
		if (!P_3 || (Object)(object)P_0 == (Object)null || (Object)(object)((PlayerCaller)P_0).player != (Object)(object)Player.LocalPlayer || P_2 == null)
		{
			return;
		}
		if (P_1 != null && F1631.Contains(P_1))
		{
			P_3 = false;
		}
		else
		{
			if (!CanSilentAim())
			{
				return;
			}
			uint num = M2059(P_0);
			float lastShotTime = GetLastShotTime(P_0);
			if ((num != 0 && num == F1610) || (lastShotTime > 0f && lastShotTime == F1611))
			{
				if (P_1 != null)
				{
					M2102(P_1);
				}
				P_3 = false;
				return;
			}
			Camera instance = MainCamera.instance;
			if ((Object)(object)instance != (Object)null)
			{
				RefreshTargets(instance, true);
			}
			if (HasTarget)
			{
				P_3 = false;
				M2061(P_0);
				if (P_1 != null)
				{
					M2102(P_1);
				}
				F1610 = num;
				F1611 = lastShotTime;
				F1609 = lastShotTime;
				M2106(P_0, instance);
			}
		}
	}

	private void OnProjectileSpawned(UseableGun P_0, GameObject P_1)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null || (Object)(object)((PlayerCaller)P_0).player != (Object)(object)Player.LocalPlayer || !CanSilentAim())
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance != (Object)null)
		{
			RefreshTargets(instance, true);
		}
		if (!HasTarget)
		{
			return;
		}
		F1610 = M2059(P_0);
		F1611 = GetLastShotTime(P_0);
		F1609 = F1611;
		if (config.SilentAimHitChance < 99.9f && UnityEngine.Random.Range(0f, 100f) > config.SilentAimHitChance)
		{
			return;
		}
		ELimb val = ChooseAimLimb();
		Vector3 lockedAimPosition = GetLockedAimPosition(val);
		Vector3 position = P_1.transform.position;
		Vector3 val2 = lockedAimPosition - position;
		Vector3 normalized = val2.normalized;
		if (!(normalized.sqrMagnitude < 0.01f))
		{
			P_1.transform.rotation = Quaternion.LookRotation(normalized);
			Rigidbody val3 = default;
			if (P_1.TryGetComponent<Rigidbody>(out val3))
			{
				val2 = val3.velocity;
				float num = Mathf.Max(val2.magnitude, 75f);
				val3.velocity = normalized * num;
				val3.useGravity = false;
			}
		}
	}

	private bool M2106(UseableGun P_0, Camera P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ELimb val = ChooseAimLimb();
		Vector3 lockedAimPosition = GetLockedAimPosition(val);
		return M2107(P_0, P_1, val, lockedAimPosition);
	}

	private bool M2107(UseableGun P_0, Camera P_1, ELimb P_2, Vector3 P_3)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Invalid comparison between Unknown and I4
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Invalid comparison between Unknown and I4
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Invalid comparison between Unknown and I4
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Invalid comparison between Unknown and I4
		if (!WorldState.InSingleplayerWorld)
		{
			return false;
		}
		ItemGunAsset equippedGunAsset = P_0.equippedGunAsset;
		if (equippedGunAsset == null)
		{
			return false;
		}
		Vector3 val = (((Object)(object)P_1 != (Object)null) ? ((Component)P_1).transform.position : ((PlayerCaller)P_0).player.look.aim.position);
		if (config.SilentAimHitChance < 99.9f && UnityEngine.Random.Range(0f, 100f) > config.SilentAimHitChance)
		{
			Vector3 val2 = val + (((Object)(object)P_1 != (Object)null) ? ((Component)P_1).transform.forward : Vector3.forward) * 45f;
			weaponModule.OnHit(val, val2, false, false);
			return false;
		}
		Vector3 val3 = P_3 - val;
		float magnitude = val3.magnitude;
		float num = Mathf.Max(((ItemWeaponAsset)equippedGunAsset).range, config.SilentAimMaxDistance) + 4f;
		if (magnitude > num && !config.ExtendedRange)
		{
			return false;
		}
		Vector3 val4 = ((magnitude > 0.01f) ? (val3 / magnitude) : Vector3.forward);
		int num2 = 1;
		ItemMagazineAsset val5 = null;
		ItemBarrelAsset val6 = null;
		object obj = F1564?.GetValue(P_0);
		Attachments val7 = (Attachments)((obj is Attachments) ? obj : null);
		if (val7 != null)
		{
			val5 = val7.magazineAsset;
			val6 = val7.barrelAsset;
		}
		if (val5 == null || val6 == null)
		{
			object obj2 = F1565?.GetValue(P_0);
			Attachments val8 = (Attachments)((obj2 is Attachments) ? obj2 : null);
			if (val8 != null)
			{
				if (val5 == null)
				{
					val5 = val8.magazineAsset;
				}
				if (val6 == null)
				{
					val6 = val8.barrelAsset;
				}
			}
		}
		Player player = ((PlayerCaller)P_0).player;
		object obj3;
		if (player == null)
		{
			obj3 = null;
		}
		else
		{
			PlayerEquipment equipment = player.equipment;
			obj3 = ((equipment != null) ? equipment.state : null);
		}
		byte[] array = (byte[])obj3;
		if (array != null)
		{
			if (val6 == null && array.Length >= 8)
			{
				ushort num3 = BitConverter.ToUInt16(array, 6);
				if (num3 != 0)
				{
					Asset val9 = Assets.find((EAssetType)1, num3);
					val6 = (ItemBarrelAsset)(object)((val9 is ItemBarrelAsset) ? val9 : null);
				}
			}
			if (val5 == null && array.Length >= 10)
			{
				ushort num4 = BitConverter.ToUInt16(array, 8);
				if (num4 != 0)
				{
					Asset val10 = Assets.find((EAssetType)1, num4);
					val5 = (ItemMagazineAsset)(object)((val10 is ItemMagazineAsset) ? val10 : null);
				}
			}
		}
		if (val5 != null && val5.pellets > 1)
		{
			num2 = val5.pellets;
		}
		float num5 = 1f;
		if (!config.InfiniteDurability)
		{
			Player player2 = ((PlayerCaller)P_0).player;
			if ((Object)(object)((player2 != null) ? player2.equipment : null) != (Object)null && ((PlayerCaller)P_0).player.equipment.quality < 50)
			{
				num5 = 0.5f + 0.5f * ((float)(int)((PlayerCaller)P_0).player.equipment.quality / 50f);
			}
		}
		float num6 = ((val6 != null && ((ItemCaliberAsset)val6).ballisticDamageMultiplier > 0.01f) ? ((ItemCaliberAsset)val6).ballisticDamageMultiplier : 1f);
		float num7 = num5 * num6;
		float num8 = 1f;
		float num9 = ((ItemWeaponAsset)equippedGunAsset).range * equippedGunAsset.damageFalloffRange;
		float num10 = ((ItemWeaponAsset)equippedGunAsset).range * equippedGunAsset.damageFalloffMaxRange;
		if (!config.ExtendedRange && !config.NoBulletDrop && magnitude > num9 && num10 > num9)
		{
			float num11 = Mathf.Clamp01((magnitude - num9) / (num10 - num9));
			num8 = Mathf.Lerp(1f, equippedGunAsset.damageFalloffMultiplier, num11);
		}
		ERagdollEffect ragdollEffect = (ERagdollEffect)((config.RagdollEffectIndex > 0 && config.RagdollEffectIndex < WeaponTools.RagdollEffects.Length) ? ((int)WeaponTools.RagdollEffects[config.RagdollEffectIndex].fx) : 0);
		Vector3 val11 = (((Object)(object)P_1 != (Object)null) ? (val + ((Component)P_1).transform.right * 0.16f - ((Component)P_1).transform.up * 0.12f) : val);
		bool result = false;
		EPlayerKill val13 = default;
		uint num13 = default;
		if ((Object)(object)LockedZombie != (Object)null && !LockedZombie.isDead)
		{
			float num12 = ((ItemWeaponAsset)equippedGunAsset).zombieDamageMultiplier.multiply(P_2);
			if (equippedGunAsset.instakillHeadshots && (int)P_2 == 13 && !LockedZombie.isMega && !LockedZombie.isBoss)
			{
				num12 = Mathf.Max(num12, 65000f);
			}
			DamageZombieParameters val12 = new DamageZombieParameters(LockedZombie, val4, num12);
			val12.times = num7 * num8 * (float)num2;
			val12.limb = P_2;
			val12.allowBackstab = true;
			val12.respectArmor = true;
			val12.applyGlobalArmorMultiplier = true;
			val12.zombieStunOverride = ((ItemWeaponAsset)equippedGunAsset).zombieStunOverride;
			val12.ragdollEffect = ragdollEffect;
			val12.RagdollForceMultiplier = ((ItemWeaponAsset)equippedGunAsset).ZombieRagdollForceMultiplier;
			val12.AlertPosition = ((Component)((PlayerCaller)P_0).player).transform.position;
			val12.instigator = ((PlayerCaller)P_0).player;
			DamageTool.damageZombie(val12, out val13, out num13);
			weaponModule.SpawnExplosiveBullet(P_3);
			weaponModule.OnHit(val11, P_3, true, (int)P_2 == 13);
			result = true;
		}
		else if ((Object)(object)LockedAnimal != (Object)null && !LockedAnimal.isDead)
		{
			float num14 = ((ItemWeaponAsset)equippedGunAsset).animalDamageMultiplier.multiply(P_2);
			DamageAnimalParameters val14 = new DamageAnimalParameters(LockedAnimal, val4, num14);
			val14.times = num7 * num8 * (float)num2;
			val14.limb = P_2;
			val14.applyGlobalArmorMultiplier = true;
			val14.ragdollEffect = ragdollEffect;
			val14.AlertPosition = ((Component)((PlayerCaller)P_0).player).transform.position;
			val14.instigator = ((PlayerCaller)P_0).player;
			DamageTool.damageAnimal(val14, out val13, out num13);
			weaponModule.SpawnExplosiveBullet(P_3);
			weaponModule.OnHit(val11, P_3, true, (int)P_2 == 13);
			result = true;
		}
		else if ((Object)(object)LockedPlayer != (Object)null && (Object)(object)LockedPlayer.life != (Object)null && !LockedPlayer.life.isDead)
		{
			float damage = ((ItemWeaponAsset)equippedGunAsset).playerDamageMultiplier.multiply(P_2);
			DamagePlayerParameters val15 = new DamagePlayerParameters(LockedPlayer);
			val15.cause = (EDeathCause)6;
			val15.limb = P_2;
			val15.killer = Provider.client;
			val15.direction = val4;
			val15.damage = damage;
			val15.times = num7 * num8 * (float)num2;
			val15.respectArmor = true;
			val15.applyGlobalArmorMultiplier = true;
			val15.trackKill = true;
			val15.ragdollEffect = ragdollEffect;
			DamageTool.damagePlayer(val15, out val13);
			weaponModule.SpawnExplosiveBullet(P_3);
			weaponModule.OnHit(val11, P_3, true, (int)P_2 == 13);
			result = true;
		}
		return result;
	}

	private static float GetLastShotTime(UseableGun P_0)
	{
		if ((Object)(object)P_0 == (Object)null || F1551 == null)
		{
			return 0f;
		}
		try
		{
			return (float)F1551.GetValue(P_0);
		}
		catch
		{
			return 0f;
		}
	}

	[CompilerGenerated]
	private int M2109(T0163 P_0, T0163 P_1)
	{
		return M2092(P_0.Cand, P_1.Cand);
	}

	[CompilerGenerated]
	private int M2110(T0163 P_0, T0163 P_1)
	{
		return M2092(P_0.Cand, P_1.Cand);
	}
}
