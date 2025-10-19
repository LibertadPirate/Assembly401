using System;
using System.Collections.Generic;

// Token: 0x02002103 RID: 8451
public class GClass3981 : IEqualityComparer<GStruct456>
{
	// Token: 0x0601084C RID: 67660 RVA: 0x0022BF71 File Offset: 0x0022A171
	public bool Equals(GStruct456 v1, GStruct456 v2)
	{
		return v1.Equals(v2);
	}

	// Token: 0x0601084D RID: 67661 RVA: 0x0022BF7B File Offset: 0x0022A17B
	public int GetHashCode(GStruct456 obj)
	{
		return obj.GetHashCode();
	}
}
