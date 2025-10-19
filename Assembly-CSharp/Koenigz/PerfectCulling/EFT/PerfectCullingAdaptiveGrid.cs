using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C1F RID: 3103
	public class PerfectCullingAdaptiveGrid : MonoBehaviour
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06005FB7 RID: 24503 RVA: 0x001B7F2C File Offset: 0x001B612C
		// (set) Token: 0x06005FB8 RID: 24504 RVA: 0x001B7F33 File Offset: 0x001B6133
		public static PerfectCullingAdaptiveGrid Instance { get; set; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06005FB9 RID: 24505 RVA: 0x001B7F3B File Offset: 0x001B613B
		public PerfectCullingAdaptiveGridData GridData
		{
			get
			{
				return this._gridData;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06005FBA RID: 24506 RVA: 0x001B7F43 File Offset: 0x001B6143
		public string GridHash
		{
			get
			{
				return this._gridHash;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06005FBB RID: 24507 RVA: 0x001B7F4B File Offset: 0x001B614B
		public GClass1233 RuntimeBVH
		{
			get
			{
				return this.gclass1233_0;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06005FBC RID: 24508 RVA: 0x001B7F53 File Offset: 0x001B6153
		public List<PerfectCullingCrossSceneGroup> RuntimeGroupMapping
		{
			get
			{
				return this.list_0;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06005FBD RID: 24509 RVA: 0x001B7F5B File Offset: 0x001B615B
		public GClass1250 PackedData
		{
			get
			{
				return this.gclass1250_0;
			}
		}

		// Token: 0x06005FBE RID: 24510 RVA: 0x001B7F63 File Offset: 0x001B6163
		public int GetGroupIndex(GuidReference reference)
		{
			if (this._gridData != null)
			{
				return this.GridData.GetGroupIndex(reference);
			}
			if (this.gclass1250_0 != null)
			{
				return this.gclass1250_0.GetGroupIndex(reference);
			}
			return -1;
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06005FBF RID: 24511 RVA: 0x001B7F96 File Offset: 0x001B6196
		public List<CullingCellData> AdaptiveCells
		{
			get
			{
				return this._gridData.CellData;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06005FC0 RID: 24512 RVA: 0x001B7FA3 File Offset: 0x001B61A3
		public GClass1250.GClass1251 IndexDecompressor
		{
			get
			{
				return this.gclass1251_0;
			}
		}

		// Token: 0x06005FC1 RID: 24513 RVA: 0x001B7FAB File Offset: 0x001B61AB
		public void Awake()
		{
			PerfectCullingAdaptiveGrid.Instance = this;
		}

		// Token: 0x06005FC2 RID: 24514 RVA: 0x003FDE40 File Offset: 0x003FC040
		public Task method_0(CancellationToken token, IProgress<float> progress = null)
		{
			PerfectCullingAdaptiveGrid.Struct239 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.perfectCullingAdaptiveGrid_0 = this;
			@struct.token = token;
			@struct.progress = progress;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PerfectCullingAdaptiveGrid.Struct239>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06005FC3 RID: 24515 RVA: 0x003FDE94 File Offset: 0x003FC094
		public Task method_1(CancellationToken token, IProgress<float> progress = null)
		{
			PerfectCullingAdaptiveGrid.Struct241 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.perfectCullingAdaptiveGrid_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PerfectCullingAdaptiveGrid.Struct241>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06005FC4 RID: 24516 RVA: 0x003FDEE0 File Offset: 0x003FC0E0
		public void method_2()
		{
			if (PerfectCullingAdaptiveGrid.Instance == this)
			{
				if (this.gclass1251_0 != null)
				{
					this.gclass1251_0.Dispose();
					this.gclass1251_0 = null;
				}
				if (this.gclass1250_0 != null)
				{
					this.gclass1250_0.Dispose();
					this.gclass1250_0 = null;
				}
				PerfectCullingAdaptiveGrid.Instance = null;
				this.gclass1233_0 = null;
				this._gridData = null;
				if (this.list_0 != null)
				{
					this.list_0.Clear();
					this.list_0 = null;
				}
			}
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x001B7FB3 File Offset: 0x001B61B3
		public void OnDestroy()
		{
			this.method_2();
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x003FDF5C File Offset: 0x003FC15C
		public void method_3()
		{
			this.list_0 = new List<PerfectCullingCrossSceneGroup>();
			List<GuidReference> groupMapping = this.gclass1250_0.GroupMapping;
			if (groupMapping != null)
			{
				foreach (GuidReference guidReference in groupMapping)
				{
					if (guidReference.gameObject == null)
					{
						GClass712.Throw("Culling group is not loaded " + guidReference.ObjectGuidString);
					}
					PerfectCullingCrossSceneGroup component = guidReference.gameObject.GetComponent<PerfectCullingCrossSceneGroup>();
					if (component == null)
					{
						GClass712.Throw("Culling group failed to init " + guidReference.gameObject.name);
					}
					this.list_0.Add(component);
				}
			}
		}

		// Token: 0x06005FC7 RID: 24519 RVA: 0x003FE024 File Offset: 0x003FC224
		public Task method_4(CancellationToken token, IProgress<float> progress = null)
		{
			PerfectCullingAdaptiveGrid.Struct240 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.perfectCullingAdaptiveGrid_0 = this;
			@struct.token = token;
			@struct.progress = progress;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PerfectCullingAdaptiveGrid.Struct240>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06005FC8 RID: 24520 RVA: 0x003FE078 File Offset: 0x003FC278
		public GClass1233 InitializeSpatialTreeFromGridData(CancellationToken token, IProgress<float> progress = null)
		{
			GClass1233 gclass = new GClass1233();
			if (this._gridData != null && this._gridData.CellData != null && this._gridData.CellData.Count > 0)
			{
				gclass.Initialize(this._gridData.CellData.Count);
				int num = this._gridData.CellData.Count / 10;
				int num2 = 0;
				foreach (CullingCellData cullingCellData in this._gridData.CellData)
				{
					gclass.Add(cullingCellData);
					cullingCellData.RuntimeCellId = num2;
					num2++;
					if (num2 % num == 0)
					{
						if (progress != null)
						{
							progress.Report((float)num2 / (float)this._gridData.CellData.Count);
						}
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
				}
			}
			return gclass;
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x003FE178 File Offset: 0x003FC378
		public GClass1233 method_5(CancellationToken token, IProgress<float> progress = null)
		{
			GClass1233 gclass = new GClass1233();
			if (this.gclass1250_0 != null)
			{
				if (!this.gclass1250_0.IsValid)
				{
					GClass712.Error("Packed culling file not loaded on runtime");
					return gclass;
				}
				int numCells = this.gclass1250_0.NumCells;
				if (numCells == 0)
				{
					GClass712.Error("Packed culling data contains no cells.");
					return gclass;
				}
				gclass.Initialize(numCells);
				int num = numCells / 10;
				for (int i = 0; i < numCells; i++)
				{
					GClass1250.GStruct112 cellBounds = this.gclass1250_0.GetCellBounds(i);
					CullingCellData obj = new CullingCellData
					{
						CellBounds = new OrientedBounds
						{
							bounds = new Bounds(cellBounds.center, cellBounds.size),
							rotation = cellBounds.rotation
						},
						RuntimeCellId = i
					};
					gclass.Add(obj);
					if (i % num == 0)
					{
						if (progress != null)
						{
							progress.Report((float)i / (float)numCells);
						}
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
				}
				GClass712.Debug(string.Format("BVH init {0}", numCells));
			}
			return gclass;
		}

		// Token: 0x04005456 RID: 21590
		[CompilerGenerated]
		private static PerfectCullingAdaptiveGrid perfectCullingAdaptiveGrid_0;

		// Token: 0x04005457 RID: 21591
		[SerializeField]
		private PerfectCullingAdaptiveGridData _gridData;

		// Token: 0x04005458 RID: 21592
		[SerializeField]
		private string _gridHash;

		// Token: 0x04005459 RID: 21593
		private GClass1233 gclass1233_0;

		// Token: 0x0400545A RID: 21594
		private List<PerfectCullingCrossSceneGroup> list_0;

		// Token: 0x0400545B RID: 21595
		private GClass1250 gclass1250_0;

		// Token: 0x0400545C RID: 21596
		private List<OrientedBounds> list_1;

		// Token: 0x0400545D RID: 21597
		private List<OrientedPoint> list_2;

		// Token: 0x0400545E RID: 21598
		private GClass1250.GClass1251 gclass1251_0;

		// Token: 0x02002708 RID: 9992
		[CompilerGenerated]
		public class Class851
		{
			// Token: 0x06011B2F RID: 72495 RVA: 0x002383AE File Offset: 0x002365AE
			public void method_0()
			{
				this.perfectCullingAdaptiveGrid_0.gclass1250_0.LoadSync(this.filePath);
			}

			// Token: 0x0400E2DE RID: 58078
			public PerfectCullingAdaptiveGrid perfectCullingAdaptiveGrid_0;

			// Token: 0x0400E2DF RID: 58079
			public string filePath;
		}

		// Token: 0x02002709 RID: 9993
		[CompilerGenerated]
		public class Class852
		{
			// Token: 0x06011B31 RID: 72497 RVA: 0x002383CE File Offset: 0x002365CE
			public void method_0()
			{
				this.perfectCullingAdaptiveGrid_0.gclass1233_0 = this.perfectCullingAdaptiveGrid_0.method_5(this.token, this.progress);
			}

			// Token: 0x0400E2E0 RID: 58080
			public PerfectCullingAdaptiveGrid perfectCullingAdaptiveGrid_0;

			// Token: 0x0400E2E1 RID: 58081
			public CancellationToken token;

			// Token: 0x0400E2E2 RID: 58082
			public IProgress<float> progress;
		}
	}
}
