using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;

// Token: 0x0200164B RID: 5707
public interface GInterface297
{
	// Token: 0x17001C97 RID: 7319
	// (get) Token: 0x0600B553 RID: 46419
	List<VaultingPoint> ForwardWorldHitPoints { get; }

	// Token: 0x17001C98 RID: 7320
	// (get) Token: 0x0600B554 RID: 46420
	List<VaultingPoint> VerticalWorldHitPoints { get; }

	// Token: 0x17001C99 RID: 7321
	// (get) Token: 0x0600B555 RID: 46421
	List<VaultingPoint> AllWorldHitPoints { get; }

	// Token: 0x0600B556 RID: 46422
	void RecalculateGrid(GInterface295 data);

	// Token: 0x0600B557 RID: 46423
	void CalculateHitPoints();
}
