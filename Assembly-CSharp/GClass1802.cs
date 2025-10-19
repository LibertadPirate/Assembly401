using System;
using EFT;

// Token: 0x02000F8F RID: 3983
public class GClass1802
{
	// Token: 0x06007C7C RID: 31868 RVA: 0x0046BA34 File Offset: 0x00469C34
	public GClass1802(MongoID id, int width, int height, float totalWeight, int hash)
	{
		this.Id = id;
		this.Int_0 = this.Id.ToString().GetHashCode();
		this.Width = width;
		this.Height = height;
		this.TotalWeight = totalWeight;
		this.Hash = hash;
	}

	// Token: 0x06007C7D RID: 31869 RVA: 0x001CB215 File Offset: 0x001C9415
	public GClass1802(GClass1924 descriptor) : this(descriptor.Id, (int)descriptor.Width, (int)descriptor.Height, descriptor.TotalWeight, descriptor.Hash)
	{
	}

	// Token: 0x06007C7E RID: 31870 RVA: 0x001CB23B File Offset: 0x001C943B
	public GClass1924 ToDescriptor()
	{
		return new GClass1924(this);
	}

	// Token: 0x06007C7F RID: 31871 RVA: 0x0046BA88 File Offset: 0x00469C88
	public override bool Equals(object obj)
	{
		GClass1802 gclass = obj as GClass1802;
		return gclass != null && this == gclass;
	}

	// Token: 0x06007C80 RID: 31872 RVA: 0x0046BAA8 File Offset: 0x00469CA8
	public static bool operator ==(GClass1802 info1, GClass1802 info2)
	{
		if (info1 != info2)
		{
			MongoID? mongoID = (info1 != null) ? new MongoID?(info1.Id) : null;
			return mongoID == ((info2 != null) ? new MongoID?(info2.Id) : null);
		}
		return true;
	}

	// Token: 0x06007C81 RID: 31873 RVA: 0x001CB243 File Offset: 0x001C9443
	public static bool operator !=(GClass1802 info1, GClass1802 info2)
	{
		return !(info1 == info2);
	}

	// Token: 0x06007C82 RID: 31874 RVA: 0x001CB24F File Offset: 0x001C944F
	public override int GetHashCode()
	{
		return this.Int_0;
	}

	// Token: 0x06007C83 RID: 31875 RVA: 0x001CB257 File Offset: 0x001C9457
	public XYCellSizeStruct CalculateCellSize()
	{
		return new XYCellSizeStruct(this.Width, this.Height);
	}

	// Token: 0x06007C84 RID: 31876 RVA: 0x0046BB20 File Offset: 0x00469D20
	public override string ToString()
	{
		return string.Format("Id: {0}, Width: {1}, Height: {2}, Weight: {3}, Hash: {4}", new object[]
		{
			this.Id,
			this.Width,
			this.Height,
			this.TotalWeight,
			this.Hash
		});
	}

	// Token: 0x040069CB RID: 27083
	public readonly MongoID Id;

	// Token: 0x040069CC RID: 27084
	public readonly int Hash;

	// Token: 0x040069CD RID: 27085
	public readonly int Width;

	// Token: 0x040069CE RID: 27086
	public readonly int Height;

	// Token: 0x040069CF RID: 27087
	public readonly float TotalWeight;

	// Token: 0x040069D0 RID: 27088
	[NonSerialized]
	public int Int_0;
}
