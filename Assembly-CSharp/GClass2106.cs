using System;

// Token: 0x02001141 RID: 4417
public class GClass2106 : GClass2105
{
	// Token: 0x060089D0 RID: 35280 RVA: 0x001D3E95 File Offset: 0x001D2095
	public GClass2106(DoorInteractionStateClass baseState) : base(baseState)
	{
	}

	// Token: 0x060089D1 RID: 35281 RVA: 0x001D3E9E File Offset: 0x001D209E
	public override void OnEnter()
	{
		this.DoorInteractionStateClass.StartInteractionAnimation();
	}

	// Token: 0x060089D2 RID: 35282 RVA: 0x001D3EAB File Offset: 0x001D20AB
	public override void OnExit()
	{
		this.DoorInteractionStateClass.ExecuteInteraction();
	}
}
