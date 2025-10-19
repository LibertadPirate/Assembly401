using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using NLog;
using UnityEngine;

// Token: 0x020003CA RID: 970
public class GClass542
{
	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x06001F33 RID: 7987 RVA: 0x0018BA71 File Offset: 0x00189C71
	// (set) Token: 0x06001F34 RID: 7988 RVA: 0x0018BA79 File Offset: 0x00189C79
	public bool Visible { get; set; }

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x06001F35 RID: 7989 RVA: 0x0018BA82 File Offset: 0x00189C82
	// (set) Token: 0x06001F36 RID: 7990 RVA: 0x0018BA8A File Offset: 0x00189C8A
	public EEnemyPartVisibleType VisibleType { get; set; }

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x06001F37 RID: 7991 RVA: 0x0018BA93 File Offset: 0x00189C93
	// (set) Token: 0x06001F38 RID: 7992 RVA: 0x0018BA9B File Offset: 0x00189C9B
	public bool HasLineOfSight { get; set; }

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06001F39 RID: 7993 RVA: 0x0018BAA4 File Offset: 0x00189CA4
	// (set) Token: 0x06001F3A RID: 7994 RVA: 0x0018BAAC File Offset: 0x00189CAC
	public ELookObstacleType BotToTargetObstacleType { get; set; }

	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x06001F3B RID: 7995 RVA: 0x0018BAB5 File Offset: 0x00189CB5
	// (set) Token: 0x06001F3C RID: 7996 RVA: 0x0018BABD File Offset: 0x00189CBD
	public float VisibilityDuration { get; set; }

	// Token: 0x17000529 RID: 1321
	// (get) Token: 0x06001F3D RID: 7997 RVA: 0x0018BAC6 File Offset: 0x00189CC6
	// (set) Token: 0x06001F3E RID: 7998 RVA: 0x0018BACE File Offset: 0x00189CCE
	public float ObstaclePenetrationDepth { get; set; }

	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x06001F3F RID: 7999 RVA: 0x0018BAD7 File Offset: 0x00189CD7
	// (set) Token: 0x06001F40 RID: 8000 RVA: 0x0018BADF File Offset: 0x00189CDF
	public byte ObstacleType { get; set; }

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x06001F41 RID: 8001 RVA: 0x0018BAE8 File Offset: 0x00189CE8
	// (set) Token: 0x06001F42 RID: 8002 RVA: 0x0018BAF0 File Offset: 0x00189CF0
	public float VisibilityLevel { get; set; }

	// Token: 0x06001F43 RID: 8003 RVA: 0x002F2E4C File Offset: 0x002F104C
	public void CalculatePartVisibility(BotOwner owner, EnemyPart enemyPart, LayerMask lookSensorMask, bool onSense, bool onSenceGreen, float addSensorDistance, float visibilityChangeSpeedK, float deltaTime)
	{
		this.method_4(owner, enemyPart, lookSensorMask, addSensorDistance, ref visibilityChangeSpeedK);
		this.Float_6 = visibilityChangeSpeedK;
		bool onSenceGreen2 = onSenceGreen || (this.Bool_2 && this.Bool_4);
		this.method_0(owner, onSense, onSenceGreen2, deltaTime, visibilityChangeSpeedK);
	}

