using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using SandboxMenu.Security;
using UnityEngine;

internal static class NativeSecurity
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private struct FloatBits
	{
		[FieldOffset(0)]
		public uint U;

		[FieldOffset(0)]
		public float F;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0065
	{
		public static readonly T0065 _003C_003E9 = new T0065();

		public static WaitCallback _003C_003E9__15_0;

		internal unsafe void M0591(object P_0)
		{
			try
			{
				if (((delegate*<bool>)(&DetectDebuggerOrDumper))())
				{
					tamperDetected = 1;
				}
			}
			catch
			{
			}
			finally
			{
				lastScanTick = Environment.TickCount;
				Interlocked.Exchange(ref scanInFlight, 0);
			}
		}
	}

	private static ulong sessionSecret;

	private static ulong sessionKey;

	private static ulong nativeToken;

	private static uint nativeSequence;

	private static uint nativeSessionHandle;

	private static uint tickCounter;

	private static volatile int tamperDetected;

	private static int scanInFlight;

	private static int lastScanTick;

	internal const int MaxBatchPoints = 2048;

	private static readonly float[] batchInputXyz = new float[6144];

	private static readonly uint[] batchOutputRecords = new uint[8192];

	private static GCHandle batchInputPin;

	private static GCHandle batchOutputPin;

	private static readonly byte[] spotifyTitleBuffer = new byte[256];

	private static readonly byte[] spotifyArtistBuffer = new byte[256];

	private static GCHandle spotifyTitlePin;

	private static GCHandle spotifyArtistPin;

	internal static uint CurrentSequence => nativeSequence;

	internal static void SetOfflineSession(ulong token, uint sequence)
	{
		sessionSecret = 0x1122334455667788UL;
		sessionKey = 1UL;
		nativeSessionHandle = 1u;
		nativeToken = token;
		nativeSequence = sequence;
		tickCounter = 0u;
		tamperDetected = 0;
	}

	internal static void EnableOfflineSession()
	{
		SetOfflineSession(2UL, 1u);
	}

	internal static float[] SharedBatchInputXyz => batchInputXyz;

	private static string GetAssemblySimpleName(Assembly assembly)
	{
		if (!(assembly == null))
		{
			string fullName = assembly.FullName;
			if (string.IsNullOrEmpty(fullName))
			{
				return string.Empty;
			}
			int commaIndex = fullName.IndexOf(',');
			if (commaIndex <= 0)
			{
				return fullName.Trim();
			}
			return fullName.Substring(0, commaIndex).Trim();
		}
		return string.Empty;
	}

	internal unsafe static bool DetectDebuggerOrDumper()
	{
		if (OfflineRuntime.Enabled)
		{
			return false;
		}
		try
		{
			string[] array = new string[3] { "MONO_ENV_OPTIONS", "DNSPY_UNITY_DBG", "DOORSTOP_DLL_SEARCH_DIRS" };
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(array[i])))
				{
					return true;
				}
			}
			Assembly assembly = typeof(NativeSecurity).Assembly;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly2 in assemblies)
			{
				string text = ((delegate*<Assembly, string>)(&GetAssemblySimpleName))(assembly2);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (text.IndexOf("dnSpy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ILSpy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("MegaDumper", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ExtremeDumper", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				if (text.IndexOf("0Harmony", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("HarmonyLib", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				Type type = assembly2.GetType("HarmonyLib.Harmony", throwOnError: false);
				MethodInfo methodInfo = ((type != null) ? type.GetMethod("GetAllPatchedMethods", BindingFlags.Static | BindingFlags.Public) : null);
				if (!(methodInfo != null) || !(methodInfo.Invoke(null, null) is IEnumerable enumerable))
				{
					continue;
				}
				foreach (object item in enumerable)
				{
					if (item is MethodBase methodBase && methodBase.DeclaringType != null)
					{
						Assembly assembly3 = methodBase.DeclaringType.Assembly;
						string text2 = ((delegate*<Assembly, string>)(&GetAssemblySimpleName))(assembly3);
						if (assembly3 == assembly || text2.IndexOf("SandboxMenu", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	internal static ulong M0569(ulong P_0, uint P_1)
	{
		return (ulong)NativeVmDispatcher.InvokeEntry(-307009098, new object[2] { P_0, P_1 }, typeof(ulong).TypeHandle);
	}

	internal static bool M0570(ulong P_0, ulong P_1)
	{
		return (bool)NativeVmDispatcher.InvokeEntry(-307009103, new object[2] { P_0, P_1 }, typeof(bool).TypeHandle);
	}

	internal unsafe static bool BeginSession(string sessionToken)
	{
		if (OfflineRuntime.Enabled)
		{
			EnableOfflineSession();
			return true;
		}
		if (sessionSecret != 0L && nativeSessionHandle != 0 && !string.IsNullOrEmpty(sessionToken) && sessionToken.StartsWith("THJY2|", StringComparison.Ordinal))
		{
			if (!Debugger.IsAttached && !Debugger.IsLogging() && !((delegate*<bool>)(&DetectDebuggerOrDumper))())
			{
				ulong token = CoreNativeBridge.NativeTickSession(nativeSessionHandle, out var sequence, out var aux);
				if (token != 0L && sequence != 0 && aux == 0)
				{
					nativeToken = token;
					nativeSequence = sequence;
					sessionKey = (token ^ sequence ^ sessionSecret) | 1L;
					tickCounter = 0u;
					((delegate*<void>)(&StartVmPrewarm))();
					return true;
				}
				((delegate*<void>)(&EndSession))();
				return false;
			}
			((delegate*<void>)(&EndSession))();
			return false;
		}
		((delegate*<void>)(&EndSession))();
		return false;
	}

	private unsafe static void QueueTamperScan()
	{
		if (Interlocked.CompareExchange(ref scanInFlight, 1, 0) != 0)
		{
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				if (((delegate*<bool>)(&DetectDebuggerOrDumper))())
				{
					tamperDetected = 1;
				}
			}
			catch
			{
			}
			finally
			{
				lastScanTick = Environment.TickCount;
				Interlocked.Exchange(ref scanInFlight, 0);
			}
		});
	}

	internal static ulong TickSession()
	{
		if (sessionSecret == 0L || sessionKey == 0L || nativeSessionHandle == 0)
		{
			return 0uL;
		}
		if (!Debugger.IsAttached && !Debugger.IsLogging() && tamperDetected == 0)
		{
			if (++tickCounter % 120 == 1)
			{
				int scanAgeMs = Environment.TickCount - lastScanTick;
				if (scanAgeMs < 0 || scanAgeMs >= 15000)
				{
					QueueTamperScan();
				}
			}
			ulong token = CoreNativeBridge.NativeTickSession(nativeSessionHandle, out var sequence, out var aux);
			if (token == 0L || sequence == 0 || aux != 0)
			{
				EndSession();
				return 0uL;
			}
			ulong result = (token ^ sequence ^ sessionSecret) | 1L;
			nativeToken = token;
			nativeSequence = sequence;
			sessionKey = result;
			return result;
		}
		EndSession();
		return 0uL;
	}

	internal static void EndSession()
	{
		NativeVmDispatcher.InvokeEntry(-307009104, null, typeof(void).TypeHandle);
	}

	internal unsafe static void StartVmPrewarm()
	{
		((delegate*<void>)(&NativeVmDispatcher.StartVmPrewarm))();
	}

	internal static bool PrewarmVmDomain(byte P_0, IntPtr P_1, int[] P_2, uint[] P_3)
	{
		if (P_0 >= 4 || P_1 == IntPtr.Zero || P_2 == null || P_3 == null || P_2.Length == 0 || P_2.Length > 64 || P_3.Length != P_2.Length)
		{
			return false;
		}
		GCHandle gCHandle = default;
		GCHandle gCHandle2 = default;
		try
		{
			gCHandle = GCHandle.Alloc(P_2, GCHandleType.Pinned);
			gCHandle2 = GCHandle.Alloc(P_3, GCHandleType.Pinned);
			return CoreNativeBridge.NativePrewarmVmDomain(P_0, P_1, gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), P_2.Length) == 1;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
		}
	}

	internal unsafe static bool PrewarmVmDomainFromBytes(byte P_0, byte[] P_1, int[] P_2, uint[] P_3)
	{
		if (P_1 == null || P_1.Length != 16)
		{
			return false;
		}
		GCHandle gCHandle = default;
		try
		{
			gCHandle = GCHandle.Alloc(P_1, GCHandleType.Pinned);
			return ((delegate*<byte, IntPtr, int[], uint[], bool>)(&PrewarmVmDomain))(P_0, gCHandle.AddrOfPinnedObject(), P_2, P_3);
		}
		catch
		{
			return false;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
	}

	internal static void ZeroMemory(byte[] P_0)
	{
		if (P_0 == null || P_0.Length == 0)
		{
			return;
		}
		GCHandle gCHandle = default;
		try
		{
			gCHandle = GCHandle.Alloc(P_0, GCHandleType.Pinned);
			CoreNativeBridge.NativeZeroMemory(gCHandle.AddrOfPinnedObject(), P_0.Length);
		}
		catch
		{
			Array.Clear(P_0, 0, P_0.Length);
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
	}

	internal static ulong VmExecuteBegin(int P_0, uint P_1, byte P_2, byte P_3, IntPtr P_4, IntPtr P_5, int P_6, int P_7, int P_8, IntPtr P_9, IntPtr P_10, int P_11, IntPtr P_12)
	{
		try
		{
			return CoreNativeBridge.NativeVmExecuteBegin(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10, P_11, P_12);
		}
		catch
		{
			return 0uL;
		}
	}

	internal static int VmExecuteStep(ulong P_0, IntPtr P_1)
	{
		try
		{
			return CoreNativeBridge.NativeVmExecuteStep(P_0, P_1);
		}
		catch
		{
			return -1;
		}
	}

	internal static void VmExecuteEnd(ulong P_0)
	{
		try
		{
			CoreNativeBridge.NativeVmExecuteEnd(P_0);
		}
		catch
		{
		}
	}

	internal unsafe static byte[] DecryptAsset(byte[] P_0, string P_1)
	{
		if (P_0 == null || P_0.Length == 0)
		{
			return null;
		}
		if (P_0.Length < 4 || P_0[0] != 84 || P_0[1] != 72 || P_0[2] != 65 || P_0[3] != 69)
		{
			return (byte[])P_0.Clone();
		}
		if (P_0.Length < 76)
		{
			return null;
		}
		if (P_0[0] != 84 || P_0[1] != 72 || P_0[2] != 65 || P_0[3] != 69)
		{
			return null;
		}
		if (((delegate*<ulong>)(&TickSession))() == 0L)
		{
			return null;
		}
		ushort num = (ushort)(P_0[4] | (P_0[5] << 8));
		int num2 = P_0[8] | (P_0[9] << 8) | (P_0[10] << 16) | (P_0[11] << 24);
		int num3 = P_0.Length - 76;
		if (num != 3 || num2 <= 0 || num2 > 67108864 || num3 < 16 || num3 % 16 != 0)
		{
			return null;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(P_1 ?? string.Empty);
		byte[] array = new byte[num2];
		byte[] value = ((bytes.Length != 0) ? bytes : new byte[1]);
		GCHandle gCHandle = GCHandle.Alloc(P_0, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(value, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(array, GCHandleType.Pinned);
		try
		{
			int num4 = 0;
			if (CoreNativeBridge.NativeDecryptAsset(gCHandle.AddrOfPinnedObject(), P_0.Length, gCHandle2.AddrOfPinnedObject(), bytes.Length, gCHandle3.AddrOfPinnedObject(), array.Length, out num4) != 1 || num4 != num2)
			{
				CoreNativeBridge.NativeZeroMemory(gCHandle3.AddrOfPinnedObject(), array.Length);
				return null;
			}
			return array;
		}
		catch
		{
			((delegate*<byte[], void>)(&ZeroMemory))(array);
			return null;
		}
		finally
		{
			if (bytes.Length != 0)
			{
				CoreNativeBridge.NativeZeroMemory(gCHandle2.AddrOfPinnedObject(), bytes.Length);
			}
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
			if (gCHandle3.IsAllocated)
			{
				gCHandle3.Free();
			}
		}
	}

	internal static uint DeriveOutputMask(ulong P_0, uint P_1, uint P_2)
	{
		long num = (long)(P_0 ^ (ulong)(P_1 * -7046029254386353131L)) ^ (P_2 * -4658895280553007687L);
		long num2 = (num ^ (num >>> 30)) * -4658895280553007687L;
		long num3 = (num2 ^ (num2 >>> 27)) * -7723592293110705685L;
		long num4 = num3 ^ (num3 >>> 31);
		return (uint)(num4 ^ (num4 >>> 32));
	}

	private unsafe static float DecodeFloat(uint encrypted, ulong token, uint sequence, uint salt)
	{
		FloatBits floatBits = new FloatBits
		{
			U = (encrypted ^ ((delegate*<ulong, uint, uint, uint>)(&DeriveOutputMask))(token, sequence, salt))
		};
		return floatBits.F;
	}

	internal static bool ProjectWorld(ref Matrix4x4 viewProjection, Rect viewport, float screenHeight, Vector3 worldPos, out Vector2 screenPos)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		ulong token = nativeToken;
		uint sequence = nativeSequence;
		if (token == 0L || sequence == 0 || CoreNativeBridge.NativeProjectWorld(token, ref viewProjection, viewport.width, viewport.height, screenHeight, worldPos.x, worldPos.y, worldPos.z, out var encXBits, out var encYBits, out var _) != 1)
		{
			screenPos = default;
			return false;
		}
		float screenX = DecodeFloat(encXBits, token, sequence, 17u);
		float screenY = DecodeFloat(encYBits, token, sequence, 34u);
		screenPos = new Vector2(screenX + viewport.x, screenY - viewport.y);
		return true;
	}

	private static bool PinBatchBuffers()
	{
		if (!batchInputPin.IsAllocated)
		{
			batchInputPin = GCHandle.Alloc(batchInputXyz, GCHandleType.Pinned);
		}
		if (!batchOutputPin.IsAllocated)
		{
			batchOutputPin = GCHandle.Alloc(batchOutputRecords, GCHandleType.Pinned);
		}
		if (!batchInputPin.IsAllocated)
		{
			return false;
		}
		return batchOutputPin.IsAllocated;
	}

	internal static int ProjectWorldBatch(ref Matrix4x4 P_0, Rect P_1, float P_2, float[] P_3, int P_4, Vector2[] P_5, bool[] P_6, float[] P_7 = null)
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (P_3 == null || P_5 == null || P_6 == null || P_4 <= 0)
		{
			return 0;
		}
		ulong num = nativeToken;
		uint num2 = nativeSequence;
		if (num == 0L || num2 == 0 || !PinBatchBuffers())
		{
			int num3 = ((P_4 < P_6.Length) ? P_4 : P_6.Length);
			for (int i = 0; i < num3; i++)
			{
				P_6[i] = false;
			}
			return 0;
		}
		if (P_4 > 2048)
		{
			P_4 = 2048;
		}
		if (P_4 * 3 > P_3.Length)
		{
			P_4 = P_3.Length / 3;
		}
		if (P_4 > P_5.Length)
		{
			P_4 = P_5.Length;
		}
		if (P_4 > P_6.Length)
		{
			P_4 = P_6.Length;
		}
		if (P_7 != null && P_4 > P_7.Length)
		{
			P_4 = P_7.Length;
		}
		if (P_4 <= 0)
		{
			return 0;
		}
		if (P_3 != batchInputXyz)
		{
			Buffer.BlockCopy(P_3, 0, batchInputXyz, 0, P_4 * 3 * 4);
		}
		CoreNativeBridge.NativeProjectWorldBatch(num, ref P_0, P_1.width, P_1.height, P_2, batchInputPin.AddrOfPinnedObject(), P_4, batchOutputPin.AddrOfPinnedObject());
		uint num4 = DeriveOutputMask(num, num2, 17u);
		uint num5 = DeriveOutputMask(num, num2, 34u);
		float x = P_1.x;
		float y = P_1.y;
		int num6 = 0;
		for (int j = 0; j < P_4; j++)
		{
			int num7 = j * 4;
			bool flag = (P_6[j] = batchOutputRecords[num7 + 3] != 0);
			if (P_7 != null)
			{
				FloatBits floatBits = new FloatBits
				{
					U = batchOutputRecords[num7 + 2]
				};
				P_7[j] = floatBits.F;
			}
			if (flag)
			{
				FloatBits floatBits2 = new FloatBits
				{
					U = (batchOutputRecords[num7] ^ num4)
				};
				FloatBits floatBits3 = new FloatBits
				{
					U = (batchOutputRecords[num7 + 1] ^ num5)
				};
				P_5[j] = new Vector2(floatBits2.F + x, floatBits3.F - y);
				num6++;
			}
			else
			{
				P_5[j] = default;
			}
		}
		return num6;
	}

	internal static void FreeBatchBuffers()
	{
		if (batchInputPin.IsAllocated)
		{
			batchInputPin.Free();
		}
		if (batchOutputPin.IsAllocated)
		{
			batchOutputPin.Free();
		}
	}

	internal unsafe static bool SolveAim(ref CoreNativeBridge.AimSolveInput input, out CoreNativeBridge.AimSolveResult result)
	{
		ulong token = nativeToken;
		uint sequence = nativeSequence;
		if (token == 0L || sequence == 0 || CoreNativeBridge.NativeSolveAim(token, ref input, out var encryptedAimResult) != 1)
		{
			result = default;
			return false;
		}
		result = new CoreNativeBridge.AimSolveResult
		{
			solvedYaw = ((delegate*<uint, ulong, uint, uint, float>)(&DecodeFloat))(encryptedAimResult.encYawBits, token, sequence, 49u),
			solvedPitch = ((delegate*<uint, ulong, uint, uint, float>)(&DecodeFloat))(encryptedAimResult.encPitchBits, token, sequence, 50u),
			finalDirX = ((delegate*<uint, ulong, uint, uint, float>)(&DecodeFloat))(encryptedAimResult.encDirXBits, token, sequence, 51u),
			finalDirY = ((delegate*<uint, ulong, uint, uint, float>)(&DecodeFloat))(encryptedAimResult.encDirYBits, token, sequence, 52u),
			finalDirZ = ((delegate*<uint, ulong, uint, uint, float>)(&DecodeFloat))(encryptedAimResult.encDirZBits, token, sequence, 53u)
		};
		return true;
	}

	internal static bool GetSpotifyState(out string P_0, out string P_1, out bool P_2, out uint P_3, out uint P_4, out uint P_5)
	{
		P_0 = "";
		P_1 = "";
		P_2 = false;
		P_3 = 0u;
		P_4 = 0u;
		P_5 = 0u;
		try
		{
			if (!spotifyTitlePin.IsAllocated)
			{
				spotifyTitlePin = GCHandle.Alloc(spotifyTitleBuffer, GCHandleType.Pinned);
			}
			if (!spotifyArtistPin.IsAllocated)
			{
				spotifyArtistPin = GCHandle.Alloc(spotifyArtistBuffer, GCHandleType.Pinned);
			}
			if (CoreNativeBridge.NativeGetSpotifyState(1u, spotifyTitlePin.AddrOfPinnedObject(), spotifyTitleBuffer.Length, out var num, spotifyArtistPin.AddrOfPinnedObject(), spotifyArtistBuffer.Length, out var num2, out var num3, out P_3, out P_4, out P_5) != 1)
			{
				return false;
			}
			P_2 = num3 != 0;
			if (num > 0 && num <= spotifyTitleBuffer.Length)
			{
				P_0 = Encoding.UTF8.GetString(spotifyTitleBuffer, 0, num);
			}
			if (num2 > 0 && num2 <= spotifyArtistBuffer.Length)
			{
				P_1 = Encoding.UTF8.GetString(spotifyArtistBuffer, 0, num2);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}
}
