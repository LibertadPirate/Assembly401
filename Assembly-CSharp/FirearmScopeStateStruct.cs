using System;

// Token: 0x020010BF RID: 4287
public struct FirearmScopeStateStruct
{
	// Token: 0x06008628 RID: 34344 RVA: 0x001D1675 File Offset: 0x001CF875
	public static bool IsScopeStatesDifferent(FirearmScopeStateStruct stateA, FirearmScopeStateStruct stateB)
	{
		return stateA.ScopeMode != stateB.ScopeMode || stateA.ScopeIndexInsideSight != stateB.ScopeIndexInsideSight || stateA.ScopeCalibrationIndex != stateB.ScopeCalibrationIndex;
	}

	// Token: 0x04006FE3 RID: 28643
	public string Id;

	// Token: 0x04006FE4 RID: 28644
	public int ScopeMode;

	// Token: 0x04006FE5 RID: 28645
	public int ScopeIndexInsideSight;

	// Token: 0x04006FE6 RID: 28646
	public int ScopeCalibrationIndex;
}
