using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AF4 RID: 6900
public interface GInterface444 : GInterface443, GInterface438
{
	// Token: 0x170023E1 RID: 9185
	// (get) Token: 0x0600D225 RID: 53797
	Item Item2 { get; }

	// Token: 0x170023E2 RID: 9186
	// (get) Token: 0x0600D226 RID: 53798
	[CanBeNull]
	ItemAddress From2 { get; }

	// Token: 0x170023E3 RID: 9187
	// (get) Token: 0x0600D227 RID: 53799
	[CanBeNull]
	ItemAddress To2 { get; }
}
