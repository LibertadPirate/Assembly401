using System;
using System.Runtime.CompilerServices;

// Token: 0x02001BB7 RID: 7095
public class GClass3574 : GClass3542
{
	// Token: 0x170024C3 RID: 9411
	// (get) Token: 0x0600D73C RID: 55100 RVA: 0x00206982 File Offset: 0x00204B82
	// (set) Token: 0x0600D73D RID: 55101 RVA: 0x0020698A File Offset: 0x00204B8A
	public string InteractionTag { get; set; }

	// Token: 0x170024C4 RID: 9412
	// (get) Token: 0x0600D73E RID: 55102 RVA: 0x00206993 File Offset: 0x00204B93
	// (set) Token: 0x0600D73F RID: 55103 RVA: 0x0020699B File Offset: 0x00204B9B
	public EInteractionStatus InteractionStatus { get; set; }

	// Token: 0x0600D740 RID: 55104 RVA: 0x002069A4 File Offset: 0x00204BA4
	public void Invoke(string interactionTag, EInteractionStatus interactionStatus)
	{
		this.InteractionTag = interactionTag;
		this.InteractionStatus = interactionStatus;
		base.Invoke();
	}

	// Token: 0x0600D741 RID: 55105 RVA: 0x002069BA File Offset: 0x00204BBA
	public override void Reset()
	{
		this.InteractionTag = null;
		this.InteractionStatus = EInteractionStatus.Started;
	}

	// Token: 0x0400A57D RID: 42365
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A57E RID: 42366
	[CompilerGenerated]
	[NonSerialized]
	public EInteractionStatus EinteractionStatus_0;
}
