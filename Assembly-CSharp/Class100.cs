using System;
using EFT;
using UnityEngine;

// Token: 0x020002FB RID: 763
public class Class100 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016F1 RID: 5873 RVA: 0x00185426 File Offset: 0x00183626
	public Class100(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x002C60E8 File Offset: 0x002C42E8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			this.Float_4 = Time.time;
			return aicoreActionResultStruct.Value;
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "BotLogicDec", null);
		}
		if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime - Time.time > this.Float_3)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible && GClass856.IsTrue100(25f))
		{
			return this.method_14(BotLogicDecision.shootFromPlace, "sfp8");
		}
		if (goalEnemy.FirstTimeSeen - Time.time > 100f && GClass856.IsTrue100(25f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.grenadeSuicide, "chanceSuicide", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "t2h", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(GClass856.IsTrue100(50f) ? BotLogicDecision.runToCover : BotLogicDecision.runToCoverZigZag, "rtc4", null);
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x00185442 File Offset: 0x00183642
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x00185454 File Offset: 0x00183654
	public override string Name()
	{
		return "ObdolbosFight";
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x0018545B File Offset: 0x0018365B
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		this.method_13();
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x002C6228 File Offset: 0x002C4428
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.method_15())
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("endByT1", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x060016F7 RID: 5879 RVA: 0x002C6274 File Offset: 0x002C4474
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 15f)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("endByT2", true);
		}
		return base.EndHoldPosition();
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x00185469 File Offset: 0x00183669
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x060016F9 RID: 5881 RVA: 0x002C62D8 File Offset: 0x002C44D8
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.method_15())
		{
			return new AICoreActionEndStruct("endses", true);
		}
		if (Time.time - this.Float_4 > 15f)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("endByT3", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x060016FA RID: 5882 RVA: 0x002C6344 File Offset: 0x002C4544
	public void method_13()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || !goalEnemy.IsVisible)
		{
			return;
		}
		if (this.Float_5 > Time.time)
		{
			this.BotOwner_0.Tilt.Set(this.BotTiltType_0);
			return;
		}
		this.Float_5 = Time.time + GClass856.Random(0.4f, 0.7f);
		this.BotTiltType_0 = ((this.BotTiltType_0 == BotTiltType.left) ? BotTiltType.right : BotTiltType.left);
	}

	// Token: 0x060016FB RID: 5883 RVA: 0x00185471 File Offset: 0x00183671
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_14(BotLogicDecision d, string reason)
	{
		this.Float_4 = Time.time;
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(d, reason, null);
	}

	// Token: 0x060016FC RID: 5884 RVA: 0x002C63C0 File Offset: 0x002C45C0
	public bool method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return (!goalEnemy.IsVisible && Time.time - goalEnemy.PersonalLastShootTime > 4f) || !this.BotOwner_0.WeaponManager.HaveBullets || this.BotOwner_0.WeaponManager.Reload.Reloading;
	}

	// Token: 0x0400109B RID: 4251
	[NonSerialized]
	public float Float_3 = 5f;

	// Token: 0x0400109C RID: 4252
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400109D RID: 4253
	[NonSerialized]
	public BotTiltType BotTiltType_0 = BotTiltType.right;

	// Token: 0x0400109E RID: 4254
	[NonSerialized]
	public float Float_5;
}
