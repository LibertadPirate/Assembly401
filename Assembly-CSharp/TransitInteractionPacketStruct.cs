using System;
using JsonType;

// Token: 0x020010E1 RID: 4321
public struct TransitInteractionPacketStruct
{
	// Token: 0x060086CD RID: 34509 RVA: 0x001D1A53 File Offset: 0x001CFC53
	public bool Equals(TransitInteractionPacketStruct other)
	{
		return this.pointId == other.pointId;
	}

	// Token: 0x060086CE RID: 34510 RVA: 0x0048D2EC File Offset: 0x0048B4EC
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is TransitInteractionPacketStruct)
		{
			TransitInteractionPacketStruct other = (TransitInteractionPacketStruct)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060086CF RID: 34511 RVA: 0x001D1A63 File Offset: 0x001CFC63
	public override int GetHashCode()
	{
		return this.pointId.GetHashCode();
	}

	// Token: 0x060086D0 RID: 34512 RVA: 0x001D1A70 File Offset: 0x001CFC70
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.hasInteraction);
		if (this.hasInteraction)
		{
			writer.Write(this.pointId);
			writer.Write(this.keyId);
			writer.Write<EDateTime>(this.time);
		}
	}

	// Token: 0x060086D1 RID: 34513 RVA: 0x001D1AAA File Offset: 0x001CFCAA
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.hasInteraction = true;
			this.pointId = reader.ReadInt32();
			this.keyId = reader.ReadString(new uint?(1600U));
			this.time = reader.ReadEnum<EDateTime>();
		}
	}

	// Token: 0x04007067 RID: 28775
	public bool hasInteraction;

	// Token: 0x04007068 RID: 28776
	public int pointId;

	// Token: 0x04007069 RID: 28777
	public string keyId;

	// Token: 0x0400706A RID: 28778
	public EDateTime time;
}
