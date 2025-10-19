using System;

// Token: 0x020006DC RID: 1756
public struct GStruct56
{
	// Token: 0x06003A1D RID: 14877 RVA: 0x0019DF3E File Offset: 0x0019C13E
	public GStruct56(float min, float max)
	{
		this.min = min;
		this.max = max;
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x0019DF4E File Offset: 0x0019C14E
	public static GStruct56 operator +(GStruct56 c1, GStruct56 c2)
	{
		return new GStruct56(c1.min + c2.min, c1.max + c2.max);
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x0019DF6F File Offset: 0x0019C16F
	public static GStruct56 operator -(GStruct56 c1, GStruct56 c2)
	{
		return new GStruct56(c1.min - c2.min, c1.max - c2.max);
	}

	// Token: 0x04002E7E RID: 11902
	public float min;

	// Token: 0x04002E7F RID: 11903
	public float max;
}
