using System;
using EFT;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class GClass223 : GClass222
{
	// Token: 0x060008F1 RID: 2289 RVA: 0x0017B573 File Offset: 0x00179773
	public GClass223(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(this.BotOwner_0);
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0028A5B0 File Offset: 0x002887B0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Sprint(false, true);
		this.NotMovingCheck();
		base.method_6();
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			flag = true;
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
		else if (!goalEnemy.IsVisible && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeSense >= 5f)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
		else
		{
			this.BotOwner_0.Steering.LookToPoint(goalEnemy.CurrPosition);
		}
		if (this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.BotOwner_0.SetTargetMoveSpeed(1f);
			this.BotOwner_0.SetPose(1f);
			bool flag2 = this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null);
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
			{
				if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.NeedToReload())
				{
					this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryReload(null);
				}
			}
			else if (!this.BotOwner_0.WeaponManager.HaveBullets)
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
			}
			if (flag2 && goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return;
			}
			if (flag2)
			{
				this.method_7();
				return;
			}
		}
		else
		{
			if (!flag)
			{
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
			}
			this.BotOwner_0.StopMove();
			this.BotOwner_0.SetPose(0f);
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0017B58D File Offset: 0x0017978D
	public void method_7()
	{
		this.BotOwner_0.StopMove();
	}

	// Token: 0x040007C7 RID: 1991
	[NonSerialized]
	public GClass178 Gclass178_0;
}
