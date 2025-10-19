using System;

// Token: 0x02000CF3 RID: 3315
public class GClass1354
{
	// Token: 0x060066E2 RID: 26338 RVA: 0x001BCCF7 File Offset: 0x001BAEF7
	public GClass1354(string name, IFPSMeasureStatistics measureStatistics)
	{
		this.GroupName = name;
		this.MeasureStatistics = measureStatistics;
	}

	// Token: 0x060066E3 RID: 26339 RVA: 0x001BCD0D File Offset: 0x001BAF0D
	public void AddValue(double value)
	{
		this.Double_0 += value;
		this.Int_0++;
	}

	// Token: 0x060066E4 RID: 26340 RVA: 0x0042624C File Offset: 0x0042444C
	public void Commit()
	{
		if (this.Int_0 > 0)
		{
			double value = this.Double_0 / (double)this.Int_0;
			this.MeasureStatistics.AddMeasurement(new GStruct132
			{
				Value = value,
				DateTime = DateTime.UtcNow
			});
			this.Double_0 = 0.0;
			this.Int_0 = 0;
		}
	}

	// Token: 0x04005A4D RID: 23117
	public readonly string GroupName;

	// Token: 0x04005A4E RID: 23118
	public readonly IFPSMeasureStatistics MeasureStatistics;

	// Token: 0x04005A4F RID: 23119
	[NonSerialized]
	public double Double_0;

	// Token: 0x04005A50 RID: 23120
	[NonSerialized]
	public int Int_0;
}
