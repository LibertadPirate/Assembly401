using System;

// Token: 0x02000CFA RID: 3322
public class GClass1360
{
	// Token: 0x06006747 RID: 26439 RVA: 0x001BD0AC File Offset: 0x001BB2AC
	public GClass1360(string name, IFPSMeasureStatistics measureStatistics)
	{
		this.GroupName = name;
		this.MeasureStatistics = measureStatistics;
	}

	// Token: 0x06006748 RID: 26440 RVA: 0x001BD0D1 File Offset: 0x001BB2D1
	public void AddValue(double value)
	{
		if (value > this.Double_0)
		{
			this.Double_0 = value;
		}
	}

	// Token: 0x06006749 RID: 26441 RVA: 0x00426ED0 File Offset: 0x004250D0
	public void Commit()
	{
		if (this.Double_0 > -1.7976931348623157E+308)
		{
			this.MeasureStatistics.AddMeasurement(new GStruct132
			{
				Value = this.Double_0,
				DateTime = DateTime.UtcNow
			});
			this.Double_0 = double.MinValue;
		}
	}

	// Token: 0x04005A87 RID: 23175
	public readonly string GroupName;

	// Token: 0x04005A88 RID: 23176
	public readonly IFPSMeasureStatistics MeasureStatistics;

	// Token: 0x04005A89 RID: 23177
	[NonSerialized]
	public double Double_0 = double.MinValue;
}
