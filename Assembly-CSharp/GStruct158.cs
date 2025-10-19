using System;
using UnityEngine;

// Token: 0x02000EEB RID: 3819
public struct GStruct158
{
	// Token: 0x0600760C RID: 30220 RVA: 0x001C72C6 File Offset: 0x001C54C6
	public GStruct158(Vector2 v)
	{
		this.x = (double)v.x;
		this.y = (double)v.y;
	}

	// Token: 0x0600760D RID: 30221 RVA: 0x001C72E2 File Offset: 0x001C54E2
	public GStruct159 ToDoubleVector3()
	{
		return new GStruct159(this.x, this.y);
	}

	// Token: 0x0600760E RID: 30222 RVA: 0x001C72F5 File Offset: 0x001C54F5
	public GStruct158(double _x, double _y)
	{
		this.x = _x;
		this.y = _y;
	}

	// Token: 0x0400650D RID: 25869
	public double x;

	// Token: 0x0400650E RID: 25870
	public double y;
}
