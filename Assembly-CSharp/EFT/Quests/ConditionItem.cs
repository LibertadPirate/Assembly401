using System;
using System.Linq;

namespace EFT.Quests
{
	// Token: 0x0200214D RID: 8525
	public class ConditionItem : ConditionMultipleTargets
	{
		// Token: 0x17002C10 RID: 11280
		// (get) Token: 0x060109D8 RID: 68056 RVA: 0x00634468 File Offset: 0x00632668
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, new object[]
				{
					(this.target.First<string>() + " ShortName").Localized(null),
					base.value,
					this.minDurability,
					this.maxDurability,
					this.dogtagLevel,
					this.onlyFoundInRaid,
					this.isEncoded
				});
			}
		}

		// Token: 0x0400CC30 RID: 52272
		public int minDurability;

		// Token: 0x0400CC31 RID: 52273
		public int maxDurability;

		// Token: 0x0400CC32 RID: 52274
		public int dogtagLevel;

		// Token: 0x0400CC33 RID: 52275
		public bool onlyFoundInRaid;

		// Token: 0x0400CC34 RID: 52276
		public bool isEncoded;
	}
}
