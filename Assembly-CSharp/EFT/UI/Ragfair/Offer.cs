using System;
using System.Linq;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200207C RID: 8316
	public class Offer : GInterface234
	{
		// Token: 0x0601034F RID: 66383 RVA: 0x0061B5A0 File Offset: 0x006197A0
		public static Offer CreateUnavailableOffer(string templateId)
		{
			Item item = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), templateId, null);
			return new Offer
			{
				Item = item,
				NotAvailable = true,
				Name = item.Name,
				ShortName = item.ShortName
			};
		}

		// Token: 0x1400044E RID: 1102
		// (add) Token: 0x06010350 RID: 66384 RVA: 0x0061B5F0 File Offset: 0x006197F0
		// (remove) Token: 0x06010351 RID: 66385 RVA: 0x0061B628 File Offset: 0x00619828
		public event Action<Offer, bool> OnSelectToPurchase;

		// Token: 0x17002AD4 RID: 10964
		// (get) Token: 0x06010352 RID: 66386 RVA: 0x00228348 File Offset: 0x00226548
		public int TotalItemCount
		{
			get
			{
				return this.Quantity;
			}
		}

		// Token: 0x17002AD5 RID: 10965
		// (get) Token: 0x06010353 RID: 66387 RVA: 0x00228350 File Offset: 0x00226550
		[JsonIgnore]
		public bool OnlyMoney
		{
			get
			{
				return this.Requirements != null && this.Requirements.Length == 1 && GClass3130.IsCurrencyId(this.Requirements[0].TemplateId);
			}
		}

		// Token: 0x17002AD6 RID: 10966
		// (get) Token: 0x06010354 RID: 66388 RVA: 0x0022837E File Offset: 0x0022657E
		// (set) Token: 0x06010355 RID: 66389 RVA: 0x00228386 File Offset: 0x00226586
		public string Id { get; set; }

		// Token: 0x17002AD7 RID: 10967
		// (get) Token: 0x06010356 RID: 66390 RVA: 0x0022838F File Offset: 0x0022658F
		public EMemberCategory MemberType
		{
			get
			{
				return this.User.MemberType;
			}
		}

		// Token: 0x17002AD8 RID: 10968
		// (get) Token: 0x06010357 RID: 66391 RVA: 0x0022839C File Offset: 0x0022659C
		// (set) Token: 0x06010358 RID: 66392 RVA: 0x002283A4 File Offset: 0x002265A4
		public Item Item { get; set; }

		// Token: 0x17002AD9 RID: 10969
		// (get) Token: 0x06010359 RID: 66393 RVA: 0x002283AD File Offset: 0x002265AD
		// (set) Token: 0x0601035A RID: 66394 RVA: 0x002283B5 File Offset: 0x002265B5
		public IExchangeRequirement[] Requirements { get; set; }

		// Token: 0x17002ADA RID: 10970
		// (get) Token: 0x0601035B RID: 66395 RVA: 0x002283BE File Offset: 0x002265BE
		// (set) Token: 0x0601035C RID: 66396 RVA: 0x002283C6 File Offset: 0x002265C6
		public bool SellInOnePiece { get; set; }

		// Token: 0x17002ADB RID: 10971
		// (get) Token: 0x0601035D RID: 66397 RVA: 0x002283CF File Offset: 0x002265CF
		// (set) Token: 0x0601035E RID: 66398 RVA: 0x002283D7 File Offset: 0x002265D7
		public DateTime EndTime { get; set; }

		// Token: 0x17002ADC RID: 10972
		// (get) Token: 0x0601035F RID: 66399 RVA: 0x002283E0 File Offset: 0x002265E0
		// (set) Token: 0x06010360 RID: 66400 RVA: 0x002283E8 File Offset: 0x002265E8
		public int Quantity { get; set; }

		// Token: 0x17002ADD RID: 10973
		// (get) Token: 0x06010361 RID: 66401 RVA: 0x002283F1 File Offset: 0x002265F1
		// (set) Token: 0x06010362 RID: 66402 RVA: 0x002283F9 File Offset: 0x002265F9
		public int BuyRestrictionMax { get; set; }

		// Token: 0x17002ADE RID: 10974
		// (get) Token: 0x06010363 RID: 66403 RVA: 0x00228402 File Offset: 0x00226602
		// (set) Token: 0x06010364 RID: 66404 RVA: 0x0022840A File Offset: 0x0022660A
		[JsonIgnore]
		public int BuyRestrictionCurrent { get; set; }

		// Token: 0x17002ADF RID: 10975
		// (get) Token: 0x06010365 RID: 66405 RVA: 0x0061B660 File Offset: 0x00619860
		public bool Expired
		{
			get
			{
				return (this.EndTime - EFTDateTimeClass.UtcNow).TotalSeconds.Negative();
			}
		}

		// Token: 0x17002AE0 RID: 10976
		// (get) Token: 0x06010366 RID: 66406 RVA: 0x00228413 File Offset: 0x00226613
		public bool LimitsReached
		{
			get
			{
				return this.BuyRestrictionMax > 0 && this.BuyRestrictionCurrent >= this.BuyRestrictionMax;
			}
		}

		// Token: 0x17002AE1 RID: 10977
		// (get) Token: 0x06010367 RID: 66407 RVA: 0x00228431 File Offset: 0x00226631
		public bool CanBeBought
		{
			get
			{
				return !this.NotAvailable && !this.Expired && !this.LimitsReached;
			}
		}

		// Token: 0x17002AE2 RID: 10978
		// (get) Token: 0x06010368 RID: 66408 RVA: 0x0061B68C File Offset: 0x0061988C
		public int RenewPercent
		{
			get
			{
				int quantity = this.Quantity;
				int num = 0;
				if (this.Requirements.Any<IExchangeRequirement>())
				{
					num = ((this.Requirements[0].Item is AmmoItemClass) ? (quantity / 120) : (quantity - 1));
				}
				return 25 * num;
			}
		}

		// Token: 0x17002AE3 RID: 10979
		// (get) Token: 0x06010369 RID: 66409 RVA: 0x0022844E File Offset: 0x0022664E
		public int CurrentItemCount
		{
			get
			{
				if (this.BuyRestrictionMax <= 0)
				{
					return this.Quantity;
				}
				return Mathf.Min(this.Quantity, this.BuyRestrictionMax - this.BuyRestrictionCurrent);
			}
		}

		// Token: 0x17002AE4 RID: 10980
		// (get) Token: 0x0601036A RID: 66410 RVA: 0x00228478 File Offset: 0x00226678
		public ECurrencyType MoneyType
		{
			get
			{
				return GClass3130.GetCurrencyTypeById(this.Requirements[0].TemplateId);
			}
		}

		// Token: 0x17002AE5 RID: 10981
		// (get) Token: 0x0601036B RID: 66411 RVA: 0x00228491 File Offset: 0x00226691
		// (set) Token: 0x0601036C RID: 66412 RVA: 0x00228499 File Offset: 0x00226699
		public bool AvailableTimePassed { get; set; }

		// Token: 0x0601036D RID: 66413 RVA: 0x002284A2 File Offset: 0x002266A2
		public void SelectToPurchase()
		{
			Action<Offer, bool> onSelectToPurchase = this.OnSelectToPurchase;
			if (onSelectToPurchase == null)
			{
				return;
			}
			onSelectToPurchase(this, true);
		}

		// Token: 0x0601036E RID: 66414 RVA: 0x002284B6 File Offset: 0x002266B6
		public void DeselectFromPurchase()
		{
			Action<Offer, bool> onSelectToPurchase = this.OnSelectToPurchase;
			if (onSelectToPurchase == null)
			{
				return;
			}
			onSelectToPurchase(this, false);
		}

		// Token: 0x0601036F RID: 66415 RVA: 0x002284CA File Offset: 0x002266CA
		public override string ToString()
		{
			return string.Format("Id: {0}, StartTime: {1}", this.Id, this.StartTime);
		}

		// Token: 0x0400C706 RID: 50950
		[NonSerialized]
		public const int RENEW_MODIFIER = 25;

		// Token: 0x0400C708 RID: 50952
		public long IntId;

		// Token: 0x0400C709 RID: 50953
		public int ItemsCost;

		// Token: 0x0400C70A RID: 50954
		public int RequirementsCost;

		// Token: 0x0400C70B RID: 50955
		public DateTime StartTime;

		// Token: 0x0400C70C RID: 50956
		public string Name;

		// Token: 0x0400C70D RID: 50957
		public string ShortName;

		// Token: 0x0400C70E RID: 50958
		public int LoyaltyLevel;

		// Token: 0x0400C70F RID: 50959
		public bool Locked;

		// Token: 0x0400C710 RID: 50960
		public bool UnlimitedCount;

		// Token: 0x0400C711 RID: 50961
		public int SummaryCost;

		// Token: 0x0400C712 RID: 50962
		[JsonIgnore]
		public Offer.GClass3939 User;

		// Token: 0x0400C713 RID: 50963
		[JsonIgnore]
		public bool NotAvailable;

		// Token: 0x020037D7 RID: 14295
		public class GClass3939
		{
			// Token: 0x170034FC RID: 13564
			// (get) Token: 0x0601560C RID: 87564 RVA: 0x002608F8 File Offset: 0x0025EAF8
			public string CorrectedNickname
			{
				get
				{
					return Singleton<SharedGameSettingsClass>.Instance.Game.Controller.GetCorrectedProfileNickname(this.Id, this.Nickname);
				}
			}

			// Token: 0x040121EE RID: 74222
			[JsonProperty("Id")]
			public MongoID Id;

			// Token: 0x040121EF RID: 74223
			[JsonProperty("Aid")]
			public int Aid;

			// Token: 0x040121F0 RID: 74224
			[JsonProperty("Nickname")]
			public string Nickname;

			// Token: 0x040121F1 RID: 74225
			[JsonProperty("Rating")]
			public float Rating;

			// Token: 0x040121F2 RID: 74226
			[JsonProperty("MemberType")]
			public EMemberCategory MemberType;

			// Token: 0x040121F3 RID: 74227
			[JsonProperty("Avatar")]
			public string Avatar;

			// Token: 0x040121F4 RID: 74228
			[JsonProperty("IsRatingGrowing")]
			public bool IsRatingGrowing;

			// Token: 0x040121F5 RID: 74229
			[JsonProperty("selectedMemberCategory")]
			public EMemberCategory SelectedMemberType;
		}
	}
}
