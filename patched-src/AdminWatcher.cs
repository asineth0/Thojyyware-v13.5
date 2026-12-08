using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

public sealed class AdminWatcher
{
	public struct T0146
	{
		public ulong SteamId;

		public int InstanceId;

		public string Name;

		public string CharacterName;

		public string WeaponName;

		public ulong GroupId;

		public bool SameGroup;

		public int Relation;

		public bool IsSelf;

		public bool IsAdmin;

		public EPlayerAdminUsageFlags AdminFlags;

		public bool IsVanished;

		public bool IsCulled;

		public bool IsDead;

		public int PingMs;

		public int Reputation;

		public float DistanceM;

		public Vector3 Position;

		public Player PlayerRef;

		public SteamPlayer SteamPlayerRef;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0147
	{
		public static readonly T0147 _003C_003E9 = new T0147();

		public static Comparison<T0146> _003C_003E9__69_0;

		internal int M1628(T0146 P_0, T0146 P_1)
		{
			int num = M1627(in P_0);
			int num2 = M1627(in P_1);
			if (num != num2)
			{
				return num2.CompareTo(num);
			}
			if (P_0.DistanceM >= 0f && P_1.DistanceM >= 0f)
			{
				return P_0.DistanceM.CompareTo(P_1.DistanceM);
			}
			if (P_0.DistanceM >= 0f)
			{
				return -1;
			}
			if (P_1.DistanceM >= 0f)
			{
				return 1;
			}
			return string.Compare(P_0.CharacterName, P_1.CharacterName, StringComparison.OrdinalIgnoreCase);
		}
	}

	private static readonly FieldInfo F1418 = typeof(SteamPlayer).GetField("_isAdmin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo F1419 = typeof(MainCamera).GetField("recentIshPosition", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo F1420 = typeof(PlayerAnimator).GetField("firstRenderer_0", BindingFlags.Instance | BindingFlags.NonPublic);

	private readonly CheatConfig F1421;

	private readonly List<T0146> F1422 = new List<T0146>(64);

	private readonly List<T0146> F1423 = new List<T0146>(16);

	private readonly Dictionary<ulong, float> F1424 = new Dictionary<ulong, float>(16);

	private readonly Dictionary<ulong, float> F1425 = new Dictionary<ulong, float>(32);

	private readonly HashSet<ulong> F1426 = new HashSet<ulong>();

	private float F1427;

	private float F1428;

	private float F1429 = 16f;

	private float F1430 = 4.2f;

	private Vector3 F1431;

	private bool F1432;

	private bool F1433;

	private float F1434 = -1f;

	[CompilerGenerated]
	private ulong F1435;

	[CompilerGenerated]
	private string F1436 = "";

	[CompilerGenerated]
	private int F1437;

	[CompilerGenerated]
	private int F1438;

	[CompilerGenerated]
	private int F1439;

	[CompilerGenerated]
	private int F1440;

	[CompilerGenerated]
	private string F1441 = "";

	public Action<string, string, int> F1442;

	public IReadOnlyList<T0146> Clients => F1422;

	public IReadOnlyList<T0146> Alerts => F1423;

	public ulong SpectateSteamId
	{
		[CompilerGenerated]
		get
		{
			return F1435;
		}
		[CompilerGenerated]
		private set
		{
			F1435 = value;
		}
	}

	public string SpectateTargetName
	{
		[CompilerGenerated]
		get
		{
			return F1436;
		}
		[CompilerGenerated]
		private set
		{
			F1436 = value;
		}
	}

	public bool IsSpectating => SpectateSteamId > 0L;

	public int AdminCount
	{
		[CompilerGenerated]
		get
		{
			return F1437;
		}
		[CompilerGenerated]
		private set
		{
			F1437 = value;
		}
	}

	public int VanishedCount
	{
		[CompilerGenerated]
		get
		{
			return F1438;
		}
		[CompilerGenerated]
		private set
		{
			F1438 = value;
		}
	}

	public int FriendCount
	{
		[CompilerGenerated]
		get
		{
			return F1439;
		}
		[CompilerGenerated]
		private set
		{
			F1439 = value;
		}
	}

	public int KosCount
	{
		[CompilerGenerated]
		get
		{
			return F1440;
		}
		[CompilerGenerated]
		private set
		{
			F1440 = value;
		}
	}

	public string LastMessage
	{
		[CompilerGenerated]
		get
		{
			return F1441;
		}
		[CompilerGenerated]
		private set
		{
			F1441 = value;
		}
	}

	public AdminWatcher(CheatConfig P_0)
	{
		F1421 = P_0;
	}

	public static bool M1611(Player P_0, Player P_1)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_1 == (Object)null || (Object)(object)P_0.quests == (Object)null || (Object)(object)P_1.quests == (Object)null)
		{
			return false;
		}
		try
		{
			return P_0.quests.isMemberOfSameGroupAs(P_1);
		}
		catch
		{
			CSteamID groupID = P_0.quests.groupID;
			CSteamID groupID2 = P_1.quests.groupID;
			return groupID != CSteamID.Nil && groupID == groupID2;
		}
	}

