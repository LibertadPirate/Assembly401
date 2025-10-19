using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace EFT.Quests
{
	// Token: 0x0200212C RID: 8492
	public class ConditionArenaRoundResult : Condition, GInterface517
	{
		// Token: 0x17002BEF RID: 11247
		// (get) Token: 0x06010964 RID: 67940 RVA: 0x0022C926 File Offset: 0x0022AB26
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

		// Token: 0x06010965 RID: 67941 RVA: 0x00632DD4 File Offset: 0x00630FD4
		public string GenerateFormattedDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.resultType.IsNullOrEmpty<string>();
			if (!this.roundEndType.IsNullOrEmpty<string>())
			{
				string text = string.Join("StringSeparator/Or".Localized(null), this.roundEndType.Select(delegate(string r)
				{
					string text2 = "QuestCondition/ArenaRoundResult/RoundEndType/" + r;
					if (!this.state.IsNullOrEmpty<string>() && this.state.Length == 1 && r == "TeamKilled" && this.state.Contains("BombTime"))
					{
						text2 += "Defense";
					}
					return text2.Localized(null);
				}));
				if (base.value > 1f)
				{
					stringBuilder.Append(string.Format("QuestCondition/Many{0}{1}".Localized(null), text, base.value));
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
			if (!this.state.IsNullOrEmpty<string>() && !this.state.Contains("Any"))
			{
				string value = string.Join("StringSeparator/Or", from r in this.state
				select ("QuestCondition/ArenaRoundResult/State/" + r).Localized(null));
				stringBuilder.Append(value);
			}
			return Regex.Replace(stringBuilder.ToString(), "\\s+", " ");
		}

		// Token: 0x0400CBDB RID: 52187
		public string[] resultType;

		// Token: 0x0400CBDC RID: 52188
		public string[] roundEndType;

		// Token: 0x0400CBDD RID: 52189
		public string[] state;

		// Token: 0x0200388C RID: 14476
		[CompilerGenerated]
		[Serializable]
		public class Class3550
		{
			// Token: 0x06015854 RID: 88148 RVA: 0x00262254 File Offset: 0x00260454
			public string <GenerateFormattedDescription>b__5_1(string r)
			{
				return ("QuestCondition/ArenaRoundResult/State/" + r).Localized(null);
			}

			// Token: 0x0401247B RID: 74875
			public static readonly ConditionArenaRoundResult.Class3550 class3550_0 = new ConditionArenaRoundResult.Class3550();

			// Token: 0x0401247C RID: 74876
			public static Func<string, string> func_0;
		}
	}
}
