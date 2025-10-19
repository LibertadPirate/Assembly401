using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.Quests
{
	// Token: 0x0200214B RID: 8523
	public class ConditionInZone : Condition
	{
		// Token: 0x17002C0F RID: 11279
		// (get) Token: 0x060109D5 RID: 68053 RVA: 0x0022CDE6 File Offset: 0x0022AFE6
		public override string FormattedDescription
		{
			get
			{
				if (!base.DynamicLocale)
				{
					return string.Format(base.FormattedDescription, string.Join(",", this.zoneIds));
				}
				return this.GenerateFormattedDescription();
			}
		}

		// Token: 0x060109D6 RID: 68054 RVA: 0x00634414 File Offset: 0x00632614
		public string GenerateFormattedDescription()
		{
			if (!this.zoneIds.IsNullOrEmpty<string>())
			{
				return string.Join(",", from x in this.zoneIds
				select x.Localized(null));
			}
			return string.Empty;
		}

		// Token: 0x0400CC2F RID: 52271
		public string[] zoneIds;

		// Token: 0x0200389D RID: 14493
		[CompilerGenerated]
		[Serializable]
		public class Class3564
		{
			// Token: 0x06015886 RID: 88198 RVA: 0x002624A6 File Offset: 0x002606A6
			public string <GenerateFormattedDescription>b__3_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x040124AB RID: 74923
			public static readonly ConditionInZone.Class3564 class3564_0 = new ConditionInZone.Class3564();

			// Token: 0x040124AC RID: 74924
			public static Func<string, string> func_0;
		}
	}
}
