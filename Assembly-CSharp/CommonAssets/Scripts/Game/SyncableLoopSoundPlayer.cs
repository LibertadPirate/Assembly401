using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.AudioCulling;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using EFT.GameTriggers;
using UnityEngine;

namespace CommonAssets.Scripts.Game
{
	// Token: 0x02000E3F RID: 3647
	public class SyncableLoopSoundPlayer : HandlerStateBase, GInterface457
	{
		// Token: 0x14000147 RID: 327
		// (add) Token: 0x0600717B RID: 29051 RVA: 0x0044D1E0 File Offset: 0x0044B3E0
		// (remove) Token: 0x0600717C RID: 29052 RVA: 0x0044D218 File Offset: 0x0044B418
		public override event Action<bool> StateChanged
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

		// Token: 0x0600717D RID: 29053 RVA: 0x001C425B File Offset: 0x001C245B
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._playTriggerId, new Action<TriggerEvent>(this.method_2));
			GClass3592.Instance.Subscribe(this._stopTriggerId, new Action<TriggerEvent>(this.method_3));
		}

		// Token: 0x0600717E RID: 29054 RVA: 0x001C4295 File Offset: 0x001C2495
		public void method_0()
		{
			this._loopSoundPlayer.Play();
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(true);
		}

		// Token: 0x0600717F RID: 29055 RVA: 0x001C42B3 File Offset: 0x001C24B3
		public void method_1()
		{
			this._loopSoundPlayer.Stop();
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(false);
		}

		// Token: 0x06007180 RID: 29056 RVA: 0x001C42D1 File Offset: 0x001C24D1
		public override void ApplyState(bool state)
		{
			if (state)
			{
				this.method_0();
				return;
			}
			this.method_1();
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06007181 RID: 29057 RVA: 0x001C42E3 File Offset: 0x001C24E3
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._playTriggerId;
				yield return this._stopTriggerId;
				yield break;
			}
		}

		// Token: 0x06007182 RID: 29058 RVA: 0x0044D250 File Offset: 0x0044B450
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (this._playTriggerId.Equals(oldId))
			{
				this._playTriggerId = newId;
				return true;
			}
			if (this._stopTriggerId.Equals(oldId))
			{
				this._stopTriggerId = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06007183 RID: 29059 RVA: 0x001C42F3 File Offset: 0x001C24F3
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06007184 RID: 29060 RVA: 0x001C42FC File Offset: 0x001C24FC
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06007185 RID: 29061 RVA: 0x001C4304 File Offset: 0x001C2504
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007187 RID: 29063 RVA: 0x001C430F File Offset: 0x001C250F
		[CompilerGenerated]
		public void method_2(TriggerEvent _)
		{
			this.method_0();
		}

		// Token: 0x06007188 RID: 29064 RVA: 0x001C4317 File Offset: 0x001C2517
		[CompilerGenerated]
		public void method_3(TriggerEvent _)
		{
			this.method_1();
		}

		// Token: 0x04006245 RID: 25157
		[SerializeField]
		private string _playTriggerId;

		// Token: 0x04006246 RID: 25158
		[SerializeField]
		private string _stopTriggerId;

		// Token: 0x04006247 RID: 25159
		[SerializeField]
		private SyncLoopSoundPlayer _loopSoundPlayer;

		// Token: 0x04006248 RID: 25160
		[CompilerGenerated]
		private Action<bool> action_0;
	}
}
