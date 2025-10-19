using System;
using Newtonsoft.Json;

// Token: 0x0200053C RID: 1340
public class GClass655
{
	// Token: 0x06002BD9 RID: 11225 RVA: 0x00193BF7 File Offset: 0x00191DF7
	public override string ToString()
	{
		return string.Format("WSRequest:\n   Method: {0},\n   Params: {1},\n   Id: {2}", this.Method, this.@params, this.Id);
	}

	// Token: 0x040022F4 RID: 8948
	[JsonProperty("method")]
	public string Method;

	// Token: 0x040022F5 RID: 8949
	[JsonProperty("params")]
	public object @params;

	// Token: 0x040022F6 RID: 8950
	[JsonProperty("id")]
	public string Id;
}
