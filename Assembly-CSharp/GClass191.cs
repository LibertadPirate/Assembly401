using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000145 RID: 325
public class GClass191 : GClass177<GClass26>
{
	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06000889 RID: 2185 RVA: 0x0017B035 File Offset: 0x00179235
	public ChristmasTreePoI ChristmasTreePoI_0
	{
		get
		{
			return this.BotOwner_0.GameEventsData.KhorovodGameEvent.ChristmasTree;
		}
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0017B04C File Offset: 0x0017924C
	public GClass191(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0017B055 File Offset: 0x00179255
	public void method_0(DamageInfoStruct di, EBodyPart bp, float t)
	{
		ChristmasTreePoI christmasTreePoI_ = this.ChristmasTreePoI_0;
		if (christmasTreePoI_ == null)
		{
			return;
		}
		christmasTreePoI_.ResetEnemiesIgnoreState(di.Player.iPlayer);
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0017B072 File Offset: 0x00179272
	public void method_1(Grenade grenade)
	{
		ChristmasTreePoI christmasTreePoI_ = this.ChristmasTreePoI_0;
		if (christmasTreePoI_ == null)
		{
			return;
		}
		christmasTreePoI_.ResetEnemiesIgnoreState(grenade.Player.iPlayer);
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x002882D8 File Offset: 0x002864D8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
		if (!this.ChristmasTreePoI_0.IsNear(this.BotOwner_0))
		{
			this.BotOwner_0.GoToSomePointData.SetPoint(this.ChristmasTreePoI_0.InitialPosition());
			this.BotOwner_0.GoToSomePointData.UpdateToGo(false, 1f, 1f);
			this.BotOwner_0.Steering.LookToMovingDirection();
			return;
		}
		if (!this.BotOwner_0.GameEventsData.KhorovodGameEvent.InKhorovod)
		{
			this.BotOwner_0.GetPlayer.BeingHitAction += this.method_0;
			BotBewareGrenade bewareGrenade = this.BotOwner_0.BewareGrenade;
			bewareGrenade.OnBewareGrenade = (Action<Grenade>)Delegate.Combine(bewareGrenade.OnBewareGrenade, new Action<Grenade>(this.method_1));
			this.BotOwner_0.GameEventsData.KhorovodGameEvent.OnEnterKhorovod();
		}
		this.BotOwner_0.GoToSomePointData.SetPoint(this.ChristmasTreePoI_0.GetPoint(this.BotOwner_0));
		this.BotOwner_0.GoToSomePointData.UpdateToGo(false, this.ChristmasTreePoI_0.GetMoveVelocity(), 1f);
		Vector3 lookDirection = this.BotOwner_0.Steering.LookDirection;
		Vector3 normalized = (this.ChristmasTreePoI_0.GetLookPoint() - this.BotOwner_0.Position).normalized;
		this.BotOwner_0.Steering.LookToDirection(Vector3.Lerp(lookDirection, normalized, this.ChristmasTreePoI_0.LookDirectionDelta));
		if (this.ChristmasTreePoI_0.HaveGesture)
		{
			this.BotOwner_0.Gesture.TryGestus(this.ChristmasTreePoI_0.Gesture, false);
		}
		if (this.ChristmasTreePoI_0.HavePhrase(this.BotOwner_0))
		{
			this.BotOwner_0.BotTalk.Say(this.ChristmasTreePoI_0.Phrase, false, null);
		}
		if (this.ChristmasTreePoI_0.Shooting(this.BotOwner_0))
		{
			this.BotOwner_0.ShootData.Shoot();
		}
		if (this.ChristmasTreePoI_0.ForcedAutomaticFireMode)
		{
			this.BotOwner_0.WeaponManager.CurrentWeapon.FireMode.SetFireMode(Weapon.EFireMode.fullauto);
		}
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0017B08F File Offset: 0x0017928F
	public new void Dispose()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_0;
	}
}
