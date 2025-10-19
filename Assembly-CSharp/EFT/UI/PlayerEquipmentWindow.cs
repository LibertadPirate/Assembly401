using System;
using EFT.InventoryLogic;
using EFT.UI.Health;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F6C RID: 8044
	public class PlayerEquipmentWindow : Window<GClass3836>
	{
		// Token: 0x0600F808 RID: 63496 RVA: 0x005EF008 File Offset: 0x005ED208
		public GClass3836 Show(GroupPlayerDataClass groupPlayer, Profile currentPlayerProfile, InsuranceCompanyClass insuranceCompany)
		{
			this.gclass3836_0 = base.Show();
			LastPlayerStateClass playerVisualRepresentation = groupPlayer.PlayerVisualRepresentation;
			if (playerVisualRepresentation == null)
			{
				throw new Exception("Can't find player visual representation for " + groupPlayer.Info.Nickname);
			}
			GClass1410 info = groupPlayer.Info;
			EMemberCategory selectedMemberCategory = info.SelectedMemberCategory;
			this.gclass3836_0.Init(groupPlayer.AccountId);
			this.inventoryEquipment_0 = playerVisualRepresentation.Equipment;
			if (this.inventoryEquipment_0 == null)
			{
				throw new Exception("Can't find equipment for " + info.Nickname);
			}
			ChatSpecialIconSettings.IconsData dataByMemberCategory = this._iconSettings.GetDataByMemberCategory(selectedMemberCategory);
			EMemberCategory category = EMemberCategory.Default;
			string str = "white";
			if (dataByMemberCategory == null)
			{
				Debug.LogError(string.Format("Can't find game version {0}. Applying default colour", playerVisualRepresentation.Info.SelectedMemberCategory));
			}
			else
			{
				category = dataByMemberCategory.Category;
				str = dataByMemberCategory.IconColor.GetRichTextColor();
			}
			string arg = string.Format(string.Format("<sprite index={0} color=white>", ChatSpecialIconSettings.GetAtlasIconId(category)) + "<color=" + str + ">{0}</color>", info.Nickname);
			base.Caption.SetText(string.Format("PlayerEquipmentWindow/Caption{0}".Localized(null), arg), true);
			InventoryController inventoryController = new InventoryController(currentPlayerProfile, true);
			this.inventoryEquipment_0.CurrentAddress = inventoryController.CreateItemAddress();
			this.gclass3453_0 = new GClass3453(inventoryController.ParentItem, EItemViewType.OtherPlayerProfileSimple);
			this._equipmentPanel.Show(this.gclass3453_0, playerVisualRepresentation.Equipment, inventoryController, null, insuranceCompany, true);
			this._containersPanel.Close();
			this._containersPanel.Show(this.gclass3453_0, playerVisualRepresentation.Equipment, inventoryController, null, insuranceCompany, true);
			this._healthPanel.Show(new GClass2182(playerVisualRepresentation.Info.Health), currentPlayerProfile.Inventory, currentPlayerProfile.Skills);
			return this.gclass3836_0;
		}

		// Token: 0x0600F809 RID: 63497 RVA: 0x005EF1D0 File Offset: 0x005ED3D0
		public override void Close()
		{
			GClass3453 gclass = this.gclass3453_0;
			if (gclass != null)
			{
				gclass.CloseDependentWindows();
			}
			this._equipmentPanel.Close();
			this._containersPanel.Close();
			this._healthPanel.Close();
			this.inventoryEquipment_0 = null;
			GClass3836 gclass2 = this.gclass3836_0;
			if (gclass2 != null)
			{
				gclass2.Close();
			}
			this.gclass3836_0 = null;
			base.Close();
		}

		// Token: 0x0400BE11 RID: 48657
		[SerializeField]
		private EquipmentBuildGear _equipmentPanel;

		// Token: 0x0400BE12 RID: 48658
		[SerializeField]
		private ContainersPanel _containersPanel;

		// Token: 0x0400BE13 RID: 48659
		[SerializeField]
		private HealthParametersPanel _healthPanel;

		// Token: 0x0400BE14 RID: 48660
		[SerializeField]
		private ChatSpecialIconSettings _iconSettings;

		// Token: 0x0400BE15 RID: 48661
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400BE16 RID: 48662
		private GClass3453 gclass3453_0;

		// Token: 0x0400BE17 RID: 48663
		private GClass3836 gclass3836_0;
	}
}
