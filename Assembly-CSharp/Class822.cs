using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B83 RID: 2947
public class Class822
{
	// Token: 0x17000D4A RID: 3402
	// (get) Token: 0x06005C53 RID: 23635 RVA: 0x001B5E24 File Offset: 0x001B4024
	// (set) Token: 0x06005C54 RID: 23636 RVA: 0x001B5E2C File Offset: 0x001B402C
	public bool Disposed { get; set; }

	// Token: 0x06005C55 RID: 23637 RVA: 0x003F304C File Offset: 0x003F124C
	public Class822(Vector3[] points, Vector3[] lineStarts, Vector3[] lineEnds, NativeArray<Struct225> result, int resolution, float calculationRadius)
	{
		this.NativeArray_0 = new NativeArray<Vector3>(points, Allocator.Persistent);
		this.NativeArray_1 = new NativeArray<Vector3>(lineStarts, Allocator.Persistent);
		this.NativeArray_2 = new NativeArray<Vector3>(lineEnds, Allocator.Persistent);
		this.NativeArray_8 = result;
		this.Int_0 = resolution;
		this.Float_0 = calculationRadius;
		this.NativeArray_3 = new NativeArray<Vector3>(this.Int_0, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_4 = new NativeArray<double>(this.Int_0, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_5 = new NativeArray<Vector3>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_6 = new NativeArray<double>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_7 = new NativeArray<bool>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_9 = new NativeArray<int>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.Int_1 = Mathf.Min(resolution, 128);
		this.Disposed = false;
	}

	// Token: 0x06005C56 RID: 23638 RVA: 0x003F3118 File Offset: 0x003F1318
	public JobHandle Schedule(JobHandle dependency, Vector3 listenerPos)
	{
		dependency = new Struct227
		{
			listenerPos = listenerPos,
			lineStarts = this.NativeArray_1,
			lineEnds = this.NativeArray_2,
			calculatedClosestPoints = this.NativeArray_3,
			calculatedSqrDistances = this.NativeArray_4
		}.Schedule(this.Int_0, this.Int_1, dependency);
		dependency = new Struct228
		{
			lineStarts = this.NativeArray_1,
			lineEnds = this.NativeArray_2,
			listenerPos = listenerPos,
			calculationRadius = this.Float_0,
			calculatedSqrDistances = this.NativeArray_4,
			totalDirection = this.NativeArray_5,
			totalWeight = this.NativeArray_6,
			withinRange = this.NativeArray_7
		}.Schedule(this.Int_0, this.Int_1, dependency);
		dependency = new Struct226
		{
			targetPoint = listenerPos,
			points = this.NativeArray_0,
			crossingNumber = this.NativeArray_9
		}.Schedule(this.Int_0, this.Int_1, dependency);
		dependency = new Struct229
		{
			calculatedClosestPoints = this.NativeArray_3,
			calculatedSqrDistances = this.NativeArray_4,
			totalDirection = this.NativeArray_5,
			totalWeight = this.NativeArray_6,
			calculationRadius = this.Float_0,
			result = this.NativeArray_8,
			withinRange = this.NativeArray_7,
			crossingNumber = this.NativeArray_9
		}.Schedule(dependency);
		dependency = new Struct230
		{
			calculatedClosestPoints = this.NativeArray_3,
			calculatedSqrDistances = this.NativeArray_4,
			totalDirection = this.NativeArray_5,
			totalWeight = this.NativeArray_6,
			withinRange = this.NativeArray_7,
			crossingNumber = this.NativeArray_9
		}.Schedule(this.Int_0, this.Int_1, dependency);
		return dependency;
	}

	// Token: 0x06005C57 RID: 23639 RVA: 0x003F3330 File Offset: 0x003F1530
	public void Dispose()
	{
		if (this.Disposed)
		{
			return;
		}
		if (!this.NativeArray_0.IsCreated)
		{
			return;
		}
		this.NativeArray_0.Dispose();
		this.NativeArray_1.Dispose();
		this.NativeArray_2.Dispose();
		this.NativeArray_3.Dispose();
		this.NativeArray_4.Dispose();
		this.NativeArray_5.Dispose();
		this.NativeArray_6.Dispose();
		this.NativeArray_7.Dispose();
		this.NativeArray_9.Dispose();
		this.Disposed = true;
	}

	// Token: 0x040051B9 RID: 20921
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_0;

	// Token: 0x040051BA RID: 20922
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_1;

	// Token: 0x040051BB RID: 20923
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_2;

	// Token: 0x040051BC RID: 20924
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_3;

	// Token: 0x040051BD RID: 20925
	[NonSerialized]
	public NativeArray<double> NativeArray_4;

	// Token: 0x040051BE RID: 20926
	[NonSerialized]
	public NativeArray<Vector3> NativeArray_5;

	// Token: 0x040051BF RID: 20927
	[NonSerialized]
	public NativeArray<double> NativeArray_6;

	// Token: 0x040051C0 RID: 20928
	[NonSerialized]
	public NativeArray<bool> NativeArray_7;

	// Token: 0x040051C1 RID: 20929
	[NonSerialized]
	public NativeArray<Struct225> NativeArray_8;

	// Token: 0x040051C2 RID: 20930
	[NonSerialized]
	public NativeArray<int> NativeArray_9;

	// Token: 0x040051C3 RID: 20931
	[NonSerialized]
	public int Int_0;

	// Token: 0x040051C4 RID: 20932
	[NonSerialized]
	public float Float_0;

	// Token: 0x040051C5 RID: 20933
	[NonSerialized]
	public int Int_1;

	// Token: 0x040051C6 RID: 20934
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
