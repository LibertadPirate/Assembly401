using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D13 RID: 7443
	[Serializable]
	public class VolumeConnection
	{
		// Token: 0x0400AC27 RID: 44071
		public BetterPropagationVolume Volume;

		// Token: 0x0400AC28 RID: 44072
		public EVolumeRelations Relations;

		// Token: 0x0400AC29 RID: 44073
		[Range(0f, 1f)]
		public float ConnectionAudibility = 1f;

		// Token: 0x0400AC2A RID: 44074
		public bool UseManualAudibilitySettings;

		// Token: 0x0400AC2B RID: 44075
		[HideInInspector]
		public EVolumeRelationsMask RelationsMask;
	}
}
