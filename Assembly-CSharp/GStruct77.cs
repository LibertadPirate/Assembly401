using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

// Token: 0x020009B3 RID: 2483
[BurstCompile]
public struct GStruct77 : IJobParallelForTransform
{
	// Token: 0x06005148 RID: 20808 RVA: 0x001AE366 File Offset: 0x001AC566
	public GStruct77(NativeArray<GStruct76> lights)
	{
		this.NativeArray_0 = lights;
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x003CB0E8 File Offset: 0x003C92E8
	public void Execute(int index, TransformAccess transform)
	{
		GStruct76 value = this.NativeArray_0[index];
		value.WorldPos = transform.position;
		this.NativeArray_0[index] = value;
	}

	// Token: 0x040047DC RID: 18396
	[NonSerialized]
	public NativeArray<GStruct76> NativeArray_0;
}
