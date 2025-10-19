using System;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021AB RID: 8619
	[Serializable]
	public class AnimationElement
	{
		// Token: 0x0400CD3A RID: 52538
		[TextArea]
		public string info;

		// Token: 0x0400CD3B RID: 52539
		public float minDuration = 1f;

		// Token: 0x0400CD3C RID: 52540
		public string triggerName;

		// Token: 0x0400CD3D RID: 52541
		public string intName;

		// Token: 0x0400CD3E RID: 52542
		public int intValue;

		// Token: 0x0400CD3F RID: 52543
		public string speedName = "AnimSpeed";

		// Token: 0x0400CD40 RID: 52544
		public string exitTriggerName;

		// Token: 0x0400CD41 RID: 52545
		public string exitIntName;

		// Token: 0x0400CD42 RID: 52546
		public int exitIntValue;

		// Token: 0x0400CD43 RID: 52547
		public float exitTriggerOffset;

		// Token: 0x0400CD44 RID: 52548
		public GameObject[] props;

		// Token: 0x0400CD45 RID: 52549
		public float propsStartOffset;

		// Token: 0x0400CD46 RID: 52550
		public float propsEndOffset;
	}
}
