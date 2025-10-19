using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000EB8 RID: 3768
public interface GInterface156<out T> : IEnumerable<!0>, IEnumerable
{
	// Token: 0x14000170 RID: 368
	// (add) Token: 0x06007436 RID: 29750
	// (remove) Token: 0x06007437 RID: 29751
	event Action<T> ItemAdded;

	// Token: 0x14000171 RID: 369
	// (add) Token: 0x06007438 RID: 29752
	// (remove) Token: 0x06007439 RID: 29753
	event Action<T> ItemRemoved;

	// Token: 0x14000172 RID: 370
	// (add) Token: 0x0600743A RID: 29754
	// (remove) Token: 0x0600743B RID: 29755
	event Action<IEnumerable<T>> ItemsAdded;

	// Token: 0x14000173 RID: 371
	// (add) Token: 0x0600743C RID: 29756
	// (remove) Token: 0x0600743D RID: 29757
	event Action<IEnumerable<T>> ItemsRemoved;

	// Token: 0x14000174 RID: 372
	// (add) Token: 0x0600743E RID: 29758
	// (remove) Token: 0x0600743F RID: 29759
	event Action AllItemsRemoved;
}
