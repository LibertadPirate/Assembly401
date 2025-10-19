using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT;
using EFT.Customization;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001511 RID: 5393
public class TraderClass : IDisposable, IRepairer
{
	// Token: 0x170019FB RID: 6651
	// (get) Token: 0x0600AB5E RID: 43870 RVA: 0x001EA131 File Offset: 0x001E8331
	public string RepairerId
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x170019FC RID: 6652
	// (get) Token: 0x0600AB5F RID: 43871 RVA: 0x001EA139 File Offset: 0x001E8339
	public string LocalizedName
	{
		get
		{
			return this.Settings.Nickname.Localized(null);
		}
	}

	// Token: 0x170019FD RID: 6653
	// (get) Token: 0x0600AB60 RID: 43872 RVA: 0x001EA14C File Offset: 0x001E834C
	public MongoID[] Targets
	{
		get
		{
			return this.Settings.Repair.ExcludedCategories;
		}
	}

	// Token: 0x170019FE RID: 6654
	// (get) Token: 0x0600AB61 RID: 43873 RVA: 0x001EA15E File Offset: 0x001E835E
	public double Standing
	{
		get
		{
			return this.Info.Standing;
		}
	}

	// Token: 0x170019FF RID: 6655
	// (get) Token: 0x0600AB62 RID: 43874 RVA: 0x001EA16B File Offset: 0x001E836B
	public int LoyaltyLevel
	{
		get
		{
			return this.Info.LoyaltyLevel;
		}
	}

	// Token: 0x17001A00 RID: 6656
	// (get) Token: 0x0600AB63 RID: 43875 RVA: 0x001EA178 File Offset: 0x001E8378
	public int MaxLoyaltyLevel
	{
		get
		{
			return this.Info.MaxLoyaltyLevel;
		}
	}

	// Token: 0x17001A01 RID: 6657
	// (get) Token: 0x0600AB64 RID: 43876 RVA: 0x001EA185 File Offset: 0x001E8385
	public float CurrencyCoefficient
	{
		get
		{
			return this.Settings.Repair.CurrencyCoefficient;
		}
	}

	// Token: 0x0600AB65 RID: 43877 RVA: 0x001EA197 File Offset: 0x001E8397
	public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
	{
		return this.Settings.GetAndAssignAvatar(image, cancellationToken);
	}

	// Token: 0x17001A02 RID: 6658
	// (get) Token: 0x0600AB66 RID: 43878 RVA: 0x001EA1A6 File Offset: 0x001E83A6
	public Dictionary<string, double> Dictionary_0
	{
		get
		{
			return this.SupplyData_0.CurrencyCourses;
		}
	}

	// Token: 0x17001A03 RID: 6659
	// (get) Token: 0x0600AB67 RID: 43879 RVA: 0x001EA1B3 File Offset: 0x001E83B3
	public bool AssortmentUpdateTimeout
	{
		get
		{
			return this.DelayBeforeAssortmentUpdate > TimeSpan.Zero;
		}
	}

	// Token: 0x17001A04 RID: 6660
	// (get) Token: 0x0600AB68 RID: 43880 RVA: 0x001EA1C5 File Offset: 0x001E83C5
	public TimeSpan DelayBeforeAssortmentUpdate
	{
		get
		{
			return TimeSpan.FromSeconds(20.0) - (EFTDateTimeClass.UtcNow - this.DateTime_0);
		}
	}

	// Token: 0x17001A05 RID: 6661
	// (get) Token: 0x0600AB69 RID: 43881 RVA: 0x001EA1EA File Offset: 0x001E83EA
	// (set) Token: 0x0600AB6A RID: 43882 RVA: 0x001EA1F2 File Offset: 0x001E83F2
	public TraderAssortmentControllerClass CurrentAssortment { get; set; }

	// Token: 0x17001A06 RID: 6662
	// (get) Token: 0x0600AB6B RID: 43883 RVA: 0x001EA1FB File Offset: 0x001E83FB
	public BackendConfigSettingsClass.TraderSettings Settings { get; }

