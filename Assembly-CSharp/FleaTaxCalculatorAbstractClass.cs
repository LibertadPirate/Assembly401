using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001514 RID: 5396
public abstract class FleaTaxCalculatorAbstractClass
{
	// Token: 0x0600AB9F RID: 43935 RVA: 0x004FFED4 File Offset: 0x004FE0D4
	public static double CalculateTaxPrice(Item item, int offerItemCount, double requirementsPrice, bool sellInOnePiece)
	{
		if (requirementsPrice.IsZero())
		{
			return 0.0;
		}
		if (offerItemCount == 0)
		{
			return 0.0;
		}
		double num = FleaTaxCalculatorAbstractClass.CalculateBaseTaxesAllItems(item, offerItemCount, Singleton<HandbookClass>.Instance);
		requirementsPrice *= (double)(sellInOnePiece ? 1 : offerItemCount);
		double num2 = (double)RagFairClass.Settings.communityItemTax / 100.0;
		double num3 = (double)RagFairClass.Settings.communityRequirementTax / 100.0;
		double num4 = Math.Log10(num / requirementsPrice);
		double num5 = Math.Log10(requirementsPrice / num);
		if (requirementsPrice >= num)
		{
			num5 = Math.Pow(num5, 1.08);
		}
		else
		{
			num4 = Math.Pow(num4, 1.08);
		}
		num5 = Math.Pow(4.0, num5);
		num4 = Math.Pow(4.0, num4);
		double num6 = num * num2 * num4 + requirementsPrice * num3 * num5;
		num6 = Singleton<BonusController>.Instance.Calculate(EBonusType.RagfairCommission, num6);
		num6 *= (double)item.Template.RagFairCommissionModifier;
		BuffComponent buffComponent;
		BackendConfigSettingsClass.GClass1717.GClass1719 gclass;
		if (item.TryGetItemComponent<BuffComponent>(out buffComponent) && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings != null && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings.TryGetValue(buffComponent.BuffType, out gclass))
		{
			num6 *= 1.0 + Math.Abs(buffComponent.Value - 1.0) * (double)gclass.PriceModifier;
		}
		return num6;
	}

