using System;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000763 RID: 1891
public class EffectorPose : ScriptableObject
{
	// Token: 0x0400332F RID: 13103
	[GAttribute7("Curve 240;Component 80;Intensity 120;AltIntensity 120", false)]
	public AnimVal[] Pos;

	// Token: 0x04003330 RID: 13104
	[GAttribute7("Curve 240;Component 80;Intensity 120;AltIntensity 120", false)]
	public AnimVal[] Rot;
}
