using System;
using EFT.ActiveHeadphones;
using UnityEngine;

namespace Audio.ActiveHeadphones.Debug
{
	// Token: 0x02000B95 RID: 2965
	[Serializable]
	public class EditorHeadphonesTemplate
	{
		// Token: 0x06005CE0 RID: 23776 RVA: 0x003F49E8 File Offset: 0x003F2BE8
		public EditorHeadphonesTemplate Clone()
		{
			return new EditorHeadphonesTemplate
			{
				Name = this.Name,
				HeadphonesType = this.HeadphonesType,
				GunsCompressorSendLevel = this.GunsCompressorSendLevel,
				ClientPlayerCompressorSendLevel = this.ClientPlayerCompressorSendLevel,
				ObservedPlayerCompressorSendLevel = this.ObservedPlayerCompressorSendLevel,
				NpcCompressorSendLevel = this.NpcCompressorSendLevel,
				EnvTechnicalCompressorSendLevel = this.EnvTechnicalCompressorSendLevel,
				EnvNatureCompressorSendLevel = this.EnvNatureCompressorSendLevel,
				EnvCommonCompressorSendLevel = this.EnvCommonCompressorSendLevel,
				AmbientCompressorSendLevel = this.AmbientCompressorSendLevel,
				EffectsReturnsCompressorSendLevel = this.EffectsReturnsCompressorSendLevel,
				Distortion = this.Distortion,
				CompressorThreshold = this.CompressorThreshold,
				CompressorAttack = this.CompressorAttack,
				CompressorRelease = this.CompressorRelease,
				CompressorGain = this.CompressorGain,
				HighpassFreq = this.HighpassFreq,
				LowpassFreq = this.LowpassFreq,
				HighpassResonance = this.HighpassResonance,
				HeadphonesMixerVolume = this.HeadphonesMixerVolume,
				AmbientVolume = this.AmbientVolume,
				DryVolume = this.DryVolume,
				RolloffMultiplier = this.RolloffMultiplier,
				EffectsReturnsGroupVolume = this.EffectsReturnsGroupVolume,
				EQBand1 = new EQBand(this.EQBand1.Frequency, this.EQBand1.Gain, this.EQBand1.Q),
				EQBand2 = new EQBand(this.EQBand2.Frequency, this.EQBand2.Gain, this.EQBand2.Q),
				EQBand3 = new EQBand(this.EQBand3.Frequency, this.EQBand3.Gain, this.EQBand3.Q)
			};
		}

		// Token: 0x06005CE1 RID: 23777 RVA: 0x003F4BA0 File Offset: 0x003F2DA0
		public HeadphonesTemplateClass CreateRealTemplate()
		{
			return new HeadphonesTemplateClass
			{
				GunsCompressorSendLevel = this.GunsCompressorSendLevel,
				ClientPlayerCompressorSendLevel = this.ClientPlayerCompressorSendLevel,
				ObservedPlayerCompressorSendLevel = this.ObservedPlayerCompressorSendLevel,
				NpcCompressorSendLevel = this.NpcCompressorSendLevel,
				EnvTechnicalCompressorSendLevel = this.EnvTechnicalCompressorSendLevel,
				EnvNatureCompressorSendLevel = this.EnvNatureCompressorSendLevel,
				EnvCommonCompressorSendLevel = this.EnvCommonCompressorSendLevel,
				AmbientCompressorSendLevel = this.AmbientCompressorSendLevel,
				EffectsReturnsCompressorSendLevel = this.EffectsReturnsCompressorSendLevel,
				Distortion = this.Distortion,
				CompressorThreshold = this.CompressorThreshold,
				CompressorAttack = this.CompressorAttack,
				CompressorRelease = this.CompressorRelease,
				CompressorGain = this.CompressorGain,
				HighpassFreq = this.HighpassFreq,
				LowpassFreq = this.LowpassFreq,
				HighpassResonance = this.HighpassResonance,
				HeadphonesMixerVolume = this.HeadphonesMixerVolume,
				AmbientVolume = this.AmbientVolume,
				DryVolume = this.DryVolume,
				RolloffMultiplier = this.RolloffMultiplier,
				EffectsReturnsGroupVolume = this.EffectsReturnsGroupVolume,
				EQBand1Frequency = this.EQBand1.Frequency,
				EQBand1Gain = this.EQBand1.Gain,
				EQBand1Q = this.EQBand1.Q,
				EQBand2Frequency = this.EQBand2.Frequency,
				EQBand2Gain = this.EQBand2.Gain,
				EQBand2Q = this.EQBand2.Q,
				EQBand3Frequency = this.EQBand3.Frequency,
				EQBand3Gain = this.EQBand3.Gain,
				EQBand3Q = this.EQBand3.Q
			};
		}

		// Token: 0x04005218 RID: 21016
		[HideInInspector]
		public string Name;

		// Token: 0x04005219 RID: 21017
		public EHeadphonesType HeadphonesType;

		// Token: 0x0400521A RID: 21018
		public float RolloffMultiplier = 1f;

		// Token: 0x0400521B RID: 21019
		public float GunsCompressorSendLevel = -80f;

		// Token: 0x0400521C RID: 21020
		public float ClientPlayerCompressorSendLevel = -80f;

		// Token: 0x0400521D RID: 21021
		public float ObservedPlayerCompressorSendLevel = -80f;

		// Token: 0x0400521E RID: 21022
		public float NpcCompressorSendLevel = -80f;

		// Token: 0x0400521F RID: 21023
		public float EnvTechnicalCompressorSendLevel = -80f;

		// Token: 0x04005220 RID: 21024
		public float EnvNatureCompressorSendLevel = -80f;

		// Token: 0x04005221 RID: 21025
		public float EnvCommonCompressorSendLevel = -80f;

		// Token: 0x04005222 RID: 21026
		public float AmbientCompressorSendLevel = -80f;

		// Token: 0x04005223 RID: 21027
		public float EffectsReturnsCompressorSendLevel = -80f;

		// Token: 0x04005224 RID: 21028
		public float HeadphonesMixerVolume;

		// Token: 0x04005225 RID: 21029
		public float AmbientVolume;

		// Token: 0x04005226 RID: 21030
		public float DryVolume;

		// Token: 0x04005227 RID: 21031
		public float EffectsReturnsGroupVolume;

		// Token: 0x04005228 RID: 21032
		public float Distortion;

		// Token: 0x04005229 RID: 21033
		public float CompressorThreshold;

		// Token: 0x0400522A RID: 21034
		public float CompressorAttack;

		// Token: 0x0400522B RID: 21035
		public float CompressorRelease;

		// Token: 0x0400522C RID: 21036
		public float CompressorGain;

		// Token: 0x0400522D RID: 21037
		public int HighpassFreq;

		// Token: 0x0400522E RID: 21038
		public float HighpassResonance;

		// Token: 0x0400522F RID: 21039
		public int LowpassFreq = 22000;

		// Token: 0x04005230 RID: 21040
		public EQBand EQBand1 = new EQBand(200f, 1f, 1f);

		// Token: 0x04005231 RID: 21041
		public EQBand EQBand2 = new EQBand(1000f, 1f, 1f);

		// Token: 0x04005232 RID: 21042
		public EQBand EQBand3 = new EQBand(8000f, 1f, 1f);
	}
}
