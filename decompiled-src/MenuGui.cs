using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class MenuGui : MonoBehaviour
{
	private struct MenuTab(string P_0, Func<Texture2D> P_1)
	{
		public string Title = P_0;

		public Func<Texture2D> Icon = P_1;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class T0021
	{
		public static readonly T0021 _003C_003E9 = new T0021();

		public static Action _003C_003E9__206_1;

		internal void M0196()
		{
			TacticalSensors.M2188();
		}

		internal Texture2D M0197()
		{
			return M0075("aim", UiTextureLibrary.F0062);
		}

		internal Texture2D M0198()
		{
			return M0075("eye", UiTextureLibrary.F0059);
		}

		internal Texture2D M0199()
		{
			return M0075("layers", UiTextureLibrary.F0060);
		}

		internal Texture2D M0200()
		{
			return M0075("globe", UiTextureLibrary.F0065);
		}

		internal Texture2D M0201()
		{
			return M0075("shield", UiTextureLibrary.F0063);
		}

		internal Texture2D M0202()
		{
			return M0075("palette", UiTextureLibrary.F0074);
		}

		internal Texture2D M0203()
		{
			return M0075("radar", UiTextureLibrary.F0066);
		}

		internal Texture2D M0204()
		{
			return M0075("sliders", UiTextureLibrary.F0070);
		}
	}

	[CompilerGenerated]
	private sealed class T0022
	{
		public string F0230;

		internal bool M0205(string P_0)
		{
			return string.Equals(P_0, F0230, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class T0023
	{
		public MenuGui F0231;

		public bool F0232;

		internal void M0206()
		{
			F0231.searchQuery = "";
			F0231.savedResultsOnly = false;
			F0231.scrollPosition = 0f;
			F0231.scrollTarget = 0f;
		}

		internal void M0207()
		{
			F0231.savedResultsOnly = !F0232;
			F0231.scrollPosition = 0f;
			F0231.scrollTarget = 0f;
		}
	}

	[CompilerGenerated]
	private sealed class T0024
	{
		public MenuGui F0233;

		public UiLayout F0234;

		internal void M0208()
		{
			F0233.targetSelector.ClearPinsAndIgnores();
			F0233.Notify("Cleared target pins");
		}

		internal void M0209()
		{
			F0233.combatFeedback.PreviewSound(F0233.config.HitSoundIndex, F0233.config.HitSoundVolume, F0233.config.HitSoundPitch);
		}

		internal void M0210()
		{
			F0233.combatFeedback.PreviewSound(F0233.config.KillSoundIndex, F0233.config.KillSoundVolume, F0233.config.KillSoundPitch);
		}

		internal void M0211()
		{
			F0233.combatFeedback.ReloadSounds();
			F0233.Notify($"Loaded {F0233.combatFeedback.SoundCount} sounds");
		}

		internal void M0212()
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)Player.LocalPlayer != (Object)null)
			{
				Transform transform = ((Component)Player.LocalPlayer).transform;
				F0233.combatFeedback.PreviewHitFx(transform.position + transform.forward * 4f + Vector3.up * 0.2f);
			}
			else
			{
				F0233.Notify("Enter Singleplayer to preview 3D FX");
			}
		}

		internal void M0213()
		{
			F0233.combatFeedback.ClearFx();
		}

		internal void M0214()
		{
			F0233.combatFeedback.ReloadAnnouncer();
			F0233.Notify($"Announcer clips: {F0233.combatFeedback.AnnouncerCustomCount}");
		}

		internal void M0215()
		{
			F0233.config.StatTrakTotalKills = 0;
			F0233.Notify("StatTrak reset");
		}

		internal void M0216()
		{
			F0233.weaponCharm.M2357();
		}

		internal void M0217()
		{
			F0233.weaponTools.AddDefaultMagazine(5);
		}

		internal void M0218()
		{
			F0233.weaponTools.EquipAttachment(F0233.weaponTools.F2287, 0);
		}

		internal void M0219(int P_0, Rect P_1)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected I4, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			ItemCaliberAsset val = F0233.weaponTools.CompatibleAttachments[P_0];
			Color value = PlayerInfoEsp.rarityColors[Mathf.Clamp((int)((ItemAsset)val).rarity, 0, PlayerInfoEsp.rarityColors.Length - 1)];
			if (F0234.ListItem(P_1, ((ItemAsset)val).itemName, "#" + ((Asset)val).id, value))
			{
				F0233.weaponTools.EquipAttachment(F0233.weaponTools.F2287, ((Asset)val).id);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0025
	{
		public IReadOnlyList<AimTargeting.T0161> F0235;

		public T0024 F0236;

		internal void M0220(int P_0, Rect P_1)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			AimTargeting.T0161 t = F0235[P_0];
			bool flag = UiTheme.F0397 && P_1.Contains(Event.current.mousePosition);
			if (t.IsCurrentLock || t.IsPinned)
			{
				UiTheme.DrawStyleRect(P_1, UiTheme.F0357);
			}
			else if (flag)
			{
				UiTheme.DrawStyleRect(P_1, UiTheme.F0359);
			}
			Color val;
			if (t.IsPinned)
			{
				val = UiTheme.F0345;
			}
			else if (t.IsIgnored)
			{
				val = UiTheme.F0346;
			}
			else if (t.IsCurrentLock)
			{
				val = UiTheme.F0324;
			}
			else
			{
				val = (t.Visible ? UiTheme.F0343 : UiTheme.F0340);
			}
			UiTheme.DrawDot(new Rect(P_1.x + 8f, P_1.y + (P_1.height - 6f) * 0.5f, 6f, 6f), val);
			Rect val2 = UiTheme.PixelRect(P_1.xMax - 46f, P_1.y + 3f, 42f, P_1.height - 6f);
			Rect val3 = UiTheme.PixelRect(val2.x - 52f, P_1.y + 3f, 48f, P_1.height - 6f);
			Rect val4 = UiTheme.PixelRect(val3.x - 68f - 4f, P_1.y, 68f, P_1.height);
			Color val5;
			if (t.IsIgnored)
			{
				val5 = UiTheme.F0340;
			}
			else
			{
				val5 = (t.IsCurrentLock ? UiTheme.F0337 : UiTheme.F0338);
			}
			GUIStyle val6 = ((t.IsCurrentLock || t.IsPinned) ? UiTheme.F0380 : UiTheme.F0379);
			UiTheme.DrawText(UiTheme.PixelRect(P_1.x + 19f, P_1.y, Mathf.Max(20f, val4.x - (P_1.x + 21f)), P_1.height), t.Name, val6, val5);
			string text = $"{Mathf.RoundToInt(t.DistanceM)}m  {Mathf.RoundToInt(t.HpRatio * 100f)}%";
			UiTheme.DrawText(val4, text, UiTheme.F0386, t.IsIgnored ? UiTheme.F0340 : UiTheme.F0339);
			if (UiTheme.Button(val3, t.IsPinned ? "Unpin" : "Pin", t.IsPinned ? 1 : 0))
			{
				F0236.F0233.targetSelector.TogglePin(t.InstanceId);
			}
			if (UiTheme.Button(val2, t.IsIgnored ? "Use" : "Skip", t.IsIgnored ? 2 : 0))
			{
				F0236.F0233.targetSelector.ToggleIgnore(t.InstanceId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0026
	{
		public string[] F0237;

		public T0024 F0238;

		internal void M0221(int P_0, Rect P_1)
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			bool flag = F0238.F0233.config.HitSoundEnabled && P_0 == F0238.F0233.config.HitSoundIndex;
			bool flag2 = F0238.F0233.config.KillSoundEnabled && P_0 == F0238.F0233.config.KillSoundIndex;
			string text;
			if (flag & flag2)
			{
				text = "Hit+Kill";
			}
			else if (flag)
			{
				text = "Hit";
			}
			else
			{
				text = (flag2 ? "Kill" : null);
			}
			bool flag3 = (F0238.F0233.soundPickerTarget == 0 && P_0 == F0238.F0233.config.HitSoundIndex) || (F0238.F0233.soundPickerTarget == 1 && P_0 == F0238.F0233.config.KillSoundIndex);
			Nullable val;
			if (flag2)
			{
				val = Color32.op_Implicit(UiTheme.F0322[4].Color);
			}
			else
			{
				val = (flag ? new Nullable(UiTheme.F0324) : ((Nullable)null));
			}
			if (F0238.F0234.ListItem(P_1, F0237[P_0], text, val, flag3))
			{
				if (F0238.F0233.soundPickerTarget == 0)
				{
					F0238.F0233.config.HitSoundIndex = P_0;
					F0238.F0233.config.HitSoundEnabled = true;
					F0238.F0233.combatFeedback.PreviewSound(P_0, F0238.F0233.config.HitSoundVolume, F0238.F0233.config.HitSoundPitch);
				}
				else
				{
					F0238.F0233.config.KillSoundIndex = P_0;
					F0238.F0233.config.KillSoundEnabled = true;
					F0238.F0233.combatFeedback.PreviewSound(P_0, F0238.F0233.config.KillSoundVolume, F0238.F0233.config.KillSoundPitch);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0027
	{
		public MenuGui F0239;

		public int F0240;

		public UiLayout F0241;

		public string F0242;

		internal void M0222()
		{
			F0239.cameraTools.TogglePerspective();
		}

		internal void M0223()
		{
			for (int i = 0; i < 8; i++)
			{
				F0239.config.ChamsEnabled[i] = false;
			}
			F0239.chamsEngine.DisableAllChams();
			F0239.config.SyncChamsMaster();
			F0239.Notify("Chams disabled");
		}

		internal void M0224()
		{
			F0239.chamsEngine.ReloadCustomSkins();
			F0239.Notify($"CustomSkins reloaded ({F0239.chamsEngine.CustomSkinCount})");
		}

		internal void M0225()
		{
			F0239.cameraTools.TogglePerspective();
		}

		internal void M0226()
		{
			F0239.chamsSubTab = 1;
			F0239.scrollPosition = 0f;
			F0239.scrollTarget = 0f;
		}

		internal void M0227()
		{
			F0239.chamsEngine.ApplyChannelPreset(F0239.config, F0240, F0239.config.ChamsMode[F0240]);
			F0239.Notify(F0239.chamsEngine.F0675, "Chams", 1);
		}

		internal void M0228(int P_0, Rect P_1)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			ChamsRenderer.T0079 t = F0239.chamsEngine.F0678[P_0];
			bool flag = string.Equals(F0239.config.ChamsTextureName[F0240], t.Key, StringComparison.OrdinalIgnoreCase);
			Texture2D val = EmbeddedAssetStore.LoadChamTexture(t.Key);
			if (F0241.ListItemDetailed(P_1, t.DisplayName, flag ? "Active" : null, val, null, flag, 22f))
			{
				F0239.config.ChamsTextureName[F0240] = t.Key;
				bool flag2 = !string.IsNullOrEmpty(F0239.config.ChamsFxOverlayName[F0240]) && !string.Equals(F0239.config.ChamsFxOverlayName[F0240], "None", StringComparison.OrdinalIgnoreCase);
				if (F0239.config.ChamsMode[F0240] != 6 && F0239.config.ChamsMode[F0240] != 7 && F0239.config.ChamsMode[F0240] != 9)
				{
					ref int reference = ref F0239.config.ChamsMode[F0240];
					int num;
					if (flag2)
					{
						num = 9;
					}
					else
					{
						num = ((F0240 == 0) ? 7 : 6);
					}
					reference = num;
				}
				F0239.chamsEngine.RebuildChannel(F0240, true);
				F0239.Notify(F0242 + ": " + t.DisplayName);
			}
		}

		internal void M0229()
		{
			F0239.cameraTools.TogglePerspective();
		}

		internal void M0230()
		{
			F0239.config.ChamsFxOverlayName[F0240] = "None";
			if (F0239.config.ChamsMode[F0240] == 9)
			{
				F0239.config.ChamsMode[F0240] = ((F0240 == 0) ? 7 : 6);
			}
			F0239.Notify(F0242 + ": FX cleared");
		}

		internal void M0231(int P_0, Rect P_1)
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			string text = F0239.chamsEngine.FxOverlayNames[P_0];
			bool flag = string.Equals(F0239.config.ChamsFxOverlayName[F0240], text, StringComparison.OrdinalIgnoreCase);
			Texture2D val = (string.Equals(text, "None", StringComparison.OrdinalIgnoreCase) ? null : EmbeddedAssetStore.LoadChamTexture(text));
			string text2 = (string.Equals(text, "None", StringComparison.OrdinalIgnoreCase) ? "None" : ChamsRenderer.FormatSkinName(text));
			if (F0241.ListItemDetailed(P_1, text2, flag ? "Active" : null, val, null, flag, 22f))
			{
				F0239.config.ChamsFxOverlayName[F0240] = text;
				if (!string.Equals(text, "None", StringComparison.OrdinalIgnoreCase))
				{
					F0239.config.ChamsMode[F0240] = 9;
					F0239.chamsEngine.RebuildChannel(F0240, true);
				}
				else if (F0239.config.ChamsMode[F0240] == 9)
				{
					F0239.config.ChamsMode[F0240] = ((F0240 == 0) ? 7 : 6);
				}
				F0239.Notify(F0242 + " FX: " + text2);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0028
	{
		public MenuGui F0243;

		public UiLayout F0244;

		internal void M0232()
		{
			F0243.panoramaLibrary.RefreshPanoramas();
			F0243.Notify($"Found {F0243.panoramaLibrary.AvailablePanoramas.Count} panoramas", "World");
		}

		internal void M0233()
		{
			F0243.config.WorldVisualTimeOverride = true;
			F0243.config.WorldVisualTime = 0.04f;
		}

		internal void M0234()
		{
			F0243.config.WorldVisualTimeOverride = true;
			F0243.config.WorldVisualTime = 0.24f;
		}

		internal void M0235()
		{
			F0243.config.WorldVisualTimeOverride = true;
			F0243.config.WorldVisualTime = 0.43f;
		}

		internal void M0236()
		{
			F0243.config.WorldVisualTimeOverride = true;
			F0243.config.WorldVisualTime = 0.74f;
		}

		internal void M0237()
		{
			F0243.skyboxController.SelectSkybox(0);
		}

		internal void M0238()
		{
			F0243.skyboxController.SelectSkybox(1);
		}

		internal void M0239()
		{
			F0243.skyboxController.SelectSkybox(2);
		}

		internal void M0240()
		{
			F0243.skyboxController.SelectSkybox(3);
		}

		internal void M0241()
		{
			F0243.skyboxController.SelectSkybox(-1);
		}

		internal void M0242(int P_0, Rect P_1)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			string text = F0243.panoramaLibrary.AvailablePanoramas[P_0];
			bool flag = F0243.config.PanoramaSkybox && string.Equals(F0243.config.PanoramaName, text, StringComparison.OrdinalIgnoreCase);
			if (F0244.ListItem(P_1, text, flag ? "Selected" : null, null, flag))
			{
				F0243.config.PanoramaName = text;
				F0243.config.PanoramaSkybox = true;
				F0243.config.CustomSkybox = false;
				F0243.config.CustomGradSky = false;
				F0243.Notify("Panorama: " + text, "World", 1);
			}
		}

		internal void M0243(int P_0, Rect P_1)
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			WeatherSkybox.T0234 t = F0243.skyboxController.Skyboxes[P_0];
			bool flag = F0243.config.CustomSkybox && !F0243.config.CustomGradSky && string.Equals(F0243.config.SkyboxName, t.Key, StringComparison.OrdinalIgnoreCase);
			Texture2D val = EmbeddedAssetStore.M0012(t.Key);
			if (F0244.ListItemDetailed(P_1, t.DisplayName, flag ? "Selected" : null, val, null, flag, 30f))
			{
				F0243.config.SkyboxName = t.Key;
				F0243.config.CustomGradSky = false;
				F0243.config.CustomSkybox = true;
				F0243.config.PanoramaSkybox = false;
				F0243.Notify("Skybox: " + t.DisplayName, "World", 1);
			}
		}

		internal void M0244()
		{
			F0243.panoramaLibrary.M2501();
		}

		internal void M0245()
		{
			F0243.panoramaLibrary.M2575();
		}

		internal void M0246()
		{
			F0243.F0214 = 0.04f;
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2710(F0243.F0214);
			}
		}

		internal void M0247()
		{
			F0243.F0214 = 0.22f;
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2710(F0243.F0214);
			}
		}

		internal void M0248()
		{
			F0243.F0214 = 0.43f;
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2710(F0243.F0214);
			}
		}

		internal void M0249()
		{
			F0243.F0214 = 0.72f;
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2710(F0243.F0214);
			}
		}

		internal void M0250()
		{
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2712();
			}
		}

		internal void M0251()
		{
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2714();
			}
		}

		internal void M0252()
		{
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2715();
			}
		}

		internal void M0253()
		{
			if (WorldState.InSingleplayerWorld)
			{
				F0243.skyboxController.M2716();
			}
		}

		internal void M0254(int P_0, Rect P_1)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			WeatherAssetBase val = F0243.skyboxController.Weathers[P_0];
			if (F0244.ListItem(P_1, ((Asset)val).FriendlyName))
			{
				F0243.skyboxController.M2717(val);
			}
		}

		internal void M0255()
		{
			F0243.skyboxController.OrbitalStrike();
		}

		internal void M0256()
		{
			F0243.skyboxController.MeteorCarpet();
		}

		internal void M0257()
		{
			F0243.skyboxController.ShockwavePulse(F0243.config.StrikeRadius);
		}

		internal void M0258()
		{
			F0243.skyboxController.SpawnAirdropCarpet();
		}

		internal void M0259()
		{
			F0243.skyboxController.M2719();
		}

		internal void M0260()
		{
			F0243.skyboxController.M2718();
		}

		internal void M0261()
		{
			F0243.skyboxController.M2725(F0243.config.BaseRadius);
		}

		internal void M0262()
		{
			F0243.skyboxController.M2726(F0243.config.BaseRadius);
		}

		internal void M0263()
		{
			F0243.skyboxController.M2727(F0243.config.BaseRadius, true);
		}

		internal void M0264()
		{
			F0243.skyboxController.M2727(F0243.config.BaseRadius, false);
		}

		internal void M0265()
		{
			F0243.skyboxController.M2728(F0243.config.BaseRadius);
		}

		internal void M0266()
		{
			F0243.skyboxController.M2731();
		}

		internal void M0267()
		{
			F0243.skyboxController.M2732(F0243.config.BaseRadius);
		}

		internal void M0268()
		{
			F0243.skyboxController.M2724(F0243.config.BaseRadius);
		}

		internal void M0269()
		{
			F0243.skyboxController.M2730();
		}

		internal void M0270()
		{
			F0243.worldColorizer.M2457();
			F0243.Notify("World materials rescanned", "World", 1);
		}

		internal void M0271()
		{
			F0243.worldColorizer.ResetAll(F0243.config);
			F0243.Notify("Reset world colors", "World", 2);
		}

		internal void M0272()
		{
			F0243.skyboxController.M2679(0);
		}

		internal void M0273()
		{
			F0243.skyboxController.M2679(1);
		}

		internal void M0274()
		{
			F0243.skyboxController.M2679(2);
		}

		internal void M0275()
		{
			F0243.skyboxController.M2679(6);
		}

		internal void M0276()
		{
			F0243.config.SetAllScreenCleaners(true);
			F0243.config.NoScopeOverlay = true;
			F0243.config.NoCameraShake = true;
			F0243.Notify("Enabled all screen cleaners", "World", 1);
		}

		internal void M0277()
		{
			F0243.config.SetAllScreenCleaners(false);
			F0243.config.NoScopeOverlay = false;
			F0243.config.NoCameraShake = false;
			F0243.Notify("Restored screen overlays", "World", 2);
		}
	}

	[CompilerGenerated]
	private sealed class T0029
	{
		public bool F0245;

		public MenuGui F0246;

		public IReadOnlyList<(string name, Vector3 pos)> F0247;

		public Vector3 F0248;

		public UiLayout F0249;

		public bool F0250;

		internal void M0278()
		{
			if (F0245)
			{
				F0246.worldMapOverlay.M1528();
			}
		}

		internal void M0279()
		{
			F0246.worldMapOverlay.M1527();
		}

		internal void M0280(int P_0, Rect P_1)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			(string name, Vector3 pos) tuple = F0247[P_0];
			string item = tuple.name;
			Vector3 item2 = tuple.pos;
			int num = Mathf.RoundToInt(Vector3.Distance(F0248, item2));
			if (F0249.ListItem(P_1, item, num + "m", UiTheme.F0345))
			{
				if (F0250)
				{
					F0246.worldMapOverlay.M1529(item2);
				}
				else
				{
					F0246.teleportTools.M2222(item, item2);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0030
	{
		public List<AdminWatcher.T0146> F0251;

		public MenuGui F0252;

		public UiLayout F0253;

		public AdminWatcher.T0146 F0254;

		internal void M0281(int P_0, Rect P_1)
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			AdminWatcher.T0146 t = F0251[P_0];
			bool flag = F0252.F0171 != 0L && t.SteamId == F0252.F0171;
			Color value;
			if (t.IsVanished)
			{
				value = UiTheme.F0346;
			}
			else if (t.IsAdmin)
			{
				value = UiTheme.F0345;
			}
			else if (t.Relation == 1)
			{
				value = UiTheme.F0343;
			}
			else if (t.SameGroup)
			{
				value = new Color(0.24f, 0.78f, 0.98f);
			}
			else
			{
				value = ((t.Relation == 2) ? UiTheme.F0344 : UiTheme.F0340);
			}
			string text = "";
			if (t.IsVanished)
			{
				text += "[VAN] ";
			}
			else if (t.IsAdmin)
			{
				text += "[ADM] ";
			}
			if (t.Relation == 1)
			{
				text += "[FR] ";
			}
			else if (t.SameGroup)
			{
				text += "[GRP] ";
			}
			else if (t.Relation == 2)
			{
				text += "[KOS] ";
			}
			if (t.IsSelf)
			{
				text += "[YOU] ";
			}
			string text2;
			if (t.IsSelf)
			{
				text2 = "Self";
			}
			else if (t.IsDead)
			{
				text2 = "Dead";
			}
			else if (t.IsVanished)
			{
				text2 = "Vanish?";
			}
			else if (t.IsCulled)
			{
				text2 = "Culled";
			}
			else
			{
				text2 = ((t.DistanceM >= 0f) ? $"{t.DistanceM:0}m" : "-");
			}
			if (F0253.ListItem(P_1, text + t.CharacterName, text2, value, flag))
			{
				F0252.F0171 = t.SteamId;
			}
		}

		internal void M0282()
		{
			F0252.config.SetRelation(F0254.SteamId, F0254.CharacterName, 1);
			F0252.config.Save();
			F0252.playerIntel?.M1618();
			F0252.Notify("Marked Friend: " + F0254.CharacterName, "Players", 1);
		}

		internal void M0283()
		{
			F0252.config.SetRelation(F0254.SteamId, F0254.CharacterName, 2);
			F0252.config.Save();
			F0252.playerIntel?.M1618();
			F0252.Notify("Marked KOS: " + F0254.CharacterName, "Players", 2);
		}

		internal void M0284()
		{
			F0252.config.SetRelation(F0254.SteamId, F0254.CharacterName, 0);
			F0252.config.Save();
			F0252.playerIntel?.M1618();
			F0252.Notify("Cleared relation: " + F0254.CharacterName, "Players");
		}

		internal void M0285()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			if (F0254.IsCulled || (Object)(object)F0254.PlayerRef == (Object)null)
			{
				F0252.Notify("Player position is currently culled", "Map", 2);
				return;
			}
			F0252.F0173 = F0254.SteamId;
			F0252.worldMapOverlay.M1529(F0254.Position);
			F0252.toolsSubTab = 0;
			F0252.toolsMapMode = 0;
			F0252.Notify("Following " + F0254.CharacterName + " on map", "Map", 1);
		}

		internal void M0286()
		{
			F0252.Notify(AdminWatcher.M1623(F0254.SteamId), "Steam", 1);
		}

		internal void M0287()
		{
			F0252.Notify(AdminWatcher.M1624(F0254.SteamId), "Steam", 1);
		}

		internal void M0288()
		{
			F0252.playerIntel.M1622();
			F0252.Notify("Spectate ended");
		}

		internal void M0289()
		{
			F0252.AddRelationBySteamId(1);
		}

		internal void M0290()
		{
			F0252.AddRelationBySteamId(2);
		}

		internal void M0291()
		{
			F0252.config.ClearRelations();
			F0252.config.Save();
			F0252.playerIntel?.M1618();
			F0252.Notify("Cleared saved Friends/KOS");
		}

		internal void M0292(int P_0, Rect P_1)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			CheatConfig.T0050 t = F0252.config.PlayerRelations[P_0];
			Color value = ((t.Kind == 1) ? UiTheme.F0343 : UiTheme.F0344);
			string text = ((t.Kind == 1) ? "FRIEND (Click=Del)" : "KOS (Click=Del)");
			if (F0253.ListItem(P_1, $"{t.Name} ({t.SteamId})", text, value))
			{
				F0252.config.SetRelation(t.SteamId, t.Name, 0);
				F0252.config.Save();
				F0252.playerIntel?.M1618();
				F0252.Notify("Removed " + t.Name, "Players");
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0031
	{
		public IReadOnlyList<AdminWatcher.T0146> F0255;

		public T0030 F0256;

		internal void M0293(int P_0, Rect P_1)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			AdminWatcher.T0146 t = F0255[P_0];
			string text;
			if (t.IsVanished)
			{
				text = "Vanish/OOB";
			}
			else
			{
				text = (((int)t.AdminFlags != 0) ? ((object)t.AdminFlags/*cast due to constrained. prefix*/).ToString() : "Admin");
			}
			if (F0256.F0253.ListItem(P_1, t.CharacterName, text, t.IsVanished ? UiTheme.F0346 : UiTheme.F0345, t.SteamId == F0256.F0252.F0171))
			{
				F0256.F0252.F0171 = t.SteamId;
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0032
	{
		public bool F0257;

		public T0030 F0258;

		internal void M0294()
		{
			if (F0258.F0252.playerIntel != null)
			{
				if (F0257)
				{
					F0258.F0252.playerIntel.M1622();
					F0258.F0252.Notify("Spectate stopped", "Players", 1);
				}
				else
				{
					F0258.F0252.playerIntel.M1621(F0258.F0254.SteamId);
					F0258.F0252.Notify(F0258.F0252.playerIntel.LastMessage, "Players", F0258.F0252.playerIntel.IsSpectating ? 1 : 2);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0033
	{
		public MenuGui F0259;

		public Vector3 F0260;

		public UiLayout F0261;

		internal void M0295()
		{
			F0259.teleportTools.TeleportToCrosshair();
		}

		internal void M0296()
		{
			F0259.teleportTools.TeleportToMapMarker();
		}

		internal void M0297()
		{
			F0259.teleportTools.TeleportToClaimedBed();
		}

		internal void M0298()
		{
			F0259.teleportTools.M2229();
		}

		internal void M0299()
		{
			F0259.teleportTools.M2230();
		}

		internal void M0300()
		{
			F0259.teleportTools.M2231();
		}

		internal void M0301()
		{
			F0259.teleportTools.M2225(10f);
		}

		internal void M0302()
		{
			F0259.teleportTools.M2226(25f);
		}

		internal void M0303()
		{
			F0259.teleportTools.TeleportToGround();
		}

		internal void M0304(int P_0, Rect P_1)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			Rect val = UiTheme.PixelRect(P_1.x + 2f, P_1.y + 2f, 124f, 24f);
			F0259.config.SavedPositionNames[P_0] = GUI.TextField(val, F0259.config.SavedPositionNames[P_0] ?? "", 22, UiTheme.F0374);
			Rect val2 = UiTheme.PixelRect(P_1.xMax - 42f, P_1.y + 2f, 40f, 24f);
			Rect val3 = UiTheme.PixelRect(val2.x - 52f, P_1.y + 2f, 48f, 24f);
			string text = (F0259.config.SavedPositionUsed[P_0] ? $"{F0259.config.SavedPositions[P_0].x:0}, {F0259.config.SavedPositions[P_0].z:0}" : "Empty");
			UiTheme.DrawText(UiTheme.PixelRect(val.xMax + 7f, P_1.y, val3.x - val.xMax - 12f, P_1.height), text, UiTheme.F0385, UiTheme.F0339);
			if (UiTheme.Button(val3, "Save"))
			{
				F0259.teleportTools.TeleportToWaypoint(P_0);
			}
			if (UiTheme.Button(val2, "Go", F0259.config.SavedPositionUsed[P_0] ? 1 : 0))
			{
				F0259.teleportTools.M2235(P_0);
			}
		}

		internal void M0305(int P_0, Rect P_1)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			(string name, Vector3 pos) tuple = F0259.F0178[P_0];
			string item = tuple.name;
			Vector3 item2 = tuple.pos;
			int num = Mathf.RoundToInt(Vector3.Distance(F0260, item2));
			if (F0261.ListItem(P_1, item, num + "m", UiTheme.F0345))
			{
				F0259.teleportTools.M2222(item, item2);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0034
	{
		public MenuGui F0262;

		public UiLayout F0263;

		internal void M0306()
		{
			F0262.skyboxController.M2720(F0262.config.KillRadius);
		}

		internal void M0307()
		{
			F0262.zombieTools.LureZombies(F0262.config.KillRadius);
		}

		internal void M0308()
		{
			F0262.zombieTools.ForceLoot(F0262.config.KillRadius);
		}

		internal void M0309()
		{
			F0262.skyboxController.M2721();
		}

		internal void M0310()
		{
			F0262.zombieTools.SummonZombie();
		}

		internal void M0311()
		{
			F0262.zombieTools.MutateNearby(F0262.config.KillRadius);
		}

		internal void M0312(int P_0, Rect P_1)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			bool flag = F0262.zombieTools.selectedIndex == P_0;
			UiLayout uiLayout = F0263;
			string item = ZombieTools.ZombieSpecialities[P_0].name;
			string obj = (flag ? "Selected" : null);
			bool flag2 = flag;
			if (uiLayout.ListItem(P_1, item, obj, null, flag2))
			{
				F0262.zombieTools.selectedIndex = P_0;
			}
		}

		internal void M0313()
		{
			F0262.skyboxController.M2722(F0262.config.KillRadius);
		}

		internal void M0314()
		{
			F0262.skyboxController.M2723();
		}

		internal void M0315(int P_0, Rect P_1)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			AnimalAsset val = F0262.zombieTools.AnimalResults[P_0];
			if (F0263.ListItem(P_1, val.animalName, "#" + ((Asset)val).id, new Color(0.35f, 0.85f, 1f)))
			{
				F0262.zombieTools.SpawnAnimal(val);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0035
	{
		public MenuGui F0264;

		public UiLayout F0265;

		internal void M0316()
		{
			F0264.vehicleTools.M2302();
		}

		internal void M0317()
		{
			F0264.vehicleTools.M2299();
		}

		internal void M0318()
		{
			F0264.vehicleTools.M2300();
		}

		internal void M0319()
		{
			F0264.vehicleTools.FlipVehicle();
		}

		internal void M0320()
		{
			F0264.vehicleTools.M2303();
		}

		internal void M0321()
		{
			F0264.vehicleTools.RemoveUnoccupiedVehicles();
		}

		internal void M0322()
		{
			F0264.vehicleTools.EnterNearestVehicle();
		}

		internal void M0323(int P_0, Rect P_1)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			VehicleAsset val = F0264.vehicleTools.Results[P_0];
			if (F0265.ListItem(P_1, val.vehicleName, "#" + ((Asset)val).id, UiTheme.F0345))
			{
				F0264.vehicleTools.M2297((Asset)(object)val);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0036
	{
		public MenuGui F0266;

		public UiLayout F0267;

		internal void M0324()
		{
			F0266.config.SkinChangerEnabled = true;
			F0266.skinCatalog.M2150();
			F0266.Notify("Refreshed weapon skin");
		}

		internal void M0325()
		{
			F0266.config.SkinChangerEnabled = false;
			F0266.skinCatalog.M2136();
			F0266.Notify("Cleared all custom skins", "Skins", 2);
		}

		internal void M0326()
		{
			F0266.skinCatalog.M2134(F0266.clothingSlotIndex);
			F0266.Notify("Cleared " + SkinCatalog.F1691[F0266.clothingSlotIndex]);
		}

		internal void M0327()
		{
			for (int i = 0; i < 7; i++)
			{
				F0266.skinCatalog.M2134(i);
			}
			F0266.Notify("Cleared cosmetic outfit", "Skins", 2);
		}

		internal void M0328()
		{
			F0266.config.SkinChangerEnabled = true;
			F0266.skinCatalog.M2159();
			F0266.Notify("Updated vehicle skin");
		}

		internal void M0329()
		{
			F0266.config.SkinVehicleItemDefId = 0;
			F0266.config.SkinVehicleMythicId = 0;
			F0266.skinCatalog.M2159();
			F0266.config.Save();
			F0266.Notify("Restored vehicle appearance", "Skins", 2);
		}

		internal void M0330(int P_0, Rect P_1)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			SkinCatalog.T0170 t = F0266.skinCatalog.Filtered[P_0];
			Texture2D val = F0266.skinCatalog.M2128(t.F1789);
			if (F0267.ListItemDetailed(P_1, t.F1790, t.F1791, val, t.F1806, F0266.skinCatalog.F1713 == t.F1789, 24f))
			{
				F0266.skinCatalog.M2131(t.F1789);
			}
		}

		internal void M0331()
		{
			int num = 0;
			for (int i = 0; i < F0266.skinCatalog.F1714.Count; i++)
			{
				SkinCatalog.T0170 t = F0266.skinCatalog.F1714[i];
				if (t.F1802 && t.F1805)
				{
					F0266.skinCatalog.M2133(t);
					num++;
				}
			}
			F0266.Notify($"Equipped {num} bundle cosmetics", "Skins", 1);
		}

		internal void M0332(int P_0, Rect P_1)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			SkinCatalog.T0170 t = F0266.skinCatalog.F1714[P_0];
			Texture2D val = F0266.skinCatalog.M2128(t.F1789);
			string text = (t.F1805 ? t.F1791 : "Unloaded");
			if (F0267.ListItemDetailed(P_1, t.F1790, text, val, t.F1806, F0266.skinCatalog.F1712 == t.F1789, 24f))
			{
				F0266.Notify(F0266.skinCatalog.M2133(t), "Skins", 1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0037
	{
		public MenuGui F0268;

		public IReadOnlyList<SkinCatalog.T0171> F0269;

		public UiLayout F0270;

		internal void M0333(int P_0, Rect P_1)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = F0268.F0203[P_0];
			SkinCatalog.T0171 t = F0269[num];
			if (F0270.ListItem(P_1, t.F1808, (t.F1807 == 0) ? "Off" : null, (t.F1807 == 0) ? UiTheme.F0339 : UiTheme.F0324, F0268.skinCatalog.F1711 == num))
			{
				F0268.skinCatalog.F1711 = num;
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0038
	{
		public MenuGui F0271;

		public UiLayout F0272;

		internal void M0334(int P_0, Rect P_1)
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			SkinCatalog.T0170 t = F0271.skinCatalog.Filtered[P_0];
			Texture2D val = F0271.skinCatalog.M2128(t.F1789);
			string text;
			if (t.F1805)
			{
				text = ((!string.IsNullOrEmpty(t.F1795)) ? t.F1795 : ("#" + t.F1789));
			}
			else
			{
				text = "Unloaded #" + t.F1789;
			}
			if (F0272.ListItemDetailed(P_1, t.F1790, text, val, t.F1806, F0271.skinCatalog.F1712 == t.F1789, 24f))
			{
				F0271.Notify(F0271.skinCatalog.M2133(t), "Skins", 1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0039
	{
		public MenuGui F0273;

		public UiLayout F0274;

		internal void M0335()
		{
			F0273.itemSpawner.M1544();
		}

		internal void M0336()
		{
			F0273.itemSpawner.M1545();
		}

		internal void M0337()
		{
			F0273.itemSpawner.M1546();
		}

		internal void M0338()
		{
			F0273.itemSpawner.M1548(0);
		}

		internal void M0339()
		{
			F0273.itemSpawner.M1548(1);
		}

		internal void M0340()
		{
			F0273.itemSpawner.M1548(2);
		}

		internal void M0341()
		{
			F0273.itemSpawner.M1548(3);
		}

		internal void M0342()
		{
			F0273.itemSpawner.M1548(4);
		}

		internal void M0343(int P_0, Rect P_1)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected I4, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			ItemAsset val = F0273.itemSpawner.Results[P_0];
			Color value = PlayerInfoEsp.rarityColors[Mathf.Clamp((int)val.rarity, 0, PlayerInfoEsp.rarityColors.Length - 1)];
			if (F0274.ListItem(P_1, val.itemName, "#" + ((Asset)val).id, value))
			{
				F0273.itemSpawner.M1542(((Asset)val).id, F0273.itemSpawner.Amount);
			}
		}
	}

	[CompilerGenerated]
	private sealed class T0040
	{
		public MenuGui F0275;

		public UiLayout F0276;

		internal void M0344()
		{
			F0275.config.DisableAllFeatures();
			F0275.ApplyAllModules();
			F0275.config.Save();
			F0275.Notify("Disabled all features", "System", 2);
		}

		internal void M0345(int P_0, Rect P_1)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			EmbeddedAssetStore.T0002 t = EmbeddedAssetStore.LogoEntries[P_0];
			bool flag = P_0 == F0275.config.UiLogoIndex;
			Texture2D val = EmbeddedAssetStore.LoadLogo(P_0);
			if (F0276.ListItemDetailed(P_1, t.DisplayName, flag ? "Selected" : null, val, null, flag, 18f))
			{
				F0275.config.UiLogoIndex = P_0;
				F0275.config.Save();
			}
		}

		internal void M0346(int P_0, Rect P_1)
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			string text = F0275.profileNames[P_0];
			bool flag = P_0 == F0275.selectedProfileIndex;
			bool flag2 = string.Equals(text, F0275.config.ActiveProfileName, StringComparison.OrdinalIgnoreCase);
			UiLayout uiLayout = F0276;
			string obj = (flag2 ? "Active" : null);
			bool flag3 = flag;
			if (uiLayout.ListItem(P_1, text, obj, null, flag3))
			{
				F0275.selectedProfileIndex = P_0;
				F0275.selectedProfileName = text;
			}
		}

		internal void M0347()
		{
			if (F0275.selectedProfileIndex >= 0 && F0275.selectedProfileIndex < F0275.profileNames.Count)
			{
				string text = F0275.profileNames[F0275.selectedProfileIndex];
				if (F0275.config.LoadProfile(text))
				{
					F0275.ApplyAllModules();
					F0275.Notify("Loaded: " + text);
				}
			}
		}

		internal void M0348()
		{
			if (F0275.selectedProfileIndex >= 0 && F0275.selectedProfileIndex < F0275.profileNames.Count)
			{
				string text = F0275.profileNames[F0275.selectedProfileIndex];
				if (F0275.config.SaveProfile(text, out var text2))
				{
					F0275.F0181 = true;
					F0275.Notify("Saved: " + text2);
				}
			}
		}

		internal void M0349()
		{
			if (F0275.selectedProfileIndex >= 0 && F0275.selectedProfileIndex < F0275.profileNames.Count)
			{
				string text = F0275.profileNames[F0275.selectedProfileIndex];
				if (string.Equals(text, "Default", StringComparison.OrdinalIgnoreCase))
				{
					F0275.Notify("Default profile is protected");
				}
				else if (CheatConfig.DeleteProfile(text))
				{
					F0275.F0181 = true;
					F0275.Notify("Deleted: " + text);
				}
			}
		}

		internal void M0350()
		{
			string value = F0275.config.ExportProfileCode();
			F0275.Notify((!string.IsNullOrEmpty(value)) ? "Copied profile code" : "Export failed");
		}

		internal void M0351()
		{
			if (F0275.config.ImportProfileCode(out var text))
			{
				F0275.ApplyAllModules();
			}
			F0275.Notify(text);
		}

		internal void M0352()
		{
			if (F0275.config.RestoreBackup())
			{
				F0275.ApplyAllModules();
				F0275.Notify("Restored backup");
			}
			else
			{
				F0275.Notify("No backup found");
			}
		}

		internal void M0353()
		{
			F0275.config.AutoSpProfile = F0275.CycleProfileName(F0275.config.AutoSpProfile);
			F0275.config.Save();
		}

		internal void M0354()
		{
			F0275.config.AutoMpProfile = F0275.CycleProfileName(F0275.config.AutoMpProfile);
			F0275.config.Save();
		}

		internal void M0355()
		{
			F0275.config.ClearAllHotkeys();
			F0275.RebuildReservedHotkeys();
			F0275.config.Save();
			F0275.Notify("Shortcuts cleared");
		}
	}

	[CompilerGenerated]
	private sealed class T0041
	{
		public MenuGui F0277;

		public UiLayout F0278;

		internal void M0356()
		{
			F0277.antiSpyModule.TestScreenshot();
		}

		internal void M0357()
		{
			F0277.antiSpyModule.QueueCacheCapture();
		}

		internal void M0358()
		{
			F0277.antiSpyModule.ResetEventLog();
		}
	}

	[CompilerGenerated]
	private sealed class T0042
	{
		public IReadOnlyList<AntiSpySystem.T0067> F0279;

		public T0041 F0280;

		internal void M0359(int P_0, Rect P_1)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			AntiSpySystem.T0067 t = F0279[P_0];
			string text = ((t.DistanceMeters >= 0) ? $"{t.DistanceMeters}m" : "?") + (((int)t.Flags != 0) ? $" [{t.Flags}]" : "");
			F0280.F0278.ListItem(P_1, t.Name, text);
		}
	}

	[CompilerGenerated]
	private sealed class T0043
	{
		public IReadOnlyList<AntiSpySystem.T0068> F0281;

		public T0041 F0282;

		internal void M0360(int P_0, Rect P_1)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			AntiSpySystem.T0068 t = F0281[P_0];
			F0282.F0278.ListItem(P_1, "[" + t.Timestamp + "] " + t.Summary);
		}
	}

	[CompilerGenerated]
	private sealed class T0044
	{
		public MenuGui F0283;

		public UiLayout F0284;

		internal void M0361()
		{
			F0283.serverDiagnosticDumper.M2001(F0283.throughWallInteract);
		}

		internal void M0362()
		{
			F0283.serverDiagnosticDumper.M2002();
		}

		internal void M0363()
		{
			F0283.serverDiagnosticDumper.M2003();
		}
	}

	[CompilerGenerated]
	private sealed class T0045
	{
		public IReadOnlyList<string> F0285;

		public T0044 F0286;

		internal void M0364(int P_0, Rect P_1)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			F0286.F0284.ListItem(P_1, F0285[P_0]);
		}
	}

	private static readonly MenuTab[] F0078 = new MenuTab[8]
	{
		new MenuTab("Combat", () => M0075("aim", UiTextureLibrary.F0062)),
		new MenuTab("Visuals", () => M0075("eye", UiTextureLibrary.F0059)),
		new MenuTab("Chams", () => M0075("layers", UiTextureLibrary.F0060)),
		new MenuTab("World", () => M0075("globe", UiTextureLibrary.F0065)),
		new MenuTab("Player", () => M0075("shield", UiTextureLibrary.F0063)),
		new MenuTab("Skins", () => M0075("palette", UiTextureLibrary.F0074)),
		new MenuTab("Tools", () => M0075("radar", UiTextureLibrary.F0066)),
		new MenuTab("Settings", () => M0075("sliders", UiTextureLibrary.F0070))
	};

	private static readonly string[] F0079 = new string[3] { "Sidebar", "ClickGUI", "Compact" };

	private static readonly string[] F0080 = new string[3] { "Accent", "Rainbow", "Category" };

	private static readonly string[] F0081 = new string[2] { "Top Left", "Top Right" };

	private static readonly string[] F0082 = new string[7] { "All", "Com", "Unc", "Rare", "Epic", "Leg", "Myth" };

	private static readonly string[] F0083 = new string[6] { "Com", "Unc", "Rare", "Epic", "Leg", "Myth" };

	private static readonly string[] F0084 = new string[6] { "Full Box", "Corners", "Brackets", "HUD Frame", "3D Wire", "Rounded" };

	private static readonly string[] F0085 = new string[4] { "Modern Card", "Minimal", "Tactical HUD", "Compact" };

	private static readonly string[] F0086 = new string[5] { "Thin", "Beam", "Dashed", "Gradient", "Curve" };

	private static readonly string[] F0087 = new string[3] { "Bottom", "Center", "Top" };

	private static readonly string[] F0088 = new string[3] { "Entity", "Distance", "Chroma" };

	private static readonly string[] F0089 = new string[7] { "Laser", "Dual Core", "Lightning", "Plasma", "Dotted", "Rainbow", "Starlight" };

	private static readonly string[] F0090 = new string[7] { "All", "Guns", "Mods", "Meds", "Gear", "Food", "Build" };

	private static readonly string[] F0091 = new string[5] { "Sight", "Tactical", "Grip", "Barrel", "Mag" };

	private static readonly string[] F0092 = new string[3] { "White", "Green", "Amber" };

	private static readonly string[] F0093 = new string[3] { "Cross", "Dot", "Tactical" };

	private static readonly string[] F0094 = new string[4] { "Top Left", "Top Right", "Bot Left", "Bot Right" };

	private static readonly string[] F0095 = new string[3] { "Capsule", "Glass", "Compact" };

	private static readonly string[] F0096 = new string[3] { "Bottom", "Top", "Right" };

	private static readonly string[] F0097 = new string[2] { "Satellite", "Chart" };

	private static readonly string[] F0098 = new string[4] { "Classic Purple", "Pitch Noir", "Midnight", "Frosted" };

	private static readonly string[] F0099 = new string[4] { "Aim", "Weapons", "FX & Audio", "Gear & Skins" };

	private static readonly string[] F0100 = new string[3] { "Entities", "Loot & Base", "Tactical" };

	private static readonly string[] F0101 = new string[4] { "Players", "NPCs", "Zombies", "Animals" };

	private static readonly int[] F0102 = new int[4] { 0, 11, 1, 8 };

	private static readonly string[] F0103 = new string[4] { "Items & Grab", "Base & Raid", "Vehicles", "World Nodes" };

	private static readonly string[] F0104 = new string[2] { "Studio", "Skins & FX" };

	private static readonly string[] F0105 = new string[5] { "All", "XQZ", "Finish", "Animated", "New" };

	private static readonly string[] F0106 = new string[3] { "Smart Tint", "Full Chams", "Original" };

	private static readonly string[] F0107 = new string[5] { "Sky & Lighting", "Weather & FX", "Colors & Water", "Screen Cleaner", "FPS Remover" };

	private static readonly string[] F0108 = new string[4] { "Vanilla", "Cubemap", "Gradient", "Panorama" };

	private static readonly string[] F0109 = new string[4] { "Vanilla", "No Fog", "Custom", "Horror" };

	private static readonly string[] F0110 = new string[4] { "Movement", "Camera & FX", "Cosmetics", "HUD" };

	private static readonly string[] F0111 = new string[3] { "Camera & FX", "Cosmetics", "HUD" };

	private static readonly string[] F0112 = new string[4] { "Weapons", "Clothing", "Vehicles", "Bundles" };

	private static readonly string[] F0113 = new string[3] { "Map & Teleport", "Players", "Spawner & Vehicles" };

	private static readonly string[] F0114 = new string[3] { "Map", "Players", "CarFly" };

	private static readonly string[] F0115 = new string[3] { "Items", "Vehicles", "Entities" };

	private static readonly string[] F0116 = new string[4] { "Beds", "Flags", "Storage", "Sentries" };

	private static readonly int[] F0117 = new int[4] { 2, 3, 4, 5 };

	private static readonly string[] F0118 = new string[2] { "Map", "Teleport" };

	private static readonly string[] F0119 = new string[4] { "Twin Suns", "Blood Moon", "Saturn", "Black Hole" };

	private static readonly string[] F0120 = new string[4] { "Default", "Autumn", "Winter", "Desert" };

	private static readonly string[] F0121 = new string[7] { "Native", "4:3", "5:4", "16:10", "16:9", "21:9", "Custom" };

	private static readonly string[] F0122 = new string[7] { "Sakura", "Lightning", "Cyber", "Ember", "Frost", "Void", "Chroma" };

	private static readonly string[] F0123 = new string[7] { "Sakura", "Embers", "Stardust", "Blizzard", "Neon Rain", "Acid Rain", "Storm Rain" };

	private static readonly string[] F0124 = new string[4] { "Off", "PS1", "VHS", "CRT" };

	private static readonly string[] F0125 = new string[30]
	{
		"XQZ", "Metal", "Matte", "Glass", "Neon", "Chroma", "Skin", "Skin+XQZ", "Ghost", "Skin+FX",
		"FLIR", "Holo", "Lava", "Matrix", "Pearl", "Glitch", "Ice", "Galaxy", "Toon", "Damascus",
		"DarkMtr", "Carbon", "Void", "BloodMoon", "Jade", "CyberHex", "Bismuth", "Lightning", "Sakura", "Solar"
	};

	private static readonly string[] F0126 = new string[2] { "Hit Sound", "Kill Sound" };

	private static readonly string[] F0127 = new string[3] { "Head", "Body", "Mixed" };

	private static readonly string[] F0128 = new string[2] { "Head", "Body" };

	private static readonly string[] F0129 = new string[3] { "ADS", "Firing", "Always" };

	private static readonly string[] F0130 = new string[3] { "Original", "Accent", "White" };

	private static readonly string[] F0131 = new string[3] { "Free", "Follow", "Focus" };

	private static readonly KeyCode[] F0132;

	[CompilerGenerated]
	private static MenuGui F0133;

	private CheatConfig config;

	private PlayerInfoEsp espRenderer;

	private ModelShowcase modelPreview;

	private ChamsRenderer chamsEngine;

	private WeaponTools weaponTools;

	private CharmRenderer weaponCharm;

	private SkinCatalog skinCatalog;

	private AimTargeting targetSelector;

	private HitFeedback combatFeedback;

	private ZombieTools zombieTools;

	private PlayerCheats playerSurvival;

	private CharacterCosmetics companionPet;

	private FreecamController cameraTools;

	private TacticalSensors tacticalSensors;

	private WeatherSkybox skyboxController;

	private WorldVisuals panoramaLibrary;

	private WorldColors worldColorizer;

	private ObjectRemover worldObjectRemover;

	private PhotoStudio postFxController;

	private AntiSpySystem antiSpyModule;

	private SettingsSearchIndex featureSearchIndex;

	private NotificationFeed notificationFeed;

	private HudWidgets hudWidgets;

	private FeatureCardCatalog clickGuiRenderer;

	private BlurEffect backdropBlur;

	private StreamProofOverlay streamProofOverlay;

	private TeleportTools teleportTools;

	private MapOverlay worldMapOverlay;

	private VehicleTools vehicleTools;

	private ItemSpawner itemSpawner;

	private ItemGrabber lootThroughWall;

	private ThroughWallInteract throughWallInteract;

	private DiagnosticDump serverDiagnosticDumper;

	private AdminWatcher playerIntel;

	private WorldHudOverlay hudOverlay;

	private int F0169;

	private string F0170 = "";

	private ulong F0171;

	private string F0172 = "";

	private ulong F0173;

	private string searchQuery = "";

	private bool savedResultsOnly;

	private bool F0176;

	private readonly UiLayout F0177 = new UiLayout();

	private readonly List<(string name, Vector3 pos)> F0178 = new List<(string, Vector3)>();

	private readonly List<int> F0179 = new List<int>(32);

	private List<string> profileNames = new List<string>();

	private bool F0181 = true;

	private string selectedProfileName = "Custom";

	private int selectedProfileIndex;

	private bool menuOpen;

	private float menuOpenAnim;

	private float sidebarIndicatorY = -1f;

	private float tabBarIndicatorX = -1f;

	private bool windowLayoutInitialized;

	private bool ownsCursor;

	private int activeTab;

	private int combatSubTab;

	private int visualsSubTab;

	private int visualsEntityGroup;

	private int visualsLootGroup;

	private int F0195;

	private int chamsSubTab;

	private int F0197;

	private int worldSubTab;

	private int playerSubTab;

	private int skinsSubTab;

	private int clothingSlotIndex;

	private string skinSearchQuery = "";

	private readonly List<int> F0203 = new List<int>(96);

	private int toolsSubTab;

	private int toolsSpawnCategory;

	private int toolsMapMode;

	private int soundPickerTarget;

	private Rect windowRect = new Rect(110f, 52f, 1080f, 736f);

	private float lastWindowHeight = 736f;

	private bool draggingWindow;

	private Vector2 F0211;

	private float scrollPosition;

	private float scrollTarget;

	private float F0214 = 0.25f;

	private string F0215 = "";

	private string F0216 = "";

	private string F0217 = "";

	private string toastText = "";

	private float toastTimer;

	private string F0220;

	private bool F0221;

	private int F0222;

	private bool F0223 = true;

	private int lastToggleFrame = -1;

	private Behaviour glazierCursorBehaviour;

	private object F0226;

	private FieldInfo glazierCursorImageField;

	private bool vanillaCursorHidden;

	private bool[] tabActivityFlags;

	public static MenuGui Instance
	{
		[CompilerGenerated]
		get
		{
			return F0133;
		}
		[CompilerGenerated]
		private set
		{
			F0133 = f;
		}
	}

	public bool IsMenuOpen => menuOpen;

	private bool Typing => GUIUtility.keyboardControl != 0;

	private static Texture2D M0075(string P_0, Texture2D P_1)
	{
		return EmbeddedAssetStore.LoadIcon(P_0) ?? P_1;
	}

	private void Awake()
	{
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected Obj, but got Unknown
		if (NativeSecurity.TickSession() == 0L)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		if ((Object)(object)Instance != (Object)null && (Object)(object)Instance != (Object)(object)this)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		Instance = this;
		config = CheatConfig.Load();
		if (config.HideGrass)
		{
			config.RemGrass = true;
			config.HideGrass = false;
			config.SyncRemoverMaster();
		}
		if (config.HideWaterSurface)
		{
			config.RemWater = true;
			config.HideWaterSurface = false;
			config.SyncRemoverMaster();
		}
		F0223 = config.IsActive;
		selectedProfileName = config.ActiveProfileName ?? "Default";
		espRenderer = new PlayerInfoEsp(config);
		modelPreview = new ModelShowcase(config);
		chamsEngine = new ChamsRenderer(config);
		weaponTools = new WeaponTools(config);
		weaponCharm = new CharmRenderer(config);
		skinCatalog = new SkinCatalog(config);
		targetSelector = new AimTargeting(config, weaponTools);
		combatFeedback = new HitFeedback(config, (MonoBehaviour)(object)this);
		zombieTools = new ZombieTools(config);
		playerSurvival = new PlayerCheats(config);
		companionPet = new CharacterCosmetics(config);
		cameraTools = new FreecamController(config);
		tacticalSensors = new TacticalSensors(config);
		skyboxController = new WeatherSkybox(config);
		panoramaLibrary = new WorldVisuals(config);
		worldColorizer = new WorldColors(config);
		worldObjectRemover = new ObjectRemover(config);
		postFxController = new PhotoStudio(config, (MonoBehaviour)(object)this);
		antiSpyModule = new AntiSpySystem(config, (MonoBehaviour)(object)this)
		{
			F0540 = SetVisualsConcealed,
			F0541 = (string P_0, string P_1, int P_2) =>
			{
				Notify(P_0, P_1, P_2);
			},
			F0542 = () =>
			{
				if (!config.PanicActive)
				{
					TogglePanicMode();
				}
			}
		};
		featureSearchIndex = new SettingsSearchIndex(config);
		notificationFeed = new NotificationFeed();
		hudWidgets = new HudWidgets();
		clickGuiRenderer = new FeatureCardCatalog();
		backdropBlur = new BlurEffect();
		streamProofOverlay = new StreamProofOverlay();
		teleportTools = new TeleportTools(config);
		worldMapOverlay = new MapOverlay(config);
		vehicleTools = new VehicleTools(config);
		itemSpawner = new ItemSpawner();
		lootThroughWall = new ItemGrabber(config);
		lootThroughWall.OnNotify += (string P_0, string P_1, int P_2) =>
		{
			Notify(P_0, P_1, P_2);
		};
		throughWallInteract = new ThroughWallInteract(config);
		serverDiagnosticDumper = new DiagnosticDump();
		playerIntel = new AdminWatcher(config)
		{
			F1442 = (string P_0, string P_1, int P_2) =>
			{
				Notify(P_0, P_1, P_2);
			}
		};
		hudOverlay = new WorldHudOverlay(config)
		{
			F1396 = () =>
			{
				SetMenuOpen(!menuOpen);
			}
		};
		RebuildReservedHotkeys();
		notificationFeed.PrimeEnabledState(config, featureSearchIndex);
		playerSurvival.M1583();
		targetSelector.Initialize(((Component)this).gameObject);
		weaponTools.Initialize(((Component)this).gameObject);
		combatFeedback.AttachHooks();
		vehicleTools.AttachHooks();
		antiSpyModule.Initialize();
		Canvas.willRenderCanvases += OnRenderCanvas;
	}

	private void OnDestroy()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if ((Object)(object)Instance == (Object)(object)this)
		{
			Instance = null;
		}
		Canvas.willRenderCanvases -= OnRenderCanvas;
		if (config != null)
		{
			SetVanillaCursorHidden(false);
			playerSurvival.M1584();
			targetSelector.Shutdown();
			weaponTools.Shutdown();
			combatFeedback.DetachHooks();
			vehicleTools.M2279();
			antiSpyModule?.Shutdown();
			playerIntel?.M1617();
			throughWallInteract?.M2238();
			chamsEngine.M0740();
			skinCatalog?.M2138();
			modelPreview.Dispose();
			companionPet.Shutdown();
			weaponCharm.Shutdown();
			tacticalSensors.Clear();
			skyboxController.M2657();
			panoramaLibrary.Shutdown();
			worldColorizer.M2489();
			worldObjectRemover.Shutdown();
			postFxController.M1649();
			backdropBlur?.M1636();
			streamProofOverlay?.Shutdown();
			worldMapOverlay.M1525();
			cameraTools.RestoreAll();
			combatFeedback.M1265();
			GraphicsDraw.Shutdown();
			FxTextureLibrary.Cleanup();
			EmbeddedAssetStore.ClearAllCaches();
			UiTheme.M0479();
			PerformanceStats.RestoreGraphicsSettings();
			config.Save();
		}
	}

	private void OnApplicationQuit()
	{
		SetVanillaCursorHidden(false);
		antiSpyModule?.Shutdown();
		targetSelector?.M2067();
		targetSelector?.M2070();
		weaponTools.ResetWeaponState();
		cameraTools?.RestoreAll();
		chamsEngine.M0740();
		skinCatalog?.M2138();
		modelPreview.Dispose();
		companionPet.Shutdown();
		weaponCharm.Shutdown();
		tacticalSensors.Clear();
		skyboxController.M2657();
		panoramaLibrary.Shutdown();
		worldColorizer.M2489();
		worldObjectRemover.Shutdown();
		postFxController.M1649();
		backdropBlur?.M1636();
		streamProofOverlay?.Shutdown();
		worldMapOverlay.M1525();
		cameraTools.RestoreAll();
		combatFeedback.M1265();
		GraphicsDraw.Shutdown();
		FxTextureLibrary.Cleanup();
		EmbeddedAssetStore.ClearAllCaches();
		UiTheme.M0479();
		PerformanceStats.RestoreGraphicsSettings();
		config.Save();
	}

	private void OnRenderCanvas()
	{
		SetVanillaCursorHidden(menuOpen && WorldState.CanUseMenuUi && config.IsUiAllowed);
	}

	private void SetVanillaCursorHidden(bool P_0)
	{
		try
		{
			IGlazier val = Glazier.Get();
			if (val != null && val != F0226)
			{
				F0226 = val;
				glazierCursorImageField = ((object)val).GetType().GetField("cursorImage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				object obj = glazierCursorImageField?.GetValue(val);
				glazierCursorBehaviour = (Behaviour)((obj is Behaviour) ? obj : null);
			}
			else if (val != null && (Object)(object)glazierCursorBehaviour == (Object)null && glazierCursorImageField != null)
			{
				object value = glazierCursorImageField.GetValue(val);
				glazierCursorBehaviour = (Behaviour)((value is Behaviour) ? value : null);
			}
			if (!((Object)(object)glazierCursorBehaviour != (Object)null))
			{
				return;
			}
			if (P_0)
			{
				if (glazierCursorBehaviour.enabled)
				{
					glazierCursorBehaviour.enabled = false;
					vanillaCursorHidden = true;
				}
			}
			else if (vanillaCursorHidden)
			{
				glazierCursorBehaviour.enabled = true;
				vanillaCursorHidden = false;
			}
		}
		catch
		{
		}
	}

	private static bool WasKeyPressed(KeyCode P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if ((int)P_0 != 0)
		{
			return Input.GetKeyDown(P_0);
		}
		return false;
	}

	private void Notify(string P_0, string P_1 = "Studio", int P_2 = 0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			toastText = P_0;
			toastTimer = 2.6f;
			if (config != null && config.MenuNotifications && config.IsHudAllowed)
			{
				notificationFeed?.Push(P_0, null, P_2, P_1, config.NotificationDuration);
			}
		}
	}

	private void FlushModuleMessages()
	{
		M0081(ref chamsEngine.F0675);
		M0081(ref weaponTools.F2289);
		M0081(ref zombieTools.lastMessage);
		M0081(ref playerSurvival.F1416);
		M0081(ref cameraTools.F2055);
		M0081(ref skyboxController.lastMessage);
		M0081(ref panoramaLibrary.F2595);
		M0081(ref postFxController.F1501);
		M0081(ref teleportTools.F1909);
		M0081(ref vehicleTools.F2034);
		M0081(ref itemSpawner.F1313);
		if (lootThroughWall != null)
		{
			M0081(ref lootThroughWall.lastMessage);
		}
		if (throughWallInteract != null)
		{
			M0081(ref throughWallInteract.F1921);
		}
		if (serverDiagnosticDumper != null)
		{
			M0081(ref serverDiagnosticDumper.F1547);
		}
	}

	private void M0081(ref string P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			toastText = P_0;
			toastTimer = 2.6f;
			if (config != null && config.MenuNotifications && config.IsHudAllowed)
			{
				notificationFeed?.Push(P_0, null, 0, "Studio", config.NotificationDuration);
			}
			P_0 = "";
		}
	}

	private void RefreshProfileList()
	{
		profileNames = CheatConfig.GetProfileNames();
		F0181 = false;
		int num = profileNames.FindIndex((string P_0) => string.Equals(P_0, config.ActiveProfileName, StringComparison.OrdinalIgnoreCase));
		selectedProfileIndex = ((num >= 0) ? num : 0);
	}

	private string CycleProfileName(string P_0)
	{
		if (profileNames == null || profileNames.Count == 0)
		{
			profileNames = CheatConfig.GetProfileNames();
		}
		if (profileNames.Count == 0)
		{
			if (!string.IsNullOrEmpty(P_0))
			{
				return P_0;
			}
			return "Default";
		}
		int num = profileNames.FindIndex((string a) => string.Equals(a, P_0, StringComparison.OrdinalIgnoreCase));
		int index = ((num >= 0) ? ((num + 1) % profileNames.Count) : 0);
		return profileNames[index];
	}

	private void DisableAllFeatures()
	{
		config.Fly = false;
		config.VehicleFly = false;
		vehicleTools?.M2284();
		postFxController?.M1649();
		weaponTools?.ResetWeaponState();
		targetSelector?.M2067();
		targetSelector?.M2070();
		playerSurvival?.M1605();
		chamsEngine?.DisableAllChams();
		skinCatalog?.M2138();
		companionPet?.Shutdown();
		weaponCharm?.Shutdown();
		tacticalSensors?.Clear();
		combatFeedback?.Dispose();
		skyboxController?.M2657();
		panoramaLibrary?.Shutdown();
		worldColorizer?.Restore();
		worldObjectRemover?.RestoreAll();
		cameraTools?.RestoreAll();
		lootThroughWall?.Reset();
		throughWallInteract?.M2238();
		F0223 = config.IsActive;
	}

	private void SetVisualsConcealed(bool P_0)
	{
		if (P_0)
		{
			backdropBlur?.M1629(false, config.MenuBlurStrength);
			tacticalSensors?.M2190(true);
			if (config.AntiSpyHideVisualMods)
			{
				weaponTools?.ResetWeaponState();
				targetSelector?.M2067();
				targetSelector?.M2070();
				chamsEngine?.DisableAllChams();
				skinCatalog?.M2138();
				companionPet?.Shutdown();
				weaponCharm?.Shutdown();
				combatFeedback?.SetHidden(true);
				skyboxController?.M2656(true);
				panoramaLibrary?.RestoreAll(true);
				worldColorizer?.Restore();
				worldObjectRemover?.ResetAll(true);
				playerIntel?.M1622();
				cameraTools?.RestoreAll();
			}
		}
		else
		{
			worldObjectRemover?.ResetAll(false);
			combatFeedback?.SetHidden(false);
		}
	}

	private void TogglePanicMode()
	{
		config.PanicActive = !config.PanicActive;
		if (config.PanicActive)
		{
			lastToggleFrame = Time.frameCount;
			menuOpenAnim = 0f;
			SetMenuOpen(false, false);
			DisableAllFeatures();
		}
		else
		{
			Notify("Panic Mode OFF", "System", 1);
		}
	}

	private void Update()
	{
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		if (NativeSecurity.TickSession() == 0L)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		float num = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
		menuOpenAnim = Mathf.Lerp(menuOpenAnim, menuOpen ? 1f : 0f, 1f - Mathf.Exp((0f - num) * 42f));
		if (!menuOpen && menuOpenAnim < 0.005f)
		{
			menuOpenAnim = 0f;
		}
		if (toastTimer > 0f)
		{
			toastTimer = Mathf.Max(0f, toastTimer - num);
		}
		if (!config.PanicActive && config.StreamScreenshotGuard && (Input.GetKeyDown((KeyCode)293) || Input.GetKeyDown((KeyCode)317) || Input.GetKeyDown((KeyCode)316)))
		{
			config.StreamGuardUntil = Time.realtimeSinceStartup + 0.65f;
		}
		config.StreamGuardActive = config.StreamGuardUntil > Time.realtimeSinceStartup;
		if (UiTheme.F0421 != null)
		{
			if (UiTheme.F0421 != "MenuKey" && WasKeyPressed(config.MenuKey))
			{
				UiTheme.F0421 = null;
				ToggleMenu();
			}
			else
			{
				KeyCode[] f = F0132;
				foreach (KeyCode val in f)
				{
					if (Input.GetKeyDown(val))
					{
						if (UiTheme.F0421 != "MenuKey" && val == config.MenuKey)
						{
							UiTheme.F0421 = null;
							ToggleMenu();
						}
						else
						{
							AssignHotkey(UiTheme.F0421, val);
							Notify("Bound to " + UiTheme.GetKeyName(val));
							UiTheme.F0421 = null;
						}
						break;
					}
				}
			}
		}
		else if (!Typing && WasKeyPressed(config.PanicKey))
		{
			TogglePanicMode();
		}
		else if (!Typing && !config.PanicActive && (WasKeyPressed(config.StreamSafeKey) || WasKeyPressed(config.ObsMirrorKey)))
		{
			config.StreamSafeMode = !config.StreamSafeMode;
			Notify(config.StreamSafeMode ? "Stream Proof ON (Hidden on OBS/Discord)" : "Stream Proof OFF", "Capture", config.StreamSafeMode ? 1 : 2);
		}
		else if (!Typing && !config.PanicActive && WasKeyPressed(config.AntiSpyKey))
		{
			config.AntiSpyEnabled = !config.AntiSpyEnabled;
			Notify(config.AntiSpyEnabled ? "Anti-Spy ON" : "Anti-Spy OFF", "Anti-Spy", config.AntiSpyEnabled ? 1 : 2);
		}
		else if (!config.PanicActive && WasKeyPressed(config.MenuKey))
		{
			ToggleMenu();
		}
		else if (!config.PanicActive)
		{
			if (!Typing && WasKeyPressed(config.CleanScreenKey))
			{
				config.CleanScreenMode = !config.CleanScreenMode;
				if (!config.CleanScreenMode)
				{
					Notify("Clean Screen off", "HUD", 1);
				}
			}
			if ((Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305)) && Input.GetKeyDown((KeyCode)102))
			{
				if (!menuOpen)
				{
					SetMenuOpen(true);
				}
				savedResultsOnly = false;
				F0176 = true;
			}
			if (!Typing && WasKeyPressed(config.MasterToggleKey))
			{
				config.MenuEnabled = !config.MenuEnabled;
				Notify(config.MenuEnabled ? "Mods enabled" : "Mods paused");
			}
			bool inSingleplayerWorld = WorldState.InSingleplayerWorld;
			if (!Typing && WorldState.InWorld && config.IsActive)
			{
				if (WasKeyPressed(config.EspMasterKey))
				{
					config.EspMaster = !config.EspMaster;
				}
				if (WasKeyPressed(config.ZombieEspKey))
				{
					config.ZombieEsp = !config.ZombieEsp;
					config.SyncEspMaster();
				}
				if (WasKeyPressed(config.ItemEspKey))
				{
					config.ItemEsp = !config.ItemEsp;
					config.SyncEspMaster();
				}
				if (WasKeyPressed(config.VehicleEspKey))
				{
					config.VehicleEsp = !config.VehicleEsp;
					config.SyncEspMaster();
				}
				if (WasKeyPressed(config.BarricadeEspKey))
				{
					config.BedEsp = !config.BedEsp;
					config.SyncEspMaster();
				}
				if (WasKeyPressed(config.RadarKey))
				{
					config.Radar = !config.Radar;
				}
				if (WasKeyPressed(config.ChamsMasterKey))
				{
					config.ChamsMaster = !config.ChamsMaster;
				}
				if (WasKeyPressed(config.SkyboxKey))
				{
					config.CustomSkybox = !config.CustomSkybox;
				}
				if (WasKeyPressed(config.FullbrightKey))
				{
					config.Fullbright = !config.Fullbright;
				}
				if (inSingleplayerWorld && WasKeyPressed(config.BuildAnywhereKey))
				{
					config.BuildAnywhere = !config.BuildAnywhere;
				}
				if (inSingleplayerWorld && WasKeyPressed(config.InfiniteAmmoKey))
				{
					config.InfiniteAmmo = !config.InfiniteAmmo;
				}
				if (WasKeyPressed(config.NoRecoilKey))
				{
					config.NoRecoil = !config.NoRecoil;
				}
				if (inSingleplayerWorld && WasKeyPressed(config.RapidFireKey))
				{
					config.RapidFire = !config.RapidFire;
				}
				if (inSingleplayerWorld && WasKeyPressed(config.ExplosiveBulletsKey))
				{
					config.ExplosiveBullets = !config.ExplosiveBullets;
				}
				if (inSingleplayerWorld && WasKeyPressed(config.OneHitKillKey))
				{
					config.OneHitKillPvE = !config.OneHitKillPvE;
				}
				if (WasKeyPressed(config.SilentAimKey))
				{
					config.SilentAim = !config.SilentAim;
					Notify(config.SilentAim ? "Silent Aim on" : "Silent Aim off", "Combat", config.SilentAim ? 1 : 2);
				}
				if (WasKeyPressed(config.AimAssistKey))
				{
					config.AimAssist = !config.AimAssist;
					Notify(config.AimAssist ? "Aim Assist on" : "Aim Assist off", "Combat", config.AimAssist ? 1 : 2);
				}
				if (WasKeyPressed(config.TriggerbotKey))
				{
					config.Triggerbot = !config.Triggerbot;
					Notify(config.Triggerbot ? "Triggerbot on" : "Triggerbot off", "Combat", config.Triggerbot ? 1 : 2);
				}
				if (WasKeyPressed(config.SilentAimLockKey))
				{
					Notify(targetSelector.BuildLockLabel(), "Combat");
				}
				if (inSingleplayerWorld)
				{
					if (WasKeyPressed(config.FreezeZombiesKey))
					{
						config.FreezeZombies = !config.FreezeZombies;
					}
					if (WasKeyPressed(config.KillNearbyZombiesKey))
					{
						skyboxController.M2720(config.KillRadius);
					}
					if (WasKeyPressed(config.GodModeKey))
					{
						config.GodMode = !config.GodMode;
					}
					if (WasKeyPressed(config.HealKey))
					{
						playerSurvival.M1606();
					}
					if (WasKeyPressed(config.FlyKey))
					{
						config.Fly = !config.Fly;
					}
					if (WasKeyPressed(config.AirJumpKey))
					{
						config.AirJump = !config.AirJump;
					}
					if (WasKeyPressed(config.JesusKey))
					{
						config.JesusMode = !config.JesusMode;
					}
					if (WasKeyPressed(config.SlowMoKey))
					{
						cameraTools.ToggleTimeScale();
					}
					if (WasKeyPressed(config.TeleportCrosshairKey))
					{
						teleportTools.TeleportToCrosshair();
					}
					if (WasKeyPressed(config.TeleportMarkerKey))
					{
						teleportTools.TeleportToMapMarker();
					}
					if (WasKeyPressed(config.VehicleGodKey))
					{
						config.VehicleGodMode = !config.VehicleGodMode;
					}
					if (WasKeyPressed(config.UnlockVehicleKey))
					{
						vehicleTools.M2302();
					}
				}
				if (WasKeyPressed(config.VehicleFlyKey))
				{
					config.VehicleFly = !config.VehicleFly;
					Notify(config.VehicleFly ? "CarFly Noclip on" : "CarFly Noclip off", "Tools", config.VehicleFly ? 1 : 2);
				}
				if (WasKeyPressed(config.NightvisionKey))
				{
					config.Nightvision = !config.Nightvision;
				}
				if (WasKeyPressed(config.ThirdPersonKey))
				{
					cameraTools.TogglePerspective();
				}
				if (WasKeyPressed(config.AutoPickupKey))
				{
					config.AutoPickupEnabled = !config.AutoPickupEnabled;
					Notify(config.AutoPickupEnabled ? "Auto-Pickup ON" : "Auto-Pickup OFF", "Loot", config.AutoPickupEnabled ? 1 : 2);
				}
				if (WasKeyPressed(config.MotionBlurKey))
				{
					config.MotionBlurEnabled = !config.MotionBlurEnabled;
					Notify(config.MotionBlurEnabled ? "Motion Blur ON" : "Motion Blur OFF", "Camera", config.MotionBlurEnabled ? 1 : 2);
				}
				if (WasKeyPressed(config.FreecamKey))
				{
					config.FreecamEnabled = !config.FreecamEnabled;
					Notify(config.FreecamEnabled ? "Admin Freecam ON" : "Admin Freecam OFF", "Camera", config.FreecamEnabled ? 1 : 2);
				}
				if (!menuOpen && WasKeyPressed(config.CrosshairRemoverKey))
				{
					Notify(worldObjectRemover.EraseUnderCrosshair(), "Remover", 1);
				}
			}
		}
		hudWidgets.Update(num, config, featureSearchIndex);
		notificationFeed.Tick(config, featureSearchIndex, num);
		antiSpyModule?.Tick();
		streamProofOverlay?.TickOverlayWindow(config);
		bool flag = menuOpenAnim > 0.01f && config.MenuBlur && config.IsUiAllowed && (postFxController == null || !postFxController.IsCapturingFrame) && !config.AntiSpyHideOverlay && (antiSpyModule == null || !antiSpyModule.IsCapturing);
		bool flag2 = menuOpen && config.MenuStyle != 1 && config.IsUiAllowed && (activeTab == 1 || activeTab == 2);
		int num2 = ((activeTab == 2) ? chamsEngine.F0676 : ModelShowcase.M1471(M0087()));
		modelPreview.RenderPreview(flag2, chamsEngine, num2, activeTab == 2);
		bool inWorld = WorldState.InWorld;
		if (inWorld != F0221)
		{
			playerSurvival.M1601();
			if (!inWorld)
			{
				config.Fly = false;
				config.VehicleFly = false;
				config.FreecamEnabled = false;
				config.TimeScale = 1f;
				postFxController.M1649();
				weaponTools.ResetWeaponState();
				targetSelector.M2067();
				targetSelector.M2070();
				chamsEngine.DisableAllChams();
				skinCatalog?.M2138();
				companionPet.Shutdown();
				weaponCharm.Shutdown();
				tacticalSensors.Clear();
				skyboxController.M2657();
				panoramaLibrary.Shutdown();
				worldColorizer.M2489();
				worldObjectRemover.Shutdown();
				cameraTools.RestoreAll();
				playerIntel?.M1617();
				F0173 = 0uL;
				lootThroughWall.Reset();
				throughWallInteract.M2238();
			}
			F0221 = inWorld;
			if (!inWorld)
			{
				F0222 = 0;
			}
		}
		if (!inWorld)
		{
			backdropBlur.M1629(flag, config.MenuBlurStrength);
			FlushModuleMessages();
			return;
		}
		int num3 = (WorldState.InSingleplayerWorld ? 1 : (WorldState.IsExternalMultiplayer ? 2 : 0));
		if (num3 != 0 && num3 != F0222)
		{
			F0222 = num3;
			if (config.AutoProfileSwitch)
			{
				string text = ((num3 == 1) ? config.AutoSpProfile : config.AutoMpProfile);
				if (!string.IsNullOrEmpty(text) && !string.Equals(text, config.ActiveProfileName, StringComparison.OrdinalIgnoreCase) && config.LoadProfile(text))
				{
					ApplyAllModules();
					F0181 = true;
					if (!config.PanicActive)
					{
						Notify("Auto profile (" + ((num3 == 1) ? "SP" : "MP") + "): " + config.ActiveProfileName, "Profile", 1);
					}
				}
			}
			if (num3 == 2)
			{
				config.SanitizeMultiplayerSettings();
				ApplyAllModules();
			}
		}
		else if (num3 == 2 && (config.GodMode || config.Fly || config.VehicleGodMode || config.InfiniteAmmo || config.RapidFire || config.OneHitKillPvE || config.BuildAnywhere || config.AutoKillZombies || config.FreezeZombies || config.InfiniteStamina || config.GrapplingHook || config.WallClimb || config.JesusMode || config.AirJump || config.SpeedMultiplier > 1.01f || !Mathf.Approximately(config.TimeScale, 1f)))
		{
			config.SanitizeMultiplayerSettings();
			ApplyAllModules();
		}
		bool isActive = config.IsActive;
		if (isActive != F0223)
		{
			F0223 = isActive;
			if (!isActive)
			{
				config.Fly = false;
				config.VehicleFly = false;
				vehicleTools?.M2284();
				postFxController.M1649();
				weaponTools.ResetWeaponState();
				targetSelector.M2067();
				targetSelector.M2070();
				playerSurvival.M1605();
				chamsEngine.DisableAllChams();
				skinCatalog?.M2138();
				companionPet.Shutdown();
				weaponCharm.Shutdown();
				tacticalSensors.Clear();
				combatFeedback.Dispose();
				skyboxController.M2657();
				panoramaLibrary.Shutdown();
				worldColorizer.Restore();
				worldObjectRemover.RestoreAll();
				cameraTools.RestoreAll();
				playerIntel?.M1617();
				F0173 = 0uL;
				throughWallInteract.M2238();
				lootThroughWall.Reset();
			}
		}
		string text2 = ((Level.info != null) ? Level.info.name : null);
		if (text2 != F0220)
		{
			F0220 = text2;
			espRenderer.Reset();
			chamsEngine.M0652();
			weaponTools.RefreshCompatibleAttachments();
			zombieTools.ResetAnimalFilter();
			skyboxController.ResetPanoramas();
			teleportTools.M2216();
			worldMapOverlay.M1524();
			vehicleTools.SpawnVehicle();
			itemSpawner.M1539();
			targetSelector.M2067();
			targetSelector.M2070();
			tacticalSensors.Clear();
			skinCatalog?.M2138();
			companionPet.Shutdown();
			weaponCharm.Shutdown();
			panoramaLibrary.Shutdown();
			worldColorizer.Restore();
			worldObjectRemover.RestoreAll();
			cameraTools.RestoreAll();
			playerIntel?.M1617();
			F0173 = 0uL;
		}
		if (config.IsActive)
		{
			playerSurvival.M1588(menuOpen);
			companionPet.Update();
			weaponTools.UpdateWeaponSelection();
			weaponCharm.Update(menuOpen);
			targetSelector.M2049(menuOpen);
			combatFeedback.M1242();
			zombieTools.TickFreeze();
			playerIntel?.M1619(menuOpen);
			cameraTools.ApplyFeatureToggles(menuOpen, playerIntel != null && playerIntel.IsSpectating);
			tacticalSensors.M2189();
			skyboxController.UpdateTime();
			panoramaLibrary.Update(menuOpen);
			worldColorizer.ScanWorldMaterials();
			worldObjectRemover.Tick();
			postFxController.M1642(menuOpen);
			vehicleTools.Tick(menuOpen);
			throughWallInteract.M2243(menuOpen, lootThroughWall);
			lootThroughWall.TickAutoGrab(menuOpen);
			skinCatalog.M2139();
			chamsEngine.M0674();
		}
		backdropBlur.M1629(flag, config.MenuBlurStrength);
		FlushModuleMessages();
	}

	private int M0087()
	{
		return visualsSubTab switch
		{
			0 => F0102[Mathf.Clamp(visualsEntityGroup, 0, F0102.Length - 1)], 
			1 => visualsLootGroup switch
			{
				0 => 7, 
				1 => F0117[Mathf.Clamp(F0195, 0, F0117.Length - 1)], 
				2 => 6, 
				_ => 9, 
			}, 
			_ => 10, 
		};
	}

	private Color M0088()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (config.UiLogoTintMode == 1)
		{
			return UiTheme.F0324;
		}
		if (config.UiLogoTintMode == 2)
		{
			return UiTheme.F0337;
		}
		return Color.white;
	}

	private void DrawLogo(Rect P_0, Texture2D P_1 = null)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = EmbeddedAssetStore.LoadLogo(config.UiLogoIndex);
		if ((Object)(object)val != (Object)null)
		{
			if ((int)Event.current.type == 7)
			{
				Color color = GUI.color;
				Color val2 = M0088();
				GUI.color = new Color(val2.r, val2.g, val2.b, color.a);
				GUI.DrawTexture(P_0, (Texture)(object)val, (ScaleMode)2);
				GUI.color = color;
			}
		}
		else
		{
			UiTheme.DrawIcon(P_0, P_1 ?? UiTextureLibrary.F0058, UiTheme.F0324);
		}
	}

	private void ApplyAllModules()
	{
		if (config.HideGrass)
		{
			config.RemGrass = true;
			config.HideGrass = false;
			config.SyncRemoverMaster();
		}
		if (config.HideWaterSurface)
		{
			config.RemWater = true;
			config.HideWaterSurface = false;
			config.SyncRemoverMaster();
		}
		if (WorldState.IsExternalMultiplayer)
		{
			config.SanitizeMultiplayerSettings();
		}
		F0223 = config.IsActive;
		UiTheme.ApplyTheme(config);
		RebuildReservedHotkeys();
		featureSearchIndex.ReloadPinned();
		notificationFeed?.PrimeEnabledState(config, featureSearchIndex);
		if (!config.AnyPostFxEnabled() || !config.Is3dFxAllowed)
		{
			postFxController?.M1649();
		}
		if (!config.HitboxExpander || config.PanicActive)
		{
			targetSelector.M2067();
		}
		if (!config.CharacterScaleEnabled || config.PanicActive)
		{
			targetSelector.M2070();
		}
		if (!config.IsActive)
		{
			skinCatalog?.M2138();
			companionPet.Shutdown();
			weaponCharm.Shutdown();
			tacticalSensors.Clear();
			combatFeedback.Dispose();
			skyboxController.M2657();
			panoramaLibrary.Shutdown();
		}
		if (!config.IsActive || (!config.Nightvision && !config.ZoomEnabled && !config.CustomFovEnabled && !config.AdsSensitivityEnabled && !config.ViewmodelOverride && !config.NoCameraShake && !config.FreecamEnabled && Mathf.Approximately(config.TimeScale, 1f)))
		{
			cameraTools.RestoreAll();
		}
		weaponTools.ResetWeaponState();
		playerSurvival.M1601();
		chamsEngine.DisableAllChams();
		skinCatalog?.M2138();
		worldColorizer.Restore();
		worldObjectRemover.RestoreAll();
	}

	private void ToggleMenu()
	{
		if (!config.PanicActive && lastToggleFrame != Time.frameCount)
		{
			lastToggleFrame = Time.frameCount;
			if (!menuOpen && config.CleanScreenMode)
			{
				config.CleanScreenMode = false;
			}
			SetMenuOpen(!menuOpen);
		}
	}

	private void SetMenuOpen(bool P_0, bool P_1 = true)
	{
		menuOpen = P_0;
		if (P_0 && !windowLayoutInitialized)
		{
			FitWindowToScreen(true);
			windowLayoutInitialized = true;
		}
		if (!P_0)
		{
			draggingWindow = false;
			GUIUtility.keyboardControl = 0;
			UiTheme.F0421 = null;
			SetVanillaCursorHidden(false);
			if (ownsCursor && PlayerUI.window != null)
			{
				PlayerUI.window.showCursor = false;
			}
			ownsCursor = false;
			if (P_1)
			{
				config.Save();
			}
		}
	}

	private void FitWindowToScreen(bool P_0 = false)
	{
		float num = Mathf.Clamp(config.MenuScale, 0.85f, 1.35f);
		bool flag = config.MenuStyle == 2;
		float num2;
		if (flag)
		{
			num2 = (config.ExpandedWindow ? 1120f : 1000f);
		}
		else
		{
			num2 = (config.ExpandedWindow ? 1220f : 1080f);
		}
		float num3;
		if (flag)
		{
			num3 = (config.ExpandedWindow ? 756f : 684f);
		}
		else
		{
			num3 = (config.ExpandedWindow ? 810f : 736f);
		}
		float width = Mathf.Round(Mathf.Min(num2, Mathf.Max(460f, ((float)Screen.width - 20f) / num)));
		float height = Mathf.Round(Mathf.Min(num3, Mathf.Max(48f, ((float)Screen.height - 20f) / num)));
		if (!P_0 && Mathf.Abs(num3 - lastWindowHeight) > 1f)
		{
			ref Rect reference = ref windowRect;
			reference.y -= (num3 - lastWindowHeight) * 0.5f;
		}
		lastWindowHeight = num3;
		windowRect.width = width;
		windowRect.height = height;
		if (P_0)
		{
			windowRect.x = Mathf.Round(((float)Screen.width - windowRect.width) * 0.5f);
			windowRect.y = Mathf.Round(Mathf.Max(12f, ((float)Screen.height - windowRect.height) * 0.44f));
			return;
		}
		float num4 = (num - 1f) * 0.5f * windowRect.width;
		float num5 = (num - 1f) * 0.5f * windowRect.height;
		float num6 = 6f + num4;
		float num7 = Mathf.Max(num6, (float)Screen.width - windowRect.width - 6f - num4);
		float num8 = 6f + num5;
		float num9 = Mathf.Max(num8, (float)Screen.height - windowRect.height - 6f - num5);
		windowRect.x = Mathf.Round(Mathf.Clamp(windowRect.x, num6, num7));
		windowRect.y = Mathf.Round(Mathf.Clamp(windowRect.y, num8, num9));
	}

	private static Rect ScaleRect(Rect P_0, float P_1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(P_1 - 1f) < 0.002f)
		{
			return P_0;
		}
		float num = P_0.width * P_1;
		float num2 = P_0.height * P_1;
		Vector2 center = P_0.center;
		return new Rect(Mathf.Round(center.x - num * 0.5f), Mathf.Round(center.y - num2 * 0.5f), Mathf.Round(num), Mathf.Round(num2));
	}

	private void FixedUpdate()
	{
		if (config != null && config.IsActive && WorldState.InWorld)
		{
			cameraTools.ApplyFreecamMovementFreeze(menuOpen);
			targetSelector.M2047();
			vehicleTools.M2285(menuOpen);
		}
	}

	private void LateUpdate()
	{
		if (!WorldState.InWorld)
		{
			weaponTools.UpdateFallback();
			weaponCharm.LateUpdate(menuOpen);
			tacticalSensors.M2191(menuOpen);
			postFxController.M1644(menuOpen);
			companionPet.LateUpdate();
			if (menuOpen && config.IsUiAllowed)
			{
				Cursor.lockState = (CursorLockMode)0;
				Cursor.visible = true;
				SetVanillaCursorHidden(true);
			}
			else
			{
				SetVanillaCursorHidden(false);
			}
			return;
		}
		if (config.IsActive)
		{
			weaponTools.UpdateFallback();
			weaponCharm.LateUpdate(menuOpen);
			cameraTools.Update(menuOpen, playerIntel != null && playerIntel.IsSpectating);
			playerIntel?.M1620(menuOpen);
			targetSelector.M2048(menuOpen);
			tacticalSensors.M2191(menuOpen);
			skyboxController.M2655(menuOpen);
			panoramaLibrary.LateUpdate(menuOpen);
			worldColorizer.M2456();
			worldObjectRemover.UpdateRemovals();
			postFxController.M1644(menuOpen);
			companionPet.LateUpdate();
			chamsEngine.M0653();
			combatFeedback.M1243();
		}
		if (!menuOpen || !config.IsUiAllowed)
		{
			if (ownsCursor && PlayerUI.window != null && PlayerUI.window.showCursor)
			{
				PlayerUI.window.showCursor = false;
				ownsCursor = false;
			}
			SetVanillaCursorHidden(false);
			return;
		}
		if (PlayerUI.window != null && !PlayerUI.window.showCursor)
		{
			PlayerUI.window.showCursor = true;
			ownsCursor = true;
		}
		Cursor.lockState = (CursorLockMode)0;
		SetVanillaCursorHidden(true);
	}

	private FeatureCardCatalog.T0085 BuildClickGuiCallbacks()
	{
		return new FeatureCardCatalog.T0085
		{
			OnCloseMenu = () =>
			{
				SetMenuOpen(false);
			},
			OnOpenThemeTab = () =>
			{
				config.MenuStyle = 0;
				activeTab = 7;
				config.Save();
			},
			OnRestoreAllWorld = () =>
			{
				worldObjectRemover.RestoreAll();
				config.ClearRemoverFlags();
				Notify("Restored world objects", "Remover", 1);
			},
			OnResetAllColors = () =>
			{
				worldColorizer.ResetAll(config);
				Notify("Reset world colors", "World", 2);
			},
			OnAutoPresetWorldPalette = (int P_0) =>
			{
				worldColorizer.ApplyPalettePreset(config, P_0);
				Notify("Palette: " + WorldColors.F2421[Mathf.Clamp(P_0, 0, WorldColors.F2421.Length - 1)], "World", 1);
			},
			OnDisableAllMods = () =>
			{
				config.DisableAllFeatures();
				ApplyAllModules();
				config.Save();
				Notify("Disabled all features", "System", 2);
			},
			OnTestAntiSpy = () =>
			{
				antiSpyModule?.TestScreenshot();
			},
			OnCaptureAntiSpyCache = () =>
			{
				antiSpyModule?.QueueCacheCapture();
			}
		};
	}

	private void OnGUI()
	{
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Invalid comparison between Unknown and I4
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Invalid comparison between Unknown and I4
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Invalid comparison between Unknown and I4
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Invalid comparison between Unknown and I4
		if ((postFxController != null && postFxController.IsCapturingFrame) || config.CleanScreenMode || config.PanicActive || config.AntiSpyHideOverlay || (antiSpyModule != null && antiSpyModule.IsCapturing))
		{
			return;
		}
		UiTheme.EnsureStyles();
		UiTheme.ApplyTheme(config);
		UiTheme.F0397 = true;
		GUI.depth = -32000;
		Event current = Event.current;
		bool flag = (int)current.type == 7;
		int num = 0;
		if (flag && config.StreamSafeMode && config.StreamProofMode == 0 && streamProofOverlay != null)
		{
			num = streamProofOverlay.BeginOverlayFrame(Screen.width, Screen.height);
			if (num == 2)
			{
				return;
			}
		}
		try
		{
			Vector2 mousePosition = current.mousePosition;
			bool inWorld = WorldState.InWorld;
			bool flag2 = flag && config.StreamSafeMode && config.StreamProofMode == 0 && num == 0;
			float num2 = Mathf.Clamp(config.MenuScale, 0.85f, 1.35f);
			if (!menuOpen || !config.IsUiAllowed)
			{
				goto IL_0151;
			}
			Rect val;
			if (config.MenuStyle != 1)
			{
				val = ScaleRect(windowRect, num2);
				if (!val.Contains(mousePosition))
				{
					goto IL_0151;
				}
			}
			goto IL_015c;
			IL_0151:
			hudOverlay.TickWatermarkClick();
			goto IL_015c;
			IL_015c:
			if (flag)
			{
				if (num == 0)
				{
					GraphicsDraw.M0391();
				}
				if (inWorld)
				{
					Camera val2 = (((Object)(object)MainCamera.instance != (Object)null) ? MainCamera.instance : Camera.main);
					bool flag3 = postFxController != null && postFxController.ShouldHideHud;
					bool flag4 = flag3 || !config.IsHudAllowed || (flag2 && config.StreamHideHud);
					bool flag5 = flag3 || !config.IsEspAllowed || (flag2 && config.StreamHideEsp);
					if (!flag5)
					{
						try
						{
							espRenderer.Draw(val2);
						}
						catch
						{
							GraphicsDraw.EndGl();
							GraphicsDraw.ResetCamera();
						}
						try
						{
							tacticalSensors.DrawOverlay(val2, flag5);
						}
						catch
						{
							GraphicsDraw.EndGl();
							GraphicsDraw.ResetCamera();
						}
						try
						{
							weaponTools.DrawOverlay(val2);
						}
						catch
						{
						}
					}
					if (!flag3 && config.Is3dFxAllowed)
					{
						try
						{
							companionPet.DrawPetName(val2);
						}
						catch
						{
							GraphicsDraw.EndGl();
						}
					}
					try
					{
						lootThroughWall.DrawHighlight(val2, flag5, flag4);
					}
					catch
					{
						GraphicsDraw.EndGl();
					}
					try
					{
						throughWallInteract.DrawOverlay(val2, flag5, flag4);
					}
					catch
					{
						GraphicsDraw.EndGl();
					}
					try
					{
						hudOverlay.DrawWorldOverlay(val2, espRenderer, playerSurvival, targetSelector, combatFeedback, tacticalSensors, flag4, flag5, antiSpyModule, cameraTools, vehicleTools, playerIntel);
					}
					catch
					{
						GraphicsDraw.EndGl();
						GraphicsDraw.ResetCamera();
					}
					if (!flag4)
					{
						try
						{
							hudWidgets.Draw(config, featureSearchIndex, hudOverlay.Fps, antiSpyModule != null);
						}
						catch
						{
						}
					}
				}
				else
				{
					bool flag6 = !config.IsHudAllowed || (flag2 && config.StreamHideHud);
					hudOverlay.DrawMenuPreview(flag6, antiSpyModule);
					if (!flag6)
					{
						hudWidgets.Draw(config, featureSearchIndex, hudOverlay.Fps, antiSpyModule != null);
					}
				}
			}
			if (UiTheme.F0421 != null)
			{
				HandleRebindInput();
			}
			if (menuOpenAnim > 0.005f && config.IsUiAllowed)
			{
				if (config.MenuStyle == 1)
				{
					Color color = GUI.color;
					Matrix4x4 matrix = GUI.matrix;
					try
					{
						float num3 = Mathf.Clamp(config.MenuScale, 0.85f, 1.35f);
						if (Mathf.Abs(num3 - 1f) > 0.005f)
						{
							GUIUtility.ScaleAroundPivot(new Vector2(num3, num3), Vector2.zero);
						}
						clickGuiRenderer.Draw(config, backdropBlur, menuOpenAnim, hudOverlay.Fps, num3, BuildClickGuiCallbacks());
					}
					finally
					{
						GUI.matrix = matrix;
						GUI.color = color;
					}
				}
				else
				{
					FitWindowToScreen();
					if (draggingWindow)
					{
						if ((int)current.type == 3 && current.button == 0)
						{
							windowRect.x = Mathf.Round(mousePosition.x - F0211.x);
							windowRect.y = Mathf.Round(mousePosition.y - F0211.y);
							FitWindowToScreen();
							current.Use();
						}
						else if ((int)current.type == 1 || !Input.GetMouseButton(0))
						{
							draggingWindow = false;
							if ((int)current.type == 1)
							{
								current.Use();
							}
						}
					}
					float num4 = ((menuOpenAnim > 0.99f) ? 1f : menuOpenAnim);
					float num5 = ((num4 >= 0.995f) ? 1f : Mathf.Lerp(0.96f, 1f, FxTextureLibrary.EaseOutCubic(num4)));
					float num6 = Mathf.Clamp(config.MenuScale, 0.85f, 1.35f) * num5;
					Rect val3 = windowRect;
					Color color2 = GUI.color;
					Matrix4x4 matrix2 = GUI.matrix;
					try
					{
						if (Mathf.Abs(num6 - 1f) > 0.001f)
						{
							GUIUtility.ScaleAroundPivot(new Vector2(num6, num6), val3.center);
						}
						if (flag)
						{
							if (config.ShowBrandBackdrop)
							{
								UiTheme.DrawBrandBackdrop(val3, num4);
							}
							if ((Object)(object)UiTheme.F0396 != (Object)null)
							{
								GUI.color = new Color(1f, 1f, 1f, num4 * 0.68f);
								GUI.DrawTexture(new Rect(val3.x - 18f, val3.y - 12f, val3.width + 36f, val3.height + 38f), (Texture)(object)UiTheme.F0396);
							}
							if (config.MenuBlur && backdropBlur != null)
							{
								Matrix4x4 matrix3 = GUI.matrix;
								GUI.matrix = matrix2;
								try
								{
									GUI.color = Color.white;
									backdropBlur.M1634(ScaleRect(val3, num6), num4);
								}
								finally
								{
									GUI.matrix = matrix3;
								}
							}
						}
						GUI.color = new Color(1f, 1f, 1f, num4);
						GUI.BeginGroup(val3);
						try
						{
							Rect val4 = new Rect(0f, 0f, val3.width, val3.height);
							UiTheme.DrawStyleRect(val4, UiTheme.F0347, config.MenuBlur ? 0.88f : 1f);
							if (flag)
							{
								GraphicsDraw.FillRect(14f, 1f, val3.width - 28f, 1f, new Color(1f, 1f, 1f, 0.06f * num4));
							}
							if (config.ShowBrandBackdrop)
							{
								UiTheme.DrawBrandWatermark(val4, num4);
							}
							if (config.MenuParticles)
							{
								UiTheme.DrawMenuParticles(val4, num4);
							}
							if (config.MenuStyle == 2)
							{
								DrawTitleBar(new Rect(0f, 0f, val3.width, 48f), true);
								if ((int)current.type == 0 && current.button == 0)
								{
									val = new Rect(0f, 0f, val3.width, 48f);
									if (val.Contains(current.mousePosition))
									{
										draggingWindow = true;
										F0211 = mousePosition - windowRect.position;
										GUIUtility.keyboardControl = 0;
										current.Use();
									}
								}
								DrawTopTabBar(new Rect(8f, 52f, val3.width - 16f, 36f));
								DrawContentPane(new Rect(4f, 92f, val3.width - 8f, val3.height - 126f));
								DrawCompactStatusBar(new Rect(8f, val3.height - 32f, val3.width - 16f, 28f));
							}
							else
							{
								DrawSidebar(new Rect(6f, 6f, 198f, val3.height - 12f));
								float num7 = val3.width - 210f;
								DrawTitleBar(new Rect(210f, 0f, num7, 48f));
								if ((int)current.type == 0 && current.button == 0)
								{
									val = new Rect(0f, 0f, val3.width, 48f);
									if (val.Contains(current.mousePosition))
									{
										draggingWindow = true;
										F0211 = mousePosition - windowRect.position;
										GUIUtility.keyboardControl = 0;
										current.Use();
									}
								}
								DrawContentPane(new Rect(210f, 48f, num7, val3.height - 52f));
							}
							DrawToast(val4);
							if (((int)current.type == 0 || (int)current.type == 1 || (int)current.type == 6) && val4.Contains(current.mousePosition))
							{
								if ((int)current.type == 0)
								{
									GUIUtility.keyboardControl = 0;
								}
								current.Use();
							}
						}
						finally
						{
							GUI.EndGroup();
						}
					}
					finally
					{
						GUI.matrix = matrix2;
						GUI.color = color2;
					}
				}
			}
			if (flag)
			{
				PerformanceStats.ApplyGraphicsOptimizations(config);
				PerformanceStats.EndFrame(Time.unscaledDeltaTime);
				if (!flag2 || !config.StreamHideHud)
				{
					PerformanceStats.DrawPerformanceOverlay(config);
					notificationFeed.Draw(config);
				}
			}
			if (UiTheme.F0406)
			{
				UiTheme.F0406 = false;
				RebuildReservedHotkeys();
				config.Save();
				Notify("Shortcut cleared", "Keybind", 2);
			}
			if ((menuOpen & flag) && (Object)(object)UiTextureLibrary.cursorTexture != (Object)null)
			{
				Color color3 = GUI.color;
				GUI.color = Color.white;
				GUI.DrawTexture(new Rect(Mathf.Round(mousePosition.x) - 3f, Mathf.Round(mousePosition.y) - 3f, 32f, 32f), (Texture)(object)UiTextureLibrary.cursorTexture);
				GUI.color = color3;
			}
		}
		finally
		{
			if (num == 1 && streamProofOverlay != null)
			{
				streamProofOverlay.EndOverlayFrame();
			}
		}
	}

	private void RefreshTabActivity()
	{
		if (tabActivityFlags == null || tabActivityFlags.Length != F0078.Length)
		{
			tabActivityFlags = new bool[F0078.Length];
		}
		else
		{
			Array.Clear(tabActivityFlags, 0, tabActivityFlags.Length);
		}
		if (featureSearchIndex == null || config == null)
		{
			return;
		}
		IReadOnlyList<SettingsSearchIndex.T0154> entries = featureSearchIndex.Entries;
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		for (int i = 0; i < entries.Count; i++)
		{
			SettingsSearchIndex.T0154 t = entries[i];
			if (!isExternalMultiplayer || !t.F1539)
			{
				int f = t.F1535;
				if ((uint)f < (uint)tabActivityFlags.Length && !tabActivityFlags[f] && t.F1537 != null && t.F1537(config))
				{
					tabActivityFlags[f] = true;
				}
			}
		}
	}

	private void DrawSidebar(Rect P_0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Invalid comparison between Unknown and I4
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Invalid comparison between Unknown and I4
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		UiTheme.DrawStyleRect(P_0, UiTheme.F0348);
		DrawLogo(new Rect(P_0.x + 12f, P_0.y + 12f, 24f, 24f), UiTextureLibrary.F0058);
		UiTheme.DrawText(UiTheme.PixelRect(P_0.x + 42f, P_0.y + 11f, 144f, 26f), "thojyy.cc", UiTheme.F0376, UiTheme.F0337);
		GraphicsDraw.FillRect(P_0.x + 12f, P_0.y + 47f, P_0.width - 24f, 1f, UiTheme.F0342);
		int num = Mathf.Clamp(activeTab, 0, F0078.Length - 1);
		float num2 = P_0.y + 58f + (float)num * 36f;
		if (sidebarIndicatorY < 0f || Mathf.Abs(sidebarIndicatorY - num2) > 260f)
		{
			sidebarIndicatorY = num2;
		}
		else if ((int)current.type == 7)
		{
			float num3 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			sidebarIndicatorY = Mathf.Lerp(sidebarIndicatorY, num2, 1f - Mathf.Exp((0f - num3) * 28f));
		}
		if ((int)current.type == 7)
		{
			RefreshTabActivity();
			Rect val = UiTheme.PixelRect(P_0.x + 8f, sidebarIndicatorY, P_0.width - 16f, 32f);
			UiTheme.DrawStyleRect(val, UiTheme.F0357);
			GraphicsDraw.FillRect(val.x + 2f, val.y + 7f, 3f, val.height - 14f, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, GUI.color.a * 0.96f));
		}
		for (int i = 0; i < F0078.Length; i++)
		{
			MenuTab menuTab = F0078[i];
			Rect val2 = UiTheme.PixelRect(P_0.x + 8f, P_0.y + 58f + (float)i * 36f, P_0.width - 16f, 32f);
			bool flag = num == i;
			bool flag2 = val2.Contains(current.mousePosition);
			if ((int)current.type == 7)
			{
				if (!flag & flag2)
				{
					UiTheme.DrawStyleRect(val2, UiTheme.F0358);
				}
				bool num4 = tabActivityFlags != null && i < tabActivityFlags.Length && tabActivityFlags[i];
				Color val3;
				if (flag)
				{
					val3 = UiTheme.F0324;
				}
				else
				{
					val3 = (flag2 ? UiTheme.F0338 : UiTheme.F0339);
				}
				Color val4;
				if (flag)
				{
					val4 = UiTheme.F0337;
				}
				else
				{
					val4 = (flag2 ? UiTheme.F0338 : UiTheme.F0339);
				}
				UiTheme.DrawIcon(new Rect(val2.x + 11f, val2.y + 8f, 16f, 16f), menuTab.Icon(), val3);
				UiTheme.DrawText(UiTheme.PixelRect(val2.x + 35f, val2.y, val2.width - 52f, val2.height), menuTab.Title, flag ? UiTheme.F0380 : UiTheme.F0379, val4);
				if (num4)
				{
					UiTheme.DrawDot(new Rect(val2.xMax - 14f, val2.y + (val2.height - 6f) * 0.5f, 6f, 6f), flag ? UiTheme.F0337 : UiTheme.F0324);
				}
			}
			if (((int)current.type == 0 && current.button == 0) & flag2)
			{
				if (activeTab != i)
				{
					activeTab = i;
					searchQuery = "";
					savedResultsOnly = false;
					scrollPosition = 0f;
					scrollTarget = 0f;
					GUIUtility.keyboardControl = 0;
				}
				current.Use();
			}
		}
		float num5 = P_0.yMax - 42f;
		GraphicsDraw.FillRect(P_0.x + 12f, num5 - 6f, P_0.width - 24f, 1f, UiTheme.F0342);
		Rect val5 = UiTheme.PixelRect(P_0.x + 12f, num5, P_0.width - 24f, 34f);
		Color val6;
		if (config.MenuEnabled)
		{
			val6 = (WorldState.IsExternalMultiplayer ? UiTheme.F0343 : UiTheme.F0324);
		}
		else
		{
			val6 = UiTheme.F0340;
		}
		UiTheme.DrawDot(new Rect(val5.x + 2f, val5.y + (val5.height - 6f) * 0.5f, 6f, 6f), val6);
		UiTheme.DrawText(UiTheme.PixelRect(val5.x + 13f, val5.y, val5.width - 34f - 18f, val5.height), "Enabled", config.MenuEnabled ? UiTheme.F0380 : UiTheme.F0379, config.MenuEnabled ? UiTheme.F0337 : UiTheme.F0339);
		config.MenuEnabled = UiTheme.ToggleSwitch("sb_master", UiTheme.PixelRect(val5.xMax - 34f, val5.y + (val5.height - 19f) * 0.5f, 34f, 19f), config.MenuEnabled);
	}

	private void DrawTopTabBar(Rect P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Invalid comparison between Unknown and I4
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0348);
		Event current = Event.current;
		int num = F0078.Length;
		float num2 = (P_0.width - 8f - 4f * (float)(num - 1)) / (float)num;
		int num3 = Mathf.Clamp(activeTab, 0, num - 1);
		float num4 = P_0.x + 4f + (float)num3 * (num2 + 4f);
		if (tabBarIndicatorX < 0f || Mathf.Abs(tabBarIndicatorX - num4) > P_0.width)
		{
			tabBarIndicatorX = num4;
		}
		else if ((int)current.type == 7)
		{
			float num5 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			tabBarIndicatorX = Mathf.Lerp(tabBarIndicatorX, num4, 1f - Mathf.Exp((0f - num5) * 28f));
		}
		if ((int)current.type == 7)
		{
			RefreshTabActivity();
			Rect val = UiTheme.PixelRect(tabBarIndicatorX, P_0.y + 3f, num2, P_0.height - 6f);
			UiTheme.DrawStyleRect(val, UiTheme.F0357);
			float num6 = Mathf.Min(26f, Mathf.Max(12f, val.width * 0.36f));
			GraphicsDraw.FillRect(val.x + (val.width - num6) * 0.5f, val.yMax - 2.5f, num6, 2f, new Color(UiTheme.F0324.r, UiTheme.F0324.g, UiTheme.F0324.b, GUI.color.a * 0.96f));
		}
		for (int i = 0; i < num; i++)
		{
			MenuTab menuTab = F0078[i];
			Rect val2 = UiTheme.PixelRect(P_0.x + 4f + (float)i * (num2 + 4f), P_0.y + 3f, num2, P_0.height - 6f);
			bool flag = num3 == i;
			bool flag2 = val2.Contains(current.mousePosition);
			if ((int)current.type == 7)
			{
				if (!flag & flag2)
				{
					UiTheme.DrawStyleRect(val2, UiTheme.F0358);
				}
				bool num7 = tabActivityFlags != null && i < tabActivityFlags.Length && tabActivityFlags[i];
				Color val3;
				if (flag)
				{
					val3 = UiTheme.F0324;
				}
				else
				{
					val3 = (flag2 ? UiTheme.F0338 : UiTheme.F0339);
				}
				Color val4;
				if (flag)
				{
					val4 = UiTheme.F0337;
				}
				else
				{
					val4 = (flag2 ? UiTheme.F0338 : UiTheme.F0339);
				}
				UiTheme.DrawIcon(new Rect(val2.x + 8f, val2.y + (val2.height - 14f) * 0.5f, 14f, 14f), menuTab.Icon(), val3);
				UiTheme.DrawText(UiTheme.PixelRect(val2.x + 26f, val2.y, val2.width - 38f, val2.height), menuTab.Title, flag ? UiTheme.F0384 : UiTheme.F0383, val4);
				if (num7)
				{
					UiTheme.DrawDot(new Rect(val2.xMax - 11f, val2.y + (val2.height - 5f) * 0.5f, 5f, 5f), flag ? UiTheme.F0337 : UiTheme.F0324);
				}
			}
			if (((int)current.type == 0 && current.button == 0) & flag2)
			{
				if (activeTab != i)
				{
					activeTab = i;
					searchQuery = "";
					savedResultsOnly = false;
					scrollPosition = 0f;
					scrollTarget = 0f;
					GUIUtility.keyboardControl = 0;
				}
				current.Use();
			}
		}
	}

	private void DrawCompactStatusBar(Rect P_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawStyleRect(P_0, UiTheme.F0348);
		UiTheme.DrawText(UiTheme.PixelRect(P_0.x + 12f, P_0.y, 64f, P_0.height), "Enabled", UiTheme.F0385, config.MenuEnabled ? UiTheme.F0338 : UiTheme.F0339);
		config.MenuEnabled = UiTheme.ToggleSwitch("cmp_master", UiTheme.PixelRect(P_0.x + 76f, P_0.y + (P_0.height - 19f) * 0.5f, 34f, 19f), config.MenuEnabled);
		Rect val = UiTheme.PixelRect(P_0.xMax - 224f, P_0.y + 2f, 218f, P_0.height - 4f);
		int num = UiLayout.DrawPopupList("cmp_style_seg", val, config.MenuStyle, F0079, 3);
		if (num != config.MenuStyle)
		{
			config.MenuStyle = num;
			config.Save();
		}
	}

	private void DrawTitleBar(Rect P_0, bool P_1 = false)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Invalid comparison between Unknown and I4
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		MenuTab menuTab = F0078[Mathf.Clamp(activeTab, 0, F0078.Length - 1)];
		float num = P_0.xMax - 14f;
		if (featureSearchIndex.PinnedCount > 0 || savedResultsOnly)
		{
			num -= 68f;
			if (UiTheme.Button(UiTheme.PixelRect(num, P_0.y + 10f, 68f, 28f), "Saved", savedResultsOnly ? 1 : 0))
			{
				savedResultsOnly = !savedResultsOnly;
				scrollPosition = 0f;
				scrollTarget = 0f;
			}
			num -= 7f;
		}
		num -= 192f;
		Rect val = UiTheme.PixelRect(num, P_0.y + 10f, 192f, 28f);
		UiTheme.DrawStyleRect(val, UiTheme.F0350);
		UiTheme.DrawIcon(new Rect(val.x + 9f, val.y + 7f, 14f, 14f), UiTextureLibrary.F0071, UiTheme.F0339);
		bool flag = !string.IsNullOrEmpty(searchQuery);
		if (flag && UiTheme.Button(UiTheme.PixelRect(val.xMax - 23f, val.y + 4f, 20f, 20f), "x"))
		{
			searchQuery = "";
			flag = false;
			scrollPosition = 0f;
			scrollTarget = 0f;
			GUIUtility.keyboardControl = 0;
		}
		Rect val2 = UiTheme.PixelRect(val.x + 28f, val.y, val.width - (flag ? 54f : 36f), val.height);
		GUI.SetNextControlName("thojyy_global_search");
		string a = GUI.TextField(val2, searchQuery ?? "", 36, UiTheme.F0391);
		if (!string.Equals(a, searchQuery, StringComparison.Ordinal))
		{
			searchQuery = a;
			if (!string.IsNullOrEmpty(searchQuery))
			{
				savedResultsOnly = false;
			}
			scrollPosition = 0f;
			scrollTarget = 0f;
		}
		if (F0176)
		{
			GUI.FocusControl("thojyy_global_search");
			if ((int)Event.current.type == 7)
			{
				F0176 = false;
			}
		}
		if (string.IsNullOrEmpty(searchQuery) && GUI.GetNameOfFocusedControl() != "thojyy_global_search")
		{
			UiTheme.DrawText(val2, "Search...", UiTheme.F0385, UiTheme.F0340);
		}
		float num2 = P_0.x + 14f;
		if (P_1)
		{
			DrawLogo(new Rect(P_0.x + 14f, P_0.y + 13f, 22f, 22f), UiTextureLibrary.F0058);
			UiTheme.DrawText(UiTheme.PixelRect(P_0.x + 42f, P_0.y, 94f, 48f), "thojyy.cc", UiTheme.F0376, UiTheme.F0337);
			num2 = P_0.x + 142f;
		}
		string text;
		if (savedResultsOnly)
		{
			text = "Saved";
		}
		else
		{
			text = ((!string.IsNullOrEmpty(searchQuery?.Trim())) ? "Search" : menuTab.Title);
		}
		float num3 = Mathf.Max(80f, num - num2 - 12f);
		UiTheme.DrawText(UiTheme.PixelRect(num2, P_0.y, num3, P_0.height), text, UiTheme.F0375, UiTheme.F0337);
		GraphicsDraw.FillRect(P_0.x, P_0.yMax - 1f, P_0.width, 1f, UiTheme.F0342);
	}

	private void DrawToast(Rect P_0)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Event.current.type == 7 && !(toastTimer <= 0.01f) && !string.IsNullOrEmpty(toastText))
		{
			float num = Mathf.Clamp01(toastTimer / 0.3f);
			float num2 = Mathf.Clamp01((2.6f - toastTimer) / 0.12f);
			float num3 = num * num2;
			if (!(num3 <= 0.01f))
			{
				float num4 = Mathf.Clamp(UiTheme.F0379.CalcSize(new GUIContent(toastText)).x + 38f, 160f, P_0.width - 250f);
				bool flag = config.MenuStyle == 2;
				float num5 = (flag ? (P_0.width * 0.5f) : (210f + (P_0.width - 210f) * 0.5f));
				float num6 = (flag ? (P_0.height - 62f) : (P_0.height - 40f));
				Rect val = UiTheme.PixelRect(num5 - num4 * 0.5f, num6, num4, 28f);
				Color color = GUI.color;
				GUI.color = new Color(color.r, color.g, color.b, color.a * num3);
				UiTheme.DrawStyleRect(val, UiTheme.F0350);
				UiTheme.DrawDot(new Rect(val.x + 11f, val.y + 11f, 6f, 6f), UiTheme.F0324);
				UiTheme.DrawText(UiTheme.PixelRect(val.x + 23f, val.y, val.width - 32f, val.height), toastText, UiTheme.F0379, UiTheme.F0338);
				GUI.color = color;
			}
		}
	}

	private void DrawContentPane(Rect P_0)
	{
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Invalid comparison between Unknown and I4
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Invalid comparison between Unknown and I4
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		string text = searchQuery;
		bool flag = savedResultsOnly;
		if (!flag && string.IsNullOrEmpty(text?.Trim()) && activeTab >= 0 && activeTab <= 6)
		{
			Rect val = UiTheme.PixelRect(P_0.x + 12f, P_0.y + 8f, P_0.width - 24f, 34f);
			bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
			int num;
			int num2;
			switch (activeTab)
			{
			case 0:
				num = combatSubTab;
				num2 = UiLayout.DrawTabBar(val, F0099, combatSubTab, null, "sub_combat");
				break;
			case 1:
				num = visualsSubTab;
				num2 = UiLayout.DrawTabBar(val, F0100, visualsSubTab, null, "sub_visuals");
				break;
			case 2:
				num = chamsSubTab;
				num2 = UiLayout.DrawTabBar(val, F0104, chamsSubTab, null, "sub_chams");
				break;
			case 3:
				num = worldSubTab;
				num2 = UiLayout.DrawTabBar(val, F0107, worldSubTab, null, "sub_world");
				break;
			case 4:
				if (isExternalMultiplayer)
				{
					if (playerSubTab <= 0)
					{
						playerSubTab = 1;
					}
					num = Mathf.Clamp(playerSubTab - 1, 0, F0111.Length - 1);
					num2 = UiLayout.DrawTabBar(val, F0111, num, null, "sub_player");
				}
				else
				{
					num = playerSubTab;
					num2 = UiLayout.DrawTabBar(val, F0110, playerSubTab, null, "sub_player");
				}
				break;
			case 5:
				num = skinsSubTab;
				num2 = UiLayout.DrawTabBar(val, F0112, skinsSubTab, null, "sub_skins");
				break;
			default:
				toolsSubTab = Mathf.Clamp(toolsSubTab, 0, 2);
				num = toolsSubTab;
				num2 = UiLayout.DrawTabBar(val, isExternalMultiplayer ? F0114 : F0113, num, null, "sub_tools");
				break;
			}
			if (num2 != num)
			{
				switch (activeTab)
				{
				case 0:
					combatSubTab = num2;
					break;
				case 1:
					visualsSubTab = num2;
					break;
				case 2:
					chamsSubTab = num2;
					break;
				case 3:
					worldSubTab = num2;
					break;
				case 4:
					playerSubTab = (isExternalMultiplayer ? (num2 + 1) : num2);
					break;
				case 5:
					skinsSubTab = num2;
					break;
				default:
					toolsSubTab = Mathf.Clamp(num2, 0, 2);
					break;
				}
				scrollPosition = 0f;
				scrollTarget = 0f;
				GUIUtility.keyboardControl = 0;
			}
			P_0 = new Rect(P_0.x, P_0.y + 48f, P_0.width, P_0.height - 48f);
		}
		Event current = Event.current;
		float num3 = P_0.width - 6f;
		F0177.Begin(true, num3, 0f, P_0.height);
		DrawPaneBody(F0177, text, flag);
		F0177.End();
		float num4 = Mathf.Max(0f, F0177.TotalContentHeight - P_0.height);
		scrollTarget = Mathf.Clamp(scrollTarget, 0f, num4);
		if ((int)current.type == 7)
		{
			float num5 = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			scrollPosition = Mathf.Lerp(scrollPosition, scrollTarget, 1f - Mathf.Exp((0f - num5) * 28f));
		}
		scrollPosition = Mathf.Clamp(scrollPosition, 0f, num4);
		bool flag2 = P_0.Contains(current.mousePosition);
		bool f = UiTheme.F0397;
		UiTheme.F0397 = flag2;
		GUI.BeginClip(P_0);
		try
		{
			F0177.Begin(false, num3, scrollPosition, P_0.height);
			DrawPaneBody(F0177, text, flag);
			F0177.End();
		}
		finally
		{
			GUI.EndClip();
			UiTheme.F0397 = f;
		}
		if ((((int)current.type == 6) & flag2) && num4 > 0.5f)
		{
			scrollTarget = Mathf.Clamp(scrollTarget + current.delta.y * 30f, 0f, num4);
			current.Use();
		}
		if (num4 > 1f && (int)current.type == 7)
		{
			float num6 = P_0.height - 12f;
			float num7 = Mathf.Max(22f, num6 * (P_0.height / Math.Max(1f, F0177.TotalContentHeight)));
			float num8 = P_0.y + 6f + (num6 - num7) * (scrollPosition / num4);
			UiTheme.DrawStyleRect(UiTheme.PixelRect(P_0.xMax - 6f, num8, 3f, num7), UiTheme.F0371);
		}
	}

	private void DrawPaneBody(UiLayout P_0, string P_1, bool P_2)
	{
		if (P_2 || !string.IsNullOrEmpty(P_1?.Trim()))
		{
			P_0.ButtonRow(("Back", () =>
			{
				searchQuery = "";
				savedResultsOnly = false;
				scrollPosition = 0f;
				scrollTarget = 0f;
			}, 0), (P_2 ? "All Results" : $"Saved ({featureSearchIndex.PinnedCount})", () =>
			{
				savedResultsOnly = !P_2;
				scrollPosition = 0f;
				scrollTarget = 0f;
			}, P_2 ? 1 : 0));
			featureSearchIndex.DrawResults(P_0, P_1, P_2, NavigateToPage);
			return;
		}
		switch (activeTab)
		{
		case 0:
			DrawCombatTab(P_0);
			break;
		case 1:
			DrawVisualsTab(P_0);
			break;
		case 2:
			DrawChamsTab(P_0);
			break;
		case 3:
			DrawWorldTab(P_0);
			break;
		case 4:
			DrawPlayerTab(P_0);
			break;
		case 5:
			DrawSkinsTab(P_0);
			break;
		case 6:
			if (toolsSubTab == 0)
			{
				DrawToolsTab(P_0);
				break;
			}
			if (toolsSubTab == 1)
			{
				DrawPlayersPage(P_0);
				break;
			}
			if (WorldState.IsExternalMultiplayer)
			{
				DrawVehiclesPage(P_0);
				break;
			}
			P_0.BeginSection("Spawner & Tools");
			toolsSpawnCategory = P_0.Dropdown("tools_spn_grp", "Category", toolsSpawnCategory, F0115);
			P_0.EndSection();
			if (toolsSpawnCategory == 0)
			{
				DrawItemSpawnPage(P_0);
			}
			else if (toolsSpawnCategory == 1)
			{
				DrawVehiclesPage(P_0);
			}
			else
			{
				DrawZombiesPage(P_0);
			}
			break;
		default:
			DrawSettingsTab(P_0);
			break;
		}
	}

	private void NavigateToPage(int P_0, int P_1)
	{
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		activeTab = Mathf.Clamp(P_0, 0, F0078.Length - 1);
		switch (activeTab)
		{
		case 0:
			combatSubTab = Mathf.Clamp(P_1, 0, F0099.Length - 1);
			break;
		case 1:
			if (P_1 >= 20)
			{
				visualsSubTab = 1;
				visualsLootGroup = Mathf.Clamp(P_1 - 20, 0, F0103.Length - 1);
			}
			else if (P_1 >= 10)
			{
				visualsSubTab = 0;
				visualsEntityGroup = Mathf.Clamp(P_1 - 10, 0, F0101.Length - 1);
			}
			else
			{
				visualsSubTab = Mathf.Clamp(P_1, 0, F0100.Length - 1);
			}
			break;
		case 2:
			chamsSubTab = Mathf.Clamp(P_1, 0, F0104.Length - 1);
			break;
		case 3:
			worldSubTab = Mathf.Clamp(P_1, 0, F0107.Length - 1);
			break;
		case 4:
			playerSubTab = Mathf.Clamp(P_1, isExternalMultiplayer ? 1 : 0, F0110.Length - 1);
			break;
		case 5:
			skinsSubTab = Mathf.Clamp(P_1, 0, F0112.Length - 1);
			break;
		case 6:
			if (P_1 <= 0)
			{
				toolsSubTab = 0;
				break;
			}
			if (P_1 == 10)
			{
				toolsSubTab = 1;
				break;
			}
			toolsSubTab = 2;
			if (!isExternalMultiplayer)
			{
				toolsSpawnCategory = Mathf.Clamp(P_1 - 1, 0, F0115.Length - 1);
			}
			break;
		}
		searchQuery = "";
		savedResultsOnly = false;
		scrollPosition = 0f;
		scrollTarget = 0f;
		GUIUtility.keyboardControl = 0;
	}

	private void HandleRebindInput()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if (current == null || (int)current.type != 4 || (int)current.keyCode == 0)
		{
			return;
		}
		if ((int)current.keyCode == 27)
		{
			UiTheme.F0421 = null;
			current.Use();
		}
		else if (UiTheme.F0421 != "MenuKey" && current.keyCode == config.MenuKey)
		{
			UiTheme.F0421 = null;
			current.Use();
			ToggleMenu();
		}
		else if ((int)current.keyCode == 8 || (int)current.keyCode == 127)
		{
			if (UiTheme.F0421 != "MenuKey")
			{
				AssignHotkey(UiTheme.F0421, (KeyCode)0);
				Notify("Shortcut cleared");
			}
			UiTheme.F0421 = null;
			current.Use();
		}
		else
		{
			AssignHotkey(UiTheme.F0421, current.keyCode);
			Notify("Bound to " + UiTheme.GetKeyName(current.keyCode));
			UiTheme.F0421 = null;
			current.Use();
		}
	}

	private void AssignHotkey(string P_0, KeyCode P_1)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		if (P_0 != "MenuKey" && (int)P_1 != 0 && P_1 == config.MenuKey)
		{
			return;
		}
		switch (P_0)
		{
		case "MenuKey":
			if ((int)P_1 != 0)
			{
				config.MenuKey = P_1;
				config.HasDuplicateHotkeys();
			}
			break;
		case "MasterToggle":
			config.MasterToggleKey = P_1;
			break;
		case "PanicKey":
			config.PanicKey = P_1;
			break;
		case "EspMaster":
			config.EspMasterKey = P_1;
			break;
		case "ZombieEsp":
			config.ZombieEspKey = P_1;
			break;
		case "ItemEsp":
			config.ItemEspKey = P_1;
			break;
		case "VehicleEsp":
			config.VehicleEspKey = P_1;
			break;
		case "BarricadeEsp":
			config.BarricadeEspKey = P_1;
			break;
		case "Radar":
			config.RadarKey = P_1;
			break;
		case "ChamsMaster":
			config.ChamsMasterKey = P_1;
			break;
		case "Skybox":
			config.SkyboxKey = P_1;
			break;
		case "Fullbright":
			config.FullbrightKey = P_1;
			break;
		case "BuildAnywhere":
			config.BuildAnywhereKey = P_1;
			break;
		case "InfiniteAmmo":
			config.InfiniteAmmoKey = P_1;
			break;
		case "NoRecoil":
			config.NoRecoilKey = P_1;
			break;
		case "RapidFire":
			config.RapidFireKey = P_1;
			break;
		case "ExplosiveBullets":
			config.ExplosiveBulletsKey = P_1;
			break;
		case "OneHitKill":
			config.OneHitKillKey = P_1;
			break;
		case "SilentAim":
			config.SilentAimKey = P_1;
			break;
		case "AimAssist":
			config.AimAssistKey = P_1;
			break;
		case "Triggerbot":
			config.TriggerbotKey = P_1;
			break;
		case "SilentAimLock":
			config.SilentAimLockKey = P_1;
			break;
		case "FreezeZombies":
			config.FreezeZombiesKey = P_1;
			break;
		case "KillNearbyZombies":
			config.KillNearbyZombiesKey = P_1;
			break;
		case "GodMode":
			config.GodModeKey = P_1;
			break;
		case "Heal":
			config.HealKey = P_1;
			break;
		case "Fly":
			config.FlyKey = P_1;
			break;
		case "AirJump":
			config.AirJumpKey = P_1;
			break;
		case "Grapple":
			config.GrappleKey = P_1;
			break;
		case "Jesus":
			config.JesusKey = P_1;
			break;
		case "Nightvision":
			config.NightvisionKey = P_1;
			break;
		case "ThirdPerson":
			config.ThirdPersonKey = P_1;
			break;
		case "FreeLook":
			config.FreeLookKey = P_1;
			break;
		case "AutoPickup":
			config.AutoPickupKey = P_1;
			break;
		case "Zoom":
			config.ZoomKey = P_1;
			break;
		case "SlowMo":
			config.SlowMoKey = P_1;
			break;
		case "TpCrosshair":
			config.TeleportCrosshairKey = P_1;
			break;
		case "TpMarker":
			config.TeleportMarkerKey = P_1;
			break;
		case "VehicleGod":
			config.VehicleGodKey = P_1;
			break;
		case "VehicleBoost":
			config.VehicleBoostKey = P_1;
			break;
		case "VehicleJump":
			config.VehicleJumpKey = P_1;
			break;
		case "VehicleFly":
			config.VehicleFlyKey = P_1;
			break;
		case "UnlockVehicle":
			config.UnlockVehicleKey = P_1;
			break;
		case "PhotoStudio":
			config.PhotoStudioKey = P_1;
			break;
		case "PhotoCapture":
			config.PhotoCaptureKey = P_1;
			break;
		case "InspectWeapon":
			config.InspectWeaponKey = P_1;
			break;
		case "CleanScreen":
			config.CleanScreenKey = P_1;
			break;
		case "StreamSafe":
			config.StreamSafeKey = P_1;
			break;
		case "ObsMirror":
			config.ObsMirrorKey = P_1;
			break;
		case "AntiSpy":
			config.AntiSpyKey = P_1;
			break;
		case "Freecam":
			config.FreecamKey = P_1;
			break;
		case "MotionBlur":
			config.MotionBlurKey = P_1;
			break;
		case "ThroughWallLoot":
			config.ThroughWallLootKey = P_1;
			break;
		case "ThroughWallInteract":
			config.ThroughWallInteractKey = P_1;
			break;
		case "CrosshairRemover":
			config.CrosshairRemoverKey = P_1;
			break;
		}
		RebuildReservedHotkeys();
		config.Save();
	}

	private void RebuildReservedHotkeys()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I4, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected I4, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected I4, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected I4, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected I4, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected I4, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected I4, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected I4, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected I4, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected I4, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected I4, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected I4, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected I4, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected I4, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected I4, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected I4, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected I4, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected I4, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected I4, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected I4, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected I4, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected I4, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected I4, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected I4, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected I4, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected I4, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected I4, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected I4, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected I4, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected I4, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected I4, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected I4, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected I4, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected I4, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected I4, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected I4, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected I4, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected I4, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected I4, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected I4, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected I4, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected I4, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected I4, but got Unknown
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected I4, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected I4, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected I4, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected I4, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected I4, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.F0405.Clear();
		if (config == null)
		{
			return;
		}
		KeyCode[] array = new KeyCode[55]
		{
			(KeyCode)(int)config.MenuKey,
			(KeyCode)(int)config.MasterToggleKey,
			(KeyCode)(int)config.PanicKey,
			(KeyCode)(int)config.StreamSafeKey,
			(KeyCode)(int)config.ObsMirrorKey,
			(KeyCode)(int)config.AntiSpyKey,
			(KeyCode)(int)config.EspMasterKey,
			(KeyCode)(int)config.ZombieEspKey,
			(KeyCode)(int)config.ItemEspKey,
			(KeyCode)(int)config.VehicleEspKey,
			(KeyCode)(int)config.BarricadeEspKey,
			(KeyCode)(int)config.RadarKey,
			(KeyCode)(int)config.ChamsMasterKey,
			(KeyCode)(int)config.SkyboxKey,
			(KeyCode)(int)config.FullbrightKey,
			(KeyCode)(int)config.BuildAnywhereKey,
			(KeyCode)(int)config.InfiniteAmmoKey,
			(KeyCode)(int)config.NoRecoilKey,
			(KeyCode)(int)config.RapidFireKey,
			(KeyCode)(int)config.ExplosiveBulletsKey,
			(KeyCode)(int)config.OneHitKillKey,
			(KeyCode)(int)config.SilentAimKey,
			(KeyCode)(int)config.AimAssistKey,
			(KeyCode)(int)config.TriggerbotKey,
			(KeyCode)(int)config.SilentAimLockKey,
			(KeyCode)(int)config.FreezeZombiesKey,
			(KeyCode)(int)config.KillNearbyZombiesKey,
			(KeyCode)(int)config.GodModeKey,
			(KeyCode)(int)config.HealKey,
			(KeyCode)(int)config.FlyKey,
			(KeyCode)(int)config.AirJumpKey,
			(KeyCode)(int)config.GrappleKey,
			(KeyCode)(int)config.JesusKey,
			(KeyCode)(int)config.NightvisionKey,
			(KeyCode)(int)config.ThirdPersonKey,
			(KeyCode)(int)config.FreeLookKey,
			(KeyCode)(int)config.AutoPickupKey,
			(KeyCode)(int)config.ZoomKey,
			(KeyCode)(int)config.SlowMoKey,
			(KeyCode)(int)config.FreecamKey,
			(KeyCode)(int)config.MotionBlurKey,
			(KeyCode)(int)config.ThroughWallLootKey,
			(KeyCode)(int)config.ThroughWallInteractKey,
			(KeyCode)(int)config.TeleportCrosshairKey,
			(KeyCode)(int)config.TeleportMarkerKey,
			(KeyCode)(int)config.VehicleGodKey,
			(KeyCode)(int)config.VehicleBoostKey,
			(KeyCode)(int)config.VehicleJumpKey,
			(KeyCode)(int)config.VehicleFlyKey,
			(KeyCode)(int)config.UnlockVehicleKey,
			(KeyCode)(int)config.PhotoStudioKey,
			(KeyCode)(int)config.PhotoCaptureKey,
			(KeyCode)(int)config.InspectWeaponKey,
			(KeyCode)(int)config.CleanScreenKey,
			(KeyCode)(int)config.CrosshairRemoverKey
		};
		HashSet<KeyCode> hashSet = new HashSet<KeyCode>();
		foreach (KeyCode val in array)
		{
			if ((int)val != 0 && !hashSet.Add(val))
			{
				UiTheme.F0405.Add(val);
			}
		}
	}

	private void DrawCombatTab(UiLayout P_0)
	{
		if (combatSubTab == 0)
		{
			P_0.BeginSection("Silent Aim", targetSelector.HasTarget ? $"{targetSelector.LockedDistanceMeters}m" : null);
			config.SilentAim = P_0.Keybind("SilentAim", "Silent Aim", config.SilentAim, ref config.SilentAimKey);
			config.SilentAimPriority = P_0.Dropdown("sa_prio", "Priority", config.SilentAimPriority, AimTargeting.PriorityNames);
			config.SilentAimBone = P_0.Dropdown("sa_bone", "Hitbox", config.SilentAimBone, F0127);
			if (config.SilentAimBone == 2)
			{
				config.SilentAimHeadshotRate = P_0.Slider("sa_hs", "Headshot Rate", config.SilentAimHeadshotRate, 0f, 100f, "0", "%");
			}
			config.SilentAimHitChance = P_0.Slider("sa_hc", "Hit Chance", config.SilentAimHitChance, 25f, 100f, "0", "%");
			config.SilentAimMaxDistance = P_0.Slider("sa_dist", "Max Distance", config.SilentAimMaxDistance, 25f, 450f, "0", "m");
			config.SilentAimFov = P_0.Slider("sa_fov", "FOV Radius", config.SilentAimFov, 25f, 450f, "0", "px");
			P_0.Separator();
			config.SilentAimVisibleOnly = P_0.Toggle("sa_vis", "Visible Only (LOS)", config.SilentAimVisibleOnly);
			config.SilentAimSpreadless = P_0.Toggle("sa_spr", "Compensate Shot Spread", config.SilentAimSpreadless);
			config.SilentAimAutoShoot = P_0.Toggle("sa_auto", "Auto Fire", config.SilentAimAutoShoot);
			config.SilentAimShowFov = P_0.Toggle("sa_sfov", "Show FOV Circle", config.SilentAimShowFov);
			config.SilentAimShowTarget = P_0.Toggle("sa_stgt", "Show Target Line", config.SilentAimShowTarget);
			if (config.SilentAimVisibleOnly && config.Wallbang && WorldState.InSingleplayerWorld)
			{
				P_0.Paragraph("Visible Only blocks shooting occluded targets; disable it to use Wallbang.");
			}
			if (config.SilentAimAutoShoot && config.Triggerbot)
			{
				P_0.Paragraph("Auto Fire takes priority over Crosshair Triggerbot while Silent Aim has a lock.");
			}
			P_0.EndSection();
			P_0.BeginSection("Target Filters", "Shared by Silent Aim & Aim Assist");
			config.SilentAimPlayers = P_0.Toggle("sa_ply", "Players", config.SilentAimPlayers);
			config.IgnoreGroupMembers = P_0.Toggle("sa_grp", "Ignore Group & Friends", config.IgnoreGroupMembers);
			config.SilentAimZombies = P_0.Toggle("sa_zmb", "Zombies", config.SilentAimZombies);
			if (config.SilentAimZombies)
			{
				config.SilentAimPrioritizeMega = P_0.Toggle("sa_mega", "Prioritize Mega / Boss", config.SilentAimPrioritizeMega);
			}
			config.SilentAimAnimals = P_0.Toggle("sa_ani", "Animals", config.SilentAimAnimals);
			P_0.EndSection();
			P_0.BeginSection("Body & Hitbox Scale", "Client-side");
			config.HitboxExpander = P_0.Toggle("sa_hb", "Head Hitbox Scale", config.HitboxExpander);
			if (config.HitboxExpander)
			{
				config.HitboxScale = P_0.Slider("sa_hbs", "Head Scale", config.HitboxScale, 1f, 4f, "0.00", "x");
			}
			config.CharacterScaleEnabled = P_0.Toggle("sa_cscale", "Character Size Scale", config.CharacterScaleEnabled);
			if (config.CharacterScaleEnabled)
			{
				config.CharacterScale = P_0.Slider("sa_cscl", "Body Scale", config.CharacterScale, 0.5f, 2.5f, "0.00", "x");
				config.CharacterScalePlayers = P_0.Toggle("sa_csp", "Scale Players", config.CharacterScalePlayers);
				config.CharacterScaleZombies = P_0.Toggle("sa_csz", "Scale Zombies", config.CharacterScaleZombies);
				config.CharacterScaleAnimals = P_0.Toggle("sa_csa", "Scale Animals", config.CharacterScaleAnimals);
				if (config.HitboxExpander)
				{
					P_0.Paragraph("Both Head Hitbox Scale and Body Scale stack on the head bone.");
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Legit Aim & Triggerbot");
			config.AimAssist = P_0.Keybind("AimAssist", "Smooth Aim Assist", config.AimAssist, ref config.AimAssistKey);
			if (config.AimAssist)
			{
				if (config.SilentAim)
				{
					P_0.Paragraph("Silent Aim is also active â€” Aim Assist pulls camera separately while engaged.");
				}
				config.AimAssistGate = P_0.Dropdown("aa_gate", "Activation", config.AimAssistGate, F0129);
				config.AimAssistBone = P_0.Dropdown("aa_bone", "Hitbox", config.AimAssistBone, F0128);
				config.AimAssistFov = P_0.Slider("aa_fov", "Assist FOV", config.AimAssistFov, 20f, 300f, "0", "px");
				config.AimAssistSmoothing = P_0.Slider("aa_sm", "Smoothing", config.AimAssistSmoothing, 1.5f, 18f, "0.0");
				config.AimAssistShowFov = P_0.Toggle("aa_ring", "Show Assist FOV", config.AimAssistShowFov);
			}
			P_0.Separator();
			config.Triggerbot = P_0.Keybind("Triggerbot", "Crosshair Triggerbot", config.Triggerbot, ref config.TriggerbotKey);
			if (config.Triggerbot)
			{
				config.TriggerbotHeadOnly = P_0.Toggle("tb_head", "Headshot Only", config.TriggerbotHeadOnly);
				config.TriggerbotDelayMs = P_0.Slider("tb_dly", "Reaction Delay", config.TriggerbotDelayMs, 0f, 250f, "0", "ms");
			}
			P_0.EndSection();
			P_0.BeginSection("Target Selector");
			P_0.KeybindCompact("SilentAimLock", "Pin Crosshair Target", ref config.SilentAimLockKey);
			if (targetSelector.PinnedCount + targetSelector.IgnoredCount > 0)
			{
				P_0.Button("Clear Overrides", () =>
				{
					targetSelector.ClearPinsAndIgnores();
					Notify("Cleared target pins");
				}, 2);
			}
			IReadOnlyList<AimTargeting.T0161> F0235 = targetSelector.GetCandidates();
			P_0.CustomRow("sa_targets", 210f, F0235.Count, 28f, (int index, Rect val) =>
			{
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0109: Unknown result type (might be due to invalid IL or missing references)
				//IL_010e: Unknown result type (might be due to invalid IL or missing references)
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0140: Unknown result type (might be due to invalid IL or missing references)
				//IL_0168: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				//IL_018d: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0192: Unknown result type (might be due to invalid IL or missing references)
				//IL_0186: Unknown result type (might be due to invalid IL or missing references)
				//IL_017f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0232: Unknown result type (might be due to invalid IL or missing references)
				//IL_024a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Unknown result type (might be due to invalid IL or missing references)
				//IL_0254: Unknown result type (might be due to invalid IL or missing references)
				//IL_0295: Unknown result type (might be due to invalid IL or missing references)
				AimTargeting.T0161 t = F0235[index];
				bool flag = UiTheme.F0397 && val.Contains(Event.current.mousePosition);
				if (t.IsCurrentLock || t.IsPinned)
				{
					UiTheme.DrawStyleRect(val, UiTheme.F0357);
				}
				else if (flag)
				{
					UiTheme.DrawStyleRect(val, UiTheme.F0359);
				}
				Color val2 = (t.IsPinned ? UiTheme.F0345 : (t.IsIgnored ? UiTheme.F0346 : (t.IsCurrentLock ? UiTheme.F0324 : (t.Visible ? UiTheme.F0343 : UiTheme.F0340))));
				UiTheme.DrawDot(new Rect(val.x + 8f, val.y + (val.height - 6f) * 0.5f, 6f, 6f), val2);
				Rect val3 = UiTheme.PixelRect(val.xMax - 46f, val.y + 3f, 42f, val.height - 6f);
				Rect val4 = UiTheme.PixelRect(val3.x - 52f, val.y + 3f, 48f, val.height - 6f);
				Rect val5 = UiTheme.PixelRect(val4.x - 68f - 4f, val.y, 68f, val.height);
				Color val6 = (t.IsIgnored ? UiTheme.F0340 : (t.IsCurrentLock ? UiTheme.F0337 : UiTheme.F0338));
				GUIStyle val7 = ((t.IsCurrentLock || t.IsPinned) ? UiTheme.F0380 : UiTheme.F0379);
				UiTheme.DrawText(UiTheme.PixelRect(val.x + 19f, val.y, Mathf.Max(20f, val5.x - (val.x + 21f)), val.height), t.Name, val7, val6);
				string text = $"{Mathf.RoundToInt(t.DistanceM)}m  {Mathf.RoundToInt(t.HpRatio * 100f)}%";
				UiTheme.DrawText(val5, text, UiTheme.F0386, t.IsIgnored ? UiTheme.F0340 : UiTheme.F0339);
				if (UiTheme.Button(val4, t.IsPinned ? "Unpin" : "Pin", t.IsPinned ? 1 : 0))
				{
					targetSelector.TogglePin(t.InstanceId);
				}
				if (UiTheme.Button(val3, t.IsIgnored ? "Use" : "Skip", t.IsIgnored ? 2 : 0))
				{
					targetSelector.ToggleIgnore(t.InstanceId);
				}
			});
			P_0.EndSection();
			return;
		}
		if (combatSubTab == 1)
		{
			bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
			P_0.BeginSection("Handling & Firing");
			config.NoRecoil = P_0.Keybind("NoRecoil", "Recoil Control (RCS)", config.NoRecoil, ref config.NoRecoilKey);
			if (config.NoRecoil)
			{
				config.RecoilControlPercent = P_0.Slider("w_rcspct", "Recoil Control %", config.RecoilControlPercent, 0f, 100f, "0", "%");
			}
			config.NoSpread = P_0.Toggle("w_spr", "No Spread", config.NoSpread);
			config.NoSway = P_0.Toggle("w_sway", "No Sway", config.NoSway);
			config.NoFlinch = P_0.Toggle("w_fln", "No Flinch", config.NoFlinch);
			if (!isExternalMultiplayer)
			{
				P_0.Separator();
				config.InfiniteAmmo = P_0.Keybind("InfiniteAmmo", "Infinite Ammo", config.InfiniteAmmo, ref config.InfiniteAmmoKey);
				config.InfiniteDurability = P_0.Toggle("w_dur", "Infinite Durability", config.InfiniteDurability);
				config.RapidFire = P_0.Keybind("RapidFire", "Rapid Fire", config.RapidFire, ref config.RapidFireKey);
				if (config.RapidFire)
				{
					config.FireRateMultiplier = P_0.Slider("w_rpm", "Fire Rate", config.FireRateMultiplier, 1.2f, 6f, "0.0", "x");
				}
				config.ForceFullAuto = P_0.Toggle("w_auto", "Full Auto", config.ForceFullAuto);
				config.InstantReload = P_0.Toggle("w_rel", "Instant Reload", config.InstantReload);
				config.AutoReload = P_0.Toggle("w_arel", "Auto Reload", config.AutoReload);
				config.InstantAds = P_0.Toggle("w_ads", "Instant ADS", config.InstantAds);
				config.InstantEquip = P_0.Toggle("w_eqp", "Quick Switch", config.InstantEquip);
				config.NoGunJam = P_0.Toggle("w_jam", "Prevent Jamming", config.NoGunJam);
			}
			else
			{
				P_0.Paragraph("Ammo, Fire Rate, Reload, ADS, Jam & Ballistics modifiers are server-checked in MP (SP only).");
			}
			P_0.EndSection();
			if (!isExternalMultiplayer)
			{
				P_0.BeginSection("Damage & Ballistics");
				config.OneHitKillPvE = P_0.Keybind("OneHitKill", "One-Hit PvE", config.OneHitKillPvE, ref config.OneHitKillKey);
				if (!config.OneHitKillPvE)
				{
					config.PvEDamageMultiplier = P_0.Slider("w_dmg", "Damage Multiplier", config.PvEDamageMultiplier, 1f, 25f, "0.0", "x");
				}
				config.AlwaysStunZombies = P_0.Toggle("w_stun", "Always Stagger", config.AlwaysStunZombies);
				config.DamagePopups = P_0.Toggle("w_pop", "Damage Numbers", config.DamagePopups);
				config.NoBulletDrop = P_0.Toggle("w_drop", "No Bullet Drop", config.NoBulletDrop);
				config.ExtendedRange = P_0.Toggle("w_rng", "Extended Range", config.ExtendedRange);
				config.Wallbang = P_0.Toggle("w_wb", "Wallbang", config.Wallbang);
				if (config.Wallbang)
				{
					config.WallbangThickness = P_0.Slider("w_wbt", "Cover Depth", config.WallbangThickness, 1f, 15f, "0.0", "m");
					if (config.SilentAimVisibleOnly)
					{
						P_0.Paragraph("Silent Aim Visible Only is enabled â€” disable it in Aim tab for covered Wallbang.");
					}
				}
				config.DemolitionBullets = P_0.Toggle("w_demo", "Demolition Rounds", config.DemolitionBullets);
				config.ExplosiveBullets = P_0.Keybind("ExplosiveBullets", "Explosive Rounds", config.ExplosiveBullets, ref config.ExplosiveBulletsKey);
				if (config.ExplosiveBullets)
				{
					config.ExplosionRadius = P_0.Slider("w_expr", "Blast Radius", config.ExplosionRadius, 2f, 18f, "0.0", "m");
				}
				config.KnockbackMultiplier = P_0.Slider("w_kb", "Ragdoll Force", config.KnockbackMultiplier, 1f, 20f, "0.0", "x");
				if (P_0.Foldout("w_rag_mat", "Ragdoll Material"))
				{
					DrawRagdollEffectButtons(P_0);
				}
				P_0.EndSection();
			}
			P_0.NextColumn();
			P_0.BeginSection("Tracers & Hitmarkers");
			config.BulletTracers = P_0.Toggle("w_trc", "Bullet Tracers", config.BulletTracers);
			if (config.BulletTracers)
			{
				DrawSegmentedButtons(P_0, F0089, ref config.BulletTracerStyle);
				if (config.BulletTracerStyle != 5)
				{
					config.BulletTracerColorIdx = P_0.ColorSwatchRow("Color", config.BulletTracerColorIdx);
				}
				config.BulletTracerDuration = P_0.Slider("w_tdur", "Duration", config.BulletTracerDuration, 0.15f, 3f, "0.00", "s");
				config.BulletTracerWidth = P_0.Slider("w_twid", "Width", config.BulletTracerWidth, 0.015f, 0.18f, "0.000");
				config.BulletImpactRing = P_0.Toggle("w_tring", "Impact Ring", config.BulletImpactRing);
			}
			config.Hitmarkers = P_0.Toggle("w_hm", "Hitmarkers", config.Hitmarkers);
			P_0.EndSection();
			if (!isExternalMultiplayer)
			{
				P_0.BeginSection("Melee Combat");
				config.MeleeReach = P_0.Toggle("m_rch", "Extended Melee Reach", config.MeleeReach);
				if (config.MeleeReach)
				{
					config.MeleeReachMeters = P_0.Slider("m_rchm", "Reach Distance", config.MeleeReachMeters, 2.5f, 14f, "0.0", "m");
				}
				config.FastMelee = P_0.Toggle("m_fst", "Fast Swing", config.FastMelee);
				config.MeleeAura = P_0.Toggle("m_aur", "Melee Aura", config.MeleeAura);
				if (config.MeleeAura)
				{
					config.MeleeAuraRadius = P_0.Slider("m_aurr", "Aura Radius", config.MeleeAuraRadius, 2.5f, 12f, "0.0", "m");
				}
				P_0.EndSection();
			}
			return;
		}
		if (combatSubTab == 2)
		{
			combatFeedback.M1213();
			string[] F237 = combatFeedback.SoundNames;
			int num = ((F237 != null) ? F237.Length : 0);
			P_0.BeginSection("Hit & Kill Sounds");
			config.HitSoundEnabled = P_0.Toggle("snd_hit_on", "Hit Sound", config.HitSoundEnabled);
			config.KillSoundEnabled = P_0.Toggle("snd_kil_on", "Kill Sound", config.KillSoundEnabled);
			soundPickerTarget = P_0.Dropdown("snd_tgt", "Select For", soundPickerTarget, F0126);
			P_0.CustomRow("snd_bank", 230f, num, 27f, (int num2, Rect val2) =>
			{
				//IL_010d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0112: Unknown result type (might be due to invalid IL or missing references)
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
				bool flag = config.HitSoundEnabled && num2 == config.HitSoundIndex;
				bool flag2 = config.KillSoundEnabled && num2 == config.KillSoundIndex;
				string text = ((flag & flag2) ? "Hit+Kill" : (flag ? "Hit" : (flag2 ? "Kill" : null)));
				bool flag3 = (soundPickerTarget == 0 && num2 == config.HitSoundIndex) || (soundPickerTarget == 1 && num2 == config.KillSoundIndex);
				Nullable val = (flag2 ? new Nullable(Color32.op_Implicit(UiTheme.F0322[4].Color)) : (flag ? new Nullable(UiTheme.F0324) : ((Nullable)null)));
				if (P_0.ListItem(val2, F237[num2], text, val, flag3))
				{
					if (soundPickerTarget == 0)
					{
						config.HitSoundIndex = num2;
						config.HitSoundEnabled = true;
						combatFeedback.PreviewSound(num2, config.HitSoundVolume, config.HitSoundPitch);
					}
					else
					{
						config.KillSoundIndex = num2;
						config.KillSoundEnabled = true;
						combatFeedback.PreviewSound(num2, config.KillSoundVolume, config.KillSoundPitch);
					}
				}
			});
			if ((config.HitSoundEnabled || config.KillSoundEnabled) && P_0.Foldout("snd_vol_tune", "Volume & Pitch"))
			{
				if (config.HitSoundEnabled)
				{
					config.HitSoundVolume = P_0.Slider("snd_hv", "Hit Volume", config.HitSoundVolume, 0.05f, 1.5f, "0.00", "x");
					config.HitSoundPitch = P_0.Slider("snd_hp", "Hit Pitch", config.HitSoundPitch, 0.5f, 1.8f, "0.00", "x");
					config.HitSoundHeadshotBoost = P_0.Toggle("snd_hsb", "Headshot Pitch Boost", config.HitSoundHeadshotBoost);
				}
				if (config.KillSoundEnabled)
				{
					config.KillSoundVolume = P_0.Slider("snd_kv", "Kill Volume", config.KillSoundVolume, 0.05f, 1.5f, "0.00", "x");
					config.KillSoundPitch = P_0.Slider("snd_kp", "Kill Pitch", config.KillSoundPitch, 0.5f, 1.8f, "0.00", "x");
				}
			}
			P_0.ButtonRow(("Test Hit", () =>
			{
				combatFeedback.PreviewSound(config.HitSoundIndex, config.HitSoundVolume, config.HitSoundPitch);
			}, 0), ("Test Kill", () =>
			{
				combatFeedback.PreviewSound(config.KillSoundIndex, config.KillSoundVolume, config.KillSoundPitch);
			}, 0), ("Reload", () =>
			{
				combatFeedback.ReloadSounds();
				Notify($"Loaded {combatFeedback.SoundCount} sounds");
			}, 1));
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Impact & Kill FX");
			config.HitEffectEnabled = P_0.Toggle("fx_hit_on", "Hit Impact FX", config.HitEffectEnabled);
			if (config.HitEffectEnabled)
			{
				DrawSegmentedButtons(P_0, HitFeedback.F0825, ref config.HitEffectStyle);
				config.HitEffectColorIdx = P_0.ColorSwatchRow("Hit Color", config.HitEffectColorIdx);
			}
			config.KillEffectEnabled = P_0.Toggle("fx_kil_on", "Kill Finisher FX", config.KillEffectEnabled);
			if (config.KillEffectEnabled)
			{
				DrawSegmentedButtons(P_0, HitFeedback.F0826, ref config.KillEffectStyle);
				config.KillEffectColorIdx = P_0.ColorSwatchRow("Kill Color", config.KillEffectColorIdx);
			}
			config.AnimeHitFx = P_0.Toggle("fx_anime", "Impact Text FX", config.AnimeHitFx);
			config.DissolveDeathEffect = P_0.Toggle("fx_dis_on", "Dissolve Death", config.DissolveDeathEffect);
			if (config.DissolveDeathEffect)
			{
				config.DissolveColorIdx = P_0.ColorSwatchRow("Ember Color", config.DissolveColorIdx);
				config.DissolveSpeed = P_0.Slider("fx_dis_spd", "Speed", config.DissolveSpeed, 0.35f, 3f, "0.00", "x");
			}
			P_0.Button("Preview Kill FX", () =>
			{
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				if ((Object)(object)Player.LocalPlayer != (Object)null)
				{
					Transform transform = ((Component)Player.LocalPlayer).transform;
					combatFeedback.PreviewHitFx(transform.position + transform.forward * 4f + Vector3.up * 0.2f);
				}
				else
				{
					Notify("Enter Singleplayer to preview 3D FX");
				}
			}, 1);
			P_0.EndSection();
			P_0.BeginSection("Announcer");
			config.KillstreakAnnouncer = P_0.Toggle("ann_on", "Killstreak Announcer", config.KillstreakAnnouncer);
			if (config.KillstreakAnnouncer)
			{
				config.AnnouncerVolume = P_0.Slider("ann_vol", "Volume", config.AnnouncerVolume, 0.1f, 1.5f, "0.00", "x");
				P_0.ButtonRow(("Test", () =>
				{
					combatFeedback.ClearFx();
				}, 0), ("Reload", () =>
				{
					combatFeedback.ReloadAnnouncer();
					Notify($"Announcer clips: {combatFeedback.AnnouncerCustomCount}");
				}, 1));
			}
			P_0.EndSection();
			return;
		}
		bool isExternalMultiplayer2 = WorldState.IsExternalMultiplayer;
		P_0.BeginSection("Weapon Cosmetics");
		config.WeaponCharm = P_0.Toggle("wcos_chm", "Weapon Charm", config.WeaponCharm);
		if (config.WeaponCharm)
		{
			DrawSegmentedButtons(P_0, CharmRenderer.CharmNames, ref config.WeaponCharmStyle);
			config.WeaponCharmColorIdx = P_0.ColorSwatchRow("Charm Color", config.WeaponCharmColorIdx);
		}
		config.StatTrakEnabled = P_0.Toggle("wcos_st", $"StatTrak ({config.StatTrakTotalKills})", config.StatTrakEnabled);
		if (config.StatTrakEnabled)
		{
			config.StatTrakColorIdx = P_0.ColorSwatchRow("LED Color", config.StatTrakColorIdx);
			P_0.Button("Reset Counter", () =>
			{
				config.StatTrakTotalKills = 0;
				Notify("StatTrak reset");
			}, 2);
		}
		config.CustomMuzzleFlash = P_0.Toggle("wcos_mf", "Muzzle Flash", config.CustomMuzzleFlash);
		if (config.CustomMuzzleFlash)
		{
			DrawSegmentedButtons(P_0, CharmRenderer.TrailNames, ref config.MuzzleFlashStyle);
			config.MuzzleFlashColorIdx = P_0.ColorSwatchRow("Flash Color", config.MuzzleFlashColorIdx);
		}
		P_0.KeybindCompact("InspectWeapon", "Inspect Key", ref config.InspectWeaponKey);
		config.InspectWeaponSpin = P_0.Toggle("wcos_ispin", "Orbit While Inspecting", config.InspectWeaponSpin);
		P_0.Button("Inspect Weapon", () =>
		{
			weaponCharm.M2357();
		}, 1);
		P_0.EndSection();
		P_0.NextColumn();
		if (!isExternalMultiplayer2)
		{
			ItemGunAsset heldGun = weaponTools.HeldGun;
			P_0.BeginSection("Attachments & Ammo", (heldGun != null) ? ((ItemAsset)heldGun).itemName : null);
			if (heldGun == null)
			{
				P_0.Paragraph("Equip a firearm to manage attachments & magazines.");
			}
			else
			{
				P_0.ButtonRow(("+5 Magazines", () =>
				{
					weaponTools.AddDefaultMagazine(5);
				}, 1), ("Detach Slot", () =>
				{
					weaponTools.EquipAttachment(weaponTools.F2287, 0);
				}, 0));
				weaponTools.F2287 = P_0.Dropdown("att_slot", "Slot", weaponTools.F2287, F0091);
				weaponTools.F2288 = P_0.InputField("att_q", weaponTools.F2288, "Filter attachments");
				if (!P_0.MeasureOnly)
				{
					weaponTools.M2448();
				}
				P_0.CustomRow("att_list", 240f, weaponTools.CompatibleAttachments.Count, 27f, (int index, Rect val2) =>
				{
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Expected I4, but got Unknown
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					//IL_0036: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					ItemCaliberAsset val = weaponTools.CompatibleAttachments[index];
					Color value = PlayerInfoEsp.rarityColors[Mathf.Clamp((int)((ItemAsset)val).rarity, 0, PlayerInfoEsp.rarityColors.Length - 1)];
					if (P_0.ListItem(val2, ((ItemAsset)val).itemName, "#" + ((Asset)val).id, value))
					{
						weaponTools.EquipAttachment(weaponTools.F2287, ((Asset)val).id);
					}
				});
			}
			P_0.EndSection();
		}
		else
		{
			P_0.BeginSection("Attachments & Ammo");
			P_0.Paragraph("Attachment & magazine spawning is restricted to Singleplayer; Weapon Cosmetics still work in MP.");
			P_0.EndSection();
		}
	}

	private void ToggleEspOption(UiLayout P_0, string P_1, string P_2, ref bool P_3)
	{
		bool flag = P_3;
		P_3 = P_0.Toggle(P_1, P_2, flag);
		if (P_3 != flag)
		{
			config.SyncEspMaster();
		}
	}

	private void ToggleEspOptionWithHotkey(UiLayout P_0, string P_1, string P_2, ref bool P_3, ref KeyCode P_4)
	{
		bool flag = P_3;
		P_3 = P_0.Keybind(P_1, P_2, flag, ref P_4);
		if (P_3 != flag)
		{
			config.SyncEspMaster();
		}
	}

	private void DrawEspStyleCard(UiLayout P_0)
	{
		P_0.BeginSection("ESP Style");
		if (P_0.Foldout("vis_global_style", "Layout, Box & Snaplines"))
		{
			P_0.Paragraph("ESP Layout");
			DrawSegmentedButtons(P_0, F0085, ref config.EspStyle, 2);
			P_0.Paragraph("Box Style");
			DrawSegmentedButtons(P_0, F0084, ref config.BoxStyle);
			config.EspBoxFill = P_0.Toggle("esp_fill", "Box Fill", config.EspBoxFill);
			config.SkeletonThickness = P_0.Slider("esp_skel_w", "Skeleton Width", config.SkeletonThickness, 1.2f, 4.2f, "0.0", " px");
			config.EspColorMode = P_0.Dropdown("esp_col", "Colors", config.EspColorMode, F0088);
			DrawSegmentedButtons(P_0, F0086, ref config.SnaplineStyle);
			config.SnaplineOrigin = P_0.Dropdown("esp_orig", "Snapline Origin", config.SnaplineOrigin, F0087);
		}
		P_0.EndSection();
	}

	private void DrawVisualsTab(UiLayout P_0)
	{
		switch (visualsSubTab)
		{
		case 0:
		{
			P_0.BeginSection("Target Group");
			visualsEntityGroup = P_0.Dropdown("vis_ent_grp", "Category", visualsEntityGroup, F0101);
			P_0.EndSection();
			int num = F0102[Mathf.Clamp(visualsEntityGroup, 0, F0102.Length - 1)];
			DrawEspCategoryCard(P_0, num);
			DrawEspStyleCard(P_0);
			break;
		}
		case 1:
			P_0.BeginSection("World Category");
			visualsLootGroup = P_0.Dropdown("vis_loot_grp", "Category", visualsLootGroup, F0103);
			P_0.EndSection();
			switch (visualsLootGroup)
			{
			case 0:
				DrawEspCategoryCard(P_0, 7);
				break;
			case 1:
				DrawEspCategoryCard(P_0, 2);
				DrawEspCategoryCard(P_0, 3);
				DrawEspCategoryCard(P_0, 4);
				DrawEspCategoryCard(P_0, 5);
				DrawThroughWallCard(P_0);
				break;
			case 2:
				DrawEspCategoryCard(P_0, 6);
				break;
			default:
				DrawEspCategoryCard(P_0, 9);
				break;
			}
			break;
		default:
			DrawEspCategoryCard(P_0, 10);
			break;
		}
		P_0.NextColumn();
		if (visualsSubTab == 1 && visualsLootGroup == 1)
		{
			P_0.BeginSection("Preview Target");
			DrawSegmentedButtons(P_0, F0116, ref F0195, 4);
			P_0.EndSection();
		}
		int num2 = M0087();
		modelPreview.DrawEspPreviewSettings(P_0, num2);
	}

	private void DrawThroughWallCard(UiLayout P_0)
	{
		int num;
		object obj;
		if (!config.ThroughWallBedClaim)
		{
			num = (config.ThroughWallStorageOpen ? 1 : 0);
			if (num == 0)
			{
				obj = null;
				goto IL_004b;
			}
		}
		else
		{
			num = 1;
		}
		obj = $"{throughWallInteract.ReachableBedsCount}B / {throughWallInteract.ReachableStoragesCount}S";
		goto IL_004b;
		IL_004b:
		string text = (string)obj;
		P_0.BeginSection("Through-Wall Bed & Storage", text);
		config.ThroughWallBedClaim = P_0.Toggle("twi_bed", "Through-Wall Bed Claim", config.ThroughWallBedClaim);
		config.ThroughWallStorageOpen = P_0.Keybind("ThroughWallInteract", "Through-Wall Storage Open", config.ThroughWallStorageOpen, ref config.ThroughWallInteractKey);
		if (num != 0)
		{
			config.ThroughWallInteractAcSafe = P_0.Toggle("twi_ac", "AC Shield (Lock & Rate Safe)", config.ThroughWallInteractAcSafe);
			if (config.ThroughWallStorageOpen)
			{
				config.ThroughWallStorageAllowStructAttempt = P_0.Toggle("twi_satt", "Attempt Through Struct Walls", config.ThroughWallStorageAllowStructAttempt);
			}
			config.ThroughWallInteractLegitReachCap = P_0.Toggle("twi_lcap", "Strict AC Distance Cap (<= 5.5m)", config.ThroughWallInteractLegitReachCap);
			config.ThroughWallInteractUseInteractKey = P_0.Toggle("twi_usef", "Use Interact Key [F] (Smart Priority)", config.ThroughWallInteractUseInteractKey);
			config.ThroughWallInteractHighlight = P_0.Toggle("twi_hl", "Highlight & Peek Solver HUD", config.ThroughWallInteractHighlight);
			config.ThroughWallInteractShowLocked = P_0.Toggle("twi_lock", "Tag Claimed / Locked Targets", config.ThroughWallInteractShowLocked);
			if (config.ThroughWallBedClaim)
			{
				config.ThroughWallBedAutoClaim = P_0.Toggle("twi_bauto", "Auto-Claim Unclaimed Bed", config.ThroughWallBedAutoClaim);
				config.ThroughWallBedAllowUnclaimOwn = P_0.Toggle("twi_uncl", "Allow Unclaim Own Bed", config.ThroughWallBedAllowUnclaimOwn);
			}
			if (config.ThroughWallStorageOpen)
			{
				config.ThroughWallStorageQuickGrab = P_0.Toggle("twi_qgrab", "Display Quick-Grab", config.ThroughWallStorageQuickGrab);
				config.ThroughWallStorageHoldAutoPeek = P_0.Toggle("twi_speek", "Hold Key = Auto-Open Peek", config.ThroughWallStorageHoldAutoPeek);
			}
			float num2 = (config.ThroughWallInteractLegitReachCap ? 5.5f : 20f);
			if (config.ThroughWallInteractRange > num2)
			{
				config.ThroughWallInteractRange = num2;
			}
			config.ThroughWallInteractRange = P_0.Slider("twi_rng", config.ThroughWallInteractLegitReachCap ? "Reach (Strict AC)" : "Reach (Max 20m)", config.ThroughWallInteractRange, 3f, num2, "0.0", "m");
			config.ThroughWallInteractCone = P_0.Slider("twi_cone", "Aim Cone", config.ThroughWallInteractCone, 4f, 90f, "0", " deg");
			if (config.ThroughWallBedClaim)
			{
				P_0.Button("Claim Nearest Bed Now", () =>
				{
					throughWallInteract.ClaimNearestBed();
				}, 1);
			}
			if (config.ThroughWallStorageOpen)
			{
				P_0.ButtonRow(("Open Nearest", () =>
				{
					throughWallInteract.OpenNearestStorage();
				}, 1), ("Close", () =>
				{
					throughWallInteract.CloseStorage();
				}, 0), ("Server Dump", () =>
				{
					serverDiagnosticDumper.M2001(throughWallInteract);
				}, 0));
				if (throughWallInteract.F1914.Valid)
				{
					P_0.Paragraph("Last: " + throughWallInteract.F1914.Name + " -> " + throughWallInteract.F1914.Outcome);
				}
			}
		}
		P_0.EndSection();
	}

	private void DrawEspCategoryCard(UiLayout P_0, int P_1)
	{
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		switch (P_1)
		{
		case 0:
			P_0.BeginSection("Players");
			ToggleEspOption(P_0, "p_esp", "Player ESP", ref config.PlayerEsp);
			if (config.PlayerEsp)
			{
				config.PlayerBox = P_0.Toggle("p_box", "Box", config.PlayerBox);
				config.PlayerSkeleton = P_0.Toggle("p_skel", "Skeleton", config.PlayerSkeleton);
				config.PlayerName = P_0.Toggle("p_name", "Name", config.PlayerName);
				config.PlayerHealth = P_0.Toggle("p_hp", "Health Bar", config.PlayerHealth);
				config.PlayerWeapon = P_0.Toggle("p_wep", "Weapon", config.PlayerWeapon);
				config.PlayerDistance = P_0.Toggle("p_dist", "Distance", config.PlayerDistance);
				config.PlayerHeadDot = P_0.Toggle("p_head", "Head Dot", config.PlayerHeadDot);
				config.PlayerSnapline = P_0.Toggle("p_line", "Snapline", config.PlayerSnapline);
				config.PlayerSelfThirdPerson = P_0.Toggle("p_self", "Local Player (3P)", config.PlayerSelfThirdPerson);
				config.PlayerEspShowRelations = P_0.Toggle("p_rel", "Friend / KOS / Admin Tags", config.PlayerEspShowRelations);
				config.PlayerEspIgnoreGroup = P_0.Toggle("p_igngrp", "Hide Group Mates", config.PlayerEspIgnoreGroup);
				config.PlayerColorIdx = P_0.ColorSwatchRow("Color", config.PlayerColorIdx);
				config.PlayerMaxDistance = P_0.Slider("p_maxd", "Max Distance", config.PlayerMaxDistance, 20f, 1000f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 11:
			P_0.BeginSection("NPCs");
			ToggleEspOption(P_0, "n_esp", "NPC ESP", ref config.NpcEsp);
			if (config.NpcEsp)
			{
				config.NpcBox = P_0.Toggle("n_box", "Box", config.NpcBox);
				config.NpcSkeleton = P_0.Toggle("n_skel", "Skeleton", config.NpcSkeleton);
				config.NpcName = P_0.Toggle("n_name", "Name", config.NpcName);
				config.NpcHealth = P_0.Toggle("n_hp", "Health Bar", config.NpcHealth);
				config.NpcDistance = P_0.Toggle("n_dist", "Distance", config.NpcDistance);
				config.NpcHeadDot = P_0.Toggle("n_head", "Head Dot", config.NpcHeadDot);
				config.NpcSnapline = P_0.Toggle("n_line", "Snapline", config.NpcSnapline);
				config.NpcColorIdx = P_0.ColorSwatchRow("Color", config.NpcColorIdx);
				config.NpcMaxDistance = P_0.Slider("n_maxd", "Max Distance", config.NpcMaxDistance, 20f, 1000f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 1:
			P_0.BeginSection("Zombies");
			ToggleEspOptionWithHotkey(P_0, "ZombieEsp", "Zombie ESP", ref config.ZombieEsp, ref config.ZombieEspKey);
			if (config.ZombieEsp)
			{
				config.ZombieSkeleton = P_0.Toggle("z_skel", "Skeleton", config.ZombieSkeleton);
				config.ZombieBox = P_0.Toggle("z_box", "Box", config.ZombieBox);
				config.ZombieName = P_0.Toggle("z_name", "Name", config.ZombieName);
				config.ZombieHealth = P_0.Toggle("z_hp", "Health Bar", config.ZombieHealth);
				config.ZombieHealthText = P_0.Toggle("z_hpt", "HP Text", config.ZombieHealthText);
				config.ZombieDistance = P_0.Toggle("z_dist", "Distance", config.ZombieDistance);
				config.ZombieHeadDot = P_0.Toggle("z_head", "Head Dot", config.ZombieHeadDot);
				config.ZombieSnapline = P_0.Toggle("z_line", "Snapline", config.ZombieSnapline);
				config.ZombieOnlySpecial = P_0.Toggle("z_spec", "Special & Mega Only", config.ZombieOnlySpecial);
				config.ZombieShowDead = P_0.Toggle("z_dead", "Include Ragdolls", config.ZombieShowDead);
				config.ZombieUseCustomColor = P_0.Toggle("z_ccol", "Custom Color", config.ZombieUseCustomColor);
				if (config.ZombieUseCustomColor)
				{
					config.ZombieColorIdx = P_0.ColorSwatchRow("Color", config.ZombieColorIdx);
				}
				config.ZombieMaxDistance = P_0.Slider("z_maxd", "Max Distance", config.ZombieMaxDistance, 20f, 600f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 2:
			P_0.BeginSection("Beds");
			ToggleEspOptionWithHotkey(P_0, "BarricadeEsp", "Bed ESP", ref config.BedEsp, ref config.BarricadeEspKey);
			if (config.BedEsp)
			{
				config.BedBox = P_0.Toggle("bed_box", "Box", config.BedBox);
				config.BedShowClaimed = P_0.Toggle("bed_clm", "Claim Status", config.BedShowClaimed);
				config.BedDistance = P_0.Toggle("bed_dist", "Distance", config.BedDistance);
				config.BedSnapline = P_0.Toggle("bed_line", "Snapline", config.BedSnapline);
				config.BedColorIdx = P_0.ColorSwatchRow("Color", config.BedColorIdx);
				config.BedMaxDistance = P_0.Slider("bed_maxd", "Max Distance", config.BedMaxDistance, 20f, 600f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 3:
			P_0.BeginSection("Claim Flags");
			ToggleEspOption(P_0, "fl_esp", "Claim Flag ESP", ref config.FlagEsp);
			if (config.FlagEsp)
			{
				config.FlagBox = P_0.Toggle("fl_box", "Box", config.FlagBox);
				config.FlagShowStatus = P_0.Toggle("fl_stat", "Status", config.FlagShowStatus);
				config.FlagDistance = P_0.Toggle("fl_dist", "Distance", config.FlagDistance);
				config.FlagSnapline = P_0.Toggle("fl_line", "Snapline", config.FlagSnapline);
				config.FlagColorIdx = P_0.ColorSwatchRow("Color", config.FlagColorIdx);
				config.FlagMaxDistance = P_0.Slider("fl_maxd", "Max Distance", config.FlagMaxDistance, 20f, 800f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 4:
			P_0.BeginSection("Storage");
			ToggleEspOption(P_0, "st_esp", "Storage ESP", ref config.StorageEsp);
			if (config.StorageEsp)
			{
				config.StorageBox = P_0.Toggle("st_box", "Box", config.StorageBox);
				config.StorageShowLocked = P_0.Toggle("st_lock", "Lock Status", config.StorageShowLocked);
				config.StorageDistance = P_0.Toggle("st_dist", "Distance", config.StorageDistance);
				config.StorageSnapline = P_0.Toggle("st_line", "Snapline", config.StorageSnapline);
				config.StorageColorIdx = P_0.ColorSwatchRow("Color", config.StorageColorIdx);
				config.StorageMaxDistance = P_0.Slider("st_maxd", "Max Distance", config.StorageMaxDistance, 20f, 500f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 5:
			P_0.BeginSection("Sentries & Power");
			ToggleEspOption(P_0, "sn_esp", "Sentry ESP", ref config.SentryEsp);
			if (config.SentryEsp)
			{
				config.SentryShowGenerators = P_0.Toggle("sn_gen", "Include Generators", config.SentryShowGenerators);
				config.SentryBox = P_0.Toggle("sn_box", "Box", config.SentryBox);
				config.SentryShowStatus = P_0.Toggle("sn_stat", "Power Status", config.SentryShowStatus);
				config.SentryDistance = P_0.Toggle("sn_dist", "Distance", config.SentryDistance);
				config.SentrySnapline = P_0.Toggle("sn_line", "Snapline", config.SentrySnapline);
				config.SentryColorIdx = P_0.ColorSwatchRow("Color", config.SentryColorIdx);
				config.SentryMaxDistance = P_0.Slider("sn_maxd", "Max Distance", config.SentryMaxDistance, 20f, 600f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 6:
			P_0.BeginSection("Vehicles");
			ToggleEspOptionWithHotkey(P_0, "VehicleEsp", "Vehicle ESP", ref config.VehicleEsp, ref config.VehicleEspKey);
			if (config.VehicleEsp)
			{
				config.VehicleBox3D = P_0.Toggle("v_3d", "3D Box", config.VehicleBox3D);
				config.VehicleBox2D = P_0.Toggle("v_2d", "2D Box", config.VehicleBox2D);
				config.VehicleName = P_0.Toggle("v_name", "Name & Lock", config.VehicleName);
				config.VehicleStats = P_0.Toggle("v_stat", "HP & Fuel", config.VehicleStats);
				config.VehicleDistance = P_0.Toggle("v_dist", "Distance", config.VehicleDistance);
				config.VehicleSnapline = P_0.Toggle("v_line", "Snapline", config.VehicleSnapline);
				config.VehicleShowLocked = P_0.Toggle("v_lock", "Include Locked", config.VehicleShowLocked);
				config.VehicleUseCustomColor = P_0.Toggle("v_ccol", "Custom Color", config.VehicleUseCustomColor);
				if (config.VehicleUseCustomColor)
				{
					config.VehicleColorIdx = P_0.ColorSwatchRow("Color", config.VehicleColorIdx);
				}
				config.VehicleMaxDistance = P_0.Slider("v_maxd", "Max Distance", config.VehicleMaxDistance, 50f, 1500f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 7:
			P_0.BeginSection("Items");
			ToggleEspOptionWithHotkey(P_0, "ItemEsp", "Item ESP", ref config.ItemEsp, ref config.ItemEspKey);
			if (config.ItemEsp)
			{
				config.ItemBox = P_0.Toggle("i_box", "Box", config.ItemBox);
				config.ItemName = P_0.Toggle("i_name", "Name", config.ItemName);
				config.ItemDistance = P_0.Toggle("i_dist", "Distance", config.ItemDistance);
				config.ItemSnapline = P_0.Toggle("i_line", "Snapline", config.ItemSnapline);
				config.ItemCategoryFilter = P_0.Dropdown("i_cat", "Category", config.ItemCategoryFilter, F0090);
				config.ItemMinRarity = P_0.Dropdown("i_rar", "Min Rarity", config.ItemMinRarity, F0083);
				config.ItemMaxDistance = P_0.Slider("i_maxd", "Max Distance", config.ItemMaxDistance, 10f, 250f, "0", "m");
			}
			P_0.EndSection();
			P_0.BeginSection("Loot Wishlist", config.ItemWishlistEnabled ? "Active" : null);
			config.ItemWishlistEnabled = P_0.Toggle("wl_on", "Enable Wishlist Filter", config.ItemWishlistEnabled);
			if (config.ItemWishlistEnabled)
			{
				Rect val = P_0.Row(28f);
				if (!P_0.MeasureOnly)
				{
					config.ItemWishlistQuery = GUI.TextField(UiTheme.PixelRect(val.x, val.y + 2f, val.width, 24f), config.ItemWishlistQuery ?? "", 220, UiTheme.F0374);
				}
				P_0.Paragraph("Comma-separated names or Item IDs (e.g. Charge, 1241, Metal Scrap)");
				P_0.ButtonRow(("+ Raid", () =>
				{
					SetItemWishlistQuery("Charge, Detonator, Dragonfang, Raw Explosives");
				}, 0), ("+ Med/Gear", () =>
				{
					SetItemWishlistQuery("Medkit, Dressing, Filter, Alicepack, Timberwolf");
				}, 0), ("Clear", () =>
				{
					config.ItemWishlistQuery = "";
				}, 2));
				config.ItemWishlistOnlyInEsp = P_0.Toggle("wl_only", "Show Only Wishlist in Item ESP", config.ItemWishlistOnlyInEsp);
				config.ItemWishlistPing = P_0.Toggle("wl_ping", "Proximity Alert Toast", config.ItemWishlistPing);
				config.ItemWishlistRange = P_0.Slider("wl_rng", "Wishlist Range", config.ItemWishlistRange, 25f, 350f, "0", "m");
				config.ItemWishlistColorIdx = P_0.ColorSwatchRow("Wishlist", config.ItemWishlistColorIdx);
			}
			P_0.EndSection();
			P_0.BeginSection("Auto-Pickup");
			config.AutoPickupEnabled = P_0.Keybind("AutoPickup", "Auto-Pickup Ground Items", config.AutoPickupEnabled, ref config.AutoPickupKey);
			if (config.AutoPickupEnabled)
			{
				config.AutoPickupWishlistOnly = P_0.Toggle("ap_wish", "Wishlist Items Only", config.AutoPickupWishlistOnly);
				config.AutoPickupThroughWalls = P_0.Toggle("ap_wall", "Allow Through-Wall Reach", config.AutoPickupThroughWalls);
				float num = (config.AutoPickupThroughWalls ? 19.3f : 5.5f);
				if (config.AutoPickupRange > num)
				{
					config.AutoPickupRange = num;
				}
				config.AutoPickupRange = P_0.Slider("ap_rng", "Pickup Radius", config.AutoPickupRange, 2.5f, num, "0.0", "m");
				if (!config.AutoPickupWishlistOnly)
				{
					config.AutoPickupCategory = P_0.Dropdown("ap_cat", "Category", config.AutoPickupCategory, F0090);
					config.AutoPickupMinRarity = P_0.Dropdown("ap_rar", "Min Rarity", config.AutoPickupMinRarity, F0083);
				}
			}
			P_0.EndSection();
			P_0.BeginSection("Through-Wall Loot", config.ThroughWallLoot ? $"{lootThroughWall.ReachableCount} near" : null);
			config.ThroughWallLoot = P_0.Keybind("ThroughWallLoot", "Through-Wall Grab", config.ThroughWallLoot, ref config.ThroughWallLootKey);
			if (config.ThroughWallLoot)
			{
				config.ThroughWallLootUseInteractKey = P_0.Toggle("twl_usef", "Use Interact Key [F]", config.ThroughWallLootUseInteractKey);
				config.ThroughWallLootAutoMagnet = P_0.Toggle("twl_mag", "Auto Magnet (Rate-Safe)", config.ThroughWallLootAutoMagnet);
				config.ThroughWallLootHighlight = P_0.Toggle("twl_hl", "Highlight Reticle Prompt", config.ThroughWallLootHighlight);
				config.ThroughWallLootRange = P_0.Slider("twl_rng", "Reach (Max 20m)", config.ThroughWallLootRange, 3f, 20f, "0.0", "m");
				config.ThroughWallLootCone = P_0.Slider("twl_cone", "Aim Cone", config.ThroughWallLootCone, 4f, 45f, "0", " deg");
				config.ThroughWallLootCategory = P_0.Dropdown("twl_cat", "Category", config.ThroughWallLootCategory, F0090);
				config.ThroughWallLootMinRarity = P_0.Dropdown("twl_rar", "Min Rarity", config.ThroughWallLootMinRarity, F0083);
				P_0.Button("Grab Nearest Filtered Item", () =>
				{
					lootThroughWall.TryGrabThroughWall();
				}, 1);
			}
			P_0.EndSection();
			return;
		case 8:
			P_0.BeginSection("Animals");
			ToggleEspOption(P_0, "a_esp", "Animal ESP", ref config.AnimalEsp);
			if (config.AnimalEsp)
			{
				config.AnimalBox = P_0.Toggle("a_box", "Box", config.AnimalBox);
				config.AnimalName = P_0.Toggle("a_name", "Name", config.AnimalName);
				config.AnimalHealth = P_0.Toggle("a_hp", "Health Bar", config.AnimalHealth);
				config.AnimalDistance = P_0.Toggle("a_dist", "Distance", config.AnimalDistance);
				config.AnimalSnapline = P_0.Toggle("a_line", "Snapline", config.AnimalSnapline);
				config.AnimalUseCustomColor = P_0.Toggle("a_ccol", "Custom Color", config.AnimalUseCustomColor);
				if (config.AnimalUseCustomColor)
				{
					config.AnimalColorIdx = P_0.ColorSwatchRow("Color", config.AnimalColorIdx);
				}
				config.AnimalMaxDistance = P_0.Slider("a_maxd", "Max Distance", config.AnimalMaxDistance, 20f, 500f, "0", "m");
			}
			P_0.EndSection();
			return;
		case 9:
			P_0.BeginSection("World Nodes");
			ToggleEspOption(P_0, "w_air", "Airdrops", ref config.AirdropEsp);
			ToggleEspOption(P_0, "w_res", "Resources", ref config.ResourceEsp);
			if (config.ResourceEsp)
			{
				config.ResourceMaxDistance = P_0.Slider("w_resd", "Resource Distance", config.ResourceMaxDistance, 20f, 250f, "0", "m");
			}
			ToggleEspOption(P_0, "w_farm", "Farms", ref config.FarmEsp);
			if (config.FarmEsp)
			{
				config.FarmMaxDistance = P_0.Slider("w_farmd", "Farm Distance", config.FarmMaxDistance, 20f, 300f, "0", "m");
			}
			ToggleEspOption(P_0, "w_loc", "Locations", ref config.LocationEsp);
			if (config.LocationEsp)
			{
				config.LocationMaxDistance = P_0.Slider("w_locd", "Location Distance", config.LocationMaxDistance, 200f, 3500f, "0", "m");
			}
			P_0.EndSection();
			return;
		}
		P_0.BeginSection("Tactical Sensors");
		ToggleEspOption(P_0, "tac_snd", "Sound Rings", ref config.SoundEsp);
		if (config.SoundEsp)
		{
			config.SoundEspRange = P_0.Slider("tac_sndr", "Range", config.SoundEspRange, 25f, 220f, "0", "m");
			config.SoundEspDuration = P_0.Slider("tac_sndd", "Fade Time", config.SoundEspDuration, 0.8f, 6f, "0.0", "s");
			config.SoundEspShowPlayers = P_0.Toggle("tac_sndp", "Footsteps (Players)", config.SoundEspShowPlayers);
			config.SoundEspShowGunshots = P_0.Toggle("tac_sndg", "Gunshots", config.SoundEspShowGunshots);
			config.SoundEspShowZombies = P_0.Toggle("tac_sndz", "Zombies", config.SoundEspShowZombies);
			config.SoundEspShowVehicles = P_0.Toggle("tac_sndv", "Vehicles", config.SoundEspShowVehicles);
			config.SoundEspOnRadar = P_0.Toggle("tac_sndrad", "Show on Minimap Radar", config.SoundEspOnRadar);
			config.SoundEspDirectionArrows = P_0.Toggle("tac_sndarr", "Off-Screen Sound Arrows", config.SoundEspDirectionArrows);
		}
		ToggleEspOption(P_0, "tac_zcone", "Zombie Vision Cones", ref config.ZombieVisionCone);
		ToggleEspOption(P_0, "tac_pcone", "Player Vision Cones", ref config.PlayerVisionCone);
		if (config.ZombieVisionCone || config.PlayerVisionCone)
		{
			config.VisionConeRange = P_0.Slider("tac_coner", "Cone Range", config.VisionConeRange, 8f, 80f, "0", "m");
			config.VisionConeAngle = P_0.Slider("tac_conea", "Cone Angle", config.VisionConeAngle, 30f, 140f, "0", " deg");
		}
		config.ThrowableTrajectory = P_0.Toggle("tac_throw", "Grenade Trajectory", config.ThrowableTrajectory);
		config.BulletImpactMarkers = P_0.Toggle("tac_imp", "Impact Markers", config.BulletImpactMarkers);
		if (config.BulletImpactMarkers)
		{
			config.BulletImpactDuration = P_0.Slider("tac_impd", "Marker Duration", config.BulletImpactDuration, 1f, 20f, "0.0", "s");
			P_0.Button("Clear Markers", () =>
			{
				TacticalSensors.M2188();
			}, 2);
		}
		config.SniperPipScope = P_0.Toggle("tac_pip", "PiP Scope", config.SniperPipScope);
		if (config.SniperPipScope)
		{
			config.SniperPipZoom = P_0.Slider("tac_pipz", "Zoom", config.SniperPipZoom, 1.5f, 12f, "0.0", "x");
			config.SniperPipSize = Mathf.RoundToInt(P_0.Slider("tac_pips", "Size", config.SniperPipSize, 140f, 340f, "0", "px"));
		}
		P_0.EndSection();
	}

	private void DrawChamsTab(UiLayout P_0)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		chamsEngine.ScanSkinLibrary();
		int F0240 = Mathf.Clamp(chamsEngine.F0676, 0, 7);
		string F242 = ChamsRenderer.F0590[F0240];
		if (chamsSubTab == 0)
		{
			P_0.BeginSection("Target Channels");
			for (int i = 0; i < 8; i++)
			{
				Rect val = P_0.Row(29f);
				if (!P_0.MeasureOnly)
				{
					Event current = Event.current;
					bool flag = F0240 == i;
					bool flag2 = UiTheme.F0397 && val.Contains(current.mousePosition);
					if (flag)
					{
						UiTheme.DrawStyleRect(val, UiTheme.F0357);
					}
					else if (flag2)
					{
						UiTheme.DrawStyleRect(val, UiTheme.F0359);
					}
					Color val2 = (config.ChamsEnabled[i] ? UiTheme.M0468(config.ChamsVisColor[i]) : UiTheme.F0339);
					UiTheme.DrawDot(new Rect(val.x + 8f, val.y + 11f, 7f, 7f), val2);
					Rect val3 = UiTheme.PixelRect(val.xMax - 34f - 4f, val.y + (val.height - 19f) * 0.5f, 34f, 19f);
					string text = ChamsRenderer.F0591[Mathf.Clamp(config.ChamsMode[i], 0, ChamsRenderer.F0591.Length - 1)];
					UiTheme.DrawText(UiTheme.PixelRect(val.x + 20f, val.y, 134f, val.height), ChamsRenderer.F0590[i], flag ? UiTheme.F0380 : UiTheme.F0379, flag ? UiTheme.F0337 : UiTheme.F0338);
					UiTheme.DrawText(UiTheme.PixelRect(val3.x - 112f, val.y, 106f, val.height), text, UiTheme.F0386, UiTheme.F0339);
					bool flag3 = UiTheme.ToggleSwitch("ch_en_" + i, val3, config.ChamsEnabled[i]);
					if (flag3 != config.ChamsEnabled[i])
					{
						chamsEngine.RebuildChannel(i, flag3);
					}
					if ((((int)current.type == 0 && current.button == 0) & flag2) && !val3.Contains(current.mousePosition))
					{
						chamsEngine.F0676 = i;
						current.Use();
					}
				}
			}
			P_0.Space(4f);
			P_0.ButtonRow(("Third Person", () =>
			{
				cameraTools.TogglePerspective();
			}, 0), ("Disable All", () =>
			{
				for (int j = 0; j < 8; j++)
				{
					config.ChamsEnabled[j] = false;
				}
				chamsEngine.DisableAllChams();
				config.SyncChamsMaster();
				Notify("Chams disabled");
			}, 2));
			P_0.EndSection();
			P_0.BeginSection("Character & Gun Options");
			config.ChamsHairMode = P_0.Dropdown("ch_hair_m", "Character Hair", config.ChamsHairMode, F0106);
			bool chamsReactiveKillGlow = config.ChamsReactiveKillGlow;
			config.ChamsReactiveKillGlow = P_0.Toggle("ch_killg", "Reactive Kill Glow", config.ChamsReactiveKillGlow);
			if (config.ChamsReactiveKillGlow != chamsReactiveKillGlow)
			{
				config.SyncChamsMaster();
			}
			if (config.ChamsReactiveKillGlow)
			{
				config.ChamsKillGlowDuration = P_0.Slider("ch_killgd", "Glow Duration", config.ChamsKillGlowDuration, 2f, 20f, "0.0", "s");
			}
			bool celToonGlobalOutline = config.CelToonGlobalOutline;
			config.CelToonGlobalOutline = P_0.Toggle("ch_toon", "Toon Ink Outline", config.CelToonGlobalOutline);
			if (config.CelToonGlobalOutline != celToonGlobalOutline)
			{
				config.SyncChamsMaster();
			}
			if (config.CelToonGlobalOutline || config.ChamsMode[F0240] == 18)
			{
				config.CelToonOutlineWidth = P_0.Slider("ch_toonw", "Outline Width", config.CelToonOutlineWidth, 0.005f, 0.06f, "0.000");
			}
			bool chromeReflectionProbe = config.ChromeReflectionProbe;
			config.ChromeReflectionProbe = P_0.Toggle("ch_refl", "Chrome Reflection Probe", config.ChromeReflectionProbe);
			if (config.ChromeReflectionProbe != chromeReflectionProbe)
			{
				config.SyncChamsMaster();
			}
			if (config.ChromeReflectionProbe)
			{
				config.ChromeReflectionIntensity = P_0.Slider("ch_refli", "Probe Intensity", config.ChromeReflectionIntensity, 0.4f, 3f, "0.00", "x");
			}
			bool chamsPerAttachment = config.ChamsPerAttachment;
			config.ChamsPerAttachment = P_0.Toggle("ch_peratt", "Per-Attachment Style", config.ChamsPerAttachment);
			if (config.ChamsPerAttachment != chamsPerAttachment)
			{
				config.SyncChamsMaster();
			}
			if (config.ChamsPerAttachment)
			{
				DrawChamsStyleRow(P_0, "Sight", ref config.ChamsAttachSightMode, ref config.ChamsAttachSightColor);
				DrawChamsStyleRow(P_0, "Barrel", ref config.ChamsAttachBarrelMode, ref config.ChamsAttachBarrelColor);
				DrawChamsStyleRow(P_0, "Mag", ref config.ChamsAttachMagMode, ref config.ChamsAttachMagColor);
				DrawChamsStyleRow(P_0, "Grip", ref config.ChamsAttachGripMode, ref config.ChamsAttachGripColor);
			}
			if (P_0.Foldout("ch_lab", $"CustomSkins ({chamsEngine.CustomSkinCount})"))
			{
				config.ChamsLiveSkinWatcher = P_0.Toggle("ch_watch", "Watch CustomSkins Folder", config.ChamsLiveSkinWatcher);
				P_0.Button($"Reload CustomSkins ({chamsEngine.CustomSkinCount})", () =>
				{
					chamsEngine.ReloadCustomSkins();
					Notify($"CustomSkins reloaded ({chamsEngine.CustomSkinCount})");
				});
				P_0.Paragraph(chamsEngine.MeshDiagnostics);
			}
			P_0.EndSection();
			P_0.NextColumn();
			modelPreview.DrawChamsPreviewSettings(P_0, F0240, () =>
			{
				cameraTools.TogglePerspective();
			});
			P_0.BeginSection(F242 + " Style", config.ChamsEnabled[F0240] ? "Active" : "Off");
			bool flag4 = P_0.Toggle("ch_cur_on", "Enable Channel", config.ChamsEnabled[F0240]);
			if (flag4 != config.ChamsEnabled[F0240])
			{
				chamsEngine.RebuildChannel(F0240, flag4);
			}
			if (F0240 == 0)
			{
				config.ChamsIncludeRagdolls = P_0.Toggle("ch_rag", "Include Ragdolls", config.ChamsIncludeRagdolls);
			}
			if (F0240 == 7)
			{
				config.PlayerChamsAlwaysOnTop = P_0.Toggle("ch_ptop", "Always On Top", config.PlayerChamsAlwaysOnTop);
			}
			if (F0240 == 2)
			{
				config.GunChamsSkipOptics = P_0.Toggle("ch_opt", "Preserve Scope Optics", config.GunChamsSkipOptics);
				config.WeaponPlanarUvFix = P_0.Toggle("ch_wuv", "Seamless Skin UV", config.WeaponPlanarUvFix);
				config.GunChamsIncludeHolstered = P_0.Toggle("ch_hol", "Include Holstered", config.GunChamsIncludeHolstered);
			}
			int num = Mathf.Clamp(config.ChamsMode[F0240], 0, ChamsRenderer.F0591.Length - 1);
			bool flag5 = ChamsRenderer.M0643(num);
			bool flag6 = ChamsRenderer.M0641(num);
			bool flag7 = num == 3 || num == 4 || num == 8 || num == 9 || num == 10 || num == 11 || (num >= 12 && num <= 17) || num >= 19 || config.ChamsGlowShell[F0240];
			bool flag8 = num == 3 || num == 4 || num == 5 || num == 8 || num == 10 || num == 11 || (num >= 12 && num <= 17) || num == 20 || num == 22 || num == 25 || (num >= 27 && num <= 29);
			config.ChamsVisColor[F0240] = P_0.ColorSwatchRow(flag5 ? "Surface Tint" : "Visible Color", config.ChamsVisColor[F0240]);
			config.ChamsVisAlpha[F0240] = P_0.Slider("ch_va_" + F0240, "Opacity", config.ChamsVisAlpha[F0240], 0.15f, 1f, "0.00");
			if (flag6)
			{
				config.ChamsHidColor[F0240] = P_0.ColorSwatchRow("Behind Wall (XQZ)", config.ChamsHidColor[F0240]);
				config.ChamsHidAlpha[F0240] = P_0.Slider("ch_hida_" + F0240, "XQZ Opacity", config.ChamsHidAlpha[F0240], 0.15f, 1f, "0.00");
			}
			if (flag5)
			{
				P_0.Space(2f);
				string text2 = ChamsRenderer.FormatSkinName(config.ChamsTextureName[F0240]);
				string text3 = config.ChamsFxOverlayName[F0240];
				P_0.MediaCard(EmbeddedAssetStore.LoadChamTexture(config.ChamsTextureName[F0240]), text2, (num == 9) ? ChamsRenderer.FormatSkinName(text3) : ChamsRenderer.F0591[num], (num == 9 && !string.Equals(text3, "None", StringComparison.OrdinalIgnoreCase)) ? EmbeddedAssetStore.LoadChamTexture(text3) : null);
				P_0.Button("Browse Skins & FX", () =>
				{
					chamsSubTab = 1;
					scrollPosition = 0f;
					scrollTarget = 0f;
				}, 1);
			}
			P_0.Separator();
			F0197 = P_0.Dropdown("ch_cat_flt", "Filter", F0197, F0105);
			DrawChamsModeButtons(P_0, F0240, F0197);
			num = Mathf.Clamp(config.ChamsMode[F0240], 0, ChamsRenderer.F0591.Length - 1);
			if (P_0.Foldout("ch_tune_" + F0240, "Fine Tune & UV"))
			{
				config.ChamsBrightness[F0240] = P_0.Slider("ch_brt_" + F0240, "Brightness", config.ChamsBrightness[F0240], 0.35f, 2.5f, "0.00", "x");
				if (flag7)
				{
					config.ChamsRimStrength[F0240] = P_0.Slider("ch_rim_" + F0240, "Rim Strength", config.ChamsRimStrength[F0240], 0.2f, 1.8f, "0.00", "x");
				}
				if (flag8)
				{
					config.ChamsPulseSpeed[F0240] = P_0.Slider("ch_pls_" + F0240, "Pulse Speed", config.ChamsPulseSpeed[F0240], 0.2f, 5f, "0.0", "x");
				}
				if (!ChamsRenderer.M0644(num))
				{
					config.ChamsGlowShell[F0240] = P_0.Toggle("ch_shl_" + F0240, "Outer Rim Shell", config.ChamsGlowShell[F0240]);
				}
				if (flag5 || num >= 19)
				{
					if (flag5)
					{
						config.ChamsSkinSheen = P_0.Toggle("ch_sheen", "Satin Clearcoat Sheen", config.ChamsSkinSheen);
					}
					int num2 = ChamsRenderer.M0638(config.ChamsUvAngle);
					int num3 = P_0.Dropdown("ch_uv_dir", "Flow Direction", num2, ChamsRenderer.F0681);
					if (num3 >= 0 && num3 < 4 && num3 != num2)
					{
						config.ChamsUvAngle = (float)num3 * 90f;
					}
					config.ChamsUvAngle = P_0.Slider("ch_uv_ang", "Rotation Angle", config.ChamsUvAngle, 0f, 360f, "0", " deg");
					config.ChamsTiling[F0240] = P_0.Slider("ch_til_" + F0240, "UV Scale", config.ChamsTiling[F0240], 0.3f, 5f, "0.0", "x");
					config.ChamsScrollSpeed[F0240] = P_0.Slider("ch_spd_" + F0240, "Scroll Speed", config.ChamsScrollSpeed[F0240], 0f, 1.2f, "0.00");
				}
				P_0.Button("Reset Mode Preset", () =>
				{
					chamsEngine.ApplyChannelPreset(config, F0240, config.ChamsMode[F0240]);
					Notify(chamsEngine.F0675, "Chams", 1);
				});
			}
			P_0.EndSection();
			return;
		}
		if (!P_0.MeasureOnly)
		{
			chamsEngine.M0651();
		}
		P_0.BeginSection("Editing Channel", F242);
		for (int num4 = 0; num4 < 2; num4++)
		{
			P_0.Space(2f);
			Rect val4 = P_0.Row(25f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			float num5 = (val4.width - 12f) / 4f;
			for (int num6 = 0; num6 < 4; num6++)
			{
				int num7 = num4 * 4 + num6;
				if (num7 >= 8)
				{
					break;
				}
				if (UiTheme.Button(new Rect(val4.x + (float)num6 * (num5 + 4f), val4.y, num5, val4.height), ChamsRenderer.F0590[num7], (F0240 == num7) ? 1 : 0))
				{
					chamsEngine.F0676 = num7;
				}
			}
		}
		P_0.EndSection();
		P_0.BeginSection("Skins", F242);
		chamsEngine.F0677 = P_0.InputField("cham_skin_q", chamsEngine.F0677, "Search skins");
		P_0.CustomRow("cham_skins", 342f, chamsEngine.F0678.Count, 28f, (int index, Rect val6) =>
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			ChamsRenderer.T0079 t = chamsEngine.F0678[index];
			bool flag9 = string.Equals(config.ChamsTextureName[F0240], t.Key, StringComparison.OrdinalIgnoreCase);
			Texture2D val5 = EmbeddedAssetStore.LoadChamTexture(t.Key);
			if (P_0.ListItemDetailed(val6, t.DisplayName, flag9 ? "Active" : null, val5, null, flag9, 22f))
			{
				config.ChamsTextureName[F0240] = t.Key;
				bool flag10 = !string.IsNullOrEmpty(config.ChamsFxOverlayName[F0240]) && !string.Equals(config.ChamsFxOverlayName[F0240], "None", StringComparison.OrdinalIgnoreCase);
				if (config.ChamsMode[F0240] != 6 && config.ChamsMode[F0240] != 7 && config.ChamsMode[F0240] != 9)
				{
					ref int reference = ref config.ChamsMode[F0240];
					int num8 = (flag10 ? 9 : ((F0240 == 0) ? 7 : 6));
					reference = num8;
				}
				chamsEngine.RebuildChannel(F0240, true);
				Notify(F242 + ": " + t.DisplayName);
			}
		});
		P_0.EndSection();
		P_0.NextColumn();
		modelPreview.DrawChamsPreviewSettings(P_0, F0240, () =>
		{
			cameraTools.TogglePerspective();
		});
		string text4 = config.ChamsFxOverlayName[F0240];
		P_0.BeginSection("FX Overlay", F242);
		P_0.MediaCard(EmbeddedAssetStore.LoadChamTexture(config.ChamsTextureName[F0240]), ChamsRenderer.FormatSkinName(config.ChamsTextureName[F0240]), ChamsRenderer.FormatSkinName(text4), (!string.Equals(text4, "None", StringComparison.OrdinalIgnoreCase)) ? EmbeddedAssetStore.LoadChamTexture(text4) : null);
		if (!string.Equals(text4, "None", StringComparison.OrdinalIgnoreCase))
		{
			P_0.Button("Clear FX Overlay", () =>
			{
				config.ChamsFxOverlayName[F0240] = "None";
				if (config.ChamsMode[F0240] == 9)
				{
					config.ChamsMode[F0240] = ((F0240 == 0) ? 7 : 6);
				}
				Notify(F242 + ": FX cleared");
			});
		}
		P_0.CustomRow("cham_fx_list", 196f, chamsEngine.FxOverlayNames.Count, 28f, (int index, Rect val6) =>
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			string text5 = chamsEngine.FxOverlayNames[index];
			bool flag9 = string.Equals(config.ChamsFxOverlayName[F0240], text5, StringComparison.OrdinalIgnoreCase);
			Texture2D val5 = (string.Equals(text5, "None", StringComparison.OrdinalIgnoreCase) ? null : EmbeddedAssetStore.LoadChamTexture(text5));
			string text6 = (string.Equals(text5, "None", StringComparison.OrdinalIgnoreCase) ? "None" : ChamsRenderer.FormatSkinName(text5));
			if (P_0.ListItemDetailed(val6, text6, flag9 ? "Active" : null, val5, null, flag9, 22f))
			{
				config.ChamsFxOverlayName[F0240] = text5;
				if (!string.Equals(text5, "None", StringComparison.OrdinalIgnoreCase))
				{
					config.ChamsMode[F0240] = 9;
					chamsEngine.RebuildChannel(F0240, true);
				}
				else if (config.ChamsMode[F0240] == 9)
				{
					config.ChamsMode[F0240] = ((F0240 == 0) ? 7 : 6);
				}
				Notify(F242 + " FX: " + text6);
			}
		});
		P_0.EndSection();
	}

	private static bool M0116(int P_0, int P_1)
	{
		switch (P_1)
		{
		case 1:
			return ChamsRenderer.M0641(P_0);
		case 2:
			if (P_0 != 1 && P_0 != 2 && P_0 != 3 && P_0 != 4 && P_0 != 6 && P_0 != 14 && P_0 != 16 && P_0 != 18 && P_0 != 19 && P_0 != 21 && P_0 != 23 && P_0 != 24)
			{
				return P_0 == 26;
			}
			return true;
		case 3:
			if (P_0 != 5 && P_0 != 8 && P_0 != 9 && P_0 != 10 && P_0 != 11 && P_0 != 12 && P_0 != 13 && P_0 != 15 && P_0 != 17 && P_0 != 20 && P_0 != 22 && P_0 != 25 && P_0 != 27 && P_0 != 28)
			{
				return P_0 == 29;
			}
			return true;
		case 4:
			return P_0 >= 22;
		default:
			return true;
		}
	}

	private void DrawChamsModeButtons(UiLayout P_0, int P_1, int P_2)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		F0179.Clear();
		int num = ChamsRenderer.F0591.Length;
		for (int i = 0; i < num; i++)
		{
			if (M0116(i, P_2) || config.ChamsMode[P_1] == i)
			{
				F0179.Add(i);
			}
		}
		for (int j = 0; j < F0179.Count; j += 4)
		{
			P_0.Space(2f);
			Rect val = P_0.Row(26f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			int num2 = Mathf.Min(4, F0179.Count - j);
			float num3 = (val.width - 4f * (float)(num2 - 1)) / (float)num2;
			for (int k = 0; k < num2; k++)
			{
				int num4 = F0179[j + k];
				if (UiTheme.Button(new Rect(val.x + (float)k * (num3 + 4f), val.y, num3, val.height), ChamsRenderer.F0591[num4], (config.ChamsMode[P_1] == num4) ? 1 : 0))
				{
					config.ChamsMode[P_1] = num4;
					chamsEngine.RebuildChannel(P_1, true);
				}
			}
		}
	}

	private void DrawChamsStyleRow(UiLayout P_0, string P_1, ref int P_2, ref int P_3)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		P_0.Space(2f);
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			int num = F0125.Length;
			int num2 = UiTheme.F0323.Length;
			P_2 = (P_2 % num + num) % num;
			P_3 = (P_3 % num2 + num2) % num2;
			UiTheme.DrawText(UiTheme.PixelRect(val.x + 2f, val.y, 64f, val.height), P_1, UiTheme.F0379, UiTheme.F0338);
			float num3 = val.xMax - 24f;
			Rect val2 = UiTheme.PixelRect(num3, val.y + 3f, 22f, 22f);
			UiTheme.DrawStyleRect(val2, UiTheme.F0351);
			UiTheme.DrawDot(UiTheme.PixelRect(val2.x + 6f, val2.y + 6f, 10f, 10f), UiTheme.M0468(P_3));
			if (UiTheme.F0397 && (int)Event.current.type == 0 && Event.current.button == 0 && val2.Contains(Event.current.mousePosition))
			{
				P_3 = (P_3 + 1) % num2;
				Event.current.Use();
			}
			num3 -= 24f;
			if (UiTheme.Button(UiTheme.PixelRect(num3, val.y + 1f, 20f, 22f), ">"))
			{
				P_2 = (P_2 + 1) % num;
			}
			float num4 = Mathf.Max(68f, num3 - (val.x + 84f));
			Rect val3 = UiTheme.PixelRect(val.x + 82f, val.y + 1f, num4, 22f);
			UiTheme.DrawStyleRect(val3, UiTheme.F0350);
			UiTheme.DrawText(val3, F0125[P_2], UiTheme.F0384, UiTheme.F0337);
			if (UiTheme.Button(UiTheme.PixelRect(val.x + 60f, val.y + 1f, 20f, 22f), "<"))
			{
				P_2 = (P_2 - 1 + num) % num;
			}
		}
	}

	private void ToggleRemoverOption(UiLayout P_0, string P_1, string P_2, ref bool P_3)
	{
		bool flag = P_3;
		P_3 = P_0.Toggle(P_1, P_2, flag);
		if (P_3 != flag)
		{
			config.SyncRemoverMaster();
		}
	}

	private void SetItemWishlistQuery(string P_0)
	{
		string text = (config.ItemWishlistQuery ?? "").Trim();
		config.ItemWishlistQuery = (string.IsNullOrEmpty(text) ? P_0 : (text.TrimEnd(',', ' ') + ", " + P_0));
	}

	private void DrawWorldTab(UiLayout P_0)
	{
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1920: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
		if (worldSubTab == 4)
		{
			DrawRemoverPage(P_0);
			return;
		}
		skyboxController.ScanPanoramas();
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		if (worldSubTab == 0)
		{
			P_0.BeginSection("Sky Source");
			int num;
			if (config.PanoramaSkybox)
			{
				num = 3;
			}
			else
			{
				num = (config.CustomGradSky ? 2 : (config.CustomSkybox ? 1 : 0));
			}
			int num2 = P_0.Dropdown("w_sky_src", "Sky Mode", num, F0108);
			if (num2 != num)
			{
				config.CustomSkybox = num2 == 1 || num2 == 2;
				config.CustomGradSky = num2 == 2;
				config.PanoramaSkybox = num2 == 3;
			}
			switch (num2)
			{
			case 1:
				P_0.MediaCard(EmbeddedAssetStore.M0013(config.SkyboxName), ChamsRenderer.FormatSkinName(config.SkyboxName), skyboxController.SkyboxStatus);
				config.SkyboxSyncAtmosphere = P_0.Toggle("sky_sync", "Sync Fog & Ambient", config.SkyboxSyncAtmosphere);
				config.SkyboxExposure = P_0.Slider("sky_exp", "Exposure", config.SkyboxExposure, 0.25f, 2.8f, "0.00", "x");
				config.SkyboxRotation = P_0.Slider("sky_rot", "Rotation", config.SkyboxRotation, 0f, 360f, "0", " deg");
				config.SkyboxAutoSpin = P_0.Slider("sky_spn", "Spin Speed", config.SkyboxAutoSpin, 0f, 12f, "0.0", "/s");
				config.SkyboxTintIdx = P_0.ColorSwatchRow("Tint", config.SkyboxTintIdx);
				break;
			case 2:
				config.SkyboxSyncAtmosphere = P_0.Toggle("sky_sync", "Sync Fog & Ambient", config.SkyboxSyncAtmosphere);
				config.CustomSkyZenithHex = P_0.ColorPicker("sky_zen_hex", "Zenith", config.CustomSkyZenithHex);
				config.CustomSkyHorizonHex = P_0.ColorPicker("sky_hor_hex", "Horizon", config.CustomSkyHorizonHex);
				break;
			case 3:
				if (panoramaLibrary.AvailablePanoramas.Count == 0)
				{
					panoramaLibrary.RefreshPanoramas();
				}
				config.PanoramaExposure = P_0.Slider("w_pano_exp", "Exposure", config.PanoramaExposure, 0.25f, 2.8f, "0.00", "x");
				config.PanoramaRotation = P_0.Slider("w_pano_rot", "Rotation", config.PanoramaRotation, 0f, 360f, "0", " deg");
				P_0.Button("Rescan Panoramas", () =>
				{
					panoramaLibrary.RefreshPanoramas();
					Notify($"Found {panoramaLibrary.AvailablePanoramas.Count} panoramas", "World");
				});
				break;
			default:
				config.SkyColorOverride = P_0.Toggle("w_psky", "Vanilla Sky Tint", config.SkyColorOverride);
				if (config.SkyColorOverride)
				{
					config.SkyColorPresetIdx = P_0.ColorSwatchRow("Sky Color", config.SkyColorPresetIdx);
				}
				config.WorldStarsBoost = P_0.Toggle("w_stars", "Starry Night Sky", config.WorldStarsBoost);
				break;
			}
			config.HideClouds = P_0.Toggle("w_clouds", "Hide Clouds", config.HideClouds);
			P_0.EndSection();
			P_0.BeginSection("Sun & Client Clock", isExternalMultiplayer ? "Client" : null);
			config.WorldVisualTimeOverride = P_0.Toggle("w_vtime_on", "Visual Time Override (SP & MP)", config.WorldVisualTimeOverride);
			if (config.WorldVisualTimeOverride)
			{
				config.WorldVisualTime = P_0.Slider("w_vtime", "Visual Time", config.WorldVisualTime, 0f, 0.999f, "0.00");
				P_0.ButtonRow(("Dawn", () =>
				{
					config.WorldVisualTimeOverride = true;
					config.WorldVisualTime = 0.04f;
				}, 0), ("Noon", () =>
				{
					config.WorldVisualTimeOverride = true;
					config.WorldVisualTime = 0.24f;
				}, 0), ("Dusk", () =>
				{
					config.WorldVisualTimeOverride = true;
					config.WorldVisualTime = 0.43f;
				}, 0), ("Night", () =>
				{
					config.WorldVisualTimeOverride = true;
					config.WorldVisualTime = 0.74f;
				}, 0));
			}
			config.WorldSunOverride = P_0.Toggle("w_sun", "Sun Color & Intensity", config.WorldSunOverride);
			if (config.WorldSunOverride)
			{
				config.WorldSunColorIdx = P_0.ColorSwatchRow("Sun Color", config.WorldSunColorIdx);
				config.WorldSunIntensity = P_0.Slider("w_suni", "Sun Intensity", config.WorldSunIntensity, 0f, 3.5f, "0.00", "x");
			}
			config.WorldSunPitchOverride = P_0.Toggle("w_spitch_on", "Sun Elevation (Pitch)", config.WorldSunPitchOverride);
			if (config.WorldSunPitchOverride)
			{
				config.WorldSunPitch = P_0.Slider("w_spitch", "Elevation", config.WorldSunPitch, -15f, 90f, "0", " deg");
			}
			config.WorldAzimuthOverride = P_0.Toggle("w_azim_on", "Sun Azimuth (Yaw)", config.WorldAzimuthOverride);
			if (config.WorldAzimuthOverride)
			{
				config.WorldAzimuthAngle = P_0.Slider("w_azim", "Azimuth", config.WorldAzimuthAngle, 0f, 360f, "0", " deg");
			}
			config.DisableShadows = P_0.Toggle("w_noshad", "Disable Shadows", config.DisableShadows);
			if (!config.DisableShadows)
			{
				config.WorldShadowStrengthOverride = P_0.Toggle("w_shstr_on", "Custom Shadow Softness", config.WorldShadowStrengthOverride);
				if (config.WorldShadowStrengthOverride)
				{
					config.WorldShadowStrength = P_0.Slider("w_shstr", "Shadow Strength", config.WorldShadowStrength, 0f, 1f, "0.00");
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Atmosphere & Mood");
			P_0.ButtonRow(("Aurora", () =>
			{
				skyboxController.SelectSkybox(0);
			}, 0), ("Eclipse", () =>
			{
				skyboxController.SelectSkybox(1);
			}, 0), ("Sunset", () =>
			{
				skyboxController.SelectSkybox(2);
			}, 0), ("Space", () =>
			{
				skyboxController.SelectSkybox(3);
			}, 0));
			P_0.Button("Reset Atmosphere", () =>
			{
				skyboxController.SelectSkybox(-1);
			}, 2);
			config.Fullbright = P_0.Keybind("Fullbright", "Fullbright", config.Fullbright, ref config.FullbrightKey);
			config.WorldAmbientOverride = P_0.Toggle("w_amb", "Ambient Light Override", config.WorldAmbientOverride);
			if (config.WorldAmbientOverride)
			{
				config.WorldAmbientColorIdx = P_0.ColorSwatchRow("Ambient", config.WorldAmbientColorIdx);
				config.WorldAmbientIntensity = P_0.Slider("w_ambi", "Intensity", config.WorldAmbientIntensity, 0.2f, 2.5f, "0.00", "x");
			}
			config.WorldReflectionOverride = P_0.Toggle("w_refl_on", "Reflection Intensity", config.WorldReflectionOverride);
			if (config.WorldReflectionOverride)
			{
				config.WorldReflectionIntensity = P_0.Slider("w_refl_v", "Reflection", config.WorldReflectionIntensity, 0f, 2.5f, "0.00", "x");
			}
			int num3 = (config.SilentHillMode ? 3 : (config.NoFog ? 1 : (config.CustomFog ? 2 : 0)));
			int num4 = P_0.Dropdown("w_fog_m", "Fog Mode", num3, F0109);
			if (num4 != num3)
			{
				config.NoFog = num4 == 1;
				config.CustomFog = num4 == 2;
				config.SilentHillMode = num4 == 3;
			}
			if (num4 == 2)
			{
				config.CustomFogColorIdx = P_0.ColorSwatchRow("Fog Color", config.CustomFogColorIdx);
				config.CustomFogDensity = P_0.Slider("w_fogd", "Density", config.CustomFogDensity, 0.0005f, 0.035f, "0.0000");
			}
			P_0.EndSection();
			if (num2 == 3)
			{
				P_0.BeginSection("Panorama Library", panoramaLibrary.AvailablePanoramas.Count.ToString());
				P_0.CustomRow("w_pano_list", 210f, panoramaLibrary.AvailablePanoramas.Count, 27f, (int index, Rect val4) =>
				{
					//IL_004a: Unknown result type (might be due to invalid IL or missing references)
					string text2 = panoramaLibrary.AvailablePanoramas[index];
					bool flag12 = config.PanoramaSkybox && string.Equals(config.PanoramaName, text2, StringComparison.OrdinalIgnoreCase);
					if (P_0.ListItem(val4, text2, flag12 ? "Selected" : null, null, flag12))
					{
						config.PanoramaName = text2;
						config.PanoramaSkybox = true;
						config.CustomSkybox = false;
						config.CustomGradSky = false;
						Notify("Panorama: " + text2, "World", 1);
					}
				});
				P_0.EndSection();
				return;
			}
			P_0.BeginSection("Skybox Gallery", skyboxController.Skyboxes.Count.ToString());
			if (skyboxController.Skyboxes.Count == 0)
			{
				P_0.Paragraph("No skyboxes found.");
			}
			else
			{
				P_0.CustomRow("sky_list", 220f, skyboxController.Skyboxes.Count, 30f, (int index, Rect val5) =>
				{
					//IL_006d: Unknown result type (might be due to invalid IL or missing references)
					WeatherSkybox.T0234 t = skyboxController.Skyboxes[index];
					bool flag12 = config.CustomSkybox && !config.CustomGradSky && string.Equals(config.SkyboxName, t.Key, StringComparison.OrdinalIgnoreCase);
					Texture2D val4 = EmbeddedAssetStore.M0012(t.Key);
					if (P_0.ListItemDetailed(val5, t.DisplayName, flag12 ? "Selected" : null, val4, null, flag12, 30f))
					{
						config.SkyboxName = t.Key;
						config.CustomGradSky = false;
						config.CustomSkybox = true;
						config.PanoramaSkybox = false;
						Notify("Skybox: " + t.DisplayName, "World", 1);
					}
				});
			}
			P_0.EndSection();
		}
		else if (worldSubTab == 1)
		{
			P_0.BeginSection("Weather & Events");
			config.CustomPrecipitation = P_0.Toggle("w_prc_on", "Weather Particles", config.CustomPrecipitation);
			if (config.CustomPrecipitation)
			{
				DrawSegmentedButtons(P_0, F0123, ref config.PrecipitationStyle);
				config.PrecipitationDensity = P_0.Slider("w_prc_d", "Density", config.PrecipitationDensity, 0.25f, 2.5f, "0.00", "x");
			}
			config.WindControl = P_0.Toggle("w_wnd_on", "Wind Control", config.WindControl);
			if (config.WindControl)
			{
				config.WindStrength = P_0.Slider("w_wnd_s", "Wind Strength", config.WindStrength, 0.2f, 8f, "0.00", "x");
			}
			config.MeteorShowerAuto = P_0.Toggle("w_met_on", "Meteor Shower", config.MeteorShowerAuto);
			if (config.MeteorShowerAuto)
			{
				config.MeteorInterval = P_0.Slider("w_met_int", "Interval", config.MeteorInterval, 3f, 45f, "0", "s");
			}
			config.AutoLightning = P_0.Toggle("w_lgt_on", "Lightning Storm", config.AutoLightning);
			if (config.AutoLightning)
			{
				config.LightningInterval = P_0.Slider("w_lgt_int", "Interval", config.LightningInterval, 2f, 35f, "0", "s");
			}
			P_0.ButtonRow(("Spawn Meteor", () =>
			{
				panoramaLibrary.M2501();
			}, 1), ("Lightning Bolt", () =>
			{
				panoramaLibrary.M2575();
			}, 0));
			P_0.EndSection();
			P_0.BeginSection("Tree & Foliage FX");
			config.TreeFxEnabled = P_0.Toggle("w_tfx_on", "Animated Tree & Leaf FX", config.TreeFxEnabled);
			if (config.TreeFxEnabled)
			{
				DrawSegmentedButtons(P_0, F0122, ref config.TreeFxMode, 4);
				config.TreeFxIntensity = P_0.Slider("w_tfx_int", "FX Intensity", config.TreeFxIntensity, 0.35f, 2f, "0.00", "x");
				config.TreeFxLeafTint = P_0.Toggle("w_tfx_tint", "Sync Canopy Foliage Tint", config.TreeFxLeafTint);
				if (config.TreeFxMode != 0 && config.TreeFxMode != 4)
				{
					config.TreeFxBranchArcs = P_0.Toggle("w_tfx_arc", "Trunk & Branch Energy Veins", config.TreeFxBranchArcs);
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Sky Phenomena");
			config.WorldAuroraOverride = P_0.Toggle("w_aur_on", "Aurora Borealis", config.WorldAuroraOverride);
			if (config.WorldAuroraOverride)
			{
				config.WorldAuroraIntensity = P_0.Slider("w_auri", "Aurora", config.WorldAuroraIntensity, 0f, 3f, "0.00", "x");
			}
			config.CelestialOverride = P_0.Toggle("w_cel_on", "Celestial Bodies", config.CelestialOverride);
			if (config.CelestialOverride)
			{
				config.CelestialMode = P_0.Dropdown("w_cel_m", "Body", config.CelestialMode, F0119);
				config.CelestialScale = P_0.Slider("w_cel_s", "Scale", config.CelestialScale, 0.35f, 3f, "0.00", "x");
				config.CelestialColorIdx = P_0.ColorSwatchRow("Tint", config.CelestialColorIdx);
			}
			P_0.EndSection();
			if (isExternalMultiplayer)
			{
				return;
			}
			P_0.BeginSection("Server Clock & Sandbox", "SP Only");
			float num5 = (WorldState.InSingleplayerWorld ? skyboxController.TimeFraction : F0214);
			float num6 = (config.FreezeTime ? F0214 : num5);
			float num7 = P_0.Slider("w_time", "Server Clock", num6, 0f, 0.999f, "0.00");
			if (!P_0.MeasureOnly && !Mathf.Approximately(num7, num6))
			{
				F0214 = num7;
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2710(F0214);
				}
			}
			config.FreezeTime = P_0.Toggle("w_frz", "Freeze Time", config.FreezeTime);
			if (!config.FreezeTime)
			{
				config.WorldTimeSpeed = P_0.Slider("w_tspd", "Time Speed", config.WorldTimeSpeed, 0f, 25f, "0.0", "x");
			}
			P_0.ButtonRow(("Dawn", () =>
			{
				F0214 = 0.04f;
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2710(F0214);
				}
			}, 0), ("Noon", () =>
			{
				F0214 = 0.22f;
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2710(F0214);
				}
			}, 0), ("Dusk", () =>
			{
				F0214 = 0.43f;
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2710(F0214);
				}
			}, 0), ("Midnight", () =>
			{
				F0214 = 0.72f;
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2710(F0214);
				}
			}, 0));
			bool flag = WorldState.InSingleplayerWorld && LightingManager.isFullMoon;
			P_0.ButtonRow((flag ? "End Moon" : "Full Moon", () =>
			{
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2712();
				}
			}, 0), ("Clear", () =>
			{
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2714();
				}
			}, 0), ("Rain", () =>
			{
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2715();
				}
			}, 0), ("Snow", () =>
			{
				if (WorldState.InSingleplayerWorld)
				{
					skyboxController.M2716();
				}
			}, 0));
			if (WorldState.InSingleplayerWorld)
			{
				skyboxController.M2713();
				if (skyboxController.Weathers.Count > 0 && P_0.Foldout("w_weathers", $"Custom Weathers ({skyboxController.Weathers.Count})"))
				{
					P_0.Space(2f);
					P_0.CustomRow("w_weather_list", 116f, skyboxController.Weathers.Count, 26f, (int index, Rect val5) =>
					{
						//IL_001d: Unknown result type (might be due to invalid IL or missing references)
						WeatherAssetBase val4 = skyboxController.Weathers[index];
						if (P_0.ListItem(val5, ((Asset)val4).FriendlyName))
						{
							skyboxController.M2717(val4);
						}
					});
				}
			}
			if (P_0.Foldout("w_sbx_fold", "Sandbox & Base Tools"))
			{
				config.BuildAnywhere = P_0.Keybind("BuildAnywhere", "Build Anywhere", config.BuildAnywhere, ref config.BuildAnywhereKey);
				if (config.BuildAnywhere)
				{
					config.BuildAirDistance = P_0.Slider("w_bdist", "Reach Distance", config.BuildAirDistance, 3f, 25f, "0.0", "m");
				}
				config.InfiniteBuildItems = P_0.Toggle("w_binf", "Infinite Build Items", config.InfiniteBuildItems);
				config.RemoveMapBorders = P_0.Toggle("w_nobord", "Remove Map Borders", config.RemoveMapBorders);
				config.NatureScaleEnabled = P_0.Toggle("w_nsc_on", "Nature Scale", config.NatureScaleEnabled);
				if (config.NatureScaleEnabled)
				{
					config.NatureScaleMultiplier = P_0.Slider("w_nsc", "Tree Scale", config.NatureScaleMultiplier, 0.25f, 3.5f, "0.00", "x");
				}
				config.WorldGravityScale = P_0.Slider("w_grav", "World Gravity", config.WorldGravityScale, -0.5f, 2.5f, "0.00", "x");
				config.StrikeRadius = P_0.Slider("w_srad", "Strike Radius", config.StrikeRadius, 6f, 45f, "0", "m");
				P_0.ButtonRow(("Orbital Strike", () =>
				{
					skyboxController.OrbitalStrike();
				}, 1), ("Meteor Carpet", () =>
				{
					skyboxController.MeteorCarpet();
				}, 2));
				P_0.ButtonRow(("Shockwave", () =>
				{
					skyboxController.ShockwavePulse(config.StrikeRadius);
				}, 0), ("3x Airdrops", () =>
				{
					skyboxController.SpawnAirdropCarpet();
				}, 1));
				P_0.ButtonRow(("Airdrop Here", () =>
				{
					skyboxController.M2719();
				}, 0), ("Random Airdrop", () =>
				{
					skyboxController.M2718();
				}, 0));
				config.BaseRadius = P_0.Slider("w_brad", "Base Radius", config.BaseRadius, 5f, 150f, "0", "m");
				P_0.ButtonRow(("Repair Base", () =>
				{
					skyboxController.M2725(config.BaseRadius);
				}, 1), ("Power & Grow", () =>
				{
					skyboxController.M2726(config.BaseRadius);
				}, 0));
				P_0.ButtonRow(("Open Doors", () =>
				{
					skyboxController.M2727(config.BaseRadius, true);
				}, 0), ("Close Doors", () =>
				{
					skyboxController.M2727(config.BaseRadius, false);
				}, 0), ("Claim All", () =>
				{
					skyboxController.M2728(config.BaseRadius);
				}, 0));
				P_0.ButtonRow(("Regrow Nodes", () =>
				{
					skyboxController.M2731();
				}, 0), ("Harvest", () =>
				{
					skyboxController.M2732(config.BaseRadius);
				}, 0));
				P_0.ButtonRow(("Clear Loot", () =>
				{
					skyboxController.M2724(config.BaseRadius);
				}, 0), ("Wipe Builds", () =>
				{
					skyboxController.M2730();
				}, 2));
			}
			P_0.EndSection();
		}
		else if (worldSubTab == 2)
		{
			int num8 = Mathf.Clamp(F0169, 0, 9);
			string text = WorldColors.F2420[num8];
			P_0.BeginSection("Map Palette");
			for (int num9 = 0; num9 < 2; num9++)
			{
				P_0.Space(2f);
				Rect val = P_0.Row(26f);
				if (P_0.MeasureOnly)
				{
					continue;
				}
				float num10 = (val.width - 8f) / 3f;
				for (int num11 = 0; num11 < 3; num11++)
				{
					int num12 = num9 * 3 + num11;
					if (num12 >= WorldColors.F2421.Length)
					{
						break;
					}
					if (UiTheme.Button(new Rect(val.x + (float)num11 * (num10 + 4f), val.y, num10, val.height), WorldColors.F2421[num12]))
					{
						worldColorizer.ApplyPalettePreset(config, num12);
						Notify("Palette: " + WorldColors.F2421[num12], "World", 1);
					}
				}
			}
			P_0.Space(2f);
			P_0.ButtonRow(("Rescan World", () =>
			{
				worldColorizer.M2457();
				Notify("World materials rescanned", "World", 1);
			}, 0), ("Reset Colors", () =>
			{
				worldColorizer.ResetAll(config);
				Notify("Reset world colors", "World", 2);
			}, 2));
			P_0.Separator();
			for (int num13 = 0; num13 < 10; num13++)
			{
				Rect val2 = P_0.Row(28f);
				if (!P_0.MeasureOnly)
				{
					Event current = Event.current;
					bool flag2 = num8 == num13;
					bool flag3 = UiTheme.F0397 && val2.Contains(current.mousePosition);
					if (flag2)
					{
						UiTheme.DrawStyleRect(val2, UiTheme.F0357);
					}
					else if (flag3)
					{
						UiTheme.DrawStyleRect(val2, UiTheme.F0359);
					}
					if (!UiTheme.M0470(config.WorldColHex[num13], out var white))
					{
						white = Color.white;
					}
					UiTheme.DrawDot(new Rect(val2.x + 8f, val2.y + 9f, 10f, 10f), white);
					Rect val3 = UiTheme.PixelRect(val2.xMax - 34f - 4f, val2.y + (val2.height - 19f) * 0.5f, 34f, 19f);
					UiTheme.DrawText(UiTheme.PixelRect(val2.x + 24f, val2.y, 160f, val2.height), WorldColors.F2420[num13], flag2 ? UiTheme.F0380 : UiTheme.F0379, flag2 ? UiTheme.F0337 : UiTheme.F0338);
					UiTheme.DrawText(UiTheme.PixelRect(val3.x - 80f, val2.y, 74f, val2.height), config.WorldColHex[num13] ?? "#FFFFFF", UiTheme.F0386, UiTheme.F0339);
					bool flag4 = UiTheme.ToggleSwitch("wcol_sw_" + num13, val3, config.WorldColEnabled[num13]);
					if (flag4 != config.WorldColEnabled[num13])
					{
						config.WorldColEnabled[num13] = flag4;
						config.SyncWorldColorizer();
					}
					if ((((int)current.type == 0 && current.button == 0) & flag3) && !val3.Contains(current.mousePosition))
					{
						F0169 = num13;
						current.Use();
					}
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection(text + " Color");
			bool flag5 = P_0.Toggle("wcol_edit_en", "Enable Channel", config.WorldColEnabled[num8]);
			if (flag5 != config.WorldColEnabled[num8])
			{
				config.WorldColEnabled[num8] = flag5;
				config.SyncWorldColorizer();
			}
			config.WorldColHex[num8] = P_0.ColorPicker("wcol_hex_" + num8, "Color", config.WorldColHex[num8]);
			config.WorldColIntensity[num8] = P_0.Slider("wcol_int_" + num8, "Intensity", config.WorldColIntensity[num8], 0.15f, 2f, "0.00", "x");
			P_0.EndSection();
			P_0.BeginSection("Water Studio");
			config.WaterColorOverride = P_0.Toggle("w_wcol_on", "Water Tint", config.WaterColorOverride);
			config.WaterRainbow = P_0.Toggle("w_wrbw", "Rainbow Water", config.WaterRainbow);
			if (config.WaterColorOverride && !config.WaterRainbow)
			{
				config.WaterColorIdx = P_0.ColorSwatchRow("Water Color", config.WaterColorIdx);
				config.WaterReflectionColorIdx = P_0.ColorSwatchRow("Reflection", config.WaterReflectionColorIdx);
			}
			if (config.WaterColorOverride || config.WaterRainbow)
			{
				config.WaterClarityAlpha = P_0.Slider("w_wcla", "Clarity", config.WaterClarityAlpha, 0.05f, 1f, "0.00");
				config.WaterSpecularBoost = P_0.Slider("w_wspc", "Gloss", config.WaterSpecularBoost, 0f, 2.5f, "0.00", "x");
				config.WaterFoamScale = P_0.Slider("w_wfom", "Foam", config.WaterFoamScale, 0f, 2.5f, "0.00", "x");
				P_0.ButtonRow(("Tropical", () =>
				{
					skyboxController.M2679(0);
				}, 0), ("Crimson", () =>
				{
					skyboxController.M2679(1);
				}, 0), ("Emerald", () =>
				{
					skyboxController.M2679(2);
				}, 0), ("Reset", () =>
				{
					skyboxController.M2679(6);
				}, 2));
			}
			config.ClearUnderwater = P_0.Toggle("w_uwater", "Clear Underwater Vision", config.ClearUnderwater);
			if (WorldState.InSingleplayerWorld)
			{
				config.WorldSeaLevelOverride = P_0.Toggle("w_sea_on", "Sea Level Offset", config.WorldSeaLevelOverride);
				if (config.WorldSeaLevelOverride)
				{
					config.WorldSeaLevelOffset = P_0.Slider("w_sea", "Sea Level", config.WorldSeaLevelOffset, -0.35f, 0.55f, "0.00");
				}
			}
			P_0.EndSection();
			P_0.BeginSection("Surface & Biome");
			config.SeasonPreset = P_0.Dropdown("w_seas", "Season", config.SeasonPreset, F0120);
			config.WorldSnowLevelOverride = P_0.Toggle("w_snw_on", "Snow Altitude Line", config.WorldSnowLevelOverride);
			if (config.WorldSnowLevelOverride)
			{
				config.WorldSnowLevel = P_0.Slider("w_snw", "Snow Altitude", config.WorldSnowLevel, 0f, 1f, "0.00");
			}
			config.WetRoads = P_0.Toggle("w_wet", "Wet Roads", config.WetRoads);
			if (config.WetRoads)
			{
				config.WetRoadsGloss = P_0.Slider("w_wetg", "Road Gloss", config.WetRoadsGloss, 0.3f, 1f, "0.00");
			}
			config.WorldDrawDistBoost = P_0.Toggle("w_ddist", "Boost Draw Distance", config.WorldDrawDistBoost);
			config.CyberpunkNeon = P_0.Toggle("w_cyb", "Cyberpunk Neon", config.CyberpunkNeon);
			if (config.CyberpunkNeon)
			{
				config.CyberpunkIntensity = P_0.Slider("w_cybi", "Neon Intensity", config.CyberpunkIntensity, 0.3f, 3f, "0.00", "x");
			}
			config.MapBlackout = P_0.Toggle("w_blk", "City Blackout", config.MapBlackout);
			P_0.EndSection();
		}
		else
		{
			P_0.BeginSection("Screen Overlay Cleaner", config.CleanScreenOverlays ? "Active" : null);
			P_0.ButtonRow(("Clean All", () =>
			{
				config.SetAllScreenCleaners(true);
				config.NoScopeOverlay = true;
				config.NoCameraShake = true;
				Notify("Enabled all screen cleaners", "World", 1);
			}, 1), ("Restore All", () =>
			{
				config.SetAllScreenCleaners(false);
				config.NoScopeOverlay = false;
				config.NoCameraShake = false;
				Notify("Restored screen overlays", "World", 2);
			}, 2));
			bool flag6 = P_0.Toggle("sc_blood", "Remove Blood & Pain Flash", config.CleanBloodPain);
			if (flag6 != config.CleanBloodPain)
			{
				config.CleanBloodPain = flag6;
				config.SyncCleanScreenOverlays();
			}
			bool flag7 = P_0.Toggle("sc_flash", "Remove Flashbang / Stun", config.CleanStunFlash);
			if (flag7 != config.CleanStunFlash)
			{
				config.CleanStunFlash = flag7;
				config.SyncCleanScreenOverlays();
			}
			bool flag8 = P_0.Toggle("sc_blind", "Remove Blindfold / Mask Blackout", config.CleanBlindfoldMask);
			if (flag8 != config.CleanBlindfoldMask)
			{
				config.CleanBlindfoldMask = flag8;
				config.SyncCleanScreenOverlays();
			}
			bool flag9 = P_0.Toggle("sc_hallu", "Remove Radiation / Drug / Blur", config.CleanHallucinationBlur);
			if (flag9 != config.CleanHallucinationBlur)
			{
				config.CleanHallucinationBlur = flag9;
				config.SyncCleanScreenOverlays();
			}
			bool flag10 = P_0.Toggle("sc_dirt", "Remove Lens Dirt / Flare", config.CleanLensDirt);
			if (flag10 != config.CleanLensDirt)
			{
				config.CleanLensDirt = flag10;
				config.SyncCleanScreenOverlays();
			}
			bool flag11 = P_0.Toggle("sc_rain", "Clear Rain Drops & Puddles", config.CleanWeatherScreen);
			if (flag11 != config.CleanWeatherScreen)
			{
				config.CleanWeatherScreen = flag11;
				config.SyncCleanScreenOverlays();
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Optics & Comfort");
			config.NoScopeOverlay = P_0.Toggle("sc_noscope", "No Scope Black Overlay & Borders", config.NoScopeOverlay);
			P_0.Paragraph("Hides sniper black edges & single-render vignette while keeping aim reticle.");
			config.NoCameraShake = P_0.Toggle("sc_noshk", "No Camera Shake & Flinch", config.NoCameraShake);
			config.ClearUnderwater = P_0.Toggle("sc_uwater", "Clear Underwater Vision", config.ClearUnderwater);
			P_0.EndSection();
		}
	}

	private void DrawRemoverPage(UiLayout P_0)
	{
		P_0.BeginSection("Presets", $"{worldObjectRemover.HiddenObjectCount} hidden");
		P_0.ButtonRow(("FPS Boost", () =>
		{
			config.ClearRemoverFlags();
			config.RemGrass = true;
			config.RemTreeLeavesOnly = true;
			config.RemPropsSmall = true;
			config.RemRubble = true;
			config.RemDecals = true;
			config.RemCloudsAndLights = true;
			config.RemCustomDistance = true;
			config.RemObjectDrawDist = 0.65f;
			config.RemTreeDrawDist = 0.6f;
			config.SyncRemoverMaster();
			Notify("FPS Boost applied", "Remover", 1);
		}, 1), ("Ultra FPS", () =>
		{
			config.ClearRemoverFlags();
			config.RemGrass = true;
			config.RemTrees = true;
			config.RemRocks = true;
			config.RemPropsSmall = true;
			config.RemObjectsMedium = true;
			config.RemRubble = true;
			config.RemDecals = true;
			config.RemCloudsAndLights = true;
			config.RemCustomDistance = true;
			config.RemObjectDrawDist = 0.42f;
			config.RemTreeDrawDist = 0.35f;
			config.RemPotatoQuality = true;
			config.SyncRemoverMaster();
			Notify("Ultra FPS applied", "Remover", 1);
		}, 1), ("Clear Sight", () =>
		{
			config.ClearRemoverFlags();
			config.RemGrass = true;
			config.RemTreeLeavesOnly = true;
			config.RemPropsSmall = true;
			config.SyncRemoverMaster();
			Notify("Clear Sight applied", "Remover", 1);
		}, 0), ("Restore All", () =>
		{
			config.HideGrass = false;
			config.HideWaterSurface = false;
			worldObjectRemover.RestoreAll();
			config.ClearRemoverFlags();
			Notify("Restored world objects", "Remover", 2);
		}, 2));
		P_0.EndSection();
		P_0.BeginSection("Engine FPS Optimizer", (PerformanceStats.FrameMs > 0.1f) ? $"{PerformanceStats.FrameMs:0.1} ms" : null);
		P_0.Paragraph(PerformanceStats.GetPerformanceLine(config));
		config.FpsForceNoVSync = P_0.Toggle("fps_novsync", "Force VSync Off (Uncap FPS)", config.FpsForceNoVSync);
		config.FpsDisablePlanarReflections = P_0.Toggle("fps_noplanar", "Disable Water Planar Reflections", config.FpsDisablePlanarReflections);
		config.FpsOptimizeRenderPipeline = P_0.Toggle("fps_lowpipe", "Low Pipeline Overhead (SSR / AO / Shafts)", config.FpsOptimizeRenderPipeline);
		config.HudPerfMonitor = P_0.Toggle("fps_perfhud", "Live Frame & Cheat ms Overlay", config.HudPerfMonitor);
		P_0.ButtonRow(("Competitive 144+ FPS", () =>
		{
			config.FpsForceNoVSync = true;
			config.FpsDisablePlanarReflections = true;
			config.FpsOptimizeRenderPipeline = true;
			config.MotionBlurEnabled = false;
			config.HudPerfMonitor = true;
			PerformanceStats.ApplyGraphicsOptimizations(config);
			config.Save();
			Notify("Applied engine FPS optimization", "Performance", 1);
		}, 1), ("Restore Engine", () =>
		{
			config.FpsForceNoVSync = false;
			config.FpsDisablePlanarReflections = false;
			config.FpsOptimizeRenderPipeline = false;
			PerformanceStats.RestoreGraphicsSettings();
			config.Save();
			Notify("Restored engine settings", "Performance", 2);
		}, 0));
		P_0.EndSection();
		P_0.BeginSection("Nature & Foliage");
		ToggleRemoverOption(P_0, "rem_grass", "Hide Grass", ref config.RemGrass);
		ToggleRemoverOption(P_0, "rem_trees", "Hide Trees", ref config.RemTrees);
		ToggleRemoverOption(P_0, "rem_leaves", "Hide Tree Leaves", ref config.RemTreeLeavesOnly);
		ToggleRemoverOption(P_0, "rem_rocks", "Hide Rocks", ref config.RemRocks);
		ToggleRemoverOption(P_0, "rem_water", "Hide Water", ref config.RemWater);
		P_0.EndSection();
		P_0.NextColumn();
		P_0.BeginSection("Buildings & Props");
		ToggleRemoverOption(P_0, "rem_large", "Hide Buildings", ref config.RemBuildingsLarge);
		ToggleRemoverOption(P_0, "rem_med", "Hide Medium Objects", ref config.RemObjectsMedium);
		ToggleRemoverOption(P_0, "rem_small", "Hide Small Props", ref config.RemPropsSmall);
		ToggleRemoverOption(P_0, "rem_rubble", "Hide Rubble", ref config.RemRubble);
		ToggleRemoverOption(P_0, "rem_decals", "Hide Decals", ref config.RemDecals);
		ToggleRemoverOption(P_0, "rem_bar", "Hide Barricades", ref config.RemBarricades);
		ToggleRemoverOption(P_0, "rem_lights", "Hide Scene Lights", ref config.RemCloudsAndLights);
		P_0.EndSection();
		P_0.BeginSection("Draw Distance & Eraser", $"{worldObjectRemover.ErasedCount} erased");
		ToggleRemoverOption(P_0, "rem_quality_low", "Low Shadow/LOD Boost", ref config.RemPotatoQuality);
		ToggleRemoverOption(P_0, "rem_dist_on", "Custom Draw Distance", ref config.RemCustomDistance);
		if (config.RemCustomDistance)
		{
			config.RemObjectDrawDist = P_0.Slider("rem_odist", "Object Distance", config.RemObjectDrawDist, 0.1f, 1.5f, "0.00", "x");
			config.RemTreeDrawDist = P_0.Slider("rem_tdist", "Tree Distance", config.RemTreeDrawDist, 0.1f, 1.5f, "0.00", "x");
		}
		P_0.KeybindCompact("CrosshairRemover", "Eraser Key", ref config.CrosshairRemoverKey);
		P_0.Paragraph("Status: " + worldObjectRemover.LastEraseMessage);
		P_0.ButtonRow(("Erase Aimed", () =>
		{
			Notify(worldObjectRemover.EraseUnderCrosshair(), "Remover", 1);
		}, 1), ("Undo", () =>
		{
			Notify(worldObjectRemover.UndoErase(), "Remover");
		}, 0), ("Restore", () =>
		{
			worldObjectRemover.RestoreAllErased();
			Notify(worldObjectRemover.LastEraseMessage, "Remover", 2);
		}, 2));
		P_0.EndSection();
	}

	private void DrawPlayerTab(UiLayout P_0)
	{
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		if (isExternalMultiplayer && playerSubTab == 0)
		{
			playerSubTab = 1;
		}
		if (playerSubTab == 0)
		{
			P_0.BeginSection("Vitals");
			config.GodMode = P_0.Keybind("GodMode", "God Mode", config.GodMode, ref config.GodModeKey);
			P_0.KeybindRow("Heal", "Full Heal", "Heal", ref config.HealKey, () =>
			{
				playerSurvival.M1606();
			});
			config.InfiniteStamina = P_0.Toggle("p_stam", "Infinite Stamina", config.InfiniteStamina);
			config.InfiniteOxygen = P_0.Toggle("p_oxy", "Infinite Oxygen", config.InfiniteOxygen);
			config.NoHunger = P_0.Toggle("p_food", "No Hunger", config.NoHunger);
			config.NoThirst = P_0.Toggle("p_wat", "No Thirst", config.NoThirst);
			config.NoVirus = P_0.Toggle("p_vir", "No Virus", config.NoVirus);
			config.NoBleeding = P_0.Toggle("p_bld", "No Bleeding", config.NoBleeding);
			config.NoBrokenLegs = P_0.Toggle("p_leg", "No Broken Legs", config.NoBrokenLegs);
			config.KeepWarm = P_0.Toggle("p_wrm", "Warmth Immunity", config.KeepWarm);
			P_0.EndSection();
			P_0.BeginSection("Progression");
			P_0.Button("Max All Skills", () =>
			{
				playerSurvival.M1608();
			}, 1);
			P_0.ButtonRow(("+1k XP", () =>
			{
				playerSurvival.M1607(1000);
			}, 0), ("+10k XP", () =>
			{
				playerSurvival.M1607(10000);
			}, 0), ("+50k XP", () =>
			{
				playerSurvival.M1607(50000);
			}, 0));
			P_0.ButtonRow(("Villain", () =>
			{
				playerSurvival.M1609(-200);
			}, 0), ("Neutral", () =>
			{
				playerSurvival.M1609(0);
			}, 0), ("Paragon", () =>
			{
				playerSurvival.M1609(200);
			}, 0));
			P_0.Button("Respawn", () =>
			{
				playerSurvival.M1610();
			}, 2);
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Mobility");
			config.Fly = P_0.Keybind("Fly", "Flight", config.Fly, ref config.FlyKey);
			if (config.Fly)
			{
				config.FlySpeed = P_0.Slider("p_flys", "Flight Speed", config.FlySpeed, 4f, 90f);
			}
			config.GrapplingHook = P_0.Keybind("Grapple", "Grappling Hook", config.GrapplingHook, ref config.GrappleKey);
			if (config.GrapplingHook)
			{
				config.GrappleUseMiddleMouse = P_0.Toggle("p_gm3", "Middle Mouse Trigger", config.GrappleUseMiddleMouse);
				config.GrappleRange = P_0.Slider("p_grng", "Range", config.GrappleRange, 30f, 350f, "0", "m");
				config.GrappleSpeed = P_0.Slider("p_gspd", "Pull Speed", config.GrappleSpeed, 15f, 85f, "0", " m/s");
			}
			config.WallClimb = P_0.Toggle("p_wall", "Wall Climb", config.WallClimb);
			if (config.WallClimb)
			{
				config.WallClimbSpeed = P_0.Slider("p_wspd", "Climb Speed", config.WallClimbSpeed, 4f, 22f, "0.0", " m/s");
			}
			config.JesusMode = P_0.Keybind("Jesus", "Walk on Water", config.JesusMode, ref config.JesusKey);
			config.AirJump = P_0.Keybind("AirJump", "Air Jump", config.AirJump, ref config.AirJumpKey);
			P_0.EndSection();
			P_0.BeginSection("Multipliers");
			config.SpeedMultiplier = P_0.Slider("p_spd", "Walk Speed", config.SpeedMultiplier, 0.5f, 8f, "0.0", "x");
			config.JumpMultiplier = P_0.Slider("p_jmp", "Jump Power", config.JumpMultiplier, 0.5f, 6f, "0.0", "x");
			config.GravityMultiplier = P_0.Slider("p_grav", "Gravity", config.GravityMultiplier, 0.05f, 2f, "0.00", "x");
			P_0.Button("Reset Multipliers", () =>
			{
				playerSurvival.M1602();
			});
			P_0.EndSection();
		}
		else if (playerSubTab == 1)
		{
			string text = (config.MotionBlurEnabled ? PhotoStudio.F1455[Mathf.Clamp(config.MotionBlurMode, 0, PhotoStudio.F1455.Length - 1)] : null);
			P_0.BeginSection("Motion Blur & Post-FX", text);
			config.MotionBlurEnabled = P_0.Keybind("MotionBlur", "Motion Blur", config.MotionBlurEnabled, ref config.MotionBlurKey);
			if (config.MotionBlurEnabled)
			{
				config.MotionBlurMode = P_0.Dropdown("mb_mode", "Engine", config.MotionBlurMode, PhotoStudio.F1455);
				config.MotionBlurStrength = P_0.Slider("mb_str", "Strength", config.MotionBlurStrength, 0.1f, 1.5f, "0.00", "x");
				if (config.MotionBlurMode != 1)
				{
					config.MotionBlurSamples = Mathf.RoundToInt(P_0.Slider("mb_smp", "Shutter Samples", config.MotionBlurSamples, 4f, 24f));
					config.MotionBlurKeepGunCrisp = P_0.Toggle("mb_gun", "Keep Held Weapon Crisp", config.MotionBlurKeepGunCrisp);
				}
				config.MotionBlurAdsReduce = P_0.Toggle("mb_ads", "Reduce Blur While Aiming (ADS)", config.MotionBlurAdsReduce);
			}
			config.PostFxBloom = P_0.Toggle("pfx_blm", "HDR Bloom", config.PostFxBloom);
			if (config.PostFxBloom)
			{
				config.PostFxBloomIntensity = P_0.Slider("pfx_blmi", "Bloom Intensity", config.PostFxBloomIntensity, 0.1f, 2.5f, "0.00", "x");
				config.PostFxBloomThreshold = P_0.Slider("pfx_blmt", "Glow Threshold", config.PostFxBloomThreshold, 0.4f, 1.6f, "0.00");
			}
			config.PostFxAmbientOcclusion = P_0.Toggle("pfx_ao", "Ambient Occlusion (SSAO)", config.PostFxAmbientOcclusion);
			if (config.PostFxAmbientOcclusion)
			{
				config.PostFxAoIntensity = P_0.Slider("pfx_aoi", "Shadow Depth", config.PostFxAoIntensity, 0.15f, 2f, "0.00", "x");
			}
			config.PostFxChromatic = P_0.Toggle("pfx_chr", "Chromatic Aberration", config.PostFxChromatic);
			if (config.PostFxChromatic)
			{
				config.PostFxChromaticAmount = P_0.Slider("pfx_chra", "Lens Fringe", config.PostFxChromaticAmount, 0.05f, 1f, "0.00");
			}
			P_0.EndSection();
			P_0.BeginSection("Camera & FOV");
			P_0.KeybindRow("ThirdPerson", "Third Person", "Switch", ref config.ThirdPersonKey, () =>
			{
				cameraTools.TogglePerspective();
			});
			config.ForceThirdperson = P_0.Toggle("c_f3p", "Force Third-Person (Bypass 1P Lock)", config.ForceThirdperson);
			if (config.ForceThirdperson)
			{
				config.ThirdpersonDistance = P_0.Slider("c_3pdist", "3P Camera Distance", config.ThirdpersonDistance, 1.2f, 6.5f, "0.0", "m");
			}
			config.FreeLookEnabled = P_0.Keybind("FreeLook", "FreeLook (Hold Key)", config.FreeLookEnabled, ref config.FreeLookKey);
			config.NoScopeOverlay = P_0.Toggle("c_noscope", "No Scope Overlay", config.NoScopeOverlay);
			config.CustomFovEnabled = P_0.Toggle("c_fov", "Custom FOV", config.CustomFovEnabled);
			if (config.CustomFovEnabled)
			{
				config.CustomFov = P_0.Slider("c_fovv", "Field of View", config.CustomFov, 50f, 110f, "0", " deg");
			}
			config.AspectRatioEnabled = P_0.Toggle("c_ar_on", "Aspect Ratio Override", config.AspectRatioEnabled);
			if (config.AspectRatioEnabled)
			{
				int aspectRatioMode = config.AspectRatioMode;
				DrawSegmentedButtons(P_0, F0121, ref config.AspectRatioMode, 4);
				if (config.AspectRatioMode != aspectRatioMode && config.AspectRatioMode != 6)
				{
					config.AspectRatioValue = FreecamController.GetAspectRatio(config);
				}
				if (config.AspectRatioMode == 6)
				{
					config.AspectRatioValue = P_0.Slider("c_ar_v", "Custom Ratio", config.AspectRatioValue, 0.8f, 3.5f, "0.00", ":1");
				}
				else
				{
					P_0.Paragraph($"Active ratio: {FreecamController.GetAspectRatio(config):0.00}:1 ({F0121[Mathf.Clamp(config.AspectRatioMode, 0, F0121.Length - 1)]})");
				}
			}
			config.ZoomEnabled = P_0.Keybind("Zoom", "Hold Zoom", config.ZoomEnabled, ref config.ZoomKey);
			if (config.ZoomEnabled)
			{
				config.ZoomFov = P_0.Slider("c_zfov", "Zoom FOV", config.ZoomFov, 8f, 55f, "0", " deg");
			}
			config.AdsSensitivityEnabled = P_0.Toggle("c_adssens", "ADS / Scope Sensitivity", config.AdsSensitivityEnabled);
			if (config.AdsSensitivityEnabled)
			{
				config.AdsSensitivityMultiplier = P_0.Slider("c_adssensm", "ADS Sensitivity Mult", config.AdsSensitivityMultiplier, 0.2f, 2.5f, "0.00", "x");
			}
			config.NoCameraShake = P_0.Toggle("c_shk", "No Camera Shake", config.NoCameraShake);
			P_0.EndSection();
			P_0.BeginSection("Admin Freecam", cameraTools.IsFreecamActive ? $"{cameraTools.FreecamDistance:0.#}m" : null);
			config.FreecamEnabled = P_0.Keybind("Freecam", "Admin Freecam", config.FreecamEnabled, ref config.FreecamKey);
			if (config.FreecamEnabled)
			{
				config.FreecamMode = P_0.Dropdown("fc_mode", "Mode", config.FreecamMode, F0131);
				config.FreecamSpeed = P_0.Slider("fc_spd", "Speed (Scroll)", config.FreecamSpeed, 2f, 90f, "0.0", " m/s");
				config.FreecamFov = P_0.Slider("fc_fov", "FOV (RMB+Scroll)", config.FreecamFov, 25f, 125f, "0", " deg");
				config.FreecamSmooth = P_0.Slider("fc_smt", "Smoothing", config.FreecamSmooth, 0f, 0.9f, "0.00");
				config.FreecamFreezeMovement = P_0.Toggle("fc_frz", "Freeze Character Body", config.FreecamFreezeMovement);
				config.FreecamShowThirdPersonBody = P_0.Toggle("fc_3p", "Show Local 3P Body", config.FreecamShowThirdPersonBody);
				if (!isExternalMultiplayer)
				{
					P_0.Button("Teleport Body to Cam", () =>
					{
						cameraTools.TeleportToFreecam();
					}, 1);
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Viewmodel");
			config.ViewmodelOverride = P_0.Toggle("vm_on", "Viewmodel Offset", config.ViewmodelOverride);
			if (config.ViewmodelOverride)
			{
				config.ViewmodelX = P_0.Slider("vm_x", "Horizontal (X)", config.ViewmodelX, -0.45f, 0.45f, "0.00");
				config.ViewmodelY = P_0.Slider("vm_y", "Vertical (Y)", config.ViewmodelY, -0.45f, 0.45f, "0.00");
				config.ViewmodelZ = P_0.Slider("vm_z", "Depth (Z)", config.ViewmodelZ, -0.45f, 0.55f, "0.00");
				config.ViewmodelRoll = P_0.Slider("vm_r", "Roll", config.ViewmodelRoll, -45f, 45f, "0.0", " deg");
				config.ViewmodelFov = P_0.Slider("vm_f", "Viewmodel FOV", config.ViewmodelFov, 35f, 100f, "0", " deg");
				P_0.Button("Reset Viewmodel", () =>
				{
					cameraTools.ResetViewmodelOffsets();
					Notify("Reset viewmodel");
				});
			}
			P_0.EndSection();
			P_0.BeginSection("Color Grading & Filters");
			config.ScreenPostFxMode = P_0.Dropdown("fx_post", "Retro Filter", config.ScreenPostFxMode, F0124);
			if (config.ScreenPostFxMode != 0)
			{
				config.ScreenPostFxStrength = P_0.Slider("fx_post_s", "Filter Strength", config.ScreenPostFxStrength, 0.1f, 1.5f, "0.00", "x");
			}
			config.GradingVignette = P_0.Slider("fx_cg_vig", "Cinematic Vignette", config.GradingVignette, 0f, 0.85f, "0.00");
			config.ColorGradingEnabled = P_0.Toggle("fx_cg_on", "Color Grading", config.ColorGradingEnabled);
			if (config.ColorGradingEnabled)
			{
				config.GradingBrightness = P_0.Slider("fx_cg_brt", "Brightness", config.GradingBrightness, 0.4f, 1.8f, "0.00");
				config.GradingContrast = P_0.Slider("fx_cg_con", "Contrast", config.GradingContrast, 0.5f, 1.8f, "0.00");
				config.GradingSaturation = P_0.Slider("fx_cg_sat", "Saturation", config.GradingSaturation, 0f, 1.8f, "0.00");
				config.GradingTemperature = P_0.Slider("fx_cg_tmp", "Temperature", config.GradingTemperature, -1f, 1f, "0.00");
				P_0.Button("Reset Grading", () =>
				{
					config.GradingBrightness = 1f;
					config.GradingContrast = 1f;
					config.GradingSaturation = 1f;
					config.GradingTemperature = 0f;
					config.GradingVignette = 0f;
				});
			}
			P_0.EndSection();
			P_0.BeginSection(isExternalMultiplayer ? "Nightvision & Photo Studio" : "Nightvision, Time & Photo");
			config.Nightvision = P_0.Keybind("Nightvision", "Nightvision", config.Nightvision, ref config.NightvisionKey);
			if (config.Nightvision)
			{
				config.NightvisionStyle = P_0.Dropdown("nv_sty", "Style", config.NightvisionStyle, F0092);
				config.NightvisionRange = P_0.Slider("nv_rng", "Range", config.NightvisionRange, 30f, 350f, "0", "m");
				config.NightvisionIntensity = P_0.Slider("nv_int", "Brightness", config.NightvisionIntensity, 0.5f, 4f, "0.0");
			}
			if (!isExternalMultiplayer)
			{
				P_0.KeybindRow("SlowMo", "Slow Motion", "Toggle", ref config.SlowMoKey, () =>
				{
					cameraTools.ToggleTimeScale();
				});
				config.TimeScale = P_0.Slider("c_ts", "Time Scale", config.TimeScale, 0.15f, 4f, "0.00", "x");
				P_0.Button("Unlock Editor Freecam", () =>
				{
					cameraTools.UnlockFreecam();
				});
			}
			config.PhotoStudioMode = P_0.Keybind("PhotoStudio", "Photo Studio", config.PhotoStudioMode, ref config.PhotoStudioKey);
			if (config.PhotoStudioMode || P_0.Foldout("w_ph_adv", "Photo Settings"))
			{
				P_0.KeybindCompact("PhotoCapture", "Capture Key", ref config.PhotoCaptureKey);
				config.PhotoFov = P_0.Slider("ph_fov", "Lens FOV", config.PhotoFov, 20f, 120f, "0", " deg");
				config.PhotoRoll = P_0.Slider("ph_roll", "Roll", config.PhotoRoll, -45f, 45f, "0", " deg");
				if (!isExternalMultiplayer)
				{
					config.PhotoFreezeTime = P_0.Toggle("ph_frz", "Freeze World", config.PhotoFreezeTime);
				}
				config.PhotoHideHud = P_0.Toggle("ph_hud", "Hide HUD", config.PhotoHideHud);
				P_0.Button("Save Screenshot", () =>
				{
					postFxController.M1647();
				}, 1);
			}
			if (!isExternalMultiplayer)
			{
				config.TimelapseMode = P_0.Toggle("w_tl_on", "Timelapse", config.TimelapseMode);
				if (config.TimelapseMode)
				{
					config.TimelapseSpeed = P_0.Slider("w_tl_spd", "Speed", config.TimelapseSpeed, 2f, 60f, "0", "x");
					config.TimelapseOrbitCam = P_0.Toggle("w_tl_orb", "Orbit Camera", config.TimelapseOrbitCam);
					config.TimelapseHideHud = P_0.Toggle("w_tl_hud", "Hide HUD", config.TimelapseHideHud);
				}
			}
			P_0.EndSection();
		}
		else if (playerSubTab == 2)
		{
			P_0.BeginSection("Companion Pet");
			P_0.Button("Third Person", () =>
			{
				cameraTools.TogglePerspective();
			});
			config.CompanionPet = P_0.Toggle("pet_on", "Companion Pet", config.CompanionPet);
			if (config.CompanionPet)
			{
				config.PetStyle = P_0.Dropdown("pet_sty", "Pet", config.PetStyle, CharacterCosmetics.PetStyleNames);
				config.PetBehavior = P_0.Dropdown("pet_beh", "Mode", config.PetBehavior, CharacterCosmetics.PetBehaviorNames);
				config.PetScale = P_0.Slider("pet_scl", "Scale", config.PetScale, 0.5f, 2.2f, "0.00", "x");
				config.PetDistance = P_0.Slider("pet_dst", "Distance", config.PetDistance, 0.5f, 2.2f, "0.00", "x");
				config.PetRainbow = P_0.Toggle("pet_rbw", "Rainbow", config.PetRainbow);
				if (!config.PetRainbow)
				{
					config.PetColorIdx = P_0.ColorSwatchRow("Color", config.PetColorIdx);
				}
				if (P_0.Foldout("pet_adv", "Behavior & Extras"))
				{
					config.PetRealisticTracking = P_0.Toggle("pet_trk", "Lifelike Gait", config.PetRealisticTracking);
					config.PetShowName = P_0.Toggle("pet_tag", "Nametag", config.PetShowName);
					if (config.PetShowName)
					{
						string petName = config.PetName ?? "thojyy";
						DrawTextFieldRow(P_0, "Name", ref petName, 24);
						config.PetName = petName;
					}
					config.PetLootMagnet = P_0.Toggle("pet_mag", "Loot Shimmer", config.PetLootMagnet);
					config.PetCombatZap = P_0.Toggle("pet_zap", "Zap Arcs", config.PetCombatZap);
				}
			}
			P_0.EndSection();
			P_0.BeginSection("Auras & Footprints");
			config.ParticleAura = P_0.Toggle("aura_on", "Particle Aura", config.ParticleAura);
			if (config.ParticleAura)
			{
				config.ParticleAuraStyle = P_0.Dropdown("aura_sty", "Style", config.ParticleAuraStyle, CharacterCosmetics.AuraNames);
				if (P_0.Foldout("aura_adv", "Radius & Color"))
				{
					config.ParticleAuraRadius = P_0.Slider("aura_rad", "Radius", config.ParticleAuraRadius, 1f, 6.5f, "0.0", "m");
					config.ParticleAuraDensity = P_0.Slider("aura_den", "Density", config.ParticleAuraDensity, 0.25f, 2.5f, "0.00", "x");
					config.ParticleAuraRainbow = P_0.Toggle("aura_rbw", "Rainbow", config.ParticleAuraRainbow);
					if (!config.ParticleAuraRainbow)
					{
						config.ParticleAuraColorIdx = P_0.ColorSwatchRow("Color", config.ParticleAuraColorIdx);
					}
				}
			}
			config.FootstepTrail = P_0.Toggle("foot_on", "Footprints", config.FootstepTrail);
			if (config.FootstepTrail)
			{
				config.FootprintStyle = P_0.Dropdown("fp_sty", "Style", config.FootprintStyle, CharacterCosmetics.TrailNames);
				if (config.FootprintStyle != 3)
				{
					config.FootprintColorIdx = P_0.ColorSwatchRow("Color", config.FootprintColorIdx);
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			P_0.BeginSection("Headpiece");
			config.ChinaHat = P_0.Toggle("hat_on", "Headpiece", config.ChinaHat);
			if (config.ChinaHat)
			{
				config.ChinaHatStyle = P_0.Dropdown("hat_sty", "Style", config.ChinaHatStyle, CharacterCosmetics.ChinaHatNames);
				config.ChinaHatScale = P_0.Slider("hat_scl", "Scale", config.ChinaHatScale, 0.5f, 1.8f, "0.00", "x");
				config.ChinaHatHeightOffset = P_0.Slider("hat_off", "Height Offset", config.ChinaHatHeightOffset, -0.3f, 0.4f, "+0.00;-0.00;0.00", "m");
				if (config.ChinaHatStyle == 1 || config.ChinaHatStyle == 4 || config.ChinaHatStyle == 6 || config.ChinaHatStyle == 11)
				{
					config.ChinaHatSpinSpeed = P_0.Slider("hat_spn", "Spin Speed", config.ChinaHatSpinSpeed, 0f, 3f, "0.00", "x");
				}
				if (Mathf.Abs(config.ChinaHatHeightOffset) > 0.005f || Mathf.Abs(config.ChinaHatScale - 1f) > 0.01f || Mathf.Abs(config.ChinaHatSpinSpeed - 1f) > 0.01f)
				{
					P_0.Button("Reset Fit", () =>
					{
						config.ChinaHatScale = 1f;
						config.ChinaHatHeightOffset = 0f;
						config.ChinaHatSpinSpeed = 1f;
					});
				}
				config.ChinaHatRainbow = P_0.Toggle("hat_rbw", "Rainbow", config.ChinaHatRainbow);
				if (!config.ChinaHatRainbow)
				{
					config.ChinaHatColorIdx = P_0.ColorSwatchRow("Color", config.ChinaHatColorIdx);
				}
			}
			P_0.EndSection();
			P_0.BeginSection("Wings & Afterimages");
			config.WingsEnabled = P_0.Toggle("wng_on", "Wings", config.WingsEnabled);
			if (config.WingsEnabled)
			{
				config.WingsStyle = P_0.Dropdown("wng_sty", "Style", config.WingsStyle, CharacterCosmetics.WingsNames);
				config.WingsScale = P_0.Slider("wng_scl", "Scale", config.WingsScale, 0.5f, 2.2f, "0.00", "x");
				config.WingsFlapSpeed = P_0.Slider("wng_spd", "Flap Speed", config.WingsFlapSpeed, 0.25f, 2.2f, "0.00", "x");
				if (P_0.Foldout("wng_fit", "Alignment"))
				{
					config.WingsHeightOffset = P_0.Slider("wng_hoff", "Height Offset", config.WingsHeightOffset, -0.2f, 0.25f, "+0.00;-0.00;0.00", "m");
					config.WingsBackOffset = P_0.Slider("wng_boff", "Back Offset", config.WingsBackOffset, -0.15f, 0.25f, "+0.00;-0.00;0.00", "m");
					P_0.Button("Reset Alignment", () =>
					{
						config.WingsHeightOffset = 0f;
						config.WingsBackOffset = 0f;
						config.WingsScale = 1f;
						config.WingsFlapSpeed = 1f;
					});
				}
				config.WingsRainbow = P_0.Toggle("wng_rbw", "Rainbow", config.WingsRainbow);
				if (!config.WingsRainbow)
				{
					config.WingsColorIdx = P_0.ColorSwatchRow("Color", config.WingsColorIdx);
				}
			}
			config.GhostTrail = P_0.Toggle("gst_on", "Ghost Trail", config.GhostTrail);
			if (config.GhostTrail)
			{
				config.GhostTrailColorIdx = P_0.ColorSwatchRow("Color", config.GhostTrailColorIdx);
				config.GhostTrailInterval = P_0.Slider("gst_int", "Interval", config.GhostTrailInterval, 0.03f, 0.25f, "0.00", "s");
				config.GhostTrailLifetime = P_0.Slider("gst_lif", "Fade Time", config.GhostTrailLifetime, 0.15f, 1.2f, "0.00", "s");
			}
			config.ApplyCosmeticsToPlayers = P_0.Toggle("cos_rem", "Show on Other Players", config.ApplyCosmeticsToPlayers);
			P_0.EndSection();
		}
		else
		{
			DrawHudPage(P_0);
		}
	}

	private void DrawHudPage(UiLayout P_0)
	{
		P_0.BeginSection("HUD Widgets");
		config.Watermark = P_0.Toggle("wm_on", "Watermark", config.Watermark);
		if (config.Watermark && P_0.Foldout("wm_fold", "Watermark Options"))
		{
			string watermarkUser = config.WatermarkUser ?? "User";
			DrawTextFieldRow(P_0, "User", ref watermarkUser, 24);
			config.WatermarkUser = watermarkUser;
			string watermarkStatus = config.WatermarkStatus ?? "Dev";
			DrawTextFieldRow(P_0, "Tag", ref watermarkStatus, 28);
			config.WatermarkStatus = watermarkStatus;
			config.WatermarkCorner = P_0.Dropdown("wm_cor", "Corner", config.WatermarkCorner, F0094);
			config.WatermarkStyle = P_0.Dropdown("wm_sty", "Style", config.WatermarkStyle, F0095);
			config.WatermarkShowFps = P_0.Toggle("wm_fps", "Show FPS", config.WatermarkShowFps);
			config.WatermarkShowCoords = P_0.Toggle("wm_pos", "Show Coordinates", config.WatermarkShowCoords);
			config.WatermarkShowMods = P_0.Toggle("wm_mod", "Show Active Count", config.WatermarkShowMods);
		}
		config.HudArrayList = P_0.Toggle("hud_arr_on", "Active Modules", config.HudArrayList);
		if (config.HudArrayList)
		{
			config.HudArrayListCorner = P_0.Dropdown("hud_arr_cor", "Corner", config.HudArrayListCorner, F0081);
			config.HudArrayListColorMode = P_0.Dropdown("hud_arr_col", "Color", config.HudArrayListColorMode, F0080);
		}
		config.HudInfoBar = P_0.Toggle("hud_inf_on", "Info Bar", config.HudInfoBar);
		config.HudKeystrokes = P_0.Toggle("hud_key_on", "Keystrokes", config.HudKeystrokes);
		config.HudVitalsBar = P_0.Toggle("hud_vit_on", "Vitals Bar", config.HudVitalsBar);
		config.HudSpotify = P_0.Toggle("hud_spot_on", "Spotify Now Playing", config.HudSpotify);
		if (config.HudSpotify)
		{
			config.HudSpotifyCorner = P_0.Dropdown("hud_spot_cor", "Spotify Corner", config.HudSpotifyCorner, F0094);
		}
		P_0.EndSection();
		P_0.BeginSection("Notifications & Privacy");
		config.MenuNotifications = P_0.Toggle("notif_on", "Notifications", config.MenuNotifications);
		if (config.MenuNotifications)
		{
			config.NotificationCorner = P_0.Dropdown("notif_cor", "Corner", config.NotificationCorner, F0094);
			config.NotificationDuration = P_0.Slider("notif_dur", "Duration", config.NotificationDuration, 1.2f, 6f, "0.0", "s");
			P_0.Button("Test Notification", () =>
			{
				notificationFeed.Push("thojyy.cc", "Notifications enabled", 1, "HUD", config.NotificationDuration);
			});
		}
		config.CleanScreenMode = P_0.Keybind("CleanScreen", "Clean Screen", config.CleanScreenMode, ref config.CleanScreenKey);
		P_0.EndSection();
		P_0.NextColumn();
		P_0.BeginSection("Combat Overlays");
		config.Crosshair = P_0.Toggle("h_xh", "Crosshair", config.Crosshair);
		if (config.Crosshair)
		{
			config.CrosshairStyle = P_0.Dropdown("h_xhs", "Style", config.CrosshairStyle, F0093);
			config.CrosshairSize = P_0.Slider("h_xhz", "Size", config.CrosshairSize, 2f, 16f, "0", "px");
			config.CrosshairDynamicSpread = P_0.Toggle("h_xhdyn", "Dynamic Spread", config.CrosshairDynamicSpread);
			config.CrosshairHitConfirm = P_0.Toggle("h_xhhit", "Hit Confirmation", config.CrosshairHitConfirm);
		}
		config.BallisticScopeHud = P_0.Toggle("h_zero", "Scope Zeroing & Drop", config.BallisticScopeHud);
		if (config.BallisticScopeHud)
		{
			config.BallisticShowHoldoverTick = P_0.Toggle("h_zerot", "Holdover Tick", config.BallisticShowHoldoverTick);
		}
		config.TargetHud = P_0.Toggle("th_on", "Target HUD", config.TargetHud);
		if (config.TargetHud)
		{
			config.TargetHudPosition = P_0.Dropdown("th_pos", "Position", config.TargetHudPosition, F0096);
			config.TargetHudRange = P_0.Slider("th_rng", "Range", config.TargetHudRange, 30f, 350f, "0", "m");
		}
		config.KillfeedHud = P_0.Toggle("kf_on", "Killfeed", config.KillfeedHud);
		config.DetailedHitlog = P_0.Toggle("kf_log", "Combat Log", config.DetailedHitlog);
		if (config.DetailedHitlog)
		{
			config.HitlogMaxEntries = Mathf.RoundToInt(P_0.Slider("kf_logn", "Max Lines", config.HitlogMaxEntries, 3f, 16f));
		}
		P_0.EndSection();
		P_0.BeginSection("Radar & Alerts");
		config.Radar = P_0.Keybind("Radar", "Minimap", config.Radar, ref config.RadarKey);
		if (config.Radar)
		{
			config.RadarRange = P_0.Slider("r_rng", "Range", config.RadarRange, 40f, 400f, "0", "m");
			config.RadarSize = P_0.Slider("r_sz", "Size", config.RadarSize, 110f, 240f, "0", "px");
			config.SoundEspOnRadar = P_0.Toggle("r_snd", "Sound Pings on Radar", config.SoundEspOnRadar);
		}
		config.OutOfFovArrows = P_0.Toggle("esp_oof", "Threat Arrows", config.OutOfFovArrows);
		if (config.OutOfFovArrows)
		{
			config.OutOfFovSpecialOnly = P_0.Toggle("esp_oofs", "Special Only", config.OutOfFovSpecialOnly);
			config.OutOfFovRange = P_0.Slider("esp_oofr", "Range", config.OutOfFovRange, 20f, 160f, "0", "m");
			config.OutOfFovRadius = P_0.Slider("esp_oofd", "Radius", config.OutOfFovRadius, 75f, 240f, "0", "px");
		}
		config.SoundEspDirectionArrows = P_0.Toggle("esp_sndarr", "Sound Direction Arrows", config.SoundEspDirectionArrows);
		config.ZombieAlert = P_0.Toggle("h_alrt", "Proximity Alert", config.ZombieAlert);
		if (config.ZombieAlert)
		{
			config.ZombieAlertDistance = P_0.Slider("h_alrtd", "Distance", config.ZombieAlertDistance, 8f, 60f, "0", "m");
		}
		P_0.EndSection();
	}

	private void DrawRagdollEffectButtons(UiLayout P_0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		int num = WeaponTools.RagdollEffects.Length;
		for (int i = 0; i < num; i += 5)
		{
			P_0.Space(2f);
			Rect val = P_0.Row(26f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			float num2 = (val.width - 16f) / 5f;
			int num3 = Mathf.Min(i + 5, num);
			for (int j = i; j < num3; j++)
			{
				int num4 = j - i;
				if (UiTheme.Button(new Rect(val.x + (float)num4 * (num2 + 4f), val.y, num2, val.height), WeaponTools.RagdollEffects[j].label, (config.RagdollEffectIndex == j) ? 1 : 0))
				{
					config.RagdollEffectIndex = j;
				}
			}
		}
	}

	private static void DrawSegmentedButtons(UiLayout P_0, string[] P_1, ref int P_2, int P_3 = 3)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (P_1 == null || P_1.Length == 0)
		{
			return;
		}
		int num = P_1.Length;
		for (int i = 0; i < num; i += P_3)
		{
			P_0.Space(2f);
			Rect val = P_0.Row(26f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			int num2 = Mathf.Min(P_3, num - i);
			float num3 = (val.width - 4f * (float)(num2 - 1)) / (float)num2;
			for (int j = 0; j < num2; j++)
			{
				int num4 = i + j;
				if (UiTheme.Button(new Rect(val.x + (float)j * (num3 + 4f), val.y, num3, val.height), P_1[num4], (P_2 == num4) ? 1 : 0))
				{
					P_2 = num4;
				}
			}
		}
	}

	private static void DrawTextFieldRow(UiLayout P_0, string P_1, ref string P_2, int P_3)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, 104f, val.height), P_1, UiTheme.F0379, UiTheme.F0338);
			P_2 = GUI.TextField(UiTheme.PixelRect(val.x + 104f, val.y + 2f, val.width - 104f, 24f), P_2 ?? "", P_3, UiTheme.F0374);
		}
		P_0.Space(2f);
	}

	private void DrawToolsTab(UiLayout P_0)
	{
		if (WorldState.IsExternalMultiplayer)
		{
			toolsMapMode = 0;
			DrawMapPage(P_0);
			return;
		}
		P_0.BeginSection("Mode");
		toolsMapMode = P_0.Dropdown("map_tp_seg", "View", toolsMapMode, F0118);
		P_0.EndSection();
		if (toolsMapMode == 0)
		{
			DrawMapPage(P_0);
		}
		else
		{
			DrawTeleportPage(P_0);
		}
	}

	private void DrawMapPage(UiLayout P_0)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		bool F0250 = WorldState.IsExternalMultiplayer;
		bool F251 = WorldState.InWorld && Level.info != null && (Object)(object)Player.LocalPlayer != (Object)null;
		Vector3 F252 = (((Object)(object)Player.LocalPlayer != (Object)null) ? ((Component)Player.LocalPlayer).transform.position : Vector3.zero);
		string text;
		if (F251)
		{
			text = (worldMapOverlay.F1308 ? $"{worldMapOverlay.F1307.x:0}, {worldMapOverlay.F1307.y:0}" : $"{F252.x:0}, {F252.z:0}");
		}
		else
		{
			text = null;
		}
		P_0.BeginSection("Map", text);
		float cardInnerWidth = P_0.CardInnerWidth;
		Rect val = P_0.Row(cardInnerWidth);
		if (!P_0.MeasureOnly)
		{
			if (F251)
			{
				worldMapOverlay.M1537(val, teleportTools, espRenderer, playerIntel, F0173);
			}
			else
			{
				UiTheme.DrawStyleRect(val, UiTheme.F0350);
				UiTheme.DrawText(val, "Enter a world to view map", UiTheme.F0381, UiTheme.F0339);
			}
		}
		P_0.EndSection();
		P_0.NextColumn();
		P_0.BeginSection("Layers");
		config.MapUseChart = P_0.Dropdown("map_mode", "Style", config.MapUseChart ? 1 : 0, F0097) == 1;
		P_0.ButtonRow(("Center", () =>
		{
			if (F251)
			{
				worldMapOverlay.M1528();
			}
		}, 1), ("Reset Zoom", () =>
		{
			worldMapOverlay.M1527();
		}, 0));
		config.MapShowZombies = P_0.Toggle("m_zom", "Zombies", config.MapShowZombies);
		config.MapShowVehicles = P_0.Toggle("m_veh", "Vehicles", config.MapShowVehicles);
		config.MapShowAirdrops = P_0.Toggle("m_air", "Airdrops", config.MapShowAirdrops);
		config.MapShowLocations = P_0.Toggle("m_loc", "Locations", config.MapShowLocations);
		config.MapShowWaypoints = P_0.Toggle("m_wpt", "Waypoints", config.MapShowWaypoints);
		P_0.EndSection();
		IReadOnlyList<(string name, Vector3 pos)> readOnlyList2;
		if (!F251)
		{
			IReadOnlyList<(string, Vector3)> readOnlyList = Array.Empty<(string, Vector3)>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = teleportTools.M2221();
		}
		IReadOnlyList<(string name, Vector3 pos)> F253 = readOnlyList2;
		P_0.BeginSection("Locations", (F253.Count > 0) ? F253.Count.ToString() : null);
		P_0.CustomRow("map_locs_quick", 224f, F253.Count, 26f, (int index, Rect val2) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			(string name, Vector3 pos) tuple = F253[index];
			string item = tuple.name;
			Vector3 item2 = tuple.pos;
			int num = Mathf.RoundToInt(Vector3.Distance(F252, item2));
			if (P_0.ListItem(val2, item, num + "m", UiTheme.F0345))
			{
				if (F0250)
				{
					worldMapOverlay.M1529(item2);
				}
				else
				{
					teleportTools.M2222(item, item2);
				}
			}
		});
		P_0.EndSection();
	}

	private void DrawPlayersPage(UiLayout P_0)
	{
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AdminWatcher.T0146> readOnlyList2;
		if (playerIntel == null)
		{
			IReadOnlyList<AdminWatcher.T0146> readOnlyList = Array.Empty<AdminWatcher.T0146>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = playerIntel.Clients;
		}
		IReadOnlyList<AdminWatcher.T0146> readOnlyList3 = readOnlyList2;
		P_0.BeginSection("Lobby Players", $"{readOnlyList3.Count} online");
		F0170 = P_0.InputField("pl_q", F0170, "Search player name or SteamID");
		config.IgnoreGroupMembers = P_0.Toggle("pl_grp_ign", "Auto-Ignore Group & Friends in Aim", config.IgnoreGroupMembers);
		config.VanishDetector = P_0.Toggle("pl_vanish", "Admin / Vanish Anomaly Detector", config.VanishDetector);
		if (config.VanishDetector)
		{
			config.VanishHudAlert = P_0.Toggle("pl_vhud", "Show Admin / Vanish HUD Alert", config.VanishHudAlert);
		}
		string value = (F0170 ?? "").Trim();
		List<AdminWatcher.T0146> F0251 = new List<AdminWatcher.T0146>(readOnlyList3.Count);
		for (int i = 0; i < readOnlyList3.Count; i++)
		{
			AdminWatcher.T0146 item = readOnlyList3[i];
			if (!string.IsNullOrEmpty(value))
			{
				bool num = !string.IsNullOrEmpty(item.CharacterName) && item.CharacterName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag = !string.IsNullOrEmpty(item.Name) && item.Name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag2 = item.SteamId.ToString().IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				if (!num && !flag && !flag2)
				{
					continue;
				}
			}
			F0251.Add(item);
		}
		AdminWatcher.T0146 F254 = default;
		bool flag3 = false;
		P_0.CustomRow("pl_list", 290f, F0251.Count, 28f, (int index, Rect val2) =>
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			AdminWatcher.T0146 t = F0251[index];
			bool flag4 = F0171 != 0L && t.SteamId == F0171;
			Color value2 = (Color)(t.IsVanished ? UiTheme.F0346 : (t.IsAdmin ? UiTheme.F0345 : ((t.Relation == 1) ? UiTheme.F0343 : (t.SameGroup ? new Color(0.24f, 0.78f, 0.98f) : ((t.Relation == 2) ? UiTheme.F0344 : UiTheme.F0340)))));
			string text3 = "";
			if (t.IsVanished)
			{
				text3 += "[VAN] ";
			}
			else if (t.IsAdmin)
			{
				text3 += "[ADM] ";
			}
			if (t.Relation == 1)
			{
				text3 += "[FR] ";
			}
			else if (t.SameGroup)
			{
				text3 += "[GRP] ";
			}
			else if (t.Relation == 2)
			{
				text3 += "[KOS] ";
			}
			if (t.IsSelf)
			{
				text3 += "[YOU] ";
			}
			string text4 = (t.IsSelf ? "Self" : (t.IsDead ? "Dead" : (t.IsVanished ? "Vanish?" : (t.IsCulled ? "Culled" : ((t.DistanceM >= 0f) ? $"{t.DistanceM:0}m" : "-")))));
			if (P_0.ListItem(val2, text3 + t.CharacterName, text4, value2, flag4))
			{
				F0171 = t.SteamId;
			}
		});
		for (int num2 = 0; num2 < F0251.Count; num2++)
		{
			if (F0251[num2].SteamId == F0171)
			{
				F254 = F0251[num2];
				flag3 = true;
				break;
			}
		}
		if (!flag3 && F0171 != 0L)
		{
			for (int num3 = 0; num3 < readOnlyList3.Count; num3++)
			{
				if (readOnlyList3[num3].SteamId == F0171)
				{
					F254 = readOnlyList3[num3];
					flag3 = true;
					break;
				}
			}
		}
		P_0.EndSection();
		if (playerIntel != null && playerIntel.Alerts.Count > 0)
		{
			P_0.BeginSection("Admin & Vanish Watch", $"{playerIntel.Alerts.Count} flagged");
			IReadOnlyList<AdminWatcher.T0146> F255 = playerIntel.Alerts;
			P_0.CustomRow("pl_alerts", 110f, F255.Count, 26f, (int index, Rect val2) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				AdminWatcher.T0146 t = F255[index];
				string text3 = (t.IsVanished ? "Vanish/OOB" : (((int)t.AdminFlags != 0) ? ((object)t.AdminFlags/*cast due to constrained. prefix*/).ToString() : "Admin"));
				if (P_0.ListItem(val2, t.CharacterName, text3, t.IsVanished ? UiTheme.F0346 : UiTheme.F0345, t.SteamId == F0171))
				{
					F0171 = t.SteamId;
				}
			});
			P_0.EndSection();
		}
		P_0.NextColumn();
		P_0.BeginSection("Player Actions", (playerIntel != null && playerIntel.IsSpectating) ? "SPECTATING" : null);
		if (!flag3)
		{
			P_0.Paragraph("Select a player on the left to manage Friend / KOS, Spectate camera, Map Follow or Steam profile.");
		}
		else
		{
			string text;
			if (F254.Relation == 1)
			{
				text = "Friend (Whitelist)";
			}
			else if (F254.Relation == 2)
			{
				text = "KOS (Priority)";
			}
			else
			{
				text = (F254.SameGroup ? "Group Ally" : "Neutral");
			}
			string text2;
			if (F254.IsDead)
			{
				text2 = "Dead";
			}
			else if (F254.IsVanished)
			{
				text2 = "Vanish / OOB";
			}
			else if (F254.IsCulled)
			{
				text2 = "Culled (>vis)";
			}
			else
			{
				text2 = ((F254.DistanceM >= 0f) ? $"{F254.DistanceM:0.#}m" : "-");
			}
			P_0.Paragraph("Name: " + F254.CharacterName + " (" + F254.Name + ")");
			P_0.Paragraph($"SteamID: {F254.SteamId}  Â·  Ping: {F254.PingMs} ms  Â·  Rep: {F254.Reputation}");
			P_0.Paragraph("Status: " + text + "  Â·  Dist: " + text2 + "  Â·  Weapon: " + (string.IsNullOrEmpty(F254.WeaponName) ? "None" : F254.WeaponName));
			if (!F254.IsSelf)
			{
				P_0.ButtonRow(("Friend", () =>
				{
					config.SetRelation(F254.SteamId, F254.CharacterName, 1);
					config.Save();
					playerIntel?.M1618();
					Notify("Marked Friend: " + F254.CharacterName, "Players", 1);
				}, (F254.Relation == 1) ? 1 : 0), ("KOS Priority", () =>
				{
					config.SetRelation(F254.SteamId, F254.CharacterName, 2);
					config.Save();
					playerIntel?.M1618();
					Notify("Marked KOS: " + F254.CharacterName, "Players", 2);
				}, (F254.Relation == 2) ? 2 : 0), ("Neutral", () =>
				{
					config.SetRelation(F254.SteamId, F254.CharacterName, 0);
					config.Save();
					playerIntel?.M1618();
					Notify("Cleared relation: " + F254.CharacterName, "Players");
				}, 0));
				bool F257 = playerIntel != null && playerIntel.IsSpectating && playerIntel.SpectateSteamId == F254.SteamId;
				P_0.ButtonRow((F257 ? "Stop Spectate" : "Spectate Cam", () =>
				{
					if (playerIntel != null)
					{
						if (F257)
						{
							playerIntel.M1622();
							Notify("Spectate stopped", "Players", 1);
						}
						else
						{
							playerIntel.M1621(F254.SteamId);
							Notify(playerIntel.LastMessage, "Players", playerIntel.IsSpectating ? 1 : 2);
						}
					}
				}, (!F257) ? 1 : 2), ("Follow on Map", () =>
				{
					//IL_005e: Unknown result type (might be due to invalid IL or missing references)
					if (F254.IsCulled || (Object)(object)F254.PlayerRef == (Object)null)
					{
						Notify("Player position is currently culled", "Map", 2);
					}
					else
					{
						F0173 = F254.SteamId;
						worldMapOverlay.M1529(F254.Position);
						toolsSubTab = 0;
						toolsMapMode = 0;
						Notify("Following " + F254.CharacterName + " on map", "Map", 1);
					}
				}, 0));
			}
			P_0.ButtonRow(("Copy SteamID", () =>
			{
				Notify(AdminWatcher.M1623(F254.SteamId), "Steam", 1);
			}, 0), ("Steam Profile", () =>
			{
				Notify(AdminWatcher.M1624(F254.SteamId), "Steam", 1);
			}, 1));
		}
		if (playerIntel != null && playerIntel.IsSpectating)
		{
			P_0.Button("Stop Spectating (" + playerIntel.SpectateTargetName + ")", () =>
			{
				playerIntel.M1622();
				Notify("Spectate ended");
			}, 2);
		}
		P_0.EndSection();
		int num4 = ((config.PlayerRelations != null) ? config.PlayerRelations.Count : 0);
		P_0.BeginSection("Saved Friends & KOS", num4.ToString());
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			F0172 = GUI.TextField(UiTheme.PixelRect(val.x, val.y + 2f, val.width, 24f), F0172 ?? "", 24, UiTheme.F0374);
		}
		P_0.ButtonRow(("Add Friend ID", () =>
		{
			AddRelationBySteamId(1);
		}, 1), ("Add KOS ID", () =>
		{
			AddRelationBySteamId(2);
		}, 2), ("Clear All", () =>
		{
			config.ClearRelations();
			config.Save();
			playerIntel?.M1618();
			Notify("Cleared saved Friends/KOS");
		}, 0));
		if (num4 > 0)
		{
			P_0.CustomRow("pl_saved_rels", 120f, num4, 26f, (int index, Rect val2) =>
			{
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				CheatConfig.T0050 t = config.PlayerRelations[index];
				Color value2 = ((t.Kind == 1) ? UiTheme.F0343 : UiTheme.F0344);
				string text3 = ((t.Kind == 1) ? "FRIEND (Click=Del)" : "KOS (Click=Del)");
				if (P_0.ListItem(val2, $"{t.Name} ({t.SteamId})", text3, value2))
				{
					config.SetRelation(t.SteamId, t.Name, 0);
					config.Save();
					playerIntel?.M1618();
					Notify("Removed " + t.Name, "Players");
				}
			});
		}
		P_0.EndSection();
	}

	private void AddRelationBySteamId(int P_0)
	{
		if (!ulong.TryParse((F0172 ?? "").Trim(), out var result) || result < 76561197960265728L)
		{
			Notify("Enter a valid 64-bit SteamID", "Players", 2);
			return;
		}
		config.SetRelation(result, result.ToString(), P_0);
		config.Save();
		F0172 = "";
		playerIntel?.M1618();
		Notify((P_0 == 1) ? $"Added Friend: {result}" : $"Added KOS: {result}", "Players", 1);
	}

	private void DrawTeleportPage(UiLayout P_0)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = WorldState.InWorld && Level.info != null && (Object)(object)Player.LocalPlayer != (Object)null;
		Vector3 F0260 = (((Object)(object)Player.LocalPlayer != (Object)null) ? ((Component)Player.LocalPlayer).transform.position : Vector3.zero);
		P_0.BeginSection("Teleport", flag ? $"{F0260.x:0}, {F0260.y:0}, {F0260.z:0}" : null);
		if (WorldState.IsExternalMultiplayer)
		{
			P_0.Paragraph("Teleportation is disabled in Multiplayer (Singleplayer only).");
		}
		P_0.KeybindRow("TpCrosshair", "To Crosshair", "Blink", ref config.TeleportCrosshairKey, () =>
		{
			teleportTools.TeleportToCrosshair();
		});
		P_0.KeybindRow("TpMarker", "To Marker", "Teleport", ref config.TeleportMarkerKey, () =>
		{
			teleportTools.TeleportToMapMarker();
		});
		P_0.ButtonRow(("Bed", () =>
		{
			teleportTools.TeleportToClaimedBed();
		}, 0), ("Vehicle", () =>
		{
			teleportTools.M2229();
		}, 0), ("Airdrop", () =>
		{
			teleportTools.M2230();
		}, 0));
		P_0.ButtonRow(("Mega", () =>
		{
			teleportTools.M2231();
		}, 0), ("Fwd +10m", () =>
		{
			teleportTools.M2225(10f);
		}, 0), ("Up +25m", () =>
		{
			teleportTools.M2226(25f);
		}, 0), ("Ground", () =>
		{
			teleportTools.TeleportToGround();
		}, 0));
		P_0.EndSection();
		P_0.BeginSection("Coordinates");
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			float num = 46f;
			float num2 = 52f;
			Rect val2 = UiTheme.PixelRect(val.xMax - num, val.y + 2f, num, 24f);
			Rect val3 = UiTheme.PixelRect(val2.x - num2 - 5f, val.y + 2f, num2, 24f);
			float num3 = (val3.x - val.x - 6f - 10f) / 3f;
			DrawLabelledTextField(new Rect(val.x, val.y + 2f, num3, 24f), "X", ref F0215, 8);
			DrawLabelledTextField(new Rect(val.x + num3 + 5f, val.y + 2f, num3, 24f), "Y", ref F0216, 8);
			DrawLabelledTextField(new Rect(val.x + (num3 + 5f) * 2f, val.y + 2f, num3, 24f), "Z", ref F0217, 8);
			if (UiTheme.Button(val3, "Here"))
			{
				F0215 = F0260.x.ToString("0");
				F0216 = F0260.y.ToString("0");
				F0217 = F0260.z.ToString("0");
			}
			if (UiTheme.Button(val2, "Go", 1))
			{
				teleportTools.SaveWaypoint(F0215, F0216, F0217);
			}
		}
		P_0.EndSection();
		P_0.BeginSection("Waypoints");
		P_0.CustomRow("tp_slots", 224f, 10, 29f, (int num5, Rect val5) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			Rect val4 = UiTheme.PixelRect(val5.x + 2f, val5.y + 2f, 124f, 24f);
			config.SavedPositionNames[num5] = GUI.TextField(val4, config.SavedPositionNames[num5] ?? "", 22, UiTheme.F0374);
			Rect val6 = UiTheme.PixelRect(val5.xMax - 42f, val5.y + 2f, 40f, 24f);
			Rect val7 = UiTheme.PixelRect(val6.x - 52f, val5.y + 2f, 48f, 24f);
			string text2 = (config.SavedPositionUsed[num5] ? $"{config.SavedPositions[num5].x:0}, {config.SavedPositions[num5].z:0}" : "Empty");
			UiTheme.DrawText(UiTheme.PixelRect(val4.xMax + 7f, val5.y, val7.x - val4.xMax - 12f, val5.height), text2, UiTheme.F0385, UiTheme.F0339);
			if (UiTheme.Button(val7, "Save"))
			{
				teleportTools.TeleportToWaypoint(num5);
			}
			if (UiTheme.Button(val6, "Go", config.SavedPositionUsed[num5] ? 1 : 0))
			{
				teleportTools.M2235(num5);
			}
		});
		P_0.EndSection();
		P_0.NextColumn();
		IReadOnlyList<(string name, Vector3 pos)> readOnlyList2;
		if (!flag)
		{
			IReadOnlyList<(string, Vector3)> readOnlyList = Array.Empty<(string, Vector3)>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = teleportTools.M2221();
		}
		IReadOnlyList<(string, Vector3)> readOnlyList3 = readOnlyList2;
		F0178.Clear();
		string text = (teleportTools.F1908 ?? "").Trim().ToLowerInvariant();
		for (int num4 = 0; num4 < readOnlyList3.Count; num4++)
		{
			if (text.Length == 0 || readOnlyList3[num4].Item1.ToLowerInvariant().Contains(text))
			{
				F0178.Add(readOnlyList3[num4]);
			}
		}
		P_0.BeginSection("Locations", (F0178.Count > 0) ? F0178.Count.ToString() : null);
		teleportTools.F1908 = P_0.InputField("tp_loc_q", teleportTools.F1908, "Search locations");
		P_0.CustomRow("tp_loc_list", 424f, F0178.Count, 26f, (int index, Rect val4) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			(string name, Vector3 pos) tuple = F0178[index];
			string item = tuple.name;
			Vector3 item2 = tuple.pos;
			int num5 = Mathf.RoundToInt(Vector3.Distance(F0260, item2));
			if (P_0.ListItem(val4, item, num5 + "m", UiTheme.F0345))
			{
				teleportTools.M2222(item, item2);
			}
		});
		P_0.EndSection();
	}

	private static void DrawLabelledTextField(Rect P_0, string P_1, ref string P_2, int P_3)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UiTheme.DrawText(UiTheme.PixelRect(P_0.x, P_0.y, 16f, P_0.height), P_1, UiTheme.F0385, UiTheme.F0339);
		P_2 = GUI.TextField(UiTheme.PixelRect(P_0.x + 17f, P_0.y, P_0.width - 17f, P_0.height), P_2 ?? "", P_3, UiTheme.F0374);
	}

	private void DrawZombiesPage(UiLayout P_0)
	{
		P_0.BeginSection("Zombie Control");
		if (WorldState.IsExternalMultiplayer)
		{
			P_0.Paragraph("Entity spawning & manipulation are Singleplayer-only.");
		}
		config.FreezeZombies = P_0.Keybind("FreezeZombies", "Freeze Zombies", config.FreezeZombies, ref config.FreezeZombiesKey);
		if (config.FreezeZombies)
		{
			config.FreezeZombieRadius = P_0.Slider("e_frzr", "Freeze Radius", config.FreezeZombieRadius, 10f, 200f, "0", "m");
		}
		config.AutoKillZombies = P_0.Toggle("e_akill", "Auto Eliminate", config.AutoKillZombies);
		config.KillRadius = P_0.Slider("e_krad", "Radius", config.KillRadius, 5f, 250f, "0", "m");
		P_0.KeybindRow("KillNearbyZombies", "Eliminate Nearby", "Eliminate", ref config.KillNearbyZombiesKey, () =>
		{
			skyboxController.M2720(config.KillRadius);
		});
		P_0.ButtonRow(("Lure", () =>
		{
			zombieTools.LureZombies(config.KillRadius);
		}, 0), ("Drop Loot", () =>
		{
			zombieTools.ForceLoot(config.KillRadius);
		}, 0), ("Respawn", () =>
		{
			skyboxController.M2721();
		}, 0));
		P_0.EndSection();
		string item = ZombieTools.ZombieSpecialities[Mathf.Clamp(zombieTools.selectedIndex, 0, ZombieTools.ZombieSpecialities.Length - 1)].name;
		P_0.BeginSection("Zombie Spawner", item);
		P_0.ButtonRow(("Spawn at Aim", () =>
		{
			zombieTools.SummonZombie();
		}, 1), ("Mutate Nearby", () =>
		{
			zombieTools.MutateNearby(config.KillRadius);
		}, 0));
		P_0.Space(2f);
		P_0.CustomRow("ent_spec", 216f, ZombieTools.ZombieSpecialities.Length, 26f, (int num, Rect val) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			bool flag = zombieTools.selectedIndex == num;
			UiLayout uiLayout = P_0;
			string item2 = ZombieTools.ZombieSpecialities[num].name;
			string obj = (flag ? "Selected" : null);
			bool flag2 = flag;
			if (uiLayout.ListItem(val, item2, obj, null, flag2))
			{
				zombieTools.selectedIndex = num;
			}
		});
		P_0.EndSection();
		P_0.NextColumn();
		if (!P_0.MeasureOnly)
		{
			zombieTools.FilterAnimals();
		}
		P_0.BeginSection("Wildlife", zombieTools.AnimalResults.Count.ToString());
		P_0.ButtonRow(("Kill Nearby", () =>
		{
			skyboxController.M2722(config.KillRadius);
		}, 0), ("Clear All", () =>
		{
			skyboxController.M2723();
		}, 2));
		zombieTools.animalQuery = P_0.InputField("ent_ani_q", zombieTools.animalQuery, "Search animals");
		P_0.CustomRow("ent_ani_list", 396f, zombieTools.AnimalResults.Count, 26f, (int index, Rect val2) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			AnimalAsset val = zombieTools.AnimalResults[index];
			if (P_0.ListItem(val2, val.animalName, "#" + ((Asset)val).id, new Color(0.35f, 0.85f, 1f)))
			{
				zombieTools.SpawnAnimal(val);
			}
		});
		P_0.EndSection();
	}

	private void DrawVehiclesPage(UiLayout P_0)
	{
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		P_0.BeginSection("CarFly", vehicleTools.CarFlyActive ? "Active" : null);
		config.VehicleFly = P_0.Keybind("VehicleFly", "Enable CarFly", config.VehicleFly, ref config.VehicleFlyKey);
		if (vehicleTools.CarFlyNotDriver)
		{
			P_0.Paragraph("Sit in Driver seat (F1) to steer.");
		}
		else if (vehicleTools.CarFlyActive)
		{
			P_0.Paragraph(string.Format("{0:0} m/s Â· {1}", vehicleTools.CarFlyCurrentSpeed, vehicleTools.CarFlyExitSafe ? "Exit clear (F)" : "Exit blocked â€” center in room"));
		}
		config.VehicleFlySpeed = P_0.Slider("vf_spd", "Speed", config.VehicleFlySpeed, 5f, 120f, "0", " m/s");
		config.VehicleFlyNoclip = P_0.Toggle("vf_nc", "Pass Through Walls (Noclip)", config.VehicleFlyNoclip);
		if (P_0.Foldout("vf_adv", "Safety & HUD"))
		{
			config.VehicleFlyMpSafeClamp = P_0.Toggle("vf_mpsf", "MP Server Speed Cap", config.VehicleFlyMpSafeClamp);
			config.VehicleFlyGroundGuard = P_0.Toggle("vf_grd", "Terrain Floor Guard", config.VehicleFlyGroundGuard);
			config.VehicleFlyHudBadge = P_0.Toggle("vf_hud", "HUD Status Pill", config.VehicleFlyHudBadge);
		}
		P_0.Paragraph("W/S Move Â· A/D Turn Â· Space/Ctrl Up/Down Â· Shift Boost Â· Alt Slow");
		P_0.EndSection();
		if (!isExternalMultiplayer)
		{
			P_0.BeginSection("Boost & Jump");
			config.VehicleBoost = P_0.Keybind("VehicleBoost", "Turbo Boost", config.VehicleBoost, ref config.VehicleBoostKey);
			if (config.VehicleBoost)
			{
				config.VehicleBoostPower = P_0.Slider("vb_pwr", "Boost Power", config.VehicleBoostPower, 8f, 80f);
			}
			config.VehicleJump = P_0.Keybind("VehicleJump", "Hydraulic Jump", config.VehicleJump, ref config.VehicleJumpKey);
			if (config.VehicleJump)
			{
				config.VehicleJumpPower = P_0.Slider("vj_pwr", "Jump Power", config.VehicleJumpPower, 4f, 22f, "0.0");
			}
			P_0.EndSection();
		}
		P_0.NextColumn();
		if (isExternalMultiplayer)
		{
			P_0.BeginSection("MP CarFly Tips");
			P_0.Paragraph("1) Center car in an open base room until HUD shows green 'Exit clear' before pressing F (otherwise server exit fallback resets to spawn).");
			P_0.Paragraph("2) Vehicles with 0 fuel are limited by vanilla server to ~8.8 m/s horizontally.");
			P_0.Paragraph("Singleplayer-only vehicle godmode, repair, refuel, boost, lock toggle & spawner are disabled in Multiplayer.");
			P_0.EndSection();
			return;
		}
		P_0.BeginSection("Vehicle Controls");
		config.VehicleGodMode = P_0.Keybind("VehicleGod", "Vehicle God Mode", config.VehicleGodMode, ref config.VehicleGodKey);
		config.AutoRepairVehicle = P_0.Toggle("v_arep", "Auto Repair", config.AutoRepairVehicle);
		config.AutoRefuelVehicle = P_0.Toggle("v_afuel", "Auto Refuel", config.AutoRefuelVehicle);
		P_0.KeybindRow("UnlockVehicle", "Vehicle Lock", "Toggle", ref config.UnlockVehicleKey, () =>
		{
			vehicleTools.M2302();
		});
		P_0.ButtonRow(("Repair", () =>
		{
			vehicleTools.M2299();
		}, 0), ("Refuel", () =>
		{
			vehicleTools.M2300();
		}, 0), ("Battery", () =>
		{
			vehicleTools.FlipVehicle();
		}, 0));
		P_0.ButtonRow(("Enter Nearest", () =>
		{
			vehicleTools.M2303();
		}, 0), ("Flip Upright", () =>
		{
			vehicleTools.RemoveUnoccupiedVehicles();
		}, 0), ("Clear Empty", () =>
		{
			vehicleTools.EnterNearestVehicle();
		}, 2));
		P_0.EndSection();
		if (!P_0.MeasureOnly)
		{
			vehicleTools.M2296();
		}
		P_0.BeginSection("Vehicle Spawner", vehicleTools.Results.Count.ToString());
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			UiTheme.DrawText(UiTheme.PixelRect(val.x, val.y, 26f, val.height), "ID", UiTheme.F0385, UiTheme.F0339);
			vehicleTools.F2032 = GUI.TextField(UiTheme.PixelRect(val.x + 28f, val.y + 2f, 96f, 24f), vehicleTools.F2032 ?? "", 7, UiTheme.F0374);
			if (UiTheme.Button(UiTheme.PixelRect(val.x + 130f, val.y + 2f, val.width - 130f, 24f), "Spawn", 1))
			{
				vehicleTools.RepairVehicle();
			}
		}
		vehicleTools.F2033 = P_0.InputField("veh_q", vehicleTools.F2033, "Search vehicles");
		P_0.CustomRow("veh_list", 340f, vehicleTools.Results.Count, 26f, (int index, Rect val3) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			VehicleAsset val2 = vehicleTools.Results[index];
			if (P_0.ListItem(val3, val2.vehicleName, "#" + ((Asset)val2).id, UiTheme.F0345))
			{
				vehicleTools.M2297((Asset)(object)val2);
			}
		});
		P_0.EndSection();
	}

	private void DrawSkinsTab(UiLayout P_0)
	{
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		skinCatalog.M2112();
		int num = ((skinsSubTab != 0) ? ((skinsSubTab == 1) ? (1 + Mathf.Clamp(clothingSlotIndex, 0, 6)) : ((skinsSubTab == 2) ? 8 : 9)) : 0);
		if (skinCatalog.F1705 != num)
		{
			skinCatalog.F1705 = num;
			skinCatalog.M2129();
		}
		if (skinsSubTab == 0)
		{
			P_0.BeginSection("Workshop Skin Changer", $"{skinCatalog.TotalCatalogCount} items");
			bool skinChangerEnabled = config.SkinChangerEnabled;
			config.SkinChangerEnabled = P_0.Toggle("sk_on", "Enable Skin Changer", config.SkinChangerEnabled);
			if (!config.SkinChangerEnabled & skinChangerEnabled)
			{
				skinCatalog.M2137();
				Notify("Restored vanilla skins", "Skins", 2);
			}
			bool skinForceStatTrak = config.SkinForceStatTrak;
			config.SkinForceStatTrak = P_0.Toggle("sk_st", $"Attach StatTrak ({config.StatTrakTotalKills} kills)", config.SkinForceStatTrak);
			if (config.SkinForceStatTrak != skinForceStatTrak && config.SkinChangerEnabled)
			{
				skinCatalog.M2150();
			}
			skinCatalog.F1708 = P_0.Toggle("sk_allm", "Show All Mythical Variants (16k)", skinCatalog.F1708);
			skinCatalog.F1709 = P_0.Toggle("sk_ld", "Loaded Assets Only", skinCatalog.F1709);
			P_0.ButtonRow(("Reapply Active", () =>
			{
				config.SkinChangerEnabled = true;
				skinCatalog.M2150();
				Notify("Refreshed weapon skin");
			}, 0), ("Restore All Vanilla", () =>
			{
				config.SkinChangerEnabled = false;
				skinCatalog.M2136();
				Notify("Cleared all custom skins", "Skins", 2);
			}, 2));
			P_0.EndSection();
			DrawMythicSkinList(P_0);
			int num2 = ((config.SkinWeaponBindings != null) ? config.SkinWeaponBindings.Count : 0);
			P_0.BeginSection("Equipped Weapon Skins", num2.ToString());
			if (num2 == 0)
			{
				P_0.Paragraph("Select any skin on the right to equip it on that weapon.");
			}
			else
			{
				int num3 = Mathf.Min(num2, 8);
				for (int num4 = 0; num4 < num3; num4++)
				{
					CheatConfig.T0051 t = config.SkinWeaponBindings[num4];
					if (t != null)
					{
						SkinCatalog.T0170 t2 = skinCatalog.M2127(t.EconItemDefId);
						string text = ((t2 != null) ? t2.F1790 : ("#" + t.EconItemDefId));
						string text2 = ((!string.IsNullOrEmpty(t.TargetName)) ? t.TargetName : ("ID " + t.TargetItemId));
						Rect val = P_0.Row(25f);
						if (!P_0.MeasureOnly && P_0.ListItem(val, text, "x " + text2, t2?.F1806 ?? UiTheme.F0324))
						{
							skinCatalog.M2135(t.TargetItemId, t.TargetAssetGuid);
							Notify("Removed weapon override");
							break;
						}
					}
				}
			}
			P_0.EndSection();
			P_0.NextColumn();
			DrawSkinList(P_0, "Workshop Weapons & Gear", true);
			return;
		}
		if (skinsSubTab == 1)
		{
			P_0.BeginSection("Clothing Slot Selector", SkinCatalog.F1691[Mathf.Clamp(clothingSlotIndex, 0, 6)]);
			config.SkinChangerEnabled = P_0.Toggle("skc_on", "Enable Cosmetic Overrides", config.SkinChangerEnabled);
			int num5 = clothingSlotIndex;
			DrawSegmentedButtons(P_0, SkinCatalog.F1691, ref num5, 4);
			if (num5 != clothingSlotIndex)
			{
				clothingSlotIndex = num5;
				skinCatalog.F1705 = 1 + clothingSlotIndex;
				skinCatalog.M2129();
			}
			skinCatalog.F1708 = P_0.Toggle("skc_allm", "Show All Mythical Variants", skinCatalog.F1708);
			skinCatalog.F1709 = P_0.Toggle("skc_ld", "Loaded Assets Only", skinCatalog.F1709);
			P_0.ButtonRow(("Clear " + SkinCatalog.F1691[clothingSlotIndex], () =>
			{
				skinCatalog.M2134(clothingSlotIndex);
				Notify("Cleared " + SkinCatalog.F1691[clothingSlotIndex]);
			}, 0), ("Clear Outfit", () =>
			{
				for (int i = 0; i < 7; i++)
				{
					skinCatalog.M2134(i);
				}
				Notify("Cleared cosmetic outfit", "Skins", 2);
			}, 2));
			P_0.EndSection();
			P_0.BeginSection("Active Outfit Loadout");
			for (int num6 = 0; num6 < 7; num6++)
			{
				int num7 = ((config.SkinClothItemDefIds != null && num6 < config.SkinClothItemDefIds.Length) ? config.SkinClothItemDefIds[num6] : 0);
				SkinCatalog.T0170 t3 = ((num7 > 0) ? skinCatalog.M2127(num7) : null);
				string text3 = SkinCatalog.F1691[num6] + ": " + ((t3 != null) ? t3.F1790 : "Vanilla");
				string text4 = ((num7 > 0) ? "Clear" : null);
				Rect val2 = P_0.Row(24f);
				if (!P_0.MeasureOnly && P_0.ListItem(val2, text3, text4, t3?.F1806 ?? UiTheme.F0340, clothingSlotIndex == num6))
				{
					if (num7 > 0 && clothingSlotIndex == num6)
					{
						skinCatalog.M2134(num6);
						continue;
					}
					clothingSlotIndex = num6;
					skinCatalog.F1705 = 1 + num6;
					skinCatalog.M2129();
				}
			}
			P_0.EndSection();
			DrawMythicSkinList(P_0);
			P_0.NextColumn();
			DrawSkinList(P_0, "Workshop " + SkinCatalog.F1691[clothingSlotIndex] + "s", false);
			return;
		}
		if (skinsSubTab == 2)
		{
			InteractableVehicle val3 = (((Object)(object)Player.LocalPlayer != (Object)null && (Object)(object)Player.LocalPlayer.movement != (Object)null) ? Player.LocalPlayer.movement.getVehicle() : null);
			string text5 = ((((val3 != null) ? val3.asset : null) != null) ? val3.asset.vehicleName : "Not in vehicle");
			P_0.BeginSection("Vehicle Skin Changer", text5);
			config.SkinChangerEnabled = P_0.Toggle("skv_on", "Enable Vehicle Skins", config.SkinChangerEnabled);
			SkinCatalog.T0170 t4 = ((config.SkinVehicleItemDefId > 0) ? skinCatalog.M2127(config.SkinVehicleItemDefId) : null);
			P_0.Paragraph((t4 != null) ? ("Active: " + t4.F1790 + " (" + t4.F1795 + ")") : "No vehicle skin selected.");
			P_0.ButtonRow(("Apply Now", () =>
			{
				config.SkinChangerEnabled = true;
				skinCatalog.M2159();
				Notify("Updated vehicle skin");
			}, 0), ("Restore Vehicle", () =>
			{
				config.SkinVehicleItemDefId = 0;
				config.SkinVehicleMythicId = 0;
				skinCatalog.M2159();
				config.Save();
				Notify("Restored vehicle appearance", "Skins", 2);
			}, 2));
			P_0.EndSection();
			DrawMythicSkinList(P_0);
			P_0.NextColumn();
			DrawSkinList(P_0, "Workshop Vehicle Skins", false);
			return;
		}
		if (!P_0.MeasureOnly)
		{
			skinCatalog.M2130();
		}
		P_0.BeginSection("Workshop Bundles & Boxes", skinCatalog.Filtered.Count.ToString());
		skinCatalog.F1710 = P_0.InputField("skb_q", skinCatalog.F1710, "Search bundles & boxes");
		P_0.CustomRow("skb_list", 460f, skinCatalog.Filtered.Count, 30f, (int index, Rect val5) =>
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			SkinCatalog.T0170 t6 = skinCatalog.Filtered[index];
			Texture2D val4 = skinCatalog.M2128(t6.F1789);
			if (P_0.ListItemDetailed(val5, t6.F1790, t6.F1791, val4, t6.F1806, skinCatalog.F1713 == t6.F1789, 24f))
			{
				skinCatalog.M2131(t6.F1789);
			}
		});
		P_0.EndSection();
		P_0.NextColumn();
		SkinCatalog.T0170 t5 = ((skinCatalog.F1713 > 0) ? skinCatalog.M2127(skinCatalog.F1713) : null);
		P_0.BeginSection((t5 != null) ? t5.F1790 : "Bundle Contents", skinCatalog.F1714.Count.ToString());
		if (skinCatalog.F1714.Count == 0)
		{
			P_0.Paragraph("Click any Workshop Bundle on the left to inspect & equip its skins and cosmetics.");
		}
		else
		{
			P_0.Button("Equip All Clothing From Bundle", () =>
			{
				int num8 = 0;
				for (int i = 0; i < skinCatalog.F1714.Count; i++)
				{
					SkinCatalog.T0170 t6 = skinCatalog.F1714[i];
					if (t6.F1802 && t6.F1805)
					{
						skinCatalog.M2133(t6);
						num8++;
					}
				}
				Notify($"Equipped {num8} bundle cosmetics", "Skins", 1);
			}, 1);
			P_0.CustomRow("skb_items", 420f, skinCatalog.F1714.Count, 30f, (int index, Rect val5) =>
			{
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				SkinCatalog.T0170 t6 = skinCatalog.F1714[index];
				Texture2D val4 = skinCatalog.M2128(t6.F1789);
				string text6 = (t6.F1805 ? t6.F1791 : "Unloaded");
				if (P_0.ListItemDetailed(val5, t6.F1790, text6, val4, t6.F1806, skinCatalog.F1712 == t6.F1789, 24f))
				{
					Notify(skinCatalog.M2133(t6), "Skins", 1);
				}
			});
		}
		P_0.EndSection();
	}

	private void DrawMythicSkinList(UiLayout P_0)
	{
		IReadOnlyList<SkinCatalog.T0171> F0269 = skinCatalog.Mythics;
		string text = (((uint)skinCatalog.F1711 < (uint)F0269.Count) ? F0269[skinCatalog.F1711].F1808 : "Default");
		P_0.BeginSection("Mythical Particle Effect", text);
		skinSearchQuery = P_0.InputField("skm_q", skinSearchQuery, "Filter mythics (Burning, Cosmic...)");
		string value = (skinSearchQuery ?? "").Trim().ToLowerInvariant();
		F0203.Clear();
		for (int i = 0; i < F0269.Count; i++)
		{
			if (string.IsNullOrEmpty(value) || F0269[i].F1808.ToLowerInvariant().Contains(value))
			{
				F0203.Add(i);
			}
		}
		P_0.CustomRow("skm_list", 136f, F0203.Count, 24f, (int index, Rect val) =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = F0203[index];
			SkinCatalog.T0171 t = F0269[num];
			if (P_0.ListItem(val, t.F1808, (t.F1807 == 0) ? "Off" : null, (t.F1807 == 0) ? UiTheme.F0339 : UiTheme.F0324, skinCatalog.F1711 == num))
			{
				skinCatalog.F1711 = num;
			}
		});
		P_0.EndSection();
	}

	private void DrawSkinList(UiLayout P_0, string P_1, bool P_2)
	{
		if (!P_0.MeasureOnly)
		{
			skinCatalog.M2130();
		}
		P_0.BeginSection(P_1, skinCatalog.Filtered.Count.ToString());
		if (P_2)
		{
			skinCatalog.F1706 = P_0.Dropdown("sk_wsub", "Weapon Type", skinCatalog.F1706, SkinCatalog.F1692);
		}
		skinCatalog.F1710 = P_0.InputField("sk_q", skinCatalog.F1710, "Search Workshop name, weapon, ID");
		int f = skinCatalog.F1707;
		DrawSegmentedButtons(P_0, SkinCatalog.F1693, ref f, 5);
		if (f != skinCatalog.F1707)
		{
			skinCatalog.F1707 = f;
			skinCatalog.M2129();
		}
		P_0.CustomRow("sk_list", P_2 ? 378f : 410f, skinCatalog.Filtered.Count, 30f, (int index, Rect val2) =>
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			SkinCatalog.T0170 t = skinCatalog.Filtered[index];
			Texture2D val = skinCatalog.M2128(t.F1789);
			string text = ((!t.F1805) ? ("Unloaded #" + t.F1789) : ((!string.IsNullOrEmpty(t.F1795)) ? t.F1795 : ("#" + t.F1789)));
			if (P_0.ListItemDetailed(val2, t.F1790, text, val, t.F1806, skinCatalog.F1712 == t.F1789, 24f))
			{
				Notify(skinCatalog.M2133(t), "Skins", 1);
			}
		});
		P_0.EndSection();
	}

	private void DrawItemSpawnPage(UiLayout P_0)
	{
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		P_0.BeginSection("Inventory");
		if (WorldState.IsExternalMultiplayer)
		{
			P_0.Paragraph("Item spawning, kits & inventory editing are Singleplayer-only.");
		}
		P_0.Button("Repair All Items", () =>
		{
			itemSpawner.M1544();
		}, 1);
		P_0.ButtonRow(("Refill Consumables", () =>
		{
			itemSpawner.M1545();
		}, 0), ("Clear Inventory", () =>
		{
			itemSpawner.M1546();
		}, 2));
		P_0.EndSection();
		P_0.BeginSection("Kits");
		P_0.ButtonRow((ItemSpawner.F1322[0].name, () =>
		{
			itemSpawner.M1548(0);
		}, 0), (ItemSpawner.F1322[1].name, () =>
		{
			itemSpawner.M1548(1);
		}, 0), (ItemSpawner.F1322[2].name, () =>
		{
			itemSpawner.M1548(2);
		}, 0));
		P_0.ButtonRow((ItemSpawner.F1322[3].name, () =>
		{
			itemSpawner.M1548(3);
		}, 0), (ItemSpawner.F1322[4].name, () =>
		{
			itemSpawner.M1548(4);
		}, 0));
		P_0.EndSection();
		P_0.BeginSection("Spawn by ID");
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			DrawLabelledTextField(new Rect(val.x, val.y + 2f, 88f, 24f), "ID", ref itemSpawner.F1310, 7);
			UiTheme.DrawText(UiTheme.PixelRect(val.x + 94f, val.y, 26f, val.height), "Qty", UiTheme.F0385, UiTheme.F0339);
			itemSpawner.F1311 = GUI.TextField(UiTheme.PixelRect(val.x + 122f, val.y + 2f, 46f, 24f), itemSpawner.F1311 ?? "1", 3, UiTheme.F0374);
			if (UiTheme.Button(UiTheme.PixelRect(val.x + 174f, val.y + 2f, val.width - 174f, 24f), "Add", 1))
			{
				itemSpawner.M1543();
			}
		}
		for (int num = 0; num < 2; num++)
		{
			P_0.Space(2f);
			Rect val2 = P_0.Row(26f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			float num2 = (val2.width - 16f) / 5f;
			for (int num3 = 0; num3 < 5; num3++)
			{
				int num4 = num * 5 + num3;
				if (UiTheme.Button(new Rect(val2.x + (float)num3 * (num2 + 4f), val2.y, num2, val2.height), ItemSpawner.F1309[num4], (itemSpawner.F1321 == num4) ? 1 : 0))
				{
					itemSpawner.F1321 = num4;
				}
			}
		}
		P_0.EndSection();
		P_0.NextColumn();
		if (!P_0.MeasureOnly)
		{
			itemSpawner.M1541();
		}
		P_0.BeginSection("Items", itemSpawner.Results.Count.ToString());
		itemSpawner.F1312 = P_0.InputField("inv_q", itemSpawner.F1312, "Search items or ID");
		int num5 = P_0.Dropdown("inv_rar", "Rarity", itemSpawner.F1320 + 1, F0082);
		itemSpawner.F1320 = num5 - 1;
		P_0.CustomRow("inv_list", 388f, itemSpawner.Results.Count, 26f, (int index, Rect val4) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected I4, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			ItemAsset val3 = itemSpawner.Results[index];
			Color value = PlayerInfoEsp.rarityColors[Mathf.Clamp((int)val3.rarity, 0, PlayerInfoEsp.rarityColors.Length - 1)];
			if (P_0.ListItem(val4, val3.itemName, "#" + ((Asset)val3).id, value))
			{
				itemSpawner.M1542(((Asset)val3).id, itemSpawner.Amount);
			}
		});
		P_0.EndSection();
	}

	private void DrawSettingsTab(UiLayout P_0)
	{
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		if (F0181 && !P_0.MeasureOnly)
		{
			RefreshProfileList();
		}
		P_0.BeginSection("Interface");
		int num = P_0.Dropdown("cfg_mstyle", "Menu Style", config.MenuStyle, F0079);
		if (num != config.MenuStyle)
		{
			config.MenuStyle = num;
			config.Save();
		}
		config.ExpandedWindow = P_0.Toggle("cfg_exp", "Large Window", config.ExpandedWindow);
		config.MenuScale = P_0.Slider("cfg_mscale", "Scale", config.MenuScale, 0.85f, 1.35f, "0.00", "x");
		config.HudPerfMonitor = P_0.Toggle("cfg_perfmon", "Live Frame & Module ms HUD", config.HudPerfMonitor);
		config.AlwaysStartFeaturesOff = P_0.Toggle("cfg_offboot", "Start Clean", config.AlwaysStartFeaturesOff);
		config.CleanScreenMode = P_0.Keybind("CleanScreen", "Clean Screen", config.CleanScreenMode, ref config.CleanScreenKey);
		P_0.KeybindCompact("PanicKey", "Panic Hide Key", ref config.PanicKey);
		P_0.Button("Disable All Features", () =>
		{
			config.DisableAllFeatures();
			ApplyAllModules();
			config.Save();
			Notify("Disabled all features", "System", 2);
		}, 2);
		P_0.EndSection();
		string text;
		if (config.StreamSafeMode)
		{
			text = ((config.StreamProofMode == 0 && streamProofOverlay != null && streamProofOverlay.IsHealthy) ? "WDA PROTECTED" : "ACTIVE");
		}
		else
		{
			text = "Ready";
		}
		P_0.BeginSection("Stream & Capture Safety", text);
		config.StreamSafeMode = P_0.Keybind("StreamSafe", "Stream-Proof Mode", config.StreamSafeMode, ref config.StreamSafeKey);
		config.StreamProofMode = P_0.Dropdown("strm_mode", "Protection", config.StreamProofMode, StreamProofOverlay.F1809);
		if (config.StreamProofMode == 0)
		{
			P_0.Paragraph("You still see Menu, ESP & HUD on your monitor; OBS Game/Display Capture & Discord see clean Unturned.");
			if (config.StreamSafeMode && streamProofOverlay != null)
			{
				P_0.Paragraph("Overlay Status: " + streamProofOverlay.StatusLabel);
			}
			config.StreamHide3dFx = P_0.Toggle("strm_3d", "Also Hide 3D Chams & World on OBS", config.StreamHide3dFx);
		}
		else
		{
			P_0.Paragraph("Local Hide suppresses selected layers on your own screen while active.");
			config.StreamHideEsp = P_0.Toggle("strm_esp", "Hide ESP & Arrows", config.StreamHideEsp);
			config.StreamHideHud = P_0.Toggle("strm_hud", "Hide HUD / Crosshair / Toast", config.StreamHideHud);
			config.StreamHide3dFx = P_0.Toggle("strm_3d", "Hide Chams & 3D FX", config.StreamHide3dFx);
			config.StreamHideMenu = P_0.Toggle("strm_menu", "Hide Menu Window Too", config.StreamHideMenu);
		}
		P_0.KeybindCompact("ObsMirror", "OBS / Rec Sync Key", ref config.ObsMirrorKey);
		config.StreamScreenshotGuard = P_0.Toggle("strm_ss", "Auto-Hide on F12 / PrtSc", config.StreamScreenshotGuard);
		P_0.EndSection();
		P_0.BeginSection("Appearance");
		int num2 = P_0.Dropdown("cfg_thm", "Theme", config.ThemePreset, F0098);
		if (num2 != config.ThemePreset)
		{
			config.ThemePreset = num2;
			UiTheme.ApplyTheme(config);
			config.Save();
		}
		DrawAccentPicker(P_0);
		bool flag = P_0.Toggle("cfg_cacc_on", "Custom Accent", config.UseCustomAccent);
		if (flag != config.UseCustomAccent)
		{
			config.UseCustomAccent = flag;
			UiTheme.ApplyTheme(config);
			config.Save();
		}
		if (config.UseCustomAccent)
		{
			string text2 = P_0.ColorPicker("cfg_chex_acc", "Accent Hex", config.CustomAccentHex);
			if (!string.Equals(text2, config.CustomAccentHex, StringComparison.OrdinalIgnoreCase))
			{
				config.CustomAccentHex = text2;
				UiTheme.ApplyTheme(config);
			}
		}
		float num3 = P_0.Slider("cfg_opa", "Opacity", config.MenuOpacity, 0.68f, 0.98f, "0.00");
		if (Mathf.Abs(num3 - config.MenuOpacity) > 0.001f)
		{
			config.MenuOpacity = num3;
			UiTheme.ApplyTheme(config);
		}
		config.MenuBlur = P_0.Toggle("cfg_mblur", "Frosted Blur", config.MenuBlur);
		if (config.MenuBlur)
		{
			config.MenuBlurStrength = P_0.Slider("cfg_mblurs", "Blur Amount", config.MenuBlurStrength, 0.25f, 1.6f, "0.00", "x");
		}
		config.ShowBrandBackdrop = P_0.Toggle("cfg_bdrop", "Brand Pattern", config.ShowBrandBackdrop);
		if (config.ShowBrandBackdrop)
		{
			config.BrandBackdropOpacity = P_0.Slider("cfg_bdropa", "Pattern Opacity", config.BrandBackdropOpacity, 0.15f, 1.5f, "0.00", "x");
		}
		if (P_0.Foldout("cfg_more_look", "More Options"))
		{
			config.UseGreenSwitches = P_0.Toggle("cfg_grn", "Green Switches", config.UseGreenSwitches);
			config.MenuParticles = P_0.Toggle("cfg_mpart", "Menu Particles", config.MenuParticles);
			string text3 = P_0.ColorPicker("cfg_chex_sw", "Custom Swatch", config.CustomSwatchHex);
			if (!string.Equals(text3, config.CustomSwatchHex, StringComparison.OrdinalIgnoreCase))
			{
				config.CustomSwatchHex = text3;
				UiTheme.ApplyTheme(config);
			}
			config.UiLogoTintMode = P_0.Dropdown("cfg_ltint", "Logo Tint", config.UiLogoTintMode, F0130);
			P_0.CustomRow("cfg_logos", 136f, EmbeddedAssetStore.LogoEntries.Length, 27f, (int num4, Rect val5) =>
			{
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				EmbeddedAssetStore.T0002 t = EmbeddedAssetStore.LogoEntries[num4];
				bool flag2 = num4 == config.UiLogoIndex;
				Texture2D val4 = EmbeddedAssetStore.LoadLogo(num4);
				if (P_0.ListItemDetailed(val5, t.DisplayName, flag2 ? "Selected" : null, val4, null, flag2, 18f))
				{
					config.UiLogoIndex = num4;
					config.Save();
				}
			});
		}
		P_0.EndSection();
		P_0.NextColumn();
		DrawAntiSpyPage(P_0);
		DrawDiagnosticsPage(P_0);
		P_0.BeginSection("Profiles", config.ActiveProfileName);
		Rect val = P_0.Row(28f);
		if (!P_0.MeasureOnly)
		{
			Rect val2 = UiTheme.PixelRect(val.xMax - 84f, val.y + 2f, 84f, 24f);
			Rect val3 = UiTheme.PixelRect(val.x, val.y + 2f, val2.x - val.x - 6f, 24f);
			selectedProfileName = GUI.TextField(val3, selectedProfileName ?? "", 26, UiTheme.F0374);
			if (UiTheme.Button(val2, "Save New", 1) && config.SaveProfile(selectedProfileName, out var text4))
			{
				selectedProfileName = text4;
				F0181 = true;
				Notify("Saved: " + text4);
			}
		}
		P_0.Space(2f);
		P_0.CustomRow("cfg_profiles", 132f, profileNames.Count, 26f, (int num4, Rect val4) =>
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			string text5 = profileNames[num4];
			bool flag2 = num4 == selectedProfileIndex;
			bool flag3 = string.Equals(text5, config.ActiveProfileName, StringComparison.OrdinalIgnoreCase);
			UiLayout uiLayout = P_0;
			string obj = (flag3 ? "Active" : null);
			bool flag4 = flag2;
			if (uiLayout.ListItem(val4, text5, obj, null, flag4))
			{
				selectedProfileIndex = num4;
				selectedProfileName = text5;
			}
		});
		P_0.ButtonRow(("Load", () =>
		{
			if (selectedProfileIndex >= 0 && selectedProfileIndex < profileNames.Count)
			{
				string text5 = profileNames[selectedProfileIndex];
				if (config.LoadProfile(text5))
				{
					ApplyAllModules();
					Notify("Loaded: " + text5);
				}
			}
		}, 1), ("Save", () =>
		{
			if (selectedProfileIndex >= 0 && selectedProfileIndex < profileNames.Count)
			{
				string text5 = profileNames[selectedProfileIndex];
				if (config.SaveProfile(text5, out var text6))
				{
					F0181 = true;
					Notify("Saved: " + text6);
				}
			}
		}, 0), ("Delete", () =>
		{
			if (selectedProfileIndex >= 0 && selectedProfileIndex < profileNames.Count)
			{
				string text5 = profileNames[selectedProfileIndex];
				if (string.Equals(text5, "Default", StringComparison.OrdinalIgnoreCase))
				{
					Notify("Default profile is protected");
				}
				else if (CheatConfig.DeleteProfile(text5))
				{
					F0181 = true;
					Notify("Deleted: " + text5);
				}
			}
		}, 2));
		P_0.ButtonRow(("Copy Code", () =>
		{
			string value = config.ExportProfileCode();
			Notify((!string.IsNullOrEmpty(value)) ? "Copied profile code" : "Export failed");
		}, 0), ("Paste Code", () =>
		{
			if (config.ImportProfileCode(out var text5))
			{
				ApplyAllModules();
			}
			Notify(text5);
		}, 1), ("Backup", () =>
		{
			if (config.RestoreBackup())
			{
				ApplyAllModules();
				Notify("Restored backup");
			}
			else
			{
				Notify("No backup found");
			}
		}, 0));
		config.AutoProfileSwitch = P_0.Toggle("cfg_autoprof", "Auto Switch SP / MP", config.AutoProfileSwitch);
		if (config.AutoProfileSwitch)
		{
			P_0.ButtonRow(("SP: " + config.AutoSpProfile, () =>
			{
				config.AutoSpProfile = CycleProfileName(config.AutoSpProfile);
				config.Save();
			}, 0), ("MP: " + config.AutoMpProfile, () =>
			{
				config.AutoMpProfile = CycleProfileName(config.AutoMpProfile);
				config.Save();
			}, 0));
		}
		P_0.EndSection();
		P_0.BeginSection("Shortcuts");
		P_0.KeybindCompact("MenuKey", "Menu Key", ref config.MenuKey);
		P_0.KeybindCompact("MasterToggle", "Pause Mods", ref config.MasterToggleKey);
		P_0.KeybindCompact("PanicKey", "Panic Hide", ref config.PanicKey);
		P_0.KeybindCompact("CleanScreen", "Clean Screen", ref config.CleanScreenKey);
		P_0.KeybindCompact("StreamSafe", "Stream Safe", ref config.StreamSafeKey);
		P_0.KeybindCompact("ObsMirror", "OBS Sync", ref config.ObsMirrorKey);
		P_0.KeybindCompact("AntiSpy", "Anti-Spy", ref config.AntiSpyKey);
		bool isExternalMultiplayer = WorldState.IsExternalMultiplayer;
		if (P_0.Foldout("kb_combat", "Combat Shortcuts"))
		{
			P_0.KeybindCompact("SilentAim", "Silent Aim", ref config.SilentAimKey);
			P_0.KeybindCompact("SilentAimLock", "Pin Target", ref config.SilentAimLockKey);
			P_0.KeybindCompact("AimAssist", "Smooth Aim Assist", ref config.AimAssistKey);
			P_0.KeybindCompact("Triggerbot", "Triggerbot", ref config.TriggerbotKey);
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("InfiniteAmmo", "Infinite Ammo", ref config.InfiniteAmmoKey);
			}
			P_0.KeybindCompact("NoRecoil", "No Recoil", ref config.NoRecoilKey);
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("RapidFire", "Rapid Fire", ref config.RapidFireKey);
				P_0.KeybindCompact("ExplosiveBullets", "Explosive Rounds", ref config.ExplosiveBulletsKey);
				P_0.KeybindCompact("OneHitKill", "One-Hit PvE", ref config.OneHitKillKey);
			}
			P_0.KeybindCompact("InspectWeapon", "Inspect Weapon", ref config.InspectWeaponKey);
		}
		if (P_0.Foldout("kb_vis", "Visuals & World Shortcuts"))
		{
			P_0.KeybindCompact("EspMaster", "ESP Master", ref config.EspMasterKey);
			P_0.KeybindCompact("ZombieEsp", "Zombie ESP", ref config.ZombieEspKey);
			P_0.KeybindCompact("ItemEsp", "Item ESP", ref config.ItemEspKey);
			P_0.KeybindCompact("VehicleEsp", "Vehicle ESP", ref config.VehicleEspKey);
			P_0.KeybindCompact("BarricadeEsp", "Bed ESP", ref config.BarricadeEspKey);
			P_0.KeybindCompact("ChamsMaster", "Chams Master", ref config.ChamsMasterKey);
			P_0.KeybindCompact("Skybox", "Custom Skybox", ref config.SkyboxKey);
			P_0.KeybindCompact("Fullbright", "Fullbright", ref config.FullbrightKey);
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("BuildAnywhere", "Build Anywhere", ref config.BuildAnywhereKey);
			}
			P_0.KeybindCompact("CrosshairRemover", "Crosshair Eraser", ref config.CrosshairRemoverKey);
		}
		if (P_0.Foldout("kb_ply", "Player & Tools Shortcuts"))
		{
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("GodMode", "God Mode", ref config.GodModeKey);
				P_0.KeybindCompact("Heal", "Full Heal", ref config.HealKey);
				P_0.KeybindCompact("Fly", "Flight", ref config.FlyKey);
				P_0.KeybindCompact("Grapple", "Grappling Hook", ref config.GrappleKey);
				P_0.KeybindCompact("Jesus", "Walk on Water", ref config.JesusKey);
				P_0.KeybindCompact("AirJump", "Air Jump", ref config.AirJumpKey);
				P_0.KeybindCompact("FreezeZombies", "Freeze Zombies", ref config.FreezeZombiesKey);
				P_0.KeybindCompact("KillNearbyZombies", "Eliminate Zomb.", ref config.KillNearbyZombiesKey);
			}
			P_0.KeybindCompact("MotionBlur", "Motion Blur", ref config.MotionBlurKey);
			P_0.KeybindCompact("Nightvision", "Nightvision", ref config.NightvisionKey);
			P_0.KeybindCompact("ThirdPerson", "Third Person", ref config.ThirdPersonKey);
			P_0.KeybindCompact("FreeLook", "FreeLook (Hold)", ref config.FreeLookKey);
			P_0.KeybindCompact("Freecam", "Admin Freecam", ref config.FreecamKey);
			P_0.KeybindCompact("PhotoStudio", "Photo Studio", ref config.PhotoStudioKey);
			P_0.KeybindCompact("PhotoCapture", "Photo Capture", ref config.PhotoCaptureKey);
			P_0.KeybindCompact("ThroughWallLoot", "Wall Loot Grab", ref config.ThroughWallLootKey);
			P_0.KeybindCompact("AutoPickup", "Auto-Pickup Toggle", ref config.AutoPickupKey);
			P_0.KeybindCompact("ThroughWallInteract", "Wall Bed / Storage", ref config.ThroughWallInteractKey);
			P_0.KeybindCompact("Zoom", "Hold Zoom", ref config.ZoomKey);
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("SlowMo", "Slow Motion", ref config.SlowMoKey);
			}
			P_0.KeybindCompact("Radar", "Minimap", ref config.RadarKey);
			P_0.KeybindCompact("VehicleFly", "CarFly Noclip", ref config.VehicleFlyKey);
			if (!isExternalMultiplayer)
			{
				P_0.KeybindCompact("TpCrosshair", "Blink Teleport", ref config.TeleportCrosshairKey);
				P_0.KeybindCompact("TpMarker", "Marker Teleport", ref config.TeleportMarkerKey);
				P_0.KeybindCompact("VehicleGod", "Vehicle God", ref config.VehicleGodKey);
				P_0.KeybindCompact("VehicleBoost", "Turbo Boost", ref config.VehicleBoostKey);
				P_0.KeybindCompact("VehicleJump", "Hydraulic Jump", ref config.VehicleJumpKey);
				P_0.KeybindCompact("UnlockVehicle", "Vehicle Lock", ref config.UnlockVehicleKey);
			}
		}
		P_0.Button("Reset Feature Shortcuts", () =>
		{
			config.ClearAllHotkeys();
			RebuildReservedHotkeys();
			config.Save();
			Notify("Shortcuts cleared");
		}, 2);
		P_0.EndSection();
	}

	private void DrawAntiSpyPage(UiLayout P_0)
	{
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Invalid comparison between Unknown and I4
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (antiSpyModule.IsCapturing)
		{
			text = "CAPTURING";
		}
		else if (config.AntiSpyEnabled)
		{
			text = (antiSpyModule.HookInstalled ? "ARMED" : "INIT");
		}
		else
		{
			text = "OFF";
		}
		P_0.BeginSection("Anti-Spy & Admin Bypass", text);
		P_0.Paragraph("Hooks Player.ReceiveTakeScreenshot RPC (works even if server hides admins).");
		config.AntiSpyEnabled = P_0.Keybind("AntiSpy", "Anti-Spy Shield", config.AntiSpyEnabled, ref config.AntiSpyKey);
		config.AntiSpyMode = P_0.Dropdown("as_mode", "Bypass Mode", config.AntiSpyMode, AntiSpySystem.SpyModes);
		if (config.AntiSpyMode == 2)
		{
			string text2 = P_0.ColorPicker("as_hex", "Solid Fallback", config.AntiSpyCustomHex);
			if (!string.Equals(text2, config.AntiSpyCustomHex, StringComparison.OrdinalIgnoreCase))
			{
				config.AntiSpyCustomHex = text2;
			}
			P_0.Paragraph(antiSpyModule.HasCustomFileOnDisk ? "Custom image active: thojyy_antispy_custom" : "Optional: put thojyy_antispy_custom.png in appdata");
		}
		else if (config.AntiSpyMode == 3)
		{
			P_0.Paragraph("Drop sends no reply; strict server plugins may flag /spy timeouts.");
		}
		config.AntiSpyHideVisualMods = P_0.Toggle("as_3d", "Hide 3D / Chams / Scale / FX", config.AntiSpyHideVisualMods);
		config.AntiSpyBlockBrowserRequests = P_0.Toggle("as_url", "Block URL Browser Prompts", config.AntiSpyBlockBrowserRequests);
		config.AntiSpyNotify = P_0.Toggle("as_not", "Toast Alert on /spy", config.AntiSpyNotify);
		config.AntiSpySoundAlert = P_0.Toggle("as_snd", "Audio Chime Alert", config.AntiSpySoundAlert);
		config.AntiSpyHudBadge = P_0.Toggle("as_hud", "Anti-Spy HUD Status Pill", config.AntiSpyHudBadge);
		P_0.ButtonRow(("Test /spy", () =>
		{
			antiSpyModule.TestScreenshot();
		}, 1), ("Save Cache", () =>
		{
			antiSpyModule.QueueCacheCapture();
		}, 0));
		P_0.Paragraph(string.Format("Spies: {0} | URLs: {1} | Last: {2} ({3:0.0} KB) | Cache: {4}", antiSpyModule.TotalSpiesBlocked, antiSpyModule.TotalBrowsersBlocked, antiSpyModule.LastSpyTimeLabel, antiSpyModule.LastSentKb, antiSpyModule.HasCachedFrame ? $"{antiSpyModule.CachedFrameKb:0.0} KB" : "Empty"));
		if ((Object)(object)antiSpyModule.PreviewTexture != (Object)null)
		{
			Rect val = P_0.Row(112f);
			if (!P_0.MeasureOnly)
			{
				UiTheme.DrawStyleRect(val, UiTheme.F0350);
				float num = val.height - 20f;
				float num2 = Mathf.Min(val.width - 12f, num * 1.3333334f);
				Rect val2 = UiTheme.PixelRect(val.x + (val.width - num2) * 0.5f, val.y + 4f, num2, num);
				if ((int)Event.current.type == 7)
				{
					GUI.DrawTexture(val2, (Texture)(object)antiSpyModule.PreviewTexture, (ScaleMode)2);
				}
				UiTheme.DrawText(UiTheme.PixelRect(val.x + 6f, val.yMax - 17f, val.width - 12f, 16f), "Last Output (" + antiSpyModule.LastModeUsed + ")", UiTheme.F0385, UiTheme.F0339);
			}
		}
		if (P_0.Foldout("as_adm_fold", $"Admin Watcher ({antiSpyModule.OnlineAdmins.Count} visible)"))
		{
			config.AntiSpyAdminWatcher = P_0.Toggle("as_adm", "Watch Online Admins", config.AntiSpyAdminWatcher);
			if (config.AntiSpyAdminWatcher)
			{
				config.AntiSpyAdminProximity = P_0.Slider("as_aprox", "Proximity Warn (0=Off)", config.AntiSpyAdminProximity, 0f, 400f, "0", "m");
				config.AntiSpyAutoPanicOnAdmin = P_0.Toggle("as_apanic", "Auto Panic Near Admin", config.AntiSpyAutoPanicOnAdmin);
				IReadOnlyList<AntiSpySystem.T0067> F0279 = antiSpyModule.OnlineAdmins;
				if (F0279.Count == 0)
				{
					P_0.Paragraph("0 visible admins (hideAdmins servers hide the admin list).");
				}
				else
				{
					P_0.CustomRow("as_adm_list", 84f, F0279.Count, 25f, (int index, Rect val3) =>
					{
						//IL_0033: Unknown result type (might be due to invalid IL or missing references)
						//IL_0047: Unknown result type (might be due to invalid IL or missing references)
						//IL_0067: Unknown result type (might be due to invalid IL or missing references)
						AntiSpySystem.T0067 t = F0279[index];
						string text3 = ((t.DistanceMeters >= 0) ? $"{t.DistanceMeters}m" : "?") + (((int)t.Flags != 0) ? $" [{t.Flags}]" : "");
						P_0.ListItem(val3, t.Name, text3);
					});
				}
			}
		}
		if (P_0.Foldout("as_log_fold", $"Spy & Admin Log ({antiSpyModule.EventLog.Count})"))
		{
			IReadOnlyList<AntiSpySystem.T0068> F281 = antiSpyModule.EventLog;
			if (F281.Count == 0)
			{
				P_0.Paragraph("No /spy or admin events recorded yet.");
			}
			else
			{
				P_0.CustomRow("as_log_list", 88f, F281.Count, 25f, (int index, Rect val3) =>
				{
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					AntiSpySystem.T0068 t = F281[index];
					P_0.ListItem(val3, "[" + t.Timestamp + "] " + t.Summary);
				});
				P_0.Button("Clear Log", () =>
				{
					antiSpyModule.ResetEventLog();
				});
			}
		}
		P_0.EndSection();
	}

	private void DrawDiagnosticsPage(UiLayout P_0)
	{
		string text = ((serverDiagnosticDumper.TotalDumpsTaken > 0) ? $"{serverDiagnosticDumper.LastStorageCount} ST" : "READY");
		P_0.BeginSection("Server & Storage Dumper", text);
		P_0.Paragraph("Dumps server config, workshop IDs, custom storage assets & exact LOS collider hits.");
		P_0.Button("Dump Server + Copy & Save", () =>
		{
			serverDiagnosticDumper.M2001(throughWallInteract);
		}, 1);
		P_0.ButtonRow(("Copy Dump", () =>
		{
			serverDiagnosticDumper.M2002();
		}, 0), ("Copy File Path", () =>
		{
			serverDiagnosticDumper.M2003();
		}, 0));
		P_0.Paragraph("Status: " + serverDiagnosticDumper.LastSummary);
		if (!string.IsNullOrEmpty(serverDiagnosticDumper.LastDumpPath))
		{
			P_0.Paragraph("Saved: " + serverDiagnosticDumper.LastDumpPath);
		}
		if (serverDiagnosticDumper.PreviewLines.Count > 0 && P_0.Foldout("srv_dump_fold", $"Dump Preview ({serverDiagnosticDumper.PreviewLines.Count} lines)"))
		{
			IReadOnlyList<string> F0285 = serverDiagnosticDumper.PreviewLines;
			P_0.CustomRow("srv_dump_list", 140f, F0285.Count, 20f, (int index, Rect val) =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				P_0.ListItem(val, F0285[index]);
			});
		}
		P_0.EndSection();
	}

	private void DrawAccentPicker(UiLayout P_0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 2; i++)
		{
			P_0.Space(2f);
			Rect val = P_0.Row(28f);
			if (P_0.MeasureOnly)
			{
				continue;
			}
			float num = (val.width - 10f) / 3f;
			Event current = Event.current;
			for (int j = 0; j < 3; j++)
			{
				int num2 = i * 3 + j;
				if (num2 >= UiTheme.F0322.Length)
				{
					break;
				}
				Rect val2 = UiTheme.PixelRect(val.x + (float)j * (num + 5f), val.y, num, 28f);
				bool flag = !config.UseCustomAccent && config.AccentIndex == num2;
				bool flag2 = UiTheme.F0397 && val2.Contains(current.mousePosition);
				Color val3 = Color32.op_Implicit(UiTheme.F0322[num2].Color);
				if ((int)current.type == 7)
				{
					GUIStyle val4;
					if (flag)
					{
						val4 = UiTheme.F0368;
					}
					else
					{
						val4 = (flag2 ? UiTheme.F0352 : UiTheme.F0351);
					}
					UiTheme.DrawStyleRect(val2, val4);
					UiTheme.DrawDot(new Rect(val2.x + 8f, val2.y + 9f, 10f, 10f), val3);
					UiTheme.DrawText(UiTheme.PixelRect(val2.x + 23f, val2.y, val2.width - 27f, val2.height), UiTheme.F0322[num2].Name, flag ? UiTheme.F0380 : UiTheme.F0379, (flag | flag2) ? UiTheme.F0337 : UiTheme.F0338);
				}
				if (((int)current.type == 0 && current.button == 0) & flag2)
				{
					config.UseCustomAccent = false;
					config.AccentIndex = num2;
					UiTheme.ApplyTheme(config);
					config.Save();
					current.Use();
				}
			}
		}
	}

	public MenuGui()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
	}

	static MenuGui()
	{
		KeyCode[] array = new KeyCode[5];
		RuntimeHelpers.InitializeArray(array, __ldtoken(PrivateImplementationDetails.F2910));
		F0132 = array;
	}

	[CompilerGenerated]
	private void M0144(string P_0, string P_1, int P_2)
	{
		Notify(P_0, P_1, P_2);
	}

	[CompilerGenerated]
	private void M0145()
	{
		if (!config.PanicActive)
		{
			TogglePanicMode();
		}
	}

	[CompilerGenerated]
	private void M0146(string P_0, string P_1, int P_2)
	{
		Notify(P_0, P_1, P_2);
	}

	[CompilerGenerated]
	private void M0147(string P_0, string P_1, int P_2)
	{
		Notify(P_0, P_1, P_2);
	}

	[CompilerGenerated]
	private void M0148()
	{
		SetMenuOpen(!menuOpen);
	}

	[CompilerGenerated]
	private bool M0149(string P_0)
	{
		return string.Equals(P_0, config.ActiveProfileName, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private void M0150()
	{
		SetMenuOpen(false);
	}

	[CompilerGenerated]
	private void M0151()
	{
		config.MenuStyle = 0;
		activeTab = 7;
		config.Save();
	}

	[CompilerGenerated]
	private void M0152()
	{
		worldObjectRemover.RestoreAll();
		config.ClearRemoverFlags();
		Notify("Restored world objects", "Remover", 1);
	}

	[CompilerGenerated]
	private void M0153()
	{
		worldColorizer.ResetAll(config);
		Notify("Reset world colors", "World", 2);
	}

	[CompilerGenerated]
	private void M0154(int P_0)
	{
		worldColorizer.ApplyPalettePreset(config, P_0);
		Notify("Palette: " + WorldColors.F2421[Mathf.Clamp(P_0, 0, WorldColors.F2421.Length - 1)], "World", 1);
	}

	[CompilerGenerated]
	private void M0155()
	{
		config.DisableAllFeatures();
		ApplyAllModules();
		config.Save();
		Notify("Disabled all features", "System", 2);
	}

	[CompilerGenerated]
	private void M0156()
	{
		antiSpyModule?.TestScreenshot();
	}

	[CompilerGenerated]
	private void M0157()
	{
		antiSpyModule?.QueueCacheCapture();
	}

	[CompilerGenerated]
	private void M0158()
	{
		throughWallInteract.ClaimNearestBed();
	}

	[CompilerGenerated]
	private void M0159()
	{
		throughWallInteract.OpenNearestStorage();
	}

	[CompilerGenerated]
	private void M0160()
	{
		throughWallInteract.CloseStorage();
	}

	[CompilerGenerated]
	private void M0161()
	{
		serverDiagnosticDumper.M2001(throughWallInteract);
	}

	[CompilerGenerated]
	private void M0162()
	{
		SetItemWishlistQuery("Charge, Detonator, Dragonfang, Raw Explosives");
	}

	[CompilerGenerated]
	private void M0163()
	{
		SetItemWishlistQuery("Medkit, Dressing, Filter, Alicepack, Timberwolf");
	}

	[CompilerGenerated]
	private void M0164()
	{
		config.ItemWishlistQuery = "";
	}

	[CompilerGenerated]
	private void M0165()
	{
		lootThroughWall.TryGrabThroughWall();
	}

	[CompilerGenerated]
	private void M0166()
	{
		config.ClearRemoverFlags();
		config.RemGrass = true;
		config.RemTreeLeavesOnly = true;
		config.RemPropsSmall = true;
		config.RemRubble = true;
		config.RemDecals = true;
		config.RemCloudsAndLights = true;
		config.RemCustomDistance = true;
		config.RemObjectDrawDist = 0.65f;
		config.RemTreeDrawDist = 0.6f;
		config.SyncRemoverMaster();
		Notify("FPS Boost applied", "Remover", 1);
	}

	[CompilerGenerated]
	private void M0167()
	{
		config.ClearRemoverFlags();
		config.RemGrass = true;
		config.RemTrees = true;
		config.RemRocks = true;
		config.RemPropsSmall = true;
		config.RemObjectsMedium = true;
		config.RemRubble = true;
		config.RemDecals = true;
		config.RemCloudsAndLights = true;
		config.RemCustomDistance = true;
		config.RemObjectDrawDist = 0.42f;
		config.RemTreeDrawDist = 0.35f;
		config.RemPotatoQuality = true;
		config.SyncRemoverMaster();
		Notify("Ultra FPS applied", "Remover", 1);
	}

	[CompilerGenerated]
	private void M0168()
	{
		config.ClearRemoverFlags();
		config.RemGrass = true;
		config.RemTreeLeavesOnly = true;
		config.RemPropsSmall = true;
		config.SyncRemoverMaster();
		Notify("Clear Sight applied", "Remover", 1);
	}

	[CompilerGenerated]
	private void M0169()
	{
		config.HideGrass = false;
		config.HideWaterSurface = false;
		worldObjectRemover.RestoreAll();
		config.ClearRemoverFlags();
		Notify("Restored world objects", "Remover", 2);
	}

	[CompilerGenerated]
	private void M0170()
	{
		config.FpsForceNoVSync = true;
		config.FpsDisablePlanarReflections = true;
		config.FpsOptimizeRenderPipeline = true;
		config.MotionBlurEnabled = false;
		config.HudPerfMonitor = true;
		PerformanceStats.ApplyGraphicsOptimizations(config);
		config.Save();
		Notify("Applied engine FPS optimization", "Performance", 1);
	}

	[CompilerGenerated]
	private void M0171()
	{
		config.FpsForceNoVSync = false;
		config.FpsDisablePlanarReflections = false;
		config.FpsOptimizeRenderPipeline = false;
		PerformanceStats.RestoreGraphicsSettings();
		config.Save();
		Notify("Restored engine settings", "Performance", 2);
	}

	[CompilerGenerated]
	private void M0172()
	{
		Notify(worldObjectRemover.EraseUnderCrosshair(), "Remover", 1);
	}

	[CompilerGenerated]
	private void M0173()
	{
		Notify(worldObjectRemover.UndoErase(), "Remover");
	}

	[CompilerGenerated]
	private void M0174()
	{
		worldObjectRemover.RestoreAllErased();
		Notify(worldObjectRemover.LastEraseMessage, "Remover", 2);
	}

	[CompilerGenerated]
	private void M0175()
	{
		playerSurvival.M1606();
	}

	[CompilerGenerated]
	private void M0176()
	{
		playerSurvival.M1608();
	}

	[CompilerGenerated]
	private void M0177()
	{
		playerSurvival.M1607(1000);
	}

	[CompilerGenerated]
	private void M0178()
	{
		playerSurvival.M1607(10000);
	}

	[CompilerGenerated]
	private void M0179()
	{
		playerSurvival.M1607(50000);
	}

	[CompilerGenerated]
	private void M0180()
	{
		playerSurvival.M1609(-200);
	}

	[CompilerGenerated]
	private void M0181()
	{
		playerSurvival.M1609(0);
	}

	[CompilerGenerated]
	private void M0182()
	{
		playerSurvival.M1609(200);
	}

	[CompilerGenerated]
	private void M0183()
	{
		playerSurvival.M1610();
	}

	[CompilerGenerated]
	private void M0184()
	{
		playerSurvival.M1602();
	}

	[CompilerGenerated]
	private void M0185()
	{
		cameraTools.TogglePerspective();
	}

	[CompilerGenerated]
	private void M0186()
	{
		cameraTools.TeleportToFreecam();
	}

	[CompilerGenerated]
	private void M0187()
	{
		cameraTools.ResetViewmodelOffsets();
		Notify("Reset viewmodel");
	}

	[CompilerGenerated]
	private void M0188()
	{
		config.GradingBrightness = 1f;
		config.GradingContrast = 1f;
		config.GradingSaturation = 1f;
		config.GradingTemperature = 0f;
		config.GradingVignette = 0f;
	}

	[CompilerGenerated]
	private void M0189()
	{
		cameraTools.ToggleTimeScale();
	}

	[CompilerGenerated]
	private void M0190()
	{
		cameraTools.UnlockFreecam();
	}

	[CompilerGenerated]
	private void M0191()
	{
		postFxController.M1647();
	}

	[CompilerGenerated]
	private void M0192()
	{
		cameraTools.TogglePerspective();
	}

	[CompilerGenerated]
	private void M0193()
	{
		config.ChinaHatScale = 1f;
		config.ChinaHatHeightOffset = 0f;
		config.ChinaHatSpinSpeed = 1f;
	}

	[CompilerGenerated]
	private void M0194()
	{
		config.WingsHeightOffset = 0f;
		config.WingsBackOffset = 0f;
		config.WingsScale = 1f;
		config.WingsFlapSpeed = 1f;
	}

	[CompilerGenerated]
	private void M0195()
	{
		notificationFeed.Push("thojyy.cc", "Notifications enabled", 1, "HUD", config.NotificationDuration);
	}
}
