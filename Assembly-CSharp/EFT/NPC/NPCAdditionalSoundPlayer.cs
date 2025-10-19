using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x02001361 RID: 4961
	public class NPCAdditionalSoundPlayer : MonoBehaviour
	{
		// Token: 0x06009EC9 RID: 40649 RVA: 0x004DDE04 File Offset: 0x004DC004
		public void Awake()
		{
			this._animationsEventReceiver.OnNeedToPlaySomeSound += this.method_0;
			this.dictionary_0.Clear();
			foreach (NPCAdditionalSoundPlayer.AudioClipWithID audioClipWithID in this._clips)
			{
				this.dictionary_0[audioClipWithID.ID] = audioClipWithID.clip;
			}
		}

		// Token: 0x06009ECA RID: 40650 RVA: 0x001E1988 File Offset: 0x001DFB88
		public void OnDestroy()
		{
			if (this._animationsEventReceiver != null)
			{
				this._animationsEventReceiver.OnNeedToPlaySomeSound -= this.method_0;
			}
		}

		// Token: 0x06009ECB RID: 40651 RVA: 0x004DDE8C File Offset: 0x004DC08C
		public void method_0(string soundID)
		{
			AudioClip clip;
			if (this.dictionary_0.TryGetValue(soundID, out clip))
			{
				if (Singleton<BetterAudio>.Instantiated)
				{
					Singleton<BetterAudio>.Instance.PlayAtPoint(this._transformForPlaySounds.position, clip, 10f, BetterAudio.AudioSourceGroupType.Environment, 15, 1f, EOcclusionTest.None, null, false);
					return;
				}
				this._audioSource.PlayOneShot(clip);
			}
		}

		// Token: 0x040080F4 RID: 33012
		[SerializeField]
		private NPCAnimationsEventReceiver _animationsEventReceiver;

		// Token: 0x040080F5 RID: 33013
		[SerializeField]
		private Transform _transformForPlaySounds;

		// Token: 0x040080F6 RID: 33014
		[SerializeField]
		private List<NPCAdditionalSoundPlayer.AudioClipWithID> _clips = new List<NPCAdditionalSoundPlayer.AudioClipWithID>();

		// Token: 0x040080F7 RID: 33015
		[SerializeField]
		private AudioSource _audioSource;

		// Token: 0x040080F8 RID: 33016
		private Dictionary<string, AudioClip> dictionary_0 = new Dictionary<string, AudioClip>();

		// Token: 0x02002CFD RID: 11517
		[Serializable]
		public struct AudioClipWithID
		{
			// Token: 0x0400FC62 RID: 64610
			public string ID;

			// Token: 0x0400FC63 RID: 64611
			public AudioClip clip;
		}
	}
}
