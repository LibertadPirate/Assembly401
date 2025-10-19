using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000439 RID: 1081
public class BotSecondWeaponData : GClass429
{
	// Token: 0x170005B5 RID: 1461
	// (get) Token: 0x06002327 RID: 8999 RVA: 0x0018E24D File Offset: 0x0018C44D
	public bool HaveSecondWeapon
	{
		get
		{
			return !(this.BotOwner_0 == null) && this.BotOwner_0.WeaponManager != null && this.BotOwner_0.WeaponManager.Selector.CanChangeToSecondWeapons;
		}
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x0018E281 File Offset: 0x0018C481
	public BotSecondWeaponData(BotOwner owner) : base(owner)
	{
		this.CanUse = this.BotOwner_0.Settings.FileSettings.Patrol.CAN_WATCH_SECOND_WEAPON;
	}

	// Token: 0x06002329 RID: 9001 RVA: 0x00305444 File Offset: 0x00303644
	public void StartDo(GClass413 closest)
	{
		if (!this.CanUse)
		{
			return;
		}
		this.BotOwner_0.WeaponManager.UpdateWeaponsList();
		if (this.NextPossibleUseTime <= Time.time && this.HaveSecondWeapon)
		{
			this.ShallStart = true;
			this.LookTo = closest.GetAnother(this.BotOwner_0);
			return;
		}
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x0018E2C0 File Offset: 0x0018C4C0
	public bool HaveActions()
	{
		return this.ShallStart;
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x0030549C File Offset: 0x0030369C
	public void ManualUpdate()
	{
		if (!this.CanUse)
		{
			return;
		}
		if (this.AmmoActionTime < Time.time)
		{
			this.AmmoActionTime = float.MaxValue;
			if (GClass856.IsTrue100(50f))
			{
				this.BotOwner_0.WeaponManager.ShootController.CheckAmmo();
			}
			else
			{
				this.BotOwner_0.WeaponManager.ShootController.ExamineWeapon();
			}
			this.ReturnToMainTime = Time.time + 2f;
		}
		if (this.ReturnToMainTime < Time.time)
		{
			if (this.BotOwner_0.WeaponManager.Selector.ChangeToMain())
			{
				this.AmmoActionTime = float.MaxValue;
				this.ReturnToMainTime = float.MaxValue;
				this.ShallStart = false;
			}
			else
			{
				this.BotOwner_0.WeaponManager.CheckWeaponReady();
			}
		}
		if (this.LookTo != null && !(this.BotOwner_0 == null))
		{
			Vector3 point = this.LookTo.Position + BotOwner.STAY_HEIGHT;
			this.BotOwner_0.Steering.LookToPoint(point);
			this.BotOwner_0.StopMove();
			if (this.NextPossibleUseTime < Time.time)
			{
				this.Apply();
				this.method_0();
			}
			return;
		}
		this.AmmoActionTime = float.MaxValue;
		this.ReturnToMainTime = float.MaxValue;
		this.ShallStart = false;
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x0018E2C8 File Offset: 0x0018C4C8
	public void Activate()
	{
		this.NextPossibleUseTime = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.WATCH_SECOND_WEAPON_PERIOD) + 90f;
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x0018E2FB File Offset: 0x0018C4FB
	public void method_0()
	{
		this.NextPossibleUseTime = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.WATCH_SECOND_WEAPON_PERIOD);
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x0018E328 File Offset: 0x0018C528
	public void Apply()
	{
		if (!this.CanUse)
		{
			return;
		}
		if (!this.HaveSecondWeapon)
		{
			this.ShallStart = false;
			return;
		}
		this.BotOwner_0.WeaponManager.Selector.ChangeToSecond(new Action<Result<IHandsController>>(this.method_1));
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x0018E365 File Offset: 0x0018C565
	[CompilerGenerated]
	public void method_1(Result<IHandsController> x)
	{
		if (x.Succeed)
		{
			this.AmmoActionTime = Time.time + 1f;
		}
	}

	// Token: 0x0400190F RID: 6415
	[NonSerialized]
	public const float START_TIME_OFFSET = 90f;

	// Token: 0x04001910 RID: 6416
	[NonSerialized]
	public const float DELAY_BEFORE_ACTION = 1f;

	// Token: 0x04001911 RID: 6417
	[NonSerialized]
	public const float DELAY_ACTION_TIME = 2f;

	// Token: 0x04001912 RID: 6418
	[NonSerialized]
	public float NextPossibleUseTime;

	// Token: 0x04001913 RID: 6419
	[NonSerialized]
	public bool ShallStart;

	// Token: 0x04001914 RID: 6420
	[NonSerialized]
	public float AmmoActionTime = float.MaxValue;

	// Token: 0x04001915 RID: 6421
	[NonSerialized]
	public float ReturnToMainTime = float.MaxValue;

	// Token: 0x04001916 RID: 6422
	[NonSerialized]
	public IPlayer LookTo;

	// Token: 0x04001917 RID: 6423
	[NonSerialized]
	public bool CanUse;
}
