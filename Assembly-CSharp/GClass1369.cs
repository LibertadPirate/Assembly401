using System;
using UnityEngine;

// Token: 0x02000D13 RID: 3347
public abstract class GClass1369
{
	// Token: 0x06006824 RID: 26660 RVA: 0x001BD95A File Offset: 0x001BBB5A
	public static void CheckMaxSize(int size, uint maxSize = 1600U)
	{
		if (size <= 0 || (long)size > (long)((ulong)maxSize))
		{
			Debug.LogErrorFormat("serialized data size:{0} maxSize:{1}", new object[]
			{
				size,
				maxSize
			});
			throw GClass1369.InvalidMaxSize(size, maxSize);
		}
	}

	// Token: 0x06006825 RID: 26661 RVA: 0x001BD990 File Offset: 0x001BBB90
	public static GException10 InvalidMaxSize(int size, uint maxSize)
	{
		return new GException10(size, maxSize);
	}

	// Token: 0x06006826 RID: 26662 RVA: 0x001BD999 File Offset: 0x001BBB99
	public static GException10 InvalidMaxSize(int size, uint maxSize, GInterface127 bitReader)
	{
		return new GException10(size, maxSize, bitReader);
	}

	// Token: 0x04005B92 RID: 23442
	public const uint PACKET_MAX_SIZE = 1600U;
}
