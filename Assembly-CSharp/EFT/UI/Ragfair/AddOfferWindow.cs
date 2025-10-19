using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002096 RID: 8342
	public class AddOfferWindow : Window<GClass3834>, IOnItemAdded, GInterface179, IOnItemRemoved
	{
		// Token: 0x17002B10 RID: 11024
		// (get) Token: 0x06010445 RID: 66629 RVA: 0x00228F38 File Offset: 0x00227138
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002B11 RID: 11025
		// (get) Token: 0x06010446 RID: 66630 RVA: 0x00228F3B File Offset: 0x0022713B
		public override RectTransform RectTransform
		{
			get
			{
				return base.WindowTransform;
			}
		}

		// Token: 0x17002B12 RID: 11026
		// (get) Token: 0x06010447 RID: 66631 RVA: 0x00228F43 File Offset: 0x00227143
		public int Int32_0
		{
			get
			{
				return this.ragfairOfferSellHelperClass.OfferItemCount;
			}
		}

		// Token: 0x17002B13 RID: 11027
		// (get) Token: 0x06010448 RID: 66632 RVA: 0x00228F50 File Offset: 0x00227150
		public TimeSpan TimeSpan_0
		{
			get
			{
				return TimeSpan.FromHours((double)RagFairClass.Settings.offerDurationTimeInHour);
			}
		}

		// Token: 0x17002B14 RID: 11028
		// (get) Token: 0x06010449 RID: 66633 RVA: 0x0061F558 File Offset: 0x0061D758
		public GClass2335[] GClass2335_0
		{
			get
			{
				List<GClass2335> list = new List<GClass2335>();
				foreach (RequirementView requirementView in this.list_1)
				{
					HandoverRequirement requirement = requirementView.Requirement;
					if (requirement.IntCount != 0)
					{
						list.Add(new GClass2335
						{
							_tpl = requirement.TemplateId,
							count = (double)requirement.IntCount,
							onlyFunctional = requirement.OnlyFunctional
						});
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x17002B15 RID: 11029
		// (get) Token: 0x0601044A RID: 66634 RVA: 0x00228F62 File Offset: 0x00227162
		public double Double_0
		{
			get
			{
				if (this.bool_0)
				{
					return this.double_0 / (double)this.Int32_0;
				}
				return this.double_0;
			}
		}

		// Token: 0x0601044B RID: 66635 RVA: 0x0061F5F0 File Offset: 0x0061D7F0
		public override void Awake()
		{
			base.Awake();
			this._refreshButton.onClick.AddListener(new UnityAction(this.method_12));
			this._addOfferButton.OnClick.AddListener(new UnityAction(this.method_5));
			this._sellInOnePieceToggle.Bind(new Action<bool>(this.method_18));
			this._autoSelectSimilar.onValueChanged.AddListener(new UnityAction<bool>(this.method_13));
		}

		// Token: 0x0601044C RID: 66636 RVA: 0x0061F670 File Offset: 0x0061D870
		public GClass3834 Show(InventoryController inventoryController, CompoundItem[] lootItems, RagFairClass ragfair, HandbookClass handbook, ItemUiContext itemUiContext, WeaponPreviewPool weaponPreviewPool, Item itemToSelect = null)
		{
			GClass3834 result = base.Show();
			this.list_1.Clear();
			foreach (RequirementView requirementView in this._requirementViews)
			{
				if (GClass3130.IsValidRagfairCurrency(requirementView.CurrencyType))
				{
					this.list_1.Add(requirementView);
					if (requirementView.CurrencyType == ECurrencyType.RUB)
					{
						this.requirementView_0 = requirementView;
					}
				}
				else
				{
					requirementView.gameObject.SetActive(false);
				}
			}
			this.ShowGameObject(false);
			if (PlayerPrefs.HasKey("AddOfferWindowPosition"))
			{
				base.WindowTransform.position = JsonUtility.FromJson<Vector2>(PlayerPrefs.GetString("AddOfferWindowPosition"));
			}
			else
			{
				base.WindowTransform.SetInCenter();
			}
			base.CorrectPosition(default(MarginsStruct));
			this.float_2 = 4f;
			this.bool_1 = true;
			this._refreshButton.interactable = true;
			this._TweenAnimatedRefreshButton.Interactable = true;
			this._updatePricesTimerText.text = string.Empty;
			this.inventoryController_0 = inventoryController;
			this.inventoryController_0.RegisterView(this);
			this.ragFairClass = ragfair;
			this.handbookClass = handbook;
			this.itemUiContext_0 = itemUiContext;
			this.weaponPreviewPool_0 = weaponPreviewPool;
			this.weaponPreview_0 = this.weaponPreviewPool_0.GetWeaponPreview();
			if (this.weaponPreview_0 == null)
			{
				throw new Exception("Trying to operate with null weapon preview");
			}
			CompoundItem compoundItem = lootItems[0];
			this.ragfairOfferSellHelperClass = new RagfairOfferSellHelperClass(compoundItem.Grids[0], inventoryController);
			this.method_3();
			this.UpdateRagfairRating(this.ragFairClass.MyRating, this.ragFairClass.IsRatingGrowing);
			this.ragFairClass.OnMoneySpend += this.method_3;
			this.ragfairOfferSellHelperClass.OnItemSelectionChanged += this.method_15;
			this.ragfairOfferSellHelperClass.OnItemChanged += this.method_14;
			this.ragFairClass.OnRatingUpdated += this.UpdateRagfairRating;
			this.ragfairOfferSellHelperClass.AutoSelectSimilar = this._autoSelectSimilar.CurrentValue();
			this.UI.AddDisposable(this.ragFairClass.OnFilteredOffersCountChanged.Subscribe(new Action<EViewListType>(this._reputationPanel.UpdateMyOffersCount)));
			this.gclass3465_0 = this.ragfairOfferSellHelperClass.ItemContext;
			this.ragFairClass.OnNodePriceUpdated += this.method_17;
			this._myOffersCount.text = string.Format("ragfair/OFFER ADD".Localized(null), Array.Empty<object>());
			this._labels.Show(this.weaponPreview_0, true);
			this._pricesPanel.Show(this.ragFairClass);
			this._pricesPanel.OnPriceClick += this.method_2;
			this.UI.AddDisposable(new Action(this.method_19));
			this._gridView.Show(compoundItem.Grids[0], this.gclass3465_0, this.inventoryController_0, this.itemUiContext_0, null, false);
			using (List<RequirementView>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AddOfferWindow.Class3451 @class = new AddOfferWindow.Class3451();
					@class.addOfferWindow_0 = this;
					@class.requirementView = enumerator.Current;
					@class.requirementView.Show(this.handbookClass);
					@class.requirementView.OnQuantityChange += this.method_8;
					this.UI.AddDisposable(new Action(@class.method_0));
					this.UI.AddDisposable<RequirementView>(@class.requirementView);
				}
			}
			bool flag = this.ragfairOfferSellHelperClass.GetFirstAvailableItemOrNull() != null;
			this._noItemsText.text = (flag ? "Ragfair/No selected item".Localized(null) : "No available item".Localized(null));
			this.method_8();
			this.method_11(false);
			this.ragFairClass.RefreshItemPrices();
			if (itemToSelect != null)
			{
				this.ragfairOfferSellHelperClass.SelectItem(itemToSelect);
			}
			this._sortPanel.Show(this.inventoryController_0, this.inventoryController_0.Root);
			return result;
		}

		// Token: 0x0601044D RID: 66637 RVA: 0x00228F81 File Offset: 0x00227181
		public void method_2(float priceFloat)
		{
			this.requirementView_0.SetValue(priceFloat.ToString("F0"));
		}

		// Token: 0x0601044E RID: 66638 RVA: 0x00228F9A File Offset: 0x0022719A
		public void UpdateRagfairRating(float rating, bool isRatingGrowing)
		{
			this._reputationPanel.UpdateRagfairRating(rating, isRatingGrowing, this.ragFairClass);
		}

		// Token: 0x0601044F RID: 66639 RVA: 0x00228FAF File Offset: 0x002271AF
		public void method_3()
		{
			this._moneyPanel.Show(this.inventoryController_0.Inventory.Stash.Grid.Items);
		}

		// Token: 0x06010450 RID: 66640 RVA: 0x0061FA8C File Offset: 0x0061DC8C
		public AddOfferWindow.EAddOfferWarning method_4()
		{
			if (this._pricesPanel.Minimum > 0f && this.Double_0 * 2.0 <= (double)this._pricesPanel.Minimum && !this.list_2.Contains(AddOfferWindow.EAddOfferWarning.TooLittle))
			{
				this.list_2.Add(AddOfferWindow.EAddOfferWarning.TooLittle);
				return AddOfferWindow.EAddOfferWarning.TooLittle;
			}
			if (this._pricesPanel.Maximum > 0f && this.Double_0 >= (double)(this._pricesPanel.Maximum * 4f) && !this.list_2.Contains(AddOfferWindow.EAddOfferWarning.TooMuch))
			{
				this.list_2.Add(AddOfferWindow.EAddOfferWarning.TooMuch);
				return AddOfferWindow.EAddOfferWarning.TooMuch;
			}
			if (this.bool_0 && this.Int32_0 > 1 && !this.list_2.Contains(AddOfferWindow.EAddOfferWarning.Pack))
			{
				this.list_2.Add(AddOfferWindow.EAddOfferWarning.Pack);
				return AddOfferWindow.EAddOfferWarning.Pack;
			}
			return AddOfferWindow.EAddOfferWarning.None;
		}

		// Token: 0x06010451 RID: 66641 RVA: 0x0061FB5C File Offset: 0x0061DD5C
		public void method_5()
		{
			if (!this.ragfairOfferSellHelperClass.IsAllSelectedItemSame)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Offer Error".Localized(null), "ragfair/cantAddOfferWithDifferentItemsError", new Action(this.method_20));
				return;
			}
			IResult result = this.method_6();
			if (result.Failed)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Offer Error".Localized(null), result.Error, new Action(this.method_21));
				return;
			}
			AddOfferWindow.EAddOfferWarning eaddOfferWarning = this.method_4();
			if (eaddOfferWarning != AddOfferWindow.EAddOfferWarning.None)
			{
				this.itemUiContext_0.ShowMessageWindow(("ragfair/" + eaddOfferWarning.ToString() + "Warning").Localized(null), new Action(this.method_5), new Action(this.method_22), null, 0f, false, TextAlignmentOptions.Center);
				return;
			}
			AddOfferWindow.Class3452 @class = new AddOfferWindow.Class3452();
			@class.addOfferWindow_0 = this;
			Mathf.CeilToInt((float)FleaTaxCalculatorAbstractClass.CalculateTaxPrice(this.item_0, this.Int32_0, this.double_0, this.bool_0));
			GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys);
			@class.offerItemDict = new Dictionary<Item, ItemAddress>();
			foreach (Item item in this.ragfairOfferSellHelperClass.SelectedItems)
			{
				item.Parent.RaiseRemoveEvent(item, CommandStatus.Begin, this.inventoryController_0);
				@class.offerItemDict.Add(item, item.Parent);
			}
			this.ragFairClass.AddOffer(this.bool_0 && this.Int32_0 > 1, this.ragfairOfferSellHelperClass.SelectedItemsIds, this.GClass2335_0, new Action(@class.method_0));
			this.Close();
		}

		// Token: 0x06010452 RID: 66642 RVA: 0x0061FD40 File Offset: 0x0061DF40
		public IResult method_6()
		{
			AddOfferWindow.Class3453 @class = new AddOfferWindow.Class3453();
			Item selectedItem = this.ragfairOfferSellHelperClass.SelectedItem;
			@class.template = selectedItem.Template;
			MongoID id = @class.template._id;
			GClass1794[] itemRestrictions = Singleton<BackendConfigSettingsClass>.Instance.RagFair.ItemRestrictions;
			while (@class.template != null)
			{
				IEnumerable<GClass1794> source = itemRestrictions;
				Func<GClass1794, bool> predicate;
				if ((predicate = @class.func_0) == null)
				{
					predicate = (@class.func_0 = new Func<GClass1794, bool>(@class.method_0));
				}
				GClass1794 gclass = source.FirstOrDefault(predicate);
				if (gclass != null)
				{
					return this.method_7(id, gclass);
				}
				@class.template = @class.template.Parent;
			}
			return new SuccessfulResult();
		}

		// Token: 0x06010453 RID: 66643 RVA: 0x0061FDE0 File Offset: 0x0061DFE0
		public IResult method_7(MongoID templateId, GClass1794 restriction)
		{
			FailedResult result = new FailedResult(string.Format("ragfair/restrictionLimits{0}{1}{2}".Localized(null), this.item_0.LocalizedName(), restriction.MaxFlea, restriction.MaxFleaStacked), 0);
			int offerItemCount = this.ragfairOfferSellHelperClass.OfferItemCount;
			if (restriction.MaxFleaStacked >= 0 && offerItemCount > restriction.MaxFleaStacked)
			{
				return result;
			}
			int num = offerItemCount;
			foreach (Offer offer in this.ragFairClass.MyOffersFiltered)
			{
				if (offer.Item.TemplateId == templateId || offer.Item.Template.IsChildOf(templateId))
				{
					num += offer.TotalItemCount;
				}
			}
			if (restriction.MaxFlea >= 0 && num > restriction.MaxFlea)
			{
				return result;
			}
			return new SuccessfulResult();
		}

		// Token: 0x06010454 RID: 66644 RVA: 0x0061FED8 File Offset: 0x0061E0D8
		public static void smethod_0(InventoryController inventoryController, int taxPrice, int rubAmountBefore)
		{
			int num = GClass3373.GetMoneySums(inventoryController.Inventory.Stash.Grid.ContainedItems.Keys)[ECurrencyType.RUB];
			int num2 = rubAmountBefore - taxPrice;
			Debug.Log(string.Format("Tax price correct: {0}", taxPrice));
			if (num == num2)
			{
				return;
			}
			int num3 = rubAmountBefore - num;
			Debug.LogError(string.Format("Calculated tax {0} real (backend tax) {1}", taxPrice, num3));
			ItemUiContext.Instance.ShowMessageWindow(string.Format("Calculated tax {0} real (backend tax) {1}".Localized(null), taxPrice, num3), new Action(AddOfferWindow.Class3450.class3450_0.method_0), null, null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x06010455 RID: 66645 RVA: 0x0061FF9C File Offset: 0x0061E19C
		public void method_8()
		{
			if (this.item_0 == null)
			{
				return;
			}
			double num = 0.0;
			foreach (RequirementView requirementView in this.list_1)
			{
				if (requirementView.Node != null)
				{
					num += (double)requirementView.Node.Data.Price * requirementView.Requirement.PreciseCount;
				}
			}
			this.double_0 = num;
			this.double_0 = Math.Ceiling(this.double_0);
			this._estimatedRequirementsPrice.text = "(EST. ₽ " + this.double_0.FormatSeparate(" ") + ")";
			EntityNodeClass entityNodeClass = this.handbookClass.StructuredItems[this.item_0.TemplateId];
			if (entityNodeClass == null)
			{
				return;
			}
			double num2 = FleaTaxCalculatorAbstractClass.CalculateTaxPrice(this.item_0, this.Int32_0, this.double_0, this.bool_0);
			this._categoryLabel.text = string.Join(" > ", entityNodeClass.Category.Select(new Func<string, string>(AddOfferWindow.Class3450.class3450_0.method_1)).ToArray<string>());
			this._taxPrice.text = num2.FormatSeparate(" ") + " ₽";
			this._selectedCountLabel.SetText("x" + this.Int32_0.FormatSeparate(" "), true);
			int num3 = (this.ragfairOfferSellHelperClass.SelectedItem == null) ? 0 : ((this.ragfairOfferSellHelperClass.SelectedItem is AmmoItemClass) ? (this.Int32_0 / 120) : (this.Int32_0 - 1));
			TimeSpan timeSpan = this.TimeSpan_0.MultiplyByPercent(25 * num3);
			this._durationLabel.text = timeSpan.RagfairDateFormatLong();
			Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys);
			bool flag = num2 <= (double)moneySums[ECurrencyType.RUB];
			InteractableElement addOfferButton = this._addOfferButton;
			bool interactable;
			if (flag && num2 > 0.0)
			{
				interactable = this.list_1.Any(new Func<RequirementView, bool>(AddOfferWindow.Class3450.class3450_0.method_2));
			}
			else
			{
				interactable = false;
			}
			addOfferButton.Interactable = interactable;
			this._sellInOnePieceGroup.SetUnlockStatus(this.Int32_0 > 1, true);
		}

		// Token: 0x06010456 RID: 66646 RVA: 0x00228FD6 File Offset: 0x002271D6
		public void method_9(bool value)
		{
			this.bool_0 = value;
			this._perItemLabel.text = (value ? "ragfair/(per all items)" : "ragfair/(per one item)").Localized(null);
		}

		// Token: 0x06010457 RID: 66647 RVA: 0x00620228 File Offset: 0x0061E428
		public void OnItemAdded(GEventArgs2 args)
		{
			if (this.item_0 == null)
			{
				return;
			}
			if (args.Status == CommandStatus.Succeed)
			{
				GClass3391 gclass = args.To as GClass3391;
				if (gclass != null)
				{
					if (args.To.Container.ParentItem == this.item_0 || args.To.Container.Items.Contains(this.item_0))
					{
						this.method_8();
					}
					if (this.list_3 != null && this.list_3.Contains(gclass.Slot))
					{
						this.method_16(this.item_0);
					}
					return;
				}
			}
		}

		// Token: 0x06010458 RID: 66648 RVA: 0x006202BC File Offset: 0x0061E4BC
		public void OnItemRemoved(GEventArgs3 args)
		{
			if (this.item_0 == null)
			{
				return;
			}
			if (args.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (args.From.Container.ParentItem == this.item_0 || args.From.Container.Items.Contains(this.item_0))
			{
				this.method_8();
			}
			GClass3391 gclass = args.From as GClass3391;
			if (gclass != null && this.list_3 != null && this.list_3.Contains(gclass.Slot))
			{
				this.method_16(this.item_0);
			}
		}

		// Token: 0x06010459 RID: 66649 RVA: 0x00620350 File Offset: 0x0061E550
		public void method_10()
		{
			bool hasItemForRagfairSale;
			if (!(hasItemForRagfairSale = this.ragfairOfferSellHelperClass.TrySelectFirstAvailableItem()))
			{
				this.method_8();
			}
			this.method_11(hasItemForRagfairSale);
		}

		// Token: 0x0601045A RID: 66650 RVA: 0x00228FFF File Offset: 0x002271FF
		public void method_11(bool hasItemForRagfairSale)
		{
			this._noOfferPanel.SetActive(!hasItemForRagfairSale);
			this._selectedItemPanel.SetActive(hasItemForRagfairSale);
		}

		// Token: 0x0601045B RID: 66651 RVA: 0x0062037C File Offset: 0x0061E57C
		public void Update()
		{
			if (this.bool_1)
			{
				return;
			}
			this.float_2 += Time.deltaTime;
			this._updatePricesTimerText.text = TimeSpan.FromSeconds((double)(4f - this.float_2)).EftArenaTransferFormat();
			if (this.float_2 < 3f)
			{
				return;
			}
			this.bool_1 = true;
			this._refreshButton.interactable = true;
			this._TweenAnimatedRefreshButton.Interactable = true;
			this._updatePricesTimerText.text = string.Empty;
		}

		// Token: 0x0601045C RID: 66652 RVA: 0x00620404 File Offset: 0x0061E604
		public void method_12()
		{
			if (!this.bool_1)
			{
				return;
			}
			this.float_2 = 0f;
			this.bool_1 = false;
			this._refreshButton.interactable = false;
			this._TweenAnimatedRefreshButton.Interactable = false;
			if (this.item_0 != null)
			{
				this._pricesPanel.UpdatePrices(this.item_0.TemplateId);
			}
		}

		// Token: 0x0601045D RID: 66653 RVA: 0x0022901C File Offset: 0x0022721C
		public void method_13(bool value)
		{
			this.ragfairOfferSellHelperClass.AutoSelectSimilar = value;
		}

		// Token: 0x0601045E RID: 66654 RVA: 0x0022902A File Offset: 0x0022722A
		public void method_14(Item item)
		{
			if (this.ragfairOfferSellHelperClass.SelectedItem == null)
			{
				this.method_10();
			}
		}

		// Token: 0x0601045F RID: 66655 RVA: 0x00620468 File Offset: 0x0061E668
		public void method_15(Item item, bool selected)
		{
			Item selectedItem = this.ragfairOfferSellHelperClass.SelectedItem;
			bool hasItemForRagfairSale = selectedItem != null;
			this.method_11(hasItemForRagfairSale);
			if (item is MoneyItemClass)
			{
				this._sellInOnePieceToggle.isOn = true;
			}
			else if (this.Int32_0 <= 1)
			{
				this._sellInOnePieceToggle.isOn = false;
			}
			CompoundItem compoundItem = item as CompoundItem;
			this.list_3 = ((compoundItem != null) ? compoundItem.AllSlots.ToList<Slot>() : new List<Slot>());
			if (!selected)
			{
				this.item_0 = selectedItem;
				this.method_8();
				return;
			}
			if (this.item_0 == null || item.TemplateId != this.item_0.TemplateId)
			{
				this.weaponPreview_0.Hide();
				this._labels.method_0(item.Name.Localized(null));
				this.method_16(item);
				this._pricesPanel.UpdatePrices(item.TemplateId);
			}
			if (item.CanBeRagfairForbidden && this.item_0 != null && item.TemplateId != this.item_0.TemplateId)
			{
				for (int i = this.list_1.Count - 1; i >= 0; i--)
				{
					RequirementView requirementView = this.list_1[i];
					if (requirementView.Requirement != null && !(requirementView.Requirement.Item.TemplateId != item.TemplateId))
					{
						requirementView.ResetRequirementInformation();
					}
				}
			}
			this.item_0 = selectedItem;
			this.method_8();
		}

		// Token: 0x06010460 RID: 66656 RVA: 0x006205D4 File Offset: 0x0061E7D4
		public void method_16(Item item)
		{
			this.weaponPreview_0.SetupItemPreview(item, new Action(this.method_23), new Action(this.method_24), new Callback(this.method_25), true, null, true);
		}

		// Token: 0x06010461 RID: 66657 RVA: 0x0022903F File Offset: 0x0022723F
		public void method_17(Dictionary<string, float> dictionary)
		{
			if (this.item_0 == null)
			{
				return;
			}
			if (dictionary.ContainsKey(this.item_0.TemplateId))
			{
				this.method_8();
			}
		}

		// Token: 0x06010462 RID: 66658 RVA: 0x0062061C File Offset: 0x0061E81C
		public override void Close()
		{
			if (this.ragfairOfferSellHelperClass != null)
			{
				this.ragfairOfferSellHelperClass.OnItemSelectionChanged -= this.method_15;
				this.ragfairOfferSellHelperClass.OnItemChanged -= this.method_14;
				this.ragFairClass.OnMoneySpend -= this.method_3;
				this.ragFairClass.OnRatingUpdated -= this.UpdateRagfairRating;
				GClass3465 gclass = this.gclass3465_0;
				if (gclass != null)
				{
					gclass.CloseDependentWindows();
				}
				this.ragfairOfferSellHelperClass.ClearSelectedList();
				this.ragfairOfferSellHelperClass.Dispose();
				this.ragfairOfferSellHelperClass = null;
			}
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
				this.weaponPreviewPool_0.ReturnToPool(this.weaponPreview_0);
				this.weaponPreview_0 = null;
			}
			this.ragFairClass.OnNodePriceUpdated -= this.method_17;
			this.inventoryController_0.UnregisterView(this);
			this._cameraImage.InitCamera(null);
			this._gridView.Close();
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
			}
			this.list_2.Clear();
			this.item_0 = null;
			Vector3 position = base.WindowTransform.position;
			position.x = (float)((int)position.x);
			position.y = (float)((int)position.y);
			PlayerPrefs.SetString("AddOfferWindowPosition", JsonUtility.ToJson(position));
			base.Close();
		}

		// Token: 0x06010464 RID: 66660 RVA: 0x00229092 File Offset: 0x00227292
		[CompilerGenerated]
		public void method_18(bool arg)
		{
			this.method_9(arg);
			this.method_8();
		}

		// Token: 0x06010465 RID: 66661 RVA: 0x002290A1 File Offset: 0x002272A1
		[CompilerGenerated]
		public void method_19()
		{
			this._pricesPanel.OnPriceClick -= this.method_2;
		}

		// Token: 0x06010466 RID: 66662 RVA: 0x002290BA File Offset: 0x002272BA
		[CompilerGenerated]
		public void method_20()
		{
			this.ragfairOfferSellHelperClass.ClearSelectedList();
		}

		// Token: 0x06010467 RID: 66663 RVA: 0x002290C7 File Offset: 0x002272C7
		[CompilerGenerated]
		public void method_21()
		{
			this.ragfairOfferSellHelperClass.ClearSelectedList();
		}

		// Token: 0x06010468 RID: 66664 RVA: 0x002290D4 File Offset: 0x002272D4
		[CompilerGenerated]
		public void method_22()
		{
			this.list_2.Clear();
		}

		// Token: 0x06010469 RID: 66665 RVA: 0x002290E1 File Offset: 0x002272E1
		[CompilerGenerated]
		public void method_23()
		{
			this._loader.SetActive(true);
		}

		// Token: 0x0601046A RID: 66666 RVA: 0x002290EF File Offset: 0x002272EF
		[CompilerGenerated]
		public void method_24()
		{
			this._loader.SetActive(false);
		}

		// Token: 0x0601046B RID: 66667 RVA: 0x002290FD File Offset: 0x002272FD
		[CompilerGenerated]
		public void method_25(IResult arg)
		{
			this._cameraImage.InitCamera(this.weaponPreview_0.WeaponPreviewCamera);
		}

		// Token: 0x0400C7FE RID: 51198
		private const int int_0 = 1;

		// Token: 0x0400C7FF RID: 51199
		private const int int_1 = 3;

		// Token: 0x0400C800 RID: 51200
		private const float float_0 = 2f;

		// Token: 0x0400C801 RID: 51201
		private const float float_1 = 4f;

		// Token: 0x0400C802 RID: 51202
		private const string string_0 = "Ragfair/No selected item";

		// Token: 0x0400C803 RID: 51203
		private const string string_1 = "No available item";

		// Token: 0x0400C804 RID: 51204
		[SerializeField]
		private DefaultUIButton _autoButton;

		// Token: 0x0400C805 RID: 51205
		[SerializeField]
		private ItemInfoWindowLabels _labels;

		// Token: 0x0400C806 RID: 51206
		[SerializeField]
		private Button _refreshButton;

		// Token: 0x0400C807 RID: 51207
		[SerializeField]
		private TweenAnimatedButton _TweenAnimatedRefreshButton;

		// Token: 0x0400C808 RID: 51208
		[SerializeField]
		private CameraImage _cameraImage;

		// Token: 0x0400C809 RID: 51209
		[SerializeField]
		private DefaultUIButton _addOfferButton;

		// Token: 0x0400C80A RID: 51210
		[SerializeField]
		private TextMeshProUGUI _selectedCountLabel;

		// Token: 0x0400C80B RID: 51211
		[SerializeField]
		private TextMeshProUGUI _categoryLabel;

		// Token: 0x0400C80C RID: 51212
		[SerializeField]
		private TextMeshProUGUI _myOffersCount;

		// Token: 0x0400C80D RID: 51213
		[SerializeField]
		private TextMeshProUGUI _durationLabel;

		// Token: 0x0400C80E RID: 51214
		[SerializeField]
		private GridView _gridView;

		// Token: 0x0400C80F RID: 51215
		[SerializeField]
		private ItemMarketPricesPanel _pricesPanel;

		// Token: 0x0400C810 RID: 51216
		[SerializeField]
		private TextMeshProUGUI _estimatedRequirementsPrice;

		// Token: 0x0400C811 RID: 51217
		[SerializeField]
		private TextMeshProUGUI _taxPrice;

		// Token: 0x0400C812 RID: 51218
		[SerializeField]
		private TextMeshProUGUI _perItemLabel;

		// Token: 0x0400C813 RID: 51219
		[SerializeField]
		private UpdatableToggle _autoSelectSimilar;

		// Token: 0x0400C814 RID: 51220
		[SerializeField]
		private UpdatableToggle _sellInOnePieceToggle;

		// Token: 0x0400C815 RID: 51221
		[SerializeField]
		private CanvasGroup _sellInOnePieceGroup;

		// Token: 0x0400C816 RID: 51222
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C817 RID: 51223
		[SerializeField]
		private GameObject _selectedItemPanel;

		// Token: 0x0400C818 RID: 51224
		[SerializeField]
		private GameObject _noOfferPanel;

		// Token: 0x0400C819 RID: 51225
		[SerializeField]
		private TextMeshProUGUI _noItemsText;

		// Token: 0x0400C81A RID: 51226
		[SerializeField]
		private RequirementView[] _requirementViews;

		// Token: 0x0400C81B RID: 51227
		[SerializeField]
		private DisplayMoneyPanel _moneyPanel;

		// Token: 0x0400C81C RID: 51228
		[SerializeField]
		private RagfairReputationPanel _reputationPanel;

		// Token: 0x0400C81D RID: 51229
		[SerializeField]
		private GridSortPanel _sortPanel;

		// Token: 0x0400C81E RID: 51230
		[SerializeField]
		private TextMeshProUGUI _updatePricesTimerText;

		// Token: 0x0400C81F RID: 51231
		private readonly List<RequirementView> list_1 = new List<RequirementView>(4);

		// Token: 0x0400C820 RID: 51232
		private RequirementView requirementView_0;

		// Token: 0x0400C821 RID: 51233
		private readonly List<AddOfferWindow.EAddOfferWarning> list_2 = new List<AddOfferWindow.EAddOfferWarning>();

		// Token: 0x0400C822 RID: 51234
		private InventoryController inventoryController_0;

		// Token: 0x0400C823 RID: 51235
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C824 RID: 51236
		private HandbookClass handbookClass;

		// Token: 0x0400C825 RID: 51237
		private RagFairClass ragFairClass;

		// Token: 0x0400C826 RID: 51238
		private Item item_0;

		// Token: 0x0400C827 RID: 51239
		private bool bool_0;

		// Token: 0x0400C828 RID: 51240
		private bool bool_1;

		// Token: 0x0400C829 RID: 51241
		private float float_2;

		// Token: 0x0400C82A RID: 51242
		private double double_0;

		// Token: 0x0400C82B RID: 51243
		private List<Slot> list_3 = new List<Slot>();

		// Token: 0x0400C82C RID: 51244
		private WeaponPreviewPool weaponPreviewPool_0;

		// Token: 0x0400C82D RID: 51245
		private WeaponPreview weaponPreview_0;

		// Token: 0x0400C82E RID: 51246
		private GClass3465 gclass3465_0;

		// Token: 0x0400C82F RID: 51247
		private RagfairOfferSellHelperClass ragfairOfferSellHelperClass;

		// Token: 0x020037F6 RID: 14326
		public enum EAddOfferWarning
		{
			// Token: 0x04012250 RID: 74320
			TooLittle,
			// Token: 0x04012251 RID: 74321
			TooMuch,
			// Token: 0x04012252 RID: 74322
			Pack,
			// Token: 0x04012253 RID: 74323
			None
		}

		// Token: 0x020037F7 RID: 14327
		[CompilerGenerated]
		[Serializable]
		public class Class3450
		{
			// Token: 0x06015673 RID: 87667 RVA: 0x00260E08 File Offset: 0x0025F008
			public void method_0()
			{
			}

			// Token: 0x06015674 RID: 87668 RVA: 0x00260E0A File Offset: 0x0025F00A
			public string method_1(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06015675 RID: 87669 RVA: 0x00260E13 File Offset: 0x0025F013
			public bool method_2(RequirementView x)
			{
				return x.Requirement != null;
			}

			// Token: 0x04012254 RID: 74324
			public static readonly AddOfferWindow.Class3450 class3450_0 = new AddOfferWindow.Class3450();

			// Token: 0x04012255 RID: 74325
			public static Action action_0;

			// Token: 0x04012256 RID: 74326
			public static Func<string, string> func_0;

			// Token: 0x04012257 RID: 74327
			public static Func<RequirementView, bool> func_1;
		}

		// Token: 0x020037F8 RID: 14328
		[CompilerGenerated]
		public class Class3451
		{
			// Token: 0x06015677 RID: 87671 RVA: 0x00260E26 File Offset: 0x0025F026
			public void method_0()
			{
				this.requirementView.OnQuantityChange -= this.addOfferWindow_0.method_8;
			}

			// Token: 0x04012258 RID: 74328
			public RequirementView requirementView;

			// Token: 0x04012259 RID: 74329
			public AddOfferWindow addOfferWindow_0;
		}

		// Token: 0x020037F9 RID: 14329
		[CompilerGenerated]
		public class Class3452
		{
			// Token: 0x06015679 RID: 87673 RVA: 0x007149A0 File Offset: 0x00712BA0
			public void method_0()
			{
				foreach (KeyValuePair<Item, ItemAddress> keyValuePair in this.offerItemDict)
				{
					Item item;
					ItemAddress itemAddress;
					keyValuePair.Deconstruct(out item, out itemAddress);
					Item item2 = item;
					ItemAddress itemAddress2 = itemAddress;
					itemAddress2.RaiseRemoveEvent(item2, itemAddress2.Equals(item2.CurrentAddress) ? CommandStatus.Failed : CommandStatus.Succeed, this.addOfferWindow_0.inventoryController_0);
				}
			}

			// Token: 0x0401225A RID: 74330
			public Dictionary<Item, ItemAddress> offerItemDict;

			// Token: 0x0401225B RID: 74331
			public AddOfferWindow addOfferWindow_0;
		}

		// Token: 0x020037FA RID: 14330
		[CompilerGenerated]
		public class Class3453
		{
			// Token: 0x0601567B RID: 87675 RVA: 0x00260E54 File Offset: 0x0025F054
			public bool method_0(GClass1794 x)
			{
				return x.TemplateId == this.template._id;
			}

			// Token: 0x0401225C RID: 74332
			public ItemTemplate template;

			// Token: 0x0401225D RID: 74333
			public Func<GClass1794, bool> func_0;
		}
	}
}
