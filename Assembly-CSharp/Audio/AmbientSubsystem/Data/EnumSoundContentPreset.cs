using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B66 RID: 2918
	public abstract class EnumSoundContentPreset<TEnum, TObj> : ScriptableObject where TEnum : struct, Enum
	{
		// Token: 0x06005C24 RID: 23588 RVA: 0x001B5C68 File Offset: 0x001B3E68
		public bool TryGetContent(TEnum key, out TObj content)
		{
			content = default(TObj);
			return this._content.TryGetValue(key, out content) && content != null;
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x001B5C90 File Offset: 0x001B3E90
		public EnumSoundContentPreset()
		{
		}

		// Token: 0x04005162 RID: 20834
		[SerializeField]
		private EnumSoundContentPreset<TEnum, TObj>.Content _content;

		// Token: 0x020026D6 RID: 9942
		[Serializable]
		public class Content : SerializableEnumDictionary<TEnum, TObj>
		{
		}
	}
}
