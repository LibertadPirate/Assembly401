using System;

// Token: 0x02000678 RID: 1656
public abstract class GClass798<T> : GClass797<T>
{
	// Token: 0x17000925 RID: 2341
	// (get) Token: 0x06003729 RID: 14121 RVA: 0x0019B758 File Offset: 0x00199958
	public T Min
	{
		get
		{
			return this.Gparam_0[this.Int_3];
		}
	}

	// Token: 0x17000926 RID: 2342
	// (get) Token: 0x0600372A RID: 14122 RVA: 0x0019B76B File Offset: 0x0019996B
	public T Max
	{
		get
		{
			return this.Gparam_0[this.Int_2];
		}
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x0019B77E File Offset: 0x0019997E
	public GClass798(int count) : base(count)
	{
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x00348474 File Offset: 0x00346674
	public override void AddValue(T val)
	{
		bool flag = false;
		if (this.Int_2 >= 0 && !this.IsGreaterOrEqual(val, this.Max))
		{
			if (this.Int_1 == this.Int_2)
			{
				flag = true;
			}
		}
		else
		{
			this.Int_2 = this.Int_1;
		}
		bool flag2 = false;
		if (this.Int_3 >= 0 && !this.IsLessOrEqual(val, this.Min))
		{
			if (this.Int_1 == this.Int_3)
			{
				flag2 = true;
			}
		}
		else
		{
			this.Int_3 = this.Int_1;
		}
		base.AddValue(val);
		if (flag)
		{
			int num = this.Bool_0 ? this.Int_0 : this.Int_1;
			this.Int_2 = 0;
			for (int i = 1; i < num; i++)
			{
				if (this.IsGreaterOrEqual(this.Gparam_0[i], this.Max))
				{
					this.Int_2 = i;
				}
			}
		}
		if (flag2)
		{
			int num2 = this.Bool_0 ? this.Int_0 : this.Int_1;
			this.Int_3 = 0;
			for (int j = 1; j < num2; j++)
			{
				if (this.IsLessOrEqual(this.Gparam_0[j], this.Min))
				{
					this.Int_3 = j;
				}
			}
		}
	}

	// Token: 0x0600372D RID: 14125
	public abstract bool IsGreaterOrEqual(T rhs, T lhs);

	// Token: 0x0600372E RID: 14126
	public abstract bool IsLessOrEqual(T rhs, T lhs);

	// Token: 0x04002BD0 RID: 11216
	[NonSerialized]
	public int Int_2 = -1;

	// Token: 0x04002BD1 RID: 11217
	[NonSerialized]
	public int Int_3 = -1;
}
