using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000358 RID: 856
public class GClass154 : GClass150
{
	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x06001B81 RID: 7041 RVA: 0x00189140 File Offset: 0x00187340
	// (set) Token: 0x06001B82 RID: 7042 RVA: 0x00189148 File Offset: 0x00187348
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x06001B83 RID: 7043 RVA: 0x00189151 File Offset: 0x00187351
	public GClass154(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x002DF494 File Offset: 0x002DD694
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible && (this.Float_5 < Time.time || goalEnemy.Distance < 14f))
		{
			this.Float_5 = Time.time + 4f;
			this.Float_6 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "SHOOTPERIOD", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "IsInCover", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "IsInCover", null);
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x00189166 File Offset: 0x00187366
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null;
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x0018917D File Offset: 0x0018737D
	public override string Name()
	{
		return "Run&Strike";
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x00189184 File Offset: 0x00187384
	public override void OnActivate()
	{
		base.OnActivate();
	}

	// Token: 0x06001B88 RID: 7048 RVA: 0x002DF530 File Offset: 0x002DD730
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (!this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.CanSprintPlayer && (this.BotOwner_0.Memory.CurCustomCoverPoint == null || !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted))
		{
			return this.AICoreActionEndStruct_1;
		}
		this.BotOwner_0.BotRun.EndMove();
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x0018918C File Offset: 0x0018738C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_14())
		{
			return this.AICoreActionEndStruct;
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x001891A3 File Offset: 0x001873A3
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (Time.time - this.Float_6 > this.Float_7)
		{
			return this.AICoreActionEndStruct;
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x002DF5A4 File Offset: 0x002DD7A4
	public bool method_13(CustomNavigationPoint pointOfSearch)
	{
		if (pointOfSearch == null)
		{
			return false;
		}
		HashSet<Vector3> positionsIMustCare = this.BotOwner_0.Covers.CarePositions();
		return pointOfSearch.CanIHide(positionsIMustCare, 0f, true, true);
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x002DF5D8 File Offset: 0x002DD7D8
	public bool method_14()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy.CanShoot && goalEnemy.IsVisible && this.Float_5 < Time.time;
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x001891C6 File Offset: 0x001873C6
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x040012FB RID: 4859
	[NonSerialized]
	public const float Float_3 = 14f;

	// Token: 0x040012FC RID: 4860
	[NonSerialized]
	public const float Float_4 = 4f;

	// Token: 0x040012FD RID: 4861
	[NonSerialized]
	public float Float_5;

	// Token: 0x040012FE RID: 4862
	[NonSerialized]
	public float Float_6;

	// Token: 0x040012FF RID: 4863
	[NonSerialized]
	public float Float_7 = 2f;

	// Token: 0x04001300 RID: 4864
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;
}
