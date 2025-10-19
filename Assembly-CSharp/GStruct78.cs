using System;
using MultiFlare;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// Token: 0x020009B4 RID: 2484
[BurstCompile]
public struct GStruct78 : IJob
{
	// Token: 0x0600514A RID: 20810 RVA: 0x001AE36F File Offset: 0x001AC56F
	public GStruct78(NativeArray<GStruct75> data, FlareOverlapSettings overlapSettings)
	{
		this.NativeArray_0 = data;
		this.Int_0 = overlapSettings.MaxNeighborCount;
		this.Float_0 = overlapSettings.SearchRange;
		this.Float_1 = overlapSettings.MaxScaleMultiplier;
	}

	// Token: 0x0600514B RID: 20811 RVA: 0x003CB120 File Offset: 0x003C9320
	public void Execute()
	{
		int length = this.NativeArray_0.Length;
		for (int i = 0; i < length; i++)
		{
			GStruct75 value = this.NativeArray_0[i];
			float num = this.method_0(i);
			float rhs = math.lerp(1f, this.Float_1, num / (float)this.Int_0);
			value.Scale *= rhs;
			this.NativeArray_0[i] = value;
		}
	}

	// Token: 0x0600514C RID: 20812 RVA: 0x003CB19C File Offset: 0x003C939C
	public float method_0(int index)
	{
		float num = 0f;
		float3 worldPos = this.NativeArray_0[index].WorldPos;
		for (int i = 0; i < this.NativeArray_0.Length; i++)
		{
			if (index != i)
			{
				float num2 = math.distance(this.NativeArray_0[i].WorldPos, worldPos);
				if (num2 <= this.Float_0)
				{
					num += 1f - num2 / this.Float_0;
				}
			}
		}
		return math.min(num, (float)this.Int_0);
	}

	// Token: 0x040047DD RID: 18397
	[NonSerialized]
	public int Int_0;

	// Token: 0x040047DE RID: 18398
	[NonSerialized]
	public float Float_0;

	// Token: 0x040047DF RID: 18399
	[NonSerialized]
	public float Float_1;

	// Token: 0x040047E0 RID: 18400
	[NonSerialized]
	public NativeArray<GStruct75> NativeArray_0;
}
