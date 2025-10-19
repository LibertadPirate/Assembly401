using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001246 RID: 4678
	[Serializable]
	public class DistanceVarity
	{
		// Token: 0x1700163C RID: 5692
		public AudioClip this[int i]
		{
			get
			{
				return this.Clips[i];
			}
			set
			{
				this.Clips[i] = value;
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x0600937A RID: 37754 RVA: 0x001DAD26 File Offset: 0x001D8F26
		public int Length
		{
			get
			{
				return this.Clips.Length;
			}
		}

		// Token: 0x04007B25 RID: 31525
		public AudioClip[] Clips = Array.Empty<AudioClip>();
	}
}
