using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001271 RID: 4721
	[Serializable]
	public class RepairItem
	{
		// Token: 0x0600967C RID: 38524 RVA: 0x001DBF8C File Offset: 0x001DA18C
		public RepairItem(string id, float repairAmount)
		{
			this.Id = id;
			this.Count = repairAmount;
		}

		// Token: 0x04007C01 RID: 31745
		[JsonProperty("_id")]
		public string Id;

		// Token: 0x04007C02 RID: 31746
		[JsonProperty("count")]
		public float Count;
	}
}
