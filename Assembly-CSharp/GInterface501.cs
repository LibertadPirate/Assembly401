using System;
using EFT.UI;

// Token: 0x020020D4 RID: 8404
public interface GInterface501
{
	// Token: 0x14000458 RID: 1112
	// (add) Token: 0x060106F1 RID: 67313
	// (remove) Token: 0x060106F2 RID: 67314
	event Action<PocketMapConfig> BundleReceived;

	// Token: 0x060106F3 RID: 67315
	void RequestBundle(int scaleVariant);
}
