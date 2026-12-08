using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

public class ZombieTools
{
	[Serializable]
	[CompilerGenerated]
	private sealed class T0116
	{
		public static readonly T0116 _003C_003E9 = new T0116();

		public static Predicate<AnimalAsset> _003C_003E9__20_0;

		public static Comparison<AnimalAsset> _003C_003E9__20_1;

		internal bool M1380(AnimalAsset P_0)
		{
			if (P_0 != null && !string.IsNullOrEmpty(P_0.animalName))
			{
				return ((Asset)P_0).id == 0;
			}
			return true;
		}

		internal int M1381(AnimalAsset P_0, AnimalAsset P_1)
		{
			return string.Compare(P_0.animalName, P_1.animalName, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static readonly (string name, EZombieSpeciality spec)[] ZombieSpecialities = new (string, EZombieSpeciality)[19]
	{
		("Normal Walker", (EZombieSpeciality)1),
		("Mega Zombie", (EZombieSpeciality)2),
		("Sprinter", (EZombieSpeciality)4),
		("Crawler", (EZombieSpeciality)3),
		("Burner", (EZombieSpeciality)7),
		("Acid Spitter", (EZombieSpeciality)8),
		("Flanker (Invisible)", (EZombieSpeciality)6),
		("Spirit", (EZombieSpeciality)14),
		("Red Volatile", (EZombieSpeciality)17),
		("Blue Volatile", (EZombieSpeciality)18),
		("Boss: Fire", (EZombieSpeciality)11),
		("Boss: Electric", (EZombieSpeciality)9),
		("Boss: Wind", (EZombieSpeciality)10),
		("Boss: Magma", (EZombieSpeciality)13),
		("Boss: Nuclear", (EZombieSpeciality)16),
		("Boss: Spirit", (EZombieSpeciality)15),
		("Boss: Elver Stomper", (EZombieSpeciality)19),
		("Boss: Kuwait", (EZombieSpeciality)20),
		("Boss: Buak Final", (EZombieSpeciality)24)
	};

	private readonly CheatConfig config;

	private readonly List<Zombie> zombieBuffer = new List<Zombie>();

	private readonly List<AnimalAsset> animalAssets = new List<AnimalAsset>();

	private readonly List<AnimalAsset> animalResults = new List<AnimalAsset>();

	private string F1114;

	private float F1115;

	public int selectedIndex;

	public string animalQuery = "";

	public string lastMessage = "";

	public IReadOnlyList<AnimalAsset> AnimalResults => animalResults;

	public ZombieTools(CheatConfig P_0)
	{
		config = P_0;
	}

	public void ResetAnimalFilter()
	{
		animalAssets.Clear();
		animalResults.Clear();
		F1114 = null;
	}

	public void TickFreeze()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld || !config.FreezeZombies || Time.realtimeSinceStartup < F1115)
		{
			return;
		}
		F1115 = Time.realtimeSinceStartup + 0.25f;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || ZombieManager.regions == null)
		{
			return;
		}
		zombieBuffer.Clear();
		ZombieManager.getZombiesInRadius(((Component)localPlayer).transform.position, config.FreezeZombieRadius * config.FreezeZombieRadius, zombieBuffer);
		foreach (Zombie item in zombieBuffer)
		{
			if (!((Object)(object)item == (Object)null) && !item.isDead)
			{
				ZombieManager.sendZombieStun(item, (byte)1);
			}
		}
	}

	private static bool TryGetSpawnPoint(out Vector3 P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		RaycastHit val = default;
		if ((Object)(object)instance != (Object)null && Physics.Raycast(((Component)instance).transform.position, ((Component)instance).transform.forward, out val, 500f, RayMasks.BLOCK_COLLISION, (QueryTriggerInteraction)1))
		{
			P_0 = val.point + Vector3.up * 0.15f;
			return true;
		}
		if ((Object)(object)localPlayer == (Object)null)
		{
			if ((Object)(object)instance == (Object)null)
			{
				P_0 = Vector3.zero;
				return false;
			}
			P_0 = ((Component)instance).transform.position + ((Component)instance).transform.forward * 5f;
			return true;
		}
		P_0 = ((Component)localPlayer).transform.position + ((Component)localPlayer).transform.forward * 5f;
		return true;
	}

