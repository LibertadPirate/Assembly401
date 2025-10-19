using System;
using EFT.Vaulting.Enums;
using UnityEngine;

// Token: 0x02001646 RID: 5702
public struct GStruct325
{
	// Token: 0x17001C88 RID: 7304
	// (get) Token: 0x0600B529 RID: 46377 RVA: 0x001EF86C File Offset: 0x001EDA6C
	public float Length
	{
		get
		{
			return this.Float_0;
		}
	}

	// Token: 0x17001C89 RID: 7305
	// (get) Token: 0x0600B52A RID: 46378 RVA: 0x001EF874 File Offset: 0x001EDA74
	public float Height
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x17001C8A RID: 7306
	// (get) Token: 0x0600B52B RID: 46379 RVA: 0x001EF87C File Offset: 0x001EDA7C
	public float Distance
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x17001C8B RID: 7307
	// (get) Token: 0x0600B52C RID: 46380 RVA: 0x001EF884 File Offset: 0x001EDA84
	public SurfaceType Type
	{
		get
		{
			return this.SurfaceType_0;
		}
	}

	// Token: 0x0600B52D RID: 46381 RVA: 0x001EF88C File Offset: 0x001EDA8C
	public GStruct325(SurfaceType surfaceType)
	{
		this.Float_0 = 0f;
		this.Float_1 = float.MinValue;
		this.Float_2 = 0f;
		this.Int_0 = 0;
		this.Float_3 = 0f;
		this.SurfaceType_0 = SurfaceType.Rectangle;
	}

	// Token: 0x0600B52E RID: 46382 RVA: 0x001EF8C8 File Offset: 0x001EDAC8
	public void AddPoints(Vector3 p1, Vector3 p0)
	{
		this.Int_0++;
		this.Float_0 = this.method_0(ref p1, ref p0);
		this.Float_1 = this.method_1(ref p1, ref p0);
		this.Float_2 = this.method_2(ref p0);
	}

	// Token: 0x0600B52F RID: 46383 RVA: 0x001EF906 File Offset: 0x001EDB06
	public float method_0(ref Vector3 p1, ref Vector3 p0)
	{
		return Mathf.Abs(p1.z - p0.z);
	}

	// Token: 0x0600B530 RID: 46384 RVA: 0x001EF91A File Offset: 0x001EDB1A
	public float method_1(ref Vector3 p1, ref Vector3 p0)
	{
		return Mathf.Max(new float[]
		{
			this.Float_1,
			p1.y,
			p0.y
		});
	}

	// Token: 0x0600B531 RID: 46385 RVA: 0x001EF942 File Offset: 0x001EDB42
	public float method_2(ref Vector3 p0)
	{
		return p0.z;
	}

	// Token: 0x04009120 RID: 37152
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009121 RID: 37153
	[NonSerialized]
	public float Float_1;

	// Token: 0x04009122 RID: 37154
	[NonSerialized]
	public float Float_2;

	// Token: 0x04009123 RID: 37155
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009124 RID: 37156
	[NonSerialized]
	public float Float_3;

	// Token: 0x04009125 RID: 37157
	[NonSerialized]
	public SurfaceType SurfaceType_0;
}
