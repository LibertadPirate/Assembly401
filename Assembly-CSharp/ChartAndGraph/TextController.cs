using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000F0A RID: 3850
	[RequireComponent(typeof(ChartItem))]
	[ExecuteInEditMode]
	public class TextController : MonoBehaviour
	{
		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060077E6 RID: 30694 RVA: 0x001C86D8 File Offset: 0x001C68D8
		public List<BillboardText> List_0
		{
			get
			{
				return this._textList;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060077E7 RID: 30695 RVA: 0x001C86E0 File Offset: 0x001C68E0
		public Canvas Canvas_0
		{
			get
			{
				this.method_1();
				return this._canvas;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060077E8 RID: 30696 RVA: 0x001C86EE File Offset: 0x001C68EE
		// (set) Token: 0x060077E9 RID: 30697 RVA: 0x0045FC94 File Offset: 0x0045DE94
		public AnyChart AnyChart_0
		{
			get
			{
				return this._privateParent;
			}
			set
			{
				this._privateParent = value;
				if (this._privateParent != null)
				{
					this.Camera = ((IInternalUse)this._privateParent).InternalTextCamera;
					this.PlaneDistance = ((IInternalUse)this._privateParent).InternalTextIdleDistance;
					this.Canvas_0.planeDistance = this.PlaneDistance;
				}
			}
		}

		// Token: 0x060077EA RID: 30698 RVA: 0x001C86F6 File Offset: 0x001C68F6
		public void Start()
		{
			this.method_1();
			Canvas.willRenderCanvases += this.method_0;
		}

		// Token: 0x060077EB RID: 30699 RVA: 0x001C870F File Offset: 0x001C690F
		public void OnDestroy()
		{
			this.DestroyAll();
			Canvas.willRenderCanvases -= this.method_0;
		}

		// Token: 0x060077EC RID: 30700 RVA: 0x001C8728 File Offset: 0x001C6928
		public void method_0()
		{
			this.ApplyTextPosition();
		}

		// Token: 0x060077ED RID: 30701 RVA: 0x0045FCEC File Offset: 0x0045DEEC
		public void method_1()
		{
			if (this._canvas == null)
			{
				this._canvas = base.GetComponentInParent<Canvas>();
				if (this._canvas == null)
				{
					this._canvas = base.gameObject.AddComponent<Canvas>();
					base.gameObject.AddComponent<CanvasScaler>();
					base.gameObject.AddComponent<GraphicRaycaster>();
					if (this.AnyChart_0 != null && this.AnyChart_0.VRSpaceText)
					{
						this._canvas.renderMode = RenderMode.WorldSpace;
					}
					else
					{
						this._canvas.renderMode = RenderMode.ScreenSpaceCamera;
					}
					this._canvas.planeDistance = this.PlaneDistance;
					this.Camera = this.method_2();
					base.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				}
			}
		}

		// Token: 0x060077EE RID: 30702 RVA: 0x0045FDB0 File Offset: 0x0045DFB0
		public void DestroyAll()
		{
			foreach (BillboardText billboardText in this._textList)
			{
				if (billboardText != null && !billboardText.Recycled)
				{
					if (billboardText.UIText != null)
					{
						GClass1664.SafeDestroy(billboardText.UIText.gameObject);
					}
					if (billboardText.RectTransformOverride != null)
					{
						GClass1664.SafeDestroy(billboardText.RectTransformOverride.gameObject);
					}
					billboardText.UIText = null;
					billboardText.RectTransformOverride = null;
					GClass1664.SafeDestroy(billboardText.gameObject);
				}
			}
			this._textList.Clear();
		}

		// Token: 0x060077EF RID: 30703 RVA: 0x0045FE70 File Offset: 0x0045E070
		public void AddText(BillboardText billboard)
		{
			if (billboard.UIText == null)
			{
				return;
			}
			this._invalidated = false;
			this._textList.Add(billboard);
			TextDirection component = billboard.Rect.GetComponent<TextDirection>();
			if (component != null)
			{
				component.SetTextController(this);
			}
			GameObject gameObject = GClass1664.smethod_1();
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			gameObject.AddComponent<Canvas>();
			gameObject.transform.SetParent(base.transform, false);
			billboard.parent = component2;
			billboard.Rect.SetParent(component2, false);
			if (this.AnyChart_0 != null)
			{
				gameObject.layer = this.AnyChart_0.gameObject.layer;
				billboard.Rect.gameObject.layer = this.AnyChart_0.gameObject.layer;
			}
			billboard.Rect.localRotation = Quaternion.identity;
			billboard.Rect.localPosition = Vector3.zero;
			billboard.Rect.localScale = new Vector3(1f, 1f, 1f);
			billboard.UIText.transform.localScale = new Vector3(billboard.Scale, billboard.Scale, 1f);
			RectTransform rect = billboard.Rect;
			if (component == null)
			{
				rect.anchorMin = Vector2.zero;
				rect.anchorMax = Vector2.zero;
			}
			billboard.parent.position = billboard.transform.position;
		}

		// Token: 0x060077F0 RID: 30704 RVA: 0x001C8730 File Offset: 0x001C6930
		public Camera method_2()
		{
			return this.method_3((this.Camera == null) ? Camera.main : this.Camera);
		}

		// Token: 0x060077F1 RID: 30705 RVA: 0x0045FFDC File Offset: 0x0045E1DC
		public Camera method_3(Camera cam)
		{
			Canvas canvas_ = this.Canvas_0;
			if (canvas_.worldCamera != cam)
			{
				canvas_.worldCamera = cam;
			}
			return cam;
		}

		// Token: 0x060077F2 RID: 30706 RVA: 0x00460008 File Offset: 0x0045E208
		public void ApplyTextPosition()
		{
			TextController.Class1083 @class = new TextController.Class1083();
			@class.textController_0 = this;
			this.Camera = this.method_2();
			if (this.AnyChart_0 != null && this.AnyChart_0.VRSpaceText)
			{
				this._canvas.transform.rotation = Quaternion.LookRotation(new Vector3(base.transform.position.x, 0f, base.transform.position.z) - new Vector3(this.Camera.transform.position.x, 0f, this.Camera.transform.position.z), Vector3.up);
				this._canvas.transform.localScale = new Vector3(this.AnyChart_0.VRSpaceScale, this.AnyChart_0.VRSpaceScale, this.AnyChart_0.VRSpaceScale);
			}
			@class.scale = 1f;
			if (this._privateParent != null && this._privateParent.KeepOrthoSize && this.Camera != null && this.Camera.orthographic && this.Camera.orthographicSize > 0.1f)
			{
				@class.scale = 5f / this.Camera.orthographicSize;
			}
			if (Mathf.Abs(-1f - @class.scale) < 0.01f)
			{
				this._invalidated = false;
			}
			this._textList.RemoveAll(new Predicate<BillboardText>(@class.method_0));
			this._invalidated = true;
		}

		// Token: 0x0400659E RID: 26014
		public Camera Camera;

		// Token: 0x0400659F RID: 26015
		public float PlaneDistance = 4f;

		// Token: 0x040065A0 RID: 26016
		private const float PreviousScale = -1f;

		// Token: 0x040065A1 RID: 26017
		private Canvas _canvas;

		// Token: 0x040065A2 RID: 26018
		private bool _invalidated;

		// Token: 0x040065A3 RID: 26019
		private AnyChart _privateParent;

		// Token: 0x040065A4 RID: 26020
		private readonly List<BillboardText> _textList = new List<BillboardText>();

		// Token: 0x02002882 RID: 10370
		[CompilerGenerated]
		public class Class1083
		{
			// Token: 0x06012070 RID: 73840 RVA: 0x0067A6E0 File Offset: 0x006788E0
			public bool method_0(BillboardText x)
			{
				if (x == null)
				{
					return true;
				}
				if (!this.textController_0._invalidated || x.transform.hasChanged || this.textController_0._canvas.transform.hasChanged)
				{
					x.Rect.transform.position = x.transform.position;
					x.UIText.transform.localScale = new Vector3(x.Scale * this.scale, x.Scale * this.scale, 1f);
					x.transform.hasChanged = false;
				}
				return false;
			}

			// Token: 0x0400E8DA RID: 59610
			public TextController textController_0;

			// Token: 0x0400E8DB RID: 59611
			public float scale;
		}
	}
}
