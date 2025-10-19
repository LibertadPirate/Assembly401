using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AF3 RID: 6899
public interface GInterface443 : GInterface438
{
	// Token: 0x170023DE RID: 9182
	// (get) Token: 0x0600D222 RID: 53794
	Item Item1 { get; }

	// Token: 0x170023DF RID: 9183
	// (get) Token: 0x0600D223 RID: 53795
	[CanBeNull]
	ItemAddress From1 { get; }

	// Token: 0x170023E0 RID: 9184
	// (get) Token: 0x0600D224 RID: 53796
	[CanBeNull]
	ItemAddress To1 { get; }
}
