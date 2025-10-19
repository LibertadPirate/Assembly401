using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;

// Token: 0x020013DE RID: 5086
public class GClass2436 : GClass2431
{
	// Token: 0x17001840 RID: 6208
	// (get) Token: 0x0600A37E RID: 41854 RVA: 0x001E48F4 File Offset: 0x001E2AF4
	// (set) Token: 0x0600A37F RID: 41855 RVA: 0x001E48FC File Offset: 0x001E2AFC
	public new GStruct296 CompleteItemsCount { get; set; }

	// Token: 0x17001841 RID: 6209
	// (get) Token: 0x0600A380 RID: 41856 RVA: 0x001E4905 File Offset: 0x001E2B05
	public override EHideoutNotificationType NotificationType
	{
		get
		{
			return EHideoutNotificationType.ScavCaseReady;
		}
	}

	// Token: 0x17001842 RID: 6210
	// (get) Token: 0x0600A381 RID: 41857 RVA: 0x001E4909 File Offset: 0x001E2B09
	public override float ReductionCoefficient
	{
		get
		{
			return base.ReductionCoefficient * this.FenceTraderInfo_0.FenceLoyalty.ScavCaseTimeModifier;
		}
	}

	// Token: 0x17001843 RID: 6211
	// (get) Token: 0x0600A382 RID: 41858 RVA: 0x001E4922 File Offset: 0x001E2B22
	// (set) Token: 0x0600A383 RID: 41859 RVA: 0x001E4925 File Offset: 0x001E2B25
	public override bool CanStart
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	// Token: 0x0600A384 RID: 41860 RVA: 0x001E4927 File Offset: 0x001E2B27
	public GClass2436(Profile.FenceTraderInfo fenceTraderInfo)
	{
		this.FenceTraderInfo_0 = fenceTraderInfo;
	}

	// Token: 0x0600A385 RID: 41861 RVA: 0x001E4942 File Offset: 0x001E2B42
	public override void InitDetails(AreaData data)
	{
		base.InitDetails(data);
		this.Gclass2448_1.Type = EDetailsType.Collecting;
	}

	// Token: 0x0600A386 RID: 41862 RVA: 0x004EC30C File Offset: 0x004EA50C
	public override void InitProduction(List<HideoutProductionsDataClass> productions)
	{
		base.InitProduction(productions);
		if (!this.HasCompletedItems)
		{
			return;
		}
		this.CompleteItemsCount = default(GStruct296);
		foreach (HideoutProductionsDataClass hideoutProductionsDataClass in productions)
		{
			ProductionBuildAbstractClass productionBuildAbstractClass;
			if (this.CompleteItemsStorage.GetItemsCount(hideoutProductionsDataClass.RecipeId) > 0 && base.Schemes.TryGetValue(hideoutProductionsDataClass.RecipeId, out productionBuildAbstractClass))
			{
				GClass2441 gclass = productionBuildAbstractClass as GClass2441;
				if (gclass != null)
				{
					this.CompleteItemsCount = this.CompleteItemsCount.Extend(gclass.endProducts.Total);
				}
			}
		}
	}

	// Token: 0x0600A387 RID: 41863 RVA: 0x004EC3C8 File Offset: 0x004EA5C8
	public override void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
	{
		base.ApplySkillsAndBuffsOnInit(skillManager);
		base.Int32_0 = 1;
		if (skillManager.EliteCrafting.Value)
		{
			this.method_12();
		}
		this.UpdateProductionTimeReduction(skillManager.SingleCraftTimeReduce);
		this.UpdateScavCaseDiscount(skillManager.CharismaEliteScavCaseDiscount);
	}

	// Token: 0x0600A388 RID: 41864 RVA: 0x004EC418 File Offset: 0x004EA618
	public void method_12()
	{
		BackendConfigSettingsClass.GClass1757 crafting = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.Crafting;
		base.Int32_0 = (int)crafting.EliteExtraProductions + 1;
	}

	// Token: 0x0600A389 RID: 41865 RVA: 0x001E4957 File Offset: 0x001E2B57
	public override void InitAreaDataEarly(AreaData data)
	{
		base.InitAreaDataEarly(data);
		this.UpdateScavCaseDiscount(this.Float_2);
	}

	// Token: 0x0600A38A RID: 41866 RVA: 0x004EC444 File Offset: 0x004EA644
	public void UpdateScavCaseDiscount(float value)
	{
		this.Float_2 = value;
		foreach (KeyValuePair<string, ProductionBuildAbstractClass> keyValuePair in base.Schemes)
		{
			Requirement[] requirements = keyValuePair.Value.requirements;
			for (int i = 0; i < requirements.Length; i++)
			{
				ItemRequirement itemRequirement = requirements[i] as ItemRequirement;
				if (itemRequirement != null)
				{
					itemRequirement.CountModifier = (GClass3130.IsCurrencyId(itemRequirement.TemplateId) ? this.Float_2 : 0f);
				}
			}
		}
	}

	// Token: 0x0600A38B RID: 41867 RVA: 0x004EC4E8 File Offset: 0x004EA6E8
	public override Item CreateCompleteItem(ProductionBuildAbstractClass scheme)
	{
		GClass2441 gclass = scheme as GClass2441;
		if (gclass == null)
		{
			return base.CreateCompleteItem(scheme);
		}
		this.CompleteItemsCount = gclass.endProducts.Total;
		this.CompleteItemsStorage.AddItem(scheme._id, null);
		return null;
	}

	// Token: 0x0600A38C RID: 41868 RVA: 0x004EC52C File Offset: 0x004EA72C
	public override void GetItems(string schemeId)
	{
		this.CompleteItemsCount = default(GStruct296);
		if (this.CompleteItemsStorage.GetItemsCount(schemeId) <= 0)
		{
			return;
		}
		base.method_6(this.Item_0);
		this.CompleteItemsStorage.Clear(schemeId);
		this.Gclass2448_0.IsActive = false;
		base.IsFulfilled = false;
	}

	// Token: 0x040084C0 RID: 33984
	[NonSerialized]
	public float Float_2;

	// Token: 0x040084C1 RID: 33985
	[NonSerialized]
	public Item[] Item_0 = new Item[0];

	// Token: 0x040084C2 RID: 33986
	[NonSerialized]
	public Profile.FenceTraderInfo FenceTraderInfo_0;

	// Token: 0x040084C3 RID: 33987
	[CompilerGenerated]
	[NonSerialized]
	public GStruct296 Gstruct296_0;
}
