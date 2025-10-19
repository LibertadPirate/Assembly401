using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.SpatialAudioCalculator;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AD7 RID: 2775
public class GClass1168 : GInterface89, IDisposable
{
	// Token: 0x17000CE7 RID: 3303
	// (get) Token: 0x06005919 RID: 22809 RVA: 0x001B393C File Offset: 0x001B1B3C
	public JobHandle LastJobHandle
	{
		get
		{
			return this.JobHandle_0;
		}
	}

	// Token: 0x17000CE8 RID: 3304
	// (get) Token: 0x0600591A RID: 22810 RVA: 0x001B3944 File Offset: 0x001B1B44
	public bool IsCalculationInProgress
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000CE9 RID: 3305
	// (get) Token: 0x0600591B RID: 22811 RVA: 0x001B394C File Offset: 0x001B1B4C
	// (set) Token: 0x0600591C RID: 22812 RVA: 0x001B3954 File Offset: 0x001B1B54
	public bool IsDirectPathClear { get; set; }

	// Token: 0x0600591D RID: 22813 RVA: 0x003EA868 File Offset: 0x003E8A68
	public GClass1168(ReflectionSettings settings, QueryParameters queryParameters, float sourceMaxDistance)
	{
		this.Int_1 = Mathf.Max(1, settings.GetRaysCountByQuality());
		this.Int_2 = Mathf.Max(1, settings.maxReflections);
		this.Float_4 = settings.energyLossFactorPerReflection;
		this.Float_5 = settings.minEnergyAtMaxDistance;
		this.QueryParameters_0 = queryParameters;
		this.Float_7 = sourceMaxDistance;
		this.NativeArray_0 = GClass1169.GenerateFibonacciSphereDirections(this.Int_1, Allocator.Persistent);
		this.List_0 = new List<Vector3>();
		this.Int_3 = 1 + this.Int_1 * 2;
		this.NativeArray_1 = new NativeArray<GStruct105>(this.Int_1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_2 = new NativeArray<SpherecastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_3 = new NativeArray<RaycastHit>(this.Int_3, Allocator.Persistent, NativeArrayOptions.ClearMemory);
	}

	// Token: 0x0600591E RID: 22814 RVA: 0x003EA934 File Offset: 0x003E8B34
	public void method_0()
	{
		if (this.Bool_2)
		{
			return;
		}
		this.NativeArray_4 = new NativeArray<int2>(this.Int_1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_5 = new NativeArray<float>(this.Int_1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_6 = new NativeArray<float>(this.Int_1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_7 = new NativeArray<byte>(this.Int_1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		int initialCapacity = Math.Max(2048, this.Int_1 * this.Int_2);
		this.NativeList_0 = new NativeList<GStruct101>(initialCapacity, Allocator.Persistent);
		this.NativeArray_8 = new NativeArray<GStruct104>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_9 = new NativeArray<GStruct103>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_10 = new NativeArray<SpherecastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.Bool_2 = true;
	}

	// Token: 0x0600591F RID: 22815 RVA: 0x003EA9F8 File Offset: 0x003E8BF8
	public void method_1()
	{
		if (!this.Bool_2)
		{
			return;
		}
		this.NativeArray_4.DisposeIfCreated<int2>();
		this.NativeArray_5.DisposeIfCreated<float>();
		this.NativeArray_6.DisposeIfCreated<float>();
		this.NativeArray_7.DisposeIfCreated<byte>();
		this.NativeArray_8.DisposeIfCreated<GStruct104>();
		this.NativeArray_9.DisposeIfCreated<GStruct103>();
		this.NativeArray_10.DisposeIfCreated<SpherecastCommand>();
		if (this.NativeList_0.IsCreated)
		{
			this.NativeList_0.Dispose();
		}
		this.Bool_2 = false;
	}

	// Token: 0x06005920 RID: 22816 RVA: 0x003EAA84 File Offset: 0x003E8C84
	public bool method_2(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance)
	{
		if (this.Bool_1)
		{
			return false;
		}
		this.Vector3_0 = listenerPosition;
		this.Vector3_1 = sourcePosition;
		float sqrMagnitude = (sourcePosition - listenerPosition).sqrMagnitude;
		float num = maxDistance * maxDistance;
		if (sqrMagnitude > num)
		{
			this.Gstruct102_0 = GStruct102.NoPath;
			this.Gstruct102_1 = GStruct102.NoPath;
			return false;
		}
		this.method_0();
		this.Gstruct104_0 = new GStruct104
		{
			found = false,
			pathLength = float.MaxValue
		};
		this.Gstruct104_1 = new GStruct104
		{
			found = false,
			pathLength = float.MaxValue
		};
		return true;
	}

	// Token: 0x06005921 RID: 22817 RVA: 0x003EAB24 File Offset: 0x003E8D24
	public int method_3(Vector3 sourcePosition, out int commandCount)
	{
		NativeArray<Vector3> nativeArray_ = this.NativeArray_0;
		commandCount = 0;
		int result = -1;
		float3 x = this.Vector3_0 - sourcePosition;
		float num = math.sqrt(math.lengthsq(x));
		if (num > 0.001f && num <= this.Float_6)
		{
			if (commandCount < this.Int_3)
			{
				result = commandCount;
				if (math.lengthsq(x) > 0.0001f)
				{
					float3 v = math.normalize(x);
					int num2 = commandCount;
					commandCount = num2 + 1;
					this.NativeArray_2[num2] = new SpherecastCommand(sourcePosition, 0.03f, v, this.QueryParameters_0, num - 0.001f);
				}
				else
				{
					result = -1;
				}
			}
			else
			{
				GClass722.Instance.LogError("[ReflectionCalculator] Max commands exceeded (direct path).", Array.Empty<object>());
			}
		}
		for (int i = 0; i < this.Int_6; i++)
		{
			Vector3 vector = (i < nativeArray_.Length) ? nativeArray_[i] : Vector3.forward;
			int raySegmentCommandIndex = -1;
			if (commandCount < this.Int_3)
			{
				raySegmentCommandIndex = commandCount;
				int num2 = commandCount;
				commandCount = num2 + 1;
				this.NativeArray_2[num2] = new SpherecastCommand(sourcePosition, 0.03f, vector, this.QueryParameters_0, this.Float_6);
			}
			else
			{
				GClass722.Instance.LogError(string.Format("[ReflectionCalculator] Max commands exceeded (ray {0}).", i), Array.Empty<object>());
			}
			int index = i;
			GStruct105 value = new GStruct105
			{
				isActive = true,
				currentOrigin = sourcePosition,
				currentDirection = vector,
				distanceTraveled = 0f,
				remainingDistance = this.Float_6,
				reflectionCount = 0,
				currentEnergy = 1f,
				raySegmentCommandIndex = raySegmentCommandIndex,
				listenerCheckSphereCommandIndex = -1
			};
			this.NativeArray_1[index] = value;
		}
		for (int j = this.Int_6; j < this.Int_1; j++)
		{
			int index2 = j;
			GStruct105 value = new GStruct105
			{
				isActive = false,
				raySegmentCommandIndex = -1,
				listenerCheckSphereCommandIndex = -1,
				currentOrigin = default(Vector3),
				currentDirection = default(Vector3),
				distanceTraveled = 0f,
				remainingDistance = 0f,
				reflectionCount = 0,
				currentEnergy = 0f
			};
			this.NativeArray_1[index2] = value;
		}
		return result;
	}

	// Token: 0x06005922 RID: 22818 RVA: 0x003EAD80 File Offset: 0x003E8F80
	public JobHandle method_4(JobHandle spherecastBatchHandle)
	{
		JobHandle dependsOn = new GClass1168.Struct213
		{
			pathPointInfos = this.NativeList_0
		}.Schedule(spherecastBatchHandle);
		GStruct100 jobData = new GStruct100
		{
			minEnergyAtMaxDistance = this.Float_5,
			minValidReflectionEnergy = 0.05f,
			commandIndices = this.NativeArray_4,
			previousStepSphereHits = this.NativeArray_3,
			rayStates = this.NativeArray_1,
			listenerPosition = this.Vector3_0,
			maxReflections = this.Int_2,
			rayOffset = 0.001f,
			queryParams = this.QueryParameters_0,
			maxCommandsInBuffer = this.Int_3,
			reflectionEnergyLossFactor = this.Float_4,
			spherecastRadius = 0.03f,
			listenerCheckSpherecastRadius = 0.05f,
			nextSpherecastCommands = this.NativeArray_2,
			minPathLengths = this.NativeArray_5,
			pathEnergies = this.NativeArray_6,
			pathEndStatuses = this.NativeArray_7,
			pathPointInfosWriter = this.NativeList_0.AsParallelWriter()
		};
		jobData.nextSpherecastCommands = this.NativeArray_2;
		int innerloopBatchCount = Mathf.Max(1, Mathf.CeilToInt((float)this.Int_6 / 128f));
		return jobData.Schedule(this.Int_6, innerloopBatchCount, dependsOn);
	}

	// Token: 0x06005923 RID: 22819 RVA: 0x003EAEDC File Offset: 0x003E90DC
	public JobHandle method_5(int level, JobHandle deps)
	{
		return new GStruct98
		{
			rayMinPathLengths = this.NativeArray_5,
			rayEnergies = this.NativeArray_6,
			rayPathPointInfos = this.NativeList_0,
			rayEndStatuses = this.NativeArray_7,
			initialBestOverallResult = this.Gstruct104_0,
			initialBestReflectedResult = this.Gstruct104_1,
			previousStepSphereHits = this.NativeArray_3,
			directSpherecastCommandIndex = this.Int_5,
			sourcePosition = this.Vector3_1,
			listenerPosition = this.Vector3_0,
			minReflectionEnergyThreshold = 0.05f,
			scheduledSpherecastCommands = this.NativeArray_2,
			rayStates = this.NativeArray_1,
			maxCommandBufferSize = this.Int_3,
			outputSpherecastCommands = this.NativeArray_10,
			outputCommandIndicesMap = this.NativeArray_4,
			outputBatchProcessing = this.NativeArray_9
		}.Schedule(deps);
	}

	// Token: 0x06005924 RID: 22820 RVA: 0x003EAFE0 File Offset: 0x003E91E0
	public JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float qualityFactor = 1f, JobHandle inputDeps = default(JobHandle))
	{
		this.Int_6 = Mathf.Max(1, Mathf.CeilToInt((float)this.Int_1 * qualityFactor));
		this.Bool_0 = false;
		this.Float_6 = Mathf.Min(maxDistance, this.Float_7);
		if (!this.method_2(listenerPosition, sourcePosition, maxDistance))
		{
			return default(JobHandle);
		}
		int num;
		int int_ = this.method_3(sourcePosition, out num);
		this.Int_4 = 0;
		this.Gstruct102_0 = GStruct102.NoPath;
		this.Gstruct102_1 = GStruct102.NoPath;
		this.IsDirectPathClear = false;
		this.Int_5 = int_;
		if (!this.Bool_2)
		{
			this.Bool_0 = false;
			this.JobHandle_0 = default(JobHandle);
			Debug.LogError("[ReflectionCalculator.StartCalculation] Failed to allocate buffers, cannot proceed.");
			return default(JobHandle);
		}
		for (int i = 0; i < this.Int_1; i++)
		{
			this.NativeArray_4[i] = new int2((i < this.Int_6) ? this.NativeArray_1[i].raySegmentCommandIndex : -1, -1);
		}
		if (num == 0)
		{
			this.Bool_0 = false;
			Debug.LogWarning("[Reflection Start] No commands, skipping.");
			return default(JobHandle);
		}
		this.Bool_0 = true;
		JobHandle dependsOn = JobHandle.CombineDependencies(inputDeps, this.JobHandle_0);
		int minCommandsPerJob = Mathf.Max(1, Mathf.CeilToInt((float)num / 128f));
		JobHandle spherecastBatchHandle = SpherecastCommand.ScheduleBatch(this.NativeArray_2.GetSubArray(0, num), this.NativeArray_3.GetSubArray(0, num), minCommandsPerJob, dependsOn);
		JobHandle deps = this.method_4(spherecastBatchHandle);
		this.Int_4 = 1;
		JobHandle jobHandle = this.method_5(this.Int_4, deps);
		this.JobHandle_0 = jobHandle;
		return jobHandle;
	}

	// Token: 0x06005925 RID: 22821 RVA: 0x003EB17C File Offset: 0x003E937C
	public void method_6(GStruct104 reflectedData)
	{
		if (this.List_0 == null)
		{
			return;
		}
		if (reflectedData.found && reflectedData.pathPoints.Length != 0)
		{
			foreach (GStruct101 gstruct in reflectedData.pathPoints)
			{
				this.List_0.Add(gstruct.point);
			}
			return;
		}
	}

	// Token: 0x06005926 RID: 22822 RVA: 0x003EB200 File Offset: 0x003E9400
	public float GetNormalizedPathScore()
	{
		if (this.Bool_1)
		{
			return 1f;
		}
		if (this.Bool_0)
		{
			return this.Float_8;
		}
		float num;
		if (this.IsDirectPathClear)
		{
			num = 0f;
		}
		else
		{
			GStruct102 gstruct102_ = this.Gstruct102_0;
			num = ((gstruct102_.pathType == EPathType.Obstructed || this.Float_6 <= 0f) ? 1f : Mathf.Clamp01(gstruct102_.pathLength / this.Float_6));
		}
		this.Float_8 = num;
		return num;
	}

	// Token: 0x06005927 RID: 22823 RVA: 0x003EB278 File Offset: 0x003E9478
	public void CompleteCalculationAndWait()
	{
		if (this.Bool_1)
		{
			return;
		}
		if (!this.Bool_0 && this.JobHandle_0.Equals(default(JobHandle)))
		{
			return;
		}
		if (!this.JobHandle_0.Equals(default(JobHandle)))
		{
			this.JobHandle_0.Complete();
		}
		this.method_7();
		this.JobHandle_0 = default(JobHandle);
	}

	// Token: 0x06005928 RID: 22824 RVA: 0x003EB2E0 File Offset: 0x003E94E0
	public void method_7()
	{
		if (this.Bool_1 || !this.Bool_2)
		{
			return;
		}
		if (this.NativeArray_9.IsCreated && this.NativeArray_9.Length != 0)
		{
			GStruct103 gstruct = this.NativeArray_9[0];
			this.Gstruct104_0 = gstruct.bestOverallDataSoFar;
			this.Gstruct104_1 = gstruct.bestReflectedDataSoFar;
			if (gstruct.foundDirectPathClearThisBatch)
			{
				this.IsDirectPathClear = true;
			}
			if (this.Gstruct104_0.found)
			{
				this.Gstruct102_0 = new GStruct102
				{
					pathLength = this.Gstruct104_0.pathLength,
					pathType = EPathType.Reflection
				};
				float num = math.distance(this.Vector3_1, this.Vector3_0);
				if (math.abs(this.Gstruct104_0.pathLength - num) < 0.01f)
				{
					this.Gstruct102_0.pathType = EPathType.Direct;
				}
			}
			else
			{
				this.Gstruct102_0 = GStruct102.NoPath;
			}
			if (this.Gstruct104_1.found)
			{
				float num2 = math.distance(this.Vector3_1, this.Vector3_0);
				if (math.abs(this.Gstruct104_1.pathLength - num2) >= 0.01f)
				{
					this.Gstruct102_1 = new GStruct102
					{
						pathLength = this.Gstruct104_1.pathLength,
						pathType = EPathType.Reflection
					};
				}
				else
				{
					this.Gstruct102_1 = GStruct102.NoPath;
				}
			}
			else
			{
				this.Gstruct102_1 = GStruct102.NoPath;
			}
			this.Bool_0 = false;
			return;
		}
		GClass722.Instance.LogError("[Reflection Final Processing] _batchProcessingResultBuffer not valid! Cannot finalize.", Array.Empty<object>());
		this.Bool_0 = false;
	}

	// Token: 0x06005929 RID: 22825 RVA: 0x001B395D File Offset: 0x001B1B5D
	public void Dispose()
	{
		this.method_8();
	}

	// Token: 0x0600592A RID: 22826 RVA: 0x003EB484 File Offset: 0x003E9684
	public void method_8()
	{
		if (this.Bool_1)
		{
			return;
		}
		this.CompleteCalculationAndWait();
		this.NativeArray_1.DisposeIfCreated<GStruct105>();
		this.NativeArray_2.DisposeIfCreated<SpherecastCommand>();
		this.NativeArray_3.DisposeIfCreated<RaycastHit>();
		this.method_1();
		this.NativeArray_0.DisposeIfCreated<Vector3>();
		this.Bool_1 = true;
	}

	// Token: 0x0600592B RID: 22827 RVA: 0x003EB4E0 File Offset: 0x003E96E0
	public JobHandle UpdateCalculationStep(JobHandle inputDeps = default(JobHandle))
	{
		if (!this.Bool_0)
		{
			return default(JobHandle);
		}
		if (!this.JobHandle_0.IsCompleted)
		{
			return this.JobHandle_0;
		}
		if (this.Int_4 < this.Int_2)
		{
			int int_ = this.Int_4 + 1;
			int minCommandsPerJob = Mathf.Max(1, Mathf.CeilToInt((float)this.Int_3 / 128f));
			JobHandle spherecastBatchHandle = SpherecastCommand.ScheduleBatch(this.NativeArray_10.GetSubArray(0, this.Int_3), this.NativeArray_3.GetSubArray(0, this.Int_3), minCommandsPerJob, this.JobHandle_0);
			JobHandle deps = this.method_4(spherecastBatchHandle);
			this.Int_4 = int_;
			JobHandle jobHandle = this.method_5(this.Int_4, deps);
			this.JobHandle_0 = jobHandle;
			return jobHandle;
		}
		return this.JobHandle_0;
	}

	// Token: 0x0600592C RID: 22828 RVA: 0x001B3965 File Offset: 0x001B1B65
	public void CompleteCalculation()
	{
		this.CompleteCalculationAndWait();
	}

	// Token: 0x04004E61 RID: 20065
	[NonSerialized]
	public const float Float_0 = 0.001f;

	// Token: 0x04004E62 RID: 20066
	[NonSerialized]
	public const float Float_1 = 0.03f;

	// Token: 0x04004E63 RID: 20067
	[NonSerialized]
	public const float Float_2 = 0.05f;

	// Token: 0x04004E64 RID: 20068
	[NonSerialized]
	public const float Float_3 = 0.05f;

	// Token: 0x04004E65 RID: 20069
	[NonSerialized]
	public const int Int_0 = 2048;

	// Token: 0x04004E66 RID: 20070
	[NonSerialized]
	public int Int_1;

	// Token: 0x04004E67 RID: 20071
	[NonSerialized]
	public int Int_2;

	// Token: 0x04004E68 RID: 20072
	[NonSerialized]
	public QueryParameters QueryParameters_0;

	// Token: 0x04004E69 RID: 20073
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004E6A RID: 20074
	[NonSerialized]
	public float Float_5;

	// Token: 0x04004E6B RID: 20075
	[NonSerialized]
	public int Int_3;

	// Token: 0x04004E6C RID: 20076
	[NonSerialized]
	public List<Vector3> List_0;

	// Token: 0x04004E6D RID: 20077
	[NonSerialized]
	public float Float_6;

	// Token: 0x04004E6E RID: 20078
	[NonSerialized]
	public float Float_7;

	// Token: 0x04004E6F RID: 20079
	[NonSerialized]
	public int Int_4;

	// Token: 0x04004E70 RID: 20080
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004E71 RID: 20081
	[NonSerialized]
	public int Int_5 = -1;

	// Token: 0x04004E72 RID: 20082
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004E73 RID: 20083
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04004E74 RID: 20084
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004E75 RID: 20085
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_0;

	// Token: 0x04004E76 RID: 20086
	[NonSerialized]
	public NativeArray<GStruct105> NativeArray_1;

	// Token: 0x04004E77 RID: 20087
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_2;

	// Token: 0x04004E78 RID: 20088
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_3;

	// Token: 0x04004E79 RID: 20089
	[NonSerialized]
	public NativeArray<int2> NativeArray_4;

	// Token: 0x04004E7A RID: 20090
	[NonSerialized]
	public NativeArray<float> NativeArray_5;

	// Token: 0x04004E7B RID: 20091
	[NonSerialized]
	public NativeArray<float> NativeArray_6;

	// Token: 0x04004E7C RID: 20092
	[NonSerialized]
	public NativeArray<byte> NativeArray_7;

	// Token: 0x04004E7D RID: 20093
	[NonSerialized]
	public NativeList<GStruct101> NativeList_0;

	// Token: 0x04004E7E RID: 20094
	[NonSerialized]
	public NativeArray<GStruct104> NativeArray_8;

	// Token: 0x04004E7F RID: 20095
	[NonSerialized]
	public NativeArray<GStruct103> NativeArray_9;

	// Token: 0x04004E80 RID: 20096
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_10;

	// Token: 0x04004E81 RID: 20097
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004E82 RID: 20098
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04004E83 RID: 20099
	[NonSerialized]
	public GStruct102 Gstruct102_0;

	// Token: 0x04004E84 RID: 20100
	[NonSerialized]
	public GStruct102 Gstruct102_1;

	// Token: 0x04004E85 RID: 20101
	[NonSerialized]
	public GStruct104 Gstruct104_0;

	// Token: 0x04004E86 RID: 20102
	[NonSerialized]
	public GStruct104 Gstruct104_1;

	// Token: 0x04004E87 RID: 20103
	[NonSerialized]
	public int Int_6;

	// Token: 0x04004E88 RID: 20104
	[NonSerialized]
	public float Float_8;

	// Token: 0x04004E89 RID: 20105
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x020026B7 RID: 9911
	[BurstCompile]
	public struct Struct213 : IJob
	{
		// Token: 0x06011A68 RID: 72296 RVA: 0x00237B08 File Offset: 0x00235D08
		public void Execute()
		{
			this.pathPointInfos.Clear();
		}

		// Token: 0x0400E1E5 RID: 57829
		public NativeList<GStruct101> pathPointInfos;
	}
}
