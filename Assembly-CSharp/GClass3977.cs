using System;
using UnityEngine;

// Token: 0x020020FA RID: 8442
public class GClass3977
{
	// Token: 0x0601081B RID: 67611 RVA: 0x0022BC02 File Offset: 0x00229E02
	public void Start(float armingTime)
	{
		this.Float_0 = armingTime;
		this.Bool_0 = false;
		this.Float_1 = Time.realtimeSinceStartup;
		this.Float_2 = Time.realtimeSinceStartup - this.Float_1;
	}

	// Token: 0x0601081C RID: 67612 RVA: 0x0022BC2F File Offset: 0x00229E2F
	public bool IsArmed()
	{
		return this.Bool_0;
	}

	// Token: 0x0601081D RID: 67613 RVA: 0x0022BC37 File Offset: 0x00229E37
	public void Update()
	{
		this.Float_2 = Time.realtimeSinceStartup - this.Float_1;
		if (this.Float_2 >= this.Float_0)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x0400CB54 RID: 52052
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400CB55 RID: 52053
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CB56 RID: 52054
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400CB57 RID: 52055
	[NonSerialized]
	public float Float_2;
}
