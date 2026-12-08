using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Framework.Water;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

public class VehicleTools
{
	[Serializable]
	[CompilerGenerated]
	private sealed class T0203
	{
		public static readonly T0203 _003C_003E9 = new T0203();

		public static Comparison<VehicleAsset> _003C_003E9__87_0;

		internal int M2307(VehicleAsset P_0, VehicleAsset P_1)
		{
			return string.Compare(P_0.vehicleName, P_1.vehicleName, StringComparison.OrdinalIgnoreCase);
		}
	}

	private static readonly MethodInfo F1996 = typeof(InteractableVehicle).GetMethod("tryGetExit", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly Action<InteractableVehicle, float> F1997 = M2276(typeof(InteractableVehicle), "ReplicatedSpeed");

	private static readonly Action<InteractableVehicle, float> F1998 = M2276(typeof(InteractableVehicle), "ReplicatedForwardVelocity");

	private readonly CheatConfig F1999;

	private readonly List<InteractableVehicle> F2000 = new List<InteractableVehicle>();

	private readonly List<VehicleAsset> F2001 = new List<VehicleAsset>();

	private readonly List<VehicleAsset> F2002 = new List<VehicleAsset>();

	private bool F2003;

	private bool F2004;

	private float F2005;

	private float F2006;

	private string F2007;

	private InteractableVehicle F2008;

	private Rigidbody F2009;

	private bool F2010;

	private bool F2011;

	private RigidbodyInterpolation F2012;

	private RigidbodyConstraints F2013;

	private WheelCollider[] F2014;

	private bool[] F2015;

	private Collider[] F2016;

	private bool[] F2017;

	private InteractableVehicle F2018;

	private float F2019;

	private float F2020;

	private int F2021;

	private float F2022;

	private float F2023;

	[CompilerGenerated]
	private bool F2024;

	[CompilerGenerated]
	private bool F2025;

	[CompilerGenerated]
	private bool F2026 = true;

	[CompilerGenerated]
	private bool F2027;

	[CompilerGenerated]
	private bool F2028;

	[CompilerGenerated]
	private bool F2029;

	[CompilerGenerated]
	private float F2030;

	[CompilerGenerated]
	private float F2031;

	public string F2032 = "";

	public string F2033 = "";

	public string F2034 = "";

	public Vector2 F2035;

	public bool CarFlyActive
	{
		[CompilerGenerated]
		get
		{
			return F2024;
		}
		[CompilerGenerated]
		private set
		{
			F2024 = value;
		}
	}

	public bool CarFlyNotDriver
	{
		[CompilerGenerated]
		get
		{
			return F2025;
		}
		[CompilerGenerated]
		private set
		{
			F2025 = value;
		}
	}

	public bool CarFlyExitSafe
	{
		[CompilerGenerated]
		get
		{
			return F2026;
		}
		[CompilerGenerated]
		private set
		{
			F2026 = value;
		}
	}

	public bool CarFlyLowFuelCap
	{
		[CompilerGenerated]
		get
		{
			return F2027;
		}
		[CompilerGenerated]
		private set
		{
			F2027 = value;
		}
	}

	public bool CarFlyRecovSyncing
	{
		[CompilerGenerated]
		get
		{
			return F2028;
		}
		[CompilerGenerated]
		private set
		{
			F2028 = value;
		}
	}

	public bool CarFlyMpCapped
	{
		[CompilerGenerated]
		get
		{
			return F2029;
		}
		[CompilerGenerated]
		private set
		{
			F2029 = value;
		}
	}

	public float CarFlyCurrentSpeed
	{
		[CompilerGenerated]
		get
		{
			return F2030;
		}
		[CompilerGenerated]
		private set
		{
			F2030 = value;
		}
	}

	public float CarFlyHorizCap
	{
		[CompilerGenerated]
		get
		{
			return F2031;
		}
		[CompilerGenerated]
		private set
		{
			F2031 = value;
		}
	}

	public IReadOnlyList<VehicleAsset> Results => F2002;

	public InteractableVehicle Current
	{
		get
		{
			Player localPlayer = Player.LocalPlayer;
			if (localPlayer == null)
			{
				return null;
			}
			PlayerMovement movement = localPlayer.movement;
			if (movement == null)
			{
				return null;
			}
			return movement.getVehicle();
		}
	}

	private static Action<InteractableVehicle, float> M2276(Type P_0, string P_1)
	{
		try
		{
			MethodInfo methodInfo = P_0.GetProperty(P_1, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetSetMethod(nonPublic: true);
			return (methodInfo != null) ? ((Action<InteractableVehicle, float>)Delegate.CreateDelegate(typeof(Action<InteractableVehicle, float>), null, methodInfo)) : null;
		}
		catch
		{
			return null;
		}
	}

	private static void M2277(InteractableVehicle P_0)
	{
		if (!((Object)(object)P_0 == (Object)null))
		{
			F1997?.Invoke(P_0, 0f);
			F1998?.Invoke(P_0, 0f);
		}
	}

	public VehicleTools(CheatConfig P_0)
	{
		F1999 = P_0;
	}

	public void AttachHooks()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (!F2003)
		{
			VehicleManager.onDamageVehicleRequested = (DamageVehicleRequestHandler)Delegate.Combine((Delegate)(object)VehicleManager.onDamageVehicleRequested, (Delegate)new DamageVehicleRequestHandler(M2280));
			VehicleManager.onDamageTireRequested = (DamageTireRequestHandler)Delegate.Combine((Delegate)(object)VehicleManager.onDamageTireRequested, (Delegate)new DamageTireRequestHandler(M2281));
			F2003 = true;
		}
	}

	public void M2279()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (F2003)
		{
			VehicleManager.onDamageVehicleRequested = (DamageVehicleRequestHandler)Delegate.Remove((Delegate)(object)VehicleManager.onDamageVehicleRequested, (Delegate)new DamageVehicleRequestHandler(M2280));
			VehicleManager.onDamageTireRequested = (DamageTireRequestHandler)Delegate.Remove((Delegate)(object)VehicleManager.onDamageTireRequested, (Delegate)new DamageTireRequestHandler(M2281));
			F2003 = false;
		}
	}

