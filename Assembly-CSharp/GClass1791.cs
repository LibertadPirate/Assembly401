using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x02000F7C RID: 3964
public class GClass1791
{
	// Token: 0x06007C3F RID: 31807 RVA: 0x001CAF7D File Offset: 0x001C917D
	[JsonConstructor]
	public GClass1791([JsonProperty("elements")] List<GClass2661> templates)
	{
		this.Templates = templates;
	}

	// Token: 0x040068EC RID: 26860
	public readonly IReadOnlyList<GClass2661> Templates;
}
