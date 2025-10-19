using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x02000710 RID: 1808
public class ApplicationConfigClass
{
	// Token: 0x06003B8B RID: 15243 RVA: 0x0035EB80 File Offset: 0x0035CD80
	public bool PatchConfig(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return false;
		}
		bool result;
		try
		{
			ApplicationConfigClass applicationConfigClass = json.ParseJsonTo(Array.Empty<JsonConverter>());
			this.BackendUrl = applicationConfigClass.BackendUrl;
			this.MatchingVersion = applicationConfigClass.MatchingVersion;
			result = true;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = false;
		}
		return result;
	}

	// Token: 0x040030F8 RID: 12536
	public string BackendUrl;

	// Token: 0x040030F9 RID: 12537
	public string MatchingVersion;

	// Token: 0x040030FA RID: 12538
	public string BuildVersion;

	// Token: 0x040030FB RID: 12539
	public ERaidMode RaidMode;

	// Token: 0x040030FC RID: 12540
	public ApplicationConfigClass.PoolsSettings Pools = new ApplicationConfigClass.PoolsSettings();

	// Token: 0x040030FD RID: 12541
	public int TargetFrameRate;

	// Token: 0x040030FE RID: 12542
	public bool ResetSettings;

	// Token: 0x040030FF RID: 12543
	public bool UseSpiritPlayer;

	// Token: 0x04003100 RID: 12544
	public bool UseSpiritFastAnimator;

	// Token: 0x04003101 RID: 12545
	public bool UseBodyFastAnimator;

	// Token: 0x04003102 RID: 12546
	public bool UseHandsFastAnimator;

	// Token: 0x04003103 RID: 12547
	public bool DevelopMode;

	// Token: 0x04003104 RID: 12548
	public float FixedFrameRate;

	// Token: 0x04003105 RID: 12549
	public int QualitySettingsAsyncUploadTimeSlice = 16;

	// Token: 0x04003106 RID: 12550
	public int QualitySettingsAsyncUploadBufferSize = 32;

	// Token: 0x04003107 RID: 12551
	public bool LogWhenShaderIsCompiled = true;

	// Token: 0x04003108 RID: 12552
	public bool ShowSpiritImage;

	// Token: 0x04003109 RID: 12553
	public bool UseSpiritHack;

	// Token: 0x0400310A RID: 12554
	public ApplicationConfigClass.ProfilingSettings Profiling = new ApplicationConfigClass.ProfilingSettings();

	// Token: 0x0400310B RID: 12555
	public float MaximumDeltaTime;

	// Token: 0x0400310C RID: 12556
	public int SingleFixedUpdatesMeasurerCountForAVG = 30;

	// Token: 0x0400310D RID: 12557
	public ApplicationConfigClass.CharacterControllerSettings CharacterController = new ApplicationConfigClass.CharacterControllerSettings();

	// Token: 0x0400310E RID: 12558
	public ApplicationConfigClass.PhysicsSettings Physics = new ApplicationConfigClass.PhysicsSettings();

	// Token: 0x0400310F RID: 12559
	public ApplicationConfigClass.NetworkConfig Network = new ApplicationConfigClass.NetworkConfig();

	// Token: 0x04003110 RID: 12560
	public float CorpseSyncThreshold = 0.75f;

	// Token: 0x04003111 RID: 12561
	public float DelayToOpenContainer = 0.5f;

	// Token: 0x04003112 RID: 12562
	public bool NoLootForLocalGame;

	// Token: 0x04003113 RID: 12563
	public int IconSaverScaleFactor = 2;

	// Token: 0x04003114 RID: 12564
	public float LoadForceModeMultiplier = 3f;

	// Token: 0x04003115 RID: 12565
	public ApplicationConfigClass.LogConfig Log = new ApplicationConfigClass.LogConfig();

	// Token: 0x02002463 RID: 9315
	[Serializable]
	public class PoolsSettings
	{
		// Token: 0x0400D78A RID: 55178
		public int AmmoPoolSize = 60;

		// Token: 0x0400D78B RID: 55179
		public int WeaponsPoolSize = 1;

		// Token: 0x0400D78C RID: 55180
		public int MagsPoolSize = 1;

		// Token: 0x0400D78D RID: 55181
		public int ItemsPoolSize = 1;

		// Token: 0x0400D78E RID: 55182
		public int PlayersPoolSize = 30;

		// Token: 0x0400D78F RID: 55183
		public Dictionary<ResourceType, int> AutoMaintainMinPoolSize = new Dictionary<ResourceType, int>
		{
			{
				ResourceType.Weapon,
				1
			},
			{
				ResourceType.WeaponModItem,
				1
			},
			{
				ResourceType.Magazine,
				1
			},
			{
				ResourceType.StationaryWeaponMagazine,
				1
			},
			{
				ResourceType.Ammo,
				3
			}
		};

		// Token: 0x0400D790 RID: 55184
		public int FreeFrameTimeWindow = 80000;

		// Token: 0x0400D791 RID: 55185
		public int AvgTimeBufferSize = 3600;

		// Token: 0x0400D792 RID: 55186
		public float MaxAvgFrameLoad = 1.15f;

		// Token: 0x0400D793 RID: 55187
		public bool ContinuationProfilerEnabled;
	}

	// Token: 0x02002464 RID: 9316
	[Serializable]
	public class ProfilingSettings
	{
		// Token: 0x0400D794 RID: 55188
		public bool EnableInGameSpikeAnalyzer;

		// Token: 0x0400D795 RID: 55189
		public GClass14.EPauseReason PauseReason = GClass14.EPauseReason.All;

		// Token: 0x0400D796 RID: 55190
		public GClass14.DetectType DetectType;

		// Token: 0x0400D797 RID: 55191
		public float TriggerTime = 30f;

		// Token: 0x0400D798 RID: 55192
		public int FramesCountPerFile = 10;

		// Token: 0x0400D799 RID: 55193
		public string WorkingDirectory;

		// Token: 0x0400D79A RID: 55194
		public ProfilerArea[] ProfilingAreas = new ProfilerArea[1];
	}

	// Token: 0x02002465 RID: 9317
	[Serializable]
	public class CharacterControllerSettings
	{
		// Token: 0x0400D79B RID: 55195
		public CharacterControllerSpawner.Mode ObservedPlayerMode = new CharacterControllerSpawner.Mode
		{
			Type = CharacterControllerSpawner.ControllerType.Impostor,
			WithRigidbody = true,
			WithKinematicOption = true
		};

		// Token: 0x0400D79C RID: 55196
		public CharacterControllerSpawner.Mode ClientPlayerMode = new CharacterControllerSpawner.Mode
		{
			Type = CharacterControllerSpawner.ControllerType.Simple,
			WithRigidbody = true,
			WithKinematicOption = true
		};

		// Token: 0x0400D79D RID: 55197
		public CharacterControllerSpawner.Mode BotPlayerMode = new CharacterControllerSpawner.Mode
		{
			Type = CharacterControllerSpawner.ControllerType.Simple,
			WithRigidbody = true,
			WithKinematicOption = true,
			WithMovementValidation = true
		};
	}

	// Token: 0x02002466 RID: 9318
	[Serializable]
	public class PhysicsSettings
	{
		// Token: 0x0400D79E RID: 55198
		public bool OverrideMBPSettings;

		// Token: 0x0400D79F RID: 55199
		public Bounds OverrideMBPBounds;

		// Token: 0x0400D7A0 RID: 55200
		public int OverrideMBPSubdivisions;

		// Token: 0x0400D7A1 RID: 55201
		public bool ManualUpdate = true;

		// Token: 0x0400D7A2 RID: 55202
		public GClass833.GStruct51 CullingForLoot = new GClass833.GStruct51
		{
			check = (GClass833.CheckType.Distance | GClass833.CheckType.Frustrum),
			sqrDistance = 400f
		};

		// Token: 0x0400D7A3 RID: 55203
		public GClass833.GStruct51 CullingForGrenade = new GClass833.GStruct51
		{
			check = GClass833.CheckType.Distance,
			sqrDistance = 1600f
		};
	}

	// Token: 0x02002467 RID: 9319
	[Serializable]
	public class NetworkConfig
	{
		// Token: 0x0400D7A4 RID: 55204
		public int FrameDiffForCorruptedTrigger = 1000;
	}

	// Token: 0x02002468 RID: 9320
	[Serializable]
	public class LogConfig
	{
		// Token: 0x0400D7A5 RID: 55205
		public bool UnityDebugLogsEnabled;

		// Token: 0x0400D7A6 RID: 55206
		public bool DisableAllLogs;

		// Token: 0x0400D7A7 RID: 55207
		public float UpdateMetricsInterval = -1f;

		// Token: 0x0400D7A8 RID: 55208
		public GClass1357.GClass714.GClass1358 FrameMeasurerLoggerConfig = new GClass1357.GClass714.GClass1358
		{
			AvgStatisticsLogInterval = -1f,
			NetworkQualityLogInterval = -1f,
			BadFrame = float.MaxValue,
			BadFixedUpdate = float.MaxValue,
			BadFrameWithoutFixedUpdates = float.MaxValue
		};

		// Token: 0x0400D7A9 RID: 55209
		public int FramesCountForAvgForTimeMeasurers = 60;

		// Token: 0x0400D7AA RID: 55210
		public int FramesCountForAvgForIncrementMeasurers = 5;
	}
}
