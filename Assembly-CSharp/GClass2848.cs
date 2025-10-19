using System;
using EFT.NextObservedPlayer;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x02001726 RID: 5926
public class GClass2848 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600BAA0 RID: 47776 RVA: 0x001F343A File Offset: 0x001F163A
	public static GClass2848 CreateInstance()
	{
		return new GClass2848();
	}

	// Token: 0x17001DCB RID: 7627
	// (get) Token: 0x0600BAA1 RID: 47777 RVA: 0x001F3441 File Offset: 0x001F1641
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Vaulting;
		}
	}

	// Token: 0x0600BAA2 RID: 47778 RVA: 0x0052C49C File Offset: 0x0052A69C
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.VaultingPoint);
		writer.WriteByte((byte)this.VaultingStrategy);
		writer.WriteFloat(this.VaultingSpeed);
		writer.WriteFloat(this.VaultingHeight);
		writer.WriteFloat(this.VaultingLength);
		writer.WriteFloat(this.BehindObstacleRatio);
		writer.WriteFloat(this.AbsoluteForwardVelocity);
	}

	// Token: 0x0600BAA3 RID: 47779 RVA: 0x0052C500 File Offset: 0x0052A700
	public void Deserialize(EFTReaderClass reader)
	{
		this.VaultingPoint = reader.ReadVector3();
		this.VaultingStrategy = (EVaultingStrategy)reader.ReadByte();
		this.VaultingSpeed = reader.ReadFloat();
		this.VaultingHeight = reader.ReadFloat();
		this.VaultingLength = reader.ReadFloat();
		this.BehindObstacleRatio = reader.ReadFloat();
		this.AbsoluteForwardVelocity = reader.ReadFloat();
	}

	// Token: 0x0600BAA4 RID: 47780 RVA: 0x0052C564 File Offset: 0x0052A764
	public ICommandMessage CloneCommand()
	{
		GClass2848 command = GClass2902.GetCommand<GClass2848>(this.Type);
		command.VaultingPoint = this.VaultingPoint;
		command.VaultingStrategy = this.VaultingStrategy;
		command.VaultingSpeed = this.VaultingSpeed;
		command.VaultingHeight = this.VaultingHeight;
		command.VaultingLength = this.VaultingLength;
		command.BehindObstacleRatio = this.BehindObstacleRatio;
		command.AbsoluteForwardVelocity = this.AbsoluteForwardVelocity;
		return command;
	}

	// Token: 0x0600BAA5 RID: 47781 RVA: 0x0052C5D0 File Offset: 0x0052A7D0
	public void Dispose()
	{
		this.VaultingPoint = default(Vector3);
		this.VaultingStrategy = EVaultingStrategy.None;
		this.VaultingSpeed = 0f;
		this.VaultingHeight = 0f;
		this.VaultingLength = 0f;
		this.BehindObstacleRatio = 0f;
		this.AbsoluteForwardVelocity = 0f;
	}

	// Token: 0x0400959A RID: 38298
	public Vector3 VaultingPoint;

	// Token: 0x0400959B RID: 38299
	public EVaultingStrategy VaultingStrategy;

	// Token: 0x0400959C RID: 38300
	public float VaultingSpeed;

	// Token: 0x0400959D RID: 38301
	public float VaultingHeight;

	// Token: 0x0400959E RID: 38302
	public float VaultingLength;

	// Token: 0x0400959F RID: 38303
	public float BehindObstacleRatio;

	// Token: 0x040095A0 RID: 38304
	public float AbsoluteForwardVelocity;
}
