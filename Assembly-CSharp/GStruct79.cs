using System;
using MultiFlare;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x020009B5 RID: 2485
[BurstCompile]
public struct GStruct79 : IJobParallelFor
{
	// Token: 0x0600514D RID: 20813 RVA: 0x001AE39C File Offset: 0x001AC59C
	public GStruct79(GClass1030 lightStorage, NativeList<GStruct74> flareCollection, BatchSettings settings, NativeList<GStruct75> output)
	{
		this.Float_0 = settings.SizeMultiplier;
		this.Float_1 = settings.AlphaMultiplier;
		this.NativeArray_0 = flareCollection.AsArray();
		this.ReadOnly_0 = lightStorage.GetJobData();
		this.ParallelWriter_0 = output.AsParallelWriter();
	}

	// Token: 0x0600514E RID: 20814 RVA: 0x003CB21C File Offset: 0x003C941C
	public void Execute(int index)
	{
		GStruct74 gstruct = this.NativeArray_0[index];
		GStruct76 gstruct2 = this.ReadOnly_0[gstruct.LightIndex];
		if (!gstruct2.Enabled)
		{
			return;
		}
		GStruct75 value = default(GStruct75);
		float num = gstruct2.Alpha * gstruct.MinAlpha * gstruct.Alpha * this.Float_1;
		value.UvRect = new float4(gstruct.Uv.x, gstruct.Uv.y, gstruct.Uv.width, gstruct.Uv.height);
		value.Scale = gstruct.Scale * (gstruct.MinScale * gstruct2.Scale) * this.Float_0;
		value.Color.x = math.saturate(gstruct.Color.r * num);
		value.Color.y = math.saturate(gstruct.Color.g * num);
		value.Color.z = math.saturate(gstruct.Color.b * num);
		value.Color.w = gstruct2.Alpha;
		value.MinDist = gstruct.MinDist;
		value.DistInverse = 1f / (gstruct.MaxDist - gstruct.MinDist);
		value.ScaleRange = (gstruct.MaxScale - gstruct.MinScale) / gstruct.MinScale;
		value.AlphaRange = (gstruct.MaxAlpha - gstruct.MinAlpha) / gstruct.MinAlpha;
		value.WorldPos = gstruct2.WorldPos;
		this.ParallelWriter_0.AddNoResize(value);
	}

	// Token: 0x040047E1 RID: 18401
	[NonSerialized]
	public float Float_0;

	// Token: 0x040047E2 RID: 18402
	[NonSerialized]
	public float Float_1;

	// Token: 0x040047E3 RID: 18403
	[ReadOnly]
	[NonSerialized]
	public NativeArray<GStruct76>.ReadOnly ReadOnly_0;

	// Token: 0x040047E4 RID: 18404
	[ReadOnly]
	[NonSerialized]
	public NativeArray<GStruct74> NativeArray_0;

	// Token: 0x040047E5 RID: 18405
	[WriteOnly]
	[NonSerialized]
	public NativeList<GStruct75>.ParallelWriter ParallelWriter_0;
}
