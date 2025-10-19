using System;
using EFT.Quests;

// Token: 0x02002174 RID: 8564
public class GClass4044 : ConditionProgressChecker
{
	// Token: 0x06010A49 RID: 68169 RVA: 0x0022D1E1 File Offset: 0x0022B3E1
	public GClass4044(ConditionLaunchFlare condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A4A RID: 68170 RVA: 0x00636FB8 File Offset: 0x006351B8
	public override bool Test(object testValue)
	{
		string text = testValue as string;
		return text != null && text.Equals(this.Condition.zoneID);
	}

	// Token: 0x0400CC62 RID: 52322
	public new ConditionLaunchFlare Condition;
}
