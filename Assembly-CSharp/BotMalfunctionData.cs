using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002BD RID: 701
public class BotMalfunctionData : GClass429
{
	// Token: 0x06001380 RID: 4992 RVA: 0x00182DB7 File Offset: 0x00180FB7
	public BotMalfunctionData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x002B7E68 File Offset: 0x002B6068
	public bool ValidateMalfunction(Weapon.EMalfunctionState malfState)
	{
		if (this.IgnoreMalfunction || (this.BotOwner_0.Settings.FileSettings.Shoot.VALIDATE_MALFUNCTION_CHANCE > 0 && !this.BotOwner_0.Brain.BaseBrain.HaveLayer<GClass118>()))
		{
			this.IgnoreMalfunction = true;
			return false;
		}
		if (!this.BotOwner_0.Brain.BaseBrain.IsLayerActive<GClass118>())
		{
			return false;
		}
		if (malfState != Weapon.EMalfunctionState.None && this.method_0() && !this.MalfFixed)
		{
			if (malfState == Weapon.EMalfunctionState.Jam)
			{
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnWeaponJammed, true, null);
			}
			else
			{
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.WeaponBroken, true, null);
			}
			this.MalfFixed = false;
			this.PreFixed = false;
			this.WeaponExamined = false;
			this.NextOperationTime = Time.time + this.BotOwner_0.Settings.FileSettings.Shoot.DELAY_BEFORE_EXAMINE_MALFUNCTION;
			return true;
		}
		return false;
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x00182DC0 File Offset: 0x00180FC0
	public bool method_0()
	{
		return GClass856.IsTrue100((float)this.BotOwner_0.Settings.FileSettings.Shoot.VALIDATE_MALFUNCTION_CHANCE);
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x00182DE2 File Offset: 0x00180FE2
	public bool HaveMalfunction()
	{
		return this.MalfFixed || this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState.State > Weapon.EMalfunctionState.None;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x002B7F70 File Offset: 0x002B6170
	public Weapon.EMalfunctionState MalfunctionType()
	{
		if (!(this.BotOwner_0 == null) && this.BotOwner_0.WeaponManager.CurrentWeapon != null && this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState != null)
		{
			return this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState.State;
		}
		return Weapon.EMalfunctionState.None;
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x002B7FD0 File Offset: 0x002B61D0
	public bool method_1()
	{
		bool flag = this.BotOwner_0.WeaponManager.ShootController.FirearmsAnimator.CurrentStateNameIs(1, this.BotOwner_0.WeaponManager.ShootController.FirearmsAnimator.FullIdleStateName);
		bool flag2 = this.BotOwner_0.WeaponManager.ShootController.FirearmsAnimator.CurrentStateNameIs(1, "DRY FIRE");
		bool flag3 = this.BotOwner_0.WeaponManager.ShootController.FirearmsAnimator.CurrentStateNameIs(1, "Hands.DRY FIRE DISARMED");
		return flag || flag2 || flag3;
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x002B8058 File Offset: 0x002B6258
	public string GetCustomBotInfoData()
	{
		return string.Concat(new string[]
		{
			this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState.IsKnownMalfType(this.BotOwner_0.GetPlayer.ProfileId) ? "1" : "0",
			this.method_1() ? "1" : "0",
			this.MalfFixed ? "1" : "0",
			".",
			((int)this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState.State).ToString(),
			".",
			((int)Mathf.Floor(this.NextOperationTime)).ToString(),
			"."
		});
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x002B8130 File Offset: 0x002B6330
	public void Update()
	{
		this.BotOwner_0.StopMove();
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			this.BotOwner_0.WeaponManager.Reload.CheckReloadLongTime();
			return;
		}
		if (this.NextOperationTime > Time.time)
		{
			return;
		}
		if (this.PreFixed && Time.time > this.NextOperationTime && this.method_1())
		{
			this.MalfFixed = true;
		}
		if (this.MalfunctionType() == Weapon.EMalfunctionState.None)
		{
			return;
		}
		if (this.PreFixed && Time.time > this.NextOperationTime && this.method_1())
		{
			this.MalfFixed = (this.MalfunctionType() == Weapon.EMalfunctionState.None);
			this.PreFixed = this.MalfFixed;
			this.WeaponExamined = this.MalfFixed;
		}
		bool flag = this.BotOwner_0.WeaponManager.CurrentWeapon.MalfState.IsKnownMalfType(this.BotOwner_0.GetPlayer.ProfileId) || this.WeaponExamined;
		if (Time.time > this.NextOperationTime && !flag && this.method_1())
		{
			this.BotOwner_0.WeaponManager.ShootController.SetAim(false);
			this.BotOwner_0.WeaponManager.ShootController.ExamineWeapon();
			this.WeaponExamined = true;
			this.NextOperationTime = Time.time + this.BotOwner_0.Settings.FileSettings.Shoot.DELAY_BEFORE_FIX_MALFUNCTION;
			return;
		}
		if (!this.MalfFixed && Time.time > this.NextOperationTime && this.method_1())
		{
			if (this.MalfunctionType() == Weapon.EMalfunctionState.Misfire)
			{
				this.BotOwner_0.WeaponManager.ShootController.CheckChamber();
			}
			else
			{
				this.BotOwner_0.WeaponManager.ShootController.CheckChamber();
			}
			this.NextOperationTime = Time.time + 8.5f;
			this.PreFixed = true;
			this.WeaponExamined = false;
		}
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x00182E0B File Offset: 0x0018100B
	public void Dispose()
	{
	}

	// Token: 0x04000F07 RID: 3847
	[NonSerialized]
	public const float END_OPERATION_DURATION = 8.5f;

	// Token: 0x04000F08 RID: 3848
	[NonSerialized]
	public BotMalfunctionData.EInnerMalfunctionState MalfState;

	// Token: 0x04000F09 RID: 3849
	[NonSerialized]
	public float NextOperationTime;

	// Token: 0x04000F0A RID: 3850
	[NonSerialized]
	public bool MalfFixed;

	// Token: 0x04000F0B RID: 3851
	[NonSerialized]
	public bool IgnoreMalfunction;

	// Token: 0x04000F0C RID: 3852
	[NonSerialized]
	public bool PreFixed;

	// Token: 0x04000F0D RID: 3853
	[NonSerialized]
	public bool WeaponExamined;

	// Token: 0x02002276 RID: 8822
	public enum EInnerMalfunctionState
	{
		// Token: 0x0400D0D4 RID: 53460
		None,
		// Token: 0x0400D0D5 RID: 53461
		UnknownMalfunction,
		// Token: 0x0400D0D6 RID: 53462
		KnownMalfunction,
		// Token: 0x0400D0D7 RID: 53463
		MalfunctionFixInProgress,
		// Token: 0x0400D0D8 RID: 53464
		MalfunctionFixed
	}
}
