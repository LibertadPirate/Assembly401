using System;
using EFT.ActiveHeadphones;

// Token: 0x020019A0 RID: 6560
public class HeadphonesTemplateClass : EquipmentTemplateClass
{
	// Token: 0x0600C9A0 RID: 51616 RVA: 0x001FD1D2 File Offset: 0x001FB3D2
	public EQBand GetEQBand1()
	{
		return new EQBand(this.EQBand1Frequency, this.EQBand1Gain, this.EQBand1Q);
	}

	// Token: 0x0600C9A1 RID: 51617 RVA: 0x001FD1EB File Offset: 0x001FB3EB
	public EQBand GetEQBand2()
	{
		return new EQBand(this.EQBand2Frequency, this.EQBand2Gain, this.EQBand2Q);
	}

	// Token: 0x0600C9A2 RID: 51618 RVA: 0x001FD204 File Offset: 0x001FB404
	public EQBand GetEQBand3()
	{
		return new EQBand(this.EQBand3Frequency, this.EQBand3Gain, this.EQBand3Q);
	}

	// Token: 0x04009DBB RID: 40379
	public float RolloffMultiplier = 1f;

	// Token: 0x04009DBC RID: 40380
	public float GunsCompressorSendLevel = -80f;

	// Token: 0x04009DBD RID: 40381
	public float ClientPlayerCompressorSendLevel = -80f;

	// Token: 0x04009DBE RID: 40382
	public float ObservedPlayerCompressorSendLevel = -80f;

	// Token: 0x04009DBF RID: 40383
	public float NpcCompressorSendLevel = -80f;

	// Token: 0x04009DC0 RID: 40384
	public float EnvTechnicalCompressorSendLevel = -80f;

	// Token: 0x04009DC1 RID: 40385
	public float EnvNatureCompressorSendLevel = -80f;

	// Token: 0x04009DC2 RID: 40386
	public float EnvCommonCompressorSendLevel = -80f;

	// Token: 0x04009DC3 RID: 40387
	public float AmbientCompressorSendLevel = -80f;

	// Token: 0x04009DC4 RID: 40388
	public float EffectsReturnsCompressorSendLevel = -80f;

	// Token: 0x04009DC5 RID: 40389
	public float HeadphonesMixerVolume;

	// Token: 0x04009DC6 RID: 40390
	public float AmbientVolume;

	// Token: 0x04009DC7 RID: 40391
	public float DryVolume;

	// Token: 0x04009DC8 RID: 40392
	public float EffectsReturnsGroupVolume;

	// Token: 0x04009DC9 RID: 40393
	public float Distortion;

	// Token: 0x04009DCA RID: 40394
	public float CompressorThreshold;

	// Token: 0x04009DCB RID: 40395
	public float CompressorAttack;

	// Token: 0x04009DCC RID: 40396
	public float CompressorRelease;

	// Token: 0x04009DCD RID: 40397
	public float CompressorGain;

	// Token: 0x04009DCE RID: 40398
	public int HighpassFreq = 100;

	// Token: 0x04009DCF RID: 40399
	public float HighpassResonance;

	// Token: 0x04009DD0 RID: 40400
	public int LowpassFreq = 22000;

	// Token: 0x04009DD1 RID: 40401
	public float EQBand1Frequency = 200f;

	// Token: 0x04009DD2 RID: 40402
	public float EQBand1Gain = 1f;

	// Token: 0x04009DD3 RID: 40403
	public float EQBand1Q = 1f;

	// Token: 0x04009DD4 RID: 40404
	public float EQBand2Frequency = 1000f;

	// Token: 0x04009DD5 RID: 40405
	public float EQBand2Gain = 1f;

	// Token: 0x04009DD6 RID: 40406
	public float EQBand2Q = 1f;

	// Token: 0x04009DD7 RID: 40407
	public float EQBand3Frequency = 8000f;

	// Token: 0x04009DD8 RID: 40408
	public float EQBand3Gain = 1f;

	// Token: 0x04009DD9 RID: 40409
	public float EQBand3Q = 1f;
}
