using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x02001364 RID: 4964
	public class NPCFootStepsSoundPlayer : MonoBehaviour
	{
		// Token: 0x06009F0D RID: 40717 RVA: 0x001E1AD1 File Offset: 0x001DFCD1
		public void Awake()
		{
			this.coroutine_0 = base.StartCoroutine(this.method_1());
		}

		// Token: 0x06009F0E RID: 40718 RVA: 0x001E1AE5 File Offset: 0x001DFCE5
		public void OnDestroy()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
		}

		// Token: 0x06009F0F RID: 40719 RVA: 0x001E1B02 File Offset: 0x001DFD02
		public void method_0()
		{
			this._stepAudioSource.clip = this._footstepClips[UnityEngine.Random.Range(0, this._footstepClips.Count)];
			this._stepAudioSource.Play();
		}

		// Token: 0x06009F10 RID: 40720 RVA: 0x001E1B36 File Offset: 0x001DFD36
		public IEnumerator method_1()
		{
			NPCFootStepsSoundPlayer.Class1857 @class = new NPCFootStepsSoundPlayer.Class1857(0);
			@class.npcfootStepsSoundPlayer_0 = this;
			return @class;
		}

		// Token: 0x04008101 RID: 33025
		[SerializeField]
		private Animator _npcAnimator;

		// Token: 0x04008102 RID: 33026
		[SerializeField]
		private AudioSource _stepAudioSource;

		// Token: 0x04008103 RID: 33027
		[SerializeField]
		private List<AudioClip> _footstepClips = new List<AudioClip>();

		// Token: 0x04008104 RID: 33028
		private bool bool_0;

		// Token: 0x04008105 RID: 33029
		private Coroutine coroutine_0;
	}
}
