using System;
using EFT;

// Token: 0x02001997 RID: 6551
public class GClass3341 : InfoItemClass
{
	// Token: 0x17002116 RID: 8470
	// (get) Token: 0x0600C991 RID: 51601 RVA: 0x001FD0F4 File Offset: 0x001FB2F4
	public MongoID DialogId
	{
		get
		{
			return this.Gclass3224_0.DialogId;
		}
	}

	// Token: 0x0600C992 RID: 51602 RVA: 0x001FD101 File Offset: 0x001FB301
	public GClass3341(string id, GClass3224 template) : base(id, template)
	{
		this.Gclass3224_0 = template;
	}

	// Token: 0x04009DB5 RID: 40373
	[NonSerialized]
	public GClass3224 Gclass3224_0;
}
