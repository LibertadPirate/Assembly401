using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020013CF RID: 5071
public class GClass2434 : GClass2431, IHideoutConsumer
{
	// Token: 0x1400026D RID: 621
	// (add) Token: 0x0600A2C0 RID: 41664 RVA: 0x004E9A18 File Offset: 0x004E7C18
	// (remove) Token: 0x0600A2C1 RID: 41665 RVA: 0x004E9A50 File Offset: 0x004E7C50
	public event Action<Item, int> OnConsumableItemChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Item, int> action = this.action_8;
			Action<Item, int> action2;
			do
			{
				action2 = action;
				Action<Item, int> value2 = (Action<Item, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item, int> action = this.action_8;
			Action<Item, int> action2;
			do
			{
				action2 = action;
				Action<Item, int> value2 = (Action<Item, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001812 RID: 6162
	// (get) Token: 0x0600A2C2 RID: 41666 RVA: 0x001E4278 File Offset: 0x001E2478
	// (set) Token: 0x0600A2C3 RID: 41667 RVA: 0x001E4280 File Offset: 0x001E2480
	public GClass2418 ResourceConsumer { get; set; }

	// Token: 0x17001813 RID: 6163
	// (get) Token: 0x0600A2C4 RID: 41668 RVA: 0x001E4289 File Offset: 0x001E2489
	public Item[] Item_0
	{
		get
		{
			HideoutClass gclass2423_ = base.HideoutClass;
			object templateIdFilter;
			if (this.SlotItemTemplate == null)
			{
				templateIdFilter = null;
			}
			else
			{
				(templateIdFilter = new MongoID[1])[0] = this.SlotItemTemplate.Value;
			}
			return gclass2423_.GetAvailableItemsByFilter<Item>(templateIdFilter, null, false).ToArray<Item>();
		}
	}

	// Token: 0x17001814 RID: 6164
	// (get) Token: 0x0600A2C5 RID: 41669 RVA: 0x004E9A88 File Offset: 0x004E7C88
	public override ICompleteItemsStorage CompleteItemsStorage
	{
		get
		{
			ICompleteItemsStorage result;
			if ((result = this.ICompleteItemsStorage) == null)
			{
				result = (this.ICompleteItemsStorage = new GClass2445());
			}
			return result;
		}
	}

	// Token: 0x17001815 RID: 6165
	// (get) Token: 0x0600A2C6 RID: 41670 RVA: 0x001E42C5 File Offset: 0x001E24C5
	// (set) Token: 0x0600A2C7 RID: 41671 RVA: 0x001E42CD File Offset: 0x001E24CD
	public virtual int InstalledSuppliesCount
	{
		get
		{
			return this.Int_1;
		}
		set
		{
			if (this.Int_1 == value)
			{
				return;
			}
			this.Int_1 = value;
			this.Single_0 = (float)((value == 0) ? 0 : 1);
		}
	}

	// Token: 0x17001816 RID: 6166
	// (get) Token: 0x0600A2C8 RID: 41672 RVA: 0x001E42EE File Offset: 0x001E24EE
	// (set) Token: 0x0600A2C9 RID: 41673 RVA: 0x001E42F6 File Offset: 0x001E24F6
	public float Single_0
	{
		get
		{
			return this.Float_3;
		}
		set
		{
			if (Mathf.Abs(this.Float_3 - value) < Mathf.Epsilon)
			{
				return;
			}
			this.Float_3 = value;
			base.method_11();
			this.SetDetailsData();
		}
	}

	// Token: 0x17001817 RID: 6167
	// (get) Token: 0x0600A2CA RID: 41674 RVA: 0x001E4320 File Offset: 0x001E2520
	public int MaxSuppliesCount
	{
		get
		{
			GClass2420[] supplyItems = this.ResourceConsumer.SupplyItems;
			if (supplyItems == null)
			{
				return 0;
			}
			return supplyItems.Length;
		}
	}

	// Token: 0x17001818 RID: 6168
	// (get) Token: 0x0600A2CB RID: 41675 RVA: 0x001E4335 File Offset: 0x001E2535
	public int AvailableItemsCount
	{
		get
		{
			Item[] item_ = this.Item_0;
			if (item_ == null)
			{
				return 0;
			}
			return item_.Length;
		}
	}

	// Token: 0x17001819 RID: 6169
	// (get) Token: 0x0600A2CC RID: 41676 RVA: 0x001E4345 File Offset: 0x001E2545
	public override bool IsWorking
	{
		get
		{
			return base.IsWorking && this.ResourceConsumer.IsWorking && !this.CompleteItemsStorage.Fulfilled;
		}
	}

	// Token: 0x0600A2CD RID: 41677 RVA: 0x004E9AB0 File Offset: 0x004E7CB0
	public override void SetDetailsData()
	{
		if (base.ProducingItems.Any<KeyValuePair<string, GClass2438>>() && !this.CompleteItemsStorage.Fulfilled)
		{
			this.Gclass2448_1.IsActive = true;
			int time;
			if (!this.IsWorking)
			{
				float num = this.Single_0.ApproxEquals(0f) ? 1f : this.Single_0;
				float num2 = this.Gclass2440_0.productionTime / num;
				time = Mathf.CeilToInt((float)(1.0 - base.ClosestToEndProducingItem.Progress) * num2);
			}
			else
			{
				time = base.ProducingItems.Min(new Func<KeyValuePair<string, GClass2438>, int>(GClass2434.Class1935.class1935_0.method_0));
			}
			this.Gclass2448_1.Time = time;
			return;
		}
		this.Gclass2448_1.IsActive = false;
	}

	// Token: 0x1700181A RID: 6170
	// (get) Token: 0x0600A2CE RID: 41678 RVA: 0x001E436C File Offset: 0x001E256C
	// (set) Token: 0x0600A2CF RID: 41679 RVA: 0x001E437B File Offset: 0x001E257B
	public override float ProductionSpeedCoefficient
	{
		get
		{
			return this.Float_0 * this.Single_0;
		}
		set
		{
			base.ProductionSpeedCoefficient = value;
			this.method_13();
		}
	}

	// Token: 0x0600A2D0 RID: 41680 RVA: 0x001E438A File Offset: 0x001E258A
	public override bool CanStartByProductionCount()
	{
		return !this.CompleteItemsStorage.Fulfilled;
	}

	// Token: 0x1700181B RID: 6171
	// (get) Token: 0x0600A2D1 RID: 41681 RVA: 0x001E439A File Offset: 0x001E259A
	// (set) Token: 0x0600A2D2 RID: 41682 RVA: 0x001E43AF File Offset: 0x001E25AF
	public override bool CanStart
	{
		get
		{
			return base.CanStart && this.Gclass2440_0 != null;
		}
		set
		{
			if (base.CanStart == value)
			{
				return;
			}
			base.CanStart = value;
			if (value)
			{
				this.method_15();
			}
		}
	}

	// Token: 0x1700181C RID: 6172
	// (get) Token: 0x0600A2D3 RID: 41683 RVA: 0x001E43CB File Offset: 0x001E25CB
	// (set) Token: 0x0600A2D4 RID: 41684 RVA: 0x001E43D3 File Offset: 0x001E25D3
	public GClass1838 Slots { get; set; }

	// Token: 0x1700181D RID: 6173
	// (get) Token: 0x0600A2D5 RID: 41685 RVA: 0x001E43DC File Offset: 0x001E25DC
	// (set) Token: 0x0600A2D6 RID: 41686 RVA: 0x001E43E4 File Offset: 0x001E25E4
	public bool Changeable { get; set; }

	// Token: 0x1700181E RID: 6174
	// (get) Token: 0x0600A2D7 RID: 41687 RVA: 0x001E43ED File Offset: 0x001E25ED
	public BarterItemItemClass[] UsingItems
	{
		get
		{
			return this.ResourceConsumer.UsingItems;
		}
	}

	// Token: 0x1700181F RID: 6175
	// (get) Token: 0x0600A2D8 RID: 41688 RVA: 0x001E43FA File Offset: 0x001E25FA
	public float Consumption
	{
		get
		{
			return this.ResourceConsumer.ResultConsumption;
		}
	}

	// Token: 0x17001820 RID: 6176
	// (get) Token: 0x0600A2D9 RID: 41689 RVA: 0x001E4407 File Offset: 0x001E2607
	public float ConsumptionReduction
	{
		get
		{
			return this.ResourceConsumer.ConsumptionReduction;
		}
	}

	// Token: 0x0600A2DA RID: 41690 RVA: 0x001E4414 File Offset: 0x001E2614
	public override bool ShouldCreateProductionItemOnInit(HideoutProductionsDataClass productionData, ProductionBuildAbstractClass activeScheme)
	{
		return activeScheme != null;
	}

	// Token: 0x0600A2DB RID: 41691 RVA: 0x004E9B84 File Offset: 0x004E7D84
	public override void InitAreaDataLate(AreaData data)
	{
		base.InitAreaDataLate(data);
		this.Gclass2440_0 = (base.Schemes.Values.FirstOrDefault<ProductionBuildAbstractClass>() as GClass2440);
		this.Changeable = !data.Template.TakeFromSlotLocked;
		this.Slots = data.Template.AreaBehaviour.Slots;
		GClass1838 slots = this.Slots;
		this.SlotItemTemplate = ((slots != null) ? new MongoID?(slots.Filters.FirstOrDefault<MongoID>()) : null);
		if (this.ResourceConsumer == null)
		{
			this.ResourceConsumer = new GClass2418
			{
				IsOn = false
			};
			this.ResourceConsumer.OnItemResourceEnded += this.method_14;
			this.ResourceConsumer.StateChanged += this.method_12;
			this.method_12();
		}
		this.ResourceConsumer.UpdateSlotsData(data.Template.AreaBehaviour.Slots);
		GClass2440 gclass2440_ = this.Gclass2440_0;
		object obj;
		if (gclass2440_ == null)
		{
			obj = null;
		}
		else
		{
			Requirement[] requirements = gclass2440_.requirements;
			if (requirements == null)
			{
				obj = null;
			}
			else
			{
				obj = requirements.FirstOrDefault(new Func<Requirement, bool>(GClass2434.Class1935.class1935_0.method_1));
			}
		}
		ResourceRequirement resourceRequirement = obj as ResourceRequirement;
		this.Float_2 = ((resourceRequirement == null) ? 0f : ((float)resourceRequirement.Resource / this.Gclass2440_0.productionTime));
		this.method_13();
		this.ResourceConsumer.IsOn = !this.CompleteItemsStorage.Fulfilled;
	}

	// Token: 0x0600A2DC RID: 41692 RVA: 0x001E441A File Offset: 0x001E261A
	public override void UpdateProductionTimeReduction(float value)
	{
		base.UpdateProductionTimeReduction(value);
		this.method_13();
	}

	// Token: 0x0600A2DD RID: 41693 RVA: 0x001E4429 File Offset: 0x001E2629
	public override void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
	{
		base.ApplySkillsAndBuffsOnInit(skillManager);
		if (!(this is GClass2435))
		{
			this.UpdateProductionTimeReduction(skillManager.ContinueCraftTimeReduce);
		}
	}

	// Token: 0x0600A2DE RID: 41694 RVA: 0x001E444B File Offset: 0x001E264B
	public void method_12()
	{
		base.AreaData_0.SetProductionState(this.IsWorking);
		base.method_10();
	}

	// Token: 0x0600A2DF RID: 41695 RVA: 0x004E9CF8 File Offset: 0x004E7EF8
	public void method_13()
	{
		float num = base.Boolean_0 ? 1f : this.ReductionCoefficient;
		this.ResourceConsumer.Consumption = this.Float_2 * this.Float_0 / num;
		this.method_12();
	}

	// Token: 0x0600A2E0 RID: 41696 RVA: 0x004E9D3C File Offset: 0x004E7F3C
	public void method_14(Item item, int index)
	{
		int num = this.ResourceConsumer.UsingItems.Length;
		BarterItemItemClass[] array = new BarterItemItemClass[num];
		Array.Copy(this.ResourceConsumer.UsingItems, array, num);
		array[index] = null;
		this.ResourceConsumer.SetItems(array);
		this.InstalledSuppliesCount = this.UsingItems.Count(new Func<BarterItemItemClass, bool>(GClass2434.Class1935.class1935_0.method_2));
		Action<Item, int> action = this.action_8;
		if (action != null)
		{
			action(array[index], index);
		}
		base.method_8();
	}

	// Token: 0x0600A2E1 RID: 41697 RVA: 0x004E9DCC File Offset: 0x004E7FCC
	public override void InitInfo(GClass2204 areaInfo)
	{
		base.InitInfo(areaInfo);
		this.InstalledSuppliesCount = 0;
		BarterItemItemClass[] array = new BarterItemItemClass[areaInfo.Slots.Length];
		for (int i = 0; i < areaInfo.Slots.Length; i++)
		{
			GClass2426 gclass = areaInfo.Slots[i];
			FlatItemsDataClass[] items = gclass.Items;
			bool flag;
			if (items == null)
			{
				flag = true;
			}
			else
			{
				flag = !items.Any(new Func<FlatItemsDataClass, bool>(GClass2434.Class1935.class1935_0.method_3));
			}
			if (!flag)
			{
				Item value = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(gclass.Items, false, null).Items.FirstOrDefault<KeyValuePair<string, Item>>().Value;
				array[i] = (value as BarterItemItemClass);
				int installedSuppliesCount = this.InstalledSuppliesCount;
				this.InstalledSuppliesCount = installedSuppliesCount + 1;
			}
		}
		this.ResourceConsumer.SetItems(array);
	}

	// Token: 0x0600A2E2 RID: 41698 RVA: 0x001E4464 File Offset: 0x001E2664
	public void InstallConsumableItems(BarterItemItemClass[] installedSupplies)
	{
		throw new NotImplementedException("It's permanent producer. You should use InstallSupplySlot method here");
	}

	// Token: 0x0600A2E3 RID: 41699 RVA: 0x004E9E9C File Offset: 0x004E809C
	public bool InstallSupplySlot(Item item, int slotIndex)
	{
		if (this.ResourceConsumer.UsingItems[slotIndex] != null && !base.HideoutClass.TakeItemsFromAreaSlot(base.AreaType, slotIndex, this.SlotItemTemplate.Value, null))
		{
			return false;
		}
		if (item != null)
		{
			base.HideoutClass.PutItemInAreaSlot(base.AreaType, slotIndex, item, 1);
		}
		BarterItemItemClass[] array = this.ResourceConsumer.UsingItems.ToArray<BarterItemItemClass>();
		array[slotIndex] = (item as BarterItemItemClass);
		this.ResourceConsumer.SetItems(array);
		this.InstalledSuppliesCount = this.ResourceConsumer.UsingItems.Count(new Func<BarterItemItemClass, bool>(GClass2434.Class1935.class1935_0.method_4));
		if (this.ResourceConsumer.CanWork && !base.ProducingItems.Any<KeyValuePair<string, GClass2438>>())
		{
			this.StartProducing(this.Gclass2440_0);
		}
		base.AreaData_0.Template.AreaBehaviour.PlaySound(EAreaActivityType.ItemInstall);
		return true;
	}

	// Token: 0x0600A2E4 RID: 41700 RVA: 0x004E9F8C File Offset: 0x004E818C
	public override void StartProducing(ProductionBuildAbstractClass scheme)
	{
		if (!this.method_16())
		{
			return;
		}
		base.HideoutClass.StartContinuousProduction(scheme._id);
		GClass2438 producingItem = scheme.GetProducingItem(this.ProductionSpeedCoefficient, this.ReductionCoefficient);
		this.AddProducingItem(producingItem);
		this.Gclass2448_1.IsActive = true;
		this.Gclass2448_1.Time = producingItem.EstimatedTimeInt;
		base.method_7(producingItem);
	}

	// Token: 0x0600A2E5 RID: 41701 RVA: 0x004E9FF4 File Offset: 0x004E81F4
	public override bool PreUpdate(float deltaTime)
	{
		if (!base.PreUpdate(deltaTime))
		{
			return false;
		}
		float num = base.ProducingItems.Max(new Func<KeyValuePair<string, GClass2438>, float>(GClass2434.Class1935.class1935_0.method_5));
		float deltaTime2 = (num >= deltaTime) ? deltaTime : num;
		return this.ResourceConsumer.Work(deltaTime2);
	}

	// Token: 0x0600A2E6 RID: 41702 RVA: 0x001E4470 File Offset: 0x001E2670
	public void method_15()
	{
		this.StartProducing(this.Gclass2440_0);
	}

	// Token: 0x0600A2E7 RID: 41703 RVA: 0x004EA04C File Offset: 0x004E824C
	public bool method_16()
	{
		if (this.Gclass2440_0 != null && !base.ProducingItems.Any<KeyValuePair<string, GClass2438>>() && this.ResourceConsumer.CanWork && this.CanStart && this.InstalledSuppliesCount > 0 && !this.CompleteItemsStorage.Fulfilled)
		{
			if (base.GetProductionState(this.Gclass2440_0._id) != EProductionState.Error)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600A2E8 RID: 41704 RVA: 0x004EA0B4 File Offset: 0x004E82B4
	public override void BeforeProductionComplete(string doneItemId)
	{
		if (this.Gclass2440_0 == null)
		{
			return;
		}
		if (this.CompleteItemsStorage.GetItemsCount(this.Gclass2440_0._id) == 0)
		{
			return;
		}
		this.Dictionary_1[doneItemId].ResetProgress();
		base.method_5();
		this.SetDetailsData();
		this.ResourceConsumer.IsOn = !this.CompleteItemsStorage.Fulfilled;
	}

	// Token: 0x0600A2E9 RID: 41705 RVA: 0x001E447E File Offset: 0x001E267E
	public override void OnError()
	{
		base.OnError();
		this.ResourceConsumer.IsOn = false;
	}

	// Token: 0x0600A2EA RID: 41706 RVA: 0x004EA11C File Offset: 0x004E831C
	public override void GetItems(string schemeId)
	{
		GClass2438 gclass;
		if (this.CompleteItemsStorage.Fulfilled && base.ProducingItems.TryGetValue(schemeId, out gclass) && gclass != null)
		{
			gclass.ResetProgress();
		}
		base.GetItems(schemeId);
		this.ResourceConsumer.IsOn = !this.CompleteItemsStorage.Fulfilled;
	}

	// Token: 0x0600A2EB RID: 41707 RVA: 0x001E4492 File Offset: 0x001E2692
	public override void AddProducingItem(GClass2438 item)
	{
		base.AddProducingItem(item);
		this.ResourceConsumer.IsOn = (base.ProducingItems.Count > 0);
	}

	// Token: 0x0600A2EC RID: 41708 RVA: 0x001E44B4 File Offset: 0x001E26B4
	public override void SetAdditionalProductionLimit(int extraSlotsCount)
	{
		base.SetAdditionalProductionLimit(extraSlotsCount);
		this.ResourceConsumer.IsOn = !this.CompleteItemsStorage.Fulfilled;
	}

	// Token: 0x0400845A RID: 33882
	[CompilerGenerated]
	private Action<Item, int> action_8;

	// Token: 0x0400845B RID: 33883
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400845C RID: 33884
	[NonSerialized]
	public GClass2440 Gclass2440_0;

	// Token: 0x0400845D RID: 33885
	[CompilerGenerated]
	[NonSerialized]
	public GClass2418 Gclass2418_0;

	// Token: 0x0400845E RID: 33886
	public MongoID? SlotItemTemplate;

	// Token: 0x0400845F RID: 33887
	[NonSerialized]
	public int Int_1;

	// Token: 0x04008460 RID: 33888
	[NonSerialized]
	public float Float_3;

	// Token: 0x04008461 RID: 33889
	[CompilerGenerated]
	[NonSerialized]
	public GClass1838 Gclass1838_0;

	// Token: 0x04008462 RID: 33890
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x02002D95 RID: 11669
	[CompilerGenerated]
	[Serializable]
	public class Class1935
	{
		// Token: 0x06013402 RID: 78850 RVA: 0x00249061 File Offset: 0x00247261
		public int method_0(KeyValuePair<string, GClass2438> x)
		{
			return x.Value.EstimatedTimeInt;
		}

		// Token: 0x06013403 RID: 78851 RVA: 0x0024906F File Offset: 0x0024726F
		public bool method_1(Requirement req)
		{
			return req is ResourceRequirement;
		}

		// Token: 0x06013404 RID: 78852 RVA: 0x0024907A File Offset: 0x0024727A
		public bool method_2(BarterItemItemClass installed)
		{
			return installed != null;
		}

		// Token: 0x06013405 RID: 78853 RVA: 0x00249080 File Offset: 0x00247280
		public bool method_3(FlatItemsDataClass slotItem)
		{
			return slotItem != null;
		}

		// Token: 0x06013406 RID: 78854 RVA: 0x00249086 File Offset: 0x00247286
		public bool method_4(BarterItemItemClass x)
		{
			return x != null;
		}

		// Token: 0x06013407 RID: 78855 RVA: 0x0024908C File Offset: 0x0024728C
		public float method_5(KeyValuePair<string, GClass2438> x)
		{
			return x.Value.EstimatedTimeLeft;
		}

		// Token: 0x0400FE3B RID: 65083
		public static readonly GClass2434.Class1935 class1935_0 = new GClass2434.Class1935();

		// Token: 0x0400FE3C RID: 65084
		public static Func<KeyValuePair<string, GClass2438>, int> func_0;

		// Token: 0x0400FE3D RID: 65085
		public static Func<Requirement, bool> func_1;

		// Token: 0x0400FE3E RID: 65086
		public static Func<BarterItemItemClass, bool> func_2;

		// Token: 0x0400FE3F RID: 65087
		public static Func<FlatItemsDataClass, bool> func_3;

		// Token: 0x0400FE40 RID: 65088
		public static Func<BarterItemItemClass, bool> func_4;

		// Token: 0x0400FE41 RID: 65089
		public static Func<KeyValuePair<string, GClass2438>, float> func_5;
	}
}
