using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001469 RID: 5225
	[RequireComponent(typeof(QTEController))]
	public class HideoutAreaQTEOverlay : UIScreen, GInterface259
	{
		// Token: 0x0600A75F RID: 42847 RVA: 0x004F6538 File Offset: 0x004F4738
		public void Show(HideoutPlayerOwner player, AreaData areaData, HideoutScreenRear hideoutRear)
		{
			UIEventSystem.Instance.Enable();
			this.areaData_0 = areaData;
			this.hideoutScreenRear_0 = hideoutRear;
			this.hideoutCameraController_0 = hideoutRear.HideoutCameraController;
			this.hideoutPlayerOwner_0 = player;
			if (!HideoutAreaQTEOverlay.QteController)
			{
				HideoutAreaQTEOverlay.QteController = base.GetComponent<QTEController>();
			}
			this.ShowGameObject(false);
		}

		// Token: 0x0600A760 RID: 42848 RVA: 0x001E72FB File Offset: 0x001E54FB
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				if (HideoutAreaQTEOverlay.QteController)
				{
					HideoutAreaQTEOverlay.QteController.Stop();
					HideoutAreaQTEOverlay.QteController = null;
				}
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600A761 RID: 42849 RVA: 0x004F6590 File Offset: 0x004F4790
		public Task SpecialAreaActionSelected(AreaData data, bool wait)
		{
			HideoutAreaQTEOverlay.Struct692 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutAreaQTEOverlay_0 = this;
			@struct.data = data;
			@struct.wait = wait;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaQTEOverlay.Struct692>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A762 RID: 42850 RVA: 0x004F65E4 File Offset: 0x004F47E4
		public void method_2(AreaData area)
		{
			bool flag = area != null;
			if (this.areaData_0 != null)
			{
				if (!flag)
				{
					this.hideoutCameraController_0.SetCameraPosition(this.areaData_0.Template.CameraTimePosition);
				}
				this.areaData_0.SetSelectedStatus(false);
			}
			this.areaData_0 = area;
			if (flag)
			{
				this.areaData_0.SpecialActionCamera.Priority = 100;
				return;
			}
			this.hideoutCameraController_0.AreaSelected = false;
		}

		// Token: 0x0600A763 RID: 42851 RVA: 0x001E7321 File Offset: 0x001E5521
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.LockCursor;
		}

		// Token: 0x0600A764 RID: 42852 RVA: 0x001E7324 File Offset: 0x001E5524
		public override void Close()
		{
			if (this.areaData_0 != null)
			{
				this.areaData_0.SpecialActionCamera.Priority = 0;
			}
			base.Close();
		}

		// Token: 0x04008748 RID: 34632
		private const int int_0 = 100;

		// Token: 0x04008749 RID: 34633
		public static QTEController QteController;

		// Token: 0x0400874A RID: 34634
		private HideoutCameraController hideoutCameraController_0;

		// Token: 0x0400874B RID: 34635
		private AreaData areaData_0;

		// Token: 0x0400874C RID: 34636
		private HideoutScreenRear hideoutScreenRear_0;

		// Token: 0x0400874D RID: 34637
		private HideoutPlayerOwner hideoutPlayerOwner_0;
	}
}
