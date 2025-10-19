using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200208F RID: 8335
	public class FiltersPanel : UIElement
	{
		// Token: 0x17002AF9 RID: 11001
		// (get) Token: 0x060103ED RID: 66541 RVA: 0x00228BAF File Offset: 0x00226DAF
		// (set) Token: 0x060103EE RID: 66542 RVA: 0x00228BB7 File Offset: 0x00226DB7
		public bool Boolean_0 { get; set; }

		// Token: 0x17002AFA RID: 11002
		// (get) Token: 0x060103EF RID: 66543 RVA: 0x0061E198 File Offset: 0x0061C398
		public RagfairFilterButton RagfairFilterButton_0
		{
			get
			{
				switch (this.ragFairClass.FilterRule.SortType)
				{
				case ESortType.Barter:
					return this._barterButton;
				case ESortType.Rating:
					return this._ratingButton;
				case ESortType.OfferItem:
					return this._offerItemButton;
				case ESortType.Price:
					return this._priceButton;
				case ESortType.ExpirationDate:
					return this._expirationButton;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x060103F0 RID: 66544 RVA: 0x0061E1FC File Offset: 0x0061C3FC
		public void Show(RagFairClass ragfair, EViewListType type)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.list_0.Clear();
			this.ragFairClass = ragfair;
			this.ragFairClass.OnGettingOffersProcessing += this.method_5;
			this.UI.AddDisposable(new Action(this.method_6));
			this.ragFairClass.OnOfferSelected += this.method_0;
			this.UI.AddDisposable(new Action(this.method_7));
			this._checkBox.gameObject.SetActive(type == EViewListType.WeaponBuild);
			this.UI.SubscribeEvent<bool>(this._checkBox.onValueChanged, new UnityAction<bool>(this.method_1));
			this.method_2(this._barterButton, ESortType.Barter);
			this.method_2(this._ratingButton, ESortType.Rating);
			this.method_2(this._offerItemButton, ESortType.OfferItem);
			this.method_2(this._priceButton, ESortType.Price);
			this.method_2(this._expirationButton, ESortType.ExpirationDate);
			this.Boolean_0 = ragfair.FilterRule.SortDirection;
			this.method_4(this.RagfairFilterButton_0);
		}

		// Token: 0x060103F1 RID: 66545 RVA: 0x0061E31C File Offset: 0x0061C51C
		public void method_0(Offer _, bool __)
		{
			bool isOn = true;
			foreach (Offer offer in this.ragFairClass.WeaponBuilds)
			{
				if (offer.CanBeBought && !this.ragFairClass.IsSelected(offer))
				{
					isOn = false;
					break;
				}
			}
			this.bool_1 = true;
			this._checkBox.isOn = isOn;
			this.bool_1 = false;
		}

		// Token: 0x060103F2 RID: 66546 RVA: 0x0061E3A4 File Offset: 0x0061C5A4
		public void method_1(bool isOn)
		{
			if (this.bool_1)
			{
				return;
			}
			foreach (Offer offer in this.ragFairClass.WeaponBuilds)
			{
				if (offer.CanBeBought && this.ragFairClass.IsSelected(offer) != isOn)
				{
					this.ragFairClass.SwitchOfferSelection(offer);
				}
			}
		}

		// Token: 0x060103F3 RID: 66547 RVA: 0x0061E424 File Offset: 0x0061C624
		public void method_2(RagfairFilterButton button, ESortType sortType)
		{
			FiltersPanel.Class3447 @class = new FiltersPanel.Class3447();
			@class.filtersPanel_0 = this;
			@class.button = button;
			@class.sortType = sortType;
			this.list_0.Add(@class.button);
			@class.button.Show(new Action<RagfairFilterButton>(@class.method_0));
			this.UI.AddDisposable<RagfairFilterButton>(@class.button);
		}

		// Token: 0x060103F4 RID: 66548 RVA: 0x0061E488 File Offset: 0x0061C688
		public void method_3(RagfairFilterButton button, ESortType sortType)
		{
			if (this.ragFairClass.GettingOffers)
			{
				return;
			}
			if (this.ragfairFilterButton_0 == button)
			{
				this.Boolean_0 = !this.Boolean_0;
			}
			this.method_4(button);
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.SortType = sortType;
			filterRule.SortDirection = this.Boolean_0;
			filterRule.Page = 0;
			GClass854.LogRagfair(string.Concat(new string[]
			{
				"Sort type: ",
				sortType.ToString(),
				", [",
				this.Boolean_0 ? "Ascending" : "Descending",
				"]"
			}));
			this.ragFairClass.SetFilterRule(filterRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
		}

		// Token: 0x060103F5 RID: 66549 RVA: 0x0061E550 File Offset: 0x0061C750
		public void method_4(RagfairFilterButton currentButton)
		{
			this.ragfairFilterButton_0 = currentButton;
			if (this.Boolean_0)
			{
				currentButton.ApplyDescend();
			}
			else
			{
				currentButton.ApplyAscend();
			}
			currentButton.ShowIcon();
			foreach (RagfairFilterButton ragfairFilterButton in this.list_0)
			{
				if (!(ragfairFilterButton == currentButton))
				{
					ragfairFilterButton.HideIcon();
				}
			}
		}

		// Token: 0x060103F6 RID: 66550 RVA: 0x00228BC0 File Offset: 0x00226DC0
		public void method_5(bool finished)
		{
			if (this.ragfairFilterButton_0 != null)
			{
				this.ragfairFilterButton_0.ShowLoader(finished);
			}
		}

		// Token: 0x060103F7 RID: 66551 RVA: 0x00228BDC File Offset: 0x00226DDC
		public override void Close()
		{
			base.Close();
			this.method_5(true);
		}

		// Token: 0x060103F9 RID: 66553 RVA: 0x00228BFE File Offset: 0x00226DFE
		[CompilerGenerated]
		public void method_6()
		{
			this.ragFairClass.OnGettingOffersProcessing -= this.method_5;
		}

		// Token: 0x060103FA RID: 66554 RVA: 0x00228C17 File Offset: 0x00226E17
		[CompilerGenerated]
		public void method_7()
		{
			this.ragFairClass.OnOfferSelected -= this.method_0;
		}

		// Token: 0x0400C7B3 RID: 51123
		[SerializeField]
		private Toggle _checkBox;

		// Token: 0x0400C7B4 RID: 51124
		[SerializeField]
		private RagfairFilterButton _barterButton;

		// Token: 0x0400C7B5 RID: 51125
		[SerializeField]
		private RagfairFilterButton _ratingButton;

		// Token: 0x0400C7B6 RID: 51126
		[SerializeField]
		private RagfairFilterButton _offerItemButton;

		// Token: 0x0400C7B7 RID: 51127
		[SerializeField]
		private RagfairFilterButton _priceButton;

		// Token: 0x0400C7B8 RID: 51128
		[SerializeField]
		private RagfairFilterButton _expirationButton;

		// Token: 0x0400C7B9 RID: 51129
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400C7BA RID: 51130
		private readonly List<RagfairFilterButton> list_0 = new List<RagfairFilterButton>();

		// Token: 0x0400C7BB RID: 51131
		private RagFairClass ragFairClass;

		// Token: 0x0400C7BC RID: 51132
		private RagfairFilterButton ragfairFilterButton_0;

		// Token: 0x0400C7BD RID: 51133
		private bool bool_1;

		// Token: 0x020037F1 RID: 14321
		[CompilerGenerated]
		public class Class3447
		{
			// Token: 0x06015668 RID: 87656 RVA: 0x00260D73 File Offset: 0x0025EF73
			public void method_0(RagfairFilterButton _)
			{
				this.filtersPanel_0.method_3(this.button, this.sortType);
			}

			// Token: 0x0401223D RID: 74301
			public FiltersPanel filtersPanel_0;

			// Token: 0x0401223E RID: 74302
			public RagfairFilterButton button;

			// Token: 0x0401223F RID: 74303
			public ESortType sortType;
		}
	}
}
