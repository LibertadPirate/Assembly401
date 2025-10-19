using System;

namespace AmplifyImpostors
{
	// Token: 0x020021CE RID: 8654
	[Flags]
	public enum DeferredBuffers
	{
		// Token: 0x0400CE3F RID: 52799
		AlbedoAlpha = 1,
		// Token: 0x0400CE40 RID: 52800
		SpecularSmoothness = 2,
		// Token: 0x0400CE41 RID: 52801
		NormalDepth = 4,
		// Token: 0x0400CE42 RID: 52802
		EmissionOcclusion = 8
	}
}
