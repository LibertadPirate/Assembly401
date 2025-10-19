using System;
using System.Collections.Generic;

// Token: 0x020011E0 RID: 4576
public class GClass2263<T>
{
	// Token: 0x06008FA2 RID: 36770 RVA: 0x004AC170 File Offset: 0x004AA370
	public GClass2263(IEnumerable<T> values)
	{
		foreach (T item in values)
		{
			this.Set.Add(item);
		}
		this.GetHashCode();
	}

	// Token: 0x06008FA3 RID: 36771 RVA: 0x001D8395 File Offset: 0x001D6595
	public static bool operator ==(GClass2263<T> set1, GClass2263<T> set2)
	{
		return (set1 != null && set2 != null && set1.Equals(set2)) || (set1 == null && set2 == null);
	}

	// Token: 0x06008FA4 RID: 36772 RVA: 0x001D83B1 File Offset: 0x001D65B1
	public static bool operator !=(GClass2263<T> set1, GClass2263<T> set2)
	{
		return !(set1 == set2);
	}

	// Token: 0x06008FA5 RID: 36773 RVA: 0x001D83BD File Offset: 0x001D65BD
	public override bool Equals(object obj)
	{
		return obj != null && this.GetHashCode() == obj.GetHashCode();
	}

	// Token: 0x06008FA6 RID: 36774 RVA: 0x004AC1D8 File Offset: 0x004AA3D8
	public override int GetHashCode()
	{
		if (this.Int_0 != 0)
		{
			return this.Int_0;
		}
		List<object> list = new List<object>();
		foreach (T t in this.Set)
		{
			int num = this.method_0(new object[]
			{
				t.GetType(),
				t
			});
			list.Add(num);
		}
		this.Int_0 = this.method_0(list.ToArray());
		return this.Int_0;
	}

	// Token: 0x06008FA7 RID: 36775 RVA: 0x004AC284 File Offset: 0x004AA484
	public int method_0(object[] fields)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i] != null)
			{
				list.Add(fields[i].GetHashCode());
			}
			else
			{
				list.Add(0);
			}
		}
		list.Sort();
		int num = 17;
		for (int j = 0; j < list.Count; j++)
		{
			num = num * 23 + list[j];
		}
		return num;
	}

	// Token: 0x06008FA8 RID: 36776 RVA: 0x001D83D2 File Offset: 0x001D65D2
	public bool IsSupersetOf(IEnumerable<T> other)
	{
		return this.Set.IsSupersetOf(other);
	}

	// Token: 0x06008FA9 RID: 36777 RVA: 0x001D83E0 File Offset: 0x001D65E0
	public bool Contains(T field)
	{
		return this.Set.Contains(field);
	}

	// Token: 0x040078CA RID: 30922
	public HashSet<T> Set = new HashSet<T>();

	// Token: 0x040078CB RID: 30923
	[NonSerialized]
	public int Int_0;
}
