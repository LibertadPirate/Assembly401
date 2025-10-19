using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000D41 RID: 3393
public class LootItemPositionClass
{
	// Token: 0x04005C12 RID: 23570
	public string Id;

	// Token: 0x04005C13 RID: 23571
	public Vector3 Position;

	// Token: 0x04005C14 RID: 23572
	public Vector3 Rotation;

	// Token: 0x04005C15 RID: 23573
	public Item Item;

	// Token: 0x04005C16 RID: 23574
	public MongoID[] ValidProfiles;

	// Token: 0x04005C17 RID: 23575
	public bool IsContainer;

	// Token: 0x04005C18 RID: 23576
	public bool useGravity;

	// Token: 0x04005C19 RID: 23577
	public bool randomRotation;

	// Token: 0x04005C1A RID: 23578
	public Vector3 Shift;

	// Token: 0x04005C1B RID: 23579
	public short PlatformId = -1;
}
