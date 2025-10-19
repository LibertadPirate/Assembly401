using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001C38 RID: 7224
public class GClass3624
{
	// Token: 0x170025D1 RID: 9681
	// (get) Token: 0x0600DB24 RID: 56100 RVA: 0x00208F5B File Offset: 0x0020715B
	public static GClass3624 Instance { get; } = new GClass3624();

	// Token: 0x0600DB25 RID: 56101 RVA: 0x00582780 File Offset: 0x00580980
	public void AddTemplates(IEnumerable<GClass3665> templates)
	{
		foreach (GClass3665 gclass in templates)
		{
			this.Dictionary_0[gclass.Id] = gclass;
		}
	}

	// Token: 0x0600DB26 RID: 56102 RVA: 0x00208F62 File Offset: 0x00207162
	public void AddTemplate(GClass3665 template)
	{
		this.Dictionary_0[template.Id] = template;
	}

	// Token: 0x0600DB27 RID: 56103 RVA: 0x00208F76 File Offset: 0x00207176
	public GClass3665 GetTemplate(MongoID dialogId)
	{
		return this.Dictionary_0[dialogId];
	}

	// Token: 0x0600DB28 RID: 56104 RVA: 0x00208F84 File Offset: 0x00207184
	public bool TryGetTemplate(MongoID dialogId, out GClass3665 template)
	{
		return this.Dictionary_0.TryGetValue(dialogId, out template);
	}

	// Token: 0x0400A76F RID: 42863
	[CompilerGenerated]
	[NonSerialized]
	public static GClass3624 Gclass3624_0;

	// Token: 0x0400A770 RID: 42864
	[NonSerialized]
	public Dictionary<MongoID, GClass3665> Dictionary_0 = new Dictionary<MongoID, GClass3665>();
}
