using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000A8D RID: 2701
public class GClass1136
{
	// Token: 0x17000C77 RID: 3191
	// (get) Token: 0x060056C9 RID: 22217 RVA: 0x001B22B0 File Offset: 0x001B04B0
	public Dictionary<int, RaycastHit[]> HitsData { get; } = new Dictionary<int, RaycastHit[]>();

	// Token: 0x17000C78 RID: 3192
	// (get) Token: 0x060056CA RID: 22218 RVA: 0x001B22B8 File Offset: 0x001B04B8
	public bool IsCompleted
	{
		get
		{
			return this.JobHandle_0.IsCompleted && this.Bool_0;
		}
	}

	// Token: 0x060056CB RID: 22219 RVA: 0x003E0748 File Offset: 0x003DE948
	public GClass1136(int maxBufferSize, int maxHits = 1, QueryParameters queryParameters = default(QueryParameters))
	{
		this.Bool_0 = true;
		this.Int_0 = maxBufferSize;
		this.Int_1 = maxHits;
		this.QueryParameters_0 = queryParameters;
		this.NativeArray_0 = new NativeArray<RaycastCommand>(maxBufferSize, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_1 = new NativeArray<RaycastHit>(maxBufferSize * maxHits, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.Bool_1 = (maxHits > 1);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.HitsData[i] = new RaycastHit[this.Int_1];
		}
	}

	// Token: 0x060056CC RID: 22220 RVA: 0x001B22CF File Offset: 0x001B04CF
	public void AddRaycastCommand(Vector3 startPoint, Vector3 direction, float distance, int index)
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.NativeArray_0[index] = new RaycastCommand(startPoint, direction, this.QueryParameters_0, distance);
	}

	// Token: 0x060056CD RID: 22221 RVA: 0x003E07D4 File Offset: 0x003DE9D4
	public void Execute()
	{
		if (!this.NativeArray_0.IsCreated || !this.NativeArray_1.IsCreated)
		{
			Debug.LogError("can't schedule");
			return;
		}
		this.Bool_0 = false;
		if (this.Bool_1)
		{
			this.Gstruct82_0 = new GStruct82(this.NativeArray_0, this.NativeArray_1, this.Int_1, 0.05f);
			this.JobHandle_0 = this.Gstruct82_0.Schedule(this.JobHandle_0);
			return;
		}
		this.JobHandle_0 = RaycastCommand.ScheduleBatch(this.NativeArray_0, this.NativeArray_1, 1, this.JobHandle_0);
	}

	// Token: 0x060056CE RID: 22222 RVA: 0x003E0870 File Offset: 0x003DEA70
	public void StoreResults()
	{
		this.JobHandle_0.Complete();
		this.Gstruct82_0.Dispose();
		if (!this.NativeArray_1.IsCreated)
		{
			return;
		}
		for (int i = 0; i < this.Int_0; i++)
		{
			for (int j = 0; j < this.Int_1; j++)
			{
				RaycastHit raycastHit = this.NativeArray_1[i * this.Int_1 + j];
				this.HitsData[i][j] = raycastHit;
				this.NativeArray_1[i * this.Int_1 + j] = default(RaycastHit);
			}
		}
		this.Bool_0 = true;
	}

	// Token: 0x060056CF RID: 22223 RVA: 0x003E0914 File Offset: 0x003DEB14
	public void Dispose()
	{
		this.JobHandle_0.Complete();
		if (this.NativeArray_1.IsCreated && this.NativeArray_0.IsCreated)
		{
			this.NativeArray_1.Dispose();
			this.NativeArray_0.Dispose();
			this.Gstruct82_0.Dispose();
			this.Bool_0 = true;
			return;
		}
	}

	// Token: 0x060056D0 RID: 22224 RVA: 0x001B22F5 File Offset: 0x001B04F5
	public void ClearHitData()
	{
		this.HitsData.Clear();
	}

	// Token: 0x060056D1 RID: 22225 RVA: 0x003E0970 File Offset: 0x003DEB70
	public ~GClass1136()
	{
		this.ClearHitData();
		this.Dispose();
	}

	// Token: 0x04004C56 RID: 19542
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004C57 RID: 19543
	[NonSerialized]
	public int Int_1;

	// Token: 0x04004C58 RID: 19544
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_0;

	// Token: 0x04004C59 RID: 19545
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_1;

	// Token: 0x04004C5A RID: 19546
	[NonSerialized]
	public GStruct82 Gstruct82_0;

	// Token: 0x04004C5B RID: 19547
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04004C5C RID: 19548
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<int, RaycastHit[]> Dictionary_0;

	// Token: 0x04004C5D RID: 19549
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004C5E RID: 19550
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004C5F RID: 19551
	[NonSerialized]
	public QueryParameters QueryParameters_0;
}
