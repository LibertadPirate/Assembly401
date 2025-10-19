using System;
using EFT;
using UnityEngine;

// Token: 0x0200014F RID: 335
public class GClass279 : GClass278
{
	// Token: 0x060008AC RID: 2220 RVA: 0x0017B1FF File Offset: 0x001793FF
	public GClass279(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x002890D0 File Offset: 0x002872D0
	public override void Look()
	{
		GClass595 gclass = this.BotOwner_0.BotRequestController.CurRequest as GClass595;
		if (this.Float_12 < Time.time)
		{
			this.Float_12 = Time.time + 1f;
			PlaceForCheck placeForCheck = this.BotOwner_0.BotsGroup.YoungestFastPlace(this.BotOwner_0, 20f, 3f);
			this.Bool_1 = (placeForCheck != null);
		}
		if (gclass != null && gclass.Direction != null && !this.Bool_1)
		{
			this.BotOwner_0.Steering.LookToDirection(gclass.Direction.Value);
			return;
		}
		base.Look();
	}

	// Token: 0x04000795 RID: 1941
	[NonSerialized]
	public float Float_12;

	// Token: 0x04000796 RID: 1942
	[NonSerialized]
	public bool Bool_1;
}
