using System;
using Newtonsoft.Json;

namespace JsonType
{
	// Token: 0x02000D67 RID: 3431
	[Serializable]
	public struct KeepAliveResponse
	{
		// Token: 0x04005CE4 RID: 23780
		[JsonProperty("utc_time")]
		public double UtcTime;
	}
}
