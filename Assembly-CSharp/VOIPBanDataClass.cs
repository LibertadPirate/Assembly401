using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001199 RID: 4505
public class VOIPBanDataClass
{
	// Token: 0x1400020C RID: 524
	// (add) Token: 0x06008E08 RID: 36360 RVA: 0x004A3B7C File Offset: 0x004A1D7C
	// (remove) Token: 0x06008E09 RID: 36361 RVA: 0x004A3BB4 File Offset: 0x004A1DB4
	public event Action OnBanExpired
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

	// Token: 0x1700159E RID: 5534
	// (get) Token: 0x06008E0A RID: 36362 RVA: 0x004A3BEC File Offset: 0x004A1DEC
	[JsonIgnore]
	public bool Expired
	{
		get
		{
			return this.TimeLeft.TotalSeconds <= 0.0;
		}
	}

	// Token: 0x1700159F RID: 5535
	// (get) Token: 0x06008E0B RID: 36363 RVA: 0x001D7463 File Offset: 0x001D5663
	[JsonIgnore]
	public DateTime BanUntil
	{
		get
		{
			return EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)this.ExpirationTime);
		}
	}

	// Token: 0x170015A0 RID: 5536
	// (get) Token: 0x06008E0C RID: 36364 RVA: 0x001D7471 File Offset: 0x001D5671
	[JsonIgnore]
	public TimeSpan TimeLeft
	{
		get
		{
			return TimeSpan.FromSeconds((double)this.ExpirationTime - EFTDateTimeClass.UtcNowUnix);
		}
	}

	// Token: 0x06008E0D RID: 36365 RVA: 0x001D7485 File Offset: 0x001D5685
	public VOIPBanDataClass(GClass2222 descriptor) : this(descriptor.Type, descriptor.ExpirationTime)
	{
	}

	// Token: 0x06008E0E RID: 36366 RVA: 0x001D7499 File Offset: 0x001D5699
	public VOIPBanDataClass(EBanType type, long expirationTime)
	{
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		base..ctor();
		this.Type = type;
		this.ExpirationTime = expirationTime;
		this.method_1();
	}

	// Token: 0x06008E0F RID: 36367 RVA: 0x001D74C0 File Offset: 0x001D56C0
	public VOIPBanDataClass()
	{
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		base..ctor();
	}

	// Token: 0x06008E10 RID: 36368 RVA: 0x001D74D3 File Offset: 0x001D56D3
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		this.method_1();
	}

	// Token: 0x06008E11 RID: 36369 RVA: 0x004A3C18 File Offset: 0x004A1E18
	public void method_1()
	{
		lock (this)
		{
			if (this.Task_0 == null)
			{
				this.Task_0 = this.method_2();
				this.Task_0.HandleExceptions();
			}
		}
	}

	// Token: 0x06008E12 RID: 36370 RVA: 0x004A3C70 File Offset: 0x004A1E70
	public Task method_2()
	{
		VOIPBanDataClass.Struct334 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.VOIPBanDataClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<VOIPBanDataClass.Struct334>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06008E13 RID: 36371 RVA: 0x001D74DB File Offset: 0x001D56DB
	public void Dispose()
	{
		this.action_0 = null;
		this.CancellationTokenSource_0.Cancel();
	}

	// Token: 0x06008E14 RID: 36372 RVA: 0x001D74EF File Offset: 0x001D56EF
	[CompilerGenerated]
	public void method_3()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x040075B3 RID: 30131
	public const string EXHIBITION_BLOCKED_MESSAGE = "Exhibition/BlockedMessage";

	// Token: 0x040075B4 RID: 30132
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040075B5 RID: 30133
	public readonly EBanType Type;

	// Token: 0x040075B6 RID: 30134
	public readonly long ExpirationTime;

	// Token: 0x040075B7 RID: 30135
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x040075B8 RID: 30136
	[NonSerialized]
	public Task Task_0;
}
