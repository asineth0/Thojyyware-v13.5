using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

public class ItemSpawner
{
	[Serializable]
	[CompilerGenerated]
	private sealed class T0138
	{
		public static readonly T0138 _003C_003E9 = new T0138();

		public static Comparison<ItemAsset> _003C_003E9__15_0;

		internal int M1549(ItemAsset P_0, ItemAsset P_1)
		{
			return ((Asset)P_0).id.CompareTo(((Asset)P_1).id);
		}
	}

	public static readonly string[] F1309 = new string[10] { "All", "Guns", "Melee", "Mags", "Attach", "Packs", "Apparel", "Medical", "Food", "Build" };

	public string F1310 = "363";

	public string F1311 = "1";

	public string F1312 = "";

	public string F1313 = "";

	public Vector2 F1314;

	private readonly List<ItemAsset> F1315 = new List<ItemAsset>();

	private readonly List<ItemAsset> F1316 = new List<ItemAsset>();

	private string F1317;

	private int F1318 = -2;

	private int F1319 = -2;

	public int F1320 = -1;

	public int F1321;

	public static readonly (string name, (string item, byte amount)[] items)[] F1322 = new (string, (string, byte)[])[5]
	{
		("Spec Ops", new (string, byte)[9]
		{
			("Alicepack", 1),
			("Spec Ops Vest", 1),
			("Military Helmet", 1),
			("Military Nightvision", 1),
			("Maplestrike", 1),
			("Military Drum", 3),
			("Military Suppressor", 1),
			("Red Dot Sight", 1),
			("Vertical Grip", 1)
		}),
		("Sniper", new (string, byte)[5]
		{
			("Timberwolf", 1),
			("Timberwolf Magazine", 5),
			("8x Scope", 1),
			("Bipod", 1),
			("Rangefinder", 1)
		}),
		("Medical", new (string, byte)[5]
		{
			("Medkit", 5),
			("Dressing", 5),
			("Bandage", 5),
			("Splint", 3),
			("Vaccine", 3)
		}),
		("Rations", new (string, byte)[4]
		{
			("MRE", 5),
			("Canned Beans", 4),
			("Bottled Water", 4),
			("Canteen", 1)
		}),
		("Base & Power", new (string, byte)[5]
		{
			("Portable Generator", 2),
			("Gas Can", 3),
			("Metal Locker", 4),
			("Claim Flag", 1),
			("Cot", 1)
		})
	};

	public IReadOnlyList<ItemAsset> Results => F1316;

	public byte Amount
	{
		get
		{
			if (!byte.TryParse(F1311, out var result) || result == 0)
			{
				return 1;
			}
			return result;
		}
	}

	private void M1538()
	{
		if (F1315.Count > 0)
		{
			return;
		}
		List<ItemAsset> list = new List<ItemAsset>();
		Assets.find<ItemAsset>(list);
		foreach (ItemAsset item in list)
		{
			if (item != null && !string.IsNullOrEmpty(item.itemName) && ((Asset)item).id != 0)
			{
				F1315.Add(item);
			}
		}
		F1315.Sort((ItemAsset P_0, ItemAsset P_1) => ((Asset)P_0).id.CompareTo(((Asset)P_1).id));
	}

	public void M1539()
	{
		F1315.Clear();
		F1316.Clear();
		F1317 = null;
	}

