using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000EF4 RID: 3828
	public class WorldSpaceGraphChart : GraphChartBase
	{
		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x0600770B RID: 30475 RVA: 0x001C809C File Offset: 0x001C629C
		// (set) Token: 0x0600770C RID: 30476 RVA: 0x001C80A4 File Offset: 0x001C62A4
		public Camera TextCamera
		{
			get
			{
				return this._textCamera;
			}
			set
			{
				this._textCamera = value;
				this.OnPropertyUpdated();
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x0600770D RID: 30477 RVA: 0x001C80B3 File Offset: 0x001C62B3
		public override Camera TextCameraLink
		{
			get
			{
				return this.TextCamera;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x0600770E RID: 30478 RVA: 0x001C80BB File Offset: 0x001C62BB
		// (set) Token: 0x0600770F RID: 30479 RVA: 0x001C80C3 File Offset: 0x001C62C3
		public float TextIdleDistance
		{
			get
			{
				return this._textIdleDistance;
			}
			set
			{
				this._textIdleDistance = value;
				this.OnPropertyUpdated();
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06007710 RID: 30480 RVA: 0x001C80D2 File Offset: 0x001C62D2
		public override float TextIdleDistanceLink
		{
			get
			{
				return this.TextIdleDistance;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06007711 RID: 30481 RVA: 0x001C80DA File Offset: 0x001C62DA
		public override float TotalDepthLink
		{
			get
			{
				return this.float_0;
			}
		}

		// Token: 0x06007712 RID: 30482 RVA: 0x001C80E2 File Offset: 0x001C62E2
		public override void OnPropertyUpdated()
		{
			base.OnPropertyUpdated();
			this.Invalidate();
		}

		// Token: 0x06007713 RID: 30483 RVA: 0x0045C8EC File Offset: 0x0045AAEC
		public GameObject method_6(GraphData.CategoryData data)
		{
			GameObject dotPrefab = data.DotPrefab;
			if (dotPrefab == null)
			{
				if (this.gameObject_0 == null)
				{
					this.gameObject_0 = (GameObject)GClass861.Load("Chart And Graph/SelectHandle");
				}
				dotPrefab = this.gameObject_0;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(dotPrefab);
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			if (gameObject.GetComponent<ChartItem>() == null)
			{
				gameObject.AddComponent<ChartItem>();
			}
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			return gameObject;
		}

		// Token: 0x06007714 RID: 30484 RVA: 0x0045C9AC File Offset: 0x0045ABAC
		public FillPathGenerator method_7(GraphData.CategoryData data)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(data.FillPrefab.gameObject);
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			FillPathGenerator component = gameObject.GetComponent<FillPathGenerator>();
			if (gameObject.GetComponent<ChartItem>() == null)
			{
				gameObject.AddComponent<ChartItem>();
			}
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			return component;
		}

		// Token: 0x06007715 RID: 30485 RVA: 0x0045CA44 File Offset: 0x0045AC44
		public PathGenerator method_8(GraphData.CategoryData data)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(data.LinePrefab.gameObject);
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			PathGenerator component = gameObject.GetComponent<PathGenerator>();
			if (gameObject.GetComponent<ChartItem>() == null)
			{
				gameObject.AddComponent<ChartItem>();
			}
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			return component;
		}

		// Token: 0x06007716 RID: 30486 RVA: 0x0045CADC File Offset: 0x0045ACDC
		public override void OnNonHoverted()
		{
			base.OnNonHoverted();
			foreach (BillboardText billboardText in this.hashSet_0)
			{
				if (!(billboardText.UIText == null))
				{
					ChartItemEffect[] components = billboardText.UIText.GetComponents<ChartItemEffect>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].TriggerOut(false);
					}
				}
			}
			this.hashSet_0.Clear();
			if (this.NonHovered != null)
			{
				this.NonHovered.Invoke();
			}
		}

		// Token: 0x06007717 RID: 30487 RVA: 0x0045CB80 File Offset: 0x0045AD80
		public override void OnItemHoverted(object userData)
		{
			base.OnItemHoverted(userData);
			GraphChartBase.GClass1667 gclass = userData as GraphChartBase.GClass1667;
			if (gclass == null)
			{
				return;
			}
			foreach (BillboardText billboardText in this.hashSet_0)
			{
				if (!(billboardText.UIText == null))
				{
					ChartItemEffect[] components = billboardText.UIText.GetComponents<ChartItemEffect>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].TriggerOut(false);
					}
				}
			}
			this.hashSet_0.Clear();
			List<BillboardText> list;
			if (this.dictionary_0.TryGetValue(gclass.Category, out list) && gclass.Index < list.Count)
			{
				BillboardText billboardText2 = list[gclass.Index];
				this.hashSet_0.Add(billboardText2);
				Text uitext = billboardText2.UIText;
				if (uitext != null)
				{
					ChartItemEffect[] components = uitext.GetComponents<ChartItemEffect>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].TriggerIn(false);
					}
				}
			}
		}

		// Token: 0x06007718 RID: 30488 RVA: 0x0045CC9C File Offset: 0x0045AE9C
		public void method_9(string cat, BillboardText text)
		{
			List<BillboardText> list;
			if (!this.dictionary_0.TryGetValue(cat, out list))
			{
				list = new List<BillboardText>();
				this.dictionary_0.Add(cat, list);
			}
			list.Add(text);
		}

		// Token: 0x06007719 RID: 30489 RVA: 0x001C80F0 File Offset: 0x001C62F0
		public override void ClearChart()
		{
			base.ClearChart();
			this.dictionary_0.Clear();
			this.hashSet_0.Clear();
		}

		// Token: 0x0600771A RID: 30490 RVA: 0x001C810E File Offset: 0x001C630E
		public override void GenerateRealtime()
		{
			base.GenerateRealtime();
			Debug.Log("realtime graph updates are not yet supported for 3d graphs");
		}

		// Token: 0x0600771B RID: 30491 RVA: 0x0045CCD4 File Offset: 0x0045AED4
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
			double x = (double)((float)((IInternalGraphData)this.Data).GetMinValue(0, false));
			double y = (double)((float)((IInternalGraphData)this.Data).GetMinValue(1, false));
			double x2 = (double)((float)((IInternalGraphData)this.Data).GetMaxValue(0, false));
			double y2 = (double)((float)((IInternalGraphData)this.Data).GetMaxValue(1, false));
			GStruct159 min = new GStruct159(x, y);
			GStruct159 max = new GStruct159(x2, y2);
			Rect rect = new Rect(0f, 0f, this.widthRatio, this.heightRatio);
			int num = 0;
			int num2 = ((IInternalGraphData)this.Data).TotalCategories + 1;
			double num3 = 0.0;
			double num4 = 0.0;
			bool flag = false;
			this.dictionary_0.Clear();
			this.hashSet_0.Clear();
			foreach (GraphData.CategoryData categoryData in ((IInternalGraphData)this.Data).Categories)
			{
				num4 = Math.Max(categoryData.LineThickness, num4);
				GStruct159[] array = categoryData.getPoints().ToArray();
				base.TransformPoints(array, rect, min, max);
				if (array.Length == 0 && GClass1664.Boolean_0)
				{
					flag = true;
					int num5 = num2 - 1 - num;
					float num6 = (float)num5 / (float)num2;
					float num7 = ((float)num5 + 1f) / (float)num2;
					GStruct159 gstruct = base.interpolateInRect(rect, new GStruct159(0.0, (double)num6, -1.0)).ToDoubleVector3();
					GStruct159 gstruct2 = base.interpolateInRect(rect, new GStruct159(0.5, (double)num7, -1.0)).ToDoubleVector3();
					GStruct159 gstruct3 = base.interpolateInRect(rect, new GStruct159(1.0, (double)num6, -1.0)).ToDoubleVector3();
					array = new GStruct159[]
					{
						gstruct,
						gstruct2,
						gstruct3
					};
					num++;
				}
				if (categoryData.Depth > 0.0)
				{
					num3 = Math.Max(num3, categoryData.Depth);
				}
				for (int i = 0; i < array.Length; i++)
				{
					GStruct159 gstruct4 = array[i];
					if (!flag)
					{
						gstruct4 = this.Data.GetPoint(categoryData.Name, i);
					}
					string text = base.StringFromAxisFormat(gstruct4.x, this.mHorizontalAxis);
					string text2 = base.StringFromAxisFormat(gstruct4.y, this.mVerticalAxis);
					GraphChartBase.GClass1667 userData = new GraphChartBase.GClass1667(i, (array[i] + new GStruct159(0.0, 0.0, categoryData.Depth)).ToVector3(), gstruct4.ToDoubleVector2(), (float)gstruct4.z, categoryData.Name, text, text2);
					GameObject gameObject = this.method_6(categoryData);
					foreach (ChartItemEvents chartItemEvents in gameObject.GetComponentsInChildren<ChartItemEvents>())
					{
						if (!(chartItemEvents == null))
						{
							ChartItemEvents chartItemEvents2 = chartItemEvents;
							((Interface6)chartItemEvents2).Parent = this;
							((Interface6)chartItemEvents2).UserData = userData;
						}
					}
					double num8 = array[i].z * categoryData.PointSize;
					if (num8 < 0.0)
					{
						num8 = categoryData.PointSize;
					}
					gameObject.transform.localScale = new GStruct159(num8, num8, num8).ToVector3();
					if (categoryData.PointMaterial != null)
					{
						Renderer component = gameObject.GetComponent<Renderer>();
						if (component != null)
						{
							component.material = categoryData.PointMaterial;
						}
						ChartMaterialController component2 = gameObject.GetComponent<ChartMaterialController>();
						if (component2 != null && component2.ChartDynamicMaterial_0 != null)
						{
							Color hover = component2.ChartDynamicMaterial_0.Hover;
							Color selected = component2.ChartDynamicMaterial_0.Selected;
							component2.ChartDynamicMaterial_0 = new ChartDynamicMaterial(categoryData.PointMaterial, hover, selected);
						}
					}
					GStruct159 gstruct5 = array[i];
					gstruct5.z = categoryData.Depth;
					gameObject.transform.localPosition = gstruct5.ToVector3();
					if (this.mItemLabels != null && this.mItemLabels.isActiveAndEnabled)
					{
						Vector3 vector = (array[i] + new GStruct159((double)this.mItemLabels.Location.Breadth, (double)this.mItemLabels.Seperation, (double)this.mItemLabels.Location.Depth + categoryData.Depth)).ToVector3();
						if (this.mItemLabels.Alignment == ChartLabelAlignment.Base)
						{
							vector.y -= (float)array[i].y;
						}
						string text3 = this.mItemLabels.TextFormat.Format(string.Format("{0}:{1}", text, text2), categoryData.Name, "");
						BillboardText billboardText = GClass1664.smethod_23(null, this.mItemLabels.TextPrefab, base.transform, text3, vector.x, vector.y, vector.z, 0f, null, this.hideHierarchy, this.mItemLabels.FontSize, this.mItemLabels.FontSharpness);
						base.TextController.AddText(billboardText);
						this.method_9(categoryData.Name, billboardText);
					}
				}
				for (int k = 0; k < array.Length; k++)
				{
					array[k].z = 0.0;
				}
				Vector3[] path = array.Select(new Func<GStruct159, Vector3>(WorldSpaceGraphChart.Class1081.class1081_0.method_0)).ToArray<Vector3>();
				if (categoryData.LinePrefab != null)
				{
					PathGenerator pathGenerator = this.method_8(categoryData);
					pathGenerator.Generator(path, (float)categoryData.LineThickness, false);
					Vector3 localPosition = pathGenerator.transform.localPosition;
					localPosition.z = (float)categoryData.Depth;
					pathGenerator.transform.localPosition = localPosition;
					if (categoryData.LineMaterial != null)
					{
						Renderer component3 = pathGenerator.GetComponent<Renderer>();
						if (component3 != null)
						{
							component3.material = categoryData.LineMaterial;
						}
						ChartMaterialController component4 = pathGenerator.GetComponent<ChartMaterialController>();
						if (component4 != null && component4.ChartDynamicMaterial_0 != null)
						{
							Color hover2 = component4.ChartDynamicMaterial_0.Hover;
							Color selected2 = component4.ChartDynamicMaterial_0.Selected;
							component4.ChartDynamicMaterial_0 = new ChartDynamicMaterial(categoryData.LineMaterial, hover2, selected2);
						}
					}
				}
				this.float_0 = (float)(num3 + num4 * 2.0);
				if (categoryData.FillPrefab != null)
				{
					FillPathGenerator fillPathGenerator = this.method_7(categoryData);
					Vector3 localPosition2 = fillPathGenerator.transform.localPosition;
					localPosition2.z = (float)categoryData.Depth;
					fillPathGenerator.transform.localPosition = localPosition2;
					if (!(categoryData.LinePrefab == null) && categoryData.LinePrefab is SmoothPathGenerator)
					{
						SmoothPathGenerator smoothPathGenerator = (SmoothPathGenerator)categoryData.LinePrefab;
						fillPathGenerator.SetLineSmoothing(true, smoothPathGenerator.JointSmoothing, smoothPathGenerator.JointSize);
					}
					else
					{
						fillPathGenerator.SetLineSmoothing(false, 0, 0f);
					}
					fillPathGenerator.SetGraphBounds(rect.yMin, rect.yMax);
					fillPathGenerator.SetStrechFill(categoryData.StetchFill);
					fillPathGenerator.Generator(path, (float)categoryData.LineThickness * 1.01f, false);
					if (categoryData.FillMaterial != null)
					{
						Renderer component5 = fillPathGenerator.GetComponent<Renderer>();
						if (component5 != null)
						{
							component5.material = categoryData.FillMaterial;
						}
						ChartMaterialController component6 = fillPathGenerator.GetComponent<ChartMaterialController>();
						if (component6 != null && component6.ChartDynamicMaterial_0 != null)
						{
							Color hover3 = component6.ChartDynamicMaterial_0.Hover;
							Color selected3 = component6.ChartDynamicMaterial_0.Selected;
							component6.ChartDynamicMaterial_0 = new ChartDynamicMaterial(categoryData.FillMaterial, hover3, selected3);
						}
					}
				}
			}
			base.GenerateAxis(true);
		}

		// Token: 0x04006552 RID: 25938
		[SerializeField]
		private float _textIdleDistance = 20f;

		// Token: 0x04006553 RID: 25939
		[SerializeField]
		[Tooltip("If this value is set all the text in the chart will be rendered to this specific camera. otherwise text is rendered to the main camera")]
		private Camera _textCamera;

		// Token: 0x04006554 RID: 25940
		private readonly Dictionary<string, List<BillboardText>> dictionary_0 = new Dictionary<string, List<BillboardText>>();

		// Token: 0x04006555 RID: 25941
		private float float_0;

		// Token: 0x04006556 RID: 25942
		private GameObject gameObject_0;

		// Token: 0x04006557 RID: 25943
		private readonly HashSet<BillboardText> hashSet_0 = new HashSet<BillboardText>();

		// Token: 0x02002881 RID: 10369
		[CompilerGenerated]
		[Serializable]
		public class Class1081
		{
			// Token: 0x0601206E RID: 73838 RVA: 0x0023BF18 File Offset: 0x0023A118
			public Vector3 method_0(GStruct159 x)
			{
				return x.ToVector3();
			}

			// Token: 0x0400E8D8 RID: 59608
			public static readonly WorldSpaceGraphChart.Class1081 class1081_0 = new WorldSpaceGraphChart.Class1081();

			// Token: 0x0400E8D9 RID: 59609
			public static Func<GStruct159, Vector3> func_0;
		}
	}
}
