using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x0200141E RID: 5150
	public class BoostPanel : AbstractPanel<Requirement>
	{
		// Token: 0x0600A575 RID: 42357 RVA: 0x001E5D58 File Offset: 0x001E3F58
		public void Awake()
		{
			this._boostButton.OnClick.AddListener(new UnityAction(BoostPanel.Class1978.class1978_0.method_0));
		}

		// Token: 0x0600A576 RID: 42358 RVA: 0x004F171C File Offset: 0x004EF91C
		public override Task ShowContents()
		{
			BoostPanel.Struct671 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.boostPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BoostPanel.Struct671>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A577 RID: 42359 RVA: 0x001E5D89 File Offset: 0x001E3F89
		public override void SetInfo()
		{
		}

		// Token: 0x0600A578 RID: 42360 RVA: 0x001E5D8B File Offset: 0x001E3F8B
		public override void Close()
		{
			this._boostRequirementsPanel.Close();
			base.Close();
		}

		// Token: 0x040085FD RID: 34301
		[SerializeField]
		private RequirementsPanel _boostRequirementsPanel;

		// Token: 0x040085FE RID: 34302
		[SerializeField]
		private DefaultUIButton _boostButton;

		// Token: 0x040085FF RID: 34303
		[SerializeField]
		private TextMeshProUGUI _boostInfo;

		// Token: 0x02002DDF RID: 11743
		[CompilerGenerated]
		[Serializable]
		public class Class1978
		{
			// Token: 0x060134F7 RID: 79095 RVA: 0x00249B49 File Offset: 0x00247D49
			public void method_0()
			{
				Debug.LogError("Not implemented");
			}

			// Token: 0x0400FF76 RID: 65398
			public static readonly BoostPanel.Class1978 class1978_0 = new BoostPanel.Class1978();

			// Token: 0x0400FF77 RID: 65399
			public static UnityAction unityAction_0;
		}
	}
}
