using System;
using UnityEngine;

// Token: 0x0200083F RID: 2111
public struct MarginsStruct
{
	// Token: 0x06004469 RID: 17513 RVA: 0x001A52A8 File Offset: 0x001A34A8
	public MarginsStruct(float left, float right, float top, float bottom)
	{
		this.Left = left;
		this.Right = right;
		this.Top = top;
		this.Bottom = bottom;
	}

	// Token: 0x0600446A RID: 17514 RVA: 0x001A52C7 File Offset: 0x001A34C7
	public MarginsStruct Scale(Vector2 factor)
	{
		return new MarginsStruct(this.Left * factor.x, this.Right * factor.x, this.Top * factor.y, this.Bottom * factor.y);
	}

	// Token: 0x0400381D RID: 14365
	public float Left;

	// Token: 0x0400381E RID: 14366
	public float Right;

	// Token: 0x0400381F RID: 14367
	public float Top;

	// Token: 0x04003820 RID: 14368
	public float Bottom;
}
