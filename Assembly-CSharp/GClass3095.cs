using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;

// Token: 0x0200189F RID: 6303
public class GClass3095<T> : IProducerConsumerCollection<T>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	// Token: 0x0600C55E RID: 50526 RVA: 0x0054C380 File Offset: 0x0054A580
	public GClass3095()
	{
		this.Class2272_0 = new GClass3095<T>.Class2272<GClass3095<T>.GClass3096>(new Func<GClass3095<T>.GClass3096>(GClass3095<T>.Class2273.class2273_0.method_0));
		base..ctor();
		GClass3095<T>.GClass3096 gclass = this.Class2272_0.Get();
		gclass.Setup(0L, this);
		this.m_head = (this.m_tail = gclass);
	}

	// Token: 0x0600C55F RID: 50527 RVA: 0x0054C3F0 File Offset: 0x0054A5F0
	public void method_0(IEnumerable<T> collection)
	{
		GClass3095<T>.GClass3096 gclass = this.Class2272_0.Get();
		gclass.Setup(0L, this);
		this.m_head = gclass;
		int num = 0;
		foreach (T value in collection)
		{
			gclass.method_0(value);
			num++;
			if (num >= 32)
			{
				gclass = gclass.method_1();
				num = 0;
			}
		}
		this.m_tail = gclass;
	}

	// Token: 0x0600C560 RID: 50528 RVA: 0x0054C47C File Offset: 0x0054A67C
	public GClass3095(IEnumerable<T> collection)
	{
		this.Class2272_0 = new GClass3095<T>.Class2272<GClass3095<T>.GClass3096>(new Func<GClass3095<T>.GClass3096>(GClass3095<T>.Class2273.class2273_0.method_1));
		base..ctor();
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		this.method_0(collection);
	}

	// Token: 0x0600C561 RID: 50529 RVA: 0x001FA4F8 File Offset: 0x001F86F8
	[OnSerializing]
	public void method_1(StreamingContext context)
	{
		this.Gparam_0 = this.ToArray();
	}

	// Token: 0x0600C562 RID: 50530 RVA: 0x001FA506 File Offset: 0x001F8706
	[OnDeserialized]
	public void method_2(StreamingContext context)
	{
		this.method_0(this.Gparam_0);
		this.Gparam_0 = null;
	}

	// Token: 0x0600C563 RID: 50531 RVA: 0x001FA51B File Offset: 0x001F871B
	public void CopyTo_1(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		((ICollection)this.method_3()).CopyTo(array, index);
	}

	// Token: 0x17001F6F RID: 8047
	// (get) Token: 0x0600C564 RID: 50532 RVA: 0x001FA538 File Offset: 0x001F8738
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001F70 RID: 8048
	// (get) Token: 0x0600C565 RID: 50533 RVA: 0x001FA53B File Offset: 0x001F873B
	public object SyncRoot
	{
		get
		{
			throw new NotSupportedException("ConcurrentCollection_SyncRoot_NotSupported");
		}
	}

	// Token: 0x0600C566 RID: 50534 RVA: 0x001FA547 File Offset: 0x001F8747
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600C567 RID: 50535 RVA: 0x001FA54F File Offset: 0x001F874F
	public bool TryAdd(T item)
	{
		this.Enqueue(item);
		return true;
	}

	// Token: 0x0600C568 RID: 50536 RVA: 0x001FA559 File Offset: 0x001F8759
	public bool TryTake(out T item)
	{
		return this.TryDequeue(out item);
	}

	// Token: 0x17001F71 RID: 8049
	// (get) Token: 0x0600C569 RID: 50537 RVA: 0x0054C4D0 File Offset: 0x0054A6D0
	public bool IsEmpty
	{
		get
		{
			GClass3095<T>.GClass3096 head = this.m_head;
			if (!head.Boolean_0)
			{
				return false;
			}
			if (head.GClass3096_0 == null)
			{
				return true;
			}
			SpinWait spinWait = default(SpinWait);
			while (head.Boolean_0)
			{
				if (head.GClass3096_0 == null)
				{
					return true;
				}
				spinWait.SpinOnce();
				head = this.m_head;
			}
			return false;
		}
	}

	// Token: 0x0600C56A RID: 50538 RVA: 0x001FA562 File Offset: 0x001F8762
	public T[] ToArray()
	{
		return this.method_3().ToArray();
	}

	// Token: 0x0600C56B RID: 50539 RVA: 0x0054C528 File Offset: 0x0054A728
	public List<T> method_3()
	{
		Interlocked.Increment(ref this.Int_1);
		List<T> list = new List<T>();
		try
		{
			GClass3095<T>.GClass3096 gclass;
			GClass3095<T>.GClass3096 gclass2;
			int start;
			int end;
			this.method_4(out gclass, out gclass2, out start, out end);
			if (gclass == gclass2)
			{
				gclass.method_6(list, start, end);
			}
			else
			{
				gclass.method_6(list, start, 31);
				for (GClass3095<T>.GClass3096 gclass3096_ = gclass.GClass3096_0; gclass3096_ != gclass2; gclass3096_ = gclass3096_.GClass3096_0)
				{
					gclass3096_.method_6(list, 0, 31);
				}
				gclass2.method_6(list, 0, end);
			}
		}
		finally
		{
			Interlocked.Decrement(ref this.Int_1);
		}
		return list;
	}

	// Token: 0x0600C56C RID: 50540 RVA: 0x0054C5BC File Offset: 0x0054A7BC
	public void method_4(out GClass3095<T>.GClass3096 head, out GClass3095<T>.GClass3096 tail, out int headLow, out int tailHigh)
	{
		head = this.m_head;
		tail = this.m_tail;
		headLow = head.Int32_0;
		tailHigh = tail.Int32_1;
		SpinWait spinWait = default(SpinWait);
		while (head != this.m_head || tail != this.m_tail || headLow != head.Int32_0 || tailHigh != tail.Int32_1 || head.m_index > tail.m_index)
		{
			spinWait.SpinOnce();
			head = this.m_head;
			tail = this.m_tail;
			headLow = head.Int32_0;
			tailHigh = tail.Int32_1;
		}
	}

	// Token: 0x17001F72 RID: 8050
	// (get) Token: 0x0600C56D RID: 50541 RVA: 0x0054C670 File Offset: 0x0054A870
	public int Count
	{
		get
		{
			GClass3095<T>.GClass3096 gclass;
			GClass3095<T>.GClass3096 gclass2;
			int num;
			int num2;
			this.method_4(out gclass, out gclass2, out num, out num2);
			if (gclass != gclass2)
			{
				return 32 - num + 32 * (int)(gclass2.m_index - gclass.m_index - 1L) + (num2 + 1);
			}
			return num2 - num + 1;
		}
	}

	// Token: 0x0600C56E RID: 50542 RVA: 0x001FA56F File Offset: 0x001F876F
	public void CopyTo(T[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		this.method_3().CopyTo(array, index);
	}

	// Token: 0x0600C56F RID: 50543 RVA: 0x0054C6BC File Offset: 0x0054A8BC
	public IEnumerator<T> GetEnumerator()
	{
		Interlocked.Increment(ref this.Int_1);
		GClass3095<T>.GClass3096 head;
		GClass3095<T>.GClass3096 tail;
		int headLow;
		int tailHigh;
		this.method_4(out head, out tail, out headLow, out tailHigh);
		return this.method_5(head, tail, headLow, tailHigh);
	}

	// Token: 0x0600C570 RID: 50544 RVA: 0x001FA58C File Offset: 0x001F878C
	public IEnumerator<T> method_5(GClass3095<T>.GClass3096 head, GClass3095<T>.GClass3096 tail, int headLow, int tailHigh)
	{
		GClass3095<T>.Class2274 @class = new GClass3095<T>.Class2274(0);
		@class.gclass3095_0 = this;
		@class.head = head;
		@class.tail = tail;
		@class.headLow = headLow;
		@class.tailHigh = tailHigh;
		return @class;
	}

	// Token: 0x0600C571 RID: 50545 RVA: 0x0054C6F0 File Offset: 0x0054A8F0
	public void Enqueue(T item)
	{
		SpinWait spinWait = default(SpinWait);
		while (!this.m_tail.method_3(item))
		{
			spinWait.SpinOnce();
		}
	}

	// Token: 0x0600C572 RID: 50546 RVA: 0x001FA5B8 File Offset: 0x001F87B8
	public bool TryDequeue(out T result)
	{
		while (!this.IsEmpty)
		{
			if (this.m_head.method_4(out result))
			{
				return true;
			}
		}
		result = default(T);
		return false;
	}

	// Token: 0x0600C573 RID: 50547 RVA: 0x0054C720 File Offset: 0x0054A920
	public bool TryPeek(out T result)
	{
		Interlocked.Increment(ref this.Int_1);
		while (!this.IsEmpty)
		{
			if (this.m_head.method_5(out result))
			{
				Interlocked.Decrement(ref this.Int_1);
				return true;
			}
		}
		result = default(T);
		Interlocked.Decrement(ref this.Int_1);
		return false;
	}

	// Token: 0x04009B7D RID: 39805
	[NonSerialized]
	public volatile GClass3095<T>.GClass3096 m_head;

	// Token: 0x04009B7E RID: 39806
	[NonSerialized]
	public volatile GClass3095<T>.GClass3096 m_tail;

	// Token: 0x04009B7F RID: 39807
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04009B80 RID: 39808
	[NonSerialized]
	public const int Int_0 = 32;

	// Token: 0x04009B81 RID: 39809
	[NonSerialized]
	public volatile int Int_1;

	// Token: 0x04009B82 RID: 39810
	[NonSerialized]
	public GClass3095<T>.Class2272<GClass3095<T>.GClass3096> Class2272_0;

	// Token: 0x020030CA RID: 12490
	public class GClass3096
	{
		// Token: 0x06013D92 RID: 81298 RVA: 0x0024F8D4 File Offset: 0x0024DAD4
		public GClass3096(long index, GClass3095<T> source)
		{
			this.Gparam_0 = new T[32];
			this.Struct891_0 = new GClass3095<T>.Struct891[32];
			this.Int_1 = -1;
			this.m_index = index;
			this.Gclass3095_0 = source;
		}

		// Token: 0x06013D93 RID: 81299 RVA: 0x006DD0A0 File Offset: 0x006DB2A0
		public void Setup(long index, GClass3095<T> source)
		{
			for (int i = 0; i < 32; i++)
			{
				this.Gparam_0[i] = default(T);
				this.Struct891_0[i].m_value = false;
			}
			this.Gclass3096_0 = null;
			this.m_index = 0L;
			this.Int_0 = 0;
			this.Int_1 = -1;
			this.Gclass3095_0 = source;
		}

		// Token: 0x17003216 RID: 12822
		// (get) Token: 0x06013D94 RID: 81300 RVA: 0x0024F913 File Offset: 0x0024DB13
		public GClass3095<T>.GClass3096 GClass3096_0
		{
			get
			{
				return this.Gclass3096_0;
			}
		}

		// Token: 0x17003217 RID: 12823
		// (get) Token: 0x06013D95 RID: 81301 RVA: 0x0024F91D File Offset: 0x0024DB1D
		public bool Boolean_0
		{
			get
			{
				return this.Int32_0 > this.Int32_1;
			}
		}

		// Token: 0x06013D96 RID: 81302 RVA: 0x006DD11C File Offset: 0x006DB31C
		public void method_0(T value)
		{
			this.Int_1++;
			this.Gparam_0[this.Int_1] = value;
			this.Struct891_0[this.Int_1].m_value = true;
		}

		// Token: 0x06013D97 RID: 81303 RVA: 0x006DD170 File Offset: 0x006DB370
		public GClass3095<T>.GClass3096 method_1()
		{
			GClass3095<T>.GClass3096 gclass = this.Gclass3095_0.Class2272_0.Get();
			gclass.Setup(this.m_index + 1L, this.Gclass3095_0);
			this.Gclass3096_0 = gclass;
			return gclass;
		}

		// Token: 0x06013D98 RID: 81304 RVA: 0x006DD1B8 File Offset: 0x006DB3B8
		public void method_2()
		{
			GClass3095<T>.GClass3096 gclass = this.Gclass3095_0.Class2272_0.Get();
			gclass.Setup(this.m_index + 1L, this.Gclass3095_0);
			this.Gclass3096_0 = gclass;
			this.Gclass3095_0.m_tail = this.Gclass3096_0;
		}

		// Token: 0x06013D99 RID: 81305 RVA: 0x006DD218 File Offset: 0x006DB418
		public bool method_3(T value)
		{
			if (this.Int_1 >= 31)
			{
				return false;
			}
			int num = 32;
			try
			{
			}
			finally
			{
				num = Interlocked.Increment(ref this.Int_1);
				if (num <= 31)
				{
					this.Gparam_0[num] = value;
					this.Struct891_0[num].m_value = true;
				}
				if (num == 31)
				{
					this.method_2();
				}
			}
			return num <= 31;
		}

		// Token: 0x06013D9A RID: 81306 RVA: 0x006DD294 File Offset: 0x006DB494
		public bool method_4(out T result)
		{
			SpinWait spinWait = default(SpinWait);
			int i = this.Int32_0;
			int int32_ = this.Int32_1;
			while (i <= int32_)
			{
				if (Interlocked.CompareExchange(ref this.Int_0, i + 1, i) == i)
				{
					SpinWait spinWait2 = default(SpinWait);
					while (!this.Struct891_0[i].m_value)
					{
						spinWait2.SpinOnce();
					}
					result = this.Gparam_0[i];
					if (this.Gclass3095_0.Int_1 <= 0)
					{
						this.Gparam_0[i] = default(T);
					}
					if (i + 1 >= 32)
					{
						SpinWait spinWait3 = default(SpinWait);
						while (this.Gclass3096_0 == null)
						{
							spinWait3.SpinOnce();
						}
						this.Gclass3095_0.Class2272_0.Return(this.Gclass3095_0.m_head);
						this.Gclass3095_0.m_head = this.Gclass3096_0;
					}
					return true;
				}
				spinWait.SpinOnce();
				i = this.Int32_0;
				int32_ = this.Int32_1;
			}
			result = default(T);
			return false;
		}

		// Token: 0x06013D9B RID: 81307 RVA: 0x006DD3B0 File Offset: 0x006DB5B0
		public bool method_5(out T result)
		{
			result = default(T);
			int int32_ = this.Int32_0;
			if (int32_ > this.Int32_1)
			{
				return false;
			}
			SpinWait spinWait = default(SpinWait);
			while (!this.Struct891_0[int32_].m_value)
			{
				spinWait.SpinOnce();
			}
			result = this.Gparam_0[int32_];
			return true;
		}

		// Token: 0x06013D9C RID: 81308 RVA: 0x006DD414 File Offset: 0x006DB614
		public void method_6(List<T> list, int start, int end)
		{
			for (int i = start; i <= end; i++)
			{
				SpinWait spinWait = default(SpinWait);
				while (!this.Struct891_0[i].m_value)
				{
					spinWait.SpinOnce();
				}
				list.Add(this.Gparam_0[i]);
			}
		}

		// Token: 0x17003218 RID: 12824
		// (get) Token: 0x06013D9D RID: 81309 RVA: 0x0024F92D File Offset: 0x0024DB2D
		public int Int32_0
		{
			get
			{
				return Math.Min(this.Int_0, 32);
			}
		}

		// Token: 0x17003219 RID: 12825
		// (get) Token: 0x06013D9E RID: 81310 RVA: 0x0024F93E File Offset: 0x0024DB3E
		public int Int32_1
		{
			get
			{
				return Math.Min(this.Int_1, 31);
			}
		}

		// Token: 0x040108FE RID: 67838
		[NonSerialized]
		public volatile T[] Gparam_0;

		// Token: 0x040108FF RID: 67839
		[NonSerialized]
		public volatile GClass3095<T>.Struct891[] Struct891_0;

		// Token: 0x04010900 RID: 67840
		[NonSerialized]
		public volatile GClass3095<T>.GClass3096 Gclass3096_0;

		// Token: 0x04010901 RID: 67841
		public long m_index;

		// Token: 0x04010902 RID: 67842
		[NonSerialized]
		public volatile int Int_0;

		// Token: 0x04010903 RID: 67843
		[NonSerialized]
		public volatile int Int_1;

		// Token: 0x04010904 RID: 67844
		[NonSerialized]
		public volatile GClass3095<T> Gclass3095_0;
	}

	// Token: 0x020030CB RID: 12491
	public struct Struct891
	{
		// Token: 0x06013D9F RID: 81311 RVA: 0x0024F94F File Offset: 0x0024DB4F
		public Struct891(bool value)
		{
			this.m_value = value;
		}

		// Token: 0x04010905 RID: 67845
		public volatile bool m_value;
	}

	// Token: 0x020030CC RID: 12492
	public class Class2272<U>
	{
		// Token: 0x06013DA0 RID: 81312 RVA: 0x0024F95A File Offset: 0x0024DB5A
		public Class2272(Func<U> objectGenerator)
		{
			if (objectGenerator == null)
			{
				throw new ArgumentNullException("objectGenerator");
			}
			this.Func_0 = objectGenerator;
			this.ConcurrentBag_0 = new ConcurrentBag<U>();
		}

		// Token: 0x06013DA1 RID: 81313 RVA: 0x006DD46C File Offset: 0x006DB66C
		public U Get()
		{
			U result;
			if (!this.ConcurrentBag_0.TryTake(out result))
			{
				return this.Func_0();
			}
			return result;
		}

		// Token: 0x06013DA2 RID: 81314 RVA: 0x0024F983 File Offset: 0x0024DB83
		public void Return(U item)
		{
			this.ConcurrentBag_0.Add(item);
		}

		// Token: 0x04010906 RID: 67846
		[NonSerialized]
		public ConcurrentBag<U> ConcurrentBag_0;

		// Token: 0x04010907 RID: 67847
		[NonSerialized]
		public Func<U> Func_0;
	}

	// Token: 0x020030CD RID: 12493
	[CompilerGenerated]
	[Serializable]
	public class Class2273
	{
		// Token: 0x06013DA5 RID: 81317 RVA: 0x0024F9A5 File Offset: 0x0024DBA5
		public GClass3095<T>.GClass3096 method_0()
		{
			return new GClass3095<T>.GClass3096(0L, null);
		}

		// Token: 0x06013DA6 RID: 81318 RVA: 0x0024F9B6 File Offset: 0x0024DBB6
		public GClass3095<T>.GClass3096 method_1()
		{
			return new GClass3095<T>.GClass3096(0L, null);
		}

		// Token: 0x04010908 RID: 67848
		public static readonly GClass3095<T>.Class2273 class2273_0 = new GClass3095<T>.Class2273();

		// Token: 0x04010909 RID: 67849
		public static Func<GClass3095<T>.GClass3096> func_0;

		// Token: 0x0401090A RID: 67850
		public static Func<GClass3095<T>.GClass3096> func_1;
	}
}
