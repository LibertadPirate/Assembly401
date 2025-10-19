using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E6D RID: 7789
	public class PlayerLevelPanel : MonoBehaviour
	{
		// Token: 0x0600F044 RID: 61508 RVA: 0x005D2D88 File Offset: 0x005D0F88
		public void Set(int level, ESideType side)
		{
			bool flag = side == ESideType.Pmc;
			base.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			this._level.text = string.Format("{0:D2}", level);
			PlayerLevelPanel.SetLevelIcon(this._icon, level);
		}

		// Token: 0x0600F045 RID: 61509 RVA: 0x005D2DD4 File Offset: 0x005D0FD4
		public static void SetLevelIcon(Image image, int level)
		{
			image.sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("Level Icons/rank" + ((level > 80) ? 80 : (((int)((float)level / 5f) + 1) * 5)).ToString());
			image.preserveAspect = true;
		}

		// Token: 0x0400B70E RID: 46862
		private const int int_0 = 80;

		// Token: 0x0400B70F RID: 46863
		[SerializeField]
		private TextMeshProUGUI _level;

		// Token: 0x0400B710 RID: 46864
		[SerializeField]
		private Image _icon;
	}
}
