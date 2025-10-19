using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x020010B8 RID: 4280
public class GClass2072
{
	// Token: 0x17001472 RID: 5234
	// (get) Token: 0x06008612 RID: 34322 RVA: 0x001D151C File Offset: 0x001CF71C
	// (set) Token: 0x06008613 RID: 34323 RVA: 0x001D1524 File Offset: 0x001CF724
	public bool Enabled { get; set; } = true;

	// Token: 0x06008614 RID: 34324 RVA: 0x001D152D File Offset: 0x001CF72D
	public void Add(ArraySegment<byte> message)
	{
		this.messages.Add(GClass3068.Get(message));
	}

	// Token: 0x06008615 RID: 34325 RVA: 0x0048BA60 File Offset: 0x00489C60
	public void Finish(Action<ArraySegment<byte>> handler)
	{
		foreach (ArraySegment<byte> arraySegment in this.messages)
		{
			handler(arraySegment);
			GClass3068.Return(arraySegment);
		}
		this.Enabled = false;
		this.messages.Clear();
	}

	// Token: 0x04006FC6 RID: 28614
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006FC7 RID: 28615
	public List<ArraySegment<byte>> messages = new List<ArraySegment<byte>>();
}
