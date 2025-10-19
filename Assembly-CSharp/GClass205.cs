using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000153 RID: 339
public class GClass205 : GClass200<GClass26>
{
	// Token: 0x060008B6 RID: 2230 RVA: 0x00289578 File Offset: 0x00287778
	public GClass205(BotOwner bot) : base(bot)
	{
		this.BifacialTransform_0 = this.BotOwner_0.Transform;
		this.BifacialTransform_1 = this.BotOwner_0.GetPlayer.PlayerBones.WeaponRoot;
		this.Gclass178_0 = this.GetAiming(bot);
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x002895D0 File Offset: 0x002877D0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		GClass205.Class116 @class = new GClass205.Class116();
		@class.gclass205_0 = this;
		base.method_0(true);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.SetPose(1f);
		@class.recalcTime = 0f;
		this.method_5();
		bool flag;
		Vector3 centerPos;
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
		{
			centerPos = (this.BifacialTransform_0.position + this.BotOwner_0.Memory.GoalEnemy.EnemyLastPosition) / 2f;
		}
		else
		{
			centerPos = this.BotOwner_0.Transform.position;
		}
		@class.withShoot = (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack) || this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect));
		CoverShootType coverShootType = @class.withShoot ? CoverShootType.shoot : CoverShootType.hide;
		CoverSearchType searchType = this.BotOwner_0.Tactic.SubTactic.SearchTypeAttackMoving(coverShootType);
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 2f;
			this.BotOwner_0.BotAttackManager.TryPointGetting(centerPos, coverShootType, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, searchType, this.BotOwner_0.CurrentEnemyTargetPosition(true), new Action<CustomNavigationPoint>(@class.method_0), new Action(GClass205.Class115.class115_0.method_0), true, false, true, null);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null) && !this.BotOwner_0.Memory.ComeToPoint())
		{
			this.BotOwner_0.BotAttackManager.UpdateNextTick();
		}
		this.BotOwner_0.Mover.SetPose(1f);
		this.BotOwner_0.WeaponManager.TryReloadWeaponOrUnderbarrelLauncher();
		if (!this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.Owner == this.BotOwner_0.Id)
		{
			if ((this.BotOwner_0.Position - this.BotOwner_0.Memory.CurCustomCoverPoint.Position).sqrMagnitude > 1f)
			{
				this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint);
			}
			else if (!this.BotOwner_0.Memory.ComeToPoint())
			{
				this.BotOwner_0.BotAttackManager.UpdateNextTick();
			}
		}
		this.AimingAndShoot(data);
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x0017B26A File Offset: 0x0017946A
	public virtual GClass178 GetAiming(BotOwner bot)
	{
		return new GClass183(bot);
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x002898A4 File Offset: 0x00287AA4
	public virtual void AimingAndShoot(GClass26 data)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.CanSwitchInFight(this.BotOwner_0))
			{
				this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryEnable(null);
			}
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
			return;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0017B272 File Offset: 0x00179472
	public void method_5()
	{
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		}
	}

	// Token: 0x0400079F RID: 1951
	public float DangerTime = 1.5f;

	// Token: 0x040007A0 RID: 1952
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x040007A1 RID: 1953
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x040007A2 RID: 1954
	[NonSerialized]
	public BifacialTransform BifacialTransform_1;

	// Token: 0x040007A3 RID: 1955
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007A4 RID: 1956
	[NonSerialized]
	public int Int_0;

	// Token: 0x040007A5 RID: 1957
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040007A6 RID: 1958
	[NonSerialized]
	public float Float_1;

	// Token: 0x040007A7 RID: 1959
	[NonSerialized]
	public float Float_2;

	// Token: 0x0200221E RID: 8734
	[CompilerGenerated]
	[Serializable]
	public class Class115
	{
		// Token: 0x06010D81 RID: 68993 RVA: 0x0022F207 File Offset: 0x0022D407
		public void method_0()
		{
		}

		// Token: 0x0400CFFF RID: 53247
		public static readonly GClass205.Class115 class115_0 = new GClass205.Class115();

		// Token: 0x0400D000 RID: 53248
		public static Action action_0;
	}

	// Token: 0x0200221F RID: 8735
	[CompilerGenerated]
	public class Class116
	{
		// Token: 0x06010D83 RID: 68995 RVA: 0x006445CC File Offset: 0x006427CC
		public void method_0(CustomNavigationPoint navigationPoint)
		{
			this.gclass205_0.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFight, true);
			this.recalcTime = Time.time;
			if (this.recalcTime - this.gclass205_0.Float_0 < 2f && this.gclass205_0.BotOwner_0.Memory.CurCustomCoverPoint != null)
			{
				if (!this.gclass205_0.BotOwner_0.Memory.CurCustomCoverPoint.CanIShootToEnemy && this.withShoot)
				{
					this.gclass205_0.Int_0 = this.gclass205_0.Int_0 + 1;
					if (this.gclass205_0.Int_0 > this.gclass205_0.BotOwner_0.Settings.FileSettings.Shoot.CAN_SHOOTS_TIME_TO_AMBUSH)
					{
						this.gclass205_0.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Ambush, true, 2f);
					}
				}
			}
			else
			{
				this.gclass205_0.Int_0 = 0;
			}
			this.gclass205_0.Float_0 = this.recalcTime;
			this.gclass205_0.BotOwner_0.Memory.SetCoverPoints(navigationPoint, "");
			this.gclass205_0.BotOwner_0.GoToPoint(navigationPoint);
		}

		// Token: 0x0400D001 RID: 53249
		public GClass205 gclass205_0;

		// Token: 0x0400D002 RID: 53250
		public float recalcTime;

		// Token: 0x0400D003 RID: 53251
		public bool withShoot;
	}
}
