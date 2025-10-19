using System;
using System.Collections.Generic;
using EFT.UI;
using UnityEngine;

// Token: 0x02000820 RID: 2080
public class TabSizeController : UIElement
{
	// Token: 0x060043CB RID: 17355 RVA: 0x0037A3DC File Offset: 0x003785DC
	public void UpdateLayout()
	{
		float num = 0f;
		foreach (TabElement tabElement in this.list_0)
		{
			num = Math.Max(num, tabElement.Width);
		}
		foreach (TabElement tabElement2 in this.list_0)
		{
			tabElement2.SetWidth(num, this._gap);
		}
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x0037A484 File Offset: 0x00378684
	public void Awake()
	{
		foreach (object obj in base.transform)
		{
			TabElement component = ((Transform)obj).gameObject.GetComponent<TabElement>();
			if (!(component == null))
			{
				this.list_0.Add(component);
				this.UI.AddDisposable(component.OnLayoutUpdatedEvent.Subscribe(new Action(this.UpdateLayout)));
			}
		}
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x001A4BA9 File Offset: 0x001A2DA9
	public void OnDestroy()
	{
		base.Dispose();
	}

	// Token: 0x040037B8 RID: 14264
	[SerializeField]
	private float _gap;

	// Token: 0x040037B9 RID: 14265
	private List<TabElement> list_0 = new List<TabElement>();
}
