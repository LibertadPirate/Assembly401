using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000288 RID: 648
public class BotDoorOpener
{
	// Token: 0x14000029 RID: 41
	// (add) Token: 0x06001157 RID: 4439 RVA: 0x002AD658 File Offset: 0x002AB858
	// (remove) Token: 0x06001158 RID: 4440 RVA: 0x002AD690 File Offset: 0x002AB890
	public event Action OnEndInteract;

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06001159 RID: 4441 RVA: 0x002AD6C8 File Offset: 0x002AB8C8
	public Vector3 LookPoint
	{
		get
		{
			Vector3 normalized = (this.CurrentDoorLink.transform.position - this.Owner.Position).normalized;
			return this.CurrentDoorLink.Door.GetInteractionPosition(this.Owner.Position + normalized * 2f);
		}
	}

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x0600115A RID: 4442 RVA: 0x001813CF File Offset: 0x0017F5CF
	public bool HaveDoorToOpen
	{
		get
		{
			return this.CurrentDoorLink != null;
		}
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x0600115B RID: 4443 RVA: 0x001813DD File Offset: 0x0017F5DD
	public float Single_0
	{
		get
		{
			return this.Owner.Settings.FileSettings.Move.WAIT_DOOR_OPEN_SEC;
		}
	}

	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x0600115C RID: 4444 RVA: 0x001813F9 File Offset: 0x0017F5F9
	// (set) Token: 0x0600115D RID: 4445 RVA: 0x00181401 File Offset: 0x0017F601
	public bool Interacting { get; set; }

	// Token: 0x0600115E RID: 4446 RVA: 0x0018140A File Offset: 0x0017F60A
	public BotDoorOpener(BotOwner owner)
	{
		this.Owner = owner;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x002AD72C File Offset: 0x002AB92C
	public void ManualUpdate()
	{
		if (this.Owner.Mover.CurrentState != EBotMoverState.NearDoor)
		{
			return;
		}
		if (Time.time > this.NextWantPassCheck)
		{
			this.NextWantPassCheck = Time.time + 1.5f;
			List<NavMeshDoorLink> cellDoorLinks = this.method_1();
			this.SearchCloseDoorTime = Time.time + 0.05f;
			bool flag;
			this.method_3(cellDoorLinks, out flag);
			if (!flag && !this.EnteringDoorSequence)
			{
				this.Owner.Mover.SetMoverState(EBotMoverState.Default);
				return;
			}
		}
		if ((this.CurrentDoorLink == null || this.CurrentDoorLink.Door.DoorState == EDoorState.Interacting || this.CurrentDoorLink.Door.DoorState == EDoorState.Breaching) && !this.EnteringDoorSequence)
		{
			this.Owner.Mover.SetMoverState(EBotMoverState.Default);
			return;
		}
		this.InteractPosition = this.CurrentDoorLink.Door.GetInteractionPosition(this.Owner.Position);
		if (this.DoBreach && this.CurrentDoorLink != null)
		{
			WorldInteractiveObject.GStruct436 breakInParameters = this.CurrentDoorLink.Door.GetBreakInParameters(this.Owner.Position);
			this.InteractPosition = breakInParameters.InteractionPosition;
		}
		float num = this.Owner.SqrDistHorizontal(this.InteractPosition);
		if (num < this.PrevFrameSDistToDoorInteractionPoint)
		{
			this.PrevFrameSDistToDoorInteractionPoint = num;
			this.LastSDistToDoorInteractPointUpdateTime = Time.time;
		}
		if (Time.time - this.LastSDistToDoorInteractPointUpdateTime > 1f && !this.EnteringDoorSequence)
		{
			this.TraverseDoorLink();
			return;
		}
		if (num > 0.09f)
		{
			this.NextWantPassCheck = Time.time + 1.5f;
			return;
		}
		if (this.CurrentDoorLink.ShallInteract() && !this.EnteringDoorSequence)
		{
			if (!this.ShallStartInteract)
			{
				this.ShallStartInteract = true;
			}
			this.TraverseDoorLink();
		}
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x002AD8EC File Offset: 0x002ABAEC
	public DoorInteractionStatus UpdateDoorInteractionStatus()
	{
		if (this.Owner.Mover.CurrentState == EBotMoverState.NearDoor)
		{
			return DoorInteractionStatus.OpeningDoor;
		}
		List<NavMeshDoorLink> cellDoorLinks = this.method_1();
		if (this.Interacting)
		{
			this.Owner.Steering.SetYAngle(0f);
			if (this.TraversingEnd < Time.time)
			{
				this.Interacting = false;
				Action onEndInteract = this.OnEndInteract;
				if (onEndInteract != null)
				{
					onEndInteract();
				}
			}
			return this._lastFrameDoorInteractionStatus;
		}
		if (this.SearchCloseDoorTime < Time.time)
		{
			this.SearchCloseDoorTime = Time.time + 0.05f;
			bool flag;
			if (!this.method_3(cellDoorLinks, out flag))
			{
				return DoorInteractionStatus.CanRun;
			}
			if (flag)
			{
				this.method_2();
			}
		}
		return this._lastFrameDoorInteractionStatus;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x002AD99C File Offset: 0x002ABB9C
	public bool DogFightHaveNearestDoor()
	{
		List<NavMeshDoorLink> list = this.method_1();
		for (int i = 0; i < list.Count; i++)
		{
			NavMeshDoorLink navMeshDoorLink = list[i];
			if (navMeshDoorLink.Door.DoorState == EDoorState.Shut && this.Owner.Position.SqrDistance(navMeshDoorLink.MidOpen) < 1.44f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x002AD9F8 File Offset: 0x002ABBF8
	public void method_0()
	{
		if (this.CurrentDoorLink.Door.CurrentAngle <= 90f && this.Owner.Mover.TargetPoint != null && this.Owner.SqrDistHorizontal(this.Owner.Mover.TargetPoint.Value) > 0.010000001f)
		{
			this.Owner.StopMove();
			this.Owner.GoToPoint(this.Owner.Position, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x002ADA90 File Offset: 0x002ABC90
	public List<NavMeshDoorLink> method_1()
	{
		List<NavMeshDoorLink> result = this.Owner.NearDoorData.CurrentDoorLinks();
		if (this.CurrentDoorLink != null)
		{
			if (this.CurrentDoorLink.Door.DoorState == EDoorState.Interacting)
			{
				this.method_0();
				return result;
			}
		}
		else
		{
			this.Owner.Mover.SetMoverState(EBotMoverState.Default);
		}
		return result;
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x002ADAE8 File Offset: 0x002ABCE8
	public bool method_2()
	{
		this.InteractPosition = this.CurrentDoorLink.Door.GetInteractionPosition(this.Owner.Position);
		if (!this.BreachRolledForCurrentDoor)
		{
			this.DoBreach = GClass856.IsTrue100(this.Owner.Settings.FileSettings.Move.BREACH_CHANCE_100);
			this.BreachRolledForCurrentDoor = true;
		}
		if (this.DoBreach && this.CurrentDoorLink != null)
		{
			WorldInteractiveObject.GStruct436 breakInParameters = this.CurrentDoorLink.Door.GetBreakInParameters(this.Owner.Position);
			this.InteractPosition = breakInParameters.InteractionPosition;
		}
		float num = this.Owner.SqrDistHorizontal(this.InteractPosition);
		if (num <= 0.09f)
		{
			return false;
		}
		if (this.CurrentDoorLink == null)
		{
			Debug.LogError("_currentDoorLink == null");
			return false;
		}
		this.PrevFrameSDistToDoorInteractionPoint = num;
		this.LastSDistToDoorInteractPointUpdateTime = Time.time;
		this.Owner.Mover.SetMoverState(EBotMoverState.NearDoor);
		this.NextWantPassCheck = Time.time + 1.5f;
		this.Owner.Mover.CurrentStateGoToPoint(this.InteractPosition, false, 0.3f, false, false, false, false);
		return true;
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x002ADC14 File Offset: 0x002ABE14
	public bool method_3(List<NavMeshDoorLink> cellDoorLinks, out bool wantPass)
	{
		this.NearDoor = false;
		this.CurrentDoorLink = this.method_5(cellDoorLinks, null);
		if (this.CurrentDoorLink != null && this.CurrentDoorLink.Door.transform.position.SqrDistance(this.Owner.Position) > 108.15999f)
		{
			this.CurrentDoorLink = null;
		}
		if (this.CurrentDoorLink == null)
		{
			wantPass = false;
			return false;
		}
		bool flag = true;
		float num = this.method_4(this.CurrentDoorLink);
		if (num < 27.039997f)
		{
			flag = this.method_6(this.CurrentDoorLink);
		}
		this._lastFrameDoorInteractionStatus = (flag ? DoorInteractionStatus.CanRun : DoorInteractionStatus.OpeningDoor);
		if (num < 16f)
		{
			wantPass = this.method_10(this.Owner.Mover.RealDestPoint, this.CurrentDoorLink);
			if (wantPass)
			{
				return true;
			}
			if (!wantPass && cellDoorLinks.Count > 1 && this.Owner.Mover.CurrentState != EBotMoverState.NearDoor)
			{
				NavMeshDoorLink navMeshDoorLink = this.method_5(cellDoorLinks, this.CurrentDoorLink);
				if (navMeshDoorLink == null)
				{
					return false;
				}
				this.CurrentDoorLink = navMeshDoorLink;
				wantPass = this.method_10(this.Owner.Mover.RealDestPoint, navMeshDoorLink);
				return true;
			}
		}
		wantPass = false;
		return false;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x00181419 File Offset: 0x0017F619
	public void TraverseDoorLink()
	{
		this.BreachRolledForCurrentDoor = false;
		this.method_8();
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x002ADD44 File Offset: 0x002ABF44
	public void Interact(Door door, EInteractionType Etype)
	{
		this.LastInteractingDoor = door;
		if (Time.time < this.CurrentDoorLink.LastInteractByBotTime + 1f)
		{
			this.Owner.Mover.SetMoverState(EBotMoverState.Default);
			return;
		}
		this.CurrentDoorLink.LastInteractByBotTime = Time.time;
		if (Etype == EInteractionType.Breach || Etype == EInteractionType.Open)
		{
			this.CurrentDoorLink.LastOpenByBotTime = Time.time;
			this.method_7();
		}
		switch (Etype)
		{
		case EInteractionType.Open:
			this.LastInteractingDoorState = EDoorState.Open;
			break;
		case EInteractionType.Close:
			this.LastInteractingDoorState = EDoorState.Shut;
			break;
		case EInteractionType.Breach:
			this.LastInteractingDoorState = EDoorState.Open;
			break;
		}
		this.Interacting = true;
		float num;
		if (Etype == EInteractionType.Breach)
		{
			num = 2.7f;
		}
		else
		{
			num = this.Single_0;
		}
		this.TraversingEnd = Time.time + num;
		InteractionResult interactionResult = new InteractionResult(Etype);
		this.Owner.GetPlayer.CurrentManagedState.StartDoorInteraction(door, interactionResult, null);
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x002ADE2C File Offset: 0x002AC02C
	public float method_4(NavMeshDoorLink doorLink)
	{
		Vector3 a;
		if (doorLink.Door.DoorState == EDoorState.Open)
		{
			a = doorLink.MidClose;
		}
		else
		{
			a = doorLink.MidOpen;
		}
		return (a - this.Owner.Transform.position).sqrMagnitude;
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x002ADE78 File Offset: 0x002AC078
	public NavMeshDoorLink method_5(List<NavMeshDoorLink> list, NavMeshDoorLink exclude)
	{
		float num = 4f;
		for (int i = 0; i < list.Count; i++)
		{
			NavMeshDoorLink navMeshDoorLink = list[i];
			if ((!(exclude != null) || navMeshDoorLink.Id != exclude.Id) && (!(this.LastInteractingDoor != null) || !(navMeshDoorLink.Door.Id == this.LastInteractingDoor.Id) || navMeshDoorLink.Door.DoorState != EDoorState.Open))
			{
				float num2 = this.method_4(navMeshDoorLink);
				if (num2 < num)
				{
					num = num2;
					this.CurrentDoorLink = navMeshDoorLink;
				}
			}
		}
		return this.CurrentDoorLink;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x002ADF10 File Offset: 0x002AC110
	public bool method_6(NavMeshDoorLink link)
	{
		GClass365 gclass = null;
		EDoorState doorState = link.Door.DoorState;
		if (doorState != EDoorState.Shut)
		{
			if (doorState == EDoorState.Open)
			{
				gclass = link.SegmentClose;
			}
		}
		else
		{
			gclass = link.SegmentOpen;
		}
		if (gclass == null)
		{
			return true;
		}
		Vector3 vector = GClass856.Rotate90(gclass.a - gclass.b, 1);
		if (Vector3.Dot(vector, this.Owner.LookDirection) < 0f)
		{
			vector = -vector;
		}
		if (GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(this.Owner.LookDirection), GClass855.NormalizeFastSelf(vector), 0.9396926f))
		{
			return false;
		}
		if (link.Door.transform.position.SqrDistance(this.Owner.Position) < 27.039997f)
		{
			this.Owner.Mover.SprintPause(4f);
			return false;
		}
		return true;
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x002ADFE4 File Offset: 0x002AC1E4
	public void method_7()
	{
		BotDoorOpener.Class184 @class = new BotDoorOpener.Class184();
		@class.botDoorOpener_0 = this;
		if (!(this.CurrentDoorLink == null) && !this.EnteringDoorSequence && !this.Owner.Memory.HaveEnemy)
		{
			this.EnteringDoorSequence = true;
			Vector3 vector = GClass856.Rotate90(this.CurrentDoorLink.Open2 - this.CurrentDoorLink.Open1, GClass856.ESideTurn.Left).normalized * 0.75f;
			Vector3 vector2 = GClass856.Rotate90(this.CurrentDoorLink.Open2 - this.CurrentDoorLink.Open1, GClass856.ESideTurn.Right).normalized * 0.75f;
			Vector3 vector3 = this.CurrentDoorLink.MidOpen + vector;
			Vector3 vector4 = this.CurrentDoorLink.MidOpen + vector2;
			Vector3 vector5;
			if (this.Owner.Position.SqrDistance(vector3) > this.Owner.Position.SqrDistance(vector4))
			{
				@class.pointAfterDoor = vector3;
				vector5 = vector;
			}
			else
			{
				@class.pointAfterDoor = vector4;
				vector5 = vector2;
			}
			@class.pointLookForward = @class.pointAfterDoor + vector5 * 100f;
			Vector3 vector6 = @class.pointAfterDoor + vector5 * 5f + 30f * GClass856.Rotate90(vector5, GClass856.ESideTurn.Left);
			Vector3 vector7 = @class.pointAfterDoor + vector5 * 5f + 30f * GClass856.Rotate90(vector5, GClass856.ESideTurn.Right);
			@class.pointAfterDoor.y = this.CurrentDoorLink.MidOpen.y - 1f;
			vector7.y = this.CurrentDoorLink.MidOpen.y;
			vector6.y = this.CurrentDoorLink.MidOpen.y;
			@class.pointLookForward.y = this.CurrentDoorLink.MidOpen.y;
			this.Owner.Steering.LookToPoint(@class.pointLookForward);
			@class.magnitude = 10f;
			bool flag = GClass856.RandomBool(50f);
			@class.firstLookDirection = (flag ? vector7 : vector6);
			@class.secondLookDirection = (flag ? vector6 : vector7);
			this.Owner.AITaskManager.RegisterDelayedTask(3f, new Action(@class.method_0));
			return;
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x002AE258 File Offset: 0x002AC458
	public void method_8()
	{
		float time = Time.time;
		float num = time - this.ComeToDoorLast;
		this.Owner.Mover.SprintPause(4f);
		this.Owner.MovementPause(this.Single_0);
		if (num > 3f)
		{
			this.ComeToDoorLast = time;
			return;
		}
		if (!this.CurrentDoorLink.Door.Operatable)
		{
			return;
		}
		if (this.CurrentDoorLink.Door.DoorState == EDoorState.Interacting)
		{
			return;
		}
		if (this.method_9(this.CurrentDoorLink))
		{
			this.Owner.Mover.SetMoverState(EBotMoverState.Default);
			return;
		}
		this.ShallStartInteract = false;
		if (this.CurrentDoorLink.Door.DoorState != EDoorState.Shut)
		{
			if (this.CurrentDoorLink.Door.DoorState == EDoorState.Open)
			{
				this.Interact(this.CurrentDoorLink.Door, EInteractionType.Close);
			}
			return;
		}
		if (this.DoBreach)
		{
			WorldInteractiveObject.GStruct436 breakInParameters = this.CurrentDoorLink.Door.GetBreakInParameters(this.Owner.Position);
			this.DoBreach = this.CurrentDoorLink.Door.BreachSuccessRoll(breakInParameters.InteractionPosition);
		}
		if (this.DoBreach)
		{
			this.Interact(this.CurrentDoorLink.Door, EInteractionType.Breach);
			return;
		}
		this.Interact(this.CurrentDoorLink.Door, EInteractionType.Open);
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00181428 File Offset: 0x0017F628
	public bool method_9(NavMeshDoorLink infoStruct)
	{
		return Time.time < infoStruct.LastOpenByBotTime + 15f && infoStruct.Door.DoorState == EDoorState.Open;
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x002AE39C File Offset: 0x002AC59C
	public bool method_10(Vector3 goTo, NavMeshDoorLink infoStruct)
	{
		if (this.method_9(infoStruct))
		{
			return false;
		}
		Vector3 vector = this.Owner.Transform.position + Vector3.up;
		if (Mathf.Abs(vector.y - infoStruct.Open1.y) >= 0.6f)
		{
			return false;
		}
		this.NearDoor = true;
		if (infoStruct.Door.DoorState == EDoorState.Interacting)
		{
			if (this.NextWaitInteractedDoor < Time.time)
			{
				this.NextWaitInteractedDoor = Time.time + 0.5f;
				this.Owner.Mover.SprintPause(2f);
			}
			return false;
		}
		GClass365 gclass = null;
		DoorActionType doorActionType = DoorActionType.none;
		if (infoStruct.Door.DoorState == EDoorState.Open)
		{
			gclass = infoStruct.SegmentClose;
			doorActionType = DoorActionType.wantClose;
			if ((infoStruct.MidClose - vector).sqrMagnitude > 4f)
			{
				return false;
			}
		}
		if (infoStruct.Door.DoorState == EDoorState.Shut)
		{
			float sqrMagnitude = (infoStruct.MidOpen - vector).sqrMagnitude;
			doorActionType = DoorActionType.wantOpen;
			gclass = infoStruct.SegmentOpen;
			if (sqrMagnitude > 4f)
			{
				return false;
			}
		}
		if (gclass == null)
		{
			return false;
		}
		DoorActionType doorActionType2 = DoorActionType.none;
		Vector3 v = vector - goTo;
		v.y = 0f;
		Vector3 a = GClass855.NormalizeFastSelf(v);
		Vector3 b = a * 0.25f;
		Vector3 b2 = a * 0.5f;
		Vector3 a2 = vector + b;
		Vector3 b3 = goTo - b2;
		if (GClass369.GetCrossPoint(new GClass365(a2, b3), gclass) != null)
		{
			doorActionType2 = doorActionType;
		}
		if (doorActionType2 != DoorActionType.wantClose)
		{
			if (doorActionType2 == DoorActionType.wantOpen)
			{
				if (infoStruct.Door.DoorState == EDoorState.Shut)
				{
					return true;
				}
			}
		}
		else if (infoStruct.Door.DoorState == EDoorState.Open)
		{
			return true;
		}
		return false;
	}

	// Token: 0x04000DB2 RID: 3506
	public const float DIR_SIDE_MAX_SQRT = 4f;

	// Token: 0x04000DB3 RID: 3507
	public const float MAX_DIST_SQR = 4f;

	// Token: 0x04000DB4 RID: 3508
	[NonSerialized]
	public const float CHECK_RUN_DIST_SQR = 27.039997f;

	// Token: 0x04000DB5 RID: 3509
	[NonSerialized]
	public const float INTERACT_PERIOD_BREACH = 2.7f;

	// Token: 0x04000DB6 RID: 3510
	[NonSerialized]
	public const float OPEN_DIST_SQR = 16f;

	// Token: 0x04000DB7 RID: 3511
	[NonSerialized]
	public const float PERIOD_DOOR_OPEN = 3f;

	// Token: 0x04000DB8 RID: 3512
	[NonSerialized]
	public const float PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT = 15f;

	// Token: 0x04000DB9 RID: 3513
	[NonSerialized]
	public const float STOP_SPRINT_DIST_SQR = 27.039997f;

	// Token: 0x04000DBA RID: 3514
	[NonSerialized]
	public const float STOP_SPRINT_PERIOD = 4f;

	// Token: 0x04000DBB RID: 3515
	[NonSerialized]
	public const float DIST_TO_INTERACT = 0.3f;

	// Token: 0x04000DBC RID: 3516
	[NonSerialized]
	public const float DIST_SQR_TO_INTERACT = 0.09f;

	// Token: 0x04000DBD RID: 3517
	public bool NearDoor;

	// Token: 0x04000DBE RID: 3518
	public DoorInteractionStatus _lastFrameDoorInteractionStatus;

	// Token: 0x04000DBF RID: 3519
	[NonSerialized]
	public NavMeshDoorLink CurrentDoorLink;

	// Token: 0x04000DC0 RID: 3520
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04000DC1 RID: 3521
	[NonSerialized]
	public float TraversingEnd;

	// Token: 0x04000DC2 RID: 3522
	[NonSerialized]
	public float SearchCloseDoorTime;

	// Token: 0x04000DC3 RID: 3523
	[NonSerialized]
	public float ComeToDoorLast;

	// Token: 0x04000DC4 RID: 3524
	[NonSerialized]
	public float NextWaitInteractedDoor;

	// Token: 0x04000DC5 RID: 3525
	[NonSerialized]
	public bool ShallStartInteract;

	// Token: 0x04000DC6 RID: 3526
	[NonSerialized]
	public float NextStartStop;

	// Token: 0x04000DC7 RID: 3527
	[NonSerialized]
	public float RefreshWayPeriod;

	// Token: 0x04000DC8 RID: 3528
	[NonSerialized]
	public bool DoBreach;

	// Token: 0x04000DC9 RID: 3529
	[NonSerialized]
	public bool BreachRolledForCurrentDoor;

	// Token: 0x04000DCA RID: 3530
	[NonSerialized]
	public Vector3 InteractPosition;

	// Token: 0x04000DCB RID: 3531
	[NonSerialized]
	public bool EnteringDoorSequence;

	// Token: 0x04000DCE RID: 3534
	[NonSerialized]
	public Door LastInteractingDoor;

	// Token: 0x04000DCF RID: 3535
	[NonSerialized]
	public EDoorState LastInteractingDoorState;

	// Token: 0x04000DD0 RID: 3536
	[NonSerialized]
	public float PrevFrameSDistToDoorInteractionPoint;

	// Token: 0x04000DD1 RID: 3537
	[NonSerialized]
	public float LastSDistToDoorInteractPointUpdateTime;

	// Token: 0x04000DD2 RID: 3538
	[NonSerialized]
	public float NextWantPassCheck;

	// Token: 0x0200226D RID: 8813
	[CompilerGenerated]
	public class Class184
	{
		// Token: 0x06010E40 RID: 69184 RVA: 0x0064516C File Offset: 0x0064336C
		public void method_0()
		{
			if (this.botDoorOpener_0.Owner.Memory.HaveEnemy)
			{
				this.botDoorOpener_0.Owner.Mover.SetMoverState(EBotMoverState.Default);
				this.botDoorOpener_0.EnteringDoorSequence = false;
				return;
			}
			this.botDoorOpener_0.Owner.Steering.LookToPoint(this.pointLookForward);
			this.botDoorOpener_0.Owner.Mover.CurrentStateGoToPoint(this.pointAfterDoor, false, this.botDoorOpener_0.Owner.Settings.FileSettings.Move.REACH_DIST, false, false, false, true);
			AITaskManager aitaskManager = this.botDoorOpener_0.Owner.AITaskManager;
			float delay = 1.5f;
			Action task;
			if ((task = this.action_2) == null)
			{
				task = (this.action_2 = new Action(this.method_1));
			}
			aitaskManager.RegisterDelayedTask(delay, task);
		}

		// Token: 0x06010E41 RID: 69185 RVA: 0x00645248 File Offset: 0x00643448
		public void method_1()
		{
			if (this.botDoorOpener_0.Owner.IsDead)
			{
				return;
			}
			if (this.botDoorOpener_0.Owner.Memory.HaveEnemy)
			{
				this.botDoorOpener_0.Owner.Mover.SetMoverState(EBotMoverState.Default);
				this.botDoorOpener_0.EnteringDoorSequence = false;
				return;
			}
			if (this.botDoorOpener_0.Owner.Mover.IsComeTo(this.botDoorOpener_0.Owner.Settings.FileSettings.Move.REACH_DIST, false, null))
			{
				this.botDoorOpener_0.Owner.Mover.Stop();
			}
			RaycastHit raycastHit;
			Physics.Raycast(new Ray(this.pointAfterDoor, this.firstLookDirection - this.pointAfterDoor), out raycastHit, this.magnitude, LayerMaskClass.HighPolyWithTerrainMask);
			float distance = raycastHit.distance;
			float num = 0f;
			if (distance > 3f)
			{
				num = 1.2f;
				this.botDoorOpener_0.Owner.Steering.LookToPoint(this.firstLookDirection);
			}
			AITaskManager aitaskManager = this.botDoorOpener_0.Owner.AITaskManager;
			float delay = num;
			Action task;
			if ((task = this.action_1) == null)
			{
				task = (this.action_1 = new Action(this.method_2));
			}
			aitaskManager.RegisterDelayedTask(delay, task);
		}

		// Token: 0x06010E42 RID: 69186 RVA: 0x00645390 File Offset: 0x00643590
		public void method_2()
		{
			if (this.botDoorOpener_0.Owner.IsDead)
			{
				return;
			}
			if (this.botDoorOpener_0.Owner.Memory.HaveEnemy)
			{
				this.botDoorOpener_0.Owner.Mover.SetMoverState(EBotMoverState.Default);
				this.botDoorOpener_0.EnteringDoorSequence = false;
				return;
			}
			if (this.botDoorOpener_0.Owner.Mover.IsComeTo(this.botDoorOpener_0.Owner.Settings.FileSettings.Move.REACH_DIST, false, null))
			{
				this.botDoorOpener_0.Owner.Mover.Stop();
			}
			RaycastHit raycastHit;
			Physics.Raycast(new Ray(this.pointAfterDoor, this.secondLookDirection - this.pointAfterDoor), out raycastHit, this.magnitude, LayerMaskClass.HighPolyWithTerrainMask);
			float distance = raycastHit.distance;
			float num = 0f;
			if (distance > 3f)
			{
				num = 1.2f;
				this.botDoorOpener_0.Owner.Steering.LookToPoint(this.secondLookDirection);
			}
			AITaskManager aitaskManager = this.botDoorOpener_0.Owner.AITaskManager;
			float delay = num;
			Action task;
			if ((task = this.action_0) == null)
			{
				task = (this.action_0 = new Action(this.method_3));
			}
			aitaskManager.RegisterDelayedTask(delay, task);
		}

		// Token: 0x06010E43 RID: 69187 RVA: 0x006454D8 File Offset: 0x006436D8
		public void method_3()
		{
			if (this.botDoorOpener_0.Owner.IsDead)
			{
				return;
			}
			this.botDoorOpener_0.EnteringDoorSequence = false;
			this.botDoorOpener_0.Owner.Mover.SetMoverState(EBotMoverState.Default);
			this.botDoorOpener_0.Owner.Steering.LookToMovingDirection();
		}

		// Token: 0x0400D0B6 RID: 53430
		public BotDoorOpener botDoorOpener_0;

		// Token: 0x0400D0B7 RID: 53431
		public Vector3 pointLookForward;

		// Token: 0x0400D0B8 RID: 53432
		public Vector3 pointAfterDoor;

		// Token: 0x0400D0B9 RID: 53433
		public Vector3 firstLookDirection;

		// Token: 0x0400D0BA RID: 53434
		public float magnitude;

		// Token: 0x0400D0BB RID: 53435
		public Vector3 secondLookDirection;

		// Token: 0x0400D0BC RID: 53436
		public Action action_0;

		// Token: 0x0400D0BD RID: 53437
		public Action action_1;

		// Token: 0x0400D0BE RID: 53438
		public Action action_2;
	}
}
