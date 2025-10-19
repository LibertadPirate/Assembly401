using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020003E6 RID: 998
public class GClass548
{
	// Token: 0x1700056C RID: 1388
	// (get) Token: 0x06002086 RID: 8326 RVA: 0x0018C7F8 File Offset: 0x0018A9F8
	// (set) Token: 0x06002087 RID: 8327 RVA: 0x0018C800 File Offset: 0x0018AA00
	public GClass547 CurrentMoverState { get; set; }

	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x06002088 RID: 8328 RVA: 0x0018C809 File Offset: 0x0018AA09
	public GClass547 DefaultMoverState
	{
		get
		{
			return this.Dictionary_0[EBotMoverState.Default];
		}
	}

	// Token: 0x06002089 RID: 8329 RVA: 0x0018C817 File Offset: 0x0018AA17
	public GClass548(BotOwner owner, BotMover botMover, AICoversData covers)
	{
		this.BotOwner_0 = owner;
		this.method_0(owner, EBotMoverState.Default, botMover, covers);
		this.method_0(owner, EBotMoverState.NearDoor, botMover, covers);
		this.CurrentMoverState = this.Dictionary_0[EBotMoverState.Default];
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x0018C857 File Offset: 0x0018AA57
	public void method_0(BotOwner owner, EBotMoverState state, BotMover botMover, AICoversData covers)
	{
		this.Dictionary_0.Add(state, new GClass547(owner, state, botMover, covers));
	}

	// Token: 0x0600208B RID: 8331 RVA: 0x002F76C4 File Offset: 0x002F58C4
	public void SetState(EBotMoverState state)
	{
		if (state == this.CurrentMoverState.State)
		{
			return;
		}
		this.CurrentMoverState.LastTargetPoint = this.BotOwner_0.Mover.TargetPoint;
		this.CurrentMoverState = this.Dictionary_0[state];
		if (state == EBotMoverState.Default)
		{
			if (this.CurrentMoverState.PathController.TargetPoint != null)
			{
				this.CurrentMoverState.PathFinder.GoToPosition(this.CurrentMoverState.PathController.TargetPoint.Value, true, 0.5f, false, false, false, true, true);
			}
			else if (this.CurrentMoverState.LastTargetPoint != null)
			{
				this.CurrentMoverState.PathFinder.GoToPosition(this.CurrentMoverState.LastTargetPoint.Value, true, 0.5f, false, false, false, true, true);
			}
		}
		Action<GClass547> onStateChanged = this.OnStateChanged;
		if (onStateChanged == null)
		{
			return;
		}
		onStateChanged(this.CurrentMoverState);
	}

	// Token: 0x04001740 RID: 5952
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001741 RID: 5953
	[CompilerGenerated]
	[NonSerialized]
	public GClass547 Gclass547_0;

	// Token: 0x04001742 RID: 5954
	[NonSerialized]
	public Dictionary<EBotMoverState, GClass547> Dictionary_0 = new Dictionary<EBotMoverState, GClass547>();

	// Token: 0x04001743 RID: 5955
	public Action<GClass547> OnStateChanged;
}
