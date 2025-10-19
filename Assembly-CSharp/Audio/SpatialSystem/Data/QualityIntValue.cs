using System;
using Audio.Data;

namespace Audio.SpatialSystem.Data
{
	// Token: 0x02000AEA RID: 2794
	[Serializable]
	public struct QualityIntValue
	{
		// Token: 0x06005958 RID: 22872 RVA: 0x001B3A63 File Offset: 0x001B1C63
		public QualityIntValue(EAudioQuality audioQuality, int value)
		{
			this.audioQuality = audioQuality;
			this.value = value;
		}

		// Token: 0x04004EFC RID: 20220
		public EAudioQuality audioQuality;

		// Token: 0x04004EFD RID: 20221
		public int value;
	}
}
