using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B6E RID: 2926
	public interface ISeasonSoundStorage<in T> where T : Enum
	{
		// Token: 0x06005C2F RID: 23599
		bool TryGetClip(ESeasonStatus seasonStatus, T type, EnvironmentType environment, out AudioClip clip);
	}
}
