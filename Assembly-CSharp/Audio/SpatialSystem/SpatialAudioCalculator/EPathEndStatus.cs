using System;

namespace Audio.SpatialSystem.SpatialAudioCalculator
{
	// Token: 0x02000AD9 RID: 2777
	public enum EPathEndStatus : byte
	{
		// Token: 0x04004E8D RID: 20109
		InProgress,
		// Token: 0x04004E8E RID: 20110
		ReachedListenerClear,
		// Token: 0x04004E8F RID: 20111
		ReachedListenerBlocked,
		// Token: 0x04004E90 RID: 20112
		HitObstacle,
		// Token: 0x04004E91 RID: 20113
		MaxReflectionsOrDistance
	}
}
