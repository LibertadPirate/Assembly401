using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

namespace JsonType
{
	// Token: 0x02000D64 RID: 3428
	[Serializable]
	public class TraderServerSettings
	{
		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600691B RID: 26907 RVA: 0x001BE036 File Offset: 0x001BC236
		public IReadOnlyDictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData
		{
			get
			{
				return this.ServicesData_1;
			}
		}

		// Token: 0x04005CD6 RID: 23766
		[JsonProperty("TraderServices")]
		public Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData_1;
	}
}
