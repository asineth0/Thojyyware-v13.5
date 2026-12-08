using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

public class TacticalSensors
{
	public enum T0186 : byte
	{
		F1900,
		F1901,
		F1902,
		F1903
	}

	public struct T0187
	{
		public Vector3 Pos;

		public float SpawnTime;

		public float Duration;

		public float MaxRadius;

		public Color Color;

		public string Tag;

		public T0186 Category;
	}

	private struct T0188
	{
		public Vector3 Pos;

		public float DistMeters;

		public bool Headshot;

		public float SpawnTime;
	}

	private struct T0189
	{
		public Vector2 Pos;

		public string Text;

		public float Pct;

		public Color Col;
	}

	private static readonly List<T0188> F1883 = new List<T0188>(64);

	private static readonly FieldInfo F1884 = typeof(UseableGun).GetField("lastShot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private readonly CheatConfig F1885;

	private readonly List<T0187> F1886 = new List<T0187>(64);

	private readonly Dictionary<int, Vector3> F1887 = new Dictionary<int, Vector3>(128);

	private readonly Dictionary<int, float> F1888 = new Dictionary<int, float>(64);

	private InteractableObjectNPC[] F1889 = Array.Empty<InteractableObjectNPC>();

	private float F1890;

	private float F1891;

	private GameObject F1892;

	private Camera F1893;

	private RenderTexture F1894;

	private bool F1895;

	private Vector3 F1896;

	private bool F1897;

	private string F1898 = "";

	private readonly List<T0189> F1899 = new List<T0189>(32);

	public IReadOnlyList<T0187> ActiveSoundPings => F1886;

	public TacticalSensors(CheatConfig P_0)
	{
		F1885 = P_0;
	}

	public static void AddBulletImpact(Vector3 P_0, float P_1, bool P_2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!(P_0 == Vector3.zero))
		{
			if (F1883.Count >= 48)
			{
				F1883.RemoveAt(0);
			}
			F1883.Add(new T0188
			{
				Pos = P_0,
				DistMeters = P_1,
				Headshot = P_2,
				SpawnTime = Time.realtimeSinceStartup
			});
		}
	}

	public static void M2188()
	{
		F1883.Clear();
	}

	public void M2189()
	{
		if (!WorldState.InWorld || !F1885.IsActive)
		{
			F1886.Clear();
			F1887.Clear();
			F1888.Clear();
			F1889 = Array.Empty<InteractableObjectNPC>();
			F1890 = 0f;
			F1895 = false;
			M2193();
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int num = F1886.Count - 1; num >= 0; num--)
		{
			if (realtimeSinceStartup - F1886[num].SpawnTime >= F1886[num].Duration)
			{
				F1886.RemoveAt(num);
			}
		}
		for (int num2 = F1883.Count - 1; num2 >= 0; num2--)
		{
			if (!F1885.BulletImpactMarkers || realtimeSinceStartup - F1883[num2].SpawnTime >= F1885.BulletImpactDuration)
			{
				F1883.RemoveAt(num2);
			}
		}
		if (F1885.SoundEsp)
		{
			if (F1885.SoundEspShowGunshots)
			{
				M2194(realtimeSinceStartup);
			}
			if (realtimeSinceStartup >= F1891)
			{
				F1891 = realtimeSinceStartup + 0.22f;
				M2195(realtimeSinceStartup);
			}
		}
		else if (F1886.Count > 0 || F1888.Count > 0)
		{
			F1886.Clear();
			F1887.Clear();
			F1888.Clear();
		}
	}

	public void M2190(bool P_0)
	{
		if (P_0)
		{
			F1895 = false;
			if ((Object)(object)F1893 != (Object)null)
			{
				((Behaviour)F1893).enabled = false;
			}
		}
	}

