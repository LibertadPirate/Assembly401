using System;
using System.Runtime.CompilerServices;

// Token: 0x02000E92 RID: 3730
public interface GInterface151 : INotifyCompletion
{
	// Token: 0x17001011 RID: 4113
	// (get) Token: 0x060072F6 RID: 29430
	bool IsCompleted { get; }

	// Token: 0x060072F7 RID: 29431
	void GetResult();
}