	// Token: 0x17001A07 RID: 6663
	// (get) Token: 0x0600AB6C RID: 43884 RVA: 0x001EA203 File Offset: 0x001E8403
	public Profile.TraderInfo Info { get; }

	// Token: 0x17001A08 RID: 6664
	// (get) Token: 0x0600AB6D RID: 43885 RVA: 0x001EA20B File Offset: 0x001E840B
	public bool AssortmentLoading
	{
		get
		{
			Task<Result<TraderAssortment>> task_ = this.Task_0;
			if (task_ == null || task_.IsCompleted)
			{
				Task<Result<SupplyData>> task_2 = this.Task_1;
				return task_2 != null && !task_2.IsCompleted;
			}
			return true;
		}
	}

	// Token: 0x0600AB6E RID: 43886 RVA: 0x004FF7EC File Offset: 0x004FD9EC
	public TraderClass(ITraderInteractions trading, Profile.TraderInfo traderInfo)
	{
		this.ITraderInteractions = trading;
		this.Id = traderInfo.Id;
		this.Info = traderInfo;
		this.Settings = this.Info.Settings;
		this.Settings.InitSession(new Func<Task<Texture2D>>(this.method_0));
		StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
		stashItemClass.Grids[0] = new StashGridClass("hideout", 10, 25, true, Array.Empty<ItemFilter>(), stashItemClass);
		this.TraderController = new TraderControllerClass(stashItemClass, this.Id, this.Settings.Nickname.Localized(null), true, EOwnerType.Trader);
	}

	// Token: 0x0600AB6F RID: 43887 RVA: 0x004FF8B0 File Offset: 0x004FDAB0
	public TraderClass.GStruct300? GetAssortmentPrice(StashItemClass stash)
	{
		List<TraderClass.GStruct300> source = stash.Containers.First<EFT.InventoryLogic.IContainer>().Items.Select(new Func<Item, TraderClass.GStruct300?>(this.GetUserItemPrice)).Where(new Func<TraderClass.GStruct300?, bool>(TraderClass.Class2069.class2069_0.method_0)).Select(new Func<TraderClass.GStruct300?, TraderClass.GStruct300>(TraderClass.Class2069.class2069_0.method_1)).ToList<TraderClass.GStruct300>();
		if (!source.Any<TraderClass.GStruct300>())
		{
			return null;
		}
		return new TraderClass.GStruct300?(new TraderClass.GStruct300(new MongoID?(GClass3130.GetCurrencyId(this.Settings.Currency)), source.Sum(new Func<TraderClass.GStruct300, int>(TraderClass.Class2069.class2069_0.method_2))));
	}

	// Token: 0x0600AB70 RID: 43888 RVA: 0x004FF984 File Offset: 0x004FDB84
	public TraderClass.GStruct300? GetUserItemPrice(Item item)
	{
		if (this.SupplyData_0 == null)
		{
			Debug.LogError("supplyData is null");
			return null;
		}
		if (!this.Info.CanBuyItem(item))
		{
			return null;
		}
		MongoID currencyId = GClass3130.GetCurrencyId(this.Settings.Currency);
		double num = FleaTaxCalculatorAbstractClass.CalculateBasePriceForAllItems(item, 0, this.SupplyData_0, this.Settings.BuyerUp);
		num /= this.Dictionary_0[currencyId];
		num = this.Info.ApplyPriceModifier(num);
		num = FleaTaxCalculatorAbstractClass.ApplyCustomPriceIfNeeded(item, num);
		if (num.ApproxEquals(0.0))
		{
			return null;
		}
		return new TraderClass.GStruct300?(new TraderClass.GStruct300(new MongoID?(currencyId), Convert.ToInt32(Math.Floor(num))));
	}

