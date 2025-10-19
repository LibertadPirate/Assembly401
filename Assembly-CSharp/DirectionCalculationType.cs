using System;

// Token: 0x0200010C RID: 268
public enum DirectionCalculationType
{
	// Token: 0x04000661 RID: 1633
	Raycast = 1,
	// Token: 0x04000662 RID: 1634
	SimpleNormals,
	// Token: 0x04000663 RID: 1635
	TryBothRaycastFirst,
	// Token: 0x04000664 RID: 1636
	TryBothNormalsFirst,
	// Token: 0x04000665 RID: 1637
	TryBothAndChooseBest
}
