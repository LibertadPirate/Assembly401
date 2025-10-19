using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AD6 RID: 2774
[BurstCompile]
public struct GStruct100 : IJobParallelFor
{
	// Token: 0x06005918 RID: 22808 RVA: 0x003EA2F8 File Offset: 0x003E84F8
	public void Execute(int index)
	{
		GStruct105 gstruct = this.rayStates[index];
		if (!gstruct.isActive)
		{
			this.minPathLengths[index] = float.MaxValue;
			this.pathEnergies[index] = 0f;
			this.pathEndStatuses[index] = 4;
			GStruct105 value = this.rayStates[index];
			value.isActive = false;
			value.raySegmentCommandIndex = -1;
			value.listenerCheckSphereCommandIndex = -1;
			this.rayStates[index] = value;
			return;
		}
		int2 @int = this.commandIndices[index];
		int x = @int.x;
		int y = @int.y;
		float num = float.MaxValue;
		float num2 = 0f;
		int num3 = -1;
		int num4 = -1;
		bool flag = false;
		byte b = 0;
		float num5 = float.MaxValue;
		float num6 = 0f;
		bool flag2 = y != -1;
		bool flag3 = false;
		bool flag4 = false;
		RaycastHit raycastHit = default(RaycastHit);
		bool flag5 = false;
		Vector3 vector = gstruct.currentOrigin;
		Vector3 vector2 = gstruct.currentDirection;
		int reflectionCount = gstruct.reflectionCount;
		float distanceTraveled = gstruct.distanceTraveled;
		float num7 = gstruct.remainingDistance;
		float num8 = gstruct.currentEnergy;
		if (flag2)
		{
			if (y >= 0 && y < this.previousStepSphereHits.Length)
			{
				flag = (this.previousStepSphereHits[y].colliderInstanceID == 0);
			}
			if (flag)
			{
				float num9 = math.distance(gstruct.currentOrigin, this.listenerPosition);
				float num10 = gstruct.distanceTraveled + num9;
				float num11 = GClass1169.CalculateDistanceAttenuation(num9, gstruct.remainingDistance + num9, this.minEnergyAtMaxDistance);
				num6 = gstruct.currentEnergy * num11;
				if (num6 >= this.minValidReflectionEnergy)
				{
					b = 1;
					num5 = num10;
				}
				else
				{
					b = 2;
				}
			}
			else
			{
				b = 2;
			}
		}
		if (x != -1)
		{
			if (x >= 0 && x < this.previousStepSphereHits.Length)
			{
				raycastHit = this.previousStepSphereHits[x];
				flag3 = (raycastHit.colliderInstanceID != 0 && raycastHit.distance > 0.0001f);
			}
			if (flag3)
			{
				float distance = raycastHit.distance;
				float num12 = GClass1169.CalculateDistanceAttenuation(distance, gstruct.remainingDistance, this.minEnergyAtMaxDistance);
				Vector3 point = raycastHit.point;
				float num13 = gstruct.distanceTraveled + distance;
				float num14 = gstruct.remainingDistance - distance;
				float num15 = gstruct.currentEnergy * num12;
				if (gstruct.reflectionCount < this.maxReflections && num14 > this.rayOffset && num15 >= this.minValidReflectionEnergy * 0.1f)
				{
					Vector3 normal = raycastHit.normal;
					if (math.lengthsq(normal) > 0.0001f)
					{
						Vector3 normalized = Vector3.Reflect(gstruct.currentDirection, normal).normalized;
						if (normalized.sqrMagnitude > 0.0001f && Vector3.Dot(normalized, normal) >= 0.001f)
						{
							vector = point + normalized * this.rayOffset;
							vector2 = normalized;
							reflectionCount = gstruct.reflectionCount + 1;
							distanceTraveled = num13;
							num7 = num14;
							num8 = num15 * this.reflectionEnergyLossFactor;
							if (num8 >= this.minValidReflectionEnergy * 0.1f)
							{
								flag4 = true;
							}
						}
					}
				}
			}
		}
		byte b2;
		if (b == 1)
		{
			b2 = 1;
			num = num5;
			num2 = num6;
			this.pathPointInfosWriter.AddNoResize(new GStruct101
			{
				rayIndex = index,
				point = gstruct.currentOrigin
			});
		}
		else if (flag3 && flag4)
		{
			b2 = 0;
			flag5 = true;
			this.pathPointInfosWriter.AddNoResize(new GStruct101
			{
				rayIndex = index,
				point = raycastHit.point
			});
			float num16 = math.distance(vector, this.listenerPosition);
			num4 = -1;
			if (num16 > this.rayOffset && num16 <= num7)
			{
				float3 x2 = this.listenerPosition - vector;
				if (math.lengthsq(x2) > 0.0001f)
				{
					float3 v = math.normalize(x2);
					float num17 = num16 - this.rayOffset;
					if (num17 > 0.0001f)
					{
						int num18 = index * 2 + 1;
						if (num18 < this.maxCommandsInBuffer)
						{
							num4 = num18;
							this.nextSpherecastCommands[num4] = new SpherecastCommand(vector, this.listenerCheckSpherecastRadius, v, this.queryParams, num17);
						}
					}
				}
			}
			int num19 = index * 2;
			if (num19 < this.maxCommandsInBuffer)
			{
				num3 = num19;
				this.nextSpherecastCommands[num3] = new SpherecastCommand(vector, this.spherecastRadius, vector2, this.queryParams, num7);
			}
			else
			{
				Debug.LogWarning(string.Format("[ProcessHitsJob Ray {0}] Buffer full for segment command. Stopping ray.", index));
				b2 = 4;
				flag5 = false;
				num3 = -1;
				num4 = -1;
			}
		}
		else if (b == 2)
		{
			b2 = 2;
		}
		else if (flag3)
		{
			b2 = 3;
		}
		else
		{
			b2 = 4;
		}
		this.minPathLengths[index] = ((b2 == 1) ? num : float.MaxValue);
		this.pathEnergies[index] = ((b2 == 1) ? num2 : 0f);
		this.pathEndStatuses[index] = b2;
		GStruct105 value2 = this.rayStates[index];
		if (flag5)
		{
			value2.isActive = true;
			value2.currentOrigin = vector;
			value2.currentDirection = vector2;
			value2.distanceTraveled = distanceTraveled;
			value2.remainingDistance = num7;
			value2.reflectionCount = reflectionCount;
			value2.currentEnergy = num8;
			value2.raySegmentCommandIndex = num3;
			value2.listenerCheckSphereCommandIndex = num4;
		}
		else
		{
			value2.isActive = false;
			value2.raySegmentCommandIndex = -1;
			value2.listenerCheckSphereCommandIndex = -1;
		}
		this.rayStates[index] = value2;
	}

