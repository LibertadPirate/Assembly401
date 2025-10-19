using System;
using System.Linq;

namespace EFT.Quests
{
	// Token: 0x02002152 RID: 8530
	public class ConditionLocation : Condition
	{
		// Token: 0x17002C14 RID: 11284
		// (get) Token: 0x060109E2 RID: 68066 RVA: 0x0022CE8C File Offset: 0x0022B08C
		public static string LocaleLocalizationKey
		{
			get
			{
				return "QuestCondition/SurviveOnLocation/Location";
			}
		}

		// Token: 0x17002C15 RID: 11285
		// (get) Token: 0x060109E3 RID: 68067 RVA: 0x0022CE93 File Offset: 0x0022B093
		public static string AnyLocaleLocalizationKey
		{
			get
			{
				return "QuestCondition/SurviveOnLocation/Any";
			}
		}

		// Token: 0x17002C16 RID: 11286
		// (get) Token: 0x060109E4 RID: 68068 RVA: 0x0022CE9A File Offset: 0x0022B09A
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

		// Token: 0x060109E5 RID: 68069 RVA: 0x006344F8 File Offset: 0x006326F8
		public string GenerateFormattedDescription()
		{
			if (this.target == null || this.target.First<string>().IsNullOrEmpty())
			{
				return base.FormattedDescription;
			}
			if (!(this.target.First<string>() == "Any"))
			{
				return ConditionLocation.LocaleLocalizationKey.Localized(null);
			}
			return ConditionLocation.AnyLocaleLocalizationKey.Localized(null);
		}

		// Token: 0x0400CC37 RID: 52279
		public string[] target;
	}
}
