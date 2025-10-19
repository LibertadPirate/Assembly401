using System;

namespace EFT.Vaulting
{
	// Token: 0x020015E9 RID: 5609
	public interface IVaultingSettings
	{
		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x0600B1CA RID: 45514
		bool IsActive { get; }

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x0600B1CB RID: 45515
		float VaultingInputTime { get; }

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x0600B1CC RID: 45516
		IGridSettings GridSettings { get; }

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x0600B1CD RID: 45517
		IMovesSettings MovesSettings { get; }
	}
}
