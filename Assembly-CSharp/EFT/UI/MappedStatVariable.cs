using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D6A RID: 7530
	[Serializable]
	public class MappedStatVariable : StatVariable
	{
		// Token: 0x0600E67D RID: 59005 RVA: 0x0021170F File Offset: 0x0020F90F
		public MappedStatVariable(MongoID id, string nameKey, ValueMapping[] mappings, bool showIfZeroValue = false) : base(id, nameKey, showIfZeroValue)
		{
			this.mappings = mappings;
		}

		// Token: 0x170027C8 RID: 10184
		// (get) Token: 0x0600E67E RID: 59006 RVA: 0x00211722 File Offset: 0x0020F922
		public override ETextGameVariableType Type
		{
			get
			{
				return ETextGameVariableType.Mapped;
			}
		}

		// Token: 0x0600E67F RID: 59007 RVA: 0x005AC8CC File Offset: 0x005AAACC
		public override string GetDisplayText(int currentValue)
		{
			ValueMapping valueMapping = MappedStatVariable.smethod_0(this.mappings, currentValue);
			string str = string.Empty;
			if (!this.NameKey.IsNullOrEmpty())
			{
				str = base.GetDisplayName().Localized(null) + ": ";
			}
			string text;
			if (valueMapping != null)
			{
				if ((text = valueMapping.localizationKey) != null)
				{
					goto IL_4E;
				}
			}
			text = currentValue.ToString();
			IL_4E:
			string text2 = text;
			string str2 = (valueMapping != null) ? text2.Localized(null) : text2;
			return str + str2;
		}

		// Token: 0x0600E680 RID: 59008 RVA: 0x00211725 File Offset: 0x0020F925
		public string GetLocalizedVariableValue(int currentValue)
		{
			ValueMapping valueMapping = MappedStatVariable.smethod_0(this.mappings, currentValue);
			if (valueMapping == null)
			{
				return null;
			}
			return valueMapping.localizationKey.Localized(null);
		}

		// Token: 0x0600E681 RID: 59009 RVA: 0x005AC93C File Offset: 0x005AAB3C
		public static ValueMapping smethod_0(ValueMapping[] mappings, int value)
		{
			if (mappings == null)
			{
				return null;
			}
			foreach (ValueMapping valueMapping in mappings)
			{
				if (valueMapping.value == value)
				{
					return valueMapping;
				}
			}
			Debug.LogError(string.Format("No mapping found for value {0}", value));
			return null;
		}

		// Token: 0x0400AE82 RID: 44674
		public ValueMapping[] mappings;
	}
}
