using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003E0 RID: 992
public class GClass494 : BotMover
{
	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x0600205F RID: 8287 RVA: 0x0018C5E0 File Offset: 0x0018A7E0
	public override bool IsImpostorWorks
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x06002060 RID: 8288 RVA: 0x0018C5E8 File Offset: 0x0018A7E8
	public override bool Blocked
	{
		get
		{
			return this.CollisionFlags_0 > CollisionFlags.None;
		}
	}

	// Token: 0x06002061 RID: 8289 RVA: 0x002F6EFC File Offset: 0x002F50FC
	public GClass494(BotOwner owner, Player player, AICoversData covers) : base(owner, player, covers)
	{
		this.Gclass497_0 = new GClass497(owner);
		GClass548 moverStateMachine = this.MoverStateMachine;
		moverStateMachine.OnStateChanged = (Action<GClass547>)Delegate.Combine(moverStateMachine.OnStateChanged, new Action<GClass547>(this.method_22));
	}

	// Token: 0x06002062 RID: 8290 RVA: 0x0018C5F3 File Offset: 0x0018A7F3
	public override void InertionUpdateOnCoef(float coef)
	{
		this.Gclass497_0.UpdateOnCoef(coef);
	}

	// Token: 0x06002063 RID: 8291 RVA: 0x002F6F50 File Offset: 0x002F5150
	public override void Activate()
	{
		base.Activate();
		this.Gclass497_0.Activate(base.ActualPathController);
		this.Player.MovementContext.OnMotionApplied += this.method_21;
		base.ActualPathController.OnWayChanged += this.method_20;
	}

	// Token: 0x06002064 RID: 8292 RVA: 0x0018C601 File Offset: 0x0018A801
	public void method_20(bool havePrevWay)
	{
		if (base.ActualPathController.CurPath == null)
		{
			return;
		}
		if (!havePrevWay)
		{
			base.PositionOnWayInner = this.BotOwner_0.Position;
		}
	}

	// Token: 0x06002065 RID: 8293 RVA: 0x0018C625 File Offset: 0x0018A825
	public override void OnDrawGizmosPrevWay()
	{
		base.OnDrawGizmosPrevWay();
	}

	// Token: 0x06002066 RID: 8294 RVA: 0x0018C62D File Offset: 0x0018A82D
	public override bool CheckCornerIndexByReachDist(float distCur, Vector3 position)
	{
		return true;
	}

	// Token: 0x06002067 RID: 8295 RVA: 0x002F6FA8 File Offset: 0x002F51A8
	public override void SetLastContex(float remainDist, Vector3 directionMove, Vector3 targetPos)
	{
		this.Gclass545_0.DirectionMove = GClass855.NormalizeFastSelf(directionMove);
		this.Gclass545_0.RemainDist = remainDist;
		this.Gclass545_0.TargetPos = targetPos;
		if (!base.ActualPathController.IsLast())
		{
			this.Gclass545_0.NextTargetPath = base.ActualPathController.CurPath;
		}
		else
		{
			this.Gclass545_0.NextTargetPath = null;
		}
		this.Gclass545_0.PrevPosPlayer = this.BotOwner_0.Position;
		this.Gclass545_0.PrevPosWay = base.PositionOnWayInner;
		this.Gclass545_0.Used = false;
	}

	// Token: 0x06002068 RID: 8296 RVA: 0x002F7044 File Offset: 0x002F5244
	public override bool CheckIsOnPoint(Vector3 position)
	{
		if (this.DirCurPoint_1.x == 0f && this.DirCurPoint_1.z == 0f)
		{
			base.ActualPathController.IncCornerIndex();
			if (base.ActualPathController.IsLast())
			{
				return false;
			}
			this.CurrentTargetPoint = base.ActualPathController.CurrentCorner();
			this.DirCurPoint_1 = this.CurrentTargetPoint - position;
		}
		return true;
	}

