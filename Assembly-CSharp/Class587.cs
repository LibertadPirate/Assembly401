using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x0200082F RID: 2095
public class Class587<T> : IEnumerable<!0>, IEnumerable
{
	// Token: 0x17000A74 RID: 2676
	// (get) Token: 0x06004421 RID: 17441 RVA: 0x001A4F18 File Offset: 0x001A3118
	// (set) Token: 0x06004422 RID: 17442 RVA: 0x001A4F20 File Offset: 0x001A3120
	public int Length { get; set; }

	// Token: 0x17000A75 RID: 2677
	public T this[int i]
	{
		get
		{
			if (i < 0 || i >= this.Length)
			{
				throw new IndexOutOfRangeException();
			}
			return this.Gparam_0[this.method_0(i)];
		}
		set
		{
			if (i < 0 || i >= this.Length)
			{
				throw new IndexOutOfRangeException();
			}
			this.Gparam_0[this.method_0(i)] = value;
		}
	}

	// Token: 0x06004425 RID: 17445 RVA: 0x001A4F78 File Offset: 0x001A3178
	public Class587(int length)
	{
		this.Length = length;
		this.Gparam_0 = new T[length];
	}

	// Token: 0x06004426 RID: 17446 RVA: 0x001A4F93 File Offset: 0x001A3193
	public void Add(T value)
	{
		this.Int_0++;
		this.Int_0 %= this.Length;
		this.Gparam_0[this.Int_0] = value;
	}

	// Token: 0x06004427 RID: 17447 RVA: 0x001A4FC8 File Offset: 0x001A31C8
	public int method_0(int i)
	{
		i += this.Int_0;
		return i % this.Length;
	}

	// Token: 0x06004428 RID: 17448 RVA: 0x001A4FDE File Offset: 0x001A31DE
	public int method_1(int i)
	{
		i = (this.Int_0 - i) % this.Length;
		if (i < 0)
		{
			i += this.Gparam_0.Length;
		}
		return i;
	}

	// Token: 0x06004429 RID: 17449 RVA: 0x001A5006 File Offset: 0x001A3206
	public void Clear()
	{
		Array.Clear(this.Gparam_0, 0, this.Gparam_0.Length);
		this.Int_0 = 0;
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x001A5023 File Offset: 0x001A3223
	public T GetFromOldest(int i)
	{
		return this.Gparam_0[this.method_0(i)];
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x001A5037 File Offset: 0x001A3237
	public void SetFromOldest(int i, T value)
	{
		this.Gparam_0[this.method_0(i)] = value;
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x001A504C File Offset: 0x001A324C
	public T GetFromNewest(int i)
	{
		return this.Gparam_0[this.method_1(i)];
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x001A5060 File Offset: 0x001A3260
	public void SetFromNewest(int i, T value)
	{
		this.Gparam_0[this.method_1(i)] = value;
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x001A5075 File Offset: 0x001A3275
	public IEnumerator<T> GetEnumerator()
	{
		Class587<T>.Class588 @class = new Class587<T>.Class588(0);
		@class.class587_0 = this;
		return @class;
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x001A5084 File Offset: 0x001A3284
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x04003800 RID: 14336
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04003801 RID: 14337
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003802 RID: 14338
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