	public static ulong M1612(SteamPlayer P_0, Player P_1)
	{
		// Some live SteamPlayer records have a playerID whose SteamID holder is not
		// initialized yet; relation lookups must not abort the player ESP/aim loops.
		try
		{
			if (P_0 != null && P_0.playerID != null)
			{
				return P_0.playerID.steamID.m_SteamID;
			}
			if ((Object)(object)P_1 != (Object)null && (Object)(object)P_1.channel != (Object)null && P_1.channel.owner != null && P_1.channel.owner.playerID != null)
			{
				return P_1.channel.owner.playerID.steamID.m_SteamID;
			}
		}
		catch
		{
		}
		return 0uL;
	}

	public static bool M1613(CheatConfig P_0, Player P_1, Player P_2, SteamPlayer P_3 = null)
	{
		if ((Object)(object)P_2 == (Object)null)
		{
			return false;
		}
		if ((Object)(object)P_2 == (Object)(object)P_1)
		{
			return true;
		}
		if (P_0 != null)
		{
			if (P_0.IgnoreGroupMembers && M1611(P_1, P_2))
			{
				return true;
			}
			ulong num = M1612(P_3, P_2);
			if (num != 0L && P_0.GetRelationKind(num) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool M1614(CheatConfig P_0, Player P_1, SteamPlayer P_2 = null)
	{
		if (P_0 == null || (Object)(object)P_1 == (Object)null)
		{
			return false;
		}
		ulong num = M1612(P_2, P_1);
		if (num != 0L)
		{
			return P_0.GetRelationKind(num) == 2;
		}
		return false;
	}

	public static bool M1615(SteamPlayer P_0)
	{
		if (P_0 == null)
		{
			return false;
		}
		try
		{
			if (F1418 != null)
			{
				object value = F1418.GetValue(P_0);
				if (value is bool)
				{
					return (bool)value;
				}
			}
		}
		catch
		{
		}
		return P_0.isAdmin;
	}

	public static string M1616(SteamPlayer P_0)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null || P_0.playerID == null)
		{
			return "Player";
		}
		if (!string.IsNullOrEmpty(P_0.playerID.characterName))
		{
			return P_0.playerID.characterName;
		}
		if (!string.IsNullOrEmpty(P_0.playerID.playerName))
		{
			return P_0.playerID.playerName;
		}
		return P_0.playerID.steamID.m_SteamID.ToString();
	}

	public void M1617()
	{
		M1622();
		F1422.Clear();
		F1423.Clear();
		F1424.Clear();
		F1425.Clear();
		F1426.Clear();
		AdminCount = 0;
		VanishedCount = 0;
		FriendCount = 0;
		KosCount = 0;
	}

	public void M1618()
	{
		F1427 = 0f;
	}

	public void M1619(bool P_0)
	{
		if (!WorldState.InWorld || Provider.clients == null || Provider.client == null)
		{
			if (IsSpectating)
			{
				M1622();
			}
			if (F1422.Count > 0)
			{
				F1422.Clear();
			}
			if (F1423.Count > 0)
			{
				F1423.Clear();
			}
			AdminCount = 0;
			VanishedCount = 0;
		}
		else
		{
			if (IsSpectating && (F1421.FreecamEnabled || F1421.PhotoStudioMode || !F1421.Is3dFxAllowed))
			{
				M1622();
			}
			if (IsSpectating && !P_0 && GUIUtility.keyboardControl == 0 && (Input.GetKeyDown((KeyCode)279) || Input.GetKeyDown((KeyCode)27)))
			{
				M1622();
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup >= F1427)
			{
				F1427 = realtimeSinceStartup + 0.28f;
				try
				{
					M1626(realtimeSinceStartup);
				}
				catch
				{
				}
			}
		}
	}

	public void M1620(bool P_0)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSpectating)
		{
			return;
		}
		if (!WorldState.InWorld || !F1421.Is3dFxAllowed || F1421.FreecamEnabled || F1421.PhotoStudioMode)
		{
			M1622();
			return;
		}
		SteamPlayer val = M1625(SpectateSteamId);
		Player val2 = ((val != null) ? val.player : null);
		Player localPlayer = Player.LocalPlayer;
		Camera instance = MainCamera.instance;
		if (val == null || (Object)(object)val2 == (Object)null || (Object)(object)val2 == (Object)(object)localPlayer || (Object)(object)((Component)val2).transform == (Object)null || (Object)(object)instance == (Object)null)
		{
			LastMessage = "Spectate ended (target left or unavailable)";
			M1622();
			return;
		}
		Vector3 position = ((Component)val2).transform.position;
		Vector3 val3 = position - PlayerManager.CulledPosition;
		if (val3.sqrMagnitude < 4f)
		{
			LastMessage = "Spectate paused (target network-culled by server distance)";
			M1622();
			return;
		}
		if ((Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null)
		{
			F1433 = F1433 || localPlayer.look.isIgnoringInput;
			localPlayer.look.isIgnoringInput = true;
		}
		if (!P_0 && GUIUtility.keyboardControl == 0 && !PlayerPauseUI.active && (PlayerUI.window == null || !PlayerUI.window.showCursor))
		{
			FreecamController.M2331(out var num, out var num2);
			float num3 = FreecamController.M2332(instance.fieldOfView) * 2.2f;
			F1428 = Mathf.Repeat(F1428 + num * num3, 360f);
			F1429 = Mathf.Clamp(F1429 - num2 * num3, -82f, 82f);
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (Mathf.Abs(axis) > 0.001f)
			{
				F1430 = Mathf.Clamp(F1430 - axis * 3.5f, 1.8f, 20f);
			}
		}
		Vector3 val4 = position + Vector3.up * 1.45f;
		Quaternion val5 = Quaternion.Euler(F1429, F1428, 0f);
		Vector3 val6 = -(val5 * Vector3.forward);
		float num4 = F1430;
		RaycastHit val7 = default;
		if (Physics.SphereCast(val4, 0.28f, val6, out val7, F1430, RayMasks.BLOCK_PLAYERCAM, (QueryTriggerInteraction)1))
		{
			num4 = Mathf.Max(0.45f, val7.distance - 0.1f);
		}
		Vector3 val8 = val4 + val6 * num4;
		F1431 = (F1432 ? Vector3.Lerp(F1431, val8, 1f - Mathf.Exp((0f - Time.unscaledDeltaTime) * 22f)) : val8);
		F1432 = true;
		((Component)instance).transform.position = F1431;
		((Component)instance).transform.rotation = val5;
		if (F1434 < 1f)
		{
			F1434 = instance.fieldOfView;
		}
		try
		{
			F1419?.SetValue(null, ((Component)instance).transform.position);
		}
		catch
		{
		}
		if ((Object)(object)((localPlayer != null) ? localPlayer.animator : null) != (Object)null)
		{
			if ((Object)(object)localPlayer.animator.viewmodelCamera != (Object)null && ((Behaviour)localPlayer.animator.viewmodelCamera).enabled)
			{
				((Behaviour)localPlayer.animator.viewmodelCamera).enabled = false;
			}
			object obj2 = F1420?.GetValue(localPlayer.animator);
			Renderer val9 = (Renderer)((obj2 is Renderer) ? obj2 : null);
			if (val9 != null && val9.enabled)
			{
				val9.enabled = false;
			}
		}
	}

