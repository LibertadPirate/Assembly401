using System;

// Token: 0x02000CF2 RID: 3314
public class GClass1353 : IFPSMeasureStatistics
{
	// Token: 0x060066DC RID: 26332 RVA: 0x001BCC95 File Offset: 0x001BAE95
	public GClass1353(string name) : this(name, 60)
	{
	}

	// Token: 0x060066DD RID: 26333 RVA: 0x001BCCA0 File Offset: 0x001BAEA0
	public GClass1353(string name, int valuesForAverageCalculation)
	{
		this.String_0 = name;
		this.Gclass801_0 = new GClass801(valuesForAverageCalculation);
	}

	// Token: 0x17000E6E RID: 3694
	// (get) Token: 0x060066DE RID: 26334 RVA: 0x001BCCBB File Offset: 0x001BAEBB
	public string Name
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x17000E6F RID: 3695
	// (get) Token: 0x060066DF RID: 26335 RVA: 0x001BCCC3 File Offset: 0x001BAEC3
	public double Average
	{
		get
		{
			return this.Gclass801_0.Average;
		}
	}

	// Token: 0x17000E70 RID: 3696
	// (get) Token: 0x060066E0 RID: 26336 RVA: 0x001BCCD0 File Offset: 0x001BAED0
	public double LastValue
	{
		get
		{
			return this.Double_0;
		}
	}

	// Token: 0x060066E1 RID: 26337 RVA: 0x001BCCD8 File Offset: 0x001BAED8
	public void AddMeasurement(GStruct132 measurementData)
	{
		this.Gclass801_0.AddValue(measurementData.Value);
		this.Double_0 = measurementData.Value;
	}

	// Token: 0x04005A4A RID: 23114
	[NonSerialized]
	public double Double_0;

	// Token: 0x04005A4B RID: 23115
	[NonSerialized]
	public GClass801 Gclass801_0;

	// Token: 0x04005A4C RID: 23116
	[NonSerialized]
	public string String_0;
}
