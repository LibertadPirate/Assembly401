using System;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001313 RID: 4883
	public abstract class AnimationBridge<T, TJ> : MonoBehaviour where T : IRelay<TJ>
	{
		// Token: 0x06009CD4 RID: 40148 RVA: 0x001E006E File Offset: 0x001DE26E
		public virtual void OnEnable()
		{
			this.Value.Init(this.gparam_0);
		}

		// Token: 0x06009CD5 RID: 40149 RVA: 0x001E0087 File Offset: 0x001DE287
		public virtual void LateUpdate()
		{
			this.Value.Relay(this.gparam_0);
		}

		// Token: 0x06009CD6 RID: 40150 RVA: 0x001E00A0 File Offset: 0x001DE2A0
		public AnimationBridge()
		{
		}

		// Token: 0x04007F59 RID: 32601
		internal TJ gparam_0;

		// Token: 0x04007F5A RID: 32602
		public T Value;
	}
}
