using System;
using EFT;

// Token: 0x02000F8E RID: 3982
[GAttribute29]
public class GClass1924 : GClass1923
{
	// Token: 0x06007C79 RID: 31865 RVA: 0x001CB20D File Offset: 0x001C940D
	public GClass1924()
	{
	}

	// Token: 0x06007C7A RID: 31866 RVA: 0x0046B980 File Offset: 0x00469B80
	public GClass1924(GClass1802 itemInfo)
	{
		this.Id = itemInfo.Id;
		this.Hash = itemInfo.Hash;
		this.Width = (short)itemInfo.Width;
		this.Height = (short)itemInfo.Height;
		this.TotalWeight = itemInfo.TotalWeight;
	}

	// Token: 0x06007C7B RID: 31867 RVA: 0x0046B9D4 File Offset: 0x00469BD4
	public bool Equals(GClass1924 anotherInfo)
	{
		return this.Id == anotherInfo.Id && this.Width == anotherInfo.Width && this.Height == anotherInfo.Height && this.TotalWeight.ApproxEquals(anotherInfo.TotalWeight) && this.Hash == anotherInfo.Hash;
	}

	// Token: 0x040069C6 RID: 27078
	public MongoID Id;

	// Token: 0x040069C7 RID: 27079
	public int Hash;

	// Token: 0x040069C8 RID: 27080
	public short Width;

	// Token: 0x040069C9 RID: 27081
	public short Height;

	// Token: 0x040069CA RID: 27082
	public float TotalWeight;
}
