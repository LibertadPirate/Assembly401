using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE3 RID: 8163
	public class GroupPlayerPanel : AbstractGroupPlayerPanel
	{
		// Token: 0x0600FC63 RID: 64611 RVA: 0x005FEF2C File Offset: 0x005FD12C
		public override void Show(GroupPlayerViewModelClass player, bool friendPanel, string profileAid, BindableStateClass<GroupPlayerViewModelClass> groupOwner)
		{
			GroupPlayerPanel.Class3303 @class = new GroupPlayerPanel.Class3303();
			@class.groupPlayerPanel_0 = this;
			base.ShowGameObject();
			this._player = player;
			this._friendPanel = friendPanel;
			this._sideLabel.text = " [" + player.Info.Level.ToString() + "]";
			EMemberCategory category = (player.Info.Side != EPlayerSide.Savage) ? player.Info.SelectedMemberCategory : EMemberCategory.Default;
			this._icon.Show(category, player.GetCorrectedNickname(), false, player.Info.PrestigeLevel);
			this._yourPanel = (profileAid == player.AccountId);
			@class.youStatus = (this._yourPanel ? (" (" + "you".Localized(null) + ")") : string.Empty);
			this.UI.AddDisposable(groupOwner.Bind(new Action<GroupPlayerViewModelClass>(@class.method_0)));
			this.UI.BindEvent(this._player.StatusChanged, new Action(this.method_1));
		}

		// Token: 0x0600FC64 RID: 64612 RVA: 0x00222961 File Offset: 0x00220B61
		public void method_0()
		{
			GroupPlayerViewModelClass owner = this._owner;
			this.bool_0 = (owner != null && owner.IsReady);
			this.method_1();
		}

		// Token: 0x0600FC65 RID: 64613 RVA: 0x00222981 File Offset: 0x00220B81
		public void method_1()
		{
			this.SetBackgroundImage(this._isHovered);
		}

		// Token: 0x0600FC66 RID: 64614 RVA: 0x005FF040 File Offset: 0x005FD240
		public override void SetBackgroundImage(bool hover)
		{
			float alpha = hover ? 1f : 0.76f;
			bool flag = !this.bool_0 || this._player.IsReady;
			this._backgroundImage.color = (flag ? ((this._yourPanel || this._friendPanel) ? this._readyColor.SetAlpha(alpha) : this._defaultImageColor.SetAlpha(alpha)) : this._notReadyColor.SetAlpha(alpha));
		}

		// Token: 0x0400C1DF RID: 49631
		[SerializeField]
		private Color _defaultImageColor;

		// Token: 0x0400C1E0 RID: 49632
		[SerializeField]
		private Color _readyColor;

		// Token: 0x0400C1E1 RID: 49633
		[SerializeField]
		private Color _notReadyColor;

		// Token: 0x0400C1E2 RID: 49634
		private bool bool_0;

		// Token: 0x0200372A RID: 14122
		[CompilerGenerated]
		public class Class3303
		{
			// Token: 0x060153E5 RID: 87013 RVA: 0x0070F3D4 File Offset: 0x0070D5D4
			public void method_0(GroupPlayerViewModelClass owner)
			{
				string text = this.youStatus;
				this.groupPlayerPanel_0._owner = owner;
				if (owner != null)
				{
					text = ((owner.AccountId == this.groupPlayerPanel_0._player.AccountId) ? ("leader".Localized(null) + this.youStatus) : ("in group".Localized(null) + this.youStatus));
					this.groupPlayerPanel_0.UI.BindEvent(owner.StatusChanged, new Action(this.groupPlayerPanel_0.method_0));
				}
				this.groupPlayerPanel_0._statusLabel.text = text;
			}

			// Token: 0x04011F8F RID: 73615
			public string youStatus;

			// Token: 0x04011F90 RID: 73616
			public GroupPlayerPanel groupPlayerPanel_0;
		}
	}
}
