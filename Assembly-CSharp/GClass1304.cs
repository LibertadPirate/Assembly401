using System;

// Token: 0x02000CB6 RID: 3254
public class GClass1304<T>
{
	// Token: 0x060064F7 RID: 25847 RVA: 0x001BB61E File Offset: 0x001B981E
	public GClass1304(int size, int extendSize)
	{
		this.Int_0 = extendSize;
		this.Gparam_0 = new T[size];
	}

	// Token: 0x17000E28 RID: 3624
	// (get) Token: 0x060064F8 RID: 25848 RVA: 0x001BB639 File Offset: 0x001B9839
	public int Length
	{
		get
		{
			return this.Gparam_0.Length;
		}
	}

	// Token: 0x17000E29 RID: 3625
	public T this[int i]
	{
		get
		{
			return this.Gparam_0[i];
		}
		set
		{
			this.method_0(i + 1);
			this.Gparam_0[i] = value;
		}
	}

	// Token: 0x060064FB RID: 25851 RVA: 0x001BB669 File Offset: 0x001B9869
	public void method_0(int targetSize)
	{
		if (this.Gparam_0.Length < targetSize)
		{
			Array.Resize<T>(ref this.Gparam_0, this.method_1(this.Gparam_0.Length, targetSize, this.Int_0));
		}
	}

	// Token: 0x060064FC RID: 25852 RVA: 0x001BB696 File Offset: 0x001B9896
	public int method_1(int size, int targetSize, int extendSize)
	{
		return size + ((targetSize - size) / extendSize + 1) * extendSize;
	}

	// Token: 0x04005935 RID: 22837
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04005936 RID: 22838
	[NonSerialized]
	public int Int_0;
}
