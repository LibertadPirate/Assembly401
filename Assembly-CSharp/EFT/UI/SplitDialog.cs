using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E93 RID: 7827
	public class SplitDialog : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		// Token: 0x0600F172 RID: 61810 RVA: 0x0021A1A6 File Offset: 0x002183A6
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(this._window, false);
			this._closeButton.onClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600F173 RID: 61811 RVA: 0x005D7A8C File Offset: 0x005D5C8C
		public void Show(string title, int maxValue, Vector2 position, Action<int> acceptAction, Action cancelAction, SplitDialog.ESplitDialogType type = SplitDialog.ESplitDialogType.Step)
		{
			this.Show(title, 1, maxValue, 1, maxValue, maxValue / 2 + 1, position, acceptAction, cancelAction, type, false);
		}

		// Token: 0x0600F174 RID: 61812 RVA: 0x005D7AB4 File Offset: 0x005D5CB4
		public void Show(string title, int minSliderValue, int maxSliderValue, int minValue, int maxValue, int currentValue, Vector2 position, Action<int> acceptAction, Action cancelAction, SplitDialog.ESplitDialogType type = SplitDialog.ESplitDialogType.Step, bool allowZero = false)
		{
			base.gameObject.SetActive(true);
			base.transform.SetAsLastSibling();
			this._title.text = title;
			this._window.position = position;
			this.method_1();
			this.action_0 = acceptAction;
			this.action_1 = cancelAction;
			if (type <= SplitDialog.ESplitDialogType.Float)
			{
				this.method_0(new Action(this.method_3));
				this._stepSlider.gameObject.SetActive(false);
				this._intSlider.gameObject.SetActive(true);
				this._intSlider.Show(minSliderValue, maxSliderValue, minValue, maxValue, currentValue, allowZero);
				this._intSlider.Focus();
				return;
			}
			if (type != SplitDialog.ESplitDialogType.Step)
			{
				throw new ArgumentOutOfRangeException("type", type, null);
			}
			this.method_0(new Action(this.method_4));
			this._intSlider.gameObject.SetActive(false);
			this._stepSlider.gameObject.SetActive(true);
			this._stepSlider.Show(minValue, maxValue, currentValue);
			this._stepSlider.Focus();
		}

		// Token: 0x0600F175 RID: 61813 RVA: 0x0021A1DB File Offset: 0x002183DB
		public void Accept()
		{
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F176 RID: 61814 RVA: 0x0021A1ED File Offset: 0x002183ED
		public void method_0(Action action)
		{
			this.action_2 = action;
			this._acceptButton.onClick.RemoveAllListeners();
			this._acceptButton.onClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x0600F177 RID: 61815 RVA: 0x0021A222 File Offset: 0x00218422
		public void OnPointerDown(PointerEventData eventData)
		{
			base.transform.SetAsLastSibling();
		}

		// Token: 0x0600F178 RID: 61816 RVA: 0x005D7BD0 File Offset: 0x005D5DD0
		public void method_1()
		{
			this._window.CorrectPositionResolution(default(MarginsStruct));
		}

		// Token: 0x0600F179 RID: 61817 RVA: 0x0021A22F File Offset: 0x0021842F
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600F17B RID: 61819 RVA: 0x0021A245 File Offset: 0x00218445
		[CompilerGenerated]
		public void method_2()
		{
			this.action_1();
		}

		// Token: 0x0600F17C RID: 61820 RVA: 0x0021A252 File Offset: 0x00218452
		[CompilerGenerated]
		public void method_3()
		{
			this.action_0(this._intSlider.CurrentValue());
		}

		// Token: 0x0600F17D RID: 61821 RVA: 0x0021A26A File Offset: 0x0021846A
		[CompilerGenerated]
		public void method_4()
		{
			this.action_0((int)this._stepSlider.CurrentValue());
		}

		// Token: 0x0600F17E RID: 61822 RVA: 0x0021A283 File Offset: 0x00218483
		[CompilerGenerated]
		public void method_5()
		{
			this.action_2();
		}

		// Token: 0x0400B821 RID: 47137
		[SerializeField]
		private RectTransform _window;

		// Token: 0x0400B822 RID: 47138
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400B823 RID: 47139
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400B824 RID: 47140
		[SerializeField]
		private Button _acceptButton;

		// Token: 0x0400B825 RID: 47141
		[SerializeField]
		private StepSlider _stepSlider;

		// Token: 0x0400B826 RID: 47142
		[SerializeField]
		private IntSlider _intSlider;

		// Token: 0x0400B827 RID: 47143
		[SerializeField]
		private CustomTextMeshProUGUI _title;

		// Token: 0x0400B828 RID: 47144
		private Action<int> action_0;

		// Token: 0x0400B829 RID: 47145
		private Action action_1;

		// Token: 0x0400B82A RID: 47146
		private Action action_2;

		// Token: 0x0200358A RID: 13706
		public enum ESplitDialogType
		{
			// Token: 0x04011A38 RID: 72248
			Int,
			// Token: 0x04011A39 RID: 72249
			Float,
			// Token: 0x04011A3A RID: 72250
			Step
		}
	}
}
