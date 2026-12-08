using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using SDG.Framework.Modules;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

public class DiagnosticDump
{
	[Serializable]
	[CompilerGenerated]
	private sealed class T0157
	{
		public static readonly T0157 _003C_003E9 = new T0157();

		public static Comparison<(float dist, string regionTag, BarricadeDrop drop, InteractableStorage st)> _003C_003E9__42_0;

		public static Comparison<RaycastHit> _003C_003E9__42_1;

		public static Comparison<ItemStorageAsset> _003C_003E9__47_0;

		internal int M2018((float dist, string regionTag, BarricadeDrop drop, InteractableStorage st) P_0, (float dist, string regionTag, BarricadeDrop drop, InteractableStorage st) P_1)
		{
			return P_0.dist.CompareTo(P_1.dist);
		}

		internal int M2019(RaycastHit P_0, RaycastHit P_1)
		{
			return P_0.distance.CompareTo(P_1.distance);
		}

		internal int M2020(ItemStorageAsset P_0, ItemStorageAsset P_1)
		{
			return ((Asset)P_0).id.CompareTo(((Asset)P_1).id);
		}
	}

	[CompilerGenerated]
	private string F1540 = "";

	[CompilerGenerated]
	private string F1541 = "";

	[CompilerGenerated]
	private string F1542 = "No dump taken yet";

	[CompilerGenerated]
	private string F1543 = "";

	[CompilerGenerated]
	private int F1544;

	[CompilerGenerated]
	private int F1545;

	[CompilerGenerated]
	private int F1546;

	public string F1547 = "";

	private readonly List<ItemStorageAsset> F1548 = new List<ItemStorageAsset>(128);

	private readonly List<string> F1549 = new List<string>(256);

	public static string DumpsDir => Path.Combine(Application.persistentDataPath, "thojyy_dumps");

	public string LastDumpText
	{
		[CompilerGenerated]
		get
		{
			return F1540;
		}
		[CompilerGenerated]
		private set
		{
			F1540 = value;
		}
	}

	public string LastDumpPath
	{
		[CompilerGenerated]
		get
		{
			return F1541;
		}
		[CompilerGenerated]
		private set
		{
			F1541 = value;
		}
	}

	public string LastSummary
	{
		[CompilerGenerated]
		get
		{
			return F1542;
		}
		[CompilerGenerated]
		private set
		{
			F1542 = value;
		}
	}

	public string LastDumpTime
	{
		[CompilerGenerated]
		get
		{
			return F1543;
		}
		[CompilerGenerated]
		private set
		{
			F1543 = value;
		}
	}

	public int LastStorageCount
	{
		[CompilerGenerated]
		get
		{
			return F1544;
		}
		[CompilerGenerated]
		private set
		{
			F1544 = value;
		}
	}

	public int LastBlockedCount
	{
		[CompilerGenerated]
		get
		{
			return F1545;
		}
		[CompilerGenerated]
		private set
		{
			F1545 = value;
		}
	}

	public int TotalDumpsTaken
	{
		[CompilerGenerated]
		get
		{
			return F1546;
		}
		[CompilerGenerated]
		private set
		{
			F1546 = value;
		}
	}

	public IReadOnlyList<string> PreviewLines => F1549;

