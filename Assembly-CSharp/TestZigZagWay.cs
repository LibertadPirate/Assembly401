using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001FE RID: 510
public class TestZigZagWay : MonoBehaviour
{
	// Token: 0x06000BE0 RID: 3040 RVA: 0x00296E64 File Offset: 0x00295064
	public void BuildPath()
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(this.P1.position, this.P2.position, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			if (this.DrawBaseWay)
			{
				GClass371.DrawPathDebug(navMeshPath.corners, Color.yellow, 5f, 0.5f);
			}
			if (this.TestSlowBuyPercent)
			{
				List<Vector3> list;
				GClass635.ModifyZigZagPercentOffset(navMeshPath.corners, this.offsetLength, this.ChanceAtStep, 3f, this.PercentOffset, out list);
				GClass371.DrawPathDebug(list.ToArray(), Color.red, 5f, 1f);
			}
			if (this.TestAllSteps)
			{
				List<Vector3> list2;
				GClass635.ModifyZigZagAllSteps(navMeshPath.corners, this.offsetLength, 2.2f, out list2);
				GClass371.DrawPathDebug(list2.ToArray(), Color.magenta, 5f, 1.2f);
			}
		}
	}

	// Token: 0x04000A89 RID: 2697
	public Transform P1;

	// Token: 0x04000A8A RID: 2698
	public Transform P2;

	// Token: 0x04000A8B RID: 2699
	public float offsetLength = 6f;

	// Token: 0x04000A8C RID: 2700
	public bool TestSlowBuyPercent = true;

	// Token: 0x04000A8D RID: 2701
	public float PercentOffset = 0.05f;

	// Token: 0x04000A8E RID: 2702
	public float ChanceAtStep = 100f;

	// Token: 0x04000A8F RID: 2703
	public bool TestAllSteps = true;

	// Token: 0x04000A90 RID: 2704
	public bool DrawBaseWay = true;
}
