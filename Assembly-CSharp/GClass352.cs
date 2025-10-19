using System;
using EFT;
using UnityEngine;

// Token: 0x0200039C RID: 924
public class GClass352 : BaseBrain
{
	// Token: 0x06001DAE RID: 7598 RVA: 0x002EBFD0 File Offset: 0x002EA1D0
	public GClass352(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass166 layer2 = new GClass166(owner, 75);
		base.method_0(11, layer2, true);
		GClass96 layer3 = new GClass96(owner, 15);
		base.method_0(3, layer3, true);
		GClass62 layer4 = new GClass62(owner, 10);
		base.method_0(1, layer4, true);
		GClass97 layer5 = new GClass97(owner, 0);
		base.method_0(2, layer5, true);
		this.Owner.BotsGroup.OnMemberRemove += this.method_6;
		AIPlaceInfoHalloweenCircle targetCircle = this.Owner.BotsGroup.BotGame.BotsController.EventsController.BotHalloweenEvent.TargetCircle;
		if (targetCircle == null)
		{
			return;
		}
		Transform transform = targetCircle.CastPoints.RandomElement<Transform>();
		this.Owner.Mover.Teleport(transform.position);
	}

	// Token: 0x06001DAF RID: 7599 RVA: 0x0018A989 File Offset: 0x00188B89
	public void method_6(BotOwner obj)
	{
		this.Owner.BotsController.EventsController.BotHalloweenEvent.FirstContact();
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x0018A9A5 File Offset: 0x00188BA5
	public override void Dispose()
	{
		this.Owner.BotsGroup.OnMemberRemove -= this.method_6;
		base.Dispose();
	}

	// Token: 0x06001DB1 RID: 7601 RVA: 0x0018A9C9 File Offset: 0x00188BC9
	public override string ShortName()
	{
		return "Prst event";
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x0018A9D0 File Offset: 0x00188BD0
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x04001562 RID: 5474
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001563 RID: 5475
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001564 RID: 5476
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001565 RID: 5477
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001566 RID: 5478
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x04001567 RID: 5479
	[NonSerialized]
	public const int Int_5 = 11;

	// Token: 0x04001568 RID: 5480
	[NonSerialized]
	public const int Int_6 = 12;
}
