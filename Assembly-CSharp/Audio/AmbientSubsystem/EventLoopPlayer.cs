using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B29 RID: 2857
	public class EventLoopPlayer : BaseAmbientSoundPlayer, GInterface104
	{
		// Token: 0x06005ABA RID: 23226 RVA: 0x001B4C1F File Offset: 0x001B2E1F
		public override AudioClip GetClip()
		{
			return this.audioClip_1;
		}

		// Token: 0x06005ABB RID: 23227 RVA: 0x003EF3B8 File Offset: 0x003ED5B8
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

		// Token: 0x06005ABC RID: 23228 RVA: 0x001B4C27 File Offset: 0x001B2E27
		public override bool CanPlay()
		{
			return !base.Source.isPlaying && this.bool_2 && base.CanPlay();
		}

		// Token: 0x06005ABD RID: 23229 RVA: 0x003EF410 File Offset: 0x003ED610
		public void ChangeSoundContent(EEventType eventType)
		{
			AudioClip audioClip;
			if (!this._soundClips.TryGetValue(eventType, out audioClip))
			{
				Debug.Log(string.Format("No proposed clip for event: {0}", eventType));
				return;
			}
			bool isPlaying = base.IsPlaying;
			if (isPlaying)
			{
				this.Stop(true);
			}
			this.audioClip_1 = audioClip;
			if (isPlaying)
			{
				base.Play();
			}
			this.bool_2 = true;
		}

		// Token: 0x0400503B RID: 20539
		[SerializeField]
		[HideInInspector]
		private EventAudioClipChanger.EventAudioClips _soundClips;

		// Token: 0x0400503C RID: 20540
		private AudioClip audioClip_1;

		// Token: 0x0400503D RID: 20541
		private bool bool_2;
	}
}
