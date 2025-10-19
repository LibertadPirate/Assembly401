using System;
using EFT;
using UnityEngine;

// Token: 0x0200013F RID: 319
public class GClass185 : GClass178
{
	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000878 RID: 2168 RVA: 0x0017AF3E File Offset: 0x0017913E
	public override bool _checkIsReady
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0017AF41 File Offset: 0x00179141
	public GClass185(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0017AF4A File Offset: 0x0017914A
	public override Vector3? GetTarget()
	{
		return new Vector3?(this.BotOwner_0.SmokeGrenade.PlaceToShoot);
	}
}
