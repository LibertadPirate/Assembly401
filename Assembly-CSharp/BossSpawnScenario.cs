using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200057C RID: 1404
public class BossSpawnScenario
{
	// Token: 0x170007C5 RID: 1989
	// (get) Token: 0x06002D82 RID: 11650 RVA: 0x001951BF File Offset: 0x001933BF
	// (set) Token: 0x06002D83 RID: 11651 RVA: 0x001951C7 File Offset: 0x001933C7
	public BossLocationSpawn[] BossSpawnWaves { get; set; }

	// Token: 0x170007C6 RID: 1990
	// (get) Token: 0x06002D84 RID: 11652 RVA: 0x001951D0 File Offset: 0x001933D0
	// (set) Token: 0x06002D85 RID: 11653 RVA: 0x001951D8 File Offset: 0x001933D8
	public bool HaveSectants { get; set; }

	// Token: 0x06002D86 RID: 11654 RVA: 0x001951E1 File Offset: 0x001933E1
	public static BossSpawnScenario smethod_0(BossLocationSpawn[] bossWaves, Action<BossLocationSpawn> spawnBossAction)
	{
		BossSpawnScenario bossSpawnScenario = new BossSpawnScenario();
		bossSpawnScenario.method_0(bossWaves);
		bossSpawnScenario.SpawnBossAction = spawnBossAction;
		return bossSpawnScenario;
	}

	// Token: 0x06002D87 RID: 11655 RVA: 0x0032AC0C File Offset: 0x00328E0C
	public void method_0(BossLocationSpawn[] bossWaves)
	{
		if (bossWaves != null)
		{
			foreach (BossLocationSpawn bossLocationSpawn in bossWaves)
			{
				bossLocationSpawn.Init();
				if (bossLocationSpawn.ShallSpawn && bossLocationSpawn.BossType.IsSectant())
				{
					this.HaveSectants = true;
				}
				List<WaveInfoClass> usingTypes = bossLocationSpawn.GetUsingTypes();
				this.BotsCountProfiles.AddRange(usingTypes);
			}
		}
		this.BossSpawnWaves = bossWaves;
		if (this.BossSpawnWaves != null)
		{
			BossLocationSpawn[] bossSpawnWaves = this.BossSpawnWaves;
			for (int i = 0; i < bossSpawnWaves.Length; i++)
			{
			}
		}
		this.QuestsSpanws = new GClass675(new Action<BossLocationSpawn>(this.method_5));
	}

	// Token: 0x06002D88 RID: 11656 RVA: 0x0032ACA0 File Offset: 0x00328EA0
	public void Run(List<BotZone> pmcZones, EBotsSpawnMode spawnMode = EBotsSpawnMode.Anyway)
	{
		this.QuestsSpanws.Run();
		if (this.BossSpawnWaves == null)
		{
			return;
		}
		this.method_1(pmcZones);
		if (!this.IsSubscribed)
		{
			foreach (BossLocationSpawn bossLocationSpawn in this.BossSpawnWaves)
			{
				if (bossLocationSpawn.TriggerType != SpawnTriggerType.none)
				{
					this.method_3(bossLocationSpawn, null);
				}
			}
			this.IsSubscribed = true;
		}
		if (spawnMode == EBotsSpawnMode.AfterGameStarted)
		{
			BossLocationSpawn[] bossSpawnWaves = this.BossSpawnWaves;
			for (int i = 0; i < bossSpawnWaves.Length; i++)
			{
				bossSpawnWaves[i].ShouldSpawnByKarma();
			}
		}
		foreach (BossLocationSpawn bossLocationSpawn2 in this.BossSpawnWaves)
		{
			if (spawnMode == EBotsSpawnMode.Anyway)
			{
				if (bossLocationSpawn2.Time >= 0f)
				{
					this.method_2(bossLocationSpawn2);
				}
				else if (bossLocationSpawn2.TriggerType == SpawnTriggerType.none)
				{
					this.method_5(bossLocationSpawn2);
				}
			}
			else if (spawnMode == EBotsSpawnMode.AfterGameStarted)
			{
				this.method_2(bossLocationSpawn2);
			}
			else if (bossLocationSpawn2.IsStartWave())
			{
				this.method_5(bossLocationSpawn2);
			}
		}
	}

