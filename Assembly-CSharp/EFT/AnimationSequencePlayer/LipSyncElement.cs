using System;
using uLipSync;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021AC RID: 8620
	[Serializable]
	public class LipSyncElement
	{
		// Token: 0x0400CD47 RID: 52551
		[TextArea]
		public string info;

		// Token: 0x0400CD48 RID: 52552
		public BakedData bakedData;

		// Token: 0x0400CD49 RID: 52553
		[Range(0f, 2f)]
		public float volume = 1f;
	}
}
