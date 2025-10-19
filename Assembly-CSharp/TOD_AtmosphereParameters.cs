using System;
using UnityEngine;

// Token: 0x020000B1 RID: 177
[Serializable]
public class TOD_AtmosphereParameters
{
	// Token: 0x04000399 RID: 921
	[Tooltip("Intensity of the atmospheric Rayleigh scattering.")]
	[GAttribute0(0f)]
	public float RayleighMultiplier = 1f;

	// Token: 0x0400039A RID: 922
	[Tooltip("Intensity of the atmospheric Mie scattering.")]
	[GAttribute0(0f)]
	public float MieMultiplier = 1f;

	// Token: 0x0400039B RID: 923
	[Tooltip("Overall brightness of the atmosphere.")]
	[GAttribute0(0f)]
	public float Brightness = 1.5f;

	// Token: 0x0400039C RID: 924
	[Tooltip("Scattering brightness of the atmosphere.")]
	[GAttribute0(0f)]
	public float ScatteringBrightness = 1.5f;

	// Token: 0x0400039D RID: 925
	[Tooltip("Overall contrast of the atmosphere.")]
	[GAttribute0(0f)]
	public float Contrast = 1.5f;

	// Token: 0x0400039E RID: 926
	[Tooltip("Directionality factor that determines the size of the glow around the sun.")]
	[GAttribute2(0f, 1f)]
	public float Directionality = 0.7f;

	// Token: 0x0400039F RID: 927
	[Tooltip("Density of the fog covering the sky.")]
	[GAttribute2(0f, 1f)]
	public float Fogginess;
}
