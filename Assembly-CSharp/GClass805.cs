using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200067B RID: 1659
public class GClass805
{
	// Token: 0x17000929 RID: 2345
	// (get) Token: 0x06003738 RID: 14136 RVA: 0x0019B7E8 File Offset: 0x001999E8
	// (set) Token: 0x06003739 RID: 14137 RVA: 0x0019B7F0 File Offset: 0x001999F0
	public float Time { get; set; }

	// Token: 0x0600373A RID: 14138 RVA: 0x0019B7F9 File Offset: 0x001999F9
	public GClass805(float init, float tolerance, float time)
	{
		this.Time = time;
		this.Float_2 = init;
		this.Float_1 = tolerance;
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x00348684 File Offset: 0x00346884
	public float Calculate(float targetValue)
	{
		this.Float_2 = Mathf.SmoothDamp(this.Float_2, targetValue, ref this.Float_3, this.Time);
		if (Mathf.Abs(this.Float_2 - targetValue) < this.Float_1)
		{
			this.Float_2 = targetValue;
			this.Float_3 = 0f;
		}
		return this.Float_2;
	}

	// Token: 0x1700092A RID: 2346
	// (get) Token: 0x0600373C RID: 14140 RVA: 0x0019B816 File Offset: 0x00199A16
	public float Value
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x04002BDA RID: 11226
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002BDB RID: 11227
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002BDC RID: 11228
	[NonSerialized]
	public float Float_2;

	// Token: 0x04002BDD RID: 11229
	[NonSerialized]
	public float Float_3;
}
