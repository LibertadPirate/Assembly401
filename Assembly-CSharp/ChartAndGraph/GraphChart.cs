using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000EF1 RID: 3825
	public class GraphChart : GraphChartBase, GInterface162
	{
		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06007677 RID: 30327 RVA: 0x001C7A6F File Offset: 0x001C5C6F
		// (set) Token: 0x06007678 RID: 30328 RVA: 0x001C7A77 File Offset: 0x001C5C77
		public bool HorizontalPanning
		{
			get
			{
				return this.horizontalPanning;
			}
			set
			{
				this.horizontalPanning = value;
				this.Invalidate();
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06007679 RID: 30329 RVA: 0x001C7A86 File Offset: 0x001C5C86
		// (set) Token: 0x0600767A RID: 30330 RVA: 0x001C7A8E File Offset: 0x001C5C8E
		public bool VerticalPanning
		{
			get
			{
				return this.verticalPanning;
			}
			set
			{
				this.verticalPanning = value;
				this.Invalidate();
			}
		}

		// Token: 0x0600767B RID: 30331 RVA: 0x00458D90 File Offset: 0x00456F90
		public GameObject method_6(Rect viewRect)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(GClass861.Load("Chart And Graph/RectMask") as GameObject);
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			gameObject.AddComponent<ChartItem>();
			gameObject.transform.SetParent(base.transform, false);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 0f);
			component.anchorMax = new Vector2(0f, 0f);
			component.pivot = new Vector2(0f, 1f);
			component.sizeDelta = viewRect.size;
			component.anchoredPosition = new Vector2(0f, viewRect.size.y);
			this.gameObject_1 = gameObject;
			Mask component2 = this.gameObject_1.GetComponent<Mask>();
			if (component2 != null)
			{
				component2.enabled = base.Scrollable;
			}
			return this.gameObject_1;
		}

		// Token: 0x0600767C RID: 30332 RVA: 0x00458E74 File Offset: 0x00457074
		public CanvasLines method_7(GraphData.CategoryData data, GameObject rectMask)
		{
			GameObject gameObject = new GameObject("Lines", new Type[]
			{
				typeof(RectTransform)
			});
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			gameObject.AddComponent<ChartItem>();
			RectTransform component = gameObject.GetComponent<RectTransform>();
			gameObject.AddComponent<CanvasRenderer>();
			CanvasLines canvasLines = gameObject.AddComponent<CanvasLines>();
			canvasLines.maskable = true;
			component.SetParent(rectMask.transform, false);
			component.localScale = new Vector3(1f, 1f, 1f);
			component.anchorMin = new Vector2(0f, 0f);
			component.anchorMax = new Vector2(0f, 0f);
			component.anchoredPosition = Vector3.zero;
			component.localRotation = Quaternion.identity;
			return canvasLines;
		}

		// Token: 0x0600767D RID: 30333 RVA: 0x00458F38 File Offset: 0x00457138
		public override void Update()
		{
			base.Update();
			this.method_11();
			RectTransform component = base.GetComponent<RectTransform>();
			if (component != null && component.hasChanged && this.vector2_0 != component.rect.size)
			{
				this.Invalidate();
			}
		}

		// Token: 0x0600767E RID: 30334 RVA: 0x00458F8C File Offset: 0x0045718C
		public void method_8(string cat, int index, BillboardText text)
		{
			if (text.UIText != null)
			{
				text.UIText.maskable = false;
			}
			Dictionary<int, BillboardText> dictionary;
			if (!this.dictionary_0.TryGetValue(cat, out dictionary))
			{
				dictionary = new Dictionary<int, BillboardText>(GClass1664.DefaultIntComparer);
				this.dictionary_0.Add(cat, dictionary);
			}
			dictionary.Add(index, text);
		}

		// Token: 0x0600767F RID: 30335 RVA: 0x00458FE4 File Offset: 0x004571E4
		public override void ClearChart()
		{
			if (this.gameObject_1 != null)
			{
				this.gameObject_1.GetComponent<Mask>().enabled = false;
			}
			base.ClearChart();
			this.dictionary_0.Clear();
			this.hashSet_1.Clear();
			this.dictionary_1.Clear();
		}

		// Token: 0x06007680 RID: 30336 RVA: 0x001C7A9D File Offset: 0x001C5C9D
		public double method_9(double radius, double mag, double min, double max)
		{
			return (max - min) / mag * radius;
		}

		// Token: 0x06007681 RID: 30337 RVA: 0x00459038 File Offset: 0x00457238
		public override void GenerateRealtime()
		{
			if (this.bool_0)
			{
				return;
			}
			base.GenerateRealtime();
			double minValue = ((IInternalGraphData)this.Data).GetMinValue(0, false);
			double minValue2 = ((IInternalGraphData)this.Data).GetMinValue(1, false);
			double maxValue = ((IInternalGraphData)this.Data).GetMaxValue(0, false);
			double maxValue2 = ((IInternalGraphData)this.Data).GetMaxValue(1, false);
			double scrollOffset = this.GetScrollOffset(0);
			double scrollOffset2 = this.GetScrollOffset(1);
			double num = maxValue - minValue;
			double num2 = maxValue2 - minValue2;
			double x = minValue + scrollOffset + num;
			double y = minValue2 + scrollOffset2 + num2;
			GStruct159 min = new GStruct159(scrollOffset + minValue, scrollOffset2 + minValue2);
			GStruct159 max = new GStruct159(x, y);
			Rect rect = new Rect(0f, 0f, this.widthRatio, this.heightRatio);
			Transform transform = base.transform;
			if (this.gameObject_0 != null)
			{
				transform = this.gameObject_0.transform;
			}
			foreach (Dictionary<int, BillboardText> dictionary in this.dictionary_0.Values)
			{
				dictionary.Clear();
			}
			foreach (GraphData.CategoryData categoryData in ((IInternalGraphData)this.Data).Categories)
			{
				GraphChart.Class1075 @class = null;
				if (this.dictionary_1.TryGetValue(categoryData.Name, out @class))
				{
					this.list_1.Clear();
					this.list_0.Clear();
					this.list_0.AddRange(categoryData.getPoints());
					Rect uvRect;
					int num3 = base.ClipPoints(this.list_0, this.list_1, out uvRect);
					base.TransformPoints(this.list_1, this.list_2, rect, min, max);
					this.list_3.Clear();
					int num4 = num3 + this.list_1.Count;
					foreach (int num5 in @class.mCahced.Keys)
					{
						if (num5 < num3 || num5 > num4)
						{
							this.list_3.Add(num5);
						}
					}
					for (int i = 0; i < this.list_3.Count; i++)
					{
						@class.mCahced.Remove(this.list_3[i]);
					}
					if (this.list_0.Count != 0)
					{
						if (this.mItemLabels != null && this.mItemLabels.isActiveAndEnabled && @class.mItemLabels != null)
						{
							Rect rect2 = rect;
							rect2.xMin -= 1f;
							rect2.yMin -= 1f;
							rect2.xMax += 1f;
							rect2.yMax += 1f;
							Class1082 mItemLabels = @class.mItemLabels;
							mItemLabels.Clear();
							for (int j = 0; j < this.list_2.Count; j++)
							{
								if ((double)this.list_2[j].w != 0.0)
								{
									Vector3 vector = this.list_2[j] + new Vector3(this.mItemLabels.Location.Breadth, this.mItemLabels.Seperation, this.mItemLabels.Location.Depth);
									if (this.mItemLabels.Alignment == ChartLabelAlignment.Base)
									{
										vector.y -= this.list_2[j].y;
									}
									if (rect2.Contains(this.list_2[j]))
									{
										string text = null;
										int key = j + num3;
										if (!@class.mCahced.TryGetValue(key, out text))
										{
											GStruct159 gstruct = this.list_0[j + num3];
											string arg = base.StringFromAxisFormat(gstruct.x, this.mHorizontalAxis, this.mItemLabels.FractionDigits);
											string arg2 = base.StringFromAxisFormat(gstruct.y, this.mVerticalAxis, this.mItemLabels.FractionDigits);
											this.mItemLabels.TextFormat.Format(this.stringBuilder_0, string.Format("{0}:{1}", arg, arg2), categoryData.Name, "");
											text = this.stringBuilder_0.ToString();
											@class.mCahced[key] = text;
										}
										BillboardText text2 = mItemLabels.AddText(this, this.mItemLabels.TextPrefab, transform, this.mItemLabels.FontSize, this.mItemLabels.FontSharpness, text, vector.x, vector.y, vector.z, 0f, null);
										this.method_8(categoryData.Name, j + num3, text2);
									}
								}
							}
							mItemLabels.DestoryRecycled();
							if (mItemLabels.TextObjects != null)
							{
								foreach (BillboardText billboard in mItemLabels.TextObjects)
								{
									((IInternalUse)this).InternalTextController.AddText(billboard);
								}
							}
						}
						if (@class.mDots != null)
						{
							Rect r = rect;
							float num6 = (float)(categoryData.PointSize * 0.5);
							r.xMin -= num6;
							r.yMin -= num6;
							r.xMax += num6;
							r.yMax += num6;
							@class.mDots.SetViewRect(r, uvRect);
							@class.mDots.method_1(this.list_2);
							@class.mDots.refrenceIndex = num3;
						}
						if (@class.mLines != null)
						{
							float num7 = 1f;
							if (categoryData.LineTiling.EnableTiling && categoryData.LineTiling.TileFactor > 0f)
							{
								float num8 = 0f;
								for (int k = 1; k < this.list_2.Count; k++)
								{
									num8 += (this.list_2[k - 1] - this.list_2[k]).magnitude;
								}
								num7 = num8 / categoryData.LineTiling.TileFactor;
							}
							if (num7 <= 0.0001f)
							{
								num7 = 1f;
							}
							@class.mLines.Tiling = num7;
							@class.mLines.SetViewRect(rect, uvRect);
							@class.mLines.method_1(this.list_2);
							@class.mLines.refrenceIndex = num3;
						}
						if (@class.mFill != null)
						{
							@class.mFill.SetViewRect(rect, uvRect);
							@class.mFill.method_1(this.list_2);
							@class.mFill.refrenceIndex = num3;
						}
					}
				}
			}
		}

		// Token: 0x06007682 RID: 30338 RVA: 0x0045979C File Offset: 0x0045799C
		public override void InternalGenerateChart()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.InternalGenerateChart();
			this.ClearChart();
			if (this.Data == null)
			{
				return;
			}
			base.GenerateAxis(true);
			double minValue = ((IInternalGraphData)this.Data).GetMinValue(0, false);
			double minValue2 = ((IInternalGraphData)this.Data).GetMinValue(1, false);
			double maxValue = ((IInternalGraphData)this.Data).GetMaxValue(0, false);
			double maxValue2 = ((IInternalGraphData)this.Data).GetMaxValue(1, false);
			double scrollOffset = this.GetScrollOffset(0);
			double scrollOffset2 = this.GetScrollOffset(1);
			double num = maxValue - minValue;
			double num2 = maxValue2 - minValue2;
			double x = minValue + scrollOffset + num;
			double y = minValue2 + scrollOffset2 + num2;
			GStruct159 min = new GStruct159(scrollOffset + minValue, scrollOffset2 + minValue2);
			GStruct159 max = new GStruct159(x, y);
			Rect rect = new Rect(0f, 0f, this.widthRatio, this.heightRatio);
			int num3 = 0;
			int num4 = ((IInternalGraphData)this.Data).TotalCategories + 1;
			bool flag = false;
			this.dictionary_0.Clear();
			this.hashSet_1.Clear();
			GameObject rectMask = this.method_6(rect);
			foreach (GraphData.CategoryData categoryData in ((IInternalGraphData)this.Data).Categories)
			{
				GraphChart.Class1077 @class = new GraphChart.Class1077();
				@class.graphChart_0 = this;
				this.list_1.Clear();
				GStruct159[] array = categoryData.getPoints().ToArray();
				Rect uvRect;
				int num5 = base.ClipPoints(array, this.list_1, out uvRect);
				base.TransformPoints(this.list_1, this.list_2, rect, min, max);
				if (array.Length == 0 && GClass1664.Boolean_0)
				{
					flag = true;
					int num6 = num4 - 1 - num3;
					float num7 = (float)num6 / (float)num4;
					float num8 = ((float)num6 + 1f) / (float)num4;
					GStruct159 gstruct = base.interpolateInRect(rect, new GStruct159(0.0, (double)num7, -1.0)).ToDoubleVector3();
					GStruct159 gstruct2 = base.interpolateInRect(rect, new GStruct159(0.5, (double)num8, -1.0)).ToDoubleVector3();
					GStruct159 gstruct3 = base.interpolateInRect(rect, new GStruct159(1.0, (double)num7, -1.0)).ToDoubleVector3();
					array = new GStruct159[]
					{
						gstruct,
						gstruct2,
						gstruct3
					};
					this.list_2.AddRange(array.Select(new Func<GStruct159, Vector4>(GraphChart.Class1076.class1076_0.method_0)));
					num3++;
				}
				List<CanvasLines.Class1065> list = new List<CanvasLines.Class1065>();
				list.Add(new CanvasLines.Class1065(this.list_2));
				GraphChart.Class1075 class2 = new GraphChart.Class1075();
				if (categoryData.FillMaterial != null)
				{
					CanvasLines canvasLines = this.method_7(categoryData, rectMask);
					canvasLines.material = categoryData.FillMaterial;
					canvasLines.refrenceIndex = num5;
					canvasLines.method_2(list);
					canvasLines.SetViewRect(rect, uvRect);
					canvasLines.MakeFillRender(rect, categoryData.StetchFill);
					class2.mFill = canvasLines;
				}
				if (categoryData.LineMaterial != null)
				{
					CanvasLines canvasLines2 = this.method_7(categoryData, rectMask);
					float num9 = 1f;
					if (categoryData.LineTiling.EnableTiling && categoryData.LineTiling.TileFactor > 0f)
					{
						float num10 = 0f;
						for (int i = 1; i < this.list_2.Count; i++)
						{
							num10 += (this.list_2[i - 1] - this.list_2[i]).magnitude;
						}
						num9 = num10 / categoryData.LineTiling.TileFactor;
					}
					if (num9 <= 0.0001f)
					{
						num9 = 1f;
					}
					canvasLines2.SetViewRect(rect, uvRect);
					canvasLines2.Thickness = (float)categoryData.LineThickness;
					canvasLines2.Tiling = num9;
					canvasLines2.refrenceIndex = num5;
					canvasLines2.material = categoryData.LineMaterial;
					canvasLines2.SetHoverPrefab(categoryData.LineHoverPrefab);
					canvasLines2.method_2(list);
					class2.mLines = canvasLines2;
				}
				CanvasLines canvasLines3 = this.method_7(categoryData, rectMask);
				class2.mDots = canvasLines3;
				canvasLines3.material = categoryData.PointMaterial;
				canvasLines3.method_2(list);
				Rect r = rect;
				float num11 = (float)categoryData.PointSize * 0.5f;
				r.xMin -= num11;
				r.yMin -= num11;
				r.xMax += num11;
				r.yMax += num11;
				canvasLines3.SetViewRect(r, uvRect);
				canvasLines3.refrenceIndex = num5;
				canvasLines3.SetHoverPrefab(categoryData.PointHoverPrefab);
				if (categoryData.PointMaterial != null)
				{
					canvasLines3.MakePointRender((float)categoryData.PointSize);
				}
				else
				{
					canvasLines3.MakePointRender(0f);
				}
				if (this.mItemLabels != null && this.mItemLabels.isActiveAndEnabled)
				{
					Class1082 class3 = new Class1082(true);
					class3.RecycleText = true;
					class2.mItemLabels = class3;
					Rect rect2 = rect;
					rect2.xMin -= 1f;
					rect2.yMin -= 1f;
					rect2.xMax += 1f;
					rect2.yMax += 1f;
					for (int j = 0; j < this.list_2.Count; j++)
					{
						if (this.list_2[j].w != 0f)
						{
							Vector2 vector = this.list_2[j];
							if (rect2.Contains(vector))
							{
								if (!flag)
								{
									vector = this.Data.GetPoint(categoryData.Name, j + num5).ToVector2();
								}
								string arg = base.StringFromAxisFormat((double)vector.x, this.mHorizontalAxis, this.mItemLabels.FractionDigits);
								string arg2 = base.StringFromAxisFormat((double)vector.y, this.mVerticalAxis, this.mItemLabels.FractionDigits);
								Vector3 vector2 = this.list_2[j] + new Vector3(this.mItemLabels.Location.Breadth, this.mItemLabels.Seperation, this.mItemLabels.Location.Depth);
								if (this.mItemLabels.Alignment == ChartLabelAlignment.Base)
								{
									vector2.y -= this.list_2[j].y;
								}
								string text = this.mItemLabels.TextFormat.Format(string.Format("{0}:{1}", arg, arg2), categoryData.Name, "");
								BillboardText billboardText = class3.AddText(this, this.mItemLabels.TextPrefab, base.transform, this.mItemLabels.FontSize, this.mItemLabels.FontSharpness, text, vector2.x, vector2.y, vector2.z, 0f, null);
								base.TextController.AddText(billboardText);
								this.method_8(categoryData.Name, j + num5, billboardText);
							}
						}
					}
				}
				@class.catName = categoryData.Name;
				canvasLines3.Hover += @class.method_0;
				canvasLines3.Click += @class.method_1;
				canvasLines3.Leave += @class.method_2;
				this.dictionary_1[@class.catName] = class2;
			}
			base.TextController.transform.SetAsLastSibling();
			this.method_15();
		}

		// Token: 0x06007683 RID: 30339 RVA: 0x00459F80 File Offset: 0x00458180
		public void method_10(Vector2 delta)
		{
			bool flag = false;
			this.bool_0 = true;
			if (this.VerticalPanning)
			{
				float num = (float)((IInternalGraphData)this.Data).GetMinValue(1, false);
				float num2 = (float)((IInternalGraphData)this.Data).GetMaxValue(1, false) - num;
				base.VerticalScrolling -= (double)(delta.y / this.heightRatio * num2);
				if (Mathf.Abs(delta.y) > 1f)
				{
					flag = true;
				}
			}
			if (this.HorizontalPanning)
			{
				float num3 = (float)((IInternalGraphData)this.Data).GetMinValue(0, false);
				float num4 = (float)((IInternalGraphData)this.Data).GetMaxValue(0, false) - num3;
				base.HorizontalScrolling -= (double)(delta.x / this.widthRatio * num4);
				if (Mathf.Abs(delta.x) > 1f)
				{
					flag = true;
				}
			}
			this.bool_0 = false;
			if (flag)
			{
				this.GenerateRealtime();
				if (this.MousePan != null)
				{
					this.MousePan.Invoke();
				}
			}
		}

		// Token: 0x06007684 RID: 30340 RVA: 0x0045A070 File Offset: 0x00458270
		public void method_11()
		{
			if (!this.verticalPanning && !this.horizontalPanning)
			{
				return;
			}
			this.graphicRaycaster_0 = base.GetComponentInParent<GraphicRaycaster>();
			if (this.graphicRaycaster_0 == null)
			{
				return;
			}
			Vector2 vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, this.graphicRaycaster_0.eventCamera, out vector);
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(base.transform as RectTransform, Input.mousePosition);
			if (Input.GetMouseButton(0) && flag && this.nullable_0 != null)
			{
				Vector2 delta = vector - this.nullable_0.Value;
				this.method_10(delta);
			}
			this.nullable_0 = new Vector2?(vector);
		}

		// Token: 0x06007685 RID: 30341 RVA: 0x0045A128 File Offset: 0x00458328
		public void method_12(string category)
		{
			foreach (BillboardText billboardText in this.hashSet_1)
			{
				if (!(billboardText == null) && !(billboardText.UIText == null))
				{
					foreach (ChartItemEffect chartItemEffect in billboardText.UIText.GetComponents<ChartItemEffect>())
					{
						if (chartItemEffect != null)
						{
							chartItemEffect.TriggerOut(false);
						}
					}
				}
			}
			this.hashSet_1.Clear();
			this.OnItemLeave(new GraphChartBase.GClass1667(0, Vector3.zero, new GStruct158(0.0, 0.0), -1f, category, "", ""));
		}

		// Token: 0x06007686 RID: 30342 RVA: 0x0045A200 File Offset: 0x00458400
		public void method_13(string category, int idx, Vector2 pos)
		{
			GStruct159 point = this.Data.GetPoint(category, idx);
			Dictionary<int, BillboardText> dictionary;
			if (!this.dictionary_0.TryGetValue(category, out dictionary))
			{
				return;
			}
			BillboardText billboardText;
			if (!dictionary.TryGetValue(idx, out billboardText))
			{
				return;
			}
			foreach (BillboardText billboardText2 in this.hashSet_1)
			{
				if (!(billboardText2 == null) && !(billboardText2.UIText == null) && !(billboardText2.UIText == billboardText.UIText))
				{
					foreach (ChartItemEffect chartItemEffect in billboardText2.UIText.GetComponents<ChartItemEffect>())
					{
						if (chartItemEffect != null)
						{
							chartItemEffect.TriggerOut(false);
						}
					}
				}
			}
			this.hashSet_1.Clear();
			Text uitext = billboardText.UIText;
			if (uitext != null)
			{
				ChartItemEvents component = uitext.GetComponent<ChartItemEvents>();
				if (component != null)
				{
					component.OnMouseDown();
					this.hashSet_1.Add(billboardText);
				}
			}
			string xString = base.StringFromAxisFormat(point.x, this.mHorizontalAxis);
			string yString = base.StringFromAxisFormat(point.y, this.mVerticalAxis);
			this.OnItemSelected(new GraphChartBase.GClass1667(idx, pos, point.ToDoubleVector2(), (float)point.z, category, xString, yString));
		}

		// Token: 0x06007687 RID: 30343 RVA: 0x0045A370 File Offset: 0x00458570
		public void method_14(string category, int idx, Vector2 pos)
		{
			GStruct159 point = this.Data.GetPoint(category, idx);
			Dictionary<int, BillboardText> dictionary;
			if (!this.dictionary_0.TryGetValue(category, out dictionary))
			{
				return;
			}
			BillboardText billboardText;
			if (!dictionary.TryGetValue(idx, out billboardText))
			{
				return;
			}
			foreach (BillboardText billboardText2 in this.hashSet_1)
			{
				if (!(billboardText2 == null) && !(billboardText2.UIText == null) && !(billboardText2.UIText == billboardText.UIText))
				{
					foreach (ChartItemEffect chartItemEffect in billboardText2.UIText.GetComponents<ChartItemEffect>())
					{
						if (chartItemEffect != null)
						{
							chartItemEffect.TriggerOut(false);
						}
					}
				}
			}
			this.hashSet_1.Clear();
			Text uitext = billboardText.UIText;
			if (uitext != null)
			{
				ChartItemEvents component = uitext.GetComponent<ChartItemEvents>();
				if (component != null)
				{
					component.OnMouseEnter();
					this.hashSet_1.Add(billboardText);
				}
			}
			string xString = base.StringFromAxisFormat(point.x, this.mHorizontalAxis);
			string yString = base.StringFromAxisFormat(point.y, this.mVerticalAxis);
			this.OnItemHoverted(new GraphChartBase.GClass1667(idx, pos, point.ToDoubleVector2(), (float)point.z, category, xString, yString));
		}

		// Token: 0x06007688 RID: 30344 RVA: 0x0045A4E0 File Offset: 0x004586E0
		public override void OnItemHoverted(object userData)
		{
			base.OnItemHoverted(userData);
			GraphChartBase.GClass1667 gclass = userData as GraphChartBase.GClass1667;
			this.hashSet_0.Add(gclass.Category);
		}

		// Token: 0x06007689 RID: 30345 RVA: 0x0045A510 File Offset: 0x00458710
		public override void OnItemSelected(object userData)
		{
			base.OnItemSelected(userData);
			GraphChartBase.GClass1667 gclass = userData as GraphChartBase.GClass1667;
			this.hashSet_0.Add(gclass.Category);
		}

		// Token: 0x0600768A RID: 30346 RVA: 0x0045A540 File Offset: 0x00458740
		public override void OnItemLeave(object userData)
		{
			GraphChartBase.GClass1667 gclass = userData as GraphChartBase.GClass1667;
			if (gclass == null)
			{
				return;
			}
			string category = gclass.Category;
			this.hashSet_0.Remove(category);
			this.hashSet_0.RemoveWhere(new Predicate<string>(this.method_16));
			if (this.hashSet_0.Count == 0 && this.NonHovered != null)
			{
				this.NonHovered.Invoke();
			}
		}

		// Token: 0x0600768B RID: 30347 RVA: 0x0045A5A4 File Offset: 0x004587A4
		public void method_15()
		{
			RectTransform component = base.GetComponent<RectTransform>();
			GameObject gameObject = new GameObject();
			this.gameObject_0 = gameObject;
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			gameObject.AddComponent<ChartItem>();
			gameObject.transform.position = base.transform.position;
			while (base.gameObject.transform.childCount > 0)
			{
				base.transform.GetChild(0).SetParent(gameObject.transform, false);
			}
			gameObject.transform.SetParent(base.transform, false);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			float val = component.rect.size.x / base.WidthRatio;
			float val2 = component.rect.size.y / base.HeightRatio;
			float num = Math.Min(val, val2);
			gameObject.transform.localScale = new Vector3(num, num, num);
			gameObject.transform.localPosition = new Vector3(-base.WidthRatio * num * 0.5f, -base.HeightRatio * num * 0.5f, 0f);
			this.vector2_0 = component.rect.size;
		}

		// Token: 0x0600768D RID: 30349 RVA: 0x001C7AA7 File Offset: 0x001C5CA7
		[CompilerGenerated]
		public bool method_16(string x)
		{
			return !this.Data.HasCategory(x);
		}

		// Token: 0x04006524 RID: 25892
		private Vector2 vector2_0 = Vector2.zero;

		// Token: 0x04006525 RID: 25893
		private HashSet<string> hashSet_0 = new HashSet<string>();

		// Token: 0x04006526 RID: 25894
		private Dictionary<string, Dictionary<int, BillboardText>> dictionary_0 = new Dictionary<string, Dictionary<int, BillboardText>>();

		// Token: 0x04006527 RID: 25895
		private HashSet<BillboardText> hashSet_1 = new HashSet<BillboardText>();

		// Token: 0x04006528 RID: 25896
		private Dictionary<string, GraphChart.Class1075> dictionary_1 = new Dictionary<string, GraphChart.Class1075>();

		// Token: 0x04006529 RID: 25897
		private List<GStruct159> list_0 = new List<GStruct159>();

		// Token: 0x0400652A RID: 25898
		private List<GClass1665> list_1 = new List<GClass1665>();

		// Token: 0x0400652B RID: 25899
		private List<Vector4> list_2 = new List<Vector4>();

		// Token: 0x0400652C RID: 25900
		private List<int> list_3 = new List<int>();

		// Token: 0x0400652D RID: 25901
		private GameObject gameObject_0;

		// Token: 0x0400652E RID: 25902
		private GameObject gameObject_1;

		// Token: 0x0400652F RID: 25903
		private Vector2? nullable_0;

		// Token: 0x04006530 RID: 25904
		private GraphicRaycaster graphicRaycaster_0;

		// Token: 0x04006531 RID: 25905
		private bool bool_0;

		// Token: 0x04006532 RID: 25906
		private StringBuilder stringBuilder_0 = new StringBuilder();

		// Token: 0x04006533 RID: 25907
		public UnityEvent MousePan;

		// Token: 0x04006534 RID: 25908
		[SerializeField]
		private bool horizontalPanning;

		// Token: 0x04006535 RID: 25909
		[SerializeField]
		private bool verticalPanning;

		// Token: 0x02002876 RID: 10358
		public class Class1075
		{
			// Token: 0x0400E891 RID: 59537
			public Class1082 mItemLabels;

			// Token: 0x0400E892 RID: 59538
			public CanvasLines mLines;

			// Token: 0x0400E893 RID: 59539
			public CanvasLines mDots;

			// Token: 0x0400E894 RID: 59540
			public CanvasLines mFill;

			// Token: 0x0400E895 RID: 59541
			public Dictionary<int, string> mCahced = new Dictionary<int, string>();
		}

		// Token: 0x02002877 RID: 10359
		[CompilerGenerated]
		[Serializable]
		public class Class1076
		{
			// Token: 0x0601204C RID: 73804 RVA: 0x0023BD6D File Offset: 0x00239F6D
			public Vector4 method_0(GStruct159 x)
			{
				return x.ToVector3();
			}

			// Token: 0x0400E896 RID: 59542
			public static readonly GraphChart.Class1076 class1076_0 = new GraphChart.Class1076();

			// Token: 0x0400E897 RID: 59543
			public static Func<GStruct159, Vector4> func_0;
		}

		// Token: 0x02002878 RID: 10360
		[CompilerGenerated]
		public class Class1077
		{
			// Token: 0x0601204E RID: 73806 RVA: 0x0023BD83 File Offset: 0x00239F83
			public void method_0(int idx, Vector2 pos)
			{
				this.graphChart_0.method_14(this.catName, idx, pos);
			}

			// Token: 0x0601204F RID: 73807 RVA: 0x0023BD98 File Offset: 0x00239F98
			public void method_1(int idx, Vector2 pos)
			{
				this.graphChart_0.method_13(this.catName, idx, pos);
			}

			// Token: 0x06012050 RID: 73808 RVA: 0x0023BDAD File Offset: 0x00239FAD
			public void method_2()
			{
				this.graphChart_0.method_12(this.catName);
			}

			// Token: 0x0400E898 RID: 59544
			public string catName;

			// Token: 0x0400E899 RID: 59545
			public GraphChart graphChart_0;
		}
	}
}
