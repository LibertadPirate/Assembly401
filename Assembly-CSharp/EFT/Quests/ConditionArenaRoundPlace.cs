using System;

namespace EFT.Quests
{
	// Token: 0x0200212B RID: 8491
	public class ConditionArenaRoundPlace : Condition, GInterface517
	{
		// Token: 0x17002BEE RID: 11246
		// (get) Token: 0x06010961 RID: 67937 RVA: 0x0022C907 File Offset: 0x0022AB07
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

		// Token: 0x06010962 RID: 67938 RVA: 0x00632D74 File Offset: 0x00630F74
		public string GenerateFormattedDescription()
		{
			if (!base.compareMethod.Compare((double)base.value, 1.0))
			{
				return "QuestCondition/ArenaRoundPlace/Defeat".Localized(null);
			}
			if (base.compareMethod != ECompareMethod.MoreOrEqual && base.compareMethod != ECompareMethod.More)
			{
				return "QuestCondition/ArenaRoundPlace/Win".Localized(null);
			}
			return "QuestCondition/ArenaRoundPlace/Any".Localized(null);
		}
	}
}
