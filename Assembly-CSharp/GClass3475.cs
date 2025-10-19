using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001AF1 RID: 6897
public abstract class GClass3475<T> : BaseInventoryOperationClass where T : class, IExecute, IRaiseEvents
{
	// Token: 0x170023D9 RID: 9177
	// (get) Token: 0x0600D20F RID: 53775 RVA: 0x0020284C File Offset: 0x00200A4C
	public bool Boolean_0
	{
		get
		{
			return this.Gstruct154_0.Succeeded && this.Gstruct154_0.Value != null;
		}
	}

	// Token: 0x0600D210 RID: 53776 RVA: 0x00202870 File Offset: 0x00200A70
	public GClass3475(ushort id, TraderControllerClass controller, T simulatedResult) : base(id, controller)
	{
		this.Gparam_0 = simulatedResult;
		T t = this.Gparam_0;
		if (t != null)
		{
			t.RaiseEvents(this.TraderControllerClass, CommandStatus.Begin);
		}
		this.Gstruct156_0 = new GStruct156<T>(simulatedResult);
	}

	// Token: 0x0600D211 RID: 53777
	public abstract Task<IResult> ExecuteInternal();

	// Token: 0x0600D212 RID: 53778 RVA: 0x002028AA File Offset: 0x00200AAA
	public override IResult CanExecute()
	{
		return this.Gstruct156_0.ToResult();
	}

	// Token: 0x0600D213 RID: 53779 RVA: 0x0056C170 File Offset: 0x0056A370
	public sealed override void ExecuteInternal(Callback callback)
	{
		GClass3475<T>.Class2505 @class = new GClass3475<T>.Class2505();
		@class.callback = callback;
		this.ExecuteInternal().ContinueWith(new Action<Task<IResult>>(@class.method_0), TaskContinuationOptions.ExecuteSynchronously).HandleExceptions();
	}

	// Token: 0x0600D214 RID: 53780 RVA: 0x0056C1AC File Offset: 0x0056A3AC
	public Task method_3(Item item, ItemAddress from, ItemAddress to, GInterface438 operation = null)
	{
		GClass3475<T>.Struct907 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3475_0 = this;
		@struct.item = item;
		@struct.from = from;
		@struct.to = to;
		@struct.operation = operation;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3475<T>.Struct907>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D215 RID: 53781 RVA: 0x0056C210 File Offset: 0x0056A410
	public Task method_4(Item item, ItemAddress to, GInterface438 operation = null)
	{
		GClass3475<T>.Struct906 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3475_0 = this;
		@struct.item = item;
		@struct.to = to;
		@struct.operation = operation;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3475<T>.Struct906>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D216 RID: 53782 RVA: 0x0056C26C File Offset: 0x0056A46C
	public virtual GStruct154<T> Execute()
	{
		if (this.Gstruct156_0.Failed)
		{
			this.Gstruct154_0 = this.Gstruct156_0.Error;
			return this.Gstruct154_0;
		}
		GStruct153 gstruct = this.Gstruct156_0.Value.Execute();
		this.Gstruct154_0 = (gstruct.Succeeded ? new GStruct154<T>((T)((object)gstruct.Value)) : gstruct.Error);
		if (this.Gstruct154_0.Succeeded && this.Gstruct156_0.Value == null)
		{
			throw new Exception("Execution of \"" + typeof(T).Name + "\" returned an empty result.");
		}
		return this.Gstruct154_0;
	}

	// Token: 0x0600D217 RID: 53783 RVA: 0x002028BC File Offset: 0x00200ABC
	public IResult method_5()
	{
		if (this.Gstruct154_0.Succeeded && this.Gstruct154_0.Value == null)
		{
			throw new Exception("`Execute` must be called before calling `FinishExecution`.");
		}
		return this.Gstruct154_0.ToResult();
	}

	// Token: 0x0600D218 RID: 53784 RVA: 0x002028F8 File Offset: 0x00200AF8
	public IResult method_6()
	{
		this.Execute();
		return this.method_5();
	}

	// Token: 0x0600D219 RID: 53785 RVA: 0x0056C330 File Offset: 0x0056A530
	public void method_7()
	{
		if (base.Status == EOperationStatus.Failed)
		{
			T t = this.Gstruct154_0.Value;
			if (t != null)
			{
				t.RollBack();
			}
		}
		if (base.Status == EOperationStatus.Succeeded)
		{
			T t2 = this.Gstruct154_0.Value;
			if (t2 == null)
			{
				return;
			}
			t2.RaiseEvents(this.TraderControllerClass, CommandStatus.Succeed);
			return;
		}
		else
		{
			T t3 = this.Gparam_0;
			if (t3 == null)
			{
				return;
			}
			t3.RaiseEvents(this.TraderControllerClass, CommandStatus.Failed);
			return;
		}
	}

	// Token: 0x0600D21A RID: 53786 RVA: 0x00202907 File Offset: 0x00200B07
	public override void Dispose()
	{
		this.method_7();
	}

	// Token: 0x0400A2AF RID: 41647
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400A2B0 RID: 41648
	[NonSerialized]
	public GStruct154<T> Gstruct154_0;

	// Token: 0x0400A2B1 RID: 41649
	[NonSerialized]
	public GStruct156<T> Gstruct156_0;

	// Token: 0x020031FE RID: 12798
	public class ExecutionException : Exception
	{
		// Token: 0x06014360 RID: 82784 RVA: 0x00253CBC File Offset: 0x00251EBC
		public ExecutionException(Error error) : base(error.ToString())
		{
			this.Error = error;
		}

		// Token: 0x04010D68 RID: 68968
		public readonly Error Error;
	}

	// Token: 0x020031FF RID: 12799
	public class Exception5 : Exception
	{
		// Token: 0x06014361 RID: 82785 RVA: 0x00253CD1 File Offset: 0x00251ED1
		public Exception5(string error) : base(error)
		{
		}
	}

	// Token: 0x02003200 RID: 12800
	public class Exception6 : Exception
	{
		// Token: 0x06014362 RID: 82786 RVA: 0x00253CDA File Offset: 0x00251EDA
		public Exception6(string error) : base(error)
		{
		}
	}

	// Token: 0x02003201 RID: 12801
	[CompilerGenerated]
	public class Class2505
	{
		// Token: 0x06014364 RID: 82788 RVA: 0x006E55C0 File Offset: 0x006E37C0
		public void method_0(Task<IResult> finishedTask)
		{
			if (!finishedTask.IsFaulted)
			{
				this.callback(finishedTask.Result);
				return;
			}
			AggregateException exception = finishedTask.Exception;
			Exception ex = (exception != null) ? exception.InnerExceptions.FirstOrDefault<Exception>() : null;
			if (ex != null)
			{
				Debug.LogException(ex);
			}
			GClass3475<T>.ExecutionException ex2 = ex as GClass3475<T>.ExecutionException;
			if (ex2 != null)
			{
				this.callback.Fail(ex2.Error.ToString());
				return;
			}
			GClass3475<T>.Exception6 exception2 = ex as GClass3475<T>.Exception6;
			if (exception2 != null)
			{
				this.callback.Fail(exception2.Message);
				return;
			}
			GClass3475<T>.Exception5 exception3 = ex as GClass3475<T>.Exception5;
			if (exception3 != null)
			{
				this.callback.Fail(exception3.Message);
				throw exception3;
			}
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		// Token: 0x04010D69 RID: 68969
		public Callback callback;
	}
}
