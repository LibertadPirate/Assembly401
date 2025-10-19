using System;
using EFT.InventoryLogic;

// Token: 0x02001537 RID: 5431
public class GClass2596 : GInterface463
{
	// Token: 0x0600AC8E RID: 44174 RVA: 0x001EAB10 File Offset: 0x001E8D10
	public HeadphonesTemplateClass GetHeadphonesTemplateByDeaf(EDeafStrength deafStrength)
	{
		if (deafStrength == EDeafStrength.High)
		{
			return this.StrongMute;
		}
		if (deafStrength != EDeafStrength.Low)
		{
			return this.Default;
		}
		return this.LowMute;
	}

	// Token: 0x04008ACA RID: 35530
	public readonly HeadphonesTemplateClass Default = new HeadphonesTemplateClass
	{
		ShortName = "Default",
		GunsCompressorSendLevel = -80f,
		ClientPlayerCompressorSendLevel = -80f,
		ObservedPlayerCompressorSendLevel = -80f,
		NpcCompressorSendLevel = -80f,
		EnvTechnicalCompressorSendLevel = -80f,
		EnvNatureCompressorSendLevel = -80f,
		EnvCommonCompressorSendLevel = -80f,
		AmbientCompressorSendLevel = -80f,
		HeadphonesMixerVolume = -80f,
		EffectsReturnsCompressorSendLevel = -80f,
		DryVolume = 0f,
		AmbientVolume = 0f,
		CompressorAttack = 0f,
		CompressorGain = 0f,
		CompressorRelease = 0f,
		CompressorThreshold = 0f,
		Distortion = 0f,
		HighpassResonance = 1f,
		HighpassFreq = 60,
		LowpassFreq = 22000,
		EffectsReturnsGroupVolume = 0f,
		EQBand1Gain = 1f,
		EQBand2Gain = 1f,
		EQBand3Gain = 1f
	};

	// Token: 0x04008ACB RID: 35531
	public readonly HeadphonesTemplateClass LowMute = new HeadphonesTemplateClass
	{
		ShortName = "LowMute",
		GunsCompressorSendLevel = 0f,
		ClientPlayerCompressorSendLevel = -1f,
		ObservedPlayerCompressorSendLevel = 0f,
		NpcCompressorSendLevel = 0f,
		EnvTechnicalCompressorSendLevel = -2f,
		EnvNatureCompressorSendLevel = -2f,
		EnvCommonCompressorSendLevel = 0f,
		AmbientCompressorSendLevel = -2f,
		EffectsReturnsCompressorSendLevel = -80f,
		HeadphonesMixerVolume = -3f,
		DryVolume = -50f,
		AmbientVolume = -50f,
		CompressorAttack = 0f,
		CompressorGain = 0f,
		CompressorRelease = 0f,
		CompressorThreshold = 0f,
		Distortion = 0f,
		HighpassResonance = 1f,
		HighpassFreq = 60,
		LowpassFreq = 21000,
		EffectsReturnsGroupVolume = -5f,
		EQBand1Gain = 1f,
		EQBand2Gain = 1f,
		EQBand3Gain = 1f
	};

	// Token: 0x04008ACC RID: 35532
	public readonly HeadphonesTemplateClass StrongMute = new HeadphonesTemplateClass
	{
		ShortName = "StrongMute",
		GunsCompressorSendLevel = 0f,
		ClientPlayerCompressorSendLevel = -1f,
		ObservedPlayerCompressorSendLevel = 0f,
		NpcCompressorSendLevel = 0f,
		EnvTechnicalCompressorSendLevel = -2f,
		EnvNatureCompressorSendLevel = -2f,
		EnvCommonCompressorSendLevel = 0f,
		AmbientCompressorSendLevel = -5f,
		EffectsReturnsCompressorSendLevel = -80f,
		HeadphonesMixerVolume = -5f,
		DryVolume = -50f,
		AmbientVolume = -50f,
		CompressorAttack = 0f,
		CompressorGain = 0f,
		CompressorRelease = 0f,
		CompressorThreshold = 0f,
		Distortion = 0f,
		HighpassResonance = 1.1f,
		HighpassFreq = 60,
		LowpassFreq = 18000,
		EffectsReturnsGroupVolume = -7f,
		EQBand1Gain = 1f,
		EQBand2Gain = 1f,
		EQBand3Gain = 1f
	};
}
