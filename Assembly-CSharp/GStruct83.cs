using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020009CC RID: 2508
public struct GStruct83
{
	// Token: 0x17000BF6 RID: 3062
	// (get) Token: 0x06005227 RID: 21031 RVA: 0x001AECD5 File Offset: 0x001ACED5
	public int MaxHits
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06005228 RID: 21032 RVA: 0x003D3148 File Offset: 0x003D1348
	public GStruct83(NativeArray<SpherecastCommand> commands, NativeArray<RaycastHit> results, int maxHits)
	{
		if (maxHits <= 0)
		{
			throw new ArgumentException("maxHits should be greater than zero");
		}
		if (results.Length < commands.Length * maxHits)
		{
			throw new ArgumentException("Results array length does not match maxHits count");
		}
		if (maxHits <= 1)
		{
			Debug.LogWarning("Using SpherecastAllCommand with maxHits = 1 will cause unnecessary overhead comparing to SpherecastCommand, please use that instead");
		}
		this.NativeArray_0 = results;
		this.Int_0 = maxHits;
		this.NativeArray_1 = new NativeArray<RaycastHit>[maxHits];
		for (int i = 0; i < maxHits; i++)
		{
			this.NativeArray_1[i] = new NativeArray<RaycastHit>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		}
		this.NativeArray_2 = new NativeArray<SpherecastCommand>[maxHits];
		this.NativeArray_2[0] = commands;
		for (int j = 1; j < maxHits; j++)
		{
			this.NativeArray_2[j] = new NativeArray<SpherecastCommand>(commands.Length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		}
	}

	// Token: 0x06005229 RID: 21033 RVA: 0x003D3210 File Offset: 0x003D1410
	public JobHandle Schedule(JobHandle dependency)
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			dependency = SpherecastCommand.ScheduleBatch(this.NativeArray_2[i], this.NativeArray_1[i], 16, dependency);
			if (i < this.Int_0 - 1)
			{
				dependency = new GStruct83.Struct183
				{
					previousCommands = this.NativeArray_2[i],
					spherecastHits = this.NativeArray_1[i],
					spherecastCommands = this.NativeArray_2[i + 1]
				}.Schedule(this.NativeArray_2[i].Length, 32, dependency);
			}
			dependency = new GStruct83.Struct184
			{
				maxHits = this.Int_0,
				semiResults = this.NativeArray_1[i],
				offset = i,
				results = this.NativeArray_0
			}.Schedule(dependency);
		}
		dependency = new GStruct83.Struct185
		{
			spherecastHits = this.NativeArray_0,
			maxHits = this.Int_0,
			spherecastCommands = this.NativeArray_2[0]
		}.Schedule(dependency);
		return dependency;
	}

	// Token: 0x0600522A RID: 21034 RVA: 0x003D3350 File Offset: 0x003D1550
	public void Dispose()
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			this.NativeArray_1[i].Dispose();
		}
		for (int j = 1; j < this.Int_0; j++)
		{
			this.NativeArray_2[j].Dispose();
		}
		this.Int_0 = 0;
	}

	// Token: 0x04004891 RID: 18577
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_0;

	// Token: 0x04004892 RID: 18578
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004893 RID: 18579
	[NonSerialized]
	public NativeArray<RaycastHit>[] NativeArray_1;

	// Token: 0x04004894 RID: 18580
	[NonSerialized]
	public NativeArray<SpherecastCommand>[] NativeArray_2;

	// Token: 0x0200261D RID: 9757
	public struct Struct183 : IJobParallelFor
	{
		// Token: 0x060118B6 RID: 71862 RVA: 0x00667808 File Offset: 0x00665A08
		public void Execute(int index)
		{
			RaycastHit raycastHit = this.spherecastHits[index];
			if (raycastHit.point != default(Vector3))
			{
				SpherecastCommand spherecastCommand = this.previousCommands[index];
				Vector3 point = raycastHit.point;
				float distance = spherecastCommand.distance - (point - spherecastCommand.origin).magnitude;
				this.spherecastCommands[index] = new SpherecastCommand(point, spherecastCommand.radius, spherecastCommand.direction, distance, spherecastCommand.layerMask);
				return;
			}
			this.spherecastCommands[index] = default(SpherecastCommand);
		}

		// Token: 0x0400DF77 RID: 57207
		[ReadOnly]
		public NativeArray<SpherecastCommand> previousCommands;

		// Token: 0x0400DF78 RID: 57208
		[ReadOnly]
		public NativeArray<RaycastHit> spherecastHits;

		// Token: 0x0400DF79 RID: 57209
		[WriteOnly]
		public NativeArray<SpherecastCommand> spherecastCommands;
	}

	// Token: 0x0200261E RID: 9758
	public struct Struct184 : IJob
	{
		// Token: 0x060118B7 RID: 71863 RVA: 0x006678B0 File Offset: 0x00665AB0
		public void Execute()
		{
			int num = this.results.Length / this.maxHits;
			for (int i = 0; i < num; i++)
			{
				this.results[i * this.maxHits + this.offset] = this.semiResults[i];
			}
		}

		// Token: 0x0400DF7A RID: 57210
		public int maxHits;

		// Token: 0x0400DF7B RID: 57211
		public int offset;

		// Token: 0x0400DF7C RID: 57212
		[ReadOnly]
		public NativeArray<RaycastHit> semiResults;

		// Token: 0x0400DF7D RID: 57213
		[WriteOnly]
		public NativeArray<RaycastHit> results;
	}

	// Token: 0x0200261F RID: 9759
	public struct Struct185 : IJob
	{
		// Token: 0x060118B8 RID: 71864 RVA: 0x00667904 File Offset: 0x00665B04
		public void Execute()
		{
			int num = this.spherecastHits.Length / this.maxHits;
			for (int i = 1; i < num; i++)
			{
				for (int j = i * this.maxHits; j < (i + 1) * this.maxHits; j++)
				{
					RaycastHit value = this.spherecastHits[j];
					if (value.point == default(Vector3))
					{
						break;
					}
					SpherecastCommand spherecastCommand = this.spherecastCommands[i];
					float distance = (spherecastCommand.origin - value.point).magnitude - spherecastCommand.radius;
					value.distance = distance;
					this.spherecastHits[j] = value;
				}
			}
		}

		// Token: 0x0400DF7E RID: 57214
		public int maxHits;

		// Token: 0x0400DF7F RID: 57215
		public NativeArray<SpherecastCommand> spherecastCommands;

		// Token: 0x0400DF80 RID: 57216
		public NativeArray<RaycastHit> spherecastHits;
	}
}
