using System;
using EFT;

// Token: 0x020015D1 RID: 5585
[GAttribute29]
public class GClass2660
{
	// Token: 0x0600B0AF RID: 45231 RVA: 0x001ED91F File Offset: 0x001EBB1F
	public GClass2660()
	{
	}

	// Token: 0x0600B0B0 RID: 45232 RVA: 0x001ED927 File Offset: 0x001EBB27
	public GClass2660(MongoID templateId, int timestamp)
	{
		this.TemplateId = templateId;
		this.Timestamp = timestamp;
	}

	// Token: 0x04008F1A RID: 36634
	public MongoID TemplateId;

	// Token: 0x04008F1B RID: 36635
	public int Timestamp;
}
