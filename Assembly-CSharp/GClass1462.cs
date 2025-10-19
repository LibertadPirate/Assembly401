using System;
using RootMotion;
using UnityEngine;

// Token: 0x02000D9E RID: 3486
public class GClass1462
{
	// Token: 0x06006B1D RID: 27421 RVA: 0x00430A78 File Offset: 0x0042EC78
	public static float Float(float t, InterpolationMode mode)
	{
		float result;
		switch (mode)
		{
		case InterpolationMode.None:
			result = GClass1462.smethod_0(t, 0f, 1f);
			break;
		case InterpolationMode.InOutCubic:
			result = GClass1462.smethod_1(t, 0f, 1f);
			break;
		case InterpolationMode.InOutQuintic:
			result = GClass1462.smethod_2(t, 0f, 1f);
			break;
		case InterpolationMode.InOutSine:
			result = GClass1462.smethod_22(t, 0f, 1f);
			break;
		case InterpolationMode.InQuintic:
			result = GClass1462.smethod_3(t, 0f, 1f);
			break;
		case InterpolationMode.InQuartic:
			result = GClass1462.smethod_4(t, 0f, 1f);
			break;
		case InterpolationMode.InCubic:
			result = GClass1462.smethod_5(t, 0f, 1f);
			break;
		case InterpolationMode.InQuadratic:
			result = GClass1462.smethod_6(t, 0f, 1f);
			break;
		case InterpolationMode.InElastic:
			result = GClass1462.smethod_24(t, 0f, 1f);
			break;
		case InterpolationMode.InElasticSmall:
			result = GClass1462.smethod_18(t, 0f, 1f);
			break;
		case InterpolationMode.InElasticBig:
			result = GClass1462.smethod_19(t, 0f, 1f);
			break;
		case InterpolationMode.InSine:
			result = GClass1462.smethod_20(t, 0f, 1f);
			break;
		case InterpolationMode.InBack:
			result = GClass1462.smethod_25(t, 0f, 1f);
			break;
		case InterpolationMode.OutQuintic:
			result = GClass1462.smethod_7(t, 0f, 1f);
			break;
		case InterpolationMode.OutQuartic:
			result = GClass1462.smethod_8(t, 0f, 1f);
			break;
		case InterpolationMode.OutCubic:
			result = GClass1462.smethod_9(t, 0f, 1f);
			break;
		case InterpolationMode.OutInCubic:
			result = GClass1462.smethod_10(t, 0f, 1f);
			break;
		case InterpolationMode.OutInQuartic:
			result = GClass1462.smethod_10(t, 0f, 1f);
			break;
		case InterpolationMode.OutElastic:
			result = GClass1462.smethod_24(t, 0f, 1f);
			break;
		case InterpolationMode.OutElasticSmall:
			result = GClass1462.smethod_16(t, 0f, 1f);
			break;
		case InterpolationMode.OutElasticBig:
			result = GClass1462.smethod_17(t, 0f, 1f);
			break;
		case InterpolationMode.OutSine:
			result = GClass1462.smethod_21(t, 0f, 1f);
			break;
		case InterpolationMode.OutBack:
			result = GClass1462.smethod_26(t, 0f, 1f);
			break;
		case InterpolationMode.OutBackCubic:
			result = GClass1462.smethod_14(t, 0f, 1f);
			break;
		case InterpolationMode.OutBackQuartic:
			result = GClass1462.smethod_15(t, 0f, 1f);
			break;
		case InterpolationMode.BackInCubic:
			result = GClass1462.smethod_12(t, 0f, 1f);
			break;
		case InterpolationMode.BackInQuartic:
			result = GClass1462.smethod_13(t, 0f, 1f);
			break;
		default:
			result = 0f;
			break;
		}
		return result;
	}

	// Token: 0x06006B1E RID: 27422 RVA: 0x00430D44 File Offset: 0x0042EF44
	public static Vector3 V3(Vector3 v1, Vector3 v2, float t, InterpolationMode mode)
	{
		float num = GClass1462.Float(t, mode);
		return (1f - num) * v1 + num * v2;
	}