	// Token: 0x0600AB71 RID: 43889 RVA: 0x004FFA50 File Offset: 0x004FDC50
	public int GetItemPriceOnScavSell(Item item, bool allowProhibited)
	{
		if (this.SupplyData_0 == null)
		{
			Debug.LogError("supplyData is null");
			return 0;
		}
		List<Item> list = item.GetAllItems().ToList<Item>();
		double num = 0.0;
		int num2 = 0;
		foreach (Item item2 in list)
		{
			ECurrencyType ecurrencyType;
			if (GClass3130.TryGetCurrencyType(new MongoID?(item2.TemplateId), out ecurrencyType) && ecurrencyType == ECurrencyType.RUB)
			{
				num2 += item2.StackObjectsCount;
			}
			else
			{
				bool flag;
				if (!(flag = this.Info.CanBuyItem(item2.Template)) && !allowProhibited)
				{
					return 0;
				}
				MongoID currencyId = GClass3130.GetCurrencyId(this.Settings.Currency);
				double num3 = FleaTaxCalculatorAbstractClass.CalculateBuyoutBasePriceForSingleItem(item2, 0, this.SupplyData_0, this.Settings.BuyerUp);
				float num4 = (float)this.Settings.ProhibitedItemsSellModifier / 100f;
				if (!flag)
				{
					num3 *= (double)num4;
				}
				num3 /= this.Dictionary_0[currencyId];
				num += num3;
			}
		}
		num = this.Info.ApplyPriceModifier(num);
		num += (double)num2;
		num = FleaTaxCalculatorAbstractClass.ApplyCustomPriceIfNeeded(item, num);
		if (!num.ApproxEquals(0.0))
		{
			return Convert.ToInt32(Math.Floor(num));
		}
		return 0;
	}

	// Token: 0x0600AB72 RID: 43890 RVA: 0x001EA23A File Offset: 0x001E843A
	public Task<IResult> RepairItems(RepairItem repairItem, RepairKitsItemClass draggedRepairKit)
	{
		return this.ITraderInteractions.RepairItemsByTrader(this.Id, repairItem);
	}

	// Token: 0x0600AB73 RID: 43891 RVA: 0x001EA24E File Offset: 0x001E844E
	public Vector2 GetDegradationValues(RepairableComponent repairable, Item item)
	{
		return (item.IsArmorMod() ? 1f : this.GetRepairQuality(item)) * (float)repairable.TemplateDurability * repairable.RepairDegradation;
	}

	// Token: 0x0600AB74 RID: 43892 RVA: 0x001EA279 File Offset: 0x001E8479
	public void InsureItems(string[] items, Callback callback)
	{
		this.ITraderInteractions.InsureItems(items, this.Id, callback);
	}

