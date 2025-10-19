using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020009CB RID: 2507
public struct GStruct82
{
	// Token: 0x17000BF5 RID: 3061
	// (get) Token: 0x06005222 RID: 21026 RVA: 0x001AECC4 File Offset: 0x001ACEC4
	// (set) Token: 0x06005223 RID: 21027 RVA: 0x001AECCC File Offset: 0x001ACECC
	public int MaxHits { readonly get; set; }

	// Token: 0x06005224 RID: 21028 RVA: 0x003D2EC0 File Offset: 0x003D10C0
	public GStruct82(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int maxHits, float minStep = 0.0001f)
	{
		if (maxHits <= 0)
		{
			throw new ArgumentException("maxHits should be greater than zero");
		}
		if (results.Length < commands.Length * maxHits)
		{
			throw new ArgumentException("Results array length does not match maxHits count");
		}
		if (minStep < 0f)
		{
			throw new ArgumentException("minStep should be more or equal to zero");
		}
		if (maxHits <= 1)
		{
			Debug.LogWarning("Using RaycastAllCommand with maxHits = 1 will cause unnecessary overhead comparing to RaycastCommand, please use that instead");
		}
		this.NativeArray_0 = results;
		this.MaxHits = maxHits;
		this.MINStep = minStep;
		this.NativeArray_1 = new NativeArray<RaycastHit>[maxHits];
		for (int i = 0; i < maxHits; i++)
		{
			this.NativeArray_1[i] = new NativeArray<RaycastHit>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		}
		this.NativeArray_2 = new NativeArray<RaycastCommand>[maxHits];
		this.NativeArray_2[0] = commands;
		for (int j = 1; j < maxHits; j++)
		{
			this.NativeArray_2[j] = new NativeArray<RaycastCommand>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		}
	}

	// Token: 0x06005225 RID: 21029 RVA: 0x003D2FA4 File Offset: 0x003D11A4
	public JobHandle Schedule(JobHandle dependency)
	{
		for (int i = 0; i < this.MaxHits; i++)
		{
			dependency = RaycastCommand.ScheduleBatch(this.NativeArray_2[i], this.NativeArray_1[i], 16, dependency);
			if (i < this.MaxHits - 1)
			{
				dependency = new GStruct82.Struct180
				{
					PreviousCommands = this.NativeArray_2[i],
					RaycastHits = this.NativeArray_1[i],
					RaycastCommands = this.NativeArray_2[i + 1],
					MINStep = this.MINStep
				}.Schedule(this.NativeArray_2[i].Length, 32, dependency);
			}
			dependency = new GStruct82.Struct181
			{
				MAXHits = this.MaxHits,
				SemiResults = this.NativeArray_1[i],
				Offset = i,
				Results = this.NativeArray_0
			}.Schedule(dependency);
		}
		dependency = new GStruct82.Struct182
		{
			RaycastHits = this.NativeArray_0,
			MAXHits = this.MaxHits,
			RaycastCommands = this.NativeArray_2[0]
		}.Schedule(dependency);
		return dependency;
	}

	// Token: 0x06005226 RID: 21030 RVA: 0x003D30F0 File Offset: 0x003D12F0
	public void Dispose()
	{
		for (int i = 0; i < this.MaxHits; i++)
		{
			this.NativeArray_1[i].Dispose();
		}
		for (int j = 1; j < this.MaxHits; j++)
		{
			this.NativeArray_2[j].Dispose();
		}
		this.MaxHits = 0;
	}

	// Token: 0x0400488C RID: 18572
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_0;

	// Token: 0x0400488D RID: 18573
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400488E RID: 18574
	public readonly float MINStep;

	// Token: 0x0400488F RID: 18575
	[NonSerialized]
	public NativeArray<RaycastHit>[] NativeArray_1;

	// Token: 0x04004890 RID: 18576
	[NonSerialized]
	public NativeArray<RaycastCommand>[] NativeArray_2;

	// Token: 0x0200261A RID: 9754
	public struct Struct180 : IJobParallelFor
	{
		// Token: 0x060118B3 RID: 71859 RVA: 0x0066763C File Offset: 0x0066583C
		public void Execute(int index)
		{
			RaycastHit raycastHit = this.RaycastHits[index];
			if (raycastHit.point != default(Vector3))
			{
				RaycastCommand raycastCommand = this.PreviousCommands[index];
				Vector3 vector = raycastHit.point + raycastCommand.direction.normalized * this.MINStep;
				float distance = raycastCommand.distance - (vector - raycastCommand.from).magnitude;
				this.RaycastCommands[index] = new RaycastCommand(vector, raycastCommand.direction, distance, raycastCommand.layerMask, 1);
				return;
			}
			this.RaycastCommands[index] = default(RaycastCommand);
		}

		// Token: 0x0400DF6C RID: 57196
		[ReadOnly]
		public NativeArray<RaycastCommand> PreviousCommands;

		// Token: 0x0400DF6D RID: 57197
		[ReadOnly]
		public NativeArray<RaycastHit> RaycastHits;

		// Token: 0x0400DF6E RID: 57198
		[WriteOnly]
		public NativeArray<RaycastCommand> RaycastCommands;

		// Token: 0x0400DF6F RID: 57199
		[ReadOnly]
		public float MINStep;
	}

	// Token: 0x0200261B RID: 9755
	public struct Struct181 : IJob
	{
		// Token: 0x060118B4 RID: 71860 RVA: 0x006676FC File Offset: 0x006658FC
		public void Execute()
		{
			int num = this.Results.Length / this.MAXHits;
			for (int i = 0; i < num; i++)
			{
				this.Results[i * this.MAXHits + this.Offset] = this.SemiResults[i];
			}
		}

		// Token: 0x0400DF70 RID: 57200
		public int MAXHits;

		// Token: 0x0400DF71 RID: 57201
		public int Offset;

		// Token: 0x0400DF72 RID: 57202
		[ReadOnly]
		public NativeArray<RaycastHit> SemiResults;

		// Token: 0x0400DF73 RID: 57203
		[WriteOnly]
		public NativeArray<RaycastHit> Results;
	}

	// Token: 0x0200261C RID: 9756
	public struct Struct182 : IJob
	{
		// Token: 0x060118B5 RID: 71861 RVA: 0x00667750 File Offset: 0x00665950
		public void Execute()
		{
			int num = this.RaycastHits.Length / this.MAXHits;
			for (int i = 1; i < num; i++)
			{
				for (int j = i * this.MAXHits; j < (i + 1) * this.MAXHits; j++)
				{
					RaycastHit value = this.RaycastHits[j];
					if (value.point == default(Vector3))
					{
						break;
					}
					float magnitude = (this.RaycastCommands[i].from - value.point).magnitude;
					value.distance = magnitude;
					this.RaycastHits[j] = value;
				}
			}
		}

		// Token: 0x0400DF74 RID: 57204
		public int MAXHits;

		// Token: 0x0400DF75 RID: 57205
		public NativeArray<RaycastCommand> RaycastCommands;

		// Token: 0x0400DF76 RID: 57206
		public NativeArray<RaycastHit> RaycastHits;
	}
}