	// Token: 0x06002069 RID: 8297 RVA: 0x002F70B8 File Offset: 0x002F52B8
	public void method_21(CollisionFlags flags, Vector3 deltaMove)
	{
		this.Bool_0 = false;
		this.CollisionFlags_0 = flags;
		if (!base.ActualPathController.HavePath)
		{
			return;
		}
		this.Bool_0 = true;
		float num = deltaMove.magnitude;
		if (num > 0.3f)
		{
			num = 0.3f;
		}
		Vector3 vector = base.PositionOnWayInner;
		if (!this.Gclass545_0.Used)
		{
			this.Gclass545_0.Used = true;
			if (this.Gclass545_0.RemainDist < num)
			{
				if (this.Gclass545_0.NextTargetPath != null)
				{
					int num2 = this.Gclass545_0.NextTargetPath.CurIndex + 1;
					if (num2 > 0)
					{
						float num3 = num - this.Gclass545_0.RemainDist;
						for (int i = num2; i < this.Gclass545_0.NextTargetPath.Length; i++)
						{
							Vector3 point = this.Gclass545_0.NextTargetPath.GetPoint(i);
							Vector3 point2 = this.Gclass545_0.NextTargetPath.GetPoint(i - 1);
							Vector3 v = point - point2;
							float magnitude = v.magnitude;
							base.ActualPathController.IncCornerIndex();
							if (num3 < magnitude)
							{
								float d = num3;
								Vector3 a = GClass855.NormalizeFastSelf(v);
								Vector3 b = d * a;
								vector = point2 + b;
								break;
							}
							num3 -= magnitude;
							if (i == this.Gclass545_0.NextTargetPath.Length - 1)
							{
								vector = point;
								break;
							}
						}
					}
					else if (!base.ActualPathController.IsLast())
					{
						base.ActualPathController.IncCornerIndex();
					}
				}
			}
			else
			{
				Vector3 b2 = this.Gclass545_0.DirectionMove * num;
				vector = base.PositionOnWayInner + b2;
			}
		}
		if (base.HasPathAndNoComplete)
		{
			Vector3 realDelta = vector - base.PositionOnWayInner;
			vector = this.Gclass497_0.AddToInertion(realDelta, base.PositionOnWayInner);
		}
		base.PositionOnWayInner = vector;
		EBotLinkResult debugType = base.SetPlayerToNavMesh(base.PositionOnWay);
		Vector3 startPos = base.PositionOnWayInner + Vector3.up * 0.3f;
		this.Debuger.AddDebugPos(debugType, startPos, this.BotOwner_0.Position, base.PositionOnWayInner);
	}

	// Token: 0x0600206A RID: 8298 RVA: 0x0018C630 File Offset: 0x0018A830
	public override Vector3 InertionOffset()
	{
		if (base.ActualPathController.HavePath)
		{
			return this.Gclass497_0.GetOffset();
		}
		return Vector3.zero;
	}

	// Token: 0x0600206B RID: 8299 RVA: 0x002F72D8 File Offset: 0x002F54D8
	public override void Dispose()
	{
		this.Gclass497_0.Dispose();
		base.ActualPathController.OnWayChanged -= this.method_20;
		this.Player.MovementContext.OnMotionApplied -= this.method_21;
		base.Dispose();
	}

	// Token: 0x0600206C RID: 8300 RVA: 0x0018C650 File Offset: 0x0018A850
	[CompilerGenerated]
	public void method_22(GClass547 x)
	{
		this.Gclass497_0.Activate(base.ActualPathController);
	}

	// Token: 0x0400172D RID: 5933
	[NonSerialized]
	public GClass545 Gclass545_0 = new GClass545();

	// Token: 0x0400172E RID: 5934
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400172F RID: 5935
	[NonSerialized]
	public CollisionFlags CollisionFlags_0;

	// Token: 0x04001730 RID: 5936
	[NonSerialized]
	public GClass497 Gclass497_0;

	// Token: 0x04001731 RID: 5937
	[NonSerialized]
	public const float Float_0 = 0.3f;
}
