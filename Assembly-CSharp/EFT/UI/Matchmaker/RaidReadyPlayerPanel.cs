using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FEE RID: 8174
	public class RaidReadyPlayerPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler, IPointerDownHandler
	{
		// Token: 0x14000439 RID: 1081
		// (add) Token: 0x0600FCEE RID: 64750 RVA: 0x006000D0 File Offset: 0x005FE2D0
		// (remove) Token: 0x0600FCEF RID: 64751 RVA: 0x00600108 File Offset: 0x005FE308
		public event Action<GroupPlayerViewModelClass, Vector2> OnPlayerClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				Action<GroupPlayerViewModelClass, Vector2> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				Action<GroupPlayerViewModelClass, Vector2> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FCF0 RID: 64752 RVA: 0x00600140 File Offset: 0x005FE340
		public void Show(GroupPlayerViewModelClass player, bool yourPanel, bool friendPanel, GClass1628<GClass1413> invites)
		{
			RaidReadyPlayerPanel.Class3314 @class = new RaidReadyPlayerPanel.Class3314();
			@class.raidReadyPlayerPanel_0 = this;
			@class.invites = invites;
			@class.player = player;
			base.ShowGameObject();
			this.groupPlayerViewModelClass = @class.player;
			this.bool_0 = yourPanel;
			this.bool_1 = friendPanel;
			EMemberCategory category = (@class.player.Info.Side != EPlayerSide.Savage) ? @class.player.Info.SelectedMemberCategory : EMemberCategory.Default;
			this._icon.Show(category, @class.player.GetCorrectedNickname(), false, @class.player.Info.PrestigeLevel);
			this._sideLabel.text = " [" + @class.player.Info.Level.ToString() + "]";
			string text = this.bool_0 ? "you" : (friendPanel ? "friend" : string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this._statusLabel.text = " (" + text.Localized(null) + ")";
				this._statusLabel.gameObject.SetActive(true);
			}
			else
			{
				this._statusLabel.gameObject.SetActive(false);
			}
			this.method_0();
			this.UI.BindEvent(@class.player.InfoChanged, new Action(this.SetLookingForGroupStatus));
			this.UI.BindEvent(@class.invites.ItemsChanged, new Action(@class.method_0));
		}

		// Token: 0x0600FCF1 RID: 64753 RVA: 0x00222EBF File Offset: 0x002210BF
		public void SetLookingForGroupStatus()
		{
			if (this._inviteSentGameObject.activeSelf)
			{
				return;
			}
			this._lookingForGroupGameObject.SetActive(this.groupPlayerViewModelClass.LookingForGroup);
		}

		// Token: 0x0600FCF2 RID: 64754 RVA: 0x00222EE5 File Offset: 0x002210E5
		public void SetInviteSentStatus(bool value)
		{
			if (this.groupPlayerViewModelClass.LookingForGroup)
			{
				this._lookingForGroupGameObject.SetActive(!value);
			}
			this._inviteSentGameObject.SetActive(value);
		}

		// Token: 0x0600FCF3 RID: 64755 RVA: 0x00222F0F File Offset: 0x0022110F
		public void method_0()
		{
			this._backgroundImage.color = ((this.bool_0 || this.bool_1) ? this._yourImageColor : this._defaultImageColor);
		}

		// Token: 0x0600FCF4 RID: 64756 RVA: 0x00222F3A File Offset: 0x0022113A
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._backgroundImage.color = this._selectedImageColor;
		}

		// Token: 0x0600FCF5 RID: 64757 RVA: 0x00222F4D File Offset: 0x0022114D
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.method_0();
		}

		// Token: 0x0600FCF6 RID: 64758 RVA: 0x00222F55 File Offset: 0x00221155
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Right || eventData.button == PointerEventData.InputButton.Left)
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.groupPlayerViewModelClass, eventData.position);
			}
		}

		// Token: 0x0600FCF7 RID: 64759 RVA: 0x00222F84 File Offset: 0x00221184
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x0600FCF8 RID: 64760 RVA: 0x00222F86 File Offset: 0x00221186
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x0400C222 RID: 49698
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass, Vector2> action_0;

		// Token: 0x0400C223 RID: 49699
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C224 RID: 49700
		[SerializeField]
		private Color _defaultImageColor;

		// Token: 0x0400C225 RID: 49701
		[SerializeField]
		private Color _yourImageColor;

		// Token: 0x0400C226 RID: 49702
		[SerializeField]
		private Color _selectedImageColor;

		// Token: 0x0400C227 RID: 49703
		[SerializeField]
		private ChatSpecialIcon _icon;

		// Token: 0x0400C228 RID: 49704
		[SerializeField]
		private CustomTextMeshProUGUI _sideLabel;

		// Token: 0x0400C229 RID: 49705
		[SerializeField]
		private CustomTextMeshProUGUI _statusLabel;

		// Token: 0x0400C22A RID: 49706
		[SerializeField]
		private GameObject _inviteSentGameObject;

		// Token: 0x0400C22B RID: 49707
		[SerializeField]
		private GameObject _lookingForGroupGameObject;

		// Token: 0x0400C22C RID: 49708
		private GroupPlayerViewModelClass groupPlayerViewModelClass;

		// Token: 0x0400C22D RID: 49709
		private bool bool_0;

		// Token: 0x0400C22E RID: 49710
		private bool bool_1;

		// Token: 0x02003737 RID: 14135
		[CompilerGenerated]
		public class Class3314
		{
			// Token: 0x06015406 RID: 87046 RVA: 0x0070F970 File Offset: 0x0070DB70
			public void method_0()
			{
				RaidReadyPlayerPanel raidReadyPlayerPanel = this.raidReadyPlayerPanel_0;
				IEnumerable<GClass1413> source = this.invites;
				Func<GClass1413, bool> predicate;
				if ((predicate = this.func_0) == null)
				{
					predicate = (this.func_0 = new Func<GClass1413, bool>(this.method_1));
				}
				raidReadyPlayerPanel.SetInviteSentStatus(source.Any(predicate));
			}

			// Token: 0x06015407 RID: 87047 RVA: 0x0025EF61 File Offset: 0x0025D161
			public bool method_1(GClass1413 invite)
			{
				return invite.To == this.player.AccountId;
			}

			// Token: 0x04011FB3 RID: 73651
			public RaidReadyPlayerPanel raidReadyPlayerPanel_0;

			// Token: 0x04011FB4 RID: 73652
			public GClass1628<GClass1413> invites;

			// Token: 0x04011FB5 RID: 73653
			public GroupPlayerViewModelClass player;

			// Token: 0x04011FB6 RID: 73654
			public Func<GClass1413, bool> func_0;
		}
	}
}
