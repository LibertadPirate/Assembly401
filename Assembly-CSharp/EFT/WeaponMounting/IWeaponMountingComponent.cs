using System;

namespace EFT.WeaponMounting
{
	// Token: 0x020015D9 RID: 5593
	public interface IWeaponMountingComponent : IDisposable
	{
		// Token: 0x0600B0C1 RID: 45249
		void TryMountWeapon(Player.FirearmController controller);

		// Token: 0x0600B0C2 RID: 45250
		void CancelFindingPoint();

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x0600B0C3 RID: 45251
		IMountingPointDetectionSettings MountingPointDetectionSettings { get; }

		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x0600B0C4 RID: 45252
		// (set) Token: 0x0600B0C5 RID: 45253
		Action OnNothingFound { get; set; }
	}
}
