using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011A8 RID: 4520
[GAttribute29]
public class GClass2227
{
	// Token: 0x06008E35 RID: 36405 RVA: 0x001D7699 File Offset: 0x001D5899
	public GClass2227()
	{
	}

	// Token: 0x06008E36 RID: 36406 RVA: 0x001D76A1 File Offset: 0x001D58A1
	public GClass2227(TaskConditionCounterClass counter)
	{
		this.Id = counter.Id;
		this.Value = counter.Value;
		this.SourceId = counter.SourceId;
		this.Type = counter.Type;
	}

	// Token: 0x0400760E RID: 30222
	[JsonProperty("id")]
	public MongoID Id;

	// Token: 0x0400760F RID: 30223
	[JsonProperty("value")]
	public int Value;

	// Token: 0x04007610 RID: 30224
	[JsonProperty("sourceId")]
	public string SourceId;

	// Token: 0x04007611 RID: 30225
	[JsonProperty("type")]
	public string Type;
}
