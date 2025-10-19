using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.Health
{
	// Token: 0x02002063 RID: 8291
	public class InventoryScreenHealthPanel : UIElement
	{
		// Token: 0x060101F0 RID: 66032 RVA: 0x00615258 File Offset: 0x00613458
		public void Awake()
		{
			this.dictionary_0.Clear();
			this.dictionary_0.Add(EBodyPart.Head, this._head);
			this.dictionary_0.Add(EBodyPart.Chest, this._chest);
			this.dictionary_0.Add(EBodyPart.LeftArm, this._leftArm);
			this.dictionary_0.Add(EBodyPart.RightArm, this._rightArm);
			this.dictionary_0.Add(EBodyPart.Stomach, this._stomach);
			this.dictionary_0.Add(EBodyPart.LeftLeg, this._leftLeg);
			this.dictionary_0.Add(EBodyPart.RightLeg, this._rightLeg);
		}

		// Token: 0x060101F1 RID: 66033 RVA: 0x006152F0 File Offset: 0x006134F0
		public void Show(IHealthController healthController, Inventory inventory, SkillManager skillManager, GClass2198 damageHistory = null)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			this._parametersPanel.Show(healthController, inventory, skillManager);
			this.UI.AddDisposable<HealthParametersPanel>(this._parametersPanel);
			this._damageLegend.SetActive(damageHistory != null);
			foreach (KeyValuePair<EBodyPart, BodyPartView> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.Show(healthController, keyValuePair.Key, this.simpleTooltip_0, damageHistory);
				this.UI.AddDisposable<BodyPartView>(keyValuePair.Value);
			}
		}

		// Token: 0x060101F2 RID: 66034 RVA: 0x00227342 File Offset: 0x00225542
		public void SetParametersVisibility(bool value)
		{
			this._parametersPanel.ShowSecondaryParameters(value);
			this._silhouette.SetActive(value);
		}

		// Token: 0x0400C62B RID: 50731
		[SerializeField]
		private HealthParametersPanel _parametersPanel;

		// Token: 0x0400C62C RID: 50732
		[SerializeField]
		private GameObject _silhouette;

		// Token: 0x0400C62D RID: 50733
		[SerializeField]
		private BodyPartView _head;

		// Token: 0x0400C62E RID: 50734
		[SerializeField]
		private BodyPartView _chest;

		// Token: 0x0400C62F RID: 50735
		[SerializeField]
		private BodyPartView _stomach;

		// Token: 0x0400C630 RID: 50736
		[SerializeField]
		private BodyPartView _leftArm;

		// Token: 0x0400C631 RID: 50737
		[SerializeField]
		private BodyPartView _rightArm;

		// Token: 0x0400C632 RID: 50738
		[SerializeField]
		private BodyPartView _leftLeg;

		// Token: 0x0400C633 RID: 50739
		[SerializeField]
		private BodyPartView _rightLeg;

		// Token: 0x0400C634 RID: 50740
		[SerializeField]
		private GameObject _damageLegend;

		// Token: 0x0400C635 RID: 50741
		private readonly Dictionary<EBodyPart, BodyPartView> dictionary_0 = GClass866<EBodyPart>.GetDictWith<BodyPartView>();

		// Token: 0x0400C636 RID: 50742
		private SimpleTooltip simpleTooltip_0;
	}
}
