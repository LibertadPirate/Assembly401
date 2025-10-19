using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DF4 RID: 7668
	public class GroupMemberView : ButtonFeedback
	{
		// Token: 0x140003D0 RID: 976
		// (add) Token: 0x0600EB0A RID: 60170 RVA: 0x005BC4E0 File Offset: 0x005BA6E0
		// (remove) Token: 0x0600EB0B RID: 60171 RVA: 0x005BC518 File Offset: 0x005BA718
		public event Action<GroupPlayerDataClass, PointerEventData> OnGroupMemberClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerDataClass, PointerEventData> action = this.action_0;
				Action<GroupPlayerDataClass, PointerEventData> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerDataClass, PointerEventData> value2 = (Action<GroupPlayerDataClass, PointerEventData>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerDataClass, PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerDataClass, PointerEventData> action = this.action_0;
				Action<GroupPlayerDataClass, PointerEventData> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerDataClass, PointerEventData> value2 = (Action<GroupPlayerDataClass, PointerEventData>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerDataClass, PointerEventData>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EB0C RID: 60172 RVA: 0x005BC550 File Offset: 0x005BA750
		public void Show(GroupPlayerDataClass player, BindableStateClass<GroupPlayerViewModelClass> groupOwner)
		{
			GroupMemberView.Class2842 @class = new GroupMemberView.Class2842();
			@class.groupMemberView_0 = this;
			@class.player = player;
			this.method_1(@class.player);
			this.method_2(false);
			this.UI.AddDisposable(groupOwner.Bind(new Action<GroupPlayerViewModelClass>(@class.method_0)));
		}

		// Token: 0x0600EB0D RID: 60173 RVA: 0x005BC5A4 File Offset: 0x005BA7A4
		public void Show(GroupPlayerDataClass player)
		{
			this.method_1(player);
			this.bool_0 = player.IsLeader;
			this._border.gameObject.SetActive(!this.bool_0);
			this._borderLeader.gameObject.SetActive(this.bool_0);
		}

		// Token: 0x0600EB0E RID: 60174 RVA: 0x005BC5F4 File Offset: 0x005BA7F4
		public void method_1(GroupPlayerDataClass player)
		{
			base.ShowGameObject();
			this.groupPlayerDataClass = player;
			this._bgImage.sprite = this._bgIdle;
			string correctedNickname = this.groupPlayerDataClass.GetCorrectedNickname();
			if (!correctedNickname.IsNullOrEmpty())
			{
				this._nicknameLetter.SetText(correctedNickname.FirstOrDefault<char>().ToString(), true);
			}
			if (this._playerNickname != null)
			{
				this._playerNickname.Show(player.Info.SelectedMemberCategory, correctedNickname, true, player.Info.PrestigeLevel);
			}
		}

		// Token: 0x0600EB0F RID: 60175 RVA: 0x005BC680 File Offset: 0x005BA880
		public void method_2(bool hover)
		{
			this._bgImage.sprite = (hover ? this._bgHover : this._bgIdle);
			this._border.sprite = (hover ? this._borderHover : this._borderIdle);
			this._borderLeader.sprite = (hover ? this._borderLeaderHover : this._borderLeaderIdle);
		}

		// Token: 0x0600EB10 RID: 60176 RVA: 0x00215135 File Offset: 0x00213335
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			Action<GroupPlayerDataClass, PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.groupPlayerDataClass, eventData);
		}

		// Token: 0x0600EB11 RID: 60177 RVA: 0x005BC6E4 File Offset: 0x005BA8E4
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			this.method_2(true);
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			if (this.groupPlayerDataClass == null)
			{
				return;
			}
			string correctedNickname = this.groupPlayerDataClass.GetCorrectedNickname();
			if (this.simpleTooltip_0 != null && !string.IsNullOrEmpty(correctedNickname))
			{
				this.simpleTooltip_0.Show(correctedNickname, null, 0f, null);
			}
		}

		// Token: 0x0600EB12 RID: 60178 RVA: 0x00215155 File Offset: 0x00213355
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			this.method_2(false);
			if (this.simpleTooltip_0 == null)
			{
				return;
			}
			this.simpleTooltip_0.Close();
			this.simpleTooltip_0 = null;
		}

		// Token: 0x0400B2AF RID: 45743
		[CompilerGenerated]
		private Action<GroupPlayerDataClass, PointerEventData> action_0;

		// Token: 0x0400B2B0 RID: 45744
		[SerializeField]
		private Image _bgImage;

		// Token: 0x0400B2B1 RID: 45745
		[SerializeField]
		private Image _border;

		// Token: 0x0400B2B2 RID: 45746
		[SerializeField]
		private Image _borderLeader;

		// Token: 0x0400B2B3 RID: 45747
		[SerializeField]
		private Sprite _bgIdle;

		// Token: 0x0400B2B4 RID: 45748
		[SerializeField]
		private Sprite _bgHover;

		// Token: 0x0400B2B5 RID: 45749
		[SerializeField]
		private Sprite _borderIdle;

		// Token: 0x0400B2B6 RID: 45750
		[SerializeField]
		private Sprite _borderHover;

		// Token: 0x0400B2B7 RID: 45751
		[SerializeField]
		private Sprite _borderLeaderIdle;

		// Token: 0x0400B2B8 RID: 45752
		[SerializeField]
		private Sprite _borderLeaderHover;

		// Token: 0x0400B2B9 RID: 45753
		[SerializeField]
		private TextMeshProUGUI _nicknameLetter;

		// Token: 0x0400B2BA RID: 45754
		[SerializeField]
		private ChatSpecialIcon _playerNickname;

		// Token: 0x0400B2BB RID: 45755
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B2BC RID: 45756
		private GroupPlayerDataClass groupPlayerDataClass;

		// Token: 0x0400B2BD RID: 45757
		private bool bool_0;

		// Token: 0x02003474 RID: 13428
		[CompilerGenerated]
		public class Class2842
		{
			// Token: 0x06014B9D RID: 84893 RVA: 0x006FA978 File Offset: 0x006F8B78
			public void method_0(GroupPlayerViewModelClass owner)
			{
				if (owner != null)
				{
					this.groupMemberView_0.bool_0 = (this.player.AccountId == owner.AccountId);
				}
				this.groupMemberView_0._border.gameObject.SetActive(!this.groupMemberView_0.bool_0);
				this.groupMemberView_0._borderLeader.gameObject.SetActive(this.groupMemberView_0.bool_0);
			}

			// Token: 0x040116AB RID: 71339
			public GroupMemberView groupMemberView_0;

			// Token: 0x040116AC RID: 71340
			public GroupPlayerDataClass player;
		}
	}
}
