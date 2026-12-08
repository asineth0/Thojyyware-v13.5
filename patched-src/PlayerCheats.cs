using SDG.Framework.Water;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

public class PlayerCheats
{
	private readonly CheatConfig F1397;

	private float F1398;

	private float F1399 = -1f;

	private float F1400 = -1f;

	private float F1401 = -1f;

	private bool F1402;

	private bool F1403;

	private bool F1404;

	private float F1405 = 1f;

	private float F1406 = 1f;

	private float F1407 = 1f;

	private bool F1408;

	private PlayerLife F1409;

	private bool F1410;

	private Vector3 F1411;

	private float F1412;

	private bool F1413;

	private GameObject F1414;

	private BoxCollider F1415;

	public string F1416 = "";

	private int F1417;

	public bool IsGrappling => F1410;

	public Vector3 GrappleAnchor
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return F1411;
		}
	}

	public PlayerCheats(CheatConfig P_0)
	{
		F1397 = P_0;
	}

	public void M1583()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (!F1408)
		{
			DamageTool.damagePlayerRequested += M1586;
			F1408 = true;
		}
	}

	public void M1584()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (F1408)
		{
			DamageTool.damagePlayerRequested -= M1586;
			M1585(null);
			M1598();
			F1408 = false;
		}
	}

	private void M1585(PlayerLife P_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		if (!((Object)(object)F1409 == (Object)(object)P_0))
		{
			if ((Object)(object)F1409 != (Object)null)
			{
				F1409.OnFallDamageRequested -= M1587;
			}
			F1409 = P_0;
			if ((Object)(object)F1409 != (Object)null)
			{
				F1409.OnFallDamageRequested += M1587;
			}
		}
	}

	private void M1586(ref DamagePlayerParameters P_0, ref bool P_1)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		if (F1397.IsActive && WorldState.InSingleplayerWorld && !((Object)(object)P_0.player != (Object)(object)Player.LocalPlayer))
		{
			if (F1397.GodMode)
			{
				P_1 = false;
			}
			else if ((Time.realtimeSinceStartup <= WeaponTools.F2274 || Time.realtimeSinceStartup <= WeaponTools.F2273) && ((int)P_0.cause == 16 || (int)P_0.cause == 17 || (int)P_0.cause == 22 || (int)P_0.cause == 19 || (int)P_0.cause == 21 || (int)P_0.cause == 3))
			{
				P_1 = false;
			}
		}
	}

	private void M1587(PlayerLife P_0, float P_1, ref float P_2, ref bool P_3)
	{
		if (F1397.IsActive && WorldState.InSingleplayerWorld && !((Object)(object)P_0 == (Object)null) && !((Object)(object)((PlayerCaller)P_0).player != (Object)(object)Player.LocalPlayer) && (F1397.GodMode || F1397.Fly || F1397.AirJump || F1397.GrapplingHook || F1397.WallClimb || Time.realtimeSinceStartup < F1412))
		{
			P_3 = false;
		}
	}

	public void M1588(bool P_0)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Player.LocalPlayer;
		M1585(((Object)(object)localPlayer != (Object)null) ? localPlayer.life : null);
		if (!F1397.IsActive || !WorldState.InSingleplayerWorld || (Object)(object)localPlayer == (Object)null || (Object)(object)localPlayer.life == (Object)null || localPlayer.life.isDead)
		{
			F1410 = false;
			F1413 = false;
			M1601();
			M1605();
			M1597();
			return;
		}
		M1600(localPlayer.movement);
		M1595(localPlayer);
		if (F1397.Fly && !F1413)
		{
			if ((Object)(object)localPlayer.movement != (Object)null)
			{
				localPlayer.movement.pendingLaunchVelocity = Vector3.zero;
			}
			F1412 = Time.realtimeSinceStartup + 2.5f;
		}
		else if (!F1397.Fly && F1413)
		{
			F1412 = Time.realtimeSinceStartup + 3.5f;
		}
		F1413 = F1397.Fly;
		if (F1397.Fly)
		{
			F1410 = false;
			M1603(localPlayer, P_0);
		}
		else
		{
			if (F1397.GrapplingHook)
			{
				M1592(localPlayer, P_0);
			}
			else
			{
				F1410 = false;
			}
			if (!F1410 && F1397.WallClimb)
			{
				M1593(localPlayer, P_0);
			}
			if (!F1410 && F1397.AirJump)
			{
				M1604(localPlayer, P_0);
			}
		}
		if (Time.realtimeSinceStartup >= F1398)
		{
			F1398 = Time.realtimeSinceStartup + 0.2f;
			M1599(localPlayer.life);
		}
	}

	private bool M1589(bool P_0)
	{
		if (P_0 || GUIUtility.keyboardControl != 0 || PlayerPauseUI.active || F1397.PhotoStudioMode)
		{
			return false;
		}
		if (PlayerUI.window != null && PlayerUI.window.showCursor)
		{
			return false;
		}
		return true;
	}

	private bool M1590(bool P_0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!M1589(P_0))
		{
			return false;
		}
		if ((int)F1397.GrappleKey != 0 && Input.GetKey(F1397.GrappleKey))
		{
			return true;
		}
		if (F1397.GrappleUseMiddleMouse && Input.GetKey((KeyCode)325))
		{
			return true;
		}
		return false;
	}

	private bool M1591(bool P_0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!M1589(P_0))
		{
			return false;
		}
		if ((int)F1397.GrappleKey != 0 && Input.GetKeyDown(F1397.GrappleKey))
		{
			return true;
		}
		if (F1397.GrappleUseMiddleMouse && Input.GetKeyDown((KeyCode)325))
		{
			return true;
		}
		return false;
	}

	private void M1592(Player P_0, bool P_1)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0.movement.getVehicle() != (Object)null)
		{
			F1410 = false;
			return;
		}
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		if (M1591(P_1))
		{
			int num = RayMasks.BLOCK_COLLISION & -513;
			RaycastHit val = default;
			if (Physics.Raycast(((Component)instance).transform.position + ((Component)instance).transform.forward * 0.45f, ((Component)instance).transform.forward, out val, Mathf.Clamp(F1397.GrappleRange, 20f, 500f), num, (QueryTriggerInteraction)1))
			{
				F1411 = val.point + val.normal * 0.45f;
				F1410 = true;
				F1412 = Time.realtimeSinceStartup + 5f;
			}
		}
		if (!F1410)
		{
			return;
		}
		if (!M1589(P_1))
		{
			F1412 = Time.realtimeSinceStartup + 5f;
			F1410 = false;
			return;
		}
		if (!M1590(P_1))
		{
			Vector3 val2 = F1411 - ((Component)P_0).transform.position;
			if (val2.sqrMagnitude > 4f)
			{
				Vector3 val3 = val2.normalized * Mathf.Min(F1397.GrappleSpeed * 0.55f, 24f);
				val3.y = Mathf.Max(val3.y, 5.5f);
				P_0.movement.pendingLaunchVelocity = val3;
			}
			F1412 = Time.realtimeSinceStartup + 5f;
			F1410 = false;
			return;
		}
		F1412 = Time.realtimeSinceStartup + 5f;
		Vector3 val4 = F1411 + Vector3.up * 0.35f - (((Component)P_0).transform.position + Vector3.up * 0.9f);
		float magnitude = val4.magnitude;
		if (magnitude < 1.55f)
		{
			P_0.movement.pendingLaunchVelocity = new Vector3(0f, 1.25f, 0f);
			return;
		}
		Vector3 val5 = val4 / magnitude;
		float num2 = Mathf.Clamp(F1397.GrappleSpeed, 12f, 95f);
		Vector3 val6 = val5 * num2;
		if (P_0.movement.isGrounded)
		{
			val6.y = Mathf.Max(val6.y, 4.5f);
		}
		P_0.movement.pendingLaunchVelocity = val6;
	}

	private void M1593(Player P_0, bool P_1)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (!M1589(P_1) || (Object)(object)P_0.movement.getVehicle() != (Object)null || !Input.GetKey((KeyCode)119))
		{
			return;
		}
		Vector3 position = ((Component)P_0).transform.position;
		Vector3 forward = ((Component)P_0).transform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude < 0.001f)
		{
			return;
		}
		forward.Normalize();
		int num = RayMasks.BLOCK_COLLISION & -513;
		RaycastHit val = default;
		bool flag = Physics.Raycast(position + Vector3.up * 0.35f, forward, out val, 0.92f, num, (QueryTriggerInteraction)1);
		RaycastHit val2 = default;
		bool flag2 = Physics.Raycast(position + Vector3.up * 1.05f, forward, out val2, 0.92f, num, (QueryTriggerInteraction)1);
		RaycastHit val3 = default;
		bool flag3 = Physics.Raycast(position + Vector3.up * 1.85f, forward, out val3, 1.05f, num, (QueryTriggerInteraction)1);
		RaycastHit val4 = (flag2 ? val2 : val);
		if ((flag | flag2) && Mathf.Abs(val4.normal.y) < 0.55f)
		{
			F1412 = Time.realtimeSinceStartup + 3.5f;
			float num2 = Mathf.Clamp(F1397.WallClimbSpeed, 3f, 26f);
			if (Input.GetKey((KeyCode)32))
			{
				num2 *= 1.35f;
			}
			if (!flag3)
			{
				P_0.movement.pendingLaunchVelocity = forward * 4.8f + Vector3.up * Mathf.Max(6.2f, num2 * 0.7f);
			}
			else
			{
				P_0.movement.pendingLaunchVelocity = forward * 1.8f + Vector3.up * num2;
			}
		}
	}

	public static bool M1594(Vector3 P_0, out float P_1)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		float[] array = new float[2] { -0.5f, -2.5f };
		bool flag = default;
		float num = default;
		for (int i = 0; i < array.Length; i++)
		{
			WaterUtility.getUnderwaterInfo(new Vector3(P_0.x, P_0.y + array[i], P_0.z), out flag, out num);
			if ((flag || num > -500f) && WaterUtility.isPointUnderwater(new Vector3(P_0.x, num - 0.25f, P_0.z)))
			{
				P_1 = num;
				return true;
			}
		}
		if (LevelLighting.isSea)
		{
			float waterSurfaceElevation = LevelLighting.getWaterSurfaceElevation(0f);
			if (waterSurfaceElevation > -500f && WaterUtility.isPointUnderwater(new Vector3(P_0.x, waterSurfaceElevation - 0.25f, P_0.z)))
			{
				P_1 = waterSurfaceElevation;
				return true;
			}
		}
		P_1 = -9999f;
		return false;
	}

	private void M1595(Player P_0)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		if (!F1397.IsActive || !F1397.JesusMode || F1397.Fly)
		{
			M1597();
			return;
		}
		InteractableVehicle val = (((Object)(object)P_0.movement != (Object)null) ? P_0.movement.getVehicle() : null);
		if ((Object)(object)val == (Object)null && GUIUtility.keyboardControl == 0 && Input.GetKey((KeyCode)306))
		{
			M1597();
			return;
		}
		Vector3 val2 = (((Object)(object)val != (Object)null) ? ((Component)val).transform.position : ((Component)P_0).transform.position);
		if (!M1594(val2, out var num))
		{
			M1597();
			return;
		}
		if (LevelGround.getHeight(val2) > num + 0.15f)
		{
			M1597();
			return;
		}
		if (val2.y < num - 1.6f && !WaterUtility.isPointUnderwater(val2 + Vector3.up * 0.5f))
		{
			int num2 = RayMasks.BLOCK_COLLISION & -529;
			if (Physics.Raycast(val2 + Vector3.up * 0.5f, Vector3.up, num - val2.y, num2, (QueryTriggerInteraction)1))
			{
				M1597();
				return;
			}
		}
		M1596();
		float num3 = (((Object)(object)val != (Object)null) ? 11f : 5.5f);
		if ((Object)(object)F1415 != (Object)null)
		{
			F1415.size = new Vector3(num3, 1.2f, num3);
		}
		F1414.SetActive(true);
		float num4 = num + 0.06f;
		F1414.transform.position = new Vector3(val2.x, num4 - 0.6f, val2.z);
		F1414.transform.rotation = Quaternion.identity;
		if ((Object)(object)val != (Object)null)
		{
			if (((Component)val).transform.position.y < num - 0.35f)
			{
				((Component)val).transform.position = new Vector3(val2.x, num4 + 0.45f, val2.z);
				Rigidbody val3 = default;
				if (((Component)val).TryGetComponent<Rigidbody>(out val3) && val3.velocity.y < 0f)
				{
					val3.velocity = new Vector3(val3.velocity.x, 1.5f, val3.velocity.z);
				}
			}
		}
		else if (((Component)P_0).transform.position.y < num - 0.35f)
		{
			P_0.teleportToLocationUnsafe(new Vector3(val2.x, num4 + 0.15f, val2.z), P_0.look.yaw);
		}
	}

	private void M1596()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)F1414 != (Object)null))
		{
			F1414 = new GameObject("thojyy_water_platform")
			{
				layer = 20,
				hideFlags = (HideFlags)61
			};
			Object.DontDestroyOnLoad((Object)(object)F1414);
			F1415 = F1414.AddComponent<BoxCollider>();
			F1415.size = new Vector3(42f, 1.2f, 42f);
		}
	}

	private void M1597()
	{
		if ((Object)(object)F1414 != (Object)null && F1414.activeSelf)
		{
			F1414.SetActive(false);
		}
	}

	private void M1598()
	{
		if ((Object)(object)F1414 != (Object)null)
		{
			Object.Destroy((Object)(object)F1414);
			F1414 = null;
			F1415 = null;
		}
	}

	private void M1599(PlayerLife P_0)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		if (F1397.GodMode)
		{
			if (P_0.health < 100)
			{
				P_0.askHeal((byte)100, true, true);
			}
			if (P_0.isBleeding)
			{
				P_0.serverSetBleeding(false);
			}
			if (P_0.isBroken)
			{
				P_0.serverSetLegsBroken(false);
			}
		}
		if (F1397.NoBleeding && P_0.isBleeding)
		{
			P_0.serverSetBleeding(false);
		}
		if (F1397.NoBrokenLegs && P_0.isBroken)
		{
			P_0.serverSetLegsBroken(false);
		}
		if ((F1397.NoHunger || F1397.GodMode) && P_0.food < 100)
		{
			P_0.askEat((byte)100);
		}
		if ((F1397.NoThirst || F1397.GodMode) && P_0.water < 100)
		{
			P_0.askDrink((byte)100);
		}
		if ((F1397.NoVirus || F1397.GodMode) && P_0.virus < 100)
		{
			P_0.askDisinfect((byte)100);
		}
		if ((F1397.InfiniteStamina || F1397.GodMode) && P_0.stamina < 100)
		{
			P_0.serverModifyStamina(100f);
		}
		if ((F1397.InfiniteOxygen || F1397.GodMode) && P_0.oxygen < 100)
		{
			P_0.askBreath((byte)100);
		}
		if ((F1397.KeepWarm || F1397.GodMode) && ((int)P_0.temperature == 0 || (int)P_0.temperature == 1))
		{
			P_0.serverModifyWarmth(200f);
		}
	}

	private void M1600(PlayerMovement P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		int instanceID = ((Object)P_0).GetInstanceID();
		if (instanceID != F1417)
		{
			F1417 = instanceID;
			F1402 = (F1403 = (F1404 = false));
			F1405 = (F1406 = (F1407 = 1f));
			M1601();
		}
		if (F1397.PhotoStudioMode || F1397.FreecamEnabled)
		{
			return;
		}
		if (!Mathf.Approximately(F1397.SpeedMultiplier, 1f))
		{
			if (!F1402)
			{
				F1405 = P_0.pluginSpeedMultiplier;
				F1402 = true;
			}
			if (!Mathf.Approximately(F1399, F1397.SpeedMultiplier) || !Mathf.Approximately(P_0.pluginSpeedMultiplier, F1397.SpeedMultiplier))
			{
				P_0.sendPluginSpeedMultiplier(F1397.SpeedMultiplier);
				F1399 = F1397.SpeedMultiplier;
			}
		}
		else if (F1402)
		{
			P_0.sendPluginSpeedMultiplier(F1405);
			F1402 = false;
			F1399 = -1f;
		}
		if (!Mathf.Approximately(F1397.JumpMultiplier, 1f))
		{
			if (!F1403)
			{
				F1406 = P_0.pluginJumpMultiplier;
				F1403 = true;
			}
			if (!Mathf.Approximately(F1400, F1397.JumpMultiplier) || !Mathf.Approximately(P_0.pluginJumpMultiplier, F1397.JumpMultiplier))
			{
				P_0.sendPluginJumpMultiplier(F1397.JumpMultiplier);
				F1400 = F1397.JumpMultiplier;
			}
		}
		else if (F1403)
		{
			P_0.sendPluginJumpMultiplier(F1406);
			F1403 = false;
			F1400 = -1f;
		}
		float num = (F1397.Fly ? 0f : F1397.GravityMultiplier);
		if (F1397.Fly || !Mathf.Approximately(F1397.GravityMultiplier, 1f))
		{
			if (!F1404)
			{
				F1407 = P_0.pluginGravityMultiplier;
				F1404 = true;
			}
			if (!Mathf.Approximately(F1401, num) || !Mathf.Approximately(P_0.pluginGravityMultiplier, num))
			{
				P_0.sendPluginGravityMultiplier(num);
				F1401 = num;
			}
		}
		else if (F1404)
		{
			P_0.sendPluginGravityMultiplier(F1407);
			F1404 = false;
			F1401 = -1f;
		}
	}

	public void M1601()
	{
		F1399 = (F1400 = (F1401 = -1f));
	}

	public void M1602()
	{
		F1397.SpeedMultiplier = 1f;
		F1397.JumpMultiplier = 1f;
		F1397.GravityMultiplier = 1f;
	}

	private void M1603(Player P_0, bool P_1)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0.movement == (Object)null || (Object)(object)P_0.movement.getVehicle() != (Object)null)
		{
			return;
		}
		F1412 = Time.realtimeSinceStartup + 2.5f;
		P_0.movement.pendingLaunchVelocity = Vector3.zero;
		if (!M1589(P_1))
		{
			return;
		}
		Camera instance = MainCamera.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			Vector3 forward = ((Component)instance).transform.forward;
			Vector3 right = ((Component)instance).transform.right;
			Vector3 val = Vector3.zero;
			if (Input.GetKey((KeyCode)119))
			{
				val += forward;
			}
			if (Input.GetKey((KeyCode)115))
			{
				val -= forward;
			}
			if (Input.GetKey((KeyCode)100))
			{
				val += right;
			}
			if (Input.GetKey((KeyCode)97))
			{
				val -= right;
			}
			if (Input.GetKey((KeyCode)32))
			{
				val += Vector3.up;
			}
			if (Input.GetKey((KeyCode)306))
			{
				val -= Vector3.up;
			}
			if (!(val.sqrMagnitude < 0.0001f))
			{
				float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
				float num2 = F1397.FlySpeed * (Input.GetKey((KeyCode)304) ? 3f : 1f);
				Vector3 val2 = ((Component)P_0).transform.position + val.normalized * num2 * num;
				P_0.teleportToLocationUnsafe(val2, P_0.look.yaw);
			}
		}
	}

	private void M1604(Player P_0, bool P_1)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (M1589(P_1) && !((Object)(object)P_0.movement.getVehicle() != (Object)null) && !P_0.movement.isGrounded && Input.GetKeyDown((KeyCode)32))
		{
			F1412 = Time.realtimeSinceStartup + 4f;
			P_0.movement.pendingLaunchVelocity = new Vector3(0f, 8.5f * Mathf.Max(1f, F1397.JumpMultiplier), 0f);
		}
	}

	public void M1605()
	{
		F1410 = false;
		F1413 = false;
		M1597();
		Player localPlayer = Player.LocalPlayer;
		PlayerMovement val = ((localPlayer != null) ? localPlayer.movement : null);
		if ((Object)(object)val != (Object)null)
		{
			if (F1402)
			{
				val.sendPluginSpeedMultiplier(F1405);
				F1402 = false;
			}
			if (F1403)
			{
				val.sendPluginJumpMultiplier(F1406);
				F1403 = false;
			}
			if (F1404)
			{
				val.sendPluginGravityMultiplier(F1407);
				F1404 = false;
			}
		}
		else
		{
			F1402 = (F1403 = (F1404 = false));
		}
		M1601();
	}

	public void M1606()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1416 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerLife val = ((localPlayer != null) ? localPlayer.life : null);
		if (!((Object)(object)val == (Object)null) && !val.isDead)
		{
			val.askHeal((byte)100, true, true);
			val.askEat((byte)100);
			val.askDrink((byte)100);
			val.askRest((byte)100);
			val.askDisinfect((byte)100);
			val.askBreath((byte)100);
			val.serverModifyStamina(100f);
			val.serverModifyHallucination(-100f);
			val.serverModifyWarmth(200f);
			if (val.isBleeding)
			{
				val.serverSetBleeding(false);
			}
			if (val.isBroken)
			{
				val.serverSetLegsBroken(false);
			}
			F1416 = "Restored all vitals and cleared negative conditions";
		}
	}

	public void M1607(int P_0)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1416 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (localPlayer != null)
		{
			PlayerSkills skills = localPlayer.skills;
			if (skills != null)
			{
				skills.ServerModifyExperience(P_0);
			}
		}
		F1416 = string.Format("Applied {0}{1} XP", (P_0 >= 0) ? "+" : "", P_0);
	}

	public void M1608()
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1416 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		if (localPlayer != null)
		{
			PlayerSkills skills = localPlayer.skills;
			if (skills != null)
			{
				skills.ServerUnlockAllSkills();
			}
		}
		F1416 = "Unlocked and maxed out all skills";
	}

	public void M1609(int P_0)
	{
		if (!WorldState.InSingleplayerWorld)
		{
			F1416 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerSkills val = ((localPlayer != null) ? localPlayer.skills : null);
		if (!((Object)(object)val == (Object)null))
		{
			int num = P_0 - val.reputation;
			if (num != 0)
			{
				val.askRep(num);
			}
			F1416 = $"Reputation set to {val.reputation}";
		}
	}

	public void M1610()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InSingleplayerWorld)
		{
			F1416 = "Singleplayer only";
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		PlayerLife val = ((localPlayer != null) ? localPlayer.life : null);
		if ((Object)(object)val == (Object)null || val.isDead)
		{
			return;
		}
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
		CSteamID val2 = ((obj != null) ? localPlayer.channel.owner.playerID.steamID : Provider.client);
		bool godMode = F1397.GodMode;
		F1397.GodMode = false;
		try
		{
			EPlayerKill val3 = default;
			val.askDamage(byte.MaxValue, Vector3.up, (EDeathCause)10, (ELimb)12, val2, out val3);
		}
		finally
		{
			F1397.GodMode = godMode;
		}
	}
}
