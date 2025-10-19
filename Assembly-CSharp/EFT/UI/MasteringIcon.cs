using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EAE RID: 7854
	public class MasteringIcon : ItemIconView
	{
		// Token: 0x0600F21D RID: 61981 RVA: 0x0021AB0F File Offset: 0x00218D0F
		public void Show(KeyValuePair<string, MasterSkillClass> masteringSkill, Action<bool, PointerEventData> onHover)
		{
			base.ShowGameObject();
			this._mastering.gameObject.SetActive(true);
			this.UpdateProgress(masteringSkill.Value);
			base.Show(Singleton<ItemFactoryClass>.Instance.GetPresetItem(masteringSkill.Key), onHover, null);
		}

		// Token: 0x0600F21E RID: 61982 RVA: 0x005D98D4 File Offset: 0x005D7AD4
		public void UpdateProgress(MasterSkillClass mastering)
		{
			this._progress.text = string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", (int)(mastering.LevelProgress * (float)mastering.LevelingThreshold), mastering.LevelingThreshold);
			this._masteringText.text = (mastering.Level + 1).ToString();
		}

		// Token: 0x0600F21F RID: 61983 RVA: 0x0021AB4E File Offset: 0x00218D4E
		public override void OnHoverEnd(PointerEventData eventData)
		{
			this._levelUpGlow.gameObject.SetActive(false);
			base.OnHoverEnd(eventData);
		}

		// Token: 0x0400B8BE RID: 47294
		[SerializeField]
		private CustomTextMeshProUGUI _progress;

		// Token: 0x0400B8BF RID: 47295
		[SerializeField]
		private Image _levelUpGlow;

		// Token: 0x0400B8C0 RID: 47296
		[SerializeField]
		private GameObject _mastering;

		// Token: 0x0400B8C1 RID: 47297
		[SerializeField]
		private CustomTextMeshProUGUI _masteringText;
	}
}
