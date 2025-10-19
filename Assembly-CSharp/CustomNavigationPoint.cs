using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200012E RID: 302
[Serializable]
public class CustomNavigationPoint : IPositionPoint, IAICorePointLink
{
	// Token: 0x17000215 RID: 533
	// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0017A970 File Offset: 0x00178B70
	public GroupPoint GroupPoint
	{
		get
		{
			return this.GroupPoint_1;
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0017A978 File Offset: 0x00178B78
	public PointWithNeighborType StrategyType
	{
		get
		{
			return this.GroupPoint_1.PointWithNeighborType;
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0017A985 File Offset: 0x00178B85
	public int Id
	{
		get
		{
			return this.GroupPoint_1.Id;
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0017A992 File Offset: 0x00178B92
	public Vector3 AltPosition
	{
		get
		{
			return this.GroupPoint_1.AltPosition.Value;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0017A9A4 File Offset: 0x00178BA4
	public bool HaveAltPosition
	{
		get
		{
			return this.GroupPoint_1.AltPosition != null;
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x060007FA RID: 2042 RVA: 0x0017A9B6 File Offset: 0x00178BB6
	public Vector3 BasePosition
	{
		get
		{
			return this.GroupPoint_1.Position;
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x060007FB RID: 2043 RVA: 0x0017A9C3 File Offset: 0x00178BC3
	public Vector3 ToWallVector
	{
		get
		{
			return this.GroupPoint_1.WallDirection;
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x060007FC RID: 2044 RVA: 0x0017A9D0 File Offset: 0x00178BD0
	public Vector3 FirePosition
	{
		get
		{
			return this.GroupPoint_1.FirePosition;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x060007FD RID: 2045 RVA: 0x0017A9DD File Offset: 0x00178BDD
	public BotTiltType TiltType
	{
		get
		{
			return this.GroupPoint_1.TiltType;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x060007FE RID: 2046 RVA: 0x0017A9EA File Offset: 0x00178BEA
	public CoverLevel CoverLevel
	{
		get
		{
			return this.GroupPoint_1.CoverLevel;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x060007FF RID: 2047 RVA: 0x0017A9F7 File Offset: 0x00178BF7
	public CoverPointDefenceInfo DefenceInfo
	{
		get
		{
			return this.GroupPoint_1.DefenceInfo;
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000800 RID: 2048 RVA: 0x0017AA04 File Offset: 0x00178C04
	public bool BordersLightHave
	{
		get
		{
			return this.GroupPoint_1.BordersLightHave;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000801 RID: 2049 RVA: 0x0017AA11 File Offset: 0x00178C11
	public Vector3 LeftBorderLight
	{
		get
		{
			return this.GroupPoint_1.LeftBorderLight;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x0017AA1E File Offset: 0x00178C1E
	public Vector3 RightBorderLight
	{
		get
		{
			return this.GroupPoint_1.RightBorderLight;
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000803 RID: 2051 RVA: 0x0017AA2B File Offset: 0x00178C2B
	public bool AlwaysGood
	{
		get
		{
			return this.GroupPoint_1.AlwaysGood;
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000804 RID: 2052 RVA: 0x0017AA38 File Offset: 0x00178C38
	public bool CanLookLeft
	{
		get
		{
			return this.GroupPoint_1.CanLookLeft;
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000805 RID: 2053 RVA: 0x0017AA45 File Offset: 0x00178C45
	public bool CanLookRight
	{
		get
		{
			return this.GroupPoint_1.CanLookRight;
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000806 RID: 2054 RVA: 0x0017AA52 File Offset: 0x00178C52
	public int HideLevel
	{
		get
		{
			return this.GroupPoint_1.HideLevel;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000807 RID: 2055 RVA: 0x0017AA5F File Offset: 0x00178C5F
	public int PlaceId
	{
		get
		{
			return this.GroupPoint_1.PlaceId;
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000808 RID: 2056 RVA: 0x0017AA6C File Offset: 0x00178C6C
	public int IdPoint
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000809 RID: 2057 RVA: 0x0017AA74 File Offset: 0x00178C74
	public Vector3 Position
	{
		get
		{
			return this.BasePosition;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x0600080A RID: 2058 RVA: 0x0017AA7C File Offset: 0x00178C7C
	public EnvironmentType EnvironmentType
	{
		get
		{
			return this.GroupPoint_1.EnvironmentType;
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x0600080B RID: 2059 RVA: 0x0017AA89 File Offset: 0x00178C89
	public bool IsGoodInsideBuilding
	{
		get
		{
			return this.GroupPoint_1.IsGoodInsideBuilding;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x0600080C RID: 2060 RVA: 0x0017AA96 File Offset: 0x00178C96
	// (set) Token: 0x0600080D RID: 2061 RVA: 0x0017AA9E File Offset: 0x00178C9E
	public float CoveringWeight
	{
		get
		{
			return this.CoveringWeight_1;
		}
		set
		{
			this.CoveringWeight_1 = value;
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x0600080E RID: 2062 RVA: 0x0017AAA7 File Offset: 0x00178CA7
	public bool IsSpotted
	{
		get
		{
			return this.GroupPoint_1.IsSpotted;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x0600080F RID: 2063 RVA: 0x0017AAB4 File Offset: 0x00178CB4
	// (set) Token: 0x06000810 RID: 2064 RVA: 0x0017AABC File Offset: 0x00178CBC
	public float BaseWeight
	{
		get
		{
			return this.StartBaseWeight;
		}
		set
		{
			if (value <= 1f)
			{
				this.StartBaseWeight = 1f;
				return;
			}
			this.StartBaseWeight = value;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000811 RID: 2065 RVA: 0x0017AAD9 File Offset: 0x00178CD9
	public ECoverPointSpecial Special
	{
		get
		{
			return this.GroupPoint_1.Special;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000812 RID: 2066 RVA: 0x0017AAE6 File Offset: 0x00178CE6
	public int EnvironmentId
	{
		get
		{
			return this.GroupPoint_1.IdEnvironment;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000813 RID: 2067 RVA: 0x0017AAF3 File Offset: 0x00178CF3
	public CoverType CoverType
	{
		get
		{
			return this.GroupPoint_1.CoverType;
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000814 RID: 2068 RVA: 0x0017AB00 File Offset: 0x00178D00
	public int ParentGroupPointId
	{
		get
		{
			return this.GroupPoint_1.Id;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000815 RID: 2069 RVA: 0x0017AB0D File Offset: 0x00178D0D
	public int Owner
	{
		get
		{
			return this.GroupPoint_1.OwnerInGame;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06000816 RID: 2070 RVA: 0x0017AB1A File Offset: 0x00178D1A
	public AICorePoint CorePointInGame
	{
		get
		{
			return this.GroupPoint_1.CorePointInGame;
		}
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x0017AB27 File Offset: 0x00178D27
	public CustomNavigationPoint(GroupPoint groupPoint)
	{
		this.GroupPoint_1 = groupPoint;
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x0017AB4C File Offset: 0x00178D4C
	public void SetWeight(float v, bool withBaseWeight = true)
	{
		if (withBaseWeight)
		{
			v *= this.BaseWeight;
		}
		this.CoveringWeight = v * this.DecreasedWeightCoef;
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0017AB6B File Offset: 0x00178D6B
	public void SetClose()
	{
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x0017AB6D File Offset: 0x00178D6D
	public void SetLong()
	{
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x0017AB6F File Offset: 0x00178D6F
	public void Block()
	{
		this.GroupPoint_1.Block();
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0017AB7C File Offset: 0x00178D7C
	public void Unblock()
	{
		this.GroupPoint_1.Unblock();
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x0017AB89 File Offset: 0x00178D89
	public void Spotted(float period)
	{
		this.GroupPoint_1.Spotted(period);
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0017AB97 File Offset: 0x00178D97
	public bool IsDangerPositionFarEnough(IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy)
	{
		return GClass394.IsDangerPositionFarEnough(this.Position, positionsIMustCare, minSDistToEnemy);
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0017ABA6 File Offset: 0x00178DA6
	public bool CanIHide(IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy, bool useRaycast, bool useAng = true)
	{
		return GClass394.CanIHide(this.Position, this.ToWallVector, positionsIMustCare, minSDistToEnemy, useRaycast, useAng);
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0017ABBE File Offset: 0x00178DBE
	public bool CanIHideFromPos(float minSDistToEnemy, bool useRaycast, bool useAng, Vector3 pos)
	{
		return GClass394.CanIHideFromPos(this.Position, this.ToWallVector, minSDistToEnemy, useRaycast, useAng, pos);
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x002867E4 File Offset: 0x002849E4
	public bool CanShootToTargetCast(BotOwner shooter, float deltaLastTimeVision)
	{
		EnemyInfo goalEnemy = shooter.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return true;
		}
		ShootPointClass shootPointClass = shooter.CurrentEnemyTargetPosition(false);
		if (shootPointClass == null)
		{
			return false;
		}
		bool flag = this.lastCanShoot;
		if (this.NextCheckCanShootTime < Time.time)
		{
			if (Time.time - goalEnemy.TimeLastSeen > deltaLastTimeVision)
			{
				flag = false;
			}
			else
			{
				float num = 2f;
				this.NextCheckCanShootTime = Time.time + num;
				flag = GClass369.CanShootToTarget(shootPointClass, this, shooter.LookSensor.Mask, false);
			}
		}
		this.lastCanShoot = flag;
		return this.lastCanShoot;
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x0017ABD6 File Offset: 0x00178DD6
	public void SetDecreasedWeight(bool val)
	{
		this.DecreasedWeightCoef = (val ? LocalBotSettingsProviderClass.Core.MIDDLE_POINT_COEF : 1f);
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x00286878 File Offset: 0x00284A78
	public void OnDrawGizmosAsAmbush(Vector3? cameraPos = null, float sDist = 0f, bool drawSides = true)
	{
		if (cameraPos != null && (this.Position - cameraPos.Value).sqrMagnitude > sDist)
		{
			return;
		}
		this.method_0();
		Vector3 up = Vector3.up;
		Gizmos.color = new Color(0.1f, 0.2f, 0.7f);
		Gizmos.DrawLine(this.Position, this.Position + up);
		if (this.HaveAltPosition)
		{
			Gizmos.DrawLine(this.AltPosition, this.AltPosition + up);
		}
		this.method_1();
		Gizmos.color = new Color(0.7f, 0.2f, 0.2f);
		Gizmos.DrawLine(this.Position + Vector3.right / 6f, this.Position + up + Vector3.right / 6f);
		Gizmos.DrawLine(this.Position + Vector3.left / 6f, this.Position + up + Vector3.left / 6f);
		Gizmos.DrawLine(this.Position + Vector3.back / 6f, this.Position + up + Vector3.back / 6f);
		Gizmos.DrawLine(this.Position + Vector3.forward / 6f, this.Position + up + Vector3.forward / 6f);
		Gizmos.color = new Color(0.5f, 1f, 0.2f);
		Vector3 from = this.Position + up;
		Vector3 to = this.Position + this.ToWallVector.normalized * 0.8f + up;
		Gizmos.DrawLine(from, to);
		Color color = new Color(0.9f, 0.5f, 0.1f);
		CoverLevel coverLevel = this.CoverLevel;
		if (coverLevel != CoverLevel.Sit)
		{
			if (coverLevel == CoverLevel.Lay)
			{
				color = new Color(0.1f, 0.9f, 0.3f);
			}
		}
		else
		{
			color = new Color(0.5f, 0.1f, 0.9f);
		}
		Gizmos.color = color;
		Gizmos.DrawSphere(this.Position + up, 0.16666667f);
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x00286AF0 File Offset: 0x00284CF0
	public void OnDrawGizmosFullAsCover(Vector3? cameraPos = null, float sDist = 0f, bool drawSides = true)
	{
		if (cameraPos != null && sDist > -1f && (this.Position - cameraPos.Value).sqrMagnitude > sDist)
		{
			return;
		}
		this.method_1();
		if (this.StrategyType == PointWithNeighborType.both)
		{
			Gizmos.color = new Color(1f, 0.4f, 0f);
			Gizmos.DrawWireCube(this.Position + Vector3.up * 0.5f, Vector3.one / 3f);
		}
		this.method_0();
		Vector3 b = Vector3.up;
		if (this.HaveAltPosition)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(this.AltPosition, this.AltPosition + b);
		}
		if (this.AlwaysGood)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(this.Position, this.Position + b);
			Gizmos.color = Color.red;
			Gizmos.DrawLine(this.Position + b, this.Position + b + Vector3.right / 2f);
			Gizmos.DrawLine(this.Position + b, this.Position + b + Vector3.left / 2f);
			Gizmos.DrawLine(this.Position + b, this.Position + b + Vector3.back / 2f);
			Gizmos.DrawLine(this.Position + b, this.Position + b + Vector3.forward / 2f);
			return;
		}
		if (this.ToWallVector != Vector3.zero)
		{
			float d = 0f;
			switch (this.CoverLevel)
			{
			case CoverLevel.Stay:
				d = 1.7f;
				break;
			case CoverLevel.Sit:
				d = 1f;
				break;
			case CoverLevel.Lay:
				d = 0.5f;
				break;
			}
			b = Vector3.up * d;
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(this.Position, this.Position + b);
			Gizmos.color = Color.red;
			Vector3 vector = this.Position + b;
			Vector3 vector2 = this.Position + this.ToWallVector.normalized * 0.8f + b;
			Gizmos.DrawLine(vector, vector2);
			Vector3 b2 = vector2 - vector;
			Vector3 normalized = GClass855.RotateOnAngUp(b2, 13f).normalized;
			Vector3 normalized2 = GClass855.RotateOnAngUp(b2, -13f).normalized;
			Gizmos.DrawLine(vector, vector + normalized);
			Gizmos.DrawLine(vector, vector + normalized2);
			if (this.FirePosition != Vector3.zero)
			{
				Vector3 firePosition = this.FirePosition;
				switch (this.CoverLevel)
				{
				case CoverLevel.Stay:
				{
					Vector3 position = this.Position;
					Gizmos.color = Color.yellow;
					position.y = firePosition.y;
					if (firePosition.x != 0f || firePosition.z != 0f)
					{
						Gizmos.DrawLine(firePosition, position);
						Gizmos.color = Color.green;
						Gizmos.DrawLine(firePosition, firePosition + this.ToWallVector.normalized * 0.8f);
					}
					break;
				}
				case CoverLevel.Sit:
				{
					Vector3 vector3 = this.Position + b;
					Gizmos.color = Color.magenta;
					Gizmos.DrawLine(vector3, vector3 + this.ToWallVector.normalized * 0.8f);
					return;
				}
				case CoverLevel.Lay:
				{
					Gizmos.color = Color.cyan;
					Vector3 vector4 = this.Position + b;
					Gizmos.DrawLine(vector4, vector4 + this.ToWallVector.normalized * 0.8f);
					return;
				}
				default:
					return;
				}
			}
		}
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x0017ABF2 File Offset: 0x00178DF2
	public bool IsFreeById(int ownerId)
	{
		return this.GroupPoint_1.IsFreeById(ownerId);
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x0017AC00 File Offset: 0x00178E00
	public void SetOwner(BotOwner owner)
	{
		this.GroupPoint_1.SetOwner(owner.Id);
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x0017AC13 File Offset: 0x00178E13
	public void SetFree()
	{
		this.GroupPoint_1.SetOwner(-1);
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00286EF4 File Offset: 0x002850F4
	public bool IsGoodForGrenade(GClass581 grenadeDangerPoint, BotOwner owner)
	{
		if (grenadeDangerPoint != null && !(owner == null))
		{
			if (owner.BotState == EBotState.Active)
			{
				if (!this.IsFreeById(owner.Id))
				{
					return false;
				}
				Vector3 vector = Vector3.Project(this.ToWallVector.normalized, (grenadeDangerPoint.DangerPoint - owner.Position).normalized);
				Vector3 direction = grenadeDangerPoint.DangerPoint - owner.Position;
				RaycastHit raycastHit;
				return vector.magnitude > 0.15f && Physics.Raycast(new Ray(owner.Position + BotOwner.STAY_HEIGHT, direction), out raycastHit, direction.magnitude * 0.8f, LayerMaskClass.HighPolyWithTerrainMask);
			}
		}
		return true;
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x00286FB8 File Offset: 0x002851B8
	public void method_0()
	{
		float t = (float)this.HideLevel / 100f;
		Gizmos.color = Color.Lerp(Color.red, Color.green, t);
		float num = 0.3f;
		Gizmos.DrawCube(this.Position + Vector3.up * 0.5f, new Vector3(num, num, num));
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00287018 File Offset: 0x00285218
	public void method_1()
	{
		if (this.IsGoodInsideBuilding)
		{
			Gizmos.color = new Color(0.1f, 1f, 0f);
			Gizmos.DrawWireCube(this.Position + Vector3.up * 0.5f, new Vector3(0.3f, 1f, 0.2f));
		}
	}

	// Token: 0x04000730 RID: 1840
	public const float MAX_DEFENCE_LEVEL_SIDE = 8f;

	// Token: 0x04000731 RID: 1841
	public const int MAX_HIDE_VAL = 100;

	// Token: 0x04000732 RID: 1842
	public bool CanIShootToEnemy;

	// Token: 0x04000733 RID: 1843
	public bool lastCanShoot;

	// Token: 0x04000734 RID: 1844
	[NonSerialized]
	public float StartBaseWeight = 1f;

	// Token: 0x04000735 RID: 1845
	[NonSerialized]
	public float CoveringWeight_1;

	// Token: 0x04000736 RID: 1846
	[NonSerialized]
	public float DecreasedWeightCoef = 1f;

	// Token: 0x04000737 RID: 1847
	[NonSerialized]
	public float NextCheckCanShootTime;

	// Token: 0x04000738 RID: 1848
	[NonSerialized]
	public GroupPoint GroupPoint_1;
}
