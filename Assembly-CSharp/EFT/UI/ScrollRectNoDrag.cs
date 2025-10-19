using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F40 RID: 8000
	public class ScrollRectNoDrag : ScrollRect, ILayoutElement
	{
		// Token: 0x17002963 RID: 10595
		// (get) Token: 0x0600F6A8 RID: 63144 RVA: 0x0021E390 File Offset: 0x0021C590
		public override float preferredWidth
		{
			get
			{
				return this.float_0;
			}
		}

		// Token: 0x17002964 RID: 10596
		// (get) Token: 0x0600F6A9 RID: 63145 RVA: 0x0021E398 File Offset: 0x0021C598
		public override float preferredHeight
		{
			get
			{
				return this.float_1;
			}
		}

		// Token: 0x17002965 RID: 10597
		// (get) Token: 0x0600F6AA RID: 63146 RVA: 0x0021E3A0 File Offset: 0x0021C5A0
		public override int layoutPriority
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600F6AB RID: 63147 RVA: 0x005EB6BC File Offset: 0x005E98BC
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			if (this.ControlSize && !(base.content == null))
			{
				float num = LayoutUtility.GetPreferredSize(base.content, 0);
				num = ((num >= 0f) ? num : float.PositiveInfinity);
				this.float_0 = ((this.MaxWidth > 0f) ? Math.Min(num, this.MaxWidth) : num);
				return;
			}
			this.float_0 = base.preferredWidth;
		}

		// Token: 0x0600F6AC RID: 63148 RVA: 0x005EB734 File Offset: 0x005E9934
		public override void CalculateLayoutInputVertical()
		{
			base.CalculateLayoutInputVertical();
			if (this.ControlSize && !(base.content == null))
			{
				float num = LayoutUtility.GetPreferredSize(base.content, 1);
				num = ((num >= 0f) ? num : float.PositiveInfinity);
				this.float_1 = ((this.MaxHeight > 0f) ? Math.Min(num, this.MaxHeight) : num);
				return;
			}
			this.float_1 = base.preferredHeight;
		}

		// Token: 0x0600F6AD RID: 63149 RVA: 0x005EB7AC File Offset: 0x005E99AC
		public override void OnEnable()
		{
			base.OnEnable();
			if (!this.AutoZeroing)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			switch (this.Alignment)
			{
			case TextAnchor.UpperLeft:
				zero.y = 1f;
				break;
			case TextAnchor.UpperCenter:
				zero.x = 0.5f;
				zero.y = 1f;
				break;
			case TextAnchor.UpperRight:
				zero.x = 1f;
				zero.y = 1f;
				break;
			case TextAnchor.MiddleLeft:
				zero.y = 0.5f;
				break;
			case TextAnchor.MiddleCenter:
				zero.x = 0.5f;
				zero.y = 0.5f;
				break;
			case TextAnchor.MiddleRight:
				zero.x = 1f;
				zero.y = 0.5f;
				break;
			case TextAnchor.LowerCenter:
				zero.x = 0.5f;
				break;
			case TextAnchor.LowerRight:
				zero.x = 1f;
				break;
			}
			base.normalizedPosition = zero;
		}

		// Token: 0x0600F6AE RID: 63150 RVA: 0x0021E3A3 File Offset: 0x0021C5A3
		public override void OnInitializePotentialDrag([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600F6AF RID: 63151 RVA: 0x0021E3A5 File Offset: 0x0021C5A5
		public override void OnBeginDrag([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600F6B0 RID: 63152 RVA: 0x0021E3A7 File Offset: 0x0021C5A7
		public override void OnEndDrag([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600F6B1 RID: 63153 RVA: 0x0021E3A9 File Offset: 0x0021C5A9
		public override void OnDrag([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600F6B2 RID: 63154 RVA: 0x005EB8AC File Offset: 0x005E9AAC
		public override void OnScroll([NotNull] PointerEventData data)
		{
			Vector2 scrollDelta = data.scrollDelta;
			if (Math.Abs(data.scrollDelta.x) > Mathf.Epsilon && (base.horizontalScrollbar == null || !base.horizontalScrollbar.gameObject.activeInHierarchy))
			{
				scrollDelta.x = 0f;
			}
			if (Math.Abs(data.scrollDelta.y) > Mathf.Epsilon && (base.verticalScrollbar == null || !base.verticalScrollbar.gameObject.activeInHierarchy))
			{
				scrollDelta.y = 0f;
			}
			if (scrollDelta.x.ApproxEquals(0f) && scrollDelta.y.ApproxEquals(0f))
			{
				return;
			}
			data.scrollDelta = scrollDelta;
			base.OnScroll(data);
		}

		// Token: 0x0600F6B3 RID: 63155 RVA: 0x0021E3AB File Offset: 0x0021C5AB
		public override void Awake()
		{
			this.rectTransform_0 = (RectTransform)base.transform;
			this.scrollbarVisibility_0 = base.horizontalScrollbarVisibility;
			base.Awake();
		}

		// Token: 0x0600F6B4 RID: 63156 RVA: 0x005EB97C File Offset: 0x005E9B7C
		public void Update()
		{
			if (!base.horizontal || !base.vertical || base.horizontalScrollbar == null || base.verticalScrollbar == null || this.scrollbarVisibility_0 == ScrollRect.ScrollbarVisibility.Permanent)
			{
				return;
			}
			Rect rect = this.rectTransform_0.rect;
			Rect rect2 = base.content.rect;
			if ((rect.width - rect2.width).Negative() && (rect.height - rect2.height).Negative())
			{
				base.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
				return;
			}
			base.horizontalScrollbarVisibility = this.scrollbarVisibility_0;
		}

		// Token: 0x0600F6B5 RID: 63157 RVA: 0x005EBA1C File Offset: 0x005E9C1C
		public override void SetContentAnchoredPosition(Vector2 position)
		{
			if (!base.horizontal)
			{
				position.x = base.content.anchoredPosition.x;
			}
			if (!base.vertical)
			{
				position.y = base.content.anchoredPosition.y;
			}
			if (position.x.LowAccuracyApprox(base.content.anchoredPosition.x) && position.y.LowAccuracyApprox(base.content.anchoredPosition.y))
			{
				return;
			}
			base.content.anchoredPosition = position;
			base.UpdateBounds();
		}

		// Token: 0x0400BD18 RID: 48408
		[SerializeField]
		public bool ControlSize;

		// Token: 0x0400BD19 RID: 48409
		[SerializeField]
		public float MaxWidth;

		// Token: 0x0400BD1A RID: 48410
		[SerializeField]
		public float MaxHeight;

		// Token: 0x0400BD1B RID: 48411
		[SerializeField]
		public bool AutoZeroing;

		// Token: 0x0400BD1C RID: 48412
		[SerializeField]
		public TextAnchor Alignment;

		// Token: 0x0400BD1D RID: 48413
		private ScrollRect.ScrollbarVisibility scrollbarVisibility_0;

		// Token: 0x0400BD1E RID: 48414
		private float float_0;

		// Token: 0x0400BD1F RID: 48415
		private float float_1;

		// Token: 0x0400BD20 RID: 48416
		private RectTransform rectTransform_0;
	}
}
