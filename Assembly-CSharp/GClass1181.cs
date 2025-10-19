using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000B14 RID: 2836
public class GClass1181 : GInterface92
{
	// Token: 0x06005A10 RID: 23056 RVA: 0x001B445C File Offset: 0x001B265C
	public GClass1181(AudioSource source)
	{
		this.AudioSource_0 = source;
	}

	// Token: 0x17000D11 RID: 3345
	// (get) Token: 0x06005A11 RID: 23057 RVA: 0x001B446B File Offset: 0x001B266B
	// (set) Token: 0x06005A12 RID: 23058 RVA: 0x001B4473 File Offset: 0x001B2673
	public float CurrentPan { get; set; }

	// Token: 0x06005A13 RID: 23059 RVA: 0x001B447C File Offset: 0x001B267C
	public void SetPan(float value)
	{
		if (this.AudioSource_0.spatialBlend > 0f)
		{
			return;
		}
		this.AudioSource_0.panStereo = value;
		this.CurrentPan = value;
	}

	// Token: 0x04004FDB RID: 20443
	[NonSerialized]
	public AudioSource AudioSource_0;

	// Token: 0x04004FDC RID: 20444
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
