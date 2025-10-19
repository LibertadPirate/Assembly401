using System;
using System.Collections.Generic;

// Token: 0x020006F0 RID: 1776
public class GClass876 : IEqualityComparer<GuidReference>
{
	// Token: 0x06003A9D RID: 15005 RVA: 0x0019E5C0 File Offset: 0x0019C7C0
	public bool Equals(GuidReference x, GuidReference y)
	{
		return x.ObjectGuid == y.ObjectGuid;
	}

	// Token: 0x06003A9E RID: 15006 RVA: 0x003540C4 File Offset: 0x003522C4
	public int GetHashCode(GuidReference obj)
	{
		return obj.ObjectGuid.GetHashCode();
	}
}
