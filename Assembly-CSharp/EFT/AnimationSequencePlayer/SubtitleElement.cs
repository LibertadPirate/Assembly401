using System;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021AD RID: 8621
	[Serializable]
	public class SubtitleElement
	{
		// Token: 0x0400CD4A RID: 52554
		[TextArea]
		public string text;

		// Token: 0x0400CD4B RID: 52555
		public float minDuration = 2f;
	}
}
