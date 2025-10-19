using System;
using System.Linq;
using System.Text;
using EFT.InventoryLogic;

namespace EFT.Quests
{
	// Token: 0x02002145 RID: 8517
	public class ConditionHandoverItem : ConditionItem, GInterface516
	{
		// Token: 0x17002C0B RID: 11275
		// (get) Token: 0x060109C8 RID: 68040 RVA: 0x00633DA0 File Offset: 0x00631FA0
		public override string FormattedDescription
		{
			get
			{
				if (!base.DynamicLocale)
				{
					return string.Format(base.FormattedDescription, new object[]
					{
						(this.target.First<string>() + " ShortName").Localized(null),
						base.value,
						this.minDurability,
						this.maxDurability,
						this.dogtagLevel,
						this.onlyFoundInRaid
					});
				}
				return this.GenerateDescription();
			}
		}

		// Token: 0x17002C0C RID: 11276
		// (get) Token: 0x060109C9 RID: 68041 RVA: 0x0022CD91 File Offset: 0x0022AF91
		public string LocalizationActionKey
		{
			get
			{
				return "QuestCondition/HandoverItem";
			}
		}

		// Token: 0x060109CA RID: 68042 RVA: 0x00633E34 File Offset: 0x00632034
		public static GClass1433[] ConvertToHandoverItems(Item[] items)
		{
			GClass1433[] array = new GClass1433[items.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Item item = items[i];
				int stackObjectsCount = item.StackObjectsCount;
				array[i] = new GClass1433(item, stackObjectsCount);
			}
			return array;
		}

		// Token: 0x060109CB RID: 68043 RVA: 0x00633E70 File Offset: 0x00632070
		public string GenerateDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.LocalizationActionKey.Localized(null));
			foreach (ConditionHandoverItem.ETagHandoverTypes value in GClass866<ConditionHandoverItem.ETagHandoverTypes>.Values)
			{
				string oldValue = "{" + GClass866<ConditionHandoverItem.ETagHandoverTypes>.GetName(value).ToLower() + "}";
				string id = this.LocalizationActionKey + "/" + value.ToString();
				switch (value)
				{
				case ConditionHandoverItem.ETagHandoverTypes.Item:
				{
					string newValue = string.IsNullOrEmpty(this.target.First<string>()) ? string.Empty : this.target.First<string>().LocalizedName();
					stringBuilder.Replace(oldValue, newValue);
					break;
				}
				case ConditionHandoverItem.ETagHandoverTypes.OnlyFoundInRaid:
				{
					string newValue2 = (!this.onlyFoundInRaid) ? string.Empty : id.Localized(null);
					stringBuilder.Replace(oldValue, newValue2);
					break;
				}
				case ConditionHandoverItem.ETagHandoverTypes.Durability:
					if ((this.minDurability == 0 && this.maxDurability == 100) || this.minDurability == this.maxDurability)
					{
						stringBuilder.Replace(oldValue, string.Empty);
					}
					else
					{
						stringBuilder.Replace(oldValue, string.Format(id.Localized(null), this.minDurability, this.maxDurability));
					}
					break;
				case ConditionHandoverItem.ETagHandoverTypes.DurabilityStrict:
				{
					string newValue3 = (this.minDurability != this.maxDurability || this.minDurability == 0) ? string.Empty : string.Format(id.Localized(null), this.maxDurability.ToString());
					stringBuilder.Replace(oldValue, newValue3);
					break;
				}
				case ConditionHandoverItem.ETagHandoverTypes.IsEncoded:
				{
					string newValue4 = (!this.isEncoded) ? string.Empty : id.Localized(null);
					stringBuilder.Replace(oldValue, newValue4);
					break;
				}
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x02003899 RID: 14489
		public enum ETagHandoverTypes
		{
			// Token: 0x0401249B RID: 74907
			Item,
			// Token: 0x0401249C RID: 74908
			OnlyFoundInRaid,
			// Token: 0x0401249D RID: 74909
			Durability,
			// Token: 0x0401249E RID: 74910
			DurabilityStrict,
			// Token: 0x0401249F RID: 74911
			IsEncoded
		}
	}
}
