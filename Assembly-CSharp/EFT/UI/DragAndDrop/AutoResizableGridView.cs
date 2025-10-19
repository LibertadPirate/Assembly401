using System;
using EFT.InventoryLogic;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002004 RID: 8196
	public class AutoResizableGridView : GridView, GInterface499
	{
		// Token: 0x0600FDEB RID: 65003 RVA: 0x00604A08 File Offset: 0x00602C08
		public void FitGridForItem(Item item)
		{
			if (this.Grid == null || item == null)
			{
				return;
			}
			if (!this.Grid.CanStretchVertically && !this.Grid.CanStretchHorizontally)
			{
				return;
			}
			LocationInGrid locationInGrid = this.Grid.FindFreeSpace(item);
			XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
			if (locationInGrid.r == ItemRotation.Vertical)
			{
				ref int ptr = ref xycellSizeStruct.X;
				int y = xycellSizeStruct.Y;
				int x = xycellSizeStruct.X;
				ptr = y;
				xycellSizeStruct.Y = x;
			}
			int gridWidth = this.Grid.GridWidth;
			int gridHeight = this.Grid.GridHeight;
			XYCellSizeStruct xycellSizeStruct2 = new XYCellSizeStruct
			{
				X = (this.Grid.CanStretchHorizontally ? Math.Max(locationInGrid.x + xycellSizeStruct.X, gridWidth) : gridWidth),
				Y = (this.Grid.CanStretchVertically ? Math.Max(locationInGrid.y + xycellSizeStruct.Y, gridHeight) : gridHeight)
			};
			if (xycellSizeStruct2.X > gridWidth || xycellSizeStruct2.Y > gridHeight)
			{
				this.Grid.ClampSize(xycellSizeStruct2.X, xycellSizeStruct2.Y, false);
			}
		}
	}
}
