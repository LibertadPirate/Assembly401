using System;
using EFT;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class BotBtrData : GClass429
{
	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x060010E2 RID: 4322 RVA: 0x00180E59 File Offset: 0x0017F059
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind.ANGLE_TO_SHOOT_BTR;
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00180E75 File Offset: 0x0017F075
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind.ROTATION_SPEED_BTR;
		}
	}

	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x060010E4 RID: 4324 RVA: 0x00180E91 File Offset: 0x0017F091
	public Vector3 TurretMachineGunShootPoint
	{
		get
		{
			return BTRControllerClass.Instance.BtrVehicle.BTRTurret.machineGunLaunchPoint.position;
		}
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00180EAC File Offset: 0x0017F0AC
	public BotBtrData(BotOwner owner) : base(owner)
	{
		if (owner.Profile.Info.Settings.Role == WildSpawnType.shooterBTR)
		{
			owner.BotsController.BotTradersServices.BTRServices.RegisterBotBTR(owner);
		}
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x002AB49C File Offset: 0x002A969C
	public void SyncBotRotation(Vector3 btrLookDirection)
	{
		Vector3 lookDirection = this.BotOwner_0.LookDirection;
		Vector3 vector = btrLookDirection;
		float num = Vector3.Angle(vector, new Vector3(vector.x, 0f, vector.z));
		float num2 = Mathf.Sign(vector.y);
		float num3 = Vector3.Angle(lookDirection, new Vector3(lookDirection.x, 0f, lookDirection.z));
		float num4 = Mathf.Sign(lookDirection.y);
		lookDirection.y = 0f;
		vector.y = 0f;
		float num5 = Vector3.SignedAngle(lookDirection, vector, Vector3.up);
		float num6 = num3 * num4 - num * num2;
		this.BotOwner_0.ShootData.SetCanShootByState(Mathf.Abs(num5) + Mathf.Abs(num6) < this.Single_0);
		if (Mathf.Abs(num5) < 2f * this.Single_1)
		{
			if (Mathf.Abs(num5) < 0.01f)
			{
				num5 = 0f;
			}
		}
		else
		{
			num5 = Mathf.Sign(num5) * this.Single_1;
		}
		if (Mathf.Abs(num6) < 2f * this.Single_1)
		{
			if (Mathf.Abs(num6) < 0.01f)
			{
				num6 = 0f;
			}
		}
		else
		{
			num6 = Mathf.Sign(num6) * this.Single_1;
		}
		Vector2 deltaRotation = new Vector2(num5, num6);
		this.BotOwner_0.GetPlayer.Rotate(deltaRotation, false);
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x002AB5F8 File Offset: 0x002A97F8
	public bool CanShoot()
	{
		BTRTurretServer btrturret = BTRControllerClass.Instance.BtrVehicle.BTRTurret;
		return btrturret.MachineGunAngleToTarget <= this.Single_0 && btrturret.IsCanShoot;
	}
}
