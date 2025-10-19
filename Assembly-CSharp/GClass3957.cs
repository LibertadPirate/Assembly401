using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UI.Map;

// Token: 0x020020D1 RID: 8401
public class GClass3957
{
	// Token: 0x17002B6C RID: 11116
	// (get) Token: 0x060106D0 RID: 67280 RVA: 0x0062BE8C File Offset: 0x0062A08C
	// (set) Token: 0x060106D1 RID: 67281 RVA: 0x0022ADE3 File Offset: 0x00228FE3
	public EntryPoint SelectedPoint
	{
		get
		{
			if (this.Bool_0 && this.EntryPoint_0 != null)
			{
				return this.EntryPoint_0;
			}
			EntryPoint entryPoint_ = this.List_0.Where(new Func<EntryPoint, bool>(GClass3957.Class3508.class3508_0.method_0)).PickRandom<EntryPoint>();
			this.EntryPoint_0 = entryPoint_;
			return this.EntryPoint_0;
		}
		set
		{
			this.EntryPoint_0 = value;
		}
	}

	// Token: 0x17002B6D RID: 11117
	// (get) Token: 0x060106D2 RID: 67282 RVA: 0x0022ADEC File Offset: 0x00228FEC
	public EntryPoint LastPoint
	{
		get
		{
			return this.List_0.Last<EntryPoint>();
		}
	}

	// Token: 0x060106D3 RID: 67283 RVA: 0x0062BEF0 File Offset: 0x0062A0F0
	public GClass3957(bool allowSelection, EntryPoint[] points)
	{
		this.Bool_0 = allowSelection;
		this.List_0 = points.OrderByDescending(new Func<EntryPoint, int>(GClass3957.Class3508.class3508_0.method_1)).ToList<EntryPoint>();
		if (points.Length == 1)
		{
			points[0].Disable();
		}
		else if (points.Length > 1)
		{
			this.List_0.Add(null);
		}
		this.Select(this.List_0.Last<EntryPoint>());
	}

	// Token: 0x060106D4 RID: 67284 RVA: 0x0062BF70 File Offset: 0x0062A170
	public void SelectPrev()
	{
		this.Int_0++;
		if (this.Int_0 >= this.List_0.Count)
		{
			this.Int_0 = 0;
		}
		this.Select(this.List_0[this.Int_0]);
	}

	// Token: 0x060106D5 RID: 67285 RVA: 0x0062BFBC File Offset: 0x0062A1BC
	public void SelectNext()
	{
		this.Int_0--;
		if (this.Int_0 < 0)
		{
			this.Int_0 = this.List_0.Count - 1;
		}
		this.Select(this.List_0[this.Int_0]);
	}

	// Token: 0x060106D6 RID: 67286 RVA: 0x0022ADF9 File Offset: 0x00228FF9
	public void Select(EntryPoint point)
	{
		this.SelectedPoint = point;
		this.Int_0 = this.List_0.IndexOf(point);
	}

	// Token: 0x060106D7 RID: 67287 RVA: 0x0022AE14 File Offset: 0x00229014
	public void Free()
	{
		this.List_0 = null;
		this.EntryPoint_0 = null;
	}

	// Token: 0x0400CA8B RID: 51851
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CA8C RID: 51852
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CA8D RID: 51853
	[NonSerialized]
	public List<EntryPoint> List_0;

	// Token: 0x0400CA8E RID: 51854
	[NonSerialized]
	public EntryPoint EntryPoint_0;

	// Token: 0x02003849 RID: 14409
	[CompilerGenerated]
	[Serializable]
	public class Class3508
	{
		// Token: 0x0601576C RID: 87916 RVA: 0x002619AC File Offset: 0x0025FBAC
		public bool method_0(EntryPoint x)
		{
			return x != null;
		}

		// Token: 0x0601576D RID: 87917 RVA: 0x002619B2 File Offset: 0x0025FBB2
		public int method_1(EntryPoint x)
		{
			return x.Index;
		}

		// Token: 0x04012369 RID: 74601
		public static readonly GClass3957.Class3508 class3508_0 = new GClass3957.Class3508();

		// Token: 0x0401236A RID: 74602
		public static Func<EntryPoint, bool> func_0;

		// Token: 0x0401236B RID: 74603
		public static Func<EntryPoint, int> func_1;
	}
}
