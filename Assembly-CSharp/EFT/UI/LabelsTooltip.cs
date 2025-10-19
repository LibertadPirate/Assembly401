using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EAC RID: 7852
	public abstract class LabelsTooltip : Tooltip
	{
		// Token: 0x0600F215 RID: 61973 RVA: 0x005D96E8 File Offset: 0x005D78E8
		public virtual void Show(string title, int labelsCount)
		{
			base.Show(new Vector2(10f, 10f), 0f);
			this.method_1(labelsCount);
			this._headerText.text = title.Localized(null);
			foreach (LabelContentRow labelContentRow in this._labelsPool)
			{
				labelContentRow.HideGameObject();
			}
			this._labelsParent.gameObject.SetActive(labelsCount > 0);
			if (this._conditionsText != null)
			{
				this._conditionsText.gameObject.SetActive(labelsCount > 0);
			}
			if (this._layoutElement != null)
			{
				this._layoutElement.enabled = (labelsCount > 0);
			}
		}

		// Token: 0x0600F216 RID: 61974 RVA: 0x005D97C0 File Offset: 0x005D79C0
		public void method_1(int labelsCount)
		{
			if (this._labelsPool.Count >= labelsCount)
			{
				return;
			}
			int num = labelsCount - this._labelsPool.Count;
			for (int i = 0; i < num; i++)
			{
				LabelContentRow item = this._labelsParent.InstantiatePrefab(this._labelTemplate);
				this._labelsPool.Add(item);
			}
		}

		// Token: 0x0600F217 RID: 61975 RVA: 0x0021AA95 File Offset: 0x00218C95
		public LabelsTooltip()
		{
		}

		// Token: 0x0400B8B6 RID: 47286
		[SerializeField]
		private TMP_Text _headerText;

		// Token: 0x0400B8B7 RID: 47287
		[SerializeField]
		private GameObject _labelTemplate;

		// Token: 0x0400B8B8 RID: 47288
		[SerializeField]
		private Transform _labelsParent;

		// Token: 0x0400B8B9 RID: 47289
		[SerializeField]
		private Transform _conditionsText;

		// Token: 0x0400B8BA RID: 47290
		[SerializeField]
		private LayoutElement _layoutElement;

		// Token: 0x0400B8BB RID: 47291
		[SerializeField]
		protected List<LabelContentRow> _labelsPool;
	}
}
