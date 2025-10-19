using System;
using Newtonsoft.Json;

// Token: 0x02001503 RID: 5379
public abstract class GClass2554 : NotificationAbstractClass
{
	// Token: 0x170019E0 RID: 6624
	// (get) Token: 0x0600AAF7 RID: 43767 RVA: 0x001E9CDF File Offset: 0x001E7EDF
	public override string Description
	{
		get
		{
			return this.Text;
		}
	}

	// Token: 0x0600AAF8 RID: 43768 RVA: 0x001E9CE7 File Offset: 0x001E7EE7
	public GClass2554()
	{
	}

	// Token: 0x040089BF RID: 35263
	[JsonProperty("text")]
	public string Text;
}
