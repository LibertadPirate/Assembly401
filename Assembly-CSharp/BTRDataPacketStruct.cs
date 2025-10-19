using System;
using UnityEngine;

// Token: 0x02001B65 RID: 7013
public struct BTRDataPacketStruct
{
	// Token: 0x0600D523 RID: 54563 RVA: 0x00574238 File Offset: 0x00572438
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.position);
		writer.WriteQuaternion(this.rotation);
		writer.WriteFloat(this.turretRotation);
		writer.WriteFloat(this.gunsBlockRotation);
		writer.WriteByte(this.State);
		writer.WriteByte(this.RouteState);
		writer.WriteByte(this.LeftSideState);
		writer.WriteByte(this.LeftSlot0State);
		writer.WriteByte(this.LeftSlot1State);
		writer.WriteByte(this.RightSideState);
		writer.WriteByte(this.RightSlot0State);
		writer.WriteByte(this.RightSlot1State);
		writer.WriteFloat(this.currentSpeed);
		writer.WriteFloat(this.timeToEndPause);
		writer.WriteByte(this.moveDirection);
		writer.WriteInt(this.BtrBotId);
		writer.WriteFloat(this.MoveSpeed);
	}

	// Token: 0x0600D524 RID: 54564 RVA: 0x00574314 File Offset: 0x00572514
	public void Deserialize(EFTReaderClass reader)
	{
		this.position = reader.ReadVector3();
		this.rotation = reader.ReadQuaternion();
		this.turretRotation = reader.ReadFloat();
		this.gunsBlockRotation = reader.ReadFloat();
		this.State = reader.ReadByte();
		this.RouteState = reader.ReadByte();
		this.LeftSideState = reader.ReadByte();
		this.LeftSlot0State = reader.ReadByte();
		this.LeftSlot1State = reader.ReadByte();
		this.RightSideState = reader.ReadByte();
		this.RightSlot0State = reader.ReadByte();
		this.RightSlot1State = reader.ReadByte();
		this.currentSpeed = reader.ReadFloat();
		this.timeToEndPause = reader.ReadFloat();
		this.moveDirection = reader.ReadByte();
		this.BtrBotId = reader.ReadInt();
		this.MoveSpeed = reader.ReadFloat();
	}

	// Token: 0x0400A470 RID: 42096
	public Vector3 position;

	// Token: 0x0400A471 RID: 42097
	public Quaternion rotation;

	// Token: 0x0400A472 RID: 42098
	public float turretRotation;

	// Token: 0x0400A473 RID: 42099
	public float gunsBlockRotation;

	// Token: 0x0400A474 RID: 42100
	public byte State;

	// Token: 0x0400A475 RID: 42101
	public byte RouteState;

	// Token: 0x0400A476 RID: 42102
	public byte LeftSideState;

	// Token: 0x0400A477 RID: 42103
	public byte LeftSlot0State;

	// Token: 0x0400A478 RID: 42104
	public byte LeftSlot1State;

	// Token: 0x0400A479 RID: 42105
	public byte RightSideState;

	// Token: 0x0400A47A RID: 42106
	public byte RightSlot0State;

	// Token: 0x0400A47B RID: 42107
	public byte RightSlot1State;

	// Token: 0x0400A47C RID: 42108
	public float currentSpeed;

	// Token: 0x0400A47D RID: 42109
	public float timeToEndPause;

	// Token: 0x0400A47E RID: 42110
	public byte moveDirection;

	// Token: 0x0400A47F RID: 42111
	public float MoveSpeed;

	// Token: 0x0400A480 RID: 42112
	public int BtrBotId;
}
