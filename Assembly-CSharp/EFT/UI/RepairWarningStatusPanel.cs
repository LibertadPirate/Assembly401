using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E3A RID: 7738
	public class RepairWarningStatusPanel : UIElement
	{
		// Token: 0x17002899 RID: 10393
		// (get) Token: 0x0600ED97 RID: 60823 RVA: 0x005C6E48 File Offset: 0x005C5048
		public RepairWarningStatus RepairWarningStatus_0
		{
			get
			{
				if (this.repairWarningStatus_0 != null)
				{
					return this.repairWarningStatus_0;
				}
				this.repairWarningStatus_0 = UnityEngine.Object.Instantiate<RepairWarningStatus>(this._warningPanelTemplate);
				this.repairWarningStatus_0.transform.SetParent(this._warningsPlaceholder, false);
				return this.repairWarningStatus_0;
			}
		}

		// Token: 0x1700289A RID: 10394
		// (get) Token: 0x0600ED98 RID: 60824 RVA: 0x005C6E98 File Offset: 0x005C5098
		public RepairWarningStatus RepairWarningStatus_1
		{
			get
			{
				if (this.repairWarningStatus_1 != null)
				{
					return this.repairWarningStatus_1;
				}
				this.repairWarningStatus_1 = UnityEngine.Object.Instantiate<RepairWarningStatus>(this._infoPanelTemplate);
				this.repairWarningStatus_1.transform.SetParent(this._warningsPlaceholder, false);
				return this.repairWarningStatus_1;
			}
		}

		// Token: 0x1700289B RID: 10395
		// (get) Token: 0x0600ED99 RID: 60825 RVA: 0x005C6EE8 File Offset: 0x005C50E8
		public RepairWarningStatus RepairWarningStatus_2
		{
			get
			{
				if (this.repairWarningStatus_2 != null)
				{
					return this.repairWarningStatus_2;
				}
				this.repairWarningStatus_2 = UnityEngine.Object.Instantiate<RepairWarningStatus>(this._commonBuffPanelTemplate);
				this.repairWarningStatus_2.transform.SetParent(this._warningsPlaceholder, false);
				return this.repairWarningStatus_2;
			}
		}

		// Token: 0x1700289C RID: 10396
		// (get) Token: 0x0600ED9A RID: 60826 RVA: 0x005C6F38 File Offset: 0x005C5138
		public RepairWarningStatus RepairWarningStatus_3
		{
			get
			{
				if (this.repairWarningStatus_3 != null)
				{
					return this.repairWarningStatus_3;
				}
				this.repairWarningStatus_3 = UnityEngine.Object.Instantiate<RepairWarningStatus>(this._rareBuffPanelTemplate);
				this.repairWarningStatus_3.transform.SetParent(this._warningsPlaceholder, false);
				return this.repairWarningStatus_3;
			}
		}

		// Token: 0x0600ED9B RID: 60827 RVA: 0x005C6F88 File Offset: 0x005C5188
		public void ShowDurabilityWarning(float percent)
		{
			if (percent > 0f)
			{
				this.RepairWarningStatus_0.Show(string.Format("Repair will take out {0} to {1} points of maximum durability".Localized(null), Math.Round((double)this.vector2_0.x, 1), Math.Round((double)this.vector2_0.y, 1)));
				return;
			}
			this.RepairWarningStatus_0.Close();
		}

		// Token: 0x0600ED9C RID: 60828 RVA: 0x002173C8 File Offset: 0x002155C8
		public void ShowBuffPossibilityInfo(bool isVisible)
		{
			if (isVisible)
			{
				this.RepairWarningStatus_1.Show(string.Format("Repair/RepairKit/CanEnhance".Localized(null), Array.Empty<object>()));
				return;
			}
			this.RepairWarningStatus_1.Close();
		}

		// Token: 0x0600ED9D RID: 60829 RVA: 0x002173F9 File Offset: 0x002155F9
		public void ShowCommonBuffInfo(bool isVisible)
		{
			if (isVisible)
			{
				this.RepairWarningStatus_2.Show(string.Format("Repair/HasCommonBuff".Localized(null), Array.Empty<object>()));
				return;
			}
			this.RepairWarningStatus_2.Close();
		}

		// Token: 0x0600ED9E RID: 60830 RVA: 0x0021742A File Offset: 0x0021562A
		public void ShowRareBuffInfo(bool isVisible)
		{
			if (isVisible)
			{
				this.RepairWarningStatus_3.Show(string.Format("Repair/HasRareBuff".Localized(null), Array.Empty<object>()));
				return;
			}
			this.RepairWarningStatus_3.Close();
		}

		// Token: 0x0600ED9F RID: 60831 RVA: 0x005C6FF4 File Offset: 0x005C51F4
		public void SetCriticalCondition(ERepairStatusWarning repairStatus, bool hasError, bool isWarningPanelVisible = true)
		{
			if (this.dictionary_0.ContainsKey(repairStatus) && !hasError)
			{
				this.dictionary_0[repairStatus].Close();
				this.dictionary_0.Remove(repairStatus);
			}
			else if (!this.dictionary_0.ContainsKey(repairStatus) && hasError)
			{
				RepairWarningStatus repairWarningStatus = UnityEngine.Object.Instantiate<RepairWarningStatus>(this._errorPanelTemplate);
				if (isWarningPanelVisible)
				{
					repairWarningStatus.transform.SetParent(this._warningsPlaceholder, false);
					repairWarningStatus.Show(repairStatus.ToString().Localized(null));
				}
				this.dictionary_0.Add(repairStatus, repairWarningStatus);
			}
			this._characteristicsSlider.SetSliderActive(this.dictionary_0.ContainsKey(ERepairStatusWarning.BrokenItem));
			this._characteristicsSlider.SetSliderInteractable(this.dictionary_0.ContainsKey(ERepairStatusWarning.BrokenItem));
			OnEventClass<ERepairStatusWarning?> onRepairStatusChanged = this.OnRepairStatusChanged;
			if (onRepairStatusChanged != null)
			{
				onRepairStatusChanged.Invoke(this.dictionary_0.Keys.Any<ERepairStatusWarning>() ? new ERepairStatusWarning?(this.dictionary_0.Keys.Max<ERepairStatusWarning>()) : null);
			}
			this.method_0(!this.dictionary_0.ContainsKey(ERepairStatusWarning.ExceptionRepairItem));
		}

		// Token: 0x0600EDA0 RID: 60832 RVA: 0x0021745B File Offset: 0x0021565B
		public void method_0(bool value)
		{
			this._repairerParametersPanel.interactable = value;
			this._repairerParametersPanel.alpha = (value ? 1f : 0.3f);
		}

		// Token: 0x0600EDA1 RID: 60833 RVA: 0x00217483 File Offset: 0x00215683
		public void UpdateDegradationPrediction(Vector2 range)
		{
			this.vector2_0 = range;
		}

		// Token: 0x0400B492 RID: 46226
		[SerializeField]
		private RepairWarningStatus _errorPanelTemplate;

		// Token: 0x0400B493 RID: 46227
		[SerializeField]
		private RepairWarningStatus _warningPanelTemplate;

		// Token: 0x0400B494 RID: 46228
		[SerializeField]
		private RepairWarningStatus _infoPanelTemplate;

		// Token: 0x0400B495 RID: 46229
		[SerializeField]
		private RepairWarningStatus _commonBuffPanelTemplate;

		// Token: 0x0400B496 RID: 46230
		[SerializeField]
		private RepairWarningStatus _rareBuffPanelTemplate;

		// Token: 0x0400B497 RID: 46231
		[SerializeField]
		private RectTransform _warningsPlaceholder;

		// Token: 0x0400B498 RID: 46232
		[SerializeField]
		private ConditionCharacteristicsSlider _characteristicsSlider;

		// Token: 0x0400B499 RID: 46233
		[SerializeField]
		private CanvasGroup _repairerParametersPanel;

		// Token: 0x0400B49A RID: 46234
		[NonSerialized]
		public readonly OnEventClass<ERepairStatusWarning?> OnRepairStatusChanged = new OnEventClass<ERepairStatusWarning?>();

		// Token: 0x0400B49B RID: 46235
		private readonly Dictionary<ERepairStatusWarning, RepairWarningStatus> dictionary_0 = new Dictionary<ERepairStatusWarning, RepairWarningStatus>();

		// Token: 0x0400B49C RID: 46236
		private RepairWarningStatus repairWarningStatus_0;

		// Token: 0x0400B49D RID: 46237
		private RepairWarningStatus repairWarningStatus_1;

		// Token: 0x0400B49E RID: 46238
		private RepairWarningStatus repairWarningStatus_2;

		// Token: 0x0400B49F RID: 46239
		private RepairWarningStatus repairWarningStatus_3;

		// Token: 0x0400B4A0 RID: 46240
		private Vector2 vector2_0;
	}
}
