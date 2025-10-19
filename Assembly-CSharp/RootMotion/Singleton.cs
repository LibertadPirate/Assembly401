using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000DA1 RID: 3489
	public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
	{
		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06006B46 RID: 27462 RVA: 0x001BF8A6 File Offset: 0x001BDAA6
		public static T instance
		{
			get
			{
				return Singleton<T>.gparam_0;
			}
		}

		// Token: 0x06006B47 RID: 27463 RVA: 0x001BF8AD File Offset: 0x001BDAAD
		public virtual void Awake()
		{
			if (Singleton<T>.gparam_0 != null)
			{
				Debug.LogError(base.name + "error: already initialized", this);
			}
			Singleton<T>.gparam_0 = (T)((object)this);
		}

		// Token: 0x06006B48 RID: 27464 RVA: 0x001BF8E2 File Offset: 0x001BDAE2
		public Singleton()
		{
		}

		// Token: 0x04005E0C RID: 24076
		private static T gparam_0;
	}
}
