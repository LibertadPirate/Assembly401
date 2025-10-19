using System;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02001527 RID: 5415
public abstract class GClass2582 : GInterface270, IDisposable
{
	// Token: 0x1400029E RID: 670
	// (add) Token: 0x0600AC43 RID: 44099
	// (remove) Token: 0x0600AC44 RID: 44100
	public abstract event Action<EPlayerState, EPlayerState> StateChanged;

	// Token: 0x1400029F RID: 671
	// (add) Token: 0x0600AC45 RID: 44101
	// (remove) Token: 0x0600AC46 RID: 44102
	public abstract event Action<float> EnterMountedState;

	// Token: 0x140002A0 RID: 672
	// (add) Token: 0x0600AC47 RID: 44103
	// (remove) Token: 0x0600AC48 RID: 44104
	public abstract event Action<float> ExitMountedState;

	// Token: 0x17001A2E RID: 6702
	// (get) Token: 0x0600AC49 RID: 44105
	public abstract EMountSideDirection MountSideDirection { get; }

	// Token: 0x17001A2F RID: 6703
	// (get) Token: 0x0600AC4A RID: 44106
	public abstract Vector3 MountingPoint { get; }

	// Token: 0x0600AC4B RID: 44107
	public abstract void StateChangedHandler(EPlayerState previousState, EPlayerState nextState);

	// Token: 0x0600AC4C RID: 44108
	public abstract void EnterMountedStateHandler(float timeToMount);

	// Token: 0x0600AC4D RID: 44109
	public abstract void ExitMountedStateHandler(float timeToUnmount);

	// Token: 0x0600AC4E RID: 44110
	public abstract void Dispose();

	// Token: 0x0600AC4F RID: 44111 RVA: 0x005027DC File Offset: 0x005009DC
	public ~GClass2582()
	{
		this.Dispose();
	}

	// Token: 0x0600AC50 RID: 44112 RVA: 0x001EA7D7 File Offset: 0x001E89D7
	public GClass2582()
	{
	}
}
