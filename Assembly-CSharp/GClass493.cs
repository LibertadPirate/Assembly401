using System;
using EFT;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x020003DD RID: 989
public class GClass493 : BotMover
{
	// Token: 0x0600204C RID: 8268 RVA: 0x0018C520 File Offset: 0x0018A720
	public GClass493(BotOwner owner, Player player, AICoversData covers) : base(owner, player, covers)
	{
	}

	// Token: 0x0600204D RID: 8269 RVA: 0x0018C52B File Offset: 0x0018A72B
	public override bool CheckCornerIndexByReachDist(float distCur, Vector3 position)
	{
		return true;
	}

	// Token: 0x0600204E RID: 8270 RVA: 0x0018C52E File Offset: 0x0018A72E
	public override void SetLastContex(float remainDist, Vector3 directionMove, Vector3 targetPos)
	{
	}

	// Token: 0x0600204F RID: 8271 RVA: 0x0018C530 File Offset: 0x0018A730
	public override void SetPose(float targetPose)
	{
	}

	// Token: 0x06002050 RID: 8272 RVA: 0x0018C532 File Offset: 0x0018A732
	public override void Sprint(bool val, bool withDebugCallback = true)
	{
	}

	// Token: 0x06002051 RID: 8273 RVA: 0x0018C534 File Offset: 0x0018A734
	public override void GoToByWay(Vector3[] way, float reachDist)
	{
	}

	// Token: 0x06002052 RID: 8274 RVA: 0x002F6A70 File Offset: 0x002F4C70
	public override void ManualUpdate()
	{
		BTRControllerClass instance = BTRControllerClass.Instance;
		if (instance != null && instance.BtrVehicle != null)
		{
			BTRVehicle btrVehicle = instance.BtrVehicle;
			this.BotOwner_0.Mover.Teleport(btrVehicle.BTRTurret.transform.position);
			if (this.BotOwner_0.BotBtrData.CanShoot())
			{
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy != null)
				{
					this.BotOwner_0.BotBtrData.SyncBotRotation(goalEnemy.Person.PlayerBones.Head.position - btrVehicle.BTRTurret.machineGunLaunchPoint.position);
				}
			}
			else
			{
				this.BotOwner_0.BotBtrData.SyncBotRotation(btrVehicle.BTRTurret.machineGunRoot.forward);
			}
		}
		this.BotOwner_0.SetPose(1f);
	}

	// Token: 0x06002053 RID: 8275 RVA: 0x0018C536 File Offset: 0x0018A736
	public override bool CheckIsOnPoint(Vector3 position)
	{
		return true;
	}
}
