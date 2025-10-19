using System;
using UnityEngine;

namespace EFT.Vaulting
{
	// Token: 0x020015FF RID: 5631
	public interface IVaultingParameters
	{
		// Token: 0x17001BB2 RID: 7090
		// (get) Token: 0x0600B251 RID: 45649
		float VaultingLength { get; }

		// Token: 0x17001BB3 RID: 7091
		// (get) Token: 0x0600B252 RID: 45650
		float VaultingHeight { get; }

		// Token: 0x17001BB4 RID: 7092
		// (get) Token: 0x0600B253 RID: 45651
		float BehindObstacleRatio { get; }

		// Token: 0x17001BB5 RID: 7093
		// (get) Token: 0x0600B254 RID: 45652
		float AbsoluteForwardVelocity { get; }

		// Token: 0x17001BB6 RID: 7094
		// (get) Token: 0x0600B255 RID: 45653
		Vector3 MaxWeightPointPosition { get; }

		// Token: 0x0600B256 RID: 45654
		EVaultingStrategy GetVaultingStrategy();

		// Token: 0x0600B257 RID: 45655
		EVaultingStrategy GetAutoVaultingStrategy();
	}
}
