using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02001B36 RID: 6966
public abstract class GClass3519 : BaseInventoryOperationClass
{
	// Token: 0x0600D379 RID: 54137 RVA: 0x00203DC1 File Offset: 0x00201FC1
	public GClass3519(ushort id, TraderControllerClass controller, AbstractQuestControllerClass questController, QuestClass quest) : base(id, controller)
	{
		this.QuestClass = quest;
		this.AbstractQuestControllerClass = questController;
	}

	// Token: 0x0600D37A RID: 54138
	public abstract Task<IResult> ExecuteAsync();

	// Token: 0x0600D37B RID: 54139 RVA: 0x0056E990 File Offset: 0x0056CB90
	public sealed override void ExecuteInternal(Callback callback)
	{
		GClass3519.Class2509 @class = new GClass3519.Class2509();
		@class.callback = callback;
		this.ExecuteAsync().ContinueWith(new Action<Task<IResult>>(@class.method_0), TaskContinuationOptions.ExecuteSynchronously).HandleExceptions();
	}

	// Token: 0x0600D37C RID: 54140 RVA: 0x00203DDA File Offset: 0x00201FDA
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A364 RID: 41828
	[NonSerialized]
	public QuestClass QuestClass;

	// Token: 0x0400A365 RID: 41829
	[NonSerialized]
	public AbstractQuestControllerClass AbstractQuestControllerClass;

	// Token: 0x02003230 RID: 12848
	[CompilerGenerated]
	public class Class2509
	{
		// Token: 0x060143B7 RID: 82871 RVA: 0x00254130 File Offset: 0x00252330
		public void method_0(Task<IResult> acceptTask)
		{
			this.callback(acceptTask.Result);
		}

		// Token: 0x04010E15 RID: 69141
		public Callback callback;
	}
}
