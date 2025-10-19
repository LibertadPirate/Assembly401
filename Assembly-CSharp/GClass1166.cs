using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AC7 RID: 2759
public class GClass1166
{
	// Token: 0x04004DA7 RID: 19879
	public readonly List<Vector3> candidateEdgePoints = new List<Vector3>();

	// Token: 0x04004DA8 RID: 19880
	public readonly List<Tuple<Vector3, Vector3, bool>> validationLines = new List<Tuple<Vector3, Vector3, bool>>();

	// Token: 0x04004DA9 RID: 19881
	public readonly List<Tuple<Vector3, Vector3, bool>> searchLines = new List<Tuple<Vector3, Vector3, bool>>();

	// Token: 0x04004DAA RID: 19882
	public Vector3 sourceHitPoint;

	// Token: 0x04004DAB RID: 19883
	public Vector3 listenerHitPoint;

	// Token: 0x04004DAC RID: 19884
	public Vector3 bestEdgePoint;

	// Token: 0x04004DAD RID: 19885
	public bool needsEdgeSearch;

	// Token: 0x04004DAE RID: 19886
	public bool foundPath;
}
