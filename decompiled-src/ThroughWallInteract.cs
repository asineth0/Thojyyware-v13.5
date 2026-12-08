using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

public class ThroughWallInteract
{
	public enum T0193
	{
		F1945,
		F1946,
		F1947
	}

	public struct T0194
	{
		public bool Valid;

		public T0193 Kind;

		public BarricadeDrop Drop;

		public InteractableBed Bed;

		public InteractableStorage Storage;

		public string Name;

		public ushort AssetId;

		public Vector3 WorldPos;

		public float BodyDistance;

		public float CamDistance;

		public float AngleDeg;

		public bool ServerClaimable;

		public bool IsOwnedByMe;

		public bool IsEnemyClaimed;

		public bool IsLockedOrInUse;

		public bool ServerLosClear;

		public bool OccludedByBarricade;

		public bool OccludedByStructure;

		public bool IsFloorSkinHit;

		public bool CanActNow;

		public bool IsDisplayItem;

		public string DisplayItemName;

		public bool HasPeekSpot;

		public Vector3 PeekWorldSpot;

		public string PeekHint;

		public string StatusTag;

		public string HitLayerName;

		public string HitColliderName;

		public string HitRootName;

		public float HitDistance;
	}

	public struct T0195
	{
		public bool Valid;

		public string Name;

		public ushort AssetId;

		public uint NetId;

		public float BodyDistance;

		public bool QuickGrab;

		public bool HadStructHit;

		public bool IsFloorSkinHit;

		public string HitLayerName;

		public string HitColliderName;

		public string HitRootName;

		public string PeekHint;

		public float SentAt;

		public string Outcome;
	}

	private delegate void T0196(in T0194 P_0);

	[CompilerGenerated]
	private sealed class T0197
	{
		public float F1948;

		public T0194 F1949;

