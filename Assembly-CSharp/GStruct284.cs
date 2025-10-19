using System;
using Newtonsoft.Json;

// Token: 0x02001248 RID: 4680
public readonly struct GStruct284
{
	// Token: 0x06009382 RID: 37762 RVA: 0x001DAD98 File Offset: 0x001D8F98
	public GStruct284(string text, double startTime, double endTime)
	{
		this.Text = text;
		this.StartTime = startTime;
		this.EndTime = endTime;
	}

	// Token: 0x04007B2B RID: 31531
	[JsonProperty("t")]
	public readonly string Text;

	// Token: 0x04007B2C RID: 31532
	[JsonProperty("s")]
	public readonly double StartTime;

	// Token: 0x04007B2D RID: 31533
	[JsonProperty("e")]
	public readonly double EndTime;
}
