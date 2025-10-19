using System;

// Token: 0x020021E7 RID: 8679
public class Class3652
{
	// Token: 0x17002C9A RID: 11418
	// (get) Token: 0x06010CCB RID: 68811 RVA: 0x0022E9AF File Offset: 0x0022CBAF
	public int Int32_0
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17002C9B RID: 11419
	public int this[int index]
	{
		get
		{
			return this.Int_0[index];
		}
	}

	// Token: 0x06010CCD RID: 68813 RVA: 0x0022E9C1 File Offset: 0x0022CBC1
	public Class3652()
	{
		this.Int_0 = new int[16];
	}

	// Token: 0x06010CCE RID: 68814 RVA: 0x00642684 File Offset: 0x00640884
	public int method_0(int int_2)
	{
		if (this.Int_1 == this.Int_0.Length)
		{
			int[] array = new int[this.Int_1 * 2];
			Array.Copy(this.Int_0, 0, array, 0, this.Int_1);
			this.Int_0 = array;
		}
		this.Int_0[this.Int_1] = int_2;
		int int_3 = this.Int_1;
		this.Int_1 = int_3 + 1;
		return int_3;
	}

	// Token: 0x06010CCF RID: 68815 RVA: 0x006426EC File Offset: 0x006408EC
	public int[] method_1()
	{
		int[] array = new int[this.Int_1];
		Array.Copy(this.Int_0, 0, array, 0, this.Int_1);
		return array;
	}

	// Token: 0x0400CF0A RID: 53002
	[NonSerialized]
	public int[] Int_0;

	// Token: 0x0400CF0B RID: 53003
	[NonSerialized]
	public int Int_1;
}
