using System;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace EFT.CameraControl
{
	// Token: 0x02001C91 RID: 7313
	public class ScopeEffectsData : MonoBehaviour
	{
		// Token: 0x0400A8C3 RID: 43203
		public bool ChromaticAberration;

		// Token: 0x0400A8C4 RID: 43204
		public int ChromaticAberrationAniso;

		// Token: 0x0400A8C5 RID: 43205
		public float ChromaticAberrationShift;

		// Token: 0x0400A8C6 RID: 43206
		[Space]
		public bool BloomOptimized;

		// Token: 0x0400A8C7 RID: 43207
		public float BloomOptimizedIntensity;

		// Token: 0x0400A8C8 RID: 43208
		public float BloomOptimizedThreshold;

		// Token: 0x0400A8C9 RID: 43209
		public float BloomOptimizedBlurSize;

		// Token: 0x0400A8CA RID: 43210
		[Space]
		public bool FastVignette;

		// Token: 0x0400A8CB RID: 43211
		public bool UltimateBloom;

		// Token: 0x0400A8CC RID: 43212
		public bool Fisheye;

		// Token: 0x0400A8CD RID: 43213
		[Space]
		public bool Tonemapping;

		// Token: 0x0400A8CE RID: 43214
		public float White;

		// Token: 0x0400A8CF RID: 43215
		public float AdaptionSpeed;

		// Token: 0x0400A8D0 RID: 43216
		public float ExposureAdjustment;

		// Token: 0x0400A8D1 RID: 43217
		public float MiddleGrey;

		// Token: 0x0400A8D2 RID: 43218
		public Tonemapping.AdaptiveTexSize AdaptiveTextureSize;

		// Token: 0x0400A8D3 RID: 43219
		public Tonemapping.TonemapperType Type;
	}
}
