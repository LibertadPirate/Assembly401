using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x02002175 RID: 8565
public class GClass4045 : ConditionProgressChecker
{
	// Token: 0x06010A4B RID: 68171 RVA: 0x0022D1F1 File Offset: 0x0022B3F1
	public GClass4045(ConditionLocation condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A4C RID: 68172 RVA: 0x00636FE8 File Offset: 0x006351E8
	public override bool Test(object testValue)
	{
		string text = testValue as string;
		if (text == null)
		{
			return base.Test(testValue);
		}
		return this.Condition.target.Any(new Func<string, bool>(GClass4045.Class3596.class3596_0.method_0)) || this.Condition.target.Contains(text);
	}

	// Token: 0x0400CC63 RID: 52323
	public new ConditionLocation Condition;

	// Token: 0x020038BD RID: 14525
	[CompilerGenerated]
	[Serializable]
	public class Class3596
	{
		// Token: 0x0601591E RID: 88350 RVA: 0x00262E9B File Offset: 0x0026109B
		public bool method_0(string target)
		{
			return target.Equals("Any", StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x04012524 RID: 75044
		public static readonly GClass4045.Class3596 class3596_0 = new GClass4045.Class3596();

		// Token: 0x04012525 RID: 75045
		public static Func<string, bool> func_0;
	}
}
