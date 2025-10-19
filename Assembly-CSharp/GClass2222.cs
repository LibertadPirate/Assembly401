using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011A5 RID: 4517
[GAttribute29]
public class GClass2222
{
	// Token: 0x06008E2F RID: 36399 RVA: 0x001D7635 File Offset: 0x001D5835
	public GClass2222()
	{
	}

	// Token: 0x06008E30 RID: 36400 RVA: 0x001D763D File Offset: 0x001D583D
	public GClass2222(VOIPBanDataClass ban)
	{
		this.Type = ban.Type;
		this.ExpirationTime = ban.ExpirationTime;
	}

	// Token: 0x040075F3 RID: 30195
	[JsonProperty("banType")]
	public EBanType Type;

	// Token: 0x040075F4 RID: 30196
	[JsonProperty("dateTime")]
	public long ExpirationTime;
}
