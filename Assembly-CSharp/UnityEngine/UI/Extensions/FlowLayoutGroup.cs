using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020009CD RID: 2509
	[AddComponentMenu("Layout/Extensions/Flow Layout Group")]
	public class FlowLayoutGroup : LayoutGroup
	{
		// Token: 0x0600522B RID: 21035 RVA: 0x003D33A8 File Offset: 0x003D15A8
		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			float totalMin = this.GetGreatestMinimumChildWidth() + (float)base.padding.left + (float)base.padding.right;
			base.SetLayoutInputForAxis(totalMin, -1f, -1f, 0);
		}

		// Token: 0x0600522C RID: 21036 RVA: 0x003D33F0 File Offset: 0x003D15F0
		public override void SetLayoutHorizontal()
		{
			this.SetLayout(base.rectTransform.rect.width, 0, false);
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x003D341C File Offset: 0x003D161C
		public override void SetLayoutVertical()
		{
			this.SetLayout(base.rectTransform.rect.width, 1, false);
		}

		// Token: 0x0600522E RID: 21038 RVA: 0x003D3448 File Offset: 0x003D1648
		public override void CalculateLayoutInputVertical()
		{
			this.float_0 = this.SetLayout(base.rectTransform.rect.width, 1, true);
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x0600522F RID: 21039 RVA: 0x001AECDD File Offset: 0x001ACEDD
		public bool IsCenterAlign
		{
			get
			{
				return base.childAlignment == TextAnchor.LowerCenter || base.childAlignment == TextAnchor.MiddleCenter || base.childAlignment == TextAnchor.UpperCenter;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06005230 RID: 21040 RVA: 0x001AECFC File Offset: 0x001ACEFC
		public bool IsRightAlign
		{
			get
			{
				return base.childAlignment == TextAnchor.LowerRight || base.childAlignment == TextAnchor.MiddleRight || base.childAlignment == TextAnchor.UpperRight;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06005231 RID: 21041 RVA: 0x001AED1B File Offset: 0x001ACF1B
		public bool IsMiddleAlign
		{
			get
			{
				return base.childAlignment == TextAnchor.MiddleLeft || base.childAlignment == TextAnchor.MiddleRight || base.childAlignment == TextAnchor.MiddleCenter;
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06005232 RID: 21042 RVA: 0x001AED3A File Offset: 0x001ACF3A
		public bool IsLowerAlign
		{
			get
			{
				return base.childAlignment == TextAnchor.LowerLeft || base.childAlignment == TextAnchor.LowerRight || base.childAlignment == TextAnchor.LowerCenter;
			}
		}

		// Token: 0x06005233 RID: 21043 RVA: 0x003D3478 File Offset: 0x003D1678
		public float SetLayout(float width, int axis, bool layoutInput)
		{
			float height = base.rectTransform.rect.height;
			float num = base.rectTransform.rect.width - (float)base.padding.left - (float)base.padding.right;
			float num2 = this.IsLowerAlign ? ((float)base.padding.bottom) : ((float)base.padding.top);
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < base.rectChildren.Count; i++)
			{
				int index = this.IsLowerAlign ? (base.rectChildren.Count - 1 - i) : i;
				RectTransform rectTransform = base.rectChildren[index];
				float num5 = LayoutUtility.GetPreferredSize(rectTransform, 0);
				float preferredSize = LayoutUtility.GetPreferredSize(rectTransform, 1);
				num5 = Mathf.Min(num5, num);
				if (num3 + num5 > num)
				{
					num3 -= this.SpacingX;
					if (!layoutInput)
					{
						float yOffset = this.method_0(height, num2, num4);
						this.LayoutRow(this.ilist_0, num3, num4, num, (float)base.padding.left, yOffset, axis);
					}
					this.ilist_0.Clear();
					num2 += num4;
					num2 += this.SpacingY;
					num4 = 0f;
					num3 = 0f;
				}
				num3 += num5;
				this.ilist_0.Add(rectTransform);
				if (preferredSize > num4)
				{
					num4 = preferredSize;
				}
				if (i < base.rectChildren.Count - 1)
				{
					num3 += this.SpacingX;
				}
			}
			if (!layoutInput)
			{
				float yOffset2 = this.method_0(height, num2, num4);
				num3 -= this.SpacingX;
				this.LayoutRow(this.ilist_0, num3, num4, num - ((this.ilist_0.Count > 1) ? this.SpacingX : 0f), (float)base.padding.left, yOffset2, axis);
			}
			this.ilist_0.Clear();
			num2 += num4;
			num2 += (float)(this.IsLowerAlign ? base.padding.top : base.padding.bottom);
			if (layoutInput && axis == 1)
			{
				base.SetLayoutInputForAxis(num2, num2, -1f, axis);
			}
			return num2;
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x003D369C File Offset: 0x003D189C
		public float method_0(float groupHeight, float yOffset, float currentRowHeight)
		{
			float result;
			if (this.IsLowerAlign)
			{
				result = groupHeight - yOffset - currentRowHeight;
			}
			else if (this.IsMiddleAlign)
			{
				result = groupHeight * 0.5f - this.float_0 * 0.5f + yOffset;
			}
			else
			{
				result = yOffset;
			}
			return result;
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x003D36E0 File Offset: 0x003D18E0
		public void LayoutRow(IList<RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis)
		{
			float num = xOffset;
			if (!this.ChildForceExpandWidth && this.IsCenterAlign)
			{
				num += (maxWidth - rowWidth) * 0.5f;
			}
			else if (!this.ChildForceExpandWidth && this.IsRightAlign)
			{
				num += maxWidth - rowWidth;
			}
			float num2 = 0f;
			float num3 = 0f;
			if (this.ChildForceExpandWidth)
			{
				num2 = (maxWidth - rowWidth) / (float)this.ilist_0.Count;
			}
			else if (this.ExpandHorizontalSpacing)
			{
				num3 = (maxWidth - rowWidth) / (float)(this.ilist_0.Count - 1);
				if (this.ilist_0.Count > 1)
				{
					if (this.IsCenterAlign)
					{
						num -= num3 * 0.5f * (float)(this.ilist_0.Count - 1);
					}
					else if (this.IsRightAlign)
					{
						num -= num3 * (float)(this.ilist_0.Count - 1);
					}
				}
			}
			for (int i = 0; i < this.ilist_0.Count; i++)
			{
				int index = this.IsLowerAlign ? (this.ilist_0.Count - 1 - i) : i;
				RectTransform rect = this.ilist_0[index];
				float num4 = LayoutUtility.GetPreferredSize(rect, 0) + num2;
				float num5 = LayoutUtility.GetPreferredSize(rect, 1);
				if (this.ChildForceExpandHeight)
				{
					num5 = rowHeight;
				}
				num4 = Mathf.Min(num4, maxWidth);
				float num6 = yOffset;
				if (this.IsMiddleAlign)
				{
					num6 += (rowHeight - num5) * 0.5f;
				}
				else if (this.IsLowerAlign)
				{
					num6 += rowHeight - num5;
				}
				if (this.ExpandHorizontalSpacing && i > 0)
				{
					num += num3;
				}
				if (axis == 0)
				{
					base.SetChildAlongAxis(rect, 0, num, num4);
				}
				else
				{
					base.SetChildAlongAxis(rect, 1, num6, num5);
				}
				if (i < this.ilist_0.Count - 1)
				{
					num += num4 + this.SpacingX;
				}
			}
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x003D38A4 File Offset: 0x003D1AA4
		public float GetGreatestMinimumChildWidth()
		{
			float num = 0f;
			for (int i = 0; i < base.rectChildren.Count; i++)
			{
				num = Mathf.Max(LayoutUtility.GetMinWidth(base.rectChildren[i]), num);
			}
			return num;
		}

		// Token: 0x04004895 RID: 18581
		public float SpacingX;

		// Token: 0x04004896 RID: 18582
		public float SpacingY;

		// Token: 0x04004897 RID: 18583
		public bool ExpandHorizontalSpacing;

		// Token: 0x04004898 RID: 18584
		public bool ChildForceExpandWidth;

		// Token: 0x04004899 RID: 18585
		public bool ChildForceExpandHeight;

		// Token: 0x0400489A RID: 18586
		private float float_0;

		// Token: 0x0400489B RID: 18587
		private readonly IList<RectTransform> ilist_0 = new List<RectTransform>();
	}
}
