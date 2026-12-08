using System;
using System.Runtime.InteropServices;
using System.Text;
using SandboxMenu.Security;
using UnityEngine;

/// <summary>One-shot checks against the native vectors in reports/NATIVE_MATH.md.</summary>
public static class OfflineSelfTest
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private struct FloatBits
	{
		[FieldOffset(0)] public uint U;
		[FieldOffset(0)] public float F;
	}

	private static float Decode(uint encrypted, ulong token, uint seq, uint salt)
	{
		return new FloatBits { U = encrypted ^ NativeSecurity.DeriveOutputMask(token, seq, salt) }.F;
	}

	private static void Check(StringBuilder sb, string name, float actual, float expected, float tolerance, ref int failures)
	{
		bool ok = Math.Abs(actual - expected) <= tolerance;
		if (!ok) failures++;
		sb.Append(name).Append('=').Append(actual.ToString("0.#####")).Append(ok ? " ok; " : " FAIL(" + expected.ToString("0.#####") + "); ");
	}

	private static Matrix4x4 Matrix2()
	{
		Matrix4x4 m = default;
		m.m00 = 1.2f; m.m01 = 0.1f; m.m02 = 0f; m.m03 = 1.5f;
		m.m10 = 0f; m.m11 = 1.1f; m.m12 = 0f; m.m13 = -0.5f;
		m.m20 = 0f; m.m21 = 0f; m.m22 = 1f; m.m23 = 2f;
		m.m30 = 0f; m.m31 = 0f; m.m32 = 0.01f; m.m33 = 1f;
		return m;
	}

	public static string Run()
	{
		StringBuilder sb = new StringBuilder();
		int failures = 0;
		ulong token = 0x1122334455667788UL;
		uint seq = 0x1234u;
		bool projectionMode = OfflineRuntime.StandardProjection;
		OfflineRuntime.StandardProjection = false;
		NativeSecurity.SetOfflineSession(token, seq);

		try
		{
			Matrix4x4 identity = Matrix4x4.identity;
			if (CoreNativeBridge.NativeProjectWorld(token, ref identity, 1920f, 1080f, 1080f, 0f, 0f, 0f, out uint e1x, out uint e1y, out float d1) != 1)
			{
				failures++;
				sb.Append("P1 ret FAIL; ");
			}
			Check(sb, "P1x", Decode(e1x, token, seq, 17), 1171.20007f, 0.01f, ref failures);
			Check(sb, "P1y", Decode(e1y, token, seq, 34), 421.20001f, 0.01f, ref failures);
			Check(sb, "P1d", d1, 1f, 0.0001f, ref failures);

			Matrix4x4 m2 = Matrix2();
			if (CoreNativeBridge.NativeProjectWorld(token, ref m2, 1920f, 1080f, 1080f, 3f, 1f, 12f, out uint e2x, out uint e2y, out float d2) != 1)
			{
				failures++;
				sb.Append("P2 ret FAIL; ");
			}
			Check(sb, "P2x", Decode(e2x, token, seq, 17), 7587.70215f, 0.05f, ref failures);
			Check(sb, "P2y", Decode(e2y, token, seq, 34), 4.7442627f, 0.01f, ref failures);
			Check(sb, "P2d", d2, 1.12f, 0.0001f, ref failures);

			if (CoreNativeBridge.NativeProjectWorld(token, ref m2, 1920f, 1080f, 1080f, 3f, 1f, -100f, out uint e3x, out uint e3y, out float d3) != 0)
			{
				failures++;
				sb.Append("P3 ret FAIL; ");
			}
			if (e3x != 0x61882345u || e3y != 0xB21CF138u || Math.Abs(d3) > 0.0001f)
			{
				failures++;
				sb.Append("P3 mask FAIL; ");
			}

			float[] xyz = { 0f, 0f, 0f, 3f, 1f, 12f, 3f, 1f, -100f };
			uint[] records = new uint[12];
			GCHandle inputPin = GCHandle.Alloc(xyz, GCHandleType.Pinned);
			GCHandle outputPin = GCHandle.Alloc(records, GCHandleType.Pinned);
			try
			{
				int visible = CoreNativeBridge.NativeProjectWorldBatch(token, ref m2, 1920f, 1080f, 1080f, inputPin.AddrOfPinnedObject(), 3, outputPin.AddrOfPinnedObject());
				if (visible != 2)
				{
					failures++;
					sb.Append("batch visible FAIL; ");
				}
				float b0x = Decode(records[0], token, seq, 17);
				float b0y = Decode(records[1], token, seq, 34);
				if (Math.Abs(b0x - 3244.22412f) > 0.5f || Math.Abs(b0y - 809.89197f) > 0.5f || records[11] != 0u)
				{
					failures++;
					sb.Append("batch decode FAIL(").Append(b0x.ToString("0.###")).Append(',').Append(b0y.ToString("0.###")).Append(',').Append(records[11].ToString("X8")).Append("); ");
				}
			}
			finally
			{
				inputPin.Free();
				outputPin.Free();
			}

			// S1
			CoreNativeBridge.AimSolveInput s1 = default;
			s1.liftDirZ = 1f;
			s1.tiltW = 1f;
			if (CoreNativeBridge.NativeSolveAim(token, ref s1, out CoreNativeBridge.EncryptedAimResult r1) != 1)
			{
				failures++;
				sb.Append("S1 ret FAIL; ");
			}
			Check(sb, "S1yaw", Decode(r1.encYawBits, token, seq, 49), 0f, 0.01f, ref failures);
			Check(sb, "S1pitch", Decode(r1.encPitchBits, token, seq, 50), 90f, 0.01f, ref failures);

			// S2: 45 deg yaw, sway (1,2)
			float rad45 = 45f * ((float)Math.PI / 180f);
			CoreNativeBridge.AimSolveInput s2 = default;
			s2.liftDirX = (float)Math.Sin(rad45);
			s2.liftDirZ = (float)Math.Cos(rad45);
			s2.swayX = 1f;
			s2.swayY = 2f;
			s2.tiltW = 1f;
			CoreNativeBridge.NativeSolveAim(token, ref s2, out CoreNativeBridge.EncryptedAimResult r2);
			Check(sb, "S2yaw", Decode(r2.encYawBits, token, seq, 49), 38.55537f, 0.01f, ref failures);
			Check(sb, "S2pitch", Decode(r2.encPitchBits, token, seq, 50), 89f, 0.01f, ref failures);

			// S3: yaw 30, elevation 20, tilt pitch 35
			float yawRad = 30f * ((float)Math.PI / 180f);
			float elevRad = 20f * ((float)Math.PI / 180f);
			float tiltRad = 35f * ((float)Math.PI / 180f);
			CoreNativeBridge.AimSolveInput s3 = default;
			s3.liftDirX = (float)(Math.Sin(yawRad) * Math.Cos(elevRad));
			s3.liftDirY = (float)Math.Sin(elevRad);
			s3.liftDirZ = (float)(Math.Cos(yawRad) * Math.Cos(elevRad));
			s3.tiltX = (float)Math.Sin(tiltRad * 0.5f);
			s3.tiltW = (float)Math.Cos(tiltRad * 0.5f);
			CoreNativeBridge.NativeSolveAim(token, ref s3, out CoreNativeBridge.EncryptedAimResult r3);
			Check(sb, "S3yaw", Decode(r3.encYawBits, token, seq, 49), 26.913034f, 0.02f, ref failures);
			Check(sb, "S3pitch", Decode(r3.encPitchBits, token, seq, 50), 37.058014f, 0.02f, ref failures);

			// S5: straight up, tilt 120, clamp
			CoreNativeBridge.AimSolveInput s5 = default;
			s5.liftDirY = 1f;
			s5.tiltX = (float)Math.Sin(60f * ((float)Math.PI / 180f));
			s5.tiltW = (float)Math.Cos(60f * ((float)Math.PI / 180f));
			CoreNativeBridge.NativeSolveAim(token, ref s5, out CoreNativeBridge.EncryptedAimResult r5);
			Check(sb, "S5pitch", Decode(r5.encPitchBits, token, seq, 50), 0.5f, 0.01f, ref failures);
		}
		catch (Exception ex)
		{
			failures++;
			sb.Append("exception: ").Append(ex.GetType().Name).Append(':').Append(ex.Message).Append("; ");
		}
		finally
		{
			OfflineRuntime.StandardProjection = projectionMode;
			NativeSecurity.EnableOfflineSession();
		}

		return "native math self-test failures=" + failures + "; " + sb;
	}
}
