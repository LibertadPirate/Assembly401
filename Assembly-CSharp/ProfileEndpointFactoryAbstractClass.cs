using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT;
using EFT.Customization;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Trading;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001255 RID: 4693
public abstract class ProfileEndpointFactoryAbstractClass : Class304, IBackEndSession, GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221
{
	// Token: 0x14000230 RID: 560
	// (add) Token: 0x060093D3 RID: 37843 RVA: 0x004B8ABC File Offset: 0x004B6CBC
	// (remove) Token: 0x060093D4 RID: 37844 RVA: 0x004B8AF4 File Offset: 0x004B6CF4
	public event Action<int, string> InventoryErrorHappened
	{
		[CompilerGenerated]
		add
		{
			Action<int, string> action = this.action_0;
			Action<int, string> action2;
			do
			{
				action2 = action;
				Action<int, string> value2 = (Action<int, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, string> action = this.action_0;
			Action<int, string> action2;
			do
			{
				action2 = action;
				Action<int, string> value2 = (Action<int, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, string>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000231 RID: 561
	// (add) Token: 0x060093D5 RID: 37845 RVA: 0x004B8B2C File Offset: 0x004B6D2C
	// (remove) Token: 0x060093D6 RID: 37846 RVA: 0x004B8B64 File Offset: 0x004B6D64
	public event Action<IInventoryWarning> InventoryWarningHappened
	{
		[CompilerGenerated]
		add
		{
			Action<IInventoryWarning> action = this.action_1;
			Action<IInventoryWarning> action2;
			do
			{
				action2 = action;
				Action<IInventoryWarning> value2 = (Action<IInventoryWarning>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IInventoryWarning>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IInventoryWarning> action = this.action_1;
			Action<IInventoryWarning> action2;
			do
			{
				action2 = action;
				Action<IInventoryWarning> value2 = (Action<IInventoryWarning>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IInventoryWarning>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000232 RID: 562
	// (add) Token: 0x060093D7 RID: 37847 RVA: 0x004B8B9C File Offset: 0x004B6D9C
	// (remove) Token: 0x060093D8 RID: 37848 RVA: 0x004B8BD4 File Offset: 0x004B6DD4
	public event Action Event_0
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

	// Token: 0x17001647 RID: 5703
	// (get) Token: 0x060093D9 RID: 37849 RVA: 0x001DB0EB File Offset: 0x001D92EB
	// (set) Token: 0x060093DA RID: 37850 RVA: 0x001DB0F3 File Offset: 0x001D92F3
	public Action<string> ExamineRequestFailed { get; set; }

	// Token: 0x17001648 RID: 5704
	// (get) Token: 0x060093DB RID: 37851 RVA: 0x001DB0FC File Offset: 0x001D92FC
	// (set) Token: 0x060093DC RID: 37852 RVA: 0x001DB104 File Offset: 0x001D9304
	public bool IsFlushing { get; set; }

	// Token: 0x17001649 RID: 5705
	// (get) Token: 0x060093DD RID: 37853 RVA: 0x001DB10D File Offset: 0x001D930D
	// (set) Token: 0x060093DE RID: 37854 RVA: 0x001DB115 File Offset: 0x001D9315
	public EOperationQueueStatus QueueStatus { get; set; }

	// Token: 0x060093DF RID: 37855 RVA: 0x001DB11E File Offset: 0x001D931E
	public void ClearProfileUpdaters()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x060093E0 RID: 37856 RVA: 0x001DB12B File Offset: 0x001D932B
	public void RegisterProfileUpdater(string profileId, GInterface219 profileUpdater)
	{
		this.Dictionary_0[profileId] = profileUpdater;
	}

	// Token: 0x060093E1 RID: 37857 RVA: 0x001DB13A File Offset: 0x001D933A
	public void RegisterCaptchaHandler(GInterface220 captchaHandler)
	{
		this.Ginterface220_0 = captchaHandler;
	}

	// Token: 0x060093E2 RID: 37858 RVA: 0x001DB143 File Offset: 0x001D9343
	public Task<Result<ECaptchaResult>> RequestCaptcha()
	{
		if (this.Ginterface220_0 != null)
		{
			return this.Ginterface220_0.RequestCaptcha();
		}
		this.Class386_0.LogError("Captcha handler has not been registered.", Array.Empty<object>());
		return Task.FromResult<Result<ECaptchaResult>>(ECaptchaResult.Closed);
	}

	// Token: 0x060093E3 RID: 37859 RVA: 0x004B8C0C File Offset: 0x004B6E0C
	public void SendOperationRightNow(object operation, Callback callback)
	{
		this.Class397_0.LogDebug("Adding immediate operation: {0}, hash: {1}", new object[]
		{
			operation,
			operation.GetHashCode()
		});
		this.Queue_0.Enqueue(new ProfileEndpointFactoryAbstractClass.Class1549
		{
			Operation = operation,
			Callback = callback
		});
		this.method_12();
	}

	// Token: 0x060093E4 RID: 37860 RVA: 0x004B8C68 File Offset: 0x004B6E68
	public void method_12()
	{
		ProfileEndpointFactoryAbstractClass.Class1568 @class = new ProfileEndpointFactoryAbstractClass.Class1568();
		@class.ProfileEndpointFactoryAbstractClass = this;
		if (this.QueueStatus == EOperationQueueStatus.AwaitingResponse)
		{
			return;
		}
		this.Class397_0.LogDebug("Reading queue. Incoming operations: {0}, waiting operation: {1}", new object[]
		{
			this.Queue_0.Count,
			this.Class1547_0
		});
		if (this.Queue_0.Count <= 0)
		{
			return;
		}
		ProfileEndpointFactoryAbstractClass.Class1547 class2 = this.Queue_0.Dequeue();
		@class.queuedOperation = (class2 as ProfileEndpointFactoryAbstractClass.Class1548);
		if (@class.queuedOperation != null)
		{
			this.Class397_0.LogDebug("Executing queued operation {0}", new object[]
			{
				@class.queuedOperation
			});
			@class.queuedOperation.Execute(new Callback(@class.method_0));
			return;
		}
		this.Class397_0.LogDebug("Setting waiting operation: {0}", new object[]
		{
			class2
		});
		this.Class1547_0 = class2;
		this.List_0.Add(class2.Operation);
		this.Class397_0.LogDebug("Added {0} to unsent command, new count: {1}", new object[]
		{
			class2,
			this.List_0.Count
		});
		this.TrySendCommands();
		this.method_12();
	}

	// Token: 0x060093E5 RID: 37861 RVA: 0x004B8D94 File Offset: 0x004B6F94
	public Task<IResult> FlushOperationQueue()
	{
		ProfileEndpointFactoryAbstractClass.Struct481 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct481>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060093E6 RID: 37862 RVA: 0x001DB179 File Offset: 0x001D9379
	public void method_13(object operation, Callback callback)
	{
		this.SendOperationQueued(operation, new Action<Callback>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_0), callback);
	}

	// Token: 0x060093E7 RID: 37863 RVA: 0x004B8DD8 File Offset: 0x004B6FD8
	public void SendOperationQueued(object operation, Action<Callback> execute, Callback callback)
	{
		this.Class397_0.LogDebug("Adding queued operation: {0}", new object[]
		{
			operation
		});
		this.Queue_0.Enqueue(new ProfileEndpointFactoryAbstractClass.Class1548
		{
			Operation = operation,
			Callback = callback,
			Execute = execute
		});
		this.method_12();
	}

	// Token: 0x060093E8 RID: 37864 RVA: 0x001DB1A2 File Offset: 0x001D93A2
	public void method_14()
	{
		this.Queue_0.Clear();
		this.List_0.Clear();
		this.QueueStatus = EOperationQueueStatus.Idle;
	}

	// Token: 0x060093E9 RID: 37865 RVA: 0x004B8E2C File Offset: 0x004B702C
	public void method_15(Result<ProfileEndpointFactoryAbstractClass.QueueData> queueResult = default(Result<ProfileEndpointFactoryAbstractClass.QueueData>))
	{
		if (this.TaskCompletionSource_0 != null)
		{
			if (queueResult.Failed)
			{
				this.TaskCompletionSource_0.TrySetException(new Exception(queueResult.Error));
			}
			else if (!this.IsFlushing)
			{
				this.TaskCompletionSource_0.TrySetResult(true);
			}
		}
		this.QueueStatusChanged.Invoke();
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060093EA RID: 37866 RVA: 0x004B8E9C File Offset: 0x004B709C
	public void TrySendCommands()
	{
		if (this.QueueStatus == EOperationQueueStatus.Idle && (this.Class1547_0 != null || this.List_0.Count >= 50 || Time.realtimeSinceStartup - this.Float_0 >= 60f || this.IsFlushing))
		{
			this.method_16();
			return;
		}
		if (this.QueueStatus != EOperationQueueStatus.AwaitingResponse && this.IsFlushing)
		{
			this.IsFlushing = false;
			this.method_15(default(Result<ProfileEndpointFactoryAbstractClass.QueueData>));
		}
	}

	// Token: 0x060093EB RID: 37867 RVA: 0x004B8F14 File Offset: 0x004B7114
	public void method_16()
	{
		ProfileEndpointFactoryAbstractClass.Class1570 @class = new ProfileEndpointFactoryAbstractClass.Class1570();
		@class.ProfileEndpointFactoryAbstractClass = this;
		this.Class397_0.LogDebug("Sending commands. QueueStatus: {0}, waiting operation: {1}, unsent commands: {2}, time passed: {3}", new object[]
		{
			this.QueueStatus,
			this.Class1547_0,
			this.List_0.Count,
			Time.realtimeSinceStartup - this.Float_0
		});
		this.Float_0 = Time.realtimeSinceStartup;
		if (this.List_0.Count == 0)
		{
			this.IsFlushing = false;
			this.method_15(default(Result<ProfileEndpointFactoryAbstractClass.QueueData>));
			return;
		}
		this.QueueStatus = EOperationQueueStatus.AwaitingResponse;
		this.method_15(default(Result<ProfileEndpointFactoryAbstractClass.QueueData>));
		@class.commandsToSend = this.List_0.ToArray();
		this.List_0.Clear();
		this.Class397_0.LogDebug("Cleared unsent commands", Array.Empty<object>());
		LegacyParamsStruct request = new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/items/moving",
			Params = new Class6<object[], int, int>(@class.commandsToSend, 13, 16),
			Retries = LegacyParamsStruct.NoRetries
		};
		this.Class397_0.LogDebug("Sending {0} commands", new object[]
		{
			@class.commandsToSend.Length
		});
		base.method_5<ProfileEndpointFactoryAbstractClass.QueueData>(request, new Callback<ProfileEndpointFactoryAbstractClass.QueueData>(@class.method_0));
	}

	// Token: 0x060093EC RID: 37868 RVA: 0x004B907C File Offset: 0x004B727C
	public void method_17(object[] commandsToSend, Result<ProfileEndpointFactoryAbstractClass.QueueData> result)
	{
		ProfileEndpointFactoryAbstractClass.Class1571 @class = new ProfileEndpointFactoryAbstractClass.Class1571();
		@class.commandsToSend = commandsToSend;
		this.Class397_0.LogDebug("Result from sending {0} commands. Error: {1}. Waiting operation: {2}", new object[]
		{
			@class.commandsToSend.Length,
			result.Error,
			this.Class1547_0
		});
		this.method_18(result);
		if (this.Class1547_0 != null)
		{
			ProfileEndpointFactoryAbstractClass.Class1547 class1547_ = this.Class1547_0;
			this.Class1547_0 = null;
			ProfileEndpointFactoryAbstractClass.Class1549 class2 = class1547_ as ProfileEndpointFactoryAbstractClass.Class1549;
			if (class2 != null)
			{
				ProfileEndpointFactoryAbstractClass.InventoryWarning inventoryWarning = null;
				if (result.Succeed && !result.Value.InventoryWarnings.IsNullOrEmpty<ProfileEndpointFactoryAbstractClass.InventoryWarning>())
				{
					ProfileEndpointFactoryAbstractClass.InventoryWarning inventoryWarning2 = result.Value.InventoryWarnings.FirstOrDefault(new Func<ProfileEndpointFactoryAbstractClass.InventoryWarning, bool>(@class.method_0));
					if (inventoryWarning2 != null)
					{
						inventoryWarning = inventoryWarning2;
					}
				}
				EBackendErrorCode ebackendErrorCode;
				if (GClass1810.TryParse((inventoryWarning != null) ? inventoryWarning.ErrorCode : null, out ebackendErrorCode) && ebackendErrorCode == EBackendErrorCode.NeedCaptcha)
				{
					if (this.Ginterface220_0 != null)
					{
						this.Ginterface220_0.RequestCaptcha(class2.Operation, class2.Callback);
					}
					else
					{
						class2.Callback.Invoke(result);
						this.Class386_0.LogError("Captcha handler has not been registered.", Array.Empty<object>());
					}
				}
				else if (inventoryWarning == null)
				{
					class2.Callback.Invoke(result);
				}
				else
				{
					class2.Callback(inventoryWarning.ToResult());
				}
			}
			else
			{
				this.Class397_0.LogError("{0} supposed to be derived from {1}, actual type: {2}", new object[]
				{
					"operation",
					typeof(ProfileEndpointFactoryAbstractClass.Class1549),
					class1547_.GetType()
				});
			}
		}
		if (result.Succeed)
		{
			ProfileEndpointFactoryAbstractClass.InventoryWarning[] inventoryWarnings = result.Value.InventoryWarnings;
			if (!inventoryWarnings.IsNullOrEmpty<ProfileEndpointFactoryAbstractClass.InventoryWarning>())
			{
				this.Class397_0.LogDebug("Bad request happened: {0}", new object[]
				{
					inventoryWarnings.Length
				});
				ProfileEndpointFactoryAbstractClass.InventoryWarning[] array = inventoryWarnings;
				int i = 0;
				while (i < array.Length)
				{
					ProfileEndpointFactoryAbstractClass.InventoryWarning inventoryWarning3 = array[i];
					EBackendErrorCode ebackendErrorCode2;
					if (!GClass1810.TryParse(inventoryWarning3.ErrorCode, out ebackendErrorCode2))
					{
						goto IL_21C;
					}
					if (ebackendErrorCode2 != EBackendErrorCode.NeedCaptcha)
					{
						if (ebackendErrorCode2 != EBackendErrorCode.ExaminationFailed)
						{
							goto IL_21C;
						}
						ExamineOperationClass.ExamineCommand examineCommand = @class.commandsToSend[inventoryWarning3.RequestIndex] as ExamineOperationClass.ExamineCommand;
						if (examineCommand == null)
						{
							goto IL_21C;
						}
						Action<string> examineRequestFailed = this.ExamineRequestFailed;
						if (examineRequestFailed == null)
						{
							goto IL_21C;
						}
						examineRequestFailed(examineCommand.ItemTemplate);
						goto IL_21C;
					}
					IL_22F:
					i++;
					continue;
					IL_21C:
					Action<IInventoryWarning> action = this.action_1;
					if (action == null)
					{
						goto IL_22F;
					}
					action(inventoryWarning3);
					goto IL_22F;
				}
			}
			this.QueueStatus = EOperationQueueStatus.Idle;
			this.method_15(result);
			this.method_12();
			this.TrySendCommands();
			return;
		}
		this.QueueStatus = EOperationQueueStatus.Error;
		this.IsFlushing = false;
		this.Class397_0.LogDebug("Error: Inventory queue failed on the following commands", Array.Empty<object>());
		this.Class397_0.LogError("{0}:\n{1}", new object[]
		{
			"Error: Inventory queue failed on the following commands",
			@class.commandsToSend.ToPrettyJson(Array.Empty<JsonConverter>())
		});
		this.method_15(result);
		this.method_14();
		Action<int, string> action2 = this.action_0;
		if (action2 == null)
		{
			return;
		}
		action2(result.ErrorCode, result.Error);
	}

	// Token: 0x060093ED RID: 37869 RVA: 0x004B9360 File Offset: 0x004B7560
	public void method_18(Result<ProfileEndpointFactoryAbstractClass.QueueData> queueResult)
	{
		if (queueResult.Failed)
		{
			return;
		}
		ProfileEndpointFactoryAbstractClass.QueueData value = queueResult.Value;
		if (value == null)
		{
			return;
		}
		foreach (KeyValuePair<string, ProfileChangesPocoClass> keyValuePair in value.ProfileChanges)
		{
			string text;
			ProfileChangesPocoClass profileChangesPocoClass;
			keyValuePair.Deconstruct(out text, out profileChangesPocoClass);
			string key = text;
			ProfileChangesPocoClass changes = profileChangesPocoClass;
			GInterface219 ginterface;
			if (this.Dictionary_0.TryGetValue(key, out ginterface))
			{
				ginterface.UpdateProfile(changes);
			}
		}
	}

	// Token: 0x14000233 RID: 563
	// (add) Token: 0x060093EE RID: 37870 RVA: 0x004B93F0 File Offset: 0x004B75F0
	// (remove) Token: 0x060093EF RID: 37871 RVA: 0x004B9428 File Offset: 0x004B7628
	public event Action<EBackendErrorCode, string> OnSessionError
	{
		[CompilerGenerated]
		add
		{
			Action<EBackendErrorCode, string> action = this.action_4;
			Action<EBackendErrorCode, string> action2;
			do
			{
				action2 = action;
				Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBackendErrorCode, string> action = this.action_4;
			Action<EBackendErrorCode, string> action2;
			do
			{
				action2 = action;
				Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700164A RID: 5706
	// (get) Token: 0x060093F0 RID: 37872 RVA: 0x001DB1C1 File Offset: 0x001D93C1
	public ESessionMode SessionMode { get; }

	// Token: 0x1700164B RID: 5707
	// (get) Token: 0x060093F1 RID: 37873 RVA: 0x001DB1C9 File Offset: 0x001D93C9
	public BindableEvent QueueStatusChanged { get; } = new BindableEvent();

	// Token: 0x1700164C RID: 5708
	// (get) Token: 0x060093F2 RID: 37874 RVA: 0x001DB1D1 File Offset: 0x001D93D1
	// (set) Token: 0x060093F3 RID: 37875 RVA: 0x001DB1D9 File Offset: 0x001D93D9
	public Profile[] AllProfiles { get; set; }

	// Token: 0x1700164D RID: 5709
	// (get) Token: 0x060093F4 RID: 37876 RVA: 0x001DB1E2 File Offset: 0x001D93E2
	// (set) Token: 0x060093F5 RID: 37877 RVA: 0x001DB1EA File Offset: 0x001D93EA
	public Profile Profile
	{
		get
		{
			return this.Profile_1;
		}
		set
		{
			this.Profile_1 = value;
			this.InsuranceCompany = new InsuranceCompanyClass(this, this.Profile_1);
		}
	}

	// Token: 0x1700164E RID: 5710
	// (get) Token: 0x060093F6 RID: 37878 RVA: 0x001DB205 File Offset: 0x001D9405
	// (set) Token: 0x060093F7 RID: 37879 RVA: 0x001DB20D File Offset: 0x001D940D
	public SessionCountersClass OverallAccountStats { get; set; }

	// Token: 0x1700164F RID: 5711
	// (get) Token: 0x060093F8 RID: 37880 RVA: 0x001DB216 File Offset: 0x001D9416
	// (set) Token: 0x060093F9 RID: 37881 RVA: 0x001DB21E File Offset: 0x001D941E
	public ProfileStatusClass[] AllProfileStatus { get; set; }

	// Token: 0x17001650 RID: 5712
	// (get) Token: 0x060093FA RID: 37882 RVA: 0x004B9460 File Offset: 0x004B7660
	public ProfileStatusClass ActivePetStatus
	{
		get
		{
			ProfileEndpointFactoryAbstractClass.Class1572 @class = new ProfileEndpointFactoryAbstractClass.Class1572();
			@class.profile = this.ProfileOfPet;
			if (@class.profile != null && this.AllProfileStatus != null)
			{
				return this.AllProfileStatus.SingleOrDefault(new Func<ProfileStatusClass, bool>(@class.method_0));
			}
			return null;
		}
	}

	// Token: 0x17001651 RID: 5713
	// (get) Token: 0x060093FB RID: 37883 RVA: 0x001DB227 File Offset: 0x001D9427
	// (set) Token: 0x060093FC RID: 37884 RVA: 0x001DB22F File Offset: 0x001D942F
	public BackendConfigClass BackEndConfig { get; set; }

	// Token: 0x17001652 RID: 5714
	// (get) Token: 0x060093FD RID: 37885 RVA: 0x001DB238 File Offset: 0x001D9438
	public SocialNetworkClass SocialNetwork { get; }

	// Token: 0x17001653 RID: 5715
	// (get) Token: 0x060093FE RID: 37886 RVA: 0x001DB240 File Offset: 0x001D9440
	// (set) Token: 0x060093FF RID: 37887 RVA: 0x001DB248 File Offset: 0x001D9448
	public ChatServerClass[] ChatServers { get; set; }

	// Token: 0x17001654 RID: 5716
	// (get) Token: 0x06009400 RID: 37888 RVA: 0x001DB251 File Offset: 0x001D9451
	// (set) Token: 0x06009401 RID: 37889 RVA: 0x001DB259 File Offset: 0x001D9459
	public GameServerClass[] GameServers { get; set; }

	// Token: 0x17001655 RID: 5717
	// (get) Token: 0x06009402 RID: 37890 RVA: 0x001DB262 File Offset: 0x001D9462
	// (set) Token: 0x06009403 RID: 37891 RVA: 0x001DB26A File Offset: 0x001D946A
	public bool LimitedServersAvailability { get; set; }

	// Token: 0x17001656 RID: 5718
	// (get) Token: 0x06009404 RID: 37892 RVA: 0x001DB273 File Offset: 0x001D9473
	// (set) Token: 0x06009405 RID: 37893 RVA: 0x001DB27B File Offset: 0x001D947B
	public LastPlayerStateClass LastPlayerState { get; set; }

	// Token: 0x17001657 RID: 5719
	// (get) Token: 0x06009406 RID: 37894 RVA: 0x001DB284 File Offset: 0x001D9484
	// (set) Token: 0x06009407 RID: 37895 RVA: 0x001DB28C File Offset: 0x001D948C
	public long TotalInGameTime { get; set; }

	// Token: 0x17001658 RID: 5720
	// (get) Token: 0x06009408 RID: 37896 RVA: 0x001DB295 File Offset: 0x001D9495
	// (set) Token: 0x06009409 RID: 37897 RVA: 0x001DB29D File Offset: 0x001D949D
	public bool ReportAvailable { get; set; }

	// Token: 0x17001659 RID: 5721
	// (get) Token: 0x0600940A RID: 37898 RVA: 0x001DB2A6 File Offset: 0x001D94A6
	// (set) Token: 0x0600940B RID: 37899 RVA: 0x001DB2AE File Offset: 0x001D94AE
	public Dictionary<EGame, bool> PurchasedGames { get; set; }

	// Token: 0x1700165A RID: 5722
	// (get) Token: 0x0600940C RID: 37900 RVA: 0x001DB2B7 File Offset: 0x001D94B7
	// (set) Token: 0x0600940D RID: 37901 RVA: 0x001DB2BF File Offset: 0x001D94BF
	public bool IsGameSynced { get; set; }

	// Token: 0x1700165B RID: 5723
	// (get) Token: 0x0600940E RID: 37902 RVA: 0x001DB2C8 File Offset: 0x001D94C8
	public IEnumerable<TraderClass> Traders
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x1700165C RID: 5724
	// (get) Token: 0x0600940F RID: 37903 RVA: 0x001DB2D0 File Offset: 0x001D94D0
	public IEnumerable<TraderClass> DisplayableTraders
	{
		get
		{
			return this.Traders.Where(new Func<TraderClass, bool>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_1));
		}
	}

	// Token: 0x1700165D RID: 5725
	// (get) Token: 0x06009410 RID: 37904 RVA: 0x001DB2FC File Offset: 0x001D94FC
	public IEnumerable<TraderClass> Insurers
	{
		get
		{
			return this.Traders.Where(new Func<TraderClass, bool>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_2));
		}
	}

	// Token: 0x1700165E RID: 5726
	// (get) Token: 0x06009411 RID: 37905 RVA: 0x001DB328 File Offset: 0x001D9528
	public IEnumerable<TraderClass> Repairers
	{
		get
		{
			return this.Traders.Where(new Func<TraderClass, bool>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_3));
		}
	}

	// Token: 0x1700165F RID: 5727
	// (get) Token: 0x06009412 RID: 37906 RVA: 0x001DB354 File Offset: 0x001D9554
	// (set) Token: 0x06009413 RID: 37907 RVA: 0x001DB35C File Offset: 0x001D955C
	public InsuranceCompanyClass InsuranceCompany { get; set; }

	// Token: 0x17001660 RID: 5728
	// (get) Token: 0x06009414 RID: 37908 RVA: 0x001DB365 File Offset: 0x001D9565
	public TraderClass Medic
	{
		get
		{
			return this.Traders.FirstOrDefault(new Func<TraderClass, bool>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_4));
		}
	}

	// Token: 0x17001661 RID: 5729
	// (get) Token: 0x06009415 RID: 37909 RVA: 0x001DB391 File Offset: 0x001D9591
	public ProfileStatusClass ActiveProfileStatus
	{
		get
		{
			if (this.AllProfileStatus != null && this.Profile != null)
			{
				return this.AllProfileStatus.SingleOrDefault(new Func<ProfileStatusClass, bool>(this.method_33));
			}
			return null;
		}
	}

	// Token: 0x17001662 RID: 5730
	// (get) Token: 0x06009416 RID: 37910 RVA: 0x001DB3BC File Offset: 0x001D95BC
	public Profile ProfileOfPet
	{
		get
		{
			if (this.Profile != null && this.AllProfiles != null)
			{
				return this.AllProfiles.SingleOrDefault(new Func<Profile, bool>(this.method_34));
			}
			return null;
		}
	}

	// Token: 0x06009417 RID: 37911 RVA: 0x004B94A8 File Offset: 0x004B76A8
	public ProfileEndpointFactoryAbstractClass(DataHandlerClass httpTransport, Class321 wsTransport, LoginResponseClass loginData, ESessionMode sessionMode, Class310 cache = null) : base(httpTransport, wsTransport, cache)
	{
		this.SessionMode = sessionMode;
		this.DataHandlerClass.OnSessionError += this.vmethod_0;
		this.DataHandlerClass.OnErrorHandledWithResult += this.method_32;
		this.DateTime_0 = EFTDateTimeClass.Now;
		this.TotalInGameTime = loginData.totalInGame;
		this.ReportAvailable = loginData.reportAvailable;
		this.PurchasedGames = loginData.purchasedGames;
		this.IsGameSynced = loginData.isGameSynced;
		this.SocialNetwork = new SocialNetworkClass();
		this.CancellationTokenSource_0 = new CancellationTokenSource();
	}

	// Token: 0x06009418 RID: 37912 RVA: 0x004B9594 File Offset: 0x004B7794
	public TraderClass GetTrader(string traderId)
	{
		ProfileEndpointFactoryAbstractClass.Class1551 @class = new ProfileEndpointFactoryAbstractClass.Class1551();
		@class.traderId = traderId;
		return this.List_1.First(new Func<TraderClass, bool>(@class.method_0));
	}

	// Token: 0x06009419 RID: 37913 RVA: 0x004B95C8 File Offset: 0x004B77C8
	public Task<Result<SupplyData>> GetSupplyData(string traderId)
	{
		ProfileEndpointFactoryAbstractClass.Class1552 @class = new ProfileEndpointFactoryAbstractClass.Class1552();
		@class.taskSource = new TaskCompletionSource<Result<SupplyData>>();
		base.method_5<SupplyData>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/items/prices/" + traderId,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<SupplyData>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x0600941A RID: 37914 RVA: 0x004B9644 File Offset: 0x004B7844
	public Task<Result<TraderAssortment>> GetTraderAssortment(string traderId)
	{
		ProfileEndpointFactoryAbstractClass.Class1553 @class = new ProfileEndpointFactoryAbstractClass.Class1553();
		@class.taskSource = new TaskCompletionSource<Result<TraderAssortment>>();
		base.method_5<TraderAssortment>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Trading + "/client/trading/api/getTraderAssort/" + traderId,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<TraderAssortment>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x0600941B RID: 37915 RVA: 0x001DB3E7 File Offset: 0x001D95E7
	public Task<Result<GClass1386>> LoadLootContainerData(string containerId)
	{
		if (!string.IsNullOrEmpty(containerId))
		{
			return this.method_19(containerId);
		}
		return this.method_20();
	}

	// Token: 0x0600941C RID: 37916 RVA: 0x004B96C0 File Offset: 0x004B78C0
	public Task<Result<GClass1386>> method_19(string containerId)
	{
		ProfileEndpointFactoryAbstractClass.Class1554 @class = new ProfileEndpointFactoryAbstractClass.Class1554();
		@class.taskSource = new TaskCompletionSource<Result<GClass1386>>();
		base.method_5<GClass1386>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/airdrop/loot",
			Params = new Class7<string>(containerId),
			ParseInBackground = true,
			Retries = new byte?(3)
		}, new Callback<GClass1386>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x0600941D RID: 37917 RVA: 0x004B9744 File Offset: 0x004B7944
	public Task<Result<GClass1386>> method_20()
	{
		ProfileEndpointFactoryAbstractClass.Class1555 @class = new ProfileEndpointFactoryAbstractClass.Class1555();
		@class.taskSource = new TaskCompletionSource<Result<GClass1386>>();
		base.method_5<GClass1386>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/airdrop/loot",
			ParseInBackground = true,
			Retries = new byte?(3)
		}, new Callback<GClass1386>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x0600941E RID: 37918 RVA: 0x004B97BC File Offset: 0x004B79BC
	public void GetOffers(string traderId, EPlayerSide side, Callback<CustomizationOffer[]> onFinished)
	{
		string text = (side == EPlayerSide.Bear) ? "bear" : "usec";
		base.method_5<CustomizationOffer[]>(new LegacyParamsStruct
		{
			Url = string.Concat(new string[]
			{
				this.Gclass1392_0.Trading,
				"/client/trading/customization/",
				traderId,
				"/",
				text,
				"/offers"
			}),
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, onFinished);
	}

	// Token: 0x0600941F RID: 37919 RVA: 0x004B9844 File Offset: 0x004B7A44
	public Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		this.SendOperationRightNow(new Class8<string, string, string, string, int, int, Class9<string, int>[]>("TradingConfirm", "buy_from_trader", traderId, itemId, count, schemeId, items.Select(new Func<TradingItemReference, Class9<string, int>>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_5)).ToArray<Class9<string, int>>()), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009420 RID: 37920 RVA: 0x004B98B0 File Offset: 0x004B7AB0
	public void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished)
	{
		this.SendOperationRightNow(new Class10<string, string, string, Class11<string, int, int>[], int>("TradingConfirm", "sell_to_trader", traderId, items.Select(new Func<TradingItemReference, Class11<string, int, int>>(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_6)).ToArray<Class11<string, int, int>>(), price), onFinished);
	}

	// Token: 0x06009421 RID: 37921 RVA: 0x004B9900 File Offset: 0x004B7B00
	public Task<IResult> SellAllFromSavage(string playerId, string petId)
	{
		OwnerInfo fromOwner = new OwnerInfo(petId, EOwnerType.Profile);
		OwnerInfo toOwner = new OwnerInfo(playerId, EOwnerType.Profile);
		Class12<string, OwnerInfo, OwnerInfo> operation = new Class12<string, OwnerInfo, OwnerInfo>("SellAllFromSavage", fromOwner, toOwner);
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		this.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009422 RID: 37922 RVA: 0x001DB3FF File Offset: 0x001D95FF
	public void BuyCustomizationWear(string offer, IEnumerable<GClass1433> items, Callback onFinished)
	{
		this.SendOperationRightNow(new Class13<string, string, IEnumerable<GClass1433>>("CustomizationBuy", offer, items), onFinished);
	}

	// Token: 0x06009423 RID: 37923 RVA: 0x004B994C File Offset: 0x004B7B4C
	public Task<Texture2D> LoadAvatar(string url)
	{
		ProfileEndpointFactoryAbstractClass.Struct484 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Texture2D>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.url = url;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct484>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009424 RID: 37924 RVA: 0x004B9998 File Offset: 0x004B7B98
	public Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		this.SendOperationRightNow(new Class14<string, string, RepairItem[]>("TraderRepair", traderId, new RepairItem[]
		{
			repairItem
		}), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009425 RID: 37925 RVA: 0x004B99D8 File Offset: 0x004B7BD8
	public void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback)
	{
		base.method_5<Dictionary<string, Dictionary<string, int>>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/insurance/items/list/cost",
			ParseInBackground = true,
			Params = new Class15<string[], string[]>(traderId, itemIds),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x06009426 RID: 37926 RVA: 0x001DB414 File Offset: 0x001D9614
	public void InsureItems(string[] items, string traderId, Callback callback)
	{
		this.SendOperationRightNow(new Class16<string, string[], string>("Insure", items, traderId), callback);
	}

	// Token: 0x06009427 RID: 37927 RVA: 0x004B9A3C File Offset: 0x004B7C3C
	public Task<IResult> CreateProfile(EPlayerSide profileSide, string profileNickname, string headId, string voiceId)
	{
		ProfileEndpointFactoryAbstractClass.Class1556 @class = new ProfileEndpointFactoryAbstractClass.Class1556();
		@class.taskCompletionSource = new TaskCompletionSource<IResult>();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/create",
			Params = new Class17<string, string, string, string>(profileSide.ToStringNoBox<EPlayerSide>(), profileNickname, headId, voiceId),
			Retries = LegacyParamsStruct.NoRetries,
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback(@class.method_0)).HandleExceptions();
		return @class.taskCompletionSource.Task;
	}

	// Token: 0x06009428 RID: 37928 RVA: 0x004B9ACC File Offset: 0x004B7CCC
	public void ChangeProfileStatus(ProfileStatusClass status)
	{
		if (this.AllProfileStatus != null && this.AllProfileStatus.Length != 0)
		{
			for (int i = 0; i < this.AllProfileStatus.Length; i++)
			{
				if (!(this.AllProfileStatus[i].profileid != status.profileid) && this.AllProfileStatus[i].IsAppropriateStatusChange(status.status))
				{
					this.AllProfileStatus[i] = status;
					return;
				}
			}
			return;
		}
		this.AllProfileStatus = new ProfileStatusClass[]
		{
			status
		};
	}

	// Token: 0x06009429 RID: 37929 RVA: 0x004B9B48 File Offset: 0x004B7D48
	public Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Struct491 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.status = status;
		@struct.interruptStatus = interruptStatus;
		@struct.isPet = isPet;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct491>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600942A RID: 37930 RVA: 0x001DB429 File Offset: 0x001D9629
	public void RefreshProfileStatuses(bool isPet, Callback<ProfileStatusClass[]> callback = null)
	{
		Callback<ProfileStatusClass[]> callback_ = this.Callback_0;
		if (callback_ != null)
		{
			callback_(new Result<ProfileStatusClass[]>(this.AllProfileStatus));
		}
		this.Callback_0 = callback;
		this.method_21(isPet);
	}

	// Token: 0x0600942B RID: 37931 RVA: 0x004B9BA4 File Offset: 0x004B7DA4
	public void method_21(bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Class1557 @class = new ProfileEndpointFactoryAbstractClass.Class1557();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.isPet = isPet;
		base.method_5<GClass2187>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/profile/status",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<GClass2187>(@class.method_0));
	}

	// Token: 0x0600942C RID: 37932 RVA: 0x004B9C18 File Offset: 0x004B7E18
	public void method_22(bool isPet, Result<GClass2187> result)
	{
		if (result.Succeed)
		{
			this.LimitedServersAvailability = result.Value.limitedServersAvailability;
			this.AllProfileStatus = result.Value.profiles;
			Callback<ProfileStatusClass[]> callback = Interlocked.Exchange<Callback<ProfileStatusClass[]>>(ref this.Callback_0, null);
			if (callback != null)
			{
				callback(result.Value.profiles);
			}
		}
		this.method_23(isPet).HandleExceptions();
	}

	// Token: 0x0600942D RID: 37933 RVA: 0x004B9C88 File Offset: 0x004B7E88
	public Task method_23(bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Struct489 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.isPet = isPet;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct489>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600942E RID: 37934 RVA: 0x004B9CD4 File Offset: 0x004B7ED4
	public Task method_24(bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Struct490 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.isPet = isPet;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct490>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600942F RID: 37935
	public abstract string GetSessionId(bool isPet);

	// Token: 0x06009430 RID: 37936
	public abstract Profile GetProfileBySide(ESideType side);

	// Token: 0x06009431 RID: 37937 RVA: 0x004B9D20 File Offset: 0x004B7F20
	public bool method_25(bool isPet)
	{
		if (this.Callback_1 == null)
		{
			return true;
		}
		ProfileStatusClass profileStatus = this.GetProfileStatus(isPet);
		if (profileStatus == null)
		{
			return false;
		}
		switch (profileStatus.status)
		{
		case EProfileStatus.Free:
		case EProfileStatus.Leaving:
		{
			Callback<GClass1398> callback = Interlocked.Exchange<Callback<GClass1398>>(ref this.Callback_1, null);
			if (callback != null)
			{
				callback(new Result<GClass1398>
				{
					Error = "aborted"
				});
			}
			else
			{
				Debug.LogError("Internal matching logic error");
			}
			return false;
		}
		case EProfileStatus.MatchWait:
			if (this.Callback_2 != null)
			{
				this.method_27(new Callback(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_7));
			}
			return false;
		case EProfileStatus.Busy:
		{
			Callback<GClass1398> callback2 = Interlocked.Exchange<Callback<GClass1398>>(ref this.Callback_1, null);
			if (callback2 != null)
			{
				callback2(new GClass1398
				{
					ProfileId = profileStatus.profileid,
					IpAddress = profileStatus.ip,
					Port = profileStatus.port,
					LocationId = profileStatus.location
				});
			}
			return true;
		}
		case EProfileStatus.Transfer:
			Debug.LogError(string.Format("Not supported profile status:{0}", EProfileStatus.Transfer));
			return false;
		default:
			throw new InvalidEnumArgumentException(profileStatus.status.ToString());
		}
	}

	// Token: 0x06009432 RID: 37938 RVA: 0x004B9E50 File Offset: 0x004B8050
	public bool method_26()
	{
		if (this.Callback_2 == null)
		{
			return true;
		}
		ProfileStatusClass activeProfileStatus = this.ActiveProfileStatus;
		if (activeProfileStatus == null)
		{
			return false;
		}
		switch (activeProfileStatus.status)
		{
		case EProfileStatus.Free:
			Interlocked.Exchange<Callback>(ref this.Callback_2, null).Succeed();
			return true;
		case EProfileStatus.MatchWait:
		case EProfileStatus.Busy:
			this.method_27(new Callback(ProfileEndpointFactoryAbstractClass.Class1550.class1550_0.method_8));
			return false;
		case EProfileStatus.Leaving:
			return false;
		default:
			throw new InvalidEnumArgumentException(activeProfileStatus.status.ToStringNoBox<EProfileStatus>());
		}
	}

	// Token: 0x06009433 RID: 37939 RVA: 0x004B9EDC File Offset: 0x004B80DC
	public ProfileStatusClass GetProfileStatus(bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Class1558 @class = new ProfileEndpointFactoryAbstractClass.Class1558();
		if (!isPet)
		{
			return this.ActiveProfileStatus;
		}
		@class.profile = this.ProfileOfPet;
		if (@class.profile != null && this.AllProfileStatus != null)
		{
			return this.AllProfileStatus.SingleOrDefault(new Func<ProfileStatusClass, bool>(@class.method_0));
		}
		return null;
	}

	// Token: 0x06009434 RID: 37940 RVA: 0x001DB455 File Offset: 0x001D9655
	public void AddNotificationToHandle(string notificationType, Action<string> action)
	{
		base.AddNotification(notificationType, action);
	}

	// Token: 0x06009435 RID: 37941 RVA: 0x004B9F30 File Offset: 0x004B8130
	public void method_27(Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/exit",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009436 RID: 37942
	public abstract Task<T> GetGlobalConfig<T>() where T : BackendConfigClass;

	// Token: 0x06009437 RID: 37943 RVA: 0x004B9F80 File Offset: 0x004B8180
	public Task<GClass3537<HandbookData>> RequestHandbookInfo()
	{
		return base.method_3<GClass3537<HandbookData>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/handbook/templates",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		});
	}

	// Token: 0x06009438 RID: 37944 RVA: 0x004B9FDC File Offset: 0x004B81DC
	public Task<GClass1441> GetClientSettingsConfig()
	{
		return base.method_3<GClass1441>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/settings",
			UseCache = true,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		});
	}

	// Token: 0x06009439 RID: 37945 RVA: 0x004BA040 File Offset: 0x004B8240
	public Task<MetricsConfigClass> GetMetricsConfig()
	{
		ProfileEndpointFactoryAbstractClass.Class1559 @class = new ProfileEndpointFactoryAbstractClass.Class1559();
		@class.completionSource = new TaskCompletionSource<MetricsConfigClass>();
		base.method_5<MetricsConfigClass>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/getMetricsConfig",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<MetricsConfigClass>(@class.method_0));
		return @class.completionSource.Task;
	}

	// Token: 0x0600943A RID: 37946 RVA: 0x004BA0BC File Offset: 0x004B82BC
	public virtual Task SendMetrics(MetricsClass metrics)
	{
		return base.method_4(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/putMetrics",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			Params = metrics
		});
	}

	// Token: 0x0600943B RID: 37947 RVA: 0x004BA118 File Offset: 0x004B8318
	public Task SendDisconnectEvent(string profileId, string clientHost, string serverHost)
	{
		return base.method_4(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/analytics/event-disconnect",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			Params = new Class18<string, string, string>(profileId, clientHost, serverHost)
		});
	}

	// Token: 0x0600943C RID: 37948 RVA: 0x004BA178 File Offset: 0x004B8378
	public Task<GClass1408> GetTemplates(GClass1408 returnInCaseOfCache)
	{
		TaskCompletionSource<GClass1408> taskCompletionSource = new TaskCompletionSource<GClass1408>();
		base.method_5<GClass1408>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/items",
			UseCache = true,
			DefaultObjectInCaseOfCache = returnInCaseOfCache,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback<GClass1408>(taskCompletionSource.SetFromRequestResult<GClass1408>));
		return taskCompletionSource.Task;
	}

	// Token: 0x0600943D RID: 37949 RVA: 0x004BA1FC File Offset: 0x004B83FC
	public Task<Dictionary<string, string>> GetLocalization(string locale)
	{
		return base.method_3<Dictionary<string, string>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/locale/" + locale,
			UseCache = true,
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		});
	}

	// Token: 0x0600943E RID: 37950 RVA: 0x004BA258 File Offset: 0x004B8458
	public Task<Dictionary<MongoID, GClass3672>> GetAllCustomizations()
	{
		ProfileEndpointFactoryAbstractClass.Struct482 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Dictionary<MongoID, GClass3672>>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct482>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600943F RID: 37951 RVA: 0x004BA29C File Offset: 0x004B849C
	public Task<GClass1851> GetAvailableCustomizationsStorage()
	{
		ProfileEndpointFactoryAbstractClass.Struct483 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass1851>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct483>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009440 RID: 37952 RVA: 0x004BA2E0 File Offset: 0x004B84E0
	public Task<Profile[]> LoadBots(List<WaveInfoClass> conditions)
	{
		ProfileEndpointFactoryAbstractClass.Struct485 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile[]>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.conditions = conditions;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct485>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009441 RID: 37953 RVA: 0x001DB45F File Offset: 0x001D965F
	public void SetBotSettings(BackendConfigClass backEndSettings)
	{
		this.BackEndConfig = backEndSettings;
	}

	// Token: 0x06009442 RID: 37954
	public abstract void QuestFail(string qid, Callback callback);

	// Token: 0x06009443 RID: 37955 RVA: 0x004BA32C File Offset: 0x004B852C
	public Task<Texture2D> LoadTextureMain(string url)
	{
		ProfileEndpointFactoryAbstractClass.Struct487 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Texture2D>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.url = url;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct487>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009444 RID: 37956 RVA: 0x004BA378 File Offset: 0x004B8578
	public Task<Texture2D> method_28(string baseUrl, string url)
	{
		ProfileEndpointFactoryAbstractClass.Struct488 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Texture2D>.Create();
		@struct.baseUrl = baseUrl;
		@struct.url = url;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct488>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009445 RID: 37957 RVA: 0x004BA3C4 File Offset: 0x004B85C4
	public static Task<Result<Texture2D>> smethod_0(string url)
	{
		ProfileEndpointFactoryAbstractClass.Struct480 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<Texture2D>>.Create();
		@struct.url = url;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct480>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009446 RID: 37958 RVA: 0x004BA408 File Offset: 0x004B8608
	public static Task<Result<Texture2D>> smethod_1(string url)
	{
		ProfileEndpointFactoryAbstractClass.Struct486 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<Texture2D>>.Create();
		@struct.url = url;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct486>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009447 RID: 37959 RVA: 0x004BA44C File Offset: 0x004B864C
	public Task<IResult> ApplyCustomization(IEnumerable<GClass1852> customizations)
	{
		ProfileEndpointFactoryAbstractClass.Class1560 @class = new ProfileEndpointFactoryAbstractClass.Class1560();
		@class.source = new TaskCompletionSource<IResult>();
		this.SendOperationRightNow(new Class20<string, IEnumerable<GClass1852>>("CustomizationSet", customizations), new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x06009448 RID: 37960 RVA: 0x004BA494 File Offset: 0x004B8694
	public Task<IResult> Logout()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/logout",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, null);
	}

	// Token: 0x06009449 RID: 37961 RVA: 0x004BA4E8 File Offset: 0x004B86E8
	public void ChangeNickname(string profileId, string nick, Callback<GClass786> callback)
	{
		ProfileEndpointFactoryAbstractClass.Class1561 @class = new ProfileEndpointFactoryAbstractClass.Class1561();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.profileId = profileId;
		@class.nick = nick;
		@class.callback = callback;
		base.method_5<GClass786>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/nickname/change",
			Params = new Class21<string>(@class.nick),
			Retries = LegacyParamsStruct.NoRetries
		}, new Callback<GClass786>(@class.method_0));
	}

	// Token: 0x0600944A RID: 37962 RVA: 0x004BA570 File Offset: 0x004B8770
	public void ValidateNickname(string profileNickname, Callback<object> callback)
	{
		base.method_5<object>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/nickname/validate",
			Params = new Class21<string>(profileNickname),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x0600944B RID: 37963 RVA: 0x004BA5C4 File Offset: 0x004B87C4
	public void GetReservedNickname(Callback<string> callback)
	{
		base.method_5<string>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/nickname/reserved",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600944C RID: 37964 RVA: 0x004BA610 File Offset: 0x004B8810
	public void CreateNotifierChannel(Callback<GClass1437> callback)
	{
		base.method_5<GClass1437>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/notifier/channel/create",
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x0600944D RID: 37965 RVA: 0x004BA658 File Offset: 0x004B8858
	public Task<bool> IsMatchingAvailable()
	{
		return base.method_3<bool>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/available",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		});
	}

	// Token: 0x0600944E RID: 37966 RVA: 0x004BA6A4 File Offset: 0x004B88A4
	public Task<GClass1398> StartMatching(string locationId, bool isPet = false, EDateTime dateTime = EDateTime.CURR, string keyId = "")
	{
		ProfileEndpointFactoryAbstractClass.Class1562 @class = new ProfileEndpointFactoryAbstractClass.Class1562();
		this.Int_1 = 0;
		@class.completionSource = new TaskCompletionSource<GClass1398>();
		this.method_29("/client/match/join", isPet, new Class22<string, bool, EDateTime, GameServerClass[], string>(locationId, isPet, dateTime, this.GameServers, keyId), LegacyParamsStruct.NoRetries, new Callback<GClass1398>(@class.method_0));
		return @class.completionSource.Task;
	}

	// Token: 0x0600944F RID: 37967 RVA: 0x004BA704 File Offset: 0x004B8904
	public Task<GClass1398> StartGameGroupLeader(string groupId, bool isPet)
	{
		TaskCompletionSource<GClass1398> taskCompletionSource = new TaskCompletionSource<GClass1398>();
		this.method_29("/client/match/group/start_game", isPet, new Class23<string, GameServerClass[]>(groupId, this.GameServers), LegacyParamsStruct.NoRetries, new Callback<GClass1398>(taskCompletionSource.SetFromRequestResult<GClass1398>));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009450 RID: 37968 RVA: 0x004BA748 File Offset: 0x004B8948
	public Task<GClass1398> StartGameGroupPlayer(string groupId, bool isPet)
	{
		TaskCompletionSource<GClass1398> taskCompletionSource = new TaskCompletionSource<GClass1398>();
		this.method_29("/client/profile/status", isPet, new Class24<string>(groupId), new byte?(LegacyParamsStruct.DefaultRetries), new Callback<GClass1398>(taskCompletionSource.SetFromRequestResult<GClass1398>));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009451 RID: 37969 RVA: 0x004BA78C File Offset: 0x004B898C
	public Task<IResult> CancelGameSearching(bool isPet)
	{
		ProfileEndpointFactoryAbstractClass.Class1563 @class = new ProfileEndpointFactoryAbstractClass.Class1563();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.isPet = isPet;
		@class.source = new TaskCompletionSource<IResult>();
		this.method_27(new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x06009452 RID: 37970 RVA: 0x004BA7D8 File Offset: 0x004B89D8
	public void method_29(string url, bool isPet, object parameters, byte? retries, Callback<GClass1398> callback)
	{
		ProfileEndpointFactoryAbstractClass.Class1564 @class = new ProfileEndpointFactoryAbstractClass.Class1564();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.callback = callback;
		@class.isPet = isPet;
		ProfileStatusClass profileStatus = this.GetProfileStatus(@class.isPet);
		if (profileStatus != null && profileStatus.status == EProfileStatus.Free)
		{
			Callback<GClass1398> callback2 = Interlocked.Exchange<Callback<GClass1398>>(ref this.Callback_1, null);
			if (callback2 != null)
			{
				Result<GClass1398> result = new Result<GClass1398>
				{
					Error = "aborted"
				};
				callback2(result);
			}
			base.method_5<GClass2187>(new LegacyParamsStruct
			{
				Url = this.Gclass1392_0.Main + url,
				ParseInBackground = true,
				Params = parameters,
				Retries = retries,
				HandlingMode = ERequestHandlingMode.AbortOnFail
			}, new Callback<GClass2187>(@class.method_0));
			return;
		}
		@class.callback(new Result<GClass1398>
		{
			Error = "Invalid matching operation"
		});
	}

	// Token: 0x06009453 RID: 37971 RVA: 0x004BA8C8 File Offset: 0x004B8AC8
	public void AbortMatching(bool isPet, Callback callback)
	{
		ProfileEndpointFactoryAbstractClass.Class1565 @class = new ProfileEndpointFactoryAbstractClass.Class1565();
		@class.callback = callback;
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.isPet = isPet;
		if (this.GetProfileStatus(@class.isPet) == null)
		{
			@class.callback.Fail("Invalid abort matching operation");
			return;
		}
		Callback callback2 = Interlocked.Exchange<Callback>(ref this.Callback_2, @class.callback);
		if (callback2 != null)
		{
			callback2.Fail("Duplicated abort matching operation");
		}
		Callback<GClass1398> callback3 = Interlocked.Exchange<Callback<GClass1398>>(ref this.Callback_1, null);
		if (callback3 != null)
		{
			callback3(new Result<GClass1398>
			{
				Error = "aborted"
			});
		}
		this.method_27(new Callback(@class.method_0));
	}

	// Token: 0x06009454 RID: 37972 RVA: 0x004BA970 File Offset: 0x004B8B70
	public void GetRaidReadyStatus(object readyStatusParams, Callback<GClass1414> callback)
	{
		base.method_5<GClass1414>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/status",
			Params = readyStatusParams,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x06009455 RID: 37973 RVA: 0x004BA9C4 File Offset: 0x004B8BC4
	public void SendClientProfileSettings(bool? groupInvitesRestrict, EMemberCategory? selectedIcon, Callback callback)
	{
		LegacyParamsStruct request = default(LegacyParamsStruct);
		request.Url = this.Gclass1392_0.Main + "/client/profile/settings";
		EMemberCategory? ememberCategory = selectedIcon;
		request.Params = new Class25<bool?, int?>(groupInvitesRestrict, (ememberCategory != null) ? new int?((int)ememberCategory.GetValueOrDefault()) : null);
		request.Retries = new byte?(LegacyParamsStruct.DefaultRetries);
		base.method_6(request, callback).HandleExceptions();
	}

	// Token: 0x06009456 RID: 37974 RVA: 0x004BAA44 File Offset: 0x004B8C44
	public void SendGroupInvite(string accountId, bool inLobby, Callback<string> callback)
	{
		base.method_5<string>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/invite/send",
			Params = new Class26<string, bool>(accountId, inLobby),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x06009457 RID: 37975 RVA: 0x004BAA98 File Offset: 0x004B8C98
	public void CancelInvite(string requestId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/invite/cancel",
			Params = new Class27<string>(requestId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009458 RID: 37976 RVA: 0x004BAAF0 File Offset: 0x004B8CF0
	public Task<IResult> CancelAllInvites()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/invite/cancel-all",
			Retries = LegacyParamsStruct.NoRetries
		}, null);
	}

	// Token: 0x06009459 RID: 37977 RVA: 0x004BAB38 File Offset: 0x004B8D38
	public void AcceptGroupInvite(string requestId, Callback<GroupPlayerDataClass[]> callback)
	{
		base.method_5<GroupPlayerDataClass[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/invite/accept",
			Params = new Class27<string>(requestId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x0600945A RID: 37978 RVA: 0x004BAB8C File Offset: 0x004B8D8C
	public void DeclineGroupInvite(string requestId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/invite/decline",
			Params = new Class27<string>(requestId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x0600945B RID: 37979 RVA: 0x004BABE8 File Offset: 0x004B8DE8
	public void SetReadyRaidStatus(Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/raid/ready",
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x0600945C RID: 37980 RVA: 0x004BAC34 File Offset: 0x004B8E34
	public void SetNotReadyReadyStatus(Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/raid/not-ready",
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x0600945D RID: 37981 RVA: 0x004BAC80 File Offset: 0x004B8E80
	public void DisbandRaidGroup(Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/delete",
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x0600945E RID: 37982 RVA: 0x004BACCC File Offset: 0x004B8ECC
	public Task<IResult> LeaveMatchmakerGroup()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/leave",
			Retries = LegacyParamsStruct.NoRetries
		}, null);
	}

	// Token: 0x0600945F RID: 37983 RVA: 0x004BAD14 File Offset: 0x004B8F14
	public void RemovePlayerFromGroup(string profileAid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/player/remove",
			Params = new Class28<string>(profileAid),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009460 RID: 37984 RVA: 0x004BAD70 File Offset: 0x004B8F70
	public Task<IResult> ExitFromMatchmakerGroupMenu()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/exit_from_menu",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, null);
	}

	// Token: 0x06009461 RID: 37985 RVA: 0x004BADBC File Offset: 0x004B8FBC
	public void TransferGroupLeadership(string profileAid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/transfer",
			Params = new Class29<string>(profileAid),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009462 RID: 37986 RVA: 0x004BAE14 File Offset: 0x004B9014
	public Task<IResult> StartLookingForGroup()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/looking/start",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, null);
	}

	// Token: 0x06009463 RID: 37987 RVA: 0x004BAE60 File Offset: 0x004B9060
	public Task<IResult> StopLookingForGroup()
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/looking/stop",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, null);
	}

	// Token: 0x06009464 RID: 37988 RVA: 0x004BAEAC File Offset: 0x004B90AC
	public void method_30(string aId, EReportType reportType)
	{
		HashSet<EReportType> hashSet;
		if (this.Dictionary_1.TryGetValue(aId, out hashSet))
		{
			hashSet.Add(reportType);
			return;
		}
		this.Dictionary_1.Add(aId, new HashSet<EReportType>
		{
			reportType
		});
	}

	// Token: 0x06009465 RID: 37989 RVA: 0x004BAEEC File Offset: 0x004B90EC
	public void method_31(string aId, EReportType reportType)
	{
		HashSet<EReportType> hashSet;
		if (this.Dictionary_1.TryGetValue(aId, out hashSet))
		{
			hashSet.Remove(reportType);
		}
	}

	// Token: 0x06009466 RID: 37990 RVA: 0x004BAF14 File Offset: 0x004B9114
	public void SendReport(EReportType reportType, string id, Callback callback)
	{
		ProfileEndpointFactoryAbstractClass.Class1566 @class = new ProfileEndpointFactoryAbstractClass.Class1566();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.id = id;
		@class.reportType = reportType;
		@class.callback = callback;
		this.method_30(@class.id, @class.reportType);
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/report/send",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.Ignore,
			Params = new Class30<EReportType, string>(@class.reportType, @class.id)
		}, new Callback(@class.method_0)).HandleExceptions();
	}

	// Token: 0x06009467 RID: 37991 RVA: 0x001DB468 File Offset: 0x001D9668
	public void ReportNickname(string aId, Callback callback)
	{
		this.SendReport(EReportType.OffensiveNickname, aId, callback);
	}

	// Token: 0x06009468 RID: 37992 RVA: 0x004BAFCC File Offset: 0x004B91CC
	public bool PlayerAlreadyReported(string accountId, EReportType reportType)
	{
		HashSet<EReportType> hashSet;
		return this.Dictionary_1.TryGetValue(accountId, out hashSet) && hashSet.Contains(reportType);
	}

	// Token: 0x06009469 RID: 37993 RVA: 0x004BAFF4 File Offset: 0x004B91F4
	public void GetChatServers(string versionId, Callback<ChatServerClass[]> callback)
	{
		ProfileEndpointFactoryAbstractClass.Class1567 @class = new ProfileEndpointFactoryAbstractClass.Class1567();
		@class.ProfileEndpointFactoryAbstractClass = this;
		@class.callback = callback;
		base.method_5<ChatServerClass[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/chatServer/list",
			ParseInBackground = true,
			Params = new Class31<string>(versionId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<ChatServerClass[]>(@class.method_0));
	}

	// Token: 0x0600946A RID: 37994 RVA: 0x004BB074 File Offset: 0x004B9274
	public Task<Result<GClass2213>> GetOtherPlayerProfile(string accountId)
	{
		TaskCompletionSource<Result<GClass2213>> taskCompletionSource = new TaskCompletionSource<Result<GClass2213>>();
		base.method_5<GClass2213>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/profile/view",
			Params = new Class32<string>(accountId)
		}, new Callback<GClass2213>(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x0600946B RID: 37995 RVA: 0x004BB0D4 File Offset: 0x004B92D4
	public void ChatGetDialogList(int limit, int offset, Callback<GClass1059[]> callback)
	{
		base.method_5<GClass1059[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/list",
			Params = new Class33<int, int>(limit, offset),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x0600946C RID: 37996 RVA: 0x004BB128 File Offset: 0x004B9328
	public void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<GClass1061> callback)
	{
		base.method_5<GClass1061>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/view",
			Params = new Class34<int, string, int, double>(type, id, limit, time),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600946D RID: 37997 RVA: 0x004BB188 File Offset: 0x004B9388
	public void PinDialog(string dialogId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/pin",
			Params = new Class35<string>(dialogId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x0600946E RID: 37998 RVA: 0x004BB1E0 File Offset: 0x004B93E0
	public void UnpinDialog(string dialogId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/unpin",
			Params = new Class35<string>(dialogId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x0600946F RID: 37999 RVA: 0x004BB238 File Offset: 0x004B9438
	public void AllAttachmentsFromDialog(string dialogId, Callback<GClass1061> callback)
	{
		base.method_5<GClass1061>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/getAllAttachments",
			Params = new Class35<string>(dialogId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x06009470 RID: 38000
	public abstract Task<bool> RedeemProfileRewards(GStruct87[] rewards);

	// Token: 0x06009471 RID: 38001 RVA: 0x004BB28C File Offset: 0x004B948C
	public void GetDialogInformation(string dialogId, Callback<GClass1059> callback)
	{
		base.method_5<GClass1059>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/info",
			Params = new Class35<string>(dialogId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x06009472 RID: 38002 RVA: 0x004BB2E0 File Offset: 0x004B94E0
	public void MutePlayer(string uid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/ignore/set",
			Params = new Class36<string>(uid),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009473 RID: 38003 RVA: 0x004BB33C File Offset: 0x004B953C
	public void UnmutePlayer(string uid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/ignore/remove",
			Params = new Class36<string>(uid),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009474 RID: 38004 RVA: 0x004BB398 File Offset: 0x004B9598
	public void InviteToDialogue(string dialogId, string[] uid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/group/users/add",
			Params = new Class37<string, string[]>(dialogId, uid),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009475 RID: 38005 RVA: 0x004BB3F0 File Offset: 0x004B95F0
	public void RemoveFromDialogue(string dialogId, string uid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/group/users/remove",
			Params = new Class37<string, string>(dialogId, uid),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009476 RID: 38006 RVA: 0x004BB448 File Offset: 0x004B9648
	public void LeaveChatDialogue(string dialogId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/group/leave",
			Params = new Class35<string>(dialogId),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009477 RID: 38007 RVA: 0x004BB4A0 File Offset: 0x004B96A0
	public void ChatReadDialogues(string[] dialogs, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/read",
			Params = new Class38<string[]>(dialogs),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009478 RID: 38008 RVA: 0x004BB4FC File Offset: 0x004B96FC
	public void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback)
	{
		base.method_5<UpdatableChatMember[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/search",
			Params = new Class21<string>(nickname)
		}, callback);
	}

	// Token: 0x06009479 RID: 38009 RVA: 0x004BB544 File Offset: 0x004B9744
	public void GetFriendsList(Callback<GClass1055> callback)
	{
		base.method_5<GClass1055>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/list",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600947A RID: 38010 RVA: 0x004BB590 File Offset: 0x004B9790
	public void RemoveFromFriendsList(string id, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/delete",
			Params = new Class39<string>(id),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x0600947B RID: 38011 RVA: 0x004BB5EC File Offset: 0x004B97EC
	public void GetInputFriendsRequests(Callback<GClass1056[]> callback)
	{
		base.method_5<GClass1056[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/list/inbox",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600947C RID: 38012 RVA: 0x004BB638 File Offset: 0x004B9838
	public void GetOutputFriendsRequests(Callback<GClass1056[]> callback)
	{
		base.method_5<GClass1056[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/list/outbox",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600947D RID: 38013 RVA: 0x004BB684 File Offset: 0x004B9884
	public void SendFriendRequest(string id, Callback<GClass3934> callback)
	{
		base.method_5<GClass3934>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/send",
			Params = new Class40<string>(id),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x0600947E RID: 38014 RVA: 0x004BB6DC File Offset: 0x004B98DC
	public Task<IResult> CancelFriendRequest(string profileId)
	{
		return base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/cancel",
			Params = new Class41<string>(profileId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, null);
	}

	// Token: 0x0600947F RID: 38015 RVA: 0x004BB734 File Offset: 0x004B9934
	public void AcceptFriendRequest(string profileId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/accept",
			Params = new Class41<string>(profileId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009480 RID: 38016 RVA: 0x004BB790 File Offset: 0x004B9990
	public Task AcceptAllFriendRequests()
	{
		return base.method_4(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/accept-all",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		});
	}

	// Token: 0x06009481 RID: 38017 RVA: 0x004BB7DC File Offset: 0x004B99DC
	public void DeclineFriendRequest(string profileId, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/friend/request/decline",
			Params = new Class41<string>(profileId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback).HandleExceptions();
	}

	// Token: 0x06009482 RID: 38018 RVA: 0x004BB838 File Offset: 0x004B9A38
	public void TransferChatLeadership(string dialogId, string uid, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/group/owner/change",
			Params = new Class37<string, string>(dialogId, uid),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009483 RID: 38019 RVA: 0x004BB890 File Offset: 0x004B9A90
	public void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback)
	{
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/dialog/group/create",
			Params = new Class42<string, string[]>(chatName, groupMembers),
			Retries = LegacyParamsStruct.NoRetries
		}, callback).HandleExceptions();
	}

	// Token: 0x06009484 RID: 38020 RVA: 0x004BB8E8 File Offset: 0x004B9AE8
	public void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback)
	{
		base.method_5<string>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Messaging + "/client/mail/msg/send",
			Params = new Class43<string, int, string, string>(id, type, text, replyTo),
			Retries = LegacyParamsStruct.NoRetries
		}, callback);
	}

	// Token: 0x06009485 RID: 38021 RVA: 0x001DB473 File Offset: 0x001D9673
	public void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback)
	{
		callback(string.Empty);
	}

	// Token: 0x06009486 RID: 38022 RVA: 0x004BB940 File Offset: 0x004B9B40
	public Task<bool> ChatDeleteAllMessages(string dialogId)
	{
		ProfileEndpointFactoryAbstractClass.Struct477 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.dialogId = dialogId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct477>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009487 RID: 38023 RVA: 0x004BB98C File Offset: 0x004B9B8C
	public Task<bool> DeleteDialog(string dialogId)
	{
		ProfileEndpointFactoryAbstractClass.Struct478 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.dialogId = dialogId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct478>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009488 RID: 38024 RVA: 0x004BB9D8 File Offset: 0x004B9BD8
	public Task<IResult> ArenaManagerItemsTransfer(GClass2334[] items, string traderId, int transferTax)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		this.SendOperationRightNow(new Class44<string, string, int, GClass2334[]>("InterGameTransfer", traderId, transferTax, items), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009489 RID: 38025 RVA: 0x001DB485 File Offset: 0x001D9685
	public void StartKeepAliveCoroutine(int keepAliveInterval)
	{
		base.method_1(this.Gclass1392_0.Main + "/client/game/keepalive", (float)keepAliveInterval, this.CancellationTokenSource_0.Token, true, null);
	}

	// Token: 0x0600948A RID: 38026 RVA: 0x001DB4B1 File Offset: 0x001D96B1
	public void StopKeepAlive()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		this.CancellationTokenSource_0 = null;
	}

	// Token: 0x0600948B RID: 38027 RVA: 0x001DB4CB File Offset: 0x001D96CB
	public virtual void vmethod_0(EBackendErrorCode errorCode, string errorMessage)
	{
		Action<EBackendErrorCode, string> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(errorCode, errorMessage);
	}

	// Token: 0x0600948C RID: 38028 RVA: 0x001DB4DF File Offset: 0x001D96DF
	public void method_32(ERequestErrorHandlingResult handlingResult)
	{
		if (!base.Destroyed && handlingResult == ERequestErrorHandlingResult.Critical)
		{
			this.StopKeepAlive();
		}
	}

	// Token: 0x0600948D RID: 38029 RVA: 0x001DB4F3 File Offset: 0x001D96F3
	public void ReadEncyclopedia(string[] ids, Callback callback)
	{
		this.method_13(new Class45<string, string[]>("ReadEncyclopedia", ids), callback);
	}

	// Token: 0x0600948E RID: 38030
	public abstract Task<IResult> RequestBuilds();

	// Token: 0x0600948F RID: 38031
	public abstract Task<IResult> SaveMagBuild(MagazineBuildPresetClass preset);

	// Token: 0x06009490 RID: 38032
	public abstract Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItemsDataClass[] items);

	// Token: 0x06009491 RID: 38033
	public abstract Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItemsDataClass[] items);

	// Token: 0x06009492 RID: 38034
	public abstract Task<IResult> RemoveBuild(MongoID id);

	// Token: 0x06009493 RID: 38035 RVA: 0x004BBA10 File Offset: 0x004B9C10
	public Task SendMetricsJson(string output, string error)
	{
		return base.method_4(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/putHWMetrics",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			Params = new Class46<string, string>(output, error)
		});
	}

	// Token: 0x06009494 RID: 38036 RVA: 0x004BBA70 File Offset: 0x004B9C70
	public virtual Task Destroy()
	{
		ProfileEndpointFactoryAbstractClass.Struct479 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ProfileEndpointFactoryAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ProfileEndpointFactoryAbstractClass.Struct479>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009495 RID: 38037 RVA: 0x001DB507 File Offset: 0x001D9707
	[CompilerGenerated]
	public bool method_33(ProfileStatusClass status)
	{
		return status.profileid == this.Profile.Id;
	}

	// Token: 0x06009496 RID: 38038 RVA: 0x004BBAB4 File Offset: 0x004B9CB4
	[CompilerGenerated]
	public bool method_34(Profile p)
	{
		return p.Id == this.Profile.PetId;
	}

	// Token: 0x06009497 RID: 38039 RVA: 0x001DB51F File Offset: 0x001D971F
	[CompilerGenerated]
	public bool method_35(ref ProfileEndpointFactoryAbstractClass.Struct476 struct476_0)
	{
		return this.method_25(struct476_0.isPet) && this.method_26() && this.Callback_0 == null;
	}

	// Token: 0x04007B6B RID: 31595
	[NonSerialized]
	public const string String_2 = "Trading/InsufficientNumberOfItemsInStock{}{}";

	// Token: 0x04007B6C RID: 31596
	[NonSerialized]
	public const string String_3 = "Error: Inventory queue failed on the following commands";

	// Token: 0x04007B6D RID: 31597
	[NonSerialized]
	public const string String_4 = "Item is out of stock";

	// Token: 0x04007B6E RID: 31598
	[NonSerialized]
	public const string String_5 = "Request error: 1503 - Offer not found 1503";

	// Token: 0x04007B6F RID: 31599
	[NonSerialized]
	public const string String_6 = "Warnings/Inventory/ExaminationFailed";

	// Token: 0x04007B70 RID: 31600
	[NonSerialized]
	public const string String_7 = "Price changed error";

	// Token: 0x04007B71 RID: 31601
	[NonSerialized]
	public const string String_8 = "Warnings/Inventory/NotEnoughSpaceInStash";

	// Token: 0x04007B72 RID: 31602
	[CompilerGenerated]
	private Action<int, string> action_0;

	// Token: 0x04007B73 RID: 31603
	[CompilerGenerated]
	private Action<IInventoryWarning> action_1;

	// Token: 0x04007B74 RID: 31604
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04007B75 RID: 31605
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007B76 RID: 31606
	[NonSerialized]
	public ProfileEndpointFactoryAbstractClass.Class397 Class397_0 = new ProfileEndpointFactoryAbstractClass.Class397();

	// Token: 0x04007B77 RID: 31607
	[NonSerialized]
	public Queue<ProfileEndpointFactoryAbstractClass.Class1547> Queue_0 = new Queue<ProfileEndpointFactoryAbstractClass.Class1547>();

	// Token: 0x04007B78 RID: 31608
	[NonSerialized]
	public ProfileEndpointFactoryAbstractClass.Class1547 Class1547_0;

	// Token: 0x04007B79 RID: 31609
	[NonSerialized]
	public List<object> List_0 = new List<object>();

	// Token: 0x04007B7A RID: 31610
	[NonSerialized]
	public TaskCompletionSource<object> TaskCompletionSource_0;

	// Token: 0x04007B7B RID: 31611
	[NonSerialized]
	public GInterface220 Ginterface220_0;

	// Token: 0x04007B7C RID: 31612
	[NonSerialized]
	public Dictionary<string, GInterface219> Dictionary_0 = new Dictionary<string, GInterface219>();

	// Token: 0x04007B7D RID: 31613
	[CompilerGenerated]
	[NonSerialized]
	public Action<string> Action_3;

	// Token: 0x04007B7E RID: 31614
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007B7F RID: 31615
	[CompilerGenerated]
	[NonSerialized]
	public EOperationQueueStatus EoperationQueueStatus_0;

	// Token: 0x04007B80 RID: 31616
	[CompilerGenerated]
	private Action<EBackendErrorCode, string> action_4;

	// Token: 0x04007B81 RID: 31617
	[NonSerialized]
	public GClass1392 Gclass1392_0;

	// Token: 0x04007B82 RID: 31618
	[NonSerialized]
	public new DateTime DateTime_0;

	// Token: 0x04007B83 RID: 31619
	[NonSerialized]
	public Task Task_0;

	// Token: 0x04007B84 RID: 31620
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04007B85 RID: 31621
	[NonSerialized]
	public int Int_1;

	// Token: 0x04007B86 RID: 31622
	[NonSerialized]
	public Dictionary<string, HashSet<EReportType>> Dictionary_1 = new Dictionary<string, HashSet<EReportType>>();

	// Token: 0x04007B87 RID: 31623
	[NonSerialized]
	public Callback<ProfileStatusClass[]> Callback_0;

	// Token: 0x04007B88 RID: 31624
	[NonSerialized]
	public Callback<GClass1398> Callback_1;

	// Token: 0x04007B89 RID: 31625
	[NonSerialized]
	public Callback Callback_2;

	// Token: 0x04007B8A RID: 31626
	[NonSerialized]
	public List<TraderClass> List_1 = new List<TraderClass>();

	// Token: 0x04007B8B RID: 31627
	[CompilerGenerated]
	[NonSerialized]
	public ESessionMode EsessionMode_0;

	// Token: 0x04007B8C RID: 31628
	[CompilerGenerated]
	[NonSerialized]
	public BindableEvent BindableEvent_0;

	// Token: 0x04007B8D RID: 31629
	[CompilerGenerated]
	[NonSerialized]
	public Profile[] Profile_0;

	// Token: 0x04007B8E RID: 31630
	[NonSerialized]
	public Profile Profile_1;

	// Token: 0x04007B8F RID: 31631
	[CompilerGenerated]
	[NonSerialized]
	public SessionCountersClass SessionCountersClass;

	// Token: 0x04007B90 RID: 31632
	[CompilerGenerated]
	[NonSerialized]
	public ProfileStatusClass[] Gclass2188_0;

	// Token: 0x04007B91 RID: 31633
	[CompilerGenerated]
	[NonSerialized]
	public BackendConfigClass BackendConfigClass;

	// Token: 0x04007B92 RID: 31634
	[CompilerGenerated]
	[NonSerialized]
	public SocialNetworkClass SocialNetworkClass;

	// Token: 0x04007B93 RID: 31635
	[CompilerGenerated]
	[NonSerialized]
	public ChatServerClass[] Gclass1050_0;

	// Token: 0x04007B94 RID: 31636
	[CompilerGenerated]
	[NonSerialized]
	public GameServerClass[] Gclass1380_0;

	// Token: 0x04007B95 RID: 31637
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04007B96 RID: 31638
	[CompilerGenerated]
	[NonSerialized]
	public LastPlayerStateClass LastPlayerStateClass;

	// Token: 0x04007B97 RID: 31639
	[CompilerGenerated]
	[NonSerialized]
	public long Long_0;

	// Token: 0x04007B98 RID: 31640
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04007B99 RID: 31641
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<EGame, bool> Dictionary_2;

	// Token: 0x04007B9A RID: 31642
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04007B9B RID: 31643
	[CompilerGenerated]
	[NonSerialized]
	public InsuranceCompanyClass InsuranceCompanyClass;

	// Token: 0x02002B43 RID: 11075
	[Serializable]
	public class QueueData
	{
		// Token: 0x0400F595 RID: 62869
		[JsonProperty("profileChanges")]
		public Dictionary<string, ProfileChangesPocoClass> ProfileChanges;

		// Token: 0x0400F596 RID: 62870
		[JsonProperty("warnings")]
		public ProfileEndpointFactoryAbstractClass.InventoryWarning[] InventoryWarnings;
	}

	// Token: 0x02002B44 RID: 11076
	[Serializable]
	public class InventoryWarning : IInventoryWarning
	{
		// Token: 0x1700303E RID: 12350
		// (get) Token: 0x06012D37 RID: 77111 RVA: 0x002449EA File Offset: 0x00242BEA
		// (set) Token: 0x06012D38 RID: 77112 RVA: 0x002449F2 File Offset: 0x00242BF2
		[JsonProperty("index")]
		public int RequestIndex { get; set; }

		// Token: 0x1700303F RID: 12351
		// (get) Token: 0x06012D39 RID: 77113 RVA: 0x002449FB File Offset: 0x00242BFB
		// (set) Token: 0x06012D3A RID: 77114 RVA: 0x00244A03 File Offset: 0x00242C03
		[JsonProperty("errmsg")]
		public string ErrorMessage { get; set; }

		// Token: 0x17003040 RID: 12352
		// (get) Token: 0x06012D3B RID: 77115 RVA: 0x00244A0C File Offset: 0x00242C0C
		// (set) Token: 0x06012D3C RID: 77116 RVA: 0x00244A14 File Offset: 0x00242C14
		[JsonProperty("code")]
		public string ErrorCode { get; set; }

		// Token: 0x17003041 RID: 12353
		// (get) Token: 0x06012D3D RID: 77117 RVA: 0x006A1878 File Offset: 0x0069FA78
		public int ErrorCode
		{
			get
			{
				int result;
				if (!int.TryParse(this.ErrorCode, out result))
				{
					return 0;
				}
				return result;
			}
		}

		// Token: 0x17003042 RID: 12354
		// (set) Token: 0x06012D3E RID: 77118 RVA: 0x00244A1D File Offset: 0x00242C1D
		[JsonProperty("msg")]
		public string String_0
		{
			set
			{
				this.ErrorMessage = value;
			}
		}

		// Token: 0x06012D3F RID: 77119 RVA: 0x006A1898 File Offset: 0x0069FA98
		public bool TryGetMessage(out string header, out string description)
		{
			header = this.ErrorCode;
			EBackendErrorCode ebackendErrorCode;
			if (!GClass1810.TryParse(this.ErrorCode, out ebackendErrorCode))
			{
				string errorMessage = this.ErrorMessage;
				string text;
				if (errorMessage != null)
				{
					if ((text = errorMessage.Localized(null)) != null)
					{
						goto IL_35;
					}
				}
				text = this.ErrorCode;
				IL_35:
				description = text;
				return true;
			}
			if (ebackendErrorCode <= EBackendErrorCode.OfferNotFound)
			{
				if (ebackendErrorCode <= EBackendErrorCode.PriceChanged)
				{
					if (ebackendErrorCode == EBackendErrorCode.NoRoomInStash)
					{
						header = "no_free_space_title".Localized(null);
						description = "no_free_space_message".Localized(null);
						return true;
					}
					if (ebackendErrorCode == EBackendErrorCode.PriceChanged)
					{
						description = "Price changed error".Localized(null);
						return true;
					}
				}
				else
				{
					if (ebackendErrorCode == EBackendErrorCode.TraderDisabled)
					{
						description = "TraderError/TraderDisabled".Localized(null);
						return true;
					}
					if (ebackendErrorCode == EBackendErrorCode.OfferNotFound)
					{
						description = "Request error: 1503 - Offer not found 1503".Localized(null);
						return true;
					}
				}
			}
			else if (ebackendErrorCode <= EBackendErrorCode.InsufficientNumberInStock)
			{
				if (ebackendErrorCode == EBackendErrorCode.NotEnoughSpace)
				{
					description = "Warnings/Inventory/NotEnoughSpaceInStash".Localized(null);
					return true;
				}
				if (ebackendErrorCode == EBackendErrorCode.InsufficientNumberInStock)
				{
					description = this.Data.ParseJsonTo(Array.Empty<JsonConverter>()).LocalizedMessage;
					return true;
				}
			}
			else
			{
				if (ebackendErrorCode == EBackendErrorCode.IncorrectClientPrice)
				{
					description = "";
					return false;
				}
				if (ebackendErrorCode == EBackendErrorCode.ExaminationFailed)
				{
					description = "Warnings/Inventory/ExaminationFailed".Localized(null);
					return true;
				}
			}
			description = (string.IsNullOrEmpty(this.ErrorMessage) ? ebackendErrorCode.Localized(EStringCase.None) : this.ErrorMessage.Localized(null));
			return true;
		}

		// Token: 0x06012D40 RID: 77120 RVA: 0x006A1A00 File Offset: 0x0069FC00
		public IResult ToResult()
		{
			if (string.IsNullOrEmpty(this.ErrorMessage) && string.IsNullOrEmpty(this.ErrorCode))
			{
				return SuccessfulResult.New;
			}
			return new FailedResult(this.ErrorMessage, GClass1810.GetIntCode(this.ErrorCode));
		}

		// Token: 0x0400F59A RID: 62874
		[JsonProperty("data")]
		public GClass846 Data;

		// Token: 0x02003A65 RID: 14949
		[Serializable]
		public struct InsufficientNumberOfItemsData
		{
			// Token: 0x17003557 RID: 13655
			// (get) Token: 0x0601606F RID: 90223 RVA: 0x00268CA0 File Offset: 0x00266EA0
			public string LocalizedMessage
			{
				get
				{
					if (this.ActualCount <= 0)
					{
						return "Item is out of stock".Localized(null);
					}
					return string.Format("Trading/InsufficientNumberOfItemsInStock{}{}".Localized(null), this.RequestedCount, this.ActualCount);
				}
			}

			// Token: 0x04012B0F RID: 76559
			[JsonProperty("itemId")]
			public string ItemId;

			// Token: 0x04012B10 RID: 76560
			[JsonProperty("requestedCount")]
			public int RequestedCount;

			// Token: 0x04012B11 RID: 76561
			[JsonProperty("actualCount")]
			public int ActualCount;
		}

		// Token: 0x02003A66 RID: 14950
		[Serializable]
		public struct IncorrectClientPriceData
		{
			// Token: 0x17003558 RID: 13656
			// (get) Token: 0x06016070 RID: 90224 RVA: 0x00268CDD File Offset: 0x00266EDD
			// (set) Token: 0x06016071 RID: 90225 RVA: 0x00268CE5 File Offset: 0x00266EE5
			[JsonProperty("traderCurrency")]
			public string TraderCurrencyId { readonly get; set; }

			// Token: 0x17003559 RID: 13657
			// (get) Token: 0x06016072 RID: 90226 RVA: 0x00268CEE File Offset: 0x00266EEE
			// (set) Token: 0x06016073 RID: 90227 RVA: 0x00268CF6 File Offset: 0x00266EF6
			[JsonProperty("requestedCount")]
			public int RequestedCount { readonly get; set; }

			// Token: 0x1700355A RID: 13658
			// (get) Token: 0x06016074 RID: 90228 RVA: 0x00268CFF File Offset: 0x00266EFF
			// (set) Token: 0x06016075 RID: 90229 RVA: 0x00268D07 File Offset: 0x00266F07
			[JsonProperty("actualCount")]
			public int ActualCount { readonly get; set; }

			// Token: 0x1700355B RID: 13659
			// (get) Token: 0x06016076 RID: 90230 RVA: 0x00736874 File Offset: 0x00734A74
			public string LocalizedMessage
			{
				get
				{
					ECurrencyType currencyTypeById = GClass3130.GetCurrencyTypeById(this.TraderCurrencyId);
					return string.Format("Trading/IncorrectClientPrice{0}{1}".Localized(null), string.Format("Backend price: {0} {1}", this.RequestedCount, currencyTypeById), string.Format("Client price: {0} {1}", this.ActualCount, currencyTypeById));
				}
			}

			// Token: 0x04012B12 RID: 76562
			[NonSerialized]
			public const string INCORRECT_CLIENT_PRICE = "Trading/IncorrectClientPrice{0}{1}";
		}
	}

	// Token: 0x02002B45 RID: 11077
	public class Class1548 : ProfileEndpointFactoryAbstractClass.Class1547
	{
		// Token: 0x0400F59B RID: 62875
		public Callback Callback;

		// Token: 0x0400F59C RID: 62876
		public Action<Callback> Execute;
	}

	// Token: 0x02002B46 RID: 11078
	public class Class1549 : ProfileEndpointFactoryAbstractClass.Class1547
	{
		// Token: 0x0400F59D RID: 62877
		public Callback Callback;
	}

	// Token: 0x02002B47 RID: 11079
	public class Class397 : LoggerClass
	{
		// Token: 0x06012D44 RID: 77124 RVA: 0x00244A3E File Offset: 0x00242C3E
		public Class397() : base("backend_queue", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002B48 RID: 11080
	public class Class1547
	{
		// Token: 0x06012D45 RID: 77125 RVA: 0x00244A4D File Offset: 0x00242C4D
		public override string ToString()
		{
			return string.Format("{0} (hash: {1})", this.Operation, this.GetHashCode());
		}

		// Token: 0x0400F59E RID: 62878
		public object Operation;
	}

	// Token: 0x02002B49 RID: 11081
	[CompilerGenerated]
	[Serializable]
	public class Class1550
	{
		// Token: 0x06012D49 RID: 77129 RVA: 0x00244A86 File Offset: 0x00242C86
		public void method_0(Callback operationCallback)
		{
			operationCallback.Succeed();
		}

		// Token: 0x06012D4A RID: 77130 RVA: 0x00244A8E File Offset: 0x00242C8E
		public bool method_1(TraderClass trader)
		{
			return trader.Info.Available;
		}

		// Token: 0x06012D4B RID: 77131 RVA: 0x00244A9B File Offset: 0x00242C9B
		public bool method_2(TraderClass trader)
		{
			return trader.Info.Available && trader.Settings.Insurance.Availability;
		}

		// Token: 0x06012D4C RID: 77132 RVA: 0x00244ABC File Offset: 0x00242CBC
		public bool method_3(TraderClass trader)
		{
			return trader.Info.Available && trader.Settings.Repair.Availability;
		}

		// Token: 0x06012D4D RID: 77133 RVA: 0x00244ADD File Offset: 0x00242CDD
		public bool method_4(TraderClass trader)
		{
			return trader.Info.Available && trader.Settings.Medic;
		}

		// Token: 0x06012D4E RID: 77134 RVA: 0x00244AF9 File Offset: 0x00242CF9
		public Class9<string, int> method_5(TradingItemReference item)
		{
			return new Class9<string, int>(item.Item.Id, item.Count);
		}

		// Token: 0x06012D4F RID: 77135 RVA: 0x00244B11 File Offset: 0x00242D11
		public Class11<string, int, int> method_6(TradingItemReference item)
		{
			return new Class11<string, int, int>(item.Item.Id.Substring(0, 24), item.Count, item.SchemeId);
		}

		// Token: 0x06012D50 RID: 77136 RVA: 0x00244B37 File Offset: 0x00242D37
		public void method_7(IResult error)
		{
		}

		// Token: 0x06012D51 RID: 77137 RVA: 0x00244B39 File Offset: 0x00242D39
		public void method_8(IResult error)
		{
		}

		// Token: 0x06012D52 RID: 77138 RVA: 0x00244B3B File Offset: 0x00242D3B
		public int method_9(WaveInfoClass x)
		{
			return x.Limit;
		}

		// Token: 0x06012D53 RID: 77139 RVA: 0x00244B43 File Offset: 0x00242D43
		public Profile method_10(CompleteProfileDescriptorClass descriptor)
		{
			return new Profile(descriptor);
		}

		// Token: 0x0400F59F RID: 62879
		public static readonly ProfileEndpointFactoryAbstractClass.Class1550 class1550_0 = new ProfileEndpointFactoryAbstractClass.Class1550();

		// Token: 0x0400F5A0 RID: 62880
		public static Action<Callback> action_0;

		// Token: 0x0400F5A1 RID: 62881
		public static Func<TraderClass, bool> func_0;

		// Token: 0x0400F5A2 RID: 62882
		public static Func<TraderClass, bool> func_1;

		// Token: 0x0400F5A3 RID: 62883
		public static Func<TraderClass, bool> func_2;

		// Token: 0x0400F5A4 RID: 62884
		public static Func<TraderClass, bool> func_3;

		// Token: 0x0400F5A5 RID: 62885
		public static Func<TradingItemReference, Class9<string, int>> func_4;

		// Token: 0x0400F5A6 RID: 62886
		public static Func<TradingItemReference, Class11<string, int, int>> func_5;

		// Token: 0x0400F5A7 RID: 62887
		public static Callback callback_0;

		// Token: 0x0400F5A8 RID: 62888
		public static Callback callback_1;

		// Token: 0x0400F5A9 RID: 62889
		public static Func<WaveInfoClass, int> func_6;

		// Token: 0x0400F5AA RID: 62890
		public static Func<CompleteProfileDescriptorClass, Profile> func_7;
	}

	// Token: 0x02002B4A RID: 11082
	[CompilerGenerated]
	public class Class1551
	{
		// Token: 0x06012D55 RID: 77141 RVA: 0x00244B53 File Offset: 0x00242D53
		public bool method_0(TraderClass trader)
		{
			return trader.Id == this.traderId;
		}

		// Token: 0x0400F5AB RID: 62891
		public string traderId;
	}

	// Token: 0x02002B4B RID: 11083
	[CompilerGenerated]
	public class Class1552
	{
		// Token: 0x06012D57 RID: 77143 RVA: 0x00244B6E File Offset: 0x00242D6E
		public void method_0(Result<SupplyData> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F5AC RID: 62892
		public TaskCompletionSource<Result<SupplyData>> taskSource;
	}

	// Token: 0x02002B4C RID: 11084
	[CompilerGenerated]
	public class Class1553
	{
		// Token: 0x06012D59 RID: 77145 RVA: 0x00244B84 File Offset: 0x00242D84
		public void method_0(Result<TraderAssortment> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F5AD RID: 62893
		public TaskCompletionSource<Result<TraderAssortment>> taskSource;
	}

	// Token: 0x02002B4D RID: 11085
	[CompilerGenerated]
	public class Class1554
	{
		// Token: 0x06012D5B RID: 77147 RVA: 0x00244B9A File Offset: 0x00242D9A
		public void method_0(Result<GClass1386> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F5AE RID: 62894
		public TaskCompletionSource<Result<GClass1386>> taskSource;
	}

	// Token: 0x02002B4E RID: 11086
	[CompilerGenerated]
	public class Class1555
	{
		// Token: 0x06012D5D RID: 77149 RVA: 0x00244BB0 File Offset: 0x00242DB0
		public void method_0(Result<GClass1386> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F5AF RID: 62895
		public TaskCompletionSource<Result<GClass1386>> taskSource;
	}

	// Token: 0x02002B4F RID: 11087
	[CompilerGenerated]
	public class Class1556
	{
		// Token: 0x06012D5F RID: 77151 RVA: 0x00244BC6 File Offset: 0x00242DC6
		public void method_0(IResult result)
		{
			this.taskCompletionSource.SetResult(result);
		}

		// Token: 0x0400F5B0 RID: 62896
		public TaskCompletionSource<IResult> taskCompletionSource;
	}

	// Token: 0x02002B50 RID: 11088
	[CompilerGenerated]
	public class Class1557
	{
		// Token: 0x06012D61 RID: 77153 RVA: 0x00244BDC File Offset: 0x00242DDC
		public void method_0(Result<GClass2187> result)
		{
			this.ProfileEndpointFactoryAbstractClass.method_22(this.isPet, result);
		}

		// Token: 0x0400F5B1 RID: 62897
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5B2 RID: 62898
		public bool isPet;
	}

	// Token: 0x02002B51 RID: 11089
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct476
	{
		// Token: 0x0400F5B3 RID: 62899
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5B4 RID: 62900
		public bool isPet;
	}

	// Token: 0x02002B52 RID: 11090
	[CompilerGenerated]
	public class Class1558
	{
		// Token: 0x06012D63 RID: 77155 RVA: 0x00244BF8 File Offset: 0x00242DF8
		public bool method_0(ProfileStatusClass status)
		{
			return status.profileid == this.profile.Id;
		}

		// Token: 0x0400F5B5 RID: 62901
		public Profile profile;
	}

	// Token: 0x02002B53 RID: 11091
	[CompilerGenerated]
	public class Class1559
	{
		// Token: 0x06012D65 RID: 77157 RVA: 0x006A1A48 File Offset: 0x0069FC48
		public void method_0(Result<MetricsConfigClass> result)
		{
			MetricsConfigClass value = result.Failed ? new MetricsConfigClass() : result.Value;
			this.completionSource.SetFromRequestResult(value);
		}

		// Token: 0x0400F5B6 RID: 62902
		public TaskCompletionSource<MetricsConfigClass> completionSource;
	}

	// Token: 0x02002B54 RID: 11092
	[CompilerGenerated]
	public class Class1560
	{
		// Token: 0x06012D67 RID: 77159 RVA: 0x00244C20 File Offset: 0x00242E20
		public void method_0(IResult result)
		{
			this.source.SetResult(result);
		}

		// Token: 0x0400F5B7 RID: 62903
		public TaskCompletionSource<IResult> source;
	}

	// Token: 0x02002B55 RID: 11093
	[CompilerGenerated]
	public class Class1561
	{
		// Token: 0x06012D69 RID: 77161 RVA: 0x006A1A80 File Offset: 0x0069FC80
		public void method_0(Result<GClass786> status)
		{
			if (string.IsNullOrEmpty(status.Error))
			{
				IEnumerable<Profile> allProfiles = this.ProfileEndpointFactoryAbstractClass.AllProfiles;
				Func<Profile, bool> predicate;
				if ((predicate = this.func_0) == null)
				{
					predicate = (this.func_0 = new Func<Profile, bool>(this.method_1));
				}
				Profile profile = allProfiles.SingleOrDefault(predicate);
				if (profile != null)
				{
					profile.Info.Nickname = this.nick;
				}
			}
			this.callback(status);
		}

		// Token: 0x06012D6A RID: 77162 RVA: 0x00244C36 File Offset: 0x00242E36
		public bool method_1(Profile value)
		{
			return value.Id == this.profileId;
		}

		// Token: 0x0400F5B8 RID: 62904
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5B9 RID: 62905
		public string profileId;

		// Token: 0x0400F5BA RID: 62906
		public string nick;

		// Token: 0x0400F5BB RID: 62907
		public Callback<GClass786> callback;

		// Token: 0x0400F5BC RID: 62908
		public Func<Profile, bool> func_0;
	}

	// Token: 0x02002B56 RID: 11094
	[CompilerGenerated]
	public class Class1562
	{
		// Token: 0x06012D6C RID: 77164 RVA: 0x00244C51 File Offset: 0x00242E51
		public void method_0(Result<GClass1398> result)
		{
			if (result.Failed && result.Error == "aborted")
			{
				this.completionSource.SetException(new OperationCanceledException());
				return;
			}
			this.completionSource.SetFromRequestResult(result);
		}

		// Token: 0x0400F5BD RID: 62909
		public TaskCompletionSource<GClass1398> completionSource;
	}

	// Token: 0x02002B57 RID: 11095
	[CompilerGenerated]
	public class Class1563
	{
		// Token: 0x06012D6E RID: 77166 RVA: 0x00244C94 File Offset: 0x00242E94
		public void method_0(IResult result)
		{
			this.source.SetResult(result);
			if (result.Succeed)
			{
				this.ProfileEndpointFactoryAbstractClass.method_21(this.isPet);
			}
		}

		// Token: 0x0400F5BE RID: 62910
		public TaskCompletionSource<IResult> source;

		// Token: 0x0400F5BF RID: 62911
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5C0 RID: 62912
		public bool isPet;
	}

	// Token: 0x02002B58 RID: 11096
	[CompilerGenerated]
	public class Class1564
	{
		// Token: 0x06012D70 RID: 77168 RVA: 0x006A1AEC File Offset: 0x0069FCEC
		public void method_0(Result<GClass2187> result)
		{
			if (result.Succeed)
			{
				this.ProfileEndpointFactoryAbstractClass.Callback_1 = this.callback;
				this.ProfileEndpointFactoryAbstractClass.method_22(this.isPet, result);
				return;
			}
			this.callback(new Result<GClass1398>
			{
				Error = result.Error
			});
		}

		// Token: 0x0400F5C1 RID: 62913
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5C2 RID: 62914
		public Callback<GClass1398> callback;

		// Token: 0x0400F5C3 RID: 62915
		public bool isPet;
	}

	// Token: 0x02002B59 RID: 11097
	[CompilerGenerated]
	public class Class1565
	{
		// Token: 0x06012D72 RID: 77170 RVA: 0x00244CCB File Offset: 0x00242ECB
		public void method_0(IResult result)
		{
			if (!result.Failed)
			{
				this.ProfileEndpointFactoryAbstractClass.Callback_2 = this.callback;
				this.ProfileEndpointFactoryAbstractClass.method_21(this.isPet);
				return;
			}
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x0400F5C4 RID: 62916
		public Callback callback;

		// Token: 0x0400F5C5 RID: 62917
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5C6 RID: 62918
		public bool isPet;
	}

	// Token: 0x02002B5A RID: 11098
	[CompilerGenerated]
	public class Class1566
	{
		// Token: 0x06012D74 RID: 77172 RVA: 0x00244D11 File Offset: 0x00242F11
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				this.ProfileEndpointFactoryAbstractClass.method_31(this.id, this.reportType);
			}
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x0400F5C7 RID: 62919
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5C8 RID: 62920
		public string id;

		// Token: 0x0400F5C9 RID: 62921
		public EReportType reportType;

		// Token: 0x0400F5CA RID: 62922
		public Callback callback;
	}

	// Token: 0x02002B5B RID: 11099
	[CompilerGenerated]
	public class Class1567
	{
		// Token: 0x06012D76 RID: 77174 RVA: 0x00244D4B File Offset: 0x00242F4B
		public void method_0(Result<ChatServerClass[]> result)
		{
			this.ProfileEndpointFactoryAbstractClass.ChatServers = result.Value;
			this.callback(result);
		}

		// Token: 0x0400F5CB RID: 62923
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5CC RID: 62924
		public Callback<ChatServerClass[]> callback;
	}

	// Token: 0x02002B5C RID: 11100
	[CompilerGenerated]
	public class Class1568
	{
		// Token: 0x06012D78 RID: 77176 RVA: 0x006A1B48 File Offset: 0x0069FD48
		public void method_0(IResult executeResult)
		{
			Callback callback = this.queuedOperation.Callback;
			if (callback != null)
			{
				callback(executeResult);
			}
			if (executeResult.Succeed)
			{
				this.ProfileEndpointFactoryAbstractClass.List_0.Add(this.queuedOperation.Operation);
				this.ProfileEndpointFactoryAbstractClass.Class397_0.LogDebug("Added {0} to unsent command, new count: {1}", new object[]
				{
					this.queuedOperation,
					this.ProfileEndpointFactoryAbstractClass.List_0.Count
				});
			}
			this.ProfileEndpointFactoryAbstractClass.method_12();
		}

		// Token: 0x0400F5CD RID: 62925
		public ProfileEndpointFactoryAbstractClass.Class1548 queuedOperation;

		// Token: 0x0400F5CE RID: 62926
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;
	}

	// Token: 0x02002B5D RID: 11101
	[CompilerGenerated]
	public class Class1569
	{
		// Token: 0x06012D7A RID: 77178 RVA: 0x006A1BD8 File Offset: 0x0069FDD8
		public void method_0()
		{
			switch (this.ProfileEndpointFactoryAbstractClass.QueueStatus)
			{
			case EOperationQueueStatus.Idle:
				this.ProfileEndpointFactoryAbstractClass.Event_0 -= this.method_0;
				this.taskSource.Succeed();
				return;
			case EOperationQueueStatus.AwaitingResponse:
				return;
			case EOperationQueueStatus.Error:
				this.ProfileEndpointFactoryAbstractClass.Event_0 -= this.method_0;
				this.taskSource.Fail("Error", 0);
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0400F5CF RID: 62927
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5D0 RID: 62928
		public TaskCompletionSource<IResult> taskSource;
	}

	// Token: 0x02002B5E RID: 11102
	[CompilerGenerated]
	public class Class1570
	{
		// Token: 0x06012D7C RID: 77180 RVA: 0x00244D83 File Offset: 0x00242F83
		public void method_0(Result<ProfileEndpointFactoryAbstractClass.QueueData> result)
		{
			this.ProfileEndpointFactoryAbstractClass.method_17(this.commandsToSend, result);
		}

		// Token: 0x0400F5D1 RID: 62929
		public ProfileEndpointFactoryAbstractClass ProfileEndpointFactoryAbstractClass;

		// Token: 0x0400F5D2 RID: 62930
		public object[] commandsToSend;
	}

	// Token: 0x02002B5F RID: 11103
	[CompilerGenerated]
	public class Class1571
	{
		// Token: 0x06012D7E RID: 77182 RVA: 0x00244D9F File Offset: 0x00242F9F
		public bool method_0(ProfileEndpointFactoryAbstractClass.InventoryWarning warning)
		{
			return warning.RequestIndex == this.commandsToSend.Length - 1;
		}

		// Token: 0x0400F5D3 RID: 62931
		public object[] commandsToSend;
	}

	// Token: 0x02002B60 RID: 11104
	[CompilerGenerated]
	public class Class1572
	{
		// Token: 0x06012D80 RID: 77184 RVA: 0x00244DBB File Offset: 0x00242FBB
		public bool method_0(ProfileStatusClass status)
		{
			return status.profileid == this.profile.Id;
		}

		// Token: 0x0400F5D4 RID: 62932
		public Profile profile;
	}
}