	// Token: 0x0600AB75 RID: 43893 RVA: 0x004FFBB0 File Offset: 0x004FDDB0
	public Task<IResult> TransferItemsToArena(GClass2334[] items, int transferTax)
	{
		TraderClass.Struct780 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TraderClass = this;
		@struct.items = items;
		@struct.transferTax = transferTax;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderClass.Struct780>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB76 RID: 43894 RVA: 0x004FFC04 File Offset: 0x004FDE04
	public Task RefreshAssortment(bool createIfNotExists, bool ignoreTimeout)
	{
		TraderClass.Struct779 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.TraderClass = this;
		@struct.createIfNotExists = createIfNotExists;
		@struct.ignoreTimeout = ignoreTimeout;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderClass.Struct779>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB77 RID: 43895 RVA: 0x001EA28E File Offset: 0x001E848E
	public float GetRepairQuality(Item item)
	{
		return this.Settings.Repair.Quality;
	}

	// Token: 0x0600AB78 RID: 43896 RVA: 0x001EA2A0 File Offset: 0x001E84A0
	public double GetRepairPriceCoefficient(Item item)
	{
		return this.Info.CurrentLoyalty.RepairPriceCoef;
	}

	// Token: 0x0600AB79 RID: 43897 RVA: 0x001EA2B2 File Offset: 0x001E84B2
	public bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance)
	{
		enhancementChance = 0.0;
		return false;
	}

	// Token: 0x0600AB7A RID: 43898 RVA: 0x004FFC58 File Offset: 0x004FDE58
	public Task<CustomizationOffer[]> GetOffers(EPlayerSide side)
	{
		TraderClass.Class2070 @class = new TraderClass.Class2070();
		@class.TraderClass = this;
		@class.result = new TaskCompletionSource<CustomizationOffer[]>();
		if (Time.time < this.Float_0 + 600f)
		{
			CustomizationOffer[] customizationOffer_ = this.CustomizationOffer_0;
			if (((customizationOffer_ != null) ? customizationOffer_.Length : 0) > 0)
			{
				@class.result.SetResult(this.CustomizationOffer_0);
				goto IL_6E;
			}
		}
		this.ITraderInteractions.GetOffers(this.Id, side, new Callback<CustomizationOffer[]>(@class.method_0));
		IL_6E:
		return @class.result.Task;
	}

	// Token: 0x0600AB7B RID: 43899 RVA: 0x001EA2C0 File Offset: 0x001E84C0
	public void BuyWear(string offerId, IEnumerable<GClass1433> requirements, Callback onFinished)
	{
		this.ITraderInteractions.BuyCustomizationWear(offerId, requirements, onFinished);
	}

	// Token: 0x0600AB7C RID: 43900 RVA: 0x004FFCE0 File Offset: 0x004FDEE0
	public Task ApplyWear(GClass3682[] customizationSuites)
	{
		TraderClass.Struct778 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.TraderClass = this;
		@struct.customizationSuites = customizationSuites;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderClass.Struct778>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB7D RID: 43901 RVA: 0x004FFD2C File Offset: 0x004FDF2C
	public Task<Result<TraderAssortment>> UpdateAssortment(bool ignoreTimeout)
	{
		TraderClass.Struct781 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<TraderAssortment>>.Create();
		@struct.TraderClass = this;
		@struct.ignoreTimeout = ignoreTimeout;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderClass.Struct781>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB7E RID: 43902 RVA: 0x004FFD78 File Offset: 0x004FDF78
	public Task<Texture2D> method_0()
	{
		if (this.Bool_0)
		{
			return Task.FromResult<Texture2D>(null);
		}
		Task<Texture2D> result;
		try
		{
			result = this.ITraderInteractions.LoadAvatar(this.Settings.AvatarURL);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = Task.FromResult<Texture2D>(null);
		}
		return result;
	}

	// Token: 0x0600AB7F RID: 43903 RVA: 0x001EA2D0 File Offset: 0x001E84D0
	public void ResetAssortmentTimeout()
	{
		this.DateTime_0 = DateTime.MinValue;
	}

	// Token: 0x0600AB80 RID: 43904 RVA: 0x001EA2DD File Offset: 0x001E84DD
	public void Dispose()
	{
		this.SupplyData_0 = null;
		Task<Result<TraderAssortment>> task_ = this.Task_0;
		if (task_ != null)
		{
			task_.Dispose();
		}
		Task<Result<SupplyData>> task_2 = this.Task_1;
		if (task_2 != null)
		{
			task_2.Dispose();
		}
		this.Bool_0 = true;
	}

	// Token: 0x0600AB81 RID: 43905 RVA: 0x001EA30F File Offset: 0x001E850F
	public override int GetHashCode()
	{
		return this.Id.GetHashCode();
	}

	// Token: 0x04008A01 RID: 35329
	public readonly BindableEvent AssortmentChanged = new BindableEvent();

	// Token: 0x04008A02 RID: 35330
	public readonly BindableEvent AssortmentLoadingChanged = new BindableEvent();

	// Token: 0x04008A03 RID: 35331
	public readonly TraderControllerClass TraderController;

	// Token: 0x04008A04 RID: 35332
	public readonly string Id;

	// Token: 0x04008A05 RID: 35333
	[NonSerialized]
	public ITraderInteractions ITraderInteractions;

	// Token: 0x04008A06 RID: 35334
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x04008A07 RID: 35335
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008A08 RID: 35336
	[NonSerialized]
	public CustomizationOffer[] CustomizationOffer_0;

	// Token: 0x04008A09 RID: 35337
	[NonSerialized]
	public SupplyData SupplyData_0;

	// Token: 0x04008A0A RID: 35338
	[CompilerGenerated]
	[NonSerialized]
	public TraderAssortmentControllerClass TraderAssortmentControllerClass;

	// Token: 0x04008A0B RID: 35339
	[CompilerGenerated]
	[NonSerialized]
	public BackendConfigSettingsClass.TraderSettings TraderSettings_0;

	// Token: 0x04008A0C RID: 35340
	[CompilerGenerated]
	[NonSerialized]
	public Profile.TraderInfo TraderInfo_0;

	// Token: 0x04008A0D RID: 35341
	[NonSerialized]
	public Task<Result<TraderAssortment>> Task_0;

	// Token: 0x04008A0E RID: 35342
	[NonSerialized]
	public Task<Result<SupplyData>> Task_1;

	// Token: 0x04008A0F RID: 35343
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002EB2 RID: 11954
	public readonly struct GStruct300
	{
		// Token: 0x060136EB RID: 79595 RVA: 0x0024B08E File Offset: 0x0024928E
		public GStruct300(MongoID? currencyId, int amount)
		{
			this.CurrencyId = currencyId;
			this.Amount = amount;
		}

		// Token: 0x040102B8 RID: 66232
		public readonly MongoID? CurrencyId;

		// Token: 0x040102B9 RID: 66233
		public readonly int Amount;
	}

	// Token: 0x02002EB3 RID: 11955
	[CompilerGenerated]
	[Serializable]
	public class Class2069
	{
		// Token: 0x060136EE RID: 79598 RVA: 0x0024B0B2 File Offset: 0x002492B2
		public bool method_0(TraderClass.GStruct300? price)
		{
			return price != null;
		}

		// Token: 0x060136EF RID: 79599 RVA: 0x0024B0BB File Offset: 0x002492BB
		public TraderClass.GStruct300 method_1(TraderClass.GStruct300? price)
		{
			return price.Value;
		}

		// Token: 0x060136F0 RID: 79600 RVA: 0x0024B0C4 File Offset: 0x002492C4
		public int method_2(TraderClass.GStruct300 price)
		{
			return price.Amount;
		}

		// Token: 0x060136F1 RID: 79601 RVA: 0x0024B0CC File Offset: 0x002492CC
		public GClass1852 method_3(MongoID suite)
		{
			return new GClass1852(suite, ECustomizationType.Suite, ECustomizationSource.UnlockedInGame);
		}

		// Token: 0x040102BA RID: 66234
		public static readonly TraderClass.Class2069 class2069_0 = new TraderClass.Class2069();

		// Token: 0x040102BB RID: 66235
		public static Func<TraderClass.GStruct300?, bool> func_0;

		// Token: 0x040102BC RID: 66236
		public static Func<TraderClass.GStruct300?, TraderClass.GStruct300> func_1;

		// Token: 0x040102BD RID: 66237
		public static Func<TraderClass.GStruct300, int> func_2;

		// Token: 0x040102BE RID: 66238
		public static Func<MongoID, GClass1852> func_3;
	}

	// Token: 0x02002EB4 RID: 11956
	[CompilerGenerated]
	public class Class2070
	{
		// Token: 0x060136F3 RID: 79603 RVA: 0x0024B0DE File Offset: 0x002492DE
		public void method_0(Result<CustomizationOffer[]> offers)
		{
			if (offers.ErrorCode == 0)
			{
				this.TraderClass.CustomizationOffer_0 = offers.Value;
				this.TraderClass.Float_0 = Time.time;
			}
			this.result.SetResult(offers.Value);
		}

		// Token: 0x040102BF RID: 66239
		public TraderClass TraderClass;

		// Token: 0x040102C0 RID: 66240
		public TaskCompletionSource<CustomizationOffer[]> result;
	}
}
