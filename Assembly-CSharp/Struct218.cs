using System;
using Audio.SpatialSystem.Data;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000B46 RID: 2886
[BurstCompile]
public struct Struct218 : IJobParallelFor
{
	// Token: 0x06005B5F RID: 23391 RVA: 0x003F05D0 File Offset: 0x003EE7D0
	public void Execute(int index)
	{
		PortalData portalData = this.portalsData[index];
		if (!Struct218.smethod_0(portalData.state))
		{
			return;
		}
		float num = this.distancesToListener[index];
		float depth = portalData.depth;
		if (!Struct218.smethod_1(num, depth))
		{
			return;
		}
		bool flag = false;
		int i = 0;
		while (i < (int)portalData.indoorRoomsCount)
		{
			if ((int)this.indoorRoomsIDs[(int)portalData.startIndex + i] == this.currentIndoorRoomID)
			{
				flag = true;
				IL_72:
				if (!flag)
				{
					return;
				}
				float num2 = Mathf.Abs(this.listenerPosition.y - portalData.position.y);
				float num3 = num / depth;
				float num4 = GClass1162.CalculateHorizontalDiffraction(this.listenerPosition, portalData.position);
				num4 = Mathf.Lerp(0f, num4, num3);
				float num5 = num2 * this.listenerHeightWeight;
				float score = num3 + num4 + num5;
				this.calculatedPortalData[index] = new GStruct108(score, this.distancesToListener[index], this.portalsData[index]);
				return;
			}
			else
			{
				i++;
			}
		}
		goto IL_72;
	}

	// Token: 0x06005B60 RID: 23392 RVA: 0x001B5429 File Offset: 0x001B3629
	public static bool smethod_0(byte state)
	{
		return state != 1 && state != 3;
	}

	// Token: 0x06005B61 RID: 23393 RVA: 0x001B5438 File Offset: 0x001B3638
	public static bool smethod_1(float distanceToPortal, float depth)
	{
		return distanceToPortal <= depth;
	}

	// Token: 0x040050B0 RID: 20656
	[ReadOnly]
	public int currentIndoorRoomID;

	// Token: 0x040050B1 RID: 20657
	[ReadOnly]
	public float listenerHeightWeight;

	// Token: 0x040050B2 RID: 20658
	[ReadOnly]
	public Vector3 listenerPosition;

	// Token: 0x040050B3 RID: 20659
	[ReadOnly]
	public NativeArray<PortalData> portalsData;

	// Token: 0x040050B4 RID: 20660
	[ReadOnly]
	public NativeArray<float> distancesToListener;

	// Token: 0x040050B5 RID: 20661
	[WriteOnly]
	public NativeArray<GStruct108> calculatedPortalData;

	// Token: 0x040050B6 RID: 20662
	[ReadOnly]
	public NativeArray<short> indoorRoomsIDs;
}
