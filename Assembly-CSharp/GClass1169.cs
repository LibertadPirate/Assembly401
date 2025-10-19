using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ADF RID: 2783
public abstract class GClass1169
{
	// Token: 0x0600592E RID: 22830 RVA: 0x003EB5D8 File Offset: 0x003E97D8
	public static NativeArray<Vector3> GenerateFibonacciSphereDirections(int count, Allocator allocator)
	{
		NativeArray<Vector3> result = new NativeArray<Vector3>(count, allocator, NativeArrayOptions.ClearMemory);
		float num = 3.1415927f * (3f - Mathf.Sqrt(5f));
		for (int i = 0; i < count; i++)
		{
			float num2 = 1f - (float)i / (float)(count - 1) * 2f;
			float num3 = Mathf.Sqrt(1f - num2 * num2);
			float f = num * (float)i;
			float x = Mathf.Cos(f) * num3;
			float z = Mathf.Sin(f) * num3;
			Vector3 vector = new Vector3(x, num2, z);
			if (vector.sqrMagnitude > 0.0001f)
			{
				result[i] = vector.normalized;
			}
			else
			{
				result[i] = ((num2 > 0f) ? Vector3.up : Vector3.down);
				Debug.LogWarning("[ReflectionCalculator] Near-zero direction generated in FibonacciSphere, using fallback.");
			}
		}
		return result;
	}

	// Token: 0x0600592F RID: 22831 RVA: 0x003EB6A8 File Offset: 0x003E98A8
	public static float CalculateDistanceAttenuation(float distanceTraveled, float maxDistance, float minEnergy)
	{
		if (maxDistance <= 0f)
		{
			return 1f;
		}
		float num = math.max(0f, distanceTraveled);
		if (num >= maxDistance)
		{
			return minEnergy;
		}
		float t = num / maxDistance;
		return math.lerp(1f, minEnergy, t);
	}
}
