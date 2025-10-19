using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000574 RID: 1396
public class BotHalloweenWithZombies
{
	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x06002D1B RID: 11547 RVA: 0x00194BA5 File Offset: 0x00192DA5
	public float TargetPointSearchRadiusLimit
	{
		get
		{
			if (this.HalloweenConfig == null)
			{
				return 0f;
			}
			return this.HalloweenConfig.TargetPointSearchRadiusLimit;
		}
	}

	// Token: 0x170007AF RID: 1967
	// (get) Token: 0x06002D1C RID: 11548 RVA: 0x00194BC0 File Offset: 0x00192DC0
	public float MinSpawnDistToPlayer
	{
		get
		{
			if (this.HalloweenConfig == null)
			{
				return 0f;
			}
			return this.HalloweenConfig.MinSpawnDistToPlayer;
		}
	}

	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x06002D1D RID: 11549 RVA: 0x00194BDB File Offset: 0x00192DDB
	public int InfectionPercentage
	{
		get
		{
			if (this.HalloweenConfig == null)
			{
				return 0;
			}
			return this.HalloweenConfig.InfectionPercentage;
		}
	}

	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x06002D1E RID: 11550 RVA: 0x00194BF2 File Offset: 0x00192DF2
	public float ZombieLookCoeff
	{
		get
		{
			if (this.HalloweenConfig == null)
			{
				return 1f;
			}
			return this.HalloweenConfig.InfectedLookCoeff;
		}
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x00329750 File Offset: 0x00327950
	public BotHalloweenWithZombies(BotsEventsController botsEventsController, BotsClass botsList, BotSpawner spawner, LocationSettingsClass.Location.GClass1425 halloweenConfig)
	{
		this.BotHalloweenDistributions = new GClass673(botsList);
		this.List = botsList;
		this.Spawner = spawner;
		this.HalloweenConfig = halloweenConfig;
		if (this.HalloweenConfig == null)
		{
			return;
		}
		this.CrowdSpawn = new GClass672(this.ActivePursuits, spawner, halloweenConfig);
		this.IsInited = true;
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x00194C0D File Offset: 0x00192E0D
	public bool ShallUseInfectedLookCoeff(BotOwner owner)
	{
		return owner.Profile.Info.Settings.Role.IsInfected() && owner.BotsController.EventsController.BotHalloweenWithZombies != null;
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x003297B4 File Offset: 0x003279B4
	public void Activate()
	{
		if (!this.IsInited)
		{
			return;
		}
		foreach (BotOwner bot in this.List.BotOwners)
		{
			this.method_2(bot);
		}
		this.method_1();
		this.List.OnBotAdd += this.method_3;
		if (this.InfectionPercentage > 0)
		{
			this.method_0();
		}
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x0032983C File Offset: 0x00327A3C
	public void SpawnAction()
	{
		if (this.InfectionPercentage > 0)
		{
			Singleton<BotEventHandler>.Instance.AnyEvent("MinimalInfectedBotOnStart");
		}
		for (int i = 0; i <= 100; i += 10)
		{
			if (this.InfectionPercentage <= i)
			{
				Singleton<BotEventHandler>.Instance.AnyEvent(string.Format("UninfectedSpawn{0}", i));
			}
			if (this.InfectionPercentage > i - 10)
			{
				Singleton<BotEventHandler>.Instance.AnyEvent(string.Format("InfectedSpawn{0}", i));
			}
		}
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x003298B8 File Offset: 0x00327AB8
	public void method_0()
	{
		foreach (BossLocationSpawn bossLocationSpawn in Singleton<IBotGame>.Instance.BossSpawnScenario.BossSpawnWaves.Where(new Func<BossLocationSpawn, bool>(BotHalloweenWithZombies.Class342.class342_0.method_0)).ToList<BossLocationSpawn>())
		{
			bossLocationSpawn.BossChance = -1f;
			bossLocationSpawn.CalculateChance();
		}
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x00329948 File Offset: 0x00327B48
	public void method_1()
	{
		List<WildSpawnType> list = new List<WildSpawnType>
		{
			WildSpawnType.infectedAssault,
			WildSpawnType.infectedCivil,
			WildSpawnType.infectedPmc,
			WildSpawnType.infectedLaborant
		};
		List<BotDifficulty> list2 = new List<BotDifficulty>();
		list2.Add(BotDifficulty.easy);
		list2.Add(BotDifficulty.normal);
		list2.Add(BotDifficulty.hard);
		int count = 10;
		foreach (BotDifficulty difficulty in list2)
		{
			foreach (WildSpawnType role in list)
			{
				this.Spawner.AddToTargetBackup(difficulty, role, count);
			}
		}
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x00329A1C File Offset: 0x00327C1C
	public Vector3 GetNearestPursuitCenter(BotOwner owner)
	{
		for (int i = 0; i < this.ActivePursuits.Count; i++)
		{
			GClass674 gclass = this.ActivePursuits[i];
			if (gclass.TargetAllowToSpawnCrowd && gclass.Contains(owner))
			{
				return gclass.CurPosition;
			}
		}
		float num = float.MaxValue;
		GClass674 gclass2 = null;
		for (int j = 0; j < this.ActivePursuits.Count; j++)
		{
			GClass674 gclass3 = this.ActivePursuits[j];
			if (gclass3.TargetAllowToSpawnCrowd)
			{
				float num2 = gclass3.CurPosition.SqrDistance(owner.Position);
				if (num2 < num)
				{
					gclass2 = gclass3;
					num = num2;
				}
			}
		}
		if (gclass2 != null)
		{
			return gclass2.CurPosition;
		}
		return owner.Position;
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x00329AD0 File Offset: 0x00327CD0
	public void method_2(BotOwner bot)
	{
		BotHalloweenWithZombies.Class343 @class = new BotHalloweenWithZombies.Class343();
		@class.botHalloweenWithZombies_0 = this;
		@class.bot = bot;
		WildSpawnType role = @class.bot.Profile.Info.Settings.Role;
		if (role - WildSpawnType.infectedAssault <= 4)
		{
			@class.bot.GetPlayer.BeingHitAction += @class.method_0;
			@class.bot.GameEventsData.HalloweenGameEvent.OnReportSeenEnemy += @class.method_1;
		}
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x00194C40 File Offset: 0x00192E40
	public void method_3(BotOwner bot)
	{
		this.method_2(bot);
		this.method_4(bot);
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x00329B50 File Offset: 0x00327D50
	public void method_4(BotOwner bot)
	{
		GClass674 gclass = null;
		float num = float.MaxValue;
		Vector3 position = bot.Position;
		foreach (GClass674 gclass2 in this.ActivePursuits)
		{
			if (gclass2.TargetAllowToSpawnCrowd)
			{
				float num2 = position.SqrDistance(gclass2.CallerPosition);
				if (gclass == null || num2 < num)
				{
					num = num2;
					gclass = gclass2;
				}
			}
		}
		if (gclass == null)
		{
			foreach (GClass674 gclass3 in this.ActivePursuits)
			{
				float num3 = position.SqrDistance(gclass3.CallerPosition);
				if (gclass == null || num3 < num)
				{
					num = num3;
					gclass = gclass3;
				}
			}
		}
		if (gclass != null)
		{
			gclass.AddZombie(bot);
		}
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x00329C3C File Offset: 0x00327E3C
	public void ManualUpdate()
	{
		this.BotHalloweenDistributions.ManualUpdate();
		if (!this.IsInited)
		{
			return;
		}
		if (this.ActivePursuits.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.ActivePursuits.Count; i++)
		{
			GClass674 gclass = this.ActivePursuits[i];
			if (gclass.Disposed)
			{
				this.ActivePursuits.RemoveAt(i);
				i--;
			}
			else
			{
				gclass.ManualUpdate();
			}
		}
		this.CrowdSpawn.ManualUpdate();
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x00329CBC File Offset: 0x00327EBC
	public void method_5()
	{
		if (!this.MidSessionSpawned)
		{
			GameTimerClass gameTimer = Singleton<AbstractGame>.Instance.GameTimer;
			TimeSpan t = gameTimer.SessionTime.Value.Multiply(0.5);
			if (gameTimer.PastTime >= t)
			{
				this.SpawnAction();
				this.MidSessionSpawned = true;
			}
		}
	}

	// Token: 0x06002D2B RID: 11563 RVA: 0x00194C50 File Offset: 0x00192E50
	public void Dispose()
	{
		if (!this.IsInited)
		{
			return;
		}
		this.List.OnBotAdd -= this.method_3;
	}

	// Token: 0x06002D2C RID: 11564 RVA: 0x00329D18 File Offset: 0x00327F18
	public void method_6(BotOwner zombieCaller, DamageInfoStruct damageInfo, EBodyPart bodyPart, float arg3)
	{
		if (damageInfo.Player == null)
		{
			return;
		}
		IPlayer iPlayer = damageInfo.Player.iPlayer;
		this.method_8(zombieCaller, iPlayer);
	}

	// Token: 0x06002D2D RID: 11565 RVA: 0x00194C72 File Offset: 0x00192E72
	public void method_7(BotOwner zombieCaller, IPlayer target)
	{
		this.method_8(zombieCaller, target);
	}

	// Token: 0x06002D2E RID: 11566 RVA: 0x00329D44 File Offset: 0x00327F44
	public void method_8(BotOwner zombieCaller, IPlayer target)
	{
		for (int i = 0; i < this.ActivePursuits.Count; i++)
		{
			GClass674 gclass = this.ActivePursuits[i];
			if (target == gclass.Target)
			{
				return;
			}
		}
		if (target.IsAI && target.AIData.BotOwner.Profile.Info.Settings.Role.IsInfected())
		{
			return;
		}
		GClass674 gclass2 = new GClass674(target, zombieCaller, new Action<GClass674>(this.method_9), this.HalloweenConfig);
		this.ActivePursuits.Add(gclass2);
		foreach (BotOwner botOwner in this.List.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role.IsInfected())
			{
				gclass2.AddZombie(botOwner);
			}
		}
	}

	// Token: 0x06002D2F RID: 11567 RVA: 0x00194C7C File Offset: 0x00192E7C
	public void method_9(GClass674 obj)
	{
		this.ActivePursuits.Remove(obj);
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x00329E40 File Offset: 0x00328040
	public static IEnumerable<WaveInfoClass> GetProfilesOnStart()
	{
		return new List<WaveInfoClass>
		{
			new WaveInfoClass(26, WildSpawnType.infectedAssault, BotDifficulty.easy),
			new WaveInfoClass(100, WildSpawnType.infectedAssault, BotDifficulty.normal),
			new WaveInfoClass(51, WildSpawnType.infectedAssault, BotDifficulty.hard),
			new WaveInfoClass(13, WildSpawnType.infectedCivil, BotDifficulty.easy),
			new WaveInfoClass(50, WildSpawnType.infectedCivil, BotDifficulty.normal),
			new WaveInfoClass(20, WildSpawnType.infectedLaborant, BotDifficulty.easy),
			new WaveInfoClass(64, WildSpawnType.infectedLaborant, BotDifficulty.normal),
			new WaveInfoClass(20, WildSpawnType.infectedPmc, BotDifficulty.easy),
			new WaveInfoClass(77, WildSpawnType.infectedPmc, BotDifficulty.normal),
			new WaveInfoClass(77, WildSpawnType.infectedPmc, BotDifficulty.hard)
		};
	}

	// Token: 0x04002430 RID: 9264
	[NonSerialized]
	public const string MINIMAL_INFECTED_SPAWN_TRIGGER = "MinimalInfectedBotOnStart";

	// Token: 0x04002431 RID: 9265
	[NonSerialized]
	public BotsClass List;

	// Token: 0x04002432 RID: 9266
	[NonSerialized]
	public List<GClass674> ActivePursuits = new List<GClass674>();

	// Token: 0x04002433 RID: 9267
	[NonSerialized]
	public LocationSettingsClass.Location.GClass1425 HalloweenConfig;

	// Token: 0x04002434 RID: 9268
	[NonSerialized]
	public GClass672 CrowdSpawn;

	// Token: 0x04002435 RID: 9269
	[NonSerialized]
	public GClass673 BotHalloweenDistributions;

	// Token: 0x04002436 RID: 9270
	[NonSerialized]
	public bool IsInited;

	// Token: 0x04002437 RID: 9271
	[NonSerialized]
	public BotSpawner Spawner;

	// Token: 0x04002438 RID: 9272
	[NonSerialized]
	public bool MidSessionSpawned;

	// Token: 0x0200235A RID: 9050
	[CompilerGenerated]
	[Serializable]
	public class Class342
	{
		// Token: 0x0601108A RID: 69770 RVA: 0x00231484 File Offset: 0x0022F684
		public bool method_0(BossLocationSpawn x)
		{
			return x.BossType == WildSpawnType.bossPartisan;
		}

		// Token: 0x0400D402 RID: 54274
		public static readonly BotHalloweenWithZombies.Class342 class342_0 = new BotHalloweenWithZombies.Class342();

		// Token: 0x0400D403 RID: 54275
		public static Func<BossLocationSpawn, bool> func_0;
	}

	// Token: 0x0200235B RID: 9051
	[CompilerGenerated]
	public class Class343
	{
		// Token: 0x0601108C RID: 69772 RVA: 0x00231498 File Offset: 0x0022F698
		public void method_0(DamageInfoStruct di, EBodyPart bp, float t)
		{
			this.botHalloweenWithZombies_0.method_6(this.bot, di, bp, t);
		}

		// Token: 0x0601108D RID: 69773 RVA: 0x002314AE File Offset: 0x0022F6AE
		public void method_1(IPlayer trg)
		{
			this.botHalloweenWithZombies_0.method_7(this.bot, trg);
		}

		// Token: 0x0400D404 RID: 54276
		public BotHalloweenWithZombies botHalloweenWithZombies_0;

		// Token: 0x0400D405 RID: 54277
		public BotOwner bot;
	}
}
