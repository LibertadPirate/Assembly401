using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph
{
	// Token: 0x02000EF2 RID: 3826
	[ExecuteInEditMode]
	public abstract class GraphChartBase : AxisChart, ISerializationCallbackReceiver
	{
		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x0600768E RID: 30350 RVA: 0x001C7AB8 File Offset: 0x001C5CB8
		// (set) Token: 0x0600768F RID: 30351 RVA: 0x001C7AC0 File Offset: 0x001C5CC0
		public float HeightRatio
		{
			get
			{
				return this.heightRatio;
			}
			set
			{
				this.heightRatio = value;
				this.Invalidate();
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06007690 RID: 30352 RVA: 0x001C7ACF File Offset: 0x001C5CCF
		// (set) Token: 0x06007691 RID: 30353 RVA: 0x001C7AD7 File Offset: 0x001C5CD7
		public float WidthRatio
		{
			get
			{
				return this.widthRatio;
			}
			set
			{
				this.widthRatio = value;
				this.Invalidate();
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06007692 RID: 30354 RVA: 0x001C7AE6 File Offset: 0x001C5CE6
		// (set) Token: 0x06007693 RID: 30355 RVA: 0x001C7AEE File Offset: 0x001C5CEE
		public bool Scrollable
		{
			get
			{
				return this.scrollable;
			}
			set
			{
				this.scrollable = value;
				this.Invalidate();
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06007694 RID: 30356 RVA: 0x001C7AFD File Offset: 0x001C5CFD
		// (set) Token: 0x06007695 RID: 30357 RVA: 0x001C7B05 File Offset: 0x001C5D05
		public bool AutoScrollHorizontally
		{
			get
			{
				return this.autoScrollHorizontally;
			}
			set
			{
				this.autoScrollHorizontally = value;
				this.GenerateRealtime();
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06007696 RID: 30358 RVA: 0x001C7B14 File Offset: 0x001C5D14
		// (set) Token: 0x06007697 RID: 30359 RVA: 0x001C7B1C File Offset: 0x001C5D1C
		public double HorizontalScrolling
		{
			get
			{
				return this.horizontalScrolling;
			}
			set
			{
				this.horizontalScrolling = value;
				this.GenerateRealtime();
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06007698 RID: 30360 RVA: 0x001C7B2B File Offset: 0x001C5D2B
		// (set) Token: 0x06007699 RID: 30361 RVA: 0x001C7B33 File Offset: 0x001C5D33
		public bool AutoScrollVertically
		{
			get
			{
				return this.autoScrollVertically;
			}
			set
			{
				this.autoScrollVertically = value;
				this.GenerateRealtime();
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x0600769A RID: 30362 RVA: 0x001C7B42 File Offset: 0x001C5D42
		// (set) Token: 0x0600769B RID: 30363 RVA: 0x001C7B4A File Offset: 0x001C5D4A
		public double VerticalScrolling
		{
			get
			{
				return this.verticalScrolling;
			}
			set
			{
				this.verticalScrolling = value;
				this.GenerateRealtime();
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600769C RID: 30364 RVA: 0x001C7B59 File Offset: 0x001C5D59
		public GraphData DataSource
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x0600769D RID: 30365 RVA: 0x0045A76C File Offset: 0x0045896C
		public override double GetScrollOffset(int axis)
		{
			if (!this.scrollable)
			{
				return 0.0;
			}
			if ((this.autoScrollHorizontally && axis == 0) || (this.autoScrollVertically && axis == 1))
			{
				double maxValue = ((IInternalGraphData)this.Data).GetMaxValue(axis, false);
				return ((IInternalGraphData)this.Data).GetMaxValue(axis, true) - maxValue;
			}
			if (axis == 1)
			{
				return this.verticalScrolling;
			}
			if (axis == 0)
			{
				return this.horizontalScrolling;
			}
			return base.GetScrollOffset(axis);
		}

		// Token: 0x0600769E RID: 30366 RVA: 0x0045A7DC File Offset: 0x004589DC
		public void method_3()
		{
			((IInternalGraphData)this.Data).InternalDataChanged -= this.Data_InternalDataChanged;
			((IInternalGraphData)this.Data).InternalRealTimeDataChanged -= this.Data_InternalRealTimeDataChanged;
			((IInternalGraphData)this.Data).InternalDataChanged += this.Data_InternalDataChanged;
			((IInternalGraphData)this.Data).InternalRealTimeDataChanged += this.Data_InternalRealTimeDataChanged;
		}

		// Token: 0x0600769F RID: 30367 RVA: 0x001C7B61 File Offset: 0x001C5D61
		public void Data_InternalRealTimeDataChanged(object sender, EventArgs e)
		{
			this.GenerateRealtime();
		}

		// Token: 0x060076A0 RID: 30368 RVA: 0x001C7B69 File Offset: 0x001C5D69
		public void Data_InternalDataChanged(object sender, EventArgs e)
		{
			this.Invalidate();
		}

		// Token: 0x060076A1 RID: 30369 RVA: 0x001C7B71 File Offset: 0x001C5D71
		public override void Start()
		{
			base.Start();
			if (!GClass1664.Boolean_0)
			{
				this.method_3();
			}
			this.Invalidate();
		}

		// Token: 0x060076A2 RID: 30370 RVA: 0x001C7B8C File Offset: 0x001C5D8C
		public override void OnValidate()
		{
			base.OnValidate();
			if (!GClass1664.Boolean_0)
			{
				this.method_3();
			}
			this.Data.RestoreDataValues();
			this.Invalidate();
		}

		// Token: 0x060076A3 RID: 30371 RVA: 0x001C7BB2 File Offset: 0x001C5DB2
		public override void OnLabelSettingChanged()
		{
			base.OnLabelSettingChanged();
			this.Invalidate();
		}

		// Token: 0x060076A4 RID: 30372 RVA: 0x001C7BC0 File Offset: 0x001C5DC0
		public override void OnAxisValuesChanged()
		{
			base.OnAxisValuesChanged();
			this.Invalidate();
		}

		// Token: 0x060076A5 RID: 30373 RVA: 0x001C7BCE File Offset: 0x001C5DCE
		public override void OnLabelSettingsSet()
		{
			base.OnLabelSettingsSet();
			this.Invalidate();
		}

		// Token: 0x060076A6 RID: 30374 RVA: 0x0045A848 File Offset: 0x00458A48
		public GClass1665 interpolateInRect(Rect rect, GStruct159 point)
		{
			double x = (double)rect.x + (double)rect.width * point.x;
			double y = (double)rect.y + (double)rect.height * point.y;
			return new GClass1665(x, y, point.z, 0.0);
		}

		// Token: 0x060076A7 RID: 30375 RVA: 0x001C7BDC File Offset: 0x001C5DDC
		public GClass1665 TransformPoint(Rect viewRect, Vector3 point, GStruct158 min, GStruct158 range)
		{
			return this.interpolateInRect(viewRect, new GStruct159(((double)point.x - min.x) / range.x, ((double)point.y - min.y) / range.y));
		}

		// Token: 0x060076A8 RID: 30376 RVA: 0x001C7C16 File Offset: 0x001C5E16
		public override void Update()
		{
			base.Update();
			((IInternalGraphData)this.Data).Update();
		}

		// Token: 0x060076A9 RID: 30377 RVA: 0x0045A89C File Offset: 0x00458A9C
		public void method_4(GStruct159 point, ref double minX, ref double minY, ref double maxX, ref double maxY)
		{
			minX = Math.Min(minX, point.x);
			maxX = Math.Max(maxX, point.x);
			minY = Math.Min(minY, point.y);
			maxY = Math.Max(maxY, point.y);
		}

		// Token: 0x060076AA RID: 30378 RVA: 0x0045A8EC File Offset: 0x00458AEC
		public Rect method_5(Rect completeRect, Rect lineRect)
		{
			if (completeRect.width < 0.0001f || completeRect.height < 0.0001f)
			{
				return default(Rect);
			}
			if (!float.IsInfinity(lineRect.xMax) && !float.IsInfinity(lineRect.xMin) && !float.IsInfinity(lineRect.yMin) && !float.IsInfinity(lineRect.yMax))
			{
				float x = (lineRect.xMin - completeRect.xMin) / completeRect.width;
				float y = (lineRect.yMin - completeRect.yMin) / completeRect.height;
				float width = lineRect.width / completeRect.width;
				float height = lineRect.height / completeRect.height;
				return new Rect(x, y, width, height);
			}
			return default(Rect);
		}

		// Token: 0x060076AB RID: 30379 RVA: 0x0045A9C4 File Offset: 0x00458BC4
		public int ClipPoints(IList<GStruct159> points, List<GClass1665> res, out Rect uv)
		{
			double num = ((IInternalGraphData)this.Data).GetMinValue(0, false);
			double num2 = ((IInternalGraphData)this.Data).GetMinValue(1, false);
			double num3 = ((IInternalGraphData)this.Data).GetMaxValue(0, false);
			double num4 = ((IInternalGraphData)this.Data).GetMaxValue(1, false);
			double num5 = this.GetScrollOffset(0) + num;
			double num6 = this.GetScrollOffset(1) + num2;
			double num7 = num3 - num;
			double num8 = num4 - num2;
			double num9 = num5 + num7;
			bool flag = false;
			bool flag2 = false;
			double minValue = double.MinValue;
			double maxValue = double.MaxValue;
			double minValue2 = double.MinValue;
			double maxValue2 = double.MaxValue;
			num = double.MaxValue;
			num2 = double.MaxValue;
			num3 = double.MinValue;
			num4 = double.MinValue;
			int result = 0;
			for (int i = 0; i < points.Count; i++)
			{
				bool flag3 = flag;
				bool flag4 = flag2;
				flag = false;
				flag2 = false;
				GStruct159 gstruct = points[i];
				this.method_4(points[i], ref num, ref num2, ref num3, ref num4);
				if (gstruct.x >= num5 && gstruct.x <= num9)
				{
					flag2 = true;
					if (flag3)
					{
						result = i - 1;
						this.method_4(points[i - 1], ref maxValue, ref maxValue2, ref minValue, ref minValue2);
						res.Add(points[i - 1].ToDoubleVector4());
					}
					this.method_4(gstruct, ref maxValue, ref maxValue2, ref minValue, ref minValue2);
					res.Add(gstruct.ToDoubleVector4());
				}
				else
				{
					flag = true;
					if (flag4)
					{
						res.Add(gstruct.ToDoubleVector4());
					}
					if (flag3 && gstruct.x > num9 && points[i - 1].x < num5)
					{
						this.method_4(points[i - 1], ref maxValue, ref maxValue2, ref minValue, ref minValue2);
						this.method_4(gstruct, ref maxValue, ref maxValue2, ref minValue, ref minValue2);
						res.Add(points[i - 1].ToDoubleVector4());
						res.Add(gstruct.ToDoubleVector4());
					}
				}
			}
			for (int j = 0; j < res.Count; j++)
			{
				GClass1665 gclass = res[j];
				gclass.w = gclass.z;
				gclass.z = 0.0;
				res[j] = gclass;
			}
			uv = this.method_5(new Rect((float)num, (float)num2, (float)(num3 - num), (float)(num4 - num2)), new Rect((float)maxValue, (float)num6, (float)(minValue - maxValue), (float)num8));
			return result;
		}

		// Token: 0x060076AC RID: 30380 RVA: 0x0045AC4C File Offset: 0x00458E4C
		public void TransformPoints(IList<GStruct159> points, Rect viewRect, GStruct159 min, GStruct159 max)
		{
			GStruct159 gstruct = max - min;
			if (gstruct.x > 9.999999747378752E-05 && gstruct.y >= 9.999999747378752E-05)
			{
				double num = Math.Min((double)viewRect.width / gstruct.x, (double)viewRect.height / gstruct.y);
				for (int i = 0; i < points.Count; i++)
				{
					GStruct159 gstruct2 = points[i];
					GClass1665 gclass = this.interpolateInRect(viewRect, new GStruct159((gstruct2.x - min.x) / gstruct.x, (gstruct2.y - min.y) / gstruct.y));
					gclass.z = gstruct2.z * num;
					points[i] = gclass.ToDoubleVector3();
				}
				return;
			}
		}

		// Token: 0x060076AD RID: 30381 RVA: 0x0045AD1C File Offset: 0x00458F1C
		public void TransformPoints(IList<GClass1665> points, List<Vector4> output, Rect viewRect, GStruct159 min, GStruct159 max)
		{
			output.Clear();
			GStruct159 gstruct = max - min;
			if (gstruct.x > 9.999999747378752E-05 && gstruct.y >= 9.999999747378752E-05)
			{
				double num = Math.Min((double)viewRect.width / gstruct.x, (double)viewRect.height / gstruct.y);
				for (int i = 0; i < points.Count; i++)
				{
					GClass1665 gclass = points[i];
					GClass1665 gclass2 = this.interpolateInRect(viewRect, new GStruct159((gclass.x - min.x) / gstruct.x, (gclass.y - min.y) / gstruct.y));
					gclass2.z = 0.0;
					gclass2.w = gclass.w * num;
					output.Add(gclass2.ToVector4());
				}
				return;
			}
		}

		// Token: 0x060076AE RID: 30382 RVA: 0x001C7C29 File Offset: 0x001C5E29
		public override void ValidateProperties()
		{
			base.ValidateProperties();
			if (this.heightRatio < 0f)
			{
				this.heightRatio = 0f;
			}
			if (this.widthRatio < 0f)
			{
				this.widthRatio = 0f;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x060076AF RID: 30383 RVA: 0x001C7C61 File Offset: 0x001C5E61
		public override bool SupportsCategoryLabels
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x060076B0 RID: 30384 RVA: 0x001C7C64 File Offset: 0x001C5E64
		public override bool SupportsGroupLables
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x060076B1 RID: 30385 RVA: 0x001C7C67 File Offset: 0x001C5E67
		public override bool SupportsItemLabels
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x060076B2 RID: 30386 RVA: 0x001C7C6A File Offset: 0x001C5E6A
		public override float TotalHeightLink
		{
			get
			{
				return this.heightRatio;
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x060076B3 RID: 30387 RVA: 0x001C7C72 File Offset: 0x001C5E72
		public override float TotalWidthLink
		{
			get
			{
				return this.widthRatio;
			}
		}

		// Token: 0x060076B4 RID: 30388 RVA: 0x001C7C7A File Offset: 0x001C5E7A
		public virtual void GenerateRealtime()
		{
			base.GenerateAxis(false);
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x060076B5 RID: 30389 RVA: 0x001C7C83 File Offset: 0x001C5E83
		public override float TotalDepthLink
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x060076B6 RID: 30390 RVA: 0x001C7C8A File Offset: 0x001C5E8A
		public override bool HasValues(AxisBase axis)
		{
			return true;
		}

		// Token: 0x060076B7 RID: 30391 RVA: 0x0045AE04 File Offset: 0x00459004
		public override double MaxValue(AxisBase axis)
		{
			if (axis == null)
			{
				return 0.0;
			}
			if (axis == this.mHorizontalAxis)
			{
				return ((IInternalGraphData)this.Data).GetMaxValue(0, false);
			}
			if (axis == this.mVerticalAxis)
			{
				return ((IInternalGraphData)this.Data).GetMaxValue(1, false);
			}
			return 0.0;
		}

		// Token: 0x060076B8 RID: 30392 RVA: 0x0045AE68 File Offset: 0x00459068
		public override double MinValue(AxisBase axis)
		{
			if (axis == null)
			{
				return 0.0;
			}
			if (axis == this.mHorizontalAxis)
			{
				return ((IInternalGraphData)this.Data).GetMinValue(0, false);
			}
			if (axis == this.mVerticalAxis)
			{
				return ((IInternalGraphData)this.Data).GetMinValue(1, false);
			}
			return 0.0;
		}

		// Token: 0x060076B9 RID: 30393 RVA: 0x001C7C8D File Offset: 0x001C5E8D
		public void OnBeforeSerialize()
		{
			if (this.Data != null)
			{
				((IInternalGraphData)this.Data).OnBeforeSerialize();
			}
		}

		// Token: 0x060076BA RID: 30394 RVA: 0x001C7CA2 File Offset: 0x001C5EA2
		public void OnAfterDeserialize()
		{
			if (this.Data != null)
			{
				((IInternalGraphData)this.Data).OnAfterDeserialize();
			}
		}

		// Token: 0x060076BB RID: 30395 RVA: 0x0045AECC File Offset: 0x004590CC
		public override void OnItemHoverted(object userData)
		{
			base.OnItemHoverted(userData);
			GraphChartBase.GClass1667 arg = userData as GraphChartBase.GClass1667;
			if (this.PointHovered != null)
			{
				this.PointHovered.Invoke(arg);
			}
		}

		// Token: 0x060076BC RID: 30396 RVA: 0x001C7CB7 File Offset: 0x001C5EB7
		public string StringFromAxisFormat(double val, AxisBase axis)
		{
			if (axis == null)
			{
				return ChartAdvancedSettings.Instance.FormatFractionDigits(2, val);
			}
			return this.StringFromAxisFormat(val, axis, axis.MainDivisions.FractionDigits);
		}

		// Token: 0x060076BD RID: 30397 RVA: 0x0045AEFC File Offset: 0x004590FC
		public string StringFromAxisFormat(double val, AxisBase axis, int fractionDigits)
		{
			if (axis == null)
			{
				return ChartAdvancedSettings.Instance.FormatFractionDigits(fractionDigits, val);
			}
			string result;
			if (axis.Format == AxisFormat.Number)
			{
				result = ChartAdvancedSettings.Instance.FormatFractionDigits(fractionDigits, val);
			}
			else
			{
				DateTime dateTime = Class1072.ValueToDate(val);
				if (axis.Format == AxisFormat.DateTime)
				{
					result = Class1072.DateToDateTimeString(dateTime);
				}
				else if (axis.Format == AxisFormat.Date)
				{
					result = Class1072.DateToDateString(dateTime);
				}
				else
				{
					result = Class1072.DateToTimeString(dateTime);
				}
			}
			return result;
		}

		// Token: 0x060076BE RID: 30398 RVA: 0x0045AF70 File Offset: 0x00459170
		public override void OnItemSelected(object userData)
		{
			base.OnItemSelected(userData);
			GraphChartBase.GClass1667 arg = userData as GraphChartBase.GClass1667;
			if (this.PointClicked != null)
			{
				this.PointClicked.Invoke(arg);
			}
		}

		// Token: 0x060076BF RID: 30399 RVA: 0x0045AFA0 File Offset: 0x004591A0
		public GraphChartBase()
		{
		}

		// Token: 0x04006536 RID: 25910
		[SerializeField]
		protected float heightRatio = 300f;

		// Token: 0x04006537 RID: 25911
		[SerializeField]
		protected float widthRatio = 600f;

		// Token: 0x04006538 RID: 25912
		public GraphChartBase.GraphEvent PointClicked = new GraphChartBase.GraphEvent();

		// Token: 0x04006539 RID: 25913
		public GraphChartBase.GraphEvent PointHovered = new GraphChartBase.GraphEvent();

		// Token: 0x0400653A RID: 25914
		public UnityEvent NonHovered = new UnityEvent();

		// Token: 0x0400653B RID: 25915
		[SerializeField]
		private bool scrollable = true;

		// Token: 0x0400653C RID: 25916
		[HideInInspector]
		[SerializeField]
		private bool autoScrollHorizontally;

		// Token: 0x0400653D RID: 25917
		[HideInInspector]
		[SerializeField]
		private double horizontalScrolling;

		// Token: 0x0400653E RID: 25918
		[HideInInspector]
		[SerializeField]
		private bool autoScrollVertically;

		// Token: 0x0400653F RID: 25919
		[HideInInspector]
		[SerializeField]
		private double verticalScrolling;

		// Token: 0x04006540 RID: 25920
		[HideInInspector]
		[SerializeField]
		protected GraphData Data = new GraphData();

		// Token: 0x02002879 RID: 10361
		public class GClass1667
		{
			// Token: 0x06012051 RID: 73809 RVA: 0x0023BDC0 File Offset: 0x00239FC0
			public GClass1667(int index, Vector3 position, GStruct158 value, float magnitude, string category, string xString, string yString)
			{
				this.Position = position;
				this.Value = value;
				this.Category = category;
				this.XString = xString;
				this.YString = yString;
				this.Index = index;
				this.Magnitude = magnitude;
			}

			// Token: 0x17002EEE RID: 12014
			// (get) Token: 0x06012052 RID: 73810 RVA: 0x0023BDFD File Offset: 0x00239FFD
			// (set) Token: 0x06012053 RID: 73811 RVA: 0x0023BE05 File Offset: 0x0023A005
			public float Magnitude { get; set; }

			// Token: 0x17002EEF RID: 12015
			// (get) Token: 0x06012054 RID: 73812 RVA: 0x0023BE0E File Offset: 0x0023A00E
			// (set) Token: 0x06012055 RID: 73813 RVA: 0x0023BE16 File Offset: 0x0023A016
			public int Index { get; set; }

			// Token: 0x17002EF0 RID: 12016
			// (get) Token: 0x06012056 RID: 73814 RVA: 0x0023BE1F File Offset: 0x0023A01F
			// (set) Token: 0x06012057 RID: 73815 RVA: 0x0023BE27 File Offset: 0x0023A027
			public string XString { get; set; }

			// Token: 0x17002EF1 RID: 12017
			// (get) Token: 0x06012058 RID: 73816 RVA: 0x0023BE30 File Offset: 0x0023A030
			// (set) Token: 0x06012059 RID: 73817 RVA: 0x0023BE38 File Offset: 0x0023A038
			public string YString { get; set; }

			// Token: 0x17002EF2 RID: 12018
			// (get) Token: 0x0601205A RID: 73818 RVA: 0x0023BE41 File Offset: 0x0023A041
			// (set) Token: 0x0601205B RID: 73819 RVA: 0x0023BE49 File Offset: 0x0023A049
			public Vector3 Position { get; set; }

			// Token: 0x17002EF3 RID: 12019
			// (get) Token: 0x0601205C RID: 73820 RVA: 0x0023BE52 File Offset: 0x0023A052
			// (set) Token: 0x0601205D RID: 73821 RVA: 0x0023BE5A File Offset: 0x0023A05A
			public GStruct158 Value { get; set; }

			// Token: 0x17002EF4 RID: 12020
			// (get) Token: 0x0601205E RID: 73822 RVA: 0x0023BE63 File Offset: 0x0023A063
			// (set) Token: 0x0601205F RID: 73823 RVA: 0x0023BE6B File Offset: 0x0023A06B
			public string Category { get; set; }

			// Token: 0x0400E89A RID: 59546
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;

			// Token: 0x0400E89B RID: 59547
			[CompilerGenerated]
			[NonSerialized]
			public int Int_0;

			// Token: 0x0400E89C RID: 59548
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;

			// Token: 0x0400E89D RID: 59549
			[CompilerGenerated]
			[NonSerialized]
			public string String_1;

			// Token: 0x0400E89E RID: 59550
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_0;

			// Token: 0x0400E89F RID: 59551
			[CompilerGenerated]
			[NonSerialized]
			public GStruct158 Gstruct158_0;

			// Token: 0x0400E8A0 RID: 59552
			[CompilerGenerated]
			[NonSerialized]
			public string String_2;
		}

		// Token: 0x0200287A RID: 10362
		[Serializable]
		public class GraphEvent : UnityEvent<GraphChartBase.GClass1667>
		{
		}
	}
}
