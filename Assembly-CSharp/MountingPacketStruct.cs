using System;
using UnityEngine;

// Token: 0x020010E5 RID: 4325
public struct MountingPacketStruct
{
	// Token: 0x060086E3 RID: 34531 RVA: 0x0048D4D8 File Offset: 0x0048B6D8
	public bool Equals(MountingPacketStruct other)
	{
		return object.Equals(this.IsMounted, other.IsMounted) && object.Equals(this.MountingPoint, other.MountingPoint) && object.Equals(this.CurrentMountingPointVerticalOffset, other.CurrentMountingPointVerticalOffset) && object.Equals(this.MountingDirection, other.MountingDirection) && object.Equals(this.MountingCommand, other.MountingCommand) && object.Equals(this.TransitionTime, other.TransitionTime);
	}

	// Token: 0x060086E4 RID: 34532 RVA: 0x0048D598 File Offset: 0x0048B798
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is MountingPacketStruct)
		{
			MountingPacketStruct other = (MountingPacketStruct)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060086E5 RID: 34533 RVA: 0x0048D5C4 File Offset: 0x0048B7C4
	public override int GetHashCode()
	{
		return this.IsMounted.GetHashCode() * 1973 ^ this.MountingPoint.GetHashCode() * 1973 ^ this.CurrentMountingPointVerticalOffset.GetHashCode() * 1973 ^ this.MountingDirection.GetHashCode() * 1973 ^ this.MountingCommand.GetHashCode() * 1973 ^ this.TransitionTime.GetHashCode() * 1973;
	}

	// Token: 0x060086E6 RID: 34534 RVA: 0x0048D648 File Offset: 0x0048B848
	public void Serialize(GInterface131 writer)
	{
		writer.Write((byte)this.MountingCommand);
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Update)
		{
			writer.Write(this.CurrentMountingPointVerticalOffset);
		}
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Enter || this.MountingCommand == MountingPacketStruct.EMountingCommand.Exit)
		{
			writer.Write(this.IsMounted);
		}
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Enter)
		{
			writer.Write(this.MountingPoint);
			writer.Write(this.MountingDirection);
			writer.Write(this.TransitionTime);
		}
	}

	// Token: 0x060086E7 RID: 34535 RVA: 0x0048D6C0 File Offset: 0x0048B8C0
	public void Deserialize(IDataReader reader)
	{
		this.MountingCommand = (MountingPacketStruct.EMountingCommand)reader.ReadByte();
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Update)
		{
			this.CurrentMountingPointVerticalOffset = reader.ReadFloat();
		}
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Enter || this.MountingCommand == MountingPacketStruct.EMountingCommand.Exit)
		{
			this.IsMounted = reader.ReadBool();
		}
		if (this.MountingCommand == MountingPacketStruct.EMountingCommand.Enter)
		{
			this.MountingPoint = reader.ReadVector3();
			this.MountingDirection = reader.ReadInt16();
			this.TransitionTime = reader.ReadFloat();
		}
	}

	// Token: 0x04007076 RID: 28790
	public bool HasCriticalData;

	// Token: 0x04007077 RID: 28791
	public bool IsMounted;

	// Token: 0x04007078 RID: 28792
	public Vector3 MountingPoint;

	// Token: 0x04007079 RID: 28793
	public float CurrentMountingPointVerticalOffset;

	// Token: 0x0400707A RID: 28794
	public short MountingDirection;

	// Token: 0x0400707B RID: 28795
	public MountingPacketStruct.EMountingCommand MountingCommand;

	// Token: 0x0400707C RID: 28796
	public float TransitionTime;

	// Token: 0x020029F3 RID: 10739
	public enum EMountingCommand : byte
	{
		// Token: 0x0400EF29 RID: 61225
		Enter,
		// Token: 0x0400EF2A RID: 61226
		Exit,
		// Token: 0x0400EF2B RID: 61227
		Update,
		// Token: 0x0400EF2C RID: 61228
		StartLeaving
	}
}
