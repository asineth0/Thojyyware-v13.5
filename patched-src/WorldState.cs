using SDG.Unturned;
using UnityEngine;

public static class WorldState
{
	public static bool IsExternalMultiplayer
	{
		get
		{
			if (!Provider.isConnected)
			{
				return false;
			}
			return !Provider.isServer;
		}
	}

	public static bool CanUseMenuUi => true;

	public static bool InWorld
	{
		get
		{
			if (!Provider.isConnected || !Level.isLoaded)
			{
				return false;
			}
			return (Object)(object)Player.LocalPlayer != (Object)null;
		}
	}

	public static bool InSingleplayerWorld
	{
		get
		{
			if (Provider.isConnected && Provider.isServer && Level.isLoaded)
			{
				return (Object)(object)Player.LocalPlayer != (Object)null;
			}
			return false;
		}
	}
}
