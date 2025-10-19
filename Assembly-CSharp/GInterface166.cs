using System;
using EFT;
using EFT.Network;

// Token: 0x02000F31 RID: 3889
public interface GInterface166
{
	// Token: 0x17001186 RID: 4486
	// (get) Token: 0x060079BF RID: 31167
	GClass3071 Connection { get; }

	// Token: 0x17001187 RID: 4487
	// (get) Token: 0x060079C0 RID: 31168
	GClass3066 NetworkCryptography { get; }

	// Token: 0x060079C1 RID: 31169
	void AddMessageListener(NetworkMessageType messageType, Action listener);

	// Token: 0x060079C2 RID: 31170
	void AddMessageListener(NetworkMessageType messageType, Action<byte[], int> listener);

	// Token: 0x060079C3 RID: 31171
	void AddMessageListener(NetworkMessageType messageType, Action<GStruct416> listener);

	// Token: 0x060079C4 RID: 31172
	void AddMessageListener(NetworkMessageType messageType, Action<NetworkChannel, short, byte[], int> listener);

	// Token: 0x060079C5 RID: 31173
	void RemoveMessageListener(NetworkMessageType messageType);

	// Token: 0x060079C6 RID: 31174
	void Send(NetworkChannel channel, NetworkMessageType messageType);

	// Token: 0x060079C7 RID: 31175
	void Send(NetworkChannel channel, NetworkMessageType messageType, GInterface382 message);

	// Token: 0x060079C8 RID: 31176
	void Send(NetworkChannel channel, NetworkMessageType messageType, ArraySegment<byte> buffer);

	// Token: 0x060079C9 RID: 31177
	void Send(NetworkChannel channel, NetworkMessageType messageType, byte[] buffer, int bufferOffset, int bufferCount);
}
