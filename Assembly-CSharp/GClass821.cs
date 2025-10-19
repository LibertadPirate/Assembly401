using System;
using System.Runtime.CompilerServices;

// Token: 0x02000692 RID: 1682
public class GClass821
{
	// Token: 0x1700092C RID: 2348
	// (get) Token: 0x060037D4 RID: 14292 RVA: 0x0019BEB4 File Offset: 0x0019A0B4
	// (set) Token: 0x060037D5 RID: 14293 RVA: 0x0019BEBC File Offset: 0x0019A0BC
	public int Capacity { get; set; }

	// Token: 0x1700092D RID: 2349
	// (get) Token: 0x060037D6 RID: 14294 RVA: 0x0019BEC5 File Offset: 0x0019A0C5
	// (set) Token: 0x060037D7 RID: 14295 RVA: 0x0019BECD File Offset: 0x0019A0CD
	public float Speed { get; set; }

	// Token: 0x060037D8 RID: 14296 RVA: 0x0019BED6 File Offset: 0x0019A0D6
	public GClass821(int capacity)
	{
		this.Capacity = capacity;
		this.Gclass822_0 = new GClass822(this.Capacity);
		this.Gclass822_1 = new GClass822(this.Capacity);
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x0019BF07 File Offset: 0x0019A107
	public void Add(float distance, float time)
	{
		this.Gclass822_0.Add(distance);
		this.Gclass822_1.Add(time);
		this.Speed = this.Gclass822_0.Sum / this.Gclass822_1.Sum;
	}

	// Token: 0x060037DA RID: 14298 RVA: 0x0019BF3E File Offset: 0x0019A13E
	public void Clear()
	{
		this.Gclass822_0 = new GClass822(this.Capacity);
		this.Gclass822_1 = new GClass822(this.Capacity);
		this.Speed = 0f;
	}

	// Token: 0x04002BF6 RID: 11254
	[NonSerialized]
	public GClass822 Gclass822_0;

	// Token: 0x04002BF7 RID: 11255
	[NonSerialized]
	public GClass822 Gclass822_1;

	// Token: 0x04002BF8 RID: 11256
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002BF9 RID: 11257
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
