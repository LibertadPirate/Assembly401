using System;
using EFT;
using UnityEngine;

// Token: 0x0200028B RID: 651
public class BotFlashGrenade : GClass429
{
	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x06001178 RID: 4472 RVA: 0x001814CB File Offset: 0x0017F6CB
	public bool IsFlashed
	{
		get
		{
			if (!this.IsFlashed_1)
			{
				return false;
			}
			this.IsFlashed_1 = (this.FlashEndTimne > Time.time);
			if (!this.IsFlashed_1)
			{
				this.method_0();
			}
			return this.IsFlashed_1;
		}
	}

	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x06001179 RID: 4473 RVA: 0x002AE6F8 File Offset: 0x002AC8F8
	public Vector3? PlaceToShoot
	{
		get
		{
			if (this.LastTargetToShoot != null)
			{
				return this.LastTargetToShoot;
			}
			if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget())
			{
				return new Vector3?(this.BotOwner_0.Memory.GoalTarget.GoalTarget.Position + Vector3.up * 1.6f);
			}
			return null;
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x001814FE File Offset: 0x0017F6FE
	public BotFlashGrenade(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x00181507 File Offset: 0x0017F707
	public void Activate()
	{
		this.ShallRun = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Grenade.CHANCE_RUN_FLASHED_100);
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x002AE770 File Offset: 0x002AC970
	public bool ShallShoot()
	{
		if (this.ShallRun)
		{
			return false;
		}
		if (!this.IsFlashed)
		{
			return false;
		}
		if (this.ShootInFlashEndTime > Time.time)
		{
			return false;
		}
		Vector3? placeToShoot = this.PlaceToShoot;
		RaycastHit raycastHit;
		return placeToShoot != null && (this.BotOwner_0.Position - placeToShoot.Value).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Grenade.MAX_FLASHED_DIST_TO_SHOOT_SQRT && !Physics.Linecast(this.BotOwner_0.WeaponRoot.position, placeToShoot.Value, out raycastHit, LayerMaskClass.HighPolyWithTerrainMaskAI);
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x002AE81C File Offset: 0x002ACA1C
	public void AddSoundEffect(float time, Vector3 position)
	{
		this.BotOwner_0.BotsGroup.AddPointToSearch(position, 140f, this.BotOwner_0, true, true);
		if (this.LastSoundEffectModif != null)
		{
			this.BotOwner_0.Settings.Current.Dismiss(this.LastSoundEffectModif);
		}
		this.LastSoundEffectModif = new BotLastBlindEffectModifierClass(1f, 1f, 1f, 1f, 1f, 1f, this.BotOwner_0.Settings.FileSettings.Change.STUN_HEARING, 1f, 1f);
		this.BotOwner_0.Settings.Current.Apply(this.LastSoundEffectModif, time);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x002AE8D4 File Offset: 0x002ACAD4
	public void AddBlindEffect(float time, Vector3 position)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.BotOwner_0.Memory.GoalEnemy.SetVisible(false);
			this.LastTargetToShoot = new Vector3?(this.BotOwner_0.Memory.GoalEnemy.GetPartToShoot());
		}
		else
		{
			this.LastTargetToShoot = null;
		}
		this.BotOwner_0.BotsGroup.AddPointToSearch(position, 140f, this.BotOwner_0, true, true);
		if (this.BotOwner_0.NightVision.UsingNow)
		{
			time *= this.BotOwner_0.Settings.FileSettings.Grenade.FLASH_MODIF_IS_NIGHTVISION;
		}
		float duractionSec = time;
		float duractionSec2 = time * 0.7f;
		if (this.IsFlashed_1)
		{
			this.method_0();
		}
		else
		{
			this.LastBlindEffectModif = this.method_3();
			this.LastBlindEffectModif2 = this.method_3();
			this.BotOwner_0.Settings.Current.Apply(this.LastBlindEffectModif, duractionSec);
			this.BotOwner_0.Settings.Current.Apply(this.LastBlindEffectModif2, duractionSec2);
		}
		this.FlashEndTimne = time + Time.time;
		this.ShootInFlashEndTime = Time.time + this.BotOwner_0.Settings.FileSettings.Grenade.TIME_SHOOT_TO_FLASH;
		this.IsFlashed_1 = true;
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x002AEA2C File Offset: 0x002ACC2C
	public void method_0()
	{
		if (this.LastBlindEffectModif != null)
		{
			this.BotOwner_0.Settings.Current.Dismiss(this.LastBlindEffectModif);
			this.LastBlindEffectModif = null;
		}
		if (this.LastBlindEffectModif2 != null)
		{
			this.BotOwner_0.Settings.Current.Dismiss(this.LastBlindEffectModif2);
			this.LastBlindEffectModif2 = null;
		}
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0018152E File Offset: 0x0017F72E
	public void method_1(IEffect obj)
	{
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x00181530 File Offset: 0x0017F730
	public void method_2(IEffect obj)
	{
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x002AEA90 File Offset: 0x002ACC90
	public BotLastBlindEffectModifierClass method_3()
	{
		return new BotLastBlindEffectModifierClass(this.BotOwner_0.Settings.FileSettings.Change.FLASH_PRECICING, this.BotOwner_0.Settings.FileSettings.Change.FLASH_ACCURATY, this.BotOwner_0.Settings.FileSettings.Change.FLASH_LAY_CHANCE, this.BotOwner_0.Settings.FileSettings.Change.FLASH_VISION_DIST, this.BotOwner_0.Settings.FileSettings.Change.FLASH_GAIN_SIGHT, this.BotOwner_0.Settings.FileSettings.Change.FLASH_SCATTERING, this.BotOwner_0.Settings.FileSettings.Change.FLASH_HEARING, this.BotOwner_0.Settings.FileSettings.Change.FLASH_SCATTERING, 1f);
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00181532 File Offset: 0x0017F732
	public void Dispose()
	{
	}

	// Token: 0x04000DDE RID: 3550
	[NonSerialized]
	public float FlashEndTimne;

	// Token: 0x04000DDF RID: 3551
	[NonSerialized]
	public float ShootInFlashEndTime;

	// Token: 0x04000DE0 RID: 3552
	[NonSerialized]
	public bool IsFlashed_1;

	// Token: 0x04000DE1 RID: 3553
	[NonSerialized]
	public bool ShallRun;

	// Token: 0x04000DE2 RID: 3554
	[NonSerialized]
	public Vector3? LastTargetToShoot;

	// Token: 0x04000DE3 RID: 3555
	[NonSerialized]
	public BotLastBlindEffectModifierClass LastBlindEffectModif;

	// Token: 0x04000DE4 RID: 3556
	[NonSerialized]
	public BotLastBlindEffectModifierClass LastBlindEffectModif2;

	// Token: 0x04000DE5 RID: 3557
	[NonSerialized]
	public BotLastBlindEffectModifierClass LastSoundEffectModif;
}
