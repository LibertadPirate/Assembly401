using System;
using EFT;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AAA RID: 2730
	[RequireComponent(typeof(MetaXRAudioSource), typeof(MetaXRAudioSourceExperimentalFeatures))]
	public class MetaSpatialAudioSource : BaseSpatialAudioSource
	{
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060057DC RID: 22492 RVA: 0x001B2B23 File Offset: 0x001B0D23
		// (set) Token: 0x060057DD RID: 22493 RVA: 0x001B2B30 File Offset: 0x001B0D30
		public override bool EnableSpatialization
		{
			get
			{
				return this._metaXRAudioSource.EnableSpatialization;
			}
			set
			{
				if (this._metaXRAudioSource.EnableSpatialization != value)
				{
					this._metaXRAudioSource.EnableSpatialization = value;
					base.ParentSource.spatialize = value;
				}
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060057DE RID: 22494 RVA: 0x001B2B58 File Offset: 0x001B0D58
		// (set) Token: 0x060057DF RID: 22495 RVA: 0x001B2B65 File Offset: 0x001B0D65
		public override float HrtfIntensity
		{
			get
			{
				return this._metaXRAudioSourceExperimental.HrtfIntensity;
			}
			set
			{
				this._metaXRAudioSourceExperimental.HrtfIntensity = value;
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060057E0 RID: 22496 RVA: 0x001B2B73 File Offset: 0x001B0D73
		// (set) Token: 0x060057E1 RID: 22497 RVA: 0x001B2B80 File Offset: 0x001B0D80
		public override float DirectivityIntensity
		{
			get
			{
				return this._metaXRAudioSourceExperimental.DirectivityIntensity;
			}
			set
			{
				this._metaXRAudioSourceExperimental.DirectivityIntensity = value;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060057E2 RID: 22498 RVA: 0x001B2B8E File Offset: 0x001B0D8E
		// (set) Token: 0x060057E3 RID: 22499 RVA: 0x001B2B9B File Offset: 0x001B0D9B
		public override bool EnableReverb
		{
			get
			{
				return this._metaXRAudioSource.EnableAcoustics;
			}
			set
			{
				this._metaXRAudioSource.EnableAcoustics = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060057E4 RID: 22500 RVA: 0x001B2BA9 File Offset: 0x001B0DA9
		// (set) Token: 0x060057E5 RID: 22501 RVA: 0x001B2BB6 File Offset: 0x001B0DB6
		public override bool EnableDirectSound
		{
			get
			{
				return this._metaXRAudioSourceExperimental.DirectSoundEnabled;
			}
			set
			{
				this._metaXRAudioSourceExperimental.DirectSoundEnabled = value;
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060057E6 RID: 22502 RVA: 0x001B2BC4 File Offset: 0x001B0DC4
		// (set) Token: 0x060057E7 RID: 22503 RVA: 0x001B2BD1 File Offset: 0x001B0DD1
		public override float ReverbSendDB
		{
			get
			{
				return this._metaXRAudioSource.ReverbSendDb;
			}
			set
			{
				this._metaXRAudioSource.ReverbSendDb = value;
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x001B2BDF File Offset: 0x001B0DDF
		// (set) Token: 0x060057E9 RID: 22505 RVA: 0x001B2BEC File Offset: 0x001B0DEC
		public override float EarlyReflectionsSendDB
		{
			get
			{
				return this._metaXRAudioSourceExperimental.EarlyReflectionsSendDb;
			}
			set
			{
				this._metaXRAudioSourceExperimental.EarlyReflectionsSendDb = value;
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060057EA RID: 22506 RVA: 0x001B2BFA File Offset: 0x001B0DFA
		// (set) Token: 0x060057EB RID: 22507 RVA: 0x001B2C07 File Offset: 0x001B0E07
		public override float ReverbReach
		{
			get
			{
				return this._metaXRAudioSourceExperimental.ReverbReach;
			}
			set
			{
				this._metaXRAudioSourceExperimental.ReverbReach = value;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x001B2C15 File Offset: 0x001B0E15
		// (set) Token: 0x060057ED RID: 22509 RVA: 0x001B2C22 File Offset: 0x001B0E22
		public override float VolumetricRadius
		{
			get
			{
				return this._metaXRAudioSourceExperimental.VolumetricRadius;
			}
			set
			{
				this._metaXRAudioSourceExperimental.VolumetricRadius = value;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060057EE RID: 22510 RVA: 0x001B2C30 File Offset: 0x001B0E30
		// (set) Token: 0x060057EF RID: 22511 RVA: 0x001B2C3D File Offset: 0x001B0E3D
		public override bool DirectSoundEnabled
		{
			get
			{
				return this._metaXRAudioSourceExperimental.DirectSoundEnabled;
			}
			set
			{
				this._metaXRAudioSourceExperimental.DirectSoundEnabled = value;
			}
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x001B2C4B File Offset: 0x001B0E4B
		public override void UpdateParameters()
		{
			this._metaXRAudioSource.UpdateParameters();
			this._metaXRAudioSourceExperimental.UpdateParameters();
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x003E5608 File Offset: 0x003E3808
		public override void Awake()
		{
			base.Awake();
			if (this._metaXRAudioSource == null)
			{
				this._metaXRAudioSource = base.GetComponent<MetaXRAudioSource>();
			}
			if (this._metaXRAudioSourceExperimental == null)
			{
				this._metaXRAudioSourceExperimental = base.GetComponent<MetaXRAudioSourceExperimentalFeatures>();
			}
			this._metaXRAudioSource.Init();
			this._metaXRAudioSourceExperimental.Init();
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x001B2C63 File Offset: 0x001B0E63
		public override void SetActive(bool active)
		{
			if (this.bool_0 == active)
			{
				return;
			}
			this._metaXRAudioSource.enabled = active;
			this._metaXRAudioSourceExperimental.enabled = active;
			if (active)
			{
				this.UpdateParameters();
			}
			this.bool_0 = active;
		}

		// Token: 0x060057F3 RID: 22515 RVA: 0x003E565C File Offset: 0x003E385C
		public override void SetParameters(AudioGroupPreset preset)
		{
			if (this._metaXRAudioSource == null)
			{
				return;
			}
			if (!this._metaXRAudioSource.isActiveAndEnabled)
			{
				this._metaXRAudioSource.enabled = true;
			}
			this._metaXRAudioSource.EnableSpatialization = preset.SteamSpatialize;
			this._metaXRAudioSourceExperimental.VolumetricRadius = preset.OcclusionSourceRadius;
			this._metaXRAudioSourceExperimental.DirectivityPattern = preset.DirectivityPatternType;
			this._metaXRAudioSourceExperimental.DirectivityIntensity = preset.DirectivityIntensity;
			this._metaXRAudioSourceExperimental.HrtfIntensity = preset.HrtfIntensity;
			this._metaXRAudioSource.EnableAcoustics = preset.acousticSettings.mono.enabledReverb;
			this._metaXRAudioSource.ReverbSendDb = preset.acousticSettings.mono.reverbSendDb;
			this._metaXRAudioSourceExperimental.EarlyReflectionsSendDb = preset.acousticSettings.mono.earlyReflectionsSendDb;
			this._metaXRAudioSourceExperimental.ReverbReach = preset.acousticSettings.mono.reverbReach;
			this._metaXRAudioSource.UpdateParameters();
		}

		// Token: 0x060057F4 RID: 22516 RVA: 0x001B2C97 File Offset: 0x001B0E97
		public override void ManualUpdate()
		{
			if (this.bool_0 && base.gameObject.activeInHierarchy)
			{
				this._metaXRAudioSource.ManualUpdate();
				this._metaXRAudioSourceExperimental.ManualUpdate();
				return;
			}
		}

		// Token: 0x04004D23 RID: 19747
		[SerializeField]
		private MetaXRAudioSource _metaXRAudioSource;

		// Token: 0x04004D24 RID: 19748
		[SerializeField]
		private MetaXRAudioSourceExperimentalFeatures _metaXRAudioSourceExperimental;

		// Token: 0x04004D25 RID: 19749
		private bool bool_0 = true;
	}
}
