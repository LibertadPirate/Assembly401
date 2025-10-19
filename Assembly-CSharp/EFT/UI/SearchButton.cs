using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DDF RID: 7647
	public class SearchButton : Button
	{
		// Token: 0x17002822 RID: 10274
		// (get) Token: 0x0600EA50 RID: 59984 RVA: 0x00214879 File Offset: 0x00212A79
		public OnEventClass<bool> OnSearchStatusChanged
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x0600EA51 RID: 59985 RVA: 0x005B93B8 File Offset: 0x005B75B8
		public override void Awake()
		{
			base.Awake();
			base.onClick.AddListener(new UnityAction(this.method_0));
			if (this._stopSearchButton != null)
			{
				this._stopSearchButton.onClick.AddListener(new UnityAction(this.method_1));
			}
		}

		// Token: 0x0600EA52 RID: 59986 RVA: 0x00214881 File Offset: 0x00212A81
		public void Show()
		{
			if (this == null)
			{
				return;
			}
			this.SetSearchStatus(false, true);
		}

		// Token: 0x0600EA53 RID: 59987 RVA: 0x005B940C File Offset: 0x005B760C
		public void SetEnabled(bool value)
		{
			if (this == null)
			{
				return;
			}
			base.interactable = value;
			CanvasGroup component = base.GetComponent<CanvasGroup>();
			if (!(component == null))
			{
				component.SetUnlockStatus(value, true);
			}
		}

		// Token: 0x0600EA54 RID: 59988 RVA: 0x005B9444 File Offset: 0x005B7644
		public void SetSearchStatus(bool active, bool changeButtonEnabling = true)
		{
			if (this == null)
			{
				return;
			}
			this._loader.SetActive(active);
			this._searchIcon.SetActive(!active);
			this._buttonCaption.text = (active ? "SEARCHING...".Localized(null).ToUpper() : "SEARCH".Localized(null).ToUpper());
			if (this._stopSearchButton != null)
			{
				this._stopSearchButton.gameObject.SetActive(active);
			}
			if (changeButtonEnabling)
			{
				base.interactable = !active;
			}
			this.bool_0 = active;
		}

		// Token: 0x0600EA55 RID: 59989 RVA: 0x005B94DC File Offset: 0x005B76DC
		public void Close()
		{
			if (this == null)
			{
				return;
			}
			if (this._stopSearchButton != null)
			{
				this._stopSearchButton.gameObject.SetActive(false);
			}
			this._loader.SetActive(false);
			this._searchIcon.SetActive(false);
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600EA57 RID: 59991 RVA: 0x002148A8 File Offset: 0x00212AA8
		[CompilerGenerated]
		public void method_0()
		{
			this.gclass1626_0.Invoke(!this.bool_0);
		}

		// Token: 0x0600EA58 RID: 59992 RVA: 0x002148BE File Offset: 0x00212ABE
		[CompilerGenerated]
		public void method_1()
		{
			this.gclass1626_0.Invoke(false);
		}

		// Token: 0x0400B1CA RID: 45514
		private const string string_0 = "SEARCHING...";

		// Token: 0x0400B1CB RID: 45515
		private const string string_1 = "SEARCH";

		// Token: 0x0400B1CC RID: 45516
		[SerializeField]
		private TMP_Text _buttonCaption;

		// Token: 0x0400B1CD RID: 45517
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B1CE RID: 45518
		[SerializeField]
		private GameObject _searchIcon;

		// Token: 0x0400B1CF RID: 45519
		[SerializeField]
		private Button _stopSearchButton;

		// Token: 0x0400B1D0 RID: 45520
		private bool bool_0;

		// Token: 0x0400B1D1 RID: 45521
		private readonly OnEventClass<bool> gclass1626_0 = new OnEventClass<bool>();
	}
}
