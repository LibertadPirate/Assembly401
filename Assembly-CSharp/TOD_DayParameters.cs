using System;
using UnityEngine;

// Token: 0x020000B2 RID: 178
[Serializable]
public class TOD_DayParameters
{
	// Token: 0x040003A0 RID: 928
	[Header("left (day) to right (night) (2 hours)")]
	[Tooltip("Color of the light that hits the atmosphere at day.\nInterpolates from left (day) to right (night).")]
	public Gradient SkyColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 243, 234, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 243, 234, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003A1 RID: 929
	[Tooltip("Color of the light that hits the ground at day.\nInterpolates from left (day) to right (night).")]
	public Gradient LightColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 243, 234, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 107, 0, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003A2 RID: 930
	[Tooltip("Color of the god rays at day.\nInterpolates from left (day) to right (night).")]
	public Gradient RayColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 243, 234, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 107, 0, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003A3 RID: 931
	[Tooltip("Color of the clouds at day.\nInterpolates from left (day) to right (night).")]
	public Gradient CloudColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 200, 100, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003A4 RID: 932
	[Tooltip("Color of the ambient light at day.\nInterpolates from left (day) to right (night).")]
	public Gradient AmbientColor = new Gradient
	{
		alphaKeys = new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		},
		colorKeys = new GradientColorKey[]
		{
			new GradientColorKey(new Color32(94, 89, 87, byte.MaxValue), 0f),
			new GradientColorKey(new Color32(94, 89, 87, byte.MaxValue), 1f)
		}
	};

	// Token: 0x040003A5 RID: 933
	[Tooltip("Intensity of the light source.")]
	[GAttribute0(0f)]
	public float LightIntensity = 1f;

	// Token: 0x040003A6 RID: 934
	[Tooltip("Opacity of the shadows dropped by the light source.")]
	[GAttribute2(0f, 1f)]
	public float ShadowStrength = 1f;

	// Token: 0x040003A7 RID: 935
	[Tooltip("Brightness multiplier of the color gradients at day.")]
	[Range(0f, 1f)]
	public float ColorMultiplier = 1f;

	// Token: 0x040003A8 RID: 936
	[Tooltip("Brightness multiplier of the ambient light at day.")]
	[Range(0f, 1f)]
	public float AmbientMultiplier = 1f;

	// Token: 0x040003A9 RID: 937
	[Tooltip("Brightness multiplier of the reflection probe at day.")]
	[Range(0f, 1f)]
	public float ReflectionMultiplier = 1f;
}
