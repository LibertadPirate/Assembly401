using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Matchmaker;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F6E RID: 8046
	public class RaidInviteWindow : DialogWindow<GClass3834>
	{
		// Token: 0x0600F811 RID: 63505 RVA: 0x005EF32C File Offset: 0x005ED52C
		public GClass3834 Show(GInterface225<RaidSettings> session, GroupPlayerDataClass player, RaidSettings raidSettings, GClass3388 inventoryController)
		{
			UIEventSystem.Instance.Enable();
			GClass3834 result = base.Show(string.Empty, true);
			this.raidSettings_0 = raidSettings;
			this.gclass3388_0 = inventoryController;
			if (this.chatSpecialIconSettings_0 == null)
			{
				this.chatSpecialIconSettings_0 = EFTHardSettings.Instance.ChatSpecialIconSettings;
			}
			GClass1410 info = player.Info;
			ChatSpecialIconSettings.IconsData dataByMemberCategory = this.chatSpecialIconSettings_0.GetDataByMemberCategory(info.SelectedMemberCategory);
			string arg = info.Nickname.SetColor(dataByMemberCategory.IconColor);
			this._description.SetText(string.Format("RaidInviteDescription".Localized(null), arg, raidSettings.IsPmc ? "RaidSidePmc".Localized(null) : "RaidSideScav".Localized(null)), true);
			this._locationConditionsPanel.Set(session, raidSettings, false);
			this._locationName.text = raidSettings.SelectedLocation.LocalizedName;
			string str;
			bool flag = this.method_5(out str, session.Profile.Info.Level);
			this.SetAcceptActive(flag);
			if (!flag)
			{
				this._footerText.SetText(string.Format("RaidInviteKeyMessage".Localized(null), "<color=red>" + str + "</color>"), true);
			}
			this.method_4(!flag);
			this.method_3(flag && this.method_2());
			return result;
		}

		// Token: 0x0600F812 RID: 63506 RVA: 0x0021F5A5 File Offset: 0x0021D7A5
		public bool method_2()
		{
			return this.raidSettings_0.IsPmc && this.raidSettings_0.RaidMode != ERaidMode.Local && ItemUiContext.Instance.CanShowUnloadItemsWindow();
		}

		// Token: 0x0600F813 RID: 63507 RVA: 0x005EF474 File Offset: 0x005ED674
		public void method_3(bool state)
		{
			if (this._questItemsNotificationObjects == null)
			{
				return;
			}
			foreach (GameObject gameObject in this._questItemsNotificationObjects)
			{
				if (!(gameObject == null))
				{
					gameObject.SetActive(state);
				}
			}
		}

		// Token: 0x0600F814 RID: 63508 RVA: 0x0021F5D0 File Offset: 0x0021D7D0
		public void method_4(bool active)
		{
			this._redLight.gameObject.SetActive(active);
			this._footer.gameObject.SetActive(active);
		}

		// Token: 0x0600F815 RID: 63509 RVA: 0x005EF4B4 File Offset: 0x005ED6B4
		public bool method_5(out string names, int profileLevel)
		{
			RaidInviteWindow.Class3162 @class = new RaidInviteWindow.Class3162();
			@class.raidInviteWindow_0 = this;
			names = string.Empty;
			RaidInviteWindow.Class3162 class2 = @class;
			LocationSettingsClass.Location selectedLocation = this.raidSettings_0.SelectedLocation;
			class2.accessKeys = ((selectedLocation != null) ? selectedLocation.AccessKeys : null);
			LocationSettingsClass.Location selectedLocation2 = this.raidSettings_0.SelectedLocation;
			int? num = (selectedLocation2 != null) ? new int?(selectedLocation2.MinPlayerLvlAccessKeys) : null;
			if (@class.accessKeys != null && @class.accessKeys.Length != 0 && !this.raidSettings_0.IsScav)
			{
				int? num2 = num;
				if (!(profileLevel < num2.GetValueOrDefault() & num2 != null))
				{
					IEnumerable<Item> playerItems = this.gclass3388_0.Inventory.GetPlayerItems(EPlayerItems.Equipment);
					string separator = "StringSeparator/Or".Localized(null);
					LocationSettingsClass.Location selectedLocation3 = this.raidSettings_0.SelectedLocation;
					IEnumerable<string> values;
					if (selectedLocation3 == null)
					{
						values = null;
					}
					else
					{
						values = selectedLocation3.AccessKeys.Select(new Func<string, string>(RaidInviteWindow.Class3161.class3161_0.method_0));
					}
					names = string.Join(separator, values);
					return ((playerItems != null) ? playerItems.FirstOrDefault(new Func<Item, bool>(@class.method_0)) : null) != null;
				}
			}
			return true;
		}

		// Token: 0x0600F816 RID: 63510 RVA: 0x0021F5F4 File Offset: 0x0021D7F4
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600F817 RID: 63511 RVA: 0x0021F5F9 File Offset: 0x0021D7F9
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			base.TranslateCommand(command);
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600F818 RID: 63512 RVA: 0x0021F604 File Offset: 0x0021D804
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0400BE1C RID: 48668
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400BE1D RID: 48669
		[SerializeField]
		private TextMeshProUGUI _locationName;

		// Token: 0x0400BE1E RID: 48670
		[SerializeField]
		private LocationConditionsPanel _locationConditionsPanel;

		// Token: 0x0400BE1F RID: 48671
		[SerializeField]
		private GameObject _footer;

		// Token: 0x0400BE20 RID: 48672
		[SerializeField]
		private Image _redLight;

		// Token: 0x0400BE21 RID: 48673
		[SerializeField]
		private TextMeshProUGUI _footerText;

		// Token: 0x0400BE22 RID: 48674
		[SerializeField]
		private GameObject[] _questItemsNotificationObjects;

		// Token: 0x0400BE23 RID: 48675
		private ChatSpecialIconSettings chatSpecialIconSettings_0;

		// Token: 0x0400BE24 RID: 48676
		private RaidSettings raidSettings_0;

		// Token: 0x0400BE25 RID: 48677
		private GClass3388 gclass3388_0;

		// Token: 0x02003672 RID: 13938
		[CompilerGenerated]
		[Serializable]
		public class Class3161
		{
			// Token: 0x0601514F RID: 86351 RVA: 0x0025D0F1 File Offset: 0x0025B2F1
			public string method_0(string item)
			{
				return item.LocalizedName();
			}

			// Token: 0x04011D61 RID: 73057
			public static readonly RaidInviteWindow.Class3161 class3161_0 = new RaidInviteWindow.Class3161();

			// Token: 0x04011D62 RID: 73058
			public static Func<string, string> func_0;
		}

		// Token: 0x02003673 RID: 13939
		[CompilerGenerated]
		public class Class3162
		{
			// Token: 0x06015151 RID: 86353 RVA: 0x0025D106 File Offset: 0x0025B306
			public bool method_0(Item equippedItem)
			{
				return this.raidInviteWindow_0.gclass3388_0.Examined(equippedItem) && this.accessKeys.Contains(equippedItem.StringTemplateId);
			}

			// Token: 0x04011D63 RID: 73059
			public RaidInviteWindow raidInviteWindow_0;

			// Token: 0x04011D64 RID: 73060
			public string[] accessKeys;
		}
	}
}
