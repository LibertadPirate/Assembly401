using System;
using UnityEngine;

// Token: 0x02000C8F RID: 3215
public abstract class GClass1279
{
	// Token: 0x0600639C RID: 25500 RVA: 0x0041D160 File Offset: 0x0041B360
	public static void fromGradient(int steps, Gradient gradient, ref Texture2D texture)
	{
		if (texture)
		{
			UnityEngine.Object.Destroy(texture);
		}
		texture = new Texture2D(steps, 1);
		texture.SetPixel(0, 0, gradient.Evaluate(0f));
		texture.SetPixel(steps - 1, 0, gradient.Evaluate(1f));
		for (int i = 1; i < steps - 1; i++)
		{
			Color color = gradient.Evaluate((float)i / (float)steps);
			texture.SetPixel(i, 0, color);
		}
		texture.Apply();
	}

	// Token: 0x0600639D RID: 25501 RVA: 0x0041D1DC File Offset: 0x0041B3DC
	public static void fromAnimationCurve(int steps, AnimationCurve curve, ref Texture2D texture)
	{
		if (texture)
		{
			UnityEngine.Object.Destroy(texture);
		}
		texture = new Texture2D(steps, 1);
		texture.SetPixel(0, 0, new Color(0f, 0f, 0f, curve.Evaluate(0f)));
		texture.SetPixel(steps - 1, 0, new Color(0f, 0f, 0f, curve.Evaluate(1f)));
		for (int i = 1; i < steps - 1; i++)
		{
			float a = curve.Evaluate((float)i / (float)steps);
			texture.SetPixel(i, 0, new Color(0f, 0f, 0f, a));
		}
		texture.Apply();
	}
}
