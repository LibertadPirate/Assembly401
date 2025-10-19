using System;
using Diz.Binding;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200081C RID: 2076
[UsedImplicitly]
public class PointerEventsProxy : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	// Token: 0x17000A68 RID: 2664
	// (get) Token: 0x060043A8 RID: 17320 RVA: 0x001A49F4 File Offset: 0x001A2BF4
	public IBindableEvent OnPointerEnter
	{
		get
		{
			return this.bindableEvent_0;
		}
	}

	// Token: 0x17000A69 RID: 2665
	// (get) Token: 0x060043A9 RID: 17321 RVA: 0x001A49FC File Offset: 0x001A2BFC
	public IBindableEvent OnPointerExit
	{
		get
		{
			return this.bindableEvent_1;
		}
	}

	// Token: 0x060043AA RID: 17322 RVA: 0x001A4A04 File Offset: 0x001A2C04
	public void OnPointerEnter(PointerEventData eventData)
	{
		this.bindableEvent_0.Invoke();
	}

	// Token: 0x060043AB RID: 17323 RVA: 0x001A4A11 File Offset: 0x001A2C11
	public void OnPointerExit(PointerEventData eventData)
	{
		this.bindableEvent_1.Invoke();
	}

	// Token: 0x0400379D RID: 14237
	private readonly BindableEvent bindableEvent_0 = new BindableEvent();

	// Token: 0x0400379E RID: 14238
	private readonly BindableEvent bindableEvent_1 = new BindableEvent();
}
