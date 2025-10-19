using System;
using Audio.SpatialSystem;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x02000A94 RID: 2708
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
public struct Struct204 : IJobParallelFor
{
	// Token: 0x060056F5 RID: 22261 RVA: 0x003E16F8 File Offset: 0x003DF8F8
	public void Execute(int index)
	{
		short portalDataLength = this.RoutesData[index].PortalDataLength;
		ushort startIndex = this.RoutesData[index].StartIndex;
		ushort nodeStartIndex = this.RoutesData[index].NodeStartIndex;
		this.RouteNodes[(int)nodeStartIndex] = new GStruct88(GStruct88.ENodeType.Emitter, this.SourcePosition, 0f, 0f, 0f, 1f, 1f, false, false);
		float3 entryPoint = this.SourcePosition;
		int num = (int)(nodeStartIndex + 1);
		for (int i = 0; i < (int)portalDataLength; i++)
		{
			int index2 = (int)startIndex + i;
			int index3 = this.RoutePortalIndices[index2];
			RoomPair.AudioPortalData audioPortalData = this.StaticPortalData[index3];
			float3 @float = this.method_0(audioPortalData, entryPoint, this.ListenerPosition);
			if (!math.all(@float == float3.zero))
			{
				this.RouteNodes[num] = new GStruct88(GStruct88.ENodeType.Portal, @float, audioPortalData.closureLevel, audioPortalData.traversalMaxCost, audioPortalData.depth, audioPortalData.frontRoomWallOcclusion, audioPortalData.backRoomWallOcclusion, audioPortalData.isFrontRoomOutdoor, audioPortalData.isBackRoomOutdoor);
				num++;
				entryPoint = @float;
			}
		}
		this.RouteNodes[num] = new GStruct88(GStruct88.ENodeType.Listener, this.ListenerPosition, 0f, 0f, 0f, 1f, 1f, false, false);
		int nodesCount = num - (int)nodeStartIndex + 1;
		float value;
		float value2;
		this.method_1((int)nodeStartIndex, nodesCount, out value, out value2);
		this.LowestCosts[index] = value;
		this.LowestDistances[index] = value2;
	}

	// Token: 0x060056F6 RID: 22262 RVA: 0x003E188C File Offset: 0x003DFA8C
	public float3 method_0(in RoomPair.AudioPortalData portal, float3 entryPoint, float3 exitPoint)
	{
		float3 center = portal.center;
		float3 portalRight = portal.portalRight;
		float3 portalUp = portal.portalUp;
		float2 portalHalfSize = portal.portalHalfSize;
		float num = math.dot(entryPoint - center, portalRight);
		float num2 = math.dot(entryPoint - center, portalUp);
		float num3 = math.dot(exitPoint - center, portalRight);
		float num4 = math.dot(exitPoint - center, portalUp);
		float3 portalNormal = portal.portalNormal;
		float num5 = math.abs(math.dot(entryPoint - center, portalNormal));
		float num6 = math.abs(math.dot(exitPoint - center, portalNormal));
		float num7 = num5 + num6;
		float valueToClamp = (num7 < 1E-06f) ? ((num + num3) * 0.5f) : ((num6 * num + num5 * num3) / num7);
		float valueToClamp2 = (num7 < 1E-06f) ? ((num2 + num4) * 0.5f) : ((num6 * num2 + num5 * num4) / num7);
		float rhs = math.clamp(valueToClamp, -portalHalfSize.x, portalHalfSize.x);
		float rhs2 = math.clamp(valueToClamp2, -portalHalfSize.y, portalHalfSize.y);
		return center + portalRight * rhs + portalUp * rhs2;
	}

