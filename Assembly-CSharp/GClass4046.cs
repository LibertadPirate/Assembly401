using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x02002178 RID: 8568
public class GClass4046 : ConditionProgressChecker
{
	// Token: 0x06010A62 RID: 68194 RVA: 0x0022D2AE File Offset: 0x0022B4AE
	public GClass4046(ConditionTransitionLocation condition) : base(condition)
	{
		this.ConditionTransitionLocation_0 = condition;
	}

	// Token: 0x06010A63 RID: 68195 RVA: 0x0063752C File Offset: 0x0063572C
	public override bool Test(object testValue)
	{
		GClass4046.Class3597 @class = new GClass4046.Class3597();
		@class.mapName = (testValue as string);
		if (@class.mapName == null)
		{
			return base.Test(testValue);
		}
		return this.ConditionTransitionLocation_0.MapNames.Any(new Func<string, bool>(@class.method_0));
	}

	// Token: 0x0400CC6A RID: 52330
	[NonSerialized]
	public ConditionTransitionLocation ConditionTransitionLocation_0;

	// Token: 0x020038BE RID: 14526
	[CompilerGenerated]
	public class Class3597
	{
		// Token: 0x06015920 RID: 88352 RVA: 0x00262EB1 File Offset: 0x002610B1
		public bool method_0(string map)
		{
			return map.Equals(this.mapName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x04012526 RID: 75046
		public string mapName;
	}
}
