using System;
using Newtonsoft.Json;

namespace JsonType
{
	// Token: 0x02000D5F RID: 3423
	[Serializable]
	public class LocalSettings
	{
		// Token: 0x04005CBA RID: 23738
		[JsonProperty("serverId")]
		public string serverId;

		// Token: 0x04005CBB RID: 23739
		[JsonProperty("serverSettings")]
		public GClass1440 settings;

		// Token: 0x04005CBC RID: 23740
		[JsonProperty("profile")]
		public ProfileInsuranceClass profileInsurance;

		// Token: 0x04005CBD RID: 23741
		[JsonProperty("locationLoot")]
		public LocationSettingsClass.Location locationLoot;

		// Token: 0x04005CBE RID: 23742
		[JsonProperty("excludedBosses")]
		public string[] excludedBosses;

		// Token: 0x04005CBF RID: 23743
		[JsonProperty("transition")]
		public RaidTransitionInfoClass transitionSettings;
	}
}
