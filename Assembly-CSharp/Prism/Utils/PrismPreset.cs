using System;
using UnityEngine;

namespace Prism.Utils
{
	// Token: 0x02000BA4 RID: 2980
	[Serializable]
	public class PrismPreset : ScriptableObject
	{
		// Token: 0x0400527D RID: 21117
		public string PresetDescription = "Enter description for your preset.";

		// Token: 0x0400527E RID: 21118
		public PrismPresetType presetType;

		// Token: 0x0400527F RID: 21119
		[SerializeField]
		public bool useBloom;

		// Token: 0x04005280 RID: 21120
		[SerializeField]
		public BloomType bloomType = BloomType.HDR;

		// Token: 0x04005281 RID: 21121
		[SerializeField]
		public bool bloomUseScreenBlend;

		// Token: 0x04005282 RID: 21122
		[SerializeField]
		public int bloomDownsample = 2;

		// Token: 0x04005283 RID: 21123
		[SerializeField]
		public int bloomBlurPasses = 4;

		// Token: 0x04005284 RID: 21124
		[SerializeField]
		public float bloomIntensity = 0.2f;

		// Token: 0x04005285 RID: 21125
		[SerializeField]
		public float bloomThreshold = 0.02f;

		// Token: 0x04005286 RID: 21126
		[SerializeField]
		public bool useBloomStability = true;

		// Token: 0x04005287 RID: 21127
		[SerializeField]
		public bool useBloomLensdirt;

		// Token: 0x04005288 RID: 21128
		[SerializeField]
		public float bloomLensdirtIntensity = 2f;

		// Token: 0x04005289 RID: 21129
		[SerializeField]
		public Texture2D bloomLensdirtTexture;

		// Token: 0x0400528A RID: 21130
		[SerializeField]
		public bool useFullScreenBlur;

		// Token: 0x0400528B RID: 21131
		[SerializeField]
		public bool useUIBlur;

		// Token: 0x0400528C RID: 21132
		[SerializeField]
		public int uiBlurGrabTextureFromPassNumber = 2;

		// Token: 0x0400528D RID: 21133
		[SerializeField]
		public bool useFog;

		// Token: 0x0400528E RID: 21134
		[SerializeField]
		public bool fogAffectSkybox;

		// Token: 0x0400528F RID: 21135
		[SerializeField]
		public float fogIntensity = 1f;

		// Token: 0x04005290 RID: 21136
		[SerializeField]
		public float fogHeight = 2f;

		// Token: 0x04005291 RID: 21137
		[SerializeField]
		public float fogStartPoint = 50f;

		// Token: 0x04005292 RID: 21138
		[SerializeField]
		public float fogDistance = 30f;

		// Token: 0x04005293 RID: 21139
		[SerializeField]
		public Color fogColor = Color.gray;

		// Token: 0x04005294 RID: 21140
		[SerializeField]
		public Color fogEndColor = Color.black;

		// Token: 0x04005295 RID: 21141
		[SerializeField]
		public bool useDoF;

		// Token: 0x04005296 RID: 21142
		[SerializeField]
		public float dofRadius = 0.6f;

		// Token: 0x04005297 RID: 21143
		[SerializeField]
		public DoFSamples dofSampleCount;

		// Token: 0x04005298 RID: 21144
		[SerializeField]
		public float dofBokehFactor = 60f;

		// Token: 0x04005299 RID: 21145
		[SerializeField]
		public float dofFocusPoint = 15f;

		// Token: 0x0400529A RID: 21146
		[SerializeField]
		public float dofFocusDistance = 20f;

		// Token: 0x0400529B RID: 21147
		[SerializeField]
		public bool useNearBlur;

		// Token: 0x0400529C RID: 21148
		[SerializeField]
		public bool dofBlurSkybox;

		// Token: 0x0400529D RID: 21149
		[SerializeField]
		public float dofNearFocusDistance = 20f;

		// Token: 0x0400529E RID: 21150
		[SerializeField]
		public bool dofForceEnableMedian;

		// Token: 0x0400529F RID: 21151
		[SerializeField]
		public bool useAmbientObscurance;

		// Token: 0x040052A0 RID: 21152
		[SerializeField]
		public float aoIntensity = 0.7f;

		// Token: 0x040052A1 RID: 21153
		[SerializeField]
		public float aoRadius = 1f;

		// Token: 0x040052A2 RID: 21154
		[SerializeField]
		public float aoBias = 0.1f;

		// Token: 0x040052A3 RID: 21155
		[SerializeField]
		public bool aoDownsample;

		// Token: 0x040052A4 RID: 21156
		[SerializeField]
		public int aoBlurIterations = 1;

		// Token: 0x040052A5 RID: 21157
		[SerializeField]
		public float aoBlurFilterDistance = 1.25f;

		// Token: 0x040052A6 RID: 21158
		[SerializeField]
		public bool useAODistanceCutoff;

		// Token: 0x040052A7 RID: 21159
		[SerializeField]
		public float aoDistanceCutoffLength = 50f;

		// Token: 0x040052A8 RID: 21160
		[SerializeField]
		public float aoDistanceCutoffStart = 500f;

