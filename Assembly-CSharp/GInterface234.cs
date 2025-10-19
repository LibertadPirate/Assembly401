using System;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020012D5 RID: 4821
public interface GInterface234
{
	// Token: 0x17001727 RID: 5927
	// (get) Token: 0x06009BD5 RID: 39893
	[JsonIgnore]
	IExchangeRequirement[] Requirements { get; }

	// Token: 0x17001728 RID: 5928
	// (get) Token: 0x06009BD6 RID: 39894
	[JsonIgnore]
	Item Item { get; }

	// Token: 0x17001729 RID: 5929
	// (get) Token: 0x06009BD7 RID: 39895
	EMemberCategory MemberType { get; }

	// Token: 0x1700172A RID: 5930
	// (get) Token: 0x06009BD8 RID: 39896
	int CurrentItemCount { get; }

	// Token: 0x1700172B RID: 5931
	// (get) Token: 0x06009BD9 RID: 39897
	bool OnlyMoney { get; }

	// Token: 0x1700172C RID: 5932
	// (get) Token: 0x06009BDA RID: 39898
	string Id { get; }

	// Token: 0x1700172D RID: 5933
	// (get) Token: 0x06009BDB RID: 39899
	bool SellInOnePiece { get; }

	// Token: 0x1700172E RID: 5934
	// (get) Token: 0x06009BDC RID: 39900
	DateTime EndTime { get; }

	// Token: 0x1700172F RID: 5935
	// (get) Token: 0x06009BDD RID: 39901
	int BuyRestrictionMax { get; }

	// Token: 0x17001730 RID: 5936
	// (get) Token: 0x06009BDE RID: 39902
	// (set) Token: 0x06009BDF RID: 39903
	int BuyRestrictionCurrent { get; set; }
}
