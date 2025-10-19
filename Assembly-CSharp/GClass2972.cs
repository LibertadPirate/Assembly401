using System;
using EFT.ClientItems.ClientSpecItems;
using UnityEngine;

// Token: 0x020017A0 RID: 6048
public class GClass2972 : GInterface323
{
	// Token: 0x0600BF31 RID: 48945 RVA: 0x001F6CA0 File Offset: 0x001F4EA0
	public void Initialize(GameObject gameObject)
	{
		this.RadioTransmitterView_0 = gameObject.GetComponentInChildren<RadioTransmitterView>();
		this.RadioTransmitterView_0.InitializeOnlyView();
	}

	// Token: 0x0600BF32 RID: 48946 RVA: 0x001F6CB9 File Offset: 0x001F4EB9
	public void UpdateData(GStruct337 observedUsableItemUpdatedData)
	{
		RadioTransmitterView radioTransmitterView_ = this.RadioTransmitterView_0;
		if (radioTransmitterView_ == null)
		{
			return;
		}
		radioTransmitterView_.UpdateStatus(observedUsableItemUpdatedData.RadioTransmitterStatus);
	}

	// Token: 0x0600BF33 RID: 48947 RVA: 0x001F6CD1 File Offset: 0x001F4ED1
	public void Disable()
	{
		RadioTransmitterView radioTransmitterView_ = this.RadioTransmitterView_0;
		if (radioTransmitterView_ == null)
		{
			return;
		}
		radioTransmitterView_.Disable();
	}

	// Token: 0x0400980E RID: 38926
	[NonSerialized]
	public RadioTransmitterView RadioTransmitterView_0;
}
