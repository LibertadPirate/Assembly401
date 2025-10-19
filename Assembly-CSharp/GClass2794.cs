using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x020016F1 RID: 5873
public class GClass2794
{
	// Token: 0x140002F4 RID: 756
	// (add) Token: 0x0600B925 RID: 47397 RVA: 0x0052B478 File Offset: 0x00529678
	// (remove) Token: 0x0600B926 RID: 47398 RVA: 0x0052B4B0 File Offset: 0x005296B0
	public event Func<bool> Event_0
	{
		[CompilerGenerated]
		add
		{
			Func<bool> func = this.func_0;
			Func<bool> func2;
			do
			{
				func2 = func;
				Func<bool> value2 = (Func<bool>)Delegate.Combine(func2, value);
				func = Interlocked.CompareExchange<Func<bool>>(ref this.func_0, value2, func2);
			}
			while (func != func2);
		}
		[CompilerGenerated]
		remove
		{
			Func<bool> func = this.func_0;
			Func<bool> func2;
			do
			{
				func2 = func;
				Func<bool> value2 = (Func<bool>)Delegate.Remove(func2, value);
				func = Interlocked.CompareExchange<Func<bool>>(ref this.func_0, value2, func2);
			}
			while (func != func2);
		}
	}

	// Token: 0x140002F5 RID: 757
	// (add) Token: 0x0600B927 RID: 47399 RVA: 0x0052B4E8 File Offset: 0x005296E8
	// (remove) Token: 0x0600B928 RID: 47400 RVA: 0x0052B520 File Offset: 0x00529720
	public event Action Event_1
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B929 RID: 47401 RVA: 0x001F1BAD File Offset: 0x001EFDAD
	public GClass2794(Action createCommandAction)
	{
		this.action_0 = createCommandAction;
	}

	// Token: 0x0600B92A RID: 47402 RVA: 0x001F1BC7 File Offset: 0x001EFDC7
	public void RunTaskChecker()
	{
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		this.method_0().HandleExceptions();
	}

