using System;
using UnityEngine;

// Token: 0x020008EC RID: 2284
[Serializable]
public class GlitchUtilities
{
	// Token: 0x04003FEE RID: 16366
	public Shader Shader;

	// Token: 0x04003FEF RID: 16367
	public Texture2D DisplacementMap;

	// Token: 0x04003FF0 RID: 16368
	[Header("Digital Mistake")]
	[Range(0f, 1f)]
	public float DigitalMistakeIntensity;

	// Token: 0x04003FF1 RID: 16369
	[Range(0f, 1f)]
	public float DigitalMistakeFrequency = 1f;

	// Token: 0x04003FF2 RID: 16370
	[Header("Vertical Flip")]
	[Range(0f, 1f)]
	public float VerticalFlipIntensity;

	// Token: 0x04003FF3 RID: 16371
	[Range(0f, 1f)]
	public float VerticalFlipFrequency = 1f;

	// Token: 0x04003FF4 RID: 16372
	[Header("Color Switch")]
	[Range(0f, 1f)]
	public float ColorSwitchIntensity;

	// Token: 0x04003FF5 RID: 16373
	[Range(0f, 1f)]
	public float ColorSwitchFrequency = 1f;

	// Token: 0x04003FF6 RID: 16374
	[Header("Vertical Jump")]
	[Range(0f, 1f)]
	public float VerticalJumpCoef;

	// Token: 0x04003FF7 RID: 16375
	[Range(0f, 1f)]
	public float VerticalJumpFrequency = 1f;

	// Token: 0x04003FF8 RID: 16376
	public float VerticalJumpTimeScale = 11.3f;

	// Token: 0x04003FF9 RID: 16377
	[Header("Scan Line Jitter")]
	[Range(0f, 1f)]
	public float ScanLineJitterCoef;

	// Token: 0x04003FFA RID: 16378
	[Range(0f, 1f)]
	public float ScanLineJitterFrequency = 1f;

	// Token: 0x04003FFB RID: 16379
	[Header("Horizontal Shake")]
	[Range(0f, 1f)]
	public float HorizontalShake;

	// Token: 0x04003FFC RID: 16380
	[Range(0f, 1f)]
	public float HorizontalShakeFrequency = 1f;

	// Token: 0x04003FFD RID: 16381
	[Header("Color Drift")]
	[Range(0f, 1f)]
	public float ColorDriftCoef;

	// Token: 0x04003FFE RID: 16382
	[Range(0f, 1f)]
	public float ColorDriftFrequency = 1f;

	// Token: 0x04003FFF RID: 16383
	public float MaxColorDrift = 0.06f;
}
