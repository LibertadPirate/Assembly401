using System;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000B02 RID: 2818
	public abstract class SoundContainerBase<T, TN> : ScriptableObject where T : struct, Enum where TN : class
	{
		// Token: 0x060059BC RID: 22972
		public abstract bool TryGetContent(T soundType, out TN content);

		// Token: 0x060059BD RID: 22973 RVA: 0x001B3F27 File Offset: 0x001B2127
		public SoundContainerBase()
		{
		}
	}
}
