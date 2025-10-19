using System;

// Token: 0x02001061 RID: 4193
public class GClass1954 : GClass1950
{
	// Token: 0x17001314 RID: 4884
	// (get) Token: 0x060080A9 RID: 32937 RVA: 0x0047A4DC File Offset: 0x004786DC
	[GAttribute31]
	public LocationInGrid LocationInGrid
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

	// Token: 0x060080AA RID: 32938 RVA: 0x001CD93A File Offset: 0x001CBB3A
	public GClass1954()
	{
	}

	// Token: 0x060080AB RID: 32939 RVA: 0x001CD942 File Offset: 0x001CBB42
	public GClass1954(GClass1949 container, LocationInGrid location)
	{
		this.Container = container;
		this.LocationInGrid_0 = location;
		this.X = (byte)location.x;
		this.Y = (byte)location.y;
		this.Horizontal = (location.r == ItemRotation.Horizontal);
	}

	// Token: 0x060080AC RID: 32940 RVA: 0x0047A51C File Offset: 0x0047871C
	public override string ToString()
	{
		return string.Format("{0}, Location: (x: {1}, y: {2}, horizontal: {3})", new object[]
		{
			this.Container,
			this.X,
			this.Y,
			this.Horizontal
		});
	}

	// Token: 0x04006CC5 RID: 27845
	public byte X;

	// Token: 0x04006CC6 RID: 27846
	public byte Y;

	// Token: 0x04006CC7 RID: 27847
	public bool Horizontal;

	// Token: 0x04006CC8 RID: 27848
	[NonSerialized]
	public LocationInGrid LocationInGrid_0;
}
