using System;
using System.Collections.Generic;

// Token: 0x020014DD RID: 5341
public class GClass2518 : GClass2516
{
	// Token: 0x1700199E RID: 6558
	// (get) Token: 0x0600AA86 RID: 43654 RVA: 0x001E97AD File Offset: 0x001E79AD
	public override string Description
	{
		get
		{
			return string.Format("{0} canceled friend request".Localized(null), "Player".Localized(null));
		}
	}

	// Token: 0x1700199F RID: 6559
	// (get) Token: 0x0600AA87 RID: 43655 RVA: 0x001E97CA File Offset: 0x001E79CA
	public override HashSet<string> RequestsCache
	{
		get
		{
			return GClass2518.HashSet_0;
		}
	}

	// Token: 0x04008995 RID: 35221
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();
}
