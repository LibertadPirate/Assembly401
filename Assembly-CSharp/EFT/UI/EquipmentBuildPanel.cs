using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EA3 RID: 7843
	[UsedImplicitly]
	public class EquipmentBuildPanel : UIElement
	{
		// Token: 0x170028F2 RID: 10482
		// (get) Token: 0x0600F1CB RID: 61899 RVA: 0x0021A65D File Offset: 0x0021885D
		public IBindableEvent OnShowEquipmentBuilds
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600F1CC RID: 61900 RVA: 0x0021A665 File Offset: 0x00218865
		[UsedImplicitly]
		public void Awake()
		{
			this._presetSaveButton.onClick.AddListener(new UnityAction(this.method_1));
			this._presetLoadButton.onClick.AddListener(new UnityAction(this.bindableEvent_0.Invoke));
		}

		// Token: 0x0600F1CD RID: 61901 RVA: 0x0021A6A4 File Offset: 0x002188A4
		public void Show(EquipmentBuildsStorageClass buildsStorage, InventoryEquipment inventoryEquipment, Profile profile)
		{
			base.ShowGameObject();
			this.equipmentBuildsStorageClass = buildsStorage;
			this.profile_0 = profile;
			this.inventoryEquipment_0 = inventoryEquipment;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this._lastPresetName.text = this.equipmentBuildsStorageClass.LastEquippedPresetName;
		}

		// Token: 0x0600F1CE RID: 61902 RVA: 0x005D8984 File Offset: 0x005D6B84
		public Task method_0()
		{
			EquipmentBuildPanel.Struct1113 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.equipmentBuildPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildPanel.Struct1113>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F1CF RID: 61903 RVA: 0x0021A6E2 File Offset: 0x002188E2
		public void SetEquipmentToSave(InventoryEquipment equipment)
		{
			this.inventoryEquipment_0 = equipment;
		}

		// Token: 0x0600F1D1 RID: 61905 RVA: 0x0021A6FE File Offset: 0x002188FE
		[CompilerGenerated]
		public void method_1()
		{
			this.method_0().HandleExceptions();
		}

		// Token: 0x0400B861 RID: 47201
		[SerializeField]
		private Button _presetSaveButton;

		// Token: 0x0400B862 RID: 47202
		[SerializeField]
		private Button _presetLoadButton;

		// Token: 0x0400B863 RID: 47203
		[SerializeField]
		private TextMeshProUGUI _lastPresetName;

		// Token: 0x0400B864 RID: 47204
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400B865 RID: 47205
		private EquipmentBuildsStorageClass equipmentBuildsStorageClass;

		// Token: 0x0400B866 RID: 47206
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B867 RID: 47207
		private Profile profile_0;

		// Token: 0x0400B868 RID: 47208
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x02003593 RID: 13715
		[CompilerGenerated]
		[Serializable]
		public class Class3022
		{
			// Token: 0x06014F14 RID: 85780 RVA: 0x0025B5EF File Offset: 0x002597EF
			public void method_0()
			{
			}

			// Token: 0x04011A4D RID: 72269
			public static readonly EquipmentBuildPanel.Class3022 class3022_0 = new EquipmentBuildPanel.Class3022();

			// Token: 0x04011A4E RID: 72270
			public static Action action_0;
		}
	}
}
