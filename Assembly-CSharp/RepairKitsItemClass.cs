using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020019F6 RID: 6646
public class RepairKitsItemClass : Item
{
	// Token: 0x170021F0 RID: 8688
	// (get) Token: 0x0600CB56 RID: 52054 RVA: 0x001FE364 File Offset: 0x001FC564
	public int MaxRepairResource
	{
		get
		{
			return this.RepairKitsTemplateClass.MaxRepairResource;
		}
	}

	// Token: 0x170021F1 RID: 8689
	// (get) Token: 0x0600CB57 RID: 52055 RVA: 0x001FE371 File Offset: 0x001FC571
	public MongoID[] TargetItemFilter
	{
		get
		{
			return this.RepairKitsTemplateClass.TargetItemFilter;
		}
	}

	// Token: 0x170021F2 RID: 8690
	// (get) Token: 0x0600CB58 RID: 52056 RVA: 0x001FE37E File Offset: 0x001FC57E
	public float RepairQuality
	{
		get
		{
			return this.RepairKitsTemplateClass.RepairQuality;
		}
	}

	// Token: 0x170021F3 RID: 8691
	// (get) Token: 0x0600CB59 RID: 52057 RVA: 0x001FE38B File Offset: 0x001FC58B
	public float Resource
	{
		get
		{
			RepairKitComponent repairKitComponent = this.RepairKitComponent;
			if (repairKitComponent == null)
			{
				return 0f;
			}
			return repairKitComponent.Resource;
		}
	}

	// Token: 0x170021F4 RID: 8692
	// (get) Token: 0x0600CB5A RID: 52058 RVA: 0x001FE3A2 File Offset: 0x001FC5A2
	public RepairKitsTemplateClass RepairKitTemplate
	{
		get
		{
			return this.RepairKitsTemplateClass;
		}
	}

	// Token: 0x170021F5 RID: 8693
	// (get) Token: 0x0600CB5B RID: 52059 RVA: 0x001FE3AA File Offset: 0x001FC5AA
	public ERepairStrategyType[] RepairStrategyTypes
	{
		get
		{
			return this.RepairKitsTemplateClass.RepairStrategyTypes;
		}
	}

	// Token: 0x0600CB5C RID: 52060 RVA: 0x00559D8C File Offset: 0x00557F8C
	public RepairKitsItemClass(string id, RepairKitsTemplateClass template) : base(id, template)
	{
		this.RepairKitsTemplateClass = template;
		if (this.RepairKitsTemplateClass.MaxRepairResource > 0)
		{
			this.Components.Add(this.RepairKitComponent = new RepairKitComponent(this, this.RepairKitsTemplateClass));
		}
		else
		{
			Debug.LogError(string.Format("Empty repair kit max resource in template : {0}", this.RepairKitsTemplateClass._id));
		}
		if (this.RepairKitsTemplateClass.TargetItemFilter.IsNullOrEmpty<MongoID>())
		{
			Debug.LogError(string.Format("Empty repair kit target item filter in template : {0}", this.RepairKitsTemplateClass._id));
		}
	}

	// Token: 0x0600CB5D RID: 52061 RVA: 0x001FE3B7 File Offset: 0x001FC5B7
	public override bool Compare(Item item)
	{
		return base.Compare(item) && item is RepairKitsItemClass;
	}

	// Token: 0x0600CB5E RID: 52062 RVA: 0x00559E28 File Offset: 0x00558028
	public bool CompareType(Item item)
	{
		RepairKitsItemClass repairKitsItemClass = item as RepairKitsItemClass;
		if (repairKitsItemClass != null && repairKitsItemClass.MaxRepairResource == this.MaxRepairResource)
		{
			if (repairKitsItemClass.RepairStrategyTypes == this.RepairStrategyTypes)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600CB5F RID: 52063 RVA: 0x00559E60 File Offset: 0x00558060
	public bool CanRepair(Item item)
	{
		RepairableComponent repairableComponent;
		if (!item.TryGetItemComponent<RepairableComponent>(out repairableComponent))
		{
			return false;
		}
		Dictionary<ERepairStrategyType, BackendConfigSettingsClass.GClass1717.GClass1718> repairStrategies = Singleton<BackendConfigSettingsClass>.Instance.RepairSettings.RepairStrategies;
		ItemTemplate template = item.Template;
		foreach (ERepairStrategyType key in this.RepairStrategyTypes)
		{
			BackendConfigSettingsClass.GClass1717.GClass1718 gclass;
			if (!repairStrategies.TryGetValue(key, out gclass))
			{
				return false;
			}
			foreach (string text in gclass.Filter)
			{
				if (template._id == text || template.IsChildOf(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04009EBE RID: 40638
	[JsonProperty("RepairKit")]
	[GAttribute26]
	public readonly RepairKitComponent RepairKitComponent;

	// Token: 0x04009EBF RID: 40639
	[NonSerialized]
	public RepairKitsTemplateClass RepairKitsTemplateClass;
}
