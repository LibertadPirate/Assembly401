using System;
using TMPro;
using UnityEngine;

// Token: 0x020007F5 RID: 2037
public class BotGroupInfo : MonoBehaviour
{
	// Token: 0x060042FF RID: 17151 RVA: 0x001A448A File Offset: 0x001A268A
	public void UpdateData(GStruct21 group)
	{
		this.gstruct21_0 = group;
		this.field.text = this.gstruct21_0.MessageInfo();
		base.gameObject.SetActive(true);
	}

	// Token: 0x040036B9 RID: 14009
	public TextMeshProUGUI field;

	// Token: 0x040036BA RID: 14010
	private GStruct21 gstruct21_0;
}
