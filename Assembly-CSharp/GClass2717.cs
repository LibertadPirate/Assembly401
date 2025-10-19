using System;
using UnityEngine;

// Token: 0x02001661 RID: 5729
public class GClass2717
{
	// Token: 0x0600B5DF RID: 46559 RVA: 0x001EFD1B File Offset: 0x001EDF1B
	public GClass2717(GInterface304 model)
	{
		this.Ginterface304_0 = model;
	}

	// Token: 0x0600B5E0 RID: 46560 RVA: 0x0051F908 File Offset: 0x0051DB08
	public void Tick(Vector3 forwardProjection, Vector3 playerRealForward)
	{
		GStruct319 data = new GStruct319
		{
			GridOffsetX = this.Ginterface304_0.GridSettingsModel.GridOffsetX,
			GridOffsetY = this.Ginterface304_0.GridSettingsModel.GridOffsetY,
			GridOffsetZ = this.Ginterface304_0.GridSettingsModel.GridOffsetZ,
			ForwardProjection = forwardProjection,
			PlayerRealForward = playerRealForward,
			OffsetFactor = this.Ginterface304_0.GridSettingsModel.OffsetFactor
		};
		this.Ginterface304_0.GridRootMoverModel.RecalculateGridOffset(data);
	}

	// Token: 0x04009170 RID: 37232
	[NonSerialized]
	public GInterface304 Ginterface304_0;
}
