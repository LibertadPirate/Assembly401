using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001249 RID: 4681
public class GClass2314 : IDisposable
{
	// Token: 0x1400022E RID: 558
	// (add) Token: 0x06009383 RID: 37763 RVA: 0x004B7C78 File Offset: 0x004B5E78
	// (remove) Token: 0x06009384 RID: 37764 RVA: 0x004B7CB0 File Offset: 0x004B5EB0
	public event Action<GClass2314.GClass2315> OnNewCCLine
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2314.GClass2315> action = this.action_0;
			Action<GClass2314.GClass2315> action2;
			do
			{
				action2 = action;
				Action<GClass2314.GClass2315> value2 = (Action<GClass2314.GClass2315>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2314.GClass2315>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2314.GClass2315> action = this.action_0;
			Action<GClass2314.GClass2315> action2;
			do
			{
				action2 = action;
				Action<GClass2314.GClass2315> value2 = (Action<GClass2314.GClass2315>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2314.GClass2315>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400022F RID: 559
	// (add) Token: 0x06009385 RID: 37765 RVA: 0x004B7CE8 File Offset: 0x004B5EE8
	// (remove) Token: 0x06009386 RID: 37766 RVA: 0x004B7D20 File Offset: 0x004B5F20
	public event Action OnSubtitlesEnded
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700163F RID: 5695
	// (get) Token: 0x06009387 RID: 37767 RVA: 0x001DADAF File Offset: 0x001D8FAF
	// (set) Token: 0x06009388 RID: 37768 RVA: 0x001DADB7 File Offset: 0x001D8FB7
	public double Duration { get; set; }

	// Token: 0x17001640 RID: 5696
	// (get) Token: 0x06009389 RID: 37769 RVA: 0x001DADC0 File Offset: 0x001D8FC0
	public IEnumerable<GClass2314.GClass2315> CurrentLines
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x0600938A RID: 37770 RVA: 0x004B7D58 File Offset: 0x004B5F58
	public GClass2314(IEnumerable<GClass4073> subtitlesData)
	{
		this.CompositeDisposableClass.Dispose();
		this.Double_0 = AudioSettings.dspTime;
		this.method_0(subtitlesData);
		this.CompositeDisposableClass.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_5)));
		this.CompositeDisposableClass.AddDisposable(new Action(this.method_3));
	}

	// Token: 0x0600938B RID: 37771 RVA: 0x001DADC8 File Offset: 0x001D8FC8
	public void method_0(IEnumerable<GClass4073> subtitlesData)
	{
		this.method_3();
		this.Ienumerable_0 = subtitlesData;
		this.Start().HandleExceptions();
	}

	// Token: 0x0600938C RID: 37772 RVA: 0x004B7DEC File Offset: 0x004B5FEC
	public Task Start()
	{
		GClass2314.Struct466 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2314_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2314.Struct466>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600938D RID: 37773 RVA: 0x004B7E30 File Offset: 0x004B6030
	public Task method_1(GClass4073 line)
	{
		GClass2314.Struct465 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2314_0 = this;
		@struct.line = line;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2314.Struct465>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600938E RID: 37774 RVA: 0x001DADE2 File Offset: 0x001D8FE2
	public Task method_2(double seconds)
	{
		GClass2314.Class1534 @class = new GClass2314.Class1534();
		@class.seconds = seconds;
		@class.startTime = AudioSettings.dspTime;
		return TasksExtensions.WaitUntil(new Func<bool>(@class.method_0), this.CompositeDisposableClass_1.CancellationToken);
	}

	// Token: 0x0600938F RID: 37775 RVA: 0x001DAE16 File Offset: 0x001D9016
	public void method_3()
	{
		this.Duration = 0.0;
		this.List_1.Clear();
		this.CompositeDisposableClass_1.Dispose();
	}

	// Token: 0x06009390 RID: 37776 RVA: 0x001DAE3D File Offset: 0x001D903D
	public void Dispose()
	{
		this.CompositeDisposableClass.Dispose();
	}

	// Token: 0x06009391 RID: 37777 RVA: 0x004B7E7C File Offset: 0x004B607C
	public void method_4()
	{
		string text = this.String_0.Localized(null);
		try
		{
			GStruct284[] source = JsonConvert.DeserializeObject<GStruct284[]>(text);
			this.Ienumerable_0 = source.Select(new Func<GStruct284, GClass4073>(GClass2314.Class1533.class1533_0.method_0));
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.LogError(text);
			string str = JsonConvert.ToString(this.String_0).TrimStart('"').TrimEnd('"');
			this.Ienumerable_0 = new GClass4073[]
			{
				new GClass4073
				{
					Key = "Corrupted subtitles: \"" + str + "\".",
					Start = 0f,
					End = 5f
				}
			};
		}
	}

	// Token: 0x06009392 RID: 37778 RVA: 0x001DAE4A File Offset: 0x001D904A
	[CompilerGenerated]
	public void method_5()
	{
		this.method_0(this.Ienumerable_0);
	}

	// Token: 0x04007B2E RID: 31534
	[CompilerGenerated]
	private Action<GClass2314.GClass2315> action_0;

	// Token: 0x04007B2F RID: 31535
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04007B30 RID: 31536
	[NonSerialized]
	public string String_0;

	// Token: 0x04007B31 RID: 31537
	[NonSerialized]
	public IEnumerable<GClass4073> Ienumerable_0;

	// Token: 0x04007B32 RID: 31538
	[NonSerialized]
	public double Double_0;

	// Token: 0x04007B33 RID: 31539
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x04007B34 RID: 31540
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass_1 = new CompositeDisposableClass();

	// Token: 0x04007B35 RID: 31541
	[NonSerialized]
	public List<Task> List_0 = new List<Task>();

	// Token: 0x04007B36 RID: 31542
	[NonSerialized]
	public List<GClass2314.GClass2315> List_1 = new List<GClass2314.GClass2315>();

	// Token: 0x04007B37 RID: 31543
	[CompilerGenerated]
	[NonSerialized]
	public double Double_1;

	// Token: 0x02002B33 RID: 11059
	public class GClass2315
	{
		// Token: 0x06012C0A RID: 76810 RVA: 0x00243F5C File Offset: 0x0024215C
		public GClass2315(GClass4073 line, Task task)
		{
			this.Line = line;
			this.Task = task;
			this.Text = line.Key.Localized(null);
		}

		// Token: 0x0400F536 RID: 62774
		public readonly GClass4073 Line;

		// Token: 0x0400F537 RID: 62775
		public readonly Task Task;

		// Token: 0x0400F538 RID: 62776
		public readonly string Text;
	}

	// Token: 0x02002B34 RID: 11060
	[CompilerGenerated]
	[Serializable]
	public class Class1533
	{
		// Token: 0x06012C0D RID: 76813 RVA: 0x00243F98 File Offset: 0x00242198
		public GClass4073 method_0(GStruct284 cc)
		{
			return new GClass4073
			{
				Key = cc.Text,
				Start = (float)cc.StartTime,
				End = (float)cc.EndTime
			};
		}

		// Token: 0x0400F539 RID: 62777
		public static readonly GClass2314.Class1533 class1533_0 = new GClass2314.Class1533();

		// Token: 0x0400F53A RID: 62778
		public static Func<GStruct284, GClass4073> func_0;
	}

	// Token: 0x02002B35 RID: 11061
	[CompilerGenerated]
	public class Class1534
	{
		// Token: 0x06012C0F RID: 76815 RVA: 0x00243FCD File Offset: 0x002421CD
		public bool method_0()
		{
			return AudioSettings.dspTime - this.startTime >= this.seconds;
		}

		// Token: 0x0400F53B RID: 62779
		public double startTime;

		// Token: 0x0400F53C RID: 62780
		public double seconds;
	}
}
