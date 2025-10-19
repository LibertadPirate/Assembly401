using System;
using UnityEngine;

// Token: 0x0200051F RID: 1311
public class GAttribute7 : PropertyAttribute
{
	// Token: 0x06002B30 RID: 11056 RVA: 0x0019363C File Offset: 0x0019183C
	public GAttribute7(string data, bool withLable = true)
	{
		this.Data = data;
		this.WithLable = withLable;
		this.Lines = data.Split('\n', StringSplitOptions.None).Length;
	}

	// Token: 0x04002276 RID: 8822
	public readonly string Data;

	// Token: 0x04002277 RID: 8823
	public readonly bool WithLable;

	// Token: 0x04002278 RID: 8824
	public readonly int Lines;
}
