using System;
using Audio.SpatialSystem.Data;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ACB RID: 2763
public class GClass1167 : GInterface89, IDisposable
{
	// Token: 0x060058F9 RID: 22777 RVA: 0x003E8CDC File Offset: 0x003E6EDC
	public GClass1167(DiffractionSettings settings, QueryParameters queryParameters, float overallMaxDistance)
	{
		this.Float_15 = overallMaxDistance;
		this.Float_11 = math.max(1f, settings.maxPathFactor);
		this.Int_5 = math.max(1, settings.GetRaysCountByQuality());
		this.Float_12 = math.max(0.01f, settings.edgeSearchRayLength);
		this.Float_13 = math.max(0.001f, settings.edgeValidationRayOffset);
		this.QueryParameters_0 = queryParameters;
		this.NativeArray_0 = new NativeArray<SpherecastCommand>(2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_1 = new NativeArray<RaycastHit>(2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		int num = this.Int_5 * 2;
		this.NativeArray_2 = new NativeArray<RaycastCommand>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_3 = new NativeArray<RaycastHit>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeList_0 = new NativeList<float3>(num, Allocator.Persistent);
		int length = num * 2;
		this.NativeArray_4 = new NativeArray<RaycastCommand>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_5 = new NativeArray<RaycastHit>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_6 = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_7 = new NativeArray<GStruct91>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_8 = new NativeArray<GStruct90>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.Bool_1 = true;
	}

	// Token: 0x17000CE3 RID: 3299
	// (get) Token: 0x060058FA RID: 22778 RVA: 0x001B38CD File Offset: 0x001B1ACD
	public bool IsCalculationInProgress
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000CE4 RID: 3300
	// (get) Token: 0x060058FB RID: 22779 RVA: 0x001B38D5 File Offset: 0x001B1AD5
	public JobHandle LastJobHandle
	{
		get
		{
			return this.JobHandle_0;
		}
	}

	// Token: 0x060058FC RID: 22780 RVA: 0x003E8DF8 File Offset: 0x003E6FF8
	public JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, QueryParameters queryParameters, JobHandle inputDeps)
	{
		if (!this.Bool_1)
		{
			this.Bool_0 = false;
			return inputDeps;
		}
		inputDeps = JobHandle.CombineDependencies(inputDeps, this.JobHandle_0);
		this.Float_14 = Mathf.Min(maxDistance, this.Float_15);
		float3 @float = sourcePosition;
		float3 float2 = listenerPosition;
		float num = math.distance(@float, float2);
		if (num > maxDistance || num < 0.1f)
		{
			if (this.NativeArray_8.IsCreated)
			{
				this.NativeArray_8[0] = GStruct90.NoPath;
			}
			this.Bool_0 = false;
			return inputDeps;
		}
		float3 float3 = float3.zero;
		float3 float4 = float3.zero;
		float3 x = float2 - @float;
		if (math.lengthsq(x) > 0.0001f)
		{
			float3 = math.normalize(x);
			float4 = -float3;
			this.NativeArray_0[0] = new SpherecastCommand(@float, 0.05f, float3, queryParameters, num - 0.05f);
			this.NativeArray_0[1] = new SpherecastCommand(float2, 0.05f, float4, queryParameters, num - 0.05f);
			JobHandle dependsOn = SpherecastCommand.ScheduleBatch(this.NativeArray_0, this.NativeArray_1, math.min(this.NativeArray_0.Length, 4), inputDeps);
			JobHandle dependsOn2 = new GStruct94
			{
				hits = this.NativeArray_1,
				sourceToListenerDirection = float3,
				listenerToSourceDirection = float4,
				directDistance = num,
				checkResult = this.NativeArray_7
			}.Schedule(dependsOn);
			GStruct92 jobData = new GStruct92
			{
				checkResult = this.NativeArray_7,
				queryParams = queryParameters,
				edgeSearchRayCount = this.Int_6,
				edgeSearchRayLength = this.Float_12,
				edgeSearchRayCommands = this.NativeArray_2
			};
			int innerloopBatchCount = math.min(this.Int_6, 4);
			JobHandle dependsOn3 = jobData.Schedule(this.Int_6, innerloopBatchCount, dependsOn2);
			int x2 = this.Int_6 * 2;
			JobHandle dependsOn4 = RaycastCommand.ScheduleBatch(this.NativeArray_2, this.NativeArray_3, math.min(x2, this.NativeArray_3.Length), dependsOn3);
			JobHandle dependsOn5 = new GStruct93
			{
				edgeSearchRayHits = this.NativeArray_3,
				edgeSearchRayCommands = this.NativeArray_2,
				checkResult = this.NativeArray_7,
				edgeSearchRayCount = this.Int_6,
				candidateEdgePoints = this.NativeList_0,
				candidateCount = this.NativeArray_6
			}.Schedule(dependsOn4);
			GStruct96 jobData2 = new GStruct96
			{
				candidateEdgePoints = this.NativeList_0,
				sourcePos = @float,
				listenerPos = float2,
				queryParams = queryParameters,
				edgeValidationRayOffset = this.Float_13,
				candidateCount = this.NativeArray_6,
				validationRayCommands = this.NativeArray_4
			};
			int num2 = this.Int_6 * 2;
			int innerloopBatchCount2 = math.min(num2, 8);
			JobHandle dependsOn6 = jobData2.Schedule(num2, innerloopBatchCount2, dependsOn5);
			JobHandle dependsOn7 = RaycastCommand.ScheduleBatch(this.NativeArray_4, this.NativeArray_5, math.min(num2, this.NativeArray_5.Length), dependsOn6);
			GStruct95 jobData3 = new GStruct95
			{
				validationRayHits = this.NativeArray_5,
				validationRayCommands = this.NativeArray_4,
				candidateEdgePoints = this.NativeList_0,
				candidateCount = this.NativeArray_6,
				sourcePos = @float,
				listenerPos = float2,
				checkResult = this.NativeArray_7,
				maxDiffractionPathFactor = this.Float_11,
				result = this.NativeArray_8
			};
			this.JobHandle_0 = jobData3.Schedule(dependsOn7);
			this.Bool_0 = true;
			return this.JobHandle_0;
		}
		if (this.NativeArray_8.IsCreated)
		{
			this.NativeArray_8[0] = GStruct90.NoPath;
		}
		this.Bool_0 = false;
		return inputDeps;
	}

	// Token: 0x060058FD RID: 22781 RVA: 0x003E91D8 File Offset: 0x003E73D8
	public GStruct90 GetResult()
	{
		if (!this.Bool_1)
		{
			return GStruct90.NoPath;
		}
		this.CompleteCurrentCalculation();
		if (this.NativeArray_8.IsCreated && this.NativeArray_8.Length > 0)
		{
			return this.NativeArray_8[0];
		}
		GClass722.Instance.LogError("EdgeDiffractionCalculator result buffer is not valid!", Array.Empty<object>());
		return GStruct90.NoPath;
	}

	// Token: 0x060058FE RID: 22782 RVA: 0x003E923C File Offset: 0x003E743C
	public void CompleteCurrentCalculation()
	{
		if (!this.Bool_1)
		{
			return;
		}
		if (!this.JobHandle_0.Equals(default(JobHandle)))
		{
			this.JobHandle_0.Complete();
		}
		this.Bool_0 = false;
	}

	// Token: 0x060058FF RID: 22783 RVA: 0x003E927C File Offset: 0x003E747C
	public float GetNormalizedPathScore()
	{
		GStruct90 result = this.GetResult();
		if (result.isDirectPath)
		{
			return 0f;
		}
		if (result.FoundPath && this.Float_14 > 0.01f)
		{
			return Mathf.Clamp01(result.pathLength / this.Float_14);
		}
		return 1f;
	}

	// Token: 0x06005900 RID: 22784 RVA: 0x001B38DD File Offset: 0x001B1ADD
	public JobHandle UpdateCalculationStep(JobHandle inputDeps = default(JobHandle))
	{
		return this.JobHandle_0;
	}

	// Token: 0x06005901 RID: 22785 RVA: 0x001B38E5 File Offset: 0x001B1AE5
	public void CompleteCalculation()
	{
		this.CompleteCurrentCalculation();
	}

	// Token: 0x06005902 RID: 22786 RVA: 0x001B38ED File Offset: 0x001B1AED
	public JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float qualityFactor = 1f, JobHandle inputDeps = default(JobHandle))
	{
		this.Int_6 = Mathf.Max(1, Mathf.RoundToInt((float)this.Int_5 * qualityFactor));
		return this.StartCalculation(listenerPosition, sourcePosition, maxDistance, this.QueryParameters_0, inputDeps);
	}

