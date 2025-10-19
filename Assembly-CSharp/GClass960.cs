using System;
using UnityEngine;

// Token: 0x02000876 RID: 2166
public abstract class GClass960
{
	// Token: 0x060045FE RID: 17918 RVA: 0x003872A8 File Offset: 0x003854A8
	public static bool Contains(this Rect self, Rect rect)
	{
		return self.xMin <= rect.xMin && self.xMin + self.width >= rect.xMin + rect.width && self.yMin <= rect.yMin && self.yMin + self.height >= rect.yMin + rect.height;
	}

	// Token: 0x060045FF RID: 17919 RVA: 0x00387318 File Offset: 0x00385518
	public static Rect smethod_0()
	{
		return new Rect
		{
			x = float.PositiveInfinity,
			y = float.PositiveInfinity,
			width = float.NegativeInfinity,
			height = float.NegativeInfinity
		};
	}

	// Token: 0x17000A96 RID: 2710
	// (get) Token: 0x06004600 RID: 17920 RVA: 0x001A6429 File Offset: 0x001A4629
	public static Rect Empty
	{
		get
		{
			return GClass960.Rect_0;
		}
	}

	// Token: 0x06004601 RID: 17921 RVA: 0x001A6430 File Offset: 0x001A4630
	public static bool IsEmpty(this Rect self)
	{
		return self.width < 0f;
	}

	// Token: 0x04003A7E RID: 14974
	[NonSerialized]
	public static Rect Rect_0 = GClass960.smethod_0();
}
