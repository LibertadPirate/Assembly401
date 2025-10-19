using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002BC RID: 700
public class GClass466 : BotWeaponSelector
{
	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x0600137A RID: 4986 RVA: 0x00182DA0 File Offset: 0x00180FA0
	public bool IsGrenadeLauncher
	{
		get
		{
			return base.LastEquipmentSlot == EquipmentSlot.SecondPrimaryWeapon;
		}
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x00182DAB File Offset: 0x00180FAB
	public GClass466(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x002B7CEC File Offset: 0x002B5EEC
	public override void Activate()
	{
		this.Bool_0 = this.method_1(base.SecondPrimaryWeaponItem);
		this.Bool_1 = this.method_1(base.FirstPrimaryWeaponItem);
		if (!this.Bool_1 && !this.Bool_0)
		{
			this.CanChangeToSecondWeapons_1 = false;
			return;
		}
		if (this.Bool_0)
		{
			base.TryChangeWeapon(false);
		}
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x002B7D48 File Offset: 0x002B5F48
	public override void ManualUpdate()
	{
		if (!base.CanChangeToSecondWeapons)
		{
			return;
		}
		if (this.Float_2 > Time.time)
		{
			return;
		}
		float num = 1f;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		bool flag = goalEnemy.Distance > 130f || goalEnemy.Distance < 27f;
		if (this.Bool_1)
		{
			flag = !flag;
		}
		if (flag)
		{
			if (base.LastEquipmentSlot == EquipmentSlot.SecondPrimaryWeapon)
			{
				if (this.BotOwner_0.WeaponManager.MainWeaponInfo.BulletCount == 0 && !this.BotOwner_0.WeaponManager.MainWeaponInfo.CheckHaveAmmoForReload())
				{
					num = 999f;
				}
				else if (base.TryChangeToMain())
				{
					num = 15f;
				}
			}
		}
		else if (base.LastEquipmentSlot == EquipmentSlot.FirstPrimaryWeapon && base.TryChangeWeapon(false))
		{
			num = 15f;
		}
		if (this.method_2() && base.LastEquipmentSlot == EquipmentSlot.SecondPrimaryWeapon && base.TryChangeToMain())
		{
			num = 15f;
		}
		this.Float_2 = Time.time + num;
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x002B7E48 File Offset: 0x002B6048
	public bool method_1(Item secondPrimaryWeapon)
	{
		Weapon weapon = secondPrimaryWeapon as Weapon;
		return weapon != null && weapon.IsGrenadeLauncher;
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x00182DB4 File Offset: 0x00180FB4
	public bool method_2()
	{
		return false;
	}

	// Token: 0x04000F02 RID: 3842
	[NonSerialized]
	public const float Float_0 = 130f;

	// Token: 0x04000F03 RID: 3843
	[NonSerialized]
	public const float Float_1 = 27f;

	// Token: 0x04000F04 RID: 3844
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000F05 RID: 3845
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000F06 RID: 3846
	[NonSerialized]
	public float Float_2;
}
