using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000578 RID: 1400
public class BotsMinotaurLabirint
{
	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x06002D58 RID: 11608 RVA: 0x00194F4A File Offset: 0x0019314A
	public Vector3? ControlPosition
	{
		get
		{
			return this.ControlPosition_1;
		}
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x0032A278 File Offset: 0x00328478
	public void Init(BotOwner bot, BotsController bots)
	{
		if (this.IsInited)
		{
			return;
		}
		this.Bots = bots;
		this.Bots.Bots.OnBotAdd += this.method_0;
		this.Bots.Bots.OnBotRemove += this.method_2;
		this.IsInited = true;
		this.Bot = bot;
		this.Bot.BotsGroup.OnReportEnemy += this.method_4;
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x0032A2F8 File Offset: 0x003284F8
	public void method_0(BotOwner obj)
	{
		if (obj.Profile.Info.Settings.Role == WildSpawnType.tagillaHelperAgro)
		{
			obj.BotsGroup.OnReportEnemy += this.method_3;
			obj.Memory.OnGoalEnemyChanged += this.method_1;
		}
		if (obj.Profile.Info.Settings.Role == WildSpawnType.bossKillaAgro)
		{
			obj.BotsGroup.OnReportEnemy += this.method_4;
		}
	}

	// Token: 0x06002D5B RID: 11611 RVA: 0x0032A37C File Offset: 0x0032857C
	public void method_1(BotOwner obj)
	{
		if (this.NextSendToBossInfo > Time.time)
		{
			return;
		}
		this.NextSendToBossInfo = Time.time + 3f;
		EnemyInfo goalEnemy = obj.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		foreach (BotOwner botOwner in this.Bots.Bots.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.bossTagillaAgro || botOwner.Profile.Info.Settings.Role == WildSpawnType.bossKillaAgro)
			{
				botOwner.BotsGroup.ReportAboutEnemy(goalEnemy.Person, EEnemyPartVisibleType.Sence, botOwner);
			}
		}
	}

	// Token: 0x06002D5C RID: 11612 RVA: 0x0032A444 File Offset: 0x00328644
	public void method_2(BotOwner obj)
	{
		if (obj.Profile.Info.Settings.Role == WildSpawnType.tagillaHelperAgro)
		{
			obj.BotsGroup.OnReportEnemy -= this.method_3;
			obj.Memory.OnGoalEnemyChanged -= this.method_1;
		}
		if (obj.Profile.Info.Settings.Role == WildSpawnType.bossKillaAgro)
		{
			obj.BotsGroup.OnReportEnemy -= this.method_4;
		}
	}

	// Token: 0x06002D5D RID: 11613 RVA: 0x0032A4C8 File Offset: 0x003286C8
	public void method_3(IPlayer enemy, Vector3 enemypos, Vector3 weaponrootlast, EEnemyPartVisibleType isvisibleonlybysense, BotOwner reporter)
	{
		if (this.NextSendToBossInfo > Time.time)
		{
			return;
		}
		EnemyInfo enemyInfo;
		if (reporter.EnemiesController.EnemyInfos.TryGetValue(enemy, out enemyInfo) && Time.time - enemyInfo.PersonalLastSeenTime > 10f)
		{
			return;
		}
		this.NextSendToBossInfo = Time.time + 3f;
		float num;
		if (!this.LastEnemySeenByHelpers.TryGetValue(enemy.Id, out num))
		{
			this.LastEnemySeenByHelpers.Add(enemy.Id, Time.time);
		}
		else
		{
			this.LastEnemySeenByHelpers[enemy.Id] = Time.time;
		}
		foreach (BotOwner botOwner in this.Bots.Bots.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.bossTagillaAgro || botOwner.Profile.Info.Settings.Role == WildSpawnType.bossKillaAgro)
			{
				botOwner.BotsGroup.ReportAboutEnemy(enemy, EEnemyPartVisibleType.Sence, botOwner);
			}
		}
	}

	// Token: 0x06002D5E RID: 11614 RVA: 0x0032A5E8 File Offset: 0x003287E8
	public void method_4(IPlayer enemy, Vector3 enemypos, Vector3 weaponrootlast, EEnemyPartVisibleType isvisibleonlybysense, BotOwner reporter)
	{
		if (this.NextSendInfo > Time.time)
		{
			return;
		}
		EnemyInfo enemyInfo;
		if (reporter.EnemiesController.EnemyInfos.TryGetValue(enemy, out enemyInfo) && Time.time - enemyInfo.PersonalLastSeenTime > 10f)
		{
			return;
		}
		this.NextSendInfo = Time.time + 3f;
		foreach (BotOwner botOwner in this.Bots.Bots.BotOwners)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.tagillaHelperAgro)
			{
				botOwner.BotsGroup.ReportAboutEnemy(enemy, EEnemyPartVisibleType.Sence, botOwner);
			}
		}
	}

	// Token: 0x06002D5F RID: 11615 RVA: 0x0032A6AC File Offset: 0x003288AC
	public void Dispose()
	{
		if (this.Bots != null && this.Bots.Bots != null)
		{
			this.Bots.Bots.OnBotAdd -= this.method_0;
			this.Bots.Bots.OnBotRemove -= this.method_2;
		}
		if (this.Bot != null)
		{
			this.Bot.BotsGroup.OnReportEnemy -= this.method_4;
		}
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x0032A730 File Offset: 0x00328930
	public bool IsHelpersSeen(int enemyId, float period = 2f)
	{
		float num;
		return this.LastEnemySeenByHelpers.TryGetValue(enemyId, out num) && Time.time - num < period;
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x00194F52 File Offset: 0x00193152
	public void ReportInfo(IPlayer enemyPerson, BotOwner reporter)
	{
		this.method_3(enemyPerson, enemyPerson.Position, enemyPerson.Position, EEnemyPartVisibleType.Visible, reporter);
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x00194F69 File Offset: 0x00193169
	public void TagillaDeath(BotOwner obj)
	{
		if (this.IsBossDeath)
		{
			return;
		}
		this.IsBossDeath = true;
		this.ControlPosition_1 = new Vector3?(obj.Position);
		Singleton<BotEventHandler>.Instance.AnyEvent("EVENT_FOR_KILLA");
	}

	// Token: 0x0400244C RID: 9292
	[NonSerialized]
	public BotOwner Bot;

	// Token: 0x0400244D RID: 9293
	public const string EVENT_FOR_KILLA = "EVENT_FOR_KILLA";

	// Token: 0x0400244E RID: 9294
	[NonSerialized]
	public bool IsInited;

	// Token: 0x0400244F RID: 9295
	[NonSerialized]
	public bool IsBossDeath;

	// Token: 0x04002450 RID: 9296
	[NonSerialized]
	public Vector3? ControlPosition_1;

	// Token: 0x04002451 RID: 9297
	[NonSerialized]
	public float NextSendInfo;

	// Token: 0x04002452 RID: 9298
	[NonSerialized]
	public float NextSendToBossInfo;

	// Token: 0x04002453 RID: 9299
	[NonSerialized]
	public BotsController Bots;

	// Token: 0x04002454 RID: 9300
	[NonSerialized]
	public Dictionary<int, float> LastEnemySeenByHelpers = new Dictionary<int, float>();

	// Token: 0x04002455 RID: 9301
	public const float SEEN_TOO_LONG_TIME_AGO = 10f;
}
