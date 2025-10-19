using System;
using EFT;
using UnityEngine;

// Token: 0x0200013C RID: 316
public class GClass182 : GClass178
{
	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000870 RID: 2160 RVA: 0x0017AEF0 File Offset: 0x001790F0
	public override bool _checkIsReady
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0017AEF3 File Offset: 0x001790F3
	public GClass182(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x00287F58 File Offset: 0x00286158
	public override Vector3? GetTarget()
	{
		return new Vector3?(this.BotOwner_0.FlashGrenade.PlaceToShoot.Value);
	}
}
