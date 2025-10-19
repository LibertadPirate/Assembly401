using System;
using System.Linq;

namespace EFT.Quests
{
	// Token: 0x02002141 RID: 8513
	public class ConditionExitStatus : Condition
	{
		// Token: 0x17002C06 RID: 11270
		// (get) Token: 0x060109BF RID: 68031 RVA: 0x0022CD2E File Offset: 0x0022AF2E
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, base.value, this.status.First<ExitStatus>());
			}
		}

		// Token: 0x0400CC1A RID: 52250
		public ExitStatus[] status;
	}
}
