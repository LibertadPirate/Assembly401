using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001242 RID: 4674
	[Serializable]
	public class AudioMultipleClipContainer : IAudioClipContainer
	{
		// Token: 0x0600935C RID: 37724 RVA: 0x004B75B0 File Offset: 0x004B57B0
		public AudioClip GetClip()
		{
			int num = UnityEngine.Random.Range(0, this._clips.Length);
			return this._clips[num];
		}

		// Token: 0x0600935D RID: 37725 RVA: 0x001DABEB File Offset: 0x001D8DEB
		public float GetVolume()
		{
			return this._volume;
		}

		// Token: 0x0600935E RID: 37726 RVA: 0x001DABF3 File Offset: 0x001D8DF3
		public int GetMaxDistance()
		{
			return this._maxDistance;
		}

		// Token: 0x04007B11 RID: 31505
		[SerializeField]
		public AudioClip[] _clips;

		// Token: 0x04007B12 RID: 31506
		[SerializeField]
		[Range(0f, 1f)]
		public float _volume = 1f;

		// Token: 0x04007B13 RID: 31507
		[SerializeField]
		public int _maxDistance = 100;
	}
}
