using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000741 RID: 1857
public class GClass905 : GInterface37
{
	// Token: 0x170009BC RID: 2492
	// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x001A06EA File Offset: 0x0019E8EA
	public List<GClass904> RepairKitsCollections { get; }

	// Token: 0x170009BD RID: 2493
	// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x001A06F2 File Offset: 0x0019E8F2
	public IEnumerable<IRepairer> Repairers
	{
		get
		{
			GClass905.Class527 @class = new GClass905.Class527(-2);
			@class.gclass905_0 = this;
			return @class;
		}
	}

	// Token: 0x170009BE RID: 2494
	// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x001A0702 File Offset: 0x0019E902
	// (set) Token: 0x06003DB7 RID: 15799 RVA: 0x001A070A File Offset: 0x0019E90A
	public IRepairer CurrentRepairer { get; set; }

	// Token: 0x06003DB8 RID: 15800 RVA: 0x003646C8 File Offset: 0x003628C8
	public GClass905(Item item, RepairControllerClass repairController)
	{
		this.Item_0 = item;
		this.RepairControllerClass = repairController;
		this.List_0 = repairController.TraderRepairers.Where(new Func<TraderClass, bool>(this.method_0)).OfType<IRepairer>().ToList<IRepairer>();
		this.RepairableComponent_0 = this.Item_0.GetItemComponent<RepairableComponent>();
		this.RepairKitsCollections = repairController.GetSuitableRepairersCollections(item).ToList<GClass904>();
		this.CurrentRepairer = this.Repairers.FirstOrDefault<IRepairer>();
		this.ItemAttributeClass = this.Item_0.Attributes.Find(new Predicate<ItemAttributeClass>(GClass905.Class526.class526_0.method_0));
		this.ItemAttributeClass_1 = this.Item_0.Attributes.Find(new Predicate<ItemAttributeClass>(GClass905.Class526.class526_0.method_1));
	}

	// Token: 0x06003DB9 RID: 15801 RVA: 0x003647B0 File Offset: 0x003629B0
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

	// Token: 0x06003DBA RID: 15802 RVA: 0x001A0713 File Offset: 0x0019E913
	public float Durability()
	{
		return this.RepairableComponent_0.Durability;
	}

	// Token: 0x06003DBB RID: 15803 RVA: 0x001A0720 File Offset: 0x0019E920
	public float MaxDurability()
	{
		return this.RepairableComponent_0.MaxDurability;
	}

	// Token: 0x06003DBC RID: 15804 RVA: 0x001A072D File Offset: 0x0019E92D
	public float GetCurrentDurabilityFraction()
	{
		float a = 0f;
		float b = (float)this.TemplateDurability();
		ItemAttributeClass itemAttributeClass = this.ItemAttributeClass;
		return Mathf.InverseLerp(a, b, (itemAttributeClass != null) ? itemAttributeClass.Base() : 0f);
	}

	// Token: 0x06003DBD RID: 15805 RVA: 0x001A075B File Offset: 0x0019E95B
	public float GetMaxDurabilityFraction()
	{
		float a = 0f;
		float b = (float)this.TemplateDurability();
		ItemAttributeClass itemAttributeClass_ = this.ItemAttributeClass_1;
		return Mathf.InverseLerp(a, b, (itemAttributeClass_ != null) ? itemAttributeClass_.Base() : 0f);
	}

	// Token: 0x06003DBE RID: 15806 RVA: 0x001A0789 File Offset: 0x0019E989
	public float HowMuchRepairScoresCanAccept()
	{
		return this.RepairableComponent_0.MaxDurability - this.GetDegradationValues(0f).x - this.RepairableComponent_0.Durability;
	}

	// Token: 0x06003DBF RID: 15807 RVA: 0x001A07B3 File Offset: 0x0019E9B3
	public bool TryGetEnhancementChance(float repairAmount, out double enhancementChance)
	{
		return this.CurrentRepairer.TryGetEnhancementChance(this.Item_0, repairAmount / (float)this.RepairableComponent_0.TemplateDurability, out enhancementChance);
	}