	// Token: 0x0600B92B RID: 47403 RVA: 0x001F1BDF File Offset: 0x001EFDDF
	public void ForceCreateCommand()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B92C RID: 47404 RVA: 0x001F1BF1 File Offset: 0x001EFDF1
	public void Dispose()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ == null)
		{
			return;
		}
		cancellationTokenSource_.Cancel();
	}

	// Token: 0x0600B92D RID: 47405 RVA: 0x001F1C03 File Offset: 0x001EFE03
	public void AddChecker<T>(Func<T> floatGetter) where T : IComparable
	{
		this.List_0.Add(new GClass2794.GClass2795<T>(floatGetter));
	}

	// Token: 0x0600B92E RID: 47406 RVA: 0x001F1C16 File Offset: 0x001EFE16
	public void AddFloatChecker(Func<float> floatGetter)
	{
		this.List_0.Add(new GClass2794.GClass2796(floatGetter));
	}

	// Token: 0x0600B92F RID: 47407 RVA: 0x001F1C29 File Offset: 0x001EFE29
	public void AddBoolChecker(Func<bool> boolGetter)
	{
		this.List_0.Add(new GClass2794.GClass2797(boolGetter));
	}

	// Token: 0x0600B930 RID: 47408 RVA: 0x001F1C3C File Offset: 0x001EFE3C
	public void AddEnumChecker<T>(Func<T> boolGetter) where T : struct, Enum
	{
		this.List_0.Add(new GClass2794.GClass2798<T>(boolGetter));
	}

	// Token: 0x0600B931 RID: 47409 RVA: 0x001F1C4F File Offset: 0x001EFE4F
	public void ManualCheck()
	{
		if (this.method_1())
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600B932 RID: 47410 RVA: 0x0052B558 File Offset: 0x00529758
	public Task method_0()
	{
		GClass2794.Struct819 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2794_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2794.Struct819>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600B933 RID: 47411 RVA: 0x001F1C69 File Offset: 0x001EFE69
	public IEnumerator StartCommandCheckerCoroutine()
	{
		GClass2794.Class2160 @class = new GClass2794.Class2160(0);
		@class.gclass2794_0 = this;
		return @class;
	}

	// Token: 0x0600B934 RID: 47412 RVA: 0x0052B59C File Offset: 0x0052979C
	public bool method_1()
	{
		bool result = false;
		using (List<GClass2794.GInterface316>.Enumerator enumerator = this.List_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsChanged())
				{
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x040094A2 RID: 38050
	[CompilerGenerated]
	private Func<bool> func_0;

	// Token: 0x040094A3 RID: 38051
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040094A4 RID: 38052
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x040094A5 RID: 38053
	[NonSerialized]
	public List<GClass2794.GInterface316> List_0 = new List<GClass2794.GInterface316>();

	// Token: 0x02002F44 RID: 12100
	public interface GInterface316
	{
		// Token: 0x06013897 RID: 80023
		bool IsChanged();
	}

	// Token: 0x02002F45 RID: 12101
	public class GClass2795<T> : GClass2794.GInterface316 where T : IComparable
	{
		// Token: 0x06013898 RID: 80024 RVA: 0x0024C225 File Offset: 0x0024A425
		public GClass2795(Func<T> valueGetter)
		{
			this.Func_0 = valueGetter;
			this.Gparam_0 = this.Gparam_1;
		}

		// Token: 0x06013899 RID: 80025 RVA: 0x0024C240 File Offset: 0x0024A440
		public bool IsChanged()
		{
			this.Gparam_1 = this.Func_0();
			if (!this.CompareValues())
			{
				this.Gparam_0 = this.Gparam_1;
				return true;
			}
			return false;
		}

		// Token: 0x0601389A RID: 80026 RVA: 0x0024C26A File Offset: 0x0024A46A
		public virtual bool CompareValues()
		{
			return this.Gparam_1.CompareTo(this.Gparam_0) == 0;
		}

		// Token: 0x040104E7 RID: 66791
		[NonSerialized]
		public T Gparam_0;

		// Token: 0x040104E8 RID: 66792
		[NonSerialized]
		public T Gparam_1;

		// Token: 0x040104E9 RID: 66793
		[NonSerialized]
		public Func<T> Func_0;
	}

	// Token: 0x02002F46 RID: 12102
	public class GClass2796 : GClass2794.GInterface316
	{
		// Token: 0x0601389B RID: 80027 RVA: 0x0024C28B File Offset: 0x0024A48B
		public GClass2796(Func<float> valueGetter)
		{
			this.Func_0 = valueGetter;
			this.Float_0 = this.Float_1;
		}

		// Token: 0x0601389C RID: 80028 RVA: 0x0024C2A6 File Offset: 0x0024A4A6
		public bool IsChanged()
		{
			this.Float_1 = this.Func_0();
			if (this.Float_1 != this.Float_0)
			{
				this.Float_0 = this.Float_1;
				return true;
			}
			return false;
		}

		// Token: 0x040104EA RID: 66794
		[NonSerialized]
		public float Float_0;

		// Token: 0x040104EB RID: 66795
		[NonSerialized]
		public float Float_1;

		// Token: 0x040104EC RID: 66796
		[NonSerialized]
		public Func<float> Func_0;
	}

	// Token: 0x02002F47 RID: 12103
	public class GClass2797 : GClass2794.GInterface316
	{
		// Token: 0x0601389D RID: 80029 RVA: 0x0024C2D6 File Offset: 0x0024A4D6
		public GClass2797(Func<bool> valueGetter)
		{
			this.Func_0 = valueGetter;
			this.Bool_0 = this.Bool_1;
		}

		// Token: 0x0601389E RID: 80030 RVA: 0x0024C2F1 File Offset: 0x0024A4F1
		public bool IsChanged()
		{
			this.Bool_1 = this.Func_0();
			if (this.Bool_1 != this.Bool_0)
			{
				this.Bool_0 = this.Bool_1;
				return true;
			}
			return false;
		}

		// Token: 0x040104ED RID: 66797
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x040104EE RID: 66798
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x040104EF RID: 66799
		[NonSerialized]
		public Func<bool> Func_0;
	}

	// Token: 0x02002F48 RID: 12104
	public class GClass2798<T> : GClass2794.GInterface316 where T : struct, Enum
	{
		// Token: 0x0601389F RID: 80031 RVA: 0x0024C321 File Offset: 0x0024A521
		public GClass2798(Func<T> valueGetter)
		{
			this.Func_0 = valueGetter;
			this.Gparam_0 = this.Gparam_1;
		}

		// Token: 0x060138A0 RID: 80032 RVA: 0x0024C33C File Offset: 0x0024A53C
		public bool IsChanged()
		{
			this.Gparam_1 = this.Func_0();
			if (!this.CompareValues())
			{
				this.Gparam_0 = this.Gparam_1;
				return true;
			}
			return false;
		}

		// Token: 0x060138A1 RID: 80033 RVA: 0x0024C366 File Offset: 0x0024A566
		public virtual bool CompareValues()
		{
			return GClass866<T>.Comparer.Compare(this.Gparam_1, this.Gparam_0) == 0;
		}

		// Token: 0x040104F0 RID: 66800
		[NonSerialized]
		public T Gparam_0;

		// Token: 0x040104F1 RID: 66801
		[NonSerialized]
		public T Gparam_1;

		// Token: 0x040104F2 RID: 66802
		[NonSerialized]
		public Func<T> Func_0;
	}
}
