using System;
using Newtonsoft.Json;
using WebSocketSharp;

// Token: 0x02000539 RID: 1337
public abstract class GClass653
{
	// Token: 0x06002BBF RID: 11199 RVA: 0x00193AC3 File Offset: 0x00191CC3
	public static string GetRequestText(GClass655 wsRequestJson)
	{
		return "MESSAGE " + wsRequestJson.Method + " " + wsRequestJson.ToJson(Array.Empty<JsonConverter>());
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x00193AE5 File Offset: 0x00191CE5
	public static string GetConfirmationText(string wsMessageId)
	{
		return "CONFIRM " + wsMessageId;
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x00193AF2 File Offset: 0x00191CF2
	public static bool TryGetResponseText(MessageEventArgs e, out string wsMessageId, out string payload)
	{
		return GClass653.smethod_0(e, out wsMessageId, out payload);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x00325608 File Offset: 0x00323808
	public static bool smethod_0(MessageEventArgs e, out string wsMessageId, out string payload)
	{
		wsMessageId = "";
		payload = "";
		string data = e.Data;
		GClass651.Logger.LogInfo("WebSocketSharp - message received: " + data, Array.Empty<object>());
		char[] separator = new char[]
		{
			' '
		};
		string[] array = e.Data.Split(separator, 2);
		if (array.Length > 1)
		{
			wsMessageId = array[0];
			payload = array[1];
			return true;
		}
		return false;
	}

	// Token: 0x040022E5 RID: 8933
	public const string SEND_MESSAGE_KEY_WORD = "MESSAGE";

	// Token: 0x040022E6 RID: 8934
	public const string CONFIRM_MESSAGE_KEY_WORD = "CONFIRM";
}
