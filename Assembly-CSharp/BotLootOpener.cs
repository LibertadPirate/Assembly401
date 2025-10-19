using System;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200029F RID: 671
public class BotLootOpener : GClass429
{
	// Token: 0x06001269 RID: 4713 RVA: 0x001820AC File Offset: 0x001802AC
	public BotLootOpener(BotOwner owner) : base(owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x002B24DC File Offset: 0x002B06DC
	public void Interact(LootableContainer door, EInteractionType Etype)
	{
		if (this.TraversingEnd < Time.time)
		{
			this.TraversingLink = true;
			this.TraversingEnd = Time.time + 2.5f;
			InteractionResult interactionResult = new InteractionResult(Etype);
			this.BotOwner_0.GetPlayer.CurrentManagedState.StartDoorInteraction(door, interactionResult, null);
		}
	}

	// Token: 0x04000E64 RID: 3684
	public const float DIR_SIDE_MAX_SQRT = 4f;

	// Token: 0x04000E65 RID: 3685
	[NonSerialized]
	public const float CHECK_RUN_DIST = 27.039997f;

	// Token: 0x04000E66 RID: 3686
	[NonSerialized]
	public const float MAX_DIST = 49f;

	// Token: 0x04000E67 RID: 3687
	[NonSerialized]
	public const float OPEN_DIST = 16f;

	// Token: 0x04000E68 RID: 3688
	[NonSerialized]
	public LootableContainer CurLoot;

	// Token: 0x04000E69 RID: 3689
	[NonSerialized]
	public float NextPosibleDoorOpenTime;

	// Token: 0x04000E6A RID: 3690
	[NonSerialized]
	public float TraversingEnd;

	// Token: 0x04000E6B RID: 3691
	[NonSerialized]
	public float DeltaTime = 12.2f;

	// Token: 0x04000E6C RID: 3692
	[NonSerialized]
	public float SearchCloseDoorTime;

	// Token: 0x04000E6D RID: 3693
	[NonSerialized]
	public bool TraversingLink;
}
