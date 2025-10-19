using System;
using System.Collections.Generic;

// Token: 0x020012EF RID: 4847
public class GClass2370 : GInterface235
{
	// Token: 0x06009C30 RID: 39984 RVA: 0x001DF97F File Offset: 0x001DDB7F
	public bool HasValue()
	{
		return !this.value.IsNullOrEmpty<int>();
	}

	// Token: 0x04007EC3 RID: 32451
	public List<int> value = new List<int>();
}