	// Token: 0x06003DC0 RID: 15808 RVA: 0x00364820 File Offset: 0x00362A20
	public string RepairabilityText(bool isRepairKit)
	{
		Vector2 repairDegradation = this.RepairableComponent_0.RepairDegradation;
		float num = (repairDegradation.x + repairDegradation.y) / 2f;
		if (repairDegradation.y - repairDegradation.x > 0.5f)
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

	// Token: 0x06003DC1 RID: 15809 RVA: 0x001A07D5 File Offset: 0x0019E9D5
	public float GetRepairQualityForDisplay()
	{
		return (float)this.RepairControllerClass.GetBaseRepairQualityForDisplay(this.Item_0);
	}

	// Token: 0x06003DC2 RID: 15810 RVA: 0x001A07E9 File Offset: 0x0019E9E9
	public float GetRepairQuality()
	{
		return this.CurrentRepairer.GetRepairQuality(this.Item_0);
	}

	// Token: 0x06003DC3 RID: 15811 RVA: 0x001A07FC File Offset: 0x0019E9FC
	public double GetRepairPrice(float repairValue, GClass904 repairKit)
	{
		return repairKit.GetRepairPrice((double)repairValue, this.Item_0);
	}

	// Token: 0x06003DC4 RID: 15812 RVA: 0x001A080C File Offset: 0x0019EA0C
	public bool IsNoCorrespondingArea()
	{
		return !this.RepairControllerClass.IsRepairUnlocked(this.Item_0);
	}

	// Token: 0x06003DC5 RID: 15813 RVA: 0x001A0822 File Offset: 0x0019EA22
	public bool IsEligibleForBuff()
	{
		return this.RepairControllerClass.IsEligibleForBuff(this.Item_0);
	}

	// Token: 0x06003DC6 RID: 15814 RVA: 0x001A0835 File Offset: 0x0019EA35
	public bool BrokenItemError()
	{
		return this.ItemAttributeClass.Base() <= 1f;
	}

	// Token: 0x06003DC7 RID: 15815 RVA: 0x001A0851 File Offset: 0x0019EA51
	public int TemplateDurability()
	{
		return this.RepairableComponent_0.TemplateDurability;
	}

	// Token: 0x06003DC8 RID: 15816 RVA: 0x003648C0 File Offset: 0x00362AC0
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

	// Token: 0x06003DC9 RID: 15817 RVA: 0x001A085E File Offset: 0x0019EA5E
	public Vector2 GetDegradationValues(float repairAmount)
	{
		return this.CurrentRepairer.GetDegradationValues(this.RepairableComponent_0, this.Item_0);
	}

	// Token: 0x06003DCA RID: 15818 RVA: 0x001A0877 File Offset: 0x0019EA77
	public double GetPriceRate()
	{
		return this.CurrentRepairer.GetRepairPriceCoefficient(this.Item_0);
	}

	// Token: 0x06003DCB RID: 15819 RVA: 0x001A088A File Offset: 0x0019EA8A
	public bool CanRepair(IRepairer repairer, MongoID[] excludedCategories)
	{
		if (repairer is TraderClass)
		{
			return !ItemFilter.CheckItem(this.Item_0, excludedCategories);
		}
		if (!(repairer is GClass904) && repairer != null)
		{
			throw new NotImplementedException("IRepairer type is not specified!");
		}
		return ItemFilter.CheckItem(this.Item_0, excludedCategories);
	}

	// Token: 0x06003DCC RID: 15820 RVA: 0x00364908 File Offset: 0x00362B08
	public int GetCurrencyPrice(float amount)
	{
		return (int)Math.Floor(((double)this.Item_0.RepairCost + (double)this.Item_0.RepairCost * this.CurrentRepairer.GetRepairPriceCoefficient(this.Item_0) / 100.0) * (double)amount * (double)this.CurrentRepairer.CurrencyCoefficient);
	}

	// Token: 0x06003DCD RID: 15821 RVA: 0x00364960 File Offset: 0x00362B60
	public Task<IResult> RepairItem(float repairAmount, RepairKitsItemClass draggedRepairKit)
	{
		GClass905.Struct104 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass905_0 = this;
		@struct.repairAmount = repairAmount;
		@struct.draggedRepairKit = draggedRepairKit;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass905.Struct104>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003DCE RID: 15822 RVA: 0x001A08C6 File Offset: 0x0019EAC6
	[CompilerGenerated]
	public bool method_0(TraderClass trader)
	{
		return this.CanRepair(trader, trader.Targets);
	}

	// Token: 0x04003255 RID: 12885
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04003256 RID: 12886
	[NonSerialized]
	public RepairableComponent RepairableComponent_0;

	// Token: 0x04003257 RID: 12887
	[NonSerialized]
	public ItemAttributeClass ItemAttributeClass;

	// Token: 0x04003258 RID: 12888
	[NonSerialized]
	public ItemAttributeClass ItemAttributeClass_1;

	// Token: 0x04003259 RID: 12889
	[NonSerialized]
	public List<IRepairer> List_0;

	// Token: 0x0400325A RID: 12890
	[NonSerialized]
	public RepairControllerClass RepairControllerClass;

	// Token: 0x0400325B RID: 12891
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass904> List_1;

	// Token: 0x0400325C RID: 12892
	[CompilerGenerated]
	[NonSerialized]
	public IRepairer IRepairer;

	// Token: 0x02002490 RID: 9360
	[CompilerGenerated]
	[Serializable]
	public class Class526
	{
		// Token: 0x0601147B RID: 70779 RVA: 0x002338D0 File Offset: 0x00231AD0
		public bool method_0(ItemAttributeClass x)
		{
			return x.Id.Equals(EItemAttributeId.Durability);
		}

		// Token: 0x0601147C RID: 70780 RVA: 0x002338E4 File Offset: 0x00231AE4
		public bool method_1(ItemAttributeClass x)
		{
			return x.Id.Equals(EItemAttributeId.MaxDurability);
		}

		// Token: 0x0400D869 RID: 55401
		public static readonly GClass905.Class526 class526_0 = new GClass905.Class526();

		// Token: 0x0400D86A RID: 55402
		public static Predicate<ItemAttributeClass> predicate_0;

		// Token: 0x0400D86B RID: 55403
		public static Predicate<ItemAttributeClass> predicate_1;
	}
}
