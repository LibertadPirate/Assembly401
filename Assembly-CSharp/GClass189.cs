using System;
using EFT;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public class GClass189 : GClass178
{
	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060009DE RID: 2526 RVA: 0x0017C107 File Offset: 0x0017A307
	public WarnPlayerRequest WarnPlayerRequest_0
	{
		get
		{
			return this.BotOwner_0.WarnData.WarnPlayerRequest;
		}
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0017C119 File Offset: 0x0017A319
	public GClass189(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0017C122 File Offset: 0x0017A322
	public override Vector3? GetTarget()
	{
		return new Vector3?(this.WarnPlayerRequest_0.PointToShoot());
	}
}
