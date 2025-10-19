using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x02002073 RID: 8307
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class PredefinedLayoutGroup : LayoutGroup
	{
		// Token: 0x060102AA RID: 66218 RVA: 0x00227D18 File Offset: 0x00225F18
		public override void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x060102AB RID: 66219 RVA: 0x00227D1A File Offset: 0x00225F1A
		public override void SetLayoutHorizontal()
		{
			this.method_0();
		}

		// Token: 0x060102AC RID: 66220 RVA: 0x00227D22 File Offset: 0x00225F22
		public override void SetLayoutVertical()
		{
			this.method_0();
		}

		// Token: 0x060102AD RID: 66221 RVA: 0x00617AD8 File Offset: 0x00615CD8
		public void method_0()
		{
			if (this.PositionsToCenter.Length == 0)
			{
				return;
			}
			int count = base.rectChildren.Count;
			if (count > this.PositionsToCenter.Length)
			{
				Debug.LogError(string.Format("{0}({1}) should not be more than {2}({3})", new object[]
				{
					"rectChildren",
					base.rectChildren.Count,
					"PositionsToCenter",
					this.PositionsToCenter.Length
				}));
				return;
			}
			for (int i = 0; i < count; i++)
			{
				Vector2 anchoredPosition = this.PositionsToCenter[i];
				RectTransform rectTransform = base.rectChildren[i];
				this.m_Tracker.Add(this, rectTransform, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY);
				rectTransform.anchorMin = PredefinedLayoutGroup.vector2_0;
				rectTransform.anchorMax = PredefinedLayoutGroup.vector2_0;
				rectTransform.anchoredPosition = anchoredPosition;
				if (this.UpdateSideAlignment)
				{
					this.method_1(rectTransform, anchoredPosition);
				}
			}
		}

		// Token: 0x060102AE RID: 66222 RVA: 0x00617BB4 File Offset: 0x00615DB4
		public void method_1(RectTransform child, Vector2 anchoredPosition)
		{
			PredefinedLayoutGroup.GInterface500 component = child.GetComponent<PredefinedLayoutGroup.GInterface500>();
			if (component == null)
			{
				return;
			}
			if (this.method_2(child))
			{
				return;
			}
			if (anchoredPosition.x > 0f)
			{
				component.AlignToLeft();
				return;
			}
			if (anchoredPosition.x < 0f)
			{
				component.AlignToRight();
				return;
			}
			component.AlignToCenter();
		}

		// Token: 0x060102AF RID: 66223 RVA: 0x00617C04 File Offset: 0x00615E04
		public bool method_2(RectTransform child)
		{
			PredefinedLayoutGroup.GInterface500 ginterface;
			if (!this._specialAlignment.IsNullOrEmpty<PredefinedLayoutGroup.SpecialAlignmentNode>() && child.TryGetComponent<PredefinedLayoutGroup.GInterface500>(out ginterface))
			{
				int childCount = base.rectTransform.childCount;
				int num = -1;
				int num2 = -1;
				int i = 0;
				while (i < childCount)
				{
					if (base.transform.GetChild(i).gameObject.activeSelf)
					{
						num2++;
					}
					if (base.transform.GetChild(i) != child)
					{
						i++;
					}
					else
					{
						num = num2;
						IL_73:
						if (num < 0)
						{
							return false;
						}
						foreach (PredefinedLayoutGroup.SpecialAlignmentNode specialAlignmentNode in this._specialAlignment)
						{
							if (specialAlignmentNode.ItemId == num)
							{
								switch (specialAlignmentNode.alignment)
								{
								case PredefinedLayoutGroup.EAlignment.Top:
									ginterface.AlignToTop();
									break;
								case PredefinedLayoutGroup.EAlignment.Right:
									ginterface.AlignToRight();
									break;
								case PredefinedLayoutGroup.EAlignment.Bottom:
									ginterface.AlignToBottom();
									break;
								case PredefinedLayoutGroup.EAlignment.Left:
									ginterface.AlignToLeft();
									break;
								}
								return true;
							}
						}
						return false;
					}
				}
				goto IL_73;
			}
			return false;
		}

		// Token: 0x0400C6B3 RID: 50867
		private static readonly Vector2 vector2_0 = 0.5f * Vector2.one;

		// Token: 0x0400C6B4 RID: 50868
		[SerializeField]
		private Vector2[] PositionsToCenter = Array.Empty<Vector2>();

		// Token: 0x0400C6B5 RID: 50869
		[SerializeField]
		private PredefinedLayoutGroup.SpecialAlignmentNode[] _specialAlignment = Array.Empty<PredefinedLayoutGroup.SpecialAlignmentNode>();

		// Token: 0x0400C6B6 RID: 50870
		[SerializeField]
		private bool UpdateSideAlignment;

		// Token: 0x020037B8 RID: 14264
		[Serializable]
		public class SpecialAlignmentNode
		{
			// Token: 0x04012183 RID: 74115
			public int ItemId;

			// Token: 0x04012184 RID: 74116
			public PredefinedLayoutGroup.EAlignment alignment;
		}

		// Token: 0x020037B9 RID: 14265
		public enum EAlignment
		{
			// Token: 0x04012186 RID: 74118
			Top,
			// Token: 0x04012187 RID: 74119
			Right,
			// Token: 0x04012188 RID: 74120
			Bottom,
			// Token: 0x04012189 RID: 74121
			Left
		}

		// Token: 0x020037BA RID: 14266
		public interface GInterface500
		{
			// Token: 0x060155B7 RID: 87479
			void AlignToCenter();

			// Token: 0x060155B8 RID: 87480
			void AlignToLeft();

			// Token: 0x060155B9 RID: 87481
			void AlignToRight();

			// Token: 0x060155BA RID: 87482
			void AlignToTop();

			// Token: 0x060155BB RID: 87483
			void AlignToBottom();
		}
	}
}
