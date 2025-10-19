using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000742 RID: 1858
public class GClass906 : GInterface37
{
	// Token: 0x170009BF RID: 2495
	// (get) Token: 0x06003DCF RID: 15823 RVA: 0x001A08D5 File Offset: 0x0019EAD5
	public List<GClass904> RepairKitsCollections { get; }

	// Token: 0x170009C0 RID: 2496
	// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x001A08DD File Offset: 0x0019EADD
	public IEnumerable<IRepairer> Repairers
	{
		get
		{
			GClass906.Class533 @class = new GClass906.Class533(-2);
			@class.gclass906_0 = this;
			return @class;
		}
	}

	// Token: 0x170009C1 RID: 2497
	// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x001A08ED File Offset: 0x0019EAED
	// (set) Token: 0x06003DD2 RID: 15826 RVA: 0x001A08F5 File Offset: 0x0019EAF5
	public IRepairer CurrentRepairer { get; set; }

	// Token: 0x06003DD3 RID: 15827 RVA: 0x003649B4 File Offset: 0x00362BB4
	public GClass906(Item item, RepairControllerClass repairController)
	{
		this.Item_0 = item;
		this.RepairControllerClass = repairController;
		ArmorHolderComponent armorHolderComponent;
		if (!item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
		{
			throw new ArgumentException();
		}
		List<Item> list = item.GetItemComponentsInChildren(true).Select(new Func<RepairableComponent, Item>(GClass906.Class530.class530_0.method_0)).OrderBy(new Func<Item, int>(this.method_0)).ToList<Item>();
		this.Class528_0 = list.Select(new Func<Item, GClass906.Class528>(GClass906.Class530.class530_0.method_1)).Where(new Func<GClass906.Class528, bool>(GClass906.Class530.class530_0.method_2)).ToArray<GClass906.Class528>();
		this.List_1 = repairController.TraderRepairers.Where(new Func<TraderClass, bool>(this.method_3)).OfType<IRepairer>().ToList<IRepairer>();
		this.RepairKitsCollections = new List<GClass904>();
		this.RepairKitsCollections.AddRange(repairController.GetSuitableRepairersCollections(list));
		this.CurrentRepairer = this.Repairers.FirstOrDefault<IRepairer>();
	}

	// Token: 0x06003DD4 RID: 15828 RVA: 0x00364AD0 File Offset: 0x00362CD0
	public int method_0(Item item)
	{
		ArmorComponent armorComponent;
		if (!item.TryGetItemComponent<ArmorComponent>(out armorComponent))
		{
			return 0;
		}
		GClass3391 gclass = item.CurrentAddress as GClass3391;
		if (gclass != null && !gclass.Slot.Locked)
		{
			return -100;
		}
		foreach (EBodyPartColliderType ebodyPartColliderType in armorComponent.ArmorColliders)
		{
			if (ebodyPartColliderType == EBodyPartColliderType.HeadCommon)
			{
				return -30;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.ParietalHead)
			{
				return -29;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.Eyes)
			{
				return -28;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.Jaw)
			{
				return -27;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RibcageUp)
			{
				return -26;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RibcageLow)
			{
				return -25;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.BackHead)
			{
				return -24;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.Ears)
			{
				return -23;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.NeckFront)
			{
				return -22;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.SpineTop)
			{
				return -21;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.SpineDown)
			{
				return -20;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.NeckBack)
			{
				return -19;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.Pelvis)
			{
				return -18;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.PelvisBack)
			{
				return -17;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightSideChestUp)
			{
				return -16;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftSideChestUp)
			{
				return -15;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightSideChestDown)
			{
				return -14;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftSideChestDown)
			{
				return -13;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightUpperArm)
			{
				return -12;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftUpperArm)
			{
				return -11;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightForearm)
			{
				return -10;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftForearm)
			{
				return -9;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightThigh)
			{
				return -8;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftThigh)
			{
				return -7;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.RightCalf)
			{
				return -6;
			}
			if (ebodyPartColliderType == EBodyPartColliderType.LeftCalf)
			{
				return -5;
			}
		}
		return 0;
	}

	// Token: 0x06003DD5 RID: 15829 RVA: 0x00364D04 File Offset: 0x00362F04
	public void AddRepairKitToRepairers(RepairKitsItemClass repairKit)
	{
		using (List<GClass904>.Enumerator enumerator = this.RepairKitsCollections.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.AddRepairKit(repairKit))
				{
					return;
				}
			}
		}
		this.RepairKitsCollections.Insert(0, this.RepairControllerClass.CreateRepairKitsCollection(repairKit));
	}

	// Token: 0x06003DD6 RID: 15830 RVA: 0x00364D74 File Offset: 0x00362F74
	public bool TryGetEnhancementChance(float repairAmount, out double enhancementChance)
	{
		GClass906.Class531 @class = new GClass906.Class531();
		@class.gclass906_0 = this;
		@class.repairAmount = repairAmount;
		@class.any = false;
		enhancementChance = this.Class528_0.Average(new Func<GClass906.Class528, double>(@class.method_0));
		return @class.any;
	}

	// Token: 0x06003DD7 RID: 15831 RVA: 0x00364DBC File Offset: 0x00362FBC
	public string RepairabilityText(bool isRepairKit)
	{
		Vector2 vector = default(Vector2);
		foreach (GClass906.Class528 @class in this.Class528_0)
		{
			vector += @class.Repairable.RepairDegradation;
		}
		vector /= (float)this.Class528_0.Length;
		float num = (vector.x + vector.y) / 2f;
		if (vector.y - vector.x > 0.5f)
		{
			return "Unpredictable";
		}
		if (num < 0.05f)
		{
			return "Very good";
		}
		if (num < 0.11f)
		{
			return "Good";
		}
		if (num < 0.19f)
		{
			return "Average";
		}
		if (num < 0.32f)
		{
			return "Bad";
		}
		if (num < 0.55f)
		{
			return "Very bad";
		}
		if (num >= 0.85f)
		{
			return "Unpredictable";
		}
		return "Terrible";
	}

	// Token: 0x06003DD8 RID: 15832 RVA: 0x001A08FE File Offset: 0x0019EAFE
	public float GetRepairQualityForDisplay()
	{
		return this.Class528_0.Average(new Func<GClass906.Class528, float>(this.method_4));
	}

	// Token: 0x06003DD9 RID: 15833 RVA: 0x001A0917 File Offset: 0x0019EB17
	public float GetRepairQuality()
	{
		return this.Class528_0.Average(new Func<GClass906.Class528, float>(this.method_5));
	}

	// Token: 0x06003DDA RID: 15834 RVA: 0x00364E98 File Offset: 0x00363098
	public double GetRepairPrice(float repairAmountLeft, GClass904 repairKit)
	{
		double num = 0.0;
		foreach (GClass906.Class528 @class in this.Class528_0)
		{
			if (repairAmountLeft <= Mathf.Epsilon)
			{
				break;
			}
			Vector2 degradationValues = this.CurrentRepairer.GetDegradationValues(@class.Repairable, @class.Item);
			float num2 = @class.Repairable.MaxDurability - degradationValues.x - @class.Repairable.Durability;
			num2 = Mathf.Min(num2, repairAmountLeft);
			num2 = Mathf.Max(num2, 0f);
			repairAmountLeft -= num2;
			num += repairKit.GetRepairPrice((double)num2, @class.Item);
		}
		return num;
	}

	// Token: 0x06003DDB RID: 15835 RVA: 0x001A0930 File Offset: 0x0019EB30
	public bool IsNoCorrespondingArea()
	{
		return !this.Class528_0.Any(new Func<GClass906.Class528, bool>(this.method_6));
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x001A094C File Offset: 0x0019EB4C
	public bool IsEligibleForBuff()
	{
		return this.Class528_0.Any(new Func<GClass906.Class528, bool>(this.method_7));
	}

	// Token: 0x06003DDD RID: 15837 RVA: 0x001A0965 File Offset: 0x0019EB65
	public bool BrokenItemError()
	{
		return this.Class528_0.All(new Func<GClass906.Class528, bool>(GClass906.Class530.class530_0.method_3));
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x001A0991 File Offset: 0x0019EB91
	public int TemplateDurability()
	{
		return this.Class528_0.Sum(new Func<GClass906.Class528, int>(GClass906.Class530.class530_0.method_4));
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x001A09BD File Offset: 0x0019EBBD
	public float Durability()
	{
		return this.Class528_0.Sum(new Func<GClass906.Class528, float>(GClass906.Class530.class530_0.method_5));
	}

	// Token: 0x06003DE0 RID: 15840 RVA: 0x001A09E9 File Offset: 0x0019EBE9
	public float MaxDurability()
	{
		return this.Class528_0.Sum(new Func<GClass906.Class528, float>(GClass906.Class530.class530_0.method_6));
	}

	// Token: 0x06003DE1 RID: 15841 RVA: 0x00364F40 File Offset: 0x00363140
	public float HowMuchRepairScoresCanAccept()
	{
		float num = 0f;
		foreach (GClass906.Class528 @class in this.Class528_0)
		{
			Vector2 degradationValues = this.CurrentRepairer.GetDegradationValues(@class.Repairable, @class.Item);
			float num2 = @class.Repairable.MaxDurability - degradationValues.x - @class.Repairable.Durability;
			num2 = Mathf.Max(num2, 0f);
			num += num2;
		}
		return num;
	}

	// Token: 0x06003DE2 RID: 15842 RVA: 0x00364FBC File Offset: 0x003631BC
	[return: TupleElementNames(new string[]
	{
		"hasCommonBuff",
		"hasRareBuff"
	})]
	public ValueTuple<bool, bool> GetBuffState()
	{
		BuffComponent itemComponent = this.Item_0.GetItemComponent<BuffComponent>();
		if (itemComponent == null || !GClass866<ERepairBuffType>.IsDefined(itemComponent.BuffType))
		{
			return new ValueTuple<bool, bool>(false, false);
		}
		if (itemComponent.Rarity != EBuffRarity.Common)
		{
			return new ValueTuple<bool, bool>(false, true);
		}
		return new ValueTuple<bool, bool>(true, false);
	}

	// Token: 0x06003DE3 RID: 15843 RVA: 0x001A0A15 File Offset: 0x0019EC15
	public float GetCurrentDurabilityFraction()
	{
		return Mathf.InverseLerp(0f, (float)this.TemplateDurability(), this.Class528_0.Sum(new Func<GClass906.Class528, float>(GClass906.Class530.class530_0.method_7)));
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x001A0A52 File Offset: 0x0019EC52
	public float GetMaxDurabilityFraction()
	{
		return Mathf.InverseLerp(0f, (float)this.TemplateDurability(), this.Class528_0.Sum(new Func<GClass906.Class528, float>(GClass906.Class530.class530_0.method_8)));
	}

	// Token: 0x06003DE5 RID: 15845 RVA: 0x00365004 File Offset: 0x00363204
	public Vector2 GetDegradationValues(float repairAmountLeft)
	{
		Vector2 vector = default(Vector2);
		foreach (GClass906.Class528 @class in this.Class528_0)
		{
			if (repairAmountLeft <= Mathf.Epsilon)
			{
				break;
			}
			Vector2 degradationValues = this.CurrentRepairer.GetDegradationValues(@class.Repairable, @class.Item);
			if (@class.Repairable.MaxDurability - @class.Repairable.Durability - degradationValues.x >= 0.1f)
			{
				float num = @class.Repairable.MaxDurability - @class.Repairable.Durability;
				num = Mathf.Min(num, repairAmountLeft);
				repairAmountLeft -= num;
				vector += degradationValues;
			}
		}
		return vector;
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x001A0A8F File Offset: 0x0019EC8F
	public double GetPriceRate()
	{
		return this.Class528_0.Average(new Func<GClass906.Class528, double>(this.method_8));
	}

	// Token: 0x06003DE7 RID: 15847 RVA: 0x003650B8 File Offset: 0x003632B8
	public bool CanRepair(IRepairer repairer, MongoID[] excludedCategories)
	{
		GClass906.Class532 @class = new GClass906.Class532();
		@class.gclass906_0 = this;
		@class.repairer = repairer;
		@class.excludedCategories = excludedCategories;
		return this.Class528_0.Any(new Func<GClass906.Class528, bool>(@class.method_0));
	}

	// Token: 0x06003DE8 RID: 15848 RVA: 0x001A0AA8 File Offset: 0x0019ECA8
	public bool method_1(IRepairer repairer, Item item, MongoID[] excludedCategories)
	{
		if (repairer is TraderClass)
		{
			return !ItemFilter.CheckItem(item, excludedCategories);
		}
		if (!(repairer is GClass904) && repairer != null)
		{
			throw new NotImplementedException("IRepairer type is not specified!");
		}
		return ItemFilter.CheckItem(item, excludedCategories);
	}

	// Token: 0x06003DE9 RID: 15849 RVA: 0x003650F8 File Offset: 0x003632F8
	public int GetCurrencyPrice(float repairAmountLeft)
	{
		int num = 0;
		foreach (GClass906.Class528 @class in this.Class528_0)
		{
			if (repairAmountLeft <= Mathf.Epsilon)
			{
				break;
			}
			Vector2 degradationValues = this.CurrentRepairer.GetDegradationValues(@class.Repairable, @class.Item);
			float num2 = @class.Repairable.MaxDurability - degradationValues.x - @class.Repairable.Durability;
			num2 = Mathf.Max(0f, num2);
			num2 = Mathf.Min(num2, repairAmountLeft);
			repairAmountLeft -= num2;
			num += this.method_2(@class.Item, num2);
		}
		return num;
	}

	// Token: 0x06003DEA RID: 15850 RVA: 0x001A0ADA File Offset: 0x0019ECDA
	public int method_2(Item item, float amount)
	{
		return (int)Math.Floor(((double)item.RepairCost + (double)item.RepairCost * this.CurrentRepairer.GetRepairPriceCoefficient(item) / 100.0) * (double)amount * (double)this.CurrentRepairer.CurrencyCoefficient);
	}

	// Token: 0x06003DEB RID: 15851 RVA: 0x00365198 File Offset: 0x00363398
	public Task<IResult> RepairItem(float repairAmount, RepairKitsItemClass draggedRepairKit)
	{
		GClass906.Struct105 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass906_0 = this;
		@struct.repairAmount = repairAmount;
		@struct.draggedRepairKit = draggedRepairKit;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass906.Struct105>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003DEC RID: 15852 RVA: 0x001A0B18 File Offset: 0x0019ED18
	[CompilerGenerated]
	public bool method_3(TraderClass trader)
	{
		return this.CanRepair(trader, trader.Targets);
	}

	// Token: 0x06003DED RID: 15853 RVA: 0x001A0B27 File Offset: 0x0019ED27
	[CompilerGenerated]
	public float method_4(GClass906.Class528 item)
	{
		return (float)this.RepairControllerClass.GetBaseRepairQualityForDisplay(item.Item);
	}

	// Token: 0x06003DEE RID: 15854 RVA: 0x001A0B3B File Offset: 0x0019ED3B
	[CompilerGenerated]
	public float method_5(GClass906.Class528 item)
	{
		return this.CurrentRepairer.GetRepairQuality(item.Item);
	}

	// Token: 0x06003DEF RID: 15855 RVA: 0x001A0B4E File Offset: 0x0019ED4E
	[CompilerGenerated]
	public bool method_6(GClass906.Class528 item)
	{
		return this.RepairControllerClass.IsRepairUnlocked(item.Item);
	}

	// Token: 0x06003DF0 RID: 15856 RVA: 0x001A0B61 File Offset: 0x0019ED61
	[CompilerGenerated]
	public bool method_7(GClass906.Class528 item)
	{
		return this.RepairControllerClass.IsEligibleForBuff(item.Item);
	}

	// Token: 0x06003DF1 RID: 15857 RVA: 0x001A0B74 File Offset: 0x0019ED74
	[CompilerGenerated]
	public double method_8(GClass906.Class528 subItem)
	{
		return this.CurrentRepairer.GetRepairPriceCoefficient(subItem.Item);
	}

	// Token: 0x0400325D RID: 12893
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass904> List_0;

	// Token: 0x0400325E RID: 12894
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400325F RID: 12895
	[NonSerialized]
	public GClass906.Class528[] Class528_0;

	// Token: 0x04003260 RID: 12896
	[NonSerialized]
	public RepairControllerClass RepairControllerClass;

	// Token: 0x04003261 RID: 12897
	[NonSerialized]
	public List<IRepairer> List_1;

	// Token: 0x04003262 RID: 12898
	[CompilerGenerated]
	[NonSerialized]
	public IRepairer IRepairer;

	// Token: 0x02002493 RID: 9363
	public class Class528
	{
		// Token: 0x06011489 RID: 70793 RVA: 0x00657A38 File Offset: 0x00655C38
		public Class528(Item item)
		{
			this.Item = item;
			this.Durability = item.Attributes.Find(new Predicate<ItemAttributeClass>(GClass906.Class528.Class529.class529_0.method_0));
			this.MaxDurability = item.Attributes.Find(new Predicate<ItemAttributeClass>(GClass906.Class528.Class529.class529_0.method_1));
			this.Repairable = item.GetItemComponent<RepairableComponent>();
		}

		// Token: 0x0601148A RID: 70794 RVA: 0x00233973 File Offset: 0x00231B73
		public bool NotNull()
		{
			return this.Item != null && this.Durability != null && this.MaxDurability != null && this.Repairable != null;
		}

		// Token: 0x0400D878 RID: 55416
		public Item Item;

		// Token: 0x0400D879 RID: 55417
		public ItemAttributeClass Durability;

		// Token: 0x0400D87A RID: 55418
		public ItemAttributeClass MaxDurability;

		// Token: 0x0400D87B RID: 55419
		public RepairableComponent Repairable;

		// Token: 0x02003945 RID: 14661
		[CompilerGenerated]
		[Serializable]
		public class Class529
		{
			// Token: 0x06015A36 RID: 88630 RVA: 0x00263972 File Offset: 0x00261B72
			public bool method_0(ItemAttributeClass attribute)
			{
				return attribute.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x06015A37 RID: 88631 RVA: 0x00263986 File Offset: 0x00261B86
			public bool method_1(ItemAttributeClass attribute)
			{
				return attribute.Id.Equals(EItemAttributeId.MaxDurability);
			}

			// Token: 0x040126CC RID: 75468
			public static readonly GClass906.Class528.Class529 class529_0 = new GClass906.Class528.Class529();

			// Token: 0x040126CD RID: 75469
			public static Predicate<ItemAttributeClass> predicate_0;

			// Token: 0x040126CE RID: 75470
			public static Predicate<ItemAttributeClass> predicate_1;
		}
	}

	// Token: 0x02002494 RID: 9364
	[CompilerGenerated]
	[Serializable]
	public class Class530
	{
		// Token: 0x0601148D RID: 70797 RVA: 0x002339AC File Offset: 0x00231BAC
		public Item method_0(RepairableComponent repairable)
		{
			return repairable.Item;
		}

		// Token: 0x0601148E RID: 70798 RVA: 0x002339B4 File Offset: 0x00231BB4
		public GClass906.Class528 method_1(Item subItem)
		{
			return new GClass906.Class528(subItem);
		}

		// Token: 0x0601148F RID: 70799 RVA: 0x002339BC File Offset: 0x00231BBC
		public bool method_2(GClass906.Class528 info)
		{
			return info.NotNull();
		}

		// Token: 0x06011490 RID: 70800 RVA: 0x002339C4 File Offset: 0x00231BC4
		public bool method_3(GClass906.Class528 repairable)
		{
			return repairable.Durability.Base() <= 1f;
		}

		// Token: 0x06011491 RID: 70801 RVA: 0x002339E0 File Offset: 0x00231BE0
		public int method_4(GClass906.Class528 repairableItem)
		{
			return repairableItem.Repairable.TemplateDurability;
		}

		// Token: 0x06011492 RID: 70802 RVA: 0x002339ED File Offset: 0x00231BED
		public float method_5(GClass906.Class528 repairable)
		{
			return repairable.Repairable.Durability;
		}

		// Token: 0x06011493 RID: 70803 RVA: 0x002339FA File Offset: 0x00231BFA
		public float method_6(GClass906.Class528 subItem)
		{
			return subItem.Repairable.MaxDurability;
		}

		// Token: 0x06011494 RID: 70804 RVA: 0x00233A07 File Offset: 0x00231C07
		public float method_7(GClass906.Class528 subItem)
		{
			ItemAttributeClass durability = subItem.Durability;
			if (durability == null)
			{
				return 0f;
			}
			return durability.Base();
		}

		// Token: 0x06011495 RID: 70805 RVA: 0x00233A23 File Offset: 0x00231C23
		public float method_8(GClass906.Class528 subItem)
		{
			ItemAttributeClass maxDurability = subItem.MaxDurability;
			if (maxDurability == null)
			{
				return 0f;
			}
			return maxDurability.Base();
		}

		// Token: 0x0400D87C RID: 55420
		public static readonly GClass906.Class530 class530_0 = new GClass906.Class530();

		// Token: 0x0400D87D RID: 55421
		public static Func<RepairableComponent, Item> func_0;

		// Token: 0x0400D87E RID: 55422
		public static Func<Item, GClass906.Class528> func_1;

		// Token: 0x0400D87F RID: 55423
		public static Func<GClass906.Class528, bool> func_2;

		// Token: 0x0400D880 RID: 55424
		public static Func<GClass906.Class528, bool> func_3;

		// Token: 0x0400D881 RID: 55425
		public static Func<GClass906.Class528, int> func_4;

		// Token: 0x0400D882 RID: 55426
		public static Func<GClass906.Class528, float> func_5;

		// Token: 0x0400D883 RID: 55427
		public static Func<GClass906.Class528, float> func_6;

		// Token: 0x0400D884 RID: 55428
		public static Func<GClass906.Class528, float> func_7;

		// Token: 0x0400D885 RID: 55429
		public static Func<GClass906.Class528, float> func_8;
	}

	// Token: 0x02002495 RID: 9365
	[CompilerGenerated]
	public class Class531
	{
		// Token: 0x06011497 RID: 70807 RVA: 0x00657AC0 File Offset: 0x00655CC0
		public double method_0(GClass906.Class528 itemInfo)
		{
			double result;
			if (!this.gclass906_0.CurrentRepairer.TryGetEnhancementChance(itemInfo.Item, this.repairAmount / (float)itemInfo.Repairable.TemplateDurability, out result))
			{
				return 0.0;
			}
			this.any = true;
			return result;
		}

		// Token: 0x0400D886 RID: 55430
		public GClass906 gclass906_0;

		// Token: 0x0400D887 RID: 55431
		public float repairAmount;

		// Token: 0x0400D888 RID: 55432
		public bool any;
	}

	// Token: 0x02002496 RID: 9366
	[CompilerGenerated]
	public class Class532
	{
		// Token: 0x06011499 RID: 70809 RVA: 0x00233A4F File Offset: 0x00231C4F
		public bool method_0(GClass906.Class528 subItem)
		{
			return this.gclass906_0.method_1(this.repairer, subItem.Item, this.excludedCategories);
		}

		// Token: 0x0400D889 RID: 55433
		public GClass906 gclass906_0;

		// Token: 0x0400D88A RID: 55434
		public IRepairer repairer;

		// Token: 0x0400D88B RID: 55435
		public MongoID[] excludedCategories;
	}
}
