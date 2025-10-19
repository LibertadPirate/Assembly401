using System;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F72 RID: 8050
	[UsedImplicitly]
	public class PaginationPanel : SerializedMonoBehaviour
	{
		// Token: 0x0400BE46 RID: 48710
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public Button FirstPageButton;

		// Token: 0x0400BE47 RID: 48711
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public Button LastPageButton;

		// Token: 0x0400BE48 RID: 48712
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public Button PreviousPageButton;

		// Token: 0x0400BE49 RID: 48713
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public Button NextPageButton;

		// Token: 0x0400BE4A RID: 48714
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public PageButton PageButtonTemplate;

		// Token: 0x0400BE4B RID: 48715
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public Transform PageButtonsRoot;

		// Token: 0x0400BE4C RID: 48716
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		public int PageButtonsCount;
	}
}
