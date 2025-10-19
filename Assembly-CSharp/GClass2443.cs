using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020013D8 RID: 5080
public class GClass2443
{
	// Token: 0x1700183A RID: 6202
	// (get) Token: 0x0600A36F RID: 41839 RVA: 0x001E488B File Offset: 0x001E2A8B
	// (set) Token: 0x0600A370 RID: 41840 RVA: 0x001E4893 File Offset: 0x001E2A93
	[JsonProperty("recipes")]
	public GClass2440[] ProductionSchemes { get; set; }

	// Token: 0x1700183B RID: 6203
	// (get) Token: 0x0600A371 RID: 41841 RVA: 0x001E489C File Offset: 0x001E2A9C
	// (set) Token: 0x0600A372 RID: 41842 RVA: 0x001E48A4 File Offset: 0x001E2AA4
	[JsonProperty("scavRecipes")]
	public GClass2441[] ScavCaseSchemes { get; set; }

	// Token: 0x1700183C RID: 6204
	// (get) Token: 0x0600A373 RID: 41843 RVA: 0x001E48AD File Offset: 0x001E2AAD
	// (set) Token: 0x0600A374 RID: 41844 RVA: 0x001E48B5 File Offset: 0x001E2AB5
	[JsonProperty("cultistRecipes")]
	public GClass2442[] CultistsSchemes { get; set; }

	// Token: 0x040084B5 RID: 33973
	[CompilerGenerated]
	[NonSerialized]
	public GClass2440[] Gclass2440_0;

	// Token: 0x040084B6 RID: 33974
	[CompilerGenerated]
	[NonSerialized]
	public GClass2441[] Gclass2441_0;

	// Token: 0x040084B7 RID: 33975
	[CompilerGenerated]
	[NonSerialized]
	public GClass2442[] Gclass2442_0;
}
