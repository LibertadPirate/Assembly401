using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000D8D RID: 3469
public class GClass1454
{
	// Token: 0x1400013A RID: 314
	// (add) Token: 0x06006A7F RID: 27263 RVA: 0x0042E01C File Offset: 0x0042C21C
	// (remove) Token: 0x06006A80 RID: 27264 RVA: 0x0042E054 File Offset: 0x0042C254
	public event Action<Enum, float> OnStartState
	{
		[CompilerGenerated]
		add
		{
			Action<Enum, float> action = this.action_0;
			Action<Enum, float> action2;
			do
			{
				action2 = action;
				Action<Enum, float> value2 = (Action<Enum, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Enum, float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Enum, float> action = this.action_0;
			Action<Enum, float> action2;
			do
			{
				action2 = action;
				Action<Enum, float> value2 = (Action<Enum, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Enum, float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000F1D RID: 3869
	// (get) Token: 0x06006A81 RID: 27265 RVA: 0x001BF015 File Offset: 0x001BD215
	public Enum CurrentState
	{
		get
		{
			return this.Class924_1.My;
		}
	}

	// Token: 0x06006A82 RID: 27266 RVA: 0x0042E08C File Offset: 0x0042C28C
	public GClass1454(Type stateEnumType, Enum defaultEvent)
	{
		int length = Enum.GetValues(stateEnumType).Length;
		this.Class924_0 = new GClass1454.Class924[length];
		for (int i = 0; i < length; i++)
		{
			this.Class924_0[i] = new GClass1454.Class924();
		}
		this.Class924_1 = this.Class924_0[Convert.ToInt32(defaultEvent)];
	}

	// Token: 0x06006A83 RID: 27267 RVA: 0x0042E108 File Offset: 0x0042C308
	public void Update()
	{
		bool flag = this.Class924_2 != null;
		if (this.Class924_1 == null)
		{
			return;
		}
		bool start = false;
		bool end = false;
		if (flag && (start = (this.Class924_1.Duration > 0f || this.Class924_1 != this.Class924_2)))
		{
			this.Class924_1 = this.Class924_2;
			this.Class924_2 = null;
			this.Class924_3 = null;
			this.method_1(this.Class924_1.My, this.Class924_1.Duration);
		}
		if (this.method_2())
		{
			this.Class924_2 = (this.Class924_3 ?? this.Class924_0[this.Class924_1.OnTimeEndState]);
			this.Class924_3 = null;
			end = true;
		}
		if (this.Class924_1.Action != null)
		{
			this.Class924_1.Action(start, end);
		}
	}

	// Token: 0x06006A84 RID: 27268 RVA: 0x0042E1E4 File Offset: 0x0042C3E4
	public void DoEvent(Enum @event)
	{
		int key = Convert.ToInt32(@event);
		GClass1454.Class926 @class;
		if (this.Class924_1.Events.TryGetValue(key, out @class))
		{
			int nextState = @class.GetNextState();
			if (nextState != -1)
			{
				this.Class924_3 = this.Class924_0[nextState];
			}
		}
	}

	// Token: 0x06006A85 RID: 27269 RVA: 0x001BF022 File Offset: 0x001BD222
	public void SetNextState(Enum state)
	{
		this.Class924_2 = this.Class924_0[Convert.ToInt32(state)];
	}

	// Token: 0x06006A86 RID: 27270 RVA: 0x001BF037 File Offset: 0x001BD237
	public void SetStateImmediate(Enum state)
	{
		this.Class924_2 = this.Class924_0[Convert.ToInt32(state)];
		this.Class924_3 = null;
		this.Float_0 = 0f;
	}

	// Token: 0x06006A87 RID: 27271 RVA: 0x001BF05E File Offset: 0x001BD25E
	public void AddState(Enum state, float duration, Enum onTimeEndState, GClass1454.GDelegate44 action = null)
	{
		this.Class924_0[Convert.ToInt32(state)].Initialize(state, action, duration, Convert.ToInt32(onTimeEndState));
	}

	// Token: 0x06006A88 RID: 27272 RVA: 0x0042E228 File Offset: 0x0042C428
	public void AddState(Enum state, GClass1454.GDelegate44 action = null)
	{
		int num = Convert.ToInt32(state);
		this.Class924_0[num].Initialize(state, action, -1f, num);
	}

	// Token: 0x06006A89 RID: 27273 RVA: 0x0042E254 File Offset: 0x0042C454
	public void AddTransition(Enum fromState, Enum @event, Func<Enum> action)
	{
		Dictionary<int, GClass1454.Class926> events = this.Class924_0[Convert.ToInt32(fromState)].Events;
		int key = Convert.ToInt32(@event);
		GClass1454.Class926 @class;
		if (!events.TryGetValue(key, out @class))
		{
			events.Add(key, @class = new GClass1454.Class926());
		}
		@class.SetFunc(action);
	}

	// Token: 0x06006A8A RID: 27274 RVA: 0x001BF07C File Offset: 0x001BD27C
	public void AddTransition(Enum fromState, Enum @event, Func<bool> action, Enum toState)
	{
		this.method_0(fromState, @event, toState, action);
	}

	// Token: 0x06006A8B RID: 27275 RVA: 0x001BF089 File Offset: 0x001BD289
	public void AddTransition(Enum fromState, Enum @event, Enum toState)
	{
		this.method_0(fromState, @event, toState, null);
	}

	// Token: 0x06006A8C RID: 27276 RVA: 0x0042E29C File Offset: 0x0042C49C
	public void method_0(Enum fromState, Enum @event, Enum toState, Func<bool> action)
	{
		Dictionary<int, GClass1454.Class926> events = this.Class924_0[Convert.ToInt32(fromState)].Events;
		int key = Convert.ToInt32(@event);
		GClass1454.Class926 @class;
		if (!events.TryGetValue(key, out @class))
		{
			events.Add(key, @class = new GClass1454.Class926());
		}
		if (action == null)
		{
			@class.DefaultState = Convert.ToInt32(toState);
			return;
		}
		@class.AddCase(action, Convert.ToInt32(toState));
	}

	// Token: 0x06006A8D RID: 27277 RVA: 0x0042E2FC File Offset: 0x0042C4FC
	public void method_1(Enum state, float duration)
	{
		float num = (Time.time < this.Float_0) ? this.Float_0 : Time.time;
		this.Float_0 = num + duration;
		this.action_0(state, num);
	}

	// Token: 0x06006A8E RID: 27278 RVA: 0x001BF095 File Offset: 0x001BD295
	public void FixCurrentStateDuration(float newDuration)
	{
		this.Float_0 = this.Float_0 - this.Class924_1.Duration + newDuration;
	}

	// Token: 0x06006A8F RID: 27279 RVA: 0x001BF0B1 File Offset: 0x001BD2B1
	public void SetStateDuration(Enum state, float newDuration)
	{
		this.Class924_0[Convert.ToInt32(state)].Duration = newDuration;
	}

	// Token: 0x06006A90 RID: 27280 RVA: 0x001BF0C6 File Offset: 0x001BD2C6
	public bool method_2()
	{
		return Time.time + 0.0625f >= this.Float_0;
	}

	// Token: 0x04005D8E RID: 23950
	[NonSerialized]
	public GClass1454.Class924[] Class924_0;

	// Token: 0x04005D8F RID: 23951
	[CompilerGenerated]
	private Action<Enum, float> action_0 = new Action<Enum, float>(GClass1454.Class928.class928_0.method_0);

	// Token: 0x04005D90 RID: 23952
	[NonSerialized]
	public GClass1454.Class924 Class924_1;

	// Token: 0x04005D91 RID: 23953
	[NonSerialized]
	public GClass1454.Class924 Class924_2;

	// Token: 0x04005D92 RID: 23954
	[NonSerialized]
	public GClass1454.Class924 Class924_3;

	// Token: 0x04005D93 RID: 23955
	[NonSerialized]
	public float Float_0;

	// Token: 0x02002791 RID: 10129
	public class Class924
	{
		// Token: 0x06011CD2 RID: 72914 RVA: 0x00239534 File Offset: 0x00237734
		public void Initialize(Enum my, GClass1454.GDelegate44 action, float duration, int onTimeEndState)
		{
			this.Duration = duration;
			this.OnTimeEndState = onTimeEndState;
			this.My = my;
			this.Action = (action ?? GClass1454.Class924.Gdelegate44_0);
		}

		// Token: 0x0400E5A8 RID: 58792
		public Enum My;

		// Token: 0x0400E5A9 RID: 58793
		public GClass1454.GDelegate44 Action;

		// Token: 0x0400E5AA RID: 58794
		public float Duration;

		// Token: 0x0400E5AB RID: 58795
		public Dictionary<int, GClass1454.Class926> Events = new Dictionary<int, GClass1454.Class926>();

		// Token: 0x0400E5AC RID: 58796
		public int OnTimeEndState;

		// Token: 0x0400E5AD RID: 58797
		[NonSerialized]
		public static GClass1454.GDelegate44 Gdelegate44_0 = new GClass1454.GDelegate44(GClass1454.Class924.Class925.class925_0.method_0);

		// Token: 0x02003976 RID: 14710
		[CompilerGenerated]
		[Serializable]
		public class Class925
		{
			// Token: 0x06015AA5 RID: 88741 RVA: 0x00263E40 File Offset: 0x00262040
			public void method_0(bool s, bool e)
			{
			}

			// Token: 0x0401279B RID: 75675
			public static readonly GClass1454.Class924.Class925 class925_0 = new GClass1454.Class924.Class925();
		}
	}

	// Token: 0x02002792 RID: 10130
	public class Class926
	{
		// Token: 0x06011CD5 RID: 72917 RVA: 0x00673DB4 File Offset: 0x00671FB4
		public int GetNextState()
		{
			if (this.Func_0 != null)
			{
				return Convert.ToInt32(this.Func_0());
			}
			foreach (GClass1454.Class926.Class927 @class in this.List_0)
			{
				if (@class._action())
				{
					return @class._state;
				}
			}
			return this.DefaultState;
		}

		// Token: 0x06011CD6 RID: 72918 RVA: 0x00239586 File Offset: 0x00237786
		public void AddCase(Func<bool> action, int state)
		{
			this.List_0.Add(new GClass1454.Class926.Class927
			{
				_action = action,
				_state = state
			});
		}

		// Token: 0x06011CD7 RID: 72919 RVA: 0x002395A6 File Offset: 0x002377A6
		public void SetFunc(Func<Enum> func)
		{
			this.Func_0 = func;
		}

		// Token: 0x0400E5AE RID: 58798
		[NonSerialized]
		public List<GClass1454.Class926.Class927> List_0 = new List<GClass1454.Class926.Class927>();

		// Token: 0x0400E5AF RID: 58799
		[NonSerialized]
		public Func<Enum> Func_0;

		// Token: 0x0400E5B0 RID: 58800
		public int DefaultState = -1;

		// Token: 0x02003977 RID: 14711
		public class Class927
		{
			// Token: 0x0401279C RID: 75676
			public Func<bool> _action;

			// Token: 0x0401279D RID: 75677
			public int _state;
		}
	}

	// Token: 0x02002793 RID: 10131
	// (Invoke) Token: 0x06011CDA RID: 72922
	public delegate void GDelegate44(bool start, bool end);

	// Token: 0x02002794 RID: 10132
	[CompilerGenerated]
	[Serializable]
	public class Class928
	{
		// Token: 0x06011CDF RID: 72927 RVA: 0x002395DD File Offset: 0x002377DD
		public void method_0(Enum e, float f)
		{
		}

		// Token: 0x0400E5B1 RID: 58801
		public static readonly GClass1454.Class928 class928_0 = new GClass1454.Class928();

		// Token: 0x0400E5B2 RID: 58802
		public static Action<Enum, float> action_0;
	}
}
