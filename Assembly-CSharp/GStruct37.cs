using System;
using System.Collections.Generic;

// Token: 0x02000606 RID: 1542
public struct GStruct37 : IEqualityComparer<EPlayerState>
{
	// Token: 0x060033E4 RID: 13284 RVA: 0x0019930F File Offset: 0x0019750F
	public bool Equals(EPlayerState x, EPlayerState y)
	{
		return x == y;
	}

	// Token: 0x060033E5 RID: 13285 RVA: 0x00199315 File Offset: 0x00197515
	public int GetHashCode(EPlayerState obj)
	{
		return (int)obj;
	}
}
