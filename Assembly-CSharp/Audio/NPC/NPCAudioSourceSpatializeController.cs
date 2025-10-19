using System;
using Comfort.Common;
using UnityEngine;

namespace Audio.NPC
{
	// Token: 0x02000A6C RID: 2668
	public class NPCAudioSourceSpatializeController : MonoBehaviour
	{
		// Token: 0x060055CE RID: 21966 RVA: 0x001B16E4 File Offset: 0x001AF8E4
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x060055CF RID: 21967 RVA: 0x001B16EC File Offset: 0x001AF8EC
		public void method_0()
		{
			if (!Singleton<SharedGameSettingsClass>.Instantiated)
			{
				Debug.LogWarning("Can't handle Settings Manager");
				return;
			}
			this.method_1(this._speechSource, true);
			this.method_1(this._footstepAudioSource, true);
		}

		// Token: 0x060055D0 RID: 21968 RVA: 0x003DD8F8 File Offset: 0x003DBAF8
		public void method_1(AudioSource source, bool spatialize)
		{
			if (source == null)
			{
				return;
			}
			GInterface88 ginterface;
			if (source.TryGetComponent<GInterface88>(out ginterface))
			{
				ginterface.EnableSpatialization = spatialize;
				return;
			}
			source.spatialize = false;
		}

		// Token: 0x04004B9B RID: 19355
		[SerializeField]
		private AudioSource _speechSource;

		// Token: 0x04004B9C RID: 19356
		[SerializeField]
		private AudioSource _footstepAudioSource;
	}
}
