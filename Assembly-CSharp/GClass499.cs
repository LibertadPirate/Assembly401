using System;
using EFT;
using UnityEngine;

// Token: 0x020003ED RID: 1005
public class GClass499 : LookData
{
	// Token: 0x060020B5 RID: 8373 RVA: 0x0018CA82 File Offset: 0x0018AC82
	public GClass499(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060020B6 RID: 8374 RVA: 0x0018CA8B File Offset: 0x0018AC8B
	public override bool IsLookPointExistAndValid(CustomNavigationPoint point)
	{
		return false;
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x002F834C File Offset: 0x002F654C
	public override void SetLookPointByHearing(CustomNavigationPoint closestPoint = null)
	{
		if (Time.time > this.NextCheckTimeSetLookHearing)
		{
			bool flag = true;
			this.NextCheckTimeSetLookHearing = Time.time + this.BotOwner_0.Settings.FileSettings.Look.WAIT_NEW_SENSOR * (UnityEngine.Random.value + 0.2f);
			Vector3? vector = null;
			float num = -1f;
			PlaceForCheck placeForCheck = this.BotOwner_0.BotsGroup.YoungestPlace(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Hearing.DIST_PLACE_TO_FIND_POINT, true);
			EnemyInfo enemyInfo = null;
			if (this.BotOwner_0.Memory.GoalEnemy != null && Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal < this.LOOK_TO_ENEMY_TIME)
			{
				enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
				if (this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeenReal < this.LOOK_TO_ENEMY_TIME)
				{
					enemyInfo = this.BotOwner_0.Memory.LastEnemy;
				}
			}
			if (enemyInfo != null)
			{
				num = Time.time - enemyInfo.TimeLastSeen;
				if (num < this.BotOwner_0.Settings.FileSettings.Cover.LOOK_LAST_ENEMY_POS_LONG && enemyInfo.Distance < this.BotOwner_0.Settings.FileSettings.Cover.LOOK_LAST_ENEMY_POS_DIST)
				{
					vector = new Vector3?(enemyInfo.CurrPosition - this.BotOwner_0.Position);
				}
				else if (num < this.BotOwner_0.Settings.FileSettings.Cover.LOOK_LAST_ENEMY_POS_MOVING)
				{
					if (num >= 1f && this.BotOwner_0.Memory.LastDamageDataActive)
					{
						vector = new Vector3?(this.BotOwner_0.Memory.LastDamageData.Postion - this.BotOwner_0.Position);
					}
					else
					{
						vector = new Vector3?(enemyInfo.EnemyLastPosition - this.BotOwner_0.Position);
					}
				}
				else if (this.BotOwner_0.Memory.LastDamageDataActive)
				{
					vector = new Vector3?(this.BotOwner_0.Memory.LastDamageData.Postion - this.BotOwner_0.Position);
				}
				else if (placeForCheck != null)
				{
					bool flag2 = false;
					if (Time.time - placeForCheck.CreatedTime >= this.BotOwner_0.Settings.FileSettings.Hearing.LOOK_ONLY_DANGER_DELTA || placeForCheck.Type == PlaceForCheckType.danger)
					{
						flag2 = true;
					}
					if (flag2)
					{
						flag = false;
						vector = new Vector3?(base.UsePlaceForCheck(placeForCheck));
					}
				}
				else if (num < this.BotOwner_0.Settings.FileSettings.Look.LOOK_LAST_POSENEMY_IF_NO_DANGER_SEC)
				{
					vector = new Vector3?(enemyInfo.EnemyLastPosition - this.BotOwner_0.Position);
				}
			}
			if (vector == null && this.BotOwner_0.Memory.LastDamageDataActive && placeForCheck != null)
			{
				vector = new Vector3?(base.UsePlaceForCheck(placeForCheck));
			}
			bool flag3 = enemyInfo != null && Time.time - enemyInfo.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Hearing.LOOK_ONLY_DANGER_DELTA;
			if (vector == null)
			{
				if (placeForCheck != null && flag3 && !placeForCheck.IsDanger)
				{
					placeForCheck = null;
				}
				if (placeForCheck != null && Time.time - placeForCheck.CreatedTime < this.BotOwner_0.Settings.FileSettings.Look.OLD_TIME_POINT)
				{
					vector = new Vector3?(base.UsePlaceForCheck(placeForCheck));
				}
			}
			if (closestPoint == null)
			{
				closestPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
			}
			if (vector == null)
			{
				if (this.BotOwner_0.Mover.IsMoving)
				{
					this.BotOwner_0.Steering.LookToMovingDirection();
				}
				else
				{
					int lastSideSign = this.LastSideSign;
					if (Time.time > this.NextCheckTimeSetLookAnotherSide && closestPoint != null)
					{
						float num2 = this.BotOwner_0.Settings.FileSettings.Look.WAIT_NEW__LOOK_SENSOR * (UnityEngine.Random.value + 0.5f);
						this.NextCheckTimeSetLookAnotherSide = Time.time + num2;
						if (lastSideSign > 0)
						{
						}
					}
					if (closestPoint != null)
					{
						bool isInCover = this.BotOwner_0.Memory.IsInCover;
					}
				}
			}
			if (vector == null && this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Mind.LAST_ENEMY_LOOK_TO)
			{
				vector = new Vector3?(this.BotOwner_0.Memory.LastEnemy.EnemyLastPosition - this.BotOwner_0.Transform.position);
			}
			if (vector != null && vector.Value.sqrMagnitude > 0.001f)
			{
				CustomNavigationPoint customNavigationPoint = closestPoint;
				if (enemyInfo == null && placeForCheck != null && placeForCheck.IsDanger)
				{
					flag = false;
				}
				bool flag4 = enemyInfo == null || Time.time - enemyInfo.TimeLastSeen > 20f;
				if (flag && customNavigationPoint != null && flag4 && (this.BotOwner_0.Transform.position - customNavigationPoint.Position).sqrMagnitude < LocalBotSettingsProviderClass.Core.CLOSE_TO_WALL_ROTATE_BY_WALL_SQRT && (customNavigationPoint.CoverLevel == CoverLevel.Stay || customNavigationPoint.StrategyType == PointWithNeighborType.both || customNavigationPoint.StrategyType == PointWithNeighborType.ambush))
				{
					Vector3 vector2 = GClass855.NormalizeFastSelf(vector.Value);
					Vector3 normalized = customNavigationPoint.ToWallVector.normalized;
					if (GClass855.IsAngLessNormalized(vector2, normalized, 0.5f) && customNavigationPoint.BordersLightHave)
					{
						float num3 = Vector3.Angle(customNavigationPoint.LeftBorderLight, vector2);
						float num4 = Vector3.Angle(customNavigationPoint.RightBorderLight, vector2);
						bool flag5 = num > 0f && num < LocalBotSettingsProviderClass.Core.LOOK_ANYSIDE_BY_WALL_SEC_OF_ENEMY;
						if (num3 < num4 && (customNavigationPoint.CanLookLeft || flag5))
						{
							vector = new Vector3?(base.RotateWallBySide(customNavigationPoint, 1));
						}
						else if (customNavigationPoint.CanLookRight || flag5)
						{
							vector = new Vector3?(base.RotateWallBySide(customNavigationPoint, -1));
						}
						else
						{
							vector = new Vector3?(GClass855.RotateOnAngUp(-customNavigationPoint.ToWallVector, GClass856.Random(-10f, 10f)));
						}
					}
				}
				this.BotOwner_0.Steering.LookToDirection(vector.Value);
				return;
			}
			CustomNavigationPoint customNavigationPoint2 = closestPoint;
			if (this.IsLookPointExistAndValid(customNavigationPoint2))
			{
				if ((this.BotOwner_0.Transform.position - customNavigationPoint2.Position).sqrMagnitude < LocalBotSettingsProviderClass.Core.CLOSE_TO_WALL_ROTATE_BY_WALL_SQRT)
				{
					int side = GClass856.RandomSing();
					vector = new Vector3?(base.RotateWallBySide(customNavigationPoint2, side));
					this.BotOwner_0.Steering.LookToDirection(vector.Value);
					return;
				}
				if (customNavigationPoint2.CoverLevel == CoverLevel.Stay)
				{
					vector = new Vector3?(GClass855.RotateOnAngUp(-customNavigationPoint2.ToWallVector, GClass856.Random(-10f, 10f)));
					this.BotOwner_0.Steering.LookToDirection(vector.Value);
					return;
				}
				this.BotOwner_0.Steering.LookToDirection(GClass856.RandomHorizontal(-1f, 1f));
				return;
			}
			else
			{
				this.BotOwner_0.Steering.LookToMovingDirection();
			}
		}
	}
}
