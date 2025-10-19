using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003B9 RID: 953
public class GClass473 : BotEnemiesController
{
	// Token: 0x06001EC8 RID: 7880 RVA: 0x0018B684 File Offset: 0x00189884
	public GClass473([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x002F0CD8 File Offset: 0x002EEED8
	public override EnemyInfo AddNew(BotsGroup botsGroup, IPlayer enemy, BotSettingsClass groupInfo)
	{
		GClass473.Class239 @class = new GClass473.Class239();
		@class.gclass473_0 = this;
		@class.enemy = enemy;
		@class.enemyInfo = new GClass541(botsGroup, @class.enemy, this.BotOwner_0, groupInfo);
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 3f, new Action(@class.method_0));
		return @class.enemyInfo;
	}

	// Token: 0x020022AF RID: 8879
	[CompilerGenerated]
	public class Class239
	{
		// Token: 0x06010ED6 RID: 69334 RVA: 0x00645D4C File Offset: 0x00643F4C
		public void method_0()
		{
			if (this.gclass473_0.BotOwner_0.BotFollower.HaveBoss && this.gclass473_0.BotOwner_0.BotFollower.BossToFollow.IsAI)
			{
				ZyriachyBossLogicClass zyriachyBossLogicClass = this.gclass473_0.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.Boss.BossLogic as ZyriachyBossLogicClass;
				if (zyriachyBossLogicClass != null && zyriachyBossLogicClass.HaveHitFrom(this.enemy.Id))
				{
					this.enemyInfo.SetGetHitFrom();
				}
			}
		}

		// Token: 0x0400D15C RID: 53596
		public GClass473 gclass473_0;

		// Token: 0x0400D15D RID: 53597
		public IPlayer enemy;

		// Token: 0x0400D15E RID: 53598
		public GClass541 enemyInfo;
	}
}
