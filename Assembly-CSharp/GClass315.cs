using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000374 RID: 884
public class GClass315 : BaseBrain
{
	// Token: 0x06001CE6 RID: 7398 RVA: 0x002E85AC File Offset: 0x002E67AC
	public GClass315(BotOwner owner) : base(owner)
	{
		this.Gclass25_0 = new GClass25(10f, new Action(this.method_6), false);
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(7, layer3, true);
		GClass156 layer4 = new GClass156(owner, 50);
		base.method_0(2, layer4, true);
		GClass139 layer5 = new GClass139(owner, 40);
		base.method_0(6, layer5, true);
		GClass47 layer6 = new GClass47(owner, 9);
		base.method_0(4, layer6, true);
		GClass135 gclass = new GClass135(owner, 0, false, CoverLevel.Lay, false);
		Vector3? controlPosition = this.Owner.BotsController.EventsController.BotsMinotaurLabirint.ControlPosition;
		if (controlPosition != null)
		{
			this.Vector3_0 = controlPosition.Value;
		}
		else
		{
			this.Vector3_0 = this.Owner.Position;
		}
		gclass.SetCorePosition(this.Vector3_0);
		base.method_0(3, gclass, true);
	}

	// Token: 0x06001CE7 RID: 7399 RVA: 0x0018A196 File Offset: 0x00188396
	public override void ManualUpdate()
	{
		this.Gclass25_0.Update();
		base.ManualUpdate();
	}

	// Token: 0x06001CE8 RID: 7400 RVA: 0x002E86C0 File Offset: 0x002E68C0
	public void method_6()
	{
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.Owner.EnemiesController.EnemyInfos)
		{
			IPlayer key = keyValuePair.Key;
			if ((this.Vector3_0 - key.Position).sqrMagnitude <= 4f)
			{
				Player.FirearmController firearmController = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(key.ProfileId).HandsController as Player.FirearmController;
				if (firearmController != null && firearmController.IsInventoryOpen())
				{
					this.Owner.BotsGroup.ReportAboutEnemy(key, EEnemyPartVisibleType.Sence, this.Owner);
				}
			}
		}
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x0018A1A9 File Offset: 0x001883A9
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, -1, 45, 76, -1, -1);
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x0018A1B9 File Offset: 0x001883B9
	public override string ShortName()
	{
		return "KillaAgro";
	}

	// Token: 0x040013E9 RID: 5097
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013EA RID: 5098
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013EB RID: 5099
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013EC RID: 5100
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013ED RID: 5101
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040013EE RID: 5102
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040013EF RID: 5103
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040013F0 RID: 5104
	[NonSerialized]
	public const int Int_7 = 12;

	// Token: 0x040013F1 RID: 5105
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x040013F2 RID: 5106
	[NonSerialized]
	public Vector3 Vector3_0;
}
