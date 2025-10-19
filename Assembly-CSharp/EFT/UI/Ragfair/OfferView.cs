using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.Chat;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A2 RID: 8354
	public class OfferView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x17002B1D RID: 11037
		// (get) Token: 0x060104AE RID: 66734 RVA: 0x002293FC File Offset: 0x002275FC
		public static Color32 Color32_0
		{
			get
			{
				return new Color32(80, 80, 80, 65);
			}
		}

		// Token: 0x17002B1E RID: 11038
		// (get) Token: 0x060104AF RID: 66735 RVA: 0x0022940B File Offset: 0x0022760B
		public static Color32 Color32_1
		{
			get
			{
				return new Color32(60, 147, 192, 30);
			}
		}

		// Token: 0x17002B1F RID: 11039
		// (get) Token: 0x060104B0 RID: 66736 RVA: 0x00229420 File Offset: 0x00227620
		public static Color32 Color32_2
		{
			get
			{
				return new Color32(11, 106, 130, byte.MaxValue);
			}
		}

		// Token: 0x17002B20 RID: 11040
		// (get) Token: 0x060104B1 RID: 66737 RVA: 0x00229435 File Offset: 0x00227635
		public static Color32 Color32_3
		{
			get
			{
				return new Color32(197, 195, 178, byte.MaxValue);
			}
		}

		// Token: 0x17002B21 RID: 11041
		// (get) Token: 0x060104B2 RID: 66738 RVA: 0x00229450 File Offset: 0x00227650
		public static Color32 Color32_4
		{
			get
			{
				return new Color32(211, 0, 0, 30);
			}
		}

		// Token: 0x17002B22 RID: 11042
		// (get) Token: 0x060104B3 RID: 66739 RVA: 0x00229460 File Offset: 0x00227660
		public static Color32 Color32_5
		{
			get
			{
				return new Color32(byte.MaxValue, 0, 0, 60);
			}
		}

		// Token: 0x17002B23 RID: 11043
		// (get) Token: 0x060104B4 RID: 66740 RVA: 0x00229470 File Offset: 0x00227670
		public static Color32 Color32_6
		{
			get
			{
				return new Color32(189, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x17002B24 RID: 11044
		// (get) Token: 0x060104B5 RID: 66741 RVA: 0x00229483 File Offset: 0x00227683
		public static Color32 Color32_7
		{
			get
			{
				return new Color32(byte.MaxValue, 0, 0, 60);
			}
		}

		// Token: 0x17002B25 RID: 11045
		// (get) Token: 0x060104B6 RID: 66742 RVA: 0x00229493 File Offset: 0x00227693
		public static Color32 Color32_8
		{
			get
			{
				return new Color32(30, 15, 15, 80);
			}
		}

		// Token: 0x17002B26 RID: 11046
		// (get) Token: 0x060104B7 RID: 66743 RVA: 0x002294A2 File Offset: 0x002276A2
		public TimeSpan TimeSpan_0
		{
			get
			{
				return this.Offer_0.EndTime - EFTDateTimeClass.UtcNow;
			}
		}

		// Token: 0x17002B27 RID: 11047
		// (get) Token: 0x060104B8 RID: 66744 RVA: 0x002294B9 File Offset: 0x002276B9
		public TimeSpan TimeSpan_1
		{
			get
			{
				return EFTDateTimeClass.UtcNow - this.Offer_0.StartTime;
			}
		}

		// Token: 0x17002B28 RID: 11048
		// (get) Token: 0x060104B9 RID: 66745 RVA: 0x002294D0 File Offset: 0x002276D0
		public bool Boolean_0
		{
			get
			{
				return this.Offer_0 != null && !this.Offer_0.NotAvailable && this.Offer_0.MemberType == EMemberCategory.Trader;
			}
		}

		// Token: 0x17002B29 RID: 11049
		// (get) Token: 0x060104BA RID: 66746 RVA: 0x002294F7 File Offset: 0x002276F7
		// (set) Token: 0x060104BB RID: 66747 RVA: 0x002294FF File Offset: 0x002276FF
		public Offer Offer_0 { get; set; }

		// Token: 0x17002B2A RID: 11050
		// (get) Token: 0x060104BC RID: 66748 RVA: 0x00229508 File Offset: 0x00227708
		// (set) Token: 0x060104BD RID: 66749 RVA: 0x00229510 File Offset: 0x00227710
		public GClass3945 GClass3945_0 { get; set; }

		// Token: 0x17002B2B RID: 11051
		// (get) Token: 0x060104BE RID: 66750 RVA: 0x00229519 File Offset: 0x00227719
		public bool Boolean_1
		{
			get
			{
				return this.Offer_0.TotalItemCount <= 0;
			}
		}

		// Token: 0x17002B2C RID: 11052
		// (get) Token: 0x060104BF RID: 66751 RVA: 0x0022952C File Offset: 0x0022772C
		public bool Boolean_2
		{
			get
			{
				return this.eviewListType_0 == EViewListType.WeaponBuild;
			}
		}

		// Token: 0x17002B2D RID: 11053
		// (get) Token: 0x060104C0 RID: 66752 RVA: 0x00229537 File Offset: 0x00227737
		public bool Boolean_3
		{
			get
			{
				return this.Offer_0 != null && !this.Offer_0.NotAvailable && this.string_0 == this.Offer_0.User.Id;
			}
		}

		// Token: 0x060104C1 RID: 66753 RVA: 0x00621AD4 File Offset: 0x0061FCD4
		public void Awake()
		{
			this._offerId.gameObject.AddComponent<ClickTrigger>().Init(new Action<PointerEventData>(this.method_15));
			this._merchantInfoView.gameObject.AddComponent<ClickTrigger>().Init(new Action<PointerEventData>(this.method_16));
			this._purchaseButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._removeButton.OnClick.AddListener(new UnityAction(this.method_17));
			this._renewButton.onClick.AddListener(new UnityAction(this.method_19));
		}

		// Token: 0x060104C2 RID: 66754 RVA: 0x00621B78 File Offset: 0x0061FD78
		public void Show(EViewListType viewType, GClass3945 data)
		{
			if (this.Offer_0 == null)
			{
				if (this.Offer_0 != data.Offer)
				{
					this.nullable_0 = null;
					this.GClass3945_0 = data;
					this.Offer_0 = data.Offer;
					this.eviewListType_0 = viewType;
					if (this.Offer_0 == null)
					{
						return;
					}
					if (!this.Offer_0.NotAvailable)
					{
						base.gameObject.name = this.Offer_0.Name.Localized(null);
					}
					this.handbookClass = data.Handbook;
					this.string_0 = data.ProfileId;
					this.traderInfo_0 = data.TraderInfo;
					this.ragFairClass = data.Ragfair;
					this.itemUiContext_0 = data.ItemUiContext;
					this.inventoryController_0 = data.InventoryController;
					this.insuranceCompanyClass = data.InsuranceCompany;
					this.socialNetworkClass = data.SocialNetwork;
					this.int_1 = Singleton<BackendConfigSettingsClass>.Instance.RagFair.delaySinceOfferAdd;
					this.ragFairClass.OnOfferProcessing += this.method_5;
					this.ragFairClass.OnYourOfferSold += this.method_4;
					this.Offer_0.OnSelectToPurchase += this.method_3;
					this.action_0 = data.OnRenew;
					this.action_1 = data.OnPurchase;
					this.action_2 = data.OnExpired;
					this.action_3 = data.OnRemove;
					if (this.Boolean_2)
					{
						this.int_2 = this.ragFairClass.FilterRule.BuildItems[this.Offer_0.Item.TemplateId];
					}
					this.method_0();
					return;
				}
			}
		}

		// Token: 0x060104C3 RID: 66755 RVA: 0x00621D24 File Offset: 0x0061FF24
		public void method_0()
		{
			this.method_5(new string[]
			{
				this.Offer_0.Id
			}, true);
			this.method_7();
			this._checkboxPanel.SetActive(this.Boolean_2);
			this._offerId.text = (this.Offer_0.NotAvailable ? string.Empty : this.Offer_0.IntId.FormatSeparate("\n"));
			if (this.Offer_0.NotAvailable)
			{
				this._exchangeOffer.SetActive(false);
			}
			else
			{
				this._exchangeOffer.SetActive(!this.Offer_0.OnlyMoney);
			}
			this.method_6();
			this.method_8();
			base.ShowGameObject();
			foreach (Image image in this._backgroundImages)
			{
				image.color = this.dictionary_0[image];
			}
			if (this.Boolean_0)
			{
				this._merchantInfoView.Show(this.traderInfo_0);
			}
			else if (!this.Offer_0.NotAvailable)
			{
				this._merchantInfoView.Show(this.ragFairClass, this.Offer_0.User, this.Boolean_3);
			}
			else
			{
				this._merchantInfoView.Show(null);
			}
			this.Offer_0.AvailableTimePassed = this.method_10();
			this._backgroundIdImage.gameObject.SetActive(this.Boolean_3);
			this.method_11(!this.Boolean_1 && this.Offer_0.CanBeBought && this.GClass3945_0.Expanded);
			this._merchantCanvasGroup.alpha = (float)(this.Offer_0.NotAvailable ? 0 : 1);
			this._selectedBackground.gameObject.SetActive(this.Boolean_2 && this.ragFairClass.IsSelected(this.Offer_0));
			this.method_2();
			this.method_3(this.Offer_0, this.ragFairClass.IsSelected(this.Offer_0));
		}

		// Token: 0x060104C4 RID: 66756 RVA: 0x00621F24 File Offset: 0x00620124
		public void method_1()
		{
			int value = 1;
			if (this.Offer_0.SellInOnePiece)
			{
				value = this.Offer_0.Quantity;
			}
			else if (this.Boolean_2)
			{
				value = this.int_2;
			}
			Action<bool, Dictionary<GInterface234, int>> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(true, new Dictionary<GInterface234, int>
			{
				{
					this.Offer_0,
					value
				}
			});
		}

		// Token: 0x060104C5 RID: 66757 RVA: 0x00621F80 File Offset: 0x00620180
		public void method_2()
		{
			this._disabledPanel.gameObject.SetActive(this.Offer_0.NotAvailable || this.Boolean_1);
			this._disabledPanel.color = (this.Offer_0.NotAvailable ? OfferView.Color32_8 : OfferView.Color32_7);
			this._notAvailableButton.SetActive(this.Offer_0.NotAvailable);
			this._outOfStockButton.SetActive(!this.Offer_0.NotAvailable && this.Boolean_1);
		}

		// Token: 0x060104C6 RID: 66758 RVA: 0x00229570 File Offset: 0x00227770
		public void method_3(Offer offer, bool value)
		{
			if (this.Offer_0 != offer)
			{
				return;
			}
			this._selectedMark.SetActive(value);
			this._selectedBackground.gameObject.SetActive(value);
		}

		// Token: 0x060104C7 RID: 66759 RVA: 0x00622014 File Offset: 0x00620214
		public void method_4(Offer offer, int count, string handbookId)
		{
			if (this.Offer_0 == null)
			{
				return;
			}
			if (this.Offer_0.Id != offer.Id)
			{
				return;
			}
			this.method_12();
			this.method_0();
			if (this.Offer_0.CurrentItemCount <= 0 && this.ragFairClass.IsSelected(offer))
			{
				this.ragFairClass.SwitchOfferSelection(offer);
			}
		}

		// Token: 0x060104C8 RID: 66760 RVA: 0x00622078 File Offset: 0x00620278
		public void method_5(IEnumerable<string> offerIds, bool finished)
		{
			if (!this)
			{
				return;
			}
			if (this._loader == null)
			{
				return;
			}
			if (!offerIds.Contains(this.Offer_0.Id))
			{
				return;
			}
			this._loader.gameObject.SetActive(!finished);
			this._buttonsContainer.gameObject.SetActive(finished);
		}

		// Token: 0x060104C9 RID: 66761 RVA: 0x006220D8 File Offset: 0x006202D8
		public void method_6()
		{
			this.color32_0 = (this.Boolean_3 ? OfferView.Color32_1 : OfferView.Color32_0);
			this.color32_1 = new Color32(this.color32_0.r, this.color32_0.g, this.color32_0.b, 85);
			this.dictionary_0.Clear();
			this.dictionary_1.Clear();
			foreach (Image key in this._backgroundImages)
			{
				this.dictionary_0.Add(key, this.color32_0);
				this.dictionary_1.Add(key, this.color32_1);
			}
			Color color = this._borderImage.color;
			this._borderImage.color = new Color(color.r, color.g, color.b, 85f);
			this._borderImage.gameObject.SetActive(this.Boolean_3);
			this._backgroundIdImage.sprite = (this.Boolean_0 ? this._traderIdSprite : (this.Boolean_3 ? this._myIdSprite : null));
			this._borderImage.color = (this.Boolean_3 ? OfferView.Color32_2 : OfferView.Color32_0);
		}

		// Token: 0x060104CA RID: 66762 RVA: 0x0062221C File Offset: 0x0062041C
		public void method_7()
		{
			if (this.Offer_0.NotAvailable)
			{
				return;
			}
			if (!this.Boolean_0 && this.TimeSpan_1.TotalSeconds < (double)this.int_1)
			{
				this.double_0 = 1.0;
				return;
			}
			TimeSpan timeSpan_ = this.TimeSpan_0;
			int num = (int)timeSpan_.TotalHours;
			int num2 = (int)timeSpan_.TotalMinutes;
			int num3 = (int)timeSpan_.TotalSeconds;
			if (num >= 5)
			{
				this.double_0 = (double)Mathf.Max(num3 - num * 3600, 1);
				return;
			}
			if (num >= 1)
			{
				this.double_0 = (double)Mathf.Max(num3 - num2 * 60, 1);
				return;
			}
			this.double_0 = 1.0;
		}

		// Token: 0x060104CB RID: 66763 RVA: 0x006222CC File Offset: 0x006204CC
		public void Update()
		{
			if ((EFTDateTimeClass.UtcNow - this.dateTime_0).TotalSeconds < this.double_0)
			{
				return;
			}
			this.dateTime_0 = EFTDateTimeClass.UtcNow;
			if (this.Offer_0 != null && !this.Offer_0.NotAvailable)
			{
				this.method_7();
				this.method_8();
				return;
			}
		}

		// Token: 0x060104CC RID: 66764 RVA: 0x00622328 File Offset: 0x00620528
		public void method_8()
		{
			if (this.Offer_0.NotAvailable)
			{
				return;
			}
			if (this.Boolean_0 || !this.Offer_0.Expired)
			{
				TimeSpan timeSpan_ = this.TimeSpan_0;
				double totalHours = timeSpan_.TotalHours;
				this.bool_0 = (totalHours < 10.0);
				this.Offer_0.AvailableTimePassed = this.method_10();
				this._expirationLabel.SetMonospaceText("\u00a0" + timeSpan_.RagfairDateFormatShort() + "\u00a0", true);
				this._expirationLabel.color = (this.bool_0 ? OfferView.Color32_6 : OfferView.Color32_3);
				this._createdTimeLabel.text = this.TimeSpan_1.TimePassedFormat();
				bool flag = totalHours >= (double)RagFairClass.Settings.offerDurationTimeInHourAfterRemove;
				this._removeButton.gameObject.SetActive(this.Boolean_3 && flag);
				this.method_9();
				this.dictionary_0[this._timeLeftImage] = (this.bool_0 ? OfferView.Color32_4 : this.color32_0);
				this.dictionary_1[this._timeLeftImage] = (this.bool_0 ? OfferView.Color32_5 : this.color32_1);
				this.method_14(this._timeLeftImage, this.bool_1);
				return;
			}
			Action<Offer> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(this.Offer_0);
		}

		// Token: 0x060104CD RID: 66765 RVA: 0x0062248C File Offset: 0x0062068C
		public void method_9()
		{
			TimeSpan value = RagFairClass.Settings.DefaultDuration.MultiplyByPercent(this.Offer_0.RenewPercent);
			int num = (this.Offer_0.EndTime - EFTDateTimeClass.UtcNow).Add(TimeSpan.FromHours(1.0)).CompareTo(value);
			this._renewButton.gameObject.SetActive(this.Boolean_3 && this.bool_0 && num <= 0);
		}

		// Token: 0x060104CE RID: 66766 RVA: 0x00622514 File Offset: 0x00620714
		public bool method_10()
		{
			if (this.Offer_0 == null)
			{
				return false;
			}
			bool flag = !this.Offer_0.NotAvailable;
			bool flag2 = !this.Offer_0.Expired;
			if (!flag)
			{
				flag2 = true;
				this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, "ragfair/no_matching_offers_found", false);
			}
			else if (this.Boolean_0)
			{
				if (this.traderInfo_0 != null)
				{
					if (this.Offer_0.LimitsReached)
					{
						flag = false;
						this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, "ragfair/You've bought personal limit of this item, wait for restock", false);
					}
					else if (!this.traderInfo_0.Available)
					{
						flag = false;
						this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, this.traderInfo_0.Disabled ? "TraderError/TraderDisabled" : "ragfair/Trader will be unlocked with the quest completion", false);
					}
					else if (!(flag = (this.traderInfo_0.LoyaltyLevel >= this.Offer_0.LoyaltyLevel)))
					{
						this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, string.Format("ragfair/This item will be available at {0} loyalty level. (Yours is {1})".Localized(null), this.Offer_0.LoyaltyLevel, this.traderInfo_0.LoyaltyLevel), true);
					}
				}
				else
				{
					flag = false;
					this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, "Trader is null: " + this.Offer_0.User.Id, false);
				}
			}
			else
			{
				flag2 = (this.TimeSpan_1.TotalSeconds >= (double)this.int_1);
				this._availableTimeLabel.text = (this.Offer_0.StartTime.AddSeconds((double)this.int_1) - EFTDateTimeClass.UtcNow).RagfairDateFormatLong();
			}
			if (this.Offer_0.Locked)
			{
				flag = false;
				this._hoverTooltipArea.Init(this.itemUiContext_0.Tooltip, "ragfair/This item will be available with the quest completion", false);
			}
			this._hoverTooltipArea.enabled = !flag;
			this._hoverTooltipArea.CanvasGroup.blocksRaycasts = !flag;
			this._availableTimePanel.SetActive(!flag2 && !this.Boolean_0);
			this._expirationTimePanel.SetActive(flag2);
			this._canvasGroup.SetUnlockStatus(flag && flag2, true);
			this._lockedButton.SetActive(!this.Offer_0.NotAvailable && !this.Boolean_3 && (!flag || !flag2));
			this._purchaseButton.gameObject.SetActive(flag && flag2 && !this.Boolean_3 && !this.Boolean_1);
			if (!flag2 && this.Boolean_2 && this.ragFairClass.IsSelected(this.Offer_0))
			{
				this.ragFairClass.SwitchOfferSelection(this.Offer_0);
			}
			return flag2;
		}

		// Token: 0x060104CF RID: 66767 RVA: 0x006227F8 File Offset: 0x006209F8
		public void method_11(bool expanded)
		{
			bool? flag = this.nullable_0;
			if (flag.GetValueOrDefault() == expanded & flag != null)
			{
				return;
			}
			this.GClass3945_0.Expanded = expanded;
			this.nullable_0 = new bool?(expanded);
			this._minimizeButton.sprite = (expanded ? this._expandedSprite : this._minimizedSprite);
			this._createdTimeLabel.gameObject.SetActive(expanded);
			OfferItemDescription offerItemDescription = expanded ? this._descriptionExpanded : this._descriptionShrunk;
			OfferItemPrice offerItemPrice = expanded ? this._priceExpanded : this._priceShrunk;
			OfferItemDescription offerItemDescription2 = expanded ? this._descriptionShrunk : this._descriptionExpanded;
			UIElement uielement = expanded ? this._priceShrunk : this._priceExpanded;
			offerItemDescription2.Close();
			uielement.Close();
			if (this.Offer_0.NotAvailable || this.Boolean_1)
			{
				this._availableTimePanel.SetActive(false);
				this._expirationTimePanel.SetActive(false);
				this._purchaseButton.gameObject.SetActive(false);
			}
			if (!this.Offer_0.NotAvailable)
			{
				offerItemPrice.Show(this.Offer_0, this.itemUiContext_0.ItemTooltip, this.inventoryController_0, this.itemUiContext_0, this.insuranceCompanyClass, expanded);
			}
			else
			{
				offerItemPrice.Close();
			}
			offerItemDescription.Show(this.handbookClass, this.Offer_0, expanded, this.inventoryController_0, this.itemUiContext_0, this.insuranceCompanyClass);
			this._merchantInfoView.SetExpandedStatus(expanded);
		}

		// Token: 0x060104D0 RID: 66768 RVA: 0x00229599 File Offset: 0x00227799
		public void method_12()
		{
			if (this._descriptionExpanded.gameObject.activeSelf)
			{
				this._descriptionExpanded.UpdateItemStackCountLabel();
				return;
			}
			if (this._descriptionShrunk.gameObject.activeSelf)
			{
				this._descriptionShrunk.UpdateItemStackCountLabel();
			}
		}

		// Token: 0x060104D1 RID: 66769 RVA: 0x002295D6 File Offset: 0x002277D6
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.Offer_0 != null && !this.Offer_0.NotAvailable && !this.Boolean_1)
			{
				this.method_13(true, true);
				return;
			}
		}

		// Token: 0x060104D2 RID: 66770 RVA: 0x002295FE File Offset: 0x002277FE
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.Offer_0 == null)
			{
				return;
			}
			this.method_13(false, this.Boolean_3);
		}

		// Token: 0x060104D3 RID: 66771 RVA: 0x00622968 File Offset: 0x00620B68
		public void method_13(bool hovered, bool bordered)
		{
			this.bool_1 = hovered;
			this._borderImage.gameObject.SetActive(bordered);
			foreach (Image image in this._backgroundImages)
			{
				this.method_14(image, hovered);
			}
		}

		// Token: 0x060104D4 RID: 66772 RVA: 0x006229B0 File Offset: 0x00620BB0
		public void method_14(Image image, bool hovered)
		{
			if (!this.dictionary_1.ContainsKey(image))
			{
				return;
			}
			if (!this.dictionary_0.ContainsKey(image))
			{
				return;
			}
			image.color = (hovered ? this.dictionary_1[image] : this.dictionary_0[image]);
		}

		// Token: 0x060104D5 RID: 66773 RVA: 0x00622A04 File Offset: 0x00620C04
		public void OnPointerClick([CanBeNull] PointerEventData eventData)
		{
			if (this.Offer_0.CanBeBought && !this.Boolean_1)
			{
				if (this.Boolean_2)
				{
					this.ragFairClass.SwitchOfferSelection(this.Offer_0);
				}
				else if (!this.Offer_0.Expired)
				{
					this.method_11(!this.GClass3945_0.Expanded);
				}
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
				return;
			}
		}

		// Token: 0x060104D6 RID: 66774 RVA: 0x00622A70 File Offset: 0x00620C70
		public override void Close()
		{
			this.nullable_0 = null;
			this.method_13(false, false);
			if (this.ragFairClass != null)
			{
				this.ragFairClass.OnOfferProcessing -= this.method_5;
				this.ragFairClass.OnYourOfferSold -= this.method_4;
			}
			if (this.Offer_0 != null)
			{
				this.Offer_0.OnSelectToPurchase -= this.method_3;
				this.Offer_0 = null;
			}
			this._descriptionShrunk.Close();
			this._descriptionExpanded.Close();
			this._priceShrunk.Close();
			this._priceExpanded.Close();
			this._merchantInfoView.Close();
			base.Close();
		}

		// Token: 0x060104D8 RID: 66776 RVA: 0x00622B2C File Offset: 0x00620D2C
		[CompilerGenerated]
		public void method_15(PointerEventData eventData)
		{
			RagFairClass ragfair = this.Boolean_3 ? null : this.ragFairClass;
			GClass3787 contextInteractions = new GClass3787(new Action(OfferView.Class3459.class3459_0.method_0), this.Offer_0, ragfair, null);
			this.itemUiContext_0.ContextMenu.Show<GClass3787.EOfferIdContextInteraction>(eventData.position, contextInteractions, null, null);
		}

		// Token: 0x060104D9 RID: 66777 RVA: 0x00622B94 File Offset: 0x00620D94
		[CompilerGenerated]
		public void method_16(PointerEventData eventData)
		{
			if (!this.Boolean_0 && !this.Offer_0.NotAvailable && !this.Boolean_1)
			{
				UpdatableChatMember updatableChatMember = UpdatableChatMember.FindOrCreate(this.Offer_0.User.Id, new Func<string, UpdatableChatMember>(OfferView.Class3459.class3459_0.method_1));
				updatableChatMember.UpdateFromMerchant(this.Offer_0.User);
				GClass1070 invitationByProfile = this.socialNetworkClass.GetInvitationByProfile(updatableChatMember);
				GClass3785 contextInteractions = new GClass3785(this.socialNetworkClass, null, updatableChatMember, invitationByProfile);
				this.itemUiContext_0.ContextMenu.Show<EFriendInteractionButton>(eventData.position, contextInteractions, null, null);
				return;
			}
			this.OnPointerClick(null);
		}

		// Token: 0x060104DA RID: 66778 RVA: 0x00229643 File Offset: 0x00227843
		[CompilerGenerated]
		public void method_17()
		{
			Action<Offer, Action> action = this.action_3;
			if (action == null)
			{
				return;
			}
			action(this.Offer_0, new Action(this.method_18));
		}

		// Token: 0x060104DB RID: 66779 RVA: 0x00229667 File Offset: 0x00227867
		[CompilerGenerated]
		public void method_18()
		{
			this.method_7();
			this.method_8();
		}

		// Token: 0x060104DC RID: 66780 RVA: 0x00229675 File Offset: 0x00227875
		[CompilerGenerated]
		public void method_19()
		{
			Action<Offer, Action> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.Offer_0, new Action(this.method_20));
		}

		// Token: 0x060104DD RID: 66781 RVA: 0x00229699 File Offset: 0x00227899
		[CompilerGenerated]
		public void method_20()
		{
			this.method_7();
			this.method_8();
		}

		// Token: 0x0400C881 RID: 51329
		private const int int_0 = 85;

		// Token: 0x0400C882 RID: 51330
		[SerializeField]
		private GameObject _checkboxPanel;

		// Token: 0x0400C883 RID: 51331
		[SerializeField]
		private GameObject _selectedMark;

		// Token: 0x0400C884 RID: 51332
		[SerializeField]
		private Image _minimizeButton;

		// Token: 0x0400C885 RID: 51333
		[SerializeField]
		private Sprite _minimizedSprite;

		// Token: 0x0400C886 RID: 51334
		[SerializeField]
		private Sprite _expandedSprite;

		// Token: 0x0400C887 RID: 51335
		[SerializeField]
		private GameObject _buttonsContainer;

		// Token: 0x0400C888 RID: 51336
		[SerializeField]
		private DefaultUIButton _purchaseButton;

		// Token: 0x0400C889 RID: 51337
		[SerializeField]
		private DefaultUIButton _removeButton;

		// Token: 0x0400C88A RID: 51338
		[SerializeField]
		private TextMeshProUGUI _offerId;

		// Token: 0x0400C88B RID: 51339
		[SerializeField]
		private GameObject _exchangeOffer;

		// Token: 0x0400C88C RID: 51340
		[SerializeField]
		private MerchantInfoView _merchantInfoView;

		// Token: 0x0400C88D RID: 51341
		[SerializeField]
		private CanvasGroup _merchantCanvasGroup;

		// Token: 0x0400C88E RID: 51342
		[SerializeField]
		private OfferItemDescription _descriptionShrunk;

		// Token: 0x0400C88F RID: 51343
		[SerializeField]
		private OfferItemDescription _descriptionExpanded;

		// Token: 0x0400C890 RID: 51344
		[SerializeField]
		private OfferItemPrice _priceShrunk;

		// Token: 0x0400C891 RID: 51345
		[SerializeField]
		private OfferItemPrice _priceExpanded;

		// Token: 0x0400C892 RID: 51346
		[SerializeField]
		private GameObject _lockedButton;

		// Token: 0x0400C893 RID: 51347
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C894 RID: 51348
		[SerializeField]
		private HoverTooltipAreaClick _hoverTooltipArea;

		// Token: 0x0400C895 RID: 51349
		[SerializeField]
		private Button _renewButton;

		// Token: 0x0400C896 RID: 51350
		[SerializeField]
		private Image _disabledPanel;

		// Token: 0x0400C897 RID: 51351
		[SerializeField]
		private Image _selectedBackground;

		// Token: 0x0400C898 RID: 51352
		[SerializeField]
		private GameObject _notAvailableButton;

		// Token: 0x0400C899 RID: 51353
		[SerializeField]
		private GameObject _outOfStockButton;

		// Token: 0x0400C89A RID: 51354
		[SerializeField]
		private GameObject _expirationTimePanel;

		// Token: 0x0400C89B RID: 51355
		[SerializeField]
		private TextMeshProUGUI _expirationLabel;

		// Token: 0x0400C89C RID: 51356
		[SerializeField]
		private TextMeshProUGUI _createdTimeLabel;

		// Token: 0x0400C89D RID: 51357
		[SerializeField]
		private GameObject _availableTimePanel;

		// Token: 0x0400C89E RID: 51358
		[SerializeField]
		private TextMeshProUGUI _availableTimeLabel;

		// Token: 0x0400C89F RID: 51359
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C8A0 RID: 51360
		[SerializeField]
		private Image[] _backgroundImages;

		// Token: 0x0400C8A1 RID: 51361
		[SerializeField]
		private Image _timeLeftImage;

		// Token: 0x0400C8A2 RID: 51362
		[SerializeField]
		private Image _borderImage;

		// Token: 0x0400C8A3 RID: 51363
		[SerializeField]
		private Image _backgroundIdImage;

		// Token: 0x0400C8A4 RID: 51364
		[SerializeField]
		private Sprite _myIdSprite;

		// Token: 0x0400C8A5 RID: 51365
		[SerializeField]
		private Sprite _traderIdSprite;

		// Token: 0x0400C8A6 RID: 51366
		private readonly Dictionary<Image, Color32> dictionary_0 = new Dictionary<Image, Color32>();

		// Token: 0x0400C8A7 RID: 51367
		private readonly Dictionary<Image, Color32> dictionary_1 = new Dictionary<Image, Color32>();

		// Token: 0x0400C8A8 RID: 51368
		private int int_1;

		// Token: 0x0400C8A9 RID: 51369
		private EViewListType eviewListType_0;

		// Token: 0x0400C8AA RID: 51370
		private HandbookClass handbookClass;

		// Token: 0x0400C8AB RID: 51371
		private string string_0;

		// Token: 0x0400C8AC RID: 51372
		private Profile.TraderInfo traderInfo_0;

		// Token: 0x0400C8AD RID: 51373
		private RagFairClass ragFairClass;

		// Token: 0x0400C8AE RID: 51374
		private InventoryController inventoryController_0;

		// Token: 0x0400C8AF RID: 51375
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C8B0 RID: 51376
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C8B1 RID: 51377
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C8B2 RID: 51378
		private Action<Offer, Action> action_0;

		// Token: 0x0400C8B3 RID: 51379
		private Action<bool, Dictionary<GInterface234, int>> action_1;

		// Token: 0x0400C8B4 RID: 51380
		private Action<Offer> action_2;

		// Token: 0x0400C8B5 RID: 51381
		private Action<Offer, Action> action_3;

		// Token: 0x0400C8B6 RID: 51382
		private Color32 color32_0;

		// Token: 0x0400C8B7 RID: 51383
		private Color32 color32_1;

		// Token: 0x0400C8B8 RID: 51384
		private DateTime dateTime_0;

		// Token: 0x0400C8B9 RID: 51385
		private double double_0 = 1.0;

		// Token: 0x0400C8BA RID: 51386
		private bool bool_0;

		// Token: 0x0400C8BB RID: 51387
		private bool bool_1;

		// Token: 0x0400C8BC RID: 51388
		private bool? nullable_0;

		// Token: 0x0400C8BD RID: 51389
		private int int_2;

		// Token: 0x0400C8BE RID: 51390
		[CompilerGenerated]
		private Offer offer_0;

		// Token: 0x0400C8BF RID: 51391
		[CompilerGenerated]
		private GClass3945 gclass3945_0;

		// Token: 0x02003800 RID: 14336
		[CompilerGenerated]
		[Serializable]
		public class Class3459
		{
			// Token: 0x06015692 RID: 87698 RVA: 0x00260F52 File Offset: 0x0025F152
			public void method_0()
			{
			}

			// Token: 0x06015693 RID: 87699 RVA: 0x00260F54 File Offset: 0x0025F154
			public UpdatableChatMember method_1(string id)
			{
				return new UpdatableChatMember(id);
			}

			// Token: 0x04012272 RID: 74354
			public static readonly OfferView.Class3459 class3459_0 = new OfferView.Class3459();

			// Token: 0x04012273 RID: 74355
			public static Action action_0;

			// Token: 0x04012274 RID: 74356
			public static Func<string, UpdatableChatMember> func_0;
		}
	}
}