	private static bool M1540(EItemType P_0, int P_1)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		switch (P_1)
		{
		case 0:
			return true;
		case 1:
			return (int)P_0 == 7;
		case 2:
			return (int)P_0 == 16;
		case 3:
			return (int)P_0 == 12;
		case 4:
			if ((int)P_0 != 8 && (int)P_0 != 9 && (int)P_0 != 10)
			{
				return (int)P_0 == 11;
			}
			return true;
		case 5:
			return (int)P_0 == 4;
		case 6:
			if ((int)P_0 != 5 && (int)P_0 != 0 && (int)P_0 != 2 && (int)P_0 != 1 && (int)P_0 != 3)
			{
				return (int)P_0 == 6;
			}
			return true;
		case 7:
			return (int)P_0 == 15;
		case 8:
			if ((int)P_0 != 13 && (int)P_0 != 14)
			{
				return (int)P_0 == 29;
			}
			return true;
		case 9:
			if ((int)P_0 != 19 && (int)P_0 != 24 && (int)P_0 != 20 && (int)P_0 != 38 && (int)P_0 != 43 && (int)P_0 != 40 && (int)P_0 != 39 && (int)P_0 != 26)
			{
				return (int)P_0 == 21;
			}
			return true;
		default:
			return true;
		}
	}

	public void M1541()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		if (F1312 == F1317 && F1320 == F1318 && F1321 == F1319)
		{
			return;
		}
		F1317 = F1312;
		F1318 = F1320;
		F1319 = F1321;
		M1538();
		F1316.Clear();
		string text = (F1312 ?? "").Trim().ToLowerInvariant();
		bool flag = ushort.TryParse(text, out var result);
		foreach (ItemAsset item in F1315)
		{
			if ((F1320 < 0 || (int)item.rarity == F1320) && M1540(item.type, F1321) && (text.Length <= 0 || item.itemName.ToLowerInvariant().Contains(text) || (flag && ((Asset)item).id == result)))
			{
				F1316.Add(item);
				if (F1316.Count >= 2500)
				{
					break;
				}
			}
		}
	}

	public void M1542(ushort P_0, byte P_1)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		if (!WorldState.InSingleplayerWorld)
		{
			F1313 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null)
		{
			F1313 = "Player is not in world";
			return;
		}
		Asset val = Assets.find((EAssetType)1, P_0);
		ItemAsset val2 = (ItemAsset)(object)((val is ItemAsset) ? val : null);
		if (val2 == null)
		{
			F1313 = "Item not found: " + P_0;
			return;
		}
		PlayerInventory inventory = localPlayer.inventory;
		for (int i = 0; i < P_1; i++)
		{
			inventory.forceAddItem(new Item(P_0, (EItemOrigin)1), true);
		}
		F1313 = $"Added {val2.itemName} x{P_1}";
	}

	public void M1543()
	{
		if (ushort.TryParse(F1310, out var result) && result != 0)
		{
			M1542(result, Amount);
		}
		else
		{
			F1313 = "Invalid item ID";
		}
	}

	public void M1544()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1313 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null)
		{
			return;
		}
		PlayerInventory inventory = localPlayer.inventory;
		int num = 0;
		for (byte b = 0; b < 7; b++)
		{
			byte itemCount = inventory.getItemCount(b);
			for (byte b2 = 0; b2 < itemCount; b2++)
			{
				ItemJar item = inventory.getItem(b, b2);
				if (((item != null) ? item.item : null) != null && item.item.quality < 100)
				{
					inventory.sendUpdateQuality(b, item.x, item.y, (byte)100);
					num++;
				}
			}
		}
		if ((Object)(object)localPlayer.equipment != (Object)null && localPlayer.equipment.HasValidUseable)
		{
			if (localPlayer.equipment.quality < 100)
			{
				localPlayer.equipment.quality = 100;
				localPlayer.equipment.sendUpdateQuality();
				num++;
			}
			if (localPlayer.equipment.asset is ItemGunAsset && localPlayer.equipment.state != null && localPlayer.equipment.state.Length >= 18)
			{
				bool flag = false;
				for (int i = 13; i <= 17; i++)
				{
					if (localPlayer.equipment.state[i] < 100)
					{
						localPlayer.equipment.state[i] = 100;
						flag = true;
						num++;
					}
				}
				if (flag)
				{
					localPlayer.equipment.sendUpdateState();
					localPlayer.equipment.updateState();
				}
			}
		}
		if ((Object)(object)localPlayer.clothing != (Object)null)
		{
			PlayerClothing clothing = localPlayer.clothing;
			if (clothing.shirt != 0 && clothing.shirtQuality < 100)
			{
				clothing.shirtQuality = 100;
				clothing.sendUpdateShirtQuality();
				num++;
			}
			if (clothing.pants != 0 && clothing.pantsQuality < 100)
			{
				clothing.pantsQuality = 100;
				clothing.sendUpdatePantsQuality();
				num++;
			}
			if (clothing.hat != 0 && clothing.hatQuality < 100)
			{
				clothing.hatQuality = 100;
				clothing.sendUpdateHatQuality();
				num++;
			}
			if (clothing.backpack != 0 && clothing.backpackQuality < 100)
			{
				clothing.backpackQuality = 100;
				clothing.sendUpdateBackpackQuality();
				num++;
			}
			if (clothing.vest != 0 && clothing.vestQuality < 100)
			{
				clothing.vestQuality = 100;
				clothing.sendUpdateVestQuality();
				num++;
			}
			if (clothing.mask != 0 && clothing.maskQuality < 100)
			{
				clothing.maskQuality = 100;
				clothing.sendUpdateMaskQuality();
				num++;
			}
			if (clothing.glasses != 0 && clothing.glassesQuality < 100)
			{
				clothing.glassesQuality = 100;
				clothing.sendUpdateGlassesQuality();
				num++;
			}
		}
		F1313 = $"Repaired {num} items to 100% quality";
	}

	public void M1545()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		if (!WorldState.InSingleplayerWorld)
		{
			F1313 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null)
		{
			return;
		}
		PlayerInventory inventory = localPlayer.inventory;
		int num = 0;
		for (byte b = 0; b < 7; b++)
		{
			byte itemCount = inventory.getItemCount(b);
			for (byte b2 = 0; b2 < itemCount; b2++)
			{
				ItemJar item = inventory.getItem(b, b2);
				if (((item != null) ? item.item : null) != null)
				{
					Asset val = Assets.find((EAssetType)1, item.item.id);
					ItemAsset val2 = (ItemAsset)(object)((val is ItemAsset) ? val : null);
					if (val2 != null)
					{
						ItemMagazineAsset val3 = (ItemMagazineAsset)(object)((val2 is ItemMagazineAsset) ? val2 : null);
						if (val3 != null && ((ItemAsset)val3).amount > 0 && item.item.amount < ((ItemAsset)val3).amount)
						{
							inventory.sendUpdateAmount(b, item.x, item.y, ((ItemAsset)val3).amount);
							num++;
						}
						else if ((int)val2.type == 29 && item.item.state != null && item.item.state.Length >= 1)
						{
							item.item.state[0] = 1;
							inventory.sendUpdateInvState(b, item.x, item.y, item.item.state);
							num++;
						}
						else
						{
							ItemFuelAsset val4 = (ItemFuelAsset)(object)((val2 is ItemFuelAsset) ? val2 : null);
							if (val4 != null && val4.fuel > 0 && item.item.state != null && item.item.state.Length >= 2)
							{
								byte[] bytes = BitConverter.GetBytes(val4.fuel);
								item.item.state[0] = bytes[0];
								item.item.state[1] = bytes[1];
								inventory.sendUpdateInvState(b, item.x, item.y, item.item.state);
								num++;
							}
						}
					}
				}
			}
		}
		if ((Object)(object)localPlayer.equipment != (Object)null && localPlayer.equipment.HasValidUseable && localPlayer.equipment.asset is ItemGunAsset && localPlayer.equipment.state != null && localPlayer.equipment.state.Length >= 18)
		{
			ushort num2 = BitConverter.ToUInt16(localPlayer.equipment.state, 8);
			if (num2 != 0)
			{
				Asset val5 = Assets.find((EAssetType)1, num2);
				ItemMagazineAsset val6 = (ItemMagazineAsset)(object)((val5 is ItemMagazineAsset) ? val5 : null);
				if (val6 != null && ((ItemAsset)val6).amount > 0 && localPlayer.equipment.state[10] < ((ItemAsset)val6).amount)
				{
					localPlayer.equipment.state[10] = ((ItemAsset)val6).amount;
					localPlayer.equipment.sendUpdateState();
					localPlayer.equipment.updateState();
					num++;
				}
			}
		}
		F1313 = $"Refilled {num} magazines, canteens, and fuel cans";
	}

	public void M1546()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1313 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null)
		{
			return;
		}
		PlayerEquipment equipment = localPlayer.equipment;
		if (equipment != null)
		{
			equipment.dequip();
		}
		PlayerInventory inventory = localPlayer.inventory;
		int num = 0;
		for (byte b = 0; b < 7; b++)
		{
			for (int num2 = inventory.getItemCount(b) - 1; num2 >= 0; num2--)
			{
				inventory.removeItem(b, (byte)num2);
				num++;
			}
		}
		if ((Object)(object)localPlayer.clothing != (Object)null)
		{
			PlayerClothing clothing = localPlayer.clothing;
			if (clothing.backpack != 0)
			{
				clothing.askWearBackpack((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.vest != 0)
			{
				clothing.askWearVest((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.shirt != 0)
			{
				clothing.askWearShirt((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.pants != 0)
			{
				clothing.askWearPants((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.hat != 0)
			{
				clothing.askWearHat((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.mask != 0)
			{
				clothing.askWearMask((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			if (clothing.glasses != 0)
			{
				clothing.askWearGlasses((ushort)0, (byte)0, Array.Empty<byte>(), false);
				num++;
			}
			for (byte b2 = 0; b2 < 7; b2++)
			{
				for (int num3 = inventory.getItemCount(b2) - 1; num3 >= 0; num3--)
				{
					inventory.removeItem(b2, (byte)num3);
				}
			}
		}
		F1313 = $"Cleared inventory ({num} items removed)";
	}

	private ItemAsset M1547(string P_0)
	{
		M1538();
		foreach (ItemAsset item in F1315)
		{
			if (string.Equals(item.itemName, P_0, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return null;
	}

	public void M1548(int P_0)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		if (!WorldState.InSingleplayerWorld)
		{
			F1313 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null || P_0 < 0 || P_0 >= F1322.Length)
		{
			return;
		}
		(string, (string, byte)[]) tuple = F1322[P_0];
		int num = 0;
		(string, byte)[] item = tuple.Item2;
		for (int i = 0; i < item.Length; i++)
		{
			(string, byte) tuple2 = item[i];
			string item2 = tuple2.Item1;
			byte item3 = tuple2.Item2;
			ItemAsset val = M1547(item2);
			if (val != null)
			{
				for (int j = 0; j < item3; j++)
				{
					localPlayer.inventory.forceAddItem(new Item(((Asset)val).id, (EItemOrigin)1), true);
				}
				num++;
			}
		}
		F1313 = $"Delivered {tuple.Item1} kit ({num} item types)";
	}
}
