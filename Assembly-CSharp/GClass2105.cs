using System;

// Token: 0x02001140 RID: 4416
public class GClass2105
{
	// Token: 0x170014D3 RID: 5331
	// (get) Token: 0x060089CB RID: 35275 RVA: 0x001D3E5E File Offset: 0x001D205E
	public GClass2105 GetNextState
	{
		get
		{
			if (this.Transition != null)
			{
				return this.Transition();
			}
			return null;
		}
	}

	// Token: 0x060089CC RID: 35276 RVA: 0x001D3E75 File Offset: 0x001D2075
	public GClass2105(DoorInteractionStateClass baseState)
	{
		this.DoorInteractionStateClass = baseState;
	}

	// Token: 0x060089CD RID: 35277 RVA: 0x001D3E84 File Offset: 0x001D2084
	public virtual void OnEnter()
	{
	}

	// Token: 0x060089CE RID: 35278 RVA: 0x001D3E86 File Offset: 0x001D2086
	public virtual void OnExit()
	{
	}

	// Token: 0x060089CF RID: 35279 RVA: 0x001D3E88 File Offset: 0x001D2088
	public virtual void Update(float dt)
	{
		this.DoorInteractionStateClass.BaseUpdate();
	}

	// Token: 0x040072A0 RID: 29344
	[NonSerialized]
	public DoorInteractionStateClass DoorInteractionStateClass;

	// Token: 0x040072A1 RID: 29345
	public Func<GClass2105> Transition;
}
