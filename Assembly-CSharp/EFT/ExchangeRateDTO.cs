using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001277 RID: 4727
	[Serializable]
	public class ExchangeRateDTO
	{
		// Token: 0x04007C0C RID: 31756
		[JsonProperty("exchange_rate")]
		public double ExchangeRate;
	}
}
