using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace EFT.Quests
{
	// Token: 0x02002127 RID: 8487
	public class ConditionArenaPreset : Condition
	{
		// Token: 0x17002BEA RID: 11242
		// (get) Token: 0x06010956 RID: 67926 RVA: 0x0022C892 File Offset: 0x0022AA92
		public virtual string LocalizationFormatKey
		{
			get
			{
				return "QuestCondition/Preset";
			}
		}

		// Token: 0x17002BEB RID: 11243
		// (get) Token: 0x06010957 RID: 67927 RVA: 0x0022C899 File Offset: 0x0022AA99
		public virtual string LocalizationKey
		{
			get
			{
				return "QuestCondition/Preset";
			}
		}

		// Token: 0x17002BEC RID: 11244
		// (get) Token: 0x06010958 RID: 67928 RVA: 0x0022C8A0 File Offset: 0x0022AAA0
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

		// Token: 0x06010959 RID: 67929 RVA: 0x00632A48 File Offset: 0x00630C48
		public string GenerateFormattedDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.LocalizationFormatKey.Localized(null));
			foreach (ConditionArenaPreset.EPresetTagTypes value in GClass866<ConditionArenaPreset.EPresetTagTypes>.Values)
			{
				string oldValue = "{" + GClass866<ConditionArenaPreset.EPresetTagTypes>.GetName(value).ToLower() + "}";
				string str = this.LocalizationKey + "/" + GClass866<ConditionArenaPreset.EPresetTagTypes>.GetName(value);
				switch (value)
				{
				case ConditionArenaPreset.EPresetTagTypes.PresetTier:
				{
					string newValue;
					if (this.tierIds.IsNullOrEmpty<string>())
					{
						newValue = string.Empty;
					}
					else
					{
						newValue = string.Format((str + "{0}").Localized(null), string.Join("StringSeparator/Or".Localized(null), from x in this.tierIds
						select x.Localized(null)));
					}
					stringBuilder.Replace(oldValue, newValue);
					break;
				}
				case ConditionArenaPreset.EPresetTagTypes.PresetType:
				{
					string newValue2;
					if (this.classIds.IsNullOrEmpty<string>())
					{
						newValue2 = (this.presetIds.IsNullOrEmpty<string>() ? string.Empty : (str + "/Any").Localized(null));
					}
					else
					{
						newValue2 = string.Format((str + "{0}").Localized(null), string.Join("StringSeparator/Or".Localized(null), from x in this.classIds
						select (this.LocalizationFormatKey + "/" + x).Localized(null)));
					}
					stringBuilder.Replace(oldValue, newValue2);
					break;
				}
				case ConditionArenaPreset.EPresetTagTypes.PresetId:
				{
					string newValue3;
					if (this.presetIds.IsNullOrEmpty<string>())
					{
						newValue3 = string.Empty;
					}
					else
					{
						newValue3 = string.Format((str + "{0}").Localized(null), string.Join("StringSeparator/Or".Localized(null), from x in this.presetIds
						select x.Localized(null)));
					}
					stringBuilder.Replace(oldValue, newValue3);
					break;
				}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400CBD7 RID: 52183
		public string[] tierIds;

		// Token: 0x0400CBD8 RID: 52184
		public string[] classIds;

		// Token: 0x0400CBD9 RID: 52185
		public string[] presetIds;

		// Token: 0x0200388A RID: 14474
		public enum EPresetTagTypes
		{
			// Token: 0x04012475 RID: 74869
			PresetTier,
			// Token: 0x04012476 RID: 74870
			PresetType,
			// Token: 0x04012477 RID: 74871
			PresetId
		}

		// Token: 0x0200388B RID: 14475
		[CompilerGenerated]
		[Serializable]
		public class Class3549
		{
			// Token: 0x06015850 RID: 88144 RVA: 0x0026222E File Offset: 0x0026042E
			public string <GenerateFormattedDescription>b__10_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06015851 RID: 88145 RVA: 0x00262237 File Offset: 0x00260437
			public string <GenerateFormattedDescription>b__10_2(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x04012478 RID: 74872
			public static readonly ConditionArenaPreset.Class3549 class3549_0 = new ConditionArenaPreset.Class3549();

			// Token: 0x04012479 RID: 74873
			public static Func<string, string> func_0;

			// Token: 0x0401247A RID: 74874
			public static Func<string, string> func_1;
		}
	}
}
