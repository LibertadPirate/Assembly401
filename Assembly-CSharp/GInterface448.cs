using System;
using System.Collections.Generic;

// Token: 0x02001B48 RID: 6984
public interface GInterface448<T> where T : GInterface448<T>, IEnumerable<!0>
{
	// Token: 0x17002438 RID: 9272
	// (get) Token: 0x0600D3D2 RID: 54226
	string Id { get; }

	// Token: 0x17002439 RID: 9273
	// (get) Token: 0x0600D3D3 RID: 54227
	T Parent { get; }

	// Token: 0x0600D3D4 RID: 54228
	bool TryGetChildById(string id, out T child);

	// Token: 0x1700243A RID: 9274
	// (get) Token: 0x0600D3D5 RID: 54229
	Dictionary<string, T>.ValueCollection Children { get; }
}
