using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200019A RID: 410
public class GClass276 : GClass177<GClass28>
{
	// Token: 0x060009B1 RID: 2481 RVA: 0x0028DC28 File Offset: 0x0028BE28
	public GClass276(BotOwner bot) : base(bot)
	{
		this.Gclass274_0 = new GClass274(bot);
		this.Gclass178_0 = new GClass183(bot);
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0017BEB1 File Offset: 0x0017A0B1
	public override void UpdateNodeByBrain(GClass28 data)
	{
		this.method_1(data);
		this.method_0();
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0028DC78 File Offset: 0x0028BE78
	public void method_0()
	{
		if (this.Float_2 > Time.time)
		{
			return;
		}
		this.Float_2 = Time.time + 2f;
		if (this.BotOwner_0.BotsGroup.MembersCount <= 1)
		{
			return;
		}
		for (int i = 0; i < Mathf.Min(this.BotOwner_0.BotsGroup.MembersCount, this.Int_0); i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Id != this.BotOwner_0.Id)
			{
				Vector3 vector = this.BotOwner_0.Position - botOwner.Position;
				if (vector.sqrMagnitude < this.Float_5)
				{
					Vector3 a;
					if (this.BotOwner_0.Memory.HaveEnemy)
					{
						Vector3 vector2 = GClass855.Rotate90(this.BotOwner_0.Memory.GoalEnemy.Direction, GClass855.SideTurn.left);
						if (Vector3.Dot(vector2, vector) > 0f)
						{
							vector2 = -vector2;
						}
						a = -GClass855.NormalizeFastSelf(vector2);
					}
					else
					{
						a = GClass855.NormalizeFastSelf(vector);
					}
					Vector3 position = this.BotOwner_0.Position + a * this.Float_4;
					this.BotOwner_0.Sprint(false, true);
					if (this.BotOwner_0.GoToPoint(position, false, 0.1f, true, false, true, true, false) == NavMeshPathStatus.PathComplete)
					{
						this.Float_3 = Time.time + 1.5f;
					}
				}
			}
		}
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0028DDEC File Offset: 0x0028BFEC
	public void method_1(GClass28 data)
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
		}
		if (this.BotOwner_0.BotLay.IsLay && this.Float_0 < Time.time)
		{
			this.BotOwner_0.BotLay.CheckGetUp();
		}
		if (this.Float_3 < Time.time)
		{
			this.BotOwner_0.StopMove();
		}
		Vector3 partToShoot = this.BotOwner_0.Memory.GoalEnemy.GetPartToShoot();
		this.BotOwner_0.ShootFromPlace.CheckTarget(partToShoot);
		if (this.CanLay && this.BotOwner_0.ShootFromPlace.CanShootLay)
		{
			if (this.BotOwner_0.BotLay.IsLay)
			{
				this.method_3(data);
				return;
			}
			if (this.BotOwner_0.BotsGroup.GroupLaying.CanLay() && this.BotOwner_0.BotLay.TryLay())
			{
				this.Float_0 = Time.time + 3f;
				this.method_3(data);
				return;
			}
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			if (!this.BotOwner_0.ShootFromPlace.CanShootLay && this.Float_0 < Time.time)
			{
				this.BotOwner_0.BotLay.GetUp(true);
			}
		}
		else if (this.BotOwner_0.Settings.FileSettings.Grenade.CAN_THROW_FROM_ANY_PLACE && this.Gclass274_0.UpdateTryThrow())
		{
			return;
		}
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 2f;
			if (this.BotOwner_0.ShootFromPlace.CanShootSit)
			{
				this.BotOwner_0.Mover.SetPose(0f);
			}
			else if (this.method_2())
			{
				this.BotOwner_0.Mover.SetPose(1f);
			}
		}
		BotUnderbarrelLauncherController underbarrelLauncherController = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController;
		if (underbarrelLauncherController.IsActive)
		{
			if (underbarrelLauncherController.NeedToReload())
			{
				underbarrelLauncherController.TryReload(null);
				return;
			}
		}
		else
		{
			if (underbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
			{
				underbarrelLauncherController.TryEnable(null);
			}
			if (!this.BotOwner_0.WeaponManager.HaveBullets)
			{
				this.BotOwner_0.WeaponManager.Reload.TryReload();
				return;
			}
		}
		this.method_3(data);
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x0028E05C File Offset: 0x0028C25C
	public bool method_2()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || !goalEnemy.CanShoot || !goalEnemy.IsVisible;
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0028E094 File Offset: 0x0028C294
	public void method_3(GClass28 data)
	{
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			this.Gclass178_0.UpdateNodeByBrain(data);
			return;
		}
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			this.Gclass178_0.UpdateNodeByBrain(data);
			return;
		}
		this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.CurrPosition + Vector3.up);
	}

	// Token: 0x04000819 RID: 2073
	public bool CanLay = true;

	// Token: 0x0400081A RID: 2074
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x0400081B RID: 2075
	[NonSerialized]
	public GClass274 Gclass274_0;

	// Token: 0x0400081C RID: 2076
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400081D RID: 2077
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400081E RID: 2078
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400081F RID: 2079
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000820 RID: 2080
	[NonSerialized]
	public float Float_4 = 0.7f;

	// Token: 0x04000821 RID: 2081
	[NonSerialized]
	public float Float_5 = 2.89f;

	// Token: 0x04000822 RID: 2082
	[NonSerialized]
	public int Int_0 = 6;
}
