using System;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000AD2 RID: 2770
public interface GInterface89 : IDisposable
{
	// Token: 0x0600590F RID: 22799
	JobHandle StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float qualityFactor = 1f, JobHandle inputDeps = default(JobHandle));

	// Token: 0x06005910 RID: 22800
	JobHandle UpdateCalculationStep(JobHandle inputDeps = default(JobHandle));

	// Token: 0x06005911 RID: 22801
	void CompleteCalculation();

	// Token: 0x06005912 RID: 22802
	float GetNormalizedPathScore();

	// Token: 0x17000CE5 RID: 3301
	// (get) Token: 0x06005913 RID: 22803
	bool IsCalculationInProgress { get; }

	// Token: 0x17000CE6 RID: 3302
	// (get) Token: 0x06005914 RID: 22804
	JobHandle LastJobHandle { get; }
}
