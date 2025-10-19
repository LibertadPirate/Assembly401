using System;
using EFT;
using UnityEngine;

// Token: 0x0200136A RID: 4970
public class GClass2401
{
	// Token: 0x06009F3A RID: 40762 RVA: 0x001E1DA7 File Offset: 0x001DFFA7
	public GClass2401(Light greenLight, Light yellowLight, Light redLight)
	{
		this.Light_0 = greenLight;
		this.Light_1 = yellowLight;
		this.Light_2 = redLight;
	}

	// Token: 0x06009F3B RID: 40763 RVA: 0x004DE620 File Offset: 0x004DC820
	public void SetLightSignal(RadioTransmitterStatus status)
	{
		this.Light_0.enabled = false;
		this.Light_1.enabled = false;
		this.Light_2.enabled = false;
		if (status == RadioTransmitterStatus.Green)
		{
			this.Light_0.enabled = true;
			return;
		}
		if (status == RadioTransmitterStatus.Yellow)
		{
			this.Light_1.enabled = true;
			return;
		}
		this.Light_2.enabled = true;
	}

	// Token: 0x06009F3C RID: 40764 RVA: 0x001E1DC4 File Offset: 0x001DFFC4
	public void StopProcessingLightSignal()
	{
		this.Light_0.enabled = false;
		this.Light_1.enabled = false;
		this.Light_2.enabled = false;
	}

	// Token: 0x04008126 RID: 33062
	[NonSerialized]
	public Light Light_0;

	// Token: 0x04008127 RID: 33063
	[NonSerialized]
	public Light Light_1;

	// Token: 0x04008128 RID: 33064
	[NonSerialized]
	public Light Light_2;

	// Token: 0x04008129 RID: 33065
	[NonSerialized]
	public RadioTransmitterStatus RadioTransmitterStatus_0;
}
