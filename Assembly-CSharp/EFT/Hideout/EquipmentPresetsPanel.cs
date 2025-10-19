using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001424 RID: 5156
	public class EquipmentPresetsPanel : UIElement
	{
		// Token: 0x0600A58B RID: 42379 RVA: 0x004F1CE0 File Offset: 0x004EFEE0
		public void Show(Inventory inventory, HideoutAreaStashController stashController, ISession session)
		{
			this.UI.Dispose();
			this.hideoutAreaStashController_0 = stashController;
			this.iSession = session;
			List<GClass3682> lowerSuits = GClass2453.GetLowerSuits(session.Profile.Side);
			List<GClass3680> mannequinPoses = GClass2453.GetMannequinPoses(true);
			if (this.hideoutAreaStashController_0.LoadedInventoryEquipment.Count <= 0)
			{
				return;
			}
			this.dictionary_0 = this.iSession.Profile.Hideout.MannequinPoses;
			int num = 0;
			foreach (KeyValuePair<Item, PlayerModelLoader> keyValuePair in stashController.LoadedInventoryEquipment)
			{
				Item item;
				PlayerModelLoader playerModelLoader;
				keyValuePair.Deconstruct(out item, out playerModelLoader);
				Item item2 = item;
				num++;
				MannequinVisualSwitcher mannequinVisualSwitcher = UnityEngine.Object.Instantiate<MannequinVisualSwitcher>(this._mannequinVisualSwitcherTemplate, this._root);
				string titleText = string.Format("Hideout/EquipmentPresetsStand/MannequinTab".Localized(null), num);
				MongoID? selectedPoseItemId = null;
				MongoID value;
				if (this.dictionary_0.TryGetValue(item2.Id, out value))
				{
					selectedPoseItemId = new MongoID?(value);
				}
				GClass3680 selectedMannequinPose = GClass2453.GetSelectedMannequinPose(selectedPoseItemId);
				GClass3682 selectedLowerSuit = GClass2453.GetSelectedLowerSuit(item2.Id, lowerSuits);
				mannequinVisualSwitcher.Show(item2, titleText, new Action<Item, GClass3682>(this.method_1), new Action<Item, GClass3680>(this.method_0), lowerSuits, selectedLowerSuit, mannequinPoses, selectedMannequinPose);
				this.UI.AddDisposable<MannequinVisualSwitcher>(mannequinVisualSwitcher);
			}
		}

		// Token: 0x0600A58C RID: 42380 RVA: 0x001E5DFB File Offset: 0x001E3FFB
		public void method_0(Item equipment, GClass3680 pose)
		{
			this.dictionary_0[equipment.Id] = pose.Id;
			this.hideoutAreaStashController_0.UpdateMannequinPose(equipment, pose.PoseName);
		}

		// Token: 0x0600A58D RID: 42381 RVA: 0x004F1E4C File Offset: 0x004F004C
		public void method_1(Item equipment, GClass3682 suite)
		{
			string @string = PlayerPrefs.GetString(string.Format("MannequinSuit {0} {1}", equipment.Id, suite.MainBodyPart));
			if (suite.MainBodyPartItem.EqualsToString(@string))
			{
				return;
			}
			PlayerPrefs.SetString(string.Format("MannequinSuit {0} {1}", equipment.Id, suite.MainBodyPart), suite.MainBodyPartItem);
			this.hideoutAreaStashController_0.UpdateMannequinCustomization(equipment, suite);
		}

		// Token: 0x0600A58E RID: 42382 RVA: 0x001E5E26 File Offset: 0x001E4026
		public override void Close()
		{
			if (!this.dictionary_0.IsNullOrEmpty<KeyValuePair<string, MongoID>>())
			{
				this.iSession.SetHideoutMannequinPose(this.dictionary_0, null);
			}
			base.Close();
		}

		// Token: 0x0400860B RID: 34315
		[SerializeField]
		private MannequinVisualSwitcher _mannequinVisualSwitcherTemplate;

		// Token: 0x0400860C RID: 34316
		[SerializeField]
		private Transform _root;

		// Token: 0x0400860D RID: 34317
		private HideoutAreaStashController hideoutAreaStashController_0;

		// Token: 0x0400860E RID: 34318
		private ISession iSession;

		// Token: 0x0400860F RID: 34319
		private Dictionary<string, MongoID> dictionary_0;
	}
}
