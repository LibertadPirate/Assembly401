using System;
using System.Text;
using EFT;
using TMPro;
using UnityEngine;

// Token: 0x020007FE RID: 2046
public class BotZoneDebugInfo : MonoBehaviour
{
	// Token: 0x0600431B RID: 17179 RVA: 0x00378404 File Offset: 0x00376604
	public void UpdateData(string nameZone, int[] blocks)
	{
		if (blocks == null)
		{
			return;
		}
		base.gameObject.SetActive(true);
		StringBuilder stringBuilder = new StringBuilder(nameZone);
		stringBuilder.Append(":  ");
		foreach (int num in blocks)
		{
			if (num > 0 && num < 40)
			{
				stringBuilder.Append(((WildSpawnType)(num - 1)).ToString());
				stringBuilder.Append(',');
			}
		}
		string text = stringBuilder.ToString();
		if (this.field != null)
		{
			this.field.text = text;
		}
	}

	// Token: 0x040036E6 RID: 14054
	public TextMeshProUGUI field;
}
