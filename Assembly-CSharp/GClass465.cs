using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;

// Token: 0x020002C8 RID: 712
public class GClass465 : GClass429
{
	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06001457 RID: 5207 RVA: 0x001836BB File Offset: 0x001818BB
	// (set) Token: 0x06001458 RID: 5208 RVA: 0x001836C3 File Offset: 0x001818C3
	public WeaponAIPreset WeaponAIPreset
	{
		get
		{
			return this.WeaponAIPreset_0;
		}
		set
		{
			this.WeaponAIPreset_0 = value;
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x001836CC File Offset: 0x001818CC
	public GClass465(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x002BC4B4 File Offset: 0x002BA6B4
	public void PreActivate()
	{
		BotGlobalAimingSettings aiming = this.BotOwner_0.Settings.FileSettings.Aiming;
		this.BotGlobalShootData_0 = this.BotOwner_0.Settings.FileSettings.Shoot;
		this.Gclass615_0 = this.BotOwner_0.Settings.Current;
		this.Dictionary_0.Add(EWeaponAIPresetType.MainWeaponAuto, new WeaponAIPreset(aiming.BASE_SHIEF, aiming.XZ_COEF, new Func<float>(this.method_6), new Func<float>(this.method_1), EWeaponAIPresetType.MainWeaponAuto));
		this.Dictionary_0.Add(EWeaponAIPresetType.MainWeaponSingle, new WeaponAIPreset(aiming.BASE_SHIEF, aiming.XZ_COEF, new Func<float>(this.method_0), new Func<float>(this.method_1), EWeaponAIPresetType.MainWeaponSingle));
		this.Dictionary_0.Add(EWeaponAIPresetType.StationaryBullet, new WeaponAIPreset(aiming.BASE_SHIEF_STATIONARY_BULLET, aiming.XZ_COEF_STATIONARY_BULLET, new Func<float>(this.method_4), new Func<float>(this.method_2), EWeaponAIPresetType.StationaryBullet));
		this.Dictionary_0.Add(EWeaponAIPresetType.StationaryGrenade, new WeaponAIPreset(aiming.BASE_SHIEF_STATIONARY_GRENADE, aiming.XZ_COEF_STATIONARY_GRENADE, new Func<float>(this.method_5), new Func<float>(this.method_3), EWeaponAIPresetType.StationaryGrenade));
		this.WeaponAIPreset = this.Dictionary_0[EWeaponAIPresetType.MainWeaponSingle];
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x002BC5F4 File Offset: 0x002BA7F4
	public void UpdateFirearmsController(StationaryWeapon stationaryWeapon, bool isNowAutomatic)
	{
		if (stationaryWeapon != null)
		{
			if (stationaryWeapon.Animation == StationaryWeapon.EStationaryAnimationType.AGS_17)
			{
				this.WeaponAIPreset = this.Dictionary_0[EWeaponAIPresetType.StationaryGrenade];
				return;
			}
			this.WeaponAIPreset = this.Dictionary_0[EWeaponAIPresetType.StationaryBullet];
			return;
		}
		else
		{
			if (isNowAutomatic)
			{
				this.WeaponAIPreset = this.Dictionary_0[EWeaponAIPresetType.MainWeaponAuto];
				return;
			}
			this.WeaponAIPreset = this.Dictionary_0[EWeaponAIPresetType.MainWeaponSingle];
			return;
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x001836E0 File Offset: 0x001818E0
	public float method_0()
	{
		return this.Gclass615_0.CurrentHoldDownSingleShot;
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x001836ED File Offset: 0x001818ED
	public float method_1()
	{
		return this.BotGlobalShootData_0.WAIT_NEXT_SINGLE_SHOT;
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x001836FA File Offset: 0x001818FA
	public float method_2()
	{
		return this.BotGlobalShootData_0.WAIT_NEXT_STATIONARY_BULLET;
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x00183707 File Offset: 0x00181907
	public float method_3()
	{
		return this.BotGlobalShootData_0.WAIT_NEXT_STATIONARY_GRENADE;
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x00183714 File Offset: 0x00181914
	public float method_4()
	{
		return this.Gclass615_0.CurrentHoldDownStationaryBullet;
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x00183721 File Offset: 0x00181921
	public float method_5()
	{
		return this.Gclass615_0.CurrentHoldDownStationaryGrenade;
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0018372E File Offset: 0x0018192E
	public float method_6()
	{
		return this.Gclass615_0.CurrentHoldDownAutoFire * GClass856.Random(0.7f, 1.3f);
	}

	// Token: 0x04000F80 RID: 3968
	[NonSerialized]
	public BotGlobalShootData BotGlobalShootData_0;

	// Token: 0x04000F81 RID: 3969
	[NonSerialized]
	public GClass615 Gclass615_0;

	// Token: 0x04000F82 RID: 3970
	[NonSerialized]
	public WeaponAIPreset WeaponAIPreset_0;

	// Token: 0x04000F83 RID: 3971
	[NonSerialized]
	public Dictionary<EWeaponAIPresetType, WeaponAIPreset> Dictionary_0 = new Dictionary<EWeaponAIPresetType, WeaponAIPreset>();
}
