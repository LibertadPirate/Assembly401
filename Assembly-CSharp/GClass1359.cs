using System;

// Token: 0x02000CF9 RID: 3321
public class GClass1359
{
	// Token: 0x06006743 RID: 26435 RVA: 0x001BD066 File Offset: 0x001BB266
	public GClass1359(string groupName, IFPSMeasureStatistics measureStatistics)
	{
		this.GroupName = groupName;
		this.MeasureStatistics = measureStatistics;
		this.Bool_0 = false;
	}

	// Token: 0x06006744 RID: 26436 RVA: 0x001BD083 File Offset: 0x001BB283
	public void StartCounting()
	{
		if (!this.Bool_0)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x06006745 RID: 26437 RVA: 0x001BD094 File Offset: 0x001BB294
	public void Increment()
	{
		if (this.Bool_0)
		{
			this.Int_0++;
		}
	}

	// Token: 0x06006746 RID: 26438 RVA: 0x00426E84 File Offset: 0x00425084
	public void StopCounting()
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.MeasureStatistics.AddMeasurement(new GStruct132
		{
			DateTime = DateTime.UtcNow,
			Value = (double)this.Int_0
		});
		this.Int_0 = 0;
	}

	// Token: 0x04005A83 RID: 23171
	public readonly string GroupName;

	// Token: 0x04005A84 RID: 23172
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005A85 RID: 23173
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005A86 RID: 23174
	public readonly IFPSMeasureStatistics MeasureStatistics;
}
