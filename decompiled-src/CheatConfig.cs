using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

[Serializable]
public class CheatConfig
{
	[Serializable]
	public sealed class T0050
	{
		public ulong SteamId;

		public string Name;

		public int Kind;
	}

	[Serializable]
	public sealed class T0051
	{
		public string TargetAssetGuid;

		public ushort TargetItemId;

		public int EconItemDefId;

		public ushort MythicOverrideId;

		public string TargetName;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct T0052
	{
		public KeyCode F0319;

		public bool F0320;
	}

	public const int ChamsChannelCount = 8;

	public const int ChamsModeCount = 30;

	public const int WorldColorChannelCount = 10;

	public int ConfigVersion = 32;

	public bool MenuEnabled = true;

	[NonSerialized]
	public bool PanicActive;

	[NonSerialized]
	public bool StreamGuardActive;

	[NonSerialized]
	public float StreamGuardUntil;

	[NonSerialized]
	public bool StreamOverlayHealthy;

	[NonSerialized]
	public bool AntiSpyHideOverlay;

	[NonSerialized]
	public bool AntiSpyHide3d;

	public int MenuStyle;

	public float MenuScale = 1f;

	public bool MenuBlur = true;

	public float MenuBlurStrength = 1f;

	public bool ShowBrandBackdrop;

	public float BrandBackdropOpacity = 0.65f;

	public bool MenuParticles;

	public bool AlwaysStartFeaturesOff = true;

	public int ThemePreset;

	public int AccentIndex;

	public bool UseCustomAccent;

	public string CustomAccentHex = "#8B5CF6";

	public string CustomSwatchHex = "#A855F7";

	public float MenuOpacity = 0.88f;

	public bool UseGreenSwitches;

	public bool ExpandedWindow;

	public int UiLogoIndex;

	public int UiLogoTintMode;

	public string ActiveProfileName = "Default";

	public bool AutoProfileSwitch;

	public string AutoSpProfile = "Default";

	public string AutoMpProfile = "Legit Visuals";

	public bool MenuNotifications = true;

	public int NotificationCorner = 3;

	public float NotificationDuration = 2.6f;

	public bool HudArrayList;

	public int HudArrayListCorner = 1;

	public int HudArrayListColorMode;

	public bool HudInfoBar;

	public bool HudKeystrokes;

	public bool HudVitalsBar;

	public bool HudSpotify;

	public int HudSpotifyCorner;

	public bool CleanScreenMode;

	public KeyCode CleanScreenKey;

	public bool StreamSafeMode;

	public int StreamProofMode;

	public KeyCode StreamSafeKey;

	public KeyCode ObsMirrorKey;

	public bool StreamScreenshotGuard = true;

	public bool StreamHideMenu;

	public bool StreamHideEsp = true;

	public bool StreamHideHud = true;

	public bool StreamHide3dFx;

	public bool AntiSpyEnabled = true;

	public int AntiSpyMode;

	public bool AntiSpyHideVisualMods = true;

	public bool AntiSpyNotify = true;

	public bool AntiSpySoundAlert = true;

	public bool AntiSpyHudBadge;

	public bool AntiSpyAdminWatcher = true;

	public float AntiSpyAdminProximity = 160f;

	public bool AntiSpyAutoPanicOnAdmin;

	public bool AntiSpyBlockBrowserRequests;

	public string AntiSpyCustomHex = "#0B0D14";

	public KeyCode AntiSpyKey;

	public bool VanishDetector = true;

	public bool VanishHudAlert = true;

	public bool IgnoreGroupMembers = true;

	public bool PlayerEspIgnoreGroup;

	public bool PlayerEspShowRelations = true;

	public List<T0050> PlayerRelations = new List<T0050>();

	[NonSerialized]
	private HashSet<ulong> friendIdCache;

	[NonSerialized]
	private HashSet<ulong> kosIdCache;

	[NonSerialized]
	private bool relationCacheReady;

	public KeyCode MenuKey = (KeyCode)283;

	public KeyCode MasterToggleKey;

	public KeyCode PanicKey;

	public KeyCode EspMasterKey;

	public KeyCode ZombieEspKey;

	public KeyCode ItemEspKey;

	public KeyCode VehicleEspKey;

	public KeyCode BarricadeEspKey;

	public KeyCode RadarKey;

	public KeyCode ChamsMasterKey;

	public KeyCode SkyboxKey;

	public KeyCode FullbrightKey;

	public KeyCode BuildAnywhereKey;

	public KeyCode InfiniteAmmoKey;

	public KeyCode NoRecoilKey;

	public KeyCode RapidFireKey;

	public KeyCode ExplosiveBulletsKey;

	public KeyCode OneHitKillKey;

	public KeyCode SilentAimKey;

	public KeyCode AimAssistKey;

	public KeyCode TriggerbotKey;

	public KeyCode FreezeZombiesKey;

	public KeyCode KillNearbyZombiesKey;

	public KeyCode GodModeKey;

	public KeyCode HealKey;

	public KeyCode FlyKey;

	public KeyCode AirJumpKey;

	public KeyCode GrappleKey;

	public KeyCode JesusKey;

	public KeyCode NightvisionKey;

	public KeyCode ThirdPersonKey;

	public KeyCode FreeLookKey = (KeyCode)308;

	public KeyCode AutoPickupKey;

	public KeyCode ZoomKey;

	public KeyCode MotionBlurKey;

	public KeyCode SlowMoKey;

	public KeyCode FreecamKey;

	public KeyCode ThroughWallLootKey;

	public KeyCode ThroughWallInteractKey;

	public KeyCode TeleportCrosshairKey;

	public KeyCode TeleportMarkerKey;

	public KeyCode VehicleGodKey;

	public KeyCode VehicleBoostKey;

	public KeyCode VehicleJumpKey;

	public KeyCode VehicleFlyKey;

	public KeyCode UnlockVehicleKey;

	public KeyCode CrosshairRemoverKey;

	public bool EspMaster;

	public int EspStyle;

	public int BoxStyle = 1;

	public bool EspBoxFill;

	public float SkeletonThickness = 2.3f;

	public int SnaplineStyle = 1;

	public int SnaplineOrigin;

	public int EspColorMode;

	public bool PlayerEsp;

	public bool PlayerBox = true;

	public bool PlayerSkeleton = true;

	public bool PlayerName = true;

	public bool PlayerHealth = true;

	public bool PlayerWeapon = true;

	public bool PlayerDistance = true;

	public bool PlayerHeadDot;

	public bool PlayerSnapline;

	public bool PlayerIncludeNpcs;

	public bool PlayerSelfThirdPerson;

	public int PlayerColorIdx = 2;

	public float PlayerMaxDistance = 400f;

	public bool NpcEsp;

	public bool NpcBox = true;

	public bool NpcSkeleton = true;

	public bool NpcName = true;

	public bool NpcHealth;

	public bool NpcDistance = true;

	public bool NpcHeadDot;

	public bool NpcSnapline;

	public int NpcColorIdx = 4;

	public float NpcMaxDistance = 250f;

	public bool ZombieEsp;

	public bool ZombieBox = true;

	public bool ZombieSkeleton = true;

	public bool ZombieName = true;

	public bool ZombieDistance = true;

	public bool ZombieHealth = true;

	public bool ZombieHealthText;

	public bool ZombieHeadDot;

	public bool ZombieSnapline;

	public bool ZombieShowDead;

	public bool ZombieOnlySpecial;

	public bool ZombieUseCustomColor;

	public int ZombieColorIdx = 3;

	public float ZombieMaxDistance = 180f;

	public bool OutOfFovArrows;

	public bool OutOfFovSpecialOnly;

	public float OutOfFovRange = 65f;

	public float OutOfFovRadius = 135f;

	public bool TargetHud;

	public int TargetHudPosition;

	public float TargetHudRange = 180f;

	public bool BedEsp;

	public bool BedBox = true;

	public bool BedShowClaimed = true;

	public bool BedDistance = true;

	public bool BedSnapline;

	public int BedColorIdx = 3;

	public float BedMaxDistance = 250f;

	public bool FlagEsp;

	public bool FlagBox = true;

	public bool FlagShowStatus = true;

	public bool FlagDistance = true;

	public bool FlagSnapline;

	public int FlagColorIdx = 7;

	public float FlagMaxDistance = 300f;

	public bool StorageEsp;

	public bool StorageBox = true;

	public bool StorageShowLocked = true;

	public bool StorageDistance = true;

	public bool StorageSnapline;

	public int StorageColorIdx = 4;

	public float StorageMaxDistance = 200f;

	public bool SentryEsp;

	public bool SentryShowGenerators = true;

	public bool SentryBox = true;

	public bool SentryShowStatus = true;

	public bool SentryDistance = true;

	public bool SentrySnapline;

	public int SentryColorIdx = 5;

	public float SentryMaxDistance = 250f;

	public bool AnimalEsp;

	public bool AnimalBox = true;

	public bool AnimalName = true;

	public bool AnimalDistance = true;

	public bool AnimalHealth = true;

	public bool AnimalSnapline;

	public bool AnimalUseCustomColor;

	public int AnimalColorIdx = 2;

	public float AnimalMaxDistance = 180f;

	public bool ItemEsp;

	public bool ItemBox;

	public bool ItemName = true;

	public bool ItemDistance = true;

	public bool ItemSnapline;

	public int ItemMinRarity;

	public int ItemCategoryFilter;

	public float ItemMaxDistance = 60f;

	public bool ItemWishlistEnabled;

	public string ItemWishlistQuery = "Charge, Detonator, Metal Scrap, Timberwolf, Filter";

	public bool ItemWishlistOnlyInEsp;

	public float ItemWishlistRange = 180f;

	public int ItemWishlistColorIdx = 8;

	public bool ItemWishlistPing;

	public bool VehicleEsp;

	public bool VehicleBox3D;

	public bool VehicleBox2D;

	public bool VehicleName = true;

	public bool VehicleDistance = true;

	public bool VehicleStats = true;

	public bool VehicleShowLocked = true;

	public bool VehicleSnapline;

	public bool VehicleUseCustomColor;

	public int VehicleColorIdx = 4;

	public float VehicleMaxDistance = 500f;

	public bool EspPreviewAutoSpin = true;

	public bool EspPreviewShowChams;

	public bool PreviewUse3DOrbit;

	public bool ChamsPreviewSplitWall = true;

	public float ChamsPreviewWallSplit = 0.54f;

	public int EspPreviewModel;

	public int ChamsPreviewModel;

	public bool BarricadeEsp;

	public bool BarricadeShowStorage = true;

	public bool BarricadeShowBeds = true;

	public bool BarricadeShowGenerators = true;

	public bool BarricadeShowSentries = true;

	public bool BarricadeShowClaims = true;

	public float BarricadeMaxDistance = 150f;

	public bool AirdropEsp;

	public bool LocationEsp;

	public float LocationMaxDistance = 1500f;

	public bool ResourceEsp;

	public float ResourceMaxDistance = 80f;

	public bool FarmEsp;

	public float FarmMaxDistance = 120f;

	public bool SoundEsp;

	public float SoundEspRange = 75f;

	public float SoundEspDuration = 2.6f;

	public bool SoundEspShowPlayers = true;

	public bool SoundEspShowVehicles = true;

	public bool SoundEspShowZombies = true;

	public bool SoundEspShowGunshots = true;

	public bool SoundEspOnRadar = true;

	public bool SoundEspDirectionArrows;

	public bool ZombieVisionCone;

	public bool PlayerVisionCone;

	public float VisionConeRange = 24f;

	public float VisionConeAngle = 72f;

	public bool ThrowableTrajectory;

	public bool BulletImpactMarkers;

	public float BulletImpactDuration = 8f;

	public bool SniperPipScope;

	public float SniperPipZoom = 4f;

	public int SniperPipSize = 210;

	public bool ChamsMaster;

	public bool PlayerChamsAlwaysOnTop = true;

	public bool GunChamsSkipOptics = true;

	public bool WeaponPlanarUvFix = true;

	public int ChamsHairMode;

	public float ChamsUvAngle;

	public bool ChamsSkinSheen = true;

	public bool GunChamsIncludeHolstered;

	public bool ChamsIncludeRagdolls;

	public bool ChamsReactiveKillGlow;

	public float ChamsKillGlowDuration = 8f;

	public bool ChamsLiveSkinWatcher = true;

	public bool ChamsPerAttachment;

	public int ChamsAttachSightMode = 7;

	public int ChamsAttachSightColor = 2;

	public int ChamsAttachBarrelMode = 3;

	public int ChamsAttachBarrelColor = 4;

	public int ChamsAttachMagMode = 9;

	public int ChamsAttachMagColor = 7;

	public int ChamsAttachGripMode = 6;

	public int ChamsAttachGripColor = 5;

	public bool CelToonGlobalOutline;

	public float CelToonOutlineWidth = 0.018f;

	public bool ChromeReflectionProbe;

	public float ChromeReflectionIntensity = 1.35f;

	public bool[] ChamsEnabled = new bool[8];

	public int[] ChamsMode = new int[8];

	public int[] ChamsVisColor = new int[8];

	public int[] ChamsHidColor = new int[8];

	public string[] ChamsTextureName = new string[8];

	public string[] ChamsFxOverlayName = new string[8];

	public float[] ChamsScrollSpeed = new float[8];

	public float[] ChamsTiling = new float[8];

	public float[] ChamsBrightness = new float[8];

	public float[] ChamsHidAlpha = new float[8];

	public float[] ChamsRimStrength = new float[8];

	public float[] ChamsVisAlpha = new float[8];

	public float[] ChamsPulseSpeed = new float[8];

	public bool[] ChamsGlowShell = new bool[8];

	public bool CustomSkybox;

	public string SkyboxName = "Aurora";

	public float SkyboxExposure = 1.05f;

	public float SkyboxRotation;

	public float SkyboxAutoSpin;

	public int SkyboxTintIdx;

	public bool HideClouds;

	public bool Fullbright;

	public bool WorldAmbientOverride;

	public int WorldAmbientColorIdx;

	public float WorldAmbientIntensity = 1.15f;

	public bool WorldSunOverride;

	public int WorldSunColorIdx;

	public float WorldSunIntensity = 1.25f;

	public bool DisableShadows;

	public bool WorldAzimuthOverride;

	public float WorldAzimuthAngle = 140f;

	public bool WorldSunPitchOverride;

	public float WorldSunPitch = 36f;

	public bool WorldShadowStrengthOverride;

	public float WorldShadowStrength = 0.65f;

	public bool WorldStarsBoost;

	public bool WorldReflectionOverride;

	public float WorldReflectionIntensity = 1.4f;

	public bool WorldVisualTimeOverride;

	public float WorldVisualTime = 0.24f;

	public bool NoFog;

	public bool CustomFog;

	public int CustomFogColorIdx = 4;

	public float CustomFogDensity = 0.006f;

	public bool ClearUnderwater;

	public bool HideGrass;

	public bool HideWaterSurface;

	public bool WaterColorOverride;

	public int WaterColorIdx = 2;

	public int WaterReflectionColorIdx = 2;

	public float WaterClarityAlpha = 0.72f;

	public float WaterSpecularBoost = 1f;

	public float WaterFoamScale = 1f;

	public bool WaterRainbow;

	public bool SkyColorOverride;

	public int SkyColorPresetIdx;

	public bool WorldAuroraOverride;

	public float WorldAuroraIntensity = 1f;

	public bool WorldSeaLevelOverride;

	public float WorldSeaLevelOffset;

	public bool WorldSnowLevelOverride;

