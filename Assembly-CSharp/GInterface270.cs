using System;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02001528 RID: 5416
public interface GInterface270 : IDisposable
{
	// Token: 0x140002A1 RID: 673
	// (add) Token: 0x0600AC51 RID: 44113
	// (remove) Token: 0x0600AC52 RID: 44114
	event Action<EPlayerState, EPlayerState> StateChanged;

	// Token: 0x140002A2 RID: 674
	// (add) Token: 0x0600AC53 RID: 44115
	// (remove) Token: 0x0600AC54 RID: 44116
	event Action<float> EnterMountedState;

	// Token: 0x140002A3 RID: 675
	// (add) Token: 0x0600AC55 RID: 44117
	// (remove) Token: 0x0600AC56 RID: 44118
	event Action<float> ExitMountedState;

	// Token: 0x17001A30 RID: 6704
	// (get) Token: 0x0600AC57 RID: 44119
	EMountSideDirection MountSideDirection { get; }

	// Token: 0x17001A31 RID: 6705
	// (get) Token: 0x0600AC58 RID: 44120
	Vector3 MountingPoint { get; }
}
