using System;
using UnityEngine;

// Token: 0x020001DB RID: 475
public class DebugCoverResultDrawler : MonoBehaviour
{
	// Token: 0x06000B01 RID: 2817 RVA: 0x002924C8 File Offset: 0x002906C8
	public void DrawGizmos(int stepConstrain, float radiusConstrain, NavGraphContainer container, int coverSelectId)
	{
		foreach (NavGraphFindDebugStepInfo navGraphFindDebugStepInfo in this.Debug.StepsInfo)
		{
			if (navGraphFindDebugStepInfo._step > stepConstrain)
			{
				break;
			}
			if (navGraphFindDebugStepInfo.Rad > radiusConstrain)
			{
				break;
			}
			navGraphFindDebugStepInfo.DrawGizmos(container, coverSelectId);
		}
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x0029253C File Offset: 0x0029073C
	public void OnDrawGizmos()
	{
		if (this.DrawWay && this.Debug.ResultWay != null)
		{
			IPositionPoint[] resultWay = this.Debug.ResultWay;
			GClass420.DrawWayGizmos(resultWay, this.stepWayConstrain);
		}
		if (this.DrawCover && this.Container != null && this.Container.IsInited)
		{
			this.DrawGizmos(this.stepConstrain, this.radiusConstrain, this.Container, -1);
		}
	}

	// Token: 0x040008F9 RID: 2297
	public NavGraphFindDebug Debug;

	// Token: 0x040008FA RID: 2298
	public NavGraphContainer Container;

	// Token: 0x040008FB RID: 2299
	public bool DrawWay;

	// Token: 0x040008FC RID: 2300
	public int stepWayConstrain;

	// Token: 0x040008FD RID: 2301
	public bool DrawCover;

	// Token: 0x040008FE RID: 2302
	public int stepConstrain;

	// Token: 0x040008FF RID: 2303
	public float radiusConstrain;
}
