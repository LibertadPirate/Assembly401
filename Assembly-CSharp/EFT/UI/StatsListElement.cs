using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DBB RID: 7611
	public class StatsListElement : MonoBehaviour
	{
		// Token: 0x0600E924 RID: 59684 RVA: 0x005B54B4 File Offset: 0x005B36B4
		public void Show(ProfileStats.GClass787 statInfo)
		{
			switch (statInfo.Type)
			{
			case ProfileStats.EStatType.Date:
				this.Show(LocaleManagerClass.LocaleManagerClass.method_4(statInfo.Caption), null, statInfo.Value.ToString());
				return;
			case ProfileStats.EStatType.DateTime:
				this.Show(LocaleManagerClass.LocaleManagerClass.method_4(statInfo.Caption), null, statInfo.Value.ToString());
				return;
			case ProfileStats.EStatType.Experience:
				this.Show(LocaleManagerClass.LocaleManagerClass.method_4(statInfo.Caption), statInfo.Value.ToString(), null);
				return;
			default:
				this.Show(LocaleManagerClass.LocaleManagerClass.method_4(statInfo.Caption), null, statInfo.Value.ToString());
				return;
			}
		}

		// Token: 0x0600E925 RID: 59685 RVA: 0x005B5568 File Offset: 0x005B3768
		public void Show(string caption)
		{
			this._caption.gameObject.SetActive(true);
			this._caption.text = caption;
			Image component = base.GetComponent<Image>();
			if (component != null)
			{
				component.color = Color.black;
			}
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600E926 RID: 59686 RVA: 0x005B55BC File Offset: 0x005B37BC
		public void Show(string statFieldId, string xp, [CanBeNull] string value)
		{
			this._statFieldId.gameObject.SetActive(true);
			this._statFieldId.text = statFieldId;
			if (!string.IsNullOrEmpty(xp))
			{
				this._xp.gameObject.SetActive(true);
				this._xp.text = xp;
				this._xpIcon.gameObject.SetActive(true);
			}
			if (!string.IsNullOrEmpty(value))
			{
				this._value.gameObject.SetActive(true);
				this._value.text = value;
			}
			Image component = base.GetComponent<Image>();
			if (component != null)
			{
				component.color = new Color(0.0627451f, 0.0627451f, 0.0627451f, 1f);
			}
			base.gameObject.SetActive(true);
		}

		// Token: 0x0400B0B0 RID: 45232
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B0B1 RID: 45233
		[SerializeField]
		private CustomTextMeshProUGUI _statFieldId;

		// Token: 0x0400B0B2 RID: 45234
		[SerializeField]
		private CustomTextMeshProUGUI _xp;

		// Token: 0x0400B0B3 RID: 45235
		[SerializeField]
		private CustomTextMeshProUGUI _value;

		// Token: 0x0400B0B4 RID: 45236
		[SerializeField]
		private Image _xpIcon;
	}
}
