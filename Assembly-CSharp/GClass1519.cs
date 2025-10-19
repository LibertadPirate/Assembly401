using System;
using System.Threading;
using UnityEngine;

// Token: 0x02000E78 RID: 3704
public class GClass1519<T> : IProgress<T>
{
	// Token: 0x06007294 RID: 29332 RVA: 0x001C4E6A File Offset: 0x001C306A
	public GClass1519(Action<T> handler, CancellationToken cancellationToken = default(CancellationToken))
	{
		this.Action_0 = handler;
		this.CancellationToken_0 = cancellationToken;
	}

	// Token: 0x06007295 RID: 29333 RVA: 0x004505F4 File Offset: 0x0044E7F4
	public void Report(T value)
	{
		CancellationToken cancellationToken_ = this.CancellationToken_0;
		if (!cancellationToken_.IsCancellationRequested)
		{
			try
			{
				this.Action_0(value);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x0400636D RID: 25453
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x0400636E RID: 25454
	[NonSerialized]
	public CancellationToken CancellationToken_0;
}
