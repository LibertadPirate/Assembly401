using System;
using System.Collections.Generic;
using Diz.Binding;

// Token: 0x02000EBA RID: 3770
public interface GInterface157<T> where T : IUpdatable<T>
{
	// Token: 0x06007442 RID: 29762
	void UpdateItems(ICollection<T> newItems);
}
