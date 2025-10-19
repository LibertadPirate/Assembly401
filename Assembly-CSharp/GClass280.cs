using System;
using EFT;

// Token: 0x0200019B RID: 411
public class GClass280 : GClass177<GClass26>
{
	// Token: 0x060009B7 RID: 2487 RVA: 0x0017BEC0 File Offset: 0x0017A0C0
	public GClass280(BotOwner bot) : base(bot)
	{
		this.Gclass180_0 = new GClass180(bot);
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x0028E130 File Offset: 0x0028C330
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Stationary.Taken)
		{
			this.BotOwner_0.WeaponManager.Stationary.Take();
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CheckAmmonProcess())
		{
			this.BotOwner_0.StopMove();
			if (this.BotOwner_0.WeaponManager.Stationary.IsEnemyAtSector(this.BotOwner_0.WeaponManager.Stationary.CurLink) && this.method_0())
			{
				this.Gclass180_0.UpdateNodeByBrain(data as GClass27);
			}
		}
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x0017BED5 File Offset: 0x0017A0D5
	public bool method_0()
	{
		return this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x04000823 RID: 2083
	[NonSerialized]
	public GClass180 Gclass180_0;
}
