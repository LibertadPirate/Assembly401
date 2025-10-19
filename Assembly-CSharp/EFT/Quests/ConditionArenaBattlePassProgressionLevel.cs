using System;

namespace EFT.Quests
{
	// Token: 0x0200211E RID: 8478
	public class ConditionArenaBattlePassProgressionLevel : Condition
	{
		// Token: 0x17002BE2 RID: 11234
		// (get) Token: 0x06010941 RID: 67905 RVA: 0x0022C793 File Offset: 0x0022A993
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value);
			}
		}
	}
}
