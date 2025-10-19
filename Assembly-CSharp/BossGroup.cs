using System;
using System.Collections.Generic;
using EFT;

// Token: 0x02000453 RID: 1107
public class BossGroup
{
	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x060023F9 RID: 9209 RVA: 0x0018EE92 File Offset: 0x0018D092
	public BotOwner Boss
	{
		get
		{
			return this.Boss_1;
		}
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x0018EE9A File Offset: 0x0018D09A
	public BossGroup(BotOwner boss)
	{
		this.Boss_1 = boss;
		this.Boss_1.Boss.OnBossDead += this.method_0;
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x003073DC File Offset: 0x003055DC
	public void method_0(BotOwner boss, List<BotOwner> followers)
	{
		if (followers.Count <= 1)
		{
			return;
		}
		BotOwner botOwner = followers.RandomElement<BotOwner>();
		if (botOwner.IsRole(boss.Profile.Info.Settings.Role))
		{
			botOwner.Boss.SetBoss(followers.Count - 1);
			botOwner.Boss.OnBossDead += this.method_0;
		}
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x0018EEC5 File Offset: 0x0018D0C5
	public void Dispose()
	{
		if (this.Boss_1 != null && this.Boss_1.Boss != null)
		{
			this.Boss_1.Boss.OnBossDead -= this.method_0;
		}
	}

	// Token: 0x04001979 RID: 6521
	[NonSerialized]
	public BotOwner Boss_1;
}
