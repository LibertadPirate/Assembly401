using System;

// Token: 0x02000513 RID: 1299
public abstract class GClass638
{
	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x06002ADB RID: 10971 RVA: 0x001932B1 File Offset: 0x001914B1
	public static bool IsBuilding
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x06002ADC RID: 10972 RVA: 0x001932B4 File Offset: 0x001914B4
	public static bool IsBuildingOrExporting
	{
		get
		{
			return GClass638.IsBuilding || GClass638.IsExportInProgress;
		}
	}

	// Token: 0x04002222 RID: 8738
	public static bool IsExportInProgress;
}
