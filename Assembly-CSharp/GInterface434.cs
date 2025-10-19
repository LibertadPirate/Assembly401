using System;
using EFT.InventoryLogic;

// Token: 0x02001AC7 RID: 6855
public interface GInterface434
{
	// Token: 0x1700239B RID: 9115
	// (get) Token: 0x0600D105 RID: 53509
	ECommandResult Result { get; }

	// Token: 0x0600D106 RID: 53510
	void Execute();

	// Token: 0x0600D107 RID: 53511
	void Revert();
}
