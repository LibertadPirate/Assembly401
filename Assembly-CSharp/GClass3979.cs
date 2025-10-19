using System;
using System.Collections.Generic;

// Token: 0x020020FE RID: 8446
public class GClass3979 : IEqualityComparer<GStruct455>
{
	// Token: 0x06010828 RID: 67624 RVA: 0x0022BCEE File Offset: 0x00229EEE
	public bool Equals(GStruct455 x, GStruct455 y)
	{
		return x.Equals(y);
	}

	// Token: 0x06010829 RID: 67625 RVA: 0x0022BCF8 File Offset: 0x00229EF8
	public int GetHashCode(GStruct455 obj)
	{
		return 391 + obj.NormalizedGripPosition.GetHashCode();
	}
}
