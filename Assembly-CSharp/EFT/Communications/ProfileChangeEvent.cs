using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace EFT.Communications
{
	// Token: 0x020014B1 RID: 5297
	[Serializable]
	public class ProfileChangeEvent
	{
		// Token: 0x1400028C RID: 652
		// (add) Token: 0x0600A9EB RID: 43499 RVA: 0x004FC804 File Offset: 0x004FAA04
		// (remove) Token: 0x0600A9EC RID: 43500 RVA: 0x004FC83C File Offset: 0x004FAA3C
		public event Action OnUpdate;

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x0600A9ED RID: 43501 RVA: 0x004FC874 File Offset: 0x004FAA74
		public string EntityName
		{
			get
			{
				switch (this.Type)
				{
				case ENotificationType.TraderStanding:
				case ENotificationType.TraderSalesSum:
				case ENotificationType.UnlockTrader:
				case ENotificationType.TraderStandingDelta:
				case ENotificationType.TraderSalesSumDelta:
					return (this.Entity + " Nickname").Localized(null);
				case ENotificationType.ProfileLevel:
				case ENotificationType.StashRows:
				case ENotificationType.ProfileLockTimer:
				case ENotificationType.ProfileExperienceDelta:
					return null;
				case ENotificationType.AssortmentUnlockRule:
				case ENotificationType.ExamineItems:
					return (this.Entity + " ShortName").Localized(null);
				}
				if (!string.IsNullOrEmpty(this.Entity))
				{
					return this.Entity.Localized(null);
				}
				return null;
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x0600A9EE RID: 43502 RVA: 0x004FC91C File Offset: 0x004FAB1C
		public string Description
		{
			get
			{
				Enum @enum = this.Type;
				string text = (this.Value != null) ? this.Value.GetValueOrDefault().ToString() : null;
				if (@enum is ENotificationType)
				{
					switch ((ENotificationType)@enum)
					{
					case ENotificationType.ProfileLevel:
						text = InfoClass.GetLevel((int)this.Value.Value).ToString();
						break;
					case ENotificationType.AssortmentUnlockRule:
					{
						double? value = this.Value;
						double num = 0.0;
						@enum = ((value.GetValueOrDefault() > num & value != null) ? ENotificationType.AssortmentUnlockRule : ProfileChangeEvent.EAuxiliaryTypes.AssortmentLockRule);
						break;
					}
					case ENotificationType.ExamineItems:
					{
						double? value = this.Value;
						double num = 0.0;
						@enum = ((value.GetValueOrDefault() > num & value != null) ? ENotificationType.ExamineItems : ProfileChangeEvent.EAuxiliaryTypes.ForgetItems);
						break;
					}
					case ENotificationType.UnlockTrader:
					{
						double? value = this.Value;
						double num = 0.0;
						@enum = ((value.GetValueOrDefault() > num & value != null) ? ENotificationType.UnlockTrader : ProfileChangeEvent.EAuxiliaryTypes.LockTrader);
						break;
					}
					case ENotificationType.ProfileLockTimer:
					{
						double? value = this.Value;
						double num = 0.0;
						@enum = ((value.GetValueOrDefault() > num & value != null) ? ENotificationType.ProfileLockTimer : ProfileChangeEvent.EAuxiliaryTypes.ProfileUnlock);
						break;
					}
					case ENotificationType.ProfileExperienceDelta:
					case ENotificationType.TraderStandingDelta:
					case ENotificationType.TraderSalesSumDelta:
					case ENotificationType.SkillPointsDelta:
					case ENotificationType.MasteringSkillDelta:
						if (this.Value.Value.Positive())
						{
							text = "+" + text;
						}
						break;
					}
				}
				string text2 = ("ProfileEvent/" + @enum.ToString()).Localized(null);
				List<string> list = new List<string>();
				string entityName = this.EntityName;
				if (!string.IsNullOrEmpty(entityName))
				{
					list.Add(entityName);
				}
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
				if (list.Any<string>())
				{
					string format = text2;
					object[] args = list.ToArray();
					text2 = string.Format(format, args);
				}
				return text2;
			}
		}

		// Token: 0x0600A9EF RID: 43503 RVA: 0x001E91E3 File Offset: 0x001E73E3
		public void Redeem()
		{
			this.Redeemed = true;
			Action onUpdate = this.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}

		// Token: 0x0600A9F0 RID: 43504 RVA: 0x001E91FC File Offset: 0x001E73FC
		public void Restore()
		{
			this.Redeemed = false;
			Action onUpdate = this.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}

		// Token: 0x0400894C RID: 35148
		[JsonProperty("_id")]
		public string Id;

		// Token: 0x0400894D RID: 35149
		public string MessageId;

		// Token: 0x0400894E RID: 35150
		public ENotificationType Type;

		// Token: 0x0400894F RID: 35151
		public string Entity;

		// Token: 0x04008950 RID: 35152
		public double? Value;

		// Token: 0x04008951 RID: 35153
		public bool Redeemed;

		// Token: 0x02002E95 RID: 11925
		public enum EAuxiliaryTypes
		{
			// Token: 0x04010260 RID: 66144
			ProfileUnlock,
			// Token: 0x04010261 RID: 66145
			LockTrader,
			// Token: 0x04010262 RID: 66146
			AssortmentLockRule,
			// Token: 0x04010263 RID: 66147
			ForgetItems
		}
	}
}
