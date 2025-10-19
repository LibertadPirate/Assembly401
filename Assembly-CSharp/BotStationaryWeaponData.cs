using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class BotStationaryWeaponData : GClass429
{
	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x060013D6 RID: 5078 RVA: 0x001830F0 File Offset: 0x001812F0
	// (set) Token: 0x060013D7 RID: 5079 RVA: 0x001830F8 File Offset: 0x001812F8
	public bool WantToTake { get; set; }

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x060013D8 RID: 5080 RVA: 0x00183101 File Offset: 0x00181301
	// (set) Token: 0x060013D9 RID: 5081 RVA: 0x00183109 File Offset: 0x00181309
	public bool Taken { get; set; }

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x060013DA RID: 5082 RVA: 0x00183112 File Offset: 0x00181312
	// (set) Token: 0x060013DB RID: 5083 RVA: 0x0018311A File Offset: 0x0018131A
	public bool CanLeave { get; set; }

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x060013DC RID: 5084 RVA: 0x00183123 File Offset: 0x00181323
	public bool HaveLink
	{
		get
		{
			return this.CurLink != null;
		}
	}

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x060013DD RID: 5085 RVA: 0x00183131 File Offset: 0x00181331
	// (set) Token: 0x060013DE RID: 5086 RVA: 0x00183139 File Offset: 0x00181339
	public StationaryWeaponLink CurLink { get; set; }

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x060013DF RID: 5087 RVA: 0x00183142 File Offset: 0x00181342
	// (set) Token: 0x060013E0 RID: 5088 RVA: 0x0018314A File Offset: 0x0018134A
	public bool IsInSpawnState { get; set; }

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x060013E1 RID: 5089 RVA: 0x00183153 File Offset: 0x00181353
	// (set) Token: 0x060013E2 RID: 5090 RVA: 0x0018315B File Offset: 0x0018135B
	public float LastDistToWeapon { get; set; }

	// Token: 0x14000036 RID: 54
	// (add) Token: 0x060013E3 RID: 5091 RVA: 0x002BA404 File Offset: 0x002B8604
	// (remove) Token: 0x060013E4 RID: 5092 RVA: 0x002BA43C File Offset: 0x002B863C
	public event Action<StationaryWeaponLink> OnLinkedWeaponChange;

	// Token: 0x060013E5 RID: 5093 RVA: 0x00183164 File Offset: 0x00181364
	public BotStationaryWeaponData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x002BA474 File Offset: 0x002B8674
	public void StartMove()
	{
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.runToStationary & lastDecision != null) && Time.time - this.SitTime > 1f)
		{
			this.DropCurWeapon(false, true);
		}
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x002BA4C4 File Offset: 0x002B86C4
	public StationaryWeaponLink CheckWantTakeStationary(float maxRadius, bool igoneEnemy = false, float delatAfterDeathPeriod = -1f, bool needStraightShoot = false)
	{
		if (this.CurStationaryWeapons == null || this.CurStationaryWeapons.Weapons == null)
		{
			return null;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_CAN_USE)
		{
			return null;
		}
		if (this.NextPosibleStartUseTime > Time.time)
		{
			return null;
		}
		if (this.CurLink != null && this.Taken && this.CurLink.IsFree(this.BotOwner_0.Id))
		{
			return this.CurLink;
		}
		if (this.CurLink != null)
		{
			bool flag;
			if ((flag = (this.IsEnemyAtSector(this.CurLink) && this.CurLink.HaveAmmo() && this.CurLink.Weapon.IsAvailable(this.BotOwner_0.Profile.Id))) && delatAfterDeathPeriod > 0f && !this.CurLink.CanTakeByPrevDeath(delatAfterDeathPeriod))
			{
				flag = false;
			}
			if (flag && needStraightShoot && this.method_1())
			{
				flag = false;
			}
			if (flag)
			{
				return this.CurLink;
			}
		}
		if (this.NextPosibleSearchTime > Time.time && Time.time - this.DropTime > 0.5f)
		{
			return null;
		}
		if (this.method_5())
		{
			return null;
		}
		if (igoneEnemy)
		{
			StationaryWeaponLink stationaryWeaponLink = this.CurStationaryWeapons.Weapons.FirstOrDefault<StationaryWeaponLink>();
			if (stationaryWeaponLink != null)
			{
				return stationaryWeaponLink;
			}
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return null;
		}
		this.NextPosibleSearchTime = Time.time + 3f;
		for (int i = 0; i < this.CurStationaryWeapons.Weapons.Length; i++)
		{
			StationaryWeaponLink stationaryWeaponLink2 = this.CurStationaryWeapons.Weapons[i];
			if (!(stationaryWeaponLink2.Weapon == null) && (stationaryWeaponLink2.Weapon.OperatorPosition - this.BotOwner_0.Position).magnitude <= maxRadius && !(stationaryWeaponLink2.CorePointInGame == null) && stationaryWeaponLink2.CorePointInGame.ConnectionGroupId == this.BotOwner_0.StartCorePoint.ConnectionGroupId)
			{
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy != null)
				{
					Vector3 rhs = this.BotOwner_0.Position - goalEnemy.CurrPosition;
					Vector3 lhs = this.BotOwner_0.Position - goalEnemy.CurrPosition;
					float y = 0f;
					float y2 = 0f;
					lhs.y = y;
					rhs.y = y2;
					if (Vector3.Dot(lhs, rhs) < 0f || !this.method_0(rhs.magnitude, stationaryWeaponLink2))
					{
						goto IL_2C6;
					}
				}
				if (stationaryWeaponLink2.IsFree(this.BotOwner_0.Id) && stationaryWeaponLink2.HaveAmmo() && (delatAfterDeathPeriod <= 0f || this.CurLink.CanTakeByPrevDeath(delatAfterDeathPeriod)) && (!needStraightShoot || goalEnemy == null || !this.method_1()) && (goalEnemy == null || this.IsEnemyAtSector(stationaryWeaponLink2)))
				{
					this.SetTargetStationary(stationaryWeaponLink2);
					return stationaryWeaponLink2;
				}
			}
			IL_2C6:;
		}
		return null;
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x002BA7BC File Offset: 0x002B89BC
	public bool method_0(float magnitude, StationaryWeaponLink stationary)
	{
		if (stationary.IsGrenade())
		{
			return magnitude > this.BotOwner_0.Settings.FileSettings.Shoot.STATIONARY_GRENADE_MIN_DIST_TO_TAKE;
		}
		return (double)magnitude > this.BotOwner_0.Settings.FileSettings.Shoot.STATIONARY_SIMPLE_MIN_DIST_TO_TAKE;
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x002BA810 File Offset: 0x002B8A10
	public bool method_1()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && !GClass369.CanShoot(this.CurLink.Weapon.WeaponTransform.position, this.BotOwner_0.Memory.GoalEnemy);
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x002BA860 File Offset: 0x002B8A60
	public bool TryFindClosests(Vector3 pos, bool withSetTarget, out StationaryWeaponLink closest)
	{
		if (this.CurStationaryWeapons == null)
		{
			if (this.BotOwner_0 == null || this.BotOwner_0.BotsGroup == null || this.BotOwner_0.BotsGroup.BotGame.BotsController.StationaryWeapons == null)
			{
				closest = null;
				return false;
			}
			this.CurStationaryWeapons = this.BotOwner_0.BotsGroup.BotGame.BotsController.StationaryWeapons;
		}
		float num = float.MaxValue;
		int lastConnectionId = this.BotOwner_0.VoxelesPersonalData.GetLastConnectionId();
		closest = null;
		for (int i = 0; i < this.CurStationaryWeapons.Weapons.Length; i++)
		{
			StationaryWeaponLink stationaryWeaponLink = this.CurStationaryWeapons.Weapons[i];
			if (!(stationaryWeaponLink == null) && !(stationaryWeaponLink.Weapon == null) && stationaryWeaponLink.HaveAmmo() && stationaryWeaponLink.IsFree(this.BotOwner_0.Id) && stationaryWeaponLink.CorePointInGame.ConnectionGroupId == lastConnectionId)
			{
				float sqrMagnitude = (stationaryWeaponLink.Weapon.OperatorPosition - this.BotOwner_0.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					closest = stationaryWeaponLink;
				}
			}
		}
		if (closest != null && num < 22500f)
		{
			if (withSetTarget)
			{
				this.SetTargetStationary(closest);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x002BA9B8 File Offset: 0x002B8BB8
	public bool IsEnemyAtSector(StationaryWeaponLink stationary)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		float num = this.CurDistToLeave();
		return (num <= 0f || goalEnemy.Distance >= num) && this.IsEnemyAtSector(stationary, goalEnemy.CurrPosition);
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x002BAA04 File Offset: 0x002B8C04
	public bool IsEnemyAtSector(StationaryWeaponLink stationary, Vector3 pos)
	{
		Vector3 operatorPosition = stationary.Weapon.OperatorPosition;
		Vector3 v = pos - operatorPosition;
		v.y = 0f;
		return GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(v), stationary.InitialDir, stationary.CosAngleBase);
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x00183178 File Offset: 0x00181378
	public void SetTargetStationary(StationaryWeaponLink link)
	{
		this.method_2(link);
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x002BAA48 File Offset: 0x002B8C48
	public void DropCurWeapon(bool withDelay, bool withLeavingAsPlayer = true)
	{
		if (this.BotOwner_0.GetPlayer.InventoryController.IsInventoryBlocked())
		{
			return;
		}
		if (!this.Taken || !this.CanLeave)
		{
			return;
		}
		if (this.CurLink == null)
		{
			this.WantToTake = false;
			this.Taken = false;
			return;
		}
		this.SpottedTimes = 0;
		if (withDelay)
		{
			this.NextPosibleStartUseTime = Time.time + 15f;
		}
		if (this.CurLink.Weapon.IsOperator(this.BotOwner_0.Profile.Id) && withLeavingAsPlayer)
		{
			this.BotOwner_0.GetPlayer.OperateStationaryWeapon(this.CurLink.Weapon, StationaryPacketStruct.EStationaryCommand.Leave);
		}
		this.WantToTake = false;
		this.Taken = false;
		this.method_2(null);
		this.DropTime = Time.time;
		this.NextPosibleSearchTime = Time.time + 15f;
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x002BAB30 File Offset: 0x002B8D30
	public void method_2(StationaryWeaponLink link)
	{
		if (this.CurLink == link)
		{
			return;
		}
		if (link == null)
		{
			this.BotOwner_0.Mover.AllowTeleport();
		}
		if (this.CurLink != null)
		{
			this.CurLink.ClearOwner();
			this.CurLink = link;
		}
		else
		{
			this.WantToTake = true;
			this.CurLink = link;
			this.CurLink.SetOwner(this.BotOwner_0);
		}
		Action<StationaryWeaponLink> onLinkedWeaponChange = this.OnLinkedWeaponChange;
		if (onLinkedWeaponChange == null)
		{
			return;
		}
		onLinkedWeaponChange(this.CurLink);
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x002BABBC File Offset: 0x002B8DBC
	public void Activate()
	{
		this.CurStationaryWeapons = this.BotOwner_0.BotsGroup.BotGame.BotsController.StationaryWeapons;
		this.BotOwner_0.GetPlayer.MovementContext.OnHandsControllerChanged += this.method_3;
		this.CosToLeave = Mathf.Cos(this.BotOwner_0.Settings.FileSettings.Aiming.STATIONARY_LEAVE_HALF_DEGREE * 0.017453292f);
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x002BAC38 File Offset: 0x002B8E38
	public void Take()
	{
		if (!this.BotOwner_0.GetPlayer.HandsController.CanRemove())
		{
			return;
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.BotOwner_0.BotLay.GetUp(false);
			return;
		}
		this.CanLeave = false;
		this.BotOwner_0.GetPlayer.OperateStationaryWeapon(this.CurLink.Weapon, StationaryPacketStruct.EStationaryCommand.Occupy);
		this.Taken = true;
		this.SitTime = Time.time;
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x002BACB8 File Offset: 0x002B8EB8
	public BotLogicDecision? GetCurrentDecision()
	{
		if (!this.IsClose())
		{
			return new BotLogicDecision?(BotLogicDecision.runToStationary);
		}
		if (this.CurLink == null)
		{
			return null;
		}
		if (!this.CurLink.HaveAmmo())
		{
			return null;
		}
		if (this.IsEnemyAtSector(this.CurLink) && this.CurLink.Weapon.IsAvailable(this.BotOwner_0.Profile.Id))
		{
			return new BotLogicDecision?(BotLogicDecision.shootFromStationary);
		}
		return null;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x002BAD48 File Offset: 0x002B8F48
	public bool IsClose()
	{
		if (this.CurLink == null)
		{
			return false;
		}
		if (this.CurLink.BadLoad)
		{
			return false;
		}
		Vector3 vector = this.CurLink.Weapon.OperatorPosition - this.BotOwner_0.Position;
		this.LastDistToWeapon = vector.magnitude;
		if (Mathf.Abs(vector.y) > this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION)
		{
			return false;
		}
		if (this.LastDistToWeapon > 0.8f)
		{
			return false;
		}
		this.ComeCloseTime = Time.time;
		return true;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00183181 File Offset: 0x00181381
	public void Spotted()
	{
		this.SpottedTimes++;
		this.LastSpottedTime = Time.time;
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0018319C File Offset: 0x0018139C
	public bool CheckEndShootFromStationary()
	{
		return this.CurLink == null || !this.CurLink.HaveAmmo() || (!this.IsEnemyAtSector(this.CurLink) && this.method_5());
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x001831D8 File Offset: 0x001813D8
	public bool CheckAmmonProcess()
	{
		return this.CurLink.HaveAmmo();
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x001831EA File Offset: 0x001813EA
	public bool CheckIsCloseToTarget()
	{
		return this.IsClose();
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x001831F2 File Offset: 0x001813F2
	public float DeltaSitTime()
	{
		return Time.time - this.SitTime;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x00183200 File Offset: 0x00181400
	public bool CheckeEnemyOutOfSector(EnemyInfo enemy)
	{
		return this.CurLink == null || enemy == null || !GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(enemy.Direction), this.CurLink.InitialDir, this.CosToLeave);
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0018323D File Offset: 0x0018143D
	public bool IsPointAtSector(Vector3 point)
	{
		return GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(point - this.BotOwner_0.Position), this.CurLink.InitialDir, this.CosToLeave);
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x0018326B File Offset: 0x0018146B
	public bool LeaveCauseNoAmmo()
	{
		return this.CurLink == null || !this.CurLink.HaveAmmo();
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0018328D File Offset: 0x0018148D
	public string GetAmmoInfo()
	{
		if (this.CurLink == null)
		{
			return "Cur link is null";
		}
		return this.CurLink.AmmoInfo();
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x002BADE8 File Offset: 0x002B8FE8
	public bool ShallEndShootFromCurrent()
	{
		if (this.BotOwner_0.Settings.FileSettings.Cover.CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY && this.ShallEndShootFromCover < Time.time)
		{
			this.ShallEndShootFromCover = Time.time + this.BotOwner_0.Settings.FileSettings.Cover.CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_DELTA;
			if (this.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_RADIUS, false, -1f, false) != null)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x002BAE9C File Offset: 0x002B909C
	public float CurDistToLeave()
	{
		if (this.CurLink == null)
		{
			return -1f;
		}
		if (this.CurLink.Weapon.Animation == StationaryWeapon.EStationaryAnimationType.AGS_17)
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.AGS_17_DIST_TO_LEAVE;
		}
		return -1f;
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x002BAEF0 File Offset: 0x002B90F0
	public void method_3(Player.AbstractHandsController arg1, Player.AbstractHandsController arg2)
	{
		BotStationaryWeaponData.Class200 @class = new BotStationaryWeaponData.Class200();
		@class.botStationaryWeaponData_0 = this;
		if (arg2 != null)
		{
			@class.fireArms = (this.BotOwner_0.GetPlayer.HandsController as Player.FirearmController);
			if (@class.fireArms != null)
			{
				if (@class.fireArms.IsInSpawnOperation())
				{
					this.IsInSpawnState = true;
					@class.fireArms.OnReadyToOperate += @class.method_0;
					return;
				}
				this.method_4(@class.fireArms);
			}
		}
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x002BAF74 File Offset: 0x002B9174
	public void method_4(Player.FirearmController fireArms)
	{
		if (this.BotOwner_0.WeaponManager.Stationary == null)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink != null && fireArms.Item == this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.Item)
		{
			this.BotOwner_0.WeaponManager.StationaryTaken(fireArms, this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon);
			this.CanLeave = true;
			return;
		}
		this.BotOwner_0.WeaponManager.CheckCurMainWeapon();
		this.DropCurWeapon(false, true);
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x001832AE File Offset: 0x001814AE
	public bool method_5()
	{
		return this.SpottedTimes > this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_SPOTTED_TIMES_TO_LEAVE && Time.time - this.LastSpottedTime < 1f;
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x002BB028 File Offset: 0x002B9228
	public void Dispose()
	{
		this.DropCurWeapon(false, false);
		if (this.CurLink != null && this.CurLink.CurOwnerId == this.BotOwner_0.Id)
		{
			this.CurLink.ClearOwner();
		}
		this.BotOwner_0.GetPlayer.MovementContext.OnHandsControllerChanged -= this.method_3;
	}

	// Token: 0x04000F42 RID: 3906
	[NonSerialized]
	public const float MAX_STATIONARY_SDIST = 22500f;

	// Token: 0x04000F43 RID: 3907
	[NonSerialized]
	public const float AFTER_DROP_SEARCH_DELAY = 15f;

	// Token: 0x04000F44 RID: 3908
	[NonSerialized]
	public const float SIMPLE_SEARCH_DELAY = 3f;

	// Token: 0x04000F45 RID: 3909
	[NonSerialized]
	public AIStationaryController CurStationaryWeapons;

	// Token: 0x04000F46 RID: 3910
	[NonSerialized]
	public GClass641.IBotTimer StationaryBlockVisionTimer;

	// Token: 0x04000F47 RID: 3911
	[NonSerialized]
	public float LastSpottedTime = -9999f;

	// Token: 0x04000F48 RID: 3912
	[NonSerialized]
	public float NextPosibleSearchTime;

	// Token: 0x04000F49 RID: 3913
	[NonSerialized]
	public float NextPosibleStartUseTime;

	// Token: 0x04000F4A RID: 3914
	[NonSerialized]
	public float SitTime;

	// Token: 0x04000F4B RID: 3915
	[NonSerialized]
	public float ComeCloseTime;

	// Token: 0x04000F4C RID: 3916
	[NonSerialized]
	public float ShallEndShootFromCover;

	// Token: 0x04000F4D RID: 3917
	[NonSerialized]
	public float CosToLeave;

	// Token: 0x04000F4E RID: 3918
	[NonSerialized]
	public int SpottedTimes;

	// Token: 0x04000F4F RID: 3919
	[NonSerialized]
	public float DropTime;

	// Token: 0x02002282 RID: 8834
	[CompilerGenerated]
	public class Class200
	{
		// Token: 0x06010E6F RID: 69231 RVA: 0x0022FE40 File Offset: 0x0022E040
		public void method_0(Player.FirearmController controller)
		{
			this.botStationaryWeaponData_0.method_4(controller);
			this.botStationaryWeaponData_0.IsInSpawnState = false;
			this.fireArms.OnReadyToOperate -= this.method_0;
		}

		// Token: 0x0400D0F1 RID: 53489
		public BotStationaryWeaponData botStationaryWeaponData_0;

		// Token: 0x0400D0F2 RID: 53490
		public Player.FirearmController fireArms;
	}
}
