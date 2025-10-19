using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200073F RID: 1855
public class GClass904 : IRepairer
{
	// Token: 0x170009B2 RID: 2482
	// (get) Token: 0x06003D86 RID: 15750 RVA: 0x001A0594 File Offset: 0x0019E794
	public string RepairerId
	{
		get
		{
			return this.RepairKitsTemplateClass._id;
		}
	}

	// Token: 0x170009B3 RID: 2483
	// (get) Token: 0x06003D87 RID: 15751 RVA: 0x001A05A6 File Offset: 0x0019E7A6
	public MongoID[] Targets
	{
		get
		{
			return this.RepairKitsTemplateClass.TargetItemFilter;
		}
	}

	// Token: 0x170009B4 RID: 2484
	// (get) Token: 0x06003D88 RID: 15752 RVA: 0x001A05B3 File Offset: 0x0019E7B3
	public string LocalizedName
	{
		get
		{
			return this.RepairKitsTemplateClass.ShortNameLocalizationKey.Localized(null);
		}
	}

	// Token: 0x170009B5 RID: 2485
	// (get) Token: 0x06003D89 RID: 15753 RVA: 0x001A05C6 File Offset: 0x0019E7C6
	public double Standing
	{
		get
		{
			return 0.0;
		}
	}

	// Token: 0x170009B6 RID: 2486
	// (get) Token: 0x06003D8A RID: 15754 RVA: 0x001A05D1 File Offset: 0x0019E7D1
	public int LoyaltyLevel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170009B7 RID: 2487
	// (get) Token: 0x06003D8B RID: 15755 RVA: 0x001A05D4 File Offset: 0x0019E7D4
	public int MaxLoyaltyLevel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170009B8 RID: 2488
	// (get) Token: 0x06003D8C RID: 15756 RVA: 0x001A05D7 File Offset: 0x0019E7D7
	public float CurrencyCoefficient
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x06003D8D RID: 15757 RVA: 0x001A05DE File Offset: 0x0019E7DE
	public GClass904(RepairKitsTemplateClass template, RepairControllerClass repairController)
	{
		this.RepairKitsTemplateClass = template;
		this.RepairControllerClass = repairController;
		this.HashSet_0 = new HashSet<RepairKitsItemClass>();
	}

	// Token: 0x06003D8E RID: 15758 RVA: 0x001A05FF File Offset: 0x0019E7FF
	public bool AddRepairKit(RepairKitsItemClass repairKit)
	{
		if (repairKit.TemplateId != this.RepairerId)
		{
			return false;
		}
		this.HashSet_0.Add(repairKit);
		return true;
	}

	// Token: 0x06003D8F RID: 15759 RVA: 0x001A0629 File Offset: 0x0019E829
	public bool RemoveRepairKit(RepairKitsItemClass repairKit)
	{
		return repairKit.TemplateId == this.RepairerId && this.HashSet_0.Remove(repairKit);
	}

	// Token: 0x06003D90 RID: 15760 RVA: 0x00364490 File Offset: 0x00362690
	public RepairKitsItemClass SelectMinRepairKit(RepairKitsItemClass draggedRepairKit)
	{
		if (draggedRepairKit != null && draggedRepairKit.Resource.Positive())
		{
			return draggedRepairKit;
		}
		if (this.HashSet_0.IsNullOrEmpty<RepairKitsItemClass>())
		{
			return null;
		}
		RepairKitsItemClass repairKitsItemClass = this.HashSet_0.First<RepairKitsItemClass>();
		foreach (RepairKitsItemClass repairKitsItemClass2 in this.HashSet_0)
		{
			if (repairKitsItemClass.Resource > repairKitsItemClass2.Resource)
			{
				repairKitsItemClass = repairKitsItemClass2;
			}
		}
		return repairKitsItemClass;
	}

