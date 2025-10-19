using System;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200043E RID: 1086
public class BotSuppressGrenade : GClass519
{
	// Token: 0x14000045 RID: 69
	// (add) Token: 0x06002353 RID: 9043 RVA: 0x003057A8 File Offset: 0x003039A8
	// (remove) Token: 0x06002354 RID: 9044 RVA: 0x003057E0 File Offset: 0x003039E0
	public event Action<BotSuppressGrenade> OnSupressComplete;

	// Token: 0x06002355 RID: 9045 RVA: 0x0018E597 File Offset: 0x0018C797
	public BotSuppressGrenade([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x0018E5A0 File Offset: 0x0018C7A0
	public bool Init(EnemyInfo enemyToSuppress, ThrowWeapType? grenadeType, CustomNavigationPoint posToDo, AIGreandeAng throwAngle = AIGreandeAng.ang45)
	{
		if (this.Init(enemyToSuppress, posToDo, throwAngle))
		{
			this.BotOwner_0.WeaponManager.Grenades.AIGreanageThrowData.GrenadeType = grenadeType;
			return true;
		}
		return false;
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x00305818 File Offset: 0x00303A18
	public bool Init(EnemyInfo enemyToSuppress, CustomNavigationPoint fromCurPos, AIGreandeAng throwAngle = AIGreandeAng.ang45)
	{
		base.method_0(enemyToSuppress, fromCurPos);
		Vector3? point = this.GetPoint();
		if (point == null)
		{
			return false;
		}
		AIGreanageThrowData aigreanageThrowData = GClass577.CanThrowGrenade2(this.BotOwner_0.Position, point.Value, this.BotOwner_0.WeaponManager.Grenades, throwAngle, this.BotOwner_0.Settings.FileSettings.Grenade.MIN_THROW_GRENADE_DIST_SQRT);
		if (!aigreanageThrowData.CanThrow)
		{
			return false;
		}
		this.BotOwner_0.WeaponManager.Grenades.SetThrowData(aigreanageThrowData);
		return true;
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x003058A8 File Offset: 0x00303AA8
	public bool Init(Vector3 targetPosition, AIGreandeAng throwAngle = AIGreandeAng.ang45)
	{
		AIGreanageThrowData aigreanageThrowData = GClass577.CanThrowGrenade2(this.BotOwner_0.Position, targetPosition, this.BotOwner_0.WeaponManager.Grenades, throwAngle, this.BotOwner_0.Settings.FileSettings.Grenade.MIN_THROW_GRENADE_DIST_SQRT);
		if (!aigreanageThrowData.CanThrow)
		{
			return false;
		}
		this.BotOwner_0.WeaponManager.Grenades.SetThrowData(aigreanageThrowData);
		return true;
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x0018E5CC File Offset: 0x0018C7CC
	public override void Activate()
	{
		this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete += this.method_3;
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x00305914 File Offset: 0x00303B14
	public void method_3(ThrowWeapItemClass throwWeap)
	{
		if (this.Bool_0)
		{
			float delta = (throwWeap.ThrowType == ThrowWeapType.frag_grenade) ? this.BotOwner_0.Settings.FileSettings.Grenade.SMOKE_SUPPRESS_DELTA : ((throwWeap.ThrowType == ThrowWeapType.stun_grenade || throwWeap.ThrowType == ThrowWeapType.flash_grenade) ? this.BotOwner_0.Settings.FileSettings.Grenade.STUN_SUPPRESS_DELTA : this.BotOwner_0.Settings.FileSettings.Grenade.DAMAGE_GRENADE_SUPPRESS_DELTA);
			base.method_2(delta);
			if (this.OnSupressComplete != null)
			{
				this.OnSupressComplete(this);
			}
		}
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x0018E5EF File Offset: 0x0018C7EF
	public override void Dispose()
	{
		this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete -= this.method_3;
	}
}
