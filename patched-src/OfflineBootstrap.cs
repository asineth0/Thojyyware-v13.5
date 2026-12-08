using System;
using SandboxMenu;
using UnityEngine;

/// <summary>
/// Entry point for a simple Mono injector. <see cref="Install"/> is safe to call from the
/// injector thread: it defers the Unity object creation to the render callback, which runs on the
/// Unity main thread. <see cref="Initialize"/> can be used instead when the caller is already on
/// the main thread.
/// </summary>
public static class OfflineBootstrap
{
	private static CoreEntry entry;
	private static bool installed;
	private static bool initialized;

	public static void UseStandardProjection()
	{
		OfflineRuntime.StandardProjection = true;
		Debug.Log((object)"[thojyy.cc] offline projection: standard Unity centre");
	}

	public static void UseNativeProjection()
	{
		OfflineRuntime.StandardProjection = false;
		Debug.Log((object)"[thojyy.cc] offline projection: native fallback 1.18/0.61");
	}

	private static void ConfigureProjectionMode()
	{
		// Usable default: standard centred Unity projection. Native parity is opt-in because the
		// recovered native seal always resolves to A=1.18/B=0.61 and puts the centre off-centre.
		OfflineRuntime.StandardProjection = true;
		try
		{
			string dir = Environment.GetEnvironmentVariable("THOJYY_OFFLINE_DIR");
			if (!string.IsNullOrEmpty(dir))
			{
				if (System.IO.File.Exists(System.IO.Path.Combine(dir, "native_projection.txt")))
				{
					OfflineRuntime.StandardProjection = false;
				}
				else if (System.IO.File.Exists(System.IO.Path.Combine(dir, "standard_projection.txt")))
				{
					OfflineRuntime.StandardProjection = true;
				}
			}
		}
		catch
		{
		}
		Debug.Log((object)("[thojyy.cc] projection mode: " + (OfflineRuntime.StandardProjection ? "standard Unity centre" : "native parity 1.18/0.61")));
	}

	public static void Install()
	{
		if (installed)
		{
			return;
		}
		installed = true;
		ConfigureProjectionMode();
		NativeSecurity.EnableOfflineSession();
		Camera.onPreCull += OnPreCull;
		Debug.Log((object)"[thojyy.cc] offline bootstrap installed");
	}

	public static void Initialize()
	{
		if (initialized)
		{
			return;
		}
		initialized = true;
		NativeSecurity.EnableOfflineSession();
		entry = new CoreEntry();
		entry.initialize();
		try
		{
			Debug.Log((object)("[thojyy.cc] offline assets: " + EmbeddedAssetStore.EmbeddedResourceCount));
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
		try
		{
			Debug.Log((object)("[thojyy.cc] " + OfflineSelfTest.Run()));
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static void Shutdown()
	{
		if (entry != null)
		{
			entry.shutdown();
			entry = null;
		}
		initialized = false;
		installed = false;
		Camera.onPreCull -= OnPreCull;
	}

	private static void OnPreCull(Camera camera)
	{
		try
		{
			Initialize();
			RunProjectionSelfTest(camera);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
		finally
		{
			Camera.onPreCull -= OnPreCull;
		}
	}

	private static bool projectionTested;
	private static void RunProjectionSelfTest(Camera camera)
	{
		if (projectionTested || (Object)(object)camera == (Object)null)
		{
			return;
		}
		projectionTested = true;
		try
		{
			Vector3 world = camera.transform.position + camera.transform.forward * 10f;
			if (GraphicsDraw.WorldToScreen(camera, world, out Vector2 ours))
			{
				Vector3 unity = camera.WorldToScreenPoint(world);
				Vector2 expected = new Vector2(unity.x, (float)Screen.height - unity.y);
				Vector2 delta = ours - expected;
				Debug.Log((object)("[thojyy.cc] projection self-test mode=" + (OfflineRuntime.StandardProjection ? "standard" : "native") + " ours=" + ours + " unity=" + expected + " delta=" + delta));
			}
			else
			{
				Debug.Log((object)"[thojyy.cc] projection self-test returned false");
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}
}
