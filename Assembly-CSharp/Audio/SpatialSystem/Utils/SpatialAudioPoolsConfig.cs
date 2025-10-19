using System;

namespace Audio.SpatialSystem.Utils
{
	// Token: 0x02000AC3 RID: 2755
	[Serializable]
	public class SpatialAudioPoolsConfig
	{
		// Token: 0x04004D95 RID: 19861
		public int parallelPropagationCalculatorsPreCacheCount = 30;

		// Token: 0x04004D96 RID: 19862
		public int combinedCalculatorsPreCacheCount = 30;

		// Token: 0x04004D97 RID: 19863
		public int transmissionCalculatorsPoolCount = 30;

		// Token: 0x04004D98 RID: 19864
		public int pendingCompleteCalculatorsCount = 5;
	}
}
