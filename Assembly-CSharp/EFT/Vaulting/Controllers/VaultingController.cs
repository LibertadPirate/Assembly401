using System;

namespace EFT.Vaulting.Controllers
{
	// Token: 0x02001666 RID: 5734
	public class VaultingController
	{
		// Token: 0x17001CF4 RID: 7412
		// (get) Token: 0x0600B5EB RID: 46571 RVA: 0x001EFD8D File Offset: 0x001EDF8D
		public GridPointsController GridPointsController
		{
			get
			{
				return this.GridCalculatorController;
			}
		}

		// Token: 0x0600B5EC RID: 46572 RVA: 0x001EFD95 File Offset: 0x001EDF95
		public VaultingController(GInterface304 model, GInterface290 view)
		{
			this.View = view;
			this.Model = model;
			this.method_0();
		}

		// Token: 0x0600B5ED RID: 46573 RVA: 0x0051FB20 File Offset: 0x0051DD20
		public void Tick(GStruct310 data)
		{
			this.GridCalculatorController.Tick();
			this.WeightCalculatorController.Tick(this.Model.GridPointsModel.VerticalWorldHitPoints);
			this.VaultingStateController.Tick();
			this.GridMoverController.Tick(data.ForwardVelocityProjection, data.PlayerRealForward);
			this.GridSurfaceCalculatorController.Tick();
		}

		// Token: 0x0600B5EE RID: 46574 RVA: 0x0051FB84 File Offset: 0x0051DD84
		public void method_0()
		{
			this.GridCalculatorController = new GridPointsController(this.Model);
			this.VaultingStateController = new GClass2720(this.Model);
			this.GridMoverController = new GClass2717(this.Model);
			this.GridSurfaceCalculatorController = new GClass2718(this.Model);
			this.ApproximatorController = new GClass2719(this.Model.SurfaceApproximatorModel);
			this.WeightCalculatorController = new GClass2721(this.Model.WeightCalculatorModel);
		}

		// Token: 0x04009174 RID: 37236
		[NonSerialized]
		public GInterface290 View;

		// Token: 0x04009175 RID: 37237
		[NonSerialized]
		public GInterface304 Model;

		// Token: 0x04009176 RID: 37238
		[NonSerialized]
		public GridPointsController GridCalculatorController;

		// Token: 0x04009177 RID: 37239
		[NonSerialized]
		public GClass2720 VaultingStateController;

		// Token: 0x04009178 RID: 37240
		[NonSerialized]
		public GClass2717 GridMoverController;

		// Token: 0x04009179 RID: 37241
		[NonSerialized]
		public GClass2718 GridSurfaceCalculatorController;

		// Token: 0x0400917A RID: 37242
		[NonSerialized]
		public GClass2719 ApproximatorController;

		// Token: 0x0400917B RID: 37243
		[NonSerialized]
		public GClass2721 WeightCalculatorController;
	}
}
