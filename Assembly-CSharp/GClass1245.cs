using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

// Token: 0x02000C10 RID: 3088
public abstract class GClass1245
{
	// Token: 0x17000DC6 RID: 3526
	// (get) Token: 0x06005F75 RID: 24437 RVA: 0x001B7BE1 File Offset: 0x001B5DE1
	public static IReadOnlyCollection<GClass1245.GClass1246> DebugAllocation
	{
		get
		{
			return GClass1245.ConcurrentQueue_0;
		}
	}

	// Token: 0x17000DC7 RID: 3527
	// (get) Token: 0x06005F76 RID: 24438 RVA: 0x001B7BE8 File Offset: 0x001B5DE8
	public static int NumDebugAllocs
	{
		get
		{
			return GClass1245.ConcurrentQueue_0.Count;
		}
	}

	// Token: 0x17000DC8 RID: 3528
	// (get) Token: 0x06005F77 RID: 24439 RVA: 0x001B7BF4 File Offset: 0x001B5DF4
	public static int RuntimeMemoryUsage
	{
		get
		{
			return GClass1245.ConcurrentQueue_0.Count * 65535 * 2;
		}
	}

	// Token: 0x17000DC9 RID: 3529
	// (get) Token: 0x06005F78 RID: 24440 RVA: 0x001B7C08 File Offset: 0x001B5E08
	public static int NumFreeBuffers
	{
		get
		{
			return GClass1245.ConcurrentQueue_1.Count;
		}
	}

	// Token: 0x06005F79 RID: 24441 RVA: 0x003FD320 File Offset: 0x003FB520
	public static VisibilityIndicesClass<ushort> AllocateCellArray()
	{
		VisibilityIndicesClass<ushort> visibilityIndicesClass;
		if (GClass1245.ConcurrentQueue_1.TryDequeue(out visibilityIndicesClass))
		{
			visibilityIndicesClass.Clear();
			return visibilityIndicesClass;
		}
		VisibilityIndicesClass<ushort> visibilityIndicesClass2 = new VisibilityIndicesClass<ushort>(65535);
		GClass1245.GClass1246 gclass = new GClass1245.GClass1246();
		gclass.buffer = visibilityIndicesClass2;
		GClass1245.ConcurrentQueue_0.Enqueue(gclass);
		return visibilityIndicesClass2;
	}

	// Token: 0x06005F7A RID: 24442 RVA: 0x001B7C14 File Offset: 0x001B5E14
	public static void ReuseCellArray(VisibilityIndicesClass<ushort> e)
	{
		if (e.Buffer == null || e.Buffer.Length == 0)
		{
			throw new InvalidOperationException("Attempt to reuse empty buffer reference");
		}
		GClass1245.ConcurrentQueue_1.Enqueue(e);
	}

	// Token: 0x04005420 RID: 21536
	public const int MAX_SAMPLE_ARRAY_SIZE = 65535;

	// Token: 0x04005421 RID: 21537
	public const int INDEX_SIZE = 2;

	// Token: 0x04005422 RID: 21538
	[NonSerialized]
	public static ConcurrentQueue<GClass1245.GClass1246> ConcurrentQueue_0 = new ConcurrentQueue<GClass1245.GClass1246>();

	// Token: 0x04005423 RID: 21539
	[NonSerialized]
	public static ConcurrentQueue<VisibilityIndicesClass<ushort>> ConcurrentQueue_1 = new ConcurrentQueue<VisibilityIndicesClass<ushort>>();

	// Token: 0x02002705 RID: 9989
	public class GClass1246
	{
		// Token: 0x0400E2D0 RID: 58064
		public VisibilityIndicesClass<ushort> buffer;
	}
}
