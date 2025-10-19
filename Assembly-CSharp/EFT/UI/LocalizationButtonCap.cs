using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E49 RID: 7753
	public class LocalizationButtonCap : UIElement
	{
		// Token: 0x170028C7 RID: 10439
		// (get) Token: 0x0600EEA6 RID: 61094 RVA: 0x00217F15 File Offset: 0x00216115
		// (set) Token: 0x0600EEA7 RID: 61095 RVA: 0x00217F1D File Offset: 0x0021611D
		public CanvasGroup CanvasGroup { get; set; }

		// Token: 0x0600EEA8 RID: 61096 RVA: 0x00217F26 File Offset: 0x00216126
		public void Awake()
		{
			this._toggleSpawner.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
			this.CanvasGroup = base.gameObject.GetOrAddComponent<CanvasGroup>();
		}

		// Token: 0x0600EEA9 RID: 61097 RVA: 0x00217F5A File Offset: 0x0021615A
		public void method_0(bool value)
		{
			if (!this._loader.activeSelf)
			{
				Action<bool> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(value);
			}
		}

		// Token: 0x0600EEAA RID: 61098 RVA: 0x00217F7A File Offset: 0x0021617A
		public void Show(Action<bool> onClick)
		{
			this.action_0 = onClick;
			this.SetLoadedStatus(string.Empty, false);
		}

		// Token: 0x0600EEAB RID: 61099 RVA: 0x00217F8F File Offset: 0x0021618F
		public void SetLoadedStatus(string text, bool value)
		{
			this._loader.SetActive(!value);
			this._toggleSpawner.gameObject.SetActive(value);
			this._toggleSpawner.vmethod_0(text, 36);
		}

		// Token: 0x0600EEAC RID: 61100 RVA: 0x00217FBF File Offset: 0x002161BF
		public void SetToggle(bool value)
		{
			this._toggleSpawner.SpawnedObject.Boolean_0 = value;
		}

		// Token: 0x0400B57E RID: 46462
		[SerializeField]
		private UIAnimatedToggleSpawner _toggleSpawner;

		// Token: 0x0400B57F RID: 46463
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B580 RID: 46464
		private Action<bool> action_0;

		// Token: 0x0400B581 RID: 46465
		[CompilerGenerated]
		private CanvasGroup canvasGroup_0;
	}
}
