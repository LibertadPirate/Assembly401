using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020005FE RID: 1534
public class FirearmsAnimator : ObjectInHandsAnimator
{
	// Token: 0x1700084B RID: 2123
	// (get) Token: 0x06003327 RID: 13095 RVA: 0x00198902 File Offset: 0x00196B02
	// (set) Token: 0x06003328 RID: 13096 RVA: 0x0019890A File Offset: 0x00196B0A
	public string FullFireStateName { get; set; }

	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x06003329 RID: 13097 RVA: 0x00198913 File Offset: 0x00196B13
	// (set) Token: 0x0600332A RID: 13098 RVA: 0x0019891B File Offset: 0x00196B1B
	public string FullSemiFireStateName { get; set; }

	// Token: 0x1700084D RID: 2125
	// (get) Token: 0x0600332B RID: 13099 RVA: 0x00198924 File Offset: 0x00196B24
	// (set) Token: 0x0600332C RID: 13100 RVA: 0x0019892C File Offset: 0x00196B2C
	public string FullDoubleActionFireStateName { get; set; }

	// Token: 0x1700084E RID: 2126
	// (get) Token: 0x0600332D RID: 13101 RVA: 0x00198935 File Offset: 0x00196B35
	// (set) Token: 0x0600332E RID: 13102 RVA: 0x0019893D File Offset: 0x00196B3D
	public string FullIdleStateName { get; set; }

	// Token: 0x0600332F RID: 13103 RVA: 0x0033C0C0 File Offset: 0x0033A2C0
	public override void SetAnimatorGetter(Func<IAnimator> getter)
	{
		base.SetAnimatorGetter(getter);
		this.BOLT_CATCH_LAYER_INDEX = base.Animator.GetLayerIndex("Catch");
		this.HAMMER_LAYER_INDEX = base.Animator.GetLayerIndex("Hammer");
		this.ADDITIONAL_HANDS_LAYER_INDEX = base.Animator.GetLayerIndex("Additional_Hands");
		this.LACTIONS_LAYER_INDEX = base.Animator.GetLayerIndex("LActions");
		this.STOCK_LAYER_INDEX = base.Animator.GetLayerIndex("Stock");
		this.MALFUNCTION_LAYER_INDEX = base.Animator.GetLayerIndex("Malfunction");
		this.LACTIONS_LAYER_INDEX = base.Animator.GetLayerIndex("LActions");
		this.FullFireStateName = base.Animator.GetLayerName(1) + ".FIRE";
		this.FullSemiFireStateName = base.Animator.GetLayerName(1) + ".SA FIRE";
		this.FullDoubleActionFireStateName = base.Animator.GetLayerName(1) + ".DOUBLE_ACTION_FIRE";
		this.FullIdleStateName = base.Animator.GetLayerName(1) + ".IDLE";
	}

	// Token: 0x06003330 RID: 13104 RVA: 0x00198946 File Offset: 0x00196B46
	public void Reload(int currentMagType, int nextMagType, bool isFast)
	{
		this.SetMagTypeCurrent(currentMagType);
		this.SetMagTypeNew(nextMagType);
		if (isFast)
		{
			this.ReloadFast(true);
			return;
		}
		this.Reload(true);
	}

	// Token: 0x06003331 RID: 13105 RVA: 0x00198968 File Offset: 0x00196B68
	public bool IsIdling()
	{
		return base.CurrentStateNameIs(1, "IDLE") || base.CurrentStateNameIs(1, this.FullIdleStateName) || base.CurrentStateNameIs(1, "IDLE WEAPON") || base.CurrentStateNameIs(1, "IDLE PLANT");
	}

	// Token: 0x06003332 RID: 13106 RVA: 0x001989A3 File Offset: 0x00196BA3
	public bool IsHandsProcessing()
	{
		return WeaponAnimationSpeedControllerClass.GetBoolUseLeftHand(base.Animator);
	}

