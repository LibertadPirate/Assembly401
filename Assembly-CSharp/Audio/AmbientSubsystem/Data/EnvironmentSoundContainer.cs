using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B6C RID: 2924
	[Serializable]
	public class EnvironmentSoundContainer
	{
		// Token: 0x06005C2B RID: 23595 RVA: 0x001B5CB0 File Offset: 0x001B3EB0
		public AudioClip GetClip(EnvironmentType environment)
		{
			if (environment != EnvironmentType.Indoor)
			{
				return this._outdoorClip;
			}
			return this._indoorClip;
		}

		// Token: 0x04005175 RID: 20853
		[SerializeField]
		public AudioClip _indoorClip;

		// Token: 0x04005176 RID: 20854
		[SerializeField]
		public AudioClip _outdoorClip;
	}
}
