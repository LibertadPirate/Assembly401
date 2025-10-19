using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200056A RID: 1386
public class BossSpawnerClass
{
	// Token: 0x06002CC3 RID: 11459 RVA: 0x00327D84 File Offset: 0x00325F84
	public BossSpawnerClass(ISpawnSystem spawnSystem, BotSpawner spawner, IBotCreator botCreator, BotZone[] allZones, GClass1885 spawnDelaysService)
	{
		this.IBotCreator = botCreator;
		foreach (WildSpawnType wildSpawnType in (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType)))
		{
			if (wildSpawnType.IsBossOrFollower() && !wildSpawnType.IsSectant())
			{
				this.List_2.Add(wildSpawnType);
			}
		}
		this.BotSpawner_0 = spawner;
		this.ISpawnSystem = spawnSystem;
		this.BotZone_0 = allZones;
		this.Gclass1885_0 = spawnDelaysService;
		this.List_1 = this.BotZone_0.Where(new Func<BotZone, bool>(BossSpawnerClass.Class331.class331_0.method_0)).ToList<BotZone>();
		this.AvailableZonesPmc = this.BotZone_0.Where(new Func<BotZone, bool>(BossSpawnerClass.Class331.class331_0.method_1)).ToList<BotZone>();
	}

	// Token: 0x06002CC4 RID: 11460 RVA: 0x001947F9 File Offset: 0x001929F9
	public void InitBossSpawnDebug()
	{
		this.Spawn(null, null, null).HandleExceptions();
	}

	// Token: 0x06002CC5 RID: 11461 RVA: 0x00327EC4 File Offset: 0x003260C4
	public Task Spawn([CanBeNull] BossLocationSpawn wave, BotSpawnParams spawnParams, [CanBeNull] BotCreationDataClass data = null)
	{
		BossSpawnerClass.Struct59 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BossSpawnerClass = this;
		@struct.wave = wave;
		@struct.spawnParams = spawnParams;
		@struct.data = data;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BossSpawnerClass.Struct59>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002CC6 RID: 11462 RVA: 0x00194809 File Offset: 0x00192A09
	public void method_0(BossLocationSpawn wave, BotSpawnParams spawnParams, BotCreationDataClass creationData)
	{
		this.Gclass1885_0.Add(new GClass1883(wave, spawnParams, 1, creationData, new Action<GClass1883>(this.method_1)));
	}

	// Token: 0x06002CC7 RID: 11463 RVA: 0x0019482B File Offset: 0x00192A2B
	public void method_1(GClass1883 spawnDelayModel)
	{
		this.Gclass1885_0.Remove(spawnDelayModel, GClass1885.ERemoveDelayReason.NoOneToSpawn);
		this.Spawn(spawnDelayModel.Wave, spawnDelayModel.SpawnParams, spawnDelayModel.Data).HandleExceptions();
	}

	// Token: 0x06002CC8 RID: 11464 RVA: 0x00327F20 File Offset: 0x00326120
	public bool method_2(BossLocationSpawn wave, BotSpawnParams spawnParams, BotDifficulty difficulty, int followersCount, BotCreationDataClass creationData, List<BossSpawnerClass.GClass669> spawnProcess)
	{
		if (!this.BotSpawner_0.IsProfilesLoaded)
		{
			return false;
		}
		bool result = false;
		List<BotZone> markedBossZone = wave.BossType.IsPmcBot() ? this.AvailableZonesPmc : this.List_1;
		List<BotZone> possibleZones;
		if (wave.PerfectPos != null)
		{
			possibleZones = wave.GetPossibleZones(this.BotZone_0, markedBossZone, wave.PerfectPos.Value);
		}
		else
		{
			possibleZones = wave.GetPossibleZones(this.BotZone_0, markedBossZone);
		}
		if (possibleZones.Count == 0)
		{
			Debug.LogError("can't find zones to spawn boss check zones on this mark _avalabaleZones:" + this.List_1.Count.ToString());
			return true;
		}
		if (possibleZones[0] == null)
		{
			Debug.LogError("can't find zones to spawn boss check zones on this mark _availableZones count is 0. Check backend settings at map" + this.List_1.Count.ToString());
			return true;
		}
		bool flag = wave.BossType.IsSectant();
		for (int i = 0; i < possibleZones.Count; i++)
		{
			BotZone botZone = possibleZones[i];
			if (!this.BotSpawner_0.BotGame.BotsController.ZonesLeaveController.IsZoneBlockFor(botZone, wave.BossType))
			{
				float num = Time.time - this.Float_1;
				bool flag2 = true;
				bool flag3 = this.BotSpawner_0.BotGame.Status == GameStatus.Running;
				if ((num < 1f || (wave.IsStartWave() && flag3)) && botZone == this.BotZone_1)
				{
					if (flag)
					{
						if (this.List_2.Contains(this.WildSpawnType_0))
						{
							flag2 = false;
						}
					}
					else if (this.WildSpawnType_0.IsSectant())
					{
						flag2 = false;
					}
				}
				BotZoneGroupsDictionary botZoneGroupsDictionary = this.BotSpawner_0.BotGame.BotsController.Groups();
				GClass575 gclass;
				if (!wave.ForceSpawn && (!DebugBotData.UseDebugData || !DebugBotData.Instance.spawnInstantly) && botZoneGroupsDictionary != null && botZoneGroupsDictionary.TryGetValue(botZone, out gclass))
				{
					foreach (BotsGroup botsGroup in gclass.GetGroups(true))
					{
						if (botsGroup != null && flag && this.method_4(botsGroup, this.List_3))
						{
							flag2 = false;
						}
					}
				}
				if (flag2)
				{
					int num2 = 1;
					int num3 = 1 + wave.EscortCount;
					ActionIfNotEnoughPoints mode = wave.ForceSpawn ? ActionIfNotEnoughPoints.FillWithDiscardedPointsAndDuplicates : ActionIfNotEnoughPoints.ReturnNothing;
					List<ISpawnPoint> list = this.ISpawnSystem.SelectAISpawnPoints(creationData, botZone, num2, wave.PerfectPos, mode, spawnProcess);
					if (list.Count >= num2)
					{
						if (wave.BossType.IsSectant())
						{
							this.BotSpawner_0.BotGame.BotsController.ZonesLeaveController.UnBlockAllZonesAsDay();
							this.BotSpawner_0.BotGame.BotsController.ZonesLeaveController.ClearZoneAndBlockForSimlpe(botZone);
						}
						if (list.Count < num3 && list.Count > 0)
						{
							int num4 = num3 - list.Count;
							ISpawnPoint item = list[0];
							for (int j = 0; j < num4; j++)
							{
								list.Add(item);
							}
						}
						if (list.Count >= num3)
						{
							this.Float_1 = Time.time;
							this.WildSpawnType_0 = wave.BossType;
							this.BotZone_1 = botZone;
							result = true;
							if (creationData.SpawnStopped)
							{
								return false;
							}
							this.method_3(creationData, wave, spawnParams, followersCount, botZone, list).HandleExceptions();
							return true;
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x00328288 File Offset: 0x00326488
	public Task method_3(BotCreationDataClass creationData, BossLocationSpawn wave, BotSpawnParams spawnParams, int followersCount, BotZone botZone, List<ISpawnPoint> openedPositions)
	{
		BossSpawnerClass.Struct60 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BossSpawnerClass = this;
		@struct.creationData = creationData;
		@struct.wave = wave;
		@struct.spawnParams = spawnParams;
		@struct.followersCount = followersCount;
		@struct.botZone = botZone;
		@struct.openedPositions = openedPositions;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BossSpawnerClass.Struct60>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002CCA RID: 11466 RVA: 0x00328300 File Offset: 0x00326500
	public bool method_4(BotsGroup botsGroup, List<WildSpawnType> ignoreRoles)
	{
		for (int i = 0; i < botsGroup.MembersCount; i++)
		{
			ProfileInfoSettingsClass settings = botsGroup.Member(i).Profile.Info.Settings;
			if (settings.IsBossOrFollower())
			{
				bool result = false;
				foreach (WildSpawnType wildSpawnType in ignoreRoles)
				{
					if (settings.Role != wildSpawnType)
					{
						result = true;
					}
				}
				return result;
			}
		}
		return false;
	}

	// Token: 0x06002CCB RID: 11467 RVA: 0x00328390 File Offset: 0x00326590
	public Task method_5(BotCreationDataClass bossCreationData, BotZone zone, int followersCount, BotSpawnParams spawnParams, BossLocationSpawn wave, EPlayerSide side, List<ISpawnPoint> pointsToSpawn, bool forceSpawn)
	{
		BossSpawnerClass.Struct62 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BossSpawnerClass = this;
		@struct.bossCreationData = bossCreationData;
		@struct.zone = zone;
		@struct.followersCount = followersCount;
		@struct.spawnParams = spawnParams;
		@struct.wave = wave;
		@struct.side = side;
		@struct.pointsToSpawn = pointsToSpawn;
		@struct.forceSpawn = forceSpawn;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BossSpawnerClass.Struct62>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002CCC RID: 11468 RVA: 0x00328418 File Offset: 0x00326618
	public Task method_6(BotCreationDataClass creationData, BotZone zone, EPlayerSide side, BossLocationSpawn wave, List<BossLocationSpawnSubData> escorts, BotSpawnParams spawnParams, List<ISpawnPoint> pointsToSpawn, bool forceSpawn)
	{
		BossSpawnerClass.Struct63 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BossSpawnerClass = this;
		@struct.zone = zone;
		@struct.side = side;
		@struct.wave = wave;
		@struct.escorts = escorts;
		@struct.spawnParams = spawnParams;
		@struct.pointsToSpawn = pointsToSpawn;
		@struct.forceSpawn = forceSpawn;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BossSpawnerClass.Struct63>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002CCD RID: 11469 RVA: 0x00328498 File Offset: 0x00326698
	public Task method_7(BotCreationDataClass creationData, ISpawnPoint point, BotZone ss, int followers, BotProfileDataClass data, Action<BotOwner> callback)
	{
		BossSpawnerClass.Struct61 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BossSpawnerClass = this;
		@struct.creationData = creationData;
		@struct.point = point;
		@struct.ss = ss;
		@struct.followers = followers;
		@struct.data = data;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BossSpawnerClass.Struct61>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040023DA RID: 9178
	public readonly List<BotZone> AvailableZonesPmc;

	// Token: 0x040023DB RID: 9179
	[NonSerialized]
	public const float Float_0 = 20f;

	// Token: 0x040023DC RID: 9180
	[NonSerialized]
	public List<BossSpawnerClass.GClass669> List_0 = new List<BossSpawnerClass.GClass669>();

	// Token: 0x040023DD RID: 9181
	[NonSerialized]
	public BotSpawner BotSpawner_0;

	// Token: 0x040023DE RID: 9182
	[NonSerialized]
	public ISpawnSystem ISpawnSystem;

	// Token: 0x040023DF RID: 9183
	[NonSerialized]
	public List<BotZone> List_1;

	// Token: 0x040023E0 RID: 9184
	[NonSerialized]
	public BotZone[] BotZone_0;

	// Token: 0x040023E1 RID: 9185
	[NonSerialized]
	public GClass1885 Gclass1885_0;

	// Token: 0x040023E2 RID: 9186
	[NonSerialized]
	public List<WildSpawnType> List_2 = new List<WildSpawnType>();

	// Token: 0x040023E3 RID: 9187
	[NonSerialized]
	public List<WildSpawnType> List_3 = new List<WildSpawnType>
	{
		WildSpawnType.sectantPriest,
		WildSpawnType.sectantWarrior,
		WildSpawnType.sectantOni,
		WildSpawnType.sectantPredvestnik,
		WildSpawnType.sectantPrizrak
	};

	// Token: 0x040023E4 RID: 9188
	[NonSerialized]
	public float Float_1 = -100f;

	// Token: 0x040023E5 RID: 9189
	[NonSerialized]
	public WildSpawnType WildSpawnType_0 = WildSpawnType.assault;

	// Token: 0x040023E6 RID: 9190
	[NonSerialized]
	public BotZone BotZone_1;

	// Token: 0x040023E7 RID: 9191
	[NonSerialized]
	public IBotCreator IBotCreator;

	// Token: 0x02002349 RID: 9033
	public class GClass669
	{
		// Token: 0x06011061 RID: 69729 RVA: 0x00231294 File Offset: 0x0022F494
		public GClass669(BossLocationSpawn wave, BotZone botZone, ISpawnPoint bossPoint)
		{
			this.Wave = wave;
			this.BotZone = botZone;
			this.PotentialSpawnPoint = bossPoint;
		}

		// Token: 0x0400D3A7 RID: 54183
		public readonly BossLocationSpawn Wave;

		// Token: 0x0400D3A8 RID: 54184
		public readonly BotZone BotZone;

		// Token: 0x0400D3A9 RID: 54185
		public readonly ISpawnPoint PotentialSpawnPoint;
	}

	// Token: 0x0200234A RID: 9034
	[CompilerGenerated]
	[Serializable]
	public class Class331
	{
		// Token: 0x06011064 RID: 69732 RVA: 0x002312C5 File Offset: 0x0022F4C5
		public bool method_0(BotZone x)
		{
			return x.CanSpawnBoss && !x.SnipeZone;
		}

		// Token: 0x06011065 RID: 69733 RVA: 0x002312DA File Offset: 0x0022F4DA
		public bool method_1(BotZone x)
		{
			return x.HasPmcBotSpawns;
		}

		// Token: 0x0400D3AA RID: 54186
		public static readonly BossSpawnerClass.Class331 class331_0 = new BossSpawnerClass.Class331();

		// Token: 0x0400D3AB RID: 54187
		public static Func<BotZone, bool> func_0;

		// Token: 0x0400D3AC RID: 54188
		public static Func<BotZone, bool> func_1;
	}

	// Token: 0x0200234B RID: 9035
	[CompilerGenerated]
	public class Class332
	{
		// Token: 0x06011067 RID: 69735 RVA: 0x0064D074 File Offset: 0x0064B274
		public void method_0(BotOwner owner)
		{
			BossSpawnerClass.Class333 @class = new BossSpawnerClass.Class333();
			@class.class332_0 = this;
			@class.owner = owner;
			if (@class.owner.BotState == EBotState.Active)
			{
				this.BossSpawnerClass.List_0.Remove(this.spawnProcessData);
				return;
			}
			@class.owner.OnBotStateChange += @class.method_0;
		}

		// Token: 0x06011068 RID: 69736 RVA: 0x0064D0D4 File Offset: 0x0064B2D4
		public void method_1(BotOwner botBoss)
		{
			BossSpawnerClass.Class334 @class = new BossSpawnerClass.Class334();
			@class.class332_0 = this;
			@class.botBoss = botBoss;
			if (@class.botBoss.BotState == EBotState.Active)
			{
				this.BossSpawnerClass.List_0.Remove(this.spawnProcessData);
				this.BossSpawnerClass.method_5(this.creationData, this.botZone, this.followersCount, this.spawnParams, this.wave, this.side, this.openedPositions, false).HandleExceptions();
				return;
			}
			@class.botBoss.OnBotStateChange += @class.method_0;
		}

		// Token: 0x0400D3AD RID: 54189
		public BossSpawnerClass BossSpawnerClass;

		// Token: 0x0400D3AE RID: 54190
		public BossSpawnerClass.GClass669 spawnProcessData;

		// Token: 0x0400D3AF RID: 54191
		public BotCreationDataClass creationData;

		// Token: 0x0400D3B0 RID: 54192
		public BotZone botZone;

		// Token: 0x0400D3B1 RID: 54193
		public int followersCount;

		// Token: 0x0400D3B2 RID: 54194
		public BotSpawnParams spawnParams;

		// Token: 0x0400D3B3 RID: 54195
		public BossLocationSpawn wave;

		// Token: 0x0400D3B4 RID: 54196
		public EPlayerSide side;

		// Token: 0x0400D3B5 RID: 54197
		public List<ISpawnPoint> openedPositions;
	}

	// Token: 0x0200234C RID: 9036
	[CompilerGenerated]
	public class Class333
	{
		// Token: 0x0601106A RID: 69738 RVA: 0x002312F2 File Offset: 0x0022F4F2
		public void method_0(EBotState state)
		{
			if (state == EBotState.Active)
			{
				this.class332_0.BossSpawnerClass.List_0.Remove(this.class332_0.spawnProcessData);
				this.owner.OnBotStateChange -= this.method_0;
			}
		}

		// Token: 0x0400D3B6 RID: 54198
		public BotOwner owner;

		// Token: 0x0400D3B7 RID: 54199
		public BossSpawnerClass.Class332 class332_0;
	}

	// Token: 0x0200234D RID: 9037
	[CompilerGenerated]
	public class Class334
	{
		// Token: 0x0601106C RID: 69740 RVA: 0x0064D170 File Offset: 0x0064B370
		public void method_0(EBotState state)
		{
			if (state == EBotState.Active)
			{
				this.class332_0.BossSpawnerClass.List_0.Remove(this.class332_0.spawnProcessData);
				this.class332_0.BossSpawnerClass.method_5(this.class332_0.creationData, this.class332_0.botZone, this.class332_0.followersCount, this.class332_0.spawnParams, this.class332_0.wave, this.class332_0.side, this.class332_0.openedPositions, false).HandleExceptions();
				this.botBoss.OnBotStateChange -= this.method_0;
			}
		}

		// Token: 0x0400D3B8 RID: 54200
		public BotOwner botBoss;

		// Token: 0x0400D3B9 RID: 54201
		public BossSpawnerClass.Class332 class332_0;
	}

	// Token: 0x0200234E RID: 9038
	[CompilerGenerated]
	public class Class335
	{
		// Token: 0x0601106E RID: 69742 RVA: 0x0064D220 File Offset: 0x0064B420
		public void method_0(BotOwner ownerBoss)
		{
			BotSpawnParams spawnParams = this.data.SpawnParams;
			if (spawnParams != null && spawnParams.ShallBeGroup != null && !spawnParams.ShallBeGroup.IsBossSetted)
			{
				spawnParams.ShallBeGroup.IsBossSetted = true;
				ownerBoss.Boss.SetBoss(this.followers);
			}
			this.callback(ownerBoss);
		}

		// Token: 0x0400D3BA RID: 54202
		public BotProfileDataClass data;

		// Token: 0x0400D3BB RID: 54203
		public int followers;

		// Token: 0x0400D3BC RID: 54204
		public Action<BotOwner> callback;
	}
}
