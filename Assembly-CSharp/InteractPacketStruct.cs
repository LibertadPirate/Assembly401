using System;
using EFT;

// Token: 0x020010E2 RID: 4322
public struct InteractPacketStruct
{
	// Token: 0x060086D2 RID: 34514 RVA: 0x001D1AE9 File Offset: 0x001CFCE9
	public bool Equals(InteractPacketStruct other)
	{
		return this.objectId == other.objectId && this.interaction == other.interaction;
	}

	// Token: 0x060086D3 RID: 34515 RVA: 0x0048D318 File Offset: 0x0048B518
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is InteractPacketStruct)
		{
			InteractPacketStruct other = (InteractPacketStruct)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060086D4 RID: 34516 RVA: 0x001D1B09 File Offset: 0x001CFD09
	public override int GetHashCode()
	{
		return (int)(this.interaction * (EventObject.EInteraction)397 ^ (EventObject.EInteraction)this.objectId.GetHashCode());
	}

	// Token: 0x060086D5 RID: 34517 RVA: 0x001D1B23 File Offset: 0x001CFD23
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.hasInteraction);
		if (this.hasInteraction)
		{
			writer.Write(this.objectId);
			writer.Write<EventObject.EInteraction>(this.interaction);
		}
	}

	// Token: 0x060086D6 RID: 34518 RVA: 0x001D1B51 File Offset: 0x001CFD51
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.hasInteraction = true;
			this.objectId = reader.ReadInt32();
			this.interaction = reader.ReadEnum<EventObject.EInteraction>();
		}
	}

	// Token: 0x0400706B RID: 28779
	public bool hasInteraction;

	// Token: 0x0400706C RID: 28780
	public int objectId;

	// Token: 0x0400706D RID: 28781
	public EventObject.EInteraction interaction;
}
