using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;

// Token: 0x02000EBB RID: 3771
public class GClass1630<T> : GClass1628<T>, GInterface157<T> where T : IUpdatable<T>
{
	// Token: 0x06007443 RID: 29763 RVA: 0x001C600E File Offset: 0x001C420E
	public GClass1630()
	{
	}

	// Token: 0x06007444 RID: 29764 RVA: 0x001C6016 File Offset: 0x001C4216
	public GClass1630(IEnumerable<T> items) : base(items)
	{
	}

	// Token: 0x06007445 RID: 29765 RVA: 0x0045330C File Offset: 0x0045150C
	public virtual void UpdateItems(ICollection<T> newItems)
	{
		using (IEnumerator<T> enumerator = newItems.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1630<T>.Class1048 @class = new GClass1630<T>.Class1048();
				@class.newItem = enumerator.Current;
				T t = this.List_0.Find(new Predicate<T>(@class.method_0));
				if (t != null)
				{
					t.UpdateFromAnotherItem(@class.newItem);
					base.method_0(t);
				}
				else
				{
					this.Add(@class.newItem);
				}
			}
		}
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			GClass1630<T>.Class1049 class2 = new GClass1630<T>.Class1049();
			class2.existingItem = this.List_0[i];
			if (newItems.FirstOrDefault(new Func<T, bool>(class2.method_0)) == null)
			{
				this.Remove(class2.existingItem);
			}
		}
		base.ItemsChanged.Invoke();
	}

	// Token: 0x02002854 RID: 10324
	[CompilerGenerated]
	public class Class1048
	{
		// Token: 0x06011FBD RID: 73661 RVA: 0x0023B6DE File Offset: 0x002398DE
		public bool method_0(T x)
		{
			return x.Compare(this.newItem);
		}

		// Token: 0x0400E7E7 RID: 59367
		public T newItem;
	}

	// Token: 0x02002855 RID: 10325
	[CompilerGenerated]
	public class Class1049
	{
		// Token: 0x06011FBF RID: 73663 RVA: 0x0023B6FB File Offset: 0x002398FB
		public bool method_0(T x)
		{
			return x.Compare(this.existingItem);
		}

		// Token: 0x0400E7E8 RID: 59368
		public T existingItem;
	}
}