	public float WorldSnowLevel = 0.72f;

	public bool WorldDrawDistBoost;

	public bool BuildAnywhere;

	public float BuildAirDistance = 7.5f;

	public bool InfiniteBuildItems;

	public bool FreezeTime;

	public float WorldTimeSpeed;

	public float WorldGravityScale = 1f;

	public float StrikeRadius = 18f;

	public float BaseRadius = 40f;

	public bool TimelapseMode;

	public float TimelapseSpeed = 18f;

	public bool TimelapseOrbitCam;

	public bool TimelapseHideHud = true;

	public bool RemoveMapBorders;

	public bool MeteorShowerAuto;

	public float MeteorInterval = 14f;

	public bool PanoramaSkybox;

	public string PanoramaName = "ProceduralNebula";

	public float PanoramaExposure = 1.05f;

	public float PanoramaRotation;

	public bool CelestialOverride;

	public int CelestialMode;

	public float CelestialScale = 1f;

	public int CelestialColorIdx = 4;

	public int SeasonPreset;

	public bool CustomPrecipitation;

	public int PrecipitationStyle;

	public float PrecipitationDensity = 1f;

	public bool WindControl;

	public float WindStrength = 2.5f;

	public bool MapBlackout;

	public bool SilentHillMode;

	public bool CyberpunkNeon;

	public float CyberpunkIntensity = 1.2f;

	public int ScreenPostFxMode;

	public float ScreenPostFxStrength = 0.7f;

	public bool MotionBlurEnabled;

	public int MotionBlurMode;

	public float MotionBlurStrength = 0.68f;

	public int MotionBlurSamples = 12;

	public bool MotionBlurAdsReduce = true;

	public bool MotionBlurKeepGunCrisp = true;

	public bool PostFxBloom;

	public float PostFxBloomIntensity = 1.35f;

	public float PostFxBloomThreshold = 0.85f;

	public bool PostFxChromatic;

	public float PostFxChromaticAmount = 0.28f;

	public bool PostFxAmbientOcclusion;

	public float PostFxAoIntensity = 0.65f;

	public bool ColorGradingEnabled;

	public float GradingContrast = 1f;

	public float GradingSaturation = 1f;

	public float GradingTemperature;

	public float GradingBrightness = 1f;

	public float GradingVignette;

	public bool AutoLightning;

	public float LightningInterval = 11f;

	public bool NatureScaleEnabled;

	public float NatureScaleMultiplier = 1f;

	public bool WetRoads;

	public float WetRoadsGloss = 0.92f;

	public bool TreeFxEnabled;

	public int TreeFxMode;

	public float TreeFxIntensity = 1f;

	public bool TreeFxLeafTint = true;

	public bool TreeFxBranchArcs = true;

	public bool SkinChangerEnabled;

	public int[] SkinClothItemDefIds = new int[7];

	public ushort[] SkinClothMythicIds = new ushort[7];

	public List<T0051> SkinWeaponBindings = new List<T0051>();

	public int SkinVehicleItemDefId;

	public ushort SkinVehicleMythicId;

	public bool SkinForceStatTrak;

	public bool SkyboxSyncAtmosphere = true;

	public bool CustomGradSky;

	public string CustomSkyZenithHex = "#1B1038";

	public string CustomSkyHorizonHex = "#7C3AED";

	public bool WorldColorizerEnabled;

	public bool[] WorldColEnabled = new bool[10];

	public string[] WorldColHex = new string[10];

	public float[] WorldColIntensity = new float[10];

	public bool FpsForceNoVSync;

	public bool FpsDisablePlanarReflections;

	public bool FpsOptimizeRenderPipeline;

	public bool HudPerfMonitor;

	public bool RemoverMaster;

	public bool RemGrass;

	public bool RemTrees;

	public bool RemTreeLeavesOnly;

	public bool RemRocks;

	public bool RemBuildingsLarge;

	public bool RemObjectsMedium;

	public bool RemPropsSmall;

	public bool RemDecals;

	public bool RemRubble;

	public bool RemBarricades;

	public bool RemWater;

	public bool RemCloudsAndLights;

	public bool RemCustomDistance;

	public float RemObjectDrawDist = 1f;

	public float RemTreeDrawDist = 1f;

	public bool RemPotatoQuality;

	public bool PhotoStudioMode;

	public KeyCode PhotoStudioKey = (KeyCode)289;

	public KeyCode PhotoCaptureKey = (KeyCode)290;

	public float PhotoFov = 55f;

	public float PhotoRoll;

	public bool PhotoFreezeTime = true;

	public bool PhotoHideHud = true;

	public string[] PinnedFeatureIds = new string[0];

	public bool WeaponCharm;

	public int WeaponCharmStyle;

	public int WeaponCharmColorIdx = 2;

	public bool StatTrakEnabled;

	public int StatTrakColorIdx = 3;

	public int StatTrakTotalKills;

	public bool CustomMuzzleFlash;

	public int MuzzleFlashStyle;

	public int MuzzleFlashColorIdx = 2;

	public KeyCode InspectWeaponKey;

	public bool InspectWeaponSpin = true;

	public bool GhostTrail;

	public int GhostTrailColorIdx = 2;

	public float GhostTrailInterval = 0.08f;

	public float GhostTrailLifetime = 0.45f;

	public bool WingsEnabled;

	public int WingsStyle;

	public int WingsColorIdx = 2;

	public bool WingsRainbow;

	public float WingsScale = 1f;

	public float WingsFlapSpeed = 1f;

	public float WingsHeightOffset;

	public float WingsBackOffset;

	public int FootprintStyle;

	public int FootprintColorIdx = 2;

	public bool ApplyCosmeticsToPlayers = true;

	public bool SilentAim;

	public float SilentAimFov = 140f;

	public bool SilentAimShowFov = true;

	public bool SilentAimShowTarget = true;

	public int SilentAimBone;

	public float SilentAimHeadshotRate = 85f;

	public float SilentAimHitChance = 100f;

	public bool SilentAimVisibleOnly = true;

	public bool SilentAimPlayers = true;

	public bool SilentAimZombies;

	public bool SilentAimPrioritizeMega;

	public bool SilentAimAnimals;

	public bool SilentAimAutoShoot;

	public bool SilentAimSpreadless = true;

	public float SilentAimMaxDistance = 220f;

	public int SilentAimPriority;

	public KeyCode SilentAimLockKey;

	public bool HitboxExpander;

	public float HitboxScale = 1.75f;

	public bool CharacterScaleEnabled;

	public float CharacterScale = 1f;

	public bool CharacterScalePlayers = true;

	public bool CharacterScaleZombies = true;

	public bool CharacterScaleAnimals;

	public bool AimAssist;

	public int AimAssistGate;

	public float AimAssistFov = 95f;

	public float AimAssistSmoothing = 6.5f;

	public int AimAssistBone;

	public bool AimAssistShowFov;

	public bool Triggerbot;

	public bool TriggerbotHeadOnly;

	public float TriggerbotDelayMs = 35f;

	public bool HitSoundEnabled;

	public int HitSoundIndex;

	public float HitSoundVolume = 0.85f;

	public float HitSoundPitch = 1f;

	public bool HitSoundHeadshotBoost = true;

	public bool KillSoundEnabled;

	public int KillSoundIndex = 12;

	public float KillSoundVolume = 1f;

	public float KillSoundPitch = 1f;

	public bool KillstreakAnnouncer;

	public float AnnouncerVolume = 0.9f;

	public bool AnimeHitFx;

	public bool DetailedHitlog;

	public int HitlogMaxEntries = 8;

	public bool DissolveDeathEffect;

	public int DissolveColorIdx = 4;

	public float DissolveSpeed = 1f;

	public bool HitEffectEnabled;

	public int HitEffectStyle;

	public int HitEffectColorIdx = 2;

	public bool KillEffectEnabled;

	public int KillEffectStyle;

	public int KillEffectColorIdx = 7;

	public bool InfiniteAmmo;

	public bool InfiniteDurability;

	public bool NoRecoil;

	public float RecoilControlPercent = 100f;

	public bool NoSpread;

	public bool NoSway;

	public bool RapidFire;

	public float FireRateMultiplier = 2.5f;

	public bool ForceFullAuto;

	public bool InstantReload;

	public bool AutoReload;

	public bool NoGunJam;

	public bool InstantAds;

	public bool InstantEquip;

	public bool NoFlinch;

	public bool NoBulletDrop;

	public bool ExtendedRange;

	public bool Wallbang;

	public float WallbangThickness = 4.5f;

	public bool DemolitionBullets;

	public bool ExplosiveBullets;

	public float ExplosionRadius = 6f;

	public bool MeleeReach;

	public float MeleeReachMeters = 6.5f;

	public bool FastMelee;

	public bool MeleeAura;

	public float MeleeAuraRadius = 5.5f;

	public bool BulletTracers;

	public int BulletTracerStyle = 1;

	public int BulletTracerColorIdx = 2;

	public float BulletTracerDuration = 0.85f;

	public float BulletTracerWidth = 0.045f;

	public bool BulletImpactRing;

	public bool Hitmarkers;

	public bool OneHitKillPvE;

	public float PvEDamageMultiplier = 1f;

	public bool AlwaysStunZombies;

	public float KnockbackMultiplier = 1f;

	public int RagdollEffectIndex;

	public bool DamagePopups;

	public bool FreezeZombies;

	public float FreezeZombieRadius = 60f;

	public bool AutoKillZombies;

	public float KillRadius = 35f;

	public bool GodMode;

	public bool InfiniteStamina;

	public bool NoHunger;

	public bool NoThirst;

	public bool NoVirus;

	public bool NoBleeding;

	public bool NoBrokenLegs;

	public bool InfiniteOxygen;

	public bool KeepWarm;

	public bool GrapplingHook;

	public bool GrappleUseMiddleMouse = true;

	public float GrappleRange = 160f;

	public float GrappleSpeed = 42f;

	public bool WallClimb;

	public float WallClimbSpeed = 10f;

	public bool JesusMode;

	public bool AirJump;

	public float SpeedMultiplier = 1f;

	public float JumpMultiplier = 1f;

	public float GravityMultiplier = 1f;

	public bool Fly;

	public float FlySpeed = 18f;

	public bool ThroughWallLoot;

	public bool ThroughWallLootUseInteractKey = true;

	public bool ThroughWallLootAutoMagnet;

	public float ThroughWallLootRange = 19.2f;

	public float ThroughWallLootCone = 16f;

	public int ThroughWallLootMinRarity;

	public int ThroughWallLootCategory;

	public bool ThroughWallLootHighlight = true;

	public bool AutoPickupEnabled;

	public bool AutoPickupWishlistOnly;

	public bool AutoPickupThroughWalls;

	public int AutoPickupCategory;

	public int AutoPickupMinRarity;

	public float AutoPickupRange = 5f;

	public bool ThroughWallBedClaim;

	public bool ThroughWallBedAllowUnclaimOwn;

	public bool ThroughWallBedAutoClaim;

	public bool ThroughWallStorageOpen;

	public bool ThroughWallStorageQuickGrab = true;

	public bool ThroughWallStorageAllowStructAttempt = true;

	public bool ThroughWallStorageHoldAutoPeek = true;

	public bool ThroughWallInteractUseInteractKey = true;

	public bool ThroughWallInteractAcSafe = true;

	public bool ThroughWallInteractLegitReachCap;

	public float ThroughWallInteractRange = 19.9f;

	public float ThroughWallInteractCone = 28f;

	public bool ThroughWallInteractHighlight = true;

	public bool ThroughWallInteractShowLocked = true;

	public bool CompanionPet;

	public int PetStyle;

	public int PetBehavior;

	public int PetColorIdx = 2;

	public bool PetRainbow;

	public float PetScale = 1f;

	public float PetDistance = 1f;

	public bool PetRealisticTracking = true;

	public string PetName = "thojyy";

	public bool PetShowName = true;

	public bool PetLootMagnet;

	public bool PetCombatZap;

	public bool ParticleAura;

	public int ParticleAuraStyle;

	public int ParticleAuraColorIdx = 2;

	public bool ParticleAuraRainbow;

	public float ParticleAuraDensity = 1f;

	public float ParticleAuraRadius = 2.6f;

	public bool FootstepTrail;

	public bool ChinaHat;

	public int ChinaHatStyle;

	public int ChinaHatColorIdx = 2;

	public bool ChinaHatRainbow = true;

	public float ChinaHatScale = 1f;

	public float ChinaHatHeightOffset;

	public float ChinaHatSpinSpeed = 1f;

	public bool Nightvision;

	public int NightvisionStyle;

	public float NightvisionRange = 140f;

	public float NightvisionIntensity = 1.8f;

	public bool CustomFovEnabled;

	public float CustomFov = 90f;

	public bool AspectRatioEnabled;

	public int AspectRatioMode = 1;

	public float AspectRatioValue = 1.3333f;

	public bool ZoomEnabled;

	public float ZoomFov = 20f;

	public bool AdsSensitivityEnabled;

	public float AdsSensitivityMultiplier = 1f;

	public bool NoCameraShake;

	public bool NoScopeOverlay;

	public bool ForceThirdperson;

	public float ThirdpersonDistance = 2f;

	public bool FreeLookEnabled;

	public bool CleanScreenOverlays;

	public bool CleanBloodPain;

	public bool CleanStunFlash;

	public bool CleanBlindfoldMask;

	public bool CleanHallucinationBlur;

	public bool CleanLensDirt;

	public bool CleanWeatherScreen;

	public float TimeScale = 1f;

	public bool ViewmodelOverride;

	public float ViewmodelX;

	public float ViewmodelY;

	public float ViewmodelZ;

	public float ViewmodelRoll;

	public float ViewmodelFov = 60f;

	public bool FreecamEnabled;

	public int FreecamMode;

	public float FreecamSpeed = 16f;

	public float FreecamFov = 90f;

	public float FreecamSmooth = 0.25f;

	public bool FreecamFreezeMovement = true;

	public bool FreecamShowThirdPersonBody = true;

	public bool MapUseChart;

	public bool MapShowZombies = true;

	public bool MapShowVehicles = true;

	public bool MapShowAirdrops = true;

	public bool MapShowLocations = true;

	public bool MapShowWaypoints = true;

	public bool VehicleGodMode;

	public bool AutoRepairVehicle;

	public bool AutoRefuelVehicle;

	public bool VehicleBoost;

	public float VehicleBoostPower = 28f;

	public bool VehicleJump;

	public float VehicleJumpPower = 9f;

	public bool VehicleFly;

	public float VehicleFlySpeed = 28f;

	public bool VehicleFlyNoclip = true;

	public bool VehicleFlyMpSafeClamp = true;

	public bool VehicleFlyGroundGuard = true;

	public bool VehicleFlyHudBadge = true;

	public bool Watermark;

	public int WatermarkCorner;

	public int WatermarkStyle;

	public bool WatermarkShowFps;

	public bool WatermarkShowCoords;

	public bool WatermarkShowMods;

	public string WatermarkUser = "User";

	public string WatermarkStatus = "Dev testing";

	public bool KillfeedHud;

	public bool Crosshair;

	public int CrosshairStyle = 1;

	public float CrosshairSize = 5f;

	public bool CrosshairDynamicSpread = true;

	public bool CrosshairHitConfirm = true;

	public bool BallisticScopeHud;

	public bool BallisticShowHoldoverTick = true;

	public bool Radar;

	public float RadarRange = 130f;

	public float RadarSize = 165f;

	public bool ZombieAlert;

	public float ZombieAlertDistance = 22f;

