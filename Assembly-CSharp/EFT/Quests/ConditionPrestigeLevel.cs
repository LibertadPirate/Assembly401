using System;

namespace EFT.Quests
{
	// Token: 0x02002156 RID: 8534
	public class ConditionPrestigeLevel : Condition
	{
		// Token: 0x17002C19 RID: 11289
		// (get) Token: 0x060109EE RID: 68078 RVA: 0x0022CF35 File Offset: 0x0022B135
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value);
			}
		}
	}
}
