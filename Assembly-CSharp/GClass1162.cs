using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AC1 RID: 2753
public abstract class GClass1162
{
	// Token: 0x17000CDD RID: 3293
	// (get) Token: 0x060058CA RID: 22730 RVA: 0x001B3742 File Offset: 0x001B1942
	public static int HighPolyOcclusionMask
	{
		get
		{
			return 1 << LayerMask.NameToLayer("HighPolyCollider") | 1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("TransparentCollider");
		}
	}

	// Token: 0x17000CDE RID: 3294
	// (get) Token: 0x060058CB RID: 22731 RVA: 0x001B3773 File Offset: 0x001B1973
	public static int LowPolyOcclusionMask
	{
		get
		{
			return 1 << LayerMask.NameToLayer("LowPolyCollider") | 1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("TransparentCollider");
		}
	}

	// Token: 0x060058CC RID: 22732 RVA: 0x001B37A4 File Offset: 0x001B19A4
	public static bool IsOcclusionTestValid(float effect)
	{
		return effect > 0.55f;
	}

	// Token: 0x060058CD RID: 22733 RVA: 0x003E82C0 File Offset: 0x003E64C0
	public static bool IsNeedVerticalOcclusion(Vector3 soundPosition, Vector3 listenerPosition, out float verticalDot)
	{
		float y = (soundPosition - listenerPosition).y;
		verticalDot = GClass1162.CalculateVerticalDot(soundPosition, listenerPosition);
		EFTHardSettings instance = EFTHardSettings.Instance;
		return y < instance.ABOVE_OR_BELOW.x || y > instance.ABOVE_OR_BELOW.y || verticalDot < instance.VERTICAL_DOT_RANGE.x || verticalDot > instance.VERTICAL_DOT_RANGE.y;
	}

	// Token: 0x060058CE RID: 22734 RVA: 0x003E8328 File Offset: 0x003E6528
	public static float CalculateVerticalDot(Vector3 soundPosition, Vector3 listenerPosition)
	{
		return (soundPosition - listenerPosition).normalized.y;
	}

	// Token: 0x060058CF RID: 22735 RVA: 0x003E834C File Offset: 0x003E654C
	public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos)
	{
		RaycastHit raycastHit;
		return GClass943.GetNearestHit(soundPos, listenerPos, out raycastHit, GClass1162.HighPolyOcclusionMask);
	}

	// Token: 0x060058D0 RID: 22736 RVA: 0x003E8368 File Offset: 0x003E6568
	public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos, int mask)
	{
		RaycastHit raycastHit;
		return GClass943.GetNearestHit(soundPos, listenerPos, out raycastHit, mask);
	}

	// Token: 0x060058D1 RID: 22737 RVA: 0x003E8380 File Offset: 0x003E6580
	public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos, float distance, int mask)
	{
		RaycastHit raycastHit;
		return GClass943.GetNearestHit(soundPos, listenerPos, out raycastHit, distance, mask);
	}

	// Token: 0x060058D2 RID: 22738 RVA: 0x003E8398 File Offset: 0x003E6598
	public static float GetVerticalFactor(Vector3 soundPosition, Vector3 listenerPosition)
	{
		float num = Mathf.Abs(soundPosition.y - listenerPosition.y);
		if (num <= 1.8f)
		{
			return 1f;
		}
		EFTHardSettings instance = EFTHardSettings.Instance;
		float time = Mathf.InverseLerp(20f, 0f, num);
		return instance.StairsSoundOcclusionCurve.Evaluate(time) * instance.VerticalSoundFactor;
	}

	// Token: 0x060058D3 RID: 22739 RVA: 0x003E83F0 File Offset: 0x003E65F0
	public static float GetVerticalMult(Vector3 soundPosition, Vector3 listenerPosition)
	{
		float num = Mathf.Abs(listenerPosition.y - soundPosition.y);
		Vector3 normalized = (soundPosition - listenerPosition).normalized;
		float num2 = Vector3.Angle((listenerPosition - soundPosition).normalized, normalized);
		double num3 = (double)(1f / (num + 1f));
		float num4 = Mathf.Cos(num2 * 0.017453292f);
		return Mathf.Abs((float)Math.Round(num3 * (double)num4, 2, MidpointRounding.ToEven));
	}

	// Token: 0x060058D4 RID: 22740 RVA: 0x003E8464 File Offset: 0x003E6664
	public static float CalculateHorizontalDiffraction(Vector3 listenerPos, Vector3 targetPos)
	{
		Vector3 vector = listenerPos - targetPos;
		float num = Mathf.Atan2(vector.z, vector.x) * 57.29578f;
		if (vector.x < 0f)
		{
			num -= 180f;
		}
		else
		{
			num += 180f;
		}
		if (num < -180f)
		{
			num += 360f;
		}
		else if (num > 180f)
		{
			num -= 360f;
		}
		return Mathf.Abs(Mathf.Cos(num * 0.017453292f));
	}

	// Token: 0x060058D5 RID: 22741 RVA: 0x003E84E4 File Offset: 0x003E66E4
	public static float CalculateVerticalDiffraction(Vector3 listenerPos, Vector3 targetPos)
	{
		Vector3 vector = listenerPos - targetPos;
		float num = Mathf.Atan2(vector.y, vector.z) * 57.29578f;
		if (vector.z < 0f)
		{
			num -= 180f;
		}
		else
		{
			num += 180f;
		}
		if (num < -180f)
		{
			num += 360f;
		}
		else if (num > 180f)
		{
			num -= 360f;
		}
		return 1f - Mathf.Cos(num * 0.017453292f);
	}

	// Token: 0x060058D6 RID: 22742 RVA: 0x003E8564 File Offset: 0x003E6764
	public static float CalculateTotalDiffraction(Vector3 listenerPos, Vector3 targetPos)
	{
		float num = GClass1162.CalculateHorizontalDiffraction(listenerPos, targetPos);
		float num2 = GClass1162.CalculateVerticalDiffraction(listenerPos, targetPos);
		return (num + num2) / 2f;
	}

	// Token: 0x060058D7 RID: 22743 RVA: 0x003E8588 File Offset: 0x003E6788
	public static float GetPortalArea(BaseSpatialAudioPortal portal)
	{
		Vector3 localScale = portal.transform.localScale;
		float x = localScale.x;
		float y = localScale.y;
		return x * y;
	}

	// Token: 0x04004D8E RID: 19854
	public const float LOWER_OCCLUSION_FREQUENCY = 450f;

	// Token: 0x04004D8F RID: 19855
	public const float UPPER_OCCLUSION_FREQUENCY = 700f;

	// Token: 0x04004D90 RID: 19856
	public const float WALL_OCCLUSION_FREQUENCY = 1600f;

	// Token: 0x04004D91 RID: 19857
	public const float FULL_OCCLUSION_FREQUENCY = 0f;

	// Token: 0x04004D92 RID: 19858
	public const float DEFAULT_OCCLUSION_FREQUENCY = 5000f;

	// Token: 0x04004D93 RID: 19859
	[NonSerialized]
	public const float Float_0 = 0.55f;
}
