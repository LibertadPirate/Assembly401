using System;
using UnityEngine;

namespace Diz.Skinning
{
	// Token: 0x02000E70 RID: 3696
	public abstract class AbstractSkin : MonoBehaviour
	{
		// Token: 0x06007265 RID: 29285
		public abstract void ApplySkin();

		// Token: 0x06007266 RID: 29286
		public abstract void Unskin();

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06007267 RID: 29287
		public abstract SkinnedMeshRenderer SkinnedMeshRenderer { get; }

		// Token: 0x06007268 RID: 29288 RVA: 0x001C4C53 File Offset: 0x001C2E53
		public void Unsubscribe()
		{
			if (this._unsubscribe == null)
			{
				return;
			}
			Action unsubscribe = this._unsubscribe;
			this._unsubscribe = null;
			unsubscribe();
		}

		// Token: 0x06007269 RID: 29289 RVA: 0x001C4C70 File Offset: 0x001C2E70
		public AbstractSkin()
		{
		}

		// Token: 0x0400635C RID: 25436
		protected Action _unsubscribe;
	}
}
