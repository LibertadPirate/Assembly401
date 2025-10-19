using System;

namespace EFT.Quests
{
	// Token: 0x0200212A RID: 8490
	public class ConditionArenaRoundCount : Condition, GInterface517
	{
		// Token: 0x17002BED RID: 11245
		// (get) Token: 0x0601095E RID: 67934 RVA: 0x0022C8E8 File Offset: 0x0022AAE8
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

		// Token: 0x0601095F RID: 67935 RVA: 0x00632C78 File Offset: 0x00630E78
		public string GenerateFormattedDescription()
		{
			if (base.compareMethod.Compare((double)base.value, 0.0) && base.compareMethod == ECompareMethod.MoreOrEqual)
			{
				return string.Empty;
			}
			switch (base.compareMethod)
			{
			case ECompareMethod.MoreOrEqual:
				return string.Format("QuestCondition/ArenaRoundCount/More{0}".Localized(null), base.value - 1f);
			case ECompareMethod.Equal:
				return string.Format("QuestCondition/ArenaRoundCount/Equal{0}".Localized(null), base.value);
			case ECompareMethod.More:
				return string.Format("QuestCondition/ArenaRoundCount/More{0}".Localized(null), base.value);
			case ECompareMethod.Less:
				return string.Format("QuestCondition/ArenaRoundCount/LessOrEqual{0}".Localized(null), base.value - 1f);
			case ECompareMethod.LessOrEqual:
				return string.Format("QuestCondition/ArenaRoundCount/LessOrEqual{0}".Localized(null), base.value);
			}
			return string.Empty;
		}
	}
}
