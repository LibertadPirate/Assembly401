using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001241 RID: 4673
	[Serializable]
	public class AudioSingleClipContainer : IAudioClipContainer
	{
		// Token: 0x06009358 RID: 37720 RVA: 0x001DABB8 File Offset: 0x001D8DB8
		public AudioClip GetClip()
		{
			return this._clip;
		}

		// Token: 0x06009359 RID: 37721 RVA: 0x001DABC0 File Offset: 0x001D8DC0
		public float GetVolume()
		{
			return this._volume;
		}

		// Token: 0x0600935A RID: 37722 RVA: 0x001DABC8 File Offset: 0x001D8DC8
		public int GetMaxDistance()
		{
			return this._maxDistance;
		}

		// Token: 0x04007B0E RID: 31502
		[SerializeField]
		public AudioClip _clip;

		// Token: 0x04007B0F RID: 31503
		[SerializeField]
		[Range(0f, 1f)]
		public float _volume = 1f;

		// Token: 0x04007B10 RID: 31504
		[SerializeField]
		public int _maxDistance = 100;
	}
}
