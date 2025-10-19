using System;

// Token: 0x020005D1 RID: 1489
public abstract class GClass707
{
	// Token: 0x060030AB RID: 12459 RVA: 0x00196FCC File Offset: 0x001951CC
	public static XYCellSizeStruct Rotate(this ItemRotation rotation, XYCellSizeStruct size)
	{
		if (rotation != ItemRotation.Horizontal)
		{
			return new XYCellSizeStruct(size.Y, size.X);
		}
		return size;
	}
}
