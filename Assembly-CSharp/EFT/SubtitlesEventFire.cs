using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200124A RID: 4682
	public class SubtitlesEventFire : MonoBehaviour
	{
		// Token: 0x06009393 RID: 37779 RVA: 0x001DAE58 File Offset: 0x001D9058
		public void Awake()
		{
			if (this._audioSource == null)
			{
				base.enabled = false;
			}
		}

		// Token: 0x04007B38 RID: 31544
		public const string SUBTITLES_PREFIX = "Subtitles";

		// Token: 0x04007B39 RID: 31545
		[SerializeField]
		private AudioSource _audioSource;

		// Token: 0x04007B3A RID: 31546
		[SerializeField]
		private ESubtitlesSource _source;

		// Token: 0x04007B3B RID: 31547
		private bool bool_0;
	}
}
