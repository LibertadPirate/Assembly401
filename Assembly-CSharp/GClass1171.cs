using System;
using Audio.SpatialSystem.Data;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000AE7 RID: 2791
public class GClass1171 : GInterface89, IDisposable
{
	// Token: 0x0600594D RID: 22861 RVA: 0x001B39FE File Offset: 0x001B1BFE
	public GClass1171(TransmissionSettings settings, QueryParameters queryParams, float maxDistance)
	{
	}

	// Token: 0x17000CF2 RID: 3314
	// (get) Token: 0x0600594E RID: 22862 RVA: 0x001B3A06 File Offset: 0x001B1C06
	public bool IsCalculationInProgress
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CF3 RID: 3315
	// (get) Token: 0x0600594F RID: 22863 RVA: 0x003EC688 File Offset: 0x003EA888
	public JobHandle LastJobHandle
	{
		get
		{
			return default(JobHandle);
		}
	}

	// Token: 0x06005950 RID: 22864 RVA: 0x003EC6A0 File Offset: 0x003EA8A0
	public JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float qualityFactor = 1f, JobHandle inputDeps = default(JobHandle))
	{
		return default(JobHandle);
	}

	// Token: 0x06005951 RID: 22865 RVA: 0x003EC6B8 File Offset: 0x003EA8B8
	public JobHandle UpdateCalculationStep(JobHandle inputDeps = default(JobHandle))
	{
		return default(JobHandle);
	}

	// Token: 0x06005952 RID: 22866 RVA: 0x001B3A09 File Offset: 0x001B1C09
	public void CompleteCalculation()
	{
	}

	// Token: 0x06005953 RID: 22867 RVA: 0x001B3A0B File Offset: 0x001B1C0B
	public float GetNormalizedPathScore()
	{
		return 0f;
	}

	// Token: 0x06005954 RID: 22868 RVA: 0x001B3A12 File Offset: 0x001B1C12
	public void Dispose()
	{
	}
}
