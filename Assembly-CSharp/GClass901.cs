using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000730 RID: 1840
public class GClass901
{
	// Token: 0x06003CFE RID: 15614 RVA: 0x0019FF99 File Offset: 0x0019E199
	public GClass901(float effect, Vector3 startPoint, Vector3 endPoint)
	{
		this.StartPoint = startPoint;
		this.EndPoint = endPoint;
		this.Color = GClass901.smethod_0(effect);
	}

	// Token: 0x17000996 RID: 2454
	// (get) Token: 0x06003CFF RID: 15615 RVA: 0x0019FFBB File Offset: 0x0019E1BB
	public Vector3 StartPoint { get; }

	// Token: 0x17000997 RID: 2455
	// (get) Token: 0x06003D00 RID: 15616 RVA: 0x0019FFC3 File Offset: 0x0019E1C3
	public Vector3 EndPoint { get; }

	// Token: 0x17000998 RID: 2456
	// (get) Token: 0x06003D01 RID: 15617 RVA: 0x0019FFCB File Offset: 0x0019E1CB
	// (set) Token: 0x06003D02 RID: 15618 RVA: 0x0019FFD3 File Offset: 0x0019E1D3
	public Color Color { get; set; }

	// Token: 0x06003D03 RID: 15619 RVA: 0x0019FFDC File Offset: 0x0019E1DC
	public static Color smethod_0(float effect)
	{
		if (effect <= 0f)
		{
			return Color.green;
		}
		if (effect > 0f && effect < 1f)
		{
			return Color.yellow;
		}
		return Color.red;
	}

	// Token: 0x04003204 RID: 12804
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04003205 RID: 12805
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04003206 RID: 12806
	[CompilerGenerated]
	[NonSerialized]
	public Color Color_0;
}
