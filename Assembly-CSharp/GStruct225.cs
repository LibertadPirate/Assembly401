using System;

// Token: 0x020010E8 RID: 4328
public struct GStruct225
{
	// Token: 0x060086F1 RID: 34545 RVA: 0x001D1CEE File Offset: 0x001CFEEE
	public bool Equals(GStruct225 other)
	{
		return object.Equals(this.Interaction, other.Interaction);
	}

	// Token: 0x060086F2 RID: 34546 RVA: 0x001D1D0B File Offset: 0x001CFF0B
	public override int GetHashCode()
	{
		return this.Interaction.GetHashCode();
	}

	// Token: 0x060086F3 RID: 34547 RVA: 0x001D1D1E File Offset: 0x001CFF1E
	public void Serialize(GInterface131 writer)
	{
		writer.Write<EInteraction>(this.Interaction);
	}

	// Token: 0x060086F4 RID: 34548 RVA: 0x001D1D2C File Offset: 0x001CFF2C
	public void Deserialize(IDataReader reader)
	{
		this.Interaction = reader.ReadEnum<EInteraction>();
	}

	// Token: 0x04007089 RID: 28809
	public bool HasCriticalData;

	// Token: 0x0400708A RID: 28810
	public EInteraction Interaction;
}