	// Token: 0x060056F7 RID: 22263 RVA: 0x003E19BC File Offset: 0x003DFBBC
	public void method_1(int nodeStartIndex, int nodesCount, out float cost, out float distance)
	{
		float num = this.maxSegmentLength;
		float num2 = 1f / num;
		float num3 = this.distanceWeight;
		float y = this.heightExponent;
		float num4 = this.segmentHeightWeightUp;
		float num5 = this.segmentHeightWeightDown;
		float num6 = this.absoluteHeightWeight;
		float num7 = this.typicalRoomHeight;
		float y2 = this.diffractionExponent;
		int num8 = nodesCount - 2;
		float num9 = 0f;
		float num10 = 0f;
		float num11 = 0f;
		float num12 = math.distance(this.SourcePosition, this.ListenerPosition);
		if (num12 < 1E-06f)
		{
			num12 = 1E-06f;
		}
		for (int i = 0; i < num8; i++)
		{
			GStruct88 gstruct = this.RouteNodes[nodeStartIndex + i];
			GStruct88 gstruct2 = this.RouteNodes[nodeStartIndex + i + 1];
			GStruct88 gstruct3 = this.RouteNodes[nodeStartIndex + i + 2];
			if (!math.all(gstruct.Position == float3.zero) && !math.all(gstruct2.Position == float3.zero) && !math.all(gstruct3.Position == float3.zero))
			{
				float3 @float = gstruct2.Position - gstruct.Position;
				float3 float2 = gstruct3.Position - gstruct2.Position;
				float num13 = math.length(@float);
				float num14 = math.length(float2);
				num10 += num13;
				float num15 = this.method_2(this.SourcePosition, gstruct2);
				float num16 = this.method_2(this.ListenerPosition, gstruct2);
				float num17 = (num15 + num16) * 0.5f;
				float num18 = 0f;
				if (num13 >= 0.05f && num14 >= 0.05f)
				{
					float num19 = 1f / (num13 * num14);
					float num20 = math.dot(@float, float2) * num19;
					num20 = ((num20 < -1f) ? -1f : ((num20 > 1f) ? 1f : num20));
					num18 = math.pow((1f - num20) * 0.5f, y2);
				}
				float num21 = num13 + num14;
				float t = (num21 > 0.05f) ? (num13 / num21) : 0.5f;
				float num22 = math.min(math.max(math.lerp(num13, num14, t) * num2, 0f), 1f);
				float num23 = num22 * (num18 + num17) + gstruct2.PortalClosureLevel;
				float num24;
				if ((gstruct2.IsFrontRoomOutdoor && !gstruct2.IsBackRoomOutdoor) || (!gstruct2.IsFrontRoomOutdoor && gstruct2.IsBackRoomOutdoor))
				{
					num24 = (gstruct2.IsFrontRoomOutdoor ? gstruct2.BackRoomWallOcclusion : gstruct2.FrontRoomWallOcclusion);
				}
				else
				{
					num24 = (gstruct2.FrontRoomWallOcclusion + gstruct2.BackRoomWallOcclusion) * 0.5f;
				}
				num23 *= num24;
				float num25 = math.length(new float2(@float.x, @float.z));
				float num26 = math.clamp(math.abs(@float.y) / num7, 0f, 1f) * num6;
				float num27 = 0f;
				if (num25 > 0f)
				{
					float x = math.min(math.max(math.atan2(math.abs(@float.y), num25) / 1.5707964f, 0f), 1f);
					float num28 = (@float.y > 0f) ? num4 : num5;
					num27 = math.pow(x, y) * num28;
				}
				float num29 = num22 * (num27 + num26);
				num11 += num29;
				num9 += num23;
			}
		}
		num9 = math.min(math.max(num9, 0f), 1f);
		num11 = math.min(math.max(num11, 0f), 1f);
		GStruct88 gstruct4 = this.RouteNodes[nodeStartIndex + num8];
		float num30 = num10;
		float num31 = (!math.all(gstruct4.Position == float3.zero)) ? math.distance(gstruct4.Position, this.ListenerPosition) : 0f;
		num10 = num30 + num31;
		distance = num10;
		float num32 = (num10 > 0f) ? math.clamp(num12 / num10, 0f, 1f) : 0f;
		float num33 = 1f - num32;
		float num34 = (num8 > 0) ? (num33 * num3 * (num30 / num10)) : 0f;
		cost = math.clamp(num9 + num11 + num34, 0f, 1f);
	}

	// Token: 0x060056F8 RID: 22264 RVA: 0x003E1E10 File Offset: 0x003E0010
	public float method_2(float3 startPoint, GStruct88 node)
	{
		float t = math.clamp(math.distance(startPoint, node.Position) / node.PortalDepth, 0f, 1f);
		return math.lerp(node.PortalTraversalMaxCost * this.minPortalCostPercent, node.PortalTraversalMaxCost, t);
	}

	// Token: 0x04004C7A RID: 19578
	[NonSerialized]
	public const float Float_0 = 0.05f;

	// Token: 0x04004C7B RID: 19579
	[NonSerialized]
	public const byte Byte_0 = 2;

	// Token: 0x04004C7C RID: 19580
	[NonSerialized]
	public const float Float_1 = 1E-06f;

	// Token: 0x04004C7D RID: 19581
	[ReadOnly]
	public float minPortalCostPercent;

	// Token: 0x04004C7E RID: 19582
	[ReadOnly]
	public float diffractionExponent;

	// Token: 0x04004C7F RID: 19583
	[ReadOnly]
	public float distanceWeight;

	// Token: 0x04004C80 RID: 19584
	[ReadOnly]
	public float heightExponent;

	// Token: 0x04004C81 RID: 19585
	[ReadOnly]
	public float segmentHeightWeightUp;

	// Token: 0x04004C82 RID: 19586
	[ReadOnly]
	public float segmentHeightWeightDown;

	// Token: 0x04004C83 RID: 19587
	[ReadOnly]
	public float absoluteHeightWeight;

	// Token: 0x04004C84 RID: 19588
	[ReadOnly]
	public float typicalRoomHeight;

	// Token: 0x04004C85 RID: 19589
	[ReadOnly]
	public float maxSegmentLength;

	// Token: 0x04004C86 RID: 19590
	[ReadOnly]
	public NativeArray<AudioRouteData> RoutesData;

	// Token: 0x04004C87 RID: 19591
	[ReadOnly]
	public NativeArray<int> RoutePortalIndices;

	// Token: 0x04004C88 RID: 19592
	[ReadOnly]
	public NativeList<RoomPair.AudioPortalData> StaticPortalData;

	// Token: 0x04004C89 RID: 19593
	[NativeDisableParallelForRestriction]
	public NativeArray<GStruct88> RouteNodes;

	// Token: 0x04004C8A RID: 19594
	[NativeDisableParallelForRestriction]
	public NativeArray<float> LowestCosts;

	// Token: 0x04004C8B RID: 19595
	[NativeDisableParallelForRestriction]
	public NativeArray<float> LowestDistances;

	// Token: 0x04004C8C RID: 19596
	[ReadOnly]
	public float3 SourcePosition;

	// Token: 0x04004C8D RID: 19597
	[ReadOnly]
	public float3 ListenerPosition;
}
