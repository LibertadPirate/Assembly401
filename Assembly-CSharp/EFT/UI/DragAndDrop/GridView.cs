using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002008 RID: 8200
	public class GridView : UIElement, global::IContainer, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface186
	{
		// Token: 0x17002A42 RID: 10818
		// (get) Token: 0x0600FE16 RID: 65046 RVA: 0x00223FD3 File Offset: 0x002221D3
		public FilterPanel FilterPanel
		{
			get
			{
				return this._filterPanel;
			}
		}

		// Token: 0x17002A43 RID: 10819
		// (get) Token: 0x0600FE17 RID: 65047 RVA: 0x00223FDB File Offset: 0x002221DB
		// (set) Token: 0x0600FE18 RID: 65048 RVA: 0x00223FE3 File Offset: 0x002221E3
		public ItemContextAbstractClass SourceContext { get; set; }

		// Token: 0x17002A44 RID: 10820
		// (get) Token: 0x0600FE19 RID: 65049 RVA: 0x00223FEC File Offset: 0x002221EC
		// (set) Token: 0x0600FE1A RID: 65050 RVA: 0x00224003 File Offset: 0x00222203
		public bool IsMagnified
		{
			get
			{
				return !(this.Grid is GClass3117) && this.bool_0;
			}
			set
			{
				this.bool_0 = value;
			}
		}

		// Token: 0x17002A45 RID: 10821
		// (get) Token: 0x0600FE1B RID: 65051 RVA: 0x0022400C File Offset: 0x0022220C
		public IEnumerable<ItemView> GridItemViews
		{
			get
			{
				return this.ItemViews.Values;
			}
		}

		// Token: 0x0600FE1C RID: 65052 RVA: 0x006054E0 File Offset: 0x006036E0
		public void Show(StashGridClass grid, [NotNull] ItemContextAbstractClass parentContext, [NotNull] TraderControllerClass itemController, ItemUiContext itemUiContext, FilterPanel filterPanel = null, bool magnify = false)
		{
			GridView.Class3332 @class = new GridView.Class3332();
			@class.gridView_0 = this;
			this.UI.Dispose();
			if (this.rectTransform_1 == null)
			{
				this.rectTransform_1 = (RectTransform)base.transform;
			}
			if (magnify)
			{
				this.IsMagnified = true;
			}
			base.ShowGameObject();
			this.SourceContext = parentContext;
			this.Grid = grid;
			this._itemController = itemController;
			@class.itemOwner = this.Grid.ParentItem.Parent.GetOwner();
			@class.itemOwner.RegisterView(this);
			this.UI.AddDisposable(new Action(@class.method_0));
			this.iitemOwner_0 = @class.itemOwner;
			this.itemUiContext_0 = itemUiContext;
			if (filterPanel != null)
			{
				this._filterPanel = filterPanel;
			}
			if (this._filterPanel != null)
			{
				this._filterPanel.Show();
				this.UI.AddDisposable<FilterPanel>(this._filterPanel);
			}
			this.nullable_0 = null;
			this.Grid.OnResize += this.method_1;
			this.UI.AddDisposable(new Action(@class.method_1));
			this.method_1(this.Grid.GridWidth, this.Grid.GridHeight);
			this.UI.AddDisposable(new Action(@class.method_2));
			ISearchController searchController = this._itemController.SearchController;
			@class.playerSearchController = (searchController as IPlayerSearchController);
			if (@class.playerSearchController != null)
			{
				@class.playerSearchController.OnItemFound += this.method_0;
				this.UI.AddDisposable(new Action(@class.method_3));
			}
			this.method_2();
		}

		// Token: 0x0600FE1D RID: 65053 RVA: 0x0060569C File Offset: 0x0060389C
		public void method_0(Item item)
		{
			if (item.Parent.Container != this.Grid)
			{
				return;
			}
			ItemView itemView = this.method_10(item, new Predicate<ItemView>(GridView.Class3331.class3331_0.method_0));
			if (itemView != null)
			{
				this.ItemViews.Remove(itemView.Item.Id);
				itemView.Kill();
				this.method_4(item, ((GClass3393)item.Parent).LocationInGrid, this.itemUiContext_0, item.Parent.GetOwnerOrNull());
			}
			if (this._filterPanel != null)
			{
				this._filterPanel.RegisterItem(item);
			}
		}

		// Token: 0x0600FE1E RID: 65054 RVA: 0x00605750 File Offset: 0x00603950
		public void method_1(int gridWidth, int gridHeight)
		{
			if (this.xYCellSizeStruct == new XYCellSizeStruct(gridWidth, gridHeight))
			{
				return;
			}
			this.xYCellSizeStruct = new XYCellSizeStruct(gridWidth, gridHeight);
			XYCellSizeStruct cellPixelSize = ItemViewFactory.GetCellPixelSize(new XYCellSizeStruct(gridWidth, gridHeight));
			LayoutElement component = base.GetComponent<LayoutElement>();
			if (component != null)
			{
				component.minWidth = (float)cellPixelSize.X;
				component.minHeight = (float)cellPixelSize.Y;
			}
			this.rectTransform_1.sizeDelta = cellPixelSize;
			this.MagnifyIfPossible();
		}

		// Token: 0x0600FE1F RID: 65055 RVA: 0x00224019 File Offset: 0x00222219
		public void method_2()
		{
			this.PrepareItems();
			this.method_7();
			this.method_3();
		}

		// Token: 0x0600FE20 RID: 65056 RVA: 0x006057D0 File Offset: 0x006039D0
		public virtual void PrepareItems()
		{
			foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in this.Grid.ContainedItems)
			{
				Item item;
				LocationInGrid locationInGrid;
				keyValuePair.Deconstruct(out item, out locationInGrid);
				Item item2 = item;
				LocationInGrid location = locationInGrid;
				if (this._filterPanel != null && this._itemController.SearchController.IsItemKnown(item2, item2.Parent))
				{
					this._filterPanel.RegisterItem(item2);
				}
				if (!this.IsMagnified)
				{
					this.method_4(item2, location, this.itemUiContext_0, null);
				}
			}
		}

		// Token: 0x0600FE21 RID: 65057 RVA: 0x00605878 File Offset: 0x00603A78
		public void method_3()
		{
			foreach (GEventArgs1 geventArgs in this.iitemOwner_0.SelectEvents(null))
			{
				GEventArgs2 geventArgs2 = geventArgs as GEventArgs2;
				if (geventArgs2 != null)
				{
					GridView.Class3333 @class = new GridView.Class3333();
					@class.gridView_0 = this;
					if (geventArgs2.To.Container == this.Grid)
					{
						@class.gridItemAddress = (GClass3393)geventArgs2.To;
						ItemView itemView = this.method_10(geventArgs2.Item, new Predicate<ItemView>(@class.method_0));
						if (itemView == null)
						{
							itemView = this.method_4(geventArgs2.Item, @class.gridItemAddress.LocationInGrid, this.itemUiContext_0, geventArgs2.To.GetOwnerOrNull());
						}
						itemView.IsBeingAdded.Value = true;
					}
				}
				else
				{
					GEventArgs3 geventArgs3 = geventArgs as GEventArgs3;
					if (geventArgs3 != null)
					{
						GridView.Class3334 class2 = new GridView.Class3334();
						class2.gridView_0 = this;
						if (geventArgs3.From.Container == this.Grid)
						{
							class2.gridItemAddress = (GClass3393)geventArgs3.From;
							ItemView itemView2 = this.method_10(geventArgs3.Item, new Predicate<ItemView>(class2.method_0));
							if (itemView2 == null)
							{
								itemView2 = this.method_4(geventArgs3.Item, class2.gridItemAddress.LocationInGrid, this.itemUiContext_0, null);
							}
							itemView2.IsBeingRemoved.Value = true;
						}
					}
					else
					{
						GEventArgs13 geventArgs4 = geventArgs as GEventArgs13;
						if (geventArgs4 != null)
						{
							ItemView itemView3 = this.method_10(geventArgs4.Item, null);
							if (itemView3 != null)
							{
								itemView3.IsBeingDrained.Value = true;
							}
						}
						else
						{
							GEventArgs6 geventArgs5 = geventArgs as GEventArgs6;
							if (geventArgs5 != null)
							{
								ItemView itemView4 = this.method_10(geventArgs5.Item, null);
								if (itemView4 != null)
								{
									itemView4.SetBeingExaminedState(geventArgs5);
								}
							}
							else
							{
								GEventArgs7 geventArgs6 = geventArgs as GEventArgs7;
								if (geventArgs6 != null)
								{
									ItemView itemView5 = this.method_10(geventArgs6.TargetItem, null);
									if (itemView5 != null)
									{
										itemView5.SetLoadMagazineStatus(geventArgs6);
									}
									ItemView itemView6 = this.method_10(geventArgs6.Item, null);
									if (itemView6 != null)
									{
										itemView6.SetLoadAmmoStatus(geventArgs6);
									}
								}
								else
								{
									GEventArgs8 geventArgs7 = geventArgs as GEventArgs8;
									if (geventArgs7 != null)
									{
										ItemView itemView7 = this.method_10(geventArgs7.FromItem, null);
										if (itemView7 != null)
										{
											itemView7.SetUnloadMagazineStatus(geventArgs7);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600FE22 RID: 65058 RVA: 0x0022402D File Offset: 0x0022222D
		public void MagnifyIfPossible()
		{
			this.MagnifyIfPossible(this.rect_0, true).HandleExceptions();
		}

		// Token: 0x0600FE23 RID: 65059 RVA: 0x00605B10 File Offset: 0x00603D10
		public Task MagnifyIfPossible(Rect rect, bool force)
		{
			GridView.Struct1222 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gridView_0 = this;
			@struct.rect = rect;
			@struct.force = force;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GridView.Struct1222>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FE24 RID: 65060 RVA: 0x00605B64 File Offset: 0x00603D64
		[UsedImplicitly]
		public void OnDrawGizmos()
		{
			if (!this._drawDebugGizmos)
			{
				return;
			}
			for (int i = 0; i < this.Grid.GridHeight; i++)
			{
				for (int j = 0; j < this.Grid.GridWidth; j++)
				{
					if (this.Grid.Layout[i * this.Grid.GridWidth + j])
					{
						XYCellSizeStruct cellPixelSize = ItemViewFactory.GetCellPixelSize(new XYCellSizeStruct(j, i));
						Vector3 b = new Vector3((float)cellPixelSize.X + 31f, (float)(-(float)cellPixelSize.Y) - 31f);
						Gizmos.DrawIcon(base.transform.position + b, "ray", true);
					}
				}
			}
		}

		// Token: 0x0600FE25 RID: 65061 RVA: 0x00605C18 File Offset: 0x00603E18
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			if (eventArgs.To.Container != this.Grid)
			{
				return;
			}
			Item item = eventArgs.Item;
			GClass3393 gclass = (GClass3393)eventArgs.To;
			switch (eventArgs.Status)
			{
			case CommandStatus.Begin:
				this.method_4(item, gclass.LocationInGrid, this.itemUiContext_0, gclass.GetOwnerOrNull()).IsBeingAdded.Value = true;
				return;
			case CommandStatus.Succeed:
			{
				if (this._filterPanel != null && this._itemController.SearchController.IsItemKnown(item, gclass))
				{
					this._filterPanel.RegisterItem(item);
				}
				ItemView itemView = this.method_10(item, new Predicate<ItemView>(GridView.Class3331.class3331_0.method_3));
				if (itemView != null)
				{
					itemView.IsBeingAdded.Value = false;
					return;
				}
				break;
			}
			case CommandStatus.Failed:
			{
				ItemView itemView2 = this.method_10(item, new Predicate<ItemView>(GridView.Class3331.class3331_0.method_4));
				if (itemView2 != null)
				{
					this.ItemViews.Remove(itemView2.Item.Id);
					itemView2.Kill();
					return;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600FE26 RID: 65062 RVA: 0x00605D50 File Offset: 0x00603F50
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.From.Container != this.Grid)
			{
				return;
			}
			Item item = eventArgs.Item;
			switch (eventArgs.Status)
			{
			case CommandStatus.Begin:
			{
				ItemView itemView = this.method_10(item, null);
				if (itemView != null)
				{
					itemView.IsBeingRemoved.Value = true;
					return;
				}
				break;
			}
			case CommandStatus.Succeed:
			{
				if (this._filterPanel != null)
				{
					this._filterPanel.UnregisterItem(item);
				}
				ItemView itemView2 = this.method_10(item, new Predicate<ItemView>(GridView.Class3331.class3331_0.method_5));
				if (itemView2 != null)
				{
					this.ItemViews.Remove(itemView2.Item.Id);
					itemView2.Kill();
					return;
				}
				break;
			}
			case CommandStatus.Failed:
			{
				ItemView itemView3 = this.method_10(item, new Predicate<ItemView>(GridView.Class3331.class3331_0.method_6));
				if (itemView3 != null)
				{
					itemView3.IsBeingRemoved.Value = false;
					this.DragCancelled();
					return;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600FE27 RID: 65063 RVA: 0x00605E68 File Offset: 0x00604068
		public void OnRefreshItem(GEventArgs18 eventArgs)
		{
			if (eventArgs.Container != this.Grid)
			{
				return;
			}
			ItemView itemView = this.method_10(eventArgs.Item, null);
			if (itemView == null)
			{
				return;
			}
			LocationInGrid location = this.Grid.ItemCollection[itemView.Item];
			GEventArgs2 geventArgs = this._itemController.SelectEvents<GEventArgs2>(eventArgs.Item).FirstOrDefault<GEventArgs2>();
			if (geventArgs != null)
			{
				GClass3393 gclass = geventArgs.To as GClass3393;
				if (gclass != null)
				{
					if (gclass.Container == this.Grid)
					{
						location = gclass.LocationInGrid;
						goto IL_81;
					}
				}
				return;
			}
			IL_81:
			this.SetItemViewPosition(itemView, location);
		}

		// Token: 0x0600FE28 RID: 65064 RVA: 0x00605F00 File Offset: 0x00604100
		public void SetItemViewPosition(ItemView itemView, LocationInGrid location)
		{
			RectTransform rectTransform = (RectTransform)itemView.transform;
			Vector2 vector = new Vector2(0f, 1f);
			rectTransform.localScale = Vector3.one;
			rectTransform.pivot = vector;
			rectTransform.anchorMin = vector;
			rectTransform.anchorMax = vector;
			rectTransform.localPosition = Vector3.zero;
			rectTransform.anchoredPosition = new Vector2((float)(location.x * 63), (float)(-(float)location.y * 63));
		}

		// Token: 0x0600FE29 RID: 65065 RVA: 0x00605F74 File Offset: 0x00604174
		public ItemView method_4(Item item, LocationInGrid location, ItemUiContext itemUiContext, IItemOwner itemOwner = null)
		{
			ItemView itemView = itemUiContext.CreateItemView(item, this.SourceContext, location.r, this._itemController, itemOwner, this._filterPanel, this, false, true);
			this.method_5(itemView, location);
			itemView.UpdateRemoveError(true);
			return itemView;
		}

		// Token: 0x0600FE2A RID: 65066 RVA: 0x00605FB8 File Offset: 0x006041B8
		public void method_5(ItemView itemView, LocationInGrid location)
		{
			itemView.transform.SetParent(base.transform);
			this.SetItemViewPosition(itemView, location);
			ItemView itemView2;
			if (this.ItemViews.TryGetValue(itemView.Item.Id, out itemView2))
			{
				this.ItemViews.Remove(itemView2.Item.Id);
				itemView2.Kill();
			}
			this.ItemViews.Add(itemView.Item.Id, itemView);
		}

		// Token: 0x0600FE2B RID: 65067 RVA: 0x00224041 File Offset: 0x00222241
		public void method_6()
		{
			if (!this._highlightPanel.gameObject.activeSelf)
			{
				this._highlightPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600FE2C RID: 65068 RVA: 0x00224066 File Offset: 0x00222266
		public void method_7()
		{
			this._highlightPanel.gameObject.SetActive(false);
		}

		// Token: 0x0600FE2D RID: 65069 RVA: 0x0060602C File Offset: 0x0060422C
		public virtual Color GetHighlightColor(ItemContextClass itemContext, GStruct153 possibleOperation, [CanBeNull] ItemContextAbstractClass targetItemContext)
		{
			if (possibleOperation.Failed)
			{
				return GridView.InvalidOperationColor;
			}
			if (possibleOperation.Value is GClass3411 || possibleOperation.Value is GClass3427)
			{
				return GridView.ValidMoveColor;
			}
			if (possibleOperation.Value is GClass3417 || possibleOperation.Value is GClass3424 || possibleOperation.Value is GClass3425)
			{
				return GridView.color_1;
			}
			if (possibleOperation.Value is GClass3426)
			{
				return GridView.color_0;
			}
			return GridView.InvalidOperationColor;
		}

		// Token: 0x0600FE2E RID: 65070 RVA: 0x006060B0 File Offset: 0x006042B0
		public void HighlightItemViewPosition(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, bool preview)
		{
			if (preview)
			{
				return;
			}
			GStruct153 gstruct;
			this.CanAccept(itemContext, targetItemContext, out gstruct);
			this.method_6();
			InventoryError inventoryError = gstruct.Error as InventoryError;
			if (inventoryError is MagazineItemClass.GClass1590)
			{
				MagazineItemClass magazineItemClass = this.method_8(targetItemContext) as MagazineItemClass;
				if (magazineItemClass != null)
				{
					this._itemController.StrictCheckMagazine(magazineItemClass, true, 0, false, true);
					magazineItemClass.RaiseRefreshEvent(false, true);
				}
			}
			if (targetItemContext != null)
			{
				targetItemContext.InventoryError = inventoryError;
			}
			if (!(inventoryError is GClass1553) && !(inventoryError is GClass1557) && !(inventoryError is StashGridClass.GClass1543) && !(inventoryError is StashGridClass.GClass1542) && !(inventoryError is InteractionsHandlerClass.GClass1592) && !(inventoryError is Slot.GClass1579) && !(inventoryError is GClass1550) && !(inventoryError is GClass1549))
			{
				InteractionsHandlerClass.GClass1591 gclass = inventoryError as InteractionsHandlerClass.GClass1591;
				if (gclass == null)
				{
					if (inventoryError != null)
					{
						InventoryError error = inventoryError;
						this.itemUiContext_0.Tooltip.ShowInventoryError(error);
					}
				}
				else
				{
					GInterface415 ginterface = this._itemController as GInterface415;
					if (ginterface != null && ginterface.HasKnownMalfunction(gclass.Weapon))
					{
						ginterface.ExamineMalfunction(gclass.Weapon, false);
					}
					this.itemUiContext_0.Tooltip.ShowInventoryError(gclass);
				}
			}
			else if (this.itemUiContext_0.Tooltip.isActiveAndEnabled)
			{
				this.itemUiContext_0.Tooltip.Close();
			}
			if (gstruct.Succeeded)
			{
				GInterface427 ginterface2 = gstruct.Value as GInterface427;
				if (ginterface2 != null && ginterface2.ItemsDestroyRequired)
				{
					this.itemUiContext_0.Tooltip.ShowWarning(new GClass1583(itemContext.Item, ginterface2.ItemsToDestroy));
				}
			}
			this._highlightPanel.color = this.GetHighlightColor(itemContext, gstruct, targetItemContext);
			RectTransform rectTransform = this._highlightPanel.rectTransform;
			rectTransform.localScale = Vector3.one;
			rectTransform.pivot = new Vector2(0f, 1f);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(0f, 1f);
			rectTransform.localPosition = Vector3.zero;
			XYCellSizeStruct xycellSizeStruct = itemContext.Item.CalculateRotatedSize(itemContext.ItemRotation);
			LocationInGrid locationInGrid = this.CalculateItemLocation(itemContext);
			int num = locationInGrid.x;
			int num2 = locationInGrid.y;
			int num3 = num + xycellSizeStruct.X;
			int num4 = num2 + xycellSizeStruct.Y;
			num = Mathf.Clamp(num, 0, this.Grid.GridWidth);
			num2 = Mathf.Clamp(num2, 0, this.Grid.GridHeight);
			num3 = Mathf.Clamp(num3, 0, this.Grid.GridWidth);
			num4 = Mathf.Clamp(num4, 0, this.Grid.GridHeight);
			rectTransform.anchoredPosition = new Vector2((float)(num * 63), (float)(-(float)num2 * 63));
			rectTransform.sizeDelta = new Vector2((float)((num3 - num) * 63), (float)((num4 - num2) * 63));
		}

		// Token: 0x0600FE2F RID: 65071 RVA: 0x00606374 File Offset: 0x00604574
		public virtual bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
		{
			if (!this.SourceContext.IsDropAvailable(itemContext))
			{
				operation = new GClass1550(itemContext.Item);
				return false;
			}
			operation = default(GStruct153);
			if (this.Grid == null)
			{
				return false;
			}
			if (this._nonInteractable)
			{
				return false;
			}
			Item item = itemContext.Item;
			LocationInGrid locationInGrid = itemContext.IgnoreLocation ? this.Grid.FindFreeSpace(item) : this.CalculateItemLocation(itemContext);
			Item item2 = this.method_8(targetItemContext);
			GClass3393 gclass = this.Grid.CreateItemAddress(locationInGrid);
			ItemAddress itemAddress = itemContext.ItemAddress;
			if (itemAddress == null)
			{
				return false;
			}
			if (targetItemContext != null && !targetItemContext.ModificationAvailable)
			{
				operation = new StashGridClass.GClass1547(this.Grid);
				return false;
			}
			if (itemAddress.Container == this.Grid && this.Grid.GetItemLocation(item) == locationInGrid)
			{
				return false;
			}
			bool partialTransferOnly = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			if (item.CheckAction(gclass).Failed)
			{
				return false;
			}
			if (this.SourceContext.RotationLock != null && itemContext.ItemRotation != this.SourceContext.RotationLock.Value)
			{
				return false;
			}
			operation = ((item2 != null) ? this._itemController.ExecutePossibleAction(itemContext, item2, partialTransferOnly, true) : this._itemController.ExecutePossibleAction(itemContext, gclass, partialTransferOnly, true));
			return operation.Succeeded;
		}

		// Token: 0x0600FE30 RID: 65072 RVA: 0x00224079 File Offset: 0x00222279
		public void DisableHighlight()
		{
			if (this.itemUiContext_0 != null && this.itemUiContext_0.Tooltip.isActiveAndEnabled)
			{
				this.itemUiContext_0.Tooltip.Close();
			}
			this.method_7();
		}

		// Token: 0x0600FE31 RID: 65073 RVA: 0x006064E8 File Offset: 0x006046E8
		public LocationInGrid CalculateItemLocation(ItemContextClass itemContext)
		{
			RectTransform rectTransform = base.transform.RectTransform();
			Vector2 size = rectTransform.rect.size;
			Vector2 pivot = rectTransform.pivot;
			Vector2 b = size * pivot;
			Vector2 vector = rectTransform.InverseTransformPoint(itemContext.ItemPosition);
			vector += b;
			XYCellSizeStruct xycellSizeStruct = itemContext.Item.CalculateRotatedSize(itemContext.ItemRotation);
			vector /= 63f;
			vector.y = (float)this.Grid.GridHeight - vector.y;
			vector.y -= (float)xycellSizeStruct.Y;
			return new LocationInGrid(Mathf.Clamp(Mathf.RoundToInt(vector.x), 0, this.Grid.GridWidth), Mathf.Clamp(Mathf.RoundToInt(vector.y), 0, this.Grid.GridHeight), itemContext.ItemRotation);
		}

		// Token: 0x0600FE32 RID: 65074 RVA: 0x002240B1 File Offset: 0x002222B1
		public Item method_8(ItemContextAbstractClass targetItemContext)
		{
			if (targetItemContext != null && targetItemContext.Searched)
			{
				return targetItemContext.Item;
			}
			return null;
		}

		// Token: 0x0600FE33 RID: 65075 RVA: 0x002240C6 File Offset: 0x002222C6
		public void DragStarted()
		{
		}

		// Token: 0x0600FE34 RID: 65076 RVA: 0x002240C8 File Offset: 0x002222C8
		public void DragCancelled()
		{
		}

		// Token: 0x0600FE35 RID: 65077 RVA: 0x006065CC File Offset: 0x006047CC
		public bool CanDrag(ItemContextAbstractClass itemContext)
		{
			return itemContext.DragAvailable && !this.iitemOwner_0.Locked && itemContext.Item.CheckAction(null).Succeeded;
		}

		// Token: 0x0600FE36 RID: 65078 RVA: 0x00606604 File Offset: 0x00604804
		public virtual Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			GridView.Struct1220 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gridView_0 = this;
			@struct.itemContext = itemContext;
			@struct.targetItemContext = targetItemContext;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GridView.Struct1220>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FE37 RID: 65079 RVA: 0x00606658 File Offset: 0x00604858
		public Task<GStruct153> method_9(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, bool ctrlPressed)
		{
			GridView.Struct1221 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct153>.Create();
			@struct.gridView_0 = this;
			@struct.itemContext = itemContext;
			@struct.targetItemContext = targetItemContext;
			@struct.ctrlPressed = ctrlPressed;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GridView.Struct1221>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FE38 RID: 65080 RVA: 0x006066B4 File Offset: 0x006048B4
		[CanBeNull]
		public ItemView method_10(Item item, Predicate<ItemView> predicate = null)
		{
			GridView.Class3337 @class = new GridView.Class3337();
			@class.item = item;
			@class.predicate = predicate;
			return this.ItemViews.Values.FirstOrDefault(new Func<ItemView, bool>(@class.method_0));
		}

		// Token: 0x0600FE39 RID: 65081 RVA: 0x006066F4 File Offset: 0x006048F4
		public override void Close()
		{
			base.Close();
			foreach (ItemView itemView in this.ItemViews.Values)
			{
				itemView.Kill();
			}
			this.ItemViews.Clear();
			this.iitemOwner_0 = null;
			this._itemController = null;
			this.itemUiContext_0 = null;
			this.SourceContext = null;
			this.Grid = null;
		}

		// Token: 0x0600FE3C RID: 65084 RVA: 0x00606808 File Offset: 0x00604A08
		[CompilerGenerated]
		public static int smethod_0(MagazineItemClass mag, AmmoItemClass ammo)
		{
			int num = mag.MaxCount - mag.Count;
			if (ammo.StackObjectsCount <= num)
			{
				return ammo.StackObjectsCount;
			}
			return num;
		}

		// Token: 0x0600FE3D RID: 65085 RVA: 0x00606834 File Offset: 0x00604A34
		[CompilerGenerated]
		public static int smethod_1(Weapon weapon, AmmoItemClass ammo)
		{
			int freeChamberSlotsCount = weapon.FreeChamberSlotsCount;
			if (ammo.StackObjectsCount <= freeChamberSlotsCount)
			{
				return ammo.StackObjectsCount;
			}
			return freeChamberSlotsCount;
		}

		// Token: 0x0600FE3E RID: 65086 RVA: 0x002240DD File Offset: 0x002222DD
		[CompilerGenerated]
		public void method_11()
		{
			this.itemUiContext_0.SplitDialog.Hide();
		}

		// Token: 0x0600FE3F RID: 65087 RVA: 0x002240EF File Offset: 0x002222EF
		[CompilerGenerated]
		public void method_12()
		{
			this.itemUiContext_0.SplitDialog.Hide();
		}

		// Token: 0x0600FE40 RID: 65088 RVA: 0x0060685C File Offset: 0x00604A5C
		[CompilerGenerated]
		public Task method_13(IRaiseEvents operationResult)
		{
			TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
			this._itemController.RunNetworkTransaction(operationResult, new Callback(taskCompletionSource.SetResult));
			return taskCompletionSource.Task;
		}

		// Token: 0x0400C334 RID: 49972
		[SerializeField]
		private Image _highlightPanel;

		// Token: 0x0400C335 RID: 49973
		[SerializeField]
		private bool _nonInteractable;

		// Token: 0x0400C336 RID: 49974
		[SerializeField]
		private bool _isAsyncAllowed;

		// Token: 0x0400C337 RID: 49975
		[SerializeField]
		private FilterPanel _filterPanel;

		// Token: 0x0400C338 RID: 49976
		[SerializeField]
		private bool _drawDebugGizmos;

		// Token: 0x0400C339 RID: 49977
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C33A RID: 49978
		private bool bool_0;

		// Token: 0x0400C33B RID: 49979
		[NonSerialized]
		public StashGridClass Grid;

		// Token: 0x0400C33C RID: 49980
		protected readonly Dictionary<string, ItemView> ItemViews = new Dictionary<string, ItemView>();

		// Token: 0x0400C33D RID: 49981
		private IItemOwner iitemOwner_0;

		// Token: 0x0400C33E RID: 49982
		protected TraderControllerClass _itemController;

		// Token: 0x0400C33F RID: 49983
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C340 RID: 49984
		private GStruct423? nullable_0;

		// Token: 0x0400C341 RID: 49985
		[NonSerialized]
		private RectTransform rectTransform_1;

		// Token: 0x0400C342 RID: 49986
		protected static readonly Color InvalidOperationColor = new Color(0.68f, 0f, 0f, 0.57f);

		// Token: 0x0400C343 RID: 49987
		protected static readonly Color ValidMoveColor = new Color(0.06f, 0.38f, 0.06f, 0.57f);

		// Token: 0x0400C344 RID: 49988
		private static readonly Color color_0 = new Color(0f, 0.16f, 0.48f, 0.57f);

		// Token: 0x0400C345 RID: 49989
		private static readonly Color color_1 = new Color(0.69f, 0.66f, 0f, 0.57f);

		// Token: 0x0400C346 RID: 49990
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400C347 RID: 49991
		private Rect rect_0;

		// Token: 0x0400C348 RID: 49992
		private XYCellSizeStruct xYCellSizeStruct;

		// Token: 0x0200375C RID: 14172
		[CompilerGenerated]
		[Serializable]
		public class Class3331
		{
			// Token: 0x060154A0 RID: 87200 RVA: 0x0025F6E9 File Offset: 0x0025D8E9
			public bool method_0(ItemView iv)
			{
				return !iv.IsSearched;
			}

			// Token: 0x060154A1 RID: 87201 RVA: 0x0025F6F4 File Offset: 0x0025D8F4
			public Item method_1(KeyValuePair<Item, LocationInGrid> elem)
			{
				return elem.Key;
			}

			// Token: 0x060154A2 RID: 87202 RVA: 0x0025F6FD File Offset: 0x0025D8FD
			public LocationInGrid method_2(KeyValuePair<Item, LocationInGrid> elem)
			{
				return elem.Value;
			}

			// Token: 0x060154A3 RID: 87203 RVA: 0x0025F706 File Offset: 0x0025D906
			public bool method_3(ItemView view)
			{
				return view.IsBeingAdded.Value;
			}

			// Token: 0x060154A4 RID: 87204 RVA: 0x0025F713 File Offset: 0x0025D913
			public bool method_4(ItemView view)
			{
				return view.IsBeingAdded.Value;
			}

			// Token: 0x060154A5 RID: 87205 RVA: 0x0025F720 File Offset: 0x0025D920
			public bool method_5(ItemView view)
			{
				return view.IsBeingRemoved.Value;
			}

			// Token: 0x060154A6 RID: 87206 RVA: 0x0025F72D File Offset: 0x0025D92D
			public bool method_6(ItemView view)
			{
				return view.IsBeingRemoved.Value;
			}

			// Token: 0x04012052 RID: 73810
			public static readonly GridView.Class3331 class3331_0 = new GridView.Class3331();

			// Token: 0x04012053 RID: 73811
			public static Predicate<ItemView> predicate_0;

			// Token: 0x04012054 RID: 73812
			public static Func<KeyValuePair<Item, LocationInGrid>, Item> func_0;

			// Token: 0x04012055 RID: 73813
			public static Func<KeyValuePair<Item, LocationInGrid>, LocationInGrid> func_1;

			// Token: 0x04012056 RID: 73814
			public static Predicate<ItemView> predicate_1;

			// Token: 0x04012057 RID: 73815
			public static Predicate<ItemView> predicate_2;

			// Token: 0x04012058 RID: 73816
			public static Predicate<ItemView> predicate_3;

			// Token: 0x04012059 RID: 73817
			public static Predicate<ItemView> predicate_4;
		}

		// Token: 0x0200375D RID: 14173
		[CompilerGenerated]
		public class Class3332
		{
			// Token: 0x060154A8 RID: 87208 RVA: 0x0025F742 File Offset: 0x0025D942
			public void method_0()
			{
				this.itemOwner.UnregisterView(this.gridView_0);
			}

			// Token: 0x060154A9 RID: 87209 RVA: 0x0025F755 File Offset: 0x0025D955
			public void method_1()
			{
				this.gridView_0.Grid.OnResize -= this.gridView_0.method_1;
			}

			// Token: 0x060154AA RID: 87210 RVA: 0x0025F778 File Offset: 0x0025D978
			public void method_2()
			{
				CancellationTokenSource cancellationTokenSource_ = this.gridView_0.cancellationTokenSource_0;
				if (cancellationTokenSource_ == null)
				{
					return;
				}
				cancellationTokenSource_.Cancel();
			}

			// Token: 0x060154AB RID: 87211 RVA: 0x0025F78F File Offset: 0x0025D98F
			public void method_3()
			{
				this.playerSearchController.OnItemFound -= this.gridView_0.method_0;
			}

			// Token: 0x0401205A RID: 73818
			public IItemOwner itemOwner;

			// Token: 0x0401205B RID: 73819
			public GridView gridView_0;

			// Token: 0x0401205C RID: 73820
			public IPlayerSearchController playerSearchController;
		}

		// Token: 0x0200375E RID: 14174
		[CompilerGenerated]
		public class Class3333
		{
			// Token: 0x060154AD RID: 87213 RVA: 0x0025F7B5 File Offset: 0x0025D9B5
			public bool method_0(ItemView x)
			{
				return this.gridView_0.Grid.GetItemLocation(x.Item) == this.gridItemAddress.LocationInGrid;
			}

			// Token: 0x0401205D RID: 73821
			public GClass3393 gridItemAddress;

			// Token: 0x0401205E RID: 73822
			public GridView gridView_0;
		}

		// Token: 0x0200375F RID: 14175
		[CompilerGenerated]
		public class Class3334
		{
			// Token: 0x060154AF RID: 87215 RVA: 0x0025F7E5 File Offset: 0x0025D9E5
			public bool method_0(ItemView x)
			{
				return this.gridView_0.Grid.GetItemLocation(x.Item) == this.gridItemAddress.LocationInGrid;
			}

			// Token: 0x0401205F RID: 73823
			public GClass3393 gridItemAddress;

			// Token: 0x04012060 RID: 73824
			public GridView gridView_0;
		}

		// Token: 0x02003760 RID: 14176
		[CompilerGenerated]
		public class Class3335
		{
			// Token: 0x060154B1 RID: 87217 RVA: 0x0025F815 File Offset: 0x0025DA15
			public ItemContextClass method_0(Item item)
			{
				return new ItemContextClass(this.itemContext, item);
			}

			// Token: 0x04012061 RID: 73825
			public ItemContextClass itemContext;
		}

		// Token: 0x02003761 RID: 14177
		[CompilerGenerated]
		public class Class3336
		{
			// Token: 0x060154B3 RID: 87219 RVA: 0x0025F82B File Offset: 0x0025DA2B
			public void method_0(int count)
			{
				this.gridView_0.itemUiContext_0.SplitDialog.Hide();
				this.<splitResult>5__2.ExecuteWithNewCount(this.gridView_0._itemController, count);
			}

			// Token: 0x060154B4 RID: 87220 RVA: 0x0025F859 File Offset: 0x0025DA59
			public void method_1(int count)
			{
				this.gridView_0.itemUiContext_0.SplitDialog.Hide();
				this.gridView_0._itemController.TryRunNetworkTransaction(this.<transferResult>5__3.ExecuteWithNewCount(count, true), null);
			}

			// Token: 0x04012062 RID: 73826
			public GClass3424 <splitResult>5__2;

			// Token: 0x04012063 RID: 73827
			public GClass3425 <transferResult>5__3;

			// Token: 0x04012064 RID: 73828
			public GridView gridView_0;
		}

		// Token: 0x02003762 RID: 14178
		[CompilerGenerated]
		public class Class3337
		{
			// Token: 0x060154B6 RID: 87222 RVA: 0x0025F89C File Offset: 0x0025DA9C
			public bool method_0(ItemView view)
			{
				if (view.Item == this.item)
				{
					Predicate<ItemView> predicate = this.predicate;
					return predicate == null || predicate(view);
				}
				return false;
			}

			// Token: 0x04012065 RID: 73829
			public Item item;

			// Token: 0x04012066 RID: 73830
			public Predicate<ItemView> predicate;
		}
	}
}
