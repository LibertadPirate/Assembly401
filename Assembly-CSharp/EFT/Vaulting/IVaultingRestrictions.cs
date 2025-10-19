using System;

namespace EFT.Vaulting
{
	// Token: 0x020015EF RID: 5615
	public interface IVaultingRestrictions
	{
		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x0600B1DF RID: 45535
		bool IsActive { get; }

		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x0600B1E0 RID: 45536
		float MinDistantToInteract { get; }

		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x0600B1E1 RID: 45537
		float MinHeight { get; }

		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x0600B1E2 RID: 45538
		float MaxHeight { get; }

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x0600B1E3 RID: 45539
		float MinLength { get; }

		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x0600B1E4 RID: 45540
		float MaxLength { get; }
	}
}
