using System;
using EFT;
using EFT.ClientItems.ClientSpecItems;
using UnityEngine;

// Token: 0x0200136B RID: 4971
public class GClass2402
{
	// Token: 0x06009F3D RID: 40765 RVA: 0x004DE680 File Offset: 0x004DC880
	public GClass2402(RadioTransmitterView rtView, Transform itemTransform, RadioTransmitterHandlerClass radioTransmitterHandler, Light greenLight, Light yellowLight, Light redLight, AudioClip greenSoundSignal, AudioClip yellowSoundSignal, AudioClip redSoundSignal)
	{
		this.Gclass2401_0 = new GClass2401(greenLight, yellowLight, redLight);
		this.Gclass2403_0 = new GClass2403(rtView, itemTransform, greenSoundSignal, yellowSoundSignal, redSoundSignal);
		if (radioTransmitterHandler == null)
		{
			return;
		}
		this.RadioTransmitterHandlerClass = radioTransmitterHandler;
		this.Transform_0 = itemTransform;
		this.RadioTransmitterStatus_0 = this.RadioTransmitterHandlerClass.RecodableComponent.Status;
		this.RadioTransmitterHandlerClass.RecodableComponent.OnRadioTransmitterStatusChanged += this.method_1;
		this.method_0();
	}

	// Token: 0x06009F3E RID: 40766 RVA: 0x004DE704 File Offset: 0x004DC904
	public void SetHandler(RadioTransmitterHandlerClass handler)
	{
		if (this.RadioTransmitterHandlerClass != null)
		{
			this.RadioTransmitterHandlerClass.RecodableComponent.OnRadioTransmitterStatusChanged -= this.method_1;
		}
		this.RadioTransmitterHandlerClass = handler;
		this.RadioTransmitterHandlerClass.RecodableComponent.OnRadioTransmitterStatusChanged += this.method_1;
		this.RadioTransmitterStatus_0 = this.RadioTransmitterHandlerClass.RecodableComponent.Status;
		this.method_0();
	}

	// Token: 0x06009F3F RID: 40767 RVA: 0x001E1DEA File Offset: 0x001DFFEA
	public void ForceSetStatus(RadioTransmitterStatus status)
	{
		this.RadioTransmitterStatus_0 = status;
		this.method_0();
	}

	// Token: 0x06009F40 RID: 40768 RVA: 0x001E1DF9 File Offset: 0x001DFFF9
	public void method_0()
	{
		this.Gclass2401_0.SetLightSignal(this.RadioTransmitterStatus_0);
		this.Gclass2403_0.SetSoundSignal(this.RadioTransmitterStatus_0);
	}

	// Token: 0x06009F41 RID: 40769 RVA: 0x001E1E1D File Offset: 0x001E001D
	public void method_1(RadioTransmitterStatus newStatus)
	{
		this.RadioTransmitterStatus_0 = newStatus;
		this.method_0();
	}

	// Token: 0x06009F42 RID: 40770 RVA: 0x001E1E2C File Offset: 0x001E002C
	public void ClearData()
	{
		this.Gclass2401_0.StopProcessingLightSignal();
		this.Gclass2403_0.StopProcessingSoundSignal();
		if (this.RadioTransmitterHandlerClass != null)
		{
			this.RadioTransmitterHandlerClass.RecodableComponent.OnRadioTransmitterStatusChanged -= this.method_1;
		}
	}

	// Token: 0x06009F43 RID: 40771 RVA: 0x001E1E68 File Offset: 0x001E0068
	public void OnEnable()
	{
		this.method_0();
	}

	// Token: 0x06009F44 RID: 40772 RVA: 0x001E1E70 File Offset: 0x001E0070
	public void OnDisable()
	{
	}

	// Token: 0x06009F45 RID: 40773 RVA: 0x001E1E72 File Offset: 0x001E0072
	public void OnDestroy()
	{
		if (this.RadioTransmitterHandlerClass != null)
		{
			this.RadioTransmitterHandlerClass.RecodableComponent.OnRadioTransmitterStatusChanged -= this.method_1;
		}
		this.Gclass2403_0.OnDestroy();
	}

	// Token: 0x0400812A RID: 33066
	[NonSerialized]
	public RadioTransmitterStatus RadioTransmitterStatus_0;

	// Token: 0x0400812B RID: 33067
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400812C RID: 33068
	[NonSerialized]
	public RadioTransmitterHandlerClass RadioTransmitterHandlerClass;

	// Token: 0x0400812D RID: 33069
	[NonSerialized]
	public GClass2401 Gclass2401_0;

	// Token: 0x0400812E RID: 33070
	[NonSerialized]
	public GClass2403 Gclass2403_0;
}
