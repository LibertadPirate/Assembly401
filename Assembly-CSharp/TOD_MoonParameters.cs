using System;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[Serializable]
public class TOD_MoonParameters
{
	// Token: 0x040003B8 RID: 952
	[Tooltip("Color of the moon mesh.\nInterpolates from left (day) to right (night).")]
	public Gradient MeshColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 233, 200, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 233, 200, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003B9 RID: 953
	[Tooltip("Size of the moon mesh in degrees.")]
	[GAttribute0(0f)]
	public float MeshSize = 1f;

	// Token: 0x040003BA RID: 954
	[Tooltip("Brightness of the moon mesh.")]
	[GAttribute0(0f)]
	public float MeshBrightness = 2f;

	// Token: 0x040003BB RID: 955
	[Tooltip("Contrast of the moon mesh.")]
	[GAttribute0(0f)]
	public float MeshContrast = 1f;

	// Token: 0x040003BC RID: 956
	[Tooltip("Color of the moon halo.\nInterpolates from left (day) to right (night).")]
	public Gradient HaloColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(25, 40, 65, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(25, 40, 65, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003BD RID: 957
	[Tooltip("Size of the moon halo.")]
	[GAttribute0(0f)]
	public float HaloSize = 0.1f;

	// Token: 0x040003BE RID: 958
	[Tooltip("Type of the moon position calculation.")]
	public TOD_MoonPositionType Position = TOD_MoonPositionType.Realistic;
}
