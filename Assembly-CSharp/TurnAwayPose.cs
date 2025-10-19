using System;
using UnityEngine;

// Token: 0x02000768 RID: 1896
public class TurnAwayPose : ScriptableObject
{
	// Token: 0x04003343 RID: 13123
	[Header("Order: Intensity FP, Intensity TP")]
	[GAttribute7("Curve 240;Component 40;Intensity 90;Intensity1 90;AltIntensity 90;AltIntensity1 90", false)]
	public TurnAwayEffector.AnimVal[] Pos;

	// Token: 0x04003344 RID: 13124
	[GAttribute7("Curve 240;Component 40;Intensity 90;Intensity1 90;AltIntensity 90;AltIntensity1 90", false)]
	public TurnAwayEffector.AnimVal[] Rot;
}
