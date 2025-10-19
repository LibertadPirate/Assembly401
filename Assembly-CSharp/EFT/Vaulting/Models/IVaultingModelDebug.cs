using System;

namespace EFT.Vaulting.Models
{
	// Token: 0x0200165F RID: 5727
	public interface IVaultingModelDebug
	{
		// Token: 0x17001CEB RID: 7403
		// (get) Token: 0x0600B5D6 RID: 46550
		IGridPointsModelDebug GridPointsModelDebug { get; }

		// Token: 0x17001CEC RID: 7404
		// (get) Token: 0x0600B5D7 RID: 46551
		IGridSettingsModelDebug GridSettingsModelDebug { get; }

		// Token: 0x17001CED RID: 7405
		// (get) Token: 0x0600B5D8 RID: 46552
		IVaultingRestrictionsModelDebug VaultingRestrictionsModelDebug { get; }

		// Token: 0x17001CEE RID: 7406
		// (get) Token: 0x0600B5D9 RID: 46553
		IVaultingStateModelDebug VaultingStateModelDebug { get; }

		// Token: 0x17001CEF RID: 7407
		// (get) Token: 0x0600B5DA RID: 46554
		IGridRootMoverModelDebug GridRootModelDebug { get; }

		// Token: 0x17001CF0 RID: 7408
		// (get) Token: 0x0600B5DB RID: 46555
		IObstacleCalculatorModelDebug ObstacleCalculatorModelDebug { get; }

		// Token: 0x17001CF1 RID: 7409
		// (get) Token: 0x0600B5DC RID: 46556
		IAutomaticVaultingModelDebug AutomaticVaultingModelDebug { get; }

		// Token: 0x17001CF2 RID: 7410
		// (get) Token: 0x0600B5DD RID: 46557
		ISurfaceApproximatorModelDebug SurfaceApproximatorModelDebug { get; }

		// Token: 0x17001CF3 RID: 7411
		// (get) Token: 0x0600B5DE RID: 46558
		IWeightCalculatorModelDebug WeightCalculatorModelDebug { get; }
	}
}
