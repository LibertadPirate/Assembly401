using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200208A RID: 8330
	public class CancellableFiltersPanel : UIElement
	{
		// Token: 0x060103D1 RID: 66513 RVA: 0x002289FB File Offset: 0x00226BFB
		public void Awake()
		{
			this._expandButton.onClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x060103D2 RID: 66514 RVA: 0x0061D478 File Offset: 0x0061B678
		public void Show(RagFairClass ragfair)
		{
			CancellableFiltersPanel.Class3443 @class = new CancellableFiltersPanel.Class3443();
			@class.ragfair = ragfair;
			this.gclass3942_0 = @class.ragfair.CancellableFilters;
			base.ShowGameObject();
			this.UI.AddDisposable<GClass3823<GClass3940, CancellableFilterPanel>>(new GClass3823<GClass3940, CancellableFilterPanel>(this.gclass3942_0.HorizontalFilters, this._horizontalFilterPanel, this._horizontalContainer, new Action<GClass3940, CancellableFilterPanel>(@class.method_0)));
			this.UI.AddDisposable<GClass3823<GClass3940, CancellableFilterPanel>>(new GClass3823<GClass3940, CancellableFilterPanel>(this.gclass3942_0.VerticalFilters, this._verticalFilterPanel, this._verticalContainer, new Action<GClass3940, CancellableFilterPanel>(@class.method_1)));
			this.UI.AddDisposable(this.gclass3942_0.HorizontalFilters.ItemsChanged.Subscribe(new Action(this.method_3)));
			this.method_2();
			this.UI.AddDisposable(this.gclass3942_0.HorizontalFilters.ItemsChanged.Subscribe(new Action(this.method_2)));
			this.UI.AddDisposable(this.gclass3942_0.VerticalFilters.ItemsChanged.Subscribe(new Action(this.method_1)));
			this.method_1();
			this.method_3();
			this.method_0(false);
		}

		// Token: 0x060103D3 RID: 66515 RVA: 0x00228A19 File Offset: 0x00226C19
		public void method_0(bool status)
		{
			this.bool_0 = status;
			this._verticalPanel.gameObject.SetActive(status);
			if (status)
			{
				this.method_3();
			}
		}

		// Token: 0x060103D4 RID: 66516 RVA: 0x0061D5B0 File Offset: 0x0061B7B0
		public void method_1()
		{
			bool active = this.gclass3942_0.VerticalFilters.Count > 0;
			this._verticalContainer.gameObject.SetActive(active);
			this._expandButton.gameObject.SetActive(active);
		}

		// Token: 0x060103D5 RID: 66517 RVA: 0x0061D5F4 File Offset: 0x0061B7F4
		public void method_2()
		{
			bool active = this.gclass3942_0.HorizontalFilters.Count > 0;
			this._horizontalContainer.gameObject.SetActive(active);
		}

		// Token: 0x060103D6 RID: 66518 RVA: 0x00228A3C File Offset: 0x00226C3C
		public void method_3()
		{
			if (this == null)
			{
				return;
			}
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = StaticManager.BeginCoroutine(this.method_4());
		}

		// Token: 0x060103D7 RID: 66519 RVA: 0x00228A6C File Offset: 0x00226C6C
		public IEnumerator method_4()
		{
			CancellableFiltersPanel.Class3444 @class = new CancellableFiltersPanel.Class3444(0);
			@class.cancellableFiltersPanel_0 = this;
			return @class;
		}

		// Token: 0x060103D9 RID: 66521 RVA: 0x00228A83 File Offset: 0x00226C83
		[CompilerGenerated]
		public void method_5()
		{
			this.method_0(!this.bool_0);
		}

		// Token: 0x0400C777 RID: 51063
		[SerializeField]
		private GameObject _verticalPanel;

		// Token: 0x0400C778 RID: 51064
		[SerializeField]
		private Button _expandButton;

		// Token: 0x0400C779 RID: 51065
		[SerializeField]
		private CancellableFilterPanel _horizontalFilterPanel;

		// Token: 0x0400C77A RID: 51066
		[SerializeField]
		private RectTransform _horizontalContainer;

		// Token: 0x0400C77B RID: 51067
		[SerializeField]
		private CancellableFilterPanel _verticalFilterPanel;

		// Token: 0x0400C77C RID: 51068
		[SerializeField]
		private RectTransform _verticalContainer;

		// Token: 0x0400C77D RID: 51069
		private GClass3942 gclass3942_0;

		// Token: 0x0400C77E RID: 51070
		private bool bool_0;

		// Token: 0x0400C77F RID: 51071
		private Coroutine coroutine_0;

		// Token: 0x020037EC RID: 14316
		[CompilerGenerated]
		public class Class3443
		{
			// Token: 0x0601565A RID: 87642 RVA: 0x00260D00 File Offset: 0x0025EF00
			public void method_0(GClass3940 item, CancellableFilterPanel view)
			{
				view.Show(this.ragfair, item);
			}

			// Token: 0x0601565B RID: 87643 RVA: 0x00260D0F File Offset: 0x0025EF0F
			public void method_1(GClass3940 item, CancellableFilterPanel view)
			{
				view.Show(this.ragfair, item);
			}

			// Token: 0x04012230 RID: 74288
			public RagFairClass ragfair;
		}
	}
}