	public Vector3[] SavedPositions = new Vector3[10];

	public bool[] SavedPositionUsed = new bool[10];

	public string[] SavedPositionNames = new string[10];

	public bool IsActive
	{
		get
		{
			if (MenuEnabled)
			{
				return !PanicActive;
			}
			return false;
		}
	}

	public bool IsStreamConcealed
	{
		get
		{
			if (!StreamSafeMode)
			{
				return StreamGuardActive;
			}
			return true;
		}
	}

	private bool IsSwapchainProtectedByOverlay
	{
		get
		{
			if (StreamSafeMode && StreamProofMode == 0)
			{
				return StreamOverlayHealthy;
			}
			return false;
		}
	}

	private bool ShouldHideMenuLocally
	{
		get
		{
			if (!StreamGuardActive || IsSwapchainProtectedByOverlay)
			{
				if (StreamSafeMode && StreamProofMode == 1)
				{
					return StreamHideMenu;
				}
				return false;
			}
			return true;
		}
	}

	private bool ShouldHideHudLocally
	{
		get
		{
			if (!StreamGuardActive || IsSwapchainProtectedByOverlay)
			{
				if (StreamSafeMode && StreamProofMode == 1)
				{
					return StreamHideHud;
				}
				return false;
			}
			return true;
		}
	}

