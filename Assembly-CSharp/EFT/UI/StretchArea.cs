using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E3E RID: 7742
	public class StretchArea : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x0600EDBB RID: 60859 RVA: 0x005C770C File Offset: 0x005C590C
		public void Init(StretchArea.EStretchAreaType areaType, RectTransform rootTransform, LayoutElement stretchableObject, Vector2 maxSize)
		{
			this.estretchAreaType_0 = areaType;
			this.vector2_0 = maxSize;
			this.rectTransform_0 = rootTransform;
			this.layoutElement_0 = stretchableObject;
			this.rectTransform_1 = (RectTransform)this.layoutElement_0.transform;
			bool flag = this.estretchAreaType_0.HasFlag(StretchArea.EStretchAreaType.Top);
			bool flag2 = this.estretchAreaType_0.HasFlag(StretchArea.EStretchAreaType.Bottom);
			bool flag3 = this.estretchAreaType_0.HasFlag(StretchArea.EStretchAreaType.Left);
			bool flag4 = this.estretchAreaType_0.HasFlag(StretchArea.EStretchAreaType.Right);
			this.bool_0 = (flag4 || flag3);
			this.bool_1 = (flag || flag2);
			this.vector2_1 = new Vector2(flag4 ? 1f : -1f, flag ? 1f : -1f);
			this.vector2_2 = this.rectTransform_0.pivot;
			this.vector2_2.x = (flag4 ? this.vector2_2.x : (1f - this.vector2_2.x));
			this.vector2_2.y = (flag ? this.vector2_2.y : (1f - this.vector2_2.y));
			this.vector2_2 = new Vector2(this.bool_0 ? this.vector2_2.x : 0f, this.bool_1 ? this.vector2_2.y : 0f);
			switch (this.estretchAreaType_0)
			{
			case StretchArea.EStretchAreaType.Top:
			case StretchArea.EStretchAreaType.Bottom:
				this.ecursorType_0 = ECursorType.StretchVertical;
				return;
			case StretchArea.EStretchAreaType.Top | StretchArea.EStretchAreaType.Bottom:
			case StretchArea.EStretchAreaType.Top | StretchArea.EStretchAreaType.Bottom | StretchArea.EStretchAreaType.Left:
				break;
			case StretchArea.EStretchAreaType.Left:
			case StretchArea.EStretchAreaType.Right:
				this.ecursorType_0 = ECursorType.StretchHorizontal;
				return;
			case StretchArea.EStretchAreaType.TopLeft:
			case StretchArea.EStretchAreaType.BottomRight:
				this.ecursorType_0 = ECursorType.StretchCorner;
				return;
			case StretchArea.EStretchAreaType.BottomLeft:
			case StretchArea.EStretchAreaType.TopRight:
				this.ecursorType_0 = ECursorType.StretchCorner2;
				break;
			default:
				return;
			}
		}

		// Token: 0x0600EDBC RID: 60860 RVA: 0x005C78E4 File Offset: 0x005C5AE4
		public void OnDrag([NotNull] PointerEventData eventData)
		{
			Vector2 zero = Vector2.zero;
			zero.x = Mathf.Clamp(eventData.position.x, 0f, (float)Screen.width);
			zero.y = Mathf.Clamp(eventData.position.y, 0f, (float)Screen.height);
			Vector3 lossyScale = this.rectTransform_1.lossyScale;
			Vector2 vector = zero - this.vector2_3;
			if (vector.magnitude.IsZero())
			{
				return;
			}
			Vector2 vector2 = new Vector2(this.bool_0 ? vector.x : 0f, this.bool_1 ? vector.y : 0f);
			Vector2 b = new Vector2(this.rectTransform_1.rect.width, this.rectTransform_1.rect.height);
			Vector2 vector3 = vector2.Divide(lossyScale) * this.vector2_1;
			float preferredWidth = Mathf.Clamp(this.layoutElement_0.preferredWidth + vector3.x, 0f, this.vector2_0.x);
			float preferredHeight = Mathf.Clamp(this.layoutElement_0.preferredHeight + vector3.y, 0f, this.vector2_0.y);
			this.layoutElement_0.preferredWidth = preferredWidth;
			this.layoutElement_0.preferredHeight = preferredHeight;
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform_1);
			Vector2 vector4 = new Vector2(this.rectTransform_1.rect.width, this.rectTransform_1.rect.height);
			vector2 = (vector4 - b) * this.vector2_1;
			if (!vector2.x.IsZero())
			{
				this.vector2_3.x = this.vector2_3.x + vector2.x * lossyScale.x;
			}
			if (!vector2.y.IsZero())
			{
				this.vector2_3.y = this.vector2_3.y + vector2.y * lossyScale.y;
			}
			this.layoutElement_0.preferredWidth = vector4.x;
			this.layoutElement_0.preferredHeight = vector4.y;
			this.rectTransform_0.anchoredPosition += vector2 * this.vector2_2;
			this.rectTransform_0.CorrectPositionResolution(default(MarginsStruct));
		}

		// Token: 0x0600EDBD RID: 60861 RVA: 0x002175F5 File Offset: 0x002157F5
		public void OnPointerDown([NotNull] PointerEventData eventData)
		{
			this.vector2_3 = eventData.position;
			this.OnForcedCursorChange.Invoke(new ECursorType?(this.ecursorType_0));
		}

		// Token: 0x0600EDBE RID: 60862 RVA: 0x005C7B48 File Offset: 0x005C5D48
		public void OnPointerUp([NotNull] PointerEventData eventData)
		{
			this.OnForcedCursorChange.Invoke(null);
		}

		// Token: 0x0600EDBF RID: 60863 RVA: 0x00217619 File Offset: 0x00215819
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.OnCursorChange.Invoke(new ECursorType?(this.ecursorType_0));
		}

		// Token: 0x0600EDC0 RID: 60864 RVA: 0x005C7B6C File Offset: 0x005C5D6C
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.OnCursorChange.Invoke(null);
		}

		// Token: 0x0400B4C8 RID: 46280
		[NonSerialized]
		public readonly OnEventClass<ECursorType?> OnCursorChange = new OnEventClass<ECursorType?>();

		// Token: 0x0400B4C9 RID: 46281
		[NonSerialized]
		public readonly OnEventClass<ECursorType?> OnForcedCursorChange = new OnEventClass<ECursorType?>();

		// Token: 0x0400B4CA RID: 46282
		private StretchArea.EStretchAreaType estretchAreaType_0;

		// Token: 0x0400B4CB RID: 46283
		private LayoutElement layoutElement_0;

		// Token: 0x0400B4CC RID: 46284
		private RectTransform rectTransform_0;

		// Token: 0x0400B4CD RID: 46285
		private RectTransform rectTransform_1;

		// Token: 0x0400B4CE RID: 46286
		private Vector2 vector2_0;

		// Token: 0x0400B4CF RID: 46287
		private ECursorType ecursorType_0;

		// Token: 0x0400B4D0 RID: 46288
		private ECursorType ecursorType_1;

		// Token: 0x0400B4D1 RID: 46289
		private bool bool_0;

		// Token: 0x0400B4D2 RID: 46290
		private bool bool_1;

		// Token: 0x0400B4D3 RID: 46291
		private Vector2 vector2_1;

		// Token: 0x0400B4D4 RID: 46292
		private Vector2 vector2_2;

		// Token: 0x0400B4D5 RID: 46293
		private Vector2 vector2_3;

		// Token: 0x020034CC RID: 13516
		[Flags]
		public enum EStretchAreaType
		{
			// Token: 0x040117B5 RID: 71605
			Top = 1,
			// Token: 0x040117B6 RID: 71606
			Bottom = 2,
			// Token: 0x040117B7 RID: 71607
			Left = 4,
			// Token: 0x040117B8 RID: 71608
			Right = 8,
			// Token: 0x040117B9 RID: 71609
			TopLeft = 5,
			// Token: 0x040117BA RID: 71610
			TopRight = 9,
			// Token: 0x040117BB RID: 71611
			BottomLeft = 6,
			// Token: 0x040117BC RID: 71612
			BottomRight = 10
		}
	}
}
