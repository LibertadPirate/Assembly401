using System;

namespace EFT.Quests
{
	// Token: 0x02002151 RID: 8529
	public class ConditionLevel : Condition
	{
		// Token: 0x17002C13 RID: 11283
		// (get) Token: 0x060109E0 RID: 68064 RVA: 0x0022CE6C File Offset: 0x0022B06C
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value);
			}
		}
	}
}
