using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x0200214F RID: 8527
	public class ConditionLaunchFlare : Condition
	{
		// Token: 0x060109DC RID: 68060 RVA: 0x0022CE31 File Offset: 0x0022B031
		[OnDeserialized]
		public void OnDeserialized(StreamingContext context)
		{
			base.value = 1f;
		}

		// Token: 0x0400CC35 RID: 52277
		[JsonProperty("target")]
		public string zoneID;
	}
}
