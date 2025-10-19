using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000E99 RID: 3737
public class GClass1623<T, U> : GInterface156<U>, IEnumerable<U>, IEnumerable
{
	// Token: 0x06007337 RID: 29495 RVA: 0x001C5759 File Offset: 0x001C3959
	public GClass1623(GClass1624<T, U> dictionary)
	{
		this.Gclass1624_0 = dictionary;
	}

	// Token: 0x06007338 RID: 29496 RVA: 0x001C5768 File Offset: 0x001C3968
	public IEnumerator<U> GetEnumerator()
	{
		return this.Gclass1624_0.Values.GetEnumerator();
	}

	// Token: 0x06007339 RID: 29497 RVA: 0x001C577A File Offset: 0x001C397A
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x1400014B RID: 331
	// (add) Token: 0x0600733A RID: 29498 RVA: 0x001C5782 File Offset: 0x001C3982
	// (remove) Token: 0x0600733B RID: 29499 RVA: 0x001C5790 File Offset: 0x001C3990
	public event Action<U> ItemAdded
	{
		add
		{
			this.Gclass1624_0.ItemAdded += value;
		}
		remove
		{
			this.Gclass1624_0.ItemAdded -= value;
		}
	}

	// Token: 0x1400014C RID: 332
	// (add) Token: 0x0600733C RID: 29500 RVA: 0x001C579E File Offset: 0x001C399E
	// (remove) Token: 0x0600733D RID: 29501 RVA: 0x001C57AC File Offset: 0x001C39AC
	public event Action<U> ItemRemoved
	{
		add
		{
			this.Gclass1624_0.ItemRemoved += value;
		}
		remove
		{
			this.Gclass1624_0.ItemRemoved -= value;
		}
	}

	// Token: 0x1400014D RID: 333
	// (add) Token: 0x0600733E RID: 29502 RVA: 0x001C57BA File Offset: 0x001C39BA
	// (remove) Token: 0x0600733F RID: 29503 RVA: 0x001C57C8 File Offset: 0x001C39C8
	public event Action<IEnumerable<U>> ItemsAdded
	{
		add
		{
			this.Gclass1624_0.ItemsAdded += value;
		}
		remove
		{
			this.Gclass1624_0.ItemsAdded -= value;
		}
	}

	// Token: 0x1400014E RID: 334
	// (add) Token: 0x06007340 RID: 29504 RVA: 0x001C57D6 File Offset: 0x001C39D6
	// (remove) Token: 0x06007341 RID: 29505 RVA: 0x001C57E4 File Offset: 0x001C39E4
	public event Action<IEnumerable<U>> ItemsRemoved
	{
		add
		{
			this.Gclass1624_0.ItemsRemoved += value;
		}
		remove
		{
			this.Gclass1624_0.ItemsRemoved -= value;
		}
	}

	// Token: 0x1400014F RID: 335
	// (add) Token: 0x06007342 RID: 29506 RVA: 0x001C57F2 File Offset: 0x001C39F2
	// (remove) Token: 0x06007343 RID: 29507 RVA: 0x001C5800 File Offset: 0x001C3A00
	public event Action AllItemsRemoved
	{
		add
		{
			this.Gclass1624_0.AllItemsRemoved += value;
		}
		remove
		{
			this.Gclass1624_0.AllItemsRemoved -= value;
		}
	}

	// Token: 0x040063BF RID: 25535
	[NonSerialized]
	public GClass1624<T, U> Gclass1624_0;
}
