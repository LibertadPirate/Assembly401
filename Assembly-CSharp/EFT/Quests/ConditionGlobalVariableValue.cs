using System;

namespace EFT.Quests
{
	// Token: 0x02002144 RID: 8516
	public class ConditionGlobalVariableValue : ConditionOneTarget
	{
		// Token: 0x17002C0A RID: 11274
		// (get) Token: 0x060109C6 RID: 68038 RVA: 0x0022CD71 File Offset: 0x0022AF71
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value);
			}
		}
	}
}
