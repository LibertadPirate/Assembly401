using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x0200058B RID: 1419
public class BotsPresets : GClass680
{
	// Token: 0x170007E1 RID: 2017
	// (get) Token: 0x06002E1D RID: 11805 RVA: 0x001956E8 File Offset: 0x001938E8
	public override int BundlesLoading
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x0032CC54 File Offset: 0x0032AE54
	public BotsPresets(ISession backEndSession, BotWaveDataClass[] waves, BossLocationSpawn[] bossWaves, WaveInfoClass[] nonWaves = null, bool checkProfilesLoaded = false)
	{
		this.Bool_0 = checkProfilesLoaded;
		this.ISession = backEndSession;
		this.List_2 = ((nonWaves != null) ? new List<WaveInfoClass>(nonWaves) : new List<WaveInfoClass>());
		this.Gclass684_0 = new GClass684(this, new GClass680.GDelegate9(this.method_2), new Action<List<Profile>>(this.method_0));
		if (waves != null)
		{
			this.List_2.AddRange(waves.Select(new Func<BotWaveDataClass, WaveInfoClass>(BotsPresets.Class354.class354_0.method_0)));
		}
		if (bossWaves != null)
		{
			for (int i = 0; i < bossWaves.Length; i++)
			{
				foreach (WaveInfoClass item in bossWaves[i].GetUsingTypes())
				{
					this.List_2.Add(item);
				}
			}
		}
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x001956F0 File Offset: 0x001938F0
	public void method_0(List<Profile> profiles)
	{
		this.List_0.AddRange(profiles);
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x0032CD50 File Offset: 0x0032AF50
	public Task TryLoadBotsProfilesOnStart(IEnumerable<WaveInfoClass> external = null)
	{
		BotsPresets.Struct70 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotsPresets = this;
		@struct.external = external;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotsPresets.Struct70>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x0032CD9C File Offset: 0x0032AF9C
	public Task method_1(List<WaveInfoClass> waves)
	{
		BotsPresets.Struct68 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotsPresets = this;
		@struct.waves = waves;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotsPresets.Struct68>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x0032CDE8 File Offset: 0x0032AFE8
	public Task<Profile[]> method_2(List<WaveInfoClass> waves, EProfilesAskingStat stat)
	{
		BotsPresets.Struct69 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile[]>.Create();
		@struct.BotsPresets = this;
		@struct.waves = waves;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotsPresets.Struct69>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x001956FE File Offset: 0x001938FE
	public List<WaveInfoClass> method_3(List<WaveInfoClass> wavesProfiles, out List<WaveInfoClass> delayed)
	{
		return GClass378.OptimizeBotWaves(wavesProfiles, out delayed);
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x0032CE34 File Offset: 0x0032B034
	public override void FillBackupProfilesData(GClass406 resultCache)
	{
		base.FillBackupProfilesData(resultCache);
		resultCache.Struct.LoadCount = this.Gclass684_0.LoadsProcess;
		resultCache.Struct.TotalBackups = this.Gclass684_0.TotalBackups;
		if (this.Gclass684_0.PeriodsForBackups.Count > 0)
		{
			float num = this.Gclass684_0.PeriodsForBackups[this.Gclass684_0.PeriodsForBackups.Count - 1];
			resultCache.Struct.LastSecondsPeriod = (int)num;
			return;
		}
		resultCache.Struct.LastSecondsPeriod = -1;
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x00195707 File Offset: 0x00193907
	public override void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
	{
		this.Gclass684_0.AddToTargetBackup(difficulty, role, count);
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x0032CEC4 File Offset: 0x0032B0C4
	public override Task<Profile> CreateProfile(BotCreationDataClass data, CancellationToken cancellationToken, bool withDelete)
	{
		BotsPresets.Struct66 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile>.Create();
		@struct.BotsPresets = this;
		@struct.data = data;
		@struct.cancellationToken = cancellationToken;
		@struct.withDelete = withDelete;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotsPresets.Struct66>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00195717 File Offset: 0x00193917
	public void CheckLoadingResult(Profile[] result, List<WaveInfoClass> conditions)
	{
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x0032CF20 File Offset: 0x0032B120
	public Task FillCreationDataWithProfiles(BotCreationDataClass data, CancellationToken cancellationToken)
	{
		BotsPresets.Struct67 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotsPresets = this;
		@struct.data = data;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotsPresets.Struct67>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040024B2 RID: 9394
	[NonSerialized]
	public int Int_0;

	// Token: 0x040024B3 RID: 9395
	[NonSerialized]
	public ISession ISession;

	// Token: 0x040024B4 RID: 9396
	[NonSerialized]
	public int Int_1 = 1;

	// Token: 0x040024B5 RID: 9397
	[NonSerialized]
	public List<WaveInfoClass> List_1;

	// Token: 0x040024B6 RID: 9398
	[NonSerialized]
	public List<WaveInfoClass> List_2;

	// Token: 0x040024B7 RID: 9399
	[NonSerialized]
	public GClass684 Gclass684_0;

	// Token: 0x02002369 RID: 9065
	[CompilerGenerated]
	[Serializable]
	public class Class354
	{
		// Token: 0x060110B5 RID: 69813 RVA: 0x002316C9 File Offset: 0x0022F8C9
		public WaveInfoClass method_0(BotWaveDataClass spawnWave)
		{
			return new WaveInfoClass(spawnWave.BotsCount, spawnWave.WildSpawnType, spawnWave.Difficulty);
		}

		// Token: 0x0400D431 RID: 54321
		public static readonly BotsPresets.Class354 class354_0 = new BotsPresets.Class354();

		// Token: 0x0400D432 RID: 54322
		public static Func<BotWaveDataClass, WaveInfoClass> func_0;
	}
}
