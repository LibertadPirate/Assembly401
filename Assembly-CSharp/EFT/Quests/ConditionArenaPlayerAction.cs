using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace EFT.Quests
{
	// Token: 0x02002124 RID: 8484
	public class ConditionArenaPlayerAction : Condition, GInterface517
	{
		// Token: 0x17002BE7 RID: 11239
		// (get) Token: 0x0601094E RID: 67918 RVA: 0x0022C828 File Offset: 0x0022AA28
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

		// Token: 0x0601094F RID: 67919 RVA: 0x0063299C File Offset: 0x00630B9C
		public string GenerateFormattedDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.actions.IsNullOrEmpty<string>())
			{
				string text = string.Join("StringSeparator/Or".Localized(null), from a in this.actions
				select ("QuestCondition/ArenaPlayerAction/" + a).Localized(null));
				if (base.value > 1f)
				{
					stringBuilder.Append(string.Format("QuestCondition/Many{0}{1}".Localized(null), text, base.value));
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
			return Regex.Replace(stringBuilder.ToString(), "\\s+", " ");
		}

		// Token: 0x0400CBD6 RID: 52182
		public string[] actions;

		// Token: 0x02003889 RID: 14473
		[CompilerGenerated]
		[Serializable]
		public class Class3548
		{
			// Token: 0x0601584D RID: 88141 RVA: 0x00262207 File Offset: 0x00260407
			public string <GenerateFormattedDescription>b__3_0(string a)
			{
				return ("QuestCondition/ArenaPlayerAction/" + a).Localized(null);
			}

			// Token: 0x04012472 RID: 74866
			public static readonly ConditionArenaPlayerAction.Class3548 class3548_0 = new ConditionArenaPlayerAction.Class3548();

			// Token: 0x04012473 RID: 74867
			public static Func<string, string> func_0;
		}
	}
}