	private bool ShouldHideEspLocally
	{
		get
		{
			if (!StreamGuardActive || IsSwapchainProtectedByOverlay)
			{
				if (StreamSafeMode && StreamProofMode == 1)
				{
					return StreamHideEsp;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsUiAllowed
	{
		get
		{
			if (!AntiSpyHideOverlay && !CleanScreenMode && !PanicActive)
			{
				return !ShouldHideMenuLocally;
			}
			return false;
		}
	}

	public bool IsHudAllowed
	{
		get
		{
			if (!AntiSpyHideOverlay && !CleanScreenMode && !PanicActive)
			{
				return !ShouldHideHudLocally;
			}
			return false;
		}
	}

	public bool IsEspAllowed
	{
		get
		{
			if (IsActive && !AntiSpyHideOverlay)
			{
				return !ShouldHideEspLocally;
			}
			return false;
		}
	}

	public bool Is3dFxAllowed
	{
		get
		{
			if (IsActive && !AntiSpyHide3d)
			{
				if (IsStreamConcealed)
				{
					return !StreamHide3dFx;
				}
				return true;
			}
			return false;
		}
	}

	private static string FilePath => Path.Combine(Application.persistentDataPath, "thojyy_cc.json");

	public static string BackupFilePath => Path.Combine(Application.persistentDataPath, "thojyy_cc.backup.json");

	public static string ProfilesDir => Path.Combine(Application.persistentDataPath, "thojyy_profiles");

	public static string Path_ForDisplay => FilePath;

	public CheatConfig()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		InitChamsDefaults();
		InitWorldColorDefaults();
	}

	private void InitWorldColorDefaults()
	{
		WorldColEnabled = new bool[10];
		WorldColHex = new string[10] { "#FF6FAE", "#5C3A28", "#34D399", "#4ADE80", "#64748B", "#94A3B8", "#1E293B", "#A78BFA", "#06B6D4", "#8B5CF6" };
		WorldColIntensity = new float[10] { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
	}

	public void DisableAllFeatures()
	{
		EspMaster = false;
		EspBoxFill = false;
		PlayerEsp = false;
		NpcEsp = false;
		PlayerSelfThirdPerson = false;
		ZombieEsp = false;
		OutOfFovArrows = false;
		TargetHud = false;
		BedEsp = false;
		FlagEsp = false;
		StorageEsp = false;
		SentryEsp = false;
		AnimalEsp = false;
		ItemEsp = false;
		VehicleEsp = false;
		BarricadeEsp = false;
		AirdropEsp = false;
		LocationEsp = false;
		ResourceEsp = false;
		FarmEsp = false;
		SoundEsp = false;
		ZombieVisionCone = false;
		PlayerVisionCone = false;
		ThrowableTrajectory = false;
		BulletImpactMarkers = false;
		SniperPipScope = false;
		Watermark = false;
		FpsForceNoVSync = false;
		FpsDisablePlanarReflections = false;
		FpsOptimizeRenderPipeline = false;
		HudPerfMonitor = false;
		KillfeedHud = false;
		DetailedHitlog = false;
		HudArrayList = false;
		HudInfoBar = false;
		HudKeystrokes = false;
		HudVitalsBar = false;
		HudSpotify = false;
		CleanScreenMode = false;
		StreamSafeMode = false;
		StreamGuardActive = false;
		StreamGuardUntil = 0f;
		Crosshair = false;
		BallisticScopeHud = false;
		SoundEspDirectionArrows = false;
		Radar = false;
		ZombieAlert = false;
		ChamsMaster = false;
		if (ChamsEnabled != null)
		{
			for (int i = 0; i < ChamsEnabled.Length; i++)
			{
				ChamsEnabled[i] = false;
			}
		}
		ChamsReactiveKillGlow = false;
		ChamsPerAttachment = false;
		CelToonGlobalOutline = false;
		ChromeReflectionProbe = false;
		SilentAim = false;
		SilentAimAutoShoot = false;
		AimAssist = false;
		Triggerbot = false;
		HitboxExpander = false;
		CharacterScaleEnabled = false;
		CharacterScale = 1f;
		InfiniteAmmo = false;
		InfiniteDurability = false;
		NoRecoil = false;
		NoSpread = false;
		NoSway = false;
		RapidFire = false;
		ForceFullAuto = false;
		InstantReload = false;
		AutoReload = false;
		NoGunJam = false;
		InstantAds = false;
		InstantEquip = false;
		NoFlinch = false;
		NoBulletDrop = false;
		ExtendedRange = false;
		Wallbang = false;
		DemolitionBullets = false;
		ExplosiveBullets = false;
		MeleeReach = false;
		FastMelee = false;
		MeleeAura = false;
		BulletTracers = false;
		BulletImpactRing = false;
		Hitmarkers = false;
		OneHitKillPvE = false;
		PvEDamageMultiplier = 1f;
		AlwaysStunZombies = false;
		KnockbackMultiplier = 1f;
		RagdollEffectIndex = 0;
		DamagePopups = false;
		WeaponCharm = false;
		StatTrakEnabled = false;
		CustomMuzzleFlash = false;
		CompanionPet = false;
		PetLootMagnet = false;
		PetCombatZap = false;
		ParticleAura = false;
		FootstepTrail = false;
		ChinaHat = false;
		GhostTrail = false;
		WingsEnabled = false;
		SkinChangerEnabled = false;
		HitSoundEnabled = false;
		KillSoundEnabled = false;
		KillstreakAnnouncer = false;
		AnimeHitFx = false;
		DissolveDeathEffect = false;
		HitEffectEnabled = false;
		KillEffectEnabled = false;
		CustomSkybox = false;
		PanoramaSkybox = false;
		CustomGradSky = false;
		HideClouds = false;
		Fullbright = false;
		WorldAmbientOverride = false;
		WorldSunOverride = false;
		DisableShadows = false;
		WorldAzimuthOverride = false;
		WorldSunPitchOverride = false;
		WorldShadowStrengthOverride = false;
		WorldStarsBoost = false;
		WorldReflectionOverride = false;
		WorldVisualTimeOverride = false;
		NoFog = false;
		CustomFog = false;
		ClearUnderwater = false;
		HideGrass = false;
		HideWaterSurface = false;
		WaterColorOverride = false;
		WaterRainbow = false;
		SkyColorOverride = false;
		WorldAuroraOverride = false;
		WorldSeaLevelOverride = false;
		WorldSnowLevelOverride = false;
		WorldDrawDistBoost = false;
		BuildAnywhere = false;
		InfiniteBuildItems = false;
		FreezeTime = false;
		WorldTimeSpeed = 0f;
		WorldGravityScale = 1f;
		TimelapseMode = false;
		RemoveMapBorders = false;
		MeteorShowerAuto = false;
		CelestialOverride = false;
		SeasonPreset = 0;
		CustomPrecipitation = false;
		WindControl = false;
		MapBlackout = false;
		SilentHillMode = false;
		CyberpunkNeon = false;
		ScreenPostFxMode = 0;
		MotionBlurEnabled = false;
		PostFxBloom = false;
		PostFxChromatic = false;
		PostFxAmbientOcclusion = false;
		ColorGradingEnabled = false;
		AutoLightning = false;
		NatureScaleEnabled = false;
		WetRoads = false;
		TreeFxEnabled = false;
		PhotoStudioMode = false;
		WorldColorizerEnabled = false;
		if (WorldColEnabled != null)
		{
			for (int j = 0; j < WorldColEnabled.Length; j++)
			{
				WorldColEnabled[j] = false;
			}
		}
		RemoverMaster = false;
		RemGrass = false;
		RemTrees = false;
		RemTreeLeavesOnly = false;
		RemRocks = false;
		RemBuildingsLarge = false;
		RemObjectsMedium = false;
		RemPropsSmall = false;
		RemDecals = false;
		RemRubble = false;
		RemBarricades = false;
		RemWater = false;
		RemCloudsAndLights = false;
		RemCustomDistance = false;
		RemPotatoQuality = false;
		FreezeZombies = false;
		AutoKillZombies = false;
		GodMode = false;
		InfiniteStamina = false;
		NoHunger = false;
		NoThirst = false;
		NoVirus = false;
		NoBleeding = false;
		NoBrokenLegs = false;
		InfiniteOxygen = false;
		KeepWarm = false;
		GrapplingHook = false;
		WallClimb = false;
		JesusMode = false;
		AirJump = false;
		SpeedMultiplier = 1f;
		JumpMultiplier = 1f;
		GravityMultiplier = 1f;
		Fly = false;
		ThroughWallLoot = false;
		ThroughWallLootAutoMagnet = false;
		ItemWishlistEnabled = false;
		ItemWishlistOnlyInEsp = false;
		ItemWishlistPing = false;
		AutoPickupEnabled = false;
		AutoPickupWishlistOnly = false;
		AutoPickupThroughWalls = false;
		ThroughWallBedClaim = false;
		ThroughWallBedAllowUnclaimOwn = false;
		ThroughWallBedAutoClaim = false;
		ThroughWallStorageOpen = false;
		Nightvision = false;
		CustomFovEnabled = false;
		AspectRatioEnabled = false;
		ZoomEnabled = false;
		NoCameraShake = false;
		NoScopeOverlay = false;
		ForceThirdperson = false;
		FreeLookEnabled = false;
		CleanScreenOverlays = false;
		CleanBloodPain = false;
		CleanStunFlash = false;
		CleanBlindfoldMask = false;
		CleanHallucinationBlur = false;
		CleanLensDirt = false;
		CleanWeatherScreen = false;
		TimeScale = 1f;
		ViewmodelOverride = false;
		FreecamEnabled = false;
		VehicleGodMode = false;
		AutoRepairVehicle = false;
		AutoRefuelVehicle = false;
		VehicleBoost = false;
		VehicleJump = false;
		VehicleFly = false;
		MenuEnabled = true;
		PanicActive = false;
		AdsSensitivityEnabled = false;
		GunChamsSkipOptics = true;
		WeaponPlanarUvFix = true;
	}

	public void SanitizeMultiplayerSettings()
	{
		InfiniteAmmo = false;
		InfiniteDurability = false;
		RapidFire = false;
		ForceFullAuto = false;
		InstantReload = false;
		AutoReload = false;
		NoGunJam = false;
		InstantAds = false;
		InstantEquip = false;
		NoBulletDrop = false;
		ExtendedRange = false;
		Wallbang = false;
		DemolitionBullets = false;
		ExplosiveBullets = false;
		MeleeReach = false;
		FastMelee = false;
		MeleeAura = false;
		OneHitKillPvE = false;
		PvEDamageMultiplier = 1f;
		AlwaysStunZombies = false;
		KnockbackMultiplier = 1f;
		RagdollEffectIndex = 0;
		DamagePopups = false;
		FreezeZombies = false;
		AutoKillZombies = false;
		GodMode = false;
		InfiniteStamina = false;
		NoHunger = false;
		NoThirst = false;
		NoVirus = false;
		NoBleeding = false;
		NoBrokenLegs = false;
		InfiniteOxygen = false;
		KeepWarm = false;
		GrapplingHook = false;
		WallClimb = false;
		JesusMode = false;
		AirJump = false;
		SpeedMultiplier = 1f;
		JumpMultiplier = 1f;
		GravityMultiplier = 1f;
		Fly = false;
		TimeScale = 1f;
		VehicleGodMode = false;
		AutoRepairVehicle = false;
		AutoRefuelVehicle = false;
		VehicleBoost = false;
		VehicleJump = false;
		BuildAnywhere = false;
		InfiniteBuildItems = false;
		FreezeTime = false;
		WorldTimeSpeed = 0f;
		WorldGravityScale = 1f;
		TimelapseMode = false;
		RemoveMapBorders = false;
		NatureScaleEnabled = false;
		PhotoFreezeTime = false;
	}

	public static string MigrateThemePresetName(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return "ObsidianKintsugi24K";
		}
		if (string.Equals(P_0, "BlackCarbonTwill", StringComparison.OrdinalIgnoreCase))
		{
			return "ForgedCarbonGoldLeaf";
		}
		if (string.Equals(P_0, "AuroraCurtain", StringComparison.OrdinalIgnoreCase))
		{
			return "AuroraBorealisCurtain";
		}
		if (string.Equals(P_0, "GoldArabesque", StringComparison.OrdinalIgnoreCase))
		{
			return "ObsidianKintsugi24K";
		}
		if (string.Equals(P_0, "NeonPulse", StringComparison.OrdinalIgnoreCase))
		{
			return "AbyssalVoidPlasma";
		}
		if (string.Equals(P_0, "CrimsonSlaughter", StringComparison.OrdinalIgnoreCase))
		{
			return "RoninCrimsonSilk";
		}
		return P_0;
	}

	private void InitChamsDefaults()
	{
		ChamsEnabled = new bool[8];
		ChamsMode = new int[8] { 0, 1, 9, 6, 0, 8, 3, 7 };
		ChamsVisColor = new int[8] { 4, 0, 0, 0, 3, 6, 7, 2 };
		ChamsHidColor = new int[8] { 9, 9, 9, 9, 8, 9, 9, 9 };
		ChamsTextureName = new string[8] { "ObsidianKintsugi24K", "ForgedCarbonGoldLeaf", "PrintstreamIridescent", "CaseHardenedGem", "AuroraBorealisCurtain", "LiquidMercuryChrome", "DragonLoreFiligree", "AbyssalVoidPlasma" };
		ChamsFxOverlayName = new string[8] { "None", "None", "FX_IridescentSheen", "None", "None", "None", "FX_GoldKintsugi", "None" };
		ChamsScrollSpeed = new float[8] { 0.12f, 0f, 0.14f, 0.08f, 0.1f, 0.08f, 0.15f, 0.12f };
		ChamsTiling = new float[8] { 1.25f, 1.35f, 1.2f, 1.2f, 1.25f, 1.15f, 1.3f, 1.2f };
		ChamsBrightness = new float[8] { 1.12f, 1.08f, 1.12f, 1.1f, 1.12f, 1.08f, 1.16f, 1.12f };
		ChamsHidAlpha = new float[8] { 0.55f, 0.4f, 0.45f, 0.5f, 0.5f, 0.4f, 0.5f, 0.55f };
		ChamsRimStrength = new float[8] { 0.85f, 0.55f, 0.7f, 0.65f, 0.7f, 0.9f, 0.8f, 0.85f };
		ChamsVisAlpha = new float[8] { 1f, 1f, 1f, 1f, 1f, 1f, 0.9f, 1f };
		ChamsPulseSpeed = new float[8] { 1f, 0.8f, 1f, 0.8f, 1f, 0.8f, 1.2f, 1.1f };
		ChamsGlowShell = new bool[8];
	}

	public void MigrateConfig(bool P_0)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigVersion < 6)
		{
			if (ConfigVersion < 5)
			{
				ThemePreset = 0;
				UiLogoIndex = 0;
				SilentAimFov = 140f;
				SilentAimHeadshotRate = 85f;
				SilentAimHitChance = 100f;
				SilentAimMaxDistance = 220f;
				SilentAimShowFov = true;
				SilentAimShowTarget = true;
				SilentAimSpreadless = true;
				WorldGravityScale = 1f;
				StrikeRadius = 18f;
			}
			if ((int)MenuKey == 282 || (int)MenuKey == 0)
			{
				MenuKey = (KeyCode)283;
			}
			MenuOpacity = 0.86f;
			HitSoundEnabled = true;
			HitSoundIndex = 0;
			HitSoundVolume = 0.85f;
			HitSoundPitch = 1f;
			HitSoundHeadshotBoost = true;
			KillSoundEnabled = true;
			KillSoundIndex = 8;
			KillSoundVolume = 1f;
			KillSoundPitch = 1f;
			HitEffectEnabled = true;
			HitEffectStyle = 0;
			HitEffectColorIdx = 2;
			KillEffectEnabled = true;
			KillEffectStyle = 0;
			KillEffectColorIdx = 7;
			PetScale = 1f;
			PetName = "thojyy";
			PetShowName = true;
			PetColorIdx = 2;
			ParticleAuraColorIdx = 2;
			ParticleAuraDensity = 1f;
			ParticleAuraRadius = 2.6f;
			ConfigVersion = 6;
		}
		if (ConfigVersion < 7)
		{
			if (KillSoundIndex == 8)
			{
				KillSoundIndex = 12;
			}
			if (HitSoundIndex >= 20)
			{
				HitSoundIndex = 0;
			}
			WatermarkShowFps = false;
			WatermarkShowCoords = false;
			WatermarkShowMods = false;
			if (string.IsNullOrEmpty(WatermarkUser))
			{
				WatermarkUser = "User";
			}
			if (string.IsNullOrEmpty(WatermarkStatus))
			{
				WatermarkStatus = "Dev testing";
			}
			BoxStyle = Mathf.Clamp(BoxStyle, 0, 5);
			EspStyle = Mathf.Clamp(EspStyle, 0, 3);
			SkeletonThickness = Mathf.Clamp((SkeletonThickness < 0.5f) ? 2.3f : SkeletonThickness, 1.2f, 4.2f);
			SnaplineStyle = Mathf.Clamp(SnaplineStyle, 0, 4);
			GunChamsIncludeHolstered = true;
			NoGunJam = true;
			BulletTracerStyle = Mathf.Clamp(BulletTracerStyle, 0, 6);
			BulletTracerDuration = 0.85f;
			BulletTracerWidth = 0.045f;
			BulletImpactRing = true;
			KillfeedHud = true;
			ConfigVersion = 7;
		}
		if (ConfigVersion < 8)
		{
			MigrateBarricadeEsp(true);
			if (ChamsMode != null && ChamsMode.Length >= 7 && ChamsMode[1] == 6 && ChamsEnabled != null && !ChamsEnabled[1])
			{
				ChamsMode[1] = 1;
			}
			ConfigVersion = 8;
		}
		if (ConfigVersion < 9)
		{
			if (string.IsNullOrEmpty(CustomAccentHex))
			{
				CustomAccentHex = "#8B5CF6";
			}
			if (string.IsNullOrEmpty(CustomSwatchHex))
			{
				CustomSwatchHex = "#A855F7";
			}
			if (string.IsNullOrEmpty(PanoramaName))
			{
				PanoramaName = "ProceduralNebula";
			}
			ChamsLiveSkinWatcher = true;
			ApplyCosmeticsToPlayers = true;
			if ((int)PhotoStudioKey == 0)
			{
				PhotoStudioKey = (KeyCode)289;
			}
			if ((int)PhotoCaptureKey == 0)
			{
				PhotoCaptureKey = (KeyCode)290;
			}
			ConfigVersion = 9;
		}
		if (ConfigVersion < 10)
		{
			ThemePreset = 0;
			AccentIndex = 0;
			UseCustomAccent = false;
			CustomAccentHex = "#8B5CF6";
			CustomSwatchHex = "#A855F7";
			MenuOpacity = 0.84f;
			PetLootMagnet = false;
			PetCombatZap = false;
			SilentAimZombies = true;
			SilentAimPrioritizeMega = true;
			SilentAimPriority = Mathf.Clamp(SilentAimPriority, 0, 4);
			ConfigVersion = 10;
		}
		if (ConfigVersion < 11)
		{
			MenuStyle = 0;
			MenuScale = 1f;
			ShowBrandBackdrop = true;
			BrandBackdropOpacity = 0.9f;
			MenuParticles = true;
			AlwaysStartFeaturesOff = true;
			MenuNotifications = true;
			NotificationCorner = 3;
			NotificationDuration = 2.6f;
			SkyboxSyncAtmosphere = true;
			CustomSkyZenithHex = "#1B1038";
			CustomSkyHorizonHex = "#7C3AED";
			GunChamsSkipOptics = true;
			WeaponPlanarUvFix = true;
			ChamsPreviewModel = 0;
			SilentAimPlayers = true;
			SilentAimZombies = true;
			InitWorldColorDefaults();
			if (P_0)
			{
				DisableAllFeatures();
			}
			ConfigVersion = 11;
		}
		if (ConfigVersion < 12)
		{
			MenuBlur = true;
			MenuBlurStrength = 1f;
			PreviewUse3DOrbit = false;
			ChamsPreviewSplitWall = true;
			ChamsPreviewWallSplit = 0.54f;
			EspPreviewModel = 0;
			ChamsPreviewModel = 0;
			ConfigVersion = 12;
		}
		if (ConfigVersion < 13)
		{
			MenuStyle = 0;
			ThemePreset = 0;
			MenuParticles = false;
			MenuOpacity = 0.88f;
			BrandBackdropOpacity = 0.65f;
			ConfigVersion = 13;
		}
		if (ConfigVersion < 14)
		{
			SilentAimVisibleOnly = true;
			if (CustomFov > 110f || CustomFov < 50f || float.IsNaN(CustomFov) || float.IsInfinity(CustomFov))
			{
				CustomFov = 90f;
				CustomFovEnabled = false;
			}
			if (ViewmodelFov > 100f || ViewmodelFov < 30f || float.IsNaN(ViewmodelFov) || float.IsInfinity(ViewmodelFov))
			{
				ViewmodelFov = 60f;
				ViewmodelOverride = false;
			}
			if (CharacterScale < 0.5f || CharacterScale > 2.5f || float.IsNaN(CharacterScale) || float.IsInfinity(CharacterScale))
			{
				CharacterScale = 1f;
			}
			CharacterScalePlayers = true;
			CharacterScaleZombies = true;
			ConfigVersion = 14;
		}
		if (ConfigVersion < 15)
		{
			RecoilControlPercent = 100f;
			AdsSensitivityEnabled = false;
			AdsSensitivityMultiplier = 1f;
			AutoProfileSwitch = false;
			if (string.IsNullOrEmpty(AutoSpProfile))
			{
				AutoSpProfile = "Default";
			}
			if (string.IsNullOrEmpty(AutoMpProfile))
			{
				AutoMpProfile = "Legit Visuals";
			}
			ConfigVersion = 15;
			if (P_0)
			{
				try
				{
					M0442();
				}
				catch
				{
				}
			}
		}
		if (ConfigVersion < 16)
		{
			CrosshairDynamicSpread = true;
			CrosshairHitConfirm = true;
			BallisticScopeHud = false;
			BallisticShowHoldoverTick = true;
			SoundEspShowZombies = true;
			SoundEspShowGunshots = true;
			SoundEspOnRadar = true;
			SoundEspDirectionArrows = false;
			StreamSafeMode = false;
			StreamScreenshotGuard = true;
			StreamHideMenu = true;
			StreamHideEsp = true;
			StreamHideHud = true;
			StreamHide3dFx = false;
			ConfigVersion = 16;
		}
		if (ConfigVersion < 17)
		{
			AntiSpyEnabled = true;
			AntiSpyMode = 0;
			AntiSpyHideVisualMods = true;
			AntiSpyNotify = true;
			AntiSpySoundAlert = true;
			AntiSpyHudBadge = false;
			AntiSpyAdminWatcher = true;
			AntiSpyAdminProximity = 160f;
			AntiSpyAutoPanicOnAdmin = false;
			AntiSpyBlockBrowserRequests = false;
			if (string.IsNullOrEmpty(AntiSpyCustomHex))
			{
				AntiSpyCustomHex = "#0B0D14";
			}
			ConfigVersion = 17;
		}
		if (ConfigVersion < 18)
		{
			PlayerChamsAlwaysOnTop = true;
			FreecamEnabled = false;
			FreecamMode = 0;
			FreecamSpeed = 16f;
			FreecamFov = 90f;
			FreecamSmooth = 0.25f;
			FreecamFreezeMovement = true;
			FreecamShowThirdPersonBody = true;
			ThroughWallLoot = false;
			ThroughWallLootUseInteractKey = true;
			ThroughWallLootAutoMagnet = false;
			ThroughWallLootRange = 19.2f;
			ThroughWallLootCone = 16f;
			ThroughWallLootMinRarity = 0;
			ThroughWallLootCategory = 0;
			ThroughWallLootHighlight = true;
			ConfigVersion = 18;
		}
		if (ConfigVersion < 19)
		{
			ConfigVersion = 19;
		}
		if (ConfigVersion < 20)
		{
			ThroughWallBedClaim = false;
			ThroughWallBedAllowUnclaimOwn = false;
			ThroughWallStorageOpen = false;
			ThroughWallStorageQuickGrab = true;
			ThroughWallInteractUseInteractKey = true;
			ThroughWallInteractAcSafe = true;
			ThroughWallInteractLegitReachCap = false;
			ThroughWallInteractRange = 19.1f;
			ThroughWallInteractCone = 18f;
			ThroughWallInteractHighlight = true;
			ThroughWallInteractShowLocked = true;
			ConfigVersion = 20;
		}
		if (ConfigVersion < 21)
		{
			ShowBrandBackdrop = false;
			MenuParticles = false;
			ConfigVersion = 21;
		}
		if (ConfigVersion < 22)
		{
			ThroughWallStorageAllowStructAttempt = true;
			ConfigVersion = 22;
		}
		if (ConfigVersion < 23)
		{
			ThroughWallStorageHoldAutoPeek = true;
			if (ThroughWallInteractRange < 19.8f)
			{
				ThroughWallInteractRange = 19.9f;
			}
			if (ThroughWallInteractCone < 24f)
			{
				ThroughWallInteractCone = 28f;
			}
			ConfigVersion = 23;
		}
		if (ConfigVersion < 24)
		{
			ChamsHairMode = 0;
			MotionBlurMode = 0;
			MotionBlurStrength = 0.68f;
			MotionBlurSamples = 12;
			MotionBlurAdsReduce = true;
			MotionBlurKeepGunCrisp = true;
			PostFxBloomIntensity = 1.35f;
			PostFxBloomThreshold = 0.85f;
			PostFxChromaticAmount = 0.28f;
			PostFxAoIntensity = 0.65f;
			if (ChamsTextureName != null)
			{
				for (int i = 0; i < ChamsTextureName.Length; i++)
				{
					ChamsTextureName[i] = MigrateThemePresetName(ChamsTextureName[i]);
				}
			}
			ConfigVersion = 24;
		}
		if (ConfigVersion < 25)
		{
			StreamProofMode = 0;
			StreamHideMenu = false;
			ConfigVersion = 25;
		}
		if (ConfigVersion < 26)
		{
			EspStyle = Mathf.Clamp(EspStyle, 0, 3);
			BoxStyle = Mathf.Clamp(BoxStyle, 0, 5);
			ConfigVersion = 26;
		}
		if (ConfigVersion < 27)
		{
			AspectRatioEnabled = false;
			AspectRatioMode = 1;
			AspectRatioValue = 1.3333f;
			TreeFxEnabled = false;
			TreeFxMode = 0;
			TreeFxIntensity = 1f;
			TreeFxLeafTint = true;
			TreeFxBranchArcs = true;
			ConfigVersion = 27;
		}
		if (ConfigVersion < 28)
		{
			SkinChangerEnabled = false;
			if (SkinClothItemDefIds == null || SkinClothItemDefIds.Length != 7)
			{
				SkinClothItemDefIds = new int[7];
			}
			if (SkinClothMythicIds == null || SkinClothMythicIds.Length != 7)
			{
				SkinClothMythicIds = new ushort[7];
			}
			if (SkinWeaponBindings == null)
			{
				SkinWeaponBindings = new List<T0051>();
			}
			SkinVehicleItemDefId = 0;
			SkinVehicleMythicId = 0;
			SkinForceStatTrak = false;
			ConfigVersion = 28;
		}
		if (ConfigVersion < 29)
		{
			SkeletonThickness = 2.3f;
			ConfigVersion = 29;
		}
		if (ConfigVersion < 30)
		{
			NpcEsp = PlayerEsp && PlayerIncludeNpcs;
			NpcBox = PlayerBox;
			NpcSkeleton = PlayerSkeleton;
			NpcName = PlayerName;
			NpcHealth = false;
			NpcDistance = PlayerDistance;
			NpcHeadDot = PlayerHeadDot;
			NpcSnapline = PlayerSnapline;
			NpcColorIdx = 4;
			NpcMaxDistance = Mathf.Clamp((PlayerMaxDistance > 1f) ? PlayerMaxDistance : 250f, 20f, 600f);
			PlayerIncludeNpcs = false;
			ConfigVersion = 30;
		}
		if (ConfigVersion < 31)
		{
			IgnoreGroupMembers = true;
			PlayerEspShowRelations = true;
			VanishDetector = true;
			VanishHudAlert = true;
			if (PlayerRelations == null)
			{
				PlayerRelations = new List<T0050>();
			}
			if (string.IsNullOrEmpty(ItemWishlistQuery))
			{
				ItemWishlistQuery = "Charge, Detonator, Metal Scrap, Timberwolf, Filter";
			}
			ItemWishlistRange = 180f;
			ItemWishlistColorIdx = 8;
			AutoPickupRange = 5f;
			ThirdpersonDistance = 2f;
			if ((int)FreeLookKey == 0)
			{
				FreeLookKey = (KeyCode)308;
			}
			ConfigVersion = 31;
		}
		if (ConfigVersion < 32)
		{
			SilentAimPlayers = true;
			SilentAimZombies = false;
			SilentAimPrioritizeMega = false;
			SilentAimAnimals = false;
			ConfigVersion = 32;
		}
	}

	public void ResetSessionFlags()
	{
		Fly = false;
		VehicleFly = false;
		TimeScale = 1f;
		PhotoStudioMode = false;
		TimelapseMode = false;
		FreecamEnabled = false;
	}

	public static CheatConfig Load()
	{
		M0443();
		try
		{
			if (File.Exists(FilePath))
			{
				CheatConfig cheatConfig = JsonUtility.FromJson<CheatConfig>(File.ReadAllText(FilePath));
				if (cheatConfig != null)
				{
					cheatConfig.MigrateConfig(true);
					cheatConfig.ValidateAndClamp();
					cheatConfig.ResetSessionFlags();
					if (cheatConfig.AlwaysStartFeaturesOff)
					{
						cheatConfig.DisableAllFeatures();
					}
					cheatConfig.Save();
					return cheatConfig;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[thojyy.cc] Failed to load config: " + ex.Message));
		}
		CheatConfig cheatConfig2 = new CheatConfig();
		cheatConfig2.ValidateAndClamp();
		cheatConfig2.ResetSessionFlags();
		cheatConfig2.DisableAllFeatures();
		cheatConfig2.Save();
		return cheatConfig2;
	}

	public bool Save()
	{
		try
		{
			if (File.Exists(FilePath))
			{
				try
				{
					File.Copy(FilePath, BackupFilePath, overwrite: true);
				}
				catch
				{
				}
			}
			File.WriteAllText(FilePath, JsonUtility.ToJson((object)this, true));
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[thojyy.cc] Failed to save config: " + ex.Message));
			return false;
		}
	}

	public bool RestoreBackup()
	{
		try
		{
			if (!File.Exists(BackupFilePath))
			{
				return false;
			}
			CheatConfig cheatConfig = JsonUtility.FromJson<CheatConfig>(File.ReadAllText(BackupFilePath));
			if (cheatConfig == null)
			{
				return false;
			}
			cheatConfig.MigrateConfig(false);
			CopyFrom(cheatConfig);
			Fly = false;
			VehicleFly = false;
			PhotoStudioMode = false;
			Save();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public string ExportProfileCode()
	{
		try
		{
			string s = JsonUtility.ToJson((object)this);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			using MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, leaveOpen: true))
			{
				gZipStream.Write(bytes, 0, bytes.Length);
			}
			return GUIUtility.systemCopyBuffer = "THOJYY1:" + Convert.ToBase64String(memoryStream.ToArray());
		}
		catch
		{
			return null;
		}
	}

	public bool ImportProfileCode(out string P_0)
	{
		P_0 = "Clipboard is empty.";
		try
		{
			string text = (GUIUtility.systemCopyBuffer ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string text2 = null;
			if (text.StartsWith("THOJYY1:", StringComparison.OrdinalIgnoreCase))
			{
				using MemoryStream stream = new MemoryStream(Convert.FromBase64String(text.Substring(8).Trim()));
				using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream = new MemoryStream();
				gZipStream.CopyTo(memoryStream);
				text2 = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			else
			{
				if (!text.StartsWith("{"))
				{
					P_0 = "Clipboard does not contain a THOJYY1: share code.";
					return false;
				}
				text2 = text;
			}
			CheatConfig cheatConfig = JsonUtility.FromJson<CheatConfig>(text2);
			if (cheatConfig == null)
			{
				P_0 = "Invalid configuration payload.";
				return false;
			}
			cheatConfig.MigrateConfig(false);
			CopyFrom(cheatConfig);
			Fly = false;
			VehicleFly = false;
			PhotoStudioMode = false;
			Save();
			P_0 = "Imported configuration from clipboard.";
			return true;
		}
		catch (Exception ex)
		{
			P_0 = "Import failed: " + ex.Message;
			return false;
		}
	}

	public void CopyFrom(CheatConfig P_0)
	{
		if (P_0 != null)
		{
			JsonUtility.FromJsonOverwrite(JsonUtility.ToJson((object)P_0), (object)this);
			ValidateAndClamp();
		}
	}

	private static string M0435(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return "Profile";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(P_0.Trim().Length);
		string text = P_0.Trim();
		foreach (char c in text)
		{
			if (c < ' ' || (!char.IsLetterOrDigit(c) && c > '~'))
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < invalidFileNameChars.Length; j++)
			{
				if (invalidFileNameChars[j] == c)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				stringBuilder.Append(c);
			}
		}
		string text2 = stringBuilder.ToString().Trim();
		if (text2.Length == 0)
		{
			text2 = "Profile";
		}
		if (text2.Length > 28)
		{
			text2 = text2.Substring(0, 28).Trim();
		}
		return text2;
	}

	public static List<string> GetProfileNames()
	{
		List<string> list = new List<string>();
		try
		{
			if (!Directory.Exists(ProfilesDir))
			{
				Directory.CreateDirectory(ProfilesDir);
			}
			string[] files = Directory.GetFiles(ProfilesDir, "*.json");
			foreach (string path in files)
			{
				list.Add(Path.GetFileNameWithoutExtension(path));
			}
			list.Sort(StringComparer.OrdinalIgnoreCase);
		}
		catch
		{
		}
		return list;
	}

	private static string M0437(string P_0, out string P_1)
	{
		P_1 = M0435(P_0);
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			string text = P_0.Trim();
			if (text.IndexOf(Path.DirectorySeparatorChar) < 0 && text.IndexOf(Path.AltDirectorySeparatorChar) < 0 && !text.Contains(".."))
			{
				try
				{
					string text2 = Path.Combine(ProfilesDir, text + ".json");
					if (File.Exists(text2))
					{
						P_1 = text;
						return text2;
					}
				}
				catch
				{
				}
			}
		}
		return Path.Combine(ProfilesDir, P_1 + ".json");
	}

	public bool SaveProfile(string P_0, out string P_1)
	{
		string path = M0437(P_0, out P_1);
		try
		{
			if (!Directory.Exists(ProfilesDir))
			{
				Directory.CreateDirectory(ProfilesDir);
			}
			ActiveProfileName = P_1;
			File.WriteAllText(path, JsonUtility.ToJson((object)this, true));
			Save();
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[thojyy.cc] SaveProfile failed: " + ex.Message));
			return false;
		}
	}

	public bool LoadProfile(string P_0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string path = M0437(P_0, out var activeProfileName);
			if (!File.Exists(path))
			{
				return false;
			}
			CheatConfig cheatConfig = JsonUtility.FromJson<CheatConfig>(File.ReadAllText(path));
			if (cheatConfig == null)
			{
				return false;
			}
			cheatConfig.MigrateConfig(false);
			KeyCode menuKey = MenuKey;
			KeyCode panicKey = PanicKey;
			KeyCode streamSafeKey = StreamSafeKey;
			KeyCode obsMirrorKey = ObsMirrorKey;
			bool panicActive = PanicActive;
			bool autoProfileSwitch = AutoProfileSwitch;
			string autoSpProfile = AutoSpProfile;
			string autoMpProfile = AutoMpProfile;
			CopyFrom(cheatConfig);
			Fly = false;
			VehicleFly = false;
			PhotoStudioMode = false;
			PanicActive = panicActive;
			if ((int)MenuKey == 0)
			{
				MenuKey = (KeyCode)(((int)menuKey == 0) ? 283 : ((int)menuKey));
			}
			if ((int)PanicKey == 0 && (int)panicKey != 0)
			{
				PanicKey = panicKey;
			}
			if ((int)StreamSafeKey == 0 && (int)streamSafeKey != 0)
			{
				StreamSafeKey = streamSafeKey;
			}
			if ((int)ObsMirrorKey == 0 && (int)obsMirrorKey != 0)
			{
				ObsMirrorKey = obsMirrorKey;
			}
			AutoProfileSwitch = autoProfileSwitch || cheatConfig.AutoProfileSwitch;
			if (!string.IsNullOrEmpty(autoSpProfile))
			{
				AutoSpProfile = autoSpProfile;
			}
			if (!string.IsNullOrEmpty(autoMpProfile))
			{
				AutoMpProfile = autoMpProfile;
			}
			ActiveProfileName = activeProfileName;
			Save();
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogWarning((object)("[thojyy.cc] LoadProfile failed: " + ex.Message));
			return false;
		}
	}

	public static bool DeleteProfile(string P_0)
	{
		try
		{
			string path = M0437(P_0, out var _);
			if (!File.Exists(path))
			{
				return false;
			}
			File.Delete(path);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static CheatConfig M0441()
	{
		CheatConfig cheatConfig = new CheatConfig();
		cheatConfig.ActiveProfileName = "Legit Visuals";
		cheatConfig.AccentIndex = 3;
		cheatConfig.PlayerEsp = true;
		cheatConfig.PlayerBox = true;
		cheatConfig.PlayerName = true;
		cheatConfig.PlayerDistance = true;
		cheatConfig.PlayerHealth = true;
		cheatConfig.EspMaster = true;
		cheatConfig.HitSoundEnabled = true;
		cheatConfig.KillSoundEnabled = true;
		cheatConfig.KillfeedHud = true;
		cheatConfig.NoRecoil = false;
		cheatConfig.RecoilControlPercent = 45f;
		cheatConfig.SilentAim = false;
		cheatConfig.GodMode = false;
		cheatConfig.ValidateAndClamp();
		return cheatConfig;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void M0442()
	{
		try
		{
			if (!Directory.Exists(ProfilesDir))
			{
				Directory.CreateDirectory(ProfilesDir);
			}
			string path = Path.Combine(ProfilesDir, "Legit Visuals.json");
			if (!File.Exists(path))
			{
				File.WriteAllText(path, JsonUtility.ToJson((object)M0441(), true));
			}
		}
		catch
		{
		}
	}

	private static void M0443()
	{
		try
		{
			if (!Directory.Exists(ProfilesDir) || Directory.GetFiles(ProfilesDir, "*.json").Length == 0)
			{
				Directory.CreateDirectory(ProfilesDir);
				CheatConfig cheatConfig = new CheatConfig
				{
					ActiveProfileName = "Default"
				};
				cheatConfig.ValidateAndClamp();
				File.WriteAllText(Path.Combine(ProfilesDir, "Default.json"), JsonUtility.ToJson((object)cheatConfig, true));
				File.WriteAllText(Path.Combine(ProfilesDir, "Legit Visuals.json"), JsonUtility.ToJson((object)M0441(), true));
				CheatConfig cheatConfig2 = new CheatConfig
				{
					ActiveProfileName = "Cyber Visuals",
					AccentIndex = 2,
					CustomSkybox = true,
					SkyboxName = "CyberCyan",
					SkyboxExposure = 1.15f,
					NoFog = true,
					ZombieSkeleton = true,
					OutOfFovArrows = true,
					TargetHud = true,
					CompanionPet = true,
					ParticleAura = true
				};
				cheatConfig2.ValidateAndClamp();
				cheatConfig2.ChamsEnabled[0] = true;
				cheatConfig2.ChamsMode[0] = 7;
				cheatConfig2.ChamsTextureName[0] = "ObsidianKintsugi24K";
				cheatConfig2.ChamsEnabled[1] = true;
				cheatConfig2.ChamsMode[1] = 6;
				cheatConfig2.ChamsTextureName[1] = "ForgedCarbonGoldLeaf";
				cheatConfig2.ChamsEnabled[2] = true;
				cheatConfig2.ChamsMode[2] = 6;
				cheatConfig2.ChamsTextureName[2] = "PrintstreamIridescent";
				File.WriteAllText(Path.Combine(ProfilesDir, "Cyber Visuals.json"), JsonUtility.ToJson((object)cheatConfig2, true));
				CheatConfig cheatConfig3 = new CheatConfig
				{
					ActiveProfileName = "Sandbox Architect",
					AccentIndex = 3,
					GodMode = true,
					InfiniteStamina = true,
					BuildAnywhere = true,
					InfiniteBuildItems = true,
					GrapplingHook = true,
					WallClimb = true,
					JesusMode = true,
					AirJump = true,
					Fullbright = true,
					NoFog = true
				};
				cheatConfig3.ValidateAndClamp();
				File.WriteAllText(Path.Combine(ProfilesDir, "Sandbox Architect.json"), JsonUtility.ToJson((object)cheatConfig3, true));
				CheatConfig cheatConfig4 = new CheatConfig
				{
					ActiveProfileName = "Silent Hunter",
					AccentIndex = 5,
					SilentAim = true,
					SilentAimFov = 180f,
					SilentAimBone = 0,
					SilentAimHeadshotRate = 100f,
					SilentAimHitChance = 100f,
					SilentAimSpreadless = true,
					NoRecoil = true,
					NoSpread = true,
					InfiniteAmmo = true,
					BulletTracers = true,
					Hitmarkers = true,
					DamagePopups = true,
					HitSoundEnabled = true,
					KillSoundEnabled = true,
					KillEffectEnabled = true
				};
				cheatConfig4.ValidateAndClamp();
				cheatConfig4.ChamsEnabled[0] = true;
				cheatConfig4.ChamsMode[0] = 8;
				cheatConfig4.ChamsEnabled[2] = true;
				cheatConfig4.ChamsMode[2] = 9;
				cheatConfig4.ChamsTextureName[2] = "RoninCrimsonSilk";
				cheatConfig4.ChamsFxOverlayName[2] = "FX_LightningArcs";
				File.WriteAllText(Path.Combine(ProfilesDir, "Silent Hunter.json"), JsonUtility.ToJson((object)cheatConfig4, true));
			}
		}
		catch
		{
		}
	}

	public bool HasDuplicateHotkeys()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)MenuKey == 0)
		{
			return false;
		}
		T0052 t = default;
		t.F0320 = false;
		t.F0319 = MenuKey;
		M0467(ref MasterToggleKey, ref t);
		M0467(ref EspMasterKey, ref t);
		M0467(ref ZombieEspKey, ref t);
		M0467(ref ItemEspKey, ref t);
		M0467(ref VehicleEspKey, ref t);
		M0467(ref BarricadeEspKey, ref t);
		M0467(ref RadarKey, ref t);
		M0467(ref ChamsMasterKey, ref t);
		M0467(ref SkyboxKey, ref t);
		M0467(ref FullbrightKey, ref t);
		M0467(ref BuildAnywhereKey, ref t);
		M0467(ref InfiniteAmmoKey, ref t);
		M0467(ref NoRecoilKey, ref t);
		M0467(ref RapidFireKey, ref t);
		M0467(ref ExplosiveBulletsKey, ref t);
		M0467(ref OneHitKillKey, ref t);
		M0467(ref SilentAimKey, ref t);
		M0467(ref AimAssistKey, ref t);
		M0467(ref TriggerbotKey, ref t);
		M0467(ref SilentAimLockKey, ref t);
		M0467(ref FreezeZombiesKey, ref t);
		M0467(ref KillNearbyZombiesKey, ref t);
		M0467(ref GodModeKey, ref t);
		M0467(ref HealKey, ref t);
		M0467(ref FlyKey, ref t);
		M0467(ref AirJumpKey, ref t);
		M0467(ref GrappleKey, ref t);
		M0467(ref JesusKey, ref t);
		M0467(ref NightvisionKey, ref t);
		M0467(ref ThirdPersonKey, ref t);
		M0467(ref FreeLookKey, ref t);
		M0467(ref AutoPickupKey, ref t);
		M0467(ref ZoomKey, ref t);
		M0467(ref MotionBlurKey, ref t);
		M0467(ref SlowMoKey, ref t);
		M0467(ref FreecamKey, ref t);
		M0467(ref ThroughWallLootKey, ref t);
		M0467(ref ThroughWallInteractKey, ref t);
		M0467(ref TeleportCrosshairKey, ref t);
		M0467(ref TeleportMarkerKey, ref t);
		M0467(ref VehicleGodKey, ref t);
		M0467(ref VehicleBoostKey, ref t);
		M0467(ref VehicleJumpKey, ref t);
		M0467(ref VehicleFlyKey, ref t);
		M0467(ref UnlockVehicleKey, ref t);
		M0467(ref InspectWeaponKey, ref t);
		M0467(ref PhotoStudioKey, ref t);
		M0467(ref PhotoCaptureKey, ref t);
		M0467(ref CleanScreenKey, ref t);
		M0467(ref PanicKey, ref t);
		M0467(ref StreamSafeKey, ref t);
		M0467(ref ObsMirrorKey, ref t);
		M0467(ref AntiSpyKey, ref t);
		M0467(ref CrosshairRemoverKey, ref t);
		return t.F0320;
	}

	public bool AnyEspEnabled()
	{
		if (!PlayerEsp && !NpcEsp && !ZombieEsp && !BedEsp && !FlagEsp && !StorageEsp && !SentryEsp && !AnimalEsp && !ItemEsp && !VehicleEsp && !BarricadeEsp && !AirdropEsp && !LocationEsp && !ResourceEsp && !FarmEsp && !SoundEsp && !ZombieVisionCone)
		{
			return PlayerVisionCone;
		}
		return true;
	}

	public bool AnyChamsEnabled()
	{
		if (ChamsEnabled != null)
		{
			for (int i = 0; i < ChamsEnabled.Length; i++)
			{
				if (ChamsEnabled[i])
				{
					return true;
				}
			}
		}
		if (!ChamsReactiveKillGlow && !ChamsPerAttachment && !CelToonGlobalOutline)
		{
			return ChromeReflectionProbe;
		}
		return true;
	}

	public bool AnyRemoverEnabled()
	{
		if (!RemGrass && !RemTrees && !RemTreeLeavesOnly && !RemRocks && !RemBuildingsLarge && !RemObjectsMedium && !RemPropsSmall && !RemDecals && !RemRubble && !RemBarricades && !RemWater && !RemCloudsAndLights && !RemCustomDistance)
		{
			return RemPotatoQuality;
		}
		return true;
	}

	public bool AnyWorldColorEnabled()
	{
		if (WorldColEnabled != null)
		{
			for (int i = 0; i < WorldColEnabled.Length; i++)
			{
				if (WorldColEnabled[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool AnyPostFxEnabled()
	{
		if (ScreenPostFxMode == 0 && !ColorGradingEnabled && !(GradingVignette > 0.01f) && !MotionBlurEnabled && !PostFxBloom && !PostFxChromatic)
		{
			return PostFxAmbientOcclusion;
		}
		return true;
	}

	public void SyncEspMaster()
	{
		EspMaster = AnyEspEnabled();
	}

	public void SyncChamsMaster()
	{
		ChamsMaster = AnyChamsEnabled();
	}

	public void SyncRemoverMaster()
	{
		RemoverMaster = AnyRemoverEnabled();
	}

	public void SyncWorldColorizer()
	{
		WorldColorizerEnabled = AnyWorldColorEnabled();
	}

	public void ClearRemoverFlags()
	{
		RemGrass = false;
		RemTrees = false;
		RemTreeLeavesOnly = false;
		RemRocks = false;
		RemBuildingsLarge = false;
		RemObjectsMedium = false;
		RemPropsSmall = false;
		RemDecals = false;
		RemRubble = false;
		RemBarricades = false;
		RemWater = false;
		RemCloudsAndLights = false;
		RemCustomDistance = false;
		RemPotatoQuality = false;
		RemoverMaster = false;
	}

	public void ClearAllHotkeys()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		MenuKey = (KeyCode)283;
		MasterToggleKey = (KeyCode)0;
		PanicKey = (KeyCode)0;
		StreamSafeKey = (KeyCode)0;
		ObsMirrorKey = (KeyCode)0;
		AntiSpyKey = (KeyCode)0;
		EspMasterKey = (KeyCode)0;
		ZombieEspKey = (KeyCode)0;
		ItemEspKey = (KeyCode)0;
		VehicleEspKey = (KeyCode)0;
		BarricadeEspKey = (KeyCode)0;
		RadarKey = (KeyCode)0;
		ChamsMasterKey = (KeyCode)0;
		SkyboxKey = (KeyCode)0;
		FullbrightKey = (KeyCode)0;
		BuildAnywhereKey = (KeyCode)0;
		InfiniteAmmoKey = (KeyCode)0;
		NoRecoilKey = (KeyCode)0;
		RapidFireKey = (KeyCode)0;
		ExplosiveBulletsKey = (KeyCode)0;
		OneHitKillKey = (KeyCode)0;
		SilentAimKey = (KeyCode)0;
		AimAssistKey = (KeyCode)0;
		TriggerbotKey = (KeyCode)0;
		SilentAimLockKey = (KeyCode)0;
		FreezeZombiesKey = (KeyCode)0;
		KillNearbyZombiesKey = (KeyCode)0;
		GodModeKey = (KeyCode)0;
		HealKey = (KeyCode)0;
		FlyKey = (KeyCode)0;
		AirJumpKey = (KeyCode)0;
		GrappleKey = (KeyCode)0;
		JesusKey = (KeyCode)0;
		NightvisionKey = (KeyCode)0;
		ThirdPersonKey = (KeyCode)0;
		FreeLookKey = (KeyCode)308;
		AutoPickupKey = (KeyCode)0;
		ZoomKey = (KeyCode)0;
		MotionBlurKey = (KeyCode)0;
		SlowMoKey = (KeyCode)0;
		FreecamKey = (KeyCode)0;
		ThroughWallLootKey = (KeyCode)0;
		ThroughWallInteractKey = (KeyCode)0;
		TeleportCrosshairKey = (KeyCode)0;
		TeleportMarkerKey = (KeyCode)0;
		VehicleGodKey = (KeyCode)0;
		VehicleBoostKey = (KeyCode)0;
		VehicleJumpKey = (KeyCode)0;
		VehicleFlyKey = (KeyCode)0;
		UnlockVehicleKey = (KeyCode)0;
		InspectWeaponKey = (KeyCode)0;
		PhotoStudioKey = (KeyCode)0;
		PhotoCaptureKey = (KeyCode)0;
		CleanScreenKey = (KeyCode)0;
		CrosshairRemoverKey = (KeyCode)0;
	}

	internal void MigrateBarricadeEsp(bool P_0)
	{
		if (BarricadeEsp)
		{
			if (P_0 || (!BedEsp && !FlagEsp && !StorageEsp && !SentryEsp))
			{
				BedEsp = BarricadeShowBeds;
				FlagEsp = BarricadeShowClaims;
				StorageEsp = BarricadeShowStorage;
				SentryEsp = BarricadeShowSentries || BarricadeShowGenerators;
			}
			BarricadeEsp = false;
		}
	}

	public void ValidateAndClamp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)MenuKey == 0)
		{
			MenuKey = (KeyCode)283;
		}
		HasDuplicateHotkeys();
		ThemePreset = Mathf.Clamp(ThemePreset, 0, 3);
		AccentIndex = Mathf.Clamp(AccentIndex, 0, 5);
		MenuStyle = Mathf.Clamp(MenuStyle, 0, 2);
		StreamProofMode = Mathf.Clamp(StreamProofMode, 0, 1);
		MenuScale = Mathf.Clamp((MenuScale < 0.2f) ? 1f : MenuScale, 0.85f, 1.35f);
		AntiSpyMode = Mathf.Clamp(AntiSpyMode, 0, 3);
		AntiSpyAdminProximity = Mathf.Clamp((float.IsNaN(AntiSpyAdminProximity) || float.IsInfinity(AntiSpyAdminProximity)) ? 160f : AntiSpyAdminProximity, 0f, 500f);
		if (string.IsNullOrEmpty(AntiSpyCustomHex))
		{
			AntiSpyCustomHex = "#0B0D14";
		}
		MenuBlurStrength = Mathf.Clamp((MenuBlurStrength < 0.05f) ? 1f : MenuBlurStrength, 0.25f, 1.6f);
		BrandBackdropOpacity = Mathf.Clamp((BrandBackdropOpacity < 0.05f) ? 0.65f : BrandBackdropOpacity, 0.15f, 1.5f);
		NotificationCorner = Mathf.Clamp(NotificationCorner, 0, 3);
		NotificationDuration = Mathf.Clamp((NotificationDuration < 0.3f) ? 2.6f : NotificationDuration, 1.2f, 6f);
		HudArrayListCorner = Mathf.Clamp(HudArrayListCorner, 0, 1);
		HudArrayListColorMode = Mathf.Clamp(HudArrayListColorMode, 0, 2);
		HudSpotifyCorner = Mathf.Clamp(HudSpotifyCorner, 0, 3);
		EspPreviewModel = Mathf.Clamp(EspPreviewModel, 0, 2);
		ChamsPreviewModel = Mathf.Clamp(ChamsPreviewModel, 0, 6);
		PreviewUse3DOrbit = false;
		ChamsPreviewWallSplit = Mathf.Clamp((ChamsPreviewWallSplit <= 0.05f) ? 0.54f : ChamsPreviewWallSplit, 0.18f, 0.82f);
		if (string.IsNullOrEmpty(CustomSkyZenithHex))
		{
			CustomSkyZenithHex = "#1B1038";
		}
		if (string.IsNullOrEmpty(CustomSkyHorizonHex))
		{
			CustomSkyHorizonHex = "#7C3AED";
		}
		EnsureArraySize(ref WorldColEnabled, 10, null);
		EnsureArraySize(ref WorldColHex, 10, new string[10] { "#FF6FAE", "#5C3A28", "#34D399", "#4ADE80", "#64748B", "#94A3B8", "#1E293B", "#A78BFA", "#06B6D4", "#8B5CF6" });
		EnsureArraySize(ref WorldColIntensity, 10, new float[10] { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f });
		for (int i = 0; i < 10; i++)
		{
			if (string.IsNullOrEmpty(WorldColHex[i]))
			{
				WorldColHex[i] = "#8B5CF6";
			}
			WorldColIntensity[i] = Mathf.Clamp((WorldColIntensity[i] <= 0.01f) ? 1f : WorldColIntensity[i], 0.15f, 2f);
		}
		RemObjectDrawDist = Mathf.Clamp((RemObjectDrawDist <= 0.05f) ? 1f : RemObjectDrawDist, 0.1f, 1.5f);
		RemTreeDrawDist = Mathf.Clamp((RemTreeDrawDist <= 0.05f) ? 1f : RemTreeDrawDist, 0.1f, 1.5f);
		SilentAimPriority = Mathf.Clamp(SilentAimPriority, 0, 4);
		MenuOpacity = Mathf.Clamp((MenuOpacity < 0.2f) ? 0.88f : MenuOpacity, 0.68f, 0.98f);
		UiLogoIndex = Mathf.Clamp(UiLogoIndex, 0, 19);
		UiLogoTintMode = Mathf.Clamp(UiLogoTintMode, 0, 2);
		WatermarkCorner = Mathf.Clamp(WatermarkCorner, 0, 3);
		WatermarkStyle = Mathf.Clamp(WatermarkStyle, 0, 2);
		if (string.IsNullOrEmpty(WatermarkUser))
		{
			WatermarkUser = "User";
		}
		if (string.IsNullOrEmpty(WatermarkStatus))
		{
			WatermarkStatus = "Dev testing";
		}
		BoxStyle = Mathf.Clamp(BoxStyle, 0, 5);
		EspStyle = Mathf.Clamp(EspStyle, 0, 3);
		SkeletonThickness = Mathf.Clamp((SkeletonThickness < 0.5f) ? 2.3f : SkeletonThickness, 1.2f, 4.2f);
		SnaplineStyle = Mathf.Clamp(SnaplineStyle, 0, 4);
		SnaplineOrigin = Mathf.Clamp(SnaplineOrigin, 0, 2);
		EspColorMode = Mathf.Clamp(EspColorMode, 0, 2);
		PlayerColorIdx = Mathf.Clamp(PlayerColorIdx, 0, 12);
		ZombieColorIdx = Mathf.Clamp(ZombieColorIdx, 0, 12);
		NpcColorIdx = Mathf.Clamp(NpcColorIdx, 0, 12);
		BedColorIdx = Mathf.Clamp(BedColorIdx, 0, 12);
		FlagColorIdx = Mathf.Clamp(FlagColorIdx, 0, 12);
		StorageColorIdx = Mathf.Clamp(StorageColorIdx, 0, 12);
		SentryColorIdx = Mathf.Clamp(SentryColorIdx, 0, 12);
		VehicleColorIdx = Mathf.Clamp(VehicleColorIdx, 0, 12);
		AnimalColorIdx = Mathf.Clamp(AnimalColorIdx, 0, 12);
		if (PlayerMaxDistance <= 1f)
		{
			PlayerMaxDistance = 400f;
		}
		if (NpcMaxDistance <= 1f)
		{
			NpcMaxDistance = 250f;
		}
		if (BedMaxDistance <= 1f)
		{
			BedMaxDistance = 250f;
		}
		if (FlagMaxDistance <= 1f)
		{
			FlagMaxDistance = 300f;
		}
		if (StorageMaxDistance <= 1f)
		{
			StorageMaxDistance = 200f;
		}
		if (SentryMaxDistance <= 1f)
		{
			SentryMaxDistance = 250f;
		}
		PlayerMaxDistance = Mathf.Clamp(PlayerMaxDistance, 20f, 1500f);
		NpcMaxDistance = Mathf.Clamp(NpcMaxDistance, 20f, 1000f);
		BedMaxDistance = Mathf.Clamp(BedMaxDistance, 15f, 1000f);
		FlagMaxDistance = Mathf.Clamp(FlagMaxDistance, 15f, 1000f);
		StorageMaxDistance = Mathf.Clamp(StorageMaxDistance, 15f, 1000f);
		SentryMaxDistance = Mathf.Clamp(SentryMaxDistance, 15f, 1000f);
		MigrateBarricadeEsp(false);
		if (AnyEspEnabled())
		{
			EspMaster = true;
		}
		if (AnyChamsEnabled())
		{
			ChamsMaster = true;
		}
		if (AnyRemoverEnabled())
		{
			RemoverMaster = true;
		}
		if (AnyWorldColorEnabled())
		{
			WorldColorizerEnabled = true;
		}
		ZombieMaxDistance = Mathf.Clamp((ZombieMaxDistance <= 1f) ? 180f : ZombieMaxDistance, 20f, 800f);
		AnimalMaxDistance = Mathf.Clamp((AnimalMaxDistance <= 1f) ? 180f : AnimalMaxDistance, 20f, 800f);
		ItemMaxDistance = Mathf.Clamp((ItemMaxDistance <= 1f) ? 60f : ItemMaxDistance, 10f, 350f);
		VehicleMaxDistance = Mathf.Clamp((VehicleMaxDistance <= 1f) ? 500f : VehicleMaxDistance, 50f, 1500f);
		FarmMaxDistance = Mathf.Clamp((FarmMaxDistance <= 1f) ? 120f : FarmMaxDistance, 15f, 600f);
		SoundEspRange = Mathf.Clamp((SoundEspRange < 10f) ? 75f : SoundEspRange, 10f, 250f);
		SoundEspDuration = Mathf.Clamp((SoundEspDuration < 0.2f) ? 2.6f : SoundEspDuration, 0.5f, 8f);
		VisionConeRange = Mathf.Clamp((VisionConeRange < 4f) ? 24f : VisionConeRange, 5f, 80f);
		VisionConeAngle = Mathf.Clamp((VisionConeAngle < 10f) ? 72f : VisionConeAngle, 15f, 140f);
		BulletImpactDuration = Mathf.Clamp((BulletImpactDuration < 0.5f) ? 8f : BulletImpactDuration, 1f, 30f);
		SniperPipZoom = Mathf.Clamp((SniperPipZoom < 1.2f) ? 4f : SniperPipZoom, 1.5f, 12f);
		SniperPipSize = Mathf.Clamp((SniperPipSize < 80) ? 210 : SniperPipSize, 120, 360);
		WaterColorIdx = Mathf.Clamp(WaterColorIdx, 0, 12);
		WaterReflectionColorIdx = Mathf.Clamp(WaterReflectionColorIdx, 0, 12);
		WaterClarityAlpha = Mathf.Clamp(WaterClarityAlpha, 0.05f, 1f);
		WaterSpecularBoost = Mathf.Clamp(WaterSpecularBoost, 0f, 3f);
		WaterFoamScale = Mathf.Clamp(WaterFoamScale, 0f, 3f);
		ViewmodelX = Mathf.Clamp(ViewmodelX, -0.45f, 0.45f);
		ViewmodelY = Mathf.Clamp(ViewmodelY, -0.45f, 0.45f);
		ViewmodelZ = Mathf.Clamp(ViewmodelZ, -0.45f, 0.55f);
		ViewmodelRoll = Mathf.Clamp(ViewmodelRoll, -45f, 45f);
		ViewmodelFov = Mathf.Clamp((ViewmodelFov < 20f || float.IsNaN(ViewmodelFov) || float.IsInfinity(ViewmodelFov)) ? 60f : ViewmodelFov, 35f, 100f);
		CustomFov = Mathf.Clamp((CustomFov < 30f || float.IsNaN(CustomFov) || float.IsInfinity(CustomFov)) ? 90f : CustomFov, 50f, 110f);
		ZoomFov = Mathf.Clamp((ZoomFov < 4f || float.IsNaN(ZoomFov) || float.IsInfinity(ZoomFov)) ? 20f : ZoomFov, 8f, 75f);
		CharacterScale = Mathf.Clamp((CharacterScale < 0.2f || float.IsNaN(CharacterScale) || float.IsInfinity(CharacterScale)) ? 1f : CharacterScale, 0.5f, 2.5f);
		ChinaHatStyle = Mathf.Clamp(ChinaHatStyle, 0, 11);
		ChinaHatColorIdx = Mathf.Clamp(ChinaHatColorIdx, 0, 12);
		ChinaHatScale = Mathf.Clamp((ChinaHatScale < 0.2f) ? 1f : ChinaHatScale, 0.5f, 1.8f);
		ChinaHatHeightOffset = Mathf.Clamp(ChinaHatHeightOffset, -0.3f, 0.4f);
		ChinaHatSpinSpeed = Mathf.Clamp(ChinaHatSpinSpeed, 0f, 3f);
		TargetHudPosition = Mathf.Clamp(TargetHudPosition, 0, 2);
		if (FireRateMultiplier < 1f)
		{
			FireRateMultiplier = 2.5f;
		}
		if (ExplosionRadius < 1f)
		{
			ExplosionRadius = 6f;
		}
		if (GrappleRange < 20f)
		{
			GrappleRange = 160f;
		}
		if (GrappleSpeed < 10f)
		{
			GrappleSpeed = 42f;
		}
		if (WallClimbSpeed < 2f)
		{
			WallClimbSpeed = 10f;
		}
		if (BuildAirDistance < 2f)
		{
			BuildAirDistance = 7.5f;
		}
		if (SkyboxExposure < 0.1f)
		{
			SkyboxExposure = 1.05f;
		}
		if (OutOfFovRange < 15f)
		{
			OutOfFovRange = 65f;
		}
		if (OutOfFovRadius < 60f)
		{
			OutOfFovRadius = 135f;
		}
		if (TargetHudRange < 20f)
		{
			TargetHudRange = 180f;
		}
		if (string.IsNullOrEmpty(SkyboxName))
		{
			SkyboxName = "Aurora";
		}
		if (string.IsNullOrEmpty(ActiveProfileName))
		{
			ActiveProfileName = "Default";
		}
		if (string.IsNullOrEmpty(AutoSpProfile))
		{
			AutoSpProfile = "Default";
		}
		if (string.IsNullOrEmpty(AutoMpProfile))
		{
			AutoMpProfile = "Legit Visuals";
		}
		RecoilControlPercent = Mathf.Clamp((float.IsNaN(RecoilControlPercent) || float.IsInfinity(RecoilControlPercent)) ? 100f : RecoilControlPercent, 0f, 100f);
		AdsSensitivityMultiplier = Mathf.Clamp((AdsSensitivityMultiplier < 0.05f || float.IsNaN(AdsSensitivityMultiplier) || float.IsInfinity(AdsSensitivityMultiplier)) ? 1f : AdsSensitivityMultiplier, 0.2f, 2.5f);
		SilentAimFov = Mathf.Clamp((SilentAimFov < 15f) ? 140f : SilentAimFov, 15f, 650f);
		SilentAimHeadshotRate = Mathf.Clamp(SilentAimHeadshotRate, 0f, 100f);
		SilentAimHitChance = Mathf.Clamp((SilentAimHitChance <= 0f) ? 100f : SilentAimHitChance, 1f, 100f);
		SilentAimMaxDistance = Mathf.Clamp((SilentAimMaxDistance < 20f) ? 220f : SilentAimMaxDistance, 20f, 500f);
		AimAssistGate = Mathf.Clamp(AimAssistGate, 0, 2);
		AimAssistFov = Mathf.Clamp((AimAssistFov < 15f) ? 95f : AimAssistFov, 15f, 350f);
		AimAssistSmoothing = Mathf.Clamp((AimAssistSmoothing < 1f) ? 6.5f : AimAssistSmoothing, 1.5f, 20f);
		AimAssistBone = Mathf.Clamp(AimAssistBone, 0, 1);
		TriggerbotDelayMs = Mathf.Clamp((TriggerbotDelayMs < 0f) ? 35f : TriggerbotDelayMs, 0f, 300f);
		WallbangThickness = Mathf.Clamp((WallbangThickness < 0.5f) ? 4.5f : WallbangThickness, 1f, 18f);
		MeleeReachMeters = Mathf.Clamp((MeleeReachMeters < 1.5f) ? 6.5f : MeleeReachMeters, 2.5f, 16f);
		MeleeAuraRadius = Mathf.Clamp((MeleeAuraRadius < 1.5f) ? 5.5f : MeleeAuraRadius, 2.5f, 14f);
		HitboxScale = Mathf.Clamp((HitboxScale < 1f) ? 1.75f : HitboxScale, 1f, 4f);
		BulletTracerStyle = Mathf.Clamp(BulletTracerStyle, 0, 6);
		BulletTracerDuration = Mathf.Clamp((BulletTracerDuration < 0.1f) ? 0.85f : BulletTracerDuration, 0.15f, 3f);
		BulletTracerWidth = Mathf.Clamp((BulletTracerWidth < 0.005f) ? 0.045f : BulletTracerWidth, 0.01f, 0.18f);
		SilentAimBone = Mathf.Clamp(SilentAimBone, 0, 2);
		SilentAimPriority = Mathf.Clamp(SilentAimPriority, 0, 4);
		WorldGravityScale = Mathf.Clamp(WorldGravityScale, -0.5f, 2.5f);
		TimeScale = Mathf.Clamp((TimeScale <= 0.01f) ? 1f : TimeScale, 0.1f, 4f);
		StrikeRadius = Mathf.Clamp((StrikeRadius < 4f) ? 18f : StrikeRadius, 4f, 60f);
		HitSoundIndex = Mathf.Max(0, HitSoundIndex);
		KillSoundIndex = Mathf.Max(0, KillSoundIndex);
		HitSoundVolume = Mathf.Clamp((HitSoundVolume <= 0.01f) ? 0.85f : HitSoundVolume, 0.05f, 2f);
		KillSoundVolume = Mathf.Clamp((KillSoundVolume <= 0.01f) ? 1f : KillSoundVolume, 0.05f, 2f);
		HitSoundPitch = Mathf.Clamp((HitSoundPitch <= 0.05f) ? 1f : HitSoundPitch, 0.5f, 2f);
		KillSoundPitch = Mathf.Clamp((KillSoundPitch <= 0.05f) ? 1f : KillSoundPitch, 0.5f, 2f);
		HitEffectStyle = Mathf.Clamp(HitEffectStyle, 0, 4);
		KillEffectStyle = Mathf.Clamp(KillEffectStyle, 0, 5);
		HitEffectColorIdx = Mathf.Clamp(HitEffectColorIdx, 0, 12);
		KillEffectColorIdx = Mathf.Clamp(KillEffectColorIdx, 0, 12);
		DissolveColorIdx = Mathf.Clamp(DissolveColorIdx, 0, 12);
		DissolveSpeed = Mathf.Clamp((DissolveSpeed < 0.2f) ? 1f : DissolveSpeed, 0.3f, 3f);
		AnnouncerVolume = Mathf.Clamp((AnnouncerVolume <= 0.01f) ? 0.9f : AnnouncerVolume, 0.05f, 2f);
		HitlogMaxEntries = Mathf.Clamp((HitlogMaxEntries < 2) ? 8 : HitlogMaxEntries, 3, 14);
		BulletTracerColorIdx = Mathf.Clamp(BulletTracerColorIdx, 0, 12);
		PetStyle = Mathf.Clamp(PetStyle, 0, 9);
		PetBehavior = Mathf.Clamp(PetBehavior, 0, 3);
		PetColorIdx = Mathf.Clamp(PetColorIdx, 0, 12);
		PetScale = Mathf.Clamp((PetScale < 0.2f) ? 1f : PetScale, 0.5f, 2.2f);
		PetDistance = Mathf.Clamp((PetDistance < 0.2f) ? 1f : PetDistance, 0.4f, 2.5f);
		if (string.IsNullOrEmpty(PetName))
		{
			PetName = "thojyy";
		}
		ParticleAuraStyle = Mathf.Clamp(ParticleAuraStyle, 0, 5);
		ParticleAuraColorIdx = Mathf.Clamp(ParticleAuraColorIdx, 0, 12);
		ParticleAuraDensity = Mathf.Clamp((ParticleAuraDensity < 0.1f) ? 1f : ParticleAuraDensity, 0.3f, 3f);
		ParticleAuraRadius = Mathf.Clamp((ParticleAuraRadius < 0.5f) ? 2.6f : ParticleAuraRadius, 1f, 6f);
		GhostTrailColorIdx = Mathf.Clamp(GhostTrailColorIdx, 0, 12);
		GhostTrailInterval = Mathf.Clamp((GhostTrailInterval < 0.02f) ? 0.08f : GhostTrailInterval, 0.03f, 0.35f);
		GhostTrailLifetime = Mathf.Clamp((GhostTrailLifetime < 0.1f) ? 0.45f : GhostTrailLifetime, 0.15f, 1.5f);
		WingsStyle = Mathf.Clamp(WingsStyle, 0, 7);
		WingsColorIdx = Mathf.Clamp(WingsColorIdx, 0, 12);
		WingsScale = Mathf.Clamp((WingsScale < 0.2f) ? 1f : WingsScale, 0.4f, 2.2f);
		WingsFlapSpeed = Mathf.Clamp((WingsFlapSpeed < 0.1f) ? 1f : WingsFlapSpeed, 0.2f, 2.5f);
		WingsHeightOffset = Mathf.Clamp(WingsHeightOffset, -0.2f, 0.25f);
		WingsBackOffset = Mathf.Clamp(WingsBackOffset, -0.15f, 0.25f);
		FootprintStyle = Mathf.Clamp(FootprintStyle, 0, 3);
		FootprintColorIdx = Mathf.Clamp(FootprintColorIdx, 0, 12);
		WeaponCharmStyle = Mathf.Clamp(WeaponCharmStyle, 0, 4);
		WeaponCharmColorIdx = Mathf.Clamp(WeaponCharmColorIdx, 0, 12);
		StatTrakColorIdx = Mathf.Clamp(StatTrakColorIdx, 0, 12);
		MuzzleFlashStyle = Mathf.Clamp(MuzzleFlashStyle, 0, 4);
		MuzzleFlashColorIdx = Mathf.Clamp(MuzzleFlashColorIdx, 0, 12);
		if (string.IsNullOrEmpty(CustomAccentHex))
		{
			CustomAccentHex = "#8B5CF6";
		}
		if (string.IsNullOrEmpty(CustomSwatchHex))
		{
			CustomSwatchHex = "#A855F7";
		}
		SkyboxTintIdx = Mathf.Clamp(SkyboxTintIdx, 0, 12);
		WorldAmbientColorIdx = Mathf.Clamp(WorldAmbientColorIdx, 0, 12);
		WorldSunColorIdx = Mathf.Clamp(WorldSunColorIdx, 0, 12);
		CustomFogColorIdx = Mathf.Clamp(CustomFogColorIdx, 0, 12);
		MeteorInterval = Mathf.Clamp((MeteorInterval < 2f) ? 14f : MeteorInterval, 3f, 60f);
		if (string.IsNullOrEmpty(PanoramaName))
		{
			PanoramaName = "ProceduralNebula";
		}
		PanoramaExposure = Mathf.Clamp((PanoramaExposure < 0.1f) ? 1.05f : PanoramaExposure, 0.2f, 2.5f);
		CelestialMode = Mathf.Clamp(CelestialMode, 0, 3);
		CelestialScale = Mathf.Clamp((CelestialScale < 0.2f) ? 1f : CelestialScale, 0.4f, 3f);
		CelestialColorIdx = Mathf.Clamp(CelestialColorIdx, 0, 12);
		SeasonPreset = Mathf.Clamp(SeasonPreset, 0, 3);
		PrecipitationStyle = Mathf.Clamp(PrecipitationStyle, 0, 6);
		PrecipitationDensity = Mathf.Clamp((PrecipitationDensity < 0.1f) ? 1f : PrecipitationDensity, 0.25f, 2.5f);
		WindStrength = Mathf.Clamp((WindStrength < 0.1f) ? 2.5f : WindStrength, 0.2f, 8f);
		CyberpunkIntensity = Mathf.Clamp((CyberpunkIntensity < 0.1f) ? 1.2f : CyberpunkIntensity, 0.2f, 3f);
		ScreenPostFxMode = Mathf.Clamp(ScreenPostFxMode, 0, 3);
		ScreenPostFxStrength = Mathf.Clamp((ScreenPostFxStrength < 0.05f) ? 0.7f : ScreenPostFxStrength, 0.1f, 1.5f);
		MotionBlurMode = Mathf.Clamp(MotionBlurMode, 0, 2);
		MotionBlurStrength = Mathf.Clamp((float.IsNaN(MotionBlurStrength) || float.IsInfinity(MotionBlurStrength) || MotionBlurStrength < 0.05f) ? 0.68f : MotionBlurStrength, 0.1f, 1.5f);
		MotionBlurSamples = Mathf.Clamp((MotionBlurSamples < 4) ? 12 : MotionBlurSamples, 4, 24);
		PostFxBloomIntensity = Mathf.Clamp((float.IsNaN(PostFxBloomIntensity) || PostFxBloomIntensity < 0.05f) ? 1.35f : PostFxBloomIntensity, 0.15f, 4f);
		PostFxBloomThreshold = Mathf.Clamp((float.IsNaN(PostFxBloomThreshold) || PostFxBloomThreshold < 0.05f) ? 0.85f : PostFxBloomThreshold, 0.25f, 1.6f);
		PostFxChromaticAmount = Mathf.Clamp((float.IsNaN(PostFxChromaticAmount) || PostFxChromaticAmount < 0.01f) ? 0.28f : PostFxChromaticAmount, 0.05f, 1f);
		PostFxAoIntensity = Mathf.Clamp((float.IsNaN(PostFxAoIntensity) || PostFxAoIntensity < 0.05f) ? 0.65f : PostFxAoIntensity, 0.1f, 2f);
		GradingContrast = Mathf.Clamp((GradingContrast <= 0.05f) ? 1f : GradingContrast, 0.4f, 2f);
		GradingSaturation = Mathf.Clamp(GradingSaturation, 0f, 2.2f);
		GradingTemperature = Mathf.Clamp(GradingTemperature, -1f, 1f);
		GradingBrightness = Mathf.Clamp((GradingBrightness <= 0.05f) ? 1f : GradingBrightness, 0.4f, 2f);
		GradingVignette = Mathf.Clamp(GradingVignette, 0f, 0.85f);
		VehicleFlySpeed = Mathf.Clamp((VehicleFlySpeed < 1f) ? 30f : VehicleFlySpeed, 5f, 150f);
		WorldSunPitch = Mathf.Clamp(WorldSunPitch, -15f, 90f);
		WorldShadowStrength = Mathf.Clamp(WorldShadowStrength, 0f, 1f);
		WorldReflectionIntensity = Mathf.Clamp((WorldReflectionIntensity < 0f) ? 1f : WorldReflectionIntensity, 0f, 2.5f);
		WorldVisualTime = Mathf.Clamp(WorldVisualTime, 0f, 0.999f);
		LightningInterval = Mathf.Clamp((LightningInterval < 2f) ? 11f : LightningInterval, 3f, 45f);
		NatureScaleMultiplier = Mathf.Clamp((NatureScaleMultiplier < 0.1f) ? 1f : NatureScaleMultiplier, 0.25f, 3f);
		WetRoadsGloss = Mathf.Clamp((WetRoadsGloss < 0.1f) ? 0.92f : WetRoadsGloss, 0.3f, 1f);
		AspectRatioMode = Mathf.Clamp(AspectRatioMode, 0, 6);
		AspectRatioValue = Mathf.Clamp((float.IsNaN(AspectRatioValue) || float.IsInfinity(AspectRatioValue) || AspectRatioValue < 0.4f) ? 1.3333f : AspectRatioValue, 0.8f, 3.5f);
		TreeFxMode = Mathf.Clamp(TreeFxMode, 0, 6);
		TreeFxIntensity = Mathf.Clamp((float.IsNaN(TreeFxIntensity) || float.IsInfinity(TreeFxIntensity) || TreeFxIntensity < 0.1f) ? 1f : TreeFxIntensity, 0.35f, 2f);
		EnsureArraySize(ref SkinClothItemDefIds, 7, null);
		EnsureArraySize(ref SkinClothMythicIds, 7, null);
		if (SkinWeaponBindings == null)
		{
			SkinWeaponBindings = new List<T0051>();
		}
		TimelapseSpeed = Mathf.Clamp((TimelapseSpeed < 1f) ? 18f : TimelapseSpeed, 2f, 80f);
		PhotoFov = Mathf.Clamp((PhotoFov < 15f) ? 55f : PhotoFov, 20f, 120f);
		PhotoRoll = Mathf.Clamp(PhotoRoll, -45f, 45f);
		FreecamMode = Mathf.Clamp(FreecamMode, 0, 2);
		FreecamSpeed = Mathf.Clamp((FreecamSpeed < 0.5f) ? 16f : FreecamSpeed, 2f, 90f);
		FreecamFov = Mathf.Clamp((FreecamFov < 15f) ? 90f : FreecamFov, 25f, 125f);
		FreecamSmooth = Mathf.Clamp(FreecamSmooth, 0f, 0.9f);
		ThroughWallLootRange = Mathf.Clamp((ThroughWallLootRange < 1f) ? 19.2f : ThroughWallLootRange, 3f, 20f);
		ThroughWallLootCone = Mathf.Clamp((ThroughWallLootCone < 2f) ? 16f : ThroughWallLootCone, 4f, 45f);
		ThroughWallLootMinRarity = Mathf.Clamp(ThroughWallLootMinRarity, 0, 5);
		ThroughWallLootCategory = Mathf.Clamp(ThroughWallLootCategory, 0, 6);
		ThroughWallInteractRange = Mathf.Clamp((ThroughWallInteractRange < 1f) ? 19.9f : ThroughWallInteractRange, 3f, 20f);
		ThroughWallInteractCone = Mathf.Clamp((ThroughWallInteractCone < 2f) ? 28f : ThroughWallInteractCone, 4f, 90f);
		if (PinnedFeatureIds == null)
		{
			PinnedFeatureIds = new string[0];
		}
		if (PlayerRelations == null)
		{
			PlayerRelations = new List<T0050>();
		}
		InvalidateRelationCache();
		if (ItemWishlistQuery == null)
		{
			ItemWishlistQuery = "";
		}
		ItemWishlistRange = Mathf.Clamp((ItemWishlistRange < 10f) ? 180f : ItemWishlistRange, 25f, 350f);
		ItemWishlistColorIdx = Mathf.Clamp(ItemWishlistColorIdx, 0, 12);
		AutoPickupCategory = Mathf.Clamp(AutoPickupCategory, 0, 6);
		AutoPickupMinRarity = Mathf.Clamp(AutoPickupMinRarity, 0, 5);
		AutoPickupRange = Mathf.Clamp((AutoPickupRange < 1f) ? 5f : AutoPickupRange, 2.5f, 19.3f);
		ThirdpersonDistance = Mathf.Clamp((ThirdpersonDistance < 0.5f || float.IsNaN(ThirdpersonDistance) || float.IsInfinity(ThirdpersonDistance)) ? 2f : ThirdpersonDistance, 1.2f, 6.5f);
		SyncCleanScreenOverlays();
		ChamsKillGlowDuration = Mathf.Clamp((ChamsKillGlowDuration < 1f) ? 8f : ChamsKillGlowDuration, 2f, 25f);
		ChamsHairMode = Mathf.Clamp(ChamsHairMode, 0, 2);
		ChamsUvAngle = Mathf.Repeat((float.IsNaN(ChamsUvAngle) || float.IsInfinity(ChamsUvAngle)) ? 0f : ChamsUvAngle, 360f);
		ChamsAttachSightMode = Mathf.Clamp(ChamsAttachSightMode, 0, 29);
		ChamsAttachSightColor = Mathf.Clamp(ChamsAttachSightColor, 0, 12);
		ChamsAttachBarrelMode = Mathf.Clamp(ChamsAttachBarrelMode, 0, 29);
		ChamsAttachBarrelColor = Mathf.Clamp(ChamsAttachBarrelColor, 0, 12);
		ChamsAttachMagMode = Mathf.Clamp(ChamsAttachMagMode, 0, 29);
		ChamsAttachMagColor = Mathf.Clamp(ChamsAttachMagColor, 0, 12);
		ChamsAttachGripMode = Mathf.Clamp(ChamsAttachGripMode, 0, 29);
		ChamsAttachGripColor = Mathf.Clamp(ChamsAttachGripColor, 0, 12);
		CelToonOutlineWidth = Mathf.Clamp((CelToonOutlineWidth < 0.002f) ? 0.018f : CelToonOutlineWidth, 0.004f, 0.06f);
		ChromeReflectionIntensity = Mathf.Clamp((ChromeReflectionIntensity < 0.2f) ? 1.35f : ChromeReflectionIntensity, 0.5f, 3f);
		EnsureArraySize(ref ChamsEnabled, 8, null);
		EnsureArraySize(ref ChamsMode, 8, new int[8] { 0, 1, 9, 6, 0, 8, 3, 7 });
		EnsureArraySize(ref ChamsVisColor, 8, new int[8] { 4, 0, 0, 0, 3, 6, 7, 2 });
		EnsureArraySize(ref ChamsHidColor, 8, new int[8] { 9, 9, 9, 9, 8, 9, 9, 9 });
		EnsureArraySize(ref ChamsTextureName, 8, new string[8] { "ObsidianKintsugi24K", "ForgedCarbonGoldLeaf", "PrintstreamIridescent", "CaseHardenedGem", "AuroraBorealisCurtain", "LiquidMercuryChrome", "DragonLoreFiligree", "AbyssalVoidPlasma" });
		EnsureArraySize(ref ChamsFxOverlayName, 8, new string[8] { "None", "None", "FX_IridescentSheen", "None", "None", "None", "FX_GoldKintsugi", "None" });
		EnsureArraySize(ref ChamsScrollSpeed, 8, new float[8] { 0.12f, 0f, 0.14f, 0.08f, 0.1f, 0.08f, 0.15f, 0.12f });
		EnsureArraySize(ref ChamsTiling, 8, new float[8] { 1.25f, 1.35f, 1.2f, 1.2f, 1.25f, 1.15f, 1.3f, 1.2f });
		EnsureArraySize(ref ChamsBrightness, 8, new float[8] { 1.12f, 1.08f, 1.12f, 1.1f, 1.12f, 1.08f, 1.16f, 1.12f });
		EnsureArraySize(ref ChamsHidAlpha, 8, new float[8] { 0.55f, 0.4f, 0.45f, 0.5f, 0.5f, 0.4f, 0.5f, 0.55f });
		EnsureArraySize(ref ChamsRimStrength, 8, new float[8] { 0.85f, 0.55f, 0.7f, 0.65f, 0.7f, 0.9f, 0.8f, 0.85f });
		EnsureArraySize(ref ChamsVisAlpha, 8, new float[8] { 1f, 1f, 1f, 1f, 1f, 1f, 0.9f, 1f });
		EnsureArraySize(ref ChamsPulseSpeed, 8, new float[8] { 1f, 0.8f, 1f, 0.8f, 1f, 0.8f, 1.2f, 1.1f });
		EnsureArraySize(ref ChamsGlowShell, 8, null);
		for (int j = 0; j < 8; j++)
		{
			ChamsMode[j] = Mathf.Clamp(ChamsMode[j], 0, 29);
			ChamsVisColor[j] = Mathf.Clamp(ChamsVisColor[j], 0, 12);
			ChamsHidColor[j] = Mathf.Clamp(ChamsHidColor[j], 0, 12);
			ChamsTextureName[j] = MigrateThemePresetName(ChamsTextureName[j]);
			if (string.IsNullOrEmpty(ChamsFxOverlayName[j]))
			{
				ChamsFxOverlayName[j] = "None";
			}
			if (ChamsTiling[j] < 0.1f)
			{
				ChamsTiling[j] = 1.4f;
			}
			if (ChamsBrightness[j] < 0.2f)
			{
				ChamsBrightness[j] = 1.15f;
			}
			ChamsHidAlpha[j] = Mathf.Clamp((ChamsHidAlpha[j] <= 0.01f) ? 0.5f : ChamsHidAlpha[j], 0.1f, 1f);
			ChamsRimStrength[j] = Mathf.Clamp((ChamsRimStrength[j] <= 0.01f) ? 0.75f : ChamsRimStrength[j], 0.1f, 2f);
			ChamsVisAlpha[j] = Mathf.Clamp((ChamsVisAlpha[j] <= 0.05f) ? 1f : ChamsVisAlpha[j], 0.2f, 1f);
			ChamsPulseSpeed[j] = Mathf.Clamp((ChamsPulseSpeed[j] <= 0.01f) ? 1f : ChamsPulseSpeed[j], 0.2f, 4f);
		}
		EnsureArraySize(ref SavedPositions, 10, null);
		EnsureArraySize(ref SavedPositionUsed, 10, null);
		EnsureArraySize(ref SavedPositionNames, 10, null);
		for (int k = 0; k < 10; k++)
		{
			if (string.IsNullOrEmpty(SavedPositionNames[k]) || SavedPositionNames[k].StartsWith("Konum "))
			{
				SavedPositionNames[k] = "Waypoint " + (k + 1);
			}
		}
	}

	private static void EnsureArraySize<T>(ref T[] P_0, int P_1, T[] P_2)
	{
		if (P_0 == null || P_0.Length != P_1)
		{
			T[] array = new T[P_1];
			if (P_2 != null)
			{
				Array.Copy(P_2, array, Math.Min(P_2.Length, P_1));
			}
			if (P_0 != null)
			{
				Array.Copy(P_0, array, Math.Min(P_0.Length, P_1));
			}
			P_0 = array;
		}
	}

	public void InvalidateRelationCache()
	{
		relationCacheReady = false;
	}

	private void M0460()
	{
		if (relationCacheReady && friendIdCache != null && kosIdCache != null)
		{
			return;
		}
		if (friendIdCache == null)
		{
			friendIdCache = new HashSet<ulong>();
		}
		else
		{
			friendIdCache.Clear();
		}
		if (kosIdCache == null)
		{
			kosIdCache = new HashSet<ulong>();
		}
		else
		{
			kosIdCache.Clear();
		}
		if (PlayerRelations != null)
		{
			for (int i = 0; i < PlayerRelations.Count; i++)
			{
				T0050 t = PlayerRelations[i];
				if (t != null && t.SteamId != 0L)
				{
					if (t.Kind == 1)
					{
						friendIdCache.Add(t.SteamId);
					}
					else if (t.Kind == 2)
					{
						kosIdCache.Add(t.SteamId);
					}
				}
			}
		}
		relationCacheReady = true;
	}

	public int GetRelationKind(ulong P_0)
	{
		if (P_0 == 0L)
		{
			return 0;
		}
		M0460();
		if (friendIdCache.Contains(P_0))
		{
			return 1;
		}
		if (kosIdCache.Contains(P_0))
		{
			return 2;
		}
		return 0;
	}

	public void SetRelation(ulong P_0, string P_1, int P_2)
	{
		if (P_0 == 0L)
		{
			return;
		}
		if (PlayerRelations == null)
		{
			PlayerRelations = new List<T0050>();
		}
		for (int num = PlayerRelations.Count - 1; num >= 0; num--)
		{
			if (PlayerRelations[num] == null || PlayerRelations[num].SteamId == P_0)
			{
				PlayerRelations.RemoveAt(num);
			}
		}
		if (P_2 == 1 || P_2 == 2)
		{
			PlayerRelations.Add(new T0050
			{
				SteamId = P_0,
				Name = (string.IsNullOrEmpty(P_1) ? P_0.ToString() : P_1),
				Kind = P_2
			});
		}
		relationCacheReady = false;
	}

	public void ClearRelations()
	{
		PlayerRelations?.Clear();
		relationCacheReady = false;
	}

	public bool AnyScreenCleanerEnabled()
	{
		if (!CleanBloodPain && !CleanStunFlash && !CleanBlindfoldMask && !CleanHallucinationBlur && !CleanLensDirt)
		{
			return CleanWeatherScreen;
		}
		return true;
	}

	public void SyncCleanScreenOverlays()
	{
		CleanScreenOverlays = AnyScreenCleanerEnabled();
	}

	public void SetAllScreenCleaners(bool P_0)
	{
		CleanBloodPain = P_0;
		CleanStunFlash = P_0;
		CleanBlindfoldMask = P_0;
		CleanHallucinationBlur = P_0;
		CleanLensDirt = P_0;
		CleanWeatherScreen = P_0;
		CleanScreenOverlays = P_0;
	}

	[CompilerGenerated]
	internal static void M0467(ref KeyCode P_0, ref T0052 P_1)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between I4 and Unknown
		if ((int)P_0 == (int)P_1.F0319)
		{
			P_0 = (KeyCode)0;
			P_1.F0320 = true;
		}
	}
}
