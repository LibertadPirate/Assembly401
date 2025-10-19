using System;
using EFT;
using UnityEngine;

// Token: 0x020004FC RID: 1276
public interface GInterface14
{
	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x06002A26 RID: 10790
	Vector3 Position { get; }

	// Token: 0x17000727 RID: 1831
	// (get) Token: 0x06002A27 RID: 10791
	bool HaveLookSide { get; }

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x06002A28 RID: 10792
	int LookIndexes { get; }

	// Token: 0x06002A29 RID: 10793
	Vector3 LookDir(int index);

	// Token: 0x06002A2A RID: 10794
	void SetOwner(BotOwner owner);

	// Token: 0x06002A2B RID: 10795
	int GetOwnerId();
}
