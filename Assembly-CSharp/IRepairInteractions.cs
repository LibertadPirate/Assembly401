using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x02001515 RID: 5397
public interface IRepairInteractions
{
	// Token: 0x17001A11 RID: 6673
	// (get) Token: 0x0600ABA6 RID: 43942
	RepairControllerClass RepairController { get; }

	// Token: 0x0600ABA7 RID: 43943
	Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId);
}
