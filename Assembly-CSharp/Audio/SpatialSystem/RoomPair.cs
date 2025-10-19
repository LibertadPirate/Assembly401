using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A8A RID: 2698
	[Serializable]
	public class RoomPair : IEquatable<RoomPair>, IBinarySerializable
	{
		// Token: 0x060056B1 RID: 22193 RVA: 0x001B2186 File Offset: 0x001B0386
		public RoomPair()
		{
		}

		// Token: 0x060056B2 RID: 22194 RVA: 0x003E052C File Offset: 0x003DE72C
		public RoomPair(uint id, SpatialAudioRoom firstRoom, SpatialAudioRoom secondRoom, RoomPair.Route[] routes, int totalPortalsCount)
		{
			this.ID = id;
			this.FirstRoomID = firstRoom.ID;
			this.SecondRoomID = secondRoom.ID;
			this.Routes = routes;
			this.TotalPortalsCount = totalPortalsCount;
			this.ShortestRouteLength = (byte)routes.OrderBy(new Func<RoomPair.Route, int>(RoomPair.Class789.class789_0.method_0)).First<RoomPair.Route>().PortalIDs.Length;
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x003E05A8 File Offset: 0x003DE7A8
		public bool IsMatch(ISpatialAudioRoom firstRoom, ISpatialAudioRoom secondRoom, out bool isReversed)
		{
			if (this.FirstRoomID == firstRoom.ID && this.SecondRoomID == secondRoom.ID)
			{
				isReversed = false;
				return true;
			}
			if (this.FirstRoomID == secondRoom.ID && this.SecondRoomID == firstRoom.ID)
			{
				isReversed = true;
				return true;
			}
			isReversed = false;
			return false;
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x001B218E File Offset: 0x001B038E
		public bool Equals(RoomPair other)
		{
			return other != null && (this == other || (this.FirstRoomID == other.FirstRoomID && this.SecondRoomID == other.SecondRoomID));
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x003E05FC File Offset: 0x003DE7FC
		public override bool Equals(object obj)
		{
			if (this != obj)
			{
				RoomPair roomPair = obj as RoomPair;
				return roomPair != null && this.Equals(roomPair);
			}
			return true;
		}

		// Token: 0x060056B6 RID: 22198 RVA: 0x001B21B9 File Offset: 0x001B03B9
		public override int GetHashCode()
		{
			return this.FirstRoomID.GetHashCode() * 397 ^ this.SecondRoomID.GetHashCode();
		}

		// Token: 0x060056B7 RID: 22199 RVA: 0x003E0624 File Offset: 0x003DE824
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.ID);
			writer.Write(this.FirstRoomID);
			writer.Write(this.SecondRoomID);
			writer.Write(this.Routes.Length);
			for (int i = 0; i < this.Routes.Length; i++)
			{
				this.Routes[i].Write(writer);
			}
			writer.Write(this.TotalPortalsCount);
			writer.Write(this.ShortestRouteLength);
		}

		// Token: 0x060056B8 RID: 22200 RVA: 0x003E06A0 File Offset: 0x003DE8A0
		public void Read(BinaryReader reader)
		{
			this.ID = reader.ReadUInt32();
			this.FirstRoomID = reader.ReadInt16();
			this.SecondRoomID = reader.ReadInt16();
			int num = reader.ReadInt32();
			this.Routes = new RoomPair.Route[num];
			for (int i = 0; i < num; i++)
			{
				this.Routes[i].Read(reader);
			}
			this.TotalPortalsCount = reader.ReadInt32();
			this.ShortestRouteLength = reader.ReadByte();
		}

		// Token: 0x04004C48 RID: 19528
		public uint ID;

		// Token: 0x04004C49 RID: 19529
		public short FirstRoomID;

		// Token: 0x04004C4A RID: 19530
		public short SecondRoomID;

		// Token: 0x04004C4B RID: 19531
		public RoomPair.Route[] Routes;

		// Token: 0x04004C4C RID: 19532
		public int TotalPortalsCount;

		// Token: 0x04004C4D RID: 19533
		public byte ShortestRouteLength;

		// Token: 0x0200269B RID: 9883
		[Serializable]
		public struct Route : IBinarySerializable
		{
			// Token: 0x06011A0E RID: 72206 RVA: 0x0066B378 File Offset: 0x00669578
			public void Write(BinaryWriter writer)
			{
				writer.Write(this.PortalIDs.Length);
				for (int i = 0; i < this.PortalIDs.Length; i++)
				{
					short value = this.PortalIDs[i];
					writer.Write(value);
				}
				writer.Write(this.HeuristicCost);
				writer.Write(this.TraverseDistance);
			}

			// Token: 0x06011A0F RID: 72207 RVA: 0x0066B3D0 File Offset: 0x006695D0
			public void Read(BinaryReader reader)
			{
				int num = reader.ReadInt32();
				this.PortalIDs = new short[num];
				GClass1138 data = GClass3670.GetData<GClass1138>();
				for (int i = 0; i < num; i++)
				{
					short id = reader.ReadInt16();
					BaseSpatialAudioPortal baseSpatialAudioPortal;
					if (data.TryGetPortalById(id, out baseSpatialAudioPortal))
					{
						this.PortalIDs[i] = baseSpatialAudioPortal.ID;
					}
				}
				this.HeuristicCost = reader.ReadSingle();
				this.TraverseDistance = reader.ReadSingle();
			}

			// Token: 0x0400E16C RID: 57708
			public short[] PortalIDs;

			// Token: 0x0400E16D RID: 57709
			public float HeuristicCost;

			// Token: 0x0400E16E RID: 57710
			public float TraverseDistance;
		}

		// Token: 0x0200269C RID: 9884
		[Serializable]
		public struct AudioPortalData
		{
			// Token: 0x0400E16F RID: 57711
			public float closureLevel;

			// Token: 0x0400E170 RID: 57712
			public float3 center;

			// Token: 0x0400E171 RID: 57713
			public float traversalMaxCost;

			// Token: 0x0400E172 RID: 57714
			public float depth;

			// Token: 0x0400E173 RID: 57715
			public float frontRoomWallOcclusion;

			// Token: 0x0400E174 RID: 57716
			public float backRoomWallOcclusion;

			// Token: 0x0400E175 RID: 57717
			public bool isFrontRoomOutdoor;

			// Token: 0x0400E176 RID: 57718
			public bool isBackRoomOutdoor;

			// Token: 0x0400E177 RID: 57719
			public float3 portalNormal;

			// Token: 0x0400E178 RID: 57720
			public float3 portalRight;

			// Token: 0x0400E179 RID: 57721
			public float3 portalUp;

			// Token: 0x0400E17A RID: 57722
			public float2 portalHalfSize;
		}

		// Token: 0x0200269D RID: 9885
		[CompilerGenerated]
		[Serializable]
		public class Class789
		{
			// Token: 0x06011A12 RID: 72210 RVA: 0x002377EA File Offset: 0x002359EA
			public int method_0(RoomPair.Route x)
			{
				return x.PortalIDs.Length;
			}

			// Token: 0x0400E17B RID: 57723
			public static readonly RoomPair.Class789 class789_0 = new RoomPair.Class789();

			// Token: 0x0400E17C RID: 57724
			public static Func<RoomPair.Route, int> func_0;
		}
	}
}
