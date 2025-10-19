using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.UI.Screens;
using UnityEngine;

// Token: 0x0200122D RID: 4653
public abstract class GClass2308<T> : Operation where T : IBackEndSession
{
	// Token: 0x06009266 RID: 37478 RVA: 0x004B4478 File Offset: 0x004B2678
	public void method_0()
	{
		this.Ginterface480_0 = this.GetLoginScreenController(this.Login_0.email, this.Login_0.password, this.Login_0.toggle);
		this.Ginterface480_0.OnRestore += this.method_5;
		this.Ginterface480_0.OnLogin += this.method_1;
		this.Ginterface480_0.ShowScreen(EScreenState.Root);
		this.Ginterface480_0.QueueScreen.HideGameObject();
	}

	// Token: 0x06009267 RID: 37479
	public abstract GInterface480 GetLoginScreenController(string login, string password, bool savePassword);

	// Token: 0x06009268 RID: 37480 RVA: 0x001D9FA1 File Offset: 0x001D81A1
	public void method_1(string login, string password, bool saveToggle, Action<string, double> setError)
	{
		this.method_2(login, password, saveToggle, setError).HandleExceptions();
	}

	// Token: 0x06009269 RID: 37481 RVA: 0x004B44FC File Offset: 0x004B26FC
	public Task method_2(string login, string password, bool saveToggle, Action<string, double> setError)
	{
		GClass2308<T>.Struct428 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2308_0 = this;
		@struct.login = login;
		@struct.password = password;
		@struct.saveToggle = saveToggle;
		@struct.setError = setError;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2308<T>.Struct428>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600926A RID: 37482 RVA: 0x004B4560 File Offset: 0x004B2760
	public void method_3(Action<string, double> setError, Result<GClass903> result)
	{
		if (result.Succeed)
		{
			setError(string.Empty, 0.0);
			EFTDateTimeClass.SetServerTime(result.Value.UtcTime);
			this.Succeed = true;
			return;
		}
		if (!EBackendErrorCode.NeedAuthorizationCode.EqualsToInt(result.ErrorCode) && !EBackendErrorCode.WrongAuthorizationCode.EqualsToInt(result.ErrorCode))
		{
			string error = result.Error;
			GClass903 value = result.Value;
			setError(error, (value != null) ? value.BanTime : 0.0);
			return;
		}
		this.method_4();
	}

	// Token: 0x0600926B RID: 37483 RVA: 0x004B45F8 File Offset: 0x004B27F8
	public void method_4()
	{
		GClass2308<T>.Class1515 @class = new GClass2308<T>.Class1515();
		@class.gclass2308_0 = this;
		@class.validateDeviceIdScreenController = this.GetLoginScreenController();
		@class.validateDeviceIdScreenController.ShowScreen(EScreenState.Queued);
		@class.validateDeviceIdScreenController.OnValidateDeviceId += @class.method_0;
	}

	// Token: 0x0600926C RID: 37484
	public abstract GInterface491 GetLoginScreenController();

	// Token: 0x0600926D RID: 37485 RVA: 0x001D9FB3 File Offset: 0x001D81B3
	public void method_5()
	{
		Debug.LogError("Not Implemented");
	}

	// Token: 0x0600926E RID: 37486 RVA: 0x001D9FBF File Offset: 0x001D81BF
	public GClass2308()
	{
	}

	// Token: 0x04007A28 RID: 31272
	[NonSerialized]
	public IBackendInterface<T> Ginterface36_0;

	// Token: 0x04007A29 RID: 31273
	[NonSerialized]
	public Login Login_0;

	// Token: 0x04007A2A RID: 31274
	[NonSerialized]
	public GInterface480 Ginterface480_0;

	// Token: 0x02002AFC RID: 11004
	[CompilerGenerated]
	public class Class1515
	{
		// Token: 0x06012B84 RID: 76676 RVA: 0x0069B07C File Offset: 0x0069927C
		public void method_0(string activateCode)
		{
			IBackendInterface<T> ginterface36_ = this.gclass2308_0.Ginterface36_0;
			string email = this.gclass2308_0.Login_0.email;
			Callback onFinished;
			if ((onFinished = this.callback_0) == null)
			{
				onFinished = (this.callback_0 = new Callback(this.method_1));
			}
			ginterface36_.RegisterDevice(email, activateCode, onFinished);
		}

		// Token: 0x06012B85 RID: 76677 RVA: 0x00243A74 File Offset: 0x00241C74
		public void method_1(IResult result)
		{
			if (result.Succeed)
			{
				this.validateDeviceIdScreenController.CloseScreen();
				return;
			}
			this.validateDeviceIdScreenController.ErrorShow(result.Error);
		}

		// Token: 0x0400F412 RID: 62482
		public GClass2308<T> gclass2308_0;

		// Token: 0x0400F413 RID: 62483
		public GInterface491 validateDeviceIdScreenController;

		// Token: 0x0400F414 RID: 62484
		public Callback callback_0;
	}
}
