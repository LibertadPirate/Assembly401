using System;
using MultiFlare;
using UnityEngine;

// Token: 0x020009AC RID: 2476
public struct GStruct76
{
	// Token: 0x0600511B RID: 20763 RVA: 0x001AE126 File Offset: 0x001AC326
	public GStruct76(FlareLight flareLight)
	{
		this.Alpha = flareLight.Alpha;
		this.Scale = flareLight.Scale;
		this.Enabled = flareLight.Enabled;
		this.WorldPos = flareLight.transform.position;
	}

	// Token: 0x040047C6 RID: 18374
	public float Alpha;

	// Token: 0x040047C7 RID: 18375
	public float Scale;

	// Token: 0x040047C8 RID: 18376
	public bool Enabled;

	// Token: 0x040047C9 RID: 18377
	public Vector3 WorldPos;
}