	// Token: 0x06006B1F RID: 27423 RVA: 0x001BF733 File Offset: 0x001BD933
	public static float LerpValue(float value, float target, float increaseSpeed, float decreaseSpeed)
	{
		if (value == target)
		{
			return target;
		}
		if (value < target)
		{
			return Mathf.Clamp(value + Time.deltaTime * increaseSpeed, float.NegativeInfinity, target);
		}
		return Mathf.Clamp(value - Time.deltaTime * decreaseSpeed, target, float.PositiveInfinity);
	}

	// Token: 0x06006B20 RID: 27424 RVA: 0x001BF768 File Offset: 0x001BD968
	public static float smethod_0(float t, float b, float c)
	{
		return b + c * t;
	}

	// Token: 0x06006B21 RID: 27425 RVA: 0x00430D74 File Offset: 0x0042EF74
	public static float smethod_1(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (-2f * num2 + 3f * num);
	}

	// Token: 0x06006B22 RID: 27426 RVA: 0x00430D9C File Offset: 0x0042EF9C
	public static float smethod_2(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (6f * num2 * num + -15f * num * num + 10f * num2);
	}

	// Token: 0x06006B23 RID: 27427 RVA: 0x00430DD0 File Offset: 0x0042EFD0
	public static float smethod_3(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (num2 * num);
	}

	// Token: 0x06006B24 RID: 27428 RVA: 0x00430DEC File Offset: 0x0042EFEC
	public static float smethod_4(float t, float b, float c)
	{
		float num = t * t;
		return b + c * (num * num);
	}

	// Token: 0x06006B25 RID: 27429 RVA: 0x00430E04 File Offset: 0x0042F004
	public static float smethod_5(float t, float b, float c)
	{
		float num = t * t * t;
		return b + c * num;
	}

	// Token: 0x06006B26 RID: 27430 RVA: 0x00430E1C File Offset: 0x0042F01C
	public static float smethod_6(float t, float b, float c)
	{
		float num = t * t;
		return b + c * num;
	}

	// Token: 0x06006B27 RID: 27431 RVA: 0x00430E34 File Offset: 0x0042F034
	public static float smethod_7(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (num2 * num + -5f * num * num + 10f * num2 + -10f * num + 5f * t);
	}

	// Token: 0x06006B28 RID: 27432 RVA: 0x00430E74 File Offset: 0x0042F074
	public static float smethod_8(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (-1f * num * num + 4f * num2 + -6f * num + 4f * t);
	}

	// Token: 0x06006B29 RID: 27433 RVA: 0x00430EB0 File Offset: 0x0042F0B0
	public static float smethod_9(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (num2 + -3f * num + 3f * t);
	}

	// Token: 0x06006B2A RID: 27434 RVA: 0x00430EDC File Offset: 0x0042F0DC
	public static float smethod_10(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (4f * num2 + -6f * num + 3f * t);
	}

	// Token: 0x06006B2B RID: 27435 RVA: 0x00430F0C File Offset: 0x0042F10C
	public static float smethod_11(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (6f * num2 + -9f * num + 4f * t);
	}

	// Token: 0x06006B2C RID: 27436 RVA: 0x00430F3C File Offset: 0x0042F13C
	public static float smethod_12(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (4f * num2 + -3f * num);
	}

	// Token: 0x06006B2D RID: 27437 RVA: 0x00430F64 File Offset: 0x0042F164
	public static float smethod_13(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (2f * num * num + 2f * num2 + -3f * num);
	}

	// Token: 0x06006B2E RID: 27438 RVA: 0x00430F98 File Offset: 0x0042F198
	public static float smethod_14(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (4f * num2 + -9f * num + 6f * t);
	}

	// Token: 0x06006B2F RID: 27439 RVA: 0x00430FC8 File Offset: 0x0042F1C8
	public static float smethod_15(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (-2f * num * num + 10f * num2 + -15f * num + 8f * t);
	}

