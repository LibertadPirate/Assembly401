using System;

// Token: 0x02001A00 RID: 6656
public class GClass3369 : GInterface510
{
	// Token: 0x1700220B RID: 8715
	// (get) Token: 0x0600CB81 RID: 52097 RVA: 0x001FE4F2 File Offset: 0x001FC6F2
	public GInterface512 VisualSettings
	{
		get
		{
			return this.VisualSettings;
		}
	}

	// Token: 0x1700220C RID: 8716
	// (get) Token: 0x0600CB82 RID: 52098 RVA: 0x001FE4FA File Offset: 0x001FC6FA
	public GInterface509 ComputableUnitSettings
	{
		get
		{
			return this.ComputableUnitSettings;
		}
	}

	// Token: 0x1700220D RID: 8717
	// (get) Token: 0x0600CB83 RID: 52099 RVA: 0x001FE502 File Offset: 0x001FC702
	public GInterface511 PhysicalSettings
	{
		get
		{
			return this.PhysicalSettings;
		}
	}

	// Token: 0x1700220E RID: 8718
	// (get) Token: 0x0600CB84 RID: 52100 RVA: 0x001FE50A File Offset: 0x001FC70A
	public GInterface508 BackBlastSettings
	{
		get
		{
			return this.BackBlastSettings;
		}
	}

	// Token: 0x0600CB85 RID: 52101 RVA: 0x001FE512 File Offset: 0x001FC712
	public void Initialize(GInterface510 settings)
	{
	}

	// Token: 0x04009ED5 RID: 40661
	public GClass3370 ComputableUnitSettings;

	// Token: 0x04009ED6 RID: 40662
	public GClass3371 PhysicalSettings;

	// Token: 0x04009ED7 RID: 40663
	public GClass3989 VisualSettings;

	// Token: 0x04009ED8 RID: 40664
	public GClass3985 BackBlastSettings;
}
