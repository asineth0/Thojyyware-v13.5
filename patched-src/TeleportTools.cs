using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

public class TeleportTools
{
	[Serializable]
	[CompilerGenerated]
	private sealed class T0191
	{
		public static readonly T0191 _003C_003E9 = new T0191();

		public static Comparison<(string name, Vector3 pos)> _003C_003E9__13_0;

		internal int M2236((string name, Vector3 pos) P_0, (string name, Vector3 pos) P_1)
		{
			return string.Compare(P_0.name, P_1.name, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly CheatConfig F1904;

	private readonly List<InteractableVehicle> F1905 = new List<InteractableVehicle>();

	private readonly List<(string name, Vector3 pos)> F1906 = new List<(string, Vector3)>();

	private bool F1907;

	public string F1908 = "";

	public string F1909 = "";

	private static Player P => Player.LocalPlayer;

	public TeleportTools(CheatConfig P_0)
	{
		F1904 = P_0;
	}

	public void M2216()
	{
		F1907 = false;
		F1906.Clear();
	}

	private bool M2217(Vector3 P_0, string P_1)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F1909 = "Singleplayer only";
			return false;
		}
		if ((Object)(object)P == (Object)null || (Object)(object)P.movement == (Object)null || (Object)(object)P.look == (Object)null)
		{
			return false;
		}
		if ((Object)(object)P.movement.getVehicle() != (Object)null)
		{
			VehicleManager.exitVehicle();
		}
		P.teleportToLocationUnsafe(P_0 + Vector3.up * 0.6f, P.look.yaw);
		F1909 = $"Teleported to {P_1} ({P_0.x:0}, {P_0.y:0}, {P_0.z:0})";
		return true;
	}

	public static bool M2218(float P_0, float P_1, out Vector3 P_2, bool P_3 = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(P_0, 1024f, P_1);
		bool flag = false;
		P_2 = new Vector3(P_0, 60f, P_1);
		int num = RayMasks.BLOCK_COLLISION & -2359809;
		RaycastHit[] array = Physics.RaycastAll(val, Vector3.down, 2048f, num, (QueryTriggerInteraction)1);
		if (array != null && array.Length != 0)
		{
			float num2 = float.MinValue;
			for (int i = 0; i < array.Length; i++)
			{
				if ((!((Object)(object)array[i].collider != (Object)null) || !(((Object)((Component)array[i].collider).gameObject).name == "thojyy_water_platform")) && array[i].point.y > num2)
				{
					num2 = array[i].point.y;
					P_2 = array[i].point;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			float height = LevelGround.getHeight(new Vector3(P_0, 0f, P_1));
			P_2 = new Vector3(P_0, height, P_1);
		}
		if (P_3 && PlayerCheats.M1594(new Vector3(P_0, P_2.y + 0.5f, P_1), out var num3) && num3 > P_2.y)
		{
			P_2 = new Vector3(P_0, num3 + 0.15f, P_1);
			return true;
		}
		return flag;
	}

	public void TeleportTo(float P_0, float P_1, string P_2 = "Map Point")
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F1909 = "Singleplayer only";
		}
		else
		{
			if ((Object)(object)P == (Object)null)
			{
				return;
			}
			M2218(P_0, P_1, out var val, F1904.JesusMode);
			InteractableVehicle val2 = (((Object)(object)P.movement != (Object)null) ? P.movement.getVehicle() : null);
			if ((Object)(object)val2 != (Object)null && val2.isDriver)
			{
				Vector3 position = val + Vector3.up * 1.4f;
				((Component)val2).transform.position = position;
				Rigidbody val3 = default;
				if (((Component)val2).TryGetComponent<Rigidbody>(out val3))
				{
					val3.position = position;
					val3.velocity = Vector3.zero;
					val3.angularVelocity = Vector3.zero;
				}
				F1909 = $"Warped vehicle to {P_2} ({val.x:0}, {val.y:0}, {val.z:0})";
			}
			else
			{
				M2217(val, P_2);
			}
		}
	}

