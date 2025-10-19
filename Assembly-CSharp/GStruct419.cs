using System;
using System.Buffers;

// Token: 0x020018A0 RID: 6304
public struct GStruct419<T> : IDisposable
{
	// Token: 0x0600C574 RID: 50548 RVA: 0x001FA5DF File Offset: 0x001F87DF
	public GStruct419(ArrayPool<T> pool, T[] polledArray)
	{
		this.pool = pool;
		this.polledArray = polledArray;
	}

	// Token: 0x0600C575 RID: 50549 RVA: 0x001FA5EF File Offset: 0x001F87EF
	public void Dispose()
	{
		this.pool.Return(this.polledArray, false);
	}

	// Token: 0x04009B83 RID: 39811
	public ArrayPool<T> pool;

	// Token: 0x04009B84 RID: 39812
	public T[] polledArray;
}
