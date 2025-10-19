using System;

namespace Audio.SpatialSystem.SpatialAudioCalculator
{
	// Token: 0x02000AC8 RID: 2760
	[Flags]
	public enum EOcclusionDebugMask
	{
		// Token: 0x04004DB0 RID: 19888
		None = 0,
		// Token: 0x04004DB1 RID: 19889
		Reflection = 2,
		// Token: 0x04004DB2 RID: 19890
		Diffraction = 4,
		// Token: 0x04004DB3 RID: 19891
		Transmission = 8,
		// Token: 0x04004DB4 RID: 19892
		Propagation = 16,
		// Token: 0x04004DB5 RID: 19893
		All = 30
	}
}
