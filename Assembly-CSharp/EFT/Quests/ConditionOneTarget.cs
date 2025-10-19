using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002154 RID: 8532
	public abstract class ConditionOneTarget : Condition
	{
		// Token: 0x060109E9 RID: 68073 RVA: 0x0022CED5 File Offset: 0x0022B0D5
		public override List<object> IdentityFields()
		{
			List<object> list = base.IdentityFields();
			list.Add(this.target);
			return list;
		}

		// Token: 0x17002C17 RID: 11287
		// (get) Token: 0x060109EA RID: 68074 RVA: 0x0022CEE9 File Offset: 0x0022B0E9
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, this.target, base.value);
			}
		}

		// Token: 0x060109EB RID: 68075 RVA: 0x0022CF07 File Offset: 0x0022B107
		public ConditionOneTarget()
		{
		}

		// Token: 0x0400CC39 RID: 52281
		[JsonProperty("target")]
		public string target;
	}
}
