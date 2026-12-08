using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Provider;
using SDG.Unturned;
using UnityEngine;

public sealed class SkinCatalog
{
	public enum T0169
	{
		F1779,
		F1780,
		F1781,
		F1782,
		F1783,
		F1784,
		F1785,
		F1786,
		F1787,
		F1788
	}

	public sealed class T0170
	{
		public int F1789;

		public string F1790;

		public string F1791;

		public string F1792;

		public Guid F1793;

		public ushort F1794;

		public string F1795;

		public ushort F1796;

		public ushort F1797;

		public EQuality F1798;

		public int F1799;

		public T0169 F1800;

		public bool F1801;

		public bool F1802;

		public bool F1803;

		public bool F1804;

		public bool F1805;

		public Color F1806;
	}

	public sealed class T0171
	{
		public ushort F1807;

		public string F1808;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0172
	{
		public static readonly T0172 _003C_003E9 = new T0172();

		public static Comparison<MythicAsset> _003C_003E9__104_1;

		public static Comparison<T0170> _003C_003E9__104_0;

		internal int M2164(MythicAsset P_0, MythicAsset P_1)
		{
			return ((Asset)P_0).id.CompareTo(((Asset)P_1).id);
		}

		internal int M2165(T0170 P_0, T0170 P_1)
		{
			int num = string.Compare(P_0.F1790, P_1.F1790, StringComparison.OrdinalIgnoreCase);
			if (num == 0)
			{
				return P_0.F1789.CompareTo(P_1.F1789);
			}
			return num;
		}
	}

	public const int F1689 = 7;

	public static readonly string[] F1690 = new string[10] { "Weapons", "Hats", "Masks", "Glasses", "Shirts", "Vests", "Backpacks", "Pants", "Vehicles", "Bundles" };

	public static readonly string[] F1691 = new string[7] { "Hat", "Mask", "Glasses", "Shirt", "Vest", "Backpack", "Pants" };

	public static readonly string[] F1692 = new string[4] { "All", "Held Match", "Guns", "Melee & Gear" };

	public static readonly string[] F1693 = new string[10] { "All", "Common", "Uncom", "Gold", "Rare", "Epic", "Leg", "Myth", "Prem", "Ach" };

	private readonly CheatConfig F1694;

	private readonly List<T0170> F1695 = new List<T0170>(16500);

	private readonly List<T0170> F1696 = new List<T0170>(2048);

	private readonly Dictionary<int, T0170> F1697 = new Dictionary<int, T0170>(16500);

	private readonly List<T0171> F1698 = new List<T0171>(96);

	private readonly Dictionary<int, Texture2D> F1699 = new Dictionary<int, Texture2D>(384);

	private readonly Queue<int> F1700 = new Queue<int>(384);

	private int F1701;

	private int F1702 = -1;

	private bool F1703;

	private bool F1704 = true;

	public int F1705;

	public int F1706;

	public int F1707;

	public bool F1708;

	public bool F1709;

	public string F1710 = "";

	public int F1711;

	public int F1712;

	public int F1713;

	public readonly List<T0170> F1714 = new List<T0170>(32);

	private int F1715 = -1;

	private int F1716 = -1;

	private int F1717 = -1;

	private bool F1718;

	private bool F1719;

	private string F1720;

	private ushort F1721;

	private bool F1722;

	private PropertyInfo F1723;

	private MethodInfo F1724;

	private FieldInfo F1725;

	private FieldInfo F1726;

	private FieldInfo F1727;

	private FieldInfo F1728;

	private FieldInfo F1729;

	private FieldInfo F1730;

	private FieldInfo F1731;

	private FieldInfo F1732;

	private FieldInfo F1733;

	private FieldInfo F1734;

	private FieldInfo F1735;

	private FieldInfo F1736;

	private FieldInfo F1737;

	private FieldInfo F1738;

	private FieldInfo F1739;

	private FieldInfo F1740;

	private FieldInfo F1741;

	private FieldInfo F1742;

	private FieldInfo F1743;

	private FieldInfo F1744;

	private FieldInfo F1745;

	private FieldInfo F1746;

	private FieldInfo F1747;

	private int F1748;

	private bool F1749;

	private int[] F1750 = new int[7];

	private int[] F1751;

	private string[] F1752;

	private string[] F1753;

	private Dictionary<ushort, int> F1754;

	private Dictionary<ushort, int> F1755;

	private Dictionary<Guid, int> F1756;

	private bool F1757;

	private bool F1758;

	private int F1759;

	private Transform F1760;

	private Transform F1761;

	private Transform F1762;

	private Transform F1763;

	private ushort F1764;

	private int F1765 = -1;

	private ushort F1766;

	private int F1767;

	private ushort F1768;

	private readonly List<Material> F1769 = new List<Material>(16);

	private readonly List<MythicalEffectController> F1770 = new List<MythicalEffectController>(16);

	private readonly List<Transform> F1771 = new List<Transform>(8);

	private InteractableVehicle F1772;

	private ushort F1773;

	private ushort F1774;

	private bool F1775;

	private float F1776;

	public string F1777 = "";

	[CompilerGenerated]
	private int F1778;

	public IReadOnlyList<T0170> Filtered => F1696;

	public IReadOnlyList<T0171> Mythics => F1698;

	public int TotalCatalogCount => F1695.Count;

	public int BaseCatalogCount
	{
		[CompilerGenerated]
		get
		{
			return F1778;
		}
		[CompilerGenerated]
		private set
		{
			F1778 = value;
		}
	}

	public SkinCatalog(CheatConfig P_0)
	{
		F1694 = P_0;
	}

