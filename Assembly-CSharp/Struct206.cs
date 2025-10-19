using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

// Token: 0x02000A96 RID: 2710
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
public struct Struct206 : IJob
{
	// Token: 0x060056FA RID: 22266 RVA: 0x003E1EE4 File Offset: 0x003E00E4
	public unsafe void Execute()
	{
		float maxValue = float.MaxValue;
		void* unsafeBufferPointerWithoutChecks = NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<float>(this.LowerCosts);
		void* unsafeBufferPointerWithoutChecks2 = NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<float>(this.LowerDistances);
		UnsafeUtility.MemCpyReplicate(unsafeBufferPointerWithoutChecks, (void*)(&maxValue), 4, this.LowerCosts.Length);
		UnsafeUtility.MemCpyReplicate(unsafeBufferPointerWithoutChecks2, (void*)(&maxValue), 4, this.LowerDistances.Length);
		UnsafeUtility.MemCpyReplicate(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<float>(this.BestCost), (void*)(&maxValue), 4, this.BestCost.Length);
		UnsafeUtility.MemCpyReplicate(NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<float>(this.BestDistance), (void*)(&maxValue), 4, this.BestDistance.Length);
	}

	// Token: 0x04004C93 RID: 19603
	[NativeDisableUnsafePtrRestriction]
	public NativeArray<float> LowerCosts;

	// Token: 0x04004C94 RID: 19604
	[NativeDisableUnsafePtrRestriction]
	public NativeArray<float> LowerDistances;

	// Token: 0x04004C95 RID: 19605
	[NativeDisableParallelForRestriction]
	public NativeArray<float> BestCost;

	// Token: 0x04004C96 RID: 19606
	[NativeDisableParallelForRestriction]
	public NativeArray<float> BestDistance;
}
