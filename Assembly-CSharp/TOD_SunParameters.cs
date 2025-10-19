using System;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[Serializable]
public class TOD_SunParameters
{
	// Token: 0x040003B4 RID: 948
	[Tooltip("Color of the sun spot.\nInterpolates from left (day) to right (night).")]
	public Gradient MeshColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(253, 171, 50, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(253, 171, 50, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003B5 RID: 949
	[Tooltip("Size of the sun spot in degrees.")]
	[GAttribute0(0f)]
	public float MeshSize = 1f;

	// Token: 0x040003B6 RID: 950
	[Tooltip("Brightness of the sun spot.")]
	[GAttribute0(0f)]
	public float MeshBrightness = 2f;

	// Token: 0x040003B7 RID: 951
	[Tooltip("Contrast of the sun spot.")]
	[GAttribute0(0f)]
	public float MeshContrast = 1f;
}
