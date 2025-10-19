using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x020010CB RID: 4299
public interface GInterface205<T> : GInterface204, IHandsController where T : Item
{
	// Token: 0x1700148A RID: 5258
	// (get) Token: 0x06008690 RID: 34448
	T Item { get; }

	// Token: 0x06008691 RID: 34449
	void SetOnUsedCallback(Callback<GInterface205<T>> callback);
}
