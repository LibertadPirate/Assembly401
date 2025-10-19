using System;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x0200149B RID: 5275
public interface GInterface262
{
	// Token: 0x0600A90C RID: 43276
	Task Fold(bool mute, CancellationToken token);

	// Token: 0x0600A90D RID: 43277
	Task Unfold(bool mute, CancellationToken token);

	// Token: 0x0600A90E RID: 43278
	Task Rocking(CancellationToken token);
}
