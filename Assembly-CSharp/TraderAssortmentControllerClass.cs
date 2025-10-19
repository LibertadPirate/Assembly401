using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200150E RID: 5390
public class TraderAssortmentControllerClass
{
	// Token: 0x1400028E RID: 654
	// (add) Token: 0x0600AB17 RID: 43799 RVA: 0x004FE494 File Offset: 0x004FC694
	// (remove) Token: 0x0600AB18 RID: 43800 RVA: 0x004FE4CC File Offset: 0x004FC6CC
	public event Action RequisiteChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400028F RID: 655
	// (add) Token: 0x0600AB19 RID: 43801 RVA: 0x004FE504 File Offset: 0x004FC704
	// (remove) Token: 0x0600AB1A RID: 43802 RVA: 0x004FE53C File Offset: 0x004FC73C
	public event Action<Item> ItemPrepared
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170019ED RID: 6637
	// (get) Token: 0x0600AB1B RID: 43803 RVA: 0x001E9EB9 File Offset: 0x001E80B9
	// (set) Token: 0x0600AB1C RID: 43804 RVA: 0x004FE574 File Offset: 0x004FC774
	public int CurrentQuantity
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			if (this.SelectedItem == null)
			{
				return;
			}
			if (this.SelectedItem.BuyRestrictionMax > 0)
			{
				value = Mathf.Clamp(value, 0, this.SelectedItemBuyRestrictionMax - this.SelectedItem.BuyRestrictionCurrent);
			}
			this.Int_0 = Mathf.Clamp(value, 1, this.SelectedItem.StackObjectsCount);
			foreach (GClass2571 gclass in this.CurrentRequisites)
			{
				gclass.Quantity = this.Int_0;
			}
			this.QuantityChanged.Invoke();
		}
	}

	// Token: 0x170019EE RID: 6638
	// (get) Token: 0x0600AB1D RID: 43805 RVA: 0x001E9EC1 File Offset: 0x001E80C1
	public int SelectedItemBuyRestrictionMax
	{
		get
		{
			return (int)((float)this.SelectedItem.BuyRestrictionMax * this.Float_0);
		}
	}

	// Token: 0x170019EF RID: 6639
	// (get) Token: 0x0600AB1E RID: 43806 RVA: 0x001E9ED7 File Offset: 0x001E80D7
	// (set) Token: 0x0600AB1F RID: 43807 RVA: 0x001E9EDF File Offset: 0x001E80DF
	public Item SelectedItem { get; set; }

	// Token: 0x170019F0 RID: 6640
	// (get) Token: 0x0600AB20 RID: 43808 RVA: 0x001E9EE8 File Offset: 0x001E80E8
	// (set) Token: 0x0600AB21 RID: 43809 RVA: 0x001E9EF0 File Offset: 0x001E80F0
	public Dictionary<string, int> LoyalLevelItems { get; set; }

	// Token: 0x170019F1 RID: 6641
	// (get) Token: 0x0600AB22 RID: 43810 RVA: 0x001E9EF9 File Offset: 0x001E80F9
	// (set) Token: 0x0600AB23 RID: 43811 RVA: 0x001E9F01 File Offset: 0x001E8101
	public TraderClass.GStruct300 PreparedSum { get; set; }

	// Token: 0x170019F2 RID: 6642
	// (get) Token: 0x0600AB24 RID: 43812 RVA: 0x001E9F0A File Offset: 0x001E810A
	// (set) Token: 0x0600AB25 RID: 43813 RVA: 0x001E9F12 File Offset: 0x001E8112
	public bool TransactionInProgress
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			BindableEvent transactionChanged = this.TransactionChanged;
			if (transactionChanged == null)
			{
				return;
			}
			transactionChanged.Invoke();
		}
	}

	// Token: 0x170019F3 RID: 6643
	// (get) Token: 0x0600AB26 RID: 43814 RVA: 0x001E9F2B File Offset: 0x001E812B
	// (set) Token: 0x0600AB27 RID: 43815 RVA: 0x001E9F33 File Offset: 0x001E8133
	public bool IsValid { get; set; }

	// Token: 0x0600AB28 RID: 43816 RVA: 0x004FE624 File Offset: 0x004FC824
	public TraderAssortmentControllerClass(TraderClass trader, ITraderInteractions trading, TraderControllerClass traderController, TraderAssortment traderAssortment, string traderId, string traderNickname)
	{
		this.TraderClass = trader;
		this.String_1 = traderId;
		this.ITraderInteractions = trading;
		this.ItemFactoryClass = Singleton<ItemFactoryClass>.Instance;
		BackendConfigSettingsClass.TradingGlobalSettings.BuyRestrictionMaxBonusConfig buyRestrictionMaxBonusConfig;
		if (Singleton<BackendConfigSettingsClass>.Instance.TradingSettings.BuyRestrictionMaxBonus.TryGetValue(this.TraderClass.Info.GameVersion, out buyRestrictionMaxBonusConfig))
		{
			this.Float_0 = buyRestrictionMaxBonusConfig.multiplier;
		}
		this.LoyalLevelItems = traderAssortment.LoyaltyLevelItems;
		this.TraderController = traderController;
		this.SellingStash = this.ItemFactoryClass.CreateFakeStash(null);
		this.SellingTableGrid = new StashGridClass("table", 8, 11, false, new ItemFilter[0], this.SellingStash);
		this.SellingStash.Grids[0] = this.SellingTableGrid;
		new TraderControllerClass(this.SellingStash, traderId, traderNickname, true, EOwnerType.Profile);
		StashItemClass stashItemClass = (StashItemClass)this.TraderController.RootItem;
		this.StashGridClass = stashItemClass.Grids[0];
		foreach (FlatItemsDataClass flatItemsDataClass in traderAssortment.Items)
		{
			if (flatItemsDataClass.parentId == null)
			{
				flatItemsDataClass.parentId = stashItemClass.Id;
			}
		}
		ItemFactoryClass.LogErrors(this.ItemFactoryClass.FlatItemsToTree(traderAssortment.Items, true, new Dictionary<string, Item>
		{
			{
				stashItemClass.Id,
				stashItemClass
			}
		}).DeserializationErrors, "assortment for trader " + traderId);
		this.Dictionary_1 = traderAssortment.BarterScheme;
	}

	// Token: 0x0600AB29 RID: 43817 RVA: 0x004FE81C File Offset: 0x004FCA1C
	public Task UpdateAssortment(bool ignoreTimeout)
	{
		TraderAssortmentControllerClass.Struct776 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.TraderAssortmentControllerClass = this;
		@struct.ignoreTimeout = ignoreTimeout;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderAssortmentControllerClass.Struct776>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB2A RID: 43818 RVA: 0x004FE868 File Offset: 0x004FCA68
	public void PrepareToSell(Item item, LocationInGrid location)
	{
		if (!this.CanPrepareItemToSell(item))
		{
			return;
		}
		Item item2 = item.CloneItemWithSameId<Item>();
		item2.OriginalAddress = item.CurrentAddress;
		this.Dictionary_0.Add(item2, item);
		this.TraderController.AddAndRaiseEvents(item2, this.SellingTableGrid.CreateItemAddress(location));
		this.PreparedItemsChanged.Invoke();
		Action<Item> action = this.action_1;
		if (action != null)
		{
			action(item);
		}
		this.PreparedSum = this.TraderClass.GetAssortmentPrice(this.SellingStash).GetValueOrDefault();
		this.PreparedSumChanged.Invoke();
	}

	// Token: 0x0600AB2B RID: 43819 RVA: 0x001E9F3C File Offset: 0x001E813C
	public bool IsBeingSold(Item item)
	{
		return item.GetAllItems().Any(new Func<Item, bool>(this.method_6));
	}

	// Token: 0x0600AB2C RID: 43820 RVA: 0x001E9F55 File Offset: 0x001E8155
	[CanBeNull]
	public GClass3393 method_0(Item item)
	{
		return this.SellingTableGrid.FindLocationForItem(item);
	}

	// Token: 0x0600AB2D RID: 43821 RVA: 0x004FE900 File Offset: 0x004FCB00
	public bool QuickFindTradingAppropriatePlace(Item item, Callback callback = null)
	{
		if (this.CompoundItem_0.GetAllItemsFromCollections().Contains(item))
		{
			return false;
		}
		GClass3393 gclass = this.method_0(item);
		if (gclass != null && !gclass.Equals(item.Parent))
		{
			this.PrepareToSell(item, gclass.LocationInGrid);
			return true;
		}
		GClass1549 gclass2 = new GClass1549(item);
		if (callback != null)
		{
			callback.Fail(gclass2.ToString());
		}
		NotificationManagerClass.DisplayWarningNotification(gclass2.GetLocalizedDescription(), ENotificationDurationType.Default);
		return false;
	}

	// Token: 0x170019F4 RID: 6644
	// (get) Token: 0x0600AB2E RID: 43822 RVA: 0x001E9F63 File Offset: 0x001E8163
	public CompoundItem[] CompoundItem_0
	{
		get
		{
			return new CompoundItem[]
			{
				(CompoundItem)this.TraderClass.TraderController.RootItem
			};
		}
	}

	// Token: 0x0600AB2F RID: 43823 RVA: 0x004FE970 File Offset: 0x004FCB70
	public bool CanPrepareItemToSell(Item item)
	{
		if (item.PinLockState == EItemPinLockState.Locked)
		{
			return false;
		}
		TraderClass.GStruct300? userItemPrice = this.TraderClass.GetUserItemPrice(item);
		return userItemPrice != null && userItemPrice.Value.Amount > 0 && !this.IsBeingSold(item);
	}

	// Token: 0x0600AB30 RID: 43824 RVA: 0x004FE9BC File Offset: 0x004FCBBC
	[CanBeNull]
	public BarterScheme GetSchemeForItem(Item item)
	{
		if (item == null)
		{
			Debug.LogError("Item must not be null!");
			return null;
		}
		if (!item.IsExchangeable(false))
		{
			return null;
		}
		BarterScheme result;
		this.Dictionary_1.TryGetValue(item.Id, out result);
		return result;
	}

	// Token: 0x0600AB31 RID: 43825 RVA: 0x004FE9F8 File Offset: 0x004FCBF8
	[CanBeNull]
	public BarterScheme GetSchemeForClone(Item item)
	{
		if (!item.IsExchangeable(false))
		{
			return null;
		}
		Item item2;
		if (!this.Dictionary_0.TryGetValue(item, out item2))
		{
			return null;
		}
		BarterScheme result;
		this.Dictionary_1.TryGetValue(item2.Id, out result);
		return result;
	}

	// Token: 0x0600AB32 RID: 43826 RVA: 0x004FEA38 File Offset: 0x004FCC38
	public TraderClass.GStruct300? GetBarterPrice(params Item[] items)
	{
		if (items.IsNullOrEmpty<Item>())
		{
			return null;
		}
		Item item = items[0];
		BarterScheme schemeForItem = this.GetSchemeForItem(item);
		if (schemeForItem == null)
		{
			return null;
		}
		int num = 0;
		foreach (Item item2 in items)
		{
			int num2 = (int)Math.Ceiling(this.GetSchemeForItem(item2).Sum(new Func<BarterVariant, double>(TraderAssortmentControllerClass.Class2058.class2058_0.method_0)));
			num += num2;
		}
		return new TraderClass.GStruct300?(new TraderClass.GStruct300(schemeForItem[0][0]._tpl, num));
	}

	// Token: 0x0600AB33 RID: 43827 RVA: 0x001E9F83 File Offset: 0x001E8183
	public void SelectItem(Item item)
	{
		if (item == this.SelectedItem)
		{
			return;
		}
		Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonBottomBarClick);
		this.SelectedItem = item;
		this.method_2(item, 0);
		this.CurrentQuantity = 1;
		this.SelectedItemChanged.Invoke();
	}

	// Token: 0x0600AB34 RID: 43828 RVA: 0x004FEAEC File Offset: 0x004FCCEC
	public void method_1()
	{
		foreach (GClass2571 gclass in this.CurrentRequisites)
		{
			gclass.OnChanged -= this.method_3;
		}
		this.CurrentRequisites.Clear();
		this.SetValidity();
	}

	// Token: 0x0600AB35 RID: 43829 RVA: 0x004FEB5C File Offset: 0x004FCD5C
	public void method_2([CanBeNull] Item selectedItem, int schemeIndex)
	{
		this.method_1();
		BarterVariant barterVariant;
		if (selectedItem != null)
		{
			BarterScheme schemeForItem = this.GetSchemeForItem(selectedItem);
			if (schemeForItem != null)
			{
				barterVariant = schemeForItem[schemeIndex];
				goto IL_20;
			}
		}
		barterVariant = null;
		IL_20:
		BarterVariant barterVariant2 = barterVariant;
		if (barterVariant2 == null)
		{
			return;
		}
		this.CurrentRequisites.AddRange(barterVariant2.Select(new Func<GClass2335, GClass2571>(this.method_7)).ToList<GClass2571>());
		foreach (GClass2571 gclass in this.CurrentRequisites)
		{
			gclass.OnChanged += this.method_3;
		}
	}

	// Token: 0x0600AB36 RID: 43830 RVA: 0x001E9FBB File Offset: 0x001E81BB
	public void method_3(GClass2571 requisite)
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		this.SetValidity();
	}

	// Token: 0x0600AB37 RID: 43831 RVA: 0x004FEC00 File Offset: 0x004FCE00
	public void ClearSellItems()
	{
		foreach (GStruct154<GClass3408> gstruct in this.SellingTableGrid.ContainedItems.ToArray<KeyValuePair<Item, LocationInGrid>>().Select(new Func<KeyValuePair<Item, LocationInGrid>, GStruct154<GClass3408>>(this.method_8)))
		{
			if (gstruct.Succeeded)
			{
				gstruct.Value.RaiseEvents(this.TraderController, CommandStatus.Begin);
				gstruct.Value.RaiseEvents(this.TraderController, CommandStatus.Succeed);
			}
			else
			{
				string str = "Cannot apply backend changes: ";
				Error error = gstruct.Error;
				Debug.LogError(str + ((error != null) ? error.ToString() : null));
			}
		}
		this.Dictionary_0.Clear();
		this.PreparedItemsChanged.Invoke();
		this.PreparedSum = default(TraderClass.GStruct300);
		this.PreparedSumChanged.Invoke();
	}

	// Token: 0x0600AB38 RID: 43832 RVA: 0x004FECE4 File Offset: 0x004FCEE4
	public void UnprepareSellItem(Item item)
	{
		GStruct154<GClass3408> gstruct = InteractionsHandlerClass.Discard(item, this.TraderController, false);
		if (gstruct.Succeeded)
		{
			gstruct.Value.RaiseEvents(this.TraderController, CommandStatus.Begin);
			gstruct.Value.RaiseEvents(this.TraderController, CommandStatus.Succeed);
		}
		else
		{
			string str = "Cannot apply backend changes: ";
			Error error = gstruct.Error;
			Debug.LogError(str + ((error != null) ? error.ToString() : null));
		}
		this.PreparedItemsChanged.Invoke();
		this.Dictionary_0.Remove(item);
		this.PreparedSum = this.TraderClass.GetAssortmentPrice(this.SellingStash).GetValueOrDefault();
		this.PreparedSumChanged.Invoke();
	}

	// Token: 0x0600AB39 RID: 43833 RVA: 0x004FED94 File Offset: 0x004FCF94
	public void ClearPreparedItems()
	{
		if (this.CurrentRequisites != null)
		{
			foreach (GClass2571 gclass in this.CurrentRequisites)
			{
				gclass.Clear();
			}
		}
	}

	// Token: 0x0600AB3A RID: 43834 RVA: 0x004FEDF0 File Offset: 0x004FCFF0
	public void SetValidity()
	{
		bool flag;
		if (this.CurrentRequisites.Count > 0)
		{
			List<GClass2571> currentRequisites = this.CurrentRequisites;
			if (currentRequisites == null)
			{
				flag = false;
			}
			else
			{
				flag = !currentRequisites.Any(new Func<GClass2571, bool>(TraderAssortmentControllerClass.Class2058.class2058_0.method_2));
			}
		}
		else
		{
			flag = false;
		}
		bool flag2 = flag;
		if (this.IsValid == flag2)
		{
			return;
		}
		this.IsValid = flag2;
		this.ValidityChanged.Invoke();
	}

	// Token: 0x0600AB3B RID: 43835 RVA: 0x004FEE60 File Offset: 0x004FD060
	public Task<IResult> Purchase()
	{
		TraderAssortmentControllerClass.Struct774 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TraderAssortmentControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderAssortmentControllerClass.Struct774>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB3C RID: 43836 RVA: 0x004FEEA4 File Offset: 0x004FD0A4
	public void Sell()
	{
		TraderAssortmentControllerClass.Class2062 @class = new TraderAssortmentControllerClass.Class2062();
		@class.TraderAssortmentControllerClass = this;
		if (this.TransactionInProgress)
		{
			throw new Exception("Cannot purchase while transaction is in progress");
		}
		@class.itemReferences = this.method_4();
		if (@class.itemReferences.Length == 0)
		{
			return;
		}
		this.TransactionInProgress = true;
		this.ITraderInteractions.ConfirmSell(this.String_1, @class.itemReferences, this.PreparedSum.Amount, new Callback(@class.method_0));
	}

	// Token: 0x0600AB3D RID: 43837 RVA: 0x004FEF1C File Offset: 0x004FD11C
	public Task<IResult> SellAsSavage(string playerId, string petId)
	{
		TraderAssortmentControllerClass.Struct775 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TraderAssortmentControllerClass = this;
		@struct.playerId = playerId;
		@struct.petId = petId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderAssortmentControllerClass.Struct775>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB3E RID: 43838 RVA: 0x001E9FD4 File Offset: 0x001E81D4
	public TradingItemReference[] method_4()
	{
		return this.SellingTableGrid.ContainedItems.Keys.Select(new Func<Item, TradingItemReference>(TraderAssortmentControllerClass.Class2058.class2058_0.method_4)).ToArray<TradingItemReference>();
	}

	// Token: 0x0600AB3F RID: 43839 RVA: 0x004FEF70 File Offset: 0x004FD170
	public void method_5(TradingItemReference[] itemReferences)
	{
		foreach (TradingItemReference tradingItemReference in itemReferences)
		{
			this.TraderClass.Info.SetSoldToTraderItem(tradingItemReference.Item.TemplateId, tradingItemReference.Count);
		}
	}

	// Token: 0x0600AB40 RID: 43840 RVA: 0x004FEFBC File Offset: 0x004FD1BC
	[CompilerGenerated]
	public bool method_6(Item subItem)
	{
		TraderAssortmentControllerClass.Class2061 @class = new TraderAssortmentControllerClass.Class2061();
		@class.subItem = subItem;
		return this.SellingTableGrid.Items.Any(new Func<Item, bool>(@class.method_0));
	}

	// Token: 0x0600AB41 RID: 43841 RVA: 0x001EA00F File Offset: 0x001E820F
	[CompilerGenerated]
	public GClass2571 method_7(GClass2335 x)
	{
		return new GClass2571(this.ItemFactoryClass.GetPresetItem(x._tpl), x.count, x.level, x.side, false, true);
	}

	// Token: 0x0600AB42 RID: 43842 RVA: 0x001EA03B File Offset: 0x001E823B
	[CompilerGenerated]
	public GStruct154<GClass3408> method_8(KeyValuePair<Item, LocationInGrid> item)
	{
		return InteractionsHandlerClass.Discard(item.Key, this.TraderController, false);
	}

	// Token: 0x040089D4 RID: 35284
	[NonSerialized]
	public const string String_0 = "Error";

	// Token: 0x040089D5 RID: 35285
	[NonSerialized]
	public ITraderInteractions ITraderInteractions;

	// Token: 0x040089D6 RID: 35286
	[NonSerialized]
	public StashGridClass StashGridClass;

	// Token: 0x040089D7 RID: 35287
	[NonSerialized]
	public ItemFactoryClass ItemFactoryClass;

	// Token: 0x040089D8 RID: 35288
	[NonSerialized]
	public TraderClass TraderClass;

	// Token: 0x040089D9 RID: 35289
	[NonSerialized]
	public string String_1;

	// Token: 0x040089DA RID: 35290
	[NonSerialized]
	public Dictionary<Item, Item> Dictionary_0 = new Dictionary<Item, Item>();

	// Token: 0x040089DB RID: 35291
	[NonSerialized]
	public Dictionary<string, BarterScheme> Dictionary_1;

	// Token: 0x040089DC RID: 35292
	public readonly BindableEvent SelectedItemChanged = new BindableEvent();

	// Token: 0x040089DD RID: 35293
	public readonly BindableEvent ValidityChanged = new BindableEvent();

	// Token: 0x040089DE RID: 35294
	public readonly BindableEvent QuantityChanged = new BindableEvent();

	// Token: 0x040089DF RID: 35295
	public readonly BindableEvent PreparedSumChanged = new BindableEvent();

	// Token: 0x040089E0 RID: 35296
	public readonly BindableEvent AssortmentUpdated = new BindableEvent();

	// Token: 0x040089E1 RID: 35297
	public readonly BindableEvent TransactionChanged = new BindableEvent();

	// Token: 0x040089E2 RID: 35298
	public readonly BindableEvent PreparedItemsChanged = new BindableEvent();

	// Token: 0x040089E3 RID: 35299
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040089E4 RID: 35300
	[CompilerGenerated]
	private Action<Item> action_1;

	// Token: 0x040089E5 RID: 35301
	public readonly TraderControllerClass TraderController;

	// Token: 0x040089E6 RID: 35302
	public readonly StashItemClass SellingStash;

	// Token: 0x040089E7 RID: 35303
	public readonly StashGridClass SellingTableGrid;

	// Token: 0x040089E8 RID: 35304
	public readonly List<GClass2571> CurrentRequisites = new List<GClass2571>();

	// Token: 0x040089E9 RID: 35305
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x040089EA RID: 35306
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x040089EB RID: 35307
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, int> Dictionary_2;

	// Token: 0x040089EC RID: 35308
	[CompilerGenerated]
	[NonSerialized]
	public TraderClass.GStruct300 Gstruct300_0;

	// Token: 0x040089ED RID: 35309
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040089EE RID: 35310
	[NonSerialized]
	public float Float_0 = 1f;

	// Token: 0x040089EF RID: 35311
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002EA3 RID: 11939
	[CompilerGenerated]
	[Serializable]
	public class Class2058
	{
		// Token: 0x060136C6 RID: 79558 RVA: 0x0024AE95 File Offset: 0x00249095
		public double method_0(BarterVariant y)
		{
			return y.Sum(new Func<GClass2335, double>(TraderAssortmentControllerClass.Class2058.class2058_0.method_1));
		}

		// Token: 0x060136C7 RID: 79559 RVA: 0x0024AEBC File Offset: 0x002490BC
		public double method_1(GClass2335 j)
		{
			return j.count;
		}

		// Token: 0x060136C8 RID: 79560 RVA: 0x0024AEC4 File Offset: 0x002490C4
		public bool method_2(GClass2571 requisite)
		{
			return !requisite.Enough;
		}

		// Token: 0x060136C9 RID: 79561 RVA: 0x0024AECF File Offset: 0x002490CF
		public IEnumerable<TradingItemReference> method_3(GClass2571 x)
		{
			return x.PreparedItems;
		}

		// Token: 0x060136CA RID: 79562 RVA: 0x006C8728 File Offset: 0x006C6928
		public TradingItemReference method_4(Item x)
		{
			return new TradingItemReference
			{
				Item = x,
				Count = x.StackObjectsCount
			};
		}

		// Token: 0x04010287 RID: 66183
		public static readonly TraderAssortmentControllerClass.Class2058 class2058_0 = new TraderAssortmentControllerClass.Class2058();

		// Token: 0x04010288 RID: 66184
		public static Func<GClass2335, double> func_0;

		// Token: 0x04010289 RID: 66185
		public static Func<BarterVariant, double> func_1;

		// Token: 0x0401028A RID: 66186
		public static Func<GClass2571, bool> func_2;

		// Token: 0x0401028B RID: 66187
		public static Func<GClass2571, IEnumerable<TradingItemReference>> func_3;

		// Token: 0x0401028C RID: 66188
		public static Func<Item, TradingItemReference> func_4;
	}

	// Token: 0x02002EA4 RID: 11940
	[CompilerGenerated]
	public class Class2059
	{
		// Token: 0x060136CC RID: 79564 RVA: 0x0024AEDF File Offset: 0x002490DF
		public Dictionary<string, Item> method_0()
		{
			return this.TraderAssortmentControllerClass.ItemFactoryClass.FlatItemsToTree(this.allItems, false, null).Items;
		}

		// Token: 0x0401028D RID: 66189
		public TraderAssortmentControllerClass TraderAssortmentControllerClass;

		// Token: 0x0401028E RID: 66190
		public FlatItemsDataClass[] allItems;
	}

	// Token: 0x02002EA5 RID: 11941
	[CompilerGenerated]
	public class Class2060
	{
		// Token: 0x060136CE RID: 79566 RVA: 0x0024AF06 File Offset: 0x00249106
		public bool method_0(Item x)
		{
			return x.Id != this.newItemId;
		}

		// Token: 0x0401028F RID: 66191
		public string newItemId;
	}

	// Token: 0x02002EA6 RID: 11942
	[CompilerGenerated]
	public class Class2061
	{
		// Token: 0x060136D0 RID: 79568 RVA: 0x0024AF21 File Offset: 0x00249121
		public bool method_0(Item sellableItem)
		{
			return this.subItem.Id == sellableItem.Id && this.subItem != sellableItem;
		}

		// Token: 0x04010290 RID: 66192
		public Item subItem;
	}

	// Token: 0x02002EA7 RID: 11943
	[CompilerGenerated]
	public class Class2062
	{
		// Token: 0x060136D2 RID: 79570 RVA: 0x0024AF51 File Offset: 0x00249151
		public void method_0(IResult result)
		{
			if (result.Succeed)
			{
				this.TraderAssortmentControllerClass.ClearSellItems();
				this.TraderAssortmentControllerClass.method_5(this.itemReferences);
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.TradeOperationComplete);
			}
			this.TraderAssortmentControllerClass.TransactionInProgress = false;
		}

		// Token: 0x04010291 RID: 66193
		public TraderAssortmentControllerClass TraderAssortmentControllerClass;

		// Token: 0x04010292 RID: 66194
		public TradingItemReference[] itemReferences;
	}
}
