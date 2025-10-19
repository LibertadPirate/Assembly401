using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020002CA RID: 714
public class GClass467 : BotWeaponSelector
{
	// Token: 0x06001484 RID: 5252 RVA: 0x00183896 File Offset: 0x00181A96
	public GClass467(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x002BCE60 File Offset: 0x002BB060
	public override void FindItemsInSlots(bool anyway)
	{
		base.FindItemsInSlots(anyway);
		if (this.BotOwner_0.Profile.Info.Settings.Role.IsInfected())
		{
			if (this.method_1())
			{
				base.CanChangeToMeleeWeapons = true;
				this.CanChangeToSupportWeapons = false;
				this.CanChangeToSecondWeapons_1 = false;
				return;
			}
			base.CanChangeToMeleeWeapons = false;
			this.CanChangeToSupportWeapons = true;
			this.CanChangeToSecondWeapons_1 = true;
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x002BCEC8 File Offset: 0x002BB0C8
	public bool method_1()
	{
		GClass98.EZombieMode zombieModeByDifficulty = GClass324.GetZombieModeByDifficulty(this.BotOwner_0.Profile.Info.Settings.BotDifficulty);
		return zombieModeByDifficulty - GClass98.EZombieMode.Slow <= 1;
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x0018389F File Offset: 0x00181A9F
	public override bool TryChangeToSlot(EquipmentSlot slot, bool changeToMain, Action<Result<IHandsController>> callback = null)
	{
		if (this.method_1())
		{
			return base.TryChangeToSlot(EquipmentSlot.Scabbard, true, callback);
		}
		return base.TryChangeToSlot(EquipmentSlot.Holster, true, callback);
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x002BCF00 File Offset: 0x002BB100
	public override void OnWeaponTaken(Result<IHandsController> x)
	{
		base.IsChanging = false;
		bool flag = false;
		if (x.Succeed)
		{
			this.BotOwner_0.WeaponManager.UpdateHandsController(x.Value, out flag);
		}
		if (this.BotOwner_0.BotState != EBotState.Active)
		{
			if (this.BotOwner_0.BotState != EBotState.PreActive)
			{
				this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 0.5f, new Action(base.TakeMainWeapon));
			}
			return;
		}
	}
}
