using System;
using EFT.InventoryLogic;

// Token: 0x020019C0 RID: 6592
public class MapTemplateClass : ItemTemplate, GInterface398
{
	// Token: 0x170021B2 RID: 8626
	// (get) Token: 0x0600CAB9 RID: 51897 RVA: 0x001FDD88 File Offset: 0x001FBF88
	public string ConfigPathStr
	{
		get
		{
			return this.ConfigPathStr;
		}
	}

	// Token: 0x170021B3 RID: 8627
	// (get) Token: 0x0600CABA RID: 51898 RVA: 0x001FDD90 File Offset: 0x001FBF90
	public int MaxMarkersCount
	{
		get
		{
			return this.MaxMarkersCount;
		}
	}

	// Token: 0x170021B4 RID: 8628
	// (get) Token: 0x0600CABB RID: 51899 RVA: 0x001FDD98 File Offset: 0x001FBF98
	public float ScaleMin
	{
		get
		{
			return this.scaleMin;
		}
	}

	// Token: 0x170021B5 RID: 8629
	// (get) Token: 0x0600CABC RID: 51900 RVA: 0x001FDDA0 File Offset: 0x001FBFA0
	public float ScaleMax
	{
		get
		{
			return this.scaleMax;
		}
	}

	// Token: 0x04009E76 RID: 40566
	public string ConfigPathStr;

	// Token: 0x04009E77 RID: 40567
	public int MaxMarkersCount;

	// Token: 0x04009E78 RID: 40568
	public float scaleMin;

	// Token: 0x04009E79 RID: 40569
	public float scaleMax;
}
