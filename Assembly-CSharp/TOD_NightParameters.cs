using System;
using UnityEngine;

// Token: 0x020000B3 RID: 179
[Serializable]
public class TOD_NightParameters
{
	// Token: 0x040003AA RID: 938
	[Tooltip("Color of the light that hits the atmosphere at night.\nInterpolates from left (day) to right (night).")]
	public Gradient SkyColor = new Gradient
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

	// Token: 0x040003AB RID: 939
	[Tooltip("Color of the light that hits the ground at night.\nInterpolates from left (day) to right (night).")]
	public Gradient LightColor = new Gradient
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

	// Token: 0x040003AC RID: 940
	[Tooltip("Color of the god rays at night.\nInterpolates from left (day) to right (night).")]
	public Gradient RayColor = new Gradient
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

	// Token: 0x040003AD RID: 941
	[Tooltip("Color of the clouds at night.\nInterpolates from left (day) to right (night).")]
	public Gradient CloudColor = new Gradient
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

	// Token: 0x040003AE RID: 942
	[Tooltip("Color of the ambient light at night.\nInterpolates from left (day) to right (night).")]
	public Gradient AmbientColor = new Gradient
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

	// Token: 0x040003AF RID: 943
	[Tooltip("Intensity of the light source at night.")]
	[GAttribute0(0f)]
	public float LightIntensity = 0.1f;

	// Token: 0x040003B0 RID: 944
	[Tooltip("Opacity of the shadows dropped by the light source at night.")]
	[GAttribute2(0f, 1f)]
	public float ShadowStrength = 1f;

	// Token: 0x040003B1 RID: 945
	[Tooltip("Brightness multiplier of the color gradients at night.")]
	[Range(0f, 1f)]
	public float ColorMultiplier = 1f;

	// Token: 0x040003B2 RID: 946
	[Tooltip("Brightness multiplier of the ambient light at night.")]
	[Range(0f, 1f)]
	public float AmbientMultiplier = 1f;

	// Token: 0x040003B3 RID: 947
	[Tooltip("Brightness multiplier of the reflection probe at night.")]
	[Range(0f, 1f)]
	public float ReflectionMultiplier = 1f;
}
