using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E84 RID: 7812
	public class ReportPanel : UIElement
	{
		// Token: 0x0600F100 RID: 61696 RVA: 0x00219C3C File Offset: 0x00217E3C
		public void Awake()
		{
			this._reportDropdownButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x0600F101 RID: 61697 RVA: 0x00219C5A File Offset: 0x00217E5A
		public void Show(ISession session, string reportAccountId)
		{
			base.ShowGameObject();
			this.iSession = session;
			this.string_0 = reportAccountId;
			this.method_0();
		}

		// Token: 0x0600F102 RID: 61698 RVA: 0x005D4F28 File Offset: 0x005D3128
		public void method_0()
		{
			foreach (KeyValuePair<EReportType, ReportPanel.ReportButton> keyValuePair in this._reportButtons)
			{
				EReportType ereportType;
				ReportPanel.ReportButton reportButton;
				keyValuePair.Deconstruct(out ereportType, out reportButton);
				ReportPanel.ReportButton reportButton2 = reportButton;
				reportButton2.CanvasGroup.SetUnlockStatus(false, true);
				reportButton2.CanvasGroup.gameObject.SetActive(false);
			}
			using (IEnumerator enumerator2 = Enum.GetValues(typeof(EReportType)).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ReportPanel.Class3002 @class = new ReportPanel.Class3002();
					@class.reportPanel_0 = this;
					@class.reportType = (EReportType)enumerator2.Current;
					if (this._availableReports.HasFlag(@class.reportType) && this._reportButtons.TryGetValue(@class.reportType, out @class.buttonStruct))
					{
						if (this.iSession.PlayerAlreadyReported(this.string_0, @class.reportType))
						{
							@class.buttonStruct.CanvasGroup.SetUnlockStatus(false, true);
						}
						else
						{
							@class.buttonStruct.CanvasGroup.SetUnlockStatus(true, true);
							@class.buttonStruct.CanvasGroup.gameObject.SetActive(true);
							@class.buttonStruct.Button.onClick.AddListener(new UnityAction(@class.method_0));
							this.UI.AddDisposable(new Action(@class.method_1));
						}
					}
				}
			}
			this.method_3();
		}

		// Token: 0x0600F103 RID: 61699 RVA: 0x00219C76 File Offset: 0x00217E76
		public void method_1()
		{
			this.bool_0 = !this.bool_0;
			this._reportDropdownPanel.SetActive(this.bool_0);
		}

		// Token: 0x0600F104 RID: 61700 RVA: 0x00219C98 File Offset: 0x00217E98
		public void method_2(EReportType reportType, CanvasGroup buttonCanvas)
		{
			this.iSession.SendReport(reportType, this.string_0, new Callback(this.method_4));
			buttonCanvas.SetUnlockStatus(false, true);
			this.method_3();
			this.method_1();
		}

		// Token: 0x0600F105 RID: 61701 RVA: 0x00219CCC File Offset: 0x00217ECC
		public void method_3()
		{
			this._canvasGroup.SetUnlockStatus(this._reportButtons.Any(new Func<KeyValuePair<EReportType, ReportPanel.ReportButton>, bool>(ReportPanel.Class3001.class3001_0.method_0)), true);
		}

		// Token: 0x0600F106 RID: 61702 RVA: 0x005D50FC File Offset: 0x005D32FC
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) && !RectTransformUtility.RectangleContainsScreenPoint((RectTransform)this._reportDropdownPanel.transform, Input.mousePosition))
			{
				this.method_1();
			}
		}

		// Token: 0x0600F107 RID: 61703 RVA: 0x00219D04 File Offset: 0x00217F04
		public override void Close()
		{
			if (this.bool_0)
			{
				this.method_1();
			}
			base.Close();
		}

		// Token: 0x0600F109 RID: 61705 RVA: 0x00219D22 File Offset: 0x00217F22
		[CompilerGenerated]
		public void method_4(IResult result)
		{
			if (result.Succeed)
			{
				return;
			}
			this._canvasGroup.SetUnlockStatus(true, true);
		}

		// Token: 0x0400B7CB RID: 47051
		[SerializeField]
		private EReportType _availableReports;

		// Token: 0x0400B7CC RID: 47052
		[SerializeField]
		private Dictionary<EReportType, ReportPanel.ReportButton> _reportButtons;

		// Token: 0x0400B7CD RID: 47053
		[SerializeField]
		private Button _reportDropdownButton;

		// Token: 0x0400B7CE RID: 47054
		[SerializeField]
		private GameObject _reportDropdownPanel;

		// Token: 0x0400B7CF RID: 47055
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400B7D0 RID: 47056
		private bool bool_0;

		// Token: 0x0400B7D1 RID: 47057
		private ISession iSession;

		// Token: 0x0400B7D2 RID: 47058
		private string string_0;

		// Token: 0x0200356F RID: 13679
		[Serializable]
		public struct ReportButton
		{
			// Token: 0x040119F3 RID: 72179
			public Button Button;

			// Token: 0x040119F4 RID: 72180
			public CanvasGroup CanvasGroup;
		}

		// Token: 0x02003570 RID: 13680
		[CompilerGenerated]
		[Serializable]
		public class Class3001
		{
			// Token: 0x06014EC3 RID: 85699 RVA: 0x0025B270 File Offset: 0x00259470
			public bool method_0(KeyValuePair<EReportType, ReportPanel.ReportButton> buttonStruct)
			{
				return buttonStruct.Value.CanvasGroup.interactable;
			}

			// Token: 0x040119F5 RID: 72181
			public static readonly ReportPanel.Class3001 class3001_0 = new ReportPanel.Class3001();

			// Token: 0x040119F6 RID: 72182
			public static Func<KeyValuePair<EReportType, ReportPanel.ReportButton>, bool> func_0;
		}

		// Token: 0x02003571 RID: 13681
		[CompilerGenerated]
		public class Class3002
		{
			// Token: 0x06014EC5 RID: 85701 RVA: 0x0025B28B File Offset: 0x0025948B
			public void method_0()
			{
				this.reportPanel_0.method_2(this.reportType, this.buttonStruct.CanvasGroup);
			}

			// Token: 0x06014EC6 RID: 85702 RVA: 0x0025B2A9 File Offset: 0x002594A9
			public void method_1()
			{
				this.buttonStruct.Button.onClick.RemoveAllListeners();
			}

			// Token: 0x040119F7 RID: 72183
			public EReportType reportType;

			// Token: 0x040119F8 RID: 72184
			public ReportPanel.ReportButton buttonStruct;

			// Token: 0x040119F9 RID: 72185
			public ReportPanel reportPanel_0;
		}
	}
}
