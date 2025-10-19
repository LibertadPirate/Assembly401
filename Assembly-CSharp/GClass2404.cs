using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200136E RID: 4974
public class GClass2404 : GInterface241
{
	// Token: 0x06009F53 RID: 40787 RVA: 0x004DEA0C File Offset: 0x004DCC0C
	public static GClass2404 GetUpdater(string axisName)
	{
		GClass2404 gclass;
		if (!GClass2404.Dictionary_0.TryGetValue(axisName, out gclass))
		{
			gclass = new GClass2404(axisName);
			GClass2404.Dictionary_0.Add(axisName, gclass);
		}
		return gclass;
	}

	// Token: 0x06009F54 RID: 40788 RVA: 0x001E1F1C File Offset: 0x001E011C
	public void Update()
	{
		this.Float_0 = Input.GetAxisRaw(this.String_0);
	}

	// Token: 0x06009F55 RID: 40789 RVA: 0x001E1F2F File Offset: 0x001E012F
	public float GetValue()
	{
		return this.Float_0;
	}

	// Token: 0x06009F56 RID: 40790 RVA: 0x001E1F37 File Offset: 0x001E0137
	public GClass2404(string axisName)
	{
		this.String_0 = axisName;
	}

	// Token: 0x0400813E RID: 33086
	[NonSerialized]
	public static Dictionary<string, GClass2404> Dictionary_0 = new Dictionary<string, GClass2404>();

	// Token: 0x0400813F RID: 33087
	[NonSerialized]
	public string String_0;

	// Token: 0x04008140 RID: 33088
	[NonSerialized]
	public float Float_0;
}
