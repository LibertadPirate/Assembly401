using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;

namespace EFT.Quests
{
	// Token: 0x02002143 RID: 8515
	public class ConditionFindItem : ConditionItem
	{
		// Token: 0x17002C07 RID: 11271
		// (get) Token: 0x060109C2 RID: 68034 RVA: 0x0022CD66 File Offset: 0x0022AF66
		public override bool Reversible
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002C08 RID: 11272
		// (get) Token: 0x060109C3 RID: 68035 RVA: 0x00633CB0 File Offset: 0x00631EB0
		public bool TargetIsCategory
		{
			get
			{
				if (this.TargetIsCategory_1 == null)
				{
					this.TargetIsCategory_1 = new bool?(this.target.Any((string t) => Singleton<GInterface447>.Instance.IsCategory(t)));
				}
				return this.TargetIsCategory_1.Value;
			}
		}

		// Token: 0x17002C09 RID: 11273
		// (get) Token: 0x060109C4 RID: 68036 RVA: 0x00633D0C File Offset: 0x00631F0C
		public override string FormattedDescription
		{
			get
			{
				if (!this.TargetIsCategory)
				{
					return base.FormattedDescription;
				}
				if (this.target.Length == 0)
				{
					return base.FormattedDescription;
				}
				string text;
				if (this.target.Length <= 1)
				{
					text = this.target[0].Localized(null);
				}
				else
				{
					text = string.Join("StringSeparator/Or".Localized(null), from t in this.target
					select t.Localized(null));
				}
				string arg = text;
				return string.Format("QuestCondition/Category".Localized(null), arg);
			}
		}

		// Token: 0x0400CC1B RID: 52251
		public bool countInRaid;

		// Token: 0x0400CC1C RID: 52252
		[NonSerialized]
		public bool? TargetIsCategory_1;

		// Token: 0x02003898 RID: 14488
		[CompilerGenerated]
		[Serializable]
		public class Class3561
		{
			// Token: 0x0601587D RID: 88189 RVA: 0x00262439 File Offset: 0x00260639
			public bool <get_TargetIsCategory>b__4_0(string t)
			{
				return Singleton<GInterface447>.Instance.IsCategory(t);
			}

			// Token: 0x0601587E RID: 88190 RVA: 0x00262446 File Offset: 0x00260646
			public string <get_FormattedDescription>b__7_0(string t)
			{
				return t.Localized(null);
			}

			// Token: 0x04012497 RID: 74903
			public static readonly ConditionFindItem.Class3561 class3561_0 = new ConditionFindItem.Class3561();

			// Token: 0x04012498 RID: 74904
			public static Func<string, bool> func_0;

			// Token: 0x04012499 RID: 74905
			public static Func<string, string> func_1;
		}
	}
}
