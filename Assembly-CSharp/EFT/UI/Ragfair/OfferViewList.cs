using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.Utilities.LightScroller;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A4 RID: 8356
	public class OfferViewList : UIElement
	{
		// Token: 0x17002B2E RID: 11054
		// (get) Token: 0x060104DE RID: 66782 RVA: 0x002296A7 File Offset: 0x002278A7
		public bool Boolean_0
		{
			get
			{
				return this.ragFairClass.IsBuildFilterActive || (this.gclass3943_0 != null && this.gclass3943_0.Type == EFilterType.BuildItems);
			}
		}

		// Token: 0x17002B2F RID: 11055
		// (get) Token: 0x060104DF RID: 66783 RVA: 0x002296D0 File Offset: 0x002278D0
		public int Int32_0
		{
			get
			{
				return this.ragFairClass.FilterRule.Page;
			}
		}

		// Token: 0x17002B30 RID: 11056
		// (get) Token: 0x060104E0 RID: 66784 RVA: 0x00622C50 File Offset: 0x00620E50
		public int Int32_1
		{
			get
			{
				if (this.nodeBaseView_0 != null && this.dictionary_0.ContainsKey(this.nodeBaseView_0.Node.Data.Id))
				{
					return this.dictionary_0[this.nodeBaseView_0.Node.Data.Id];
				}
				return 0;
			}
		}

		// Token: 0x060104E1 RID: 66785 RVA: 0x002296E2 File Offset: 0x002278E2
		public void Awake()
		{
			this._refreshButton.onClick.AddListener(new UnityAction(this.method_9));
		}

		// Token: 0x060104E2 RID: 66786 RVA: 0x00622CB0 File Offset: 0x00620EB0
		public void Show(EViewListType type, HandbookClass handbook, string profileId, GClass1632 offers, Dictionary<MongoID, Profile.TraderInfo> traders, ItemUiContext itemUiContext, RagFairClass ragfair, InventoryController inventoryController, InsuranceCompanyClass insuranceCompany, SocialNetworkClass social, Action<Offer, Action> onRenew, Action<bool, Dictionary<GInterface234, int>> onPurchase, Action<Offer, Action> onRemove, Action<Offer> onClose, Action<string> onFindById, GClass3943 currentSearch = null)
		{
			this.UI.Dispose();
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.AddDisposable<RagfairCategoriesPanel>(this._browseCategoriesPanel);
			this.eviewListType_0 = type;
			this.handbookClass = handbook;
			this.string_1 = profileId;
			this.dictionary_1 = traders;
			this.itemUiContext_0 = itemUiContext;
			this.inventoryController_0 = inventoryController;
			this.insuranceCompanyClass = insuranceCompany;
			this.socialNetworkClass = social;
			this.action_2 = onRenew;
			this.action_3 = onPurchase;
			this.action_4 = onRemove;
			this.ragFairClass = ragfair;
			this.action_0 = onClose;
			this.action_1 = onFindById;
			this.gclass3943_0 = currentSearch;
			this.method_21(!this.ragFairClass.GettingOffers);
			if (this.Boolean_0)
			{
				if (this.eviewListType_0 == EViewListType.AllOffers)
				{
					this.eviewListType_0 = EViewListType.WeaponBuild;
					offers = this.ragFairClass.WeaponBuildsFiltered;
				}
			}
			else if (this.eviewListType_0 == EViewListType.WeaponBuild)
			{
				this.eviewListType_0 = EViewListType.AllOffers;
				offers = this.ragFairClass.Offers;
			}
			this.ragFairClass.OnFilterRuleChanged += this.method_11;
			if (this._cancellableFiltersPanel != null)
			{
				this._cancellableFiltersPanel.Show(ragfair);
			}
			if (this._notFoundObject != null)
			{
				this._notFoundObject.SetActive(false);
			}
			base.ShowGameObject();
			this.ragFairClass.OnGettingOffersProcessing += this.method_21;
			this.ragFairClass.OnYourOfferSold += this.method_6;
			this.method_0(offers);
			if (this.eviewListType_0 == EViewListType.AllOffers)
			{
				this.ragFairClass.OnFindById += this.method_7;
			}
			this.ragFairClass.CancellableFilters.ItemAdded += this.method_4;
			this.ragFairClass.CancellableFilters.ItemRemoved += this.method_5;
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.ViewListType = this.eviewListType_0;
			this.method_14(new GStruct451(RagFairClass.EUpdatePagesStatus.DoNotUpdate, filterRule.HandbookId));
			this.ragFairClass.ForceSetFilterRule(filterRule);
			this.UI.BindState<int>(Singleton<SharedGameSettingsClass>.Instance.Game.Settings.RagfairLinesCount, new Action<int>(this.method_19));
			this.method_20();
		}

		// Token: 0x060104E3 RID: 66787 RVA: 0x00229700 File Offset: 0x00227900
		public void ClearIdFilter()
		{
			this._browseCategoriesPanel.ClearIdFilter();
		}

		// Token: 0x060104E4 RID: 66788 RVA: 0x00622F04 File Offset: 0x00621104
		public void method_0(GClass1632 offers)
		{
			OfferViewList.Class3461 @class = new OfferViewList.Class3461();
			@class.offers = offers;
			@class.offerViewList_0 = this;
			this.compositeDisposableClass.Dispose();
			@class.offers.AllItemsRemoved += this.method_2;
			this.compositeDisposableClass.AddDisposable(@class.offers.ItemsChanged.Subscribe(new Action(@class.method_0)));
			this.gclass1629_0 = new GClass1629<Offer, GClass3944>(@class.offers, new GClass1629<Offer, GClass3944>.GDelegate63(this.method_8), null);
			this._scroller.Show<GClass3944, UIElement>(this.gclass1629_0, new LightScroller.GDelegate86<GClass3944, UIElement>(this.method_16), new LightScroller.GDelegate87<GClass3944, Enum>(OfferViewList.Class3460.class3460_0.method_0), new Action<GClass3944, UIElement>(this.method_17));
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_1));
			this.compositeDisposableClass.AddDisposable<GClass1629<Offer, GClass3944>>(this.gclass1629_0);
			this.compositeDisposableClass.AddDisposable<LightScroller>(this._scroller);
			@class.originalNodes = @class.offers.Nodes;
			if (this.eviewListType_0 == EViewListType.WishList)
			{
				this.ragFairClass.UpdateWishlist();
				@class.originalNodes = this.ragFairClass.Wishlist;
				@class.originalNodes.ItemAdded += this.method_3;
				this.compositeDisposableClass.AddDisposable(new Action(@class.method_2));
			}
			this.gclass1625_0 = new GClass1625(@class.originalNodes);
			GClass1625 filteredNodes = new GClass1625(this.gclass1625_0);
			if (this.eviewListType_0 == EViewListType.WeaponBuild)
			{
				GClass3943 gclass = this.gclass3943_0;
				BuildItemSearchValue buildItemSearchValue = ((gclass != null) ? gclass.Value : null) as BuildItemSearchValue;
				Dictionary<string, int> includedItems;
				if (buildItemSearchValue != null && buildItemSearchValue.BuildItems.Count > 0)
				{
					includedItems = buildItemSearchValue.BuildItems;
				}
				else if (this.ragFairClass.CancellableFilters.IsActive(EFilterType.BuildItems))
				{
					includedItems = this.ragFairClass.FilterRule.BuildItems;
				}
				else
				{
					includedItems = new Dictionary<string, int>();
				}
				this._massPurchasePanel.Show(includedItems, this.ragFairClass, this.action_3);
			}
			else
			{
				this._massPurchasePanel.Close();
			}
			this._filtersPanel.Show(this.ragFairClass, this.eviewListType_0);
			if (this._browseCategoriesPanel.gameObject.activeSelf)
			{
				this._browseCategoriesPanel.Close();
			}
			if (this.eviewListType_0 == EViewListType.WeaponBuild)
			{
				return;
			}
			this._browseCategoriesPanel.Show(string.Empty, this.ragFairClass, this.handbookClass, @class.originalNodes, this.gclass1625_0, filteredNodes, this.itemUiContext_0.ContextMenu, this.eviewListType_0, EWindowType.Default, new Action<NodeBaseView, string>(@class.method_3), new Action<NodeBaseView, string>(@class.method_4), this.action_1).HandleExceptions();
			this._browseCategoriesPanel.OnFiltered += this.method_1;
			this.UI.AddDisposable(new Action(@class.method_6));
		}

		// Token: 0x060104E5 RID: 66789 RVA: 0x0022970D File Offset: 0x0022790D
		public void method_1()
		{
			this.nodeBaseView_0 = null;
		}

		// Token: 0x060104E6 RID: 66790 RVA: 0x00229716 File Offset: 0x00227916
		public void method_2()
		{
			this.gclass1629_0.Remove(this.gclass3946_0);
		}

		// Token: 0x060104E7 RID: 66791 RVA: 0x0022972A File Offset: 0x0022792A
		public void method_3(EntityNodeClass node)
		{
			this.method_14(new GStruct451(RagFairClass.EUpdatePagesStatus.Default, node.Data.Id));
			this.method_10(node.Data.Id, true);
		}

		// Token: 0x060104E8 RID: 66792 RVA: 0x00229755 File Offset: 0x00227955
		public void method_4(GClass3940 filter)
		{
			this.gclass3943_0 = null;
		}

		// Token: 0x060104E9 RID: 66793 RVA: 0x0022975E File Offset: 0x0022795E
		public void method_5(GClass3940 filter)
		{
			if (this.gclass3943_0 == null)
			{
				return;
			}
			if (this.gclass3943_0.Type == filter.Type)
			{
				this.gclass3943_0 = null;
			}
		}

		// Token: 0x060104EA RID: 66794 RVA: 0x006231E8 File Offset: 0x006213E8
		public void method_6(Offer offer, int count, string handbookId)
		{
			if (offer.User.Id != this.string_1)
			{
				return;
			}
			EntityNodeClass entityNodeClass = this.ragFairClass.Offers.Nodes[handbookId];
			if (entityNodeClass == null)
			{
				return;
			}
			if (offer.CurrentItemCount - count <= 0)
			{
				entityNodeClass.ChangeChildrenCount(-1, true);
			}
		}

		// Token: 0x060104EB RID: 66795 RVA: 0x00623244 File Offset: 0x00621444
		public void method_7([CanBeNull] Offer offer, object id, bool reset)
		{
			if (this.eviewListType_0 != EViewListType.AllOffers)
			{
				return;
			}
			this._notFoundObject.SetActive(offer == null && !reset);
			if (offer != null)
			{
				this._browseCategoriesPanel.SetInputFieldText("#" + ((id != null) ? id.ToString() : null));
				this.method_14(new GStruct451(1, this.string_2));
				return;
			}
			if (reset)
			{
				this._browseCategoriesPanel.SetInputFieldText(string.Empty);
				return;
			}
			this._notFoundLabel.text = string.Format("ragfair/Offer with id #{0} has not been found".Localized(null), id);
			this._browseCategoriesPanel.SetInputFieldText("#" + ((id != null) ? id.ToString() : null));
		}

		// Token: 0x060104EC RID: 66796 RVA: 0x006232F8 File Offset: 0x006214F8
		public bool method_8(Offer offer, out GClass3944 convertedItem)
		{
			Dictionary<MongoID, Profile.TraderInfo> dictionary = this.dictionary_1;
			Offer.GClass3939 user = offer.User;
			Profile.TraderInfo traderInfo;
			dictionary.TryGetValue((user != null) ? user.Id : default(MongoID), out traderInfo);
			convertedItem = new GClass3945
			{
				Handbook = this.handbookClass,
				ProfileId = this.string_1,
				Offer = offer,
				TraderInfo = traderInfo,
				ItemUiContext = this.itemUiContext_0,
				Ragfair = this.ragFairClass,
				InventoryController = this.inventoryController_0,
				InsuranceCompany = this.insuranceCompanyClass,
				SocialNetwork = this.socialNetworkClass,
				OnRenew = this.action_2,
				OnPurchase = this.action_3,
				OnExpired = new Action<Offer>(this.method_15),
				OnRemove = this.action_4
			};
			return offer.User == null || offer.User.MemberType == EMemberCategory.Trader || (offer.EndTime - EFTDateTimeClass.UtcNow).TotalSeconds.Positive();
		}

		// Token: 0x060104ED RID: 66797 RVA: 0x00623404 File Offset: 0x00621604
		public void Update()
		{
			if (!this.bool_0)
			{
				this.float_0 += Time.deltaTime;
				if (this.float_0 >= 3f)
				{
					this.bool_0 = true;
					this._refreshButton.interactable = true;
				}
			}
			if (Input.GetKeyDown(KeyCode.F5))
			{
				this.method_9();
			}
			if (Input.GetKeyDown(KeyCode.PageUp))
			{
				this._scroller.SetScrollPosition(0f);
			}
			if (Input.GetKeyDown(KeyCode.PageDown))
			{
				this._scroller.SetScrollPosition(1f);
			}
			if (Input.GetKeyDown(KeyCode.F1))
			{
				this.ragFairClass.ClearCachedInfo();
			}
		}

		// Token: 0x060104EE RID: 66798 RVA: 0x00229783 File Offset: 0x00227983
		public void method_9()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.float_0 = 0f;
			this.bool_0 = false;
			this._refreshButton.interactable = false;
			this.ragFairClass.ClearCachedInfo();
			this.method_11(RagFairClass.ESetFilterSource.FilterWindow, true, true);
		}

		// Token: 0x060104EF RID: 66799 RVA: 0x006234AC File Offset: 0x006216AC
		public void method_10(string id, bool dropPage)
		{
			this._scroller.SetScrollPosition(0f);
			bool flag;
			if ((flag = this.ragFairClass.CancellableFilters.IsActive(EFilterType.FilterSearch)) && this.eviewListType_0 == EViewListType.WishList && this.ragFairClass.FilterRule.FilterSearchId != id)
			{
				return;
			}
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.ViewListType = this.eviewListType_0;
			if (dropPage)
			{
				filterRule.Page = 0;
			}
			if (!flag)
			{
				filterRule.HandbookId = id;
			}
			RagFairClass ragFairClass = this.ragFairClass;
			FilterRule rule = filterRule;
			bool clear = true;
			GClass3943 gclass = this.gclass3943_0;
			ragFairClass.SetFilterRule(rule, clear, gclass == null || gclass.Type.IsIdBased(), RagFairClass.ESetFilterSource.IdSelected);
		}

		// Token: 0x060104F0 RID: 66800 RVA: 0x00623554 File Offset: 0x00621754
		public void method_11(RagFairClass.ESetFilterSource source, bool clear, bool updateCategories)
		{
			OfferViewList.Struct1242 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.offerViewList_0 = this;
			@struct.clear = clear;
			@struct.updateCategories = updateCategories;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<OfferViewList.Struct1242>(ref @struct);
		}

		// Token: 0x060104F1 RID: 66801 RVA: 0x0062359C File Offset: 0x0062179C
		public Task method_12(bool updateCategories, Action afterGetOffers = null)
		{
			OfferViewList.Struct1243 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.offerViewList_0 = this;
			@struct.updateCategories = updateCategories;
			@struct.afterGetOffers = afterGetOffers;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<OfferViewList.Struct1243>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060104F2 RID: 66802 RVA: 0x006235F0 File Offset: 0x006217F0
		public void method_13(string failedCategoryId)
		{
			NodeBaseView nodeBaseView = this._browseCategoriesPanel.SelectNode(failedCategoryId);
			if (nodeBaseView != null)
			{
				nodeBaseView.DeselectView();
			}
			if (this.nodeBaseView_0 != null)
			{
				this._browseCategoriesPanel.SelectNode(this.nodeBaseView_0.Node.Data.Id);
			}
			if (this.ragFairClass != null)
			{
				this.ragFairClass.ForceNextUpdate = true;
			}
		}

		// Token: 0x060104F3 RID: 66803 RVA: 0x0062365C File Offset: 0x0062185C
		public void method_14(GStruct451 offersData)
		{
			if (this.ragFairClass == null)
			{
				return;
			}
			FilterRule filterRule;
			if (this.ragFairClass.FilterRule.OfferId != 0L)
			{
				RagfairCategoriesPanel browseCategoriesPanel = this._browseCategoriesPanel;
				string str = "#";
				filterRule = this.ragFairClass.FilterRule;
				browseCategoriesPanel.SetInputFieldText(str + filterRule.OfferId.ToString());
			}
			if (this.nodeBaseView_0 != null)
			{
				this.nodeBaseView_0.DeselectView();
			}
			NodeBaseView nodeBaseView = null;
			filterRule = this.ragFairClass.FilterRule;
			string text;
			if (!(filterRule.HandbookId != string.Empty))
			{
				text = offersData.SelectedCategory;
			}
			else
			{
				filterRule = this.ragFairClass.FilterRule;
				text = filterRule.HandbookId;
			}
			this.string_2 = text;
			if (!string.IsNullOrEmpty(this.string_2))
			{
				nodeBaseView = this._browseCategoriesPanel.SelectNode(this.string_2);
			}
			this.nodeBaseView_0 = nodeBaseView;
			if (this.eviewListType_0 == EViewListType.MyOffers)
			{
				return;
			}
			if (this.eviewListType_0 == EViewListType.WeaponBuild)
			{
				return;
			}
			if (offersData.UpdatePagesStatus != RagFairClass.EUpdatePagesStatus.Default)
			{
				this.method_18(this.offersUpdatePanel_0);
				return;
			}
			if (this.eviewListType_0 == EViewListType.AllOffers)
			{
				this._notFoundObject.SetActive(offersData.Count <= 0);
				this._notFoundLabel.text = string.Format("ragfair/No offers has been found in {0} category. Select another category.".Localized(null), this.ragFairClass.CategoryName.Localized(null));
			}
			if (!string.IsNullOrEmpty(offersData.SelectedCategory))
			{
				EntityNodeClass entityNodeClass = this.handbookClass[offersData.SelectedCategory];
				if (entityNodeClass == null)
				{
					return;
				}
				entityNodeClass.Count = offersData.Count;
				entityNodeClass.CountUpdatedCall();
				this.dictionary_0[entityNodeClass.Data.Id] = ((offersData.Count > this.ragFairClass.OffersPerPageCount) ? Mathf.CeilToInt((float)offersData.Count / (float)this.ragFairClass.OffersPerPageCount) : 0);
			}
			this.method_18(this.offersUpdatePanel_0);
		}

		// Token: 0x060104F4 RID: 66804 RVA: 0x002297C0 File Offset: 0x002279C0
		public void UpdateOffersForced()
		{
			this.float_0 = 0f;
			this.bool_0 = true;
			this.method_9();
		}

		// Token: 0x060104F5 RID: 66805 RVA: 0x0062382C File Offset: 0x00621A2C
		public void method_15(Offer offer)
		{
			GClass854.LogRagfair("Closing offer [" + offer.IntId.ToString() + "]");
			Action<Offer> action = this.action_0;
			if (action != null)
			{
				action(offer);
			}
			this.ragFairClass.RemoveOfferFromList(offer.Id);
		}

		// Token: 0x060104F6 RID: 66806 RVA: 0x0062387C File Offset: 0x00621A7C
		public UIElement method_16(GClass3944 offerData)
		{
			switch (offerData.DataType)
			{
			case ERagFairOfferDataType.OfferData:
				return this._cellViewPrefab;
			case ERagFairOfferDataType.UpdateData:
				return this._updateDataPrefab;
			case ERagFairOfferDataType.Warning:
				return this._availabilityWarningPrefab;
			default:
				throw new Exception("Unknown cell type");
			}
		}

		// Token: 0x060104F7 RID: 66807 RVA: 0x006238C4 File Offset: 0x00621AC4
		public void method_17(GClass3944 offerData, UIElement dataView)
		{
			GClass3945 gclass = offerData as GClass3945;
			if (gclass != null)
			{
				OfferView offerView = dataView as OfferView;
				if (offerView != null)
				{
					offerView.Show(this.eviewListType_0, gclass);
					return;
				}
			}
			if (offerData is GClass3946)
			{
				OffersUpdatePanel offersUpdatePanel = dataView as OffersUpdatePanel;
				if (offersUpdatePanel != null)
				{
					if (this.eviewListType_0 == EViewListType.MyOffers)
					{
						return;
					}
					this.offersUpdatePanel_0 = offersUpdatePanel;
					this.method_18(this.offersUpdatePanel_0);
				}
			}
			if (offerData is GClass3947)
			{
				RagfairAvailabilityWarning ragfairAvailabilityWarning = dataView as RagfairAvailabilityWarning;
				if (ragfairAvailabilityWarning != null)
				{
					if (this.eviewListType_0 == EViewListType.MyOffers)
					{
						return;
					}
					ragfairAvailabilityWarning.Show(this.ragFairClass);
				}
			}
		}

		// Token: 0x060104F8 RID: 66808 RVA: 0x0062394C File Offset: 0x00621B4C
		public void method_18(OffersUpdatePanel view)
		{
			if (view == null)
			{
				return;
			}
			view.Show(this.ragFairClass.OffersPerPageCount, this.Int32_0, this.Int32_1, new Action(this.method_22), new Action<int>(this.method_23));
		}

		// Token: 0x060104F9 RID: 66809 RVA: 0x00623998 File Offset: 0x00621B98
		public void method_19(int offersPerPage)
		{
			int page = this.ragFairClass.OffersPerPageCount * this.Int32_0 / offersPerPage;
			int value = this.ragFairClass.OffersPerPageCount * this.Int32_1 / offersPerPage;
			this.ragFairClass.ClearCachedInfo();
			if (this.nodeBaseView_0 != null)
			{
				this.dictionary_0[this.nodeBaseView_0.Node.Data.Id] = value;
			}
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.Page = page;
			this.ragFairClass.ForceNextUpdate = true;
			this.ragFairClass.SetFilterRule(filterRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
		}

		// Token: 0x060104FA RID: 66810 RVA: 0x00623A38 File Offset: 0x00621C38
		public void method_20()
		{
			if (this.gclass3943_0 != null && this.gclass3943_0.Type.IsIdBased())
			{
				return;
			}
			switch (this.eviewListType_0)
			{
			case EViewListType.AllOffers:
				if (this.ragFairClass.FilterRule.OfferId == 0L)
				{
					this.method_10(this.ragFairClass.LastSelectedIds[this.eviewListType_0], false);
					return;
				}
				break;
			case EViewListType.WishList:
			{
				if (this.ragFairClass.FilterRule.OfferId > 0L)
				{
					return;
				}
				if (this.ragFairClass.Wishlist.Count == 0)
				{
					this.ragFairClass.ClearOffers();
					this.method_10(string.Empty, true);
					return;
				}
				if (!this.ragFairClass.FilterRule.AnyIdSearch)
				{
					string text = this.ragFairClass.LastSelectedIds[this.eviewListType_0];
					string id = string.IsNullOrEmpty(text) ? this.ragFairClass.Wishlist.Last<KeyValuePair<string, EntityNodeClass>>().Key : text;
					this.method_10(id, false);
					return;
				}
				string text2;
				EntityNodeClass entityNodeClass;
				this.ragFairClass.Wishlist.OrderBy(new Func<KeyValuePair<string, EntityNodeClass>, int>(OfferViewList.Class3460.class3460_0.method_2)).ThenBy(new Func<KeyValuePair<string, EntityNodeClass>, string>(OfferViewList.Class3460.class3460_0.method_3)).LastOrDefault(new Func<KeyValuePair<string, EntityNodeClass>, bool>(OfferViewList.Class3460.class3460_0.method_4)).Deconstruct(out text2, out entityNodeClass);
				string id2 = text2;
				if (entityNodeClass != null)
				{
					this.method_10(id2, false);
					return;
				}
				break;
			}
			case EViewListType.MyOffers:
				if (this.ragFairClass.MyOffersCount <= 0)
				{
					this.ragFairClass.FilterMyOffers();
					return;
				}
				this.method_10(this.ragFairClass.LastSelectedIds[this.eviewListType_0], false);
				return;
			case EViewListType.RequirementsWindow:
			case EViewListType.Handbook:
				throw new ArgumentOutOfRangeException("type", this.eviewListType_0, null);
			case EViewListType.WeaponBuild:
				this.method_10(this.ragFairClass.LastSelectedIds[this.eviewListType_0], false);
				return;
			default:
				throw new ArgumentOutOfRangeException("type", this.eviewListType_0, null);
			}
		}

		// Token: 0x060104FB RID: 66811 RVA: 0x002297DA File Offset: 0x002279DA
		public void method_21(bool active)
		{
			this._loader.SetActive(!active);
		}

		// Token: 0x060104FC RID: 66812 RVA: 0x00623C78 File Offset: 0x00621E78
		public override void Close()
		{
			if (this.ragFairClass != null)
			{
				this.ragFairClass.OnGettingOffersProcessing -= this.method_21;
				this.ragFairClass.OnYourOfferSold -= this.method_6;
				this.ragFairClass.CancellableFilters.ItemAdded -= this.method_4;
				this.ragFairClass.CancellableFilters.ItemRemoved -= this.method_5;
				this.ragFairClass.OnFilterRuleChanged -= this.method_11;
				this.ragFairClass.OnFindById -= this.method_7;
			}
			this.ragFairClass = null;
			this._browseCategoriesPanel.Close();
			GClass1625 gclass = this.gclass1625_0;
			if (gclass != null)
			{
				gclass.Clear();
			}
			this._filtersPanel.Close();
			if (this._cancellableFiltersPanel != null)
			{
				this._cancellableFiltersPanel.Close();
			}
			this._massPurchasePanel.Close();
			base.Close();
		}

		// Token: 0x060104FE RID: 66814 RVA: 0x00623DD0 File Offset: 0x00621FD0
		[CompilerGenerated]
		public void method_22()
		{
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.ViewListType = this.eviewListType_0;
			filterRule.Page++;
			this.ragFairClass.SetFilterRule(filterRule, false, true, RagFairClass.ESetFilterSource.FilterWindow);
		}

		// Token: 0x060104FF RID: 66815 RVA: 0x00623E14 File Offset: 0x00622014
		[CompilerGenerated]
		public void method_23(int arg)
		{
			if (this.Int32_0 == arg)
			{
				return;
			}
			FilterRule filterRule = this.ragFairClass.FilterRule;
			filterRule.ViewListType = this.eviewListType_0;
			filterRule.Page = arg;
			this.ragFairClass.SetFilterRule(filterRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
		}

		// Token: 0x0400C8C7 RID: 51399
		private const int int_0 = 3;

		// Token: 0x0400C8C8 RID: 51400
		private const string string_0 = "ragfair/No offers has been found in {0} category. Select another category.";

		// Token: 0x0400C8C9 RID: 51401
		[SerializeField]
		private FiltersPanel _filtersPanel;

		// Token: 0x0400C8CA RID: 51402
		[SerializeField]
		private RagfairCategoriesPanel _browseCategoriesPanel;

		// Token: 0x0400C8CB RID: 51403
		[SerializeField]
		private CancellableFiltersPanel _cancellableFiltersPanel;

		// Token: 0x0400C8CC RID: 51404
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C8CD RID: 51405
		[SerializeField]
		private LightScroller _scroller;

		// Token: 0x0400C8CE RID: 51406
		[SerializeField]
		private UIElement _cellViewPrefab;

		// Token: 0x0400C8CF RID: 51407
		[SerializeField]
		private UIElement _updateDataPrefab;

		// Token: 0x0400C8D0 RID: 51408
		[SerializeField]
		private RagfairAvailabilityWarning _availabilityWarningPrefab;

		// Token: 0x0400C8D1 RID: 51409
		[SerializeField]
		private GameObject _notFoundObject;

		// Token: 0x0400C8D2 RID: 51410
		[SerializeField]
		private TextMeshProUGUI _notFoundLabel;

		// Token: 0x0400C8D3 RID: 51411
		[SerializeField]
		private MassPurchasePanel _massPurchasePanel;

		// Token: 0x0400C8D4 RID: 51412
		[SerializeField]
		private Button _refreshButton;

		// Token: 0x0400C8D5 RID: 51413
		private RagFairClass ragFairClass;

		// Token: 0x0400C8D6 RID: 51414
		private EViewListType eviewListType_0;

		// Token: 0x0400C8D7 RID: 51415
		private GClass1625 gclass1625_0;

		// Token: 0x0400C8D8 RID: 51416
		private readonly Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();

		// Token: 0x0400C8D9 RID: 51417
		private GClass1629<Offer, GClass3944> gclass1629_0;

		// Token: 0x0400C8DA RID: 51418
		private OffersUpdatePanel offersUpdatePanel_0;

		// Token: 0x0400C8DB RID: 51419
		private NodeBaseView nodeBaseView_0;

		// Token: 0x0400C8DC RID: 51420
		private Action<Offer> action_0;

		// Token: 0x0400C8DD RID: 51421
		private Action<string> action_1;

		// Token: 0x0400C8DE RID: 51422
		private HandbookClass handbookClass;

		// Token: 0x0400C8DF RID: 51423
		private string string_1;

		// Token: 0x0400C8E0 RID: 51424
		private Dictionary<MongoID, Profile.TraderInfo> dictionary_1;

		// Token: 0x0400C8E1 RID: 51425
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C8E2 RID: 51426
		private InventoryController inventoryController_0;

		// Token: 0x0400C8E3 RID: 51427
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C8E4 RID: 51428
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C8E5 RID: 51429
		private CaptchaHandler captchaHandler_0;

		// Token: 0x0400C8E6 RID: 51430
		private Action<Offer, Action> action_2;

		// Token: 0x0400C8E7 RID: 51431
		private Action<bool, Dictionary<GInterface234, int>> action_3;

		// Token: 0x0400C8E8 RID: 51432
		private Action<Offer, Action> action_4;

		// Token: 0x0400C8E9 RID: 51433
		private float float_0;

		// Token: 0x0400C8EA RID: 51434
		private bool bool_0 = true;

		// Token: 0x0400C8EB RID: 51435
		private GClass3943 gclass3943_0;

		// Token: 0x0400C8EC RID: 51436
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400C8ED RID: 51437
		private readonly GClass3946 gclass3946_0 = new GClass3946();

		// Token: 0x0400C8EE RID: 51438
		private readonly GClass3947 gclass3947_0 = new GClass3947();

		// Token: 0x0400C8EF RID: 51439
		private string string_2 = string.Empty;

		// Token: 0x02003801 RID: 14337
		[CompilerGenerated]
		[Serializable]
		public class Class3460
		{
			// Token: 0x06015696 RID: 87702 RVA: 0x00260F70 File Offset: 0x0025F170
			public Enum method_0(GClass3944 offerData)
			{
				return offerData.DataType;
			}

			// Token: 0x06015697 RID: 87703 RVA: 0x00260F7D File Offset: 0x0025F17D
			public IEnumerable<EntityNodeClass> method_1(EntityNodeClass child)
			{
				return child.Children;
			}

			// Token: 0x06015698 RID: 87704 RVA: 0x00260F85 File Offset: 0x0025F185
			public int method_2(KeyValuePair<string, EntityNodeClass> x)
			{
				return x.Value.Data.Order;
			}

			// Token: 0x06015699 RID: 87705 RVA: 0x00260F98 File Offset: 0x0025F198
			public string method_3(KeyValuePair<string, EntityNodeClass> x)
			{
				return x.Value.Data.Name;
			}

			// Token: 0x0601569A RID: 87706 RVA: 0x00260FAB File Offset: 0x0025F1AB
			public bool method_4(KeyValuePair<string, EntityNodeClass> x)
			{
				return x.Value.Count > 0;
			}

			// Token: 0x04012275 RID: 74357
			public static readonly OfferViewList.Class3460 class3460_0 = new OfferViewList.Class3460();

			// Token: 0x04012276 RID: 74358
			public static LightScroller.GDelegate87<GClass3944, Enum> gdelegate87_0;

			// Token: 0x04012277 RID: 74359
			public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_0;

			// Token: 0x04012278 RID: 74360
			public static Func<KeyValuePair<string, EntityNodeClass>, int> func_1;

			// Token: 0x04012279 RID: 74361
			public static Func<KeyValuePair<string, EntityNodeClass>, string> func_2;

			// Token: 0x0401227A RID: 74362
			public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_3;
		}

		// Token: 0x02003802 RID: 14338
		[CompilerGenerated]
		public class Class3461
		{
			// Token: 0x0601569C RID: 87708 RVA: 0x00714AE8 File Offset: 0x00712CE8
			public void method_0()
			{
				int num;
				bool flag;
				if (this.offers.Count > 0 && this.offerViewList_0.eviewListType_0 != EViewListType.MyOffers)
				{
					if ((num = ((this.offerViewList_0.eviewListType_0 != EViewListType.WeaponBuild) ? 1 : 0)) != 0)
					{
						flag = (this.offerViewList_0.gclass1629_0.LastOrDefault<GClass3944>() != this.offerViewList_0.gclass3946_0);
						goto IL_54;
					}
				}
				else
				{
					num = 0;
				}
				flag = false;
				IL_54:
				bool flag2 = flag;
				if (num == 0 || flag2)
				{
					this.offerViewList_0.gclass1629_0.Remove(this.offerViewList_0.gclass3946_0);
				}
				if (flag2)
				{
					this.offerViewList_0.gclass1629_0.Add(this.offerViewList_0.gclass3946_0);
				}
				int num2;
				bool flag3;
				if (!this.offerViewList_0.ragFairClass.Available)
				{
					if ((num2 = ((this.offers.Count > 0) ? 1 : 0)) != 0)
					{
						flag3 = (this.offerViewList_0.gclass1629_0.FirstOrDefault<GClass3944>() == this.offerViewList_0.gclass3947_0);
						goto IL_DA;
					}
				}
				else
				{
					num2 = 0;
				}
				flag3 = false;
				IL_DA:
				bool flag4 = flag3;
				int num3 = num2;
				if (num3 == 0 || !flag4)
				{
					this.offerViewList_0.gclass1629_0.Remove(this.offerViewList_0.gclass3947_0);
				}
				if (num3 != 0 && !flag4)
				{
					this.offerViewList_0.gclass1629_0.Insert(0, this.offerViewList_0.gclass3947_0);
				}
			}

			// Token: 0x0601569D RID: 87709 RVA: 0x00260FC4 File Offset: 0x0025F1C4
			public void method_1()
			{
				this.offers.AllItemsRemoved += this.offerViewList_0.method_2;
			}

			// Token: 0x0601569E RID: 87710 RVA: 0x00260FE2 File Offset: 0x0025F1E2
			public void method_2()
			{
				this.originalNodes.ItemAdded -= this.offerViewList_0.method_3;
			}

			// Token: 0x0601569F RID: 87711 RVA: 0x00714C14 File Offset: 0x00712E14
			public void method_3(NodeBaseView view, string id)
			{
				if (this.offerViewList_0.eviewListType_0 == EViewListType.AllOffers && (this.offerViewList_0.ragFairClass.CancellableFilters.IsActive(EFilterType.FilterSearch) || this.offerViewList_0.ragFairClass.CancellableFilters.IsActive(EFilterType.OfferId)))
				{
					if (this.offerViewList_0.nodeBaseView_0 != null)
					{
						this.offerViewList_0.nodeBaseView_0.DeselectView();
					}
					this.offerViewList_0.nodeBaseView_0 = view;
					return;
				}
				if (this.offerViewList_0.eviewListType_0 == EViewListType.WishList && this.offerViewList_0.ragFairClass.CancellableFilters.IsActive(EFilterType.FilterSearch) && this.offerViewList_0.ragFairClass.FilterRule.FilterSearchId != id)
				{
					if (this.offerViewList_0.nodeBaseView_0 != null)
					{
						this.offerViewList_0.nodeBaseView_0.DeselectView();
					}
					this.offerViewList_0.nodeBaseView_0 = view;
				}
				this.offerViewList_0.method_10(id, true);
			}

			// Token: 0x060156A0 RID: 87712 RVA: 0x00714D10 File Offset: 0x00712F10
			public void method_4(NodeBaseView view, string id)
			{
				if (!(this.offerViewList_0.nodeBaseView_0 != null) && !(this.offerViewList_0.string_2 == string.Empty))
				{
					if (!(view.Node.Data.Id == this.offerViewList_0.string_2))
					{
						IEnumerable<EntityNodeClass> source = view.Node.Children.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(OfferViewList.Class3460.class3460_0.method_1));
						Func<EntityNodeClass, bool> predicate;
						if ((predicate = this.func_0) == null)
						{
							predicate = (this.func_0 = new Func<EntityNodeClass, bool>(this.method_5));
						}
						if (!source.Any(predicate))
						{
							return;
						}
					}
					this.offerViewList_0.method_14(new GStruct451(RagFairClass.EUpdatePagesStatus.DoNotUpdate, id));
					return;
				}
			}

			// Token: 0x060156A1 RID: 87713 RVA: 0x00261000 File Offset: 0x0025F200
			public bool method_5(EntityNodeClass child)
			{
				return child.Data.Id == this.offerViewList_0.string_2;
			}

			// Token: 0x060156A2 RID: 87714 RVA: 0x0026101D File Offset: 0x0025F21D
			public void method_6()
			{
				this.offerViewList_0._browseCategoriesPanel.OnFiltered -= this.offerViewList_0.method_1;
			}

			// Token: 0x0401227B RID: 74363
			public GClass1632 offers;

			// Token: 0x0401227C RID: 74364
			public OfferViewList offerViewList_0;

			// Token: 0x0401227D RID: 74365
			public GClass1625 originalNodes;

			// Token: 0x0401227E RID: 74366
			public Func<EntityNodeClass, bool> func_0;
		}
	}
}
