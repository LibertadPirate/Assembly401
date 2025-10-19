using System;
using System.Buffers;

// Token: 0x0200189D RID: 6301
public abstract class GClass3093
{
	// Token: 0x0600C544 RID: 50500 RVA: 0x001FA3A0 File Offset: 0x001F85A0
	public static GStruct419<T> Rent<T>(this ArrayPool<T> pool, int count, out T[] polledArray)
	{
		if (pool == null)
		{
			throw new ArgumentNullException("pool");
		}
		polledArray = pool.Rent(count);
		return new GStruct419<T>(pool, polledArray);
	}
}
