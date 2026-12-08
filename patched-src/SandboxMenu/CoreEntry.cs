using SDG.Framework.Modules;
using UnityEngine;

namespace SandboxMenu;

public class CoreEntry : IModuleNexus
{
	private static GameObject menuObject;

	private bool menuCreated;

	public static bool AuthorizeBoot(ulong bootHashA, ulong bootHashB)
	{
		return (bool)NativeVmDispatcher.InvokeEntry(-307009099, new object[2] { bootHashA, bootHashB }, typeof(bool).TypeHandle);
	}

	public static bool BindServerSession(string sessionToken)
	{
		return (bool)NativeVmDispatcher.InvokeEntry(-307009100, new object[1] { sessionToken }, typeof(bool).TypeHandle);
	}

	public unsafe void initialize()
	{
		if (((delegate*<ulong>)(&NativeSecurity.TickSession))() != 0L)
		{
			if ((Object)(object)menuObject != (Object)null || (Object)(object)MenuGui.Instance != (Object)null || (Object)(object)GameObject.Find("thojyy.cc") != (Object)null)
			{
				Debug.Log((object)"[thojyy.cc] Duplicate module initialize ignored (singleton already active).");
				return;
			}
			menuObject = new GameObject("thojyy.cc");
			Object.DontDestroyOnLoad((Object)(object)menuObject);
			menuObject.AddComponent<MenuGui>();
			menuCreated = true;
			Debug.Log((object)"[thojyy.cc] v13.5 initialized. Press F2 to toggle menu.");
		}
	}

	public unsafe void shutdown()
	{
		((delegate*<void>)(&NativeSecurity.EndSession))();
		if (menuCreated && (Object)(object)menuObject != (Object)null)
		{
			Object.Destroy((Object)(object)menuObject);
			menuObject = null;
		}
		menuCreated = false;
	}
}