	public void SummonZombie()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		if ((Object)(object)ZombieManager.instance == (Object)null || ZombieManager.regions == null)
		{
			lastMessage = "ZombieManager is not ready";
		}
		else
		{
			if (!TryGetSpawnPoint(out var val))
			{
				return;
			}
			int num = Mathf.Clamp(selectedIndex, 0, ZombieSpecialities.Length - 1);
			EZombieSpeciality item = ZombieSpecialities[num].spec;
			float num2 = (((Object)(object)localPlayer.look != (Object)null) ? Mathf.Repeat(localPlayer.look.yaw + 180f, 360f) : UnityEngine.Random.Range(0f, 360f));
			byte b = default;
			if (!LevelNavigation.tryGetBounds(val, out b) && !LevelNavigation.tryGetBounds(((Component)localPlayer).transform.position, out b))
			{
				b = 0;
				for (byte b2 = 0; b2 < ZombieManager.regions.Length; b2++)
				{
					ZombieRegion obj = ZombieManager.regions[b2];
					if (((obj != null) ? obj.zombies : null) != null && ZombieManager.regions[b2].zombies.Count > 0)
					{
						b = b2;
						break;
					}
				}
			}
			if (b >= ZombieManager.regions.Length || ZombieManager.regions[b] == null)
			{
				lastMessage = "No zombie navmesh region found on this map";
				return;
			}
			ZombieRegion val2 = ZombieManager.regions[b];
			Zombie val3 = val2.FindBestZombieToRespawnDifferentSpeciality(item);
			if ((Object)(object)val3 == (Object)null && val2.zombies != null)
			{
				foreach (Zombie zombie in val2.zombies)
				{
					if ((Object)(object)zombie != (Object)null && zombie.isDead)
					{
						val3 = zombie;
						break;
					}
				}
			}
			if ((Object)(object)val3 != (Object)null)
			{
				ZombieManager.sendZombieSpeciality(val3, item);
				val3.sendRevive(val3.type, (byte)item, val3.shirt, val3.pants, val3.hat, val3.gear, val, num2 / 2f);
				lastMessage = "Summoned: " + ZombieSpecialities[num].name;
			}
			else if (val2.zombies != null && val2.zombies.Count < 120)
			{
				ZombieManager.instance.addZombie(b, (byte)0, (byte)item, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)0, (byte)0, val, num2, false);
				lastMessage = "Spawned: " + ZombieSpecialities[num].name;
			}
			else
			{
				lastMessage = "Region zombie pool full - clear nearby zombies first";
			}
		}
	}

	public void MutateNearby(float P_0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		int num = Mathf.Clamp(selectedIndex, 0, ZombieSpecialities.Length - 1);
		EZombieSpeciality item = ZombieSpecialities[num].spec;
		zombieBuffer.Clear();
		ZombieManager.getZombiesInRadius(((Component)localPlayer).transform.position, P_0 * P_0, zombieBuffer);
		int num2 = 0;
		foreach (Zombie item2 in zombieBuffer)
		{
			if (!((Object)(object)item2 == (Object)null) && !item2.isDead)
			{
				Vector3 position = ((Component)item2).transform.position;
				ZombieManager.sendZombieSpeciality(item2, item);
				item2.sendRevive(item2.type, (byte)item, item2.shirt, item2.pants, item2.hat, item2.gear, position, ((Component)item2).transform.eulerAngles.y / 2f);
				num2++;
			}
		}
		lastMessage = $"Mutated {num2} zombies into '{ZombieSpecialities[num].name}'";
	}

	public void LureZombies(float P_0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || !TryGetSpawnPoint(out var val))
		{
			return;
		}
		zombieBuffer.Clear();
		ZombieManager.getZombiesInRadius(((Component)localPlayer).transform.position, P_0 * P_0, zombieBuffer);
		int num = 0;
		foreach (Zombie item in zombieBuffer)
		{
			if (!((Object)(object)item == (Object)null) && !item.isDead)
			{
				item.alert(val, true);
				num++;
			}
		}
		lastMessage = $"Lured {num} zombies toward crosshair";
	}

	public void ForceLoot(float P_0)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		zombieBuffer.Clear();
		ZombieManager.getZombiesInRadius(((Component)localPlayer).transform.position, P_0 * P_0, zombieBuffer);
		int num = 0;
		foreach (Zombie item in zombieBuffer)
		{
			if (!((Object)(object)item == (Object)null) && !item.isDead)
			{
				ZombieManager.dropLoot(item);
				num++;
			}
		}
		lastMessage = $"Forced loot drop from {num} zombies";
	}

	private void EnsureAnimalAssets()
	{
		if (animalAssets.Count <= 0)
		{
			Assets.find<AnimalAsset>(animalAssets);
			animalAssets.RemoveAll((AnimalAsset P_0) => P_0 == null || string.IsNullOrEmpty(P_0.animalName) || ((Asset)P_0).id == 0);
			animalAssets.Sort((AnimalAsset P_0, AnimalAsset P_1) => string.Compare(P_0.animalName, P_1.animalName, StringComparison.OrdinalIgnoreCase));
		}
	}

	public void FilterAnimals()
	{
		if (animalQuery == F1114)
		{
			return;
		}
		F1114 = animalQuery;
		EnsureAnimalAssets();
		animalResults.Clear();
		string text = (animalQuery ?? "").Trim().ToLowerInvariant();
		foreach (AnimalAsset animalAsset in animalAssets)
		{
			if (text.Length <= 0 || animalAsset.animalName.ToLowerInvariant().Contains(text) || ((Asset)animalAsset).id.ToString().Contains(text))
			{
				animalResults.Add(animalAsset);
				if (animalResults.Count >= 500)
				{
					break;
				}
			}
		}
	}

	public void SpawnAnimal(AnimalAsset P_0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val;
		if (!WorldState.InSingleplayerWorld)
		{
			lastMessage = "Singleplayer only";
		}
		else if (P_0 != null && TryGetSpawnPoint(out val))
		{
			AnimalManager.spawnAnimal(((Asset)P_0).id, val, Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f));
			lastMessage = "Spawned animal: " + P_0.animalName;
		}
	}
}
