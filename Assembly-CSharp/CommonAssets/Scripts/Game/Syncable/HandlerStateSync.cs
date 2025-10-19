using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using UnityEngine;

namespace CommonAssets.Scripts.Game.Syncable
{
	// Token: 0x02000E40 RID: 3648
	public class HandlerStateSync : ISyncAble
	{
		// Token: 0x06007189 RID: 29065 RVA: 0x0044D2A0 File Offset: 0x0044B4A0
		public void Start()
		{
			if (this._handlerStates != null && this._handlerStates.Length != 0)
			{
				foreach (HandlerStateBase handlerStateBase in this._handlerStates)
				{
					if (!(handlerStateBase == null))
					{
						handlerStateBase.StateChanged += this.method_2;
					}
				}
				return;
			}
		}

		// Token: 0x0600718A RID: 29066 RVA: 0x001C431F File Offset: 0x001C251F
		public override void Serialize(GInterface131 writerStream)
		{
			writerStream.Write(this.nullable_0 != null);
			if (this.nullable_0 == null)
			{
				return;
			}
			writerStream.Write(this.nullable_0.Value);
		}

		// Token: 0x0600718B RID: 29067 RVA: 0x0044D2F4 File Offset: 0x0044B4F4
		public override void Deserialize(IDataReader readerStream)
		{
			if (!readerStream.ReadBool())
			{
				return;
			}
			this.nullable_0 = new bool?(readerStream.ReadBool());
			try
			{
				this.method_1();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0600718C RID: 29068 RVA: 0x0044D33C File Offset: 0x0044B53C
		public void method_1()
		{
			if (this._handlerStates == null)
			{
				return;
			}
			if (this.nullable_0 == null)
			{
				return;
			}
			HandlerStateBase[] handlerStates = this._handlerStates;
			for (int i = 0; i < handlerStates.Length; i++)
			{
				handlerStates[i].ApplyState(this.nullable_0.Value);
			}
		}

		// Token: 0x0600718E RID: 29070 RVA: 0x001C4359 File Offset: 0x001C2559
		[CompilerGenerated]
		public void method_2(bool nextState)
		{
			this.nullable_0 = new bool?(nextState);
		}

		// Token: 0x04006249 RID: 25161
		[SerializeField]
		private HandlerStateBase[] _handlerStates;

		// Token: 0x0400624A RID: 25162
		private bool? nullable_0;
	}
}
