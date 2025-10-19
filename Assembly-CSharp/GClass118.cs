using System;
using EFT;
using UnityEngine;

// Token: 0x02000336 RID: 822
public class GClass118 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019A7 RID: 6567 RVA: 0x00187374 File Offset: 0x00185574
	public GClass118(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x002D4F80 File Offset: 0x002D3180
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			this.BotOwner_0.WeaponManager.Reload.Reload();
		}
		if (this.Float_5 + 25f < Time.time)
		{
			this.Float_5 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold", null);
		}
		if (!this.BotOwner_0.Memory.IsInCover && !GClass856.IsTrue100((float)this.BotOwner_0.Settings.FileSettings.Shoot.REPAIR_MALFUNCTION_IMMEDIATE_CHANCE))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "gotocover", null);
		}
		this.Float_5 = 0f;
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.repairMalfunction, "repair", null);
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x0018737E File Offset: 0x0018557E
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction();
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x00187395 File Offset: 0x00185595
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Float_5 + 0.25f < Time.time)
		{
			return new AICoreActionEndStruct("HoldExpired", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x001873BC File Offset: 0x001855BC
	public override string GetCustomData()
	{
		return this.BotOwner_0.WeaponManager.Malfunctions.GetCustomBotInfoData();
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x001873D3 File Offset: 0x001855D3
	public override string Name()
	{
		return "Malfunction";
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x001873DA File Offset: 0x001855DA
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndDogFight();
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x00187405 File Offset: 0x00185605
	public override AICoreActionEndStruct EndAttackMoving()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndAttackMoving();
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x00187430 File Offset: 0x00185630
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x0018745B File Offset: 0x0018565B
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x00187486 File Offset: 0x00185686
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndShootToSmoke();
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x001874B1 File Offset: 0x001856B1
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndSuppressFire();
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x001874DC File Offset: 0x001856DC
	public override AICoreActionEndStruct EndRepairMalfunction()
	{
		if (!this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("!HaveMalf", true);
		}
		return base.EndRepairMalfunction();
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x00187507 File Offset: 0x00185707
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return new AICoreActionEndStruct("HaveMalf", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x002D5040 File Offset: 0x002D3240
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040011E2 RID: 4578
	[NonSerialized]
	public const float Float_3 = 25f;

	// Token: 0x040011E3 RID: 4579
	[NonSerialized]
	public const float Float_4 = 0.25f;

	// Token: 0x040011E4 RID: 4580
	[NonSerialized]
	public float Float_5;
}