	// Token: 0x06002D89 RID: 11657 RVA: 0x0032AD84 File Offset: 0x00328F84
	public void method_1(List<BotZone> pmcZones)
	{
		List<string> list = new List<string>();
		int i;
		foreach (BotZone botZone in pmcZones)
		{
			for (i = 0; i < botZone.SpawnPoints.Length; i++)
			{
				if (botZone.SpawnPoints[i].Categories.ContainBotPmcCategory())
				{
					list.Add(botZone.name);
				}
			}
		}
		list.Shuffle<string>();
		i = 0;
		foreach (BossLocationSpawn bossLocationSpawn in this.BossSpawnWaves.Where(new Func<BossLocationSpawn, bool>(BossSpawnScenario.Class344.class344_0.method_0)))
		{
			if (i >= list.Count)
			{
				Debug.LogError("Not enough bosszones for all pmc waves. Add more spawn zones with pmc points. Some waves would have empty zone field.");
				break;
			}
			bossLocationSpawn.BossZone = list[i];
			i++;
		}
	}

	// Token: 0x06002D8A RID: 11658 RVA: 0x0032AE98 File Offset: 0x00329098
	public void method_2(BossLocationSpawn wave)
	{
		BossSpawnScenario.Class345 @class = new BossSpawnScenario.Class345();
		@class.wave = wave;
		@class.bossSpawnScenario_0 = this;
		if (@class.wave.Time > 0f)
		{
			@class.timer = null;
			if (!@class.wave.ShallSpawn)
			{
				return;
			}
			@class.timer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)@class.wave.Time), false);
			this.Timers.Add(@class.timer);
			@class.timer.OnTimer += @class.method_0;
		}
	}

	// Token: 0x06002D8B RID: 11659 RVA: 0x0032AF30 File Offset: 0x00329130
	public void method_3(BossLocationSpawn wave, [CanBeNull] GClass641.IBotTimer timer)
	{
		BossSpawnScenario.Class346 @class = new BossSpawnScenario.Class346();
		@class.bossSpawnScenario_0 = this;
		@class.wave = wave;
		@class.timer = timer;
		switch (@class.wave.TriggerType)
		{
		case SpawnTriggerType.interactObject:
			@class.delActions = null;
			@class.delActions = new BotEventHandler.GDelegate30(@class.method_1);
			Singleton<BotEventHandler>.Instance.OnInteractObject += @class.delActions;
			return;
		case SpawnTriggerType.byQuest:
			this.QuestsSpanws.AddWave(@class.wave);
			return;
		case SpawnTriggerType.botEvent:
			@class.onEvent = null;
			@class.onEvent = new Action<string>(@class.method_0);
			Singleton<BotEventHandler>.Instance.OnEvent += @class.onEvent;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002D8C RID: 11660 RVA: 0x001951F6 File Offset: 0x001933F6
	public bool method_4(BossLocationSpawn wave, string trgId, [CanBeNull] GClass641.IBotTimer timer)
	{
		if ((string.IsNullOrEmpty(wave.TriggerId) || wave.TriggerId == trgId) && !wave.Activated)
		{
			if (timer != null)
			{
				this.Timers.Remove(timer);
			}
			this.method_5(wave);
			return true;
		}
		return false;
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x0032AFE0 File Offset: 0x003291E0
	public void method_5(BossLocationSpawn wave)
	{
		BossSpawnScenario.Class347 @class = new BossSpawnScenario.Class347();
		@class.bossSpawnScenario_0 = this;
		@class.wave = wave;
		if (!@class.wave.ShallSpawn)
		{
			return;
		}
		@class.wave.Activated = true;
		if (@class.wave.Delay > 1f)
		{
			StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)@class.wave.Delay), false).OnTimer += @class.method_0;
			return;
		}
		this.SpawnBossAction(@class.wave);
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x0032B074 File Offset: 0x00329274
	public void Stop()
	{
		foreach (GClass641.IBotTimer botTimer in this.Timers)
		{
			botTimer.Stop(false);
		}
	}

	// Token: 0x0400245F RID: 9311
	[NonSerialized]
	public List<GClass641.IBotTimer> Timers = new List<GClass641.IBotTimer>();

	// Token: 0x04002460 RID: 9312
	[NonSerialized]
	public Action<BossLocationSpawn> SpawnBossAction;

	// Token: 0x04002461 RID: 9313
	public readonly List<WaveInfoClass> BotsCountProfiles = new List<WaveInfoClass>();

	// Token: 0x04002463 RID: 9315
	[NonSerialized]
	public GClass675 QuestsSpanws;

	// Token: 0x04002465 RID: 9317
	[NonSerialized]
	public bool IsSubscribed;

	// Token: 0x0200235C RID: 9052
	[CompilerGenerated]
	[Serializable]
	public class Class344
	{
		// Token: 0x06011090 RID: 69776 RVA: 0x002314D6 File Offset: 0x0022F6D6
		public bool method_0(BossLocationSpawn wave)
		{
			return wave.BossType.IsPmcBot() && wave.Time < 0f && wave.BornZone.IsNullOrEmpty<char>();
		}

		// Token: 0x0400D406 RID: 54278
		public static readonly BossSpawnScenario.Class344 class344_0 = new BossSpawnScenario.Class344();

		// Token: 0x0400D407 RID: 54279
		public static Func<BossLocationSpawn, bool> func_0;
	}

	// Token: 0x0200235D RID: 9053
	[CompilerGenerated]
	public class Class345
	{
		// Token: 0x06011092 RID: 69778 RVA: 0x00231507 File Offset: 0x0022F707
		public void method_0()
		{
			if (!this.wave.Activated)
			{
				this.bossSpawnScenario_0.Timers.Remove(this.timer);
				this.bossSpawnScenario_0.method_5(this.wave);
			}
		}

		// Token: 0x0400D408 RID: 54280
		public BossLocationSpawn wave;

		// Token: 0x0400D409 RID: 54281
		public BossSpawnScenario bossSpawnScenario_0;

		// Token: 0x0400D40A RID: 54282
		public GClass641.IBotTimer timer;
	}

	// Token: 0x0200235E RID: 9054
	[CompilerGenerated]
	public class Class346
	{
		// Token: 0x06011094 RID: 69780 RVA: 0x00231546 File Offset: 0x0022F746
		public void method_0(string eventId)
		{
			if (this.bossSpawnScenario_0.method_4(this.wave, eventId, this.timer))
			{
				Singleton<BotEventHandler>.Instance.OnEvent -= this.onEvent;
			}
		}

		// Token: 0x06011095 RID: 69781 RVA: 0x00231572 File Offset: 0x0022F772
		public void method_1(string eventId, Vector3 position)
		{
			if (this.bossSpawnScenario_0.method_4(this.wave, eventId, this.timer))
			{
				Singleton<BotEventHandler>.Instance.OnInteractObject -= this.delActions;
			}
		}

		// Token: 0x0400D40B RID: 54283
		public BossSpawnScenario bossSpawnScenario_0;

		// Token: 0x0400D40C RID: 54284
		public BossLocationSpawn wave;

		// Token: 0x0400D40D RID: 54285
		public GClass641.IBotTimer timer;

		// Token: 0x0400D40E RID: 54286
		public Action<string> onEvent;

		// Token: 0x0400D40F RID: 54287
		public BotEventHandler.GDelegate30 delActions;
	}

	// Token: 0x0200235F RID: 9055
	[CompilerGenerated]
	public class Class347
	{
		// Token: 0x06011097 RID: 69783 RVA: 0x002315A6 File Offset: 0x0022F7A6
		public void method_0()
		{
			this.bossSpawnScenario_0.SpawnBossAction(this.wave);
		}

		// Token: 0x0400D410 RID: 54288
		public BossSpawnScenario bossSpawnScenario_0;

		// Token: 0x0400D411 RID: 54289
		public BossLocationSpawn wave;
	}
}
