using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016DC RID: 5852
	[Serializable]
	public class AnimVal
	{
		// Token: 0x0400943C RID: 37948
		public AnimationCurve Curve;

		// Token: 0x0400943D RID: 37949
		public float TimeShift;

		// Token: 0x0400943E RID: 37950
		[GAttribute7("To 160;Component 100;Intensity 100", false)]
		public Val[] Vals;
	}
}