	private void M2280(CSteamID P_0, InteractableVehicle P_1, ref ushort P_2, ref bool P_3, ref bool P_4, EDamageOrigin P_5)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		if (!F1999.IsActive || !WorldState.InSingleplayerWorld || (Object)(object)P_1 == (Object)null)
		{
			return;
		}
		bool flag = Time.realtimeSinceStartup <= WeaponTools.F2273 || Time.realtimeSinceStartup <= WeaponTools.F2274;
		bool flag2 = (int)P_5 == 27 || (int)P_5 == 2;
		if ((Object)(object)P_1 == (Object)(object)Current)
		{
			if ((F1999.VehicleGodMode | flag) || (flag2 && F1999.VehicleFly))
			{
				P_4 = false;
			}
			else
			{
				if (!F1999.GodMode)
				{
					return;
				}
				ushort num = (ushort)((P_1.asset != null && P_1.asset.health > 0) ? P_1.asset.health : 100);
				ushort num2 = (ushort)Mathf.Min((int)num, Mathf.Max(60, num / 4));
				if (P_1.health <= num2)
				{
					P_4 = false;
					return;
				}
				int num3 = P_1.health - num2;
				if (P_2 > num3)
				{
					P_2 = (ushort)num3;
				}
				if (P_2 == 0)
				{
					P_4 = false;
				}
			}
		}
		else if (flag2 && (Object)(object)P_1 == (Object)(object)F2018 && Time.realtimeSinceStartup <= F2019)
		{
			P_4 = false;
		}
		else
		{
			if (!flag || F1999.DemolitionBullets)
			{
				return;
			}
			Player localPlayer = Player.LocalPlayer;
			if ((Object)(object)localPlayer != (Object)null)
			{
				Vector3 val = ((Component)P_1).transform.position - ((Component)localPlayer).transform.position;
				if (val.sqrMagnitude <= 196f)
				{
					P_4 = false;
				}
			}
		}
	}

	private void M2281(CSteamID P_0, InteractableVehicle P_1, int P_2, ref bool P_3, EDamageOrigin P_4)
	{
		if (F1999.IsActive && (F1999.VehicleGodMode || F1999.VehicleFly) && WorldState.InSingleplayerWorld && (Object)(object)P_1 != (Object)null && (Object)(object)P_1 == (Object)(object)Current)
		{
			P_3 = false;
		}
	}

	private static bool M2282(bool P_0)
	{
		if (P_0 || GUIUtility.keyboardControl != 0 || PlayerPauseUI.active)
		{
			return false;
		}
		if (PlayerUI.window != null && PlayerUI.window.showCursor)
		{
			return false;
		}
		return true;
	}

	public void Tick(bool P_0)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !F1999.IsActive)
		{
			F2004 = false;
			M2291();
			return;
		}
		if (!F1999.VehicleFly)
		{
			M2291();
		}
		else
		{
			InteractableVehicle current = Current;
			if ((Object)(object)current != (Object)null && current.asset != null && !current.isExploded && current.isDriver)
			{
				Rigidbody component = ((Component)current).GetComponent<Rigidbody>();
				if ((Object)(object)component != (Object)null)
				{
					M2290(current, component);
					M2289(F1999.VehicleFlyNoclip);
					if (F1999.VehicleFlyNoclip)
					{
						if (component.detectCollisions)
						{
							component.detectCollisions = false;
						}
						if (!component.isKinematic)
						{
							component.velocity = Vector3.zero;
							component.angularVelocity = Vector3.zero;
						}
						M2277(current);
					}
				}
			}
		}
		if (!WorldState.InSingleplayerWorld)
		{
			F2004 = false;
			return;
		}
		InteractableVehicle current2 = Current;
		if ((Object)(object)current2 == (Object)null || current2.asset == null || current2.isExploded)
		{
			F2004 = false;
			return;
		}
		if (Time.realtimeSinceStartup >= F2005)
		{
			F2005 = Time.realtimeSinceStartup + 0.4f;
			if ((F1999.AutoRepairVehicle || F1999.VehicleGodMode) && current2.health < current2.asset.health)
			{
				current2.askRepair(current2.asset.health);
				if (current2.tires != null)
				{
					for (int i = 0; i < current2.tires.Length; i++)
					{
						current2.askRepairTire(i);
					}
				}
			}
			else if (F1999.GodMode && current2.asset.health > 0)
			{
				ushort num = (ushort)Mathf.Min((int)current2.asset.health, Mathf.Max(60, current2.asset.health / 4));
				if (current2.health < num)
				{
					current2.askRepair((ushort)(num - current2.health));
				}
			}
			if ((F1999.AutoRefuelVehicle || F1999.VehicleGodMode) && current2.fuel < current2.asset.fuel)
			{
				current2.askFillFuel(current2.asset.fuel);
			}
			if (F1999.VehicleGodMode && current2.usesBattery && !current2.isBatteryFull)
			{
				current2.askChargeBattery((ushort)10000);
			}
		}
		if (!F1999.VehicleFly && F1999.VehicleJump && !F1999.PhotoStudioMode && M2282(P_0))
		{
			if (Input.GetKeyDown((KeyCode)(((int)F1999.VehicleJumpKey == 0) ? 32 : ((int)F1999.VehicleJumpKey))) && Time.realtimeSinceStartup >= F2006)
			{
				F2006 = Time.realtimeSinceStartup + 0.45f;
				F2004 = true;
			}
		}
		else if (!F1999.VehicleJump)
		{
			F2004 = false;
		}
	}

	public void M2284()
	{
		F2004 = false;
		M2291();
	}

	public void M2285(bool P_0)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || !F1999.IsActive)
		{
			F2004 = false;
			M2291();
			return;
		}
		InteractableVehicle current = Current;
		if ((Object)(object)current == (Object)null || current.asset == null || current.isExploded)
		{
			F2004 = false;
			M2291();
			return;
		}
		if (!current.isDriver)
		{
			F2004 = false;
			M2291();
			CarFlyNotDriver = F1999.VehicleFly;
			return;
		}
		CarFlyNotDriver = false;
		if (F1999.VehicleFly)
		{
			F2004 = false;
			M2292(current, P_0);
			return;
		}
		M2291();
		if (!WorldState.InSingleplayerWorld)
		{
			F2004 = false;
			return;
		}
		Rigidbody component = ((Component)current).GetComponent<Rigidbody>();
		if ((Object)(object)component == (Object)null)
		{
			F2004 = false;
			return;
		}
		if (F1999.PhotoStudioMode || !M2282(P_0))
		{
			F2004 = false;
			return;
		}
		if (F1999.VehicleBoost && Input.GetKey((KeyCode)(((int)F1999.VehicleBoostKey == 0) ? 304 : ((int)F1999.VehicleBoostKey))))
		{
			component.AddForce(((Component)current).transform.forward * F1999.VehicleBoostPower, (ForceMode)5);
		}
		if (F2004)
		{
			F2004 = false;
			component.AddForce(Vector3.up * F1999.VehicleJumpPower, (ForceMode)2);
		}
	}

	internal static Vector3 M2286(Vector3 P_0, float P_1, bool P_2, bool P_3, bool P_4, float P_5, float P_6, float P_7, bool P_8, float P_9, float P_10, out float P_11, out float P_12)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp(P_1, 5f, 150f);
		if (P_3)
		{
			num *= 0.32f;
		}
		else if (P_2)
		{
			num *= 2.25f;
		}
		Vector3 val = ((P_0.sqrMagnitude > 0.0001f) ? (P_0.normalized * num) : Vector3.zero);
		if (!P_4)
		{
			P_11 = 0f;
			P_12 = 0f;
			return val;
		}
		float num2 = Mathf.Max(0.02f, P_9);
		float num3 = Mathf.Clamp(P_10, 0.35f, 1f);
		float num4 = (P_8 ? Mathf.Sqrt(0.5f) : Mathf.Sqrt(Mathf.Max(0.25f, P_5)));
		P_11 = num4 / num2 * 0.86f * num3;
		P_12 = Mathf.Max(1f, P_6) * 0.86f * num3;
		float num5 = Mathf.Max(1f, P_7) * 0.86f * num3;
		Vector2 val2 = new Vector2(val.x, val.z);
		float magnitude = val2.magnitude;
		if (magnitude > P_11 && magnitude > 0.0001f)
		{
			val2 *= P_11 / magnitude;
			val.x = val2.x;
			val.z = val2.y;
		}
		val.y = Mathf.Clamp(val.y, 0f - num5, P_12);
		return val;
	}

	internal static float M2287(EEngine P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)P_0 == 1)
		{
			return 18.5f;
		}
		if ((int)P_0 == 2)
		{
			return 8.5f;
		}
		return 0f;
	}

	internal static Vector3 M2288(Vector3 P_0, EEngine P_1, bool P_2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!P_2)
		{
			return P_0;
		}
		float num = M2287(P_1);
		if (num <= 0f)
		{
			return P_0;
		}
		float magnitude = P_0.magnitude;
		if (!(magnitude > num) || !(magnitude > 0.0001f))
		{
			return P_0;
		}
		return P_0 * (num / magnitude);
	}

	private void M2289(bool P_0)
	{
		if (F2016 == null)
		{
			return;
		}
		for (int i = 0; i < F2016.Length; i++)
		{
			Collider val = F2016[i];
			if (!((Object)(object)val == (Object)null))
			{
				bool flag = F2017 != null && i < F2017.Length && F2017[i];
				bool flag2 = !(val.isTrigger | P_0) && flag;
				if (val.enabled != flag2)
				{
					val.enabled = flag2;
				}
			}
		}
	}

	private void M2290(InteractableVehicle P_0, Rigidbody P_1)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2008 == (Object)(object)P_0 && (Object)(object)F2009 == (Object)(object)P_1)
		{
			return;
		}
		M2291();
		F2008 = P_0;
		F2009 = P_1;
		F2010 = P_1.useGravity;
		F2011 = P_1.detectCollisions;
		F2012 = P_1.interpolation;
		F2013 = P_1.constraints;
		F2014 = ((Component)P_0).GetComponentsInChildren<WheelCollider>(true);
		F2015 = new bool[F2014.Length];
		for (int i = 0; i < F2014.Length; i++)
		{
			F2015[i] = (Object)(object)F2014[i] != (Object)null && ((Collider)F2014[i]).enabled;
		}
		Bumper[] componentsInChildren = ((Component)P_0).GetComponentsInChildren<Bumper>(true);
		List<Collider> list = new List<Collider>(componentsInChildren.Length);
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			if ((Object)(object)componentsInChildren[j] == (Object)null)
			{
				continue;
			}
			Collider[] components = ((Component)componentsInChildren[j]).GetComponents<Collider>();
			for (int k = 0; k < components.Length; k++)
			{
				if ((Object)(object)components[k] != (Object)null)
				{
					list.Add(components[k]);
				}
			}
		}
		F2016 = list.ToArray();
		F2017 = new bool[F2016.Length];
		for (int l = 0; l < F2016.Length; l++)
		{
			F2017[l] = F2016[l].enabled;
		}
		if (!P_1.isKinematic)
		{
			P_1.velocity = Vector3.zero;
			P_1.angularVelocity = Vector3.zero;
		}
		M2277(P_0);
		Player localPlayer = Player.LocalPlayer;
		F2020 = ((Component)P_0).transform.eulerAngles.y;
		F2021 = (((Object)(object)((localPlayer != null) ? localPlayer.input : null) != (Object)null) ? localPlayer.input.recov : 0);
		F2022 = 0f;
		F2023 = 0f;
		CarFlyExitSafe = true;
	}

	private void M2291()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F2008 != (Object)null)
		{
			F2018 = F2008;
			F2019 = Time.realtimeSinceStartup + 2f;
		}
		if ((Object)(object)F2009 != (Object)null)
		{
			if (!F2009.isKinematic)
			{
				F2009.velocity = Vector3.zero;
				F2009.angularVelocity = Vector3.zero;
			}
			M2277(F2008);
			F2009.useGravity = F2010;
			F2009.detectCollisions = F2011;
			F2009.interpolation = F2012;
			F2009.constraints = F2013;
		}
		if (F2016 != null && F2017 != null)
		{
			for (int i = 0; i < F2016.Length; i++)
			{
				if ((Object)(object)F2016[i] != (Object)null)
				{
					F2016[i].enabled = F2017[i];
				}
			}
		}
		if (F2014 != null && F2015 != null)
		{
			for (int j = 0; j < F2014.Length; j++)
			{
				if ((Object)(object)F2014[j] != (Object)null)
				{
					((Collider)F2014[j]).enabled = F2015[j];
				}
			}
		}
		F2008 = null;
		F2009 = null;
		F2014 = null;
		F2015 = null;
		F2016 = null;
		F2017 = null;
		CarFlyActive = false;
		CarFlyNotDriver = false;
		CarFlyExitSafe = true;
		CarFlyLowFuelCap = false;
		CarFlyRecovSyncing = false;
		CarFlyMpCapped = false;
		CarFlyCurrentSpeed = 0f;
		CarFlyHorizCap = 0f;
	}

	private void M2292(InteractableVehicle P_0, bool P_1)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Invalid comparison between Unknown and I4
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody component = ((Component)P_0).GetComponent<Rigidbody>();
		if ((Object)(object)component == (Object)null)
		{
			M2291();
			return;
		}
		M2290(P_0, component);
		CarFlyActive = true;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Player localPlayer = Player.LocalPlayer;
		int num = (((Object)(object)((localPlayer != null) ? localPlayer.input : null) != (Object)null) ? localPlayer.input.recov : F2021);
		if (num != F2021)
		{
			F2021 = num;
			F2022 = realtimeSinceStartup + 0.5f;
		}
		if (component.isKinematic)
		{
			F2022 = Mathf.Max(F2022, realtimeSinceStartup + 0.35f);
		}
		CarFlyRecovSyncing = realtimeSinceStartup < F2022;
		bool vehicleFlyNoclip = F1999.VehicleFlyNoclip;
		component.useGravity = false;
		component.constraints = (RigidbodyConstraints)80;
		if ((int)component.interpolation == 0)
		{
			component.interpolation = (RigidbodyInterpolation)1;
		}
		if (component.detectCollisions == vehicleFlyNoclip)
		{
			component.detectCollisions = !vehicleFlyNoclip;
		}
		M2289(vehicleFlyNoclip);
		if (F2014 != null)
		{
			for (int i = 0; i < F2014.Length; i++)
			{
				WheelCollider val = F2014[i];
				if (!((Object)(object)val == (Object)null))
				{
					bool flag = !vehicleFlyNoclip && F2015 != null && i < F2015.Length && F2015[i];
					if (((Collider)val).enabled != flag)
					{
						((Collider)val).enabled = flag;
					}
				}
			}
		}
		Vector3 val2 = Vector3.zero;
		bool flag2 = false;
		bool flag3 = false;
		if (!F1999.PhotoStudioMode && M2282(P_1))
		{
			flag2 = Input.GetKey((KeyCode)304);
			flag3 = Input.GetKey((KeyCode)308);
			float num2 = 0f;
			if (Input.GetKey((KeyCode)100))
			{
				num2++;
			}
			if (Input.GetKey((KeyCode)97))
			{
				num2--;
			}
			if (Mathf.Abs(num2) > 0.01f)
			{
				float num3;
				if (flag3)
				{
					num3 = 70f;
				}
				else
				{
					num3 = (flag2 ? 135f : 105f);
				}
				F2020 = Mathf.Repeat(F2020 + num2 * num3 * Time.fixedDeltaTime, 360f);
			}
			Vector3 val3 = Quaternion.Euler(0f, F2020, 0f) * Vector3.forward;
			if (Input.GetKey((KeyCode)119))
			{
				val2 += val3;
			}
			if (Input.GetKey((KeyCode)115))
			{
				val2 -= val3;
			}
			if (Input.GetKey((KeyCode)32))
			{
				val2 += Vector3.up;
			}
			if (Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)99))
			{
				val2 -= Vector3.up;
			}
		}
		bool flag4 = false;
		if ((int)P_0.asset.engine == 0)
		{
			flag4 = P_0.usesFuel && P_0.fuel == 0;
		}
		else if ((int)P_0.asset.engine == 4)
		{
			flag4 = !WaterUtility.isPointUnderwater(((Component)P_0).transform.position + new Vector3(0f, -4f, 0f));
		}
		CarFlyLowFuelCap = (WorldState.IsExternalMultiplayer && F1999.VehicleFlyMpSafeClamp) & flag4;
		CarFlyMpCapped = WorldState.IsExternalMultiplayer && F1999.VehicleFlyMpSafeClamp;
		float num4 = (CarFlyRecovSyncing ? 0.72f : 1f);
		Vector3 val4 = M2286(val2, F1999.VehicleFlySpeed, flag2, flag3, CarFlyMpCapped, P_0.asset.sqrDelta, P_0.asset.validSpeedUp, P_0.asset.validSpeedDown, flag4, PlayerInput.RATE, num4, out var carFlyHorizCap, out var num5);
		if (!vehicleFlyNoclip)
		{
			val4 = M2288(val4, P_0.asset.engine, CarFlyMpCapped);
		}
		CarFlyHorizCap = carFlyHorizCap;
		Vector3 val5 = component.position + val4 * Time.fixedDeltaTime;
		if (F1999.VehicleFlyGroundGuard)
		{
			LevelInfo info = Level.info;
			if (!((((info != null) ? info.configData : null) != null && Level.info.configData.Use_Underground_Whitelist) ? UndergroundAllowlist.IsPositionWithinValidHeight(val5, 0.85f) : (val5.y >= LevelGround.getHeight(val5) - 0.85f)))
			{
				float num6 = LevelGround.getHeight(val5) - 0.65f;
				if (val5.y < num6)
				{
					float num7 = Mathf.Max(0f, (num6 - component.position.y) / Mathf.Max(0.02f, Time.fixedDeltaTime));
					val4.y = (CarFlyMpCapped ? Mathf.Min(num7, num5) : num7);
					val5.y = component.position.y + val4.y * Time.fixedDeltaTime;
				}
			}
		}
		CarFlyCurrentSpeed = val4.magnitude;
		if (!component.isKinematic)
		{
			if (vehicleFlyNoclip)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
				component.MovePosition(val5);
				component.MoveRotation(Quaternion.Euler(0f, F2020, 0f));
			}
			else
			{
				component.velocity = val4;
				component.angularVelocity = Vector3.zero;
				component.MoveRotation(Quaternion.Euler(0f, F2020, 0f));
			}
		}
		if (vehicleFlyNoclip)
		{
			M2277(P_0);
		}
		if (realtimeSinceStartup >= F2023)
		{
			F2023 = realtimeSinceStartup + 0.16f;
			CarFlyExitSafe = M2293(P_0);
		}
	}

	private static bool M2293(InteractableVehicle P_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || F1996 == null)
		{
			return true;
		}
		try
		{
			object[] parameters = new object[3]
			{
				(byte)0,
				Vector3.zero,
				(byte)0
			};
			object obj = F1996.Invoke(P_0, parameters);
			bool flag = default;
			int num;
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
			return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		}
		catch
		{
			return true;
		}
	}

	private void M2294()
	{
		if (F2001.Count > 0)
		{
			return;
		}
		List<VehicleAsset> list = new List<VehicleAsset>();
		Assets.find<VehicleAsset>(list);
		foreach (VehicleAsset item in list)
		{
			if (item != null && !string.IsNullOrEmpty(item.vehicleName))
			{
				F2001.Add(item);
			}
		}
		F2001.Sort((VehicleAsset P_0, VehicleAsset P_1) => string.Compare(P_0.vehicleName, P_1.vehicleName, StringComparison.OrdinalIgnoreCase));
	}

	public void SpawnVehicle()
	{
		F2001.Clear();
		F2002.Clear();
		F2007 = null;
	}

	public void M2296()
	{
		if (F2033 == F2007)
		{
			return;
		}
		F2007 = F2033;
		M2294();
		F2002.Clear();
		string text = (F2033 ?? "").Trim().ToLowerInvariant();
		bool flag = ushort.TryParse(text, out var result);
		foreach (VehicleAsset item in F2001)
		{
			if (text.Length <= 0 || item.vehicleName.ToLowerInvariant().Contains(text) || (flag && ((Asset)item).id == result))
			{
				F2002.Add(item);
				if (F2002.Count >= 1000)
				{
					break;
				}
			}
		}
	}

	public void M2297(Asset P_0)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			F2034 = "Player is not in world";
			return;
		}
		if (P_0 == null)
		{
			F2034 = "Vehicle asset not found";
			return;
		}
		InteractableVehicle val = VehicleTool.SpawnVehicleForPlayer(localPlayer, P_0);
		VehicleAsset val2 = (VehicleAsset)(object)((P_0 is VehicleAsset) ? P_0 : null);
		string text = ((val2 != null) ? val2.vehicleName : P_0.name);
		F2034 = (((Object)(object)val != (Object)null) ? ("Spawned: " + text) : "Vehicle spawn failed");
	}

	public void RepairVehicle()
	{
		ushort result;
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
		}
		else if (!ushort.TryParse(F2032, out result) || result == 0)
		{
			F2034 = "Invalid vehicle ID";
		}
		else
		{
			M2297((Asset)(object)VehicleTool.FindVehicleByLegacyIdAndHandleRedirects(result));
		}
	}

	public void M2299()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		InteractableVehicle val = Current ?? M2306(12f);
		if ((Object)(object)val == (Object)null || val.asset == null)
		{
			F2034 = "Enter or stand near a vehicle (12m)";
			return;
		}
		val.askRepair(val.asset.health);
		if (val.tires != null)
		{
			for (int i = 0; i < val.tires.Length; i++)
			{
				val.askRepairTire(i);
			}
		}
		F2034 = "Repaired: " + val.asset.vehicleName;
	}

	public void M2300()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		InteractableVehicle val = Current ?? M2306(12f);
		if ((Object)(object)val == (Object)null || val.asset == null)
		{
			F2034 = "Enter or stand near a vehicle (12m)";
			return;
		}
		val.askFillFuel(val.asset.fuel);
		F2034 = "Refueled: " + val.asset.vehicleName;
	}

	public void FlipVehicle()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		InteractableVehicle val = Current ?? M2306(12f);
		if ((Object)(object)val == (Object)null)
		{
			F2034 = "Enter or stand near a vehicle (12m)";
			return;
		}
		if (!val.usesBattery)
		{
			F2034 = "This vehicle does not use a battery";
			return;
		}
		val.askChargeBattery((ushort)10000);
		F2034 = "Battery charged to 100%";
	}

	public void M2302()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (!((Object)(object)localPlayer == (Object)null) && localPlayer.channel?.owner != null && !((Object)(object)localPlayer.quests == (Object)null))
		{
			InteractableVehicle val = Current ?? M2306(15f);
			if ((Object)(object)val == (Object)null)
			{
				F2034 = "No vehicle nearby";
				return;
			}
			bool flag = !val.isLocked;
			VehicleManager.ServerSetVehicleLock(val, flag ? localPlayer.channel.owner.playerID.steamID : CSteamID.Nil, flag ? localPlayer.quests.groupID : CSteamID.Nil, flag);
			F2034 = (flag ? "Vehicle locked to you" : "Vehicle unlocked");
		}
	}

	public void M2303()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return;
		}
		if ((Object)(object)Current != (Object)null)
		{
			F2034 = "Already inside a vehicle";
			return;
		}
		InteractableVehicle val = M2306(50f);
		if ((Object)(object)val == (Object)null)
		{
			F2034 = "No vehicle within 50m";
			return;
		}
		if (val.isLocked)
		{
			VehicleManager.ServerSetVehicleLock(val, CSteamID.Nil, CSteamID.Nil, false);
		}
		string f;
		if (!VehicleManager.ServerForcePassengerIntoVehicle(localPlayer, val))
		{
			f = "Could not enter vehicle";
		}
		else
		{
			VehicleAsset asset = val.asset;
			f = "Entered: " + ((asset != null) ? asset.vehicleName : null);
		}
		F2034 = f;
	}

	public void RemoveUnoccupiedVehicles()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
			return;
		}
		InteractableVehicle val = Current ?? M2306(15f);
		if ((Object)(object)val == (Object)null)
		{
			F2034 = "No vehicle nearby";
			return;
		}
		Rigidbody component = ((Component)val).GetComponent<Rigidbody>();
		Transform transform = ((Component)val).transform;
		transform.position += Vector3.up * 1.8f;
		((Component)val).transform.rotation = Quaternion.Euler(0f, ((Component)val).transform.eulerAngles.y, 0f);
		if ((Object)(object)component != (Object)null)
		{
			component.velocity = Vector3.zero;
			component.angularVelocity = Vector3.zero;
		}
		F2034 = "Flipped vehicle upright";
	}

	public void EnterNearestVehicle()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F2034 = "Singleplayer only";
		}
		else
		{
			if (VehicleManager.vehicles == null)
			{
				return;
			}
			List<InteractableVehicle> list = new List<InteractableVehicle>();
			foreach (InteractableVehicle vehicle in VehicleManager.vehicles)
			{
				if ((Object)(object)vehicle != (Object)null && !vehicle.anySeatsOccupied)
				{
					list.Add(vehicle);
				}
			}
			foreach (InteractableVehicle item in list)
			{
				VehicleManager.askVehicleDestroy(item);
			}
			F2034 = $"Removed {list.Count} unoccupied vehicles";
		}
	}

	private InteractableVehicle M2306(float P_0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			return null;
		}
		F2000.Clear();
		VehicleManager.getVehiclesInRadius(((Component)localPlayer).transform.position, P_0 * P_0, F2000);
		InteractableVehicle result = null;
		float num = float.MaxValue;
		foreach (InteractableVehicle item in F2000)
		{
			if (!((Object)(object)item == (Object)null) && !item.isExploded)
			{
				Vector3 val = ((Component)item).transform.position - ((Component)localPlayer).transform.position;
				float sqrMagnitude = val.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = item;
				}
			}
		}
		return result;
	}
}