	// Token: 0x04004E4A RID: 20042
	[NonSerialized]
	public const float Float_0 = 0.0001f;

	// Token: 0x04004E4B RID: 20043
	[NonSerialized]
	public const float Float_1 = 0.0001f;

	// Token: 0x04004E4C RID: 20044
	[NonSerialized]
	public const float Float_2 = 0.001f;

	// Token: 0x04004E4D RID: 20045
	[NonSerialized]
	public const float Float_3 = 0.1f;

	// Token: 0x04004E4E RID: 20046
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x04004E4F RID: 20047
	[ReadOnly]
	public float minEnergyAtMaxDistance;

	// Token: 0x04004E50 RID: 20048
	[ReadOnly]
	public float minValidReflectionEnergy;

	// Token: 0x04004E51 RID: 20049
	[ReadOnly]
	public NativeArray<RaycastHit> previousStepSphereHits;

	// Token: 0x04004E52 RID: 20050
	public NativeArray<GStruct105> rayStates;

	// Token: 0x04004E53 RID: 20051
	[ReadOnly]
	public float3 listenerPosition;

	// Token: 0x04004E54 RID: 20052
	[ReadOnly]
	public int maxReflections;

	// Token: 0x04004E55 RID: 20053
	[ReadOnly]
	public float rayOffset;

	// Token: 0x04004E56 RID: 20054
	[ReadOnly]
	public QueryParameters queryParams;

	// Token: 0x04004E57 RID: 20055
	[ReadOnly]
	public int maxCommandsInBuffer;

	// Token: 0x04004E58 RID: 20056
	[ReadOnly]
	public float reflectionEnergyLossFactor;

	// Token: 0x04004E59 RID: 20057
	[ReadOnly]
	public float spherecastRadius;

	// Token: 0x04004E5A RID: 20058
	[ReadOnly]
	public float listenerCheckSpherecastRadius;

	// Token: 0x04004E5B RID: 20059
	[NativeDisableParallelForRestriction]
	public NativeArray<SpherecastCommand> nextSpherecastCommands;

	// Token: 0x04004E5C RID: 20060
	[WriteOnly]
	public NativeArray<float> minPathLengths;

	// Token: 0x04004E5D RID: 20061
	[WriteOnly]
	public NativeArray<float> pathEnergies;

	// Token: 0x04004E5E RID: 20062
	[WriteOnly]
	public NativeArray<byte> pathEndStatuses;

	// Token: 0x04004E5F RID: 20063
	[NativeDisableParallelForRestriction]
	public NativeList<GStruct101>.ParallelWriter pathPointInfosWriter;

	// Token: 0x04004E60 RID: 20064
	[ReadOnly]
	public NativeArray<int2> commandIndices;
}
