using System;
using UnityEngine;

// Token: 0x02001216 RID: 4630
public abstract class GClass2298
{
	// Token: 0x06009142 RID: 37186 RVA: 0x001D9439 File Offset: 0x001D7639
	public static bool AllVectorAbsComponentsGreater(this Vector3 vector3, float value)
	{
		return Mathf.Abs(vector3.x) > value && Mathf.Abs(vector3.y) > value && Mathf.Abs(vector3.z) > value;
	}

	// Token: 0x06009143 RID: 37187 RVA: 0x001D9467 File Offset: 0x001D7667
	public static bool AllVectorAbsComponentsGreater(this Vector2 vector2, float value)
	{
		return Mathf.Abs(vector2.x) > value && Mathf.Abs(vector2.y) > value;
	}

	// Token: 0x06009144 RID: 37188 RVA: 0x001D9487 File Offset: 0x001D7687
	public static bool AllVectorAbsComponentsLess(this Vector3 vector3, float value)
	{
		return Mathf.Abs(vector3.x) < value && Mathf.Abs(vector3.y) < value && Mathf.Abs(vector3.z) < value;
	}

	// Token: 0x06009145 RID: 37189 RVA: 0x001D94B5 File Offset: 0x001D76B5
	public static bool AllVectorAbsComponentsLess(this Vector2 vector2, float value)
	{
		return Mathf.Abs(vector2.x) < value && Mathf.Abs(vector2.y) < value;
	}

	// Token: 0x06009146 RID: 37190 RVA: 0x001D94D5 File Offset: 0x001D76D5
	public static bool AnyVectorAbsComponentsGreater(this Vector3 vector3, float value)
	{
		return Mathf.Abs(vector3.x) > value || Mathf.Abs(vector3.y) > value || Mathf.Abs(vector3.z) > value;
	}

	// Token: 0x06009147 RID: 37191 RVA: 0x001D9503 File Offset: 0x001D7703
	public static bool AnyVectorAbsComponentsGreater(this Vector2 vector2, float value)
	{
		return Mathf.Abs(vector2.x) > value || Mathf.Abs(vector2.y) > value;
	}

	// Token: 0x06009148 RID: 37192 RVA: 0x001D9523 File Offset: 0x001D7723
	public static float Evaluate(this Vector2 v, float t)
	{
		return Mathf.Lerp(v.x, v.y, t);
	}

	// Token: 0x06009149 RID: 37193 RVA: 0x001D9537 File Offset: 0x001D7737
	public static float Evaluate(this Vector3 v, float t)
	{
		return Mathf.Lerp(v.x, v.y, t);
	}

	// Token: 0x0600914A RID: 37194 RVA: 0x001D954B File Offset: 0x001D774B
	public static float InverseLerp(this Vector2 v, float t)
	{
		return Mathf.InverseLerp(v.x, v.y, t);
	}

	// Token: 0x0600914B RID: 37195 RVA: 0x001D955F File Offset: 0x001D775F
	public static Vector2 LerpAngle(Vector2 a, Vector2 b, float t)
	{
		return new Vector2(Mathf.LerpAngle(a.x, b.x, t), Mathf.LerpAngle(a.y, b.y, t));
	}

	// Token: 0x0600914C RID: 37196 RVA: 0x001D958A File Offset: 0x001D778A
	public static Vector2 LerpAngleUnclamped(Vector2 a, Vector2 b, float t)
	{
		return new Vector2(GClass2298.LerpAngleUnclamped(a.x, b.x, t), GClass2298.LerpAngleUnclamped(a.y, b.y, t));
	}

	// Token: 0x0600914D RID: 37197 RVA: 0x004B0C84 File Offset: 0x004AEE84
	public static float LerpAngleUnclamped(float a, float b, float t)
	{
		float num = Mathf.Repeat(b - a, 360f);
		if ((double)num > 180.0)
		{
			num -= 360f;
		}
		return a + num * t;
	}

	// Token: 0x0600914E RID: 37198 RVA: 0x001D95B5 File Offset: 0x001D77B5
	public static float InverseLerp(this Vector3 v, float t)
	{
		return Mathf.InverseLerp(v.x, v.y, t);
	}

	// Token: 0x0600914F RID: 37199 RVA: 0x001D95C9 File Offset: 0x001D77C9
	public static float[] ToArray(this Vector3 v)
	{
		return new float[]
		{
			v.x,
			v.y,
			v.z
		};
	}
}
