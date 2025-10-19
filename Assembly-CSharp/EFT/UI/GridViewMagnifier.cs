using System;
using System.Runtime.CompilerServices;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DDD RID: 7645
	public class GridViewMagnifier : MonoBehaviour
	{
		// Token: 0x0600EA43 RID: 59971 RVA: 0x005B91F0 File Offset: 0x005B73F0
		public void Awake()
		{
			if (!base.enabled)
			{
				return;
			}
			this.rectTransform_0 = (RectTransform)this._scrollRect.transform;
			this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.method_2));
			if (this._gridView == null)
			{
				return;
			}
			this._gridView.IsMagnified = true;
			this.layoutElement_0 = base.GetComponent<LayoutElement>();
		}

		// Token: 0x0600EA44 RID: 59972 RVA: 0x002147C0 File Offset: 0x002129C0
		public void InitGridView(GridView gridView)
		{
			if (!base.enabled)
			{
				return;
			}
			this._gridView = gridView;
			this.WaitOneFrame(new Action(this.method_3));
		}

		// Token: 0x0600EA45 RID: 59973 RVA: 0x002147E5 File Offset: 0x002129E5
		public void Update()
		{
			if (!base.enabled)
			{
				return;
			}
			this.method_1(true, false);
			this.method_0();
		}

		// Token: 0x0600EA46 RID: 59974 RVA: 0x002147FE File Offset: 0x002129FE
		public void method_0()
		{
			if (this.layoutElement_0 == null)
			{
				return;
			}
			this.layoutElement_0.minHeight = (float)(this._gridView.Grid.GridHeight * 63);
		}

		// Token: 0x0600EA47 RID: 59975 RVA: 0x005B9260 File Offset: 0x005B7460
		public void method_1(bool calculate, bool forceMagnify)
		{
			if (this.rectTransform_0 == null || this._gridView == null || this._scrollRect == null)
			{
				return;
			}
			if (calculate)
			{
				Rect rect = this.rectTransform_0.rect;
				Vector3 vector = this.rectTransform_0.TransformPoint(rect.position);
				Vector3 v = this.rectTransform_0.TransformPoint(rect.position + rect.size) - vector;
				rect = new Rect(vector, v);
				if (!forceMagnify)
				{
					Rect? rect2 = this.nullable_0;
					Rect rhs = rect;
					if (rect2 != null && (rect2 == null || rect2.GetValueOrDefault() == rhs))
					{
						return;
					}
				}
				this.nullable_0 = new Rect?(rect);
			}
			if (this.nullable_0 == null)
			{
				return;
			}
			this._gridView.MagnifyIfPossible(this.nullable_0.Value, forceMagnify).HandleExceptions();
		}

		// Token: 0x0600EA48 RID: 59976 RVA: 0x0021482E File Offset: 0x00212A2E
		public void OnDisable()
		{
			this.nullable_0 = null;
		}

		// Token: 0x0600EA4A RID: 59978 RVA: 0x00214844 File Offset: 0x00212A44
		[CompilerGenerated]
		public void method_2(Vector2 position)
		{
			if (position.Equals(this.vector2_0))
			{
				return;
			}
			this.vector2_0 = position;
			this.method_1(false, false);
		}

		// Token: 0x0600EA4B RID: 59979 RVA: 0x00214865 File Offset: 0x00212A65
		[CompilerGenerated]
		public void method_3()
		{
			this.method_1(true, true);
		}

		// Token: 0x0400B1C4 RID: 45508
		[SerializeField]
		private GridView _gridView;

		// Token: 0x0400B1C5 RID: 45509
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400B1C6 RID: 45510
		private Rect? nullable_0;

		// Token: 0x0400B1C7 RID: 45511
		private RectTransform rectTransform_0;

		// Token: 0x0400B1C8 RID: 45512
		private Vector2 vector2_0;

		// Token: 0x0400B1C9 RID: 45513
		private LayoutElement layoutElement_0;
	}
}
