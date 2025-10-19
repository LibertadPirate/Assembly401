using System;
using EFT;
using UnityEngine;

// Token: 0x0200031F RID: 799
public class GClass137 : GClass135
{
	// Token: 0x0600189D RID: 6301 RVA: 0x001866A3 File Offset: 0x001848A3
	public GClass137(BotOwner bot, int priority, bool tryFinGreenFirst, CoverLevel minGreenPointCoverLevel = CoverLevel.Lay, bool usePeriodForceReched = false) : base(bot, priority, tryFinGreenFirst, minGreenPointCoverLevel, usePeriodForceReched)
	{
		this.method_17();
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x001866D9 File Offset: 0x001848D9
	public void method_17()
	{
		this.Float_6 = GClass856.Random(this.Float_7, this.Float_8);
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x002CFAD8 File Offset: 0x002CDCD8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > this.Float_6)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				return this.AICoreActionEndStruct;
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (Time.time - this.BotOwner_0.Mover.LastEndPathTime > this.Float_6)
			{
				return this.AICoreActionEndStruct;
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x002CFB74 File Offset: 0x002CDD74
	public override CustomNavigationPoint GetPoint()
	{
		Vector3 pos = this.Vector3_0 + GClass856.RandomHorizontal(20f, 50f);
		return this.BotOwner_0.BotsGroup.CoverPointMaster.GetFreeClosePoint(pos, this.BotOwner_0.Covers, -1f);
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x001866F2 File Offset: 0x001848F2
	public override string Name()
	{
		return "InfStayAtPos";
	}

	// Token: 0x04001179 RID: 4473
	[NonSerialized]
	public float Float_6 = 90f;

	// Token: 0x0400117A RID: 4474
	[NonSerialized]
	public float Float_7 = 5f;

	// Token: 0x0400117B RID: 4475
	[NonSerialized]
	public float Float_8 = 10f;
}
