using System;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ReverbSubsystem
{
	// Token: 0x02000A62 RID: 2658
	public class ReverbSuperSource : SuperSource
	{
		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600557F RID: 21887 RVA: 0x001B13FA File Offset: 0x001AF5FA
		// (set) Token: 0x06005580 RID: 21888 RVA: 0x001B1402 File Offset: 0x001AF602
		public override bool Loop
		{
			get
			{
				return base.Loop;
			}
			set
			{
				this._reverbSourceA.loop = value;
				this._reverbSourceB.loop = value;
				base.Loop = value;
			}
		}

		// Token: 0x06005581 RID: 21889 RVA: 0x001B1423 File Offset: 0x001AF623
		public override void Init()
		{
			this.gclass885_0 = new GClass885();
			base.Init();
		}

		// Token: 0x06005582 RID: 21890 RVA: 0x003DCBA0 File Offset: 0x003DADA0
		public override void SetActive(bool active)
		{
			base.SetActive(active);
			Behaviour reverbSourceA = this._reverbSourceA;
			this._reverbSourceB.enabled = false;
			reverbSourceA.enabled = false;
			this._spatializerA.SetActive(false);
			this._spatializerB.SetActive(false);
			this._reverbSourceA.clip = (this._reverbSourceB.clip = null);
		}

		// Token: 0x06005583 RID: 21891 RVA: 0x001B1436 File Offset: 0x001AF636
		public override void SetPreset(AudioGroupPreset preset)
		{
			base.SetPreset(preset);
			this.method_12(this._reverbSourceA, this._spatializerA, preset);
			this.method_12(this._reverbSourceB, this._spatializerB, preset);
			this.bool_0 = preset.acousticSettings.enabledPrewarm;
		}

		// Token: 0x06005584 RID: 21892 RVA: 0x003DCC00 File Offset: 0x003DAE00
		public override void SetMixerGroup(AudioMixerGroup mixerGroup)
		{
			AudioSource reverbSourceA = this._reverbSourceA;
			this._reverbSourceB.outputAudioMixerGroup = mixerGroup;
			reverbSourceA.outputAudioMixerGroup = mixerGroup;
			base.SetMixerGroup(mixerGroup);
		}

		// Token: 0x06005585 RID: 21893 RVA: 0x003DCC30 File Offset: 0x003DAE30
		public override void SetPriority(int priority)
		{
			AudioSource reverbSourceA = this._reverbSourceA;
			this._reverbSourceB.priority = priority;
			reverbSourceA.priority = priority;
			base.SetPriority(priority);
		}

		// Token: 0x06005586 RID: 21894 RVA: 0x003DCC60 File Offset: 0x003DAE60
		public void method_12(AudioSource source, BaseSpatialAudioSource spatializer, AudioGroupPreset preset)
		{
			source.rolloffMode = AudioRolloffMode.Custom;
			source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, preset.SoundRolloff);
			spatializer.EnableSpatialization = true;
			spatializer.VolumetricRadius = preset.OcclusionSourceRadius;
			spatializer.ReverbSendDB = preset.acousticSettings.stereo.reverbSendDb;
			spatializer.EarlyReflectionsSendDB = preset.acousticSettings.stereo.earlyReflectionsSendDb;
			spatializer.ReverbReach = preset.acousticSettings.stereo.reverbReach;
			spatializer.DirectSoundEnabled = false;
			spatializer.UpdateParameters();
		}

		// Token: 0x06005587 RID: 21895 RVA: 0x003DCCE4 File Offset: 0x003DAEE4
		public override void PlayScheduled(double time)
		{
			if (this.bool_0 && this.EnableSpatialization)
			{
				this.gclass885_0.PlayPrewarmSound(this.source1);
				this.gclass885_0.PlayPrewarmSound(this.source2);
			}
			base.PlayScheduled(time);
			if (this.EnableReverb && !this.EnableSpatialization)
			{
				this.method_14(this._reverbSourceA, this._spatializerA);
				this.method_14(this._reverbSourceB, this._spatializerB);
				this.method_13(this._reverbSourceA, this.source1, time);
				this.method_13(this._reverbSourceB, this.source2, time);
				return;
			}
			Behaviour reverbSourceA = this._reverbSourceA;
			this._reverbSourceB.enabled = false;
			reverbSourceA.enabled = false;
			this._spatializerA.SetActive(false);
			this._spatializerB.SetActive(false);
		}

		// Token: 0x06005588 RID: 21896 RVA: 0x001B1476 File Offset: 0x001AF676
		public void method_13(AudioSource reverbSource, AudioSource donorSource, double time)
		{
			if (donorSource.clip == null)
			{
				return;
			}
			reverbSource.maxDistance = donorSource.maxDistance;
			reverbSource.volume = donorSource.volume;
			reverbSource.clip = donorSource.clip;
			reverbSource.PlayScheduled(time);
		}

		// Token: 0x06005589 RID: 21897 RVA: 0x001B14B2 File Offset: 0x001AF6B2
		public override void SetScheduledEndTime(double time)
		{
			this._reverbSourceA.SetScheduledEndTime(time);
			this._reverbSourceB.SetScheduledEndTime(time);
			base.SetScheduledEndTime(time);
		}

		// Token: 0x0600558A RID: 21898 RVA: 0x001B14D3 File Offset: 0x001AF6D3
		public override void SetPitch(float p)
		{
			this._reverbSourceA.pitch = p;
			this._reverbSourceB.pitch = p;
			base.SetPitch(p);
		}

		// Token: 0x0600558B RID: 21899 RVA: 0x003DCDB8 File Offset: 0x003DAFB8
		public override void OnStop()
		{
			this._reverbSourceA.Stop();
			this._reverbSourceB.Stop();
			Behaviour reverbSourceA = this._reverbSourceA;
			this._reverbSourceB.enabled = false;
			reverbSourceA.enabled = false;
			this._spatializerA.SetActive(false);
			this._spatializerB.SetActive(false);
			this._reverbSourceA.clip = (this._reverbSourceB.clip = null);
			base.OnStop();
		}

		// Token: 0x0600558C RID: 21900 RVA: 0x001B14F4 File Offset: 0x001AF6F4
		public override void Balance(float p)
		{
			base.Balance(p);
			this._reverbSourceA.volume = this.PreOcclusionVolume;
			this._reverbSourceB.volume = 1f - this.PreOcclusionVolume;
		}

		// Token: 0x0600558D RID: 21901 RVA: 0x003DCE2C File Offset: 0x003DB02C
		public void method_14(AudioSource source, BaseSpatialAudioSource spatializer)
		{
			source.enabled = true;
			spatializer.SetActive(true);
			spatializer.EnableReverb = false;
			spatializer.DirectSoundEnabled = true;
			spatializer.UpdateParameters();
			if (this.bool_0)
			{
				this.gclass885_0.PlayPrewarmSound(source);
			}
			spatializer.EnableReverb = true;
			spatializer.DirectSoundEnabled = false;
			spatializer.UpdateParameters();
		}

		// Token: 0x04004B72 RID: 19314
		[SerializeField]
		private AudioSource _reverbSourceA;

		// Token: 0x04004B73 RID: 19315
		[SerializeField]
		private AudioSource _reverbSourceB;

		// Token: 0x04004B74 RID: 19316
		[SerializeField]
		private BaseSpatialAudioSource _spatializerA;

		// Token: 0x04004B75 RID: 19317
		[SerializeField]
		private BaseSpatialAudioSource _spatializerB;

		// Token: 0x04004B76 RID: 19318
		private GClass885 gclass885_0;

		// Token: 0x04004B77 RID: 19319
		private bool bool_0;
	}
}
