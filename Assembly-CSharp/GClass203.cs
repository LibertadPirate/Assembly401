using System;
using EFT;

// Token: 0x02000144 RID: 324
public class GClass203 : GClass200<GClass26>
{
	// Token: 0x06000887 RID: 2183 RVA: 0x0017B014 File Offset: 0x00179214
	public GClass203(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(bot);
		this.Gclass274_0 = new GClass274(bot);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x002881A4 File Offset: 0x002863A4
	public override void UpdateNodeByBrain(GClass26 data)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.DogFight.Fight();
		this.BotOwner_0.SetPose(0.5f);
		this.BotOwner_0.Sprint(false, true);
		if (goalEnemy == null || !goalEnemy.CanShoot || !goalEnemy.IsVisible)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			base.method_0(true);
			return;
		}
		if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
			return;
		}
		if (this.BotOwner_0.Settings.FileSettings.Grenade.CAN_THROW_FROM_ANY_PLACE && this.Gclass274_0.UpdateTryThrow())
		{
			return;
		}
		this.BotOwner_0.Steering.LookToPoint(goalEnemy.CurrPosition);
		if (this.BotOwner_0.DoorOpener.DogFightHaveNearestDoor())
		{
			this.BotOwner_0.Mover.Stop();
		}
		this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
	}

	// Token: 0x0400077F RID: 1919
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x04000780 RID: 1920
	[NonSerialized]
	public GClass274 Gclass274_0;
}
