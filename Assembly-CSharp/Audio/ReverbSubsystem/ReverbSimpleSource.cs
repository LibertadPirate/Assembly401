using System;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ReverbSubsystem
{
	// Token: 0x02000A61 RID: 2657
	public class ReverbSimpleSource : SimpleSource
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06005572 RID: 21874 RVA: 0x001B1302 File Offset: 0x001AF502
		// (set) Token: 0x06005573 RID: 21875 RVA: 0x001B130A File Offset: 0x001AF50A
		public override bool Loop
		{
			get
			{
				return base.Loop;
			}
			set
			{
				this._reverbSource.loop = value;
				base.Loop = value;
			}
		}

		// Token: 0x06005574 RID: 21876 RVA: 0x001B131F File Offset: 0x001AF51F
		public override void Init()
		{
			this.gclass885_0 = new GClass885();
			base.Init();
		}

		// Token: 0x06005575 RID: 21877 RVA: 0x001B1332 File Offset: 0x001AF532
		public override void SetActive(bool active)
		{
			base.SetActive(active);
			this._reverbSource.enabled = false;
			this._reverbSource.clip = null;
			this._spatializer.SetActive(false);
		}

		// Token: 0x06005576 RID: 21878 RVA: 0x003DC920 File Offset: 0x003DAB20
		public override void SetPreset(AudioGroupPreset preset)
		{
			base.SetPreset(preset);
			this._reverbSource.rolloffMode = AudioRolloffMode.Custom;
			this._reverbSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, preset.SoundRolloff);
			this._spatializer.EnableSpatialization = true;
			this._spatializer.ReverbReach = preset.acousticSettings.stereo.reverbReach;
			this._spatializer.VolumetricRadius = preset.OcclusionSourceRadius;
			this._spatializer.ReverbSendDB = preset.acousticSettings.stereo.reverbSendDb;
			this._spatializer.EarlyReflectionsSendDB = preset.acousticSettings.stereo.earlyReflectionsSendDb;
			this._spatializer.DirectSoundEnabled = false;
			this.bool_0 = preset.acousticSettings.enabledPrewarm;
			this.UpdateParameters();
		}

		// Token: 0x06005577 RID: 21879 RVA: 0x001B135F File Offset: 0x001AF55F
		public override void SetPriority(int priority)
		{
			this._reverbSource.priority = priority;
			base.SetPriority(priority);
		}

		// Token: 0x06005578 RID: 21880 RVA: 0x001B1374 File Offset: 0x001AF574
		public override void SetMixerGroup(AudioMixerGroup mixerGroup)
		{
			this._reverbSource.outputAudioMixerGroup = mixerGroup;
			base.SetMixerGroup(mixerGroup);
		}

		// Token: 0x06005579 RID: 21881 RVA: 0x003DC9E4 File Offset: 0x003DABE4
		public override void Play(AudioClip clip1, AudioClip clip2, float balance, float volume = 1f, bool forceStereo = false, bool oneShot = true)
		{
			if (!base.CanPlay)
			{
				return;
			}
			if (this.EnableSpatialization && this.bool_0)
			{
				this.gclass885_0.PlayPrewarmSound(this.source1);
			}
			base.Play(clip1, clip2, balance, volume, forceStereo, oneShot);
			if (!this.EnableReverb || (!forceStereo && this.EnableSpatialization))
			{
				this._reverbSource.enabled = false;
				this._spatializer.SetActive(false);
				return;
			}
			this.method_10();
			this._reverbSource.maxDistance = this.source1.maxDistance;
			this._reverbSource.volume = this.source1.volume;
			if (!oneShot && clip1 != null)
			{
				this._reverbSource.clip = clip1;
				this._reverbSource.Play();
				return;
			}
			if (clip2 != null && clip1 != null)
			{
				this._reverbSource.PlayOneShot(clip1, volume * balance);
				this._reverbSource.PlayOneShot(clip2, volume * (1f - balance));
				return;
			}
			if (clip1 != null)
			{
				this._reverbSource.PlayOneShot(clip1, volume);
				return;
			}
			if (clip2 != null)
			{
				this._reverbSource.PlayOneShot(clip2, volume);
			}
		}

		// Token: 0x0600557A RID: 21882 RVA: 0x001B1389 File Offset: 0x001AF589
		public override void OnStop()
		{
			this._reverbSource.Stop();
			this._reverbSource.enabled = false;
			this._reverbSource.clip = null;
			this._spatializer.SetActive(false);
			base.OnStop();
		}

		// Token: 0x0600557B RID: 21883 RVA: 0x001B13C0 File Offset: 0x001AF5C0
		public override void UpdateParameters()
		{
			this._spatializer.UpdateParameters();
			base.UpdateParameters();
		}

		// Token: 0x0600557C RID: 21884 RVA: 0x003DCB1C File Offset: 0x003DAD1C
		public void method_10()
		{
			this._reverbSource.enabled = true;
			this._spatializer.SetActive(true);
			this._spatializer.EnableReverb = false;
			this._spatializer.DirectSoundEnabled = true;
			this._spatializer.UpdateParameters();
			if (this.bool_0)
			{
				this.gclass885_0.PlayPrewarmSound(this._reverbSource);
			}
			this._spatializer.EnableReverb = true;
			this._spatializer.DirectSoundEnabled = false;
			this._spatializer.UpdateParameters();
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x001B13D3 File Offset: 0x001AF5D3
		public override void UpdateSourceVolume(float speed = 1f)
		{
			base.UpdateSourceVolume(speed);
			this._reverbSource.volume = this.source1.volume;
		}

		// Token: 0x04004B6E RID: 19310
		[SerializeField]
		private AudioSource _reverbSource;

		// Token: 0x04004B6F RID: 19311
		[SerializeField]
		private BaseSpatialAudioSource _spatializer;

		// Token: 0x04004B70 RID: 19312
		private GClass885 gclass885_0;

		// Token: 0x04004B71 RID: 19313
		private bool bool_0;
	}
}
