using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Utilities.LightScroller
{
	// Token: 0x02001F87 RID: 8071
	public class LightScroller : UIElement, IScrollHandler, IEventSystemHandler
	{
		// Token: 0x1700299A RID: 10650
		// (get) Token: 0x0600F8C9 RID: 63689 RVA: 0x0021FF5C File Offset: 0x0021E15C
		// (set) Token: 0x0600F8CA RID: 63690 RVA: 0x0021FF64 File Offset: 0x0021E164
		public float NormalizedScrollPosition { get; set; }

		// Token: 0x1700299B RID: 10651
		// (get) Token: 0x0600F8CB RID: 63691 RVA: 0x0021FF6D File Offset: 0x0021E16D
		// (set) Token: 0x0600F8CC RID: 63692 RVA: 0x005F17BC File Offset: 0x005EF9BC
		public float Single_0
		{
			get
			{
				return this.float_0;
			}
			set
			{
				this.float_0 = Mathf.Clamp(value, 0f, (float)this.int_1);
				int max = (this.int_1 > 0) ? (this.int_1 - 1) : 0;
				this.int_0 = Mathf.Clamp((int)Math.Floor((double)this.float_0), 0, max);
			}
		}

		// Token: 0x0600F8CD RID: 63693 RVA: 0x005F1810 File Offset: 0x005EFA10
		public void method_0()
		{
			if (this.bool_2 && !this.float_1.IsZero())
			{
				float value = this.method_7(this.vector2_0) / this.float_1;
				this.bool_5 = false;
				this._scrollbar.size = Mathf.Clamp(value, 0.1f, 1f);
				this._scrollbar.value = this.NormalizedScrollPosition;
				this.bool_5 = true;
				return;
			}
		}

		// Token: 0x0600F8CE RID: 63694 RVA: 0x0021FF75 File Offset: 0x0021E175
		public void OnEnable()
		{
			if (!this.bool_1)
			{
				return;
			}
			this._scrollbar.numberOfSteps = 0;
			this.bool_4 = true;
		}

		// Token: 0x0600F8CF RID: 63695 RVA: 0x005F1884 File Offset: 0x005EFA84
		public void OnScroll(PointerEventData eventData)
		{
			if (this.int_1 != 0 && this.bool_1)
			{
				this.bool_4 = true;
				float deltaPixels = -eventData.scrollDelta.y * this._scrollSpeedPixels;
				this.method_1(deltaPixels);
				return;
			}
		}

		// Token: 0x0600F8D0 RID: 63696 RVA: 0x005F18C4 File Offset: 0x005EFAC4
		public void method_1(float deltaPixels)
		{
			int num = (this._order == LightScroller.EScrollOrder.Straight) ? 1 : -1;
			deltaPixels *= (float)num;
			float num2 = Math.Abs(deltaPixels);
			bool flag;
			int num3 = (flag = (deltaPixels > 0f)) ? 1 : -1;
			int num4 = this.int_0;
			num2 += this.list_0[num4] * (flag ? (this.Single_0 - (float)num4) : ((float)num4 - this.Single_0 + 1f));
			while (num4 >= 0 && num4 < this.int_1)
			{
				float num5 = this.list_0[num4] - num2;
				if (num5.Positive())
				{
					float num6 = num5 / this.list_0[num4];
					num6 = (flag ? (1f - num6) : num6);
					this.Single_0 = (float)num4 + num6;
					return;
				}
				num4 += num3;
				num2 = -num5;
			}
			this.Single_0 = (float)Mathf.Clamp(num4, 0, this.int_1);
		}

		// Token: 0x0600F8D1 RID: 63697 RVA: 0x005F19B4 File Offset: 0x005EFBB4
		public void Show<TItemType, TViewType>(GClass1628<TItemType> data, LightScroller.GDelegate86<TItemType, TViewType> viewTemplateFactory, LightScroller.GDelegate87<TItemType, Enum> dataTypeGetter, Action<TItemType, TViewType> showAction) where TViewType : UIElement
		{
			LightScroller.Class3183<TItemType, TViewType> @class = new LightScroller.Class3183<TItemType, TViewType>();
			@class.viewTemplateFactory = viewTemplateFactory;
			@class.dataTypeGetter = dataTypeGetter;
			@class.lightScroller_0 = this;
			@class.showAction = showAction;
			@class.data = data;
			@class.cacheStorage = new GameObject("CacheStorage", new Type[]
			{
				typeof(RectTransform)
			}).GetComponent<RectTransform>();
			@class.cacheStorage.gameObject.SetActive(false);
			@class.cacheStorage.SetParent(this._targetArea);
			this.method_2<TItemType>(@class.data, new Func<LightScroller.Interface22>(@class.method_0));
			this.UI.AddDisposable(new Action(@class.method_1));
		}

		// Token: 0x0600F8D2 RID: 63698 RVA: 0x005F1A64 File Offset: 0x005EFC64
		public void Show<TItemType, TViewType>(GClass1628<TItemType> data, LightScroller.GDelegate86<TItemType, TViewType> viewTemplateFactory, Action<TItemType, TViewType> showAction) where TViewType : UIElement
		{
			LightScroller.Class3185<TItemType, TViewType> @class = new LightScroller.Class3185<TItemType, TViewType>();
			@class.viewTemplateFactory = viewTemplateFactory;
			@class.lightScroller_0 = this;
			@class.showAction = showAction;
			@class.data = data;
			this.method_2<TItemType>(@class.data, new Func<LightScroller.Interface22>(@class.method_0));
		}

		// Token: 0x0600F8D3 RID: 63699 RVA: 0x005F1AAC File Offset: 0x005EFCAC
		public void method_2<T>(GClass1628<T> data, Func<LightScroller.Interface22> cacheFactory)
		{
			LightScroller.Class3187<T> @class = new LightScroller.Class3187<T>();
			@class.lightScroller_0 = this;
			@class.data = data;
			this.UI.Dispose();
			base.ShowGameObject();
			this.method_3();
			this.interface22_0 = cacheFactory();
			this.bool_1 = true;
			this.float_2 = 0f;
			@class.method_2();
			@class.data.ItemAdded += @class.method_0;
			@class.data.ItemRemoved += @class.method_0;
			@class.data.ItemsAdded += @class.method_1;
			@class.data.AllItemsRemoved += @class.method_2;
			@class.data.ItemUpdated += @class.method_0;
			this.vector2_0 = new Vector2(this._targetArea.rect.width, this._targetArea.rect.height);
			this.SetScrollPosition(0f);
			this.UI.AddDisposable<LightScroller.Interface22>(this.interface22_0);
			this.UI.AddDisposable(new Action(@class.method_3));
			if (this.bool_2)
			{
				this.UI.SubscribeEvent<float>(this._scrollbar.onValueChanged, new UnityAction<float>(this.SetScrollPosition));
			}
		}

		// Token: 0x0600F8D4 RID: 63700 RVA: 0x005F1C0C File Offset: 0x005EFE0C
		public void SetScrollPosition(float position)
		{
			if (!this.bool_5)
			{
				return;
			}
			position = Mathf.Clamp(position, 0f, 1f);
			this.NormalizedScrollPosition = position;
			this.bool_4 = true;
			float num = 0f;
			float num2 = this.float_1 - this.method_7(this.vector2_0);
			float num3 = num2 * position;
			for (int i = 0; i < this.int_1; i++)
			{
				float num4 = this.list_0[i];
				num += num4;
				if (num / num2 >= position)
				{
					float num5 = num - num3;
					this.Single_0 = (float)i + (num4 - num5) / num4;
					return;
				}
			}
			this.NormalizedScrollPosition = 0f;
			this.Single_0 = 0f;
		}

		// Token: 0x0600F8D5 RID: 63701 RVA: 0x005F1CBC File Offset: 0x005EFEBC
		public void method_3()
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			this._defaultViewSize = Mathf.Clamp(this._defaultViewSize, 1f, 500f);
			bool flag = this._direction == LightScroller.EScrollDirection.Vertical;
			bool flag2 = this._order == LightScroller.EScrollOrder.Straight;
			Type type = flag ? typeof(VerticalLayoutGroup) : typeof(HorizontalLayoutGroup);
			GameObject gameObject = new GameObject("LightScrollerContent", new Type[]
			{
				typeof(RectTransform),
				type
			});
			float item = (float)(flag ? (flag2 ? this._padding.top : this._padding.bottom) : (flag2 ? this._padding.left : this._padding.right));
			float item2 = (float)(flag ? (flag2 ? this._padding.bottom : this._padding.top) : (flag2 ? this._padding.right : this._padding.left));
			this.valueTuple_0 = new ValueTuple<float, float>(item, item2);
			HorizontalOrVerticalLayoutGroup component = gameObject.GetComponent<HorizontalOrVerticalLayoutGroup>();
			component.childControlWidth = true;
			component.childControlHeight = true;
			component.childForceExpandWidth = false;
			component.childForceExpandHeight = false;
			component.padding.top = (flag ? 0 : this._padding.top);
			component.padding.bottom = (flag ? 0 : this._padding.bottom);
			component.padding.left = (flag ? this._padding.left : 0);
			component.padding.right = (flag ? this._padding.right : 0);
			component.spacing = this._spacing;
			component.childAlignment = this._childAlignment;
			ContentSizeFitter contentSizeFitter = gameObject.AddComponent<ContentSizeFitter>();
			contentSizeFitter.horizontalFit = (flag ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize);
			contentSizeFitter.verticalFit = (flag ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained);
			float num = flag2 ? 0f : 1f;
			float num2 = flag2 ? 1f : 0f;
			Vector2 pivot = new Vector2(flag ? 0.5f : num, flag ? num2 : 0.5f);
			float num3 = flag2 ? 1f : 0f;
			float num4 = flag2 ? 0f : 1f;
			this.rectTransform_1 = gameObject.GetComponent<RectTransform>();
			this.rectTransform_1.SetParent(this._targetArea, false);
			this.rectTransform_1.pivot = pivot;
			this.rectTransform_1.anchorMin = new Vector2(flag ? 0f : num4, flag ? num3 : 0f);
			this.rectTransform_1.anchorMax = new Vector2(flag ? 1f : num4, flag ? num3 : 1f);
			this.rectTransform_1.offsetMin = Vector2.zero;
			this.rectTransform_1.offsetMax = Vector2.zero;
			this.rectTransform_2 = (RectTransform)UnityEngine.Object.Instantiate<GameObject>(gameObject, this._targetArea).transform;
			this.rectTransform_2.gameObject.name = "RebuildContainer";
			this.rectTransform_2.gameObject.SetActive(false);
			CanvasGroup canvasGroup = this.rectTransform_2.gameObject.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
			gameObject.AddComponent<NonDrawingGraphic>().color = new Color(0f, 0f, 0f, 0f);
			if (this._scrollbar == null)
			{
				return;
			}
			this.bool_2 = (this._scrollBarVisibility != LightScroller.EScrollbarVisibilityEnum.Never);
			this._scrollbar.gameObject.SetActive(false);
		}

		// Token: 0x0600F8D6 RID: 63702 RVA: 0x005F2058 File Offset: 0x005F0258
		public void Update()
		{
			if (this.bool_0 && this.bool_1 && !(this._targetArea == null) && !(this._targetArea.gameObject == null))
			{
				Rect rect = this._targetArea.rect;
				Vector2 vector = new Vector2(rect.width, rect.height);
				if (Math.Abs(vector.x - this.vector2_0.x) >= 1f || Math.Abs(vector.y - this.vector2_0.y) >= 1f)
				{
					this.vector2_0 = vector;
					this.bool_4 = true;
				}
				if (!this.bool_4 && !this.bool_3 && !(this.method_6(this.rectTransform_1) - this.float_2).IsZero())
				{
					Vector2? vector2 = this.func_1(this.int_0);
					float num = this.list_0[this.int_0];
					float num2 = this.method_4(this.int_0, this.method_7(vector2.Value));
					if (!(num - num2).IsZero())
					{
						float value = num * (this.Single_0 - (float)this.int_0) / num2;
						this.Single_0 = (float)this.int_0 + Mathf.Clamp(value, 0f, 1f);
					}
					this.bool_4 = true;
				}
				this.bool_3 = false;
				if (this.bool_4)
				{
					this.method_5();
				}
				return;
			}
		}

		// Token: 0x0600F8D7 RID: 63703 RVA: 0x005F21DC File Offset: 0x005F03DC
		public float method_4(int itemIndex, float transformSize)
		{
			float num = transformSize + this._spacing;
			if (itemIndex == 0)
			{
				num += this.valueTuple_0.Item1 - this._spacing / 2f;
			}
			else if (itemIndex == this.int_1 - 1)
			{
				num += this.valueTuple_0.Item2 - this._spacing / 2f;
			}
			if (!num.Positive())
			{
				num = 0.01f;
			}
			return num;
		}

		// Token: 0x0600F8D8 RID: 63704 RVA: 0x005F2248 File Offset: 0x005F0448
		public void method_5()
		{
			this.float_3 = 0f;
			this.bool_4 = false;
			this.bool_3 = true;
			this.interface22_0.MarkAsDeprecated();
			if (this.int_1 == 0)
			{
				this.interface22_0.CleanDeprecated();
				this.float_2 = 0f;
				if (this.bool_2 && this._scrollBarVisibility == LightScroller.EScrollbarVisibilityEnum.IfNecessary)
				{
					this._scrollbar.gameObject.SetActive(false);
				}
				return;
			}
			bool flag = this._order == LightScroller.EScrollOrder.Straight;
			bool flag2 = this._direction == LightScroller.EScrollDirection.Vertical;
			this.float_2 = -this._spacing;
			float num = this.method_7(this.vector2_0);
			float num2 = this.method_9(this.int_0, flag);
			float num3 = num2 * (this.Single_0 - (float)this.int_0);
			int num4 = this.int_0 + 1;
			while (this.float_3 - num3 < num && this.method_8(num4))
			{
				this.method_9(num4, !flag);
				num4++;
			}
			bool flag3 = false;
			if (this.float_3 - num3 < num)
			{
				flag3 = true;
				num3 = this.float_3 - num;
				num3 = Mathf.Clamp(num3, 0f, num2);
				this.Single_0 = (float)this.int_0 + num3 / num2;
			}
			num4 = this.int_0 - 1;
			while (this.float_3 < num && this.method_8(num4))
			{
				float num5 = this.method_9(num4, flag);
				if (this.float_3 >= num)
				{
					num3 = this.float_3 - num;
					this.Single_0 = (float)num4 + num3 / num5;
				}
				num4--;
			}
			this.interface22_0.CleanDeprecated();
			float value = this.float_2 + this.valueTuple_0.Item1 + this.valueTuple_0.Item2 - num;
			if (value.Negative())
			{
				flag3 = false;
				num3 = 0f;
				this.Single_0 = 0f;
			}
			float num6 = flag3 ? (this.float_2 - num + this.valueTuple_0.Item2) : (num3 - this._spacing / 2f);
			if (this.int_0 == 0)
			{
				num6 -= this.valueTuple_0.Item1 - this._spacing / 2f;
			}
			num6 *= (flag ? 1f : -1f);
			Vector2 anchoredPosition = this.rectTransform_1.anchoredPosition;
			if (flag2)
			{
				anchoredPosition.y = num6;
			}
			else
			{
				anchoredPosition.x = num6;
			}
			this.rectTransform_1.anchoredPosition = anchoredPosition;
			this.NormalizedScrollPosition = 0f;
			float num7 = this.float_1 - num;
			float num8 = this.float_1;
			int i = this.int_1 - 1;
			while (i >= 0)
			{
				float num9 = this.list_0[i];
				num8 -= num9;
				if (num7 < num8)
				{
					i--;
				}
				else
				{
					num3 = num7 - num8;
					float num10 = num3 / num9;
					float num11 = (float)i + num10;
					this.NormalizedScrollPosition = this.Single_0 / num11;
					IL_2CE:
					if (!this.bool_2)
					{
						return;
					}
					if (this._scrollBarVisibility == LightScroller.EScrollbarVisibilityEnum.IfNecessary)
					{
						this._scrollbar.gameObject.SetActive(!value.Negative());
					}
					this.method_0();
					return;
				}
			}
			goto IL_2CE;
		}

		// Token: 0x0600F8D9 RID: 63705 RVA: 0x005F2558 File Offset: 0x005F0758
		public override void Close()
		{
			this.UI.Dispose();
			this.bool_1 = false;
			this.int_1 = 0;
			this.int_0 = 0;
			this.float_0 = 0f;
			this.float_1 = 0f;
			this.bool_4 = false;
			this.list_0.Clear();
			base.Close();
		}

		// Token: 0x0600F8DA RID: 63706 RVA: 0x005F25B4 File Offset: 0x005F07B4
		public float method_6(RectTransform rectTransform)
		{
			if (this._direction != LightScroller.EScrollDirection.Vertical)
			{
				return rectTransform.rect.width;
			}
			return rectTransform.rect.height;
		}

		// Token: 0x0600F8DB RID: 63707 RVA: 0x0021FF93 File Offset: 0x0021E193
		public float method_7(Vector2 vector)
		{
			if (this._direction != LightScroller.EScrollDirection.Vertical)
			{
				return vector.x;
			}
			return vector.y;
		}

		// Token: 0x0600F8DD RID: 63709 RVA: 0x0021FFDA File Offset: 0x0021E1DA
		[CompilerGenerated]
		public bool method_8(int index)
		{
			return index < this.int_1 && index >= 0;
		}

		// Token: 0x0600F8DE RID: 63710 RVA: 0x005F25E8 File Offset: 0x005F07E8
		[CompilerGenerated]
		public float method_9(int itemIndex, bool putFirst)
		{
			RectTransform rectTransform = (RectTransform)this.func_0(itemIndex).transform;
			float num = this.method_6(rectTransform);
			this.float_2 += num + this._spacing;
			num = this.method_4(itemIndex, num);
			this.float_3 += num;
			this.float_1 += num - this.list_0[itemIndex];
			this.list_0[itemIndex] = num;
			if (putFirst)
			{
				rectTransform.SetAsFirstSibling();
			}
			else
			{
				rectTransform.SetAsLastSibling();
			}
			return num;
		}

		// Token: 0x0400BEA4 RID: 48804
		[SerializeField]
		private LightScroller.EScrollDirection _direction;

		// Token: 0x0400BEA5 RID: 48805
		[SerializeField]
		private LightScroller.EScrollOrder _order;

		// Token: 0x0400BEA6 RID: 48806
		[SerializeField]
		private LightScroller.EScrollbarVisibilityEnum _scrollBarVisibility = LightScroller.EScrollbarVisibilityEnum.IfNecessary;

		// Token: 0x0400BEA7 RID: 48807
		[SerializeField]
		private RectTransform _targetArea;

		// Token: 0x0400BEA8 RID: 48808
		[SerializeField]
		private Scrollbar _scrollbar;

		// Token: 0x0400BEA9 RID: 48809
		[SerializeField]
		private RectOffset _padding;

		// Token: 0x0400BEAA RID: 48810
		[SerializeField]
		private float _spacing;

		// Token: 0x0400BEAB RID: 48811
		[SerializeField]
		private TextAnchor _childAlignment;

		// Token: 0x0400BEAC RID: 48812
		[SerializeField]
		[Range(1f, 500f)]
		private float _scrollSpeedPixels = 50f;

		// Token: 0x0400BEAD RID: 48813
		[SerializeField]
		[Range(1f, 500f)]
		private float _defaultViewSize = 100f;

		// Token: 0x0400BEAE RID: 48814
		private bool bool_0;

		// Token: 0x0400BEAF RID: 48815
		private bool bool_1;

		// Token: 0x0400BEB0 RID: 48816
		private RectTransform rectTransform_1;

		// Token: 0x0400BEB1 RID: 48817
		private RectTransform rectTransform_2;

		// Token: 0x0400BEB2 RID: 48818
		private LightScroller.Interface22 interface22_0;

		// Token: 0x0400BEB3 RID: 48819
		private bool bool_2;

		// Token: 0x0400BEB4 RID: 48820
		private int int_0;

		// Token: 0x0400BEB5 RID: 48821
		private Vector2 vector2_0;

		// Token: 0x0400BEB6 RID: 48822
		private float float_0;

		// Token: 0x0400BEB7 RID: 48823
		private int int_1;

		// Token: 0x0400BEB8 RID: 48824
		private List<float> list_0 = new List<float>();

		// Token: 0x0400BEB9 RID: 48825
		private float float_1;

		// Token: 0x0400BEBA RID: 48826
		private float float_2;

		// Token: 0x0400BEBB RID: 48827
		private float float_3;

		// Token: 0x0400BEBC RID: 48828
		private bool bool_3;

		// Token: 0x0400BEBD RID: 48829
		[TupleElementNames(new string[]
		{
			"FirstPadding",
			"SecondPadding"
		})]
		private ValueTuple<float, float> valueTuple_0;

		// Token: 0x0400BEBE RID: 48830
		private bool bool_4;

		// Token: 0x0400BEBF RID: 48831
		private bool bool_5;

		// Token: 0x0400BEC0 RID: 48832
		private Func<int, UIElement> func_0;

		// Token: 0x0400BEC1 RID: 48833
		private Func<int, Vector2?> func_1;

		// Token: 0x0400BEC2 RID: 48834
		[CompilerGenerated]
		private float float_4;

		// Token: 0x02003687 RID: 13959
		public enum EScrollDirection
		{
			// Token: 0x04011DB2 RID: 73138
			Vertical,
			// Token: 0x04011DB3 RID: 73139
			Horizontal
		}

		// Token: 0x02003688 RID: 13960
		public enum EScrollOrder
		{
			// Token: 0x04011DB5 RID: 73141
			Straight,
			// Token: 0x04011DB6 RID: 73142
			Reversed
		}

		// Token: 0x02003689 RID: 13961
		public enum EScrollbarVisibilityEnum
		{
			// Token: 0x04011DB8 RID: 73144
			Always,
			// Token: 0x04011DB9 RID: 73145
			IfNecessary,
			// Token: 0x04011DBA RID: 73146
			Never
		}

		// Token: 0x0200368A RID: 13962
		public interface Interface22 : IDisposable
		{
			// Token: 0x06015199 RID: 86425
			void MarkAsDeprecated();

			// Token: 0x0601519A RID: 86426
			void CleanDeprecated();
		}

		// Token: 0x0200368B RID: 13963
		public class Class3178<T, U> : LightScroller.Interface22, IDisposable where U : UIElement
		{
			// Token: 0x0601519B RID: 86427 RVA: 0x0070B6DC File Offset: 0x007098DC
			public Class3178(LightScroller.GDelegate86<T, U> viewTemplateFactory, LightScroller.GDelegate87<T, Enum> dataTypeGetter, RectTransform container, RectTransform rebuildContainer, RectTransform storage, Action<T, U> showAction)
			{
				this.Bool_0 = true;
				this.Gdelegate86_0 = viewTemplateFactory;
				this.Gdelegate87_0 = dataTypeGetter;
				this.RectTransform_0 = container;
				this.RectTransform_1 = rebuildContainer;
				this.RectTransform_2 = storage;
				this.Action_0 = showAction;
			}

			// Token: 0x0601519C RID: 86428 RVA: 0x0025D3F7 File Offset: 0x0025B5F7
			public Class3178(LightScroller.GDelegate86<T, U> viewTemplateFactory, RectTransform container, RectTransform rebuildContainer, Action<T, U> showAction)
			{
				this.Gdelegate86_0 = viewTemplateFactory;
				this.RectTransform_0 = container;
				this.RectTransform_1 = rebuildContainer;
				this.Action_0 = showAction;
			}

			// Token: 0x0601519D RID: 86429 RVA: 0x0070B73C File Offset: 0x0070993C
			public Vector2? GetViewSize(T item)
			{
				LightScroller.Class3178<T, U>.Class3181 @class = new LightScroller.Class3178<T, U>.Class3181();
				@class.item = item;
				LightScroller.Class3178<T, U>.Class3179 class2 = this.List_0.FirstOrDefault(new Func<LightScroller.Class3178<T, U>.Class3179, bool>(@class.method_0));
				RectTransform rectTransform = (RectTransform)((class2 != null) ? class2.ItemView.Transform : null);
				if (rectTransform == null)
				{
					return null;
				}
				return new Vector2?(rectTransform.rect.size);
			}

			// Token: 0x0601519E RID: 86430 RVA: 0x0070B7A8 File Offset: 0x007099A8
			public U GetItemView(T item)
			{
				LightScroller.Class3178<T, U>.Class3182 @class = new LightScroller.Class3178<T, U>.Class3182();
				@class.item = item;
				LightScroller.Class3178<T, U>.Class3179 class2 = this.List_0.FirstOrDefault(new Func<LightScroller.Class3178<T, U>.Class3179, bool>(@class.method_0));
				if (class2 == null)
				{
					List<U> list;
					U u;
					if (this.Bool_0 && this.Dictionary_0.TryGetValue(this.Gdelegate87_0(@class.item), out list) && list.Any<U>())
					{
						u = list.First<U>();
						list.Remove(u);
						u.transform.SetParent(this.RectTransform_1);
					}
					else
					{
						u = UnityEngine.Object.Instantiate<GameObject>(this.Gdelegate86_0(@class.item).gameObject, this.RectTransform_1, false).GetComponent<U>();
					}
					Action<T, U> action_ = this.Action_0;
					if (action_ != null)
					{
						action_(@class.item, u);
					}
					this.RectTransform_1.gameObject.SetActive(true);
					LayoutRebuilder.ForceRebuildLayoutImmediate(this.RectTransform_1);
					u.transform.SetParent(this.RectTransform_0);
					this.RectTransform_1.gameObject.SetActive(false);
					class2 = new LightScroller.Class3178<T, U>.Class3179(@class.item, u);
					this.List_0.Add(class2);
				}
				class2.Deprecated = false;
				return class2.ItemView;
			}

			// Token: 0x0601519F RID: 86431 RVA: 0x0025D432 File Offset: 0x0025B632
			public void MarkAsDeprecated()
			{
				this.List_0.ForEach(new Action<LightScroller.Class3178<T, U>.Class3179>(LightScroller.Class3178<T, U>.Class3180.class3180_0.method_0));
			}

			// Token: 0x060151A0 RID: 86432 RVA: 0x0070B8E8 File Offset: 0x00709AE8
			public void CleanDeprecated()
			{
				for (int i = this.List_0.Count - 1; i >= 0; i--)
				{
					LightScroller.Class3178<T, U>.Class3179 @class = this.List_0[i];
					if (@class.Deprecated)
					{
						if (this.Bool_0)
						{
							Enum key = this.Gdelegate87_0(@class.Item);
							List<U> list;
							if (!this.Dictionary_0.TryGetValue(key, out list))
							{
								list = new List<U>();
								this.Dictionary_0.Add(key, list);
							}
							@class.Recycle();
							U itemView = @class.ItemView;
							itemView.transform.SetParent(this.RectTransform_2);
							list.Add(itemView);
						}
						else
						{
							@class.Dispose();
						}
						this.List_0.Remove(@class);
					}
				}
			}

			// Token: 0x060151A1 RID: 86433 RVA: 0x0070B9A8 File Offset: 0x00709BA8
			public void Dispose()
			{
				this.List_0.ForEach(new Action<LightScroller.Class3178<T, U>.Class3179>(LightScroller.Class3178<T, U>.Class3180.class3180_0.method_1));
				this.List_0.Clear();
				this.Dictionary_0.Clear();
			}

			// Token: 0x04011DBB RID: 73147
			[NonSerialized]
			public LightScroller.GDelegate86<T, U> Gdelegate86_0;

			// Token: 0x04011DBC RID: 73148
			[NonSerialized]
			public LightScroller.GDelegate87<T, Enum> Gdelegate87_0;

			// Token: 0x04011DBD RID: 73149
			[NonSerialized]
			public RectTransform RectTransform_0;

			// Token: 0x04011DBE RID: 73150
			[NonSerialized]
			public RectTransform RectTransform_1;

			// Token: 0x04011DBF RID: 73151
			[NonSerialized]
			public RectTransform RectTransform_2;

			// Token: 0x04011DC0 RID: 73152
			[NonSerialized]
			public List<LightScroller.Class3178<T, U>.Class3179> List_0 = new List<LightScroller.Class3178<T, U>.Class3179>();

			// Token: 0x04011DC1 RID: 73153
			[NonSerialized]
			public Dictionary<Enum, List<U>> Dictionary_0 = new Dictionary<Enum, List<U>>();

			// Token: 0x04011DC2 RID: 73154
			[NonSerialized]
			public Action<T, U> Action_0;

			// Token: 0x04011DC3 RID: 73155
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x02003ADB RID: 15067
			public class Class3179 : IDisposable
			{
				// Token: 0x060161FA RID: 90618 RVA: 0x00269D68 File Offset: 0x00267F68
				public Class3179(T item, U itemView)
				{
					this.Item = item;
					this.ItemView = itemView;
				}

				// Token: 0x060161FB RID: 90619 RVA: 0x00269D7E File Offset: 0x00267F7E
				public void Recycle()
				{
					this.ItemView.Close();
				}

				// Token: 0x060161FC RID: 90620 RVA: 0x00269D90 File Offset: 0x00267F90
				public void Dispose()
				{
					this.ItemView.Close();
					UnityEngine.Object.DestroyImmediate(this.ItemView.gameObject);
				}

				// Token: 0x04012CB4 RID: 76980
				public readonly T Item;

				// Token: 0x04012CB5 RID: 76981
				public readonly U ItemView;

				// Token: 0x04012CB6 RID: 76982
				public bool Deprecated;
			}

			// Token: 0x02003ADC RID: 15068
			[CompilerGenerated]
			[Serializable]
			public class Class3180
			{
				// Token: 0x060161FF RID: 90623 RVA: 0x00269DCB File Offset: 0x00267FCB
				public void method_0(LightScroller.Class3178<TItemType, TViewType>.Class3179 cachedItem)
				{
					cachedItem.Deprecated = true;
				}

				// Token: 0x06016200 RID: 90624 RVA: 0x00269DD4 File Offset: 0x00267FD4
				public void method_1(LightScroller.Class3178<TItemType, TViewType>.Class3179 cachedItem)
				{
					cachedItem.Dispose();
				}

				// Token: 0x04012CB7 RID: 76983
				public static readonly LightScroller.Class3178<TItemType, TViewType>.Class3180 class3180_0 = new LightScroller.Class3178<TItemType, TViewType>.Class3180();

				// Token: 0x04012CB8 RID: 76984
				public static Action<LightScroller.Class3178<TItemType, TViewType>.Class3179> action_0;

				// Token: 0x04012CB9 RID: 76985
				public static Action<LightScroller.Class3178<TItemType, TViewType>.Class3179> action_1;
			}

			// Token: 0x02003ADD RID: 15069
			[CompilerGenerated]
			public class Class3181
			{
				// Token: 0x06016202 RID: 90626 RVA: 0x0073C21C File Offset: 0x0073A41C
				public bool method_0(LightScroller.Class3178<T, U>.Class3179 cache)
				{
					T t = cache.Item;
					return t.Equals(this.item) && !cache.Deprecated;
				}

				// Token: 0x04012CBA RID: 76986
				public T item;
			}

			// Token: 0x02003ADE RID: 15070
			[CompilerGenerated]
			public class Class3182
			{
				// Token: 0x06016204 RID: 90628 RVA: 0x0073C258 File Offset: 0x0073A458
				public bool method_0(LightScroller.Class3178<T, U>.Class3179 cache)
				{
					T t = cache.Item;
					return t.Equals(this.item) && cache.Deprecated;
				}

				// Token: 0x04012CBB RID: 76987
				public T item;
			}
		}

		// Token: 0x0200368C RID: 13964
		// (Invoke) Token: 0x060151A3 RID: 86435
		public delegate U GDelegate86<in T, out U>(T data);

		// Token: 0x0200368D RID: 13965
		// (Invoke) Token: 0x060151A7 RID: 86439
		public delegate U GDelegate87<in T, out U>(T data);

		// Token: 0x0200368E RID: 13966
		[CompilerGenerated]
		public class Class3183<T, U> where U : UIElement
		{
			// Token: 0x060151AB RID: 86443 RVA: 0x0070B9F8 File Offset: 0x00709BF8
			public LightScroller.Interface22 method_0()
			{
				LightScroller.Class3184<T, U> @class = new LightScroller.Class3184<T, U>();
				@class.class3183_0 = this;
				@class.cache = new LightScroller.Class3178<T, U>(this.viewTemplateFactory, this.dataTypeGetter, this.lightScroller_0.rectTransform_1, this.lightScroller_0.rectTransform_2, this.cacheStorage, this.showAction);
				this.lightScroller_0.func_0 = new Func<int, UIElement>(@class.method_0);
				this.lightScroller_0.func_1 = new Func<int, Vector2?>(@class.method_1);
				return @class.cache;
			}

			// Token: 0x060151AC RID: 86444 RVA: 0x0025D466 File Offset: 0x0025B666
			public void method_1()
			{
				UnityEngine.Object.DestroyImmediate(this.cacheStorage.gameObject);
			}

			// Token: 0x04011DC4 RID: 73156
			public LightScroller.GDelegate86<T, U> viewTemplateFactory;

			// Token: 0x04011DC5 RID: 73157
			public LightScroller.GDelegate87<T, Enum> dataTypeGetter;

			// Token: 0x04011DC6 RID: 73158
			public LightScroller lightScroller_0;

			// Token: 0x04011DC7 RID: 73159
			public RectTransform cacheStorage;

			// Token: 0x04011DC8 RID: 73160
			public Action<T, U> showAction;

			// Token: 0x04011DC9 RID: 73161
			public GClass1628<T> data;
		}

		// Token: 0x0200368F RID: 13967
		[CompilerGenerated]
		public class Class3184<T, U> where U : UIElement
		{
			// Token: 0x060151AE RID: 86446 RVA: 0x0025D480 File Offset: 0x0025B680
			public UIElement method_0(int index)
			{
				return this.cache.GetItemView(this.class3183_0.data[index]);
			}

			// Token: 0x060151AF RID: 86447 RVA: 0x0025D4A3 File Offset: 0x0025B6A3
			public Vector2? method_1(int index)
			{
				return this.cache.GetViewSize(this.class3183_0.data[index]);
			}

			// Token: 0x04011DCA RID: 73162
			public LightScroller.Class3178<T, U> cache;

			// Token: 0x04011DCB RID: 73163
			public LightScroller.Class3183<T, U> class3183_0;
		}

		// Token: 0x02003690 RID: 13968
		[CompilerGenerated]
		public class Class3185<T, U> where U : UIElement
		{
			// Token: 0x060151B1 RID: 86449 RVA: 0x0070BA80 File Offset: 0x00709C80
			public LightScroller.Interface22 method_0()
			{
				LightScroller.Class3186<T, U> @class = new LightScroller.Class3186<T, U>();
				@class.class3185_0 = this;
				@class.cache = new LightScroller.Class3178<T, U>(this.viewTemplateFactory, this.lightScroller_0.rectTransform_1, this.lightScroller_0.rectTransform_2, this.showAction);
				this.lightScroller_0.func_0 = new Func<int, UIElement>(@class.method_0);
				this.lightScroller_0.func_1 = new Func<int, Vector2?>(@class.method_1);
				return @class.cache;
			}

			// Token: 0x04011DCC RID: 73164
			public LightScroller.GDelegate86<T, U> viewTemplateFactory;

			// Token: 0x04011DCD RID: 73165
			public LightScroller lightScroller_0;

			// Token: 0x04011DCE RID: 73166
			public Action<T, U> showAction;

			// Token: 0x04011DCF RID: 73167
			public GClass1628<T> data;
		}

		// Token: 0x02003691 RID: 13969
		[CompilerGenerated]
		public class Class3186<T, U> where U : UIElement
		{
			// Token: 0x060151B3 RID: 86451 RVA: 0x0025D4D1 File Offset: 0x0025B6D1
			public UIElement method_0(int index)
			{
				return this.cache.GetItemView(this.class3185_0.data[index]);
			}

			// Token: 0x060151B4 RID: 86452 RVA: 0x0025D4F4 File Offset: 0x0025B6F4
			public Vector2? method_1(int index)
			{
				return this.cache.GetViewSize(this.class3185_0.data[index]);
			}

			// Token: 0x04011DD0 RID: 73168
			public LightScroller.Class3178<T, U> cache;

			// Token: 0x04011DD1 RID: 73169
			public LightScroller.Class3185<T, U> class3185_0;
		}

		// Token: 0x02003692 RID: 13970
		[CompilerGenerated]
		public class Class3187<T>
		{
			// Token: 0x060151B6 RID: 86454 RVA: 0x0025D51A File Offset: 0x0025B71A
			public void method_0(T _)
			{
				this.method_2();
			}

			// Token: 0x060151B7 RID: 86455 RVA: 0x0025D522 File Offset: 0x0025B722
			public void method_1(IEnumerable<T> _)
			{
				this.method_2();
			}

			// Token: 0x060151B8 RID: 86456 RVA: 0x0070BAFC File Offset: 0x00709CFC
			public void method_2()
			{
				this.lightScroller_0.int_1 = this.data.Count;
				this.lightScroller_0.Single_0 = this.lightScroller_0.Single_0;
				this.lightScroller_0.list_0 = new List<float>(this.lightScroller_0.int_1);
				this.lightScroller_0.float_1 = 0f;
				for (int i = 0; i < this.lightScroller_0.int_1; i++)
				{
					float num = this.lightScroller_0.method_4(i, this.lightScroller_0._defaultViewSize);
					this.lightScroller_0.list_0.Add(num);
					this.lightScroller_0.float_1 = this.lightScroller_0.float_1 + num;
				}
				this.lightScroller_0.method_0();
				this.lightScroller_0.bool_4 = true;
			}

			// Token: 0x060151B9 RID: 86457 RVA: 0x0070BBD0 File Offset: 0x00709DD0
			public void method_3()
			{
				this.data.ItemAdded -= this.method_0;
				this.data.ItemRemoved -= this.method_0;
				this.data.ItemsAdded -= this.method_1;
				this.data.AllItemsRemoved -= this.method_2;
				this.data.ItemUpdated -= this.method_0;
			}

			// Token: 0x04011DD2 RID: 73170
			public LightScroller lightScroller_0;

			// Token: 0x04011DD3 RID: 73171
			public GClass1628<T> data;
		}
	}
}
