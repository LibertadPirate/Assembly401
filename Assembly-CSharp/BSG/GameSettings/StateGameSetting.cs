using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Bsg.GameSettings
{
	// Token: 0x02000A26 RID: 2598
	[Serializable]
	public class StateGameSetting<T> : GameSetting<T>
	{
		// Token: 0x0600544D RID: 21581 RVA: 0x001B05AA File Offset: 0x001AE7AA
		public override T GetValue()
		{
			return this.InternalState.Value;
		}

		// Token: 0x0600544E RID: 21582 RVA: 0x003DA8B4 File Offset: 0x003D8AB4
		public override Task SetValue(T value)
		{
			StateGameSetting<T>.Struct193 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.stateGameSetting_0 = this;
			@struct.value = value;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<StateGameSetting<T>.Struct193>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x001B05B7 File Offset: 0x001AE7B7
		public StateGameSetting(string key, T defaultValue, Func<T, Task<T>> asyncPreProcessor) : base(key, asyncPreProcessor)
		{
			this.method_0(defaultValue);
		}

		// Token: 0x06005450 RID: 21584 RVA: 0x001B05D3 File Offset: 0x001AE7D3
		public StateGameSetting(string key, T defaultValue, Func<T, T> preProcessor) : base(key, preProcessor)
		{
			this.method_0(defaultValue);
		}

		// Token: 0x06005451 RID: 21585 RVA: 0x001B05EF File Offset: 0x001AE7EF
		public void method_0(T defaultValue)
		{
			this.DefaultValue = defaultValue;
			this.ResetToDefault();
		}

		// Token: 0x06005452 RID: 21586 RVA: 0x001B05FE File Offset: 0x001AE7FE
		public override bool HasSameValue(GameSetting<T> other)
		{
			return EqualityComparer<T>.Default.Equals(base.Value, other.Value);
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x001B0616 File Offset: 0x001AE816
		public override void TakeValueFrom(GameSetting<T> other)
		{
			base.Value = other.Value;
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x001B0624 File Offset: 0x001AE824
		public override Action Bind(Action<T> handler)
		{
			return this.InternalState.Bind(handler);
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x001B0632 File Offset: 0x001AE832
		public override Action Subscribe(Action<T> handler)
		{
			return this.InternalState.Subscribe(handler);
		}

		// Token: 0x06005456 RID: 21590 RVA: 0x001B0640 File Offset: 0x001AE840
		public override Action BindWithoutValue(IHandler handler)
		{
			return this.InternalState.BindWithoutValue(handler);
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x001B064E File Offset: 0x001AE84E
		public sealed override void ResetToDefault()
		{
			this.InternalState.Value = this.DefaultValue;
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x003DA900 File Offset: 0x003D8B00
		public override void ForceApply()
		{
			if (this.InternalState.Handlers == null)
			{
				return;
			}
			foreach (Action<T> action in this.InternalState.Handlers)
			{
				try
				{
					action(base.Value);
				}
				catch (Exception ex)
				{
					string str = "Error happened while applying ";
					string key = base.Key;
					string str2 = ": ";
					Exception ex2 = ex;
					Debug.LogError(str + key + str2 + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x04004AA0 RID: 19104
		[NonSerialized]
		public BindableStateClass<T> InternalState = new BindableStateClass<T>();

		// Token: 0x04004AA1 RID: 19105
		[NonSerialized]
		public T DefaultValue;
	}
}
