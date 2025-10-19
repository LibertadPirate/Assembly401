using System;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers
{
	// Token: 0x02000E48 RID: 3656
	public abstract class HandlerStateBase : MonoBehaviour
	{
		// Token: 0x14000149 RID: 329
		// (add) Token: 0x060071AD RID: 29101
		// (remove) Token: 0x060071AE RID: 29102
		public abstract event Action<bool> StateChanged;

		// Token: 0x060071AF RID: 29103
		public abstract void ApplyState(bool state);

		// Token: 0x060071B0 RID: 29104 RVA: 0x001C44BC File Offset: 0x001C26BC
		public HandlerStateBase()
		{
		}
	}
}
