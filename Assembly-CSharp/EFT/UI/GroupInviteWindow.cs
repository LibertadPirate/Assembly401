using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F68 RID: 8040
	public class GroupInviteWindow : DialogWindow<GClass3834>
	{
		// Token: 0x0600F7EF RID: 63471 RVA: 0x0021F481 File Offset: 0x0021D681
		public GClass3834 Show(GClass1413 groupInvite)
		{
			UIEventSystem.Instance.Enable();
			GClass3834 result = base.Show(string.Empty, true);
			this.method_2(groupInvite);
			return result;
		}

		// Token: 0x0600F7F0 RID: 63472 RVA: 0x005EE9A8 File Offset: 0x005ECBA8
		public void method_2(GClass1413 invite)
		{
			if (this.chatSpecialIconSettings_0 == null)
			{
				this.chatSpecialIconSettings_0 = EFTHardSettings.Instance.ChatSpecialIconSettings;
			}
			GClass1410 info = invite.FromProfile.Info;
			ChatSpecialIconSettings.IconsData dataByMemberCategory = this.chatSpecialIconSettings_0.GetDataByMemberCategory(info.SelectedMemberCategory);
			string arg = info.Nickname.SetColor(dataByMemberCategory.IconColor);
			this._description.SetText(string.Format("GroupInviteDescription".Localized(null), arg), true);
			this.UI.AddDisposable<GClass3822<GroupPlayerDataClass, GroupMemberView>>(new GClass3822<GroupPlayerDataClass, GroupMemberView>(invite.Members, this._groupMemberTemplate, this._groupListContainer, new Action<GroupPlayerDataClass, GroupMemberView>(GroupInviteWindow.Class3159.class3159_0.method_0)));
		}

		// Token: 0x0600F7F1 RID: 63473 RVA: 0x0021F4A0 File Offset: 0x0021D6A0
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600F7F2 RID: 63474 RVA: 0x0021F4A5 File Offset: 0x0021D6A5
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			base.TranslateCommand(command);
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600F7F3 RID: 63475 RVA: 0x0021F4B0 File Offset: 0x0021D6B0
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0400BDFB RID: 48635
		private const string string_2 = "GroupInviteDescription";

		// Token: 0x0400BDFC RID: 48636
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400BDFD RID: 48637
		[SerializeField]
		private Transform _groupListContainer;

		// Token: 0x0400BDFE RID: 48638
		[SerializeField]
		private GroupMemberView _groupMemberTemplate;

		// Token: 0x0400BDFF RID: 48639
		private ChatSpecialIconSettings chatSpecialIconSettings_0;

		// Token: 0x02003670 RID: 13936
		[CompilerGenerated]
		[Serializable]
		public class Class3159
		{
			// Token: 0x0601514A RID: 86346 RVA: 0x0025D0CC File Offset: 0x0025B2CC
			public void method_0(GroupPlayerDataClass player, GroupMemberView playerPanel)
			{
				playerPanel.Show(player);
			}

			// Token: 0x04011D5C RID: 73052
			public static readonly GroupInviteWindow.Class3159 class3159_0 = new GroupInviteWindow.Class3159();

			// Token: 0x04011D5D RID: 73053
			public static Action<GroupPlayerDataClass, GroupMemberView> action_0;
		}
	}
}
