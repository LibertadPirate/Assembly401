using System;
using EFT;

// Token: 0x02000379 RID: 889
public class GClass318 : BaseBrain
{
	// Token: 0x06001CFE RID: 7422 RVA: 0x002E8C28 File Offset: 0x002E6E28
	public GClass318(BotOwner owner) : base(owner)
	{
		this.Owner.BotsController.EventsController.BotsMinotaurLabirint.Init(owner, this.Owner.BotsController);
		owner.GetPlayer.OnIPlayerDeadOrUnspawn += this.method_6;
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(7, layer3, true);
		GClass159 layer4 = new GClass159(owner, 50);
		base.method_0(2, layer4, true);
		GClass139 layer5 = new GClass139(owner, 40);
		base.method_0(6, layer5, true);
		GClass163 layer6 = new GClass163(owner, 9);
		base.method_0(4, layer6, true);
		GClass133 layer7 = new GClass133(owner, 0);
		base.method_0(3, layer7, true);
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x0018A27D File Offset: 0x0018847D
	public void method_6(IPlayer obj)
	{
		this.Owner.BotsController.EventsController.BotsMinotaurLabirint.TagillaDeath(this.Owner);
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x0018A29F File Offset: 0x0018849F
	public override void Dispose()
	{
		this.Owner.GetPlayer.OnIPlayerDeadOrUnspawn -= this.method_6;
		base.Dispose();
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x0018A2C3 File Offset: 0x001884C3
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, -1, 45, 76, -1, -1);
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x0018A2D3 File Offset: 0x001884D3
	public override string ShortName()
	{
		return "TagillaAgro";
	}

	// Token: 0x04001423 RID: 5155
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001424 RID: 5156
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001425 RID: 5157
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001426 RID: 5158
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001427 RID: 5159
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001428 RID: 5160
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001429 RID: 5161
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x0400142A RID: 5162
	[NonSerialized]
	public const int Int_7 = 12;
}
