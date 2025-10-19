using System;
using System.Collections;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000AFB RID: 2811
	[Serializable]
	public class AudioMixerParamsContainer : IEnumerable
	{
		// Token: 0x17000D06 RID: 3334
		public string this[int i]
		{
			get
			{
				return this._mixerParams[i];
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060059AC RID: 22956 RVA: 0x001B3E6A File Offset: 0x001B206A
		public int Count
		{
			get
			{
				return this._mixerParams.Length;
			}
		}

		// Token: 0x060059AD RID: 22957 RVA: 0x001B3E74 File Offset: 0x001B2074
		public IEnumerator GetEnumerator()
		{
			return this._mixerParams.GetEnumerator();
		}

		// Token: 0x060059AE RID: 22958 RVA: 0x001B3E81 File Offset: 0x001B2081
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04004F80 RID: 20352
		[SerializeField]
		public string[] _mixerParams = Array.Empty<string>();
	}
}
