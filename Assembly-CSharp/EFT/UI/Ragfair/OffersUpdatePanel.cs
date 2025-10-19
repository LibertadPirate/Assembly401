using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI.Settings;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A1 RID: 8353
	public class OffersUpdatePanel : UIElement
	{
		// Token: 0x060104A3 RID: 66723 RVA: 0x00229365 File Offset: 0x00227565
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x060104A4 RID: 66724 RVA: 0x00621834 File Offset: 0x0061FA34
		public void Show(int onePageCount, int currentPage, int pageCount, Action onUpdate, Action<int> onPageClicked)
		{
			this.method_0();
			this.int_0 = currentPage;
			this.int_1 = pageCount;
			this.action_0 = onUpdate;
			this.action_1 = onPageClicked;
			base.ShowGameObject();
			this.method_1(currentPage);
			GClass1085 settings = Singleton<SharedGameSettingsClass>.Instance.Game.Settings;
			this.UI.AddDisposable(SettingDropDown.BindDropDownToSetting<int>(this._pagesCountDropdown, settings.RagfairLinesCount, OffersUpdatePanel.readOnlyCollection_0, new Func<int, string>(OffersUpdatePanel.Class3458.class3458_0.method_0)));
			this.UI.SubscribeState<int>(settings.RagfairLinesCount, new Action<int>(OffersUpdatePanel.Class3458.class3458_0.method_1));
			this.UI.AddDisposable<DropDownBox>(this._pagesCountDropdown);
		}

		// Token: 0x060104A5 RID: 66725 RVA: 0x00621904 File Offset: 0x0061FB04
		public void method_0()
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			this._updateButton.OnClick.AddListener(new UnityAction(this.method_2));
			this._previousPageButton.onClick.AddListener(new UnityAction(this.method_3));
			this._nextPageButton.onClick.AddListener(new UnityAction(this.method_4));
			this._firstPageButton.onClick.AddListener(new UnityAction(this.method_5));
			this._lastPageButton.onClick.AddListener(new UnityAction(this.method_6));
			for (int i = 0; i < 5; i++)
			{
				this.list_0.Add(UnityEngine.Object.Instantiate<PageButton>(this._pageButton, this._buttonsContainer));
			}
		}

		// Token: 0x060104A6 RID: 66726 RVA: 0x006219D8 File Offset: 0x0061FBD8
		public void method_1(int currentPage)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				PageButton pageButton = this.list_0[i];
				int num = i + (currentPage - 2);
				if (num >= 0 && num < this.int_1)
				{
					pageButton.Show(currentPage == num, num, this.action_1);
				}
				else
				{
					pageButton.HideGameObject();
				}
			}
			this._previousPageButton.gameObject.SetActive(currentPage > 0);
			this._nextPageButton.gameObject.SetActive(currentPage < this.int_1 - 1 && this.int_1 > 1);
			this._firstPageButton.gameObject.SetActive(currentPage > 1);
			this._lastPageButton.gameObject.SetActive(currentPage < this.int_1 - 2);
			this._updateButton.gameObject.SetActive(currentPage < this.int_1 - 1);
			this._pagesCountDropdown.gameObject.SetActive(this.int_1 > 1);
		}

		// Token: 0x060104A9 RID: 66729 RVA: 0x0022939D File Offset: 0x0022759D
		[CompilerGenerated]
		public void method_2()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060104AA RID: 66730 RVA: 0x002293AF File Offset: 0x002275AF
		[CompilerGenerated]
		public void method_3()
		{
			this.action_1(this.int_0 - 1);
		}

		// Token: 0x060104AB RID: 66731 RVA: 0x002293C4 File Offset: 0x002275C4
		[CompilerGenerated]
		public void method_4()
		{
			this.action_1(this.int_0 + 1);
		}

		// Token: 0x060104AC RID: 66732 RVA: 0x002293D9 File Offset: 0x002275D9
		[CompilerGenerated]
		public void method_5()
		{
			this.action_1(0);
		}

		// Token: 0x060104AD RID: 66733 RVA: 0x002293E7 File Offset: 0x002275E7
		[CompilerGenerated]
		public void method_6()
		{
			this.action_1(this.int_1 - 1);
		}

		// Token: 0x0400C872 RID: 51314
		private static readonly ReadOnlyCollection<int> readOnlyCollection_0 = Array.AsReadOnly<int>(new int[]
		{
			15,
			30,
			50,
			100
		});

		// Token: 0x0400C873 RID: 51315
		[SerializeField]
		private DefaultUIButton _updateButton;

		// Token: 0x0400C874 RID: 51316
		[SerializeField]
		private DropDownBox _pagesCountDropdown;

		// Token: 0x0400C875 RID: 51317
		[SerializeField]
		private PageButton _pageButton;

		// Token: 0x0400C876 RID: 51318
		[SerializeField]
		private RectTransform _buttonsContainer;

		// Token: 0x0400C877 RID: 51319
		[SerializeField]
		private Button _previousPageButton;

		// Token: 0x0400C878 RID: 51320
		[SerializeField]
		private Button _nextPageButton;

		// Token: 0x0400C879 RID: 51321
		[SerializeField]
		private Button _firstPageButton;

		// Token: 0x0400C87A RID: 51322
		[SerializeField]
		private Button _lastPageButton;

		// Token: 0x0400C87B RID: 51323
		private readonly List<PageButton> list_0 = new List<PageButton>();

		// Token: 0x0400C87C RID: 51324
		private int int_0;

		// Token: 0x0400C87D RID: 51325
		private int int_1;

		// Token: 0x0400C87E RID: 51326
		private Action action_0;

		// Token: 0x0400C87F RID: 51327
		private Action<int> action_1;

		// Token: 0x0400C880 RID: 51328
		private bool bool_0;

		// Token: 0x020037FF RID: 14335
		[CompilerGenerated]
		[Serializable]
		public class Class3458
		{
			// Token: 0x0601568E RID: 87694 RVA: 0x00260F1F File Offset: 0x0025F11F
			public string method_0(int x)
			{
				return x.ToString();
			}

			// Token: 0x0601568F RID: 87695 RVA: 0x00260F28 File Offset: 0x0025F128
			public void method_1(int _)
			{
				Singleton<SharedGameSettingsClass>.Instance.Game.Save().HandleExceptions();
			}

			// Token: 0x0401226F RID: 74351
			public static readonly OffersUpdatePanel.Class3458 class3458_0 = new OffersUpdatePanel.Class3458();

			// Token: 0x04012270 RID: 74352
			public static Func<int, string> func_0;

			// Token: 0x04012271 RID: 74353
			public static Action<int> action_0;
		}
	}
}
