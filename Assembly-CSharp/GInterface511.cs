using System;
using EFT.InventoryLogic;

// Token: 0x02002110 RID: 8464
public interface GInterface511
{
	// Token: 0x17002BBF RID: 11199
	// (get) Token: 0x060108AC RID: 67756
	float ExplosionRadius { get; }

	// Token: 0x17002BC0 RID: 11200
	// (get) Token: 0x060108AD RID: 67757
	float PropagationSpeed { get; }

	// Token: 0x17002BC1 RID: 11201
	// (get) Token: 0x060108AE RID: 67758
	float ArmingTime { get; }

	// Token: 0x17002BC2 RID: 11202
	// (get) Token: 0x060108AF RID: 67759
	WeightMultipliers WeightMultipliers { get; }
}
