using System;

// Token: 0x02000CF8 RID: 3320
public interface IFPSMeasureStatistics
{
	// Token: 0x17000E8B RID: 3723
	// (get) Token: 0x0600673F RID: 26431
	string Name { get; }

	// Token: 0x17000E8C RID: 3724
	// (get) Token: 0x06006740 RID: 26432
	double Average { get; }

	// Token: 0x17000E8D RID: 3725
	// (get) Token: 0x06006741 RID: 26433
	double LastValue { get; }

	// Token: 0x06006742 RID: 26434
	void AddMeasurement(GStruct132 measurementData);
}
