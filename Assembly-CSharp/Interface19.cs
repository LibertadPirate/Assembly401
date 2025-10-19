using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001AC3 RID: 6851
public interface Interface19
{
	// Token: 0x0600D0FB RID: 53499
	Task<IResult> Start();

	// Token: 0x0600D0FC RID: 53500
	void Proceed(bool success = true);

	// Token: 0x0600D0FD RID: 53501
	void TryProceedForItem(Item magazine);
}
