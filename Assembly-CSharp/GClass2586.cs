using System;

// Token: 0x0200152B RID: 5419
public class GClass2586 : GInterface271, GInterface273
{
	// Token: 0x0600AC70 RID: 44144 RVA: 0x001EA8E8 File Offset: 0x001E8AE8
	public GClass2586(params GInterface273[] components)
	{
		this.Ginterface273_0 = components;
	}

	// Token: 0x0600AC71 RID: 44145 RVA: 0x00502BD0 File Offset: 0x00500DD0
	public void Configure(HeadphonesTemplateClass template)
	{
		GInterface273[] ginterface273_ = this.Ginterface273_0;
		for (int i = 0; i < ginterface273_.Length; i++)
		{
			ginterface273_[i].Configure(template);
		}
	}

	// Token: 0x04008A8D RID: 35469
	[NonSerialized]
	public GInterface273[] Ginterface273_0;
}
