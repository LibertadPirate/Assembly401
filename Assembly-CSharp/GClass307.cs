using System;
using EFT;
using UnityEngine;

// Token: 0x020001C3 RID: 451
public class GClass307 : GClass177<GClass26>
{
	// Token: 0x06000A41 RID: 2625 RVA: 0x0017C5C5 File Offset: 0x0017A7C5
	public GClass307(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x0029120C File Offset: 0x0028F40C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 8f;
			this.BotOwner_0.WeaponManager.Selector.TryChangeWeapon(false);
		}
	}

	// Token: 0x040008A6 RID: 2214
	[NonSerialized]
	public float Float_0;
}