	public bool M2001(ThroughWallInteract P_0, bool P_1 = true)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(16384);
			DateTime now = DateTime.Now;
			string text = now.ToString("yyyy-MM-dd HH:mm:ss");
			stringBuilder.AppendLine("============================================================");
			stringBuilder.AppendLine("  thojyy.cc — Unturned Server & Storage Diagnostic Dump");
			stringBuilder.AppendLine("  Generated : " + text);
			stringBuilder.AppendLine("  Game Ver  : " + Provider.APP_VERSION);
			stringBuilder.AppendLine("============================================================");
			stringBuilder.AppendLine();
			M2006(stringBuilder);
			M2007(stringBuilder, P_0);
			M2008(stringBuilder, out var num, out var num2);
			M2011(stringBuilder);
			M2012(stringBuilder);
			M2013(stringBuilder);
			M2015(stringBuilder);
			string text2 = stringBuilder.ToString();
			string text3 = M2004(text2, now);
			LastDumpText = text2;
			LastDumpPath = text3;
			LastDumpTime = now.ToString("HH:mm:ss");
			LastStorageCount = num;
			LastBlockedCount = num2;
			TotalDumpsTaken++;
			M2016(text2);
			if (P_1)
			{
				try
				{
					GUIUtility.systemCopyBuffer = text2;
				}
				catch
				{
				}
			}
			LastSummary = $"{num} storages ({num2} LOS-hit) @ {LastDumpTime}";
			F1547 = (string.IsNullOrEmpty(text3) ? $"Dump copied to clipboard ({num} storages)" : $"Dump saved ({num} storages): {Path.GetFileName(text3)}");
			return true;
		}
		catch (Exception ex)
		{
			F1547 = "Dump error: " + ex.Message;
			return false;
		}
	}

	public bool M2002()
	{
		if (string.IsNullOrEmpty(LastDumpText))
		{
			F1547 = "No dump captured yet";
			return false;
		}
		try
		{
			GUIUtility.systemCopyBuffer = LastDumpText;
			F1547 = "Copied last dump to clipboard";
			return true;
		}
		catch (Exception ex)
		{
			F1547 = "Clipboard error: " + ex.Message;
			return false;
		}
	}

	public bool M2003()
	{
		if (string.IsNullOrEmpty(LastDumpPath))
		{
			F1547 = "No saved dump path yet";
			return false;
		}
		try
		{
			GUIUtility.systemCopyBuffer = LastDumpPath;
			F1547 = "Copied dump path to clipboard";
			return true;
		}
		catch (Exception ex)
		{
			F1547 = "Clipboard error: " + ex.Message;
			return false;
		}
	}

	private static string M2004(string P_0, DateTime P_1)
	{
		Directory.CreateDirectory(DumpsDir);
		string arg = M2005((!string.IsNullOrEmpty(Provider.map)) ? Provider.map : "menu");
		string path = $"dump_{arg}_{P_1:yyyyMMdd_HHmmss}.txt";
		string text = Path.Combine(DumpsDir, path);
		File.WriteAllText(text, P_0, Encoding.UTF8);
		return text;
	}

	private static string M2005(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "unknown";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			bool flag = c == ' ' || c == '.' || c == '/' || c == '\\';
			int num = 0;
			while (!flag && num < invalidFileNameChars.Length)
			{
				if (c == invalidFileNameChars[num])
				{
					flag = true;
				}
				num++;
			}
			stringBuilder.Append(flag ? '_' : c);
		}
		if (stringBuilder.Length <= 0)
		{
			return "unknown";
		}
		return stringBuilder.ToString();
	}

	private static void M2006(StringBuilder P_0)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		P_0.AppendLine("[1] SERVER & SESSION");
		P_0.AppendLine($"Connected      : {Provider.isConnected} | IsLocalHost/SP: {Provider.isServer}");
		P_0.AppendLine("Server Name    : " + (Provider.serverName ?? "(null)"));
		P_0.AppendLine($"Server SteamID : {Provider.server}");
		P_0.AppendLine("Map            : " + (Provider.map ?? "(none)"));
		if (Level.info != null)
		{
			P_0.AppendLine($"Level Info     : {Level.info.name} | Size={Level.info.size} | Type={Level.info.type} | WorkshopID={Level.info.publishedFileId}");
		}
		P_0.AppendLine($"Mode / Camera  : {Provider.mode} | {Provider.cameraMode} | PvP={Provider.isPvP} | Cheats={Provider.hasCheats}");
		P_0.AppendLine($"Client Ping    : {Provider.ClientPingMs} ms");
		if (Provider.ip != 0)
		{
			P_0.AppendLine($"Provider IP    : {Parser.getIPFromUInt32(Provider.ip)}:{Provider.port}");
		}
		SteamServerAdvertisement currentServerAdvertisement = Provider.CurrentServerAdvertisement;
		if (currentServerAdvertisement != null)
		{
			P_0.AppendLine("Adv Name       : " + currentServerAdvertisement.name);
			P_0.AppendLine($"Adv Endpoint   : {Parser.getIPFromUInt32(currentServerAdvertisement.ip)}:{currentServerAdvertisement.connectionPort} (query {currentServerAdvertisement.queryPort}) | SteamID={currentServerAdvertisement.steamID}");
			P_0.AppendLine(string.Format("Adv Framework  : {0} | Transport={1}", currentServerAdvertisement.pluginFramework, currentServerAdvertisement.networkTransport ?? "?"));
			P_0.AppendLine($"Adv Security   : VAC={currentServerAdvertisement.IsVACSecure} | ThirdPartyAC={currentServerAdvertisement.IsThirdpartyAntiCheatEnabled}");
			P_0.AppendLine($"Adv Players    : {currentServerAdvertisement.players}/{currentServerAdvertisement.maxPlayers} | AdvPing={currentServerAdvertisement.PingMs}ms | Workshop={currentServerAdvertisement.isWorkshop}");
		}
		else
		{
			P_0.AppendLine("Adv Info       : (null — singleplayer or SteamID direct connect)");
		}
		int num = ((Provider.clients != null) ? Provider.clients.Count : 0);
		int num2 = 0;
		if (Provider.clients != null)
		{
			for (int i = 0; i < Provider.clients.Count; i++)
			{
				if (Provider.clients[i] != null && Provider.clients[i].isAdmin)
				{
					num2++;
				}
			}
		}
		P_0.AppendLine($"Visible Clients: {num} (Visible Admins: {num2})");
		P_0.AppendLine();
	}

	private static void M2007(StringBuilder P_0, ThroughWallInteract P_1)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		P_0.AppendLine("[2] LOCAL PLAYER & LAST INTERACT ATTEMPT");
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null)
		{
			P_0.AppendLine("LocalPlayer    : (null — not in world)");
			P_0.AppendLine();
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		Vector3 val = (((Object)(object)localPlayer.look != (Object)null) ? localPlayer.look.getEyesPosition() : (position + Vector3.up * 1.55f));
		Vector3 val2 = (((Object)(object)localPlayer.look != (Object)null) ? localPlayer.look.GetEyesPositionWithoutLeaning() : val);
		string text = (((Object)(object)localPlayer.stance != (Object)null) ? ((object)localPlayer.stance.stance/*cast due to constrained. prefix*/).ToString() : "?");
		int num = (((Object)(object)localPlayer.animator != (Object)null) ? localPlayer.animator.lean : 0);
		bool flag = (Object)(object)localPlayer.animator != (Object)null && localPlayer.animator.leanLeft;
		bool flag2 = (Object)(object)localPlayer.animator != (Object)null && localPlayer.animator.leanRight;
		CSteamID val3 = (((Object)(object)localPlayer.quests != (Object)null) ? localPlayer.quests.groupID : CSteamID.Nil);
		P_0.AppendLine($"SteamID/Group  : {Provider.client} / {val3}");
		P_0.AppendLine("Body Pos       : " + M2017(position));
		P_0.AppendLine("Eye Pos        : " + M2017(val) + " (NoLean: " + M2017(val2) + ")");
		P_0.AppendLine($"Stance / Lean  : {text} | lean={num} (L={flag}, R={flag2})");
		if ((Object)(object)localPlayer.inventory != (Object)null)
		{
			P_0.AppendLine(string.Format("Inventory      : isStoring={0} | isTrunk={1} | storageRef={2}", localPlayer.inventory.isStoring, localPlayer.inventory.isStorageTrunk, ((Object)(object)localPlayer.inventory.storage != (Object)null) ? "SET" : "null"));
		}
		Interactable interactable = PlayerInteract.interactable;
		P_0.AppendLine("Native Focus   : " + (((Object)(object)interactable != (Object)null) ? (((object)interactable).GetType().Name + " (" + ((Object)interactable).name + ")") : "none"));
		if (P_1 != null && P_1.F1914.Valid)
		{
			ThroughWallInteract.T0195 f = P_1.F1914;
			P_0.AppendLine($"Last Attempt   : {f.Name} (AssetID={f.AssetId}, NetId=0x{f.NetId:X8}) @ {f.BodyDistance:0.00}m | QuickGrab={f.QuickGrab}");
			P_0.AppendLine($"Attempt Result : {f.Outcome} (HadStructHit={f.HadStructHit}, FloorSkin={f.IsFloorSkinHit}, Peek='{f.PeekHint}')");
			if (f.HadStructHit)
			{
				P_0.AppendLine("Blocking Hit   : Layer=" + f.HitLayerName + " | Collider=" + f.HitColliderName + " | Root=" + f.HitRootName);
			}
		}
		else
		{
			P_0.AppendLine("Last Attempt   : (none)");
		}
		P_0.AppendLine();
	}

	private static void M2008(StringBuilder P_0, out int P_1, out int P_2)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		P_1 = 0;
		P_2 = 0;
		P_0.AppendLine("[3] NEARBY STORAGES (<= 25m) & BLOCK_BARRICADE_INTERACT_LOS BREAKDOWN");
		P_0.AppendLine($"RayMasks.BLOCK_BARRICADE_INTERACT_LOS = 0x{RayMasks.BLOCK_BARRICADE_INTERACT_LOS:X8} (STRUCTURE|MEDIUM|LARGE)");
		Player localPlayer = Player.LocalPlayer;
		if ((Object)(object)localPlayer == (Object)null || BarricadeManager.regions == null)
		{
			P_0.AppendLine("(Not in world or BarricadeManager.regions is null)");
			P_0.AppendLine();
			return;
		}
		Vector3 position = ((Component)localPlayer).transform.position;
		Vector3 val = (((Object)(object)localPlayer.look != (Object)null) ? localPlayer.look.getEyesPosition() : (position + Vector3.up * 1.55f));
		Camera instance = MainCamera.instance;
		Vector3 val2 = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.position : val);
		Vector3 val3 = (((Object)(object)instance != (Object)null) ? ((Component)instance).transform.forward : ((Component)localPlayer).transform.forward);
		CSteamID client = Provider.client;
		CSteamID val4 = (((Object)(object)localPlayer.quests != (Object)null) ? localPlayer.quests.groupID : CSteamID.Nil);
		List<(float, string, BarricadeDrop, InteractableStorage)> list = new List<(float, string, BarricadeDrop, InteractableStorage)>(32);
		byte b = default;
		byte b2 = default;
		if (Regions.tryGetCoordinate(position, out b, out b2))
		{
			int bARRICADE_REGIONS = BarricadeManager.BARRICADE_REGIONS;
			int num = Math.Max(0, b - bARRICADE_REGIONS);
			int num2 = Math.Min(Regions.WORLD_SIZE - 1, b + bARRICADE_REGIONS);
			int num3 = Math.Max(0, b2 - bARRICADE_REGIONS);
			int num4 = Math.Min(Regions.WORLD_SIZE - 1, b2 + bARRICADE_REGIONS);
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					BarricadeRegion val5 = BarricadeManager.regions[i, j];
					if (val5 != null && val5.drops != null)
					{
						M2009(val5.drops, $"Grid[{i},{j}]", position, 625f, list);
					}
				}
			}
		}
		if (BarricadeManager.vehicleRegions != null)
		{
			for (int k = 0; k < BarricadeManager.vehicleRegions.Count; k++)
			{
				VehicleBarricadeRegion val6 = BarricadeManager.vehicleRegions[k];
				if (val6 != null && ((BarricadeRegion)val6).drops != null)
				{
					string arg = (((Object)(object)val6.vehicle != (Object)null && val6.vehicle.asset != null) ? val6.vehicle.asset.vehicleName : "Vehicle");
					M2009(((BarricadeRegion)val6).drops, $"Vehicle[{k}:{arg}]", position, 625f, list);
				}
			}
		}
		list.Sort(((float dist, string regionTag, BarricadeDrop drop, InteractableStorage st) tuple2, (float dist, string regionTag, BarricadeDrop drop, InteractableStorage st) tuple3) => tuple2.dist.CompareTo(tuple3.dist));
		P_1 = list.Count;
		if (list.Count == 0)
		{
			P_0.AppendLine("(No storages found within 25m)");
			P_0.AppendLine();
			return;
		}
		RaycastHit val9 = default;
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			(float, string, BarricadeDrop, InteractableStorage) tuple = list[num5];
			BarricadeDrop item = tuple.Item3;
			InteractableStorage item2 = tuple.Item4;
			Vector3 position2 = ((Component)item2).transform.position;
			Vector3 val7 = position2 - val2;
			float magnitude = val7.magnitude;
			float num6 = ((magnitude > 0.05f) ? Vector3.Angle(val3, val7 / magnitude) : 0f);
			ushort num7 = (ushort)((item.asset != null) ? ((Asset)item.asset).id : 0);
			string text = ((item.asset != null && !string.IsNullOrEmpty(((ItemAsset)item.asset).itemName)) ? ((ItemAsset)item.asset).itemName : ((Object)item2).name);
			string text2 = ((item.asset != null) ? ((Asset)item.asset).GetOriginName() : "?");
			string text3 = ((item.asset != null) ? ((object)item.asset.build/*cast due to constrained. prefix*/).ToString() : "?");
			bool flag = item.asset != null && item.asset.isLocked;
			bool flag2 = ((Interactable)item2).checkInteractable();
			bool flag3 = item2.checkStore(client, val4);
			bool flag4 = ThroughWallInteract.M2252(val, position2, item.model, out var _);
			if (flag4)
			{
				P_2++;
			}
			P_0.AppendLine($"  #{num5 + 1} [{tuple.Item2}] {text} | ID={num7} | Build={text3} | Origin={text2} | NetId=0x{item.GetNetId().id:X8}");
			P_0.AppendLine($"      Pos={M2017(position2)} | BodyDist={tuple.Item1:0.00}m | CamAngle={num6:0.0}deg");
			P_0.AppendLine($"      AssetLocked={flag} | Owner={item2.owner} | Group={item2.group} | checkInteractable={flag2} | checkStore={flag3} | isOpen={item2.isOpen} | isDisplay={item2.isDisplay} | closeOutside={item2.shouldCloseWhenOutsideRange}");
			if (!flag4)
			{
				if (Physics.Linecast(val, position2, out val9, 202375168, (QueryTriggerInteraction)1) && (Object)(object)val9.collider != (Object)null)
				{
					string arg2 = LayerMask.LayerToName(((Component)val9.collider).gameObject.layer);
					P_0.AppendLine($"      ServerLOS=CLEAR (non-blocking hit: Layer={arg2} Obj={((Object)val9.collider).name} @ {val9.distance:0.00}m)");
				}
				else
				{
					P_0.AppendLine("      ServerLOS=CLEAR");
				}
				continue;
			}
			Vector3 val10 = position2 - val;
			float magnitude2 = val10.magnitude;
			P_0.AppendLine($"      ServerLOS=BLOCKED (TotalRay={magnitude2:0.00}m)");
			if (!(magnitude2 > 0.01f))
			{
				continue;
			}
			RaycastHit[] array = Physics.RaycastAll(val, val10 / magnitude2, magnitude2, RayMasks.BLOCK_BARRICADE_INTERACT_LOS, (QueryTriggerInteraction)1);
			Array.Sort(array, (RaycastHit val12, RaycastHit val13) => val12.distance.CompareTo(val13.distance));
			for (int num8 = 0; num8 < array.Length && num8 < 6; num8++)
			{
				RaycastHit val11 = array[num8];
				if (!((Object)(object)val11.collider == (Object)null))
				{
					bool flag5 = (Object)(object)item.model != (Object)null && ((Object)(object)val11.transform == (Object)(object)item.model || val11.transform.IsChildOf(item.model));
					int layer = ((Component)val11.collider).gameObject.layer;
					string text4 = LayerMask.LayerToName(layer);
					string text5 = M2010(val11.transform);
					P_0.AppendLine(string.Format("        Hit[{0}]: d={1:0.00}m | Layer={2}({3}) | Col={4} | Normal={5}{6} | {7}", num8, val11.distance, layer, text4, ((Object)val11.collider).name, M2017(val11.normal), flag5 ? " [SELF]" : "", text5));
				}
			}
		}
		P_0.AppendLine();
	}

	private static void M2009(List<BarricadeDrop> P_0, string P_1, Vector3 P_2, float P_3, List<(float dist, string regionTag, BarricadeDrop drop, InteractableStorage st)> P_4)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < P_0.Count; i++)
		{
			BarricadeDrop val = P_0[i];
			if (val == null || (Object)(object)val.model == (Object)null)
			{
				continue;
			}
			Interactable interactable = val.interactable;
			InteractableStorage val2 = (InteractableStorage)(object)((interactable is InteractableStorage) ? interactable : null);
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).transform == (Object)null))
			{
				Vector3 val3 = ((Component)val2).transform.position - P_2;
				float sqrMagnitude = val3.sqrMagnitude;
				if (!(sqrMagnitude > P_3))
				{
					P_4.Add((Mathf.Sqrt(sqrMagnitude), P_1, val, val2));
				}
			}
		}
	}

	private static string M2010(Transform P_0)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return "Transform=null";
		}
		Transform val = P_0;
		while ((Object)(object)val != (Object)null)
		{
			StructureDrop val2 = StructureManager.FindStructureByRootTransform(val);
			if (val2 != null)
			{
				string arg = ((val2.asset != null) ? ((ItemAsset)val2.asset).itemName : "Structure");
				ushort num = (ushort)((val2.asset != null) ? ((Asset)val2.asset).id : 0);
				return $"Structure({arg} ID={num} Net=0x{val2.GetNetId().id:X8})";
			}
			BarricadeDrop val3 = BarricadeManager.FindBarricadeByRootTransform(val);
			if (val3 != null)
			{
				string arg2 = ((val3.asset != null) ? ((ItemAsset)val3.asset).itemName : "Barricade");
				ushort num2 = (ushort)((val3.asset != null) ? ((Asset)val3.asset).id : 0);
				return $"Barricade({arg2} ID={num2} Net=0x{val3.GetNetId().id:X8})";
			}
			val = val.parent;
		}
		string text = (((Object)(object)P_0.root != (Object)null) ? ((Object)P_0.root).name : ((Object)P_0).name);
		return "World/Object(Root=" + text + ")";
	}

	private static void M2011(StringBuilder P_0)
	{
		P_0.AppendLine("[4] REPLICATED SERVER CONFIG (Provider.modeConfigData)");
		ModeConfigData modeConfigData = Provider.modeConfigData;
		if (modeConfigData == null)
		{
			P_0.AppendLine("(null)");
			P_0.AppendLine();
			return;
		}
		FieldInfo[] fields = ((object)modeConfigData).GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
		for (int i = 0; i < fields.Length; i++)
		{
			object value = fields[i].GetValue(modeConfigData);
			if (value != null)
			{
				P_0.AppendLine("  [" + fields[i].Name + "]");
				FieldInfo[] fields2 = value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
				for (int j = 0; j < fields2.Length; j++)
				{
					object value2 = fields2[j].GetValue(value);
					P_0.AppendLine($"    {fields2[j].Name} = {value2}");
				}
			}
		}
		P_0.AppendLine();
	}

	private static void M2012(StringBuilder P_0)
	{
		P_0.AppendLine("[5] WORKSHOP MODS, MODULES & LOADED ASSEMBLIES");
		List<ulong> serverWorkshopFileIDs = Provider.getServerWorkshopFileIDs();
		P_0.AppendLine($"Server Workshop IDs ({serverWorkshopFileIDs?.Count ?? 0}):");
		if (serverWorkshopFileIDs != null && serverWorkshopFileIDs.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder("  ");
			for (int i = 0; i < serverWorkshopFileIDs.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(serverWorkshopFileIDs[i]);
			}
			P_0.AppendLine(stringBuilder.ToString());
		}
		List<SDG.Framework.Modules.Module> modules = ModuleHook.modules;
		P_0.AppendLine($"Client Modules ({modules?.Count ?? 0}):");
		if (modules != null)
		{
			for (int j = 0; j < modules.Count; j++)
			{
				SDG.Framework.Modules.Module val = modules[j];
				if (((val != null) ? val.config : null) != null)
				{
					P_0.AppendLine($"  - {val.config.Name} v{val.config.Version} (Enabled={val.isEnabled})");
				}
			}
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		P_0.AppendLine($"Non-System Loaded Assemblies (Total={assemblies.Length}):");
		for (int k = 0; k < assemblies.Length; k++)
		{
			string text = assemblies[k].GetName().Name ?? "";
			if (!text.StartsWith("System", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("Unity", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("Mono.", StringComparison.OrdinalIgnoreCase) && !(text == "mscorlib") && !(text == "netstandard"))
			{
				P_0.AppendLine($"  - {text} ({assemblies[k].GetName().Version})");
			}
		}
		P_0.AppendLine();
	}

	private void M2013(StringBuilder P_0)
	{
		F1548.Clear();
		Assets.find<ItemStorageAsset>(F1548);
		F1548.Sort((ItemStorageAsset val3, ItemStorageAsset val4) => ((Asset)val3).id.CompareTo(((Asset)val4).id));
		int num = 0;
		for (int num2 = 0; num2 < F1548.Count; num2++)
		{
			ItemStorageAsset val = F1548[num2];
			if (val != null && !M2014(((Asset)val).GetOriginName()))
			{
				num++;
			}
		}
		P_0.AppendLine($"[6] STORAGE ASSETS ({F1548.Count} total, {num} non-core/workshop)");
		int num3 = 0;
		for (int num4 = 0; num4 < F1548.Count; num4++)
		{
			ItemStorageAsset val2 = F1548[num4];
			if (val2 == null)
			{
				continue;
			}
			string originName = ((Asset)val2).GetOriginName();
			bool flag = !M2014(originName);
			if (num <= 0 || flag || num3 < 25)
			{
				P_0.AppendLine($"  ID={((Asset)val2).id,-5} | {((ItemAsset)val2).itemName ?? ((Asset)val2).name} | {val2.storage_x}x{val2.storage_y} | Locked={((ItemBarricadeAsset)val2).isLocked} | CanOpen={val2.CanPlayersOpen} | Display={val2.isDisplay} | Origin={originName}");
				num3++;
				if (num3 >= 140)
				{
					P_0.AppendLine("  ... (truncated at 140 entries)");
					break;
				}
			}
		}
		P_0.AppendLine();
	}

	private static bool M2014(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (P_0.IndexOf("Vanilla", StringComparison.OrdinalIgnoreCase) < 0 && P_0.IndexOf("Core", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return P_0.IndexOf("Built-in", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static void M2015(StringBuilder P_0)
	{
		P_0.AppendLine("[7] NET REFLECTION SUMMARY");
		try
		{
			FieldInfo field = typeof(NetReflection).GetField("clientMethods", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo field2 = typeof(NetReflection).GetField("serverMethods", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			ICollection collection = field?.GetValue(null) as ICollection;
			ICollection collection2 = field2?.GetValue(null) as ICollection;
			P_0.AppendLine($"Registered Client RPCs: {collection?.Count ?? (-1)} | Server RPCs: {collection2?.Count ?? (-1)}");
		}
		catch (Exception ex)
		{
			P_0.AppendLine("NetReflection unavailable: " + ex.Message);
		}
	}

	private void M2016(string P_0)
	{
		F1549.Clear();
		if (string.IsNullOrEmpty(P_0))
		{
			return;
		}
		using StringReader stringReader = new StringReader(P_0);
		string text;
		while ((text = stringReader.ReadLine()) != null && F1549.Count < 350)
		{
			if (text.Length > 0)
			{
				F1549.Add((text.Length > 105) ? (text.Substring(0, 105) + "...") : text);
			}
		}
	}

	private static string M2017(Vector3 P_0)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return $"({P_0.x:0.00}, {P_0.y:0.00}, {P_0.z:0.00})";
	}
}
