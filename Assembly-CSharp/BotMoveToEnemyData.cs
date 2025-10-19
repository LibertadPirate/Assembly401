using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003E7 RID: 999
public class BotMoveToEnemyData : GClass429
{
	// Token: 0x0600208C RID: 8332 RVA: 0x0018C86F File Offset: 0x0018AA6F
	public BotMoveToEnemyData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600208D RID: 8333 RVA: 0x002F77C0 File Offset: 0x002F59C0
	public bool TryMoveToEnemy(Vector3 targetPoint)
	{
		Vector3 position;
		if (this.method_0(targetPoint, out position) && this.BotOwner_0.GoToPoint(position, true, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete)
		{
			return true;
		}
		Vector3 vector;
		if (!this.ShallRecalWay(out vector) && Time.time - this.BotOwner_0.Mover.LastPathSetTime < 10f)
		{
			return true;
		}
		if (this.BotOwner_0.GoToPoint(targetPoint, true, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete && this.BotOwner_0.Mover.TargetPoint != null)
		{
			Vector3 value = this.BotOwner_0.Mover.TargetPoint.Value;
			if ((targetPoint - value).magnitude < 2f)
			{
				return true;
			}
		}
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(targetPoint, out navMeshHit, 2.6f, -1) && this.BotOwner_0.GoToPoint(navMeshHit.position, false, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete)
		{
			return true;
		}
		List<CustomNavigationPoint> closePoints = this.BotOwner_0.BotsGroup.CoverPointMaster.GetClosePoints(targetPoint, this.BotOwner_0, 25f);
		if (closePoints.Count > 0)
		{
			CustomNavigationPoint customNavigationPoint = closePoints.RandomElement<CustomNavigationPoint>();
			if (customNavigationPoint != null && Mathf.Abs(customNavigationPoint.Position.y - targetPoint.y) < 1f && this.BotOwner_0.GoToPoint(customNavigationPoint.Position, true, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete)
			{
				return true;
			}
			customNavigationPoint = closePoints.RandomElement<CustomNavigationPoint>();
			if (customNavigationPoint != null && this.BotOwner_0.GoToPoint(customNavigationPoint.Position, true, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete)
			{
				return true;
			}
		}
		CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(targetPoint, 0f, false);
		return freeClosePoint != null && this.BotOwner_0.GoToPoint(freeClosePoint.Position, true, -1f, false, false, true, false, false) == NavMeshPathStatus.PathComplete;
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x002F799C File Offset: 0x002F5B9C
	public bool ShallRecalWay(out Vector3 lastPos)
	{
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			lastPos = Vector3.zero;
			return true;
		}
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			lastPos = Vector3.zero;
			return true;
		}
		Vector3? targetPoint = this.BotOwner_0.Mover.TargetPoint;
		if (targetPoint == null)
		{
			lastPos = Vector3.zero;
			return false;
		}
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		float sqrMagnitude = (targetPoint.Value - currPosition).sqrMagnitude;
		lastPos = targetPoint.Value;
		return sqrMagnitude > 4f;
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x002F7A50 File Offset: 0x002F5C50
	public bool method_0(Vector3 shootTargetPoint, out Vector3 curTargetPos)
	{
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			curTargetPos = Vector3.zero;
			return false;
		}
		if (this.BotOwner_0.Mover.TargetPoint != null)
		{
			curTargetPos = this.BotOwner_0.Mover.TargetPoint.Value;
			bool result;
			if (this.BotOwner_0.Memory.HaveEnemy)
			{
				result = GClass369.CanShoot(curTargetPos, this.BotOwner_0.Memory.GoalEnemy);
			}
			else
			{
				result = GClass369.CanShootToTarget(new ShootPointClass(shootTargetPoint + Vector3.up, 1f), curTargetPos, this.BotOwner_0.LookSensor.Mask, false);
			}
			return result;
		}
		curTargetPos = Vector3.zero;
		return false;
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x002F7B28 File Offset: 0x002F5D28
	public bool CanMoveTo(Vector3 position)
	{
		if (NavMesh.CalculatePath(this.BotOwner_0.Position, position, -1, this.Path))
		{
			NavMeshPathStatus status = this.Path.status;
			if (status == NavMeshPathStatus.PathComplete)
			{
				return true;
			}
			if (status == NavMeshPathStatus.PathPartial)
			{
				if (this.Path.corners.Length < 2)
				{
					return false;
				}
				Vector3 b = this.Path.corners[this.Path.corners.Length - 1];
				if ((position - b).magnitude < 2f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04001744 RID: 5956
	[NonSerialized]
	public const float SDIST_TOO_CLOSE = 4f;

	// Token: 0x04001745 RID: 5957
	[NonSerialized]
	public const float SMAPLE_DIST = 2.6f;

	// Token: 0x04001746 RID: 5958
	[NonSerialized]
	public const float TOOFAR_BASE_PATH_DIST = 2f;

	// Token: 0x04001747 RID: 5959
	[NonSerialized]
	public NavMeshPath Path = new NavMeshPath();
}
