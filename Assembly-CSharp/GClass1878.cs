using System;
using EFT;
using UnityEngine;

// Token: 0x02000FED RID: 4077
public class GClass1878 : ISerializer<GClass1877>
{
	// Token: 0x06007E65 RID: 32357 RVA: 0x0047033C File Offset: 0x0046E53C
	public GClass1877 Deserialize()
	{
		return new GClass1877
		{
			Position = new Vector3(this.px, this.py, this.pz),
			Rotation = new Quaternion(this.rx, this.ry, this.rz, this.rw)
		};
	}

	// Token: 0x06007E66 RID: 32358 RVA: 0x00470390 File Offset: 0x0046E590
	public object Serialize(GClass1877 t)
	{
		this.px = t.Position.x;
		this.py = t.Position.y;
		this.pz = t.Position.z;
		this.rx = t.Rotation.x;
		this.ry = t.Rotation.y;
		this.rz = t.Rotation.z;
		this.rw = t.Rotation.w;
		return this;
	}

	// Token: 0x04006B0F RID: 27407
	public float px;

	// Token: 0x04006B10 RID: 27408
	public float py;

	// Token: 0x04006B11 RID: 27409
	public float pz;

	// Token: 0x04006B12 RID: 27410
	public float rw;

	// Token: 0x04006B13 RID: 27411
	public float rx;

	// Token: 0x04006B14 RID: 27412
	public float ry;

	// Token: 0x04006B15 RID: 27413
	public float rz;
}
