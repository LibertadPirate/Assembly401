using System;
using EFT.UI;
using UnityEngine;

// Token: 0x02000816 RID: 2070
public class ItemSounds : ScriptableObject
{
	// Token: 0x0600439B RID: 17307 RVA: 0x00379B14 File Offset: 0x00377D14
	public AudioClip GetClip(string partName, EInventorySoundType soundType)
	{
		AudioClip[] clips = this.Clips[(int)soundType].Clips;
		string b = partName + "_" + soundType.ToString();
		for (int i = 0; i < clips.Length; i++)
		{
			if (clips[i].name == b)
			{
				return clips[i];
			}
		}
		return null;
	}

	// Token: 0x04003778 RID: 14200
	public ItemSounds.ClipsByEInventorySoundType[] Clips;

	// Token: 0x04003779 RID: 14201
	public AudioClip[] LootingClips;

	// Token: 0x02002504 RID: 9476
	[Serializable]
	public class ClipsByEInventorySoundType
	{
		// Token: 0x0400DAB8 RID: 55992
		public AudioClip[] Clips;
	}
}
