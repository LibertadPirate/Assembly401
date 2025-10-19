using System;
using System.Collections;
using System.Collections.Generic;
using Diz.Binding;

// Token: 0x02000EB7 RID: 3767
public interface GInterface155<out T> : GInterface156<T>, IEnumerable<!0>, IEnumerable
{
	// Token: 0x1700103A RID: 4154
	// (get) Token: 0x06007435 RID: 29749
	BindableEvent ItemsChanged { get; }
}
