using System;
using EFT;

// Token: 0x02001BA4 RID: 7076
public class GClass3562 : GClass3542
{
	// Token: 0x170024A4 RID: 9380
	// (get) Token: 0x0600D6C7 RID: 54983 RVA: 0x002063C0 File Offset: 0x002045C0
	public GClass3562.EInteractState InteractState
	{
		get
		{
			return this.EinteractState_0;
		}
	}

	// Token: 0x170024A5 RID: 9381
	// (get) Token: 0x0600D6C8 RID: 54984 RVA: 0x002063C8 File Offset: 0x002045C8
	public IPlayer InteractingPlayer
	{
		get
		{
			return this.Iplayer_0;
		}
	}

	// Token: 0x0600D6C9 RID: 54985 RVA: 0x00577448 File Offset: 0x00575648
	public void Invoke(IPlayer interactingPlayer, bool entered)
	{
		this.Iplayer_0 = interactingPlayer;
		if (entered)
		{
			if (this.Iplayer_0.IsYourPlayer)
			{
				this.EinteractState_0 = GClass3562.EInteractState.MyPlayerEntered;
			}
			else
			{
				this.EinteractState_0 = GClass3562.EInteractState.MyPlayerEntered;
			}
		}
		else if (this.Iplayer_0.IsYourPlayer)
		{
			this.EinteractState_0 = GClass3562.EInteractState.MyPlayerExited;
		}
		else
		{
			this.EinteractState_0 = GClass3562.EInteractState.MyPlayerExited;
		}
		base.Invoke();
	}

	// Token: 0x0600D6CA RID: 54986 RVA: 0x002063D0 File Offset: 0x002045D0
	public override void Reset()
	{
		this.Iplayer_0 = null;
		this.EinteractState_0 = GClass3562.EInteractState.None;
	}

	// Token: 0x0400A54E RID: 42318
	[NonSerialized]
	public GClass3562.EInteractState EinteractState_0;

	// Token: 0x0400A54F RID: 42319
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x02003270 RID: 12912
	public enum EInteractState
	{
		// Token: 0x04010F21 RID: 69409
		None,
		// Token: 0x04010F22 RID: 69410
		MyPlayerEntered,
		// Token: 0x04010F23 RID: 69411
		MyPlayerExited,
		// Token: 0x04010F24 RID: 69412
		PlayerEntered = 1,
		// Token: 0x04010F25 RID: 69413
		PlayerExited
	}
}
