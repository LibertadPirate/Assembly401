using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;

// Token: 0x0200177D RID: 6013
public abstract class GClass2905<T, U> : GInterface322, GInterface321 where U : GInterface320
{
	// Token: 0x17001E10 RID: 7696
	// (get) Token: 0x0600BD00 RID: 48384 RVA: 0x001F5455 File Offset: 0x001F3655
	public GClass2904 Callbacks { get; } = new GClass2904();

	// Token: 0x17001E11 RID: 7697
	// (get) Token: 0x0600BD01 RID: 48385 RVA: 0x001F545D File Offset: 0x001F365D
	public virtual bool CanFastForward
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600BD02 RID: 48386
	public abstract U Start(T input);

	// Token: 0x0600BD03 RID: 48387 RVA: 0x001F5460 File Offset: 0x001F3660
	public void SetController(BaseAnimationHandsController controller)
	{
		this.BaseAnimationHandsController_0 = controller;
	}

	// Token: 0x0600BD04 RID: 48388 RVA: 0x001F5469 File Offset: 0x001F3669
	public virtual void Entry(GInterface322 from)
	{
	}

	// Token: 0x0600BD05 RID: 48389 RVA: 0x001F546B File Offset: 0x001F366B
	public virtual void Transition(Type toOperation, GInterface322 operation)
	{
	}

	// Token: 0x0600BD06 RID: 48390 RVA: 0x001F546D File Offset: 0x001F366D
	public virtual void Exit(GInterface322 to)
	{
		this.Callbacks.Reset();
	}

	// Token: 0x0600BD07 RID: 48391
	public abstract void FastForward();

	// Token: 0x0600BD08 RID: 48392 RVA: 0x001F547A File Offset: 0x001F367A
	public virtual void CheckAbort(CommandMessageType messageType)
	{
	}

	// Token: 0x0600BD09 RID: 48393 RVA: 0x001F547C File Offset: 0x001F367C
	public GClass2905()
	{
	}

	// Token: 0x040096DD RID: 38621
	[NonSerialized]
	public BaseAnimationHandsController BaseAnimationHandsController_0;

	// Token: 0x040096DE RID: 38622
	[CompilerGenerated]
	[NonSerialized]
	public GClass2904 Gclass2904_0;
}
