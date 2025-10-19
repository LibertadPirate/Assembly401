using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.WeaponModding
{
	// Token: 0x02001FD3 RID: 8147
	public class WeaponModdingScreen : ItemObserveScreen<WeaponModdingScreen.GClass3922, WeaponModdingScreen>
	{
		// Token: 0x0600FB36 RID: 64310 RVA: 0x00221AA1 File Offset: 0x0021FCA1
		public override void Awake()
		{
			base.Awake();
			this._allClassesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_15));
		}

		// Token: 0x0600FB37 RID: 64311 RVA: 0x00221AC5 File Offset: 0x0021FCC5
		public override void Show(WeaponModdingScreen.GClass3922 controller)
		{
			this.Show(controller.Item, controller.InventoryController, controller.Collections);
		}

		// Token: 0x0600FB38 RID: 64312 RVA: 0x005FB590 File Offset: 0x005F9790
		public void Show(Item item, InventoryController inventoryController, CompoundItem[] collections)
		{
			this.compoundItem_0 = collections;
			base.Show(item, inventoryController);
			this.UpdateItem(item);
			bool flag = this.Item is Weapon || this.Item is Mod;
			Toggle[] modClassToggles = this.ModClassToggles;
			for (int i = 0; i < modClassToggles.Length; i++)
			{
				modClassToggles[i].gameObject.SetActive(flag);
			}
			this._allClassesToggle.gameObject.SetActive(!flag);
			this._headerLabel.text = ((item is Weapon) ? "WEAPON MODDING".Localized(null) : "ITEM OVERLOOK".Localized(null));
		}

		// Token: 0x0600FB39 RID: 64313 RVA: 0x00221ADF File Offset: 0x0021FCDF
		public override GClass3467 CreateBuildManipulation()
		{
			return new GClass3469(base.InventoryController, this.compoundItem_0);
		}

		// Token: 0x0600FB3A RID: 64314 RVA: 0x005FB634 File Offset: 0x005F9834
		public override void ToggleChangedHandler()
		{
			this.VisibleModClasses = (this._allClassesToggle.gameObject.activeSelf ? (this._allClassesToggle.isOn ? EModClass.All : EModClass.None) : ((this.ModClassToggles[0].isOn ? EModClass.Master : EModClass.None) | (this.ModClassToggles[1].isOn ? EModClass.Functional : EModClass.None) | (this.ModClassToggles[2].isOn ? EModClass.Gear : EModClass.None)));
			foreach (ModdingScreenSlotView moddingScreenSlotView in this.ModIcons.Values)
			{
				moddingScreenSlotView.CheckVisibility(this.VisibleModClasses);
			}
		}

		// Token: 0x0600FB3B RID: 64315 RVA: 0x005FB6F8 File Offset: 0x005F98F8
		public override void CheckForVitalParts()
		{
			this._warningPanel.SetActive(false);
			CompoundItem compoundItem = this.Item as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			Slot slot = compoundItem.MissingVitalParts.LastOrDefault<Slot>();
			if (slot == null)
			{
				return;
			}
			this._warningPanel.SetActive(true);
			this._warningLabel.SetFormatValues(new object[]
			{
				slot.ID.Localized(null)
			});
		}

		// Token: 0x0600FB3C RID: 64316 RVA: 0x00221AF2 File Offset: 0x0021FCF2
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && !this.ScreenController.Closed)
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FB3E RID: 64318 RVA: 0x00221B26 File Offset: 0x0021FD26
		[CompilerGenerated]
		public void method_15(bool x)
		{
			this.ToggleChangedHandler();
			base.UpdatePositions();
		}

		// Token: 0x0400C131 RID: 49457
		[SerializeField]
		private TextMeshProUGUI _headerLabel;

		// Token: 0x0400C132 RID: 49458
		[SerializeField]
		private Toggle _allClassesToggle;

		// Token: 0x0400C133 RID: 49459
		[SerializeField]
		private GameObject _warningPanel;

		// Token: 0x0400C134 RID: 49460
		[SerializeField]
		private LocalizedText _warningLabel;

		// Token: 0x0400C135 RID: 49461
		private CompoundItem[] compoundItem_0;

		// Token: 0x02003701 RID: 14081
		public class GClass3922 : CurrentScreenSingletonClass.GClass3861<WeaponModdingScreen.GClass3922, WeaponModdingScreen>
		{
			// Token: 0x170034D0 RID: 13520
			// (get) Token: 0x06015376 RID: 86902 RVA: 0x0025E838 File Offset: 0x0025CA38
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.WeaponModding;
				}
			}

			// Token: 0x170034D1 RID: 13521
			// (get) Token: 0x06015377 RID: 86903 RVA: 0x0025E83C File Offset: 0x0025CA3C
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06015378 RID: 86904 RVA: 0x0025E83F File Offset: 0x0025CA3F
			public GClass3922(Item item, InventoryController inventoryController, CompoundItem[] collections)
			{
				this.Item = item;
				this.InventoryController = inventoryController;
				this.Collections = collections;
			}

			// Token: 0x04011F1B RID: 73499
			public readonly Item Item;

			// Token: 0x04011F1C RID: 73500
			public readonly InventoryController InventoryController;

			// Token: 0x04011F1D RID: 73501
			public readonly CompoundItem[] Collections;
		}
	}
}