	// Token: 0x06005903 RID: 22787 RVA: 0x001B391B File Offset: 0x001B1B1B
	public void Dispose()
	{
		this.method_0();
	}

	// Token: 0x06005904 RID: 22788 RVA: 0x003E92CC File Offset: 0x003E74CC
	public void method_0()
	{
		if (this.Bool_0 && !this.JobHandle_0.Equals(default(JobHandle)))
		{
			this.JobHandle_0.Complete();
			this.Bool_0 = false;
		}
		this.NativeArray_0.DisposeIfCreated<SpherecastCommand>();
		this.NativeArray_1.DisposeIfCreated<RaycastHit>();
		this.NativeArray_7.DisposeIfCreated<GStruct91>();
		this.NativeArray_8.DisposeIfCreated<GStruct90>();
		this.NativeArray_2.DisposeIfCreated<RaycastCommand>();
		this.NativeArray_3.DisposeIfCreated<RaycastHit>();
		this.NativeArray_4.DisposeIfCreated<RaycastCommand>();
		this.NativeArray_5.DisposeIfCreated<RaycastHit>();
		this.NativeArray_6.DisposeIfCreated<int>();
		if (this.NativeList_0.IsCreated)
		{
			this.NativeList_0.Dispose();
		}
		this.Bool_1 = false;
	}

