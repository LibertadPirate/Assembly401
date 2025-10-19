using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EF3 RID: 3827
	[Serializable]
	public class GraphData : IInternalGraphData
	{
		// Token: 0x14000182 RID: 386
		// (add) Token: 0x060076C0 RID: 30400 RVA: 0x0045AFFC File Offset: 0x004591FC
		// (remove) Token: 0x060076C1 RID: 30401 RVA: 0x0045B034 File Offset: 0x00459234
		public event EventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.DataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.DataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.DataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.DataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x14000183 RID: 387
		// (add) Token: 0x060076C2 RID: 30402 RVA: 0x0045B06C File Offset: 0x0045926C
		// (remove) Token: 0x060076C3 RID: 30403 RVA: 0x0045B0A4 File Offset: 0x004592A4
		public event EventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.RealtimeDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.RealtimeDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.RealtimeDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.RealtimeDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x060076C4 RID: 30404 RVA: 0x001C7CE2 File Offset: 0x001C5EE2
		// (set) Token: 0x060076C5 RID: 30405 RVA: 0x001C7CEA File Offset: 0x001C5EEA
		public double AutomaticVerticallViewGap
		{
			get
			{
				return this.automaticVerticalViewGap;
			}
			set
			{
				this.automaticVerticalViewGap = value;
				this.RestoreDataValues();
				this.method_2();
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x060076C6 RID: 30406 RVA: 0x001C7CFF File Offset: 0x001C5EFF
		// (set) Token: 0x060076C7 RID: 30407 RVA: 0x001C7D07 File Offset: 0x001C5F07
		public bool AutomaticVerticallView
		{
			get
			{
				return this.automaticVerticallView;
			}
			set
			{
				this.automaticVerticallView = value;
				this.RestoreDataValues();
				this.method_2();
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x060076C8 RID: 30408 RVA: 0x001C7D1C File Offset: 0x001C5F1C
		// (set) Token: 0x060076C9 RID: 30409 RVA: 0x001C7D24 File Offset: 0x001C5F24
		public double AutomaticcHorizontaViewGap
		{
			get
			{
				return this.automaticcHorizontaViewGap;
			}
			set
			{
				this.automaticcHorizontaViewGap = value;
				this.RestoreDataValues();
				this.method_2();
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x060076CA RID: 30410 RVA: 0x001C7D39 File Offset: 0x001C5F39
		// (set) Token: 0x060076CB RID: 30411 RVA: 0x001C7D41 File Offset: 0x001C5F41
		public bool AutomaticHorizontalView
		{
			get
			{
				return this.automaticHorizontalView;
			}
			set
			{
				this.automaticHorizontalView = value;
				this.RestoreDataValues();
				this.method_2();
			}
		}

		// Token: 0x060076CC RID: 30412 RVA: 0x001C7D56 File Offset: 0x001C5F56
		public void RestoreDataValues()
		{
			if (this.automaticHorizontalView)
			{
				this.method_0(0);
			}
			if (this.AutomaticVerticallView)
			{
				this.method_0(1);
			}
		}

		// Token: 0x060076CD RID: 30413 RVA: 0x0045B0DC File Offset: 0x004592DC
		public void method_0(int axis)
		{
			if (axis == 0)
			{
				double maxValue = ((IInternalGraphData)this).GetMaxValue(0, true);
				double minValue = ((IInternalGraphData)this).GetMinValue(0, true);
				this.horizontalViewOrigin = minValue;
				this.horizontalViewSize = maxValue - minValue;
				return;
			}
			double maxValue2 = ((IInternalGraphData)this).GetMaxValue(1, true);
			double minValue2 = ((IInternalGraphData)this).GetMinValue(1, true);
			this.verticalViewOrigin = minValue2;
			this.verticalViewSize = maxValue2 - minValue2;
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x060076CE RID: 30414 RVA: 0x001C7D76 File Offset: 0x001C5F76
		// (set) Token: 0x060076CF RID: 30415 RVA: 0x001C7D7E File Offset: 0x001C5F7E
		public double HorizontalViewSize
		{
			get
			{
				return this.horizontalViewSize;
			}
			set
			{
				this.horizontalViewSize = value;
				this.method_2();
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060076D0 RID: 30416 RVA: 0x001C7D8D File Offset: 0x001C5F8D
		// (set) Token: 0x060076D1 RID: 30417 RVA: 0x001C7D95 File Offset: 0x001C5F95
		public double HorizontalViewOrigin
		{
			get
			{
				return this.horizontalViewOrigin;
			}
			set
			{
				this.horizontalViewOrigin = value;
				this.method_2();
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060076D2 RID: 30418 RVA: 0x001C7DA4 File Offset: 0x001C5FA4
		// (set) Token: 0x060076D3 RID: 30419 RVA: 0x001C7DAC File Offset: 0x001C5FAC
		public double VerticalViewSize
		{
			get
			{
				return this.verticalViewSize;
			}
			set
			{
				this.verticalViewSize = value;
				this.method_2();
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060076D4 RID: 30420 RVA: 0x001C7DBB File Offset: 0x001C5FBB
		// (set) Token: 0x060076D5 RID: 30421 RVA: 0x001C7DC3 File Offset: 0x001C5FC3
		public double VerticalViewOrigin
		{
			get
			{
				return this.verticalViewOrigin;
			}
			set
			{
				this.verticalViewOrigin = value;
				this.method_2();
			}
		}

		// Token: 0x060076D6 RID: 30422 RVA: 0x0045B138 File Offset: 0x00459338
		public static void smethod_0(GraphData.CategoryData data, GStruct159 point)
		{
			if (data.MaxRadius == null || data.MaxRadius.Value < point.z)
			{
				data.MaxRadius = new double?(point.z);
			}
			if (data.MaxX == null || data.MaxX.Value < point.x)
			{
				data.MaxX = new double?(point.x);
			}
			if (data.MinX == null || data.MinX.Value > point.x)
			{
				data.MinX = new double?(point.x);
			}
			if (data.MaxY == null || data.MaxY.Value < point.y)
			{
				data.MaxY = new double?(point.y);
			}
			if (data.MinY == null || data.MinY.Value > point.y)
			{
				data.MinY = new double?(point.y);
			}
		}

		// Token: 0x060076D7 RID: 30423 RVA: 0x001C7DD2 File Offset: 0x001C5FD2
		public void Update()
		{
			this.SliderUpdated = false;
			this.Sliders.RemoveAll(new Predicate<GraphData.Class1078>(this.method_7));
			if (this.SliderUpdated)
			{
				this.method_1();
			}
		}

		// Token: 0x060076D8 RID: 30424 RVA: 0x001C7E01 File Offset: 0x001C6001
		public void method_1()
		{
			if (this.SuspendEvents)
			{
				return;
			}
			if (this.RealtimeDataChanged != null)
			{
				this.RealtimeDataChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060076D9 RID: 30425 RVA: 0x001C7E25 File Offset: 0x001C6025
		public void method_2()
		{
			if (this.SuspendEvents)
			{
				return;
			}
			if (this.DataChanged != null)
			{
				this.DataChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060076DA RID: 30426 RVA: 0x001C7E49 File Offset: 0x001C6049
		public void StartBatch()
		{
			this.SuspendEvents = true;
		}

		// Token: 0x060076DB RID: 30427 RVA: 0x001C7E52 File Offset: 0x001C6052
		public void EndBatch()
		{
			this.SuspendEvents = false;
			this.method_2();
		}

		// Token: 0x060076DC RID: 30428 RVA: 0x001C7E61 File Offset: 0x001C6061
		public void ClearAndMakeBezierCurve(string category)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			this.CategoryData[category].IsBezierCurve = true;
			this.ClearCategory(category);
		}

		// Token: 0x060076DD RID: 30429 RVA: 0x001C7E95 File Offset: 0x001C6095
		public void ClearAndMakeLinear(string category)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			this.CategoryData[category].IsBezierCurve = false;
			this.ClearCategory(category);
		}

		// Token: 0x14000184 RID: 388
		// (add) Token: 0x060076DE RID: 30430 RVA: 0x001C7EC9 File Offset: 0x001C60C9
		// (remove) Token: 0x060076DF RID: 30431 RVA: 0x001C7ED2 File Offset: 0x001C60D2
		public event EventHandler InternalRealTimeDataChanged
		{
			add
			{
				this.Event_1 += value;
			}
			remove
			{
				this.Event_1 -= value;
			}
		}

		// Token: 0x14000185 RID: 389
		// (add) Token: 0x060076E0 RID: 30432 RVA: 0x001C7EDB File Offset: 0x001C60DB
		// (remove) Token: 0x060076E1 RID: 30433 RVA: 0x001C7EE4 File Offset: 0x001C60E4
		public event EventHandler InternalDataChanged
		{
			add
			{
				this.Event_0 += value;
			}
			remove
			{
				this.Event_0 -= value;
			}
		}

		// Token: 0x060076E2 RID: 30434 RVA: 0x0045B23C File Offset: 0x0045943C
		public void RenameCategory(string prevName, string newName)
		{
			if (prevName == newName)
			{
				return;
			}
			if (this.CategoryData.ContainsKey(newName))
			{
				throw new ArgumentException(string.Format("A category named {0} already exists", newName));
			}
			GraphData.CategoryData categoryData = this.CategoryData[prevName];
			this.CategoryData.Remove(prevName);
			categoryData.Name = newName;
			this.CategoryData.Add(newName, categoryData);
			this.method_2();
		}

		// Token: 0x060076E3 RID: 30435 RVA: 0x0045B2A8 File Offset: 0x004594A8
		public void AddCategory(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, Material innerFill, bool strechFill, Material pointMaterial, double pointSize)
		{
			if (this.CategoryData.ContainsKey(category))
			{
				throw new ArgumentException(string.Format("A category named {0} already exists", category));
			}
			GraphData.CategoryData categoryData = new GraphData.CategoryData();
			this.CategoryData.Add(category, categoryData);
			categoryData.Name = category;
			categoryData.LineMaterial = lineMaterial;
			categoryData.LineHoverPrefab = null;
			categoryData.PointHoverPrefab = null;
			categoryData.FillMaterial = innerFill;
			categoryData.LineThickness = lineThickness;
			categoryData.LineTiling = lineTiling;
			categoryData.StetchFill = strechFill;
			categoryData.PointMaterial = pointMaterial;
			categoryData.PointSize = pointSize;
			this.method_2();
		}

		// Token: 0x060076E4 RID: 30436 RVA: 0x001C7EED File Offset: 0x001C60ED
		public void Set2DCategoryPrefabs(string category, ChartItemEffect lineHover, ChartItemEffect pointHover)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			categoryData.LineHoverPrefab = lineHover;
			categoryData.PointHoverPrefab = pointHover;
		}

		// Token: 0x060076E5 RID: 30437 RVA: 0x0045B338 File Offset: 0x00459538
		public void AddCategory3DGraph(string category, PathGenerator linePrefab, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, FillPathGenerator fillPrefab, Material innerFill, bool strechFill, GameObject pointPrefab, Material pointMaterial, double pointSize, double depth, bool isCurve, int segmentsPerCurve)
		{
			if (this.CategoryData.ContainsKey(category))
			{
				throw new ArgumentException(string.Format("A category named {0} already exists", category));
			}
			if (depth < 0.0)
			{
				depth = 0.0;
			}
			GraphData.CategoryData categoryData = new GraphData.CategoryData();
			this.CategoryData.Add(category, categoryData);
			categoryData.Name = category;
			categoryData.LineMaterial = lineMaterial;
			categoryData.FillMaterial = innerFill;
			categoryData.LineThickness = lineThickness;
			categoryData.LineTiling = lineTiling;
			categoryData.StetchFill = strechFill;
			categoryData.PointMaterial = pointMaterial;
			categoryData.PointSize = pointSize;
			categoryData.LinePrefab = linePrefab;
			categoryData.FillPrefab = fillPrefab;
			categoryData.DotPrefab = pointPrefab;
			categoryData.Depth = depth;
			categoryData.IsBezierCurve = isCurve;
			categoryData.SegmentsPerCurve = segmentsPerCurve;
			this.method_2();
		}

		// Token: 0x060076E6 RID: 30438 RVA: 0x0045B404 File Offset: 0x00459604
		public void SetCategoryLine(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			categoryData.LineMaterial = lineMaterial;
			categoryData.LineThickness = lineThickness;
			categoryData.LineTiling = lineTiling;
			this.method_2();
		}

		// Token: 0x060076E7 RID: 30439 RVA: 0x001C7F21 File Offset: 0x001C6121
		public void Clear()
		{
			this.Sliders.Clear();
			this.CategoryData.Clear();
		}

		// Token: 0x060076E8 RID: 30440 RVA: 0x001C7F39 File Offset: 0x001C6139
		public bool HasCategory(string category)
		{
			return this.CategoryData.ContainsKey(category);
		}

		// Token: 0x060076E9 RID: 30441 RVA: 0x0045B454 File Offset: 0x00459654
		public bool RemoveCategory(string category)
		{
			GraphData.Class1079 @class = new GraphData.Class1079();
			@class.category = category;
			this.Sliders.RemoveAll(new Predicate<GraphData.Class1078>(@class.method_0));
			return this.CategoryData.Remove(@class.category);
		}

		// Token: 0x060076EA RID: 30442 RVA: 0x001C7F47 File Offset: 0x001C6147
		public void SetCategoryPoint(string category, Material pointMaterial, double pointSize)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			categoryData.PointMaterial = pointMaterial;
			categoryData.PointSize = pointSize;
			this.method_2();
		}

		// Token: 0x060076EB RID: 30443 RVA: 0x0045B498 File Offset: 0x00459698
		public void Set3DCategoryPrefabs(string category, PathGenerator linePrefab, FillPathGenerator fillPrefab, GameObject dotPrefab)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			categoryData.LinePrefab = linePrefab;
			categoryData.DotPrefab = dotPrefab;
			categoryData.FillPrefab = fillPrefab;
			this.method_2();
		}

		// Token: 0x060076EC RID: 30444 RVA: 0x0045B4E8 File Offset: 0x004596E8
		public void Set3DCategoryDepth(string category, double depth)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			if (depth < 0.0)
			{
				depth = 0.0;
			}
			this.CategoryData[category].Depth = depth;
			this.method_2();
		}

		// Token: 0x060076ED RID: 30445 RVA: 0x001C7F81 File Offset: 0x001C6181
		public void SetCategoryFill(string category, Material fillMaterial, bool strechFill)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			categoryData.FillMaterial = fillMaterial;
			categoryData.StetchFill = strechFill;
			this.method_2();
		}

		// Token: 0x060076EE RID: 30446 RVA: 0x0045B540 File Offset: 0x00459740
		public void ClearCategory(string category)
		{
			GraphData.Class1080 @class = new GraphData.Class1080();
			@class.category = category;
			if (!this.CategoryData.ContainsKey(@class.category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			this.Sliders.RemoveAll(new Predicate<GraphData.Class1078>(@class.method_0));
			this.CategoryData[@class.category].MaxX = null;
			this.CategoryData[@class.category].MaxY = null;
			this.CategoryData[@class.category].MinX = null;
			this.CategoryData[@class.category].MinY = null;
			this.CategoryData[@class.category].MaxRadius = null;
			this.CategoryData[@class.category].Data.Clear();
			this.CategoryData[@class.category].Regenerate = true;
			this.method_2();
		}

		// Token: 0x060076EF RID: 30447 RVA: 0x0045B654 File Offset: 0x00459854
		public void AddPointToCategory(string category, DateTime x, DateTime y, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(x);
			double num2 = Class1072.DateToValue(y);
			this.AddPointToCategory(category, num, num2, pointSize);
		}

		// Token: 0x060076F0 RID: 30448 RVA: 0x0045B67C File Offset: 0x0045987C
		public GStruct159 GetPoint(string category, int index)
		{
			List<GStruct159> points = this.CategoryData[category].getPoints();
			if (points.Count == 0)
			{
				return GStruct159.zero;
			}
			if (index < 0)
			{
				return points[0];
			}
			if (index < points.Count)
			{
				return points[index];
			}
			return points[points.Count - 1];
		}

		// Token: 0x060076F1 RID: 30449 RVA: 0x0045B6D4 File Offset: 0x004598D4
		public void AddPointToCategory(string category, DateTime x, double y, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(x);
			this.AddPointToCategory(category, num, y, pointSize);
		}

		// Token: 0x060076F2 RID: 30450 RVA: 0x0045B6F4 File Offset: 0x004598F4
		public void AddPointToCategory(string category, double x, DateTime y, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(y);
			this.AddPointToCategory(category, x, num, pointSize);
		}

		// Token: 0x060076F3 RID: 30451 RVA: 0x0045B714 File Offset: 0x00459914
		public void AddPointToCategoryRealtime(string category, DateTime x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(x);
			double num2 = Class1072.DateToValue(y);
			this.AddPointToCategoryRealtime(category, num, num2, slideTime, pointSize);
		}

		// Token: 0x060076F4 RID: 30452 RVA: 0x0045B740 File Offset: 0x00459940
		public void AddPointToCategoryRealtime(string category, DateTime x, double y, double slideTime = 0.0, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(x);
			this.AddPointToCategoryRealtime(category, num, y, slideTime, pointSize);
		}

		// Token: 0x060076F5 RID: 30453 RVA: 0x0045B764 File Offset: 0x00459964
		public void AddPointToCategoryRealtime(string category, double x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
		{
			double num = Class1072.DateToValue(y);
			this.AddPointToCategoryRealtime(category, x, num, slideTime, pointSize);
		}

		// Token: 0x060076F6 RID: 30454 RVA: 0x0045B788 File Offset: 0x00459988
		public void AddPointToCategoryRealtime(string category, double x, double y, double slideTime = 0.0, double pointSize = -1.0)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is Bezier curve. use AddCurveToCategory instead ");
				return;
			}
			GStruct159 gstruct = new GStruct159(x, y, pointSize);
			List<GStruct159> data = categoryData.Data;
			if (data.Count > 0 && data[data.Count - 1].x > gstruct.x)
			{
				Debug.LogWarning("realtime points can only be added at the end of the graph");
				return;
			}
			if (slideTime > 0.0 && data.Count != 0)
			{
				GraphData.Class1078 @class = new GraphData.Class1078
				{
					category = category,
					from = data.Count - 1,
					index = data.Count,
					startTime = (double)Time.time,
					totalTime = slideTime,
					To = gstruct
				};
				this.Sliders.Add(@class);
				@class.current = data[data.Count - 1];
				data.Add(@class.current);
			}
			else
			{
				data.Add(gstruct);
				GraphData.smethod_0(categoryData, gstruct);
			}
			this.method_1();
		}

		// Token: 0x060076F7 RID: 30455 RVA: 0x001C7FBB File Offset: 0x001C61BB
		public void SetCurveInitialPoint(string category, DateTime x, double y, double pointSize = -1.0)
		{
			this.SetCurveInitialPoint(category, Class1072.DateToValue(x), y, pointSize);
		}

		// Token: 0x060076F8 RID: 30456 RVA: 0x001C7FCD File Offset: 0x001C61CD
		public void SetCurveInitialPoint(string category, DateTime x, DateTime y, double pointSize = -1.0)
		{
			this.SetCurveInitialPoint(category, Class1072.DateToValue(x), Class1072.DateToValue(y), pointSize);
		}

		// Token: 0x060076F9 RID: 30457 RVA: 0x001C7FE4 File Offset: 0x001C61E4
		public void SetCurveInitialPoint(string category, double x, DateTime y, double pointSize = -1.0)
		{
			this.SetCurveInitialPoint(category, x, Class1072.DateToValue(y), pointSize);
		}

		// Token: 0x060076FA RID: 30458 RVA: 0x0045B8A8 File Offset: 0x00459AA8
		public void SetCurveInitialPoint(string category, double x, double y, double pointSize = -1.0)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (!categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is not Bezier curve. use AddPointToCategory instead ");
				return;
			}
			if (categoryData.Data.Count > 0)
			{
				Debug.LogWarning("Initial point already set for this category, call is ignored. Call ClearCategory to create a new curve");
				return;
			}
			categoryData.Regenerate = true;
			if (categoryData.MaxRadius == null || categoryData.MaxRadius.Value < pointSize)
			{
				categoryData.MaxRadius = new double?(pointSize);
			}
			if (categoryData.MaxX == null || categoryData.MaxX.Value < x)
			{
				categoryData.MaxX = new double?(x);
			}
			if (categoryData.MinX == null || categoryData.MinX.Value > x)
			{
				categoryData.MinX = new double?(x);
			}
			if (categoryData.MaxY == null || categoryData.MaxY.Value < y)
			{
				categoryData.MaxY = new double?(y);
			}
			if (categoryData.MinY == null || categoryData.MinY.Value > y)
			{
				categoryData.MinY = new double?(y);
			}
			GStruct159 item = new GStruct159(x, y, pointSize);
			categoryData.Data.Add(item);
			this.method_2();
		}

		// Token: 0x060076FB RID: 30459 RVA: 0x001C7FF6 File Offset: 0x001C61F6
		public double method_3(double a, double b, double c)
		{
			return Math.Min(a, Math.Min(b, c));
		}

		// Token: 0x060076FC RID: 30460 RVA: 0x001C8005 File Offset: 0x001C6205
		public double method_4(double a, double b, double c)
		{
			return Math.Max(a, Math.Max(b, c));
		}

		// Token: 0x060076FD RID: 30461 RVA: 0x001C8014 File Offset: 0x001C6214
		public GStruct158 method_5(GStruct158 a, GStruct158 b, GStruct158 c)
		{
			return new GStruct158(this.method_4(a.x, b.x, c.x), this.method_4(a.y, b.y, c.y));
		}

		// Token: 0x060076FE RID: 30462 RVA: 0x001C804B File Offset: 0x001C624B
		public GStruct158 method_6(GStruct158 a, GStruct158 b, GStruct158 c)
		{
			return new GStruct158(this.method_3(a.x, b.x, c.x), this.method_3(a.y, b.y, c.y));
		}

		// Token: 0x060076FF RID: 30463 RVA: 0x0045B9F0 File Offset: 0x00459BF0
		public void MakeCurveCategorySmooth(string category)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (!categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is not Bezier curve. use AddPointToCategory instead ");
				return;
			}
			List<GStruct159> data = categoryData.Data;
			categoryData.Regenerate = true;
			this.MTmpDriv.Clear();
			for (int i = 0; i < data.Count; i += 3)
			{
				GStruct159 b = data[Mathf.Max(i - 3, 0)];
				GStruct159 a = data[Mathf.Min(i + 3, data.Count - 1)] - b;
				this.MTmpDriv.Add(a * 0.25);
			}
			for (int j = 3; j < data.Count; j += 3)
			{
				int num = j / 3;
				GStruct159 value = data[j - 3] + this.MTmpDriv[num - 1];
				GStruct159 value2 = data[j] - this.MTmpDriv[num];
				data[j - 2] = value;
				data[j - 1] = value2;
			}
			this.method_2();
		}

		// Token: 0x06007700 RID: 30464 RVA: 0x0045BB20 File Offset: 0x00459D20
		public void AddLinearCurveToCategory(string category, GStruct158 toPoint, double pointSize = -1.0)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (!categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is not Bezier curve. use AddPointToCategory instead ");
				return;
			}
			if (categoryData.Data.Count == 0)
			{
				Debug.LogWarning("Initial not set for this category, call is ignored. Call SetCurveInitialPoint to create a new curve");
				return;
			}
			List<GStruct159> data = categoryData.Data;
			GStruct159 a = data[data.Count - 1];
			GStruct159 gstruct = GStruct159.Lerp(a, toPoint.ToDoubleVector3(), 0.3333333432674408);
			GStruct159 gstruct2 = GStruct159.Lerp(a, toPoint.ToDoubleVector3(), 0.6666666865348816);
			this.AddCurveToCategory(category, gstruct.ToDoubleVector2(), gstruct2.ToDoubleVector2(), toPoint, pointSize);
		}

		// Token: 0x06007701 RID: 30465 RVA: 0x0045BBD8 File Offset: 0x00459DD8
		public void AddCurveToCategory(string category, GStruct158 controlPointA, GStruct158 controlPointB, GStruct158 toPoint, double pointSize = -1.0)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (!categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is not Bezier curve. use AddPointToCategory instead ");
				return;
			}
			if (categoryData.Data.Count == 0)
			{
				Debug.LogWarning("Initial not set for this category, call is ignored. Call SetCurveInitialPoint to create a new curve");
				return;
			}
			List<GStruct159> data = categoryData.Data;
			if (data.Count > 0 && data[data.Count - 1].x > toPoint.x)
			{
				Debug.LogWarning("Curves must be added sequentialy according to the x axis. toPoint.x is smaller then the previous point x value");
				return;
			}
			categoryData.Regenerate = true;
			GStruct158 gstruct = this.method_6(controlPointA, controlPointB, toPoint);
			GStruct158 gstruct2 = this.method_5(controlPointA, controlPointB, toPoint);
			if (categoryData.MaxRadius == null || categoryData.MaxRadius.Value < pointSize)
			{
				categoryData.MaxRadius = new double?(pointSize);
			}
			if (categoryData.MaxX == null || categoryData.MaxX.Value < gstruct2.x)
			{
				categoryData.MaxX = new double?(gstruct2.x);
			}
			if (categoryData.MinX == null || categoryData.MinX.Value > gstruct.x)
			{
				categoryData.MinX = new double?(gstruct.x);
			}
			if (categoryData.MaxY == null || categoryData.MaxY.Value < gstruct2.y)
			{
				categoryData.MaxY = new double?(gstruct2.y);
			}
			if (categoryData.MinY == null || categoryData.MinY.Value > gstruct.y)
			{
				categoryData.MinY = new double?(gstruct.y);
			}
			data.Add(controlPointA.ToDoubleVector3());
			data.Add(controlPointB.ToDoubleVector3());
			data.Add(new GStruct159(toPoint.x, toPoint.y, pointSize));
			this.method_2();
		}

		// Token: 0x06007702 RID: 30466 RVA: 0x0045BDB4 File Offset: 0x00459FB4
		public void AddPointToCategory(string category, double x, double y, double pointSize = -1.0)
		{
			if (!this.CategoryData.ContainsKey(category))
			{
				Debug.LogWarning("Invalid category name. Make sure the category is present in the graph");
				return;
			}
			GraphData.CategoryData categoryData = this.CategoryData[category];
			if (categoryData.IsBezierCurve)
			{
				Debug.LogWarning("Category is Bezier curve. use AddCurveToCategory instead ");
				return;
			}
			GStruct159 gstruct = new GStruct159(x, y, pointSize);
			List<GStruct159> data = categoryData.Data;
			if (categoryData.MaxRadius == null || categoryData.MaxRadius.Value < pointSize)
			{
				categoryData.MaxRadius = new double?(pointSize);
			}
			if (categoryData.MaxX == null || categoryData.MaxX.Value < gstruct.x)
			{
				categoryData.MaxX = new double?(gstruct.x);
			}
			if (categoryData.MinX == null || categoryData.MinX.Value > gstruct.x)
			{
				categoryData.MinX = new double?(gstruct.x);
			}
			if (categoryData.MaxY == null || categoryData.MaxY.Value < gstruct.y)
			{
				categoryData.MaxY = new double?(gstruct.y);
			}
			if (categoryData.MinY == null || categoryData.MinY.Value > gstruct.y)
			{
				categoryData.MinY = new double?(gstruct.y);
			}
			if (data.Count > 0 && data[data.Count - 1].x <= gstruct.x)
			{
				data.Add(gstruct);
				return;
			}
			int num = data.BinarySearch(gstruct, this.Comparer);
			if (num < 0)
			{
				num = ~num;
			}
			data.Insert(num, gstruct);
			this.method_2();
		}

		// Token: 0x06007703 RID: 30467 RVA: 0x0045BF48 File Offset: 0x0045A148
		public double GetMaxValue(int axis, bool dataValue)
		{
			if (!dataValue)
			{
				if (axis == 0 && !this.automaticHorizontalView)
				{
					return this.HorizontalViewOrigin + Math.Max(0.0010000000474974513, this.horizontalViewSize);
				}
				if (axis == 1 && !this.AutomaticVerticallView)
				{
					return this.VerticalViewOrigin + Math.Max(0.0010000000474974513, this.verticalViewSize);
				}
			}
			double? num = null;
			double num2 = 0.0;
			foreach (GraphData.CategoryData categoryData in this.CategoryData.Values)
			{
				if (categoryData.MaxRadius != null)
				{
					double num3 = num2;
					double? num4 = categoryData.MaxRadius;
					if (num3 < num4.GetValueOrDefault() & num4 != null)
					{
						num2 = categoryData.MaxRadius.Value;
					}
				}
				if (axis == 0)
				{
					if (num != null)
					{
						if (categoryData.MaxX == null)
						{
							continue;
						}
						double value = num.Value;
						double? num4 = categoryData.MaxX;
						if (!(value < num4.GetValueOrDefault() & num4 != null))
						{
							continue;
						}
					}
					num = categoryData.MaxX;
				}
				else
				{
					if (num != null)
					{
						if (categoryData.MaxY == null)
						{
							continue;
						}
						double value2 = num.Value;
						double? num4 = categoryData.MaxY;
						if (!(value2 < num4.GetValueOrDefault() & num4 != null))
						{
							continue;
						}
					}
					num = categoryData.MaxY;
				}
			}
			foreach (GraphData.Class1078 @class in this.Sliders)
			{
				if (axis == 0)
				{
					if (num == null || num.Value < @class.current.x)
					{
						num = new double?(@class.current.x);
					}
				}
				else if (num == null || num.Value < @class.current.y)
				{
					num = new double?(@class.current.y);
				}
			}
			if (num == null)
			{
				return 10.0;
			}
			double num5 = (axis == 0) ? this.automaticcHorizontaViewGap : this.automaticVerticalViewGap;
			return num.Value + num2 + num5;
		}

		// Token: 0x06007704 RID: 30468 RVA: 0x0045C19C File Offset: 0x0045A39C
		public double GetMinValue(int axis, bool dataValue)
		{
			if (!dataValue)
			{
				if (axis == 0 && !this.automaticHorizontalView)
				{
					return this.horizontalViewOrigin;
				}
				if (axis == 1 && !this.AutomaticVerticallView)
				{
					return this.verticalViewOrigin;
				}
			}
			double? num = null;
			double num2 = 0.0;
			foreach (GraphData.CategoryData categoryData in this.CategoryData.Values)
			{
				if (categoryData.MaxRadius != null)
				{
					double num3 = num2;
					double? num4 = categoryData.MaxRadius;
					if (num3 < num4.GetValueOrDefault() & num4 != null)
					{
						num2 = categoryData.MaxRadius.Value;
					}
				}
				if (axis == 0)
				{
					if (num != null)
					{
						if (categoryData.MinX == null)
						{
							continue;
						}
						double value = num.Value;
						double? num4 = categoryData.MinX;
						if (!(value > num4.GetValueOrDefault() & num4 != null))
						{
							continue;
						}
					}
					num = categoryData.MinX;
				}
				else
				{
					if (num != null)
					{
						if (categoryData.MinY == null)
						{
							continue;
						}
						double value2 = num.Value;
						double? num4 = categoryData.MinY;
						if (!(value2 > num4.GetValueOrDefault() & num4 != null))
						{
							continue;
						}
					}
					num = categoryData.MinY;
				}
			}
			foreach (GraphData.Class1078 @class in this.Sliders)
			{
				if (axis == 0)
				{
					if (num == null || num.Value > @class.current.x)
					{
						num = new double?(@class.current.x);
					}
				}
				else if (num == null || num.Value > @class.current.y)
				{
					num = new double?(@class.current.y);
				}
			}
			if (num == null)
			{
				return 0.0;
			}
			if (((IInternalGraphData)this).GetMaxValue(axis, dataValue) != num.Value)
			{
				double num5 = (axis == 0) ? this.automaticcHorizontaViewGap : this.automaticVerticalViewGap;
				return num.Value - num2 - num5;
			}
			if (num.Value == 0.0)
			{
				return -10.0;
			}
			return 0.0;
		}

		// Token: 0x06007705 RID: 30469 RVA: 0x0045C3FC File Offset: 0x0045A5FC
		public void OnAfterDeserialize()
		{
			if (this.mSerializedData == null)
			{
				return;
			}
			this.CategoryData.Clear();
			this.SuspendEvents = true;
			foreach (GraphData.SerializedCategory serializedCategory in this.mSerializedData)
			{
				if (serializedCategory.Depth < 0.0)
				{
					serializedCategory.Depth = 0.0;
				}
				string name = serializedCategory.Name;
				this.AddCategory3DGraph(name, serializedCategory.LinePrefab, serializedCategory.Material, serializedCategory.LineThickness, serializedCategory.LineTiling, serializedCategory.FillPrefab, serializedCategory.InnerFill, serializedCategory.StetchFill, serializedCategory.DotPrefab, serializedCategory.PointMaterial, serializedCategory.PointSize, serializedCategory.Depth, serializedCategory.IsBezierCurve, serializedCategory.SegmentsPerCurve);
				this.Set2DCategoryPrefabs(name, serializedCategory.LineHoverPrefab, serializedCategory.PointHoverPrefab);
				GraphData.CategoryData categoryData = this.CategoryData[name];
				if (categoryData.Data == null)
				{
					categoryData.Data = new List<GStruct159>();
				}
				else
				{
					categoryData.Data.Clear();
				}
				if (serializedCategory.data != null)
				{
					categoryData.Data.AddRange(serializedCategory.data);
				}
				categoryData.MaxX = serializedCategory.MaxX;
				categoryData.MaxY = serializedCategory.MaxY;
				categoryData.MinX = serializedCategory.MinX;
				categoryData.MinY = serializedCategory.MinY;
				categoryData.MaxRadius = serializedCategory.MaxRadius;
			}
			this.SuspendEvents = false;
		}

		// Token: 0x06007706 RID: 30470 RVA: 0x0045C568 File Offset: 0x0045A768
		public void OnBeforeSerialize()
		{
			List<GraphData.SerializedCategory> list = new List<GraphData.SerializedCategory>();
			foreach (KeyValuePair<string, GraphData.CategoryData> keyValuePair in this.CategoryData)
			{
				GraphData.SerializedCategory serializedCategory = new GraphData.SerializedCategory
				{
					Name = keyValuePair.Key,
					MaxX = keyValuePair.Value.MaxX,
					MinX = keyValuePair.Value.MinX,
					MaxY = keyValuePair.Value.MaxY,
					MaxRadius = keyValuePair.Value.MaxRadius,
					MinY = keyValuePair.Value.MinY,
					LineThickness = keyValuePair.Value.LineThickness,
					StetchFill = keyValuePair.Value.StetchFill,
					Material = keyValuePair.Value.LineMaterial,
					LineHoverPrefab = keyValuePair.Value.LineHoverPrefab,
					PointHoverPrefab = keyValuePair.Value.PointHoverPrefab,
					LineTiling = keyValuePair.Value.LineTiling,
					InnerFill = keyValuePair.Value.FillMaterial,
					data = keyValuePair.Value.Data.ToArray(),
					PointSize = keyValuePair.Value.PointSize,
					IsBezierCurve = keyValuePair.Value.IsBezierCurve,
					SegmentsPerCurve = keyValuePair.Value.SegmentsPerCurve,
					PointMaterial = keyValuePair.Value.PointMaterial,
					LinePrefab = keyValuePair.Value.LinePrefab,
					Depth = keyValuePair.Value.Depth,
					DotPrefab = keyValuePair.Value.DotPrefab,
					FillPrefab = keyValuePair.Value.FillPrefab
				};
				if (serializedCategory.Depth < 0.0)
				{
					serializedCategory.Depth = 0.0;
				}
				list.Add(serializedCategory);
			}
			this.mSerializedData = list.ToArray();
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06007707 RID: 30471 RVA: 0x001C8082 File Offset: 0x001C6282
		public int TotalCategories
		{
			get
			{
				return this.CategoryData.Count;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06007708 RID: 30472 RVA: 0x001C808F File Offset: 0x001C628F
		public IEnumerable<GraphData.CategoryData> Categories
		{
			get
			{
				return this.CategoryData.Values;
			}
		}

		// Token: 0x0600770A RID: 30474 RVA: 0x0045C80C File Offset: 0x0045AA0C
		[CompilerGenerated]
		public bool method_7(GraphData.Class1078 x)
		{
			GraphData.CategoryData categoryData;
			if (!this.CategoryData.TryGetValue(x.category, out categoryData))
			{
				return true;
			}
			if (categoryData.IsBezierCurve)
			{
				return false;
			}
			List<GStruct159> data = categoryData.Data;
			if (x.from >= data.Count || x.index >= data.Count)
			{
				return true;
			}
			GStruct159 a = data[x.from];
			GStruct159 to = x.To;
			double num = (double)Time.time;
			num -= x.startTime;
			if (x.totalTime <= 9.999999747378752E-05)
			{
				num = 1.0;
			}
			else
			{
				num /= x.totalTime;
			}
			GStruct159 gstruct = GStruct159.Lerp(a, to, num);
			x.current = gstruct;
			data[x.index] = gstruct;
			this.SliderUpdated = true;
			if (num >= 1.0)
			{
				GraphData.smethod_0(categoryData, gstruct);
				return true;
			}
			return false;
		}

		// Token: 0x04006541 RID: 25921
		[CompilerGenerated]
		private EventHandler DataChanged;

		// Token: 0x04006542 RID: 25922
		[CompilerGenerated]
		private EventHandler RealtimeDataChanged;

		// Token: 0x04006543 RID: 25923
		[NonSerialized]
		public bool SuspendEvents;

		// Token: 0x04006544 RID: 25924
		[NonSerialized]
		public bool SliderUpdated;

		// Token: 0x04006545 RID: 25925
		[NonSerialized]
		public List<GStruct159> MTmpDriv = new List<GStruct159>();

		// Token: 0x04006546 RID: 25926
		[SerializeField]
		public double automaticVerticalViewGap;

		// Token: 0x04006547 RID: 25927
		[SerializeField]
		public bool automaticVerticallView = true;

		// Token: 0x04006548 RID: 25928
		[SerializeField]
		public double automaticcHorizontaViewGap;

		// Token: 0x04006549 RID: 25929
		[SerializeField]
		public bool automaticHorizontalView = true;

		// Token: 0x0400654A RID: 25930
		[SerializeField]
		public double horizontalViewSize = 100.0;

		// Token: 0x0400654B RID: 25931
		[SerializeField]
		public double horizontalViewOrigin;

		// Token: 0x0400654C RID: 25932
		[SerializeField]
		public double verticalViewSize = 100.0;

		// Token: 0x0400654D RID: 25933
		[SerializeField]
		public double verticalViewOrigin;

		// Token: 0x0400654E RID: 25934
		[NonSerialized]
		public List<GraphData.Class1078> Sliders = new List<GraphData.Class1078>();

		// Token: 0x0400654F RID: 25935
		[NonSerialized]
		public GraphData.GClass1668 Comparer = new GraphData.GClass1668();

		// Token: 0x04006550 RID: 25936
		[NonSerialized]
		public Dictionary<string, GraphData.CategoryData> CategoryData = new Dictionary<string, GraphData.CategoryData>();

		// Token: 0x04006551 RID: 25937
		[SerializeField]
		public GraphData.SerializedCategory[] mSerializedData = new GraphData.SerializedCategory[0];

		// Token: 0x0200287B RID: 10363
		[Serializable]
		public class CategoryData
		{
			// Token: 0x06012061 RID: 73825 RVA: 0x0067A4E0 File Offset: 0x006786E0
			public List<GStruct159> getPoints()
			{
				if (!this.IsBezierCurve)
				{
					return this.Data;
				}
				if (!this.Regenerate)
				{
					return this.mTmpCurveData;
				}
				this.Regenerate = false;
				this.mTmpCurveData.Clear();
				if (this.Data.Count <= 0)
				{
					return this.mTmpCurveData;
				}
				this.mTmpCurveData.Add(this.Data[0]);
				if (this.Data.Count < 4)
				{
					return this.mTmpCurveData;
				}
				int num = this.Data.Count - 1;
				for (int i = 0; i < num; i += 3)
				{
					this.AddInnerCurve(this.Data[i], this.Data[i + 1], this.Data[i + 2], this.Data[i + 3]);
					this.mTmpCurveData.Add(this.Data[i + 3]);
				}
				return this.mTmpCurveData;
			}

			// Token: 0x06012062 RID: 73826 RVA: 0x0067A5D4 File Offset: 0x006787D4
			public void AddInnerCurve(GStruct159 p1, GStruct159 c1, GStruct159 c2, GStruct159 p2)
			{
				for (int i = 0; i < this.SegmentsPerCurve; i++)
				{
					double num = (double)i / (double)this.SegmentsPerCurve;
					double num2 = 1.0 - num;
					GStruct159 gstruct = num2 * num2 * num2 * p1 + 3.0 * num2 * num2 * num * c1 + 3.0 * num * num * num2 * c2 + num * num * num * p2;
					this.mTmpCurveData.Add(new GStruct159(gstruct.x, gstruct.y, 0.0));
				}
			}

			// Token: 0x0400E8A1 RID: 59553
			public string Name;

			// Token: 0x0400E8A2 RID: 59554
			public bool IsBezierCurve;

			// Token: 0x0400E8A3 RID: 59555
			public int SegmentsPerCurve = 10;

			// Token: 0x0400E8A4 RID: 59556
			public List<GStruct159> mTmpCurveData = new List<GStruct159>();

			// Token: 0x0400E8A5 RID: 59557
			public List<GStruct159> Data = new List<GStruct159>();

			// Token: 0x0400E8A6 RID: 59558
			public bool Regenerate = true;

			// Token: 0x0400E8A7 RID: 59559
			public double? MaxX;

			// Token: 0x0400E8A8 RID: 59560
			public double? MaxY;

			// Token: 0x0400E8A9 RID: 59561
			public double? MinX;

			// Token: 0x0400E8AA RID: 59562
			public double? MinY;

			// Token: 0x0400E8AB RID: 59563
			public double? MaxRadius;

			// Token: 0x0400E8AC RID: 59564
			public ChartItemEffect LineHoverPrefab;

			// Token: 0x0400E8AD RID: 59565
			public ChartItemEffect PointHoverPrefab;

			// Token: 0x0400E8AE RID: 59566
			public Material LineMaterial;

			// Token: 0x0400E8AF RID: 59567
			public MaterialTiling LineTiling;

			// Token: 0x0400E8B0 RID: 59568
			public double LineThickness = 1.0;

			// Token: 0x0400E8B1 RID: 59569
			public Material FillMaterial;

			// Token: 0x0400E8B2 RID: 59570
			public bool StetchFill;

			// Token: 0x0400E8B3 RID: 59571
			public Material PointMaterial;

			// Token: 0x0400E8B4 RID: 59572
			public double PointSize = 5.0;

			// Token: 0x0400E8B5 RID: 59573
			public PathGenerator LinePrefab;

			// Token: 0x0400E8B6 RID: 59574
			public FillPathGenerator FillPrefab;

			// Token: 0x0400E8B7 RID: 59575
			public GameObject DotPrefab;

			// Token: 0x0400E8B8 RID: 59576
			public double Depth;
		}

		// Token: 0x0200287C RID: 10364
		public class GClass1668 : IComparer<GStruct159>
		{
			// Token: 0x06012064 RID: 73828 RVA: 0x0023BE7C File Offset: 0x0023A07C
			public int Compare(GStruct159 x, GStruct159 y)
			{
				if (x.x < y.x)
				{
					return -1;
				}
				if (x.x <= y.x)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x0200287D RID: 10365
		[Serializable]
		public class SerializedCategory
		{
			// Token: 0x0400E8B9 RID: 59577
			[GAttribute22]
			public double Depth;

			// Token: 0x0400E8BA RID: 59578
			[GAttribute22]
			public PathGenerator LinePrefab;

			// Token: 0x0400E8BB RID: 59579
			[GAttribute22]
			public FillPathGenerator FillPrefab;

			// Token: 0x0400E8BC RID: 59580
			[GAttribute22]
			public GameObject DotPrefab;

			// Token: 0x0400E8BD RID: 59581
			[HideInInspector]
			public GStruct159[] data;

			// Token: 0x0400E8BE RID: 59582
			[HideInInspector]
			public double? MaxX;

			// Token: 0x0400E8BF RID: 59583
			[HideInInspector]
			public double? MaxY;

			// Token: 0x0400E8C0 RID: 59584
			[HideInInspector]
			public double? MinX;

			// Token: 0x0400E8C1 RID: 59585
			[HideInInspector]
			public double? MinY;

			// Token: 0x0400E8C2 RID: 59586
			[HideInInspector]
			public double? MaxRadius;

			// Token: 0x0400E8C3 RID: 59587
			public string Name;

			// Token: 0x0400E8C4 RID: 59588
			public bool IsBezierCurve;

			// Token: 0x0400E8C5 RID: 59589
			public int SegmentsPerCurve = 10;

			// Token: 0x0400E8C6 RID: 59590
			public ChartItemEffect LineHoverPrefab;

			// Token: 0x0400E8C7 RID: 59591
			public ChartItemEffect PointHoverPrefab;

			// Token: 0x0400E8C8 RID: 59592
			public Material Material;

			// Token: 0x0400E8C9 RID: 59593
			public MaterialTiling LineTiling;

			// Token: 0x0400E8CA RID: 59594
			public Material InnerFill;

			// Token: 0x0400E8CB RID: 59595
			public double LineThickness = 1.0;

			// Token: 0x0400E8CC RID: 59596
			public bool StetchFill;

			// Token: 0x0400E8CD RID: 59597
			public Material PointMaterial;

			// Token: 0x0400E8CE RID: 59598
			public double PointSize;
		}

		// Token: 0x0200287E RID: 10366
		public class Class1078
		{
			// Token: 0x0400E8CF RID: 59599
			public string category;

			// Token: 0x0400E8D0 RID: 59600
			public int from;

			// Token: 0x0400E8D1 RID: 59601
			public GStruct159 To;

			// Token: 0x0400E8D2 RID: 59602
			public GStruct159 current;

			// Token: 0x0400E8D3 RID: 59603
			public int index;

			// Token: 0x0400E8D4 RID: 59604
			public double startTime;

			// Token: 0x0400E8D5 RID: 59605
			public double totalTime;
		}

		// Token: 0x0200287F RID: 10367
		[CompilerGenerated]
		public class Class1079
		{
			// Token: 0x06012069 RID: 73833 RVA: 0x0023BED6 File Offset: 0x0023A0D6
			public bool method_0(GraphData.Class1078 x)
			{
				return x.category == this.category;
			}

			// Token: 0x0400E8D6 RID: 59606
			public string category;
		}

		// Token: 0x02002880 RID: 10368
		[CompilerGenerated]
		public class Class1080
		{
			// Token: 0x0601206B RID: 73835 RVA: 0x0023BEF1 File Offset: 0x0023A0F1
			public bool method_0(GraphData.Class1078 x)
			{
				return x.category == this.category;
			}

			// Token: 0x0400E8D7 RID: 59607
			public string category;
		}
	}
}
