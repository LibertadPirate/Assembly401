using System;
using Audio.SpatialSystem.Data;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000B48 RID: 2888
public class GClass1187 : IDisposable
{
	// Token: 0x17000D39 RID: 3385
	// (get) Token: 0x06005B64 RID: 23396 RVA: 0x001B5452 File Offset: 0x001B3652
	public bool IsCompleted
	{
		get
		{
			return this.JobHandle_0.IsCompleted;
		}
	}

	// Token: 0x17000D3A RID: 3386
	// (get) Token: 0x06005B65 RID: 23397 RVA: 0x001B545F File Offset: 0x001B365F
	public GStruct108 OptimalCalculatedData
	{
		get
		{
			if (!this.NativeArray_3.IsCreated)
			{
				return GStruct108.Default();
			}
			return this.NativeArray_3[0];
		}
	}

	// Token: 0x06005B66 RID: 23398 RVA: 0x001B5480 File Offset: 0x001B3680
	public void Complete()
	{
		this.JobHandle_0.Complete();
	}

	// Token: 0x06005B67 RID: 23399 RVA: 0x003F0788 File Offset: 0x003EE988
	public void PrepareData(PortalData[] currentOutPortalsData, short[] currentIndoorRoomsIDs)
	{
		this.NativeArray_0 = new NativeArray<PortalData>(currentOutPortalsData, Allocator.Persistent);
		this.NativeArray_1 = new NativeArray<float>(currentOutPortalsData.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_2 = new NativeArray<GStruct108>(currentOutPortalsData.Length, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_3 = new NativeArray<GStruct108>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_4 = new NativeArray<short>(currentIndoorRoomsIDs, Allocator.Persistent);
		this.Bool_0 = false;
	}

	// Token: 0x06005B68 RID: 23400 RVA: 0x003F07E4 File Offset: 0x003EE9E4
	public void Schedule(Vector3 listenerPosition, int currentInRoomID, float listenerHeightWeight, JobHandle jobHandle = default(JobHandle))
	{
		Struct217 jobData = new Struct217
		{
			PortalsData = this.NativeArray_0,
			DistancesToListener = this.NativeArray_1,
			ListenerPosition = listenerPosition
		};
		Struct218 jobData2 = new Struct218
		{
			currentIndoorRoomID = currentInRoomID,
			indoorRoomsIDs = this.NativeArray_4,
			listenerHeightWeight = listenerHeightWeight,
			listenerPosition = listenerPosition,
			portalsData = this.NativeArray_0,
			distancesToListener = this.NativeArray_1,
			calculatedPortalData = this.NativeArray_2
		};
		Struct219 jobData3 = new Struct219
		{
			calculatedPortalData = this.NativeArray_2,
			optimalCalculatedPortalData = this.NativeArray_3
		};
		int length = this.NativeArray_0.Length;
		int num = Mathf.Max(1, JobsUtility.JobWorkerCount);
		int innerloopBatchCount = Mathf.CeilToInt((float)length / (float)num);
		this.JobHandle_0 = jobData.Schedule(length, innerloopBatchCount, jobHandle);
		this.JobHandle_0 = jobData2.Schedule(length, innerloopBatchCount, this.JobHandle_0);
		this.JobHandle_0 = jobData3.Schedule(this.JobHandle_0);
	}

	// Token: 0x06005B69 RID: 23401 RVA: 0x003F08F8 File Offset: 0x003EEAF8
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.JobHandle_0.Complete();
		this.NativeArray_0.Dispose();
		this.NativeArray_1.Dispose();
		this.NativeArray_3.Dispose();
		this.NativeArray_2.Dispose();
		this.NativeArray_4.Dispose();
		this.Bool_0 = true;
	}

	// Token: 0x040050BA RID: 20666
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x040050BB RID: 20667
	[NonSerialized]
	public NativeArray<PortalData> NativeArray_0;

	// Token: 0x040050BC RID: 20668
	[NonSerialized]
	public NativeArray<float> NativeArray_1;

	// Token: 0x040050BD RID: 20669
	[NonSerialized]
	public NativeArray<GStruct108> NativeArray_2;

	// Token: 0x040050BE RID: 20670
	[NonSerialized]
	public NativeArray<GStruct108> NativeArray_3;

	// Token: 0x040050BF RID: 20671
	[NonSerialized]
	public NativeArray<short> NativeArray_4;

	// Token: 0x040050C0 RID: 20672
	[NonSerialized]
	public bool Bool_0 = true;
}
