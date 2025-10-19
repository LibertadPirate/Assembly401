using System;

// Token: 0x02001664 RID: 5732
public class GClass2718
{
	// Token: 0x0600B5E6 RID: 46566 RVA: 0x001EFD59 File Offset: 0x001EDF59
	public GClass2718(GInterface304 model)
	{
		this.Ginterface304_0 = model;
	}

	// Token: 0x0600B5E7 RID: 46567 RVA: 0x001EFD68 File Offset: 0x001EDF68
	public void Tick()
	{
		this.method_0();
	}

	// Token: 0x0600B5E8 RID: 46568 RVA: 0x0051FAB0 File Offset: 0x0051DCB0
	public void method_0()
	{
		GStruct321 data = new GStruct321
		{
			GridSteppingZ = this.Ginterface304_0.GridSettingsModel.SteppingLengthZ,
			VerticalHitPoints = this.Ginterface304_0.GridPointsModel.VerticalWorldHitPoints,
			MaxWeightPoint = this.Ginterface304_0.WeightCalculatorModel.MaxWeightPoint
		};
		this.Ginterface304_0.ObstacleCalculatorModel.CalculateSurface(data);
	}

	// Token: 0x04009172 RID: 37234
	[NonSerialized]
	public GInterface304 Ginterface304_0;
}
