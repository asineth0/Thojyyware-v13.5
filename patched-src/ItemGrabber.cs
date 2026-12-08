using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using SDG.NetTransport;
using SDG.Unturned;
using UnityEngine;

public class ItemGrabber
{
	public struct T0201
	{
		public bool Valid;

		public byte RegionX;

		public byte RegionY;

		public uint InstanceId;

		public Transform Model;

		public ItemAsset Asset;

		public string Name;

		public EItemRarity Rarity;

		public Vector3 WorldPos;

		public float BodyDistance;

		public float CamDistance;

		public float AngleDeg;

		public bool Occluded;

		public bool HasSpace;
	}

	private static readonly FieldInfo sendTakeItemRequestField = typeof(ItemManager).GetField("SendTakeItemRequest", BindingFlags.Static | BindingFlags.NonPublic);

	private static ServerStaticMethod<byte, byte, uint, byte, byte, byte, byte> sendTakeItemRequest;

	private static bool F1965;

	private readonly CheatConfig config;

	private readonly Dictionary<uint, float> grabCooldowns = new Dictionary<uint, float>(128);

	private readonly Dictionary<uint, float> wishlistCooldowns = new Dictionary<uint, float>(64);

	private readonly List<uint> F1969 = new List<uint>(64);

	private static string F1970;

	private static readonly List<string> wishlistNames = new List<string>(16);

	private static readonly HashSet<ushort> wishlistIds = new HashSet<ushort>();

	private float F1973;

	private float F1974;

	private float F1975;

	private float F1976;

	[CompilerGenerated]
	private Action<string, string, int> F1977;

	private bool F1978;

	private Vector3 F1979;

	private Vector3 F1980;

	private Vector3 F1981;

	private float F1982;

	private int F1983;

	private bool F1984;

	private T0201 F1985;

	private bool F1986;

	private T0201 F1987;

	private int F1988;

	public T0201 currentCandidate;

	[CompilerGenerated]
	private int F1990;

	[CompilerGenerated]
	private int F1991;

	[CompilerGenerated]
	private string F1992 = "";

	[CompilerGenerated]
	private float F1993 = -10f;

	public string lastMessage = "";

	public bool F1995;

	public int ReachableCount
	{
		[CompilerGenerated]
		get
		{
			return F1990;
		}
		[CompilerGenerated]
		private set
		{
			F1990 = value;
		}
	}

	public int GrabbedCount
	{
		[CompilerGenerated]
		get
		{
			return F1991;
		}
		[CompilerGenerated]
		private set
		{
			F1991 = value;
		}
	}

	public string LastGrabName
	{
		[CompilerGenerated]
		get
		{
			return F1992;
		}
		[CompilerGenerated]
		private set
		{
			F1992 = value;
		}
	}

	public float LastGrabTime
	{
		[CompilerGenerated]
		get
		{
			return F1993;
		}
		[CompilerGenerated]
		private set
		{
			F1993 = value;
		}
	}

