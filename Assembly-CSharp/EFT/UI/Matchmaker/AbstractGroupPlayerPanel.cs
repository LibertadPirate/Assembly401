using System;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE0 RID: 8160
	public abstract class AbstractGroupPlayerPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler, IPointerDownHandler
	{
		// Token: 0x1400041E RID: 1054
		// (add) Token: 0x0600FBB9 RID: 64441 RVA: 0x005FD0A4 File Offset: 0x005FB2A4
		// (remove) Token: 0x0600FBBA RID: 64442 RVA: 0x005FD0DC File Offset: 0x005FB2DC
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

		// Token: 0x0600FBBB RID: 64443
		public abstract void Show(GroupPlayerViewModelClass player, bool friendPanel, string profileAid, BindableStateClass<GroupPlayerViewModelClass> groupOwner);

		// Token: 0x0600FBBC RID: 64444
		public abstract void SetBackgroundImage(bool hover);

		// Token: 0x0600FBBD RID: 64445 RVA: 0x00222319 File Offset: 0x00220519
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._isHovered = true;
			this.SetBackgroundImage(this._isHovered);
		}

		// Token: 0x0600FBBE RID: 64446 RVA: 0x0022232E File Offset: 0x0022052E
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._isHovered = false;
			this.SetBackgroundImage(this._isHovered);
		}

		// Token: 0x0600FBBF RID: 64447 RVA: 0x00222343 File Offset: 0x00220543
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Right || eventData.button == PointerEventData.InputButton.Left)
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this._player, eventData.position);
			}
		}

		// Token: 0x0600FBC0 RID: 64448 RVA: 0x00222372 File Offset: 0x00220572
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x0600FBC1 RID: 64449 RVA: 0x00222374 File Offset: 0x00220574
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x0600FBC2 RID: 64450 RVA: 0x00222376 File Offset: 0x00220576
		public AbstractGroupPlayerPanel()
		{
		}

		// Token: 0x0400C1A3 RID: 49571
		protected const float HOVER_VALUE = 0.76f;

		// Token: 0x0400C1A4 RID: 49572
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass, Vector2> action_0;

		// Token: 0x0400C1A5 RID: 49573
		[SerializeField]
		protected Image _backgroundImage;

		// Token: 0x0400C1A6 RID: 49574
		[SerializeField]
		protected ChatSpecialIcon _icon;

		// Token: 0x0400C1A7 RID: 49575
		[SerializeField]
		protected CustomTextMeshProUGUI _sideLabel;

		// Token: 0x0400C1A8 RID: 49576
		[SerializeField]
		protected CustomTextMeshProUGUI _statusLabel;

		// Token: 0x0400C1A9 RID: 49577
		protected GroupPlayerViewModelClass _player;

		// Token: 0x0400C1AA RID: 49578
		protected bool _yourPanel;

		// Token: 0x0400C1AB RID: 49579
		protected bool _friendPanel;

		// Token: 0x0400C1AC RID: 49580
		protected bool _isHovered;

		// Token: 0x0400C1AD RID: 49581
		protected GroupPlayerViewModelClass _owner;
	}
}