		internal void M2259(in T0194 P_0)
		{
			if (P_0.Kind == T0193.F1946 && P_0.CanActNow && P_0.BodyDistance < F1948)
			{
				F1948 = P_0.BodyDistance;
				F1949 = P_0;
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0198
	{
		public float F1950;

		public T0194 F1951;

		internal void M2260(in T0194 P_0)
		{
			if (P_0.Kind == T0193.F1947 && P_0.CanActNow)
			{
				float num = P_0.BodyDistance + (P_0.IsLockedOrInUse ? 1000f : 0f) + (P_0.ServerLosClear ? 0f : 500f);
				if (num < F1950)
				{
					F1950 = num;
					F1951 = P_0;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0199
	{
		public int F1952;

		public int F1953;

		public int F1954;

		public float F1955;

		public T0194 F1956;

		public ThroughWallInteract F1957;

		public float F1958;

		public float F1959;

		public T0194 F1960;

		public float F1961;

		public T0194 F1962;

		internal void M2261(in T0194 P_0)
		{
			if (P_0.Kind == T0193.F1946 && P_0.CanActNow)
			{
				F1952++;
			}
			else if (P_0.Kind == T0193.F1947)
			{
				if (P_0.CanActNow)
				{
					F1953++;
				}
				if (!P_0.IsLockedOrInUse && P_0.ServerLosClear)
				{
					F1954++;
					if (P_0.BodyDistance < F1955)
					{
						F1955 = P_0.BodyDistance;
						F1956 = P_0;
					}
				}
			}
			if (F1957.F1911.Count < 64 && P_0.AngleDeg <= 95f && (P_0.CanActNow || F1957.F1910.ThroughWallInteractShowLocked))
			{
				F1957.F1911.Add(P_0);
			}
			if (P_0.AngleDeg > F1958)
			{
				return;
			}
			float num = (P_0.IsLockedOrInUse ? 1000f : 0f);
			float num2;
			if (P_0.ServerLosClear)
			{
				num2 = 0f;
			}
			else
			{
				num2 = (P_0.HasPeekSpot ? 60f : 260f);
			}
			float num3 = P_0.AngleDeg + P_0.CamDistance * 0.14f + num + num2;
			if (P_0.CanActNow)
			{
				if (num3 < F1959)
				{
					F1959 = num3;
					F1960 = P_0;
				}
			}
			else if (F1957.F1910.ThroughWallInteractShowLocked && num3 < F1961)
			{
				F1961 = num3;
				F1962 = P_0;
			}
		}
	}

	private readonly CheatConfig F1910;

	private readonly List<T0194> F1911 = new List<T0194>(64);

	public T0194 F1912;

	[CompilerGenerated]
	private T0194 F1913;

	public T0195 F1914;

	[CompilerGenerated]
	private int F1915;

	[CompilerGenerated]
	private int F1916;

	[CompilerGenerated]
	private int F1917;

	[CompilerGenerated]
	private string F1918 = "";

	[CompilerGenerated]
	private float F1919 = -10f;

	[CompilerGenerated]
	private bool F1920;

	public string F1921 = "";

	private float F1922;

	private float F1923;

	private float F1924;

	private PlayerInventory F1925;

	private InventoryStored F1926;

	private float F1927 = -10f;

	private InteractableStorage F1928;

	private InteractableStorage F1929;

	private float F1930 = -10f;

	private bool F1931;

	private string F1932 = "";

	private string F1933 = "";

	private bool F1934;

	private Vector3 F1935;

	private Vector3 F1936;

	private Vector3 F1937;

	private float F1938;

	private int F1939;

	private T0194 F1940;

	private T0194 F1941;

	private static readonly Dictionary<ulong, string> F1942 = new Dictionary<ulong, string>(32);

	private static float F1943;

	private static readonly string[] F1944 = M2237();

	public T0194 BestClearStorage
	{
		[CompilerGenerated]
		get
		{
			return F1913;
		}
		[CompilerGenerated]
		private set
		{
			F1913 = f;
		}
	}

	public int ReachableBedsCount
	{
		[CompilerGenerated]
		get
		{
			return F1915;
		}
		[CompilerGenerated]
		private set
		{
			F1915 = f;
		}
	}

	public int ReachableStoragesCount
	{
		[CompilerGenerated]
		get
		{
			return F1916;
		}
		[CompilerGenerated]
		private set
		{
			F1916 = f;
		}
	}

	public int ClearStoragesCount
	{
		[CompilerGenerated]
		get
		{
			return F1917;
		}
		[CompilerGenerated]
		private set
		{
			F1917 = f;
		}
	}

	public string LastActionName
	{
		[CompilerGenerated]
		get
		{
			return F1918;
		}
		[CompilerGenerated]
		private set
		{
			F1918 = f;
		}
	}

	public float LastActionTime
	{
		[CompilerGenerated]
		get
		{
			return F1919;
		}
		[CompilerGenerated]
		private set
		{
			F1919 = f;
		}
	}

	public bool LastActionFailed
	{
		[CompilerGenerated]
		get
		{
			return F1920;
		}
		[CompilerGenerated]
		private set
		{
			F1920 = f;
		}
	}

	private static string[] M2237()
	{
		string[] array = new string[32];
		for (int i = 0; i < 32; i++)
		{
			array[i] = "Layer " + i;
		}
		return array;
	}

	public ThroughWallInteract(CheatConfig P_0)
	{
		F1910 = P_0;
	}

	public void M2238()
	{
		M2240();
		F1912 = default;
		BestClearStorage = default;
		F1911.Clear();
		ReachableBedsCount = 0;
		ReachableStoragesCount = 0;
		ClearStoragesCount = 0;
		LastActionName = "";
		LastActionTime = -10f;
		LastActionFailed = false;
		F1928 = null;
		F1929 = null;
		F1930 = -10f;
		F1927 = -10f;
		F1934 = false;
		F1942.Clear();
	}

	private void M2239(Player P_0)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		PlayerInventory val = ((P_0 != null) ? P_0.inventory : null);
		if (!((Object)(object)val == (Object)(object)F1925))
		{
			M2240();
			if (!((Object)(object)val == (Object)null))
			{
				F1925 = val;
				F1926 = M2241;
				F1925.onInventoryStored = (InventoryStored)Delegate.Combine((Delegate)(object)F1925.onInventoryStored, (Delegate)(object)F1926);
			}
		}
	}

	private void M2240()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if ((Object)(object)F1925 != (Object)null && F1926 != null)
		{
			try
			{
				F1925.onInventoryStored = (InventoryStored)Delegate.Remove((Delegate)(object)F1925.onInventoryStored, (Delegate)(object)F1926);
			}
			catch
			{
			}
		}
		F1925 = null;
		F1926 = null;
	}

	private void M2241()
	{
		F1927 = Time.realtimeSinceStartup;
		if ((Object)(object)F1929 != (Object)null && F1927 - F1930 <= 1.2f)
		{
			F1928 = F1929;
			F1914.Outcome = "OPENED";
			LastActionName = "Opened " + F1933;
			LastActionTime = F1927;
			LastActionFailed = false;
			F1921 = "Opened " + F1933;
			F1929 = null;
		}
	}

	public float M2242()
	{
		float num = (Provider.isServer ? 20f : 19.95f);
		float num2 = Mathf.Clamp(F1910.ThroughWallInteractRange, 3f, num);
		if (F1910.ThroughWallInteractLegitReachCap)
		{
			return Mathf.Min(num2, 5.5f);
		}
		return num2;
	}

	public void M2243(bool P_0, ItemGrabber P_1)
	{
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Invalid comparison between Unknown and I4
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.inventory == (Object)null || !localPlayer.inventory.isStoring || localPlayer.inventory.isStorageTrunk)
		{
			F1928 = null;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if ((Object)(object)F1929 != (Object)null)
		{
			if (F1927 >= F1930 && (Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.inventory != (Object)null && localPlayer.inventory.isStoring && !localPlayer.inventory.isStorageTrunk)
			{
				F1928 = F1929;
				F1914.Outcome = "OPENED";
				LastActionFailed = false;
				F1929 = null;
			}
			else if (realtimeSinceStartup - F1930 > 0.65f)
			{
				LastActionTime = realtimeSinceStartup;
				LastActionFailed = true;
				if (F1931)
				{
					F1914.Outcome = "DROPPED_BY_SERVER_LOS";
					LastActionName = (string.IsNullOrEmpty(F1932) ? ("SERVER BLOCKED: " + F1933 + " (Struct Wall)") : ("SERVER BLOCKED: " + F1933 + " -> " + F1932));
					F1921 = (string.IsNullOrEmpty(F1932) ? ("Server blocked " + F1933 + " (Layer 28 Structure wall)") : ("Server blocked " + F1933 + " (LOS) — try " + F1932));
				}
				else
				{
					F1914.Outcome = "REJECTED_BY_SERVER";
					LastActionName = "REJECTED: " + F1933;
					F1921 = "Server did not open " + F1933 + " (in use / plugin / range)";
				}
				F1929 = null;
			}
		}
		bool flag = F1910.IsActive && (F1910.ThroughWallBedClaim || F1910.ThroughWallStorageOpen);
		if (!WorldState.InWorld || !flag)
		{
			M2240();
			F1934 = false;
			F1912 = default;
			BestClearStorage = default;
			F1911.Clear();
			ReachableBedsCount = 0;
			ReachableStoragesCount = 0;
			ClearStoragesCount = 0;
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			F1934 = false;
			F1912 = default;
			BestClearStorage = default;
			F1911.Clear();
			ReachableBedsCount = 0;
			ReachableStoragesCount = 0;
			ClearStoragesCount = 0;
			return;
		}
		if ((Object)(object)localPlayer.animator != (Object)null && (int)localPlayer.animator.gesture == 11)
		{
			F1934 = false;
			F1912 = default;
			BestClearStorage = default;
			F1911.Clear();
			ReachableBedsCount = 0;
			ReachableStoragesCount = 0;
			ClearStoragesCount = 0;
			return;
		}
		M2239(localPlayer);
		bool flag2 = (int)F1910.ThroughWallInteractKey != 0 && Input.GetKeyDown(F1910.ThroughWallInteractKey);
		bool flag3 = (int)F1910.ThroughWallInteractKey != 0 && Input.GetKey(F1910.ThroughWallInteractKey);
		bool flag4 = F1910.ThroughWallInteractUseInteractKey && (int)ControlsSettings.interact != 0 && Input.GetKeyDown(ControlsSettings.interact);
		bool flag5 = F1910.ThroughWallInteractUseInteractKey && (int)ControlsSettings.interact != 0 && Input.GetKey(ControlsSettings.interact);
		bool flag6 = flag2 | flag3 | flag4 | flag5;
		bool flag7 = F1910.ThroughWallBedClaim && F1910.ThroughWallBedAutoClaim && realtimeSinceStartup >= F1924 && realtimeSinceStartup >= F1922;
		int num = 527 + (F1910.ThroughWallBedClaim ? 1 : 0) + (F1910.ThroughWallStorageOpen ? 2 : 0) + (F1910.ThroughWallStorageAllowStructAttempt ? 4 : 0) + (F1910.ThroughWallInteractAcSafe ? 8 : 0) + (F1910.ThroughWallInteractLegitReachCap ? 16 : 0) + (F1910.ThroughWallBedAllowUnclaimOwn ? 32 : 0);
		num = num * 31 + Mathf.RoundToInt(F1910.ThroughWallInteractRange * 10f);
		num = num * 31 + Mathf.RoundToInt(F1910.ThroughWallInteractCone * 10f);
		num = num * 31 + (((Object)(object)localPlayer.stance != (Object)null) ? ((int)localPlayer.stance.stance) : 0);
		num = num * 31 + (((Object)(object)localPlayer.inventory != (Object)null && localPlayer.inventory.isStoring) ? 1 : 0);
		Vector3 position = ((Component)localPlayer).transform.position;
		Vector3 position2 = ((Component)instance).transform.position;
		Vector3 forward = ((Component)instance).transform.forward;
		if (!((!F1934 || realtimeSinceStartup >= F1938 || num != F1939) | flag6 | flag7))
		{
			Vector3 val = position - F1935;
			if (!(val.sqrMagnitude > 0.0225f))
			{
				val = position2 - F1936;
				if (!(val.sqrMagnitude > 0.0225f) && !(Vector3.Dot(forward, F1937) < 0.9996f))
				{
					if (F1912.Drop != null && (Object)(object)F1912.Drop.model == (Object)null)
					{
						F1912 = default;
					}
					goto IL_067a;
				}
			}
		}
		F1935 = position;
		F1936 = position2;
		F1937 = forward;
		F1939 = num;
		F1938 = realtimeSinceStartup + 0.055f;
		F1934 = true;
		F1912 = default;
		BestClearStorage = default;
		F1911.Clear();
		ReachableBedsCount = 0;
		ReachableStoragesCount = 0;
		ClearStoragesCount = 0;
		M2249(localPlayer, instance, out F1940, out F1941);
		F1912 = (F1940.Valid ? F1940 : F1941);
		goto IL_067a;
		IL_067a:
		T0194 t = F1940;
		if (t.Drop != null && (Object)(object)t.Drop.model == (Object)null)
		{
			t = default;
		}
		if (P_0 || (PlayerUI.window != null && PlayerUI.window.showCursor) || UiTheme.F0421 != null)
		{
			return;
		}
		if (flag7)
		{
			M2246(realtimeSinceStartup, localPlayer);
		}
		bool flag8 = flag2;
		bool flag9 = flag4;
		if (flag9)
		{
			Interactable interactable = PlayerInteract.interactable;
			if ((Object)(object)interactable != (Object)null && !(interactable is InteractableBed) && !(interactable is InteractableStorage) && (!t.Valid || (!t.OccludedByBarricade && !t.OccludedByStructure && t.AngleDeg > 7.5f && t.CamDistance > 4.2f)))
			{
				flag9 = false;
			}
			if (flag9 && P_1 != null && F1910.ThroughWallLoot && F1910.ThroughWallLootUseInteractKey && P_1.currentCandidate.Valid)
			{
				if (!t.Valid || (t.Kind == T0193.F1947 && !t.ServerLosClear) || P_1.currentCandidate.AngleDeg + 0.5f < t.AngleDeg)
				{
					flag9 = false;
				}
				else
				{
					P_1.F1995 = true;
				}
			}
		}
		if (!flag8 && !flag9)
		{
			bool flag10 = (Object)(object)localPlayer.inventory != (Object)null && localPlayer.inventory.isStoring && !localPlayer.inventory.isStorageTrunk;
			bool num2 = F1910.ThroughWallStorageOpen && F1910.ThroughWallStorageHoldAutoPeek && !flag10 && (Object)(object)F1929 == (Object)null && realtimeSinceStartup >= F1923;
			bool flag11 = flag3 || (flag5 && F1912.Valid && F1912.Kind == T0193.F1947);
			if ((num2 & flag11) && t.Valid && t.Kind == T0193.F1947 && t.ServerLosClear && t.CanActNow)
			{
				M2256(in t, realtimeSinceStartup, localPlayer);
			}
		}
		else if (t.Valid)
		{
			M2256(in t, realtimeSinceStartup, localPlayer);
		}
		else if (F1912.Valid)
		{
			if (F1912.Kind == T0193.F1946 && F1912.IsEnemyClaimed)
			{
				F1921 = "Enemy-claimed bed cannot be stolen (server-locked).";
			}
			else if (F1912.Kind == T0193.F1947 && F1912.IsLockedOrInUse)
			{
				F1921 = "Storage is locked or already in use.";
			}
			else if (F1912.Kind == T0193.F1947 && !F1912.ServerLosClear && !F1910.ThroughWallStorageAllowStructAttempt)
			{
				F1921 = (string.IsNullOrEmpty(F1912.PeekHint) ? "Blocked by solid Structure (enable Attempt Through Struct or peek)." : ("Blocked by Structure edge — try " + F1912.PeekHint + "."));
			}
		}
	}

	public bool ClaimNearestBed()
	{
		if (!WorldState.InWorld || !F1910.IsActive)
		{
			return false;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return false;
		}
		M2239(localPlayer);
		float num = M2242();
		float F1948 = float.MaxValue;
		T0194 F1949 = default;
		M2250(localPlayer, instance, num, 180f, 180f, delegate(in T0194 P_0)
		{
			if (P_0.Kind == T0193.F1946 && P_0.CanActNow && P_0.BodyDistance < F1948)
			{
				F1948 = P_0.BodyDistance;
				F1949 = P_0;
			}
		});
		if (!F1949.Valid)
		{
			F1921 = "No claimable bed in range.";
			return false;
		}
		return M2256(in F1949, Time.realtimeSinceStartup, localPlayer);
	}

	public bool OpenNearestStorage()
	{
		if (!WorldState.InWorld || !F1910.IsActive)
		{
			return false;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null)
		{
			return false;
		}
		M2239(localPlayer);
		float num = M2242();
		float F1950 = float.MaxValue;
		T0194 F1951 = default;
		M2250(localPlayer, instance, num, 180f, 90f, delegate(in T0194 P_0)
		{
			if (P_0.Kind == T0193.F1947 && P_0.CanActNow)
			{
				float num2 = P_0.BodyDistance + (P_0.IsLockedOrInUse ? 1000f : 0f) + (P_0.ServerLosClear ? 0f : 500f);
				if (num2 < F1950)
				{
					F1950 = num2;
					F1951 = P_0;
				}
			}
		});
		if (!F1951.Valid)
		{
			LastActionFailed = true;
			LastActionName = "No openable storage in 20m";
			LastActionTime = Time.realtimeSinceStartup;
			F1921 = "No openable storage in range.";
			return false;
		}
		return M2256(in F1951, Time.realtimeSinceStartup, localPlayer);
	}

	private void M2246(float P_0, Player P_1)
	{
		F1924 = P_0 + 0.45f;
		bool flag = false;
		float num = float.MaxValue;
		T0194 t = default;
		for (int i = 0; i < F1911.Count; i++)
		{
			T0194 t2 = F1911[i];
			if (t2.Kind == T0193.F1946 && t2.Valid && !((Object)(object)t2.Bed == (Object)null))
			{
				if (t2.IsOwnedByMe)
				{
					flag = true;
					break;
				}
				if (!t2.Bed.isClaimed && t2.CanActNow && t2.BodyDistance < num)
				{
					num = t2.BodyDistance;
					t = t2;
				}
			}
		}
		if (!flag && t.Valid && M2256(in t, P_0, P_1))
		{
			F1924 = P_0 + 1.45f;
		}
	}

	public bool CloseStorage()
	{
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)((localPlayer != null) ? localPlayer.inventory : null) == (Object)null || !localPlayer.inventory.isStoring)
		{
			F1928 = null;
			F1921 = "No remote storage open.";
			return false;
		}
		localPlayer.inventory.closeStorage();
		F1928 = null;
		F1921 = "Closed storage.";
		return true;
	}

	private static string M2248(CSteamID P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == CSteamID.Nil || Provider.clients == null)
		{
			return "";
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F1943)
		{
			F1943 = realtimeSinceStartup + 4f;
			F1942.Clear();
		}
		if (F1942.TryGetValue(P_0.m_SteamID, out var value))
		{
			return value;
		}
		string text = "";
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			if (val != null && val.playerID != null && val.playerID.steamID == P_0)
			{
				string text2 = ((!string.IsNullOrEmpty(val.playerID.characterName)) ? val.playerID.characterName : val.playerID.playerName);
				if (!string.IsNullOrEmpty(text2))
				{
					text = ((text2.Length > 14) ? text2.Substring(0, 14) : text2);
					break;
				}
			}
		}
		F1942[P_0.m_SteamID] = text;
		return text;
	}

	private void M2249(Player P_0, Camera P_1, out T0194 P_2, out T0194 P_3)
	{
		float num = M2242();
		float F1958 = Mathf.Clamp(F1910.ThroughWallInteractCone, 4f, 90f);
		T0194 F1960 = default;
		T0194 F1962 = default;
		T0194 F1963 = default;
		float F1964 = float.MaxValue;
		float F1965 = float.MaxValue;
		float F1966 = float.MaxValue;
		int F1967 = 0;
		int F1968 = 0;
		int F1969 = 0;
		M2250(P_0, P_1, num, 180f, F1958, delegate(in T0194 reference)
		{
			if (reference.Kind == T0193.F1946 && reference.CanActNow)
			{
				F1967++;
			}
			else if (reference.Kind == T0193.F1947)
			{
				if (reference.CanActNow)
				{
					F1968++;
				}
				if (!reference.IsLockedOrInUse && reference.ServerLosClear)
				{
					F1969++;
					if (reference.BodyDistance < F1966)
					{
						F1966 = reference.BodyDistance;
						F1963 = reference;
					}
				}
			}
			if (F1911.Count < 64 && reference.AngleDeg <= 95f && (reference.CanActNow || F1910.ThroughWallInteractShowLocked))
			{
				F1911.Add(reference);
			}
			if (!(reference.AngleDeg > F1958))
			{
				float num2 = (reference.IsLockedOrInUse ? 1000f : 0f);
				float num3 = (reference.ServerLosClear ? 0f : (reference.HasPeekSpot ? 60f : 260f));
				float num4 = reference.AngleDeg + reference.CamDistance * 0.14f + num2 + num3;
				if (reference.CanActNow)
				{
					if (num4 < F1964)
					{
						F1964 = num4;
						F1960 = reference;
					}
				}
				else if (F1910.ThroughWallInteractShowLocked && num4 < F1965)
				{
					F1965 = num4;
					F1962 = reference;
				}
			}
		});
		ReachableBedsCount = F1967;
		ReachableStoragesCount = F1968;
		ClearStoragesCount = F1969;
		BestClearStorage = F1963;
		P_2 = F1960;
		P_3 = F1962;
	}

	private void M2250(Player P_0, Camera P_1, float P_2, float P_3, float P_4, T0196 P_5)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		BarricadeRegion[,] regions = BarricadeManager.regions;
		if (regions == null)
		{
			return;
		}
		Vector3 position = ((Component)P_0).transform.position;
		Vector3 val = (((Object)(object)P_0.look != (Object)null) ? P_0.look.getEyesPosition() : (position + Vector3.up * 1.75f));
		Vector3 val2 = (((Object)(object)P_0.look != (Object)null) ? P_0.look.GetEyesPositionWithoutLeaning() : val);
		Vector3 position2 = ((Component)P_1).transform.position;
		Vector3 forward = ((Component)P_1).transform.forward;
		Vector3 right = ((Component)P_0).transform.right;
		Vector3 forward2 = ((Component)P_0).transform.forward;
		bool flag = (Object)(object)P_0.stance == (Object)null || (int)P_0.stance.stance == 3 || (int)P_0.stance.stance == 2;
		bool flag2 = (Object)(object)P_0.inventory != (Object)null && P_0.inventory.isStoring && P_0.inventory.isStorageTrunk;
		CSteamID client = Provider.client;
		CSteamID val3 = (((Object)(object)P_0.quests != (Object)null) ? P_0.quests.groupID : CSteamID.Nil);
		float num = P_2 * P_2;
		int num2 = 4;
		byte b = default;
		byte b2 = default;
		if (Regions.tryGetCoordinate(position, ref b, ref b2))
		{
			int bARRICADE_REGIONS = BarricadeManager.BARRICADE_REGIONS;
			int num3 = Math.Max(0, b - bARRICADE_REGIONS);
			int num4 = Math.Min(Regions.WORLD_SIZE - 1, b + bARRICADE_REGIONS);
			int num5 = Math.Max(0, b2 - bARRICADE_REGIONS);
			int num6 = Math.Min(Regions.WORLD_SIZE - 1, b2 + bARRICADE_REGIONS);
			for (int i = num3; i <= num4; i++)
			{
				for (int j = num5; j <= num6; j++)
				{
					BarricadeRegion val4 = regions[i, j];
					if (val4 != null && val4.drops != null && val4.drops.Count != 0)
					{
						M2251(val4.drops, position, val, val2, right, forward2, flag, flag2, position2, forward, num, P_3, P_4, ref num2, client, val3, P_5);
					}
				}
			}
		}
		IReadOnlyList<VehicleBarricadeRegion> vehicleRegions = BarricadeManager.vehicleRegions;
		if (vehicleRegions == null)
		{
			return;
		}
		for (int k = 0; k < vehicleRegions.Count; k++)
		{
			VehicleBarricadeRegion val5 = vehicleRegions[k];
			if (val5 != null && ((BarricadeRegion)val5).drops != null && ((BarricadeRegion)val5).drops.Count != 0)
			{
				M2251(((BarricadeRegion)val5).drops, position, val, val2, right, forward2, flag, flag2, position2, forward, num, P_3, P_4, ref num2, client, val3, P_5);
			}
		}
	}

