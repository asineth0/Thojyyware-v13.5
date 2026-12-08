using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using SDG.NetPak;
using SDG.NetTransport;
using SDG.Unturned;
using Steamworks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public sealed class AntiSpySystem
{
	public struct T0067
	{
		public string Name;

		public ulong SteamId;

		public int Channel;

		public int DistanceMeters;

		public EPlayerAdminUsageFlags Flags;
	}

	public struct T0068
	{
		public string Timestamp;

		public string Summary;

		public int Kind;
	}

	private sealed class T0069
	{
		public byte[] F0549;

		public byte[] F0550;

		public byte[] F0551;

		public GraphicsFormat F0552;

		public bool F0553;

		public bool F0554;

		public string F0555;

		public string F0556;

		public volatile bool F0557;

		public volatile bool F0558;
	}

	[CompilerGenerated]
	private sealed class T0070
	{
		public byte[] F0559;

		internal void M0630(byte[] P_0)
		{
			F0559 = P_0;
		}
	}

	[CompilerGenerated]
	private sealed class T0071
	{
		public byte[] F0560;

		internal void M0631(byte[] P_0)
		{
			F0560 = P_0;
		}
	}

	[CompilerGenerated]
	private sealed class T0072
	{
		public byte[] F0561;

		internal void M0632(byte[] P_0)
		{
			F0561 = P_0;
		}
	}

	[CompilerGenerated]
	private sealed class T0073
	{
		public string F0562;

		public byte[] F0563;

		public string F0564;

		internal void M0633(object P_0)
		{
			WriteFileSafe(F0562, F0563);
			WriteFileSafe(F0564, F0563);
		}
	}

	public static readonly string[] SpyModes = new string[4] { "Clean Frame", "Cached", "Solid/Custom", "Drop" };

	private static readonly int[] F0485 = new int[6] { 33, 27, 21, 15, 10, 6 };

	private const int F0486 = 39900;

	private const int F0487 = 640;

	private const int F0488 = 480;

	private const float F0489 = 2.2f;

	private const float F0490 = 2.4f;

	private const float F0491 = 0.35f;

	private const float F0492 = 1.6f;

	private static readonly MethodInfo netReflectionGetMethod = typeof(NetReflection).GetMethod("GetClientMethodInfo", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo readMethodField = typeof(ClientMethodInfo).GetField("readMethod", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo sendScreenshotRelayField = typeof(Player).GetField("SendScreenshotRelay", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly MethodInfo handleScreenshotMethod = typeof(Player).GetMethod("HandleScreenshotData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly FieldInfo isAdminField = typeof(SteamPlayer).GetField("_isAdmin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly ClientMethodReceive F0498 = OnReceiveTakeScreenshot;

	private static readonly ClientMethodReceive F0499 = OnReceiveBrowserRequest;

	private static AntiSpySystem instance;

	private static ClientMethodInfo F0501;

	private static ClientMethodReceive F0502;

	private static ClientMethodInfo F0503;

	private static ClientMethodReceive F0504;

	private readonly CheatConfig config;

	private readonly MonoBehaviour F0506;

	private readonly List<T0067> F0507 = new List<T0067>(8);

	private readonly List<T0068> eventLog = new List<T0068>(16);

	private readonly HashSet<ulong> F0509 = new HashSet<ulong>();

	private readonly Dictionary<ulong, float> F0510 = new Dictionary<ulong, float>();

	private byte[] F0511;

	private byte[] F0512;

	private string F0513 = "";

	private long F0514 = -1L;

	private string F0515 = "";

	private Texture2D F0516;

	private RenderTexture F0517;

	private RenderTexture F0518;

	private Texture2D F0519;

	private byte[] F0520;

	private byte[] F0521;

	private byte[] F0522;

	private AudioSource F0523;

	private AudioClip F0524;

	private bool F0525;

	private bool F0526;

	private bool F0527;

	private int F0528;

	private bool F0529;

	private float F0530;

	private float F0531;

	private float F0532 = -100f;

	private float F0533 = -100f;

	private float F0534 = -100f;

	private int F0535;

	private string F0536;

	private int F0537 = 1;

	private bool F0538;

	private float F0539 = -1f;

	public Action<bool> F0540;

	public Action<string, string, int> F0541;

	public Action F0542;

	[CompilerGenerated]
	private int F0543;

	[CompilerGenerated]
	private int F0544;

	[CompilerGenerated]
	private float F0545 = -100f;

	[CompilerGenerated]
	private string F0546 = "None";

	[CompilerGenerated]
	private float F0547;

	[CompilerGenerated]
	private string F0548 = "Ready";

	public bool HookInstalled
	{
		get
		{
			if (F0525 && F0501 != null)
			{
				return F0502 != null;
			}
			return false;
		}
	}

	public bool IsCapturing => F0527;

	public int TotalSpiesBlocked
	{
		[CompilerGenerated]
		get
		{
			return F0543;
		}
		[CompilerGenerated]
		private set
		{
			F0543 = value;
		}
	}

	public int TotalBrowsersBlocked
	{
		[CompilerGenerated]
		get
		{
			return F0544;
		}
		[CompilerGenerated]
		private set
		{
			F0544 = value;
		}
	}

	public float LastSpyRealTime
	{
		[CompilerGenerated]
		get
		{
			return F0545;
		}
		[CompilerGenerated]
		private set
		{
			F0545 = value;
		}
	}

	public string LastSpyTimeLabel
	{
		[CompilerGenerated]
		get
		{
			return F0546;
		}
		[CompilerGenerated]
		private set
		{
			F0546 = value;
		}
	}

	public float LastSentKb
	{
		[CompilerGenerated]
		get
		{
			return F0547;
		}
		[CompilerGenerated]
		private set
		{
			F0547 = value;
		}
	}

	public string LastModeUsed
	{
		[CompilerGenerated]
		get
		{
			return F0548;
		}
		[CompilerGenerated]
		private set
		{
			F0548 = value;
		}
	}

	public bool HasCachedFrame
	{
		get
		{
			if (F0511 != null && F0511.Length != 0)
			{
				return F0511.Length < 40000;
			}
			return false;
		}
	}

	public float CachedFrameKb
	{
		get
		{
			if (F0511 == null)
			{
				return 0f;
			}
			return (float)F0511.Length / 1024f;
		}
	}

	public Texture2D PreviewTexture => F0516;

	public IReadOnlyList<T0067> OnlineAdmins => F0507;

	public IReadOnlyList<T0068> EventLog => eventLog;

	public static string CacheFilePath => Path.Combine(Application.persistentDataPath, "thojyy_antispy_cache.jpg");

	public static string LastSentFilePath => Path.Combine(Application.persistentDataPath, "thojyy_antispy_last.jpg");

	public bool HasCustomFileOnDisk => !string.IsNullOrEmpty(FindCustomImagePath());

	public AntiSpySystem(CheatConfig P_0, MonoBehaviour P_1)
	{
		config = P_0;
		F0506 = P_1;
		LoadCachedFiles();
	}

	public void Initialize()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		instance = this;
		InstallHooks();
		if (!F0526)
		{
			try
			{
				Player.OnAnyPlayerAdminUsageChanged += OnAdminUsageChanged;
				F0526 = true;
			}
			catch
			{
			}
		}
	}

	public void Shutdown()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		F0534 = -100f;
		F0536 = null;
		F0539 = -1f;
		SetConcealActive(false);
		F0527 = false;
		F0528 = 0;
		try
		{
			if (readMethodField != null)
			{
				if (F0501 != null && F0502 != null)
				{
					object value = readMethodField.GetValue(F0501);
					if ((Delegate)((value is ClientMethodReceive) ? value : null) == (Delegate)(object)F0498)
					{
						readMethodField.SetValue(F0501, F0502);
					}
				}
				if (F0503 != null && F0504 != null)
				{
					object value2 = readMethodField.GetValue(F0503);
					if ((Delegate)((value2 is ClientMethodReceive) ? value2 : null) == (Delegate)(object)F0499)
					{
						readMethodField.SetValue(F0503, F0504);
					}
				}
			}
		}
		catch
		{
		}
		if (F0526)
		{
			try
			{
				Player.OnAnyPlayerAdminUsageChanged -= OnAdminUsageChanged;
			}
			catch
			{
			}
			F0526 = false;
		}
		if (instance == this)
		{
			instance = null;
		}
		F0525 = false;
		DisposeTextures();
	}

	private void InstallHooks()
	{
		if (netReflectionGetMethod == null || readMethodField == null)
		{
			F0525 = false;
			return;
		}
		try
		{
			if (F0501 == null)
			{
				object obj = netReflectionGetMethod.Invoke(null, new object[2]
				{
					typeof(Player),
					"ReceiveTakeScreenshot"
				});
				F0501 = (ClientMethodInfo)((obj is ClientMethodInfo) ? obj : null);
			}
			if (F0501 != null)
			{
				object value = readMethodField.GetValue(F0501);
				ClientMethodReceive val = (ClientMethodReceive)((value is ClientMethodReceive) ? value : null);
				if (val != null && (Delegate)(object)val != (Delegate)(object)F0498)
				{
					F0502 = val;
					readMethodField.SetValue(F0501, F0498);
				}
			}
			if (F0503 == null)
			{
				object obj2 = netReflectionGetMethod.Invoke(null, new object[2]
				{
					typeof(Player),
					"ReceiveBrowserRequest"
				});
				F0503 = (ClientMethodInfo)((obj2 is ClientMethodInfo) ? obj2 : null);
			}
			if (F0503 != null)
			{
				object value2 = readMethodField.GetValue(F0503);
				ClientMethodReceive val2 = (ClientMethodReceive)((value2 is ClientMethodReceive) ? value2 : null);
				if (val2 != null && (Delegate)(object)val2 != (Delegate)(object)F0499)
				{
					F0504 = val2;
					readMethodField.SetValue(F0503, F0499);
				}
			}
			F0525 = F0501 != null && F0502 != null;
		}
		catch
		{
			F0525 = false;
		}
	}

	public void Tick()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup >= F0530)
		{
			F0530 = realtimeSinceStartup + 0.25f;
			InstallHooks();
		}
		if (F0529 && !F0527 && F0528 == 0 && realtimeSinceStartup >= F0534)
		{
			SetConcealActive(false);
		}
		if (!F0529 && F0522 != null)
		{
			byte[] f = F0522;
			F0522 = null;
			UpdatePreviewTexture(f);
		}
		if (!F0529 && F0536 != null && realtimeSinceStartup >= F0539)
		{
			string f2 = F0536;
			int f3 = F0537;
			bool f4 = F0538;
			F0536 = null;
			F0539 = -1f;
			if (config.AntiSpyNotify)
			{
				F0541?.Invoke(f2, "Anti-Spy", f3);
			}
			if (f4 && config.AntiSpySoundAlert)
			{
				PlayAlertSound(true);
			}
		}
		if (!WorldState.InWorld)
		{
			if (F0507.Count > 0)
			{
				F0507.Clear();
			}
			if (F0509.Count > 0)
			{
				F0509.Clear();
			}
			if (F0510.Count > 0)
			{
				F0510.Clear();
			}
			return;
		}
		if (config.AntiSpyEnabled && config.AntiSpyAdminWatcher && realtimeSinceStartup >= F0531)
		{
			F0531 = realtimeSinceStartup + 0.45f;
			try
			{
				PollAdmins(realtimeSinceStartup);
				return;
			}
			catch
			{
				return;
			}
		}
		if (!config.AntiSpyAdminWatcher && F0507.Count > 0)
		{
			F0507.Clear();
		}
	}

	private static void OnReceiveTakeScreenshot(in ClientInvocationContext P_0)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		AntiSpySystem antiSpySystem = instance;
		ClientMethodReceive f = F0502;
		if (antiSpySystem == null || antiSpySystem.config == null || !antiSpySystem.config.AntiSpyEnabled)
		{
			if (f != null)
			{
				f.Invoke(in P_0);
			}
			return;
		}
		try
		{
			NetId val = default;
			if (!NetIdPakEx.ReadNetId(P_0.reader, out val))
			{
				return;
			}
			object obj = NetIdRegistry.Get(val);
			Player val2 = (Player)((obj is Player) ? obj : null);
			if (!((Object)(object)val2 == (Object)null))
			{
				Player localPlayer = Player.LocalPlayer;
				if ((Object)(object)localPlayer != (Object)null && (Object)(object)val2 != (Object)(object)localPlayer)
				{
					val2.ReceiveTakeScreenshot();
				}
				else
				{
					antiSpySystem.OnScreenshotRequested(val2);
				}
			}
		}
		catch
		{
		}
	}

	private static void OnReceiveBrowserRequest(in ClientInvocationContext P_0)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		AntiSpySystem antiSpySystem = instance;
		ClientMethodReceive f = F0504;
		if (antiSpySystem == null || antiSpySystem.config == null || !antiSpySystem.config.AntiSpyEnabled || !antiSpySystem.config.AntiSpyBlockBrowserRequests)
		{
			if (f != null)
			{
				f.Invoke(in P_0);
			}
			return;
		}
		try
		{
			NetPakReader reader = P_0.reader;
			NetId val = default;
			if (NetIdPakEx.ReadNetId(reader, out val))
			{
				object obj = NetIdRegistry.Get(val);
				if (!((Object)((obj is Player) ? obj : null) == (Object)null))
				{
					string text = default;
					SystemNetPakReaderEx.ReadString(reader, out text, 11);
					string text2 = default;
					SystemNetPakReaderEx.ReadString(reader, out text2, 11);
					antiSpySystem.OnBrowserRequestBlocked(text, text2);
				}
			}
		}
		catch
		{
		}
	}

	private void OnBrowserRequestBlocked(string P_0, string P_1)
	{
		TotalBrowsersBlocked++;
		string text = (string.IsNullOrEmpty(P_1) ? "(empty)" : P_1.Trim());
		if (text.Length > 48)
		{
			text = text.Substring(0, 48) + "...";
		}
		AddEvent("Blocked URL prompt: " + text, 2);
		if (config.AntiSpyNotify)
		{
			F0541?.Invoke("Blocked URL prompt: " + text, "Anti-Spy", 2);
		}
		if (config.AntiSpySoundAlert)
		{
			PlayAlertSound(false);
		}
	}

	private void OnScreenshotRequested(Player P_0)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = realtimeSinceStartup - F0532 <= 2.2f || F0527;
		F0535 = ((!flag) ? 1 : (F0535 + 1));
		F0532 = realtimeSinceStartup;
		F0536 = null;
		F0539 = -1f;
		TotalSpiesBlocked++;
		LastSpyRealTime = realtimeSinceStartup;
		LastSpyTimeLabel = DateTime.Now.ToString("HH:mm:ss");
		int num = Mathf.Clamp(config.AntiSpyMode, 0, 3);
		switch (num)
		{
		case 3:
			LastModeUsed = "Dropped";
			LastSentKb = 0f;
			AddEvent("/spy intercepted -> Dropped (no reply sent)", 2);
			ShowNotification("Admin /spy BLOCKED (no reply sent)", 2, true, !flag);
			return;
		case 2:
		{
			byte[] array = LoadCustomImage();
			if (array != null && array.Length != 0 && array.Length < 40000)
			{
				SendScreenshotPayload(P_0, array);
				if (!flag)
				{
					UpdatePreviewTexture(array);
				}
				else
				{
					F0522 = array;
				}
				LastModeUsed = (HasCustomFileOnDisk ? "CustomImg" : "Solid");
				LastSentKb = (float)array.Length / 1024f;
				AddEvent($"/spy -> Sent {LastModeUsed} ({LastSentKb:0.0} KB)", 1);
				ShowNotification($"Bypassed /spy ({LastModeUsed} {LastSentKb:0.0} KB)", 1, true, false);
				return;
			}
			num = 0;
			break;
		}
		}
		if (num == 1 && HasCachedFrame)
		{
			SendScreenshotPayload(P_0, F0511);
			if (!flag)
			{
				UpdatePreviewTexture(F0511);
			}
			else
			{
				F0522 = F0511;
			}
			LastModeUsed = "Cached";
			LastSentKb = (float)F0511.Length / 1024f;
			AddEvent($"/spy -> Sent Cached Clean Frame ({LastSentKb:0.0} KB)", 1);
			ShowNotification($"Bypassed /spy (Cached {LastSentKb:0.0} KB)", 1, true, false);
			return;
		}
		if ((Object)(object)F0506 == (Object)null)
		{
			byte[] array2 = F0511 ?? LoadCustomImage();
			if (array2 != null)
			{
				SendScreenshotPayload(P_0, array2);
			}
			return;
		}
		bool f = F0529;
		if (flag)
		{
			F0534 = Mathf.Max(F0534, realtimeSinceStartup + 2.4f);
		}
		SetConcealActive(true);
		if (flag && HasCachedFrame && !F0527 && realtimeSinceStartup - F0533 <= 0.35f)
		{
			Player val = Player.LocalPlayer ?? P_0;
			if (SendScreenshotPayload(val, F0511))
			{
				LastModeUsed = "Clean (Burst)";
				LastSentKb = (float)F0511.Length / 1024f;
				AddEvent($"/spy spam x{F0535} -> Instant Clean ({LastSentKb:0.0} KB)", 1);
				ShowNotification($"Blocked /spy spam x{F0535} ({LastSentKb:0.0} KB)", 1, true, false);
				return;
			}
		}
		if (F0528 < 16)
		{
			F0528++;
		}
		if (!F0527)
		{
			F0506.StartCoroutine(SendCleanFrame(P_0, !f, true));
		}
	}

	private void ShowNotification(string P_0, int P_1, bool P_2, bool P_3)
	{
		if (P_3 && !F0529)
		{
			if (config.AntiSpyNotify)
			{
				F0541?.Invoke(P_0, "Anti-Spy", P_1);
			}
			if (P_2 && config.AntiSpySoundAlert)
			{
				PlayAlertSound(true);
			}
		}
		else
		{
			F0536 = P_0;
			F0537 = P_1;
			F0538 = P_2;
			F0539 = Time.realtimeSinceStartup + 1.6f;
		}
	}

	private IEnumerator CaptureCleanFrame(bool P_0, Action<byte[]> P_1)
	{
		F0527 = true;
		byte[] array = null;
		try
		{
			SetConcealActive(true);
			yield return null;
			yield return (object)new WaitForEndOfFrame();
			if (P_0)
			{
				yield return (object)new WaitForEndOfFrame();
			}
			GetScreenshotGraphicsFormat(out var val);
			bool flag = false;
			if ((Object)(object)F0517 != (Object)null && (Object)(object)F0518 != (Object)null)
			{
				try
				{
					ScreenCapture.CaptureScreenshotIntoRenderTexture(F0517);
					Graphics.Blit((Texture)(object)F0517, F0518);
					flag = true;
				}
				catch
				{
					flag = false;
				}
			}
			if (flag && SystemInfo.supportsAsyncGPUReadback)
			{
				AsyncGPUReadbackRequest val2 = AsyncGPUReadback.Request((Texture)(object)F0518, 0, val, (Action<AsyncGPUReadbackRequest>)null);
				while (!val2.done)
				{
					yield return null;
				}
				if (!val2.hasError)
				{
					NativeArray<byte> data = val2.GetData<byte>(0);
					int num = 1228800;
					if (data.IsCreated && data.Length == num)
					{
						if (F0520 == null || F0520.Length != num)
						{
							F0520 = new byte[num];
						}
						if (F0521 == null || F0521.Length != num)
						{
							F0521 = new byte[num];
						}
						NativeArray<byte>.Copy(data, F0520, num);
						T0069 t = new T0069
						{
							F0549 = F0520,
							F0550 = F0521,
							F0552 = val,
							F0553 = SystemInfo.graphicsUVStartsAtTop,
							F0554 = true,
							F0555 = CacheFilePath,
							F0556 = LastSentFilePath
						};
						ThreadPool.QueueUserWorkItem(EncodeOnThreadPool, t);
						while (!t.F0558)
						{
							yield return null;
						}
						if (t.F0557)
						{
							byte[] array2 = (t.F0553 ? t.F0550 : t.F0549);
							array = M0613(array2, val);
							if (array != null && array.Length != 0 && array.Length < 40000)
							{
								SaveCacheBytes(array);
							}
						}
						else
						{
							array = t.F0551;
						}
					}
				}
			}
			if (((array == null) & flag) && (Object)(object)F0518 != (Object)null)
			{
				array = ReadRenderTexture(F0518);
				if (array != null && array.Length != 0 && array.Length < 40000)
				{
					SaveCacheBytes(array);
				}
			}
			if (array == null)
			{
				array = CaptureScreenFallback();
				if (array != null && array.Length != 0 && array.Length < 40000)
				{
					SaveCacheBytes(array);
				}
			}
		}
		finally
		{
			AntiSpySystem antiSpySystem = this;
			antiSpySystem.F0527 = false;
			if (Time.realtimeSinceStartup >= antiSpySystem.F0534)
			{
				antiSpySystem.SetConcealActive(false);
			}
		}
		P_1?.Invoke(array);
	}

	private IEnumerator SendCleanFrame(Player P_0, bool P_1, bool P_2)
	{
		byte[] F0559 = null;
		yield return CaptureCleanFrame(P_1, (byte[] array) =>
		{
			F0559 = array;
		});
		if (F0559 == null || F0559.Length == 0 || F0559.Length >= 40000)
		{
			F0559 = F0511 ?? LoadCustomImage();
		}
		if (F0559 != null && F0559.Length != 0 && F0559.Length < 40000)
		{
			F0511 = F0559;
			F0533 = Time.realtimeSinceStartup;
			F0522 = F0559;
			LastModeUsed = ((F0535 >= 2) ? "Clean (Burst)" : "Clean Frame");
			LastSentKb = (float)F0559.Length / 1024f;
			int num = Mathf.Max(1, F0528);
			F0528 = 0;
			Player val = Player.LocalPlayer ?? P_0;
			int num2 = 0;
			for (int num3 = 0; num3 < num; num3++)
			{
				if (SendScreenshotPayload(val, F0559))
				{
					num2++;
				}
			}
			AddEvent(string.Format("/spy -> Clean Frame ({0:0.0} KB{1})", LastSentKb, (num2 > 1) ? $" x{num2}" : ""), 1);
			if (P_2)
			{
				ShowNotification($"Bypassed /spy -> Clean Frame ({LastSentKb:0.0} KB)", 1, true, false);
			}
		}
		else
		{
			F0528 = 0;
			AddEvent("/spy -> Capture failed (no reply)", 2);
		}
	}

	public void QueueCacheCapture()
	{
		if (!F0527 && !((Object)(object)F0506 == (Object)null))
		{
			F0506.StartCoroutine(CaptureCacheCoroutine());
		}
	}

	private IEnumerator CaptureCacheCoroutine()
	{
		bool f = F0529;
		byte[] F0560 = null;
		yield return CaptureCleanFrame(!f, (byte[] P_0) =>
		{
			F0560 = P_0;
		});
		if (F0560 != null && F0560.Length != 0 && F0560.Length < 40000)
		{
			F0511 = F0560;
			F0533 = Time.realtimeSinceStartup;
			UpdatePreviewTexture(F0560);
			float num = (float)F0560.Length / 1024f;
			AddEvent($"Saved clean cache frame ({num:0.0} KB)", 0);
			F0541?.Invoke($"Clean cache saved ({num:0.0} KB)", "Anti-Spy", 1);
		}
		else
		{
			F0541?.Invoke("Cache capture failed", "Anti-Spy", 2);
		}
	}

	public void TestScreenshot()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (WorldState.InSingleplayerWorld && Provider.isServer && (Object)(object)Player.LocalPlayer != (Object)null && HookInstalled)
		{
			Player.LocalPlayer.sendScreenshot(CSteamID.Nil, (PlayerSpyReady)null);
		}
		else if (!F0527 && !((Object)(object)F0506 == (Object)null))
		{
			F0506.StartCoroutine(SendCachedCleanFrame());
		}
	}

	private IEnumerator SendCachedCleanFrame()
	{
		TotalSpiesBlocked++;
		LastSpyRealTime = Time.realtimeSinceStartup;
		LastSpyTimeLabel = DateTime.Now.ToString("HH:mm:ss");
		int num = Mathf.Clamp(config.AntiSpyMode, 0, 3);
		switch (num)
		{
		case 3:
			LastModeUsed = "Test Drop";
			LastSentKb = 0f;
			AddEvent("[TEST] /spy -> Dropped", 2);
			F0541?.Invoke("Test /spy: Dropped (no reply)", "Anti-Spy", 2);
			if (config.AntiSpySoundAlert)
			{
				PlayAlertSound(true);
			}
			yield break;
		case 2:
		{
			byte[] array = LoadCustomImage();
			if (array != null)
			{
				SaveCacheBytes(array);
				UpdatePreviewTexture(array);
				LastModeUsed = (HasCustomFileOnDisk ? "Test Custom" : "Test Solid");
				LastSentKb = (float)array.Length / 1024f;
				AddEvent($"[TEST] /spy -> {LastModeUsed} ({LastSentKb:0.0} KB)", 1);
				NotifyUser($"Test /spy OK ({LastModeUsed} {LastSentKb:0.0} KB)");
				yield break;
			}
			break;
		}
		}
		if (num == 1 && HasCachedFrame)
		{
			SaveCacheBytes(F0511);
			UpdatePreviewTexture(F0511);
			LastModeUsed = "Test Cached";
			LastSentKb = (float)F0511.Length / 1024f;
			AddEvent($"[TEST] /spy -> Cached ({LastSentKb:0.0} KB)", 1);
			NotifyUser($"Test /spy OK (Cached {LastSentKb:0.0} KB)");
			yield break;
		}
		bool f = F0529;
		byte[] F0561 = null;
		yield return CaptureCleanFrame(!f, (byte[] P_0) =>
		{
			F0561 = P_0;
		});
		if (F0561 != null && F0561.Length != 0 && F0561.Length < 40000)
		{
			F0511 = F0561;
			F0533 = Time.realtimeSinceStartup;
			UpdatePreviewTexture(F0561);
			LastModeUsed = "Test Clean";
			LastSentKb = (float)F0561.Length / 1024f;
			AddEvent($"[TEST] /spy -> Clean Frame ({LastSentKb:0.0} KB, local only)", 1);
			NotifyUser($"Test /spy Clean Frame ({LastSentKb:0.0} KB)");
		}
		else
		{
			AddEvent("[TEST] Capture failed", 2);
		}
	}

	private void PollAdmins(float P_0)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		F0507.Clear();
		List<SteamPlayer> clients = Provider.clients;
		if (clients == null)
		{
			return;
		}
		Player localPlayer = Player.LocalPlayer;
		Vector3 val = (((Object)(object)localPlayer != (Object)null) ? ((Component)localPlayer).transform.position : Vector3.zero);
		ulong steamID = Provider.client.m_SteamID;
		for (int i = 0; i < clients.Count; i++)
		{
			SteamPlayer val2 = clients[i];
			if (val2 == null || val2.playerID == null)
			{
				continue;
			}
			ulong steamID2 = val2.playerID.steamID.m_SteamID;
			if (steamID2 == steamID || !IsAdminPlayer(val2))
			{
				continue;
			}
			int num = -1;
			if ((Object)(object)localPlayer != (Object)null && (Object)(object)val2.player != (Object)null && (Object)(object)((Component)val2.player).transform != (Object)null)
			{
				num = Mathf.RoundToInt(Vector3.Distance(val, ((Component)val2.player).transform.position));
			}
			string text;
			if (string.IsNullOrEmpty(val2.playerID.characterName))
			{
				text = ((!string.IsNullOrEmpty(val2.playerID.playerName)) ? val2.playerID.playerName : steamID2.ToString());
			}
			else
			{
				text = val2.playerID.characterName;
			}
			EPlayerAdminUsageFlags flags = (EPlayerAdminUsageFlags)(((Object)(object)val2.player != (Object)null) ? ((int)val2.player.AdminUsageFlags) : 0);
			F0507.Add(new T0067
			{
				Name = text,
				SteamId = steamID2,
				Channel = val2.channel,
				DistanceMeters = num,
				Flags = flags
			});
			if (F0509.Add(steamID2))
			{
				AddEvent("Admin online: " + text + ((num >= 0) ? $" ({num}m)" : ""), 2);
				if (config.AntiSpyNotify)
				{
					F0541?.Invoke("Admin detected: " + text, "Admin Watcher", 2);
				}
				if (config.AntiSpySoundAlert)
				{
					PlayAlertSound(true);
				}
			}
			float antiSpyAdminProximity = config.AntiSpyAdminProximity;
			if (antiSpyAdminProximity > 5f && num >= 0 && (float)num <= antiSpyAdminProximity && (!F0510.TryGetValue(steamID2, out var value) || P_0 >= value))
			{
				F0510[steamID2] = P_0 + 14f;
				AddEvent($"Admin nearby: {text} ({num}m)", 2);
				if (config.AntiSpyNotify)
				{
					F0541?.Invoke($"Admin nearby: {text} ({num}m)", "Admin Watcher", 2);
				}
				if (config.AntiSpySoundAlert)
				{
					PlayAlertSound(true);
				}
				if (config.AntiSpyAutoPanicOnAdmin && !config.PanicActive)
				{
					F0542?.Invoke();
				}
			}
		}
	}

	private void OnAdminUsageChanged(Player P_0, EPlayerAdminUsageFlags P_1, EPlayerAdminUsageFlags P_2)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || (Object)(object)P_0 == (Object)(object)Player.LocalPlayer || config == null || !config.AntiSpyEnabled || !config.AntiSpyAdminWatcher)
		{
			return;
		}
		SteamChannel channel = P_0.channel;
		object obj;
		if (channel == null)
		{
			obj = null;
		}
		else
		{
			SteamPlayer owner = channel.owner;
			if (owner == null)
			{
				obj = null;
			}
			else
			{
				SteamPlayerID playerID = owner.playerID;
				obj = ((playerID != null) ? playerID.characterName : null);
			}
		}
		if (obj == null)
		{
			obj = "Admin";
		}
		string text = (string)obj;
		EPlayerAdminUsageFlags val = (EPlayerAdminUsageFlags)(P_2 & ~P_1);
		if ((int)val != 0)
		{
			string text2 = ((object)val/*cast due to constrained. prefix*/).ToString();
			AddEvent("Admin mode: " + text + " -> " + text2, 2);
			if (config.AntiSpyNotify)
			{
				F0541?.Invoke(text + ": " + text2, "Admin Flag", 2);
			}
			if (config.AntiSpySoundAlert)
			{
				PlayAlertSound(true);
			}
		}
	}

	private static bool IsAdminPlayer(SteamPlayer P_0)
	{
		if (P_0 == null)
		{
			return false;
		}
		try
		{
			if (isAdminField != null)
			{
				object value = isAdminField.GetValue(P_0);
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

	private void GetScreenshotGraphicsFormat(out GraphicsFormat P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		bool flag = (int)QualitySettings.activeColorSpace == 1;
		P_0 = (GraphicsFormat)(int)GraphicsFormatUtility.GetGraphicsFormat((TextureFormat)4, flag);
		if (!SystemInfo.IsFormatSupported(P_0, (FormatUsage)9))
		{
			P_0 = (GraphicsFormat)8;
		}
		RenderTextureReadWrite val = (RenderTextureReadWrite)(flag ? 2 : 0);
		int num = Mathf.Max(640, Screen.width);
		int num2 = Mathf.Max(480, Screen.height);
		if ((Object)(object)F0517 == (Object)null || ((Texture)F0517).width != num || ((Texture)F0517).height != num2)
		{
			if ((Object)(object)F0517 != (Object)null)
			{
				F0517.Release();
				Object.Destroy((Object)(object)F0517);
			}
			F0517 = new RenderTexture(num, num2, 0, (RenderTextureFormat)0, val)
			{
				name = "__thojyy_antispy_full",
				filterMode = (FilterMode)1,
				wrapMode = (TextureWrapMode)1,
				hideFlags = (HideFlags)61
			};
			F0517.Create();
		}
		if ((Object)(object)F0518 == (Object)null)
		{
			F0518 = new RenderTexture(640, 480, 0, (RenderTextureFormat)0, val)
			{
				name = "__thojyy_antispy_small",
				filterMode = (FilterMode)1,
				wrapMode = (TextureWrapMode)1,
				hideFlags = (HideFlags)61
			};
			F0518.Create();
		}
	}

	private static void EncodeOnThreadPool(object P_0)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!(P_0 is T0069 t))
		{
			return;
		}
		try
		{
			byte[] array = t.F0549;
			if (t.F0553)
			{
				for (int i = 0; i < 480; i++)
				{
					int srcOffset = (479 - i) * 2560;
					int dstOffset = i * 2560;
					Buffer.BlockCopy(t.F0549, srcOffset, t.F0550, dstOffset, 2560);
				}
				array = t.F0550;
			}
			byte[] array2 = null;
			for (int j = 0; j < F0485.Length; j++)
			{
				byte[] array3 = ImageConversion.EncodeArrayToJPG((Array)array, t.F0552, 640u, 480u, 0u, F0485[j]);
				if (array3 != null && array3.Length != 0)
				{
					array2 = array3;
					if (array3.Length < 39900)
					{
						break;
					}
				}
			}
			if (array2 != null && array2.Length < 40000)
			{
				t.F0551 = array2;
				if (t.F0554)
				{
					WriteFileSafe(t.F0555, array2);
					WriteFileSafe(t.F0556, array2);
				}
			}
		}
		catch
		{
			t.F0557 = true;
		}
		finally
		{
			t.F0558 = true;
		}
	}

	private static void SaveCacheBytes(byte[] P_0)
	{
		if (P_0 != null && P_0.Length != 0 && P_0.Length < 40000)
		{
			string F0562 = CacheFilePath;
			string F564 = LastSentFilePath;
			ThreadPool.QueueUserWorkItem(delegate
			{
				WriteFileSafe(F0562, P_0);
				WriteFileSafe(F564, P_0);
			});
		}
	}

	private byte[] M0613(byte[] P_0, GraphicsFormat P_1)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 == null)
		{
			return null;
		}
		try
		{
			for (int i = 0; i < F0485.Length; i++)
			{
				byte[] array = ImageConversion.EncodeArrayToJPG((Array)P_0, P_1, 640u, 480u, 0u, F0485[i]);
				if (array != null && array.Length != 0 && array.Length < 39900)
				{
					return array;
				}
			}
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)F0519 == (Object)null)
			{
				F0519 = new Texture2D(640, 480, (TextureFormat)4, false)
				{
					name = "__thojyy_antispy_sync",
					hideFlags = (HideFlags)61
				};
			}
			F0519.LoadRawTextureData(P_0);
			F0519.Apply(false, false);
			return EncodeTexture2D(F0519);
		}
		catch
		{
			return null;
		}
	}

	private byte[] ReadRenderTexture(RenderTexture P_0)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		RenderTexture active = RenderTexture.active;
		try
		{
			if ((Object)(object)F0519 == (Object)null)
			{
				F0519 = new Texture2D(640, 480, (TextureFormat)4, false)
				{
					name = "__thojyy_antispy_sync",
					hideFlags = (HideFlags)61
				};
			}
			RenderTexture.active = P_0;
			F0519.ReadPixels(new Rect(0f, 0f, 640f, 480f), 0, 0, false);
			F0519.Apply(false, false);
			return EncodeTexture2D(F0519);
		}
		catch
		{
			return null;
		}
		finally
		{
			RenderTexture.active = active;
		}
	}

	private byte[] CaptureScreenFallback()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = null;
		try
		{
			try
			{
				val = ScreenCapture.CaptureScreenshotAsTexture();
			}
			catch
			{
				val = null;
			}
			if ((Object)(object)val == (Object)null && Screen.width > 16 && Screen.height > 16)
			{
				val = new Texture2D(Screen.width, Screen.height, (TextureFormat)3, false);
				val.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0, false);
				val.Apply(false, false);
			}
			if ((Object)(object)val == (Object)null || (Object)(object)F0518 == (Object)null)
			{
				return null;
			}
			Graphics.Blit((Texture)(object)val, F0518);
			return ReadRenderTexture(F0518);
		}
		catch
		{
			return null;
		}
		finally
		{
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)val);
			}
		}
	}

	private byte[] LoadCustomImage()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		string text = FindCustomImagePath();
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				long ticks = File.GetLastWriteTimeUtc(text).Ticks;
				if (F0512 != null && string.Equals(F0515, text, StringComparison.OrdinalIgnoreCase) && F0514 == ticks)
				{
					return F0512;
				}
				byte[] array = File.ReadAllBytes(text);
				if (array != null && array.Length != 0)
				{
					Texture2D val = new Texture2D(2, 2, (TextureFormat)3, false);
					RenderTexture val2 = null;
					Texture2D val3 = null;
					RenderTexture active = RenderTexture.active;
					try
					{
						if (ImageConversion.LoadImage(val, array, false))
						{
							val2 = RenderTexture.GetTemporary(640, 480, 0, (RenderTextureFormat)0);
							Graphics.Blit((Texture)(object)val, val2);
							RenderTexture.active = val2;
							val3 = new Texture2D(640, 480, (TextureFormat)3, false);
							val3.ReadPixels(new Rect(0f, 0f, 640f, 480f), 0, 0, false);
							val3.Apply(false, false);
							RenderTexture.active = active;
							byte[] array2 = EncodeTexture2D(val3);
							if (array2 != null && array2.Length != 0)
							{
								F0512 = array2;
								F0515 = text;
								F0514 = ticks;
								return array2;
							}
						}
					}
					finally
					{
						RenderTexture.active = active;
						if ((Object)(object)val2 != (Object)null)
						{
							RenderTexture.ReleaseTemporary(val2);
						}
						Object.Destroy((Object)(object)val);
						if ((Object)(object)val3 != (Object)null)
						{
							Object.Destroy((Object)(object)val3);
						}
					}
				}
			}
			catch
			{
			}
		}
		string text2 = (string.IsNullOrEmpty(config.AntiSpyCustomHex) ? "#0B0D14" : config.AntiSpyCustomHex);
		if (F0512 != null && string.IsNullOrEmpty(text) && string.Equals(F0513, text2, StringComparison.OrdinalIgnoreCase))
		{
			return F0512;
		}
		Texture2D val4 = null;
		try
		{
			if (!UiTheme.M0470(text2, out var val5))
			{
				val5 = (Color32)(new Color32((byte)11, (byte)13, (byte)20, byte.MaxValue));
			}
			Color32 val6 = (Color32)(val5);
			val6.a = byte.MaxValue;
			val4 = new Texture2D(640, 480, (TextureFormat)3, false);
			Color32[] array3 = new Color32[307200];
			for (int i = 0; i < array3.Length; i++)
			{
				array3[i] = val6;
			}
			val4.SetPixels32(array3);
			val4.Apply(false, false);
			byte[] result = (F0512 = EncodeTexture2D(val4));
			F0513 = text2;
			F0515 = "";
			F0514 = -1L;
			return result;
		}
		catch
		{
			return null;
		}
		finally
		{
			if ((Object)(object)val4 != (Object)null)
			{
				Object.Destroy((Object)(object)val4);
			}
		}
	}

	private static byte[] EncodeTexture2D(Texture2D P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return null;
		}
		byte[] array = null;
		for (int i = 0; i < F0485.Length; i++)
		{
			byte[] array2 = ImageConversion.EncodeToJPG(P_0, F0485[i]);
			if (array2 != null && array2.Length != 0)
			{
				array = array2;
				if (array2.Length < 39900)
				{
					return array2;
				}
			}
		}
		if (array == null || array.Length >= 40000)
		{
			return null;
		}
		return array;
	}

	private static string FindCustomImagePath()
	{
		string persistentDataPath = Application.persistentDataPath;
		string[] array = new string[5]
		{
			Path.Combine(persistentDataPath, "thojyy_antispy_custom.jpg"),
			Path.Combine(persistentDataPath, "thojyy_antispy_custom.jpeg"),
			Path.Combine(persistentDataPath, "thojyy_antispy_custom.png"),
			Path.Combine(EmbeddedAssetStore.ModuleRoot ?? "", "antispy_custom.jpg"),
			Path.Combine(EmbeddedAssetStore.ModuleRoot ?? "", "antispy_custom.png")
		};
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				return text;
			}
		}
		return null;
	}

	private bool SendScreenshotPayload(Player P_0, byte[] P_1)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null || P_1 == null || P_1.Length == 0 || P_1.Length >= 40000)
		{
			return false;
		}
		try
		{
			if (Provider.isServer)
			{
				if (handleScreenshotMethod != null)
				{
					handleScreenshotMethod.Invoke(P_0, new object[1] { P_1 });
					return true;
				}
				return false;
			}
			if (!Provider.isConnected)
			{
				return false;
			}
			object obj = sendScreenshotRelayField?.GetValue(null);
			ServerInstanceMethod val = (ServerInstanceMethod)((obj is ServerInstanceMethod) ? obj : null);
			if (val == null)
			{
				return false;
			}
			val.Invoke<byte[]>(P_0.GetNetId(), (ENetReliability)0, (Action<NetPakWriter, byte[]>)WriteLengthPrefixed, P_1);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void WriteLengthPrefixed(NetPakWriter P_0, byte[] P_1)
	{
		ushort num = (ushort)P_1.Length;
		SystemNetPakWriterEx.WriteUInt16(P_0, num);
		P_0.WriteBytes(P_1, (int)num);
	}

	private void SetConcealActive(bool P_0)
	{
		if (F0529 != P_0)
		{
			F0529 = P_0;
			config.AntiSpyHideOverlay = P_0;
			config.AntiSpyHide3d = P_0 && config.AntiSpyHideVisualMods;
			F0540?.Invoke(P_0);
		}
	}

	private void NotifyUser(string P_0)
	{
		if (config.AntiSpyNotify)
		{
			F0541?.Invoke(P_0, "Anti-Spy", 1);
		}
		if (config.AntiSpySoundAlert)
		{
			PlayAlertSound(true);
		}
	}

	private void LoadCachedFiles()
	{
		try
		{
			if (File.Exists(CacheFilePath))
			{
				byte[] array = File.ReadAllBytes(CacheFilePath);
				if (array != null && array.Length != 0 && array.Length < 40000)
				{
					F0511 = array;
					UpdatePreviewTexture(array);
				}
			}
		}
		catch
		{
		}
	}

	private static void WriteFileSafe(string P_0, byte[] P_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(P_0) && P_1 != null && P_1.Length != 0)
			{
				string directoryName = Path.GetDirectoryName(P_0);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllBytes(P_0, P_1);
			}
		}
		catch
		{
		}
	}

	private void UpdatePreviewTexture(byte[] P_0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (P_0 == null || P_0.Length == 0)
		{
			return;
		}
		try
		{
			if ((Object)(object)F0516 == (Object)null)
			{
				F0516 = new Texture2D(640, 480, (TextureFormat)3, false)
				{
					name = "__thojyy_antispy_preview",
					filterMode = (FilterMode)1,
					wrapMode = (TextureWrapMode)1,
					hideFlags = (HideFlags)61
				};
			}
			ImageConversion.LoadImage(F0516, P_0, false);
		}
		catch
		{
		}
	}

	private void AddEvent(string P_0, int P_1)
	{
		eventLog.Insert(0, new T0068
		{
			Timestamp = DateTime.Now.ToString("HH:mm:ss"),
			Summary = P_0,
			Kind = P_1
		});
		while (eventLog.Count > 12)
		{
			eventLog.RemoveAt(eventLog.Count - 1);
		}
	}

	private void PlayAlertSound(bool P_0)
	{
		try
		{
			if ((Object)(object)F0506 == (Object)null)
			{
				return;
			}
			if ((Object)(object)F0523 == (Object)null)
			{
				F0523 = ((Component)F0506).GetComponent<AudioSource>() ?? ((Component)F0506).gameObject.AddComponent<AudioSource>();
				F0523.playOnAwake = false;
				F0523.spatialBlend = 0f;
				F0523.ignoreListenerPause = true;
			}
			if ((Object)(object)F0524 == (Object)null)
			{
				int num = Mathf.RoundToInt(5280f);
				float[] array = new float[num];
				for (int i = 0; i < num; i++)
				{
					float num2 = (float)i / 24000f;
					float num3 = Mathf.Sin(Mathf.Clamp01(num2 / 0.22f) * (float)Math.PI);
					float num4 = ((num2 < 0.11f) ? 880f : 1174.66f);
					array[i] = Mathf.Sin(num2 * num4 * (float)Math.PI * 2f) * num3 * 0.16f;
				}
				F0524 = AudioClip.Create("__thojyy_antispy_chime", num, 1, 24000, false);
				F0524.SetData(array, 0);
			}
			F0523.pitch = (P_0 ? 1f : 0.78f);
			F0523.PlayOneShot(F0524, 0.85f);
		}
		catch
		{
		}
	}

	public void ResetEventLog()
	{
		eventLog.Clear();
		LastModeUsed = "Ready";
		LastSentKb = 0f;
	}

	private void DisposeTextures()
	{
		if ((Object)(object)F0516 != (Object)null)
		{
			Object.Destroy((Object)(object)F0516);
			F0516 = null;
		}
		if ((Object)(object)F0519 != (Object)null)
		{
			Object.Destroy((Object)(object)F0519);
			F0519 = null;
		}
		if ((Object)(object)F0517 != (Object)null)
		{
			F0517.Release();
			Object.Destroy((Object)(object)F0517);
			F0517 = null;
		}
		if ((Object)(object)F0518 != (Object)null)
		{
			F0518.Release();
			Object.Destroy((Object)(object)F0518);
			F0518 = null;
		}
		if ((Object)(object)F0524 != (Object)null)
		{
			Object.Destroy((Object)(object)F0524);
			F0524 = null;
		}
		F0520 = null;
		F0521 = null;
		F0522 = null;
	}

	static AntiSpySystem()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
	}
}
