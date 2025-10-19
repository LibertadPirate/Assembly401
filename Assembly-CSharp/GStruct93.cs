using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000ACD RID: 2765
[BurstCompile]
public struct GStruct93 : IJob
{
	// Token: 0x06005907 RID: 22791 RVA: 0x003E95A8 File Offset: 0x003E77A8
	public void Execute()
	{
		this.candidateEdgePoints.Clear();
		GStruct91 gstruct = this.checkResult[0];
		if (!gstruct.needsEdgeSearch)
		{
			this.candidateCount[0] = 0;
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			int num = i * this.edgeSearchRayCount;
			int num2 = (i == 0) ? gstruct.sourceHitColliderId : gstruct.listenerHitColliderId;
			for (int j = 0; j < this.edgeSearchRayCount; j++)
			{
				int index = num + j;
				RaycastHit raycastHit = this.edgeSearchRayHits[index];
				RaycastCommand raycastCommand = this.edgeSearchRayCommands[index];
				if (raycastHit.colliderInstanceID == 0 || raycastHit.colliderInstanceID != num2)
				{
					float3 x = (raycastHit.colliderInstanceID == 0) ? (raycastCommand.from + raycastCommand.direction * raycastCommand.distance) : raycastHit.point;
					bool flag = false;
					int k = 0;
					while (k < this.candidateEdgePoints.Length)
					{
						if (math.distancesq(x, this.candidateEdgePoints[k]) >= 0.001f)
						{
							k++;
						}
						else
						{
							flag = true;
							IL_10F:
							if (!flag)
							{
								this.candidateEdgePoints.Add(x);
								goto IL_120;
							}
							goto IL_120;
						}
					}
					goto IL_10F;
				}
				IL_120:;
			}
		}
		this.candidateCount[0] = this.candidateEdgePoints.Length;
	}

	// Token: 0x04004DF5 RID: 19957
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04004DF6 RID: 19958
	[NonSerialized]
	public const float Float_0 = 0.001f;

	// Token: 0x04004DF7 RID: 19959
	[NonSerialized]
	public const int Int_1 = 0;

	// Token: 0x04004DF8 RID: 19960
	[ReadOnly]
	public NativeArray<RaycastHit> edgeSearchRayHits;

	// Token: 0x04004DF9 RID: 19961
	[ReadOnly]
	public NativeArray<RaycastCommand> edgeSearchRayCommands;

	// Token: 0x04004DFA RID: 19962
	[ReadOnly]
	public NativeArray<GStruct91> checkResult;

	// Token: 0x04004DFB RID: 19963
	[ReadOnly]
	public int edgeSearchRayCount;

	// Token: 0x04004DFC RID: 19964
	public NativeList<float3> candidateEdgePoints;

	// Token: 0x04004DFD RID: 19965
	public NativeArray<int> candidateCount;
}