	private void M2251(List<BarricadeDrop> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, bool P_6, bool P_7, Vector3 P_8, Vector3 P_9, float P_10, float P_11, float P_12, ref int P_13, CSteamID P_14, CSteamID P_15, T0196 P_16)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		bool throughWallBedClaim = F1910.ThroughWallBedClaim;
		bool throughWallStorageOpen = F1910.ThroughWallStorageOpen;
		if (!throughWallBedClaim && !throughWallStorageOpen)
		{
			return;
		}
		for (int i = 0; i < P_0.Count; i++)
		{
			BarricadeDrop val = P_0[i];
			if (val == null || (Object)(object)val.model == (Object)null || (Object)(object)val.interactable == (Object)null)
			{
				continue;
			}
			NetId netId = val.GetNetId();
			if (netId.IsNull())
			{
				continue;
			}
			object obj;
			if (!throughWallBedClaim)
			{
				obj = null;
			}
			else
			{
				Interactable interactable = val.interactable;
				obj = ((interactable is InteractableBed) ? interactable : null);
			}
			InteractableBed val2 = (InteractableBed)obj;
			object obj2;
			if (!throughWallStorageOpen || !((Object)(object)val2 == (Object)null))
			{
				obj2 = null;
			}
			else
			{
				Interactable interactable2 = val.interactable;
				obj2 = ((interactable2 is InteractableStorage) ? interactable2 : null);
			}
			InteractableStorage val3 = (InteractableStorage)obj2;
			if ((Object)(object)val2 == (Object)null && (Object)(object)val3 == (Object)null)
			{
				continue;
			}
			Transform val4 = (((Object)(object)val2 != (Object)null) ? ((Component)val2).transform : ((Component)val3).transform);
			if ((Object)(object)val4 == (Object)null)
			{
				continue;
			}
			Vector3 position = val4.position;
			if (float.IsNaN(position.x) || float.IsInfinity(position.x))
			{
				continue;
			}
			Vector3 val5 = position - P_1;
			float sqrMagnitude = val5.sqrMagnitude;
			if (sqrMagnitude > P_10)
			{
				continue;
			}
			Vector3 val6 = position + val4.up * 0.45f - P_8;
			float magnitude = val6.magnitude;
			float num = ((magnitude > 0.05f) ? Vector3.Angle(P_9, val6 / magnitude) : 0f);
			if (num > P_11)
			{
				continue;
			}
			float num2 = Mathf.Sqrt(sqrMagnitude);
			ushort assetId = (ushort)((val.asset != null) ? ((Asset)val.asset).id : 0);
			string text;
			if (val.asset != null && !string.IsNullOrEmpty(((ItemAsset)val.asset).itemName))
			{
				text = ((ItemAsset)val.asset).itemName;
			}
			else
			{
				text = (((Object)(object)val2 != (Object)null) ? "Bed" : "Storage");
			}
			if ((Object)(object)val2 != (Object)null)
			{
				bool flag = val2.isClaimed && val2.owner == P_14;
				bool flag2 = val2.checkClaim(P_14);
				bool flag3 = val2.isClaimed && !flag2;
				bool flag4 = !val2.isClaimed || (flag && F1910.ThroughWallBedAllowUnclaimOwn);
				bool canActNow = (!flag3 & flag4) && (!F1910.ThroughWallInteractAcSafe | flag2);
				bool flag5 = Physics.Linecast(P_2, position, RayMasks.BLOCK_BARRICADE_INTERACT_LOS | 0x8000000, (QueryTriggerInteraction)1);
				string statusTag;
				if (!flag3)
				{
					if (flag)
					{
						statusTag = (F1910.ThroughWallBedAllowUnclaimOwn ? "UNCLAIM" : "YOURS");
					}
					else
					{
						statusTag = (flag5 ? "CLAIM [WALL OK]" : "CLAIM");
					}
				}
				else
				{
					string text2 = M2248(val2.owner);
					statusTag = (string.IsNullOrEmpty(text2) ? "CLAIMED" : ("CLAIMED: " + text2));
				}
				P_16(new T0194
				{
					Valid = true,
					Kind = T0193.F1946,
					Drop = val,
					Bed = val2,
					Name = text,
					AssetId = assetId,
					WorldPos = position,
					BodyDistance = num2,
					CamDistance = magnitude,
					AngleDeg = num,
					ServerClaimable = flag2,
					IsOwnedByMe = flag,
					IsEnemyClaimed = flag3,
					ServerLosClear = true,
					OccludedByBarricade = flag5,
					OccludedByStructure = false,
					CanActNow = canActNow,
					StatusTag = statusTag
				});
			}
			else
			{
				if (!((Object)(object)val3 != (Object)null) || (!((Interactable)val3).checkInteractable() | P_7))
				{
					continue;
				}
				bool flag6 = !val3.checkStore(P_14, P_15);
				bool flag7 = M2252(P_2, position, val.model, out var val7);
				bool flag8 = !flag7;
				bool flag9 = Physics.Linecast(P_2, position, 202375168, (QueryTriggerInteraction)1);
				bool flag10 = false;
				string text3 = "";
				string text4 = "";
				string hitRootName = "";
				string text5 = "";
				float hitDistance = 0f;
				bool flag11 = false;
				Vector3 peekWorldSpot = default;
				string text6 = "";
				if (flag7)
				{
					val5 = val7.point - position;
					flag10 = val5.sqrMagnitude < 0.01f && Vector3.Dot(val7.normal, Vector3.up) > 0.8f;
					if ((Object)(object)val7.collider != (Object)null)
					{
						int layer = ((Component)val7.collider).gameObject.layer;
						text3 = LayerMask.LayerToName(layer);
						if (string.IsNullOrEmpty(text3))
						{
							text3 = (((uint)layer < 32u) ? F1944[layer] : layer.ToString());
						}
						text4 = ((Object)val7.collider).name ?? "";
						hitRootName = (((Object)(object)val7.transform != (Object)null && (Object)(object)val7.transform.root != (Object)null) ? ((Object)val7.transform.root).name : text4);
						text5 = M2253(val7.transform);
					}
					hitDistance = val7.distance;
					if (!flag6 && P_13 > 0 && num <= Math.Max(P_12, 28f) && num2 <= 14f)
					{
						P_13--;
						text6 = M2254(P_1, P_3, P_4, P_5, P_6, position, val.model, out flag11, out peekWorldSpot);
					}
				}
				bool throughWallStorageAllowStructAttempt = F1910.ThroughWallStorageAllowStructAttempt;
				bool num3 = !flag6 || !F1910.ThroughWallInteractAcSafe;
				bool flag12 = flag8 | throughWallStorageAllowStructAttempt;
				bool canActNow2 = num3 & flag12;
				bool flag13 = val3.isDisplay && val3.displayItem != null;
				string text7 = "";
				if (flag13)
				{
					ItemAsset asset = val3.displayItem.GetAsset();
					text7 = ((asset != null) ? asset.itemName : "Display Item");
				}
				string statusTag2;
				if (val3.isOpen && (Object)(object)val3.opener != (Object)(object)Player.LocalPlayer)
				{
					statusTag2 = "IN USE";
				}
				else if (flag6)
				{
					string text8 = M2248(val3.owner);
					string text9 = (string.IsNullOrEmpty(text8) ? "LOCKED" : ("LOCKED: " + text8));
					statusTag2 = ((!F1910.ThroughWallInteractAcSafe) ? (text9 + " [FORCE]") : text9);
				}
				else if (!flag7)
				{
					if (flag9)
					{
						statusTag2 = ((flag13 && F1910.ThroughWallStorageQuickGrab) ? "GRAB [BARRICADE OK]" : "OPEN [BARRICADE OK]");
					}
					else
					{
						statusTag2 = ((flag13 && F1910.ThroughWallStorageQuickGrab) ? "QUICK GRAB" : "OPEN");
					}
				}
				else
				{
					string text10;
					if (string.IsNullOrEmpty(text5))
					{
						text10 = (flag10 ? "FLOOR" : "STRUCT");
					}
					else
					{
						text10 = text5;
					}
					if (!flag11 || string.IsNullOrEmpty(text6))
					{
						statusTag2 = (throughWallStorageAllowStructAttempt ? ("TRY · SEALED: " + text10) : ("SEALED: " + text10));
					}
					else
					{
						statusTag2 = (throughWallStorageAllowStructAttempt ? ("TRY -> " + text6) : ("PEEK: " + text6));
					}
				}
				string text11 = ((flag13 && !string.IsNullOrEmpty(text7)) ? (text + " (" + text7 + ")") : text);
				if (!flag13 && val3.items != null && val3.items.getItemCount() > 0)
				{
					text11 = $"{text11} [{val3.items.getItemCount()}]";
				}
				P_16(new T0194
				{
					Valid = true,
					Kind = T0193.F1947,
					Drop = val,
					Storage = val3,
					Name = text11,
					AssetId = assetId,
					WorldPos = position,
					BodyDistance = num2,
					CamDistance = magnitude,
					AngleDeg = num,
					IsLockedOrInUse = flag6,
					ServerLosClear = flag8,
					OccludedByBarricade = flag9,
					OccludedByStructure = flag7,
					IsFloorSkinHit = flag10,
					CanActNow = canActNow2,
					IsDisplayItem = flag13,
					DisplayItemName = text7,
					HasPeekSpot = flag11,
					PeekWorldSpot = peekWorldSpot,
					PeekHint = text6,
					StatusTag = statusTag2,
					HitLayerName = text3,
					HitColliderName = text4,
					HitRootName = hitRootName,
					HitDistance = hitDistance
				});
			}
		}
	}