	// Token: 0x06006B30 RID: 27440 RVA: 0x00431004 File Offset: 0x0042F204
	public static float smethod_16(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (33f * num2 * num + -106f * num * num + 126f * num2 + -67f * num + 15f * t);
	}

	// Token: 0x06006B31 RID: 27441 RVA: 0x00431048 File Offset: 0x0042F248
	public static float smethod_17(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (56f * num2 * num + -175f * num * num + 200f * num2 + -100f * num + 20f * t);
	}

	// Token: 0x06006B32 RID: 27442 RVA: 0x0043108C File Offset: 0x0042F28C
	public static float smethod_18(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (33f * num2 * num + -59f * num * num + 32f * num2 + -5f * num);
	}

	// Token: 0x06006B33 RID: 27443 RVA: 0x004310C8 File Offset: 0x0042F2C8
	public static float smethod_19(float t, float b, float c)
	{
		float num = t * t;
		float num2 = num * t;
		return b + c * (56f * num2 * num + -105f * num * num + 60f * num2 + -10f * num);
	}

	// Token: 0x06006B34 RID: 27444 RVA: 0x001BF76F File Offset: 0x001BD96F
	public static float smethod_20(float t, float b, float c)
	{
		c -= b;
		return -c * Mathf.Cos(t / 1f * 1.5707964f) + c + b;
	}

	// Token: 0x06006B35 RID: 27445 RVA: 0x001BF791 File Offset: 0x001BD991
	public static float smethod_21(float t, float b, float c)
	{
		c -= b;
		return c * Mathf.Sin(t / 1f * 1.5707964f) + b;
	}

	// Token: 0x06006B36 RID: 27446 RVA: 0x001BF7B0 File Offset: 0x001BD9B0
	public static float smethod_22(float t, float b, float c)
	{
		c -= b;
		return -c / 2f * (Mathf.Cos(3.1415927f * t / 1f) - 1f) + b;
	}

	// Token: 0x06006B37 RID: 27447 RVA: 0x00431104 File Offset: 0x0042F304
	public static float smethod_23(float t, float b, float c)
	{
		c -= b;
		float num = 1f;
		float num2 = 0.3f;
		float num3 = 0f;
		if (t == 0f)
		{
			return b;
		}
		if ((t /= num) == 1f)
		{
			return b + c;
		}
		float num4;
		if (num3 != 0f && num3 >= Mathf.Abs(c))
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(c / num3);
		}
		else
		{
			num3 = c;
			num4 = num2 / 4f;
		}
		return -(num3 * Mathf.Pow(2f, 10f * (t -= 1f)) * Mathf.Sin((t * num - num4) * 6.2831855f / num2)) + b;
	}

	// Token: 0x06006B38 RID: 27448 RVA: 0x004311B0 File Offset: 0x0042F3B0
	public static float smethod_24(float t, float b, float c)
	{
		c -= b;
		float num = 1f;
		float num2 = 0.3f;
		float num3 = 0f;
		if (t == 0f)
		{
			return b;
		}
		if ((t /= num) == 1f)
		{
			return b + c;
		}
		float num4;
		if (num3 != 0f && num3 >= Mathf.Abs(c))
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(c / num3);
		}
		else
		{
			num3 = c;
			num4 = num2 / 4f;
		}
		return num3 * Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * num - num4) * 6.2831855f / num2) + c + b;
	}

	// Token: 0x06006B39 RID: 27449 RVA: 0x00431254 File Offset: 0x0042F454
	public static float smethod_25(float t, float b, float c)
	{
		c -= b;
		t /= 1f;
		float num = 1.70158f;
		return c * t * t * (2.70158f * t - num) + b;
	}

	// Token: 0x06006B3A RID: 27450 RVA: 0x0043128C File Offset: 0x0042F48C
	public static float smethod_26(float t, float b, float c)
	{
		float num = 1.70158f;
		c -= b;
		t = t / 1f - 1f;
		return c * (t * t * (2.70158f * t + num) + 1f) + b;
	}
}
