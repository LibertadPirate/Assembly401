using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200015B RID: 347
public abstract class GClass208 : GClass200<GClass29>
{
	// Token: 0x060008CF RID: 2255 RVA: 0x00289C0C File Offset: 0x00287E0C
	public GClass208(BotOwner bot, float enemyMinDist) : base(bot)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_6), false);
		this.Float_2 = enemyMinDist * enemyMinDist;
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0017B3A7 File Offset: 0x001795A7
	public override void UpdateNodeByBrain(GClass29 data)
	{
		base.method_0(true);
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.SetPose(1f);
		this.method_5(data);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00289C5C File Offset: 0x00287E5C
	public void method_5(GClass29 data)
	{
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			GClass369.DebugDrawArc(this.BotOwner_0.Memory.CurCustomCoverPoint.Position, this.BotOwner_0.Position, 4f, Time.deltaTime, Color.magenta);
		}
		EStealthMove estealthMove_ = this.EstealthMove_0;
		if (estealthMove_ != EStealthMove.normal)
		{
			if (estealthMove_ != EStealthMove.toSide)
			{
				return;
			}
			if (this.BotOwner_0.SDistTo(this.CustomNavigationPoint_0.Position) < 1f)
			{
				this.method_7(EStealthMove.normal);
			}
			GClass369.DebugDrawArc(this.CustomNavigationPoint_0.Position, this.BotOwner_0.Position, 4f, Time.deltaTime, Color.yellow);
		}
		else
		{
			if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
			{
				this.Gclass25_0.Update();
				return;
			}
			if (this.method_9(data))
			{
				return;
			}
			if (this.Float_1 < Time.time)
			{
				this.Float_1 = Time.time + 4f;
				this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint);
			}
			if (this.BotOwner_0.SDistTo(this.BotOwner_0.Memory.CurCustomCoverPoint.Position) < 1f)
			{
				this.BotOwner_0.Memory.ComeToPoint();
				this.BotOwner_0.StopMove();
				return;
			}
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x00289DB8 File Offset: 0x00287FB8
	public void method_6()
	{
		this.BotOwner_0.BotLight.TurnOff(true, false);
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotAttackManager.PointToGo();
		if (customNavigationPoint != null)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
			this.BotOwner_0.GoToPoint(customNavigationPoint);
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00289E10 File Offset: 0x00288010
	public void method_7(EStealthMove eStealthMove)
	{
		if (this.EstealthMove_0 == eStealthMove)
		{
			return;
		}
		this.EstealthMove_0 = eStealthMove;
		if (eStealthMove == EStealthMove.normal)
		{
			this.method_8();
			return;
		}
		if (eStealthMove != EStealthMove.toSide)
		{
			return;
		}
		this.BotOwner_0.GoToPoint(this.CustomNavigationPoint_0.Position, true, -1f, false, true, true, false, false);
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00289E60 File Offset: 0x00288060
	public void method_8()
	{
		this.Float_0 = Time.time + 4f;
		this.BotOwner_0.SetPose(1f);
		if (!this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.Owner == this.BotOwner_0.Id)
		{
			if ((this.BotOwner_0.Position - this.BotOwner_0.Memory.CurCustomCoverPoint.Position).sqrMagnitude > 1f)
			{
				this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint);
				return;
			}
			if (!this.BotOwner_0.Memory.ComeToPoint())
			{
				this.BotOwner_0.BotAttackManager.UpdateNextTick();
			}
		}
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00289F48 File Offset: 0x00288148
	public bool method_9(GClass29 data)
	{
		GClass208.Class117 @class = new GClass208.Class117();
		@class.gclass208_0 = this;
		Vector3 position = this.BotOwner_0.Memory.CurCustomCoverPoint.Position;
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 3f;
			float num = this.BotOwner_0.DistTo(position);
			@class.enemy = this.BotOwner_0.Memory.GoalEnemy;
			if (num < @class.enemy.Distance)
			{
				return false;
			}
			Vector3 pos;
			if (data != null)
			{
				pos = data.FlankPoint;
			}
			else
			{
				Vector3 projectionPoint = GClass369.GetProjectionPoint(@class.enemy.CurrPosition, this.BotOwner_0.Position, position);
				float magnitude = (projectionPoint - this.BotOwner_0.Position).magnitude;
				Vector3 a = GClass855.NormalizeFastSelf(@class.enemy.CurrPosition - projectionPoint);
				pos = projectionPoint - a * magnitude;
				float magnitude2 = (projectionPoint - position).magnitude;
				if (num < magnitude2)
				{
					return false;
				}
			}
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
			if (closestPoint != null)
			{
				float magnitude3 = (closestPoint.Position - this.BotOwner_0.Position).magnitude;
				if (num < magnitude3)
				{
					return false;
				}
				NavMeshPath navMeshPath = new NavMeshPath();
				NavMesh.CalculatePath(closestPoint.Position, this.BotOwner_0.Position, -1, navMeshPath);
				if (navMeshPath.status != NavMeshPathStatus.PathComplete)
				{
					return false;
				}
				if (navMeshPath.CalculatePathLength() > magnitude3 * 2f)
				{
					return false;
				}
				float magnitude4 = (position - closestPoint.Position).magnitude;
				if (magnitude4 > num * 1.5f)
				{
					return false;
				}
				NavMesh.CalculatePath(position, closestPoint.Position, -1, navMeshPath);
				if (navMeshPath.status != NavMeshPathStatus.PathComplete)
				{
					return false;
				}
				if (navMeshPath.CalculatePathLength() > magnitude4 * 2f)
				{
					return false;
				}
				this.CustomNavigationPoint_0 = closestPoint;
				Debug.DrawRay(closestPoint.Position, Vector3.up * 30f, Color.red, 10f);
				Debug.DrawRay(position, Vector3.up * 30f, Color.magenta, 10f);
				this.method_7(EStealthMove.toSide);
				this.Float_0 = Time.time + 13f;
				return true;
			}
		}
		return false;
	}

	// Token: 0x040007B7 RID: 1975
	[NonSerialized]
	public NavMeshPath NavMeshPath_0 = new NavMeshPath();

	// Token: 0x040007B8 RID: 1976
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040007B9 RID: 1977
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007BA RID: 1978
	[NonSerialized]
	public float Float_1;

	// Token: 0x040007BB RID: 1979
	[NonSerialized]
	public EStealthMove EstealthMove_0;

	// Token: 0x040007BC RID: 1980
	[NonSerialized]
	public float Float_2 = 400f;

	// Token: 0x040007BD RID: 1981
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x02002220 RID: 8736
	[CompilerGenerated]
	public class Class117
	{
		// Token: 0x06010D85 RID: 68997 RVA: 0x00644704 File Offset: 0x00642904
		public bool method_0(GroupPoint arg)
		{
			return (arg.Position - this.enemy.CurrPosition).sqrMagnitude > this.gclass208_0.Float_2;
		}

		// Token: 0x0400D004 RID: 53252
		public GClass208 gclass208_0;

		// Token: 0x0400D005 RID: 53253
		public EnemyInfo enemy;
	}
}
