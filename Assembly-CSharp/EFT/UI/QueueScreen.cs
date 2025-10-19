using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E7B RID: 7803
	public class QueueScreen : UIElement
	{
		// Token: 0x0600F0C7 RID: 61639 RVA: 0x002198DC File Offset: 0x00217ADC
		public void Awake()
		{
			this._exitButton.OnClick.AddListener(new UnityAction(QueueScreen.Class2998.class2998_0.method_0));
		}

		// Token: 0x0600F0C8 RID: 61640 RVA: 0x005D466C File Offset: 0x005D286C
		public void SetQueue(int place, bool showExitButton)
		{
			base.ShowGameObject();
			this._queuePlace.text = "Place in queue:".Localized(null) + " <b>" + place.ToString() + "</b>";
			this._exitButton.gameObject.SetActive(showExitButton);
		}

		// Token: 0x0400B796 RID: 46998
		[SerializeField]
		private TextMeshProUGUI _queuePlace;

		// Token: 0x0400B797 RID: 46999
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x02003568 RID: 13672
		[CompilerGenerated]
		[Serializable]
		public class Class2998
		{
			// Token: 0x06014E9D RID: 85661 RVA: 0x0025B10C File Offset: 0x0025930C
			public void method_0()
			{
				Application.Quit();
			}

			// Token: 0x040119CE RID: 72142
			public static readonly QueueScreen.Class2998 class2998_0 = new QueueScreen.Class2998();

			// Token: 0x040119CF RID: 72143
			public static UnityAction unityAction_0;
		}
	}
}
