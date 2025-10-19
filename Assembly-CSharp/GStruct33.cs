using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020005ED RID: 1517
public struct GStruct33 : IJobParallelFor
{
	// Token: 0x06003143 RID: 12611 RVA: 0x001977E8 File Offset: 0x001959E8
	public int GetExecutionLength()
	{
		return GStruct33.JobParams[this.Index].Count;
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x00335D3C File Offset: 0x00333F3C
	public void Execute(int executeIndex)
	{
		GStruct33.GClass741 pars = GStruct33.JobParams[this.Index];
		this.method_0(pars, executeIndex);
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x00335D60 File Offset: 0x00333F60
	public void method_0(GStruct33.GClass741 pars, int index)
	{
		GStruct30 gstruct = pars.Commands[index];
		GStruct32 gstruct2 = new GStruct32(gstruct.Center, gstruct.Size, gstruct.Orientation);
		int num = 0;
		for (int i = 0; i < pars.Triggers.Length; i++)
		{
			GClass739 gclass = pars.Triggers[i];
			if ((!gclass.IsTrigger || gstruct.QueryTriggerInteraction != QueryTriggerInteraction.Ignore) && (!gclass.IsTrigger || gstruct.QueryTriggerInteraction != QueryTriggerInteraction.UseGlobal || Physics.queriesHitTriggers) && gstruct.Mask == (gstruct.Mask | 1 << gclass.Layer) && (gclass.Obb.Center - gstruct2.Center).magnitude <= (gstruct2.SizeDistance + gclass.Obb.SizeDistance) * 2f && GClass753.Intersects(gstruct2, gclass.Obb))
			{
				pars.Result.Set2D(pars.Count, index, num++, gclass.Id);
			}
		}
	}

	// Token: 0x040026F7 RID: 9975
	public static readonly GStruct33.GClass741[] JobParams = new GStruct33.GClass741[64];

	// Token: 0x040026F8 RID: 9976
	[ReadOnly]
	public int Index;

	// Token: 0x020023B6 RID: 9142
	public class GClass741
	{
		// Token: 0x0400D526 RID: 54566
		public int Count;

		// Token: 0x0400D527 RID: 54567
		public GStruct30[] Commands = Array.Empty<GStruct30>();

		// Token: 0x0400D528 RID: 54568
		public GClass739[] Triggers = Array.Empty<GClass739>();

		// Token: 0x0400D529 RID: 54569
		public int[] Result = Array.Empty<int>();
	}
}
