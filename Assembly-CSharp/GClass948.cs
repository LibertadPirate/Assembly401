using System;
using System.Threading;
using UnityEngine;

// Token: 0x0200083E RID: 2110
public class GClass948<T> : IProgress<T>
{
	// Token: 0x06004466 RID: 17510 RVA: 0x001A5277 File Offset: 0x001A3477
	public GClass948(int systemCount, GInterface47<T> numericOps, Action<T> handler, CancellationToken cancellationToken = default(CancellationToken))
	{
		this.Int_0 = systemCount;
		this.Ginterface47_0 = numericOps;
		this.Action_0 = handler;
		this.CancellationToken_0 = cancellationToken;
		this.Gparam_0 = new T[systemCount];
	}

	// Token: 0x06004467 RID: 17511 RVA: 0x0037C880 File Offset: 0x0037AA80
	public void UpdateProgress(int systemIndex, T progressValue)
	{
		if (systemIndex >= 0 && systemIndex < this.Int_0)
		{
			CancellationToken cancellationToken_ = this.CancellationToken_0;
			if (!cancellationToken_.IsCancellationRequested)
			{
				this.Gparam_0[systemIndex] = progressValue;
				T t = default(T);
				try
				{
					foreach (T y in this.Gparam_0)
					{
						t = this.Ginterface47_0.Add(t, y);
					}
					t = this.Ginterface47_0.Divide(t, this.Int_0);
					this.Action_0(t);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			return;
		}
		Debug.LogError(string.Format("Invalid system index: {0}", systemIndex));
	}

	// Token: 0x06004468 RID: 17512 RVA: 0x0037C940 File Offset: 0x0037AB40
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

	// Token: 0x04003818 RID: 14360
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003819 RID: 14361
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x0400381A RID: 14362
	[NonSerialized]
	public CancellationToken CancellationToken_0;

	// Token: 0x0400381B RID: 14363
	[NonSerialized]
	public GInterface47<T> Ginterface47_0;

	// Token: 0x0400381C RID: 14364
	[NonSerialized]
	public Action<T> Action_0;
}
