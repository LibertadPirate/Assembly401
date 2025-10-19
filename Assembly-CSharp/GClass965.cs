using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000879 RID: 2169
public class GClass965<T, U> where T : class where U : GClass962<T>
{
	// Token: 0x17000A9B RID: 2715
	// (get) Token: 0x06004612 RID: 17938 RVA: 0x001A64D3 File Offset: 0x001A46D3
	// (set) Token: 0x06004613 RID: 17939 RVA: 0x001A64DB File Offset: 0x001A46DB
	public Rect Bounds
	{
		get
		{
			return this.Rect_0;
		}
		set
		{
			this.Rect_0 = value;
			this.method_1();
		}
	}

	// Token: 0x17000A9C RID: 2716
	// (get) Token: 0x06004614 RID: 17940 RVA: 0x001A64EA File Offset: 0x001A46EA
	// (set) Token: 0x06004615 RID: 17941 RVA: 0x001A64F2 File Offset: 0x001A46F2
	public float SizeLimit
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			this.Float_0 = value;
			this.method_1();
		}
	}

	// Token: 0x06004616 RID: 17942 RVA: 0x001A6501 File Offset: 0x001A4701
	public virtual GClass962<T> CreateQuadrant(GClass962<T> parent, Rect bounds)
	{
		return new GClass962<T>(parent, bounds);
	}

	// Token: 0x06004617 RID: 17943 RVA: 0x003879D8 File Offset: 0x00385BD8
	public void Insert(T nodeData, Rect bounds)
	{
		if (this.Rect_0.width != 0f)
		{
			if (this.Rect_0.height != 0f)
			{
				if (bounds.width != 0f)
				{
					if (bounds.height != 0f)
					{
						if (this.Gclass962_0 == null)
						{
							this.Gclass962_0 = this.CreateQuadrant(null, this.Rect_0);
						}
						GClass962<T> value = this.Gclass962_0.method_0(nodeData, bounds, this.Float_0);
						if (this.Idictionary_0 == null)
						{
							this.Idictionary_0 = new Dictionary<T, GClass962<T>>();
						}
						this.Idictionary_0[nodeData] = value;
						return;
					}
				}
				throw new ArgumentException("Bounds width or height is zero");
			}
		}
		throw new ArgumentException("Own bounds width or height is zero");
	}

	// Token: 0x06004618 RID: 17944 RVA: 0x001A650A File Offset: 0x001A470A
	public IEnumerable<T> GetNodesInside(Rect bounds)
	{
		GClass965<T, U>.Class603 @class = new GClass965<T, U>.Class603(-2);
		@class.gclass965_0 = this;
		@class.rect_1 = bounds;
		return @class;
	}

	// Token: 0x06004619 RID: 17945 RVA: 0x001A6521 File Offset: 0x001A4721
	public bool HasNodesInside(Rect bounds)
	{
		return this.Gclass962_0 != null && this.Gclass962_0.method_2(bounds);
	}

	// Token: 0x0600461A RID: 17946 RVA: 0x00387A94 File Offset: 0x00385C94
	public IEnumerable<GClass961<T>> method_0(Rect bounds)
	{
		List<GClass961<T>> list = new List<GClass961<T>>();
		if (this.Gclass962_0 != null)
		{
			this.Gclass962_0.method_1(list, bounds);
		}
		return list;
	}

	// Token: 0x0600461B RID: 17947 RVA: 0x00387AC0 File Offset: 0x00385CC0
	public bool Remove(T node)
	{
		GClass962<T> gclass;
		if (this.Idictionary_0 != null && this.Idictionary_0.TryGetValue(node, out gclass))
		{
			gclass.method_3(node);
			this.Idictionary_0.Remove(node);
			return true;
		}
		return false;
	}

	// Token: 0x0600461C RID: 17948 RVA: 0x00387B00 File Offset: 0x00385D00
	public void method_1()
	{
		this.Gclass962_0 = null;
		foreach (GClass961<T> gclass in this.method_0(this.Rect_0))
		{
			this.Insert(gclass.Node, gclass.Bounds);
		}
	}

	// Token: 0x04003A88 RID: 14984
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x04003A89 RID: 14985
	[NonSerialized]
	public float Float_0 = 2f;

	// Token: 0x04003A8A RID: 14986
	[NonSerialized]
	public GClass962<T> Gclass962_0;

	// Token: 0x04003A8B RID: 14987
	[NonSerialized]
	public IDictionary<T, GClass962<T>> Idictionary_0;
}
