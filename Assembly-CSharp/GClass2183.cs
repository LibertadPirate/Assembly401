using System;
using EFT;

// Token: 0x02001179 RID: 4473
public class GClass2183
{
	// Token: 0x17001582 RID: 5506
	// (get) Token: 0x06008D89 RID: 36233 RVA: 0x001D6E41 File Offset: 0x001D5041
	// (set) Token: 0x06008D8A RID: 36234 RVA: 0x001D6E49 File Offset: 0x001D5049
	public EWishlistGroup Group
	{
		get
		{
			return (EWishlistGroup)this.Int_0;
		}
		set
		{
			this.Int_0 = (int)value;
		}
	}

	// Token: 0x06008D8B RID: 36235 RVA: 0x001D6E52 File Offset: 0x001D5052
	public GClass2183(MongoID templateId, EWishlistGroup group)
	{
		this.TemplateId = templateId;
		this.Int_0 = (int)group;
	}

	// Token: 0x040074BE RID: 29886
	public readonly MongoID TemplateId;

	// Token: 0x040074BF RID: 29887
	[NonSerialized]
	public int Int_0;
}
