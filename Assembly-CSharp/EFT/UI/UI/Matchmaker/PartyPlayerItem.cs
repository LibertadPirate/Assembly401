using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.UI.Matchmaker
{
	// Token: 0x02001FD5 RID: 8149
	public class PartyPlayerItem : ButtonFeedback
	{
		// Token: 0x1400041B RID: 1051
		// (add) Token: 0x0600FB58 RID: 64344 RVA: 0x005FC018 File Offset: 0x005FA218
		// (remove) Token: 0x0600FB59 RID: 64345 RVA: 0x005FC050 File Offset: 0x005FA250
		public event Action<GroupPlayerViewModelClass> OnViewEquipmentClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerViewModelClass> action = this.action_0;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerViewModelClass> action = this.action_0;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400041C RID: 1052
		// (add) Token: 0x0600FB5A RID: 64346 RVA: 0x005FC088 File Offset: 0x005FA288
		// (remove) Token: 0x0600FB5B RID: 64347 RVA: 0x005FC0C0 File Offset: 0x005FA2C0
		public event Action<GroupPlayerViewModelClass> OnPlayerNameClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerViewModelClass> action = this.action_1;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerViewModelClass> action = this.action_1;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FB5C RID: 64348 RVA: 0x005FC0F8 File Offset: 0x005FA2F8
		public void Show(GroupPlayerViewModelClass raidPlayer)
		{
			this.groupPlayerViewModelClass = raidPlayer;
			this._borderLeader.gameObject.SetActive(raidPlayer.IsLeader);
			this._borderNormal.gameObject.SetActive(!raidPlayer.IsLeader);
			GClass1410 info = this.groupPlayerViewModelClass.Info;
			base.ShowGameObject();
			this._levelPanel.Set(info.Level, ESideType.Pmc);
			this._chatSpecialIcon.Show(info, true);
			this._hoverBg.SetActive(false);
			this.SetEyeButtonAvailability(false);
			this._eyeButton.OnClick.Subscribe(new Action(this.method_1));
		}

		// Token: 0x0600FB5D RID: 64349 RVA: 0x00221CC5 File Offset: 0x0021FEC5
		public void SetEyeButtonAvailability(bool available)
		{
			this._eyeButton.SetAvailability(available, null);
		}

		// Token: 0x0600FB5E RID: 64350 RVA: 0x00221CD4 File Offset: 0x0021FED4
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			this._hoverBg.SetActive(true);
		}

		// Token: 0x0600FB5F RID: 64351 RVA: 0x00221CE8 File Offset: 0x0021FEE8
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			this._hoverBg.SetActive(false);
		}

		// Token: 0x0600FB60 RID: 64352 RVA: 0x00221CFC File Offset: 0x0021FEFC
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			Action<GroupPlayerViewModelClass> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(this.groupPlayerViewModelClass);
		}

		// Token: 0x0600FB62 RID: 64354 RVA: 0x00221D23 File Offset: 0x0021FF23
		[CompilerGenerated]
		public void method_1()
		{
			Action<GroupPlayerViewModelClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.groupPlayerViewModelClass);
		}

		// Token: 0x0400C149 RID: 49481
		[SerializeField]
		private PlayerLevelPanel _levelPanel;

		// Token: 0x0400C14A RID: 49482
		[SerializeField]
		private ChatSpecialIcon _chatSpecialIcon;

		// Token: 0x0400C14B RID: 49483
		[SerializeField]
		private GameObject _hoverBg;

		// Token: 0x0400C14C RID: 49484
		[SerializeField]
		private GameObject _borderNormal;

		// Token: 0x0400C14D RID: 49485
		[SerializeField]
		private GameObject _borderLeader;

		// Token: 0x0400C14E RID: 49486
		[SerializeField]
		private DefaultUiButtonNewStyle _eyeButton;

		// Token: 0x0400C14F RID: 49487
		private GroupPlayerViewModelClass groupPlayerViewModelClass;

		// Token: 0x0400C150 RID: 49488
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass> action_0;

		// Token: 0x0400C151 RID: 49489
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass> action_1;
	}
}
