using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E99 RID: 7833
	public abstract class SurveyPage<T> : UIElement, GInterface485
	{
		// Token: 0x140003EE RID: 1006
		// (add) Token: 0x0600F193 RID: 61843 RVA: 0x005D7D60 File Offset: 0x005D5F60
		// (remove) Token: 0x0600F194 RID: 61844 RVA: 0x005D7D98 File Offset: 0x005D5F98
		public event Action backwardButtonPressed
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

		// Token: 0x140003EF RID: 1007
		// (add) Token: 0x0600F195 RID: 61845 RVA: 0x005D7DD0 File Offset: 0x005D5FD0
		// (remove) Token: 0x0600F196 RID: 61846 RVA: 0x005D7E08 File Offset: 0x005D6008
		public event Action forwardButtonPressed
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

		// Token: 0x0600F197 RID: 61847 RVA: 0x005D7E40 File Offset: 0x005D6040
		public void Awake()
		{
			if (this._backwardButton != null)
			{
				this._backwardButton.OnClick.AddListener(new UnityAction(this.method_0));
			}
			if (this._forwardButton != null)
			{
				this._forwardButton.OnClick.AddListener(new UnityAction(this.method_1));
			}
		}

		// Token: 0x0600F198 RID: 61848
		public abstract void Show(T data);

		// Token: 0x0600F199 RID: 61849 RVA: 0x0021A42A File Offset: 0x0021862A
		public SurveyPage()
		{
		}

		// Token: 0x0600F19A RID: 61850 RVA: 0x0021A432 File Offset: 0x00218632
		[CompilerGenerated]
		public void method_0()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F19B RID: 61851 RVA: 0x0021A444 File Offset: 0x00218644
		[CompilerGenerated]
		public void method_1()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400B839 RID: 47161
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B83A RID: 47162
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x0400B83B RID: 47163
		[SerializeField]
		protected DefaultUIButton _backwardButton;

		// Token: 0x0400B83C RID: 47164
		[SerializeField]
		protected DefaultUIButton _forwardButton;
	}
}
