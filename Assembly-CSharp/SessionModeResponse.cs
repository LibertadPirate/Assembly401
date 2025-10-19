using System;
using Newtonsoft.Json;

// Token: 0x0200073D RID: 1853
[Serializable]
public class SessionModeResponse
{
	// Token: 0x0400324E RID: 12878
	[JsonProperty("gameMode")]
	public ESessionMode SessionMode;

	// Token: 0x0400324F RID: 12879
	[JsonProperty("backendUrl")]
	public string BackendUrl;
}
