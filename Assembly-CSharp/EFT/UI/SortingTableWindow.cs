using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E3D RID: 7741
	[UsedImplicitly]
	public class SortingTableWindow : Window<SortingTableWindow.GClass3832>
	{
		// Token: 0x1700289E RID: 10398
		// (get) Token: 0x0600EDAE RID: 60846 RVA: 0x0021752E File Offset: 0x0021572E
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600EDAF RID: 60847 RVA: 0x005C75F8 File Offset: 0x005C57F8
		public SortingTableWindow.GClass3832 Show(ItemContextAbstractClass itemContext, SortingTableItemClass sortingTable, GClass3387 inventoryController, ItemUiContext uiContext)
		{
			SortingTableWindow.GClass3832 result = base.Show();
			this.sortingTableItemClass = sortingTable;
			this.gclass3387_0 = inventoryController;
			this.itemUiContext_0 = uiContext;
			this.itemContextAbstractClass = itemContext;
			this.itemContextAbstractClass.OnCloseDependentWindow += this.Close;
			this.UI.AddDisposable(new Action(this.method_7));
			this.method_2();
			return result;
		}

		// Token: 0x0600EDB0 RID: 60848 RVA: 0x00217531 File Offset: 0x00215731
		public void method_2()
		{
			this.sortingTableItemClass.ClampSize(7, 7);
			this._grid.Show(this.sortingTableItemClass.Grid, this.itemContextAbstractClass, this.gclass3387_0, this.itemUiContext_0, null, true);
		}

		// Token: 0x0600EDB1 RID: 60849 RVA: 0x005C7660 File Offset: 0x005C5860
		public Task<bool> method_3()
		{
			SortingTableWindow.Struct1063 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.sortingTableWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SortingTableWindow.Struct1063>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDB2 RID: 60850 RVA: 0x005C76A4 File Offset: 0x005C58A4
		[UsedImplicitly]
		public void method_4()
		{
			this.RectTransform.CorrectPositionResolution(default(MarginsStruct));
		}

		// Token: 0x0600EDB3 RID: 60851 RVA: 0x0021756A File Offset: 0x0021576A
		public Task<bool> method_5()
		{
			if (this.task_1 == null || this.task_1.IsCompleted)
			{
				this.task_1 = this.method_8();
			}
			return this.task_1;
		}

		// Token: 0x0600EDB4 RID: 60852 RVA: 0x00217593 File Offset: 0x00215793
		public override SortingTableWindow.GClass3832 CreateContext()
		{
			return new SortingTableWindow.GClass3832(this);
		}

		// Token: 0x0600EDB5 RID: 60853 RVA: 0x0021759B File Offset: 0x0021579B
		public void method_6()
		{
			this._grid.Grid.RemoveAll();
			this.sortingTableItemClass.Close();
			base.Close();
		}

		// Token: 0x0600EDB6 RID: 60854 RVA: 0x002175BE File Offset: 0x002157BE
		public override void Close()
		{
			this.method_5().HandleExceptions();
		}

		// Token: 0x0600EDB8 RID: 60856 RVA: 0x002175D3 File Offset: 0x002157D3
		[CompilerGenerated]
		public void method_7()
		{
			this.itemContextAbstractClass.OnCloseDependentWindow -= this.Close;
		}

		// Token: 0x0600EDB9 RID: 60857 RVA: 0x005C76C8 File Offset: 0x005C58C8
		[CompilerGenerated]
		public Task<bool> method_8()
		{
			SortingTableWindow.Struct1062 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.sortingTableWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SortingTableWindow.Struct1062>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDBA RID: 60858 RVA: 0x002175ED File Offset: 0x002157ED
		[CompilerGenerated]
		[DebuggerHidden]
		public void method_9()
		{
			base.Close();
		}

		// Token: 0x0400B4BB RID: 46267
		private const string string_0 = "SortingTable/SellFromSortingTableConfirmation{0}";

		// Token: 0x0400B4BC RID: 46268
		public const string MOVE_FROM_SORTING_TABLE_ERROR = "SortingTable/TransferFromSortingTableError";

		// Token: 0x0400B4BD RID: 46269
		private const int int_0 = 7;

		// Token: 0x0400B4BE RID: 46270
		[SerializeField]
		private GridView _grid;

		// Token: 0x0400B4BF RID: 46271
		[SerializeField]
		private Button _sellAllButton;

		// Token: 0x0400B4C0 RID: 46272
		[SerializeField]
		private CanvasGroup _sellButtonCanvasGroup;

		// Token: 0x0400B4C1 RID: 46273
		[SerializeField]
		private GameObject _blockScreen;

		// Token: 0x0400B4C2 RID: 46274
		private SortingTableItemClass sortingTableItemClass;

		// Token: 0x0400B4C3 RID: 46275
		private GClass3387 gclass3387_0;

		// Token: 0x0400B4C4 RID: 46276
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B4C5 RID: 46277
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B4C6 RID: 46278
		private bool bool_0;

		// Token: 0x0400B4C7 RID: 46279
		private Task<bool> task_1;

		// Token: 0x020034C9 RID: 13513
		public class GClass3832 : GClass3829
		{
			// Token: 0x06014CAA RID: 85162 RVA: 0x00259BB3 File Offset: 0x00257DB3
			public GClass3832()
			{
			}

			// Token: 0x06014CAB RID: 85163 RVA: 0x00259BBB File Offset: 0x00257DBB
			public GClass3832(SortingTableWindow sortingTable)
			{
				this.SortingTableWindow_0 = sortingTable;
			}

			// Token: 0x06014CAC RID: 85164 RVA: 0x006FC940 File Offset: 0x006FAB40
			public Task<bool> TryClose()
			{
				SortingTableWindow.GClass3832.Struct1061 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3832_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<SortingTableWindow.GClass3832.Struct1061>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014CAD RID: 85165 RVA: 0x00259BCA File Offset: 0x00257DCA
			public void CloseForced()
			{
				if (this.SortingTableWindow_0 == null)
				{
					return;
				}
				this.SortingTableWindow_0.method_6();
				this.SortingTableWindow_0 = null;
			}

			// Token: 0x040117AB RID: 71595
			[NonSerialized]
			public SortingTableWindow SortingTableWindow_0;
		}
	}
}
