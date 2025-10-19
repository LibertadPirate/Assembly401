using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001C67 RID: 7271
public class GClass3619 : GClass3617
{
	// Token: 0x0600DC49 RID: 56393 RVA: 0x00209B7C File Offset: 0x00207D7C
	public GClass3619(Profile profile, AbstractQuestControllerClass quests, InventoryController inventoryController) : base(profile, quests, inventoryController)
	{
	}

	// Token: 0x140003A2 RID: 930
	// (add) Token: 0x0600DC4A RID: 56394 RVA: 0x00583DA0 File Offset: 0x00581FA0
	// (remove) Token: 0x0600DC4B RID: 56395 RVA: 0x00583DD8 File Offset: 0x00581FD8
	public event Action<bool> OnSetDialogActive
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600DC4C RID: 56396 RVA: 0x00583E10 File Offset: 0x00582010
	public override void StartDialog(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null)
	{
		string a = traderId.ToString();
		Profile.TraderInfo trader = base.Trader;
		if (a != ((trader != null) ? trader.Id : null))
		{
			this.History = new GClass3667(100);
		}
		BackendConfigSettingsClass.TraderSettings traderSettings;
		if (!Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(traderId, out traderSettings))
		{
			Debug.LogError(string.Format("Settings for trader {0} not found", traderId));
		}
		MongoID? mongoID = entryDialogId;
		if (mongoID == null)
		{
			entryDialogId = ((traderSettings != null) ? traderSettings.MainDialog : null);
		}
		if (entryDialogId == null)
		{
			Debug.LogError("Entry dialog id not found. Something went wrong. Ending dialog");
			base.method_10(new GClass3643());
			return;
		}
		this.Ginterface462_0 = animationController;
		this.SetUp();
		GStruct155 gstruct = base.method_8(traderId, entryDialogId.Value);
		if (gstruct.Failed)
		{
			Debug.LogError(gstruct.Error);
		}
	}

	// Token: 0x0600DC4D RID: 56397 RVA: 0x00209B87 File Offset: 0x00207D87
	public void StopDialog()
	{
		base.Trader = null;
		this.SetCurrentDialog(null);
		base.method_1();
		this.Ginterface462_0 = null;
		TaskCompletionSource taskCompletionSource_ = this.TaskCompletionSource_0;
		if (taskCompletionSource_ != null)
		{
			taskCompletionSource_.TrySetResult(true);
		}
		this.TaskCompletionSource_0 = null;
	}

	// Token: 0x0600DC4E RID: 56398 RVA: 0x00209BBE File Offset: 0x00207DBE
	public override void SetUp()
	{
	}

	// Token: 0x0600DC4F RID: 56399 RVA: 0x00209BC0 File Offset: 0x00207DC0
	public override void OnExecuteLineHandler(GClass3625 line)
	{
		base.OnExecuteLineHandler(line);
		this.method_12(line).HandleExceptions();
	}

