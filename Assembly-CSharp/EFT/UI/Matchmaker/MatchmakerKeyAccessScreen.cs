using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF8 RID: 8184
	public class MatchmakerKeyAccessScreen : MatchmakerEftScreen<GClass3915, MatchmakerKeyAccessScreen>
	{
		// Token: 0x0600FD5B RID: 64859 RVA: 0x00601B68 File Offset: 0x005FFD68
		public void Start()
		{
			DragTrigger dragTrigger = this._previewPanel.GetComponent<DragTrigger>();
			if (dragTrigger == null)
			{
				dragTrigger = this._previewPanel.gameObject.AddComponent<DragTrigger>();
			}
			dragTrigger.onBeginDrag += this.method_7;
			dragTrigger.onEndDrag += this.method_8;
			this.bool_2 = (Mathf.Abs(this._autoRotationSpeed) > 0.01f);
			this._backButton.OnClick.AddListener(new UnityAction(this.method_9));
		}

		// Token: 0x0600FD5C RID: 64860 RVA: 0x00223503 File Offset: 0x00221703
		public void Update()
		{
			if (this.item_0 != null && !this.bool_1 && this.bool_2)
			{
				this._preview.Rotate(this._autoRotationSpeed, 0f, -30f, 30f);
			}
		}

		// Token: 0x0600FD5D RID: 64861 RVA: 0x0022353D File Offset: 0x0022173D
		public override void Show(GClass3915 controller)
		{
			base.Show(controller);
			this.Show(controller.ItemController, controller.RequiredKeys);
		}

		// Token: 0x0600FD5E RID: 64862 RVA: 0x00601BF4 File Offset: 0x005FFDF4
		public void Show(InventoryController itemController, string[] requiredKeys)
		{
			this.ShowGameObject(false);
			string text = requiredKeys.FirstOrDefault<string>();
			if (text != null)
			{
				this.item_0 = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), text, null);
			}
			this.method_5();
			this._preview.Init();
			this._preview.ResetRotator(-1.5f);
			this._previewImage.InitCamera(this._preview.WeaponPreviewCamera);
			this._noKeycardPanel.SetActive(true);
		}

		// Token: 0x0600FD5F RID: 64863 RVA: 0x00601C74 File Offset: 0x005FFE74
		public void method_5()
		{
			if (this.item_0 == null)
			{
				return;
			}
			this._preview.SetupItemPreview(this.item_0, null, null, null, true, null, true);
			this._warningText.text = string.Format("Warning! You don’t have {0}!".Localized(null), this.item_0.Template.NameLocalizationKey.Localized(null));
		}

		// Token: 0x0600FD60 RID: 64864 RVA: 0x00223558 File Offset: 0x00221758
		public override void TranslateAxes(ref float[] axes)
		{
			if (this.bool_1)
			{
				this._preview.Rotate(axes[2] * 2f, -axes[3] * 2f, -30f, 30f);
			}
		}

		// Token: 0x0600FD61 RID: 64865 RVA: 0x0022358C File Offset: 0x0022178C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				this.ScreenController.CloseScreen();
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FD62 RID: 64866 RVA: 0x002235A4 File Offset: 0x002217A4
		public void method_6()
		{
			this.bool_1 = false;
		}

		// Token: 0x0600FD63 RID: 64867 RVA: 0x00601CDC File Offset: 0x005FFEDC
		public override void Close()
		{
			this.method_6();
			this._preview.SetupItemPreview(null, null, null, null, true, null, true);
			this._previewImage.InitCamera(null);
			base.Close();
		}

		// Token: 0x0600FD65 RID: 64869 RVA: 0x002235B5 File Offset: 0x002217B5
		[CompilerGenerated]
		public void method_7(PointerEventData pointerData)
		{
			this.bool_1 = true;
		}

		// Token: 0x0600FD66 RID: 64870 RVA: 0x002235BE File Offset: 0x002217BE
		[CompilerGenerated]
		public void method_8(PointerEventData pointerData)
		{
			this.bool_1 = false;
		}

		// Token: 0x0600FD67 RID: 64871 RVA: 0x002235C7 File Offset: 0x002217C7
		[CompilerGenerated]
		public void method_9()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400C284 RID: 49796
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C285 RID: 49797
		[SerializeField]
		private GameObject _previewPanel;

		// Token: 0x0400C286 RID: 49798
		[SerializeField]
		private WeaponPreview _preview;

		// Token: 0x0400C287 RID: 49799
		[SerializeField]
		private CameraImage _previewImage;

		// Token: 0x0400C288 RID: 49800
		[SerializeField]
		private float _autoRotationSpeed;

		// Token: 0x0400C289 RID: 49801
		[SerializeField]
		private GameObject _noKeycardPanel;

		// Token: 0x0400C28A RID: 49802
		[SerializeField]
		private TMP_Text _warningText;

		// Token: 0x0400C28B RID: 49803
		private bool bool_1;

		// Token: 0x0400C28C RID: 49804
		private bool bool_2;

		// Token: 0x0400C28D RID: 49805
		private Item item_0;
	}
}
