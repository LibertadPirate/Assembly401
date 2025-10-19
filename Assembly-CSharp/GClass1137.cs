using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000A97 RID: 2711
public class GClass1137 : IDisposable
{
	// Token: 0x060056FB RID: 22267 RVA: 0x003E1F78 File Offset: 0x003E0178
	public GClass1137(SpatialAudioLocationInfo locationInfo, PropagationSettings settings)
	{
		int maxRoutesCount = (int)locationInfo.maxRoutesCount;
		int length = (int)(locationInfo.maxRoutePortalsCount + (uint)(2 * maxRoutesCount));
		this.PropagationSettings_0 = settings;
		this.NativeArray_0 = new NativeArray<GStruct88>(length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_3 = new NativeArray<float>(maxRoutesCount, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_5 = new NativeArray<float>(maxRoutesCount, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_4 = new NativeArray<float>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_4[0] = float.MaxValue;
		this.NativeArray_6 = new NativeArray<float>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_6[0] = float.MaxValue;
	}

	// Token: 0x17000C7B RID: 3195
	// (get) Token: 0x060056FC RID: 22268 RVA: 0x001B2472 File Offset: 0x001B0672
	public float PropagationScore
	{
		get
		{
			return Mathf.Clamp01(this.Float_0);
		}
	}

	// Token: 0x17000C7C RID: 3196
	// (get) Token: 0x060056FD RID: 22269 RVA: 0x001B247F File Offset: 0x001B067F
	public bool DataDisposed
	{
		get
		{
			return !this.NativeArray_4.IsCreated;
		}
	}

	// Token: 0x17000C7D RID: 3197
	// (get) Token: 0x060056FE RID: 22270 RVA: 0x001B248F File Offset: 0x001B068F
	// (set) Token: 0x060056FF RID: 22271 RVA: 0x001B2497 File Offset: 0x001B0697
	public JobHandle LastHandle { get; set; }

	// Token: 0x06005700 RID: 22272 RVA: 0x003E200C File Offset: 0x003E020C
	public void PrepareData(RoomPair roomPair, bool isGlobalDataNeedUpdate)
	{
		GClass1138 gclass;
		if (!GClass3670.TryGetData<GClass1138>(out gclass))
		{
			return;
		}
		if (isGlobalDataNeedUpdate)
		{
			NativeArray<AudioRouteData> nativeArray_;
			if (!gclass.TryGetRoutesData(roomPair.ID, out nativeArray_))
			{
				return;
			}
			NativeArray<int> nativeArray_2;
			if (!gclass.TryGetPortalIndicesData(roomPair.ID, out nativeArray_2))
			{
				return;
			}
			this.NativeArray_1 = nativeArray_;
			this.NativeArray_2 = nativeArray_2;
		}
		this.NativeList_0 = gclass.StaticPortalDataList;
	}

	// Token: 0x06005701 RID: 22273 RVA: 0x003E2064 File Offset: 0x003E0264
	public JobHandle Schedule(in Vector3 sourcePosition, in Vector3 listenerPosition, bool isReversed, float qualityFactor = 1f)
	{
		int length = this.NativeArray_1.Length;
		int length2 = this.NativeArray_2.Length + 2 * length;
		NativeArray<float> subArray = this.NativeArray_3.GetSubArray(0, length);
		NativeArray<float> subArray2 = this.NativeArray_5.GetSubArray(0, length);
		NativeArray<GStruct88> subArray3 = this.NativeArray_0.GetSubArray(0, length2);
		JobHandle dependsOn = new Struct206
		{
			LowerCosts = subArray,
			LowerDistances = subArray2,
			BestCost = this.NativeArray_4,
			BestDistance = this.NativeArray_6
		}.Schedule(this.LastHandle);
		Struct204 jobData = new Struct204
		{
			minPortalCostPercent = this.PropagationSettings_0.minPortalCostPercent,
			diffractionExponent = this.PropagationSettings_0.diffractionExponent,
			distanceWeight = this.PropagationSettings_0.distanceWeight,
			heightExponent = this.PropagationSettings_0.heightExponent,
			segmentHeightWeightUp = this.PropagationSettings_0.segmentHeightWeightUp,
			segmentHeightWeightDown = this.PropagationSettings_0.segmentHeightWeightDown,
			absoluteHeightWeight = this.PropagationSettings_0.absoluteHeightWeight,
			typicalRoomHeight = this.PropagationSettings_0.typicalRoomHeight,
			maxSegmentLength = this.PropagationSettings_0.maxSegmentLength,
			RoutesData = this.NativeArray_1,
			RoutePortalIndices = this.NativeArray_2,
			StaticPortalData = this.NativeList_0,
			LowestCosts = subArray,
			LowestDistances = subArray2,
			SourcePosition = (isReversed ? listenerPosition : sourcePosition),
			ListenerPosition = (isReversed ? sourcePosition : listenerPosition),
			RouteNodes = subArray3
		};
		Struct205 jobData2 = new Struct205
		{
			lowerCosts = subArray,
			lowerDistances = subArray2,
			bestCost = this.NativeArray_4,
			bestDistance = this.NativeArray_6,
			lowerCostsLength = length
		};
		int length3 = this.NativeArray_1.Length;
		int num = Mathf.Max(Mathf.Min(350, length3), Mathf.CeilToInt((float)length3 * qualityFactor));
		int innerloopBatchCount = Mathf.Max(1, num / 128);
		JobHandle dependsOn2 = jobData.Schedule(num, innerloopBatchCount, dependsOn);
		this.LastHandle = jobData2.Schedule(dependsOn2);
		return this.LastHandle;
	}

	// Token: 0x06005702 RID: 22274 RVA: 0x001B24A0 File Offset: 0x001B06A0
	public void CompleteAndDisposeData()
	{
		this.Complete();
		this.DisposeData();
	}

	// Token: 0x06005703 RID: 22275 RVA: 0x003E22BC File Offset: 0x003E04BC
	public void Complete()
	{
		this.LastHandle.Complete();
		if (this.NativeArray_4.IsCreated)
		{
			this.Float_0 = this.NativeArray_4[0];
		}
	}

	// Token: 0x06005704 RID: 22276 RVA: 0x003E22F8 File Offset: 0x003E04F8
	public void DisposeData()
	{
		if (this.NativeArray_0.IsCreated)
		{
			this.NativeArray_0.Dispose();
		}
		if (this.NativeArray_3.IsCreated)
		{
			this.NativeArray_3.Dispose();
		}
		if (this.NativeArray_5.IsCreated)
		{
			this.NativeArray_5.Dispose();
		}
		if (this.NativeArray_4.IsCreated)
		{
			this.NativeArray_4.Dispose();
		}
		if (this.NativeArray_6.IsCreated)
		{
			this.NativeArray_6.Dispose();
		}
	}

	// Token: 0x06005705 RID: 22277 RVA: 0x001B24AE File Offset: 0x001B06AE
	public void Dispose()
	{
		this.DisposeData();
	}

	// Token: 0x04004C97 RID: 19607
	[NonSerialized]
	public const byte Byte_0 = 2;

	// Token: 0x04004C98 RID: 19608
	[NonSerialized]
	public const short Short_0 = 350;

	// Token: 0x04004C99 RID: 19609
	[NonSerialized]
	public PropagationSettings PropagationSettings_0;

	// Token: 0x04004C9A RID: 19610
	[NonSerialized]
	public NativeArray<GStruct88> NativeArray_0;

	// Token: 0x04004C9B RID: 19611
	[NonSerialized]
	public NativeArray<AudioRouteData> NativeArray_1;

	// Token: 0x04004C9C RID: 19612
	[NonSerialized]
	public NativeArray<int> NativeArray_2;

	// Token: 0x04004C9D RID: 19613
	[NonSerialized]
	public NativeList<RoomPair.AudioPortalData> NativeList_0;

	// Token: 0x04004C9E RID: 19614
	[NonSerialized]
	public NativeArray<float> NativeArray_3;

	// Token: 0x04004C9F RID: 19615
	[NonSerialized]
	public NativeArray<float> NativeArray_4;

	// Token: 0x04004CA0 RID: 19616
	[NonSerialized]
	public NativeArray<float> NativeArray_5;

	// Token: 0x04004CA1 RID: 19617
	[NonSerialized]
	public NativeArray<float> NativeArray_6;

	// Token: 0x04004CA2 RID: 19618
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004CA3 RID: 19619
	[CompilerGenerated]
	[NonSerialized]
	public JobHandle JobHandle_0;
}
