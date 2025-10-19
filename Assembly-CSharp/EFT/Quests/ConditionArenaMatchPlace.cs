using System;

namespace EFT.Quests
{
	// Token: 0x02002123 RID: 8483
	public class ConditionArenaMatchPlace : Condition, GInterface517
	{
		// Token: 0x17002BE6 RID: 11238
		// (get) Token: 0x0601094B RID: 67915 RVA: 0x0022C809 File Offset: 0x0022AA09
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

		// Token: 0x0601094C RID: 67916 RVA: 0x0063293C File Offset: 0x00630B3C
		public string GenerateFormattedDescription()
		{
			if (!base.compareMethod.Compare((double)base.value, 1.0))
			{
				return "QuestCondition/ArenaMatchPlace/Defeat".Localized(null);
			}
			if (base.compareMethod != ECompareMethod.MoreOrEqual && base.compareMethod != ECompareMethod.More)
			{
				return "QuestCondition/ArenaMatchPlace/Win".Localized(null);
			}
			return "QuestCondition/ArenaMatchPlace/Any".Localized(null);
		}
	}
}
