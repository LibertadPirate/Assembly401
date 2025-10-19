using System;
using System.Collections.Generic;
using EFT;

// Token: 0x02000FD0 RID: 4048
public abstract class GClass1854 : IViewFilter
{
	// Token: 0x1700129B RID: 4763
	// (get) Token: 0x06007D88 RID: 32136
	public abstract HashSet<EBodyModelPart> AllowedParts { get; }

	// Token: 0x06007D89 RID: 32137 RVA: 0x0046D400 File Offset: 0x0046B600
	public GClass2197 FilterCustomization(GClass2197 customization)
	{
		GClass2197 gclass = new GClass2197(customization);
		foreach (EBodyModelPart ebodyModelPart in GClass866<EBodyModelPart>.Values)
		{
			if (!this.AllowedParts.Contains(ebodyModelPart))
			{
				gclass.Remove(ebodyModelPart);
			}
		}
		return gclass;
	}

	// Token: 0x06007D8A RID: 32138 RVA: 0x001CBCAF File Offset: 0x001C9EAF
	public GClass1854()
	{
	}
}