	public static void M2220(List<(string name, Vector3 pos)> P_0)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		P_0.Clear();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		LocationDevkitNodeSystem val = LocationDevkitNodeSystem.Get();
		if (val != null)
		{
			IReadOnlyList<LocationDevkitNode> allNodes = val.GetAllNodes();
			if (allNodes != null)
			{
				foreach (LocationDevkitNode item in allNodes)
				{
					if (!((Object)(object)item == (Object)null) && !string.IsNullOrWhiteSpace(item.locationName) && hashSet.Add(item.locationName.Trim()))
					{
						P_0.Add((item.locationName.Trim(), ((Component)item).transform.position));
					}
				}
			}
		}
		P_0.Sort(((string name, Vector3 pos) tuple, (string name, Vector3 pos) tuple2) => string.Compare(tuple.name, tuple2.name, StringComparison.OrdinalIgnoreCase));
	}

	public IReadOnlyList<(string name, Vector3 pos)> M2221()
	{
		if (!F1907)
		{
			F1907 = true;
			M2220(F1906);
		}
		return F1906;
	}

	public void M2222(string P_0, Vector3 P_1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!M2218(P_1.x, P_1.z, out var val))
		{
			val = P_1;
		}
		M2217(val, P_0);
	}

	public void TeleportToMapMarker()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P == (Object)null) && !((Object)(object)P.quests == (Object)null))
		{
			if (!P.quests.isMarkerPlaced)
			{
				F1909 = "No map marker placed - press M and right-click on the map";
				return;
			}
			Vector3 markerPosition = P.quests.markerPosition;
			TeleportTo(markerPosition.x, markerPosition.z, "Map Marker");
		}
	}

	public void TeleportToCrosshair()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null)
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			RaycastHit val = default;
			if (Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, out val, 2500f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1))
			{
				M2217(val.point + val.normal * 0.35f, "Crosshair");
			}
			else
			{
				F1909 = "No surface under crosshair within range";
			}
		}
	}

	public void M2225(float P_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null)
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		Vector3 forward = ((Component)instance).transform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude < 0.0001f)
		{
			forward = ((Component)P).transform.forward;
			forward.y = 0f;
		}
		if (!(forward.sqrMagnitude < 0.0001f))
		{
			forward.Normalize();
			Vector3 position = ((Component)P).transform.position;
			Vector3 val = position + forward * P_0;
			RaycastHit val2 = default;
			if (Physics.Raycast(position + Vector3.up * 0.9f, forward, out val2, P_0, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1))
			{
				float num = Mathf.Max(0f, val2.distance - 0.45f);
				val = position + forward * num;
			}
			RaycastHit val3 = default;
			Vector3 val4;
			if (Physics.Raycast(val + Vector3.up * 2.2f, Vector3.down, out val3, 6f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1))
			{
				val.y = val3.point.y;
			}
			else if (!Physics.Raycast(val + Vector3.up * 0.9f, Vector3.up, 32f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1) && M2218(val.x, val.z, out val4) && Mathf.Abs(val4.y - val.y) < 4f)
			{
				val = val4;
			}
			M2217(val, $"{P_0:0}m forward");
		}
	}

	public void M2226(float P_0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P == (Object)null))
		{
			M2217(((Component)P).transform.position + Vector3.up * P_0, $"{P_0:0}m up");
		}
	}

	public void TeleportToGround()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P == (Object)null))
		{
			Vector3 position = ((Component)P).transform.position;
			if (M2218(position.x, position.z, out var val))
			{
				M2217(val, "Ground");
			}
		}
	}

	public void TeleportToClaimedBed()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1909 = "Singleplayer only";
		}
		else if (!((Object)(object)P == (Object)null))
		{
			PlayerMovement movement = P.movement;
			if ((Object)(object)((movement != null) ? movement.getVehicle() : null) != (Object)null)
			{
				VehicleManager.exitVehicle();
			}
			F1909 = (P.teleportToBed() ? "Teleported to claimed bed" : "No claimed bed found");
		}
	}

	public void M2229()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null)
		{
			return;
		}
		F1905.Clear();
		VehicleManager.getVehiclesInRadius(((Component)P).transform.position, 25000000f, F1905);
		InteractableVehicle val = null;
		float num = float.MaxValue;
		foreach (InteractableVehicle item in F1905)
		{
			if (!((Object)(object)item == (Object)null) && !item.isExploded && !item.anySeatsOccupied)
			{
				Vector3 val2 = ((Component)item).transform.position - ((Component)P).transform.position;
				float sqrMagnitude = val2.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					val = item;
				}
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			F1909 = "No unoccupied vehicle found";
		}
		else
		{
			M2217(((Component)val).transform.position + ((Component)val).transform.right * 2.5f, (val.asset != null) ? val.asset.vehicleName : "Vehicle");
		}
	}

	public void M2230()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null)
		{
			return;
		}
		Carepackage[] array = Object.FindObjectsOfType<Carepackage>();
		if (array == null || array.Length == 0)
		{
			F1909 = "No active airdrop found";
			return;
		}
		Carepackage val = null;
		float num = float.MaxValue;
		Carepackage[] array2 = array;
		foreach (Carepackage val2 in array2)
		{
			if (!((Object)(object)val2 == (Object)null))
			{
				Vector3 val3 = ((Component)val2).transform.position - ((Component)P).transform.position;
				float sqrMagnitude = val3.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					val = val2;
				}
			}
		}
		if (!((Object)(object)val == (Object)null))
		{
			Vector3 val4 = ((Component)val).transform.position;
			if (M2218(val4.x, val4.z, out var val5) && Mathf.Abs(val4.y - val5.y) < 8f)
			{
				val4 = val5;
			}
			M2217(val4 + Vector3.right * 2f, "Airdrop");
		}
	}

	public void M2231()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null || ZombieManager.regions == null)
		{
			return;
		}
		Zombie val = null;
		float num = float.MaxValue;
		ZombieRegion[] regions = ZombieManager.regions;
		foreach (ZombieRegion val2 in regions)
		{
			if (((val2 != null) ? val2.zombies : null) == null)
			{
				continue;
			}
			foreach (Zombie zombie in val2.zombies)
			{
				if (!((Object)(object)zombie == (Object)null) && !zombie.isDead && (zombie.isMega || zombie.isBoss))
				{
					Vector3 val3 = ((Component)zombie).transform.position - ((Component)P).transform.position;
					float sqrMagnitude = val3.sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						val = zombie;
					}
				}
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			F1909 = "No live Mega or Boss zombie on map";
		}
		else
		{
			M2217(((Component)val).transform.position - ((Component)val).transform.forward * 6f, PlayerInfoEsp.GetZombieName(val));
		}
	}

	private static bool M2232(string P_0, out float P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			P_1 = 0f;
			return false;
		}
		return float.TryParse(P_0.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out P_1);
	}

	public void SaveWaypoint(string P_0, string P_1, string P_2)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P == (Object)null)
		{
			return;
		}
		if (!M2232(P_0, out var num) || !M2232(P_2, out var num2))
		{
			F1909 = "Invalid X / Z coordinates";
			return;
		}
		Vector3 val;
		if (M2232(P_1, out var num3))
		{
			val = new Vector3(num, num3, num2);
		}
		else
		{
			M2218(num, num2, out val);
		}
		M2217(val, "Coordinates");
	}

	public void TeleportToWaypoint(int P_0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P == (Object)null) && P_0 >= 0 && P_0 < F1904.SavedPositions.Length)
		{
			F1904.SavedPositions[P_0] = ((Component)P).transform.position;
			F1904.SavedPositionUsed[P_0] = true;
			F1904.Save();
			F1909 = "Saved waypoint: " + F1904.SavedPositionNames[P_0];
		}
	}

	public void M2235(int P_0)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P == (Object)null) && P_0 >= 0 && P_0 < F1904.SavedPositions.Length)
		{
			if (!F1904.SavedPositionUsed[P_0])
			{
				F1909 = $"Slot {P_0 + 1} is empty";
			}
			else
			{
				M2217(F1904.SavedPositions[P_0], F1904.SavedPositionNames[P_0]);
			}
		}
	}
}
