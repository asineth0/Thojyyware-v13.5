using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SandboxMenu.Security;

internal static class CoreNativeBridge
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct AimSolveInput
	{
		public float liftDirX;

		public float liftDirY;

		public float liftDirZ;

		public float swayX;

		public float swayY;

		public float tiltX;

		public float tiltY;

		public float tiltZ;

		public float tiltW;

		public int inVehicle;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct AimSolveResult
	{
		public float solvedYaw;

		public float solvedPitch;

		public float finalDirX;

		public float finalDirY;

		public float finalDirZ;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct EncryptedAimResult
	{
		public uint encYawBits;

		public uint encPitchBits;

		public uint encDirXBits;

		public uint encDirYBits;

		public uint encDirZBits;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern ulong NativeTickSession(uint P_0, out uint P_1, out uint P_2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeDecryptAsset(IntPtr P_0, int P_1, IntPtr P_2, int P_3, IntPtr P_4, int P_5, out int P_6);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativePrewarmVmDomain(byte P_0, IntPtr P_1, IntPtr P_2, IntPtr P_3, int P_4);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern ulong NativeVmExecuteBegin(int P_0, uint P_1, byte P_2, byte P_3, IntPtr P_4, IntPtr P_5, int P_6, int P_7, int P_8, IntPtr P_9, IntPtr P_10, int P_11, IntPtr P_12);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeVmExecuteStep(ulong P_0, IntPtr P_1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void NativeVmExecuteEnd(ulong P_0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeProjectWorld(ulong P_0, ref Matrix4x4 P_1, float P_2, float P_3, float P_4, float P_5, float P_6, float P_7, out uint P_8, out uint P_9, out float P_10);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeProjectWorldBatch(ulong P_0, ref Matrix4x4 P_1, float P_2, float P_3, float P_4, IntPtr P_5, int P_6, IntPtr P_7);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeSolveAim(ulong P_0, ref AimSolveInput P_1, out EncryptedAimResult P_2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void NativeZeroMemory(IntPtr P_0, int P_1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int NativeGetSpotifyState(uint P_0, IntPtr P_1, int P_2, out int P_3, IntPtr P_4, int P_5, out int P_6, out int P_7, out uint P_8, out uint P_9, out uint P_10);
}
