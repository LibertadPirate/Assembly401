using System;

// Token: 0x02000121 RID: 289
public class CoverSearchDefenceDataClass
{
	// Token: 0x060007A6 RID: 1958 RVA: 0x0017A610 File Offset: 0x00178810
	public CoverSearchDefenceDataClass(float minDefenceLevel, int maxDangerLevel)
	{
		this.minDefenceLevel = minDefenceLevel;
		this.maxDangerLevel = maxDangerLevel;
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0017A626 File Offset: 0x00178826
	public CoverSearchDefenceDataClass(float minDefenceLevel)
	{
		this.minDefenceLevel = minDefenceLevel;
		this.maxDangerLevel = 999;
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0017A640 File Offset: 0x00178840
	public override string ToString()
	{
		return string.Format("DefenceData min:{0}  max:{1}", this.minDefenceLevel, this.maxDangerLevel);
	}

	// Token: 0x040006D8 RID: 1752
	[Obsolete]
	public float minDefenceLevel;

	// Token: 0x040006D9 RID: 1753
	[Obsolete]
	public int maxDangerLevel;
}
