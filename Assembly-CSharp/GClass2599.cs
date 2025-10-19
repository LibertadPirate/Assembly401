using System;
using System.Collections.Generic;

// Token: 0x02001558 RID: 5464
public class GClass2599 : IEqualityComparer<GStruct303>
{
	// Token: 0x0600AD6B RID: 44395 RVA: 0x001EB370 File Offset: 0x001E9570
	public bool Equals(GStruct303 x, GStruct303 y)
	{
		return x._ST_WindGlobal.Equals(y._ST_WindGlobal) && x._ST_WindBranchAdherences.Equals(y._ST_WindBranchAdherences);
	}

	// Token: 0x0600AD6C RID: 44396 RVA: 0x001EB39A File Offset: 0x001E959A
	public int GetHashCode(GStruct303 obj)
	{
		return obj._ST_WindGlobal.GetHashCode() * 397 ^ obj._ST_WindBranchAdherences.GetHashCode();
	}
}
