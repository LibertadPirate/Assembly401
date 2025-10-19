using System;
using EFT;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class GClass198 : GClass177<GClass26>
{
	// Token: 0x060008AE RID: 2222 RVA: 0x0017B208 File Offset: 0x00179408
	public GClass198(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(bot);
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00289178 File Offset: 0x00287378
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		if (this.BotOwner_0.GetPlayer.MovementContext.IsInPronePose && this.BotOwner_0.GetPlayer.PoseLevel <= 0f)
		{
			this.Bool_0 = true;
		}
		else
		{
			if (this.Float_0 < Time.time)
			{
				this.Float_0 = Time.time + 2f;
				this.BotOwner_0.BotLay.TryLay();
			}
			if (this.Float_1 < Time.time)
			{
				this.Bool_0 = !this.Bool_0;
				this.Float_1 = Time.time + 6f;
			}
		}
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.NeedToReload())
			{
				this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryReload(null);
				return;
			}
		}
		else
		{
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
			{
				this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
			}
			if (!this.BotOwner_0.WeaponManager.HaveBullets)
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
				return;
			}
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.BotOwner_0.DangerPointsData.CheckDangerPoints(4f);
			this.method_0();
			return;
		}
		if (!goalEnemy.IsVisible)
		{
			this.method_0();
			return;
		}
		if (goalEnemy.CanShoot)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
			return;
		}
		if (this.Float_2 < Time.time && this.Bool_0)
		{
			this.Float_2 = Time.time + 2f;
			this.BotOwner_0.Steering.LookToDirection(goalEnemy.Direction);
		}
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0017B224 File Offset: 0x00179424
	public void method_0()
	{
		if (this.Bool_0)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
	}

	// Token: 0x04000797 RID: 1943
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x04000798 RID: 1944
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000799 RID: 1945
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400079A RID: 1946
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x0400079B RID: 1947
	[NonSerialized]
	public float Float_2;
}
