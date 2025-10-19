using System;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001516 RID: 5398
public interface IRepairer
{
	// Token: 0x17001A12 RID: 6674
	// (get) Token: 0x0600ABA8 RID: 43944
	string RepairerId { get; }

	// Token: 0x17001A13 RID: 6675
	// (get) Token: 0x0600ABA9 RID: 43945
	MongoID[] Targets { get; }

	// Token: 0x17001A14 RID: 6676
	// (get) Token: 0x0600ABAA RID: 43946
	string LocalizedName { get; }

	// Token: 0x0600ABAB RID: 43947
	double GetRepairPriceCoefficient(Item item);

	// Token: 0x0600ABAC RID: 43948
	bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance);

	// Token: 0x17001A15 RID: 6677
	// (get) Token: 0x0600ABAD RID: 43949
	double Standing { get; }

	// Token: 0x17001A16 RID: 6678
	// (get) Token: 0x0600ABAE RID: 43950
	int LoyaltyLevel { get; }

	// Token: 0x17001A17 RID: 6679
	// (get) Token: 0x0600ABAF RID: 43951
	int MaxLoyaltyLevel { get; }

	// Token: 0x17001A18 RID: 6680
	// (get) Token: 0x0600ABB0 RID: 43952
	float CurrencyCoefficient { get; }

	// Token: 0x0600ABB1 RID: 43953
	Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken);

	// Token: 0x0600ABB2 RID: 43954
	float GetRepairQuality(Item item);

	// Token: 0x0600ABB3 RID: 43955
	Task<IResult> RepairItems(RepairItem repairItems, RepairKitsItemClass draggedRepairKit = null);

	// Token: 0x0600ABB4 RID: 43956
	Vector2 GetDegradationValues(RepairableComponent repairable, Item item);
}
