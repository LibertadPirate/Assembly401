using System;
using UnityEngine;

// Token: 0x02000A5E RID: 2654
public class Class781
{
	// Token: 0x0600556B RID: 21867 RVA: 0x001B12CE File Offset: 0x001AF4CE
	public Class781(SourceContainerClass container, GUIStyle style, bool drawPropagationPath = false, string info = "")
	{
		this.Container = container;
		this.Style = style;
		this.DrawPropagationPath = drawPropagationPath;
		this.Info = info;
	}

	// Token: 0x04004B69 RID: 19305
	public readonly GUIStyle Style;

	// Token: 0x04004B6A RID: 19306
	public readonly SourceContainerClass Container;

	// Token: 0x04004B6B RID: 19307
	public bool Show = true;

	// Token: 0x04004B6C RID: 19308
	public bool DrawPropagationPath;

	// Token: 0x04004B6D RID: 19309
	public string Info;
}
