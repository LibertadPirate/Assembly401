using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C22 RID: 3106
	[RequireComponent(typeof(GuidComponent))]
	public class PerfectCullingCrossSceneGroup : MonoBehaviour
	{
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06005FD0 RID: 24528 RVA: 0x001B7FE0 File Offset: 0x001B61E0
		public Transform GroupRoot
		{
			get
			{
				if (!(this.groupRoot != null))
				{
					return base.transform;
				}
				return this.groupRoot;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06005FD1 RID: 24529 RVA: 0x001B7FFD File Offset: 0x001B61FD
		public Bounds GroupBoundingBox
		{
			get
			{
				return this._groupBoundingBox;
			}
		}

		// Token: 0x06005FD2 RID: 24530 RVA: 0x003FE3A8 File Offset: 0x003FC5A8
		public LODGroup[] GetLODGroups()
		{
			PerfectCullingCrossSceneGroupPreProcess component = base.GetComponent<PerfectCullingCrossSceneGroupPreProcess>();
			if (component != null)
			{
				return component.GetLODGroups();
			}
			return this.GroupRoot.GetComponentsInChildren<LODGroup>();
		}

		// Token: 0x06005FD3 RID: 24531 RVA: 0x003FE3D8 File Offset: 0x003FC5D8
		public void method_0()
		{
			int num = 0;
			this._groupBoundingBox = default(Bounds);
			if (this.bakeGroups != null && this.bakeGroups.Length != 0)
			{
				PerfectCullingBakeGroup[] array = this.bakeGroups;
				for (int i = 0; i < array.Length; i++)
				{
					PerfectCullingBakeGroup perfectCullingBakeGroup = array[i];
					if (perfectCullingBakeGroup != null)
					{
						ValueTuple<bool, Bounds> groupBounds = perfectCullingBakeGroup.GetGroupBounds();
						if (groupBounds.Item1)
						{
							this._groupBoundingBox = groupBounds.Item2;
							IL_65:
							array = this.bakeGroups;
							for (i = 0; i < array.Length; i++)
							{
								ValueTuple<bool, Bounds> groupBounds2 = array[i].GetGroupBounds();
								if (groupBounds2.Item1)
								{
									this._groupBoundingBox.Encapsulate(groupBounds2.Item2);
								}
								else
								{
									num++;
								}
							}
							goto IL_A5;
						}
						num++;
					}
				}
				goto IL_65;
			}
			IL_A5:
			if (num > 0)
			{
				Debug.LogWarning("Failed computing group bounding box due to invalid renderers/meshes " + base.gameObject.name, base.gameObject);
			}
		}

		// Token: 0x06005FD4 RID: 24532 RVA: 0x003FE4B0 File Offset: 0x003FC6B0
		public float GetDistanceToNearestRendererSquared(Vector3 point)
		{
			float num = -1f;
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (Renderer renderer in array[i].renderers)
				{
					if (renderer != null)
					{
						float sqrMagnitude = (renderer.transform.position - point).sqrMagnitude;
						if (num < 0f || sqrMagnitude < num)
						{
							num = sqrMagnitude;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06005FD5 RID: 24533 RVA: 0x003FE534 File Offset: 0x003FC734
		public int GetBakeHash()
		{
			PerfectCullingCrossSceneGroupPreProcess component = base.GetComponent<PerfectCullingCrossSceneGroupPreProcess>();
			if (component != null)
			{
				return component.GetBakeHash();
			}
			return this.GetBakeHashDefault();
		}

		// Token: 0x06005FD6 RID: 24534 RVA: 0x003FE560 File Offset: 0x003FC760
		public int GetBakeHashDefault()
		{
			int num = 221 + this.bakeGroups.Length;
			for (int i = 0; i < this.bakeGroups.Length; i++)
			{
				num = (int)(num * 53 + this.bakeGroups[i].groupType);
				if (this.bakeGroups[i].renderers != null)
				{
					num = num * 23 + this.bakeGroups[i].renderers.Length;
				}
			}
			return num + GClass1228.HashStringInt32(base.gameObject.scene.name + base.gameObject.name);
		}

		// Token: 0x06005FD7 RID: 24535 RVA: 0x001B8005 File Offset: 0x001B6205
		public static void RefreshBakeGroups(PerfectCullingCrossSceneGroup group)
		{
		}

		// Token: 0x06005FD8 RID: 24536 RVA: 0x001B8007 File Offset: 0x001B6207
		public static void RefreshSharedOccluders(PerfectCullingCrossSceneGroup group)
		{
		}

		// Token: 0x06005FD9 RID: 24537 RVA: 0x001B8009 File Offset: 0x001B6209
		public HashSet<Renderer> GetSharedOccluderRenderers()
		{
			if (this.sharedOccluder == null)
			{
				return new HashSet<Renderer>();
			}
			SharedOccluder sharedOccluder = this.sharedOccluder;
			return new HashSet<Renderer>((sharedOccluder != null) ? sharedOccluder.GetRenderers() : null);
		}

		// Token: 0x06005FDA RID: 24538 RVA: 0x003FE5F8 File Offset: 0x003FC7F8
		public static HashSet<Renderer> GetGroupRenderers(Transform groupRoot, bool applyTypeFiltering = true, bool includeInactiveRenderers = true)
		{
			HashSet<Renderer> hashSet = new HashSet<Renderer>();
			for (int i = 0; i < groupRoot.childCount; i++)
			{
				Transform child = groupRoot.GetChild(i);
				MultisceneSharedOccluder component = child.GetComponent<MultisceneSharedOccluder>();
				if (!(component == null) && component.OccludeMode != EOccludeMode.SharedOccluder)
				{
					List<Renderer> list = new List<Renderer>();
					child.GetComponentsInChildren<Renderer>(includeInactiveRenderers, list);
					if (applyTypeFiltering)
					{
						list.RemoveAll(new Predicate<Renderer>(PerfectCullingCrossSceneGroup.Class853.class853_0.method_0));
					}
					foreach (Renderer item in list)
					{
						hashSet.Add(item);
					}
				}
			}
			return hashSet;
		}

		// Token: 0x06005FDB RID: 24539 RVA: 0x003FE6C4 File Offset: 0x003FC8C4
		public static bool RendererFilter(Renderer renderer)
		{
			if (renderer == null)
			{
				return false;
			}
			if (renderer.enabled && renderer.gameObject.activeInHierarchy)
			{
				MeshRenderer meshRenderer = renderer as MeshRenderer;
				if (meshRenderer != null)
				{
					MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
					if (component != null && component.sharedMesh == null)
					{
						return false;
					}
				}
				return GClass1224.SupportedRendererTypes.Contains(renderer.GetType()) && GClass1228.ShouldProcessRenderer(renderer);
			}
			return false;
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06005FDC RID: 24540 RVA: 0x003FE744 File Offset: 0x003FC944
		public bool Boolean_0
		{
			get
			{
				VisibilityIndicesClass<ushort> visibilityIndicesClass = this.gclass1222_0;
				if (visibilityIndicesClass != null && visibilityIndicesClass.Count == 0)
				{
					VisibilityIndicesClass<ushort> visibilityIndicesClass2 = this.gclass1222_1;
					if (visibilityIndicesClass2 != null && visibilityIndicesClass2.Count == 0)
					{
						return this.counterMainThread == this.counterWorkThread;
					}
				}
				return false;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06005FDD RID: 24541 RVA: 0x001B8036 File Offset: 0x001B6236
		public ValueTuple<int, int> SwitchStats
		{
			get
			{
				return this.valueTuple_0;
			}
		}

		// Token: 0x06005FDE RID: 24542 RVA: 0x001B803E File Offset: 0x001B623E
		public void OnPostLevelLoaded()
		{
			this._runtimeSharedVolumes.Sort(new Comparison<PerfectCullingCrossSceneVolume.GClass1254>(PerfectCullingCrossSceneGroup.smethod_0));
		}

		// Token: 0x06005FDF RID: 24543 RVA: 0x003FE798 File Offset: 0x003FC998
		public static int smethod_0(PerfectCullingCrossSceneVolume.GClass1254 a, PerfectCullingCrossSceneVolume.GClass1254 b)
		{
			if ((a.IsFineVolume && b.IsFineVolume) || (!a.IsFineVolume && !b.IsFineVolume))
			{
				return 0;
			}
			if (a.IsFineVolume && !b.IsFineVolume)
			{
				return -1;
			}
			if (!a.IsFineVolume && b.IsFineVolume)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06005FE0 RID: 24544 RVA: 0x003FE7EC File Offset: 0x003FC9EC
		public bool UpdateVisibleSetsMT(PerfectCullingCamera cam)
		{
			if (this.disableOnRuntime)
			{
				return true;
			}
			this.int_0++;
			bool flag = false;
			using (List<PerfectCullingCrossSceneVolume.GClass1254>.Enumerator enumerator = this._runtimeSharedVolumes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.UpdateVisibleRenderersAtPointMT(cam.ObservePosition, this.int_0) == PerfectCullingCrossSceneVolume.GClass1254.EUpdateResult.Ok)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			this.gclass1222_0.Clear();
			this.gclass1222_1.Clear();
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in this.bakeGroups)
			{
				if (perfectCullingBakeGroup.updateCounter >= this.int_0)
				{
					if (!perfectCullingBakeGroup.isGroupEnabled)
					{
						this.gclass1222_0.Add(perfectCullingBakeGroup.runtimeGroupIndex);
					}
				}
				else if (perfectCullingBakeGroup.isGroupEnabled)
				{
					this.gclass1222_1.Add(perfectCullingBakeGroup.runtimeGroupIndex);
				}
			}
			this.valueTuple_0 = new ValueTuple<int, int>(this.gclass1222_0.Count, this.gclass1222_1.Count);
			return true;
		}

		// Token: 0x06005FE1 RID: 24545 RVA: 0x001B8057 File Offset: 0x001B6257
		public void UpdateSwitchQueuesMT()
		{
			if ((this.gclass1222_1.Count > 0 || this.gclass1222_0.Count > 0) && Monitor.TryEnter(this.lockUpdateVisibilityQueues))
			{
				this.method_1();
				Monitor.Exit(this.lockUpdateVisibilityQueues);
			}
		}

		// Token: 0x06005FE2 RID: 24546 RVA: 0x003FE918 File Offset: 0x003FCB18
		public void method_1()
		{
			int b = PerfectCullingSettings.Instance.numActivationsPerVolume / 2;
			int num = Mathf.Min(this.gclass1222_1.Count, b);
			int num2 = Mathf.Min(this.gclass1222_0.Count, b);
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			for (int i = 0; i < num; i++)
			{
				array[(int)this.gclass1222_1.Dequeue()].IsEnabled = false;
			}
			for (int j = 0; j < num2; j++)
			{
				array[(int)this.gclass1222_0.Dequeue()].IsEnabled = true;
			}
		}

		// Token: 0x06005FE3 RID: 24547 RVA: 0x001B8097 File Offset: 0x001B6297
		public void Awake()
		{
			this.method_5();
		}

		// Token: 0x06005FE4 RID: 24548 RVA: 0x001B809F File Offset: 0x001B629F
		public void OnDestroy()
		{
			this.method_7();
		}

		// Token: 0x06005FE5 RID: 24549 RVA: 0x001B80A7 File Offset: 0x001B62A7
		public void Start()
		{
			this.method_6();
			this.runtimeGroupName = base.gameObject.name;
		}

		// Token: 0x06005FE6 RID: 24550 RVA: 0x001B80C0 File Offset: 0x001B62C0
		public void Update()
		{
			this.UpdateSwitchQueuesMT();
		}

		// Token: 0x06005FE7 RID: 24551 RVA: 0x001B80C8 File Offset: 0x001B62C8
		public void OnDrawGizmos()
		{
			if (Application.isPlaying && this.debugDrawVisibilityLines)
			{
				this.method_3();
			}
		}

		// Token: 0x06005FE8 RID: 24552 RVA: 0x003FE9A8 File Offset: 0x003FCBA8
		public void method_2()
		{
			Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
			Gizmos.DrawCube(this.GroupBoundingBox.center, this.GroupBoundingBox.size);
			Gizmos.color = Color.white;
			Gizmos.DrawWireCube(this.GroupBoundingBox.center, this.GroupBoundingBox.size);
		}

		// Token: 0x06005FE9 RID: 24553 RVA: 0x003FEA20 File Offset: 0x003FCC20
		public void method_3()
		{
			if (!(PerfectCullingCrossSceneSampler.Instance == null) && !(PerfectCullingCrossSceneSampler.Instance.CullingCamera == null))
			{
				Vector3 position = PerfectCullingCrossSceneSampler.Instance.CullingCamera.transform.position;
				Gizmos.color = Color.red;
				foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in this.bakeGroups)
				{
					IEnumerator<Vector3> enumerateCenters = perfectCullingBakeGroup.EnumerateCenters;
					while (enumerateCenters.MoveNext())
					{
						Gizmos.color = (perfectCullingBakeGroup.IsEnabled ? Color.green : Color.red);
						Gizmos.DrawLine(position, enumerateCenters.Current);
					}
				}
				return;
			}
		}

		// Token: 0x06005FEA RID: 24554 RVA: 0x003FEAC4 File Offset: 0x003FCCC4
		public void method_4()
		{
			PerfectCullingCrossSceneGroupPreProcess component = base.GetComponent<PerfectCullingCrossSceneGroupPreProcess>();
			if (component)
			{
				this.bakeGroups = component.PrepareRuntimeContent();
			}
		}

		// Token: 0x06005FEB RID: 24555 RVA: 0x001B80DF File Offset: 0x001B62DF
		public void method_5()
		{
			PerfectCullingCrossSceneGroup.AllCrossGroups.Add(this);
			this.gclass1222_0 = new VisibilityIndicesClass<ushort>(65535);
			this.gclass1222_1 = new VisibilityIndicesClass<ushort>(65535);
		}

		// Token: 0x06005FEC RID: 24556 RVA: 0x003FEAEC File Offset: 0x003FCCEC
		public void method_6()
		{
			this.method_4();
			ushort num = 0;
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in this.bakeGroups)
			{
				perfectCullingBakeGroup.Init();
				perfectCullingBakeGroup.runtimeGroupIndex = num;
				num += 1;
			}
			this.runtimeGroupName = base.gameObject.name;
		}

		// Token: 0x06005FED RID: 24557 RVA: 0x003FEB3C File Offset: 0x003FCD3C
		public void method_7()
		{
			PerfectCullingCrossSceneGroup.AllCrossGroups.Remove(this);
			List<PerfectCullingCrossSceneVolume.GClass1254> runtimeSharedVolumes = this._runtimeSharedVolumes;
			if (runtimeSharedVolumes != null)
			{
				runtimeSharedVolumes.Clear();
			}
			VisibilityIndicesClass<ushort> visibilityIndicesClass = this.gclass1222_0;
			if (visibilityIndicesClass != null)
			{
				visibilityIndicesClass.Clear();
			}
			VisibilityIndicesClass<ushort> visibilityIndicesClass2 = this.gclass1222_1;
			if (visibilityIndicesClass2 != null)
			{
				visibilityIndicesClass2.Clear();
			}
			this.gclass1222_0 = null;
			this.gclass1222_1 = null;
		}

		// Token: 0x06005FEE RID: 24558 RVA: 0x003FEB98 File Offset: 0x003FCD98
		public void CreateRuntimeProxies()
		{
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CreateRuntimeProxies();
			}
		}

		// Token: 0x06005FEF RID: 24559 RVA: 0x003FEBC4 File Offset: 0x003FCDC4
		public void DeleteRuntimeProxies()
		{
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].DeleteRuntimeProxies();
			}
		}

		// Token: 0x06005FF0 RID: 24560 RVA: 0x003FEBF0 File Offset: 0x003FCDF0
		public void method_8()
		{
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].method_0();
			}
		}

		// Token: 0x06005FF1 RID: 24561 RVA: 0x003FEC1C File Offset: 0x003FCE1C
		public void method_9(ushort[] indices, int newCounter)
		{
			PerfectCullingBakeGroup[] array = this.bakeGroups;
			int num = indices.Length;
			for (int i = 0; i < num; i++)
			{
				array[(int)indices[i]].updateCounter = newCounter;
			}
		}

		// Token: 0x06005FF2 RID: 24562 RVA: 0x003FEC4C File Offset: 0x003FCE4C
		public void method_10(VisibilityIndicesClass<ushort> visibilityIndices)
		{
			object obj = this.lockUpdateVisibilityQueues;
			lock (obj)
			{
				this.int_0++;
				try
				{
					if (visibilityIndices != null && visibilityIndices.Count > 0)
					{
						int count = visibilityIndices.Count;
						ushort[] buffer = visibilityIndices.Buffer;
						for (int i = 0; i < count; i++)
						{
							this.bakeGroups[(int)buffer[i]].updateCounter = this.int_0;
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(this.runtimeGroupName + " - " + ex.Message);
				}
				this.method_12();
			}
		}

		// Token: 0x06005FF3 RID: 24563 RVA: 0x003FED14 File Offset: 0x003FCF14
		public void method_11(CullingGroupData data)
		{
			object obj = this.lockUpdateVisibilityQueues;
			lock (obj)
			{
				this.int_0++;
				try
				{
					if (data != null && data.Indices != null)
					{
						this.method_9(data.Indices, this.int_0);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(this.runtimeGroupName + " - " + ex.Message);
				}
				this.method_12();
			}
		}

		// Token: 0x06005FF4 RID: 24564 RVA: 0x003FEDB4 File Offset: 0x003FCFB4
		public void method_12()
		{
			this.gclass1222_0.Clear();
			this.gclass1222_1.Clear();
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in this.bakeGroups)
			{
				bool flag = false;
				if (perfectCullingBakeGroup.updateCounter == this.int_0)
				{
					if (!perfectCullingBakeGroup.isGroupEnabled && !flag)
					{
						this.gclass1222_0.Add(perfectCullingBakeGroup.runtimeGroupIndex);
					}
				}
				else if (perfectCullingBakeGroup.isGroupEnabled)
				{
					this.gclass1222_1.Add(perfectCullingBakeGroup.runtimeGroupIndex);
				}
			}
			this.valueTuple_0 = new ValueTuple<int, int>(this.gclass1222_0.Count, this.gclass1222_1.Count);
		}

		// Token: 0x06005FF5 RID: 24565 RVA: 0x001B810C File Offset: 0x001B630C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AddHiddenIndex(Vector2Int v)
		{
			this.list_0.Add(v);
		}

		// Token: 0x06005FF6 RID: 24566 RVA: 0x001B811A File Offset: 0x001B631A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void RemoveHiddenIndex(Vector2Int v)
		{
			this.list_0.Remove(v);
		}

		// Token: 0x06005FF7 RID: 24567 RVA: 0x003FEE60 File Offset: 0x003FD060
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool method_13(ushort index)
		{
			if (this.list_0.Count == 0)
			{
				return false;
			}
			foreach (Vector2Int vector2Int in this.list_0)
			{
				if ((int)index >= vector2Int.x && (int)index <= vector2Int.y)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04005462 RID: 21602
		public static readonly List<PerfectCullingCrossSceneGroup> AllCrossGroups = new List<PerfectCullingCrossSceneGroup>();

		// Token: 0x04005463 RID: 21603
		[SerializeField]
		[HideInInspector]
		public PerfectCullingBakeGroup[] bakeGroups = Array.Empty<PerfectCullingBakeGroup>();

		// Token: 0x04005464 RID: 21604
		[SerializeField]
		[HideInInspector]
		public GameObject[] sharedOccluders = Array.Empty<GameObject>();

		// Token: 0x04005465 RID: 21605
		[SerializeField]
		[HideInInspector]
		public GameObject[] sharedOccludeeOccluders = Array.Empty<GameObject>();

		// Token: 0x04005466 RID: 21606
		[SerializeField]
		public SharedOccluder sharedOccluder;

		// Token: 0x04005467 RID: 21607
		[SerializeField]
		public bool debugDrawVisibilityLines;

		// Token: 0x04005468 RID: 21608
		[SerializeField]
		public bool lightsOnly;

		// Token: 0x04005469 RID: 21609
		[SerializeField]
		public bool disableOnRuntime;

		// Token: 0x0400546A RID: 21610
		[SerializeField]
		public BakeBatch[] bakeBatches = Array.Empty<BakeBatch>();

		// Token: 0x0400546B RID: 21611
		[SerializeField]
		public bool useGroundSuperSampling;

		// Token: 0x0400546C RID: 21612
		[SerializeField]
		public bool disableGroupOnPointSample;

		// Token: 0x0400546D RID: 21613
		[SerializeField]
		public bool allowGroupCulling;

		// Token: 0x0400546E RID: 21614
		[SerializeField]
		public Transform groupRoot;

		// Token: 0x0400546F RID: 21615
		[SerializeField]
		private Bounds _groupBoundingBox;

		// Token: 0x04005470 RID: 21616
		[SerializeField]
		public bool AllowAdaptiveGridMapping;

		// Token: 0x04005471 RID: 21617
		private VisibilityIndicesClass<ushort> gclass1222_0;

		// Token: 0x04005472 RID: 21618
		private VisibilityIndicesClass<ushort> gclass1222_1;

		// Token: 0x04005473 RID: 21619
		private ValueTuple<int, int> valueTuple_0;

		// Token: 0x04005474 RID: 21620
		private volatile int int_0;

		// Token: 0x04005475 RID: 21621
		public volatile int counterMainThread;

		// Token: 0x04005476 RID: 21622
		public volatile int counterWorkThread;

		// Token: 0x04005477 RID: 21623
		public object lockUpdateVisibilityQueues = new object();

		// Token: 0x04005478 RID: 21624
		public List<PerfectCullingCrossSceneVolume.GClass1254> _runtimeSharedVolumes = new List<PerfectCullingCrossSceneVolume.GClass1254>();

		// Token: 0x04005479 RID: 21625
		public string runtimeGroupName;

		// Token: 0x0400547A RID: 21626
		private List<Vector2Int> list_0 = new List<Vector2Int>();

		// Token: 0x0200270D RID: 9997
		[CompilerGenerated]
		[Serializable]
		public class Class853
		{
			// Token: 0x06011B3A RID: 72506 RVA: 0x00238430 File Offset: 0x00236630
			public bool method_0(Renderer rend)
			{
				return !PerfectCullingCrossSceneGroup.RendererFilter(rend);
			}

			// Token: 0x0400E2F5 RID: 58101
			public static readonly PerfectCullingCrossSceneGroup.Class853 class853_0 = new PerfectCullingCrossSceneGroup.Class853();

			// Token: 0x0400E2F6 RID: 58102
			public static Predicate<Renderer> predicate_0;
		}
	}
}
