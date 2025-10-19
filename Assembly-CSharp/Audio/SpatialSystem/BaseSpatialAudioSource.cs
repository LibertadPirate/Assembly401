using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AA7 RID: 2727
	[RequireComponent(typeof(AudioSource))]
	public abstract class BaseSpatialAudioSource : MonoBehaviour, GInterface88, GInterface78, GInterface69
	{
		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060057A0 RID: 22432 RVA: 0x001B2A29 File Offset: 0x001B0C29
		// (set) Token: 0x060057A1 RID: 22433 RVA: 0x001B2A31 File Offset: 0x001B0C31
		public AudioSource ParentSource { get; set; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060057A2 RID: 22434
		// (set) Token: 0x060057A3 RID: 22435
		public abstract bool EnableSpatialization { get; set; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060057A4 RID: 22436
		// (set) Token: 0x060057A5 RID: 22437
		public abstract float HrtfIntensity { get; set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060057A6 RID: 22438
		// (set) Token: 0x060057A7 RID: 22439
		public abstract float DirectivityIntensity { get; set; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060057A8 RID: 22440
		// (set) Token: 0x060057A9 RID: 22441
		public abstract bool EnableReverb { get; set; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060057AA RID: 22442
		// (set) Token: 0x060057AB RID: 22443
		public abstract bool EnableDirectSound { get; set; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060057AC RID: 22444
		// (set) Token: 0x060057AD RID: 22445
		public abstract float ReverbSendDB { get; set; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060057AE RID: 22446
		// (set) Token: 0x060057AF RID: 22447
		public abstract float EarlyReflectionsSendDB { get; set; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060057B0 RID: 22448
		// (set) Token: 0x060057B1 RID: 22449
		public abstract float ReverbReach { get; set; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060057B2 RID: 22450
		// (set) Token: 0x060057B3 RID: 22451
		public abstract float VolumetricRadius { get; set; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060057B4 RID: 22452
		// (set) Token: 0x060057B5 RID: 22453
		public abstract bool DirectSoundEnabled { get; set; }

		// Token: 0x060057B6 RID: 22454
		public abstract void SetParameters(AudioGroupPreset preset);

		// Token: 0x060057B7 RID: 22455
		public abstract void UpdateParameters();

		// Token: 0x060057B8 RID: 22456 RVA: 0x001B2A3A File Offset: 0x001B0C3A
		public virtual void Awake()
		{
			this.ParentSource = base.GetComponent<AudioSource>();
		}

		// Token: 0x060057B9 RID: 22457
		public abstract void ManualUpdate();

		// Token: 0x060057BA RID: 22458
		public abstract void SetActive(bool active);

		// Token: 0x060057BB RID: 22459 RVA: 0x001B2A48 File Offset: 0x001B0C48
		public BaseSpatialAudioSource()
		{
		}

		// Token: 0x04004D18 RID: 19736
		[CompilerGenerated]
		private AudioSource audioSource_0;
	}
}
