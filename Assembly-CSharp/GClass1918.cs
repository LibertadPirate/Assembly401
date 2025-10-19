using System;

// Token: 0x0200103E RID: 4158
[GAttribute29]
public class GClass1918
{
	// Token: 0x17001313 RID: 4883
	// (get) Token: 0x06008072 RID: 32882 RVA: 0x00478B7C File Offset: 0x00476D7C
	[GAttribute31]
	public LocationInGrid Location
	{
		get
		{
			LocationInGrid result;
			if ((result = this.LocationInGrid_0) == null)
			{
				result = (this.LocationInGrid_0 = new LocationInGrid((int)this.X, (int)this.Y, this.Horizontal ? ItemRotation.Horizontal : ItemRotation.Vertical));
			}
			return result;
		}
	}

	// Token: 0x06008073 RID: 32883 RVA: 0x001CD71D File Offset: 0x001CB91D
	public GClass1918()
	{
	}

	// Token: 0x06008074 RID: 32884 RVA: 0x001CD725 File Offset: 0x001CB925
	public GClass1918(InventoryDescriptorClass item, LocationInGrid location)
	{
		this.Item = item;
		this.LocationInGrid_0 = location;
		this.X = (byte)location.x;
		this.Y = (byte)location.y;
		this.Horizontal = (location.r == ItemRotation.Horizontal);
	}

	// Token: 0x04006C71 RID: 27761
	public InventoryDescriptorClass Item;

	// Token: 0x04006C72 RID: 27762
	public byte X;

	// Token: 0x04006C73 RID: 27763
	public byte Y;

	// Token: 0x04006C74 RID: 27764
	public bool Horizontal;

	// Token: 0x04006C75 RID: 27765
	[NonSerialized]
	public LocationInGrid LocationInGrid_0;
}
