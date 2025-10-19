using System;

// Token: 0x02000679 RID: 1657
public abstract class GClass797<T>
{
	// Token: 0x0600372F RID: 14127 RVA: 0x0019B795 File Offset: 0x00199995
	public GClass797(int count)
	{
		this.Int_0 = count;
		this.Gparam_0 = new T[this.Int_0];
	}

	// Token: 0x17000927 RID: 2343
	// (get) Token: 0x06003730 RID: 14128 RVA: 0x0019B7B5 File Offset: 0x001999B5
	public T Average
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x0034859C File Offset: 0x0034679C
	public virtual void AddValue(T val)
	{
		this.Gparam_1 = this.Difference(this.Gparam_1, this.Gparam_0[this.Int_1]);
		this.Gparam_0[this.Int_1] = val;
		this.Gparam_1 = this.Summation(this.Gparam_1, val);
		this.Int_1 = (this.Int_1 + 1) % this.Int_0;
		if (!this.Bool_0 && this.Int_1 == 0)
		{
			this.Bool_0 = true;
		}
		this.Gparam_2 = this.Division(this.Gparam_1, this.Bool_0 ? this.Int_0 : this.Int_1);
	}

	// Token: 0x06003732 RID: 14130
	public abstract T Difference(T minuend, T subtrahend);

	// Token: 0x06003733 RID: 14131
	public abstract T Summation(T summandL, T summandR);

	// Token: 0x06003734 RID: 14132
	public abstract T Division(T dividend, int divisor);

	// Token: 0x04002BD2 RID: 11218
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04002BD3 RID: 11219
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002BD4 RID: 11220
	[NonSerialized]
	public T Gparam_1;

	// Token: 0x04002BD5 RID: 11221
	[NonSerialized]
	public T Gparam_2;

	// Token: 0x04002BD6 RID: 11222
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002BD7 RID: 11223
	[NonSerialized]
	public bool Bool_0;
}
