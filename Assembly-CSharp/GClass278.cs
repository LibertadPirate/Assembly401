using System;
using EFT;
using UnityEngine;

// Token: 0x0200014E RID: 334
public class GClass278 : GClass277
{
	// Token: 0x060008A7 RID: 2215 RVA: 0x0017B1F6 File Offset: 0x001793F6
	public GClass278(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00288BE8 File Offset: 0x00286DE8
	public override void UpdateNodeByBrain(GClass28 data)
	{
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.StopMove();
		if (data != null && data.FinishTime < Time.time)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return;
		}
		this.method_13();
		this.method_12();
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			if (this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER && this.BotOwner_0.BotLay.IsLay)
			{
				if (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER_DIST_LOOK_TO_ENEMY)
				{
					this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
				}
			}
			else
			{
				this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
			}
		}
		else if ((this.BotOwner_0.Memory.GoalEnemy == null || this.BotOwner_0.Memory.GoalEnemy.IsVisible || !this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER || !this.BotOwner_0.BotLay.IsLay || this.BotOwner_0.Memory.GoalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER_DIST_LOOK_TO_ENEMY) && this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER_DIST_LOOK_TO_ENEMY < 0f)
		{
			this.Look();
		}
		if (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Ambush) && base.CustomNavigationPoint_0 != null)
		{
			this.BotOwner_0.BotLight.TurnOff(true, false);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.BotOwner_0.Settings.FileSettings.Cover.CAN_LAY_TO_COVER)
			{
				if (!this.BotOwner_0.BotLay.TryLay())
				{
					this.BotOwner_0.SetPose(0.1f);
					return;
				}
			}
			else if (this.BotOwner_0.Settings.FileSettings.Cover.SIT_DOWN_WHEN_HOLDING)
			{
				this.BotOwner_0.SetPose(0.1f);
				return;
			}
		}
		else if (this.BotOwner_0.Settings.FileSettings.Cover.SIT_DOWN_WHEN_HOLDING)
		{
			this.BotOwner_0.SetPose(0.1f);
		}
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00288EB8 File Offset: 0x002870B8
	public void method_12()
	{
		if (this.Float_11 > Time.time)
		{
			return;
		}
		this.Float_11 = Time.time + 2f;
		if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
		}
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00288F0C File Offset: 0x0028710C
	public virtual void Look()
	{
		if (this.BotOwner_0.NeutralsCheskData.ClosestsVisible != null && this.BotOwner_0.NeutralsCheskData.IsInPeriod())
		{
			this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.NeutralsCheskData.ClosestsVisible.Position + Vector3.up);
			return;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(this.BotOwner_0.Memory.CurCustomCoverPoint);
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00288F90 File Offset: 0x00287190
	public void method_13()
	{
		if (this.Float_10 > Time.time)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return;
		}
		this.Float_10 = Time.time + 1f;
		float num = (float)this.BotOwner_0.WeaponManager.Reload.BulletCount / (float)this.BotOwner_0.WeaponManager.Reload.MaxBulletCount;
		if (num < 0.1f)
		{
			this.BotOwner_0.WeaponManager.Reload.TryReload();
			return;
		}
		if (num < 0.5f)
		{
			if (this.BotOwner_0.Memory.HaveEnemy)
			{
				if (Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupOwner.EnemyLastSeenTimeReal > 5f)
				{
					this.BotOwner_0.WeaponManager.Reload.TryReload();
				}
			}
			else
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
			}
		}
		if (!this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.NeedToReload())
		{
			this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryReload(null);
		}
	}

	// Token: 0x04000793 RID: 1939
	[NonSerialized]
	public float Float_10;

	// Token: 0x04000794 RID: 1940
	[NonSerialized]
	public float Float_11;
}
