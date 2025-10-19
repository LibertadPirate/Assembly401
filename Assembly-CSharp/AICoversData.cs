using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000205 RID: 517
public class AICoversData : MonoBehaviour
{
	// Token: 0x06000C0D RID: 3085 RVA: 0x002976FC File Offset: 0x002958FC
	public static AICoversData CreateOrFind(bool undestandAtGame = false)
	{
		BotZone botZone = UnityEngine.Object.FindObjectOfType<BotZone>();
		AIManualPointsHolder aimanualPointsHolder = UnityEngine.Object.FindObjectOfType<AIManualPointsHolder>();
		if (aimanualPointsHolder == null)
		{
			GameObject gameObject = new GameObject("AIManualPointsHolder");
			aimanualPointsHolder = gameObject.AddComponent<AIManualPointsHolder>();
			gameObject.transform.SetAsFirstSibling();
			gameObject.transform.SetParent(botZone.gameObject.transform);
			gameObject.transform.SetParent(null);
		}
		AICorePointHolder aicorePointHolder = UnityEngine.Object.FindObjectOfType<AICorePointHolder>();
		if (aicorePointHolder == null)
		{
			GameObject gameObject2 = new GameObject("AICorePointHolder");
			aicorePointHolder = gameObject2.AddComponent<AICorePointHolder>();
			gameObject2.transform.SetAsFirstSibling();
			gameObject2.transform.SetParent(botZone.gameObject.transform);
			gameObject2.transform.SetParent(null);
		}
		AIMinesPositionsHolder aiminesPositionsHolder = UnityEngine.Object.FindObjectOfType<AIMinesPositionsHolder>();
		if (aiminesPositionsHolder == null)
		{
			GameObject gameObject3 = new GameObject("AIMinesPositionsHolder");
			aiminesPositionsHolder = gameObject3.AddComponent<AIMinesPositionsHolder>();
			gameObject3.transform.SetAsFirstSibling();
			gameObject3.transform.SetParent(botZone.gameObject.transform);
			gameObject3.transform.SetParent(null);
		}
		AIDangerPlacesHolder aidangerPlacesHolder = UnityEngine.Object.FindObjectOfType<AIDangerPlacesHolder>();
		if (aidangerPlacesHolder == null)
		{
			GameObject gameObject4 = new GameObject("AIDangerPlacesHolder");
			aidangerPlacesHolder = gameObject4.AddComponent<AIDangerPlacesHolder>();
			gameObject4.transform.SetAsFirstSibling();
			gameObject4.transform.SetParent(botZone.gameObject.transform);
			gameObject4.transform.SetParent(null);
		}
		AIPlaceInfoHolder aiplaceInfoHolder = UnityEngine.Object.FindObjectOfType<AIPlaceInfoHolder>();
		if (aiplaceInfoHolder == null)
		{
			GameObject gameObject5 = new GameObject("AIPlaceInfoHolder");
			aiplaceInfoHolder = gameObject5.AddComponent<AIPlaceInfoHolder>();
			gameObject5.transform.SetAsFirstSibling();
			gameObject5.transform.SetParent(botZone.gameObject.transform);
			gameObject5.transform.SetParent(null);
		}
		AIPatrolsData aipatrolsData = UnityEngine.Object.FindObjectOfType<AIPatrolsData>();
		if (aipatrolsData == null)
		{
			GameObject gameObject6 = new GameObject("AIPatrolsData");
			aipatrolsData = gameObject6.AddComponent<AIPatrolsData>();
			gameObject6.transform.SetAsFirstSibling();
			gameObject6.transform.SetParent(botZone.gameObject.transform);
			gameObject6.transform.SetParent(null);
		}
		AIVoxelesData aivoxelesData = UnityEngine.Object.FindObjectOfType<AIVoxelesData>();
		if (aivoxelesData == null)
		{
			GameObject gameObject7 = new GameObject("AIVoxelesData");
			aivoxelesData = gameObject7.AddComponent<AIVoxelesData>();
			gameObject7.transform.SetParent(botZone.gameObject.transform);
			gameObject7.transform.SetParent(null);
		}
		aivoxelesData.transform.SetAsFirstSibling();
		AICoversData aicoversData = UnityEngine.Object.FindObjectOfType<AICoversData>();
		if (aicoversData == null)
		{
			aicoversData = new GameObject("AICoversData").AddComponent<AICoversData>();
		}
		if (botZone != null)
		{
			aicoversData.transform.SetParent(botZone.gameObject.transform);
			aicoversData.transform.SetParent(null);
		}
		aicoversData.transform.SetAsFirstSibling();
		aicoversData.Patrols = aipatrolsData;
		aicoversData.Voxels = aivoxelesData;
		aicoversData.AIDangerPlacesHolder = aidangerPlacesHolder;
		aicoversData.AIMinesPositions = aiminesPositionsHolder;
		aicoversData.AICorePointsHolder = aicorePointHolder;
		aicoversData.AIManualPointsHolder = aimanualPointsHolder;
		aicoversData.AIPlaceInfoHolder = aiplaceInfoHolder;
		return aicoversData;
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0017DA9C File Offset: 0x0017BC9C
	public NavGraphVoxelSimple[,,] VoxelesArray
	{
		get
		{
			return this.Voxels.VoxelesArray;
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06000C0F RID: 3087 RVA: 0x0017DAA9 File Offset: 0x0017BCA9
	public List<NavGraphVoxelSimple> VoxelsList
	{
		get
		{
			return this.Voxels.VoxelsList;
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0017DAB6 File Offset: 0x0017BCB6
	public Vector3 MaxVoxelesValues
	{
		get
		{
			return this.Voxels.MaxVoxelesValues;
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0017DAC3 File Offset: 0x0017BCC3
	public Vector3 MinVoxelesValues
	{
		get
		{
			return this.Voxels.MinVoxelesValues;
		}
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0017DAD0 File Offset: 0x0017BCD0
	public int MaxX
	{
		get
		{
			return this.Voxels.MaxX;
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06000C13 RID: 3091 RVA: 0x0017DADD File Offset: 0x0017BCDD
	public int MaxY
	{
		get
		{
			return this.Voxels.MaxY;
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0017DAEA File Offset: 0x0017BCEA
	public int MaxZ
	{
		get
		{
			return this.Voxels.MaxZ;
		}
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06000C15 RID: 3093 RVA: 0x0017DAF7 File Offset: 0x0017BCF7
	// (set) Token: 0x06000C16 RID: 3094 RVA: 0x0017DAFF File Offset: 0x0017BCFF
	public int BushCovers { get; set; } = -1;

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0017DB08 File Offset: 0x0017BD08
	// (set) Token: 0x06000C18 RID: 3096 RVA: 0x0017DB10 File Offset: 0x0017BD10
	public int AlwaysGood { get; set; } = -1;

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0017DB19 File Offset: 0x0017BD19
	// (set) Token: 0x06000C1A RID: 3098 RVA: 0x0017DB21 File Offset: 0x0017BD21
	public int WallCovers { get; set; } = -1;

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0017DB2A File Offset: 0x0017BD2A
	// (set) Token: 0x06000C1C RID: 3100 RVA: 0x0017DB32 File Offset: 0x0017BD32
	public int ShootCovers { get; set; } = -1;

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0017DB3B File Offset: 0x0017BD3B
	// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0017DB43 File Offset: 0x0017BD43
	public int AmbushCovers { get; set; } = -1;

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0017DB4C File Offset: 0x0017BD4C
	// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0017DB54 File Offset: 0x0017BD54
	public int VoxelesWithDoorsByObjects { get; set; } = -1;

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0017DB5D File Offset: 0x0017BD5D
	// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0017DB65 File Offset: 0x0017BD65
	public int VoxelesWithDoors { get; set; } = -1;

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0017DB6E File Offset: 0x0017BD6E
	// (set) Token: 0x06000C24 RID: 3108 RVA: 0x0017DB76 File Offset: 0x0017BD76
	public int VoxelesWithEntrances { get; set; } = -1;

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0017DB7F File Offset: 0x0017BD7F
	// (set) Token: 0x06000C26 RID: 3110 RVA: 0x0017DB87 File Offset: 0x0017BD87
	public int PointsSingleFoliage { get; set; } = -1;

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0017DB90 File Offset: 0x0017BD90
	// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0017DB98 File Offset: 0x0017BD98
	public int PointsSingle { get; set; } = -1;

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0017DBA1 File Offset: 0x0017BDA1
	// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0017DBA9 File Offset: 0x0017BDA9
	public HashSet<int> ConnectionsGroupCount { get; set; }

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0017DBB2 File Offset: 0x0017BDB2
	// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0017DBBA File Offset: 0x0017BDBA
	public HashSet<int> CorePointsGroupByObjects { get; set; }

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0017DBC3 File Offset: 0x0017BDC3
	// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0017DBCB File Offset: 0x0017BDCB
	public HashSet<int> CorePointsGroup { get; set; }

	// Token: 0x06000C2F RID: 3119 RVA: 0x002979CC File Offset: 0x00295BCC
	public bool RestoreData()
	{
		Dictionary<int, NavGraphVoxelSimple> dictionary = new Dictionary<int, NavGraphVoxelSimple>();
		Dictionary<int, GroupPoint> dictionary2 = new Dictionary<int, GroupPoint>();
		Dictionary<int, GroupPointWay> dictionary3 = new Dictionary<int, GroupPointWay>();
		dictionary2 = new Dictionary<int, GroupPoint>();
		int num = 0;
		GroupPoint groupPoint = null;
		try
		{
			foreach (GroupPoint groupPoint2 in this.Points)
			{
				groupPoint = groupPoint2;
				num = groupPoint2.Id;
				dictionary2.Add(num, groupPoint2);
			}
			for (int i = 0; i < this.AIManualPointsHolder.ManualPoints.Count; i++)
			{
				GroupPoint groupPoint3 = this.AIManualPointsHolder.ManualPoints[i];
				num = groupPoint3.Id;
				if (dictionary2.ContainsKey(num))
				{
					this.AIManualPointsHolder.RemovePoint(groupPoint3);
					i--;
				}
				else
				{
					groupPoint = groupPoint3;
					dictionary2.Add(num, groupPoint3);
				}
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("can't add id:{0}   dcPoints.Count:{1}  error:{2}", num, dictionary2.Count, arg));
			if (groupPoint != null)
			{
				Debug.LogError(string.Format("lastPoint:{0} Id:{1}  ParentNavPoint:{2} {3}", new object[]
				{
					groupPoint.Position,
					groupPoint.Id,
					groupPoint.ParentNavPoint,
					groupPoint.CoverType.ToString()
				}));
				GroupPoint groupPoint4;
				if (dictionary2.TryGetValue(num, out groupPoint4))
				{
					Debug.LogError(string.Format(" oldGroupPoint:{0} Id:{1}  ParentNavPoint:{2} {3}", new object[]
					{
						groupPoint4.Position,
						groupPoint4.Id,
						groupPoint4.ParentNavPoint,
						groupPoint4.CoverType.ToString()
					}));
				}
			}
			return false;
		}
		this.Voxels.RestoreData(dictionary2, this);
		this.Patrols.Restore(this.AICorePointsHolder);
		foreach (GroupPointWay groupPointWay in this.Ways)
		{
			dictionary3.Add(groupPointWay.Id, groupPointWay);
			groupPointWay.Restore(dictionary2[groupPointWay.IdTarget]);
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<int> hashSet3 = new HashSet<int>();
		foreach (GroupPoint groupPoint5 in this.Points)
		{
			groupPoint5.NeighbourhoodsWays = new List<GroupPointWay>();
			foreach (int num2 in groupPoint5.NeighbourhoodsWaysIds)
			{
				GroupPointWay item;
				if (!dictionary3.TryGetValue(num2, out item))
				{
					Debug.LogError(string.Format("Restore error: point:{0} can't find wayData:{1}", groupPoint5.Id, num2));
					return false;
				}
				groupPoint5.NeighbourhoodsWays.Add(item);
			}
			hashSet3.Add(groupPoint5.CorePointId);
			hashSet.Add(groupPoint5.ConnectionGroup);
		}
		this.ConnectionsGroupCount = hashSet;
		this.CorePointsGroup = hashSet3;
		foreach (AICorePoint aicorePoint in UnityEngine.Object.FindObjectsOfType<AICorePoint>())
		{
			hashSet2.Add(aicorePoint.ConnectionGroupId);
		}
		this.CorePointsGroupByObjects = hashSet2;
		try
		{
			float num3 = this.MaxVoxelesValues.x * this.MaxVoxelesValues.y * this.MaxVoxelesValues.z;
			Debug.Log(string.Format("Compare voxeles count:{0}  and  {1}", num3, this.VoxelsList.Count));
			dictionary.Clear();
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
			{
				navGraphVoxelSimple.Points = new List<GroupPoint>();
				this.VoxelesArray[(int)navGraphVoxelSimple.IndexX, (int)navGraphVoxelSimple.IndexY, (int)navGraphVoxelSimple.IndexZ] = navGraphVoxelSimple;
				if (navGraphVoxelSimple.PointsIds == null)
				{
					Debug.LogError("voxel have no points is null");
				}
				else
				{
					foreach (int num4 in navGraphVoxelSimple.PointsIds)
					{
						try
						{
							GroupPoint item2 = dictionary2[num4];
							navGraphVoxelSimple.Points.Add(item2);
						}
						catch (Exception)
						{
							Debug.LogError(string.Format("ERROR! try get point from voxel by id:{0} DcPoints!=null:{1} Points:{2}", num4, dictionary2 != null, this.Points.Count));
							return false;
						}
					}
					if (!dictionary.ContainsKey((int)navGraphVoxelSimple.Id))
					{
						dictionary.Add((int)navGraphVoxelSimple.Id, navGraphVoxelSimple);
					}
				}
			}
		}
		catch (Exception arg2)
		{
			Debug.LogError(string.Format("Refresh error  \n:{0}  ", arg2));
			return false;
		}
		this.BushCovers = this.Points.Count(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_0));
		IEnumerable<GroupPoint> source = this.Points.Where(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_1));
		this.WallCovers = source.Count<GroupPoint>();
		this.ShootCovers = source.Count(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_2));
		this.AmbushCovers = source.Count(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_3));
		this.AlwaysGood = this.Points.Count(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_4));
		this.VoxelesWithDoors = this.VoxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AICoversData.Class140.class140_0.method_5));
		this.VoxelesWithDoorsByObjects = this.VoxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AICoversData.Class140.class140_0.method_6));
		this.VoxelesWithEntrances = this.VoxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AICoversData.Class140.class140_0.method_7));
		List<GroupPoint> list = this.Points.Where(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_8)).ToList<GroupPoint>();
		this.PointsSingle = list.Count;
		this.PointsSingleFoliage = list.Count(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_9));
		this.InitForGamePoints();
		this.AIMinesPositions.InGameRestore(this);
		this.AIDangerPlacesHolder.InGameRestore(this);
		Debug.Log(string.Format("Restored  BushCovers:{0}  WallCovers:{1}(Shoot:{2},Ambush:{3})  VoxelesWithDoors:{4}/{5}  VoxelesWithEntrances:{6}", new object[]
		{
			this.BushCovers,
			this.WallCovers,
			this.ShootCovers,
			this.AmbushCovers,
			this.VoxelesWithDoors,
			this.VoxelesWithDoorsByObjects,
			this.VoxelesWithEntrances
		}));
		return true;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x0029822C File Offset: 0x0029642C
	public void AddRange(List<GroupPoint> blanketPoints)
	{
		if (this.Points == null)
		{
			this.Points = new List<GroupPoint>();
		}
		foreach (GroupPoint item in blanketPoints)
		{
			this.Points.Add(item);
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x00298294 File Offset: 0x00296494
	public Vector3Int GetIndexes(Vector3 pos)
	{
		int x = (int)((float)((int)(pos.x - this.MinVoxelesValues.x)) / 10f);
		int y = (int)((float)((int)(pos.y - this.MinVoxelesValues.y)) / 5f);
		int z = (int)((float)((int)(pos.z - this.MinVoxelesValues.z)) / 10f);
		return new Vector3Int(x, y, z);
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x002982FC File Offset: 0x002964FC
	public static NavGraphVoxelSimple smethod_0(AICoversData covers, Vector3 from)
	{
		NavGraphVoxelSimple voxelSafe = covers.GetVoxelSafe(from, false);
		if (voxelSafe != null)
		{
			return voxelSafe;
		}
		Vector3Int indexes = covers.GetIndexes(from);
		for (int i = 1; i < 10; i++)
		{
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in covers.GetVoxelesExtended(indexes.x, indexes.y, indexes.z, i, false))
			{
				if (navGraphVoxelSimple != null)
				{
					return navGraphVoxelSimple;
				}
			}
		}
		return null;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x00298394 File Offset: 0x00296594
	public NavGraphVoxelSimple GetVoxelSafe(Vector3 pos, bool withLogs = false)
	{
		int num = (int)((float)((int)(pos.x - this.MinVoxelesValues.x)) / 10f);
		int num2 = (int)((float)((int)(pos.y - this.MinVoxelesValues.y)) / 5f);
		int num3 = (int)((float)((int)(pos.z - this.MinVoxelesValues.z)) / 10f);
		num = Mathf.Clamp(num, 0, this.MaxX - 1);
		num2 = Mathf.Clamp(num2, 0, this.MaxY - 1);
		num3 = Mathf.Clamp(num3, 0, this.MaxZ - 1);
		if (withLogs)
		{
			Debug.LogError(string.Format("GetVoxelSafe graph voxel:  x:{0}  y:{1} z:{2}  MaxX:{3} MaxY:{4}  MaxZ:{5}  min:{6}   pos:{7}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxY,
				this.MaxZ,
				this.MinVoxelesValues,
				pos
			}));
		}
		NavGraphVoxelSimple result;
		try
		{
			result = this.VoxelesArray[num, num2, num3];
		}
		catch (Exception ex)
		{
			if (this.VoxelesArray == null)
			{
				Debug.LogError("Voxeles not INITED");
			}
			Debug.DrawRay(pos, Vector3.up * 50f, Color.yellow, 10f);
			Debug.LogError(string.Format("nav graph voxel error:  x:{0}  y:{1} z:{2}  MaxX:{3} MaxY:{4}  MaxZ:{5}", new object[]
			{
				num,
				num2,
				num3,
				this.MaxX,
				this.MaxY,
				this.MaxZ
			}));
			throw ex;
		}
		return result;
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x00298550 File Offset: 0x00296750
	public NavGraphVoxelSimple GetVoxelSafeByIndexes(int x, int y, int z)
	{
		x = Mathf.Clamp(x, 0, this.MaxX - 1);
		y = Mathf.Clamp(y, 0, this.MaxY - 1);
		z = Mathf.Clamp(z, 0, this.MaxZ - 1);
		return this.VoxelesArray[x, y, z];
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x002985A4 File Offset: 0x002967A4
	public GroupPoint GetClosestsPointInVoxelesExtended(int x, int y, int z, int rad, Vector3 pos, int? cg, bool withFoliage = true)
	{
		GroupPoint result = null;
		float num = float.MaxValue;
		int num2 = Mathf.Clamp(rad + x + 1, 0, this.MaxX - 1);
		int num3 = Mathf.Clamp(rad + y + 1, 0, this.MaxY - 1);
		int num4 = Mathf.Clamp(rad + z + 1, 0, this.MaxZ - 1);
		int num5 = Mathf.Clamp(x - rad, 0, this.MaxX - 1);
		int num6 = Mathf.Clamp(y - rad, 0, this.MaxY - 1);
		int num7 = Mathf.Clamp(z - rad, 0, this.MaxZ - 1);
		for (int i = num5; i < num2; i++)
		{
			for (int j = num6; j < num3; j++)
			{
				for (int k = num7; k < num4; k++)
				{
					NavGraphVoxelSimple navGraphVoxelSimple = this.VoxelesArray[i, j, k];
					if (navGraphVoxelSimple.Points.Count > 0)
					{
						for (int l = 0; l < navGraphVoxelSimple.Points.Count; l++)
						{
							GroupPoint groupPoint = navGraphVoxelSimple.Points[l];
							if ((withFoliage || groupPoint.CoverType != CoverType.Foliage) && (cg == null || groupPoint.ConnectionGroup == cg.Value))
							{
								float sqrMagnitude = (groupPoint.Position - pos).sqrMagnitude;
								if (sqrMagnitude < num)
								{
									num = sqrMagnitude;
									result = groupPoint;
								}
							}
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x00298710 File Offset: 0x00296910
	public List<NavGraphVoxelSimple> GetVoxelesExtended(int x, int y, int z, int rad, bool onlyWithPoints)
	{
		List<NavGraphVoxelSimple> list = new List<NavGraphVoxelSimple>();
		int num = Mathf.Clamp(rad + x + 1, 0, this.MaxX - 1);
		int num2 = Mathf.Clamp(rad + y + 1, 0, this.MaxY - 1);
		int num3 = Mathf.Clamp(rad + z + 1, 0, this.MaxZ - 1);
		int num4 = Mathf.Clamp(x - rad, 0, this.MaxX - 1);
		int num5 = Mathf.Clamp(y - rad, 0, this.MaxY - 1);
		int num6 = Mathf.Clamp(z - rad, 0, this.MaxZ - 1);
		for (int i = num4; i < num; i++)
		{
			for (int j = num5; j < num2; j++)
			{
				for (int k = num6; k < num3; k++)
				{
					NavGraphVoxelSimple navGraphVoxelSimple = this.VoxelesArray[i, j, k];
					bool flag = true;
					if (onlyWithPoints)
					{
						flag = (navGraphVoxelSimple.Points.Count > 0);
					}
					if (flag)
					{
						list.Add(navGraphVoxelSimple);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x0017DBD4 File Offset: 0x0017BDD4
	public void Clear()
	{
		AIVoxelesData voxels = this.Voxels;
		if (voxels != null)
		{
			voxels.Clear();
		}
		List<GroupPoint> points = this.Points;
		if (points != null)
		{
			points.Clear();
		}
		this._lastId = this.AIManualPointsHolder.GetMaxIdAndRecalcIds() + 1;
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00298808 File Offset: 0x00296A08
	public int GetNextPathId()
	{
		if (this._lastPathId <= 0)
		{
			int num;
			if (this.Ways.Count <= 0)
			{
				num = 0;
			}
			else
			{
				num = this.Ways.Max(new Func<GroupPointWay, int>(AICoversData.Class140.class140_0.method_10));
			}
			int a = num;
			int num2;
			if (this.Pathes.Count <= 0)
			{
				num2 = 0;
			}
			else
			{
				num2 = this.Pathes.Max(new Func<GroupPointPath, int>(AICoversData.Class140.class140_0.method_11));
			}
			int b = num2;
			this._lastPathId = Mathf.Max(a, b) + 1;
		}
		this._lastPathId++;
		return this._lastPathId;
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0017DC0B File Offset: 0x0017BE0B
	public int GetGroupPointNextId()
	{
		if (this._lastId <= 1)
		{
			this._lastId = this.Points.Count + 10;
		}
		this._lastId++;
		return this._lastId;
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x002988BC File Offset: 0x00296ABC
	public void InitForGamePoints()
	{
		foreach (GroupPoint groupPoint in this.Points)
		{
			groupPoint.InitForGame(this.AICorePointsHolder);
		}
		if (this.AIManualPointsHolder != null)
		{
			foreach (GroupPoint groupPoint2 in this.AIManualPointsHolder.ManualPoints)
			{
				groupPoint2.InitForGame(this.AICorePointsHolder);
			}
		}
		this._cache = new GClass411(this);
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00298978 File Offset: 0x00296B78
	public void CalcVoxelesCountTest()
	{
		List<NavGraphVoxelSimple> voxelsList = this.VoxelsList;
		int num = voxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AICoversData.Class140.class140_0.method_12));
		Debug.LogError(string.Format("Voxeles with nav mesh:{0} / total:{1}", num, voxelsList.Count));
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0017DC3E File Offset: 0x0017BE3E
	public void AddPath(GroupPointPath path)
	{
		this.Pathes.Add(path);
		this.Ways.Add(path.WayA);
		this.Ways.Add(path.WayB);
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x002989D4 File Offset: 0x00296BD4
	public bool DeletePath(GroupPointPath path)
	{
		if (!this.Pathes.Remove(path))
		{
			return false;
		}
		this.Ways.Remove(path.WayA);
		this.Ways.Remove(path.WayB);
		path.WayA.Target.RemoveWay(path.WayB);
		path.WayB.Target.RemoveWay(path.WayA);
		return true;
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00298A44 File Offset: 0x00296C44
	public void AddFoliagePoint(List<GClass414> grass, AITriangleData triangles)
	{
		foreach (GClass414 gclass in grass)
		{
			gclass.Point.CoverType = CoverType.Foliage;
			NavPoint navPoint = AICoversData.smethod_1(triangles, gclass.Point);
			this.method_0(navPoint, gclass.Triangle, triangles);
			this.Points.Add(gclass.Point);
		}
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00298AC4 File Offset: 0x00296CC4
	public void AddPortalPoint(GroupPoint point, AITriangleData triangles, NavTriangle triangle)
	{
		point.CoverType = CoverType.Wall;
		NavPoint navPoint = AICoversData.smethod_1(triangles, point);
		this.method_0(navPoint, triangle, triangles);
		this.Points.Add(point);
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00298AF8 File Offset: 0x00296CF8
	public static NavPoint smethod_1(AITriangleData triangles, GroupPoint point)
	{
		NavPoint navPoint;
		if (point.ParentNavPoint <= 0)
		{
			navPoint = triangles.GetPointNew(point.Position);
			triangles.TryAddPoint(navPoint);
			point.ParentNavPoint = navPoint.Id;
		}
		else
		{
			navPoint = triangles.GetPoint(point.ParentNavPoint);
		}
		return navPoint;
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x00298B40 File Offset: 0x00296D40
	public void OnDrawGizmosSelected()
	{
		if (this.Points == null)
		{
			return;
		}
		int num = this.DistDraw * this.DistDraw;
		Vector3 position = Camera.current.transform.position;
		if (this.DrawPoints)
		{
			int num2 = 0;
			IEnumerable<GroupPoint> source = this.Points;
			if (this.DrawConnectionGroup >= 0)
			{
				source = source.Where(new Func<GroupPoint, bool>(this.method_1));
			}
			if (this.DrawCorePoint >= 0)
			{
				source = source.Where(new Func<GroupPoint, bool>(this.method_2));
			}
			if (this.DrawPlaceId >= 0)
			{
				source = source.Where(new Func<GroupPoint, bool>(this.method_3));
			}
			if (this.DrawPointsOnlyIsGoodInsideBuilding)
			{
				source = source.Where(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_13));
			}
			if (this.DrawPointsOnlyIdEnvironment)
			{
				source = source.Where(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_14));
			}
			if (this.DrawPointsSpecial > (ECoverPointSpecial)0)
			{
				source = source.Where(new Func<GroupPoint, bool>(this.method_4));
			}
			if (this.DrawPointsOnlyBush)
			{
				source = source.Where(new Func<GroupPoint, bool>(AICoversData.Class140.class140_0.method_15));
			}
			List<GroupPoint> list = source.ToList<GroupPoint>();
			int num3 = 0;
			foreach (GroupPoint groupPoint in list)
			{
				float sqrMagnitude = (groupPoint.Position - position).sqrMagnitude;
				num2++;
				if (sqrMagnitude < (float)num)
				{
					num3++;
					groupPoint.DrawGizmos(this.DrawPointsWays, this.DrawPointsWithCore, this.GroupPonitUpRay);
				}
			}
			this.SelectedPointsCount = string.Format("{0} Draw:{1}", list.Count, num3);
		}
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x00298D2C File Offset: 0x00296F2C
	public void method_0(NavPoint navPoint, NavTriangle triangle, AITriangleData data)
	{
		foreach (NavPoint p in triangle.Points)
		{
			NavEdge item = new NavEdge(data.GetId(), p, navPoint, null);
			navPoint.Edges.Add(item);
			navPoint.Edges.Add(item);
			data.Edge.Add(item);
		}
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x00298DB0 File Offset: 0x00296FB0
	public void ClearDoors()
	{
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
		{
			navGraphVoxelSimple.ClearDoors();
		}
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x00298E04 File Offset: 0x00297004
	public void ClearLootPoints()
	{
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
		{
			navGraphVoxelSimple.ClearLootPoints();
		}
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00298E58 File Offset: 0x00297058
	public void RemovePoint(GroupPoint point)
	{
		this.Points.Remove(point);
		this.Voxels.RemovePoint(point);
		foreach (GroupPointWay groupPointWay in point.NeighbourhoodsWays)
		{
			this.Ways.Remove(groupPointWay);
			GroupPoint target = groupPointWay.Target;
			List<GroupPointWay> list = new List<GroupPointWay>();
			foreach (GroupPointWay groupPointWay2 in target.NeighbourhoodsWays)
			{
				if (groupPointWay2.Target.Id == point.Id)
				{
					list.Add(groupPointWay2);
				}
			}
			foreach (GroupPointWay groupPointWay3 in list)
			{
				target.RemoveWay(groupPointWay3);
				this.Ways.Remove(groupPointWay3);
			}
		}
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x00298F88 File Offset: 0x00297188
	public static List<GroupPoint> GetClosests(GroupPoint toClose, int count, List<GroupPoint> toChoose)
	{
		AICoversData.Class141 @class = new AICoversData.Class141();
		@class.toClose = toClose;
		toChoose.Sort(new Comparison<GroupPoint>(@class.method_0));
		List<GroupPoint> list = new List<GroupPoint>();
		int num = 0;
		while (num < toChoose.Count && num < count)
		{
			GroupPoint groupPoint = toChoose[num];
			if (groupPoint.Id != @class.toClose.Id)
			{
				list.Add(groupPoint);
			}
			num++;
		}
		return list;
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x00298FF4 File Offset: 0x002971F4
	public GroupPoint GetClosest(Vector3 pos)
	{
		AICoversData.Class142 @class = new AICoversData.Class142();
		@class.aicoversData_0 = this;
		@class.pos = pos;
		if (this.Points.Count == 0)
		{
			return null;
		}
		int nearEntity = GClass369.GetNearEntity(this.Points.Count, new Func<int, Vector3>(@class.method_0));
		return this.Points[nearEntity];
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00299050 File Offset: 0x00297250
	public GroupPoint GetClosest(Vector3 pos, int connectionGroupId)
	{
		AICoversData.Class143 @class = new AICoversData.Class143();
		@class.connectionGroupId = connectionGroupId;
		@class.pos = pos;
		if (this.Points.Count == 0)
		{
			return null;
		}
		@class.connectionGroupOnly = this.Points.Where(new Func<GroupPoint, bool>(@class.method_0)).ToList<GroupPoint>();
		int nearEntity = GClass369.GetNearEntity(@class.connectionGroupOnly.Count, new Func<int, Vector3>(@class.method_1));
		return @class.connectionGroupOnly[nearEntity];
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x0017DC6E File Offset: 0x0017BE6E
	public List<CustomNavigationPoint> GetCovers(int botId)
	{
		return this._cache.GetCovers(botId);
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x0017DC7C File Offset: 0x0017BE7C
	public void CachePoints()
	{
		this._cache.PreCache(30);
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x0017DC8B File Offset: 0x0017BE8B
	[CompilerGenerated]
	public bool method_1(GroupPoint x)
	{
		return x.ConnectionGroup == this.DrawConnectionGroup;
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x0017DC9B File Offset: 0x0017BE9B
	[CompilerGenerated]
	public bool method_2(GroupPoint x)
	{
		return x.CorePointId == this.DrawCorePoint;
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x0017DCAB File Offset: 0x0017BEAB
	[CompilerGenerated]
	public bool method_3(GroupPoint x)
	{
		return x.PlaceId == this.DrawPlaceId;
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0017DCBB File Offset: 0x0017BEBB
	[CompilerGenerated]
	public bool method_4(GroupPoint x)
	{
		return x.Special.HasFlag(this.DrawPointsSpecial);
	}

	// Token: 0x04000AA1 RID: 2721
	[SerializeField]
	public List<GroupPoint> Points = new List<GroupPoint>();

	// Token: 0x04000AA2 RID: 2722
	public AIVoxelesData Voxels;

	// Token: 0x04000AA3 RID: 2723
	public AIPatrolsData Patrols;

	// Token: 0x04000AA4 RID: 2724
	public AIManualPointsHolder AIManualPointsHolder;

	// Token: 0x04000AA5 RID: 2725
	public AICorePointHolder AICorePointsHolder;

	// Token: 0x04000AA6 RID: 2726
	public AIMinesPositionsHolder AIMinesPositions;

	// Token: 0x04000AA7 RID: 2727
	public AIDangerPlacesHolder AIDangerPlacesHolder;

	// Token: 0x04000AA8 RID: 2728
	public AIPlaceInfoHolder AIPlaceInfoHolder;

	// Token: 0x04000AA9 RID: 2729
	public BotZoneEntranceInfo EntranceInfo;

	// Token: 0x04000AAA RID: 2730
	public List<GroupPointPath> Pathes = new List<GroupPointPath>();

	// Token: 0x04000AAB RID: 2731
	public List<GroupPointWay> Ways = new List<GroupPointWay>();

	// Token: 0x04000AAC RID: 2732
	[SerializeField]
	private int _lastId;

	// Token: 0x04000AAD RID: 2733
	private int _lastPathId = -1;

	// Token: 0x04000AAE RID: 2734
	private GClass411 _cache;

	// Token: 0x04000AAF RID: 2735
	public bool DrawPointsWithCore;

	// Token: 0x04000AB0 RID: 2736
	public bool DrawPointsWays;

	// Token: 0x04000AB1 RID: 2737
	public bool DrawPoints;

	// Token: 0x04000AB2 RID: 2738
	public bool DrawPointsOnlyBush;

	// Token: 0x04000AB3 RID: 2739
	public bool DrawPointsOnlyIsGoodInsideBuilding;

	// Token: 0x04000AB4 RID: 2740
	public bool DrawPointsOnlyIdEnvironment;

	// Token: 0x04000AB5 RID: 2741
	public ECoverPointSpecial DrawPointsSpecial;

	// Token: 0x04000AB6 RID: 2742
	public string SelectedPointsCount;

	// Token: 0x04000AB7 RID: 2743
	public int DrawPlaceId = -1;

	// Token: 0x04000AB8 RID: 2744
	public int DrawCorePoint = -1;

	// Token: 0x04000AB9 RID: 2745
	public int DrawConnectionGroup = -1;

	// Token: 0x04000ABA RID: 2746
	public float GroupPonitUpRay = -1f;

	// Token: 0x04000ABB RID: 2747
	public int DistDraw = 20;

	// Token: 0x04000AC9 RID: 2761
	public string NetSteps;

	// Token: 0x04000ACA RID: 2762
	public string UnconnctedMiniGroups;

	// Token: 0x04000ACB RID: 2763
	public string CoverByPortals;

	// Token: 0x0200223D RID: 8765
	[CompilerGenerated]
	[Serializable]
	public class Class140
	{
		// Token: 0x06010DC5 RID: 69061 RVA: 0x0022F52D File Offset: 0x0022D72D
		public bool method_0(GroupPoint x)
		{
			return x.CoverType == CoverType.Foliage;
		}

		// Token: 0x06010DC6 RID: 69062 RVA: 0x0022F538 File Offset: 0x0022D738
		public bool method_1(GroupPoint x)
		{
			return x.CoverType == CoverType.Wall;
		}

		// Token: 0x06010DC7 RID: 69063 RVA: 0x0022F543 File Offset: 0x0022D743
		public bool method_2(GroupPoint x)
		{
			return x.PointWithNeighborType == PointWithNeighborType.cover || x.PointWithNeighborType == PointWithNeighborType.both;
		}

		// Token: 0x06010DC8 RID: 69064 RVA: 0x0022F558 File Offset: 0x0022D758
		public bool method_3(GroupPoint x)
		{
			return x.PointWithNeighborType == PointWithNeighborType.ambush;
		}

		// Token: 0x06010DC9 RID: 69065 RVA: 0x0022F563 File Offset: 0x0022D763
		public bool method_4(GroupPoint x)
		{
			return x.AlwaysGood;
		}

		// Token: 0x06010DCA RID: 69066 RVA: 0x0022F56B File Offset: 0x0022D76B
		public bool method_5(NavGraphVoxelSimple x)
		{
			return x.DoorLinksIds.Count > 0;
		}

		// Token: 0x06010DCB RID: 69067 RVA: 0x0022F57B File Offset: 0x0022D77B
		public bool method_6(NavGraphVoxelSimple x)
		{
			return x.DoorLinks.Count > 0;
		}

		// Token: 0x06010DCC RID: 69068 RVA: 0x0022F58B File Offset: 0x0022D78B
		public bool method_7(NavGraphVoxelSimple x)
		{
			return x.EntrancesIds.Count > 0;
		}

		// Token: 0x06010DCD RID: 69069 RVA: 0x0022F59B File Offset: 0x0022D79B
		public bool method_8(GroupPoint x)
		{
			return x.NeighbourhoodsWaysIds.Count == 0;
		}

		// Token: 0x06010DCE RID: 69070 RVA: 0x0022F5AB File Offset: 0x0022D7AB
		public bool method_9(GroupPoint x)
		{
			return x.CoverType == CoverType.Foliage;
		}

		// Token: 0x06010DCF RID: 69071 RVA: 0x0022F5B6 File Offset: 0x0022D7B6
		public int method_10(GroupPointWay x)
		{
			return x.Id;
		}

		// Token: 0x06010DD0 RID: 69072 RVA: 0x0022F5BE File Offset: 0x0022D7BE
		public int method_11(GroupPointPath x)
		{
			return x.IdPath;
		}

		// Token: 0x06010DD1 RID: 69073 RVA: 0x0022F5C6 File Offset: 0x0022D7C6
		public bool method_12(NavGraphVoxelSimple x)
		{
			return x.HaveNavMesh;
		}

		// Token: 0x06010DD2 RID: 69074 RVA: 0x0022F5CE File Offset: 0x0022D7CE
		public bool method_13(GroupPoint x)
		{
			return x.IsGoodInsideBuilding;
		}

		// Token: 0x06010DD3 RID: 69075 RVA: 0x0022F5D6 File Offset: 0x0022D7D6
		public bool method_14(GroupPoint x)
		{
			return x.IdEnvironment > 0;
		}

		// Token: 0x06010DD4 RID: 69076 RVA: 0x0022F5E1 File Offset: 0x0022D7E1
		public bool method_15(GroupPoint x)
		{
			return x.CoverType == CoverType.Foliage;
		}

		// Token: 0x0400D031 RID: 53297
		public static readonly AICoversData.Class140 class140_0 = new AICoversData.Class140();

		// Token: 0x0400D032 RID: 53298
		public static Func<GroupPoint, bool> func_0;

		// Token: 0x0400D033 RID: 53299
		public static Func<GroupPoint, bool> func_1;

		// Token: 0x0400D034 RID: 53300
		public static Func<GroupPoint, bool> func_2;

		// Token: 0x0400D035 RID: 53301
		public static Func<GroupPoint, bool> func_3;

		// Token: 0x0400D036 RID: 53302
		public static Func<GroupPoint, bool> func_4;

		// Token: 0x0400D037 RID: 53303
		public static Func<NavGraphVoxelSimple, bool> func_5;

		// Token: 0x0400D038 RID: 53304
		public static Func<NavGraphVoxelSimple, bool> func_6;

		// Token: 0x0400D039 RID: 53305
		public static Func<NavGraphVoxelSimple, bool> func_7;

		// Token: 0x0400D03A RID: 53306
		public static Func<GroupPoint, bool> func_8;

		// Token: 0x0400D03B RID: 53307
		public static Func<GroupPoint, bool> func_9;

		// Token: 0x0400D03C RID: 53308
		public static Func<GroupPointWay, int> func_10;

		// Token: 0x0400D03D RID: 53309
		public static Func<GroupPointPath, int> func_11;

		// Token: 0x0400D03E RID: 53310
		public static Func<NavGraphVoxelSimple, bool> func_12;

		// Token: 0x0400D03F RID: 53311
		public static Func<GroupPoint, bool> func_13;

		// Token: 0x0400D040 RID: 53312
		public static Func<GroupPoint, bool> func_14;

		// Token: 0x0400D041 RID: 53313
		public static Func<GroupPoint, bool> func_15;
	}

	// Token: 0x0200223E RID: 8766
	[CompilerGenerated]
	public class Class141
	{
		// Token: 0x06010DD6 RID: 69078 RVA: 0x00644ADC File Offset: 0x00642CDC
		public int method_0(GroupPoint x, GroupPoint y)
		{
			float sqrMagnitude = (x.Position - this.toClose.Position).sqrMagnitude;
			float sqrMagnitude2 = (y.Position - this.toClose.Position).sqrMagnitude;
			if (sqrMagnitude > sqrMagnitude2)
			{
				return 1;
			}
			if (sqrMagnitude2 > sqrMagnitude)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0400D042 RID: 53314
		public GroupPoint toClose;
	}

	// Token: 0x0200223F RID: 8767
	[CompilerGenerated]
	public class Class142
	{
		// Token: 0x06010DD8 RID: 69080 RVA: 0x0022F5FC File Offset: 0x0022D7FC
		public Vector3 method_0(int i)
		{
			return this.aicoversData_0.Points[i].Position - this.pos;
		}

		// Token: 0x0400D043 RID: 53315
		public AICoversData aicoversData_0;

		// Token: 0x0400D044 RID: 53316
		public Vector3 pos;
	}

	// Token: 0x02002240 RID: 8768
	[CompilerGenerated]
	public class Class143
	{
		// Token: 0x06010DDA RID: 69082 RVA: 0x0022F627 File Offset: 0x0022D827
		public bool method_0(GroupPoint x)
		{
			return x.ConnectionGroup == this.connectionGroupId;
		}

		// Token: 0x06010DDB RID: 69083 RVA: 0x0022F637 File Offset: 0x0022D837
		public Vector3 method_1(int i)
		{
			return this.connectionGroupOnly[i].Position - this.pos;
		}

		// Token: 0x0400D045 RID: 53317
		public int connectionGroupId;

		// Token: 0x0400D046 RID: 53318
		public List<GroupPoint> connectionGroupOnly;

		// Token: 0x0400D047 RID: 53319
		public Vector3 pos;
	}
}
