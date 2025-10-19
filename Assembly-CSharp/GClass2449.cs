using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Hideout;

// Token: 0x02001411 RID: 5137
public class GClass2449 : IEnumerable<GClass2448>, IEnumerable
{
	// Token: 0x1400027E RID: 638
	// (add) Token: 0x0600A50D RID: 42253 RVA: 0x004F0168 File Offset: 0x004EE368
	// (remove) Token: 0x0600A50E RID: 42254 RVA: 0x004F01A0 File Offset: 0x004EE3A0
	public event Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> OnDetailsChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action2;
			do
			{
				action2 = action;
				Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> value2 = (Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action2;
			do
			{
				action2 = action;
				Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> value2 = (Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170018AB RID: 6315
	// (get) Token: 0x0600A50F RID: 42255 RVA: 0x001E599E File Offset: 0x001E3B9E
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x170018AC RID: 6316
	public GClass2448 this[EDetailsType type]
	{
		get
		{
			GClass2449.Class1967 @class = new GClass2449.Class1967();
			@class.type = type;
			List<GClass2448> list_ = this.List_0;
			if (list_ == null)
			{
				return null;
			}
			return list_.FirstOrDefault(new Func<GClass2448, bool>(@class.method_0));
		}
	}

	// Token: 0x0600A511 RID: 42257 RVA: 0x001E59AB File Offset: 0x001E3BAB
	public GClass2449()
	{
		this.List_0 = new List<GClass2448>();
	}

	// Token: 0x0600A512 RID: 42258 RVA: 0x004F0210 File Offset: 0x004EE410
	public void Add(GClass2448 data)
	{
		if (data == null)
		{
			return;
		}
		if (!this.List_0.Contains(data))
		{
			data.OnChanged += this.method_0;
			this.List_0.Add(data);
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, data, default(GStruct297), EDetailsChangeType.Added);
		}
	}

	// Token: 0x0600A513 RID: 42259 RVA: 0x004F026C File Offset: 0x004EE46C
	public bool Remove(GClass2448 data)
	{
		if (data == null)
		{
			return false;
		}
		data.OnChanged -= this.method_0;
		bool flag = this.List_0.Remove(data);
		if (flag)
		{
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
			if (action == null)
			{
				return flag;
			}
			action(this, data, default(GStruct297), EDetailsChangeType.Removed);
		}
		return flag;
	}

	// Token: 0x0600A514 RID: 42260 RVA: 0x004F02BC File Offset: 0x004EE4BC
	public void Clear()
	{
		List<GClass2448> list = new List<GClass2448>(this.List_0);
		this.List_0.Clear();
		foreach (GClass2448 arg in list)
		{
			Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
			if (action != null)
			{
				action(this, arg, default(GStruct297), EDetailsChangeType.Removed);
			}
		}
	}

	// Token: 0x0600A515 RID: 42261 RVA: 0x001E59BE File Offset: 0x001E3BBE
	public void method_0(GClass2448 data, GStruct297 oldData)
	{
		Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this, data, oldData, EDetailsChangeType.Changed);
	}

	// Token: 0x0600A516 RID: 42262 RVA: 0x004F0338 File Offset: 0x004EE538
	public bool ContainsType(EDetailsType type)
	{
		GClass2449.Class1966 @class = new GClass2449.Class1966();
		@class.type = type;
		List<GClass2448> list_ = this.List_0;
		return ((list_ != null) ? list_.FirstOrDefault(new Func<GClass2448, bool>(@class.method_0)) : null) != null;
	}

	// Token: 0x0600A517 RID: 42263 RVA: 0x001E59D4 File Offset: 0x001E3BD4
	public bool TryGetDetails(EDetailsType type, out GClass2448 result)
	{
		result = this[type];
		return result != null;
	}

	// Token: 0x0600A518 RID: 42264 RVA: 0x001E59E4 File Offset: 0x001E3BE4
	public IEnumerator<GClass2448> GetEnumerator()
	{
		return new GClass2449.GStruct298(this.List_0);
	}

	// Token: 0x0600A519 RID: 42265 RVA: 0x001E59F6 File Offset: 0x001E3BF6
	public IEnumerator GetEnumerator_1()
	{
		return new GClass2449.GStruct298(this.List_0);
	}

	// Token: 0x04008590 RID: 34192
	[CompilerGenerated]
	private Action<GClass2449, GClass2448, GStruct297, EDetailsChangeType> action_0;

	// Token: 0x04008591 RID: 34193
	[NonSerialized]
	public List<GClass2448> List_0;

	// Token: 0x02002DC9 RID: 11721
	public struct GStruct298 : IEnumerator<GClass2448>, IEnumerator, IDisposable
	{
		// Token: 0x170030A1 RID: 12449
		// (get) Token: 0x060134AD RID: 79021 RVA: 0x0024981E File Offset: 0x00247A1E
		// (set) Token: 0x060134AE RID: 79022 RVA: 0x00249826 File Offset: 0x00247A26
		public GClass2448 Current { readonly get; set; }

		// Token: 0x170030A2 RID: 12450
		// (get) Token: 0x060134AF RID: 79023 RVA: 0x0024982F File Offset: 0x00247A2F
		public object Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060134B0 RID: 79024 RVA: 0x00249837 File Offset: 0x00247A37
		public GStruct298(List<GClass2448> list)
		{
			this.List_0 = list;
			this.Int_0 = 0;
			this.Current = null;
		}

		// Token: 0x060134B1 RID: 79025 RVA: 0x006BDE3C File Offset: 0x006BC03C
		public bool MoveNext()
		{
			if (this.List_0 != null && this.Int_0 < this.List_0.Count)
			{
				List<GClass2448> list_ = this.List_0;
				int int_ = this.Int_0;
				this.Int_0 = int_ + 1;
				this.Current = list_[int_];
				return true;
			}
			return false;
		}

		// Token: 0x060134B2 RID: 79026 RVA: 0x0024984E File Offset: 0x00247A4E
		public void Reset()
		{
			this.Int_0 = 0;
			this.Current = null;
		}

		// Token: 0x060134B3 RID: 79027 RVA: 0x0024985E File Offset: 0x00247A5E
		public void Dispose()
		{
		}

		// Token: 0x0400FF0F RID: 65295
		[NonSerialized]
		public List<GClass2448> List_0;

		// Token: 0x0400FF10 RID: 65296
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400FF11 RID: 65297
		[CompilerGenerated]
		[NonSerialized]
		public GClass2448 Gclass2448_0;
	}

	// Token: 0x02002DCA RID: 11722
	[CompilerGenerated]
	public class Class1966
	{
		// Token: 0x060134B5 RID: 79029 RVA: 0x00249868 File Offset: 0x00247A68
		public bool method_0(GClass2448 details)
		{
			return details.Type == this.type;
		}

		// Token: 0x0400FF12 RID: 65298
		public EDetailsType type;
	}

	// Token: 0x02002DCB RID: 11723
	[CompilerGenerated]
	public class Class1967
	{
		// Token: 0x060134B7 RID: 79031 RVA: 0x00249880 File Offset: 0x00247A80
		public bool method_0(GClass2448 details)
		{
			return details.Type == this.type;
		}

		// Token: 0x0400FF13 RID: 65299
		public EDetailsType type;
	}
}
