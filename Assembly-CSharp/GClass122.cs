using System;
using EFT;
using UnityEngine;

// Token: 0x0200033B RID: 827
public abstract class GClass122 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019D7 RID: 6615 RVA: 0x00187756 File Offset: 0x00185956
	public GClass122(BotOwner bot, int priority, GClass48 avoidDangerLayer) : base(bot, priority)
	{
		this.Gclass48_0 = avoidDangerLayer;
	}

	// Token: 0x060019D8 RID: 6616 RVA: 0x00187793 File Offset: 0x00185993
	public override AICoreActionEndStruct EndPlantMine()
	{
		this.BotOwner_0.MinesData.ManualUpdate();
		if (this.BotOwner_0.MinesData.Planting)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x001877C4 File Offset: 0x001859C4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_13(string info, CustomNavigationPoint target)
	{
		this.Bool_5 = true;
		if (this.method_14())
		{
			this.Float_6 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, info, null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.moveStealthy, info, null);
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x001877F2 File Offset: 0x001859F2
	public override AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x00187818 File Offset: 0x00185A18
	public override AICoreActionEndStruct EndGoSomePointTactical()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x002D54D8 File Offset: 0x002D36D8
	public bool method_14()
	{
		CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
		if (curCustomCoverPoint != null && Time.time - this.BotOwner_0.MinesData.LastPlantTime > this.Float_5)
		{
			if (Time.time - this.Float_6 < this.Float_3)
			{
				return false;
			}
			if ((curCustomCoverPoint.Position - this.BotOwner_0.Position).sqrMagnitude > this.Float_4)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x0018783E File Offset: 0x00185A3E
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x00187846 File Offset: 0x00185A46
	public bool method_15()
	{
		return Time.time - this.Gclass48_0.LastUseAvoidLayer > 20f;
	}

	// Token: 0x040011E9 RID: 4585
	[NonSerialized]
	public GClass48 Gclass48_0;

	// Token: 0x040011EA RID: 4586
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011EB RID: 4587
	[NonSerialized]
	public float Float_3 = 20f;

	// Token: 0x040011EC RID: 4588
	[NonSerialized]
	public float Float_4 = 400f;

	// Token: 0x040011ED RID: 4589
	[NonSerialized]
	public float Float_5 = 50f;

	// Token: 0x040011EE RID: 4590
	[NonSerialized]
	public float Float_6 = -9999f;

	// Token: 0x040011EF RID: 4591
	[NonSerialized]
	public bool Bool_5;
}
