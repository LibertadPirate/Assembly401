using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000133 RID: 307
[Serializable]
public class GroupPoint : GInterface3, IPositionPoint, IAICorePointLink
{
	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000831 RID: 2097 RVA: 0x0017ACD7 File Offset: 0x00178ED7
	public Vector3 Position
	{
		get
		{
			return this._position;
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x0017ACDF File Offset: 0x00178EDF
	public float DefenceLevel
	{
		get
		{
			return this.DefenceInfo.DefenceLevel;
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000833 RID: 2099 RVA: 0x0017ACEC File Offset: 0x00178EEC
	// (set) Token: 0x06000834 RID: 2100 RVA: 0x0017ACF4 File Offset: 0x00178EF4
	public float MagnitudeForSort { get; set; }

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000835 RID: 2101 RVA: 0x0017ACFD File Offset: 0x00178EFD
	// (set) Token: 0x06000836 RID: 2102 RVA: 0x0017AD05 File Offset: 0x00178F05
	public int CounterId { get; set; } = -1;

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000837 RID: 2103 RVA: 0x0017AD0E File Offset: 0x00178F0E
	public bool IsSpotted
	{
		get
		{
			return this.InGame.IsSpotted;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000838 RID: 2104 RVA: 0x0017AD1B File Offset: 0x00178F1B
	public int HideLevel
	{
		get
		{
			return 51;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000839 RID: 2105 RVA: 0x0017AD1F File Offset: 0x00178F1F
	public int OwnerInGame
	{
		get
		{
			return this.InGame.OwnerId;
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x0600083A RID: 2106 RVA: 0x0017AD2C File Offset: 0x00178F2C
	public AICorePoint CorePointInGame
	{
		get
		{
			return this.CorePoint;
		}
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0028707C File Offset: 0x0028527C
	public GroupPoint(int id, NavPoint point, Vector3 position, Vector3? altPos, AICorePoint corePoint, CoverLevel coverLevel = CoverLevel.Sit, bool alwaysGood = false, Vector3 wallDirection = default(Vector3), Vector3 firePosition = default(Vector3), PointWithNeighborType pointWithNeighborType = PointWithNeighborType.cover)
	{
		this.DefenceInfo = new CoverPointDefenceInfo(0);
		this.CorePointId = corePoint.Id;
		this.ConnectionGroup = corePoint.ConnectionGroupId;
		this.Id = id;
		this.ParentNavPoint = ((point != null) ? point.Id : -1);
		this._position = position;
		this.AltPosition = altPos;
		this.WallDirection = wallDirection;
		if (firePosition == Vector3.zero)
		{
			firePosition = position;
		}
		this.FirePosition = firePosition + Vector3.up * 1.272f;
		this.CoverLevel = coverLevel;
		this.PointWithNeighborType = pointWithNeighborType;
		this.AlwaysGood = alwaysGood;
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x0028715C File Offset: 0x0028535C
	public void InitLightBorders()
	{
		if (this.WallDirection.sqrMagnitude > 0f)
		{
			this.LeftBorderLight = GClass855.RotateOnAngUp(this.WallDirection, 57f);
			this.RightBorderLight = GClass855.RotateOnAngUp(this.WallDirection, -57f);
			this.BordersLightHave = true;
			this.LeftBorderLight = GClass855.NormalizeFastSelf(this.LeftBorderLight);
			this.RightBorderLight = GClass855.NormalizeFastSelf(this.RightBorderLight);
			return;
		}
		this.BordersLightHave = false;
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x002871D8 File Offset: 0x002853D8
	public bool IsSameMeaning(GInterface3 p1, float sDist, out GInterface3 worst)
	{
		worst = null;
		GroupPoint groupPoint = p1 as GroupPoint;
		if (groupPoint != null)
		{
			if (groupPoint.PointWithNeighborType != PointWithNeighborType.ambush && this.PointWithNeighborType != PointWithNeighborType.ambush)
			{
				return false;
			}
			float num = Vector3.Dot(groupPoint.WallDirection, this.WallDirection);
			if (num > 0f && sDist < 1.6899998f)
			{
				if (groupPoint.PointWithNeighborType == PointWithNeighborType.ambush)
				{
					worst = groupPoint;
				}
				else
				{
					worst = this;
				}
				return true;
			}
			if (num < 0f && sDist < 0.36f)
			{
				if (groupPoint.PointWithNeighborType == PointWithNeighborType.ambush)
				{
					worst = groupPoint;
				}
				else
				{
					worst = this;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x00287260 File Offset: 0x00285460
	public CustomNavigationPoint CreateCustomNavigationPoint(int botOwnerId)
	{
		CustomNavigationPoint customNavigationPoint = new CustomNavigationPoint(this);
		this.Childs.Add(botOwnerId, customNavigationPoint);
		return customNavigationPoint;
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x00287284 File Offset: 0x00285484
	public void InitForGame(AICorePointHolder corePointHolder)
	{
		this.method_0();
		this.InitLightBorders();
		this.method_2();
		this.CorePoint = corePointHolder.GetCorePoint(this.CorePointId);
		this.InGame = new GClass393(this.CorePoint, this);
		this.Childs = new Dictionary<int, CustomNavigationPoint>();
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x0017AD34 File Offset: 0x00178F34
	public void CalcDefenceLevel()
	{
		this.DefenceInfo = new CoverPointDefenceInfo(this.Position);
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x002872D4 File Offset: 0x002854D4
	public void DrawGizmos(bool withEdges, bool withCore, float upRay = -1f)
	{
		bool flag = false;
		if (this.AlwaysGood)
		{
			Gizmos.color = Color.magenta;
		}
		else
		{
			switch (this.PointWithNeighborType)
			{
			case PointWithNeighborType.cover:
				flag = true;
				Gizmos.color = Color.red;
				break;
			case PointWithNeighborType.ambush:
				Gizmos.color = Color.blue;
				break;
			case PointWithNeighborType.both:
				flag = true;
				Gizmos.color = Color.green;
				break;
			}
		}
		float num = 1f;
		Gizmos.DrawRay(this.Position + Vector3.up * num, this.WallDirection * 0.2f);
		if (upRay > 0f)
		{
			Gizmos.DrawRay(this.Position, Vector3.up * upRay);
		}
		Vector3 b = Vector3.up * num * 0.5f;
		Gizmos.DrawCube(this.Position + b, new Vector3(0.1f, num, 0.1f));
		if (flag)
		{
			Gizmos.DrawCube(this.FirePosition, new Vector3(0.1f, 0.1f, 0.1f));
			Gizmos.DrawLine(this.Position + Vector3.up * num, this.FirePosition);
			Gizmos.DrawRay(this.FirePosition, this.WallDirection * 0.3f);
		}
		if (withEdges)
		{
			Gizmos.color = Color.yellow;
			foreach (GroupPointWay groupPointWay in this.NeighbourhoodsWays)
			{
				if (groupPointWay.Target != null)
				{
					Gizmos.DrawLine(groupPointWay.Target.Position, this.Position + new Vector3(0f, 0.05f, 0f));
				}
			}
		}
		Gizmos.color = Color.blue;
		if (withCore && this.CorePoint != null)
		{
			Gizmos.DrawLine(this.CorePoint.Position, this.Position);
		}
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0017AD47 File Offset: 0x00178F47
	public void SetPosition(Vector3 position)
	{
		this._position = position;
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0017AD50 File Offset: 0x00178F50
	public CustomNavigationPoint GetById(int botId)
	{
		return this.Childs[botId];
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0017AD5E File Offset: 0x00178F5E
	public void AddConnectedGroupPoint(GroupPointWay way)
	{
		this.NeighbourhoodsWays.Add(way);
		this.NeighbourhoodsWaysIds.Add(way.Id);
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0017AD7D File Offset: 0x00178F7D
	public bool IsFreeById(int botId)
	{
		return this.InGame.IsFreeById(botId);
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x0017AD8B File Offset: 0x00178F8B
	public void Spotted(float period)
	{
		this.InGame.Spotted(period);
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0017AD99 File Offset: 0x00178F99
	public void Block()
	{
		this.InGame.Block();
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0017ADA6 File Offset: 0x00178FA6
	public void Unblock()
	{
		this.InGame.Unblock();
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0017ADB3 File Offset: 0x00178FB3
	public void RemoveWay(GroupPointWay target)
	{
		this.NeighbourhoodsWays.Remove(target);
		this.NeighbourhoodsWaysIds.Remove(target.Id);
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0017ADD4 File Offset: 0x00178FD4
	public void SetOwner(int owner)
	{
		this.InGame.SetOwner(owner);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x002874D8 File Offset: 0x002856D8
	public void method_0()
	{
		Vector3 vector = GClass855.Rotate90(this.WallDirection, GClass855.SideTurn.left);
		Vector3 vector2 = GClass855.Rotate90(this.WallDirection, GClass855.SideTurn.right);
		Vector3 b = Vector3.up * 0.8f;
		Vector3? sidePos;
		this.CanLookLeft = GClass369.TestDir(this.Position + b, vector, LocalBotSettingsProviderClass.Core.HOLD_MIN_LIGHT_DIST, out sidePos);
		Vector3? sidePos2;
		this.CanLookRight = GClass369.TestDir(this.Position + b, vector2, LocalBotSettingsProviderClass.Core.HOLD_MIN_LIGHT_DIST, out sidePos2);
		if (this.CoverLevel == CoverLevel.Stay && this.PointWithNeighborType != PointWithNeighborType.ambush)
		{
			Vector3 rhs = this.FirePosition - this.Position;
			if (!this.CanLookLeft && Vector3.Dot(vector, rhs) > 0f)
			{
				this.CanLookLeft = true;
			}
			if (!this.CanLookRight && Vector3.Dot(vector2, rhs) > 0f)
			{
				this.CanLookRight = true;
			}
		}
		if (!this.CanLookLeft)
		{
			this.CanLookLeft = this.method_1(sidePos);
		}
		if (!this.CanLookRight)
		{
			this.CanLookRight = this.method_1(sidePos2);
		}
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x002875E8 File Offset: 0x002857E8
	public bool method_1(Vector3? sidePos)
	{
		float num = 0.5f;
		float dist = 1.2f;
		if (sidePos != null)
		{
			Vector3 value = sidePos.Value;
			value.y = this.Position.y;
			Vector3 v = this.Position - value;
			int num2 = (int)(v.magnitude / num);
			Vector3 stay_HEIGHT = BotOwner.STAY_HEIGHT;
			for (int i = 0; i < num2; i++)
			{
				float d = (float)i * num;
				Vector3 a = GClass855.NormalizeFastSelf(v);
				Vector3 b = value + a * d;
				if (GClass369.TestDir(stay_HEIGHT + b, this.WallDirection, dist))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x00287694 File Offset: 0x00285894
	public void method_2()
	{
		if (this.CoverLevel != CoverLevel.Stay)
		{
			return;
		}
		Vector3 n = this.Position - this.FirePosition;
		n.y = 0f;
		Vector3 wallDirection = this.WallDirection;
		wallDirection.y = 0f;
		Vector3 from = GClass856.Rotate90(n, 1);
		Vector3 from2 = GClass856.Rotate90(n, -1);
		float num = Vector3.Angle(from, wallDirection);
		float num2 = Vector3.Angle(from2, wallDirection);
		this.TiltType = ((num2 > num) ? BotTiltType.left : BotTiltType.right);
	}

	// Token: 0x04000746 RID: 1862
	public const float GROUP_POINT_NAV_SAMPLE_DIST = 1f;

	// Token: 0x04000747 RID: 1863
	public const int BASE_HIDE_VAL = 51;

	// Token: 0x04000748 RID: 1864
	public const float CHECK_CAN_HIDE_STAY = 1.272f;

	// Token: 0x04000749 RID: 1865
	public const float LIGHT_WALL_ANG = 57f;

	// Token: 0x0400074A RID: 1866
	[SerializeField]
	public Vector3 FirePosition;

	// Token: 0x0400074B RID: 1867
	[SerializeField]
	public int Index;

	// Token: 0x0400074C RID: 1868
	[SerializeField]
	public PointWithNeighborType PointWithNeighborType;

	// Token: 0x0400074D RID: 1869
	[SerializeField]
	public Vector3 _position;

	// Token: 0x0400074E RID: 1870
	public bool AlwaysGood;

	// Token: 0x0400074F RID: 1871
	public CoverLevel CoverLevel;

	// Token: 0x04000750 RID: 1872
	public int Id;

	// Token: 0x04000751 RID: 1873
	public CoverPointDefenceInfo DefenceInfo;

	// Token: 0x04000752 RID: 1874
	public Vector3? AltPosition;

	// Token: 0x04000753 RID: 1875
	public Vector3 WallDirection;

	// Token: 0x04000754 RID: 1876
	public CoverType CoverType;

	// Token: 0x04000755 RID: 1877
	public ECoverPointSpecial Special;

	// Token: 0x04000756 RID: 1878
	public EnvironmentType EnvironmentType;

	// Token: 0x04000757 RID: 1879
	public int IdEnvironment;

	// Token: 0x04000758 RID: 1880
	public int ConnectionGroup = -1;

	// Token: 0x04000759 RID: 1881
	public bool CanLookLeft;

	// Token: 0x0400075A RID: 1882
	public bool CanLookRight;

	// Token: 0x0400075B RID: 1883
	public bool BordersLightHave;

	// Token: 0x0400075C RID: 1884
	public Vector3 LeftBorderLight;

	// Token: 0x0400075D RID: 1885
	public Vector3 RightBorderLight;

	// Token: 0x0400075E RID: 1886
	public BotTiltType TiltType;

	// Token: 0x0400075F RID: 1887
	public bool IsGoodInsideBuilding;

	// Token: 0x04000760 RID: 1888
	public List<GroupPointWay> NeighbourhoodsWays = new List<GroupPointWay>();

	// Token: 0x04000761 RID: 1889
	public List<int> NeighbourhoodsWaysIds = new List<int>();

	// Token: 0x04000762 RID: 1890
	public int ParentNavPoint;

	// Token: 0x04000763 RID: 1891
	public int CorePointId;

	// Token: 0x04000764 RID: 1892
	[NonSerialized]
	public Dictionary<int, CustomNavigationPoint> Childs = new Dictionary<int, CustomNavigationPoint>();

	// Token: 0x04000765 RID: 1893
	[NonSerialized]
	public GClass393 InGame;

	// Token: 0x04000766 RID: 1894
	public int PlaceId;

	// Token: 0x04000769 RID: 1897
	[NonSerialized]
	public AICorePoint CorePoint;
}
