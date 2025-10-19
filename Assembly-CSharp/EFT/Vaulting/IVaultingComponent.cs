using System;

namespace EFT.Vaulting
{
	// Token: 0x020015F2 RID: 5618
	public interface IVaultingComponent
	{
		// Token: 0x0600B1E5 RID: 45541
		void DoVaultingTick();

		// Token: 0x0600B1E6 RID: 45542
		bool TryVaulting();

		// Token: 0x0600B1E7 RID: 45543
		bool CanDamageLegs(EVaultingStrategy strategy);

		// Token: 0x0600B1E8 RID: 45544
		bool CanDamageLeftHand(EVaultingStrategy strategy);

		// Token: 0x0600B1E9 RID: 45545
		bool CanDamageRightHand(EVaultingStrategy strategy);
	}
}
