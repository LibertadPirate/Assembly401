using System;

namespace EFT.Quests
{
	// Token: 0x0200211F RID: 8479
	public class ConditionArenaBattlePassUnlockedItems : Condition
	{
		// Token: 0x17002BE3 RID: 11235
		// (get) Token: 0x06010943 RID: 67907 RVA: 0x0022C7B3 File Offset: 0x0022A9B3
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value);
			}
		}
	}
}
