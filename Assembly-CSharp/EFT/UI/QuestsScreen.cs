using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EFA RID: 7930
	public class QuestsScreen : UIElement
	{
		// Token: 0x0600F3CF RID: 62415 RVA: 0x0021C0C8 File Offset: 0x0021A2C8
		public void Show(ISession backendSession, InventoryController inventoryController, AbstractQuestControllerClass questController, TraderClass trader)
		{
			base.ShowGameObject();
			this._questsListView.Show(backendSession, inventoryController, questController, trader, this._questView);
		}

		// Token: 0x0600F3D0 RID: 62416 RVA: 0x0021C0E6 File Offset: 0x0021A2E6
		public override void Close()
		{
			this._questsListView.Close();
			this._questView.Close();
			base.Close();
		}

		// Token: 0x0400BACD RID: 47821
		[SerializeField]
		private QuestView _questView;

		// Token: 0x0400BACE RID: 47822
		[SerializeField]
		private QuestsListView _questsListView;
	}
}
