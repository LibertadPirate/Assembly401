using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.GameTriggers;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers
{
	// Token: 0x02000E45 RID: 3653
	public class HandlerAudioSourceMute : BaseTriggerHandler
	{
		// Token: 0x14000148 RID: 328
		// (add) Token: 0x06007193 RID: 29075 RVA: 0x0044D480 File Offset: 0x0044B680
		// (remove) Token: 0x06007194 RID: 29076 RVA: 0x0044D4B8 File Offset: 0x0044B6B8
		public event Action<bool> OnMuteStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06007195 RID: 29077 RVA: 0x001C4377 File Offset: 0x001C2577
		public void Awake()
		{
			if (this._audioSource == null)
			{
				return;
			}
			this._audioSource.mute = !this._targetMuteState;
		}

		// Token: 0x06007196 RID: 29078 RVA: 0x001C439C File Offset: 0x001C259C
		public void ApplyState(bool state)
		{
			if (this._audioSource == null)
			{
				return;
			}
			this._audioSource.mute = this._targetMuteState;
		}

		// Token: 0x06007197 RID: 29079 RVA: 0x001C43BE File Offset: 0x001C25BE
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x06007198 RID: 29080 RVA: 0x001C43DC File Offset: 0x001C25DC
		public void method_0(TriggerEvent triggerEvent)
		{
			this.ApplyState(this._targetMuteState);
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this._targetMuteState);
		}

		// Token: 0x04006253 RID: 25171
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x04006254 RID: 25172
		[SerializeField]
		private bool _targetMuteState;

		// Token: 0x04006255 RID: 25173
		[SerializeField]
		private AudioSource _audioSource;
	}
}
