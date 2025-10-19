using System;
using UnityEngine;

// Token: 0x02000EED RID: 3821
public class GClass1665
{
	// Token: 0x06007640 RID: 30272 RVA: 0x001C78A8 File Offset: 0x001C5AA8
	public GClass1665(double _x, double _y, double _z, double _w)
	{
		this.x = _x;
		this.y = _y;
		this.z = _z;
		this.w = _w;
	}

	// Token: 0x06007641 RID: 30273 RVA: 0x001C78CD File Offset: 0x001C5ACD
	public Vector4 ToVector4()
	{
		return new Vector4((float)this.x, (float)this.y, (float)this.z, (float)this.w);
	}

	// Token: 0x06007642 RID: 30274 RVA: 0x001C78F0 File Offset: 0x001C5AF0
	public Vector3 ToVector3()
	{
		return new Vector3((float)this.x, (float)this.y, (float)this.z);
	}

	// Token: 0x06007643 RID: 30275 RVA: 0x001C790C File Offset: 0x001C5B0C
	public GStruct159 ToDoubleVector3()
	{
		return new GStruct159(this.x, this.y, this.z);
	}

	// Token: 0x04006512 RID: 25874
	public double x;

	// Token: 0x04006513 RID: 25875
	public double y;

	// Token: 0x04006514 RID: 25876
	public double z;

	// Token: 0x04006515 RID: 25877
	public double w;
}
