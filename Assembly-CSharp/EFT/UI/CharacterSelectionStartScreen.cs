using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D9C RID: 7580
	public class CharacterSelectionStartScreen : MonoBehaviour
	{
		// Token: 0x0600E830 RID: 59440 RVA: 0x005B221C File Offset: 0x005B041C
		public void Awake()
		{
			this._acceptButton.onClick.AddListener(new UnityAction(this.method_0));
			this._backButton.onClick.AddListener(new UnityAction(this.method_1));
			this._usecButton.onValueChanged.AddListener(new UnityAction<bool>(this.method_2));
			this._bearButton.onValueChanged.AddListener(new UnityAction<bool>(this.method_3));
		}

		// Token: 0x0600E831 RID: 59441 RVA: 0x00212D25 File Offset: 0x00210F25
		public void Show(Action<CharacterSelectionStartScreen.PMC> acceptAction, Action backAction)
		{
			this.action_0 = acceptAction;
			this.action_1 = backAction;
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600E832 RID: 59442 RVA: 0x00212D41 File Offset: 0x00210F41
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600E834 RID: 59444 RVA: 0x00212D57 File Offset: 0x00210F57
		[CompilerGenerated]
		public void method_0()
		{
			this.action_0(this.pmc_0);
		}

		// Token: 0x0600E835 RID: 59445 RVA: 0x00212D6A File Offset: 0x00210F6A
		[CompilerGenerated]
		public void method_1()
		{
			this.action_1();
		}

		// Token: 0x0600E836 RID: 59446 RVA: 0x00212D77 File Offset: 0x00210F77
		[CompilerGenerated]
		public void method_2(bool arg)
		{
			this.pmc_0 = CharacterSelectionStartScreen.PMC.USEC;
		}

		// Token: 0x0600E837 RID: 59447 RVA: 0x00212D80 File Offset: 0x00210F80
		[CompilerGenerated]
		public void method_3(bool arg)
		{
			this.pmc_0 = CharacterSelectionStartScreen.PMC.BEAR;
		}

		// Token: 0x0400AFCC RID: 45004
		[SerializeField]
		private Button _acceptButton;

		// Token: 0x0400AFCD RID: 45005
		[SerializeField]
		private Button _backButton;

		// Token: 0x0400AFCE RID: 45006
		[SerializeField]
		private AnimatedToggle _usecButton;

		// Token: 0x0400AFCF RID: 45007
		[SerializeField]
		private AnimatedToggle _bearButton;

		// Token: 0x0400AFD0 RID: 45008
		private Action<CharacterSelectionStartScreen.PMC> action_0;

		// Token: 0x0400AFD1 RID: 45009
		private Action action_1;

		// Token: 0x0400AFD2 RID: 45010
		private CharacterSelectionStartScreen.PMC pmc_0;

		// Token: 0x020033EA RID: 13290
		public enum PMC
		{
			// Token: 0x0401149E RID: 70814
			USEC,
			// Token: 0x0401149F RID: 70815
			BEAR
		}
	}
}
