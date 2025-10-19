using System;
using Audio.Data;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AE9 RID: 2793
	[Serializable]
	public struct QualityFloatValue
	{
		// Token: 0x06005957 RID: 22871 RVA: 0x001B3A53 File Offset: 0x001B1C53
		public QualityFloatValue(EAudioQuality audioQuality, float value)
		{
			this.audioQuality = audioQuality;
			this.value = value;
		}

		// Token: 0x04004EFA RID: 20218
		public EAudioQuality audioQuality;

		// Token: 0x04004EFB RID: 20219
		public float value;
	}
}
