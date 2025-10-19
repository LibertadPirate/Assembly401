using System;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B2F RID: 2863
	public class LoopAmbientSoundPlayer : BaseAmbientSoundPlayer
	{
		// Token: 0x06005AD4 RID: 23252 RVA: 0x001B4C79 File Offset: 0x001B2E79
		public override void Awake()
		{
			base.Awake();
			base.Source.loop = true;
		}

		// Token: 0x06005AD5 RID: 23253 RVA: 0x003EF4B0 File Offset: 0x003ED6B0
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

		// Token: 0x06005AD6 RID: 23254 RVA: 0x001B4C8D File Offset: 0x001B2E8D
		public override bool CanPlay()
		{
			return !base.Source.isPlaying && base.CanPlay();
		}

		// Token: 0x06005AD7 RID: 23255 RVA: 0x001B4CA4 File Offset: 0x001B2EA4
		public override AudioClip GetClip()
		{
			return this._loopClip;
		}

		// Token: 0x04005041 RID: 20545
		[SerializeField]
		private AudioClip _loopClip;
	}
}