	private void M2111()
	{
		if (F1722)
		{
			return;
		}
		F1722 = true;
		try
		{
			F1723 = typeof(TempSteamworksEconomy).GetProperty("econInfo", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1724 = typeof(TempSteamworksEconomy).GetMethod("GetBundleContents", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1725 = typeof(PlayerClothing).GetField("<isSkinned>k__BackingField", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? typeof(PlayerClothing).GetField("isSkinned", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			Type typeFromHandle = typeof(PlayerEquipment);
			F1726 = typeFromHandle.GetField("useableSkin", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1727 = typeFromHandle.GetField("_firstModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1728 = typeFromHandle.GetField("_thirdModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1729 = typeFromHandle.GetField("_characterModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1730 = typeFromHandle.GetField("tempFirstMesh", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1731 = typeFromHandle.GetField("tempThirdMesh", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1732 = typeFromHandle.GetField("tempCharacterMesh", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1733 = typeFromHandle.GetField("tempFirstMaterial", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1734 = typeFromHandle.GetField("tempThirdMaterial", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1735 = typeFromHandle.GetField("tempCharacterMaterial", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1736 = typeFromHandle.GetField("firstMythic", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1737 = typeFromHandle.GetField("thirdMythic", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1738 = typeFromHandle.GetField("characterMythic", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1739 = typeFromHandle.GetField("firstSkinned", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1740 = typeFromHandle.GetField("thirdSkinned", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1741 = typeFromHandle.GetField("characterSkinned", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			Type typeFromHandle2 = typeof(HumanClothes);
			F1742 = typeFromHandle2.GetField("hatModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1743 = typeFromHandle2.GetField("maskModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1744 = typeFromHandle2.GetField("glassesModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1745 = typeFromHandle2.GetField("backpackModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1746 = typeFromHandle2.GetField("vestModel", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			F1747 = typeof(SteamPlayer).GetField("vehicleGuidToSkinItemDefId", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}
		catch
		{
		}
	}

	public void M2112()
	{
		if (F1703)
		{
			return;
		}
		M2111();
		F1695.Clear();
		F1697.Clear();
		F1698.Clear();
		BaseCatalogCount = 0;
		Dictionary<int, UnturnedEconInfo> dictionary = null;
		try
		{
			if (F1723 != null)
			{
				dictionary = F1723.GetValue(null, null) as Dictionary<int, UnturnedEconInfo>;
			}
		}
		catch
		{
			dictionary = null;
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			string text = M2113();
			if (!string.IsNullOrEmpty(text))
			{
				dictionary = M2114(text);
			}
		}
		F1698.Add(new T0171
		{
			F1807 = 0,
			F1808 = "Default (None)"
		});
		try
		{
			List<MythicAsset> list = new List<MythicAsset>(96);
			Assets.find<MythicAsset>(list);
			list.Sort((MythicAsset P_0, MythicAsset P_1) => ((Asset)P_0).id.CompareTo(((Asset)P_1).id));
			for (int num = 0; num < list.Count; num++)
			{
				MythicAsset val = list[num];
				if (val != null && ((Asset)val).id != 0)
				{
					string arg = ((!string.IsNullOrEmpty(val.particleTagName)) ? val.particleTagName : ((Asset)val).name);
					F1698.Add(new T0171
					{
						F1807 = ((Asset)val).id,
						F1808 = $"#{((Asset)val).id} {arg}"
					});
				}
			}
		}
		catch
		{
		}
		if (dictionary != null)
		{
			foreach (UnturnedEconInfo value in dictionary.Values)
			{
				if (value == null)
				{
					continue;
				}
				T0170 t = M2115(value, true);
				if (t != null)
				{
					F1695.Add(t);
					F1697[t.F1789] = t;
					if (t.F1797 == 0 && !t.F1804)
					{
						BaseCatalogCount++;
					}
				}
			}
		}
		F1695.Sort((T0170 P_0, T0170 P_1) =>
		{
			int num2 = string.Compare(P_0.F1790, P_1.F1790, StringComparison.OrdinalIgnoreCase);
			return (num2 == 0) ? P_0.F1789.CompareTo(P_1.F1789) : num2;
		});
		F1703 = true;
		F1704 = true;
	}

	private static string M2113()
	{
		string[] array = new string[3]
		{
			Path.Combine(Application.dataPath ?? "", "..", "EconInfo.bin"),
			Path.Combine(Directory.GetCurrentDirectory(), "EconInfo.bin"),
			"C:\\Program Files (x86)\\Steam\\steamapps\\common\\Unturned\\EconInfo.bin"
		};
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				string fullPath = Path.GetFullPath(array[i]);
				if (File.Exists(fullPath))
				{
					return fullPath;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static Dictionary<int, UnturnedEconInfo> M2114(string P_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		Dictionary<int, UnturnedEconInfo> dictionary = new Dictionary<int, UnturnedEconInfo>(16384);
		using FileStream input = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		int num = binaryReader.ReadInt32();
		if (num > 3)
		{
			return dictionary;
		}
		int num2 = binaryReader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			int qualityRaw = binaryReader.ReadInt32();
			UnturnedEconInfo val = new UnturnedEconInfo
			{
				name = binaryReader.ReadString(),
				display_type = binaryReader.ReadString(),
				description = binaryReader.ReadString(),
				name_color = binaryReader.ReadString(),
				itemdefid = binaryReader.ReadInt32(),
				marketable = binaryReader.ReadBoolean(),
				scraps = binaryReader.ReadInt32(),
				target_game_asset_guid = new Guid(binaryReader.ReadBytes(16)),
				item_skin = binaryReader.ReadInt32(),
				item_effect = binaryReader.ReadInt32(),
				econ_type = binaryReader.ReadInt32()
			};
			System.Reflection.FieldInfo qualityField = typeof(UnturnedEconInfo).GetField("quality", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (qualityField != null)
			{
				qualityField.SetValue(val, Enum.ToObject(qualityField.FieldType, qualityRaw));
			}
			if (num >= 2)
			{
				val.creationTimeUtc = DateTime.FromBinary(binaryReader.ReadInt64());
			}
			val.isEligibleForPromotion = num < 3 || binaryReader.ReadBoolean();
			dictionary[val.itemdefid] = val;
		}
		return dictionary;
	}

	public static T0170 M2115(UnturnedEconInfo P_0, bool P_1)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return null;
		}
		bool flag = P_0.econ_type == 8;
		bool flag2 = P_0.econ_type == 22;
		bool flag3 = P_0.econ_type == 13 || P_0.econ_type == 9;
		if (!flag && !flag2 && !flag3)
		{
			return null;
		}
		string text = P_0.name ?? "";
		string text2 = P_0.display_type ?? "";
		bool f = false;
		bool f2 = false;
		bool f3 = false;
		bool f4 = flag3;
		bool f5 = flag3;
		ushort f6 = 0;
		string text3 = "";
		T0169 f7;
		if (flag3)
		{
			f7 = T0169.F1788;
		}
		else if (flag2)
		{
			f2 = true;
			ItemAsset val = ((P_1 && P_0.target_game_asset_guid != Guid.Empty) ? M2116(P_0.target_game_asset_guid) : null);
			if (val != null)
			{
				f5 = true;
				f6 = ((Asset)val).id;
				text3 = val.itemName ?? "";
				f7 = M2118(val.type, text2);
			}
			else
			{
				f7 = M2119(text2);
			}
		}
		else
		{
			ItemAsset val2 = null;
			VehicleAsset val3 = null;
			if (P_1 && P_0.target_game_asset_guid != Guid.Empty)
			{
				val2 = M2116(P_0.target_game_asset_guid);
				if (val2 == null)
				{
					val3 = M2117(P_0.target_game_asset_guid);
				}
			}
			if (val3 != null)
			{
				f5 = true;
				f3 = true;
				f6 = ((Asset)val3).id;
				text3 = val3.vehicleName ?? ((Asset)val3).name ?? "";
				f7 = T0169.F1787;
			}
			else if (val2 != null)
			{
				f5 = true;
				f6 = ((Asset)val2).id;
				text3 = val2.itemName ?? "";
				f = (int)val2.type == 7;
				f7 = T0169.F1779;
			}
			else if (M2120(text2))
			{
				f3 = true;
				f7 = T0169.F1787;
			}
			else
			{
				f7 = T0169.F1779;
				f = M2121(text2);
			}
		}
		if (string.IsNullOrEmpty(text3))
		{
			text3 = M2122(text2);
		}
		Color f8 = M2126((EQuality)Convert.ToInt32(P_0.quality), P_0.name_color);
		T0170 t = new T0170();
		t.F1789 = P_0.itemdefid;
		t.F1790 = text;
		t.F1791 = text2;
		t.F1792 = (text + " " + text2 + " " + text3 + " " + P_0.itemdefid).ToLowerInvariant();
		t.F1793 = P_0.target_game_asset_guid;
		t.F1794 = f6;
		t.F1795 = text3;
		t.F1796 = (ushort)((P_0.item_skin > 0) ? ((ushort)Math.Min(65535, P_0.item_skin)) : 0);
		t.F1797 = (ushort)((P_0.item_effect > 0) ? ((ushort)Math.Min(65535, P_0.item_effect)) : 0);
		t.F1798 = (EQuality)Convert.ToInt32(P_0.quality);
		t.F1799 = P_0.econ_type;
		t.F1800 = f7;
		t.F1801 = f;
		t.F1802 = f2;
		t.F1803 = f3;
		t.F1804 = f4;
		t.F1805 = f5;
		t.F1806 = f8;
		return t;
	}

	private static ItemAsset M2116(Guid P_0)
	{
		try
		{
			return Assets.find<ItemAsset>(P_0);
		}
		catch
		{
			return null;
		}
	}

	private static VehicleAsset M2117(Guid P_0)
	{
		try
		{
			return VehicleTool.FindVehicleByGuidAndHandleRedirects(P_0);
		}
		catch
		{
			return null;
		}
	}

	private static T0169 M2118(EItemType P_0, string P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		return (int)P_0 switch
		{
			0 => T0169.F1780, 
			3 => T0169.F1781, 
			6 => T0169.F1782, 
			2 => T0169.F1783, 
			5 => T0169.F1784, 
			4 => T0169.F1785, 
			1 => T0169.F1786, 
			_ => M2119(P_1), 
		};
	}

	private static T0169 M2119(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return T0169.F1780;
		}
		if (P_0.IndexOf("Hat", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1780;
		}
		if (P_0.IndexOf("Mask", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1781;
		}
		if (P_0.IndexOf("Glasses", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1782;
		}
		if (P_0.IndexOf("Shirt", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1783;
		}
		if (P_0.IndexOf("Vest", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1784;
		}
		if (P_0.IndexOf("Backpack", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1785;
		}
		if (P_0.IndexOf("Pants", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return T0169.F1786;
		}
		return T0169.F1780;
	}

	private static bool M2120(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Sedan", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("APC", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Jeep", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Humvee", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Car ", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Vehicle", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Truck", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Helicopter", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool M2121(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return true;
		}
		if (P_0.IndexOf("Axe", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Knife", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Katana", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Bat ", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Pickaxe", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Chainsaw", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Canned", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Club", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Stick", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Cue", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Baton", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Detonator", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Calling Card", StringComparison.OrdinalIgnoreCase) < 0;
		}
		return false;
	}

	private static string M2122(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "";
		}
		string text = P_0;
		int num = text.IndexOf("Workshop ", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			text = text.Substring(num + 9);
		}
		else
		{
			string[] array = new string[9] { "Common ", "Uncommon ", "Gold ", "Rare ", "Epic ", "Legendary ", "Mythical ", "Premium ", "Achievement " };
			for (int i = 0; i < array.Length; i++)
			{
				if (text.StartsWith(array[i], StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(array[i].Length);
					break;
				}
			}
		}
		if (text.EndsWith(" Skin", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 5);
		}
		return text.Trim();
	}

	private static bool M2123(string P_0, out Color P_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		P_1 = Color.white;
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		int num = ((P_0[0] == '#') ? 1 : 0);
		int num2 = P_0.Length - num;
		if (num2 != 6 && num2 != 8)
		{
			return false;
		}
		if (!M2124(P_0, num, out var b) || !M2124(P_0, num + 2, out var b2) || !M2124(P_0, num + 4, out var b3))
		{
			return false;
		}
		byte b4 = byte.MaxValue;
		if (num2 == 8 && !M2124(P_0, num + 6, out b4))
		{
			return false;
		}
		P_1 = new Color((float)(int)b / 255f, (float)(int)b2 / 255f, (float)(int)b3 / 255f, (float)(int)b4 / 255f);
		return true;
	}

	private static bool M2124(string P_0, int P_1, out byte P_2)
	{
		P_2 = 0;
		int num = M2125(P_0[P_1]);
		int num2 = M2125(P_0[P_1 + 1]);
		if (num < 0 || num2 < 0)
		{
			return false;
		}
		P_2 = (byte)((num << 4) | num2);
		return true;
	}

	private static int M2125(char P_0)
	{
		if (P_0 >= '0' && P_0 <= '9')
		{
			return P_0 - 48;
		}
		if (P_0 >= 'a' && P_0 <= 'f')
		{
			return P_0 - 97 + 10;
		}
		if (P_0 >= 'A' && P_0 <= 'F')
		{
			return P_0 - 65 + 10;
		}
		return -1;
	}

	private static Color M2126(EQuality P_0, string P_1)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (M2123(P_1, out var result))
		{
			return result;
		}
		return ((int)P_0 - 1) switch
		{
			0 => new Color(0.75f, 0.78f, 0.82f), 
			1 => new Color(0.28f, 0.8f, 0.42f), 
			2 => new Color(0.95f, 0.78f, 0.25f), 
			3 => new Color(0.32f, 0.56f, 0.96f), 
			4 => new Color(0.66f, 0.34f, 0.96f), 
			5 => new Color(0.92f, 0.28f, 0.62f), 
			6 => new Color(0.95f, 0.26f, 0.26f), 
			7 => new Color(0.28f, 0.85f, 0.92f), 
			8 => new Color(0.55f, 0.88f, 0.34f), 
			_ => Color.white, 
		};
	}

	public T0170 M2127(int P_0)
	{
		M2112();
		F1697.TryGetValue(P_0, out var value);
		return value;
	}

	public Texture2D M2128(int P_0)
	{
		if (P_0 <= 0)
		{
			return null;
		}
		if (F1699.TryGetValue(P_0, out var value))
		{
			return value;
		}
		int frameCount = Time.frameCount;
		if (frameCount != F1702)
		{
			F1702 = frameCount;
			F1701 = 0;
		}
		if (F1701 >= 6)
		{
			return null;
		}
		F1701++;
		Texture2D val = null;
		try
		{
			IProvider provider = Provider.provider;
			if (((provider != null) ? provider.economyService : null) != null)
			{
				val = Provider.provider.economyService.LoadItemIcon(P_0);
			}
		}
		catch
		{
			val = null;
		}
		if (F1700.Count >= 320)
		{
			int key = F1700.Dequeue();
			F1699.Remove(key);
		}
		F1699[P_0] = val;
		F1700.Enqueue(P_0);
		return val;
	}

	public void M2129()
	{
		F1704 = true;
	}

	public void M2130()
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Invalid comparison between Unknown and I4
		M2112();
		object obj;
		if (!((Object)(object)Player.LocalPlayer != (Object)null))
		{
			obj = null;
		}
		else
		{
			PlayerEquipment equipment = Player.LocalPlayer.equipment;
			obj = ((equipment != null) ? equipment.asset : null);
		}
		ItemAsset val = (ItemAsset)obj;
		ushort num = 0;
		if (val != null)
		{
			num = ((val.sharedSkinLookupID != ((Asset)val).id) ? val.sharedSkinLookupID : ((Asset)val).id);
		}
		string text = (F1710 ?? "").Trim().ToLowerInvariant();
		bool flag = F1705 == 0 && F1706 == 1;
		if (!F1704 && F1715 == F1705 && F1716 == F1706 && F1717 == F1707 && F1718 == F1708 && F1719 == F1709 && string.Equals(F1720, text, StringComparison.Ordinal) && (!flag || F1721 == num))
		{
			return;
		}
		F1704 = false;
		F1715 = F1705;
		F1716 = F1706;
		F1717 = F1707;
		F1718 = F1708;
		F1719 = F1709;
		F1720 = text;
		F1721 = num;
		F1696.Clear();
		T0169 t = (T0169)Mathf.Clamp(F1705, 0, F1690.Length - 1);
		bool flag2 = F1707 == 7;
		HashSet<string> hashSet = ((!F1708 && !flag2) ? new HashSet<string>(StringComparer.OrdinalIgnoreCase) : null);
		for (int i = 0; i < F1695.Count; i++)
		{
			T0170 t2 = F1695[i];
			if (t2.F1800 != t || (F1709 && !t2.F1805) || (F1707 > 0 && (int)t2.F1798 != F1707) || (!F1708 && !flag2 && t2.F1797 != 0))
			{
				continue;
			}
			if (t == T0169.F1779)
			{
				if (F1706 == 1)
				{
					if (val == null || (t2.F1793 != ((Asset)val).GUID && t2.F1794 != num && t2.F1794 != ((Asset)val).id))
					{
						continue;
					}
				}
				else if ((F1706 == 2 && !t2.F1801) || (F1706 == 3 && t2.F1801))
				{
					continue;
				}
			}
			if (!string.IsNullOrEmpty(text) && t2.F1792.IndexOf(text, StringComparison.Ordinal) < 0)
			{
				continue;
			}
			if (hashSet != null && !t2.F1804)
			{
				string item = t2.F1800.ToString() + "|" + t2.F1793.ToString("N") + "|" + t2.F1796 + "|" + t2.F1790;
				if (!hashSet.Add(item))
				{
					continue;
				}
			}
			F1696.Add(t2);
		}
	}

	public void M2131(int P_0)
	{
		M2112();
		F1713 = P_0;
		F1714.Clear();
		if (P_0 <= 0 || F1724 == null)
		{
			return;
		}
		IProvider provider = Provider.provider;
		if (((provider != null) ? provider.economyService : null) == null)
		{
			return;
		}
		try
		{
			if (!(F1724.Invoke(Provider.provider.economyService, new object[1] { P_0 }) is List<int> list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (F1697.TryGetValue(list[i], out var value) && value != null)
				{
					F1714.Add(value);
				}
			}
		}
		catch
		{
		}
	}

	public ushort M2132()
	{
		if (F1698.Count == 0)
		{
			M2112();
		}
		int num = Mathf.Clamp(F1711, 0, Mathf.Max(0, F1698.Count - 1));
		if (num >= F1698.Count)
		{
			return 0;
		}
		return F1698[num].F1807;
	}

	public string M2133(T0170 P_0)
	{
		if (P_0 == null)
		{
			return "Invalid entry";
		}
		M2112();
		F1712 = P_0.F1789;
		if (P_0.F1804)
		{
			M2131(P_0.F1789);
			return $"Opened bundle ({F1714.Count} items)";
		}
		if (P_0.F1802)
		{
			int num = M2141(P_0.F1800);
			if (num < 0)
			{
				return "Unsupported slot";
			}
			if (!P_0.F1805 && WorldState.InWorld)
			{
				return "'" + P_0.F1790 + "' asset not loaded on this server/map";
			}
			M2140();
			F1694.SkinChangerEnabled = true;
			F1694.SkinClothItemDefIds[num] = P_0.F1789;
			ushort num2 = ((P_0.F1797 != 0) ? P_0.F1797 : M2132());
			F1694.SkinClothMythicIds[num] = num2;
			F1759 = -1;
			M2144();
			F1694.Save();
			return "Equipped " + F1691[num] + ": " + P_0.F1790;
		}
		if (P_0.F1803)
		{
			if (!P_0.F1805 && WorldState.InWorld)
			{
				return "Vehicle skin '" + P_0.F1790 + "' asset not loaded";
			}
			F1694.SkinChangerEnabled = true;
			F1694.SkinVehicleItemDefId = P_0.F1789;
			F1694.SkinVehicleMythicId = ((P_0.F1797 != 0) ? P_0.F1797 : M2132());
			M2159();
			F1694.Save();
			return "Applied Vehicle Skin: " + P_0.F1790;
		}
		if (P_0.F1793 == Guid.Empty)
		{
			return "Missing target weapon GUID";
		}
		ItemAsset val = M2116(P_0.F1793);
		ushort num3;
		if (val == null)
		{
			num3 = P_0.F1794;
		}
		else
		{
			num3 = ((val.sharedSkinLookupID != ((Asset)val).id) ? val.sharedSkinLookupID : ((Asset)val).id);
		}
		ushort num4 = ((P_0.F1797 != 0) ? P_0.F1797 : M2132());
		F1694.SkinChangerEnabled = true;
		M2142(P_0.F1793.ToString("N"), num3, P_0.F1789, num4, P_0.F1795);
		F1757 = false;
		M2150();
		F1694.Save();
		return "Applied Weapon Skin: " + P_0.F1790;
	}

	public void M2134(int P_0)
	{
		M2140();
		if ((uint)P_0 < 7u)
		{
			F1694.SkinClothItemDefIds[P_0] = 0;
			F1694.SkinClothMythicIds[P_0] = 0;
			F1759 = -1;
			M2144();
			F1694.Save();
		}
	}

	public void M2135(ushort P_0, string P_1)
	{
		if (F1694.SkinWeaponBindings == null)
		{
			return;
		}
		for (int num = F1694.SkinWeaponBindings.Count - 1; num >= 0; num--)
		{
			CheatConfig.T0051 t = F1694.SkinWeaponBindings[num];
			if (t == null)
			{
				F1694.SkinWeaponBindings.RemoveAt(num);
			}
			else if ((P_0 != 0 && t.TargetItemId == P_0) || (!string.IsNullOrEmpty(P_1) && string.Equals(t.TargetAssetGuid, P_1, StringComparison.OrdinalIgnoreCase)))
			{
				F1694.SkinWeaponBindings.RemoveAt(num);
			}
		}
		F1757 = false;
		M2150();
		F1694.Save();
	}

	public void M2136()
	{
		M2140();
		Array.Clear(F1694.SkinClothItemDefIds, 0, F1694.SkinClothItemDefIds.Length);
		Array.Clear(F1694.SkinClothMythicIds, 0, F1694.SkinClothMythicIds.Length);
		F1694.SkinWeaponBindings.Clear();
		F1694.SkinVehicleItemDefId = 0;
		F1694.SkinVehicleMythicId = 0;
		M2137();
		F1694.Save();
	}

	public void M2137()
	{
		M2149();
		M2158();
		M2161();
		M2162();
		M2163();
		F1759 = -1;
		F1757 = false;
		F1758 = false;
		F1749 = false;
		F1748 = 0;
	}

	public void M2138()
	{
		M2137();
	}

	public void M2139()
	{
		if (!WorldState.InWorld || (Object)(object)Player.LocalPlayer == (Object)null)
		{
			if (F1749)
			{
				M2137();
			}
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		SteamPlayer val = (((Object)(object)localPlayer.channel != (Object)null) ? localPlayer.channel.owner : null);
		if (val == null)
		{
			return;
		}
		if (!F1694.IsActive || !F1694.SkinChangerEnabled || !F1694.Is3dFxAllowed || F1694.IsStreamConcealed)
		{
			if (F1749)
			{
				M2137();
			}
			return;
		}
		M2112();
		M2111();
		M2143(val);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		M2145(localPlayer, val, false);
		M2151(localPlayer, val, realtimeSinceStartup);
		M2160(localPlayer);
	}

	private void M2140()
	{
		if (F1694.SkinClothItemDefIds == null || F1694.SkinClothItemDefIds.Length != 7)
		{
			F1694.SkinClothItemDefIds = new int[7];
		}
		if (F1694.SkinClothMythicIds == null || F1694.SkinClothMythicIds.Length != 7)
		{
			F1694.SkinClothMythicIds = new ushort[7];
		}
		if (F1694.SkinWeaponBindings == null)
		{
			F1694.SkinWeaponBindings = new List<CheatConfig.T0051>(16);
		}
	}

	private static int M2141(T0169 P_0)
	{
		return P_0 switch
		{
			T0169.F1780 => 0, 
			T0169.F1781 => 1, 
			T0169.F1782 => 2, 
			T0169.F1783 => 3, 
			T0169.F1784 => 4, 
			T0169.F1785 => 5, 
			T0169.F1786 => 6, 
			_ => -1, 
		};
	}

	private void M2142(string P_0, ushort P_1, int P_2, ushort P_3, string P_4)
	{
		M2140();
		for (int i = 0; i < F1694.SkinWeaponBindings.Count; i++)
		{
			CheatConfig.T0051 t = F1694.SkinWeaponBindings[i];
			if (t != null && ((P_1 != 0 && t.TargetItemId == P_1) || (!string.IsNullOrEmpty(P_0) && string.Equals(t.TargetAssetGuid, P_0, StringComparison.OrdinalIgnoreCase))))
			{
				t.TargetAssetGuid = P_0;
				if (P_1 != 0)
				{
					t.TargetItemId = P_1;
				}
				t.EconItemDefId = P_2;
				t.MythicOverrideId = P_3;
				t.TargetName = P_4;
				return;
			}
		}
		F1694.SkinWeaponBindings.Add(new CheatConfig.T0051
		{
			TargetAssetGuid = P_0,
			TargetItemId = P_1,
			EconItemDefId = P_2,
			MythicOverrideId = P_3,
			TargetName = P_4
		});
	}

	private void M2143(SteamPlayer P_0)
	{
		int hashCode = ((object)P_0).GetHashCode();
		if (!F1749 || F1748 != hashCode)
		{
			F1749 = true;
			F1748 = hashCode;
			F1750[0] = P_0.hatItem;
			F1750[1] = P_0.maskItem;
			F1750[2] = P_0.glassesItem;
			F1750[3] = P_0.shirtItem;
			F1750[4] = P_0.vestItem;
			F1750[5] = P_0.backpackItem;
			F1750[6] = P_0.pantsItem;
			F1751 = ((P_0.skinItems != null) ? ((int[])P_0.skinItems.Clone()) : new int[0]);
			F1752 = ((P_0.skinTags != null) ? ((string[])P_0.skinTags.Clone()) : new string[0]);
			F1753 = ((P_0.skinDynamicProps != null) ? ((string[])P_0.skinDynamicProps.Clone()) : new string[0]);
			F1754 = ((P_0.itemSkins != null) ? new Dictionary<ushort, int>(P_0.itemSkins) : new Dictionary<ushort, int>());
			F1755 = ((P_0.vehicleSkins != null) ? new Dictionary<ushort, int>(P_0.vehicleSkins) : new Dictionary<ushort, int>());
			if (F1747 != null && F1747.GetValue(P_0) is Dictionary<Guid, int> dictionary)
			{
				F1756 = new Dictionary<Guid, int>(dictionary);
			}
			else
			{
				F1756 = new Dictionary<Guid, int>();
			}
			F1757 = false;
			F1759 = -1;
			F1758 = false;
		}
	}

	private void M2144()
	{
		if (WorldState.InWorld && !((Object)(object)Player.LocalPlayer == (Object)null))
		{
			Player localPlayer = Player.LocalPlayer;
			SteamPlayer val = localPlayer.channel?.owner;
			if (val != null)
			{
				M2143(val);
				M2145(localPlayer, val, true);
			}
		}
	}

	private void M2145(Player P_0, SteamPlayer P_1, bool P_2)
	{
		PlayerClothing clothing = P_0.clothing;
		if ((Object)(object)clothing == (Object)null)
		{
			return;
		}
		M2140();
		int num = 17;
		bool flag = false;
		for (int i = 0; i < 7; i++)
		{
			num = num * 31 + F1694.SkinClothItemDefIds[i];
			num = num * 31 + F1694.SkinClothMythicIds[i];
			if (F1694.SkinClothItemDefIds[i] != 0 || F1694.SkinClothMythicIds[i] != 0)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (F1758)
			{
				M2149();
			}
			return;
		}
		bool flag2 = false;
		if ((Object)(object)clothing.thirdClothes != (Object)null)
		{
			if (F1694.SkinClothItemDefIds[0] > 0 && clothing.thirdClothes.visualHat != F1694.SkinClothItemDefIds[0])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[1] > 0 && clothing.thirdClothes.visualMask != F1694.SkinClothItemDefIds[1])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[2] > 0 && clothing.thirdClothes.visualGlasses != F1694.SkinClothItemDefIds[2])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[3] > 0 && clothing.thirdClothes.visualShirt != F1694.SkinClothItemDefIds[3])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[4] > 0 && clothing.thirdClothes.visualVest != F1694.SkinClothItemDefIds[4])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[5] > 0 && clothing.thirdClothes.visualBackpack != F1694.SkinClothItemDefIds[5])
			{
				flag2 = true;
			}
			else if (F1694.SkinClothItemDefIds[6] > 0 && clothing.thirdClothes.visualPants != F1694.SkinClothItemDefIds[6])
			{
				flag2 = true;
			}
		}
		if (P_2 || flag2 || !F1758 || num != F1759)
		{
			F1759 = num;
			F1758 = true;
			int[] array = new int[7];
			for (int j = 0; j < 7; j++)
			{
				array[j] = ((F1694.SkinClothItemDefIds[j] > 0) ? F1694.SkinClothItemDefIds[j] : F1750[j]);
			}
			P_1.hatItem = array[0];
			P_1.maskItem = array[1];
			P_1.glassesItem = array[2];
			P_1.shirtItem = array[3];
			P_1.vestItem = array[4];
			P_1.backpackItem = array[5];
			P_1.pantsItem = array[6];
			M2146(clothing.thirdClothes, array, true);
			M2146(clothing.characterClothes, array, true);
			M2146(clothing.firstClothes, array, false);
			M2147(clothing.thirdClothes);
			M2147(clothing.characterClothes);
		}
	}

	private static void M2146(HumanClothes P_0, int[] P_1, bool P_2)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.isVisual = true;
			P_0.isMythic = true;
			P_0.visualShirt = P_1[3];
			if (P_2)
			{
				P_0.visualHat = P_1[0];
				P_0.visualMask = P_1[1];
				P_0.visualGlasses = P_1[2];
				P_0.visualVest = P_1[4];
				P_0.visualBackpack = P_1[5];
				P_0.visualPants = P_1[6];
			}
			P_0.apply();
		}
	}

	private void M2147(HumanClothes P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			IProvider provider = Provider.provider;
			if (((provider != null) ? provider.economyService : null) != null)
			{
				M2148(P_0, F1742, 0, F1694.SkinClothItemDefIds[0], F1694.SkinClothMythicIds[0], (EEffectType)4);
				M2148(P_0, F1743, 1, F1694.SkinClothItemDefIds[1], F1694.SkinClothMythicIds[1], (EEffectType)4);
				M2148(P_0, F1744, 2, F1694.SkinClothItemDefIds[2], F1694.SkinClothMythicIds[2], (EEffectType)4);
				M2148(P_0, F1746, 4, F1694.SkinClothItemDefIds[4], F1694.SkinClothMythicIds[4], (EEffectType)5);
				M2148(P_0, F1745, 5, F1694.SkinClothItemDefIds[5], F1694.SkinClothMythicIds[5], (EEffectType)5);
			}
		}
	}

	private void M2148(HumanClothes P_0, FieldInfo P_1, int P_2, int P_3, ushort P_4, EEffectType P_5)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (P_4 == 0 || P_1 == null || (P_3 > 0 && Provider.provider.economyService.getInventoryMythicID(P_3) != 0))
		{
			return;
		}
		object value = P_1.GetValue(P_0);
		Transform val = (Transform)((value is Transform) ? value : null);
		if (!((Object)(object)val == (Object)null) && !F1771.Contains(val))
		{
			MythicalEffectController val2 = ItemTool.ApplyMythicalEffect(val, P_4, P_5);
			if ((Object)(object)val2 != (Object)null)
			{
				F1770.Add(val2);
				F1771.Add(val);
			}
		}
	}

	private void M2149()
	{
		if (F1749 && F1758)
		{
			F1758 = false;
			F1759 = -1;
			F1771.Clear();
			Player localPlayer = Player.LocalPlayer;
			SteamPlayer val = ((localPlayer == null) ? null : localPlayer.channel?.owner);
			if (val != null)
			{
				val.hatItem = F1750[0];
				val.maskItem = F1750[1];
				val.glassesItem = F1750[2];
				val.shirtItem = F1750[3];
				val.vestItem = F1750[4];
				val.backpackItem = F1750[5];
				val.pantsItem = F1750[6];
			}
			PlayerClothing val2 = ((localPlayer != null) ? localPlayer.clothing : null);
			if ((Object)(object)val2 != (Object)null)
			{
				M2146(val2.thirdClothes, F1750, true);
				M2146(val2.characterClothes, F1750, true);
				M2146(val2.firstClothes, F1750, false);
			}
		}
	}

	public void M2150()
	{
		if (WorldState.InWorld && !((Object)(object)Player.LocalPlayer == (Object)null))
		{
			Player localPlayer = Player.LocalPlayer;
			SteamPlayer val = localPlayer.channel?.owner;
			if (val != null)
			{
				M2143(val);
				M2152(val);
				M2154(localPlayer, val);
			}
		}
	}

	private void M2151(Player P_0, SteamPlayer P_1, float P_2)
	{
		if (F1694.SkinWeaponBindings == null || F1694.SkinWeaponBindings.Count == 0)
		{
			F1763 = null;
			F1764 = 0;
			F1765 = 0;
			if (F1757)
			{
				M2158();
			}
			return;
		}
		int count = F1694.SkinWeaponBindings.Count;
		object obj;
		if (!((Object)(object)P_0.equipment != (Object)null) || !(F1727 != null))
		{
			obj = null;
		}
		else
		{
			object value = F1727.GetValue(P_0.equipment);
			obj = ((value is Transform) ? value : null);
		}
		Transform val = (Transform)obj;
		ushort num = (ushort)(((Object)(object)P_0.equipment != (Object)null && P_0.equipment.asset != null) ? ((Asset)P_0.equipment.asset).id : 0);
		if (!F1757)
		{
			M2152(P_1);
			F1763 = val;
			F1764 = num;
			F1765 = count;
			M2154(P_0, P_1);
		}
		else if (num == 0)
		{
			F1763 = null;
			F1764 = 0;
		}
		else if ((Object)(object)val != (Object)(object)F1763 || num != F1764 || count != F1765 || (F1766 == num && P_2 >= F1776))
		{
			F1776 = P_2 + 0.5f;
			F1763 = val;
			F1764 = num;
			F1765 = count;
			M2154(P_0, P_1);
		}
	}

	private void M2152(SteamPlayer P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		M2140();
		Dictionary<ushort, int> dictionary = ((F1754 != null) ? new Dictionary<ushort, int>(F1754) : new Dictionary<ushort, int>());
		List<int> list = new List<int>(F1751 ?? Array.Empty<int>());
		List<string> list2 = new List<string>(F1752 ?? Array.Empty<string>());
		List<string> list3 = new List<string>(F1753 ?? Array.Empty<string>());
		for (int i = 0; i < F1694.SkinWeaponBindings.Count; i++)
		{
			CheatConfig.T0051 t = F1694.SkinWeaponBindings[i];
			if (t == null || t.EconItemDefId <= 0)
			{
				continue;
			}
			ushort num = t.TargetItemId;
			if (num == 0 && !string.IsNullOrEmpty(t.TargetAssetGuid) && Guid.TryParse(t.TargetAssetGuid, out var result))
			{
				ItemAsset val = M2116(result);
				if (val != null)
				{
					num = ((val.sharedSkinLookupID != ((Asset)val).id) ? val.sharedSkinLookupID : ((Asset)val).id);
				}
			}
			if (num == 0)
			{
				continue;
			}
			dictionary[num] = t.EconItemDefId;
			string text = ((t.MythicOverrideId != 0) ? $"particle_effect:{t.MythicOverrideId}" : "");
			string text2 = "";
			if (F1694.SkinForceStatTrak)
			{
				text = (string.IsNullOrEmpty(text) ? "stat_tracker:player_kills" : (text + ";stat_tracker:player_kills"));
				text2 = $"{{\"player_kills\":{Mathf.Max(0, F1694.StatTrakTotalKills)}}}";
			}
			int num2 = list.IndexOf(t.EconItemDefId);
			if (num2 >= 0)
			{
				while (list2.Count <= num2)
				{
					list2.Add("");
				}
				while (list3.Count <= num2)
				{
					list3.Add("");
				}
				list2[num2] = text;
				list3[num2] = text2;
			}
			else
			{
				list.Add(t.EconItemDefId);
				list2.Add(text);
				list3.Add(text2);
			}
		}
		P_0.itemSkins = dictionary;
		P_0.skinItems = list.ToArray();
		P_0.skinTags = list2.ToArray();
		P_0.skinDynamicProps = list3.ToArray();
		F1757 = true;
	}

	private CheatConfig.T0051 M2153(ItemAsset P_0)
	{
		if (P_0 == null || F1694.SkinWeaponBindings == null)
		{
			return null;
		}
		ushort num = ((P_0.sharedSkinLookupID != ((Asset)P_0).id) ? P_0.sharedSkinLookupID : ((Asset)P_0).id);
		string b = ((Asset)P_0).GUID.ToString("N");
		for (int i = 0; i < F1694.SkinWeaponBindings.Count; i++)
		{
			CheatConfig.T0051 t = F1694.SkinWeaponBindings[i];
			if (t != null && t.EconItemDefId > 0 && ((t.TargetItemId != 0 && (t.TargetItemId == num || t.TargetItemId == ((Asset)P_0).id)) || (!string.IsNullOrEmpty(t.TargetAssetGuid) && string.Equals(t.TargetAssetGuid, b, StringComparison.OrdinalIgnoreCase))))
			{
				return t;
			}
		}
		return null;
	}

	private void M2154(Player P_0, SteamPlayer P_1)
	{
		PlayerEquipment equipment = P_0.equipment;
		if ((Object)(object)equipment == (Object)null || equipment.asset == null)
		{
			return;
		}
		IProvider provider = Provider.provider;
		if (((provider != null) ? provider.economyService : null) == null)
		{
			return;
		}
		CheatConfig.T0051 t = M2153(equipment.asset);
		if (t == null)
		{
			return;
		}
		object obj = F1727?.GetValue(equipment);
		Transform val = (Transform)((obj is Transform) ? obj : null);
		object obj2 = F1728?.GetValue(equipment);
		Transform val2 = (Transform)((obj2 is Transform) ? obj2 : null);
		object obj3 = F1729?.GetValue(equipment);
		Transform val3 = (Transform)((obj3 is Transform) ? obj3 : null);
		ushort num = ((t.MythicOverrideId != 0) ? t.MythicOverrideId : Provider.provider.economyService.getInventoryMythicID(t.EconItemDefId));
		if ((Object)(object)val == (Object)(object)F1760 && (Object)(object)val2 == (Object)(object)F1761 && (Object)(object)val3 == (Object)(object)F1762 && ((Asset)equipment.asset).id == F1766 && t.EconItemDefId == F1767 && num == F1768)
		{
			return;
		}
		if ((Object)(object)P_0.clothing != (Object)null && !P_0.clothing.isSkinned && F1725 != null)
		{
			F1725.SetValue(P_0.clothing, true);
		}
		ushort inventorySkinID = Provider.provider.economyService.getInventorySkinID(t.EconItemDefId);
		object obj4;
		if (inventorySkinID == 0)
		{
			obj4 = null;
		}
		else
		{
			Asset val4 = Assets.find((EAssetType)8, inventorySkinID);
			obj4 = ((val4 is SkinAsset) ? val4 : null);
		}
		SkinAsset val5 = (SkinAsset)obj4;
		if (val5 != null || num != 0)
		{
			M2156(equipment);
			F1726?.SetValue(equipment, val5);
			if ((Object)(object)val != (Object)null)
			{
				M2155(equipment, val, equipment.asset, val5, num, (EEffectType)3, F1730, F1733, F1736, F1739);
			}
			if ((Object)(object)val2 != (Object)null)
			{
				M2155(equipment, val2, equipment.asset, val5, num, (EEffectType)2, F1731, F1734, F1737, F1740);
			}
			if ((Object)(object)val3 != (Object)null)
			{
				M2155(equipment, val3, equipment.asset, val5, num, (EEffectType)2, F1732, F1735, F1738, F1741);
			}
			F1760 = val;
			F1761 = val2;
			F1762 = val3;
			F1766 = ((Asset)equipment.asset).id;
			F1767 = t.EconItemDefId;
			F1768 = num;
		}
	}

	private void M2155(PlayerEquipment P_0, Transform P_1, ItemAsset P_2, SkinAsset P_3, ushort P_4, EEffectType P_5, FieldInfo P_6, FieldInfo P_7, FieldInfo P_8, FieldInfo P_9)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_1 == (Object)null)
		{
			return;
		}
		if (P_3 != null)
		{
			if (P_3.overrideMeshes != null && P_3.overrideMeshes.Count > 0 && P_6?.GetValue(P_0) is List<Mesh> list)
			{
				HighlighterTool.remesh(P_1, P_3.overrideMeshes, list);
			}
			if ((Object)(object)P_3.primarySkin != (Object)null)
			{
				Material val2;
				if (P_3.isPattern)
				{
					Material val = Object.Instantiate<Material>(P_3.primarySkin);
					P_2.applySkinBaseTextures(val);
					P_3.SetMaterialProperties(val);
					F1769.Add(val);
					val2 = val;
				}
				else
				{
					val2 = P_3.primarySkin;
				}
				Material val3 = default;
				HighlighterTool.rematerialize(P_1, val2, out val3);
				if (P_7 != null)
				{
					object value = P_7.GetValue(P_0);
					Material val4 = (Material)((value is Material) ? value : null);
					P_7.SetValue(P_0, val4 ?? val3);
				}
			}
			ItemGunAsset val5 = (ItemGunAsset)(object)((P_2 is ItemGunAsset) ? P_2 : null);
			Attachments val6 = default;
			if (val5 != null && ((Component)P_1).TryGetComponent<Attachments>(out val6))
			{
				val6.isSkinned = true;
				val6.updateGun(val5, P_3);
				val6.applyVisual();
			}
		}
		P_9?.SetValue(P_0, true);
		if (P_8 != null)
		{
			object value2 = P_8.GetValue(P_0);
			MythicalEffectController val7 = (MythicalEffectController)((value2 is MythicalEffectController) ? value2 : null);
			if (val7 != null && (Object)(object)val7 != (Object)null)
			{
				Object.Destroy((Object)(object)val7);
			}
			MythicalEffectController val8 = ((P_4 != 0) ? ItemTool.ApplyMythicalEffect(P_1, P_4, P_5) : null);
			if ((Object)(object)val8 != (Object)null)
			{
				val8.IsMythicalEffectEnabled = true;
			}
			P_8.SetValue(P_0, val8);
		}
	}

	private void M2156(PlayerEquipment P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			M2157(P_0, F1727, F1730, F1733, F1736);
			M2157(P_0, F1728, F1731, F1734, F1737);
			M2157(P_0, F1729, F1732, F1735, F1738);
			F1726?.SetValue(P_0, null);
			F1760 = null;
			F1761 = null;
			F1762 = null;
			F1767 = 0;
		}
	}

	private void M2157(PlayerEquipment P_0, FieldInfo P_1, FieldInfo P_2, FieldInfo P_3, FieldInfo P_4)
	{
		object obj = P_1?.GetValue(P_0);
		Transform val = (Transform)((obj is Transform) ? obj : null);
		if ((Object)(object)val != (Object)null)
		{
			if (P_2?.GetValue(P_0) is List<Mesh> { Count: >0 } list)
			{
				HighlighterTool.remesh(val, list, (List<Mesh>)null);
				list.Clear();
			}
			object obj2 = P_3?.GetValue(P_0);
			Material val2 = (Material)((obj2 is Material) ? obj2 : null);
			if (val2 != null && (Object)(object)val2 != (Object)null)
			{
				Material val3 = default;
				HighlighterTool.rematerialize(val, val2, out val3);
				P_3.SetValue(P_0, null);
			}
		}
		object obj3 = P_4?.GetValue(P_0);
		MythicalEffectController val4 = (MythicalEffectController)((obj3 is MythicalEffectController) ? obj3 : null);
		if (val4 != null && (Object)(object)val4 != (Object)null)
		{
			Object.Destroy((Object)(object)val4);
			P_4.SetValue(P_0, null);
		}
	}

	private void M2158()
	{
		if (F1749)
		{
			F1757 = false;
			Player localPlayer = Player.LocalPlayer;
			SteamPlayer val = ((localPlayer == null) ? null : localPlayer.channel?.owner);
			if (val != null)
			{
				val.skinItems = ((F1751 != null) ? ((int[])F1751.Clone()) : new int[0]);
				val.skinTags = ((F1752 != null) ? ((string[])F1752.Clone()) : new string[0]);
				val.skinDynamicProps = ((F1753 != null) ? ((string[])F1753.Clone()) : new string[0]);
				val.itemSkins = ((F1754 != null) ? new Dictionary<ushort, int>(F1754) : new Dictionary<ushort, int>());
			}
			if ((Object)(object)((localPlayer != null) ? localPlayer.equipment : null) != (Object)null)
			{
				M2156(localPlayer.equipment);
			}
		}
	}

	public void M2159()
	{
		if (WorldState.InWorld && !((Object)(object)Player.LocalPlayer == (Object)null))
		{
			M2160(Player.LocalPlayer);
		}
	}

	private void M2160(Player P_0)
	{
		if (F1694.SkinVehicleItemDefId <= 0)
		{
			if (F1775)
			{
				M2161();
			}
			return;
		}
		InteractableVehicle val = (((Object)(object)P_0.movement != (Object)null) ? P_0.movement.getVehicle() : null);
		if ((Object)(object)val == (Object)null || val.asset == null)
		{
			return;
		}
		IProvider provider = Provider.provider;
		if (((provider != null) ? provider.economyService : null) == null)
		{
			return;
		}
		T0170 t = M2127(F1694.SkinVehicleItemDefId);
		if (t == null)
		{
			return;
		}
		VehicleAsset val2 = val.asset.FindSharedSkinVehicleAsset();
		if (val2 != null && t.F1793 != Guid.Empty && ((Asset)val2).GUID != t.F1793 && ((Asset)val.asset).GUID != t.F1793)
		{
			return;
		}
		ushort inventorySkinID = Provider.provider.economyService.getInventorySkinID(F1694.SkinVehicleItemDefId);
		ushort num = ((F1694.SkinVehicleMythicId != 0) ? F1694.SkinVehicleMythicId : Provider.provider.economyService.getInventoryMythicID(F1694.SkinVehicleItemDefId));
		if ((Object)(object)val != (Object)(object)F1772)
		{
			if ((Object)(object)F1772 != (Object)null && F1775)
			{
				M2161();
			}
			F1772 = val;
			F1773 = val.skinID;
			F1774 = val.mythicID;
			F1775 = true;
		}
		if (val.skinID != inventorySkinID || val.mythicID != num)
		{
			val.tellSkin(inventorySkinID, num);
		}
	}

	private void M2161()
	{
		if ((Object)(object)F1772 != (Object)null && F1775)
		{
			try
			{
				F1772.tellSkin(F1773, F1774);
			}
			catch
			{
			}
		}
		F1772 = null;
		F1775 = false;
	}

	private void M2162()
	{
		for (int i = 0; i < F1770.Count; i++)
		{
			if ((Object)(object)F1770[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F1770[i]);
			}
		}
		F1770.Clear();
		F1771.Clear();
	}

	private void M2163()
	{
		for (int i = 0; i < F1769.Count; i++)
		{
			if ((Object)(object)F1769[i] != (Object)null)
			{
				Object.Destroy((Object)(object)F1769[i]);
			}
		}
		F1769.Clear();
	}
}
