using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x0200156F RID: 5487
	[Serializable]
	public struct SphericalHarmonicsSettings
	{
		// Token: 0x0600ADD7 RID: 44503 RVA: 0x0050AEC8 File Offset: 0x005090C8
		public GStruct305 Evaluate(float t)
		{
			float time = t * 0.5f + 0.5f;
			return new GStruct305(t, this.ForwardHarmonicMultiplier.Evaluate(time), this.ForwardHarmonicIntensity.Evaluate(time), this.BackwardHarmonicMultiplier.Evaluate(time), this.TopHarmonicIntensity.Evaluate(t), this.HorizonHarmonicIntensity.Evaluate(time), this.AmbientContrast.Evaluate(t), this.AmbientSaturation.Evaluate(t), this.AmbientBrightness.Evaluate(t), this.BounceHarmonicIntensity.Evaluate(t), this.AddAmbient.Evaluate(time), this.CloudinessLightColor, this.AddTopAmbient.Evaluate(time));
		}

		// Token: 0x0600ADD8 RID: 44504 RVA: 0x0050AF74 File Offset: 0x00509174
		public int GetBakingHashCode()
		{
			return ((((((((((391 + this.TopHarmonicIntensity.GetHashCode()) * 23 + this.HorizonHarmonicIntensity.GetHashCode()) * 23 + this.BounceHarmonicIntensity.GetHashCode()) * 23 + this.ForwardHarmonicIntensity.GetHashCode()) * 23 + this.ForwardHarmonicMultiplier.GetHashCode()) * 23 + this.BackwardHarmonicMultiplier.GetHashCode()) * 23 + this.AddTopAmbient.GetHashCode()) * 23 + this.AddAmbient.GetHashCode()) * 23 + this.AmbientBrightness.GetHashCode()) * 23 + this.AmbientSaturation.GetHashCode()) * 23 + this.CloudinessLightColor.GetHashCode();
		}

		// Token: 0x04008C7B RID: 35963
		public AnimationCurve TopHarmonicIntensity;

		// Token: 0x04008C7C RID: 35964
		public AnimationCurve HorizonHarmonicIntensity;

		// Token: 0x04008C7D RID: 35965
		public AnimationCurve BounceHarmonicIntensity;

		// Token: 0x04008C7E RID: 35966
		public AnimationCurve ForwardHarmonicIntensity;

		// Token: 0x04008C7F RID: 35967
		[Space(16f)]
		public Gradient ForwardHarmonicMultiplier;

		// Token: 0x04008C80 RID: 35968
		public Gradient BackwardHarmonicMultiplier;

		// Token: 0x04008C81 RID: 35969
		[Space(16f)]
		public Gradient AddTopAmbient;

		// Token: 0x04008C82 RID: 35970
		public Gradient AddAmbient;

		// Token: 0x04008C83 RID: 35971
		[Space(16f)]
		public AnimationCurve AmbientBrightness;

		// Token: 0x04008C84 RID: 35972
		public AnimationCurve AmbientSaturation;

		// Token: 0x04008C85 RID: 35973
		public AnimationCurve AmbientContrast;

		// Token: 0x04008C86 RID: 35974
		public Color CloudinessLightColor;
	}
}
