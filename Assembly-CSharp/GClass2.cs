using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class GClass2
{
	// Token: 0x06000389 RID: 905 RVA: 0x00177E73 File Offset: 0x00176073
	public GClass2()
	{
		this.List_0 = new List<GClass0>();
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00275770 File Offset: 0x00273970
	public GClass0 AddPoint(Vector3 position, Vector3 upVector, Vector3 dirVector)
	{
		GClass0 gclass = new GClass0(position, upVector, dirVector);
		this.List_0.Add(gclass);
		this.Gclass0_0 = gclass;
		return this.Gclass0_0;
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00177E86 File Offset: 0x00176086
	public List<GClass0> GetPoints()
	{
		return this.List_0;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00177E8E File Offset: 0x0017608E
	public GClass0 GetCurPoint()
	{
		return this.Gclass0_0;
	}

	// Token: 0x0400029F RID: 671
	[NonSerialized]
	public List<GClass0> List_0;

	// Token: 0x040002A0 RID: 672
	[NonSerialized]
	public GClass0 Gclass0_0;
}
