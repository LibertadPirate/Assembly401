using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020017FD RID: 6141
public struct GStruct382<T> : IEquatable<GStruct382<T>> where T : struct
{
	// Token: 0x17001EE6 RID: 7910
	// (get) Token: 0x0600C1B9 RID: 49593 RVA: 0x001F879F File Offset: 0x001F699F
	public int Length
	{
		get
		{
			if (this.Nullable_0 == null)
			{
				return 0;
			}
			if (this.List_0 == null)
			{
				return 1;
			}
			return this.List_0.Count + 1;
		}
	}

	// Token: 0x17001EE7 RID: 7911
	public T this[int index]
	{
		get
		{
			if (index == 0)
			{
				if (this.Nullable_0 != null)
				{
					return this.Nullable_0.Value;
				}
				throw new ArgumentOutOfRangeException("index", "_firstValue is null");
			}
			else
			{
				if (index <= 0)
				{
					throw new ArgumentOutOfRangeException("index", "index == " + index.ToString());
				}
				if (this.List_0 == null)
				{
					throw new ArgumentOutOfRangeException("index", "_list member is null");
				}
				return this.List_0[index - 1];
			}
		}
	}

	// Token: 0x0600C1BB RID: 49595 RVA: 0x001F87C7 File Offset: 0x001F69C7
	public GStruct382(T value)
	{
		this.Nullable_0 = new T?(value);
		this.List_0 = null;
	}

	// Token: 0x0600C1BC RID: 49596 RVA: 0x001F87DC File Offset: 0x001F69DC
	public void Add(T item)
	{
		if (this.Nullable_0 == null)
		{
			this.Nullable_0 = new T?(item);
			return;
		}
		if (this.List_0 == null)
		{
			this.List_0 = new List<T>();
		}
		this.List_0.Add(item);
	}

	// Token: 0x0600C1BD RID: 49597 RVA: 0x0053FE44 File Offset: 0x0053E044
	public override string ToString()
	{
		int length = this.Length;
		if (length == 0)
		{
			return base.ToString();
		}
		if (length == 1)
		{
			return string.Format("{0}: {1}", base.ToString(), this.Nullable_0);
		}
		return string.Format("{0}: {1}, {2}", base.ToString(), this.Nullable_0, string.Join(", ", this.List_0.Select(new Func<T, string>(GStruct382<T>.Class2220.class2220_0.method_0)).ToArray<string>()));
	}

	// Token: 0x0600C1BE RID: 49598 RVA: 0x0053FEF4 File Offset: 0x0053E0F4
	public string ToShortString()
	{
		int length = this.Length;
		if (length == 0)
		{
			return string.Empty;
		}
		if (length == 1)
		{
			return this.Nullable_0.ToString();
		}
		return string.Format("{0}, {1}", this.Nullable_0, string.Join<T>(", ", this.List_0));
	}

	// Token: 0x0600C1BF RID: 49599 RVA: 0x001F8817 File Offset: 0x001F6A17
	public bool Equals(GStruct382<T> other)
	{
		return Nullable.Equals<T>(this.Nullable_0, other.Nullable_0) && object.Equals(this.List_0, other.List_0);
	}

	// Token: 0x0600C1C0 RID: 49600 RVA: 0x0053FF4C File Offset: 0x0053E14C
	public override bool Equals(object obj)
	{
		if (obj is GStruct382<T>)
		{
			GStruct382<T> other = (GStruct382<T>)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600C1C1 RID: 49601 RVA: 0x001F883F File Offset: 0x001F6A3F
	public override int GetHashCode()
	{
		return HashCode.Combine<T?, List<T>>(this.Nullable_0, this.List_0);
	}

	// Token: 0x04009998 RID: 39320
	[NonSerialized]
	public T? Nullable_0;

	// Token: 0x04009999 RID: 39321
	[NonSerialized]
	public List<T> List_0;

	// Token: 0x02002FE2 RID: 12258
	[CompilerGenerated]
	[Serializable]
	public class Class2220
	{
		// Token: 0x06013A75 RID: 80501 RVA: 0x0024D4C4 File Offset: 0x0024B6C4
		public string method_0(T x)
		{
			return x.ToString();
		}

		// Token: 0x04010742 RID: 67394
		public static readonly GStruct382<T>.Class2220 class2220_0 = new GStruct382<T>.Class2220();

		// Token: 0x04010743 RID: 67395
		public static Func<T, string> func_0;
	}
}