	// Token: 0x0600ABA0 RID: 43936 RVA: 0x00500040 File Offset: 0x004FE240
	public static double CalculateBaseTaxesAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource)
	{
		FleaTaxCalculatorAbstractClass.Class2071 @class = new FleaTaxCalculatorAbstractClass.Class2071();
		@class.item = item;
		@class.itemsCount = itemsCount;
		@class.basePriceSource = basePriceSource;
		return @class.item.GetAllItems().Sum(new Func<Item, double>(@class.method_0));
	}

	// Token: 0x0600ABA1 RID: 43937 RVA: 0x00500084 File Offset: 0x004FE284
	public static double CalculateBasePriceForAllItems(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
	{
		FleaTaxCalculatorAbstractClass.Class2072 @class = new FleaTaxCalculatorAbstractClass.Class2072();
		@class.item = item;
		double num = 0.0;
		FleaTaxCalculatorAbstractClass.List_0.Clear();
		@class.item.GetAllItemsNonAlloc(FleaTaxCalculatorAbstractClass.List_0, false, true);
		if (@class.item.IsContainer && FleaTaxCalculatorAbstractClass.List_0.Any(new Func<Item, bool>(@class.method_0)))
		{
			return 0.0;
		}
		foreach (Item item2 in FleaTaxCalculatorAbstractClass.List_0)
		{
			double num2 = FleaTaxCalculatorAbstractClass.CalculateBuyoutBasePriceForSingleItem(item2, (item2 == @class.item) ? itemsCount : 0, basePriceSource, isFence);
			if (num2 == 0.0)
			{
				return 0.0;
			}
			num += num2;
		}
		return num;
	}

	// Token: 0x0600ABA2 RID: 43938 RVA: 0x0050016C File Offset: 0x004FE36C
	public static double CalculateBuyoutBasePriceForSingleItem(Item item, int itemsCount, IBasePriceSource basePriceSource, bool isFence)
	{
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		float minDurability = instance.TradingSettings.BuyoutRestrictions.MinDurability;
		MedKitComponent medKitComponent;
		if (!isFence && item.TryGetItemComponent<MedKitComponent>(out medKitComponent) && medKitComponent.HpResource / (float)medKitComponent.MaxHpResource < instance.TradingSettings.BuyoutRestrictions.MinMedsResource)
		{
			return 0.0;
		}
		FoodDrinkComponent foodDrinkComponent;
		if (!isFence && item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent) && foodDrinkComponent.HpPercent < instance.TradingSettings.BuyoutRestrictions.MinFoodDrinkResource)
		{
			return 0.0;
		}
		RepairableComponent repairableComponent;
		if (!isFence && item.TryGetItemComponent<RepairableComponent>(out repairableComponent) && (repairableComponent.MaxDurability < (float)repairableComponent.TemplateDurability * minDurability || repairableComponent.Durability < repairableComponent.MaxDurability * minDurability))
		{
			return 0.0;
		}
		return FleaTaxCalculatorAbstractClass.smethod_0(item, itemsCount, basePriceSource);
	}

	// Token: 0x0600ABA3 RID: 43939 RVA: 0x0050023C File Offset: 0x004FE43C
	public static double smethod_0(Item item, int itemsCount, IBasePriceSource basePriceSource)
	{
		if (item is StashItemClass || item is InventoryEquipment)
		{
			return 0.0;
		}
		if (itemsCount == 0)
		{
			itemsCount = item.StackObjectsCount;
		}
		double num = basePriceSource.GetBasePrice(item.TemplateId);
		if (num < (double)Mathf.Epsilon)
		{
			Debug.LogErrorFormat("Item price is Zero: {0} | Check handbook data on backend.", new object[]
			{
				item.Name.Localized(null)
			});
			return 0.0;
		}
		RepairableComponent repairableComponent;
		if (item.TryGetItemComponent<RepairableComponent>(out repairableComponent))
		{
			double num2 = 0.01 * Math.Pow(0.0, (double)repairableComponent.MaxDurability);
			float num3 = Mathf.Ceil(repairableComponent.MaxDurability);
			float num4 = (float)item.RepairCost * (num3 - (float)Mathf.CeilToInt(repairableComponent.Durability));
			num = num * ((double)(num3 / (float)repairableComponent.TemplateDurability) + num2) - (double)num4;
		}
		BuffComponent buffComponent;
		BackendConfigSettingsClass.GClass1717.GClass1719 gclass;
		if (item.TryGetItemComponent<BuffComponent>(out buffComponent) && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings != null && Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.ItemEnhancementSettings.TryGetValue(buffComponent.BuffType, out gclass))
		{
			num *= 1.0 + Math.Abs(buffComponent.Value - 1.0) * (double)gclass.PriceModifier;
		}
		DogtagComponent dogtagComponent;
		if (item.TryGetItemComponent<DogtagComponent>(out dogtagComponent))
		{
			num *= (double)dogtagComponent.Level;
		}
		KeyComponent keyComponent;
		if (item.TryGetItemComponent<KeyComponent>(out keyComponent) && keyComponent.Template.MaximumNumberOfUsage > 0)
		{
			num = num / (double)keyComponent.Template.MaximumNumberOfUsage * (double)(keyComponent.Template.MaximumNumberOfUsage - keyComponent.NumberOfUsages);
		}
		ResourceComponent resourceComponent;
		if (item.TryGetItemComponent<ResourceComponent>(out resourceComponent) && resourceComponent.MaxResource > 0f)
		{
			num = num * 0.1 + num * 0.9 / (double)resourceComponent.MaxResource * (double)resourceComponent.Value;
		}
		SideEffectComponent sideEffectComponent;
		if (item.TryGetItemComponent<SideEffectComponent>(out sideEffectComponent) && sideEffectComponent.MaxResource > 0f)
		{
			num = num * 0.1 + num * 0.9 / (double)sideEffectComponent.MaxResource * (double)sideEffectComponent.Value;
		}
		MedKitComponent medKitComponent;
		if (item.TryGetItemComponent<MedKitComponent>(out medKitComponent))
		{
			num = num / (double)medKitComponent.MaxHpResource * (double)medKitComponent.HpResource;
		}
		FoodDrinkComponent foodDrinkComponent;
		if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent))
		{
			num = num / (double)foodDrinkComponent.MaxResource * (double)foodDrinkComponent.HpPercent;
		}
		RepairKitsItemClass repairKitsItemClass = item as RepairKitsItemClass;
		if (repairKitsItemClass != null)
		{
			num = num / (double)repairKitsItemClass.MaxRepairResource * (double)Math.Max(repairKitsItemClass.Resource, 1f);
		}
		return num * (double)itemsCount;
	}

	// Token: 0x0600ABA4 RID: 43940 RVA: 0x005004C0 File Offset: 0x004FE6C0
	public static double ApplyCustomPriceIfNeeded(Item item, double currentPrice)
	{
		DogtagComponent dogtagComponent;
		if (item.TryGetItemComponent<DogtagComponent>(out dogtagComponent) && dogtagComponent.CarriedByGroupMember)
		{
			currentPrice = 1.0;
		}
		return currentPrice;
	}

	// Token: 0x04008A16 RID: 35350
	[NonSerialized]
	public const double Double_0 = 4.0;

	// Token: 0x04008A17 RID: 35351
	[NonSerialized]
	public const double Double_1 = 1.08;

	// Token: 0x04008A18 RID: 35352
	[NonSerialized]
	public const double Double_2 = 0.1;

	// Token: 0x04008A19 RID: 35353
	[NonSerialized]
	public const double Double_3 = 0.9;

	// Token: 0x04008A1A RID: 35354
	[NonSerialized]
	public const double Double_4 = 0.01;

	// Token: 0x04008A1B RID: 35355
	[NonSerialized]
	public const double Double_5 = 1.0;

	// Token: 0x04008A1C RID: 35356
	[NonSerialized]
	public static List<Item> List_0 = new List<Item>(64);

	// Token: 0x02002EBB RID: 11963
	[CompilerGenerated]
	public class Class2071
	{
		// Token: 0x06013701 RID: 79617 RVA: 0x0024B179 File Offset: 0x00249379
		public double method_0(Item subItem)
		{
			return FleaTaxCalculatorAbstractClass.smethod_0(subItem, (subItem == this.item) ? this.itemsCount : 0, this.basePriceSource);
		}

		// Token: 0x040102E4 RID: 66276
		public Item item;

		// Token: 0x040102E5 RID: 66277
		public int itemsCount;

		// Token: 0x040102E6 RID: 66278
		public IBasePriceSource basePriceSource;
	}

	// Token: 0x02002EBC RID: 11964
	[CompilerGenerated]
	public class Class2072
	{
		// Token: 0x06013703 RID: 79619 RVA: 0x0024B1A1 File Offset: 0x002493A1
		public bool method_0(Item subItem)
		{
			return subItem != this.item && !(subItem.CurrentAddress is GClass3391);
		}

		// Token: 0x040102E7 RID: 66279
		public Item item;
	}
}
