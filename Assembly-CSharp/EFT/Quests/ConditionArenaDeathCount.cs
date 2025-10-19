using System;

namespace EFT.Quests
{
	// Token: 0x02002120 RID: 8480
	public class ConditionArenaDeathCount : Condition, GInterface517
	{
		// Token: 0x17002BE4 RID: 11236
		// (get) Token: 0x06010945 RID: 67909 RVA: 0x0022C7D3 File Offset: 0x0022A9D3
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

		// Token: 0x06010946 RID: 67910 RVA: 0x00632834 File Offset: 0x00630A34
		public string GenerateFormattedDescription()
		{
			if (!base.compareMethod.Compare((double)base.value, 0.0))
			{
				switch (base.compareMethod)
				{
				case ECompareMethod.MoreOrEqual:
					return string.Format("QuestCondition/ArenaDeathCount/More{0}".Localized(null), base.value - 1f);
				case ECompareMethod.Equal:
					return string.Format("QuestCondition/ArenaDeathCount/Equal{0}".Localized(null), base.value);
				case ECompareMethod.More:
					return string.Format("QuestCondition/ArenaDeathCount/More{0}".Localized(null), base.value);
				case ECompareMethod.Less:
					return string.Format("QuestCondition/ArenaDeathCount/LessOrEqual{0}".Localized(null), base.value - 1f);
				case ECompareMethod.LessOrEqual:
					return string.Format("QuestCondition/ArenaDeathCount/LessOrEqual{0}".Localized(null), base.value);
				}
				return string.Empty;
			}
			if (base.compareMethod == ECompareMethod.MoreOrEqual)
			{
				return string.Empty;
			}
			return "QuestCondition/ArenaDeathCount/NeverDie".Localized(null);
		}
	}
}
