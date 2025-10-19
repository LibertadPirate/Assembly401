using System;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E50 RID: 3664
	[Serializable]
	public class BroadcastItemData
	{
		// Token: 0x0400628E RID: 25230
		public AudioClip clip;

		// Token: 0x0400628F RID: 25231
		[HideInInspector]
		public int clipIndex;

		// Token: 0x04006290 RID: 25232
		[HideInInspector]
		public float clipLength;

		// Token: 0x04006291 RID: 25233
		[HideInInspector]
		public EBroadcastItemType itemType;
	}
}
