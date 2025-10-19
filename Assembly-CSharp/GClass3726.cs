using System;

// Token: 0x02001D32 RID: 7474
public class GClass3726<T>
{
	// Token: 0x0600E4DB RID: 58587 RVA: 0x002102DB File Offset: 0x0020E4DB
	public GClass3726(int randomsCount, int nextValueID = 0)
	{
		this.Int_1 = randomsCount;
		this.Gparam_0 = new T[this.Int_1];
		this.Int_0 = nextValueID % this.Int_1;
	}

	// Token: 0x17002780 RID: 10112
	// (get) Token: 0x0600E4DC RID: 58588 RVA: 0x00210309 File Offset: 0x0020E509
	public int ValuesCount
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17002781 RID: 10113
	// (get) Token: 0x0600E4DD RID: 58589 RVA: 0x00210311 File Offset: 0x0020E511
	public int NextValueId
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x0600E4DE RID: 58590 RVA: 0x00210319 File Offset: 0x0020E519
	public T GetRandom(int randomIndex)
	{
		return this.Gparam_0[randomIndex % this.Int_1];
	}

	// Token: 0x0600E4DF RID: 58591 RVA: 0x0021032E File Offset: 0x0020E52E
	public T Next()
	{
		T result = this.Gparam_0[this.Int_0];
		this.Int_0 = (this.Int_0 + 1) % this.Int_1;
		return result;
	}

	// Token: 0x0400ACCC RID: 44236
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400ACCD RID: 44237
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400ACCE RID: 44238
	[NonSerialized]
	public T[] Gparam_0;
}
