using System;
using EFT;

// Token: 0x02000154 RID: 340
public class GClass209 : GClass208
{
	// Token: 0x060008BB RID: 2235 RVA: 0x0017B2A7 File Offset: 0x001794A7
	public GClass209(BotOwner bot) : base(bot, 5f)
	{
		this.Gclass178_0 = new GClass183(bot);
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0017B2C1 File Offset: 0x001794C1
	public override void UpdateNodeByBrain(GClass29 data)
	{
		base.UpdateNodeByBrain(data);
		this.AimingAndShoot(data);
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0028992C File Offset: 0x00287B2C
	public virtual void AimingAndShoot(GClass26 data)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
		{
			this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
		}
		if (goalEnemy != null && goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
			return;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x040007A8 RID: 1960
	[NonSerialized]
	public GClass178 Gclass178_0;
}
