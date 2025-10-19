using System;
using System.Collections.Generic;

// Token: 0x02000738 RID: 1848
public class GClass902 : IEqualityComparer<SpatialAudioRoom>
{
	// Token: 0x06003D29 RID: 15657 RVA: 0x001A00F5 File Offset: 0x0019E2F5
	public bool Equals(SpatialAudioRoom x, SpatialAudioRoom y)
	{
		return !(x == null) && !(y == null) && x.ID == y.ID;
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x001A011C File Offset: 0x0019E31C
	public int GetHashCode(SpatialAudioRoom obj)
	{
		if (obj == null)
		{
			return 0;
		}
		return (int)(221 + obj.ID);
	}
}
