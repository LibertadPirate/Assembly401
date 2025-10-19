using System;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x0200216C RID: 8556
public class GClass4036 : ConditionProgressChecker
{
	// Token: 0x06010A38 RID: 68152 RVA: 0x006367B4 File Offset: 0x006349B4
	public GClass4036(Condition condition)
	{
		GClass4036.Class3591 @class = new GClass4036.Class3591();
		@class.condition = condition;
		base..ctor(@class.condition);
		base.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
	}

	// Token: 0x06010A39 RID: 68153 RVA: 0x0022D13B File Offset: 0x0022B33B
	public override bool Test(object testValue)
	{
		return true;
	}

	// Token: 0x020038B8 RID: 14520
	[CompilerGenerated]
	public class Class3591
	{
		// Token: 0x06015908 RID: 88328 RVA: 0x00262DD2 File Offset: 0x00260FD2
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.condition.value;
		}

		// Token: 0x04012515 RID: 75029
		public Condition condition;
	}
}