	// Token: 0x0600DC50 RID: 56400 RVA: 0x00583EEC File Offset: 0x005820EC
	public Task method_12(GClass3625 line)
	{
		GClass3619.Struct958 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.line = line;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct958>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC51 RID: 56401 RVA: 0x00583F38 File Offset: 0x00582138
	public Task method_13(MongoID traderId, MongoID dialogId, GClass3625 line)
	{
		GClass3619.Struct959 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.traderId = traderId;
		@struct.dialogId = dialogId;
		@struct.line = line;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct959>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC52 RID: 56402 RVA: 0x00583F94 File Offset: 0x00582194
	public override void ExecuteDialogAction(GClass3629 dialogAction, out bool isQuit)
	{
		isQuit = false;
		GClass3633 gclass = dialogAction as GClass3633;
		Task task;
		if (gclass == null)
		{
			GClass3638 gclass2 = dialogAction as GClass3638;
			if (gclass2 == null)
			{
				GClass3635 gclass3 = dialogAction as GClass3635;
				if (gclass3 == null)
				{
					GClass3631 gclass4 = dialogAction as GClass3631;
					if (gclass4 == null)
					{
						base.ExecuteDialogAction(dialogAction, out isQuit);
						return;
					}
					task = this.method_14(gclass4);
				}
				else
				{
					task = this.method_15(gclass3);
				}
			}
			else
			{
				task = this.method_16(gclass2);
			}
		}
		else
		{
			task = this.method_17(gclass);
		}
		this.method_19(task);
	}

	// Token: 0x0600DC53 RID: 56403 RVA: 0x00584008 File Offset: 0x00582208
	public Task method_14(GClass3631 dialogPurchaseServiceAction)
	{
		GClass3619.Struct962 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.dialogPurchaseServiceAction = dialogPurchaseServiceAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct962>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC54 RID: 56404 RVA: 0x00584054 File Offset: 0x00582254
	public Task method_15(GClass3635 finishQuestDialogAction)
	{
		GClass3619.Struct960 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.finishQuestDialogAction = finishQuestDialogAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct960>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC55 RID: 56405 RVA: 0x005840A0 File Offset: 0x005822A0
	public Task method_16(GClass3638 handoverAction)
	{
		GClass3619.Struct961 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.handoverAction = handoverAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct961>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC56 RID: 56406 RVA: 0x005840EC File Offset: 0x005822EC
	public Task method_17(GClass3633 acceptQuestDialogAction)
	{
		GClass3619.Struct956 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.acceptQuestDialogAction = acceptQuestDialogAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct956>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC57 RID: 56407 RVA: 0x00584138 File Offset: 0x00582338
	public Task method_18(Task animationTask)
	{
		GClass3619.Struct957 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3619_0 = this;
		@struct.animationTask = animationTask;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3619.Struct957>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DC58 RID: 56408 RVA: 0x00209BD5 File Offset: 0x00207DD5
	public bool ExecuteLineByIndex(int index)
	{
		GClass3620 currentDialog = base.CurrentDialog;
		if (currentDialog != null && currentDialog.IsBlocked)
		{
			return false;
		}
		GClass3620 currentDialog2 = base.CurrentDialog;
		return currentDialog2 != null && currentDialog2.ExecuteLineByIndex(index);
	}

	// Token: 0x0600DC59 RID: 56409 RVA: 0x00584184 File Offset: 0x00582384
	public bool TrySkipAnimation()
	{
		GClass3620 currentDialog = base.CurrentDialog;
		if (currentDialog != null && currentDialog.IsBlocked)
		{
			return false;
		}
		bool result = false;
		if (this.TaskCompletionSource_0 != null)
		{
			this.TaskCompletionSource_0.TrySetResult(true);
			result = true;
		}
		GInterface462 ginterface462_ = this.Ginterface462_0;
		if (ginterface462_ != null)
		{
			ginterface462_.SkipAnimation();
		}
		return result;
	}

	// Token: 0x0600DC5A RID: 56410 RVA: 0x00209BFF File Offset: 0x00207DFF
	public override void Dispose()
	{
		this.StopDialog();
		base.Dispose();
	}

	// Token: 0x0600DC5B RID: 56411 RVA: 0x00209C0D File Offset: 0x00207E0D
	[CompilerGenerated]
	public void method_19(Task task)
	{
		if (task == null)
		{
			return;
		}
		Task task_ = this.Task_0;
		if (task_ == null || task_.IsCompleted)
		{
			Debug.LogError("Action task is not completed");
			return;
		}
		this.Task_0 = task;
	}

	// Token: 0x0400A7D9 RID: 42969
	[NonSerialized]
	public Task Task_0;

	// Token: 0x0400A7DA RID: 42970
	[NonSerialized]
	public GInterface462 Ginterface462_0;

	// Token: 0x0400A7DB RID: 42971
	[NonSerialized]
	public TaskCompletionSource TaskCompletionSource_0;

	// Token: 0x0400A7DC RID: 42972
	[CompilerGenerated]
	private Action<bool> action_3;

	// Token: 0x02003310 RID: 13072
	[CompilerGenerated]
	[Serializable]
	public class Class2634
	{
		// Token: 0x060146F4 RID: 83700 RVA: 0x002560A6 File Offset: 0x002542A6
		public int method_0(Item item)
		{
			return item.StackObjectsCount;
		}

		// Token: 0x04011154 RID: 69972
		public static readonly GClass3619.Class2634 class2634_0 = new GClass3619.Class2634();

		// Token: 0x04011155 RID: 69973
		public static Func<Item, int> func_0;
	}

	// Token: 0x02003311 RID: 13073
	[CompilerGenerated]
	public class Class2635
	{
		// Token: 0x060146F6 RID: 83702 RVA: 0x002560B6 File Offset: 0x002542B6
		public bool method_0(SubService subService)
		{
			return subService.Id != this.subServiceId;
		}

		// Token: 0x04011156 RID: 69974
		public string subServiceId;
	}

	// Token: 0x02003312 RID: 13074
	[CompilerGenerated]
	public class Class2636
	{
		// Token: 0x060146F8 RID: 83704 RVA: 0x006ED1DC File Offset: 0x006EB3DC
		public bool method_0(KeyValuePair<Condition, ConditionProgressChecker> checker)
		{
			return checker.Key.id == this.handoverAction.ConditionId;
		}

		// Token: 0x04011157 RID: 69975
		public GClass3638 handoverAction;
	}
}
