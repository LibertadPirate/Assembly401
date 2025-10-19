using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B47 RID: 2887
[BurstCompile]
public struct Struct219 : IJob
{
	// Token: 0x06005B62 RID: 23394 RVA: 0x003F06D8 File Offset: 0x003EE8D8
	public void Execute()
	{
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		GStruct108 value = GStruct108.Default();
		this.optimalCalculatedPortalData[0] = GStruct108.Default();
		for (int i = 0; i < this.calculatedPortalData.Length; i++)
		{
			if (this.calculatedPortalData[i].portalData.id != 0)
			{
				GStruct108 gstruct = this.calculatedPortalData[i];
				float score = gstruct.score;
				float cost = gstruct.portalData.cost;
				if (score < num || (Struct219.smethod_0(score, num) && cost < num2))
				{
					num = score;
					value = gstruct;
					num2 = cost;
				}
			}
		}
		this.optimalCalculatedPortalData[0] = value;
	}

	// Token: 0x06005B63 RID: 23395 RVA: 0x001B5441 File Offset: 0x001B3641
	public static bool smethod_0(float scoreToCompare, float optimalScore)
	{
		return Mathf.Abs(scoreToCompare - optimalScore) < 0.05f;
	}

	// Token: 0x040050B7 RID: 20663
	[NonSerialized]
	public const float Float_0 = 0.05f;

	// Token: 0x040050B8 RID: 20664
	[ReadOnly]
	public NativeArray<GStruct108> calculatedPortalData;

	// Token: 0x040050B9 RID: 20665
	[WriteOnly]
	public NativeArray<GStruct108> optimalCalculatedPortalData;
}
