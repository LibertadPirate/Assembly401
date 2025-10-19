using System;
using System.Collections.Generic;
using EFT.Network;

// Token: 0x02001884 RID: 6276
public class GClass3073
{
	// Token: 0x0600C483 RID: 50307 RVA: 0x00549648 File Offset: 0x00547848
	public void Register(short messageType, Action<GStruct416> handler)
	{
		Action<GStruct416> action;
		this.Dictionary_0.TryGetValue(messageType, out action);
		action = (Action<GStruct416>)Delegate.Combine(action, handler);
		this.Dictionary_0[messageType] = action;
	}

	// Token: 0x0600C484 RID: 50308 RVA: 0x00549680 File Offset: 0x00547880
	public void Unregister(short messageType, Action<GStruct416> handler)
	{
		if (this.Dictionary_0.ContainsKey(messageType))
		{
			Dictionary<short, Action<GStruct416>> dictionary_ = this.Dictionary_0;
			dictionary_[messageType] = (Action<GStruct416>)Delegate.Remove(dictionary_[messageType], handler);
		}
	}

	// Token: 0x0600C485 RID: 50309 RVA: 0x001F9B11 File Offset: 0x001F7D11
	public void Unregister(short messageType)
	{
		if (this.Dictionary_0.ContainsKey(messageType))
		{
			this.Dictionary_0.Remove(messageType);
		}
	}

	// Token: 0x0600C486 RID: 50310 RVA: 0x001F9B2E File Offset: 0x001F7D2E
	public void Unregister()
	{
		this.Dictionary_0.Clear();
	}

	// Token: 0x0600C487 RID: 50311 RVA: 0x005496C0 File Offset: 0x005478C0
	public void Invoke(GClass3071 connection, NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
	{
		if (!this.Dictionary_0.ContainsKey(messageType))
		{
			return;
		}
		Action<GStruct416> action = this.Dictionary_0[messageType];
		if (action == null)
		{
			return;
		}
		action(new GStruct416
		{
			Connection = connection,
			Channel = channel,
			MessageType = messageType,
			buffer = new ArraySegment<byte>(buffer, 0, bufferCount)
		});
	}

	// Token: 0x04009B0E RID: 39694
	[NonSerialized]
	public Dictionary<short, Action<GStruct416>> Dictionary_0 = new Dictionary<short, Action<GStruct416>>();
}
