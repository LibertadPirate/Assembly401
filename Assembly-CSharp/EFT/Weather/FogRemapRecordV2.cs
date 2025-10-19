using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x0200156A RID: 5482
	[Serializable]
	public struct FogRemapRecordV2
	{
		// Token: 0x04008C38 RID: 35896
		public float Hour;

		// Token: 0x04008C39 RID: 35897
		public float OriginalFogValue;

		// Token: 0x04008C3A RID: 35898
		public AnimationCurve NewFogValue;

		// Token: 0x04008C3B RID: 35899
		public Gradient ColorMultiplier;

		// Token: 0x04008C3C RID: 35900
		public AnimationCurve DensityMultiplier;

		// Token: 0x04008C3D RID: 35901
		public AnimationCurve DensityPower;

		// Token: 0x04008C3E RID: 35902
		public AnimationCurve DensityBias;

		// Token: 0x04008C3F RID: 35903
		public AnimationCurve GreyscaleLerpFactor;

		// Token: 0x04008C40 RID: 35904
		public AnimationCurve SlicesDistribution;

		// Token: 0x04008C41 RID: 35905
		public AnimationCurve FogSoftParticleScale;

		// Token: 0x04008C42 RID: 35906
		public AnimationCurve DensityMultiplierFromTime;

		// Token: 0x04008C43 RID: 35907
		public AnimationCurve DensityPowerFromTime;

		// Token: 0x04008C44 RID: 35908
		public AnimationCurve DensityBiasFromTime;

		// Token: 0x04008C45 RID: 35909
		public AnimationCurve MBOITFogHeighFalloffFactor;
	}
}
