using System;
using UnityEngine;

// Token: 0x02000D9F RID: 3487
public class GAttribute20 : PropertyAttribute
{
	// Token: 0x06006B3C RID: 27452 RVA: 0x001BF7E4 File Offset: 0x001BD9E4
	public GAttribute20(string name)
	{
		this.name = name;
		this.color = "white";
	}

	// Token: 0x06006B3D RID: 27453 RVA: 0x001BF809 File Offset: 0x001BDA09
	public GAttribute20(string name, string color)
	{
		this.name = name;
		this.color = color;
	}

	// Token: 0x04005E0A RID: 24074
	public string name;

	// Token: 0x04005E0B RID: 24075
	public string color = "white";
}
