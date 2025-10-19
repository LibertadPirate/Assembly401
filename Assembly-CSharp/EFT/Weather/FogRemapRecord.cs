using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001568 RID: 5480
	[Serializable]
	public struct FogRemapRecord
	{
		// Token: 0x04008C2C RID: 35884
		public float Hour;

		// Token: 0x04008C2D RID: 35885
		public float OriginalFogValue;

		// Token: 0x04008C2E RID: 35886
		public float NewFogValue;

		// Token: 0x04008C2F RID: 35887
		public Color ColorMultiplier;

		// Token: 0x04008C30 RID: 35888
		public float DensityMultiplier;

		// Token: 0x04008C31 RID: 35889
		public float DensityPower;

		// Token: 0x04008C32 RID: 35890
		public float DensityBias;

		// Token: 0x04008C33 RID: 35891
		public float GreyscaleLerpFactor;

		// Token: 0x04008C34 RID: 35892
		public float SlicesDistribution;

		// Token: 0x04008C35 RID: 35893
		public float FogSoftParticleScale;
	}
}