		// Token: 0x040052A9 RID: 21161
		[SerializeField]
		public SampleCount aoSampleCount = SampleCount.Medium;

		// Token: 0x040052AA RID: 21162
		[SerializeField]
		public AOBlurType aoBlurType = AOBlurType.Fast;

		// Token: 0x040052AB RID: 21163
		[SerializeField]
		public float aoLightingContribution = 1f;

		// Token: 0x040052AC RID: 21164
		[SerializeField]
		public bool useChromaticAb;

		// Token: 0x040052AD RID: 21165
		[SerializeField]
		public AberrationType aberrationType;

		// Token: 0x040052AE RID: 21166
		[SerializeField]
		public float chromIntensity = 0.05f;

		// Token: 0x040052AF RID: 21167
		[SerializeField]
		public float chromStart = 0.9f;

		// Token: 0x040052B0 RID: 21168
		[SerializeField]
		public float chromEnd = 0.4f;

		// Token: 0x040052B1 RID: 21169
		[SerializeField]
		public bool useChromaticBlur;

		// Token: 0x040052B2 RID: 21170
		[SerializeField]
		public float chromaticBlurWidth = 1f;

		// Token: 0x040052B3 RID: 21171
		[SerializeField]
		public bool useVignette;

		// Token: 0x040052B4 RID: 21172
		[SerializeField]
		public float vignetteStart = 0.9f;

		// Token: 0x040052B5 RID: 21173
		[SerializeField]
		public float vignetteEnd = 0.4f;

		// Token: 0x040052B6 RID: 21174
		[SerializeField]
		public float vignetteIntensity = 1f;

		// Token: 0x040052B7 RID: 21175
		[SerializeField]
		public Color vignetteColor = Color.black;

		// Token: 0x040052B8 RID: 21176
		[SerializeField]
		public bool useNoise;

		// Token: 0x040052B9 RID: 21177
		[SerializeField]
		public float noiseIntensity = 0.2f;

		// Token: 0x040052BA RID: 21178
		[SerializeField]
		public bool useTonemap;

		// Token: 0x040052BB RID: 21179
		[SerializeField]
		public TonemapType toneType = TonemapType.RomB;

		// Token: 0x040052BC RID: 21180
		[SerializeField]
		public Vector3 toneValues = new Vector3(-1f, 2.72f, 0.15f);

		// Token: 0x040052BD RID: 21181
		[SerializeField]
		public Vector3 secondaryToneValues = new Vector3(0.59f, 0.14f, 0.14f);

		// Token: 0x040052BE RID: 21182
		[SerializeField]
		public bool useGammaCorrection;

		// Token: 0x040052BF RID: 21183
		[SerializeField]
		public float gammaValue = 1f;

		// Token: 0x040052C0 RID: 21184
		[SerializeField]
		public bool useExposure;

		// Token: 0x040052C1 RID: 21185
		[SerializeField]
		public float exposureSpeed = 0.18f;

		// Token: 0x040052C2 RID: 21186
		[SerializeField]
		public float exposureMiddleGrey = 0.12f;

		// Token: 0x040052C3 RID: 21187
		[SerializeField]
		public float exposureLowerLimit = -6f;

		// Token: 0x040052C4 RID: 21188
		[SerializeField]
		public float exposureUpperLimit = 6f;

		// Token: 0x040052C5 RID: 21189
		[SerializeField]
		public bool useLUT;

		// Token: 0x040052C6 RID: 21190
		[SerializeField]
		public string lutPath;

		// Token: 0x040052C7 RID: 21191
		[SerializeField]
		public float lutIntensity = 1f;

		// Token: 0x040052C8 RID: 21192
		[SerializeField]
		public Texture2D twoDLookupTex;

		// Token: 0x040052C9 RID: 21193
		[SerializeField]
		public bool useSecondLut;

		// Token: 0x040052CA RID: 21194
		[SerializeField]
		public string secondaryLutPath;

		// Token: 0x040052CB RID: 21195
		[SerializeField]
		public Texture2D secondaryTwoDLookupTex;

		// Token: 0x040052CC RID: 21196
		[SerializeField]
		public float secondaryLutLerpAmount;

		// Token: 0x040052CD RID: 21197
		[SerializeField]
		public bool useNV;

		// Token: 0x040052CE RID: 21198
		[SerializeField]
		public Color nvColor = new Color(0f, 1f, 0.1724138f, 0f);

		// Token: 0x040052CF RID: 21199
		[SerializeField]
		public Color nvBleachColor = new Color(1f, 1f, 1f, 0f);

		// Token: 0x040052D0 RID: 21200
		[SerializeField]
		public float nvLightingContrib = 0.025f;

		// Token: 0x040052D1 RID: 21201
		[SerializeField]
		public float nvLightSensitivity = 100f;

		// Token: 0x040052D2 RID: 21202
		[SerializeField]
		public bool useRays;

		// Token: 0x040052D3 RID: 21203
		[SerializeField]
		public float rayWeight = 0.58767f;

		// Token: 0x040052D4 RID: 21204
		[SerializeField]
		public Color rayColor = Color.white;

		// Token: 0x040052D5 RID: 21205
		[SerializeField]
		public Color rayThreshold = new Color(0.87f, 0.74f, 0.65f);
	}
}
