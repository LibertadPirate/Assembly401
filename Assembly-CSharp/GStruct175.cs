using System;
using Newtonsoft.Json;

// Token: 0x02000F9D RID: 3997
public struct GStruct175
{
	// Token: 0x06007CBD RID: 31933 RVA: 0x001CB4C5 File Offset: 0x001C96C5
	public static implicit operator string(GStruct175 oid)
	{
		return oid.ToString();
	}

	// Token: 0x06007CBE RID: 31934 RVA: 0x001CB4D4 File Offset: 0x001C96D4
	public override string ToString()
	{
		return this.Id;
	}

	// Token: 0x04006A4D RID: 27213
	[JsonProperty("$oid")]
	public string Id;
}
