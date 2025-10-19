using System;
using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;

// Token: 0x020000CB RID: 203
public class GraphAnimation : MonoBehaviour
{
	// Token: 0x0600053B RID: 1339 RVA: 0x00178E78 File Offset: 0x00177078
	public void Start()
	{
		this.graphChartBase_0 = base.GetComponent<GraphChartBase>();
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x00178E86 File Offset: 0x00177086
	public bool method_0(float val)
	{
		return !float.IsNaN(val) && !float.IsInfinity(val);
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x0027C480 File Offset: 0x0027A680
	public void Animate(string category, List<Vector2> points, float totalTime)
	{
		if (this.graphChartBase_0 == null)
		{
			return;
		}
		if (points == null)
		{
			return;
		}
		if (points.Count == 0)
		{
			return;
		}
		GraphAnimation.Class90 @class = new GraphAnimation.Class90();
		@class.maxX = float.MinValue;
		@class.maxY = float.MinValue;
		@class.minX = float.MaxValue;
		@class.minY = float.MaxValue;
		for (int i = 0; i < points.Count; i++)
		{
			@class.maxX = Mathf.Max(points[i].x, @class.maxX);
			@class.maxY = Mathf.Max(points[i].y, @class.maxY);
			@class.minX = Mathf.Min(points[i].x, @class.minX);
			@class.minY = Mathf.Min(points[i].y, @class.minY);
		}
		if (this.ModifyRange)
		{
			float num = @class.maxX;
			float num2 = @class.maxY;
			float num3 = @class.minX;
			float num4 = @class.minY;
			foreach (GraphAnimation.Class90 class2 in this.dictionary_0.Values)
			{
				num = Mathf.Max(num, class2.maxX);
				num2 = Mathf.Max(num2, class2.maxY);
				num3 = Mathf.Min(num3, class2.minX);
				num4 = Mathf.Min(num4, class2.minY);
			}
			GraphData dataSource = this.graphChartBase_0.DataSource;
			num = (float)Math.Max(((IInternalGraphData)dataSource).GetMaxValue(0, true), (double)num);
			num3 = (float)Math.Min(((IInternalGraphData)dataSource).GetMinValue(0, true), (double)num3);
			num2 = (float)Math.Max(((IInternalGraphData)dataSource).GetMaxValue(1, true), (double)num2);
			num4 = (float)Math.Min(((IInternalGraphData)dataSource).GetMinValue(1, true), (double)num4);
			if (this.method_0(num) && this.method_0(num2) && this.method_0(num3) && this.method_0(num4))
			{
				this.graphChartBase_0.DataSource.StartBatch();
				this.graphChartBase_0.DataSource.AutomaticHorizontalView = false;
				this.graphChartBase_0.DataSource.AutomaticVerticallView = false;
				this.graphChartBase_0.DataSource.HorizontalViewSize = (double)(num - num3);
				this.graphChartBase_0.DataSource.HorizontalViewOrigin = (double)num3;
				this.graphChartBase_0.DataSource.VerticalViewSize = (double)(num2 - num4);
				this.graphChartBase_0.DataSource.VerticalViewOrigin = (double)num4;
				this.graphChartBase_0.DataSource.EndBatch();
			}
		}
		@class.points = points;
		@class.index = 0;
		@class.next = 0f;
		@class.totalTime = totalTime;
		@class.category = category;
		this.graphChartBase_0.DataSource.ClearCategory(category);
		this.dictionary_0[category] = @class;
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0027C76C File Offset: 0x0027A96C
	public void Update()
	{
		if (this.graphChartBase_0 == null)
		{
			return;
		}
		foreach (GraphAnimation.Class90 @class in this.dictionary_0.Values)
		{
			@class.Update(this.graphChartBase_0);
		}
	}

	// Token: 0x040004A4 RID: 1188
	private GraphChartBase graphChartBase_0;

	// Token: 0x040004A5 RID: 1189
	public float AnimationTime = 3f;

	// Token: 0x040004A6 RID: 1190
	public bool ModifyRange = true;

	// Token: 0x040004A7 RID: 1191
	private Dictionary<string, GraphAnimation.Class90> dictionary_0 = new Dictionary<string, GraphAnimation.Class90>();

	// Token: 0x020021F5 RID: 8693
	public class Class90
	{
		// Token: 0x06010CD7 RID: 68823 RVA: 0x00642800 File Offset: 0x00640A00
		public void Update(GraphChartBase graphChart)
		{
			if (graphChart == null || this.points == null || this.points.Count == 0)
			{
				return;
			}
			if (this.index >= this.points.Count)
			{
				return;
			}
			this.next -= Time.deltaTime;
			if (this.next <= 0f)
			{
				this.next = this.totalTime / (float)this.points.Count;
				Vector2 vector = this.points[this.index];
				graphChart.DataSource.AddPointToCategoryRealtime(this.category, (double)vector.x, (double)vector.y, (double)this.next, -1.0);
				this.index++;
			}
		}

		// Token: 0x0400CF55 RID: 53077
		public float maxX;

		// Token: 0x0400CF56 RID: 53078
		public float minX;

		// Token: 0x0400CF57 RID: 53079
		public float maxY;

		// Token: 0x0400CF58 RID: 53080
		public float minY;

		// Token: 0x0400CF59 RID: 53081
		public float totalTime = 3f;

		// Token: 0x0400CF5A RID: 53082
		public float next;

		// Token: 0x0400CF5B RID: 53083
		public string category;

		// Token: 0x0400CF5C RID: 53084
		public List<Vector2> points;

		// Token: 0x0400CF5D RID: 53085
		public int index;
	}
}
