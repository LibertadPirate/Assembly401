using System;
using EFT;

// Token: 0x02000171 RID: 369
public class GClass228 : GClass200<GClass31>
{
	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x0017B959 File Offset: 0x00179B59
	public virtual bool UseZigZag
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x0017B95C File Offset: 0x00179B5C
	public GClass228(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x0028B1EC File Offset: 0x002893EC
	public override void UpdateNodeByBrain(GClass31 data)
	{
		bool flag = base.method_0(true) != DoorInteractionStatus.OpeningDoor;
		this.BotOwner_0.BotLight.TurnOff(true, false);
		ShootPointClass shootPointClass = null;
		bool flag2;
		if (flag2 = (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack) || this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect)))
		{
			shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		}
		if (shootPointClass == null)
		{
			flag2 = false;
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Mind.DIST_TO_STOP_RUN_ENEMY)
		{
			this.BotOwner_0.DangerPointsData.SetAllDangerNull();
		}
		CoverShootType shootType = flag2 ? CoverShootType.shoot : CoverShootType.hide;
		if (data != null)
		{
			this.BotOwner_0.SetPose(1f);
			this.BotOwner_0.SetTargetMoveSpeed(1f);
			this.BotOwner_0.Steering.LookToMovingDirection();
			this.BotOwner_0.Memory.SetCoverPoints(data.Point, "");
			this.BotOwner_0.GoToPoint(data.Point);
			this.BotOwner_0.Sprint(!flag, true);
			if (this.BotOwner_0.Mover.IsComeTo(0.6f, true, data.Point))
			{
				this.BotOwner_0.Sprint(false, false);
				this.BotOwner_0.Memory.ComeToPoint();
				return;
			}
		}
		else
		{
			this.BotOwner_0.BotRun.Run(shootType, shootPointClass, this.BotOwner_0.Settings.FileSettings.Cover.CHANGE_RUN_TO_COVER_SEC, flag, this.CanChangeDecision, this.UseZigZag);
		}
	}

	// Token: 0x040007DC RID: 2012
	public bool CanChangeDecision = true;
}
