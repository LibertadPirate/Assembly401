using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200139D RID: 5021
	[RequireComponent(typeof(AudioArray))]
	public class AreaLevelAudio : MonoBehaviour
	{
		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x0600A059 RID: 41049 RVA: 0x001E2983 File Offset: 0x001E0B83
		// (set) Token: 0x0600A05A RID: 41050 RVA: 0x001E298B File Offset: 0x001E0B8B
		public EAreaStatus AreaStatus
		{
			get
			{
				return this.eareaStatus_0;
			}
			set
			{
				this.method_0(this.elightStatus_0, value);
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x0600A05C RID: 41052 RVA: 0x001E29A9 File Offset: 0x001E0BA9
		// (set) Token: 0x0600A05B RID: 41051 RVA: 0x001E299A File Offset: 0x001E0B9A
		public ELightStatus LightStatus
		{
			get
			{
				return this.elightStatus_0;
			}
			set
			{
				this.method_0(value, this.eareaStatus_0);
			}
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x0600A05D RID: 41053 RVA: 0x001E29B1 File Offset: 0x001E0BB1
		public AudioArray AudioArray_0
		{
			get
			{
				if (this.audioArray_0 == null)
				{
					this.audioArray_0 = base.gameObject.GetComponent<AudioArray>();
				}
				return this.audioArray_0;
			}
		}

		// Token: 0x0600A05E RID: 41054 RVA: 0x001E29D8 File Offset: 0x001E0BD8
		public void Init(RelatedSounds soundsData, ELightStatus lightStatus = ELightStatus.None, EAreaStatus areaStatus = EAreaStatus.NotSet)
		{
			this.relatedSounds_0 = soundsData;
			this.elightStatus_0 = lightStatus;
			this.eareaStatus_0 = areaStatus;
			this.audioSequence_0 = soundsData.WorkingSequence;
		}

		// Token: 0x0600A05F RID: 41055 RVA: 0x004E16E4 File Offset: 0x004DF8E4
		public void Resume()
		{
			ELightStatus lightStatus = this.elightStatus_0;
			EAreaStatus areaStatus = this.eareaStatus_0;
			this.method_1();
			this.method_0(lightStatus, areaStatus);
		}

		// Token: 0x0600A060 RID: 41056 RVA: 0x004E1710 File Offset: 0x004DF910
		public void Select()
		{
			EAreaActivityType soundType = EAreaActivityType.Select;
			EAreaStatus eareaStatus = this.eareaStatus_0;
			if (eareaStatus != EAreaStatus.Constructing)
			{
				if (eareaStatus == EAreaStatus.Upgrading)
				{
					soundType = EAreaActivityType.UpgradeBegin;
				}
			}
			else
			{
				soundType = EAreaActivityType.ConstructionBegin;
			}
			this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(soundType), false, null);
		}

		// Token: 0x0600A061 RID: 41057 RVA: 0x004E1750 File Offset: 0x004DF950
		public void LevelChanged(bool silent)
		{
			AreaLevelAudio.Struct612 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.areaLevelAudio_0 = this;
			@struct.silent = silent;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AreaLevelAudio.Struct612>(ref @struct);
		}

		// Token: 0x0600A062 RID: 41058 RVA: 0x001E29FB File Offset: 0x001E0BFB
		public void PlayOneShot(AudioClip sound, bool volumetric)
		{
			this.AudioArray_0.PlayOneShot(sound, volumetric, null);
		}

		// Token: 0x0600A063 RID: 41059 RVA: 0x001E2A0B File Offset: 0x001E0C0B
		public void PlayOneShot(EAreaActivityType soundType, bool volumetric)
		{
			this.PlayOneShot(this.relatedSounds_0.GetSound(soundType), volumetric);
		}

		// Token: 0x0600A064 RID: 41060 RVA: 0x004E1790 File Offset: 0x004DF990
		public void method_0(ELightStatus lightStatus, EAreaStatus areaStatus)
		{
			if (this.elightStatus_0 == lightStatus && this.eareaStatus_0 == areaStatus)
			{
				return;
			}
			this.eareaStatus_1 = this.eareaStatus_0;
			this.elightStatus_1 = this.elightStatus_0;
			this.eareaStatus_0 = areaStatus;
			this.elightStatus_0 = lightStatus;
			if (this.eareaStatus_1 != this.eareaStatus_0 && this.eareaStatus_1 != EAreaStatus.NotSet)
			{
				switch (this.eareaStatus_0)
				{
				case EAreaStatus.Constructing:
					this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(EAreaActivityType.ConstructionBegin), false, null);
					break;
				case EAreaStatus.ReadyToInstallConstruct:
					this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(EAreaActivityType.ConstructionComplete), false, null);
					break;
				case EAreaStatus.Upgrading:
					this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(EAreaActivityType.UpgradeBegin), false, null);
					break;
				case EAreaStatus.ReadyToInstallUpgrade:
					this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(EAreaActivityType.UpgradeComplete), false, null);
					break;
				}
			}
			if (this.elightStatus_1 == this.elightStatus_0)
			{
				return;
			}
			bool flag = this.elightStatus_0 == ELightStatus.Working;
			if (this.elightStatus_1 != ELightStatus.None)
			{
				EAudioSequenceType sequenceType = flag ? EAudioSequenceType.OnWorking : EAudioSequenceType.OffDisabled;
				EAreaActivityType soundType = flag ? EAreaActivityType.TurnOn : EAreaActivityType.TurnOff;
				this.AudioArray_0.PlaySequence(this.audioSequence_0, sequenceType, true, null);
				this.AudioArray_0.PlayOneShot(this.relatedSounds_0.GetSound(soundType), false, null);
				return;
			}
			this.AudioArray_0.PlaySequence(this.audioSequence_0, flag ? EAudioSequenceType.Working : EAudioSequenceType.Disabled, true, null);
		}

		// Token: 0x0600A065 RID: 41061 RVA: 0x001E2A20 File Offset: 0x001E0C20
		public void method_1()
		{
			this.elightStatus_0 = ELightStatus.None;
			this.eareaStatus_0 = EAreaStatus.NotSet;
		}

		// Token: 0x0600A066 RID: 41062 RVA: 0x001E2A30 File Offset: 0x001E0C30
		public void Pause()
		{
			this.AudioArray_0.Stop(true);
		}

		// Token: 0x040082E7 RID: 33511
		private RelatedSounds relatedSounds_0;

		// Token: 0x040082E8 RID: 33512
		private EAreaStatus eareaStatus_0;

		// Token: 0x040082E9 RID: 33513
		private EAreaStatus eareaStatus_1;

		// Token: 0x040082EA RID: 33514
		private ELightStatus elightStatus_0;

		// Token: 0x040082EB RID: 33515
		private ELightStatus elightStatus_1;

		// Token: 0x040082EC RID: 33516
		private AudioSequence audioSequence_0;

		// Token: 0x040082ED RID: 33517
		private AudioArray audioArray_0;
	}
}
