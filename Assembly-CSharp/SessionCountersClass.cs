using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Counters;

// Token: 0x0200166D RID: 5741
public class SessionCountersClass
{
	// Token: 0x0600B5F8 RID: 46584 RVA: 0x001EFDFB File Offset: 0x001EDFFB
	public SessionCountersClass(IDictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> counters)
	{
		this.Dictionary_0 = new Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long>(counters);
	}

	// Token: 0x17001CF5 RID: 7413
	// (get) Token: 0x0600B5F9 RID: 46585 RVA: 0x001EFE1A File Offset: 0x001EE01A
	public IReadOnlyDictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> Counters
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x140002E7 RID: 743
	// (add) Token: 0x0600B5FA RID: 46586 RVA: 0x00520DB8 File Offset: 0x0051EFB8
	// (remove) Token: 0x0600B5FB RID: 46587 RVA: 0x00520DF0 File Offset: 0x0051EFF0
	public event Action<SessionCountersClass.SessionCounterIdentifierValueClass> OnCounterChanged
	{
		[CompilerGenerated]
		add
		{
			Action<SessionCountersClass.SessionCounterIdentifierValueClass> action = this.action_0;
			Action<SessionCountersClass.SessionCounterIdentifierValueClass> action2;
			do
			{
				action2 = action;
				Action<SessionCountersClass.SessionCounterIdentifierValueClass> value2 = (Action<SessionCountersClass.SessionCounterIdentifierValueClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<SessionCountersClass.SessionCounterIdentifierValueClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<SessionCountersClass.SessionCounterIdentifierValueClass> action = this.action_0;
			Action<SessionCountersClass.SessionCounterIdentifierValueClass> action2;
			do
			{
				action2 = action;
				Action<SessionCountersClass.SessionCounterIdentifierValueClass> value2 = (Action<SessionCountersClass.SessionCounterIdentifierValueClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<SessionCountersClass.SessionCounterIdentifierValueClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B5FC RID: 46588 RVA: 0x00520E28 File Offset: 0x0051F028
	public SessionCountersClass(GClass2219 descriptor)
	{
		foreach (GClass2218 gclass in descriptor.Items)
		{
			SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Undefined, gclass.Key);
			SessionCountersClass.SessionCounterIdentifierValueClass counter = SessionCounterTypesAbstractClass.GetCounter(sessionCounterIdentifierValueClass.GetHashCode());
			if (counter != null)
			{
				sessionCounterIdentifierValueClass = counter;
			}
			this.Dictionary_0[sessionCounterIdentifierValueClass] = gclass.Value;
		}
	}

	// Token: 0x0600B5FD RID: 46589 RVA: 0x001EFE22 File Offset: 0x001EE022
	public SessionCountersClass.SessionCounterIdentifierValueClass method_0(object[] enums)
	{
		return new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Undefined, enums);
	}

	// Token: 0x0600B5FE RID: 46590 RVA: 0x00520EBC File Offset: 0x0051F0BC
	public long GetLong(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		long result;
		if (!this.Counters.TryGetValue(key, out result))
		{
			return 0L;
		}
		return result;
	}

	// Token: 0x0600B5FF RID: 46591 RVA: 0x00520EE4 File Offset: 0x0051F0E4
	public long GetLong(params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		return this.GetLong(key);
	}

	// Token: 0x0600B600 RID: 46592 RVA: 0x001EFE2B File Offset: 0x001EE02B
	public void SetLong(long value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.Dictionary_0[key] = value;
		Action<SessionCountersClass.SessionCounterIdentifierValueClass> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(key);
	}

	// Token: 0x0600B601 RID: 46593 RVA: 0x00520F00 File Offset: 0x0051F100
	public void SetLong(long value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.SetLong(value, key);
	}

	// Token: 0x0600B602 RID: 46594 RVA: 0x001EFE4B File Offset: 0x001EE04B
	public void AddLong(long value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.SetLong(this.GetLong(key) + value, key);
	}

	// Token: 0x0600B603 RID: 46595 RVA: 0x00520F20 File Offset: 0x0051F120
	public void AddLong(long value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.SetLong(this.GetLong(key) + value, key);
	}

	// Token: 0x0600B604 RID: 46596 RVA: 0x001EFE5D File Offset: 0x001EE05D
	public void MinLong(long value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		if (value < this.GetLong(key))
		{
			this.SetLong(value, key);
		}
	}

	// Token: 0x0600B605 RID: 46597 RVA: 0x00520F48 File Offset: 0x0051F148
	public void MinLong(long value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.MinLong(value, key);
	}

	// Token: 0x0600B606 RID: 46598 RVA: 0x001EFE71 File Offset: 0x001EE071
	public void MaxLong(long value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		if (value > this.GetLong(key))
		{
			this.SetLong(value, key);
		}
	}

	// Token: 0x0600B607 RID: 46599 RVA: 0x00520F68 File Offset: 0x0051F168
	public void MaxLong(long value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.MaxLong(value, key);
	}

	// Token: 0x0600B608 RID: 46600 RVA: 0x001EFE85 File Offset: 0x001EE085
	public int GetInt(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		return (int)this.GetLong(key);
	}

	// Token: 0x0600B609 RID: 46601 RVA: 0x001EFE8F File Offset: 0x001EE08F
	public int GetInt(params object[] enums)
	{
		return (int)this.GetLong(enums);
	}

	// Token: 0x0600B60A RID: 46602 RVA: 0x001EFE99 File Offset: 0x001EE099
	public void SetInt(int value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.SetLong((long)value, key);
	}

	// Token: 0x0600B60B RID: 46603 RVA: 0x001EFEA4 File Offset: 0x001EE0A4
	public void SetInt(int value, params object[] enums)
	{
		this.SetLong((long)value, enums);
	}

	// Token: 0x0600B60C RID: 46604 RVA: 0x001EFEAF File Offset: 0x001EE0AF
	public void AddInt(int value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.AddLong((long)value, key);
	}

	// Token: 0x0600B60D RID: 46605 RVA: 0x001EFEBA File Offset: 0x001EE0BA
	public void AddInt(int value, params object[] enums)
	{
		this.AddLong((long)value, enums);
	}

	// Token: 0x0600B60E RID: 46606 RVA: 0x001EFEC5 File Offset: 0x001EE0C5
	public void MinInt(int value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.MinLong((long)value, key);
	}

	// Token: 0x0600B60F RID: 46607 RVA: 0x001EFED0 File Offset: 0x001EE0D0
	public void MinInt(int value, params object[] enums)
	{
		this.MinLong((long)value, enums);
	}

	// Token: 0x0600B610 RID: 46608 RVA: 0x001EFEDB File Offset: 0x001EE0DB
	public void MaxInt(int value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.MaxLong((long)value, key);
	}

	// Token: 0x0600B611 RID: 46609 RVA: 0x001EFEE6 File Offset: 0x001EE0E6
	public void MaxInt(int value, params object[] enums)
	{
		this.MaxLong((long)value, enums);
	}

	// Token: 0x0600B612 RID: 46610 RVA: 0x001EFEF1 File Offset: 0x001EE0F1
	public float GetFloat(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		return (float)this.GetLong(key) / 100f;
	}

	// Token: 0x0600B613 RID: 46611 RVA: 0x00520F88 File Offset: 0x0051F188
	public float GetFloat(params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		return this.GetFloat(key);
	}

	// Token: 0x0600B614 RID: 46612 RVA: 0x001EFF01 File Offset: 0x001EE101
	public void SetFloat(float value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.SetLong((long)(value * 100f), key);
	}

	// Token: 0x0600B615 RID: 46613 RVA: 0x00520FA4 File Offset: 0x0051F1A4
	public void SetFloat(float value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.SetFloat(value, key);
	}

	// Token: 0x0600B616 RID: 46614 RVA: 0x001EFF12 File Offset: 0x001EE112
	public void AddFloat(float value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.AddLong((long)(value * 100f), key);
	}

	// Token: 0x0600B617 RID: 46615 RVA: 0x00520FC4 File Offset: 0x0051F1C4
	public void AddFloat(float value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.AddFloat(value, key);
	}

	// Token: 0x0600B618 RID: 46616 RVA: 0x001EFF23 File Offset: 0x001EE123
	public void AddDouble(double value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.AddLong((long)Math.Round(value * 10000.0), key);
	}

	// Token: 0x0600B619 RID: 46617 RVA: 0x00520FE4 File Offset: 0x0051F1E4
	public void AddDouble(double value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.AddDouble(value, key);
	}

	// Token: 0x0600B61A RID: 46618 RVA: 0x001EFF3D File Offset: 0x001EE13D
	public double GetDouble(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		return (double)this.GetLong(key) / 10000.0;
	}

	// Token: 0x0600B61B RID: 46619 RVA: 0x00521004 File Offset: 0x0051F204
	public double GetDouble(params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		return this.GetDouble(key);
	}

	// Token: 0x0600B61C RID: 46620 RVA: 0x001EFF51 File Offset: 0x001EE151
	public void MinFloat(float value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.MinLong((long)(value * 100f), key);
	}

	// Token: 0x0600B61D RID: 46621 RVA: 0x00521020 File Offset: 0x0051F220
	public void MinFloat(float value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.MinFloat(value, key);
	}

	// Token: 0x0600B61E RID: 46622 RVA: 0x001EFF62 File Offset: 0x001EE162
	public void MaxFloat(float value, SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		this.MaxLong((long)(value * 100f), key);
	}

	// Token: 0x0600B61F RID: 46623 RVA: 0x00521040 File Offset: 0x0051F240
	public void MaxFloat(float value, params object[] enums)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass key = this.method_0(enums);
		this.MaxFloat(value, key);
	}

	// Token: 0x0600B620 RID: 46624 RVA: 0x00521060 File Offset: 0x0051F260
	public List<SessionCountersClass.SessionCounterIdentifierValueClass> GetSupersetIdentifiers(params object[] enums)
	{
		SessionCountersClass.Class2149 @class = new SessionCountersClass.Class2149();
		@class.elements = enums.Select(new Func<object, string>(SessionCountersClass.Class2148.class2148_0.method_0)).ToList<string>();
		return this.Counters.Keys.Where(new Func<SessionCountersClass.SessionCounterIdentifierValueClass, bool>(@class.method_0)).ToList<SessionCountersClass.SessionCounterIdentifierValueClass>();
	}

	// Token: 0x0600B621 RID: 46625 RVA: 0x001EFF73 File Offset: 0x001EE173
	public long GetAllLong(params object[] enums)
	{
		return this.GetSupersetIdentifiers(enums).Sum(new Func<SessionCountersClass.SessionCounterIdentifierValueClass, long>(this.GetLong));
	}

	// Token: 0x0600B622 RID: 46626 RVA: 0x001EFF8D File Offset: 0x001EE18D
	public int GetAllInt(params object[] enums)
	{
		return (int)this.GetAllLong(enums);
	}

	// Token: 0x0600B623 RID: 46627 RVA: 0x001EFF97 File Offset: 0x001EE197
	public float GetAllFloat(params object[] enums)
	{
		return (float)this.GetAllLong(enums) / 100f;
	}

	// Token: 0x0600B624 RID: 46628 RVA: 0x001EFFA7 File Offset: 0x001EE1A7
	public double Get(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		return (double)((key.ValueType == CounterValueType.Float) ? this.GetFloat(key) : ((float)this.GetLong(key)));
	}

	// Token: 0x0600B625 RID: 46629 RVA: 0x001EFFC4 File Offset: 0x001EE1C4
	public void Set(SessionCountersClass.SessionCounterIdentifierValueClass key, double value)
	{
		if (key.ValueType == CounterValueType.Float)
		{
			this.SetFloat((float)value, key);
			return;
		}
		this.SetLong((long)value, key);
	}

	// Token: 0x0600B626 RID: 46630 RVA: 0x001EFFE2 File Offset: 0x001EE1E2
	public double GetAll(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		return (double)((key.ValueType == CounterValueType.Float) ? this.GetAllFloat(new object[]
		{
			key
		}) : ((float)this.GetAllLong(new object[]
		{
			key
		})));
	}

	// Token: 0x0600B627 RID: 46631 RVA: 0x005210C4 File Offset: 0x0051F2C4
	public SessionCountersClass SumCounters(SessionCountersClass otherCounters)
	{
		SessionCountersClass sessionCountersClass = new SessionCountersClass(this.Dictionary_0);
		using (IEnumerator<KeyValuePair<SessionCountersClass.SessionCounterIdentifierValueClass, long>> enumerator = otherCounters.Counters.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SessionCountersClass.Class2150 @class = new SessionCountersClass.Class2150();
				KeyValuePair<SessionCountersClass.SessionCounterIdentifierValueClass, long> keyValuePair = enumerator.Current;
				SessionCountersClass.SessionCounterIdentifierValueClass identifier;
				long num;
				keyValuePair.Deconstruct(out identifier, out num);
				@class.identifier = identifier;
				long value = num;
				if (SessionCountersClass.List_0.Any(new Func<string, bool>(@class.method_0)))
				{
					sessionCountersClass.MaxLong(value, @class.identifier);
				}
				else
				{
					sessionCountersClass.AddLong(value, @class.identifier);
				}
			}
		}
		return sessionCountersClass;
	}

	// Token: 0x0600B628 RID: 46632 RVA: 0x001F0011 File Offset: 0x001EE211
	public void Clear()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x0400926D RID: 37485
	[NonSerialized]
	public static List<string> List_0 = new List<string>
	{
		CounterTag.LongestShot.ToStringNoBox<CounterTag>(),
		CounterTag.LongestKillStreak.ToStringNoBox<CounterTag>()
	};

	// Token: 0x0400926E RID: 37486
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x0400926F RID: 37487
	[NonSerialized]
	public const int Int_1 = 10000;

	// Token: 0x04009270 RID: 37488
	[NonSerialized]
	public Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> Dictionary_0 = new Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long>();

	// Token: 0x04009271 RID: 37489
	[CompilerGenerated]
	private Action<SessionCountersClass.SessionCounterIdentifierValueClass> action_0;

	// Token: 0x02002F33 RID: 12083
	public class SessionCounterIdentifierValueClass : GClass2263<string>
	{
		// Token: 0x170030EF RID: 12527
		// (get) Token: 0x06013862 RID: 79970 RVA: 0x0024BF7C File Offset: 0x0024A17C
		public CounterValueType ValueType { get; }

		// Token: 0x06013863 RID: 79971 RVA: 0x0024BF84 File Offset: 0x0024A184
		public SessionCounterIdentifierValueClass(CounterValueType valueType, IEnumerable<string> values) : base(values)
		{
			this.ValueType = valueType;
		}

		// Token: 0x06013864 RID: 79972 RVA: 0x0024BF94 File Offset: 0x0024A194
		public SessionCounterIdentifierValueClass(CounterValueType valueType, params object[] enums) : base(enums.Select(new Func<object, string>(SessionCountersClass.SessionCounterIdentifierValueClass.Class2147.class2147_0.method_0)).ToList<string>())
		{
			this.ValueType = valueType;
		}

		// Token: 0x040104AC RID: 66732
		[CompilerGenerated]
		[NonSerialized]
		public CounterValueType CounterValueType_0;

		// Token: 0x02003A8F RID: 14991
		[CompilerGenerated]
		[Serializable]
		public class Class2147
		{
			// Token: 0x06016105 RID: 90373 RVA: 0x0026936B File Offset: 0x0026756B
			public string method_0(object @enum)
			{
				return @enum.ToString();
			}

			// Token: 0x04012B78 RID: 76664
			public static readonly SessionCountersClass.SessionCounterIdentifierValueClass.Class2147 class2147_0 = new SessionCountersClass.SessionCounterIdentifierValueClass.Class2147();

			// Token: 0x04012B79 RID: 76665
			public static Func<object, string> func_0;
		}
	}

	// Token: 0x02002F34 RID: 12084
	[CompilerGenerated]
	[Serializable]
	public class Class2148
	{
		// Token: 0x06013867 RID: 79975 RVA: 0x0024BFE1 File Offset: 0x0024A1E1
		public string method_0(object input)
		{
			return input.ToString();
		}

		// Token: 0x040104AD RID: 66733
		public static readonly SessionCountersClass.Class2148 class2148_0 = new SessionCountersClass.Class2148();

		// Token: 0x040104AE RID: 66734
		public static Func<object, string> func_0;
	}

	// Token: 0x02002F35 RID: 12085
	[CompilerGenerated]
	public class Class2149
	{
		// Token: 0x06013869 RID: 79977 RVA: 0x0024BFF1 File Offset: 0x0024A1F1
		public bool method_0(SessionCountersClass.SessionCounterIdentifierValueClass identifier)
		{
			return identifier.IsSupersetOf(this.elements);
		}

		// Token: 0x040104AF RID: 66735
		public List<string> elements;
	}

	// Token: 0x02002F36 RID: 12086
	[CompilerGenerated]
	public class Class2150
	{
		// Token: 0x0601386B RID: 79979 RVA: 0x0024C007 File Offset: 0x0024A207
		public bool method_0(string counter)
		{
			return this.identifier.Contains(counter);
		}

		// Token: 0x040104B0 RID: 66736
		public SessionCountersClass.SessionCounterIdentifierValueClass identifier;
	}
}
