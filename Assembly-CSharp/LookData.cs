using System;
using EFT;
using UnityEngine;

// Token: 0x020003EE RID: 1006
public class LookData : GClass429
{
	// Token: 0x060020B8 RID: 8376 RVA: 0x0018CA8E File Offset: 0x0018AC8E
	public static LookData Create(BotOwner owner)
	{
		if (owner.Profile.Info.Settings.Role.IsInfected())
		{
			return new GClass499(owner);
		}
		return new LookData(owner);
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x0018CAB9 File Offset: 0x0018ACB9
	public LookData(BotOwner owner) : base(owner)
	{
		this.LOOK_TO_ENEMY_TIME = this.BotOwner_0.Settings.FileSettings.Look.LOOK_TO_ENEMY_TIME;
	}

	// Token: 0x060020BA RID: 8378 RVA: 0x0018CAF4 File Offset: 0x0018ACF4
	public void ResetUpdateTime()
	{
		if (this.NextCheckTimeSetLookHearing < 0.3f)
		{
			return;
		}
		this.NextCheckTimeSetLookHearing = 0.3f;
	}

	// Token: 0x060020BB RID: 8379 RVA: 0x0018CB0F File Offset: 0x0018AD0F
	public virtual bool IsLookPointExistAndValid(CustomNavigationPoint point)
	{
		return point != null;
	}

	// Token: 0x060020BC RID: 8380 RVA: 0x002F8AD0 File Offset: 0x002F6CD0
	public virtual void SetLookPointByHearing(CustomNavigationPoint closestPoint = null)
	{
		if ((this.BotOwner_0.Mover.CurrentState == EBotMoverState.NearDoor || this.BotOwner_0.DoorOpener.Interacting) && this.BotOwner_0.DoorOpener.HaveDoorToOpen)
		{
			Vector3 dir = this.BotOwner_0.DoorOpener.LookPoint - this.BotOwner_0.Position;
			dir.y = 0f;
			this.BotOwner_0.Steering.LookToDirection(dir);
			this.BotOwner_0.Steering.SetYAngle(0f);
			return;
		}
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
						vector = new Vector3?(this.UsePlaceForCheck(placeForCheck));
					}
				}
				else if (num < this.BotOwner_0.Settings.FileSettings.Look.LOOK_LAST_POSENEMY_IF_NO_DANGER_SEC)
				{
					vector = new Vector3?(enemyInfo.EnemyLastPosition - this.BotOwner_0.Position);
				}
			}
			if (vector == null && this.BotOwner_0.Memory.LastDamageDataActive && placeForCheck != null)
			{
				vector = new Vector3?(this.UsePlaceForCheck(placeForCheck));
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
					vector = new Vector3?(this.UsePlaceForCheck(placeForCheck));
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
					int num2 = this.LastSideSign;
					if (Time.time > this.NextCheckTimeSetLookAnotherSide && closestPoint != null)
					{
						float num3 = this.BotOwner_0.Settings.FileSettings.Look.WAIT_NEW__LOOK_SENSOR * (UnityEngine.Random.value + 0.5f);
						this.NextCheckTimeSetLookAnotherSide = Time.time + num3;
						if (num2 > 0)
						{
							num2 = -1;
						}
						else
						{
							num2 = 1;
						}
					}
					if (closestPoint != null && this.BotOwner_0.Memory.IsInCover)
					{
						CoverLevel coverLevel = closestPoint.CoverLevel;
						if (coverLevel != CoverLevel.Stay)
						{
							if (coverLevel - CoverLevel.Sit <= 1)
							{
								vector = new Vector3?(this.RotateWallBySide(closestPoint, num2));
							}
						}
						else
						{
							Vector3 b = -closestPoint.ToWallVector;
							b.y = 0f;
							float num4 = GClass856.Random(30f, 80f);
							if (GClass856.IsTrue100(50f))
							{
								num4 = -num4;
							}
							vector = new Vector3?(GClass855.RotateOnAngUp(b, num4));
							flag = false;
						}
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
						float num5 = Vector3.Angle(customNavigationPoint.LeftBorderLight, vector2);
						float num6 = Vector3.Angle(customNavigationPoint.RightBorderLight, vector2);
						bool flag5 = num > 0f && num < LocalBotSettingsProviderClass.Core.LOOK_ANYSIDE_BY_WALL_SEC_OF_ENEMY;
						if (num5 < num6 && (customNavigationPoint.CanLookLeft || flag5))
						{
							vector = new Vector3?(this.RotateWallBySide(customNavigationPoint, 1));
						}
						else if (customNavigationPoint.CanLookRight || flag5)
						{
							vector = new Vector3?(this.RotateWallBySide(customNavigationPoint, -1));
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
					vector = new Vector3?(this.RotateWallBySide(customNavigationPoint2, side));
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

	// Token: 0x060020BD RID: 8381 RVA: 0x002F9368 File Offset: 0x002F7568
	public Vector3 RotateWallBySide(CustomNavigationPoint covPoint, int side = 0)
	{
		Vector3 toWallVector = covPoint.ToWallVector;
		if (side == 0)
		{
			this.LastSideSign = -this.LastSideSign;
			side = this.LastSideSign;
		}
		int offset_LOOK_ALONG_WALL_ANG = this.BotOwner_0.Settings.FileSettings.Cover.OFFSET_LOOK_ALONG_WALL_ANG;
		int num = GClass856.RandomInclude(90 - offset_LOOK_ALONG_WALL_ANG, 90 + offset_LOOK_ALONG_WALL_ANG);
		return GClass855.RotateOnAngUp(toWallVector, (float)(side * num));
	}

	// Token: 0x060020BE RID: 8382 RVA: 0x002F93C8 File Offset: 0x002F75C8
	public Vector3 UsePlaceForCheck(PlaceForCheck palce)
	{
		Vector3 vector = palce.Position - this.BotOwner_0.MyHead.position;
		if (vector.magnitude < this.BotOwner_0.Settings.FileSettings.Look.DIST_NOT_TO_IGNORE_WALL)
		{
			return vector;
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(this.BotOwner_0.MyHead.position, vector), out raycastHit, this.BotOwner_0.Settings.FileSettings.Look.DIST_CHECK_WALL, LayerMaskClass.HighPolyWithTerrainMask))
		{
			return GClass369.Test4Sides(vector, this.BotOwner_0.MyHead.position);
		}
		return vector;
	}

	// Token: 0x04001759 RID: 5977
	[NonSerialized]
	public int LastSideSign = 1;

	// Token: 0x0400175A RID: 5978
	[NonSerialized]
	public float NextCheckTimeSetLookAnotherSide;

	// Token: 0x0400175B RID: 5979
	[NonSerialized]
	public float LOOK_TO_ENEMY_TIME = 10f;

	// Token: 0x0400175C RID: 5980
	[NonSerialized]
	public float NextCheckTimeSetLookHearing;
}