	public bool M1621(ulong P_0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldState.InWorld || P_0 == 0L || P_0 == Provider.client.m_SteamID)
		{
			return false;
		}
		SteamPlayer val = M1625(P_0);
		if ((Object)(object)((val != null) ? val.player : null) == (Object)null || (Object)(object)((Component)val.player).transform == (Object)null)
		{
			LastMessage = "Player has no active body in view range";
			return false;
		}
		Vector3 val2 = ((Component)val.player).transform.position - PlayerManager.CulledPosition;
		if (val2.sqrMagnitude < 4f)
		{
			LastMessage = "Cannot spectate: player is culled by server distance";
			return false;
		}
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)((localPlayer != null) ? localPlayer.look : null) != (Object)null)
		{
			F1433 = localPlayer.look.isIgnoringInput;
		}
		SpectateSteamId = P_0;
		SpectateTargetName = M1616(val);
		F1428 = ((Component)val.player).transform.eulerAngles.y;
		F1429 = 16f;
		F1432 = false;
		LastMessage = "Spectating " + SpectateTargetName;
		return true;
	}

	public void M1622()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		if (SpectateSteamId == 0L && !F1432)
		{
			return;
		}
		SpectateSteamId = 0uL;
		SpectateTargetName = "";
		F1432 = false;
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer != (Object)null)
		{
			if ((Object)(object)localPlayer.look != (Object)null)
			{
				localPlayer.look.isIgnoringInput = F1433;
			}
			if ((Object)(object)localPlayer.animator != (Object)null)
			{
				if ((Object)(object)localPlayer.animator.viewmodelCamera != (Object)null)
				{
					((Behaviour)localPlayer.animator.viewmodelCamera).enabled = true;
				}
				object obj = F1420?.GetValue(localPlayer.animator);
				Renderer val = (Renderer)((obj is Renderer) ? obj : null);
				if (val != null)
				{
					EPlayerPerspective val2 = (EPlayerPerspective)(((Object)(object)localPlayer.look != (Object)null) ? ((int)localPlayer.look.perspective) : 0);
					bool flag = (Object)(object)localPlayer.life != (Object)null && localPlayer.life.isDead;
					val.enabled = !flag && (int)val2 == 0;
				}
			}
		}
		F1433 = false;
		if (F1434 > 5f && (Object)(object)MainCamera.instance != (Object)null)
		{
			MainCamera.instance.fieldOfView = F1434;
		}
		F1434 = -1f;
	}

	public static string M1623(ulong P_0)
	{
		if (P_0 == 0L)
		{
			return "Invalid SteamID";
		}
		GUIUtility.systemCopyBuffer = P_0.ToString();
		return $"Copied SteamID: {P_0}";
	}

	public static string M1624(ulong P_0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == 0L)
		{
			return "Invalid SteamID";
		}
		try
		{
			if (SteamUtils.IsOverlayEnabled())
			{
				SteamFriends.ActivateGameOverlayToUser("steamid", new CSteamID(P_0));
				return $"Opened Steam Overlay profile ({P_0})";
			}
		}
		catch
		{
		}
		try
		{
			Application.OpenURL("https://steamcommunity.com/profiles/" + P_0);
			return $"Opened profile URL ({P_0})";
		}
		catch
		{
			GUIUtility.systemCopyBuffer = "https://steamcommunity.com/profiles/" + P_0;
			return "Copied profile URL to clipboard";
		}
	}

	private static SteamPlayer M1625(ulong P_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<SteamPlayer> clients = Provider.clients;
		if (clients == null || P_0 == 0L)
		{
			return null;
		}
		for (int i = 0; i < clients.Count; i++)
		{
			SteamPlayer val = clients[i];
			if (val != null && val.playerID != null && val.playerID.steamID.m_SteamID == P_0)
			{
				return val;
			}
		}
		return null;
	}

	private void M1626(float P_0)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Invalid comparison between Unknown and I4
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		F1422.Clear();
		F1423.Clear();
		AdminCount = 0;
		VanishedCount = 0;
		FriendCount = 0;
		KosCount = 0;
		List<SteamPlayer> clients = Provider.clients;
		if (clients == null || Provider.client == null)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : Vector3.zero);
		ulong steamID = Provider.client.m_SteamID;
		float num = ((Level.size > 0) ? ((float)(int)Level.size * 0.5f) : 2048f) + 260f;
		for (int i = 0; i < clients.Count; i++)
		{
			SteamPlayer val2 = clients[i];
			if (val2 == null || val2.playerID == null)
			{
				continue;
			}
			ulong steamID2 = val2.playerID.steamID.m_SteamID;
			Player player = val2.player;
			bool flag = steamID2 == steamID || ((Object)(object)localPlayer != (Object)null && (Object)(object)player == (Object)(object)localPlayer);
			bool flag2 = M1615(val2);
			EPlayerAdminUsageFlags val3 = (EPlayerAdminUsageFlags)(((Object)(object)player != (Object)null) ? ((int)player.AdminUsageFlags) : 0);
			if ((int)val3 != 0)
			{
				flag2 = true;
			}
			bool flag3 = (Object)(object)((player != null) ? player.life : null) != (Object)null && player.life.isDead;
			bool flag4 = false;
			bool flag5 = false;
			float distanceM = -1f;
			Vector3 val4 = Vector3.zero;
			if ((Object)(object)player == (Object)null || (Object)(object)((Component)player).transform == (Object)null)
			{
				if (!flag && !flag3)
				{
					if (!F1425.TryGetValue(steamID2, out var value))
					{
						F1425[steamID2] = P_0;
						value = P_0;
					}
					if (P_0 - value >= 8f)
					{
						flag5 = true;
					}
					else
					{
						flag4 = true;
					}
				}
			}
			else
			{
				F1425.Remove(steamID2);
				val4 = ((Component)player).transform.position;
				bool flag6 = float.IsNaN(val4.x) || float.IsNaN(val4.y) || float.IsNaN(val4.z) || float.IsInfinity(val4.sqrMagnitude);
				int num2;
				if (!flag6)
				{
					Vector3 val5 = val4 - PlayerManager.CulledPosition;
					num2 = ((val5.sqrMagnitude < 4f) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
				flag4 = (byte)num2 != 0;
				if (!flag && !flag3 && !flag4)
				{
					bool flag7 = val4.sqrMagnitude < 1.5f;
					bool flag8 = val4.y < -180f || val4.y > 2200f;
					bool flag9 = Mathf.Abs(val4.x) > num || Mathf.Abs(val4.z) > num;
					bool flag10 = (Object)(object)val2.model == (Object)null && (Object)(object)player.third == (Object)null;
					bool flag11 = (((int)val3 & 1) > 0);
					if (flag6 | flag7 | flag8 | flag9 | flag10 | flag11)
					{
						flag5 = true;
					}
					else if ((Object)(object)localPlayer != (Object)null)
					{
						distanceM = Vector3.Distance(val, val4);
					}
				}
			}
			bool sameGroup = !flag && (Object)(object)player != (Object)null && M1611(localPlayer, player);
			int num3 = ((!flag) ? F1421.GetRelationKind(steamID2) : 0);
			switch (num3)
			{
			case 1:
				FriendCount++;
				break;
			case 2:
				KosCount++;
				break;
			}
			if (flag2)
			{
				AdminCount++;
			}
			if (flag5)
			{
				VanishedCount++;
			}
			string weaponName = (((Object)(object)((player != null) ? player.equipment : null) != (Object)null && player.equipment.HasValidUseable && player.equipment.asset != null) ? player.equipment.asset.itemName : "");
			T0146 item = new T0146
			{
				SteamId = steamID2,
				InstanceId = (((Object)(object)player != (Object)null) ? ((Object)player).GetInstanceID() : 0),
				Name = ((!string.IsNullOrEmpty(val2.playerID.playerName)) ? val2.playerID.playerName : M1616(val2)),
				CharacterName = M1616(val2),
				WeaponName = weaponName,
				GroupId = val2.playerID.group.m_SteamID,
				SameGroup = sameGroup,
				Relation = num3,
				IsSelf = flag,
				IsAdmin = flag2,
				AdminFlags = val3,
				IsVanished = flag5,
				IsCulled = flag4,
				IsDead = flag3,
				PingMs = Mathf.Clamp(Mathf.RoundToInt(val2.ping * 1000f), 0, 9999),
				Reputation = (((Object)(object)((player != null) ? player.skills : null) != (Object)null) ? player.skills.reputation : 0),
				DistanceM = distanceM,
				Position = val4,
				PlayerRef = player,
				SteamPlayerRef = val2
			};
			F1422.Add(item);
			if (!flag && (flag2 | flag5))
			{
				F1423.Add(item);
				if ((F1421.VanishDetector & flag5) && F1426.Add(steamID2) && (!F1424.TryGetValue(steamID2, out var value2) || P_0 >= value2))
				{
					F1424[steamID2] = P_0 + 15f;
					string text = (flag2 ? "Admin/Vanish" : "Vanish anomaly");
					F1442?.Invoke(text + ": " + item.CharacterName, "Vanish Watch", 2);
				}
			}
		}
		F1422.Sort((T0146 t, T0146 t2) =>
		{
			int num4 = M1627(in t);
			int num5 = M1627(in t2);
			if (num4 != num5)
			{
				return num5.CompareTo(num4);
			}
			if (t.DistanceM >= 0f && t2.DistanceM >= 0f)
			{
				return t.DistanceM.CompareTo(t2.DistanceM);
			}
			if (t.DistanceM >= 0f)
			{
				return -1;
			}
			return (t2.DistanceM >= 0f) ? 1 : string.Compare(t.CharacterName, t2.CharacterName, StringComparison.OrdinalIgnoreCase);
		});
	}

	private static int M1627(in T0146 P_0)
	{
		if (P_0.IsSelf)
		{
			return -10;
		}
		int num = 0;
		if (P_0.IsVanished)
		{
			num += 100;
		}
		if (P_0.IsAdmin)
		{
			num += 60;
		}
		if (P_0.Relation == 2)
		{
			num += 40;
		}
		if (P_0.DistanceM >= 0f)
		{
			num += 20;
		}
		if (P_0.SameGroup || P_0.Relation == 1)
		{
			num += 5;
		}
		return num;
	}
}
