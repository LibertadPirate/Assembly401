using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000740 RID: 1856
public interface GInterface37
{
	// Token: 0x06003D9B RID: 15771
	bool TryGetEnhancementChance(float repairAmount, out double enhancementChance);

	// Token: 0x06003D9C RID: 15772
	string RepairabilityText(bool isRepairKit);

	// Token: 0x06003D9D RID: 15773
	int TemplateDurability();

	// Token: 0x06003D9E RID: 15774
	float Durability();

	// Token: 0x06003D9F RID: 15775
	float MaxDurability();

	// Token: 0x06003DA0 RID: 15776
	float GetCurrentDurabilityFraction();

	// Token: 0x06003DA1 RID: 15777
	float GetMaxDurabilityFraction();

	// Token: 0x06003DA2 RID: 15778
	float HowMuchRepairScoresCanAccept();

	// Token: 0x06003DA3 RID: 15779
	[return: TupleElementNames(new string[]
	{
		"hasCommonBuff",
		"hasRareBuff"
	})]
	ValueTuple<bool, bool> GetBuffState();

	// Token: 0x06003DA4 RID: 15780
	Vector2 GetDegradationValues(float repairAmount);

	// Token: 0x06003DA5 RID: 15781
	double GetPriceRate();

	// Token: 0x06003DA6 RID: 15782
	bool CanRepair(IRepairer repairer, MongoID[] excludedCategories);

	// Token: 0x06003DA7 RID: 15783
	float GetRepairQualityForDisplay();

	// Token: 0x06003DA8 RID: 15784
	float GetRepairQuality();

	// Token: 0x06003DA9 RID: 15785
	double GetRepairPrice(float repairValue, GClass904 repairKit);

	// Token: 0x06003DAA RID: 15786
	bool IsNoCorrespondingArea();

	// Token: 0x06003DAB RID: 15787
	bool IsEligibleForBuff();

	// Token: 0x06003DAC RID: 15788
	bool BrokenItemError();

	// Token: 0x06003DAD RID: 15789
	int GetCurrencyPrice(float amount);

	// Token: 0x170009B9 RID: 2489
	// (get) Token: 0x06003DAE RID: 15790
	List<GClass904> RepairKitsCollections { get; }

	// Token: 0x170009BA RID: 2490
	// (get) Token: 0x06003DAF RID: 15791
	IEnumerable<IRepairer> Repairers { get; }

	// Token: 0x170009BB RID: 2491
	// (get) Token: 0x06003DB0 RID: 15792
	// (set) Token: 0x06003DB1 RID: 15793
	IRepairer CurrentRepairer { get; set; }

	// Token: 0x06003DB2 RID: 15794
	void AddRepairKitToRepairers(RepairKitsItemClass repairKit);

	// Token: 0x06003DB3 RID: 15795
	Task<IResult> RepairItem(float repairAmount, RepairKitsItemClass draggedRepairKit);
}
