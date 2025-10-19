using System;
using BitPacking;
using EFT;

// Token: 0x020010E0 RID: 4320
public struct PlayerInteractPacket
{
	// Token: 0x060086C8 RID: 34504 RVA: 0x001D19E5 File Offset: 0x001CFBE5
	public bool Equals(PlayerInteractPacket other)
	{
		return this.InteractionType == other.InteractionType && this.SideId == other.SideId && this.SlotId == other.SlotId && this.Fast == other.Fast;
	}

	// Token: 0x060086C9 RID: 34505 RVA: 0x0048D218 File Offset: 0x0048B418
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is PlayerInteractPacket)
		{
			PlayerInteractPacket other = (PlayerInteractPacket)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060086CA RID: 34506 RVA: 0x001D1A21 File Offset: 0x001CFC21
	public override int GetHashCode()
	{
		return (int)(this.InteractionType * (EInteractionType)397 ^ (EInteractionType)this.SideId.GetHashCode() ^ (EInteractionType)this.SlotId.GetHashCode() ^ (EInteractionType)this.Fast.GetHashCode());
	}

	// Token: 0x060086CB RID: 34507 RVA: 0x0048D244 File Offset: 0x0048B444
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.HasInteraction);
		if (this.HasInteraction)
		{
			writer.WriteLimitedInt32((int)this.InteractionType, 5, 6, BitPackingTag.InteractWithBtr);
			writer.Write(this.SideId);
			writer.Write(this.SlotId);
			writer.Write(this.Fast);
		}
	}

	// Token: 0x060086CC RID: 34508 RVA: 0x0048D29C File Offset: 0x0048B49C
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.HasInteraction = true;
			this.InteractionType = (EInteractionType)reader.ReadLimitedInt32(5, 6);
			this.SideId = reader.ReadByte();
			this.SlotId = reader.ReadByte();
			this.Fast = reader.ReadBool();
		}
	}

	// Token: 0x04007062 RID: 28770
	public bool HasInteraction;

	// Token: 0x04007063 RID: 28771
	public EInteractionType InteractionType;

	// Token: 0x04007064 RID: 28772
	public byte SideId;

	// Token: 0x04007065 RID: 28773
	public byte SlotId;

	// Token: 0x04007066 RID: 28774
	public bool Fast;
}
