using System;
using System.Collections.Generic;

namespace EFT.Interactive
{
	// Token: 0x02001CBC RID: 7356
	public class ScavExfiltrationPoint : ExfiltrationPoint
	{
		// Token: 0x0600E0D1 RID: 57553 RVA: 0x0020D8F7 File Offset: 0x0020BAF7
		public override bool InfiltrationMatch(Player player)
		{
			return this.EligibleIds.Contains(player.Profile.Id);
		}

		// Token: 0x0400A9D2 RID: 43474
		public List<string> EligibleIds = new List<string>();
	}
}
