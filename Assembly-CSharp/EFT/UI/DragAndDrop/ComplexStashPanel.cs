using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002001 RID: 8193
	[UsedImplicitly]
	public class ComplexStashPanel : UIElement
	{
		// Token: 0x0600FDDB RID: 64987 RVA: 0x00604764 File Offset: 0x00602964
		public void Show(InventoryController inventoryController, ItemContextAbstractClass equipmentContext, InventoryEquipment equipment, SkillManager skills, InsuranceCompanyClass insurance, ItemUiContext itemUiContext)
		{
			this.inventoryController_0 = inventoryController;
			this.inventoryEquipment_0 = equipment;
			this.itemContextAbstractClass = equipmentContext;
			this.skillManager_0 = skills;
			this.insuranceCompanyClass = insurance;
			this.itemUiContext_0 = itemUiContext;
			base.ShowGameObject();
			IItemOwner owner = this.inventoryEquipment_0.Parent.GetOwner();
			this._containerName.text = owner.ContainerName;
			this._containerNamePanel.SetActive(owner != this.inventoryController_0);
			this._complexPanel.SetActive(true);
			this._containersPanel.Show(this.itemContextAbstractClass, this.inventoryEquipment_0, this.inventoryController_0, this.skillManager_0, this.insuranceCompanyClass, true);
			this.equipmentTab_0 = UnityEngine.Object.Instantiate<EquipmentTab>(this._equipmentPanelSource, this._lootPanel, false);
			this.equipmentTab_0.transform.SetAsFirstSibling();
			this.equipmentTab_0.Show(this.itemContextAbstractClass, this.inventoryEquipment_0, this.inventoryController_0, this.skillManager_0, this.insuranceCompanyClass, true);
			this.itemUiContext_0.RegisterView(this.itemContextAbstractClass);
			this.UI.AddDisposable(new Action(this.method_0));
			this._complexGridName.text = "LOOT".Localized(null);
		}

		// Token: 0x0600FDDC RID: 64988 RVA: 0x006048A4 File Offset: 0x00602AA4
		public override void Close()
		{
			if (this._complexPanel.activeSelf)
			{
				this._complexPanel.SetActive(false);
			}
			if (this.equipmentTab_0 != null)
			{
				this.equipmentTab_0.Hide();
				UnityEngine.Object.DestroyImmediate(this.equipmentTab_0.gameObject);
				this.equipmentTab_0 = null;
			}
			this._containersPanel.Close();
			base.Close();
		}

		// Token: 0x0600FDDD RID: 64989 RVA: 0x00223C6F File Offset: 0x00221E6F
		public void UnConfigure()
		{
			this.inventoryController_0 = null;
			this.inventoryEquipment_0 = null;
			this.itemContextAbstractClass = null;
			this.skillManager_0 = null;
			this.insuranceCompanyClass = null;
			this.itemUiContext_0 = null;
		}

		// Token: 0x0600FDDF RID: 64991 RVA: 0x00223CA3 File Offset: 0x00221EA3
		[CompilerGenerated]
		public void method_0()
		{
			this.itemUiContext_0.UnregisterView(this.itemContextAbstractClass);
		}

		// Token: 0x0400C31F RID: 49951
		[SerializeField]
		private TMP_Text _complexGridName;

		// Token: 0x0400C320 RID: 49952
		[SerializeField]
		private Transform _lootPanel;

		// Token: 0x0400C321 RID: 49953
		[SerializeField]
		private ContainersPanel _containersPanel;

		// Token: 0x0400C322 RID: 49954
		[SerializeField]
		private EquipmentTab _equipmentPanelSource;

		// Token: 0x0400C323 RID: 49955
		[SerializeField]
		private GameObject _complexPanel;

		// Token: 0x0400C324 RID: 49956
		[SerializeField]
		private GameObject _containerNamePanel;

		// Token: 0x0400C325 RID: 49957
		[SerializeField]
		private TMP_Text _containerName;

		// Token: 0x0400C326 RID: 49958
		private EquipmentTab equipmentTab_0;

		// Token: 0x0400C327 RID: 49959
		private InventoryController inventoryController_0;

		// Token: 0x0400C328 RID: 49960
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400C329 RID: 49961
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C32A RID: 49962
		private SkillManager skillManager_0;

		// Token: 0x0400C32B RID: 49963
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C32C RID: 49964
		private ItemContextAbstractClass itemContextAbstractClass;
	}
}
