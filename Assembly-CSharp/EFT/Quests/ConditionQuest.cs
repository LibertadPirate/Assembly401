using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002157 RID: 8535
	public class ConditionQuest : ConditionOneTarget
	{
		// Token: 0x060109F0 RID: 68080 RVA: 0x00634554 File Offset: 0x00632754
		public override List<object> IdentityFields()
		{
			List<object> list = base.IdentityFields();
			foreach (EQuestStatus equestStatus in this.statuses)
			{
				list.Add(equestStatus);
			}
			list.Add(this.availableAfter);
			return list;
		}

		// Token: 0x060109F1 RID: 68081 RVA: 0x0022CF55 File Offset: 0x0022B155
		[OnDeserialized]
		public void OnDeserialized(StreamingContext context)
		{
			base.value = 1f;
		}

		// Token: 0x0400CC3B RID: 52283
		[JsonProperty("status")]
		public EQuestStatus[] statuses;

		// Token: 0x0400CC3C RID: 52284
		public int availableAfter;
	}
}
