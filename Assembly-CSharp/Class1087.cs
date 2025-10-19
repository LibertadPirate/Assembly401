using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000F15 RID: 3861
public abstract class Class1087
{
	// Token: 0x14000194 RID: 404
	// (add) Token: 0x06007825 RID: 30757 RVA: 0x00460760 File Offset: 0x0045E960
	// (remove) Token: 0x06007826 RID: 30758 RVA: 0x00460798 File Offset: 0x0045E998
	public event EventHandler DataStructureChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
	}

	// Token: 0x14000195 RID: 405
	// (add) Token: 0x06007827 RID: 30759 RVA: 0x004607D0 File Offset: 0x0045E9D0
	// (remove) Token: 0x06007828 RID: 30760 RVA: 0x00460808 File Offset: 0x0045EA08
	public event EventHandler<Class1087.EventArgs0> DataValueChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler<Class1087.EventArgs0> eventHandler = this.eventHandler_1;
			EventHandler<Class1087.EventArgs0> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Class1087.EventArgs0> value2 = (EventHandler<Class1087.EventArgs0>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler<Class1087.EventArgs0>>(ref this.eventHandler_1, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<Class1087.EventArgs0> eventHandler = this.eventHandler_1;
			EventHandler<Class1087.EventArgs0> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<Class1087.EventArgs0> value2 = (EventHandler<Class1087.EventArgs0>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler<Class1087.EventArgs0>>(ref this.eventHandler_1, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
	}

	// Token: 0x06007829 RID: 30761 RVA: 0x001C89EE File Offset: 0x001C6BEE
	public void method_0()
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, EventArgs.Empty);
		}
	}

	// Token: 0x0600782A RID: 30762 RVA: 0x001C8A09 File Offset: 0x001C6C09
	public void method_1(Class1087.EventArgs0 data)
	{
		if (this.eventHandler_1 != null)
		{
			this.eventHandler_1(this, data);
		}
	}

	// Token: 0x0600782B RID: 30763
	public abstract double[,] getRawData();

	// Token: 0x17001108 RID: 4360
	// (get) Token: 0x0600782C RID: 30764
	public abstract Class1073 Columns { get; }

	// Token: 0x17001109 RID: 4361
	// (get) Token: 0x0600782D RID: 30765
	public abstract Class1074 Rows { get; }

	// Token: 0x0600782E RID: 30766 RVA: 0x001C8A20 File Offset: 0x001C6C20
	public Class1087()
	{
	}

	// Token: 0x040065BC RID: 26044
	[CompilerGenerated]
	private EventHandler eventHandler_0;

	// Token: 0x040065BD RID: 26045
	[CompilerGenerated]
	private EventHandler<Class1087.EventArgs0> eventHandler_1;

	// Token: 0x02002883 RID: 10371
	public class EventArgs0 : EventArgs
	{
		// Token: 0x17002EF5 RID: 12021
		// (get) Token: 0x06012071 RID: 73841 RVA: 0x0023BF29 File Offset: 0x0023A129
		// (set) Token: 0x06012072 RID: 73842 RVA: 0x0023BF31 File Offset: 0x0023A131
		public Struct273 ItemIndex { get; set; }

		// Token: 0x17002EF6 RID: 12022
		// (get) Token: 0x06012073 RID: 73843 RVA: 0x0023BF3A File Offset: 0x0023A13A
		// (set) Token: 0x06012074 RID: 73844 RVA: 0x0023BF42 File Offset: 0x0023A142
		public double OldValue { get; set; }

		// Token: 0x17002EF7 RID: 12023
		// (get) Token: 0x06012075 RID: 73845 RVA: 0x0023BF4B File Offset: 0x0023A14B
		// (set) Token: 0x06012076 RID: 73846 RVA: 0x0023BF53 File Offset: 0x0023A153
		public double NewValue { get; set; }

		// Token: 0x17002EF8 RID: 12024
		// (get) Token: 0x06012077 RID: 73847 RVA: 0x0023BF5C File Offset: 0x0023A15C
		// (set) Token: 0x06012078 RID: 73848 RVA: 0x0023BF64 File Offset: 0x0023A164
		public bool MinMaxChanged { get; set; }

		// Token: 0x06012079 RID: 73849 RVA: 0x0023BF6D File Offset: 0x0023A16D
		public EventArgs0(int group, int category, double oldValue, double newValue, bool minMaxChanged)
		{
			this.ItemIndex = new Struct273(group, category);
			this.OldValue = oldValue;
			this.NewValue = newValue;
			this.MinMaxChanged = minMaxChanged;
		}

		// Token: 0x0400E8DC RID: 59612
		[CompilerGenerated]
		[NonSerialized]
		public Struct273 Struct273_0;

		// Token: 0x0400E8DD RID: 59613
		[CompilerGenerated]
		[NonSerialized]
		public double Double_0;

		// Token: 0x0400E8DE RID: 59614
		[CompilerGenerated]
		[NonSerialized]
		public double Double_1;

		// Token: 0x0400E8DF RID: 59615
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;
	}
}
