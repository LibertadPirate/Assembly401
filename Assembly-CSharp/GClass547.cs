using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003E5 RID: 997
public class GClass547
{
	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x06002080 RID: 8320 RVA: 0x0018C79F File Offset: 0x0018A99F
	public PathControllerClass PathController { get; }

	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x06002081 RID: 8321 RVA: 0x0018C7A7 File Offset: 0x0018A9A7
	public EBotMoverState State { get; }

	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x06002082 RID: 8322 RVA: 0x0018C7AF File Offset: 0x0018A9AF
	public BotPathFinderClass PathFinder { get; }

	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x06002083 RID: 8323 RVA: 0x0018C7B7 File Offset: 0x0018A9B7
	// (set) Token: 0x06002084 RID: 8324 RVA: 0x0018C7BF File Offset: 0x0018A9BF
	public Vector3? LastTargetPoint { get; set; }

	// Token: 0x06002085 RID: 8325 RVA: 0x0018C7C8 File Offset: 0x0018A9C8
	public GClass547(BotOwner owner, EBotMoverState state, BotMover botMover, AICoversData covers)
	{
		this.PathController = new PathControllerClass(owner);
		this.PathFinder = new BotPathFinderClass(owner, botMover, this.PathController, covers);
		this.State = state;
	}

	// Token: 0x0400173C RID: 5948
	[CompilerGenerated]
	[NonSerialized]
	public PathControllerClass PathControllerClass;

	// Token: 0x0400173D RID: 5949
	[CompilerGenerated]
	[NonSerialized]
	public EBotMoverState EbotMoverState_0;

	// Token: 0x0400173E RID: 5950
	[CompilerGenerated]
	[NonSerialized]
	public BotPathFinderClass BotPathFinderClass;

	// Token: 0x0400173F RID: 5951
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0;
}
