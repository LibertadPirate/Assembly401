using System;
using System.Collections.Generic;
using EFT.Quests;

// Token: 0x02002173 RID: 8563
public class GClass4043 : ConditionProgressChecker
{
	// Token: 0x06010A47 RID: 68167 RVA: 0x0022D1D1 File Offset: 0x0022B3D1
	public GClass4043(ConditionInZone condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A48 RID: 68168 RVA: 0x00636F28 File Offset: 0x00635128
	public override bool Test(object testValue)
	{
		List<string> list = testValue as List<string>;
		if (list == null)
		{
			return base.Test(testValue);
		}
		foreach (string value in list)
		{
			for (int i = 0; i < this.Condition.zoneIds.Length; i++)
			{
				if (this.Condition.zoneIds[i].Equals(value))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400CC61 RID: 52321
	public new ConditionInZone Condition;
}
