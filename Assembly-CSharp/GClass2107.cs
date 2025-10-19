using System;

// Token: 0x02001142 RID: 4418
public class GClass2107 : GClass2105
{
	// Token: 0x060089D3 RID: 35283 RVA: 0x001D3EB8 File Offset: 0x001D20B8
	public GClass2107(DoorInteractionStateClass baseState) : base(baseState)
	{
	}

	// Token: 0x060089D4 RID: 35284 RVA: 0x001D3EC1 File Offset: 0x001D20C1
	public override void OnExit()
	{
		this.DoorInteractionStateClass.StopInteractionAnimation();
	}
}
