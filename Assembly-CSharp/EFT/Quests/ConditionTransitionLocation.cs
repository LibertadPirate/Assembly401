using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002161 RID: 8545
	public class ConditionTransitionLocation : Condition
	{
		// Token: 0x17002C1D RID: 11293
		// (get) Token: 0x06010A04 RID: 68100 RVA: 0x0022CFFA File Offset: 0x0022B1FA
		// (set) Token: 0x06010A05 RID: 68101 RVA: 0x0022D002 File Offset: 0x0022B202
		[JsonProperty("target")]
		public string[] MapNames { get; set; }

		// Token: 0x06010A06 RID: 68102 RVA: 0x00634B00 File Offset: 0x00632D00
		public override bool HasIdentity(int identity)
		{
			if (this.Identities == null)
			{
				this.Identities = new List<int>();
				foreach (string item in this.MapNames)
				{
					List<object> list = this.IdentityFields();
					list.Add(item);
					int item2 = Condition.CalculateIdentity(list);
					this.Identities.Add(item2);
				}
			}
			return this.Identities.Contains(identity);
		}

		// Token: 0x17002C1E RID: 11294
		// (get) Token: 0x06010A07 RID: 68103 RVA: 0x0022D00B File Offset: 0x0022B20B
		public override string FormattedDescription
		{
			get
			{
				if (!this.MapNames.Any<string>())
				{
					return base.FormattedDescription;
				}
				return string.Format(base.FormattedDescription, this.MapNames.First<string>());
			}
		}

		// Token: 0x0400CC44 RID: 52292
		[NonSerialized]
		public List<int> Identities;
	}
}
