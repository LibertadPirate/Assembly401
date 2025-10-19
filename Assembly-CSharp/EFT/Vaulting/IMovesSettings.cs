using System;

namespace EFT.Vaulting
{
	// Token: 0x020015EB RID: 5611
	public interface IMovesSettings
	{
		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x0600B1D8 RID: 45528
		IVaultSettings VaultSettings { get; }

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x0600B1D9 RID: 45529
		IClimbSettings ClimbSettings { get; }
	}
}
