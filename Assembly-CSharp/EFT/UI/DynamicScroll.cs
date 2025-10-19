using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F04 RID: 7940
	public class DynamicScroll : MonoBehaviour
	{
		// Token: 0x1700290D RID: 10509
		// (get) Token: 0x0600F416 RID: 62486 RVA: 0x005E321C File Offset: 0x005E141C
		public float? Nullable_0
		{
			get
			{
				float? result = this.nullable_0;
				if (result == null)
				{
					return this.nullable_0 = new float?((base.transform as RectTransform).rect.size.y);
				}
				return result;
			}
		}

		// Token: 0x0600F417 RID: 62487 RVA: 0x005E3268 File Offset: 0x005E1468
		public void Start()
		{
			for (int i = 0; i < this._activeElements.Count; i++)
			{
				this._activeElements[i].ScrollIndex = i;
				this._activeElements[i].Perform(i);
				this.sortedList_0.Add(i, this._activeElements[i]);
			}
			foreach (KeyValuePair<int, DynamicScrollElement> keyValuePair in this.sortedList_0)
			{
				this.Disable(keyValuePair.Value, EArrangement.Bottom);
			}
			for (int j = 0; j < this._visibleCount; j++)
			{
				this.Enable(this.sortedList_0[j], EArrangement.Bottom);
			}
			this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.method_3));
		}

		// Token: 0x0600F418 RID: 62488 RVA: 0x0021C3ED File Offset: 0x0021A5ED
		public void Update()
		{
		}

		// Token: 0x0600F419 RID: 62489 RVA: 0x005E3350 File Offset: 0x005E1550
		public void method_0()
		{
			DynamicScrollElement dynamicScrollElement = this.method_1();
			if (dynamicScrollElement == null)
			{
				return;
			}
			int scrollIndex = dynamicScrollElement.ScrollIndex;
			if (scrollIndex == this.int_0)
			{
				return;
			}
			int num = Mathf.Clamp(this.int_0 + this._visibleCount, 0, this.sortedList_0.Count);
			int num2 = Mathf.Clamp(scrollIndex + this._visibleCount, 0, this.sortedList_0.Count);
			for (int i = (scrollIndex < this.int_0) ? num2 : this.int_0; i < ((scrollIndex >= num || scrollIndex <= this.int_0) ? num : scrollIndex); i++)
			{
				this.Disable(this.sortedList_0[i], (scrollIndex > this.int_0) ? EArrangement.Top : EArrangement.Bottom);
			}
			for (int j = scrollIndex; j < num2; j++)
			{
				this.Enable(this.sortedList_0[j], (scrollIndex > this.int_0) ? EArrangement.Bottom : EArrangement.Top);
			}
			this.int_0 = scrollIndex;
		}

		// Token: 0x0600F41A RID: 62490 RVA: 0x005E3440 File Offset: 0x005E1640
		[CanBeNull]
		public DynamicScrollElement method_1()
		{
			foreach (KeyValuePair<int, DynamicScrollElement> keyValuePair in this.sortedList_0)
			{
				KeyValuePair<bool, bool> keyValuePair2 = this.method_2(keyValuePair.Value);
				if (!keyValuePair2.Key && !keyValuePair2.Value)
				{
					return keyValuePair.Value;
				}
			}
			Debug.LogError("NONE VISIBLE");
			return null;
		}

		// Token: 0x0600F41B RID: 62491 RVA: 0x005E34C0 File Offset: 0x005E16C0
		public KeyValuePair<bool, bool> method_2(DynamicScrollElement element)
		{
			RectTransform rectTransform = this._layoutGroup.transform as RectTransform;
			RectTransform transform = element.Transform;
			float num = rectTransform.anchoredPosition.y - transform.anchoredPosition.y;
			float f = transform.anchoredPosition.y * 2f;
			bool key = num >= Mathf.Abs(f) + element.Height;
			bool value = num + (base.transform as RectTransform).rect.size.y <= Mathf.Abs(f);
			return new KeyValuePair<bool, bool>(key, value);
		}

		// Token: 0x0600F41C RID: 62492 RVA: 0x005E3554 File Offset: 0x005E1754
		public virtual void Disable(DynamicScrollElement scrollElement, EArrangement arrangement)
		{
			if (!this._activeElements.Contains(scrollElement))
			{
				return;
			}
			if (arrangement == EArrangement.Top)
			{
				this._layoutGroup.padding.top += (int)scrollElement.Height;
			}
			else
			{
				this._layoutGroup.padding.bottom += (int)scrollElement.Height;
			}
			scrollElement.gameObject.SetActive(false);
			this._activeElements.Remove(scrollElement);
			this._disabledElements.Add(scrollElement);
		}

		// Token: 0x0600F41D RID: 62493 RVA: 0x005E35D8 File Offset: 0x005E17D8
		public virtual void Enable(DynamicScrollElement scrollElement, EArrangement arrangement)
		{
			if (!this._disabledElements.Contains(scrollElement))
			{
				return;
			}
			if (arrangement == EArrangement.Top)
			{
				this._layoutGroup.padding.top -= (int)scrollElement.Height;
			}
			else
			{
				this._layoutGroup.padding.bottom -= (int)scrollElement.Height;
			}
			scrollElement.gameObject.SetActive(true);
			this._activeElements.Add(scrollElement);
			this._disabledElements.Remove(scrollElement);
		}

		// Token: 0x0600F41F RID: 62495 RVA: 0x0021C409 File Offset: 0x0021A609
		[CompilerGenerated]
		public void method_3(Vector2 arg)
		{
			this.method_0();
		}

		// Token: 0x0400BB05 RID: 47877
		[SerializeField]
		private int _visibleCount = 5;

		// Token: 0x0400BB06 RID: 47878
		[SerializeField]
		private VerticalLayoutGroup _layoutGroup;

		// Token: 0x0400BB07 RID: 47879
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400BB08 RID: 47880
		[SerializeField]
		private List<DynamicScrollElement> _activeElements;

		// Token: 0x0400BB09 RID: 47881
		[SerializeField]
		private List<DynamicScrollElement> _disabledElements;

		// Token: 0x0400BB0A RID: 47882
		private readonly SortedList<int, DynamicScrollElement> sortedList_0 = new SortedList<int, DynamicScrollElement>();

		// Token: 0x0400BB0B RID: 47883
		private int int_0;

		// Token: 0x0400BB0C RID: 47884
		private float? nullable_0;
	}
}
