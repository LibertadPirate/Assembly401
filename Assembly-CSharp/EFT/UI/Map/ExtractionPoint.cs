using System;
using UnityEngine;

namespace EFT.UI.Map
{
	// Token: 0x020020CB RID: 8395
	[Serializable]
	public class ExtractionPoint
	{
		// Token: 0x0400CA4E RID: 51790
		public string Name;

		// Token: 0x0400CA4F RID: 51791
		public bool NotGuaranteed;

		// Token: 0x0400CA50 RID: 51792
		public Vector2 PositionOnMap;

		// Token: 0x0400CA51 RID: 51793
		public bool ShowRadius;

		// Token: 0x0400CA52 RID: 51794
		public float Radius = 1f;
	}
}
