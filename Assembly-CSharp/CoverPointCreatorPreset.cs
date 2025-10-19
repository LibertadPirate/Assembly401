using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200010D RID: 269
[Serializable]
public class CoverPointCreatorPreset
{
	// Token: 0x0600072A RID: 1834 RVA: 0x0017A344 File Offset: 0x00178544
	public static CoverPointCreatorPreset LoadDefault()
	{
		return ((CoverPointCreatorPresetCollection)Resources.Load("CoverPointCreatorPresetCollection")).Presets[0];
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x0600072B RID: 1835 RVA: 0x0017A360 File Offset: 0x00178560
	public string Name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x0600072C RID: 1836 RVA: 0x0017A368 File Offset: 0x00178568
	public DirectionCalculationType DirectionCalculation
	{
		get
		{
			return this._directionCalculation;
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x0600072D RID: 1837 RVA: 0x0017A370 File Offset: 0x00178570
	public float STEP_FROM_END_OF_WALL
	{
		get
		{
			return this._stepFromEndOfWall;
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x0600072E RID: 1838 RVA: 0x0017A378 File Offset: 0x00178578
	public float ANGLE_TO_REMOVE_POINT_ON_EDGE
	{
		get
		{
			return this._angleToRemovePointOnEdge;
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x0600072F RID: 1839 RVA: 0x0017A380 File Offset: 0x00178580
	public float DISTANCE_BETWEEN_COVERS_ON_EDGE
	{
		get
		{
			return this._distanceBetweenCoversOnEdge;
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000730 RID: 1840 RVA: 0x0017A388 File Offset: 0x00178588
	public float SMALL_EDGE_SIZE
	{
		get
		{
			return this._smallEdgeSize;
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000731 RID: 1841 RVA: 0x0017A390 File Offset: 0x00178590
	public float CLUSTER_LARGE_DIST
	{
		get
		{
			return this._clusterLargeDist;
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000732 RID: 1842 RVA: 0x0017A398 File Offset: 0x00178598
	public float CLUSTER_AMBUSH_DIST
	{
		get
		{
			return this._clusterAmbushDist;
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000733 RID: 1843 RVA: 0x0017A3A0 File Offset: 0x001785A0
	public float CLUSTER_LARGE_ANGLE
	{
		get
		{
			return this._clusterLargeAngle;
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000734 RID: 1844 RVA: 0x0017A3A8 File Offset: 0x001785A8
	public float CLUSTER_NEAR_DIST
	{
		get
		{
			return this._clusterNearDist;
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000735 RID: 1845 RVA: 0x0017A3B0 File Offset: 0x001785B0
	public float CLUSTER_FIREPOS_DIST
	{
		get
		{
			return this._clusterFirePosDist;
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000736 RID: 1846 RVA: 0x0017A3B8 File Offset: 0x001785B8
	public float FIRE_STEP_DIST
	{
		get
		{
			return this._fireStepDist;
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000737 RID: 1847 RVA: 0x0017A3C0 File Offset: 0x001785C0
	public bool BOTH_FIREPOS_IS_BAD_COVER
	{
		get
		{
			return this._bothFireposIsBadCover;
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000738 RID: 1848 RVA: 0x0017A3C8 File Offset: 0x001785C8
	public float DISTANCE_RAYCAST_MULTIPLIER
	{
		get
		{
			return this._distanceRaycastMultiplier;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000739 RID: 1849 RVA: 0x0017A3D0 File Offset: 0x001785D0
	public float DISTANCE_FIREPOS_MULTIPLIER
	{
		get
		{
			return this._distanceFireposMultiplier;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x0600073A RID: 1850 RVA: 0x0017A3D8 File Offset: 0x001785D8
	public float AmbushMinSegment
	{
		get
		{
			return this._ambushMinSegment;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0017A3E0 File Offset: 0x001785E0
	public float LEG_WALL_CHECK
	{
		get
		{
			return this._legWallCheck;
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x0600073C RID: 1852 RVA: 0x0017A3E8 File Offset: 0x001785E8
	public float LegsCheckMinDist
	{
		get
		{
			return this._legsCheckMinDist;
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x0600073D RID: 1853 RVA: 0x0017A3F0 File Offset: 0x001785F0
	public bool HighQualityBorder
	{
		get
		{
			return this._highQualityBorder;
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x0600073E RID: 1854 RVA: 0x0017A3F8 File Offset: 0x001785F8
	public bool IgnoreLineCast
	{
		get
		{
			return this._ignoreRayCast;
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x0600073F RID: 1855 RVA: 0x0017A400 File Offset: 0x00178600
	public bool WithCheckPointStay
	{
		get
		{
			return this._withCheckPointStay;
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000740 RID: 1856 RVA: 0x0017A408 File Offset: 0x00178608
	public float CheckOnNavMeshDist
	{
		get
		{
			return this._checkOnNavMeshDist;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000741 RID: 1857 RVA: 0x0017A410 File Offset: 0x00178610
	public float SphereCastRadius
	{
		get
		{
			return this._sphereCastRadius;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000742 RID: 1858 RVA: 0x0017A418 File Offset: 0x00178618
	public bool RemoveCoversNearDoorAfterCalc
	{
		get
		{
			return this._removeCoversNearDoorAfterCalc;
		}
	}

	// Token: 0x04000666 RID: 1638
	[SerializeField]
	public string _name;

	// Token: 0x04000667 RID: 1639
	[SerializeField]
	public DirectionCalculationType _directionCalculation;

	// Token: 0x04000668 RID: 1640
	[SerializeField]
	public float _angleToRemovePointOnEdge = 6f;

	// Token: 0x04000669 RID: 1641
	[SerializeField]
	public float _distanceBetweenCoversOnEdge = 3f;

	// Token: 0x0400066A RID: 1642
	[SerializeField]
	public float _smallEdgeSize = 1f;

	// Token: 0x0400066B RID: 1643
	[SerializeField]
	public float _clusterLargeDist = 0.8f;

	// Token: 0x0400066C RID: 1644
	[SerializeField]
	public float _clusterAmbushDist = 1.8f;

	// Token: 0x0400066D RID: 1645
	[SerializeField]
	public float _clusterLargeAngle = 50f;

	// Token: 0x0400066E RID: 1646
	[SerializeField]
	public float _clusterNearDist = 0.4f;

	// Token: 0x0400066F RID: 1647
	[SerializeField]
	public float _clusterFirePosDist = 0.75f;

	// Token: 0x04000670 RID: 1648
	[SerializeField]
	public float _fireStepDist = 0.85f;

	// Token: 0x04000671 RID: 1649
	[SerializeField]
	public bool _bothFireposIsBadCover;

	// Token: 0x04000672 RID: 1650
	[SerializeField]
	public float _distanceRaycastMultiplier = 1f;

	// Token: 0x04000673 RID: 1651
	[SerializeField]
	public float _distanceFireposMultiplier = 1.1f;

	// Token: 0x04000674 RID: 1652
	[SerializeField]
	public float _ambushMinSegment = 1.5f;

	// Token: 0x04000675 RID: 1653
	[SerializeField]
	public float _legWallCheck = 0.17f;

	// Token: 0x04000676 RID: 1654
	[SerializeField]
	public float _legsCheckMinDist = 1.2f;

	// Token: 0x04000677 RID: 1655
	[SerializeField]
	public bool _highQualityBorder;

	// Token: 0x04000678 RID: 1656
	[FormerlySerializedAs("_checkLineCast")]
	[SerializeField]
	public bool _ignoreRayCast;

	// Token: 0x04000679 RID: 1657
	[SerializeField]
	public bool _withCheckPointStay = true;

	// Token: 0x0400067A RID: 1658
	[SerializeField]
	public float _checkOnNavMeshDist = 0.04f;

	// Token: 0x0400067B RID: 1659
	[SerializeField]
	public float _sphereCastRadius = 0.1f;

	// Token: 0x0400067C RID: 1660
	[SerializeField]
	public bool _removeCoversNearDoorAfterCalc = true;

	// Token: 0x0400067D RID: 1661
	[SerializeField]
	public float _stepFromEndOfWall = 0.18f;
}
