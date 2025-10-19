using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000878 RID: 2168
public class GClass962<T> where T : class
{
	// Token: 0x06004607 RID: 17927 RVA: 0x001A647B File Offset: 0x001A467B
	public virtual GClass962<T> CreateQuadrant(GClass962<T> parent, Rect bounds)
	{
		return new GClass962<T>(parent, bounds);
	}

	// Token: 0x06004608 RID: 17928 RVA: 0x001A6484 File Offset: 0x001A4684
	public GClass962(GClass962<T> parent, Rect bounds)
	{
		this.Gclass962_0 = parent;
		if (bounds.width != 0f)
		{
			if (bounds.height != 0f)
			{
				this.Rect_0_1 = bounds;
				return;
			}
		}
		Debug.LogError("Width or height is zero");
	}

	// Token: 0x17000A99 RID: 2713
	// (get) Token: 0x06004609 RID: 17929 RVA: 0x001A64C3 File Offset: 0x001A46C3
	public GClass962<T> GClass962_0
	{
		get
		{
			return this.Gclass962_0;
		}
	}

	// Token: 0x17000A9A RID: 2714
	// (get) Token: 0x0600460A RID: 17930 RVA: 0x001A64CB File Offset: 0x001A46CB
	public Rect Rect_0
	{
		get
		{
			return this.Rect_0_1;
		}
	}

	// Token: 0x0600460B RID: 17931 RVA: 0x00387360 File Offset: 0x00385560
	public List<T> GetDataList()
	{
		if (this.List_0 == null)
		{
			return null;
		}
		List<T> list = new List<T>();
		foreach (GClass961<T> gclass in this.List_0)
		{
			list.Add(gclass.Node);
		}
		return list;
	}

	// Token: 0x0600460C RID: 17932 RVA: 0x003873CC File Offset: 0x003855CC
	public GClass962<T> method_0(T node, Rect bounds, float sizeLimit)
	{
		if (bounds.width != 0f)
		{
			if (bounds.height != 0f)
			{
				GClass962<T> gclass = this;
				for (;;)
				{
					float num = gclass.Rect_0_1.width / 2f;
					if (num < 1f)
					{
						num = 1f;
					}
					float num2 = gclass.Rect_0_1.height / 2f;
					if (num2 < 1f)
					{
						num2 = 1f;
					}
					Rect rect = new Rect(gclass.Rect_0_1.xMin, gclass.Rect_0_1.yMin, num, num2);
					Rect rect2 = new Rect(gclass.Rect_0_1.xMin + num, gclass.Rect_0_1.yMin, num, num2);
					Rect rect3 = new Rect(gclass.Rect_0_1.xMin, gclass.Rect_0_1.yMin + num2, num, num2);
					Rect rect4 = new Rect(gclass.Rect_0_1.xMin + num, gclass.Rect_0_1.yMin + num2, num, num2);
					GClass962<T> gclass2 = null;
					if (gclass.Rect_0_1.width > sizeLimit && gclass.Rect_0_1.height > sizeLimit)
					{
						if (rect.Contains(bounds))
						{
							if (gclass.Gclass962_1 == null)
							{
								gclass.Gclass962_1 = this.CreateQuadrant(gclass, rect);
							}
							gclass2 = gclass.Gclass962_1;
						}
						else if (rect2.Contains(bounds))
						{
							if (gclass.Gclass962_2 == null)
							{
								gclass.Gclass962_2 = this.CreateQuadrant(gclass, rect2);
							}
							gclass2 = gclass.Gclass962_2;
						}
						else if (rect3.Contains(bounds))
						{
							if (gclass.Gclass962_3 == null)
							{
								gclass.Gclass962_3 = this.CreateQuadrant(gclass, rect3);
							}
							gclass2 = gclass.Gclass962_3;
						}
						else if (rect4.Contains(bounds))
						{
							if (gclass.Gclass962_4 == null)
							{
								gclass.Gclass962_4 = this.CreateQuadrant(gclass, rect4);
							}
							gclass2 = gclass.Gclass962_4;
						}
					}
					if (gclass2 == null)
					{
						break;
					}
					gclass = gclass2;
				}
				GClass961<T> item = new GClass961<T>(node, bounds);
				if (gclass.List_0 == null)
				{
					gclass.List_0 = new List<GClass961<T>>();
				}
				gclass.List_0.Add(item);
				return gclass;
			}
		}
		throw new ArgumentException("Can not have bounds with zero width or height");
	}

