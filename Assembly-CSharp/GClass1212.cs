using System;
using System.Collections.Generic;

// Token: 0x02000BB3 RID: 2995
public abstract class GClass1212
{
	// Token: 0x06005D69 RID: 23913 RVA: 0x001B67CA File Offset: 0x001B49CA
	public static GClass1210 AllocateBakeBuffer()
	{
		if (GClass1212.Queue_0 == null)
		{
			GClass1212.Queue_0 = new Queue<GClass1210>();
		}
		if (GClass1212.Queue_0.Count == 0)
		{
			return new GClass1210(65535);
		}
		GClass1210 gclass = GClass1212.Queue_0.Dequeue();
		gclass.Reset();
		return gclass;
	}

	// Token: 0x06005D6A RID: 23914 RVA: 0x001B6804 File Offset: 0x001B4A04
	public static void ReuseBakeBuffer(GClass1210 buffer)
	{
		if (GClass1212.Queue_0 == null)
		{
			throw new InvalidOperationException("No buffers were allocated yet");
		}
		GClass1212.Queue_0.Enqueue(buffer);
	}

	// Token: 0x06005D6B RID: 23915 RVA: 0x001B6823 File Offset: 0x001B4A23
	public static GClass1211 AllocateExchangeBuffer()
	{
		if (GClass1212.Queue_1 == null)
		{
			GClass1212.Queue_1 = new Queue<GClass1211>();
		}
		if (GClass1212.Queue_1.Count == 0)
		{
			return new GClass1211(65535);
		}
		GClass1211 gclass = GClass1212.Queue_1.Dequeue();
		gclass.Reset();
		return gclass;
	}

	// Token: 0x06005D6C RID: 23916 RVA: 0x001B685D File Offset: 0x001B4A5D
	public static void ReuseExchangeBuffer(GClass1211 buffer)
	{
		if (GClass1212.Queue_1 == null)
		{
			throw new InvalidOperationException("No buffers were allocated yet");
		}
		GClass1212.Queue_1.Enqueue(buffer);
	}

	// Token: 0x040052E7 RID: 21223
	public const int BAKE_INDEX_BUFFER_SIZE = 65535;

	// Token: 0x040052E8 RID: 21224
	[NonSerialized]
	public static Queue<GClass1210> Queue_0;

	// Token: 0x040052E9 RID: 21225
	[NonSerialized]
	public static Queue<GClass1211> Queue_1;
}
