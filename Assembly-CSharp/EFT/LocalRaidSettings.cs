using System;
using JsonType;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001007 RID: 4103
	[Serializable]
	public class LocalRaidSettings
	{
		// Token: 0x06007F4E RID: 32590 RVA: 0x00473898 File Offset: 0x00471A98
		public override string ToString()
		{
			return string.Format("[mode-{0}] side-{1} id-{2} location-{3} time-{4} {5}", new object[]
			{
				this.mode,
				this.playerSide,
				this.serverId,
				this.location,
				this.timeVariant,
				this.transition
			});
		}

		// Token: 0x04006B99 RID: 27545
		public string serverId;

		// Token: 0x04006B9A RID: 27546
		public string location;

		// Token: 0x04006B9B RID: 27547
		public EDateTime timeVariant;

		// Token: 0x04006B9C RID: 27548
		public ELocalMode mode;

		// Token: 0x04006B9D RID: 27549
		public ESideType playerSide;

		// Token: 0x04006B9E RID: 27550
		public ELocationTransition transitionType;

		// Token: 0x04006B9F RID: 27551
		public RaidTransitionInfoClass transition;

		// Token: 0x04006BA0 RID: 27552
		[JsonIgnore]
		public LocationSettingsClass.Location selectedLocation;
	}
}
