using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000609 RID: 1545
public class GClass761
{
	// Token: 0x060033EC RID: 13292 RVA: 0x0033DC00 File Offset: 0x0033BE00
	public static GClass761 Lerp(GClass761 from, GClass761 to, float t)
	{
		t = Mathf.Clamp01(t);
		return new GClass761
		{
			Position = Vector3.Lerp(from.Position, to.Position, t),
			Rotation = new Vector2(Mathf.LerpAngle(from.Rotation.x, to.Rotation.x, t), Mathf.LerpAngle(from.Rotation.y, to.Rotation.y, t)),
			LocalVelocity = Vector3.Lerp(from.LocalVelocity, to.LocalVelocity, t),
			StateInfo = ((t < 1f) ? from.StateInfo.Clone() : to.StateInfo.Clone())
		};
	}

	// Token: 0x060033ED RID: 13293 RVA: 0x0033DCB8 File Offset: 0x0033BEB8
	public override string ToString()
	{
		return string.Format("position: {0}, rotation: {1}, local vel: {2}, pose: {3}, speed: {4}, state: {5}", new object[]
		{
			this.Position.ToString("F5"),
			this.Rotation.ToString("F3"),
			this.LocalVelocity.ToString("F5"),
			this.PoseLevel,
			this.Speed,
			this.StateInfo.StateName
		});
	}

	// Token: 0x060033EE RID: 13294 RVA: 0x0033DD40 File Offset: 0x0033BF40
	public virtual int WriteToBuffer(byte[] buffer, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(this.ServerFrameIndex, offset);
		offset += buffer.Write(this.Position, offset);
		offset += buffer.Write(this.Rotation, offset);
		offset += buffer.Write(this.LocalVelocity, offset);
		offset += buffer.Write(this.PoseLevel, offset);
		offset += buffer.Write(this.Speed, offset);
		offset += buffer.Write(this.StateInfo, offset);
		return offset - num;
	}

	// Token: 0x060033EF RID: 13295 RVA: 0x0033DDD8 File Offset: 0x0033BFD8
	public virtual void ReadFromBuffer(byte[] buffer, ref int offset)
	{
		this.ServerFrameIndex = buffer.ReadInt32(ref offset);
		this.Position = buffer.ReadVector3(ref offset);
		this.Rotation = buffer.ReadVector2(ref offset);
		this.LocalVelocity = buffer.ReadVector3(ref offset);
		this.PoseLevel = buffer.ReadSingle(ref offset);
		this.Speed = buffer.ReadSingle(ref offset);
		this.StateInfo = buffer.ReadPlayerStateInfo(ref offset);
	}

	// Token: 0x0400284B RID: 10315
	public int ServerFrameIndex;

	// Token: 0x0400284C RID: 10316
	public Vector3 Position;

	// Token: 0x0400284D RID: 10317
	public Vector2 Rotation;

	// Token: 0x0400284E RID: 10318
	public Vector3 LocalVelocity;

	// Token: 0x0400284F RID: 10319
	public float PoseLevel;

	// Token: 0x04002850 RID: 10320
	public float Speed;

	// Token: 0x04002851 RID: 10321
	public GClass766 StateInfo;
}