	// Token: 0x04004DC6 RID: 19910
	[NonSerialized]
	public const float Float_0 = 0.05f;

	// Token: 0x04004DC7 RID: 19911
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x04004DC8 RID: 19912
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04004DC9 RID: 19913
	[NonSerialized]
	public const float Float_2 = 0.01f;

	// Token: 0x04004DCA RID: 19914
	[NonSerialized]
	public const float Float_3 = 0.001f;

	// Token: 0x04004DCB RID: 19915
	[NonSerialized]
	public const float Float_4 = 2f;

	// Token: 0x04004DCC RID: 19916
	[NonSerialized]
	public const float Float_5 = 0.0001f;

	// Token: 0x04004DCD RID: 19917
	[NonSerialized]
	public const float Float_6 = 0.01f;

	// Token: 0x04004DCE RID: 19918
	[NonSerialized]
	public const float Float_7 = 0f;

	// Token: 0x04004DCF RID: 19919
	[NonSerialized]
	public const float Float_8 = 1f;

	// Token: 0x04004DD0 RID: 19920
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04004DD1 RID: 19921
	[NonSerialized]
	public const int Int_2 = 2;

	// Token: 0x04004DD2 RID: 19922
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04004DD3 RID: 19923
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x04004DD4 RID: 19924
	[NonSerialized]
	public float Float_9;

	// Token: 0x04004DD5 RID: 19925
	[NonSerialized]
	public float Float_10;

	// Token: 0x04004DD6 RID: 19926
	[NonSerialized]
	public float Float_11;

	// Token: 0x04004DD7 RID: 19927
	[NonSerialized]
	public int Int_5;

	// Token: 0x04004DD8 RID: 19928
	[NonSerialized]
	public float Float_12;

	// Token: 0x04004DD9 RID: 19929
	[NonSerialized]
	public float Float_13;

	// Token: 0x04004DDA RID: 19930
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04004DDB RID: 19931
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004DDC RID: 19932
	[NonSerialized]
	public QueryParameters QueryParameters_0;

	// Token: 0x04004DDD RID: 19933
	[NonSerialized]
	public float Float_14;

	// Token: 0x04004DDE RID: 19934
	[NonSerialized]
	public float Float_15;

	// Token: 0x04004DDF RID: 19935
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_0;

	// Token: 0x04004DE0 RID: 19936
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_1;

	// Token: 0x04004DE1 RID: 19937
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_2;

	// Token: 0x04004DE2 RID: 19938
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_3;

	// Token: 0x04004DE3 RID: 19939
	[NonSerialized]
	public NativeList<float3> NativeList_0;

	// Token: 0x04004DE4 RID: 19940
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_4;

	// Token: 0x04004DE5 RID: 19941
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_5;

	// Token: 0x04004DE6 RID: 19942
	[NonSerialized]
	public NativeArray<int> NativeArray_6;

	// Token: 0x04004DE7 RID: 19943
	[NonSerialized]
	public NativeArray<GStruct91> NativeArray_7;

	// Token: 0x04004DE8 RID: 19944
	[NonSerialized]
	public NativeArray<GStruct90> NativeArray_8;

	// Token: 0x04004DE9 RID: 19945
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004DEA RID: 19946
	[NonSerialized]
	public int Int_6;
}
