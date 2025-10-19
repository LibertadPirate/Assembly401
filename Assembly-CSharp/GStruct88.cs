using System;
using Unity.Mathematics;

// Token: 0x02000A88 RID: 2696
public readonly struct GStruct88
{
	// Token: 0x060056A6 RID: 22182 RVA: 0x003E0344 File Offset: 0x003DE544
	public GStruct88(GStruct88.ENodeType type, float3 position, float portalClosureLevel = 0f, float portalTraversalMaxCost = 0f, float portalDepth = 0f, float frontRoomWallOcclusion = 1f, float backRoomWallOcclusion = 1f, bool isFrontRoomOutdoor = false, bool isBackRoomOutdoor = false)
	{
		this.Type = type;
		this.Position = position;
		this.PortalDepth = portalDepth;
		this.PortalClosureLevel = portalClosureLevel;
		this.PortalTraversalMaxCost = portalTraversalMaxCost;
		this.FrontRoomWallOcclusion = frontRoomWallOcclusion;
		this.BackRoomWallOcclusion = backRoomWallOcclusion;
		this.IsFrontRoomOutdoor = isFrontRoomOutdoor;
		this.IsBackRoomOutdoor = isBackRoomOutdoor;
	}

	// Token: 0x060056A7 RID: 22183 RVA: 0x003E0398 File Offset: 0x003DE598
	public GStruct88 Clone()
	{
		return new GStruct88(this.Type, this.Position, this.PortalClosureLevel, this.PortalTraversalMaxCost, this.PortalDepth, this.FrontRoomWallOcclusion, this.BackRoomWallOcclusion, this.IsFrontRoomOutdoor, this.IsBackRoomOutdoor);
	}

	// Token: 0x04004C35 RID: 19509
	public readonly GStruct88.ENodeType Type;

	// Token: 0x04004C36 RID: 19510
	public readonly float3 Position;

	// Token: 0x04004C37 RID: 19511
	public readonly float PortalClosureLevel;

	// Token: 0x04004C38 RID: 19512
	public readonly float PortalTraversalMaxCost;

	// Token: 0x04004C39 RID: 19513
	public readonly float PortalDepth;

	// Token: 0x04004C3A RID: 19514
	public readonly float FrontRoomWallOcclusion;

	// Token: 0x04004C3B RID: 19515
	public readonly float BackRoomWallOcclusion;

	// Token: 0x04004C3C RID: 19516
	public readonly bool IsFrontRoomOutdoor;

	// Token: 0x04004C3D RID: 19517
	public readonly bool IsBackRoomOutdoor;

	// Token: 0x0200269A RID: 9882
	public enum ENodeType
	{
		// Token: 0x0400E169 RID: 57705
		Emitter,
		// Token: 0x0400E16A RID: 57706
		Portal,
		// Token: 0x0400E16B RID: 57707
		Listener
	}
}
