using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000ED8 RID: 3800
	public class CanvasLines : MaskableGraphic
	{
		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06007543 RID: 30019 RVA: 0x001C6895 File Offset: 0x001C4A95
		// (set) Token: 0x06007544 RID: 30020 RVA: 0x001C689D File Offset: 0x001C4A9D
		public float Tiling
		{
			get
			{
				return this.float_0;
			}
			set
			{
				this.float_0 = value;
			}
		}

		// Token: 0x1400017B RID: 379
		// (add) Token: 0x06007545 RID: 30021 RVA: 0x00455870 File Offset: 0x00453A70
		// (remove) Token: 0x06007546 RID: 30022 RVA: 0x004558A8 File Offset: 0x00453AA8
		public event Action<int, Vector2> Hover
		{
			[CompilerGenerated]
			add
			{
				Action<int, Vector2> action = this.action_0;
				Action<int, Vector2> action2;
				do
				{
					action2 = action;
					Action<int, Vector2> value2 = (Action<int, Vector2>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, Vector2> action = this.action_0;
				Action<int, Vector2> action2;
				do
				{
					action2 = action;
					Action<int, Vector2> value2 = (Action<int, Vector2>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400017C RID: 380
		// (add) Token: 0x06007547 RID: 30023 RVA: 0x004558E0 File Offset: 0x00453AE0
		// (remove) Token: 0x06007548 RID: 30024 RVA: 0x00455918 File Offset: 0x00453B18
		public event Action<int, Vector2> Click
		{
			[CompilerGenerated]
			add
			{
				Action<int, Vector2> action = this.action_1;
				Action<int, Vector2> action2;
				do
				{
					action2 = action;
					Action<int, Vector2> value2 = (Action<int, Vector2>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector2>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, Vector2> action = this.action_1;
				Action<int, Vector2> action2;
				do
				{
					action2 = action;
					Action<int, Vector2> value2 = (Action<int, Vector2>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector2>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400017D RID: 381
		// (add) Token: 0x06007549 RID: 30025 RVA: 0x00455950 File Offset: 0x00453B50
		// (remove) Token: 0x0600754A RID: 30026 RVA: 0x00455988 File Offset: 0x00453B88
		public event Action Leave
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600754B RID: 30027 RVA: 0x001C68A6 File Offset: 0x001C4AA6
		public void SetViewRect(Rect r, Rect uvRect)
		{
			this.nullable_0 = new Rect?(r);
			this.nullable_1 = new Rect?(uvRect);
		}

		// Token: 0x0600754C RID: 30028 RVA: 0x004559C0 File Offset: 0x00453BC0
		public ChartItemEffect LockHoverObject(int index)
		{
			int count = this.list_1.Count;
			ChartItemEffect chartItemEffect;
			if (count > 0)
			{
				chartItemEffect = this.list_1[count - 1];
				this.list_1.RemoveAt(count - 1);
			}
			else
			{
				if (this.chartItemEffect_0 == null)
				{
					return null;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.chartItemEffect_0.gameObject);
				MaskableGraphic component = gameObject.GetComponent<MaskableGraphic>();
				if (component != null)
				{
					component.maskable = false;
				}
				GClass1664.smethod_18<ChartItem>(gameObject);
				gameObject.transform.SetParent(base.transform);
				chartItemEffect = gameObject.GetComponent<ChartItemEffect>();
				chartItemEffect.Deactivate += this.method_0;
			}
			chartItemEffect.int_0 = index;
			this.list_0.Add(chartItemEffect);
			return chartItemEffect;
		}

		// Token: 0x0600754D RID: 30029 RVA: 0x001C68C0 File Offset: 0x001C4AC0
		public void method_0(ChartItemEffect obj)
		{
			this.list_0.Remove(obj);
			this.list_1.Add(obj);
		}

		// Token: 0x0600754E RID: 30030 RVA: 0x001C68DB File Offset: 0x001C4ADB
		public void SetHoverPrefab(ChartItemEffect prefab)
		{
			this.chartItemEffect_0 = prefab;
		}

		// Token: 0x0600754F RID: 30031 RVA: 0x001C68E4 File Offset: 0x001C4AE4
		public void MakePointRender(float pointSize)
		{
			this.float_1 = pointSize;
			this.bool_1 = true;
		}

		// Token: 0x06007550 RID: 30032 RVA: 0x001C68F4 File Offset: 0x001C4AF4
		public void MakeFillRender(Rect fillRect, bool stretchY)
		{
			this.rect_0 = fillRect;
			this.bool_0 = true;
			this.bool_2 = stretchY;
		}

		// Token: 0x06007552 RID: 30034 RVA: 0x00455AE0 File Offset: 0x00453CE0
		public void method_1(List<Vector4> lines)
		{
			if (this.list_2.Count == 0)
			{
				this.list_2.Add(new CanvasLines.Class1065(lines.ToArray()));
				return;
			}
			this.list_2[0].ModifiyLines(lines);
			this.float_2 = float.PositiveInfinity;
			this.float_3 = float.PositiveInfinity;
			this.float_4 = float.NegativeInfinity;
			this.float_5 = float.NegativeInfinity;
			this.sensitivityControl_0 = base.GetComponentInParent<SensitivityControl>();
			if (this.list_2 != null)
			{
				for (int i = 0; i < this.list_2.Count; i++)
				{
					CanvasLines.Class1065 @class = this.list_2[i];
					int pointCount = @class.PointCount;
					for (int j = 0; j < pointCount; j++)
					{
						Vector3 vector = @class.getPoint(j);
						this.float_2 = Mathf.Min(this.float_2, vector.x);
						this.float_3 = Mathf.Min(this.float_3, vector.y);
						this.float_4 = Mathf.Max(this.float_4, vector.x);
						this.float_5 = Mathf.Max(this.float_5, vector.y);
					}
				}
			}
			this.SetVerticesDirty();
			this.Rebuild(CanvasUpdate.PostLayout);
			this.bool_4 = true;
		}

		// Token: 0x06007553 RID: 30035 RVA: 0x00455C24 File Offset: 0x00453E24
		public void method_2(List<CanvasLines.Class1065> lines)
		{
			this.list_2 = lines;
			this.float_2 = float.PositiveInfinity;
			this.float_3 = float.PositiveInfinity;
			this.float_4 = float.NegativeInfinity;
			this.float_5 = float.NegativeInfinity;
			this.sensitivityControl_0 = base.GetComponentInParent<SensitivityControl>();
			if (this.list_2 != null)
			{
				for (int i = 0; i < this.list_2.Count; i++)
				{
					CanvasLines.Class1065 @class = this.list_2[i];
					int pointCount = @class.PointCount;
					for (int j = 0; j < pointCount; j++)
					{
						Vector3 vector = @class.getPoint(j);
						this.float_2 = Mathf.Min(this.float_2, vector.x);
						this.float_3 = Mathf.Min(this.float_3, vector.y);
						this.float_4 = Mathf.Max(this.float_4, vector.x);
						this.float_5 = Mathf.Max(this.float_5, vector.y);
					}
				}
			}
			this.SetAllDirty();
			this.bool_3 = false;
			for (int k = 0; k < this.list_0.Count; k++)
			{
				this.list_0[k].gameObject.SetActive(false);
				this.list_1.Add(this.list_0[k]);
			}
			this.list_0.Clear();
			if (this.chartItemEffect_1 != null)
			{
				this.chartItemEffect_1.gameObject.SetActive(false);
				this.list_1.Add(this.chartItemEffect_1);
				this.chartItemEffect_1 = null;
			}
			this.int_1 = -1;
			this.int_0 = -1;
			this.Rebuild(CanvasUpdate.PreRender);
		}

		// Token: 0x06007554 RID: 30036 RVA: 0x001C690B File Offset: 0x001C4B0B
		public override void UpdateMaterial()
		{
			base.UpdateMaterial();
			base.canvasRenderer.SetTexture(this.material.mainTexture);
		}

		// Token: 0x06007555 RID: 30037 RVA: 0x00455DD4 File Offset: 0x00453FD4
		public void method_3(Vector3 point, Vector3 dir, Vector3 normal, float dist, float size, float z, out Vector3 p1, out Vector3 p2)
		{
			point.z = z;
			point += dir * dist;
			normal *= size;
			p1 = point + normal;
			p2 = point - normal;
		}

		// Token: 0x06007556 RID: 30038 RVA: 0x001C6929 File Offset: 0x001C4B29
		public override void OnDestroy()
		{
			base.OnDestroy();
			GClass1664.SafeDestroy(this.material_0);
		}

		// Token: 0x06007557 RID: 30039 RVA: 0x001C693C File Offset: 0x001C4B3C
		public override void OnDisable()
		{
			base.OnDisable();
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06007558 RID: 30040 RVA: 0x001C6944 File Offset: 0x001C4B44
		// (set) Token: 0x06007559 RID: 30041 RVA: 0x00455E24 File Offset: 0x00454024
		public override Material material
		{
			get
			{
				return base.material;
			}
			set
			{
				GClass1664.SafeDestroy(this.material_0);
				if (value == null)
				{
					this.material_0 = null;
					base.material = null;
					return;
				}
				this.material_0 = new Material(value);
				this.material_0.hideFlags = HideFlags.DontSave;
				if (this.material_0.HasProperty("_ChartTiling"))
				{
					this.material_0.SetFloat(CanvasLines.int_2, this.Tiling);
				}
				base.material = this.material_0;
			}
		}

		// Token: 0x0600755A RID: 30042 RVA: 0x00455EA4 File Offset: 0x004540A4
		public void Update()
		{
			Material material = this.material;
			if (this.material_0 != null && material != null && this.material_0.HasProperty("_ChartTiling"))
			{
				if (this.material_0 != material)
				{
					this.material_0.CopyPropertiesFromMaterial(material);
				}
				this.material_0.SetFloat(CanvasLines.int_2, this.Tiling);
			}
			this.HandleMouseMove(this.bool_4);
			this.bool_4 = false;
		}

		// Token: 0x0600755B RID: 30043 RVA: 0x001C694C File Offset: 0x001C4B4C
		public IEnumerable<UIVertex> method_4()
		{
			CanvasLines.Class1067 @class = new CanvasLines.Class1067(-2);
			@class.canvasLines_0 = this;
			return @class;
		}

		// Token: 0x0600755C RID: 30044 RVA: 0x00455F24 File Offset: 0x00454124
		public Vector2 method_5(Vector2 uv)
		{
			if (this.nullable_1 == null)
			{
				return uv;
			}
			Rect value = this.nullable_1.Value;
			float x = value.x + uv.x * value.width;
			float y = value.y + uv.y * value.height;
			return new Vector2(x, y);
		}

		// Token: 0x0600755D RID: 30045 RVA: 0x001C695C File Offset: 0x001C4B5C
		public IEnumerable<UIVertex> method_6()
		{
			CanvasLines.Class1068 @class = new CanvasLines.Class1068(-2);
			@class.canvasLines_0 = this;
			return @class;
		}

		// Token: 0x0600755E RID: 30046 RVA: 0x001C696C File Offset: 0x001C4B6C
		public IEnumerable<UIVertex> method_7()
		{
			CanvasLines.Class1069 @class = new CanvasLines.Class1069(-2);
			@class.canvasLines_0 = this;
			return @class;
		}

		// Token: 0x0600755F RID: 30047 RVA: 0x00455F80 File Offset: 0x00454180
		public IEnumerable<UIVertex> method_8()
		{
			IEnumerable<UIVertex> result;
			if (this.bool_1)
			{
				result = this.method_4();
			}
			else if (this.bool_0)
			{
				result = this.method_6();
			}
			else
			{
				result = this.method_7();
			}
			return result;
		}

		// Token: 0x06007560 RID: 30048 RVA: 0x00455FB8 File Offset: 0x004541B8
		public override void OnPopulateMesh(VertexHelper vh)
		{
			base.OnPopulateMesh(vh);
			vh.Clear();
			int num = 0;
			foreach (UIVertex uivertex in this.method_8())
			{
				this.uivertex_0[num++] = uivertex;
				if (num == 4)
				{
					UIVertex uivertex2 = this.uivertex_0[2];
					this.uivertex_0[2] = this.uivertex_0[3];
					this.uivertex_0[3] = uivertex2;
					num = 0;
					vh.AddUIVertexQuad(this.uivertex_0);
				}
			}
		}

		// Token: 0x06007561 RID: 30049 RVA: 0x00456064 File Offset: 0x00454264
		public override void OnPopulateMesh(Mesh m)
		{
			if (this.gclass1670_0 == null)
			{
				this.gclass1670_0 = new GClass1670(1);
			}
			else
			{
				this.gclass1670_0.Clear();
			}
			int num = 0;
			foreach (UIVertex uivertex in this.method_8())
			{
				this.uivertex_0[num++] = uivertex;
				if (num == 4)
				{
					num = 0;
					this.gclass1670_0.AddQuad(this.uivertex_0[0], this.uivertex_0[1], this.uivertex_0[2], this.uivertex_0[3]);
				}
			}
			this.gclass1670_0.ApplyToMesh(m);
		}

		// Token: 0x06007562 RID: 30050 RVA: 0x0045612C File Offset: 0x0045432C
		public void method_9(Vector3 mouse, out int segment, out int line)
		{
			float num = float.PositiveInfinity;
			segment = -1;
			line = -1;
			if (this.list_2 == null)
			{
				return;
			}
			for (int i = 0; i < this.list_2.Count; i++)
			{
				CanvasLines.Class1065 @class = this.list_2[i];
				int lineCount = @class.LineCount;
				for (int j = 0; j < lineCount; j++)
				{
					Vector3 v;
					Vector3 v2;
					@class.GetLine(j, out v, out v2);
					float num2 = GClass1664.smethod_21(v, v2, mouse);
					if (num2 < num)
					{
						num = num2;
						segment = i;
						line = j;
					}
				}
			}
			float num3 = 10f;
			if (this.sensitivityControl_0 != null)
			{
				num3 = this.sensitivityControl_0.Sensitivity;
			}
			float num4 = this.Thickness + num3;
			if ((this.nullable_0 != null && !this.nullable_0.Value.Contains(mouse)) || num > num4 * num4)
			{
				segment = -1;
				line = -1;
			}
		}

		// Token: 0x06007563 RID: 30051 RVA: 0x001C697C File Offset: 0x001C4B7C
		public void method_10(Vector3 mouse, out int i, out int j)
		{
			if (this.bool_1)
			{
				this.method_11(mouse, out i, out j);
			}
			else
			{
				this.method_9(mouse, out i, out j);
			}
			if (j >= 0)
			{
				j += this.refrenceIndex;
			}
		}

		// Token: 0x06007564 RID: 30052 RVA: 0x0045621C File Offset: 0x0045441C
		public void method_11(Vector3 mouse, out int segment, out int point)
		{
			float num = float.PositiveInfinity;
			segment = -1;
			point = -1;
			if (this.list_2 == null)
			{
				return;
			}
			float w = this.float_1;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				CanvasLines.Class1065 @class = this.list_2[i];
				int pointCount = @class.PointCount;
				for (int j = 0; j < pointCount; j++)
				{
					Vector4 point2 = @class.getPoint(j);
					if (point2.w != 0f)
					{
						float sqrMagnitude = (mouse - point2).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							w = point2.w;
							if (w < 0f)
							{
								w = this.float_1;
							}
							num = sqrMagnitude;
							segment = i;
							point = j;
						}
					}
				}
			}
			float num2 = 10f;
			if (this.sensitivityControl_0 != null)
			{
				num2 = this.sensitivityControl_0.Sensitivity;
			}
			float num3 = w + num2;
			if ((this.nullable_0 != null && !this.nullable_0.Value.Contains(mouse)) || num > num3 * num3)
			{
				segment = -1;
				point = -1;
			}
		}

		// Token: 0x06007565 RID: 30053 RVA: 0x0045633C File Offset: 0x0045453C
		public void method_12()
		{
			if (this.list_0 == null)
			{
				return;
			}
			foreach (ChartItemEffect hover in this.list_0)
			{
				this.method_13(hover);
			}
		}

		// Token: 0x06007566 RID: 30054 RVA: 0x0045639C File Offset: 0x0045459C
		public void method_13([CanBeNull] ChartItemEffect hover)
		{
			if (hover == null)
			{
				return;
			}
			if (this.list_2 == null || this.list_2.Count == 0)
			{
				return;
			}
			int num = hover.int_0 - this.refrenceIndex;
			if (num < 0)
			{
				return;
			}
			if (this.bool_1)
			{
				if (num >= this.list_2[0].PointCount)
				{
					return;
				}
				Vector4 point = this.list_2[0].getPoint(num);
				RectTransform component = hover.GetComponent<RectTransform>();
				component.localScale = new Vector3(1f, 1f, 1f);
				component.sizeDelta = new Vector2(5f, 5f);
				component.anchoredPosition3D = new Vector3(point.x, point.y, 0f);
				return;
			}
			else
			{
				if (num >= this.list_2[0].LineCount)
				{
					return;
				}
				Vector3 vector;
				Vector3 vector2;
				this.list_2[0].GetLine(num, out vector, out vector2);
				if (this.nullable_0 != null)
				{
					Vector2 vector3 = vector;
					Vector2 vector4 = vector2;
					this.method_15(this.nullable_0.Value, ref vector3, ref vector4);
					vector = new Vector3(vector3.x, vector3.y, vector.z);
					vector2 = new Vector3(vector4.x, vector4.y, vector2.z);
				}
				Vector3 vector5 = vector2 - vector;
				float z = Mathf.Atan2(vector5.y, vector5.x) * 57.29578f;
				RectTransform component2 = hover.GetComponent<RectTransform>();
				component2.sizeDelta = new Vector2(vector5.magnitude, this.Thickness);
				component2.localScale = new Vector3(1f, 1f, 1f);
				component2.localRotation = Quaternion.Euler(0f, 0f, z);
				Vector3 vector6 = (vector + vector2) * 0.5f;
				component2.anchoredPosition3D = new Vector3(vector6.x, vector6.y, 0f);
				return;
			}
		}

		// Token: 0x06007567 RID: 30055 RVA: 0x0045659C File Offset: 0x0045479C
		public void method_14(float x1, float y1, float x2, float y2, bool xAxis, bool oposite, ref Vector2 from, ref Vector2 to)
		{
			Vector2 a = new Vector2(x1, y1);
			Vector2 a2 = new Vector2(x2, y2);
			Vector2 vector;
			if (!GClass1664.smethod_8(a, a2, from, to, out vector))
			{
				return;
			}
			if (xAxis)
			{
				if (to.y > from.y ^ oposite)
				{
					from = vector;
					return;
				}
				to = vector;
				return;
			}
			else
			{
				if (to.x > from.x ^ oposite)
				{
					from = vector;
					return;
				}
				to = vector;
				return;
			}
		}

		// Token: 0x06007568 RID: 30056 RVA: 0x00456624 File Offset: 0x00454824
		public void method_15(Rect r, ref Vector2 from, ref Vector2 to)
		{
			this.method_14(r.xMin, r.yMin, r.xMax, r.yMin, true, false, ref from, ref to);
			this.method_14(r.xMin, r.yMax, r.xMax, r.yMax, true, true, ref from, ref to);
			this.method_14(r.xMin, r.yMin, r.xMin, r.yMax, false, false, ref from, ref to);
			this.method_14(r.xMax, r.yMin, r.xMax, r.yMax, false, true, ref from, ref to);
		}

		// Token: 0x06007569 RID: 30057 RVA: 0x004566CC File Offset: 0x004548CC
		public void method_16(ChartItemEffect hover)
		{
			hover.TriggerOut(true);
			ChartMaterialController component = hover.GetComponent<ChartMaterialController>();
			if (component)
			{
				component.TriggerOff();
			}
		}

		// Token: 0x0600756A RID: 30058 RVA: 0x004566F8 File Offset: 0x004548F8
		public void method_17(ChartItemEffect hover)
		{
			hover.TriggerIn(false);
			ChartMaterialController component = hover.GetComponent<ChartMaterialController>();
			if (component)
			{
				component.TriggerOn();
			}
		}

		// Token: 0x0600756B RID: 30059 RVA: 0x00456724 File Offset: 0x00454924
		public void method_18(Vector3 mouse, bool leave)
		{
			if (this.list_2 == null)
			{
				return;
			}
			int num = this.int_0;
			int num2 = this.int_1;
			if (leave)
			{
				this.int_0 = -1;
				this.int_1 = -1;
			}
			else
			{
				this.method_10(mouse, out this.int_0, out this.int_1);
			}
			if (num != this.int_0 || num2 != this.int_1)
			{
				if (this.chartItemEffect_1 != null)
				{
					this.method_16(this.chartItemEffect_1);
					if (this.int_0 == -1 && this.int_1 == -1 && this.action_2 != null)
					{
						this.action_2();
					}
					this.chartItemEffect_1 = null;
				}
				if (this.int_0 != -1 && this.int_1 != -1)
				{
					this.chartItemEffect_1 = this.LockHoverObject(this.int_1);
					if (this.chartItemEffect_1 == null)
					{
						return;
					}
					if (this.action_0 != null)
					{
						this.action_0(this.int_1, mouse);
					}
					this.chartItemEffect_1.gameObject.SetActive(true);
					this.method_13(this.chartItemEffect_1);
					this.method_17(this.chartItemEffect_1);
				}
			}
		}

		// Token: 0x0600756C RID: 30060 RVA: 0x001C69AA File Offset: 0x001C4BAA
		public void HandleMouseMove()
		{
			this.HandleMouseMove(false);
		}

		// Token: 0x0600756D RID: 30061 RVA: 0x00456844 File Offset: 0x00454A44
		public void HandleMouseMove(bool force)
		{
			this.graphicRaycaster_0 = base.GetComponentInParent<GraphicRaycaster>();
			if (this.graphicRaycaster_0 == null)
			{
				return;
			}
			Vector2 vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, this.graphicRaycaster_0.eventCamera, out vector);
			float num = 10f;
			if (this.sensitivityControl_0 != null)
			{
				num = this.sensitivityControl_0.Sensitivity;
			}
			float num2 = Mathf.Max(this.Thickness, this.float_1) + num;
			if (Input.GetMouseButtonDown(0))
			{
				this.method_19();
			}
			if (force)
			{
				this.method_12();
			}
			if (vector.x < this.float_2 - num2 || vector.y < this.float_3 - num2 || vector.x > this.float_4 + num2 || vector.y > this.float_5 + num2)
			{
				if (this.bool_3)
				{
					this.bool_3 = false;
					this.method_18(vector, true);
				}
				return;
			}
			if (!this.bool_3)
			{
				this.bool_3 = true;
				this.vector2_0 = vector;
				this.method_18(vector, false);
				return;
			}
			if ((this.vector2_0 - vector).sqrMagnitude > 1f || force)
			{
				this.vector2_0 = vector;
				this.method_18(vector, false);
			}
		}

		// Token: 0x0600756E RID: 30062 RVA: 0x00456998 File Offset: 0x00454B98
		public void method_19()
		{
			if (this.int_0 != -1 && this.int_1 != -1 && this.action_1 != null)
			{
				this.graphicRaycaster_0 = base.GetComponentInParent<GraphicRaycaster>();
				if (this.graphicRaycaster_0 == null)
				{
					return;
				}
				Vector2 v;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, this.graphicRaycaster_0.eventCamera, out v);
				Vector3 v2 = base.transform.InverseTransformPoint(v);
				this.action_1(this.int_1, v2);
			}
		}

		// Token: 0x0400649E RID: 25758
		public float Thickness = 2f;

		// Token: 0x0400649F RID: 25759
		private float float_0 = 1f;

		// Token: 0x040064A0 RID: 25760
		private bool bool_0;

		// Token: 0x040064A1 RID: 25761
		private bool bool_1;

		// Token: 0x040064A2 RID: 25762
		private float float_1 = 5f;

		// Token: 0x040064A3 RID: 25763
		private Rect rect_0;

		// Token: 0x040064A4 RID: 25764
		private bool bool_2;

		// Token: 0x040064A5 RID: 25765
		private Material material_0;

		// Token: 0x040064A6 RID: 25766
		private SensitivityControl sensitivityControl_0;

		// Token: 0x040064A7 RID: 25767
		private ChartItemEffect chartItemEffect_0;

		// Token: 0x040064A8 RID: 25768
		private ChartItemEffect chartItemEffect_1;

		// Token: 0x040064A9 RID: 25769
		private List<ChartItemEffect> list_0 = new List<ChartItemEffect>();

		// Token: 0x040064AA RID: 25770
		private List<ChartItemEffect> list_1 = new List<ChartItemEffect>();

		// Token: 0x040064AB RID: 25771
		private List<CanvasLines.Class1065> list_2;

		// Token: 0x040064AC RID: 25772
		private bool bool_3;

		// Token: 0x040064AD RID: 25773
		private float float_2;

		// Token: 0x040064AE RID: 25774
		private float float_3;

		// Token: 0x040064AF RID: 25775
		private float float_4;

		// Token: 0x040064B0 RID: 25776
		private float float_5;

		// Token: 0x040064B1 RID: 25777
		private int int_0 = -1;

		// Token: 0x040064B2 RID: 25778
		private int int_1 = -1;

		// Token: 0x040064B3 RID: 25779
		private Vector2 vector2_0;

		// Token: 0x040064B4 RID: 25780
		private GraphicRaycaster graphicRaycaster_0;

		// Token: 0x040064B5 RID: 25781
		[CompilerGenerated]
		private Action<int, Vector2> action_0;

		// Token: 0x040064B6 RID: 25782
		[CompilerGenerated]
		private Action<int, Vector2> action_1;

		// Token: 0x040064B7 RID: 25783
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x040064B8 RID: 25784
		private Rect? nullable_0;

		// Token: 0x040064B9 RID: 25785
		private GClass1670 gclass1670_0;

		// Token: 0x040064BA RID: 25786
		private Rect? nullable_1;

		// Token: 0x040064BB RID: 25787
		private bool bool_4;

		// Token: 0x040064BC RID: 25788
		public int refrenceIndex;

		// Token: 0x040064BD RID: 25789
		private UIVertex[] uivertex_0 = new UIVertex[4];

		// Token: 0x040064BE RID: 25790
		private static readonly int int_2 = Shader.PropertyToID("_ChartTiling");

		// Token: 0x0200286D RID: 10349
		public struct Struct271
		{
			// Token: 0x06011FFC RID: 73724 RVA: 0x00679364 File Offset: 0x00677564
			public Struct271(Vector3 from, Vector3 to, float halfThickness, bool hasNext, bool hasPrev)
			{
				this = default(CanvasLines.Struct271);
				Vector3 vector = to - from;
				float num = 0f;
				if (hasNext)
				{
					num += halfThickness;
				}
				if (hasPrev)
				{
					num += halfThickness;
				}
				this.Mag = vector.magnitude - num * 2f;
				this.Degenerated = false;
				if (this.Mag <= 0f)
				{
					this.Degenerated = true;
				}
				this.Dir = vector.normalized;
				Vector3 b = halfThickness * 2f * this.Dir;
				if (hasPrev)
				{
					from += b;
				}
				if (hasNext)
				{
					to -= b;
				}
				this.From = from;
				this.To = to;
				this.Normal = new Vector3(this.Dir.y, -this.Dir.x, this.Dir.z);
				this.P1 = this.From + this.Normal * halfThickness;
				this.P2 = from - this.Normal * halfThickness;
				this.P3 = to + this.Normal * halfThickness;
				this.P4 = to - this.Normal * halfThickness;
			}

			// Token: 0x17002ED8 RID: 11992
			// (get) Token: 0x06011FFD RID: 73725 RVA: 0x0023BA17 File Offset: 0x00239C17
			// (set) Token: 0x06011FFE RID: 73726 RVA: 0x0023BA1F File Offset: 0x00239C1F
			public bool Degenerated { readonly get; set; }

			// Token: 0x17002ED9 RID: 11993
			// (get) Token: 0x06011FFF RID: 73727 RVA: 0x0023BA28 File Offset: 0x00239C28
			// (set) Token: 0x06012000 RID: 73728 RVA: 0x0023BA30 File Offset: 0x00239C30
			public Vector3 P1 { readonly get; set; }

			// Token: 0x17002EDA RID: 11994
			// (get) Token: 0x06012001 RID: 73729 RVA: 0x0023BA39 File Offset: 0x00239C39
			// (set) Token: 0x06012002 RID: 73730 RVA: 0x0023BA41 File Offset: 0x00239C41
			public Vector3 P2 { readonly get; set; }

			// Token: 0x17002EDB RID: 11995
			// (get) Token: 0x06012003 RID: 73731 RVA: 0x0023BA4A File Offset: 0x00239C4A
			// (set) Token: 0x06012004 RID: 73732 RVA: 0x0023BA52 File Offset: 0x00239C52
			public Vector3 P3 { readonly get; set; }

			// Token: 0x17002EDC RID: 11996
			// (get) Token: 0x06012005 RID: 73733 RVA: 0x0023BA5B File Offset: 0x00239C5B
			// (set) Token: 0x06012006 RID: 73734 RVA: 0x0023BA63 File Offset: 0x00239C63
			public Vector3 P4 { readonly get; set; }

			// Token: 0x17002EDD RID: 11997
			// (get) Token: 0x06012007 RID: 73735 RVA: 0x0023BA6C File Offset: 0x00239C6C
			// (set) Token: 0x06012008 RID: 73736 RVA: 0x0023BA74 File Offset: 0x00239C74
			public Vector3 From { readonly get; set; }

			// Token: 0x17002EDE RID: 11998
			// (get) Token: 0x06012009 RID: 73737 RVA: 0x0023BA7D File Offset: 0x00239C7D
			// (set) Token: 0x0601200A RID: 73738 RVA: 0x0023BA85 File Offset: 0x00239C85
			public Vector3 To { readonly get; set; }

			// Token: 0x17002EDF RID: 11999
			// (get) Token: 0x0601200B RID: 73739 RVA: 0x0023BA8E File Offset: 0x00239C8E
			// (set) Token: 0x0601200C RID: 73740 RVA: 0x0023BA96 File Offset: 0x00239C96
			public Vector3 Dir { readonly get; set; }

			// Token: 0x17002EE0 RID: 12000
			// (get) Token: 0x0601200D RID: 73741 RVA: 0x0023BA9F File Offset: 0x00239C9F
			// (set) Token: 0x0601200E RID: 73742 RVA: 0x0023BAA7 File Offset: 0x00239CA7
			public float Mag { readonly get; set; }

			// Token: 0x17002EE1 RID: 12001
			// (get) Token: 0x0601200F RID: 73743 RVA: 0x0023BAB0 File Offset: 0x00239CB0
			// (set) Token: 0x06012010 RID: 73744 RVA: 0x0023BAB8 File Offset: 0x00239CB8
			public Vector3 Normal { readonly get; set; }

			// Token: 0x0400E851 RID: 59473
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x0400E852 RID: 59474
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_0;

			// Token: 0x0400E853 RID: 59475
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_1;

			// Token: 0x0400E854 RID: 59476
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_2;

			// Token: 0x0400E855 RID: 59477
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_3;

			// Token: 0x0400E856 RID: 59478
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_4;

			// Token: 0x0400E857 RID: 59479
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_5;

			// Token: 0x0400E858 RID: 59480
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_6;

			// Token: 0x0400E859 RID: 59481
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;

			// Token: 0x0400E85A RID: 59482
			[CompilerGenerated]
			[NonSerialized]
			public Vector3 Vector3_7;
		}

		// Token: 0x0200286E RID: 10350
		public class Class1065
		{
			// Token: 0x06012011 RID: 73745 RVA: 0x006794A4 File Offset: 0x006776A4
			public Class1065(IList<Vector3> lines)
			{
				this.List_0.AddRange(lines.Select(new Func<Vector3, Vector4>(CanvasLines.Class1065.Class1066.class1066_0.method_0)));
			}

			// Token: 0x06012012 RID: 73746 RVA: 0x0023BAC1 File Offset: 0x00239CC1
			public Class1065(IList<Vector4> lines)
			{
				this.List_0.AddRange(lines);
			}

			// Token: 0x06012013 RID: 73747 RVA: 0x0023BAE0 File Offset: 0x00239CE0
			public void ModifiyLines(List<Vector4> v)
			{
				this.List_0.Clear();
				this.List_0.AddRange(v);
			}

			// Token: 0x17002EE2 RID: 12002
			// (get) Token: 0x06012014 RID: 73748 RVA: 0x0023BAF9 File Offset: 0x00239CF9
			public int PointCount
			{
				get
				{
					if (this.List_0 == null)
					{
						return 0;
					}
					return this.List_0.Count;
				}
			}

			// Token: 0x17002EE3 RID: 12003
			// (get) Token: 0x06012015 RID: 73749 RVA: 0x0023BB10 File Offset: 0x00239D10
			public int LineCount
			{
				get
				{
					if (this.List_0 == null)
					{
						return 0;
					}
					if (this.List_0.Count < 2)
					{
						return 0;
					}
					return this.List_0.Count - 1;
				}
			}

			// Token: 0x06012016 RID: 73750 RVA: 0x0023BB39 File Offset: 0x00239D39
			public Vector4 getPoint(int index)
			{
				return this.List_0[index];
			}

			// Token: 0x06012017 RID: 73751 RVA: 0x0023BB47 File Offset: 0x00239D47
			public void GetLine(int index, out Vector3 from, out Vector3 to)
			{
				from = this.List_0[index];
				to = this.List_0[index + 1];
			}

			// Token: 0x06012018 RID: 73752 RVA: 0x006794F4 File Offset: 0x006776F4
			public CanvasLines.Struct271 GetLine(int index, float halfThickness, bool hasPrev, bool hasNext)
			{
				Vector3 from = this.List_0[index];
				Vector3 to = this.List_0[index + 1];
				return new CanvasLines.Struct271(from, to, halfThickness, false, false);
			}

			// Token: 0x0400E85B RID: 59483
			[NonSerialized]
			public List<Vector4> List_0 = new List<Vector4>();

			// Token: 0x02003982 RID: 14722
			[CompilerGenerated]
			[Serializable]
			public class Class1066
			{
				// Token: 0x06015ABA RID: 88762 RVA: 0x00263EEA File Offset: 0x002620EA
				public Vector4 method_0(Vector3 x)
				{
					return new Vector4(x.x, x.y, x.z, -1f);
				}

				// Token: 0x040127C0 RID: 75712
				public static readonly CanvasLines.Class1065.Class1066 class1066_0 = new CanvasLines.Class1065.Class1066();

				// Token: 0x040127C1 RID: 75713
				public static Func<Vector3, Vector4> func_0;
			}
		}
	}
}
