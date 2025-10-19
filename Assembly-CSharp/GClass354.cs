using System;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x020003A3 RID: 931
public class GClass354 : BaseBrain
{
	// Token: 0x06001DF0 RID: 7664 RVA: 0x002ECB00 File Offset: 0x002EAD00
	public GClass354(BotOwner owner) : base(owner)
	{
		GClass69 layer = new GClass69(owner, 10);
		base.method_0(1, layer, true);
		ActiveHealthController activeHealthController = this.Owner.GetPlayer.HealthController as ActiveHealthController;
		if (activeHealthController != null)
		{
			activeHealthController.SetDamageCoeff(0f);
		}
		this.Owner.GetPlayer.Loyalty.MarkAsCanBeFreeKilled();
		if (BTRControllerClass.Instance != null)
		{
			BTRControllerClass.Instance.RegisterBotShooterBTR(this.Owner);
		}
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x0018AD4A File Offset: 0x00188F4A
	public void method_6()
	{
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x002ECB78 File Offset: 0x002EAD78
	public void method_7(IPlayer aggressor)
	{
		this.Owner.BotsGroup.AddEnemy(aggressor, EBotEnemyCause.attackBTR);
		if (!string.IsNullOrEmpty(aggressor.GroupId))
		{
			foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
			{
				if (player.GroupId == aggressor.GroupId)
				{
					this.Owner.BotsGroup.AddEnemy(player, EBotEnemyCause.attackBTR);
				}
			}
		}
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x002ECC14 File Offset: 0x002EAE14
	public override void ManualUpdate()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.method_6();
		base.ManualUpdate();
		BTRControllerClass instance = BTRControllerClass.Instance;
		if (instance != null)
		{
			if (instance.BtrVehicle == null)
			{
				this.Bool_0 = true;
				return;
			}
			BTRVehicle btrVehicle = instance.BtrVehicle;
			EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
			if (goalEnemy != null)
			{
				if (goalEnemy.IsVisible)
				{
					btrVehicle.BTRTurret.targetPosition = goalEnemy.Person.PlayerBones.Head.position;
					return;
				}
			}
			else
			{
				btrVehicle.BTRTurret.targetPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x0018AD4C File Offset: 0x00188F4C
	public override GClass671 EventsPriority()
	{
		return null;
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x0018AD4F File Offset: 0x00188F4F
	public override string ShortName()
	{
		return "BTR";
	}

	// Token: 0x040015AE RID: 5550
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040015AF RID: 5551
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040015B0 RID: 5552
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040015B1 RID: 5553
	[NonSerialized]
	public bool Bool_1;
}
