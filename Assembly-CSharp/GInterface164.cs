using System;
using ChartAndGraph;
using UnityEngine;

// Token: 0x02000F1B RID: 3867
public interface GInterface164
{
	// Token: 0x06007851 RID: 30801
	UnityEngine.Object This();

	// Token: 0x06007852 RID: 30802
	GameObject GetGameObject();

	// Token: 0x06007853 RID: 30803
	void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions);
}
