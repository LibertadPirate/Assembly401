using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B23 RID: 2851
	public abstract class BaseRandomAmbientSoundPlayer : BaseAmbientSoundPlayer, GInterface105
	{
		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06005A8F RID: 23183
		// (set) Token: 0x06005A90 RID: 23184
		public abstract SoundBank CurrentBank { get; set; }

		// Token: 0x06005A91 RID: 23185 RVA: 0x001B4A31 File Offset: 0x001B2C31
		public override void Awake()
		{
			base.Awake();
			this.float_1 = Time.realtimeSinceStartup;
		}

		// Token: 0x06005A92 RID: 23186 RVA: 0x001B4A44 File Offset: 0x001B2C44
		public override AudioClip GetClip()
		{
			if (!(this.CurrentBank == null))
			{
				return this.CurrentBank.PickSingleClip(0);
			}
			return base.EmptyClip;
		}

		// Token: 0x06005A93 RID: 23187 RVA: 0x001B4A67 File Offset: 0x001B2C67
		public virtual float GetRandomDelay()
		{
			return UnityEngine.Random.Range(this._randomTimeRange.x, this._randomTimeRange.y);
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x003EEEE0 File Offset: 0x003ED0E0
		public override void OnPlay(float dt)
		{
			if (Time.realtimeSinceStartup > this.float_1 && !this.bool_2)
			{
				base.OnPlay(dt);
				this.bool_2 = true;
				this.float_2 = Time.realtimeSinceStartup + this.GetRandomDelay();
			}
			if (this.bool_2 && Time.realtimeSinceStartup >= this.float_2)
			{
				AudioClip clip = this.GetClip();
				float length = clip.length;
				if (this.CanPlay())
				{
					base.Source.pitch = this.GetPitch();
					base.Source.clip = clip;
					base.Source.Play();
				}
				this.bool_2 = false;
				this.float_1 = Time.realtimeSinceStartup + length + 0.01f;
			}
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x001B4A84 File Offset: 0x001B2C84
		public virtual void ChangeSoundBank(SoundBank newSoundBank)
		{
			bool isPlaying = base.IsPlaying;
			if (isPlaying)
			{
				this.Stop(true);
			}
			this.CurrentBank = newSoundBank;
			if (isPlaying)
			{
				base.Play();
			}
		}

		// Token: 0x06005A96 RID: 23190 RVA: 0x001B4AA5 File Offset: 0x001B2CA5
		public BaseRandomAmbientSoundPlayer()
		{
		}

		// Token: 0x04005027 RID: 20519
		private const float float_0 = 0.01f;

		// Token: 0x04005028 RID: 20520
		[Header("Random Settings")]
		[Space]
		[SerializeField]
		private Vector2 _randomTimeRange = new Vector2(15f, 20f);

		// Token: 0x04005029 RID: 20521
		private float float_1;

		// Token: 0x0400502A RID: 20522
		private float float_2;

		// Token: 0x0400502B RID: 20523
		private bool bool_2;
	}
}
