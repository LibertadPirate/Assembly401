using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x02000FCA RID: 4042
[JsonArray]
public class GClass1851 : List<GClass1852>
{
	// Token: 0x06007D63 RID: 32099 RVA: 0x001CBB7F File Offset: 0x001C9D7F
	public GClass1851()
	{
	}

	// Token: 0x06007D64 RID: 32100 RVA: 0x001CBB87 File Offset: 0x001C9D87
	[JsonConstructor]
	public GClass1851(IEnumerable<GClass1852> collection) : base(collection)
	{
	}
}
