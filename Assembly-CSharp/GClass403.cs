using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020001D2 RID: 466
public abstract class GClass403
{
	// Token: 0x06000AA1 RID: 2721 RVA: 0x0017CB2D File Offset: 0x0017AD2D
	public static void DrawBotOwnerGizmos(BotOwner owner)
	{
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00291654 File Offset: 0x0028F854
	public static void DrawBotOwnerGizmosSelected(BotOwner owner)
	{
		if (GClass403.Config.DrawDestinationPoint)
		{
			Gizmos.color = Color.yellow;
			GClass403.smethod_0(owner, 0.11f);
		}
		if (owner == null)
		{
			return;
		}
		if (owner.Mover == null)
		{
			return;
		}
		owner.Mover.OnDrawGizmosPrevWay();
		if (GClass403.Config.DrawVisionArrowSelected)
		{
			owner.EnemiesController.DrawGizmos();
		}
		if (GClass403.Config.LookSensorGizmoSelected)
		{
			owner.LookSensor.DrawGizmosSelected();
		}
		if (GClass403.Config.DrawVisionArrowSelected)
		{
			owner.Mover.DrawVisionLines();
		}
		if (GClass403.Config.DrawEnemiesLastPosSelected)
		{
			GClass403.smethod_1(owner);
		}
		if (GClass403.Config.DrawCellDataSelected)
		{
			owner.NearDoorData.DrawGizmosSelected();
		}
		if (GClass403.Config.DrawVoxel)
		{
			owner.AIData.DrawGizmosSelectedVoxel();
		}
		if (owner.Memory == null)
		{
			return;
		}
		owner.CoverSearchInfo.TryDrawGizmosLastSearchDebugByFull();
		owner.CoverSearchInfo.TryDrawGizmosLastSearchDebugClosest();
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in owner.EnemiesController.EnemyInfos)
		{
			Gizmos.color = Color.red;
			if (GClass403.Config.DrawCanShootLineSelected && keyValuePair.Value.CanShoot)
			{
				Gizmos.DrawLine(owner.Transform.position + Vector3.up * 1.5f, keyValuePair.Key.Transform.position + Vector3.up * 1.5f);
			}
			Gizmos.color = Color.yellow;
			if (GClass403.Config.DrawVisibleLineSelected && keyValuePair.Value.IsVisible)
			{
				Gizmos.DrawLine(owner.Transform.position + Vector3.up * 1.4f, keyValuePair.Key.Transform.position + Vector3.up * 1.4f);
			}
		}
		if (GClass403.Config.DrawPatrollingDataSelected)
		{
			owner.PatrollingData.DrawGizomsSelectedFromBot();
		}
		if (GClass403.Config.DrawBewareGrenadeSelected)
		{
			owner.BewareGrenade.DrawGizmosSelected();
		}
		if (owner.Transform != null && owner.Mover != null)
		{
			Vector3 vector = owner.Transform.position + Vector3.up * 1f;
			Vector3 to = vector + owner.Mover.NormDirCurPoint;
			Gizmos.color = Color.blue;
			if (GClass403.Config.DrawNormDirCurPointSelected)
			{
				Gizmos.DrawLine(vector, to);
			}
			Gizmos.color = Color.yellow;
			Vector3 realDestPoint = owner.Mover.RealDestPoint;
			Vector3 to2 = realDestPoint + Vector3.up * 2f;
			if (GClass403.Config.DrawRealDestinationPointSelected)
			{
				Gizmos.DrawLine(realDestPoint, to2);
			}
			if (GClass403.Config.DrawMoverWaySelected)
			{
				owner.Mover.DrawSelectedGizmosWay();
			}
			if (owner.Memory.GoalTarget.HavePlaceTarget())
			{
				Gizmos.color = Color.green;
				if (GClass403.Config.DrawGoalTargetPositionSelected)
				{
					Gizmos.DrawSphere(owner.Memory.GoalTarget.GoalTarget.Position, 0.3f);
				}
				if (GClass403.Config.DrawGoalTargetBasePointSelected)
				{
					Gizmos.DrawSphere(owner.Memory.GoalTarget.GoalTarget.BasePoint, 0.15f);
				}
			}
			if (owner.BotsGroup != null && GClass403.Config.DrawBotsGroupSelected)
			{
				foreach (PlaceForCheck placeForCheck in owner.BotsGroup.PlacesForCheck)
				{
					switch (placeForCheck.Type)
					{
					case PlaceForCheckType.simple:
						Gizmos.color = Color.magenta;
						Gizmos.DrawSphere(placeForCheck.BasePoint, 0.2f);
						Gizmos.DrawSphere(placeForCheck.Position, 0.07f);
						break;
					case PlaceForCheckType.danger:
						Gizmos.color = Color.red;
						Gizmos.DrawSphere(placeForCheck.BasePoint, 0.2f);
						Gizmos.DrawSphere(placeForCheck.Position, 0.07f);
						break;
					case PlaceForCheckType.suspicious:
						Gizmos.color = Color.yellow;
						Gizmos.DrawSphere(placeForCheck.BasePoint, 0.2f);
						Gizmos.DrawSphere(placeForCheck.Position, 0.07f);
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
			}
			return;
		}
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00291ADC File Offset: 0x0028FCDC
	public static void smethod_0(BotOwner owner, float rad)
	{
		if (owner.Destination == null)
		{
			return;
		}
		Gizmos.DrawSphere(owner.Destination.Value + Vector3.up * 0.15f, rad);
		Gizmos.DrawSphere(owner.Destination.Value + Vector3.up * 0.35f, rad);
		Gizmos.DrawSphere(owner.Destination.Value + Vector3.up * 0.55f, rad);
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00291B74 File Offset: 0x0028FD74
	public static void smethod_1(BotOwner owner)
	{
		if (DebugBotData.UseDebugData && GClass403.Config.DrawEnemiesLastPosSelected)
		{
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in owner.EnemiesController.EnemyInfos)
			{
				Vector3 enemyLastPositionReal = keyValuePair.Value.EnemyLastPositionReal;
				Vector3 enemyLastPosition = keyValuePair.Value.EnemyLastPosition;
				Gizmos.color = new Color(1f, 0.3f, 0f);
				Gizmos.DrawSphere(enemyLastPositionReal, 0.4f);
				Gizmos.color = new Color(0f, 0.3f, 1f);
				Gizmos.DrawSphere(enemyLastPosition, 0.4f);
			}
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0017CB2F File Offset: 0x0017AD2F
	public static GizmosConfig Config
	{
		get
		{
			return DebugBotData.Instance.Gizmos;
		}
	}
}
