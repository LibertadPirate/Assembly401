using System;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000AF8 RID: 2808
	[Serializable]
	public class AudioClipWithSettings
	{
		// Token: 0x04004F66 RID: 20326
		public AudioClip clip;

		// Token: 0x04004F67 RID: 20327
		public int maxDistance = 500;

		// Token: 0x04004F68 RID: 20328
		[Range(0f, 1f)]
		public float volume = 1f;
	}
}
