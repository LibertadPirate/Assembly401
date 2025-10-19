using System;

namespace EFT.Quests
{
	// Token: 0x02002125 RID: 8485
	public class ConditionArenaPlayerInTeamPlace : Condition, GInterface517
	{
		// Token: 0x17002BE8 RID: 11240
		// (get) Token: 0x06010951 RID: 67921 RVA: 0x0022C847 File Offset: 0x0022AA47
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

		// Token: 0x06010952 RID: 67922 RVA: 0x0022C85E File Offset: 0x0022AA5E
		public string GenerateFormattedDescription()
		{
			return string.Format("QuestCondition/ArenaPlayerInTeamPlace{0}".Localized(null), base.value);
		}
	}
}
