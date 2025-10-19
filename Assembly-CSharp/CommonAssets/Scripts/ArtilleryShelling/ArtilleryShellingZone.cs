using System;
using System.Collections.Generic;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling
{
	// Token: 0x02000E5E RID: 3678
	[Serializable]
	public struct ArtilleryShellingZone
	{
		// Token: 0x040062D4 RID: 25300
		public string ID;

		// Token: 0x040062D5 RID: 25301
		public Vector2 PointsInShellings;

		// Token: 0x040062D6 RID: 25302
		public int ShellingRounds;

		// Token: 0x040062D7 RID: 25303
		public int ShotCount;

		// Token: 0x040062D8 RID: 25304
		public Vector2 PauseBetweenRounds;

		// Token: 0x040062D9 RID: 25305
		public Vector2 PauseBetweenShots;

		// Token: 0x040062DA RID: 25306
		public Vector3 Center;

		// Token: 0x040062DB RID: 25307
		public Vector2 ExplosionDistanceRange;

		// Token: 0x040062DC RID: 25308
		public float Rotate;

		// Token: 0x040062DD RID: 25309
		public Vector2 GridStep;

		// Token: 0x040062DE RID: 25310
		public Vector2 Points;

		// Token: 0x040062DF RID: 25311
		public Vector3[] PointsWorldPositions;

		// Token: 0x040062E0 RID: 25312
		public float PointRadius;

		// Token: 0x040062E1 RID: 25313
		public GStruct150[] AlarmStages;

		// Token: 0x040062E2 RID: 25314
		public int LootTemplateId;

		// Token: 0x040062E3 RID: 25315
		public bool UsedInPlanedShelling;

		// Token: 0x040062E4 RID: 25316
		public bool UseInCalledShelling;

		// Token: 0x040062E5 RID: 25317
		public bool IsActive;

		// Token: 0x040062E6 RID: 25318
		public List<Vector2> ZoneBounds;
	}
}
