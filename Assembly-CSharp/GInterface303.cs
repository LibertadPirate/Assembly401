using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;

// Token: 0x0200165B RID: 5723
public interface GInterface303
{
	// Token: 0x17001CCA RID: 7370
	// (get) Token: 0x0600B5B2 RID: 46514
	VaultingPoint MaxWeightPoint { get; }

	// Token: 0x0600B5B3 RID: 46515
	void CalculateWeights(List<VaultingPoint> hits);
}