	// Token: 0x06001F44 RID: 8004 RVA: 0x0018BAF9 File Offset: 0x00189CF9
	public bool IsFullDisappearForShoot(BotOwner owner)
	{
		return Time.time - this.Float_3 > owner.Settings.FileSettings.Look.GOAL_TO_FULL_DISSAPEAR_SHOOT;
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x002F2E98 File Offset: 0x002F1098
	public void method_0(BotOwner owner, bool onSence, bool onSenceGreen, float deltaTime, float visibilityChangeSpeedK = 1f)
	{
		this.VisibilityDuration = this.method_2(owner, deltaTime, onSence || onSenceGreen);
		this.VisibilityLevel = this.method_1(owner, visibilityChangeSpeedK, this.VisibilityDuration, deltaTime);
		if (this.Visible)
		{
			this.Float_3 = Time.time;
			if (this.VisibilityLevel <= 0f)
			{
				this.Visible = false;
			}
		}
		else if (this.VisibilityLevel >= 1f)
		{
			this.Visible = true;
		}
		this.VisibleType = this.method_3(onSence, onSenceGreen);
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x002F2F1C File Offset: 0x002F111C
	public float method_1(BotOwner owner, float visibilityChangeSpeedK, float visibleTime, float deltaTime)
	{
		float num = (visibleTime > 0f) ? (deltaTime * visibilityChangeSpeedK * owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED) : (-deltaTime * owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_DECREASE_SPEED);
		this.Float_4 = num;
		return Mathf.Clamp01(this.VisibilityLevel + num);
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x002F2F7C File Offset: 0x002F117C
	public float method_2(BotOwner owner, float deltaTime, bool isOnSenceAny)
	{
		if (this.HasLineOfSight)
		{
			return this.VisibilityDuration + deltaTime;
		}
		if (isOnSenceAny)
		{
			return this.VisibilityDuration + deltaTime;
		}
		if (this.VisibilityDuration > 0f && this.VisibilityDuration < owner.Settings.FileSettings.Look.POSIBLE_VISION_SPACE + Mathf.Epsilon)
		{
			return this.VisibilityDuration + deltaTime;
		}
		return 0f;
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x002F2FE4 File Offset: 0x002F11E4
	public EEnemyPartVisibleType method_3(bool onSence, bool onSenceGreen)
	{
		if (this.HasLineOfSight)
		{
			if (!this.Visible)
			{
				return this.VisibleType;
			}
			return EEnemyPartVisibleType.Visible;
		}
		else if (onSence)
		{
			if (!this.Visible)
			{
				return EEnemyPartVisibleType.NotVisible;
			}
			return EEnemyPartVisibleType.Sence;
		}
		else if (onSenceGreen)
		{
			if (!this.Visible)
			{
				return EEnemyPartVisibleType.NotVisible;
			}
			return EEnemyPartVisibleType.GreenSence;
		}
		else
		{
			if (!this.Visible)
			{
				return EEnemyPartVisibleType.NotVisible;
			}
			return EEnemyPartVisibleType.Sence;
		}
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x002F3034 File Offset: 0x002F1234
	public void method_4(BotOwner owner, EnemyPart part, LayerMask lookSensorMask, float addSensorDistance, ref float visibilityChangeSpeedK)
	{
		LookSensor lookSensor = owner.LookSensor;
		if (!lookSensor.IsPointInVisibleSector(part.Position))
		{
			this.BotToTargetHit = default(RaycastHit);
			this.HasLineOfSight = false;
			return;
		}
		Vector3 partRaycastTarget = part.GetPartRaycastTarget(this.HasLineOfSight, lookSensor.HeadPoint);
		Vector3 castDirection = partRaycastTarget - lookSensor.HeadPoint;
		float magnitude = castDirection.magnitude;
		if (lookSensor.VisibleDist + addSensorDistance < magnitude)
		{
			this.BotToTargetHit = default(RaycastHit);
			this.HasLineOfSight = false;
			return;
		}
		this.method_5(owner, lookSensorMask, lookSensor.HeadPoint, partRaycastTarget);
		this.method_6(owner, part.EnemyPlayer, lookSensor.HeadPoint, partRaycastTarget, castDirection, magnitude, ref visibilityChangeSpeedK);
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x002F30DC File Offset: 0x002F12DC
	public void method_5(BotOwner botOwner, LayerMask lookSensorMask, Vector3 sensorOrigin, Vector3 partRaycastTarget)
	{
		this.HasLineOfSight = !Physics.Linecast(sensorOrigin, partRaycastTarget, out this.BotToTargetHit, lookSensorMask);
		bool flag = !this.HasLineOfSight && GClass1458.Contains(LayerMaskClass.AI, this.BotToTargetHit.collider.gameObject.layer);
		Vector3 to = this.HasLineOfSight ? partRaycastTarget : this.BotToTargetHit.point;
		SphereCollider sphereCollider;
		Vector3 b;
		int int_;
		bool flag2 = botOwner.BotsController.BotSmokesVisionSystem.IsRayIntersectAnySmoke(sensorOrigin, to, out sphereCollider, out b, out int_);
		this.Int_0 = int_;
		this.SphereCollider_0 = (flag2 ? sphereCollider : null);
		if (flag2 && flag)
		{
			if (sensorOrigin.SqrDistance(b) < this.BotToTargetHit.distance * this.BotToTargetHit.distance)
			{
				this.BotToTargetObstacleType = GClass542.smethod_0(botOwner.BotsController.AILayerLookObstaclesCache, sphereCollider);
				return;
			}
			this.BotToTargetObstacleType = GClass542.smethod_0(botOwner.BotsController.AILayerLookObstaclesCache, this.BotToTargetHit.collider);
			return;
		}
		else
		{
			if (flag2)
			{
				this.BotToTargetObstacleType = GClass542.smethod_0(botOwner.BotsController.AILayerLookObstaclesCache, sphereCollider);
				return;
			}
			if (flag)
			{
				this.BotToTargetObstacleType = GClass542.smethod_0(botOwner.BotsController.AILayerLookObstaclesCache, this.BotToTargetHit.collider);
				return;
			}
			if (this.HasLineOfSight)
			{
				this.BotToTargetObstacleType = ((botOwner.AIData.FoliageIntersectionPercent >= 0.95f) ? ELookObstacleType.Tree : ELookObstacleType.None);
				return;
			}
			this.BotToTargetObstacleType = ELookObstacleType.None;
			return;
		}
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x002F3244 File Offset: 0x002F1444
	public static ELookObstacleType smethod_0(Dictionary<GameObject, ELookObstacleType> lookObstaclesCache, Collider hittedCollider)
	{
		if (hittedCollider.CompareTag("SmokeGrenade"))
		{
			return ELookObstacleType.Smoke;
		}
		GameObject gameObject = hittedCollider.gameObject;
		ELookObstacleType elookObstacleType;
		if (lookObstaclesCache.TryGetValue(gameObject, out elookObstacleType))
		{
			return elookObstacleType;
		}
		if (GClass1458.Contains(LayerMaskClass.Grass, gameObject.layer))
		{
			elookObstacleType = ELookObstacleType.Grass;
		}
		else if (GClass1458.Contains(LayerMaskClass.Foliage, gameObject.layer))
		{
			elookObstacleType = ELookObstacleType.Tree;
		}
		else
		{
			elookObstacleType = ELookObstacleType.None;
		}
		lookObstaclesCache.Add(gameObject, elookObstacleType);
		return elookObstacleType;
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x002F32AC File Offset: 0x002F14AC
	public void method_6(BotOwner botOwner, IPlayer enemyPlayer, Vector3 sensorOrigin, Vector3 raycastTargetPosition, Vector3 castDirection, float fullCastDistance, ref float visibilityChangeSpeedK)
	{
		if (this.BotToTargetObstacleType == ELookObstacleType.None)
		{
			this.ObstaclePenetrationDepth = 0f;
			this.ObstacleType = 0;
			this.Float_5 = 1f;
			this.Bool_2 = false;
			return;
		}
		ELookObstacleType botToTargetObstacleType = this.BotToTargetObstacleType;
		this.Bool_2 = (botToTargetObstacleType == ELookObstacleType.Grass || botToTargetObstacleType == ELookObstacleType.Tree || botToTargetObstacleType == ELookObstacleType.Smoke);
		float num = 0f;
		bool bool_ = false;
		switch (this.BotToTargetObstacleType)
		{
		case ELookObstacleType.Tree:
		{
			SphereCollider sphereCollider = this.BotToTargetHit.collider as SphereCollider;
			if (sphereCollider != null)
			{
				Vector3 center = sphereCollider.bounds.center;
				float radius = sphereCollider.radius * sphereCollider.transform.lossyScale.x;
				num = GClass542.smethod_1(center, radius, sensorOrigin, raycastTargetPosition, castDirection, fullCastDistance);
			}
			else
			{
				num = 1f;
			}
			break;
		}
		case ELookObstacleType.Grass:
			num = 0.6f;
			break;
		case ELookObstacleType.Smoke:
		{
			Vector3 center2 = this.SphereCollider_0.bounds.center;
			float num2 = this.SphereCollider_0.radius * this.SphereCollider_0.transform.lossyScale.x;
			num = GClass542.smethod_1(center2, num2, sensorOrigin, raycastTargetPosition, castDirection, fullCastDistance);
			bool_ = ((raycastTargetPosition - center2).sqrMagnitude <= num2 * num2);
			break;
		}
		}
		num = Mathf.Min(num, fullCastDistance);
		if (num < 0f)
		{
			num = 0f;
		}
		bool enemyFireFlareActive = false;
		if (enemyPlayer.AIData != null)
		{
			enemyFireFlareActive = enemyPlayer.AIData.GetFlare;
		}
		this.Float_5 = this.method_7(botOwner, enemyFireFlareActive, num, out this.Bool_4);
		visibilityChangeSpeedK *= this.Float_5;
		this.ObstaclePenetrationDepth = num;
		byte obstacleType;
		switch (this.BotToTargetObstacleType)
		{
		case ELookObstacleType.None:
			obstacleType = 0;
			break;
		case ELookObstacleType.Tree:
			obstacleType = 2;
			break;
		case ELookObstacleType.Grass:
			obstacleType = 1;
			break;
		case ELookObstacleType.Smoke:
			obstacleType = 3;
			break;
		default:
			obstacleType = this.ObstacleType;
			break;
		}
		this.ObstacleType = obstacleType;
		if (this.Bool_4 && this.BotToTargetObstacleType == ELookObstacleType.Smoke)
		{
			this.Bool_4 = bool_;
		}
		if (this.Bool_4 && this.BotToTargetObstacleType == ELookObstacleType.Tree && enemyPlayer.AIData != null)
		{
			Transform x = (this.BotToTargetHit.collider != null) ? this.BotToTargetHit.collider.transform.root : null;
			float foliageIntersectionPercent = enemyPlayer.AIData.FoliageIntersectionPercent;
			Transform currentFoliageRoot = enemyPlayer.AIData.CurrentFoliageRoot;
			bool flag = x != null && currentFoliageRoot != null && x == currentFoliageRoot;
			this.Bool_4 = (flag && foliageIntersectionPercent > 0f);
		}
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x002F3548 File Offset: 0x002F1748
	public static float smethod_1(Vector3 center, float radius, Vector3 segmentStart, Vector3 segmentEnd, Vector3 castDirection, float castLength)
	{
		if (castLength < Mathf.Epsilon)
		{
			return 0f;
		}
		float num = radius * radius;
		Vector3 lhs = segmentStart - center;
		Vector3 vector = segmentEnd - center;
		float sqrMagnitude = lhs.sqrMagnitude;
		float sqrMagnitude2 = vector.sqrMagnitude;
		bool flag = sqrMagnitude < num;
		bool flag2 = sqrMagnitude2 < num;
		if (flag && flag2)
		{
			return castLength;
		}
		Vector3 rhs = castDirection / castLength;
		float num2 = 2f * Vector3.Dot(lhs, rhs);
		float num3 = sqrMagnitude - num;
		float num4 = num2 * num2 - 4f * num3;
		if (flag)
		{
			float num5 = Mathf.Sqrt(num4);
			float num6 = (-num2 + num5) * 0.5f;
			if (num6 <= castLength)
			{
				return num6;
			}
			return castLength;
		}
		else if (flag2)
		{
			if (num3 > 0f && num4 < 0f)
			{
				return 0f;
			}
			float num7 = Mathf.Sqrt(num4);
			float num8 = (-num2 - num7) * 0.5f;
			float num9 = (num8 < 0f) ? 0f : num8;
			return castLength - num9;
		}
		else
		{
			if (num4 < 0f)
			{
				return 0f;
			}
			float num10 = Mathf.Sqrt(num4);
			float num11 = (-num2 - num10) * 0.5f;
			float num12 = (-num2 + num10) * 0.5f;
			float num13 = (num11 < 0f) ? 0f : ((num11 > castLength) ? castLength : num11);
			float num14 = (num12 < 0f) ? 0f : ((num12 > castLength) ? castLength : num12);
			if (num14 < num13)
			{
				return 0f;
			}
			return num14 - num13;
		}
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x002F36C8 File Offset: 0x002F18C8
	public float method_7(BotOwner botOwner, bool enemyFireFlareActive, float dist, out bool greenTransparent)
	{
		float num = enemyFireFlareActive ? botOwner.Settings.FileSettings.Look.MAX_VISION_GRASS_METERS_FLARE_OPT : botOwner.Settings.FileSettings.Look.MAX_VISION_GRASS_METERS_OPT;
		float num2 = 1f - num * dist;
		float num3 = 1f + dist * 1.5f;
		float num4 = num2 / num3;
		bool flag = true;
		if (num4 <= 0.001f)
		{
			num4 = 0.001f;
			flag = false;
		}
		else if (num4 > 1f)
		{
			num4 = 1f;
		}
		float num5 = 1f / Mathf.Max(num, 0.0001f);
		bool flag2 = dist >= num5 * 0.1f;
		greenTransparent = (flag && flag2);
		return num4;
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x002F376C File Offset: 0x002F196C
	public void AppendLogInfo(StringBuilder builder, LogLevel level)
	{
		if (level == LogLevel.Info)
		{
			builder.Append("vis:").Append(this.Visible.ToString().PadRight(5)).Append("|").Append("K:").Append(this.Float_6.ToString("F2", CultureInfo.InvariantCulture).PadLeft(5)).Append("|").Append("lvl:").Append(this.VisibilityLevel.ToString("F2", CultureInfo.InvariantCulture).PadLeft(5));
			return;
		}
		if (level == LogLevel.Debug)
		{
			builder.Append("vis:").Append(this.Visible.ToString().PadRight(5)).Append("|").Append("K:").Append(this.Float_6.ToString("F2", CultureInfo.InvariantCulture).PadLeft(5)).Append("|").Append("type:").Append(this.VisibleType.GetSymbol().PadRight(4)).Append("|").Append("lvl:").Append(this.VisibilityLevel.ToString("F2").PadLeft(5)).Append("|").Append("los:").Append(this.HasLineOfSight.ToString().PadRight(5)).Append("|").Append("obsT:").Append(((int)this.BotToTargetObstacleType).ToString().PadLeft(2)).Append("|").Append("grnK:").Append(this.Float_5.ToString("F1").PadLeft(3)).Append("|").Append("grens:").Append(this.Int_0.ToString().PadLeft(2));
			return;
		}
		if (level == LogLevel.Trace)
		{
			builder.Append("vis:").Append(this.Visible.ToString().PadRight(5)).Append("|").Append("K:").Append(this.Float_6.ToString("F2", CultureInfo.InvariantCulture).PadLeft(5)).Append("|").Append("type:").Append(this.VisibleType.GetSymbol().PadRight(4)).Append("|").Append("lvl:").Append(this.VisibilityLevel.ToString("F2").PadLeft(5)).Append("|").Append("Δ:").Append(this.Float_4.ToString("F2").PadLeft(5)).Append("|").Append("dur:").Append(this.VisibilityDuration.ToString("F1").PadLeft(4)).Append("|").Append("los:").Append(this.HasLineOfSight.ToString().PadRight(5)).Append("|").Append("obsT:").Append(((int)this.BotToTargetObstacleType).ToString().PadLeft(2)).Append("|").Append("green:").Append(this.Bool_2.ToString().PadRight(5)).Append("|").Append("grnK:").Append(this.Float_5.ToString("F1").PadLeft(3)).Append("|").Append("obsPenDep:").Append(this.ObstaclePenetrationDepth.ToString("F2").PadLeft(4)).Append("|").Append("grens:").Append(this.Int_0.ToString().PadLeft(2));
		}
	}

	// Token: 0x04001682 RID: 5762
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001683 RID: 5763
	[CompilerGenerated]
	[NonSerialized]
	public EEnemyPartVisibleType EenemyPartVisibleType_0;

	// Token: 0x04001684 RID: 5764
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001685 RID: 5765
	[CompilerGenerated]
	[NonSerialized]
	public ELookObstacleType ElookObstacleType_0;

	// Token: 0x04001686 RID: 5766
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001687 RID: 5767
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001688 RID: 5768
	[CompilerGenerated]
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x04001689 RID: 5769
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400168A RID: 5770
	public RaycastHit BotToTargetHit;

	// Token: 0x0400168B RID: 5771
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400168C RID: 5772
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400168D RID: 5773
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400168E RID: 5774
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400168F RID: 5775
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001690 RID: 5776
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001691 RID: 5777
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001692 RID: 5778
	[NonSerialized]
	public SphereCollider SphereCollider_0;

	// Token: 0x04001693 RID: 5779
	[NonSerialized]
	public float Float_6;
}
