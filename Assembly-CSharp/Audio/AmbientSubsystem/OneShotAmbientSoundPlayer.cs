using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B30 RID: 2864
	public class OneShotAmbientSoundPlayer : BaseAmbientSoundPlayer
	{
		// Token: 0x06005AD9 RID: 23257 RVA: 0x003EF508 File Offset: 0x003ED708
		public override void OnPlay(float dt)
		{
			if (this.bool_2 && Time.realtimeSinceStartup > this.float_1)
			{
				this.Stop(false);
				return;
			}
			if (this.bool_2)
			{
				return;
			}
			AudioClip clip = this.GetClip();
			base.Source.volume = this.GetBaseVolume();
			base.Source.clip = clip;
			base.Source.Play();
			base.OnPlay(dt);
			this.bool_2 = true;
			this.float_1 = Time.realtimeSinceStartup + clip.length + 0.1f;
		}

		// Token: 0x06005ADA RID: 23258 RVA: 0x001B4CB4 File Offset: 0x001B2EB4
		public override void OnStop()
		{
			base.OnStop();
			this.bool_2 = false;
		}

		// Token: 0x06005ADB RID: 23259 RVA: 0x001B4CC3 File Offset: 0x001B2EC3
		public override AudioClip GetClip()
		{
			return this._soundBank.PickSingleClip(0);
		}

		// Token: 0x04005042 RID: 20546
		private const float float_0 = 0.1f;

		// Token: 0x04005043 RID: 20547
		[SerializeField]
		private SoundBank _soundBank;

		// Token: 0x04005044 RID: 20548
		private bool bool_2;

		// Token: 0x04005045 RID: 20549
		private float float_1;
	}
}
