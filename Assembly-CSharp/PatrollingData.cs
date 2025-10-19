using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000421 RID: 1057
public class PatrollingData : GClass429
{
	// Token: 0x0600224F RID: 8783 RVA: 0x00300E90 File Offset: 0x002FF090
	public static PatrolPointChooserBasic GetPointChooser(BotOwner bot, PatrolMode mode, IGetProfileData data = null)
	{
		if (data != null && data.ShallChooseByData())
		{
			return new GClass560(bot, data);
		}
		switch (mode)
		{
		case PatrolMode.bossRoundProtect:
		case PatrolMode.bossCoverScouts:
			return new GClass557(bot);
		case PatrolMode.bossRoundProtectWithStay:
			break;
		case PatrolMode.follower:
			return new GClass561(bot);
		default:
			if (mode == PatrolMode.groupMoving)
			{
				return new GClass562(bot);
			}
			break;
		}
		return new PatrolPointChooserBasic(bot);
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x06002250 RID: 8784 RVA: 0x0018DA4C File Offset: 0x0018BC4C
	public PatrolLootPointsData LootData
	{
		get
		{
			return this.LootData_1;
		}
	}

	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x06002251 RID: 8785 RVA: 0x0018DA54 File Offset: 0x0018BC54
	public PatrolExfiltrationPointsData ExfiltrationData
	{
		get
		{
			return this.ExfiltrationData_1;
		}
	}

	// Token: 0x14000041 RID: 65
	// (add) Token: 0x06002252 RID: 8786 RVA: 0x00300EE8 File Offset: 0x002FF0E8
	// (remove) Token: 0x06002253 RID: 8787 RVA: 0x00300F20 File Offset: 0x002FF120
	public event Action<PatrolPointContainer> OnPatrolPointCome;

	// Token: 0x14000042 RID: 66
	// (add) Token: 0x06002254 RID: 8788 RVA: 0x00300F58 File Offset: 0x002FF158
	// (remove) Token: 0x06002255 RID: 8789 RVA: 0x00300F90 File Offset: 0x002FF190
	public event Action<PatrolStatus> OnStatusChanged;

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x06002256 RID: 8790 RVA: 0x0018DA5C File Offset: 0x0018BC5C
	// (set) Token: 0x06002257 RID: 8791 RVA: 0x00300FC8 File Offset: 0x002FF1C8
	public PatrolStatus Status
	{
		get
		{
			return this.Status_1;
		}
		set
		{
			if (value == PatrolStatus.pause)
			{
				if (this.Status_1 == PatrolStatus.pause)
				{
					return;
				}
				this.BotOwner_0.StopMove();
				this.PrevStatus = this.Status_1;
			}
			if (value == PatrolStatus.stay)
			{
				if (this.Status_1 != PatrolStatus.stay)
				{
					this.ComeTime = Time.time;
				}
				this.PatrolLook.SetComeToPoint();
			}
			Action<PatrolStatus> onStatusChanged = this.OnStatusChanged;
			if (onStatusChanged != null)
			{
				onStatusChanged(value);
			}
			this.Status_1 = value;
		}
	}

	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x06002258 RID: 8792 RVA: 0x0018DA64 File Offset: 0x0018BC64
	public float SpeedPatrol { get; }

	// Token: 0x170005A6 RID: 1446
	// (get) Token: 0x06002259 RID: 8793 RVA: 0x0018DA6C File Offset: 0x0018BC6C
	// (set) Token: 0x0600225A RID: 8794 RVA: 0x0018DA74 File Offset: 0x0018BC74
	public bool IsActivated { get; set; }

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x0600225B RID: 8795 RVA: 0x0018DA7D File Offset: 0x0018BC7D
	public PatrolPointContainer CurPatrolPoint
	{
		get
		{
			return this.PointControl.PatrolPoint;
		}
	}

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x0600225C RID: 8796 RVA: 0x0018DA8A File Offset: 0x0018BC8A
	public PatrolWay Way
	{
		get
		{
			return this.PointControl.Way;
		}
	}

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x0600225D RID: 8797 RVA: 0x0018DA97 File Offset: 0x0018BC97
	// (set) Token: 0x0600225E RID: 8798 RVA: 0x0018DA9F File Offset: 0x0018BC9F
	public Vector3 CurTargetPoint { get; set; }

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x0600225F RID: 8799 RVA: 0x0018DAA8 File Offset: 0x0018BCA8
	// (set) Token: 0x06002260 RID: 8800 RVA: 0x0018DAB0 File Offset: 0x0018BCB0
	public PatrolPointChooserBasic PointChooser { get; set; }

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x06002261 RID: 8801 RVA: 0x0018DAB9 File Offset: 0x0018BCB9
	// (set) Token: 0x06002262 RID: 8802 RVA: 0x0018DAC1 File Offset: 0x0018BCC1
	public float ComeToPointTime { get; set; }

	// Token: 0x06002263 RID: 8803 RVA: 0x00301038 File Offset: 0x002FF238
	public PatrollingData(BotOwner owner) : base(owner)
	{
		this.MoveByReservWay = new GClass515(owner);
		this.SpeedPatrol = GClass856.Random(0.6f, 0.7f);
		this.BotOwner_0 = owner;
		this.PatrolPathControl = new GClass509(owner);
		this.PointControl = new GClass504(owner);
		this.PointControl.SetPointSetter(new Action<PatrolPointContainer, int>(this.PointSetted));
		this.PointControl.SetWayChanged(new Action(this.method_2));
		this.LootData_1 = new PatrolLootPointsData(owner);
		this.ExfiltrationData_1 = new PatrolExfiltrationPointsData(owner);
		this.BotObserveData = this.BotOwner_0.Memory.botObserveData;
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x003010F8 File Offset: 0x002FF2F8
	public void Activate()
	{
		if (!this.IsActivated)
		{
			PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.simple, this.BotOwner_0.SpawnProfileData);
			this.SetMode(PatrolMode.simple, pointChooser);
		}
		this.BotOwner_0.Memory.OnPeaceChange += this.method_1;
		this.PatrolPathControl.Activate();
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x00301154 File Offset: 0x002FF354
	public void Unpause()
	{
		if (this.Status == PatrolStatus.pause)
		{
			this.Status = this.PrevStatus;
			if (this.Status == PatrolStatus.go)
			{
				this.BotOwner_0.GoToPoint(this.PointControl.PatrolPoint.Position, true, -1f, false, true, true, false, false);
			}
		}
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x003011A8 File Offset: 0x002FF3A8
	public void SetMode(PatrolMode mode, PatrolPointChooserBasic pointChooser)
	{
		this.IsActivated = true;
		this.PointChooser = pointChooser;
		switch (mode)
		{
		case PatrolMode.bossRoundProtect:
			this.PatrolMove = new GClass514(this.BotOwner_0, this, PatrolFollowerType.CloseCoverWide);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.bossRoundProtectWithStay:
			this.PatrolMove = new GClass514(this.BotOwner_0, this, PatrolFollowerType.CloseCoverWithStop);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.bossCoverScouts:
			this.PatrolMove = new GClass511(this.BotOwner_0, this);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.follower:
			this.PatrolMove = new GClass510(this.BotOwner_0, this);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.simple:
			this.PatrolMove = new GClass510(this.BotOwner_0, this);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.bossStayAtPlaces:
		{
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			IBossLogic bossLogic = this.BotOwner_0.Boss.BossLogic as IBossLogic;
			if (bossLogic == null)
			{
				Debug.LogError("wrong logic of boss IPatrolMoveBossStayAtPlace");
				this.PatrolMove = new GClass510(this.BotOwner_0, this);
				return;
			}
			this.PatrolMove = new GClass513(this.BotOwner_0, this, bossLogic);
			break;
		}
		case PatrolMode.byNameAndStay:
			this.PatrolMove = new GClass512(this.BotOwner_0, this);
			this.PatrolLook = new GClass508(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.bossRoundProtectAndStay:
			this.PatrolMove = new GClass514(this.BotOwner_0, this, PatrolFollowerType.CloseCover);
			this.PatrolLook = new GClass506(this.BotOwner_0, this, this.BotObserveData);
			break;
		case PatrolMode.groupMoving:
			this.PatrolMove = new GClass510(this.BotOwner_0, this);
			this.PatrolLook = new GClass507(this.BotOwner_0, this, this.BotObserveData);
			break;
		default:
			Debug.LogError("wrong set patrol mode " + mode.ToString());
			break;
		}
		this.PointChooser.ChooseStartWay();
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x003013F0 File Offset: 0x002FF5F0
	public void ManualUpdate(bool canLookAround)
	{
		if (this.Status == PatrolStatus.stay)
		{
			this.method_3();
			if (this.CurPatrolPoint != null && this.CurPatrolPoint.TargetPoint.PatrolWay != null)
			{
				switch (this.CurPatrolPoint.TargetPoint.PatrolWay.PatrolType)
				{
				case PatrolType.patrolling:
					this.PatrolLook.Update();
					this.TryToTalk(true);
					return;
				case PatrolType.reserved:
					this.method_5();
					this.TryToTalk(false);
					this.ReserveGoNextPoint();
					return;
				case PatrolType.boss:
					this.PatrolLook.Update();
					this.method_4();
					return;
				default:
					return;
				}
			}
		}
		else
		{
			this.PatrolPathControl.ManualUpdate();
			this.UpdateObserveWay();
			this.TryToTalk(true);
		}
	}

	// Token: 0x06002268 RID: 8808 RVA: 0x003014AC File Offset: 0x002FF6AC
	public void ReserveGoNextPoint()
	{
		this.TryToTalk(true);
		if (this.Status_1 == PatrolStatus.stay && Time.time - this.ComeTime > this.BotOwner_0.Settings.FileSettings.Patrol.GO_TO_NEXT_POINT_DELTA_RESERV_WAY && Time.time - this.ReservChoosedTime > this.BotOwner_0.Settings.FileSettings.Patrol.GO_TO_NEXT_POINT_DELTA_RESERV_WAY)
		{
			this.PointChooser.FindNextPoint(true, false, -1, false, null);
			this.ReservChoosedTime = Time.time;
		}
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x0018DACA File Offset: 0x0018BCCA
	public void MoveUpdate()
	{
		GInterface10 patrolMove = this.PatrolMove;
		if (patrolMove == null)
		{
			return;
		}
		patrolMove.Update();
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x00301538 File Offset: 0x002FF738
	public void StopAndLookToPoint(Vector3 sPoint)
	{
		Vector3 vectorToLook = sPoint - this.BotOwner_0.Transform.position;
		this.BotObserveData.SetVectorToLook(vectorToLook);
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x0018DADC File Offset: 0x0018BCDC
	public void UpdateObserveWay()
	{
		this.BotObserveData.Update();
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x00301568 File Offset: 0x002FF768
	public void ComeToPoint()
	{
		if (this.Status == PatrolStatus.go)
		{
			this.ComeToPointTime = Time.time;
		}
		if (this.CurPatrolPoint == null || this.CurPatrolPoint.TargetPoint == null)
		{
			this.PointChooser.NextPointDecision(new Action(this.method_6));
			return;
		}
		Action<PatrolPointContainer> onPatrolPointCome = this.OnPatrolPointCome;
		if (onPatrolPointCome != null)
		{
			onPatrolPointCome(this.CurPatrolPoint);
		}
		this.PatrolPathControl.ComeToPoint(this.CurPatrolPoint);
		if (this.PointControl.Way.PatrolType == PatrolType.reserved)
		{
			if (this.CurPatrolPoint.TargetPoint.ActionData != null)
			{
				this.CurPatrolPoint.TargetPoint.ActionData.ComeTo(this.BotOwner_0);
			}
			this.Status = PatrolStatus.stay;
			return;
		}
		if (this.Status == PatrolStatus.stay)
		{
			return;
		}
		PatrolPointType patrolPointType = this.CurPatrolPoint.TargetPoint.PatrolPointType;
		if (patrolPointType != PatrolPointType.checkPoint && patrolPointType == PatrolPointType.stayPoint)
		{
			if (this.Status == PatrolStatus.go)
			{
				if (this.NeedUpdateNextPoint)
				{
					this.PointChooser.NextPointDecision(new Action(this.method_7));
					this.NeedUpdateNextPoint = false;
					return;
				}
				this.Status = PatrolStatus.stay;
				this.PatrolLook.SetDefault(true);
				return;
			}
		}
		else
		{
			this.PointChooser.NextPointDecision(new Action(this.method_8));
		}
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x003016B4 File Offset: 0x002FF8B4
	public void GoToPoint()
	{
		if (this.Status != PatrolStatus.pause && !BotRun.CalcPathToMoveZigZagAndGo(this.CurTargetPoint, this.BotOwner_0, EZigZAgType.percentOffset))
		{
			this.BotOwner_0.GoToPoint(this.CurTargetPoint, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x0018DAE9 File Offset: 0x0018BCE9
	public void Disable()
	{
		PatrolPointChooserBasic pointChooser = this.PointChooser;
		if (pointChooser == null)
		{
			return;
		}
		pointChooser.Disable();
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x0018DAFB File Offset: 0x0018BCFB
	public void FindNextPoint(bool withSetting, bool withoutNext, GDelegate4 pointFilter = null)
	{
		this.PointChooser.FindNextPoint(withSetting, withoutNext, -1, true, pointFilter);
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x0018DB0E File Offset: 0x0018BD0E
	public void Pause()
	{
		this.Status = PatrolStatus.pause;
	}

	// Token: 0x06002271 RID: 8817 RVA: 0x003016FC File Offset: 0x002FF8FC
	public void DrawGizomsSelectedFromBot()
	{
		this.PatrolMove.DrawGizmosSelected();
		if (this.PointControl.PatrolPoint != null)
		{
			Gizmos.color = Color.yellow;
			Vector3 position = this.PointControl.PatrolPoint.Position;
			Gizmos.DrawWireCube(position, Vector3.one * 0.3f);
			Gizmos.DrawWireCube(position + Vector3.up * 0.5f, Vector3.one * 0.3f);
		}
		switch (this.Status_1)
		{
		case PatrolStatus.go:
			Gizmos.color = Color.green;
			break;
		case PatrolStatus.pause:
			Gizmos.color = Color.gray;
			break;
		case PatrolStatus.stay:
			Gizmos.color = Color.blue;
			break;
		}
		Gizmos.DrawWireCube(this.BotOwner_0.Position + Vector3.up * 2.4f, Vector3.one * 0.2f);
		foreach (GClass585 gclass in this.SuspetionPlaces)
		{
			if (gclass.IsAlive())
			{
				Gizmos.color = Color.white;
				Gizmos.DrawSphere(gclass.Point, 0.1f);
			}
		}
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x0018DB17 File Offset: 0x0018BD17
	public void SetTargetMoveSpeed()
	{
		this.BotOwner_0.SetTargetMoveSpeed(this.SpeedPatrol);
	}

	// Token: 0x06002273 RID: 8819 RVA: 0x0018DB2A File Offset: 0x0018BD2A
	public void RefreshStatus()
	{
		this.Status = PatrolStatus.go;
	}

	// Token: 0x06002274 RID: 8820 RVA: 0x0030184C File Offset: 0x002FFA4C
	public void PointSetted(PatrolPointContainer point, int index)
	{
		if (this.Status == PatrolStatus.pause)
		{
			return;
		}
		if (this.PointChooser == null)
		{
			this.PointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.simple, null);
		}
		Vector3 direction = this.PointControl.PatrolPoint.Position - this.BotOwner_0.Transform.position;
		this.BotObserveData.SetVector(direction, 15f);
		this.CurTargetPoint = this.PointControl.PatrolPoint.Position;
		NavMeshPathStatus navMeshPathStatus = this.PatrolPathControl.GoToPoint(this.PointControl.PatrolPoint);
		if (this.PointChooser.WasCutted)
		{
			if (navMeshPathStatus == NavMeshPathStatus.PathComplete)
			{
				this.CurTargetPoint = this.method_0();
				this.BotOwner_0.GoToPoint(this.CurTargetPoint, true, -1f, false, true, true, false, false);
				this.Status = PatrolStatus.go;
			}
		}
		else
		{
			this.Status = PatrolStatus.go;
		}
		IProductionUpdate patrolLook = this.PatrolLook;
		if (patrolLook == null)
		{
			return;
		}
		patrolLook.SetDefault(false);
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x0018DB33 File Offset: 0x0018BD33
	public Vector3 method_0()
	{
		return this.BotOwner_0.Mover.LastTargetPoint(this.PointChooser.PathDistCoef);
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x0018DB50 File Offset: 0x0018BD50
	public void method_1(bool obj)
	{
		if (obj)
		{
			this.Status = PatrolStatus.go;
		}
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x0018DB5C File Offset: 0x0018BD5C
	public void method_2()
	{
		this._lastFriend = null;
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x0030193C File Offset: 0x002FFB3C
	public void method_3()
	{
		if (this.RecheckPeriod > Time.time)
		{
			return;
		}
		this.RecheckPeriod = Time.time + 5f;
		float num;
		if (GClass510.IsCome(this.BotOwner_0, new Vector3?(this.BotOwner_0.PatrollingData.CurPatrolPoint.Position), false, out num))
		{
			return;
		}
		this.Status = PatrolStatus.go;
		this.NeedUpdateNextPoint = true;
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x003019A4 File Offset: 0x002FFBA4
	public void method_4()
	{
		if (this.Status_1 == PatrolStatus.stay && Time.time - this.ComeTime > this.BotOwner_0.Settings.FileSettings.Patrol.GO_TO_NEXT_POINT_DELTA)
		{
			this.PointChooser.FindNextPoint(true, false, -1, false, null);
		}
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x003019F4 File Offset: 0x002FFBF4
	public void TryToTalk(bool bigDelay)
	{
		if (this.NextTalk < Time.time)
		{
			float value;
			if (bigDelay)
			{
				value = this.BotOwner_0.Settings.FileSettings.Patrol.TALK_DELAY_BIG;
			}
			else
			{
				value = ((this._lastFriend == null) ? this.BotOwner_0.Settings.FileSettings.Patrol.TALK_DELAY_BIG : this.BotOwner_0.Settings.FileSettings.Patrol.TALK_DELAY);
			}
			this.NextTalk = Time.time + GClass856.GreateRandom(Mathf.Clamp(value, this.BotOwner_0.Settings.FileSettings.Patrol.MIN_TALK_DELAY, 100f));
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnMutter, true);
		}
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x00301AC0 File Offset: 0x002FFCC0
	public void method_5()
	{
		if (this.NextFriendSearch < Time.time)
		{
			float num;
			BotOwner closestFriend = this.BotOwner_0.Covers.GetClosestFriend(out num);
			if (closestFriend == null)
			{
				this._lastFriend = null;
			}
			else if (num < this.BotOwner_0.Settings.FileSettings.Patrol.MIN_DIST_TO_CLOSE_TALK_SQR)
			{
				this._lastFriend = closestFriend;
			}
			else
			{
				this._lastFriend = null;
			}
			this.NextFriendSearch = Time.time + this.BotOwner_0.Settings.FileSettings.Patrol.FRIEND_SEARCH_SEC;
		}
		if (this._lastFriend != null)
		{
			Vector3 dir = this._lastFriend.Transform.position - this.BotOwner_0.Transform.position;
			this.BotOwner_0.Steering.LookToDirection(dir, 90f);
		}
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x00301B9C File Offset: 0x002FFD9C
	public void Dispose()
	{
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnPeaceChange -= this.method_1;
		}
		GClass509 patrolPathControl = this.PatrolPathControl;
		if (patrolPathControl != null)
		{
			patrolPathControl.Dispose();
		}
		GClass504 pointControl = this.PointControl;
		if (pointControl != null)
		{
			pointControl.Dispose();
		}
		GInterface10 patrolMove = this.PatrolMove;
		if (patrolMove != null)
		{
			patrolMove.Dispose();
		}
		PatrolPointChooserBasic pointChooser = this.PointChooser;
		if (pointChooser != null)
		{
			pointChooser.Dispose();
		}
		this.OnStatusChanged = null;
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x0018DB65 File Offset: 0x0018BD65
	[CompilerGenerated]
	public void method_6()
	{
		this.Status = PatrolStatus.stay;
		this.PatrolLook.SetDefault(false);
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x0018DB7A File Offset: 0x0018BD7A
	[CompilerGenerated]
	public void method_7()
	{
		this.Status = PatrolStatus.stay;
		this.PatrolLook.SetDefault(false);
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x0018DB8F File Offset: 0x0018BD8F
	[CompilerGenerated]
	public void method_8()
	{
		this.Status = PatrolStatus.stay;
		this.PatrolLook.SetDefault(false);
	}

	// Token: 0x04001870 RID: 6256
	public GClass504 PointControl;

	// Token: 0x04001871 RID: 6257
	public GClass509 PatrolPathControl;

	// Token: 0x04001872 RID: 6258
	public GClass515 MoveByReservWay;

	// Token: 0x04001873 RID: 6259
	public BotOwner _lastFriend;

	// Token: 0x04001874 RID: 6260
	[NonSerialized]
	public float NextFriendSearch;

	// Token: 0x04001875 RID: 6261
	[NonSerialized]
	public float NextTalk;

	// Token: 0x04001876 RID: 6262
	[NonSerialized]
	public float NextTimeCanRecalc;

	// Token: 0x04001877 RID: 6263
	[NonSerialized]
	public PatrolStatus Status_1;

	// Token: 0x04001878 RID: 6264
	[NonSerialized]
	public PatrolStatus PrevStatus;

	// Token: 0x04001879 RID: 6265
	[NonSerialized]
	public float ComeTime;

	// Token: 0x0400187A RID: 6266
	[NonSerialized]
	public float ReservChoosedTime;

	// Token: 0x0400187B RID: 6267
	[NonSerialized]
	public bool NeedUpdateNextPoint;

	// Token: 0x0400187C RID: 6268
	[NonSerialized]
	public PatrolLootPointsData LootData_1;

	// Token: 0x0400187D RID: 6269
	[NonSerialized]
	public PatrolExfiltrationPointsData ExfiltrationData_1;

	// Token: 0x0400187E RID: 6270
	[NonSerialized]
	public GInterface10 PatrolMove;

	// Token: 0x0400187F RID: 6271
	[NonSerialized]
	public IProductionUpdate PatrolLook;

	// Token: 0x04001880 RID: 6272
	[NonSerialized]
	public BotObserveDataClass BotObserveData;

	// Token: 0x04001881 RID: 6273
	[NonSerialized]
	public List<GClass585> SuspetionPlaces = new List<GClass585>(30);

	// Token: 0x04001882 RID: 6274
	[NonSerialized]
	public float RecheckPeriod;
}
