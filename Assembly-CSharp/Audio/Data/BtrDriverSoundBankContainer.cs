using System;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000AFD RID: 2813
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/BtrDriverSoundBankContainer", fileName = "BtrDriverSoundBankContainer")]
	[Serializable]
	public class BtrDriverSoundBankContainer : SoundBankContainerBase<EBtrDriverPhraseTrigger>
	{
		// Token: 0x060059B2 RID: 22962 RVA: 0x001B3EB3 File Offset: 0x001B20B3
		public override bool TryGetBank(EBtrDriverPhraseTrigger soundType, out SoundBankWithSettings bank)
		{
			return this._phraseData.TryGetValue(soundType, out bank);
		}

		// Token: 0x04004F82 RID: 20354
		[SerializeField]
		private BtrDriverSoundBankContainer.BtrDriverPhrasesByTrigger _phraseData;

		// Token: 0x020026B9 RID: 9913
		[Serializable]
		public class BtrDriverPhrasesByTrigger : SerializableEnumDictionary<EBtrDriverPhraseTrigger, SoundBankWithSettings>
		{
		}
	}
}
