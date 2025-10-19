using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT
{
	// Token: 0x02001247 RID: 4679
	public class SoundController : MonoBehaviour
	{
		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x0600937C RID: 37756 RVA: 0x004B7C1C File Offset: 0x004B5E1C
		public static SoundController Instance
		{
			get
			{
				if (SoundController.soundController_0 == null)
				{
					SoundController.soundController_0 = GClass870.FindUnityObjectOfType<SoundController>();
				}
				if (SoundController.soundController_0 == null)
				{
					SoundController.soundController_0 = new GameObject("SoundController").AddComponent<SoundController>();
					SoundController.soundController_0.SetAudioListener(GClass870.FindUnityObjectOfType<AudioListener>());
				}
				return SoundController.soundController_0;
			}
		}

		// Token: 0x0600937D RID: 37757 RVA: 0x001DAD43 File Offset: 0x001D8F43
		public void Start()
		{
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x0600937E RID: 37758 RVA: 0x001DAD52 File Offset: 0x001D8F52
		public IEnumerator method_0()
		{
			SoundController.Class1532 @class = new SoundController.Class1532(0);
			@class.soundController_0 = this;
			return @class;
		}

		// Token: 0x0600937F RID: 37759 RVA: 0x001DAD61 File Offset: 0x001D8F61
		public float Distance(Vector3 target)
		{
			return Vector3.Distance(this.AudioListenerTransform.position, target);
		}

		// Token: 0x06009380 RID: 37760 RVA: 0x001DAD74 File Offset: 0x001D8F74
		public void SetAudioListener(AudioListener listener)
		{
			if (listener != null)
			{
				this.AudioListenerTransform = listener.gameObject.transform;
			}
		}

		// Token: 0x04007B26 RID: 31526
		public AudioMixerGroup OccludedGroup;

		// Token: 0x04007B27 RID: 31527
		public AudioMixerGroup DirectGroup;

		// Token: 0x04007B28 RID: 31528
		public AudioMixerGroup ObstructedGroup;

		// Token: 0x04007B29 RID: 31529
		public Transform AudioListenerTransform;

		// Token: 0x04007B2A RID: 31530
		private static SoundController soundController_0;
	}
}
