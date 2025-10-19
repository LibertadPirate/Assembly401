using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200082A RID: 2090
public class ScrollBarButtons : MonoBehaviour
{
	// Token: 0x0600440F RID: 17423 RVA: 0x0037B55C File Offset: 0x0037975C
	public void Start()
	{
		ScrollBarButtons.Class586 @class = new ScrollBarButtons.Class586();
		@class.scrollbar = base.GetComponent<Scrollbar>();
		this._positiveButton.onClick.AddListener(new UnityAction(@class.method_0));
		this._negativeButton.onClick.AddListener(new UnityAction(@class.method_1));
	}

	// Token: 0x040037ED RID: 14317
	[SerializeField]
	private Button _positiveButton;

	// Token: 0x040037EE RID: 14318
	[SerializeField]
	private Button _negativeButton;

	// Token: 0x02002515 RID: 9493
	[CompilerGenerated]
	public class Class586
	{
		// Token: 0x06011637 RID: 71223 RVA: 0x00234AF2 File Offset: 0x00232CF2
		public void method_0()
		{
			this.scrollbar.value += 0.1f;
		}

		// Token: 0x06011638 RID: 71224 RVA: 0x00234B0B File Offset: 0x00232D0B
		public void method_1()
		{
			this.scrollbar.value -= 0.1f;
		}

		// Token: 0x0400DAE2 RID: 56034
		public Scrollbar scrollbar;
	}
}