	// Token: 0x0600460D RID: 17933 RVA: 0x003875E0 File Offset: 0x003857E0
	public void method_1(List<GClass961<T>> nodes, Rect bounds)
	{
		if (bounds.IsEmpty())
		{
			return;
		}
		float num = this.Rect_0_1.width / 2f;
		float num2 = this.Rect_0_1.height / 2f;
		Rect rect = new Rect(this.Rect_0_1.xMin, this.Rect_0_1.yMin, num, num2);
		Rect rect2 = new Rect(this.Rect_0_1.xMin + num, this.Rect_0_1.yMin, num, num2);
		Rect rect3 = new Rect(this.Rect_0_1.xMin, this.Rect_0_1.yMin + num2, num, num2);
		Rect rect4 = new Rect(this.Rect_0_1.xMin + num, this.Rect_0_1.yMin + num2, num, num2);
		if (rect.Overlaps(bounds) && this.Gclass962_1 != null)
		{
			this.Gclass962_1.method_1(nodes, bounds);
		}
		if (rect2.Overlaps(bounds) && this.Gclass962_2 != null)
		{
			this.Gclass962_2.method_1(nodes, bounds);
		}
		if (rect3.Overlaps(bounds) && this.Gclass962_3 != null)
		{
			this.Gclass962_3.method_1(nodes, bounds);
		}
		if (rect4.Overlaps(bounds) && this.Gclass962_4 != null)
		{
			this.Gclass962_4.method_1(nodes, bounds);
		}
		GClass962<T>.smethod_0(this.List_0, nodes, bounds);
	}

	// Token: 0x0600460E RID: 17934 RVA: 0x00387728 File Offset: 0x00385928
	public static void smethod_0(List<GClass961<T>> last, List<GClass961<T>> nodes, Rect bounds)
	{
		if (last != null)
		{
			foreach (GClass961<T> gclass in last)
			{
				if (gclass.Bounds.Overlaps(bounds))
				{
					nodes.Add(gclass);
				}
			}
		}
	}

	// Token: 0x0600460F RID: 17935 RVA: 0x0038778C File Offset: 0x0038598C
	public bool method_2(Rect bounds)
	{
		if (bounds.IsEmpty())
		{
			return false;
		}
		float num = this.Rect_0_1.width / 2f;
		float num2 = this.Rect_0_1.height / 2f;
		Rect rect = new Rect(this.Rect_0_1.xMin, this.Rect_0_1.yMin, num, num2);
		Rect rect2 = new Rect(this.Rect_0_1.xMin + num, this.Rect_0_1.yMin, num, num2);
		Rect rect3 = new Rect(this.Rect_0_1.xMin, this.Rect_0_1.yMin + num2, num, num2);
		Rect rect4 = new Rect(this.Rect_0_1.xMin + num, this.Rect_0_1.yMin + num2, num, num2);
		bool flag = false;
		if (rect.Overlaps(bounds) && this.Gclass962_1 != null)
		{
			flag = this.Gclass962_1.method_2(bounds);
		}
		if (!flag && rect2.Overlaps(bounds) && this.Gclass962_2 != null)
		{
			flag = this.Gclass962_2.method_2(bounds);
		}
		if (!flag && rect3.Overlaps(bounds) && this.Gclass962_3 != null)
		{
			flag = this.Gclass962_3.method_2(bounds);
		}
		if (!flag && rect4.Overlaps(bounds) && this.Gclass962_4 != null)
		{
			flag = this.Gclass962_4.method_2(bounds);
		}
		if (!flag)
		{
			flag = GClass962<T>.smethod_1(this.List_0, bounds);
		}
		return flag;
	}

	// Token: 0x06004610 RID: 17936 RVA: 0x003878F0 File Offset: 0x00385AF0
	public static bool smethod_1(List<GClass961<T>> last, Rect bounds)
	{
		if (last != null)
		{
			using (List<GClass961<T>>.Enumerator enumerator = last.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Bounds.Overlaps(bounds))
					{
						return true;
					}
				}
				return false;
			}
			bool result;
			return result;
		}
		return false;
	}

	// Token: 0x06004611 RID: 17937 RVA: 0x00387954 File Offset: 0x00385B54
	public bool method_3(T node)
	{
		bool result = false;
		if (this.List_0 != null)
		{
			int num = 0;
			using (List<GClass961<T>>.Enumerator enumerator = this.List_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Node == node)
					{
						result = true;
						this.List_0.RemoveAt(num);
						break;
					}
					num++;
				}
			}
		}
		return result;
	}

	// Token: 0x04003A81 RID: 14977
	[NonSerialized]
	public GClass962<T> Gclass962_0;

	// Token: 0x04003A82 RID: 14978
	[NonSerialized]
	public Rect Rect_0_1;

	// Token: 0x04003A83 RID: 14979
	[NonSerialized]
	public List<GClass961<T>> List_0;

	// Token: 0x04003A84 RID: 14980
	[NonSerialized]
	public GClass962<T> Gclass962_1;

	// Token: 0x04003A85 RID: 14981
	[NonSerialized]
	public GClass962<T> Gclass962_2;

	// Token: 0x04003A86 RID: 14982
	[NonSerialized]
	public GClass962<T> Gclass962_3;

	// Token: 0x04003A87 RID: 14983
	[NonSerialized]
	public GClass962<T> Gclass962_4;
}
