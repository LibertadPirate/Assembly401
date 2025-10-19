using System;
using System.Collections.Generic;

// Token: 0x02000EA2 RID: 3746
public interface GInterface153<T, U>
{
	// Token: 0x14000162 RID: 354
	// (add) Token: 0x060073B2 RID: 29618
	// (remove) Token: 0x060073B3 RID: 29619
	event Action<T, U> ItemAdded;

	// Token: 0x14000163 RID: 355
	// (add) Token: 0x060073B4 RID: 29620
	// (remove) Token: 0x060073B5 RID: 29621
	event Action<T> ItemRemoved;

	// Token: 0x17001030 RID: 4144
	// (get) Token: 0x060073B6 RID: 29622
	IEnumerable<KeyValuePair<T, U>> Items { get; }
}
