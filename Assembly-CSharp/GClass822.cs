using System;
using System.Runtime.CompilerServices;

// Token: 0x02000693 RID: 1683
public class GClass822
{
	// Token: 0x1700092E RID: 2350
	// (get) Token: 0x060037DB RID: 14299 RVA: 0x0019BF6D File Offset: 0x0019A16D
	// (set) Token: 0x060037DC RID: 14300 RVA: 0x0019BF75 File Offset: 0x0019A175
	public float Sum { get; set; }

	// Token: 0x060037DD RID: 14301 RVA: 0x0019BF7E File Offset: 0x0019A17E
	public GClass822(int capacity)
	{
		this.Float_1 = new float[capacity];
	}

	// Token: 0x060037DE RID: 14302 RVA: 0x0034B698 File Offset: 0x00349898
	public void Add(float value)
	{
		this.Sum = this.Sum - this.Float_1[this.Int_0] + value;
		this.Float_1[this.Int_0] = value;
		this.Int_0 = (this.Int_0 + 1) % this.Float_1.Length;
	}

	// Token: 0x04002BFA RID: 11258
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002BFB RID: 11259
	[NonSerialized]
	public float[] Float_1;

	// Token: 0x04002BFC RID: 11260
	[NonSerialized]
	public int Int_0;
}