	public void M2191(bool P_0)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		F1895 = false;
		if ((!WorldState.InWorld || !F1885.IsEspAllowed || !F1885.SniperPipScope) | P_0)
		{
			if (!F1885.SniperPipScope)
			{
				M2193();
			}
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead || (Object)(object)instance == (Object)null || (Object)(object)localPlayer.equipment == (Object)null || !localPlayer.equipment.HasValidUseable)
		{
			return;
		}
		Useable useable = localPlayer.equipment.useable;
		UseableGun val = (UseableGun)(object)((useable is UseableGun) ? useable : null);
		if (val != null && (val.isAiming || (Input.GetMouseButton(1) && (PlayerUI.window == null || !PlayerUI.window.showCursor))))
		{
			M2192(instance);
			if (!((Object)(object)F1893 == (Object)null) && !((Object)(object)F1894 == (Object)null))
			{
				F1892.transform.position = ((Component)instance).transform.position;
				F1892.transform.rotation = ((Component)instance).transform.rotation;
				F1893.farClipPlane = instance.farClipPlane;
				F1893.clearFlags = instance.clearFlags;
				F1893.backgroundColor = instance.backgroundColor;
				F1893.fieldOfView = Mathf.Clamp(instance.fieldOfView / Mathf.Clamp(F1885.SniperPipZoom, 1.5f, 12f), 2.5f, 45f);
				F1893.Render();
				F1895 = true;
			}
		}
	}

	private void M2192(Camera P_0)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(F1885.SniperPipSize, 120, 360);
		if ((Object)(object)F1894 == (Object)null || ((Texture)F1894).width != num)
		{
			if ((Object)(object)F1894 != (Object)null)
			{
				if ((Object)(object)F1893 != (Object)null)
				{
					F1893.targetTexture = null;
				}
				F1894.Release();
				Object.Destroy((Object)(object)F1894);
			}
			F1894 = new RenderTexture(num, num, 16, (RenderTextureFormat)0)
			{
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			F1894.Create();
		}
		if ((Object)(object)F1893 == (Object)null)
		{
			F1892 = new GameObject("__thojyy_pip_cam")
			{
				hideFlags = (HideFlags)61
			};
			F1893 = F1892.AddComponent<Camera>();
			((Behaviour)F1893).enabled = false;
			F1893.nearClipPlane = 0.25f;
			F1893.farClipPlane = P_0.farClipPlane;
			F1893.clearFlags = P_0.clearFlags;
			F1893.backgroundColor = P_0.backgroundColor;
			int num2 = LayerMask.NameToLayer("Viewmodel");
			int num3 = LayerMask.NameToLayer("UI");
			int num4 = P_0.cullingMask;
			if (num2 >= 0)
			{
				num4 &= ~(1 << num2);
			}
			if (num3 >= 0)
			{
				num4 &= ~(1 << num3);
			}
			F1893.cullingMask = num4;
		}
		F1893.targetTexture = F1894;
	}

	private void M2193()
	{
		if ((Object)(object)F1893 != (Object)null)
		{
			F1893.targetTexture = null;
		}
		if ((Object)(object)F1892 != (Object)null)
		{
			Object.Destroy((Object)(object)F1892);
			F1892 = null;
			F1893 = null;
		}
		if ((Object)(object)F1894 != (Object)null)
		{
			F1894.Release();
			Object.Destroy((Object)(object)F1894);
			F1894 = null;
		}
	}

	private void M2194(float P_0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || Provider.clients == null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		float num = Mathf.Max(F1885.SoundEspRange, 180f);
		float num2 = num * num;
		for (int i = 0; i < Provider.clients.Count; i++)
		{
			SteamPlayer val = Provider.clients[i];
			Player val2 = ((val != null) ? val.player : null);
			if ((Object)(object)val2 == (Object)null || (Object)(object)val2 == (Object)(object)localPlayer || (Object)(object)val2.life == (Object)null || val2.life.isDead)
			{
				continue;
			}
			Vector3 position2 = ((Component)val2).transform.position;
			Vector3 val3 = position2 - position;
			if (val3.sqrMagnitude > num2)
			{
				continue;
			}
			PlayerEquipment equipment = val2.equipment;
			Useable obj = ((equipment != null) ? equipment.useable : null);
			UseableGun val4 = (UseableGun)(object)((obj is UseableGun) ? obj : null);
			if (!((Object)(object)val4 == (Object)null) && !(F1884 == null))
			{
				float num3 = (float)F1884.GetValue(val4);
				int instanceID = ((Object)val2).GetInstanceID();
				if (F1888.TryGetValue(instanceID, out var value) && num3 > value + 0.01f && P_0 - num3 < 1f)
				{
					M2196(position2, P_0, 6.2f, new Color(1f, 0.24f, 0.44f, 1f), "SHOT", T0186.F1901);
				}
				F1888[instanceID] = num3;
			}
		}
	}

	private void M2195(float P_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		float num = F1885.SoundEspRange * F1885.SoundEspRange;
		Vector3 val3;
		if (F1885.SoundEspShowZombies && ZombieManager.regions != null)
		{
			for (int i = 0; i < ZombieManager.regions.Length; i++)
			{
				ZombieRegion val = ZombieManager.regions[i];
				if (((val != null) ? val.zombies : null) == null)
				{
					continue;
				}
				for (int j = 0; j < val.zombies.Count; j++)
				{
					Zombie val2 = val.zombies[j];
					if ((Object)(object)val2 == (Object)null || val2.isDead || (Object)(object)((Component)val2).transform == (Object)null)
					{
						continue;
					}
					Vector3 position2 = ((Component)val2).transform.position;
					val3 = position2 - position;
					if (val3.sqrMagnitude > num)
					{
						continue;
					}
					int instanceID = ((Object)val2).GetInstanceID();
					if (F1887.TryGetValue(instanceID, out var value))
					{
						val3 = position2 - value;
						if (val3.sqrMagnitude > 0.08f)
						{
							M2196(position2, P_0, 3.2f, new Color(1f, 0.45f, 0.3f, 1f), val2.isMega ? "BOSS" : "ZMB", T0186.F1903);
						}
					}
					F1887[instanceID] = position2;
				}
			}
		}
		if (F1885.SoundEspShowPlayers && Provider.clients != null)
		{
			for (int k = 0; k < Provider.clients.Count; k++)
			{
				SteamPlayer val4 = Provider.clients[k];
				if ((Object)(object)((val4 != null) ? val4.player : null) == (Object)null || (Object)(object)val4.player == (Object)(object)localPlayer || ((Object)(object)val4.player.life != (Object)null && val4.player.life.isDead))
				{
					continue;
				}
				Vector3 position3 = ((Component)val4.player).transform.position;
				val3 = position3 - position;
				if (val3.sqrMagnitude > num)
				{
					continue;
				}
				int instanceID2 = ((Object)val4.player).GetInstanceID();
				if (F1887.TryGetValue(instanceID2, out var value2))
				{
					val3 = position3 - value2;
					if (val3.sqrMagnitude > 0.06f)
					{
						M2196(position3, P_0, 3.8f, new Color(0.22f, 0.88f, 1f, 1f), "STEP", T0186.F1900);
					}
				}
				F1887[instanceID2] = position3;
			}
		}
		if (!F1885.SoundEspShowVehicles || VehicleManager.vehicles == null)
		{
			return;
		}
		for (int l = 0; l < VehicleManager.vehicles.Count; l++)
		{
			InteractableVehicle val5 = VehicleManager.vehicles[l];
			if (!((Object)(object)val5 == (Object)null) && !val5.isExploded && !((Object)(object)((Component)val5).transform == (Object)null))
			{
				Vector3 position4 = ((Component)val5).transform.position;
				val3 = position4 - position;
				if (!(val3.sqrMagnitude > num) && (Mathf.Abs(val5.ReplicatedSpeed) > 0.8f || val5.isDriven))
				{
					M2196(position4, P_0, 5.4f, new Color(1f, 0.8f, 0.25f, 1f), "ENG", T0186.F1902);
				}
			}
		}
	}

	private void M2196(Vector3 P_0, float P_1, float P_2, Color P_3, string P_4, T0186 P_5)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (F1886.Count >= 64)
		{
			F1886.RemoveAt(0);
		}
		F1886.Add(new T0187
		{
			Pos = P_0,
			SpawnTime = P_1,
			Duration = ((P_5 == T0186.F1901) ? Mathf.Max(F1885.SoundEspDuration, 2.2f) : F1885.SoundEspDuration),
			MaxRadius = P_2,
			Color = P_3,
			Tag = P_4,
			Category = P_5
		});
	}

	public static float M2197(Vector3 P_0, in T0187 P_1, float P_2, float P_3)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01((P_2 - P_1.SpawnTime) / Mathf.Max(0.2f, P_1.Duration));
		float num2 = Vector3.Distance(P_0, P_1.Pos);
		float num3 = ((P_1.Category == T0186.F1901) ? Mathf.Max(P_3, 180f) : Mathf.Max(10f, P_3));
		float num4 = Mathf.Clamp01(1.1f - num2 / num3 * 0.78f);
		return (1f - num) * num4;
	}

	public void DrawOverlay(Camera P_0, bool P_1)
	{
		if (P_1 || !WorldState.InWorld || !F1885.IsEspAllowed || (Object)(object)P_0 == (Object)null)
		{
			return;
		}
		bool num = F1885.EspMaster && (F1885.SoundEsp || F1885.ZombieVisionCone || F1885.PlayerVisionCone || F1885.FarmEsp);
		bool flag = F1885.ThrowableTrajectory || F1885.BulletImpactMarkers;
		if (!(num | flag))
		{
			return;
		}
		GraphicsDraw.SetCamera(P_0);
		try
		{
			if (GraphicsDraw.BeginGl2D())
			{
				try
				{
					if (F1885.EspMaster && F1885.SoundEsp)
					{
						try
						{
							M2200(P_0);
						}
						catch
						{
						}
						try
						{
							M2201(P_0);
						}
						catch
						{
						}
					}
					if (F1885.EspMaster && (F1885.ZombieVisionCone || F1885.PlayerVisionCone))
					{
						try
						{
							M2204(P_0);
						}
						catch
						{
						}
					}
					if (F1885.ThrowableTrajectory)
					{
						try
						{
							M2207(P_0);
						}
						catch
						{
						}
					}
					if (F1885.BulletImpactMarkers)
					{
						try
						{
							M2209(P_0);
						}
						catch
						{
						}
					}
					if (F1885.EspMaster && F1885.FarmEsp)
					{
						try
						{
							M2211(P_0);
						}
						catch
						{
						}
					}
				}
				finally
				{
					GraphicsDraw.EndGl();
				}
			}
			if (F1885.EspMaster && F1885.SoundEsp)
			{
				try
				{
					M2203(P_0);
				}
				catch
				{
				}
			}
			if (F1885.BulletImpactMarkers)
			{
				try
				{
					M2210(P_0);
				}
				catch
				{
				}
			}
			if (F1885.EspMaster && F1885.FarmEsp)
			{
				try
				{
					M2212(P_0);
				}
				catch
				{
				}
			}
			if (F1885.ThrowableTrajectory)
			{
				try
				{
					M2208(P_0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		finally
		{
			GraphicsDraw.ResetCamera();
		}
	}

	public void M2199(bool P_0)
	{
		if (!P_0 && WorldState.InWorld && F1885.IsEspAllowed && F1895 && (Object)(object)F1894 != (Object)null)
		{
			M2214();
		}
	}

	private void M2200(Camera P_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : ((Component)P_0).transform.position);
		for (int i = 0; i < F1886.Count; i++)
		{
			T0187 t = F1886[i];
			float num = Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(0.2f, t.Duration));
			float num2 = Mathf.Lerp(0.35f, t.MaxRadius, num);
			float num3 = M2197(val, in t, realtimeSinceStartup, F1885.SoundEspRange);
			Color val2 = new Color(t.Color.r, t.Color.g, t.Color.b, num3 * 0.88f);
			M2213(P_0, t.Pos + Vector3.up * 0.12f, num2, val2, 20, 1.8f);
		}
	}

	private void M2201(Camera P_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : ((Component)P_0).transform.position);
		for (int i = 0; i < F1886.Count; i++)
		{
			T0187 t = F1886[i];
			if (!(Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(0.2f, t.Duration)) > 0.78f) && GraphicsDraw.WorldToScreen(P_0, t.Pos + Vector3.up * 0.52f, out var val2) && GraphicsDraw.IsPointOnScreen(val2, 24f))
			{
				float num = M2197(val, in t, realtimeSinceStartup, F1885.SoundEspRange);
				Color val3 = new Color(t.Color.r, t.Color.g, t.Color.b, num * 0.95f);
				M2202(val2 - new Vector2(0f, 11f), t.Category, val3);
			}
		}
	}

	public static void M2202(Vector2 P_0, T0186 P_1, Color P_2)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		switch (P_1)
		{
		case T0186.F1901:
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(-5f, 0f), P_0 + new Vector2(5f, 0f), P_2, 1.7f);
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(0f, -5f), P_0 + new Vector2(0f, 5f), P_2, 1.7f);
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(-3f, -3f), P_0 + new Vector2(3f, 3f), P_2, 1.3f);
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(-3f, 3f), P_0 + new Vector2(3f, -3f), P_2, 1.3f);
			break;
		case T0186.F1902:
			GraphicsDraw.FillRectGl(P_0.x - 4.5f, P_0.y - 2.5f, 9f, 5f, P_2);
			GraphicsDraw.FillRectGl(P_0.x - 2.5f, P_0.y - 4.2f, 5f, 2f, P_2);
			break;
		case T0186.F1903:
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(0f, -4.5f), P_0 + new Vector2(-4f, 3.5f), P_2, 1.6f);
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(-4f, 3.5f), P_0 + new Vector2(4f, 3.5f), P_2, 1.6f);
			GraphicsDraw.DrawLineGl(P_0 + new Vector2(4f, 3.5f), P_0 + new Vector2(0f, -4.5f), P_2, 1.6f);
			break;
		default:
			GraphicsDraw.FillRectGl(P_0.x - 3.5f, P_0.y - 3.5f, 2.5f, 5f, P_2);
			GraphicsDraw.FillRectGl(P_0.x + 1f, P_0.y - 1.5f, 2.5f, 5f, P_2);
			break;
		}
	}

	private void M2203(Camera P_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : ((Component)P_0).transform.position);
		for (int i = 0; i < F1886.Count; i++)
		{
			T0187 t = F1886[i];
			if (!(Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(0.2f, t.Duration)) > 0.72f) && GraphicsDraw.WorldToScreen(P_0, t.Pos + Vector3.up * 0.52f, out var val2))
			{
				float num = M2197(val, in t, realtimeSinceStartup, F1885.SoundEspRange);
				Color val3 = new Color(t.Color.r, t.Color.g, t.Color.b, num * 0.92f);
				int num2 = Mathf.RoundToInt(Vector3.Distance(val, t.Pos));
				GraphicsDraw.DrawText(val2.x, val2.y - 2f, $"{t.Tag} {num2}m", val3);
			}
		}
	}

	private void M2204(Camera P_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : ((Component)P_0).transform.position);
		float visionConeRange = F1885.VisionConeRange;
		float num = F1885.VisionConeAngle * 0.5f * ((float)Math.PI / 180f);
		float num2 = Mathf.Cos(num);
		float num3 = (visionConeRange + 85f) * (visionConeRange + 85f);
		Vector3 val4;
		if (F1885.ZombieVisionCone && ZombieManager.regions != null)
		{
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
					Vector3 position = ((Component)val3).transform.position;
					val4 = position - val;
					if (!(val4.sqrMagnitude > num3))
					{
						Vector3 val5 = position + Vector3.up * 1.35f;
						Vector3 forward = ((Component)val3).transform.forward;
						forward.y = 0f;
						if (forward.sqrMagnitude < 0.01f)
						{
							forward = Vector3.forward;
						}
						forward.Normalize();
						Vector3 val6 = val - position;
						val6.y = 0f;
						float magnitude = val6.magnitude;
						Color val7 = ((magnitude <= visionConeRange && magnitude > 0.2f && Vector3.Dot(forward, val6 / magnitude) >= num2) ? new Color(1f, 0.25f, 0.28f, 0.85f) : new Color(1f, 0.65f, 0.25f, 0.5f));
						M2205(P_0, val5, forward, visionConeRange, num, val7);
					}
				}
			}
		}
		if (!F1885.PlayerVisionCone)
		{
			return;
		}
		if (Provider.clients != null)
		{
			for (int k = 0; k < Provider.clients.Count; k++)
			{
				SteamPlayer val8 = Provider.clients[k];
				if ((Object)(object)((val8 != null) ? val8.player : null) == (Object)null || (Object)(object)val8.player == (Object)(object)localPlayer || (Object)(object)((Component)val8.player).transform == (Object)null || ((Object)(object)val8.player.life != (Object)null && val8.player.life.isDead))
				{
					continue;
				}
				Vector3 position2 = ((Component)val8.player).transform.position;
				val4 = position2 - PlayerManager.CulledPosition;
				if (val4.sqrMagnitude < 4f)
				{
					continue;
				}
				val4 = position2 - val;
				if (!(val4.sqrMagnitude > num3))
				{
					Vector3 val9 = position2 + Vector3.up * 1.45f;
					PlayerLook look = val8.player.look;
					Vector3 val10 = (((Object)(object)((look != null) ? look.aim : null) != (Object)null) ? val8.player.look.aim.forward : ((Component)val8.player).transform.forward);
					val10.y = 0f;
					if (val10.sqrMagnitude < 0.01f)
					{
						val10 = Vector3.forward;
					}
					val10.Normalize();
					Vector3 val11 = val - position2;
					val11.y = 0f;
					float magnitude2 = val11.magnitude;
					Color val12 = ((magnitude2 <= visionConeRange && magnitude2 > 0.2f && Vector3.Dot(val10, val11 / magnitude2) >= num2) ? new Color(1f, 0.25f, 0.35f, 0.9f) : new Color(0.22f, 0.88f, 1f, 0.58f));
					M2205(P_0, val9, val10, visionConeRange, num, val12);
				}
			}
		}
		if (!F1885.NpcEsp)
		{
			return;
		}
		if (Time.realtimeSinceStartup >= F1890)
		{
			F1890 = Time.realtimeSinceStartup + 2f;
			F1889 = Object.FindObjectsOfType<InteractableObjectNPC>() ?? Array.Empty<InteractableObjectNPC>();
		}
		for (int l = 0; l < F1889.Length; l++)
		{
			InteractableObjectNPC val13 = F1889[l];
			if ((Object)(object)val13 == (Object)null || (Object)(object)((Component)val13).transform == (Object)null || !((Component)val13).gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 position3 = ((Component)val13).transform.position;
			val4 = position3 - val;
			if (!(val4.sqrMagnitude > num3))
			{
				Vector3 val14 = position3 + Vector3.up * 1.45f;
				Vector3 forward2 = ((Component)val13).transform.forward;
				forward2.y = 0f;
				if (forward2.sqrMagnitude < 0.01f)
				{
					forward2 = Vector3.forward;
				}
				forward2.Normalize();
				Vector3 val15 = val - position3;
				val15.y = 0f;
				float magnitude3 = val15.magnitude;
				Color val16 = ((magnitude3 <= visionConeRange && magnitude3 > 0.2f && Vector3.Dot(forward2, val15 / magnitude3) >= num2) ? new Color(1f, 0.25f, 0.35f, 0.85f) : new Color(0.35f, 0.92f, 1f, 0.5f));
				M2205(P_0, val14, forward2, visionConeRange, num, val16);
			}
		}
	}

	private static void M2205(Camera P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, Color P_5)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Quaternion.Euler(0f, (0f - P_4) * 57.29578f, 0f) * P_2;
		Vector3 val2 = Quaternion.Euler(0f, P_4 * 57.29578f, 0f) * P_2;
		if (GraphicsDraw.WorldToScreenSegment(P_0, P_1, P_1 + val * P_3, out var val3, out var val4))
		{
			GraphicsDraw.DrawLineGl(val3, val4, P_5, 1.5f);
		}
		if (GraphicsDraw.WorldToScreenSegment(P_0, P_1, P_1 + val2 * P_3, out var val5, out var val6))
		{
			GraphicsDraw.DrawLineGl(val5, val6, P_5, 1.5f);
		}
		Vector3 val7 = Vector3.zero;
		for (int i = 0; i <= 8; i++)
		{
			float num = Mathf.Lerp(0f - P_4, P_4, (float)i / 8f) * 57.29578f;
			Vector3 val8 = P_1 + Quaternion.Euler(0f, num, 0f) * P_2 * P_3;
			if (i > 0 && GraphicsDraw.WorldToScreenSegment(P_0, val7, val8, out var val9, out var val10))
			{
				GraphicsDraw.DrawLineGl(val9, val10, P_5, 1.3f);
			}
			val7 = val8;
		}
	}

	private void M2206(Camera P_0)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		F1897 = false;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.equipment == (Object)null || !(localPlayer.equipment.useable is UseableThrowable))
		{
			return;
		}
		ItemAsset asset = localPlayer.equipment.asset;
		ItemThrowableAsset val = (ItemThrowableAsset)(object)((asset is ItemThrowableAsset) ? asset : null);
		if (val == null)
		{
			return;
		}
		bool mouseButton = Input.GetMouseButton(1);
		float num = (mouseButton ? val.weakThrowForce : val.strongThrowForce);
		if (num <= 0.1f)
		{
			num = 18.5f;
		}
		Vector3 val2 = ((Component)P_0).transform.position + ((Component)P_0).transform.forward * 0.55f + ((Component)P_0).transform.right * 0.14f - ((Component)P_0).transform.up * 0.1f;
		Vector3 val3 = ((Component)P_0).transform.forward * num + Vector3.up * (mouseButton ? 1.8f : 3.4f);
		if ((Object)(object)localPlayer.movement != (Object)null && (Object)(object)localPlayer.movement.controller != (Object)null)
		{
			val3 += localPlayer.movement.controller.velocity * 0.35f;
		}
		Vector3 val4 = val2;
		bool flag = false;
		Color val5 = (val.isExplosive ? new Color(1f, 0.35f, 0.25f, 0.92f) : new Color(0.25f, 0.9f, 1f, 0.92f));
		RaycastHit val8 = default;
		for (int i = 0; i < 42; i++)
		{
			val3 += Physics.gravity * 0.055f;
			Vector3 val6 = val4 + val3 * 0.055f;
			Vector3 val7 = val6 - val4;
			float magnitude = val7.magnitude;
			if (magnitude > 0.001f && Physics.SphereCast(val4, 0.14f, val7 / magnitude, out val8, magnitude, RayMasks.BLOCK_COLLISION))
			{
				if (GraphicsDraw.WorldToScreenSegment(P_0, val4, val8.point, out var val9, out var val10))
				{
					GraphicsDraw.DrawLineGlow(val9, val10, val5, 2f);
				}
				val4 = val8.point + val8.normal * 0.06f;
				if ((val.isSticky || val.explodeOnImpact) | flag)
				{
					F1896 = val4;
					F1897 = true;
					break;
				}
				flag = true;
				val3 = Vector3.Reflect(val3, val8.normal) * 0.52f;
			}
			else
			{
				if (GraphicsDraw.WorldToScreenSegment(P_0, val4, val6, out var val11, out var val12))
				{
					GraphicsDraw.DrawLineGlow(val11, val12, val5, 2f);
				}
				val4 = val6;
			}
		}
		if (!F1897)
		{
			F1896 = val4;
			F1897 = true;
		}
		float num2;
		if (val.isExplosive)
		{
			num2 = 8.5f;
		}
		else
		{
			num2 = (val.isFlash ? 11f : 4.5f);
		}
		ref string f = ref F1898;
		string text;
		if (val.isExplosive)
		{
			text = "FRAG BLAST";
		}
		else
		{
			text = (val.isFlash ? "FLASH RADIUS" : (((ItemAsset)val).itemName ?? "THROWABLE"));
		}
		f = text;
		M2213(P_0, F1896, num2, val5, 24, 2f);
	}

	private void M2207(Camera P_0)
	{
		M2206(P_0);
	}

	private void M2208(Camera P_0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (F1897 && GraphicsDraw.WorldToScreen(P_0, F1896 + Vector3.up * 0.35f, out var val))
		{
			GraphicsDraw.DrawText(val.x, val.y - 10f, F1898, new Color(1f, 0.85f, 0.35f, 0.95f));
		}
	}

	private void M2209(Camera P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int i = 0; i < F1883.Count; i++)
		{
			T0188 t = F1883[i];
			if (GraphicsDraw.WorldToScreen(P_0, t.Pos, out var val) && GraphicsDraw.IsPointOnScreen(val, 20f))
			{
				float num = 1f - Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(1f, F1885.BulletImpactDuration));
				Color val2 = (t.Headshot ? new Color(1f, 0.3f, 0.32f, num) : new Color(0.24f, 0.9f, 1f, num));
				float num2 = (t.Headshot ? 6f : 4.5f);
				GraphicsDraw.DrawLineGl(val + new Vector2(0f - num2, 0f - num2), val + new Vector2(num2, num2), val2, 1.8f);
				GraphicsDraw.DrawLineGl(val + new Vector2(0f - num2, num2), val + new Vector2(num2, 0f - num2), val2, 1.8f);
				GraphicsDraw.FillRectGl(val.x - 1.5f, val.y - 1.5f, 3f, 3f, val2);
			}
		}
	}

	private void M2210(Camera P_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int i = 0; i < F1883.Count; i++)
		{
			T0188 t = F1883[i];
			if (GraphicsDraw.WorldToScreen(P_0, t.Pos, out var val) && GraphicsDraw.IsPointOnScreen(val, 20f))
			{
				float num = 1f - Mathf.Clamp01((realtimeSinceStartup - t.SpawnTime) / Mathf.Max(1f, F1885.BulletImpactDuration));
				Color val2 = (t.Headshot ? new Color(1f, 0.45f, 0.45f, num) : new Color(0.85f, 0.95f, 1f, num * 0.9f));
				string text = (t.Headshot ? $"CRIT {Mathf.RoundToInt(t.DistMeters)}m" : $"{Mathf.RoundToInt(t.DistMeters)}m");
				GraphicsDraw.DrawText(val.x, val.y + 6f, text, val2);
			}
		}
	}

	private void M2211(Camera P_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		F1899.Clear();
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || BarricadeManager.regions == null)
		{
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		float num = F1885.FarmMaxDistance * F1885.FarmMaxDistance;
		BarricadeRegion[,] regions = BarricadeManager.regions;
		int length = regions.GetLength(0);
		int length2 = regions.GetLength(1);
		PlayerInfoEsp.WorldToRegion(position, length, length2, 3, out var num2, out var num3, out var num4, out var num5);
		for (int i = num2; i <= num3; i++)
		{
			for (int j = num4; j <= num5; j++)
			{
				BarricadeRegion val = regions[i, j];
				if (((val != null) ? val.drops : null) == null)
				{
					continue;
				}
				for (int k = 0; k < val.drops.Count; k++)
				{
					BarricadeDrop val2 = val.drops[k];
					if ((Object)(object)((val2 != null) ? val2.model : null) == (Object)null)
					{
						continue;
					}
					Interactable interactable = val2.interactable;
					InteractableFarm val3 = (InteractableFarm)(object)((interactable is InteractableFarm) ? interactable : null);
					if (val3 != null)
					{
						Vector3 position2 = val2.model.position;
						Vector3 val4 = position2 - position;
						if (!(val4.sqrMagnitude > num) && GraphicsDraw.WorldToScreen(P_0, position2 + Vector3.up * 0.45f, out var val5) && GraphicsDraw.IsPointOnScreen(val5, 24f))
						{
							uint num6 = ((Provider.time >= val3.planted) ? (Provider.time - val3.planted) : 0u);
							float num7 = (val3.IsFullyGrown ? 1f : Mathf.Clamp01((val3.growth != 0) ? ((float)num6 / (float)val3.growth) : 0f));
							Color val6 = (Color)(val3.IsFullyGrown ? new Color(0.28f, 0.92f, 0.56f, 0.95f) : Color.Lerp(new Color(0.95f, 0.62f, 0.25f, 0.85f), new Color(0.55f, 0.92f, 0.4f, 0.9f), num7));
							GraphicsDraw.FillRectGl(val5.x - 20f, val5.y + 8f, 40f, 3f, new Color(0f, 0f, 0f, 0.55f));
							GraphicsDraw.FillRectGl(val5.x - 19f, val5.y + 8.5f, 38f * num7, 2f, val6);
							string text = ((val2.asset != null) ? ((ItemAsset)val2.asset).itemName : "Crop");
							string text2 = (val3.IsFullyGrown ? (text + " · Ready") : $"{text} · {Mathf.RoundToInt(num7 * 100f)}%");
							F1899.Add(new T0189
							{
								Pos = val5,
								Text = text2,
								Pct = num7,
								Col = val6
							});
						}
					}
				}
			}
		}
	}

	private void M2212(Camera P_0)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < F1899.Count; i++)
		{
			T0189 t = F1899[i];
			GraphicsDraw.DrawText(t.Pos.x, t.Pos.y - 10f, t.Text, t.Col);
		}
	}

	private void M2213(Camera P_0, Vector3 P_1, float P_2, Color P_3, int P_4, float P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		for (int i = 0; i <= P_4; i++)
		{
			float num = (float)i / (float)P_4 * (float)Math.PI * 2f;
			Vector3 val2 = P_1 + new Vector3(Mathf.Cos(num) * P_2, 0.05f, Mathf.Sin(num) * P_2);
			if (i > 0 && GraphicsDraw.WorldToScreenSegment(P_0, val, val2, out var val3, out var val4))
			{
				GraphicsDraw.DrawLineGl(val3, val4, P_3, P_5);
			}
			val = val2;
		}
	}

	private void M2214()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp(F1885.SniperPipSize, 120, 360);
		float num2 = (float)Screen.width - num - 22f;
		float num3 = 24f;
		if (F1885.Watermark && F1885.WatermarkCorner == 1)
		{
			num3 += 34f;
		}
		if (F1885.Radar)
		{
			num3 = Mathf.Max(num3, 12f + F1885.RadarSize + 28f);
		}
		num3 = Mathf.Min(num3, (float)Screen.height - num - 16f);
		Rect val = new Rect(num2, num3, num, num);
		GraphicsDraw.FillRect(val.x - 3f, val.y - 22f, val.width + 6f, val.height + 25f, new Color(0.05f, 0.06f, 0.09f, 0.9f));
		GUI.DrawTexture(val, (Texture)(object)F1894, (ScaleMode)0, false);
		GraphicsDraw.DrawRectOutline(val.x, val.y, val.width, val.height, UiTheme.F0324, 1.5f);
		float num4 = val.x + val.width * 0.5f;
		float num5 = val.y + val.height * 0.5f;
		Color val2 = new Color(0.2f, 0.95f, 1f, 0.78f);
		GraphicsDraw.FillRect(val.x + 8f, num5 - 0.5f, val.width - 16f, 1f, val2);
		GraphicsDraw.FillRect(num4 - 0.5f, val.y + 8f, 1f, val.height - 16f, val2);
		for (int i = -3; i <= 3; i++)
		{
			if (i != 0)
			{
				GraphicsDraw.FillRect(num4 + (float)i * 16f - 0.5f, num5 - 3f, 1f, 6f, val2);
				GraphicsDraw.FillRect(num4 - 3f, num5 + (float)i * 16f - 0.5f, 6f, 1f, val2);
			}
		}
		GraphicsDraw.FillRect(num4 - 1.5f, num5 - 1.5f, 3f, 3f, new Color(1f, 0.3f, 0.32f, 0.95f));
		GraphicsDraw.DrawText(val.x + val.width * 0.5f, val.y - 18f, $"PiP OPTIC  |  {F1885.SniperPipZoom:0.0}x ZOOM", UiTheme.F0337);
	}

	public void Clear()
	{
		F1886.Clear();
		F1887.Clear();
		F1883.Clear();
		F1899.Clear();
		M2193();
	}
}
