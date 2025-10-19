using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C95 RID: 7317
	public class ScopeThermalVisionData : MonoBehaviour
	{
		// Token: 0x0400A8F0 RID: 43248
		public bool ThermalVision;

		// Token: 0x0400A8F1 RID: 43249
		public bool ThermalVisionIsGlitch;

		// Token: 0x0400A8F2 RID: 43250
		public bool ThermalVisionIsPixelated;

		// Token: 0x0400A8F3 RID: 43251
		public bool ThermalVisionIsNoisy;

		// Token: 0x0400A8F4 RID: 43252
		public bool ThermalVisionIsMotionBlurred;

		// Token: 0x0400A8F5 RID: 43253
		public bool ThermalVisionIsFpsStuck;

		// Token: 0x0400A8F6 RID: 43254
		public ThermalVisionUtilities ThermalVisionUtilities;

		// Token: 0x0400A8F7 RID: 43255
		public StuckFPSUtilities StuckFPSUtilities;

		// Token: 0x0400A8F8 RID: 43256
		public MotionBlurUtilities MotionBlurUtilities;

		// Token: 0x0400A8F9 RID: 43257
		public GlitchUtilities GlitchUtilities;

		// Token: 0x0400A8FA RID: 43258
		public PixelationUtilities PixelationUtilities;

		// Token: 0x0400A8FB RID: 43259
		public float ChromaticAberrationThermalShift;

		// Token: 0x0400A8FC RID: 43260
		public float UnsharpBias;

		// Token: 0x0400A8FD RID: 43261
		public float UnsharpRadiusBlur;
	}
}
