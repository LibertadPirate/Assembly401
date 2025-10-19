using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;

// Token: 0x02001648 RID: 5704
public interface GInterface296
{
	// Token: 0x17001C8E RID: 7310
	// (get) Token: 0x0600B53A RID: 46394
	float Tolerance { get; }

	// Token: 0x0600B53B RID: 46395
	List<VaultingPoint> Approximate(List<VaultingPoint> points);
}