	public static bool M2252(Vector3 P_0, Vector3 P_1, Transform P_2, out RaycastHit P_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (!Physics.Linecast(P_0, P_1, ref P_3, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1))
		{
			return false;
		}
		if ((Object)(object)P_2 == (Object)null || (Object)(object)P_3.transform == (Object)null)
		{
			return true;
		}
		if ((Object)(object)P_3.transform != (Object)(object)P_2 && !P_3.transform.IsChildOf(P_2))
		{
			return true;
		}
		Vector3 val = P_1 - P_0;
		float magnitude = val.magnitude;
		if (magnitude < 0.01f)
		{
			P_3 = default;
			return false;
		}
		RaycastHit[] array = Physics.RaycastAll(P_0, val / magnitude, magnitude, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1);
		float num = float.MaxValue;
		bool result = false;
		RaycastHit val2 = default;
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit val3 = array[i];
			if ((!((Object)(object)val3.transform != (Object)null) || (!((Object)(object)val3.transform == (Object)(object)P_2) && !val3.transform.IsChildOf(P_2))) && val3.distance < num)
			{
				num = val3.distance;
				val2 = val3;
				result = true;
			}
		}
		P_3 = val2;
		return result;
	}

	private static string M2253(Transform P_0)
	{
		Transform val = P_0;
		while ((Object)(object)val != (Object)null)
		{
			StructureDrop val2 = StructureManager.FindStructureByRootTransform(val);
			if (val2 != null)
			{
				if (val2.asset != null && !string.IsNullOrEmpty(((ItemAsset)val2.asset).itemName))
				{
					return ((ItemAsset)val2.asset).itemName;
				}
				return "Structure";
			}
			val = val.parent;
		}
		return "";
	}

	private static string M2254(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, bool P_4, Vector3 P_5, Transform P_6, out bool P_7, out Vector3 P_8)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		P_7 = false;
		P_8 = default;
		Vector3 val = new Vector3(P_2.x, 0f, P_2.z);
		val = ((val.sqrMagnitude > 0.001f) ? val.normalized : Vector3.right);
		Vector3 val2 = new Vector3(P_3.x, 0f, P_3.z);
		val2 = ((val2.sqrMagnitude > 0.001f) ? val2.normalized : Vector3.forward);
		Vector3 val3 = P_0 + Vector3.up * 1.75f;
		Vector3 val4 = P_0 + Vector3.up * 1.2f;
		Vector3 val5 = P_0 + Vector3.up * 0.35f;
		Vector3 val6 = val3 - val * 0.598f - Vector3.up * 0.105f;
		Vector3 val7 = val3 + val * 0.598f - Vector3.up * 0.105f;
		if (!Physics.Linecast(val3, val6, RayMasks.BLOCK_LEAN, (QueryTriggerInteraction)1) && !M2252(val6, P_5, P_6, out var val8))
		{
			P_7 = true;
			P_8 = val6;
			return "LEAN [Q]";
		}
		if (!Physics.Linecast(val3, val7, RayMasks.BLOCK_LEAN, (QueryTriggerInteraction)1) && !M2252(val7, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val7;
			return "LEAN [E]";
		}
		if (P_4 && !M2252(val4, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val4;
			return "CROUCH";
		}
		Vector3 val9 = val4 - val * 0.41f - Vector3.up * 0.072f;
		Vector3 val10 = val4 + val * 0.41f - Vector3.up * 0.072f;
		if (!Physics.Linecast(val4, val9, RayMasks.BLOCK_LEAN, (QueryTriggerInteraction)1) && !M2252(val9, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val9;
			return "CROUCH + Q";
		}
		if (!Physics.Linecast(val4, val10, RayMasks.BLOCK_LEAN, (QueryTriggerInteraction)1) && !M2252(val10, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val10;
			return "CROUCH + E";
		}
		if (!M2252(val5, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val5;
			return "PRONE";
		}
		Vector3 val11 = val3 + Vector3.up * 0.72f;
		if (!Physics.Linecast(val3, val11, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1) && !M2252(val11, P_5, P_6, out val8))
		{
			P_7 = true;
			P_8 = val11;
			return "JUMP";
		}
		float[] array = new float[3] { 0.75f, 1.5f, 2.25f };
		foreach (float num in array)
		{
			for (int j = 0; j < 8; j++)
			{
				float num2 = (float)j * ((float)Math.PI / 4f);
				Vector3 val12 = (val * Mathf.Sin(num2) + val2 * Mathf.Cos(num2)) * num;
				Vector3 val13 = val3 + val12;
				if (!Physics.Linecast(P_1, val13, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1) && !M2252(val13, P_5, P_6, out val8))
				{
					P_7 = true;
					P_8 = val13;
					return M2255(val12, val, val2, num, false);
				}
				Vector3 val14 = val4 + val12;
				if (!Physics.Linecast(val4, val14, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1) && !M2252(val14, P_5, P_6, out val8))
				{
					P_7 = true;
					P_8 = val14;
					return M2255(val12, val, val2, num, true);
				}
			}
		}
		return "";
	}

	private static string M2255(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, bool P_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Dot(P_0, P_1);
		float num2 = Vector3.Dot(P_0, P_2);
		string arg;
		if (Mathf.Abs(num) >= Mathf.Abs(num2) * 1.4f)
		{
			arg = ((num > 0f) ? "STEP [D]" : "STEP [A]");
		}
		else if (Mathf.Abs(num2) >= Mathf.Abs(num) * 1.4f)
		{
			arg = ((num2 > 0f) ? "STEP [W]" : "STEP [S]");
		}
		else
		{
			arg = ((num2 >= 0f) ? "W" : "S") + "+" + ((num >= 0f) ? "D" : "A");
		}
		if (!P_4)
		{
			return $"{arg} {P_3:0.0}m";
		}
		return $"{arg} {P_3:0.0}m+CROUCH";
	}

	private bool M2256(in T0194 P_0, float P_1, Player P_2)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		if (!P_0.Valid || (Object)(object)P_2 == (Object)null || (Object)(object)P_2.life == (Object)null || P_2.life.isDead)
		{
			return false;
		}
		float num = M2242();
		Vector3 val = P_0.WorldPos - ((Component)P_2).transform.position;
		if (val.sqrMagnitude > num * num + 0.04f)
		{
			return false;
		}
		NetId netId;
		if (P_0.Kind == T0193.F1946)
		{
			InteractableBed bed = P_0.Bed;
			if (!((Object)(object)bed == (Object)null))
			{
				netId = ((Interactable)bed).GetNetId();
				if (!netId.IsNull())
				{
					if (P_1 < F1922 || !bed.isClaimable)
					{
						return false;
					}
					if (F1910.ThroughWallInteractAcSafe && !bed.checkClaim(Provider.client))
					{
						return false;
					}
					bool flag = bed.isClaimed && bed.owner == Provider.client;
					bed.ClientClaim();
					F1922 = P_1 + 1.15f;
					LastActionName = (flag ? ("Unclaimed " + P_0.Name) : ("Claimed " + P_0.Name));
					LastActionTime = P_1;
					LastActionFailed = false;
					F1921 = $"{LastActionName} ({P_0.BodyDistance:0.#}m)";
					return true;
				}
			}
			return false;
		}
		if (P_0.Kind == T0193.F1947)
		{
			InteractableStorage storage = P_0.Storage;
			if (!((Object)(object)storage == (Object)null))
			{
				netId = ((Interactable)storage).GetNetId();
				if (!netId.IsNull() && ((Interactable)storage).checkInteractable())
				{
					if (P_1 < F1923)
					{
						return false;
					}
					if ((Object)(object)P_2.inventory != (Object)null && P_2.inventory.isStoring && P_2.inventory.isStorageTrunk)
					{
						return false;
					}
					if (F1910.ThroughWallInteractAcSafe)
					{
						CSteamID val2 = (((Object)(object)P_2.quests != (Object)null) ? P_2.quests.groupID : CSteamID.Nil);
						if (!storage.checkStore(Provider.client, val2))
						{
							return false;
						}
					}
					if (!F1910.ThroughWallStorageAllowStructAttempt && P_0.OccludedByStructure)
					{
						return false;
					}
					bool flag2 = storage.isDisplay && storage.displayItem != null && F1910.ThroughWallStorageQuickGrab;
					if (Provider.isServer && !Dedicator.IsDedicatedServer && P_0.OccludedByStructure && !flag2 && (Object)(object)P_2.inventory != (Object)null)
					{
						P_2.inventory.openStorage(storage);
						F1928 = storage;
						F1929 = null;
						F1923 = P_1 + 0.34f;
						F1914 = new T0195
						{
							Valid = true,
							Name = P_0.Name,
							AssetId = P_0.AssetId,
							NetId = ((Interactable)storage).GetNetId().id,
							BodyDistance = P_0.BodyDistance,
							QuickGrab = false,
							HadStructHit = true,
							IsFloorSkinHit = P_0.IsFloorSkinHit,
							HitLayerName = (P_0.HitLayerName ?? ""),
							HitColliderName = (P_0.HitColliderName ?? ""),
							HitRootName = (P_0.HitRootName ?? ""),
							PeekHint = (P_0.PeekHint ?? ""),
							SentAt = P_1,
							Outcome = "OPENED_SP_DIRECT"
						};
						LastActionName = "Opened " + P_0.Name;
						LastActionTime = P_1;
						LastActionFailed = false;
						F1921 = $"{LastActionName} ({P_0.BodyDistance:0.#}m)";
						return true;
					}
					storage.ClientInteract(flag2);
					F1923 = P_1 + 0.34f;
					F1914 = new T0195
					{
						Valid = true,
						Name = P_0.Name,
						AssetId = P_0.AssetId,
						NetId = ((Interactable)storage).GetNetId().id,
						BodyDistance = P_0.BodyDistance,
						QuickGrab = flag2,
						HadStructHit = P_0.OccludedByStructure,
						IsFloorSkinHit = P_0.IsFloorSkinHit,
						HitLayerName = (P_0.HitLayerName ?? ""),
						HitColliderName = (P_0.HitColliderName ?? ""),
						HitRootName = (P_0.HitRootName ?? ""),
						PeekHint = (P_0.PeekHint ?? ""),
						SentAt = P_1,
						Outcome = (flag2 ? "QuickGrabSent" : "Pending")
					};
					if (!flag2)
					{
						F1929 = storage;
						F1930 = P_1;
						F1931 = P_0.OccludedByStructure;
						F1932 = P_0.PeekHint ?? "";
						F1933 = P_0.Name;
					}
					LastActionFailed = false;
					ThroughWallInteract throughWallInteract = this;
					string lastActionName;
					if (flag2)
					{
						lastActionName = "Quick-Grab " + P_0.DisplayItemName;
					}
					else
					{
						lastActionName = (P_0.OccludedByStructure ? ("Checking Server LOS: " + P_0.Name + "...") : ("Opened " + P_0.Name));
					}
					throughWallInteract.LastActionName = lastActionName;
					LastActionTime = P_1;
					F1921 = $"{LastActionName} ({P_0.BodyDistance:0.#}m)";
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public void DrawOverlay(Camera P_0, bool P_1, bool P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type != 7)
		{
			return;
		}
		bool flag = F1910.ThroughWallBedClaim || F1910.ThroughWallStorageOpen;
		if (!WorldState.InWorld || !F1910.IsActive || !flag || !F1910.ThroughWallInteractHighlight || (P_1 | P_2) || !F1910.IsEspAllowed || !F1910.IsHudAllowed || (Object)(object)P_0 == (Object)null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer != (Object)null && (Object)(object)localPlayer.inventory != (Object)null && localPlayer.inventory.isStoring && !localPlayer.inventory.isStorageTrunk)
		{
			InteractableStorage val = (((Object)(object)localPlayer.inventory.storage != (Object)null) ? localPlayer.inventory.storage : F1928);
			if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).transform != (Object)null && val.shouldCloseWhenOutsideRange)
			{
				float num = Vector3.Distance(((Component)localPlayer).transform.position, ((Component)val).transform.position);
				Color val2;
				if (num >= 17.5f)
				{
					val2 = UiTheme.F0344;
				}
				else
				{
					val2 = ((num >= 14.5f) ? UiTheme.F0345 : UiTheme.F0343);
				}
				GraphicsDraw.DrawText((float)Screen.width * 0.5f, 32f, $"Storage open · {num:0.0} / 20m", val2);
			}
		}
		else if (F1910.ThroughWallStorageOpen && ClearStoragesCount > 0 && BestClearStorage.Valid)
		{
			Color val3 = Color32.op_Implicit(new Color32((byte)104, (byte)214, (byte)168, byte.MaxValue));
			string text = $"{ClearStoragesCount} reachable · {BestClearStorage.Name} · {BestClearStorage.BodyDistance:0.0}m ({BestClearStorage.AngleDeg:0} deg)";
			GraphicsDraw.DrawText((float)Screen.width * 0.5f, 32f, text, val3);
		}
		if (GraphicsDraw.BeginGl2D())
		{
			try
			{
				for (int i = 0; i < F1911.Count; i++)
				{
					T0194 t = F1911[i];
					bool flag2 = F1912.Valid && t.Drop == F1912.Drop;
					if (!GraphicsDraw.WorldToScreen(P_0, t.WorldPos, out var val4) || !GraphicsDraw.IsPointOnScreen(val4, 80f))
					{
						continue;
					}
					Color val5 = M2258(in t);
					float num2 = (flag2 ? 12f : 5.5f);
					if (flag2)
					{
						GraphicsDraw.DrawCornerBox(val4.x - num2, val4.y - num2, num2 * 2f, num2 * 2f, val5);
						GraphicsDraw.DrawLineGl(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), val4, new Color(val5.r, val5.g, val5.b, 0.24f), 1f);
						if (!t.ServerLosClear && t.HasPeekSpot && GraphicsDraw.WorldToScreen(P_0, t.PeekWorldSpot, out var val6) && GraphicsDraw.IsPointOnScreen(val6, 80f))
						{
							Color val7 = Color32.op_Implicit(new Color32((byte)108, (byte)206, (byte)232, byte.MaxValue));
							GraphicsDraw.DrawLineGl(val4, val6, new Color(val7.r, val7.g, val7.b, 0.48f), 1.1f);
							GraphicsDraw.FillRoundedRect(val6.x - 7f, val6.y - 7f, 14f, 14f, val7, 1.25f);
						}
					}
					else
					{
						Color val8 = new Color(val5.r, val5.g, val5.b, t.CanActNow ? 0.55f : 0.32f);
						GraphicsDraw.FillRoundedRect(val4.x - num2, val4.y - num2, num2 * 2f, num2 * 2f, val8, 1.1f);
					}
				}
			}
			finally
			{
				GraphicsDraw.EndGl();
			}
		}
		if (F1912.Valid && GraphicsDraw.WorldToScreen(P_0, F1912.WorldPos, out var val9) && GraphicsDraw.IsPointOnScreen(val9, 80f))
		{
			Color val10 = M2258(in F1912);
			string text2;
			if ((int)F1910.ThroughWallInteractKey != 0)
			{
				text2 = ((object)F1910.ThroughWallInteractKey/*cast due to constrained. prefix*/).ToString();
			}
			else
			{
				text2 = ((F1910.ThroughWallInteractUseInteractKey && (int)ControlsSettings.interact != 0) ? ((object)ControlsSettings.interact/*cast due to constrained. prefix*/).ToString() : "Key");
			}
			string text3 = (F1912.CanActNow ? (text2 + " · ") : "");
			string text4 = (string.IsNullOrEmpty(F1912.StatusTag) ? "" : (" · " + F1912.StatusTag));
			string text5 = $"{text3}{F1912.Name} · {F1912.BodyDistance:0.#}m{text4}";
			GraphicsDraw.DrawText(val9.x, val9.y - 22f, text5, val10);
			if (!F1912.ServerLosClear && F1912.HasPeekSpot && GraphicsDraw.WorldToScreen(P_0, F1912.PeekWorldSpot, out var val11) && GraphicsDraw.IsPointOnScreen(val11, 80f))
			{
				GraphicsDraw.DrawText(val11.x, val11.y - 16f, "Peek · " + F1912.PeekHint, Color32.op_Implicit(new Color32((byte)108, (byte)206, (byte)232, byte.MaxValue)));
			}
		}
		if (realtimeSinceStartup - LastActionTime < 2.4f && !string.IsNullOrEmpty(LastActionName))
		{
			float num3 = Mathf.Clamp01(1f - (realtimeSinceStartup - LastActionTime) / 2.4f);
			Color val12 = (LastActionFailed ? UiTheme.F0344 : UiTheme.F0343);
			Color val13 = new Color(val12.r, val12.g, val12.b, num3);
			GraphicsDraw.DrawText((float)Screen.width * 0.5f, (float)Screen.height * 0.5f + 62f, LastActionName, val13);
		}
	}

	private Color M2258(in T0194 P_0)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.Kind == T0193.F1946)
		{
			if (P_0.IsEnemyClaimed)
			{
				return UiTheme.F0344;
			}
			if (P_0.IsOwnedByMe)
			{
				return Color32.op_Implicit(new Color32((byte)82, (byte)186, byte.MaxValue, byte.MaxValue));
			}
			return UiTheme.F0343;
		}
		if (P_0.IsLockedOrInUse)
		{
			return UiTheme.F0344;
		}
		if (!P_0.ServerLosClear)
		{
			return Color32.op_Implicit((Color32)(P_0.HasPeekSpot ? new Color32((byte)56, (byte)232, byte.MaxValue, byte.MaxValue) : (F1910.ThroughWallStorageAllowStructAttempt ? new Color32(byte.MaxValue, (byte)198, (byte)72, byte.MaxValue) : Color32.op_Implicit(UiTheme.F0345))));
		}
		if (P_0.OccludedByBarricade)
		{
			return Color32.op_Implicit(new Color32((byte)72, (byte)224, (byte)168, byte.MaxValue));
		}
		return UiTheme.F0343;
	}
}
