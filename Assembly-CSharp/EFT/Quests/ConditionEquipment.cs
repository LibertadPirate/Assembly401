using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;

namespace EFT.Quests
{
	// Token: 0x0200213E RID: 8510
	public class ConditionEquipment : Condition
	{
		// Token: 0x17002C02 RID: 11266
		// (get) Token: 0x060109B6 RID: 68022 RVA: 0x00633B98 File Offset: 0x00631D98
		public bool TargetIsCategory
		{
			get
			{
				if (this.TargetIsCategory_1 == null)
				{
					this.TargetIsCategory_1 = new bool?(this.equipmentInclusive.Any((string[] group) => group.Any((string target) => Singleton<GInterface447>.Instance.IsCategory(target))));
				}
				return this.TargetIsCategory_1.Value;
			}
		}

		// Token: 0x17002C03 RID: 11267
		// (get) Token: 0x060109B7 RID: 68023 RVA: 0x00633BF4 File Offset: 0x00631DF4
		public override string FormattedDescription
		{
			get
			{
				if (!this.TargetIsCategory)
				{
					return base.FormattedDescription;
				}
				List<string> list = this.equipmentInclusive.SelectMany((string[] e) => e).ToList<string>();
				if (list.Count == 0)
				{
					return base.FormattedDescription;
				}
				string text;
				if (list.Count <= 1)
				{
					text = list[0].Localized(null);
				}
				else
				{
					text = string.Join("StringSeparator/Or".Localized(null), from t in list
					select t.Localized(null));
				}
				string arg = text;
				return string.Format("QuestCondition/Inventory".Localized(null), arg);
			}
		}

		// Token: 0x0400CC15 RID: 52245
		public bool IncludeNotEquippedItems;

		// Token: 0x0400CC16 RID: 52246
		public string[][] equipmentInclusive;

		// Token: 0x0400CC17 RID: 52247
		public string[][] equipmentExclusive;

		// Token: 0x0400CC18 RID: 52248
		[NonSerialized]
		public bool? TargetIsCategory_1;

		// Token: 0x02003897 RID: 14487
		[CompilerGenerated]
		[Serializable]
		public class Class3560
		{
			// Token: 0x06015877 RID: 88183 RVA: 0x002623E5 File Offset: 0x002605E5
			public bool <get_TargetIsCategory>b__4_0(string[] group)
			{
				return group.Any((string target) => Singleton<GInterface447>.Instance.IsCategory(target));
			}

			// Token: 0x06015878 RID: 88184 RVA: 0x0026240C File Offset: 0x0026060C
			public bool <get_TargetIsCategory>b__4_1(string target)
			{
				return Singleton<GInterface447>.Instance.IsCategory(target);
			}

			// Token: 0x06015879 RID: 88185 RVA: 0x00262419 File Offset: 0x00260619
			public IEnumerable<string> <get_FormattedDescription>b__7_0(string[] e)
			{
				return e;
			}

			// Token: 0x0601587A RID: 88186 RVA: 0x0026241C File Offset: 0x0026061C
			public string <get_FormattedDescription>b__7_1(string t)
			{
				return t.Localized(null);
			}

			// Token: 0x04012492 RID: 74898
			public static readonly ConditionEquipment.Class3560 class3560_0 = new ConditionEquipment.Class3560();

			// Token: 0x04012493 RID: 74899
			public static Func<string, bool> func_0;

			// Token: 0x04012494 RID: 74900
			public static Func<string[], bool> func_1;

			// Token: 0x04012495 RID: 74901
			public static Func<string[], IEnumerable<string>> func_2;

			// Token: 0x04012496 RID: 74902
			public static Func<string, string> func_3;
		}
	}
}
