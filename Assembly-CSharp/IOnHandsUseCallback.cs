using System;
using Comfort.Common;

// Token: 0x020010CE RID: 4302
public interface IOnHandsUseCallback : IHandsController
{
	// Token: 0x06008692 RID: 34450
	void SetOnUsedCallback(Callback<IOnHandsUseCallback> callback);

	// Token: 0x06008693 RID: 34451
	Callback<IOnHandsUseCallback> GetOnUsedCallback();
}
