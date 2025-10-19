using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace EFT.Quests
{
	// Token: 0x0200214A RID: 8522
	public class ConditionHit : Condition
	{
		// Token: 0x17002C0D RID: 11277
		// (get) Token: 0x060109D1 RID: 68049 RVA: 0x0022CDC0 File Offset: 0x0022AFC0
		public virtual string LocalizationKey
		{
			get
			{
				return "QuestCondition/Hit";
			}
		}

		// Token: 0x17002C0E RID: 11278
		// (get) Token: 0x060109D2 RID: 68050 RVA: 0x0022CDC7 File Offset: 0x0022AFC7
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

		// Token: 0x060109D3 RID: 68051 RVA: 0x00634074 File Offset: 0x00632274
		public string GenerateFormattedDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.LocalizationKey.Localized(null));
			foreach (ConditionHit.EHitTagTypes value in GClass866<ConditionHit.EHitTagTypes>.Values)
			{
				string oldValue = "{" + GClass866<ConditionHit.EHitTagTypes>.GetName(value).ToLower() + "}";
				string localeKey = this.LocalizationKey + "/" + GClass866<ConditionHit.EHitTagTypes>.GetName(value);
				switch (value)
				{
				case ConditionHit.EHitTagTypes.Target:
				{
					string id = localeKey + "/" + this.target;
					string newValue = (string.IsNullOrEmpty(this.target) || !this.savageRole.IsNullOrEmpty<string>()) ? string.Empty : id.Localized(null);
					stringBuilder.Replace(oldValue, newValue);
					break;
				}
				case ConditionHit.EHitTagTypes.Distance:
					if (this.distance != null && this.distance.value != 0)
					{
						string arg = string.Empty;
						switch (this.distance.compareMethod)
						{
						case ECompareMethod.MoreOrEqual:
						case ECompareMethod.More:
							arg = " " + ECompareMethod.More.Localized(EStringCase.None);
							break;
						case ECompareMethod.Less:
						case ECompareMethod.LessOrEqual:
							arg = " " + ECompareMethod.Less.Localized(EStringCase.None);
							break;
						}
						string newValue2 = string.Format(localeKey.Localized(null), arg, this.distance.value);
						stringBuilder.Replace(oldValue, newValue2);
					}
					else
					{
						stringBuilder.Replace(oldValue, string.Empty);
					}
					break;
				case ConditionHit.EHitTagTypes.Weapon:
				{
					string newValue3 = (this.weapon.IsNullOrEmpty<string>() || string.IsNullOrEmpty(this.weapon.First<string>())) ? string.Empty : string.Format(localeKey.Localized(null), this.weapon.First<string>().LocalizedName());
					stringBuilder.Replace(oldValue, newValue3);
					break;
				}
				case ConditionHit.EHitTagTypes.WeaponType:
				{
					string text;
					if (!this.weaponCategories.IsNullOrEmpty<string>())
					{
						text = string.Format(localeKey.Localized(null), string.Join("StringSeparator/Or".Localized(null), from x in this.weaponCategories
						select x.Localized(null)));
					}
					else
					{
						text = string.Empty;
					}
					string newValue4 = text;
					stringBuilder.Replace(oldValue, newValue4);
					break;
				}
				case ConditionHit.EHitTagTypes.BodyPart:
				{
					string newValue5 = this.bodyPart.IsNullOrEmpty<EBodyPart>() ? string.Empty : string.Format(localeKey.Localized(null), string.Join("StringSeparator/Or".Localized(null), from x in this.bodyPart
					select (localeKey + "/" + GClass866<EBodyPart>.GetName(x)).Localized(EStringCase.Lower)));
					stringBuilder.Replace(oldValue, newValue5);
					break;
				}
				case ConditionHit.EHitTagTypes.OneSession:
				{
					string newValue6 = this.resetOnSessionEnd ? localeKey.Localized(null) : string.Empty;
					stringBuilder.Replace(oldValue, newValue6);
					break;
				}
				case ConditionHit.EHitTagTypes.BotRole:
				{
					string newValue7 = this.savageRole.IsNullOrEmpty<string>() ? string.Empty : string.Format(localeKey.Localized(null), (localeKey + "/" + this.savageRole.First<string>()).Localized(null));
					stringBuilder.Replace(oldValue, newValue7);
					break;
				}
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400CC22 RID: 52258
		public string target;

		// Token: 0x0400CC23 RID: 52259
		public GClass4018 distance;

		// Token: 0x0400CC24 RID: 52260
		public string[] weapon;

		// Token: 0x0400CC25 RID: 52261
		public string[] weaponCategories;

		// Token: 0x0400CC26 RID: 52262
		public string[][] weaponModsInclusive;

		// Token: 0x0400CC27 RID: 52263
		public string[][] weaponModsExclusive;

		// Token: 0x0400CC28 RID: 52264
		public EBodyPart[] bodyPart;

		// Token: 0x0400CC29 RID: 52265
		public string[] savageRole;

		// Token: 0x0400CC2A RID: 52266
		public GClass4019 daytime;

		// Token: 0x0400CC2B RID: 52267
		public new bool resetOnSessionEnd;

		// Token: 0x0400CC2C RID: 52268
		public string[][] enemyEquipmentInclusive;

		// Token: 0x0400CC2D RID: 52269
		public string[][] enemyEquipmentExclusive;

		// Token: 0x0400CC2E RID: 52270
		public GClass3057[] enemyHealthEffects;

		// Token: 0x0200389A RID: 14490
		public enum EHitTagTypes
		{
			// Token: 0x040124A1 RID: 74913
			Target,
			// Token: 0x040124A2 RID: 74914
			Distance,
			// Token: 0x040124A3 RID: 74915
			Weapon,
			// Token: 0x040124A4 RID: 74916
			WeaponType,
			// Token: 0x040124A5 RID: 74917
			BodyPart,
			// Token: 0x040124A6 RID: 74918
			OneSession,
			// Token: 0x040124A7 RID: 74919
			BotRole
		}

		// Token: 0x0200389B RID: 14491
		[CompilerGenerated]
		[Serializable]
		public class Class3562
		{
			// Token: 0x06015881 RID: 88193 RVA: 0x00262463 File Offset: 0x00260663
			public string <GenerateFormattedDescription>b__18_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x040124A8 RID: 74920
			public static readonly ConditionHit.Class3562 class3562_0 = new ConditionHit.Class3562();

			// Token: 0x040124A9 RID: 74921
			public static Func<string, string> func_0;
		}

		// Token: 0x0200389C RID: 14492
		[CompilerGenerated]
		public class Class3563
		{
			// Token: 0x06015883 RID: 88195 RVA: 0x00262474 File Offset: 0x00260674
			public string <GenerateFormattedDescription>b__1(EBodyPart x)
			{
				return (this.localeKey + "/" + GClass866<EBodyPart>.GetName(x)).Localized(EStringCase.Lower);
			}

			// Token: 0x040124AA RID: 74922
			public string localeKey;
		}
	}
}