	public event Action<string, string, int> OnNotify
	{
		[CompilerGenerated]
		add
		{
			Action<string, string, int> action = F1977;
			Action<string, string, int> action2;
			do
			{
				action2 = action;
				Action<string, string, int> value2 = (Action<string, string, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref F1977, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string, int> action = F1977;
			Action<string, string, int> action2;
			do
			{
				action2 = action;
				Action<string, string, int> value2 = (Action<string, string, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref F1977, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ItemGrabber(CheatConfig P_0)
	{
		config = P_0;
	}

	private static ServerStaticMethod<byte, byte, uint, byte, byte, byte, byte> ResolveSendTakeItemRequest()
	{
		if (!F1965)
		{
			F1965 = true;
			try
			{
				sendTakeItemRequest = sendTakeItemRequestField?.GetValue(null) as ServerStaticMethod<byte, byte, uint, byte, byte, byte, byte>;
			}
			catch
			{
				sendTakeItemRequest = null;
			}
		}
		return sendTakeItemRequest;
	}

	public void Reset()
	{
		currentCandidate = default;
		ReachableCount = 0;
		grabCooldowns.Clear();
		wishlistCooldowns.Clear();
		F1969.Clear();
		F1978 = false;
	}

	private static void ParseWishlist(string P_0)
	{
		string text = P_0 ?? "";
		if (string.Equals(F1970, text, StringComparison.Ordinal))
		{
			return;
		}
		F1970 = text;
		wishlistNames.Clear();
		wishlistIds.Clear();
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string[] array = text.Split(new char[4] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length != 0)
			{
				if (ushort.TryParse(text2, out var result) && result > 0)
				{
					wishlistIds.Add(result);
				}
				else
				{
					wishlistNames.Add(text2);
				}
			}
		}
	}

	public static bool IsWishlisted(CheatConfig P_0, ItemAsset P_1)
	{
		if (P_0 == null || !P_0.ItemWishlistEnabled || P_1 == null)
		{
			return false;
		}
		ParseWishlist(P_0.ItemWishlistQuery);
		if (wishlistIds.Count == 0 && wishlistNames.Count == 0)
		{
			return false;
		}
		if (wishlistIds.Contains(((Asset)P_1).id))
		{
			return true;
		}
		string itemName = P_1.itemName;
		string name = ((Asset)P_1).name;
		for (int i = 0; i < wishlistNames.Count; i++)
		{
			string value = wishlistNames[i];
			if ((!string.IsNullOrEmpty(itemName) && itemName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(name) && name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return true;
			}
		}
		return false;
	}

	public void TickAutoGrab(bool P_0)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		bool flag = config.ItemWishlistEnabled && config.ItemWishlistPing;
		if (!WorldState.InWorld || !config.IsActive || (!config.ThroughWallLoot && !config.AutoPickupEnabled && !flag))
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)((Component)localPlayer).transform == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead)
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		if ((Object)(object)localPlayer.animator != (Object)null && (int)localPlayer.animator.gesture == 11)
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		if (ItemManager.regions == null)
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F1975)
		{
			F1975 = realtimeSinceStartup + 1.5f;
			TrimCooldowns(realtimeSinceStartup);
		}
		if (flag && realtimeSinceStartup >= F1976)
		{
			F1976 = realtimeSinceStartup + 0.55f;
			NotifyWishlistItems(((Component)localPlayer).transform.position, realtimeSinceStartup);
		}
		if (!config.ThroughWallLoot && !config.AutoPickupEnabled)
		{
			F1978 = false;
			currentCandidate = default;
			ReachableCount = 0;
			return;
		}
		bool flag2 = !P_0 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor);
		bool flag3 = flag2 && config.ThroughWallLoot && (int)config.ThroughWallLootKey != 0 && Input.GetKeyDown(config.ThroughWallLootKey);
		bool flag4 = flag2 && config.ThroughWallLoot && config.ThroughWallLootUseInteractKey && (int)ControlsSettings.interact != 0 && Input.GetKeyDown(ControlsSettings.interact);
		if (F1995)
		{
			F1995 = false;
			flag4 = false;
		}
		bool flag5 = flag2 && ((config.ThroughWallLoot && config.ThroughWallLootAutoMagnet) || config.AutoPickupEnabled) && realtimeSinceStartup >= F1974 && realtimeSinceStartup >= F1973;
		Vector3 position = ((Component)localPlayer).transform.position;
		Vector3 position2 = ((Component)instance).transform.position;
		Vector3 forward = ((Component)instance).transform.forward;
		int num = 527 + (config.ThroughWallLoot ? 1 : 0);
		num = num * 31 + config.ThroughWallLootMinRarity;
		num = num * 31 + config.ThroughWallLootCategory;
		num = num * 31 + (config.ThroughWallLootAutoMagnet ? 1 : 0);
		num = num * 31 + Mathf.RoundToInt(config.ThroughWallLootRange * 10f);
		num = num * 31 + Mathf.RoundToInt(config.ThroughWallLootCone * 10f);
		num = num * 31 + (config.AutoPickupEnabled ? 2 : 0) + (config.AutoPickupWishlistOnly ? 4 : 0) + (config.AutoPickupThroughWalls ? 8 : 0);
		num = num * 31 + config.AutoPickupCategory * 17 + config.AutoPickupMinRarity;
		num = num * 31 + Mathf.RoundToInt(config.AutoPickupRange * 10f);
		num = num * 31 + (config.ItemWishlistEnabled ? 1 : 0) + ((config.ItemWishlistQuery != null) ? config.ItemWishlistQuery.GetHashCode() : 0);
		Vector3 val;
		int num2;
		if (!((!F1978 || realtimeSinceStartup >= F1982 || num != F1983) | flag3 | flag4 | flag5))
		{
			val = position - F1979;
			if (!(val.sqrMagnitude > 0.0225f))
			{
				val = position2 - F1980;
				if (!(val.sqrMagnitude > 0.0225f))
				{
					num2 = ((Vector3.Dot(forward, F1981) < 0.9996f) ? 1 : 0);
					goto IL_0497;
				}
			}
		}
		num2 = 1;
		goto IL_0497;
		IL_0497:
		bool flag6 = false;
		T0201 t = default;
		bool flag7 = false;
		T0201 f = default;
		if (num2 != 0)
		{
			F1979 = position;
			F1980 = position2;
			F1981 = forward;
			F1983 = num;
			F1982 = realtimeSinceStartup + 0.055f;
			F1978 = true;
			ReachableCount = 0;
			float num3 = (Provider.isServer ? 20f : 19.3f);
			float num4 = (config.ThroughWallLoot ? Mathf.Clamp(config.ThroughWallLootRange, 3f, num3) : 0f);
			float num5 = (config.AutoPickupThroughWalls ? num3 : 5.5f);
			float num6 = (config.AutoPickupEnabled ? Mathf.Clamp(config.AutoPickupRange, 2.5f, num5) : 0f);
			float num7 = Mathf.Max(num4, num6);
			float num8 = num4 * num4;
			float num9 = num6 * num6;
			float num10 = num7 * num7;
			float num11 = Mathf.Clamp(config.ThroughWallLootCone, 4f, 45f);
			ItemRegion[,] regions = ItemManager.regions;
			int length = regions.GetLength(0);
			int length2 = regions.GetLength(1);
			PlayerInfoEsp.WorldToRegion(position, length, length2, 1, out var num12, out var num13, out var num14, out var num15);
			float num16 = float.MaxValue;
			float num17 = float.MaxValue;
			for (int i = num12; i <= num13; i++)
			{
				for (int j = num14; j <= num15; j++)
				{
					ItemRegion val2 = regions[i, j];
					if (val2 == null || val2.drops == null || val2.drops.Count == 0)
					{
						continue;
					}
					List<ItemDrop> drops = val2.drops;
					for (int k = 0; k < drops.Count; k++)
					{
						ItemDrop val3 = drops[k];
						if (val3 == null || (Object)(object)val3.model == (Object)null)
						{
							continue;
						}
						InteractableItem interactableItem = val3.interactableItem;
						if ((Object)(object)interactableItem == (Object)null || interactableItem.asset == null)
						{
							continue;
						}
						ItemAsset asset = interactableItem.asset;
						Vector3 position3 = val3.model.position;
						val = position3 - position;
						float sqrMagnitude = val.sqrMagnitude;
						if (sqrMagnitude > num10)
						{
							continue;
						}
						bool flag8 = IsWishlisted(config, asset);
						bool flag9 = config.ThroughWallLoot && sqrMagnitude <= num8 && (flag8 || PassesThroughWallFilter(asset));
						bool flag10 = config.AutoPickupEnabled && sqrMagnitude <= num9 && PassesAutoPickupFilter(asset, flag8);
						if (!flag9 && !flag10)
						{
							continue;
						}
						float num18 = Mathf.Sqrt(sqrMagnitude);
						bool flag11 = HasInventorySpace(localPlayer, asset);
						Vector3 val4 = position3 - position2;
						float magnitude = val4.magnitude;
						float num19 = ((magnitude > 0.05f) ? Vector3.Angle(forward, val4 / magnitude) : 0f);
						if (flag9)
						{
							ReachableCount++;
							if (num19 <= num11 && magnitude <= 45f)
							{
								float num20 = (flag8 ? 14f : 0f);
								float num21 = (float)asset.rarity * 1.15f;
								float num22 = num19 * 1.6f + magnitude * 0.22f - num21 - num20;
								if (!flag6 || num22 < num16)
								{
									flag6 = true;
									num16 = num22;
									t = BuildCandidate((byte)i, (byte)j, val3, asset, position3, num18, magnitude, num19, flag11, position2);
								}
							}
						}
						if (!((flag10 || (flag9 && config.ThroughWallLootAutoMagnet)) & flag11) || (grabCooldowns.TryGetValue(val3.instanceID, out var value) && !(realtimeSinceStartup >= value)))
						{
							continue;
						}
						T0201 t2 = BuildCandidate((byte)i, (byte)j, val3, asset, position3, num18, magnitude, num19, flag11, position2);
						if (!flag10 || config.AutoPickupThroughWalls || (flag9 && config.ThroughWallLootAutoMagnet) || !t2.Occluded)
						{
							float num23 = (flag8 ? 30f : 0f);
							float num24 = num18 - (float)asset.rarity * 2.4f - num23;
							if (!flag7 || num24 < num17)
							{
								flag7 = true;
								num17 = num24;
								f = t2;
							}
						}
					}
				}
			}
			F1984 = flag6;
			F1985 = t;
			F1986 = flag7;
			F1987 = f;
			F1988 = ReachableCount;
		}
		else
		{
			ReachableCount = F1988;
			flag6 = F1984 && (Object)(object)F1985.Model != (Object)null;
			t = (flag6 ? F1985 : default(T0201));
			flag7 = F1986 && (Object)(object)F1987.Model != (Object)null;
			f = (flag7 ? F1987 : default(T0201));
		}
		currentCandidate = ((config.ThroughWallLoot & flag6) ? t : default(T0201));
		if (!flag2)
		{
			return;
		}
		if (flag4 && (Object)(object)PlayerInteract.interactable != (Object)null && !(PlayerInteract.interactable is InteractableItem) && (!flag6 || (!t.Occluded && t.CamDistance > 4.2f)))
		{
			flag4 = false;
		}
		if ((flag3 | flag4) & flag6)
		{
			if (realtimeSinceStartup >= F1973)
			{
				GrabCandidate(in t, realtimeSinceStartup);
			}
		}
		else if (flag5 & flag7)
		{
			GrabCandidate(in f, realtimeSinceStartup);
			F1974 = realtimeSinceStartup + 0.175f;
		}
	}

	public bool TryGrabThroughWall()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !config.IsActive)
		{
			return false;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || ItemManager.regions == null)
		{
			return false;
		}
		if (Time.realtimeSinceStartup < F1973)
		{
			return false;
		}
		float num = (Provider.isServer ? 20f : 19.3f);
		float num2 = Mathf.Clamp(config.ThroughWallLootRange, 3f, num);
		float num3 = num2 * num2;
		Vector3 position = ((Component)localPlayer).transform.position;
		Camera instance = MainCamera.instance;
		Vector3 val = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : position);
		ItemRegion[,] regions = ItemManager.regions;
		int length = regions.GetLength(0);
		int length2 = regions.GetLength(1);
		PlayerInfoEsp.WorldToRegion(position, length, length2, 1, out var num4, out var num5, out var num6, out var num7);
		bool flag = false;
		T0201 t = default;
		float num8 = float.MaxValue;
		for (int i = num4; i <= num5; i++)
		{
			for (int j = num6; j <= num7; j++)
			{
				ItemRegion val2 = regions[i, j];
				if (((val2 != null) ? val2.drops : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val2.drops.Count; k++)
				{
					ItemDrop val3 = val2.drops[k];
					if ((Object)(object)((val3 != null) ? val3.model : null) == (Object)null || val3.interactableItem?.asset == null)
					{
						continue;
					}
					ItemAsset asset = val3.interactableItem.asset;
					if (PassesThroughWallFilter(asset))
					{
						Vector3 position2 = val3.model.position;
						Vector3 val4 = position2 - position;
						float sqrMagnitude = val4.sqrMagnitude;
						if (sqrMagnitude <= num3 && sqrMagnitude < num8)
						{
							num8 = sqrMagnitude;
							flag = true;
							t = BuildCandidate((byte)i, (byte)j, val3, asset, position2, Mathf.Sqrt(sqrMagnitude), Vector3.Distance(position2, val), 0f, HasInventorySpace(localPlayer, asset), val);
						}
					}
				}
			}
		}
		if (flag)
		{
			GrabCandidate(in t, Time.realtimeSinceStartup);
			return true;
		}
		lastMessage = "No reachable filtered items nearby";
		return false;
	}

	private T0201 BuildCandidate(byte P_0, byte P_1, ItemDrop P_2, ItemAsset P_3, Vector3 P_4, float P_5, float P_6, float P_7, bool P_8, Vector3 P_9)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		bool occluded = false;
		RaycastHit val = default;
		if (Physics.Linecast(P_9, P_4 + Vector3.up * 0.1f, out val, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1) && ((Object)(object)val.transform == (Object)null || ((Object)(object)val.transform != (Object)(object)P_2.model && !val.transform.IsChildOf(P_2.model))))
		{
			occluded = true;
		}
		string name;
		if (string.IsNullOrEmpty(P_3.itemName))
		{
			name = ((!string.IsNullOrEmpty(((Asset)P_3).name)) ? ((Asset)P_3).name : "Item");
		}
		else
		{
			name = P_3.itemName;
		}
		return new T0201
		{
			Valid = true,
			RegionX = P_0,
			RegionY = P_1,
			InstanceId = P_2.instanceID,
			Model = P_2.model,
			Asset = P_3,
			Name = name,
			Rarity = P_3.rarity,
			WorldPos = P_4,
			BodyDistance = P_5,
			CamDistance = P_6,
			AngleDeg = P_7,
			Occluded = occluded,
			HasSpace = P_8
		};
	}

	private void GrabCandidate(in T0201 P_0, float P_1)
	{
		F1973 = P_1 + 0.165f;
		grabCooldowns[P_0.InstanceId] = P_1 + 1.15f;
		ServerStaticMethod<byte, byte, uint, byte, byte, byte, byte> val = ResolveSendTakeItemRequest();
		if (val != null)
		{
			val.Invoke((ENetReliability)1, P_0.RegionX, P_0.RegionY, P_0.InstanceId, byte.MaxValue, byte.MaxValue, (byte)0, byte.MaxValue);
		}
		else if ((Object)(object)P_0.Model != (Object)null)
		{
			ItemManager.takeItem(P_0.Model, byte.MaxValue, byte.MaxValue, (byte)0, byte.MaxValue);
		}
		GrabbedCount++;
		LastGrabName = P_0.Name;
		LastGrabTime = P_1;
		lastMessage = string.Format("Grabbed {0} ({1:0.#}m{2})", P_0.Name, P_0.BodyDistance, P_0.Occluded ? ", WALL" : "");
	}

	private bool PassesThroughWallFilter(ItemAsset P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return false;
		}
		if ((int)P_0.rarity < Mathf.Clamp(config.ThroughWallLootMinRarity, 0, 5))
		{
			return false;
		}
		if (config.ThroughWallLootCategory > 0 && !PlayerInfoEsp.IsItemEspVisible(P_0.type, config.ThroughWallLootCategory))
		{
			return false;
		}
		return true;
	}

	private bool PassesAutoPickupFilter(ItemAsset P_0, bool P_1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return false;
		}
		if (config.AutoPickupWishlistOnly)
		{
			return P_1;
		}
		if (P_1)
		{
			return true;
		}
		if ((int)P_0.rarity < Mathf.Clamp(config.AutoPickupMinRarity, 0, 5))
		{
			return false;
		}
		if (config.AutoPickupCategory > 0 && !PlayerInfoEsp.IsItemEspVisible(P_0.type, config.AutoPickupCategory))
		{
			return false;
		}
		return true;
	}

	private void NotifyWishlistItems(Vector3 P_0, float P_1)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		ItemRegion[,] regions = ItemManager.regions;
		if (regions == null)
		{
			return;
		}
		float num = Mathf.Clamp(config.ItemWishlistRange, 25f, 350f);
		float num2 = num * num;
		int length = regions.GetLength(0);
		int length2 = regions.GetLength(1);
		PlayerInfoEsp.WorldToRegionRange(P_0, length, length2, num, out var num3, out var num4, out var num5, out var num6);
		for (int i = num3; i <= num4; i++)
		{
			for (int j = num5; j <= num6; j++)
			{
				ItemRegion val = regions[i, j];
				if (((val != null) ? val.drops : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val.drops.Count; k++)
				{
					ItemDrop val2 = val.drops[k];
					ItemAsset val3 = ((val2 == null) ? null : val2.interactableItem?.asset);
					if (!((Object)(object)((val2 != null) ? val2.model : null) == (Object)null) && val3 != null && IsWishlisted(config, val3))
					{
						Vector3 val4 = val2.model.position - P_0;
						float sqrMagnitude = val4.sqrMagnitude;
						if (!(sqrMagnitude > num2) && (!wishlistCooldowns.TryGetValue(val2.instanceID, out var value) || !(P_1 < value)))
						{
							wishlistCooldowns[val2.instanceID] = P_1 + 24f;
							int num7 = Mathf.RoundToInt(Mathf.Sqrt(sqrMagnitude));
							F1977?.Invoke($"Wishlist: {val3.itemName} ({num7}m)", "Loot", 1);
							return;
						}
					}
				}
			}
		}
	}

	private static bool HasInventorySpace(Player P_0, ItemAsset P_1)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected I4, but got Unknown
		PlayerInventory val = ((P_0 != null) ? P_0.inventory : null);
		if ((Object)(object)val == (Object)null || P_1 == null)
		{
			return false;
		}
		byte b = default;
		byte b2 = default;
		byte b3 = default;
		byte b4 = default;
		if (val.tryFindSpace(P_1.size_x, P_1.size_y, out b, out b2, out b3, out b4))
		{
			return true;
		}
		if ((int)P_1.slot == 1 && val.items != null && val.items.Length != 0 && val.items[0] != null && val.items[0].getItemCount() == 0)
		{
			return true;
		}
		if ((int)P_1.slot == 2 && val.items != null && val.items.Length > 1 && val.items[1] != null && val.items[1].getItemCount() == 0)
		{
			return true;
		}
		PlayerClothing clothing = P_0.clothing;
		if ((Object)(object)clothing != (Object)null)
		{
			EItemType type = P_1.type;
			switch ((int)type)
			{
			case 0:
				if (clothing.hat == 0)
				{
					return true;
				}
				break;
			case 1:
				if (clothing.pants == 0)
				{
					return true;
				}
				break;
			case 2:
				if (clothing.shirt == 0)
				{
					return true;
				}
				break;
			case 3:
				if (clothing.mask == 0)
				{
					return true;
				}
				break;
			case 4:
				if (clothing.backpack == 0)
				{
					return true;
				}
				break;
			case 5:
				if (clothing.vest == 0)
				{
					return true;
				}
				break;
			case 6:
				if (clothing.glasses == 0)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private void TrimCooldowns(float P_0)
	{
		if (grabCooldowns.Count > 0)
		{
			F1969.Clear();
			foreach (KeyValuePair<uint, float> grabCooldown in grabCooldowns)
			{
				if (P_0 >= grabCooldown.Value)
				{
					F1969.Add(grabCooldown.Key);
				}
			}
			for (int i = 0; i < F1969.Count; i++)
			{
				grabCooldowns.Remove(F1969[i]);
			}
		}
		if (wishlistCooldowns.Count <= 0)
		{
			return;
		}
		F1969.Clear();
		foreach (KeyValuePair<uint, float> wishlistCooldown in wishlistCooldowns)
		{
			if (P_0 >= wishlistCooldown.Value)
			{
				F1969.Add(wishlistCooldown.Key);
			}
		}
		for (int j = 0; j < F1969.Count; j++)
		{
			wishlistCooldowns.Remove(F1969[j]);
		}
	}

	public void DrawHighlight(Camera P_0, bool P_1, bool P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected I4, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7 || !WorldState.InWorld || !config.IsActive || (P_1 | P_2) || !config.IsEspAllowed || !config.IsHudAllowed || (Object)(object)P_0 == (Object)null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (config.ThroughWallLoot && config.ThroughWallLootHighlight && currentCandidate.Valid && GraphicsDraw.WorldToScreen(P_0, currentCandidate.WorldPos, out var val) && GraphicsDraw.IsPointOnScreen(val, 80f))
		{
			int num = Mathf.Clamp((int)currentCandidate.Rarity, 0, PlayerInfoEsp.rarityColors.Length - 1);
			Color val2 = PlayerInfoEsp.rarityColors[num];
			if (GraphicsDraw.BeginGl2D())
			{
				try
				{
					GraphicsDraw.DrawCornerBox(val.x - 10f, val.y - 10f, 20f, 20f, val2);
					GraphicsDraw.DrawLineGl(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), val, new Color(val2.r, val2.g, val2.b, 0.24f), 1f);
				}
				finally
				{
					GraphicsDraw.EndGl();
				}
			}
			string text;
			if ((int)config.ThroughWallLootKey != 0)
			{
				text = ((object)config.ThroughWallLootKey/*cast due to constrained. prefix*/).ToString();
			}
			else
			{
				text = ((config.ThroughWallLootUseInteractKey && (int)ControlsSettings.interact != 0) ? ((object)ControlsSettings.interact/*cast due to constrained. prefix*/).ToString() : "Key");
			}
			string text2 = (currentCandidate.Occluded ? " · Wall" : "");
			string text3 = (currentCandidate.HasSpace ? "" : " · Bag full");
			string text4 = $"{text} · {currentCandidate.Name} · {currentCandidate.BodyDistance:0.#}m{text2}{text3}";
			GraphicsDraw.DrawText(val.x, val.y - 20f, text4, currentCandidate.HasSpace ? val2 : UiTheme.F0345);
		}
		if (((config.ThroughWallLoot && config.ThroughWallLootHighlight) || config.AutoPickupEnabled) && realtimeSinceStartup - LastGrabTime < 1.8f && !string.IsNullOrEmpty(LastGrabName))
		{
			float num2 = Mathf.Clamp01(1f - (realtimeSinceStartup - LastGrabTime) / 1.8f);
			Color val3 = new Color(UiTheme.F0343.r, UiTheme.F0343.g, UiTheme.F0343.b, num2);
			GraphicsDraw.DrawText((float)Screen.width * 0.5f, (float)Screen.height * 0.5f + 44f, "Picked up: " + LastGrabName, val3);
		}
	}
}
