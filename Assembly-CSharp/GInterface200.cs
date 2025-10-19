using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020010C4 RID: 4292
public interface GInterface200
{
	// Token: 0x1700147B RID: 5243
	// (get) Token: 0x06008648 RID: 34376
	Weapon Weapon { get; }

	// Token: 0x06008649 RID: 34377
	void RecalculateErgonomic();

	// Token: 0x1700147C RID: 5244
	// (get) Token: 0x0600864A RID: 34378
	float ErgonomicWeight { get; }

	// Token: 0x1700147D RID: 5245
	// (get) Token: 0x0600864B RID: 34379
	float TotalErgonomics { get; }

	// Token: 0x1700147E RID: 5246
	// (get) Token: 0x0600864C RID: 34380
	BifacialTransform CurrentFireport { get; }

	// Token: 0x1700147F RID: 5247
	// (get) Token: 0x0600864D RID: 34381
	bool MouseLookControl { get; }
}
