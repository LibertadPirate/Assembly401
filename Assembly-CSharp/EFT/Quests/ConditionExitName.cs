using System;

namespace EFT.Quests
{
	// Token: 0x02002140 RID: 8512
	public class ConditionExitName : Condition
	{
		// Token: 0x17002C04 RID: 11268
		// (get) Token: 0x060109BB RID: 68027 RVA: 0x0022CCD6 File Offset: 0x0022AED6
		public static string LocaleLocalizationKey
		{
			get
			{
				return "QuestCondition/SurviveOnLocation/ExitName";
			}
		}

		// Token: 0x17002C05 RID: 11269
		// (get) Token: 0x060109BC RID: 68028 RVA: 0x0022CCDD File Offset: 0x0022AEDD
		public override string FormattedDescription
		{
			get
			{
				if (!base.DynamicLocale)
				{
					return base.FormattedDescription;
				}
				return this.GenerateFormattedDescription();
			}
		}

		// Token: 0x060109BD RID: 68029 RVA: 0x0022CCF4 File Offset: 0x0022AEF4
		public string GenerateFormattedDescription()
		{
			if (!this.exitName.IsNullOrEmpty())
			{
				return string.Format(ConditionExitName.LocaleLocalizationKey.Localized(null), this.exitName.Localized(null));
			}
			return base.FormattedDescription;
		}

		// Token: 0x0400CC19 RID: 52249
		public string exitName;
	}
}
