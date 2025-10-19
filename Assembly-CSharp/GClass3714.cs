using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001D00 RID: 7424
public class GClass3714
{
	// Token: 0x0600E389 RID: 58249 RVA: 0x0020F42C File Offset: 0x0020D62C
	public string GetReadableName()
	{
		if (string.IsNullOrEmpty(this.Name) && this.Template != null)
		{
			return this.Template.GetType().Name;
		}
		return this.Name;
	}

	// Token: 0x0400ABD7 RID: 43991
	public ItemTemplate Template;

	// Token: 0x0400ABD8 RID: 43992
	public string Name;

	// Token: 0x0400ABD9 RID: 43993
	public string Id;

	// Token: 0x0400ABDA RID: 43994
	public readonly List<GClass3714> Children = new List<GClass3714>();

	// Token: 0x0400ABDB RID: 43995
	[NonSerialized]
	public bool Bool_0;
}
