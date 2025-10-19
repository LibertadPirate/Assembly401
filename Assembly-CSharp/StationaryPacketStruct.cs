using System;

// Token: 0x020010E3 RID: 4323
public struct StationaryPacketStruct
{
	// Token: 0x060086D7 RID: 34519 RVA: 0x0048D344 File Offset: 0x0048B544
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.HasInteraction);
		if (this.HasInteraction)
		{
			writer.Write((byte)this.StationaryCommand);
			if (this.StationaryCommand == StationaryPacketStruct.EStationaryCommand.Occupy)
			{
				writer.Write(this.Id);
			}
		}
		writer.Write(this.FinalizeObserverCrutch);
		if (this.FinalizeObserverCrutch)
		{
			writer.Write(this.IsStationaryFinal);
		}
	}

	// Token: 0x060086D8 RID: 34520 RVA: 0x0048D3A8 File Offset: 0x0048B5A8
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.HasInteraction = true;
			this.StationaryCommand = (StationaryPacketStruct.EStationaryCommand)reader.ReadByte();
			if (this.StationaryCommand == StationaryPacketStruct.EStationaryCommand.Occupy)
			{
				this.Id = reader.ReadString(new uint?(1600U));
			}
		}
		this.FinalizeObserverCrutch = reader.ReadBool();
		if (this.FinalizeObserverCrutch)
		{
			this.IsStationaryFinal = reader.ReadBool();
		}
	}

	// Token: 0x060086D9 RID: 34521 RVA: 0x001D1B7A File Offset: 0x001CFD7A
	public bool Equals(StationaryPacketStruct other)
	{
		return this.HasInteraction == other.HasInteraction && string.Equals(this.Id, other.Id) && this.StationaryCommand == other.StationaryCommand;
	}

	// Token: 0x060086DA RID: 34522 RVA: 0x0048D410 File Offset: 0x0048B610
	public override bool Equals(object obj)
	{
		if (obj is StationaryPacketStruct)
		{
			StationaryPacketStruct other = (StationaryPacketStruct)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060086DB RID: 34523 RVA: 0x0048D438 File Offset: 0x0048B638
	public override int GetHashCode()
	{
		return (this.HasInteraction.GetHashCode() * 397 ^ ((this.Id != null) ? this.Id.GetHashCode() : 0)) * 397 ^ this.StationaryCommand.GetHashCode();
	}

	// Token: 0x060086DC RID: 34524 RVA: 0x001D1BAD File Offset: 0x001CFDAD
	public static bool operator ==(StationaryPacketStruct left, StationaryPacketStruct right)
	{
		return left.Equals(right);
	}

	// Token: 0x060086DD RID: 34525 RVA: 0x001D1BB7 File Offset: 0x001CFDB7
	public static bool operator !=(StationaryPacketStruct left, StationaryPacketStruct right)
	{
		return !left.Equals(right);
	}

	// Token: 0x0400706E RID: 28782
	public bool HasInteraction;

	// Token: 0x0400706F RID: 28783
	public string Id;

	// Token: 0x04007070 RID: 28784
	public StationaryPacketStruct.EStationaryCommand StationaryCommand;

	// Token: 0x04007071 RID: 28785
	public bool FinalizeObserverCrutch;

	// Token: 0x04007072 RID: 28786
	public bool IsStationaryFinal;

	// Token: 0x020029F2 RID: 10738
	public enum EStationaryCommand : byte
	{
		// Token: 0x0400EF25 RID: 61221
		Occupy,
		// Token: 0x0400EF26 RID: 61222
		Leave,
		// Token: 0x0400EF27 RID: 61223
		Denied
	}
}
