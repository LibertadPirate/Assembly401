using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Koenigz.PerfectCulling.SamplingProviders;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C24 RID: 3108
	public class PerfectCullingCrossSceneVolume : PerfectCullingBakingBehaviour, GClass879.GInterface33
	{
		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06006024 RID: 24612 RVA: 0x001B8251 File Offset: 0x001B6451
		public static IReadOnlyCollection<PerfectCullingCrossSceneVolume> AllCrossSceneVolumes
		{
			get
			{
				return PerfectCullingCrossSceneVolume.list_0;
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06006025 RID: 24613 RVA: 0x001B8258 File Offset: 0x001B6458
		public bool IsFineVolume
		{
			get
			{
				return base.GetComponent<ExcludeInnerVolumeSamplingProvider>() == null;
			}
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x001B8266 File Offset: 0x001B6466
		public PerfectCullingCrossSceneVolume.BakeDescriptor GetBakeDescriptor(PerfectCullingCrossSceneGroup group)
		{
			return this.GetBakeDescriptor(new GuidReference(group.GetComponent<GuidComponent>()));
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x00400448 File Offset: 0x003FE648
		public PerfectCullingCrossSceneVolume.BakeDescriptor GetBakeDescriptor(GuidReference groupId)
		{
			PerfectCullingCrossSceneVolume.Class860 @class = new PerfectCullingCrossSceneVolume.Class860();
			@class.groupId = groupId;
			return this.bakeDescriptors.Find(new Predicate<PerfectCullingCrossSceneVolume.BakeDescriptor>(@class.method_0));
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x0040047C File Offset: 0x003FE67C
		public IReadOnlyCollection<int> GetUniqueBakeCellSizes()
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (PerfectCullingCrossSceneVolume.BakeDescriptor bakeDescriptor in this.bakeDescriptors)
			{
				hashSet.Add(bakeDescriptor.bakeCellSizeType);
			}
			return hashSet;
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x001B8279 File Offset: 0x001B6479
		public static Vector3 ToBakeCellSize(int type)
		{
			return Vector3.one * PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[type];
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x004004E0 File Offset: 0x003FE6E0
		public PerfectCullingCrossSceneVolume.BakeDescriptor GetBakeDescriptor(string groupId)
		{
			PerfectCullingCrossSceneVolume.Class861 @class = new PerfectCullingCrossSceneVolume.Class861();
			@class.groupId = groupId;
			return this.bakeDescriptors.Find(new Predicate<PerfectCullingCrossSceneVolume.BakeDescriptor>(@class.method_0));
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x0600602B RID: 24619 RVA: 0x001B828C File Offset: 0x001B648C
		public string VolumeGuid
		{
			get
			{
				return this._volumeGuid;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600602C RID: 24620 RVA: 0x001B8294 File Offset: 0x001B6494
		// (set) Token: 0x0600602D RID: 24621 RVA: 0x00400514 File Offset: 0x003FE714
		[SerializeField]
		public Bounds volumeBakeBounds
		{
			get
			{
				return new Bounds(base.transform.position, this.volumeSize);
			}
			set
			{
				base.transform.position = value.center;
				this.volumeSize = new Vector3(Mathf.Max(1f, value.size.x), Mathf.Max(1f, value.size.y), Mathf.Max(1f, value.size.z));
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x0600602E RID: 24622 RVA: 0x00400580 File Offset: 0x003FE780
		// (set) Token: 0x0600602F RID: 24623 RVA: 0x001B82AC File Offset: 0x001B64AC
		public Vector3 HandleSized
		{
			get
			{
				return this.volumeBakeBounds.size;
			}
			set
			{
				this.volumeBakeBounds = new Bounds(base.transform.position, value);
			}
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x0040059C File Offset: 0x003FE79C
		public PerfectCullingCrossSceneVolume.BakeDescriptor AddBakeDescriptor()
		{
			PerfectCullingCrossSceneVolume.BakeDescriptor bakeDescriptor = new PerfectCullingCrossSceneVolume.BakeDescriptor();
			this.bakeDescriptors.Add(bakeDescriptor);
			return bakeDescriptor;
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x004005BC File Offset: 0x003FE7BC
		public bool HasGroup(PerfectCullingCrossSceneGroup group)
		{
			foreach (PerfectCullingCrossSceneVolume.BakeDescriptor bakeDescriptor in this.bakeDescriptors)
			{
				if (bakeDescriptor.crossSceneGroup != null && bakeDescriptor.GetGroup() == group)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x0040062C File Offset: 0x003FE82C
		public void FixVolumeSize()
		{
			Bounds volumeBakeBounds = this.volumeBakeBounds;
			volumeBakeBounds.size = GClass1228.Snap(volumeBakeBounds.size, this.MaxCellSize);
			this.volumeBakeBounds = volumeBakeBounds;
		}

		// Token: 0x06006033 RID: 24627 RVA: 0x00400660 File Offset: 0x003FE860
		public void ScheduleBake(List<int> bakeDescriptors, bool forceBakeAllNow = true)
		{
			if (bakeDescriptors.Count == 0)
			{
				PerfectCullingCrossSceneVolume.bakeDescriptor_0 = null;
				return;
			}
			this.FixVolumeSize();
			PerfectCullingCrossSceneVolume.list_1 = new List<int>(bakeDescriptors);
			for (int i = 0; i < PerfectCullingCrossSceneVolume.list_1.Count; i++)
			{
				GClass1216.ScheduleBake(new GClass1204
				{
					BakingBehaviour = this,
					AdditionalOccluders = null
				});
			}
			if (forceBakeAllNow)
			{
				GClass1216.BakeAllScheduled();
			}
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x001B82C5 File Offset: 0x001B64C5
		public void RemoteForceBakeSingle(int bakeDescId)
		{
			PerfectCullingCrossSceneVolume.list_1 = new List<int>();
			PerfectCullingCrossSceneVolume.list_1.Add(bakeDescId);
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06006035 RID: 24629 RVA: 0x004006C4 File Offset: 0x003FE8C4
		public float MaxCellSize
		{
			get
			{
				float num = 0f;
				foreach (PerfectCullingCrossSceneVolume.BakeDescriptor bakeDescriptor in this.bakeDescriptors)
				{
					if (PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[bakeDescriptor.bakeCellSizeType] > num)
					{
						num = PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[bakeDescriptor.bakeCellSizeType];
					}
				}
				return num;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06006036 RID: 24630 RVA: 0x001B82DC File Offset: 0x001B64DC
		public static PerfectCullingCrossSceneVolume.BakeDescriptor ActiveBakeDescriptor
		{
			get
			{
				return PerfectCullingCrossSceneVolume.bakeDescriptor_0;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06006037 RID: 24631 RVA: 0x001B82E3 File Offset: 0x001B64E3
		public override PerfectCullingBakeData BakeData
		{
			get
			{
				return PerfectCullingResourcesLocator.Instance.tempVolumeBakeData;
			}
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x001B82EF File Offset: 0x001B64EF
		public override void SetBakeData(PerfectCullingBakeData bakeData)
		{
			throw new InvalidOperationException("Not allowed");
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06006039 RID: 24633 RVA: 0x001B82FB File Offset: 0x001B64FB
		// (set) Token: 0x0600603A RID: 24634 RVA: 0x001B830C File Offset: 0x001B650C
		public override PerfectCullingBakeGroup[] bakeGroups
		{
			get
			{
				return PerfectCullingCrossSceneVolume.bakeDescriptor_0.GetGroup().bakeGroups;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x0600603B RID: 24635 RVA: 0x001B8313 File Offset: 0x001B6513
		// (set) Token: 0x0600603C RID: 24636 RVA: 0x001B831F File Offset: 0x001B651F
		public override List<Renderer> additionalOccluders
		{
			get
			{
				return PerfectCullingCrossSceneVolume.bakeDescriptor_0.GetAdditionalOccluders();
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x0600603D RID: 24637 RVA: 0x001B8326 File Offset: 0x001B6526
		public PerfectCullingVolumeBakeData volumeBakeData
		{
			get
			{
				return PerfectCullingResourcesLocator.Instance.tempVolumeBakeData;
			}
		}

		// Token: 0x0600603E RID: 24638 RVA: 0x00400734 File Offset: 0x003FE934
		public override void InitializeBake()
		{
			if (PerfectCullingCrossSceneVolume.list_1.Count == 0)
			{
				throw new InvalidOperationException("Bake ids empty.");
			}
			int index = PerfectCullingCrossSceneVolume.list_1[0];
			PerfectCullingCrossSceneVolume.bakeDescriptor_0 = this.bakeDescriptors[index];
			PerfectCullingCrossSceneVolume.list_1.RemoveAt(0);
			Debug.Log("Starting bake " + base.gameObject.name + " - " + PerfectCullingCrossSceneVolume.bakeDescriptor_0.crossSceneGroup.gameObject.name);
		}

		// Token: 0x0600603F RID: 24639 RVA: 0x004007B4 File Offset: 0x003FE9B4
		public override bool PreBake()
		{
			this.volumeSize = new Vector3((float)((int)this.volumeSize.x), (float)((int)this.volumeSize.y), (float)((int)this.volumeSize.z));
			Vector3 bakeCellSize = PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize;
			Vector3 cellCount = new Vector3(this.volumeSize.x / bakeCellSize.x, this.volumeSize.y / bakeCellSize.y, this.volumeSize.z / bakeCellSize.z);
			this.volumeBakeData.volumeGuid = this._volumeGuid;
			this.volumeBakeData.SetVolumeBakeData(bakeCellSize, cellCount);
			return (int)this.volumeBakeData.cellCount.x != 0 && (int)this.volumeBakeData.cellCount.y != 0 && (int)this.volumeBakeData.cellCount.z != 0;
		}

		// Token: 0x06006040 RID: 24640 RVA: 0x00400898 File Offset: 0x003FEA98
		public override void PostBake()
		{
			int mergeIterations = PerfectCullingCrossSceneVolume.bakeDescriptor_0.mergeIterations;
			for (int i = 0; i < mergeIterations; i++)
			{
				this.volumeBakeData.MergeDownsample();
			}
			this.volumeBakeData.groupGuid = PerfectCullingCrossSceneVolume.bakeDescriptor_0.crossSceneGroup.ObjectGuid.ToString("N");
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06006041 RID: 24641 RVA: 0x001B8332 File Offset: 0x001B6532
		public int CellCount
		{
			get
			{
				return GClass1225.CalculateNumberOfCells(this.volumeSize, PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize);
			}
		}

		// Token: 0x06006042 RID: 24642 RVA: 0x004008F0 File Offset: 0x003FEAF0
		public List<Vector3> method_0(Vector3 overrideBakeCellSize, Space space = Space.World, int maxPoints = 0)
		{
			base.InitializeAllSamplingProviders();
			int num = GClass1225.CalculateNumberOfCells(this.volumeSize, overrideBakeCellSize);
			int num2 = (maxPoints > 0) ? maxPoints : num;
			List<Vector3> list = new List<Vector3>();
			int num3 = 0;
			int num4 = 0;
			while (num4 < num && num3 < num2)
			{
				Vector3 samplingPositionAt = this.GetSamplingPositionAt(num4, overrideBakeCellSize, space);
				if (base.SamplingProvidersIsPositionActive(samplingPositionAt))
				{
					list.Add(samplingPositionAt);
					num3++;
				}
				num4++;
			}
			return list;
		}

		// Token: 0x06006043 RID: 24643 RVA: 0x00400958 File Offset: 0x003FEB58
		public override List<Vector3> GetSamplingPositions(Space space = Space.Self)
		{
			List<Vector3> list = new List<Vector3>(this.CellCount);
			for (int i = 0; i < this.CellCount; i++)
			{
				list.Add(this.GetSamplingPositionAt(i, PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize, space));
			}
			return list;
		}

		// Token: 0x06006044 RID: 24644 RVA: 0x001B8349 File Offset: 0x001B6549
		public IEnumerable<Vector3?> GetSamplingPositionsEnum(Vector3 cellSize, Space space = Space.Self)
		{
			int num = GClass1225.CalculateNumberOfCells(this.volumeSize, cellSize);
			int num2;
			for (int i = 0; i < num; i = num2)
			{
				yield return new Vector3?(this.GetSamplingPositionAt(i, cellSize, space));
				num2 = i + 1;
			}
			Vector3? vector = null;
			yield break;
		}

		// Token: 0x06006045 RID: 24645 RVA: 0x0040099C File Offset: 0x003FEB9C
		public List<Vector3> GetSamplingPositions(Vector3 cellSize, Space space = Space.Self)
		{
			int num = GClass1225.CalculateNumberOfCells(this.volumeSize, cellSize);
			List<Vector3> list = new List<Vector3>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(this.GetSamplingPositionAt(i, cellSize, space));
			}
			return list;
		}

		// Token: 0x06006046 RID: 24646 RVA: 0x004009DC File Offset: 0x003FEBDC
		public override int GetIndexForWorldPos(Vector3 worldPos, out bool isOutOfBounds)
		{
			return GClass1225.GetIndexForWorldPos(worldPos, base.transform.position, base.transform.rotation, this.volumeSize, base.transform.rotation, GClass1225.CalculateCellCount(this.volumeSize, PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize), PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize, out isOutOfBounds);
		}

		// Token: 0x06006047 RID: 24647 RVA: 0x001B8367 File Offset: 0x001B6567
		public override Vector3 GetWorldPositionForIndex(int index)
		{
			return this.GetSamplingPositionAt(index, PerfectCullingCrossSceneVolume.bakeDescriptor_0.bakeCellSize, Space.World);
		}

		// Token: 0x06006048 RID: 24648 RVA: 0x00400A38 File Offset: 0x003FEC38
		public Vector3 GetSamplingPositionAt(int index, Vector3 cellSize, Space space = Space.Self)
		{
			Vector3 gridSize = new Vector3(this.volumeSize.x / cellSize.x, this.volumeSize.y / cellSize.y, this.volumeSize.z / cellSize.z);
			return this.GetSamplingPositionAt(index, gridSize, cellSize, space);
		}

		// Token: 0x06006049 RID: 24649 RVA: 0x00400A8C File Offset: 0x003FEC8C
		public Vector3 GetSamplingPositionAt(int index, Vector3 gridSize, Vector3 cellSize, Space space = Space.Self)
		{
			Vector3 vector = gridSize * 0.5f;
			int num;
			int num2;
			int num3;
			GClass1225.UnflattenToXYZ(index, out num, out num2, out num3, gridSize);
			Vector3 vector2 = cellSize / 2f + new Vector3((float)num * cellSize.x, (float)num2 * cellSize.y, (float)num3 * cellSize.z) - new Vector3(vector.x * cellSize.x, vector.y * cellSize.y, vector.z * cellSize.z);
			if (space == Space.World)
			{
				return base.transform.position + base.transform.rotation * vector2;
			}
			return vector2;
		}

		// Token: 0x0600604A RID: 24650 RVA: 0x00400B40 File Offset: 0x003FED40
		public static Vector3 GetSamplingPositionAtMT(int index, Vector3 cellSize, Vector3 volumeSize, Vector3 volumePosition, Quaternion volumeRotation, Space space = Space.Self)
		{
			Vector3 vector = new Vector3(volumeSize.x / cellSize.x, volumeSize.y / cellSize.y, volumeSize.z / cellSize.z);
			Vector3 vector2 = vector * 0.5f;
			int num;
			int num2;
			int num3;
			GClass1225.UnflattenToXYZ(index, out num, out num2, out num3, vector);
			Vector3 vector3 = cellSize / 2f + new Vector3((float)num * cellSize.x, (float)num2 * cellSize.y, (float)num3 * cellSize.z) - new Vector3(vector2.x * cellSize.x, vector2.y * cellSize.y, vector2.z * cellSize.z);
			if (space == Space.World)
			{
				return volumePosition + volumeRotation * vector3;
			}
			return vector3;
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x001B837B File Offset: 0x001B657B
		public override int GetBakeHash()
		{
			return PerfectCullingCrossSceneVolume.bakeDescriptor_0.GetGroup().GetBakeHash();
		}

		// Token: 0x0600604C RID: 24652 RVA: 0x00400C10 File Offset: 0x003FEE10
		public override void CullAdditionalOccluders(ref HashSet<Renderer> additionalOccluders)
		{
			if (additionalOccluders == null)
			{
				return;
			}
			Bounds bounds = new Bounds(base.transform.position, this.volumeSize);
			HashSet<Renderer> hashSet = new HashSet<Renderer>();
			foreach (Renderer renderer in additionalOccluders)
			{
				if (bounds.Intersects(renderer.bounds))
				{
					hashSet.Add(renderer);
				}
			}
			additionalOccluders = hashSet;
		}

		// Token: 0x0600604D RID: 24653 RVA: 0x001B838C File Offset: 0x001B658C
		public override void PostProcessBakeData(PerfectCullingBakeData data)
		{
		}

		// Token: 0x0600604E RID: 24654 RVA: 0x001B838E File Offset: 0x001B658E
		public void OnDestroy()
		{
			this.method_1();
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x001B8396 File Offset: 0x001B6596
		public override void Start()
		{
			this.method_2();
		}

		// Token: 0x06006050 RID: 24656 RVA: 0x00400C98 File Offset: 0x003FEE98
		public void method_1()
		{
			PerfectCullingCrossSceneVolume.list_0.Remove(this);
			if (this.list_2 != null)
			{
				if (PerfectCullingCrossSceneSampler.Instance != null)
				{
					PerfectCullingCrossSceneSampler.Instance.AwaitWorkJobFinish();
				}
				foreach (PerfectCullingCrossSceneVolume.GClass1254 gclass in this.list_2)
				{
					PerfectCullingCrossSceneVolume.AllRuntimeCrossGroupVolumes.Remove(gclass);
					foreach (VisibilityIndicesClass<ushort> visibilityIndicesClass in gclass.syncSamples.Values)
					{
						if (visibilityIndicesClass != VisibilityIndicesClass<ushort>.Empty)
						{
							GClass1245.ReuseCellArray(visibilityIndicesClass);
						}
					}
					gclass.syncSamples.Clear();
					gclass.streamer.Dispose();
					gclass.streamer = null;
				}
				this.list_2.Clear();
				this.list_2 = null;
			}
		}

		// Token: 0x06006051 RID: 24657 RVA: 0x001B839E File Offset: 0x001B659E
		public void method_2()
		{
			PerfectCullingCrossSceneVolume.list_0.Add(this);
			this.runtimeVolumeBounds = this.volumeBakeBounds;
		}

		// Token: 0x06006052 RID: 24658 RVA: 0x00400DA0 File Offset: 0x003FEFA0
		public void ReplaceGroups(List<PerfectCullingCrossSceneGroup> newGroups)
		{
			this.bakeDescriptors = new List<PerfectCullingCrossSceneVolume.BakeDescriptor>();
			foreach (PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup in newGroups)
			{
				this.AddBakeDescriptor().crossSceneGroup = new GuidReference(perfectCullingCrossSceneGroup.GetComponent<GuidComponent>());
			}
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x00400E0C File Offset: 0x003FF00C
		public static int GetFrameHashNoOrientation(Vector3 pos, VisibilityIndicesClass<int> runtimeVolumesToUpdate = null, VisibilityIndicesClass<int> runtimeGroupsToUpdate = null)
		{
			int num = 13;
			int num2 = 0;
			foreach (PerfectCullingCrossSceneVolume.GClass1254 gclass in PerfectCullingCrossSceneVolume.AllRuntimeCrossGroupVolumes)
			{
				bool flag;
				int indexForWorldPosNoOrientationMT = gclass.GetIndexForWorldPosNoOrientationMT(pos, out flag);
				if (!flag)
				{
					num = num * 17 + indexForWorldPosNoOrientationMT;
					if (runtimeVolumesToUpdate != null)
					{
						runtimeVolumesToUpdate.Add(num2);
					}
					if (runtimeGroupsToUpdate != null)
					{
						runtimeGroupsToUpdate.Add(gclass.groupIndex);
					}
				}
				num2++;
			}
			return num;
		}

		// Token: 0x040054A6 RID: 21670
		public static readonly float[] BAKE_CELL_SIZES = new float[]
		{
			0.25f,
			0.5f,
			1f,
			2f,
			3f
		};

		// Token: 0x040054A7 RID: 21671
		public static readonly string[] BAKE_CELL_DISPLAY_VALUES = new string[]
		{
			"0.25m",
			"0.5m",
			"1m",
			"2m",
			"3m"
		};

		// Token: 0x040054A8 RID: 21672
		public static readonly string[] BAKE_CELL_DISPLAY_FILTER_VALUES = new string[]
		{
			"Any",
			"0.25m",
			"0.5m",
			"1m",
			"2m",
			"3m"
		};

		// Token: 0x040054A9 RID: 21673
		public static readonly string[] LOAD_MODES = new string[]
		{
			"Memory",
			"Stream",
			"Adaptive"
		};

		// Token: 0x040054AA RID: 21674
		private static readonly Color color_0 = new Color(0f, 1f, 0f, 0.25f);

		// Token: 0x040054AB RID: 21675
		public const int MAX_RUNTIME_VOLUMES = 4096;

		// Token: 0x040054AC RID: 21676
		public static readonly List<PerfectCullingCrossSceneVolume.GClass1254> AllRuntimeCrossGroupVolumes = new List<PerfectCullingCrossSceneVolume.GClass1254>();

		// Token: 0x040054AD RID: 21677
		private static readonly List<PerfectCullingCrossSceneVolume> list_0 = new List<PerfectCullingCrossSceneVolume>();

		// Token: 0x040054AE RID: 21678
		private static List<int> list_1;

		// Token: 0x040054AF RID: 21679
		private List<PerfectCullingCrossSceneVolume.GClass1254> list_2 = new List<PerfectCullingCrossSceneVolume.GClass1254>();

		// Token: 0x040054B0 RID: 21680
		[SerializeField]
		private string _volumeGuid;

		// Token: 0x040054B1 RID: 21681
		[SerializeField]
		public Vector3 volumeSize = Vector3.one * 2f;

		// Token: 0x040054B2 RID: 21682
		public Bounds runtimeVolumeBounds;

		// Token: 0x040054B3 RID: 21683
		[SerializeField]
		public List<PerfectCullingCrossSceneVolume.BakeDescriptor> bakeDescriptors = new List<PerfectCullingCrossSceneVolume.BakeDescriptor>();

		// Token: 0x040054B4 RID: 21684
		private static PerfectCullingCrossSceneVolume.BakeDescriptor bakeDescriptor_0;

		// Token: 0x02002719 RID: 10009
		[Serializable]
		public class BakeDescriptor
		{
			// Token: 0x06011B4E RID: 72526 RVA: 0x0023851A File Offset: 0x0023671A
			public PerfectCullingCrossSceneGroup GetGroup()
			{
				if (this.crossSceneGroup.gameObject)
				{
					return this.crossSceneGroup.gameObject.GetComponent<PerfectCullingCrossSceneGroup>();
				}
				return null;
			}

			// Token: 0x17002E38 RID: 11832
			// (get) Token: 0x06011B4F RID: 72527 RVA: 0x00238540 File Offset: 0x00236740
			public Vector3 bakeCellSize
			{
				get
				{
					return Vector3.one * PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[this.bakeCellSizeType];
				}
			}

			// Token: 0x06011B50 RID: 72528 RVA: 0x0066EAC0 File Offset: 0x0066CCC0
			public List<Renderer> GetAdditionalOccluders()
			{
				PerfectCullingCrossSceneGroup group = this.GetGroup();
				if (group == null)
				{
					return null;
				}
				if (group.sharedOccluder != null)
				{
					return group.sharedOccluder.GetRenderers();
				}
				return new List<Renderer>();
			}

			// Token: 0x06011B51 RID: 72529 RVA: 0x0066EB00 File Offset: 0x0066CD00
			public void ValidateDescriptor()
			{
				if (this.GetGroup() == null)
				{
					throw new Exception("Group not loaded " + this.crossSceneGroup.ObjectGuid.ToString());
				}
				if (!this.streamingBakeData.IsValid)
				{
					throw new Exception("Invalid streaming index " + this.crossSceneGroup.ObjectGuid.ToString());
				}
			}

			// Token: 0x0400E319 RID: 58137
			public GuidReference crossSceneGroup;

			// Token: 0x0400E31A RID: 58138
			public int bakeCellSizeType;

			// Token: 0x0400E31B RID: 58139
			public int mergeIterations = 1;

			// Token: 0x0400E31C RID: 58140
			public StreamingVolumeBakeDataIndex streamingBakeData;

			// Token: 0x0400E31D RID: 58141
			[NonSerialized]
			public bool debugSamplingPoints;

			// Token: 0x0400E31E RID: 58142
			public PerfectCullingCrossSceneVolume.BakeDescriptor.LoadMode loadMode;

			// Token: 0x02003960 RID: 14688
			public enum LoadMode
			{
				// Token: 0x04012741 RID: 75585
				Memory,
				// Token: 0x04012742 RID: 75586
				Stream,
				// Token: 0x04012743 RID: 75587
				AdaptiveGrid
			}
		}

		// Token: 0x0200271A RID: 10010
		public class GClass1254
		{
			// Token: 0x17002E39 RID: 11833
			// (get) Token: 0x06011B53 RID: 72531 RVA: 0x00238567 File Offset: 0x00236767
			public bool IsFineVolume
			{
				get
				{
					return this.excludeInnerVolumeSamplingProvider == null;
				}
			}

			// Token: 0x06011B54 RID: 72532 RVA: 0x0066EB7C File Offset: 0x0066CD7C
			public GClass1254(PerfectCullingCrossSceneVolume.BakeDescriptor desc, PerfectCullingCrossSceneVolume parentVolume)
			{
				this.group = desc.GetGroup();
				this.group._runtimeSharedVolumes.Add(this);
				this.groupIndex = PerfectCullingCrossSceneGroup.AllCrossGroups.IndexOf(this.group);
				this.runtimeBounds = parentVolume.volumeBakeBounds;
				this.excludeInnerVolumeSamplingProvider = parentVolume.GetComponent<ExcludeInnerVolumeSamplingProvider>();
				this.streamer = new GClass1247(desc.streamingBakeData, StreamingVolumeBakeDataIndex.GetStreamingDataFilePath(parentVolume, desc, false), desc.loadMode);
				this.volumeName = parentVolume.name;
				this.volumePosition = parentVolume.transform.position;
				this.volumeRotation = parentVolume.transform.rotation;
				this.volumeSize = parentVolume.volumeSize;
				this.volumeBakeData = desc.streamingBakeData;
				this.lastCellIndex = int.MaxValue;
				this.lockSampleQueue = new object();
				this.lockRemoveCells = new object();
				this.syncSamples = new Dictionary<int, VisibilityIndicesClass<ushort>>();
				this.visibilityOffsets = GClass1228.GenerateOffsets(1, this.volumeBakeData.cellSize).ToArray();
				float num = this.volumeBakeData.cellSize.x * 2f;
				this.reuseDistance2 = num * num;
				this.runtimeCellCount = GClass1225.CalculateCellCount(this.volumeSize, this.volumeBakeData.cellSize);
				this.parentVolumeName = parentVolume.gameObject.name;
				this.groupName = this.group.gameObject.name;
			}

			// Token: 0x06011B55 RID: 72533 RVA: 0x0066ECEC File Offset: 0x0066CEEC
			public Vector3 GetSamplingPositionAtMT(int index)
			{
				Vector3 cellSize = this.volumeBakeData.cellSize;
				Vector3 cellCount = this.volumeBakeData.cellCount;
				Vector3 vector = cellCount * 0.5f;
				int num;
				int num2;
				int num3;
				GClass1225.UnflattenToXYZ(index, out num, out num2, out num3, cellCount);
				Vector3 point = cellSize / 2f;
				point.x += (float)num * cellSize.x;
				point.y += (float)num2 * cellSize.y;
				point.z += (float)num3 * cellSize.z;
				point.x -= vector.x * cellSize.x;
				point.y -= vector.y * cellSize.y;
				point.z -= vector.z * cellSize.z;
				return this.volumePosition + this.volumeRotation * point;
			}

			// Token: 0x06011B56 RID: 72534 RVA: 0x0066EDD8 File Offset: 0x0066CFD8
			public void method_0(VisibilityIndicesClass<ushort> indices, int newCounter)
			{
				PerfectCullingBakeGroup[] bakeGroups = this.group.bakeGroups;
				int count = indices.Count;
				ushort[] buffer = indices.Buffer;
				if (bakeGroups.Length < indices.Count)
				{
					GClass712.Error(string.Format("Group num doesnt match index num, groups={0}, indices={1}", this.group.bakeGroups.Length, count));
					return;
				}
				for (int i = 0; i < count; i++)
				{
					bakeGroups[(int)buffer[i]].updateCounter = newCounter;
				}
			}

			// Token: 0x06011B57 RID: 72535 RVA: 0x0066EE50 File Offset: 0x0066D050
			public PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult UpdateVisibleRenderersAtPointMT(Vector3 pos, int newCounter)
			{
				if (!this.runtimeBounds.Contains(pos))
				{
					return PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.OutOfBounds;
				}
				if (this.lastCellIndex == 2147483647)
				{
					return PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.OutOfBounds;
				}
				VisibilityIndicesClass<ushort> precomputedIndices = this.GetPrecomputedIndices(this.lastCellIndex);
				if (precomputedIndices == VisibilityIndicesClass<ushort>.Empty)
				{
					return PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.Ok;
				}
				if (precomputedIndices != null)
				{
					this.method_0(precomputedIndices, newCounter);
					return PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.Ok;
				}
				GClass712.Warning("Not enough streaming data " + this.parentVolumeName + " -- " + this.groupName);
				return PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.NoData;
			}

			// Token: 0x06011B58 RID: 72536 RVA: 0x0066EEC4 File Offset: 0x0066D0C4
			public VisibilityIndicesClass<ushort> GetPrecomputedIndices(int index)
			{
				if (Monitor.TryEnter(this.lockSampleQueue))
				{
					VisibilityIndicesClass<ushort> result;
					this.syncSamples.TryGetValue(index, out result);
					Monitor.Exit(this.lockSampleQueue);
					return result;
				}
				return null;
			}

			// Token: 0x06011B59 RID: 72537 RVA: 0x00238575 File Offset: 0x00236775
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public int GetIndexForWorldPosNoOrientationMT(Vector3 pos, out bool isOutOfBounds)
			{
				return GClass1225.GetIndexForWorldPosNoOrientation(pos, this.volumePosition, this.volumeSize, this.runtimeCellCount, this.volumeBakeData.cellSize, out isOutOfBounds);
			}

			// Token: 0x06011B5A RID: 72538 RVA: 0x0023859B File Offset: 0x0023679B
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public int GetIndexForWorldPosMT(Vector3 pos, out bool isOutOfBounds)
			{
				return this.GetIndexForWorldPosMT(pos, this.runtimeCellCount, this.volumeBakeData.cellSize, out isOutOfBounds);
			}

			// Token: 0x06011B5B RID: 72539 RVA: 0x0066EEFC File Offset: 0x0066D0FC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public int GetIndexForWorldPosMT(Vector3 pos, Vector3 cellCount, Vector3 cellSize, out bool isOutOfBounds)
			{
				Quaternion gridBakeOrientation = (this.volumeBakeData == null) ? this.volumeRotation : this.volumeBakeData.orientation;
				return GClass1225.GetIndexForWorldPos(pos, this.volumePosition, this.volumeRotation, this.volumeSize, gridBakeOrientation, cellCount, cellSize, out isOutOfBounds);
			}

			// Token: 0x0400E31F RID: 58143
			public PerfectCullingCrossSceneGroup group;

			// Token: 0x0400E320 RID: 58144
			public int groupIndex;

			// Token: 0x0400E321 RID: 58145
			public StreamingVolumeBakeDataIndex volumeBakeData;

			// Token: 0x0400E322 RID: 58146
			public Vector3[] visibilityOffsets;

			// Token: 0x0400E323 RID: 58147
			public Vector3 volumeSize;

			// Token: 0x0400E324 RID: 58148
			public Vector3 volumePosition;

			// Token: 0x0400E325 RID: 58149
			public Quaternion volumeRotation;

			// Token: 0x0400E326 RID: 58150
			public string volumeName;

			// Token: 0x0400E327 RID: 58151
			public Bounds runtimeBounds;

			// Token: 0x0400E328 RID: 58152
			public int lastCellIndex;

			// Token: 0x0400E329 RID: 58153
			public float reuseDistance2;

			// Token: 0x0400E32A RID: 58154
			public object lockSampleQueue;

			// Token: 0x0400E32B RID: 58155
			public object lockRemoveCells;

			// Token: 0x0400E32C RID: 58156
			public object lockReuse;

			// Token: 0x0400E32D RID: 58157
			public GClass1247 streamer;

			// Token: 0x0400E32E RID: 58158
			public ExcludeInnerVolumeSamplingProvider excludeInnerVolumeSamplingProvider;

			// Token: 0x0400E32F RID: 58159
			public Dictionary<int, VisibilityIndicesClass<ushort>> syncSamples;

			// Token: 0x0400E330 RID: 58160
			public string parentVolumeName;

			// Token: 0x0400E331 RID: 58161
			public string groupName;

			// Token: 0x0400E332 RID: 58162
			public Vector3 runtimeCellCount;

			// Token: 0x02003961 RID: 14689
			public enum EUpdateResult
			{
				// Token: 0x04012745 RID: 75589
				OutOfBounds,
				// Token: 0x04012746 RID: 75590
				Ok,
				// Token: 0x04012747 RID: 75591
				NoData
			}
		}

		// Token: 0x0200271B RID: 10011
		[CompilerGenerated]
		public class Class860
		{
			// Token: 0x06011B5D RID: 72541 RVA: 0x002385BE File Offset: 0x002367BE
			public bool method_0(PerfectCullingCrossSceneVolume.BakeDescriptor x)
			{
				return x.crossSceneGroup == this.groupId;
			}

			// Token: 0x0400E333 RID: 58163
			public GuidReference groupId;
		}

		// Token: 0x0200271C RID: 10012
		[CompilerGenerated]
		public class Class861
		{
			// Token: 0x06011B5F RID: 72543 RVA: 0x002385D9 File Offset: 0x002367D9
			public bool method_0(PerfectCullingCrossSceneVolume.BakeDescriptor x)
			{
				return x.crossSceneGroup.ObjectGuidString == this.groupId;
			}

			// Token: 0x0400E334 RID: 58164
			public string groupId;
		}
	}
}
