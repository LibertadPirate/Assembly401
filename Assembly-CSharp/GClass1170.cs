using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000AE3 RID: 2787
public class GClass1170 : GInterface89, IDisposable
{
	// Token: 0x06005934 RID: 22836 RVA: 0x003EBAC4 File Offset: 0x003E9CC4
	public GClass1170(TransmissionSettings settings, QueryParameters queryParams, float maxDistance)
	{
		this.Bool_2 = settings.useRaycast;
		this.QueryParameters_0 = queryParams;
		this.Float_5 = maxDistance;
		this.Float_2 = settings.absorptionPerUnit;
		this.Float_3 = settings.minEnergyThreshold;
		this.Int_0 = math.max(1, settings.GetRaysCountByQuality());
		this.Float_6 = math.max(0.01f, settings.raysWideningRadius);
		this.Float_7 = math.max(0f, settings.obstacleMinThickness);
		this.Float_8 = math.max(this.Float_7, settings.obstacleMaxThickness);
		this.Float_9 = settings.listenerHeightSamplingOffset;
		this.Float_10 = settings.sourceHeightSamplingOffset;
		this.Int_1 = 2;
		this.Int_2 = 1 + this.Int_0;
		this.Int_3 = this.Int_1 * this.Int_2;
		this.Float_11 = new float[this.Int_2];
		this.Float_12 = new float[this.Int_2];
		this.Float_11[0] = 0f;
		this.Float_12[0] = 0f;
		for (int i = 1; i < this.Int_2; i++)
		{
			float x = (float)(i - 1) / (float)this.Int_0 * 3.1415927f * 2f;
			this.Float_11[i] = math.cos(x);
			this.Float_12[i] = math.sin(x);
		}
		this.NativeArray_5 = new NativeArray<float3>(this.Int_3, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_0 = new NativeArray<SpherecastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_1 = new NativeArray<RaycastHit>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_2 = new NativeArray<SpherecastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_3 = new NativeArray<RaycastHit>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.NativeArray_4 = new NativeArray<GStruct106>(1, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.Bool_1 = true;
		if (this.Bool_2)
		{
			this.NativeArray_6 = new NativeArray<RaycastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			this.NativeArray_7 = new NativeArray<RaycastCommand>(this.Int_3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			this.NativeArray_8 = new NativeArray<RaycastCommand>(this.Int_3 * 2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}
		else
		{
			this.NativeArray_9 = new NativeArray<SpherecastCommand>(this.Int_3 * 2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}
		this.NativeArray_10 = new NativeArray<RaycastHit>(this.Int_3 * 2, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
	}

	// Token: 0x17000CEB RID: 3307
	// (get) Token: 0x06005935 RID: 22837 RVA: 0x001B399B File Offset: 0x001B1B9B
	public JobHandle LastJobHandle
	{
		get
		{
			return this.JobHandle_0;
		}
	}

	// Token: 0x17000CEC RID: 3308
	// (get) Token: 0x06005936 RID: 22838 RVA: 0x001B39A3 File Offset: 0x001B1BA3
	// (set) Token: 0x06005937 RID: 22839 RVA: 0x001B39AB File Offset: 0x001B1BAB
	public bool CheckHeight { get; set; } = true;

	// Token: 0x17000CED RID: 3309
	// (get) Token: 0x06005938 RID: 22840 RVA: 0x001B39B4 File Offset: 0x001B1BB4
	public bool IsCalculationInProgress
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x06005939 RID: 22841 RVA: 0x003EBD0C File Offset: 0x003E9F0C
	public JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float qualityFactor = 1f, JobHandle inputDeps = default(JobHandle))
	{
		if (!this.Bool_1)
		{
			this.Bool_0 = false;
			this.EcalculationStep_0 = GClass1170.ECalculationStep.Idle;
			return inputDeps;
		}
		this.Vector3_0 = listenerPosition;
		this.Vector3_1 = sourcePosition;
		this.Float_4 = Mathf.Min(maxDistance, this.Float_5);
		float3 @float = listenerPosition;
		float3 float2 = sourcePosition;
		if (Class805.ComputeDistanceSq(@float, float2) > this.Float_4 * this.Float_4)
		{
			if (this.NativeArray_4.IsCreated)
			{
				this.NativeArray_4[0] = GStruct106.NoPath;
			}
			this.Bool_0 = false;
			this.EcalculationStep_0 = GClass1170.ECalculationStep.Idle;
			return inputDeps;
		}
		float3 float3 = Class805.ComputeMainDirection(@float, float2, 1E-06f);
		if (math.length(float3) < 1E-06f)
		{
			if (this.NativeArray_4.IsCreated)
			{
				this.NativeArray_4[0] = GStruct106.ClearPath;
			}
			this.Bool_0 = false;
			this.EcalculationStep_0 = GClass1170.ECalculationStep.Idle;
			return inputDeps;
		}
		float3 forwardXZ;
		float3 rightXZ;
		Class805.ComputeHorizontalAxes(float3, 1E-06f, out forwardXZ, out rightXZ);
		this.method_0(@float, float2, forwardXZ, rightXZ);
		int num = Mathf.RoundToInt((float)this.Int_0 * qualityFactor);
		int num2 = 1 + num;
		int num3 = this.CheckHeight ? this.Int_1 : 1;
		this.Int_4 = num2 * num3;
		int int_ = this.Int_4;
		if (this.Bool_2)
		{
			for (int i = 0; i < int_; i++)
			{
				this.NativeArray_8[i] = this.NativeArray_6[i];
				this.NativeArray_8[i + int_] = this.NativeArray_7[i];
			}
			this.JobHandle_0 = RaycastCommand.ScheduleBatch(this.NativeArray_8, this.NativeArray_10, int_ * 2, inputDeps);
		}
		else
		{
			for (int j = 0; j < int_; j++)
			{
				this.NativeArray_9[j] = this.NativeArray_0[j];
				this.NativeArray_9[j + int_] = this.NativeArray_2[j];
			}
			this.JobHandle_0 = SpherecastCommand.ScheduleBatch(this.NativeArray_9, this.NativeArray_10, int_ * 2, inputDeps);
		}
		this.Bool_0 = true;
		this.EcalculationStep_0 = GClass1170.ECalculationStep.CastsScheduled;
		return this.JobHandle_0;
	}

	// Token: 0x0600593A RID: 22842 RVA: 0x003EBF30 File Offset: 0x003EA130
	public void method_0(float3 listenerPosF3, float3 sourcePosF3, float3 forwardXZ, float3 rightXZ)
	{
		int num = this.CheckHeight ? this.Int_1 : 1;
		for (int i = 0; i < num; i++)
		{
			float height = (i == 0) ? 0f : this.Float_9;
			float height2 = (i == 0) ? 0f : this.Float_10;
			for (int j = 0; j < this.Int_2; j++)
			{
				int index = i * this.Int_2 + j;
				float rhs = this.Float_11[j];
				float rhs2 = this.Float_12[j];
				float3 rhs3 = (rightXZ * rhs + forwardXZ * rhs2) * this.Float_6;
				float3 @float = Class805.ApplyHeightOffset(listenerPosF3, height) + rhs3;
				float3 float2 = Class805.ApplyHeightOffset(sourcePosF3, height2) + rhs3;
				this.NativeArray_5[index] = @float;
				float3 lhs = float2 - @float;
				float distSq = Class805.ComputeDistanceSq(@float, float2);
				if (!Class805.IsValidCastDistance(distSq, 0.05f, this.Float_4))
				{
					if (this.Bool_2)
					{
						this.NativeArray_6[index] = default(RaycastCommand);
						this.NativeArray_7[index] = default(RaycastCommand);
					}
					else
					{
						this.NativeArray_0[index] = default(SpherecastCommand);
						this.NativeArray_2[index] = default(SpherecastCommand);
					}
				}
				else
				{
					float num2 = Class805.ComputeCastDistance(distSq);
					float3 float3 = lhs / num2;
					if (this.Bool_2)
					{
						this.NativeArray_6[index] = new RaycastCommand(@float, float3, this.QueryParameters_0, num2);
						this.NativeArray_7[index] = new RaycastCommand(float2, -float3, this.QueryParameters_0, num2);
					}
					else
					{
						this.NativeArray_0[index] = new SpherecastCommand(@float, 0.05f, float3, this.QueryParameters_0, num2);
						this.NativeArray_2[index] = new SpherecastCommand(float2, 0.05f, -float3, this.QueryParameters_0, num2);
					}
				}
			}
		}
	}

	// Token: 0x0600593B RID: 22843 RVA: 0x003EC180 File Offset: 0x003EA380
	public JobHandle UpdateCalculationStep(JobHandle inputDeps = default(JobHandle))
	{
		if (this.Bool_0 && this.Bool_1)
		{
			JobHandle dependsOn = JobHandle.CombineDependencies(inputDeps, this.JobHandle_0);
			JobHandle result = default(JobHandle);
			switch (this.EcalculationStep_0)
			{
			default:
				result = default(JobHandle);
				break;
			case GClass1170.ECalculationStep.CastsScheduled:
			{
				NativeArray<RaycastHit> subArray = this.NativeArray_10.GetSubArray(0, this.Int_4);
				NativeArray<RaycastHit> subArray2 = this.NativeArray_10.GetSubArray(this.Int_4, this.Int_4);
				Struct215 jobData = new Struct215
				{
					listenerToSourceHits = subArray,
					sourceToListenerHits = subArray2,
					rayStartPoints = this.NativeArray_5,
					ListenerPosition = this.Vector3_0,
					sourcePosition = this.Vector3_1,
					absorptionPerUnit = this.Float_2,
					minEnergyThreshold = this.Float_3,
					minThicknessThreshold = this.Float_7,
					maxThicknessThreshold = this.Float_8,
					maxDistance = this.Float_4,
					totalRayCount = this.Int_4,
					aggregatedResultBuffer = this.NativeArray_4
				};
				this.JobHandle_0 = jobData.Schedule(dependsOn);
				this.EcalculationStep_0 = GClass1170.ECalculationStep.Complete;
				result = this.JobHandle_0;
				break;
			}
			case GClass1170.ECalculationStep.Complete:
				result = this.JobHandle_0;
				break;
			}
			return result;
		}
		return inputDeps;
	}

	// Token: 0x0600593C RID: 22844 RVA: 0x003EC2DC File Offset: 0x003EA4DC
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
		this.EcalculationStep_0 = GClass1170.ECalculationStep.Idle;
		this.JobHandle_0 = default(JobHandle);
	}

	// Token: 0x0600593D RID: 22845 RVA: 0x003EC330 File Offset: 0x003EA530
	public GStruct106 GetResult()
	{
		if (!this.Bool_1)
		{
			return GStruct106.NoPath;
		}
		if (this.NativeArray_4.IsCreated && this.NativeArray_4.Length > 0)
		{
			return this.NativeArray_4[0];
		}
		GClass722.Instance.LogError("TransmissionCalculator result buffer is not valid!", Array.Empty<object>());
		return GStruct106.NoPath;
	}

	// Token: 0x0600593E RID: 22846 RVA: 0x003EC38C File Offset: 0x003EA58C
	public float GetNormalizedPathScore()
	{
		if (!this.Bool_1)
		{
			return 1f;
		}
		GStruct106 result = this.GetResult();
		return 1f - Mathf.Clamp01(result.RemainingEnergy);
	}

	// Token: 0x0600593F RID: 22847 RVA: 0x001B39BC File Offset: 0x001B1BBC
	public void Dispose()
	{
		this.method_1();
	}

	// Token: 0x06005940 RID: 22848 RVA: 0x003EC3C0 File Offset: 0x003EA5C0
	public void method_1()
	{
		if (!this.JobHandle_0.Equals(default(JobHandle)))
		{
			this.JobHandle_0.Complete();
		}
		this.NativeArray_0.DisposeIfCreated<SpherecastCommand>();
		this.NativeArray_1.DisposeIfCreated<RaycastHit>();
		this.NativeArray_2.DisposeIfCreated<SpherecastCommand>();
		this.NativeArray_3.DisposeIfCreated<RaycastHit>();
		if (this.Bool_2)
		{
			this.NativeArray_6.DisposeIfCreated<RaycastCommand>();
			this.NativeArray_7.DisposeIfCreated<RaycastCommand>();
			this.NativeArray_8.DisposeIfCreated<RaycastCommand>();
		}
		else
		{
			this.NativeArray_9.DisposeIfCreated<SpherecastCommand>();
		}
		this.NativeArray_4.DisposeIfCreated<GStruct106>();
		this.NativeArray_5.DisposeIfCreated<float3>();
		this.NativeArray_10.DisposeIfCreated<RaycastHit>();
		this.Bool_1 = false;
	}

	// Token: 0x06005941 RID: 22849 RVA: 0x001B39C4 File Offset: 0x001B1BC4
	public void CompleteCalculation()
	{
		this.CompleteCurrentCalculation();
	}

	// Token: 0x04004EC8 RID: 20168
	[NonSerialized]
	public const float Float_0 = 0.05f;

	// Token: 0x04004EC9 RID: 20169
	[NonSerialized]
	public const float Float_1 = 1E-06f;

	// Token: 0x04004ECA RID: 20170
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004ECB RID: 20171
	[NonSerialized]
	public float Float_3;

	// Token: 0x04004ECC RID: 20172
	[NonSerialized]
	public QueryParameters QueryParameters_0;

	// Token: 0x04004ECD RID: 20173
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004ECE RID: 20174
	[NonSerialized]
	public float Float_5;

	// Token: 0x04004ECF RID: 20175
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004ED0 RID: 20176
	[NonSerialized]
	public float Float_6;

	// Token: 0x04004ED1 RID: 20177
	[NonSerialized]
	public float Float_7;

	// Token: 0x04004ED2 RID: 20178
	[NonSerialized]
	public float Float_8;

	// Token: 0x04004ED3 RID: 20179
	[NonSerialized]
	public float Float_9;

	// Token: 0x04004ED4 RID: 20180
	[NonSerialized]
	public float Float_10;

	// Token: 0x04004ED5 RID: 20181
	[NonSerialized]
	public int Int_1;

	// Token: 0x04004ED6 RID: 20182
	[NonSerialized]
	public int Int_2;

	// Token: 0x04004ED7 RID: 20183
	[NonSerialized]
	public int Int_3;

	// Token: 0x04004ED8 RID: 20184
	[NonSerialized]
	public float[] Float_11;

	// Token: 0x04004ED9 RID: 20185
	[NonSerialized]
	public float[] Float_12;

	// Token: 0x04004EDA RID: 20186
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04004EDB RID: 20187
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004EDC RID: 20188
	[NonSerialized]
	public GClass1170.ECalculationStep EcalculationStep_0;

	// Token: 0x04004EDD RID: 20189
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_0;

	// Token: 0x04004EDE RID: 20190
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_1;

	// Token: 0x04004EDF RID: 20191
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_2;

	// Token: 0x04004EE0 RID: 20192
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_3;

	// Token: 0x04004EE1 RID: 20193
	[NonSerialized]
	public NativeArray<GStruct106> NativeArray_4;

	// Token: 0x04004EE2 RID: 20194
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004EE3 RID: 20195
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004EE4 RID: 20196
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04004EE5 RID: 20197
	[NonSerialized]
	public NativeArray<float3> NativeArray_5;

	// Token: 0x04004EE6 RID: 20198
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004EE7 RID: 20199
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_6;

	// Token: 0x04004EE8 RID: 20200
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_7;

	// Token: 0x04004EE9 RID: 20201
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_8;

	// Token: 0x04004EEA RID: 20202
	[NonSerialized]
	public NativeArray<SpherecastCommand> NativeArray_9;

	// Token: 0x04004EEB RID: 20203
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_10;

	// Token: 0x04004EEC RID: 20204
	[NonSerialized]
	public int Int_4;

	// Token: 0x04004EED RID: 20205
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x020026B8 RID: 9912
	public enum ECalculationStep : byte
	{
		// Token: 0x0400E1E7 RID: 57831
		Idle,
		// Token: 0x0400E1E8 RID: 57832
		CastsScheduled,
		// Token: 0x0400E1E9 RID: 57833
		Complete
	}
}
