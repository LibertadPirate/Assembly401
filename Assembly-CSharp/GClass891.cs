using System;
using UnityEngine;

// Token: 0x0200071A RID: 1818
public class GClass891
{
	// Token: 0x06003C0D RID: 15373 RVA: 0x0019F4EA File Offset: 0x0019D6EA
	public GClass891()
	{
	}

	// Token: 0x06003C0E RID: 15374 RVA: 0x0019F508 File Offset: 0x0019D708
	public GClass891(AudioClip clip, double start, double end)
	{
		this.Clip1 = clip;
		this.Start = start;
		this.End = end;
	}

	// Token: 0x0400318B RID: 12683
	public readonly AudioClip Clip1;

	// Token: 0x0400318C RID: 12684
	public float Volume = 1f;

	// Token: 0x0400318D RID: 12685
	public float Pitch = 1f;

	// Token: 0x0400318E RID: 12686
	public readonly double Start;

	// Token: 0x0400318F RID: 12687
	public readonly double End;
}
