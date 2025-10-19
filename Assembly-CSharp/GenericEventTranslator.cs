using System;
using UnityEngine;

// Token: 0x020005BA RID: 1466
public class GenericEventTranslator : MonoBehaviour
{
	// Token: 0x06003007 RID: 12295 RVA: 0x0019671E File Offset: 0x0019491E
	public void PlaySoundBank(string bankType)
	{
		if (string.IsNullOrEmpty(bankType))
		{
			Debug.LogError("Soundbank is null: " + bankType);
			return;
		}
		Action<string> onSoundBankPlay = this.OnSoundBankPlay;
		if (onSoundBankPlay == null)
		{
			return;
		}
		onSoundBankPlay(bankType);
	}

	// Token: 0x040025FC RID: 9724
	public Action<string> OnSoundBankPlay;
}
