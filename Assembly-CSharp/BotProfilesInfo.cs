using System;
using TMPro;
using UnityEngine;

// Token: 0x020007FC RID: 2044
public class BotProfilesInfo : MonoBehaviour
{
	// Token: 0x06004318 RID: 17176 RVA: 0x001A45AC File Offset: 0x001A27AC
	public void UpdateData(GClass406 group)
	{
		this.gclass406_0 = group;
		this.field.text = this.gclass406_0.Struct.MessageInfo();
		base.gameObject.SetActive(true);
	}

	// Token: 0x040036E4 RID: 14052
	public TextMeshProUGUI field;

	// Token: 0x040036E5 RID: 14053
	private GClass406 gclass406_0;
}
