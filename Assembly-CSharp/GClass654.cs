using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x0200053B RID: 1339
public class GClass654 : IDisposable
{
	// Token: 0x1700077B RID: 1915
	// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x00193AFC File Offset: 0x00191CFC
	// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x00193B04 File Offset: 0x00191D04
	public GClass654.WsRequestStatus Status { get; set; }

	// Token: 0x1700077C RID: 1916
	// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x00193B0D File Offset: 0x00191D0D
	// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x00193B15 File Offset: 0x00191D15
	public GClass657 ResultResponse { get; set; }

	// Token: 0x1700077D RID: 1917
	// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x00193B1E File Offset: 0x00191D1E
	// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x00193B26 File Offset: 0x00191D26
	public Exception ResultException { get; set; }

	// Token: 0x1700077E RID: 1918
	// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x00193B2F File Offset: 0x00191D2F
	// (set) Token: 0x06002BCA RID: 11210 RVA: 0x00193B37 File Offset: 0x00191D37
	public bool ReceivingConfirmed { get; set; }

	// Token: 0x1700077F RID: 1919
	// (get) Token: 0x06002BCB RID: 11211 RVA: 0x00193B40 File Offset: 0x00191D40
	public bool IsFinished
	{
		get
		{
			return this.Status == GClass654.WsRequestStatus.FinishiedWithResponse || this.Status == GClass654.WsRequestStatus.FinishedWithException;
		}
	}

	// Token: 0x17000780 RID: 1920
	// (get) Token: 0x06002BCC RID: 11212 RVA: 0x00193B56 File Offset: 0x00191D56
	// (set) Token: 0x06002BCD RID: 11213 RVA: 0x00193B5E File Offset: 0x00191D5E
	public string RequestJsonText { get; set; }

	// Token: 0x17000781 RID: 1921
	// (get) Token: 0x06002BCE RID: 11214 RVA: 0x00193B67 File Offset: 0x00191D67
	public string RequestId
	{
		get
		{
			return this.Gclass655_0.Id;
		}
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x00193B74 File Offset: 0x00191D74
	public void Initialize(GClass655 json, int timeoutSec)
	{
		this.Gclass655_0 = json;
		this._timeoutSeconds = timeoutSec;
		this._creationTime = DateTime.Now;
		this.Status = GClass654.WsRequestStatus.InProgress;
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x00193B96 File Offset: 0x00191D96
	public void Dispose()
	{
		this.Gclass655_0 = null;
		this._timeoutSeconds = 0;
		this._creationTime = default(DateTime);
		this.Status = GClass654.WsRequestStatus.NonInitialized;
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x00325674 File Offset: 0x00323874
	public Task SerializeDataToTextAsync()
	{
		GClass654.Struct37 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass654_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass654.Struct37>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x003256B8 File Offset: 0x003238B8
	public bool CheckTimedOut()
	{
		return (DateTime.Now - this._creationTime).TotalSeconds > (double)this._timeoutSeconds;
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x00193BB9 File Offset: 0x00191DB9
	public void ConfirmReceiveFromServer()
	{
		this.ReceivingConfirmed = true;
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x00193BC2 File Offset: 0x00191DC2
	public void FinishWithResponse(GClass657 responseJson)
	{
		this.ResultResponse = responseJson;
		this.Status = GClass654.WsRequestStatus.FinishiedWithResponse;
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x00193BD2 File Offset: 0x00191DD2
	public void FinishWithException(Exception exc)
	{
		this.ResultException = exc;
		this.Status = GClass654.WsRequestStatus.FinishedWithException;
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x003256E8 File Offset: 0x003238E8
	public void FinishWithTimeout()
	{
		if (this.Gclass655_0 == null)
		{
			LoggerClass logger = GClass651.Logger;
			string[] array = new string[5];
			array[0] = "\nTrying to finish request by timeout with null requestJson!\nRequest message: ";
			array[1] = this.RequestJsonText;
			array[2] = string.Format("\nReceivingConfirmed: {0}", this.ReceivingConfirmed);
			array[3] = "\nResultResponse id: ";
			int num = 4;
			GClass657 resultResponse = this.ResultResponse;
			array[num] = ((resultResponse != null) ? resultResponse.ID : null);
			logger.LogError(string.Concat(array), Array.Empty<object>());
			if (this.ReceivingConfirmed)
			{
				return;
			}
		}
		this.FinishWithException(new GException7("WsException - Timeout for request [id = " + this.RequestId + "]"));
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x00193BEA File Offset: 0x00191DEA
	[CompilerGenerated]
	public string method_0()
	{
		return GClass653.GetRequestText(this.Gclass655_0);
	}

	// Token: 0x040022EC RID: 8940
	[NonSerialized]
	public GClass655 Gclass655_0;

	// Token: 0x040022ED RID: 8941
	public int _timeoutSeconds;

	// Token: 0x040022EE RID: 8942
	public DateTime _creationTime;

	// Token: 0x040022EF RID: 8943
	[CompilerGenerated]
	[NonSerialized]
	public GClass654.WsRequestStatus WsRequestStatus_0;

	// Token: 0x040022F0 RID: 8944
	[CompilerGenerated]
	[NonSerialized]
	public GClass657 Gclass657_0;

	// Token: 0x040022F1 RID: 8945
	[CompilerGenerated]
	[NonSerialized]
	public Exception Exception_0;

	// Token: 0x040022F2 RID: 8946
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040022F3 RID: 8947
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x02002319 RID: 8985
	public enum WsRequestStatus
	{
		// Token: 0x0400D2D2 RID: 53970
		NonInitialized,
		// Token: 0x0400D2D3 RID: 53971
		InProgress,
		// Token: 0x0400D2D4 RID: 53972
		FinishiedWithResponse,
		// Token: 0x0400D2D5 RID: 53973
		FinishedWithException
	}
}
