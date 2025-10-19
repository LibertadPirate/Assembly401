using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DC1 RID: 7617
	public class TweenAnimatedButton : SerializedMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerUpHandler, IPointerClickHandler, IPointerDownHandler
	{
		// Token: 0x140003BF RID: 959
		// (add) Token: 0x0600E96C RID: 59756 RVA: 0x005B6D70 File Offset: 0x005B4F70
		// (remove) Token: 0x0600E96D RID: 59757 RVA: 0x005B6DA8 File Offset: 0x005B4FA8
		public event Action OnClick
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003C0 RID: 960
		// (add) Token: 0x0600E96E RID: 59758 RVA: 0x005B6DE0 File Offset: 0x005B4FE0
		// (remove) Token: 0x0600E96F RID: 59759 RVA: 0x005B6E18 File Offset: 0x005B5018
		public event Action OnMouseEnter
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003C1 RID: 961
		// (add) Token: 0x0600E970 RID: 59760 RVA: 0x005B6E50 File Offset: 0x005B5050
		// (remove) Token: 0x0600E971 RID: 59761 RVA: 0x005B6E88 File Offset: 0x005B5088
		public event Action OnMouseExit
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700280F RID: 10255
		// (get) Token: 0x0600E972 RID: 59762 RVA: 0x00213E1A File Offset: 0x0021201A
		// (set) Token: 0x0600E973 RID: 59763 RVA: 0x005B6EC0 File Offset: 0x005B50C0
		public bool Interactable
		{
			get
			{
				return this._interactable;
			}
			set
			{
				if (this._interactable == value)
				{
					return;
				}
				this._interactable = value;
				if (this._interactable)
				{
					this._animation.TransitionToState(this.bool_1 ? EButtonAnimationState.Highlighted : EButtonAnimationState.Normal);
					return;
				}
				this._animation.TransitionToState(EButtonAnimationState.Disabled);
				this.bool_0 = false;
				this.bool_1 = false;
			}
		}

		// Token: 0x0600E974 RID: 59764 RVA: 0x00213E22 File Offset: 0x00212022
		public void OnEnable()
		{
			this._animation.SetState(this._interactable ? EButtonAnimationState.Normal : EButtonAnimationState.Disabled);
		}

		// Token: 0x0600E975 RID: 59765 RVA: 0x00213E3B File Offset: 0x0021203B
		public void OnDisable()
		{
			this._animation.Stop();
			this.bool_0 = false;
			this.bool_1 = false;
		}

		// Token: 0x0600E976 RID: 59766 RVA: 0x00213E56 File Offset: 0x00212056
		public void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && (this.bool_0 || this.bool_1))
			{
				this._animation.TransitionToState(EButtonAnimationState.Normal);
				this.bool_0 = false;
				this.bool_1 = false;
				return;
			}
		}

		// Token: 0x0600E977 RID: 59767 RVA: 0x00213E86 File Offset: 0x00212086
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.bool_1 || !this.Interactable)
			{
				return;
			}
			this.bool_1 = true;
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
			if (this.bool_0)
			{
				return;
			}
			this._animation.TransitionToState(EButtonAnimationState.Highlighted);
		}

		// Token: 0x0600E978 RID: 59768 RVA: 0x00213EC6 File Offset: 0x002120C6
		public void OnPointerExit(PointerEventData eventData)
		{
			if (!this.bool_1 || !this.Interactable)
			{
				return;
			}
			this.bool_1 = false;
			Action action = this.action_2;
			if (action != null)
			{
				action();
			}
			if (this.bool_0)
			{
				return;
			}
			this._animation.TransitionToState(EButtonAnimationState.Normal);
		}

		// Token: 0x0600E979 RID: 59769 RVA: 0x00213F06 File Offset: 0x00212106
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!this.bool_0 && this.Interactable)
			{
				this.bool_0 = true;
				this._animation.TransitionToState(EButtonAnimationState.Pressed);
				return;
			}
		}

		// Token: 0x0600E97A RID: 59770 RVA: 0x00213F2C File Offset: 0x0021212C
		public void OnPointerUp(PointerEventData eventData)
		{
			if (this.bool_0 && this.Interactable)
			{
				this.bool_0 = false;
				this._animation.TransitionToState(this.bool_1 ? EButtonAnimationState.Highlighted : EButtonAnimationState.Normal);
				return;
			}
		}

		// Token: 0x0600E97B RID: 59771 RVA: 0x00213F5D File Offset: 0x0021215D
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this._interactable)
			{
				Action action = this.action_0;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x0400B133 RID: 45363
		[SerializeField]
		private GInterface473 _animation;

		// Token: 0x0400B134 RID: 45364
		[SerializeField]
		private bool _interactable = true;

		// Token: 0x0400B135 RID: 45365
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B136 RID: 45366
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x0400B137 RID: 45367
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x0400B138 RID: 45368
		private bool bool_0;

		// Token: 0x0400B139 RID: 45369
		private bool bool_1;
	}
}
