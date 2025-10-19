using System;

// Token: 0x02000CFD RID: 3325
public class GClass1362
{
	// Token: 0x0600674F RID: 26447 RVA: 0x001BD133 File Offset: 0x001BB333
	public GClass1362(string name, IFPSMeasureStatistics measureStatistics)
	{
		this.GroupName = name;
		this.MeasureStatistics = measureStatistics;
	}

	// Token: 0x06006750 RID: 26448 RVA: 0x001BD149 File Offset: 0x001BB349
	public void StartMeasure(float value)
	{
		this.Float_0 = value;
	}

	// Token: 0x06006751 RID: 26449 RVA: 0x00427008 File Offset: 0x00425208
	public void StopMeasure(float value)
	{
		float num = value - this.Float_0;
		this.MeasureStatistics.AddMeasurement(new GStruct132
		{
			Value = (double)num,
			DateTime = DateTime.UtcNow
		});
	}

	// Token: 0x04005A91 RID: 23185
	public readonly string GroupName;

	// Token: 0x04005A92 RID: 23186
	public readonly IFPSMeasureStatistics MeasureStatistics;

	// Token: 0x04005A93 RID: 23187
	[NonSerialized]
	public float Float_0;
}
