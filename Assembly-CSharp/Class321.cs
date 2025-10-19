using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x0200053F RID: 1343
public class Class321
{
	// Token: 0x17000783 RID: 1923
	// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x00193C9A File Offset: 0x00191E9A
	public WsWebSender Sender
	{
		get
		{
			return this.WsWebSender_0;
		}
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x003257D4 File Offset: 0x003239D4
	public Task EstablishConnectionToUrl(Struct36 connParams)
	{
		Class321.Struct39 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class321_0 = this;
		@struct.connParams = connParams;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class321.Struct39>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x00325820 File Offset: 0x00323A20
	public Task CloseConnection()
	{
		Class321.Struct38 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class321_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class321.Struct38>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BE5 RID: 11237 RVA: 0x00325864 File Offset: 0x00323A64
	public Task<T> SendRequest<T>(Class312 reqParams)
	{
		Class321.Struct40<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.class321_0 = this;
		@struct.reqParams = reqParams;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class321.Struct40<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x00193CA2 File Offset: 0x00191EA2
	public void AddNotificationToHandle(string notificationId, Action<string> action)
	{
		this.WsWebSender_0.AddNotificationToHandle(notificationId, action);
	}

	// Token: 0x06002BE7 RID: 11239 RVA: 0x00193CB1 File Offset: 0x00191EB1
	public void RemoveHandlingNotification(string notificationId)
	{
		this.WsWebSender_0.RemoveHandlingNotification(notificationId);
	}

	// Token: 0x06002BE8 RID: 11240 RVA: 0x003258B0 File Offset: 0x00323AB0
	public void SendNotification<T>(Class312 reqParams)
	{
		GClass655 requestJson = new GClass655
		{
			Method = reqParams.BackendMethod,
			@params = reqParams.Params,
			Id = "0"
		};
		this.WsWebSender_0.SendNotification(requestJson);
	}

	// Token: 0x040022FD RID: 8957
	[NonSerialized]
	public WsWebSender WsWebSender_0 = new WsWebSender();
}
