using System;

namespace EFT.Vaulting.Controllers
{
	// Token: 0x02001662 RID: 5730
	public class GridPointsController : GInterface305
	{
		// Token: 0x0600B5E1 RID: 46561 RVA: 0x001EFD2A File Offset: 0x001EDF2A
		public GridPointsController(GInterface304 model)
		{
			this.Model = model;
			this.UpdateGridParameters();
		}

		// Token: 0x0600B5E2 RID: 46562 RVA: 0x001EFD3F File Offset: 0x001EDF3F
		public void Tick()
		{
			this.method_0();
		}

		// Token: 0x0600B5E3 RID: 46563 RVA: 0x0051F99C File Offset: 0x0051DB9C
		public void UpdateGridParameters()
		{
			GStruct320 gstruct = new GStruct320
			{
				GridSizeX = this.Model.GridSettingsModel.GridSizeX,
				GridSizeY = this.Model.GridSettingsModel.GridSizeY,
				GridSizeZ = this.Model.GridSettingsModel.GridSizeZ,
				SteppingLengthX = this.Model.GridSettingsModel.SteppingLengthX,
				SteppingLengthY = this.Model.GridSettingsModel.SteppingLengthY,
				SteppingLengthZ = this.Model.GridSettingsModel.SteppingLengthZ,
				GridOffsetX = this.Model.GridSettingsModel.GridOffsetX,
				GridOffsetY = this.Model.GridSettingsModel.GridOffsetY,
				GridOffsetZ = this.Model.GridSettingsModel.GridOffsetZ,
				GridOffsetFactor = this.Model.GridSettingsModel.OffsetFactor
			};
			this.Model.GridPointsModel.RecalculateGrid(gstruct);
		}

		// Token: 0x0600B5E4 RID: 46564 RVA: 0x001EFD47 File Offset: 0x001EDF47
		public void method_0()
		{
			this.Model.GridPointsModel.CalculateHitPoints();
		}

		// Token: 0x04009171 RID: 37233
		[NonSerialized]
		public GInterface304 Model;
	}
}
