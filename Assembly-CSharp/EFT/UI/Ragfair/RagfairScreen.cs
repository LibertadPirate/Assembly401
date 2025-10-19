using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A9 RID: 8361
	public class RagfairScreen : UIScreen
	{
		// Token: 0x17002B31 RID: 11057
		// (get) Token: 0x0601050E RID: 66830 RVA: 0x002298FF File Offset: 0x00227AFF
		public bool Boolean_0
		{
			get
			{
				return this.ragFairClass.CancellableFilters.IsActive(EFilterType.BuildItems);
			}
		}

		// Token: 0x0601050F RID: 66831 RVA: 0x00623F5C File Offset: 0x0062215C
		public void Awake()
		{
			this.offerViewList_0 = UnityEngine.Object.Instantiate<OfferViewList>(this._offersListTemplate, this._offersListContainer);
			this.offerViewList_1 = UnityEngine.Object.Instantiate<OfferViewList>(this._offersListTemplate, this._offersListContainer);
			this.offerViewList_2 = UnityEngine.Object.Instantiate<OfferViewList>(this._offersListTemplate, this._offersListContainer);
			this._allOffersToggle.SpawnedObject.OnMouseDown += this.method_28;
			this._wishListToggle.SpawnedObject.OnMouseDown += this.method_28;
			this._myOffersToggle.SpawnedObject.OnMouseDown += this.method_28;
			this._addOfferButton.OnClick.AddListener(new UnityAction(this.method_26));
			this._filterButton.onClick.AddListener(new UnityAction(this.method_27));
		}

		// Token: 0x06010510 RID: 66832 RVA: 0x0062403C File Offset: 0x0062223C
		public void Start()
		{
			this._allOffersToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_29));
			this._wishListToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_30));
			this._myOffersToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_31));
		}

		// Token: 0x06010511 RID: 66833 RVA: 0x006240AC File Offset: 0x006222AC
		public void Show(Profile profile, InventoryController inventoryController, CompoundItem[] lootItems, IHealthController healthController, ISession session, GClass3943 search)
		{
			RagfairScreen.Class3464 @class = new RagfairScreen.Class3464();
			@class.session = session;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.handoverExchangeableItemsWindow_0 = this.itemUiContext_0.HandoverItemsWindow;
			this.gclass937_0 = new GClass937(inventoryController, @class.session.Traders);
			this.profile_0 = profile;
			this.inventoryController_0 = inventoryController;
			this.dictionary_0 = profile.TradersInfo;
			this.insuranceCompanyClass = @class.session.InsuranceCompany;
			this.socialNetworkClass = @class.session.SocialNetwork;
			this.ragFairClass = @class.session.RagFair;
			this.handbookClass = Singleton<HandbookClass>.Instance;
			this.ShowGameObject(false);
			this.method_7(this._allOffersToggle);
			this.itemUiContext_0.Configure(inventoryController, profile, @class.session, this.insuranceCompanyClass, null, healthController, new CompoundItem[]
			{
				inventoryController.Inventory.Stash
			}, EItemUiContextType.RagfairScreen, ECursorResult.ShowCursor, null, null, null);
			@class.captchaHandler = this.itemUiContext_0.ShowCaptchaHandler();
			@class.captchaHandler.Activate();
			this.UI.AddDisposable(new Action(@class.method_0));
			this.method_15();
			this.ragFairClass.UpdateWishlist();
			GClass2067 wishlistManager = profile.WishlistManager;
			wishlistManager.OnAddInWishlist += this.method_3;
			wishlistManager.OnRemoveFromWishlist += this.method_4;
			this.ragFairClass.OnMoneySpend += this.method_15;
			this.ragFairClass.OnRatingUpdated += this.method_16;
			this.ragFairClass.CancellableFilters.ItemAdded += this.method_24;
			this.ragFairClass.CancellableFilters.ItemRemoved += this.method_25;
			this.ragFairClass.OnFindById += this.method_11;
			this.ragFairClass.OnFilterRuleChanged += this.method_23;
			this.UI.AddDisposable(this.ragFairClass.OnFilteredOffersCountChanged.Subscribe(new Action<EViewListType>(this.method_14)));
			this.UI.AddDisposable(this.ragFairClass.OnStatusChanged.Subscribe(new Action<RagFairClass.ERagFairStatus>(this.method_10)));
			DateTime dateTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(RagFairClass.Settings.RagfairTurnOnTimestamp);
			this.bool_2 = (dateTime > EFTDateTimeClass.UtcNow);
			if (this.bool_2)
			{
				this._addOfferButton.SetDisabledTooltip(RagFairClass.GetAddOffersTempDisabledText(), false);
				this.method_2(dateTime).HandleExceptions();
			}
			this.method_9(this.ragFairClass.Status);
			this.method_16(this.ragFairClass.MyRating, this.ragFairClass.IsRatingGrowing);
			this.gclass3943_0 = search;
			if (this.gclass3943_0 != null)
			{
				this.ragFairClass.SetSearch(this.gclass3943_0, true);
			}
			GClass3943 gclass = this.gclass3943_0;
			if (gclass == null || gclass.Type > EFilterType.OfferId)
			{
				if (search != null && search.Type == EFilterType.BuildItems)
				{
					this.method_12(this.offerViewList_0, this.ragFairClass.WeaponBuildsFiltered, EViewListType.WeaponBuild, null);
					return;
				}
				this.method_12(this.offerViewList_0, this.ragFairClass.Offers, EViewListType.AllOffers, null);
			}
		}

		// Token: 0x06010512 RID: 66834 RVA: 0x006243E8 File Offset: 0x006225E8
		public Task method_2(DateTime availableTime)
		{
			RagfairScreen.Struct1246 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ragfairScreen_0 = this;
			@struct.availableTime = availableTime;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RagfairScreen.Struct1246>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010513 RID: 66835 RVA: 0x00229912 File Offset: 0x00227B12
		public void method_3(MongoID templateId, EWishlistGroup groupType)
		{
			this.ragFairClass.AddToWishList(templateId);
		}

		// Token: 0x06010514 RID: 66836 RVA: 0x00229925 File Offset: 0x00227B25
		public void method_4(MongoID templateId, EWishlistGroup groupType)
		{
			this.ragFairClass.RemoveFromWishList(templateId);
		}

		// Token: 0x06010515 RID: 66837 RVA: 0x00624434 File Offset: 0x00622634
		public Task method_5()
		{
			RagfairScreen.Struct1244 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ragfairScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RagfairScreen.Struct1244>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010516 RID: 66838 RVA: 0x00624478 File Offset: 0x00622678
		public void method_6()
		{
			bool flag = this.int_0 > this.ragFairClass.MyOffersCount;
			bool flag2 = this.gclass3834_0 != null && !this.gclass3834_0.WindowResult.IsCompleted;
			this._addOfferButton.Interactable = (this.bool_1 && flag && !flag2 && !this.bool_2);
		}

		// Token: 0x06010517 RID: 66839 RVA: 0x006244DC File Offset: 0x006226DC
		public void method_7(UIAnimatedToggleSpawner toggle)
		{
			this._allOffersToggle.ToggleSilently(toggle == this._allOffersToggle);
			this._wishListToggle.ToggleSilently(toggle == this._wishListToggle);
			this._myOffersToggle.ToggleSilently(toggle == this._myOffersToggle);
		}

		// Token: 0x06010518 RID: 66840 RVA: 0x00624530 File Offset: 0x00622730
		public void method_8()
		{
			EViewListType type = this.bool_0 ? EViewListType.WeaponBuild : EViewListType.AllOffers;
			this.method_12(this.offerViewList_0, this.ragFairClass.Offers, type, null);
		}

		// Token: 0x06010519 RID: 66841 RVA: 0x0062456C File Offset: 0x0062276C
		public void method_9(RagFairClass.ERagFairStatus status)
		{
			this.bool_1 = (status == RagFairClass.ERagFairStatus.Available);
			GClass3834 gclass = this.gclass3834_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			if (this._filterWindow != null && this._filterWindow.gameObject.activeSelf)
			{
				this._filterWindow.Close();
			}
			this._offerButtonLockIcon.SetActive(!this.bool_1);
			if (!this.bool_1)
			{
				this._addOfferButton.SetDisabledTooltip(new Func<string>(this.ragFairClass.GetFormattedStatusDescription));
				this._myOffersToggle.SpawnableToggle.SetDisabledTooltip(new Func<string>(this.ragFairClass.GetFormattedStatusDescription));
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.OfferOwnerType, false);
			}
			if (this.bool_2)
			{
				this._addOfferButton.SetDisabledTooltip(RagFairClass.GetAddOffersTempDisabledText(), false);
			}
			this.method_6();
			this._myOffersToggle.SpawnableToggle.Interactable = this.bool_1;
			this._myOffersCount.SetActive(this.bool_1);
		}

		// Token: 0x0601051A RID: 66842 RVA: 0x00624674 File Offset: 0x00622874
		public void method_10(RagFairClass.ERagFairStatus status)
		{
			this.method_9(status);
			this.ragFairClass.ClearCachedInfo();
			if (this.offerViewList_3 == this.offerViewList_2)
			{
				this.method_8();
			}
			else
			{
				this.offerViewList_3.UpdateOffersForced();
			}
			this.method_14(EViewListType.MyOffers);
		}

		// Token: 0x0601051B RID: 66843 RVA: 0x006246C0 File Offset: 0x006228C0
		public void method_11(Offer offer, object id, bool reset)
		{
			if (offer == null && reset)
			{
				return;
			}
			this.method_12(this.offerViewList_0, this.ragFairClass.Offers, EViewListType.AllOffers, null);
			this.method_7(this._allOffersToggle);
		}

		// Token: 0x0601051C RID: 66844 RVA: 0x00624704 File Offset: 0x00622904
		public void method_12(OfferViewList tabToOpen, GClass1632 offers, EViewListType type, FilterRule? newRule = null)
		{
			this.bool_0 = (type == EViewListType.WeaponBuild || (this.bool_0 && type > EViewListType.AllOffers));
			if (tabToOpen == this.offerViewList_3)
			{
				return;
			}
			this._filterButton.interactable = (type != EViewListType.MyOffers);
			if (type == EViewListType.MyOffers)
			{
				this.ragFairClass.UpdateMyOffersProfileIcon();
			}
			if (this.offerViewList_3 != null)
			{
				this.offerViewList_3.Close();
			}
			if (type != EViewListType.AllOffers)
			{
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.OfferId, false);
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.FilterSearch, false);
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.LinkedSearch, false);
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.NeededSearch, false);
				this.ragFairClass.CancellableFilters.RemoveFilter(EFilterType.BuildItems, false);
			}
			if (newRule == null)
			{
				this.ragFairClass.ApplyRule(type);
			}
			else
			{
				this.ragFairClass.AddSearchesInRule(newRule.Value, false);
			}
			this.offerViewList_3 = tabToOpen;
			this.offerViewList_3.Show(type, this.handbookClass, this.profile_0.Id, offers, this.dictionary_0, this.itemUiContext_0, this.ragFairClass, this.inventoryController_0, this.insuranceCompanyClass, this.socialNetworkClass, new Action<Offer, Action>(this.method_17), new Action<bool, Dictionary<GInterface234, int>>(this.method_18), new Action<Offer, Action>(this.method_21), new Action<Offer>(this.method_22), new Action<string>(this.method_13), this.gclass3943_0);
			if (this._filterWindow.gameObject.activeSelf)
			{
				this._filterWindow.Close();
			}
		}

		// Token: 0x0601051D RID: 66845 RVA: 0x00229938 File Offset: 0x00227B38
		public void method_13(string id)
		{
			this.ragFairClass.ApplyRule(EViewListType.AllOffers);
			this.ragFairClass.SetSearch(new GClass3943(EFilterType.OfferId, id, true), false);
		}

		// Token: 0x0601051E RID: 66846 RVA: 0x006248A8 File Offset: 0x00622AA8
		public void method_14(EViewListType type)
		{
			if (type != EViewListType.MyOffers)
			{
				return;
			}
			this.int_0 = this.ragFairClass.GetMaxOffersCount(this.ragFairClass.MyRating);
			this._myOffersCurrentCount.text = this.ragFairClass.MyOffersCount.ToString();
			this._myOffersMaxCount.text = this.int_0.ToString();
			if (!this.ragFairClass.Available)
			{
				return;
			}
			if (this.int_0 <= this.ragFairClass.MyOffersCount)
			{
				this._addOfferButton.SetDisabledTooltip("ragfair/Reached maximum amount of offers", false);
			}
			this.method_6();
		}

		// Token: 0x0601051F RID: 66847 RVA: 0x0022995A File Offset: 0x00227B5A
		public void method_15()
		{
			this._moneyCountPanel.Show(this.profile_0.Inventory.Stash.Grid.Items);
		}

		// Token: 0x06010520 RID: 66848 RVA: 0x00624944 File Offset: 0x00622B44
		public void method_16(float rating, bool isRatingGrowing)
		{
			this._myRagfairRating.text = rating.ToString("F2");
			this._myRagfairRating.color = ((rating < 0f) ? Color.red : Color.white);
			this._positiveReputation.SetActive(isRatingGrowing);
			this._negativeReputation.SetActive(!isRatingGrowing);
			this.method_14(EViewListType.MyOffers);
		}

		// Token: 0x06010521 RID: 66849 RVA: 0x006249AC File Offset: 0x00622BAC
		public void method_17(Offer offer, Action callback)
		{
			RagfairScreen.Class3465 @class = new RagfairScreen.Class3465();
			@class.ragfairScreen_0 = this;
			@class.offer = offer;
			@class.callback = callback;
			this._renewOfferWindow.Show(this.inventoryController_0, this.ragFairClass, @class.offer, @class.offer.EndTime - EFTDateTimeClass.UtcNow, new Action(@class.method_0));
		}

		// Token: 0x06010522 RID: 66850 RVA: 0x00624A14 File Offset: 0x00622C14
		public void method_18(bool displayInputField, Dictionary<GInterface234, int> offers)
		{
			if (offers.All(new Func<KeyValuePair<GInterface234, int>, bool>(RagfairScreen.Class3463.class3463_0.method_0)))
			{
				this.gclass3829_0 = this._handoverMoneyWindow.Show(this.profile_0.Inventory, displayInputField, offers, new Action<CustomizationClass>(this.method_32), true, this.gclass937_0);
				return;
			}
			this.gclass3829_0 = this.handoverExchangeableItemsWindow_0.Show(EExchangeableWindowType.Ragfair, offers, displayInputField, this.profile_0, this.inventoryController_0, new Action<CustomizationClass>(this.method_32), true, null);
		}

		// Token: 0x06010523 RID: 66851 RVA: 0x00624AA8 File Offset: 0x00622CA8
		public Task method_19(CustomizationClass newPurchases)
		{
			RagfairScreen.Struct1245 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ragfairScreen_0 = this;
			@struct.newPurchases = newPurchases;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RagfairScreen.Struct1245>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010524 RID: 66852 RVA: 0x00624AF4 File Offset: 0x00622CF4
		public void method_20(CustomizationClass newPurchases)
		{
			if (newPurchases.Count >= 1)
			{
				EWishlistGroup? wishlistGroup = null;
				if (GClass2067.IsNotificationsEnableInMenu())
				{
					foreach (GClass2362 gclass in newPurchases)
					{
						Item item = gclass.Exchangeable.Item;
						EWishlistGroup value;
						if (this.profile_0.WishlistManager.IsInWishlist(item.TemplateId, true, out value) && this.inventoryController_0.Examined(item))
						{
							wishlistGroup = new EWishlistGroup?(value);
						}
					}
				}
				NotificationManagerClass.DisplayNotification(new GClass2534(newPurchases, wishlistGroup));
			}
			foreach (GClass2362 gclass2 in newPurchases)
			{
				GInterface234 exchangeable = gclass2.Exchangeable;
				int count = gclass2.Count;
				string id = this.ragFairClass.Offers.Nodes[exchangeable.Item.TemplateId].Data.Id;
				int num = exchangeable.CurrentItemCount - count;
				exchangeable.BuyRestrictionCurrent += count;
				Offer offer = exchangeable as Offer;
				if (offer != null)
				{
					offer.Quantity -= count;
				}
				if (num <= 0 && exchangeable.BuyRestrictionMax <= 0 && exchangeable.MemberType != EMemberCategory.Trader)
				{
					EntityNodeClass entityNodeClass = this.ragFairClass.Offers.Nodes[id];
					if (entityNodeClass != null)
					{
						entityNodeClass.ChangeChildrenCount(-1, true);
						this.ragFairClass.RemoveOfferFromList(exchangeable.Id);
					}
				}
				this.ragFairClass.OfferSold(offer, count, id);
			}
		}

		// Token: 0x06010525 RID: 66853 RVA: 0x00624CB4 File Offset: 0x00622EB4
		public void method_21(Offer offer, Action callback)
		{
			RagfairScreen.Class3466 @class = new RagfairScreen.Class3466();
			@class.ragfairScreen_0 = this;
			@class.offer = offer;
			@class.callback = callback;
			ItemUiContext.Instance.ShowMessageWindow("ragfair/Are you sure you want to remove your offer?".Localized(null), new Action(@class.method_0), new Action(RagfairScreen.Class3463.class3463_0.method_1), null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x06010526 RID: 66854 RVA: 0x00624D2C File Offset: 0x00622F2C
		public void method_22(Offer offer)
		{
			if (this._renewOfferWindow.gameObject.activeSelf && this._renewOfferWindow.Offer == offer)
			{
				this._renewOfferWindow.Close();
			}
			if (this._handoverMoneyWindow.gameObject.activeSelf && this._handoverMoneyWindow.Goods.ContainsKey(offer))
			{
				this._handoverMoneyWindow.Close();
			}
			if (this.handoverExchangeableItemsWindow_0.gameObject.activeSelf && this.handoverExchangeableItemsWindow_0.Goods.ContainsKey(offer))
			{
				this.handoverExchangeableItemsWindow_0.Close();
			}
		}

		// Token: 0x06010527 RID: 66855 RVA: 0x00624DC4 File Offset: 0x00622FC4
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			if (this._renewOfferWindow.gameObject.activeSelf)
			{
				this._renewOfferWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			if (this._handoverMoneyWindow.gameObject.activeSelf)
			{
				this._handoverMoneyWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			if (this._filterWindow.gameObject.activeSelf)
			{
				this._filterWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.Close();
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06010528 RID: 66856 RVA: 0x00624E54 File Offset: 0x00623054
		public void method_23(RagFairClass.ESetFilterSource source, bool clear, bool updateCategories)
		{
			if (string.IsNullOrEmpty(this.ragFairClass.FilterRule.FilterSearchId) && string.IsNullOrEmpty(this.ragFairClass.FilterRule.LinkedSearchId) && string.IsNullOrEmpty(this.ragFairClass.FilterRule.NeededSearchId) && this.ragFairClass.FilterRule.OfferId <= 0L)
			{
				return;
			}
			this.method_12(this.offerViewList_0, this.ragFairClass.Offers, EViewListType.AllOffers, null);
			this.method_7(this._allOffersToggle);
		}

		// Token: 0x06010529 RID: 66857 RVA: 0x00624EF0 File Offset: 0x006230F0
		public void method_24(GClass3940 filter)
		{
			this.gclass3943_0 = null;
			if (filter.Type == EFilterType.OfferId)
			{
				this.method_12(this.offerViewList_0, this.ragFairClass.Offers, EViewListType.AllOffers, new FilterRule?(this.ragFairClass.FilterRule));
				this.method_7(this._allOffersToggle);
			}
		}

		// Token: 0x0601052A RID: 66858 RVA: 0x00624F40 File Offset: 0x00623140
		public void method_25(GClass3940 filter)
		{
			GClass3943 gclass = this.gclass3943_0;
			EFilterType? efilterType = (gclass != null) ? new EFilterType?(gclass.Type) : null;
			EFilterType type = filter.Type;
			if (efilterType.GetValueOrDefault() == type & efilterType != null)
			{
				this.gclass3943_0 = null;
			}
		}

		// Token: 0x0601052B RID: 66859 RVA: 0x00624F90 File Offset: 0x00623190
		public override void Close()
		{
			base.Close();
			if (this.offerViewList_3 != null)
			{
				this.offerViewList_3.Close();
				this.offerViewList_3 = null;
			}
			this.offerViewList_0.Close();
			this.offerViewList_2.Close();
			GClass3834 gclass = this.gclass3834_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			this.gclass3834_0 = null;
			GClass3829 gclass2 = this.gclass3829_0;
			if (gclass2 != null)
			{
				gclass2.Close();
			}
			if (this.handoverExchangeableItemsWindow_0 != null && this.handoverExchangeableItemsWindow_0.gameObject.activeSelf)
			{
				this.handoverExchangeableItemsWindow_0.Close();
			}
			if (this._filterWindow.gameObject.activeSelf)
			{
				this._filterWindow.Close();
			}
			GClass2067 wishlistManager = this.profile_0.WishlistManager;
			wishlistManager.OnAddInWishlist -= this.method_3;
			wishlistManager.OnRemoveFromWishlist -= this.method_4;
			this.ragFairClass.OnMoneySpend -= this.method_15;
			this.ragFairClass.OnRatingUpdated -= this.method_16;
			this.ragFairClass.CancellableFilters.ItemAdded -= this.method_24;
			this.ragFairClass.CancellableFilters.ItemRemoved -= this.method_25;
			this.ragFairClass.OnFindById -= this.method_11;
			this.ragFairClass.OnFilterRuleChanged -= this.method_23;
			this.ragFairClass.ClearSavedFilters();
			if (this.Boolean_0)
			{
				this.ragFairClass.CancellableFilters.Restore();
			}
			this.ragFairClass.ForceNextUpdate = true;
			this.bool_0 = false;
			GClass3943 gclass3 = this.gclass3943_0;
			if (gclass3 != null && gclass3.Type == EFilterType.BuildItems)
			{
				this.ragFairClass.ExternalRagfairSearch(null);
			}
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource == null)
			{
				return;
			}
			cancellationTokenSource.Cancel();
		}

		// Token: 0x0601052D RID: 66861 RVA: 0x00229989 File Offset: 0x00227B89
		[CompilerGenerated]
		public void method_26()
		{
			this.method_5().HandleExceptions();
		}

		// Token: 0x0601052E RID: 66862 RVA: 0x00229996 File Offset: 0x00227B96
		[CompilerGenerated]
		public void method_27()
		{
			this._filterWindow.Show(this.ragFairClass);
		}

		// Token: 0x0601052F RID: 66863 RVA: 0x002299A9 File Offset: 0x00227BA9
		[CompilerGenerated]
		public void method_28()
		{
			this.offerViewList_0.ClearIdFilter();
			this.offerViewList_1.ClearIdFilter();
			this.offerViewList_2.ClearIdFilter();
		}

		// Token: 0x06010530 RID: 66864 RVA: 0x002299CC File Offset: 0x00227BCC
		[CompilerGenerated]
		public void method_29(bool arg)
		{
			if (arg)
			{
				this.method_8();
			}
		}

		// Token: 0x06010531 RID: 66865 RVA: 0x00625178 File Offset: 0x00623378
		[CompilerGenerated]
		public void method_30(bool arg)
		{
			if (arg)
			{
				this.method_12(this.offerViewList_1, this.ragFairClass.Offers, EViewListType.WishList, null);
			}
		}

		// Token: 0x06010532 RID: 66866 RVA: 0x006251AC File Offset: 0x006233AC
		[CompilerGenerated]
		public void method_31(bool arg)
		{
			if (arg)
			{
				this.method_12(this.offerViewList_2, this.ragFairClass.MyOffersFiltered, EViewListType.MyOffers, null);
			}
		}

		// Token: 0x06010533 RID: 66867 RVA: 0x002299D7 File Offset: 0x00227BD7
		[CompilerGenerated]
		public void method_32(CustomizationClass commodities)
		{
			this.method_19(commodities).HandleExceptions();
		}

		// Token: 0x0400C8FF RID: 51455
		[SerializeField]
		private DefaultUIButton _addOfferButton;

		// Token: 0x0400C900 RID: 51456
		[SerializeField]
		private GameObject _offerButtonLockIcon;

		// Token: 0x0400C901 RID: 51457
		[SerializeField]
		private Button _filterButton;

		// Token: 0x0400C902 RID: 51458
		[SerializeField]
		private RagfairFilterWindow _filterWindow;

		// Token: 0x0400C903 RID: 51459
		[SerializeField]
		private RectTransform _requirementsWindowContainer;

		// Token: 0x0400C904 RID: 51460
		[SerializeField]
		private RectTransform _addOfferContainer;

		// Token: 0x0400C905 RID: 51461
		[SerializeField]
		private TextMeshProUGUI _myRagfairRating;

		// Token: 0x0400C906 RID: 51462
		[SerializeField]
		private GameObject _positiveReputation;

		// Token: 0x0400C907 RID: 51463
		[SerializeField]
		private GameObject _negativeReputation;

		// Token: 0x0400C908 RID: 51464
		[SerializeField]
		private GameObject _myOffersCount;

		// Token: 0x0400C909 RID: 51465
		[SerializeField]
		private TextMeshProUGUI _myOffersCurrentCount;

		// Token: 0x0400C90A RID: 51466
		[SerializeField]
		private TextMeshProUGUI _myOffersMaxCount;

		// Token: 0x0400C90B RID: 51467
		[SerializeField]
		private OfferViewList _offersListTemplate;

		// Token: 0x0400C90C RID: 51468
		[SerializeField]
		private RectTransform _offersListContainer;

		// Token: 0x0400C90D RID: 51469
		[SerializeField]
		private DisplayMoneyPanel _moneyCountPanel;

		// Token: 0x0400C90E RID: 51470
		[SerializeField]
		private RenewOfferWindow _renewOfferWindow;

		// Token: 0x0400C90F RID: 51471
		[SerializeField]
		private HandoverRagfairMoneyWindow _handoverMoneyWindow;

		// Token: 0x0400C910 RID: 51472
		[SerializeField]
		private UIAnimatedToggleSpawner _allOffersToggle;

		// Token: 0x0400C911 RID: 51473
		[SerializeField]
		private UIAnimatedToggleSpawner _wishListToggle;

		// Token: 0x0400C912 RID: 51474
		[SerializeField]
		private UIAnimatedToggleSpawner _myOffersToggle;

		// Token: 0x0400C913 RID: 51475
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C914 RID: 51476
		private OfferViewList offerViewList_0;

		// Token: 0x0400C915 RID: 51477
		private OfferViewList offerViewList_1;

		// Token: 0x0400C916 RID: 51478
		private OfferViewList offerViewList_2;

		// Token: 0x0400C917 RID: 51479
		private HandoverExchangeableItemsWindow handoverExchangeableItemsWindow_0;

		// Token: 0x0400C918 RID: 51480
		private Profile profile_0;

		// Token: 0x0400C919 RID: 51481
		private InventoryController inventoryController_0;

		// Token: 0x0400C91A RID: 51482
		private CompoundItem[] compoundItem_0;

		// Token: 0x0400C91B RID: 51483
		private Dictionary<MongoID, Profile.TraderInfo> dictionary_0;

		// Token: 0x0400C91C RID: 51484
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C91D RID: 51485
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C91E RID: 51486
		private RagFairClass ragFairClass;

		// Token: 0x0400C91F RID: 51487
		private HandbookClass handbookClass;

		// Token: 0x0400C920 RID: 51488
		private GClass3943 gclass3943_0;

		// Token: 0x0400C921 RID: 51489
		private OfferViewList offerViewList_3;

		// Token: 0x0400C922 RID: 51490
		private int int_0;

		// Token: 0x0400C923 RID: 51491
		private bool bool_0;

		// Token: 0x0400C924 RID: 51492
		private bool bool_1;

		// Token: 0x0400C925 RID: 51493
		private GClass3834 gclass3834_0;

		// Token: 0x0400C926 RID: 51494
		private GClass3829 gclass3829_0;

		// Token: 0x0400C927 RID: 51495
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400C928 RID: 51496
		private bool bool_2;

		// Token: 0x0400C929 RID: 51497
		private GClass937 gclass937_0;

		// Token: 0x02003806 RID: 14342
		[CompilerGenerated]
		[Serializable]
		public class Class3463
		{
			// Token: 0x060156AB RID: 87723 RVA: 0x0026108B File Offset: 0x0025F28B
			public bool method_0(KeyValuePair<GInterface234, int> x)
			{
				return x.Key.OnlyMoney;
			}

			// Token: 0x060156AC RID: 87724 RVA: 0x00261099 File Offset: 0x0025F299
			public void method_1()
			{
			}

			// Token: 0x0401228F RID: 74383
			public static readonly RagfairScreen.Class3463 class3463_0 = new RagfairScreen.Class3463();

			// Token: 0x04012290 RID: 74384
			public static Func<KeyValuePair<GInterface234, int>, bool> func_0;

			// Token: 0x04012291 RID: 74385
			public static Action action_0;
		}

		// Token: 0x02003807 RID: 14343
		[CompilerGenerated]
		public class Class3464
		{
			// Token: 0x060156AE RID: 87726 RVA: 0x002610A3 File Offset: 0x0025F2A3
			public void method_0()
			{
				this.session.FlushOperationQueue().HandleExceptions();
				this.captchaHandler.Deactivate();
				this.captchaHandler.Close();
			}

			// Token: 0x04012292 RID: 74386
			public ISession session;

			// Token: 0x04012293 RID: 74387
			public CaptchaHandler captchaHandler;
		}

		// Token: 0x02003808 RID: 14344
		[CompilerGenerated]
		public class Class3465
		{
			// Token: 0x060156B0 RID: 87728 RVA: 0x00715210 File Offset: 0x00713410
			public void method_0()
			{
				this.ragfairScreen_0.ragFairClass.RenewOffer(this.offer, this.ragfairScreen_0._renewOfferWindow.Prioritized, this.ragfairScreen_0._renewOfferWindow.HoursCount);
				Action action = this.callback;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04012294 RID: 74388
			public RagfairScreen ragfairScreen_0;

			// Token: 0x04012295 RID: 74389
			public Offer offer;

			// Token: 0x04012296 RID: 74390
			public Action callback;
		}

		// Token: 0x02003809 RID: 14345
		[CompilerGenerated]
		public class Class3466
		{
			// Token: 0x060156B2 RID: 87730 RVA: 0x00715264 File Offset: 0x00713464
			public void method_0()
			{
				this.ragfairScreen_0.ragFairClass.RemoveOffer(this.offer);
				this.offer.EndTime = (this.offer.AvailableTimePassed ? EFTDateTimeClass.UtcNow.AddHours((double)RagFairClass.Settings.offerDurationTimeInHourAfterRemove) : EFTDateTimeClass.UtcNow);
				Action action = this.callback;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04012297 RID: 74391
			public RagfairScreen ragfairScreen_0;

			// Token: 0x04012298 RID: 74392
			public Offer offer;

			// Token: 0x04012299 RID: 74393
			public Action callback;
		}
	}
}
