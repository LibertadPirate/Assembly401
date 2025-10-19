using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020012DE RID: 4830
public class GClass2362
{
	// Token: 0x06009C18 RID: 39960 RVA: 0x001DF83C File Offset: 0x001DDA3C
	public GClass2362(GInterface234 exchangeable, int count, List<GClass2358> items)
	{
		this.Exchangeable = exchangeable;
		this.Count = count;
		this.Items = items;
	}

	// Token: 0x06009C19 RID: 39961 RVA: 0x001DF859 File Offset: 0x001DDA59
	public GClass2362 Copy()
	{
		return new GClass2362(this.Exchangeable, this.Count, this.Items.ToList<GClass2358>());
	}

	// Token: 0x04007E84 RID: 32388
	public readonly GInterface234 Exchangeable;

	// Token: 0x04007E85 RID: 32389
	public readonly int Count;

	// Token: 0x04007E86 RID: 32390
	public readonly List<GClass2358> Items;
}
