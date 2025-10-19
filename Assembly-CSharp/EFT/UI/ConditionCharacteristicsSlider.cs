using System;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E37 RID: 7735
	public class ConditionCharacteristicsSlider : UIElement
	{
		// Token: 0x140003DC RID: 988
		// (add) Token: 0x0600ED64 RID: 60772 RVA: 0x005C5B20 File Offset: 0x005C3D20
		// (remove) Token: 0x0600ED65 RID: 60773 RVA: 0x005C5B58 File Offset: 0x005C3D58
		public event Action<float> OnSliderValueChangedEvent
		{
			[CompilerGenerated]
			add
			{
				Action<float> action = this.action_0;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<float> action = this.action_0;
				Action<float> action2;
				do
				{
					action2 = action;
					Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002890 RID: 10384
		// (get) Token: 0x0600ED66 RID: 60774 RVA: 0x0021716E File Offset: 0x0021536E
		public float Single_0
		{
			get
			{
				return this.ginterface37_0.GetCurrentDurabilityFraction();
			}
		}

		// Token: 0x17002891 RID: 10385
		// (get) Token: 0x0600ED67 RID: 60775 RVA: 0x0021717B File Offset: 0x0021537B
		public float Single_1
		{
			get
			{
				return this.ginterface37_0.GetMaxDurabilityFraction();
			}
		}

		// Token: 0x17002892 RID: 10386
		// (get) Token: 0x0600ED68 RID: 60776 RVA: 0x00217188 File Offset: 0x00215388
		public int Int32_0
		{
			get
			{
				return this.ginterface37_0.TemplateDurability();
			}
		}

		// Token: 0x17002893 RID: 10387
		// (get) Token: 0x0600ED69 RID: 60777 RVA: 0x00217195 File Offset: 0x00215395
		public float RealCurrentDurability
		{
			get
			{
				return this.Single_0 * (float)this.Int32_0;
			}
		}

		// Token: 0x17002894 RID: 10388
		// (get) Token: 0x0600ED6A RID: 60778 RVA: 0x002171A5 File Offset: 0x002153A5
		// (set) Token: 0x0600ED6B RID: 60779 RVA: 0x002171CD File Offset: 0x002153CD
		public float Value
		{
			get
			{
				if (this.float_0 <= 0f)
				{
					return 0f;
				}
				return this.float_0 * (float)this.ginterface37_0.TemplateDurability();
			}
			set
			{
				this.method_0(Math.Max(value / (float)this.ginterface37_0.TemplateDurability(), 0f));
			}
		}

		// Token: 0x0600ED6C RID: 60780 RVA: 0x002171ED File Offset: 0x002153ED
		public void Awake()
		{
			this._durabilitySlider.onValueChanged.AddListener(new UnityAction<float>(this.method_0));
			this._maximumSliderValueButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x0600ED6D RID: 60781 RVA: 0x00217227 File Offset: 0x00215427
		public void Show(GInterface37 repairStrategy)
		{
			this.ginterface37_0 = repairStrategy;
		}

		// Token: 0x0600ED6E RID: 60782 RVA: 0x00217230 File Offset: 0x00215430
		public void method_0(float value)
		{
			this.float_0 = value;
			this.SetSliderValues(false);
		}

		// Token: 0x0600ED6F RID: 60783 RVA: 0x005C5B90 File Offset: 0x005C3D90
		public void SetSliderValues(bool setAnchors = true)
		{
			if (setAnchors)
			{
				this._currentDurabilityImage.rectTransform.anchorMax = new Vector2(this.Single_0, 0.5f);
				this._maximumDirabilityImage.rectTransform.anchorMax = new Vector2(this.Single_1, 0.5f);
				this._maxDegradation.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(this.Single_1 - this.vector2_0.x / (float)this.Int32_0), 0.5f);
				this._maxDegradation.rectTransform.anchorMin = new Vector2(Mathf.Clamp01(this.Single_1 - this.vector2_0.y / (float)this.Int32_0), 0.5f);
				Transform transform = this._durabilitySlider.transform;
				((RectTransform)transform).anchorMin = new Vector2(0.01f + this.Single_0, 0.5f);
				((RectTransform)transform).anchorMax = new Vector2(this.Single_1 - this.vector2_0.x / (float)this.Int32_0, 0.5f);
				this._durabilitySlider.minValue = 0.001f;
				float num = this.ginterface37_0.HowMuchRepairScoresCanAccept() / (float)this.ginterface37_0.TemplateDurability();
				this._durabilitySlider.maxValue = num;
				RectTransform rectTransform = this._maximumDurabilityRemovedImage.rectTransform;
				rectTransform.anchorMin = new Vector2(this.Single_0 + num * (float)this.ginterface37_0.TemplateDurability() / (float)this.Int32_0, 0.5f);
				rectTransform.anchorMax = new Vector2(this.Single_1, 0.5f);
				bool flag;
				if (flag = (num < this._durabilitySlider.minValue))
				{
					this._durabilitySlider.maxValue = 0f;
					this._durabilitySlider.minValue = 0f;
					this._durabilitySlider.value = 0f;
				}
				this._durabilitySlider.gameObject.SetActive(!flag);
			}
			RectTransform rectTransform2 = this._selectedDurabilityImage.rectTransform;
			rectTransform2.anchorMin = new Vector2(this.Single_0 / (float)this.Int32_0, 0.5f);
			rectTransform2.anchorMax = new Vector2(this.Single_0 + this.float_0 * (float)this.ginterface37_0.TemplateDurability() / (float)this.Int32_0, 0.5f);
			this._durabilityLabel.text = Math.Round((double)this.RealCurrentDurability, 2).ToString() + "/" + Math.Round((double)(this.Single_1 * (float)this.Int32_0), 2).ToString() + string.Format("<color=white> ({0})</color>", this.Int32_0);
			Action<float> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.float_0);
		}

		// Token: 0x0600ED70 RID: 60784 RVA: 0x005C5E54 File Offset: 0x005C4054
		public void SetSliderActive(bool value)
		{
			Color color = value ? this._criticalColor : this._defaultColor;
			this._durabilityLabel.color = Color.white;
			this._border.color = color;
			this._currentDurabilityImage.color = color;
		}

		// Token: 0x0600ED71 RID: 60785 RVA: 0x00217240 File Offset: 0x00215440
		public void SetSliderInteractable(bool value)
		{
			this._durabilitySlider.interactable = !value;
		}

		// Token: 0x0600ED72 RID: 60786 RVA: 0x00217251 File Offset: 0x00215451
		public void UpdateDegradationPrediction(Vector2 range, bool setMaxValue)
		{
			this.vector2_0 = range;
			this.SetSliderValues(true);
			if (setMaxValue)
			{
				this._durabilitySlider.value = this._durabilitySlider.maxValue;
			}
		}

		// Token: 0x0600ED74 RID: 60788 RVA: 0x00217282 File Offset: 0x00215482
		[CompilerGenerated]
		public void method_1()
		{
			this._durabilitySlider.value = this._durabilitySlider.maxValue;
		}

		// Token: 0x0400B45F RID: 46175
		[SerializeField]
		private Image _border;

		// Token: 0x0400B460 RID: 46176
		[SerializeField]
		private Image _currentDurabilityImage;

		// Token: 0x0400B461 RID: 46177
		[SerializeField]
		private Image _selectedDurabilityImage;

		// Token: 0x0400B462 RID: 46178
		[SerializeField]
		private Image _maximumDirabilityImage;

		// Token: 0x0400B463 RID: 46179
		[SerializeField]
		private Image _maximumDurabilityRemovedImage;

		// Token: 0x0400B464 RID: 46180
		[SerializeField]
		private Image _maxDegradation;

		// Token: 0x0400B465 RID: 46181
		[SerializeField]
		private Slider _durabilitySlider;

		// Token: 0x0400B466 RID: 46182
		[SerializeField]
		private TMP_Text _durabilityLabel;

		// Token: 0x0400B467 RID: 46183
		[SerializeField]
		private Button _maximumSliderValueButton;

		// Token: 0x0400B468 RID: 46184
		[SerializeField]
		private Color _criticalColor;

		// Token: 0x0400B469 RID: 46185
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400B46A RID: 46186
		private float float_0;

		// Token: 0x0400B46B RID: 46187
		[CompilerGenerated]
		private Action<float> action_0;

		// Token: 0x0400B46C RID: 46188
		private Vector2 vector2_0;

		// Token: 0x0400B46D RID: 46189
		private GInterface37 ginterface37_0;
	}
}
