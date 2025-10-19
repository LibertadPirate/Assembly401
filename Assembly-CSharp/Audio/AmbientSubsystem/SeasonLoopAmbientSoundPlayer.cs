using System;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B33 RID: 2867
	public class SeasonLoopAmbientSoundPlayer : BaseAmbientSoundPlayer, GInterface98, GInterface102
	{
		// Token: 0x06005AF5 RID: 23285 RVA: 0x001B4DF3 File Offset: 0x001B2FF3
		public override AudioClip GetClip()
		{
			return this.audioClip_1;
		}

		// Token: 0x06005AF6 RID: 23286 RVA: 0x003EF8A0 File Offset: 0x003EDAA0
		public override void OnPlay(float dt)
		{
			if (!this.CanPlay())
			{
				return;
			}
			base.OnPlay(dt);
			base.Source.loop = true;
			base.Source.pitch = this.GetPitch();
			base.Source.clip = this.GetClip();
			base.Source.Play();
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x001B4DFB File Offset: 0x001B2FFB
		public override bool CanPlay()
		{
			return !base.Source.isPlaying && this.bool_2 && base.CanPlay();
		}

		// Token: 0x06005AF8 RID: 23288 RVA: 0x003EF8F8 File Offset: 0x003EDAF8
		public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
		{
			AudioClip newClip;
			if (!this._seasonSoundClips.TryGetValue(targetSeasonStatus, out newClip))
			{
				Debug.LogWarning(string.Format("sound bank is null on GO: {0} for season: {1}", base.gameObject.name, targetSeasonStatus));
				return;
			}
			this.ChangeAudioClip(newClip);
			this.bool_2 = true;
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x001B4E1A File Offset: 0x001B301A
		public void ChangeAudioClip(AudioClip newClip)
		{
			bool isPlaying = base.IsPlaying;
			if (isPlaying)
			{
				this.Stop(true);
			}
			this.audioClip_1 = newClip;
			if (isPlaying)
			{
				base.Play();
			}
		}

		// Token: 0x04005052 RID: 20562
		[SerializeField]
		[HideInInspector]
		private SeasonLoopAmbientSoundPlayer.SeasonSoundClips _seasonSoundClips;

		// Token: 0x04005053 RID: 20563
		private AudioClip audioClip_1;

		// Token: 0x04005054 RID: 20564
		private bool bool_2;

		// Token: 0x020026C7 RID: 9927
		[Serializable]
		public class SeasonSoundClips : SerializableEnumDictionary<ESeasonStatus, AudioClip>
		{
		}
	}
}
