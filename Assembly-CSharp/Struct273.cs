using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F18 RID: 3864
public struct Struct273
{
	// Token: 0x06007836 RID: 30774 RVA: 0x001C8A37 File Offset: 0x001C6C37
	public Struct273(int group, int category)
	{
		this = default(Struct273);
		this.Group = group;
		this.Category = category;
	}

	// Token: 0x06007837 RID: 30775 RVA: 0x00460840 File Offset: 0x0045EA40
	public override bool Equals(object obj)
	{
		if (obj is Struct273)
		{
			Struct273 @struct = (Struct273)obj;
			if (@struct.Group == this.Group && @struct.Category == this.Category)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06007838 RID: 30776 RVA: 0x00460880 File Offset: 0x0045EA80
	public override int GetHashCode()
	{
		return this.Group.GetHashCode() ^ this.Category.GetHashCode();
	}

	// Token: 0x1700110C RID: 4364
	// (get) Token: 0x06007839 RID: 30777 RVA: 0x001C8A4E File Offset: 0x001C6C4E
	// (set) Token: 0x0600783A RID: 30778 RVA: 0x001C8A56 File Offset: 0x001C6C56
	public int Group { readonly get; set; }

	// Token: 0x1700110D RID: 4365
	// (get) Token: 0x0600783B RID: 30779 RVA: 0x001C8A5F File Offset: 0x001C6C5F
	// (set) Token: 0x0600783C RID: 30780 RVA: 0x001C8A67 File Offset: 0x001C6C67
	public int Category { readonly get; set; }

	// Token: 0x040065BE RID: 26046
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040065BF RID: 26047
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