	// Token: 0x06003D91 RID: 15761 RVA: 0x0036451C File Offset: 0x0036271C
	public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
	{
		GClass904.Struct103 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass904_0 = this;
		@struct.image = image;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass904.Struct103>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003D92 RID: 15762 RVA: 0x001A0651 File Offset: 0x0019E851
	public float GetRepairQuality(Item item)
	{
		return (float)this.RepairControllerClass.GetBaseRepairQuality(item);
	}

	// Token: 0x06003D93 RID: 15763 RVA: 0x001A0660 File Offset: 0x0019E860
	public float GetRepairQualityForDisplay(Item item)
	{
		return (float)this.RepairControllerClass.GetBaseRepairQualityForDisplay(item);
	}

	// Token: 0x06003D94 RID: 15764 RVA: 0x001A066F File Offset: 0x0019E86F
	public double GetRepairPriceCoefficient(Item item)
	{
		return (double)((float)this.RepairControllerClass.GetBaseRepairPriceCoefficient(item));
	}

	// Token: 0x06003D95 RID: 15765 RVA: 0x001A067F File Offset: 0x0019E87F
	public float GetRepairPoints()
	{
		return (float)Math.Round((double)this.HashSet_0.Select(new Func<RepairKitsItemClass, float>(GClass904.Class525.class525_0.method_0)).Sum(), 1);
	}

	// Token: 0x06003D96 RID: 15766 RVA: 0x001A06B8 File Offset: 0x0019E8B8
	public bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance)
	{
		return this.RepairControllerClass.TryGetEnhancementChance(item, receiveDurabilityPercent, out enhancementChance);
	}

	// Token: 0x06003D97 RID: 15767 RVA: 0x00364568 File Offset: 0x00362768
	public Task<IResult> RepairItems(RepairItem repairItem, RepairKitsItemClass draggedRepairKit)
	{
		List<RepairKitsItemClass> list = this.HashSet_0.OrderBy(new Func<RepairKitsItemClass, float>(GClass904.Class525.class525_0.method_1)).ToList<RepairKitsItemClass>();
		if (draggedRepairKit != null)
		{
			list.Remove(draggedRepairKit);
			list.Insert(0, draggedRepairKit);
		}
		List<RepairItem> list2 = new List<RepairItem>();
		float num = repairItem.Count;
		foreach (RepairKitsItemClass repairKitsItemClass in list)
		{
			float resource = repairKitsItemClass.Resource;
			if (resource > 0f)
			{
				if (resource >= num)
				{
					repairKitsItemClass.RepairKitComponent.Resource -= num;
					list2.Add(new RepairItem(repairKitsItemClass.Id, num));
					break;
				}
				num -= resource;
				list2.Add(new RepairItem(repairKitsItemClass.Id, resource));
			}
		}
		return this.RepairControllerClass.RepairItemsByRepairKit(list2.ToArray(), repairItem.Id);
	}

	// Token: 0x06003D98 RID: 15768 RVA: 0x00364674 File Offset: 0x00362874
	public Vector2 GetDegradationValues(RepairableComponent repairable, Item item)
	{
		Vector2 result = (item.IsArmorMod() ? 1f : this.GetRepairQuality(item)) * (float)repairable.TemplateDurability * repairable.RepairKitDegradation;
		if (this.RepairControllerClass.HasEliteNoWearRepair(item))
		{
			result.x = 0f;
		}
		return result;
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x001A06C8 File Offset: 0x0019E8C8
	public double GetRepairPrice(double repairValue, Item itemToRepair)
	{
		return this.RepairControllerClass.GetRepairPrice(this.RepairKitsTemplateClass, repairValue, itemToRepair);
	}

	// Token: 0x04003250 RID: 12880
	[NonSerialized]
	public RepairControllerClass RepairControllerClass;

	// Token: 0x04003251 RID: 12881
	[NonSerialized]
	public RepairKitsTemplateClass RepairKitsTemplateClass;

	// Token: 0x04003252 RID: 12882
	[NonSerialized]
	public HashSet<RepairKitsItemClass> HashSet_0;

	// Token: 0x04003253 RID: 12883
	[NonSerialized]
	public Sprite Sprite_0;

	// Token: 0x04003254 RID: 12884
	[NonSerialized]
	public static MongoID MongoID_0 = MongoID.Generate(true);

	// Token: 0x0200248E RID: 9358
	[CompilerGenerated]
	[Serializable]
	public class Class525
	{
		// Token: 0x06011475 RID: 70773 RVA: 0x0023389E File Offset: 0x00231A9E
		public float method_0(RepairKitsItemClass repairKit)
		{
			return repairKit.Resource;
		}

		// Token: 0x06011476 RID: 70774 RVA: 0x002338A6 File Offset: 0x00231AA6
		public float method_1(RepairKitsItemClass repairKit)
		{
			return repairKit.Resource;
		}

		// Token: 0x0400D861 RID: 55393
		public static readonly GClass904.Class525 class525_0 = new GClass904.Class525();

		// Token: 0x0400D862 RID: 55394
		public static Func<RepairKitsItemClass, float> func_0;

		// Token: 0x0400D863 RID: 55395
		public static Func<RepairKitsItemClass, float> func_1;
	}
}
