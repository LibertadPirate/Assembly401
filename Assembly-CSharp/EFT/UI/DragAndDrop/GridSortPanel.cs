using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002015 RID: 8213
	public class GridSortPanel : MonoBehaviour
	{
		// Token: 0x0600FED4 RID: 65236 RVA: 0x0022480E File Offset: 0x00222A0E
		public void SetUnlockStatus(bool value)
		{
			this._canvasGroup.SetUnlockStatus(value, true);
		}

		// Token: 0x0600FED5 RID: 65237 RVA: 0x0022481D File Offset: 0x00222A1D
		public void Awake()
		{
			this._button.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600FED6 RID: 65238 RVA: 0x0022483B File Offset: 0x00222A3B
		public void Show(InventoryController controller, CompoundItem item)
		{
			this.inventoryController_0 = controller;
			this.compoundItem_0 = item;
		}

		// Token: 0x0600FED7 RID: 65239 RVA: 0x00608DD4 File Offset: 0x00606FD4
		public void method_0()
		{
			EventSystem.current.SetSelectedGameObject(null);
			if (this.bool_0)
			{
				return;
			}
			ItemUiContext.Instance.ShowMessageWindow("UI/Inventory/SortAcceptConfirmation".Localized(null), new Action(this.method_1), new Action(GridSortPanel.Class3347.class3347_0.method_0), null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x0600FED8 RID: 65240 RVA: 0x0022484B File Offset: 0x00222A4B
		public void method_1()
		{
			this.method_2().HandleExceptions();
		}

		// Token: 0x0600FED9 RID: 65241 RVA: 0x00608E44 File Offset: 0x00607044
		public Task method_2()
		{
			GridSortPanel.Struct1224 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gridSortPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GridSortPanel.Struct1224>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FEDA RID: 65242 RVA: 0x00224858 File Offset: 0x00222A58
		public void method_3(bool inProgress)
		{
			this.bool_0 = inProgress;
			if (this == null)
			{
				return;
			}
			this._loaderPanel.SetActive(inProgress);
			if (inProgress)
			{
				this._loaderPanel.transform.SetAsLastSibling();
			}
		}

		// Token: 0x0400C3A9 RID: 50089
		private const string string_0 = "UI/Inventory/SortAcceptConfirmation";

		// Token: 0x0400C3AA RID: 50090
		[SerializeField]
		private Button _button;

		// Token: 0x0400C3AB RID: 50091
		[SerializeField]
		private GameObject _loaderPanel;

		// Token: 0x0400C3AC RID: 50092
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C3AD RID: 50093
		private bool bool_0;

		// Token: 0x0400C3AE RID: 50094
		private InventoryController inventoryController_0;

		// Token: 0x0400C3AF RID: 50095
		private CompoundItem compoundItem_0;

		// Token: 0x02003771 RID: 14193
		[CompilerGenerated]
		[Serializable]
		public class Class3347
		{
			// Token: 0x060154E0 RID: 87264 RVA: 0x0025FAD5 File Offset: 0x0025DCD5
			public void method_0()
			{
			}

			// Token: 0x040120A3 RID: 73891
			public static readonly GridSortPanel.Class3347 class3347_0 = new GridSortPanel.Class3347();

			// Token: 0x040120A4 RID: 73892
			public static Action action_0;
		}
	}
}
