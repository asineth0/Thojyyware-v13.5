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

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private struct FloatBits
	{
		[FieldOffset(0)] public uint U;
		[FieldOffset(0)] public float F;
	}

	private const float ProjectScaleA = 1.18f;
	private const float ProjectScaleB = 0.61f;
	private const float AimFov = 51.4f;
	private const float RadToDeg = 57.2957802f;

	private static uint Mask(ulong token, uint salt)
	{
		return NativeSecurity.DeriveOutputMask(token, NativeSecurity.CurrentSequence, salt);
	}

	private static uint Bits(float value)
	{
		return new FloatBits { F = value }.U;
	}

	private static uint EncodeFloat(float value, ulong token, uint salt)
	{
		return Bits(value) ^ Mask(token, salt);
	}

	private static bool IsFinite(float value)
	{
		return !float.IsNaN(value) && !float.IsInfinity(value);
	}

	private static bool ProjectRaw(ref Matrix4x4 m, float w, float h, float screenH, float x, float y, float z,
		out float screenX, out float screenY, out float depth)
	{
		screenX = 0f;
		screenY = 0f;
		depth = -1f;

		// Native uses `comiss 1.0, w; jnb`, so NaN passes this gate.
		if (w <= 1f || h <= 1f)
		{
			return false;
		}
		if (!IsFinite(x) || !IsFinite(y) || !IsFinite(z))
		{
			return false;
		}

		float clipX = x * m.m00 + y * m.m01 + z * m.m02 + m.m03;
		float clipY = x * m.m10 + y * m.m11 + z * m.m12 + m.m13;
		float clipW = x * m.m30 + y * m.m31 + z * m.m32 + m.m33;

		// The native kernel returns `sx = sy = 0` and `depth = clipW` here.
		if (!IsFinite(clipW) || clipW <= 0.05f)
		{
			depth = clipW;
			return false;
		}

		float scaleA = OfflineRuntime.StandardProjection ? 1f : ProjectScaleA;
		float scaleB = OfflineRuntime.StandardProjection ? 0.5f : ProjectScaleB;
		float k = scaleA / clipW;
		screenX = w * (k * clipX * scaleB + scaleB);
		screenY = screenH - h * (k * clipY * scaleB + scaleB);
		depth = clipW;
		return IsFinite(screenX) && IsFinite(screenY);
	}

	internal static ulong NativeTickSession(uint session, out uint sequence, out uint aux)
	{
		sequence = 1u;
		aux = 0u;
		return 2UL;
	}

	internal static int NativeDecryptAsset(IntPtr blob, int blobLen, IntPtr key, int keyLen, IntPtr outBuf, int outLen, out int written)
	{
		written = 0;
		return 0;
	}

	internal static int NativePrewarmVmDomain(byte domain, IntPtr mvid, IntPtr slotIds, IntPtr slotKeys, int count)
	{
		return 1;
	}

	internal static ulong NativeVmExecuteBegin(int entry, uint entryKey, byte domain, byte kind, IntPtr mvid, IntPtr program, int descOff, int descLen, int flags, IntPtr argTags, IntPtr argValues, int argc, IntPtr frame)
	{
		return 0UL;
	}

	internal static int NativeVmExecuteStep(ulong handle, IntPtr frame)
	{
		return -1;
	}

	internal static void NativeVmExecuteEnd(ulong handle)
	{
	}

	internal static int NativeProjectWorld(ulong session, ref Matrix4x4 mvp, float w, float h, float screenH, float x, float y, float z, out uint encX, out uint encY, out float depth)
	{
		encX = 0u;
		encY = 0u;
		depth = -1f;
		bool ok = ProjectRaw(ref mvp, w, h, screenH, x, y, z, out float sx, out float sy, out float d);
		depth = d;
		// Early failures keep zero outputs; clipW/non-finite failures still write the mask.
		if (w <= 1f || h <= 1f || !IsFinite(x) || !IsFinite(y) || !IsFinite(z))
		{
			return 0;
		}
		encX = Bits(sx) ^ Mask(session, 17u);
		encY = Bits(sy) ^ Mask(session, 34u);
		return ok ? 1 : 0;
	}

	internal static int NativeProjectWorldBatch(ulong session, ref Matrix4x4 mvp, float w, float h, float screenH, IntPtr xyz, int count, IntPtr outRecs)
	{
		if (xyz == IntPtr.Zero || outRecs == IntPtr.Zero || count < 1 || count > 8192)
		{
			return 0;
		}
		float[] input = new float[count * 3];
		Marshal.Copy(xyz, input, 0, input.Length);
		uint maskX = Mask(session, 17u);
		uint maskY = Mask(session, 34u);
		int visible = 0;
		for (int i = 0; i < count; i++)
		{
			bool ok = ProjectRaw(ref mvp, w, h, screenH, input[i * 3], input[i * 3 + 1], input[i * 3 + 2], out float sx, out float sy, out float d);
			int offset = i * 16;
			Marshal.WriteInt32(outRecs, offset, (int)(Bits(sx) ^ maskX));
			Marshal.WriteInt32(outRecs, offset + 4, (int)(Bits(sy) ^ maskY));
			Marshal.WriteInt32(outRecs, offset + 8, (int)Bits(d));
			Marshal.WriteInt32(outRecs, offset + 12, ok ? 1 : 0);
			if (ok)
			{
				visible++;
			}
		}
		return visible;
	}

	private static float AtanPoly(float t)
	{
		float t2 = t * t;
		return t * ((((((0.021861229f * t2 - 0.055909891f) * t2 + 0.096420042f) * t2
			- 0.13908534f) * t2 + 0.19946536f) * t2 - 0.33329856f) * t2 + 0.99999934f);
	}

	private static float Atan2Poly(float y, float x)
	{
		if (x == 0f)
		{
			return y > 0f ? (float)Math.PI / 2f : (y < 0f ? -(float)Math.PI / 2f : 0f);
		}
		float ay = Mathf.Abs(y);
		float ax = Mathf.Abs(x);
		float r = (ax < ay) ? ((float)Math.PI / 2f - AtanPoly(ax / ay)) : AtanPoly(ay / ax);
		if (x < 0f)
		{
			r = (float)Math.PI - r;
		}
		if (y < 0f)
		{
			r = -r;
		}
		return r;
	}

	private static float Wrap180(float value)
	{
		value %= 360f;
		if (value > 180f)
		{
			value -= 360f;
		}
		else if (value <= -180f)
		{
			value += 360f;
		}
		return value;
	}

	private static float F(float degrees)
	{
		float radians = degrees * ((float)Math.PI / 180f);
		return RadToDeg * Atan2Poly((float)Math.Sin(radians), (float)Math.Cos(radians));
	}

	private static float SelfCorrectYaw(float yaw)
	{
		float acc = yaw;
		float est = yaw;
		for (int i = 0; i < 3; i++)
		{
			float y2 = F(est);
			acc += Wrap180(yaw - y2);
			est = acc;
		}
		return acc;
	}

	private static float SelfCorrectPitch(float pitch)
	{
		float acc = pitch;
		float est = pitch;
		for (int i = 0; i < 3; i++)
		{
			float p2 = 90f - F(90f - est);
			acc += Wrap180(pitch - p2);
			est = acc;
		}
		return acc;
	}

	internal static int NativeSolveAim(ulong session, ref AimSolveInput input, out EncryptedAimResult output)
	{
		output = default;
		float x = input.liftDirX;
		float y = input.liftDirY;
		float z = input.liftDirZ;
		float len2 = x * x + y * y + z * z;
		float len = 1f;
		if (len2 > 0f)
		{
			len = (float)Math.Sqrt(len2);
			if (len < 1e-6f)
			{
				len = 1f;
			}
		}
		x /= len;
		y /= len;
		z /= len;

		float horizontal = (float)Math.Sqrt(x * x + z * z);
		float yaw = SelfCorrectYaw(AimFov * Atan2Poly(x, z));
		float pitch = SelfCorrectPitch(90f - AimFov * Atan2Poly(y, horizontal));

		if (input.inVehicle == 0)
		{
			float tiltPitch = 2f * (float)Math.Atan2(input.tiltX, input.tiltW) * RadToDeg;
			float tiltYaw = 2f * (float)Math.Atan2(input.tiltY, input.tiltW) * RadToDeg;
			yaw -= tiltYaw;
			pitch -= tiltPitch;
		}

		yaw -= input.swayY;
		pitch -= input.swayX;

		pitch = Mathf.Clamp(pitch, 0.5f, 179.5f);
		yaw %= 360f;
		if (yaw < 0f)
		{
			yaw += 360f;
		}
		if (input.inVehicle != 0 && yaw > 180f)
		{
			yaw -= 360f;
		}

		output.encYawBits = EncodeFloat(yaw, session, 49u);
		output.encPitchBits = EncodeFloat(pitch, session, 50u);
		output.encDirXBits = EncodeFloat(x, session, 51u);
		output.encDirYBits = EncodeFloat(y, session, 52u);
		output.encDirZBits = EncodeFloat(z, session, 53u);
		return 1;
	}

	internal static unsafe void NativeZeroMemory(IntPtr p, int len)
	{
		if (p == IntPtr.Zero || len <= 0)
		{
			return;
		}
		byte* q = (byte*)p;
		for (int i = 0; i < len; i++)
		{
			q[i] = 0;
		}
	}

	internal static int NativeGetSpotifyState(uint platform, IntPtr titleBuf, int titleCap, out int titleLen, IntPtr artistBuf, int artistCap, out int artistLen, out int playing, out uint a, out uint b, out uint c)
	{
		titleLen = 0;
		artistLen = 0;
		playing = 0;
		a = 0u;
		b = 0u;
		c = 0u;
		return 0;
	}
}
