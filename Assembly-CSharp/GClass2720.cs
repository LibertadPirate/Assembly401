using System;

// Token: 0x02001667 RID: 5735
public class GClass2720
{
	// Token: 0x0600B5EF RID: 46575 RVA: 0x001EFDB1 File Offset: 0x001EDFB1
	public GClass2720(GInterface304 model)
	{
		this.Ginterface304_0 = model;
	}

	// Token: 0x0600B5F0 RID: 46576 RVA: 0x001EFDC0 File Offset: 0x001EDFC0
	public void Tick()
	{
		this.method_0();
	}

	// Token: 0x0600B5F1 RID: 46577 RVA: 0x0051FC04 File Offset: 0x0051DE04
	public void method_0()
	{
		GStruct324 data = new GStruct324
		{
			SteppingLengthX = this.Ginterface304_0.GridSettingsModel.SteppingLengthX,
			GridOffsetZ = this.Ginterface304_0.GridSettingsModel.GridOffsetZ,
			ForwardHitPoints = this.Ginterface304_0.GridPointsModel.ForwardWorldHitPoints,
			VerticalHitPoints = this.Ginterface304_0.GridPointsModel.VerticalWorldHitPoints,
			MaxWeightPoint = this.Ginterface304_0.WeightCalculatorModel.MaxWeightPoint
		};
		this.Ginterface304_0.VaultingStateModel.CalculateParameters(data);
	}

	// Token: 0x0400917C RID: 37244
	[NonSerialized]
	public GInterface304 Ginterface304_0;
}
