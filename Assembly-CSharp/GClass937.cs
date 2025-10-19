using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000821 RID: 2081
public class GClass937
{
	// Token: 0x060043CF RID: 17359 RVA: 0x0037A518 File Offset: 0x00378718
	public GClass937(InventoryController stashController, IEnumerable<TraderClass> traders)
	{
		if (stashController == null)
		{
			throw new ArgumentNullException("stashController");
		}
		this.InventoryController_0 = stashController;
		if (traders != null)
		{
			List<TraderClass> list = traders.ToList<TraderClass>();
			if (list != null)
			{
				this.List_0 = list;
				foreach (TraderClass traderClass in this.List_0)
				{
					if (traderClass.Id.Equals("5935c25fb3acc3127c3d8cd9"))
					{
						this.TraderClass = traderClass;
					}
					if (traderClass.Id.Equals("58330581ace78e27b8b10cee"))
					{
						this.TraderClass_1 = traderClass;
					}
				}
				this.method_0(this.TraderClass);
				this.method_0(this.TraderClass_1);
				return;
			}
		}
		throw new ArgumentNullException("traders");
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x001A4BC4 File Offset: 0x001A2DC4
	public void method_0(TraderClass trader)
	{
		if (trader == null)
		{
			return;
		}
		if (!trader.Info.Unlocked)
		{
			return;
		}
		if (trader.AssortmentLoading)
		{
			return;
		}
		if (trader.AssortmentUpdateTimeout)
		{
			return;
		}
		trader.RefreshAssortment(true, false).HandleExceptions();
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x0037A5EC File Offset: 0x003787EC
	public Task<bool> ApproveAutoExchange(GClass937.GStruct62 exchangeData)
	{
		GClass937.Struct142 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.exchangeData = exchangeData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass937.Struct142>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x0037A630 File Offset: 0x00378830
	public bool method_1(ECurrencyType fromCurrency, ECurrencyType toCurrency, out BarterVariant barterVariant, out TraderAssortmentControllerClass assortment, out Item targetCurrencyItem, out TraderClass outTrader)
	{
		barterVariant = null;
		assortment = null;
		targetCurrencyItem = null;
		outTrader = null;
		GClass3130.GClass3131 gclass;
		if (!GClass3130.CurrencyIndex.TryGetValue(fromCurrency, out gclass))
		{
			return false;
		}
		if (string.IsNullOrEmpty(gclass.Id))
		{
			return false;
		}
		MongoID id = gclass.Id;
		GClass3130.GClass3131 gclass2;
		if (!GClass3130.CurrencyIndex.TryGetValue(toCurrency, out gclass2))
		{
			return false;
		}
		if (string.IsNullOrEmpty(gclass2.Id))
		{
			return false;
		}
		MongoID id2 = gclass2.Id;
		foreach (TraderClass traderClass in this.List_0)
		{
			if (traderClass != null && traderClass.Info.Unlocked && traderClass.CurrentAssortment != null)
			{
				assortment = traderClass.CurrentAssortment;
				IEnumerable<Item> allItems = assortment.TraderController.RootItem.GetAllItems();
				List<Item> list = new List<Item>();
				foreach (Item item in allItems)
				{
					if (!(item.TemplateId != id2))
					{
						list.Add(item);
					}
				}
				foreach (Item item2 in list)
				{
					BarterScheme schemeForItem = assortment.GetSchemeForItem(item2);
					if (schemeForItem != null)
					{
						foreach (BarterVariant barterVariant2 in schemeForItem)
						{
							if (barterVariant2.Count == 1 && !(barterVariant2[0]._tpl != id))
							{
								barterVariant = barterVariant2;
								targetCurrencyItem = item2;
								outTrader = traderClass;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x0037A874 File Offset: 0x00378A74
	public Task<bool> ExchangeCurrency(ECurrencyType targetCurrency, int amountToBuy)
	{
		GClass937.Struct143 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass937_0 = this;
		@struct.targetCurrency = targetCurrency;
		@struct.amountToBuy = amountToBuy;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass937.Struct143>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060043D4 RID: 17364 RVA: 0x0037A8C8 File Offset: 0x00378AC8
	public bool CanPurchaseWithAutoExchange(Dictionary<ECurrencyType, int> requirements, out GClass937.GStruct62 autoExchangeData)
	{
		autoExchangeData = default(GClass937.GStruct62);
		if (requirements == null)
		{
			return false;
		}
		int num;
		if (requirements.TryGetValue(ECurrencyType.RUB, out num) && num > 0 && this.method_3(ECurrencyType.RUB) < num)
		{
			return false;
		}
		int num2 = 0;
		foreach (ECurrencyType ecurrencyType in new ECurrencyType[]
		{
			ECurrencyType.USD,
			ECurrencyType.EUR
		})
		{
			int num3;
			if (requirements.TryGetValue(ecurrencyType, out num3) && num3 > 0 && this.method_3(ecurrencyType) < num3)
			{
				num2++;
			}
		}
		if (num2 > 1)
		{
			return false;
		}
		foreach (ECurrencyType ecurrencyType2 in new ECurrencyType[]
		{
			ECurrencyType.USD,
			ECurrencyType.EUR
		})
		{
			int num4;
			if (requirements.TryGetValue(ecurrencyType2, out num4) && num4 > 0)
			{
				int num5 = this.method_3(ecurrencyType2);
				if (num5 < num4)
				{
					int num6 = num4 - num5;
					int priceToAutoExchange;
					TraderClass exchangeTrader;
					if (!this.method_2(ecurrencyType2, num6, out priceToAutoExchange, out exchangeTrader))
					{
						return false;
					}
					autoExchangeData = new GClass937.GStruct62
					{
						CurrencyToAutoExchange = ecurrencyType2,
						AmountToAutoExchange = num6,
						PriceToAutoExchange = priceToAutoExchange,
						ExchangeTrader = exchangeTrader,
						ExistingAmount = num5
					};
					return true;
				}
			}
		}
		return true;
	}

	// Token: 0x060043D5 RID: 17365 RVA: 0x0037A9E4 File Offset: 0x00378BE4
	public bool CanPurchaseAssortmentWithAutoExchange(TraderAssortmentControllerClass purchaseAssortment, out GClass937.GStruct62 autoExchangeData)
	{
		autoExchangeData = default(GClass937.GStruct62);
		if (purchaseAssortment == null)
		{
			return false;
		}
		if (purchaseAssortment.IsValid)
		{
			return true;
		}
		if (purchaseAssortment.CurrentRequisites.Count != 1)
		{
			return false;
		}
		GClass2571 gclass = purchaseAssortment.CurrentRequisites[0];
		ECurrencyType ecurrencyType;
		if (!GClass3130.TryGetCurrencyType(new MongoID?(gclass.RequiredItem.TemplateId), out ecurrencyType))
		{
			return false;
		}
		if (ecurrencyType != ECurrencyType.USD && ecurrencyType != ECurrencyType.EUR)
		{
			return false;
		}
		int requiredItemsCount = gclass.RequiredItemsCount;
		int num = this.method_3(ecurrencyType);
		if (num >= requiredItemsCount)
		{
			return false;
		}
		int num2 = requiredItemsCount - num;
		int priceToAutoExchange;
		TraderClass exchangeTrader;
		if (!this.method_2(ecurrencyType, num2, out priceToAutoExchange, out exchangeTrader))
		{
			return false;
		}
		autoExchangeData = new GClass937.GStruct62
		{
			CurrencyToAutoExchange = ecurrencyType,
			AmountToAutoExchange = num2,
			PriceToAutoExchange = priceToAutoExchange,
			ExchangeTrader = exchangeTrader,
			ExistingAmount = num
		};
		return true;
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x0037AAB0 File Offset: 0x00378CB0
	public bool method_2(ECurrencyType targetCurrency, int amountToExchange, out int priceAmount, out TraderClass exchangeTrader)
	{
		priceAmount = 0;
		exchangeTrader = null;
		if (amountToExchange <= 0)
		{
			return false;
		}
		BarterVariant barterVariant;
		TraderAssortmentControllerClass traderAssortmentControllerClass;
		Item item;
		if (!this.method_1(ECurrencyType.RUB, targetCurrency, out barterVariant, out traderAssortmentControllerClass, out item, out exchangeTrader))
		{
			return false;
		}
		int num = (int)Math.Ceiling(barterVariant[0].count * (double)amountToExchange);
		if (this.method_3(ECurrencyType.RUB) < num)
		{
			return false;
		}
		if (!item.UnlimitedCount && item.StackObjectsCount < amountToExchange)
		{
			return false;
		}
		if (item.BuyRestrictionMax > 0 && item.BuyRestrictionCurrent + amountToExchange > item.BuyRestrictionMax)
		{
			return false;
		}
		priceAmount = num;
		return true;
	}

	// Token: 0x060043D7 RID: 17367 RVA: 0x0037AB34 File Offset: 0x00378D34
	public int method_3(ECurrencyType currencyType)
	{
		InventoryController inventoryController_ = this.InventoryController_0;
		if (((inventoryController_ != null) ? inventoryController_.Inventory : null) == null)
		{
			return 0;
		}
		return GClass3373.GetMoneySums(this.InventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys).GetValueOrDefault(currencyType, 0);
	}

	// Token: 0x040037BA RID: 14266
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x040037BB RID: 14267
	[NonSerialized]
	public TraderClass TraderClass;

	// Token: 0x040037BC RID: 14268
	[NonSerialized]
	public TraderClass TraderClass_1;

	// Token: 0x040037BD RID: 14269
	[NonSerialized]
	public List<TraderClass> List_0;

	// Token: 0x02002506 RID: 9478
	public struct GStruct62 : IEquatable<GClass937.GStruct62>
	{
		// Token: 0x06011619 RID: 71193 RVA: 0x0065D9AC File Offset: 0x0065BBAC
		public bool Equals(GClass937.GStruct62 other)
		{
			return this.CurrencyToAutoExchange == other.CurrencyToAutoExchange && this.AmountToAutoExchange == other.AmountToAutoExchange && this.PriceToAutoExchange == other.PriceToAutoExchange && object.Equals(this.ExchangeTrader, other.ExchangeTrader) && this.ExistingAmount == other.ExistingAmount;
		}

		// Token: 0x0601161A RID: 71194 RVA: 0x0065DA08 File Offset: 0x0065BC08
		public override bool Equals(object obj)
		{
			if (obj is GClass937.GStruct62)
			{
				GClass937.GStruct62 other = (GClass937.GStruct62)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0601161B RID: 71195 RVA: 0x00234972 File Offset: 0x00232B72
		public override int GetHashCode()
		{
			return HashCode.Combine<int, int, int, TraderClass, int>((int)this.CurrencyToAutoExchange, this.AmountToAutoExchange, this.PriceToAutoExchange, this.ExchangeTrader, this.ExistingAmount);
		}

		// Token: 0x0400DABD RID: 55997
		public ECurrencyType CurrencyToAutoExchange;

		// Token: 0x0400DABE RID: 55998
		public int ExistingAmount;

		// Token: 0x0400DABF RID: 55999
		public int AmountToAutoExchange;

		// Token: 0x0400DAC0 RID: 56000
		public int PriceToAutoExchange;

		// Token: 0x0400DAC1 RID: 56001
		public TraderClass ExchangeTrader;
	}

	// Token: 0x02002507 RID: 9479
	[CompilerGenerated]
	[Serializable]
	public class Class583
	{
		// Token: 0x0601161E RID: 71198 RVA: 0x002349AB File Offset: 0x00232BAB
		public IEnumerable<Item> method_0(KeyValuePair<Item, LocationInGrid> x)
		{
			return x.Key.GetAllItems();
		}

		// Token: 0x0601161F RID: 71199 RVA: 0x002349B9 File Offset: 0x00232BB9
		public bool method_1(Item item)
		{
			return item.IsExchangeable(true);
		}

		// Token: 0x0400DAC2 RID: 56002
		public static readonly GClass937.Class583 class583_0 = new GClass937.Class583();

		// Token: 0x0400DAC3 RID: 56003
		public static Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>> func_0;

		// Token: 0x0400DAC4 RID: 56004
		public static Func<Item, bool> func_1;
	}
}
