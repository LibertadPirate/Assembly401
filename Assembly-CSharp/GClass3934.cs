using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x0200204C RID: 8268
public class GClass3934
{
	// Token: 0x0400C56F RID: 50543
	[JsonProperty("requestId")]
	public string RequestId = string.Empty;

	// Token: 0x0400C570 RID: 50544
	[JsonProperty("retryAfter")]
	public int RetryAfter;

	// Token: 0x0400C571 RID: 50545
	[JsonProperty("status")]
	public EBackendErrorCode Error;
}
