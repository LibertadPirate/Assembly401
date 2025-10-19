using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003DC RID: 988
public abstract class BotMover : GClass429
{
	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0018C08E File Offset: 0x0018A28E
	public PathControllerClass ActualPathController
	{
		get
		{
			return this.MoverStateMachine.CurrentMoverState.PathController;
		}
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x0018C0A0 File Offset: 0x0018A2A0
	public BotPathFinderClass ActualPathFinder
	{
		get
		{
			return this.MoverStateMachine.CurrentMoverState.PathFinder;
		}
	}

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x0018C0B2 File Offset: 0x0018A2B2
	public EBotMoverState CurrentState
	{
		get
		{
			return this.MoverStateMachine.CurrentMoverState.State;
		}
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x06001FDA RID: 8154 RVA: 0x0018C0C4 File Offset: 0x0018A2C4
	public string CallstackPathComeFrom
	{
		get
		{
			return this.ActualPathController.CallstackPathComeFrom;
		}
	}

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x06001FDB RID: 8155 RVA: 0x0018C0D1 File Offset: 0x0018A2D1
	public Vector3 PrevSuccessLinkedFrom
	{
		get
		{
			return this.PrevSuccessLinkedFrom_1;
		}
	}

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0018C0D9 File Offset: 0x0018A2D9
	public float PrevPosLinkedTime
	{
		get
		{
			return this.PrevPosLinkedTime_1;
		}
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x06001FDD RID: 8157 RVA: 0x0018C0E1 File Offset: 0x0018A2E1
	public string String_0
	{
		get
		{
			return this.ActualPathController.PathStack;
		}
	}

	// Token: 0x1400003D RID: 61
	// (add) Token: 0x06001FDE RID: 8158 RVA: 0x002F5518 File Offset: 0x002F3718
	// (remove) Token: 0x06001FDF RID: 8159 RVA: 0x002F5550 File Offset: 0x002F3750
	public event Action<float> OnPoseChange;

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x0018C0EE File Offset: 0x0018A2EE
	// (set) Token: 0x06001FE1 RID: 8161 RVA: 0x0018C0F6 File Offset: 0x0018A2F6
	public bool Sprinting { get; set; }

	// Token: 0x1700054C RID: 1356
	// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x0018C0FF File Offset: 0x0018A2FF
	// (set) Token: 0x06001FE3 RID: 8163 RVA: 0x0018C107 File Offset: 0x0018A307
	public float TargetPose { get; set; }

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x0018C110 File Offset: 0x0018A310
	// (set) Token: 0x06001FE5 RID: 8165 RVA: 0x0018C118 File Offset: 0x0018A318
	public bool IsMoving { get; set; }

	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x0018C121 File Offset: 0x0018A321
	public Vector3? TargetPoint
	{
		get
		{
			return this.ActualPathController.TargetPoint;
		}
	}

	// Token: 0x1700054F RID: 1359
	// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x0018C12E File Offset: 0x0018A32E
	public bool HasPathAndNoComplete
	{
		get
		{
			return this.ActualPathController.HavePath;
		}
	}

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x0018C13B File Offset: 0x0018A33B
	// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x0018C148 File Offset: 0x0018A348
	public Action<int, Vector3[]> onPathCornerChanged
	{
		get
		{
			return this.ActualPathController.onPathCornerChanged;
		}
		set
		{
			this.ActualPathController.onPathCornerChanged = value;
		}
	}

	// Token: 0x1400003E RID: 62
	// (add) Token: 0x06001FEA RID: 8170 RVA: 0x002F5588 File Offset: 0x002F3788
	// (remove) Token: 0x06001FEB RID: 8171 RVA: 0x002F55C0 File Offset: 0x002F37C0
	public event Action<bool> OnWayChanged;

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x06001FEC RID: 8172 RVA: 0x0018C156 File Offset: 0x0018A356
	public Vector3 DirCurPoint
	{
		get
		{
			return this.DirCurPoint_1;
		}
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x06001FED RID: 8173 RVA: 0x0018C15E File Offset: 0x0018A35E
	public Vector3 PositionOnWay
	{
		get
		{
			return this.PositionOnWayInner;
		}
	}

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0018C166 File Offset: 0x0018A366
	public float DistDestination
	{
		get
		{
			return this.ActualPathController.PlayerRemainingDist;
		}
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x06001FEF RID: 8175 RVA: 0x0018C173 File Offset: 0x0018A373
	// (set) Token: 0x06001FF0 RID: 8176 RVA: 0x0018C17B File Offset: 0x0018A37B
	public float SDistDestination { get; set; }

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x0018C184 File Offset: 0x0018A384
	// (set) Token: 0x06001FF2 RID: 8178 RVA: 0x0018C18C File Offset: 0x0018A38C
	public Vector3 NormDirCurPoint { get; set; } = Vector3.one;

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x0018C195 File Offset: 0x0018A395
	public Vector3 RealDestPoint
	{
		get
		{
			return this.CurrentTargetPoint;
		}
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x0018C19D File Offset: 0x0018A39D
	// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x0018C1A5 File Offset: 0x0018A3A5
	public bool Pause { get; set; }

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x0018C1AE File Offset: 0x0018A3AE
	public float RemainPause
	{
		get
		{
			return this.PauseEndTime - Time.time;
		}
	}

	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x0018C1BC File Offset: 0x0018A3BC
	// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x0018C1C4 File Offset: 0x0018A3C4
	public float DestMoveSpeed { get; set; }

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x0018C1CD File Offset: 0x0018A3CD
	public virtual bool IsImpostorWorks
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700055B RID: 1371
	// (get) Token: 0x06001FFA RID: 8186 RVA: 0x0018C1D0 File Offset: 0x0018A3D0
	public virtual bool Blocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x06001FFB RID: 8187 RVA: 0x0018C1D3 File Offset: 0x0018A3D3
	public bool NoSprint
	{
		get
		{
			return this.SprintStopEnd > Time.time;
		}
	}

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x06001FFC RID: 8188 RVA: 0x0018C1E2 File Offset: 0x0018A3E2
	public Vector3 CurrentCornerPoint
	{
		get
		{
			return this.ActualPathController.CurrentCornerPoint;
		}
	}

	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x06001FFD RID: 8189 RVA: 0x0018C1EF File Offset: 0x0018A3EF
	public bool ShallSlowAtStart
	{
		get
		{
			return this.StartSlowActivated;
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x06001FFE RID: 8190 RVA: 0x0018C1F7 File Offset: 0x0018A3F7
	public bool FirstTurnComplete
	{
		get
		{
			return this.FirstTurnComplete_1;
		}
	}

	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x06001FFF RID: 8191 RVA: 0x0018C1FF File Offset: 0x0018A3FF
	public bool FirstTurnBigSpeed
	{
		get
		{
			return this.FirstTurnBigSpeed_1;
		}
	}

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x06002000 RID: 8192 RVA: 0x0018C207 File Offset: 0x0018A407
	public float LastPathSetTime
	{
		get
		{
			return this.ActualPathController.LastPathSetTime;
		}
	}

	// Token: 0x17000562 RID: 1378
	// (get) Token: 0x06002001 RID: 8193 RVA: 0x0018C214 File Offset: 0x0018A414
	public float LastEndPathTime
	{
		get
		{
			return this.ActualPathController.LastEndPathTime;
		}
	}

	// Token: 0x17000563 RID: 1379
	// (get) Token: 0x06002002 RID: 8194 RVA: 0x0018C221 File Offset: 0x0018A421
	// (set) Token: 0x06002003 RID: 8195 RVA: 0x0018C229 File Offset: 0x0018A429
	public Vector3 PositionOnWayInner
	{
		get
		{
			return this.PositionOnWay_1;
		}
		set
		{
			this.PositionOnWay_1 = value;
		}
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x002F55F8 File Offset: 0x002F37F8
	public static BotMover Create(BotOwner owner, AICoversData covers)
	{
		Player getPlayer = owner.GetPlayer;
		if (owner.Profile.Info.Settings.Role == WildSpawnType.shooterBTR)
		{
			return new GClass493(owner, getPlayer, covers);
		}
		return new GClass494(owner, getPlayer, covers);
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x002F5638 File Offset: 0x002F3838
	public BotMover(BotOwner owner, Player player, AICoversData covers) : base(owner)
	{
		this.LocalAvoidance = new GClass492(owner);
		this.Debuger = new GClass496(owner);
		this.DebugerWay = new GClass496(owner);
		this.Player = player;
		this.MoverStateMachine = new GClass548(owner, this, covers);
		this.BotOwner_0.GetPlayer.MovementContext.CanSlope = false;
		this.MoverStateMachine.CurrentMoverState.PathController.OnWayChanged += this.WayChanged;
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x0018C232 File Offset: 0x0018A432
	public virtual void WayChanged(bool obj)
	{
		Action<bool> onWayChanged = this.OnWayChanged;
		if (onWayChanged == null)
		{
			return;
		}
		onWayChanged(obj);
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x0018C245 File Offset: 0x0018A445
	public Vector3 LastDestination()
	{
		return this.ActualPathController.LastDestination();
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x0018C252 File Offset: 0x0018A452
	public void SetReachDist(float reachDist)
	{
		this.ActualPathController.SetReachDist(reachDist);
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x002F571C File Offset: 0x002F391C
	public bool IsComeTo(float dist2check, bool onCover, CustomNavigationPoint p = null)
	{
		float num = dist2check * dist2check;
		if (p == null)
		{
			p = this.BotOwner_0.Memory.CurCustomCoverPoint;
		}
		if (onCover && p != null)
		{
			Vector3 vector = this.BotOwner_0.Position - p.Position;
			if (Mathf.Abs(vector.y) < this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION)
			{
				vector.y = 0f;
			}
			this.SDistDestination = vector.sqrMagnitude;
			return this.SDistDestination < num;
		}
		return this.DistDestination < num;
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x0018C260 File Offset: 0x0018A460
	public bool IsPointOnCurrentWay(Vector3 point, float maxDist)
	{
		return this.ActualPathController.IsPointOnCurrentWay(point, maxDist);
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x002F57B4 File Offset: 0x002F39B4
	public virtual void Activate()
	{
		this.BotOwner_0.DoorOpener.OnEndInteract += this.method_13;
		this.method_11(this.BotOwner_0.VoxelesPersonalData.GetVoxelSafe(this.BotOwner_0.Position, false));
		this.PositionOnWayInner = this.BotOwner_0.Position;
	}

	// Token: 0x0600200C RID: 8204 RVA: 0x0018C26F File Offset: 0x0018A46F
	public virtual void ManualUpdate()
	{
		this.method_19();
		this.method_18();
		this.method_14();
		this.LocalAvoidance.ManualUpdate();
		if (DebugBotData.UseDebugData && DebugBotData.Instance.CheckStuck)
		{
			this.method_2();
		}
	}

	// Token: 0x0600200D RID: 8205 RVA: 0x002F5810 File Offset: 0x002F3A10
	public void method_0()
	{
	}

	// Token: 0x0600200E RID: 8206 RVA: 0x002F5820 File Offset: 0x002F3A20
	public void method_1()
	{
	}

	// Token: 0x0600200F RID: 8207 RVA: 0x002F5830 File Offset: 0x002F3A30
	public void method_2()
	{
		Vector3 position = this.BotOwner_0.Position;
		if ((this.LastPos - position).sqrMagnitude > 0.1f)
		{
			this.LastPos = position;
			this.LastTimePosChanged = Time.time;
		}
		if (Time.time - this.LastTimePosChanged > 560f && Time.time - this.LastError > 30f)
		{
			this.LastError = Time.time;
			Debug.LogError(string.Format("bot:{0} looksLike stuck at:{1}", this.BotOwner_0.Id, position));
		}
	}

	// Token: 0x06002010 RID: 8208 RVA: 0x0018C2A7 File Offset: 0x0018A4A7
	public void ManualFixedUpdate()
	{
		this.method_16();
		this.method_12();
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x002F58CC File Offset: 0x002F3ACC
	public void method_3()
	{
		if (this.HasPathAndNoComplete)
		{
			return;
		}
		if (Time.time - this.LastTimeCheckNeedMove > 0.2f)
		{
			float magnitude = (this.BotOwner_0.Position - this.ActualPathController.StopPos).magnitude;
			if (magnitude > 0.2f)
			{
				this.LastTimeCheckNeedMove = Time.time;
				Debug.DrawRay(this.ActualPathController.StopPos, Vector3.up * 20f, Color.red);
				Debug.DrawRay(this.BotOwner_0.Position, Vector3.up * 20f, Color.green);
				Debug.LogError("move after stop:" + magnitude.ToString("0.00"));
			}
		}
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x0018C2B5 File Offset: 0x0018A4B5
	public void LateFixedUpdate()
	{
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x002F5994 File Offset: 0x002F3B94
	public Vector3 ModifVectorByWallSide(Vector3 directionLook, Vector3 toWallVector)
	{
		if (GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(directionLook), toWallVector, 0.5f))
		{
			int side = GClass856.RandomSing();
			return this.BotOwner_0.LookData.RotateWallBySide(this.BotOwner_0.Memory.CurCustomCoverPoint, side);
		}
		return directionLook;
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x0018C2B7 File Offset: 0x0018A4B7
	public void GoToPointNoWay(Vector3? v)
	{
		this.SetTargetMoveSpeed(1f);
		this.MoverStateMachine.DefaultMoverState.PathController.GoToPointNoWay(v);
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x0018C2DA File Offset: 0x0018A4DA
	public virtual void GoToByWay(Vector3[] way, float reachDist)
	{
		this.MoverStateMachine.DefaultMoverState.PathController.GoToByWay(way, reachDist);
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x0018C2F3 File Offset: 0x0018A4F3
	public void DoProne(bool val)
	{
		if (val)
		{
			this.Stop();
		}
		this.BotOwner_0.GetPlayer.MovementContext.IsInPronePose = val;
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x0018C314 File Offset: 0x0018A514
	public void MovementPause(float pauseTime, bool pauseOnlyIfNot = true)
	{
		if (this.Pause && pauseOnlyIfNot)
		{
			return;
		}
		this.Pause = true;
		this.PauseEndTime = Time.time + pauseTime;
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x0018C335 File Offset: 0x0018A535
	public void MovementResume()
	{
		this.Pause = false;
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x0018C33E File Offset: 0x0018A53E
	public void Stop()
	{
		this.IsMoving = false;
		this.ActualPathController.Stop();
	}

	// Token: 0x0600201A RID: 8218 RVA: 0x0018C352 File Offset: 0x0018A552
	public void SprintPause(float period)
	{
		this.SprintStopEnd = Time.time + period;
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x002F59E0 File Offset: 0x002F3BE0
	public float ComputePathLengthToPoint(Vector3 targetPoint)
	{
		float num = this.CalcPath(targetPoint).CalculatePathLength();
		if (num >= 0.001f)
		{
			return num;
		}
		return float.MaxValue;
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x0018C361 File Offset: 0x0018A561
	public virtual void SetPose(float targetPose)
	{
		this.TargetPose = targetPose;
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x002F5A0C File Offset: 0x002F3C0C
	public virtual void Sprint(bool val, bool withDebugCallback = true)
	{
		if (this.Sprinting == val)
		{
			return;
		}
		this.Sprinting = val;
		if (this.Sprinting)
		{
			this.BotOwner_0.SetTargetMoveSpeed(1f);
		}
		if (this.NoSprint)
		{
			this.Player.EnableSprint(false);
			return;
		}
		this.Player.EnableSprint(val);
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x0018C36A File Offset: 0x0018A56A
	public void SetTargetMoveSpeed(float target)
	{
		this.DestMoveSpeed = target;
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x002F5A64 File Offset: 0x002F3C64
	public Vector3[] CalcPath(Vector3 position)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(this.BotOwner_0.Transform.position, position, -1, navMeshPath))
		{
			return navMeshPath.corners;
		}
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(this.BotOwner_0.Transform.position, out navMeshHit, 7f, -1))
		{
			Vector3[] array = new Vector3[]
			{
				this.BotOwner_0.Transform.position,
				navMeshHit.position
			};
			return navMeshPath.corners;
		}
		return null;
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x002F5AEC File Offset: 0x002F3CEC
	public virtual void OnDrawGizmosPrevWay()
	{
		this.Debuger.OnDrawGizmosPrevWay();
		Gizmos.color = Color.magenta;
		Gizmos.DrawWireSphere(this.BotOwner_0.Position, 0.13f);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(this.PositionOnWay_1, 0.15f);
	}

	// Token: 0x06002021 RID: 8225 RVA: 0x002F5B40 File Offset: 0x002F3D40
	public void DrawVisionLines()
	{
		GClass810.DrawArrow(this.BotOwner_0.MyHead.position, GClass855.NormalizeFastSelf(this.BotOwner_0.Steering.LookDirection) * 1.6f, Color.white);
		GClass810.DrawArrow(this.BotOwner_0.MyHead.position - Vector3.up * 0.05f, GClass855.NormalizeFastSelf(this.NormDirCurPoint) * 1.6f, Color.green);
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x0018C373 File Offset: 0x0018A573
	public NavMeshPathStatus GoToPoint(CustomNavigationPoint targetPoint, bool slowAtTheEnd = false, bool getUpWithCheck = false)
	{
		return this.MoverStateMachine.DefaultMoverState.PathFinder.GoToPosition(targetPoint, slowAtTheEnd, 0.5f, getUpWithCheck);
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x002F5BCC File Offset: 0x002F3DCC
	public NavMeshPathStatus GoToPoint(Vector3 pos, bool slowAtTheEnd, float reachDist, bool getUpWithCheck = false, bool mustHaveWay = true, bool onlyShortTrie = false, bool force = false)
	{
		return this.MoverStateMachine.DefaultMoverState.PathFinder.GoToPosition(pos, slowAtTheEnd, reachDist, getUpWithCheck, mustHaveWay, onlyShortTrie, force, false);
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x002F5BFC File Offset: 0x002F3DFC
	public NavMeshPathStatus CurrentStateGoToPoint(Vector3 pos, bool slowAtTheEnd, float reachDist, bool getUpWithCheck = false, bool mustHaveWay = true, bool onlyShortTrie = false, bool force = false)
	{
		return this.MoverStateMachine.CurrentMoverState.PathFinder.GoToPosition(pos, slowAtTheEnd, reachDist, getUpWithCheck, mustHaveWay, onlyShortTrie, force, false);
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x0018C392 File Offset: 0x0018A592
	public void SetMoverState(EBotMoverState state)
	{
		this.MoverStateMachine.SetState(state);
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x0018C3A0 File Offset: 0x0018A5A0
	public Vector3 LastTargetPoint(float distCoef)
	{
		return this.ActualPathController.LastTargetPoint(distCoef);
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x0018C3AE File Offset: 0x0018A5AE
	public Vector3 PrevCorner()
	{
		return this.ActualPathController.PrevCorner;
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x0018C3BB File Offset: 0x0018A5BB
	public void DrawSelectedGizmosWay()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawLine(this.BotOwner_0.Transform.position, this.PositionOnWay);
		this.ActualPathController.DrawSelectedGizmosWay();
		this.ActualPathController.DrawSelectedGizmosLastWay();
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x0018C3F8 File Offset: 0x0018A5F8
	public void DebugDrawLastPath()
	{
		this.ActualPathController.DebugDrawLastWay();
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x002F5C2C File Offset: 0x002F3E2C
	public void RecalcWay()
	{
		if (this.ActualPathController.CurPath == null)
		{
			return;
		}
		GInterface9 targetPoint = this.ActualPathController.CurPath.TargetPoint;
		this.GoToPoint(targetPoint.Position, false, 1f, false, true, false, false);
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x0018C405 File Offset: 0x0018A605
	public virtual void CantFindWayErrorTraceLog()
	{
		this.Debuger.CantFindWayErrorTraceLog();
		this.DebugerWay.CantFindWayErrorTraceLog();
	}

	// Token: 0x0600202C RID: 8236
	public abstract bool CheckCornerIndexByReachDist(float distCur, Vector3 position);

	// Token: 0x0600202D RID: 8237
	public abstract void SetLastContex(float remainDist, Vector3 directionMove, Vector3 targetPos);

	// Token: 0x0600202E RID: 8238
	public abstract bool CheckIsOnPoint(Vector3 position);

	// Token: 0x0600202F RID: 8239 RVA: 0x002F5C70 File Offset: 0x002F3E70
	public EBotLinkResult SetPlayerToNavMesh(Vector3 castPoint)
	{
		EBotLinkResult ebotLinkResult = EBotLinkResult.fail;
		if (Time.time - this.LastGoodCastPointTime < 1f)
		{
			castPoint = new Vector3(castPoint.x, this.LastGoodCastPoint.y, castPoint.z);
		}
		Vector3? hitPos;
		if (this.method_8(castPoint, 0.4f, out hitPos))
		{
			this.LastGoodCastPoint = hitPos.Value;
			this.LastGoodCastPointTime = Time.time;
			ebotLinkResult = this.method_7(hitPos);
		}
		if (ebotLinkResult != EBotLinkResult.complete)
		{
			bool flag = this.method_6(castPoint, out ebotLinkResult);
			GClass810.DebugPoint(castPoint, Color.red, 0.3f, 1f, true);
			if (flag)
			{
				ebotLinkResult = EBotLinkResult.extraConnect;
				this.PrevLinkPos = castPoint;
				goto IL_257;
			}
			ebotLinkResult = EBotLinkResult.superFail;
			Vector3 position = this.BotOwner_0.Position;
			GClass369.DebugDrawArc(castPoint, this.PositionOnWay, 1.3f, 4f, Color.cyan);
			float magnitude = (castPoint - this.PositionOnWay).magnitude;
			this.method_9(castPoint);
			this.PositionOnWayInner = this.method_4(castPoint);
			this.BotOwner_0.Mover.AllowTeleport();
			this.BotOwner_0.Mover.Teleport(this.PositionOnWayInner);
			this.BotOwner_0.Mover.method_9(this.PositionOnWayInner);
			this.BotOwner_0.Brain.BaseBrain.CalcActionNextFrame();
			this.BotOwner_0.Mover.LocalAvoidance.DropOffset();
			this.BotOwner_0.Mover.InertionUpdateOnCoef(0f);
			this.PrevLinkPos = castPoint;
		}
		else
		{
			this.PrevLinkPos = castPoint;
			switch (ebotLinkResult)
			{
			case EBotLinkResult.complete:
			case EBotLinkResult.extraConnect:
				goto IL_257;
			case EBotLinkResult.fail:
			case EBotLinkResult.superFail:
				break;
			default:
				return ebotLinkResult;
			}
		}
		if (this.PrevPosLinkedTime_1 > 0.1f)
		{
			float magnitude2 = (this.PrevSuccessLinkedFrom_1 - castPoint).magnitude;
			if (DebugBotData.Instance != null)
			{
				bool useDebugData = DebugBotData.UseDebugData;
			}
			if (this.BotOwner_0.Mover.ActualPathController.TargetPoint != null)
			{
				this.BotOwner_0.Mover.GoToPoint(this.BotOwner_0.Mover.ActualPathController.TargetPoint.Value, false, -1f, false, true, false, false);
			}
			GClass810.DebugPoint(castPoint, 0.1f, 1.2f, true, Color.red);
			GClass810.DebugPoint(this.PrevSuccessLinkedFrom_1, 0.15f, 1.2f, true, Color.white);
			return ebotLinkResult;
		}
		return ebotLinkResult;
		IL_257:
		this.LinkedToNavmeshInitially = true;
		this.PrevSuccessLinkedFrom_1 = castPoint;
		this.PrevPosLinkedTime_1 = Time.time;
		return ebotLinkResult;
	}

	// Token: 0x06002030 RID: 8240 RVA: 0x002F5EF0 File Offset: 0x002F40F0
	public Vector3 method_4(Vector3 castPoint)
	{
		if (this.PrevSuccessLinkedFrom_1.sqrMagnitude > 0.1f)
		{
			Vector3 normalized = (this.BotOwner_0.Mover.ActualPathController.CurrentCornerPoint - this.BotOwner_0.Mover.ActualPathController.PrevCorner).normalized;
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(this.PrevSuccessLinkedFrom_1 + normalized, out navMeshHit, 100f, -1))
			{
				return this.PrevSuccessLinkedFrom_1 + normalized;
			}
			NavMeshHit navMeshHit2;
			if (NavMesh.SamplePosition(this.PrevSuccessLinkedFrom_1 + normalized * 2f, out navMeshHit2, 100f, -1))
			{
				return this.PrevSuccessLinkedFrom_1 + normalized * 2f;
			}
			NavMeshHit navMeshHit3;
			if (NavMesh.SamplePosition(castPoint, out navMeshHit3, 100f, -1))
			{
				return navMeshHit3.position;
			}
			NavMeshHit navMeshHit4;
			if (NavMesh.SamplePosition(castPoint + Vector3.up * 50f, out navMeshHit4, 100f, -1))
			{
				return navMeshHit4.position;
			}
		}
		else
		{
			NavMeshHit navMeshHit5;
			if (NavMesh.SamplePosition(castPoint, out navMeshHit5, 100f, -1))
			{
				return navMeshHit5.position;
			}
			NavMeshHit navMeshHit6;
			if (NavMesh.SamplePosition(castPoint + Vector3.up * 50f, out navMeshHit6, 100f, -1))
			{
				return navMeshHit6.position;
			}
		}
		return this.PositionOnWayInner;
	}

	// Token: 0x06002031 RID: 8241 RVA: 0x0018C41D File Offset: 0x0018A61D
	public virtual Vector3 InertionOffset()
	{
		return Vector3.zero;
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x0018C424 File Offset: 0x0018A624
	public float UseFuncAcceleration(float x)
	{
		return this.BotOwner_0.Settings.Curv.MoveStartCurv.Evaluate(x);
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x0018C441 File Offset: 0x0018A641
	public void method_5(Vector3 obj)
	{
	}

	// Token: 0x06002034 RID: 8244 RVA: 0x002F603C File Offset: 0x002F423C
	public bool method_6(Vector3 castPoint, out EBotLinkResult debugType)
	{
		Vector3? hitPos;
		if (Time.time - this.LastGoodCastPointTime < 1f && this.method_8(new Vector3(castPoint.x, this.LastGoodCastPoint.y, castPoint.z), 2f, out hitPos))
		{
			this.LastGoodCastPoint = hitPos.Value;
			this.LastGoodCastPointTime = Time.time;
			debugType = this.method_7(hitPos);
			return true;
		}
		debugType = EBotLinkResult.superFail;
		return false;
	}

	// Token: 0x06002035 RID: 8245 RVA: 0x0018C443 File Offset: 0x0018A643
	public EBotLinkResult method_7(Vector3? hitPos)
	{
		return this.method_9(hitPos.Value);
	}

	// Token: 0x06002036 RID: 8246 RVA: 0x002F60B0 File Offset: 0x002F42B0
	public bool method_8(Vector3 castPoint, float sampleRad, out Vector3? hitPos)
	{
		NavMeshHit navMeshHit;
		bool result = NavMesh.SamplePosition(castPoint, out navMeshHit, sampleRad, -1);
		if (navMeshHit.position.y - castPoint.y > 0.5f)
		{
			result = false;
		}
		hitPos = new Vector3?(navMeshHit.position);
		return result;
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x002F60FC File Offset: 0x002F42FC
	public EBotLinkResult method_9(Vector3 pos)
	{
		this.PositionOnWayCasted = pos;
		Vector3 vector = Vector3.zero;
		vector = this.InertionOffset() + this.LocalAvoidance.NotLinkedOffset;
		Vector3 posiblePos = this.PositionOnWayCasted + vector;
		EBotLinkResult ebotLinkResult = this.method_10(posiblePos, false);
		if (ebotLinkResult != EBotLinkResult.complete)
		{
			if (Time.time - this.PrevOffsetGoodCastedTime < 1f)
			{
				posiblePos = this.PositionOnWayCasted + this.PrevOffsetGoodCasted;
			}
			else
			{
				posiblePos = this.PositionOnWayCasted;
			}
			ebotLinkResult = this.method_10(posiblePos, true);
		}
		else
		{
			this.PrevOffsetGoodCasted = vector;
			this.PrevOffsetGoodCastedTime = Time.time;
		}
		float magnitude = vector.magnitude;
		float magnitude2 = (this.PositionOnWayCasted - this.BotOwner_0.Transform.position).magnitude;
		if (magnitude > 0f && ebotLinkResult == EBotLinkResult.complete)
		{
			float coef = magnitude2 / magnitude;
			this.LocalAvoidance.UpdateTotal(coef);
			this.InertionUpdateOnCoef(coef);
		}
		else
		{
			this.LocalAvoidance.UpdateTotal(0f);
			this.InertionUpdateOnCoef(0f);
			this.PrevOffsetGoodCasted = Vector3.zero;
		}
		NavGraphVoxelSimple voxelSafe = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafe(this.PositionOnWayInner, false);
		if (voxelSafe != this.LastVoxel)
		{
			this.LastVoxel.BotsInside.Remove(this.BotOwner_0);
			this.method_11(voxelSafe);
		}
		return ebotLinkResult;
	}

	// Token: 0x06002038 RID: 8248 RVA: 0x0018C452 File Offset: 0x0018A652
	public virtual void InertionUpdateOnCoef(float coef)
	{
	}

	// Token: 0x06002039 RID: 8249 RVA: 0x002F6254 File Offset: 0x002F4454
	public EBotLinkResult method_10(Vector3 posiblePos, bool withExtra)
	{
		if (posiblePos.IsAnyComponentNaN())
		{
			Debug.LogError("smt is nan");
			return EBotLinkResult.superFail;
		}
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(posiblePos, out navMeshHit, 0.2f, -1))
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(new Ray(navMeshHit.position, Vector3.down), out raycastHit, 0.2f, LayerMaskClass.PlayerCollisionsMask))
			{
				this.BotOwner_0.Transform.position = raycastHit.point;
				return EBotLinkResult.complete;
			}
			if (withExtra)
			{
				this.BotOwner_0.Transform.position = navMeshHit.position;
				Debug.DrawLine(navMeshHit.position, this.PositionOnWay_1, Color.blue, 5f);
				return EBotLinkResult.extraConnect;
			}
		}
		return EBotLinkResult.fail;
	}

	// Token: 0x0600203A RID: 8250 RVA: 0x0018C454 File Offset: 0x0018A654
	public void method_11(NavGraphVoxelSimple centerVoxel)
	{
		this.LastVoxel = centerVoxel;
		this.LastVoxel.BotsInside.Add(this.BotOwner_0);
	}

	// Token: 0x0600203B RID: 8251 RVA: 0x0018C473 File Offset: 0x0018A673
	public void AllowTeleport()
	{
		this.AllowTeleport = true;
	}

	// Token: 0x0600203C RID: 8252 RVA: 0x002F6300 File Offset: 0x002F4500
	public void method_12()
	{
		Vector3 position = this.BotOwner_0.Position;
		Vector3 vector = this.PrevSuccessLinkedFrom_1 - position;
		float sqrMagnitude = vector.sqrMagnitude;
		float num = 0.09f;
		if (!this.HasPathAndNoComplete || this.AllowTeleport || !this.LinkedToNavmeshInitially)
		{
			if (sqrMagnitude > 0.01f && this.Next < Time.time)
			{
				this.Next = Time.time + 0.3f;
				EBotLinkResult ebotLinkResult = this.SetPlayerToNavMesh(position);
				if (ebotLinkResult != EBotLinkResult.complete)
				{
					if (ebotLinkResult != EBotLinkResult.extraConnect)
					{
						this.Next = Time.time + 2f;
						goto IL_11D;
					}
				}
				this.LinkedToNavmeshInitially = true;
				this.PositionOnWayInner = this.BotOwner_0.Position;
				this.BotOwner_0.Mover.LocalAvoidance.DropOffset();
				IL_11D:
				this.AllowTeleport = false;
			}
			return;
		}
		if (vector.sqrMagnitude > num)
		{
			this.PositionOnWayInner = this.PrevSuccessLinkedFrom_1;
			this.BotOwner_0.Mover.method_9(this.PrevSuccessLinkedFrom_1);
		}
		if (sqrMagnitude > num * 4f && this.LinkedToNavmeshInitially)
		{
			this.PositionOnWayInner = this.PrevSuccessLinkedFrom_1;
			this.BotOwner_0.Mover.method_9(this.PrevSuccessLinkedFrom_1);
			return;
		}
	}

	// Token: 0x0600203D RID: 8253 RVA: 0x0018C47C File Offset: 0x0018A67C
	public void method_13()
	{
		this.ActualPathController.OnEndInteract();
	}

	// Token: 0x0600203E RID: 8254 RVA: 0x0018C489 File Offset: 0x0018A689
	public void method_14()
	{
		if (this.Pause)
		{
			this.Pause = (this.PauseEndTime > Time.time);
		}
	}

	// Token: 0x0600203F RID: 8255 RVA: 0x0018C4A6 File Offset: 0x0018A6A6
	public void method_15(float val)
	{
		this.Player.MovementContext.SprintSpeed = val;
	}

	// Token: 0x06002040 RID: 8256 RVA: 0x002F6434 File Offset: 0x002F4634
	public void method_16()
	{
		if (this.Pause || !this.ActualPathController.HavePath)
		{
			this.IsMoving = false;
			this.BotOwner_0.AimingManager.CurrentAiming.Move(0f);
			return;
		}
		if (!this.ActualPathController.CheckShouldMove())
		{
			this.IsMoving = false;
			this.BotOwner_0.AimingManager.CurrentAiming.Move(0f);
			return;
		}
		if (this.Sprinting && !this.NoSprint)
		{
			this.Player.EnableSprint(true);
		}
		this.CheckForRecalcPath();
		Vector3 vector = this.ActualPathController.CurrentCorner();
		Vector3 v = vector - this.PositionOnWayInner;
		this.StartSlowActivated = (this.StartSlowActivated && Time.time < this.EndSlowTime && this.Sprinting);
		if (this.StartSlowActivated)
		{
			float x = 1f - (this.EndSlowTime - Time.time) / 0.5f;
			float num = this.UseFuncAcceleration(x);
			this.method_15(num * 2f);
		}
		else
		{
			this.method_15(2f);
		}
		v.y = 0f;
		if (v.magnitude < 0.01f)
		{
			this.ActualPathController.IncCornerIndex();
			if (!this.ActualPathController.HavePath || this.ActualPathController.IsLast())
			{
				this.IsMoving = false;
				return;
			}
			vector = this.ActualPathController.CurrentCorner();
		}
		this.CurrentTargetPoint = vector;
		this.DirCurPoint_1 = this.CurrentTargetPoint - this.PositionOnWayInner;
		if (this.StartSlowActivated && !this.FirstTurnComplete_1)
		{
			if (!GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(v), this.BotOwner_0.LookDirection, 0.7071068f))
			{
				return;
			}
			this.FirstTurnComplete_1 = true;
			this.FirstTurnBigSpeed_1 = GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(v), this.BotOwner_0.LookDirection, 0f);
		}
		if (!this.CheckIsOnPoint(this.PositionOnWayInner))
		{
			return;
		}
		float num2;
		if (this.DirCurPoint_1.y < 0.5f)
		{
			num2 = Mathf.Sqrt(this.DirCurPoint_1.x * this.DirCurPoint_1.x + this.DirCurPoint_1.z * this.DirCurPoint_1.z);
		}
		else
		{
			num2 = Mathf.Sqrt(this.DirCurPoint_1.x * this.DirCurPoint_1.x + this.DirCurPoint_1.y * this.DirCurPoint_1.y + this.DirCurPoint_1.z * this.DirCurPoint_1.z);
		}
		if (!this.CheckCornerIndexByReachDist(num2, this.PositionOnWayInner))
		{
			return;
		}
		float playerRemainingDist = this.ActualPathController.PlayerRemainingDist;
		float speed = this.Player.Speed;
		Vector3 v2 = GClass855.NormalizeFastSelf(this.DirCurPoint_1);
		this.NormDirCurPoint = GClass855.NormalizeFastSelf(v2);
		this.BotOwner_0.Memory.botObserveData.SetVector(false);
		if (this.Sprinting)
		{
			if (!this.StartSlowActivated)
			{
				if (playerRemainingDist < 0.5f)
				{
					float time = playerRemainingDist / 0.5f;
					float num3 = this.BotOwner_0.Settings.Curv.MoveStartCurv.Evaluate(time);
					this.method_15(num3 * 2f);
				}
				else
				{
					this.Player.MovementContext.SprintSpeed = 2f;
				}
			}
		}
		else
		{
			float num4;
			if (this.ActualPathFinder.SlowAtTheEnd)
			{
				num4 = ((playerRemainingDist > this.BotOwner_0.Settings.FileSettings.Move.START_SLOW_DIST) ? this.Player.Speed : (playerRemainingDist / this.BotOwner_0.Settings.FileSettings.Move.SLOW_COEF));
			}
			else
			{
				num4 = ((playerRemainingDist > this.BotOwner_0.Settings.FileSettings.Move.BASESTART_SLOW_DIST) ? this.Player.Speed : (playerRemainingDist / this.BotOwner_0.Settings.FileSettings.Move.SLOW_COEF));
			}
			float speedDelta = num4 - speed;
			this.Player.ChangeSpeed(speedDelta);
		}
		this.BotOwner_0.AimingManager.CurrentAiming.Move(speed);
		this.IsMoving = true;
		this.Player.CharacterController.SetSteerDirection(this.NormDirCurPoint);
		this.SetLastContex(num2, this.DirCurPoint_1, this.CurrentTargetPoint);
		if (this.NextCheckVoxel < Time.time)
		{
			this.NextCheckVoxel = Time.time + 0.5f;
			this.BotOwner_0.AIData.SetPosToVoxel(this.PositionOnWayInner);
		}
		Vector2 direction = this.method_17();
		this.Player.Move(direction);
	}

	// Token: 0x06002041 RID: 8257 RVA: 0x0018C4B9 File Offset: 0x0018A6B9
	public virtual void CheckForRecalcPath()
	{
	}

	// Token: 0x06002042 RID: 8258 RVA: 0x002F68CC File Offset: 0x002F4ACC
	public Vector2 method_17()
	{
		Vector2 v = new Vector2(this.NormDirCurPoint.x, this.NormDirCurPoint.z);
		Vector3 vector = Quaternion.Euler(0f, 0f, this.Player.Rotation.x) * v;
		vector = GClass855.NormalizeFastSelf(vector);
		return new Vector2(vector.x, vector.y);
	}

	// Token: 0x06002043 RID: 8259 RVA: 0x002F693C File Offset: 0x002F4B3C
	public void method_18()
	{
		if (this.BotOwner_0.BotLay.IsLay)
		{
			return;
		}
		float num = Math.Abs(this.TargetPose - this.Player.PoseLevel);
		if (num >= 1E-45f)
		{
			Action<float> onPoseChange = this.OnPoseChange;
			if (onPoseChange != null)
			{
				onPoseChange(num);
			}
			this.Player.ChangePose(this.PoseSpeedChangeFactor * (this.TargetPose - this.Player.PoseLevel));
		}
	}

	// Token: 0x06002044 RID: 8260 RVA: 0x002F69B4 File Offset: 0x002F4BB4
	public void method_19()
	{
		if (this.BotOwner_0.DoorOpener.NearDoor)
		{
			this.DestMoveSpeed = 0.5f;
		}
		float num = this.DestMoveSpeed - this.Player.Speed;
		if (Math.Abs(num) >= 1E-45f)
		{
			this.Player.ChangeSpeed(num);
		}
	}

	// Token: 0x06002045 RID: 8261 RVA: 0x002F6A0C File Offset: 0x002F4C0C
	public virtual void Dispose()
	{
		this.LastVoxel.BotsInside.Remove(this.BotOwner_0);
		this.MoverStateMachine.CurrentMoverState.PathController.OnWayChanged -= this.WayChanged;
		this.BotOwner_0.DoorOpener.OnEndInteract -= this.method_13;
	}

	// Token: 0x06002046 RID: 8262 RVA: 0x0018C4BB File Offset: 0x0018A6BB
	public void SetPointOnWay(Vector3 point)
	{
		this.PositionOnWay_1 = point;
	}

	// Token: 0x06002047 RID: 8263 RVA: 0x0018C4C4 File Offset: 0x0018A6C4
	public Vector3[] GetWayPoints(int maxWayPoints)
	{
		return this.ActualPathController.GetWayPoints(maxWayPoints);
	}

	// Token: 0x06002048 RID: 8264 RVA: 0x0018C4D2 File Offset: 0x0018A6D2
	public bool TryRelacePathAround(Vector3 point, [CanBeNull] List<Vector3> subAvoids, out BotCurrentPathAbstractClass curPath)
	{
		return this.ActualPathController.TryReplacePathAround(point, subAvoids, out curPath);
	}

	// Token: 0x06002049 RID: 8265 RVA: 0x0018C4E2 File Offset: 0x0018A6E2
	public Vector3? FindPointFarThan(float dist, out int index)
	{
		return this.ActualPathController.FindPointFarThan(dist, out index);
	}

	// Token: 0x0600204A RID: 8266 RVA: 0x0018C4F1 File Offset: 0x0018A6F1
	public List<Vector3> GetCornersFromIndex(int index)
	{
		return this.ActualPathController.GetCornersFromIndex(index);
	}

	// Token: 0x0600204B RID: 8267 RVA: 0x0018C4FF File Offset: 0x0018A6FF
	public void Teleport(Vector3 rPosition)
	{
		this.AllowTeleport();
		this.BotOwner_0.GetPlayer.Teleport(rPosition, false);
		this.PositionOnWayInner = rPosition;
	}

	// Token: 0x040016EE RID: 5870
	public const float MaxSprintSpeed = 2f;

	// Token: 0x040016EF RID: 5871
	public const float SlowEndDist = 0.5f;

	// Token: 0x040016F0 RID: 5872
	public const float SlowPeriod = 0.5f;

	// Token: 0x040016F1 RID: 5873
	[NonSerialized]
	public const float MAX_DIST_OUT_OF_NAVMESH = 7f;

	// Token: 0x040016F2 RID: 5874
	[NonSerialized]
	public const float MAX_Y_DELTA_PER_STEP = 0.5f;

	// Token: 0x040016F3 RID: 5875
	public GClass492 LocalAvoidance;

	// Token: 0x040016F4 RID: 5876
	[NonSerialized]
	public Player Player;

	// Token: 0x040016F5 RID: 5877
	[NonSerialized]
	public Vector3 PositionOnWay_1 = Vector3.zero;

	// Token: 0x040016F6 RID: 5878
	[NonSerialized]
	public float LastError;

	// Token: 0x040016F7 RID: 5879
	[NonSerialized]
	public float LastTimePosChanged;

	// Token: 0x040016F8 RID: 5880
	[NonSerialized]
	public Vector3 LastPos;

	// Token: 0x040016F9 RID: 5881
	[NonSerialized]
	public Vector3 DirCurPoint_1 = Vector3.one;

	// Token: 0x040016FA RID: 5882
	[NonSerialized]
	public Vector3 CurrentTargetPoint = Vector3.one;

	// Token: 0x040016FB RID: 5883
	[NonSerialized]
	public float EndSlowTime;

	// Token: 0x040016FC RID: 5884
	[NonSerialized]
	public bool StartSlowActivated;

	// Token: 0x040016FD RID: 5885
	[NonSerialized]
	public bool FirstTurnComplete_1;

	// Token: 0x040016FE RID: 5886
	[NonSerialized]
	public bool FirstTurnBigSpeed_1;

	// Token: 0x040016FF RID: 5887
	[NonSerialized]
	public GClass548 MoverStateMachine;

	// Token: 0x04001700 RID: 5888
	[NonSerialized]
	public GClass496 DebugerWay;

	// Token: 0x04001701 RID: 5889
	[NonSerialized]
	public GClass496 Debuger;

	// Token: 0x04001702 RID: 5890
	[NonSerialized]
	public Vector3 OffsetCastUp = Vector3.up * 0.2f;

	// Token: 0x04001703 RID: 5891
	[NonSerialized]
	public float PoseSpeedChangeFactor = 0.2f;

	// Token: 0x04001704 RID: 5892
	[NonSerialized]
	public float PauseEndTime;

	// Token: 0x04001705 RID: 5893
	[NonSerialized]
	public float SprintStopEnd;

	// Token: 0x04001706 RID: 5894
	[NonSerialized]
	public float NextCheckVoxel;

	// Token: 0x04001707 RID: 5895
	[NonSerialized]
	public bool LinkedToNavmeshInitially;

	// Token: 0x04001708 RID: 5896
	[NonSerialized]
	public Vector3 PrevSuccessLinkedFrom_1;

	// Token: 0x04001709 RID: 5897
	[NonSerialized]
	public float PrevPosLinkedTime_1 = -1f;

	// Token: 0x0400170A RID: 5898
	[NonSerialized]
	public BotPathFinderClass PathFinder;

	// Token: 0x0400170B RID: 5899
	[NonSerialized]
	public Vector3 PrevSuccsesLinkedFrom;

	// Token: 0x0400170C RID: 5900
	[NonSerialized]
	public Vector3 PrevLinkPos;

	// Token: 0x0400170D RID: 5901
	[NonSerialized]
	public BotMoverDebugGameObject DebugHolder;

	// Token: 0x0400170E RID: 5902
	[NonSerialized]
	public Vector3 LastGoodCastPoint;

	// Token: 0x0400170F RID: 5903
	[NonSerialized]
	public float LastGoodCastPointTime;

	// Token: 0x04001710 RID: 5904
	[NonSerialized]
	public NavGraphVoxelSimple LastVoxel;

	// Token: 0x04001711 RID: 5905
	[NonSerialized]
	public Vector3 PositionOnWayCasted;

	// Token: 0x0400171B RID: 5915
	[NonSerialized]
	public Vector3 PrevFramePos;

	// Token: 0x0400171C RID: 5916
	[NonSerialized]
	public float PrevFrameTime;

	// Token: 0x0400171D RID: 5917
	[NonSerialized]
	public float LastTimeCheckNeedMove;

	// Token: 0x0400171E RID: 5918
	[NonSerialized]
	public Vector3 PrevOffsetGoodCasted;

	// Token: 0x0400171F RID: 5919
	[NonSerialized]
	public float PrevOffsetGoodCastedTime;

	// Token: 0x04001720 RID: 5920
	[NonSerialized]
	public const float RELINK_SDIST = 0.0025000002f;

	// Token: 0x04001721 RID: 5921
	[NonSerialized]
	public float Next;

	// Token: 0x04001722 RID: 5922
	[NonSerialized]
	public bool AllowTeleport = true;
}
