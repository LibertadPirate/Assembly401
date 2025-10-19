using System;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F5 RID: 6389
	public interface IAdjustableOpticData
	{
		// Token: 0x17002025 RID: 8229
		// (get) Token: 0x0600C6E8 RID: 50920
		bool IsAdjustableOptic { get; }

		// Token: 0x17002026 RID: 8230
		// (get) Token: 0x0600C6E9 RID: 50921
		Vector3 MinMaxFov { get; }

		// Token: 0x17002027 RID: 8231
		// (get) Token: 0x0600C6EA RID: 50922
		float ZoomSensitivity { get; }

		// Token: 0x17002028 RID: 8232
		// (get) Token: 0x0600C6EB RID: 50923
		float AdjustableOpticSensitivity { get; }

		// Token: 0x17002029 RID: 8233
		// (get) Token: 0x0600C6EC RID: 50924
		float AdjustableOpticSensitivityMax { get; }
	}
}
