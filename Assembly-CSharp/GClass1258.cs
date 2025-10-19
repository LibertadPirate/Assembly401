using System;
using UnityEngine;

// Token: 0x02000C40 RID: 3136
public abstract class GClass1258
{
	// Token: 0x0600612A RID: 24874 RVA: 0x001B8DBF File Offset: 0x001B6FBF
	public int CalculateHash()
	{
		return GClass1258.CalculateHash(this.coordX, this.coordY, this.coordZ);
	}

	// Token: 0x0600612B RID: 24875 RVA: 0x001B8DD8 File Offset: 0x001B6FD8
	public static int CalculateHash(int coordX, int coordY, int coordZ)
	{
		return (((GClass1258.Int_0[0] + coordX) * GClass1258.Int_0[1] + coordY) * GClass1258.Int_0[2] + coordZ) * GClass1258.Int_0[3];
	}

	// Token: 0x0600612C RID: 24876 RVA: 0x001B8DFF File Offset: 0x001B6FFF
	public GClass1258()
	{
	}

	// Token: 0x040055B0 RID: 21936
	[NonSerialized]
	public static int[] Int_0 = new int[]
	{
		31,
		37,
		41,
		43
	};

	// Token: 0x040055B1 RID: 21937
	public Bounds cellBounds;

	// Token: 0x040055B2 RID: 21938
	public Bounds cellInnerBounds;

	// Token: 0x040055B3 RID: 21939
	public int coordX;

	// Token: 0x040055B4 RID: 21940
	public int coordY;

	// Token: 0x040055B5 RID: 21941
	public int coordZ;

	// Token: 0x040055B6 RID: 21942
	public bool isActive;
}
