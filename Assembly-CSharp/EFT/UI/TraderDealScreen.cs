using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F18 RID: 7960
	public class TraderDealScreen : UIInputNode
	{
		// Token: 0x140003FC RID: 1020
		// (add) Token: 0x0600F4F4 RID: 62708 RVA: 0x005E6348 File Offset: 0x005E4548
		// (remove) Token: 0x0600F4F5 RID: 62709 RVA: 0x005E6380 File Offset: 0x005E4580
		public event Action<ETradeMode> OnTradingModeChanged
		{
			[CompilerGenerated]
			add
			{
				Action<ETradeMode> action = this.action_0;
				Action<ETradeMode> action2;
				do
				{
					action2 = action;
					Action<ETradeMode> value2 = (Action<ETradeMode>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ETradeMode>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ETradeMode> action = this.action_0;
				Action<ETradeMode> action2;
				do
				{
					action2 = action;
					Action<ETradeMode> value2 = (Action<ETradeMode>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ETradeMode>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700292F RID: 10543
		// (get) Token: 0x0600F4F6 RID: 62710 RVA: 0x0021CE4A File Offset: 0x0021B04A
		public bool Boolean_0
		{
			get
			{
				return this.gclass3809_0.SelectedLevel == 0;
			}
		}

		// Token: 0x17002930 RID: 10544
		// (get) Token: 0x0600F4F7 RID: 62711 RVA: 0x0021CE5A File Offset: 0x0021B05A
		// (set) Token: 0x0600F4F8 RID: 62712 RVA: 0x0021CE62 File Offset: 0x0021B062
		public ETradeMode ETradeMode_0
		{
			get
			{
				return this.etradeMode_0;
			}
			set
			{
				if (this.etradeMode_0 == value)
				{
					return;
				}
				this.etradeMode_0 = value;
				Action<ETradeMode> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.etradeMode_0);
			}
		}

		// Token: 0x0600F4F9 RID: 62713 RVA: 0x005E63B8 File Offset: 0x005E45B8
		public void Awake()
		{
			this._dealButton.OnClick.AddListener(new UnityAction(this.method_0));
			this._updateAssort.OnClick.AddListener(new UnityAction(this.method_3));
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._buyTab,
				this._sellTab
			}, this._buyTab, true);
		}

		// Token: 0x0600F4FA RID: 62714 RVA: 0x005E6428 File Offset: 0x005E4628
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.PageUp))
			{
				this._traderScroll.normalizedPosition = Vector2.up;
			}
			if (Input.GetKeyDown(KeyCode.PageDown))
			{
				this._traderScroll.normalizedPosition = Vector2.zero;
			}
			if (Input.GetKeyDown(KeyCode.Space) && this._dealButton.Interactable)
			{
				this.method_0();
			}
		}

		// Token: 0x0600F4FB RID: 62715 RVA: 0x005E648C File Offset: 0x005E468C
		public void Show(TraderClass trader, Profile profile, InventoryController stashController, ETradeMode mode, ItemUiContext itemUiContext, AbstractQuestControllerClass questController, IEnumerable<TraderClass> traders)
		{
			TraderDealScreen.Class3120 @class = new TraderDealScreen.Class3120();
			@class.profile = profile;
			@class.traderDealScreen_0 = this;
			this.ShowGameObject(false);
			this.traderClass_1 = trader;
			this.ETradeMode_0 = mode;
			this.inventoryController_0 = stashController;
			this.stashItemClass = stashController.Inventory.Stash;
			this.itemUiContext_0 = itemUiContext;
			this.abstractQuestControllerClass = questController;
			this.gclass937_0 = new GClass937(stashController, traders);
			Tab[] array = this._levelTabs;
			Tab[] array2 = GClass3809.GClass3810.SelectTabs(array, this._allItemsTab, this._eliteLevelTab, trader.Info.MaxLoyaltyLevel);
			this.gclass3809_0 = new GClass3809(array2, this._allItemsTab, false);
			this.gclass3809_0.Reset();
			TraderDealScreen.Class3067 controller = new TraderDealScreen.Class3067(this);
			array = array2;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Init(controller);
			}
			this.gclass3808_0.TryHide();
			this._buyTab.Init(new TraderDealScreen.Class3066(ETradeMode.Purchase, this));
			this._sellTab.Init(new TraderDealScreen.Class3066(ETradeMode.Sale, this));
			if (this.ETradeMode_0 == ETradeMode.Purchase)
			{
				this.gclass3808_0.Show(this._buyTab, false);
			}
			else if (this.ETradeMode_0 == ETradeMode.Sale)
			{
				this.gclass3808_0.Show(this._sellTab, false);
			}
			@class.profile.OnTraderLoyaltyChanged += this.method_13;
			this.UI.AddDisposable(new Action(@class.method_0));
			this._dealButton.Interactable = false;
			TMP_Text[] equivalentSumValue = this._equivalentSumValue;
			for (int i = 0; i < equivalentSumValue.Length; i++)
			{
				equivalentSumValue[i].gameObject.SetActive(false);
			}
			if (this.traderClass_1.CurrentAssortment == null)
			{
				this.UI.SubscribeEvent(this.traderClass_1.AssortmentChanged, new Action(this.method_9));
				this.method_21();
				FilterTab[] levelTabs = this._levelTabs;
				for (int i = 0; i < levelTabs.Length; i++)
				{
					levelTabs[i].vmethod_0(false);
				}
				this._buyTab.vmethod_0(false);
				this._sellTab.vmethod_0(false);
			}
			else
			{
				this.method_9();
				this.method_14();
			}
			this.UI.BindEvent(this.traderClass_1.AssortmentLoadingChanged, new Action(@class.method_1));
			if (trader != this.traderClass)
			{
				this.traderClass = trader;
				this.method_6(true, false);
			}
			this.traderClass_1.Info.OnLoyaltyChanged += this.method_14;
			this.abstractQuestControllerClass.OnTraderAssortmentChanged += this.method_3;
			this._traderGridView.OnFilterChanged += this.method_22;
			this.UI.AddDisposable(new Action(@class.method_2));
		}

		// Token: 0x0600F4FC RID: 62716 RVA: 0x0021CE8B File Offset: 0x0021B08B
		public void method_0()
		{
			this.method_1().HandleExceptions();
		}

		// Token: 0x0600F4FD RID: 62717 RVA: 0x005E674C File Offset: 0x005E494C
		public Task method_1()
		{
			TraderDealScreen.Struct1143 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.traderDealScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TraderDealScreen.Struct1143>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F4FE RID: 62718 RVA: 0x005E6790 File Offset: 0x005E4990
		public void method_2(Item item)
		{
			if (!GClass2067.IsNotificationsEnableInMenu())
			{
				return;
			}
			EWishlistGroup groupType;
			if (this.itemUiContext_0.WishlistManager.IsInWishlist(item.TemplateId, true, out groupType) && this.inventoryController_0.Examined(item))
			{
				NotificationManagerClass.DisplayNotification(new GClass2539(item, groupType));
				return;
			}
		}

		// Token: 0x0600F4FF RID: 62719 RVA: 0x0021CE98 File Offset: 0x0021B098
		public void method_3()
		{
			this.method_4().HandleExceptions();
		}

		// Token: 0x0600F500 RID: 62720 RVA: 0x005E67DC File Offset: 0x005E49DC
		public Task method_4()
		{
			TraderDealScreen.Struct1144 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.traderDealScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TraderDealScreen.Struct1144>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F501 RID: 62721 RVA: 0x0021CEA5 File Offset: 0x0021B0A5
		public void method_5(ETradeMode tradeMode)
		{
			if (this.traderClass_1.CurrentAssortment == null)
			{
				return;
			}
			this.ETradeMode_0 = tradeMode;
			this._dealButton.Interactable = false;
			this.method_12();
		}

		// Token: 0x0600F502 RID: 62722 RVA: 0x005E6820 File Offset: 0x005E4A20
		public void method_6(bool force, bool raiseEvents)
		{
			if (force)
			{
				this.int_1 = -1;
				this._traderGridView.Close();
			}
			IReadOnlyCollection<Item> items;
			if (this.method_7(out items))
			{
				if (this._traderGridView.gameObject.activeSelf)
				{
					this._traderGridView.Close();
				}
				this._traderGridView.Show(items, new GClass3460(this.stashItemClass, this.ETradeMode_0, ETradingSide.Trader), this.traderClass_1.CurrentAssortment, this.inventoryController_0, this.itemUiContext_0, raiseEvents);
			}
			if (this.method_8())
			{
				if (this._stashGridView.gameObject.activeSelf)
				{
					this._stashGridView.Close();
					this._stashPanel.Close();
				}
				GClass3460 gclass = new GClass3460(this.stashItemClass, ETradeMode.Sale, ETradingSide.Player);
				this._stashPanel.Show(this.stashItemClass, this.inventoryController_0, gclass, false, null, SimpleStashPanel.EStashSearchAvailability.StashOnly, null, ItemsPanel.EItemsTab.Gear);
				this._stashGridView.Show(this.stashItemClass.Grid, gclass, this.traderClass_1.CurrentAssortment, this.inventoryController_0, this.itemUiContext_0);
			}
		}

		// Token: 0x0600F503 RID: 62723 RVA: 0x005E692C File Offset: 0x005E4B2C
		public bool method_7(out IReadOnlyCollection<Item> prepared)
		{
			prepared = null;
			if (this.traderClass_1.CurrentAssortment == null)
			{
				return false;
			}
			if (this.traderClass_1.AssortmentLoading)
			{
				return false;
			}
			prepared = this.method_16();
			int num = TraderDealScreen.smethod_1(prepared, true);
			if (num == this.int_1)
			{
				return false;
			}
			this.int_1 = num;
			return true;
		}

		// Token: 0x0600F504 RID: 62724 RVA: 0x005E6980 File Offset: 0x005E4B80
		public bool method_8()
		{
			if (this.traderClass_1.CurrentAssortment == null)
			{
				return false;
			}
			if (!this._stashGridView.gameObject.activeSelf)
			{
				return true;
			}
			int hashCode = this.traderClass_1.GetHashCode();
			if (hashCode == this.int_2)
			{
				return false;
			}
			this.int_2 = hashCode;
			return true;
		}

		// Token: 0x0600F505 RID: 62725 RVA: 0x005E69D0 File Offset: 0x005E4BD0
		public void method_9()
		{
			this.method_13(this.traderClass_1.Info);
			this.method_12();
			this.UI.BindEvent(this.traderClass_1.CurrentAssortment.AssortmentUpdated, new Action(this.method_10));
			this.UI.BindEvent(this.traderClass_1.CurrentAssortment.PreparedSumChanged, new Action(this.method_17));
			this.UI.BindEvent(this.traderClass_1.CurrentAssortment.QuantityChanged, new Action(this.method_17));
			this.UI.SubscribeEvent(this.traderClass_1.CurrentAssortment.SelectedItemChanged, new Action(this.method_17));
			this.UI.SubscribeEvent(this.traderClass_1.CurrentAssortment.ValidityChanged, new Action(this.method_19));
			this.UI.SubscribeEvent(this.traderClass_1.CurrentAssortment.TransactionChanged, new Action(this.method_19));
			this._barterSchemePanel.OnAutoFillChanged += this.method_19;
			this.UI.AddDisposable(new Action(this.method_23));
		}

		// Token: 0x0600F506 RID: 62726 RVA: 0x0021CECE File Offset: 0x0021B0CE
		public void method_10()
		{
			this.method_19();
			this.method_15(false);
		}

		// Token: 0x0600F507 RID: 62727 RVA: 0x0021CEDD File Offset: 0x0021B0DD
		public void method_11(bool active)
		{
			this._traderGridLoader.SetActive(active);
			this._userGridLoader.SetActive(active);
		}

		// Token: 0x0600F508 RID: 62728 RVA: 0x005E6B0C File Offset: 0x005E4D0C
		public void method_12()
		{
			if (this.ETradeMode_0 == ETradeMode.Purchase)
			{
				this._tradingTable.Close();
				this._barterSchemePanel.Show(this.traderClass_1.CurrentAssortment, this.inventoryController_0, this.stashItemClass.Grid, this.gclass937_0);
			}
			else
			{
				this._barterSchemePanel.Close();
				this._tradingTable.Show(this.traderClass_1.CurrentAssortment, this.inventoryController_0, this.itemUiContext_0);
			}
			this.method_6(false, false);
			this._buyTab.vmethod_0(true);
			this._sellTab.vmethod_0(true);
		}

		// Token: 0x0600F509 RID: 62729 RVA: 0x0021CEF7 File Offset: 0x0021B0F7
		public void method_13(Profile.TraderInfo traderInfo)
		{
			if (traderInfo.Id != this.traderClass_1.Settings.Id)
			{
				return;
			}
			this.method_14();
			if (!this.traderClass_1.AssortmentLoading)
			{
				this.method_15(true);
			}
		}

		// Token: 0x0600F50A RID: 62730 RVA: 0x005E6BA8 File Offset: 0x005E4DA8
		public void method_14()
		{
			this.gclass3809_0.Reset();
			int num = this.gclass3809_0.SelectedLevel;
			if (num > this.traderClass_1.Info.LoyaltyLevel)
			{
				num = 0;
			}
			this.gclass3809_0.Show(num, false);
			this.gclass3809_0.UpdateInteractableTabs(this.traderClass_1.Info.LoyaltyLevel);
		}

		// Token: 0x0600F50B RID: 62731 RVA: 0x0021CF31 File Offset: 0x0021B131
		public void method_15(bool raiseEvents)
		{
			if (this.traderClass_1.CurrentAssortment == null)
			{
				return;
			}
			this.method_6(false, raiseEvents);
		}

		// Token: 0x0600F50C RID: 62732 RVA: 0x005E6C0C File Offset: 0x005E4E0C
		public IReadOnlyCollection<Item> method_16()
		{
			TraderAssortmentControllerClass currentAssortment = this.traderClass_1.CurrentAssortment;
			StashItemClass stashItemClass = (StashItemClass)currentAssortment.TraderController.RootItem;
			if (!this.bool_0)
			{
				this.gclass3116_0 = new GClass3116("hideout", 10, 25, true, false, Array.Empty<ItemFilter>(), stashItemClass, false);
				this.bool_0 = true;
			}
			List<Item> list = GClass3381.Sort(stashItemClass.Grid.Items);
			if (this.Boolean_0)
			{
				return list;
			}
			List<Item> list2 = new List<Item>();
			foreach (Item item in list)
			{
				int num;
				if (currentAssortment.LoyalLevelItems.TryGetValue(item.Id, out num) && this.gclass3809_0.SelectedLevel == num)
				{
					list2.Add(item);
				}
			}
			return list2;
		}

		// Token: 0x0600F50D RID: 62733 RVA: 0x005E6CF0 File Offset: 0x005E4EF0
		public void method_17()
		{
			this.method_19();
			TraderClass.GStruct300 preparedSum = this.traderClass_1.CurrentAssortment.PreparedSum;
			MongoID id = preparedSum.CurrencyId ?? GClass3130.CurrencyIndex[ECurrencyType.RUB].Id;
			foreach (TMP_Text tmp_Text in this._equivalentSumValue)
			{
				ETradeMode etradeMode = this.ETradeMode_0;
				if (etradeMode != ETradeMode.Purchase)
				{
					if (etradeMode == ETradeMode.Sale)
					{
						tmp_Text.gameObject.SetActive(true);
						tmp_Text.text = GClass3130.GetCurrencyChar(GClass3130.GetCurrencyTypeById(id)) + " " + TraderDealScreen.FormatPrice(preparedSum.Amount);
					}
				}
				else
				{
					ECurrencyType currencyType;
					int amount;
					bool flag = this.method_18(out currencyType, out amount);
					tmp_Text.gameObject.SetActive(flag);
					if (flag)
					{
						tmp_Text.text = GClass3130.GetCurrencyChar(currencyType) + " " + TraderDealScreen.FormatPrice(amount);
					}
				}
			}
		}

		// Token: 0x0600F50E RID: 62734 RVA: 0x005E6DEC File Offset: 0x005E4FEC
		public bool method_18(out ECurrencyType currency, out int amount)
		{
			currency = ECurrencyType.RUB;
			amount = 0;
			if (this.traderClass_1.CurrentAssortment.CurrentRequisites.Count != 1)
			{
				return false;
			}
			ECurrencyType ecurrencyType;
			if (!GClass3130.TryGetCurrencyType(new MongoID?(this.traderClass_1.CurrentAssortment.CurrentRequisites[0].RequiredItem.TemplateId), out ecurrencyType))
			{
				return false;
			}
			currency = ecurrencyType;
			amount = this.traderClass_1.CurrentAssortment.CurrentRequisites[0].RequiredItemsCount;
			return true;
		}

		// Token: 0x0600F50F RID: 62735 RVA: 0x005E6E6C File Offset: 0x005E506C
		public void method_19()
		{
			if (this._transactionLoader != null)
			{
				this._transactionLoader.SetActive(this.traderClass_1.CurrentAssortment.TransactionInProgress);
			}
			ETradeMode etradeMode = this.ETradeMode_0;
			if (etradeMode == ETradeMode.Purchase)
			{
				TraderAssortmentControllerClass currentAssortment = this.traderClass_1.CurrentAssortment;
				Item selectedItem = currentAssortment.SelectedItem;
				bool flag;
				GClass937.GStruct62 gstruct;
				bool interactable = !this.traderClass_1.AssortmentLoading && this.method_20(out flag, out gstruct) && !currentAssortment.TransactionInProgress && selectedItem != null && (currentAssortment.SelectedItemBuyRestrictionMax > selectedItem.BuyRestrictionCurrent || selectedItem.BuyRestrictionMax == 0) && !selectedItem.IsEmptyStack;
				this._dealButton.Interactable = interactable;
				return;
			}
			if (etradeMode != ETradeMode.Sale)
			{
				return;
			}
			bool interactable2 = !this.traderClass_1.AssortmentLoading && !this.traderClass_1.CurrentAssortment.TransactionInProgress && this.traderClass_1.CurrentAssortment.PreparedSum.Amount > 0;
			this._dealButton.Interactable = interactable2;
		}

		// Token: 0x0600F510 RID: 62736 RVA: 0x005E6F64 File Offset: 0x005E5164
		public bool method_20(out bool withAutoExchange, out GClass937.GStruct62 exchangeData)
		{
			withAutoExchange = false;
			exchangeData = default(GClass937.GStruct62);
			if (this.traderClass_1.CurrentAssortment.IsValid)
			{
				return true;
			}
			if (!this._barterSchemePanel.AutoFillEnabled)
			{
				return false;
			}
			if (!this.gclass937_0.CanPurchaseAssortmentWithAutoExchange(this.traderClass_1.CurrentAssortment, out exchangeData))
			{
				return false;
			}
			withAutoExchange = true;
			return true;
		}

		// Token: 0x0600F511 RID: 62737 RVA: 0x0021CF49 File Offset: 0x0021B149
		public void method_21()
		{
			this._dealButton.Interactable = false;
			if (!this._traderGridView.gameObject.activeSelf)
			{
				return;
			}
			if (this.ETradeMode_0 == ETradeMode.Purchase)
			{
				this._barterSchemePanel.Close();
				return;
			}
			this._tradingTable.Close();
		}

		// Token: 0x0600F512 RID: 62738 RVA: 0x0021CF89 File Offset: 0x0021B189
		public override void Close()
		{
			base.Close();
			this.method_21();
			GClass3809 gclass = this.gclass3809_0;
			if (gclass == null)
			{
				return;
			}
			gclass.TryHide();
		}

		// Token: 0x0600F513 RID: 62739 RVA: 0x0021CFA8 File Offset: 0x0021B1A8
		public void method_22()
		{
			TraderDealScreen.smethod_0(this._traderScroll);
		}

		// Token: 0x0600F514 RID: 62740 RVA: 0x005E6FC0 File Offset: 0x005E51C0
		public void FullClose()
		{
			this._traderGridView.ClearFilterChoice();
			this._stashGridView.ClearFilterChoice();
			this._stashGridView.Close();
			this._stashPanel.Close();
			this._traderGridView.Close();
			this.int_1 = -1;
			this.int_2 = -1;
			GClass3809 gclass = this.gclass3809_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			TraderDealScreen.smethod_0(this._traderScroll);
			TraderDealScreen.smethod_0(this._stashScroll);
		}

		// Token: 0x0600F515 RID: 62741 RVA: 0x0021CFB5 File Offset: 0x0021B1B5
		public static void smethod_0(ScrollRect scroll)
		{
			scroll.verticalNormalizedPosition = 1f;
			scroll.horizontalNormalizedPosition = 0f;
		}

		// Token: 0x0600F516 RID: 62742 RVA: 0x005E703C File Offset: 0x005E523C
		public static int smethod_1(IEnumerable<Item> items, bool ignoreStackCount)
		{
			if (items == null)
			{
				return 0;
			}
			int num = 17;
			foreach (Item item in items)
			{
				if (ignoreStackCount)
				{
					num = num * 23 + item.Id.GetHashCode();
				}
				else
				{
					num = ((num * 23 + item.GetHashSum() + item.StackObjectsCount == 0) ? 0 : 1);
				}
			}
			return num;
		}

		// Token: 0x0600F517 RID: 62743 RVA: 0x0021CFCD File Offset: 0x0021B1CD
		public static string FormatPrice(int amount)
		{
			if (amount >= 0)
			{
				return amount.FormatSeparate(" ");
			}
			return "A LOT".Localized(null);
		}

		// Token: 0x0600F518 RID: 62744 RVA: 0x0021CFEA File Offset: 0x0021B1EA
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F519 RID: 62745 RVA: 0x0021CFED File Offset: 0x0021B1ED
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F51A RID: 62746 RVA: 0x0021CFEF File Offset: 0x0021B1EF
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600F51C RID: 62748 RVA: 0x0021CFFA File Offset: 0x0021B1FA
		[CompilerGenerated]
		public void method_23()
		{
			this._barterSchemePanel.OnAutoFillChanged -= this.method_19;
		}

		// Token: 0x0400BBCA RID: 48074
		public const int DEFAULT_GRID_WIDTH = 10;

		// Token: 0x0400BBCB RID: 48075
		public const int DEFAULT_GRID_HEIGHT = 25;

		// Token: 0x0400BBCC RID: 48076
		private const int int_0 = 0;

		// Token: 0x0400BBCD RID: 48077
		[SerializeField]
		private Tab _buyTab;

		// Token: 0x0400BBCE RID: 48078
		[SerializeField]
		private Tab _sellTab;

		// Token: 0x0400BBCF RID: 48079
		[SerializeField]
		private FilterTab[] _levelTabs;

		// Token: 0x0400BBD0 RID: 48080
		[SerializeField]
		private FilterTab _allItemsTab;

		// Token: 0x0400BBD1 RID: 48081
		[SerializeField]
		private FilterTab _eliteLevelTab;

		// Token: 0x0400BBD2 RID: 48082
		[SerializeField]
		private TradingGridView _traderGridView;

		// Token: 0x0400BBD3 RID: 48083
		[SerializeField]
		private TradingGridView _stashGridView;

		// Token: 0x0400BBD4 RID: 48084
		[SerializeField]
		private SimpleStashPanel _stashPanel;

		// Token: 0x0400BBD5 RID: 48085
		[SerializeField]
		private BarterSchemePanel _barterSchemePanel;

		// Token: 0x0400BBD6 RID: 48086
		[SerializeField]
		private TradingTable _tradingTable;

		// Token: 0x0400BBD7 RID: 48087
		[SerializeField]
		private DefaultUIButton _dealButton;

		// Token: 0x0400BBD8 RID: 48088
		[SerializeField]
		private GameObject _traderGridLoader;

		// Token: 0x0400BBD9 RID: 48089
		[SerializeField]
		private GameObject _userGridLoader;

		// Token: 0x0400BBDA RID: 48090
		[SerializeField]
		private GameObject _transactionLoader;

		// Token: 0x0400BBDB RID: 48091
		[SerializeField]
		private TMP_Text[] _equivalentSumValue;

		// Token: 0x0400BBDC RID: 48092
		[SerializeField]
		private ScrollRect _traderScroll;

		// Token: 0x0400BBDD RID: 48093
		[SerializeField]
		private ScrollRect _stashScroll;

		// Token: 0x0400BBDE RID: 48094
		[SerializeField]
		private DefaultUIButton _updateAssort;

		// Token: 0x0400BBDF RID: 48095
		[SerializeField]
		private Rotator _rotate;

		// Token: 0x0400BBE0 RID: 48096
		private TraderClass traderClass;

		// Token: 0x0400BBE1 RID: 48097
		private TraderClass traderClass_1;

		// Token: 0x0400BBE2 RID: 48098
		private ETradeMode etradeMode_0;

		// Token: 0x0400BBE3 RID: 48099
		private GClass937 gclass937_0;

		// Token: 0x0400BBE4 RID: 48100
		private InventoryController inventoryController_0;

		// Token: 0x0400BBE5 RID: 48101
		private StashItemClass stashItemClass;

		// Token: 0x0400BBE6 RID: 48102
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BBE7 RID: 48103
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BBE8 RID: 48104
		private GClass3809 gclass3809_0;

		// Token: 0x0400BBE9 RID: 48105
		private GClass3808 gclass3808_0;

		// Token: 0x0400BBEA RID: 48106
		private GClass3116 gclass3116_0;

		// Token: 0x0400BBEB RID: 48107
		private bool bool_0;

		// Token: 0x0400BBEC RID: 48108
		private int int_1;

		// Token: 0x0400BBED RID: 48109
		private int int_2;

		// Token: 0x0400BBEE RID: 48110
		[CompilerGenerated]
		private Action<ETradeMode> action_0;

		// Token: 0x0200361D RID: 13853
		public class Class3066 : GClass3799
		{
			// Token: 0x0601506C RID: 86124 RVA: 0x0025C841 File Offset: 0x0025AA41
			public Class3066(ETradeMode tradeMode, TraderDealScreen traderDealScreen)
			{
				this.EtradeMode_0 = tradeMode;
				this.TraderDealScreen_0 = traderDealScreen;
			}

			// Token: 0x0601506D RID: 86125 RVA: 0x0025C857 File Offset: 0x0025AA57
			public override void Show()
			{
				this.TraderDealScreen_0.method_5(this.EtradeMode_0);
			}

			// Token: 0x04011C3C RID: 72764
			[NonSerialized]
			public ETradeMode EtradeMode_0;

			// Token: 0x04011C3D RID: 72765
			[NonSerialized]
			public TraderDealScreen TraderDealScreen_0;
		}

		// Token: 0x0200361E RID: 13854
		public class Class3067 : GClass3799
		{
			// Token: 0x0601506E RID: 86126 RVA: 0x0025C86A File Offset: 0x0025AA6A
			public Class3067(TraderDealScreen screen)
			{
				this.TraderDealScreen_0 = screen;
			}

			// Token: 0x0601506F RID: 86127 RVA: 0x0025C879 File Offset: 0x0025AA79
			public override void Show()
			{
				this.TraderDealScreen_0.method_15(true);
			}

			// Token: 0x04011C3E RID: 72766
			[NonSerialized]
			public TraderDealScreen TraderDealScreen_0;
		}

		// Token: 0x0200361F RID: 13855
		[CompilerGenerated]
		public class Class3120
		{
			// Token: 0x06015071 RID: 86129 RVA: 0x0025C88F File Offset: 0x0025AA8F
			public void method_0()
			{
				this.profile.OnTraderLoyaltyChanged -= this.traderDealScreen_0.method_13;
			}

			// Token: 0x06015072 RID: 86130 RVA: 0x00707C90 File Offset: 0x00705E90
			public void method_1()
			{
				bool active = this.traderDealScreen_0.traderClass_1.CurrentAssortment == null && this.traderDealScreen_0.traderClass_1.AssortmentLoading;
				this.traderDealScreen_0.method_11(active);
			}

			// Token: 0x06015073 RID: 86131 RVA: 0x00707CD0 File Offset: 0x00705ED0
			public void method_2()
			{
				this.traderDealScreen_0.traderClass_1.Info.OnLoyaltyChanged -= this.traderDealScreen_0.method_14;
				this.traderDealScreen_0.abstractQuestControllerClass.OnTraderAssortmentChanged -= this.traderDealScreen_0.method_3;
				this.traderDealScreen_0._traderGridView.OnFilterChanged -= this.traderDealScreen_0.method_22;
			}

			// Token: 0x04011C3F RID: 72767
			public Profile profile;

			// Token: 0x04011C40 RID: 72768
			public TraderDealScreen traderDealScreen_0;
		}
	}
}
