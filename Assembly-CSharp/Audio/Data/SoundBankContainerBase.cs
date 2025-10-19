using System;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000B01 RID: 2817
	public abstract class SoundBankContainerBase<T> : ScriptableObject where T : struct, Enum
	{
		// Token: 0x060059BA RID: 22970
		public abstract bool TryGetBank(T soundType, out SoundBankWithSettings bank);

		// Token: 0x060059BB RID: 22971 RVA: 0x001B3F1F File Offset: 0x001B211F
		public SoundBankContainerBase()
		{
		}
	}
}