	// Token: 0x06003333 RID: 13107 RVA: 0x001989B0 File Offset: 0x00196BB0
	public void SetSpeedParameters(float reload = 1f, float draw = 1f)
	{
		WeaponAnimationSpeedControllerClass.SetSpeedReload(base.Animator, reload);
		WeaponAnimationSpeedControllerClass.SetSpeedDraw(base.Animator, draw);
	}

	// Token: 0x06003334 RID: 13108 RVA: 0x001989CA File Offset: 0x00196BCA
	public void SetMalfRepairSpeed(float fix = 1f)
	{
		WeaponAnimationSpeedControllerClass.SetSpeedFix(base.Animator, fix);
	}

	// Token: 0x06003335 RID: 13109 RVA: 0x001989D8 File Offset: 0x00196BD8
	public void Idle()
	{
		WeaponAnimationSpeedControllerClass.TriggerIdleTime(base.Animator);
	}

	// Token: 0x06003336 RID: 13110 RVA: 0x001989E5 File Offset: 0x00196BE5
	public void SetIsExternalMag(bool isExternalMag)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_ISEXTERNALMAG))
		{
			WeaponAnimationSpeedControllerClass.SetIsExternalMag(base.Animator, isExternalMag);
		}
	}

	// Token: 0x06003337 RID: 13111 RVA: 0x00198A00 File Offset: 0x00196C00
	public void SetMagFull(bool b)
	{
		WeaponAnimationSpeedControllerClass.SetMagFull(base.Animator, b);
	}

	// Token: 0x06003338 RID: 13112 RVA: 0x00198A0E File Offset: 0x00196C0E
	public void SetFire(bool fire)
	{
		WeaponAnimationSpeedControllerClass.SetFire(base.Animator, fire);
		base.ResetLeftHand();
	}

	// Token: 0x06003339 RID: 13113 RVA: 0x00198A22 File Offset: 0x00196C22
	public void SetSprint(bool sprint)
	{
		WeaponAnimationSpeedControllerClass.SetSprint(base.Animator, sprint);
	}

	// Token: 0x0600333A RID: 13114 RVA: 0x00198A30 File Offset: 0x00196C30
	public void SetGrenadeFire(FirearmsAnimator.EGrenadeFire fire)
	{
		WeaponAnimationSpeedControllerClass.SetGrenadeFire(base.Animator, (int)fire);
		base.ResetLeftHand();
	}

	// Token: 0x0600333B RID: 13115 RVA: 0x00198A44 File Offset: 0x00196C44
	public void SetAlternativeFire(bool fire)
	{
		WeaponAnimationSpeedControllerClass.SetAltFire(base.Animator, fire);
		base.ResetLeftHand();
	}

	// Token: 0x0600333C RID: 13116 RVA: 0x00198A58 File Offset: 0x00196C58
	public void SetGrenadeAltFire(FirearmsAnimator.EGrenadeFire fire)
	{
		WeaponAnimationSpeedControllerClass.SetGrenadeAltFire(base.Animator, (int)fire);
		base.ResetLeftHand();
	}

	// Token: 0x0600333D RID: 13117 RVA: 0x00198A6C File Offset: 0x00196C6C
	public void SetMagInWeapon(bool ok)
	{
		WeaponAnimationSpeedControllerClass.SetMagInWeapon(base.Animator, ok);
		WeaponAnimationSpeedControllerClass.SetMagInWeaponFloat(base.Animator, ok);
	}

	// Token: 0x0600333E RID: 13118 RVA: 0x00198A86 File Offset: 0x00196C86
	public void SetBoltActionReload(bool boltActionReload)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD))
		{
			WeaponAnimationSpeedControllerClass.SetBoltActionReload(base.Animator, boltActionReload);
		}
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x0033C1E0 File Offset: 0x0033A3E0
	public void SetBoltCatch(bool active)
	{
		if (base.Animator == null)
		{
			return;
		}
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_BOLTCATCH))
		{
			WeaponAnimationSpeedControllerClass.SetBoltCatch(base.Animator, active);
		}
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.FLOAT_IDLEPOSITION))
		{
			WeaponAnimationSpeedControllerClass.SetIdlePosition(base.Animator, (float)(active ? 1 : 0));
		}
		if (this.BOLT_CATCH_LAYER_INDEX >= 0)
		{
			base.Animator.SetLayerWeight(this.BOLT_CATCH_LAYER_INDEX, (float)(active ? 1 : 0));
		}
	}

	// Token: 0x06003340 RID: 13120 RVA: 0x00198AA1 File Offset: 0x00196CA1
	public bool GetBoltCatch()
	{
		return base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_BOLTCATCH) && WeaponAnimationSpeedControllerClass.GetBoolBoltCatch(base.Animator);
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x00198ABD File Offset: 0x00196CBD
	public void SetCanReload(bool canReload)
	{
		WeaponAnimationSpeedControllerClass.SetCanReload(base.Animator, canReload);
	}

	// Token: 0x06003342 RID: 13122 RVA: 0x00198ACB File Offset: 0x00196CCB
	public void SetAimAngle(float playerPitch)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.FLOAT_AIM_ANGLE))
		{
			WeaponAnimationSpeedControllerClass.SetAim_angle(base.Animator, playerPitch);
		}
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x0033C254 File Offset: 0x0033A454
	public void SetAiming(bool isAiming)
	{
		float aimingFloat = isAiming ? 1f : 0f;
		WeaponAnimationSpeedControllerClass.SetAimingFloat(base.Animator, aimingFloat);
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x00198AE6 File Offset: 0x00196CE6
	public void SetAimingFloat(float aiming)
	{
		WeaponAnimationSpeedControllerClass.SetAimingFloat(base.Animator, aiming);
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x00198AF4 File Offset: 0x00196CF4
	public void SetAimingIn(bool aimingIn)
	{
		if (aimingIn)
		{
			WeaponAnimationSpeedControllerClass.SetAimingInTrigger(base.Animator);
			return;
		}
		WeaponAnimationSpeedControllerClass.ResetAimingInTrigger(base.Animator);
	}

	// Token: 0x06003346 RID: 13126 RVA: 0x00198B10 File Offset: 0x00196D10
	public void SetAimingOut(bool aimingOut)
	{
		if (aimingOut)
		{
			WeaponAnimationSpeedControllerClass.SetAimingOutTrigger(base.Animator);
			return;
		}
		WeaponAnimationSpeedControllerClass.ResetAimingOutTrigger(base.Animator);
	}

	// Token: 0x06003347 RID: 13127 RVA: 0x00198B2C File Offset: 0x00196D2C
	public void SetPrevAimingFloat(bool isAiming)
	{
		WeaponAnimationSpeedControllerClass.SetPrevAimingFloat(base.Animator, isAiming ? 1f : 0f);
	}

	// Token: 0x06003348 RID: 13128 RVA: 0x00198B48 File Offset: 0x00196D48
	public void Malfunction(int val)
	{
		WeaponAnimationSpeedControllerClass.SetMalfunction(base.Animator, val);
		if (val != -1)
		{
			WeaponAnimationSpeedControllerClass.SetMalfunctionType(base.Animator, val);
		}
	}

	// Token: 0x06003349 RID: 13129 RVA: 0x00198B66 File Offset: 0x00196D66
	public void MalfunctionRepair(bool val)
	{
		WeaponAnimationSpeedControllerClass.SetMalfunctionRepair(base.Animator, val);
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x00198B74 File Offset: 0x00196D74
	public void MisfireSlideUnknown(bool val)
	{
		WeaponAnimationSpeedControllerClass.SetMisfireSlideUnknown(base.Animator, val);
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x00198B82 File Offset: 0x00196D82
	public void Rechamber(bool val)
	{
		WeaponAnimationSpeedControllerClass.SetRechamber(base.Animator, val);
	}

	// Token: 0x0600334C RID: 13132 RVA: 0x00198B90 File Offset: 0x00196D90
	public void SetAmmoOnMag(int count)
	{
		WeaponAnimationSpeedControllerClass.SetAmmoInMag(base.Animator, (float)count);
	}

	// Token: 0x0600334D RID: 13133 RVA: 0x00198B9F File Offset: 0x00196D9F
	public void SetMasteringReloadAborted(bool value)
	{
		WeaponAnimationSpeedControllerClass.SetMasteringReloadAborted(base.Animator, value);
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x00198BAD File Offset: 0x00196DAD
	public void SetAmmoCountForRemove(int count)
	{
		WeaponAnimationSpeedControllerClass.SetAmmoCountForRemove(base.Animator, (float)count);
	}

	// Token: 0x0600334F RID: 13135 RVA: 0x00198BBC File Offset: 0x00196DBC
	public void SetCamoraIndex(int camoraIndex)
	{
		WeaponAnimationSpeedControllerClass.SetCamoraIndex(base.Animator, (float)camoraIndex);
	}

	// Token: 0x06003350 RID: 13136 RVA: 0x00198BCB File Offset: 0x00196DCB
	public void SetCamoraFireIndex(int camoraFireIndex)
	{
		WeaponAnimationSpeedControllerClass.SetCamoraFireIndex(base.Animator, (float)camoraFireIndex);
	}

	// Token: 0x06003351 RID: 13137 RVA: 0x00198BDA File Offset: 0x00196DDA
	public void SetDoubleAction(float doubleAction)
	{
		WeaponAnimationSpeedControllerClass.SetDoubleAction(base.Animator, doubleAction);
	}

	// Token: 0x06003352 RID: 13138 RVA: 0x00198BE8 File Offset: 0x00196DE8
	public void SetCamoraIndexForLoadAmmo(int camoraIndex)
	{
		WeaponAnimationSpeedControllerClass.SetCamoraIndexForLoadAmmo(base.Animator, (float)camoraIndex);
	}

	// Token: 0x06003353 RID: 13139 RVA: 0x00198BF7 File Offset: 0x00196DF7
	public void SetCamoraIndexWithShellForRemove(int camoraIdnex)
	{
		WeaponAnimationSpeedControllerClass.SetCamoraIndexWithShellForRemove(base.Animator, (float)camoraIdnex);
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x00198C06 File Offset: 0x00196E06
	public void SetCamoraIndexForUnloadAmmo(int camoraIndex)
	{
		WeaponAnimationSpeedControllerClass.SetCamoraIndexForUnloadAmmo(base.Animator, (float)camoraIndex);
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x00198C15 File Offset: 0x00196E15
	public void SetAmmoInChamber(float count)
	{
		WeaponAnimationSpeedControllerClass.SetAmmoInChamber(base.Animator, count);
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x00198C23 File Offset: 0x00196E23
	public void SetShellsInWeapon(int count)
	{
		WeaponAnimationSpeedControllerClass.SetShellsInWeapon(base.Animator, (float)count);
	}

	// Token: 0x06003357 RID: 13143 RVA: 0x00198C32 File Offset: 0x00196E32
	public void SetUnderbarrelSightingRange(float value)
	{
		WeaponAnimationSpeedControllerClass.SetUnderbarrelSightingRange(base.Animator, value);
	}

	// Token: 0x06003358 RID: 13144 RVA: 0x00198C40 File Offset: 0x00196E40
	public int GetSightingRange()
	{
		return WeaponAnimationSpeedControllerClass.GetSightingRange(base.Animator);
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x00198C4D File Offset: 0x00196E4D
	public void SetFireMode(Weapon.EFireMode fireMode, bool skipAnimation = false)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetFireMode(base.Animator, (float)fireMode);
		if (!skipAnimation)
		{
			WeaponAnimationSpeedControllerClass.TriggerFiremodeSwitch(base.Animator);
		}
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x00198C70 File Offset: 0x00196E70
	public void TriggerFiremodeCheck()
	{
		WeaponAnimationSpeedControllerClass.TriggerFiremodeCheck(base.Animator);
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x00198C7D File Offset: 0x00196E7D
	public void SetMagTypeCurrent(int magType)
	{
		WeaponAnimationSpeedControllerClass.SetRelTypeOld(base.Animator, (float)magType);
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x00198C8C File Offset: 0x00196E8C
	public void SetUniqueAnimationModId(int id)
	{
		WeaponAnimationSpeedControllerClass.SetModAnimationUniqueId(base.Animator, id);
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x00198C9A File Offset: 0x00196E9A
	public void SetMagTypeNew(int magType)
	{
		WeaponAnimationSpeedControllerClass.SetRelTypeNew(base.Animator, (float)magType);
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x00198CA9 File Offset: 0x00196EA9
	public void SetWeaponLevel(float weaponLevel)
	{
		WeaponAnimationSpeedControllerClass.SetWeaponLevel(base.Animator, weaponLevel);
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x00198CB7 File Offset: 0x00196EB7
	public void SetPickup(bool p)
	{
	}

	// Token: 0x06003360 RID: 13152 RVA: 0x00198CB9 File Offset: 0x00196EB9
	public void SetInteract(bool p, int actionIndex)
	{
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x00198CBB File Offset: 0x00196EBB
	public void WatchClock(EPlayerSide playerSide)
	{
		if (playerSide == EPlayerSide.Savage)
		{
			return;
		}
		WeaponAnimationSpeedControllerClass.SetUseLeftHand(base.Animator, true);
		WeaponAnimationSpeedControllerClass.SetLActionIndex(base.Animator, (playerSide == EPlayerSide.Bear) ? 301 : 302);
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x0033C280 File Offset: 0x0033A480
	public void Fold(bool folded)
	{
		if (this.STOCK_LAYER_INDEX >= 0 && this.STOCK_LAYER_INDEX < this.AnimatorLayersCount)
		{
			base.Animator.SetLayerWeight(this.STOCK_LAYER_INDEX, (float)(folded ? 1 : 0));
		}
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_STOCKFOLDED))
		{
			WeaponAnimationSpeedControllerClass.SetStockFolded(base.Animator, folded);
		}
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x00198CE9 File Offset: 0x00196EE9
	public void SetAmmoCompatible(bool compatible)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_INCOMPATIBLEAMMO))
		{
			WeaponAnimationSpeedControllerClass.SetIncompatibleAmmo(base.Animator, !compatible);
		}
	}

	// Token: 0x06003364 RID: 13156 RVA: 0x00198D07 File Offset: 0x00196F07
	public void SetAnimationVariant(int animationVariant)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.INT_ANIMATIONVARIANT))
		{
			WeaponAnimationSpeedControllerClass.SetAnimationVariant(base.Animator, animationVariant);
		}
	}

	// Token: 0x06003365 RID: 13157 RVA: 0x00198D22 File Offset: 0x00196F22
	public void SetNextLimb(bool value)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_NEXT_LIMB))
		{
			WeaponAnimationSpeedControllerClass.SetNextLimb(base.Animator, value);
		}
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x00198D3D File Offset: 0x00196F3D
	public bool HasNextLimb()
	{
		return base.HasParameter(WeaponAnimationSpeedControllerClass.BOOL_NEXT_LIMB);
	}

	// Token: 0x06003367 RID: 13159 RVA: 0x00198D4A File Offset: 0x00196F4A
	public void SetUseTimeMultiplier(float speed)
	{
		if (base.HasParameter(WeaponAnimationSpeedControllerClass.FLOAT_USETIMEMULTIPLIER))
		{
			WeaponAnimationSpeedControllerClass.SetUseTimeMultiplier(base.Animator, speed);
		}
	}

	// Token: 0x06003368 RID: 13160 RVA: 0x00198D65 File Offset: 0x00196F65
	public void SetLooting(bool b)
	{
		if (b)
		{
			WeaponAnimationSpeedControllerClass.SetUseLeftHand(base.Animator, true);
		}
	}

	// Token: 0x06003369 RID: 13161 RVA: 0x00198D76 File Offset: 0x00196F76
	public void ReloadFast(bool b)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.TriggerReloadFast(base.Animator);
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x00198D89 File Offset: 0x00196F89
	public void RollToZeroCamora(bool roll)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetRollToZeroCamora(base.Animator, roll);
	}

	// Token: 0x0600336B RID: 13163 RVA: 0x00198D9D File Offset: 0x00196F9D
	public void SetRollCylinder(bool roll)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetRollCylinder(base.Animator, roll);
	}

	// Token: 0x0600336C RID: 13164 RVA: 0x00198DB1 File Offset: 0x00196FB1
	public void LoadOneTrigger(bool loadOne)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetLoadOne(base.Animator, loadOne);
	}

	// Token: 0x0600336D RID: 13165 RVA: 0x00198DC5 File Offset: 0x00196FC5
	public void HammerArmed()
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.TriggerHammerArmed(base.Animator);
	}

	// Token: 0x0600336E RID: 13166 RVA: 0x00198DD8 File Offset: 0x00196FD8
	public void SetChamberIndexForLoadUnloadAmmo(float chamberIndex)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetChamberIndexForLoadAmmo(base.Animator, chamberIndex);
	}

	// Token: 0x0600336F RID: 13167 RVA: 0x00198DEC File Offset: 0x00196FEC
	public void SetChamberIndexWithShell(float chamberIndex)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.SetChamberIndexWithShell(base.Animator, chamberIndex);
	}

	// Token: 0x06003370 RID: 13168 RVA: 0x00198E00 File Offset: 0x00197000
	public void Reload(bool b)
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.TriggerReload(base.Animator);
	}

	// Token: 0x06003371 RID: 13169 RVA: 0x00198E13 File Offset: 0x00197013
	public void ResetReload()
	{
		base.ResetLeftHand();
		WeaponAnimationSpeedControllerClass.ResetTriggerReload(base.Animator);
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x00198E26 File Offset: 0x00197026
	public void SetButterFingers()
	{
	}

	// Token: 0x06003373 RID: 13171 RVA: 0x00198E28 File Offset: 0x00197028
	public void TriggerFold()
	{
		WeaponAnimationSpeedControllerClass.TriggerStockSwitch(base.Animator);
	}

	// Token: 0x06003374 RID: 13172 RVA: 0x00198E35 File Offset: 0x00197035
	public void LookTrigger()
	{
		WeaponAnimationSpeedControllerClass.TriggerLook(base.Animator);
	}

	// Token: 0x06003375 RID: 13173 RVA: 0x00198E42 File Offset: 0x00197042
	public void InsertMagInInventoryMode()
	{
		WeaponAnimationSpeedControllerClass.TriggerMagInFromInv(base.Animator);
	}

	// Token: 0x06003376 RID: 13174 RVA: 0x00198E4F File Offset: 0x0019704F
	public void ResetInsertMagInInventoryMode()
	{
		WeaponAnimationSpeedControllerClass.ResetTriggerMagInFromInv(base.Animator);
	}

	// Token: 0x06003377 RID: 13175 RVA: 0x00198E5C File Offset: 0x0019705C
	public void ResetGestureTrigger()
	{
		WeaponAnimationSpeedControllerClass.ResetTriggerGesture(base.Animator);
	}

	// Token: 0x06003378 RID: 13176 RVA: 0x00198E69 File Offset: 0x00197069
	public void ResetHandReadyTrigger()
	{
		WeaponAnimationSpeedControllerClass.ResetTriggerHandReady(base.Animator);
	}

	// Token: 0x06003379 RID: 13177 RVA: 0x00198E76 File Offset: 0x00197076
	public void PullOutMagInInventoryMode()
	{
		WeaponAnimationSpeedControllerClass.TriggerMagOutFromInv(base.Animator);
	}

	// Token: 0x0600337A RID: 13178 RVA: 0x00198E83 File Offset: 0x00197083
	public void SetupMod(bool modSet)
	{
		WeaponAnimationSpeedControllerClass.SetModSet(base.Animator, modSet);
	}

	// Token: 0x0600337B RID: 13179 RVA: 0x00198E91 File Offset: 0x00197091
	public void CheckAmmo()
	{
		WeaponAnimationSpeedControllerClass.TriggerCheckAmmo(base.Animator);
	}

	// Token: 0x0600337C RID: 13180 RVA: 0x00198E9E File Offset: 0x0019709E
	public void CheckChamber()
	{
		WeaponAnimationSpeedControllerClass.TriggerCheckChamber(base.Animator);
	}

	// Token: 0x0600337D RID: 13181 RVA: 0x00198EAB File Offset: 0x001970AB
	public void ResetCheckChamberTrigger()
	{
		WeaponAnimationSpeedControllerClass.ResetTriggerCheckChamber(base.Animator);
	}

	// Token: 0x0600337E RID: 13182 RVA: 0x00198EB8 File Offset: 0x001970B8
	public void SetLauncher(bool isLauncherEnabled)
	{
		WeaponAnimationSpeedControllerClass.SetLauncherReady(base.Animator, isLauncherEnabled);
		this.SetLauncherId(-1);
	}

	// Token: 0x0600337F RID: 13183 RVA: 0x00198ECD File Offset: 0x001970CD
	public void SetLauncherId(int launcherId)
	{
		WeaponAnimationSpeedControllerClass.SetLauncherID(base.Animator, (float)launcherId);
	}

	// Token: 0x06003380 RID: 13184 RVA: 0x00198EDC File Offset: 0x001970DC
	public void Discharge(bool discharge)
	{
		WeaponAnimationSpeedControllerClass.SetDischarge(base.Animator, discharge);
	}

	// Token: 0x06003381 RID: 13185 RVA: 0x00198EEA File Offset: 0x001970EA
	public void ModToggleTrigger()
	{
		WeaponAnimationSpeedControllerClass.TriggerModSwitch(base.Animator);
	}

	// Token: 0x06003382 RID: 13186 RVA: 0x00198EF7 File Offset: 0x001970F7
	public void SetBipod(bool open)
	{
		WeaponAnimationSpeedControllerClass.SetBipod(base.Animator, open);
	}

	// Token: 0x06003383 RID: 13187 RVA: 0x00198F05 File Offset: 0x00197105
	public void SetMounted(bool mounted)
	{
		WeaponAnimationSpeedControllerClass.SetMounted(base.Animator, mounted);
	}

	// Token: 0x1400009D RID: 157
	// (add) Token: 0x06003384 RID: 13188 RVA: 0x0033C2D8 File Offset: 0x0033A4D8
	// (remove) Token: 0x06003385 RID: 13189 RVA: 0x0033C310 File Offset: 0x0033A510
	public event Action<bool> SetPatronInWeaponVisibleEvent;

	// Token: 0x06003386 RID: 13190 RVA: 0x00198F13 File Offset: 0x00197113
	public void SetHammerArmed(bool isTriggerArmed)
	{
		WeaponAnimationSpeedControllerClass.SetArmed(base.Animator, isTriggerArmed);
		if (this.HAMMER_LAYER_INDEX < 0)
		{
			return;
		}
		base.Animator.SetLayerWeight(this.HAMMER_LAYER_INDEX, (float)(isTriggerArmed ? 0 : 1));
	}

	// Token: 0x06003387 RID: 13191 RVA: 0x00198F44 File Offset: 0x00197144
	public void SetPatronInWeaponVisible(bool visible)
	{
		if (this.SetPatronInWeaponVisibleEvent != null)
		{
			this.SetPatronInWeaponVisibleEvent(visible);
		}
	}

	// Token: 0x040027E6 RID: 10214
	public const string JAM_STATE_NAME = "JAM";

	// Token: 0x040027E7 RID: 10215
	public const string FIRE_STATE_NAME = "FIRE";

	// Token: 0x040027E8 RID: 10216
	public const string SEMIFIRE_STATE_NAME = "SA FIRE";

	// Token: 0x040027E9 RID: 10217
	public const string DOUBLE_ACTION_FIRE_STATE_NAME = "DOUBLE_ACTION_FIRE";

	// Token: 0x040027EA RID: 10218
	public const string MISFIRE_STATE_NAME = "MISFIRE";

	// Token: 0x040027EB RID: 10219
	public const string SOFT_SLIDE_STATE_NAME = "SOFT_SLIDE";

	// Token: 0x040027EC RID: 10220
	public const string HARD_SLIDE_STATE_NAME = "HARD_SLIDE";

	// Token: 0x040027ED RID: 10221
	public const string FEED_STATE_NAME = "FEED";

	// Token: 0x040027EE RID: 10222
	public const string IDLE_STATE_NAME = "IDLE";

	// Token: 0x040027EF RID: 10223
	public const string IDLE_PLANT_STATE_NAME = "IDLE PLANT";

	// Token: 0x040027F0 RID: 10224
	public const string IDLE_UNDERBARREL_NAME = "IDLE WEAPON";

	// Token: 0x040027F1 RID: 10225
	public const string SPAWN_STATE_NAME = "SPAWN";

	// Token: 0x040027F2 RID: 10226
	public const string PATROL_STATE_NAME = "PATROL";

	// Token: 0x040027F3 RID: 10227
	public const string DRY_FIRE_STATE_NAME = "DRY FIRE";

	// Token: 0x040027F4 RID: 10228
	public const string DRY_FIRE_DISARMED_STATE_NAME = "Hands.DRY FIRE DISARMED";

	// Token: 0x040027F5 RID: 10229
	public const int HANDS_LAYER_INDEX = 1;

	// Token: 0x040027F6 RID: 10230
	public const string HANDS_LAYER_NAME = "Hands";

	// Token: 0x040027F7 RID: 10231
	public const string BOLT_CATCH_LAYER_NAME = "Catch";

	// Token: 0x040027F8 RID: 10232
	public const string HAMMER_LAYER_NAME = "Hammer";

	// Token: 0x040027F9 RID: 10233
	public const string ADDITIONAL_HANDS_LAYER_NAME = "Additional_Hands";

	// Token: 0x040027FA RID: 10234
	public const string STOCK_LAYER = "Stock";

	// Token: 0x040027FB RID: 10235
	public const string MALFUNCTION_LAYER = "Malfunction";

	// Token: 0x040027FC RID: 10236
	public const string LHANDS_LAYER = "LActions";

	// Token: 0x040027FD RID: 10237
	public int ADDITIONAL_HANDS_LAYER_INDEX;

	// Token: 0x040027FE RID: 10238
	public int BOLT_CATCH_LAYER_INDEX;

	// Token: 0x040027FF RID: 10239
	public int HAMMER_LAYER_INDEX;

	// Token: 0x04002800 RID: 10240
	public int STOCK_LAYER_INDEX;

	// Token: 0x04002801 RID: 10241
	public int MALFUNCTION_LAYER_INDEX;

	// Token: 0x04002802 RID: 10242
	public new int LACTIONS_LAYER_INDEX;

	// Token: 0x020023C8 RID: 9160
	public enum EGrenadeFire
	{
		// Token: 0x0400D573 RID: 54643
		Idle,
		// Token: 0x0400D574 RID: 54644
		Hold,
		// Token: 0x0400D575 RID: 54645
		Throw
	}
}
