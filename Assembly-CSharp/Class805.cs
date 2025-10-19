using System;
using Unity.Mathematics;

// Token: 0x02000AE4 RID: 2788
public abstract class Class805
{
	// Token: 0x06005942 RID: 22850 RVA: 0x003EC484 File Offset: 0x003EA684
	public static float3 ComputeMainDirection(float3 listenerPos, float3 sourcePos, float minDistanceThreshold)
	{
		float3 @float = sourcePos - listenerPos;
		float num = math.length(@float);
		if (num <= minDistanceThreshold)
		{
			return float3.zero;
		}
		return @float / num;
	}

	// Token: 0x06005943 RID: 22851 RVA: 0x003EC4B4 File Offset: 0x003EA6B4
	public static void ComputeHorizontalAxes(float3 mainDirection, float minDistanceThreshold, out float3 forwardXZ, out float3 rightXZ)
	{
		float3 @float = new float3(mainDirection.x, 0f, mainDirection.z);
		float num = math.dot(@float, @float);
		if (num > minDistanceThreshold)
		{
			forwardXZ = @float / math.sqrt(num);
		}
		else
		{
			forwardXZ = new float3(0f, 0f, 1f);
		}
		rightXZ = new float3(forwardXZ.z, 0f, -forwardXZ.x);
	}

	// Token: 0x06005944 RID: 22852 RVA: 0x003EC530 File Offset: 0x003EA730
	public static float3 CalculateRayOffset(int rayIndex, int wideningRayCount, float wideningRadius, float3 forwardXZ, float3 rightXZ)
	{
		if (rayIndex > 0 && wideningRayCount > 0)
		{
			float x = (float)(rayIndex - 1) / (float)wideningRayCount * 6.2831855f;
			float rhs = math.cos(x);
			float rhs2 = math.sin(x);
			return (rightXZ * rhs + forwardXZ * rhs2) * wideningRadius;
		}
		return float3.zero;
	}

	// Token: 0x06005945 RID: 22853 RVA: 0x001B39CC File Offset: 0x001B1BCC
	public static float3 ApplyHeightOffset(float3 basePosition, float height)
	{
		return new float3(basePosition.x, basePosition.y + height, basePosition.z);
	}

	// Token: 0x06005946 RID: 22854 RVA: 0x001B39E7 File Offset: 0x001B1BE7
	public static float ComputeDistanceSq(float3 a, float3 b)
	{
		float3 @float = b - a;
		return math.dot(@float, @float);
	}

	// Token: 0x06005947 RID: 22855 RVA: 0x001B39F6 File Offset: 0x001B1BF6
	public static float ComputeCastDistance(float distSq)
	{
		return math.sqrt(distSq);
	}

	// Token: 0x06005948 RID: 22856 RVA: 0x003EC580 File Offset: 0x003EA780
	public static bool IsValidCastDistance(float distSq, float sphereCastRadius, float maxDistance)
	{
		float num = sphereCastRadius * sphereCastRadius;
		float num2 = maxDistance * maxDistance;
		return distSq > num && distSq < num2;
	}

	// Token: 0x04004EEE RID: 20206
	[NonSerialized]
	public const float Float_0 = 6.2831855f;
}
