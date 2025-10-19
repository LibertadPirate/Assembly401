using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Dialogs;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001C2F RID: 7215
public abstract class GClass3617 : GInterface460, GInterface461, IDisposable
{
	// Token: 0x0600DAAC RID: 55980 RVA: 0x00581138 File Offset: 0x0057F338
	public GClass3617(Profile profile, AbstractQuestControllerClass quests, InventoryController inventoryController)
	{
		this.Gclass3624_0 = GClass3624.Instance;
		this.Profile_0 = profile;
		this.AbstractQuestControllerClass_1 = quests;
		this.InventoryController_0 = inventoryController;
		this.CompositeDisposableClass_1.AddDisposable<GClass3667>(this.History);
	}

	// Token: 0x14000396 RID: 918
	// (add) Token: 0x0600DAAD RID: 55981 RVA: 0x005811D4 File Offset: 0x0057F3D4
	// (remove) Token: 0x0600DAAE RID: 55982 RVA: 0x0058120C File Offset: 0x0057F40C
	public event Action<GClass3620> OnDialogChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3620> action = this.action_0;
			Action<GClass3620> action2;
			do
			{
				action2 = action;
				Action<GClass3620> value2 = (Action<GClass3620>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3620>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3620> action = this.action_0;
			Action<GClass3620> action2;
			do
			{
				action2 = action;
				Action<GClass3620> value2 = (Action<GClass3620>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3620>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000397 RID: 919
	// (add) Token: 0x0600DAAF RID: 55983 RVA: 0x00581244 File Offset: 0x0057F444
	// (remove) Token: 0x0600DAB0 RID: 55984 RVA: 0x0058127C File Offset: 0x0057F47C
	public event Action<GClass3629> OnActionFinished
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3629> action = this.action_1;
			Action<GClass3629> action2;
			do
			{
				action2 = action;
				Action<GClass3629> value2 = (Action<GClass3629>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3629>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3629> action = this.action_1;
			Action<GClass3629> action2;
			do
			{
				action2 = action;
				Action<GClass3629> value2 = (Action<GClass3629>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3629>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000398 RID: 920
	// (add) Token: 0x0600DAB1 RID: 55985 RVA: 0x005812B4 File Offset: 0x0057F4B4
	// (remove) Token: 0x0600DAB2 RID: 55986 RVA: 0x005812EC File Offset: 0x0057F4EC
	public event Action OnBlockDialog
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170025AE RID: 9646
	// (get) Token: 0x0600DAB3 RID: 55987 RVA: 0x00208BAA File Offset: 0x00206DAA
	// (set) Token: 0x0600DAB4 RID: 55988 RVA: 0x00208BB2 File Offset: 0x00206DB2
	public GClass3620 CurrentDialog { get; set; }

	// Token: 0x170025AF RID: 9647
	// (get) Token: 0x0600DAB5 RID: 55989 RVA: 0x00208BBB File Offset: 0x00206DBB
	// (set) Token: 0x0600DAB6 RID: 55990 RVA: 0x00208BC3 File Offset: 0x00206DC3
	public GClass3625 LastNpcLine { get; set; }

	// Token: 0x170025B0 RID: 9648
	// (get) Token: 0x0600DAB7 RID: 55991 RVA: 0x00208BCC File Offset: 0x00206DCC
	public Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> Dictionary_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.ServicesData;
		}
	}

	// Token: 0x170025B1 RID: 9649
	// (get) Token: 0x0600DAB8 RID: 55992 RVA: 0x00208BD8 File Offset: 0x00206DD8
	// (set) Token: 0x0600DAB9 RID: 55993 RVA: 0x00208BE0 File Offset: 0x00206DE0
	public string String_0 { get; set; }

	// Token: 0x170025B2 RID: 9650
	// (get) Token: 0x0600DABA RID: 55994 RVA: 0x00208BE9 File Offset: 0x00206DE9
	// (set) Token: 0x0600DABB RID: 55995 RVA: 0x00581324 File Offset: 0x0057F524
	public Profile.TraderInfo Trader
	{
		get
		{
			return this.TraderInfo_0;
		}
		set
		{
			if (this.TraderInfo_0 == value)
			{
				return;
			}
			if (this.TraderInfo_0 != null)
			{
				this.TraderInfo_0.OnTraderServicesUpdated -= this.ServiceUpdateHandler;
			}
			this.TraderInfo_0 = value;
			if (this.TraderInfo_0 != null)
			{
				this.TraderInfo_0.OnTraderServicesUpdated += this.ServiceUpdateHandler;
			}
		}
	}

	// Token: 0x0600DABC RID: 55996
	public abstract void SetUp();

	// Token: 0x0600DABD RID: 55997 RVA: 0x00208BF1 File Offset: 0x00206DF1
	public virtual void ServiceUpdateHandler()
	{
	}

	// Token: 0x0600DABE RID: 55998 RVA: 0x00581384 File Offset: 0x0057F584
	public GClass3620 method_0(MongoID dialogId, MongoID? startingPoint = null)
	{
		GClass3665 template = this.Gclass3624_0.GetTemplate(dialogId);
		if (startingPoint != null)
		{
			MongoID mainVariable = template.MainVariable;
			int startVariableValue = template.GetStartVariableValue(startingPoint.Value);
			GClass3647.GClass3650 variableValue = new GClass3647.GClass3650(mainVariable, startVariableValue, GClass3666.ESaveStateType.Dialog);
			this.SetVariableValue(variableValue);
		}
		return new GClass3621(template, this);
	}

	// Token: 0x0600DABF RID: 55999 RVA: 0x005813D4 File Offset: 0x0057F5D4
	public virtual void SetCurrentDialog(GClass3620 dialog)
	{
		GClass3617.Class2614 @class = new GClass3617.Class2614();
		@class.dialog = dialog;
		@class.gclass3617_0 = this;
		if (this.CurrentDialog == @class.dialog)
		{
			return;
		}
		this.Dictionary_2.Clear();
		this.CompositeDisposableClass.Dispose();
		this.CurrentDialog = @class.dialog;
		if (@class.dialog != null)
		{
			if (@class.dialog.Id != this.Nullable_0)
			{
				this.method_1();
			}
			this.Nullable_0 = new MongoID?(@class.dialog.Id);
			@class.dialog.OnExecuteLine += this.OnExecuteLineHandler;
			this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
			this.CompositeDisposableClass.AddDisposable<GClass3620>(@class.dialog);
		}
		Action<GClass3620> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(@class.dialog);
	}

	// Token: 0x0600DAC0 RID: 56000 RVA: 0x00208BF3 File Offset: 0x00206DF3
	public void method_1()
	{
		this.Dictionary_1.Clear();
		this.String_0 = null;
		this.EtraderServiceType_0 = ETraderServiceType.None;
		this.String_0_1 = null;
		this.List_0.Clear();
	}

	// Token: 0x0600DAC1 RID: 56001 RVA: 0x00208C20 File Offset: 0x00206E20
	public virtual void OnExecuteLineHandler(GClass3625 line)
	{
	}

	// Token: 0x0600DAC2 RID: 56002 RVA: 0x005814D4 File Offset: 0x0057F6D4
	public void method_2(GClass3644 selectSubServiceAction)
	{
		ETraderServiceType serviceType = selectSubServiceAction.ServiceType;
		string subServiceId = selectSubServiceAction.SubServiceId;
		if (serviceType != ETraderServiceType.None && !subServiceId.IsNullOrEmpty())
		{
			this.EtraderServiceType_0 = serviceType;
			this.String_0_1 = subServiceId;
			return;
		}
		Debug.LogError("SelectSubServiceAction: serviceType == ETraderServiceType.None || subServiceId.IsNullOrEmpty()");
	}

	// Token: 0x0600DAC3 RID: 56003 RVA: 0x00208C22 File Offset: 0x00206E22
	public void method_3(GClass3640 selectQuestDialogAction)
	{
		this.String_0 = selectQuestDialogAction.QuestId;
	}

	// Token: 0x0600DAC4 RID: 56004 RVA: 0x00208C30 File Offset: 0x00206E30
	public void method_4(GClass3647 setVariableAction)
	{
		this.SetVariableValue(setVariableAction.Variable);
	}

	// Token: 0x0600DAC5 RID: 56005 RVA: 0x00581514 File Offset: 0x0057F714
	public virtual void SetVariableValue(GClass3647.GClass3650 saveData)
	{
		MongoID mongoID;
		int num;
		GClass3666.ESaveStateType esaveStateType;
		saveData.Deconstruct(out mongoID, out num, out esaveStateType);
		MongoID key = mongoID;
		int value = num;
		GClass3666.ESaveStateType esaveStateType2 = esaveStateType;
		this.Dictionary_1[key] = value;
		if (esaveStateType2 == GClass3666.ESaveStateType.Dialog)
		{
			return;
		}
		this.Dictionary_0_1[key] = value;
		if (esaveStateType2 == GClass3666.ESaveStateType.Session)
		{
			return;
		}
		this.Profile_0.ProfileVariables.SetVariableValue(saveData.VariableId, saveData.Value);
	}

	// Token: 0x0600DAC6 RID: 56006 RVA: 0x00581574 File Offset: 0x0057F774
	public int GetVariableValue(MongoID variableId)
	{
		int result;
		if (this.Dictionary_1.TryGetValue(variableId, out result))
		{
			return result;
		}
		int result2;
		if (this.Dictionary_0_1.TryGetValue(variableId, out result2))
		{
			return result2;
		}
		return this.Profile_0.ProfileVariables.GetVariableValue(variableId);
	}

	// Token: 0x0600DAC7 RID: 56007 RVA: 0x005815B8 File Offset: 0x0057F7B8
	public string GetSaveStatesInfo()
	{
		IEnumerable<string> values = this.Dictionary_1.Select(new Func<KeyValuePair<MongoID, int>, string>(GClass3617.Class2613.class2613_0.method_0));
		IEnumerable<string> values2 = this.Dictionary_0_1.Select(new Func<KeyValuePair<MongoID, int>, string>(GClass3617.Class2613.class2613_0.method_1));
		return "Local: \n" + string.Join(",\n", values) + "\nGlobal: \n" + string.Join(",\n", values2);
	}

	// Token: 0x0600DAC8 RID: 56008 RVA: 0x00208C3E File Offset: 0x00206E3E
	public virtual void Dispose()
	{
		this.CompositeDisposableClass_1.Dispose();
	}

	// Token: 0x170025B3 RID: 9651
	// (get) Token: 0x0600DAC9 RID: 56009 RVA: 0x00208C4B File Offset: 0x00206E4B
	public Profile Profile
	{
		get
		{
			return this.Profile_0;
		}
	}

	// Token: 0x170025B4 RID: 9652
	// (get) Token: 0x0600DACA RID: 56010 RVA: 0x00208C53 File Offset: 0x00206E53
	public Dictionary<MongoID, Profile.TraderInfo> TradersInfo
	{
		get
		{
			return this.Profile_0.TradersInfo;
		}
	}

	// Token: 0x170025B5 RID: 9653
	// (get) Token: 0x0600DACB RID: 56011 RVA: 0x00208C60 File Offset: 0x00206E60
	public IReadOnlyDictionary<MongoID, TaskConditionCounterClass> TaskConditionCounters
	{
		get
		{
			return this.Profile_0.TaskConditionCounters;
		}
	}

	// Token: 0x170025B6 RID: 9654
	// (get) Token: 0x0600DACC RID: 56012 RVA: 0x00208C6D File Offset: 0x00206E6D
	public List<QuestDataClass> QuestsData
	{
		get
		{
			return this.Profile_0.QuestsData;
		}
	}

	// Token: 0x170025B7 RID: 9655
	// (get) Token: 0x0600DACD RID: 56013 RVA: 0x00208C7A File Offset: 0x00206E7A
	public Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x0600DACE RID: 56014 RVA: 0x00581640 File Offset: 0x0057F840
	public int GetRandomValue(GClass3664 condition)
	{
		int num;
		if (this.Dictionary_2.TryGetValue(condition.VariableName, out num))
		{
			return num;
		}
		num = UnityEngine.Random.Range(0, (int)(condition.MaxValue + 1U));
		this.Dictionary_2[condition.VariableName] = num;
		return num;
	}

	// Token: 0x170025B8 RID: 9656
	// (get) Token: 0x0600DACF RID: 56015 RVA: 0x00208C82 File Offset: 0x00206E82
	public AbstractQuestControllerClass AbstractQuestControllerClass
	{
		get
		{
			return this.AbstractQuestControllerClass_1;
		}
	}

	// Token: 0x170025B9 RID: 9657
	// (get) Token: 0x0600DAD0 RID: 56016 RVA: 0x00208C8A File Offset: 0x00206E8A
	public InventoryController InventoryController
	{
		get
		{
			return this.InventoryController_0;
		}
	}

	// Token: 0x170025BA RID: 9658
	// (get) Token: 0x0600DAD1 RID: 56017 RVA: 0x00208C92 File Offset: 0x00206E92
	public Profile.TraderInfo Trader
	{
		get
		{
			return this.Trader;
		}
	}

	// Token: 0x170025BB RID: 9659
	// (get) Token: 0x0600DAD2 RID: 56018 RVA: 0x00208C9A File Offset: 0x00206E9A
	public ETraderServiceType SelectedServiceType
	{
		get
		{
			return this.EtraderServiceType_0;
		}
	}

	// Token: 0x170025BC RID: 9660
	// (get) Token: 0x0600DAD3 RID: 56019 RVA: 0x00208CA2 File Offset: 0x00206EA2
	public string SelectedSubServiceId
	{
		get
		{
			return this.String_0_1;
		}
	}

	// Token: 0x0600DAD4 RID: 56020
	public abstract void StartDialog(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null);

	// Token: 0x170025BD RID: 9661
	// (get) Token: 0x0600DAD5 RID: 56021 RVA: 0x00208CAA File Offset: 0x00206EAA
	public string SelectedQuestId
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600DAD6 RID: 56022 RVA: 0x00581688 File Offset: 0x0057F888
	public GStruct154<GClass3445> method_5(MongoID traderId, MongoID dialogId, MongoID lineId, MongoID? embeddedDialogId, bool queued)
	{
		GStruct155 gstruct = this.method_7(traderId, dialogId);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3445(this, traderId, dialogId, lineId, embeddedDialogId, queued);
	}

	// Token: 0x0600DAD7 RID: 56023 RVA: 0x005816C8 File Offset: 0x0057F8C8
	public GStruct154<GClass3445> GetDialogProgressResult(GClass1978 descriptor)
	{
		return this.method_5(descriptor.TraderId, descriptor.DialogId, descriptor.LineId, null, false);
	}

	// Token: 0x0600DAD8 RID: 56024 RVA: 0x005816F8 File Offset: 0x0057F8F8
	public GStruct154<GClass3445> method_6(GClass3625 line, MongoID traderId, MongoID dialogId)
	{
		MongoID? embeddedDialogId = null;
		bool flag = true;
		foreach (GClass3629 gclass in line.Actions)
		{
			GClass3641 gclass2 = gclass as GClass3641;
			if (gclass2 != null)
			{
				embeddedDialogId = new MongoID?(gclass2.TargetDialogId);
			}
			flag &= gclass.Queued;
		}
		return this.method_5(traderId, dialogId, line.Template.Id, embeddedDialogId, flag);
	}

	// Token: 0x0600DAD9 RID: 56025 RVA: 0x00581780 File Offset: 0x0057F980
	public GStruct155 SetDialogProgress(MongoID traderId, MongoID dialogId, MongoID? lineId)
	{
		GClass3617.Class2615 @class = new GClass3617.Class2615();
		@class.lineId = lineId;
		GClass3620 currentDialog = this.CurrentDialog;
		bool flag = currentDialog != null && currentDialog.Lines.Any(new Func<GClass3625, bool>(@class.method_0));
		GClass3620 currentDialog2 = this.CurrentDialog;
		if (currentDialog2 != null && !(currentDialog2.Id != dialogId))
		{
			Profile.TraderInfo trader = this.Trader;
			if (!(((trader != null) ? trader.Id : null) != traderId.ToString()) && flag)
			{
				goto IL_A4;
			}
		}
		GStruct155 result = this.method_8(traderId, dialogId);
		if (result.Failed)
		{
			return result.Error;
		}
		if (@class.lineId == null)
		{
			return result;
		}
		IL_A4:
		if (@class.lineId == null)
		{
			return new GClass1522("Dialog line id can't be null right now");
		}
		if (this.CurrentDialog == null)
		{
			return new GClass1522("Current dialog can't be null right now");
		}
		GClass3625 gclass = this.CurrentDialog.Lines.FirstOrDefault(new Func<GClass3625, bool>(@class.method_1));
		if (gclass == null)
		{
			return new GClass1522(string.Format("Dialog line {0} not found in dialog {1}", @class.lineId, dialogId));
		}
		if (!gclass.IsActiveAndInteractive)
		{
			return new GClass1522(string.Format("Dialog line {0} is not active or interactive", @class.lineId));
		}
		bool flag2 = false;
		MongoID dialogId2 = this.CurrentDialog.Id;
		MongoID? startingPoint = null;
		this.List_0.Clear();
		foreach (GClass3629 gclass2 in gclass.Actions.EmptyIfNull<GClass3629>())
		{
			GClass3645 gclass3 = gclass2 as GClass3645;
			if (gclass3 != null)
			{
				dialogId2 = gclass3.DialogId;
				startingPoint = gclass3.SplitterId;
			}
			bool flag3;
			this.ExecuteDialogAction(gclass2, out flag3);
			this.List_0.Add(gclass2);
			flag2 = (flag2 || flag3);
		}
		if (!flag2)
		{
			GClass3620 currentDialog3 = this.method_0(dialogId2, startingPoint);
			this.SetCurrentDialog(currentDialog3);
		}
		return default(GStruct155);
	}

	// Token: 0x0600DADA RID: 56026 RVA: 0x00581998 File Offset: 0x0057FB98
	public GStruct155 method_7(MongoID traderId, MongoID dialogId)
	{
		GClass3665 template = this.Gclass3624_0.GetTemplate(dialogId);
		if (!template.HasTraderId(traderId))
		{
			return new GClass1522(string.Format("Trader {0} not found in dialog {1}", traderId, dialogId));
		}
		GClass3620 currentDialog = this.CurrentDialog;
		if ((currentDialog == null || currentDialog.Id != dialogId) && !template.CanBeFirstDialog)
		{
			string format = "Current dialog {0} does not match expected {1}";
			GClass3620 currentDialog2 = this.CurrentDialog;
			return new GClass1522(string.Format(format, (currentDialog2 != null) ? new MongoID?(currentDialog2.Id) : null, dialogId));
		}
		return default(GStruct155);
	}

	// Token: 0x0600DADB RID: 56027 RVA: 0x00581A48 File Offset: 0x0057FC48
	public GStruct155 method_8(MongoID traderId, MongoID dialogId)
	{
		GStruct155 gstruct = this.method_7(traderId, dialogId);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		Profile.TraderInfo trader = this.Trader;
		if (((trader != null) ? trader.Id : null) != traderId.ToString())
		{
			this.Trader = this.Profile_0.TradersInfo[traderId];
		}
		this.method_1();
		GClass3620 currentDialog = this.method_0(dialogId, null);
		this.SetCurrentDialog(currentDialog);
		GClass3620 currentDialog2 = this.CurrentDialog;
		if (currentDialog2 != null && currentDialog2.DialogSide == EDialogSide.Npc)
		{
			this.LastNpcLine = this.CurrentDialog.Lines.FirstOrDefault<GClass3625>();
			GClass3625 lastNpcLine = this.LastNpcLine;
			if (lastNpcLine != null)
			{
				lastNpcLine.Execute();
			}
		}
		return default(GStruct155);
	}

	// Token: 0x0600DADC RID: 56028 RVA: 0x00581B18 File Offset: 0x0057FD18
	public virtual void ExecuteDialogAction(GClass3629 dialogAction, out bool isQuit)
	{
		isQuit = false;
		if (!(dialogAction is GClass3645))
		{
			if (dialogAction is GClass3643 || dialogAction is GClass3646 || dialogAction is GClass3642)
			{
				isQuit = true;
				return;
			}
			GClass3647 gclass = dialogAction as GClass3647;
			if (gclass != null)
			{
				this.method_4(gclass);
				return;
			}
			GClass3640 gclass2 = dialogAction as GClass3640;
			if (gclass2 != null)
			{
				this.method_3(gclass2);
				return;
			}
			GClass3644 gclass3 = dialogAction as GClass3644;
			if (gclass3 == null)
			{
				return;
			}
			this.method_2(gclass3);
		}
	}

	// Token: 0x0600DADD RID: 56029 RVA: 0x00581B84 File Offset: 0x0057FD84
	public void method_9()
	{
		List<GClass3629> list = new List<GClass3629>(this.List_0);
		this.List_0.Clear();
		foreach (GClass3629 dialogAction in list)
		{
			this.method_10(dialogAction);
		}
	}

	// Token: 0x0600DADE RID: 56030 RVA: 0x00208CB2 File Offset: 0x00206EB2
	public void method_10(GClass3629 dialogAction)
	{
		Action<GClass3629> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(dialogAction);
	}

	// Token: 0x0600DADF RID: 56031 RVA: 0x00208CC5 File Offset: 0x00206EC5
	public void method_11()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0400A74C RID: 42828
	[CompilerGenerated]
	private Action<GClass3620> action_0;

	// Token: 0x0400A74D RID: 42829
	[CompilerGenerated]
	private Action<GClass3629> action_1;

	// Token: 0x0400A74E RID: 42830
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400A74F RID: 42831
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400A750 RID: 42832
	[NonSerialized]
	public AbstractQuestControllerClass AbstractQuestControllerClass_1;

	// Token: 0x0400A751 RID: 42833
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A752 RID: 42834
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_0_1 = new Dictionary<MongoID, int>();

	// Token: 0x0400A753 RID: 42835
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_1 = new Dictionary<MongoID, int>();

	// Token: 0x0400A754 RID: 42836
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400A755 RID: 42837
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass_1 = new CompositeDisposableClass();

	// Token: 0x0400A756 RID: 42838
	[NonSerialized]
	public MongoID? Nullable_0;

	// Token: 0x0400A757 RID: 42839
	[NonSerialized]
	public Profile.TraderInfo TraderInfo_0;

	// Token: 0x0400A758 RID: 42840
	public GClass3667 History = new GClass3667(100);

	// Token: 0x0400A759 RID: 42841
	[NonSerialized]
	public GClass3624 Gclass3624_0;

	// Token: 0x0400A75A RID: 42842
	[CompilerGenerated]
	[NonSerialized]
	public GClass3620 Gclass3620_0;

	// Token: 0x0400A75B RID: 42843
	[CompilerGenerated]
	[NonSerialized]
	public GClass3625 Gclass3625_0;

	// Token: 0x0400A75C RID: 42844
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_2 = new Dictionary<MongoID, int>();

	// Token: 0x0400A75D RID: 42845
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0 = ETraderServiceType.None;

	// Token: 0x0400A75E RID: 42846
	[NonSerialized]
	public string String_0_1;

	// Token: 0x0400A75F RID: 42847
	[NonSerialized]
	public List<GClass3629> List_0 = new List<GClass3629>();

	// Token: 0x0400A760 RID: 42848
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x020032F1 RID: 13041
	[CompilerGenerated]
	[Serializable]
	public class Class2613
	{
		// Token: 0x06014672 RID: 83570 RVA: 0x00255B83 File Offset: 0x00253D83
		public string method_0(KeyValuePair<MongoID, int> x)
		{
			return string.Format("{0}: {1}", x.Key, x.Value);
		}

		// Token: 0x06014673 RID: 83571 RVA: 0x00255BA7 File Offset: 0x00253DA7
		public string method_1(KeyValuePair<MongoID, int> x)
		{
			return string.Format("{0}: {1}", x.Key, x.Value);
		}

		// Token: 0x040110BF RID: 69823
		public static readonly GClass3617.Class2613 class2613_0 = new GClass3617.Class2613();

		// Token: 0x040110C0 RID: 69824
		public static Func<KeyValuePair<MongoID, int>, string> func_0;

		// Token: 0x040110C1 RID: 69825
		public static Func<KeyValuePair<MongoID, int>, string> func_1;
	}

	// Token: 0x020032F2 RID: 13042
	[CompilerGenerated]
	public class Class2614
	{
		// Token: 0x06014675 RID: 83573 RVA: 0x00255BD3 File Offset: 0x00253DD3
		public void method_0()
		{
			this.dialog.OnExecuteLine -= this.gclass3617_0.OnExecuteLineHandler;
		}

		// Token: 0x040110C2 RID: 69826
		public GClass3620 dialog;

		// Token: 0x040110C3 RID: 69827
		public GClass3617 gclass3617_0;
	}

	// Token: 0x020032F3 RID: 13043
	[CompilerGenerated]
	public class Class2615
	{
		// Token: 0x06014677 RID: 83575 RVA: 0x006EBE20 File Offset: 0x006EA020
		public bool method_0(GClass3625 line)
		{
			return line.Template.Id == this.lineId;
		}

		// Token: 0x06014678 RID: 83576 RVA: 0x006EBE58 File Offset: 0x006EA058
		public bool method_1(GClass3625 line)
		{
			return line.Template.Id == this.lineId;
		}

		// Token: 0x040110C4 RID: 69828
		public MongoID? lineId;
	}
}
