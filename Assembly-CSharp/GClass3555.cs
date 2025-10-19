using System;
using EFT;

// Token: 0x02001B9D RID: 7069
public class GClass3555 : GClass3542
{
	// Token: 0x1700249A RID: 9370
	// (get) Token: 0x0600D6A7 RID: 54951 RVA: 0x00206258 File Offset: 0x00204458
	public GClass3555.EInteractState InteractState
	{
		get
		{
			return this.EinteractState_0;
		}
	}

	// Token: 0x1700249B RID: 9371
	// (get) Token: 0x0600D6A8 RID: 54952 RVA: 0x00206260 File Offset: 0x00204460
	public Player InteractingPlayer
	{
		get
		{
			return this.Player_0;
		}
	}

	// Token: 0x0600D6A9 RID: 54953 RVA: 0x00206268 File Offset: 0x00204468
	public void Invoke(Player interactingPlayer, GClass3555.EInteractState state)
	{
		this.Player_0 = interactingPlayer;
		this.EinteractState_0 = state;
		base.Invoke();
	}

	// Token: 0x0600D6AA RID: 54954 RVA: 0x0020627E File Offset: 0x0020447E
	public override void Reset()
	{
		this.Player_0 = null;
		this.EinteractState_0 = GClass3555.EInteractState.None;
	}

	// Token: 0x0400A544 RID: 42308
	[NonSerialized]
	public GClass3555.EInteractState EinteractState_0;

	// Token: 0x0400A545 RID: 42309
	[NonSerialized]
	public Player Player_0;

	// Token: 0x0200326F RID: 12911
	public enum EInteractState
	{
		// Token: 0x04010F1B RID: 69403
		None,
		// Token: 0x04010F1C RID: 69404
		IsEntering,
		// Token: 0x04010F1D RID: 69405
		Entered,
		// Token: 0x04010F1E RID: 69406
		IsExiting,
		// Token: 0x04010F1F RID: 69407
		Exited
	}
}
