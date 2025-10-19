using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200147E RID: 5246
	public class SelectItemContextMenu : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x0600A808 RID: 43016 RVA: 0x001E7BD1 File Offset: 0x001E5DD1
		public void Awake()
		{
			this.gridLayoutGroup_0 = this._container.GetComponent<GridLayoutGroup>();
		}

		// Token: 0x0600A809 RID: 43017 RVA: 0x001E7BE4 File Offset: 0x001E5DE4
		public void OnPointerClick(PointerEventData eventData)
		{
			this.Close();
		}

		// Token: 0x0600A80A RID: 43018 RVA: 0x004F83CC File Offset: 0x004F65CC
		public Task<ValueTuple<Item, bool>> GetItem(IEnumerable<Item> availableItems, Func<Item, string> getDetails, bool showEmptyCell, SelectingItemView itemTemplate, RectTransform parentPosition, Vector2 offset, EContextPriorDirection direction)
		{
			SelectItemContextMenu.Class2019 @class = new SelectItemContextMenu.Class2019();
			@class.selectItemContextMenu_0 = this;
			@class.getDetails = getDetails;
			if (this.gridLayoutGroup_0 == null)
			{
				this.gridLayoutGroup_0 = this._container.GetComponent<GridLayoutGroup>();
			}
			if (this.scrollRectNoDrag_0 == null)
			{
				this.scrollRectNoDrag_0 = this._parent.GetComponent<ScrollRectNoDrag>();
			}
			this.scrollRectNoDrag_0.MaxHeight = (float)this._maxHeight;
			this.gridLayoutGroup_0.startCorner = SelectItemContextMenu.dictionary_0[direction].StartCorner;
			this.gridLayoutGroup_0.constraintCount = this._maxColumnsCount;
			this.method_1(parentPosition, offset, direction);
			this.taskCompletionSource_0 = new TaskCompletionSource<ValueTuple<Item, bool>>();
			this.UI.AddViewList<Item, SelectingItemView>(availableItems, itemTemplate, this._container, new Action<Item, SelectingItemView>(@class.method_0));
			if (showEmptyCell)
			{
				SelectItemContextMenu.Class2020 class2 = new SelectItemContextMenu.Class2020();
				class2.emptyItem = this.UI.AddDisposable<SelectingItemView>(UnityEngine.Object.Instantiate<SelectingItemView>(itemTemplate, this._container));
				class2.emptyItem.SetItem(null, new Action<Item>(this.method_0));
				this.UI.AddDisposable(new Action(class2.method_0));
			}
			int num = this._maxColumnsCount * this._maxColumnsCount;
			int childCount = this._container.childCount;
			this.gridLayoutGroup_0.constraint = ((childCount > num) ? GridLayoutGroup.Constraint.FixedColumnCount : GridLayoutGroup.Constraint.Flexible);
			base.ShowGameObject();
			this.WaitOneFrame(new Action(@class.method_1));
			return this.taskCompletionSource_0.Task;
		}

		// Token: 0x0600A80B RID: 43019 RVA: 0x001E7BEC File Offset: 0x001E5DEC
		public void method_0(Item selectedItem)
		{
			this.taskCompletionSource_0.SetResult(new ValueTuple<Item, bool>(selectedItem, true));
			this.Close();
		}

		// Token: 0x0600A80C RID: 43020 RVA: 0x004F854C File Offset: 0x004F674C
		public void method_1(RectTransform parentPosition, Vector2 offset, EContextPriorDirection direction)
		{
			SelectItemContextMenu.Struct700 @struct = SelectItemContextMenu.dictionary_0[direction];
			parentPosition.GetWorldCorners(this.vector3_0);
			Vector3 position = this.vector3_0[@struct.CornerIndex];
			Vector2 directionAnchor = @struct.DirectionAnchor;
			position.x += offset.x;
			position.y += offset.y;
			Transform parent = base.RectTransform.parent;
			if (parent != null)
			{
				parent.SetAsLastSibling();
			}
			this._parent.anchorMin = directionAnchor;
			this._parent.anchorMax = directionAnchor;
			this._parent.pivot = directionAnchor;
			this._parent.position = position;
		}

		// Token: 0x0600A80D RID: 43021 RVA: 0x001E7C06 File Offset: 0x001E5E06
		public override void Close()
		{
			base.Close();
			if (this.taskCompletionSource_0 == null)
			{
				return;
			}
			Task<ValueTuple<Item, bool>> task = this.taskCompletionSource_0.Task;
			if (task != null && task.IsCompleted)
			{
				return;
			}
			this.taskCompletionSource_0.SetResult(new ValueTuple<Item, bool>(null, false));
		}

		// Token: 0x040087E1 RID: 34785
		[SerializeField]
		private RectTransform _container;

		// Token: 0x040087E2 RID: 34786
		[SerializeField]
		private RectTransform _parent;

		// Token: 0x040087E3 RID: 34787
		[SerializeField]
		private int _maxHeight = 730;

		// Token: 0x040087E4 RID: 34788
		[SerializeField]
		private int _maxColumnsCount = 10;

		// Token: 0x040087E5 RID: 34789
		private ScrollRectNoDrag scrollRectNoDrag_0;

		// Token: 0x040087E6 RID: 34790
		private TaskCompletionSource<ValueTuple<Item, bool>> taskCompletionSource_0;

		// Token: 0x040087E7 RID: 34791
		private GridLayoutGroup gridLayoutGroup_0;

		// Token: 0x040087E8 RID: 34792
		private readonly Vector3[] vector3_0 = new Vector3[4];

		// Token: 0x040087E9 RID: 34793
		private static readonly Dictionary<EContextPriorDirection, SelectItemContextMenu.Struct700> dictionary_0 = new Dictionary<EContextPriorDirection, SelectItemContextMenu.Struct700>
		{
			{
				EContextPriorDirection.BottomLeftToRight,
				new SelectItemContextMenu.Struct700(0, GridLayoutGroup.Corner.UpperLeft)
			},
			{
				EContextPriorDirection.BottomRightToLeft,
				new SelectItemContextMenu.Struct700(3, GridLayoutGroup.Corner.UpperRight)
			},
			{
				EContextPriorDirection.LeftDownUp,
				new SelectItemContextMenu.Struct700(0, GridLayoutGroup.Corner.LowerRight)
			},
			{
				EContextPriorDirection.LeftUpDown,
				new SelectItemContextMenu.Struct700(1, GridLayoutGroup.Corner.UpperRight)
			},
			{
				EContextPriorDirection.RightDownUp,
				new SelectItemContextMenu.Struct700(3, GridLayoutGroup.Corner.LowerLeft)
			},
			{
				EContextPriorDirection.RightUpDown,
				new SelectItemContextMenu.Struct700(2, GridLayoutGroup.Corner.UpperLeft)
			},
			{
				EContextPriorDirection.UpperLeftToRight,
				new SelectItemContextMenu.Struct700(1, GridLayoutGroup.Corner.LowerLeft)
			},
			{
				EContextPriorDirection.UpperRightToLeft,
				new SelectItemContextMenu.Struct700(2, GridLayoutGroup.Corner.LowerRight)
			}
		};

		// Token: 0x02002E27 RID: 11815
		public struct Struct700
		{
			// Token: 0x170030B0 RID: 12464
			// (get) Token: 0x060135C2 RID: 79298 RVA: 0x006C2784 File Offset: 0x006C0984
			public Vector2 DirectionAnchor
			{
				get
				{
					switch (this.StartCorner)
					{
					case GridLayoutGroup.Corner.UpperLeft:
						return new Vector2(0f, 1f);
					case GridLayoutGroup.Corner.UpperRight:
						return Vector2.one;
					case GridLayoutGroup.Corner.LowerLeft:
						return Vector2.zero;
					case GridLayoutGroup.Corner.LowerRight:
						return new Vector2(1f, 0f);
					default:
						throw new InvalidEnumArgumentException();
					}
				}
			}

			// Token: 0x060135C3 RID: 79299 RVA: 0x0024A4C5 File Offset: 0x002486C5
			public Struct700(int cornerIndex, GridLayoutGroup.Corner startCorner)
			{
				this.CornerIndex = cornerIndex;
				this.StartCorner = startCorner;
			}

			// Token: 0x0401008D RID: 65677
			public int CornerIndex;

			// Token: 0x0401008E RID: 65678
			public GridLayoutGroup.Corner StartCorner;
		}

		// Token: 0x02002E28 RID: 11816
		[CompilerGenerated]
		public class Class2019
		{
			// Token: 0x060135C5 RID: 79301 RVA: 0x0024A4DD File Offset: 0x002486DD
			public void method_0(Item item, SelectingItemView view)
			{
				view.SetItem(item, new Action<Item>(this.selectItemContextMenu_0.method_0));
				view.SetDetails(this.getDetails(item));
			}

			// Token: 0x060135C6 RID: 79302 RVA: 0x006C27E0 File Offset: 0x006C09E0
			public void method_1()
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.selectItemContextMenu_0._parent);
				this.selectItemContextMenu_0._parent.CorrectPositionResolution(default(MarginsStruct));
			}

			// Token: 0x0401008F RID: 65679
			public SelectItemContextMenu selectItemContextMenu_0;

			// Token: 0x04010090 RID: 65680
			public Func<Item, string> getDetails;
		}

		// Token: 0x02002E29 RID: 11817
		[CompilerGenerated]
		public class Class2020
		{
			// Token: 0x060135C8 RID: 79304 RVA: 0x0024A511 File Offset: 0x00248711
			public void method_0()
			{
				UnityEngine.Object.Destroy(this.emptyItem.gameObject);
			}

			// Token: 0x04010091 RID: 65681
			public SelectingItemView emptyItem;
		}
	}
}
